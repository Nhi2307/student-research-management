using QuanLy_DeTaiNCKH.Models;
using System.Linq;
using System.Web.Mvc;

namespace QuanLyDeTaiNCKH.Controllers
{
    public class GiangVienPortalController : Controller
    {
        private QuanLyDeTaiNCKHEntities db = new QuanLyDeTaiNCKHEntities();

        private bool LaGiangVien() => Session["VaiTro"]?.ToString() == "GiangVien";

        // Trang chủ GV — xem thông báo
        public ActionResult Index()
        {
            if (!LaGiangVien()) return RedirectToAction("Login", "Account");
            var thongBaos = db.ThongBaos.OrderByDescending(t => t.NgayGui).ToList();
            return View(thongBaos);
        }

        // Danh sách đề tài GV đang hướng dẫn
        public ActionResult DeTaiHuongDan()
        {
            if (!LaGiangVien()) return RedirectToAction("Login", "Account");
            string maGV = Session["MaGV"]?.ToString();
            var deTais = db.DeTais.Where(d => d.MaGVHuongDan == maGV).ToList();
            return View(deTais);
        }

        // Danh sách nhóm được phân công
        public ActionResult NhomDuocPhanCong()
        {
            if (!LaGiangVien()) return RedirectToAction("Login", "Account");
            string maGV = Session["MaGV"]?.ToString();
            var nhoms = db.NhomDeTais
                .Where(n => n.DeTai.MaGVHuongDan == maGV)
                .ToList();
            return View(nhoms);
        }
    }
}