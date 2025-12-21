namespace CuoiKy_LTDT
{
    partial class fMenu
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnGioiThieu = new System.Windows.Forms.Button();
            this.btnLyThuyet = new System.Windows.Forms.Button();
            this.btnHuongDan = new System.Windows.Forms.Button();
            this.btnBatDau = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel1.Controls.Add(this.btnBatDau);
            this.panel1.Controls.Add(this.btnHuongDan);
            this.panel1.Controls.Add(this.btnLyThuyet);
            this.panel1.Controls.Add(this.btnGioiThieu);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 450);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Orange;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(56, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(701, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "TỐI ƯU HÓA LỘ TRÌNH GIAO HÀNG CHO SHIPER";
            // 
            // btnGioiThieu
            // 
            this.btnGioiThieu.BackColor = System.Drawing.Color.Cyan;
            this.btnGioiThieu.Location = new System.Drawing.Point(219, 96);
            this.btnGioiThieu.Name = "btnGioiThieu";
            this.btnGioiThieu.Size = new System.Drawing.Size(353, 77);
            this.btnGioiThieu.TabIndex = 1;
            this.btnGioiThieu.Text = "Giới thiệu";
            this.btnGioiThieu.UseVisualStyleBackColor = false;
            this.btnGioiThieu.Click += new System.EventHandler(this.btnGioiThieu_Click);
            // 
            // btnLyThuyet
            // 
            this.btnLyThuyet.BackColor = System.Drawing.Color.Aqua;
            this.btnLyThuyet.Location = new System.Drawing.Point(219, 262);
            this.btnLyThuyet.Name = "btnLyThuyet";
            this.btnLyThuyet.Size = new System.Drawing.Size(353, 77);
            this.btnLyThuyet.TabIndex = 2;
            this.btnLyThuyet.Text = "Cơ sở lý thuyết";
            this.btnLyThuyet.UseVisualStyleBackColor = false;
            this.btnLyThuyet.Click += new System.EventHandler(this.btnLyThuyet_Click);
            // 
            // btnHuongDan
            // 
            this.btnHuongDan.BackColor = System.Drawing.Color.Aqua;
            this.btnHuongDan.Location = new System.Drawing.Point(219, 179);
            this.btnHuongDan.Name = "btnHuongDan";
            this.btnHuongDan.Size = new System.Drawing.Size(353, 77);
            this.btnHuongDan.TabIndex = 3;
            this.btnHuongDan.Text = "Hướng dẫn";
            this.btnHuongDan.UseVisualStyleBackColor = false;
            this.btnHuongDan.Click += new System.EventHandler(this.btnHuongDan_Click);
            // 
            // btnBatDau
            // 
            this.btnBatDau.BackColor = System.Drawing.Color.Aqua;
            this.btnBatDau.Location = new System.Drawing.Point(219, 345);
            this.btnBatDau.Name = "btnBatDau";
            this.btnBatDau.Size = new System.Drawing.Size(353, 77);
            this.btnBatDau.TabIndex = 4;
            this.btnBatDau.Text = "Bắt đầu";
            this.btnBatDau.UseVisualStyleBackColor = false;
            this.btnBatDau.Click += new System.EventHandler(this.btnBatDau_Click);
            // 
            // fMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel1);
            this.Name = "fMenu";
            this.Text = "fMenu";
            this.Load += new System.EventHandler(this.fMenu_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnBatDau;
        private System.Windows.Forms.Button btnHuongDan;
        private System.Windows.Forms.Button btnLyThuyet;
        private System.Windows.Forms.Button btnGioiThieu;
        private System.Windows.Forms.Label label1;
    }
}