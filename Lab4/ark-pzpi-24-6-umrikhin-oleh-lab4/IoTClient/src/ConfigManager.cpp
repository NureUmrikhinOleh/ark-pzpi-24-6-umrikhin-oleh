#include "ConfigManager.h"

#include <Preferences.h>
#include <math.h>
#include <stdlib.h>

namespace
{
    constexpr const char* NvsNamespace = "config";
    constexpr const char* CertificateKey = "rootCa";
    constexpr const char* CertificateEnd = "-----END CERTIFICATE-----";
    constexpr size_t MaxCertificateLength = 4000;

    // Відповідність вузлів сервера локальним порогам: вузол -> імена налаштувань.
    struct NodeThresholdSettings
    {
        const char* nodeCode;
        const char* warningSetting;
        const char* criticalSetting;
    };

    constexpr NodeThresholdSettings NodeThresholds[] = {
        {"T1", "tempWarn", "tempCrit"},
        {"V1", "voltWarn", "voltCrit"},
        {"F1", "fanWarn", "fanCrit"}};

    // Значення із сервера порівнюються з допуском: decimal сервера не завжди точно подається у float.
    constexpr float RemoteValueTolerance = 0.0005f;

    // Секрет виводиться лише останніми символами, щоб його можна було впізнати.
    constexpr unsigned VisibleSecretChars = 4;

    String maskSecret(const String& value)
    {
        if (value.isEmpty())
        {
            return "(not set)";
        }

        return value.length() <= VisibleSecretChars
            ? String("****")
            : "****" + value.substring(value.length() - VisibleSecretChars);
    }

    bool parseUnsigned(const String& text, uint32_t& result)
    {
        if (text.isEmpty() || text[0] == '-')
        {
            return false;
        }

        char* end = nullptr;
        result = strtoul(text.c_str(), &end, 10);
        return *end == '\0';
    }

    bool parseFloat(const String& text, float& result)
    {
        if (text.isEmpty())
        {
            return false;
        }

        char* end = nullptr;
        result = strtof(text.c_str(), &end);
        return *end == '\0' && !isnan(result) && !isinf(result);
    }
}

ConfigManager::ConfigManager()
    : _settings{
          // Ім'я                  Тип                       Поле                              Мін.     Макс.        Секрет Перезапуск
          {"deviceSerial", SettingType::Text,        &_config.deviceSerial,               1,       30,          false, true},
          {"blePasskey",   SettingType::UnsignedInt, &_config.blePasskey,                 100000,  999999,      true,  true},
          {"wifiSsid",     SettingType::Text,        &_config.wifiSsid,                   1,       32,          false, true},
          {"wifiPassword", SettingType::Text,        &_config.wifiPassword,               0,       64,          true,  true},
          {"serverUrl",    SettingType::Text,        &_config.serverUrl,                  10,      200,         false, false},
          {"apiKey",       SettingType::Text,        &_config.apiKey,                     1,       128,         true,  false},
          {"sampleMs",     SettingType::UnsignedInt, &_config.sampleIntervalMs,           1000,    3600000,     false, false},
          {"telemetryMs",  SettingType::UnsignedInt, &_config.telemetryIntervalMs,        5000,    3600000,     false, false},
          {"heartbeatMs",  SettingType::UnsignedInt, &_config.heartbeatIntervalMs,        10000,   3600000,     false, false},
          {"configSyncMs", SettingType::UnsignedInt, &_config.configSyncIntervalMs,       60000,   86400000,    false, false},
          {"ntcBeta",      SettingType::Decimal,     &_config.ntcBeta,                    1000,    10000,       false, false},
          {"voltDivider",  SettingType::Decimal,     &_config.voltageDividerRatio,        1,       100,         false, false},
          {"currSens",     SettingType::Decimal,     &_config.currentSensitivityVPerA,    0.001f,  10,          false, false},
          {"currZeroV",    SettingType::Decimal,     &_config.currentZeroOffsetV,         0,       3.3f,        false, false},
          {"fanMaxRpm",    SettingType::Decimal,     &_config.fanMaxRpm,                  100,     50000,       false, false},
          {"tempWarn",     SettingType::Decimal,     &_config.temperatureC.warning,       -50,     200,         false, false},
          {"tempCrit",     SettingType::Decimal,     &_config.temperatureC.critical,      -50,     200,         false, false},
          {"voltWarn",     SettingType::Decimal,     &_config.voltageV.warning,           0,       100,         false, false},
          {"voltCrit",     SettingType::Decimal,     &_config.voltageV.critical,          0,       100,         false, false},
          {"fanWarn",      SettingType::Decimal,     &_config.fanRpm.warning,             0,       50000,       false, false},
          {"fanCrit",      SettingType::Decimal,     &_config.fanRpm.critical,            0,       50000,       false, false}}
{
}

void ConfigManager::begin()
{
    Preferences preferences;
    preferences.begin(NvsNamespace, true); //відкриття сховища налаштувань

    for (const Setting& setting : _settings)
    {
        if (!preferences.isKey(setting.name))
        {
            continue;
        }

        switch (setting.type)
        {
        case SettingType::Text:
            *static_cast<String*>(setting.target) = preferences.getString(setting.name);
            break;
        case SettingType::UnsignedInt:
            *static_cast<uint32_t*>(setting.target) = preferences.getUInt(setting.name);
            break;
        case SettingType::Decimal:
            *static_cast<float*>(setting.target) = preferences.getFloat(setting.name);
            break;
        }
    }

    if (preferences.isKey(CertificateKey))
    {
        _config.rootCaPem = preferences.getString(CertificateKey);
    }

    preferences.end();
}

const DeviceConfig& ConfigManager::config() const
{
    return _config;
}

bool ConfigManager::isReadingCertificate() const
{
    return _readingCertificate;
}

bool ConfigManager::handleCommand(const String& line)
{
    if (_readingCertificate)
    {
        appendCertificateLine(line);
        return true;
    }

    if (line == "help")
    {
        printHelp();
    }
    else if (line == "show")
    {
        show();
    }
    else if (line.startsWith("set "))
    {
        set(line.substring(4));
    }
    else if (line == "reset")
    {
        reset();
    }
    else if (line == "cert set")
    {
        _readingCertificate = true;
        _certificateDraft = "";
        Serial.println("[Config] Paste the CA certificate in PEM format");
    }
    else if (line == "cert clear")
    {
        _config.rootCaPem = "";
        saveCertificate();
        Serial.println("[Config] CA certificate removed: HTTPS server will not be verified");
    }
    else
    {
        return false;
    }

    return true;
}

void ConfigManager::printHelp()
{
    Serial.println(
        "Commands:\r\n"
        "  show                  show current settings\r\n"
        "  set <name> <value>    change a setting and save it to NVS\r\n"
        "  reset                 restore default settings\r\n"
        "  cert set | cert clear set or remove the server CA certificate (PEM)\r\n"
        "  status                show connection and buffer state\r\n"
        "  sync                  load thresholds from the server now\r\n"
        "  restart               restart the device\r\n"
        "  help                  show this list");
}

size_t ConfigManager::applyRemote(const RemoteConfiguration& remote)
{
    size_t changed = 0;

    if (remote.telemetryIntervalSec > 0 && applyRemoteNumber("telemetryMs", remote.telemetryIntervalSec * 1000.0f))
    {
        ++changed;
    }

    for (size_t i = 0; i < remote.thresholdCount; ++i)
    {
        const RemoteThreshold& threshold = remote.thresholds[i];
        for (const NodeThresholdSettings& node : NodeThresholds)
        {
            if (!threshold.nodeCode.equalsIgnoreCase(node.nodeCode))
            {
                continue;
            }

            changed += applyRemoteNumber(node.warningSetting, threshold.warning) ? 1 : 0;
            changed += applyRemoteNumber(node.criticalSetting, threshold.critical) ? 1 : 0;
        }
    }

    return changed;
}

// Присвоює числове налаштування, якщо значення допустиме й відрізняється від поточного.
// Незмінені значення не записуються, щоб не зношувати флеш-пам'ять NVS.
bool ConfigManager::applyRemoteNumber(const char* name, float value)
{
    const Setting* setting = find(name);
    if (setting == nullptr || setting->type == SettingType::Text
        || isnan(value) || value < setting->min || value > setting->max)
    {
        return false;
    }

    if (setting->type == SettingType::UnsignedInt)
    {
        uint32_t& target = *static_cast<uint32_t*>(setting->target);
        const uint32_t number = static_cast<uint32_t>(lroundf(value));
        if (target == number)
        {
            return false;
        }
        target = number;
    }
    else
    {
        float& target = *static_cast<float*>(setting->target);
        if (fabsf(target - value) < RemoteValueTolerance)
        {
            return false;
        }
        target = value;
    }

    save(*setting);
    Serial.print("[Config] From server:");
    printSetting(*setting);
    return true;
}

const ConfigManager::Setting* ConfigManager::find(const String& name) const
{
    for (const Setting& setting : _settings)
    {
        if (name.equalsIgnoreCase(setting.name))
        {
            return &setting;
        }
    }

    return nullptr;
}

void ConfigManager::show() const
{
    for (const Setting& setting : _settings)
    {
        printSetting(setting);
    }

    Serial.printf("  %-14s %s\r\n", "rootCa",
                  _config.rootCaPem.isEmpty() ? "(not set)" : "set");
}

void ConfigManager::printSetting(const Setting& setting) const
{
    switch (setting.type)
    {
    case SettingType::Text:
    {
        const String& value = *static_cast<const String*>(setting.target);
        Serial.printf("  %-14s %s\r\n", setting.name, setting.isSecret ? maskSecret(value).c_str() : value.c_str());
        break;
    }
    case SettingType::UnsignedInt:
        if (setting.isSecret)
        {
            Serial.printf("  %-14s ******\r\n", setting.name);
        }
        else
        {
            Serial.printf("  %-14s %lu\r\n", setting.name,
                          static_cast<unsigned long>(*static_cast<const uint32_t*>(setting.target)));
        }
        break;
    case SettingType::Decimal:
        Serial.printf("  %-14s %.3f\r\n", setting.name, *static_cast<const float*>(setting.target));
        break;
    }
}

void ConfigManager::set(const String& arguments)
{
    // Значення — усе після першого пробілу: пароль Wi-Fi може містити пробіли.
    const int separator = arguments.indexOf(' ');
    const String name = separator < 0 ? arguments : arguments.substring(0, separator);
    const String value = separator < 0 ? String() : arguments.substring(separator + 1);

    const Setting* setting = find(name);
    if (setting == nullptr)
    {
        Serial.printf("[Config] Unknown setting '%s'. Use 'show' to list settings\r\n", name.c_str());
        return;
    }

    if (!parseAndAssign(*setting, value))
    {
        Serial.printf("[Config] Invalid value for %s: allowed range %.3f..%.3f%s\r\n",
                      setting->name, setting->min, setting->max,
                      setting->type == SettingType::Text ? " characters" : "");
        return;
    }

    save(*setting);
    printSetting(*setting);

    if (setting->requiresRestart)
    {
        Serial.println("[Config] Saved. Type 'restart' to apply");
    }
}

bool ConfigManager::parseAndAssign(const Setting& setting, const String& value)
{
    switch (setting.type)
    {
    case SettingType::Text:
    {
        if (value.length() < setting.min || value.length() > setting.max)
        {
            return false;
        }

        if (setting.target == &_config.serverUrl
            && !value.startsWith("http://") && !value.startsWith("https://"))
        {
            return false;
        }

        *static_cast<String*>(setting.target) = value;
        return true;
    }
    case SettingType::UnsignedInt:
    {
        uint32_t number = 0;
        if (!parseUnsigned(value, number) || number < setting.min || number > setting.max)
        {
            return false;
        }

        *static_cast<uint32_t*>(setting.target) = number;
        return true;
    }
    case SettingType::Decimal:
    {
        float number = 0;
        if (!parseFloat(value, number) || number < setting.min || number > setting.max)
        {
            return false;
        }

        *static_cast<float*>(setting.target) = number;
        return true;
    }
    }

    return false;
}

void ConfigManager::save(const Setting& setting) const
{
    Preferences preferences;
    preferences.begin(NvsNamespace, false);

    switch (setting.type)
    {
    case SettingType::Text:
        preferences.putString(setting.name, *static_cast<const String*>(setting.target));
        break;
    case SettingType::UnsignedInt:
        preferences.putUInt(setting.name, *static_cast<const uint32_t*>(setting.target));
        break;
    case SettingType::Decimal:
        preferences.putFloat(setting.name, *static_cast<const float*>(setting.target));
        break;
    }

    preferences.end();
}

void ConfigManager::reset()
{
    Preferences preferences;
    preferences.begin(NvsNamespace, false);
    preferences.clear();
    preferences.end();

    // Поля перезаписуються на місці: інші модулі зберігають посилання на цю структуру.
    _config = DeviceConfig();
    Serial.println("[Config] Default settings restored. Type 'restart' to apply Wi-Fi settings");
}

void ConfigManager::appendCertificateLine(const String& line)
{
    _certificateDraft += line;
    _certificateDraft += '\n';

    if (_certificateDraft.length() > MaxCertificateLength)
    {
        _readingCertificate = false;
        _certificateDraft = "";
        Serial.println("[Config] Certificate is too long, input cancelled");
        return;
    }

    if (line != CertificateEnd)
    {
        return;
    }

    _readingCertificate = false;
    if (!_certificateDraft.startsWith("-----BEGIN CERTIFICATE-----"))
    {
        Serial.println("[Config] Not a PEM certificate, input cancelled");
        return;
    }

    _config.rootCaPem = _certificateDraft;
    saveCertificate();
    Serial.printf("[Config] CA certificate saved (%u bytes)\r\n", static_cast<unsigned>(_config.rootCaPem.length()));
}

void ConfigManager::saveCertificate() const
{
    Preferences preferences;
    preferences.begin(NvsNamespace, false);
    preferences.putString(CertificateKey, _config.rootCaPem);
    preferences.end();
}
