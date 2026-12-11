#include "ServerClient.h"

#include <ArduinoJson.h>
#include <HTTPClient.h>
#include <WiFi.h>
#include <WiFiClientSecure.h>

#include <memory>

namespace
{
    constexpr const char* TelemetryPath = "/api/telemetry";
    constexpr const char* HeartbeatPath = "/api/telemetry/heartbeat";
    constexpr const char* ConfigurationPath = "/api/telemetry/config";
    constexpr uint16_t HttpTimeoutMs = 10000;

    // Мережа Wokwi-GUEST працює на 6-му каналі: явний канал прискорює підключення в симуляторі.
    constexpr int32_t WokwiWifiChannel = 6;
}

const char* toString(SendStatus status)
{
    switch (status)
    {
    case SendStatus::Accepted:
        return "Accepted";
    case SendStatus::Rejected:
        return "Rejected";
    case SendStatus::Unauthorized:
        return "Unauthorized";
    case SendStatus::NotReady:
        return "NotReady";
    default:
        return "Failed";
    }
}

ServerClient::ServerClient(const DeviceConfig& config, const TimeService& timeService)
    : _config(config), _timeService(timeService)
{
}

void ServerClient::begin()
{
    WiFi.mode(WIFI_STA);
    WiFi.setAutoReconnect(true);

    if (_config.wifiSsid == "Wokwi-GUEST")
    {
        WiFi.begin(_config.wifiSsid.c_str(), _config.wifiPassword.c_str(), WokwiWifiChannel);
    }
    else
    {
        WiFi.begin(_config.wifiSsid.c_str(), _config.wifiPassword.c_str());
    }

    Serial.printf("[WiFi] Connecting to %s\r\n", _config.wifiSsid.c_str());
}

bool ServerClient::isConnected() const
{
    return WiFi.status() == WL_CONNECTED;
}

String ServerClient::localIp() const
{
    return WiFi.localIP().toString();
}

SendStatus ServerClient::sendTelemetry(const Reading* readings, size_t count)
{
    if (!isConnected() || !_timeService.isSynchronized())
    {
        return SendStatus::NotReady;
    }

    String response;
    const int code = send("POST", TelemetryPath, buildTelemetryBody(readings, count), response);
    const SendStatus status = statusFromHttpCode(code, 202);

    if (status == SendStatus::Accepted)
    {
        // Сервер відхиляє некоректні відліки поодинці й повідомляє їх кількість.
        JsonDocument result;
        if (deserializeJson(result, response) == DeserializationError::Ok)
        {
            Serial.printf("[Telemetry] Accepted %d, rejected %d\r\n",
                          result["acceptedCount"].as<int>(), result["rejectedCount"].as<int>());
        }
    }
    else
    {
        Serial.printf("[Telemetry] HTTP %d (%s) %s\r\n", code, toString(status), response.c_str());
    }

    return status;
}

SendStatus ServerClient::sendHeartbeat()
{
    if (!isConnected())
    {
        return SendStatus::NotReady;
    }

    String response;
    const int code = send("POST", HeartbeatPath, String(), response);
    const SendStatus status = statusFromHttpCode(code, 204);
    Serial.printf("[Heartbeat] HTTP %d (%s)\r\n", code, toString(status));
    return status;
}

SendStatus ServerClient::fetchConfiguration(RemoteConfiguration& configuration)
{
    if (!isConnected())
    {
        return SendStatus::NotReady;
    }

    String response;
    const int code = send("GET", ConfigurationPath, String(), response);
    const SendStatus status = statusFromHttpCode(code, 200);
    if (status != SendStatus::Accepted)
    {
        Serial.printf("[Config] Sync HTTP %d (%s)\r\n", code, toString(status));
        return status;
    }

    // {"telemetryIntervalSec":60,"thresholds":[{"nodeCode":"T1","warningValue":70,"criticalValue":85,...}]}
    JsonDocument document;
    if (deserializeJson(document, response) != DeserializationError::Ok)
    {
        Serial.println("[Config] Sync failed: invalid server response");
        return SendStatus::Failed;
    }

    configuration = RemoteConfiguration();
    configuration.telemetryIntervalSec = document["telemetryIntervalSec"] | 0u;

    for (JsonObject item : document["thresholds"].as<JsonArray>())
    {
        if (configuration.thresholdCount == RemoteConfiguration::MaxThresholds)
        {
            break;
        }

        RemoteThreshold& threshold = configuration.thresholds[configuration.thresholdCount++];
        threshold.nodeCode = item["nodeCode"] | "";
        threshold.warning = item["warningValue"] | NAN;
        threshold.critical = item["criticalValue"] | NAN;
    }

    return status;
}

// Формує тіло запиту {"readings":[{"nodeCode":"T1","seq":1,"measuredAt":"...","value":45.12}]}.
String ServerClient::buildTelemetryBody(const Reading* readings, size_t count) const
{
    JsonDocument document;
    JsonArray items = document["readings"].to<JsonArray>();

    char timestamp[TimeService::TimestampLength];
    for (size_t i = 0; i < count; ++i)
    {
        const Reading& reading = readings[i];
        _timeService.formatUtc(reading.takenAtMs, timestamp, sizeof(timestamp));

        JsonObject item = items.add<JsonObject>();
        item["nodeCode"] = reading.nodeCode;
        item["seq"] = reading.seq;
        item["measuredAt"] = timestamp;
        // Три знаки після коми достатні для всіх метрик і не додають шуму float.
        item["value"] = serialized(String(reading.value, 3));
    }

    String body;
    serializeJson(document, body);
    return body;
}

int ServerClient::send(const char* method, const char* path, const String& body, String& response) const
{
    const String url = _config.serverUrl + path;

    // Клієнт TCP має існувати довше за HTTPClient, тому створюється першим.
    std::unique_ptr<WiFiClient> transport;
    if (url.startsWith("https://"))
    {
        auto secure = std::make_unique<WiFiClientSecure>();
        if (_config.rootCaPem.isEmpty())
        {
            // Без сертифіката CA сервер не перевіряється: допустимо лише для розробки.
            secure->setInsecure();
        }
        else
        {
            secure->setCACert(_config.rootCaPem.c_str());
        }
        transport = std::move(secure);
    }
    else
    {
        transport = std::make_unique<WiFiClient>();
    }

    HTTPClient http;
    if (!http.begin(*transport, url))
    {
        return HTTPC_ERROR_CONNECTION_REFUSED;
    }

    http.setTimeout(HttpTimeoutMs);
    http.addHeader("Content-Type", "application/json");
    http.addHeader("X-Api-Key", _config.apiKey);

    const int code = http.sendRequest(method, body);
    if (code > 0)
    {
        response = http.getString();
    }

    http.end();
    return code;
}

SendStatus ServerClient::statusFromHttpCode(int code, int successCode)
{
    if (code == successCode)
    {
        return SendStatus::Accepted;
    }

    switch (code)
    {
    case 400:
        return SendStatus::Rejected;
    case 401:
        return SendStatus::Unauthorized;
    default:
        // Від'ємні коди HTTPClient — мережеві помилки; 5xx — тимчасовий збій сервера.
        return SendStatus::Failed;
    }
}
