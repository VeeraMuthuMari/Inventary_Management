namespace Inventory.Core.Helpers;

public static class DateTimeHelper
{
    public static DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
    public static DateTimeOffset StartOfUtcDay(DateTimeOffset value) => new(value.UtcDateTime.Date, TimeSpan.Zero);
}

public static class NumberHelper
{
    public static decimal Round(decimal value, int decimalPlaces = 2) =>
        decimal.Round(value, decimalPlaces, MidpointRounding.AwayFromZero);
}

public static class StringHelper
{
    public static string Normalize(string? value) => value?.Trim() ?? string.Empty;
    public static string? NullIfWhiteSpace(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

public static class SqlHelper
{
    private static readonly HashSet<string> AllowedDirections = new(StringComparer.OrdinalIgnoreCase) { "ASC", "DESC" };

    public static string SortDirection(string? direction) =>
        AllowedDirections.Contains(direction ?? string.Empty) ? direction!.ToUpperInvariant() : "ASC";

    public static string ValidateIdentifier(string identifier, IReadOnlyCollection<string> allowedIdentifiers)
    {
        if (!allowedIdentifiers.Contains(identifier, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException("The sort column is not allowed.", nameof(identifier));
        return allowedIdentifiers.Single(value => value.Equals(identifier, StringComparison.OrdinalIgnoreCase));
    }
}

public static class PaginationHelper
{
    public static int CalculateOffset(int pageNumber, int pageSize) =>
        (Math.Max(pageNumber, 1) - 1) * Math.Clamp(pageSize, 1, 500);
}
