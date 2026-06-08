using QuanLy_DeTaiNCKH.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace QuanLyDeTaiNCKH.Controllers
{
    public class DeTaiController : Controller
    {
        private QuanLyDeTaiNCKHEntities db = new QuanLyDeTaiNCKHEntities();

        private static string ChuanHoaTrangThai(string trangThai)
        {
            if (string.IsNullOrWhiteSpace(trangThai)) return "DaDangKy";
            switch (trangThai)
            {
                case "Chờ duyệt":
                    return "DangChoDuyet";
                case "Đã duyệt":
                    return "DaDuyet";
                case "Đang thực hiện":
                    return "DangThucHien";
                case "Đã nộp báo cáo":
                    return "DaNopBaoCao";
                case "Đang nghiệm thu":
                    return "DangNghiemThu";
                case "Hoàn thành":
                    return "HoanThanh";
                case "Từ chối":
                    return "TuChoi";
                default:
                    return trangThai;
            }
        }

        private void GhiLichSuTrangThai(DeTai dt, string trangThaiCu, string trangThaiMoi)
        {
            db.LichSuTrangThaiDeTais.Add(new LichSuTrangThaiDeTai
            {
                MaDeTai = dt.MaDeTai,
                TrangThaiCu = trangThaiCu,
                TrangThaiMoi = trangThaiMoi,
                NguoiThucHien = Session["HoTen"]?.ToString(),
                NgayThayDoi = DateTime.Now
            });
        }

        private bool CoQuyenQuanLy()
        {
            var vt = Session["VaiTro"]?.ToString();
            return vt == "NhanVienKhoa" || vt == "LanhDaoKhoa";
        }

        public ActionResult Index()
        {
            return View(db.DeTais.OrderByDescending(d => d.NgayDangKy).ToList());
        }

        // GET: Thêm mới
        public ActionResult Create()
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            ViewBag.GiangViens = db.GiangViens.OrderBy(g => g.HoTen).ToList();
            return View(new DeTai { TrangThai = "DangChoDuyet", NamHoc = "2025-2026" });
        }

        // POST: Thêm mới
        [HttpPost]
        public ActionResult Create(DeTai model)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            ViewBag.GiangViens = db.GiangViens.OrderBy(g => g.HoTen).ToList();

            if (string.IsNullOrWhiteSpace(model.MaDeTai) || string.IsNullOrWhiteSpace(model.TenDeTai))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ Mã và Tên đề tài.";
                return View(model);
            }

            if (db.DeTais.Any(d => d.MaDeTai == model.MaDeTai))
            {
                ViewBag.Error = "Mã đề tài đã tồn tại.";
                return View(model);
            }

            model.NgayDangKy = DateTime.Now;
            model.TrangThai = ChuanHoaTrangThai(model.TrangThai);
            db.DeTais.Add(model);
            GhiLichSuTrangThai(model, null, model.TrangThai);
            db.SaveChanges();
            TempData["Success"] = "Thêm đề tài thành công!";
            return RedirectToAction("Index");
        }

        // GET: Chỉnh sửa
        public ActionResult Edit(string id)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            ViewBag.GiangViens = db.GiangViens.OrderBy(g => g.HoTen).ToList();
            var dt = db.DeTais.Find(id);
            if (dt == null) return HttpNotFound();
            return View(dt);
        }

        // POST: Chỉnh sửa
        [HttpPost]
        public ActionResult Edit(DeTai model)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            ViewBag.GiangViens = db.GiangViens.OrderBy(g => g.HoTen).ToList();

            var dt = db.DeTais.Find(model.MaDeTai);
            if (dt == null) return HttpNotFound();

            dt.TenDeTai = model.TenDeTai;
            dt.LinhVuc = model.LinhVuc;
            dt.MoTa = model.MoTa;
            dt.NamHoc = model.NamHoc;
            var trangThaiCu = dt.TrangThai;
            var trangThaiMoi = ChuanHoaTrangThai(model.TrangThai);
            dt.TrangThai = trangThaiMoi;
            dt.MaGVHuongDan = model.MaGVHuongDan;
            if (trangThaiCu != trangThaiMoi)
            {
                GhiLichSuTrangThai(dt, trangThaiCu, trangThaiMoi);
            }
            db.SaveChanges();
            TempData["Success"] = "Cập nhật đề tài thành công!";
            return RedirectToAction("Index");
        }

        // GET: Chi tiết
        public ActionResult Details(string id)
        {
            var dt = db.DeTais.Find(id);
            if (dt == null) return HttpNotFound();
            return View(dt);
        }

        public ActionResult Delete(string id)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            var dt = db.DeTais.Find(id);
            if (dt == null) return HttpNotFound();
            return View(dt);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            var dt = db.DeTais.Find(id);
            if (dt == null) return HttpNotFound();
            db.DeTais.Remove(dt);
            db.SaveChanges();
            TempData["Success"] = "Xóa đề tài thành công!";
            return RedirectToAction("Index");
        }
    }
}
