using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAn
{
    class KetNoi
    {
        SqlConnection cnn = new SqlConnection();

        public SqlConnection Cnn { get => cnn; set => cnn = value; }

        public KetNoi()
        {
            Cnn.ConnectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\khoal\source\repos\DoAn\DoAn\QuanLyThuoc.mdf;Integrated Security=True";
        }

        public int ThemXoaSua(string sql)
        {
            SqlCommand cmd = new SqlCommand(sql, Cnn);
            Cnn.Open();
            int kq = cmd.ExecuteNonQuery();
            Cnn.Close();
            return kq;
        }

        public object LayGT(string sql)
        {
            SqlCommand cmd = new SqlCommand(sql, Cnn);
            Cnn.Open();
            object kq = cmd.ExecuteScalar();
            Cnn.Close();
            return kq;
        }

        public DataTable LoadDL(string sql)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(sql, Cnn);
            da.Fill(dt);
            return dt;
        }
    }
}
