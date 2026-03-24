using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeVietHung_QLTK
{
    internal class KetNoi_DuLieu
    {
		public SqlConnection cnn;
		public SqlCommand cmd;
		public DataTable dta;
		public SqlDataAdapter ada;
		public void MoKetNoi_DuLieu()
		{
			string strKetNoi = @"Data Source= A;Initial Catalog=BeVietHung_QLTK;Integrated Security=True";
			cnn = new SqlConnection(strKetNoi);
			cnn.Open();
		}
		public void DongKetNoi_DuLieu()
		{
			if (cnn.State == ConnectionState.Open) {
				cnn.Close();
			}
		}
		public DataTable LayBang(string sql)
		{
			MoKetNoi_DuLieu();
			ada = new SqlDataAdapter(sql, cnn);
			dta = new DataTable();
			ada.Fill(dta);
			return dta;
		}
	}
}
