using BusinessLogicLayer;
using DataAccessLayer;
using DevExpress.XtraEditors;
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
    public partial class frmNhanVien : Form
    {
        public frmNhanVien()
        {
            InitializeComponent();
        }
        NhanVien obj = new NhanVien();
        NhanVienBUS bus = new NhanVienBUS();
        TaiKhoan tk = new TaiKhoan();
        bool IsInsert = false;

        void KhoaDieuKhien()
        {
            txtMaNV.Enabled = false;
            txtTenNV.Enabled = false;
            txtSdt.Enabled = false;
            txtDiachi.Enabled = false;
            txtChucvu.Enabled = false;
            txtMatkhau.Enabled = false;


            btnThem.Enabled = true;
            btnLuu.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }
        void MoKhoaDieuKhien()
        {
            txtMaNV.Enabled = true;
            txtTenNV.Enabled = true;
            txtSdt.Enabled = true;
            txtDiachi.Enabled = true;
            txtChucvu.Enabled = true;
            txtMatkhau.Enabled = true;


            btnThem.Enabled = false;
            btnLuu.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }
        void XoaText()
        {
            txtMaNV.Text = String.Empty;
            txtTenNV.Text = String.Empty;
            txtSdt.Text = String.Empty;
            txtDiachi.Text = String.Empty;
            txtChucvu.Text = String.Empty;
            txtMatkhau.Text = String.Empty;
            txtTimkiem.Text = String.Empty;
        }
        void HienThi()
        {
            dgvNV.DataSource = bus.GetData();
        }


        private void frmNhanVien_Load(object sender, EventArgs e)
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

        private void dgvNV_Click(object sender, EventArgs e)
        {
            
        }

        private void frmNhanVien_Click(object sender, EventArgs e)
        {

        }

        private void dgvNV_Click_1(object sender, EventArgs e)
        {
            KhoaDieuKhien();
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Đang ở chế độ thêm mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaNV.Focus();
                return;
            }
            if (dgvNV.RowCount == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtMaNV.Text = dgvNV.CurrentRow.Cells["MaNV"].Value.ToString();
            txtTenNV.Text = dgvNV.CurrentRow.Cells["TenNV"].Value.ToString();
            txtSdt.Text = dgvNV.CurrentRow.Cells["Sdt"].Value.ToString();
            txtDiachi.Text = dgvNV.CurrentRow.Cells["DiaChi"].Value.ToString();
            txtChucvu.Text = dgvNV.CurrentRow.Cells["ChucVu"].Value.ToString();
            txtMatkhau.Text = dgvNV.CurrentRow.Cells["MatKhau"].Value.ToString();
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

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            MoKhoaDieuKhien();
            txtMaNV.Enabled = false;
            IsInsert = false;
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn xóa thông tin này không ?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    bus.Delete(txtMaNV.Text);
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

        private void btnLuu_Click_1(object sender, EventArgs e)
        {
            if (txtMaNV.Text.Trim().Length == 0 || txtTenNV.Text.Trim().Length == 0 || txtSdt.Text.Trim().Length == 0 || txtDiachi.Text.Trim().Length == 0 || txtChucvu.Text.Trim().Length == 0 || txtMatkhau.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập đầy đủ thông tin cần thiết", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaNV.Focus();
                return;
            }
            obj.MaNV = txtMaNV.Text;
            obj.TenNV = txtTenNV.Text;
            obj.Sdt = txtSdt.Text;
            obj.DiaChi = txtDiachi.Text;
            obj.ChucVu = txtChucvu.Text;
            obj.MatKhau = txtMatkhau.Text;
            tk.TenTaiKhoan = txtMaNV.Text;
            tk.MatKhau = txtMatkhau.Text;
            tk.Quyen = "NhanVien";
            if (IsInsert == true)
            {
                string sql = "SELECT MaNV FROM NhanVien WHERE MaNV=N'" + txtMaNV.Text.Trim() + "'";
                if (dbConnect.CheckKey(sql))
                {
                    MessageBox.Show("Mã nhân viên này đã tồn tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtMaNV.Focus();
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

        private void btnTimkiem_Click_1(object sender, EventArgs e)
        {
            dgvNV.DataSource = bus.Search(txtTimkiem.Text);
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
