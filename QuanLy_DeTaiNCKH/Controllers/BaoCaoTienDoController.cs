using QuanLy_DeTaiNCKH.Models;
using System.Linq;
using System.Web.Mvc;

namespace QuanLyDeTaiNCKH.Controllers
{
    public class BaoCaoTienDoController : Controller
    {
        private readonly QuanLyDeTaiNCKHEntities db = new QuanLyDeTaiNCKHEntities();

        private bool CoQuyenQuanLy()
        {
            var vt = Session["VaiTro"]?.ToString();
            return vt == "NhanVienKhoa" || vt == "LanhDaoKhoa";
        }

        public ActionResult Index()
        {
            return View(db.BaoCaoTienDoes.OrderByDescending(b => b.NgayNop).ToList());
        }

        public ActionResult Create()
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            ViewBag.DeTais = db.DeTais.OrderBy(d => d.TenDeTai).ToList();
            ViewBag.GiangViens = db.GiangViens.OrderBy(g => g.HoTen).ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BaoCaoTienDo model)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            ViewBag.DeTais = db.DeTais.OrderBy(d => d.TenDeTai).ToList();
            ViewBag.GiangViens = db.GiangViens.OrderBy(g => g.HoTen).ToList();
            if (string.IsNullOrWhiteSpace(model.MaDeTai) || string.IsNullOrWhiteSpace(model.KyBaoCao) || string.IsNullOrWhiteSpace(model.NoiDungBaoCao))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin.";
                return View(model);
            }
            db.BaoCaoTienDoes.Add(new BaoCaoTienDo
            {
                MaDeTai = model.MaDeTai,
                KyBaoCao = model.KyBaoCao,
                NoiDungBaoCao = model.NoiDungBaoCao,
                FileDinhKem = model.FileDinhKem,
                MaGVNhanXet = model.MaGVNhanXet,
                NhanXet = model.NhanXet,
                DiemTienDo = model.DiemTienDo,
                TrangThai = model.TrangThai ?? "DaNop",
                NgayNop = System.DateTime.Now
            });
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            ViewBag.DeTais = db.DeTais.OrderBy(d => d.TenDeTai).ToList();
            ViewBag.GiangViens = db.GiangViens.OrderBy(g => g.HoTen).ToList();
            var item = db.BaoCaoTienDoes.Find(id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(BaoCaoTienDo model)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            ViewBag.DeTais = db.DeTais.OrderBy(d => d.TenDeTai).ToList();
            ViewBag.GiangViens = db.GiangViens.OrderBy(g => g.HoTen).ToList();
            var item = db.BaoCaoTienDoes.Find(model.MaBaoCao);
            if (item == null) return HttpNotFound();
            item.MaDeTai = model.MaDeTai;
            item.KyBaoCao = model.KyBaoCao;
            item.NoiDungBaoCao = model.NoiDungBaoCao;
            item.FileDinhKem = model.FileDinhKem;
            item.MaGVNhanXet = model.MaGVNhanXet;
            item.NhanXet = model.NhanXet;
            item.DiemTienDo = model.DiemTienDo;
            item.TrangThai = model.TrangThai;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            var item = db.BaoCaoTienDoes.Find(id);
            if (item == null) return HttpNotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (!CoQuyenQuanLy()) return RedirectToAction("Index");
            var item = db.BaoCaoTienDoes.Find(id);
            if (item == null) return HttpNotFound();
            db.BaoCaoTienDoes.Remove(item);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
