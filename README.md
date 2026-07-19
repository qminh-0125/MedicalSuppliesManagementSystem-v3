# Medical Supplies Management System - ASP.NET Core MVC Lab06

## Thông tin

- MSSV: 23110187
- Họ tên: Trần Quang Minh
- Môn: ASP.NET Core
- Bài thực hành: Lab06 Final - Secure Mini Shop MVC Project
- Lĩnh vực lựa chọn: Mini Medical Supplies

## Công nghệ sử dụng

- ASP.NET Core MVC (.NET 10)
- Entity Framework Core và SQL Server LocalDB
- ASP.NET Core Identity
- Cookie Authentication
- Phân quyền theo Role và Policy
- Serilog
- Health Checks
- ProblemDetails

## Cách chạy ứng dụng

```powershell
dotnet restore
dotnet build
dotnet run --project MedicalSupplies.Mvc
```

Ứng dụng tự động chạy migration và khởi tạo dữ liệu mẫu khi khởi động. Chuỗi kết nối mặc định nằm trong `MedicalSupplies.Mvc/appsettings.json`.

## Tài khoản demo

| Vai trò | Email | Mật khẩu | Quyền chính |
| --- | --- | --- | --- |
| Admin | `admin@supplies.test` | `Admin@123` | Quản trị vật tư, tải ảnh, xóa mềm, khôi phục và xem nhật ký hoạt động |
| Staff | `staff@supplies.test` | `Staff@123` | Xem vật tư, xem lịch sử xuất kho và điều chỉnh tồn kho |
| User | `user@supplies.test` | `User@123` | Sử dụng trang công khai hoặc bị chặn khỏi khu vực quản trị |

## Các route cần kiểm thử

- `/` - Dashboard sau khi đăng nhập
- `/Account/Register`
- `/Account/Login`
- `/Account/AccessDenied`
- `/Supplies`
- `/Supplies/Detail/1`
- `/Supplies/Create`
- `/Supplies/Edit/1`
- `/Supplies/Delete/1`
- `/Supplies/Trash`
- `/Supplies/AdjustStock/1`
- `/Supplies/Search?keyword=mask`
- `/AuditLogs`
- `/health/live`
- `/health/ready`
- `/api/supplies/1`
- `/api/supplies/9999`
- `/api/supplies/search?keyword=PPE`

## Danh sách kiểm thử bảo mật

| Kịch bản | Kết quả mong đợi |
| --- | --- |
| Người chưa đăng nhập mở Dashboard | Chuyển hướng về trang đăng nhập |
| Staff truy cập trực tiếp `/Supplies/Edit/1` | Chuyển đến trang Access Denied |
| Staff mở `/Supplies/AdjustStock/1` | Được phép điều chỉnh tồn kho |
| User mở `/Supplies` | Bị chặn do không đủ quyền |
| Gửi POST thiếu anti-forgery token | Bị từ chối hoặc trả về 400 Bad Request |
| Tải tệp `.exe` hoặc `.txt` | Bị chặn |
| Tải ảnh lớn hơn 2 MB | Bị chặn |
| Tải ảnh hợp lệ `.jpg`, `.jpeg`, `.png` hoặc `.webp` | Lưu thành công với tên tệp dạng GUID |
| Tìm kiếm bằng payload SQL injection `' OR '1'='1` | Không phát sinh lỗi SQL và không làm lộ dữ liệu |
| Xóa mềm vật tư | Vật tư bị ẩn khỏi danh sách chính nhưng vẫn xuất hiện trong thùng rác |
| Khôi phục vật tư | Vật tư xuất hiện lại trong danh sách chính |
| Gọi API `/api/supplies/9999` | Trả về ProblemDetails 404 có `traceId` và `errorCode` |
| API Search với keyword hợp lệ | Trả về 200 có `count` và danh sách `items` |
| API Search với keyword rỗng hoặc dài hơn 100 ký tự | Trả về ValidationProblemDetails 400 |
| API Search không có kết quả | Trả về ProblemDetails 404 có `SUPPLY_SEARCH_NO_RESULTS` và `traceId` |
| Gọi Health Check `/health/ready` | Trả về Healthy khi kết nối được cơ sở dữ liệu |

## Quy ước chuyển đổi lĩnh vực

Đề bài sử dụng tên Mini Shop và Product. Bài làm chuyển đổi sang hệ thống quản lý vật tư y tế như sau:

| Tên trong đề bài | Tên trong dự án |
| --- | --- |
| Product | Supply |
| ProductsController | SuppliesController |
| `/Products` | `/Supplies` |
| CanManageProduct | CanManageSupply |
| Product Image | Supply Image |
| Order | Issue |
