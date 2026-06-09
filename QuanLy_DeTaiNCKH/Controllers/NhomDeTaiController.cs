using QuanLy_DeTaiNCKH.Models;
using System.Linq;
using System.Web.Mvc;

namespace QuanLyDeTaiNCKH.Controllers
{
    public class NhomDeTaiController : Controller
    {
        private readonly QuanLyDeTaiNCKHEntities db = new QuanLyDeTaiNCKHEntities();

        private bool CoQuyenQuanLy()
        {
            var vt = Session["VaiTro"]?.ToString();
            return vt == "NhanVienKhoa" || vt == "LanhDaoKhoa";
        }

        public ActionResult Index()
        {
            return View(db.NhomDeTais.OrderByDescending(n => n.NgayTao).ToList());
        }

        public ActionResult Create()
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            ViewBag.DeTais = db.DeTais.OrderBy(d => d.TenDeTai).ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(NhomDeTai model)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            ViewBag.DeTais = db.DeTais.OrderBy(d => d.TenDeTai).ToList();
            if (string.IsNullOrWhiteSpace(model.TenNhom) || string.IsNullOrWhiteSpace(model.MaDeTai))
            {
                ViewBag.Error = "Vui lòng nhập tên nhóm và chọn đề tài.";
                return View(model);
            }
            if (db.NhomDeTais.Any(n => n.MaDeTai == model.MaDeTai))
            {
                ViewBag.Error = "Đề tài này đã có nhóm đề tài.";
                return View(model);
            }
            db.NhomDeTais.Add(new NhomDeTai { TenNhom = model.TenNhom.Trim(), MaDeTai = model.MaDeTai, NgayTao = System.DateTime.Now, SoLuongThanhVien = model.SoLuongThanhVien });
            
            // Tự động tạo Báo cáo tiến độ và Báo cáo tổng kết
            db.BaoCaoTienDoes.Add(new BaoCaoTienDo { 
                MaDeTai = model.MaDeTai, 
                KyBaoCao = "", 
                NoiDungBaoCao = "", 
                TrangThai = "DaNop" 
            });
            db.BaoCaoTongKets.Add(new BaoCaoTongKet { 
                MaDeTai = model.MaDeTai 
            });

            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            ViewBag.DeTais = db.DeTais.OrderBy(d => d.TenDeTai).ToList();
            var item = db.NhomDeTais.Find(id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(NhomDeTai model)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            ViewBag.DeTais = db.DeTais.OrderBy(d => d.TenDeTai).ToList();
            var item = db.NhomDeTais.Find(model.MaNhom);
            if (item == null) return HttpNotFound();
            item.TenNhom = model.TenNhom;
            if (!string.IsNullOrWhiteSpace(model.MaDeTai)) item.MaDeTai = model.MaDeTai;
            item.SoLuongThanhVien = model.SoLuongThanhVien;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            var item = db.NhomDeTais.Find(id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            var item = db.NhomDeTais.Find(id);
            if (item == null) return HttpNotFound();
            db.NhomDeTais.Remove(item);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
