using MongoDB.Bson;

namespace PingvinApp
{
    public interface IPingvinService
    {
        Task LaggTillAsync(Pingvin p);
        Task<List<Pingvin>> HamtaAllaAsync();
        Task<Pingvin?> HamtaMedIdAsync(ObjectId id);
        Task UppdateraAsync(Pingvin p);
        Task RaderaAsync(ObjectId id);
    }
}