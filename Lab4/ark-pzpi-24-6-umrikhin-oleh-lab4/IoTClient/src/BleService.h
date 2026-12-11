#pragma once

#include <BLE.h>

#include <atomic>

#include "DeviceConfig.h"
#include "SignalProcessor.h"

// Знімок стану пристрою для мобільного застосунку інженера.
struct DeviceSnapshot
{
    uint32_t seq;
    ProcessedSample sample;
    OperatingMode mode;
    size_t bufferedReadings;
    uint32_t lostReadings;
    bool wifiConnected;
    bool timeSynchronized;
};

// Локальний канал BLE для інженера - миттєвий знімок параметрівтбез підключення до Інтернету.
//
class BleService
{
public:
    explicit BleService(const DeviceConfig& config);

    void begin();
    bool isStarted() const;
    uint8_t connectedClients() const;

    void publish(const DeviceSnapshot& snapshot);

private:
    const DeviceConfig& _config;
    BLECharacteristic _snapshotCharacteristic;
    bool _started = false;

    // Змінюється з потоку стека BLE, читається з основного циклу.
    std::atomic<uint8_t> _connectedClients{0};

    String buildSnapshotJson(const DeviceSnapshot& snapshot) const;
};
