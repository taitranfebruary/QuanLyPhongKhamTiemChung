using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace QuanLyPhongKhamTiemChung.Models
{
    /// <summary>
    /// Model đại diện cho thông tin người dùng
    /// </summary>
    public class NguoiDung
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("TenDangNhap")]
        public string TenDangNhap { get; set; } = string.Empty;

        [BsonElement("MatKhau")]
        public string MatKhau { get; set; } = string.Empty;

        [BsonElement("VaiTro")]
        public string VaiTro { get; set; } = string.Empty; // "Admin", "BacSi", "LeTan"

        [BsonElement("HoTen")]
        public string? HoTen { get; set; }
    }
}
