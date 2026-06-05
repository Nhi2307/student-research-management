using QuanLy_DeTaiNCKH.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace QuanLyDeTaiNCKH.Controllers
{
    public class DeTaiController : Controller
    {
        private QuanLyDeTaiNCKHEntities db = new QuanLyDeTaiNCKHEntities();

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
            return View(new DeTai { TrangThai = "Chờ duyệt", NamHoc = "2025-2026" });
        }

        // POST: Thêm mới
        [HttpPost]
        public ActionResult Create(DeTai model)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");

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
            db.DeTais.Add(model);
            db.SaveChanges();
            TempData["Success"] = "Thêm đề tài thành công!";
            return RedirectToAction("Index");
        }

        // GET: Chỉnh sửa
        public ActionResult Edit(string id)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            var dt = db.DeTais.Find(id);
            if (dt == null) return HttpNotFound();
            return View(dt);
        }

        // POST: Chỉnh sửa
        [HttpPost]
        public ActionResult Edit(DeTai model)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");

            var dt = db.DeTais.Find(model.MaDeTai);
            if (dt == null) return HttpNotFound();

            dt.TenDeTai = model.TenDeTai;
            dt.LinhVuc = model.LinhVuc;
            dt.MoTa = model.MoTa;
            dt.NamHoc = model.NamHoc;
            dt.TrangThai = model.TrangThai;
            dt.MaGVHuongDan = model.MaGVHuongDan;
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
    }
}