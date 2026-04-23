# Reporting with DevExpress

## 1) Mục tiêu

Module reporting phục vụ 2 nhu cầu:

- Xem báo cáo trực tiếp trên UI (Web Document Viewer).
- Xuất file (đặc biệt PDF cho danh sách học sinh).

## 2) Thành phần chính

### FrontEnd

- `src/pages/reports/ReportsPage.tsx`: màn hình report hub.
- `src/pages/reports/WebDocumentReportViewer.tsx`: nhúng DevExpress viewer.
- `src/index.css`: CSS override để fix toolbar/layout/scroll trong viewer.

### BackEnd

- `Api/Controllers/Reports/DocumentViewerController.cs`: controller callback cho DevExpress viewer (`DXXRDV`).
- `Api/Infrastructure/EduPayReportStorageWebExtension.cs`: resolve tên report và layout `.repx`.
- `Infrastructure/Reporting/EduPayReportProviderAsync.cs`: cấp report runtime cho viewer.
- `Infrastructure/Reporting/StudentList/*`: factory + data loader + row model cho StudentList report.
- `Infrastructure/Reporting/Templates/StudentList.repx`: template report definition (đặt ở Infrastructure layer).
- `Infrastructure/Services/ReportExportService.cs`: export report ra PDF/XLSX/DOCX.

## 3) Luồng xem báo cáo trên UI

1. FrontEnd mở `WebDocumentReportViewer` với `reportUrl` (ví dụ `StudentList`).
2. DevExpress viewer gọi callback backend qua `DXXRDV`.
3. Storage extension normalize report name + lấy layout template.
4. Report provider tải dữ liệu và tạo report instance runtime.
5. Viewer render report cho người dùng.

## 4) Luồng export PDF

1. FrontEnd gọi endpoint report export (query theo `type`/filter).
2. BackEnd dùng `ReportExportService`.
3. `StudentListReportDataLoader` lấy dữ liệu từ DB theo filter.
4. `StudentListReportFactory` build `XtraReport`.
5. Export ra bytes PDF và trả về response file.

## 5) Quy ước kiến trúc đã thống nhất

- File `.repx` thuộc Infrastructure (`Reporting/Templates`).
- Business APIs vẫn đi theo Carter endpoints.
- MVC controller giữ lại cho integration đặc thù DevExpress.

## 6) Các điểm cần lưu ý khi chỉnh sửa

- Nếu đổi report name (`StudentList`), phải sync cả FE `reportUrl` và backend normalize logic.
- CSS DevExpress cần scope để tránh đè style global.
- Khi đổi layout viewer, nên verify lại:
  - vị trí toolbar
  - scroll behavior
  - export icon/dropdown alignment
