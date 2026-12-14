namespace Bai1_HeThongQLSV_MDI
{
    partial class FormChinh
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormChinh));
            menuStripChinh = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuMoKhoaHoc = new ToolStripMenuItem();
            mnuMoSinhVien = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuCuaSo = new ToolStripMenuItem();
            mnuSapXepTang = new ToolStripMenuItem();
            mnuSapXepNgang = new ToolStripMenuItem();
            mnuSapXepDoc = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            mnuDongTatCa = new ToolStripMenuItem();
            menuStripChinh.SuspendLayout();
            SuspendLayout();
            // 
            // menuStripChinh
            // 
            menuStripChinh.ImageScalingSize = new Size(20, 20);
            menuStripChinh.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuCuaSo });
            menuStripChinh.Location = new Point(0, 0);
            menuStripChinh.MdiWindowListItem = mnuCuaSo;
            menuStripChinh.Name = "menuStripChinh";
            menuStripChinh.Size = new Size(1100, 28);
            menuStripChinh.TabIndex = 0;
            // 
            // mnuHeThong
            // 
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuMoKhoaHoc, mnuMoSinhVien, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(85, 24);
            mnuHeThong.Text = "Hệ thống";
            // 
            // mnuMoKhoaHoc
            // 
            mnuMoKhoaHoc.Image = (Image)resources.GetObject("mnuMoKhoaHoc.Image");
            mnuMoKhoaHoc.Name = "mnuMoKhoaHoc";
            mnuMoKhoaHoc.Size = new Size(224, 26);
            mnuMoKhoaHoc.Text = "Quản lý Khóa học";
            // 
            // mnuMoSinhVien
            // 
            mnuMoSinhVien.Image = (Image)resources.GetObject("mnuMoSinhVien.Image");
            mnuMoSinhVien.Name = "mnuMoSinhVien";
            mnuMoSinhVien.Size = new Size(224, 26);
            mnuMoSinhVien.Text = "Quản lý Sinh viên";
            // 
            // mnuThoat
            // 
            mnuThoat.Image = (Image)resources.GetObject("mnuThoat.Image");
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(224, 26);
            mnuThoat.Text = "Thoát";
            // 
            // mnuCuaSo
            // 
            mnuCuaSo.DropDownItems.AddRange(new ToolStripItem[] { mnuSapXepTang, mnuSapXepNgang, mnuSapXepDoc, toolStripSeparator1, mnuDongTatCa });
            mnuCuaSo.Name = "mnuCuaSo";
            mnuCuaSo.Size = new Size(68, 24);
            mnuCuaSo.Text = "Cửa sổ";
            // 
            // mnuSapXepTang
            // 
            mnuSapXepTang.Name = "mnuSapXepTang";
            mnuSapXepTang.Size = new Size(224, 26);
            mnuSapXepTang.Text = "Sắp xếp tầng";
            // 
            // mnuSapXepNgang
            // 
            mnuSapXepNgang.Name = "mnuSapXepNgang";
            mnuSapXepNgang.Size = new Size(224, 26);
            mnuSapXepNgang.Text = "Sắp xếp ngang";
            // 
            // mnuSapXepDoc
            // 
            mnuSapXepDoc.Name = "mnuSapXepDoc";
            mnuSapXepDoc.Size = new Size(224, 26);
            mnuSapXepDoc.Text = "Sắp xếp dọc";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(221, 6);
            // 
            // mnuDongTatCa
            // 
            mnuDongTatCa.Name = "mnuDongTatCa";
            mnuDongTatCa.Size = new Size(224, 26);
            mnuDongTatCa.Text = "Đóng tất cả";
            // 
            // FormChinh
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 700);
            Controls.Add(menuStripChinh);
            IsMdiContainer = true;
            MainMenuStrip = menuStripChinh;
            Name = "FormChinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ Thống Quản Lý - HUTECH";
            WindowState = FormWindowState.Maximized;
            Load += FormChinh_Load;
            menuStripChinh.ResumeLayout(false);
            menuStripChinh.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStripChinh;
        private System.Windows.Forms.ToolStripMenuItem mnuHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnuMoSinhVien;
        private System.Windows.Forms.ToolStripMenuItem mnuMoKhoaHoc;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.ToolStripMenuItem mnuCuaSo;
        private System.Windows.Forms.ToolStripMenuItem mnuSapXepTang;
        private System.Windows.Forms.ToolStripMenuItem mnuSapXepNgang;
        private System.Windows.Forms.ToolStripMenuItem mnuSapXepDoc;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuDongTatCa;
    }
}
