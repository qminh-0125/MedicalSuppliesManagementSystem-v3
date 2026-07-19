# Medical Supplies Management System - ASP.NET Core MVC Lab06

## Thong tin

- MSSV: 23110187
- Ho ten: Tran Quang Minh
- Mon: ASP.NET Core
- Lab: Lab06 Final - Secure Mini Shop MVC Project
- Domain chon: Mini Medical Supplies

## Cong nghe su dung

- ASP.NET Core MVC (.NET 10)
- Entity Framework Core + SQL Server LocalDB
- ASP.NET Core Identity
- Cookie Authentication
- Role/Policy Authorization
- Serilog
- Health Checks
- ProblemDetails

## Cach chay ung dung

```powershell
dotnet restore
dotnet build
dotnet run --project MedicalSupplies.Mvc
```

Ung dung tu dong chay migration va seed du lieu khi khoi dong. Connection string mac dinh nam trong `MedicalSupplies.Mvc/appsettings.json`.

## Tai khoan demo

| Role | Email | Password | Quyen chinh |
| --- | --- | --- | --- |
| Admin | `admin@supplies.test` | `Admin@123` | Quan tri vat tu, upload anh, soft delete, restore, xem audit log |
| Staff | `staff@supplies.test` | `Staff@123` | Xem vat tu, xem lich su xuat kho, dieu chinh ton kho |
| User | `user@supplies.test` | `User@123` | Trang public hoac bi chan khoi khu vuc quan tri |

## Route can kiem thu

- `/` - Dashboard sau khi dang nhap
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

## Checklist bao mat

| Kich ban | Ket qua mong doi |
| --- | --- |
| Anonymous mo dashboard | Redirect ve Login |
| Staff go truc tiep `/Supplies/Edit/1` | AccessDenied |
| Staff mo `/Supplies/AdjustStock/1` | Duoc phep dieu chinh ton kho |
| User mo `/Supplies` | Bi chan quyen |
| POST thieu anti-forgery token | Bi tu choi hoac 400 Bad Request |
| Upload `.exe` hoac `.txt` | Bi chan |
| Upload anh qua 2MB | Bi chan |
| Upload anh hop le `.jpg/.jpeg/.png/.webp` | Luu thanh cong voi ten Guid |
| Search payload SQLi `' OR '1'='1` | Khong loi SQL |
| Soft delete vat tu | An khoi danh sach chinh, con trong Trash |
| Restore vat tu | Xuat hien lai trong danh sach chinh |
| API `/api/supplies/9999` | Tra ProblemDetails 404 co `traceId` va `errorCode` |
| Health `/health/ready` | Healthy khi database ket noi duoc |

## Ghi chu domain

De bai dung ten Mini Shop/Product. Bai lam nay chuyen sang Medical Supplies:

- Product -> Supply
- ProductsController -> SuppliesController
- `/Products` -> `/Supplies`
- CanManageProduct -> CanManageSupply
- Product Image -> Supply Image
- Order -> Issue
