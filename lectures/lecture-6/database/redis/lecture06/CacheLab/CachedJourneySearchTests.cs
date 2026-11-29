using StackExchange.Redis;
using System.Diagnostics;
using System.Text.Json;
// for at køre testene: dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
// udkommenter de ønskede tests i Program.cs
public static class CachedJourneySearchTests
{
    public static async Task Run(IDatabase cache)
{
    var source = new MongoJourneySearch();

    var cachedSearch = new CachedJourneySearch(
        source, cache, TimeSpan.FromSeconds(20));

    var request = new SearchRequest(
        "CPH",
        "STOP-NORREPORT",
        "STOP-AIRPORT",
        DateTimeOffset.Parse("2026-10-02T06:00:00Z"),
        DateTimeOffset.Parse("2026-10-02T07:00:00Z"));

    var key = CacheKey.Build(
        request.CityId,
        request.FromStopId,
        request.ToStopId,
        request.Start,
        request.End);

    var timestamp = DateTimeOffset.UtcNow.ToString("O");

    var jsonOptions = new JsonSerializerOptions(
        JsonSerializerDefaults.Web);

    var tests = new (string Name, string Json)[]
    {
        ("Invalid JSON",
            "not-json"),

        ("Invalid schema version",
            $"{{\"schemaVersion\":1,\"cachedAtUtc\":\"{timestamp}\",\"items\":[]}}"),

        ("Missing items",
            $"{{\"schemaVersion\":2,\"cachedAtUtc\":\"{timestamp}\"}}"),

        ("Missing timestamp",
            "{\"schemaVersion\":2,\"items\":[]}"),

        ("Invalid journey",
            $"{{\"schemaVersion\":2,\"cachedAtUtc\":\"{timestamp}\",\"items\":[{{\"tripId\":\"INVALID\"}}]}}")
    };

    var allPassed = true;

    Console.WriteLine("\nTest D - Ugyldige cachede værdier");

    try
    {
        foreach (var test in tests)
        {
            Console.WriteLine($"\nTest: {test.Name}");

            // Indsætter en ugyldig værdi i Redis.
            await cache.StringSetAsync(
                key, test.Json, TimeSpan.FromSeconds(20));

            var callsBefore = source.Calls;

            // Udfører søgningen og registrerer resultatet.
            var result = await ExecuteSearch(
                cachedSearch, source, request);

            var searchPassed =
                source.Calls == callsBefore + 1 &&
                result.Count == 1 &&
                result[0].TripId == "LAB05-T-OK";

            // Henter den nye værdi fra Redis.
            var repairedValue = await cache.StringGetAsync(key);

            var repaired = false;

            try
            {
                var repairedResult =
                    JsonSerializer.Deserialize<CachedSearchResult>(
                        repairedValue.ToString(), jsonOptions);

                repaired =
                    repairedResult != null &&
                    repairedResult.SchemaVersion == 2 &&
                    repairedResult.CachedAtUtc != default &&
                    repairedResult.CachedAtUtc.Offset == TimeSpan.Zero &&
                    repairedResult.CachedAtUtc <= DateTimeOffset.UtcNow &&
                    repairedResult.Items != null &&
                    repairedResult.Items.SequenceEqual(result);
            }
            catch (JsonException)
            {
                repaired = false;
            }

            var ttl = await cache.KeyTimeToLiveAsync(key);

            var ttlPassed =
                ttl.HasValue &&
                ttl.Value.TotalSeconds > 0 &&
                ttl.Value.TotalSeconds <= 20;

            var passed = searchPassed && repaired && ttlPassed;

            Console.WriteLine($"Search passed: {searchPassed}");
            Console.WriteLine($"Cache repaired: {repaired}");
            Console.WriteLine($"New TTL: {ttl?.TotalSeconds} seconds");
            Console.WriteLine($"Passed: {passed}");

            allPassed = allPassed && passed;
        }

        Console.WriteLine($"\nTest D bestået: {allPassed}");
    }
    finally
    {
        await cache.KeyDeleteAsync(key);
    }
}
	
	public static async Task TestEmptyResult(IDatabase cache)
{
    var source = new MongoJourneySearch();

    var cachedSearch = new CachedJourneySearch(
        source, cache, TimeSpan.FromSeconds(20));

    var request = new SearchRequest(
        "CPH",
        "STOP-NORREPORT",
        "STOP-AIRPORT",
        DateTimeOffset.Parse("2026-10-02T18:00:00Z"),
        DateTimeOffset.Parse("2026-10-02T19:00:00Z"));

    var key = CacheKey.Build(
        request.CityId,
        request.FromStopId,
        request.ToStopId,
        request.Start,
        request.End);

    await cache.KeyDeleteAsync(key);

    try
    {
        Console.WriteLine("\nTest B - Tomt søgeresultat");

        Console.WriteLine("\nFørste søgning:");

        var firstResult = await ExecuteSearch(
            cachedSearch, source, request);

        var firstPassed =
            firstResult.Count == 0 &&
            source.Calls == 1;

        Console.WriteLine($"Passed: {firstPassed}");

        Console.WriteLine("\nAnden søgning:");

        var secondResult = await ExecuteSearch(
            cachedSearch, source, request);

        var secondPassed =
            secondResult.Count == 0 &&
            source.Calls == 1;

        Console.WriteLine($"Passed: {secondPassed}");

        Console.WriteLine(
            $"\nTest B bestået: {firstPassed && secondPassed}");
    }
    finally
    {
        await cache.KeyDeleteAsync(key);
    }
}
private static async Task<List<Journey>> ExecuteSearch(
    CachedJourneySearch cachedSearch,
    MongoJourneySearch source,
    SearchRequest request)
{						
    var key = CacheKey.Build(
        request.CityId,
        request.FromStopId,
        request.ToStopId,
        request.Start,
        request.End);				

    var callsBefore = source.Calls;

    var stopwatch = Stopwatch.StartNew();

    var result = await cachedSearch.Fetch(request);

    stopwatch.Stop();

    var mongoCalls = source.Calls - callsBefore;

    var dataSource = mongoCalls > 0 ? "MongoDB" : "Redis";

    var tripIds = string.Join(", ", result.Select(j => j.TripId));

    Console.WriteLine($"Cache key: {key}");
    Console.WriteLine($"Data source: {dataSource}");
    Console.WriteLine($"Trip IDs: [{tripIds}]");
    Console.WriteLine($"MongoDB calls: {mongoCalls}");
    Console.WriteLine($"Elapsed time: {stopwatch.ElapsedMilliseconds} ms");

    return result;
}	
public static async Task TestRepeatSearch(IDatabase cache)
{
    var source = new MongoJourneySearch();

    var cachedSearch = new CachedJourneySearch(
        source, cache, TimeSpan.FromSeconds(20));

    var request = new SearchRequest(
        "CPH",
        "STOP-NORREPORT",
        "STOP-AIRPORT",
        DateTimeOffset.Parse("2026-10-02T06:00:00Z"),
        DateTimeOffset.Parse("2026-10-02T07:00:00Z"));

    var key = CacheKey.Build(
        request.CityId,
        request.FromStopId,
        request.ToStopId,
        request.Start,
        request.End);

    await cache.KeyDeleteAsync(key);

    try
    {
        Console.WriteLine("\nTest A - Gentaget søgning");

        Console.WriteLine("\nFørste søgning:");

        var firstResult = await ExecuteSearch(
            cachedSearch, source, request);

        var firstPassed =
            source.Calls == 1 &&
            firstResult.Count == 1 &&
            firstResult[0].TripId == "LAB05-T-OK";

        Console.WriteLine($"Passed: {firstPassed}");

        Console.WriteLine("\nAnden søgning:");

        var secondResult = await ExecuteSearch(
            cachedSearch, source, request);

        var secondPassed =
            source.Calls == 1 &&
            firstResult.SequenceEqual(secondResult);

        Console.WriteLine($"Passed: {secondPassed}");

        Console.WriteLine(
            $"\nTest A bestået: {firstPassed && secondPassed}");
    }
    finally
    {
        await cache.KeyDeleteAsync(key);
    }
}
public static async Task TestExpiredResult(IDatabase cache)
{
    var source = new MongoJourneySearch();

    var cachedSearch = new CachedJourneySearch(
        source, cache, TimeSpan.FromSeconds(20));

    var request = new SearchRequest(
        "CPH",
        "STOP-NORREPORT",
        "STOP-AIRPORT",
        DateTimeOffset.Parse("2026-10-02T06:00:00Z"),
        DateTimeOffset.Parse("2026-10-02T07:00:00Z"));

    var key = CacheKey.Build(
        request.CityId,
        request.FromStopId,
        request.ToStopId,
        request.Start,
        request.End);

    await cache.KeyDeleteAsync(key);

    try
    {
        Console.WriteLine("\nTest C - Udløb af cache");

        Console.WriteLine("\nFørste søgning:");

        var firstResult = await ExecuteSearch(
            cachedSearch, source, request);

        var firstPassed =
            source.Calls == 1 &&
            firstResult.Count == 1 &&
            firstResult[0].TripId == "LAB05-T-OK";

        Console.WriteLine($"Passed: {firstPassed}");

        // Reducerer TTL til ét sekund.
        var expirySet = await cache.KeyExpireAsync(
            key, TimeSpan.FromSeconds(1));

        Console.WriteLine($"\nTTL ændret: {expirySet}");

        // Venter på, at cache key udløber.
        var timeout = Stopwatch.StartNew();

        while (await cache.KeyExistsAsync(key))
        {
            if (timeout.ElapsedMilliseconds >= 5000)
                throw new TimeoutException("Cache key did not expire");

            await Task.Delay(100);
        }

        Console.WriteLine("Cache key er udløbet");

        Console.WriteLine("\nAnden søgning:");

        var secondResult = await ExecuteSearch(
            cachedSearch, source, request);

        var secondPassed =
            source.Calls == 2 &&
            firstResult.SequenceEqual(secondResult);

        Console.WriteLine($"Passed: {secondPassed}");

        // Kontrollerer, at resultatet er cachet igen med TTL.
        var ttl = await cache.KeyTimeToLiveAsync(key);

        var ttlPassed =
            ttl.HasValue &&
            ttl.Value.TotalSeconds > 0 &&
            ttl.Value.TotalSeconds <= 20;

        Console.WriteLine($"Ny TTL: {ttl?.TotalSeconds} sekunder");
        Console.WriteLine($"TTL test bestået: {ttlPassed}");

        Console.WriteLine(
            $"\nTest C bestået: " +
            $"{firstPassed && expirySet && secondPassed && ttlPassed}");
    }
    finally
    {
        await cache.KeyDeleteAsync(key);
    }
}

public static async Task TestCacheInvalidation(IDatabase cache)
{
    var source = new MongoJourneySearch();
    var updater = new MongoJourneyUpdate();

    // Anvender midlertidigt en TTL på fem minutter.
    var cachedSearch = new CachedJourneySearch(
        source, cache, TimeSpan.FromMinutes(5));

    var request = new SearchRequest(
        "CPH",
        "STOP-NORREPORT",
        "STOP-AIRPORT",
        DateTimeOffset.Parse("2026-10-02T06:00:00Z"),
        DateTimeOffset.Parse("2026-10-02T07:00:00Z"));

    var key = CacheKey.Build(
        request.CityId,
        request.FromStopId,
        request.ToStopId,
        request.Start,
        request.End);

    await cache.KeyDeleteAsync(key);

    try
    {
        Console.WriteLine("\nTest - Cache invalidation");

        // Gemmer det oprindelige søgeresultat i Redis.
        Console.WriteLine("\nSøgning før annullering:");

        var initialResult = await ExecuteSearch(
            cachedSearch, source, request);

        var initialPassed =
            source.Calls == 1 &&
            initialResult.Count == 1 &&
            initialResult[0].TripId == "LAB05-T-OK";

        Console.WriteLine($"Passed: {initialPassed}");

        // Annullerer alle forekomster af afgangen i MongoDB.
        Console.WriteLine("\nAnnullering af LAB05-T-OK:");

        var updateResult = await updater.CancelTrip("LAB05-T-OK");

        Console.WriteLine($"Matched: {updateResult.MatchedCount}");
        Console.WriteLine($"Modified: {updateResult.ModifiedCount}");

        var updatePassed =
            updateResult.MatchedCount == 2 &&
            updateResult.ModifiedCount == 2;

        Console.WriteLine($"Passed: {updatePassed}");

        // Søger direkte i MongoDB uden Redis.
        Console.WriteLine("\nSøgning uden cache:");

        var uncachedResult = await source.Fetch(request);

        var uncachedPassed =
            uncachedResult.Count == 0 &&
            source.Calls == 2;

        Console.WriteLine($"Data source: MongoDB");
        Console.WriteLine($"Trip IDs: [{string.Join(", ",
            uncachedResult.Select(j => j.TripId))}]");
        Console.WriteLine($"Passed: {uncachedPassed}");

        // Søger gennem Redis efter annulleringen.
        Console.WriteLine("\nCachet søgning før invalidation:");

        var staleResult = await ExecuteSearch(
            cachedSearch, source, request);

        var stalePassed =
            source.Calls == 2 &&
            initialResult.SequenceEqual(staleResult);

        Console.WriteLine($"Passed: {stalePassed}");

        // Fjerner det forældede søgeresultat fra Redis.
        Console.WriteLine("\nCache invalidation:");

        var deleted = await cache.KeyDeleteAsync(key);

        Console.WriteLine($"Cache key deleted: {deleted}");

        // Gentager søgningen efter invalidation.
        Console.WriteLine("\nCachet søgning efter invalidation:");

        var finalResult = await ExecuteSearch(
            cachedSearch, source, request);

        var finalPassed =
            source.Calls == 3 &&
            finalResult.Count == 0;

        Console.WriteLine($"Passed: {finalPassed}");

        var allPassed =
            initialPassed &&
            updatePassed &&
            uncachedPassed &&
            stalePassed &&
            deleted &&
            finalPassed;

        Console.WriteLine($"\nCache invalidation bestået: {allPassed}");
    }
    finally
    {
        await cache.KeyDeleteAsync(key);
    }
}

public static async Task TestConcurrentSearches(
    IDatabase cache, bool preventStampede = false)
{
    var source = new MongoJourneySearch
    {
        DelayMilliseconds = 200
    };

    var cachedSearch = new CachedJourneySearch(
    source,
    cache,
    TimeSpan.FromSeconds(20),
    preventStampede);

    var request = new SearchRequest(
        "CPH",
        "STOP-NORREPORT",
        "STOP-AIRPORT",
        DateTimeOffset.Parse("2026-10-02T06:00:00Z"),
        DateTimeOffset.Parse("2026-10-02T07:00:00Z"));

    var key = CacheKey.Build(
        request.CityId,
        request.FromStopId,
        request.ToStopId,
        request.Start,
        request.End);

    await cache.KeyDeleteAsync(key);

    try
    {
        Console.WriteLine("\nTest - Concurrent searches");
		Console.WriteLine($"Stampede prevention: {preventStampede}");
		Console.WriteLine($"Cache key: {key}");

        // Første batch med tom cache.
        Console.WriteLine("\nFørste batch:");

        var stopwatch = Stopwatch.StartNew();

        var firstResults = await Task.WhenAll(
            Enumerable.Range(0, 10)
                .Select(_ => cachedSearch.Fetch(request)));

        stopwatch.Stop();

        var firstCalls = source.Calls;

        // Kontrollerer antallet af MongoDB-kald afhængigt af låsemekanismen.
var expectedCalls = preventStampede
    ? firstCalls == 1
    : firstCalls > 1 && firstCalls <= 10;

var firstPassed =
    expectedCalls &&
    firstResults.All(result =>
        result.Count == 1 &&
        result[0].TripId == "LAB05-T-OK");

        Console.WriteLine($"Requests: {firstResults.Length}");
        Console.WriteLine($"MongoDB calls: {firstCalls}");
        Console.WriteLine($"Elapsed time: {stopwatch.ElapsedMilliseconds} ms");
        Console.WriteLine($"Passed: {firstPassed}");

        // Anden batch med eksisterende cache.
        Console.WriteLine("\nAnden batch:");

        var callsBefore = source.Calls;

        stopwatch.Restart();

        var secondResults = await Task.WhenAll(
            Enumerable.Range(0, 10)
                .Select(_ => cachedSearch.Fetch(request)));

        stopwatch.Stop();

        var secondCalls = source.Calls - callsBefore;

        var secondPassed =
            secondCalls == 0 &&
            secondResults.All(result =>
                result.SequenceEqual(firstResults[0]));

        Console.WriteLine($"Requests: {secondResults.Length}");
        Console.WriteLine($"MongoDB calls: {secondCalls}");
        Console.WriteLine($"Elapsed time: {stopwatch.ElapsedMilliseconds} ms");
        Console.WriteLine($"Passed: {secondPassed}");

        Console.WriteLine($"\nSamlede MongoDB-kald: {source.Calls}");

        Console.WriteLine(
            $"Concurrent searches bestået: {firstPassed && secondPassed}");
    }
    finally
    {
        // Fjerner den kunstige forsinkelse.
        source.DelayMilliseconds = 0;

        // Fjerner testens cache key.
        await cache.KeyDeleteAsync(key);
    }
}

}
