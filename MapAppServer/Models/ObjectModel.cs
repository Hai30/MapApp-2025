using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MapAppServer.Models
{
    public class ObjectModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        public double Lat { get; set; }
        public double Lng { get; set; }
        public string Symbol { get; set; } = string.Empty;
    }
}
