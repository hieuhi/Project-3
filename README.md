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
Cấu hình secrets cho môi trường local bằng `dotnet user-secrets` (không lưu password/JWT key vào Git):

```powershell
cd backend
dotnet user-secrets set "Jwt:Key" "<your-32+-char-dev-secret>" --project EProject.API
dotnet user-secrets set "SeedAdmin:Username" "admin" --project EProject.API
dotnet user-secrets set "SeedAdmin:Email" "admin@eproject.local" --project EProject.API
dotnet user-secrets set "SeedAdmin:Password" "<strong-dev-password>" --project EProject.API
dotnet restore
dotnet ef database update --project EProject.Infrastructure --startup-project EProject.API
dotnet run --project EProject.API
```

#### Biến môi trường bảo mật trên Azure App Service (Production)
- `ConnectionStrings__DefaultConnection`
- `Jwt__Key` (tối thiểu 32 ký tự ngẫu nhiên)
- `Email__Smtp__Username` và `Email__Smtp__Password`
- `Cors__AllowedOrigins__0` (domain Client) và `Cors__AllowedOrigins__1` (domain Admin)
- `Frontend__ClientUrl` (domain Client dùng cho link xác thực email / đặt lại mật khẩu)
- Tùy chọn: `FileUpload__AzureBlobConnectionString` và `FileUpload__AzureBlobContainer` (mặc định `uploads`) để lưu ảnh lên Azure Blob Storage thay vì `wwwroot/uploads`.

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
