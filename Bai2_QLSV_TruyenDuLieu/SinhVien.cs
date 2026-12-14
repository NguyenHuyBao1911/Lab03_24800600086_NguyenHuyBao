using System;

namespace Bai2_QLSV_TruyenDuLieu
{
    public class SinhVien
    {
        public string MaSV { get; set; } = "";
        public string HoTen { get; set; } = "";
        public DateTime NgaySinh { get; set; }
        public bool LaNam { get; set; }
        public string Khoa { get; set; } = "";
        public double? DiemTB { get; set; }
    }
}
