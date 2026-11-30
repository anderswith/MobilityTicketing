# Design decision

## Designskitse

```mermaid
flowchart TD
    A[Live board query] --> B[DTO Projection]
    B --> C[(Routes)]
    B --> D[(Trips)]

    E[Booking command] --> F[BEGIN TRANSACTION]
    F --> G[Kontroller booking request]
    G --> H[Lås og kontroller afgang]
    H --> I[Opret booking]
    I --> J[COMMIT]

    G --> K[(Bookings)]
    H --> D
    I --> K

    L[Publication command] --> M[BEGIN TRANSACTION]
    M --> N[Kontroller snapshot ID]
    N --> O[Hent aktuelle afgangsdata]
    O --> P[Gem snapshot som JSONB]
    P --> Q[COMMIT]

    O --> C
    O --> D
    P --> R[(Published plans)]

    S[Published plan query] --> R

    T[Cancellation command] --> D
    U[Rename command] --> C
```

## Sammenligning af designs

Det første design anvender Route- og Trip-entiteter til at opbygge
afgangstavlen. Dette medfører materialisering af mange entiteter og
flere databasekald. Publicerede planer, der alene refererer til aktuelle
data, risikerer desuden at ændre indhold efter publicering.

Det valgte design adskiller læse- og skriveoperationer. Live board
anvender DTO-projektion, så de nødvendige oplysninger hentes gennem
ét databasekald uden materialisering af Route- og Trip-entiteter.

Ved aflysning opdateres afgangens status i Trips. Ved omdøbning
opdateres ruten i Routes. Ændringerne bliver synlige på den aktuelle
afgangstavle.

Publicerede planer gemmes som selvstændige JSONB-snapshots med
de oprindelige værdier. Efterfølgende ændringer påvirker derfor
ikke tidligere publicerede planer.

Booking udføres inden for én transaktion, hvor bookingforespørgslen
kontrolleres, afgangen låses, og bookingen oprettes. Dette beskytter
mod samtidige bookinger og gentagne forespørgsler.

Publicering udføres ligeledes inden for én transaktion, hvor snapshot-ID
kontrolleres, aktuelle data hentes, og det færdige snapshot gemmes.

Designet reducerer læseomkostningerne og bevarer historiske planer,
men kræver ekstra lagerplads til snapshots.