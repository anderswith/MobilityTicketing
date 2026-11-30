using Microsoft.EntityFrameworkCore;
using MobilityTicketing.Lecture07.Contracts;
using MobilityTicketing.Lecture07.Data;

namespace MobilityTicketing.Lecture07.Commands;

public static class RenameRouteCommand
{
    public static async Task<RenameResult> ExecuteAsync(
        string connection,
        string routeId,
        string name,
        CancellationToken ct = default)
    {
        // Validerer input inden transaktionen startes.
        DatabaseSession.RequireText(routeId, nameof(routeId));
        DatabaseSession.RequireText(name, nameof(name));

        return await DatabaseSession.WriteAsync(
            connection,
            $"rename:{routeId}",
            async db =>
            {
                // Henter den relevante rute.
                var route = await db.Routes
                    .SingleOrDefaultAsync(r => r.Id == routeId, ct);

                // Kontrollerer, om ruten eksisterer.
                if (route == null)
                    return RenameResult.NotFound;

                // Opdaterer navnet og fjerner omkringliggende mellemrum.
                route.Name = name.Trim();

                return RenameResult.Renamed;
            },
            ct);
    }
}