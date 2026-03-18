using _2380600276_NguyenThanhDanh.Models;

namespace _2380600276_NguyenThanhDanh.Repositories
{
    public interface ISinhVienRepository
    {
        Task<IEnumerable<SinhVien>> GetAllAsync();
        Task<SinhVien> GetByIdAsync(string id);
        Task AddAsync(SinhVien sinhVien);
        Task UpdateAsync(SinhVien sinhVien);
        Task DeleteAsync(string id);
    }
}
