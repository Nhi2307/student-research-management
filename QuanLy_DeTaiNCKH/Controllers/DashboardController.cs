using QuanLy_DeTaiNCKH.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace QuanLyDeTaiNCKH.Controllers
{
    public class DashboardController : Controller
    {
        private QuanLyDeTaiNCKHEntities db = new QuanLyDeTaiNCKHEntities();

        public ActionResult Index()
        {
            ViewBag.SoSinhVien = db.SinhViens.Count();
            ViewBag.SoGiangVien = db.GiangViens.Count();
            ViewBag.SoDeTai = db.DeTais.Count();
            ViewBag.SoThongBao = db.ThongBaos.Count();

            // Dùng List<ThongBao> thay vì dynamic để tránh lỗi khi Razor gọi .HasValue
            List<ThongBao> thongBaoMoi = db.ThongBaos
                .OrderByDescending(t => t.NgayGui)
                .Take(5)
                .ToList();

            ViewBag.ThongBaoMoi = thongBaoMoi;

            return View();
        }
    }
}