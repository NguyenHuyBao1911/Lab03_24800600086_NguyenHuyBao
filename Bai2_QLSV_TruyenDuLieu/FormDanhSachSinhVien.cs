using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Bai2_QLSV_TruyenDuLieu
{
    public partial class FormDanhSachSinhVien : Form
    {
        private readonly List<SinhVien> ds = new List<SinhVien>
        {
            new SinhVien { MaSV = "SV001", HoTen = "Nguyễn Văn An", NgaySinh = new DateTime(2003, 5, 12),
                           LaNam = true, Khoa = "Công nghệ thông tin", DiemTB = 8.2 },
            new SinhVien { MaSV = "SV002", HoTen = "Trần Thị Bích", NgaySinh = new DateTime(2003, 8, 20),
                           LaNam = false, Khoa = "Quản trị kinh doanh", DiemTB = 7.5 },
            new SinhVien { MaSV = "SV003", HoTen = "Lê Văn Cường", NgaySinh = new DateTime(2004, 1, 15),
                           LaNam = true, Khoa = "Kỹ thuật Công trình", DiemTB = null }
        };

        public FormDanhSachSinhVien()
        {
            InitializeComponent();
            CauHinhBang();

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;

            HienThi();
            Shown += (s, e) => dgvSinhVien.ClearSelection();
        }

        private void CauHinhBang()
        {
            dgvSinhVien.Columns.Add("MaSV", "Mã SV");
            dgvSinhVien.Columns.Add("HoTen", "Họ và Tên");
            dgvSinhVien.Columns.Add("NgaySinh", "Ngày sinh");
            dgvSinhVien.Columns.Add("GioiTinh", "Giới tính");
            dgvSinhVien.Columns.Add("Khoa", "Khoa");
            dgvSinhVien.Columns.Add("DiemTB", "Điểm TB");

            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.BackgroundColor = Color.White;
            dgvSinhVien.EnableHeadersVisualStyles = false;
            dgvSinhVien.ColumnHeadersDefaultCellStyle.BackColor = Color.DodgerBlue;
            dgvSinhVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        }

        private void HienThi()
        {
            dgvSinhVien.Rows.Clear();
            foreach (var sv in ds)
            {
                dgvSinhVien.Rows.Add(sv.MaSV, sv.HoTen, sv.NgaySinh.ToString("dd/MM/yyyy"),
                    sv.LaNam ? "Nam" : "Nữ", sv.Khoa,
                    sv.DiemTB?.ToString("0.0#") ?? "Chưa có");
            }
            lblTong.Text = $"Tổng số sinh viên: {ds.Count}";
            dgvSinhVien.ClearSelection();
        }

        // Vị trí sinh viên đang chọn trong ds; -1 nếu chưa chọn
        private int ViTriDangChon() =>
            dgvSinhVien.SelectedRows.Count == 0 ? -1 : dgvSinhVien.SelectedRows[0].Index;

        private List<string> DanhSachMa() => ds.Select(x => x.MaSV).ToList();

        private void btnThem_Click(object? sender, EventArgs e)
        {
            using var f = new FormChiTietSinhVien(null, DanhSachMa());
            if (f.ShowDialog(this) == DialogResult.OK && f.KetQua != null)
            {
                ds.Add(f.KetQua);
                HienThi();
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            int i = ViTriDangChon();
            if (i < 0) { ChuaChon("sửa"); return; }

            using var f = new FormChiTietSinhVien(ds[i], DanhSachMa());
            if (f.ShowDialog(this) == DialogResult.OK && f.KetQua != null)
            {
                ds[i] = f.KetQua;
                HienThi();
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            int i = ViTriDangChon();
            if (i < 0) { ChuaChon("xóa"); return; }

            if (MessageBox.Show($"Bạn có chắc muốn xóa sinh viên {ds[i].HoTen}?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ds.RemoveAt(i);
                HienThi();
            }
        }

        private void ChuaChon(string hanhDong) =>
            MessageBox.Show($"Vui lòng chọn một sinh viên để {hanhDong}!", "Cảnh báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
