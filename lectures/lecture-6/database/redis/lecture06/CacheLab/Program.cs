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
// Next: replace the direct Fetch call with your cached search.

// Tests - fjern udkommenterede linjer for at køre dem
//CacheKeyTests.Run();
//await CachedJourneySearchTests.Run(cache);
//await CachedJourneySearchTests.TestEmptyResult(cache);
//await CachedJourneySearchTests.TestRepeatSearch(cache);
//await CachedJourneySearchTests.TestEmptyResult(cache);
//await CachedJourneySearchTests.TestExpiredResult(cache);
//await CachedJourneySearchTests.Run(cache);
//await CachedJourneySearchTests.TestCacheInvalidation(cache);
//await CachedJourneySearchTests.TestConcurrentSearches(cache);
await CachedJourneySearchTests.TestConcurrentSearches(
    cache, preventStampede: false);

// Tester med beskyttelse mod cache stampede.
await CachedJourneySearchTests.TestConcurrentSearches(
    cache, preventStampede: true);