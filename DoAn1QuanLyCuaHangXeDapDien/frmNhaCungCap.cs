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
    public partial class frmNhaCungCap : Form
    {
        public frmNhaCungCap()
        {
            InitializeComponent();
        }

        NhaCungCap obj = new NhaCungCap();
        NhaCungCapBUS bus = new NhaCungCapBUS();
        NhaCungCapDAO dao = new NhaCungCapDAO();
        bool IsInsert = false;

        void KhoaDieuKhien()
        {
            txtMaNCC.Enabled = false;
            txtTenNCC.Enabled = false;
            txtSdt.Enabled = false;
            txtDiachi.Enabled = false;
            txtEmail.Enabled = false;

            btnThem.Enabled = true;
            btnLuu.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnTimkiem.Enabled = true;
        }
        void MoKhoaDieuKhien()
        {
            txtMaNCC.Enabled = true;
            txtTenNCC.Enabled = true;
            txtSdt.Enabled = true;
            txtDiachi.Enabled = true;
            txtEmail.Enabled = true;

            btnThem.Enabled = false;
            btnLuu.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnTimkiem.Enabled= false;
        }
        void XoaText()
        {
            txtMaNCC.Text = String.Empty;
            txtTenNCC.Text = String.Empty;
            txtSdt.Text = String.Empty;
            txtDiachi.Text = String.Empty;
            txtEmail.Text = String.Empty;
            txtTimkiem.Text = String.Empty;
        }
        void HienThi()
        {
            dgvNCC.DataSource = bus.GetData();
        }

        private void frmNhaCungCap_Load(object sender, EventArgs e)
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
            if (MessageBox.Show("Bạn có muốn xóa thông tin này không ?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    bus.Delete(txtMaNCC.Text);
                    XoaText();
                    MessageBox.Show("Đã xóa thông tin thành công");
                    KhoaDieuKhien();
                    HienThi();
                }
                catch
                {
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            KhoaDieuKhien();
            XoaText();
            HienThi();
        }

        private void dgvNCC_Click(object sender, EventArgs e)
        {
            KhoaDieuKhien();
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Đang ở chế độ thêm mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaNCC.Focus();
                return;
            }
            if (dgvNCC.RowCount == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtMaNCC.Text = dgvNCC.CurrentRow.Cells["MaNCC"].Value.ToString();
            txtTenNCC.Text = dgvNCC.CurrentRow.Cells["TenNCC"].Value.ToString();
            txtSdt.Text = dgvNCC.CurrentRow.Cells["Sdt"].Value.ToString();
            txtDiachi.Text = dgvNCC.CurrentRow.Cells["DiaChi"].Value.ToString();
            txtEmail.Text = dgvNCC.CurrentRow.Cells["Email"].Value.ToString();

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
            if (txtMaNCC.Text.Trim().Length == 0 || txtTenNCC.Text.Trim().Length == 0 || txtSdt.Text.Trim().Length == 0 || txtDiachi.Text.Trim().Length == 0 || txtEmail.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập đầy đủ thông tin cần thiết", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaNCC.Focus();
                return;
            }
            obj.MaNCC = txtMaNCC.Text;
            obj.TenNCC = txtTenNCC.Text;
            obj.Sdt = txtSdt.Text;
            obj.DiaChi = txtDiachi.Text;
            obj.Email = txtEmail.Text;
            if (IsInsert == true)
            {
                string sql = "SELECT MaNCC FROM NhaCungCap WHERE MaNCC=N'" + txtMaNCC.Text.Trim() + "'";
                if (dbConnect.CheckKey(sql))
                {
                    MessageBox.Show("Mã nhà cung cấp này đã tồn tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtMaNCC.Focus();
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
            txtMaNCC.Enabled = false;
            IsInsert = false;
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn xóa thông tin này không ?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    bus.Delete(txtMaNCC.Text);
                    XoaText();
                    MessageBox.Show("Đã xóa thông tin thành công");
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
            dgvNCC.DataSource = bus.Search(txtTimkiem.Text);
        }

        private void txtSdt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                txtSdt.Text = "";
                MessageBox.Show("Vui lòng chỉ nhập kí tự số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
