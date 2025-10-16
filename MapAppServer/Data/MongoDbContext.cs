using MapAppServer.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace MapAppServer.Data
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IOptions<MongoDbSettings> settings)
        {
            var connectionString = settings.Value.ConnectionString;
            var databaseName = settings.Value.DatabaseName;

            if (string.IsNullOrEmpty(connectionString))
                throw new ArgumentNullException(nameof(connectionString), "MongoDB connection string is missing");

            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
        }

        public IMongoCollection<PolygonModel> Polygons =>
            _database.GetCollection<PolygonModel>("Polygons");

        public IMongoCollection<ObjectModel> Objects =>
            _database.GetCollection<ObjectModel>("Objects");
    }
}
