# MobilityTicketing: Lecture 7 starter

Build a live departure board, saved dispatch plans and booking operations. The [application contract](docs/contract.md) defines the required behavior.

You need Docker Desktop with Compose. Run these commands from this directory:

```sh
docker compose up -d --wait postgres
docker compose build app tests
docker compose run --rm app reset
docker compose run --rm app baseline
docker compose run --rm tests --filter Category=Starter
```

The fixture contains four routes and nine trips. The default window is 23 October 2026, 06:00 to 07:00 UTC. `baseline` uses lazy loading and saves its SQL and results in `docs/evidence/lecture07/logs/`.

Implement the six methods in `StudentApplication.cs`, and put your snapshot schema in `database/postgres/lecture07/03-read-model.sql`. Use your own command and query classes. The [contract](docs/contract.md) defines the required behavior. Keep your design note in `docs/design.md` and your measurements in `docs/evidence/lecture07/README.md`.

After editing code or SQL, rebuild with `docker compose build app tests`. Run `reset` to apply schema changes. It recreates `lab07` and clears bookings and published plans. Tests reset their own database, `mobility_l07_test`.

Once implemented, try this sequence. The initial reset makes it repeatable:

```sh
docker compose run --rm app reset
docker compose run --rm app overview
docker compose run --rm app publish morning
docker compose run --rm app book T201 campus-1
docker compose run --rm app book T201 campus-1
docker compose run --rm app cancel T102
docker compose run --rm app rename R1 "City Ring"
docker compose run --rm app book T102 cancelled-1
docker compose run --rm app overview
docker compose run --rm app snapshot morning
docker compose run --rm app publish revised
docker compose run --rm app snapshot revised
```

The T201 calls return `Booked` and then `AlreadyBooked`, with the same receipt. Booking T102 returns `Cancelled` with exit code 2. The live board shows the cancellation and new route name. The saved `morning` plan keeps its original values; `revised` records the changes.

Compare the reads with more data:

```sh
docker compose run --rm app reset
docker compose run --rm app scale
docker compose run --rm app baseline
docker compose run --rm app overview
```

This fixture has 200 routes and 100,000 trips. Keep the SQL logs and record the executed reads and loaded entities for both sizes.

Run the implementation checks and your own tests:

```sh
docker compose run --rm tests --filter Category=Acceptance
docker compose run --rm tests --filter Category=Student
```

The nine Starter checks pass before you begin. Acceptance checks fail until the application is implemented. `StudentTests.cs` starts empty: add at least four tests and check that they actually run.

For startup problems, check `docker compose logs postgres`. Stop the lab with `docker compose stop`.

## Opgave 1 – Choose the read models

### 1. Formål

At vælge en arkitektur for live board, booking og publicerede snapshots med fokus på datakonsistens, effektive databaseforespørgsler og transaktionssikkerhed.

### 2. Implementering

Opgaven omhandler design. Der er endnu ikke implementeret kode.

#### Datamodel

| Tabel | Kolonner | Ansvar |
|---|---|---|
| routes | id (PK), short_name | Ruteinformation |
| trips | id (PK), route_id (FK), scheduled_departure_utc, status | Afgange |
| bookings | request_id (PK), trip_id (FK), booked_at_utc | Bookingkvitteringer |
| snapshots (ny) | snapshot_id (PK), from_utc, to_utc, published_at_utc, rows (JSONB) | Publicerede planer |

Relationer:

- routes 1:N trips
- trips 1:N bookings
- snapshots opbevarer selvstændige kopier af publicerede værdier.

#### Command/query paths

```mermaid
flowchart TD
    A[StudentApplication]
    A --> C[Commands]
    A --> Q[Queries]

    C --> W[DatabaseSession.WriteAsync]
    W --> R[(routes)]
    W --> T[(trips)]
    W --> B[(bookings)]
    W --> S[(snapshots)]

    Q --> L[Live board - DTO projection]
    Q --> P[Read snapshot]

    L --> R
    L --> T
    P --> S
```

### 3. Testresultater

Ingen tests udført, da opgaven udelukkende omhandler design.

Antallet af databasekald og materialiserede entiteter verificeres under den efterfølgende implementering.

### 4. Opgavebesvarelse

#### Sammenligning af read models

| Egenskab | Beregning ved forespørgsel | Current-summary-tabel |
|---|---|---|
| Beregning | Ved læsning | Ved opdatering |
| Aflysning | Opdaterer trips | Opdaterer trips og summary |
| Nye tidsintervaller | Direkte understøttet | Kræver nye beregninger |
| Dataduplikering | Ingen for live board | Ja |
| Kompleksitet | Lavere | Højere |
| Risiko for inkonsistens | Lavere | Højere |

Vi vælger at beregne live board ved forespørgsel frem for at vedligeholde en current-summary-tabel. Det reducerer dataduplikering og behovet for synkronisering mellem tabeller.

Ved en aflysning ændres afgangens status i trips, hvorefter næste live-søgning automatisk afspejler ændringen. Med en summary-tabel skulle antallet af afgange og det tidligste afgangstidspunkt også opdateres for relevante tidsintervaller.

Direkte beregning understøtter vilkårlige gyldige tidsintervaller uden at oprette yderligere summaries. Til gengæld udføres beregningerne ved hver forespørgsel.

Publicerede planer gemmes separat som JSONB i PostgreSQL sammen med tidsinterval og publiceringstidspunkt. Dermed bevares de oprindelige værdier, selvom afgange senere aflyses eller ruter omdøbes.

JSONB vælges frem for en relationel header/detail-model, fordi hele planen skal læses samlet. Det kræver kun én ny tabel og gør det muligt at hente planen med ét databasekald uden at materialisere Route- eller Trip-entiteter.

En current-summary-tabel kunne være fordelagtig ved høj læsebelastning, men vurderes at medføre unødvendig kompleksitet i denne løsning.

#### EF Core: Include vs. direkte projektion

| Egenskab | Include() | Select() |
|---|---|---|
| Databasekald | Normalt 1 | Forventet 1 |
| Resultatkolonner | Alle mappede Route- og Trip-kolonner | RouteId, RouteName, ScheduledTripCount, NextDepartureUtc |
| Route-entiteter | Ja | Nej |
| Trip-entiteter | Ja | Nej |
| Filtrering og aggregering | C# | PostgreSQL |
| Netværksbelastning | Typisk højere | Typisk lavere |

Direkte projektion til RouteOverviewDto vælges, fordi PostgreSQL kan udføre filtrering og aggregering, så kun de fire nødvendige resultatværdier returneres pr. rute.

Alle ruter inkluderes, også ruter uden planlagte afgange. Kun Scheduled-afgange inden for intervallet [FromUtc, ToUtc) medregnes.

#### Bookingregler

Bookingregler placeres i command-laget.

| Situation | Handling |
|---|---|
| Scheduled-afgang | Opret bookingkvittering |
| Aflyst eller ukendt afgang | Afvis booking |
| Samme request ID og afgang | Returnér oprindelig kvittering |
| Samme request ID og anden afgang | RequestConflict |
| Retry efter aflysning | Returnér oprindelig kvittering |

Eksisterende bookinger kontrolleres før afgangens status, så en tidligere succesfuld booking fortsat kan returneres efter en aflysning.

#### Transaktionsgrænse – booking

```mermaid
flowchart TD
    A[Validér input] --> B

    subgraph Transaction
        B[WriteAsync - lås request ID]
        B --> C{Eksisterende booking?}
        C -->|Ja| D[Returnér kvittering eller konflikt]
        C -->|Nej| E[LockTripAsync]
        E --> F{Scheduled?}
        F -->|Ja| G[Opret bookingkvittering]
        F -->|Nej| H[Afvis booking]
        G --> I[SaveChanges og commit]
    end
```

Booking og aflysning anvender LockTripAsync, så samtidige operationer arbejder med samme aktuelle afgangstilstand.

#### Transaktionsgrænse – publicering

```mermaid
flowchart TD
    A[Validér ID og tidsinterval] --> B

    subgraph Transaction
        B[WriteAsync - lås snapshot ID]
        B --> C{Snapshot eksisterer?}
        C -->|Ja| D[AlreadyPublished eller konflikt]
        C -->|Nej| E[Beregn live board]
        E --> F[Gem snapshot med tidsinterval og tid]
        F --> G[BeforePublishCommit hook]
        G --> H[Commit]
    end
```

Publiceringen gennemføres i én transaktion. Ved fejl rulles ændringerne tilbage, så en ufuldstændig plan ikke gemmes.

Eksisterende snapshots ændres ikke. En ny plan kræver et nyt snapshot ID.

#### Retries og idempotency

| Operation | Låsenøgle |
|---|---|
| Booking | booking:{requestId} |
| Publicering | snapshot:{snapshotId} |

Stabile låsenøgler sikrer, at samtidige forespørgsler med samme ID behandles sekventielt.

Retries gentager hele operationen med samme ID. Primærnøgler forhindrer dubletter, mens command-laget håndterer eksisterende resultater og konflikter.

Forretningsmæssige afvisninger forsøges ikke automatisk igen.

#### Øvrige kontraktkrav

- Tidsintervaller valideres før databaseoperationer.
- Intervaller skal være positive, i UTC og højst 24 timer.
- Tidsstempler skal have mikrosekundpræcision.
- Den eksisterende Clock anvendes til kvitteringer og publicering.
- BeforePublishCommit anvendes til test af rollback.
- Live board anvender højst to databasekald.
- Snapshot-læsning anvender ét databasekald.
- Booking ændrer ikke antallet af planlagte afgange.

### 5. Begrænsninger

Designet er endnu ikke implementeret eller performance-testet. Fordelene ved direkte projektion er derfor teoretiske indtil målingerne gennemføres.

JSONB gør individuelle opslag i publicerede planer mindre enkle end en relationel header/detail-model, men dette er ikke et krav i opgaven.

## Opgave 2 – Implement the operations

### 1. Formål

Implementere de seks operationer i StudentApplication med separate command- og query-klasser. Implementeringen skal understøtte effektive læsninger, transaktioner, idempotens, samtidighed og uforanderlige publicerede planer.

### 2. Implementering

StudentApplication fungerer som indgangspunkt og delegerer operationerne til separate klasser. Dette adskiller læseoperationer fra skriveoperationer og gør ansvarsområderne tydeligere.

| Operation | Klasse | Ansvar |
|---|---|---|
| ReadOverviewAsync | ProjectedRouteOverviewQuery | Beregner det aktuelle live board. |
| CancelTripAsync | CancelTripCommand | Annullerer en afgang uden at slette den. |
| RenameRouteAsync | RenameRouteCommand | Validerer og ændrer rutenavnet. |
| BookTripAsync | BookTripCommand | Opretter en booking med understøttelse af retries. |
| PublishSnapshotAsync | PublishSnapshotCommand | Publicerer og gemmer en plan atomisk. |
| ReadSnapshotAsync | ReadSnapshotQuery | Henter en tidligere publiceret plan. |

#### Live board

Live board implementeres med direkte projection til RouteOverviewDto frem for lazy loading eller Include. Filtrering, optælling og beregning af tidligste afgang udføres i databasen.

Alle ruter inkluderes, også ruter uden afgange. Kun afgange med status Scheduled inden for intervallet [FromUtc, ToUtc) medregnes.

TimeWindow.Validate() anvendes til at afvise ugyldige tidsintervaller inden databaseoperationer. Intervaller skal være positive, maksimalt 24 timer og have mikrosekundpræcision.

#### Annullering og omdøbning

Annullering ændrer afgangens status til Cancelled frem for at slette rækken. LockTripAsync anvendes til at koordinere samtidige bookinger og annulleringer.

Omdøbning validerer rute-ID og navn samt fjerner overflødige mellemrum med Trim().

Begge ændringer bliver synlige ved næste live read, men påvirker ikke tidligere publicerede planer.

#### Booking

Booking udføres gennem DatabaseSession.WriteAsync() med låsen booking:{requestId}.

Eksisterende bookinger undersøges inden afgangens aktuelle status. Dette sikrer, at en tidligere succesfuld booking kan returnere sin oprindelige kvittering, selvom afgangen efterfølgende er blevet annulleret.

| Situation | Resultat |
|---|---|
| Ny booking af planlagt afgang | Booked |
| Gentaget request-ID for samme afgang | AlreadyBooked |
| Samme request-ID for en anden afgang | RequestConflict |
| Annulleret afgang | Cancelled |
| Ukendt afgang | NotFound |

Nye bookinger låser afgangsrækken med LockTripAsync(), så booking og annullering ikke arbejder på modstridende tilstande.

Kvitteringens tidspunkt genereres med den medfølgende Clock og tilpasses PostgreSQLs mikrosekundpræcision. Dette sikrer, at den oprindelige kvittering og kvitteringen ved retry har samme tidspunkt.

Brugerens tidsintervaller afrundes ikke.

#### Snapshot storage

Snapshot-tabellen er defineret i 03-read-model.sql.

| Kolonne | Datatype |
|---|---|
| snapshot_id | TEXT PRIMARY KEY |
| from_utc | TIMESTAMPTZ |
| to_utc | TIMESTAMPTZ |
| published_at_utc | TIMESTAMPTZ |
| rows | JSONB |

Alle kolonner er NOT NULL.

| Constraint | Formål |
|---|---|
| chk_snapshot_id | Forhindrer tomme ID'er. |
| chk_snapshot_window | Kræver et positivt interval på maksimalt 24 timer. |
| chk_snapshot_rows | Kræver, at JSON-data er et array. |

Snapshot.cs repræsenterer den gemte plan som en EF Core-entity.

LectureDbContext.ReadModels.cs implementerer ConfigureReadModels gennem en partial class. Dermed kan snapshot-tabellen mappes uden at ændre den eksisterende LectureDbContext-fil.

JSONB er valgt frem for separate detailrækker, fordi hele planen publiceres og læses samlet. Snapshot-tabellen har ingen foreign keys til routes eller trips, da historiske værdier skal bevares uafhængigt af ændringer i kildedata.

#### Publicering

Publicering udføres i én transaktion gennem DatabaseSession.WriteAsync() med låsen snapshot:{snapshotId}.

Eksisterende planer undersøges inden en ny plan oprettes. Samme ID og tidsinterval returnerer AlreadyPublished, mens samme ID med et andet interval medfører SnapshotConflictException.

ProjectedRouteOverviewQuery genbruges inden for publiceringens transaktion. Resultatet serialiseres med JsonSerializer.Serialize() og gemmes sammen med tidsintervallet og publiceringstidspunktet.

Hooks.BeforePublishCommit gør det muligt at simulere en fejl inden commit og verificere rollback.

#### Læsning af publicerede planer

ReadSnapshotQuery henter planen gennem ét databasekald med AsNoTracking(), da operationen ikke skal ændre data.

JSONB-indholdet deserialiseres til RouteOverviewDto-objekter med JsonSerializer.Deserialize().

Der foretages ingen opslag i routes eller trips. Dermed returneres de oprindeligt publicerede værdier frem for aktuelle værdier.

CreateContext() anvendes til læsningen, så starterprojektets diagnostik fortsat registrerer databasekald og materialiserede entities.

### 3. Testresultater

#### Sammenligning af baseline og projection

| Måling | Baseline | Projection | Reduktion |
|---|---:|---:|---:|
| Databasekald | 5 | 1 | 80 % |
| Route-entities | 4 | 0 | 100 % |
| Trip-entities | 9 | 0 | 100 % |
| Returnerede DTO'er | 4 | 4 | 0 % |

Begge implementeringer returnerede identiske værdier for standardintervallet.

| Rute | Navn | Afgange | Næste afgang UTC |
|---|---|---:|---|
| R1 | City Loop | 2 | 06:00 |
| R2 | Campus Line | 2 | 06:10 |
| R3 | Airport Express | 0 | null |
| R4 | Harbour Shuttle | 0 | null |

#### Automatiserede tests

| Testgruppe | Bestået | Fejlet |
|---|---:|---:|
| Startertests | 9 | 0 |
| Live board | 6 | 0 |
| Annullering | 2 | 0 |
| Omdøbning og validering | 2 | 0 |
| Booking | 8 | 0 |
| Snapshot | 10 | 0 |
| Samlet testsuite | 47 | 0 |

De individuelle testgrupper er kørt med filtre under implementeringen og udgør ikke en komplet opdeling af testsuiten.

Den afsluttende testsuite gennemførte alle 47 eksisterende tests på 5 sekunder uden fejl eller oversprungne tests.

#### Reproduktion

Kommandoerne køres fra lectures/lecture-7.
#### Individuelle testkørsler

Under implementeringen blev følgende filtrerede testkørsler anvendt til løbende verifikation.

```powershell
docker compose run --rm tests --filter Category=Starter

docker compose run --rm tests --filter "FullyQualifiedName~Morning_board_matches|FullyQualifiedName~Other_windows_include|FullyQualifiedName~A_day_without_departures|FullyQualifiedName~Live_board_reduces"

docker compose run --rm tests --filter "FullyQualifiedName~Cancellation_changes_the_live_board|FullyQualifiedName~Repeated_cancellation_and_missing_ID"

docker compose run --rm tests --filter "FullyQualifiedName~Rename_is_visible_on_the_next_live_read|FullyQualifiedName~Invalid_input_is_rejected_without_changing_data"

docker compose run --rm tests --filter "FullyQualifiedName~BookingTests&FullyQualifiedName!~An_old_snapshot_does_not_authorize_a_new_booking"

docker compose run --rm tests --filter "FullyQualifiedName~SnapshotTests"
```

Resultaterne fremgår af tabellen under Automatiserede tests.

#### Verifikation af snapshot-tabellens struktur

```powershell
docker compose exec postgres psql -U mobility -d mobility_l07 -c "\d lab07.snapshots"
```

| Kontrol | Forventet | Faktisk |
|---|---:|---:|
| Antal kolonner | 5 | 5 |
| NOT NULL-kolonner | 5 | 5 |
| Primary keys | 1 | 1 |
| Check constraints | 3 | 3 |
| JSONB-kolonner | 1 | 1 |

Alle kontroller stemte overens med den valgte databasestruktur.

```powershell
docker compose up -d --wait postgres
docker compose build app tests
docker compose run --rm app reset
docker compose run --rm app baseline
docker compose run --rm app overview
docker compose run --rm tests
```

Bemærk: reset sletter eksisterende labdata, herunder bookinger og publicerede planer.

#### Booking og idempotens

```powershell
docker compose run --rm app book T201 campus-1
docker compose run --rm app book T201 campus-1
```

| Kald | Resultat | Request-ID | Trip-ID |
|---|---|---|---|
| Første | Booked | campus-1 | T201 |
| Andet | AlreadyBooked | campus-1 | T201 |

Begge kald returnerede samme kvittering med tidspunktet 2026-11-29T20:54:53.404647Z.

#### Publicering og konflikt

```powershell
docker compose run --rm app publish morning 2026-10-23T06:00:00Z 2026-10-23T07:00:00Z
docker compose run --rm app publish morning 2026-10-23T06:00:00Z 2026-10-23T07:00:00Z
docker compose run --rm app publish morning 2026-10-23T07:00:00Z 2026-10-23T08:00:00Z
```

| Kald | Resultat |
|---|---|
| Første publicering | Published |
| Gentagen publicering | AlreadyPublished |
| Konfliktende tidsinterval | Snapshot 'morning' belongs to another time window. |

Databasens indhold blev verificeret med:

```powershell
docker compose exec postgres psql -U mobility -d mobility_l07 -c "SELECT snapshot_id, from_utc, to_utc, published_at_utc, jsonb_array_length(rows) AS route_count FROM lab07.snapshots;"
```

| Felt | Faktisk værdi |
|---|---|
| Antal snapshots | 1 |
| Snapshot-ID | morning |
| From UTC | 2026-10-23 06:00:00 |
| To UTC | 2026-10-23 07:00:00 |
| Published UTC | 2026-11-29 21:37:25.310927 |
| Antal ruter | 4 |

Den oprindelige plan blev bevaret efter gentagen publicering og konflikt.

### 4. Opgavebesvarelse

| Krav | Resultat |
|---|---|
| Implementering af alle seks operationer | Opfyldt |
| Inkludering af ruter uden afgange | Opfyldt |
| Annullering uden sletning | Opfyldt |
| Omdøbning synlig ved næste læsning | Opfyldt |
| Idempotent booking | Opfyldt |
| Atomisk publicering | Opfyldt |
| Idempotent publicering | Opfyldt |
| Afvisning af konfliktende tidsintervaller | Opfyldt |
| Læsning af snapshot med ét databasekald | Opfyldt |
| Validering af UTC-intervaller | Opfyldt |
| Rollback ved fejl inden commit | Opfyldt |

Alle operationer er implementeret og verificeret gennem den eksisterende automatiserede testsuite samt de efterspurgte CLI-operationer.

### 5. Begrænsninger

- Reduktionen i databasekald og materialiserede entities er målt på standarddatasættet. Ydeevne ved større datamængder er endnu ikke målt.
- JSONB-kolonnen validerer, at indholdet er et array, men ikke strukturen af hvert enkelt DTO-objekt.
- Snapshot-data indeholder ikke en særskilt versionsangivelse til håndtering af fremtidige ændringer i DTO-strukturen.
- De fire selvstændige tests, som den samlede kontrakt kræver, er endnu ikke implementeret.

## Opgave 3 – Check the results

### 1. Formål

Formålet er at verificere sammenhængen mellem live board, booking og publicerede planer samt undersøge skaleringen af lazy loading sammenlignet med DTO-projection.

Derudover implementeres fire selvstændige automatiserede tests, herunder en samtidighedstest.

### 2. Implementering

#### Automatiserede tests

Fil: `tests/MobilityTicketing.Lecture07.Tests/StudentTests.cs`

Testene er implementeret med xUnit og følger AAA-princippet (Arrange, Act, Assert).

Starterprojektets Fixture-klasse genbruges til automatisk nulstilling af testdatabasen inden hver test.

| Testmetode | Formål |
|---|---|
| `Published_plan_remains_unchanged_after_live_updates` | Verificerer, at annullering og omdøbning ændrer live board uden at ændre en tidligere publiceret plan. |
| `Booking_cancelled_trip_with_new_request_is_rejected` | Verificerer, at en tidligere publiceret plan ikke giver adgang til at booke en efterfølgende annulleret afgang. |
| `New_snapshot_contains_updated_values` | Verificerer, at en ny plan indeholder de aktuelle værdier, mens den oprindelige plan bevares. |
| `Concurrent_publications_preserve_independent_windows` | Verificerer, at samtidige publiceringer med forskellige ID'er og tidsintervaller bevarer deres egne data. |

Automatiserede tests er valgt frem for manuelle CLI-tests, da de kan gentages og anvendes til regressionstest og CI.

Samtidighedstesten anvender `Task.WhenAll()` til at afvente to publiceringer, som startes uden først at afvente hinanden.

#### Måling af databaseadfærd

Starterprojektets eksisterende CLI og diagnostik genbruges til måling af:

- Udførte databaseforespørgsler.
- Materialiserede Route-entities.
- Materialiserede Trip-entities.
- Genereret SQL.

Dette undgår implementering af overflødige måleværktøjer.

Der foretages ingen ændringer i applikationens eksisterende commands, queries eller databasestruktur i denne opgave.

### 3. Testresultater

#### Reproduktion af automatiserede tests

Databasen startes og nulstilles:

```powershell
docker compose up -d --wait postgres
docker compose run --rm app reset
```

Efter tilføjelse af hver test genbygges test-imaget, og student-testene køres:

```powershell
docker compose build tests
docker compose run --rm tests --filter Category=Student
```

| Testkørsel | Bestået | Fejlet | Varighed |
|---|---:|---:|---:|
| Første test | 1 | 0 | 836 ms |
| Første og anden test | 2 | 0 | 830 ms |
| Første til tredje test | 3 | 0 | 859 ms |
| Alle fire egne tests | 4 | 0 | 869 ms |

#### Fejl under implementering

Den første build fejlede med analyzer-fejlen `xUnit2031`, fordi `Where()` blev anvendt inden `Assert.Single()`.

Før rettelse:

```csharp
Assert.Single(liveRows.Where(r => r.RouteId == "R1"));
```

Efter rettelse:

```csharp
Assert.Single(liveRows, r => r.RouteId == "R1");
```

Rettelsen anvender xUnits indbyggede filtreringsfunktion. Efter rettelsen kompilerede projektet, og testen bestod.

#### Verifikation af live board og snapshots

Følgende værdier for R1 blev verificeret gennem automatiserede assertions:

| Tilstand | Rutenavn | Afgange | Næste UTC |
|---|---|---:|---|
| Oprindelig plan | City Loop | 2 | 06:00 |
| Live board efter ændringer | City Ring | 1 | 06:20 |
| Oprindelig plan efter ændringer | City Loop | 2 | 06:00 |
| Ny publiceret plan | City Ring | 1 | 06:20 |

Annullering af T102 og omdøbning af R1 ændrer de aktuelle værdier, men ikke tidligere publicerede planer.

#### Booking efter annullering

| Kontrol | Forventet | Faktisk |
|---|---|---|
| Publicering af oprindelig plan | Published | Published |
| Annullering af T102 | Cancelled | Cancelled |
| Booking med nyt request-ID | Cancelled | Cancelled |
| Bookingkvittering | null | null |

#### Samtidige publiceringer

To planer publiceres med forskellige ID'er og tidsintervaller.

| Plan-ID | Fra UTC | Til UTC | Resultat |
|---|---|---|---|
| morning | 06:00 | 07:00 | Published |
| later | 07:00 | 08:00 | Published |

Begge planer anvender datoen 23. oktober 2026.

Følgende værdier blev verificeret:

| Rute | Morning: antal | Morning: næste UTC | Later: antal | Later: næste UTC |
|---|---:|---|---:|---|
| R1 | 2 | 06:00 | 1 | 07:00 |
| R2 | 2 | 06:10 | 0 | null |
| R3 | 0 | null | 0 | null |
| R4 | 0 | null | 0 | null |

Begge planer bevarede deres respektive ID'er, tidsintervaller og ruteoversigter.

Testen verificerer desuden indirekte anvendelsen af halvåbne tidsintervaller `[FromUtc, ToUtc)`, da afgangen klokken 07:00 kun medregnes i den senere plan.

#### Måling med 4 ruter og 9 afgange

```powershell
docker compose run --rm app reset
docker compose run --rm app baseline
docker compose run --rm app overview
```

Begge forespørgsler returnerede identiske ruteoversigter.

| Måling | Lazy loading | Projection | Reduktion |
|---|---:|---:|---:|
| Databaseforespørgsler | 5 | 1 | 80 % |
| Route-entities | 4 | 0 | 100 % |
| Trip-entities | 9 | 0 | 100 % |
| Samlet antal entities | 13 | 0 | 100 % |

#### Måling med 200 ruter og 100.000 afgange

```powershell
docker compose run --rm app reset
docker compose run --rm app scale
```

```powershell
docker compose run --rm app baseline | Select-String 'ExecutedReadCommands|MaterializedRoutes|MaterializedTrips|SQL:'

docker compose run --rm app overview | Select-String 'ExecutedReadCommands|MaterializedRoutes|MaterializedTrips|SQL:'
```

`Select-String` begrænser terminaludskriften uden at påvirke forespørgslerne eller de genererede SQL-logfiler.

| Måling | Lazy loading | Projection | Reduktion |
|---|---:|---:|---:|
| Databaseforespørgsler | 201 | 1 | 99,50 % |
| Route-entities | 200 | 0 | 100 % |
| Trip-entities | 100.000 | 0 | 100 % |
| Samlet antal entities | 100.200 | 0 | 100 % |

#### SQL-logfiler

De fulde SQL-forespørgsler og deres parametre er gemt i mappen `logs/`.

| Datasæt | Strategi | SQL-logfil |
|---|---|---|
| Lille | Lazy loading | [SQL](logs/20261130T1819041908982Z-baseline-59fc0f20.sql) |
| Lille | Projection | [SQL](logs/20261130T1819189197861Z-live-6b6435aa.sql) |
| Stort | Lazy loading | [SQL](logs/20261130T1820516864539Z-baseline-fe2a13de.sql) |
| Stort | Projection | [SQL](logs/20261130T1820577582483Z-live-0a99afc2.sql) |

#### Afsluttende acceptance tests

Applikationsdatabasen nulstilles efter skaleringstesten:

```powershell
docker compose run --rm app reset
docker compose run --rm tests
```

| Måling | Resultat |
|---|---:|
| Eksisterende tests | 47 |
| Egne tests | 4 |
| Samlet antal tests | 51 |
| Bestået | 51 |
| Fejlet | 0 |
| Sprunget over | 0 |
| Varighed | 6 sekunder |
| Beståelsesprocent | 100 % |

Genereret testresultat:

`/evidence/tests/_d877a8b39c32_2026-11-30_18_21_52.trx`

### 4. Opgavebesvarelse

#### Hvordan påvirker ændringer publicerede planer?

Annullering opdaterer afgangens status i trips-tabellen, mens omdøbning opdaterer rutens navn i routes-tabellen.

Live board beregnes på ny ved hver forespørgsel og afspejler derfor ændringerne ved næste læsning.

Publicerede planer gemmer deres egne værdier i snapshots-tabellens JSONB-kolonne og er derfor uafhængige af efterfølgende ændringer i kildetabellerne.

En ny publicering med et nyt snapshot-ID gemmer de aktuelle værdier uden at overskrive tidligere planer.

#### Hvorfor afvises booking af en annulleret afgang?

Bookingkommandoen låser den aktuelle afgang og kontrollerer dens status inden oprettelse af en booking.

En tidligere publiceret plan er historiske data og anvendes ikke som grundlag for godkendelse af en ny booking.

#### Sammenligning af lazy loading og projection

Lazy loading henter først alle ruter:

```sql
SELECT r.id, r.short_name
FROM lab07.routes AS r
ORDER BY r.id;
```

Derefter hentes alle afgange separat for hver rute:

```sql
SELECT t.id, t.scheduled_departure_utc, t.route_id, t.status
FROM lab07.trips AS t
WHERE t.route_id = @__p_0;
```

Dette skaber et N+1-problem, hvor én forespørgsel henter ruterne, og N yderligere forespørgsler henter deres afgange.

Filtrering og aggregering foretages efter materialisering af entities i applikationen.

DTO-projection genererer i stedet følgende SQL:

```sql
SELECT r.id, r.short_name, (
    SELECT count(*)::int
    FROM lab07.trips AS t
    WHERE r.id = t.route_id
      AND t.status = 'Scheduled'
      AND t.scheduled_departure_utc >= @__window_FromUtc_0
      AND t.scheduled_departure_utc < @__window_ToUtc_1
), (
    SELECT min(t0.scheduled_departure_utc)
    FROM lab07.trips AS t0
    WHERE r.id = t0.route_id
      AND t0.status = 'Scheduled'
      AND t0.scheduled_departure_utc >= @__window_FromUtc_0
      AND t0.scheduled_departure_utc < @__window_ToUtc_1
)
FROM lab07.routes AS r
ORDER BY r.id;
```

PostgreSQL foretager filtrering og aggregering gennem to korrelerede subqueries.

Begge subqueries indgår i samme SQL-forespørgsel og medfører derfor ikke yderligere databasekald fra applikationen.

Da den ydre forespørgsel tager udgangspunkt i routes-tabellen, medtages også ruter uden afgange.

COUNT returnerer 0, mens MIN returnerer null, når ingen afgange opfylder betingelserne.

#### Skalering

| Egenskab | Lazy loading | Projection |
|---|---|---|
| Antal databasekald | N + 1 | 1 |
| Databasekaldskompleksitet | O(n) | O(1) |
| Filtrering | Applikation | Database |
| Aggregering | Applikation | Database |
| Materialisering af Route og Trip | Ja | Nej |
| N+1-problem | Ja | Nej |

Ved 200 ruter og 100.000 afgange reduceres antallet af databasekald fra 201 til 1, svarende til en reduktion på 99,50 %.

Samtidig undgås materialisering af 100.200 entities.

Dette reducerer antallet af netværkskald og giver bedre forudsætninger for lavere hukommelsesforbrug og mindre dataoverførsel.

O(1) beskriver udelukkende antallet af databasekald, ikke forespørgslens samlede tidskompleksitet.

#### Opfyldelse af opgavekrav

| Krav | Status |
|---|---|
| Start med nulstilling af databasen | Opfyldt |
| Publicer en oprindelig plan | Opfyldt |
| Annuller T102 | Opfyldt |
| Omdøb R1 til City Ring | Opfyldt |
| Verificer ændrede live-værdier | Opfyldt |
| Bevar oprindelig plan | Opfyldt |
| Afvis ny booking af T102 | Opfyldt |
| Publicer ny plan med ændrede værdier | Opfyldt |
| Sammenlign ved 4 ruter og 9 afgange | Opfyldt |
| Sammenlign ved 200 ruter og 100.000 afgange | Opfyldt |
| Dokumenter udførte databasekald | Opfyldt |
| Dokumenter materialiserede entities | Opfyldt |
| Dokumenter genereret SQL | Opfyldt |
| Maksimalt to databasekald for live board | Opfyldt |
| Mindst fire selvstændige tests | Opfyldt |
| Mindst én fejl- eller samtidighedstest | Opfyldt |
| Bestå acceptance tests | Opfyldt |

### 5. Begrænsninger

- Samtidighedstesten starter to asynkrone publiceringer, men fremtvinger ikke et bestemt overlap mellem databasetransaktionerne.
- Der er ikke foretaget særskilte målinger af hukommelsesforbrug, netværkstrafik eller SQL-eksekveringstid.
- PostgreSQL skal fortsat behandle flere data, når datasættet vokser, selvom antallet af databasekald forbliver konstant.
- Bookingtesten verificerer afvisning og manglende kvittering, men kontrollerer ikke direkte antallet af bookingrækker.
- Ved det store datasæt blev diagnostiske tællere målt, men der blev ikke foretaget en særskilt sammenligning af alle returnerede DTO-værdier.