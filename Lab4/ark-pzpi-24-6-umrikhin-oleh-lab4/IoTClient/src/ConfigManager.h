#pragma once

#include "DeviceConfig.h"
#include "RemoteConfiguration.h"

// Функції налаштування IoT-клієнта.
//
// Кожне налаштування описано рядком таблиці: ім'я (воно ж ключ у NVS), тип, допустимий
// діапазон і ознаки. Завантаження, збереження, перегляд і зміна працюють за таблицею,
// тому нове налаштування додається одним рядком без змін в обробниках команд.
class ConfigManager
{
public:
    ConfigManager();

    // Завантажує налаштування з NVS; відсутні значення лишаються типовими.
    void begin();

    const DeviceConfig& config() const;

    // Обробляє рядок консолі. Повертає false, якщо команду не розпізнано.
    bool handleCommand(const String& line);

    // Застосовує налаштування, завантажені із сервера. Змінені значення зберігаються в NVS,
    // тож без зв'язку діють останні отримані пороги. Повертає кількість змінених налаштувань.
    size_t applyRemote(const RemoteConfiguration& remote);

    // Чи очікується продовження багаторядкового введення сертифіката.
    bool isReadingCertificate() const;

    static void printHelp();

private:
    enum class SettingType
    {
        Text,
        UnsignedInt,
        Decimal
    };

    struct Setting
    {
        const char* name;
        SettingType type;
        void* target;
        float min;
        float max;
        bool isSecret;
        bool requiresRestart;
    };

    static constexpr size_t SettingCount = 21;

    DeviceConfig _config;
    Setting _settings[SettingCount];

    bool _readingCertificate = false;
    String _certificateDraft;

    const Setting* find(const String& name) const;
    bool parseAndAssign(const Setting& setting, const String& value);
    bool applyRemoteNumber(const char* name, float value);
    void save(const Setting& setting) const;
    void printSetting(const Setting& setting) const;

    void show() const;
    void set(const String& arguments);
    void reset();
    void appendCertificateLine(const String& line);
    void saveCertificate() const;
};
