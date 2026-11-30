using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MobilityTicketing.Lecture07.Contracts;
using MobilityTicketing.Lecture07.Data;
using MobilityTicketing.Lecture07.Queries;

namespace MobilityTicketing.Lecture07.Commands;

public static class PublishSnapshotCommand
{
    public static async Task<PublishResult> ExecuteAsync(
        string connection,
        string snapshotId,
        TimeWindow window,
        TimeProvider clock,
        ApplicationHooks hooks,
        CancellationToken ct = default)
    {
        DatabaseSession.RequireText(snapshotId, nameof(snapshotId));
        window.Validate();

        return await DatabaseSession.WriteAsync(
            connection,
            $"snapshot:{snapshotId}",
            async db =>
            {
                // Undersøg, om planen allerede er publiceret.
                var existing = await db.Snapshots
                    .SingleOrDefaultAsync(s => s.Id == snapshotId, ct);

                if (existing != null)
                {
                    if (existing.FromUtc != window.FromUtc ||
                        existing.ToUtc != window.ToUtc)
                    {
                        throw new SnapshotConflictException(snapshotId);
                    }

                    return PublishResult.AlreadyPublished;
                }

                // Hent de aktuelle værdier inden for transaktionen.
                var rows = await ProjectedRouteOverviewQuery
                    .ExecuteAsync(db, window, ct);

                // Tilpas publiceringstidspunktet til PostgreSQLs præcision.
                var now = clock.GetUtcNow().UtcDateTime;
                var publishedAtUtc = now.AddTicks(
                    -(now.Ticks % TimeSpan.TicksPerMicrosecond));

                // Gem en uafhængig kopi af de aktuelle værdier.
                var snapshot = new Snapshot
                {
                    Id = snapshotId,
                    FromUtc = window.FromUtc,
                    ToUtc = window.ToUtc,
                    PublishedAtUtc = publishedAtUtc,
                    RowsJson = JsonSerializer.Serialize(rows)
                };

                db.Snapshots.Add(snapshot);

                return PublishResult.Published;
            },
            ct,
            beforeCommit: hooks.BeforePublishCommit);
    }
}