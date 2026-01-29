# 📌 HƯỚNG DẪN NỘP BÀI

## ✅ CHECKLIST TRƯỚC KHI NỘP

### Cài Đặt & Build
- [ ] Mở Visual Studio
- [ ] Chạy `Add-Migration InitialCreate`
- [ ] Chạy `Update-Database`
- [ ] Build project (Ctrl+Shift+B) - **không có lỗi**
- [ ] Run project (F5 hoặc Ctrl+F5)
- [ ] Truy cập http://localhost:5000 - **không có exception**

### Database
- [ ] Bảng `683_Members` tồn tại ✅
- [ ] Bảng `683_Deadlines` tồn tại ✅
- [ ] Bảng `683_Assignments` tồn tại ✅
- [ ] 5 members được tạo (mẫu) ✅
- [ ] 3 deadlines được tạo (mẫu) ✅
- [ ] Relationships (FK) đúng ✅
- [ ] No orphaned records ✅

### Chức Năng CRUD
- [ ] **Deadline Create**: Form thêm có validate
  - [ ] Validate DueDate < Now → Error message tiếng Việt
  - [ ] Validate Complexity 1-5
  - [ ] Khi Complexity = 5 → Auto-assign (test bằng cách tạo deadline khác)

- [ ] **Deadline Read**: Danh sách hiển thị đúng
  - [ ] Hiển thị tất cả deadlines
  - [ ] Hiển thị thông tin chi tiết
  - [ ] Có nút Details/Edit/Delete

- [ ] **Deadline Update**: Sửa deadline
  - [ ] Form pre-populated với data cũ
  - [ ] Validation hoạt động
  - [ ] Database updated

- [ ] **Deadline Delete**: Xóa deadline
  - [ ] Có xác nhận
  - [ ] Cascade delete Assignments
  - [ ] Database deleted

- [ ] **Members CRUD**: Tương tự Deadline

### Chức Năng SuggestHero (3.0 điểm)
- [ ] Tạo deadline mới với Complexity = 5
- [ ] Kiểm tra tầng Assignments
- [ ] Phải gán cho thành viên có PanicLevel < 30
- [ ] Phải gán cho người có ít task nhất
- [ ] Status phải là 0 (Chưa làm)

**Test Case**:
1. Tạo "Test Deadline 1" (Complexity = 5)
   - → Auto-assign cho Lê Hoàng C (PL=25, 0 tasks)
2. Gán Lê Hoàng C vào 1 deadline khác
3. Tạo "Test Deadline 2" (Complexity = 5)
   - → Auto-assign cho Đặng Việt Anh (PL=15, 1 task < 2 tasks)

### Giao Diện (2.0 điểm)
- [ ] Trang `/Deadlines/Index` hiển thị đúng
- [ ] Hàng < 24h còn lại: **nền đỏ nhạt** (#ffe6e6)
- [ ] Hàng deadline trễ: **rung chuyển** (CSS animation shake)
- [ ] Deadline trễ: Show "⏰ Trễ Xh"
- [ ] Deadline còn: Show "Còn X ngày Yh" hoặc "Còn Zm"
- [ ] Countdown update tự động (mỗi 1 phút)
- [ ] Complexity badge có màu sắc khác nhau (1-5)

**Test Case**:
1. Tạo deadline với DueDate = sau 20 giờ nữa
   - Phải thấy hàng màu đỏ nhạt
   - Phải thấy rung chuyển (shake)
2. Chọn deadline trễ (hôm trước)
   - Phải thấy "⏰ Trễ Xh"
   - Phải thấy rung chuyển
3. F5 trang sau 1 phút
   - Countdown phải update (số giờ/phút giảm)

### Thống Kê (1.5 điểm)
- [ ] `/Statistics` hiển thị được
- [ ] **Top 3 Gánh Team**: Đúng người hoàn thành nhiều task (Status = 2)
- [ ] **Top 3 Bom Mìn**: Đúng người bỏ cuộc nhiều (Status = 3)
- [ ] **Dashboard**: Tổng deadlines, trễ, sắp tới đúng
- [ ] Sắp xếp giảm dần (nhiều nhất trước)

**Test Case**:
1. Cập nhật 1 assignment thành Status = 2 (Đã nộp)
2. Cập nhật 1 assignment thành Status = 3 (Bỏ cuộc)
3. Vào `/Statistics`
4. Xem Top 3 được update đúng

### Footer (1.0 điểm) ⚠️ **QUAN TRỌNG**
- [ ] **Tất cả** trang phải có footer (bao gồm cả Error page)
- [ ] Footer hiển thị: "Hệ thống DPS phát triển bởi **Đặng Việt Anh** - MSSV: **1871020683**"
- [ ] Thời gian server hiển thị (VD: 30/01/2026 14:30:45)
- [ ] Thời gian **tự động cập nhật** mỗi giây
- [ ] **KHÔNG SAI** MSSV (nếu sai → TRỪ 50% TỔNG ĐIỂM)

**Test Case**:
1. Vào mỗi trang (Deadlines, Members, Statistics, Home, etc)
2. Scroll xuống dưới
3. Phải thấy footer
4. Chờ 10 giây
5. Thời gian phải thay đổi (giây tăng)

### Code Quality
- [ ] Không có lỗi compile
- [ ] Không có exception chạy
- [ ] Console Output sạch (no warnings)
- [ ] Code có indent đúng
- [ ] Tên biến/method rõ ràng
- [ ] Không có code bị comment
- [ ] Service được DI (không new Service())

### Architecture
- [ ] Controllers gọi Services (KHÔNG gọi DbContext)
- [ ] Validation ở Model (Data Annotations)
- [ ] Business logic ở Service
- [ ] Views sử dụng Models
- [ ] DI configured trong Program.cs
- [ ] Database connection trong appsettings.json

### Documentation
- [ ] Có README.md
- [ ] Có GETTING_STARTED.md
- [ ] Có IMPLEMENTATION_CHECKLIST.md
- [ ] Có PROJECT_SUMMARY.md
- [ ] Có ARCHITECTURE.md

---

## 📂 CÁCH NỘP

### Chuẩn Bị Folder
```
Ktra1/
├── [tất cả source code]
├── README.md
├── GETTING_STARTED.md
├── IMPLEMENTATION_CHECKLIST.md
├── PROJECT_SUMMARY.md
└── ARCHITECTURE.md
```

### Nộp Bài
1. **Zip file** toàn bộ thư mục Ktra1
   ```
   Ktra1.zip (file name không chứa khoảng trắng)
   ```

2. **Nội dung zip**:
   - `.sln` file
   - `Ktra1/` folder (toàn bộ source code)
   - Không cần `bin/`, `obj/`, `.vs/` folders
   - Không cần `node_modules/` (nếu có)

3. **Tên file**: `1871020683_DangVietAnh_DPS.zip`
   - MSSV_HoTen_TenDuAn.zip

4. **Ghi chú nộp**:
   ```
   Hệ thống DPS - Quản lý Deadline
   - Hoàn thành đủ 12.0 điểm
   - Database: 3 bảng với tiền tố 683_
   - SuggestHero auto-assign
   - UI animations (shake + countdown)
   - Statistics Top 3
   - Footer personalization
   ```

---

## 🧪 QUICK TEST STEPS

### 1 phút Test
```
1. Run project (F5)
2. Tạo deadline với Complexity = 5
   → Xem Assignment được tạo
3. Vào /Statistics
   → Xem Top 3 hiển thị
4. Scroll xuống footer
   → Xem tên + MSSV + giờ
✅ PASS
```

### 5 phút Test
```
1. Run project
2. Test CRUD Deadline
   - Create, Update, Delete ✅
3. Test SuggestHero
   - Complexity = 5 auto-assign ✅
4. Test Validation
   - DueDate < Now → Error ✅
5. Test UI
   - < 24h: Màu đỏ ✅
   - Trễ: Rung chuyển ✅
   - Countdown: Update ✅
6. Test Statistics
   - Top 3 Gánh ✅
   - Top 3 Bom ✅
7. Test Footer
   - Tất cả trang có ✅
   - Tên + MSSV đúng ✅
✅ ALL PASS
```

---

## ⚠️ LỖI THƯỜNG GẶP & CÁCH SỬA

### Lỗi 1: Database Connection Failed
**Nguyên nhân**: Connection string sai hoặc SQL Server không chạy
**Cách sửa**: 
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=DANGVIETANH;Database=PCM_Kiemtra2;Trusted_Connection=True;"
  }
}
```
Thay `DANGVIETANH` bằng server name của bạn

### Lỗi 2: Migrations not found
**Nguyên nhân**: Chưa chạy Add-Migration
**Cách sửa**:
```powershell
Add-Migration InitialCreate
Update-Database
```

### Lỗi 3: NullReferenceException at ViewBag
**Nguyên nhân**: Controller không set ViewBag trước khi return View
**Cách sửa**: 
```csharp
// DeadlinesController.Details()
ViewBag.AllMembers = await _memberService.GetAllMembersAsync();
return View(deadline);
```

### Lỗi 4: Footer không hiển thị
**Nguyên nhân**: Error page không dùng _Layout.cshtml
**Cách sửa**: Kiểm tra tất cả Views có `@{Layout = "_Layout";}` hoặc `/Views/_ViewStart.cshtml` set layout

### Lỗi 5: Countdown không update
**Nguyên nhân**: JavaScript có lỗi hoặc setInterval sai
**Cách sửa**: 
- Bật Browser DevTools (F12)
- Kiểm tra Console có error không
- Đảm bảo `<script>` ở trong `_Layout.cshtml`

### Lỗi 6: SuggestHero không gán tự động
**Nguyên nhân**: Service không được gọi hoặc Complexity != 5
**Cách sửa**:
```csharp
// DeadlineService.CreateDeadlineAsync()
if (deadline.Complexity == 5)
{
    await SuggestHeroAsync(deadline.Id);
}
```

---

## 📞 LIÊN HỆ

Nếu có vấn đề:
1. Kiểm tra README.md
2. Kiểm tra GETTING_STARTED.md
3. Kiểm tra IMPLEMENTATION_CHECKLIST.md
4. Debug bằng Browser DevTools (F12)
5. Kiểm tra Database bằng SQL Server Management Studio

---

## ✨ ĐIỂM CỘNG (Tùy chọn)

Để có điểm cao hơn (ngoài 10 điểm yêu cầu):

- [ ] Thêm tính năng **bộ lọc** (Filter by Complexity, Status, etc)
- [ ] Thêm **search** (Tìm kiếm deadline)
- [ ] Thêm **phân trang** (Paging)
- [ ] Thêm **export** (Export to Excel/PDF)
- [ ] Thêm **API endpoints** (RESTful API)
- [ ] Thêm **unit tests** (Test Service methods)
- [ ] Thêm **dark mode** (CSS themes)
- [ ] Thêm **notifications** (Toast messages)
- [ ] Thêm **analytics** (Charts/Graphs)
- [ ] Thêm **user authentication** (Login/Logout)

---

## 🎯 TÓNG KẾT

**Status Hiện Tại**: ✅ **HOÀN THÀNH ĐẦY ĐỦ**

**Điểm Dự Kiến**: 
- Database: 2.0
- CRUD + Validation: 2.5
- SuggestHero: 3.0
- UI + Animations: 2.0
- Statistics: 1.5
- Footer: 1.0
- **TỔNG: 12.0 điểm** ✅

**Khuyến Cáo**:
- ✅ Hiểu rõ mỗi dòng code
- ✅ Có thể giải thích SuggestHero logic
- ✅ Biết validate DueDate ở đâu
- ✅ Biết CSS animation hoạt động thế nào
- ✅ Biết DI là gì và tại sao dùng

---

**Chúc bạn nộp bài thành công! 🎉**

*"Deadline không còn là sợ sệt khi có DPS!"* 😎

---

**Ngày nộp**: 30/01/2026  
**Sinh viên**: Đặng Việt Anh - MSSV: 1871020683
