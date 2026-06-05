using QuanLy_DeTaiNCKH.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace QuanLyDeTaiNCKH.Controllers
{
    public class SinhVienPortalController : Controller
    {
        private QuanLyDeTaiNCKHEntities db = new QuanLyDeTaiNCKHEntities();

        public ActionResult Index()
        {
            var thongBaos = db.ThongBaos
                .OrderByDescending(t => t.NgayGui)
                .ToList();

            // Sửa: dùng đúng giá trị TrangThai trong DB
            List<DeTai> deTaiTrienKhai = db.DeTais
                .Where(d => d.TrangThai == "DaDuyet"
                         || d.TrangThai == "DangThucHien"
                         || d.TrangThai == "DangChoDuyet")
                .OrderByDescending(d => d.NgayDangKy)
                .ToList();

            ViewBag.DeTaiTrienKhai = deTaiTrienKhai;
            return View(thongBaos);
        }

        public ActionResult ChiTietThongBao(int id)
        {
            var tb = db.ThongBaos.Find(id);
            if (tb == null) return HttpNotFound();
            return View(tb);
        }

        public ActionResult DeTaiCuaToi()
        {
            string maSV = Session["MaSV"] as string;
            if (maSV == null) return RedirectToAction("Login", "Account");

            var tv = db.ThanhVienNhoms.FirstOrDefault(t => t.MaSV == maSV);
            ViewBag.Nhom = tv?.NhomDeTai;
            ViewBag.DeTai = tv?.NhomDeTai?.DeTai;
            return View();
        }
    }
}