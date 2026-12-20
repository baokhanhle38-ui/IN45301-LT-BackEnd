# EduHub mini — Bài tập 02

Bài làm cho Bài tập 02, môn **IN4533 — Lập trình Back End**.

## Cấu trúc thư mục

```text
sql/
  01-schema.sql       # Tạo 3 bảng members, courses, registrations
  02-seed.sql         # Dữ liệu mẫu (5 members, 4 courses, 7 registrations)
  03-queries.sql      # 3 câu truy vấn (a), (b), (c)
docs/
  api.md              # Thiết kế REST API và JSON mẫu (RFC 9457)
  requests.md         # Các lệnh curl kiểm thử API
  images/             # Ảnh chụp màn hình kết quả chạy SQL và API
src/                  # Minimal API (.NET 10 + Npgsql)
docker-compose.yml    # PostgreSQL 18 chạy qua Docker
```

## Cách cài đặt PostgreSQL đã chọn

- **Chọn cách 1: Docker Compose** (`postgres:18`, CSDL `eduhub_bt02`, user/password `postgres`, ánh xạ cổng `5439:5432` để tránh xung đột với PostgreSQL cài sẵn trên Windows ở cổng `5432`).

## Hướng dẫn chạy

1. Khởi chạy PostgreSQL:
   ```powershell
   docker compose up -d --wait
   ```
2. Nạp schema, dữ liệu mẫu và chạy truy vấn:
   ```powershell
   Get-Content -Encoding UTF8 sql\01-schema.sql  | docker compose exec -T postgres psql -U postgres -d eduhub_bt02
   Get-Content -Encoding UTF8 sql\02-seed.sql    | docker compose exec -T postgres psql -U postgres -d eduhub_bt02
   Get-Content -Encoding UTF8 sql\03-queries.sql | docker compose exec -T postgres psql -U postgres -d eduhub_bt02
   ```
3. Chạy Minimal API (.NET SDK 10):
   ```powershell
   cd src
   dotnet run
   ```
   API lắng nghe tại `http://localhost:5000`.
4. Kiểm thử các endpoint theo danh sách lệnh trong [docs/requests.md](docs/requests.md).

## Minh chứng kết quả

### 1. Khởi chạy PostgreSQL (Docker) & nạp schema / dữ liệu mẫu
![Khởi chạy Docker và nạp SQL](docs/images/01-docker-sql-setup.jpg)

### 2. Kết quả chạy 3 câu truy vấn (`sql/03-queries.sql`)
![Kết quả 3 câu truy vấn SQL](docs/images/02-sql-queries.png)

### 3. Khởi chạy Minimal API (`dotnet run`)
![Khởi chạy Minimal API](docs/images/02-api-running.jpg)

### 4. Kiểm thử `GET` danh sách đăng ký (`200 OK`)
![Kiểm thử GET 200 OK](docs/images/03-curl-get-200.jpg)

### 5. Kiểm thử `PATCH` xác nhận (`200 OK`) và `POST` trùng đăng ký (`409 Conflict` — Problem Details)
![Kiểm thử PATCH 200 và POST 409](docs/images/04-curl-patch-200-post-409.jpg)

