using Microsoft.EntityFrameworkCore;
using MobilityTicketing.Lecture07.Contracts;
using MobilityTicketing.Lecture07.Data;

namespace MobilityTicketing.Lecture07.Queries;

public static class ProjectedRouteOverviewQuery
{
    public static async Task<List<RouteOverviewDto>> ExecuteAsync(
        LectureDbContext db,
        TimeWindow window,
        CancellationToken ct = default)
    {
        // Validerer tidsintervallet inden databaseforespørgslen.
        window.Validate();

        // Projicerer direkte fra databasen til DTO'er.
        return await db.Routes
            .OrderBy(route => route.Id)
            .Select(route => new RouteOverviewDto(
                route.Id,
                route.Name,

                // Tæller planlagte afgange inden for tidsintervallet.
                route.Trips.Count(trip =>
                    trip.Status == "Scheduled" &&
                    trip.DepartureUtc >= window.FromUtc &&
                    trip.DepartureUtc < window.ToUtc),

                // Finder den tidligste planlagte afgang.
                route.Trips
                    .Where(trip =>
                        trip.Status == "Scheduled" &&
                        trip.DepartureUtc >= window.FromUtc &&
                        trip.DepartureUtc < window.ToUtc)
                    .Min(trip => (DateTime?)trip.DepartureUtc)
            ))
            .ToListAsync(ct);
    }
}