# FrontEnd Overview

## 1) Công nghệ chính

- React 19 + TypeScript + Vite.
- Router: `react-router-dom`.
- Server state: `@tanstack/react-query`.
- HTTP client: `axios` + interceptor refresh token.
- UI: Tailwind CSS + Radix UI/shadcn-style components.
- Reporting UI: DevExpress Web Document Viewer (`devexpress-reporting`, `devextreme`).

## 2) Cấu trúc chính

- `src/main.tsx`: bootstrap app (router, query client, context providers, interceptor).
- `src/routes/AppRoutes.tsx`: định nghĩa route public/protected.
- `src/components/layout/*`: `AppLayout`, `Sidebar`, `Topbar`, `RequireAuth`.
- `src/pages/*`: các màn hình theo module (system, students, classes, teachers, reports...).
- `src/services/*`: lớp gọi API theo domain.
- `src/contexts/*`: context cho branch scope, academic year, global search.

## 3) Routing và bảo vệ route

- Public routes: `/login`, `/register`, `/forgot-password`, `/otp`, `/reset-password`.
- Protected routes: dưới `/app`, bọc bởi `RequireAuth`.
- Feature routes nổi bật:
  - `/app/system/school-info`
  - `/app/students`
  - `/app/classes`
  - `/app/teachers`
  - `/app/reports`

## 4) Context dùng chung

- `src/contexts/academic-year-context.tsx`: giữ `selectedAcademicYearId`.
- `src/contexts/branch-scope-context.tsx`: giữ `selectedBranchId`.
- `src/contexts/global-search-context.tsx`: giữ giá trị search dùng chung giữa topbar và page.

## 5) Route map hiện tại

### Public routes

- `/login`
- `/register`
- `/forgot-password`
- `/otp`
- `/reset-password`

### Protected routes dưới `/app`

- `/app` - Trang chủ
- `/app/system/school-info` - Thông tin nhà trường
- `/app/system/academic-years` - Quản lý năm học
- `/app/system/grades` - Quản lý khối học
- `/app/classes` - Danh sách lớp học
- `/app/classes/create` - Khai báo lớp học hàng loạt
- `/app/classes/import-csv` - Import lớp học bằng CSV
- `/app/students` - Danh sách học sinh
- `/app/students/import-excel` - Import học sinh bằng Excel
- `/app/teachers` - Danh sách giáo viên
- `/app/reports` - Hub báo cáo

### Placeholder routes đã khai báo nhưng chưa có màn hình nghiệp vụ riêng

- `account`, `account/change-password`
- `timetable`
- `fees`, `fees/services`
- `collect`, `collect/history`
- `menu`, `menu/items`
- `news`, `news/categories`
- `zalo`
- `system/departments`, `system/subjects`, `system/discounts`, `system/periods`, `system/holidays`, `system/units`, `system/fiscal`, `system/users`, `system/config`, `system/bank-accounts`

## 6) Mapping page -> service

- Auth pages dùng `authService`.
- School info page dùng `schoolService`.
- Academic years page dùng `academicYearService`.
- Grades page dùng `gradeService`.
- Classes pages dùng `classService`, có gọi thêm `gradeService` và `teacherService`.
- Students page dùng `studentService`, có gọi thêm `classService`.
- Teachers page dùng `teacherService`.
- Reports page dùng `reportService`.

## 7) Các luồng UI chính

### Auth

- Login gọi `/auth/login`, lưu access token + refresh token.
- Khi access token hết hạn, interceptor tự gọi `/auth/refresh-token`.
- Nếu refresh thất bại, app clear session và quay về `/login`.

### Quản lý dữ liệu danh mục

- School/AcademicYear/Grade/Class/Teacher/Student đều đi theo pattern:
  - `useQuery` để lấy danh sách
  - `useMutation` cho create/update/delete
  - toast để phản hồi kết quả

### Import dữ liệu

- Lớp học: `ClassesImportCsvPage.tsx` -> `classService.importFromCSV`.
- Học sinh: `StudentsImportExcelPage.tsx` -> `studentService.importStudents`.

### Reporting

- `ReportsPage.tsx` là report hub.
- `WebDocumentReportViewer.tsx` nhúng DevExpress Web Document Viewer.
- Report runtime hiện đang dùng `reportUrl="StudentList"`.

## 8) Ghi chú maintainability

- Ưu tiên fetch/mutate qua React Query thay vì gọi axios trực tiếp trong component.
- CSS override DevExpress cần scope theo class wrapper của viewer để tránh ảnh hưởng global.
- Các page đang phụ thuộc context `branch` và `academic year`, nên nếu đổi topbar/filter phải rà lại query keys của React Query.
