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
    public partial class frm_QLT : Form
    {
        KetNoi kn = new KetNoi();
        public frm_QLT()
        {
            InitializeComponent();
        }
        public void LoadDSThuoc()
        {
            string sql = "SELECT * FROM THUOC";
            dt_dsthuoc.DataSource = kn.LoadDL(sql);
        }
        private void btn_DSThuoc_Click(object sender, EventArgs e)
        {
            LoadDSThuoc();
        }

        private void btn_ThemThuoc_Click(object sender, EventArgs e)
        {
            string sql = "INSERT INTO THUOC VALUES ('" + txt_mathuoc.Text + "', N'" + txt_tenthuoc.Text + "', N'" + txt_soluong.Text + "', N'" + txt_dongia.Text + "', N'" + txt_mota.Text + "', N'" + dtp_nsx.Text + "', N'" + dtp_hsd.Text + "')";
            int kq = kn.ThemXoaSua(sql);
            if (kq >= 1) MessageBox.Show("Thêm thuốc thành công!");
            else MessageBox.Show("Thêm thuốc thất bại!");
            LoadDSThuoc();
        }

        private void btn_CapNhatThuoc_Click(object sender, EventArgs e)
        {
            string sql = "UPDATE THUOC SET  TenThuoc = N'" + txt_tenthuoc.Text + "', SoLuong =  N'" + txt_soluong.Text + "', DonGia = '" + txt_dongia.Text + "', MoTa = N'" + txt_mota.Text + "', NSX = '" + dtp_nsx.Text + "', HSD = '" + dtp_hsd.Text + "'  WHERE MaThuoc = '" + txt_mathuoc.Text + "'";
            int kq = kn.ThemXoaSua(sql);
            if (kq >= 1) MessageBox.Show("Cập nhật thuốc thành công!");
            else MessageBox.Show("Cập nhật thuốc thất bại!");
            LoadDSThuoc();
        }

        private void btn_XoaThuoc_Click(object sender, EventArgs e)
        {
            string sql = "DELETE THUOC WHERE MaThuoc = '" + txt_mathuoc.Text + "'";
            int kq = kn.ThemXoaSua(sql);
            if (kq >= 1) MessageBox.Show("Xóa thuốc thành công!");
            else MessageBox.Show("Xóa thuốc thất bại!");
            LoadDSThuoc();
        }

        private void dt_dsthuoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txt_mathuoc.Text = dt_dsthuoc.CurrentRow.Cells["MaThuoc"].Value.ToString();
            txt_tenthuoc.Text = dt_dsthuoc.CurrentRow.Cells["TenThuoc"].Value.ToString();
            txt_soluong.Text = dt_dsthuoc.CurrentRow.Cells["SoLuong"].Value.ToString();
            txt_dongia.Text = dt_dsthuoc.CurrentRow.Cells["DonGia"].Value.ToString();
            txt_mota.Text = dt_dsthuoc.CurrentRow.Cells["MoTa"].Value.ToString();
            dtp_nsx.Text = dt_dsthuoc.CurrentRow.Cells["NSX"].Value.ToString();
            dtp_hsd.Text = dt_dsthuoc.CurrentRow.Cells["HSD"].Value.ToString();

        }

        private void bnt_banthuoc_Click(object sender, EventArgs e)
        {
            frm_BanThuoc banthuoc = new frm_BanThuoc();
            banthuoc.Show();
        }
    }
}
