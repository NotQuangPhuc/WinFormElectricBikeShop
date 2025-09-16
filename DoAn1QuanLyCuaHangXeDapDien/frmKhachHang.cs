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
    public partial class frmKhachHang : Form
    {
        public frmKhachHang()
        {
            InitializeComponent();
        }
        KhachHang obj = new KhachHang();
        KhachHangBUS bus = new KhachHangBUS();
        bool IsInsert = false;

        void KhoaDieuKhien()
        {
            txtMaKH.Enabled = false;
            txtTenKH.Enabled = false;
            txtSdt.Enabled = false;
            txtDiachi.Enabled = false;
            txtEmail.Enabled = false;

            btnThem.Enabled = true;
            btnLuu.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }
        void MoKhoaDieuKhien()
        {
            txtMaKH.Enabled = true;
            txtTenKH.Enabled = true;
            txtSdt.Enabled = true;
            txtDiachi.Enabled = true;
            txtEmail.Enabled = true;

            btnThem.Enabled = false;
            btnLuu.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }
        void XoaText()
        {
            txtMaKH.Text = String.Empty;
            txtTenKH.Text = String.Empty;
            txtSdt.Text = String.Empty;
            txtDiachi.Text = String.Empty;
            txtEmail.Text = String.Empty;
            txtTimkiem.Text = String.Empty;
        }
        void HienThi()
        {
            dgvKH.DataSource = bus.GetData();
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            KhoaDieuKhien();
            HienThi();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {

        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            
        }

        private void dgvKH_Click(object sender, EventArgs e)
        {
            KhoaDieuKhien();
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Đang ở chế độ thêm mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaKH.Focus();
                return;
            }
            if (dgvKH.RowCount == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtMaKH.Text = dgvKH.CurrentRow.Cells["MaKH"].Value.ToString();
            txtTenKH.Text = dgvKH.CurrentRow.Cells["TenKH"].Value.ToString();
            txtSdt.Text = dgvKH.CurrentRow.Cells["Sdt"].Value.ToString();
            txtDiachi.Text = dgvKH.CurrentRow.Cells["DiaChi"].Value.ToString();
            txtEmail.Text = dgvKH.CurrentRow.Cells["Email"].Value.ToString();
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            MoKhoaDieuKhien();
            IsInsert = true;
            XoaText();
        }

        private void btnLuu_Click_1(object sender, EventArgs e)
        {
            if (txtMaKH.Text.Trim().Length == 0 || txtTenKH.Text.Trim().Length == 0 || txtSdt.Text.Trim().Length == 0 || txtDiachi.Text.Trim().Length == 0 || txtEmail.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập đầy đủ thông tin cần thiết", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaKH.Focus();
                return;
            }
            obj.MaKH = txtMaKH.Text;
            obj.TenKH = txtTenKH.Text;
            obj.Sdt = txtSdt.Text;
            obj.DiaChi = txtDiachi.Text;
            obj.Email = txtEmail.Text;
            if (IsInsert == true)
            {
                string sql = "SELECT MaKH FROM KhachHang WHERE MaKH=N'" + txtMaKH.Text.Trim() + "'";
                if (dbConnect.CheckKey(sql))
                {
                    MessageBox.Show("Mã Khách hàng này đã tồn tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtMaKH.Focus();
                    return;
                }
                //insert
                bus.Insert(obj);
                MessageBox.Show("Thêm thông tin thành công");
                HienThi();
                XoaText();
                KhoaDieuKhien();
            }
            else
            {
                //update
                bus.Update(obj);
                MessageBox.Show("Sửa thông tin thành công");
                HienThi();
                XoaText();
                KhoaDieuKhien();
            }
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            MoKhoaDieuKhien();
            txtMaKH.Enabled = false;
            IsInsert = false;
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn xóa thông tin này không ?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    bus.Delete(txtMaKH.Text);
                    MessageBox.Show("Đã xóa thông tin thành công");
                    XoaText();
                    KhoaDieuKhien();
                    HienThi();
                }
                catch
                {
                    MessageBox.Show("Dữ liệu đang được dùng, không thể xóa!", "Thông báo!");
                }
            }
        }

        private void btnHuy_Click_1(object sender, EventArgs e)
        {
            KhoaDieuKhien();
            XoaText();
            HienThi();
        }

        private void btnTimkiem_Click_1(object sender, EventArgs e)
        {
            dgvKH.DataSource = bus.Search(txtTimkiem.Text);
        }

        private void txtSdt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                txtSdt.Text = "";
                MessageBox.Show("Vui lòng chỉ nhập kí tự số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                string currentText = txtSdt.Text;
                if (currentText.Length == 0 && e.KeyChar != '0')
                {
                    e.Handled = true;
                    txtSdt.Text = "";
                    MessageBox.Show("Vui lòng nhập số bắt đầu bằng 0!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                    if (txtSdt.Text.Length >= 10 && !char.IsControl(e.KeyChar))
                {
                    MessageBox.Show("Bạn phải nhập số điện thoại không quá 10 số", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Handled = true; // Loại bỏ kí tự không hợp lệ nếu độ dài vượt quá 10
                }
            }
        }
    }
}
