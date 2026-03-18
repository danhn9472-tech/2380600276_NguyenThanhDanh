using _2380600276_NguyenThanhDanh.Models;
using Microsoft.EntityFrameworkCore;

namespace _2380600276_NguyenThanhDanh.Repositories
{
    public class EFHocPhanRepository : IHocPhanRepository
    {
        private readonly QuanLyDBContext _context;

        public EFHocPhanRepository(QuanLyDBContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<HocPhan>> GetAllAsync()
        {
            return await _context.HocPhans.ToListAsync();
        }

        public async Task<HocPhan> GetByIdAsync(string id)
        {
            return await _context.HocPhans.FindAsync(id);
        }

        public async Task AddAsync(HocPhan hocPhan)
        {
            _context.HocPhans.Add(hocPhan);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(HocPhan hocPhan)
        {
            _context.HocPhans.Update(hocPhan);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string id)
        {
            var hp = await _context.HocPhans.FindAsync(id);
            if (hp != null)
            {
                _context.HocPhans.Remove(hp);
                await _context.SaveChangesAsync();
            }
        }
    }
}
