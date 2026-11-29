using MongoDB.Bson;
using MongoDB.Driver;

public sealed class MongoJourneyUpdate
{
    private readonly IMongoCollection<BsonDocument> collection;

    public MongoJourneyUpdate()
    {
        var client = new MongoClient(
            "mongodb://127.0.0.1:27018");

        collection = client
            .GetDatabase("mobility")
            .GetCollection<BsonDocument>("journey_search");
    }

    public async Task<UpdateResult> CancelTrip(string tripId)
    {
        var filter = new BsonDocument
        {
            { "_id", new BsonRegularExpression("^LAB05:") },
            { "departures.tripId", tripId }
        };

        var update = new BsonDocument("$set",
            new BsonDocument(
                "departures.$[trip].status", "Cancelled"));

        var options = new UpdateOptions
        {
            ArrayFilters = new[]
            {
                new BsonDocumentArrayFilterDefinition<BsonDocument>(
                    new BsonDocument("trip.tripId", tripId))
            }
        };

        return await collection.UpdateManyAsync(
            filter, update, options);
    }
}