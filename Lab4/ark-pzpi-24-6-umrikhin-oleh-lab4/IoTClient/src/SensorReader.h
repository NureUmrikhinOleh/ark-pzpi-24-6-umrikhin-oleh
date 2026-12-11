#pragma once

#include "Reading.h"

// Опитування апаратних каналів вимірювання (SIR-1).
class SensorReader
{
public:
    void begin();

    // Знімає сирі значення АЦП усіх вузлів.
    RawSample read() const;

private:
    // Кілька вибірок поспіль зменшують шум АЦП ESP32.
    static constexpr uint8_t SamplesPerRead = 8;

    static uint16_t readAveraged(uint8_t pin);
};
