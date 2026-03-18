using System.ComponentModel.DataAnnotations;

namespace _2380600276_NguyenThanhDanh.Models
{
    public class NganhHoc
    {
        [Key]
        [StringLength(4)]
        public string MaNganh { get; set; }

        [StringLength(30)]
        public string TenNganh { get; set; }

        public virtual ICollection<SinhVien> SinhViens { get; set; }
    }
}
