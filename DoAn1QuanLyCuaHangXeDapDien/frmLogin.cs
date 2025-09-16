using BusinessLogicLayer;
using DataAccessLayer;
using DevExpress.Data.Browsing.Design;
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
using ValueObject;

namespace DoAn1QuanLyCuaHangXeDapDien
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }
        TaiKhoan taikhoan = new TaiKhoan();
        TaiKhoanBUS TaiKhoanBUS = new TaiKhoanBUS();


        private void btnThoat_Click(object sender, EventArgs e)
        {
            dbConnect db = new dbConnect();
            if (MessageBox.Show("Bạn có muốn thoát chương trình không", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.Disconnect();
                Application.Exit();
            }

        }

        private void btnDangnhap_Click(object sender, EventArgs e)
        {
            taikhoan.TenTaiKhoan = txtTentaikhoan.Text;
            taikhoan.MatKhau = txtMatkhau.Text;
            if (string.IsNullOrWhiteSpace(taikhoan.TenTaiKhoan) || string.IsNullOrWhiteSpace(taikhoan.MatKhau))
            {
                MessageBox.Show("Tài khoản hoặc mật khẩu không được để trống!");
                return;
            }
            TaiKhoan user = TaiKhoanBUS.CheckLogin(taikhoan);
            if (user == null)
            {
                MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác!");
                return;
            }
            if (user.Quyen == "Admin")
            {
                // Mở form dành cho admin
                MessageBox.Show("Đăng nhập thành công!", "Thông báo!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                frmMain frmmain = new frmMain();
                frmmain.Show();
                this.Hide();
            }
            else if (user.Quyen == "NhanVien")
            {
                // Mở form dành cho nhân viên
                MessageBox.Show("Đăng nhập thành công!", "Thông báo!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                frmMainNV frmmainnv = new frmMainNV();
                frmmainnv.Show();
                this.Hide();
            }

        }

        private void frmLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            dbConnect db = new dbConnect();
            db.Disconnect();
            Application.Exit();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmQuenMatKhau frmquenmk = new frmQuenMatKhau();
            frmquenmk.Show();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }
        private void chkHienmk_CheckedChanged(object sender, EventArgs e)
        {
            // Nếu CheckBox được chọn, hiển thị mật khẩu
            // Nếu không, ẩn mật khẩu
            txtMatkhau.UseSystemPasswordChar = !chkHienmk.Checked;
        }
    }
}
