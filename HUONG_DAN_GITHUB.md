# 🚀 Hướng dẫn Push dự án lên GitHub

## Phương pháp 1: Sử dụng Terminal (Nhanh nhất)

### Bước 1: Khởi tạo Git repository local

Mở Terminal tại thư mục dự án và chạy:

```bash
cd "/Users/sheownsmyheart/Desktop/TEST NET"

# Khởi tạo git repository
git init

# Thêm tất cả file vào staging
git add .

# Commit lần đầu
git commit -m "Initial commit: Ứng dụng Quản lý Phòng khám Tiêm chủng"
```

### Bước 2: Tạo repository mới trên GitHub

1. Mở trình duyệt và đăng nhập GitHub: https://github.com
2. Click nút **"+"** ở góc trên bên phải
3. Chọn **"New repository"**
4. Điền thông tin:
   - **Repository name**: `QuanLyPhongKhamTiemChung` (hoặc tên bạn muốn)
   - **Description**: `Ứng dụng Desktop .NET WinForms quản lý phòng khám tiêm chủng với MongoDB`
   - **Public** hoặc **Private** (tùy chọn)
   - ❌ **KHÔNG** tick "Add a README file" (vì đã có README.md)
   - ❌ **KHÔNG** tick "Add .gitignore" (vì đã có .gitignore)
5. Click **"Create repository"**

### Bước 3: Kết nối local repository với GitHub

GitHub sẽ hiển thị các lệnh, sao chép và chạy trong Terminal:

```bash
# Thêm remote repository (thay YOUR_USERNAME bằng username GitHub của bạn)
git remote add origin https://github.com/YOUR_USERNAME/QuanLyPhongKhamTiemChung.git

# Đổi tên branch thành main (nếu cần)
git branch -M main

# Push code lên GitHub
git push -u origin main
```

### Bước 4: Nhập thông tin đăng nhập

- GitHub sẽ yêu cầu đăng nhập
- **Quan trọng**: Từ 2021, GitHub không còn chấp nhận password, bạn cần dùng **Personal Access Token**

#### Cách tạo Personal Access Token:

1. Vào GitHub → Click avatar → **Settings**
2. Kéo xuống → Click **Developer settings**
3. Click **Personal access tokens** → **Tokens (classic)**
4. Click **Generate new token** → **Generate new token (classic)**
5. Điền:
   - **Note**: `Push code from macOS`
   - **Expiration**: 90 days (hoặc tùy chọn)
   - **Select scopes**: Tick **repo** (toàn bộ)
6. Click **Generate token**
7. **SAO CHÉP TOKEN NGAY** (chỉ hiện 1 lần!)

#### Khi push, nhập:
- **Username**: username GitHub của bạn
- **Password**: dán Personal Access Token (không phải mật khẩu)

---

## Phương pháp 2: Sử dụng GitHub Desktop (Dễ hơn)

### Bước 1: Tải GitHub Desktop

1. Tải tại: https://desktop.github.com
2. Cài đặt và đăng nhập tài khoản GitHub

### Bước 2: Add repository

1. Mở GitHub Desktop
2. **File** → **Add Local Repository**
3. Click **Choose...** → Chọn thư mục `/Users/sheownsmyheart/Desktop/TEST NET`
4. Click **Add Repository**

Nếu báo lỗi "not a git repository":
- Click **"Create a repository"** trong popup
- Điền thông tin và click **Create Repository**

### Bước 3: Commit changes

1. GitHub Desktop sẽ hiển thị tất cả file
2. Ở bên trái, nhập:
   - **Summary**: `Initial commit: Ứng dụng Quản lý Phòng khám Tiêm chủng`
   - **Description** (tùy chọn): Mô tả chi tiết
3. Click **Commit to main**

### Bước 4: Publish repository

1. Click nút **Publish repository** ở top bar
2. Điền thông tin:
   - **Name**: `QuanLyPhongKhamTiemChung`
   - **Description**: Mô tả ngắn
   - Chọn **Keep this code private** (nếu muốn private)
3. Click **Publish repository**

✅ **Xong!** Code đã được push lên GitHub!

---

## Phương pháp 3: Sử dụng VS Code (Khuyến nghị)

### Bước 1: Mở project trong VS Code

```bash
cd "/Users/sheownsmyheart/Desktop/TEST NET"
code .
```

### Bước 2: Khởi tạo Git

1. Click biểu tượng **Source Control** (bên trái - icon hình 3 nhánh)
2. Click **Initialize Repository**
3. Chọn thư mục hiện tại

### Bước 3: Commit changes

1. Trong Source Control, click **+** bên cạnh "Changes" để stage tất cả file
2. Nhập commit message: `Initial commit: Ứng dụng Quản lý Phòng khám Tiêm chủng`
3. Click nút **✓** (Commit) hoặc nhấn `Cmd+Enter`

### Bước 4: Publish to GitHub

1. Click nút **"Publish Branch"** hoặc **"Publish to GitHub"**
2. Chọn **Publish to GitHub public repository** hoặc **private**
3. Chọn tên repository: `QuanLyPhongKhamTiemChung`
4. VS Code sẽ tự động tạo repository và push code lên

✅ **Hoàn thành!**

---

## 🔄 Cập nhật code sau này

Sau khi đã push lần đầu, mỗi khi thay đổi code:

### Dùng Terminal:
```bash
# Stage tất cả thay đổi
git add .

# Commit với message mô tả
git commit -m "Mô tả thay đổi của bạn"

# Push lên GitHub
git push
```

### Dùng VS Code:
1. Vào **Source Control**
2. Stage changes (click **+**)
3. Nhập commit message
4. Click **✓** để commit
5. Click **⋯** (menu) → **Push**

### Dùng GitHub Desktop:
1. Thay đổi sẽ tự động hiện trong danh sách
2. Nhập commit message
3. Click **Commit to main**
4. Click **Push origin**

---

## 📝 File quan trọng đã có sẵn

✅ `.gitignore` - Đã tạo sẵn (loại trừ bin/, obj/, .vs/, v.v.)
✅ `README.md` - Tài liệu đầy đủ
✅ Toàn bộ source code

---

## ⚠️ Lưu ý

### Không nên commit:
- ❌ File `.csproj.user` (cấu hình cá nhân)
- ❌ Thư mục `bin/` và `obj/` (đã có trong .gitignore)
- ❌ Thư mục `.vs/` (Visual Studio settings)
- ❌ File `*.suo`, `*.user` (user settings)
- ❌ Thư mục `Logs/` (log files runtime)
- ❌ Connection string có password thật

### Nên commit:
- ✅ Tất cả file `.cs` (source code)
- ✅ File `.csproj` (project definition)
- ✅ File `App.config` (cấu hình - nhưng không có password thật)
- ✅ README.md và tài liệu
- ✅ `.gitignore`

---

## 🎯 Kết quả cuối cùng

Repository GitHub của bạn sẽ có cấu trúc:

```
QuanLyPhongKhamTiemChung/
├── README.md (hiển thị đẹp trên GitHub)
├── .gitignore
├── QuanLyPhongKhamTiemChung.csproj
├── Program.cs
├── App.config
├── Models/
├── DAL/
├── BLL/
├── GUI/
├── Utils/
└── Tài liệu/
```

---

## 🆘 Khắc phục sự cố

### Lỗi: "Authentication failed"
→ Dùng Personal Access Token thay vì password

### Lỗi: "Repository already exists"
→ Repository đã tồn tại, dùng lệnh khác:
```bash
git remote set-url origin https://github.com/YOUR_USERNAME/REPO_NAME.git
git push -u origin main
```

### Lỗi: "Updates were rejected"
→ Pull code về trước:
```bash
git pull origin main --rebase
git push origin main
```

---

## 🎉 Hoàn thành!

Sau khi push thành công:
- ✅ Code của bạn đã có trên GitHub
- ✅ Có thể clone về bất kỳ máy nào
- ✅ Có thể chia sẻ với người khác
- ✅ Có backup an toàn trên cloud

**Link repository sẽ là:**
`https://github.com/YOUR_USERNAME/QuanLyPhongKhamTiemChung`
