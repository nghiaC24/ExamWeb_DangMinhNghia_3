using Microsoft.EntityFrameworkCore;
using ExamWeb_DangMinhNghia.Models;

namespace ExamWeb_DangMinhNghia.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<DiaNhac> DiaNhacs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DiaNhac>().HasData(
                new DiaNhac { Id = 1, TuaCD = "CD Nỗi buồn gác trọ", NgheSi = "Duy Khánh", TrongNuoc = true, GiaBan = 105000, SoLuong = 20 },
                new DiaNhac { Id = 2, TuaCD = "CD Bài tình ca đêm", NgheSi = "Lệ Quyên", TrongNuoc = true, GiaBan = 250000, SoLuong = 15 },
                new DiaNhac { Id = 3, TuaCD = "CD BABYMONSTER", NgheSi = "BABYMONSTER", TrongNuoc = false, GiaBan = 230000, SoLuong = 10 },
                new DiaNhac { Id = 4, TuaCD = "CD Chuyện chúng mình", NgheSi = "Hương Lan", TrongNuoc = true, GiaBan = 150000, SoLuong = 30 },
                new DiaNhac { Id = 5, TuaCD = "CD Today's US-UK Hit", NgheSi = "Nhiều ca sĩ", TrongNuoc = false, GiaBan = 27000, SoLuong = 10 }
            );
        }
    }
}