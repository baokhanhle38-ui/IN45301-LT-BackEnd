# Phần 1.1 — Redis bằng Docker và redis-cli

Dựng PostgreSQL 18 và Redis 7 bằng Docker Compose từ thư mục dự án:

```bash
cp .env.example .env
docker compose up -d
```

Mở `redis-cli` trong container Redis:

```bash
docker compose exec redis redis-cli
```

## Lệnh đã chạy và kết quả

| Lệnh | Kết quả | Ý nghĩa |
|---|---|---|
| `PING` | `PONG` | Kiểm tra kết nối tới Redis server đang hoạt động. |
| `SET greeting "hello eduhub"` | `OK` | Lưu key kiểu chuỗi `greeting` với giá trị `"hello eduhub"`. |
| `GET greeting` | `"hello eduhub"` | Đọc lại giá trị của key `greeting`. |
| `EXPIRE greeting 30` | `(integer) 1` | Đặt thời gian sống (TTL) 30 giây cho key `greeting`. |
| `TTL greeting` | `(integer) 28` | Kiểm tra số giây còn lại của key `greeting` (lần 1). |
| `TTL greeting` | `(integer) 23` | Kiểm tra lại sau vài giây, TTL giảm dần. |
| `SET temp:code "123456" EX 5` | `OK` | Tạo key `temp:code` kèm TTL 5 giây trong cùng một lệnh. |
| `GET temp:code` (sau 5 giây) | `(nil)` | Key đã hết hạn và bị Redis tự động xoá. |
| `INCR visits` | `(integer) 1` | Tăng giá trị số nguyên của `visits` lên 1 (tự tạo từ 0 nếu chưa có). |
| `INCR visits` | `(integer) 2` | Tăng tiếp giá trị của `visits` lên 2. |
| `DEL visits` | `(integer) 1` | Xoá key `visits` khỏi Redis (trả về số key đã xoá). |
| `GET visits` | `(nil)` | Key đã bị xoá nên không còn dữ liệu. |
| `TTL visits` | `(integer) -2` | `-2` cho biết key không tồn tại trong Redis. |

## Key của API trong Redis

API cấu hình `InstanceName = "eduhub:"` và `CourseService.ListKey = "courses:list"`, nên key thực tế trong Redis là `eduhub:courses:list` với TTL 60 giây.

1. Sau khi gọi `GET /api/v1/courses` lần đầu (`X-Cache: MISS`):

```text
127.0.0.1:6379> SCAN 0 MATCH eduhub:*
1) "0"
2) 1) "eduhub:courses:list"
127.0.0.1:6379> TTL eduhub:courses:list
(integer) 56
```

2. Gọi `GET /api/v1/courses` lần thứ hai trong vòng 60 giây trả về header `X-Cache: HIT`.
3. Sau khi gọi `POST /api/v1/courses/1/registrations` thành công (`201 Created`), `CourseService.InvalidateAsync` xoá key:

```text
127.0.0.1:6379> EXISTS eduhub:courses:list
(integer) 0
```

4. Lần gọi `GET /api/v1/courses` tiếp theo trả lại `X-Cache: MISS` và nạp dữ liệu mới nhất từ PostgreSQL.

Ảnh chụp: `docs/images/redis-cli.png`, `docs/images/x-cache.png`.
