using System.Text.Json;
using StackExchange.Redis;
using MongoDB.Driver;

public sealed class CachedJourneySearch
{
    private readonly MongoJourneySearch source;
    private readonly IDatabase cache;
    private readonly TimeSpan expiry;

    private readonly JsonSerializerOptions jsonOptions =
        new(JsonSerializerDefaults.Web);

    public CachedJourneySearch(
        MongoJourneySearch source,
        IDatabase cache,
        TimeSpan expiry)
    {
        this.source = source;
        this.cache = cache;
        this.expiry = expiry;
    }
    //validering af cachede værdier
    public async Task<List<Journey>> Fetch(SearchRequest request)
    {
        // Validér request og generér cache key.
        var key = CacheKey.Build(
            request.CityId,
            request.FromStopId,
            request.ToStopId,
            request.Start,
            request.End);

        // Forsøg at hente resultatet fra Redis.
        RedisValue cached = RedisValue.Null;

	try
	{
    	cached = await cache.StringGetAsync(key);
	}
			catch (RedisException)
	{
    	Console.WriteLine("cache unavailable");
	}

        if (cached.HasValue)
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

        // Hent resultatet fra MongoDB ved cache miss.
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

        // Opret cacheobjektet.
        var cacheEntry = new CachedSearchResult(
            2,
            DateTimeOffset.UtcNow,
            journeys);

        // Serialisér og gem resultatet i Redis.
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

}
