# 🚀 Hệ thống quản lý "Hội những người sợ Deadline" (DPS - Deadline Phobia System)

## 📋 Tổng quan

DPS là một hệ thống quản lý deadline và nhân sự được thiết kế để:
- ✅ Quản lý các công việc (deadline) một cách hiệu quả
- 📊 Theo dõi mức độ "hoảng loạn" của các thành viên
- 🎯 Tự động gán công việc phức tạp cho người "bình tĩnh" nhất
- 📈 Thống kê hiệu suất của từng thành viên

---

## 🏗️ Kiến trúc Hệ thống

### Stack Công nghệ
- **Framework**: ASP.NET Core 10.0 (MVC)
- **Database**: SQL Server (Code First)
- **ORM**: Entity Framework Core 9.0
- **Frontend**: Bootstrap 5, HTML5, CSS3, JavaScript
- **Validation**: Data Annotations

### Cấu trúc Thư mục

```
Ktra1/
├── Controllers/
│   ├── DeadlinesController.cs       # Quản lý Deadline
│   ├── MembersController.cs         # Quản lý Thành viên
│   ├── StatisticsController.cs      # Thống kê & Báo cáo
│   └── HomeController.cs            # Trang chủ
├── Models/
│   ├── Member.cs                    # Model Thành viên
│   ├── Deadline.cs                  # Model Deadline
│   ├── Assignment.cs                # Model Phân công
│   └── ErrorViewModel.cs
├── Services/
│   ├── DeadlineService.cs           # Business logic Deadline
│   ├── MemberService.cs             # Business logic Member
│   └── AssignmentService.cs         # Business logic Assignment
├── Data/
│   └── DpsDbContext.cs              # DbContext và cấu hình Database
├── Views/
│   ├── Deadlines/
│   │   ├── Index.cshtml             # Danh sách Deadline
│   │   ├── Create.cshtml            # Tạo Deadline
│   │   ├── Edit.cshtml              # Chỉnh sửa Deadline
│   │   ├── Details.cshtml           # Chi tiết Deadline
│   │   └── Delete.cshtml            # Xóa Deadline
│   ├── Members/
│   │   ├── Index.cshtml             # Danh sách Thành viên
│   │   ├── Create.cshtml            # Tạo Thành viên
│   │   ├── Edit.cshtml              # Chỉnh sửa Thành viên
│   │   ├── Details.cshtml           # Chi tiết Thành viên
│   │   └── Delete.cshtml            # Xóa Thành viên
│   ├── Statistics/
│   │   └── Index.cshtml             # Thống kê & Báo cáo
│   └── Shared/
│       └── _Layout.cshtml           # Layout chung
├── Migrations/                      # EF Core migrations
└── wwwroot/                         # Static files
    ├── css/
    │   └── site.css
    └── js/
        └── site.js
```

---

## 💾 Cơ sở Dữ liệu

### Quy tắc Tên Bảng
Tất cả tên bảng có tiền tố `683_` (3 chữ số cuối của MSSV: 1871020683)

### Bảng `683_Members` (Thành viên)
| Cột | Kiểu | Mô tả |
|-----|------|-------|
| Id | int | Khóa chính (tự tăng) |
| FullName | nvarchar(100) | Họ và tên |
| Email | nvarchar(100) | Email sinh viên |
| PanicLevel | int | Mức độ hoảng loạn (1-100) |
| Role | nvarchar(50) | "Leader" hoặc "Member" |

### Bảng `683_Deadlines` (Công việc)
| Cột | Kiểu | Mô tả |
|-----|------|-------|
| Id | int | Khóa chính (tự tăng) |
| TaskName | nvarchar(200) | Tên công việc |
| Description | nvarchar(max) | Mô tả chi tiết |
| DueDate | DateTime | Hạn chót |
| Complexity | int | Độ phức tạp (1-5) |
| CreatedDate | DateTime | Ngày tạo |

### Bảng `683_Assignments` (Phân công)
| Cột | Kiểu | Mô tả |
|-----|------|-------|
| Id | int | Khóa chính (tự tăng) |
| MemberId | int | FK → Members |
| DeadlineId | int | FK → Deadlines |
| Status | int | 0: Chưa làm, 1: Đang làm, 2: Đã nộp, 3: Bỏ cuộc |
| Comment | nvarchar(500) | Lời trăng trối (optional) |
| AssignedDate | DateTime | Ngày gán |

---

## 🎯 Các Chức năng Chính

### 1️⃣ Quản lý Deadline (2.5 điểm)

#### CRUD Operations
- ✅ **Create**: Thêm deadline mới
- ✅ **Read**: Xem danh sách và chi tiết deadline
- ✅ **Update**: Sửa deadline
- ✅ **Delete**: Xóa deadline

#### Validation
- ❌ Nếu `DueDate < Ngày hiện tại`: Hiển thị lỗi "Đừng sống trong quá khứ nữa, hãy chọn ngày tương lai!"
- ❌ Complexity chỉ chấp nhận 1-5

**Route**: `/Deadlines`

---

### 2️⃣ Tính năng "Triệu hồi team gánh" (3.0 điểm)

#### Hàm: `SuggestHeroAsync(int deadlineId)`

**Logic Tự động**:
```csharp
if (Deadline.Complexity == 5 && Deadline is created)
{
    // Tìm những người có PanicLevel < 30 (bình tĩnh)
    var calmMembers = Members.Where(m => m.PanicLevel < 30);
    
    // Lấy người có ít task nhất
    var hero = calmMembers.OrderBy(m => m.Assignments.Count()).First();
    
    // Tự động gán vào Assignments
    CreateAssignment(hero.Id, deadline.Id, Status: 0)
}
```

**Ví dụ**:
- Deadline "Tái cấu trúc API" (Complexity = 5) được tạo
- Hệ thống tìm: Đặng Việt Anh (PanicLevel = 15) và Lê Hoàng C (PanicLevel = 25)
- Lê Hoàng C có 0 task, Đặng Việt Anh có 2 task
- → Tự động gán cho **Lê Hoàng C** 🎯

---

### 3️⃣ Giao diện "Rung chuyển" (2.0 điểm)

#### Tại trang danh sách Deadline:

1. **Màu nền đỏ nhạt** (< 24 giờ còn lại)
   ```html
   .deadline-urgent { background-color: #ffe6e6; }
   ```

2. **Rung chuyển liên tục** (Deadline đã trễ)
   ```css
   .deadline-overdue.shake {
       animation: shake 0.5s infinite;
   }
   
   @keyframes shake {
       0%, 100% { transform: translateX(0); }
       25% { transform: translateX(-5px); }
       75% { transform: translateX(5px); }
   }
   ```

3. **Countdown Timer** (Cập nhật tự động)
   - Hiển thị: "Còn 2 ngày 3 giờ"
   - Hiển thị: "Còn 15 phút"
   - JavaScript cập nhật mỗi 1 phút

---

### 4️⃣ Báo cáo & Thống kê (1.5 điểm)

**Trang**: `/Statistics`

#### Hiển thị:
1. **Top 3 Thành viên "Gánh team"** 🏆
   - Những người hoàn thành nhiều task nhất (Status = 2)
   - Sắp xếp: Giảm dần số task hoàn thành

2. **Top 3 Thành viên "Bom mìn"** 💣
   - Những người bỏ cuộc nhiều nhất (Status = 3)
   - Sắp xếp: Giảm dần số lần bỏ cuộc

3. **Thống kê tổng**:
   - Tổng số Deadline
   - Số Deadline đã trễ
   - Số Deadline sắp đến (< 24 giờ)
   - Số Deadline còn thời gian

---

### 5️⃣ Yêu cầu Cá nhân hóa (1.0 điểm)

**Footer trên tất cả các trang**:
```
Hệ thống DPS phát triển bởi Đặng Việt Anh - MSSV: 1871020683 - Thời gian server: [Giờ hệ thống]
```

**Cập nhật tự động** mỗi giây bằng JavaScript

---

## 🛠️ Kiến trúc Dependency Injection (DI)

### Service Layer (Tách biệt logic)

```csharp
// Program.cs
builder.Services.AddScoped<IDeadlineService, DeadlineService>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<IAssignmentService, AssignmentService>();
```

### Controller chỉ gọi Service
```csharp
public class DeadlinesController : Controller
{
    private readonly IDeadlineService _deadlineService;
    
    public DeadlinesController(IDeadlineService deadlineService)
    {
        _deadlineService = deadlineService;  // DI
    }
    
    public async Task<IActionResult> Create(Deadline deadline)
    {
        // Gọi Service, không viết logic trực tiếp
        await _deadlineService.CreateDeadlineAsync(deadline);
    }
}
```

**❌ KHÔNG được viết**:
```csharp
// Sai: Logic trực tiếp trong Controller
_context.Deadlines.Add(deadline);
_context.SaveChangesAsync();
```

---

## 🚀 Hướng dẫn Chạy

### 1. Thiết lập Database

```bash
# Mở Package Manager Console
Add-Migration InitialCreate
Update-Database
```

### 2. Chạy Ứng dụng

```bash
# Trong Visual Studio
Ctrl + F5  # Chạy không debug
F5         # Chạy với debug

# Hoặc dùng CLI
dotnet run
```

### 3. Truy cập Ứng dụng

```
http://localhost:5000
https://localhost:5001
```

---

## 📊 Dữ liệu Mẫu

### Thành viên
| Id | Tên | Email | PanicLevel | Role |
|----|-----|-------|-----------|------|
| 1 | Đặng Việt Anh | vietanh@example.com | 15 | Leader |
| 2 | Nguyễn Văn A | vana@example.com | 85 | Member |
| 3 | Trần Thị B | thib@example.com | 45 | Member |
| 4 | Lê Hoàng C | hoangc@example.com | 25 | Member |
| 5 | Phạm Minh D | minhd@example.com | 60 | Member |

### Deadline Mẫu
| Id | TaskName | Complexity | DueDate | Status |
|----|----------|-----------|---------|--------|
| 1 | Fix bug login | 3 | 04/02/2026 | Bình thường |
| 2 | Thiết kế Database | 4 | 01/02/2026 | Sắp tới |
| 3 | Tái cấu trúc API | 5 | 31/01/2026 20:00 | **Auto-gán** |

---

## ✨ Điểm Nổi Bật

### 1. Architecture
- ✅ MVC Pattern
- ✅ Dependency Injection
- ✅ Service Layer Pattern
- ✅ Code First Entity Framework

### 2. Validation
- ✅ Data Annotations
- ✅ Custom Validation (DueDate)
- ✅ Client-side validation
- ✅ Server-side validation

### 3. User Experience
- ✅ Responsive Design (Bootstrap 5)
- ✅ CSS Animations (Shake effect)
- ✅ Real-time Countdown
- ✅ Status Badges
- ✅ Color-coded Complexity
- ✅ Progress Bars (PanicLevel)

### 4. Business Logic
- ✅ Automatic Hero Assignment
- ✅ Panic Level Calculation
- ✅ Task Counting
- ✅ Status Tracking
- ✅ Statistics & Reports

---

## 🔍 Kiểm tra Chống Đạo Văn

### Có thể hỏi về:

1. **SuggestHero Logic**
   - Tại sao dùng `.Where()` mà không dùng `.Join()`?
   - Cách tính số task của mỗi thành viên?
   - Điều kiện `PanicLevel < 30` có thể thay đổi không?

2. **Validation**
   - Custom validation cho DueDate hoạt động thế nào?
   - Nếu mốc thời gian thay đổi từ 24h sang 48h, sửa ở đâu?

3. **Frontend**
   - CSS Animation `shake` chạy bao lâu?
   - JavaScript countdown cập nhật bao nhiêu giây một lần?
   - Làm sao thay đổi màu nền từ đỏ sang xanh?

4. **Database**
   - Tại sao table có tiền tố `683_`?
   - Foreign Key cascade delete có ý nghĩa gì?

---

## 📝 Ghi Chú Quan Trọng

⚠️ **Điểm để ý**:
- Footer PHẢI có MSSV: **1871020683** (nếu không => TRỪ 50% ĐIỂM)
- Table names PHẢI có tiền tố **683_**
- Logic `SuggestHero` PHẢI được hiểu rõ
- Services PHẢI được sử dụng trong Controllers

---

## 👨‍💻 Thông tin Sinh viên

- **Họ tên**: Đặng Việt Anh
- **MSSV**: 1871020683
- **Lớp**: [Lớp của bạn]
- **Ngày nộp**: 30/01/2026

---

**Mã nguồn được phát triển với ❤️**
