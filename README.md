# Project-3 (Heritage Trail)

Hệ thống quản lý và khám phá di sản gồm 4 thành phần:

- `backend/` — ASP.NET Core (.NET 10) Web API theo kiến trúc Clean Architecture (`Domain`, `Application`, `Infrastructure`, `API`).
- `admin/` — Trang quản trị (React 19 + Vite + Ant Design).
- `client/` — Trang người dùng (React 19 + TypeScript + Tailwind CSS v4 + React Router v7).
- `mobile/` — Ứng dụng di động (Flutter).

---

## Yêu cầu môi trường

- **.NET SDK 10.0+** (cho `backend/`)
- **SQL Server** (cho `backend/`)
- **Node.js 20+** & **npm** (cho `admin/` và `client/`)
- **Flutter SDK 3.7+** (cho `mobile/`)

---

## Hướng dẫn chạy từng thành phần

### 1. Backend (`backend/`)
Cấu hình chuỗi kết nối `ConnectionStrings:DefaultConnection` và `Jwt:Key` (tối thiểu 32 ký tự) trong `backend/EProject.API/appsettings.Development.json` hoặc User Secrets, sau đó chạy:

```powershell
cd backend
dotnet restore
dotnet run --project EProject.API
```

### 2. Admin (`admin/`)
Có thể cấu hình `VITE_API_BASE_URL` trong file `.env` (mặc định trỏ về API production nếu không đặt).

```powershell
cd admin
npm install
npm run dev
```

### 3. Client (`client/`)
```powershell
cd client
npm install
npm run dev
```

### 4. Mobile (`mobile/`)
Mặc định `ApiService` trỏ về `http://10.0.2.2:5186` (Android Emulator).

```powershell
cd mobile
flutter pub get
flutter run
```
