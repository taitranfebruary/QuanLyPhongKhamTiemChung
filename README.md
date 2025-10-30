# Hệ thống Quản lý Phòng khám Tiêm chủng

Ứng dụng Desktop quản lý phòng khám tiêm chủng được xây dựng bằng .NET WinForms và MongoDB.

## 📋 Mục lục

- [Tính năng](#tính-năng)
- [Công nghệ sử dụng](#công-nghệ-sử-dụng)
- [Yêu cầu hệ thống](#yêu-cầu-hệ-thống)
- [Cài đặt](#cài-đặt)
- [Cấu hình](#cấu-hình)
- [Chạy ứng dụng](#chạy-ứng-dụng)
- [Tài khoản mặc định](#tài-khoản-mặc-định)
- [Cấu trúc dự án](#cấu-trúc-dự-án)
- [Chức năng theo vai trò](#chức-năng-theo-vai-trò)

## ✨ Tính năng

### 🆕 TÍNH NĂNG MỚI (Nâng cấp toàn diện)

#### 📊 Báo cáo & Thống kê
- **Thống kê tổng quan**: Hiển thị tổng số vaccine, bệnh nhân, lịch hẹn, lượt tiêm
- **Thống kê theo tháng**: Biểu đồ số lượt tiêm theo từng tháng trong năm
- **Top 10 Vaccine**: Vaccine được sử dụng nhiều nhất
- **Cảnh báo tồn kho**: Danh sách vaccine sắp hết hàng (≤ 20)
- **Export báo cáo Excel**: Xuất tất cả báo cáo ra file Excel với nhiều sheet

#### 📁 Export dữ liệu Excel
- Export danh sách vaccine với định dạng đẹp
- Export danh sách bệnh nhân
- Export danh sách lịch hẹn
- Tự động format và style cho file Excel

#### 📋 In phiếu tiêm chủng
- In phiếu tiêm chủng đầy đủ thông tin
- Xem trước trước khi in
- Format chuẩn y tế

#### 📝 Logging System
- Ghi log tất cả hoạt động hệ thống
- Ghi log hoạt động người dùng
- Log lỗi chi tiết để debug
- Tự động tạo file log theo ngày (Logs/app-YYYY-MM-DD.log)

### Hệ thống đăng nhập và phân quyền
- Đăng nhập với tên đăng nhập và mật khẩu
- Phân quyền theo 3 vai trò: **Admin**, **Bác sĩ**, **Lễ tân**
- Mật khẩu được mã hóa bằng SHA256
- Log tất cả hoạt động đăng nhập

### Quản lý Vaccine (Admin)
- Thêm, sửa, xóa thông tin vaccine
- Tìm kiếm vaccine theo tên
- Quản lý số lượng tồn kho

### Quản lý Bệnh nhân (Lễ tân)
- Thêm, sửa, xóa hồ sơ bệnh nhân
- Tìm kiếm bệnh nhân theo tên hoặc số điện thoại
- Lưu trữ thông tin: họ tên, ngày sinh, giới tính, địa chỉ, số điện thoại

### Quản lý Lịch hẹn (Lễ tân)
- Tạo lịch hẹn tiêm chủng
- Cập nhật trạng thái lịch hẹn (Đã đặt lịch, Đã đến khám, Đã hủy)
- Lọc lịch hẹn theo ngày
- Hiển thị thông tin chi tiết bệnh nhân và vaccine

### Tiêm chủng (Bác sĩ)
- Xem danh sách lịch hẹn trong ngày
- Thực hiện tiêm chủng và ghi nhận thông tin
- Tự động cập nhật trạng thái lịch hẹn
- Tự động trừ số lượng tồn kho vaccine

## 🛠 Công nghệ sử dụng

- **Framework**: .NET 8.0 (Windows Forms)
- **Cơ sở dữ liệu**: MongoDB 
- **Thư viện**: 
  - MongoDB.Driver 2.28.0
  - System.Configuration.ConfigurationManager 8.0.0
- **Kiến trúc**: 3-Tier Architecture (GUI - BLL - DAL)
- **Pattern**: Repository Pattern

## 💻 Yêu cầu hệ thống

### Phần mềm cần thiết:
1. **Visual Studio 2022** (hoặc mới hơn) với workload:
   - .NET Desktop Development
   
2. **MongoDB Community Server** (phiên bản 4.4 trở lên)
   - Tải tại: https://www.mongodb.com/try/download/community
   
3. **.NET 8.0 SDK**
   - Tải tại: https://dotnet.microsoft.com/download/dotnet/8.0

### Hệ điều hành:
- Windows 10/11 (64-bit)

## 📦 Cài đặt

### 1. Cài đặt MongoDB

#### Trên Windows:
1. Tải MongoDB Community Server từ trang chủ
2. Chạy file cài đặt và làm theo hướng dẫn
3. Chọn "Complete" installation
4. Chọn "Run service as Network Service user"
5. Cài đặt MongoDB Compass (tùy chọn - công cụ GUI để quản lý database)

#### Khởi động MongoDB:
MongoDB sẽ tự động chạy như một Windows Service sau khi cài đặt.

Để kiểm tra MongoDB đang chạy:
```bash
# Mở Command Prompt hoặc PowerShell
mongosh
```

Nếu kết nối thành công, bạn sẽ thấy MongoDB shell.

### 2. Clone hoặc tải dự án

```bash
# Nếu dùng Git
git clone <repository-url>

# Hoặc tải file ZIP và giải nén
```

### 3. Mở dự án trong Visual Studio

1. Mở Visual Studio 2022
2. Chọn **File** → **Open** → **Project/Solution**
3. Chọn file `QuanLyPhongKhamTiemChung.csproj`
4. Visual Studio sẽ tự động restore các NuGet packages

### 4. Restore NuGet Packages (nếu cần)

Trong Visual Studio, mở **Tools** → **NuGet Package Manager** → **Package Manager Console** và chạy:

```powershell
dotnet restore
```

## ⚙ Cấu hình

### Cấu hình chuỗi kết nối MongoDB

Mở file `App.config` và chỉnh sửa chuỗi kết nối:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<configuration>
  <appSettings>
    <!-- Chuỗi kết nối MongoDB -->
    <add key="MongoDBConnectionString" value="mongodb://localhost:27017" />
    <add key="MongoDBDatabaseName" value="QuanLyPhongKhamTiemChung" />
  </appSettings>
</configuration>
```

#### Các tùy chọn cấu hình:

**Kết nối local (mặc định):**
```
mongodb://localhost:27017
```

**Kết nối với authentication:**
```
mongodb://username:password@localhost:27017
```

**Kết nối MongoDB Atlas (Cloud):**
```
mongodb+srv://username:password@cluster.mongodb.net
```

## 🚀 Chạy ứng dụng

### Trong Visual Studio:

1. Đảm bảo MongoDB đang chạy
2. Nhấn **F5** hoặc click nút **Start** để chạy ứng dụng
3. Ứng dụng sẽ tự động:
   - Kết nối đến MongoDB
   - Tạo database và collections (nếu chưa có)
   - Tạo dữ liệu mẫu (tài khoản, vaccine, bệnh nhân)

### Build ứng dụng:

```bash
# Build Debug
dotnet build

# Build Release
dotnet build -c Release

# Publish (tạo file exe độc lập)
dotnet publish -c Release -r win-x64 --self-contained
```

### 📁 Thư mục quan trọng:

Sau khi chạy ứng dụng, các thư mục sau sẽ được tự động tạo:

```
QuanLyPhongKhamTiemChung/
├── bin/               # File build
├── Logs/              # File log hệ thống (app-YYYY-MM-DD.log)
└── Exports/           # File Excel xuất ra (tự tạo khi export)
```

File thực thi sẽ nằm trong thư mục:
```
bin/Release/net8.0-windows/win-x64/publish/
```

## 🔐 Tài khoản mặc định

Sau khi chạy lần đầu, hệ thống sẽ tự động tạo 3 tài khoản mẫu:

| Tên đăng nhập | Mật khẩu | Vai trò | Mô tả |
|---------------|----------|---------|-------|
| admin | admin123 | Admin | Quản trị viên - Toàn quyền |
| bacsi | 123456 | BacSi | Bác sĩ - Thực hiện tiêm chủng |
| letan | 123456 | LeTan | Lễ tân - Quản lý bệnh nhân và lịch hẹn |

## 📁 Cấu trúc dự án

```
QuanLyPhongKhamTiemChung/
│
├── Models/                      # Lớp Model (Entity)
│   ├── NguoiDung.cs            # Model người dùng
│   ├── Vaccine.cs              # Model vaccine
│   ├── BenhNhan.cs             # Model bệnh nhân
│   ├── LichHen.cs              # Model lịch hẹn
│   └── PhieuTiemChung.cs       # Model phiếu tiêm chủng
│
├── DAL/                         # Data Access Layer (Truy cập dữ liệu)
│   ├── MongoDBContext.cs       # Quản lý kết nối MongoDB
│   ├── Repository.cs           # Repository generic
│   ├── NguoiDungRepository.cs  # Repository cho người dùng
│   ├── VaccineRepository.cs    # Repository cho vaccine
│   ├── BenhNhanRepository.cs   # Repository cho bệnh nhân
│   ├── LichHenRepository.cs    # Repository cho lịch hẹn
│   └── PhieuTiemChungRepository.cs # Repository cho phiếu tiêm
│
├── BLL/                         # Business Logic Layer (Xử lý nghiệp vụ)
│   ├── NguoiDungService.cs     # Service xử lý người dùng
│   ├── BaoCaoService.cs        # 🆕 Service báo cáo & thống kê
│   ├── VaccineService.cs       # Service xử lý vaccine
│   ├── BenhNhanService.cs      # Service xử lý bệnh nhân
│   ├── LichHenService.cs       # Service xử lý lịch hẹn
│   └── TiemChungService.cs     # Service xử lý tiêm chủng
│
├── GUI/                         # Presentation Layer (Giao diện)
│   ├── frmLogin.cs             # Form đăng nhập
│   ├── frmMain.cs              # Form chính
│   ├── frmQuanLyVaccine.cs     # Form quản lý vaccine
│   ├── frmQuanLyBenhNhan.cs    # Form quản lý bệnh nhân
│   ├── frmQuanLyLichHen.cs     # Form quản lý lịch hẹn
│   ├── frmTiemChung.cs         # Form tiêm chủng
│   └── frmBaoCao.cs            # 🆕 Form báo cáo & thống kê
│
├── Utils/                       # Các lớp tiện ích
│   ├── PasswordHelper.cs       # Hash và verify mật khẩu
│   ├── ValidationHelper.cs     # Validate dữ liệu đầu vào
│   ├── DataSeeder.cs           # Tạo dữ liệu mẫu
│   ├── LogManager.cs           # 🆕 Quản lý logging (Serilog)
│   ├── ExcelExporter.cs        # 🆕 Export Excel (ClosedXML)
│   └── PhieuTiemPrinter.cs     # 🆕 In phiếu tiêm chủng
│
├── App.config                   # File cấu hình ứng dụng
├── Program.cs                   # Entry point của ứng dụng
└── QuanLyPhongKhamTiemChung.csproj # File project
```

## 👥 Chức năng theo vai trò

### 🔴 Admin (Quản trị viên)
- ✅ Quản lý Vaccine (Thêm, Sửa, Xóa, Tìm kiếm)
- ✅ 🆕 Export danh sách Vaccine ra Excel
- ✅ Quản lý Bệnh nhân
- ✅ Quản lý Lịch hẹn
- ✅ Thực hiện Tiêm chủng
- ✅ 🆕 In phiếu tiêm chủng
- ✅ 🆕 Xem báo cáo & thống kê
- ✅ 🆕 Export tất cả báo cáo ra Excel

### 🔵 Bác sĩ (BacSi)
- ✅ Xem danh sách lịch hẹn
- ✅ Thực hiện tiêm chủng
- ✅ Ghi nhận thông tin tiêm (số lô, ghi chú)
- ✅ 🆕 In phiếu tiêm chủng
- ✅ 🆕 Xem báo cáo & thống kê

### 🟢 Lễ tân (LeTan)
- ✅ Quản lý Bệnh nhân (Thêm, Sửa, Xóa, Tìm kiếm)
- ✅ Quản lý Lịch hẹn (Tạo mới, Cập nhật, Hủy)
- ✅ 🆕 Xem báo cáo & thống kê
- ✅ Lọc và xem lịch hẹn theo ngày

## 🗄 Cấu trúc Database (MongoDB)

### Collection: NguoiDung
```json
{
  "_id": "ObjectId",
  "TenDangNhap": "string",
  "MatKhau": "string (hashed)",
  "VaiTro": "string (Admin|BacSi|LeTan)",
  "HoTen": "string"
}
```

### Collection: Vaccines
```json
{
  "_id": "ObjectId",
  "TenVaccine": "string",
  "NhaSanXuat": "string",
  "SoLieu": "int",
  "MoTa": "string",
  "SoLuongTonKho": "int"
}
```

### Collection: BenhNhans
```json
{
  "_id": "ObjectId",
  "HoTen": "string",
  "NgaySinh": "DateTime",
  "GioiTinh": "string (Nam|Nữ)",
  "DiaChi": "string",
  "SoDienThoai": "string"
}
```

### Collection: LichHens
```json
{
  "_id": "ObjectId",
  "BenhNhanId": "ObjectId",
  "VaccineId": "ObjectId",
  "ThoiGianHen": "DateTime",
  "TrangThai": "string (DaDatLich|DaDenKham|DaHuy)"
}
```

### Collection: PhieuTiemChungs
```json
{
  "_id": "ObjectId",
  "LichHenId": "ObjectId",
  "NgayTiem": "DateTime",
  "TenBacSi": "string",
  "SoLoVaccine": "string",
  "GhiChu": "string"
}
```

## 🐛 Xử lý lỗi thường gặp

### 1. Không kết nối được MongoDB
**Lỗi**: "Lỗi kết nối: A timeout occurred..."

**Giải pháp**:
- Kiểm tra MongoDB đã được cài đặt và đang chạy
- Kiểm tra chuỗi kết nối trong `App.config`
- Kiểm tra firewall không chặn port 27017

### 2. Lỗi NuGet Package
**Lỗi**: "Package 'MongoDB.Driver' is not found"

**Giải pháp**:
```powershell
dotnet restore
# hoặc
dotnet add package MongoDB.Driver --version 2.28.0
```

### 3. Lỗi .NET SDK
**Lỗi**: "The current .NET SDK does not support targeting .NET 8.0"

**Giải pháp**:
- Tải và cài đặt .NET 8.0 SDK
- Hoặc thay đổi `TargetFramework` trong file `.csproj` thành `net6.0-windows` hoặc `net48`

## 📝 Validation Rules

### Vaccine:
- ✅ Tên vaccine: Bắt buộc
- ✅ Nhà sản xuất: Bắt buộc
- ✅ Số liều: Số nguyên dương
- ✅ Số lượng tồn kho: Số nguyên không âm

### Bệnh nhân:
- ✅ Họ tên: Bắt buộc
- ✅ Ngày sinh: Bắt buộc
- ✅ Giới tính: Bắt buộc (Nam/Nữ)
- ✅ Số điện thoại: 10-11 chữ số (nếu có)

### Lịch hẹn:
- ✅ Bệnh nhân: Bắt buộc chọn
- ✅ Vaccine: Bắt buộc chọn
- ✅ Thời gian hẹn: Bắt buộc

### Tiêm chủng:
- ✅ Số lô vaccine: Bắt buộc

## 🔒 Bảo mật

- Mật khẩu được mã hóa bằng SHA256 trước khi lưu database
- Phân quyền chặt chẽ theo vai trò
- Validate dữ liệu đầu vào trước khi xử lý
- Sử dụng ErrorProvider để hiển thị lỗi validation

## 📞 Hỗ trợ

Nếu gặp vấn đề khi cài đặt hoặc sử dụng, vui lòng:
1. Kiểm tra phần "Xử lý lỗi thường gặp"
2. Đảm bảo đã cài đặt đầy đủ các yêu cầu hệ thống
3. Kiểm tra MongoDB đang chạy và chuỗi kết nối đúng

## 📄 License

Dự án này được tạo ra cho mục đích học tập và nghiên cứu.

---

**Developed with ❤️ using .NET WinForms & MongoDB**
