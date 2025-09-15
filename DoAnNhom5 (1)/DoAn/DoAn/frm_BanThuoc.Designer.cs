
namespace DoAn
{
    partial class frm_BanThuoc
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
            this.btn_xoathuoc = new System.Windows.Forms.Button();
            this.btn_DatHang = new System.Windows.Forms.Button();
            this.btn_tinhtien = new System.Windows.Forms.Button();
            this.dt_GioHang = new System.Windows.Forms.DataGridView();
            this.MaThuoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenThuoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txt_SoLuong = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cb_mathuoc = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_tenthuoc = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_dongia = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btn_suadh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dt_GioHang)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_xoathuoc
            // 
            this.btn_xoathuoc.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btn_xoathuoc.Location = new System.Drawing.Point(750, 992);
            this.btn_xoathuoc.Margin = new System.Windows.Forms.Padding(4);
            this.btn_xoathuoc.Name = "btn_xoathuoc";
            this.btn_xoathuoc.Size = new System.Drawing.Size(236, 71);
            this.btn_xoathuoc.TabIndex = 43;
            this.btn_xoathuoc.Text = "Xóa đơn hàng";
            this.btn_xoathuoc.UseVisualStyleBackColor = true;
            this.btn_xoathuoc.Click += new System.EventHandler(this.btn_xoathuoc__Click);
            // 
            // btn_DatHang
            // 
            this.btn_DatHang.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btn_DatHang.Location = new System.Drawing.Point(1455, 461);
            this.btn_DatHang.Margin = new System.Windows.Forms.Padding(4);
            this.btn_DatHang.Name = "btn_DatHang";
            this.btn_DatHang.Size = new System.Drawing.Size(140, 50);
            this.btn_DatHang.TabIndex = 41;
            this.btn_DatHang.Text = "Đặt hàng";
            this.btn_DatHang.UseVisualStyleBackColor = true;
            this.btn_DatHang.Click += new System.EventHandler(this.btn_DatHang_Click);
            // 
            // btn_tinhtien
            // 
            this.btn_tinhtien.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btn_tinhtien.Location = new System.Drawing.Point(340, 992);
            this.btn_tinhtien.Margin = new System.Windows.Forms.Padding(4);
            this.btn_tinhtien.Name = "btn_tinhtien";
            this.btn_tinhtien.Size = new System.Drawing.Size(236, 71);
            this.btn_tinhtien.TabIndex = 42;
            this.btn_tinhtien.Text = "Tính tiền";
            this.btn_tinhtien.UseVisualStyleBackColor = true;
            this.btn_tinhtien.Click += new System.EventHandler(this.btn_tinhtien_Click);
            // 
            // dt_GioHang
            // 
            this.dt_GioHang.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.dt_GioHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dt_GioHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dt_GioHang.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaThuoc,
            this.TenThuoc,
            this.SoLuong,
            this.DonGia,
            this.ThanhTien});
            this.dt_GioHang.Location = new System.Drawing.Point(258, 652);
            this.dt_GioHang.Margin = new System.Windows.Forms.Padding(4);
            this.dt_GioHang.Name = "dt_GioHang";
            this.dt_GioHang.RowHeadersWidth = 82;
            this.dt_GioHang.RowTemplate.Height = 24;
            this.dt_GioHang.Size = new System.Drawing.Size(1398, 252);
            this.dt_GioHang.TabIndex = 40;
            this.dt_GioHang.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dt_GioHang_CellClick);
            // 
            // MaThuoc
            // 
            this.MaThuoc.DataPropertyName = "MaThuoc";
            this.MaThuoc.HeaderText = "Mã Thuốc";
            this.MaThuoc.MinimumWidth = 10;
            this.MaThuoc.Name = "MaThuoc";
            // 
            // TenThuoc
            // 
            this.TenThuoc.DataPropertyName = "TenThuoc";
            this.TenThuoc.HeaderText = "Tên Thuốc";
            this.TenThuoc.MinimumWidth = 10;
            this.TenThuoc.Name = "TenThuoc";
            // 
            // SoLuong
            // 
            this.SoLuong.DataPropertyName = "SoLuong";
            this.SoLuong.HeaderText = "Số Lượng";
            this.SoLuong.MinimumWidth = 10;
            this.SoLuong.Name = "SoLuong";
            // 
            // DonGia
            // 
            this.DonGia.DataPropertyName = "DonGia";
            this.DonGia.HeaderText = "Đơn giá";
            this.DonGia.MinimumWidth = 10;
            this.DonGia.Name = "DonGia";
            // 
            // ThanhTien
            // 
            this.ThanhTien.DataPropertyName = "ThanhTien";
            this.ThanhTien.HeaderText = "Thành tiền";
            this.ThanhTien.MinimumWidth = 10;
            this.ThanhTien.Name = "ThanhTien";
            // 
            // txt_SoLuong
            // 
            this.txt_SoLuong.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txt_SoLuong.Location = new System.Drawing.Point(1060, 479);
            this.txt_SoLuong.Margin = new System.Windows.Forms.Padding(4);
            this.txt_SoLuong.Name = "txt_SoLuong";
            this.txt_SoLuong.Size = new System.Drawing.Size(246, 31);
            this.txt_SoLuong.TabIndex = 32;
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(868, 479);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(152, 37);
            this.label7.TabIndex = 30;
            this.label7.Text = "Số lượng";
            // 
            // cb_mathuoc
            // 
            this.cb_mathuoc.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cb_mathuoc.FormattingEnabled = true;
            this.cb_mathuoc.Location = new System.Drawing.Point(472, 375);
            this.cb_mathuoc.Margin = new System.Windows.Forms.Padding(4);
            this.cb_mathuoc.Name = "cb_mathuoc";
            this.cb_mathuoc.Size = new System.Drawing.Size(246, 33);
            this.cb_mathuoc.TabIndex = 29;
            this.cb_mathuoc.SelectedIndexChanged += new System.EventHandler(this.cb_mathuoc_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(280, 375);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(157, 37);
            this.label4.TabIndex = 28;
            this.label4.Text = "Mã thuốc";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(786, 166);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(316, 55);
            this.label1.TabIndex = 25;
            this.label1.Text = "BÁN THUỐC";
            // 
            // txt_tenthuoc
            // 
            this.txt_tenthuoc.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txt_tenthuoc.Location = new System.Drawing.Point(472, 480);
            this.txt_tenthuoc.Margin = new System.Windows.Forms.Padding(4);
            this.txt_tenthuoc.Name = "txt_tenthuoc";
            this.txt_tenthuoc.Size = new System.Drawing.Size(246, 31);
            this.txt_tenthuoc.TabIndex = 45;
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(263, 480);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(169, 37);
            this.label3.TabIndex = 44;
            this.label3.Text = "Tên thuốc";
            // 
            // txt_dongia
            // 
            this.txt_dongia.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txt_dongia.Location = new System.Drawing.Point(1060, 365);
            this.txt_dongia.Margin = new System.Windows.Forms.Padding(4);
            this.txt_dongia.Name = "txt_dongia";
            this.txt_dongia.Size = new System.Drawing.Size(246, 31);
            this.txt_dongia.TabIndex = 47;
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(868, 365);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(135, 37);
            this.label5.TabIndex = 46;
            this.label5.Text = "Đơn giá";
            // 
            // btn_suadh
            // 
            this.btn_suadh.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btn_suadh.Location = new System.Drawing.Point(1167, 992);
            this.btn_suadh.Margin = new System.Windows.Forms.Padding(4);
            this.btn_suadh.Name = "btn_suadh";
            this.btn_suadh.Size = new System.Drawing.Size(236, 71);
            this.btn_suadh.TabIndex = 50;
            this.btn_suadh.Text = "Sửa đơn hàng";
            this.btn_suadh.UseVisualStyleBackColor = true;
            this.btn_suadh.Click += new System.EventHandler(this.btn_suadh_Click);
            // 
            // frm_BanThuoc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1854, 1208);
            this.Controls.Add(this.btn_suadh);
            this.Controls.Add(this.txt_dongia);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txt_tenthuoc);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btn_xoathuoc);
            this.Controls.Add(this.btn_DatHang);
            this.Controls.Add(this.btn_tinhtien);
            this.Controls.Add(this.dt_GioHang);
            this.Controls.Add(this.txt_SoLuong);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cb_mathuoc);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Name = "frm_BanThuoc";
            this.Text = "Bán thuốc";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frm_BanThuoc_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dt_GioHang)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_xoathuoc;
        private System.Windows.Forms.Button btn_DatHang;
        private System.Windows.Forms.Button btn_tinhtien;
        private System.Windows.Forms.DataGridView dt_GioHang;
        private System.Windows.Forms.TextBox txt_SoLuong;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cb_mathuoc;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_tenthuoc;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_dongia;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaThuoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenThuoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn DonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThanhTien;
        private System.Windows.Forms.Button btn_suadh;
    }
}