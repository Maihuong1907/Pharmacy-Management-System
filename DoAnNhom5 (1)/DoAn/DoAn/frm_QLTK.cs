using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn
{
    public partial class frm_QLTK : Form
    {
        KetNoi kn = new KetNoi();
        public frm_QLTK()
        {
            InitializeComponent();
        }
        public void LoadDSND()
        {
            string sql = "SELECT * FROM NGUOIDUNG";
            dt_TK.DataSource = kn.LoadDL(sql);
        }
        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (txt_TenTK.Text == "" || txt_sdt.Text == "" || txt_MatKhau.Text == "" || txt_Email.Text == "" || txt_vaitro.Text =="")
            {
                MessageBox.Show("Chưa nhập đủ thông tin để thêm!");
            }
            string sql = "INSERT INTO NGUOIDUNG VALUES ('" + txt_TenTK.Text + "', N'" + txt_MatKhau.Text + "', N'" + txt_Email.Text + "', N'" + txt_sdt.Text + "', N'" + txt_vaitro.Text + "')";
            int kq = kn.ThemXoaSua(sql);
            if (kq >= 1) MessageBox.Show("Thêm người dùng thành công!");
            else MessageBox.Show("Thêm người dùng thất bại!");
            LoadDSND();
        }

        private void frm_QLTK_Load(object sender, EventArgs e)
        {
            LoadDSND();
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            string sql = "UPDATE NGUOIDUNG SET  user = N'" + txt_TenTK.Text + "', password =  N'" + txt_MatKhau.Text + "', email = '" + txt_Email.Text + "', SDT = N'" + txt_sdt.Text + "', vaitro = '" + txt_vaitro.Text + "'";
            int kq = kn.ThemXoaSua(sql);
            if (kq >= 1) MessageBox.Show("Cập nhật người dùng thành công!");
            else MessageBox.Show("Cập nhật người dùng thất bại!");
            LoadDSND();
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            string sql = "DELETE NGUOIDUNG WHERE user = '" + txt_TenTK.Text + "'";
            int kq = kn.ThemXoaSua(sql);
            if (kq >= 1) MessageBox.Show("Xóa người dùng thành công!");
            else MessageBox.Show("Xóa người dùng thất bại!");
            LoadDSND();
        }

        private void dt_TK_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txt_TenTK.Text = dt_TK.CurrentRow.Cells["user"].Value.ToString();
            txt_MatKhau.Text = dt_TK.CurrentRow.Cells["password"].Value.ToString();
            txt_Email.Text = dt_TK.CurrentRow.Cells["email"].Value.ToString();
            txt_sdt.Text = dt_TK.CurrentRow.Cells["SDT"].Value.ToString();
            txt_vaitro.Text = dt_TK.CurrentRow.Cells["vaitro"].Value.ToString();
        }
    }
}
