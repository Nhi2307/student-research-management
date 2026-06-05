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
                if (sv != null) { Session["HoTen"] = sv.HoTen; Session["MaSV"] = sv.MaSV; }
                return RedirectToAction("Index", "SinhVienPortal");
            }
            else if (tk.VaiTro == "GiangVien")
            {
                var gv = db.GiangViens.FirstOrDefault(g => g.MaTK == tk.MaTK);
                if (gv != null) { Session["HoTen"] = gv.HoTen; Session["MaGV"] = gv.MaGV; }
                return RedirectToAction("Index", "GiangVienPortal");
            }
            else // NhanVienKhoa, LanhDaoKhoa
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

        private ActionResult RedirectByRole(string vaiTro)
        {
            if (vaiTro == "SinhVien") return RedirectToAction("Index", "SinhVienPortal");
            if (vaiTro == "GiangVien") return RedirectToAction("Index", "GiangVienPortal");
            return RedirectToAction("Index", "Dashboard");
        }
    }
}