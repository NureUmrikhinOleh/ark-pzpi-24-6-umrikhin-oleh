#include "BleService.h"

#include <ArduinoJson.h>
#include <math.h>

namespace
{
    // Власні UUID сервісу HealthGear і характеристики знімка.
    const BLEUUID ServiceUuid("6f1d0001-3c5e-4a8b-9f2d-6b1e2a7c4d10");
    const BLEUUID SnapshotUuid("6f1d0002-3c5e-4a8b-9f2d-6b1e2a7c4d10");

    // Ім'я в ефірі містить серійний номер, щоб інженер вибрав потрібний пристрій.
    constexpr const char* DeviceNamePrefix = "HG-";

    void addValue(JsonObject target, const char* key, float value)
    {
        // Недостовірний відлік передається як null: NaN не є допустимим значенням JSON.
        if (isnan(value))
        {
            target[key] = nullptr;
        }
        else
        {
            target[key] = serialized(String(value, 2));
        }
    }
}

BleService::BleService(const DeviceConfig& config)
    : _config(config)
{
}

void BleService::begin()
{
#ifdef HEALTHGEAR_SIMULATOR
    // Wokwi не емулює Bluetooth-контролер: його задача зависає і спрацьовує сторожовий таймер.
    Serial.println("[BLE] Disabled in the simulator build");
    return;
#endif

    const BTStatus status = BLE.begin(DeviceNamePrefix + _config.deviceSerial);
    if (!status)
    {
        Serial.printf("[BLE] Initialization failed: %s\r\n", status.toString());
        return;
    }

    // Пристрій не має клавіатури, тому PIN статичний і повідомляється інженеру з налаштувань.
    BLESecurity security = BLE.getSecurity();
    security.setStaticPassKey(_config.blePasskey);
    security.setIOCapability(BLEIOCapability::DisplayOnly);
    security.setAuthenticationMode(true, true, true);  // сполучення, MITM-захист, Secure Connections
    security.onAuthenticationComplete([](const BLEConnInfo& connection, bool success) {
        Serial.printf("[BLE] Pairing with %s %s\r\n",
                      connection.getAddress().toString().c_str(), success ? "succeeded" : "failed");
    });

    BLEServer server = BLE.createServer();
    server.onConnect([this](BLEServer, const BLEConnInfo& connection) {
        ++_connectedClients;
        Serial.printf("[BLE] Client connected: %s\r\n", connection.getAddress().toString().c_str());
    });
    server.onDisconnect([this](BLEServer, const BLEConnInfo&, uint8_t reason) {
        if (_connectedClients > 0)
        {
            --_connectedClients;
        }
        Serial.printf("[BLE] Client disconnected (reason 0x%02X)\r\n", reason);
        // Після відключення пристрій знову стає видимим для інших інженерів.
        BLE.startAdvertising();
    });

    BLEService service = server.createService(ServiceUuid);
    _snapshotCharacteristic = service.createCharacteristic(
        SnapshotUuid, BLEProperty::Read | BLEProperty::Notify, BLEPermission::ReadAuthenticated);
    _snapshotCharacteristic.setValue(String("{}"));

    if (!server.start())
    {
        Serial.println("[BLE] GATT server failed to start");
        return;
    }

    BLEAdvertising advertising = BLE.getAdvertising();
    advertising.addServiceUUID(ServiceUuid);
    if (!advertising.start())
    {
        Serial.println("[BLE] Advertising failed to start");
        return;
    }

    _started = true;
    Serial.printf("[BLE] Advertising as %s\r\n", BLE.getDeviceName().c_str());
}

bool BleService::isStarted() const
{
    return _started;
}

uint8_t BleService::connectedClients() const
{
    return _connectedClients;
}

void BleService::publish(const DeviceSnapshot& snapshot)
{
    if (!_started)
    {
        return;
    }

    // Значення оновлюється завжди, щоб читання повертало свіжий знімок;
    // сповіщення надсилаються лише підписаним клієнтам.
    _snapshotCharacteristic.setValue(buildSnapshotJson(snapshot));
    if (_snapshotCharacteristic.getSubscribedCount() > 0)
    {
        _snapshotCharacteristic.notify();
    }
}

// Приклад: {"serial":"SRV-0001","seq":42,"mode":"Warning","uptimeS":210,
//           "t1":72.40,"v1":11.95,"i1":1.20,"f1":2480,"buffer":12,"lost":0,"wifi":true,"utc":true}
String BleService::buildSnapshotJson(const DeviceSnapshot& snapshot) const
{
    JsonDocument document;
    JsonObject root = document.to<JsonObject>();

    root["serial"] = _config.deviceSerial;
    root["seq"] = snapshot.seq;
    root["mode"] = toString(snapshot.mode);
    root["uptimeS"] = millis() / 1000;
    addValue(root, "t1", snapshot.sample.temperatureC);
    addValue(root, "v1", snapshot.sample.voltageV);
    addValue(root, "i1", snapshot.sample.currentA);
    addValue(root, "f1", snapshot.sample.fanRpm);
    root["buffer"] = snapshot.bufferedReadings;
    root["lost"] = snapshot.lostReadings;
    root["wifi"] = snapshot.wifiConnected;
    root["utc"] = snapshot.timeSynchronized;

    String json;
    serializeJson(document, json);
    return json;
}
