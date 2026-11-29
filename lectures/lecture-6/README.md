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
| `PING` | Forbindelse | Kontrollerer forbindelsen til Redis og returnerer PONG. |
| `SET` | Skrivning | Gemmer en værdi under en angivet nøgle. |
| `GET` | Læsning | Henter værdien for en angivet nøgle. Returnerer nil, hvis nøglen ikke eksisterer. |
| `EX` | Udløb | Argument til SET, der angiver nøglens levetid i sekunder. |
| `TTL` | Udløb | Returnerer nøglens resterende levetid i sekunder. |
| `DEL` | Sletning | Sletter en eller flere angivne nøgler. |
| `exit` | Kommandolinje | Afslutter Redis CLI. |

### TTL-returværdier

| Returværdi | Beskrivelse |
|---|---|
| `>= 0` | Nøglens resterende levetid i sekunder. |
| `-1` | Nøglen eksisterer uden udløbstid. |
| `-2` | Nøglen eksisterer ikke. |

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