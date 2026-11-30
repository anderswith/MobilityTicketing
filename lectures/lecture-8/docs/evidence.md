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

## Partitioning

| Read | Plain-table plan | Partitions actually accessed | Same result? |
| --- | --- | --- | --- |
| October count | | | |
| Ticket 100 history | | | |

Would you choose monthly partitions for reporting, ticket support, or monthly retention? Refer to the plans.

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


