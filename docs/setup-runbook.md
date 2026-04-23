# Setup Runbook

## 1) Chạy FrontEnd local

Tại thư mục `FrontEnd`:

- `npm install`
- `npm run dev`
- `npm run build`
- `npm run lint`

### Ghi chú

- FrontEnd gọi API tương đối qua `/api`.
- Axios client trung tâm nằm ở `src/services/axiosClient.ts`.
- Nếu đổi base path/proxy, phải kiểm tra lại login, refresh token, import và reporting viewer.

## 2) Chạy BackEnd local

Tại thư mục `BackEnd`:

- `dotnet restore EduPay.slnx`
- `dotnet build EduPay.slnx`
- `dotnet run --project Api/Api.csproj`

## 3) Cấu hình BackEnd quan trọng

### App settings

- `UseInMemoryDb`
- `SeedDemoData`
- `ConnectionStrings:Postgres`
- `ConnectionStrings:Redis`
- `ConnectionStrings:Mongo`
- `Jwt:*`
- `Smtp:*`

### `.env`

Mẫu biến môi trường nằm ở `BackEnd/Api/.env.example`:

- `ASPNETCORE_ENVIRONMENT`
- `DOTNET_ENVIRONMENT`
- `Smtp__*`
- `ConnectionStrings__Postgres`
- `ConnectionStrings__Mongo`

## 4) Chế độ chạy thường dùng

### Demo/dev nhanh

- Bật `UseInMemoryDb=true` trong `appsettings.json`.
- Không cần Postgres.
- Một số chức năng nền như Hangfire theo Postgres sẽ không bật.

### Dev gần production hơn

- Dùng `UseInMemoryDb=false`.
- Cấp `ConnectionStrings:Postgres`.
- Nếu cần centralized logging thì cấp thêm Mongo.

## 5) Endpoint và công cụ hỗ trợ

- Swagger UI: `/swagger`
- Health check: `/api/health`
- Hangfire dashboard: `/hangfire` khi chạy development và có Postgres
- DevExpress viewer callback: `/DXXRDV`
