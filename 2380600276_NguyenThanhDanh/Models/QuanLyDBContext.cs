using Microsoft.EntityFrameworkCore;

namespace _2380600276_NguyenThanhDanh.Models
{
    public class QuanLyDBContext : DbContext
    {
        public QuanLyDBContext(DbContextOptions<QuanLyDBContext> options) : base(options) { }

        public DbSet<NganhHoc> NganhHocs { get; set; }
        public DbSet<SinhVien> SinhViens { get; set; }
        public DbSet<HocPhan> HocPhans { get; set; }
        public DbSet<DangKy> DangKys { get; set; }
        public DbSet<ChiTietDangKy> ChiTietDangKys { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {   
            modelBuilder.Entity<ChiTietDangKy>()
                .HasKey(c => new { c.MaDK, c.MaHP });
        }
    }
}