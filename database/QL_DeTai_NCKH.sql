CREATE DATABASE QuanLyDeTaiNCKH;
USE QuanLyDeTaiNCKH;

--1. Bảng Tài khoản
CREATE TABLE TaiKhoan
(
    MaTK INT IDENTITY(1,1) PRIMARY KEY,

    Username VARCHAR(50) NOT NULL UNIQUE,

    PasswordHash VARCHAR(255) NOT NULL,

    VaiTro VARCHAR(20) NOT NULL
    CHECK
    (
        VaiTro IN
        (
            'SinhVien',
            'GiangVien',
            'NhanVienKhoa',
            'LanhDaoKhoa'
        )
    ),

    TrangThai BIT DEFAULT 1,

    NgayTao DATETIME DEFAULT GETDATE()
);

--2. Bảng chuyên ngành
CREATE TABLE ChuyenNganh
(
    MaChuyenNganh VARCHAR(10) PRIMARY KEY,

    TenChuyenNganh NVARCHAR(100) NOT NULL UNIQUE,

    MoTa NVARCHAR(500),

    TrangThai BIT DEFAULT 1,

    NgayTao DATETIME DEFAULT GETDATE()
);

--3. Bảng Sinh viên
CREATE TABLE SinhVien
(
    MaSV VARCHAR(20) PRIMARY KEY,

    HoTen NVARCHAR(100) NOT NULL,

    Lop NVARCHAR(30) NOT NULL,

    Email VARCHAR(100) UNIQUE,

    SoDienThoai VARCHAR(15),

    MaTK INT NOT NULL UNIQUE,

    NgayTao DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_SinhVien_TaiKhoan
    FOREIGN KEY(MaTK)
    REFERENCES TaiKhoan(MaTK)
);

--4. Bảng Giảng viên
CREATE TABLE GiangVien
(
    MaGV VARCHAR(20) PRIMARY KEY,

    HoTen NVARCHAR(100) NOT NULL,

    MaChuyenNganh VARCHAR(10),

    SoDeTaiToiDa INT DEFAULT 5,

    SoDeTaiDangHD INT DEFAULT 0,

    MaTK INT NOT NULL UNIQUE,

    NgayTao DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_GiangVien_TaiKhoan
    FOREIGN KEY(MaTK)
    REFERENCES TaiKhoan(MaTK),

    CONSTRAINT FK_GiangVien_ChuyenNganh
    FOREIGN KEY(MaChuyenNganh)
    REFERENCES ChuyenNganh(MaChuyenNganh)
);

--5. Bảng Đề tài
CREATE TABLE DeTai
(
    MaDeTai VARCHAR(20) PRIMARY KEY,

    TenDeTai NVARCHAR(255) NOT NULL,

    LinhVuc NVARCHAR(100),

    MoTa NVARCHAR(MAX),

    NamHoc VARCHAR(20) NOT NULL,

    TrangThai VARCHAR(30)
    DEFAULT 'DaDangKy'
    CHECK
    (
        TrangThai IN
        (
            'DaDangKy',
            'DangChoDuyet',
            'DaDuyet',
            'DangThucHien',
            'DaNopBaoCao',
            'DangNghiemThu',
            'HoanThanh',
            'TuChoi'
        )
    ),

    MaGVHuongDan VARCHAR(20),

    NgayDangKy DATETIME DEFAULT GETDATE(),

    NgayPheDuyet DATE,

    NgayKetThuc DATE,

    FOREIGN KEY(MaGVHuongDan)
    REFERENCES GiangVien(MaGV)
);

--6. Bảng Nhóm đề tài
CREATE TABLE NhomDeTai
(
    MaNhom INT IDENTITY(1,1) PRIMARY KEY,

    TenNhom NVARCHAR(100),

    MaDeTai VARCHAR(20) UNIQUE NOT NULL,

    NgayTao DATETIME DEFAULT GETDATE(),

    FOREIGN KEY(MaDeTai)
    REFERENCES DeTai(MaDeTai)
    ON DELETE CASCADE
);

--7. Bảng Thành viên nhóm
CREATE TABLE ThanhVienNhom
(
    MaNhom INT NOT NULL,

    MaSV VARCHAR(20) NOT NULL,

    VaiTro VARCHAR(20)
    DEFAULT 'ThanhVien'
    CHECK
    (
        VaiTro IN
        (
            'TruongNhom',
            'ThanhVien'
        )
    ),

    NgayThamGia DATETIME DEFAULT GETDATE(),

    PRIMARY KEY(MaNhom,MaSV),

    FOREIGN KEY(MaNhom)
    REFERENCES NhomDeTai(MaNhom)
    ON DELETE CASCADE,

    FOREIGN KEY(MaSV)
    REFERENCES SinhVien(MaSV)
    ON DELETE CASCADE
);

--8. Bảng Báo cáo tiến độ
CREATE TABLE BaoCaoTienDo
(
    MaBaoCao INT IDENTITY(1,1) PRIMARY KEY,

    MaDeTai VARCHAR(20) NOT NULL,

    KyBaoCao NVARCHAR(50) NOT NULL,

    NoiDungBaoCao NVARCHAR(MAX) NOT NULL,

    FileDinhKem VARCHAR(255),

    NgayNop DATETIME DEFAULT GETDATE(),

    MaGVNhanXet VARCHAR(20),

    NhanXet NVARCHAR(MAX),

    DiemTienDo DECIMAL(4,2),

    TrangThai VARCHAR(20)
    DEFAULT 'DaNop'
    CHECK
    (
        TrangThai IN
        (
            'DaNop',
            'DaDanhGia',
            'XacNhan'
        )
    ),

    FOREIGN KEY(MaDeTai)
    REFERENCES DeTai(MaDeTai)
    ON DELETE CASCADE,

    FOREIGN KEY(MaGVNhanXet)
    REFERENCES GiangVien(MaGV)
);

--9. Bảng Báo cáo tổng kết
CREATE TABLE BaoCaoTongKet
(
    MaBaoCaoTongKet INT IDENTITY(1,1) PRIMARY KEY,

    MaDeTai VARCHAR(20) UNIQUE NOT NULL,

    TenFileBaoCao VARCHAR(255),

    TenFileSanPham VARCHAR(255),

    NgayNop DATETIME DEFAULT GETDATE(),

    FOREIGN KEY(MaDeTai)
    REFERENCES DeTai(MaDeTai)
    ON DELETE CASCADE
);

--10. Bảng Hội đồng nghiệm thu
CREATE TABLE HoiDongNghiemThu
(
    MaHoiDong INT IDENTITY(1,1) PRIMARY KEY,

    TenHoiDong NVARCHAR(200),

    ChuTich VARCHAR(20) NOT NULL,

    NgayNghiemThu DATE NOT NULL,

    DiaDiem NVARCHAR(100),

    GhiChu NVARCHAR(MAX),

    FOREIGN KEY(ChuTich)
    REFERENCES GiangVien(MaGV)
);

--11. Bảng Thành viên hội đồng
CREATE TABLE ThanhVienHoiDong
(
    MaHoiDong INT NOT NULL,

    MaGV VARCHAR(20) NOT NULL,

    VaiTro VARCHAR(20) NOT NULL
    CHECK
    (
        VaiTro IN
        (
            'ChuTich',
            'PhanBien',
            'UyVien'
        )
    ),

    PRIMARY KEY(MaHoiDong,MaGV),

    FOREIGN KEY(MaHoiDong)
    REFERENCES HoiDongNghiemThu(MaHoiDong)
    ON DELETE CASCADE,

    FOREIGN KEY(MaGV)
    REFERENCES GiangVien(MaGV)
);

--12. Bảng Phân công đề tài cho hội đồng
CREATE TABLE DeTai_HoiDong
(
    MaHoiDong INT NOT NULL,

    MaDeTai VARCHAR(20) NOT NULL,

    PRIMARY KEY(MaHoiDong,MaDeTai),

    FOREIGN KEY(MaHoiDong)
    REFERENCES HoiDongNghiemThu(MaHoiDong)
    ON DELETE CASCADE,

    FOREIGN KEY(MaDeTai)
    REFERENCES DeTai(MaDeTai)
    ON DELETE CASCADE
);

--13. Bảng Chấm điểm
CREATE TABLE DanhGiaHoiDong
(
    MaHoiDong INT NOT NULL,

    MaDeTai VARCHAR(20) NOT NULL,

    MaGV VARCHAR(20) NOT NULL,

    Diem DECIMAL(4,2) NOT NULL,

    NhanXet NVARCHAR(MAX),

    PRIMARY KEY
    (
        MaHoiDong,
        MaDeTai,
        MaGV
    ),

    FOREIGN KEY(MaHoiDong)
    REFERENCES HoiDongNghiemThu(MaHoiDong),

    FOREIGN KEY(MaDeTai)
    REFERENCES DeTai(MaDeTai),

    FOREIGN KEY(MaGV)
    REFERENCES GiangVien(MaGV)
);

--14. Bảng Kết quả nghiệm thu
CREATE TABLE KetQuaNghiemThu
(
    MaKetQua INT IDENTITY(1,1) PRIMARY KEY,

    MaDeTai VARCHAR(20) UNIQUE,

    DiemTrungBinh DECIMAL(4,2),

    XepLoai VARCHAR(20)
    CHECK
    (
        XepLoai IN
        (
            'XuatSac',
            'Tot',
            'Kha',
            'Dat',
            'KhongDat'
        )
    ),

    NgayCapNhat DATETIME DEFAULT GETDATE(),

    FOREIGN KEY(MaDeTai)
    REFERENCES DeTai(MaDeTai)
    ON DELETE CASCADE
);

--15 Bảng Lịch sử trạng thái
CREATE TABLE LichSuTrangThaiDeTai
(
    MaLichSu INT IDENTITY(1,1) PRIMARY KEY,

    MaDeTai VARCHAR(20) NOT NULL,

    TrangThaiCu VARCHAR(50),

    TrangThaiMoi VARCHAR(50) NOT NULL,

    NguoiThucHien NVARCHAR(100),

    NgayThayDoi DATETIME DEFAULT GETDATE(),

    FOREIGN KEY(MaDeTai)
    REFERENCES DeTai(MaDeTai)
    ON DELETE CASCADE
);

--16. Bảng Thông báo
CREATE TABLE ThongBao
(
    MaThongBao INT IDENTITY(1,1) PRIMARY KEY,

    TieuDe NVARCHAR(200) NOT NULL,

    NoiDung NVARCHAR(MAX) NOT NULL,

    DoiTuongNhan VARCHAR(20)
    CHECK
    (
        DoiTuongNhan IN
        (
            'SinhVien',
            'GiangVien',
            'NhanVienKhoa',
            'LanhDaoKhoa',
            'TatCa'
        )
    ),

    NgayGui DATETIME DEFAULT GETDATE(),

    TrangThai BIT DEFAULT 1
);

--17. Trigger cập nhật số đề tài hướng dẫn
CREATE TRIGGER trg_UpdateSoDeTaiHuongDan
ON DeTai
AFTER INSERT, UPDATE, DELETE
AS
BEGIN

    SET NOCOUNT ON;

    UPDATE gv
    SET SoDeTaiDangHD =
    (
        SELECT COUNT(*)
        FROM DeTai dt
        WHERE dt.MaGVHuongDan = gv.MaGV
    )
    FROM GiangVien gv;

END;

--DỮ LIỆU MẪU
--1. Bảng Tài khoản
INSERT INTO TaiKhoan
(
    Username,
    PasswordHash,
    VaiTro
)
VALUES
('sv001','123456','SinhVien'),
('sv002','123456','SinhVien'),
('sv003','123456','SinhVien'),
('sv004','123456','SinhVien'),
('sv005','123456','SinhVien'),
('sv006','123456','SinhVien'),
('sv007','123456','SinhVien'),
('sv008','123456','SinhVien'),
('sv009','123456','SinhVien'),
('sv010','123456','SinhVien'),

('gv001','123456','GiangVien'),
('gv002','123456','GiangVien'),
('gv003','123456','GiangVien'),
('gv004','123456','GiangVien'),
('gv005','123456','GiangVien'),
('gv006','123456','GiangVien'),
('gv007','123456','GiangVien'),
('gv008','123456','GiangVien'),
('gv009','123456','GiangVien'),
('gv010','123456','GiangVien'),

('admin01','123456','NhanVienKhoa'),
('admin02','123456','LanhDaoKhoa');

--2. Bảng chuyên ngành
INSERT INTO ChuyenNganh
(
    MaChuyenNganh,
    TenChuyenNganh,
    MoTa
)
VALUES
('CN001',N'Công nghệ phần mềm',N'Phát triển phần mềm'),
('CN002',N'Hệ thống thông tin',N'Quản lý hệ thống thông tin'),
('CN003',N'Mạng máy tính',N'Hạ tầng mạng'),
('CN004',N'An toàn thông tin',N'Bảo mật hệ thống'),
('CN005',N'Trí tuệ nhân tạo',N'AI và Machine Learning'),
('CN006',N'Khoa học dữ liệu',N'Data Science'),
('CN007',N'Internet of Things',N'IoT'),
('CN008',N'Phát triển Web',N'Web Development'),
('CN009',N'Phát triển Mobile',N'Mobile Development'),
('CN010',N'Cơ sở dữ liệu',N'Database Systems');

--3. Bảng Sinh viên
INSERT INTO SinhVien
(
    MaSV,
    HoTen,
    Lop,
    Email,
    SoDienThoai,
    MaTK
)
VALUES
('SV001',N'Nguyễn Văn An','CNTT01','sv001@gmail.com','0900000001',1),
('SV002',N'Trần Minh Khang','CNTT01','sv002@gmail.com','0900000002',2),
('SV003',N'Lê Hoàng Nam','CNTT02','sv003@gmail.com','0900000003',3),
('SV004',N'Phạm Quốc Bảo','CNTT02','sv004@gmail.com','0900000004',4),
('SV005',N'Đặng Gia Huy','CNTT03','sv005@gmail.com','0900000005',5),
('SV006',N'Nguyễn Khánh Linh','CNTT03','sv006@gmail.com','0900000006',6),
('SV007',N'Trương Mỹ Tiên','CNTT04','sv007@gmail.com','0900000007',7),
('SV008',N'Võ Nhật Minh','CNTT04','sv008@gmail.com','0900000008',8),
('SV009',N'Ngô Thanh Tùng','CNTT05','sv009@gmail.com','0900000009',9),
('SV010',N'Bùi Quốc Thịnh','CNTT05','sv010@gmail.com','0900000010',10);

--4. Bảng Giảng viên
INSERT INTO GiangVien
(
    MaGV,
    HoTen,
    MaChuyenNganh,
    MaTK
)
VALUES
('GV001',N'Nguyễn Văn Bình','CN001',11),
('GV002',N'Trần Văn Đức','CN002',12),
('GV003',N'Lê Thị Hạnh','CN005',13),
('GV004',N'Phạm Minh Tuấn','CN003',14),
('GV005',N'Ngô Thanh Sơn','CN006',15),
('GV006',N'Đặng Quốc Việt','CN004',16),
('GV007',N'Võ Minh Châu','CN007',17),
('GV008',N'Nguyễn Thanh Hà','CN008',18),
('GV009',N'Trương Anh Tú','CN005',19),
('GV010',N'Bùi Văn Thành','CN010',20);

--5. Bảng Đề tài
INSERT INTO DeTai
(
    MaDeTai,
    TenDeTai,
    LinhVuc,
    MoTa,
    NamHoc,
    TrangThai,
    MaGVHuongDan
)
VALUES
('DT001',N'Hệ thống quản lý đề tài NCKH',N'Web',N'Quản lý đề tài nghiên cứu khoa học','2025-2026','DangThucHien','GV001'),
('DT002',N'Website bán sách trực tuyến',N'Web',N'Thương mại điện tử','2025-2026','DangThucHien','GV002'),
('DT003',N'AI nhận diện khuôn mặt',N'AI',N'Ứng dụng Deep Learning','2025-2026','DaDuyet','GV003'),
('DT004',N'Hệ thống quản lý thư viện',N'Web',N'Quản lý thư viện điện tử','2025-2026','DaDangKy','GV001'),
('DT005',N'Chatbot hỗ trợ sinh viên',N'AI',N'Tư vấn tự động','2025-2026','DaDuyet','GV003'),
('DT006',N'Ứng dụng học trực tuyến',N'Mobile',N'E-Learning','2025-2026','DangThucHien','GV004'),
('DT007',N'Website tuyển dụng việc làm',N'Web',N'Cổng tuyển dụng','2025-2026','DangChoDuyet','GV005'),
('DT008',N'Hệ thống quản lý bệnh viện',N'Database',N'Quản lý bệnh viện','2025-2026','DangThucHien','GV006'),
('DT009',N'Hệ thống quản lý khách sạn',N'Web',N'Hotel Management','2025-2026','DaNopBaoCao','GV007'),
('DT010',N'AI dự đoán kết quả học tập',N'AI',N'Prediction Model','2025-2026','DangNghiemThu','GV009');

--6. Bảng Nhóm đề tài
INSERT INTO NhomDeTai
(
    TenNhom,
    MaDeTai
)
VALUES
(N'Nhóm Alpha','DT001'),
(N'Nhóm Beta','DT002'),
(N'Nhóm Gamma','DT003'),
(N'Nhóm Delta','DT004'),
(N'Nhóm Epsilon','DT005'),
(N'Nhóm Zeta','DT006'),
(N'Nhóm Eta','DT007'),
(N'Nhóm Theta','DT008'),
(N'Nhóm Iota','DT009'),
(N'Nhóm Kappa','DT010');

--7. Bảng Thành viên nhóm
INSERT INTO ThanhVienNhom
(
    MaNhom,
    MaSV,
    VaiTro
)
VALUES
(1,'SV001','TruongNhom'),
(1,'SV002','ThanhVien'),
(1,'SV003','ThanhVien'),

(2,'SV004','TruongNhom'),
(2,'SV005','ThanhVien'),

(3,'SV006','TruongNhom'),
(3,'SV007','ThanhVien'),
(3,'SV008','ThanhVien'),

(4,'SV009','TruongNhom'),

(5,'SV010','TruongNhom');

--8. Bảng Báo cáo tiến độ
INSERT INTO BaoCaoTienDo
(
    MaDeTai,
    KyBaoCao,
    NoiDungBaoCao,
    MaGVNhanXet,
    NhanXet,
    DiemTienDo,
    TrangThai
)
VALUES
('DT001',N'Giữa kỳ',N'Hoàn thành giao diện','GV001',N'Tốt',8.5,'DaDanhGia'),
('DT002',N'Giữa kỳ',N'Hoàn thành cơ sở dữ liệu','GV002',N'Khá tốt',8.0,'DaDanhGia'),
('DT003',N'Giữa kỳ',N'Hoàn thiện mô hình AI','GV003',N'Xuất sắc',9.0,'XacNhan'),
('DT004',N'Giữa kỳ',N'Khảo sát yêu cầu','GV001',N'Cần bổ sung',7.5,'DaNop'),
('DT005',N'Giữa kỳ',N'Xây dựng chatbot','GV003',N'Tốt',8.8,'DaDanhGia'),
('DT006',N'Giữa kỳ',N'Xây dựng API','GV004',N'Tốt',8.2,'DaDanhGia'),
('DT007',N'Giữa kỳ',N'Thiết kế giao diện','GV005',N'Khá',7.9,'DaNop'),
('DT008',N'Giữa kỳ',N'Hoàn thành ERD','GV006',N'Tốt',8.4,'DaDanhGia'),
('DT009',N'Giữa kỳ',N'Kiểm thử chức năng','GV007',N'Xuất sắc',8.7,'XacNhan'),
('DT010',N'Giữa kỳ',N'Đang hoàn thiện mô hình','GV009',N'Rất tốt',9.2,'DaDanhGia');

--9. Bảng Báo cáo tổng kết
INSERT INTO BaoCaoTongKet
(
    MaDeTai,
    TenFileBaoCao,
    TenFileSanPham
)
VALUES
('DT001','DT001.pdf','DT001.zip'),
('DT002','DT002.pdf','DT002.zip'),
('DT003','DT003.pdf','DT003.zip'),
('DT004','DT004.pdf','DT004.zip'),
('DT005','DT005.pdf','DT005.zip'),
('DT006','DT006.pdf','DT006.zip'),
('DT007','DT007.pdf','DT007.zip'),
('DT008','DT008.pdf','DT008.zip'),
('DT009','DT009.pdf','DT009.zip'),
('DT010','DT010.pdf','DT010.zip');

--10. Bảng Hội đồng nghiệm thu
INSERT INTO HoiDongNghiemThu
(
    TenHoiDong,
    ChuTich,
    NgayNghiemThu,
    DiaDiem,
    GhiChu
)
VALUES
(N'Hội đồng CNTT 01','GV001','2026-05-10',N'A101',N'Nghiệm thu Web'),
(N'Hội đồng CNTT 02','GV002','2026-05-11',N'A102',N'Nghiệm thu AI'),
(N'Hội đồng CNTT 03','GV003','2026-05-12',N'A103',N'Nghiệm thu Mobile'),
(N'Hội đồng CNTT 04','GV004','2026-05-13',N'A104',N'Nghiệm thu Database'),
(N'Hội đồng CNTT 05','GV005','2026-05-14',N'A105',N'Nghiệm thu IoT'),
(N'Hội đồng CNTT 06','GV006','2026-05-15',N'A106',N'Nghiệm thu AI'),
(N'Hội đồng CNTT 07','GV007','2026-05-16',N'A107',N'Nghiệm thu Web'),
(N'Hội đồng CNTT 08','GV008','2026-05-17',N'A108',N'Nghiệm thu Mobile'),
(N'Hội đồng CNTT 09','GV009','2026-05-18',N'A109',N'Nghiệm thu Data'),
(N'Hội đồng CNTT 10','GV010','2026-05-19',N'A110',N'Nghiệm thu Tổng hợp');

--11. Bảng Thành viên hội đồng
INSERT INTO ThanhVienHoiDong
VALUES
(1,'GV001','ChuTich'),
(1,'GV002','PhanBien'),
(1,'GV003','UyVien'),

(2,'GV002','ChuTich'),
(2,'GV004','PhanBien'),
(2,'GV005','UyVien'),

(3,'GV003','ChuTich'),
(3,'GV006','PhanBien'),
(3,'GV007','UyVien'),

(4,'GV004','ChuTich'),
(4,'GV008','PhanBien'),
(4,'GV009','UyVien'),

(5,'GV005','ChuTich'),
(5,'GV001','PhanBien'),
(5,'GV010','UyVien'),

(6,'GV006','ChuTich'),
(6,'GV003','PhanBien'),
(6,'GV009','UyVien'),

(7,'GV007','ChuTich'),
(7,'GV004','PhanBien'),
(7,'GV008','UyVien'),

(8,'GV008','ChuTich'),
(8,'GV002','PhanBien'),
(8,'GV006','UyVien'),

(9,'GV009','ChuTich'),
(9,'GV005','PhanBien'),
(9,'GV007','UyVien'),

(10,'GV010','ChuTich'),
(10,'GV001','PhanBien'),
(10,'GV002','UyVien');

--12. Bảng Phân công đề tài cho hội đồng
INSERT INTO DeTai_HoiDong
VALUES
(1,'DT001'),
(2,'DT002'),
(3,'DT003'),
(4,'DT004'),
(5,'DT005'),
(6,'DT006'),
(7,'DT007'),
(8,'DT008'),
(9,'DT009'),
(10,'DT010');

--13. Bảng Chấm điểm
INSERT INTO DanhGiaHoiDong
VALUES
(1,'DT001','GV001',8.5,N'Tốt'),
(1,'DT001','GV002',8.0,N'Khá tốt'),
(1,'DT001','GV003',9.0,N'Xuất sắc'),

(2,'DT002','GV002',8.0,N'Khá'),
(2,'DT002','GV004',7.5,N'Đạt'),
(2,'DT002','GV005',8.2,N'Tốt'),

(3,'DT003','GV003',9.5,N'Rất tốt'),
(3,'DT003','GV006',9.0,N'Tốt'),
(3,'DT003','GV007',9.2,N'Tốt'),

(4,'DT004','GV004',7.0,N'Đạt'),
(4,'DT004','GV008',7.5,N'Khá'),
(4,'DT004','GV009',7.2,N'Đạt'),

(5,'DT005','GV005',8.8,N'Tốt'),
(5,'DT005','GV001',8.9,N'Tốt'),
(5,'DT005','GV010',9.0,N'Xuất sắc'),

(6,'DT006','GV006',8.0,N'Khá'),
(6,'DT006','GV003',8.2,N'Tốt'),
(6,'DT006','GV009',8.4,N'Tốt'),

(7,'DT007','GV007',7.8,N'Khá'),
(7,'DT007','GV004',7.5,N'Khá'),
(7,'DT007','GV008',8.0,N'Tốt'),

(8,'DT008','GV008',8.5,N'Tốt'),
(8,'DT008','GV002',8.4,N'Tốt'),
(8,'DT008','GV006',8.6,N'Tốt'),

(9,'DT009','GV009',8.8,N'Tốt'),
(9,'DT009','GV005',8.9,N'Tốt'),
(9,'DT009','GV007',9.0,N'Xuất sắc'),

(10,'DT010','GV010',9.2,N'Xuất sắc'),
(10,'DT010','GV001',9.1,N'Xuất sắc'),
(10,'DT010','GV002',9.3,N'Xuất sắc');

--14. Bảng Kết quả nghiệm thu
INSERT INTO KetQuaNghiemThu
(
    MaDeTai,
    DiemTrungBinh,
    XepLoai
)
VALUES
('DT001',8.50,'Tot'),
('DT002',7.90,'Kha'),
('DT003',9.23,'XuatSac'),
('DT004',7.23,'Dat'),
('DT005',8.90,'Tot'),
('DT006',8.20,'Tot'),
('DT007',7.77,'Kha'),
('DT008',8.50,'Tot'),
('DT009',8.90,'Tot'),
('DT010',9.20,'XuatSac');

--15 Bảng Lịch sử trạng thái
INSERT INTO LichSuTrangThaiDeTai
(
    MaDeTai,
    TrangThaiCu,
    TrangThaiMoi,
    NguoiThucHien
)
VALUES
('DT001','DaDangKy','DaDuyet',N'Admin'),
('DT001','DaDuyet','DangThucHien',N'Admin'),

('DT002','DaDangKy','DaDuyet',N'Admin'),
('DT002','DaDuyet','DangThucHien',N'Admin'),

('DT003','DaDangKy','DaDuyet',N'Admin'),

('DT004','DaDangKy','DangChoDuyet',N'Admin'),

('DT005','DaDangKy','DaDuyet',N'Admin'),

('DT006','DaDangKy','DangThucHien',N'Admin'),

('DT007','DaDangKy','DangChoDuyet',N'Admin'),

('DT008','DaDangKy','DangThucHien',N'Admin'),

('DT009','DangThucHien','DaNopBaoCao',N'Admin'),

('DT010','DaNopBaoCao','DangNghiemThu',N'Admin');

--16. Bảng Thông báo
INSERT INTO ThongBao
(
    TieuDe,
    NoiDung,
    DoiTuongNhan
)
VALUES
(N'Thông báo đăng ký đề tài',
N'Sinh viên bắt đầu đăng ký đề tài nghiên cứu khoa học.',
'SinhVien'),

(N'Duyệt đề tài nghiên cứu',
N'Giảng viên kiểm tra và duyệt đề tài.',
'GiangVien'),

(N'Nhắc nộp báo cáo tiến độ',
N'Hạn cuối ngày 15/10.',
'SinhVien'),

(N'Cập nhật lịch nghiệm thu',
N'Lịch nghiệm thu đã được cập nhật.',
'TatCa'),

(N'Phân công hội đồng',
N'Danh sách hội đồng đã công bố.',
'GiangVien'),

(N'Nộp báo cáo tổng kết',
N'Hoàn thành trước ngày 20/12.',
'SinhVien'),

(N'Kiểm tra hồ sơ đề tài',
N'Rà soát hồ sơ trước nghiệm thu.',
'NhanVienKhoa'),

(N'Báo cáo thống kê',
N'Báo cáo năm học đã tạo.',
'LanhDaoKhoa'),

(N'Cập nhật quy định NCKH',
N'Quy định mới đã được ban hành.',
'TatCa'),

(N'Chúc mừng đề tài xuất sắc',
N'Danh sách đề tài xuất sắc đã công bố.',
'TatCa');

-- Cập nhật ngày thông báo
UPDATE ThongBao SET NgayGui = '2025-09-01 08:00:00' WHERE MaThongBao = 1;
UPDATE ThongBao SET NgayGui = '2025-09-15 09:30:00' WHERE MaThongBao = 2;
UPDATE ThongBao SET NgayGui = '2025-10-01 07:45:00' WHERE MaThongBao = 3;
UPDATE ThongBao SET NgayGui = '2025-10-15 10:00:00' WHERE MaThongBao = 4;
UPDATE ThongBao SET NgayGui = '2025-11-01 08:30:00' WHERE MaThongBao = 5;
UPDATE ThongBao SET NgayGui = '2025-11-20 14:00:00' WHERE MaThongBao = 6;
UPDATE ThongBao SET NgayGui = '2025-12-01 09:00:00' WHERE MaThongBao = 7;
UPDATE ThongBao SET NgayGui = '2025-12-15 11:00:00' WHERE MaThongBao = 8;
UPDATE ThongBao SET NgayGui = '2026-01-05 08:00:00' WHERE MaThongBao = 9;
UPDATE ThongBao SET NgayGui = '2026-02-10 10:30:00' WHERE MaThongBao = 10;

SELECT @@SERVERNAME;