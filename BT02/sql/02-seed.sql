-- 1. Thêm 5 thành viên (thành viên id=5 sẽ không đăng ký khoá học nào)
INSERT INTO members (full_name, email) VALUES
    ('Nguyễn Văn An', 'an.nguyen@eduhub.vn'),
    ('Trần Thị Bình', 'binh.tran@eduhub.vn'),
    ('Lê Minh Chi', 'chi.le@eduhub.vn'),
    ('Phạm Quốc Dũng', 'dung.pham@eduhub.vn'),
    ('Hoàng Thu Hà', 'ha.hoang@eduhub.vn');

-- 2. Thêm 4 khoá học (khoá học id=4 sẽ chưa có phiếu đăng ký nào)
INSERT INTO courses (title, capacity) VALUES
    ('Lập trình Back End với ASP.NET Core', 40),
    ('Cơ sở dữ liệu PostgreSQL', 35),
    ('Thiết kế RESTful API', 30),
    ('Triển khai Docker cơ bản', 25);

-- 3. Thêm 6 phiếu đăng ký (đủ 3 trạng thái: confirmed, pending, cancelled)
INSERT INTO registrations (member_id, course_id, status) VALUES
    (1, 1, 'confirmed'),
    (1, 2, 'pending'),
    (2, 1, 'confirmed'),
    (2, 3, 'cancelled'),
    (3, 2, 'confirmed'),
    (4, 3, 'pending');
