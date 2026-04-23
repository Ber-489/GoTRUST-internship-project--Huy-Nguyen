# EduPay Project Docs

Thư mục này tổng hợp tài liệu kỹ thuật được rút ra từ code hiện tại của project.

## Mục lục

- `frontend-overview.md` - Kiến trúc FrontEnd, routing, state, API client, cách chạy.
- `backend-overview.md` - Kiến trúc BackEnd theo layer, DI, auth, background jobs, cách chạy.
- `reporting-devexpress.md` - Luồng báo cáo DevExpress (viewer + export PDF).
- `architecture-conventions.md` - Quy ước clean architecture và style API trong dự án.
- `setup-runbook.md` - Hướng dẫn chạy local, cấu hình, checklist smoke test.
- `system-flows.md` - Luồng auth, import, report, mapping FrontEnd -> BackEnd.

## Mục tiêu tài liệu

- Giúp hiểu nhanh.
- Thống nhất cách tổ chức code giữa FrontEnd và BackEnd.
- Làm baseline để review/refactor và viết báo cáo thực tập.

## Cách dùng

1. Đọc `architecture-conventions.md` trước để hiểu nguyên tắc chung.
2. Đọc `frontend-overview.md`, `frontend-features.md`, `backend-overview.md`, `backend-features.md`.
3. Đọc `setup-runbook.md` khi cần chạy project hoặc kiểm tra cấu hình môi trường.
4. Đọc `system-flows.md` nếu cần hiểu luồng xuyên suốt FE -> BE.
5. Nếu làm báo cáo liên quan xuất báo cáo/in ấn, đọc thêm `reporting-devexpress.md`.
