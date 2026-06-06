using QuanLy_DeTaiNCKH.Models;
using System.Linq;
using System.Web.Mvc;

namespace QuanLyDeTaiNCKH.Controllers
{
    public class AccountController : Controller
    {
        private QuanLyDeTaiNCKHEntities db = new QuanLyDeTaiNCKHEntities();

        public ActionResult Login()
        {
            if (Session["MaTK"] != null)
                return RedirectByRole(Session["VaiTro"]?.ToString());
            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin.";
                return View();
            }

            var tk = db.TaiKhoans.FirstOrDefault(t =>
                t.Username == username &&
                t.PasswordHash == password &&
                t.TrangThai == true);

            if (tk == null)
            {
                ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng.";
                return View();
            }

            Session["MaTK"] = tk.MaTK;
            Session["VaiTro"] = tk.VaiTro;
            Session["Username"] = tk.Username;

            if (tk.VaiTro == "SinhVien")
            {
                var sv = db.SinhViens.FirstOrDefault(s => s.MaTK == tk.MaTK);
                if (sv != null)
                {
                    Session["HoTen"] = sv.HoTen;
                    Session["MaSV"] = sv.MaSV;
                }
                return RedirectToAction("Index", "SinhVienPortal");
            }
            else if (tk.VaiTro == "GiangVien")
            {
                var gv = db.GiangViens.FirstOrDefault(g => g.MaTK == tk.MaTK);
                if (gv != null)
                {
                    Session["HoTen"] = gv.HoTen;
                    Session["MaGV"] = gv.MaGV;
                }
                return RedirectToAction("Index", "GiangVienPortal");
            }
            else
            {
                Session["HoTen"] = tk.Username;
                return RedirectToAction("Index", "Dashboard");
            }
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        private bool LaQuanTriHeThong()
        {
            var vaiTro = Session["VaiTro"]?.ToString();
            return vaiTro == "NhanVienKhoa" || vaiTro == "LanhDaoKhoa";
        }

        [HttpGet]
        public ActionResult DoiMatKhau()
        {
            if (Session["MaTK"] == null) return RedirectToAction("Login");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DoiMatKhau(string matKhauCu, string matKhauMoi, string xacNhanMatKhau)
        {
            if (Session["MaTK"] == null) return RedirectToAction("Login");

            if (string.IsNullOrWhiteSpace(matKhauCu) || string.IsNullOrWhiteSpace(matKhauMoi) || string.IsNullOrWhiteSpace(xacNhanMatKhau))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin.";
                return View();
            }

            if (matKhauMoi != xacNhanMatKhau)
            {
                ViewBag.Error = "Mật khẩu mới và xác nhận mật khẩu không khớp.";
                return View();
            }

            int maTK = (int)Session["MaTK"];
            var tk = db.TaiKhoans.FirstOrDefault(t => t.MaTK == maTK && t.TrangThai == true);
            if (tk == null || tk.PasswordHash != matKhauCu)
            {
                ViewBag.Error = "Mật khẩu cũ không đúng.";
                return View();
            }

            tk.PasswordHash = matKhauMoi;
            db.SaveChanges();
            TempData["Success"] = "Đổi mật khẩu thành công.";
            return RedirectToAction("DoiMatKhau");
        }

        [HttpGet]
        public ActionResult TaoTaiKhoanSinhVien()
        {
            if (!LaQuanTriHeThong()) return RedirectToAction("Login");
            ViewBag.VaiTroMacDinh = "SinhVien";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TaoTaiKhoanSinhVien(string maSV, string hoTen, string lop, string email, string soDienThoai, string username, string password, string confirmPassword)
        {
            if (!LaQuanTriHeThong()) return RedirectToAction("Login");

            ViewBag.VaiTroMacDinh = "SinhVien";

            if (string.IsNullOrWhiteSpace(maSV) || string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(lop) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin.";
                return View();
            }

            if (password != confirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp.";
                return View();
            }

            if (db.TaiKhoans.Any(t => t.Username == username))
            {
                ViewBag.Error = "Username đã tồn tại.";
                return View();
            }

            if (db.SinhViens.Any(s => s.MaSV == maSV))
            {
                ViewBag.Error = "Mã sinh viên đã tồn tại.";
                return View();
            }

            if (db.SinhViens.Any(s => s.Email == email))
            {
                ViewBag.Error = "Email đã tồn tại.";
                return View();
            }

            var tk = new TaiKhoan
            {
                Username = username.Trim(),
                PasswordHash = password,
                VaiTro = "SinhVien",
                TrangThai = true
            };
            db.TaiKhoans.Add(tk);
            db.SaveChanges();

            db.SinhViens.Add(new SinhVien
            {
                MaSV = maSV.Trim(),
                HoTen = hoTen.Trim(),
                Lop = lop.Trim(),
                Email = email.Trim(),
                SoDienThoai = string.IsNullOrWhiteSpace(soDienThoai) ? null : soDienThoai.Trim(),
                MaTK = tk.MaTK
            });
            db.SaveChanges();

            TempData["Success"] = "Tạo tài khoản sinh viên thành công.";
            return RedirectToAction("Index", "SinhVien");
        }

        [HttpGet]
        public ActionResult TaoTaiKhoanGiangVien()
        {
            if (!LaQuanTriHeThong()) return RedirectToAction("Login");
            ViewBag.Roles = new[]
            {
                new SelectListItem { Text = "Giảng viên", Value = "GiangVien" },
                new SelectListItem { Text = "Nhân viên khoa", Value = "NhanVienKhoa" },
                new SelectListItem { Text = "Lãnh đạo khoa", Value = "LanhDaoKhoa" }
            };
            ViewBag.ChuyenNganhs = db.ChuyenNganhs
                .OrderBy(c => c.TenChuyenNganh)
                .Select(c => new SelectListItem
                {
                    Text = c.TenChuyenNganh,
                    Value = c.MaChuyenNganh
                })
                .ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TaoTaiKhoanGiangVien(string maGV, string hoTen, string maChuyenNganh, string username, string password, string confirmPassword, string vaiTro)
        {
            if (!LaQuanTriHeThong()) return RedirectToAction("Login");

            ViewBag.Roles = new[]
            {
                new SelectListItem { Text = "Giảng viên", Value = "GiangVien" },
                new SelectListItem { Text = "Nhân viên khoa", Value = "NhanVienKhoa" },
                new SelectListItem { Text = "Lãnh đạo khoa", Value = "LanhDaoKhoa" }
            };
            ViewBag.ChuyenNganhs = db.ChuyenNganhs
                .OrderBy(c => c.TenChuyenNganh)
                .Select(c => new SelectListItem
                {
                    Text = c.TenChuyenNganh,
                    Value = c.MaChuyenNganh
                })
                .ToList();

            if (string.IsNullOrWhiteSpace(maGV) || string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(maChuyenNganh) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmPassword) || string.IsNullOrWhiteSpace(vaiTro))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(maChuyenNganh))
            {
                ViewBag.Error = "Vui lòng chọn chuyên ngành.";
                return View();
            }

            if (password != confirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp.";
                return View();
            }

            if (vaiTro != "GiangVien" && vaiTro != "NhanVienKhoa" && vaiTro != "LanhDaoKhoa")
            {
                ViewBag.Error = "Vai trò không hợp lệ.";
                return View();
            }

            if (db.TaiKhoans.Any(t => t.Username == username))
            {
                ViewBag.Error = "Username đã tồn tại.";
                return View();
            }

            if (db.GiangViens.Any(g => g.MaGV == maGV))
            {
                ViewBag.Error = "Mã giảng viên đã tồn tại.";
                return View();
            }

            if (vaiTro == "SinhVien")
            {
                ViewBag.Error = "Vai trò giảng viên không được là SinhVien.";
                return View();
            }

            var tk = new TaiKhoan
            {
                Username = username.Trim(),
                PasswordHash = password,
                VaiTro = vaiTro,
                TrangThai = true
            };
            db.TaiKhoans.Add(tk);
            db.SaveChanges();

            db.GiangViens.Add(new GiangVien
            {
                MaGV = maGV.Trim(),
                HoTen = hoTen.Trim(),
                MaChuyenNganh = maChuyenNganh.Trim(),
                SoDeTaiToiDa = 5,
                SoDeTaiDangHD = 0,
                MaTK = tk.MaTK
            });
            db.SaveChanges();

            TempData["Success"] = "Tạo tài khoản giảng viên thành công.";
            return RedirectToAction("Index", "GiangVien");
        }

        private ActionResult RedirectByRole(string vaiTro)
        {
            if (vaiTro == "SinhVien") return RedirectToAction("Index", "SinhVienPortal");
            if (vaiTro == "GiangVien") return RedirectToAction("Index", "GiangVienPortal");
            return RedirectToAction("Index", "Dashboard");
        }
    }
}
