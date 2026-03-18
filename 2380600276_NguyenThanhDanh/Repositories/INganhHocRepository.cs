using _2380600276_NguyenThanhDanh.Models;

namespace _2380600276_NguyenThanhDanh.Repositories
{
    public interface INganhHocRepository
    {
        Task<IEnumerable<NganhHoc>> GetAllAsync();
        Task<NganhHoc> GetByIdAsync(string id);
        Task AddAsync(NganhHoc nganhHoc);
        Task UpdateAsync(NganhHoc nganhHoc);
        Task DeleteAsync(string id);
    }
}
