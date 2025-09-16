using BusinessLogicLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ValueObject;

namespace DoAn1QuanLyCuaHangXeDapDien
{
    public partial class frmDoanhThu : Form
    {
        public frmDoanhThu()
        {
            InitializeComponent();
        }
        HoaDonBan HoaDonBan = new HoaDonBan();
        HoaDonBanBUS HoaDonBanBUS = new HoaDonBanBUS();
        private void btnThongke_Click(object sender, EventArgs e)
        {
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void frmDoanhThu_Load(object sender, EventArgs e)
        {
            dgvTongthunhap.DataSource = HoaDonBanBUS.TongThuNhap();
        }

        private void btnThongke_Click_1(object sender, EventArgs e)
        {
            dgvDoanhthu.DataSource = HoaDonBanBUS.SelectDoanhThuTheoThang(dtpNgaybatdau.Text,dtpNgayketthuc.Text);
        }

        private void dgvTongthunhap_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
