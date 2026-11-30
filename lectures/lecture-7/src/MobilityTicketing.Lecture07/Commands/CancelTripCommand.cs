using MobilityTicketing.Lecture07.Contracts;
using MobilityTicketing.Lecture07.Data;

namespace MobilityTicketing.Lecture07.Commands;

public static class CancelTripCommand
{
    public static async Task<CancelResult> ExecuteAsync(
        string connection,
        string tripId,
        CancellationToken ct = default)
    {
        // Validerer ID inden transaktionen startes.
        DatabaseSession.RequireText(tripId, nameof(tripId));

        return await DatabaseSession.WriteAsync(
            connection,
            $"cancel:{tripId}",
            async db =>
            {
                // Låser afgangen under transaktionen.
                var trip = await DatabaseSession.LockTripAsync(
                    db, tripId, ct);

                // Kontrollerer, om afgangen eksisterer.
                if (trip == null)
                    return CancelResult.NotFound;

                // Undgår at ændre en allerede aflyst afgang.
                if (trip.Status == "Cancelled")
                    return CancelResult.AlreadyCancelled;

                // Ændrer status uden at slette afgangen.
                trip.Status = "Cancelled";

                return CancelResult.Cancelled;
            },
            ct);
    }
}