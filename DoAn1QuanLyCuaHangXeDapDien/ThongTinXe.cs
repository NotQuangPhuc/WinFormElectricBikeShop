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
using DataAccessLayer;
using DevExpress.XtraEditors;

namespace DoAn1QuanLyCuaHangXeDapDien
{
    public partial class frmThongTinXe : Form
    {
        public frmThongTinXe()
        {
            InitializeComponent();
        }
        ThongTinXe obj = new ThongTinXe();
        ThongTinXeBUS bus = new ThongTinXeBUS();
        bool IsInsert = false;

        void KhoaDieuKhien()
        {
            txtMaxe.Enabled = false;
            txtTenxe.Enabled = false;
            txtHangxe.Enabled = false;
            txtNamsx.Enabled = false;
            txtGiathanh.Enabled = false;
            txtSoluong.Enabled = false;
            txtMota.Enabled = false;

            btnThem.Enabled = true;
            btnLuu.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }
        void MoKhoaDieuKhien()
        {
            txtMaxe.Enabled = true;
            txtTenxe.Enabled = true;
            txtHangxe.Enabled = true;
            txtNamsx.Enabled = true;
            txtGiathanh.Enabled = true;
            txtSoluong.Enabled = true;
            txtMota.Enabled = true;

            btnThem.Enabled = false;
            btnLuu.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }
        void XoaText()
        {
            txtMaxe.Text = String.Empty;
            txtTenxe.Text = String.Empty;
            txtHangxe.Text = String.Empty;
            txtNamsx.Text = String.Empty;
            txtGiathanh.Text = String.Empty;
            txtSoluong.Text = String.Empty;
            txtMota.Text = String.Empty;
        }
        void HienThi()
        {
            dgvTTxe.DataSource = bus.GetData();
        }


        private void ThongTinXe_Load(object sender, EventArgs e)
        {
            KhoaDieuKhien();
            HienThi();

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            MoKhoaDieuKhien();
            IsInsert = true;
            XoaText();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaxe.Text.Trim().Length == 0 || txtTenxe.Text.Trim().Length == 0 || txtHangxe.Text.Trim().Length == 0 || txtGiathanh.Text.Trim().Length == 0 || txtSoluong.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập đầy đủ thông tin cần thiết", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaxe.Focus();
                return;
            }
            obj.MaXe = txtMaxe.Text;
            obj.TenXe = txtTenxe.Text;
            obj.HangXe = txtHangxe.Text;
            obj.NamSX = int.Parse(txtNamsx.Text);
            obj.GiaThanh = float.Parse(txtGiathanh.Text);
            obj.SoLuongTon = int.Parse(txtSoluong.Text);
            obj.MoTa = txtMota.Text;
            if (IsInsert == true)
            {
                string sql = "SELECT MaXe FROM ThongTinXe WHERE MaXe=N'" + txtMaxe.Text.Trim() + "'";
                if (dbConnect.CheckKey(sql))
                {
                    MessageBox.Show("Mã xe này đã tồn tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtMaxe.Focus();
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

        private void btnSua_Click(object sender, EventArgs e)
        {
            MoKhoaDieuKhien();
            txtMaxe.Enabled = false;
            IsInsert = false;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn xóa thông tin này không ?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    bus.Delete(txtMaxe.Text);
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

        private void btnHuy_Click(object sender, EventArgs e)
        {
            KhoaDieuKhien();
            XoaText();
            HienThi();
        }

        private void dgvTTxe_Click(object sender, EventArgs e)
        {
            KhoaDieuKhien();
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Đang ở chế độ thêm mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaxe.Focus();
                return;
            }
            if (dgvTTxe.RowCount == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtMaxe.Text = dgvTTxe.CurrentRow.Cells["MaXe"].Value.ToString();
            txtTenxe.Text = dgvTTxe.CurrentRow.Cells["TenXe"].Value.ToString();
            txtHangxe.Text = dgvTTxe.CurrentRow.Cells["HangXe"].Value.ToString();
            txtNamsx.Text = dgvTTxe.CurrentRow.Cells["NamSX"].Value.ToString();
            txtGiathanh.Text = dgvTTxe.CurrentRow.Cells["GiaThanh"].Value.ToString();
            txtSoluong.Text = dgvTTxe.CurrentRow.Cells["SoLuongTon"].Value.ToString();
            txtMota.Text = dgvTTxe.CurrentRow.Cells["MoTa"].Value.ToString();
        }

        private bool isSearchByTenXe = false;
        private bool isSearchByHangXe = false;
        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            isSearchByTenXe = !string.IsNullOrEmpty(txtTimkiemten.Text);
            isSearchByHangXe = !string.IsNullOrEmpty(txtTimkiemhang.Text);

            if (isSearchByTenXe || isSearchByHangXe)
            {
                if (isSearchByTenXe)
                {
                    dgvTTxe.DataSource = bus.SearchTenXe(txtTimkiemten.Text);
                }

                if (isSearchByHangXe)
                {
                    dgvTTxe.DataSource = bus.SearchHangXe(txtTimkiemhang.Text);
                }
            }
        }

        private void txtNamsx_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                txtNamsx.Text = "";
                MessageBox.Show("Vui lòng chỉ nhập kí tự số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtGiathanh_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                txtGiathanh.Text = "";
                MessageBox.Show("Vui lòng chỉ nhập kí tự số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtSoluong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                txtSoluong.Text = "";
                MessageBox.Show("Vui lòng chỉ nhập kí tự số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
