using QuanLy_DeTaiNCKH.Models;
using System.Linq;
using System.Web.Mvc;

namespace QuanLyDeTaiNCKH.Controllers
{
    public class GiangVienController : Controller
    {
        private QuanLyDeTaiNCKHEntities db =
            new QuanLyDeTaiNCKHEntities();

        public ActionResult Index()
        {
            return View(db.GiangViens
                .OrderByDescending(g => g.NgayTao)
                .ToList());
        }
    }
}
