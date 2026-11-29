using System.Text.Json.Serialization;

public record CachedSearchResult(
    [property: JsonRequired] int SchemaVersion,
    [property: JsonRequired] DateTimeOffset CachedAtUtc,
    [property: JsonRequired] List<Journey> Items);