#include "SignalProcessor.h"

#include <math.h>

namespace
{
    constexpr float AdcMax = 4095.0f;
    constexpr float AdcReferenceV = 3.3f;
    constexpr float KelvinOffset = 273.15f;
    constexpr float NtcReferenceK = 298.15f; // 25 °C, за якої опір NTC дорівнює номінальному

    // Коефіцієнт переходу від медіанного абсолютного відхилення до σ нормального розподілу.
    constexpr float MadToSigma = 1.4826f;
    // Відхилення більше ніж на 3σ від медіани вважається викидом.
    constexpr float OutlierSigmas = 3.0f;

    float adcToVolts(uint16_t adc)
    {
        return adc / AdcMax * AdcReferenceV;
    }

    // Медіана перших count елементів; масив values упорядковується.
    float median(float* values, uint8_t count)
    {
        // Сортування вставками: у вікні лише кілька елементів.
        for (uint8_t i = 1; i < count; ++i)
        {
            const float key = values[i];
            int8_t j = i - 1;
            while (j >= 0 && values[j] > key)
            {
                values[j + 1] = values[j];
                --j;
            }
            values[j + 1] = key;
        }

        return count % 2 == 1
            ? values[count / 2]
            : (values[count / 2 - 1] + values[count / 2]) / 2.0f;
    }

    bool isUpperBound(const LocalThreshold& threshold)
    {
        return threshold.critical >= threshold.warning;
    }

    bool isBeyond(float value, float limit, const LocalThreshold& threshold)
    {
        return isUpperBound(threshold) ? value >= limit : value <= limit;
    }

    OperatingMode moreSevere(OperatingMode a, OperatingMode b)
    {
        return static_cast<int>(a) >= static_cast<int>(b) ? a : b;
    }
}

const char* toString(OperatingMode mode)
{
    switch (mode)
    {
    case OperatingMode::Critical:
        return "Critical";
    case OperatingMode::Warning:
        return "Warning";
    default:
        return "Normal";
    }
}

float ChannelFilter::apply(float value)
{
    // Недостовірний відлік не потрапляє у вікно, щоб не спотворити наступні значення.
    if (isnan(value))
    {
        return NAN;
    }

    _window[_next] = value;
    _next = (_next + 1) % WindowSize;
    if (_count < WindowSize)
    {
        ++_count;
    }

    float sorted[WindowSize];
    memcpy(sorted, _window, sizeof(float) * _count);
    const float windowMedian = median(sorted, _count);

    float deviations[WindowSize];
    for (uint8_t i = 0; i < _count; ++i)
    {
        deviations[i] = fabsf(_window[i] - windowMedian);
    }
    const float sigma = MadToSigma * median(deviations, _count);

    float sum = 0.0f;
    for (uint8_t i = 0; i < _count; ++i)
    {
        const bool isOutlier = fabsf(_window[i] - windowMedian) > OutlierSigmas * sigma;
        sum += isOutlier ? windowMedian : _window[i];
    }

    return sum / _count;
}

SignalProcessor::SignalProcessor(const DeviceConfig& config)
    : _config(config)
{
}

ProcessedSample SignalProcessor::convert(const RawSample& raw) const
{
    return ProcessedSample{
        temperatureFromAdc(raw.temperatureAdc),
        voltageFromAdc(raw.voltageAdc),
        currentFromAdc(raw.currentAdc),
        fanRpmFromAdc(raw.fanAdc)};
}

ProcessedSample SignalProcessor::smooth(const ProcessedSample& sample)
{
    return ProcessedSample{
        _temperatureFilter.apply(sample.temperatureC),
        _voltageFilter.apply(sample.voltageV),
        _currentFilter.apply(sample.currentA),
        _fanFilter.apply(sample.fanRpm)};
}

OperatingMode SignalProcessor::classify(const ProcessedSample& sample) const
{
    OperatingMode mode = OperatingMode::Normal;
    mode = moreSevere(mode, classifyValue(sample.temperatureC, _config.temperatureC));
    mode = moreSevere(mode, classifyValue(sample.voltageV, _config.voltageV));
    mode = moreSevere(mode, classifyValue(sample.fanRpm, _config.fanRpm));
    return mode;
}

String SignalProcessor::describeDeviations(const ProcessedSample& sample) const
{
    struct Channel
    {
        const char* code;
        float value;
        const LocalThreshold& threshold;
    };

    const Channel channels[] = {
        {"T1", sample.temperatureC, _config.temperatureC},
        {"V1", sample.voltageV, _config.voltageV},
        {"F1", sample.fanRpm, _config.fanRpm}};

    String description;
    for (const Channel& channel : channels)
    {
        const OperatingMode mode = classifyValue(channel.value, channel.threshold);
        if (mode == OperatingMode::Normal)
        {
            continue;
        }

        if (!description.isEmpty())
        {
            description += ", ";
        }
        description += channel.code;
        description += ' ';
        description += toString(mode);
    }

    return description;
}

OperatingMode SignalProcessor::classifyValue(float value, const LocalThreshold& threshold)
{
    if (isnan(value))
    {
        return OperatingMode::Normal;
    }

    if (isBeyond(value, threshold.critical, threshold))
    {
        return OperatingMode::Critical;
    }

    return isBeyond(value, threshold.warning, threshold) ? OperatingMode::Warning : OperatingMode::Normal;
}

// Термістор увімкнено в дільник напруги з резистором, що дорівнює номінальному опору NTC,
// тому відношення опорів R/R0 = adc / (AdcMax - adc).
// Температура обчислюється за рівнянням з коефіцієнтом B (спрощене рівняння Стейнгарта–Гарта):
// 1/T = 1/T0 + ln(R/R0) / B.
float SignalProcessor::temperatureFromAdc(uint16_t adc) const
{
    // Крайні значення АЦП означають обрив або замикання датчика.
    if (adc == 0 || adc >= AdcMax)
    {
        return NAN;
    }

    const float resistanceRatio = adc / (AdcMax - adc);
    const float inverseKelvin = 1.0f / NtcReferenceK + logf(resistanceRatio) / _config.ntcBeta;
    return 1.0f / inverseKelvin - KelvinOffset;
}

float SignalProcessor::voltageFromAdc(uint16_t adc) const
{
    return adcToVolts(adc) * _config.voltageDividerRatio;
}

float SignalProcessor::currentFromAdc(uint16_t adc) const
{
    const float current = (adcToVolts(adc) - _config.currentZeroOffsetV) / _config.currentSensitivityVPerA;
    return current < 0.0f ? 0.0f : current;
}

float SignalProcessor::fanRpmFromAdc(uint16_t adc) const
{
    return adc / AdcMax * _config.fanMaxRpm;
}
