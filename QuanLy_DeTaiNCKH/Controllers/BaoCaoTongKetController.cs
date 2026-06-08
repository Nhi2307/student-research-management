using QuanLy_DeTaiNCKH.Models;
using System.Linq;
using System.Web.Mvc;

namespace QuanLyDeTaiNCKH.Controllers
{
    public class BaoCaoTongKetController : Controller
    {
        private readonly QuanLyDeTaiNCKHEntities db = new QuanLyDeTaiNCKHEntities();

        private bool CoQuyenQuanLy()
        {
            var vt = Session["VaiTro"]?.ToString();
            return vt == "NhanVienKhoa" || vt == "LanhDaoKhoa";
        }

        public ActionResult Index()
        {
            return View(db.BaoCaoTongKets.OrderByDescending(b => b.NgayNop).ToList());
        }

        public ActionResult Create()
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            ViewBag.DeTais = db.DeTais.OrderBy(d => d.TenDeTai).ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BaoCaoTongKet model)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            ViewBag.DeTais = db.DeTais.OrderBy(d => d.TenDeTai).ToList();
            if (string.IsNullOrWhiteSpace(model.MaDeTai))
            {
                ViewBag.Error = "Vui lòng chọn đề tài.";
                return View(model);
            }
            if (db.BaoCaoTongKets.Any(b => b.MaDeTai == model.MaDeTai))
            {
                ViewBag.Error = "Đề tài này đã có báo cáo tổng kết.";
                return View(model);
            }
            try
            {
                db.BaoCaoTongKets.Add(new BaoCaoTongKet
                {
                    MaDeTai = model.MaDeTai,
                    TenFileBaoCao = model.TenFileBaoCao,
                    TenFileSanPham = model.TenFileSanPham,
                    NgayNop = System.DateTime.Now
                });
                db.SaveChanges();
                TempData["Success"] = "Thêm báo cáo tổng kết thành công!";
                return RedirectToAction("Index");
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
            {
                var inner = ex.InnerException?.InnerException?.Message ?? ex.Message;
                ViewBag.Error = "Lỗi khi lưu dữ liệu: " + inner;
                return View(model);
            }
        }

        public ActionResult Edit(int id)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            ViewBag.DeTais = db.DeTais.OrderBy(d => d.TenDeTai).ToList();
            var item = db.BaoCaoTongKets.Find(id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(BaoCaoTongKet model)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            ViewBag.DeTais = db.DeTais.OrderBy(d => d.TenDeTai).ToList();
            var item = db.BaoCaoTongKets.Find(model.MaBaoCaoTongKet);
            if (item == null) return HttpNotFound();
            item.MaDeTai = model.MaDeTai;
            item.TenFileBaoCao = model.TenFileBaoCao;
            item.TenFileSanPham = model.TenFileSanPham;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            var item = db.BaoCaoTongKets.Find(id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            var item = db.BaoCaoTongKets.Find(id);
            if (item == null) return HttpNotFound();
            db.BaoCaoTongKets.Remove(item);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
