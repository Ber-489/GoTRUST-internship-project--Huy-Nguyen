# System Flows

## 1) Auth flow

### Login

1. User submit form ở `LoginPage`.
2. FrontEnd gọi `authService.login`.
3. BackEnd `LoginEndpoint` -> command/handler Auth.
4. Backend trả `accessToken`, `refreshToken`, `user`.
5. FrontEnd lưu token + user vào storage.

### Refresh token

1. Request trả về `401`.
2. `src/services/interceptors.ts` chặn lỗi.
3. FrontEnd gọi `/auth/refresh-token`.
4. Nếu thành công, request cũ được retry.
5. Nếu thất bại, session bị xóa và điều hướng về `/login`.

### Logout

1. FrontEnd gọi `/auth/logout`.
2. Backend revoke refresh token.
3. FrontEnd clear storage.

## 2) FE page -> BE endpoint flow

### School

- FE: `SchoolInfoPage.tsx`
- Service: `schoolService.ts`
- BE: `Api/Endpoints/School/*`

### Academic Years

- FE: `AcademicYearsPage.tsx`
- Service: `academicYearService.ts`
- BE: `Api/Endpoints/AcademicYears/*`

### Grades

- FE: `GradesPage.tsx`
- Service: `gradeService.ts`
- BE: `Api/Endpoints/Grades/*`

### Classes

- FE: `ClassesPage.tsx`, `ClassesCreatePage.tsx`, `ClassesImportCsvPage.tsx`
- Service: `classService.ts`
- BE: `Api/Endpoints/Classes/*`

### Students

- FE: `StudentsPage.tsx`, `StudentsImportExcelPage.tsx`
- Service: `studentService.ts`
- BE: `Api/Endpoints/Students/*`

### Teachers

- FE: `TeachersPage.tsx`
- Service: `teacherService.ts`
- BE: `Api/Endpoints/Teachers/*`

### Reports

- FE: `ReportsPage.tsx`, `WebDocumentReportViewer.tsx`
- Service: `reportService.ts`
- BE: `Api/Endpoints/Reports/*`, `DocumentViewerController.cs`

## 3) Import flow

### Import lớp học bằng CSV

1. FE upload file tại `ClassesImportCsvPage`.
2. `classService.importFromCSV` gửi multipart request.
3. `ImportClassesEndpoint` nhận file.
4. `ImportClassHandler` gọi `ICsvImportService`.
5. Infrastructure parse CSV, map model, validate rồi ghi DB.

### Import học sinh bằng Excel/CSV

1. FE upload file tại `StudentsImportExcelPage`.
2. `ImportStudentsEndpoint` phân nhánh theo loại file.
3. Handler gọi `IExcelImportService` hoặc `IStudentCsvImportService`.
4. Dữ liệu hợp lệ được map sang entity và lưu DB.

## 4) Reporting flow

### Xem report trực tiếp trên UI

1. FE render `WebDocumentReportViewer` với `reportUrl`.
2. Viewer gọi backend callback `/DXXRDV`.
3. `EduPayReportStorageWebExtension` resolve template/layout.
4. `EduPayReportProviderAsync` dựng report runtime.
5. Viewer render tài liệu cho người dùng.

### Export report

1. FE gọi `reportService`.
2. BE vào `Api/Endpoints/Reports/*`.
3. `ReportExportService` gọi data loader + report factory.
4. Backend trả file PDF/XLSX/DOCX.

## 5) Database/domain flow ở mức cao

- `School` có nhiều `Branch`.
- `AcademicYear` gắn với `Branch`.
- `Class` gắn `AcademicYear`, `Branch`, và có thể gắn `HomeroomTeacher`.
- `Student` gắn với `ClassRoom`.
- Auth và OTP dùng các entity riêng như `User`, `RefreshToken`, `OtpSession`.
