using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MapAppServer.Models
{
    public class PolygonModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("type")]
        public string Type { get; set; } = "Polygon";

        [BsonElement("coordinates")]
        public List<List<List<double>>> Coordinates { get; set; } = new();
    }
}
