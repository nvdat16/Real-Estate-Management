# Kế hoạch hoàn thiện backend

Phạm vi: hoàn thiện các yêu cầu backend trong BRD, không xây dựng frontend. Người dùng đã duyệt triển khai các đợt 2, 3, 4, 5 và 6. Các đợt khác giữ ở trạng thái kế hoạch.

## Tiến độ phạm vi đã duyệt

- Đợt 2-5: đã có API KYC demo/callback xác thực, tài liệu định danh mã hóa, hợp đồng và OTP hai bên, hoàn tất giao dịch nguyên tử, hoa hồng/hóa đơn và PDF riêng tư.
- Đã kiểm chứng luồng bán/thuê, tranh chấp cùng căn, rollback khi tạo hoa hồng lỗi, callback/replay, KYC mới nhất, giới hạn OTP, retry job và phục hồi thủ công.
- Migration mới đều sinh bằng dotnet-ef. Chỉ chạy trên database kiểm thử riêng trong quá trình xác minh; chưa apply lên database làm việc của người dùng.
- Chi tiết API và cách bật integration test: [TRANSACTION_WORKFLOWS.md](../docs/TRANSACTION_WORKFLOWS.md).
- Đợt 6 (2026-11-21): báo cáo/dashboard theo phạm vi quyền với cache Redis 2 phút; xuất listings/contracts/commissions ra xlsx/csv và dashboard ra PDF qua job nền; nhập dự án/căn hộ từ xlsx/csv theo kiểu tất cả hoặc không. Migration `AddExportJobs`, `AddReportProcedures` sinh bằng dotnet-ef. Cache danh mục và invalidation khi danh mục thay đổi chuyển sang đợt 1.
- Các đợt 1, 7, 8 chưa được triển khai. Không có frontend.

## Hiện trạng đã đối chiếu

- Có API đăng ký/đăng nhập/JWT, tạo/khóa/mở khóa tài khoản, phân quyền theo permission.
- Có API địa điểm, dự án, căn hộ, hồ sơ khách hàng/môi giới, tin đăng và tìm kiếm công khai.
- Storage, SMTP và Hangfire đã được triển khai trong working tree, chưa commit. Giữ các thay đổi này khi làm tiếp.
- Có CI chạy build, test và kiểm tra Compose trong `.github/workflows/ci.yml`; cần mở rộng kiểm thử, coverage, image và luồng triển khai.
- Integration test (`Tests/Bds.Tests.Integration/Workflows`) chạy khi đặt `BDS_TEST_CONNECTION`; unit test gồm Storage/email và báo cáo/xuất/nhập.
- Không sửa `report.doc`, `~$report.doc`, không tự stage/commit/push hoặc triển khai lên máy chủ bên ngoài.

## Thứ tự và tiêu chí hoàn thành

| Đợt | Phạm vi | Tiêu chí kiểm chứng |
| --- | --- | --- |
| 1 | Identity và nền tảng | Đặt lại mật khẩu một lần/có hạn; quản trị tài khoản/vai trò; JWT của tài khoản bị khóa bị từ chối; rate limit/CORS; nền audit và cache |
| 2 | KYC | Nộp tài liệu riêng tư, lịch sử, provider giả lập có nhãn demo, callback được xác thực và xử lý lặp an toàn; đúng quyền đọc |
| 3 | Hợp đồng và OTP | Lập/sửa nháp/gửi ký/hủy; giữ căn nguyên tử; kiểm tra KYC khi gửi và ký; OTP hết hạn 5 phút, tối đa 5 lần sai và giới hạn gửi lại |
| 4 | Hoàn tất giao dịch | Khách và Admin ký đúng phiên bản; hợp đồng/căn/tin/hoa hồng thay đổi trong một procedure; không thể giữ hoặc bán một căn hai lần |
| 5 | Hoa hồng, hóa đơn, PDF | Tính và chốt tiền đúng quy tắc; duyệt/chi/hủy; hóa đơn theo đợt; PDF theo mẫu, có hash, tải theo quyền, job chạy lại không sinh trùng |
| 6 | Báo cáo và dữ liệu | Số liệu theo trạng thái/khoảng thời gian/phạm vi quyền; cache có invalidation; nhập dự án/căn hộ và xuất dữ liệu/PDF qua job |
| 7 | Hoàn thiện vận hành | Seed ít nhất 2.000 bản ghi và tài khoản đủ ba vai trò; test API và tranh chấp đồng thời; coverage mục tiêu ít nhất 40%; Postman, Docker và hướng dẫn triển khai |
| 8 | Tính năng P2 | API bật/tắt xác thực hai bước bằng TOTP, xác nhận khi đăng nhập và mã khôi phục dùng một lần; làm sau các yêu cầu P0 |

## Quyết định triển khai

- Giữ các module và tên feature hiện tại. Các thư mục mới `Kyc`, `Contracts`, `Commissions`, `Invoices`, `Reports` và `AuditLogs` dùng cùng cách tổ chức của `Listings`.
- RealEstate chỉ đọc qua `fn_*`, ghi qua `sp_*` bằng Dapper. Kiểm tra quan hệ, quyền, trạng thái, số phiên bản và khóa đồng thời nằm trong procedure cùng transaction ghi.
- Không thêm khóa ngoại hoặc tham chiếu project trực tiếp giữa Identity và RealEstate. Các khả năng dùng chung như tra thông tin tài khoản lấy qua abstraction trong BuildingBlocks, implementation do Identity đăng ký.
- KYC và tệp hợp đồng/hóa đơn là riêng tư. Dữ liệu định danh được mã hóa; không đưa giấy tờ, OTP hoặc token vào log/audit/job dạng rõ.
- OTP/token/mã khôi phục chỉ lưu hash; thao tác dùng mã, tăng lần sai và giới hạn gửi lại được kiểm tra nguyên tử. Nội dung hợp đồng đóng băng từ khi gửi ký.
- Chữ ký gắn với hash nội dung và phiên bản đã gửi. Số tiền VND dùng decimal nguyên, công thức hoa hồng theo BRD; hợp đồng thuê lưu ngày bắt đầu, số tháng và tiền thuê tháng.
- Mỗi lần ký đủ sinh duy nhất một hoa hồng. Unique constraint và khóa dòng bảo vệ khi có request đồng thời. Hủy hợp đồng chờ ký giải phóng căn trong cùng procedure.
- Ghi audit cùng transaction nghiệp vụ, không ghi thông tin nhạy cảm. Job email/PDF/export được enqueue sau khi transaction thành công; dùng bản ghi công việc chờ để phục hồi nếu enqueue thất bại, không chuyển nghiệp vụ nguyên tử sang job.
- PDF được tạo từ snapshot hợp đồng đã chốt, dùng mẫu tiếng Việt và font đóng gói. Chỉ bên có quyền mới tải được; kiểm tra lại quyền khi tải kết quả export.
- Adapter KYC giả lập chạy local, không gửi giấy tờ sang dịch vụ thật. Email phát triển dùng Mailpit. Tích hợp SMTP/provider thật cấu hình riêng.
- CI đã tồn tại sẽ được mở rộng. Chuẩn bị luồng deploy có điều kiện và tài liệu cấu hình; triển khai thật cần môi trường đích và credentials, không mặc định xuất bản ra ngoài.

## Cây thư mục bổ sung

```text
backend/
├── BuildingBlocks/
│   ├── Bds.BuildingBlocks.Application/{Abstractions,Models,Security}
│   └── Bds.BuildingBlocks.Infrastructure/{Caching,Security,Documents,Extensions}
├── Modules/
│   ├── Identity/
│   │   ├── Bds.Domain.Identity/Entities
│   │   ├── Bds.Model.Dto.Identity/{Requests,Responses}
│   │   ├── Bds.Infrastructure.Identity/{Interfaces,Repositories,Contexts/Configurations,Migrations,Seed}
│   │   ├── Bds.Service.Identity/{Interfaces,Services,UseCases/{Auth,Users,Roles,AuditLogs}}
│   │   └── Bds.Presentation.Identity/Controllers/v1
│   ├── RealEstate/
│   │   ├── Bds.Domain.RealEstate/{Entities,Enums}
│   │   ├── Bds.Model.Dto.RealEstate/{Requests,Responses}
│   │   ├── Bds.Infrastructure.RealEstate/
│   │   │   ├── Contexts/Configurations
│   │   │   ├── Interfaces, Repositories, ReadModels, Results
│   │   │   └── Migrations, Seed
│   │   ├── Bds.Service.RealEstate/
│   │   │   ├── Interfaces, Services
│   │   │   ├── UseCases/{Kyc,Contracts,Commissions,Invoices,Reports,AuditLogs}
│   │   │   ├── BackgroundJobs
│   │   │   └── Templates
│   │   └── Bds.Presentation.RealEstate/Controllers/v1
│   └── Storage/
│       ├── Bds.Model.Dto.Storage/{Requests,Responses}
│       ├── Bds.Service.Storage/UseCases/PrivateFiles
│       └── Bds.Presentation.Storage/Controllers/v1
├── Host/Bds.Host.Api/{Authentication,Authorization,Extensions}
├── Migrations/Bds.Migration
└── Tests/
    ├── Bds.Tests.Unit/{Identity,Kyc,Contracts,Commissions,Invoices,Reports,Documents}
    └── Bds.Tests.Integration/{Fixtures,Identity,Kyc,Contracts,Commissions,Invoices,Reports,Storage}
docs/{postman,templates}
.github/workflows
```

## Danh sách file theo nhóm

Các tên trong dấu `{...}` là từng file độc lập. Mỗi command/query có handler tương ứng trong `Commands/Handlers` hoặc `Queries/Handlers`; validator đặt trong `Validators`, không gom handler nghiệp vụ vào controller. Tên timestamp của migration do `dotnet ef` sinh khi triển khai.

### BuildingBlocks

- Application/Abstractions: `IIdentityDirectory.cs`, `ICacheService.cs`, `ISecretProtector.cs`, `IPdfRenderer.cs`.
- Application/Models: `UserContact.cs`, `PdfDocument.cs`, `AuditRecord.cs`.
- Application/Security: `OtpOptions.cs`, `CorsOptions.cs`, bổ sung permission cần thiết trong `Permissions.cs`.
- Infrastructure/Caching: `RedisCacheService.cs`, `CacheOptions.cs`.
- Infrastructure/Security: `SecretProtector.cs`, `OtpHasher.cs`.
- Infrastructure/Documents: `PdfRenderer.cs` và tài nguyên font kèm giấy phép.
- Sửa đăng ký DI, queue email và cấu hình option hiện có để dùng trong các luồng nghiệp vụ.

### Identity

- Entities: `UserTwoFactor.cs`, `RecoveryCode.cs`, `AuditLog.cs`; sửa `User.cs`, `PasswordResetToken.cs`.
- Requests: `{ForgotPassword,ResetPassword,SearchUsers,UpdateUser,ChangeUserRole,CreateRole,UpdateRolePermissions,EnableTwoFactor,DisableTwoFactor,VerifyTwoFactor,SearchAuditLogs}Request.cs`.
- Responses: `{Role,Permission,TwoFactorSetup,TwoFactorChallenge,AuditLog}Response.cs`; mở rộng response đăng nhập để hỗ trợ challenge.
- Infrastructure/Interfaces và Repositories: `{IPasswordResetTokenRepository,PasswordResetTokenRepository,IAuditLogRepository,AuditLogRepository,ITwoFactorRepository,TwoFactorRepository}.cs`; mở rộng repository User/Role và implementation `IdentityDirectory.cs`.
- Configurations cho các entity mới; migration Identity mới sinh bằng EF; sửa seeder role/permission và tài khoản demo.
- Service/Interfaces và Services: `{IRoleService,RoleService,IAuditLogService,AuditLogService}.cs`; mở rộng `IAuthService`, `Authservice`, `IUserService`, `UserService`.
- Auth commands: `{ForgotPassword,ResetPassword,EnableTwoFactor,DisableTwoFactor,VerifyTwoFactor,RegenerateRecoveryCodes}Command.cs` cùng handler/validator; bổ sung kiểm tra challenge vào đăng nhập.
- Users commands/queries: `{UpdateUser,ChangeUserRole}Command.cs`, `{SearchUsers,GetUserById}Query.cs` cùng handler/validator.
- Roles commands/queries: `{CreateRole,UpdateRolePermissions}Command.cs`, `{SearchRoles,GetPermissions}Query.cs` cùng handler/validator.
- AuditLogs query: `SearchAuditLogsQuery.cs` cùng handler/validator.
- Presentation: `RolesController.cs`, `AuditLogsController.cs`; mở rộng `AuthController.cs` và `UserController.cs`.

### RealEstate: dữ liệu và infrastructure

- Entities: `{KycVerification,Contract,ContractSignature,ContractOtp,Commission,Invoice,AuditLog,PendingJob,ExportJob}.cs`.
- Enums: `{KycStatus,ContractStatus,CommissionStatus,InvoiceStatus,ExportStatus}.cs`.
- Contexts/Configurations: configuration tương ứng từng entity mới; thêm DbSet vào `RealEstateContext.cs` chỉ để migration/seed.
- Infrastructure/Interfaces: `I{Kyc,Contract,Commission,Invoice,Report,AuditLog,ExportJob}Repository.cs`, `IKycProvider.cs`.
- Infrastructure/Repositories: `{Kyc,Contract,Commission,Invoice,Report,AuditLog,ExportJob}Repository.cs`.
- ReadModels: `{Kyc,Contract,Commission,Invoice,Dashboard,AuditLog,ExportJob}ReadModel.cs` và filter tương ứng.
- Results: `{Kyc,Contract,Commission,Invoice}WriteResult.cs`.
- Migration mới theo từng đợt: `AddKyc`, `AddKycProcedures`, `AddContracts`, `AddContractProcedures`, `AddFinance`, `AddFinanceProcedures`, `AddAuditAndJobs`, `AddReportsAndDataTransferProcedures`; gồm Designer và snapshot EF sinh. Không sửa migration đã apply.
- SQL phải bổ sung bảo vệ xóa dự án/căn có hợp đồng hoạt động, trạng thái căn, ràng buộc tin đang có hợp đồng, khóa phiên bản và audit cho các thao tác hiện có.
- Seed: thêm `DemoDataSeeder.cs`, mở rộng `RealEstateSeeder.cs` để có dữ liệu đủ các trạng thái và ít nhất 2.000 bản ghi.

### RealEstate: DTO, service và API

- Kyc: `{SubmitKyc,ReviewKyc,KycCallback,SearchKyc}Request.cs`, `KycResponse.cs`; `{IKycService,KycService,DemoKycProvider}.cs`; commands `{SubmitKyc,ReviewKyc,ProcessKycCallback}Command.cs`; queries `{GetMyKyc,GetKycById,SearchKyc,DownloadKycDocument}Query.cs`; `KycController.cs`.
- Contracts: `{CreateContract,UpdateContract,SendContractForSigning,SignContract,CancelContract,SearchContracts}Request.cs`, `ContractResponse.cs`; `{IContractService,ContractService}.cs`; commands `{CreateContract,UpdateContract,SendContractForSigning,RequestContractOtp,SignContract,CancelContract}Command.cs`; queries `{GetContractById,SearchContracts,DownloadContractPdf}Query.cs`; `ContractsController.cs`.
- Commissions: `{SearchCommissions,PayCommission,CancelCommission}Request.cs`, `CommissionResponse.cs`; `{ICommissionService,CommissionService}.cs`; commands `{ApproveCommission,PayCommission,CancelCommission}Command.cs`; queries `{GetCommissionById,SearchCommissions}Query.cs`; `CommissionsController.cs`.
- Invoices: `{CreateInvoice,UpdateInvoice,SearchInvoices,RecordInvoicePayment,CancelInvoice}Request.cs`, `InvoiceResponse.cs`; `{IInvoiceService,InvoiceService}.cs`; commands `{CreateInvoice,UpdateInvoice,IssueInvoice,RecordInvoicePayment,CancelInvoice}Command.cs`; queries `{GetInvoiceById,SearchInvoices,DownloadInvoicePdf}Query.cs`; `InvoicesController.cs`.
- Reports: `{ReportFilter,CreateExport,ImportProjects,ImportProperties}Request.cs`, `{Dashboard,ListingReport,ContractReport,ExportJob,ImportResult}Response.cs`; `{IReportService,ReportService}.cs`; queries `{GetDashboard,GetListingReport,GetContractReport,GetExportJob,DownloadExport,DownloadImportTemplate}Query.cs`; commands `{CreateExport,ImportProjects,ImportProperties}Command.cs`; `ReportsController.cs`.
- AuditLogs: `SearchAuditLogsRequest.cs`, `AuditLogResponse.cs`; `{IAuditLogService,AuditLogService}.cs`, `SearchAuditLogsQuery.cs`; `AuditLogsController.cs`.
- Properties: `ReleaseRentedPropertyCommand.cs`, handler/validator; mở rộng service/repository/controller để Admin chuyển căn hết hạn thuê về còn trống.
- Từng feature có file mapping/rules ở gốc UseCases và đầy đủ handler/validator theo use case.
- BackgroundJobs: `{ProcessKycJob,GenerateContractPdfJob,GenerateInvoicePdfJob,GenerateReportJob,DispatchPendingJobsJob}.cs`.
- Templates: `{SaleContractTemplate,RentContractTemplate,InvoiceTemplate,ReportTemplate,EmailTemplates}.cs`.
- Mở rộng `ListingService.cs` để gửi email duyệt/từ chối; mở rộng service danh mục để invalidation cache và ghi audit cùng thao tác ghi.

### Storage, Host và cấu hình

- Storage: `UploadPrivateFileCommand.cs`, handler/validator, DTO response, `PrivateFilesController.cs`; tài liệu KYC thuộc người nộp hoặc Admin, không mở quyền tải chỉ vì biết key.
- Host: `Extensions/{CorsServiceCollectionExtensions,RateLimitServiceCollectionExtensions}.cs`, `Authentication/ActiveUserTokenValidator.cs`.
- Sửa `Program.cs`, appsettings, đăng ký DI của module, csproj liên quan và `Directory.Packages.props`.
- Sửa `Bds.Migration/Program.cs` để đăng ký seed mới và các thành phần cần cho design-time EF; vẫn là executable duy nhất apply migration/seed.
- Sửa Dockerfile cần thiết, `docker-compose.yml`, `.env.example`, `.gitignore`, `.dockerignore`, README và PROJECT_BRIEF.

### Kiểm thử, CI và tài liệu

- Unit: `{PasswordReset,UserManagement,RolePermissions,TwoFactor,KycRules,ContractRules,ContractOtp,CommissionCalculation,InvoiceRules,ReportMapping,PdfTemplates}Tests.cs`.
- Integration/Fixtures: `ApiFactory.cs`, `DatabaseFixture.cs`, `TestData.cs`, `MailpitClient.cs`; cô lập database/test data, không xóa dữ liệu người dùng.
- Integration: `{PasswordReset,Authorization,KycWorkflow,ContractWorkflow,ContractConcurrency,OtpSecurity,CommissionWorkflow,InvoiceWorkflow,ReportScope,PrivateFiles,ImportExport,CacheInvalidation,AuditLog}Tests.cs`.
- Thêm cấu hình coverage và script kiểm tra ngưỡng; `.github/workflows/ci.yml` chạy test cùng PostgreSQL/Redis/Mailpit, kiểm tra migration từ DB rỗng và build Docker image.
- `.github/workflows/deploy.yml`: luồng deploy có điều kiện theo môi trường được cấu hình; không hardcode máy chủ hoặc secret.
- `docs/postman/Bds.Website.postman_collection.json`, `docs/postman/local.postman_environment.json` không chứa token/mật khẩu thật.
- `docs/DEPLOYMENT.md`, `docs/TESTING.md`, `docs/ACCEPTANCE_CHECKLIST.md`; mẫu nhập và ví dụ trong `docs/templates/`.

## Kiểm chứng trước khi báo hoàn thành

```bash
cd backend
dotnet build -warnaserror
dotnet test
cd ..
docker compose --env-file .env.example config --quiet
```

Bổ sung chạy migration trên database rỗng, integration test gồm tranh chấp cùng căn và OTP, đối chiếu báo cáo với dữ liệu gốc, kiểm tra coverage và build Docker image. Báo riêng kết quả từng lệnh, kiểm thử còn thiếu và phần cần cấu hình bên ngoài. Không đánh dấu triển khai thật hoặc SMTP/provider thật là đã kiểm chứng khi chỉ chạy local.
