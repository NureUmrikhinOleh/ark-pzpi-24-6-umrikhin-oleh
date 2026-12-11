#pragma once

#include "DeviceConfig.h"
#include "Reading.h"

enum class OperatingMode
{
    Normal,
    Warning,
    Critical
};

const char* toString(OperatingMode mode);

// Фізичні величини одного опитування в одиницях СІ.
// NAN означає, що відлік недостовірний (обрив або замикання датчика).
struct ProcessedSample
{
    float temperatureC;
    float voltageV;
    float currentA;
    float fanRpm;
};

// Фільтр Гемпеля з ковзним середнім для одного каналу.
// Значення, що відхиляється від медіани вікна більше ніж на K оцінок σ,
// вважається викидом і замінюється медіаною; результат — середнє виправленого вікна.
class ChannelFilter
{
public:
    static constexpr uint8_t WindowSize = 5;

    float apply(float value);

private:
    float _window[WindowSize] = {};
    uint8_t _count = 0;
    uint8_t _next = 0;
};

// Бізнес-логіка IoT-клієнта: математична обробка відліків.
class SignalProcessor
{
public:
    explicit SignalProcessor(const DeviceConfig& config);

    // Переводить значення АЦП у фізичні одиниці.
    ProcessedSample convert(const RawSample& raw) const;

    // Відкидає викиди та згладжує кожен канал.
    ProcessedSample smooth(const ProcessedSample& sample);

    // Локальна оцінка робочого режиму: найсерйозніший режим серед каналів.
    OperatingMode classify(const ProcessedSample& sample) const;

    // Перелік каналів поза нормою, наприклад "V1 Critical, F1 Critical"; порожній рядок, якщо все в нормі.
    String describeDeviations(const ProcessedSample& sample) const;

    static OperatingMode classifyValue(float value, const LocalThreshold& threshold);

private:
    const DeviceConfig& _config;
    ChannelFilter _temperatureFilter;
    ChannelFilter _voltageFilter;
    ChannelFilter _currentFilter;
    ChannelFilter _fanFilter;

    float temperatureFromAdc(uint16_t adc) const;
    float voltageFromAdc(uint16_t adc) const;
    float currentFromAdc(uint16_t adc) const;
    float fanRpmFromAdc(uint16_t adc) const;
};
