namespace CuoiKy_LTDT
{
    partial class fUI1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlBanDo = new System.Windows.Forms.Panel();
            this.gMapControl = new GMap.NET.WindowsForms.GMapControl();
            this.grpThongTinDiaDiem = new System.Windows.Forms.GroupBox();
            this.btnThemDiaDiem = new System.Windows.Forms.Button();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.grpLoaiDiaDiem = new System.Windows.Forms.GroupBox();
            this.radCuaHang = new System.Windows.Forms.RadioButton();
            this.radKho = new System.Windows.Forms.RadioButton();
            this.radKhachHang = new System.Windows.Forms.RadioButton();
            this.grpCheDoGiaoHang = new System.Windows.Forms.GroupBox();
            this.radCheDoTuCuaHang = new System.Windows.Forms.RadioButton();
            this.radCheDoTuKho = new System.Windows.Forms.RadioButton();
            this.grpDiemXuatPhat = new System.Windows.Forms.GroupBox();
            this.cboDiemXuatPhat = new System.Windows.Forms.ComboBox();
            this.grpDanhSach = new System.Windows.Forms.GroupBox();
            this.btnBatDau = new System.Windows.Forms.Button();
            this.btnXoaTatCa = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.lstDanhSach = new System.Windows.Forms.ListBox();
            this.pnlBanDo.SuspendLayout();
            this.grpThongTinDiaDiem.SuspendLayout();
            this.grpLoaiDiaDiem.SuspendLayout();
            this.grpCheDoGiaoHang.SuspendLayout();
            this.grpDiemXuatPhat.SuspendLayout();
            this.grpDanhSach.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBanDo
            // 
            this.pnlBanDo.Controls.Add(this.gMapControl);
            this.pnlBanDo.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlBanDo.Location = new System.Drawing.Point(752, 0);
            this.pnlBanDo.Name = "pnlBanDo";
            this.pnlBanDo.Size = new System.Drawing.Size(542, 672);
            this.pnlBanDo.TabIndex = 0;
            // 
            // gMapControl
            // 
            this.gMapControl.Bearing = 0F;
            this.gMapControl.CanDragMap = true;
            this.gMapControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gMapControl.EmptyTileColor = System.Drawing.Color.Navy;
            this.gMapControl.GrayScaleMode = false;
            this.gMapControl.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            this.gMapControl.LevelsKeepInMemory = 5;
            this.gMapControl.Location = new System.Drawing.Point(0, 0);
            this.gMapControl.MarkersEnabled = true;
            this.gMapControl.MaxZoom = 2;
            this.gMapControl.MinZoom = 2;
            this.gMapControl.MouseWheelZoomEnabled = true;
            this.gMapControl.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            this.gMapControl.Name = "gMapControl";
            this.gMapControl.NegativeMode = false;
            this.gMapControl.PolygonsEnabled = true;
            this.gMapControl.RetryLoadTile = 0;
            this.gMapControl.RoutesEnabled = true;
            this.gMapControl.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            this.gMapControl.SelectedAreaFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(225)))));
            this.gMapControl.ShowTileGridLines = false;
            this.gMapControl.Size = new System.Drawing.Size(542, 672);
            this.gMapControl.TabIndex = 0;
            this.gMapControl.Zoom = 0D;
            // 
            // grpThongTinDiaDiem
            // 
            this.grpThongTinDiaDiem.Controls.Add(this.btnThemDiaDiem);
            this.grpThongTinDiaDiem.Controls.Add(this.txtDiaChi);
            this.grpThongTinDiaDiem.Controls.Add(this.label1);
            this.grpThongTinDiaDiem.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpThongTinDiaDiem.Location = new System.Drawing.Point(0, 0);
            this.grpThongTinDiaDiem.Name = "grpThongTinDiaDiem";
            this.grpThongTinDiaDiem.Size = new System.Drawing.Size(752, 80);
            this.grpThongTinDiaDiem.TabIndex = 1;
            this.grpThongTinDiaDiem.TabStop = false;
            this.grpThongTinDiaDiem.Text = "1. Thông tin địa điểm";
            // 
            // btnThemDiaDiem
            // 
            this.btnThemDiaDiem.Location = new System.Drawing.Point(220, 43);
            this.btnThemDiaDiem.Name = "btnThemDiaDiem";
            this.btnThemDiaDiem.Size = new System.Drawing.Size(75, 28);
            this.btnThemDiaDiem.TabIndex = 2;
            this.btnThemDiaDiem.Text = "Thêm";
            this.btnThemDiaDiem.UseVisualStyleBackColor = true;
            this.btnThemDiaDiem.Click += new System.EventHandler(this.btnThemDiaDiem_Click);
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Location = new System.Drawing.Point(10, 45);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(200, 26);
            this.txtDiaChi.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nhập địa chỉ";
            // 
            // grpLoaiDiaDiem
            // 
            this.grpLoaiDiaDiem.Controls.Add(this.radCuaHang);
            this.grpLoaiDiaDiem.Controls.Add(this.radKho);
            this.grpLoaiDiaDiem.Controls.Add(this.radKhachHang);
            this.grpLoaiDiaDiem.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpLoaiDiaDiem.Location = new System.Drawing.Point(0, 80);
            this.grpLoaiDiaDiem.Name = "grpLoaiDiaDiem";
            this.grpLoaiDiaDiem.Size = new System.Drawing.Size(752, 60);
            this.grpLoaiDiaDiem.TabIndex = 2;
            this.grpLoaiDiaDiem.TabStop = false;
            this.grpLoaiDiaDiem.Text = "2. Loại địa điểm";
            // 
            // radCuaHang
            // 
            this.radCuaHang.AutoSize = true;
            this.radCuaHang.Location = new System.Drawing.Point(243, 30);
            this.radCuaHang.Name = "radCuaHang";
            this.radCuaHang.Size = new System.Drawing.Size(103, 24);
            this.radCuaHang.TabIndex = 2;
            this.radCuaHang.Text = "Cửa hàng";
            this.radCuaHang.UseVisualStyleBackColor = true;
            // 
            // radKho
            // 
            this.radKho.AutoSize = true;
            this.radKho.Location = new System.Drawing.Point(135, 30);
            this.radKho.Name = "radKho";
            this.radKho.Size = new System.Drawing.Size(102, 24);
            this.radKho.TabIndex = 1;
            this.radKho.Text = "Kho hàng";
            this.radKho.UseVisualStyleBackColor = true;
            // 
            // radKhachHang
            // 
            this.radKhachHang.AutoSize = true;
            this.radKhachHang.Checked = true;
            this.radKhachHang.Location = new System.Drawing.Point(10, 30);
            this.radKhachHang.Name = "radKhachHang";
            this.radKhachHang.Size = new System.Drawing.Size(119, 24);
            this.radKhachHang.TabIndex = 0;
            this.radKhachHang.TabStop = true;
            this.radKhachHang.Text = "Khách hàng";
            this.radKhachHang.UseVisualStyleBackColor = true;
            // 
            // grpCheDoGiaoHang
            // 
            this.grpCheDoGiaoHang.Controls.Add(this.radCheDoTuCuaHang);
            this.grpCheDoGiaoHang.Controls.Add(this.radCheDoTuKho);
            this.grpCheDoGiaoHang.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpCheDoGiaoHang.Location = new System.Drawing.Point(0, 140);
            this.grpCheDoGiaoHang.Name = "grpCheDoGiaoHang";
            this.grpCheDoGiaoHang.Size = new System.Drawing.Size(752, 60);
            this.grpCheDoGiaoHang.TabIndex = 3;
            this.grpCheDoGiaoHang.TabStop = false;
            this.grpCheDoGiaoHang.Text = "3. Chế độ giao hàng";
            // 
            // radCheDoTuCuaHang
            // 
            this.radCheDoTuCuaHang.AutoSize = true;
            this.radCheDoTuCuaHang.Location = new System.Drawing.Point(135, 30);
            this.radCheDoTuCuaHang.Name = "radCheDoTuCuaHang";
            this.radCheDoTuCuaHang.Size = new System.Drawing.Size(150, 24);
            this.radCheDoTuCuaHang.TabIndex = 1;
            this.radCheDoTuCuaHang.Text = "Lấy từ Cửa hàng";
            this.radCheDoTuCuaHang.UseVisualStyleBackColor = true;
            // 
            // radCheDoTuKho
            // 
            this.radCheDoTuKho.AutoSize = true;
            this.radCheDoTuKho.Checked = true;
            this.radCheDoTuKho.Location = new System.Drawing.Point(10, 30);
            this.radCheDoTuKho.Name = "radCheDoTuKho";
            this.radCheDoTuKho.Size = new System.Drawing.Size(109, 24);
            this.radCheDoTuKho.TabIndex = 0;
            this.radCheDoTuKho.TabStop = true;
            this.radCheDoTuKho.Text = "Lấy từ Kho";
            this.radCheDoTuKho.UseVisualStyleBackColor = true;
            // 
            // grpDiemXuatPhat
            // 
            this.grpDiemXuatPhat.Controls.Add(this.cboDiemXuatPhat);
            this.grpDiemXuatPhat.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpDiemXuatPhat.Location = new System.Drawing.Point(0, 200);
            this.grpDiemXuatPhat.Name = "grpDiemXuatPhat";
            this.grpDiemXuatPhat.Size = new System.Drawing.Size(752, 60);
            this.grpDiemXuatPhat.TabIndex = 4;
            this.grpDiemXuatPhat.TabStop = false;
            this.grpDiemXuatPhat.Text = "4. Chọn điểm xuất phát";
            // 
            // cboDiemXuatPhat
            // 
            this.cboDiemXuatPhat.Dock = System.Windows.Forms.DockStyle.Top;
            this.cboDiemXuatPhat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDiemXuatPhat.FormattingEnabled = true;
            this.cboDiemXuatPhat.Location = new System.Drawing.Point(3, 22);
            this.cboDiemXuatPhat.Name = "cboDiemXuatPhat";
            this.cboDiemXuatPhat.Size = new System.Drawing.Size(746, 28);
            this.cboDiemXuatPhat.TabIndex = 0;
            this.cboDiemXuatPhat.SelectedIndexChanged += new System.EventHandler(this.cboDiemXuatPhat_SelectedIndexChanged);
            // 
            // grpDanhSach
            // 
            this.grpDanhSach.Controls.Add(this.btnBatDau);
            this.grpDanhSach.Controls.Add(this.btnXoaTatCa);
            this.grpDanhSach.Controls.Add(this.btnXoa);
            this.grpDanhSach.Controls.Add(this.lstDanhSach);
            this.grpDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDanhSach.Location = new System.Drawing.Point(0, 260);
            this.grpDanhSach.Name = "grpDanhSach";
            this.grpDanhSach.Size = new System.Drawing.Size(752, 412);
            this.grpDanhSach.TabIndex = 5;
            this.grpDanhSach.TabStop = false;
            this.grpDanhSach.Text = "5. Danh sách lộ trình";
            // 
            // btnBatDau
            // 
            this.btnBatDau.Location = new System.Drawing.Point(489, 224);
            this.btnBatDau.Name = "btnBatDau";
            this.btnBatDau.Size = new System.Drawing.Size(257, 42);
            this.btnBatDau.TabIndex = 3;
            this.btnBatDau.Text = "BẮT ĐẦU GIAO HÀNG";
            this.btnBatDau.UseVisualStyleBackColor = true;
            this.btnBatDau.Click += new System.EventHandler(this.btnBatDau_Click);
            // 
            // btnXoaTatCa
            // 
            this.btnXoaTatCa.Location = new System.Drawing.Point(141, 224);
            this.btnXoaTatCa.Name = "btnXoaTatCa";
            this.btnXoaTatCa.Size = new System.Drawing.Size(163, 42);
            this.btnXoaTatCa.TabIndex = 2;
            this.btnXoaTatCa.Text = "Xóa tất cả";
            this.btnXoaTatCa.UseVisualStyleBackColor = true;
            this.btnXoaTatCa.Click += new System.EventHandler(this.btnXoaTatCa_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(6, 224);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(129, 42);
            this.btnXoa.TabIndex = 1;
            this.btnXoa.Text = "Xóa dòng chọn";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // lstDanhSach
            // 
            this.lstDanhSach.Dock = System.Windows.Forms.DockStyle.Top;
            this.lstDanhSach.FormattingEnabled = true;
            this.lstDanhSach.ItemHeight = 20;
            this.lstDanhSach.Location = new System.Drawing.Point(3, 22);
            this.lstDanhSach.Name = "lstDanhSach";
            this.lstDanhSach.Size = new System.Drawing.Size(746, 184);
            this.lstDanhSach.TabIndex = 0;
            // 
            // fUI1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1294, 672);
            this.Controls.Add(this.grpDanhSach);
            this.Controls.Add(this.grpDiemXuatPhat);
            this.Controls.Add(this.grpCheDoGiaoHang);
            this.Controls.Add(this.grpLoaiDiaDiem);
            this.Controls.Add(this.grpThongTinDiaDiem);
            this.Controls.Add(this.pnlBanDo);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "fUI1";
            this.Text = "Hệ thống Tối ưu Giao hàng";
            this.Load += new System.EventHandler(this.fUI1_Load);
            this.pnlBanDo.ResumeLayout(false);
            this.grpThongTinDiaDiem.ResumeLayout(false);
            this.grpThongTinDiaDiem.PerformLayout();
            this.grpLoaiDiaDiem.ResumeLayout(false);
            this.grpLoaiDiaDiem.PerformLayout();
            this.grpCheDoGiaoHang.ResumeLayout(false);
            this.grpCheDoGiaoHang.PerformLayout();
            this.grpDiemXuatPhat.ResumeLayout(false);
            this.grpDanhSach.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBanDo;
        private GMap.NET.WindowsForms.GMapControl gMapControl;
        private System.Windows.Forms.GroupBox grpThongTinDiaDiem;
        private System.Windows.Forms.Button btnThemDiaDiem;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpLoaiDiaDiem;
        private System.Windows.Forms.RadioButton radCuaHang;
        private System.Windows.Forms.RadioButton radKho;
        private System.Windows.Forms.RadioButton radKhachHang;
        private System.Windows.Forms.GroupBox grpCheDoGiaoHang;
        private System.Windows.Forms.RadioButton radCheDoTuCuaHang;
        private System.Windows.Forms.RadioButton radCheDoTuKho;
        private System.Windows.Forms.GroupBox grpDiemXuatPhat;
        private System.Windows.Forms.ComboBox cboDiemXuatPhat;
        private System.Windows.Forms.GroupBox grpDanhSach;
        private System.Windows.Forms.ListBox lstDanhSach;
        private System.Windows.Forms.Button btnBatDau;
        private System.Windows.Forms.Button btnXoaTatCa;
        private System.Windows.Forms.Button btnXoa;
    }
}

