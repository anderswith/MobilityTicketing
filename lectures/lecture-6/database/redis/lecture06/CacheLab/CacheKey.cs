using System.Globalization;

public static class CacheKey
{
    // Escaper specialtegn i nøglens enkelte dele.
    private static string Part(string value) =>
        Uri.EscapeDataString(value);

    // Konverterer tidspunktet til et ensartet UTC-format.
    private static string Instant(DateTimeOffset value) =>
        value.UtcDateTime.ToString("O", CultureInfo.InvariantCulture);

    public static string Build(
        string cityId,
        string fromStopId,
        string toStopId,
        DateTimeOffset start,
        DateTimeOffset end)
    {
        // Validerer ID'er.
        if (string.IsNullOrWhiteSpace(cityId) ||
            string.IsNullOrWhiteSpace(fromStopId) ||
            string.IsNullOrWhiteSpace(toStopId))
        {
            throw new ArgumentException("IDs must not be empty");
        }

        // Validerer tidsintervallet.
        if (end <= start)
        {
            throw new ArgumentException("Invalid time interval");
        }

        // Genererer den komplette cache key.
        return $"search:LAB06:v2:{Part(cityId)}:{Part(fromStopId)}:{Part(toStopId)}:{Part(Instant(start))}:{Part(Instant(end))}";
    }
}
