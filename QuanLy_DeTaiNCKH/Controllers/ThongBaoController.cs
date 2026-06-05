using QuanLy_DeTaiNCKH.Models;
using System.Linq;
using System.Web.Mvc;

namespace QuanLyDeTaiNCKH.Controllers
{
    public class ThongBaoController : Controller
    {
        private QuanLyDeTaiNCKHEntities db =
            new QuanLyDeTaiNCKHEntities();

        public ActionResult Index()
        {
            return View(db.ThongBaos.ToList());
        }
    }
}