using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Bai2_QLSV_TruyenDuLieu
{
    public partial class FormChiTietSinhVien : Form
    {
        private readonly List<string> danhSachMaSVHienCo;
        private readonly bool dangSua;

        // Trả kết quả về Form cha
        public SinhVien? KetQua { get; private set; }

        // Nhận dữ liệu qua Constructor: sv = null là Thêm, khác null là Sửa
        public FormChiTietSinhVien(SinhVien? sv, List<string> danhSachMaSVHienCo)
        {
            InitializeComponent();
            this.danhSachMaSVHienCo = danhSachMaSVHienCo;
            dangSua = sv != null;

            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.Items.AddRange(new object[]
                { "Công nghệ thông tin", "Quản trị kinh doanh", "Kỹ thuật Công trình" });
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";

            if (sv == null)
            {
                Text = "Thêm sinh viên mới";
                radNam.Checked = true;
                cboKhoa.SelectedIndex = 0;
            }
            else
            {
                Text = "Sửa thông tin sinh viên";
                txtMaSV.Text = sv.MaSV;
                txtMaSV.Enabled = false;   // không cho sửa mã
                txtHoTen.Text = sv.HoTen;
                dtpNgaySinh.Value = sv.NgaySinh;
                radNam.Checked = sv.LaNam;
                radNu.Checked = !sv.LaNam;
                cboKhoa.SelectedItem = sv.Khoa;
                txtDiemTB.Text = sv.DiemTB?.ToString("0.0#") ?? "";
            }

            btnLuu.Click += btnLuu_Click;
        }

        private void btnLuu_Click(object? sender, EventArgs e)
        {
            string ma = txtMaSV.Text.Trim();
            string ten = txtHoTen.Text.Trim();

            if (ma == "") { BaoLoi("Mã SV không được để trống!", txtMaSV); return; }
            if (ten == "") { BaoLoi("Họ tên không được để trống!", txtHoTen); return; }

            if (!dangSua && danhSachMaSVHienCo.Any(x => x.Equals(ma, StringComparison.OrdinalIgnoreCase)))
            {
                BaoLoi("Mã SV đã tồn tại!", txtMaSV);
                return;
            }

            double? diem = null;
            string diemNhap = txtDiemTB.Text.Trim().Replace(',', '.');
            if (diemNhap != "")
            {
                if (!double.TryParse(diemNhap, NumberStyles.AllowDecimalPoint,
                        CultureInfo.InvariantCulture, out double d) || d > 10)
                {
                    BaoLoi("Điểm TB phải là số trong khoảng 0 - 10!", txtDiemTB);
                    return;
                }
                diem = d;
            }

            KetQua = new SinhVien
            {
                MaSV = ma,
                HoTen = ten,
                NgaySinh = dtpNgaySinh.Value.Date,
                LaNam = radNam.Checked,
                Khoa = cboKhoa.Text,
                DiemTB = diem
            };
            DialogResult = DialogResult.OK;   // tự đóng form
        }

        private void BaoLoi(string noiDung, Control oNhap)
        {
            MessageBox.Show(noiDung, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            oNhap.Focus();
        }
    }
}
