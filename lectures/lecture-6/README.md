# MobilityTicketing: Lecture 6 starter

## Docker-kommandoer

Kontrollér, om Redis kører og svarer:

```powershell
docker compose up -d mongo redis
docker compose exec -T redis redis-cli PING
```

Åbn Redis' interaktive kommandolinje for at betjene databasen:

```powershell
docker compose exec redis redis-cli
```
For at komme ud af Redis CLI, skriv:

```powershell
exit
```
For at resette databasen, skriv:

```powershell
docker compose exec -T mongo mongosh --quiet --file /scripts/lecture05/reset.js
```

## Redis-kommandoer

| Kommando | Kategori | Beskrivelse |
|---|---|---|
| `PING` | Forbindelse | Kontrollerer, om Redis-serveren er tilgængelig. Returnerer PONG. |
| `SET` | Skrivning | Opretter eller overskriver værdien for en nøgle. |
| `GET` | Læsning | Henter værdien for en nøgle. Returnerer nil, hvis nøglen ikke eksisterer. |
| `DEL` | Sletning | Sletter en eller flere nøgler og returnerer antallet af slettede nøgler. |
| `EX` | Argument | Anvendes sammen med SET til at angive nøglens levetid i sekunder. |
| `TTL` | Udløb | Returnerer nøglens resterende levetid i sekunder. |
| `PTTL` | Udløb | Returnerer nøglens resterende levetid i millisekunder. |
| `EXPIRE` | Udløb | Angiver eller ændrer levetiden for en eksisterende nøgle i sekunder. |
| `EXISTS` | Validering | Kontrollerer, om en eller flere nøgler eksisterer. Returnerer antallet af eksisterende nøgler. |
| `DECR` | Skrivning | Reducerer en heltalsværdi med 1 og returnerer den nye værdi. |
| `EVAL` | Scripting | Udfører et Lua-script atomisk på Redis-serveren. |
| `--eval` | CLI-argument | Anvendes med redis-cli til at indlæse og udføre et Lua-script fra en fil. |
| `exit` | CLI-kommando | Afslutter den interaktive Redis CLI-session. |

## Redis-funktioner i C# (StackExchange.Redis)

| Funktion | Beskrivelse |
|---|---|
| `ConfigurationOptions.Parse()` | Opretter en Redis-konfiguration ud fra en forbindelsesstreng. |
| `ConnectionMultiplexer.ConnectAsync()` | Opretter asynkront en forbindelse til Redis-serveren. |
| `GetDatabase()` | Returnerer et IDatabase-objekt til udførelse af Redis-operationer. |
| `StringSetAsync()` | Opretter eller overskriver asynkront en Redis-værdi med mulighed for at angive en TTL. |
| `StringGetAsync()` | Henter asynkront værdien for en Redis-nøgle. |
| `KeyDeleteAsync()` | Sletter asynkront en Redis-nøgle. |
| `KeyExpireAsync()` | Angiver eller ændrer asynkront udløbstiden for en Redis-nøgle. |
| `KeyExistsAsync()` | Kontrollerer asynkront, om en Redis-nøgle eksisterer. |
| `KeyTimeToLiveAsync()` | Henter asynkront en Redis-nøgles resterende levetid som en nullable TimeSpan. |
| `ScriptEvaluateAsync()` | Sender et Lua-script til Redis til atomisk udførelse. |
| `TimeSpan.FromHours()` | Opretter et TimeSpan-objekt, der repræsenterer et angivet antal timer. |
| `TestRouteInformation()` | Tester lagring, læsning, validering og sletning af ruteinformation i Redis. |
| `TestStopInformation()` | Tester lagring, læsning, validering og sletning af stoppestedsinformation i Redis. |

## Redis-typer og properties i C#

| Type / property | Beskrivelse |
|---|---|
| `IDatabase` | Interface til udførelse af operationer mod en Redis-database. |
| `ConnectionMultiplexer` | Håndterer og genbruger forbindelser til Redis-serveren. |
| `ConfigurationOptions` | Indeholder konfigurationsindstillinger for Redis-forbindelsen. |
| `RedisKey` | Repræsenterer en Redis-nøgle. |
| `RedisValue` | Repræsenterer en værdi i Redis. |
| `RedisValue.Null` | Repræsenterer en manglende Redis-værdi. |
| `RedisResult` | Repræsenterer resultatet af en Redis-operation. |
| `RedisException` | Basistype for Redis-relaterede exceptions. |
| `RedisServerException` | Exception, der anvendes, når Redis-serveren returnerer en fejl. |
| `IsNull` | Kontrollerer, om en RedisValue repræsenterer en manglende værdi. |
| `HasValue` | Kontrollerer, om en RedisValue hverken er null eller tom. |
| `AbortOnConnectFail` | Angiver, om oprettelsen af forbindelsen skal fejle, hvis Redis ikke er tilgængelig ved opstart. |
| `ConnectTimeout` | Angiver timeout for etablering af forbindelsen i millisekunder. |
| `AsyncTimeout` | Angiver timeout for asynkrone Redis-operationer i millisekunder. |
| `ConnectRetry` | Angiver antallet af gentagelsesforsøg ved etablering af forbindelsen. |

### TTL-returværdier

| Returværdi | Beskrivelse |
|---|---|
| `>= 0` | Nøglens resterende levetid i sekunder. |
| `-1` | Nøglen eksisterer uden udløbstid. |
| `-2` | Nøglen eksisterer ikke. |

### funktionstabel
| `ConfigurationOptions.Parse()` | Opretter Redis-konfiguration ud fra en forbindelsesstreng. |
| `ConnectionMultiplexer.ConnectAsync()` | Etablerer en asynkron forbindelse til Redis. |
| `GetDatabase()` | Returnerer et interface til Redis-databasen. |
| `StringGetAsync()` | Henter en værdi fra Redis ud fra en nøgle. |
| `StringSetAsync()` | Gemmer en værdi i Redis med mulighed for at angive TTL. |
| `KeyDeleteAsync()` | Sletter en nøgle fra Redis. |
| `HasValue` | Property, der angiver, om en Redis-værdi er hverken null eller tom. |
| `JsonSerializer.Serialize()` | Konverterer et objekt til JSON. |
| `JsonSerializer.Deserialize()` | Konverterer JSON til et C#-objekt. |
| `JsonRequired` | Attribut, der kræver, at en property findes ved JSON-deserialisering. |
| `DateTimeOffset.UtcNow` | Returnerer det aktuelle tidspunkt i UTC. |
| `TimeSpan.FromSeconds()` | Opretter et tidsinterval angivet i sekunder. |
| `All()` | Kontrollerer, om alle elementer i en collection opfylder en betingelse. |
| `Stopwatch.StartNew()` | Opretter og starter en tidsmåling. |
| `Stopwatch.Stop()` | Stopper en tidsmåling. |
| `ElapsedMilliseconds` | Returnerer den forløbne tid i millisekunder. |
| `EXPIRE` | Udløb | Ændrer en eksisterende nøgles resterende levetid angivet i sekunder. |
| `EXISTS` | Læsning | Kontrollerer, om en eller flere nøgler eksisterer. |
| `PTTL` | Læsning | Returnerer en nøgles resterende levetid i millisekunder. Returnerer -1 uden udløbstid og -2, hvis nøglen ikke eksisterer. |
| `TimeSpan.FromMinutes()` | Opretter et TimeSpan ud fra et angivet antal minutter. |
| `UpdateManyAsync()` | Opdaterer asynkront alle MongoDB-dokumenter, som matcher det angivne filter. |
| `BsonDocumentArrayFilterDefinition<T>()` | Definerer et filter for de array-elementer, der skal opdateres i et MongoDB-dokument. |
| `CancelTrip()` | Annullerer alle forekomster af et angivet trip ID i MongoDB-søgemodellen. |
| `ArrayFilters` | Angiver betingelserne for, hvilke array-elementer en MongoDB-opdatering skal påvirke. |
| `MatchedCount` | Returnerer antallet af dokumenter, som matchede opdateringens filter. |
| `ModifiedCount` | Returnerer antallet af dokumenter, som faktisk blev ændret af opdateringen. |
| `Task.WhenAll()` | Afventer, at alle angivne asynkrone operationer er gennemført. |
| `Enumerable.Range()` | Genererer en sekvens af fortløbende heltal fra en angivet startværdi. |
| `All()` | Kontrollerer, om alle elementer i en sekvens opfylder en angivet betingelse. |
| `Stopwatch.Restart()` | Nulstiller og genstarter en eksisterende tidsmåling. |
| `Interlocked.Increment()` | Forøger en variabel atomisk og forhindrer tabte opdateringer ved samtidige operationer. |
| `Volatile.Read()` | Læser en variabel med hukommelsesgarantier, der er relevante ved samtidige operationer. |
| `GetOrAdd()` | Returnerer en eksisterende værdi fra en ConcurrentDictionary eller tilføjer og returnerer en værdi, hvis nøglen ikke eksisterer. |
| `WaitAsync()` | Afventer asynkront adgang til en SemaphoreSlim. |
| `Release()` | Frigiver adgang til en SemaphoreSlim, så en anden ventende operation kan fortsætte. |
| `ReadCache()` | Henter og validerer et cachet søgeresultat fra Redis. |
| `FetchAndCache()` | Henter søgeresultatet fra MongoDB og gemmer det i Redis med en TTL. |
| `TestConcurrentSearches()` | Tester samtidige søgninger med og uden beskyttelse mod cache stampede. |

## Lua-funktioner

| Funktion | Beskrivelse |
|---|---|
| `redis.call()` | Udfører en Redis-kommando fra et Lua-script og returnerer kommandoens resultat. |
| `tonumber()` | Forsøger at konvertere en værdi til et tal. Returnerer nil, hvis konverteringen ikke lykkes. |

## Lua-operatorer og syntaks

| Operator / syntaks | Kategori | Beskrivelse |
|---|---|---|
| `local` | Deklaration | Deklarerer en lokal variabel. |
| `KEYS` | Scriptargument | Indeholder Redis-nøglerne, som er sendt til scriptet. |
| `KEYS[1]` | Indeksering | Tilgår den første Redis-nøgle, der er sendt til scriptet. |
| `if ... then ... end` | Kontrolstruktur | Udfører kode, hvis en angivet betingelse er opfyldt. |
| `not` | Logisk operator | Negerer en værdis logiske sandhedsværdi. |
| `or` | Logisk operator | Anvendes til at kontrollere alternative betingelser. |
| `=` | Tildeling | Tildeler en værdi til en variabel. |
| `==` | Sammenligning | Kontrollerer, om to værdier er ens. |
| `~=` | Sammenligning | Kontrollerer, om to værdier ikke er ens. |
| `<` | Sammenligning | Kontrollerer, om en værdi er mindre end en anden. |
| `%` | Aritmetisk operator | Beregner resten ved division. |
| `return` | Kontrolstruktur | Afslutter en funktion eller et script og returnerer en værdi. |
| `{err = "message"}` | Fejlrespons | Returnerer en Redis-fejl med den angivne fejlbesked. |
| `--` | Kommentar | Angiver en enkeltlinjekommentar i Lua. |
| `nil` | Datatype | Repræsenterer fraværet af en værdi. |

## Opgave 1 – Start Redis

Redis blev startet via Docker Compose og verificeret med
PING, som returnerede PONG.

En nøgle med navnet stop:LAB06:STOP-NORREPORT blev oprettet
med værdien "Norreport" og en levetid på 20 sekunder.

Inden udløb returnerede GET værdien "Norreport", og TTL
returnerede nøglens resterende levetid.

Efter udløb returnerede GET nil og TTL -2, hvilket
bekræfter, at Redis automatisk fjerner udløbne nøgler.

### Verificering af eksisterende rejsesøgning

MongoDB-testdata blev nulstillet med følgende kommando:

```powershell
docker compose exec -T mongo mongosh --quiet --file /scripts/lecture05/reset.js
```

Den eksisterende rejsesøgning blev derefter testet uden caching:

```powershell
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
```

| Parameter | Værdi |
|---|---|
| City | CPH |
| From | STOP-NORREPORT |
| To | STOP-AIRPORT |
| Date | 2026-10-02 |
| Time | 06:00-07:00 UTC |

Søgningen returnerede udelukkende LAB05-T-OK som forventet.
Den eksisterende søgefunktion fungerer derfor korrekt,
inden implementeringen af Redis-caching påbegyndes.

PostgreSQLs eksterne port blev ændret til 5433 og MongoDBs
til 27018 for at undgå portkonflikter med Lecture 5.
MongoDBs connection string blev tilpasset tilsvarende.
Den øvrige C#-starterkode er uændret.

## Opgave 2 – Choose a cache key

### Mangelfuld cache key

Følgende cache key blev anvendt med en levetid på 300 sekunder:

`search:LAB06:CPH:STOP-NORREPORT:STOP-AIRPORT`

| Søgning | Tidsinterval (UTC) | Resultat |
|---|---|---|
| MongoDB morgensøgning | 06:00-07:00 | LAB05-T-OK |
| MongoDB aftensøgning | 18:00-19:00 | [] |
| Redis GET | Ikke specificeret | LAB05-T-OK |

Problemet med denne cache key er, at den ikke indeholder
søgningens start- og sluttidspunkt.

To søgninger med forskellige tidsintervaller vil derfor
generere den samme cache key.

Dette kaldes en cache key collision og kan medføre,
at brugeren modtager et forkert søgeresultat.

## Cache tests
For at køre testene, skriv:

```powershell
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj 
```
### C#-funktioner

| Funktion | Beskrivelse |
|---|---|
| `Uri.EscapeDataString()` | Encoder specialtegn, så de ikke forveksles med nøglens separatorer. |
| `UtcDateTime` | Property, der repræsenterer tidspunktet i UTC. |
| `ToString("O")` | Formaterer et tidspunkt i et standardiseret round-trip-format. |
| `CultureInfo.InvariantCulture` | Sikrer kultur-uafhængig formatering. |
| `string.IsNullOrWhiteSpace()` | Kontrollerer, om en streng er null, tom eller udelukkende består af whitespace. |
| `DateTimeOffset.Parse()` | Konverterer en tekststreng til et tidspunkt med UTC-offset. |
| `ArgumentException` | Exception, der anvendes, når et argument til en metode er ugyldigt. |

### Komplet cache key

Der er implementeret en CacheKey-klasse med en Build-metode,
som genererer en cache key baseret på alle fem søgeparametre
samt en versionsidentifikator (v2).

Tidspunkter normaliseres til UTC, og alle søgeparametre
encodes med Uri.EscapeDataString() for at undgå konflikter
med nøglens separatorer.

### Testresultater

| Test | Forventet resultat | Status |
|---|---|---|
| Morgen- og aftensøgning | Forskellige nøgler | Bestået |
| Omvendt rejseretning | Forskellige nøgler | Bestået |
| Samme tidspunkt med forskellige UTC-offsets | Identiske nøgler | Bestået |
| ID'er med kolon | Forskellige nøgler | Bestået |
| Case-sensitive ID'er | Forskellige nøgler | Bestået |
| Tomt ID | ArgumentException | Bestået |
| Sluttidspunkt før starttidspunkt | ArgumentException | Bestået |
| Identiske start- og sluttidspunkter | ArgumentException | Bestået |

Testene blev kørt med følgende kommando:

dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj

### Konklusion

Den oprindelige cache key kunne ikke skelne mellem søgninger
med forskellige tidsintervaller. Derfor kunne en aftensøgning
fejlagtigt modtage morgensøgningens resultat.

Den nye cache key løser problemet ved at inkludere alle
søgeparametre, normalisere tidspunkter til UTC og encode
separatorer i de enkelte værdier.

## Opgave 3 – Caching af rejsesøgninger

### Formål

Formålet med opgaven er at implementere Cache-Aside Pattern
omkring den eksisterende MongoDB-søgning ved hjælp af Redis.

Implementeringen skal reducere antallet af MongoDB-kald ved
gentagne søgninger samt håndtere ugyldige cachede værdier,
tomme søgeresultater og forbindelsesfejl.

### Implementering

Følgende filer er oprettet:

- CachedSearchResult.cs
- CachedJourneySearch.cs
- CachedJourneySearchTests.cs

Den eksisterende MongoJourneySearch er bevaret, og CacheKey-klassen
fra opgave 2 genbruges til generering og validering af cache keys.

Ved en søgning udføres følgende:

1. Søgeparametrene valideres.
2. En komplet cache key genereres.
3. Redis undersøges for et eksisterende resultat.
4. Ved cache hit returneres det cachede resultat.
5. Ved cache miss hentes resultatet fra MongoDB.
6. Resultatet gemmes i Redis med en TTL på 20 sekunder.
7. Søgeresultatet returneres.

TTL er konfigurerbar gennem constructoren i CachedJourneySearch
og fornyes ikke ved cache hit.

### Cacheformat

Cachede søgeresultater gemmes med følgende struktur:

```json
{
    "schemaVersion": 2,
    "cachedAtUtc": "2026-11-29T15:00:00Z",
    "items": []
}
```

Tidspunktet er et eksempel. Det aktuelle UTC-tidspunkt anvendes,
når et søgeresultat gemmes.

| Property | Beskrivelse |
|---|---|
| schemaVersion | Versionen af cacheformatet. |
| cachedAtUtc | Tidspunktet for caching i UTC. |
| items | Listen over søgeresultater. |

Værdien og dens TTL gemmes atomisk ved hjælp af StringSetAsync().

### Validering af cachede værdier

Inden et cachet resultat returneres, kontrolleres følgende:

- JSON kan deserialiseres.
- SchemaVersion er 2.
- CachedAtUtc indeholder et gyldigt UTC-tidspunkt.
- CachedAtUtc ligger ikke i fremtiden.
- Items indeholder en gyldig liste.
- Obligatoriske properties i journey-objekterne findes.
- ID'er og valuta er ikke tomme.
- Pris og antal ledige pladser er ikke negative.
- Ankomsttidspunktet ligger efter afgangstidspunktet.

Et tomt søgeresultat accepteres som et gyldigt resultat.

Ugyldige cachede værdier behandles som cache miss,
hvorefter resultatet hentes fra MongoDB.

### Håndtering af forbindelsesfejl

| Situation | Adfærd |
|---|---|
| Redis-læsning fejler | Udskriver cache unavailable og fortsætter til MongoDB. |
| Redis-skrivning fejler | Udskriver cache write failed og returnerer MongoDB-resultatet. |
| MongoDB fejler med gyldig cache | Returnerer det cachede resultat uden MongoDB-kald. |
| MongoDB fejler uden gyldig cache | Rapporterer search error. |

En mislykket MongoDB-søgning returnerer ikke en tom liste,
da dette ville få en søgefejl til at fremstå som en vellykket
søgning uden afgange.

---

### Forberedelse af testmiljø

Alle terminalkommandoer udføres fra lecture-6-mappen.

Start Docker-containerne:

```powershell
docker compose up -d
```

Kontrollér, at containerne kører:

```powershell
docker compose ps
```

Kontrollér, at Redis er tilgængelig:

```powershell
docker compose exec -T redis redis-cli PING
```

Forventet resultat:

```text
PONG
```

Testene forudsætter, at MongoDB indeholder testdata fra
lecture 5.

Hvis testdata mangler, kan de gendannes med:

```powershell
docker compose exec -T mongo mongosh --quiet --file /scripts/lecture05/reset.js
```

Bemærk, at reset-scriptet gendanner testdata og derfor kun
bør anvendes i det isolerede testmiljø.

---

### Test 1 – Cache hit, cache miss og TTL

Formålet er at verificere, at søgeresultater gemmes i Redis,
og at gentagne søgninger ikke foretager unødvendige MongoDB-kald.

Udkommentér alle kald til testklasser i Program.cs:

```csharp
// CacheKeyTests.Run();
// await CachedJourneySearchTests.Run(cache);
// await CachedJourneySearchTests.TestEmptyResult(cache);
```

Kontrollér, at request i Program.cs anvender morgensøgningen:

```csharp
var request = new SearchRequest(
    "CPH",
    "STOP-NORREPORT",
    "STOP-AIRPORT",
    DateTimeOffset.Parse("2026-10-02T06:00:00Z"),
    DateTimeOffset.Parse("2026-10-02T07:00:00Z"));
```

Vent mindst 20 sekunder, så et eventuelt tidligere cachet
resultat er udløbet.

Kør applikationen:

```powershell
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
```

Første kørsel skal resultere i cache miss og ét MongoDB-kald.

Gentag kommandoen inden for 20 sekunder.

Anden kørsel skal resultere i cache hit og nul MongoDB-kald.

Vent derefter mindst 20 sekunder, og kør kommandoen igen.

Tredje kørsel skal resultere i cache miss og ét MongoDB-kald,
da det cachede resultat er udløbet.

#### Testresultater

| Kørsel | Cache-status | MongoDB-kald | Status |
|---|---|---|---|
| Første kørsel | miss | 1 | Bestået |
| Anden kørsel | hit | 0 | Bestået |
| Tredje kørsel | miss | 1 | Bestået |

Testen demonstrerer, at gentagne søgninger kan udføres
uden MongoDB-kald, indtil det cachede resultat udløber.

---

### Test 2 – Integrationstest af ugyldige cachede værdier

Formålet er at verificere, at applikationen håndterer
ugyldige værdier i Redis uden at crashe eller returnere
forkerte søgeresultater.

Testene er implementeret i CachedJourneySearchTests.cs.

Aktivér følgende testkald nederst i Program.cs:

```csharp
await CachedJourneySearchTests.Run(cache);
```

De øvrige testkald kan være udkommenteret:

```csharp
// CacheKeyTests.Run();
// await CachedJourneySearchTests.TestEmptyResult(cache);
```

Kør applikationen:

```powershell
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
```

Testmetoden udfører automatisk følgende for hver test:

1. Indsætter en ugyldig værdi i Redis.
2. Registrerer antallet af MongoDB-kald før søgningen.
3. Udfører en søgning gennem CachedJourneySearch.
4. Kontrollerer, at MongoDB bliver kaldt præcis én gang.
5. Kontrollerer, at resultatet indeholder præcis én afgang.
6. Kontrollerer, at afgangen LAB05-T-OK returneres.
7. Udskriver, om testen er bestået.

#### Faktisk terminaloutput

```text
Test: Invalid JSON
invalid
miss
Passed: True

Test: Invalid schema version
invalid
miss
Passed: True

Test: Missing timestamp
invalid
miss
Passed: True

Test: Invalid journey
invalid
miss
Passed: True
```

#### Testresultater

| Test | Cache-status | MongoDB-kald pr. test | Status |
|---|---|---|---|
| Ugyldig JSON | invalid, miss | 1 | Bestået |
| Forkert schema version | invalid, miss | 1 | Bestået |
| Manglende timestamp | invalid, miss | 1 | Bestået |
| Ugyldigt journey-objekt | invalid, miss | 1 | Bestået |

Alle fire tests returnerede Passed: True.

Testmetoden kontrollerer automatisk MongoDB-kald og
søgeresultatet. Logbeskeden invalid verificeres visuelt
gennem terminaloutputtet.

Ugyldige cachede værdier overskrives med resultatet
fra MongoDB, hvis søgningen lykkes.

Testmetoden sletter automatisk den anvendte cache key
efter afslutning gennem en finally-blok.

Udkommentér testkaldet efter testen:

```csharp
// await CachedJourneySearchTests.Run(cache);
```

---

### Test 3 – Integrationstest af tomme søgeresultater

Formålet er at verificere, at tomme søgeresultater også
gemmes i Redis.

Dette kaldes negative caching og reducerer antallet af
unødvendige databasekald ved gentagne søgninger, hvor
der ikke findes nogen afgange.

Aktivér følgende testkald nederst i Program.cs:

```csharp
await CachedJourneySearchTests.TestEmptyResult(cache);
```

De øvrige testkald kan være udkommenteret.

Kør applikationen:

```powershell
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
```

Testmetoden anvender automatisk aftensøgningen mellem
18:00 og 19:00 UTC den 2. oktober 2026.

Der findes ingen afgange i dette tidsinterval.

Testmetoden udfører to identiske søgninger og kontrollerer:

- Første søgning returnerer en tom liste.
- Første søgning foretager ét MongoDB-kald.
- Anden søgning returnerer en tom liste.
- Anden søgning foretager ingen yderligere MongoDB-kald.

#### Faktisk terminaloutput

```text
Test af tomme søgeresultater
miss
Første søgning: True
hit
Anden søgning: True
```

#### Testresultater

| Kørsel | Cache-status | Resultat | Nye MongoDB-kald | Status |
|---|---|---|---|---|
| Første søgning | miss | [] | 1 | Bestået |
| Anden søgning | hit | [] | 0 | Bestået |

Begge tests returnerede True.

Testmetoden sletter automatisk den anvendte cache key
før og efter testen.

Udkommentér testkaldet efter testen:

```csharp
// await CachedJourneySearchTests.TestEmptyResult(cache);
```

---

### Test 4 – Tidsmåling under normale driftsforhold

Formålet er at måle forskellen i søgetid mellem cache hit
og cache miss.

Tidsmålingen foretages ved hjælp af Stopwatch i Program.cs.

Udkommentér alle kald til testklasser:

```csharp
// CacheKeyTests.Run();
// await CachedJourneySearchTests.Run(cache);
// await CachedJourneySearchTests.TestEmptyResult(cache);
```

Ændr request i Program.cs til aftensøgningen:

```csharp
var request = new SearchRequest(
    "CPH",
    "STOP-NORREPORT",
    "STOP-AIRPORT",
    DateTimeOffset.Parse("2026-10-02T18:00:00Z"),
    DateTimeOffset.Parse("2026-10-02T19:00:00Z"));
```

Vent mindst 20 sekunder, så et eventuelt tidligere
cachet resultat er udløbet.

Kør applikationen:

```powershell
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
```

#### Faktisk terminaloutput – Første aftensøgning

```text
miss
[]
MongoDB calls: 1
Elapsed time: 52 ms
```

Gentag kommandoen inden for 20 sekunder.

#### Faktisk terminaloutput – Anden aftensøgning

```text
hit
[]
MongoDB calls: 0
Elapsed time: 24 ms
```

Ændr derefter request tilbage til morgensøgningen:

```csharp
var request = new SearchRequest(
    "CPH",
    "STOP-NORREPORT",
    "STOP-AIRPORT",
    DateTimeOffset.Parse("2026-10-02T06:00:00Z"),
    DateTimeOffset.Parse("2026-10-02T07:00:00Z"));
```

Vent om nødvendigt 20 sekunder, så et tidligere cachet
resultat for morgensøgningen er udløbet.

Kør applikationen igen.

#### Faktisk terminaloutput – Morgensøgning

```text
miss
[{"cityId":"CPH","routeId":"LINE-M2","fromStopId":"STOP-NORREPORT","toStopId":"STOP-AIRPORT","tripId":"LAB05-T-OK","departureUtc":"2026-10-02T06:20:00+00:00","arrivalUtc":"2026-10-02T06:40:00+00:00","availableSeats":10,"price":36.00,"currency":"DKK"}]
MongoDB calls: 1
Elapsed time: 56 ms
```

#### Testresultater

| Søgning | Cache-status | MongoDB-kald | Søgetid |
|---|---|---|---|
| Første aftensøgning | miss | 1 | 52 ms |
| Anden aftensøgning | hit | 0 | 24 ms |
| Morgensøgning | miss | 1 | 56 ms |

Ved gentagelse af aftensøgningen blev søgetiden reduceret
fra 52 ms til 24 ms, svarende til ca. 54 %.

Samtidig blev antallet af MongoDB-kald reduceret fra 1 til 0.

---

### Test 5 – Nedbrud af Redis

Formålet er at verificere, at applikationen fortsat kan
returnere søgeresultater, selvom Redis er utilgængelig.

Kontrollér, at morgensøgningen anvendes i Program.cs,
og at alle kald til testklasser er udkommenteret:

```csharp
// CacheKeyTests.Run();
// await CachedJourneySearchTests.Run(cache);
// await CachedJourneySearchTests.TestEmptyResult(cache);
```

Stop Redis-containeren:

```powershell
docker compose stop redis
```

Kontrollér containerens status:

```powershell
docker compose ps -a
```

Redis skal være stoppet, mens MongoDB og PostgreSQL
fortsat skal køre.

Kør applikationen:

```powershell
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
```

#### Faktisk terminaloutput

```text
cache unavailable
miss
cache write failed
[{"cityId":"CPH","routeId":"LINE-M2","fromStopId":"STOP-NORREPORT","toStopId":"STOP-AIRPORT","tripId":"LAB05-T-OK","departureUtc":"2026-10-02T06:20:00+00:00","arrivalUtc":"2026-10-02T06:40:00+00:00","availableSeats":10,"price":36.00,"currency":"DKK"}]
MongoDB calls: 1
Elapsed time: 11012 ms
```

#### Testresultater

| Kontrol | Resultat |
|---|---|
| Redis-læsning | cache unavailable |
| Cache-status | miss |
| Redis-skrivning | cache write failed |
| Søgeresultat | LAB05-T-OK |
| MongoDB-kald | 1 |
| Søgetid | 11012 ms |
| Status | Bestået |

Testen er bestået, da applikationen returnerer det korrekte
søgeresultat på trods af både læse- og skrivefejl i Redis.

Søgetiden er dog væsentligt højere end under normale
driftsforhold.

Start Redis igen:

```powershell
docker compose start redis
```

Kontrollér forbindelsen:

```powershell
docker compose exec -T redis redis-cli PING
```

Faktisk resultat:

```text
PONG
```

---

### Test 6 – Nedbrud af MongoDB med gyldig cache

Formålet er at verificere, at applikationen kan returnere
et cachet søgeresultat, selvom MongoDB er utilgængelig.

Kontrollér, at både Redis og MongoDB kører, og at alle
testkald i Program.cs fortsat er udkommenteret.

Morgensøgningen skal fortsat anvendes.

Vent mindst 20 sekunder, hvis der findes et tidligere
cachet resultat.

Kør applikationen:

```powershell
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
```

#### Faktisk terminaloutput før nedbrud

```text
miss
[{"cityId":"CPH","routeId":"LINE-M2","fromStopId":"STOP-NORREPORT","toStopId":"STOP-AIRPORT","tripId":"LAB05-T-OK","departureUtc":"2026-10-02T06:20:00+00:00","arrivalUtc":"2026-10-02T06:40:00+00:00","availableSeats":10,"price":36.00,"currency":"DKK"}]
MongoDB calls: 1
Elapsed time: 52 ms
```

Stop straks MongoDB-containeren:

```powershell
docker compose stop mongo
```

Kør applikationen igen, inden det cachede resultat
udløber efter 20 sekunder:

```powershell
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
```

#### Faktisk terminaloutput efter nedbrud

```text
hit
[{"cityId":"CPH","routeId":"LINE-M2","fromStopId":"STOP-NORREPORT","toStopId":"STOP-AIRPORT","tripId":"LAB05-T-OK","departureUtc":"2026-10-02T06:20:00+00:00","arrivalUtc":"2026-10-02T06:40:00+00:00","availableSeats":10,"price":36.00,"currency":"DKK"}]
MongoDB calls: 0
Elapsed time: 45 ms
```

#### Testresultater

| Kontrol | Resultat |
|---|---|
| Cache-status | hit |
| Søgeresultat | LAB05-T-OK |
| MongoDB-kald | 0 |
| Søgetid | 45 ms |
| Status | Bestået |

Testen er bestået, da applikationen returnerer det korrekte
søgeresultat uden at kontakte MongoDB.

MongoDB skal forblive stoppet til næste test.

---

### Test 7 – Nedbrud af MongoDB uden gyldig cache

Formålet er at verificere, at applikationen rapporterer
en søgefejl, hvis MongoDB er utilgængelig, og der ikke
findes et gyldigt cachet resultat.

MongoDB skal fortsat være stoppet fra den foregående test.

Vent mindst 20 sekunder, så det cachede resultat udløber.

Kør applikationen:

```powershell
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
```

#### Faktisk terminaloutput

```text
miss
search error
MongoDB calls: 1
Elapsed time: 2040 ms
```

#### Testresultater

| Kontrol | Resultat |
|---|---|
| Cache-status | miss |
| Søgeresultat | search error |
| MongoDB-søgeforsøg | 1 |
| Søgetid | 2040 ms |
| Status | Bestået |

MongoDB calls: 1 angiver, at der blev foretaget ét
søgeforsøg, ikke at søgningen lykkedes.

Testen er bestået, da applikationen rapporterer en
søgefejl frem for at returnere et tomt søgeresultat.

Start MongoDB igen:

```powershell
docker compose start mongo
```

---

### Samlede tidsmålinger

| Situation | Cache-status | MongoDB-kald | Søgetid |
|---|---|---|---|
| Aftensøgning | miss | 1 | 52 ms |
| Gentaget aftensøgning | hit | 0 | 24 ms |
| Morgensøgning | miss | 1 | 56 ms |
| Redis utilgængelig | miss | 1 | 11012 ms |
| Morgensøgning efter genstart af Redis | miss | 1 | 52 ms |
| MongoDB utilgængelig med gyldig cache | hit | 0 | 45 ms |
| MongoDB utilgængelig uden gyldig cache | miss | 1 | 2040 ms |

Tidsmålingen inkluderer Redis-læsning, MongoDB-søgning,
eventuel Redis-skrivning og behandling af søgeresultatet.

Etableringen af Redis-forbindelsen og programmets opstart
indgår ikke i tidsmålingen.

Målingerne er enkeltstående målinger og ikke gennemsnit
fra en egentlig performance-test.

### Analyse af tidsmålinger

#### Normale driftsforhold

Ved gentagelse af aftensøgningen blev søgetiden reduceret
fra 52 ms til 24 ms, svarende til ca. 54 %.

Samtidig blev antallet af MongoDB-kald reduceret fra 1 til 0.

Dette demonstrerer, hvordan caching kan reducere belastningen
på MongoDB og forbedre svartiden ved gentagne søgninger.

#### Nedbrud af Redis

Redis-forbindelsen er konfigureret med følgende indstillinger:

| Indstilling | Værdi |
|---|---|
| ConnectTimeout | 500 ms |
| AsyncTimeout | 500 ms |
| ConnectRetry | 1 |
| AbortOnConnectFail | false |

På trods af disse indstillinger blev den faktiske søgetid
målt til 11012 ms under Redis-nedbruddet.

Dette demonstrerer, at en konfigureret timeout ikke
nødvendigvis svarer til den samlede ventetid.

Applikationen forsøger både at læse fra Redis og efterfølgende
at skrive til Redis, selvom forbindelsen er utilgængelig.

StackExchange.Redis har desuden interne mekanismer til
håndtering af forbindelser, køer og genoprettelse af
forbindelser, som kan påvirke ventetiden.

Da Redis-operationerne ikke er blevet målt individuelt,
kan den præcise årsag til den samlede ventetid ikke fastslås.

Applikationen kunne dog fortsat returnere det korrekte
søgeresultat fra MongoDB.

#### Nedbrud af MongoDB

Ved MongoDB-nedbrud med et gyldigt cachet resultat kunne
søgningen gennemføres på 45 ms uden MongoDB-kald.

Da det cachede resultat var udløbet, kunne søgningen
ikke længere gennemføres.

Applikationen rapporterede derfor search error efter
2040 ms.

Dette stemmer overens med MongoDB-forbindelsens
ServerSelectionTimeout på 2000 ms.

---

### Oprydning efter test

Kontrollér, at alle Docker-containere kører:

```powershell
docker compose ps
```

Kontrollér, at Redis svarer:

```powershell
docker compose exec -T redis redis-cli PING
```

Kontrollér, at alle testkald i Program.cs er udkommenteret:

```csharp
// CacheKeyTests.Run();
// await CachedJourneySearchTests.Run(cache);
// await CachedJourneySearchTests.TestEmptyResult(cache);
```

Kontrollér, at Program.cs anvender morgensøgningen.

Applikationen kan nu igen anvendes til almindelige
rejsesøgninger med caching.

---

### Konklusion

Implementeringen af Cache-Aside Pattern reducerer antallet
af MongoDB-kald og kan forbedre svartiden ved gentagne
søgninger.

Redis fungerer som en optimering frem for en nødvendig
afhængighed for rejsesøgningen.

Implementeringen håndterer:

- Validering af søgeparametre.
- Generering af komplette cache keys.
- Cache hit og cache miss.
- Konfigurerbar TTL.
- Automatisk udløb af cachede værdier.
- Ugyldige cachede værdier.
- Caching af tomme søgeresultater.
- Forbindelsesfejl i Redis.
- Forbindelsesfejl i MongoDB.

Ved Redis-nedbrud kan applikationen fortsat returnere
resultater fra MongoDB, men testene viser, at dette kan
medføre en betydelig forøgelse af svartiden.

Ved MongoDB-nedbrud kan gyldige cachede resultater
fortsat returneres, indtil deres TTL udløber.

Hvis der ikke findes et gyldigt cachet resultat,
rapporteres en søgefejl frem for et tomt søgeresultat.

Alle gennemførte funktionelle tests er bestået.

## Opgave 4 – Test af cachede rejsesøgninger

### Formål

Formålet med opgaven er at verificere funktionaliteten af
Cache-Aside-implementeringen fra opgave 3.

Følgende scenarier testes:

- Test A: Gentagne søgninger.
- Test B: Caching af tomme søgeresultater.
- Test C: Udløb af cachede værdier.
- Test D: Håndtering af ugyldige cachede værdier.

Testene er implementeret som automatiserede integrationstests
i C# frem for manuelle Redis CLI-kommandoer.

### Implementering

Den eksisterende CachedJourneySearchTests.cs fra opgave 3
er blevet udvidet med følgende metoder:

| Metode | Formål |
|---|---|
| ExecuteSearch() | Udfører en søgning og registrerer testoplysninger. |
| TestRepeatSearch() | Tester gentagne søgninger. |
| TestEmptyResult() | Tester caching af tomme søgeresultater. |
| TestExpiredResult() | Tester udløb og fornyelse af cachede værdier. |
| Run() | Tester håndtering og erstatning af ugyldige cachede værdier. |

ExecuteSearch() er en fælles hjælpefunktion, som registrerer:

- Cache key.
- Datakilde.
- Returnerede trip IDs.
- Antal MongoDB-kald.
- Søgetid i millisekunder.

Antallet af MongoDB-kald beregnes som differencen mellem
antallet af kald før og efter den enkelte søgning.

Datakilden bestemmes ud fra, om søgningen har foretaget
et MongoDB-kald.

Stopwatch anvendes til at måle tiden for den enkelte søgning.

Den eksisterende Cache-Aside-implementering og MongoDB-søgning
er ikke ændret i denne opgave.

### Anvendte cache keys

Morgensøgning mellem 06:00 og 07:00 UTC:

```text
search:LAB06:v2:CPH:STOP-NORREPORT:STOP-AIRPORT:2026-10-02T06%3A00%3A00.0000000Z:2026-10-02T07%3A00%3A00.0000000Z
```

Aftensøgning mellem 18:00 og 19:00 UTC:

```text
search:LAB06:v2:CPH:STOP-NORREPORT:STOP-AIRPORT:2026-10-02T18%3A00%3A00.0000000Z:2026-10-02T19%3A00%3A00.0000000Z
```

Begge søgninger anvender følgende parametre:

| Parameter | Værdi |
|---|---|
| CityId | CPH |
| FromStopId | STOP-NORREPORT |
| ToStopId | STOP-AIRPORT |
| Dato | 2026-10-02 |
| Cache TTL | 20 sekunder |

Morgensøgningen forventes at returnere LAB05-T-OK,
mens aftensøgningen forventes at returnere en tom liste.

---

### Forberedelse af testmiljø

Alle terminalkommandoer udføres fra lecture-6-mappen.

Start Docker-containerne:

```powershell
docker compose up -d
```

Kontrollér, at containerne kører:

```powershell
docker compose ps
```

Kontrollér Redis-forbindelsen:

```powershell
docker compose exec -T redis redis-cli PING
```

Forventet resultat:

```text
PONG
```

Testene forudsætter, at MongoDB indeholder testdata
fra lecture 5.

Hvis testdata mangler, kan de gendannes med:

```powershell
docker compose exec -T mongo mongosh --quiet --file /scripts/lecture05/reset.js
```

Reset-scriptet bør kun anvendes i det isolerede testmiljø.

Testene aktiveres individuelt nederst i Program.cs.

Den almindelige rejsesøgning i Program.cs kan forblive aktiv,
da hver test opretter sin egen MongoJourneySearch-instans
med en separat tæller for MongoDB-kald.

Den almindelige søgning udskrives derfor inden testresultaterne,
men indgår ikke i testenes registrerede antal MongoDB-kald
eller søgetider.

---

### Test A – Gentaget søgning

Formålet er at verificere, at en gentaget søgning returnerer
det samme resultat fra Redis uden yderligere MongoDB-kald.

#### Udførelse

Aktivér TestRepeatSearch() nederst i Program.cs,
og udkommentér de øvrige testkald:

```csharp
// CacheKeyTests.Run();
// await CachedJourneySearchTests.Run(cache);
// await CachedJourneySearchTests.TestEmptyResult(cache);
// await CachedJourneySearchTests.TestExpiredResult(cache);

await CachedJourneySearchTests.TestRepeatSearch(cache);
```

Kør applikationen:

```powershell
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
```

Testmetoden udfører automatisk følgende:

1. Genererer morgensøgningens komplette cache key.
2. Sletter den specifikke cache key med KeyDeleteAsync().
3. Udfører morgensøgningen.
4. Kontrollerer, at MongoDB kaldes præcis én gang.
5. Kontrollerer, at LAB05-T-OK returneres.
6. Gentager søgningen umiddelbart efter første søgning.
7. Kontrollerer, at der ikke foretages yderligere MongoDB-kald.
8. Sammenligner søgeresultaterne med SequenceEqual().
9. Sletter cache key efter afslutning af testen.

SequenceEqual() anvendes til at kontrollere, at begge
søgeresultater indeholder identiske journey-objekter
i samme rækkefølge.

#### Testresultater

Anvendt cache key: Morgensøgningens cache key.

| Kontrol | Første søgning | Anden søgning |
|---|---|---|
| Cache-status | miss | hit |
| Datakilde | MongoDB | Redis |
| Trip IDs | LAB05-T-OK | LAB05-T-OK |
| MongoDB-kald | 1 | 0 |
| Søgetid | 2 ms | 6 ms |
| Passed | True | True |

Faktisk afsluttende terminaloutput:

```text
Test A bestået: True
```

Testen er bestået, da begge søgninger returnerer identiske
resultater, og den anden søgning ikke foretager yderligere
MongoDB-kald.

Udkommentér testkaldet efter testen:

```csharp
// await CachedJourneySearchTests.TestRepeatSearch(cache);
```

---

### Test B – Caching af tomme søgeresultater

Formålet er at verificere, at tomme søgeresultater også
gemmes i Redis.

Dette kaldes negative caching og reducerer antallet af
unødvendige databasekald ved gentagne søgninger, hvor
der ikke findes nogen afgange.

#### Udførelse

Aktivér TestEmptyResult() nederst i Program.cs,
og udkommentér de øvrige testkald:

```csharp
// CacheKeyTests.Run();
// await CachedJourneySearchTests.Run(cache);
// await CachedJourneySearchTests.TestRepeatSearch(cache);
// await CachedJourneySearchTests.TestExpiredResult(cache);

await CachedJourneySearchTests.TestEmptyResult(cache);
```

Kør applikationen:

```powershell
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
```

Testmetoden udfører automatisk følgende:

1. Genererer aftensøgningens komplette cache key.
2. Sletter et eventuelt tidligere cachet resultat.
3. Udfører aftensøgningen mellem 18:00 og 19:00 UTC.
4. Kontrollerer, at MongoDB returnerer en tom liste.
5. Kontrollerer, at der er foretaget ét MongoDB-kald.
6. Gentager den samme søgning.
7. Kontrollerer, at Redis returnerer en tom liste.
8. Kontrollerer, at der ikke foretages yderligere MongoDB-kald.
9. Sletter cache key efter afslutning af testen.

#### Testresultater

Anvendt cache key: Aftensøgningens cache key.

| Kontrol | Første søgning | Anden søgning |
|---|---|---|
| Cache-status | miss | hit |
| Datakilde | MongoDB | Redis |
| Trip IDs | [] | [] |
| MongoDB-kald | 1 | 0 |
| Søgetid | 2 ms | 4 ms |
| Passed | True | True |

Faktisk afsluttende terminaloutput:

```text
Test B bestået: True
```

Testen er bestået, da det tomme søgeresultat returneres
fra Redis ved anden søgning uden yderligere MongoDB-kald.

Udkommentér testkaldet efter testen:

```csharp
// await CachedJourneySearchTests.TestEmptyResult(cache);
```

---

### Test C – Udløb af cachede værdier

Formålet er at verificere, at applikationen henter et nyt
resultat fra MongoDB, når en cache key udløber.

Det kontrolleres desuden, at det nye resultat gemmes
med en ny TTL.

#### Udførelse

Aktivér TestExpiredResult() nederst i Program.cs,
og udkommentér de øvrige testkald:

```csharp
// CacheKeyTests.Run();
// await CachedJourneySearchTests.Run(cache);
// await CachedJourneySearchTests.TestRepeatSearch(cache);
// await CachedJourneySearchTests.TestEmptyResult(cache);

await CachedJourneySearchTests.TestExpiredResult(cache);
```

Kør applikationen:

```powershell
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
```

Testmetoden udfører automatisk følgende:

1. Genererer morgensøgningens komplette cache key.
2. Sletter et eventuelt tidligere cachet resultat.
3. Udfører morgensøgningen.
4. Kontrollerer, at MongoDB returnerer LAB05-T-OK.
5. Ændrer cache key's TTL til ét sekund med KeyExpireAsync().
6. Kontrollerer hvert 100. millisekund, om nøglen eksisterer.
7. Fortsætter, når nøglen er udløbet.
8. Gentager morgensøgningen.
9. Kontrollerer, at MongoDB bliver kaldt igen.
10. Kontrollerer, at søgeresultaterne er identiske.
11. Kontrollerer, at resultatet er gemt med en ny TTL.
12. Sletter cache key efter afslutning af testen.

KeyExistsAsync() anvendes til at kontrollere, om nøglen
er udløbet, frem for manuelt at kontrollere, om Redis CLI's
TTL-kommando returnerer -2.

Task.Delay(100) anvendes mellem kontrollerne for at undgå
kontinuerlige forespørgsler til Redis.

Der er tilføjet en timeout på fem sekunder for venteløkken,
så testen ikke fortsætter uendeligt, hvis nøglen mod
forventning ikke udløber.

#### Testresultater

Anvendt cache key: Morgensøgningens cache key.

| Kontrol | Første søgning | Anden søgning |
|---|---|---|
| Cache-status | miss | miss |
| Datakilde | MongoDB | MongoDB |
| Trip IDs | LAB05-T-OK | LAB05-T-OK |
| MongoDB-kald | 1 | 1 |
| Søgetid | 2 ms | 2 ms |
| Passed | True | True |

| TTL-kontrol | Resultat |
|---|---|
| TTL ændret til ét sekund | True |
| Cache key udløbet | Ja |
| Ny TTL | 19,998 sekunder |
| TTL test bestået | True |
| Samlede MongoDB-kald | 2 |

Faktisk terminaloutput fra TTL-kontrollen:

```text
TTL ændret: True
Cache key er udløbet
```

Efter anden søgning:

```text
Ny TTL: 19,998 sekunder
TTL test bestået: True

Test C bestået: True
```

Testen er bestået, da MongoDB bliver kaldt igen efter
udløb af det cachede resultat.

Den nye TTL på 19,998 sekunder stemmer overens med,
at resultatet er blevet gemt igen med den konfigurerede
levetid på 20 sekunder.

Udkommentér testkaldet efter testen:

```csharp
// await CachedJourneySearchTests.TestExpiredResult(cache);
```

---

### Test D – Ugyldige cachede værdier

Formålet er at verificere, at applikationen identificerer
ugyldige cachede værdier, henter det korrekte resultat
fra MongoDB og erstatter den ugyldige værdi i Redis.

Den eksisterende Run()-metode fra opgave 3 er blevet
udvidet med registrering af testoplysninger, kontrol af
manglende items samt kontrol af den erstattede cacheværdi
og dens TTL.

#### Udførelse

Aktivér Run() nederst i Program.cs,
og udkommentér de øvrige testkald:

```csharp
// CacheKeyTests.Run();
// await CachedJourneySearchTests.TestRepeatSearch(cache);
// await CachedJourneySearchTests.TestEmptyResult(cache);
// await CachedJourneySearchTests.TestExpiredResult(cache);

await CachedJourneySearchTests.Run(cache);
```

Kør applikationen:

```powershell
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
```

Testmetoden indsætter følgende ugyldige værdier:

| Test | Ugyldig værdi |
|---|---|
| Invalid JSON | not-json |
| Invalid schema version | JSON med schemaVersion 1 |
| Missing items | JSON uden items-property |
| Missing timestamp | JSON uden cachedAtUtc-property |
| Invalid journey | Journey-objekt med manglende obligatoriske properties |

De sidste to scenarier er ekstra tests, som er bevaret
fra opgave 3.

For hvert scenarie udføres automatisk følgende:

1. Indsætter den ugyldige værdi med en TTL på 20 sekunder.
2. Registrerer antallet af MongoDB-kald før søgningen.
3. Udfører morgensøgningen.
4. Kontrollerer, at MongoDB bliver kaldt præcis én gang.
5. Kontrollerer, at LAB05-T-OK returneres.
6. Henter den erstattede værdi direkte fra Redis.
7. Deserialiserer den erstattede værdi.
8. Kontrollerer schemaVersion og cachedAtUtc.
9. Sammenligner cachede items med MongoDB-resultatet.
10. Kontrollerer, at den erstattede værdi har en gyldig TTL.
11. Udskriver, om testen er bestået.

Efter afslutning slettes den anvendte cache key
automatisk gennem en finally-blok.

#### Testresultater

Alle fem tests anvender morgensøgningens cache key.

| Test | Cache-status | Datakilde | Trip IDs | MongoDB-kald | Søgetid |
|---|---|---|---|---|---|
| Invalid JSON | invalid, miss | MongoDB | LAB05-T-OK | 1 | 6 ms |
| Invalid schema version | invalid, miss | MongoDB | LAB05-T-OK | 1 | 3 ms |
| Missing items | invalid, miss | MongoDB | LAB05-T-OK | 1 | 2 ms |
| Missing timestamp | invalid, miss | MongoDB | LAB05-T-OK | 1 | 3 ms |
| Invalid journey | invalid, miss | MongoDB | LAB05-T-OK | 1 | 2 ms |

#### Kontrol af erstattede cacheværdier

| Test | Search passed | Cache repaired | Ny TTL | Passed |
|---|---|---|---|---|
| Invalid JSON | True | True | 19,993 s | True |
| Invalid schema version | True | True | 19,998 s | True |
| Missing items | True | True | 19,999 s | True |
| Missing timestamp | True | True | 19,999 s | True |
| Invalid journey | True | True | 19,999 s | True |

Eksempel på faktisk terminaloutput fra Missing items:

```text
Test: Missing items
invalid
miss
Cache key: search:LAB06:v2:CPH:STOP-NORREPORT:STOP-AIRPORT:2026-10-02T06%3A00%3A00.0000000Z:2026-10-02T07%3A00%3A00.0000000Z
Data source: MongoDB
Trip IDs: [LAB05-T-OK]
MongoDB calls: 1
Elapsed time: 2 ms
Search passed: True
Cache repaired: True
New TTL: 19,999 seconds
Passed: True
```

Faktisk afsluttende terminaloutput:

```text
Test D bestået: True
```

Alle fem tests er bestået.

Logbeskeden invalid er verificeret visuelt gennem
terminaloutputtet.

Søgeresultater, MongoDB-kald, erstattede cacheværdier
og TTL er kontrolleret automatisk i testkoden.

Udkommentér testkaldet efter testen:

```csharp
// await CachedJourneySearchTests.Run(cache);
```

---

### Samlede testresultater

| Test | Scenarie | MongoDB-kald | Status |
|---|---|---|---|
| A | Gentaget søgning | 1 | Bestået |
| B | Tomt søgeresultat | 1 | Bestået |
| C | Udløb af cache | 2 | Bestået |
| D | Fem ugyldige cacheværdier | 5 | Bestået |
| Samlet | 11 søgninger | 9 | Bestået |

MongoDB-kald fra den almindelige søgning i Program.cs
indgår ikke i ovenstående testresultater.

### Analyse af søgetider

| Test | Cache miss | Cache hit |
|---|---|---|
| A – Gentaget søgning | 2 ms | 6 ms |
| B – Tomt søgeresultat | 2 ms | 4 ms |
| C – Udløb af cache | 2 ms og 2 ms | Ikke relevant |
| D – Ugyldige cacheværdier | 2-6 ms | Ikke relevant |

Test A og B viser, at Redis i disse målinger har en
længere søgetid end MongoDB.

Testmiljøet indeholder dog et meget lille datasæt,
og den almindelige søgning i Program.cs udføres
inden integrationstestene.

MongoDB kan derfor allerede være opvarmet, når
integrationstestene udføres.

Tidsmålingerne er enkeltstående målinger og kan ikke
anvendes til at konkludere, hvilken database der
generelt er hurtigst.

Den primære gevinst i disse tests er reduktionen
af antallet af MongoDB-kald ved gentagne søgninger.

Tidsmålingerne omfatter CachedJourneySearch.Fetch(),
men ikke testens klargøring, oprydning, ventetid på
udløb eller efterfølgende validering af cacheværdier.

---

### Oprydning efter test

Alle testmetoder sletter deres anvendte cache key
gennem en finally-blok.

Dette sikrer, at testene ved normal afslutning eller
håndterbare exceptions ikke efterlader cachede værdier,
som kan påvirke efterfølgende tests.

Kun de specifikke cache keys, som anvendes af testene,
slettes. Øvrige værdier i Redis påvirkes ikke.

Kontrollér, at alle testkald i Program.cs er udkommenteret:

```csharp
// CacheKeyTests.Run();
// await CachedJourneySearchTests.Run(cache);
// await CachedJourneySearchTests.TestRepeatSearch(cache);
// await CachedJourneySearchTests.TestEmptyResult(cache);
// await CachedJourneySearchTests.TestExpiredResult(cache);
```

Applikationen kan nu igen anvendes til almindelige
rejsesøgninger med caching.

### Konklusion

Alle fire krævede testscenarier er gennemført og bestået.

Testene verificerer, at:

- Gentagne søgninger kan returneres fra Redis.
- Identiske søgeresultater returneres fra MongoDB og Redis.
- Tomme søgeresultater caches korrekt.
- Udløbne cachede værdier medfører et nyt MongoDB-kald.
- Nye søgeresultater gemmes med en ny TTL.
- Ugyldige cachede værdier identificeres.
- Ugyldige cachede værdier erstattes med gyldige resultater.

Automatiseringen gør testene reproducerbare og reducerer
behovet for manuel indsættelse, sletning og ændring af
cachede værdier gennem Redis CLI.

## Opgave 5 – Cache invalidation

### Formål

Formålet med opgaven er at undersøge, hvordan ændringer
i MongoDB kan medføre forældede søgeresultater i Redis,
og hvordan cache invalidation kan anvendes til at fjerne
disse resultater.

Opgaven demonstrerer desuden, at cache invalidation ikke
nødvendigvis garanterer konsistens mellem MongoDB og Redis.

### Implementering

Der er oprettet en ny klasse:

- MongoJourneyUpdate.cs

Derudover er CachedJourneySearchTests.cs blevet udvidet
med følgende testmetode:

- TestCacheInvalidation()

MongoJourneyUpdate indeholder metoden CancelTrip(),
som annullerer alle forekomster af et angivet trip ID
i MongoDB-collectionen journey_search.

Opdateringen genbruger logikken fra lecture 5, opgave 4,
hvor updateMany, $set og arrayFilters blev anvendt
til at opdatere duplikerede afgange.

Opdateringen er denne gang implementeret i C#,
så den kan anvendes direkte i integrationstesten.

Den eksisterende MongoJourneySearch og Cache-Aside-
implementering er ikke ændret.

### Anvendt cache key

Testen anvender morgensøgningen mellem 06:00 og 07:00 UTC.

```text
search:LAB06:v2:CPH:STOP-NORREPORT:STOP-AIRPORT:2026-10-02T06%3A00%3A00.0000000Z:2026-10-02T07%3A00%3A00.0000000Z
```

| Parameter | Værdi |
|---|---|
| CityId | CPH |
| FromStopId | STOP-NORREPORT |
| ToStopId | STOP-AIRPORT |
| Dato | 2026-10-02 |
| Start | 06:00 UTC |
| End | 07:00 UTC |
| Trip ID | LAB05-T-OK |
| Midlertidig TTL | 300 sekunder |
| Normal TTL | 20 sekunder |

Den midlertidige TTL på fem minutter anvendes udelukkende
i testmetoden:

```csharp
var cachedSearch = new CachedJourneySearch(
    source, cache, TimeSpan.FromMinutes(5));
```

Dette sikrer, at det cachede resultat ikke forventes
at udløbe under testens gennemførelse.

---

### Forberedelse af testmiljø

Alle terminalkommandoer udføres fra lecture-6-mappen.

Start Docker-containerne:

```powershell
docker compose up -d
```

Kontrollér, at containerne kører:

```powershell
docker compose ps
```

Nulstil MongoDB-testdata:

```powershell
docker compose exec -T mongo mongosh --quiet --file /scripts/lecture05/reset.js
```

Nulstillingen sikrer, at LAB05-T-OK har sin oprindelige
status, Scheduled, inden testen udføres.

Den specifikke cache key slettes automatisk i testmetoden
inden første testsøgning.

### Aktivering af testen

Aktivér TestCacheInvalidation() nederst i Program.cs,
og udkommentér de øvrige testkald:

```csharp
// CacheKeyTests.Run();
// await CachedJourneySearchTests.Run(cache);
// await CachedJourneySearchTests.TestRepeatSearch(cache);
// await CachedJourneySearchTests.TestEmptyResult(cache);
// await CachedJourneySearchTests.TestExpiredResult(cache);

await CachedJourneySearchTests.TestCacheInvalidation(cache);
```

Kør applikationen:

```powershell
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
```

Den almindelige rejsesøgning i Program.cs udføres inden
integrationstesten, men indgår ikke i testresultaterne.

---

### Testforløb

#### 1. Cache morgensøgningen

Testmetoden sletter morgensøgningens cache key
og udfører derefter søgningen.

Da nøglen ikke eksisterer i Redis, opstår et cache miss.

Applikationen henter LAB05-T-OK fra MongoDB og gemmer
resultatet i Redis med en TTL på fem minutter.

Faktisk terminaloutput:

```text
Søgning før annullering:
miss
Cache key: search:LAB06:v2:CPH:STOP-NORREPORT:STOP-AIRPORT:2026-10-02T06%3A00%3A00.0000000Z:2026-10-02T07%3A00%3A00.0000000Z
Data source: MongoDB
Trip IDs: [LAB05-T-OK]
MongoDB calls: 1
Elapsed time: 2 ms
Passed: True
```

#### 2. Annullér afgangen i MongoDB

Alle forekomster af LAB05-T-OK annulleres gennem
MongoJourneyUpdate.CancelTrip().

```csharp
var updateResult = await updater.CancelTrip("LAB05-T-OK");
```

Metoden anvender UpdateManyAsync() til at finde alle
relevante testdokumenter og ændre status til Cancelled.

ArrayFilters sikrer, at kun de relevante afgange
i dokumenternes departures-arrays opdateres.

Faktisk terminaloutput:

```text
Annullering af LAB05-T-OK:
Matched: 2
Modified: 2
Passed: True
```

Resultatet viser, at begge dokumenter, som indeholder
LAB05-T-OK i journey_search, er blevet opdateret.

Redis-værdien ændres ikke som følge af opdateringen.

#### 3. Udfør en søgning uden cache

Søgningen udføres direkte mod MongoDB:

```csharp
var uncachedResult = await source.Fetch(request);
```

Dette omgår Cache-Aside-implementeringen og Redis.

Da LAB05-T-OK nu har status Cancelled, matcher afgangen
ikke længere søgningens krav om status Scheduled.

Faktisk terminaloutput:

```text
Søgning uden cache:
Data source: MongoDB
Trip IDs: []
Passed: True
```

MongoDB returnerer det korrekte, opdaterede søgeresultat.

#### 4. Udfør en cachet søgning før invalidation

Den samme søgning udføres gennem Cache-Aside-
implementeringen.

```csharp
var staleResult = await ExecuteSearch(
    cachedSearch, source, request);
```

Da cache key fortsat eksisterer i Redis, opstår et cache hit.

Faktisk terminaloutput:

```text
Cachet søgning før invalidation:
hit
Cache key: search:LAB06:v2:CPH:STOP-NORREPORT:STOP-AIRPORT:2026-10-02T06%3A00%3A00.0000000Z:2026-10-02T07%3A00%3A00.0000000Z
Data source: Redis
Trip IDs: [LAB05-T-OK]
MongoDB calls: 0
Elapsed time: 6 ms
Passed: True
```

Redis returnerer fortsat LAB05-T-OK, selvom afgangen
er blevet annulleret i MongoDB.

Dette kaldes stale data, da det cachede resultat ikke
længere afspejler den aktuelle tilstand i datakilden.

#### 5. Invalidér det cachede resultat

Den specifikke cache key slettes fra Redis:

```csharp
var deleted = await cache.KeyDeleteAsync(key);
```

Faktisk terminaloutput:

```text
Cache invalidation:
Cache key deleted: True
```

Cache invalidation er processen, hvor en cachet værdi
fjernes, fordi den ikke længere bør anvendes.

Kun den specifikke cache key slettes.

#### 6. Udfør en cachet søgning efter invalidation

Den samme søgning udføres igen gennem Cache-Aside-
implementeringen.

Da cache key er blevet slettet, opstår et cache miss.

Applikationen henter derfor det opdaterede søgeresultat
fra MongoDB og gemmer den tomme liste i Redis.

Faktisk terminaloutput:

```text
Cachet søgning efter invalidation:
miss
Cache key: search:LAB06:v2:CPH:STOP-NORREPORT:STOP-AIRPORT:2026-10-02T06%3A00%3A00.0000000Z:2026-10-02T07%3A00%3A00.0000000Z
Data source: MongoDB
Trip IDs: []
MongoDB calls: 1
Elapsed time: 1 ms
Passed: True
```

Faktisk afsluttende terminaloutput:

```text
Cache invalidation bestået: True
```

---

### Samlede testresultater

Alle søgninger anvender de samme søgeparametre.

| Søgning | Cache-status | Datakilde | Trip IDs | MongoDB-kald | Søgetid |
|---|---|---|---|---|---|
| Før annullering | miss | MongoDB | LAB05-T-OK | 1 | 2 ms |
| Uden cache efter annullering | Ikke relevant | MongoDB | [] | 1 | Ikke målt |
| Før invalidation | hit | Redis | LAB05-T-OK | 0 | 6 ms |
| Efter invalidation | miss | MongoDB | [] | 1 | 1 ms |

| Kontrol | Resultat |
|---|---|
| Matchede MongoDB-dokumenter | 2 |
| Opdaterede MongoDB-dokumenter | 2 |
| Samlede MongoDB-søgekald | 3 |
| Forældet resultat returneret fra Redis | Ja |
| Cache key slettet | True |
| Korrekt resultat efter invalidation | True |
| Samlet testresultat | Bestået |

MongoDB-opdateringen og den almindelige søgning
i Program.cs indgår ikke i antallet af MongoDB-søgekald.

Testresultaterne stemmer overens med opgavebeskrivelsens
forventede resultater.

---

### Teoretiske spørgsmål

#### Hvad så passageren før og efter sletning af cache key?

Før sletning af cache key så passageren fortsat
LAB05-T-OK som en tilgængelig afgang, selvom den
var blevet annulleret i MongoDB.

Dette skyldes, at Redis fortsat indeholdt det
oprindelige søgeresultat.

Efter sletning af cache key opstod et cache miss,
hvilket medførte, at applikationen hentede de
opdaterede oplysninger fra MongoDB.

Passageren fik derfor et tomt søgeresultat,
da den annullerede afgang ikke længere matchede
søgningen.

#### Hvad ville der ske, hvis MongoDB endnu ikke havde modtaget annulleringen?

Hvis MongoDB endnu ikke havde modtaget annulleringen,
ville sletning af cache key ikke løse problemet.

Applikationen ville hente et søgeresultat fra MongoDB,
hvor LAB05-T-OK fortsat havde status Scheduled.

Det forældede resultat ville derefter blive gemt
i Redis igen med en ny TTL.

Selvom MongoDB efterfølgende modtog annulleringen,
ville Redis fortsat kunne returnere det forældede
resultat, indtil nøglen udløb eller blev invalideret igen.

Cache invalidation kan derfor ikke garantere korrekte
data, hvis den underliggende datakilde ikke er opdateret.

#### Hvorfor kan en igangværende søgning gemme et gammelt resultat efter invalidation?

Dette kan skyldes en race condition mellem en
igangværende søgning og en samtidig opdatering
af datakilden.

Følgende scenarie kan opstå:

1. Søgning A foretager et opslag i Redis.
2. Der opstår et cache miss.
3. Søgning A henter LAB05-T-OK fra MongoDB.
4. Annullering B ændrer afgangens status til Cancelled.
5. Annullering B sletter den relevante cache key.
6. Søgning A fortsætter sin behandling.
7. Søgning A gemmer det tidligere hentede resultat i Redis.
8. Efterfølgende søgninger kan igen returnere den
   annullerede afgang.

Problemet opstår, fordi læsningen fra MongoDB og
skrivningen til Redis ikke udføres som én atomisk
operation.

I den eksisterende Cache-Aside-implementering kan
problemet opstå mellem følgende operationer:

```csharp
journeys = await source.Fetch(request);
```

```csharp
await cache.StringSetAsync(key, json, expiry);
```

Hvis MongoDB opdateres, og cache key invalideres
mellem disse operationer, kan den igangværende
søgning stadig gemme sit gamle resultat i Redis.

At Redis udfører de enkelte kommandoer atomisk
forhindrer ikke denne race condition, da problemet
opstår mellem flere separate operationer på tværs
af MongoDB og Redis.

Race condition er forklaret teoretisk, men der
er ikke implementeret en løsning, da dette ikke
er et krav i opgaven.

---

### Oprydning efter test

Testmetoden sletter automatisk den anvendte cache key
gennem en finally-blok:

```csharp
finally
{
    await cache.KeyDeleteAsync(key);
}
```

Dette fjerner det tomme søgeresultat, som blev gemt
efter annulleringen.

MongoDB-testdata skal derefter nulstilles manuelt:

```powershell
docker compose exec -T mongo mongosh --quiet --file /scripts/lecture05/reset.js
```

Udkommentér testkaldet i Program.cs:

```csharp
// await CachedJourneySearchTests.TestCacheInvalidation(cache);
```

Kontrollér, at den normale TTL fortsat er 20 sekunder:

```csharp
var cachedSearch = new CachedJourneySearch(
    source, cache, TimeSpan.FromSeconds(20));
```

Da den midlertidige TTL på fem minutter kun anvendes
i testmetoden, er det ikke nødvendigt at ændre den
normale Cache-Aside-implementering.

Kør eventuelt den almindelige søgning igen:

```powershell
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
```

Efter nulstilling forventes LAB05-T-OK igen at blive
returneret fra MongoDB.

Hvis der ikke arbejdes videre med lecture 6, kan
containerne stoppes med:

```powershell
docker compose stop
```

### Konklusion

Testen demonstrerer, at Redis kan returnere forældede
søgeresultater, selvom MongoDB indeholder opdaterede data.

Cache invalidation kan anvendes til at fjerne forældede
resultater, så efterfølgende søgninger henter de
opdaterede oplysninger fra MongoDB.

Cache invalidation garanterer dog ikke fuldstændig
konsistens, hvis datakilden endnu ikke er opdateret,
eller hvis samtidige søgninger genindsætter gamle
resultater efter invalidation.

Alle praktiske testscenarier er gennemført og bestået.

## Opgave 6 – Stop Redis

### Formål

Formålet med opgaven er at undersøge applikationens
fejltolerance, når Redis og MongoDB bliver utilgængelige.

Applikationen skal kunne fortsætte med at levere
søgeresultater fra MongoDB, hvis Redis er utilgængelig.

Hvis både Redis og MongoDB er utilgængelige, skal
applikationen rapportere en synlig søgefejl frem for
at returnere et misvisende tomt søgeresultat.

### Implementering

Der er ikke foretaget ændringer i C#-implementeringen,
da den nødvendige fejlhåndtering allerede blev
implementeret i opgave 3.

Hvis Redis ikke er tilgængelig, håndteres fejlen
gennem en try-catch-blok:

```csharp
try
{
    cached = await cache.StringGetAsync(key);
}
catch (RedisException)
{
    Console.WriteLine("cache unavailable");
}
```

Applikationen fortsætter derefter med at hente
søgeresultatet fra MongoDB.

Hvis MongoDB også er utilgængelig, håndteres fejlen
gennem følgende kode:

```csharp
try
{
    journeys = await source.Fetch(request);
}
catch (Exception ex) when (
    ex is MongoException or TimeoutException)
{
    throw new InvalidOperationException("search error", ex);
}
```

Fejlen håndteres efterfølgende i Program.cs,
hvor fejlbeskeden udskrives i terminalen.

---

### Forberedelse af testmiljø

Alle terminalkommandoer udføres fra lecture-6-mappen.

Start containerne:

```powershell
docker compose up -d
```

Kontrollér containerne:

```powershell
docker compose ps
```

Alle testkald nederst i Program.cs skal være
udkommenteret:

```csharp
// CacheKeyTests.Run();
// await CachedJourneySearchTests.Run(cache);
// await CachedJourneySearchTests.TestRepeatSearch(cache);
// await CachedJourneySearchTests.TestEmptyResult(cache);
// await CachedJourneySearchTests.TestExpiredResult(cache);
// await CachedJourneySearchTests.TestCacheInvalidation(cache);
```

Den normale TTL på 20 sekunder anvendes:

```csharp
var cachedSearch = new CachedJourneySearch(
    source, cache, TimeSpan.FromSeconds(20));
```

MongoDB-testdata skal være nulstillet efter opgave 5.

Hvis dette ikke allerede er gjort, køres:

```powershell
docker compose exec -T mongo mongosh --quiet --file /scripts/lecture05/reset.js
```

---

### Test A – Redis er utilgængelig

#### Stop Redis

```powershell
docker compose stop redis
```

Kontrollér containerne:

```powershell
docker compose ps -a
```

Observeret tilstand:

| Service | Status |
|---|---|
| PostgreSQL | Running |
| MongoDB | Running |
| Redis | Exited |

#### Udfør søgningen

```powershell
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
```

Faktisk terminaloutput:

```text
cache unavailable
miss
cache write failed
[{"cityId":"CPH","routeId":"LINE-M2","fromStopId":"STOP-NORREPORT","toStopId":"STOP-AIRPORT","tripId":"LAB05-T-OK","departureUtc":"2026-10-02T06:20:00+00:00","arrivalUtc":"2026-10-02T06:40:00+00:00","availableSeats":10,"price":36.00,"currency":"DKK"}]
MongoDB calls: 1
Elapsed time: 11006 ms
```

#### Resultat

Applikationen registrerer, at Redis er utilgængelig,
og fortsætter med at hente søgeresultatet fra MongoDB.

Efter MongoDB-søgningen forsøger applikationen at
gemme resultatet i Redis, hvilket også fejler.

Skrivefejlen håndteres dog uden at forhindre
returneringen af søgeresultatet.

| Kontrol | Resultat |
|---|---|
| Cache-læsefejl håndteret | Ja |
| Cache-skrivefejl håndteret | Ja |
| Datakilde | MongoDB |
| Returneret trip ID | LAB05-T-OK |
| MongoDB-kald | 1 |
| Søgetid | 11006 ms |
| Testresultat | Bestået |

Dette er et eksempel på graceful degradation,
hvor applikationen fortsat leverer sin primære
funktionalitet, selvom en sekundær komponent
er utilgængelig.

---

### Test B – Redis og MongoDB er utilgængelige

#### Stop MongoDB

Redis forbliver stoppet efter Test A.

```powershell
docker compose stop mongo
```

Kontrollér containerne:

```powershell
docker compose ps -a
```

Observeret tilstand:

| Service | Status |
|---|---|
| PostgreSQL | Running |
| MongoDB | Exited |
| Redis | Exited |

#### Udfør søgningen

```powershell
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
```

Faktisk terminaloutput:

```text
cache unavailable
miss
search error
MongoDB calls: 1
Elapsed time: 7044 ms
```

#### Resultat

Applikationen registrerer først, at Redis er
utilgængelig, og forsøger derefter at hente
søgeresultatet fra MongoDB.

Da MongoDB også er utilgængelig, rapporteres
en synlig søgefejl.

Der returneres ikke et tomt søgeresultat.

| Kontrol | Resultat |
|---|---|
| Cache-læsefejl håndteret | Ja |
| MongoDB-fejl håndteret | Ja |
| Fejlbesked | search error |
| Forsøg på MongoDB-søgning | 1 |
| Søgetid | 7044 ms |
| Testresultat | Bestået |

Det er vigtigt at skelne mellem et tomt søgeresultat
og en fejlet søgning.

Et tomt søgeresultat betyder, at søgningen er
gennemført, men ingen afgange matcher søgekriterierne.

En fejlet søgning betyder derimod, at applikationen
ikke kan afgøre, om der findes matchende afgange.

Hvis applikationen returnerede en tom liste ved
databasefejl, kunne passageren fejlagtigt tro,
at der ikke findes nogen afgange.

---

### Gendannelse af services

Start MongoDB og Redis igen:

```powershell
docker compose start mongo redis
```

Kontrollér containerne:

```powershell
docker compose ps
```

Vent om nødvendigt, indtil MongoDB er klar.

Kontrollér Redis-forbindelsen:

```powershell
docker compose exec -T redis redis-cli PING
```

Faktisk terminaloutput:

```text
PONG
```

#### Verificering af normal funktionalitet

Udfør søgningen igen:

```powershell
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
```

Faktisk terminaloutput:

```text
miss
[{"cityId":"CPH","routeId":"LINE-M2","fromStopId":"STOP-NORREPORT","toStopId":"STOP-AIRPORT","tripId":"LAB05-T-OK","departureUtc":"2026-10-02T06:20:00+00:00","arrivalUtc":"2026-10-02T06:40:00+00:00","availableSeats":10,"price":36.00,"currency":"DKK"}]
MongoDB calls: 1
Elapsed time: 57 ms
```

Dette viser, at applikationen igen kan hente
søgeresultater fra MongoDB.

Søgningen gentages for at verificere, at Redis
også fungerer korrekt.

Ved den anden søgning opstod endnu et cache miss:

```text
miss
[{"cityId":"CPH","routeId":"LINE-M2","fromStopId":"STOP-NORREPORT","toStopId":"STOP-AIRPORT","tripId":"LAB05-T-OK","departureUtc":"2026-10-02T06:20:00+00:00","arrivalUtc":"2026-10-02T06:40:00+00:00","availableSeats":10,"price":36.00,"currency":"DKK"}]
MongoDB calls: 1
Elapsed time: 53 ms
```

Dette skyldes sandsynligvis, at den cachede værdi
var udløbet inden den næste søgning.

Ved den tredje søgning opstod et cache hit:

```text
hit
[{"cityId":"CPH","routeId":"LINE-M2","fromStopId":"STOP-NORREPORT","toStopId":"STOP-AIRPORT","tripId":"LAB05-T-OK","departureUtc":"2026-10-02T06:20:00+00:00","arrivalUtc":"2026-10-02T06:40:00+00:00","availableSeats":10,"price":36.00,"currency":"DKK"}]
MongoDB calls: 0
Elapsed time: 29 ms
```

Dette bekræfter, at både læsning og skrivning
til Redis fungerer igen.

---

### Samlede testresultater

| Test | Redis | MongoDB | Resultat | MongoDB-kald | Søgetid |
|---|---|---|---|---|---|
| Test A | Stoppet | Aktiv | LAB05-T-OK | 1 | 11006 ms |
| Test B | Stoppet | Stoppet | search error | 1 | 7044 ms |
| Gendannelse 1 | Aktiv | Aktiv | LAB05-T-OK (miss) | 1 | 57 ms |
| Gendannelse 2 | Aktiv | Aktiv | LAB05-T-OK (miss) | 1 | 53 ms |
| Gendannelse 3 | Aktiv | Aktiv | LAB05-T-OK (hit) | 0 | 29 ms |

Alle krævede testscenarier er gennemført og bestået.

### Observationer

Applikationen fungerer korrekt, når Redis er
utilgængelig, men svartiden stiger betydeligt.

Test A havde en søgetid på 11006 ms, mens en
normal søgning efter gendannelse tog 57 ms.

Test B havde en kortere søgetid end Test A,
selvom både Redis og MongoDB var utilgængelige.

En sandsynlig forklaring er, at applikationen
ikke forsøger at skrive til Redis, når MongoDB-
søgningen fejler.

Dermed undgås ventetiden fra endnu en Redis-operation.

Den præcise årsag til ventetiden er dog ikke
undersøgt gennem separate tidsmålinger.

Søgetiderne er enkeltstående målinger og kan
derfor ikke betragtes som en egentlig
performancebenchmark.

Tidsmålingen inkluderer ikke den indledende
oprettelse af Redis-forbindelsen i Program.cs.

### Konklusion

Applikationen kan håndtere nedbrud i Redis
uden at miste sin primære søgefunktionalitet.

Hvis både Redis og MongoDB er utilgængelige,
rapporteres en synlig fejl frem for et
misvisende tomt søgeresultat.

Efter genstart af begge services fungerer
Cache-Aside-implementeringen igen uden
ændringer eller genkonfiguration.

Fejltolerancen fungerer dermed som forventet,
men svartiden under nedbrud udgør et potentielt
område for fremtidig optimering.

## Opgave 7 – Send several searches at once

### Formål

Formålet med opgaven er at undersøge, hvordan
Cache-Aside-implementeringen håndterer flere samtidige
forespørgsler efter det samme søgeresultat.

Der undersøges, hvor mange MongoDB-kald der udføres,
når flere forespørgsler samtidigt oplever et cache miss,
og hvor mange kald der udføres, når resultatet
allerede findes i Redis.

Derudover implementeres den valgfrie del af opgaven,
hvor duplikerede MongoDB-kald forsøges forhindret.

---

### Implementering af samtidige søgninger

Der er oprettet en automatiseret integrationstest
i CachedJourneySearchTests.cs:

TestConcurrentSearches()

Testen anvender en fælles instans af MongoJourneySearch
og CachedJourneySearch til alle samtidige forespørgsler.

Inden testen påbegyndes, slettes den specifikke
cache key for morgensøgningen.

Der anvendes følgende cache key:

```text
search:LAB06:v2:CPH:STOP-NORREPORT:STOP-AIRPORT:2026-10-02T06%3A00%3A00.0000000Z:2026-10-02T07%3A00%3A00.0000000Z
```

### Kunstig forsinkelse

Den eksisterende DelayMilliseconds-property i
MongoJourneySearch.cs anvendes til at tilføje en
kunstig forsinkelse på 200 millisekunder.

```csharp
var source = new MongoJourneySearch
{
    DelayMilliseconds = 200
};
```

Forsinkelsen øger sandsynligheden for, at alle
forespørgsler når at undersøge Redis, inden den
første forespørgsel har gemt sit resultat.

Forsinkelsen gælder kun den MongoJourneySearch-instans,
som anvendes i testen.

### Samtidige forespørgsler

Der anvendes Task.WhenAll til at udføre ti
asynkrone søgninger samtidigt:

```csharp
var firstResults = await Task.WhenAll(
    Enumerable.Range(0, 10)
        .Select(_ => cachedSearch.Fetch(request)));
```

Task.WhenAll afventer, at alle søgeoperationer
er gennemført.

Der udføres to batches med ti forespørgsler i hver.

Første batch udføres med en tom cache.

Anden batch udføres umiddelbart efter første batch,
inden den cachede værdis TTL på 20 sekunder udløber.

### Optælling af MongoDB-kald

MongoJourneySearch anvender:

```csharp
Interlocked.Increment(ref calls);
```

Dette sikrer, at tælleren opdateres atomisk,
selvom flere samtidige forespørgsler forsøger
at ændre værdien.

Antallet af MongoDB-kald i anden batch beregnes
som differencen mellem tællerens værdi før
og efter batchen.

```csharp
var secondCalls = source.Calls - callsBefore;
```

Der anvendes Stopwatch til at måle den samlede
søgetid for hver batch.

---

### Første test – Uden beskyttelse mod cache stampede

Den oprindelige Cache-Aside-implementering blev
først testet uden koordinering af samtidige
forespørgsler.

Faktiske testresultater:

| Måling | Første batch | Anden batch |
|---|---|---|
| Forespørgsler | 10 | 10 |
| Cache misses | 10 | 0 |
| Cache hits | 0 | 10 |
| MongoDB-kald | 10 | 0 |
| Søgetid | 223 ms | 6 ms |
| Testresultat | Bestået | Bestået |

Alle ti forespørgsler i første batch hentede
det samme søgeresultat fra MongoDB.

I anden batch blev alle søgeresultater hentet
fra Redis uden yderligere MongoDB-kald.

---

### Forklaring af cache stampede

Cache stampede opstår, når flere samtidige
forespørgsler oplever et cache miss og derfor
forsøger at hente de samme data fra den
underliggende database.

I vores implementering kan følgende ske:

1. Forespørgsel A undersøger Redis og får et cache miss.
2. Forespørgsel B undersøger Redis og får et cache miss.
3. Begge forespørgsler fortsætter til MongoDB.
4. Begge forespørgsler henter det samme søgeresultat.
5. Begge forespørgsler gemmer resultatet i Redis.

Da ingen af forespørgslerne koordinerer deres arbejde,
kan alle ti forespørgsler nå at registrere et cache miss,
inden den første forespørgsel har udfyldt cachen.

Selvom Redis-operationerne hver især udføres atomisk,
er den samlede proces med at læse fra Redis,
hente fra MongoDB og skrive til Redis ikke atomisk.

Dette medfører unødvendige MongoDB-kald og kan
skabe betydelig belastning på databasen ved mange
samtidige forespørgsler.

Problemet kan både opstå ved en tom cache og
når en eksisterende cachet værdi udløber.

---

### Valgfri opgave – Forebyggelse af cache stampede

For at reducere antallet af duplikerede MongoDB-kald
er der implementeret en lokal låsemekanisme i
CachedJourneySearch.cs.

Løsningen anvender ConcurrentDictionary og
SemaphoreSlim til at koordinere samtidige
forespørgsler efter den samme cache key.

```csharp
private readonly bool preventStampede;

private readonly ConcurrentDictionary<string, SemaphoreSlim>
    locks = new();
```

ConcurrentDictionary anvendes til at opbevare
en separat lås for hver cache key.

Dette betyder, at søgninger efter forskellige
rejser ikke behøver at vente på den samme lås.

SemaphoreSlim oprettes med en initialCount
og maxCount på 1.

```csharp
new SemaphoreSlim(1, 1)
```

Dermed kan kun én forespørgsel ad gangen få
adgang til det beskyttede kodeområde for
den pågældende cache key.

### Refaktorering af CachedJourneySearch

Den eksisterende Fetch-metode er opdelt i
tre metoder med separate ansvarsområder.

| Metode | Ansvar |
|---|---|
| Fetch() | Koordinering af søgning og låsemekanisme |
| ReadCache() | Læsning og validering af cachede værdier |
| FetchAndCache() | Hentning fra MongoDB og skrivning til Redis |

Den eksisterende validering, TTL og fejlhåndtering
er bevaret.

Cache-læsningen anvender nu !cached.IsNull frem
for cached.HasValue, så en eksisterende tom
Redis-streng også behandles som ugyldig JSON.

### Konfigurerbar låsemekanisme

Constructoren i CachedJourneySearch er udvidet
med en valgfri parameter:

```csharp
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
```

Parameteren gør det muligt at teste løsningen
både med og uden beskyttelse mod cache stampede.

### Implementering af låsemekanismen

Ved et cache miss hentes eller oprettes en
SemaphoreSlim for den specifikke cache key:

```csharp
var semaphore = locks.GetOrAdd(
    key, _ => new SemaphoreSlim(1, 1));
```

Forespørgslen afventer derefter adgang til låsen:

```csharp
await semaphore.WaitAsync();
```

Når forespørgslen har fået adgang, undersøges
Redis igen, inden MongoDB kontaktes.

```csharp
try
{
    cachedResult = await ReadCache(key);

    if (cachedResult != null)
        return cachedResult;

    return await FetchAndCache(request, key);
}
finally
{
    semaphore.Release();
}
```

Finally-blokken sikrer, at låsen frigives,
selvom der opstår en exception under søgningen.

### Double-checked caching

Redis undersøges både før og efter, at
forespørgslen har fået adgang til låsen.

Dette er nødvendigt, fordi en anden forespørgsel
kan have udfyldt cachen, mens den aktuelle
forespørgsel ventede på låsen.

Forløbet kan eksempelvis være:

1. Forespørgsel A oplever et cache miss.
2. Forespørgsel B oplever et cache miss.
3. Forespørgsel A får adgang til låsen.
4. Forespørgsel B afventer adgang til låsen.
5. Forespørgsel A undersøger Redis igen.
6. Forespørgsel A henter resultatet fra MongoDB.
7. Forespørgsel A gemmer resultatet i Redis.
8. Forespørgsel A frigiver låsen.
9. Forespørgsel B får adgang til låsen.
10. Forespørgsel B undersøger Redis igen.
11. Forespørgsel B får et cache hit.
12. Forespørgsel B frigiver låsen og returnerer resultatet.

Dermed behøver kun én forespørgsel at hente
resultatet fra MongoDB.

Uden det ekstra cache-opslag ville alle
forespørgsler fortsat kontakte MongoDB,
men de ville gøre det sekventielt.

---

### Regressionstest

Efter refaktoreringen blev den oprindelige
funktionalitet testet igen uden låsemekanismen.

| Måling | Før refaktorering | Efter refaktorering |
|---|---|---|
| MongoDB-kald, første batch | 10 | 10 |
| MongoDB-kald, anden batch | 0 | 0 |
| Søgetid, første batch | 223 ms | 236 ms |
| Søgetid, anden batch | 6 ms | 13 ms |
| Testresultat | Bestået | Bestået |

Regressionstesten viser, at den observerede
adfærd ved samtidige søgninger er bevaret,
når låsemekanismen er deaktiveret.

---

### Forberedelse af testmiljø

Alle terminalkommandoer udføres fra lecture-6-mappen.

Start containerne:

```powershell
docker compose up -d
```

Kontrollér containerne:

```powershell
docker compose ps
```

Kontrollér Redis:

```powershell
docker compose exec -T redis redis-cli PING
```

Forventet resultat:

```text
PONG
```

MongoDB skal indeholde de oprindelige testdata.

Hvis testdata tidligere er blevet ændret, køres:

```powershell
docker compose exec -T mongo mongosh --quiet --file /scripts/lecture05/reset.js
```

### Aktivering af integrationstest

Alle tidligere testkald i Program.cs
skal være udkommenteret.

Følgende to testkald aktiveres:

```csharp
await CachedJourneySearchTests.TestConcurrentSearches(
    cache, preventStampede: false);

await CachedJourneySearchTests.TestConcurrentSearches(
    cache, preventStampede: true);
```

Testmetoden sletter selv den relevante cache key
inden hvert testscenarie.

Udfør begge tests:

```powershell
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
```

---

### Testresultater – Uden låsemekanisme

Faktisk terminaloutput:

```text
Test - Concurrent searches
Stampede prevention: False
Cache key: search:LAB06:v2:CPH:STOP-NORREPORT:STOP-AIRPORT:2026-10-02T06%3A00%3A00.0000000Z:2026-10-02T07%3A00%3A00.0000000Z

Første batch:
miss
miss
miss
miss
miss
miss
miss
miss
miss
miss
Requests: 10
MongoDB calls: 10
Elapsed time: 234 ms
Passed: True

Anden batch:
hit
hit
hit
hit
hit
hit
hit
hit
hit
hit
Requests: 10
MongoDB calls: 0
Elapsed time: 6 ms
Passed: True

Samlede MongoDB-kald: 10
Concurrent searches bestået: True
```

Alle ti forespørgsler i første batch oplevede
et cache miss og kontaktede MongoDB.

Alle ti forespørgsler i anden batch fik
derimod et cache hit.

---

### Testresultater – Med låsemekanisme

Faktisk terminaloutput:

```text
Test - Concurrent searches
Stampede prevention: True
Cache key: search:LAB06:v2:CPH:STOP-NORREPORT:STOP-AIRPORT:2026-10-02T06%3A00%3A00.0000000Z:2026-10-02T07%3A00%3A00.0000000Z

Første batch:
miss
hit
hit
hit
hit
hit
hit
hit
hit
hit
Requests: 10
MongoDB calls: 1
Elapsed time: 211 ms
Passed: True

Anden batch:
hit
hit
hit
hit
hit
hit
hit
hit
hit
hit
Requests: 10
MongoDB calls: 0
Elapsed time: 1 ms
Passed: True

Samlede MongoDB-kald: 1
Concurrent searches bestået: True
```

Kun én forespørgsel i første batch hentede
søgeresultatet fra MongoDB.

De resterende ni forespørgsler hentede
resultatet fra Redis.

Bemærk, at miss-loggen registreres i FetchAndCache().
Den angiver derfor, at en forespørgsel fortsætter
til MongoDB, og ikke nødvendigvis alle indledende
cache misses.

I anden batch blev alle søgeresultater hentet
fra Redis uden yderligere MongoDB-kald.

---

### Sammenligning af testresultater

| Måling | Uden låsemekanisme | Med låsemekanisme |
|---|---|---|
| Forespørgsler, første batch | 10 | 10 |
| MongoDB-kald, første batch | 10 | 1 |
| Søgetid, første batch | 234 ms | 211 ms |
| Forespørgsler, anden batch | 10 | 10 |
| MongoDB-kald, anden batch | 0 | 0 |
| Søgetid, anden batch | 6 ms | 1 ms |
| Samlede MongoDB-kald | 10 | 1 |
| Testresultat | Bestået | Bestået |

Antallet af MongoDB-kald er reduceret med:

(10 - 1) / 10 * 100 = 90 %

Søgetiden for første batch er reduceret med:

(234 - 211) / 234 * 100 = ca. 9,8 %

Den primære forbedring er reduktionen af
databasebelastningen frem for søgetiden.

De oprindelige MongoDB-kald blev udført samtidigt,
og den kunstige forsinkelse på 200 ms anvendes
fortsat i begge testscenarier.

Målingerne er enkeltstående testresultater
og kan ikke betragtes som en egentlig
performancebenchmark.

---

### Begrænsninger ved implementeringen

Låsemekanismen er lokal og deles kun mellem
forespørgsler, som anvender den samme instans
af CachedJourneySearch.

Hvis applikationen skaleres horisontalt til flere
instanser, vil hver instans have sine egne låse.

En distribueret låsemekanisme eller anden
koordineringsmekanisme kan derfor være nødvendig
for at forhindre cache stampede på tværs af
applikationsinstanser.

ConcurrentDictionary vokser desuden med antallet
af unikke cache keys, da låsene ikke automatisk
fjernes.

Dette er acceptabelt i det afgrænsede testmiljø,
men kan medføre et stigende hukommelsesforbrug
i en produktionsapplikation.

Hvis Redis er utilgængelig, kan ventende
forespørgsler fortsat ende med at kontakte
MongoDB sekventielt, da det andet cache-opslag
ikke kan hente et gyldigt resultat.

Låsemekanismen løser heller ikke automatisk
problemet med cache invalidation og samtidige
databaseopdateringer fra opgave 5.

Disse scenarier er ikke testet med den nye
låsemekanisme.

---

### Oprydning

Den kunstige forsinkelse fjernes automatisk
efter hver test.

Testens cache key slettes ligeledes automatisk.

```csharp
finally
{
    source.DelayMilliseconds = 0;
    await cache.KeyDeleteAsync(key);
}
```

Efter gennemførelse af testen udkommenteres
begge testkald i Program.cs:

```csharp
// await CachedJourneySearchTests.TestConcurrentSearches(
//     cache, preventStampede: false);

// await CachedJourneySearchTests.TestConcurrentSearches(
//     cache, preventStampede: true);
```

Den normale TTL på 20 sekunder er bevaret.

MongoDB-testdata er ikke ændret under testen,
og der er derfor ikke behov for at nulstille
MongoDB efter opgaven.

### Konklusion

Testen demonstrerer, at en almindelig
Cache-Aside-implementering kan medføre
duplikerede databasekald ved samtidige
forespørgsler efter de samme data.

Ved at anvende en lås pr. cache key og et
ekstra cache-opslag efter opnåelse af låsen
kan disse duplikerede MongoDB-kald reduceres.

Den implementerede løsning reducerede antallet
af MongoDB-kald fra 10 til 1, svarende til
en reduktion på 90 %.

Alle forespørgsler returnerede fortsat
det forventede søgeresultat.

Både den obligatoriske og den valgfrie
del af opgaven er gennemført og bestået.

## Opgave 8 – Try a seat counter

### Formål

Formålet med opgaven er at undersøge, hvordan Redis
kan anvendes til at opbevare og opdatere antallet
af ledige sæder på en afgang.

Der undersøges desuden, hvordan Lua-scripts kan
anvendes til at udføre flere Redis-operationer
atomisk og dermed forhindre race conditions.

Opgaven anvender udelukkende Redis til
opbevaring og opdatering af sædetællerne.

PostgreSQL og MongoDB ændres ikke af testene.

---

### Implementering

Følgende filer er oprettet:

- database/redis/lecture06/decrement_if_positive.lua
- database/redis/lecture06/CacheLab/SeatCounterTests.cs

CacheLab.csproj er desuden udvidet, så Lua-scriptet
automatisk kopieres til applikationens outputmappe.

```xml
<ItemGroup>
    <None Include="../decrement_if_positive.lua"
          Link="decrement_if_positive.lua"
          CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

Dette gør det muligt at indlæse Lua-scriptet fra
C# uden at duplikere scriptets kode eller anvende
en hardcodet absolut filsti.

Alle praktiske testscenarier er implementeret som
automatiserede integrationstests i C#.

---

### Separate sædetællere

Der anvendes to Redis-nøgler:

| Redis key | Ledige sæder | TTL |
|---|---|---|
| availability:LAB06:TRIP-ONE | 0 | 60 sekunder |
| availability:LAB06:TRIP-TWO | 10 | 60 sekunder |

Begge afgange kan tilhøre den samme rute og dato,
men have forskellige antal ledige sæder.

Derfor er det nødvendigt at kunne identificere
den enkelte afgang i Redis-nøglen.

Hvis nøglen udelukkende indeholdt route ID og dato,
ville begge afgange anvende den samme nøgle.

Den ene sædetæller ville dermed overskrive
den anden.

Ved at anvende et unikt trip ID kan hver afgang
have sin egen sædetæller.

### Forskellen mellem nul og en manglende værdi

En gemt værdi på 0 betyder, at der er registreret
nul ledige sæder på afgangen.

En manglende Redis-nøgle betyder derimod, at
antallet af ledige sæder er ukendt.

Nøglen kan eksempelvis være udløbet eller
blevet slettet.

| Redis-værdi | Betydning |
|---|---|
| 10 | Ti registrerede ledige sæder |
| 0 | Ingen registrerede ledige sæder |
| nil | Antallet af ledige sæder er ukendt |

En manglende værdi må derfor ikke automatisk
fortolkes som nul.

I C# anvendes RedisValue.IsNull til at skelne
mellem en manglende værdi og en eksisterende værdi.

```csharp
!first.IsNull && (int)first == 0
```

Denne betingelse sikrer, at værdien eksisterer
og samtidig er lig med nul.

---

### Lua-script

Følgende script er implementeret i
decrement_if_positive.lua:

```lua
-- Henter den aktuelle sædetæller fra Redis.
-- KEYS[1] er den første nøgle, der sendes som argument til scriptet.
local value = redis.call('GET', KEYS[1])

-- Kontrollerer, om nøglen eksisterer.
-- Hvis nøglen mangler, er antallet af ledige sæder ukendt.
if not value then
    return {err = 'availability unknown'}
end

-- Konverterer værdien fra Redis til et tal.
local current = tonumber(value)

-- Validerer, at værdien er et gyldigt antal ledige sæder.
-- not current: Værdien kunne ikke konverteres til et tal.
-- current < 0: Antallet af ledige sæder må ikke være negativt.
-- current % 1 ~= 0: Værdien skal være et heltal.
if not current or current < 0 or current % 1 ~= 0 then
    return {err = 'invalid availability'}
end

-- Hvis der ikke er flere ledige sæder, returneres -1.
-- Den gemte værdi i Redis forbliver uændret.
if current == 0 then
    return -1
end

-- Reducerer antallet af ledige sæder med 1.
-- Returnerer det nye antal ledige sæder.
-- Nøglens eksisterende TTL bevares.
return redis.call('DECR', KEYS[1])
```

Scriptet er baseret på opgavebeskrivelsen.
Der er udelukkende tilføjet danske kommentarer
og ændret formatering.

### Scriptets forventede returværdier

| Gemt værdi før kald | Returværdi | Gemt værdi efter kald |
|---|---|---|
| 10 | 9 | 9 |
| 1 | 0 | 0 |
| 0 | -1 | 0 |
| -5 | invalid availability | -5 |
| 2.5 | invalid availability | 2.5 |
| hello | invalid availability | hello |
| Manglende nøgle | availability unknown | Manglende nøgle |

Returværdien -1 anvendes til at indikere,
at der ikke er flere ledige sæder.

Værdien -1 gemmes ikke i Redis.

---

### Atomicitet og race conditions

GET og DECR er hver især atomiske Redis-operationer.

Hvis de udføres som separate kommandoer,
er kombinationen dog ikke atomisk.

Hvis der kun er ét ledigt sæde, kan følgende
situation opstå uden Lua-scriptet:

| Trin | Forespørgsel A | Forespørgsel B | Redis-værdi |
|---|---|---|---|
| 1 | GET returnerer 1 | | 1 |
| 2 | | GET returnerer 1 | 1 |
| 3 | DECR returnerer 0 | | 0 |
| 4 | | DECR returnerer -1 | -1 |

Begge forespørgsler har registreret,
at der var et ledigt sæde.

Begge forespørgsler reducerer derfor tælleren,
selvom der kun var ét sæde tilgængeligt.

Dette er en race condition.

Ved anvendelse af Lua-scriptet udføres kontrollen
og nedskrivningen atomisk.

Andre klienters Redis-kommandoer kan ikke ændre
værdien mellem scriptets GET og DECR.

Forløbet bliver derfor:

| Trin | Forespørgsel A | Forespørgsel B | Redis-værdi |
|---|---|---|---|
| 1 | Script læser 1 | Afventer | 1 |
| 2 | Script reducerer til 0 | Afventer | 0 |
| 3 | Script returnerer 0 | | 0 |
| 4 | | Script læser 0 | 0 |
| 5 | | Script returnerer -1 | 0 |

Dermed kan sædetælleren ikke reduceres til
en negativ værdi gennem disse scriptkald.

---

### Udførelse af Lua-script fra C#

Lua-scriptet indlæses fra applikationens outputmappe:

```csharp
var scriptPath = Path.Combine(
    AppContext.BaseDirectory,
    "decrement_if_positive.lua");

var script = await File.ReadAllTextAsync(scriptPath);
```

Scriptet udføres derefter gennem StackExchange.Redis:

```csharp
var result = await cache.ScriptEvaluateAsync(
    script, new RedisKey[] { TripOne });
```

RedisKey-arrayet indeholder de nøgler, som
sendes til Lua-scriptet.

Den første nøgle kan tilgås gennem KEYS[1].

Når Lua-scriptet returnerer en Redis-fejl,
kaster StackExchange.Redis en RedisServerException.

Denne exception anvendes i testen til at
verificere fejlbeskeden availability unknown.

---

### Forberedelse af testmiljø

Alle terminalkommandoer udføres fra lecture-6-mappen.

Start containerne:

```powershell
docker compose up -d
```

Kontrollér containerne:

```powershell
docker compose ps
```

Kontrollér Redis:

```powershell
docker compose exec -T redis redis-cli PING
```

Forventet resultat:

```text
PONG
```

Kontrollér eventuelt, at Lua-scriptet er
tilgængeligt i Redis-containeren:

```powershell
docker compose exec -T redis ls /scripts/lecture06
```

Filen decrement_if_positive.lua skal fremgå.

De automatiserede C#-tests indlæser dog scriptet
fra applikationens outputmappe og ikke direkte
fra Redis-containerens filsystem.

### Aktivering af tests

Alle tidligere testkald i Program.cs udkommenteres.

Følgende tre testkald aktiveres:

```csharp
await SeatCounterTests.TestSeatCounters(cache);
await SeatCounterTests.TestDecrement(cache);
await SeatCounterTests.TestConcurrentDecrement(cache);
```

Testene udføres med:

```powershell
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
```

Den almindelige morgensøgning udføres fortsat
inden integrationstestene.

Dens resultat indgår ikke i testresultaterne
for sædetællerne.

---

### Test A – Separate sædetællere

Testmetode:

TestSeatCounters()

Testen opretter to separate Redis-nøgler med
værdierne 0 og 10.

Begge værdier læses og valideres.

Derefter slettes sædetælleren for TRIP-TWO,
og begge værdier læses igen.

Bekræftet terminalresultat:

```text
Test - Seat counters
TRIP-ONE: 0
TRIP-TWO: 10
Passed: True

TRIP-TWO deleted: True
TRIP-ONE: 0
TRIP-TWO missing: True
Passed: True

Seat counters bestået: True
```

| Kontrol | Forventet | Resultat |
|---|---|---|
| TRIP-ONE | 0 | 0 |
| TRIP-TWO | 10 | 10 |
| Sletning af TRIP-TWO | True | True |
| TRIP-ONE efter sletning | 0 | 0 |
| TRIP-TWO efter sletning | Manglende | Manglende |
| Samlet test | True | True |

Testen demonstrerer, at afgange kan have
separate sædetællere, og at nul kan adskilles
fra en manglende værdi.

---

### Test B – Atomisk nedskrivning

Testmetode:

TestDecrement()

Testen opretter en sædetæller med ét ledigt sæde.

Lua-scriptet udføres to gange, hvorefter
den gemte værdi kontrolleres.

Nøglen slettes derefter, og scriptet udføres igen.

Faktisk terminaloutput:

```text
Test - Decrement if positive
First result: 0
Passed: True
Second result: -1
Passed: True
Stored value: 0
Passed: True
Error: availability unknown
Passed: True

Decrement if positive bestået: True
```

| Kontrol | Forventet | Faktisk |
|---|---|---|
| Første scriptkald | 0 | 0 |
| Andet scriptkald | -1 | -1 |
| Gemt sædetæller | 0 | 0 |
| Manglende nøgle | availability unknown | availability unknown |
| Samlet test | True | True |

Testen kontrollerer desuden, at Lua-scriptet
ikke genopretter den slettede nøgle.

---

### Test C – Samtidige nedskrivninger

Testmetode:

TestConcurrentDecrement()

Som supplement til opgavebeskrivelsen er der
implementeret en samtidighedstest.

Testen opretter en sædetæller med ét ledigt sæde.

Derefter udføres ti samtidige forsøg på
at reducere sædetælleren.

```csharp
var results = await Task.WhenAll(
    Enumerable.Range(0, 10)
        .Select(_ => cache.ScriptEvaluateAsync(
            script, new RedisKey[] { TripOne })));
```

Antallet af succesfulde og afviste nedskrivninger
beregnes ved hjælp af Count():

```csharp
var successful = results.Count(
    result => (long)result == 0);

var rejected = results.Count(
    result => (long)result == -1);
```

Bekræftet terminalresultat:

```text
Test - Concurrent decrement
Requests: 10
Successful: 1
Rejected: 9
Stored value: 0

Concurrent decrement bestået: True
```

| Kontrol | Forventet | Resultat |
|---|---|---|
| Forespørgsler | 10 | 10 |
| Succesfulde nedskrivninger | 1 | 1 |
| Afviste nedskrivninger | 9 | 9 |
| Endelig sædetæller | 0 | 0 |
| Samlet test | True | True |

Testen demonstrerer, at kun én af de ti
forespørgsler kan reducere sædetælleren,
når der kun er ét ledigt sæde.

De resterende ni forespørgsler afvises,
uden at sædetælleren bliver negativ.

---

### Redis-tæller kontra billetkøb

Lua-scriptet reserverer ikke et sæde i PostgreSQL,
opretter ikke en billet og gennemfører ikke
en betaling.

Scriptet ændrer udelukkende en værdi i Redis.

Et faktisk billetkøb kræver blandt andet:

- Kontrol af den faktiske sædekapacitet.
- Reservation af et sæde i PostgreSQL.
- Oprettelse af en billet.
- Gennemførelse og registrering af betaling.
- Håndtering af fejl under købsprocessen.

Selvom Lua-scriptet udføres atomisk i Redis,
betyder dette ikke, at hele billetkøbet
udføres atomisk.

Hvis Redis-tælleren reduceres, men betalingen
efterfølgende fejler, kan Redis angive,
at der er færre ledige sæder, selvom der
ikke er gennemført et billetkøb.

Systemet skal derfor kunne håndtere fejlede
reservationer og korrigere sædetælleren,
hvis det er nødvendigt.

PostgreSQL-transaktioner kan anvendes til at
sikre atomicitet mellem relaterede operationer
inden for PostgreSQL.

En PostgreSQL-transaktion kan dog ikke
automatisk rulle operationer i Redis eller
eksterne betalingssystemer tilbage.

Der kræves derfor yderligere koordinering
for at sikre konsistens på tværs af systemerne.

Redis-tælleren kan anvendes som en hurtig
tilgængelighedskontrol, men den bør ikke
alene betragtes som dokumentation for
et gennemført billetkøb.

---

### Begrænsninger

Testene anvender udelukkende Redis til
opbevaring og opdatering af sædetællerne.

Der er ikke implementeret integration mellem
sædetællerne og PostgreSQL, MongoDB eller
et betalingssystem.

Scriptets håndtering af negative værdier,
decimaltal og tekst er gennemgået teoretisk,
men disse værdier er ikke testet praktisk.

Lua-scriptet er bevaret fra opgavebeskrivelsen.
Det er ikke udvidet til at håndtere alle
mulige numeriske formater eller værdier
uden for Redis' heltalsinterval.

Samtidighedstesten er tilføjet som supplement
til opgavebeskrivelsen.

Testene anvender én Redis-instans og undersøger
ikke distribuerede fejlscenarier.

Redis er i dette testmiljø konfigureret uden
persistens. Sædetællerne har desuden en TTL
på 60 sekunder.

De kan derfor ikke anvendes som permanent
dokumentation for reservationer.

---

### Oprydning

Alle tre integrationstests anvender finally-blokke
til automatisk at slette deres testnøgler.

Følgende nøgler fjernes:

- availability:LAB06:TRIP-ONE
- availability:LAB06:TRIP-TWO

Efter gennemførelse af testene udkommenteres
testkaldene i Program.cs:

```csharp
// await SeatCounterTests.TestSeatCounters(cache);
// await SeatCounterTests.TestDecrement(cache);
// await SeatCounterTests.TestConcurrentDecrement(cache);
```

PostgreSQL og MongoDB er ikke ændret af testene,
og der er derfor ikke behov for at nulstille
deres testdata.

Den eksisterende Cache-Aside-implementering
er ikke ændret i denne opgave.

### Konklusion

Opgaven demonstrerer, hvordan Redis kan anvendes
til at opbevare separate sædetællere for
forskellige afgange.

Der er demonstreret en væsentlig forskel
mellem en gemt værdi på nul og en manglende
Redis-nøgle.

Ved hjælp af et Lua-script udføres validering
og nedskrivning af sædetælleren atomisk.

Samtidighedstesten demonstrerer, at kun én
af ti samtidige forespørgsler kan reducere
tælleren, når der kun er ét ledigt sæde.

En atomisk Redis-operation er dog ikke
det samme som et gennemført billetkøb.

Alle tre integrationstests er gennemført
og bestået.

## Opgave 9 – Decide what belongs in Redis

### Formål

Formålet med opgaven er at vurdere, hvilke data der
egner sig til caching i Redis, samt hvilke TTL-værdier
der er passende for de forskellige datatyper.

Derudover undersøges det, hvordan cacheværdier bør
opdateres og invalideres, og hvilken database der
skal anvendes som fallback ved et cache miss.

---

### Implementering

Følgende fil er oprettet:

- database/redis/lecture06/CacheLab/RedisDataTests.cs

Klassen indeholder to automatiserede integrationstests:

- TestRouteInformation()
- TestStopInformation()

Begge tests demonstrerer lagring, læsning og sletning
af information i Redis.

Der er ikke implementeret egentlige cachefunktioner
til rute- og stoppestedsinformation, da dette ikke
er et krav i opgavebeskrivelsen.

Testene anvender eksempeldata frem for data hentet
fra PostgreSQL.

---

### Forberedelse af testmiljø

Alle terminalkommandoer udføres fra lecture-6-mappen.

Start containerne:

```powershell
docker compose up -d
```

Kontrollér containerne:

```powershell
docker compose ps
```

Kontrollér Redis-forbindelsen:

```powershell
docker compose exec -T redis redis-cli PING
```

Forventet resultat:

```text
PONG
```

### Aktivering af tests

Alle tidligere testkald i Program.cs udkommenteres.

Følgende testkald aktiveres:

```csharp
// Opgave 9 - Tester lagring, læsning og sletning af ruteinformation i Redis.
await RedisDataTests.TestRouteInformation(cache);

// Opgave 9 - Tester lagring, læsning og sletning af stoppestedsinformation i Redis.
await RedisDataTests.TestStopInformation(cache);
```

Testene udføres med:

```powershell
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
```

Den almindelige journey search udføres som
udgangspunkt inden integrationstestene.

Denne søgning kan midlertidigt udkommenteres,
hvis der udelukkende ønskes output fra testene.

Initialiseringen af Redis-forbindelsen og cache
skal dog bevares.

---

### Test A – Ruteinformation

Testmetode:

TestRouteInformation()

Følgende Redis-nøgle anvendes:

```text
route:LAB06:LINE-M2
```

Følgende JSON-værdi gemmes:

```json
{
    "routeId": "LINE-M2",
    "cityId": "CPH",
    "name": "Metro M2"
}
```

Værdien gemmes med en TTL på 24 timer.

Testen udfører følgende operationer:

1. Gemmer ruteinformationen.
2. Henter ruteinformationen.
3. Kontrollerer, at den hentede værdi er korrekt.
4. Sletter Redis-nøglen.
5. Kontrollerer, at nøglen ikke længere eksisterer.

Faktisk terminaloutput:

```text
Test - Route information
Stored: True
Retrieved: {
    "routeId": "LINE-M2",
    "cityId": "CPH",
    "name": "Metro M2"
}
Read passed: True
Deleted: True
Key missing: True

Route information bestået: True
```

| Kontrol | Forventet | Faktisk |
|---|---|---|
| Lagring | True | True |
| Læsning og validering | True | True |
| Sletning | True | True |
| Nøgle eksisterer ikke | True | True |
| Samlet test | True | True |

---

### Test B – Stoppestedsinformation

Testmetode:

TestStopInformation()

Følgende Redis-nøgle anvendes:

```text
stop:LAB06:STOP-NORREPORT
```

Følgende JSON-værdi gemmes:

```json
{
    "stopId": "STOP-NORREPORT",
    "cityId": "CPH",
    "name": "Nørreport"
}
```

Værdien gemmes med en TTL på 24 timer.

Testen udfører de samme operationer som testen
af ruteinformation.

Faktisk terminaloutput:

```text
Test - Stop information
Stored: True
Retrieved: {
    "stopId": "STOP-NORREPORT",
    "cityId": "CPH",
    "name": "Nørreport"
}
Read passed: True
Deleted: True
Key missing: True

Stop information bestået: True
```

| Kontrol | Forventet | Faktisk |
|---|---|---|
| Lagring | True | True |
| Læsning og validering | True | True |
| Sletning | True | True |
| Nøgle eksisterer ikke | True | True |
| Samlet test | True | True |

---

### Sammenhæng mellem C# og Redis

Testene anvender StackExchange.Redis til at udføre
de tilsvarende Redis-kommandoer.

| C#-funktion | Redis-kommando |
|---|---|
| StringSetAsync() | SET |
| StringGetAsync() | GET |
| KeyDeleteAsync() | DEL |
| KeyExistsAsync() | EXISTS |

Der er derfor ikke behov for manuelt at udføre
Redis-kommandoerne i terminalen.

---

### Vurdering af foreslåede TTL-værdier

| Datatype | Foreslået TTL | Valgt TTL | Accepteret |
|---|---|---|---|
| Search results | 30 minutter | 2 minutter | Nej |
| Route/day seat counts | 8 timer | 30 sekunder pr. afgang | Nej |
| Route information | 24 timer | 24 timer | Ja |
| Stop information | 24 timer | 24 timer | Ja |

TTL-værdierne vælges ud fra, hvor ofte data ændres,
og hvilke konsekvenser forældede data kan have.

#### Search results

En TTL på 30 minutter vurderes at være for lang,
da søgeresultater kan indeholde information om
afgange, billetpriser og ledige sæder.

Disse oplysninger kan ændres hyppigt.

Der vælges derfor en TTL på 2 minutter som et
udgangspunkt for en produktionsløsning.

#### Trip availability

Antallet af ledige sæder kan ændres, hver gang
en billet reserveres, købes eller annulleres.

En TTL på 8 timer vurderes derfor at være for lang,
hvis værdien ikke løbende opdateres eller invalideres.

Der vælges i stedet en TTL på 30 sekunder.

Sædetælleren identificeres desuden ud fra trip ID
frem for udelukkende route ID og dato.

Dette skyldes, at flere afgange på samme rute
og dato kan have forskellige antal ledige sæder.

Dette blev demonstreret i opgave 8.

#### Route information

Ruteinformation ændres relativt sjældent.

En TTL på 24 timer vurderes derfor at være passende,
forudsat at cacheværdien invalideres ved ændringer
i kildedatabasen.

#### Stop information

Stoppestedsinformation, såsom navn, ID og geografisk
placering, ændres ligeledes relativt sjældent.

En TTL på 24 timer vurderes derfor at være passende,
kombineret med invalidering ved ændringer.

---

### Nøgler, værdier og kildedatabaser

| Datatype | Eksempel på Redis-nøgle | Eksempel på værdi | Kildedatabase | Valgt TTL |
|---|---|---|---|---|
| Search results | search:LAB06:v2:CPH:STOP-NORREPORT:STOP-AIRPORT:2026-10-02T06%3A00%3A00.0000000Z:2026-10-02T07%3A00%3A00.0000000Z | JSON med schemaVersion, cachedAtUtc og items | MongoDB | 2 minutter |
| Trip availability | availability:LAB06:LAB05-T-OK | 10 | PostgreSQL | 30 sekunder |
| Route information | route:LAB06:LINE-M2 | {"routeId":"LINE-M2","cityId":"CPH","name":"Metro M2"} | PostgreSQL | 24 timer |
| Stop information | stop:LAB06:STOP-NORREPORT | {"stopId":"STOP-NORREPORT","cityId":"CPH","name":"Nørreport"} | PostgreSQL | 24 timer |

MongoDB anvendes som den direkte kilde til
journey search.

PostgreSQL anvendes som den autoritative kilde
til sædekapacitet, reservationer, ruter og
stoppesteder i den foreslåede løsning.

Redis anvendes som et midlertidigt lag til
hurtig adgang til data.

### Eksempel på et gemt søgeresultat

```json
{
    "schemaVersion": 2,
    "cachedAtUtc": "2026-10-02T05:30:00Z",
    "items": [
        {
            "cityId": "CPH",
            "routeId": "LINE-M2",
            "fromStopId": "STOP-NORREPORT",
            "toStopId": "STOP-AIRPORT",
            "tripId": "LAB05-T-OK",
            "departureUtc": "2026-10-02T06:20:00Z",
            "arrivalUtc": "2026-10-02T06:40:00Z",
            "availableSeats": 10,
            "price": 36.00,
            "currency": "DKK"
        }
    ]
}
```

Ovenstående er et illustrativt eksempel på
den JSON-struktur, der blev implementeret
i opgave 3.

---

### Opdatering, invalidering og fallback

| Datatype | Ansvarlig for opdatering | Hvornår invalideres værdien? | Fallback |
|---|---|---|---|
| Search results | Journey Search gemmer søgeresultater ved cache miss | Ved ændringer i relevante afgange, priser eller ledige sæder | MongoDB |
| Trip availability | Reservations- eller billetservice | Ved reservationer, annulleringer og kapacitetsændringer, hvis værdien ikke opdateres direkte | PostgreSQL |
| Route information | Service med ansvar for ruteadministration | Når en rute ændres eller slettes | PostgreSQL |
| Stop information | Service med ansvar for stoppestedsadministration | Når et stoppested ændres eller slettes | PostgreSQL |

Den komponent, der ændrer informationen i
kildedatabasen, bør også initiere opdatering
eller invalidering af de berørte cacheværdier.

Ved anvendelse af Cache-Aside Pattern kan
følgende fremgangsmåde anvendes:

1. Data opdateres i kildedatabasen.
2. Ændringen gennemføres i kildedatabasen.
3. Den relevante cacheværdi slettes fra Redis.
4. Den næste læsning medfører et cache miss.
5. Den aktuelle værdi hentes fra kildedatabasen.
6. Den aktuelle værdi gemmes i Redis.

Hvis Redis ikke indeholder en brugbar værdi,
skal informationen hentes fra den relevante
kildedatabase.

En cacheværdi kan være ubrugelig, hvis den:

- Ikke eksisterer.
- Er udløbet.
- Indeholder ugyldige data.
- Anvender en forkert schema version.

Ved invalidering af søgeresultater skal der
tages højde for, at den samme afgang kan
indgå i flere forskellige cacheværdier.

Det kan derfor være nødvendigt at invalidere
flere søgenøgler ved ændring af én afgang.

Der kan desuden opstå race conditions mellem
læsning fra kildedatabasen og invalidering,
som demonstreret teoretisk i opgave 5.

---

### Journey search uden for laboratoriemiljøet

I laboratoriemiljøet anvendes en TTL på 20 sekunder
til journey search.

I en produktionsløsning ville jeg som udgangspunkt
afprøve en TTL på 2 minutter.

Dette giver mulighed for at genbruge søgeresultater
i længere tid og dermed reducere belastningen
på MongoDB.

Samtidig begrænses cacheværdiens levetid
sammenlignet med den foreslåede TTL på 30 minutter.

Valget er et kompromis mellem:

- Aktualitet af søgeresultater.
- Antal databasekald.
- Cache hit rate.
- Responstid.
- Belastning af kildedatabasen.

Den optimale TTL bør fastlægges gennem målinger
af blandt andet cache hit rate, databasebelastning
og hyppigheden af ændringer i data.

---

### Forældede søgeresultater

En kort TTL garanterer ikke, at søgeresultaterne
altid er aktuelle.

Følgende ændringer kan gøre et søgeresultat
forældet, inden cacheværdien udløber:

- En afgang aflyses.
- En afgang forsinkes.
- En ny afgang tilføjes.
- Billetprisen ændres.
- Antallet af ledige sæder ændres.
- Rute- eller stoppestedsinformation ændres.

Eksempel:

| Tidspunkt | Hændelse |
|---|---|
| 12:00:00 | Søgeresultat med 10 ledige sæder gemmes i Redis. |
| 12:00:15 | En passager køber en billet. |
| 12:00:30 | En anden passager modtager det gemte søgeresultat med 10 ledige sæder. |
| 12:02:00 | Cacheværdien udløber. |

Hvis cachen ikke invalideres, kan Redis returnere
10 ledige sæder, selvom der reelt kun er 9.

MongoDB kan desuden selv indeholde forældede data,
hvis ændringer fra PostgreSQL endnu ikke er
blevet synkroniseret.

TTL begrænser cacheværdiens levetid, men
garanterer ikke dataenes aktualitet.

Derfor bør TTL kombineres med invalidering
ved ændringer.

Den faktiske sædekapacitet skal altid kontrolleres
i den autoritative database ved reservation
af et sæde.

---

### Genbrug af cache mellem passagerer

Will two passengers searching a minute apart
share a cache entry? Why?

Det afhænger af deres søgeparametre og af,
om cacheværdien stadig eksisterer og er gyldig.

Vores implementering af CacheKey.Build()
anvender følgende søgeparametre:

- City ID.
- From stop ID.
- To stop ID.
- Starttidspunkt i UTC.
- Sluttidspunkt i UTC.

Passagerens identitet indgår ikke i cache-nøglen.

#### Scenarie A – Identiske søgeparametre

Med den foreslåede TTL på 2 minutter kan
to passagerer genbruge samme cacheværdi,
hvis de anvender identiske søgeparametre.

| Tidspunkt | Hændelse | Resultat |
|---|---|---|
| 12:00 | Passager A søger | Cache miss og lagring i Redis |
| 12:01 | Passager B foretager samme søgning | Cache hit |
| 12:02 | Cacheværdien udløber | Nøglen fjernes |

Passager B kan genbruge søgeresultatet,
forudsat at cacheværdien ikke er blevet
invalideret eller på anden måde fjernet.

TTL fornyes ikke ved læsning.

#### Scenarie B – Forskellige søgeparametre

Hvis passagererne søger efter afgange inden
for den næste time, kan søgeintervallerne
være forskellige.

| Søgeparameter | Passager A | Passager B |
|---|---|---|
| City ID | CPH | CPH |
| From stop | STOP-NORREPORT | STOP-NORREPORT |
| To stop | STOP-AIRPORT | STOP-AIRPORT |
| Start | 12:00 | 12:01 |
| End | 13:00 | 13:01 |

Da start- og sluttidspunkt indgår i cache-nøglen,
genererer de to søgninger forskellige nøgler.

Passagererne genbruger derfor ikke den samme
cacheværdi, selvom søgeintervallerne overlapper.

#### Scenarie C – Laboratoriemiljøet

I den eksisterende implementering anvendes
fortsat en TTL på 20 sekunder.

En cacheværdi oprettet af passager A vil derfor
være udløbet, når passager B søger ét minut senere,
medmindre værdien er blevet gemt igen i mellemtiden.

| Miljø | TTL | Identiske søgeparametre | Genbrug af A's oprindelige cacheværdi efter 1 minut |
|---|---|---|---|
| Laboratorium | 20 sekunder | Ja | Nej |
| Produktion | 2 minutter | Ja | Muligt |
| Produktion | 2 minutter | Nej | Nej |

---

### Begrænsninger

De valgte TTL-værdier er teoretiske designvalg
og er ikke fastlagt gennem belastningstests.

Testene af rute- og stoppestedsinformation
anvender eksempeldata og foretager ikke
databaseopslag i PostgreSQL.

Testene verificerer lagring, læsning og sletning,
men verificerer ikke selve udløbet efter 24 timer.

Der er ikke implementeret automatisk invalidering
af rute- eller stoppestedsinformation.

Ansvarsfordelingen mellem services beskriver
en foreslået produktionsløsning og ikke nye
implementerede services.

Den eksisterende Cache-Aside-implementering
er ikke ændret.

Journey search anvender derfor fortsat
en TTL på 20 sekunder i laboratoriemiljøet.

---

### Oprydning

Begge integrationstests anvender finally-blokke
til automatisk at fjerne deres testnøgler.

Følgende Redis-nøgler slettes:

- route:LAB06:LINE-M2
- stop:LAB06:STOP-NORREPORT

Efter gennemførelse af testene udkommenteres
testkaldene i Program.cs:

```csharp
// await RedisDataTests.TestRouteInformation(cache);
// await RedisDataTests.TestStopInformation(cache);
```

Der er ikke foretaget ændringer i PostgreSQL
eller MongoDB som en del af integrationstestene.

Det er derfor ikke nødvendigt at nulstille
testdata i disse databaser.

---

### Konklusion

Opgaven demonstrerer, at Redis kan anvendes
til caching af forskellige datatyper med
forskellige krav til aktualitet.

Dynamiske data såsom søgeresultater og ledige
sæder bør som udgangspunkt have kortere TTL
end relativt statiske data såsom rute- og
stoppestedsinformation.

TTL bør kombineres med invalidering ved ændringer
i kildedatabasen.

Redis bør ikke alene anvendes som autoritativ
kilde til billetreservationer og sædekapacitet.

Genbrug af søgeresultater mellem passagerer
afhænger både af cacheværdiens levetid og
af de anvendte søgeparametre.

Begge integrationstests er gennemført og bestået.