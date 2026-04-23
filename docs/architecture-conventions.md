# Architecture Conventions

## 1) Mục tiêu

Thống nhất cách code để không bị lệch style và dễ maintain theo clean architecture.

## 2) Quy ước theo layer

- `Domain`: chỉ chứa domain model/rule cốt lõi, không phụ thuộc infra/framework.
- `Application`: chứa use case, DTO, command/query/handler, interface abstraction.
- `Infrastructure`: implement các interface của `Application`, xử lý DB/external services.
- `Api`: nhận request, map endpoint/controller, cấu hình host/pipeline.

## 3) Quy ước API style

- Mặc định dùng Carter endpoints cho business API (`Api/Endpoints`).
- Controller chỉ dùng cho framework integration đặc thù (hiện tại: DevExpress viewer callback).
- Không tạo mới business logic trong controller.

## 4) Quy ước DI

- Mỗi layer có `DependencyInjection.cs`.
- `Program.cs` chỉ orchestration:
  - load env
  - configure host logging
  - gọi extension register/use theo layer
  - `app.Run()`
- MediatR pipeline behaviors như `ValidationBehavior` thuộc `Application`, không đăng ký ở `Api`.

## 5) Quy ước đặt tên và anti-smell đã áp dụng

- Tránh suffix `Stub` cho implementation chạy production (`OtpRepository`, `CurrentUserService`).
- Tránh duplicate concept adapter/service nếu không tạo thêm giá trị.
- Các thành phần reporting gom theo feature (`Reporting/StudentList/*`).

## 6) Quy ước report

- Template `.repx` đặt tại `Infrastructure/Reporting/Templates`.
- `Api` không giữ resource logic của report definition.
- Provider + data loader/factory nằm ở Infrastructure.

## 7) Checklist khi thêm feature mới

- Có interface ở `Application` (nếu cần crossing layer) chưa?
- Handler/validator đã nằm đúng module CQRS chưa?
- Endpoint đã theo Carter module chưa?
- DI đã đăng ký đúng layer chưa?
- Có docs cập nhật trong thư mục `docs` chưa?
