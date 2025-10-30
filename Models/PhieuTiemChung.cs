using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace QuanLyPhongKhamTiemChung.Models
{
    /// <summary>
    /// Model đại diện cho phiếu tiêm chủng
    /// </summary>
    public class PhieuTiemChung
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("LichHenId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string LichHenId { get; set; } = string.Empty;

        [BsonElement("NgayTiem")]
        public DateTime NgayTiem { get; set; }

        [BsonElement("TenBacSi")]
        public string TenBacSi { get; set; } = string.Empty;

        [BsonElement("SoLoVaccine")]
        public string SoLoVaccine { get; set; } = string.Empty;

        [BsonElement("GhiChu")]
        public string? GhiChu { get; set; }
    }
}
