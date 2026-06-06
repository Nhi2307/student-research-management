using QuanLy_DeTaiNCKH.Models;
using System.Linq;
using System.Web.Mvc;

namespace QuanLyDeTaiNCKH.Controllers
{
    public class SinhVienController : Controller
    {
        private QuanLyDeTaiNCKHEntities db =
            new QuanLyDeTaiNCKHEntities();

        public ActionResult Index()
        {
            var ds = db.SinhViens
                .OrderByDescending(s => s.NgayTao)
                .ToList();
            return View(ds);
        }
    }
}
