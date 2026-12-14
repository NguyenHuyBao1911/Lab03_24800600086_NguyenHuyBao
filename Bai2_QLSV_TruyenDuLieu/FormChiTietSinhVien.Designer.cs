namespace Bai2_QLSV_TruyenDuLieu
{
    partial class FormChiTietSinhVien
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblMa = new System.Windows.Forms.Label();
            txtMaSV = new System.Windows.Forms.TextBox();
            lblTen = new System.Windows.Forms.Label();
            txtHoTen = new System.Windows.Forms.TextBox();
            lblNgay = new System.Windows.Forms.Label();
            dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            lblGT = new System.Windows.Forms.Label();
            radNam = new System.Windows.Forms.RadioButton();
            radNu = new System.Windows.Forms.RadioButton();
            lblKhoa = new System.Windows.Forms.Label();
            cboKhoa = new System.Windows.Forms.ComboBox();
            lblDiem = new System.Windows.Forms.Label();
            txtDiemTB = new System.Windows.Forms.TextBox();
            btnLuu = new System.Windows.Forms.Button();
            btnHuy = new System.Windows.Forms.Button();
            SuspendLayout();
            lblMa.Location = new System.Drawing.Point(30, 28);
            lblMa.Name = "lblMa";
            lblMa.Size = new System.Drawing.Size(100, 25);
            lblMa.TabIndex = 0;
            lblMa.Text = "Mã SV:";
            txtMaSV.Location = new System.Drawing.Point(140, 25);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new System.Drawing.Size(270, 27);
            txtMaSV.TabIndex = 1;
            lblTen.Location = new System.Drawing.Point(30, 73);
            lblTen.Name = "lblTen";
            lblTen.Size = new System.Drawing.Size(100, 25);
            lblTen.TabIndex = 2;
            lblTen.Text = "Họ và tên:";
            txtHoTen.Location = new System.Drawing.Point(140, 70);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new System.Drawing.Size(270, 27);
            txtHoTen.TabIndex = 3;
            lblNgay.Location = new System.Drawing.Point(30, 118);
            lblNgay.Name = "lblNgay";
            lblNgay.Size = new System.Drawing.Size(100, 25);
            lblNgay.TabIndex = 4;
            lblNgay.Text = "Ngày sinh:";
            dtpNgaySinh.Location = new System.Drawing.Point(140, 115);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new System.Drawing.Size(270, 27);
            dtpNgaySinh.TabIndex = 5;
            lblGT.Location = new System.Drawing.Point(30, 163);
            lblGT.Name = "lblGT";
            lblGT.Size = new System.Drawing.Size(100, 25);
            lblGT.TabIndex = 6;
            lblGT.Text = "Giới tính:";
            radNam.Location = new System.Drawing.Point(140, 160);
            radNam.Name = "radNam";
            radNam.Size = new System.Drawing.Size(70, 27);
            radNam.TabIndex = 7;
            radNam.Text = "Nam";
            radNu.Location = new System.Drawing.Point(225, 160);
            radNu.Name = "radNu";
            radNu.Size = new System.Drawing.Size(70, 27);
            radNu.TabIndex = 8;
            radNu.Text = "Nữ";
            lblKhoa.Location = new System.Drawing.Point(30, 208);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new System.Drawing.Size(100, 25);
            lblKhoa.TabIndex = 9;
            lblKhoa.Text = "Khoa:";
            cboKhoa.Location = new System.Drawing.Point(140, 205);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new System.Drawing.Size(270, 28);
            cboKhoa.TabIndex = 10;
            lblDiem.Location = new System.Drawing.Point(30, 253);
            lblDiem.Name = "lblDiem";
            lblDiem.Size = new System.Drawing.Size(100, 25);
            lblDiem.TabIndex = 11;
            lblDiem.Text = "Điểm TB:";
            txtDiemTB.Location = new System.Drawing.Point(140, 250);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new System.Drawing.Size(110, 27);
            txtDiemTB.TabIndex = 12;
            btnLuu.Location = new System.Drawing.Point(140, 305);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new System.Drawing.Size(120, 40);
            btnLuu.TabIndex = 13;
            btnLuu.Text = "✔ Lưu";
            btnLuu.BackColor = System.Drawing.Color.SeaGreen;
            btnLuu.ForeColor = System.Drawing.Color.White;
            btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLuu.UseVisualStyleBackColor = false;
            btnHuy.Location = new System.Drawing.Point(275, 305);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new System.Drawing.Size(120, 40);
            btnHuy.TabIndex = 14;
            btnHuy.Text = "✕ Hủy";
            btnHuy.BackColor = System.Drawing.Color.Gray;
            btnHuy.ForeColor = System.Drawing.Color.White;
            btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(440, 370);
            Controls.Add(lblMa);
            Controls.Add(txtMaSV);
            Controls.Add(lblTen);
            Controls.Add(txtHoTen);
            Controls.Add(lblNgay);
            Controls.Add(dtpNgaySinh);
            Controls.Add(lblGT);
            Controls.Add(radNam);
            Controls.Add(radNu);
            Controls.Add(lblKhoa);
            Controls.Add(cboKhoa);
            Controls.Add(lblDiem);
            Controls.Add(txtDiemTB);
            Controls.Add(btnLuu);
            Controls.Add(btnHuy);
            AcceptButton = btnLuu;
            CancelButton = btnHuy;
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Name = "FormChiTietSinhVien";
            Text = "Chi tiết sinh viên";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.TextBox txtMaSV;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblNgay;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label lblGT;
        private System.Windows.Forms.RadioButton radNam;
        private System.Windows.Forms.RadioButton radNu;
        private System.Windows.Forms.Label lblKhoa;
        private System.Windows.Forms.ComboBox cboKhoa;
        private System.Windows.Forms.Label lblDiem;
        private System.Windows.Forms.TextBox txtDiemTB;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
    }
}
