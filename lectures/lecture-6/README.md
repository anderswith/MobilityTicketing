# MobilityTicketing – Lecture 6: Redis

## Fælles testmiljø

Kør kommandoerne fra `lectures/lecture-6`. PostgreSQL anvender ekstern port 5433, MongoDB 27018 og Redis 6379. MongoDB-forbindelsesstrengen er tilpasset; de interne containerporte er uændrede.

```powershell
docker compose up -d
docker compose ps
docker compose exec -T redis redis-cli PING
docker compose exec -T mongo mongosh --quiet --file /scripts/lecture05/reset.js
dotnet run --project database/redis/lecture06/CacheLab/CacheLab.csproj
```

`PING` skal returnere `PONG`. Nulstil MongoDB før og efter opgave 5 og efter behov ved øvrige søgetests. Åbn interaktiv Redis CLI med `docker compose exec redis redis-cli`; afslut med `exit`.

C#-filerne ligger i `database/redis/lecture06/CacheLab/`. Aktivér kun de relevante testkald nederst i `Program.cs`, kør ovenstående dotnet-kommando og udkommentér dem igen bagefter. Den almindelige søgeblok kan midlertidigt udkommenteres ved integrationstests; behold Redis-initialiseringen. Testene rydder deres egne nøgler op med `finally`. Undgå global sletning af Redis-data.

Fælles søgeparametre: CPH, STOP-NORREPORT → STOP-AIRPORT, 2026-10-02. Morgen: 06:00–07:00 UTC, forventet `LAB05-T-OK`. Aften: 18:00–19:00 UTC, forventet `[]`.

## Opgave 1 – Start Redis

### Formål
Verificere Redis, TTL og den eksisterende MongoDB-søgning.

### Implementering
Start services og nulstil MongoDB som beskrevet ovenfor. Kør følgende i Redis CLI:

```redis
SET stop:LAB06:STOP-NORREPORT "Norreport" EX 20
GET stop:LAB06:STOP-NORREPORT
TTL stop:LAB06:STOP-NORREPORT
```

Gentag GET og TTL efter mindst 20 sekunder. Kør derefter den oprindelige rejsesøgning uden caching.

### Testresultater
| Kontrol | Faktisk resultat |
|---|---|
| PING | PONG |
| GET før udløb | Norreport |
| TTL før udløb | Resterende levetid |
| GET / TTL efter udløb | nil / -2 |
| Søgning | Tidsinterval (UTC) | Resultat |
|---|---|---|
| MongoDB morgensøgning | LAB05-T-OK |

### Opgavebesvarelse
Redis fjerner udløbne nøgler automatisk. Den eksisterende søgning fungerer inden caching implementeres.

### Begrænsninger
Ingen caching af rejsesøgninger i dette trin.

## Opgave 2 – Choose a cache key

### Formål
Undgå cache key collisions mellem forskellige søgninger.

### Implementering
`CacheKey.cs`: `Build()` inkluderer alle fem søgeparametre og version v2. Tidspunkter normaliseres til UTC og formateres med round-trip-format; `Uri.EscapeDataString()` beskytter separatorerne. Tomme ID'er og ugyldige intervaller afvises.

Mangelfuld nøgle: `search:LAB06:CPH:STOP-NORREPORT:STOP-AIRPORT` (TTL 300 sekunder). Gem morgensøgningens JSON under nøglen, udfør aftensøgningen uden cache og læs den samme Redis-nøgle. Slet nøglen bagefter.

Komplet morgennøgle:
`search:LAB06:v2:CPH:STOP-NORREPORT:STOP-AIRPORT:2026-10-02T06%3A00%3A00.0000000Z:2026-10-02T07%3A00%3A00.0000000Z`

Aftennøglen anvender tilsvarende T18 og T19. Aktivér `CacheKeyTests.Run();`.

### Testresultater
| MongoDB morgensøgning | 06:00-07:00 | LAB05-T-OK |
| MongoDB aftensøgning | 18:00-19:00 | [] |
| Redis GET | Ikke specificeret | LAB05-T-OK |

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

### Opgavebesvarelse
Den mangelfulde nøgle returnerer morgensøgningens resultat ved en aftensøgning, fordi tidsintervallet mangler. Den komplette nøgle adskiller søgningerne og bevarer identitet for samme UTC-tidspunkt.

### Begrænsninger
Nøglen anvender eksakte tidsintervaller; overlappende intervaller deler ikke automatisk cache.

## Opgave 3 – Caching af rejsesøgninger

### Formål
Implementere Cache-Aside med validering, TTL og fallback ved fejl.

### Implementering
`CachedSearchResult.cs`, `CachedJourneySearch.cs`, `CachedJourneySearchTests.cs`. Den eksisterende `MongoJourneySearch` genbruges. Validér request og byg nøgle før Redis-opslag; returnér gyldig cache ved hit, ellers hent MongoDB og gem resultat og TTL atomisk. TTL er konfigurerbar (20 sekunder) og fornyes ikke ved læsning.

Cacheformat: `{"schemaVersion":2,"cachedAtUtc":"2026-11-29T15:00:00Z","items":[]}` (illustrativt tidspunkt). Kontrollér JSON, version, gyldigt UTC-tidspunkt som ikke ligger i fremtiden, items-liste, obligatoriske journey-properties, ikke-tomme ID'er og valuta, ikke-negative priser/sæder samt gyldige afgangs- og ankomsttider. Tom liste er gyldig.

Genbrug én ConnectionMultiplexer; AbortOnConnectFail=false, ConnectTimeout=500 ms, AsyncTimeout=500 ms, ConnectRetry=1. MongoDB server selection timeout 2 sekunder, connect timeout 1 sekund.

### Testresultater
Med almindelig morgensøgning og øvrige tests deaktiveret: vent på udløb, kør, gentag inden 20 sekunder og kør igen efter udløb.

| Kørsel | Cache-status | MongoDB-kald | Status |
|---|---|---|---|
| Første kørsel | miss | 1 | Bestået |
| Anden kørsel | hit | 0 | Bestået |
| Tredje kørsel | miss | 1 | Bestået |

| Test | Cache-status | MongoDB-kald pr. test | Status |
|---|---|---|---|
| Ugyldig JSON | invalid, miss | 1 | Bestået |
| Forkert schema version | invalid, miss | 1 | Bestået |
| Manglende timestamp | invalid, miss | 1 | Bestået |
| Ugyldigt journey-objekt | invalid, miss | 1 | Bestået |

Aktivér `CachedJourneySearchTests.Run(cache)` for ugyldige værdier og `TestEmptyResult(cache)` for aftensøgning. Alle fire oprindelige invalid-tests bestod; tom liste gav miss/1 kald og hit/0 kald.

| Situation | Cache-status | MongoDB-kald | Søgetid |
|---|---|---|---|
| Aftensøgning | miss | 1 | 52 ms |
| Gentaget aftensøgning | hit | 0 | 24 ms |
| Morgensøgning | miss | 1 | 56 ms |
| Redis utilgængelig | miss | 1 | 11012 ms |
| Morgensøgning efter genstart af Redis | miss | 1 | 52 ms |
| MongoDB utilgængelig med gyldig cache | hit | 0 | 45 ms |
| MongoDB utilgængelig uden gyldig cache | miss | 1 | 2040 ms |

For tidsmålinger ændres request midlertidigt til aften og derefter tilbage til morgen. Stop Redis med `docker compose stop redis`, kør søgningen og start igen med `docker compose start redis`. Fyld morgencachen, stop MongoDB med `docker compose stop mongo`, søg inden TTL og igen efter udløb. Gendan med `docker compose start mongo`.

### Opgavebesvarelse
| Situation | Adfærd |
|---|---|
| Redis-læsning fejler | Udskriver cache unavailable og fortsætter til MongoDB. |
| Redis-skrivning fejler | Udskriver cache write failed og returnerer MongoDB-resultatet. |
| MongoDB fejler med gyldig cache | Returnerer det cachede resultat uden MongoDB-kald. |
| MongoDB fejler uden gyldig cache | Rapporterer search error. |

Ugyldige cacheværdier logger `invalid`, behandles som miss og erstattes ved vellykket MongoDB-søgning. Tomme resultater caches (negative caching). En søgefejl må ikke fremstå som en gyldig tom liste. Redis-nedbrud øger svartiden på grund af timeout/retry, men søgningen kan fortsætte via MongoDB.

### Begrænsninger
Tiderne er enkeltmålinger uden forbindelsesetablering og programopstart, ikke benchmarks. Logbeskeder verificeres visuelt. Timeout-indstillinger er ikke en garanti for samlet maksimal svartid.

## Opgave 4 – Test af cachede rejsesøgninger

### Formål
Automatisere gentagne søgninger, tomme resultater, udløb og ugyldige værdier.

### Implementering
`CachedJourneySearchTests.cs`: `ExecuteSearch()` registrerer nøgle, trip IDs, MongoDB-kald og tid. Aktivér nedenstående metoder (én ad gangen). Test C ændrer TTL til 1 sekund, kontrollerer udløb via KeyExistsAsync med polling og verificerer ny TTL. Test D indsætter ugyldig JSON og kontrollerer repareret cache.

### Testresultater
| Testmetode | Resultat | Cache-status | MongoDB-kald | Tid |
|---|---|---|---|---|
| TestRepeatSearch | LAB05-T-OK begge gange | miss → hit | 1 → 0 | 2 → 6 ms |
| TestEmptyResult | [] begge gange | miss → hit | 1 → 0 | 2 → 4 ms |
| TestExpiredResult | LAB05-T-OK begge gange | miss → miss | 1 → 1 | 2 → 2 ms |

Test C: TTL ændret og nøgle udløbet; ny TTL 19,998 sekunder. Alle tre tests bestået.

Test D (`Run(cache)`):

| Ugyldig værdi | Status | MongoDB-kald | Tid | Ny TTL | Repareret |
|---|---|---|---|---|---|
| Invalid JSON | invalid, miss | 1 | 6 ms | 19,993 s | Ja |
| Invalid schema version | invalid, miss | 1 | 3 ms | 19,998 s | Ja |
| Missing items | invalid, miss | 1 | 2 ms | 19,999 s | Ja |
| Missing timestamp | invalid, miss | 1 | 3 ms | 19,999 s | Ja |
| Invalid journey | invalid, miss | 1 | 2 ms | 19,999 s | Ja |

Alle fem returnerede LAB05-T-OK og bestod. Samlet 11 søgninger, 9 MongoDB-kald, alle tests bestået.

### Opgavebesvarelse
Cache hit reducerer databasekald, også for tomme resultater. Udløb og ugyldige værdier medfører ny MongoDB-søgning og frisk TTL.

### Begrænsninger
Datakilde udledes af antal kald i sekventielle tests; logs kontrolleres visuelt. Enkelte Redis-hits var langsommere end MongoDB-misses; målingerne er ikke benchmarks. Den almindelige søgning tælles ikke med.

## Opgave 5 – Cache invalidation

### Formål
Demonstrere forældet cache efter aflysning og effekten af invalidering.

### Implementering
`MongoJourneyUpdate.cs`: `CancelTrip()` anvender UpdateManyAsync, $set og array filters til at annullere alle kopier af LAB05-T-OK. Nulstil MongoDB, aktivér `CachedJourneySearchTests.TestCacheInvalidation(cache)` og kør. Testen bruger morgensøgningen med TTL 5 minutter, sletter nøglen før og efter og udfører forløbet i tabellen. Nulstil MongoDB igen bagefter.

### Testresultater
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

### Opgavebesvarelse
Før invalidering ser passageren stadig den aflyste afgang; efter sletning returneres en tom liste. Hvis MongoDB endnu ikke har modtaget annulleringen, kan en ny søgning stadig cache det gamle resultat.

Race condition: A får miss og læser gammel MongoDB-værdi; B annullerer og sletter cache; A skriver derefter sit gamle resultat tilbage. Individuelt atomiske Redis-kommandoer gør ikke hele forløbet på tværs af databaser atomisk.

### Begrænsninger
Direkte MongoDB-søgning efter annullering blev ikke tidsmålt. Opdateringskald og almindelig søgning indgår ikke i de tre søgekald. Quizspørgsmål 6 var ikke tilgængeligt; race condition er forklaret, ikke løst.

## Opgave 6 – Stop Redis

### Formål
Verificere fallback, synlig søgefejl og gendannelse.

### Implementering
Ingen ny kode. Aktivér almindelig morgensøgning, deaktivér testkald. Kør `docker compose stop redis`, kontrollér `docker compose ps -a` og kør søgningen. Stop derefter MongoDB med `docker compose stop mongo` og gentag. Gendan med `docker compose start mongo redis`, kontrollér status og PING, og gentag søgningen inden TTL.

### Testresultater
| Test | Redis | MongoDB | Resultat | MongoDB-kald | Søgetid |
|---|---|---|---|---|---|
| Test A | Stoppet | Aktiv | LAB05-T-OK | 1 | 11006 ms |
| Test B | Stoppet | Stoppet | search error | 1 | 7044 ms |
| Gendannelse 1 | Aktiv | Aktiv | LAB05-T-OK (miss) | 1 | 57 ms |
| Gendannelse 2 | Aktiv | Aktiv | LAB05-T-OK (miss) | 1 | 53 ms |
| Gendannelse 3 | Aktiv | Aktiv | LAB05-T-OK (hit) | 0 | 29 ms |

Test A loggede `cache unavailable`, `miss`, `cache write failed`. Test B loggede `cache unavailable`, `miss`, `search error`. Alle scenarier bestod.

### Opgavebesvarelse
Redis-fejl må ikke forhindre adgang til MongoDB. Hvis begge datakilder er utilgængelige, skal søgefejlen vises i stedet for en tom liste. Gendannelse kræver ingen kodeændringer.

### Begrænsninger
Det andet miss efter gendannelse kan skyldes TTL-udløb, men årsagen er ikke verificeret. Tiderne er enkeltmålinger; MongoDB-kald ved fejl tæller forsøg.

## Opgave 7 – Send several searches at once

### Formål
Demonstrere cache stampede og reducere samtidige databasekald.

### Implementering
`TestConcurrentSearches(cache, preventStampede: false/true)` anvender ti samtidige søgninger med Task.WhenAll og 200 ms kunstig MongoDB-forsinkelse. Første batch starter med slettet nøgle, anden batch køres inden TTL. Forsinkelse nulstilles i finally.

`CachedJourneySearch` er refaktoreret til ReadCache og FetchAndCache. Valgfri beskyttelse anvender ConcurrentDictionary med SemaphoreSlim pr. nøgle. Efter låsen læses Redis igen (double-checked caching); kun hvis værdien stadig mangler, kontaktes MongoDB. Låsen frigives i finally.

### Testresultater
| Måling | Før refaktorering | Efter refaktorering |
|---|---|---|
| MongoDB-kald, første batch | 10 | 10 |
| MongoDB-kald, anden batch | 0 | 0 |
| Søgetid, første batch | 223 ms | 236 ms |
| Søgetid, anden batch | 6 ms | 13 ms |
| Testresultat | Bestået | Bestået |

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

Begge batches returnerede LAB05-T-OK for alle forespørgsler. Beskyttelsen reducerede MongoDB-kald med 90 % og første batch-tid med ca. 9,8 %.

### Opgavebesvarelse
Cache stampede opstår, når flere samtidige forespørgsler får miss og henter samme data, før nogen når at gemme resultatet. Låsen samler arbejdet pr. nøgle; efterfølgende forespørgsler genbruger cache. Den primære gevinst er mindre databasebelastning.

### Begrænsninger
Låse er lokale for én CachedJourneySearch-instans, ikke distribuerede. Dictionary vokser uden automatisk oprydning. Redis-nedbrud kan medføre sekventielle MongoDB-kald; dette er ikke testet med låsen. Invalideringsracet løses ikke. Tiderne er ikke benchmarks.

## Opgave 8 – Try a seat counter

### Formål
Skelne mellem manglende og nul sæder samt demonstrere atomisk nedskrivning.

### Implementering
`database/redis/lecture06/decrement_if_positive.lua` er opgavens script med danske kommentarer. CacheLab.csproj kopierer scriptet til outputmappen; SeatCounterTests.cs indlæser det med File.ReadAllTextAsync og udfører ScriptEvaluateAsync. Nøglerne `availability:LAB06:TRIP-ONE` og `availability:LAB06:TRIP-TWO` har TTL 60 sekunder.

Aktivér `SeatCounterTests.TestSeatCounters(cache)`, `TestDecrement(cache)` og `TestConcurrentDecrement(cache)` sekventielt. Scriptet læser GET, afviser manglende/ugyldig værdi, returnerer -1 ved nul og udfører ellers DECR uden at forny TTL.

### Testresultater
| Test | Faktisk resultat | Status |
|---|---|---|
| Separate tællere | TRIP-ONE=0, TRIP-TWO=10 | Bestået |
| Slet TRIP-TWO | TRIP-ONE=0, TRIP-TWO mangler | Bestået |
| Første scriptkald fra 1 | 0 | Bestået |
| Andet scriptkald | -1; gemt værdi 0 | Bestået |
| Script efter sletning | availability unknown; nøgle ikke genoprettet | Bestået |
| Ti samtidige kald fra 1 | 1 succes, 9 afviste, gemt værdi 0 | Bestået |

### Opgavebesvarelse
En rute/dato-nøgle kan ikke repræsentere to forskellige afgangstællere uden yderligere struktur; trip ID adskiller dem. Nul betyder ingen registrerede ledige sæder, manglende nøgle betyder ukendt.

Separate GET og DECR kan interleave: to klienter læser 1 og reducerer til 0 og -1. Lua udfører kontrollen og nedskrivningen atomisk, så anden klient læser 0 og får -1 uden ændring. Scriptet forventes at afvise negative tal, decimaltal og tekst med `invalid availability`.

Scriptet reserverer ikke sæder i PostgreSQL, opretter ikke billet og gennemfører ikke betaling. Hvis betaling fejler efter Redis-nedskrivning, kræves koordinering og eventuel korrektion. PostgreSQL-transaktioner kan sikre lokale billet- og reservationsoperationer, men ruller ikke automatisk Redis eller ekstern betaling tilbage.

### Begrænsninger
Ugyldige værdier er ikke praktisk testet; scriptet håndterer ikke alle numeriske formater eller værdier uden for Redis' heltalsinterval. Samtidighedstesten er et supplement, på én Redis-instans. Redis har ingen persistens i labbet; tællerne er ikke permanente reservationer.

## Opgave 9 – Decide what belongs in Redis

### Formål
Vælge cachepolitikker for dynamiske og relativt statiske data.

### Implementering
`RedisDataTests.cs`: aktivér TestRouteInformation(cache) og TestStopInformation(cache). Begge gemmer JSON med TTL 24 timer, læser og sammenligner værdien, sletter nøglen og kontrollerer at den mangler. SET, GET, DEL og EXISTS udføres via StackExchange.Redis.

### Testresultater
| Test | Stored | Read passed | Deleted | Key missing | Status |
|---|---|---|---|---|---|
| Route information | True | True | True | True | Bestået |
| Stop information | True | True | True | True | Bestået |

### Opgavebesvarelse
| Datatype | Eksempel på Redis-nøgle | Eksempel på værdi | Kildedatabase | Valgt TTL |
|---|---|---|---|---|
| Search results | search:LAB06:v2:CPH:STOP-NORREPORT:STOP-AIRPORT:2026-10-02T06%3A00%3A00.0000000Z:2026-10-02T07%3A00%3A00.0000000Z | JSON med schemaVersion, cachedAtUtc og items | MongoDB | 2 minutter |
| Trip availability | availability:LAB06:LAB05-T-OK | 10 | PostgreSQL | 30 sekunder |
| Route information | route:LAB06:LINE-M2 | {"routeId":"LINE-M2","cityId":"CPH","name":"Metro M2"} | PostgreSQL | 24 timer |
| Stop information | stop:LAB06:STOP-NORREPORT | {"stopId":"STOP-NORREPORT","cityId":"CPH","name":"Nørreport"} | PostgreSQL | 24 timer |

| Datatype | Ansvarlig for opdatering | Hvornår invalideres værdien? | Fallback |
|---|---|---|---|
| Search results | Journey Search gemmer søgeresultater ved cache miss | Ved ændringer i relevante afgange, priser eller ledige sæder | MongoDB |
| Trip availability | Reservations- eller billetservice | Ved reservationer, annulleringer og kapacitetsændringer, hvis værdien ikke opdateres direkte | PostgreSQL |
| Route information | Service med ansvar for ruteadministration | Når en rute ændres eller slettes | PostgreSQL |
| Stop information | Service med ansvar for stoppestedsadministration | Når et stoppested ændres eller slettes | PostgreSQL |

Afvis 30 minutter for søgeresultater og 8 timer for rute/dag-tællere: aflysninger, forsinkelser, priser og reservationer ændres hyppigt. Vælg 2 minutter for søgninger og 30 sekunder pr. afgang for tilgængelighed. Acceptér 24 timer for ruter og stop, kombineret med invalidering ved ændringer.

Ved cache miss, udløb eller ugyldig værdi hentes data fra kildedatabasen. Efter gennemført kildeopdatering invalideres relevante nøgler; én afgang kan påvirke flere søgenøgler. MongoDB kan selv være forældet ved forsinket synkronisering fra PostgreSQL. Kontrollér altid autoritativ kapacitet ved reservation.

To passagerer med identiske søgeparametre kan dele cache efter ét minut med TTL 2 minutter, hvis værdien ikke er invalideret. Identitet indgår ikke i nøglen. Søgninger efter næste time (12:00–13:00 og 12:01–13:01) giver forskellige nøgler. Med labbets TTL 20 sekunder er den oprindelige værdi udløbet efter ét minut, medmindre den er gemt igen. Læsning fornyer ikke TTL.

### Begrænsninger
TTL-valg er teoretiske, ikke belastningstestede. Testene bruger eksempeldata, ikke PostgreSQL-opslag; 24-timers udløb og automatisk invalidering er ikke testet. Serviceansvar er et designforslag. Eksisterende journey search beholder TTL 20 sekunder.

## Opslagstabeller

### Redis-kommandoer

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

### Redis-funktioner i C# (StackExchange.Redis)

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

### Redis-typer og properties i C#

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

### Lua-funktioner

| Funktion | Beskrivelse |
|---|---|
| `redis.call()` | Udfører en Redis-kommando fra et Lua-script og returnerer kommandoens resultat. |
| `tonumber()` | Forsøger at konvertere en værdi til et tal. Returnerer nil, hvis konverteringen ikke lykkes. |

### Lua-operatorer og syntaks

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

### C#-funktioner, typer og properties

| Funktion / type / property | Beskrivelse |
|---|---|
| `JsonSerializer.Serialize()` | Konverterer et objekt til JSON. |
| `JsonSerializer.Deserialize()` | Konverterer JSON til et C#-objekt. |
| `JsonRequired` | Attribut, der kræver, at en property findes ved JSON-deserialisering. |
| `DateTimeOffset.UtcNow` | Returnerer det aktuelle tidspunkt i UTC. |
| `TimeSpan.FromSeconds()` | Opretter et tidsinterval angivet i sekunder. |
| `All()` | Kontrollerer, om alle elementer i en collection opfylder en betingelse. |
| `Stopwatch.StartNew()` | Opretter og starter en tidsmåling. |
| `Stopwatch.Stop()` | Stopper en tidsmåling. |
| `ElapsedMilliseconds` | Returnerer den forløbne tid i millisekunder. |
| `TimeSpan.FromMinutes()` | Opretter et TimeSpan ud fra et angivet antal minutter. |
| `UpdateManyAsync()` | Opdaterer asynkront alle MongoDB-dokumenter, som matcher det angivne filter. |
| `BsonDocumentArrayFilterDefinition<T>()` | Definerer et filter for de array-elementer, der skal opdateres i et MongoDB-dokument. |
| `CancelTrip()` | Annullerer alle forekomster af et angivet trip ID i MongoDB-søgemodellen. |
| `ArrayFilters` | Angiver betingelserne for, hvilke array-elementer en MongoDB-opdatering skal påvirke. |
| `MatchedCount` | Returnerer antallet af dokumenter, som matchede opdateringens filter. |
| `ModifiedCount` | Returnerer antallet af dokumenter, som faktisk blev ændret af opdateringen. |
| `Task.WhenAll()` | Afventer, at alle angivne asynkrone operationer er gennemført. |
| `Enumerable.Range()` | Genererer en sekvens af fortløbende heltal fra en angivet startværdi. |
| `Stopwatch.Restart()` | Nulstiller og genstarter en eksisterende tidsmåling. |
| `Interlocked.Increment()` | Forøger en variabel atomisk og forhindrer tabte opdateringer ved samtidige operationer. |
| `Volatile.Read()` | Læser en variabel med hukommelsesgarantier, der er relevante ved samtidige operationer. |
| `GetOrAdd()` | Returnerer en eksisterende værdi fra en ConcurrentDictionary eller tilføjer og returnerer en værdi, hvis nøglen ikke eksisterer. |
| `WaitAsync()` | Afventer asynkront adgang til en SemaphoreSlim. |
| `Release()` | Frigiver adgang til en SemaphoreSlim, så en anden ventende operation kan fortsætte. |
| `ReadCache()` | Henter og validerer et cachet søgeresultat fra Redis. |
| `FetchAndCache()` | Henter søgeresultatet fra MongoDB og gemmer det i Redis med en TTL. |
| `TestConcurrentSearches()` | Tester samtidige søgninger med og uden beskyttelse mod cache stampede. |
| `Uri.EscapeDataString()` | Encoder specialtegn, så de ikke forveksles med nøglens separatorer. |
| `UtcDateTime` | Property, der repræsenterer tidspunktet i UTC. |
| `ToString("O")` | Formaterer et tidspunkt i et standardiseret round-trip-format. |
| `CultureInfo.InvariantCulture` | Sikrer kultur-uafhængig formatering. |
| `string.IsNullOrWhiteSpace()` | Kontrollerer, om en streng er null, tom eller udelukkende består af whitespace. |
| `DateTimeOffset.Parse()` | Konverterer en tekststreng til et tidspunkt med UTC-offset. |
| `ArgumentException` | Exception, der anvendes, når et argument til en metode er ugyldigt. |
| `TimeSpan.FromHours()` | Opretter et TimeSpan-objekt, der repræsenterer et angivet antal timer. |
| `TestRouteInformation()` | Tester lagring, læsning, validering og sletning af ruteinformation i Redis. |
| `TestStopInformation()` | Tester lagring, læsning, validering og sletning af stoppestedsinformation i Redis. |
