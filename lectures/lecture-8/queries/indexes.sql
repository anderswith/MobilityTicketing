-- Write your experimental DROP INDEX and CREATE INDEX statements here.
-- Test one candidate at a time. Drop only indexes you created for this experiment.
-- The primary-key index is part of the starting schema and must stay.

-- Eksperiment 1: Indeks på route_id.
DROP INDEX IF EXISTS lab08.idx_trips_route;

-- Gør scriptet muligt at køre gentagne gange.
DROP INDEX IF EXISTS lab08.idx_trips_scheduled_departure;

-- Composite Partial Index til søgning efter planlagte afgange.
CREATE INDEX idx_trips_scheduled_departure
    ON lab08.trips (route_id, scheduled_departure_utc, id)
    WHERE status = 'Scheduled';