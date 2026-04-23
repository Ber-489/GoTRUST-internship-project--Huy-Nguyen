# BackEnd Overview

## 1) Kiến trúc layer

BackEnd chia thành 4 project:

- `Api`: host, endpoint/controller, middleware, app pipeline.
- `Application`: use cases, MediatR CQRS handlers, validators, interfaces.
- `Infrastructure`: EF Core, repository, security, report/export, external services.
- `Domain`: entities, enums, domain constants.

Định hướng: `Api -> Application -> Domain`, và `Infrastructure` implement các interface của `Application`.

## 2) API style hiện tại

- Business API dùng Carter endpoints (`Api/Endpoints/**`).
- MVC Controller chỉ giữ cho integration framework (DevExpress Web Document Viewer callback).
- Quy ước: không thêm business APIs mới vào controllers.

## 3) Dependency Injection theo layer

- `Infrastructure/DependencyInjection.cs`: register DB, repositories, security, cache, report services.
- `Application/DependencyInjection.cs`: register MediatR, FluentValidation validators, và `ValidationBehavior<TRequest, TResponse>`.
- `Api/DependencyInjection.cs`: register concerns của API layer (Swagger, CORS, auth, Carter, Hangfire, DevExpress integration, middleware pipeline).
- `Program.cs`: giữ mỏng, chỉ orchestration (`AddInfrastructure`, `AddApplication`, `AddApiLayer`, `UseApiLayer`).

## 4) Module nghiệp vụ hiện có

### Auth

- Endpoint group: `Api/Endpoints/Auth`
- Command/query/handler: `Application/Features/Auth/*`
- Hỗ trợ:
  - Login: cấp token.
  - Logout: revoke token.
  - Refresh token: validate + rotate token.
  - OTP flow dùng `OtpSessions` + email sender, cleanup theo lịch bằng Hangfire.
    - OTP cho đăng ký
    - OTP cho quên mật khẩu / set password
  - Lấy current user

### School và Branch

- Endpoint group: `Api/Endpoints/School`
- Feature: `Application/Features/School/*`
- Repository chính: `Infrastructure/Repositories/SchoolRepository.cs`

### Academic Years

- Endpoint group: `Api/Endpoints/AcademicYears`
- Feature: `Application/Features/AcademicYears/*`

### Grades

- Endpoint group: `Api/Endpoints/Grades`
- Feature: `Application/Features/Grades/*`

### Classes

- Endpoint group: `Api/Endpoints/Classes`
- Feature: `Application/Features/Classes/*`
- Hỗ trợ:
  - CRUD lớp học
  - tạo batch lớp học
  - import CSV
  - export template

### Students

- Endpoint group: `Api/Endpoints/Students`
- Feature: `Application/Features/Students/*`
- Hỗ trợ:
  - CRUD học sinh
  - xóa hàng loạt
  - import Excel/CSV
  - export template

### Teachers

- Endpoint group: `Api/Endpoints/Teachers`
- Feature: `Application/Features/Teachers/*`

### Reports

- Endpoint group: `Api/Endpoints/Reports`
- Feature: `Application/Features/Reports/*`
- Framework callback controller: `Api/Controllers/Reports/DocumentViewerController.cs`

## 5) Cross-cutting concerns

### Validation

- Validators nằm ở `Application/Features/*/Validators`.
- `ValidationBehavior<TRequest, TResponse>` nằm ở `Application/Common/Behaviors`.
- Registration của validation pipeline thuộc `Application/DependencyInjection.cs`.

### Exception handling

- `Api/Middleware/ExceptionMiddleware.cs` chuẩn hóa response lỗi.

### Authentication / Authorization

- JWT bearer auth cấu hình ở `Api/DependencyInjection.cs`.
- Token generation/validation nằm ở `Infrastructure/Security/JwtTokenService.cs`.
- Refresh token service nằm ở `Infrastructure/Services/RefreshTokenServiceImpl.cs`.

### Background work

- `DbSeederHostedService`: migrate/seed lúc startup.
- `OtpCleanupRecurringJob`: dọn OTP hết hạn theo lịch Hangfire.

## 6) Data access và persistence

- EF Core với `AppDbContext` tại `Infrastructure/Data/AppDbContext.cs`.
- Dev/demo có thể chạy InMemory DB.
- Khi `UseInMemoryDb=false`, app dùng PostgreSQL.
- Repo pattern đang dùng theo hướng hybrid:
  - một số handler dùng repository abstraction
  - một số handler dùng `IAppDbContext`

## 7) Import / export / reporting

- Import Excel học sinh: `Infrastructure/Services/ExcelImportService.cs`
- Import CSV học sinh: `Infrastructure/Services/StudentCsvImportService.cs`
- Import CSV lớp học: `Infrastructure/Services/CsvImportService.cs`
- Export template: `Infrastructure/Services/TemplateExportService.cs`
- Export report: `Infrastructure/Services/ReportExportService.cs`
- Runtime report provider: `Infrastructure/Reporting/EduPayReportProviderAsync.cs`

## 8) Luồng request chuẩn

1. Request đi vào Carter endpoint ở `Api/Endpoints/*`.
2. Endpoint gửi command/query qua MediatR.
3. `ValidationBehavior` chạy validator trước handler.
4. Handler ở `Application` gọi abstraction hoặc DbContext/repository.
5. `Infrastructure` xử lý DB/external service.
6. Kết quả trả về endpoint rồi serialize ra HTTP response.

## 9) Ghi chú production

- Không dùng `UseInMemoryDb=true` ở production.
- Bắt buộc có connection string Postgres ở production.
- Nếu dùng centralized logging, cần cấu hình Mongo connection cho sink Serilog.
