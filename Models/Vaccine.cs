using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace QuanLyPhongKhamTiemChung.Models
{
    /// <summary>
    /// Model đại diện cho thông tin vaccine
    /// </summary>
    public class Vaccine
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("TenVaccine")]
        public string TenVaccine { get; set; } = string.Empty;

        [BsonElement("NhaSanXuat")]
        public string NhaSanXuat { get; set; } = string.Empty;

        [BsonElement("SoLieu")]
        public int SoLieu { get; set; }

        [BsonElement("MoTa")]
        public string? MoTa { get; set; }

        [BsonElement("SoLuongTonKho")]
        public int SoLuongTonKho { get; set; }
    }
}
