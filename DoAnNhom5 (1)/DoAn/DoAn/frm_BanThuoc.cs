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

namespace DoAn
{
    public partial class frm_BanThuoc : Form
    {
        KetNoi kn = new KetNoi();
        public frm_BanThuoc()
        {
            InitializeComponent();
        }

        public void LoadGH()
        {
            string sql = "SELECT * FROM SANPHAMGH";
            dt_GioHang.DataSource = kn.LoadDL(sql);
        }
        private void frm_BanThuoc_Load(object sender, EventArgs e)
        {
            List<int> mathuocList = new List<int>();
            string sql = "SELECT MaThuoc from THUOC";
            SqlCommand command = new SqlCommand(sql, kn.Cnn);
            kn.Cnn.Open();
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                int mathuoc = reader.GetInt32(0);
                mathuocList.Add(mathuoc);
            }
            kn.Cnn.Close();
            cb_mathuoc.Items.AddRange(mathuocList.Cast<object>().ToArray());
            LoadGH();
        }

        private void cb_mathuoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            string sql = "Select TenThuoc, DonGia from THUOC where MaThuoc = '"+ cb_mathuoc.SelectedItem.ToString()+ "'";
            SqlCommand command = new SqlCommand(sql, kn.Cnn);
            kn.Cnn.Open();
            SqlDataReader reader = command.ExecuteReader();
            string tenthuoc = "";
            string dongia = "";
            while (reader.Read())
            {
                tenthuoc = reader.GetString(0);
                dongia = reader.GetDouble(1).ToString();
            }
            txt_tenthuoc.Text = tenthuoc;
            txt_dongia.Text = dongia;
            kn.Cnn.Close();

        }

        private void btn_DatHang_Click(object sender, EventArgs e)
        {
           
            float thanhtien = float.Parse(txt_SoLuong.Text) * float.Parse(txt_dongia.Text);
            string sql = "INSERT INTO SANPHAMGH VALUES ('" + cb_mathuoc.SelectedItem.ToString() + "', N'" + txt_tenthuoc.Text + "', N'" + txt_SoLuong.Text + "', N'" + txt_dongia.Text + "',  '" + thanhtien.ToString() + "')";
            int kq = kn.ThemXoaSua(sql);
            if (kq >= 1) MessageBox.Show("Thêm vào giỏ hàng thành công!");
            else MessageBox.Show("Thêm vào giỏ hàng thất bại!");
            string sql1 = "UPDATE THUOC SET SoLuong = SoLuong - " + int.Parse(txt_SoLuong.Text) + " WHERE MaThuoc = '" + cb_mathuoc.SelectedItem.ToString() + "'";
            kn.ThemXoaSua(sql1);
            txt_dongia.Text = "";
            txt_SoLuong.Clear();
            txt_tenthuoc.Clear();
            cb_mathuoc.Text = "";
            LoadGH();
        }

        private void btn_xoathuoc__Click(object sender, EventArgs e)
        {
            string mathuoc = dt_GioHang.CurrentRow.Cells["MaThuoc"].Value.ToString();
            string sql1 = "UPDATE THUOC SET SoLuong = SoLuong + " + int.Parse(txt_SoLuong.Text) + " WHERE MaThuoc = '" + mathuoc + "'";
            kn.ThemXoaSua(sql1);
            string sql = "DELETE SANPHAMGH WHERE MaThuoc = '" + mathuoc + "'";
            int kq = kn.ThemXoaSua(sql);
            if (kq >= 1) MessageBox.Show("Xóa thuốc khỏi giỏ hàng thành công!");
            else MessageBox.Show("Xóa thuốc khỏi giỏ hàng thất bại!");
            LoadGH();
        }

        private void btn_tinhtien_Click(object sender, EventArgs e)
        {
            string sql = "SELECT  SUM(ThanhTien) FROM SANPHAMGH";
            var tongtien = kn.LayGT(sql);
            MessageBox.Show("Tổng tiền hóa đơn " + tongtien);
            string sql1 = "TRUNCATE TABLE SANPHAMGH";
            kn.ThemXoaSua(sql1);
            LoadGH();
        }

        private void btn_suadh_Click(object sender, EventArgs e)
        {
            string mathuoc = dt_GioHang.CurrentRow.Cells["MaThuoc"].Value.ToString();
            string sql = "UPDATE SANPHAMGH SET  TenThuoc = N'" + txt_tenthuoc.Text + "', SoLuong =  N'" + txt_SoLuong.Text + "', DonGia = '" + txt_dongia.Text + "' WHERE MaThuoc = '" + mathuoc + "'";
            int kq = kn.ThemXoaSua(sql);
            if (kq >= 1) MessageBox.Show("Cập nhật giỏ hàng thành công!");
            else MessageBox.Show("Cập nhật giỏ hàng thất bại!");
            LoadGH();
        }

        private void dt_GioHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            cb_mathuoc.Text = "";
            cb_mathuoc.SelectedText = dt_GioHang.CurrentRow.Cells["MaThuoc"].Value.ToString();
            txt_tenthuoc.Text = dt_GioHang.CurrentRow.Cells["TenThuoc"].Value.ToString();
            txt_SoLuong.Text = dt_GioHang.CurrentRow.Cells["SoLuong"].Value.ToString();
            txt_dongia.Text = dt_GioHang.CurrentRow.Cells["DonGia"].Value.ToString();
           
        }
    }
}
