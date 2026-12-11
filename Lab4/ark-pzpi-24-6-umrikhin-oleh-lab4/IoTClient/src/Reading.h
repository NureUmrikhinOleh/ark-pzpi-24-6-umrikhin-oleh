#pragma once

#include <Arduino.h>

// Сирий відлік усіх вузлів, знятий за одне опитування
struct RawSample
{
    uint16_t temperatureAdc;
    uint16_t voltageAdc;
    uint16_t currentAdc;
    uint16_t fanAdc;
};

// Оброблений відлік одного вузла, що очікує надсилання в пакеті POST /api/telemetry.
struct Reading
{
    const char* nodeCode;  // T1, V1, I1, F1
    uint32_t seq;          // порядковий номер опитування
    uint32_t takenAtMs;    // час вимірювання за millis(); у UTC переводиться під час надсилання
    float value;           // значення в одиницях СІ
};
