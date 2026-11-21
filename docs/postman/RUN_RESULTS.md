# Kết quả chạy API

- Thời điểm: 2026-11-11 22:28 - 22:35 (+07), một iteration, trên database hiện tại
- Công cụ: Newman 6 chạy collection `Bds.Website.postman_collection.json`, base URL `http://localhost:8080` (Docker Compose, build lại từ mã hiện tại, đã apply đủ migration)
- Tổng: **397 lượt HTTP**, 682 assertion, **0 lỗi**, 0 request lỗi
- Thời lượng: 426s
- Số lượt lớn hơn 187 vì các request polling (KYC/PDF) được gửi lặp
- Token, OTP, mật khẩu không ghi trong file này

| Request | Method / đường dẫn | HTTP cuối | Số lượt | Assertion (lỗi) | TB ms |
| --- | --- | --- | --- | --- | --- |
| API-001 / Health check | GET `/health` | 200 | 1 | 3 (0) | 31 |
| API-002 / Tìm tin công khai không cần đăng nhập | GET `/api/v1/listings/public` | 200 | 1 | 3 (0) | 150 |
| API-003 / Thiếu JWT khi xem tài khoản | GET `/api/v1/auth/me` | 401 | 1 | 2 (0) | 16 |
| API-004 / JWT hỏng bị từ chối | GET `/api/v1/auth/me` | 401 | 1 | 2 (0) | 8 |
| API-005 / Đăng nhập sai mật khẩu | POST `/api/v1/auth/login` | 401 | 1 | 2 (0) | 682 |
| API-006 / Đăng nhập thiếu mật khẩu | POST `/api/v1/auth/login` | 400 | 1 | 3 (0) | 11 |
| API-007 / Đăng nhập Admin | POST `/api/v1/auth/login` | 200 | 1 | 3 (0) | 140 |
| API-008 / Thông tin Admin | GET `/api/v1/auth/me` | 200 | 1 | 3 (0) | 48 |
| API-009 / Đăng ký customer | POST `/api/v1/auth/register` | 201 | 1 | 3 (0) | 91 |
| API-010 / Đăng ký outsider | POST `/api/v1/auth/register` | 201 | 1 | 3 (0) | 52 |
| API-011 / Email trùng bị từ chối | POST `/api/v1/auth/register` | 409 | 1 | 3 (0) | 8 |
| API-012 / Đăng ký dữ liệu không hợp lệ | POST `/api/v1/auth/register` | 400 | 1 | 3 (0) | 2 |
| API-013 / Admin tạo agent | POST `/api/v1/users` | 201 | 1 | 2 (0) | 66 |
| API-014 / Admin tạo otherAgent | POST `/api/v1/users` | 201 | 1 | 2 (0) | 52 |
| API-015 / Đăng nhập customer | POST `/api/v1/auth/login` | 200 | 1 | 3 (0) | 51 |
| API-016 / Đăng nhập outsider | POST `/api/v1/auth/login` | 200 | 1 | 3 (0) | 67 |
| API-017 / Đăng nhập agent | POST `/api/v1/auth/login` | 200 | 1 | 3 (0) | 51 |
| API-018 / Đăng nhập otherAgent | POST `/api/v1/auth/login` | 200 | 1 | 3 (0) | 53 |
| API-019 / Customer không được tạo tài khoản quản trị | POST `/api/v1/users` | 403 | 1 | 2 (0) | 3 |
| API-020 / Admin không tự khóa mình | POST `/api/v1/users/01a12414-a784-7f75-97df-e3deb8c264a3/lock` | 422 | 1 | 3 (0) | 11 |
| API-021 / Khóa tài khoản thử outsider | POST `/api/v1/users/01a1cb39-3724-7df1-9bd2-87f7333ecb41/lock` | 204 | 1 | 2 (0) | 12 |
| API-022 / Tài khoản bị khóa không đăng nhập | POST `/api/v1/auth/login` | 403 | 1 | 2 (0) | 46 |
| API-023 / Mở khóa tài khoản thử outsider | POST `/api/v1/users/01a1cb39-3724-7df1-9bd2-87f7333ecb41/unlock` | 204 | 1 | 2 (0) | 14 |
| API-024 / Đăng nhập lại outsider sau mở khóa | POST `/api/v1/auth/login` | 200 | 1 | 2 (0) | 48 |
| API-025 / Chưa có hồ sơ Customer | GET `/api/v1/customers/me` | 404 | 1 | 3 (0) | 16 |
| API-026 / Tạo hồ sơ customer | PUT `/api/v1/customers/me` | 200 | 1 | 2 (0) | 61 |
| API-027 / Tạo hồ sơ outsider | PUT `/api/v1/customers/me` | 200 | 1 | 2 (0) | 8 |
| API-028 / Tạo hồ sơ agent | PUT `/api/v1/agents/me` | 200 | 1 | 2 (0) | 21 |
| API-029 / Tạo hồ sơ otherAgent | PUT `/api/v1/agents/me` | 200 | 1 | 2 (0) | 9 |
| API-030 / Xem hồ sơ Customer hiện tại | GET `/api/v1/customers/me` | 200 | 1 | 2 (0) | 4 |
| API-031 / Xem hồ sơ Agent hiện tại | GET `/api/v1/agents/me` | 200 | 1 | 2 (0) | 7 |
| API-032 / Admin tìm khách hàng | GET `/api/v1/customers` | 200 | 1 | 3 (0) | 19 |
| API-033 / Admin xem một khách hàng | GET `/api/v1/customers/01a1cb39-3a12-7cf0-a691-b70ce97f302c` | 200 | 1 | 2 (0) | 10 |
| API-034 / Agent không xem danh sách khách tùy ý | GET `/api/v1/customers` | 403 | 1 | 2 (0) | 3 |
| API-035 / Admin tìm môi giới | GET `/api/v1/agents` | 200 | 1 | 3 (0) | 18 |
| API-036 / Admin xem một môi giới | GET `/api/v1/agents/01a1cb39-3a77-7581-9c89-08e6295377a4` | 200 | 1 | 2 (0) | 9 |
| API-037 / Danh sách tỉnh công khai | GET `/api/v1/locations/provinces` | 200 | 1 | 3 (0) | 14 |
| API-038 / Danh sách quận theo tỉnh | GET `/api/v1/locations/provinces/01a12b55-0c36-78dd-b921-39a2862cb6c6/districts` | 200 | 1 | 3 (0) | 13 |
| API-039 / Dự án yêu cầu đăng nhập | GET `/api/v1/projects` | 401 | 1 | 2 (0) | 2 |
| API-040 / Customer không được tạo dự án | POST `/api/v1/projects` | 403 | 1 | 2 (0) | 3 |
| API-041 / Quận không thuộc tỉnh bị từ chối | POST `/api/v1/projects` | 422 | 1 | 3 (0) | 25 |
| API-042 / Tạo dự án | POST `/api/v1/projects` | 201 | 1 | 3 (0) | 23 |
| API-043 / Mã dự án trùng | POST `/api/v1/projects` | 409 | 1 | 3 (0) | 9 |
| API-044 / Tìm dự án theo mã | GET `/api/v1/projects` | 200 | 1 | 4 (0) | 19 |
| API-045 / Xem dự án | GET `/api/v1/projects/01a1cb39-3bc6-76b0-ab25-0ca2bedc2db4` | 200 | 1 | 2 (0) | 8 |
| API-046 / Cập nhật dự án | PUT `/api/v1/projects/01a1cb39-3bc6-76b0-ab25-0ca2bedc2db4` | 200 | 1 | 2 (0) | 20 |
| API-047 / Phân trang sai | GET `/api/v1/projects` | 400 | 1 | 3 (0) | 4 |
| API-048 / Dự án không tồn tại | GET `/api/v1/projects/10f06647-799b-4bcd-ab35-ef8f9a71fd8b` | 404 | 1 | 3 (0) | 4 |
| API-049 / Diện tích căn không hợp lệ | POST `/api/v1/properties` | 400 | 1 | 3 (0) | 15 |
| API-050 / Tạo căn sale | POST `/api/v1/properties` | 201 | 1 | 3 (0) | 18 |
| API-051 / Tạo căn rent | POST `/api/v1/properties` | 201 | 1 | 3 (0) | 7 |
| API-052 / Tạo căn temp | POST `/api/v1/properties` | 201 | 1 | 3 (0) | 6 |
| API-053 / Mã căn trùng trong dự án | POST `/api/v1/properties` | 409 | 1 | 3 (0) | 4 |
| API-054 / Cập nhật thông số căn bán | PUT `/api/v1/properties/01a1cb39-3c97-7554-bddf-51da47481f39` | 200 | 1 | 2 (0) | 16 |
| API-055 / Tìm căn trong dự án | GET `/api/v1/properties` | 200 | 1 | 3 (0) | 17 |
| API-056 / Xem căn bán | GET `/api/v1/properties/01a1cb39-3c97-7554-bddf-51da47481f39` | 200 | 1 | 3 (0) | 7 |
| API-057 / Không xóa dự án còn căn | DELETE `/api/v1/projects/01a1cb39-3bc6-76b0-ab25-0ca2bedc2db4` | 422 | 1 | 3 (0) | 12 |
| API-058 / Upload ảnh công khai | POST `/api/v1/storage/images` | 201 | 1 | 3 (0) | 30 |
| API-059 / Tải ảnh không cần JWT | GET `/api/v1/storage/images/11ecebce54434c1eadfee419a1e98b75.png` | 200 | 1 | 3 (0) | 10 |
| API-060 / Customer không upload ảnh tin | POST `/api/v1/storage/images` | 403 | 1 | 2 (0) | 2 |
| API-061 / Ảnh giả bị từ chối | POST `/api/v1/storage/images` | 422 | 1 | 3 (0) | 4 |
| API-062 / Tạo tin bán nháp | POST `/api/v1/listings` | 201 | 1 | 3 (0) | 32 |
| API-063 / Ẩn tin nháp với khách vãng lai | GET `/api/v1/listings/01a1cb39-3dbe-7ea8-bd28-85ad14f30f96` | 404 | 1 | 3 (0) | 10 |
| API-064 / Ẩn tin nháp với môi giới khác | GET `/api/v1/listings/01a1cb39-3dbe-7ea8-bd28-85ad14f30f96` | 404 | 1 | 3 (0) | 4 |
| API-065 / Admin xem tin nháp | GET `/api/v1/listings/01a1cb39-3dbe-7ea8-bd28-85ad14f30f96` | 200 | 1 | 2 (0) | 4 |
| API-066 / Môi giới khác không sửa tin | PUT `/api/v1/listings/01a1cb39-3dbe-7ea8-bd28-85ad14f30f96` | 403 | 1 | 2 (0) | 14 |
| API-067 / Customer không đăng tin | POST `/api/v1/listings` | 403 | 1 | 2 (0) | 2 |
| API-068 / Giá âm bị từ chối | POST `/api/v1/listings` | 400 | 1 | 3 (0) | 3 |
| API-069 / Gửi tin bán duyệt lần đầu | POST `/api/v1/listings/01a1cb39-3dbe-7ea8-bd28-85ad14f30f96/submit` | 200 | 1 | 3 (0) | 13 |
| API-070 / Tạo nháp thứ hai cùng căn | POST `/api/v1/listings` | 201 | 1 | 2 (0) | 7 |
| API-071 / Không gửi hai tin hoạt động cùng căn | POST `/api/v1/listings/01a1cb39-3e76-7467-9725-1f0e909780a4/submit` | 409 | 1 | 3 (0) | 6 |
| API-072 / Xóa nháp thử xung đột | DELETE `/api/v1/listings/01a1cb39-3e76-7467-9725-1f0e909780a4` | 204 | 1 | 2 (0) | 10 |
| API-073 / Từ chối cần lý do | POST `/api/v1/listings/01a1cb39-3dbe-7ea8-bd28-85ad14f30f96/reject` | 400 | 1 | 3 (0) | 9 |
| API-074 / Admin từ chối tin | POST `/api/v1/listings/01a1cb39-3dbe-7ea8-bd28-85ad14f30f96/reject` | 200 | 1 | 3 (0) | 8 |
| API-075 / Sửa tin bị từ chối về nháp | PUT `/api/v1/listings/01a1cb39-3dbe-7ea8-bd28-85ad14f30f96` | 200 | 1 | 3 (0) | 6 |
| API-076 / Gửi lại tin bán | POST `/api/v1/listings/01a1cb39-3dbe-7ea8-bd28-85ad14f30f96/submit` | 200 | 1 | 3 (0) | 5 |
| API-077 / Agent không tự duyệt | POST `/api/v1/listings/01a1cb39-3dbe-7ea8-bd28-85ad14f30f96/approve` | 403 | 1 | 2 (0) | 2 |
| API-078 / Admin duyệt tin bán | POST `/api/v1/listings/01a1cb39-3dbe-7ea8-bd28-85ad14f30f96/approve` | 200 | 1 | 3 (0) | 12 |
| API-079 / Sửa tin đã duyệt phải duyệt lại | PUT `/api/v1/listings/01a1cb39-3dbe-7ea8-bd28-85ad14f30f96` | 200 | 1 | 3 (0) | 7 |
| API-080 / Gửi duyệt sau chỉnh sửa | POST `/api/v1/listings/01a1cb39-3dbe-7ea8-bd28-85ad14f30f96/submit` | 200 | 1 | 3 (0) | 5 |
| API-081 / Duyệt lại tin bán | POST `/api/v1/listings/01a1cb39-3dbe-7ea8-bd28-85ad14f30f96/approve` | 200 | 1 | 3 (0) | 5 |
| API-082 / Khách xem tin đã duyệt | GET `/api/v1/listings/01a1cb39-3dbe-7ea8-bd28-85ad14f30f96` | 200 | 1 | 2 (0) | 4 |
| API-083 / Lọc giá yêu cầu chọn Sale/Rent | GET `/api/v1/listings/public` | 400 | 1 | 3 (0) | 4 |
| API-084 / Lọc tin bán công khai theo giá và dự án | GET `/api/v1/listings/public` | 200 | 1 | 4 (0) | 9 |
| API-085 / Agent xem tin của mình | GET `/api/v1/listings/mine` | 200 | 1 | 3 (0) | 11 |
| API-086 / Admin tìm tin toàn hệ thống | GET `/api/v1/listings` | 200 | 1 | 3 (0) | 12 |
| API-087 / Không xóa tin Approved | DELETE `/api/v1/listings/01a1cb39-3dbe-7ea8-bd28-85ad14f30f96` | 422 | 1 | 3 (0) | 4 |
| API-088 / Không xóa căn đang có tin hoạt động | DELETE `/api/v1/properties/01a1cb39-3c97-7554-bddf-51da47481f39` | 422 | 1 | 3 (0) | 8 |
| API-089 / Tạo tin thuê | POST `/api/v1/listings` | 201 | 1 | 2 (0) | 5 |
| API-090 / Gửi tin thuê | POST `/api/v1/listings/01a1cb39-3fe0-78d9-807e-fc0ea852579f/submit` | 200 | 1 | 2 (0) | 4 |
| API-091 / Duyệt tin thuê | POST `/api/v1/listings/01a1cb39-3fe0-78d9-807e-fc0ea852579f/approve` | 200 | 1 | 3 (0) | 5 |
| API-092 / Tạo tin thử đóng | POST `/api/v1/listings` | 201 | 1 | 2 (0) | 5 |
| API-093 / Gửi tin thử đóng | POST `/api/v1/listings/01a1cb39-400d-78b6-863d-0ad3a674be04/submit` | 200 | 1 | 2 (0) | 5 |
| API-094 / Duyệt tin thử đóng | POST `/api/v1/listings/01a1cb39-400d-78b6-863d-0ad3a674be04/approve` | 200 | 1 | 2 (0) | 4 |
| API-095 / Đóng tin thủ công | POST `/api/v1/listings/01a1cb39-400d-78b6-863d-0ad3a674be04/close` | 200 | 1 | 3 (0) | 12 |
| API-096 / Xóa mềm tin Closed | DELETE `/api/v1/listings/01a1cb39-400d-78b6-863d-0ad3a674be04` | 204 | 1 | 2 (0) | 5 |
| API-097 / Tin xóa mềm không còn hiển thị | GET `/api/v1/listings/01a1cb39-400d-78b6-863d-0ad3a674be04` | 404 | 1 | 3 (0) | 4 |
| API-098 / Xóa căn thử nghiệm không còn tin hoạt động | DELETE `/api/v1/properties/01a1cb39-3cc2-7c82-a4d7-f85bb1f99190` | 204 | 1 | 2 (0) | 5 |
| API-099 / Căn xóa mềm không còn hiển thị | GET `/api/v1/properties/01a1cb39-3cc2-7c82-a4d7-f85bb1f99190` | 404 | 1 | 3 (0) | 3 |
| API-100 / Tạo hợp đồng nháp trước KYC | POST `/api/v1/contracts` | 200 | 1 | 3 (0) | 47 |
| API-101 / Chưa có KYC đạt không gửi ký | POST `/api/v1/contracts/01a1cb39-40b8-73ec-adab-83ae71f08130/send` | 422 | 1 | 3 (0) | 20 |
| API-102 / Nộp KYC Customer | POST `/api/v1/kyc` | 200 | 1 | 3 (0) | 61 |
| API-103 / Customer khác không xem KYC | GET `/api/v1/kyc/01a1cb39-412e-76dc-8e80-18552c1c727c` | 404 | 1 | 3 (0) | 8 |
| API-104 / Agent không tải giấy tờ KYC | GET `/api/v1/kyc/01a1cb39-412e-76dc-8e80-18552c1c727c/document` | 404 | 1 | 3 (0) | 13 |
| API-105 / Customer tải giấy tờ của mình | GET `/api/v1/kyc/01a1cb39-412e-76dc-8e80-18552c1c727c/document` | 200 | 1 | 4 (0) | 6 |
| API-106 / Đợi KYC demo đạt | GET `/api/v1/kyc/01a1cb39-412e-76dc-8e80-18552c1c727c` | 200 | 1 | 3 (0) | 3 |
| API-107 / Admin tìm hồ sơ KYC | GET `/api/v1/kyc` | 200 | 1 | 3 (0) | 15 |
| API-108 / Agent chỉ xem trạng thái KYC khách trong giao dịch | GET `/api/v1/kyc/customers/01a1cb39-3a12-7cf0-a691-b70ce97f302c/status` | 200 | 1 | 3 (0) | 14 |
| API-109 / Callback KYC thiếu chữ ký hợp lệ | POST `/api/v1/kyc/callback` | 401 | 1 | 2 (0) | 10 |
| API-110 / Customer không tự duyệt KYC | POST `/api/v1/kyc/01a1cb39-412e-76dc-8e80-18552c1c727c/review` | 403 | 1 | 2 (0) | 2 |
| API-111 / Gửi hợp đồng giữ chỗ | POST `/api/v1/contracts/01a1cb39-40b8-73ec-adab-83ae71f08130/send` | 200 | 1 | 3 (0) | 12 |
| API-112 / Căn đã giữ chỗ | GET `/api/v1/properties/01a1cb39-3c97-7554-bddf-51da47481f39` | 200 | 1 | 3 (0) | 4 |
| API-113 / Không sửa tin đang có hợp đồng chờ ký | PUT `/api/v1/listings/01a1cb39-3dbe-7ea8-bd28-85ad14f30f96` | 422 | 1 | 3 (0) | 7 |
| API-114 / Hủy hợp đồng chờ ký | POST `/api/v1/contracts/01a1cb39-40b8-73ec-adab-83ae71f08130/cancel` | 200 | 1 | 3 (0) | 15 |
| API-115 / Hủy hợp đồng giải phóng căn | GET `/api/v1/properties/01a1cb39-3c97-7554-bddf-51da47481f39` | 200 | 1 | 3 (0) | 3 |
| API-116 / Tạo hợp đồng bán chính | POST `/api/v1/contracts` | 200 | 1 | 3 (0) | 6 |
| API-117 / Cập nhật nháp hợp đồng | PUT `/api/v1/contracts/01a1cb39-427a-7215-920d-b2da89870718` | 200 | 1 | 3 (0) | 18 |
| API-118 / Tạo hợp đồng tỷ lệ sai | POST `/api/v1/contracts` | 400 | 1 | 3 (0) | 3 |
| API-119 / Gửi hợp đồng bán chính | POST `/api/v1/contracts/01a1cb39-427a-7215-920d-b2da89870718/send` | 200 | 1 | 3 (0) | 9 |
| API-120 / Customer khác không xem hợp đồng | GET `/api/v1/contracts/01a1cb39-427a-7215-920d-b2da89870718` | 404 | 1 | 3 (0) | 8 |
| API-121 / Agent tìm hợp đồng phụ trách | GET `/api/v1/contracts` | 200 | 1 | 3 (0) | 18 |
| API-122 / Phiên bản cũ bị từ chối | POST `/api/v1/contracts/01a1cb39-427a-7215-920d-b2da89870718/send` | 409 | 1 | 3 (0) | 5 |
| API-123 / Agent không được ký thay hai bên | POST `/api/v1/contracts/01a1cb39-427a-7215-920d-b2da89870718/otp` | 403 | 1 | 2 (0) | 2 |
| API-124 / Yêu cầu và lấy OTP sale cho customer | GET `/api/v1/message/1D9rN4UP1ID5vSLwgDskoe` | 200 | 33 | 99 (0) | 6 |
| API-125 / OTP hình thức sai bị từ chối | POST `/api/v1/contracts/01a1cb39-427a-7215-920d-b2da89870718/sign` | 400 | 1 | 3 (0) | 26 |
| API-126 / Ký sale bằng customer | POST `/api/v1/contracts/01a1cb39-427a-7215-920d-b2da89870718/sign` | 200 | 1 | 3 (0) | 16 |
| API-127 / Không dùng lại OTP Customer | POST `/api/v1/contracts/01a1cb39-427a-7215-920d-b2da89870718/sign` | 422 | 1 | 3 (0) | 6 |
| API-128 / Yêu cầu và lấy OTP sale cho admin | GET `/api/v1/message/6OpHIqCLKHvM0MpUPiFBOR` | 200 | 32 | 96 (0) | 2 |
| API-129 / Ký sale bằng admin | POST `/api/v1/contracts/01a1cb39-427a-7215-920d-b2da89870718/sign` | 200 | 1 | 3 (0) | 19 |
| API-130 / Căn chuyển Sold | GET `/api/v1/properties/01a1cb39-3c97-7554-bddf-51da47481f39` | 200 | 1 | 3 (0) | 5 |
| API-131 / Tin bán đóng sau ký | GET `/api/v1/listings/01a1cb39-3dbe-7ea8-bd28-85ad14f30f96` | 200 | 1 | 3 (0) | 5 |
| API-132 / Tin đã bán không còn trong tìm kiếm công khai | GET `/api/v1/listings/public` | 200 | 1 | 3 (0) | 8 |
| API-133 / Hợp đồng Signed không được hủy | POST `/api/v1/contracts/01a1cb39-427a-7215-920d-b2da89870718/cancel` | 422 | 1 | 3 (0) | 7 |
| API-134 / Đợi PDF hợp đồng bán | GET `/api/v1/contracts/01a1cb39-427a-7215-920d-b2da89870718/pdf` | 200 | 31 | 65 (0) | 12 |
| API-135 / Customer khác không tải PDF bán | GET `/api/v1/contracts/01a1cb39-427a-7215-920d-b2da89870718/pdf` | 404 | 1 | 3 (0) | 7 |
| API-136 / Tìm khoản hoa hồng bán | GET `/api/v1/commissions` | 200 | 1 | 3 (0) | 28 |
| API-137 / Xem hoa hồng theo ID | GET `/api/v1/commissions/9abc377c-f0b6-491d-9e13-f0d0c3db727a` | 200 | 1 | 3 (0) | 14 |
| API-138 / Customer không xem hoa hồng môi giới | GET `/api/v1/commissions/9abc377c-f0b6-491d-9e13-f0d0c3db727a` | 404 | 1 | 3 (0) | 4 |
| API-139 / Agent không tự duyệt hoa hồng | POST `/api/v1/commissions/9abc377c-f0b6-491d-9e13-f0d0c3db727a/approve` | 403 | 1 | 2 (0) | 2 |
| API-140 / Admin duyệt hoa hồng | POST `/api/v1/commissions/9abc377c-f0b6-491d-9e13-f0d0c3db727a/approve` | 200 | 1 | 3 (0) | 15 |
| API-141 / Chi hoa hồng cần tham chiếu | POST `/api/v1/commissions/9abc377c-f0b6-491d-9e13-f0d0c3db727a/pay` | 400 | 1 | 3 (0) | 11 |
| API-142 / Admin ghi nhận đã chi hoa hồng | POST `/api/v1/commissions/9abc377c-f0b6-491d-9e13-f0d0c3db727a/pay` | 200 | 1 | 3 (0) | 6 |
| API-143 / Không hủy hoa hồng đã chi | POST `/api/v1/commissions/9abc377c-f0b6-491d-9e13-f0d0c3db727a/cancel` | 422 | 1 | 3 (0) | 12 |
| API-144 / Tạo hóa đơn đợt 1 | POST `/api/v1/invoices` | 200 | 1 | 3 (0) | 19 |
| API-145 / Mã hóa đơn trùng | POST `/api/v1/invoices` | 409 | 1 | 3 (0) | 4 |
| API-146 / Số tiền hóa đơn không hợp lệ | POST `/api/v1/invoices` | 400 | 1 | 3 (0) | 3 |
| API-147 / Sửa hóa đơn nháp | PUT `/api/v1/invoices/01a1cb3c-06f6-7c6d-8015-3879524fe454` | 200 | 1 | 3 (0) | 13 |
| API-148 / Agent không phát hành hóa đơn | POST `/api/v1/invoices/01a1cb3c-06f6-7c6d-8015-3879524fe454/issue` | 403 | 1 | 2 (0) | 2 |
| API-149 / Admin phát hành hóa đơn | POST `/api/v1/invoices/01a1cb3c-06f6-7c6d-8015-3879524fe454/issue` | 200 | 1 | 3 (0) | 11 |
| API-150 / Không sửa hóa đơn đã phát hành | PUT `/api/v1/invoices/01a1cb3c-06f6-7c6d-8015-3879524fe454` | 422 | 1 | 3 (0) | 3 |
| API-151 / Thanh toán bằng phiên bản cũ bị từ chối | POST `/api/v1/invoices/01a1cb3c-06f6-7c6d-8015-3879524fe454/pay` | 409 | 1 | 3 (0) | 10 |
| API-152 / Ghi nhận hóa đơn đã thanh toán | POST `/api/v1/invoices/01a1cb3c-06f6-7c6d-8015-3879524fe454/pay` | 200 | 1 | 3 (0) | 4 |
| API-153 / Customer tìm hóa đơn của mình | GET `/api/v1/invoices` | 200 | 1 | 3 (0) | 16 |
| API-154 / Customer xem hóa đơn | GET `/api/v1/invoices/01a1cb3c-06f6-7c6d-8015-3879524fe454` | 200 | 1 | 3 (0) | 6 |
| API-155 / Đợi PDF hóa đơn | GET `/api/v1/invoices/01a1cb3c-06f6-7c6d-8015-3879524fe454/pdf` | 200 | 30 | 62 (0) | 11 |
| API-156 / Customer khác không tải PDF hóa đơn | GET `/api/v1/invoices/01a1cb3c-06f6-7c6d-8015-3879524fe454/pdf` | 404 | 1 | 3 (0) | 8 |
| API-157 / Không hủy hóa đơn đã thanh toán | POST `/api/v1/invoices/01a1cb3c-06f6-7c6d-8015-3879524fe454/cancel` | 422 | 1 | 3 (0) | 20 |
| API-158 / Hóa đơn không tạo thêm hoa hồng | GET `/api/v1/commissions` | 200 | 1 | 3 (0) | 9 |
| API-159 / Tạo hóa đơn đợt 2 để thử hủy | POST `/api/v1/invoices` | 200 | 1 | 2 (0) | 6 |
| API-160 / Hủy hóa đơn nháp | POST `/api/v1/invoices/01a1cb3c-ee7e-799c-8326-df773319f4cb/cancel` | 200 | 1 | 3 (0) | 6 |
| API-161 / Tạo hợp đồng thuê | POST `/api/v1/contracts` | 200 | 1 | 3 (0) | 8 |
| API-162 / Gửi hợp đồng thuê ký | POST `/api/v1/contracts/01a1cb3c-eea2-71ff-b114-56f15f852288/send` | 200 | 1 | 3 (0) | 9 |
| API-163 / Yêu cầu và lấy OTP rent cho customer | GET `/api/v1/message/1G4XGclIPew3yjWkJxfwk4` | 200 | 33 | 99 (0) | 4 |
| API-164 / Ký rent bằng customer | POST `/api/v1/contracts/01a1cb3c-eea2-71ff-b114-56f15f852288/sign` | 200 | 1 | 3 (0) | 19 |
| API-165 / Yêu cầu và lấy OTP rent cho admin | GET `/api/v1/message/4yay15aalyzQ25DQHv0mWb` | 200 | 32 | 96 (0) | 2 |
| API-166 / Ký rent bằng admin | POST `/api/v1/contracts/01a1cb3c-eea2-71ff-b114-56f15f852288/sign` | 200 | 1 | 3 (0) | 18 |
| API-167 / Căn chuyển Rented | GET `/api/v1/properties/01a1cb39-3cb3-7c5c-a752-385761b0e75d` | 200 | 1 | 3 (0) | 3 |
| API-168 / Hoa hồng thuê tính theo tổng 12 tháng | GET `/api/v1/commissions` | 200 | 1 | 3 (0) | 9 |
| API-169 / Hủy khoản hoa hồng thuê còn Pending | POST `/api/v1/commissions/185aa184-2179-4eb1-aff1-f58c473512cf/cancel` | 200 | 1 | 3 (0) | 7 |
| API-170 / Chưa hết hạn thuê không giải phóng căn | POST `/api/v1/contracts/01a1cb3c-eea2-71ff-b114-56f15f852288/release-rental` | 422 | 1 | 3 (0) | 15 |
| API-171 / Agent không trả căn thay Admin | POST `/api/v1/contracts/01a1cb3c-eea2-71ff-b114-56f15f852288/release-rental` | 403 | 1 | 2 (0) | 3 |
| API-172 / Đợi PDF hợp đồng thuê | GET `/api/v1/contracts/01a1cb3c-eea2-71ff-b114-56f15f852288/pdf` | 200 | 31 | 64 (0) | 12 |
| API-173 / Customer không mở phiên dashboard | POST `/api/v1/jobs/dashboard-session` | 403 | 1 | 2 (0) | 6 |
| API-174 / Admin mở phiên dashboard | POST `/api/v1/jobs/dashboard-session` | 204 | 1 | 3 (0) | 17 |
| API-175 / Admin xem dashboard bằng JWT | GET `/hangfire` | 200 | 1 | 3 (0) | 65 |
| API-176 / Admin đóng phiên dashboard | DELETE `/api/v1/jobs/dashboard-session` | 204 | 1 | 2 (0) | 4 |
| API-177 / Dashboard ẩn danh bị chặn | GET `/hangfire` | 401 | 1 | 2 (0) | 3 |
| API-178 / Không tìm thấy contracts | GET `/api/v1/contracts/10f06647-799b-4bcd-ab35-ef8f9a71fd8b` | 404 | 1 | 3 (0) | 4 |
| API-179 / Không tìm thấy commissions | GET `/api/v1/commissions/10f06647-799b-4bcd-ab35-ef8f9a71fd8b` | 404 | 1 | 3 (0) | 3 |
| API-180 / Không tìm thấy invoices | GET `/api/v1/invoices/10f06647-799b-4bcd-ab35-ef8f9a71fd8b` | 404 | 1 | 3 (0) | 4 |
| API-181 / Không tìm thấy kyc | GET `/api/v1/kyc/10f06647-799b-4bcd-ab35-ef8f9a71fd8b` | 404 | 1 | 3 (0) | 4 |
| API-182 / Danh sách workflow giới hạn pageSize | GET `/api/v1/contracts` | 400 | 1 | 3 (0) | 4 |
