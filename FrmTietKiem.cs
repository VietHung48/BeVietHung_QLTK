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
    public partial class FrmTietKiem : Form
    {
        public FrmTietKiem()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

		private void btnTaoMoi_Click(object sender, EventArgs e)
		{
			txtKyHan.Text = "";
			txtLaiSuat.Text = "";
			txtLoaiTien.Text = "";
			txtMaLoai.Text = "";
			txtTenLoai.Text = "";
			txtMaLoai.Focus();
		}

		private void FrmTietKiem_Load(object sender, EventArgs e)
		{
			// TODO: This line of code loads data into the 'beVietHung_QLTKDataSet.LOAITK' table. You can move, or remove it, as needed.
			this.lOAITKTableAdapter.Fill(this.beVietHung_QLTKDataSet.LOAITK);
			HIENTHIDULIEU();
		}

		private void btnLuuDuLieu_Click(object sender, EventArgs e)
		{
			try
			{
				KetNoi_DuLieu kn = new KetNoi_DuLieu();
				kn.MoKetNoi_DuLieu();

				string sql = "INSERT INTO LOAITK(MALOAI, TENLOAI, KYHAN, LOAITIEN, LAISUAT) VALUES (@MALOAI, @TENLOAI, @KYHAN, @LOAITIEN, @LAISUAT)";
				SqlCommand cmd = new SqlCommand(sql, kn.cnn);

				kn.cmd.Parameters.Add("@MALOAI", SqlDbType.VarChar, 10).Value = txtMaLoai.Text;
				kn.cmd.Parameters.Add("@TENLOAI", SqlDbType.NVarChar, 50).Value = txtTenLoai.Text;
				kn.cmd.Parameters.Add("@KYHAN", SqlDbType.Int).Value = int.Parse(txtKyHan.Text);
				kn.cmd.Parameters.Add("@LOAITIEN", SqlDbType.Int).Value = (txtLoaiTien.Text);
				kn.cmd.Parameters.Add("@LAISUAT", SqlDbType.Int).Value = int.Parse(txtLaiSuat.Text);
				cmd.ExecuteNonQuery();
				kn.DongKetNoi_DuLieu();

				Data_GD.DataSource = kn.LayBang("SELECT * FROM LOAITK");
			}
			catch (SqlException ex)
			{
				if (ex.Number == 2627 || ex.Number == 2601)
				{
					MessageBox.Show("Mã Loại tiết kiệm đã tồn tại, vui lòng nhập mã khác!");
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

				string sql = "UPDATE LOAITK SET TENLOAI = @TENLOAI, KYHAN = @KYHAN, LOAITIEN = @LOAITIEN, LAISUAT  = @LAISUAT WHERE MALOAI = @MALOAI";
				SqlCommand cmd = new SqlCommand(sql, kn.cnn);

				//kn.cmd = new SqlCommand(sql, kn.cnn);
				kn.cmd.Parameters.Add("@MALOAI", SqlDbType.VarChar, 10).Value = txtMaLoai.Text;
				kn.cmd.Parameters.Add("@TENLOAI", SqlDbType.NVarChar, 50).Value = txtTenLoai.Text;
				kn.cmd.Parameters.Add("@KYHAN", SqlDbType.Int).Value = int.Parse(txtKyHan.Text);
				kn.cmd.Parameters.Add("@LOAITIEN", SqlDbType.Int).Value = (txtLoaiTien.Text);
				kn.cmd.Parameters.Add("@LAISUAT", SqlDbType.Int).Value = int.Parse(txtLaiSuat.Text);

				kn.cmd.ExecuteNonQuery();
				kn.DongKetNoi_DuLieu();
				Data_GD.DataSource = kn.LayBang("SELECT * FROM LOAITK");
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
				if (MessageBox.Show("Bạn có chắc muốn xóa loại tiết kiệm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					KetNoi_DuLieu kn = new KetNoi_DuLieu();
					kn.MoKetNoi_DuLieu();
					string sql = "DELETE FROM LOAITK WHERE MALOAI = @MALOAI";
					kn.cmd = new SqlCommand(sql, kn.cnn);
					//kn.cmd.Parameters.AddWithValue("@MaLop", txtMaLop.Text);
					kn.cmd.Parameters.Add("@MALOAI", SqlDbType.VarChar, 10).Value = txtMaLoai.Text;
					kn.cmd.ExecuteNonQuery();
					kn.DongKetNoi_DuLieu();
					Data_GD.DataSource = kn.LayBang("SELECT * FROM LOAITK");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi: " + ex.Message);
			}
		}

		
		private void HIENTHIDULIEU()
		{
			txtMaLoai.DataBindings.Clear();
			txtTenLoai.DataBindings.Clear();
			txtKyHan.DataBindings.Clear();
			txtLoaiTien.DataBindings.Clear();
			txtLaiSuat.DataBindings.Clear();

			txtMaLoai.DataBindings.Add("Text", Data_GD.DataSource, "MALOAI", true, DataSourceUpdateMode.Never);
			txtTenLoai.DataBindings.Add("Text", Data_GD.DataSource, "TENLOAI", true, DataSourceUpdateMode.Never);
			txtKyHan.DataBindings.Add("Text", Data_GD.DataSource, "KYHAN", true, DataSourceUpdateMode.Never);
			txtLoaiTien.DataBindings.Add("Text", Data_GD.DataSource, "LOAITIEN", true, DataSourceUpdateMode.Never);
			txtLaiSuat.DataBindings.Add("Text", Data_GD.DataSource, "LAISUAT", true, DataSourceUpdateMode.Never);

		}

		private void btnThoat_Click_1(object sender, EventArgs e)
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
	}
}
