using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AspCoreFirstApp.Models;

public class MongoDbSettings
{
    public string ConnectionString { get; set; } = "";
    public string DatabaseName { get; set; } = "";
}

public class Review
{
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    public int MovieId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public List<string> Tags { get; set; } = new();
    [BsonExtraElements] public Dictionary<string, object>? Extra { get; set; }
}