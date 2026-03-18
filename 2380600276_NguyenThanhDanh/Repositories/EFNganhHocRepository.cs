using _2380600276_NguyenThanhDanh.Models;
using Microsoft.EntityFrameworkCore;

namespace _2380600276_NguyenThanhDanh.Repositories
{
    public class EFNganhHocRepository : INganhHocRepository
    {
        private readonly QuanLyDBContext _context;

        public EFNganhHocRepository(QuanLyDBContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<NganhHoc>> GetAllAsync()
        {
            return await _context.NganhHocs.ToListAsync();
        }

        public async Task<NganhHoc> GetByIdAsync(string id)
        {
            return await _context.NganhHocs.FindAsync(id);
        }

        public async Task AddAsync(NganhHoc nganhHoc)
        {
            _context.NganhHocs.Add(nganhHoc);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(NganhHoc nganhHoc)
        {
            _context.Entry(nganhHoc).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string id)
        {
            var nganh = await _context.NganhHocs.FindAsync(id);
            if (nganh != null)
            {
                _context.NganhHocs.Remove(nganh);
                await _context.SaveChangesAsync();
            }
        }
    }
}
