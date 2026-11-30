# Results

| Data size | Read | Executed commands | Route entities | Trip entities | SQL log |
| --- | --- | ---: | ---: | ---: | --- |
| 4 routes / 9 trips | Baseline | 5 | 4 | 9 | [SQL](logs/20261130T1819041908982Z-baseline-59fc0f20.sql) |
| 4 routes / 9 trips | Live board | 1 | 0 | 0 | [SQL](logs/20261130T1819189197861Z-live-6b6435aa.sql) |
| 200 routes / 100,000 trips | Baseline | 201 | 200 | 100000 | [SQL](logs/20261130T1820516864539Z-baseline-fe2a13de.sql) |
| 200 routes / 100,000 trips | Live board | 1 | 0 | 0 | [SQL](logs/20261130T1820577582483Z-live-0a99afc2.sql) |

## Verifikation af ændringer og snapshots

| Scenarie | Forventet resultat | Resultat |
| --- | --- | --- |
| Cancellation | T102 ændres til Cancelled | Bestået |
| Rename | R1 omdøbes til City Ring | Bestået |
| Rejected booking | Ny booking af T102 afvises efter aflysning | Bestået |
| Unchanged snapshot | Tidligere publiceret snapshot forbliver uændret | Bestået |
| New snapshot | Nyt snapshot indeholder de opdaterede værdier | Bestået |
| Concurrent publications | Samtidige publiceringer bevarer deres individuelle tidsintervaller | Bestået |

### Testresultater

- Beståede tests: 51
- Fejlede tests: 0
- Sprungne tests: 0

[Testimplementering – StudentTests.cs](../../../tests/MobilityTicketing.Lecture07.Tests/StudentTests.cs)
[Afsluttende testresultater – 51 beståede tests](tests/_d877a8b39c32_2026-11-30_18_21_52.trx)

### Måleresultater

- [Small baseline](logs/20261130T1819041908982Z-baseline-59fc0f20.json)
- [Small live board](logs/20261130T1819189197861Z-live-6b6435aa.json)
- [Large baseline](logs/20261130T1820516864539Z-baseline-fe2a13de.json)
- [Large live board](logs/20261130T1820577582483Z-live-0a99afc2.json)

### Design

[Designbeskrivelse og designskitse](../../design.md)