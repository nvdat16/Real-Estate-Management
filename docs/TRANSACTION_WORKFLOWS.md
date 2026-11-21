# API KYC, hợp đồng và tài chính

Phạm vi triển khai: đợt 2, 3, 4, 5 trong kế hoạch backend. Chạy Migration trước API. Không cần frontend để dùng qua HTTP client.

## KYC

- `POST /api/v1/kyc`: quyền `kyc.submit`, multipart gồm `identityNumber` (9-12 chữ số) và `document` (JPEG/PNG/PDF, tối đa 5 MB).
- `GET /api/v1/kyc` và `GET /api/v1/kyc/{id}`: Admin hoặc chính khách hàng. Response có `isDemo: true`, không trả số định danh hoặc key tệp.
- `GET /api/v1/kyc/{id}/document`: tải tài liệu gốc sau khi kiểm tra quyền và hash. Tài liệu và số định danh được mã hóa khi lưu. Môi giới không được tải giấy tờ.
- `POST /api/v1/kyc/{id}/review`: quyền `kyc.review`, body `{ "version": 1, "status": "Approved", "reason": "Ghi chú kiểm tra" }`. Trạng thái kết quả hợp lệ: Approved, Rejected, Error.
- `GET /api/v1/kyc/customers/{customerId}/status`: môi giới có hợp đồng với khách chỉ được xem trạng thái.
- Không nộp đồng thời nhiều hồ sơ Pending; tối thiểu 60 giây giữa các lần nộp.

Provider hiện tại là **chế độ demo**: số định danh kết thúc `000` trả Rejected; kết thúc `999` trả Error; các số còn lại trả Approved. Đây không phải xác thực danh tính thật. Kết quả được xử lý qua job nền và giữ lịch sử.

Callback `POST /api/v1/kyc/callback` dùng body `{ id, timestamp, status, reason }`, timestamp là Unix giây. Header `X-Kyc-Signature` là hex HMAC-SHA256 của UTF-8 `{id:N}|{timestamp}|{status}|{reason}` bằng `Kyc:CallbackKey` (ít nhất 32 ký tự). Chỉ nhận trong khoảng 5 phút. Nếu chưa cấu hình key, endpoint từ chối callback; demo nội bộ không cần key. Callback lặp cùng kết quả không làm thay đổi lịch sử hoặc gửi thêm email.

## Hợp đồng

Admin hoặc môi giới sở hữu tin đăng dùng quyền `contracts.create`:

- `POST /api/v1/contracts`: `listingId, customerId, price, terms, commissionRate, months?, startDate?`.
- Tin phải Approved, căn Available; môi giới được gắn theo chủ tin.
- `PUT /api/v1/contracts/{id}`: chỉ sửa nháp, body gồm `version, price, terms, commissionRate, months?, startDate?`.
- Hợp đồng bán không có months/startDate. Thuê cần months trong 1-600, startDate theo UTC.
- `POST /api/v1/contracts/{id}/send`: `{ "version": 1 }`; kiểm tra KYC mới nhất đạt, giữ căn và đóng băng nội dung. Trạng thái PendingSigning, phiên bản tăng.
- `POST /api/v1/contracts/{id}/cancel`: `{ "version": 2, "reason": "Lý do hủy" }`; chỉ Draft/PendingSigning, đồng thời giải phóng căn nếu đang giữ.

Khách hàng trong hợp đồng và Admin dùng quyền `contracts.sign`:

1. Xem nội dung qua `GET /api/v1/contracts/{id}`.
2. Gọi `POST /api/v1/contracts/{id}/otp` với phiên bản đã gửi ký.
3. Nhận mã qua email/Mailpit. Mã có 6 số, hết hạn sau 5 phút; ít nhất 60 giây giữa các lần gửi; khóa sau 5 lần sai cho đến khi mã hết hạn.
4. Gọi `POST /api/v1/contracts/{id}/sign` với `{ "version": 2, "otp": "123456" }`.

Môi giới lập hợp đồng nhưng không ký đại diện. Mỗi bên chỉ ký một lần. OTP/chữ ký gắn với đúng người, phiên bản và SHA-256 nội dung. Chữ ký thứ hai đồng thời chuyển hợp đồng Signed, căn Sold/Rented, đóng tin và tạo duy nhất một khoản hoa hồng; lỗi bất kỳ bước nào rollback toàn bộ bước ký thứ hai.

Hợp đồng Signed không được sửa/hủy. Phiên bản của nội dung được giữ nguyên khi ký; thao tác hoàn tất thời hạn thuê về sau tăng phiên bản bản ghi nhưng giữ nguyên snapshot và chữ ký.

- `GET /api/v1/contracts`: tìm kiếm/phân trang theo phạm vi Admin, môi giới phụ trách hoặc chính khách hàng.
- `GET /api/v1/contracts/{id}/pdf`: tải PDF riêng tư sau khi job tạo xong, chỉ các bên có quyền. Nếu đang tạo trả 409, không trả key kho tệp.
- `POST /api/v1/contracts/{id}/release-rental`: chỉ Admin, body `{ "version": 2 }`; chỉ hợp đồng thuê đã ký và hết hạn, trả căn Rented về Available. Hợp đồng vẫn Signed, lưu rentalReleasedAt; không còn giữ ràng buộc giao dịch đang hoạt động của căn.

## Hoa hồng

- `GET /api/v1/commissions`, `GET /api/v1/commissions/{id}`: Admin hoặc môi giới sở hữu khoản hoa hồng.
- `POST /api/v1/commissions/{id}/approve`: Pending -> Approved, body `{ version }`.
- `POST /api/v1/commissions/{id}/pay`: Approved -> Paid, body `{ version, reference }`.
- `POST /api/v1/commissions/{id}/cancel`: Pending/Approved -> Cancelled, body `{ version, reason }`.
- Các thao tác ghi cần `commissions.manage` và quyền Admin, lưu người duyệt/chi cùng thời điểm.
- Tiền bán là giá cả căn; tiền thuê là giá tháng x số tháng. Hoa hồng = round(tổng giá trị x tỷ lệ / 100) VND. Số tiền chốt khi gửi ký.

## Hóa đơn

- `POST /api/v1/invoices`: Admin, `{ contractId, code, amount, description }`, hợp đồng phải Signed. Cho phép nhiều hóa đơn/đợt, code duy nhất.
- `PUT /api/v1/invoices/{id}`: chỉ Draft, body `{ version, amount, description }`.
- `POST /api/v1/invoices/{id}/issue`: Draft -> Issued, body `{ version }`, sinh job PDF.
- `POST /api/v1/invoices/{id}/pay`: Issued -> Paid, body `{ version, reference }`.
- `POST /api/v1/invoices/{id}/cancel`: Draft/Issued -> Cancelled, body `{ version, reason }`.
- `GET /api/v1/invoices`, `GET /api/v1/invoices/{id}`, `GET /api/v1/invoices/{id}/pdf`: Admin, khách hoặc môi giới của hợp đồng.
- Hóa đơn là chứng từ nội bộ. PDF giữ nội dung lúc phát hành; tra trạng thái thanh toán/hủy hiện tại trên API. Thay đổi hóa đơn không tạo/sửa hoa hồng.

## Danh sách và lỗi

Danh sách hỗ trợ `keyword, status, page, pageSize, sortBy, descending`; sortBy là `createdAt` hoặc `status`, pageSize tối đa 100. Response gồm items, page, pageSize, totalCount.

- 400: dữ liệu đầu vào không hợp lệ.
- 403/404: không có quyền; API tải tài liệu không tiết lộ bản ghi ngoài phạm vi.
- 409: phiên bản cũ, xung đột giữ căn hoặc PDF chưa sẵn sàng.
- 422: trạng thái không hợp lệ, KYC chưa đạt, OTP sai/hết hạn/khóa, gửi lại quá sớm.

## Job và lưu trữ

Scheduler Hangfire `realestate-pending-jobs` quét mỗi phút. Bản ghi công việc được tạo trong cùng transaction nghiệp vụ, nên có thể tiếp tục sau khi API/queue bị gián đoạn. Mỗi tác vụ được thử lần đầu và tối đa 3 lần thử lại, cách nhau ít nhất 1 phút; sau đó giữ trạng thái Failed. Dashboard Hangfire hiển thị từng lần chạy lỗi để Admin xem/chạy lại.

Yêu cầu xuất dữ liệu (`/api/v1/exports`, xem README) dùng cùng bảng công việc với loại `Export`; trạng thái `Failed` của job hiển thị thành trạng thái của yêu cầu xuất.

Job PDF bỏ qua khi đã có file, attachment được ghi có điều kiện; file thừa do tranh chấp bị xóa. Job/email chỉ chứa payload đã mã hóa hoặc ID bản ghi; lỗi SMTP không đưa thông tin định danh/OTP vào lịch sử lỗi. Email có thể gửi trùng nếu SMTP đã nhận nhưng mất kết nối trước khi xác nhận.

Giữ nguyên volume api-data và khóa Data Protection qua các lần chạy. SMTP thật và provider KYC thật cần cấu hình/adapter riêng.

## Chạy integration test

Thiết lập `BDS_TEST_CONNECTION` tới database quản trị PostgreSQL kiểm thử với quyền CREATE DATABASE, rồi chạy `dotnet test` trong backend. Test tạo database `bds_test_<guid>`, chạy executable Migration, dùng HTTP API thật qua TestServer và tự xóa database riêng khi kết thúc. Email được chặn trong bộ nhớ, không gửi tới người nhận thật.

Nếu không có biến này, các integration test workflow hiển thị Skipped; unit test và architecture test vẫn chạy. Có thể đặt `BDS_PDF_QA_DIR` tới thư mục tạm để giữ ba PDF phục vụ kiểm tra bố cục.
