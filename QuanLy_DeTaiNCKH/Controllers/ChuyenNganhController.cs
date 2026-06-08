using QuanLy_DeTaiNCKH.Models;
using System.Linq;
using System.Web.Mvc;

namespace QuanLyDeTaiNCKH.Controllers
{
    public class ChuyenNganhController : Controller
    {
        private readonly QuanLyDeTaiNCKHEntities db = new QuanLyDeTaiNCKHEntities();

        private bool CoQuyenQuanLy()
        {
            var vt = Session["VaiTro"]?.ToString();
            return vt == "NhanVienKhoa" || vt == "LanhDaoKhoa";
        }

        public ActionResult Index()
        {
            return View(db.ChuyenNganhs.OrderByDescending(c => c.NgayTao).ToList());
        }

        public ActionResult Create()
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ChuyenNganh model)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            if (string.IsNullOrWhiteSpace(model.MaChuyenNganh) || string.IsNullOrWhiteSpace(model.TenChuyenNganh))
            {
                ViewBag.Error = "Vui lòng nhập mã và tên chuyên ngành.";
                return View(model);
            }
            if (db.ChuyenNganhs.Any(c => c.MaChuyenNganh == model.MaChuyenNganh))
            {
                ViewBag.Error = "Mã chuyên ngành đã tồn tại.";
                return View(model);
            }
            if (db.ChuyenNganhs.Any(c => c.TenChuyenNganh == model.TenChuyenNganh))
            {
                ViewBag.Error = "Tên chuyên ngành đã tồn tại.";
                return View(model);
            }
            db.ChuyenNganhs.Add(new ChuyenNganh
            {
                MaChuyenNganh = model.MaChuyenNganh.Trim(),
                TenChuyenNganh = model.TenChuyenNganh.Trim(),
                MoTa = model.MoTa?.Trim(),
                TrangThai = model.TrangThai ?? true,
                NgayTao = System.DateTime.Now
            });
            db.SaveChanges();
            TempData["Success"] = "Thêm chuyên ngành thành công.";
            return RedirectToAction("Index");
        }

        public ActionResult Edit(string id)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            var item = db.ChuyenNganhs.Find(id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ChuyenNganh model)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            var item = db.ChuyenNganhs.Find(model.MaChuyenNganh);
            if (item == null) return HttpNotFound();
            item.TenChuyenNganh = model.TenChuyenNganh;
            item.MoTa = model.MoTa;
            item.TrangThai = model.TrangThai;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Delete(string id)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            var item = db.ChuyenNganhs.Find(id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            var item = db.ChuyenNganhs.Find(id);
            if (item == null) return HttpNotFound();
            if (db.GiangViens.Any(g => g.MaChuyenNganh == id))
            {
                int soGV = db.GiangViens.Count(g => g.MaChuyenNganh == id);
                TempData["Error"] = $"Không thể xóa chuyên ngành '{item.TenChuyenNganh}' vì đang có {soGV} giảng viên thuộc chuyên ngành này.";
                return RedirectToAction("Index");
            }
            try
            {
                db.ChuyenNganhs.Remove(item);
                db.SaveChanges();
                TempData["Success"] = $"Đã xóa chuyên ngành '{item.TenChuyenNganh}' thành công.";
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException)
            {
                TempData["Error"] = "Không thể xóa chuyên ngành này vì đang có dữ liệu liên quan.";
            }
            return RedirectToAction("Index");
        }
    }
}
