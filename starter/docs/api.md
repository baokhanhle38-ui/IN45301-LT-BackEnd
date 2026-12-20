# Thiết kế REST API — registrations

Tiền tố chung: `/api/v1`. Định dạng dữ liệu: JSON (`application/json`); lỗi tuân theo chuẩn Problem Details (`application/problem+json`, RFC 9457).

## Bảng đặc tả endpoint

| Chức năng | Method | URI | Mã thành công | Mã lỗi có thể gặp |
|---|---|---|---|---|
| Xem danh sách đăng ký của một khoá học | `GET` | `/api/v1/courses/{courseId}/registrations` | `200 OK` | `404` (khoá học không tồn tại) |
| Tạo đăng ký | `POST` | `/api/v1/courses/{courseId}/registrations` | `201 Created` (kèm header `Location`) | `400` (`memberId` không hợp lệ), `404` (khoá học hoặc thành viên không tồn tại), `409` (trùng đăng ký hoặc khoá học đã đủ chỗ) |
| Xác nhận đăng ký | `PATCH` | `/api/v1/registrations/{id}` (body `{"status": "confirmed"}`) | `200 OK` | `400` (`status` không hợp lệ), `404` (không tìm thấy đăng ký), `409` (đăng ký đã bị huỷ) |
| Huỷ đăng ký | `PATCH` | `/api/v1/registrations/{id}` (body `{"status": "cancelled"}`) | `200 OK` | `400` (`status` không hợp lệ), `404` (không tìm thấy đăng ký), `409` (đăng ký đã bị huỷ trước đó) |

**Ghi chú thiết kế:**
- URI sử dụng danh từ số nhiều (`courses`, `registrations`), không chứa động từ.
- Thao tác xác nhận và huỷ được thể hiện bằng cập nhật trường `status` qua `PATCH` (huỷ là xoá mềm `status = 'cancelled'` để giữ lịch sử trong CSDL).

## JSON mẫu cho chức năng tạo đăng ký

### Request

```http
POST /api/v1/courses/2/registrations
Content-Type: application/json

{
  "memberId": 5
}
```

### Response thành công (`201 Created`)

```http
HTTP/1.1 201 Created
Location: /api/v1/registrations/8
Content-Type: application/json

{
  "id": 8,
  "memberId": 5,
  "courseId": 2,
  "status": "pending"
}
```

### Response lỗi trùng đăng ký (`409 Conflict` — Problem Details RFC 9457)

```http
HTTP/1.1 409 Conflict
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Duplicate registration",
  "status": 409,
  "detail": "Member 5 has already registered for course 2.",
  "instance": "/api/v1/courses/2/registrations"
}
```
