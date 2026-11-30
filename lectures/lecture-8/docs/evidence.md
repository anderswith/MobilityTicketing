# Query optimization notes

Use the `Execution Time` from each of the five measured plans. Sort the five values to find the median. Record the smallest and largest as the range.

| Route | Query / active index | Median ms | Range ms | Scan / filter / sort observation | Top-node shared hit / read buffers | Check passes? |
| --- | --- | ---: | --- | --- | --- | --- |
| R-7 | Baseline / primary key only | 5,436 | 5,416–5,573 | Seq Scan, 119.970 frasorterede, quicksort | 1007 / 0 | Ja |
| R-7 | Rewrite / primary key only | 5,211 | 5,083–5,982 | Seq Scan, 119.970 frasorterede, quicksort | 1007 / 0 | Ja |
| R-7 | Rewrite / route-only index | 1,198 | 1,151–1,240 | Bitmap Heap Scan, 3.299 frasorterede, quicksort | 1011 / 0 | Ja |
| R-7 | Rewrite / chosen index | 0,082 | 0,079–0,091 | Index Scan, ingen separat filtrering eller sortering | 23 / 0 | Ja |
| R-0 | Baseline / primary key only | 12,087 | 11,888–12,204 | Seq Scan, 119.017 frasorterede, top-N heapsort | 1007 / 0 | Ja |
| R-0 | Rewrite / primary key only | 5,393 | 5,135–5,428 | Seq Scan, 119.017 frasorterede, top-N heapsort | 1007 / 0 | Ja |
| R-0 | Rewrite / route-only index | 5,238 | 5,114–5,305 | Seq Scan, indekset anvendes ikke, top-N heapsort | 1007 / 0 | Ja |
| R-0 | Rewrite / chosen index | 0,086 | 0,084–0,091 | Index Scan, ingen separat filtrering eller sortering | 24 / 0 | Ja |
## Keep or remove?

| Indeks | Størrelse | Beslutning |
|---|---:|---|
| trips_pkey | 2.640 kB | Beholdes |
| idx_trips_route | 832 kB | Fjernes |
| idx_trips_scheduled_departure | 4.408 kB | Beholdes |

#### Skriveomkostninger

| Operation | Route-only index | Composite Partial Index |
|---|---|---|
| Indsættelse af planlagt afgang | Ny indeksreference | Ny indeksreference |
| Indsættelse af aflyst afgang | Ny indeksreference | Ingen indeksreference |
| Ændring af afgangstidspunkt | Indeksnøglen ændres ikke direkte | Indeksnøglen ændres |
| Aflysning af afgang | Indeksnøglen ændres ikke direkte | Afgangen ophører med at opfylde indeksbetingelsen |
| Ændring af rute | Indeksnøglen ændres | Indeksnøglen ændres |

Route-only-indekset kan potentielt tillade HOT updates ved ændring af tidspunkt eller status, hvis de øvrige betingelser er opfyldt.

Composite Partial Index kan forhindre HOT updates ved ændring af tidspunkt eller status, da disse indgår i indeksnøglen eller indeksbetingelsen.

Gamle indeksreferencer håndteres gennem PostgreSQLs MVCC og efterfølgende oprydning.

#### Beslutning

AI-anbefalingen accepteres uden ændringer.

Composite Partial Index beholdes, da det anvendes for begge ruter og eliminerer separat filtrering og sortering i de målte execution plans.

Sammenlignet med baseline reduceres median udførelsestid med 98,49 % for R-7 og 99,29 % for R-0.

Det valgte indeks er cirka 5,3 gange større end route-only-indekset, men forbedringen vurderes at retfærdiggøre det ekstra pladsforbrug og de potentielle skriveomkostninger for denne forespørgsel.

Route-only-indekset fjernes, da det ikke anvendes for R-0 og fortsat kræver filtrering og sortering for R-7.

Primary key-indekset bevares for at håndhæve entydighed og understøtte opslag på id.

Skriveomkostningerne er vurderet teoretisk og ikke målt. Beslutningen er baseret på den undersøgte departure search og kan ikke nødvendigvis generaliseres til andre forespørgsler.

### Opgave 3 – Does partitioning help both reads?

#### Test og reproduktion

Starterprojektets partitions-kommando anvendes uden ændringer af fixture eller forespørgsler:

```powershell
docker compose exec -T postgres bash /lab/run.sh partitions > docs/partitioning.txt
Get-Content docs/partitioning.txt
```

Execution plans og testresultater: [Partitioning](partitioning.txt).

#### Testresultater

Begge tabellayouts returnerer 40.889 validation events for oktober og 12 validation events for ticket 100. Sammenligningen af ticket history returnerer 0 forskelle. Alle forventede resultater er dermed verificeret.

| Forespørgsel | Layout | Execution Time (ms) | Shared hit / read buffers |
|---|---|---:|---|
| October count | Plain | 3,919 | 198 / 0 |
| October count | Monthly | 4,077 | 261 / 0 |
| Ticket history | Plain | 4,302 | 771 / 0 |
| Ticket history | Monthly | 4,381 | 766 / 0 |

#### October count

Den almindelige tabel anvender Index Only Scan gennem validations_plain_pkey. Heap Fetches er 0, da PostgreSQL kan gennemføre forespørgslen uden at hente de underliggende tabelrækker.

Den partitionerede tabel anvender Sequential Scan på validations_oct. Partition Pruning udelukker september og november, da forespørgslens tidsinterval matcher oktober-partitionens grænser.

Selvom Partition Pruning fungerer korrekt, reduceres hverken udførelsestid eller bufferforbrug i den målte plan. Den almindelige tabel har allerede et effektivt indeks til forespørgslen.

#### Ticket 100 history

Den almindelige tabel anvender Sequential Scan efterfulgt af Sort.

Den partitionerede tabel anvender Sequential Scan på alle tre partitioner. Resultaterne samles gennem Append og sorteres efter validated_utc og id.

| Partition | Scannede rækker | Frasorterede | Matches |
|---|---:|---:|---:|
| validations_sep | 39.570 | 39.566 | 4 |
| validations_oct | 40.889 | 40.886 | 3 |
| validations_nov | 39.541 | 39.536 | 5 |
| Samlet | 120.000 | 119.988 | 12 |

Partition Pruning kan ikke anvendes, da forespørgslen filtrerer på ticket_id frem for partitioneringskolonnen validated_utc.

Begge layouts scanner derfor alle 120.000 rækker.

#### Valg af partitioneringsstrategi

Månedlig partitionering vælges ikke udelukkende på baggrund af de to undersøgte forespørgsler.

October count drager fordel af Partition Pruning, men den almindelige tabel har allerede et effektivt primary key-indeks. Ticket history opnår ingen reduktion i antallet af scannede rækker.

Et indeks på (ticket_id, validated_utc, id) kunne potentielt optimere ticket history gennem både filtrering og sortering. Dette er ikke implementeret eller testet, da opgaven omhandler sammenligning af de eksisterende layouts.

Hvis operatøren regelmæssigt skal fjerne gamle måneder, bliver månedlig partitionering mere attraktiv.

En hel måned kan fjernes med DROP TABLE på den relevante partition eller frakobles med DETACH PARTITION med henblik på arkivering.

Dette undgår individuel sletning af rækker og den tilhørende oprydning af dead tuples og indeksreferencer.

Månedlig partitionering kan derfor være fordelagtig til Data Lifecycle Management, selvom den ikke giver en målbar læseforbedring i dette eksperiment.

#### Begrænsninger

Der er kun udført én registreret performance-måling pr. forespørgsel og layout. De små forskelle i udførelsestid er derfor ikke tilstrækkelige til at konkludere, at det ene layout generelt er hurtigere.

Alle execution plans viser shared hits og ingen shared reads. Resultaterne beskriver derfor adgang til cachede databaseblokke.

Sletning og frakobling af partitioner er vurderet teoretisk og ikke udført, da starterprojektets testdata skal bevares.

### Opgave 1 – Baseline

#### Test og reproduktion

```powershell
docker compose up -d --wait postgres
docker compose exec -T postgres bash /lab/run.sh reset
docker compose exec -T postgres bash /lab/run.sh run baseline R-7
docker compose exec -T postgres bash /lab/run.sh check
```

Databasen indeholder 120.008 afgange. Alle fire automatiserede tests er bestået.

| Test | Forventet | Faktisk |
|---|---:|---:|
| R-7, LIMIT 20 | 20 | 20 |
| R-7, LIMIT NULL | 38 | 38 |
| R-0, LIMIT 20 | 20 | 20 |
| R-0, LIMIT NULL | 991 | 991 |

#### Målinger

```powershell
docker compose exec -T postgres bash /lab/run.sh measure baseline R-7 > docs/baseline-r7.txt
docker compose exec -T postgres bash /lab/run.sh measure baseline R-0 > docs/baseline-r0.txt

Get-Content docs/baseline-r7.txt | Select-String "Execution Time"
Get-Content docs/baseline-r0.txt | Select-String "Execution Time"

Get-Content docs/baseline-r7.txt -TotalCount 40
Get-Content docs/baseline-r0.txt -TotalCount 40
```

Målingerne består af én warm-up og fem registrerede udførelser. Median og interval fremgår af sammenligningstabellen.

Rå målinger og execution plans:

- [Baseline R-7](baseline-r7.txt)
- [Baseline R-0](baseline-r0.txt)

#### Analyse

Begge forespørgsler anvender Sequential Scan og gennemgår samtlige 120.008 afgange.

| Egenskab | R-7 | R-0 |
|---|---:|---:|
| Gennemgåede rækker | 120.008 | 120.008 |
| Frasorterede rækker (%) | 99,968 % | 99,174 % |
| Matchende rækker | 38 | 991 |
| Returnerede rækker | 20 | 20 |
| Estimerede matchende rækker | 15 | 415 |
| Sorteringshukommelse | 27 kB | 27 kB |
| Scan shared hits | 1.001 | 1.001 |
| Scan afsluttet, første måling | 5,452 ms | 12,031 ms |
| Execution Time, første måling | 5,486 ms | 12,123 ms |

Scanningen og filtreringen udgør størstedelen af udførelsestiden. R-0 har en median udførelsestid, der er 2,22 gange så lang som R-7.

#### Valgt optimering og hypotese

Den eksisterende datobetingelse anvender tidszone- og datatypekonvertering på databasekolonnen:

```sql
(scheduled_departure_utc AT TIME ZONE 'UTC')::date
    = :'query_day'::date
```

Betingelsen skal omskrives til et halvåbent UTC-tidsinterval, hvor afgangstidspunktet sammenlignes direkte med dagens start og næste dags start.

Dette forventes at reducere arbejdet ved filtrering og gøre betingelsen sargable, så et passende indeks senere kan reducere antallet af gennemgåede rækker og bufferopslag.

Uden et passende indeks kan PostgreSQL fortsat vælge Sequential Scan.

Omskrivning og indekser måles separat, og forespørgslens resultat og rækkefølge skal bevares.

#### Begrænsninger

Målingerne er udført efter warm-up i det lokale Docker-miljø. Execution plans viser ikke tidsforbruget for hver enkelt filterbetingelse.

Ingen SQL-filer eller indekser er ændret i denne opgave.

#### Opslagstabeller
| `run.sh partitions` | Kommando | Sammenligner forespørgsler på almindelige og partitionerede tabeller. |
| `PARTITION BY RANGE` | DDL | Opdeler en tabel i partitioner baseret på værdiintervaller. |
| `PARTITION OF` | DDL | Opretter en partition tilhørende en partitioneret tabel. |
| `DROP TABLE` | DDL | Fjerner en tabel eller partition inklusive dens data. |
| `DETACH PARTITION` | DDL | Frakobler en partition fra dens overordnede tabel uden at slette data. |
| `VACUUM` | Vedligeholdelse | Gør plads fra døde rækkeversioner genanvendelig og vedligeholder blandt andet visibility map. |
| Partitioning | Begreb | Opdeling af en logisk tabel i flere fysiske partitioner. |
| Partition Pruning | Optimering | Udelukker partitioner, som ikke kan indeholde relevante rækker. |
| Partition Key | Begreb | Kolonne eller udtryk, der bestemmer, hvilken partition en række tilhører. |
| Index Only Scan | Execution plan | Henter nødvendige værdier fra indekset og kan undgå opslag i tabellen. |
| Heap Fetches | Execution plan | Antal opslag i tabellen under en Index Only Scan for at kontrollere rækkernes synlighed. |
| Aggregate | Execution plan | Beregner aggregerede resultater, eksempelvis COUNT. |
| Append | Execution plan | Samler resultater fra flere underliggende execution plan-noder. |
| Visibility Map | Begreb | Registrerer blandt andet tabelblokke, hvor alle rækker er synlige for alle transaktioner. |
| Dead Tuple | Begreb | Forældet rækkeversion, som ikke længere er nødvendig for aktive transaktioner og kan ryddes op. |
| Data Lifecycle Management | Begreb | Håndtering af datas livscyklus, herunder opbevaring, arkivering og sletning. |