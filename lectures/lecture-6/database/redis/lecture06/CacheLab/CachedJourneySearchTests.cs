using StackExchange.Redis;
// Integrationstest af ugyldige cachede værdier
// for at køre testene: dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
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

        var tests = new (string Name, string Json)[]
        {
            (
                "Invalid JSON",
                "invalid-json"
            ),
            (
                "Invalid schema version",
                $"{{\"schemaVersion\":1,\"cachedAtUtc\":\"{timestamp}\",\"items\":[]}}"
            ),
            (
                "Missing timestamp",
                "{\"schemaVersion\":2,\"items\":[]}"
            ),
            (
                "Invalid journey",
                $"{{\"schemaVersion\":2,\"cachedAtUtc\":\"{timestamp}\",\"items\":[{{\"tripId\":\"INVALID\"}}]}}"
            )
        };

        try
        {
            foreach (var test in tests)
            {
                Console.WriteLine($"\nTest: {test.Name}");

                // Indsæt ugyldige data i Redis.
                await cache.StringSetAsync(
                    key, test.Json, TimeSpan.FromSeconds(300));

                var callsBefore = source.Calls;

                // Udfør søgningen.
                var result = await cachedSearch.Fetch(request);

                // Kontrollér at MongoDB blev kaldt præcis én gang,
                // og at det korrekte resultat blev returneret.
                var passed =
                    source.Calls == callsBefore + 1 &&
                    result.Count == 1 &&
                    result[0].TripId == "LAB05-T-OK";

                Console.WriteLine($"Passed: {passed}");
            }
        }
        finally
        {
            // Fjern testdata fra Redis.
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

    	// Fjern eventuelle tidligere cachede resultater.
    	await cache.KeyDeleteAsync(key);

    	try
    	{
        	Console.WriteLine("\nTest af tomme søgeresultater");

        	// Første søgning skal kalde MongoDB.
        	var firstResult = await cachedSearch.Fetch(request);

        	var firstPassed =
            	firstResult.Count == 0 &&
            	source.Calls == 1;

       	 Console.WriteLine($"Første søgning: {firstPassed}");

        	// Anden søgning skal hente resultatet fra Redis.
        	var secondResult = await cachedSearch.Fetch(request);

        	var secondPassed =
            	secondResult.Count == 0 &&
            	source.Calls == 1;

       	 Console.WriteLine($"Anden søgning: {secondPassed}");
    	}
    	finally
    	{
        	// Fjern testdata fra Redis.
        	await cache.KeyDeleteAsync(key);
   		}
	}	

}
