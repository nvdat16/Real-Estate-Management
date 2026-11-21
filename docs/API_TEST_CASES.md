# Danh sách kiểm thử API Bds.Website

Danh sách đối chiếu với controller và Host hiện tại. Collection: [Bds.Website.postman_collection.json](postman/Bds.Website.postman_collection.json); environment: [local.postman_environment.json](postman/local.postman_environment.json); [cách chạy](postman/README.md).

Có **206 request**, gồm **201 request tự động** theo thứ tự 00-09 và **5 request thủ công có điều kiện** ở folder 90. Các request polling có thể chạy lặp nên số lượt HTTP thực tế lớn hơn 206. Đây là bộ kiểm thử API hiện có, không bao gồm endpoint chưa được triển khai.

## Điều kiện chuẩn bị

1. API đã build, executable Bds.Migration đã apply đủ migration và seed tỉnh/quận/quyền/Admin.
2. Dùng database thử riêng. Collection tạo tài khoản, dự án, căn, tin, KYC, hợp đồng và hóa đơn mới theo runTag; không tự xóa giao dịch đã ký. API chưa có xóa tài khoản nên không thể hoàn tác toàn bộ dữ liệu bằng collection.
3. Chọn environment, nhập adminEmail/adminPassword đúng tài khoản Admin. Tài khoản tạo trong collection dùng mật khẩu demo testPassword.
4. Mailpit và Hangfire đang chạy. Bật Postman Desktop Agent/desktop app và chọn working directory docs/postman để gửi file fixtures/sample.png.
5. Chạy cả collection từ folder 00; chạy riêng từng folder yêu cầu biến từ folder trước. Đặt runManual=false cho luồng mặc định. Đối với Newman dùng --timeout-script 210000.

## Quy ước kiểm tra

- Mỗi request kiểm tra đúng HTTP dự kiến và không chấp nhận 5xx. Những lỗi 400/404/409/422 cần ProblemDetails có title.
- Request thành công tự lưu token, ID và version, không dùng ID cố định có thể đụng dữ liệu thật.
- KYC/PDF được polling tối đa jobWaitMs, chờ pollDelayMs giữa các lượt. Chấp nhận 409 tạm thời chỉ khi chờ PDF; hết thời hạn thì test thất bại và dừng luồng.
- OTP lấy từ Mailpit theo đúng địa chỉ người nhận, ID hợp đồng và thời điểm yêu cầu; không ghi token/OTP vào console.
- Những thao tác nghiệp vụ có version dùng đúng số phiên bản mới nhất; có ca riêng thử phiên bản cũ.
- Phân biệt lỗi quyền theo policy (403) với che giấu bản ghi ngoài phạm vi (404).
- Body, query, header, file và assertion cụ thể nằm trong request cùng ID trong collection. Không coi các ca thủ công bị skip là đã chạy đạt.

## Các request trong collection


### 00 | Chuẩn bị và xác thực

| ID | Ca kiểm thử | Method / endpoint | Vai trò | HTTP | Cách chạy |
| --- | --- | --- | --- | --- | --- |
| API-001 | Health check | GET `/health` | Ẩn danh | 200 | Tự động |
| API-002 | Tìm tin công khai không cần đăng nhập | GET `/api/v1/listings/public` | Ẩn danh | 200 | Tự động |
| API-003 | Thiếu JWT khi xem tài khoản | GET `/api/v1/auth/me` | Ẩn danh | 401 | Tự động |
| API-004 | JWT hỏng bị từ chối | GET `/api/v1/auth/me` | Ẩn danh | 401 | Tự động |
| API-005 | Đăng nhập sai mật khẩu | POST `/api/v1/auth/login` | Ẩn danh | 401 | Tự động |
| API-006 | Đăng nhập thiếu mật khẩu | POST `/api/v1/auth/login` | Ẩn danh | 400 | Tự động |
| API-007 | Đăng nhập Admin | POST `/api/v1/auth/login` | Ẩn danh | 200 | Tự động |
| API-008 | Thông tin Admin | GET `/api/v1/auth/me` | Admin | 200 | Tự động |
| API-009 | Đăng ký customer | POST `/api/v1/auth/register` | Ẩn danh | 201 | Tự động |
| API-010 | Đăng ký outsider | POST `/api/v1/auth/register` | Ẩn danh | 201 | Tự động |
| API-011 | Email trùng bị từ chối | POST `/api/v1/auth/register` | Ẩn danh | 409 | Tự động |
| API-012 | Đăng ký dữ liệu không hợp lệ | POST `/api/v1/auth/register` | Ẩn danh | 400 | Tự động |
| API-013 | Admin tạo agent | POST `/api/v1/users` | Admin | 201 | Tự động |
| API-014 | Admin tạo otherAgent | POST `/api/v1/users` | Admin | 201 | Tự động |
| API-015 | Đăng nhập customer | POST `/api/v1/auth/login` | Ẩn danh | 200 | Tự động |
| API-016 | Đăng nhập outsider | POST `/api/v1/auth/login` | Ẩn danh | 200 | Tự động |
| API-017 | Đăng nhập agent | POST `/api/v1/auth/login` | Ẩn danh | 200 | Tự động |
| API-018 | Đăng nhập otherAgent | POST `/api/v1/auth/login` | Ẩn danh | 200 | Tự động |
| API-019 | Customer không được tạo tài khoản quản trị | POST `/api/v1/users` | Customer | 403 | Tự động |
| API-020 | Admin không tự khóa mình | POST `/api/v1/users/{{adminUserId}}/lock` | Admin | 422 | Tự động |
| API-021 | Khóa tài khoản thử outsider | POST `/api/v1/users/{{outsiderUserId}}/lock` | Admin | 204 | Tự động |
| API-022 | Tài khoản bị khóa không đăng nhập | POST `/api/v1/auth/login` | Ẩn danh | 403 | Tự động |
| API-023 | Mở khóa tài khoản thử outsider | POST `/api/v1/users/{{outsiderUserId}}/unlock` | Admin | 204 | Tự động |
| API-024 | Đăng nhập lại outsider sau mở khóa | POST `/api/v1/auth/login` | Ẩn danh | 200 | Tự động |

### 01 | Hồ sơ và địa điểm

| ID | Ca kiểm thử | Method / endpoint | Vai trò | HTTP | Cách chạy |
| --- | --- | --- | --- | --- | --- |
| API-025 | Chưa có hồ sơ Customer | GET `/api/v1/customers/me` | Customer | 404 | Tự động |
| API-026 | Tạo hồ sơ customer | PUT `/api/v1/customers/me` | Customer | 200 | Tự động |
| API-027 | Tạo hồ sơ outsider | PUT `/api/v1/customers/me` | Customer khác | 200 | Tự động |
| API-028 | Tạo hồ sơ agent | PUT `/api/v1/agents/me` | Agent | 200 | Tự động |
| API-029 | Tạo hồ sơ otherAgent | PUT `/api/v1/agents/me` | Agent khác | 200 | Tự động |
| API-030 | Xem hồ sơ Customer hiện tại | GET `/api/v1/customers/me` | Customer | 200 | Tự động |
| API-031 | Xem hồ sơ Agent hiện tại | GET `/api/v1/agents/me` | Agent | 200 | Tự động |
| API-032 | Admin tìm khách hàng | GET `/api/v1/customers?page=1&pageSize=20` | Admin | 200 | Tự động |
| API-033 | Admin xem một khách hàng | GET `/api/v1/customers/{{customerId}}` | Admin | 200 | Tự động |
| API-034 | Agent không xem danh sách khách tùy ý | GET `/api/v1/customers` | Agent | 403 | Tự động |
| API-035 | Admin tìm môi giới | GET `/api/v1/agents?page=1&pageSize=20` | Admin | 200 | Tự động |
| API-036 | Admin xem một môi giới | GET `/api/v1/agents/{{agentId}}` | Admin | 200 | Tự động |
| API-037 | Danh sách tỉnh công khai | GET `/api/v1/locations/provinces` | Ẩn danh | 200 | Tự động |
| API-038 | Danh sách quận theo tỉnh | GET `/api/v1/locations/provinces/{{provinceId}}/districts` | Ẩn danh | 200 | Tự động |

### 02 | Dự án và căn hộ

| ID | Ca kiểm thử | Method / endpoint | Vai trò | HTTP | Cách chạy |
| --- | --- | --- | --- | --- | --- |
| API-039 | Dự án yêu cầu đăng nhập | GET `/api/v1/projects` | Ẩn danh | 401 | Tự động |
| API-040 | Customer không được tạo dự án | POST `/api/v1/projects` | Customer | 403 | Tự động |
| API-041 | Quận không thuộc tỉnh bị từ chối | POST `/api/v1/projects` | Admin | 422 | Tự động |
| API-042 | Tạo dự án | POST `/api/v1/projects` | Admin | 201 | Tự động |
| API-043 | Mã dự án trùng | POST `/api/v1/projects` | Admin | 409 | Tự động |
| API-044 | Tìm dự án theo mã | GET `/api/v1/projects?keyword=PM-{{runTag}}&sortBy=code&page=1&pageSize=10` | Admin | 200 | Tự động |
| API-045 | Xem dự án | GET `/api/v1/projects/{{projectId}}` | Admin | 200 | Tự động |
| API-046 | Cập nhật dự án | PUT `/api/v1/projects/{{projectId}}` | Admin | 200 | Tự động |
| API-047 | Phân trang sai | GET `/api/v1/projects?page=0` | Admin | 400 | Tự động |
| API-048 | Dự án không tồn tại | GET `/api/v1/projects/{{unknownId}}` | Admin | 404 | Tự động |
| API-049 | Diện tích căn không hợp lệ | POST `/api/v1/properties` | Admin | 400 | Tự động |
| API-050 | Tạo căn sale | POST `/api/v1/properties` | Admin | 201 | Tự động |
| API-051 | Tạo căn rent | POST `/api/v1/properties` | Admin | 201 | Tự động |
| API-052 | Tạo căn temp | POST `/api/v1/properties` | Admin | 201 | Tự động |
| API-053 | Mã căn trùng trong dự án | POST `/api/v1/properties` | Admin | 409 | Tự động |
| API-054 | Cập nhật thông số căn bán | PUT `/api/v1/properties/{{salePropertyId}}` | Admin | 200 | Tự động |
| API-055 | Tìm căn trong dự án | GET `/api/v1/properties?projectId={{projectId}}&sortBy=area&descending=false` | Agent | 200 | Tự động |
| API-056 | Xem căn bán | GET `/api/v1/properties/{{salePropertyId}}` | Agent | 200 | Tự động |
| API-057 | Không xóa dự án còn căn | DELETE `/api/v1/projects/{{projectId}}` | Admin | 422 | Tự động |

### 03 | Storage và tin đăng

| ID | Ca kiểm thử | Method / endpoint | Vai trò | HTTP | Cách chạy |
| --- | --- | --- | --- | --- | --- |
| API-058 | Upload ảnh công khai | POST `/api/v1/storage/images` | Agent | 201 | Tự động |
| API-059 | Tải ảnh không cần JWT | GET `/api/v1/storage/images/{{imageKey}}` | Ẩn danh | 200 | Tự động |
| API-060 | Customer không upload ảnh tin | POST `/api/v1/storage/images` | Customer | 403 | Tự động |
| API-061 | Ảnh giả bị từ chối | POST `/api/v1/storage/images` | Agent | 422 | Tự động |
| API-062 | Tạo tin bán nháp | POST `/api/v1/listings` | Agent | 201 | Tự động |
| API-063 | Ẩn tin nháp với khách vãng lai | GET `/api/v1/listings/{{saleListingId}}` | Ẩn danh | 404 | Tự động |
| API-064 | Ẩn tin nháp với môi giới khác | GET `/api/v1/listings/{{saleListingId}}` | Agent khác | 404 | Tự động |
| API-065 | Admin xem tin nháp | GET `/api/v1/listings/{{saleListingId}}` | Admin | 200 | Tự động |
| API-066 | Môi giới khác không sửa tin | PUT `/api/v1/listings/{{saleListingId}}` | Agent khác | 403 | Tự động |
| API-067 | Customer không đăng tin | POST `/api/v1/listings` | Customer | 403 | Tự động |
| API-068 | Giá âm bị từ chối | POST `/api/v1/listings` | Agent | 400 | Tự động |
| API-069 | Gửi tin bán duyệt lần đầu | POST `/api/v1/listings/{{saleListingId}}/submit` | Agent | 200 | Tự động |
| API-070 | Tạo nháp thứ hai cùng căn | POST `/api/v1/listings` | Agent | 201 | Tự động |
| API-071 | Không gửi hai tin hoạt động cùng căn | POST `/api/v1/listings/{{duplicateListingId}}/submit` | Agent | 409 | Tự động |
| API-072 | Xóa nháp thử xung đột | DELETE `/api/v1/listings/{{duplicateListingId}}` | Agent | 204 | Tự động |
| API-073 | Từ chối cần lý do | POST `/api/v1/listings/{{saleListingId}}/reject` | Admin | 400 | Tự động |
| API-074 | Admin từ chối tin | POST `/api/v1/listings/{{saleListingId}}/reject` | Admin | 200 | Tự động |
| API-075 | Sửa tin bị từ chối về nháp | PUT `/api/v1/listings/{{saleListingId}}` | Agent | 200 | Tự động |
| API-076 | Gửi lại tin bán | POST `/api/v1/listings/{{saleListingId}}/submit` | Agent | 200 | Tự động |
| API-077 | Agent không tự duyệt | POST `/api/v1/listings/{{saleListingId}}/approve` | Agent | 403 | Tự động |
| API-078 | Admin duyệt tin bán | POST `/api/v1/listings/{{saleListingId}}/approve` | Admin | 200 | Tự động |
| API-079 | Sửa tin đã duyệt phải duyệt lại | PUT `/api/v1/listings/{{saleListingId}}` | Agent | 200 | Tự động |
| API-080 | Gửi duyệt sau chỉnh sửa | POST `/api/v1/listings/{{saleListingId}}/submit` | Agent | 200 | Tự động |
| API-081 | Duyệt lại tin bán | POST `/api/v1/listings/{{saleListingId}}/approve` | Admin | 200 | Tự động |
| API-082 | Khách xem tin đã duyệt | GET `/api/v1/listings/{{saleListingId}}` | Ẩn danh | 200 | Tự động |
| API-083 | Lọc giá yêu cầu chọn Sale/Rent | GET `/api/v1/listings/public?minPrice=1` | Ẩn danh | 400 | Tự động |
| API-084 | Lọc tin bán công khai theo giá và dự án | GET `/api/v1/listings/public?type=Sale&projectId={{projectId}}&minPrice=1&maxPrice=2000000000&sortBy=price` | Ẩn danh | 200 | Tự động |
| API-085 | Agent xem tin của mình | GET `/api/v1/listings/mine` | Agent | 200 | Tự động |
| API-086 | Admin tìm tin toàn hệ thống | GET `/api/v1/listings?status=Approved` | Admin | 200 | Tự động |
| API-087 | Không xóa tin Approved | DELETE `/api/v1/listings/{{saleListingId}}` | Agent | 422 | Tự động |
| API-088 | Không xóa căn đang có tin hoạt động | DELETE `/api/v1/properties/{{salePropertyId}}` | Admin | 422 | Tự động |
| API-089 | Tạo tin thuê | POST `/api/v1/listings` | Agent | 201 | Tự động |
| API-090 | Gửi tin thuê | POST `/api/v1/listings/{{rentListingId}}/submit` | Agent | 200 | Tự động |
| API-091 | Duyệt tin thuê | POST `/api/v1/listings/{{rentListingId}}/approve` | Admin | 200 | Tự động |
| API-092 | Tạo tin thử đóng | POST `/api/v1/listings` | Agent | 201 | Tự động |
| API-093 | Gửi tin thử đóng | POST `/api/v1/listings/{{tempListingId}}/submit` | Agent | 200 | Tự động |
| API-094 | Duyệt tin thử đóng | POST `/api/v1/listings/{{tempListingId}}/approve` | Admin | 200 | Tự động |
| API-095 | Đóng tin thủ công | POST `/api/v1/listings/{{tempListingId}}/close` | Agent | 200 | Tự động |
| API-096 | Xóa mềm tin Closed | DELETE `/api/v1/listings/{{tempListingId}}` | Agent | 204 | Tự động |
| API-097 | Tin xóa mềm không còn hiển thị | GET `/api/v1/listings/{{tempListingId}}` | Agent | 404 | Tự động |
| API-098 | Xóa căn thử nghiệm không còn tin hoạt động | DELETE `/api/v1/properties/{{tempPropertyId}}` | Admin | 204 | Tự động |
| API-099 | Căn xóa mềm không còn hiển thị | GET `/api/v1/properties/{{tempPropertyId}}` | Admin | 404 | Tự động |

### 04 | KYC và nháp hợp đồng

| ID | Ca kiểm thử | Method / endpoint | Vai trò | HTTP | Cách chạy |
| --- | --- | --- | --- | --- | --- |
| API-100 | Tạo hợp đồng nháp trước KYC | POST `/api/v1/contracts` | Agent | 200 | Tự động |
| API-101 | Chưa có KYC đạt không gửi ký | POST `/api/v1/contracts/{{cancelContractId}}/send` | Agent | 422 | Tự động |
| API-102 | Nộp KYC Customer | POST `/api/v1/kyc` | Customer | 200 | Tự động |
| API-103 | Customer khác không xem KYC | GET `/api/v1/kyc/{{kycId}}` | Customer khác | 404 | Tự động |
| API-104 | Agent không tải giấy tờ KYC | GET `/api/v1/kyc/{{kycId}}/document` | Agent | 404 | Tự động |
| API-105 | Customer tải giấy tờ của mình | GET `/api/v1/kyc/{{kycId}}/document` | Customer | 200 | Tự động |
| API-106 | Đợi KYC demo đạt | GET `/api/v1/kyc/{{kycId}}` | Customer | 200 | Tự động |
| API-107 | Admin tìm hồ sơ KYC | GET `/api/v1/kyc?status=Approved` | Admin | 200 | Tự động |
| API-108 | Agent chỉ xem trạng thái KYC khách trong giao dịch | GET `/api/v1/kyc/customers/{{customerId}}/status` | Agent | 200 | Tự động |
| API-109 | Callback KYC thiếu chữ ký hợp lệ | POST `/api/v1/kyc/callback` | Ẩn danh | 401 | Tự động |
| API-110 | Customer không tự duyệt KYC | POST `/api/v1/kyc/{{kycId}}/review` | Customer | 403 | Tự động |
| API-111 | Gửi hợp đồng giữ chỗ | POST `/api/v1/contracts/{{cancelContractId}}/send` | Agent | 200 | Tự động |
| API-112 | Căn đã giữ chỗ | GET `/api/v1/properties/{{salePropertyId}}` | Admin | 200 | Tự động |
| API-113 | Không sửa tin đang có hợp đồng chờ ký | PUT `/api/v1/listings/{{saleListingId}}` | Agent | 422 | Tự động |
| API-114 | Hủy hợp đồng chờ ký | POST `/api/v1/contracts/{{cancelContractId}}/cancel` | Agent | 200 | Tự động |
| API-115 | Hủy hợp đồng giải phóng căn | GET `/api/v1/properties/{{salePropertyId}}` | Admin | 200 | Tự động |
| API-116 | Tạo hợp đồng bán chính | POST `/api/v1/contracts` | Agent | 200 | Tự động |
| API-117 | Cập nhật nháp hợp đồng | PUT `/api/v1/contracts/{{saleContractId}}` | Agent | 200 | Tự động |
| API-118 | Tạo hợp đồng tỷ lệ sai | POST `/api/v1/contracts` | Agent | 400 | Tự động |
| API-119 | Gửi hợp đồng bán chính | POST `/api/v1/contracts/{{saleContractId}}/send` | Agent | 200 | Tự động |
| API-120 | Customer khác không xem hợp đồng | GET `/api/v1/contracts/{{saleContractId}}` | Customer khác | 404 | Tự động |
| API-121 | Agent tìm hợp đồng phụ trách | GET `/api/v1/contracts?status=PendingSigning` | Agent | 200 | Tự động |
| API-122 | Phiên bản cũ bị từ chối | POST `/api/v1/contracts/{{saleContractId}}/send` | Agent | 409 | Tự động |

### 05 | Ký bán và kiểm tra giao dịch

| ID | Ca kiểm thử | Method / endpoint | Vai trò | HTTP | Cách chạy |
| --- | --- | --- | --- | --- | --- |
| API-123 | Agent không được ký thay hai bên | POST `/api/v1/contracts/{{saleContractId}}/otp` | Agent | 403 | Tự động |
| API-124 | Yêu cầu và lấy OTP sale cho customer | POST `/api/v1/contracts/{{saleContractId}}/otp` | Customer | 200 | Tự động |
| API-125 | OTP hình thức sai bị từ chối | POST `/api/v1/contracts/{{saleContractId}}/sign` | Customer | 400 | Tự động |
| API-126 | Ký sale bằng customer | POST `/api/v1/contracts/{{saleContractId}}/sign` | Customer | 200 | Tự động |
| API-127 | Không dùng lại OTP Customer | POST `/api/v1/contracts/{{saleContractId}}/sign` | Customer | 422 | Tự động |
| API-128 | Yêu cầu và lấy OTP sale cho admin | POST `/api/v1/contracts/{{saleContractId}}/otp` | Admin | 200 | Tự động |
| API-129 | Ký sale bằng admin | POST `/api/v1/contracts/{{saleContractId}}/sign` | Admin | 200 | Tự động |
| API-130 | Căn chuyển Sold | GET `/api/v1/properties/{{salePropertyId}}` | Admin | 200 | Tự động |
| API-131 | Tin bán đóng sau ký | GET `/api/v1/listings/{{saleListingId}}` | Admin | 200 | Tự động |
| API-132 | Tin đã bán không còn trong tìm kiếm công khai | GET `/api/v1/listings/public?projectId={{projectId}}&type=Sale` | Ẩn danh | 200 | Tự động |
| API-133 | Hợp đồng Signed không được hủy | POST `/api/v1/contracts/{{saleContractId}}/cancel` | Agent | 422 | Tự động |
| API-134 | Đợi PDF hợp đồng bán | GET `/api/v1/contracts/{{saleContractId}}/pdf` | Customer | 200/409 | Tự động |
| API-135 | Customer khác không tải PDF bán | GET `/api/v1/contracts/{{saleContractId}}/pdf` | Customer khác | 404 | Tự động |

### 06 | Hoa hồng và hóa đơn

| ID | Ca kiểm thử | Method / endpoint | Vai trò | HTTP | Cách chạy |
| --- | --- | --- | --- | --- | --- |
| API-136 | Tìm khoản hoa hồng bán | GET `/api/v1/commissions?keyword={{saleContractId}}` | Agent | 200 | Tự động |
| API-137 | Xem hoa hồng theo ID | GET `/api/v1/commissions/{{commissionId}}` | Agent | 200 | Tự động |
| API-138 | Customer không xem hoa hồng môi giới | GET `/api/v1/commissions/{{commissionId}}` | Customer | 404 | Tự động |
| API-139 | Agent không tự duyệt hoa hồng | POST `/api/v1/commissions/{{commissionId}}/approve` | Agent | 403 | Tự động |
| API-140 | Admin duyệt hoa hồng | POST `/api/v1/commissions/{{commissionId}}/approve` | Admin | 200 | Tự động |
| API-141 | Chi hoa hồng cần tham chiếu | POST `/api/v1/commissions/{{commissionId}}/pay` | Admin | 400 | Tự động |
| API-142 | Admin ghi nhận đã chi hoa hồng | POST `/api/v1/commissions/{{commissionId}}/pay` | Admin | 200 | Tự động |
| API-143 | Không hủy hoa hồng đã chi | POST `/api/v1/commissions/{{commissionId}}/cancel` | Admin | 422 | Tự động |
| API-144 | Tạo hóa đơn đợt 1 | POST `/api/v1/invoices` | Admin | 200 | Tự động |
| API-145 | Mã hóa đơn trùng | POST `/api/v1/invoices` | Admin | 409 | Tự động |
| API-146 | Số tiền hóa đơn không hợp lệ | POST `/api/v1/invoices` | Admin | 400 | Tự động |
| API-147 | Sửa hóa đơn nháp | PUT `/api/v1/invoices/{{invoiceId}}` | Admin | 200 | Tự động |
| API-148 | Agent không phát hành hóa đơn | POST `/api/v1/invoices/{{invoiceId}}/issue` | Agent | 403 | Tự động |
| API-149 | Admin phát hành hóa đơn | POST `/api/v1/invoices/{{invoiceId}}/issue` | Admin | 200 | Tự động |
| API-150 | Không sửa hóa đơn đã phát hành | PUT `/api/v1/invoices/{{invoiceId}}` | Admin | 422 | Tự động |
| API-151 | Thanh toán bằng phiên bản cũ bị từ chối | POST `/api/v1/invoices/{{invoiceId}}/pay` | Admin | 409 | Tự động |
| API-152 | Ghi nhận hóa đơn đã thanh toán | POST `/api/v1/invoices/{{invoiceId}}/pay` | Admin | 200 | Tự động |
| API-153 | Customer tìm hóa đơn của mình | GET `/api/v1/invoices?keyword=PM-INV-{{runTag}}` | Customer | 200 | Tự động |
| API-154 | Customer xem hóa đơn | GET `/api/v1/invoices/{{invoiceId}}` | Customer | 200 | Tự động |
| API-155 | Đợi PDF hóa đơn | GET `/api/v1/invoices/{{invoiceId}}/pdf` | Customer | 200/409 | Tự động |
| API-156 | Customer khác không tải PDF hóa đơn | GET `/api/v1/invoices/{{invoiceId}}/pdf` | Customer khác | 404 | Tự động |
| API-157 | Không hủy hóa đơn đã thanh toán | POST `/api/v1/invoices/{{invoiceId}}/cancel` | Admin | 422 | Tự động |
| API-158 | Hóa đơn không tạo thêm hoa hồng | GET `/api/v1/commissions?keyword={{saleContractId}}` | Admin | 200 | Tự động |
| API-159 | Tạo hóa đơn đợt 2 để thử hủy | POST `/api/v1/invoices` | Admin | 200 | Tự động |
| API-160 | Hủy hóa đơn nháp | POST `/api/v1/invoices/{{cancelInvoiceId}}/cancel` | Admin | 200 | Tự động |

### 07 | Hợp đồng thuê và hoa hồng thuê

| ID | Ca kiểm thử | Method / endpoint | Vai trò | HTTP | Cách chạy |
| --- | --- | --- | --- | --- | --- |
| API-161 | Tạo hợp đồng thuê | POST `/api/v1/contracts` | Agent | 200 | Tự động |
| API-162 | Gửi hợp đồng thuê ký | POST `/api/v1/contracts/{{rentContractId}}/send` | Agent | 200 | Tự động |
| API-163 | Yêu cầu và lấy OTP rent cho customer | POST `/api/v1/contracts/{{rentContractId}}/otp` | Customer | 200 | Tự động |
| API-164 | Ký rent bằng customer | POST `/api/v1/contracts/{{rentContractId}}/sign` | Customer | 200 | Tự động |
| API-165 | Yêu cầu và lấy OTP rent cho admin | POST `/api/v1/contracts/{{rentContractId}}/otp` | Admin | 200 | Tự động |
| API-166 | Ký rent bằng admin | POST `/api/v1/contracts/{{rentContractId}}/sign` | Admin | 200 | Tự động |
| API-167 | Căn chuyển Rented | GET `/api/v1/properties/{{rentPropertyId}}` | Admin | 200 | Tự động |
| API-168 | Hoa hồng thuê tính theo tổng 12 tháng | GET `/api/v1/commissions?keyword={{rentContractId}}` | Agent | 200 | Tự động |
| API-169 | Hủy khoản hoa hồng thuê còn Pending | POST `/api/v1/commissions/{{rentCommissionId}}/cancel` | Admin | 200 | Tự động |
| API-170 | Chưa hết hạn thuê không giải phóng căn | POST `/api/v1/contracts/{{rentContractId}}/release-rental` | Admin | 422 | Tự động |
| API-171 | Agent không trả căn thay Admin | POST `/api/v1/contracts/{{rentContractId}}/release-rental` | Agent | 403 | Tự động |
| API-172 | Đợi PDF hợp đồng thuê | GET `/api/v1/contracts/{{rentContractId}}/pdf` | Customer | 200/409 | Tự động |

### 08 | Dashboard và dữ liệu không tồn tại

| ID | Ca kiểm thử | Method / endpoint | Vai trò | HTTP | Cách chạy |
| --- | --- | --- | --- | --- | --- |
| API-173 | Customer không mở phiên dashboard | POST `/api/v1/jobs/dashboard-session` | Customer | 403 | Tự động |
| API-174 | Admin mở phiên dashboard | POST `/api/v1/jobs/dashboard-session` | Admin | 204 | Tự động |
| API-175 | Admin xem dashboard bằng JWT | GET `/hangfire` | Admin | 200 | Tự động |
| API-176 | Admin đóng phiên dashboard | DELETE `/api/v1/jobs/dashboard-session` | Admin | 204 | Tự động |
| API-177 | Dashboard ẩn danh bị chặn | GET `/hangfire` | Ẩn danh | 401 | Tự động |
| API-178 | Không tìm thấy contracts | GET `/api/v1/contracts/{{unknownId}}` | Admin | 404 | Tự động |
| API-179 | Không tìm thấy commissions | GET `/api/v1/commissions/{{unknownId}}` | Admin | 404 | Tự động |
| API-180 | Không tìm thấy invoices | GET `/api/v1/invoices/{{unknownId}}` | Admin | 404 | Tự động |
| API-181 | Không tìm thấy kyc | GET `/api/v1/kyc/{{unknownId}}` | Admin | 404 | Tự động |
| API-182 | Danh sách workflow giới hạn pageSize | GET `/api/v1/contracts?pageSize=101` | Admin | 400 | Tự động |

### 09 | Báo cáo, xuất và nhập dữ liệu

| ID | Ca kiểm thử | Method / endpoint | Vai trò | HTTP | Cách chạy |
| --- | --- | --- | --- | --- | --- |
| API-188 | Admin xem dashboard toàn hệ thống | GET `/api/v1/reports/dashboard` | Admin | 200 | Tự động |
| API-189 | Agent xem dashboard trong phạm vi phụ trách | GET `/api/v1/reports/dashboard` | Agent | 200 | Tự động |
| API-190 | Customer không xem được báo cáo | GET `/api/v1/reports/dashboard` | Customer | 403 | Tự động |
| API-191 | Báo cáo tin đăng theo tháng | GET `/api/v1/reports/listings?groupBy=month` | Admin | 200 | Tự động |
| API-192 | Báo cáo hợp đồng theo ngày | GET `/api/v1/reports/contracts?groupBy=day` | Admin | 200 | Tự động |
| API-193 | Khoảng ngày đảo ngược bị từ chối | GET `/api/v1/reports/listings?from=2026-11-30&to=2026-11-01` | Admin | 400 | Tự động |
| API-194 | Agent tạo yêu cầu xuất tin đăng xlsx | POST `/api/v1/exports` | Agent | 202 | Tự động |
| API-195 | Đợi xuất tin đăng hoàn tất | GET `/api/v1/exports/{{exportId}}` | Agent | 200 | Tự động |
| API-196 | Agent tải tệp xuất tin đăng | GET `/api/v1/exports/{{exportId}}/file` | Agent | 200 | Tự động |
| API-197 | Môi giới khác không xem được yêu cầu xuất | GET `/api/v1/exports/{{exportId}}` | Agent khác | 404 | Tự động |
| API-198 | Danh sách yêu cầu xuất của agent | GET `/api/v1/exports` | Agent | 200 | Tự động |
| API-199 | Admin xuất dashboard PDF | POST `/api/v1/exports` | Admin | 202 | Tự động |
| API-200 | Đợi PDF dashboard hoàn tất | GET `/api/v1/exports/{{dashboardExportId}}` | Admin | 200 | Tự động |
| API-201 | Admin tải PDF dashboard | GET `/api/v1/exports/{{dashboardExportId}}/file` | Admin | 200 | Tự động |
| API-202 | Dashboard không xuất được dạng xlsx | POST `/api/v1/exports` | Agent | 400 | Tự động |
| API-203 | Admin tải mẫu nhập dự án | GET `/api/v1/imports/templates/projects?format=xlsx` | Admin | 200 | Tự động |
| API-204 | Agent không được nhập dữ liệu | POST `/api/v1/imports/projects` | Agent | 403 | Tự động |
| API-205 | Tệp nhập có lỗi bị từ chối toàn bộ (`fixtures/import-projects-invalid.csv`) | POST `/api/v1/imports/projects` | Admin | 422 | Tự động |
| API-206 | Tệp nhập sai định dạng bị từ chối | POST `/api/v1/imports/projects` | Admin | 400 | Tự động |

### 90 | Ca thủ công có điều kiện

| ID | Ca kiểm thử | Method / endpoint | Vai trò | HTTP | Cách chạy |
| --- | --- | --- | --- | --- | --- |
| API-183 | Admin review hồ sơ KYC đang Pending | POST `/api/v1/kyc/{{manualId}}/review` | Admin | 200 | Thủ công |
| API-184 | Ký bằng OTP hợp lệ nhưng đã hết hạn | POST `/api/v1/contracts/{{manualId}}/sign` | Customer | 422 | Thủ công |
| API-185 | Admin trả căn thuê đã hết hạn | POST `/api/v1/contracts/{{manualId}}/release-rental` | Admin | 200 | Thủ công |
| API-186 | Callback KYC HMAC hợp lệ | POST `/api/v1/kyc/callback` | Ẩn danh | 204 | Thủ công |
| API-187 | OpenAPI chỉ có ở Development | GET `/openapi/v1.json` | Ẩn danh | 200 | Thủ công |

## Ca bổ sung cần setup hoặc kiểm tra nhiều request

Các ca sau chưa được tự động hóa đầy đủ trong collection mặc định. Chuẩn bị riêng dữ liệu rồi thực hiện thủ công, hoặc dùng integration test tương ứng.

| ID | Chuẩn bị / bước thử | Kết quả mong đợi |
| --- | --- | --- |
| EXT-01 | Gửi đồng thời hai POST contracts/{id}/send từ hai nháp trên cùng căn | Chỉ một 200, một 409; chỉ một hợp đồng PendingSigning và một căn Reserved |
| EXT-02 | Gây lỗi insert commission trên database thử khi ký bên thứ hai | Request thất bại; rollback chữ ký thứ hai, hợp đồng vẫn PendingSigning, căn Reserved, tin Approved, không có hoa hồng |
| EXT-03 | Gửi đồng thời hai request ký cùng một bên bằng cùng OTP | Một lần thành công; không có chữ ký hoặc hoa hồng trùng |
| EXT-04 | Nhập sai OTP đúng định dạng 5 lần, sau đó nhập OTP đúng trước hạn | Lần đúng vẫn 422; không tạo chữ ký. Chờ mã hết hạn trước khi xin mã mới |
| EXT-05 | Gửi lại OTP trong vòng 60 giây kể từ lần trước | 422; không tạo email OTP mới. Cần chạy ngay, không đợi đọc email gần một phút rồi mới thử |
| EXT-06 | Chờ OTP hết hạn 5 phút rồi dùng mã cũ | 422, không ký. Folder 90 có request mẫu |
| EXT-07 | Dùng OTP của hợp đồng A/người khác để ký hợp đồng B | 422; dữ liệu hai giao dịch giữ nguyên |
| EXT-08 | Sau gửi ký, nộp KYC mới Pending/Rejected/Error rồi yêu cầu OTP hoặc ký | 422 dù hồ sơ cũ Approved |
| EXT-09 | Nộp KYC số đuôi 000 hoặc 999 bằng tài khoản mới có profile | Job trả Rejected hoặc Error tương ứng, isDemo=true; không được gửi ký |
| EXT-10 | Nộp KYC hai lần trong 60 giây / khi có Pending | 422 hoặc 409 theo nhánh kiểm tra; không có hai hồ sơ Pending |
| EXT-11 | Review KYC đang Pending bằng Admin rồi review lần hai | Lần đầu 200, lần sau 422 hoặc 409 nếu dùng version cũ; provider demo có thể xử lý trước Admin, cần kiểm tra trạng thái trước |
| EXT-12 | Cấu hình Kyc:CallbackKey; gửi HMAC đúng rồi replay cùng kết quả trong 5 phút | 204 cả hai lần; chỉ một kết quả và một job email. Callback key không đưa vào Git |
| EXT-13 | Đổi body callback sau khi ký HMAC / dùng timestamp quá 5 phút | 401; không thay đổi hồ sơ |
| EXT-14 | Tải giấy tờ KYC với Admin, owner, Agent, Customer khác, anonymous | Chỉ Admin/owner được 200; Agent/Customer khác 404; anonymous 401 |
| EXT-15 | Upload ảnh/tài liệu hơn 5 MB, file rỗng, MIME giả | 400/422 khi tới validator/service, hoặc 413 nếu vượt ngưỡng request 6 MB; không lưu file rác sau thao tác thất bại |
| EXT-16 | Dùng key chứa ../ hoặc key private trong đường dẫn ảnh public | 404, không đọc file ngoài thư mục public |
| EXT-17 | Thay đổi byte của PDF private trên volume thử | Tải trả 409 do hash sai; không trả tài liệu đã bị sửa |
| EXT-18 | Sửa listing Sale thành Rent, duyệt lại rồi gửi nháp contract Sale cũ | 422; không gửi ký sai loại tin |
| EXT-19 | Gửi hợp đồng thuê thiếu months/startDate hoặc bán có trường thuê | 400 nếu vi phạm validator; 422 nếu vi phạm check constraint nghiệp vụ |
| EXT-20 | Thử xóa căn đang có nháp/chờ ký/đã ký hợp đồng | 422; không mất dữ liệu quan hệ |
| EXT-21 | Tạo hai hóa đơn cùng hợp đồng với code khác nhau | Thành công; không sinh thêm hoa hồng |
| EXT-22 | Cancel hóa đơn Issued, sau đó thử pay/update | Cancel 200; các thao tác sau 422 hoặc 409 nếu dùng version cũ |
| EXT-23 | Approve commission, sau đó cancel khi còn Approved | Cancel 200, lưu lý do; Paid không được cancel |
| EXT-24 | Chạy lại job PDF đã thành công / hai worker cùng xử lý | Một attachment hợp lệ; không đổi nội dung đã ký, không giữ file dư do tranh chấp |
| EXT-25 | SMTP lỗi liên tục rồi khôi phục | Thử lần đầu + tối đa 3 retry; trạng thái Failed sau giới hạn; Admin có thể chạy lại từ dashboard |
| EXT-26 | Dừng API sau transaction thành công nhưng trước enqueue; khởi động lại | Bản ghi workflow_jobs Pending được xử lý tiếp, không mất yêu cầu email/PDF |
| EXT-27 | Thuê đã hết hạn: Admin release-rental, tạo tin và hợp đồng thuê mới | Căn Available, contract cũ giữ Signed + rentalReleasedAt; có thể tạo giao dịch mới mà không xung đột index |
| EXT-28 | Sau release-rental tải lại PDF hợp đồng cũ | PDF vẫn đúng snapshot/phiên bản nội dung đã ký |
| EXT-29 | JWT hết hạn hoặc sửa payload/chữ ký JWT | 401 |
| EXT-30 | Khóa tài khoản đã có JWT, tiếp tục gọi endpoint với JWT cũ | Theo yêu cầu phải bị từ chối; implementation hiện chưa kiểm tra lại IsLocked trong middleware JWT, nên đây là khoảng thiếu đã biết, không đánh dấu đạt |
| EXT-31 | Tự đăng ký kèm trường role=Admin | Tài khoản vẫn nhận Customer, không nhận quyền quản trị |
| EXT-32 | Tìm kiếm từ khóa có dấu nháy/chuỗi SQL injection | Không thực thi SQL ngoài truy vấn được parameterize; không trả 500 |
| EXT-33 | Nhập script HTML trong title/terms/description | API lưu/xử lý theo hợp đồng dữ liệu; PDF không thực thi script; phía client phải escape khi hiển thị |
| EXT-34 | So sánh items giữa Admin/Agent/Customer/Customer khác | Chỉ Admin xem toàn bộ; Agent/Customer chỉ xem các giao dịch được phép |
| EXT-35 | Chạy lại collection lần hai trên cùng DB thử | Mã/email mới theo runTag, không đè giao dịch từ lần trước |
| EXT-36 | Nhập tệp dự án/căn hộ hợp lệ có mã mới (mã dùng một lần nên không đặt trong collection) | 200, đủ số dòng; dự án ở trạng thái Active, căn ở trạng thái Available |
| EXT-37 | Tạo 6 yêu cầu xuất liên tiếp khi job nền chưa chạy | 5 yêu cầu đầu trả 202, yêu cầu thứ 6 trả 422 |
| EXT-38 | So sánh dashboard của Admin với số bản ghi đếm trực tiếp trong database thử | Tổng tin, hợp đồng và căn theo trạng thái khớp dữ liệu gốc |

EXT-01/02/04/06/08/09/12/14/25/27/36/37/38 có phần tương ứng được kiểm chứng trong integration test Workflows. Collection không thay thế test rollback/tranh chấp ở database.

## Đối chiếu endpoint hiện có

Tổng cộng **84 endpoint/action**: controller hiện tại và các route Host health/session/dashboard/OpenAPI. Hành vi UI con của Hangfire không liệt kê từng asset/AJAX route. Không có endpoint reset mật khẩu hoặc quản trị Role trong code hiện tại nên không tạo request giả cho các chức năng đó.

| Method | Endpoint | File nguồn | Request trong collection |
| --- | --- | --- | --- |

| POST | `/api/v1/auth/register` | AuthController.cs | API-009, API-010, API-011, API-012 |
| POST | `/api/v1/auth/login` | AuthController.cs | API-005, API-006, API-007, API-015, API-016, API-017, API-018, API-022, API-024 |
| GET | `/api/v1/auth/me` | AuthController.cs | API-003, API-004, API-008 |
| POST | `/api/v1/users` | UserController.cs | API-013, API-014, API-019 |
| POST | `/api/v1/users/{id:guid}/lock` | UserController.cs | API-020, API-021 |
| POST | `/api/v1/users/{id:guid}/unlock` | UserController.cs | API-023 |
| GET | `/api/v1/agents/me` | AgentsController.cs | API-031 |
| PUT | `/api/v1/agents/me` | AgentsController.cs | API-028, API-029 |
| GET | `/api/v1/agents` | AgentsController.cs | API-035 |
| GET | `/api/v1/agents/{id:guid}` | AgentsController.cs | API-036 |
| GET | `/api/v1/commissions` | CommissionsController.cs | API-136, API-158, API-168 |
| GET | `/api/v1/commissions/{id:guid}` | CommissionsController.cs | API-137, API-138, API-179 |
| POST | `/api/v1/commissions/{id:guid}/approve` | CommissionsController.cs | API-139, API-140 |
| POST | `/api/v1/commissions/{id:guid}/pay` | CommissionsController.cs | API-141, API-142 |
| POST | `/api/v1/commissions/{id:guid}/cancel` | CommissionsController.cs | API-143, API-169 |
| GET | `/api/v1/contracts` | ContractsController.cs | API-121, API-182 |
| GET | `/api/v1/contracts/{id:guid}` | ContractsController.cs | API-120, API-178 |
| GET | `/api/v1/contracts/{id:guid}/pdf` | ContractsController.cs | API-134, API-135, API-172 |
| POST | `/api/v1/contracts` | ContractsController.cs | API-100, API-116, API-118, API-161 |
| PUT | `/api/v1/contracts/{id:guid}` | ContractsController.cs | API-117 |
| POST | `/api/v1/contracts/{id:guid}/send` | ContractsController.cs | API-101, API-111, API-119, API-122, API-162 |
| POST | `/api/v1/contracts/{id:guid}/otp` | ContractsController.cs | API-123, API-124, API-128, API-163, API-165 |
| POST | `/api/v1/contracts/{id:guid}/sign` | ContractsController.cs | API-125, API-126, API-127, API-129, API-164, API-166, API-184 |
| POST | `/api/v1/contracts/{id:guid}/release-rental` | ContractsController.cs | API-170, API-171, API-185 |
| POST | `/api/v1/contracts/{id:guid}/cancel` | ContractsController.cs | API-114, API-133 |
| GET | `/api/v1/customers/me` | CustomersController.cs | API-025, API-030 |
| PUT | `/api/v1/customers/me` | CustomersController.cs | API-026, API-027 |
| GET | `/api/v1/customers` | CustomersController.cs | API-032, API-034 |
| GET | `/api/v1/customers/{id:guid}` | CustomersController.cs | API-033 |
| GET | `/api/v1/invoices` | InvoicesController.cs | API-153 |
| GET | `/api/v1/invoices/{id:guid}` | InvoicesController.cs | API-154, API-180 |
| GET | `/api/v1/invoices/{id:guid}/pdf` | InvoicesController.cs | API-155, API-156 |
| POST | `/api/v1/invoices` | InvoicesController.cs | API-144, API-145, API-146, API-159 |
| PUT | `/api/v1/invoices/{id:guid}` | InvoicesController.cs | API-147, API-150 |
| POST | `/api/v1/invoices/{id:guid}/issue` | InvoicesController.cs | API-148, API-149 |
| POST | `/api/v1/invoices/{id:guid}/pay` | InvoicesController.cs | API-151, API-152 |
| POST | `/api/v1/invoices/{id:guid}/cancel` | InvoicesController.cs | API-157, API-160 |
| GET | `/api/v1/kyc` | KycController.cs | API-107 |
| GET | `/api/v1/kyc/{id:guid}` | KycController.cs | API-103, API-106, API-181 |
| GET | `/api/v1/kyc/{id:guid}/document` | KycController.cs | API-104, API-105 |
| POST | `/api/v1/kyc/{id:guid}/review` | KycController.cs | API-110, API-183 |
| POST | `/api/v1/kyc` | KycController.cs | API-102 |
| POST | `/api/v1/kyc/callback` | KycController.cs | API-109, API-186 |
| GET | `/api/v1/kyc/customers/{customerId:guid}/status` | KycController.cs | API-108 |
| GET | `/api/v1/listings/public` | ListingsController.cs | API-002, API-083, API-084, API-132 |
| GET | `/api/v1/listings/mine` | ListingsController.cs | API-085 |
| GET | `/api/v1/listings` | ListingsController.cs | API-086 |
| GET | `/api/v1/listings/{id:guid}` | ListingsController.cs | API-063, API-064, API-065, API-082, API-097, API-131 |
| POST | `/api/v1/listings` | ListingsController.cs | API-062, API-067, API-068, API-070, API-089, API-092 |
| PUT | `/api/v1/listings/{id:guid}` | ListingsController.cs | API-066, API-075, API-079, API-113 |
| POST | `/api/v1/listings/{id:guid}/submit` | ListingsController.cs | API-069, API-071, API-076, API-080, API-090, API-093 |
| POST | `/api/v1/listings/{id:guid}/approve` | ListingsController.cs | API-077, API-078, API-081, API-091, API-094 |
| POST | `/api/v1/listings/{id:guid}/reject` | ListingsController.cs | API-073, API-074 |
| POST | `/api/v1/listings/{id:guid}/close` | ListingsController.cs | API-095 |
| DELETE | `/api/v1/listings/{id:guid}` | ListingsController.cs | API-072, API-087, API-096 |
| GET | `/api/v1/locations/provinces` | LocationsController.cs | API-037 |
| GET | `/api/v1/locations/provinces/{provinceId:guid}/districts` | LocationsController.cs | API-038 |
| GET | `/api/v1/projects` | ProjectsController.cs | API-039, API-044, API-047 |
| GET | `/api/v1/projects/{id:guid}` | ProjectsController.cs | API-045, API-048 |
| POST | `/api/v1/projects` | ProjectsController.cs | API-040, API-041, API-042, API-043 |
| PUT | `/api/v1/projects/{id:guid}` | ProjectsController.cs | API-046 |
| DELETE | `/api/v1/projects/{id:guid}` | ProjectsController.cs | API-057 |
| GET | `/api/v1/properties` | PropertiesController.cs | API-055 |
| GET | `/api/v1/properties/{id:guid}` | PropertiesController.cs | API-056, API-099, API-112, API-115, API-130, API-167 |
| POST | `/api/v1/properties` | PropertiesController.cs | API-049, API-050, API-051, API-052, API-053 |
| PUT | `/api/v1/properties/{id:guid}` | PropertiesController.cs | API-054 |
| DELETE | `/api/v1/properties/{id:guid}` | PropertiesController.cs | API-088, API-098 |
| POST | `/api/v1/storage/images` | StorageController.cs | API-058, API-060, API-061 |
| GET | `/api/v1/storage/images/{key}` | StorageController.cs | API-059 |
| GET | `/api/v1/reports/dashboard` | ReportsController.cs | API-188, API-189, API-190 |
| GET | `/api/v1/reports/listings` | ReportsController.cs | API-191, API-193 |
| GET | `/api/v1/reports/contracts` | ReportsController.cs | API-192 |
| POST | `/api/v1/exports` | ExportsController.cs | API-194, API-199, API-202 |
| GET | `/api/v1/exports` | ExportsController.cs | API-198 |
| GET | `/api/v1/exports/{id:guid}` | ExportsController.cs | API-195, API-197, API-200 |
| GET | `/api/v1/exports/{id:guid}/file` | ExportsController.cs | API-196, API-201 |
| GET | `/api/v1/imports/templates/{kind}` | ImportsController.cs | API-203 |
| POST | `/api/v1/imports/projects` | ImportsController.cs | API-204, API-205, API-206 |
| POST | `/api/v1/imports/properties` | ImportsController.cs | EXT-36 (integration test) |
| GET | `/health` | Program.cs | API-001 |
| POST | `/api/v1/jobs/dashboard-session` | Program.cs | API-173, API-174 |
| DELETE | `/api/v1/jobs/dashboard-session` | Program.cs | API-176 |
| GET | `/hangfire` | Program.cs | API-175, API-177 |
| GET | `/openapi/v1.json` | Program.cs (Development) | API-187 |
