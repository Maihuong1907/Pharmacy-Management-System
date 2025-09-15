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
    public partial class frm_DN : Form
    {
        KetNoi kn = new KetNoi();
        public frm_DN()
        {
            InitializeComponent();
        }

        private void btn_dangnhap_Click(object sender, EventArgs e)
        {
            string sql = "SELECT COUNT(*) FROM NGUOIDUNG WHERE user = '" + txt_dangnhap.Text + "' AND password = '" + txt_matkhau.Text + "'";
            object kq = kn.LayGT(sql);
            string vaiTro = txt_dangnhap.Text.ToString();
            if (kq != null && vaiTro == "admin")
            {
                frm_QLTK qltk = new frm_QLTK();
                qltk.Show();
            }
            else if (kq != null && vaiTro != "admin")
            {
                frm_QLT qlt = new frm_QLT();
                qlt.Show();
            }
            else
            {
                MessageBox.Show("Đăng nhập thất bại!");
            }
        }

        private void btn_nhaplai_Click(object sender, EventArgs e)
        {
            txt_dangnhap.Clear();
            txt_matkhau.Clear();
        }

        private void btn_thoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
