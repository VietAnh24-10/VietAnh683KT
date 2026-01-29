# 🚀 Hướng dẫn Chạy Hệ thống DPS (Deadline Phobia System)

## 📋 Mục lục
1. [Yêu cầu hệ thống](#yêu-cầu-hệ-thống)
2. [Cấu trúc dự án](#cấu-trúc-dự-án)
3. [Hướng dẫn cài đặt](#hướng-dẫn-cài-đặt)
4. [Chạy ứng dụng](#chạy-ứng-dụng)
5. [Các tính năng](#các-tính-năng)
6. [Database](#database)
7. [Troubleshooting](#troubleshooting)

---

## ✅ Yêu cầu hệ thống

- **OS:** Windows 10/11 (hoặc Linux/macOS với .NET)
- **.NET:** .NET 10.0 SDK hoặc cao hơn
- **SQL Server:** SQL Server 2019 hoặc LocalDB
- **IDE:** Visual Studio Code hoặc Visual Studio 2022

---

## 📁 Cấu trúc dự án

```
Ktra1/
├── Controllers/           # Xử lý request
│   ├── HomeController.cs
│   ├── DeadlinesController.cs
│   ├── MembersController.cs
│   └── StatisticsController.cs
├── Models/               # Entity & ViewModel
│   ├── Member.cs
│   ├── Deadline.cs
│   ├── Assignment.cs
│   └── StatisticsViewModel.cs
├── Services/             # Business Logic
│   ├── DeadlineService.cs
│   ├── MemberService.cs
│   └── AssignmentService.cs
├── Data/
│   └── DpsDbContext.cs  # Entity Framework Context
├── Views/                # Razor Views
│   ├── Home/
│   ├── Deadlines/
│   ├── Members/
│   ├── Statistics/
│   └── Shared/
├── Properties/
│   └── launchSettings.json
├── appsettings.json      # Database Connection
├── Program.cs            # Startup Configuration
└── Ktra1.csproj         # Project File
```

---

## 🔧 Hướng dẫn cài đặt

### Bước 1: Kiểm tra .NET SDK

```bash
dotnet --version
```

Nếu chưa cài, download tại: https://dotnet.microsoft.com/download

### Bước 2: Clone hoặc tải dự án

```bash
cd c:\Users\vieta\Downloads\ktra1\Ktra1
```

### Bước 3: Restore Packages

```bash
dotnet restore
```

### Bước 4: Kiểm tra Connection String

Mở file `appsettings.json` và kiểm tra:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=DANGVIETANH;Database=ktra1;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=true;"
  }
}
```

**Lưu ý:** Thay `DANGVIETANH` bằng tên server SQL của bạn (hoặc `(localdb)\mssqllocaldb` cho LocalDB)

### Bước 5: Tạo Database (Migrations)

```bash
dotnet ef database update
```

Lệnh này sẽ:
- Tạo database `ktra1`
- Tạo các bảng: `683_Members`, `683_Deadlines`, `683_Assignments`
- Insert dữ liệu mẫu

---

## ▶️ Chạy ứng dụng

### Cách 1: Sử dụng Command Line

```bash
cd c:\Users\vieta\Downloads\ktra1\Ktra1
dotnet run
```

Khi thấy:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5203
```

Mở trình duyệt và truy cập: **http://localhost:5203**

### Cách 2: Sử dụng Visual Studio Code

1. Mở folder project
2. Nhấn `Ctrl + Shift + D` (Debug View)
3. Click "Run" hoặc `F5`

### Cách 3: Sử dụng Visual Studio 2022

1. Mở solution file (nếu có)
2. Nhấn `F5` để start debugging

---

## ✨ Các tính năng

### 1. 📋 Quản lý Deadline
**Route:** `/Deadlines`

- **CRUD Operations:**
  - ➕ Thêm deadline mới
  - ✏️ Chỉnh sửa deadline
  - 🗑️ Xóa deadline
  - 👁️ Xem chi tiết

- **Validation:**
  - Tên công việc: Bắt buộc, max 200 ký tự
  - Hạn chót: Không được nhỏ hơn hôm nay
    - Lỗi: "Đừng sống trong quá khứ nữa, hãy chọn ngày tương lai!"
  - Độ phức tạp: 1-5 (bắt buộc)

- **UI Effects:**
  - Deadline sắp đến (< 24h): Nền đỏ nhạt
  - Deadline trễ: Rung liên tục (CSS animation)
  - Hiển thị countdown: "Còn 2 ngày 3 giờ"

### 2. 👥 Quản lý Thành viên
**Route:** `/Members`

- **CRUD Operations:**
  - Xem danh sách thành viên
  - Thêm thành viên mới
  - Chỉnh sửa thông tin
  - Xóa thành viên

- **Thông tin:**
  - Họ tên (bắt buộc)
  - Email (bắt buộc)
  - Mức độ hoảng loạn: 1-100 (progressbar)
  - Vai trò: Leader hoặc Member

### 3. 🎯 Triệu hồi Team Gánh
**Logic:** `SuggestHeroAsync()` trong `DeadlineService`

**Khi tạo Deadline với Complexity = 5:**
1. Tìm những thành viên có **PanicLevel < 30** (còn bình tĩnh)
2. Chọn người có **ít task nhất**
3. **Tự động gán** vào bảng Assignments

**Code:**
```csharp
public async Task<Assignment> SuggestHeroAsync(int deadlineId)
{
    // Tìm thành viên bình tĩnh
    var calmMembers = await _context.Members
        .Where(m => m.PanicLevel < 30)
        .ToListAsync();
    
    // Chọn người ít task nhất
    var memberWithLeastTasks = calmMembers
        .AsEnumerable()
        .OrderBy(m => _context.Assignments
            .Count(a => a.MemberId == m.Id && a.Status != 3))
        .FirstOrDefault();
    
    // Gán tự động
    var assignment = new Assignment { ... };
    await _context.SaveChangesAsync();
    
    return assignment;
}
```

### 4. 📊 Báo cáo & Thống kê
**Route:** `/Statistics`

Hiển thị:
- 📈 Tổng số deadline
- ⏰ Deadline đã trễ
- 🚨 Deadline sắp đến (< 24h)
- ⏳ Deadline còn thời gian

**Top 3 Thành viên:**
- 🏆 **Gánh team:** Hoàn thành nhiều task nhất
- 💣 **Bom mìn:** Bỏ cuộc nhiều nhất

### 5. 🎨 Giao diện
- 🌙 Dark navbar với logo DPS
- 📱 Responsive design (Bootstrap 5)
- 🔄 Real-time countdown timer
- ⚡ Fast navigation

### 6. 📌 Footer
**Tất cả trang:**
```
Hệ thống DPS phát triển bởi Đặng Việt Anh - MSSV: 1871020683
⏱️ Thời gian server: [cập nhật real-time]
```

---

## 🗄️ Database

### Tên Database: `ktra1`

### Bảng 1: `683_Members`
```sql
CREATE TABLE [683_Members] (
    [Id] int PRIMARY KEY IDENTITY,
    [FullName] nvarchar(100) NOT NULL,
    [Email] nvarchar(100) NOT NULL,
    [PanicLevel] int NOT NULL, -- 1-100
    [Role] nvarchar(50) NOT NULL -- "Leader" hoặc "Member"
);
```

**Seed Data (5 thành viên):**
- Đặng Việt Anh (Leader, PanicLevel: 15)
- Nguyễn Văn A (Member, PanicLevel: 85)
- Trần Thị B (Member, PanicLevel: 45)
- Lê Hoàng C (Member, PanicLevel: 25)
- Phạm Minh D (Member, PanicLevel: 60)

### Bảng 2: `683_Deadlines`
```sql
CREATE TABLE [683_Deadlines] (
    [Id] int PRIMARY KEY IDENTITY,
    [TaskName] nvarchar(200) NOT NULL,
    [Description] nvarchar(max),
    [DueDate] datetime2 NOT NULL,
    [Complexity] int NOT NULL, -- 1-5
    [CreatedDate] datetime2 NOT NULL
);
```

**Seed Data (3 deadline):**
- Fix bug login (Complexity: 3, Hạn: 5 ngày)
- Thiết kế Database (Complexity: 4, Hạn: 2 ngày)
- Tái cấu trúc API (Complexity: 5, Hạn: 20 giờ)

### Bảng 3: `683_Assignments`
```sql
CREATE TABLE [683_Assignments] (
    [Id] int PRIMARY KEY IDENTITY,
    [MemberId] int NOT NULL FOREIGN KEY,
    [DeadlineId] int NOT NULL FOREIGN KEY,
    [Status] int NOT NULL, -- 0:Chưa làm, 1:Đang làm, 2:Đã nộp, 3:Bỏ cuộc
    [Comment] nvarchar(500),
    [AssignedDate] datetime2 NOT NULL
);
```

---

## 🔍 Các Route

| Route | Controller | Action | Mô tả |
|-------|-----------|--------|-------|
| `/` | Home | Index | Chuyển hướng đến Deadlines |
| `/Deadlines` | Deadlines | Index | Danh sách deadline |
| `/Deadlines/Create` | Deadlines | Create | Form tạo deadline |
| `/Deadlines/Edit/{id}` | Deadlines | Edit | Form chỉnh sửa |
| `/Deadlines/Delete/{id}` | Deadlines | Delete | Xác nhận xóa |
| `/Members` | Members | Index | Danh sách thành viên |
| `/Members/Create` | Members | Create | Thêm thành viên |
| `/Members/Edit/{id}` | Members | Edit | Chỉnh sửa thành viên |
| `/Statistics` | Statistics | Index | Báo cáo thống kê |
| `/Home/Privacy` | Home | Privacy | Thông tin hệ thống |

---

## 🛠️ Troubleshooting

### ❌ Lỗi: "Cannot open database 'ktra1'"

**Giải pháp:**
1. Kiểm tra SQL Server đang chạy
2. Thay đổi connection string:
   ```json
   "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ktra1;Trusted_Connection=true;"
   ```
3. Chạy lại: `dotnet ef database update`

### ❌ Lỗi: "Port 5203 already in use"

**Giải pháp:**
1. Tìm process: `netstat -ano | findstr :5203`
2. Kill process: `taskkill /PID <PID> /F`
3. Hoặc chỉnh sửa port trong `launchSettings.json`

### ❌ Lỗi: ".NET 10 SDK not found"

**Giải pháp:**
```bash
dotnet --list-sdks
dotnet --list-runtimes
```

Download từ: https://dotnet.microsoft.com/download

### ❌ Lỗi: "Migration failed"

**Giải pháp:**
```bash
# Xóa migrations (nếu cần)
dotnet ef migrations remove

# Tạo lại
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

## 📚 Thư viện sử dụng

- **ASP.NET Core 10.0** - Web framework
- **Entity Framework Core 9.0** - ORM
- **SQL Server** - Database
- **Bootstrap 5** - CSS Framework
- **jQuery** - JavaScript library

---

## 👨‍💻 Thông tin tác giả

- **Tên:** Đặng Việt Anh
- **MSSV:** 1871020683
- **Lớp:** [Lớp của bạn]
- **Môn:** Lập trình ứng dụng Backend
- **Năm:** 2026

---

## 📝 Ghi chú

✅ Tất cả bảng database có tiền tố `683_` (3 số cuối MSSV)

✅ Dependency Injection được sử dụng cho Services

✅ Validation sử dụng Data Annotations

✅ UI có animation cho deadline trễ

✅ Footer hiển thị tên SV + MSSV + Thời gian server

---

**Chúc bạn chạy thành công! 🚀**
#   V i e t A n h 6 8 3 
 
 #   V i e t A n h 6 8 3 K T 1 
 
 #   V i e t A n h 6 8 3 K T 
 
 #   V i e t A n h 6 8 3 K T 
 
 
