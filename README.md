# CafeHub

Hệ thống gọi món bằng QR tại bàn cho quán cà phê. Repo đang ở giai đoạn MVP lát dọc **US-01** (quét QR mở/tham gia phiên bàn, xem menu).

Tài liệu phân tích/thiết kế/lộ trình: `docs/superpowers/specs/2026-12-07-cafehub-goi-mon-qr-tai-ban/` (mở `index.html` bằng trình duyệt, không cần build).

## Đã có (US-01)

- `POST /api/v1/public/tables/{tableCode}/enter`: mở hoặc tham gia phiên bàn đang mở, trả session token.
- `GET /api/v1/public/sessions/current`: lấy trạng thái phiên hiện tại (header `X-Table-Session-Token`).
- `GET /api/v1/public/menu`: menu công khai theo danh mục.
- UI mobile `/t/:tableCode`: quét QR vào bàn, xem menu, trạng thái loading/error/empty/phiên đã kết thúc.
- Seed local: 10 bàn (`B01`..`B10`) và 6 món mẫu.

Chưa làm: US-02..US-09 (chọn món/giỏ/gửi đơn/gọi nhân viên/bếp/thu ngân/thanh toán/quản trị).

## Yêu cầu môi trường

- .NET SDK 10.0.401 (`global.json`)
- Node.js 26+, pnpm 12+
- PostgreSQL 17 local (hoặc Docker Desktop)

## Chạy local (US-01)

```powershell
# 1) PostgreSQL (chọn 1)
docker compose up -d
# hoặc dùng PostgreSQL 17 local đã cài sẵn

# 2) Tạo/chọn DB local riêng (không dùng DB dùng chung)
# Ví dụ DB: cafehub_us01

# 3) Cấu hình local (không commit secret)
$env:ConnectionStrings__Postgres = "Host=localhost;Port=5432;Database=cafehub_us01;Username=<user>;Password=<password>"
$env:Sessions__TokenSecret = "<random-dev-secret>"

# 4) Apply migration local (chỉ DB local)
dotnet tool run dotnet-ef database update -p src/CafeHub.Infrastructure -s src/CafeHub.Infrastructure

# 5) Backend
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --project src/CafeHub.WebApi --no-launch-profile --urls http://127.0.0.1:5162

# 6) Frontend
cd frontend
pnpm install --frozen-lockfile
$env:VITE_API_BASE_URL = "http://127.0.0.1:5162"
pnpm dev
```

Mở: `http://localhost:5173/t/B05` (hoặc `/t/B01`).

## Lưu ý vận hành/dev

- **Không tự chạy migration lên DB dùng chung/staging/prod.**
- `Sessions:TokenSecret` phải được cấu hình ngoài source control cho môi trường thật. Nếu thiếu secret, hệ thống dùng key ngẫu nhiên theo process (token cũ mất hiệu lực sau restart).
- Token phiên khách lưu ở `sessionStorage` (có rủi ro XSS; chấp nhận cho MVP US-01, sẽ harden khi có auth/BFF).
- Session token là opaque; DB chỉ lưu hash. API chỉ dùng header `X-Table-Session-Token`.

## Migration

```bash
dotnet tool run dotnet-ef migrations add <Name> -p src/CafeHub.Infrastructure -s src/CafeHub.Infrastructure -o Persistence/Migrations
dotnet tool run dotnet-ef migrations script --idempotent -p src/CafeHub.Infrastructure -s src/CafeHub.Infrastructure
```

## Cổng chất lượng

```bash
dotnet build CFHub.slnx -warnaserror
dotnet test
dotnet format --verify-no-changes

cd frontend
pnpm lint
pnpm typecheck
pnpm test
pnpm build
```
