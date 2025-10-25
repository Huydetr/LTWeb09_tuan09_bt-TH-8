/* TẠO CƠ SỞ DỮ LIỆU */
CREATE DATABASE QL_NhanSu
GO

USE QL_NhanSu
GO

/* TẠO BẢNG PHÒNG BAN */
CREATE TABLE tbl_Deparment (
    DeptId INT PRIMARY KEY,
    Name NVARCHAR(100)
);
GO

/* TẠO BẢNG NHÂN VIÊN */
CREATE TABLE tbl_Employee (
    Id INT PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Gender NVARCHAR(10),
    City NVARCHAR(100),
    DeptId INT,
    Image NVARCHAR(255), /* Thêm cột Image như trong hướng dẫn*/
    
    /* Tạo khóa ngoại liên kết với bảng phòng ban */
    FOREIGN KEY (DeptId) REFERENCES tbl_Deparment(DeptId)
);
GO


/* THÊM DỮ LIỆU VÀO BẢNG PHÒNG BAN */
INSERT INTO tbl_Deparment (DeptId, Name)
VALUES
(1, N'Khoa CNTT'),
(2, N'Khoa Ngoại Ngữ'),
(3, N'Khoa Tài Chính'),
(4, N'Khoa Thực Phẩm'),
(5, N'Phòng Đào Tạo');
GO

/* THÊM DỮ LIỆU VÀO BẢNG NHÂN VIÊN */
/* Lưu ý: Bạn cần có các file ảnh này trong thư mục /Images của project
   Tôi sẽ dùng tên ảnh mẫu, bạn có thể đổi lại
*/
INSERT INTO tbl_Employee (Id, Name, Gender, City, DeptId, Image)
VALUES
(1, N'Nguyễn Hải Yến', N'Nữ', N'Đà Lạt', 1, null),
(2, N'Trương Mạnh Hùng', N'Nam', N'TP.HCM', 1, null),
(3, N'Đinh Duy Minh', N'Nam', N'Thái Bình', 2, null),
(4, N'Ngô Thị Nguyệt', N'Nữ', N'Long An', 2, null),
(5, N'Đào Minh Châu', N'Nữ', N'Bạc Liêu', 3, null),
(14, N'Phan Thị Ngọc Mai', N'Nữ', N'Bến Tre', 3, null),
(15, N'Trương Nguyễn Quỳnh Anh', N'Nữ', N'TP.HCM', 4, null),
(16, N'Lê Thanh Liêm', N'Nam', N'TP.HCM', 4, null), /* Ảnh này có trong bài mẫu */
(17, N'bbb', N'Nữ', N'TP.HCM', 5, null);
GO
