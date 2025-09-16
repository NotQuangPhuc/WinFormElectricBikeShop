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
    public partial class frmDoiMatKhau : Form
    {
        public frmDoiMatKhau()
        {
            InitializeComponent();
        }
        TaiKhoan TaiKhoan = new TaiKhoan();
        TaiKhoanBUS TaiKhoanBUS = new TaiKhoanBUS();

        private void btnLaymk_Click(object sender, EventArgs e)
        {
            if (txtTentaikhoan.Text.Trim().Length == 0 || txtMatkhaumoi.Text.Trim().Length == 0 )
            {
                MessageBox.Show("Bạn phải nhập đầy đủ thông tin cần thiết", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTentaikhoan.Focus();
                return;
            }
            TaiKhoan.TenTaiKhoan = txtTentaikhoan.Text;
            TaiKhoan.MatKhau = txtMatkhaumoi.Text;
            //update
            TaiKhoanBUS.UpdateTK(TaiKhoan);
            MessageBox.Show("Đổi mật khẩu thành công");
            this.Close();
        }
    }
}
