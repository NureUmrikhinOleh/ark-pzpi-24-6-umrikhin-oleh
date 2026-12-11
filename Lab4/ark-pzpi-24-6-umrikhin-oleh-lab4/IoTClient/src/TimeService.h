#pragma once

#include <Arduino.h>

// Синхронізація годинника з NTP: сервер очікує час вимірювання в UTC.
//
// Відлік запам'ятовує лише millis() у момент вимірювання, а в UTC переводиться під час
// надсилання. Тому відліки, зняті до синхронізації годинника, теж отримують коректний час.
class TimeService
{
public:
    void begin();
    bool isSynchronized() const;

    // Записує час вимірювання у форматі ISO 8601 (2026-12-10T18:30:05.120Z).
    // Повертає false, якщо годинник ще не синхронізовано.
    bool formatUtc(uint32_t takenAtMs, char* destination, size_t size) const;

    static constexpr size_t TimestampLength = 25;

private:
    // Час до 01.01.2024 означає, що годинник ще не синхронізовано з NTP.
    static constexpr time_t MinValidEpoch = 1704067200;
};
