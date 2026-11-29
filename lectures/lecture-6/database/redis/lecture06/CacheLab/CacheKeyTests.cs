// cachekeytests
// brug følgende kommando for at køre testene: dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
// forventet på alle tests output: True + cache key string

public static class CacheKeyTests
{
    public static void Run()
    {
        const string city = "CPH";
        const string from = "STOP-NORREPORT";
        const string to = "STOP-AIRPORT";

        var start = DateTimeOffset.Parse("2026-10-02T06:00:00Z");
        var end = DateTimeOffset.Parse("2026-10-02T07:00:00Z");

        var morning = CacheKey.Build(city, from, to, start, end);
        /*
        // Test 1: Morgen- og aftensøgning.
        var evening = CacheKey.Build(
            city, from, to,
            DateTimeOffset.Parse("2026-10-02T18:00:00Z"),
            DateTimeOffset.Parse("2026-10-02T19:00:00Z"));

        Console.WriteLine($"Test 1: {morning != evening}");

        // Test 2: Omvendt rejseretning.
        var reversed = CacheKey.Build(city, to, from, start, end);

        Console.WriteLine($"Test 2: {morning != reversed}");

        // Test 3: Samme tidspunkt med forskellig tidszone.
        var offset = CacheKey.Build(
            city, from, to,
            DateTimeOffset.Parse("2026-10-02T08:00:00+02:00"),
            DateTimeOffset.Parse("2026-10-02T09:00:00+02:00"));

        Console.WriteLine($"Test 3: {morning == offset}");

        // Test 4: ID'er med kolon.
        var pair1 = CacheKey.Build(city, "A:B", "C", start, end);
        var pair2 = CacheKey.Build(city, "A", "B:C", start, end);

        Console.WriteLine($"Test 4: {pair1 != pair2}");

        // Viser den komplette cache key.
        Console.WriteLine($"\nMorning key:\n{morning}");
       
        // Test 5: ID'er skal være case-sensitive.
        var lowercase = CacheKey.Build("cph", from, to, start, end);
        
        Console.WriteLine($"Test 5: {morning != lowercase}");
        
        // Test 6: Tomt ID skal afvises.
        try
        {
            CacheKey.Build("", from, to, start, end);
            Console.WriteLine("Test 6: False");
        }
        catch (ArgumentException)
        {
            Console.WriteLine("Test 6: True");
        }
        
        // Test 7: Sluttidspunkt før starttidspunkt skal afvises.
        try
        {
            CacheKey.Build(city, from, to, end, start);
            Console.WriteLine("Test 7: False");
        }
        catch (ArgumentException)
        {
            Console.WriteLine("Test 7: True");
        }
        
        // Test 8: Identisk start- og sluttidspunkt skal afvises.
        try
        {
            CacheKey.Build(city, from, to, start, start);
            Console.WriteLine("Test 8: False");
        }
        catch (ArgumentException)
        {
            Console.WriteLine("Test 8: True");
        }
        */
    }
}
