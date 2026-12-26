# Phần 2 — Bảo mật

## 2.1 CORS

API cấu hình policy `EduHubFrontend` trong `Program.cs` với `WithOrigins("http://localhost:5173")`, cho phép các phương thức `GET`, `POST`, `PATCH`, header `Content-Type` và expose header `X-Cache`. Middleware `app.UseCors(...)` được đặt trước `app.UseRateLimiter()`.

- Preflight với origin hợp lệ (`http://localhost:5173`):

```bash
curl -i -X OPTIONS http://localhost:5003/api/v1/courses \
  -H "Origin: http://localhost:5173" \
  -H "Access-Control-Request-Method: GET"
```

```http
HTTP/1.1 204 No Content
Date: Sat, 26 Dec 2026 12:47:25 GMT
Server: Kestrel
Access-Control-Allow-Headers: Content-Type
Access-Control-Allow-Methods: GET,POST,PATCH
Access-Control-Allow-Origin: http://localhost:5173
```

- Preflight với origin lạ (`https://evil.example`):

```bash
curl -i -X OPTIONS http://localhost:5003/api/v1/courses \
  -H "Origin: https://evil.example" \
  -H "Access-Control-Request-Method: GET"
```

```http
HTTP/1.1 204 No Content
Date: Sat, 26 Dec 2026 12:47:25 GMT
Server: Kestrel
```

**Giải thích:** Vì policy CORS chỉ cho phép duy nhất `http://localhost:5173` (không dùng `AllowAnyOrigin()`), khi nhận request từ origin lạ như `https://evil.example`, middleware CORS của ASP.NET Core không thêm header `Access-Control-Allow-Origin` vào response. Khi trình duyệt thấy thiếu header này, chính sách Same-Origin Policy sẽ chặn trang web lạ đọc dữ liệu từ API.

## 2.2 Rate limiting

- **Cấu hình:** Fixed Window policy tên `"writes"`, giới hạn **5 request / 60 giây** (`QueueLimit = 0`), áp dụng cho các endpoint ghi (`POST /api/v1/courses/{courseId}/registrations` và `PATCH /api/v1/registrations/{id}`) thông qua `.RequireRateLimiting("writes")`. Endpoint đọc `GET /api/v1/courses` không bị giới hạn.
- Khi vượt ngưỡng, server trả về HTTP `429 Too Many Requests` với `Content-Type: application/problem+json` và header `Retry-After`:

```http
HTTP/1.1 429 Too Many Requests
Content-Type: application/problem+json
Date: Sat, 26 Dec 2026 12:47:25 GMT
Server: Kestrel
Retry-After: 60
Transfer-Encoding: chunked

{"type":"https://tools.ietf.org/html/rfc6585#section-4","title":"Too Many Requests","status":429,"detail":"Rate limit exceeded for write endpoints. Please try again later.","instance":"/api/v1/courses/1/registrations"}
```

## 2.3 Secret và HTTPS

- **Quản lý secret:** Đã xoá `Password=` khỏi `src/EduHub.MiniApi/appsettings.json`. Ở môi trường `Development`, chuỗi kết nối đầy đủ kèm mật khẩu được lưu trong `dotnet user-secrets` (ngoài kho Git):

```bash
dotnet user-secrets --project src/EduHub.MiniApi set "ConnectionStrings:Default" \
  "Host=localhost;Port=5432;Database=eduhub_bt03;Username=postgres;Password=<your-password>"
```

  Trong `docker-compose.yml`, mật khẩu PostgreSQL được đọc từ biến `${POSTGRES_PASSWORD}` trong file `.env` (đã nằm trong `.gitignore`), chỉ commit file mẫu `.env.example` chứa giá trị giữ chỗ. Ở môi trường Production có thể truyền qua biến môi trường `ConnectionStrings__Default`.
- **HTTPS và HSTS:** `app.UseHsts()` và `app.UseHttpsRedirection()` chỉ được bật khi ứng dụng chạy **ngoài môi trường `Development`** (`if (!app.Environment.IsDevelopment())`), tránh lỗi chứng chỉ tự ký khi phát triển cục bộ nhưng vẫn bắt buộc HTTPS ở Staging/Production.

## Vì sao truy vấn tham số chống được SQL injection?

Truy vấn tham số (parameterized query) tách biệt hoàn toàn cấu trúc câu lệnh SQL với dữ liệu do người dùng nhập vào: câu lệnh SQL chứa các placeholder (như `@status`, `@member_id`) được gửi để cơ sở dữ liệu biên dịch kế hoạch thực thi trước, còn giá trị tham số được truyền riêng ở dạng dữ liệu thuần túy. Nhờ đó, bộ phân tích cú pháp SQL không bao giờ diễn giải nội dung tham số như một phần của mã lệnh SQL. Ví dụ, nếu kẻ tấn công gửi giá trị độc hại `' OR '1'='1' --` vào tham số `status`, cơ sở dữ liệu chỉ so sánh cột `status` với đúng chuỗi ký tự `"' OR '1'='1' --"` chứ không thực thi mệnh đề `OR '1'='1'` hay phần chú thích `--`. Vì vậy câu truy vấn không bị thay đổi logic và không làm rò rỉ hoặc sửa đổi dữ liệu trái phép.
