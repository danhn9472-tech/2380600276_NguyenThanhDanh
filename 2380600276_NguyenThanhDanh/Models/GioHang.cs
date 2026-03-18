using System;
using System.Collections.Generic;
using System.Linq;

namespace _2380600276_NguyenThanhDanh.Models
{
    public class GioHang
    {
        public string sMaHP { get; set; }
        public string sTenHP { get; set; }
        public int iSoTinChi { get; set; }

        // Constructor để khởi tạo đối tượng giỏ hàng từ mã học phần
        public GioHang(string MaHP, QuanLyDBContext db)
        {
            sMaHP = MaHP;
            HocPhan hp = db.HocPhans.Single(n => n.MaHP == sMaHP);
            sTenHP = hp.TenHP;
            iSoTinChi = (int)hp.SoTinChi;
        }
    }
}
