# IN4533 — Bài tập 02: EduHub mini (PostgreSQL & REST API)

- **Họ và tên**: `<Lê Bảo Khanh>`
- **MSSV**: `<0024419346>`
- **Học phần**: Lập trình Back End (IN4533)

---

## 1. Cấu trúc thư mục

```text
IN4533-BT02-<0024419346>/
├── sql/
│   ├── 01-schema.sql      # Tạo bảng members, courses, registrations và các ràng buộc
│   ├── 02-seed.sql        # Dữ liệu mẫu (5 thành viên, 4 khoá học, 6 phiếu đăng ký)
│   └── 03-queries.sql     # 3 truy vấn báo cáo (JOIN, LEFT JOIN + GROUP BY, chưa đăng ký)
├── docs/
│   ├── api.md             # Bảng thiết kế REST API và JSON mẫu (RFC 9457)
│   ├── requests.md        # Các lệnh curl kiểm thử 4 chức năng
│   └── images/            # Ảnh chụp màn hình kết nối PostgreSQL và kết quả gọi thử API
├── src/                   # Mã nguồn ASP.NET Core Minimal API kết nối PostgreSQL
│   ├── EduHubApi.csproj
│   ├── Program.cs
│   └── appsettings.json
└── README.md
```

---

## 2. Cách cài đặt PostgreSQL

- **Phương thức**: Cài đặt trực tiếp PostgreSQL 19 trên Windows (bộ cài chính thức từ [postgresql.org](https://www.postgresql.org/download/windows/)).
- **Công cụ kết nối**: `psql` (`C:\Program Files\PostgreSQL\19\bin\psql.exe`) hoặc pgAdmin 4.

### Tạo cơ sở dữ liệu và chạy 3 tệp SQL

```powershell
# 1. Tạo cơ sở dữ liệu eduhub
& "C:\Program Files\PostgreSQL\19\bin\psql.exe" -U postgres -c "CREATE DATABASE eduhub;"

# 2. Chạy lần lượt 3 tệp SQL
& "C:\Program Files\PostgreSQL\19\bin\psql.exe" -U postgres -d eduhub -f sql/01-schema.sql
& "C:\Program Files\PostgreSQL\19\bin\psql.exe" -U postgres -d eduhub -f sql/02-seed.sql
& "C:\Program Files\PostgreSQL\19\bin\psql.exe" -U postgres -d eduhub -f sql/03-queries.sql
```

---

## 3. Cách chạy ASP.NET Core Minimal API

> **Lưu ý bảo mật**: Không ghi mật khẩu thật vào `src/appsettings.json` trước khi push lên GitHub. Truyền chuỗi kết nối qua biến môi trường hoặc tệp `src/appsettings.Development.json` (đã nằm trong `.gitignore`).

```powershell
# Thiết lập chuỗi kết nối qua biến môi trường (thay YOUR_PASSWORD bằng mật khẩu PostgreSQL của bạn)
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5432;Database=eduhub;Username=postgres;Password=YOUR_PASSWORD"

# Chạy API tại http://localhost:5000
dotnet run --project src/EduHubApi.csproj
```

Sau khi ứng dụng khởi chạy, mở terminal khác và chạy các lệnh kiểm thử trong [docs/requests.md](docs/requests.md).

---

## 4. Ảnh chụp màn hình

### 4.1. Kết nối PostgreSQL thành công (`psql`)

![Kết nối PostgreSQL thành công](docs/images/postgres-connected.png)

### 4.2. Kết quả gọi thử API bằng `curl` (`GET`, `POST`, `PATCH`, `DELETE`)

![Kết quả gọi thử API](docs/images/api-test.jpg)
