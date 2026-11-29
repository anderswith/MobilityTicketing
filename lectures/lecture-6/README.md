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