namespace BeVietHung_QLTK
{
    partial class FrmTimKiem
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
			this.txtHoTen = new System.Windows.Forms.TextBox();
			this.btnThoat = new System.Windows.Forms.Button();
			this.btnTimThongTIn = new System.Windows.Forms.Button();
			this.txtMaNhanVien = new System.Windows.Forms.TextBox();
			this.Data_GD = new System.Windows.Forms.DataGridView();
			this.mANVDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.hOTENDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.nGAYSINHDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dIACHIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dIENTHOAIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.mAPHONGDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.nHANVIENBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.beVietHung_QLTKDataSet = new BeVietHung_QLTK.BeVietHung_QLTKDataSet();
			this.lblTitle = new System.Windows.Forms.Label();
			this.cboGiaoDich = new System.Windows.Forms.ComboBox();
			this.nHANVIENTableAdapter = new BeVietHung_QLTK.BeVietHung_QLTKDataSetTableAdapters.NHANVIENTableAdapter();
			this.rdbNhanVien = new System.Windows.Forms.RadioButton();
			this.rdbHoTen = new System.Windows.Forms.RadioButton();
			this.rdbGiaoDich = new System.Windows.Forms.RadioButton();
			this.btnClear = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.Data_GD)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.nHANVIENBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.beVietHung_QLTKDataSet)).BeginInit();
			this.SuspendLayout();
			// 
			// txtHoTen
			// 
			this.txtHoTen.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.txtHoTen.Location = new System.Drawing.Point(347, 169);
			this.txtHoTen.Name = "txtHoTen";
			this.txtHoTen.Size = new System.Drawing.Size(574, 32);
			this.txtHoTen.TabIndex = 61;
			// 
			// btnThoat
			// 
			this.btnThoat.BackColor = System.Drawing.SystemColors.Window;
			this.btnThoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnThoat.Location = new System.Drawing.Point(1037, 295);
			this.btnThoat.Name = "btnThoat";
			this.btnThoat.Size = new System.Drawing.Size(215, 53);
			this.btnThoat.TabIndex = 67;
			this.btnThoat.Text = "Thoát";
			this.btnThoat.UseVisualStyleBackColor = false;
			this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
			// 
			// btnTimThongTIn
			// 
			this.btnTimThongTIn.BackColor = System.Drawing.SystemColors.Window;
			this.btnTimThongTIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnTimThongTIn.Location = new System.Drawing.Point(1037, 115);
			this.btnTimThongTIn.Name = "btnTimThongTIn";
			this.btnTimThongTIn.Size = new System.Drawing.Size(215, 53);
			this.btnTimThongTIn.TabIndex = 63;
			this.btnTimThongTIn.Text = "Tìm Thông Tin";
			this.btnTimThongTIn.UseVisualStyleBackColor = false;
			this.btnTimThongTIn.Click += new System.EventHandler(this.btnTaoMoi_Click);
			// 
			// txtMaNhanVien
			// 
			this.txtMaNhanVien.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.txtMaNhanVien.Location = new System.Drawing.Point(347, 115);
			this.txtMaNhanVien.Name = "txtMaNhanVien";
			this.txtMaNhanVien.Size = new System.Drawing.Size(574, 32);
			this.txtMaNhanVien.TabIndex = 60;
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
			this.Data_GD.Location = new System.Drawing.Point(101, 312);
			this.Data_GD.Name = "Data_GD";
			this.Data_GD.RowHeadersWidth = 51;
			this.Data_GD.RowTemplate.Height = 24;
			this.Data_GD.Size = new System.Drawing.Size(820, 307);
			this.Data_GD.TabIndex = 72;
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
			// nHANVIENBindingSource
			// 
			this.nHANVIENBindingSource.DataMember = "NHANVIEN";
			this.nHANVIENBindingSource.DataSource = this.beVietHung_QLTKDataSet;
			// 
			// beVietHung_QLTKDataSet
			// 
			this.beVietHung_QLTKDataSet.DataSetName = "BeVietHung_QLTKDataSet";
			this.beVietHung_QLTKDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
			// 
			// lblTitle
			// 
			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitle.Location = new System.Drawing.Point(459, 39);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(591, 39);
			this.lblTitle.TabIndex = 68;
			this.lblTitle.Text = "TÌM KIẾM THÔNG TIN NHÂN VIÊN";
			// 
			// cboGiaoDich
			// 
			this.cboGiaoDich.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cboGiaoDich.FormattingEnabled = true;
			this.cboGiaoDich.Location = new System.Drawing.Point(347, 221);
			this.cboGiaoDich.Name = "cboGiaoDich";
			this.cboGiaoDich.Size = new System.Drawing.Size(574, 34);
			this.cboGiaoDich.TabIndex = 75;
			// 
			// nHANVIENTableAdapter
			// 
			this.nHANVIENTableAdapter.ClearBeforeFill = true;
			// 
			// rdbNhanVien
			// 
			this.rdbNhanVien.AutoSize = true;
			this.rdbNhanVien.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.rdbNhanVien.Location = new System.Drawing.Point(101, 115);
			this.rdbNhanVien.Name = "rdbNhanVien";
			this.rdbNhanVien.Size = new System.Drawing.Size(177, 30);
			this.rdbNhanVien.TabIndex = 76;
			this.rdbNhanVien.TabStop = true;
			this.rdbNhanVien.Text = "Mã Nhân Viên:";
			this.rdbNhanVien.UseVisualStyleBackColor = true;
			this.rdbNhanVien.CheckedChanged += new System.EventHandler(this.rdbNhanVien_CheckedChanged);
			// 
			// rdbHoTen
			// 
			this.rdbHoTen.AutoSize = true;
			this.rdbHoTen.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.rdbHoTen.Location = new System.Drawing.Point(101, 169);
			this.rdbHoTen.Name = "rdbHoTen";
			this.rdbHoTen.Size = new System.Drawing.Size(109, 30);
			this.rdbHoTen.TabIndex = 76;
			this.rdbHoTen.TabStop = true;
			this.rdbHoTen.Text = "Họ Tên:";
			this.rdbHoTen.UseVisualStyleBackColor = true;
			this.rdbHoTen.CheckedChanged += new System.EventHandler(this.rdbNhanVien_CheckedChanged);
			// 
			// rdbGiaoDich
			// 
			this.rdbGiaoDich.AutoSize = true;
			this.rdbGiaoDich.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.rdbGiaoDich.Location = new System.Drawing.Point(101, 225);
			this.rdbGiaoDich.Name = "rdbGiaoDich";
			this.rdbGiaoDich.Size = new System.Drawing.Size(204, 30);
			this.rdbGiaoDich.TabIndex = 76;
			this.rdbGiaoDich.TabStop = true;
			this.rdbGiaoDich.Text = "Phòng Giao Dịch:";
			this.rdbGiaoDich.UseVisualStyleBackColor = true;
			this.rdbGiaoDich.CheckedChanged += new System.EventHandler(this.rdbNhanVien_CheckedChanged);
			// 
			// btnClear
			// 
			this.btnClear.BackColor = System.Drawing.SystemColors.Window;
			this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnClear.Location = new System.Drawing.Point(1037, 205);
			this.btnClear.Name = "btnClear";
			this.btnClear.Size = new System.Drawing.Size(215, 53);
			this.btnClear.TabIndex = 64;
			this.btnClear.Text = "Clear";
			this.btnClear.UseVisualStyleBackColor = false;
			this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
			// 
			// FrmTimKiem
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1432, 658);
			this.Controls.Add(this.rdbGiaoDich);
			this.Controls.Add(this.rdbHoTen);
			this.Controls.Add(this.rdbNhanVien);
			this.Controls.Add(this.cboGiaoDich);
			this.Controls.Add(this.txtHoTen);
			this.Controls.Add(this.btnThoat);
			this.Controls.Add(this.btnClear);
			this.Controls.Add(this.btnTimThongTIn);
			this.Controls.Add(this.txtMaNhanVien);
			this.Controls.Add(this.Data_GD);
			this.Controls.Add(this.lblTitle);
			this.Name = "FrmTimKiem";
			this.Text = "FrmTimKiem";
			this.Load += new System.EventHandler(this.FrmTimKiem_Load);
			((System.ComponentModel.ISupportInitialize)(this.Data_GD)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.nHANVIENBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.beVietHung_QLTKDataSet)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnTimThongTIn;
		private System.Windows.Forms.TextBox txtMaNhanVien;
		private System.Windows.Forms.DataGridView Data_GD;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ComboBox cboGiaoDich;
		private BeVietHung_QLTKDataSet beVietHung_QLTKDataSet;
		private System.Windows.Forms.BindingSource nHANVIENBindingSource;
		private BeVietHung_QLTKDataSetTableAdapters.NHANVIENTableAdapter nHANVIENTableAdapter;
		private System.Windows.Forms.DataGridViewTextBoxColumn mANVDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn hOTENDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn nGAYSINHDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn dIACHIDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn dIENTHOAIDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn mAPHONGDataGridViewTextBoxColumn;
		private System.Windows.Forms.RadioButton rdbNhanVien;
		private System.Windows.Forms.RadioButton rdbHoTen;
		private System.Windows.Forms.RadioButton rdbGiaoDich;
		private System.Windows.Forms.Button btnClear;
	}
}