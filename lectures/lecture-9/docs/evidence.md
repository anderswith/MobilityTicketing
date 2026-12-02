### Fremgangsmåde

Til eksperimenterne anvendte vi tre terminaler i Rider:

- Terminal 1: PowerShell til Docker Compose, nulstilling af databasen og inspektion af resultater.
- Terminal 2: PostgreSQL CLI (psql) som session A.
- Terminal 3: PostgreSQL CLI (psql) som session B.

Database session A og B blev åbnet med:

```powershell
docker compose exec postgres psql -X -U mobility -d mobility_l09 -v ON_ERROR_STOP=1 -v VERBOSITY=verbose
```

Session A blev initialiseret med:

```sql
\set trip_id T-LAST
\set request_id unsafe-A
\set passenger_id passenger-A
BEGIN ISOLATION LEVEL READ COMMITTED;
\i /lab/sql/unsafe-read.sql
```

Session B blev initialiseret med:

```sql
\set trip_id T-LAST
\set request_id unsafe-B
\set passenger_id passenger-B
BEGIN ISOLATION LEVEL READ COMMITTED;
\i /lab/sql/unsafe-read.sql
```

Begge sessioner læste tilgængeligheden, inden nogen skrev til databasen.

#### Eksperiment 1 – Unsafe write

Først i session A og derefter i session B:

```sql
\i /lab/sql/unsafe-write.sql
COMMIT;
```

Resultat: 2 bookinger og 1 reserveret plads.

#### Eksperiment 2 – Increment with CHECK

Databasen blev nulstillet, og samme læsesekvens blev gentaget
med request_id increment-A og increment-B.

Session A:

```sql
\i /lab/sql/variants/01-increment.sql
COMMIT;
```

Session B:

```sql
\i /lab/sql/variants/01-increment.sql
```

Session B blev afvist med SQLSTATE 23514 (Check Violation).

```sql
ROLLBACK;
```

Resultat: 1 booking og 1 reserveret plads.

Efter hvert eksperiment blev resultatet verificeret i PowerShell:

```powershell
docker compose exec -T postgres bash /lab/run.sh inspect
```
Databasen blev nulstillet mellem eksperimenterne i terminal 1 med:

```powershell
docker compose exec -T postgres bash /lab/run.sh reset
```



### Task 1 – Double booking

Begge sessioner læste reserved_seats = 0 inden opdatering.
Session B anvendte den forældede værdi og overskrev tælleren
med 0 + 1, selvom session A allerede havde booket pladsen.

READ COMMITTED og transaktioner forhindrer ikke automatisk
lost updates.

CHECK constrainten accepterede værdien 1, da den kun
kontrollerer tælleren og ikke antallet af bookingrækker.

Ved at anvende reserved_seats = reserved_seats + 1 blev
session B afvist med SQLSTATE 23514, da tælleren ville
overstige kapaciteten.

Hvis INSERT blev committed i en separat transaktion,
ville bookingen fortsat eksistere, selvom UPDATE fejlede.
Derfor skal begge operationer ligge i samme transaktion.

## Task 2 – Conditional update

| Experiment | Isolation level | Session order | Waiting | Error / SQLSTATE | Reserved seats | Bookings |
|---|---|---|---|---|---|---|
| A commits | READ COMMITTED | A books, B attempts, A commits, B fails | B waits for A | Trip is not available / P0001 (expected) | 1 (expected) | 1 (expected) |
| A rolls back | READ COMMITTED | A books, B attempts, A rolls back, B commits | B waits for A | None | 1 | 1 |

### Forklaring

Kapacitetskontrollen foretages direkte i UPDATE-statementet:

```sql
UPDATE lab09.trips
SET reserved_seats = reserved_seats + 1
WHERE id = p_trip_id
  AND status = 'Scheduled'
  AND reserved_seats < capacity
RETURNING id INTO v_trip_id;
```

En separat SELECT er ikke tilstrækkelig, da en anden
transaktion kan ændre kapaciteten mellem SELECT og UPDATE.

PostgreSQL anvender automatisk row-level locking ved UPDATE.
En konkurrerende transaktion skal derfor vente, indtil
den første transaktion committer eller ruller tilbage.

Ved READ COMMITTED evalueres WHERE-betingelserne igen,
når den konkurrerende transaktion kan fortsætte.

Hvis UPDATE ikke påvirker nogen rækker, kastes en exception,
og der oprettes ingen booking.

Et resultat på nul opdaterede rækker fortæller os ikke,
om afgangen er fuldt booket, aflyst eller ikke eksisterer.

Reservationen og bookingen ligger i samme transaktion,
hvilket sikrer atomicity.

Varianten er gemt i `sql/variants/02-conditional.sql`.