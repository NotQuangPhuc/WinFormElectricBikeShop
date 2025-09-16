using BusinessLogicLayer;
using DataAccessLayer;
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
    public partial class frmMainNV : Form
    {
        public frmMainNV()
        {
            InitializeComponent();
        }
        TaiKhoan taikhoan = new TaiKhoan();
        TaiKhoanBUS TaiKhoanBUS = new TaiKhoanBUS();

        private Form currentFormChild;
        private void OpenChildForm(Form childForm)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }
            currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelBody.Controls.Add(childForm);
            panelBody.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            dbConnect db = new dbConnect();
            if (MessageBox.Show("Bạn chắc chắn muốn thoát khỏi chương trình không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                db.Disconnect();
                Application.Exit(); //Thoát
            }
        }

        private void mnuDangxuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắc chắn muốn đăng xuất không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                frmLogin frmlg = new frmLogin();
                frmlg.Show();
                this.Hide();
            }
        }

        private void mnuNhacungcap_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmNhaCungCap());
            label1.Text = "Quản lý nhà cung cấp";
        }

        private void mnuXe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmThongTinXe());
            label1.Text = "Quản lý thông tin xe đạp điện";
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
                label1.Text = "Cửa hàng xe đạp điện";
            }
        }

        private void mnuKhachhang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmKhachHang());
            label1.Text = "Quản lý thông tin khách hàng";
        }

        private void mnuHoaDonBan_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHoaDonBan());
            label1.Text = "Quản lý thông tin hóa đơn bán";
        }

        private void frmMainNV_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void hóaĐơnNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHoaDonNhap());
            label1.Text = "Quản lý thông tin hóa đơn nhập";
        }
    }
}
