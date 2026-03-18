using _2380600276_NguyenThanhDanh.Models;
using Microsoft.EntityFrameworkCore;

namespace _2380600276_NguyenThanhDanh.Repositories
{
    public class EFSinhVienRepository : ISinhVienRepository
    {
        private readonly QuanLyDBContext _context;

        public EFSinhVienRepository(QuanLyDBContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SinhVien>> GetAllAsync()
        {
            // Include thông tin về Ngành Học
            return await _context.SinhViens
                .Include(s => s.NganhHoc)
                .ToListAsync();
        }

        public async Task<SinhVien> GetByIdAsync(string id)
        {
            return await _context.SinhViens
                .Include(s => s.NganhHoc)
                .FirstOrDefaultAsync(s => s.MaSV == id);
        }

        public async Task AddAsync(SinhVien sinhVien)
        {
            _context.SinhViens.Add(sinhVien);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(SinhVien sinhVien)
        {
            _context.SinhViens.Update(sinhVien);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string id)
        {
            var sv = await _context.SinhViens.FindAsync(id);
            if (sv != null)
            {
                _context.SinhViens.Remove(sv);
                await _context.SaveChangesAsync();
            }
        }
    }
}
