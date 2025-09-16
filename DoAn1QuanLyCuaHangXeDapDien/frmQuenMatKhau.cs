using BusinessLogicLayer;
using DevExpress.Xpo.DB.Helpers;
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
    public partial class frmQuenMatKhau : Form
    {
        public frmQuenMatKhau()
        {
            InitializeComponent();
            label3.Text = "";
        }
        TaiKhoan taikhoan = new TaiKhoan();
        TaiKhoanBUS TaiKhoanBUS = new TaiKhoanBUS();
        private void btnLaymk_Click(object sender, EventArgs e)
        {
            string tentaikhoan = txtTentaikhoan.Text;
            if (tentaikhoan.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản đã đăng ký!", "Thông báo!");
            }
            else
            {
                DataTable dt = TaiKhoanBUS.GetDataByTen(tentaikhoan);
                if (dt.Rows.Count != 0)
                {
                    label3.ForeColor = Color.Blue;
                    label3.Text = "Mật khẩu: " + dt.Rows[0]["MatKhau"].ToString();
                }
                else
                {
                    label3.ForeColor = Color.Red;
                    label3.Text = "Tài khoản này chưa được đăng ký";
                }
            }
        }

        private void frmQuenMatKhau_Load(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmDoiMatKhau frmdoimk = new frmDoiMatKhau();
            frmdoimk.Show();
        }
    }
}
