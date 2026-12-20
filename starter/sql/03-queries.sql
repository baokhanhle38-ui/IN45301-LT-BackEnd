-- sql/03-queries.sql

-- (a) Họ tên thành viên và tên khoá học của mọi đăng ký ở trạng thái 'confirmed', sắp xếp theo tên.
SELECT m.full_name, c.title
FROM registrations r
JOIN members m ON m.id = r.member_id
JOIN courses c ON c.id = r.course_id
WHERE r.status = 'confirmed'
ORDER BY m.full_name;

-- (b) Số lượt đăng ký của từng khoá học, kể cả khoá chưa có đăng ký nào.
-- Dùng LEFT JOIN để giữ lại cả các khoá học chưa có bản ghi nào trong registrations (COUNT(r.id) = 0); nếu dùng JOIN (INNER JOIN) các khoá đó sẽ bị loại bỏ.
SELECT c.title, COUNT(r.id) AS so_dang_ky
FROM courses c
LEFT JOIN registrations r ON r.course_id = c.id
GROUP BY c.id, c.title
ORDER BY c.id;

-- (c) Các thành viên chưa đăng ký khoá học nào.
SELECT m.id, m.full_name, m.email
FROM members m
LEFT JOIN registrations r ON r.member_id = m.id
WHERE r.id IS NULL;
