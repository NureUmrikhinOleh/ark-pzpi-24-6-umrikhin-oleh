// Мікропрограма IoT-клієнта HealthGear для ESP32.
//
// Цикл роботи: опитати датчики -> обробити -> покласти в буфер -> надіслати за розкладом.
// Пороги оцінки режиму й інтервал телеметрії періодично завантажуються із сервера.
// Цикл не блокується: кожна дія виконується, коли настав її час,
// а команди налаштування з Serial-консолі обробляються між ними.

#include <Arduino.h>
#include <math.h>

#include "BleService.h"
#include "ConfigManager.h"
#include "SensorReader.h"
#include "ServerClient.h"
#include "SignalProcessor.h"
#include "TelemetryBuffer.h"
#include "TimeService.h"

namespace
{
    // Після невдалого надсилання інтервал повтору подвоюється до цієї межі,
    // щоб недоступний сервер не перевантажувався запитами.
    constexpr uint32_t FirstRetryDelayMs = 5000;
    constexpr uint32_t MaxRetryDelayMs = 300000;

    // Якщо налаштування завантажити не вдалося, наступна спроба — через хвилину, а не через configSyncMs.
    constexpr uint32_t ConfigSyncRetryMs = 60000;

    constexpr size_t MaxCommandLength = 256;

    // Модулі отримують посилання на налаштування й одразу бачать зміни з консолі.
    ConfigManager configManager;
    const DeviceConfig& config = configManager.config();

    SensorReader sensorReader;
    SignalProcessor signalProcessor(config);
    TimeService timeService;
    TelemetryBuffer telemetryBuffer;
    SequenceCounter sequenceCounter;
    ServerClient serverClient(config, timeService);
    BleService bleService(config);

    Reading batch[ServerClient::MaxBatchSize];

    uint32_t lastSampleAt = 0;
    uint32_t lastSendAttemptAt = 0;
    uint32_t sendDelayMs = 0;
    uint32_t lastServerContactAt = 0;
    uint32_t lastConfigSyncAttemptAt = 0;
    uint32_t configSyncDelayMs = 0;
    bool isConfigSynced = false;
    bool wasConnected = false;
    String commandLine;

    void printStatus()
    {
        Serial.printf("  wifi           %s\r\n",
                      serverClient.isConnected() ? serverClient.localIp().c_str() : "disconnected");
        Serial.printf("  time           %s\r\n", timeService.isSynchronized() ? "synchronized (UTC)" : "not synchronized");
        Serial.printf("  buffer         %u / %u readings\r\n",
                      static_cast<unsigned>(telemetryBuffer.size()), static_cast<unsigned>(TelemetryBuffer::Capacity));
        Serial.printf("  lost           %lu readings\r\n", static_cast<unsigned long>(telemetryBuffer.droppedCount()));
        Serial.printf("  ble            %s, %u client(s)\r\n",
                      bleService.isStarted() ? "advertising" : "off", bleService.connectedClients());
        Serial.printf("  server config  %s\r\n", isConfigSynced ? "synchronized" : "not loaded, using local thresholds");
        Serial.printf("  next send in   %lu ms\r\n",
                      static_cast<unsigned long>(sendDelayMs - min(sendDelayMs, millis() - lastSendAttemptAt)));
    }

    void syncConfiguration(uint32_t now)
    {
        lastConfigSyncAttemptAt = now;

        RemoteConfiguration remote;
        const SendStatus status = serverClient.fetchConfiguration(remote);
        if (status != SendStatus::Accepted)
        {
            configSyncDelayMs = ConfigSyncRetryMs;
            return;
        }

        isConfigSynced = true;
        lastServerContactAt = now;
        configSyncDelayMs = config.configSyncIntervalMs;

        const size_t changed = configManager.applyRemote(remote);
        Serial.printf("[Config] Synchronized with server: %u rule(s), %u setting(s) changed\r\n",
                      static_cast<unsigned>(remote.thresholdCount), static_cast<unsigned>(changed));
    }

    void executeCommand(const String& line)
    {
        // Під час введення сертифіката кожен рядок належить сертифікату.
        if (!configManager.isReadingCertificate())
        {
            if (line == "status")
            {
                printStatus();
                return;
            }

            if (line == "sync")
            {
                syncConfiguration(millis());
                return;
            }

            if (line == "restart")
            {
                Serial.println("Restarting...");
                Serial.flush();
                ESP.restart();
            }
        }

        if (!configManager.handleCommand(line))
        {
            Serial.printf("Unknown command '%s'. Type 'help'\r\n", line.c_str());
        }
    }

    // Читає команду з Serial без блокування циклу.
    // Термінали завершують рядок по-різному (\r, \n або \r\n), тому кінцем команди
    // вважається будь-який із цих символів, а порожні рядки пропускаються.
    // Введені символи повторюються у вивід, бо термінал Wokwi їх не показує.
    void pollConsole()
    {
        while (Serial.available() > 0)
        {
            const char symbol = static_cast<char>(Serial.read());

            if (symbol == '\r' || symbol == '\n')
            {
                commandLine.trim();
                if (!commandLine.isEmpty())
                {
                    Serial.println();
                    executeCommand(commandLine);
                }
                commandLine = "";
                continue;
            }

            const bool isBackspace = symbol == '\b' || symbol == 0x7F;
            if (isBackspace)
            {
                if (!commandLine.isEmpty())
                {
                    commandLine.remove(commandLine.length() - 1);
                    Serial.print("\b \b");
                }
                continue;
            }

            if (isPrintable(symbol) && commandLine.length() < MaxCommandLength)
            {
                commandLine += symbol;
                Serial.print(symbol);
            }
        }
    }

    void printSample(const ProcessedSample& sample, OperatingMode mode, uint32_t seq)
    {
        // Поруч із режимом виводяться канали, що його спричинили: режим пристрою — найгірший серед каналів.
        const String deviations = signalProcessor.describeDeviations(sample);
        Serial.printf(
            "[Sample] seq=%lu T1=%6.2f C  V1=%5.2f V  I1=%5.2f A  F1=%5.0f rpm | %s%s%s%s | buffer=%u lost=%lu\r\n",
            static_cast<unsigned long>(seq), sample.temperatureC, sample.voltageV, sample.currentA, sample.fanRpm,
            toString(mode), deviations.isEmpty() ? "" : " (", deviations.c_str(), deviations.isEmpty() ? "" : ")",
            static_cast<unsigned>(telemetryBuffer.size()),
            static_cast<unsigned long>(telemetryBuffer.droppedCount()));
    }

    void enqueue(const char* nodeCode, uint32_t seq, uint32_t takenAtMs, float value)
    {
        // Недостовірний відлік не надсилається: сервер побачить його як пропуск у seq.
        if (!isnan(value))
        {
            telemetryBuffer.push(Reading{nodeCode, seq, takenAtMs, value});
        }
    }

    void takeSample(uint32_t now)
    {
        const ProcessedSample sample = signalProcessor.smooth(signalProcessor.convert(sensorReader.read()));
        const uint32_t seq = sequenceCounter.next();

        enqueue("T1", seq, now, sample.temperatureC);
        enqueue("V1", seq, now, sample.voltageV);
        enqueue("I1", seq, now, sample.currentA);
        enqueue("F1", seq, now, sample.fanRpm);

        const OperatingMode mode = signalProcessor.classify(sample);
        printSample(sample, mode, seq);

        bleService.publish(DeviceSnapshot{
            seq,
            sample,
            mode,
            telemetryBuffer.size(),
            telemetryBuffer.droppedCount(),
            serverClient.isConnected(),
            timeService.isSynchronized()});
    }

    void sendTelemetry(uint32_t now)
    {
        lastSendAttemptAt = now;

        const size_t count = telemetryBuffer.peek(batch, ServerClient::MaxBatchSize);
        const SendStatus status = serverClient.sendTelemetry(batch, count);

        switch (status)
        {
        case SendStatus::Accepted:
            telemetryBuffer.drop(count);
            lastServerContactAt = now;
            // Якщо в буфері залишилися відліки, наступний пакет надсилається одразу.
            sendDelayMs = telemetryBuffer.isEmpty() ? config.telemetryIntervalMs : 0;
            break;

        case SendStatus::Rejected:
            // Повторне надсилання некоректного пакета не допоможе й заблокує буфер.
            telemetryBuffer.drop(count);
            sendDelayMs = 0;
            break;

        case SendStatus::NotReady:
            sendDelayMs = FirstRetryDelayMs;
            break;

        default:
            sendDelayMs = sendDelayMs < FirstRetryDelayMs
                ? FirstRetryDelayMs
                : min(sendDelayMs * 2, MaxRetryDelayMs);
            Serial.printf("[Telemetry] Next attempt in %lu s\r\n", static_cast<unsigned long>(sendDelayMs / 1000));
            break;
        }
    }

    void sendHeartbeatIfIdle(uint32_t now)
    {
        // Пакет телеметрії сам підтверджує присутність, тому сигнал потрібен лише під час простою.
        if (now - lastServerContactAt < config.heartbeatIntervalMs)
        {
            return;
        }

        lastServerContactAt = now;
        serverClient.sendHeartbeat();
    }

    void reportConnectionChange()
    {
        const bool connected = serverClient.isConnected();
        if (connected == wasConnected)
        {
            return;
        }

        wasConnected = connected;
        if (connected)
        {
            Serial.printf("[WiFi] Connected, IP %s\r\n", serverClient.localIp().c_str());
        }
        else
        {
            Serial.println("[WiFi] Disconnected");
        }
    }
}

void setup()
{
    Serial.begin(115200);
    Serial.println("HealthGear IoT client started. Type 'help' for commands");

    // Налаштування завантажуються першими: від них залежать Wi-Fi та решта модулів.
    configManager.begin();
    sensorReader.begin();
    sequenceCounter.begin();
    serverClient.begin();
    bleService.begin();
    timeService.begin();

    if (config.apiKey.isEmpty())
    {
        Serial.println("[Config] API key is not set: use 'set apiKey <key>'");
    }
}

void loop()
{
    pollConsole();

    const uint32_t now = millis();

    reportConnectionChange();

    if (now - lastSampleAt >= config.sampleIntervalMs)
    {
        lastSampleAt = now;
        takeSample(now);
    }

    if (!telemetryBuffer.isEmpty() && now - lastSendAttemptAt >= sendDelayMs)
    {
        sendTelemetry(now);
    }

    if (serverClient.isConnected())
    {
        // Налаштування запитуються одразу після підключення, далі — кожні configSyncMs.
        if (!config.apiKey.isEmpty() && now - lastConfigSyncAttemptAt >= configSyncDelayMs)
        {
            syncConfiguration(now);
        }

        sendHeartbeatIfIdle(now);
    }
}
