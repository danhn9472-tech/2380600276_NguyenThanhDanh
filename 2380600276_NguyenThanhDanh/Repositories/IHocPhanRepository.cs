using _2380600276_NguyenThanhDanh.Models;

namespace _2380600276_NguyenThanhDanh.Repositories
{
    public interface IHocPhanRepository
    {
        Task<IEnumerable<HocPhan>> GetAllAsync();
        Task<HocPhan> GetByIdAsync(string id);
        Task AddAsync(HocPhan hocPhan);
        Task UpdateAsync(HocPhan hocPhan);
        Task DeleteAsync(string id);
    }
}
