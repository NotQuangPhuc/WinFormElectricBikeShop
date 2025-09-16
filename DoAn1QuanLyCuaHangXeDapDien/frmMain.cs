using BusinessLogicLayer;
using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ValueObject;

namespace DoAn1QuanLyCuaHangXeDapDien
{
    public partial class frmMain : Form
    {
        public frmMain()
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


        private void frmMain_Load(object sender, EventArgs e)
        {

        }

        private void kháchHàngToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void mnuNhacungcap_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmNhaCungCap());
            label1.Text = "Quản lý nhà cung cấp";
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
                label1.Text = "Cửa hàng xe đạp điện";
            }
        }

        private void mnuXe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmThongTinXe());
            label1.Text = "Quản lý thông tin xe đạp điện";
        }

        private void mnuKhachhang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmKhachHang());
            label1.Text = "Quản lý thông tin khách hàng";
        }

        private void mnuNhanvien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmNhanVien());
            label1.Text = "Quản lý thông tin nhân viên";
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

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            dbConnect db = new dbConnect();
            if (MessageBox.Show("Bạn chắc chắn muốn thoát khỏi chương trình không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                db.Disconnect();
                Application.Exit(); //Thoát
            }
        }

        private void panelBody_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void mnuTaikhoan_Click(object sender, EventArgs e)
        {
            
        }

        private void mnuHoaDonBan_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHoaDonBan());
            label1.Text = "Quản lý thông tin hóa đơn bán";
        }

        private void hóaĐơnNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHoaDonNhap());
            label1.Text = "Quản lý thông tin hóa đơn nhập";
        }

        private void mnuThongke_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmThongKe());
            label1.Text = "Thống kê cửa hàng";
        }

        private void mnuDoanhthu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmDoanhThu());
            label1.Text = "Doanh thu cửa hàng";
        }

        private void mnuVainet_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmVaiNet());
            label1.Text = "Vài nét";
        }
    }
}
