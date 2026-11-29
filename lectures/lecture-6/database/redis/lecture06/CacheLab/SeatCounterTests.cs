using StackExchange.Redis;

public static class SeatCounterTests
{
    private const string TripOne = "availability:LAB06:TRIP-ONE";
    private const string TripTwo = "availability:LAB06:TRIP-TWO";

    public static async Task TestDecrement(IDatabase cache)
    {
        // Indlæser Lua-scriptet fra applikationens outputmappe.
        var scriptPath = Path.Combine(
            AppContext.BaseDirectory,
            "decrement_if_positive.lua");

        var script = await File.ReadAllTextAsync(scriptPath);

        Console.WriteLine("\nTest - Decrement if positive");

        try
        {
            // Opretter en sædetæller med ét ledigt sæde.
            await cache.StringSetAsync(
                TripOne, 1, TimeSpan.FromSeconds(60));

            // Udfører Lua-scriptet første gang.
            var firstResult = await cache.ScriptEvaluateAsync(
                script, new RedisKey[] { TripOne });

            var firstPassed = (long)firstResult == 0;

            Console.WriteLine($"First result: {firstResult}");
            Console.WriteLine($"Passed: {firstPassed}");

            // Udfører Lua-scriptet anden gang.
            var secondResult = await cache.ScriptEvaluateAsync(
                script, new RedisKey[] { TripOne });

            var secondPassed = (long)secondResult == -1;

            Console.WriteLine($"Second result: {secondResult}");
            Console.WriteLine($"Passed: {secondPassed}");

            // Kontrollerer, at sædetælleren fortsat er nul.
            var storedValue = await cache.StringGetAsync(TripOne);

            var storedPassed =
                !storedValue.IsNull &&
                (int)storedValue == 0;

            Console.WriteLine($"Stored value: {storedValue}");
            Console.WriteLine($"Passed: {storedPassed}");

            // Sletter sædetælleren.
            await cache.KeyDeleteAsync(TripOne);

            // Kontrollerer scriptets håndtering af en manglende nøgle.
            var missingPassed = false;

            try
            {
                await cache.ScriptEvaluateAsync(
                    script, new RedisKey[] { TripOne });
            }
            catch (RedisServerException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");

                missingPassed =
                    ex.Message.Contains("availability unknown");
            }

            // Kontrollerer, at scriptet ikke har genoprettet nøglen.
            missingPassed =
                missingPassed &&
                !await cache.KeyExistsAsync(TripOne);

            Console.WriteLine($"Passed: {missingPassed}");

            var allPassed =
                firstPassed &&
                secondPassed &&
                storedPassed &&
                missingPassed;

            Console.WriteLine(
                $"\nDecrement if positive bestået: {allPassed}");
        }
        finally
        {
            // Fjerner testnøglen efter gennemførelse.
            await cache.KeyDeleteAsync(TripOne);
        }
    }
    public static async Task TestConcurrentDecrement(IDatabase cache)
    {
        // Indlæser Lua-scriptet.
        var scriptPath = Path.Combine(
            AppContext.BaseDirectory,
            "decrement_if_positive.lua");

        var script = await File.ReadAllTextAsync(scriptPath);

        Console.WriteLine("\nTest - Concurrent decrement");

        try
        {
            // Opretter en sædetæller med ét ledigt sæde.
            await cache.StringSetAsync(
                TripOne, 1, TimeSpan.FromSeconds(60));

            // Udfører ti samtidige forsøg på at reducere sædetælleren.
            var results = await Task.WhenAll(
                Enumerable.Range(0, 10)
                    .Select(_ => cache.ScriptEvaluateAsync(
                        script, new RedisKey[] { TripOne })));

            // Tæller antallet af succesfulde nedskrivninger.
            var successful = results.Count(result => (long)result == 0);

            // Tæller antallet af afviste nedskrivninger.
            var rejected = results.Count(result => (long)result == -1);

            // Henter den endelige sædetæller.
            var storedValue = await cache.StringGetAsync(TripOne);

            Console.WriteLine($"Requests: {results.Length}");
            Console.WriteLine($"Successful: {successful}");
            Console.WriteLine($"Rejected: {rejected}");
            Console.WriteLine($"Stored value: {storedValue}");

            // Kontrollerer, at kun én forespørgsel reducerede tælleren.
            var passed =
                results.Length == 10 &&
                successful == 1 &&
                rejected == 9 &&
                !storedValue.IsNull &&
                (int)storedValue == 0;

            Console.WriteLine(
                $"\nConcurrent decrement bestået: {passed}");
        }
        finally
        {
            // Fjerner testnøglen.
            await cache.KeyDeleteAsync(TripOne);
        }
    }
    public static async Task TestSeatCounters(IDatabase cache)
    {
        Console.WriteLine("\nTest - Seat counters");

        try
        {
            // Opretter to separate sædetællere med en TTL på 60 sekunder.
            await cache.StringSetAsync(
                TripOne, 0, TimeSpan.FromSeconds(60));

            await cache.StringSetAsync(
                TripTwo, 10, TimeSpan.FromSeconds(60));

            // Henter begge sædetællere.
            var first = await cache.StringGetAsync(TripOne);
            var second = await cache.StringGetAsync(TripTwo);

            Console.WriteLine($"TRIP-ONE: {first}");
            Console.WriteLine($"TRIP-TWO: {second}");

            // Kontrollerer, at begge afgange har deres egen sædetæller.
            var countsPassed =
                !first.IsNull &&
                !second.IsNull &&
                (int)first == 0 &&
                (int)second == 10;

            Console.WriteLine($"Passed: {countsPassed}");

            // Sletter sædetælleren for TRIP-TWO.
            var deleted = await cache.KeyDeleteAsync(TripTwo);

            // Henter begge sædetællere igen.
            first = await cache.StringGetAsync(TripOne);
            second = await cache.StringGetAsync(TripTwo);

            Console.WriteLine($"\nTRIP-TWO deleted: {deleted}");
            Console.WriteLine($"TRIP-ONE: {first}");
            Console.WriteLine($"TRIP-TWO missing: {second.IsNull}");

            // Kontrollerer forskellen mellem nul og en manglende værdi.
            var missingPassed =
                deleted &&
                !first.IsNull &&
                (int)first == 0 &&
                second.IsNull;

            Console.WriteLine($"Passed: {missingPassed}");

            Console.WriteLine(
                $"\nSeat counters bestået: {countsPassed && missingPassed}");
        }
        finally
        {
            // Fjerner begge testnøgler.
            await cache.KeyDeleteAsync(TripOne);
            await cache.KeyDeleteAsync(TripTwo);
        }
    }
}