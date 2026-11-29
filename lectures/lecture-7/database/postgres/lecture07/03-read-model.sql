-- Design persistent storage for published dispatch plans in lab07.
-- Include the plan identity, time window, publication time and displayed values.
-- The contract defines behavior; the table layout is your choice.


-- Gemmer publicerede planer uafhængigt af de aktuelle ruter og afgange.
CREATE TABLE lab07.snapshots
(
    snapshot_id      TEXT PRIMARY KEY,
    from_utc         TIMESTAMPTZ NOT NULL,
    to_utc           TIMESTAMPTZ NOT NULL,
    published_at_utc TIMESTAMPTZ NOT NULL,
    rows             JSONB NOT NULL,

    CONSTRAINT chk_snapshot_id
        CHECK (btrim(snapshot_id) <> ''),

    CONSTRAINT chk_snapshot_window
        CHECK (
            to_utc > from_utc
                AND to_utc - from_utc <= INTERVAL '24 hours'
),

    CONSTRAINT chk_snapshot_rows
        CHECK (jsonb_typeof(rows) = 'array')
);