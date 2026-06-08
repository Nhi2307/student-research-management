using QuanLy_DeTaiNCKH.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace QuanLyDeTaiNCKH.Controllers
{
    public class KetQuaController : Controller
    {
        private readonly QuanLyDeTaiNCKHEntities db = new QuanLyDeTaiNCKHEntities();

        public ActionResult Index()
        {
            var data = db.KetQuaNghiemThus
                .Include(k => k.DeTai)
                .OrderByDescending(k => k.NgayCapNhat)
                .ToList();
            return View(data);
        }

        public ActionResult Create()
        {
            NapDropdown();
            return View(new KetQuaNghiemThu { NgayCapNhat = DateTime.Now });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(KetQuaNghiemThu model)
        {
            NapDropdown(model.MaDeTai, model.XepLoai);
            if (!KiemTraHopLe(model)) return View(model);

            if (db.KetQuaNghiemThus.Any(k => k.MaDeTai == model.MaDeTai))
            {
                ModelState.AddModelError("MaDeTai", "Đề tài này đã có kết quả nghiệm thu.");
                return View(model);
            }

            model.NgayCapNhat = DateTime.Now;
            db.KetQuaNghiemThus.Add(model);
            db.SaveChanges();
            TempData["Success"] = "Thêm kết quả nghiệm thu thành công.";
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var model = db.KetQuaNghiemThus.Find(id);
            if (model == null) return HttpNotFound();

            NapDropdown(model.MaDeTai, model.XepLoai);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(KetQuaNghiemThu model)
        {
            NapDropdown(model.MaDeTai, model.XepLoai);
            if (!KiemTraHopLe(model)) return View(model);

            var entity = db.KetQuaNghiemThus.Find(model.MaKetQua);
            if (entity == null) return HttpNotFound();

            if (db.KetQuaNghiemThus.Any(k => k.MaDeTai == model.MaDeTai && k.MaKetQua != model.MaKetQua))
            {
                ModelState.AddModelError("MaDeTai", "Đề tài này đã có kết quả nghiệm thu.");
                return View(model);
            }

            entity.MaDeTai = model.MaDeTai;
            entity.DiemTrungBinh = model.DiemTrungBinh;
            entity.XepLoai = model.XepLoai;
            entity.NgayCapNhat = DateTime.Now;
            db.SaveChanges();

            TempData["Success"] = "Cập nhật kết quả nghiệm thu thành công.";
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var model = db.KetQuaNghiemThus.Include(k => k.DeTai).FirstOrDefault(k => k.MaKetQua == id);
            if (model == null) return HttpNotFound();
            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var model = db.KetQuaNghiemThus.Find(id);
            if (model == null) return HttpNotFound();

            db.KetQuaNghiemThus.Remove(model);
            db.SaveChanges();
            TempData["Success"] = "Xóa kết quả nghiệm thu thành công.";
            return RedirectToAction("Index");
        }

        private void NapDropdown(string maDeTai = null, string xepLoai = null)
        {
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

            ViewBag.XepLoais = TaoXepLoai(xepLoai);
        }

        private SelectListItem[] TaoXepLoai(string selected)
        {
            return new[]
            {
                new SelectListItem { Value = "XuatSac", Text = "Xuất sắc", Selected = selected == "XuatSac" },
                new SelectListItem { Value = "Tot", Text = "Tốt", Selected = selected == "Tot" },
                new SelectListItem { Value = "Kha", Text = "Khá", Selected = selected == "Kha" },
                new SelectListItem { Value = "Dat", Text = "Đạt", Selected = selected == "Dat" },
                new SelectListItem { Value = "KhongDat", Text = "Không đạt", Selected = selected == "KhongDat" }
            };
        }

        private bool KiemTraHopLe(KetQuaNghiemThu model)
        {
            if (string.IsNullOrWhiteSpace(model.MaDeTai) || !db.DeTais.Any(d => d.MaDeTai == model.MaDeTai))
            {
                ModelState.AddModelError("MaDeTai", "Vui lòng chọn đề tài hợp lệ.");
            }

            if (!model.DiemTrungBinh.HasValue || model.DiemTrungBinh < 0 || model.DiemTrungBinh > 10)
            {
                ModelState.AddModelError("DiemTrungBinh", "Điểm trung bình phải từ 0 đến 10.");
            }

            var xepLoaiHopLe = new[] { "XuatSac", "Tot", "Kha", "Dat", "KhongDat" };
            if (string.IsNullOrWhiteSpace(model.XepLoai) || !xepLoaiHopLe.Contains(model.XepLoai))
            {
                ModelState.AddModelError("XepLoai", "Vui lòng chọn xếp loại hợp lệ.");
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
