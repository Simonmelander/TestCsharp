using MongoDB.Bson;
using MongoDB.Driver;

namespace PingvinApp
{
    public class PingvinService
    {
        private readonly DatabaseConnection _db = new();

        public async Task LaggTillAsync(Pingvin p)
        {
            if (string.IsNullOrWhiteSpace(p.Namn) || p.Vikt <= 0)
                throw new ArgumentException("Ogiltig pingvin");

            await _db.GetCollection<Pingvin>("Pingviner").InsertOneAsync(p);
        }

        public async Task<List<Pingvin>> HamtaAllaAsync()
        {
            var filter = Builders<Pingvin>.Filter.Empty; // _ => true
            return await _db.GetCollection<Pingvin>("Pingviner").Find(filter).ToListAsync();
        }

        public async Task<Pingvin?> HamtaMedIdAsync(ObjectId id)
        {
            var filter = Builders<Pingvin>.Filter.Eq(x => x.Id, id);
            return await _db.GetCollection<Pingvin>("Pingviner").Find(filter).FirstOrDefaultAsync();
        }

        public async Task UppdateraAsync(Pingvin p)
        {
            var filter = Builders<Pingvin>.Filter.Eq(x => x.Id, p.Id);
            await _db.GetCollection<Pingvin>("Pingviner").ReplaceOneAsync(filter, p);
        }

        public async Task RaderaAsync(ObjectId id)
        {
            var filter = Builders<Pingvin>.Filter.Eq(x => x.Id, id);
            await _db.GetCollection<Pingvin>("Pingviner").DeleteOneAsync(filter);
        }
    }
}