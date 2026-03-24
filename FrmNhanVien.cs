using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BeVietHung_QLTK
{
    public partial class FrmNhanVien : Form
    {
        public FrmNhanVien()
        {
            InitializeComponent();
        }

		private void btnTaoMoi_Click(object sender, EventArgs e)
		{
			txtMaNhanVien.Text = "";
			txtTenNhanVien.Text = "";
			dtpNgaySInh.Text = "";
			txtDiaChi.Text = "";
			txtDienThoai.Text = "";
			txtMaPhong.Text = "";
			txtMaNhanVien.Focus();
		}

		private void btnLuuDuLieu_Click(object sender, EventArgs e)
		{
			try
			{
				KetNoi_DuLieu kn = new KetNoi_DuLieu();
				kn.MoKetNoi_DuLieu();

				string sql = "INSERT INTO NHANVIEN(MANV, HOTEN, NGAYSINH, DIACHI, DIENTHOAI, MAPHONG) VALUES (@MANV, @HOTEN, @NGAYSINH, @DIENTHOAI, @MAPHONG)";
				SqlCommand cmd = new SqlCommand(sql, kn.cnn);

				kn.cmd.Parameters.Add("@MANV", SqlDbType.VarChar, 10).Value = txtMaNhanVien.Text;
				kn.cmd.Parameters.Add("@HOTEN", SqlDbType.NVarChar, 50).Value = txtTenNhanVien.Text;
				kn.cmd.Parameters.Add("@NGAYSINH", SqlDbType.Date).Value = dtpNgaySInh.Value;
				kn.cmd.Parameters.Add("@DIACHI", SqlDbType.NVarChar,50).Value = (txtDiaChi.Text);
				kn.cmd.Parameters.Add("@DIENTHOAI", SqlDbType.VarChar, 15).Value = (txtDienThoai.Text);
				kn.cmd.Parameters.Add("@MAPHONG", SqlDbType.VarChar,10).Value = (txtMaPhong.Text);

				cmd.ExecuteNonQuery();
				kn.DongKetNoi_DuLieu();

				Data_GD.DataSource = kn.LayBang("SELECT * FROM NHANVIEN");
			}
			catch (SqlException ex)
			{
				if (ex.Number == 2627 || ex.Number == 2601)
				{
					MessageBox.Show("Mã Nhân Viên đã tồn tại, vui lòng nhập mã khác!");
				}
				else
				{
					MessageBox.Show("Lỗi CSDL: " + ex.Message);
				}
			}
			catch (Exception)
			{
				MessageBox.Show("Có lỗi xảy ra trong chương trình!");
			}
		}

		private void btnSuaDuLieu_Click(object sender, EventArgs e)
		{
			try
			{
				KetNoi_DuLieu kn = new KetNoi_DuLieu();
				kn.MoKetNoi_DuLieu();

				string sql = "UPDATE NHANVIEN SET HOTEN = @HOTEN, NGAYSINH = @NGAYSINH, DIACHI = @DIACHI, DIENTHOAI  = @DIENTHOAI, MAPHONG = @MAPHONG WHERE MALOAI = @MALOAI";
				SqlCommand cmd = new SqlCommand(sql, kn.cnn);

				//kn.cmd = new SqlCommand(sql, kn.cnn);
				kn.cmd.Parameters.Add("@MANV", SqlDbType.VarChar, 10).Value = txtMaNhanVien.Text;
				kn.cmd.Parameters.Add("@HOTEN", SqlDbType.NVarChar, 50).Value = txtTenNhanVien.Text;
				kn.cmd.Parameters.Add("@NGAYSINH", SqlDbType.Date).Value = dtpNgaySInh.Value;
				kn.cmd.Parameters.Add("@DIACHI", SqlDbType.NVarChar, 50).Value = (txtDiaChi.Text);
				kn.cmd.Parameters.Add("@DIENTHOAI", SqlDbType.VarChar, 15).Value = (txtDienThoai.Text);
				kn.cmd.Parameters.Add("@MAPHONG", SqlDbType.VarChar, 10).Value = (txtMaPhong.Text);
				kn.cmd.ExecuteNonQuery();
				kn.DongKetNoi_DuLieu();
				Data_GD.DataSource = kn.LayBang("SELECT * FROM NHANVIEN");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi: " + ex.Message);
			}
		}

		private void btnXoaDuLieu_Click(object sender, EventArgs e)
		{
			try
			{
				if (MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					KetNoi_DuLieu kn = new KetNoi_DuLieu();
					kn.MoKetNoi_DuLieu();
					string sql = "DELETE FROM NHANVIEN WHERE MANV = @MANV";
					kn.cmd = new SqlCommand(sql, kn.cnn);
					//kn.cmd.Parameters.AddWithValue("@MaLop", txtMaLop.Text);
					kn.cmd.Parameters.Add("@MALOAI", SqlDbType.VarChar, 10).Value = txtMaNhanVien.Text;
					kn.cmd.ExecuteNonQuery();
					kn.DongKetNoi_DuLieu();
					Data_GD.DataSource = kn.LayBang("SELECT * FROM NHANVIEN");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi: " + ex.Message);
			}
		}

		private void btnThoat_Click(object sender, EventArgs e)
		{
			try
			{
				this.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi: " + ex.Message);
			}
		}

		private void FrmNhanVien_Load(object sender, EventArgs e)
		{
			// TODO: This line of code loads data into the 'beVietHung_QLTKDataSet.NHANVIEN' table. You can move, or remove it, as needed.
			this.nHANVIENTableAdapter.Fill(this.beVietHung_QLTKDataSet.NHANVIEN);
			// TODO: This line of code loads data into the 'beVietHung_QLTKDataSet.LOAITK' table. You can move, or remove it, as needed.
			this.lOAITKTableAdapter.Fill(this.beVietHung_QLTKDataSet.LOAITK);
			HIENTHIDULIEU();
		}
		private void HIENTHIDULIEU()
		{
			txtMaNhanVien.DataBindings.Clear();
			txtTenNhanVien.DataBindings.Clear();
			dtpNgaySInh.DataBindings.Clear();
			txtMaPhong.DataBindings.Clear();
			txtDienThoai.DataBindings.Clear();
			txtDiaChi.DataBindings.Clear();

			txtMaNhanVien.DataBindings.Add("Text", Data_GD.DataSource, "MANV", true, DataSourceUpdateMode.Never);
			txtTenNhanVien.DataBindings.Add("Text", Data_GD.DataSource, "HOTEN", true, DataSourceUpdateMode.Never);
			dtpNgaySInh.DataBindings.Add("Text", Data_GD.DataSource, "NGAYSINH", true, DataSourceUpdateMode.Never);
			txtDiaChi.DataBindings.Add("Text", Data_GD.DataSource, "DIACHI", true, DataSourceUpdateMode.Never);
			txtDienThoai.DataBindings.Add("Text", Data_GD.DataSource, "DIENTHOAI", true, DataSourceUpdateMode.Never);
			txtMaPhong.DataBindings.Add("Text", Data_GD.DataSource, "MAPHONG", true, DataSourceUpdateMode.Never);

		}
	}
}
