# Kiểm thử API bằng `curl` — EduHub mini

Trước khi chạy các lệnh bên dưới, đảm bảo đã khởi chạy PostgreSQL (chạy `sql/01-schema.sql` và `sql/02-seed.sql`) và khởi chạy ASP.NET Core Minimal API tại `http://localhost:5000`.

> **Lưu ý trên Windows PowerShell**: Sử dụng `curl.exe` thay cho `curl` (vì `curl` là alias của `Invoke-WebRequest` trong PowerShell) và escape dấu nháy kép bên trong chuỗi JSON.

---

## 1. Xem danh sách đăng ký của một khoá học (`GET`)

- **Mã trạng thái dự kiến**: `200 OK`

```bash
curl -i http://localhost:5000/api/v1/courses/2/registrations
```

---

## 2. Tạo đăng ký mới (`POST`)

- **Mã trạng thái dự kiến**: `201 Created`

```bash
curl -i -X POST http://localhost:5000/api/v1/courses/2/registrations \
  -H "Content-Type: application/json" \
  -d '{"memberId": 4}'
```

### Trường hợp lỗi: Tạo đăng ký trùng lặp

- **Mã trạng thái dự kiến**: `409 Conflict` (`Content-Type: application/problem+json`)

```bash
curl -i -X POST http://localhost:5000/api/v1/courses/2/registrations \
  -H "Content-Type: application/json" \
  -d '{"memberId": 3}'
```

---

## 3. Xác nhận đăng ký (`PATCH`)

Giả sử phiếu đăng ký mới tạo ở bước 2 (hoặc phiếu có `id = 2` ở dữ liệu seed) đang ở trạng thái `pending`:

- **Mã trạng thái dự kiến**: `200 OK`

```bash
curl -i -X PATCH http://localhost:5000/api/v1/courses/2/registrations/2 \
  -H "Content-Type: application/json" \
  -d '{"status": "confirmed"}'
```

---

## 4. Huỷ đăng ký (`DELETE`)

- **Mã trạng thái dự kiến**: `200 OK`

```bash
curl -i -X DELETE http://localhost:5000/api/v1/courses/2/registrations/2
```
