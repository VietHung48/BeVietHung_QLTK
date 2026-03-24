namespace BeVietHung_QLTK
{
    partial class FrmNhanVien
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
			this.components = new System.ComponentModel.Container();
			this.txtDienThoai = new System.Windows.Forms.TextBox();
			this.txtDiaChi = new System.Windows.Forms.TextBox();
			this.lblDienThoai = new System.Windows.Forms.Label();
			this.lblDiaChi = new System.Windows.Forms.Label();
			this.btnThoat = new System.Windows.Forms.Button();
			this.btnXoaDuLieu = new System.Windows.Forms.Button();
			this.btnSuaDuLieu = new System.Windows.Forms.Button();
			this.btnLuuDuLieu = new System.Windows.Forms.Button();
			this.btnTaoMoi = new System.Windows.Forms.Button();
			this.txtTenNhanVien = new System.Windows.Forms.TextBox();
			this.txtMaNhanVien = new System.Windows.Forms.TextBox();
			this.Data_GD = new System.Windows.Forms.DataGridView();
			this.lblNgaySinh = new System.Windows.Forms.Label();
			this.lblTenNhanVien = new System.Windows.Forms.Label();
			this.lblMaNhanVien = new System.Windows.Forms.Label();
			this.lblTitle = new System.Windows.Forms.Label();
			this.beVietHung_QLTKDataSet = new BeVietHung_QLTK.BeVietHung_QLTKDataSet();
			this.lOAITKBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.lOAITKTableAdapter = new BeVietHung_QLTK.BeVietHung_QLTKDataSetTableAdapters.LOAITKTableAdapter();
			this.nHANVIENBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.nHANVIENTableAdapter = new BeVietHung_QLTK.BeVietHung_QLTKDataSetTableAdapters.NHANVIENTableAdapter();
			this.mANVDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.hOTENDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.nGAYSINHDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dIACHIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dIENTHOAIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.mAPHONGDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.lblMaPhong = new System.Windows.Forms.Label();
			this.txtMaPhong = new System.Windows.Forms.TextBox();
			this.dtpNgaySInh = new System.Windows.Forms.DateTimePicker();
			((System.ComponentModel.ISupportInitialize)(this.Data_GD)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.beVietHung_QLTKDataSet)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lOAITKBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.nHANVIENBindingSource)).BeginInit();
			this.SuspendLayout();
			// 
			// txtDienThoai
			// 
			this.txtDienThoai.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.txtDienThoai.Location = new System.Drawing.Point(342, 301);
			this.txtDienThoai.Name = "txtDienThoai";
			this.txtDienThoai.Size = new System.Drawing.Size(574, 32);
			this.txtDienThoai.TabIndex = 5;
			// 
			// txtDiaChi
			// 
			this.txtDiaChi.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.txtDiaChi.Location = new System.Drawing.Point(342, 257);
			this.txtDiaChi.Name = "txtDiaChi";
			this.txtDiaChi.Size = new System.Drawing.Size(574, 32);
			this.txtDiaChi.TabIndex = 4;
			// 
			// lblDienThoai
			// 
			this.lblDienThoai.AutoSize = true;
			this.lblDienThoai.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.lblDienThoai.Location = new System.Drawing.Point(175, 311);
			this.lblDienThoai.Name = "lblDienThoai";
			this.lblDienThoai.Size = new System.Drawing.Size(122, 26);
			this.lblDienThoai.TabIndex = 73;
			this.lblDienThoai.Text = "Điện Thoại:";
			// 
			// lblDiaChi
			// 
			this.lblDiaChi.AutoSize = true;
			this.lblDiaChi.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.lblDiaChi.Location = new System.Drawing.Point(175, 266);
			this.lblDiaChi.Name = "lblDiaChi";
			this.lblDiaChi.Size = new System.Drawing.Size(90, 26);
			this.lblDiaChi.TabIndex = 43;
			this.lblDiaChi.Text = "Địa Chỉ:";
			// 
			// btnThoat
			// 
			this.btnThoat.BackColor = System.Drawing.SystemColors.Window;
			this.btnThoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnThoat.Location = new System.Drawing.Point(1032, 457);
			this.btnThoat.Name = "btnThoat";
			this.btnThoat.Size = new System.Drawing.Size(215, 53);
			this.btnThoat.TabIndex = 11;
			this.btnThoat.Text = "Thoát";
			this.btnThoat.UseVisualStyleBackColor = false;
			this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
			// 
			// btnXoaDuLieu
			// 
			this.btnXoaDuLieu.BackColor = System.Drawing.SystemColors.Window;
			this.btnXoaDuLieu.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnXoaDuLieu.Location = new System.Drawing.Point(1032, 374);
			this.btnXoaDuLieu.Name = "btnXoaDuLieu";
			this.btnXoaDuLieu.Size = new System.Drawing.Size(215, 53);
			this.btnXoaDuLieu.TabIndex = 10;
			this.btnXoaDuLieu.Text = "Xóa Dữ Liệu";
			this.btnXoaDuLieu.UseVisualStyleBackColor = false;
			this.btnXoaDuLieu.Click += new System.EventHandler(this.btnXoaDuLieu_Click);
			// 
			// btnSuaDuLieu
			// 
			this.btnSuaDuLieu.BackColor = System.Drawing.SystemColors.Window;
			this.btnSuaDuLieu.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnSuaDuLieu.Location = new System.Drawing.Point(1032, 291);
			this.btnSuaDuLieu.Name = "btnSuaDuLieu";
			this.btnSuaDuLieu.Size = new System.Drawing.Size(215, 53);
			this.btnSuaDuLieu.TabIndex = 9;
			this.btnSuaDuLieu.Text = "Sửa Dữ Liệu";
			this.btnSuaDuLieu.UseVisualStyleBackColor = false;
			this.btnSuaDuLieu.Click += new System.EventHandler(this.btnSuaDuLieu_Click);
			// 
			// btnLuuDuLieu
			// 
			this.btnLuuDuLieu.BackColor = System.Drawing.SystemColors.Window;
			this.btnLuuDuLieu.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnLuuDuLieu.Location = new System.Drawing.Point(1032, 208);
			this.btnLuuDuLieu.Name = "btnLuuDuLieu";
			this.btnLuuDuLieu.Size = new System.Drawing.Size(215, 53);
			this.btnLuuDuLieu.TabIndex = 8;
			this.btnLuuDuLieu.Text = "Chèn Dữ Liệu";
			this.btnLuuDuLieu.UseVisualStyleBackColor = false;
			this.btnLuuDuLieu.Click += new System.EventHandler(this.btnLuuDuLieu_Click);
			// 
			// btnTaoMoi
			// 
			this.btnTaoMoi.BackColor = System.Drawing.SystemColors.Window;
			this.btnTaoMoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnTaoMoi.Location = new System.Drawing.Point(1032, 125);
			this.btnTaoMoi.Name = "btnTaoMoi";
			this.btnTaoMoi.Size = new System.Drawing.Size(215, 53);
			this.btnTaoMoi.TabIndex = 7;
			this.btnTaoMoi.Text = "Tạo Mới";
			this.btnTaoMoi.UseVisualStyleBackColor = false;
			this.btnTaoMoi.Click += new System.EventHandler(this.btnTaoMoi_Click);
			// 
			// txtTenNhanVien
			// 
			this.txtTenNhanVien.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.txtTenNhanVien.Location = new System.Drawing.Point(342, 169);
			this.txtTenNhanVien.Name = "txtTenNhanVien";
			this.txtTenNhanVien.Size = new System.Drawing.Size(574, 32);
			this.txtTenNhanVien.TabIndex = 2;
			// 
			// txtMaNhanVien
			// 
			this.txtMaNhanVien.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.txtMaNhanVien.Location = new System.Drawing.Point(342, 125);
			this.txtMaNhanVien.Name = "txtMaNhanVien";
			this.txtMaNhanVien.Size = new System.Drawing.Size(574, 32);
			this.txtMaNhanVien.TabIndex = 1;
			// 
			// Data_GD
			// 
			this.Data_GD.AutoGenerateColumns = false;
			this.Data_GD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.Data_GD.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.mANVDataGridViewTextBoxColumn,
            this.hOTENDataGridViewTextBoxColumn,
            this.nGAYSINHDataGridViewTextBoxColumn,
            this.dIACHIDataGridViewTextBoxColumn,
            this.dIENTHOAIDataGridViewTextBoxColumn,
            this.mAPHONGDataGridViewTextBoxColumn});
			this.Data_GD.DataSource = this.nHANVIENBindingSource;
			this.Data_GD.Location = new System.Drawing.Point(180, 405);
			this.Data_GD.Name = "Data_GD";
			this.Data_GD.RowHeadersWidth = 51;
			this.Data_GD.RowTemplate.Height = 24;
			this.Data_GD.Size = new System.Drawing.Size(736, 220);
			this.Data_GD.TabIndex = 72;
			// 
			// lblNgaySinh
			// 
			this.lblNgaySinh.AutoSize = true;
			this.lblNgaySinh.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.lblNgaySinh.Location = new System.Drawing.Point(175, 221);
			this.lblNgaySinh.Name = "lblNgaySinh";
			this.lblNgaySinh.Size = new System.Drawing.Size(119, 26);
			this.lblNgaySinh.TabIndex = 323;
			this.lblNgaySinh.Text = "Ngày Sinh:";
			// 
			// lblTenNhanVien
			// 
			this.lblTenNhanVien.AutoSize = true;
			this.lblTenNhanVien.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.lblTenNhanVien.Location = new System.Drawing.Point(175, 176);
			this.lblTenNhanVien.Name = "lblTenNhanVien";
			this.lblTenNhanVien.Size = new System.Drawing.Size(162, 26);
			this.lblTenNhanVien.TabIndex = 70;
			this.lblTenNhanVien.Text = "Tên Nhân Viên:";
			// 
			// lblMaNhanVien
			// 
			this.lblMaNhanVien.AutoSize = true;
			this.lblMaNhanVien.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.lblMaNhanVien.Location = new System.Drawing.Point(175, 131);
			this.lblMaNhanVien.Name = "lblMaNhanVien";
			this.lblMaNhanVien.Size = new System.Drawing.Size(156, 26);
			this.lblMaNhanVien.TabIndex = 123;
			this.lblMaNhanVien.Text = "Mã Nhân Viên:";
			// 
			// lblTitle
			// 
			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitle.Location = new System.Drawing.Point(454, 45);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(507, 39);
			this.lblTitle.TabIndex = 68;
			this.lblTitle.Text = "THÔNG TIN CÁC NHÂN VIÊN";
			// 
			// beVietHung_QLTKDataSet
			// 
			this.beVietHung_QLTKDataSet.DataSetName = "BeVietHung_QLTKDataSet";
			this.beVietHung_QLTKDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
			// 
			// lOAITKBindingSource
			// 
			this.lOAITKBindingSource.DataMember = "LOAITK";
			this.lOAITKBindingSource.DataSource = this.beVietHung_QLTKDataSet;
			// 
			// lOAITKTableAdapter
			// 
			this.lOAITKTableAdapter.ClearBeforeFill = true;
			// 
			// nHANVIENBindingSource
			// 
			this.nHANVIENBindingSource.DataMember = "NHANVIEN";
			this.nHANVIENBindingSource.DataSource = this.beVietHung_QLTKDataSet;
			// 
			// nHANVIENTableAdapter
			// 
			this.nHANVIENTableAdapter.ClearBeforeFill = true;
			// 
			// mANVDataGridViewTextBoxColumn
			// 
			this.mANVDataGridViewTextBoxColumn.DataPropertyName = "MANV";
			this.mANVDataGridViewTextBoxColumn.HeaderText = "MANV";
			this.mANVDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.mANVDataGridViewTextBoxColumn.Name = "mANVDataGridViewTextBoxColumn";
			this.mANVDataGridViewTextBoxColumn.Width = 125;
			// 
			// hOTENDataGridViewTextBoxColumn
			// 
			this.hOTENDataGridViewTextBoxColumn.DataPropertyName = "HOTEN";
			this.hOTENDataGridViewTextBoxColumn.HeaderText = "HOTEN";
			this.hOTENDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.hOTENDataGridViewTextBoxColumn.Name = "hOTENDataGridViewTextBoxColumn";
			this.hOTENDataGridViewTextBoxColumn.Width = 125;
			// 
			// nGAYSINHDataGridViewTextBoxColumn
			// 
			this.nGAYSINHDataGridViewTextBoxColumn.DataPropertyName = "NGAYSINH";
			this.nGAYSINHDataGridViewTextBoxColumn.HeaderText = "NGAYSINH";
			this.nGAYSINHDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.nGAYSINHDataGridViewTextBoxColumn.Name = "nGAYSINHDataGridViewTextBoxColumn";
			this.nGAYSINHDataGridViewTextBoxColumn.Width = 125;
			// 
			// dIACHIDataGridViewTextBoxColumn
			// 
			this.dIACHIDataGridViewTextBoxColumn.DataPropertyName = "DIACHI";
			this.dIACHIDataGridViewTextBoxColumn.HeaderText = "DIACHI";
			this.dIACHIDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.dIACHIDataGridViewTextBoxColumn.Name = "dIACHIDataGridViewTextBoxColumn";
			this.dIACHIDataGridViewTextBoxColumn.Width = 125;
			// 
			// dIENTHOAIDataGridViewTextBoxColumn
			// 
			this.dIENTHOAIDataGridViewTextBoxColumn.DataPropertyName = "DIENTHOAI";
			this.dIENTHOAIDataGridViewTextBoxColumn.HeaderText = "DIENTHOAI";
			this.dIENTHOAIDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.dIENTHOAIDataGridViewTextBoxColumn.Name = "dIENTHOAIDataGridViewTextBoxColumn";
			this.dIENTHOAIDataGridViewTextBoxColumn.Width = 125;
			// 
			// mAPHONGDataGridViewTextBoxColumn
			// 
			this.mAPHONGDataGridViewTextBoxColumn.DataPropertyName = "MAPHONG";
			this.mAPHONGDataGridViewTextBoxColumn.HeaderText = "MAPHONG";
			this.mAPHONGDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.mAPHONGDataGridViewTextBoxColumn.Name = "mAPHONGDataGridViewTextBoxColumn";
			this.mAPHONGDataGridViewTextBoxColumn.Width = 125;
			// 
			// lblMaPhong
			// 
			this.lblMaPhong.AutoSize = true;
			this.lblMaPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.lblMaPhong.Location = new System.Drawing.Point(175, 356);
			this.lblMaPhong.Name = "lblMaPhong";
			this.lblMaPhong.Size = new System.Drawing.Size(117, 26);
			this.lblMaPhong.TabIndex = 73;
			this.lblMaPhong.Text = "Mã Phòng:";
			// 
			// txtMaPhong
			// 
			this.txtMaPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.txtMaPhong.Location = new System.Drawing.Point(342, 345);
			this.txtMaPhong.Name = "txtMaPhong";
			this.txtMaPhong.Size = new System.Drawing.Size(574, 32);
			this.txtMaPhong.TabIndex = 6;
			// 
			// dtpNgaySInh
			// 
			this.dtpNgaySInh.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.dtpNgaySInh.Location = new System.Drawing.Point(342, 215);
			this.dtpNgaySInh.Name = "dtpNgaySInh";
			this.dtpNgaySInh.Size = new System.Drawing.Size(574, 32);
			this.dtpNgaySInh.TabIndex = 3;
			// 
			// FrmNhanVien
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1346, 614);
			this.Controls.Add(this.dtpNgaySInh);
			this.Controls.Add(this.txtMaPhong);
			this.Controls.Add(this.txtDienThoai);
			this.Controls.Add(this.txtDiaChi);
			this.Controls.Add(this.lblMaPhong);
			this.Controls.Add(this.lblDienThoai);
			this.Controls.Add(this.lblDiaChi);
			this.Controls.Add(this.btnThoat);
			this.Controls.Add(this.btnXoaDuLieu);
			this.Controls.Add(this.btnSuaDuLieu);
			this.Controls.Add(this.btnLuuDuLieu);
			this.Controls.Add(this.btnTaoMoi);
			this.Controls.Add(this.txtTenNhanVien);
			this.Controls.Add(this.txtMaNhanVien);
			this.Controls.Add(this.Data_GD);
			this.Controls.Add(this.lblNgaySinh);
			this.Controls.Add(this.lblTenNhanVien);
			this.Controls.Add(this.lblMaNhanVien);
			this.Controls.Add(this.lblTitle);
			this.Name = "FrmNhanVien";
			this.Text = "FrmNhanVien";
			this.Load += new System.EventHandler(this.FrmNhanVien_Load);
			((System.ComponentModel.ISupportInitialize)(this.Data_GD)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.beVietHung_QLTKDataSet)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lOAITKBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.nHANVIENBindingSource)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtDienThoai;
		private System.Windows.Forms.TextBox txtDiaChi;
		private System.Windows.Forms.Label lblDienThoai;
		private System.Windows.Forms.Label lblDiaChi;
		private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnXoaDuLieu;
        private System.Windows.Forms.Button btnSuaDuLieu;
        private System.Windows.Forms.Button btnLuuDuLieu;
        private System.Windows.Forms.Button btnTaoMoi;
        private System.Windows.Forms.TextBox txtTenNhanVien;
		private System.Windows.Forms.TextBox txtMaNhanVien;
		private System.Windows.Forms.DataGridView Data_GD;
        private System.Windows.Forms.Label lblNgaySinh;
		private System.Windows.Forms.Label lblTenNhanVien;
		private System.Windows.Forms.Label lblMaNhanVien;
		private System.Windows.Forms.Label lblTitle;
		private BeVietHung_QLTKDataSet beVietHung_QLTKDataSet;
		private System.Windows.Forms.BindingSource lOAITKBindingSource;
		private BeVietHung_QLTKDataSetTableAdapters.LOAITKTableAdapter lOAITKTableAdapter;
		private System.Windows.Forms.BindingSource nHANVIENBindingSource;
		private BeVietHung_QLTKDataSetTableAdapters.NHANVIENTableAdapter nHANVIENTableAdapter;
		private System.Windows.Forms.DataGridViewTextBoxColumn mANVDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn hOTENDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn nGAYSINHDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn dIACHIDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn dIENTHOAIDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn mAPHONGDataGridViewTextBoxColumn;
		private System.Windows.Forms.Label lblMaPhong;
		private System.Windows.Forms.TextBox txtMaPhong;
		private System.Windows.Forms.DateTimePicker dtpNgaySInh;
	}
}