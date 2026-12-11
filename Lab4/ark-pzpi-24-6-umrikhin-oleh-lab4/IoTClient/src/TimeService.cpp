#include "TimeService.h"

#include <sys/time.h>
#include <time.h>

void TimeService::begin()
{
    // Зсув часового поясу нульовий: пристрій працює лише з UTC,
    // а переведення в місцевий час виконує сервер за профілем користувача.
    configTime(0, 0, "pool.ntp.org", "time.google.com");
}

bool TimeService::isSynchronized() const
{
    return time(nullptr) >= MinValidEpoch;
}

bool TimeService::formatUtc(uint32_t takenAtMs, char* destination, size_t size) const
{
    if (!isSynchronized() || size < TimestampLength)
    {
        return false;
    }

    timeval now;
    gettimeofday(&now, nullptr);
    const int64_t nowEpochMs = static_cast<int64_t>(now.tv_sec) * 1000 + now.tv_usec / 1000;

    const uint32_t ageMs = millis() - takenAtMs;
    const int64_t takenEpochMs = nowEpochMs - ageMs;

    const time_t seconds = static_cast<time_t>(takenEpochMs / 1000);
    const int milliseconds = static_cast<int>(takenEpochMs % 1000);

    tm utc;
    gmtime_r(&seconds, &utc);

    const size_t length = strftime(destination, size, "%Y-%m-%dT%H:%M:%S", &utc);
    snprintf(destination + length, size - length, ".%03dZ", milliseconds);
    return true;
}
