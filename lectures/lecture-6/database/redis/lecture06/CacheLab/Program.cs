using StackExchange.Redis;
using System.Text.Json;
using System.Diagnostics;

var source = new MongoJourneySearch();
var request = new SearchRequest("CPH", "STOP-NORREPORT", "STOP-AIRPORT",
    DateTimeOffset.Parse("2026-10-02T06:00:00Z"),
    DateTimeOffset.Parse("2026-10-02T07:00:00Z"));

// Konfigurér Redis-forbindelsen.
var options = ConfigurationOptions.Parse("127.0.0.1:6379");

options.AbortOnConnectFail = false;
options.ConnectTimeout = 500;
options.AsyncTimeout = 500;
options.ConnectRetry = 1;

// Opret forbindelsen til Redis.
using var redis = await ConnectionMultiplexer.ConnectAsync(options);
var cache = redis.GetDatabase();

// Opret vores cache wrapper med en TTL på 20 sekunder.
var cachedSearch = new CachedJourneySearch(
    source,
    cache,
    TimeSpan.FromSeconds(20),
    preventStampede: true);

// Udfør søgningen gennem vores cache wrapper.
var stopwatch = Stopwatch.StartNew();

    try
    {
        var result = await cachedSearch.Fetch(request);

        Console.WriteLine(JsonSerializer.Serialize(
            result, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
    }
    catch (InvalidOperationException ex)
    when (ex.Message == "search error")
    {
        Console.WriteLine(ex.Message);
    }
    finally
    {
        stopwatch.Stop();

        Console.WriteLine($"MongoDB calls: {source.Calls}");
        Console.WriteLine($"Elapsed time: {stopwatch.ElapsedMilliseconds} ms");
    }

// Tests - fjern udkommentering for at køre den ønskede test.

// Opgave 2 - Tester generering, validering og unikhed af cache-nøgler.
// CacheKeyTests.Run();

// Opgave 4 - Tester håndtering og erstatning af ugyldige cache-data.
// await CachedJourneySearchTests.Run(cache);

// Opgave 4 - Tester, at gentagne søgninger anvender Redis frem for MongoDB.
// await CachedJourneySearchTests.TestRepeatSearch(cache);

// Opgave 4 - Tester, at tomme søgeresultater også gemmes og hentes fra Redis.
// await CachedJourneySearchTests.TestEmptyResult(cache);

// Opgave 4 - Tester, at udløbne cache-nøgler medfører en ny MongoDB-søgning.
// await CachedJourneySearchTests.TestExpiredResult(cache);

// Opgave 5 - Tester forældede cache-data og invalidering efter aflysning af en afgang.
// await CachedJourneySearchTests.TestCacheInvalidation(cache);

// Opgave 7 - Tester samtidige søgninger uden beskyttelse mod cache stampede.
// await CachedJourneySearchTests.TestConcurrentSearches(cache, preventStampede: false);

// Opgave 7 - Tester samtidige søgninger med beskyttelse mod cache stampede.
// await CachedJourneySearchTests.TestConcurrentSearches(cache, preventStampede: true);

// Opgave 8 - Tester separate sædetællere og forskellen mellem nul og en manglende nøgle.
// await SeatCounterTests.TestSeatCounters(cache);

// Opgave 8 - Tester atomisk nedskrivning og håndtering af en manglende sædetæller.
// await SeatCounterTests.TestDecrement(cache);

// Opgave 8 - Tester, at kun én af ti samtidige forespørgsler kan nedskrive det sidste ledige sæde.
// await SeatCounterTests.TestConcurrentDecrement(cache);

// Opgave 9 - Tester lagring, læsning og sletning af ruteinformation i Redis.
await RedisDataTests.TestRouteInformation(cache);

// Opgave 9 - Tester lagring, læsning og sletning af stoppestedsinformation i Redis.
await RedisDataTests.TestStopInformation(cache);