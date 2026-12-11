#pragma once

#include <Arduino.h>

// Порогове правило сервера для одного вузла вимірювання.
struct RemoteThreshold
{
    String nodeCode;
    float warning;
    float critical;
};

// Налаштування, які пристрій завантажує із сервера (GET /api/telemetry/config).
struct RemoteConfiguration
{
    static constexpr size_t MaxThresholds = 8;

    uint32_t telemetryIntervalSec = 0;
    RemoteThreshold thresholds[MaxThresholds];
    size_t thresholdCount = 0;
};
