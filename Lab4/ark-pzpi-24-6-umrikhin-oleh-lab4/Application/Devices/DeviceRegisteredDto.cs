namespace HealthGear.Application.Devices;

/// <summary>
/// Результат реєстрації пристрою.
/// </summary>
/// <param name="Device">Зареєстрований пристрій.</param>
/// <param name="ApiKey">
/// Ключ доступу для прошивки ESP32. Показується лише один раз: у БД зберігається тільки його хеш.
/// </param>
public record DeviceRegisteredDto(DeviceDto Device, string ApiKey);
