using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace QuanLyPhongKhamTiemChung.Models
{
    /// <summary>
    /// Model đại diện cho thông tin lịch hẹn
    /// </summary>
    public class LichHen
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("BenhNhanId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string BenhNhanId { get; set; } = string.Empty;

        [BsonElement("VaccineId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string VaccineId { get; set; } = string.Empty;

        [BsonElement("ThoiGianHen")]
        public DateTime ThoiGianHen { get; set; }

        [BsonElement("TrangThai")]
        public string TrangThai { get; set; } = "DaDatLich"; // "DaDatLich", "DaDenKham", "DaHuy"

        // Các thuộc tính bổ sung để hiển thị
        [BsonIgnore]
        public string? TenBenhNhan { get; set; }

        [BsonIgnore]
        public string? TenVaccine { get; set; }
    }
}
