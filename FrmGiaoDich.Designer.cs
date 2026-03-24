namespace BeVietHung_QLTK
{
    partial class FrmGiaoDich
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
			this.txtDiaDiem = new System.Windows.Forms.TextBox();
			this.lblDienThoai = new System.Windows.Forms.Label();
			this.lblDiaDiem = new System.Windows.Forms.Label();
			this.btnThoat = new System.Windows.Forms.Button();
			this.btnXoaDuLieu = new System.Windows.Forms.Button();
			this.btnSuaDuLieu = new System.Windows.Forms.Button();
			this.btnLuuDuLieu = new System.Windows.Forms.Button();
			this.btnTaoMoi = new System.Windows.Forms.Button();
			this.txtTenPhong = new System.Windows.Forms.TextBox();
			this.txtMaPhong = new System.Windows.Forms.TextBox();
			this.Data_GD = new System.Windows.Forms.DataGridView();
			this.mAPHONGDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.tENPHONGDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dIADIEMDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.dIENTHOAIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.pHONGGDBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.beVietHung_QLTKDataSet = new BeVietHung_QLTK.BeVietHung_QLTKDataSet();
			this.lblTenPhong = new System.Windows.Forms.Label();
			this.lblMaPhong = new System.Windows.Forms.Label();
			this.lblTitle = new System.Windows.Forms.Label();
			this.txtDienThoai = new System.Windows.Forms.TextBox();
			this.lOAITKBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.lOAITKTableAdapter = new BeVietHung_QLTK.BeVietHung_QLTKDataSetTableAdapters.LOAITKTableAdapter();
			this.pHONGGDTableAdapter = new BeVietHung_QLTK.BeVietHung_QLTKDataSetTableAdapters.PHONGGDTableAdapter();
			((System.ComponentModel.ISupportInitialize)(this.Data_GD)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pHONGGDBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.beVietHung_QLTKDataSet)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lOAITKBindingSource)).BeginInit();
			this.SuspendLayout();
			// 
			// txtDiaDiem
			// 
			this.txtDiaDiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.txtDiaDiem.Location = new System.Drawing.Point(237, 289);
			this.txtDiaDiem.Name = "txtDiaDiem";
			this.txtDiaDiem.Size = new System.Drawing.Size(574, 32);
			this.txtDiaDiem.TabIndex = 3;
			this.txtDiaDiem.TextChanged += new System.EventHandler(this.txtNoiSinh_TextChanged);
			// 
			// lblDienThoai
			// 
			this.lblDienThoai.AutoSize = true;
			this.lblDienThoai.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.lblDienThoai.Location = new System.Drawing.Point(70, 369);
			this.lblDienThoai.Name = "lblDienThoai";
			this.lblDienThoai.Size = new System.Drawing.Size(122, 26);
			this.lblDienThoai.TabIndex = 41;
			this.lblDienThoai.Text = "Điện Thoại:";
			// 
			// lblDiaDiem
			// 
			this.lblDiaDiem.AutoSize = true;
			this.lblDiaDiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.lblDiaDiem.Location = new System.Drawing.Point(70, 297);
			this.lblDiaDiem.Name = "lblDiaDiem";
			this.lblDiaDiem.Size = new System.Drawing.Size(109, 26);
			this.lblDiaDiem.TabIndex = 42;
			this.lblDiaDiem.Text = "Địa Điểm:";
			// 
			// btnThoat
			// 
			this.btnThoat.BackColor = System.Drawing.SystemColors.Window;
			this.btnThoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnThoat.Location = new System.Drawing.Point(927, 479);
			this.btnThoat.Name = "btnThoat";
			this.btnThoat.Size = new System.Drawing.Size(215, 53);
			this.btnThoat.TabIndex = 9;
			this.btnThoat.Text = "Thoát";
			this.btnThoat.UseVisualStyleBackColor = false;
			this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
			// 
			// btnXoaDuLieu
			// 
			this.btnXoaDuLieu.BackColor = System.Drawing.SystemColors.Window;
			this.btnXoaDuLieu.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnXoaDuLieu.Location = new System.Drawing.Point(927, 396);
			this.btnXoaDuLieu.Name = "btnXoaDuLieu";
			this.btnXoaDuLieu.Size = new System.Drawing.Size(215, 53);
			this.btnXoaDuLieu.TabIndex = 8;
			this.btnXoaDuLieu.Text = "Xóa Dữ Liệu";
			this.btnXoaDuLieu.UseVisualStyleBackColor = false;
			this.btnXoaDuLieu.Click += new System.EventHandler(this.btnXoaDuLieu_Click);
			// 
			// btnSuaDuLieu
			// 
			this.btnSuaDuLieu.BackColor = System.Drawing.SystemColors.Window;
			this.btnSuaDuLieu.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnSuaDuLieu.Location = new System.Drawing.Point(927, 313);
			this.btnSuaDuLieu.Name = "btnSuaDuLieu";
			this.btnSuaDuLieu.Size = new System.Drawing.Size(215, 53);
			this.btnSuaDuLieu.TabIndex = 7;
			this.btnSuaDuLieu.Text = "Sửa Dữ Liệu";
			this.btnSuaDuLieu.UseVisualStyleBackColor = false;
			this.btnSuaDuLieu.Click += new System.EventHandler(this.btnSuaDuLieu_Click);
			// 
			// btnLuuDuLieu
			// 
			this.btnLuuDuLieu.BackColor = System.Drawing.SystemColors.Window;
			this.btnLuuDuLieu.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnLuuDuLieu.Location = new System.Drawing.Point(927, 230);
			this.btnLuuDuLieu.Name = "btnLuuDuLieu";
			this.btnLuuDuLieu.Size = new System.Drawing.Size(215, 53);
			this.btnLuuDuLieu.TabIndex = 6;
			this.btnLuuDuLieu.Text = "Chèn Dữ Liệu";
			this.btnLuuDuLieu.UseVisualStyleBackColor = false;
			this.btnLuuDuLieu.Click += new System.EventHandler(this.btnLuuDuLieu_Click);
			// 
			// btnTaoMoi
			// 
			this.btnTaoMoi.BackColor = System.Drawing.SystemColors.Window;
			this.btnTaoMoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnTaoMoi.Location = new System.Drawing.Point(927, 147);
			this.btnTaoMoi.Name = "btnTaoMoi";
			this.btnTaoMoi.Size = new System.Drawing.Size(215, 53);
			this.btnTaoMoi.TabIndex = 5;
			this.btnTaoMoi.Text = "Tạo Mới";
			this.btnTaoMoi.UseVisualStyleBackColor = false;
			this.btnTaoMoi.Click += new System.EventHandler(this.btnTaoMoi_Click);
			// 
			// txtTenPhong
			// 
			this.txtTenPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.txtTenPhong.Location = new System.Drawing.Point(237, 218);
			this.txtTenPhong.Name = "txtTenPhong";
			this.txtTenPhong.Size = new System.Drawing.Size(574, 32);
			this.txtTenPhong.TabIndex = 2;
			// 
			// txtMaPhong
			// 
			this.txtMaPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.txtMaPhong.Location = new System.Drawing.Point(237, 147);
			this.txtMaPhong.Name = "txtMaPhong";
			this.txtMaPhong.Size = new System.Drawing.Size(574, 32);
			this.txtMaPhong.TabIndex = 1;
			// 
			// Data_GD
			// 
			this.Data_GD.AutoGenerateColumns = false;
			this.Data_GD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.Data_GD.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.mAPHONGDataGridViewTextBoxColumn,
            this.tENPHONGDataGridViewTextBoxColumn,
            this.dIADIEMDataGridViewTextBoxColumn,
            this.dIENTHOAIDataGridViewTextBoxColumn});
			this.Data_GD.DataSource = this.pHONGGDBindingSource;
			this.Data_GD.Location = new System.Drawing.Point(75, 427);
			this.Data_GD.Name = "Data_GD";
			this.Data_GD.RowHeadersWidth = 51;
			this.Data_GD.RowTemplate.Height = 24;
			this.Data_GD.Size = new System.Drawing.Size(736, 220);
			this.Data_GD.TabIndex = 40;
			// 
			// mAPHONGDataGridViewTextBoxColumn
			// 
			this.mAPHONGDataGridViewTextBoxColumn.DataPropertyName = "MAPHONG";
			this.mAPHONGDataGridViewTextBoxColumn.HeaderText = "MAPHONG";
			this.mAPHONGDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.mAPHONGDataGridViewTextBoxColumn.Name = "mAPHONGDataGridViewTextBoxColumn";
			this.mAPHONGDataGridViewTextBoxColumn.Width = 125;
			// 
			// tENPHONGDataGridViewTextBoxColumn
			// 
			this.tENPHONGDataGridViewTextBoxColumn.DataPropertyName = "TENPHONG";
			this.tENPHONGDataGridViewTextBoxColumn.HeaderText = "TENPHONG";
			this.tENPHONGDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.tENPHONGDataGridViewTextBoxColumn.Name = "tENPHONGDataGridViewTextBoxColumn";
			this.tENPHONGDataGridViewTextBoxColumn.Width = 125;
			// 
			// dIADIEMDataGridViewTextBoxColumn
			// 
			this.dIADIEMDataGridViewTextBoxColumn.DataPropertyName = "DIADIEM";
			this.dIADIEMDataGridViewTextBoxColumn.HeaderText = "DIADIEM";
			this.dIADIEMDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.dIADIEMDataGridViewTextBoxColumn.Name = "dIADIEMDataGridViewTextBoxColumn";
			this.dIADIEMDataGridViewTextBoxColumn.Width = 125;
			// 
			// dIENTHOAIDataGridViewTextBoxColumn
			// 
			this.dIENTHOAIDataGridViewTextBoxColumn.DataPropertyName = "DIENTHOAI";
			this.dIENTHOAIDataGridViewTextBoxColumn.HeaderText = "DIENTHOAI";
			this.dIENTHOAIDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.dIENTHOAIDataGridViewTextBoxColumn.Name = "dIENTHOAIDataGridViewTextBoxColumn";
			this.dIENTHOAIDataGridViewTextBoxColumn.Width = 125;
			// 
			// pHONGGDBindingSource
			// 
			this.pHONGGDBindingSource.DataMember = "PHONGGD";
			this.pHONGGDBindingSource.DataSource = this.beVietHung_QLTKDataSet;
			// 
			// beVietHung_QLTKDataSet
			// 
			this.beVietHung_QLTKDataSet.DataSetName = "BeVietHung_QLTKDataSet";
			this.beVietHung_QLTKDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
			// 
			// lblTenPhong
			// 
			this.lblTenPhong.AutoSize = true;
			this.lblTenPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.lblTenPhong.Location = new System.Drawing.Point(70, 225);
			this.lblTenPhong.Name = "lblTenPhong";
			this.lblTenPhong.Size = new System.Drawing.Size(123, 26);
			this.lblTenPhong.TabIndex = 33;
			this.lblTenPhong.Text = "Tên Phòng:";
			// 
			// lblMaPhong
			// 
			this.lblMaPhong.AutoSize = true;
			this.lblMaPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.lblMaPhong.Location = new System.Drawing.Point(70, 153);
			this.lblMaPhong.Name = "lblMaPhong";
			this.lblMaPhong.Size = new System.Drawing.Size(117, 26);
			this.lblMaPhong.TabIndex = 34;
			this.lblMaPhong.Text = "Mã Phòng:";
			// 
			// lblTitle
			// 
			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitle.Location = new System.Drawing.Point(392, 63);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(552, 39);
			this.lblTitle.TabIndex = 30;
			this.lblTitle.Text = "THÔNG TIN PHÒNG GIAO DỊCH";
			// 
			// txtDienThoai
			// 
			this.txtDienThoai.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.txtDienThoai.Location = new System.Drawing.Point(237, 363);
			this.txtDienThoai.Name = "txtDienThoai";
			this.txtDienThoai.Size = new System.Drawing.Size(574, 32);
			this.txtDienThoai.TabIndex = 4;
			this.txtDienThoai.TextChanged += new System.EventHandler(this.txtNoiSinh_TextChanged);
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
			// pHONGGDTableAdapter
			// 
			this.pHONGGDTableAdapter.ClearBeforeFill = true;
			// 
			// FrmGiaoDich
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1405, 670);
			this.Controls.Add(this.txtDienThoai);
			this.Controls.Add(this.txtDiaDiem);
			this.Controls.Add(this.lblDienThoai);
			this.Controls.Add(this.lblDiaDiem);
			this.Controls.Add(this.btnThoat);
			this.Controls.Add(this.btnXoaDuLieu);
			this.Controls.Add(this.btnSuaDuLieu);
			this.Controls.Add(this.btnLuuDuLieu);
			this.Controls.Add(this.btnTaoMoi);
			this.Controls.Add(this.txtTenPhong);
			this.Controls.Add(this.txtMaPhong);
			this.Controls.Add(this.Data_GD);
			this.Controls.Add(this.lblTenPhong);
			this.Controls.Add(this.lblMaPhong);
			this.Controls.Add(this.lblTitle);
			this.Name = "FrmGiaoDich";
			this.Text = "FrmGiaoDich";
			this.Load += new System.EventHandler(this.FrmGiaoDich_Load);
			((System.ComponentModel.ISupportInitialize)(this.Data_GD)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pHONGGDBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.beVietHung_QLTKDataSet)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lOAITKBindingSource)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtDiaDiem;
        private System.Windows.Forms.Label lblDienThoai;
        private System.Windows.Forms.Label lblDiaDiem;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnXoaDuLieu;
        private System.Windows.Forms.Button btnSuaDuLieu;
        private System.Windows.Forms.Button btnLuuDuLieu;
        private System.Windows.Forms.Button btnTaoMoi;
        private System.Windows.Forms.TextBox txtTenPhong;
        private System.Windows.Forms.TextBox txtMaPhong;
        private System.Windows.Forms.DataGridView Data_GD;
        private System.Windows.Forms.Label lblTenPhong;
        private System.Windows.Forms.Label lblMaPhong;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtDienThoai;
        private BeVietHung_QLTKDataSet beVietHung_QLTKDataSet;
        private System.Windows.Forms.BindingSource lOAITKBindingSource;
        private BeVietHung_QLTKDataSetTableAdapters.LOAITKTableAdapter lOAITKTableAdapter;
        private System.Windows.Forms.BindingSource pHONGGDBindingSource;
        private BeVietHung_QLTKDataSetTableAdapters.PHONGGDTableAdapter pHONGGDTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn mAPHONGDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tENPHONGDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dIADIEMDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dIENTHOAIDataGridViewTextBoxColumn;
    }
}