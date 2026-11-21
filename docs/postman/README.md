# Postman collection Bds.Website

Bộ file gồm:

- `Bds.Website.postman_collection.json`: 206 request, có script kiểm tra kết quả và lưu token/ID/version.
- `local.postman_environment.json`: cấu hình mẫu, không chứa mật khẩu Admin hoặc token thật.
- `fixtures/sample.png`: ảnh 1x1 giả lập cho upload ảnh/KYC.
- `fixtures/not-an-image.png`: tệp cố ý sai nội dung để kiểm tra nhận diện định dạng.
- `fixtures/import-projects-invalid.csv`: tệp nhập dự án có lỗi ở cả 3 dòng, dùng để kiểm tra từ chối toàn bộ; chạy lại nhiều lần không tạo dữ liệu.
- [API_TEST_CASES.md](../API_TEST_CASES.md): 206 ca trong collection, 38 ca bổ sung và bảng đối chiếu 84 endpoint/action.

## Chuẩn bị API

API phải có đủ migration mới và dữ liệu nền tỉnh/quận/quyền/Admin. Không thể dùng container API cũ chưa build lại để kiểm tra các route KYC/hợp đồng/hóa đơn.

Dùng môi trường thử riêng. Collection tự tạo dữ liệu theo runTag, không cần seed 2.000 bản ghi. Tài khoản và giao dịch đã ký được giữ lại; không có cơ chế dọn sạch toàn bộ qua API hiện tại.

Cấu hình chạy local theo README dự án; Migration là executable duy nhất apply migration và seed. Chỉ chạy Migration với connection string của database bạn định dùng để thử.

## Import và chạy bằng Postman

1. Import collection và environment JSON.
2. Chọn environment **Bds.Website | Local**.
3. Điền các giá trị local của bạn:

   | Biến | Giá trị |
   | --- | --- |
   | baseUrl | `http://localhost:5080` khi chạy dotnet local; `http://localhost:8080` khi chạy Compose |
   | adminEmail | Tài khoản Admin đã seed; mặc định mẫu là `admin@bds.local`, cấu hình chạy Migration local có thể dùng email khác |
   | adminPassword | Nhập ở máy của bạn, file mẫu để trống |
   | testPassword | Mật khẩu công khai chỉ dùng cho tài khoản thử mới: `DemoApi@123456` |
   | mailpitBaseUrl | `http://localhost:8025`, không thêm dấu gạch chéo cuối |
   | jobWaitMs | `180000`: giới hạn chờ KYC/PDF/OTP mỗi bước |
   | pollDelayMs | `2000`: khoảng chờ giữa các lượt polling |
   | runManual | `false` cho lần chạy toàn bộ thông thường |

4. Trong Postman desktop, Settings > General > Working directory, chọn đường dẫn tuyệt đối tới `docs/postman` của checkout này. Các file multipart dùng đường dẫn tương đối `fixtures/sample.png`. Không cần bật đọc file ngoài working directory. Web app cần Desktop Agent để gọi localhost và gửi file.
5. Mở **Run collection**, chạy tuần tự từ folder 00 tới 09, một iteration. Folder 90 tự bỏ qua khi runManual=false.
6. Cho phép script chạy ít nhất 210 giây trong cài đặt timeout tương ứng. Một lượt toàn bộ có thể mất vài phút vì scheduler Hangfire quét mỗi phút.
7. Xem các assertion trong kết quả chạy. Một request lỗi sẽ dừng luồng để tránh các ca phía sau chạy trên ID/token thiếu.

Khi chỉ bấm **Send**, điều hướng `setNextRequest` không tự lặp request polling; nếu KYC/PDF chưa xong, gửi lại thủ công. Mailpit polling trong script của request OTP vẫn chờ bất đồng bộ đến khi tìm được thư phù hợp.

## Chạy bằng Newman

Từ thư mục repo, sau khi đã cài Node.js và Newman:

```bash
newman run docs/postman/Bds.Website.postman_collection.json \
  -e docs/postman/local.postman_environment.json \
  --working-dir docs/postman \
  --timeout-script 210000 \
  --timeout-request 15000 \
  --timeout 900000
```

File environment mẫu cố ý không có adminPassword. Tạo một bản sao environment ở ngoài repo, nhập cấu hình local và truyền đường dẫn bản sao vào `-e`. Không commit hoặc chia sẻ bản sao có mật khẩu, token hoặc OTP. Không bật export environment/collection đã được điền token trong kết quả chia sẻ.

Collection không yêu cầu gọi Postman API, API key hoặc đăng nhập tài khoản Postman để chạy Newman. Script HMAC callback thủ công dùng crypto-js có sẵn trong sandbox.

## Các thư mục

| Folder | Phạm vi |
| --- | --- |
| 00 | Health, JWT, đăng ký/đăng nhập, tạo và khóa/mở khóa tài khoản thử |
| 01 | Profile Customer/Agent, quyền xem hồ sơ, tỉnh/quận |
| 02 | Tạo/sửa/tìm dự án và căn, validation, trùng mã, chặn xóa quan hệ |
| 03 | Upload/tải ảnh, quyền tin đăng, gửi duyệt/từ chối/duyệt lại, tìm công khai, đóng và xóa mềm |
| 04 | Giấy tờ KYC riêng tư, chờ demo Approved, callback sai, nháp/gửi/hủy hợp đồng và giải phóng căn |
| 05 | OTP Customer/Admin, ký hai bên, kiểm tra Sold/Closed và tải PDF hợp đồng |
| 06 | Hoa hồng bán, duyệt/chi, hóa đơn nhiều đợt, version, PDF và chặn sửa/hủy sai trạng thái |
| 07 | Hợp đồng thuê, công thức hoa hồng theo số tháng, hủy hoa hồng và chặn trả căn trước hạn |
| 08 | Phiên dashboard Admin, quyền truy cập và ID không tồn tại |
| 90 | Review KYC Pending, OTP hết hạn, thuê đã hết hạn, callback HMAC đúng và OpenAPI |

Folder 90 không phải một luồng có thể chạy chung từ đầu tới cuối bằng một manualId: mỗi ca có loại ID và điều kiện chuẩn bị khác nhau. Chỉ chọn request cần thử, đặt runManual=true rồi điền manualId/manualVersion/manualOtp tương ứng. Sau khi thử, trả runManual=false.

## OTP và tác vụ nền

Request OTP đợi đúng thư trong Mailpit theo email, ID hợp đồng và thời điểm yêu cầu. Không chọn một mã 6 chữ số bất kỳ từ inbox. Nếu không tìm được thư trong jobWaitMs, test thất bại và dừng.

Nếu không dùng Mailpit, chạy riêng từng request OTP rồi tự lấy mã từ hộp thư và điền biến saleCustomerOtp/saleAdminOtp hoặc rentCustomerOtp/rentAdminOtp trước khi gửi request ký. Script tự động lấy OTP trong bản collection này phục vụ Mailpit local.

PDF/KYC polling chỉ là chờ tác vụ nền, không bỏ qua lỗi API: 500 luôn thất bại; hết thời hạn chờ cũng thất bại. Các response 409 chỉ được chấp nhận tạm thời ở request chờ PDF.

## Ca thủ công và khoảng thiếu

- Admin review KYC cần hồ sơ vẫn Pending; demo có thể xử lý trước, nên xem lại trạng thái/version ngay trước khi gửi.
- Callback HMAC: cấu hình Kyc:CallbackKey ở API, điền cùng khóa vào callbackKey của environment local; manualId là ID KYC. Script tự ký timestamp/body; request API không cần JWT.
- Thử OTP hết hạn cần mã đã phát hành, chờ quá 5 phút; manualId là ID contract, manualVersion là phiên bản nội dung và manualOtp là mã cũ.
- Trả căn thuê thành công cần hợp đồng Signed đã hết thời hạn; không sửa ngày của giao dịch thật chỉ để kiểm thử.
- OpenAPI chỉ có khi API ở Development; Compose mẫu dùng Production nên route có thể không tồn tại.
- Tranh chấp đồng thời, rollback khi lỗi DB, giới hạn OTP, kiểm tra hash tệp và retry job có hướng dẫn bổ sung trong danh sách test. Chúng không được đánh dấu đã tự động kiểm chứng chỉ vì collection chạy qua.
- Hệ thống hiện chưa thu hồi JWT đã cấp khi tài khoản bị khóa. Bộ mặc định chỉ kiểm tra đăng nhập bị chặn sau khóa; ca dùng JWT cũ được ghi riêng như khoảng thiếu, không thay kỳ vọng bảo mật để làm test xanh.

## Tài liệu định dạng và runner

Collection theo [JSON Schema v2.1 chính thức](https://schema.getpostman.com/json/collection/v2.1.0/collection.json). Việc điều hướng/lặp request dựa trên [Collection Runner workflows](https://learning.postman.com/docs/tests-and-scripts/running-collections/building-workflows/). Đường dẫn fixture tuân theo [Postman working directory](https://learning.postman.com/docs/getting-started/installation/settings/working-directory); tùy chọn CLI theo [Newman command reference](https://learning.postman.com/docs/collections/using-newman-cli/newman-options).

## Kết quả kiểm chứng ngày 06/11/2026

- Newman 6.2.2 chạy trên API local với database PostgreSQL tạm, apply migration và seed bằng Bds.Migration: **182 ca tự động đạt, 708 assertion đạt, 0 lỗi**, thời gian khoảng 7 phút 32 giây. Tổng 410 lượt HTTP bao gồm polling và truy vấn Mailpit.
- 5 ca thủ công được skip đúng khi runManual=false; chưa kiểm chứng kết quả nghiệp vụ của các ca này. 35 ca bổ sung chưa được chạy đầy đủ trong lượt Newman.
- Collection hợp lệ theo JSON Schema v2.1 chính thức; 199 khối script kiểm tra cú pháp đạt.
- `cd backend && dotnet build -warnaserror`: đạt, 0 cảnh báo và 0 lỗi.
- `cd backend && dotnet test`: 88 test đạt (66 architecture, 14 unit, 8 integration), 0 bỏ qua.
- `docker compose --env-file .env.example config --quiet`: đạt.

Database tạm đã được xóa sau kiểm thử; lượt chạy này không apply migration hoặc seed vào database chính.
