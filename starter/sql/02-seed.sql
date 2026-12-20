-- sql/02-seed.sql: dữ liệu mẫu (5 members, 4 courses, 7 registrations)
-- Thành viên 5 chưa đăng ký khoá nào; khoá 4 chưa có ai đăng ký.

INSERT INTO members (full_name, email) VALUES
  ('Nguyễn Minh Quân',  'quan.nm@eduhub.vn'),
  ('Trần Thuỳ Linh',    'linh.tt@eduhub.vn'),
  ('Lê Hoàng Nam',      'nam.lh@eduhub.vn'),
  ('Phạm Ngọc Ánh',     'anh.pn@eduhub.vn'),
  ('Võ Gia Huy',        'huy.vg@eduhub.vn');

INSERT INTO courses (title, capacity) VALUES
  ('Lập trình Web',                 40),
  ('Cơ sở dữ liệu PostgreSQL',      35),
  ('Lập trình Back End với .NET',   30),
  ('Kiến trúc phần mềm',            25);

INSERT INTO registrations (member_id, course_id, status) VALUES
  (1, 1, 'confirmed'),
  (1, 2, 'pending'),
  (2, 1, 'confirmed'),
  (2, 3, 'cancelled'),
  (3, 2, 'confirmed'),
  (3, 3, 'pending'),
  (4, 1, 'pending');
