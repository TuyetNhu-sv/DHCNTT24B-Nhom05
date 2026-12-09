# CafeHub frontend

Khung React cho giai đoạn 1: Vite + React + TypeScript strict + Tailwind CSS v4,
TanStack Query, React Hook Form + Zod, axios. Chưa có tính năng nghiệp vụ nào.

## Lệnh

```bash
pnpm install --frozen-lockfile
pnpm dev          # http://localhost:5173
pnpm lint
pnpm typecheck
pnpm test
pnpm build
```

`VITE_API_BASE_URL` lấy từ `.env` (xem `.env.example`). Mặc định gọi `/api/v1`
qua proxy cùng origin; khi chạy tách cổng thì trỏ về `http://localhost:5162`.

Token phiên nhân viên dự kiến dùng cookie `HttpOnly`; không lưu token trong
`localStorage`. Luồng refresh một lần nằm trong `src/lib/http.ts`.
