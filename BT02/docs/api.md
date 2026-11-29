# Thiết kế REST API — EduHub mini

Base URL (môi trường phát triển): `http://localhost:5000`  
Phiên bản API: `/api/v1`  
Định dạng dữ liệu: `application/json` (lỗi theo chuẩn RFC 9457 `application/problem+json`).

---

## 2.1. Bảng thiết kế các endpoint cho `registrations`

> Quy ước thiết kế: URI chỉ sử dụng **danh từ số nhiều** (`courses`, `registrations`), không chứa động từ; hành động được thể hiện thông qua HTTP method và trạng thái tài nguyên.

| STT | Chức năng | Method | URI | Mã thành công | Các mã lỗi có thể gặp |
| :-: | :--- | :---: | :--- | :---: | :--- |
| 1 | Xem danh sách đăng ký của một khoá học | `GET` | `/api/v1/courses/{courseId}/registrations` | `200 OK` | `400 Bad Request` (courseId không hợp lệ)<br>`404 Not Found` (không tìm thấy khoá học)<br>`500 Internal Server Error` |
| 2 | Tạo đăng ký mới cho khoá học | `POST` | `/api/v1/courses/{courseId}/registrations` | `201 Created` | `400 Bad Request` (dữ liệu đầu vào thiếu hoặc sai định dạng)<br>`404 Not Found` (không tìm thấy khoá học hoặc thành viên)<br>`409 Conflict` (thành viên đã đăng ký khoá học này hoặc khoá học đã đủ chỗ)<br>`500 Internal Server Error` |
| 3 | Xác nhận đăng ký (`status: "confirmed"`) | `PATCH` | `/api/v1/courses/{courseId}/registrations/{registrationId}` | `200 OK` | `400 Bad Request` (trạng thái gửi lên không hợp lệ)<br>`404 Not Found` (không tìm thấy khoá học hoặc phiếu đăng ký)<br>`409 Conflict` (phiếu đã bị huỷ, không thể xác nhận)<br>`500 Internal Server Error` |
| 4 | Huỷ đăng ký (`status: "cancelled"`) | `DELETE` | `/api/v1/courses/{courseId}/registrations/{registrationId}` | `200 OK` | `400 Bad Request` (tham số đường dẫn không hợp lệ)<br>`404 Not Found` (không tìm thấy khoá học hoặc phiếu đăng ký)<br>`409 Conflict` (phiếu đã ở trạng thái `cancelled` trước đó)<br>`500 Internal Server Error` |

---

## 2.2. Request và Response mẫu cho chức năng tạo đăng ký

### Request mẫu

```http
POST /api/v1/courses/2/registrations HTTP/1.1
Host: localhost:5000
Content-Type: application/json
Accept: application/json

{
  "memberId": 4
}
```

### Response thành công (`201 Created`)

```http
HTTP/1.1 201 Created
Content-Type: application/json; charset=utf-8
Location: /api/v1/courses/2/registrations/7

{
  "id": 7,
  "memberId": 4,
  "courseId": 2,
  "status": "pending",
  "createdAt": "2026-11-26T14:00:00Z"
}
```

### Response lỗi — Trùng đăng ký (`409 Conflict`, chuẩn Problem Details RFC 9457)

```http
HTTP/1.1 409 Conflict
Content-Type: application/problem+json; charset=utf-8

{
  "type": "https://eduhub.vn/problems/duplicate-registration",
  "title": "Đăng ký đã tồn tại",
  "status": 409,
  "detail": "Thành viên có mã 3 đã đăng ký khoá học có mã 2 trước đó.",
  "instance": "/api/v1/courses/2/registrations"
}
```
