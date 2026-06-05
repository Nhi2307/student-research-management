using QuanLy_DeTaiNCKH.Models;
using System.Data.Entity;

namespace QuanLyDeTaiNCKH.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext()
            : base("DefaultConnection")
        {
        }

        public DbSet<SinhVien> SinhViens { get; set; }
        public DbSet<GiangVien> GiangViens { get; set; }
        public DbSet<DeTai> DeTais { get; set; }
        public DbSet<ThongBao> ThongBaos { get; set; }
    }
}