#pragma once

#include <Arduino.h>

struct LocalThreshold
{
    float warning;
    float critical;
};

// Налаштування IoT-клієнта. Зберігаються в енергонезалежній пам'яті (NVS).
struct DeviceConfig
{
    // Ідентифікація пристрою та локальний доступ інженера через BLE.
    String deviceSerial = "SRV-0001";
    uint32_t blePasskey = 123456;

    // Підключення до мережі та сервера.
    String wifiSsid = "Wokwi-GUEST";
    String wifiPassword = "";
    String serverUrl = "http://host.wokwi.internal:5261";
    String apiKey = "";
    String rootCaPem = "";                // сертифікат CA сервера для HTTPS

    // Розклад роботи.
    uint32_t sampleIntervalMs = 5000;
    uint32_t telemetryIntervalMs = 30000;
    uint32_t heartbeatIntervalMs = 60000;
    uint32_t configSyncIntervalMs = 600000; // завантаження порогів і інтервалу телеметрії із сервера

    // Калібрування каналів вимірювання.
    float ntcBeta = 3950.0f;              // коефіцієнт B термістора
    float voltageDividerRatio = 5.0f;     // коефіцієнт дільника напруги V1
    float currentSensitivityVPerA = 0.5f; // чутливість датчика струму I1
    float currentZeroOffsetV = 0.0f;      // вихід датчика струму за нульового струму
    float fanMaxRpm = 5000.0f;

    // Локальна оцінка режиму. Типові значення діють до першої синхронізації із сервером,
    // після неї — порогові правила сервера для вузлів T1, V1 і F1.
    LocalThreshold temperatureC = {70.0f, 85.0f};
    LocalThreshold voltageV = {11.4f, 10.8f};
    LocalThreshold fanRpm = {1000.0f, 500.0f};
};
