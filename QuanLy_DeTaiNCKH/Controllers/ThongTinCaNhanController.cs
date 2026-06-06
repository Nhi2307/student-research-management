using QuanLy_DeTaiNCKH.Models;
using System.Linq;
using System.Web.Mvc;

namespace QuanLyDeTaiNCKH.Controllers
{
    public class ThongTinCaNhanController : Controller
    {
        private readonly QuanLyDeTaiNCKHEntities db = new QuanLyDeTaiNCKHEntities();

        private bool LaSinhVien() => Session["VaiTro"]?.ToString() == "SinhVien" && Session["MaSV"] != null;
        private bool LaGiangVien() => Session["VaiTro"]?.ToString() == "GiangVien" && Session["MaGV"] != null;

        public ActionResult SinhVien()
        {
            if (!LaSinhVien()) return RedirectToAction("Login", "Account");

            string maSV = Session["MaSV"].ToString();
            var sinhVien = db.SinhViens.FirstOrDefault(s => s.MaSV == maSV);
            if (sinhVien == null) return HttpNotFound();

            return View(sinhVien);
        }

        public ActionResult EditSinhVien()
        {
            if (!LaSinhVien()) return RedirectToAction("Login", "Account");

            string maSV = Session["MaSV"].ToString();
            var sinhVien = db.SinhViens.FirstOrDefault(s => s.MaSV == maSV);
            if (sinhVien == null) return HttpNotFound();

            return View(sinhVien);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditSinhVien(string hoTen, string lop, string soDienThoai)
        {
            if (!LaSinhVien()) return RedirectToAction("Login", "Account");

            string maSV = Session["MaSV"].ToString();
            var sinhVien = db.SinhViens.FirstOrDefault(s => s.MaSV == maSV);
            if (sinhVien == null) return HttpNotFound();

            if (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(lop))
            {
                ViewBag.Error = "Họ tên và lớp không được để trống.";
                return View(sinhVien);
            }

            sinhVien.HoTen = hoTen.Trim();
            sinhVien.Lop = lop.Trim();
            sinhVien.SoDienThoai = string.IsNullOrWhiteSpace(soDienThoai) ? null : soDienThoai.Trim();

            db.SaveChanges();
            Session["HoTen"] = sinhVien.HoTen;
            TempData["Success"] = "Cập nhật thông tin sinh viên thành công.";
            return RedirectToAction("SinhVien");
        }

        public ActionResult GiangVien()
        {
            if (!LaGiangVien()) return RedirectToAction("Login", "Account");

            string maGV = Session["MaGV"].ToString();
            var giangVien = db.GiangViens.FirstOrDefault(g => g.MaGV == maGV);
            if (giangVien == null) return HttpNotFound();

            ViewBag.TenChuyenNganh = giangVien.ChuyenNganh?.TenChuyenNganh ?? "Chưa gán chuyên ngành";
            return View(giangVien);
        }

        public ActionResult EditGiangVien()
        {
            if (!LaGiangVien()) return RedirectToAction("Login", "Account");

            string maGV = Session["MaGV"].ToString();
            var giangVien = db.GiangViens.FirstOrDefault(g => g.MaGV == maGV);
            if (giangVien == null) return HttpNotFound();

            return View(giangVien);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditGiangVien(string hoTen)
        {
            if (!LaGiangVien()) return RedirectToAction("Login", "Account");

            string maGV = Session["MaGV"].ToString();
            var giangVien = db.GiangViens.FirstOrDefault(g => g.MaGV == maGV);
            if (giangVien == null) return HttpNotFound();

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                ViewBag.Error = "Họ tên không được để trống.";
                return View(giangVien);
            }

            giangVien.HoTen = hoTen.Trim();
            db.SaveChanges();
            Session["HoTen"] = giangVien.HoTen;
            TempData["Success"] = "Cập nhật thông tin giảng viên thành công.";
            return RedirectToAction("GiangVien");
        }
    }
}
