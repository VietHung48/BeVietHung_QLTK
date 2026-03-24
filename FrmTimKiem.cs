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
    public partial class FrmTimKiem : Form
    {
        public FrmTimKiem()
        {
            InitializeComponent();
        }

        private void btnTaoMoi_Click(object sender, EventArgs e)
        {
			try
			{
				KetNoi_DuLieu kn = new KetNoi_DuLieu();
				kn.MoKetNoi_DuLieu();
				DataTable dt = new DataTable();

				if (rdbNhanVien.Checked)
				{
					string sql = "SELECT * FROM NHANVIEN WHERE MANV LIKE @MANV";
					SqlCommand cmd = new SqlCommand(sql, kn.cnn);
					cmd.Parameters.Add("@MANV", SqlDbType.NVarChar, 10).Value = "%" + txtMaNhanVien.Text + "%";
					SqlDataAdapter da = new SqlDataAdapter(cmd);
					da.Fill(dt);
				}
				else if (rdbHoTen.Checked)
				{
					string sql = "SELECT * FROM NHANVIEN WHERE HOTEN LIKE @HOTEN";
					SqlCommand cmd = new SqlCommand(sql, kn.cnn);
					cmd.Parameters.Add("@HOTEN", SqlDbType.NVarChar, 50).Value = "%" + txtHoTen.Text + "%";
					SqlDataAdapter da = new SqlDataAdapter(cmd);
					da.Fill(dt);
				}
				else if (rdbGiaoDich.Checked)
				{
					string sql = "SELECT * FROM PHONGGD WHERE MAPHONG LIKE @MAPHONG";
					SqlCommand cmd = new SqlCommand(sql, kn.cnn);
					cmd.Parameters.Add("@MAPHONG", SqlDbType.NVarChar, 10).Value = "%" + cboGiaoDich.Text + "%";
					SqlDataAdapter da = new SqlDataAdapter(cmd);
					da.Fill(dt);
				}

				Data_GD.DataSource = dt;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi: " + ex.Message);
			}
		}

		private void FrmTimKiem_Load(object sender, EventArgs e)
		{
			MAPHONG();

		}

		private void rdbNhanVien_CheckedChanged(object sender, EventArgs e)
		{

		}

		private void btnClear_Click(object sender, EventArgs e)
		{
			txtMaNhanVien.Text = "";
			txtHoTen.Text = "";
			cboGiaoDich.Text = "";
			txtMaNhanVien.Focus();
		}

		private void btnThoat_Click(object sender, EventArgs e)
		{
			try{ 
				if (MessageBox.Show("Bạn có chắc muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					this.Close();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi: " + ex.Message);
			}
		}
		private void MAPHONG()
		{
			KetNoi_DuLieu kn = new KetNoi_DuLieu();
			DataTable dta = kn.LayBang("SELECT MAPHONG FROM PHONGGD");

			cboGiaoDich.DataSource = null; // reset trước để tránh lỗi binding cũ
			cboGiaoDich.DataSource = dta;
			cboGiaoDich.DisplayMember = "MAPHONG"; 
			cboGiaoDich.ValueMember = "MAPHONG";   
		}
	}
}
