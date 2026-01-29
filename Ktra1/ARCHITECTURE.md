# 🏗️ DPS SYSTEM ARCHITECTURE

## Class Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│                        PRESENTATION LAYER                        │
├─────────────────────────────────────────────────────────────────┤
│  Views (*.cshtml)                                                 │
│  ├─ Deadlines/Index.cshtml (Danh sách + Màu + Shake)           │
│  ├─ Deadlines/Details.cshtml (Chi tiết + Gán người)           │
│  ├─ Members/Index.cshtml (Danh sách Members)                  │
│  ├─ Statistics/Index.cshtml (Top 3 + Dashboard)               │
│  └─ Shared/_Layout.cshtml (Footer + Server Time)              │
│                                                                   │
│  Controllers (MVC)                                                │
│  ├─ DeadlinesController (GetAll, GetById, Create, Edit, Delete) │
│  │  └─ Call IDeadlineService                                    │
│  ├─ MembersController (GetAll, GetById, Create, Edit, Delete)  │
│  │  └─ Call IMemberService                                     │
│  └─ StatisticsController (GetTopCarriers, GetTopQuitters)      │
│     └─ Call IMemberService, IDeadlineService                   │
└─────────────────────────────────────────────────────────────────┘
                              ↓↑
                          HTTP REQUEST/RESPONSE
                              ↓↑
┌─────────────────────────────────────────────────────────────────┐
│                      BUSINESS LOGIC LAYER                         │
├─────────────────────────────────────────────────────────────────┤
│  Interfaces (DI)                                                  │
│  ├─ IDeadlineService                                             │
│  ├─ IMemberService                                               │
│  └─ IAssignmentService                                           │
│                                                                   │
│  Services (Implementation)                                        │
│  ├─ DeadlineService                                              │
│  │  └─ SuggestHeroAsync(deadlineId) ← CORE LOGIC               │
│  │     ├─ Find Members with PanicLevel < 30                     │
│  │     ├─ Get one with least tasks (Status != 3)               │
│  │     └─ Create Assignment                                     │
│  │                                                                │
│  ├─ MemberService                                                │
│  │  ├─ GetTopTeamCarriersAsync() ← Get Top 3 hoàn thành       │
│  │  └─ GetTopQuitterAsync() ← Get Top 3 bỏ cuộc               │
│  │                                                                │
│  └─ AssignmentService                                            │
│     └─ Manage Assignment CRUD                                   │
└─────────────────────────────────────────────────────────────────┘
                              ↓↑
                              ORM
                              ↓↑
┌─────────────────────────────────────────────────────────────────┐
│                    DATA ACCESS LAYER (EF Core)                    │
├─────────────────────────────────────────────────────────────────┤
│  DpsDbContext : DbContext                                         │
│  ├─ DbSet<Member> Members                                        │
│  ├─ DbSet<Deadline> Deadlines                                    │
│  └─ DbSet<Assignment> Assignments                                │
│                                                                   │
│  Models                                                           │
│  ├─ Member                                                        │
│  │  ├─ Id : int                                                  │
│  │  ├─ FullName : string                                         │
│  │  ├─ Email : string                                            │
│  │  ├─ PanicLevel : int (1-100)                                 │
│  │  ├─ Role : string ("Leader" | "Member")                      │
│  │  └─ Assignments : ICollection<Assignment>                     │
│  │                                                                │
│  ├─ Deadline                                                      │
│  │  ├─ Id : int                                                  │
│  │  ├─ TaskName : string                                         │
│  │  ├─ Description : string                                      │
│  │  ├─ DueDate : DateTime (CustomValidation)                    │
│  │  ├─ Complexity : int (1-5)                                   │
│  │  ├─ CreatedDate : DateTime                                    │
│  │  └─ Assignments : ICollection<Assignment>                     │
│  │                                                                │
│  └─ Assignment                                                    │
│     ├─ Id : int                                                  │
│     ├─ MemberId : int (FK)                                       │
│     ├─ DeadlineId : int (FK)                                     │
│     ├─ Status : int (0/1/2/3)                                   │
│     ├─ Comment : string (nullable)                               │
│     ├─ AssignedDate : DateTime                                   │
│     ├─ Member : Member (Navigation)                              │
│     └─ Deadline : Deadline (Navigation)                          │
└─────────────────────────────────────────────────────────────────┘
                              ↓↑
                          SQL Query
                              ↓↑
┌─────────────────────────────────────────────────────────────────┐
│                      DATABASE LAYER (SQL Server)                  │
├─────────────────────────────────────────────────────────────────┤
│  DPS_Database                                                     │
│  ├─ [683_Members]                                                │
│  │  ├─ Id (PK, int)                                              │
│  │  ├─ FullName (nvarchar(100))                                  │
│  │  ├─ Email (nvarchar(100))                                     │
│  │  ├─ PanicLevel (int)                                          │
│  │  └─ Role (nvarchar(50))                                       │
│  │                                                                │
│  ├─ [683_Deadlines]                                              │
│  │  ├─ Id (PK, int)                                              │
│  │  ├─ TaskName (nvarchar(200))                                  │
│  │  ├─ Description (nvarchar(max))                               │
│  │  ├─ DueDate (datetime2)                                       │
│  │  ├─ Complexity (int)                                          │
│  │  └─ CreatedDate (datetime2)                                   │
│  │                                                                │
│  └─ [683_Assignments]                                            │
│     ├─ Id (PK, int)                                              │
│     ├─ MemberId (FK)                                             │
│     ├─ DeadlineId (FK)                                           │
│     ├─ Status (int)                                              │
│     ├─ Comment (nvarchar(500))                                   │
│     └─ AssignedDate (datetime2)                                  │
└─────────────────────────────────────────────────────────────────┘
```

---

## Dependency Injection Flow

```
                    Startup (Program.cs)
                              ↓
           builder.Services.AddScoped<...>
            ↙             ↓             ↘
    IDeadlineService  IMemberService  IAssignmentService
            ↓             ↓             ↓
    DeadlineService  MemberService  AssignmentService
            ↓             ↓             ↓
            ├─────────────┴─────────────┤
                        ↓
                   DpsDbContext
                        ↓
                   SQL Server
```

---

## Request Flow (Create Deadline with Complexity = 5)

```
1. USER INPUT
   Form: Create Deadline
   ├─ TaskName: "Tái cấu trúc API"
   ├─ DueDate: 31/01/2026 20:00
   └─ Complexity: 5 ← TRIGGER

2. HTTP POST
   /Deadlines/Create (Form Data)
   
3. CONTROLLER
   DeadlinesController.Create()
   ├─ Validate Model (DueDate, Complexity)
   └─ Call _deadlineService.CreateDeadlineAsync(deadline)

4. SERVICE
   DeadlineService.CreateDeadlineAsync()
   ├─ deadline.CreatedDate = DateTime.Now
   ├─ _context.Deadlines.Add(deadline)
   ├─ await _context.SaveChangesAsync() ← INSERT DB
   │
   ├─ IF Complexity == 5:
   │  └─ Call SuggestHeroAsync(deadline.Id)
   │     ├─ Find Members: PanicLevel < 30
   │     │  → Đặng Việt Anh (15), Lê Hoàng C (25)
   │     │
   │     ├─ Count Tasks (Status != 3):
   │     │  → Đặng Việt Anh: 2 tasks
   │     │  → Lê Hoàng C: 0 tasks ← MIN
   │     │
   │     ├─ Create Assignment
   │     │  ├─ MemberId: 4 (Lê Hoàng C)
   │     │  ├─ DeadlineId: 3 (Tái cấu trúc API)
   │     │  ├─ Status: 0 (Chưa làm)
   │     │  └─ AssignedDate: NOW
   │     │
   │     └─ _context.Assignments.Add(assignment)
   │        await _context.SaveChangesAsync() ← INSERT DB
   │
   └─ Return deadline

5. HTTP RESPONSE
   Redirect: /Deadlines/Index

6. USER SEES
   ✅ Deadline được tạo
   ✅ "Lê Hoàng C" được gán tự động
```

---

## Frontend Flow (Countdown + Animation)

```
BROWSER LOAD PAGE (/Deadlines/Index)
           ↓
    <script> in _Layout.cshtml
           ↓
   setInterval(updateCountdowns, 60000)
   setInterval(updateServerTime, 1000)
           ↓
    ┌──────┴──────┬──────────────┬──────────────┐
    ↓             ↓              ↓              ↓
 UPDATE      UPDATE CSS    UPDATE HTML    UPDATE FOOTER
COUNTDOWN    ANIMATION      CONTENT        SERVER TIME
    ↓             ↓              ↓              ↓
Check each   Apply 'shake'  Update text      Display
deadline:    if trrzed      "Còn 2h 30m"     "14:30:45"
- Trễ?                      or "Trễ 3h"
- < 24h?
- Bình thường?
```

---

## Data Relationship Diagram

```
┌─────────────┐                        ┌──────────────┐
│   Member    │                        │  Deadline    │
├─────────────┤                        ├──────────────┤
│ Id (PK)     │                        │ Id (PK)      │
│ FullName    │                        │ TaskName     │
│ Email       │                        │ Description  │
│ PanicLevel  │                        │ DueDate      │
│ Role        │                        │ Complexity   │
└─────────────┘                        │ CreatedDate  │
      │                                └──────────────┘
      │                                      │
      │  1:N relationship                   │
      ├────────────────┬────────────────────┤
      │                │                    │
      └────────────┬───┘                    └────────┬───┐
                   │                                 │   │
                   │ FOREIGN KEY                     │   │
                   ↓                                 ↓   │
         ┌──────────────────┐                      │   │
         │   Assignment     │                      │   │
         ├──────────────────┤                      │   │
         │ Id (PK)          │                      │   │
         │ MemberId (FK)────┼──────────────────────┘   │
         │ DeadlineId (FK)─ ┼──────────────────────────┘
         │ Status           │
         │ Comment          │
         │ AssignedDate     │
         └──────────────────┘

CASCADE DELETE:
Delete Member → Delete all Assignments for that Member
Delete Deadline → Delete all Assignments for that Deadline
```

---

## SuggestHero Algorithm Flowchart

```
START: Create Deadline (Complexity = 5)
       │
       ↓
    Query: Members with PanicLevel < 30
       │
       ├─→ Đặng Việt Anh (15)
       ├─→ Lê Hoàng C (25)
       └─→ (Nguyễn Văn A: 85 - EXCLUDED)
           (Trần Thị B: 45 - EXCLUDED)
           (Phạm Minh D: 60 - EXCLUDED)
       │
       ↓
    Count Tasks for each (Status != 3)
       │
       ├─→ Đặng Việt Anh: 2 tasks
       ├─→ Lê Hoàng C: 0 tasks ← MINIMUM
       │
       ↓
    SELECT with MIN task count
       │
       ├─→ Lê Hoàng C (0 tasks) ← WINNER
       │
       ↓
    Create Assignment
       │
       ├─→ MemberId: 4
       ├─→ DeadlineId: 3
       ├─→ Status: 0
       └─→ AssignedDate: NOW
       │
       ↓
    Save to Database
       │
       ↓
    COMPLETE
```

---

## Validation Flow

```
USER INPUT
   ↓
[Create Deadline Form]
   │
   ├─ TaskName: "Tái cấu trúc API"
   ├─ DueDate: [ngày hôm qua] ← INVALID!
   └─ Complexity: 5
   │
   ↓
[Client-side Validation]
   (Type="datetime-local" prevents past dates)
   │
   ↓
[POST /Deadlines/Create]
   │
   ↓
[Controller - Server-side Validation]
   │
   ├─ ModelState.IsValid?
   │  └─ Check DueDate via CustomValidation
   │     └─ Deadline.ValidateDueDate()
   │        └─ if (dueDate < DateTime.Now)
   │           └─ ValidationResult("Đừng sống trong quá khứ...")
   │
   ├─ Check Complexity [Range(1, 5)]
   │
   ├─ Check FullName required
   └─ Check Email format
   │
   ↓
[If Invalid]
   └─ Return View with ModelState errors
      └─ Display error messages

[If Valid]
   └─ Call Service
      └─ Create Deadline
         └─ Save to DB
            └─ Redirect to Index
```

---

## Statistics Logic

```
GET /Statistics/Index
   │
   ├─ Call _memberService.GetTopTeamCarriersAsync(3)
   │  │
   │  ├─ Get ALL Members with Assignments
   │  ├─ SELECT Member, Count(Assignments where Status = 2)
   │  │           ↓ (Đã nộp)
   │  ├─ ORDER BY Count DESC
   │  └─ TAKE 3
   │     └─ Return List<(Member, CompletedCount)>
   │        └─ Display in View:
   │           1. [Tên] - [Số]
   │           2. [Tên] - [Số]
   │           3. [Tên] - [Số]
   │
   ├─ Call _memberService.GetTopQuitterAsync(3)
   │  │
   │  ├─ Get ALL Members with Assignments
   │  ├─ SELECT Member, Count(Assignments where Status = 3)
   │  │           ↓ (Bỏ cuộc)
   │  ├─ ORDER BY Count DESC
   │  └─ TAKE 3
   │     └─ Return List<(Member, QuitCount)>
   │        └─ Display in View:
   │           1. [Tên] - [Số]
   │           2. [Tên] - [Số]
   │           3. [Tên] - [Số]
   │
   └─ Calculate Dashboard Stats:
      ├─ TotalDeadlines = Deadlines.Count()
      ├─ OverdueDeadlines = Deadlines.Count(d => d.DueDate < Now)
      ├─ UpcomingDeadlines = Deadlines.Count(d => d.DueDate < Now+24h)
      └─ OnTimeDeadlines = Total - Overdue - Upcoming
```

---

**Architecture created for optimal separation of concerns and maintainability!** ✨
