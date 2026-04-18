# EduPay

Ứng dụng quản lý trường học (học sinh, giáo viên, lớp, năm học, báo cáo, nhập/xuất dữ liệu). Repo gồm **frontend React (Vite)** và **backend ASP.NET Core**.

## Cấu trúc thư mục

| Thư mục | Mô tả |
|----------|--------|
| `FrontEnd/` | React 19 + Vite + TanStack Query + shadcn/ui |
| `BackEnd/Api/` | ASP.NET Core host, Carter endpoints, Serilog, JWT |
| `BackEnd/Application/` | MediatR handlers, FluentValidation, CQRS |
| `BackEnd/Infrastructure/` | EF Core, repositories, import/export (Excel/CSV), cache |
| `BackEnd/Domain/` | Entities |

## Yêu cầu môi trường

- **.NET 8 SDK**
- **Node.js 20+** 
- **PostgreSQL** 
- **MongoDB** 
- **Docker** 

## Chạy nhanh (Development)

### Backend

```bash
cd BackEnd/Api
cp .env.example .env   # chỉnh giá trị thật trong .env 
dotnet run
```

### Frontend

```bash
cd FrontEnd
npm install
npm run dev
```

### Database & EF Core

- `appsettings.json`: `UseInMemoryDb` mặc định `true` cho demo local.
- Production: cần `UseInMemoryDb=false`, Postgres + Mongo đầy đủ; áp dụng migration:

## Stack kỹ thuật (tóm tắt)

| Hạng mục | Công nghệ |
|----------|-----------|
| API | Minimal API + **Carter**, Swagger |
| CQRS | **MediatR** |
| ORM | **EF Core** (PostgreSQL / InMemory) |
| Validation | **FluentValidation** + pipeline behavior |
| Auth | **JWT** Bearer |
| Log | **Serilog** (console + Mongo sink khi có connection string) |
| Cache | Redis (nếu cấu hình) + memory cache |
| Retry | **Polly** (một số repository) |
| Jobs | **Hangfire** (PostgreSQL storage khi bật) |
| FE | React, Vite, Axios, TanStack Query |

## Scripts frontend

| Lệnh | Mô tả |
|------|--------|
| `npm run dev` | Dev server Vite |
| `npm run build` | Build production |
| `npm run preview` | Xem bản build |
| `npm run lint` | ESLint |# GoTRUST-internship-project--Huy-Nguyen
