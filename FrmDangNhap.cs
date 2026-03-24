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
    public partial class FrmDangNhap : Form
    {
		KetNoi_DuLieu kn = new KetNoi_DuLieu();
		public FrmDangNhap()
        {
            InitializeComponent();
			this.AcceptButton = btnDangNhap; // button1 = nút đăng nhập
			this.CancelButton = btnThoat; // btnThoat = nút thoát
		}

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
			if (string.IsNullOrWhiteSpace(txtTenDN.Text) || string.IsNullOrWhiteSpace(txtMatKhau.Text))
			{
				MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
				return;
			}
			try
			{
				kn.MoKetNoi_DuLieu();//Mở kết nối 
				
				string sqlLogin = "Select * from LOGIN where MATK = @MATK and MATKHAU = @MATKHAU";
				kn.cmd = new SqlCommand(sqlLogin, kn.cnn);

				kn.cmd.Parameters.Add("@MATK",SqlDbType.NVarChar,50).Value =  txtTenDN.Text;
				kn.cmd.Parameters.Add("@MATKHAU", SqlDbType.NVarChar, 100).Value = txtMatKhau.Text;


				SqlDataReader DocDL = kn.cmd.ExecuteReader();
				if (DocDL.Read() == true) //Nếu đọc được dữ liệu thì đăng nhập thành công
				{
					MessageBox.Show("Đăng nhập thành công");
					FrmDangNhap.ActiveForm.Hide();
					FrmMain fmain = new FrmMain();
					fmain.Show();
				}
				else
				{
					MessageBox.Show("Đăng nhập thất bại");
				}
			}
			catch (SqlException ex)
			{
				MessageBox.Show("Lỗi CSDL: " + ex.Message);
			}
			catch (Exception)
			{
				MessageBox.Show("Có lỗi xảy ra trong chương trình!");
			}
		}
        
		private void btnThoat_Click(object sender, EventArgs e)
        {
			try
			{
				FrmDangNhap.ActiveForm.Close();
			} 
			catch (Exception)
			{
				MessageBox.Show("Có lỗi xảy ra trong chương trình!");
			}

		}

        private void FrmDangNhap_Load(object sender, EventArgs e)
        {

        }
    }
}
