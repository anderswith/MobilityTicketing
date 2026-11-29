using Microsoft.EntityFrameworkCore;
using MobilityTicketing.Lecture07.Contracts;
using MobilityTicketing.Lecture07.Data;

namespace MobilityTicketing.Lecture07.Commands;

public static class BookTripCommand
{
    public static async Task<BookingResult> ExecuteAsync(
        string connection,
        string tripId,
        string requestId,
        TimeProvider clock,
        CancellationToken ct = default)
    {
        // Validerer input inden transaktionen startes.
        DatabaseSession.RequireText(tripId, nameof(tripId));
        DatabaseSession.RequireText(requestId, nameof(requestId));

        return await DatabaseSession.WriteAsync(
            connection,
            $"booking:{requestId}",
            async db =>
            {
                // Undersøger, om request ID allerede er anvendt.
                var existing = await db.Bookings
                    .SingleOrDefaultAsync(
                        b => b.RequestId == requestId, ct);

                if (existing != null)
                {
                    // Afviser genbrug af request ID til en anden afgang.
                    if (existing.TripId != tripId)
                        return new BookingResult(
                            BookingStatus.RequestConflict);

                    // Returnerer den oprindelige bookingkvittering.
                    return new BookingResult(
                        BookingStatus.AlreadyBooked,
                        new BookingReceipt(
                            existing.RequestId,
                            existing.TripId,
                            existing.BookedAtUtc));
                }

                // Låser afgangen under transaktionen.
                var trip = await DatabaseSession.LockTripAsync(
                    db, tripId, ct);

                if (trip == null)
                    return new BookingResult(
                        BookingStatus.NotFound);

                if (trip.Status != "Scheduled")
                    return new BookingResult(
                        BookingStatus.Cancelled);

                // Tilpasser kvitteringens tidspunkt til PostgreSQLs
                // mikrosekundpræcision.
                var now = clock.GetUtcNow().UtcDateTime;
                var bookedAtUtc = now.AddTicks(
                    -(now.Ticks % TimeSpan.TicksPerMicrosecond));

                // Opretter bookingkvitteringen.
                var booking = new Booking
                {
                    RequestId = requestId,
                    TripId = tripId,
                    BookedAtUtc = bookedAtUtc
                };

                db.Bookings.Add(booking);

                return new BookingResult(
                    BookingStatus.Booked,
                    new BookingReceipt(
                        booking.RequestId,
                        booking.TripId,
                        booking.BookedAtUtc));
            },
            ct);
    }
}