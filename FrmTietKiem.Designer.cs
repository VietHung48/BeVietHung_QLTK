namespace BeVietHung_QLTK
{
    partial class FrmTietKiem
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
			this.txtLaiSuat = new System.Windows.Forms.TextBox();
			this.txtLoaiTien = new System.Windows.Forms.TextBox();
			this.lblLaiSuat = new System.Windows.Forms.Label();
			this.lblLoaiTien = new System.Windows.Forms.Label();
			this.btnThoat = new System.Windows.Forms.Button();
			this.btnXoaDuLieu = new System.Windows.Forms.Button();
			this.btnSuaDuLieu = new System.Windows.Forms.Button();
			this.btnLuuDuLieu = new System.Windows.Forms.Button();
			this.btnTaoMoi = new System.Windows.Forms.Button();
			this.txtTenLoai = new System.Windows.Forms.TextBox();
			this.txtMaLoai = new System.Windows.Forms.TextBox();
			this.Data_GD = new System.Windows.Forms.DataGridView();
			this.mALOAIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.tENLOAIDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.kYHANDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.lOAITIENDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.lAISUATDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.lOAITKBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.beVietHung_QLTKDataSet = new BeVietHung_QLTK.BeVietHung_QLTKDataSet();
			this.lblTenLoai = new System.Windows.Forms.Label();
			this.lblMaLoai = new System.Windows.Forms.Label();
			this.lblTitle = new System.Windows.Forms.Label();
			this.lblKyHan = new System.Windows.Forms.Label();
			this.txtKyHan = new System.Windows.Forms.TextBox();
			this.lOAITKTableAdapter = new BeVietHung_QLTK.BeVietHung_QLTKDataSetTableAdapters.LOAITKTableAdapter();
			((System.ComponentModel.ISupportInitialize)(this.Data_GD)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lOAITKBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.beVietHung_QLTKDataSet)).BeginInit();
			this.SuspendLayout();
			// 
			// txtLaiSuat
			// 
			this.txtLaiSuat.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.txtLaiSuat.Location = new System.Drawing.Point(342, 348);
			this.txtLaiSuat.Name = "txtLaiSuat";
			this.txtLaiSuat.Size = new System.Drawing.Size(574, 32);
			this.txtLaiSuat.TabIndex = 5;
			// 
			// txtLoaiTien
			// 
			this.txtLoaiTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.txtLoaiTien.Location = new System.Drawing.Point(342, 294);
			this.txtLoaiTien.Name = "txtLoaiTien";
			this.txtLoaiTien.Size = new System.Drawing.Size(574, 32);
			this.txtLoaiTien.TabIndex = 4;
			// 
			// lblLaiSuat
			// 
			this.lblLaiSuat.AutoSize = true;
			this.lblLaiSuat.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.lblLaiSuat.Location = new System.Drawing.Point(175, 354);
			this.lblLaiSuat.Name = "lblLaiSuat";
			this.lblLaiSuat.Size = new System.Drawing.Size(98, 26);
			this.lblLaiSuat.TabIndex = 56;
			this.lblLaiSuat.Text = "Lãi Suất:";
			// 
			// lblLoaiTien
			// 
			this.lblLoaiTien.AutoSize = true;
			this.lblLoaiTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.lblLoaiTien.Location = new System.Drawing.Point(175, 300);
			this.lblLoaiTien.Name = "lblLoaiTien";
			this.lblLoaiTien.Size = new System.Drawing.Size(106, 26);
			this.lblLoaiTien.TabIndex = 57;
			this.lblLoaiTien.Text = "Loại Tiền:";
			// 
			// btnThoat
			// 
			this.btnThoat.BackColor = System.Drawing.SystemColors.Window;
			this.btnThoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnThoat.Location = new System.Drawing.Point(1032, 464);
			this.btnThoat.Name = "btnThoat";
			this.btnThoat.Size = new System.Drawing.Size(215, 53);
			this.btnThoat.TabIndex = 51;
			this.btnThoat.Text = "Thoát";
			this.btnThoat.UseVisualStyleBackColor = false;
			this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click_1);
			// 
			// btnXoaDuLieu
			// 
			this.btnXoaDuLieu.BackColor = System.Drawing.SystemColors.Window;
			this.btnXoaDuLieu.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnXoaDuLieu.Location = new System.Drawing.Point(1032, 381);
			this.btnXoaDuLieu.Name = "btnXoaDuLieu";
			this.btnXoaDuLieu.Size = new System.Drawing.Size(215, 53);
			this.btnXoaDuLieu.TabIndex = 50;
			this.btnXoaDuLieu.Text = "Xóa Dữ Liệu";
			this.btnXoaDuLieu.UseVisualStyleBackColor = false;
			// 
			// btnSuaDuLieu
			// 
			this.btnSuaDuLieu.BackColor = System.Drawing.SystemColors.Window;
			this.btnSuaDuLieu.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnSuaDuLieu.Location = new System.Drawing.Point(1032, 298);
			this.btnSuaDuLieu.Name = "btnSuaDuLieu";
			this.btnSuaDuLieu.Size = new System.Drawing.Size(215, 53);
			this.btnSuaDuLieu.TabIndex = 49;
			this.btnSuaDuLieu.Text = "Sửa Dữ Liệu";
			this.btnSuaDuLieu.UseVisualStyleBackColor = false;
			// 
			// btnLuuDuLieu
			// 
			this.btnLuuDuLieu.BackColor = System.Drawing.SystemColors.Window;
			this.btnLuuDuLieu.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnLuuDuLieu.Location = new System.Drawing.Point(1032, 215);
			this.btnLuuDuLieu.Name = "btnLuuDuLieu";
			this.btnLuuDuLieu.Size = new System.Drawing.Size(215, 53);
			this.btnLuuDuLieu.TabIndex = 48;
			this.btnLuuDuLieu.Text = "Chèn Dữ Liệu";
			this.btnLuuDuLieu.UseVisualStyleBackColor = false;
			this.btnLuuDuLieu.Click += new System.EventHandler(this.btnLuuDuLieu_Click);
			// 
			// btnTaoMoi
			// 
			this.btnTaoMoi.BackColor = System.Drawing.SystemColors.Window;
			this.btnTaoMoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnTaoMoi.Location = new System.Drawing.Point(1032, 132);
			this.btnTaoMoi.Name = "btnTaoMoi";
			this.btnTaoMoi.Size = new System.Drawing.Size(215, 53);
			this.btnTaoMoi.TabIndex = 47;
			this.btnTaoMoi.Text = "Tạo Mới";
			this.btnTaoMoi.UseVisualStyleBackColor = false;
			this.btnTaoMoi.Click += new System.EventHandler(this.btnTaoMoi_Click);
			// 
			// txtTenLoai
			// 
			this.txtTenLoai.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.txtTenLoai.Location = new System.Drawing.Point(342, 186);
			this.txtTenLoai.Name = "txtTenLoai";
			this.txtTenLoai.Size = new System.Drawing.Size(574, 32);
			this.txtTenLoai.TabIndex = 2;
			// 
			// txtMaLoai
			// 
			this.txtMaLoai.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.txtMaLoai.Location = new System.Drawing.Point(342, 132);
			this.txtMaLoai.Name = "txtMaLoai";
			this.txtMaLoai.Size = new System.Drawing.Size(574, 32);
			this.txtMaLoai.TabIndex = 1;
			// 
			// Data_GD
			// 
			this.Data_GD.AutoGenerateColumns = false;
			this.Data_GD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.Data_GD.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.mALOAIDataGridViewTextBoxColumn,
            this.tENLOAIDataGridViewTextBoxColumn,
            this.kYHANDataGridViewTextBoxColumn,
            this.lOAITIENDataGridViewTextBoxColumn,
            this.lAISUATDataGridViewTextBoxColumn});
			this.Data_GD.DataSource = this.lOAITKBindingSource;
			this.Data_GD.Location = new System.Drawing.Point(180, 412);
			this.Data_GD.Name = "Data_GD";
			this.Data_GD.RowHeadersWidth = 51;
			this.Data_GD.RowTemplate.Height = 24;
			this.Data_GD.Size = new System.Drawing.Size(736, 220);
			this.Data_GD.TabIndex = 55;
			// 
			// mALOAIDataGridViewTextBoxColumn
			// 
			this.mALOAIDataGridViewTextBoxColumn.DataPropertyName = "MALOAI";
			this.mALOAIDataGridViewTextBoxColumn.HeaderText = "MALOAI";
			this.mALOAIDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.mALOAIDataGridViewTextBoxColumn.Name = "mALOAIDataGridViewTextBoxColumn";
			this.mALOAIDataGridViewTextBoxColumn.Width = 125;
			// 
			// tENLOAIDataGridViewTextBoxColumn
			// 
			this.tENLOAIDataGridViewTextBoxColumn.DataPropertyName = "TENLOAI";
			this.tENLOAIDataGridViewTextBoxColumn.HeaderText = "TENLOAI";
			this.tENLOAIDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.tENLOAIDataGridViewTextBoxColumn.Name = "tENLOAIDataGridViewTextBoxColumn";
			this.tENLOAIDataGridViewTextBoxColumn.Width = 125;
			// 
			// kYHANDataGridViewTextBoxColumn
			// 
			this.kYHANDataGridViewTextBoxColumn.DataPropertyName = "KYHAN";
			this.kYHANDataGridViewTextBoxColumn.HeaderText = "KYHAN";
			this.kYHANDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.kYHANDataGridViewTextBoxColumn.Name = "kYHANDataGridViewTextBoxColumn";
			this.kYHANDataGridViewTextBoxColumn.Width = 125;
			// 
			// lOAITIENDataGridViewTextBoxColumn
			// 
			this.lOAITIENDataGridViewTextBoxColumn.DataPropertyName = "LOAITIEN";
			this.lOAITIENDataGridViewTextBoxColumn.HeaderText = "LOAITIEN";
			this.lOAITIENDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.lOAITIENDataGridViewTextBoxColumn.Name = "lOAITIENDataGridViewTextBoxColumn";
			this.lOAITIENDataGridViewTextBoxColumn.Width = 125;
			// 
			// lAISUATDataGridViewTextBoxColumn
			// 
			this.lAISUATDataGridViewTextBoxColumn.DataPropertyName = "LAISUAT";
			this.lAISUATDataGridViewTextBoxColumn.HeaderText = "LAISUAT";
			this.lAISUATDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.lAISUATDataGridViewTextBoxColumn.Name = "lAISUATDataGridViewTextBoxColumn";
			this.lAISUATDataGridViewTextBoxColumn.Width = 125;
			// 
			// lOAITKBindingSource
			// 
			this.lOAITKBindingSource.DataMember = "LOAITK";
			this.lOAITKBindingSource.DataSource = this.beVietHung_QLTKDataSet;
			// 
			// beVietHung_QLTKDataSet
			// 
			this.beVietHung_QLTKDataSet.DataSetName = "BeVietHung_QLTKDataSet";
			this.beVietHung_QLTKDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
			// 
			// lblTenLoai
			// 
			this.lblTenLoai.AutoSize = true;
			this.lblTenLoai.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.lblTenLoai.Location = new System.Drawing.Point(175, 192);
			this.lblTenLoai.Name = "lblTenLoai";
			this.lblTenLoai.Size = new System.Drawing.Size(101, 26);
			this.lblTenLoai.TabIndex = 53;
			this.lblTenLoai.Text = "Tên Loại:";
			// 
			// lblMaLoai
			// 
			this.lblMaLoai.AutoSize = true;
			this.lblMaLoai.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.lblMaLoai.Location = new System.Drawing.Point(175, 138);
			this.lblMaLoai.Name = "lblMaLoai";
			this.lblMaLoai.Size = new System.Drawing.Size(95, 26);
			this.lblMaLoai.TabIndex = 54;
			this.lblMaLoai.Text = "Mã Loại:";
			// 
			// lblTitle
			// 
			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitle.Location = new System.Drawing.Point(454, 52);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(579, 39);
			this.lblTitle.TabIndex = 52;
			this.lblTitle.Text = "THÔNG TIN CÁC LOẠI TIẾT KIỆM";
			// 
			// lblKyHan
			// 
			this.lblKyHan.AutoSize = true;
			this.lblKyHan.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.lblKyHan.Location = new System.Drawing.Point(175, 246);
			this.lblKyHan.Name = "lblKyHan";
			this.lblKyHan.Size = new System.Drawing.Size(84, 26);
			this.lblKyHan.TabIndex = 53;
			this.lblKyHan.Text = "Kỳ Hạn";
			this.lblKyHan.Click += new System.EventHandler(this.label1_Click);
			// 
			// txtKyHan
			// 
			this.txtKyHan.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
			this.txtKyHan.Location = new System.Drawing.Point(342, 240);
			this.txtKyHan.Name = "txtKyHan";
			this.txtKyHan.Size = new System.Drawing.Size(574, 32);
			this.txtKyHan.TabIndex = 3;
			// 
			// lOAITKTableAdapter
			// 
			this.lOAITKTableAdapter.ClearBeforeFill = true;
			// 
			// FrmTietKiem
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1423, 681);
			this.Controls.Add(this.txtLaiSuat);
			this.Controls.Add(this.txtLoaiTien);
			this.Controls.Add(this.lblLaiSuat);
			this.Controls.Add(this.lblLoaiTien);
			this.Controls.Add(this.btnThoat);
			this.Controls.Add(this.btnXoaDuLieu);
			this.Controls.Add(this.btnSuaDuLieu);
			this.Controls.Add(this.btnLuuDuLieu);
			this.Controls.Add(this.btnTaoMoi);
			this.Controls.Add(this.txtKyHan);
			this.Controls.Add(this.txtTenLoai);
			this.Controls.Add(this.txtMaLoai);
			this.Controls.Add(this.Data_GD);
			this.Controls.Add(this.lblKyHan);
			this.Controls.Add(this.lblTenLoai);
			this.Controls.Add(this.lblMaLoai);
			this.Controls.Add(this.lblTitle);
			this.Name = "FrmTietKiem";
			this.Text = "FrmTietKiem";
			this.Load += new System.EventHandler(this.FrmTietKiem_Load);
			((System.ComponentModel.ISupportInitialize)(this.Data_GD)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lOAITKBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.beVietHung_QLTKDataSet)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtLaiSuat;
        private System.Windows.Forms.TextBox txtLoaiTien;
        private System.Windows.Forms.Label lblLaiSuat;
        private System.Windows.Forms.Label lblLoaiTien;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnXoaDuLieu;
        private System.Windows.Forms.Button btnSuaDuLieu;
        private System.Windows.Forms.Button btnLuuDuLieu;
        private System.Windows.Forms.Button btnTaoMoi;
        private System.Windows.Forms.TextBox txtTenLoai;
        private System.Windows.Forms.TextBox txtMaLoai;
        private System.Windows.Forms.DataGridView Data_GD;
        private System.Windows.Forms.Label lblTenLoai;
        private System.Windows.Forms.Label lblMaLoai;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblKyHan;
        private System.Windows.Forms.TextBox txtKyHan;
		private BeVietHung_QLTKDataSet beVietHung_QLTKDataSet;
		private System.Windows.Forms.BindingSource lOAITKBindingSource;
		private BeVietHung_QLTKDataSetTableAdapters.LOAITKTableAdapter lOAITKTableAdapter;
		private System.Windows.Forms.DataGridViewTextBoxColumn mALOAIDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn tENLOAIDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn kYHANDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn lOAITIENDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn lAISUATDataGridViewTextBoxColumn;
	}
}