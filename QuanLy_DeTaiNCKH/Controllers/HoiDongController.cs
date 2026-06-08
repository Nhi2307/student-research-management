using QuanLy_DeTaiNCKH.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace QuanLyDeTaiNCKH.Controllers
{
    public class HoiDongController : Controller
    {
        private readonly QuanLyDeTaiNCKHEntities db = new QuanLyDeTaiNCKHEntities();

        public ActionResult Index()
        {
            var data = db.HoiDongNghiemThus
                .Include(h => h.GiangVien)
                .OrderByDescending(h => h.NgayNghiemThu)
                .ToList();
            return View(data);
        }

        public ActionResult Create()
        {
            NapDropdown();
            return View(new HoiDongNghiemThu { NgayNghiemThu = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(HoiDongNghiemThu model)
        {
            NapDropdown(model.ChuTich);
            if (!KiemTraHopLe(model)) return View(model);

            db.HoiDongNghiemThus.Add(model);
            db.SaveChanges();
            TempData["Success"] = "Thêm hội đồng nghiệm thu thành công.";
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var model = db.HoiDongNghiemThus.Find(id);
            if (model == null) return HttpNotFound();

            NapDropdown(model.ChuTich);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(HoiDongNghiemThu model)
        {
            NapDropdown(model.ChuTich);
            if (!KiemTraHopLe(model)) return View(model);

            var entity = db.HoiDongNghiemThus.Find(model.MaHoiDong);
            if (entity == null) return HttpNotFound();

            entity.TenHoiDong = model.TenHoiDong;
            entity.ChuTich = model.ChuTich;
            entity.NgayNghiemThu = model.NgayNghiemThu;
            entity.DiaDiem = model.DiaDiem;
            entity.GhiChu = model.GhiChu;
            db.SaveChanges();

            TempData["Success"] = "Cập nhật hội đồng nghiệm thu thành công.";
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var model = db.HoiDongNghiemThus
                .Include(h => h.GiangVien)
                .FirstOrDefault(h => h.MaHoiDong == id);
            if (model == null) return HttpNotFound();
            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var model = db.HoiDongNghiemThus.Find(id);
            if (model == null) return HttpNotFound();

            if (db.DanhGiaHoiDongs.Any(d => d.MaHoiDong == id))
            {
                TempData["Error"] = "Không thể xóa vì hội đồng đã có dữ liệu đánh giá.";
                return RedirectToAction("Index");
            }

            db.HoiDongNghiemThus.Remove(model);
            db.SaveChanges();
            TempData["Success"] = "Xóa hội đồng nghiệm thu thành công.";
            return RedirectToAction("Index");
        }

        private void NapDropdown(string chuTich = null)
        {
            ViewBag.GiangViens = db.GiangViens
                .OrderBy(g => g.HoTen)
                .ToList()
                .Select(g => new SelectListItem
                {
                    Value = g.MaGV,
                    Text = g.MaGV + " - " + g.HoTen,
                    Selected = g.MaGV == chuTich
                })
                .ToList();
        }

        private bool KiemTraHopLe(HoiDongNghiemThu model)
        {
            if (string.IsNullOrWhiteSpace(model.TenHoiDong))
            {
                ModelState.AddModelError("TenHoiDong", "Vui lòng nhập tên hội đồng.");
            }

            if (string.IsNullOrWhiteSpace(model.ChuTich))
            {
                ModelState.AddModelError("ChuTich", "Vui lòng chọn chủ tịch hội đồng.");
            }
            else if (!db.GiangViens.Any(g => g.MaGV == model.ChuTich))
            {
                ModelState.AddModelError("ChuTich", "Giảng viên được chọn không tồn tại.");
            }

            if (model.NgayNghiemThu == DateTime.MinValue)
            {
                ModelState.AddModelError("NgayNghiemThu", "Vui lòng chọn ngày nghiệm thu.");
            }

            return ModelState.IsValid;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
