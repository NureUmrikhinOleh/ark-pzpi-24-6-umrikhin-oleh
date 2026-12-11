#include "SensorReader.h"

#include "Pins.h"

void SensorReader::begin()
{
    analogReadResolution(12);

    // Послаблення 11 дБ дає діапазон вимірювання приблизно 0..3,3 В.
    analogSetAttenuation(ADC_11db);

    pinMode(Pins::TemperatureT1, INPUT);
    pinMode(Pins::VoltageV1, INPUT);
    pinMode(Pins::CurrentI1, INPUT);
    pinMode(Pins::FanF1, INPUT);
}

RawSample SensorReader::read() const
{
    return RawSample{
        readAveraged(Pins::TemperatureT1),
        readAveraged(Pins::VoltageV1),
        readAveraged(Pins::CurrentI1),
        readAveraged(Pins::FanF1)};
}

uint16_t SensorReader::readAveraged(uint8_t pin)
{
    uint32_t sum = 0;
    for (uint8_t i = 0; i < SamplesPerRead; ++i)
    {
        sum += analogRead(pin);
    }

    return static_cast<uint16_t>(sum / SamplesPerRead);
}
