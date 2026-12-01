namespace HealthGear.Application.Common.Models;

/// <summary>
/// Одна сторінка результатів вибірки разом із загальною кількістю записів.
/// </summary>
/// <typeparam name="T">Тип елемента сторінки.</typeparam>
public record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize)
{
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}
