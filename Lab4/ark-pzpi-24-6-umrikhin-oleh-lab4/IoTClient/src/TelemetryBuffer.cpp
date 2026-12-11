#include "TelemetryBuffer.h"

#include <Preferences.h>

namespace
{
    constexpr const char* NvsNamespace = "telemetry";
    constexpr const char* NvsSeqKey = "seqReserved";
}

void TelemetryBuffer::push(const Reading& reading)
{
    if (_count == Capacity)
    {
        // Буфер заповнений: витісняємо найстаріший відлік.
        _head = (_head + 1) % Capacity;
        --_count;
        ++_dropped;
    }

    _items[(_head + _count) % Capacity] = reading;
    ++_count;
}

size_t TelemetryBuffer::peek(Reading* destination, size_t maxCount) const
{
    const size_t count = min(maxCount, _count);
    for (size_t i = 0; i < count; ++i)
    {
        destination[i] = _items[(_head + i) % Capacity];
    }

    return count;
}

void TelemetryBuffer::drop(size_t count)
{
    count = min(count, _count);
    _head = (_head + count) % Capacity;
    _count -= count;
}

size_t TelemetryBuffer::size() const
{
    return _count;
}

bool TelemetryBuffer::isEmpty() const
{
    return _count == 0;
}

uint32_t TelemetryBuffer::droppedCount() const
{
    return _dropped;
}

void SequenceCounter::begin()
{
    Preferences preferences;
    preferences.begin(NvsNamespace, true);
    _next = preferences.getUInt(NvsSeqKey, 0);
    preferences.end();

    reserveBlock();
}

uint32_t SequenceCounter::next()
{
    if (_next >= _reservedUntil)
    {
        reserveBlock();
    }

    return _next++;
}

void SequenceCounter::reserveBlock()
{
    _reservedUntil = _next + ReserveBlock;

    Preferences preferences;
    preferences.begin(NvsNamespace, false);
    preferences.putUInt(NvsSeqKey, _reservedUntil);
    preferences.end();
}
