using System.Text.Json;
using StackExchange.Redis;
using MongoDB.Driver;
using System.Collections.Concurrent;

public sealed class CachedJourneySearch
{
    private readonly MongoJourneySearch source;
    private readonly IDatabase cache;
    private readonly TimeSpan expiry;
	private readonly bool preventStampede;
	private readonly ConcurrentDictionary<string, SemaphoreSlim> locks = new();

    private readonly JsonSerializerOptions jsonOptions =
        new(JsonSerializerDefaults.Web);

    public CachedJourneySearch(
    MongoJourneySearch source,
    IDatabase cache,
    TimeSpan expiry,
    bool preventStampede = false)
		{
    		this.source = source;
    		this.cache = cache;
    		this.expiry = expiry;
    		this.preventStampede = preventStampede;
		}
    //validering af cachede værdier
    public async Task<List<Journey>> Fetch(SearchRequest request)
{
    var key = CacheKey.Build(
        request.CityId,
        request.FromStopId,
        request.ToStopId,
        request.Start,
        request.End);

    // Undersøger først, om resultatet allerede findes i Redis.
    var cachedResult = await ReadCache(key);

    if (cachedResult != null)
        return cachedResult;

    // Anvender den oprindelige løsning uden låsemekanisme.
    if (!preventStampede)
        return await FetchAndCache(request, key);

    // Henter eller opretter en lås for den specifikke cache key.
    var semaphore = locks.GetOrAdd(
        key, _ => new SemaphoreSlim(1, 1));

    // Venter på adgang til låsen.
    await semaphore.WaitAsync();

    try
    {
        // Undersøger, om en anden forespørgsel har udfyldt cachen.
        cachedResult = await ReadCache(key);

        if (cachedResult != null)
            return cachedResult;

        // Henter resultatet fra MongoDB og gemmer det i Redis.
        return await FetchAndCache(request, key);
    }
    finally
    {
        // Frigiver altid låsen.
        semaphore.Release();
    }
}
    
    private bool IsValid(CachedSearchResult? result)
    {
        if (result == null ||
            result.SchemaVersion != 2 ||
            result.CachedAtUtc == default ||
            result.CachedAtUtc.Offset != TimeSpan.Zero ||
            result.CachedAtUtc > DateTimeOffset.UtcNow ||
            result.Items == null)
        {
            return false;
        }
    
        return result.Items.All(journey =>
            journey != null &&
            !string.IsNullOrWhiteSpace(journey.CityId) &&
            !string.IsNullOrWhiteSpace(journey.RouteId) &&
            !string.IsNullOrWhiteSpace(journey.FromStopId) &&
            !string.IsNullOrWhiteSpace(journey.ToStopId) &&
            !string.IsNullOrWhiteSpace(journey.TripId) &&
            journey.DepartureUtc != default &&
            journey.ArrivalUtc > journey.DepartureUtc &&
            journey.AvailableSeats >= 0 &&
            journey.Price >= 0 &&
            !string.IsNullOrWhiteSpace(journey.Currency));
    }
private async Task<List<Journey>?> ReadCache(string key)
{
    RedisValue cached = RedisValue.Null;

    try
    {
        cached = await cache.StringGetAsync(key);
    }
    catch (RedisException)
    {
        Console.WriteLine("cache unavailable");
    }

    if (!cached.IsNull)
    {
        try
        {
            var result = JsonSerializer.Deserialize<CachedSearchResult>(
                cached.ToString(), jsonOptions);

            if (result != null && IsValid(result))
            {
                Console.WriteLine("hit");
                return result.Items;
            }

            Console.WriteLine("invalid");
        }
        catch (JsonException)
        {
            Console.WriteLine("invalid");
        }
    }

    return null;
}
private async Task<List<Journey>> FetchAndCache(
    SearchRequest request, string key)
{
    Console.WriteLine("miss");

    List<Journey> journeys;

    try
    {
        journeys = await source.Fetch(request);
    }
    catch (Exception ex) when (
        ex is MongoException or TimeoutException)
    {
        throw new InvalidOperationException("search error", ex);
    }

    var cacheEntry = new CachedSearchResult(
        2, DateTimeOffset.UtcNow, journeys);

    var json = JsonSerializer.Serialize(cacheEntry, jsonOptions);

    try
    {
        await cache.StringSetAsync(key, json, expiry);
    }
    catch (RedisException)
    {
        Console.WriteLine("cache write failed");
    }

    return journeys;
}

}
