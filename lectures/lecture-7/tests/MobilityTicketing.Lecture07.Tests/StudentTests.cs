using MobilityTicketing.Lecture07.Contracts;
using Xunit;

namespace MobilityTicketing.Lecture07.Tests;

[Trait("Category", "Student")]
public class StudentTests : Fixture
{
    [Fact]
    public async Task Published_plan_remains_unchanged_after_live_updates()
    {
        var app = App;
        var window = TimeWindow.Morning;

        // Publicer den oprindelige plan.
        var publishResult = await app.PublishSnapshotAsync(
            "morning", window);

        Assert.Equal(PublishResult.Published, publishResult);

        var originalSnapshot = await app.ReadSnapshotAsync("morning");

        AssertRows(Baseline, originalSnapshot.Routes);

        // Annuller T102 og omdøb R1.
        var cancelResult = await app.CancelTripAsync("T102");
        var renameResult = await app.RenameRouteAsync("R1", "City Ring");

        Assert.Equal(CancelResult.Cancelled, cancelResult);
        Assert.Equal(RenameResult.Renamed, renameResult);

        // Kontroller de aktuelle værdier.
        var liveRows = await app.ReadOverviewAsync(window);

        var liveRoute = Assert.Single(
            liveRows, r => r.RouteId == "R1");

        Assert.Equal(
            new RouteOverviewDto("R1", "City Ring", 1, Utc(6, 20)),
            liveRoute);

        // Kontroller, at den oprindelige plan er uændret.
        var savedSnapshot = await app.ReadSnapshotAsync("morning");

        AssertRows(Baseline, savedSnapshot.Routes);

        Assert.Equal(originalSnapshot.Window, savedSnapshot.Window);

        Assert.Equal(
            originalSnapshot.PublishedAtUtc,
            savedSnapshot.PublishedAtUtc);
    }
    [Fact]
    public async Task Booking_cancelled_trip_with_new_request_is_rejected()
    {
        var app = App;

        // Publicer en plan, mens T102 stadig er planlagt.
        var publishResult = await app.PublishSnapshotAsync(
            "morning", TimeWindow.Morning);

        Assert.Equal(PublishResult.Published, publishResult);

        // Annuller afgangen.
        var cancelResult = await app.CancelTripAsync("T102");

        Assert.Equal(CancelResult.Cancelled, cancelResult);

        // Forsøg at booke afgangen med et nyt request-ID.
        var bookingResult = await app.BookTripAsync(
            "T102", "cancelled-trip-request");

        // Kontroller, at bookingen afvises.
        Assert.Equal(BookingStatus.Cancelled, bookingResult.Status);
        Assert.Null(bookingResult.Receipt);
    }
    [Fact]
    public async Task New_snapshot_contains_updated_values()
    {
        var app = App;
        var window = TimeWindow.Morning;

        // Publicer den oprindelige plan.
        Assert.Equal(
            PublishResult.Published,
            await app.PublishSnapshotAsync("original", window));

        // Annuller afgangen og omdøb ruten.
        Assert.Equal(
            CancelResult.Cancelled,
            await app.CancelTripAsync("T102"));

        Assert.Equal(
            RenameResult.Renamed,
            await app.RenameRouteAsync("R1", "City Ring"));

        // Publicer en ny plan med de opdaterede værdier.
        Assert.Equal(
            PublishResult.Published,
            await app.PublishSnapshotAsync("updated", window));

        // Hent begge publicerede planer.
        var original = await app.ReadSnapshotAsync("original");
        var updated = await app.ReadSnapshotAsync("updated");

        // Kontroller de oprindelige værdier.
        AssertRows(Baseline, original.Routes);

        // Kontroller de opdaterede værdier.
        var updatedRoute = Assert.Single(
            updated.Routes, r => r.RouteId == "R1");

        Assert.Equal(
            new RouteOverviewDto("R1", "City Ring", 1, Utc(6, 20)),
            updatedRoute);

        // Kontroller, at den nye plan svarer til live board.
        var liveRows = await app.ReadOverviewAsync(window);

        AssertRows(liveRows, updated.Routes);

        // Begge planer skal bevare deres tidsinterval.
        Assert.Equal(window, original.Window);
        Assert.Equal(window, updated.Window);
    }
    [Fact]
    public async Task Concurrent_publications_preserve_independent_windows()
    {
        var app = App;

        // Definer to forskellige tidsintervaller.
        var morningWindow = TimeWindow.Morning;
        var laterWindow = new TimeWindow(Utc(7, 0), Utc(8, 0));

        // Start begge publiceringer uden at afvente dem individuelt.
        var morningTask = app.PublishSnapshotAsync(
            "morning", morningWindow);

        var laterTask = app.PublishSnapshotAsync(
            "later", laterWindow);

        // Afvent begge publiceringer.
        var results = await Task.WhenAll(morningTask, laterTask);

        Assert.All(results, result =>
            Assert.Equal(PublishResult.Published, result));

        // Hent begge publicerede planer.
        var morning = await app.ReadSnapshotAsync("morning");
        var later = await app.ReadSnapshotAsync("later");

        // Kontroller ID og tidsinterval.
        Assert.Equal("morning", morning.Id);
        Assert.Equal("later", later.Id);

        Assert.Equal(morningWindow, morning.Window);
        Assert.Equal(laterWindow, later.Window);

        // Kontroller morgenplanens værdier.
        AssertRows(Baseline, morning.Routes);

        // Definer de forventede værdier for den senere plan.
        var expectedLater = new RouteOverviewDto[]
        {
            new("R1", "City Loop", 1, Utc(7, 0)),
            new("R2", "Campus Line", 0, null),
            new("R3", "Airport Express", 0, null),
            new("R4", "Harbour Shuttle", 0, null)
        };

        // Kontroller den senere plans værdier.
        AssertRows(expectedLater, later.Routes);
    }
}