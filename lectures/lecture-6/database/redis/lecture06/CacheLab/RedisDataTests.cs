using StackExchange.Redis;

public static class RedisDataTests
{
    private const string RouteKey = "route:LAB06:LINE-M2";
    private const string StopKey = "stop:LAB06:STOP-NORREPORT";

    public static async Task TestRouteInformation(IDatabase cache)
    {
        Console.WriteLine("\nTest - Route information");

        // Eksempel på ruteinformation i JSON-format.
        const string routeValue = """
                                  {
                                      "routeId": "LINE-M2",
                                      "cityId": "CPH",
                                      "name": "Metro M2"
                                  }
                                  """;

        try
        {
            // Gemmer ruteinformationen med en TTL på 24 timer.
            var stored = await cache.StringSetAsync(
                RouteKey, routeValue, TimeSpan.FromHours(24));

            Console.WriteLine($"Stored: {stored}");

            // Henter ruteinformationen fra Redis.
            var retrieved = await cache.StringGetAsync(RouteKey);

            Console.WriteLine($"Retrieved: {retrieved}");

            // Kontrollerer, at den hentede værdi er korrekt.
            var readPassed =
                !retrieved.IsNull &&
                retrieved.ToString() == routeValue;

            Console.WriteLine($"Read passed: {readPassed}");

            // Sletter ruteinformationen fra Redis.
            var deleted = await cache.KeyDeleteAsync(RouteKey);

            Console.WriteLine($"Deleted: {deleted}");

            // Kontrollerer, at nøglen ikke længere eksisterer.
            var missing = !await cache.KeyExistsAsync(RouteKey);

            Console.WriteLine($"Key missing: {missing}");

            // Kontrollerer det samlede testresultat.
            var passed =
                stored && readPassed && deleted && missing;

            Console.WriteLine(
                $"\nRoute information bestået: {passed}");
        }
        finally
        {
            // Sikrer, at testnøglen fjernes efter testen.
            await cache.KeyDeleteAsync(RouteKey);
        }
    }
    public static async Task TestStopInformation(IDatabase cache)
    {
        Console.WriteLine("\nTest - Stop information");

        // Eksempel på stoppestedsinformation i JSON-format.
        const string stopValue = """
                                 {
                                     "stopId": "STOP-NORREPORT",
                                     "cityId": "CPH",
                                     "name": "Nørreport"
                                 }
                                 """;

        try
        {
            // Gemmer stoppestedsinformationen med en TTL på 24 timer.
            var stored = await cache.StringSetAsync(
                StopKey, stopValue, TimeSpan.FromHours(24));

            Console.WriteLine($"Stored: {stored}");

            // Henter stoppestedsinformationen fra Redis.
            var retrieved = await cache.StringGetAsync(StopKey);

            Console.WriteLine($"Retrieved: {retrieved}");

            // Kontrollerer, at den hentede værdi er korrekt.
            var readPassed =
                !retrieved.IsNull &&
                retrieved.ToString() == stopValue;

            Console.WriteLine($"Read passed: {readPassed}");

            // Sletter stoppestedsinformationen fra Redis.
            var deleted = await cache.KeyDeleteAsync(StopKey);

            Console.WriteLine($"Deleted: {deleted}");

            // Kontrollerer, at nøglen ikke længere eksisterer.
            var missing = !await cache.KeyExistsAsync(StopKey);

            Console.WriteLine($"Key missing: {missing}");

            // Kontrollerer det samlede testresultat.
            var passed =
                stored && readPassed && deleted && missing;

            Console.WriteLine(
                $"\nStop information bestået: {passed}");
        }
        finally
        {
            // Sikrer, at testnøglen fjernes efter testen.
            await cache.KeyDeleteAsync(StopKey);
        }
    }
}