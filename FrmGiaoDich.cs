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
    public partial class FrmGiaoDich : Form
    {
        public FrmGiaoDich()
        {
            InitializeComponent();
        }

        private void txtNoiSinh_TextChanged(object sender, EventArgs e)
        {

        }

        private void FrmGiaoDich_Load(object sender, EventArgs e)
        {
			// TODO: This line of code loads data into the 'beVietHung_QLTKDataSet.PHONGGD' table. You can move, or remove it, as needed.
			this.pHONGGDTableAdapter.Fill(this.beVietHung_QLTKDataSet.PHONGGD);
			// TODO: This line of code loads data into the 'beVietHung_QLTKDataSet.LOAITK' table. You can move, or remove it, as needed.
			this.lOAITKTableAdapter.Fill(this.beVietHung_QLTKDataSet.LOAITK);
			HIENTHIDULIEU();
		}

		private void btnTaoMoi_Click(object sender, EventArgs e)
		{
            txtMaPhong.Text = "";
            txtTenPhong.Text = "";
            txtDiaDiem.Text = "";
            txtDienThoai.Text = "";
            txtMaPhong.Focus();
		}

		private void btnLuuDuLieu_Click(object sender, EventArgs e)
		{
			try
			{
				KetNoi_DuLieu kn = new KetNoi_DuLieu();
				kn.MoKetNoi_DuLieu();

				string sql = "INSERT INTO PHONGGD(MAPHONG, TENPHONG, DIADIEM, DIENTHOAI) VALUES (@MAPHONG, @TENPHONG, @DIADIEM, @DIENTHOAI)";
				SqlCommand cmd = new SqlCommand(sql, kn.cnn);

				cmd.Parameters.Add("@MAPHONG", SqlDbType.VarChar, 10).Value = txtMaPhong.Text;
				cmd.Parameters.Add("@TENPHONG", SqlDbType.NVarChar, 50).Value = txtTenPhong.Text;
				cmd.Parameters.Add("@DIADIEM", SqlDbType.Int).Value = (txtDiaDiem.Text);
				cmd.Parameters.Add("@DIENTHOAI", SqlDbType.Int).Value = (txtDienThoai.Text);
				cmd.ExecuteNonQuery();
				kn.DongKetNoi_DuLieu();

				Data_GD.DataSource = kn.LayBang("SELECT * FROM PHONGGD");
			}
			catch (SqlException ex)
			{
				if (ex.Number == 2627 || ex.Number == 2601)
				{
					MessageBox.Show("Mã Phòng đã tồn tại, vui lòng nhập mã khác!");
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

				string sql = "UPDATE PHONGGD SET TENPHONG = @TENPHONG, DIADIEM = @DIADIEM, DIENTHOAI = @DIENTHOAI WHERE MAPHONG = @MAPHONG";

				kn.cmd = new SqlCommand(sql, kn.cnn);
				kn.cmd.Parameters.AddWithValue("@TENPHONG", txtTenPhong.Text);
				kn.cmd.Parameters.AddWithValue("@DIADIEM", txtDiaDiem.Text);
				kn.cmd.Parameters.AddWithValue("@DIENTHOAI", txtDienThoai.Text);

				kn.cmd.ExecuteNonQuery();
				kn.DongKetNoi_DuLieu();
				Data_GD.DataSource = kn.LayBang("SELECT * FROM PHONGGD");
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
				if (MessageBox.Show("Bạn có chắc muốn xóa phòng giao dịch này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					KetNoi_DuLieu kn = new KetNoi_DuLieu();
					kn.MoKetNoi_DuLieu();
					string sql = "DELETE FROM PHONGGD WHERE MAPHONG = @MAPHONG";
					kn.cmd = new SqlCommand(sql, kn.cnn);
					//kn.cmd.Parameters.AddWithValue("@MaLop", txtMaLop.Text);
					kn.cmd.Parameters.Add("@MAPHONG", SqlDbType.VarChar, 10).Value = txtMaPhong.Text;
					kn.cmd.ExecuteNonQuery();
					kn.DongKetNoi_DuLieu();
					Data_GD.DataSource = kn.LayBang("SELECT * FROM PHONGGD");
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
		private void HIENTHIDULIEU()
		{
			txtMaPhong.DataBindings.Clear();
			txtDiaDiem.DataBindings.Clear();
			txtDienThoai.DataBindings.Clear();
			txtTenPhong.DataBindings.Clear();

			txtMaPhong.DataBindings.Add("Text", Data_GD.DataSource, "MAPHONG", true, DataSourceUpdateMode.Never);
			txtDiaDiem.DataBindings.Add("Text", Data_GD.DataSource, "DIADIEM", true, DataSourceUpdateMode.Never);
			txtDienThoai.DataBindings.Add("Text", Data_GD.DataSource, "DIENTHOAI", true, DataSourceUpdateMode.Never);
			txtTenPhong.DataBindings.Add("Text", Data_GD.DataSource, "TENPHONG", true, DataSourceUpdateMode.Never);

		}
	}
}
