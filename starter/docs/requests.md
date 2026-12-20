# Lệnh kiểm thử API (curl)

Chạy API tại `http://localhost:5000` (sau khi đã nạp `sql/01-schema.sql` và `sql/02-seed.sql`). Thêm `-i` để hiển thị mã trạng thái và header HTTP.

```bash
# 1. Xem danh sách đăng ký của khoá 2 — 200 OK
curl -i http://localhost:5000/api/v1/courses/2/registrations

# 2. Tạo đăng ký mới (thành viên 5 vào khoá 2) — 201 Created (kèm header Location)
curl -i -X POST http://localhost:5000/api/v1/courses/2/registrations \
  -H "Content-Type: application/json" \
  -d '{"memberId": 5}'

# 3. Tạo đăng ký trùng (chạy lại lệnh 2) — 409 Conflict (Problem Details)
curl -i -X POST http://localhost:5000/api/v1/courses/2/registrations \
  -H "Content-Type: application/json" \
  -d '{"memberId": 5}'

# 4. Xác nhận đăng ký số 2 — 200 OK
curl -i -X PATCH http://localhost:5000/api/v1/registrations/2 \
  -H "Content-Type: application/json" \
  -d '{"status": "confirmed"}'

# 5. Huỷ đăng ký số 2 — 200 OK
curl -i -X PATCH http://localhost:5000/api/v1/registrations/2 \
  -H "Content-Type: application/json" \
  -d '{"status": "cancelled"}'

# 6. Khoá học không tồn tại — 404 Not Found
curl -i http://localhost:5000/api/v1/courses/99/registrations
```
