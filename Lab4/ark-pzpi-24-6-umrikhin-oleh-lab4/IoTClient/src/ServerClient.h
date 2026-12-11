#pragma once

#include "DeviceConfig.h"
#include "Reading.h"
#include "RemoteConfiguration.h"
#include "TimeService.h"

enum class SendStatus
{
    Accepted,      // 2xx: запит виконано (для телеметрії — відліки можна видалити з буфера)
    Rejected,      // 400: пакет некоректний, повторне надсилання не допоможе
    Unauthorized,  // 401: недійсний ключ доступу пристрою
    NotReady,      // немає Wi-Fi або годинник ще не синхронізовано
    Failed         // мережева помилка або збій сервера: варто повторити пізніше
};

const char* toString(SendStatus status);

// Взаємодія з серверною частиною: Wi-Fi, POST /api/telemetry, POST /api/telemetry/heartbeat,
// GET /api/telemetry/config.
// Пристрій автентифікується ключем у заголовку X-Api-Key.
class ServerClient
{
public:
    // Розмір одного пакета; сервер приймає до 500 відліків.
    static constexpr size_t MaxBatchSize = 100;

    ServerClient(const DeviceConfig& config, const TimeService& timeService);

    void begin();
    bool isConnected() const;
    String localIp() const;

    SendStatus sendTelemetry(const Reading* readings, size_t count);
    SendStatus sendHeartbeat();
    SendStatus fetchConfiguration(RemoteConfiguration& configuration);

private:
    const DeviceConfig& _config;
    const TimeService& _timeService;

    String buildTelemetryBody(const Reading* readings, size_t count) const;
    int send(const char* method, const char* path, const String& body, String& response) const;
    static SendStatus statusFromHttpCode(int code, int successCode);
};
