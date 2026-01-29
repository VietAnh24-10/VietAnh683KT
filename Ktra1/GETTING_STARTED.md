# 🚀 HƯỚNG DẪN CHẠY DPS SYSTEM

## 📦 Yêu cầu
- Visual Studio 2022+ (hoặc VS Code + CLI)
- .NET 10.0 SDK
- SQL Server LocalDB (hoặc SQL Server Express)

## 🔧 Bước 1: Mở Project

1. Mở Visual Studio
2. File → Open → Chọn folder `Ktra1`
3. Chọn file `Ktra1.csproj`

## 📊 Bước 2: Tạo Database

### Cách 1: Package Manager Console (Recommended)
```powershell
# Mở Package Manager Console (Tools → NuGet Package Manager → Package Manager Console)
# Chạy lệnh:
Add-Migration InitialCreate
Update-Database
```

### Cách 2: .NET CLI
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

**✅ Kết quả**: Database `DPS_Database` được tạo với 3 bảng:
- `683_Members` (5 dòng dữ liệu mẫu)
- `683_Deadlines` (3 dòng dữ liệu mẫu)
- `683_Assignments` (trống)

## ▶️ Bước 3: Chạy Ứng dụng

### Cách 1: Visual Studio
- Nhấn `F5` (Debug) hoặc `Ctrl+F5` (No Debug)
- Browser tự động mở http://localhost:5000

### Cách 2: CLI
```bash
cd c:\Users\vieta\Downloads\ktra1\Ktra1
dotnet run
```

## 🌐 Bước 4: Truy cập Ứng dụng

- **URL**: http://localhost:5000 (hoặc https://localhost:5001)
- **Trang chủ**: Tự động redirect đến `/Deadlines/Index`

## 📋 Các Trang Chính

| URL | Chức năng |
|-----|----------|
| `/Deadlines` | Danh sách Deadline + Create/Edit/Delete |
| `/Deadlines/Details/1` | Chi tiết Deadline + Quản lý gán người |
| `/Members` | Danh sách Thành viên |
| `/Statistics` | Thống kê Top 3 + Dashboard |

## 🧪 Test Chức Năng

### Test 1: Tạo Deadline Complexity = 5 (Auto-assign)
1. Vào `/Deadlines`
2. Nhấp "➕ Thêm Deadline mới"
3. Nhập:
   - TaskName: "Test gánh team"
   - DueDate: Ngày mai
   - Complexity: **5** (Khóc thét)
4. Nhấp "Tạo Deadline"
5. **Kết quả**: Tự động gán cho "Lê Hoàng C" (PanicLevel < 30, ít task nhất)

### Test 2: Test Validation DueDate
1. Vào `/Deadlines/Create`
2. Chọn DueDate là **ngày hôm qua**
3. Nhấp "Tạo Deadline"
4. **Kết quả**: Error: "Đừng sống trong quá khứ nữa, hãy chọn ngày tương lai!"

### Test 3: Xem Countdown
1. Vào `/Deadlines`
2. Nhìn cột "Thời gian còn lại"
3. Deadline có dòng màu đỏ (< 24h) sẽ hiển thị "Còn..."
4. Deadline trễ sẽ rung chuyển (shake animation)

### Test 4: Xem Thống kê
1. Vào `/Statistics`
2. Xem "Top 3 Gánh team" và "Top 3 Bom mìn"
3. Xem dashboard tổng thống kê

### Test 5: Quản lý gán người
1. Vào `/Deadlines/Details/1`
2. Kéo xuống "Quản lý Phân công"
3. Chọn thành viên từ dropdown
4. Nhấp "Gán thành viên"
5. Có thể thay đổi status (Chưa làm/Đang làm/Đã nộp/Bỏ cuộc)

## 🔍 Kiểm tra Footer

- Trên mỗi trang, cuộn xuống dưới cùng
- **Phải thấy**: "Hệ thống DPS phát triển bởi **Đặng Việt Anh** - MSSV: **1871020683** - ⏱️ Thời gian server: [Giờ]"
- Thời gian cập nhật tự động mỗi giây

## 🐛 Troubleshooting

### Lỗi: "Connection string 'DefaultConnection' not found"
**Giải pháp**: Kiểm tra `appsettings.json` có ConnectionString không
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=DANGVIETANH;Database=PCM_Kiemtra2;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

### Lỗi: "Database does not exist"
**Giải pháp**: Chạy lại migration
```powershell
Update-Database -Force
```

### Lỗi: "EF Core packages not found"
**Giải pháp**: Restore NuGet packages
```bash
dotnet restore
```

### Port 5000/5001 đang được sử dụng
**Giải pháp**: Sửa `Properties/launchSettings.json`
```json
"applicationUrl": "http://localhost:5002;https://localhost:5003"
```

## 📝 Dữ Liệu Mẫu

Hệ thống tự động tạo dữ liệu mẫu:

**Thành viên** (5 người):
- Đặng Việt Anh (PanicLevel: 15) - Leader
- Nguyễn Văn A (PanicLevel: 85) - Member
- Trần Thị B (PanicLevel: 45) - Member
- Lê Hoàng C (PanicLevel: 25) - Member
- Phạm Minh D (PanicLevel: 60) - Member

**Deadline** (3 cái):
1. Fix bug login (Complexity: 3, DueDate: +5 ngày)
2. Thiết kế Database (Complexity: 4, DueDate: +1 ngày)
3. Tái cấu trúc API (Complexity: 5, DueDate: +20 giờ)
   - → Tự động gán cho **Lê Hoàng C**

## 🎯 Các Chức Năng Cần Test

- [ ] CRUD Deadline (Create/Read/Update/Delete)
- [ ] CRUD Members
- [ ] Auto-assign với Complexity = 5
- [ ] Validation DueDate (< Now)
- [ ] Validation Complexity (1-5)
- [ ] Countdown timer cập nhật
- [ ] CSS animation shake (deadline trễ)
- [ ] Màu nền đỏ (< 24h)
- [ ] Top 3 Gánh team
- [ ] Top 3 Bom mìn
- [ ] Footer hiển thị đúng
- [ ] Server time cập nhật

## ✅ Khi Nộp Bài

- [ ] Database được tạo (3 bảng 683_*)
- [ ] Toàn bộ CRUD hoạt động
- [ ] SuggestHero auto-assign với Complexity = 5
- [ ] UI màu/rung/countdown hoạt động
- [ ] Thống kê hiển thị đúng
- [ ] Footer có tên + MSSV + giờ
- [ ] Không có lỗi trong Console
- [ ] Code không copy-paste mà tự viết

---

**Happy Coding! 🎉**

Nếu có vấn đề, kiểm tra README.md hoặc IMPLEMENTATION_CHECKLIST.md
