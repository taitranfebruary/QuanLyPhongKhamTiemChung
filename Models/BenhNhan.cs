using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace QuanLyPhongKhamTiemChung.Models
{
    /// <summary>
    /// Model đại diện cho thông tin bệnh nhân
    /// </summary>
    public class BenhNhan
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("HoTen")]
        public string HoTen { get; set; } = string.Empty;

        [BsonElement("NgaySinh")]
        public DateTime NgaySinh { get; set; }

        [BsonElement("GioiTinh")]
        public string GioiTinh { get; set; } = string.Empty; // "Nam", "Nữ"

        [BsonElement("DiaChi")]
        public string? DiaChi { get; set; }

        [BsonElement("SoDienThoai")]
        public string? SoDienThoai { get; set; }
    }
}
