#pragma once

#include "Reading.h"

// Кільцевий буфер відліків на час відсутності зв'язку з сервером (SIR-2).
// Коли буфер заповнений, найстаріший відлік витісняється і враховується як втрачений:
// на сервері така втрата видна як пропуск у порядкових номерах seq.
class TelemetryBuffer
{
public:
    // 2048 відліків по 16 байт (32 КБ) — близько 42 хв роботи без зв'язку
    // при опитуванні 4 вузлів кожні 5 с.
    static constexpr size_t Capacity = 2048;

    void push(const Reading& reading);

    // Копіює до maxCount найстаріших відліків, не видаляючи їх.
    size_t peek(Reading* destination, size_t maxCount) const;

    // Видаляє найстаріші відліки після того, як сервер прийняв пакет.
    void drop(size_t count);

    size_t size() const;
    bool isEmpty() const;
    uint32_t droppedCount() const;

private:
    Reading _items[Capacity];
    size_t _head = 0;   // індекс найстарішого відліку
    size_t _count = 0;
    uint32_t _dropped = 0;
};

// Порядковий номер опитування, що зберігається між перезапусками пристрою.
//
// Запис у флеш-пам'ять на кожному відліку зношував би її, тому номери резервуються
// блоками: у NVS записується лише межа блоку. Після перезапуску нумерація продовжується
// з наступного блоку, а невикористаний залишок блоку на сервері виглядає як пропуск.
class SequenceCounter
{
public:
    static constexpr uint32_t ReserveBlock = 100;

    void begin();
    uint32_t next();

private:
    uint32_t _next = 0;
    uint32_t _reservedUntil = 0;

    void reserveBlock();
};
