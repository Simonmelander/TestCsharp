using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace PingvinApp
{
    public class DatabaseConnection
    {
        private readonly IMongoDatabase _db;

        public DatabaseConnection()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            var client = new MongoClient(config["MongoDB:ConnectionString"]);
            _db = client.GetDatabase(config["MongoDB:DatabaseName"]);
        }

        public IMongoCollection<T> GetCollection<T>(string name) => _db.GetCollection<T>(name);
    }
}