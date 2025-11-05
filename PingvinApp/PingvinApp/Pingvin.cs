using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace PingvinApp
{
    public class Pingvin
    {
        [BsonId]
        public ObjectId Id { get; set; }

        public string Namn { get; set; } = string.Empty;

        public double Vikt { get; set; }

        // NYTT: Bild som base64-sträng
        public string BildBase64 { get; set; } = string.Empty;

        public override string ToString() => $"{Namn} – {Vikt:F1} kg";
    }
}