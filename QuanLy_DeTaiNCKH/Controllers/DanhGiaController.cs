using QuanLy_DeTaiNCKH.Models;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace QuanLyDeTaiNCKH.Controllers
{
    public class DanhGiaController : Controller
    {
        private readonly QuanLyDeTaiNCKHEntities db = new QuanLyDeTaiNCKHEntities();

        public ActionResult Index()
        {
            var data = db.DanhGiaHoiDongs
                .Include(d => d.HoiDongNghiemThu)
                .Include(d => d.DeTai)
                .Include(d => d.GiangVien)
                .OrderBy(d => d.MaHoiDong)
                .ThenBy(d => d.MaDeTai)
                .ToList();
            return View(data);
        }

        public ActionResult Create()
        {
            NapDropdown();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DanhGiaHoiDong model)
        {
            NapDropdown(model.MaHoiDong, model.MaDeTai, model.MaGV, model.NhanXet);
            if (!KiemTraHopLe(model)) return View(model);

            if (db.DanhGiaHoiDongs.Any(d => d.MaHoiDong == model.MaHoiDong && d.MaDeTai == model.MaDeTai && d.MaGV == model.MaGV))
            {
                ModelState.AddModelError("", "Đánh giá này đã tồn tại.");
                return View(model);
            }

            db.DanhGiaHoiDongs.Add(model);
            db.SaveChanges();
            TempData["Success"] = "Thêm đánh giá hội đồng thành công.";
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int maHoiDong, string maDeTai, string maGV)
        {
            var model = TimDanhGia(maHoiDong, maDeTai, maGV);
            if (model == null) return HttpNotFound();

            NapDropdown(model.MaHoiDong, model.MaDeTai, model.MaGV, model.NhanXet);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(DanhGiaHoiDong model)
        {
            NapDropdown(model.MaHoiDong, model.MaDeTai, model.MaGV, model.NhanXet);
            if (!KiemTraHopLe(model)) return View(model);

            var entity = TimDanhGia(model.MaHoiDong, model.MaDeTai, model.MaGV);
            if (entity == null) return HttpNotFound();

            entity.Diem = model.Diem;
            entity.NhanXet = model.NhanXet;
            db.SaveChanges();

            TempData["Success"] = "Cập nhật đánh giá hội đồng thành công.";
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int maHoiDong, string maDeTai, string maGV)
        {
            var model = TimDanhGia(maHoiDong, maDeTai, maGV);
            if (model == null) return HttpNotFound();
            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int maHoiDong, string maDeTai, string maGV)
        {
            var model = TimDanhGia(maHoiDong, maDeTai, maGV);
            if (model == null) return HttpNotFound();

            db.DanhGiaHoiDongs.Remove(model);
            db.SaveChanges();
            TempData["Success"] = "Xóa đánh giá hội đồng thành công.";
            return RedirectToAction("Index");
        }

        private DanhGiaHoiDong TimDanhGia(int maHoiDong, string maDeTai, string maGV)
        {
            return db.DanhGiaHoiDongs
                .Include(d => d.HoiDongNghiemThu)
                .Include(d => d.DeTai)
                .Include(d => d.GiangVien)
                .FirstOrDefault(d => d.MaHoiDong == maHoiDong && d.MaDeTai == maDeTai && d.MaGV == maGV);
        }

        private void NapDropdown(int? maHoiDong = null, string maDeTai = null, string maGV = null, string nhanXet = null)
        {
            ViewBag.HoiDongs = db.HoiDongNghiemThus
                .OrderBy(h => h.TenHoiDong)
                .ToList()
                .Select(h => new SelectListItem
                {
                    Value = h.MaHoiDong.ToString(),
                    Text = h.MaHoiDong + " - " + h.TenHoiDong,
                    Selected = h.MaHoiDong == maHoiDong
                })
                .ToList();

            ViewBag.DeTais = db.DeTais
                .OrderBy(d => d.TenDeTai)
                .ToList()
                .Select(d => new SelectListItem
                {
                    Value = d.MaDeTai,
                    Text = d.MaDeTai + " - " + d.TenDeTai,
                    Selected = d.MaDeTai == maDeTai
                })
                .ToList();

            ViewBag.GiangViens = db.GiangViens
                .OrderBy(g => g.HoTen)
                .ToList()
                .Select(g => new SelectListItem
                {
                    Value = g.MaGV,
                    Text = g.MaGV + " - " + g.HoTen,
                    Selected = g.MaGV == maGV
                })
                .ToList();

            ViewBag.NhanXets = TaoNhanXet(nhanXet);
        }

        private SelectListItem[] TaoNhanXet(string selected)
        {
            return new[]
            {
                new SelectListItem { Value = "Đạt", Text = "Đạt", Selected = selected == "Đạt" },
                new SelectListItem { Value = "Khá", Text = "Khá", Selected = selected == "Khá" },
                new SelectListItem { Value = "Khá tốt", Text = "Khá tốt", Selected = selected == "Khá tốt" },
                new SelectListItem { Value = "Tốt", Text = "Tốt", Selected = selected == "Tốt" },
                new SelectListItem { Value = "Rất tốt", Text = "Rất tốt", Selected = selected == "Rất tốt" },
                new SelectListItem { Value = "Xuất sắc", Text = "Xuất sắc", Selected = selected == "Xuất sắc" },
                new SelectListItem { Value = "Cần bổ sung", Text = "Cần bổ sung", Selected = selected == "Cần bổ sung" }
            };
        }

        private bool KiemTraHopLe(DanhGiaHoiDong model)
        {
            if (model.MaHoiDong <= 0 || !db.HoiDongNghiemThus.Any(h => h.MaHoiDong == model.MaHoiDong))
            {
                ModelState.AddModelError("MaHoiDong", "Vui lòng chọn hội đồng hợp lệ.");
            }

            if (string.IsNullOrWhiteSpace(model.MaDeTai) || !db.DeTais.Any(d => d.MaDeTai == model.MaDeTai))
            {
                ModelState.AddModelError("MaDeTai", "Vui lòng chọn đề tài hợp lệ.");
            }

            if (string.IsNullOrWhiteSpace(model.MaGV) || !db.GiangViens.Any(g => g.MaGV == model.MaGV))
            {
                ModelState.AddModelError("MaGV", "Vui lòng chọn giảng viên hợp lệ.");
            }

            if (model.Diem < 0 || model.Diem > 10)
            {
                ModelState.AddModelError("Diem", "Điểm phải từ 0 đến 10.");
            }

            if (string.IsNullOrWhiteSpace(model.NhanXet))
            {
                ModelState.AddModelError("NhanXet", "Vui lòng chọn nhận xét.");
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
