# 🚀 HƯỚNG DẪN CHUYỂN DỰ ÁN SANG WINDOWS

## 📦 Bước 1: Chuyển dự án sang Windows

### Cách 1: Sử dụng USB/External Drive
```bash
# Trên macOS - Nén toàn bộ thư mục
cd ~/Desktop
zip -r "QuanLyPhongKham.zip" "TEST NET"

# Copy file zip sang Windows và giải nén
```

### Cách 2: Sử dụng Git (Khuyến nghị)
```bash
# Trên macOS - Tạo repository
cd "/Users/sheownsmyheart/Desktop/TEST NET"
git init
git add .
git commit -m "Initial commit - Vaccine Clinic Management System"

# Push lên GitHub/GitLab
git remote add origin <your-repo-url>
git push -u origin main

# Trên Windows - Clone về
git clone <your-repo-url>
```

### Cách 3: Sử dụng Cloud Storage
- Upload thư mục "TEST NET" lên Google Drive / OneDrive / Dropbox
- Tải về trên máy Windows

---

## 💻 Bước 2: Cài đặt phần mềm trên Windows

### 1. Visual Studio 2022 Community (FREE)
📥 Tải tại: https://visualstudio.microsoft.com/downloads/

**Workloads cần cài:**
- ✅ .NET desktop development
- ✅ ASP.NET and web development (tùy chọn)

**Thời gian cài đặt:** ~20-30 phút

---

### 2. MongoDB Community Server
📥 Tải tại: https://www.mongodb.com/try/download/community

**Các bước cài đặt:**
1. Chọn phiên bản Windows
2. Download MSI installer
3. Chạy installer và chọn "Complete"
4. ✅ Check "Install MongoDB as a Service"
5. ✅ Check "Install MongoDB Compass" (GUI tool - khuyến nghị)

**Kiểm tra MongoDB đã chạy:**
```cmd
# Mở Command Prompt
mongosh

# Nếu kết nối thành công, gõ:
show dbs
exit
```

---

## �� Bước 3: Chạy dự án

### Mở dự án trong Visual Studio
1. Mở Visual Studio 2022
2. Click "Open a project or solution"
3. Chọn file `QuanLyPhongKhamTiemChung.csproj`
4. Đợi Visual Studio restore NuGet packages (~1-2 phút)

### Build và chạy
1. Nhấn **F5** hoặc click nút ▶️ "Start"
2. Lần chạy đầu tiên sẽ:
   - Kết nối MongoDB
   - Tạo database `QuanLyPhongKhamTiemChung`
   - Tạo 5 collections
   - Seed dữ liệu mẫu (3 users, 5 vaccines, 4 patients)
3. Form đăng nhập sẽ hiện ra

---

## 🔐 Bước 4: Đăng nhập

### Tài khoản mặc định:

| Vai trò | Username | Password | Quyền |
|---------|----------|----------|-------|
| 👨‍💼 Admin | `admin` | `admin123` | Toàn quyền |
| 👨‍⚕️ Bác sĩ | `bacsi` | `123456` | Tiêm chủng |
| 👔 Lễ tân | `letan` | `123456` | Quản lý BN & lịch hẹn |

---

## 🐛 Xử lý lỗi thường gặp

### Lỗi: "MongoDB connection timeout"
**Nguyên nhân:** MongoDB chưa chạy

**Giải pháp:**
```cmd
# Mở Services (Win + R -> services.msc)
# Tìm "MongoDB Server" và Start service

# Hoặc dùng Command Prompt (Run as Administrator):
net start MongoDB
```

---

### Lỗi: "Package 'MongoDB.Driver' not found"
**Giải pháp:**
```cmd
# Trong Visual Studio Package Manager Console:
dotnet restore

# Hoặc:
Install-Package MongoDB.Driver -Version 2.28.0
```

---

### Lỗi: "TargetFramework 'net8.0-windows' not found"
**Nguyên nhân:** Chưa cài .NET 8.0 SDK

**Giải pháp:**
1. Tải .NET 8.0 SDK: https://dotnet.microsoft.com/download/dotnet/8.0
2. Cài đặt
3. Restart Visual Studio

---

## 📊 Kiểm tra dữ liệu trong MongoDB

### Sử dụng MongoDB Compass (GUI)
1. Mở MongoDB Compass
2. Connect to: `mongodb://localhost:27017`
3. Chọn database: `QuanLyPhongKhamTiemChung`
4. Xem các collections:
   - NguoiDung (3 users)
   - Vaccines (5 vaccines)
   - BenhNhans (4 patients)
   - LichHens (empty - tạo qua app)
   - PhieuTiemChungs (empty - tạo qua app)

### Sử dụng mongosh (Terminal)
```javascript
// Kết nối
mongosh

// Chọn database
use QuanLyPhongKhamTiemChung

// Xem các collections
show collections

// Xem users
db.NguoiDung.find().pretty()

// Xem vaccines
db.Vaccines.find().pretty()

// Đếm số lượng
db.BenhNhans.countDocuments()
```

---

## ✅ Checklist trước khi chạy

- [ ] Visual Studio 2022 đã cài đặt
- [ ] MongoDB đã cài và đang chạy (check service)
- [ ] Đã mở project trong Visual Studio
- [ ] NuGet packages đã restore
- [ ] File App.config có chuỗi kết nối đúng
- [ ] Build thành công (Ctrl + Shift + B)

---

## 📱 Demo các chức năng

### 1. Đăng nhập với Admin
- Test: Xem tất cả menu (Vaccine, Bệnh nhân, Lịch hẹn, Tiêm chủng)

### 2. Quản lý Vaccine
- Thêm vaccine mới
- Tìm kiếm vaccine
- Cập nhật số lượng tồn kho

### 3. Quản lý Bệnh nhân (Đăng xuất -> Login lại với `letan`)
- Thêm bệnh nhân mới
- Validation số điện thoại
- Tìm kiếm bệnh nhân

### 4. Tạo Lịch hẹn
- Chọn bệnh nhân từ ComboBox
- Chọn vaccine
- Chọn thời gian hẹn
- Lưu lịch hẹn

### 5. Tiêm chủng (Đăng xuất -> Login với `bacsi`)
- Xem lịch hẹn hôm nay
- Chọn lịch hẹn -> "Thực hiện tiêm"
- Nhập số lô vaccine
- Kiểm tra:
  - Trạng thái lịch hẹn -> "DaDenKham"
  - Tồn kho vaccine giảm 1
  - Phiếu tiêm được tạo

---

## 🎯 Mục tiêu hoàn thành

Sau khi chạy thành công:
✅ Ứng dụng hoạt động mượt mà
✅ Đăng nhập và phân quyền đúng
✅ CRUD operations hoạt động
✅ Dữ liệu lưu vào MongoDB
✅ Validation hoạt động
✅ Workflow tiêm chủng hoàn chỉnh

---

**🎉 Chúc bạn thành công!**

Nếu gặp vấn đề, check lại file `README.md` trong dự án.
