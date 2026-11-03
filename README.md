# Bds.Website

Hệ thống quản lý bất động sản: ASP.NET Core (`net10.0`), PostgreSQL, Redis, Clean Architecture theo module, CQRS với MediatR..

## Yêu cầu

- .NET SDK 10.0
- Docker Desktop (Compose v2)

## Chạy bằng Docker Compose

```bash
cp .env.example .env
docker compose up --build
```

Thứ tự khởi động: `postgres` → `migration` (apply migration rồi thoát) → `api`; `api` chờ thêm `redis` và `mailpit`.

| Dịch vụ | Địa chỉ |
| --- | --- |
| API | http://localhost:8080, kiểm tra sức khỏe `GET /health` |
| PostgreSQL | `localhost:5432`, database `bds_website`, user `bds`, mật khẩu `bds_dev_password` |
| Redis | `localhost:6379` |
| Mailpit (xem email đã gửi) | http://localhost:8025, SMTP `localhost:1025` |

## Chạy backend trên máy

```bash
docker compose up -d postgres redis mailpit
cd backend
dotnet tool restore
dotnet run --project Migrations/Bds.Migration
dotnet run --project Host/Bds.Host.Api      # http://localhost:5080, OpenAPI tại /openapi/v1.json
```

Chuỗi kết nối mặc định khi chạy local nằm trong `appsettings.Development.json` của Host và `appsettings.json` của Migration; giá trị này chỉ dùng cho môi trường dev.

## Kiểm tra

```bash
cd backend
dotnet build -warnaserror
dotnet test
```

Quy tắc kiến trúc và quy ước code: xem [AGENTS.md](AGENTS.md).

## Storage và tác vụ nền

- `POST /api/v1/storage/images`: multipart form với trường `file`, cần Bearer token có quyền `listings.create`. Hỗ trợ JPEG/PNG/WebP, tối đa 5 MB; kiểm tra chữ ký tệp và dung lượng thực tế. URL trả về có thể dùng trong tin đăng.
- `GET /api/v1/storage/images/{key}`: tải ảnh công khai. Tệp riêng tư không có endpoint công khai; use case hợp đồng/hóa đơn phải kiểm tra quyền trước khi gọi `IFileStorage`.
- Chạy Migration trước API để tạo/cập nhật schema `hangfire`. API không tự tạo schema này.
- Email dùng `IEmailQueue.Enqueue(...)` sau khi lưu dữ liệu thành công. Job retry tối đa 3 lần; SMTP local gửi vào Mailpit. Các luồng thông báo nghiệp vụ sẽ được nối khi triển khai từng chức năng.
- SMTP thật: cấu hình `Smtp:Host`, `Port`, `From`, `Username`, `Password`, `Security` (`StartTls` hoặc `SslOnConnect`). Chế độ `None` chỉ dành cho Mailpit local.
- Để mở dashboard: đăng nhập Admin, gọi `POST /api/v1/jobs/dashboard-session` với Bearer token từ trình duyệt cùng origin, rồi mở `/hangfire`. Cookie HttpOnly chỉ áp dụng cho `/hangfire`, tồn tại tối đa 15 phút và vẫn chịu hạn JWT. Gọi `DELETE /api/v1/jobs/dashboard-session` với Bearer token để xóa phiên. Không truyền token trên URL.
- Compose lưu tệp và khóa mã hóa email trong volume `api-data`. Khi chạy local, mặc định là `App_Data/files` và `App_Data/keys` theo thư mục chạy. Giữ khóa qua các lần triển khai để job đang chờ vẫn giải mã được. Sao lưu volume và giới hạn quyền truy cập; không đưa khóa vào Git.
- SMTP có thể đã nhận thư trước khi kết nối bị ngắt; retry có thể gửi trùng. Các use case OTP cần giữ nguyên OTP/hạn dùng khi retry cùng một job.

## KYC, hợp đồng và tài chính

Các đợt 2-5 đã có API KYC demo, ký hợp đồng bằng OTP hai bên, giữ/giải phóng căn nguyên tử, hoa hồng, hóa đơn và PDF riêng tư. Xem [hướng dẫn API và kiểm thử](docs/TRANSACTION_WORKFLOWS.md).
