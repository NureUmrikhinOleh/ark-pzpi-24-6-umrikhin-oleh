#pragma once

#include <Arduino.h>

// Піни вузлів вимірювання. Використовуються лише входи ADC1:
namespace Pins
{
    constexpr uint8_t TemperatureT1 = 34;
    constexpr uint8_t VoltageV1 = 35;
    constexpr uint8_t CurrentI1 = 32; 
    constexpr uint8_t FanF1 = 33;      
}
