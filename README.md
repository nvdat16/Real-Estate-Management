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

## Báo cáo, xuất và nhập dữ liệu

Khoảng thời gian dùng `from`, `to` dạng `yyyy-MM-dd` theo giờ Việt Nam, tính cả hai ngày. Mặc định là 30 ngày gần nhất, tối đa 1.096 ngày. Admin xem toàn hệ thống; môi giới chỉ xem tin, hợp đồng, hoa hồng của mình và các căn mình đã đăng tin. Khách hàng không có quyền `reports.read`.

- `GET /api/v1/reports/dashboard`: số tin và hợp đồng theo trạng thái, hợp đồng ký xong trong kỳ và tổng giá trị, hoa hồng theo trạng thái, tình trạng căn theo dự án (thời điểm hiện tại).
- `GET /api/v1/reports/listings`, `GET /api/v1/reports/contracts`: thêm `groupBy=day|week|month` (mặc định `month`); trả số lượng theo trạng thái, theo loại Sale/Rent và theo từng kỳ.
- Kết quả báo cáo được cache trong Redis 2 phút, khóa theo người xem và khoảng ngày; các Admin dùng chung một khóa. Khi Redis không truy cập được, API đọc thẳng từ database. Để trống `ConnectionStrings:Redis` thì dùng cache trong bộ nhớ.
- `POST /api/v1/exports` với `{ "type", "format", "from", "to", "status" }`: `listings`, `contracts`, `commissions` xuất `xlsx` hoặc `csv`; `dashboard` xuất `pdf`. API trả 202, file được tạo bằng job nền (cùng cơ chế thử lại 3 lần với PDF hợp đồng), tối đa 50.000 dòng (vượt thì `truncated = true`). Mỗi người có tối đa 5 yêu cầu đang chờ.
- `GET /api/v1/exports`, `GET /api/v1/exports/{id}`, `GET /api/v1/exports/{id}/file`: chỉ người tạo hoặc Admin xem/tải; tải khi `status = Completed`, nếu còn `Pending` thì trả 409. Ô CSV bắt đầu bằng `= + - @` được thêm dấu `'` để chống chèn công thức.
- Nhập dữ liệu (Admin, quyền `projects.manage`): `GET /api/v1/imports/templates/{projects|properties}?format=xlsx|csv` tải mẫu; `POST /api/v1/imports/projects` hoặc `/properties` gửi multipart trường `file` (`.xlsx`/`.csv`, tối đa 5 MB và 1.000 dòng).
  - Cột dự án: `Mã dự án, Tên dự án, Mã tỉnh/thành, Mã quận/huyện, Địa chỉ, Chủ đầu tư` (mã tỉnh/quận lấy từ `GET /api/v1/locations/...`).
  - Cột căn hộ: `Mã dự án, Mã căn, Diện tích (m2), Tầng, Vị trí, Số phòng ngủ, Hướng` (hướng: North, South, East, West, NorthEast, NorthWest, SouthEast, SouthWest).
  - Nhập theo kiểu tất cả hoặc không: có lỗi ở bất kỳ dòng nào thì trả 422 kèm danh sách `{ row, field, message }` và không ghi dòng nào; thành công trả 200 với số dòng đã nhập.
  - Kiểm tra theo hai bước: lỗi định dạng (thiếu ô, sai số, trùng mã trong tệp) được báo cho mọi dòng trước; khi tệp hết lỗi định dạng mới kiểm tra mã tỉnh/quận, dự án và trùng mã với dữ liệu đã có.

## Kiểm thử API bằng Postman

Xem [danh sách ca kiểm thử](docs/API_TEST_CASES.md) và [hướng dẫn import/chạy collection](docs/postman/README.md). Bộ file có environment mẫu và fixture upload, tự lưu token/ID/version để chạy luồng bán/thuê trên database thử riêng.
