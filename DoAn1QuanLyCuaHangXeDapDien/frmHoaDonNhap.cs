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
    public partial class frmHoaDonNhap : Form
    {
        public frmHoaDonNhap()
        {
            InitializeComponent();
        }
        HoaDonNhap HoaDonNhap = new HoaDonNhap();
        HoaDonNhapBUS HoaDonNhapBUS = new HoaDonNhapBUS();
        CTHoaDonNhap CTHoaDonNhap = new CTHoaDonNhap();
        CTHoaDonNhapBUS CTHoaDonNhapBUS = new CTHoaDonNhapBUS();
        ThongTinXe ThongTinXe = new ThongTinXe();
        ThongTinXeBUS ThongTinXeBUS = new ThongTinXeBUS();
        NhanVien NhanVien = new NhanVien();
        NhanVienBUS NhanVienBUS = new NhanVienBUS();
        NhaCungCap NhaCungCap = new NhaCungCap();
        NhaCungCapBUS NhaCungCapBUS = new NhaCungCapBUS();
        bool IsInsert = false;
        void KhoaDieuKhien()
        {
            txtMaHD.Enabled = false;
            dtpNgaylap.Enabled = false;
            cbxMaNV.Enabled = false;
            cbxMaNCC.Enabled = false;
            cbxMaxe.Enabled = false;
            txtSoluong.Enabled = false;
            txtDongia.Enabled = false;
            txtThanhtien.Enabled = false;
            txtTenNV.Enabled = false;
            txtTenNCC.Enabled = false;
            txtTenxe.Enabled = false;
            txtHangxe.Enabled = false;


            btnThem.Enabled = true;
            btnLuu.Enabled = false;
            btnXoa.Enabled = true;
            btnTimkiem.Enabled = true;
            //btnIn.Enabled = true;
        }
        void MoKhoaDieuKhien()
        {
            txtMaHD.Enabled = true;
            dtpNgaylap.Enabled = true;
            cbxMaNV.Enabled = true;
            cbxMaNCC.Enabled = true;
            cbxMaxe.Enabled = true;
            txtSoluong.Enabled = true;
            txtDongia.Enabled = true;
            txtThanhtien.Enabled = false;
            txtTenNV.Enabled = true;
            txtTenNCC.Enabled = true;
            txtTenxe.Enabled = true;
            txtHangxe.Enabled = true;


            btnThem.Enabled = false;
            btnLuu.Enabled = true;
            btnXoa.Enabled = false;
            btnTimkiem.Enabled = false;
            //btnIn.Enabled = false;
        }
        void XoaText()
        {
            txtMaHD.Text = String.Empty;
            cbxMaNV.Text = String.Empty;
            cbxMaNCC.Text = String.Empty;
            cbxMaxe.Text = String.Empty;
            txtSoluong.Text = String.Empty;
            txtDongia.Text = String.Empty;
            txtThanhtien.Text = String.Empty;
            cbxMaNV.Text = String.Empty;
            cbxMaNCC.Text = String.Empty;
            cbxMaxe.Text = String.Empty;
            txtTenNV.Text = String.Empty;
            txtTenNCC.Text = String.Empty;
            txtTenxe.Text = String.Empty;
            txtHangxe.Text = String.Empty;
        }
        void HienThi()
        {
            dgvHDN.DataSource = HoaDonNhapBUS.GetData2Table();
            cbxMaNV.DataSource = NhanVienBUS.GetDataMaNV();
            cbxMaNV.SelectedIndex = -1;
            cbxMaNV.DisplayMember = "MaNV";
            cbxMaNV.ValueMember = "MaNV";
            cbxMaNCC.DataSource = NhaCungCapBUS.GetDataMaNCC();
            cbxMaNCC.SelectedIndex = -1;
            cbxMaNCC.DisplayMember = "MaNCC";
            cbxMaNCC.ValueMember = "MaNCC";
            cbxMaxe.DataSource = ThongTinXeBUS.GetDataMaXe();
            cbxMaxe.SelectedIndex = -1;
            cbxMaxe.DisplayMember = "MaXe";
            cbxMaxe.ValueMember = "MaXe";
        }
        private void frmHoaDonNhap_Load(object sender, EventArgs e)
        {
            KhoaDieuKhien();
            HienThi();
        }
        public static string CreateKey(string tiento)
        {
            string key = tiento;
            string[] partsDay;
            partsDay = DateTime.Now.ToShortDateString().Split('/');
            string d = String.Format("{0}{1}", partsDay[0], partsDay[1]);
            key = key + d;
            string[] partsTime;
            partsTime = DateTime.Now.ToLongTimeString().Split(':');
            if (partsTime[2].Substring(3, 2) == "PM")
                partsTime[0] = ConvertTimeTo24(partsTime[0]);
            if (partsTime[2].Substring(3, 2) == "AM")
                if (partsTime[0].Length == 1)
                    partsTime[0] = "0" + partsTime[0];
            partsTime[2] = partsTime[2].Remove(2, 3);
            string t;
            t = String.Format("{0}{1}", partsTime[0], partsTime[1]);
            key = key + t;
            return key;
        }

        public static string ConvertTimeTo24(string hour)
        {
            string h = "";
            switch (hour)
            {
                case "1":
                    h = "13";
                    break;
                case "2":
                    h = "14";
                    break;
                case "3":
                    h = "15";
                    break;
                case "4":
                    h = "16";
                    break;
                case "5":
                    h = "17";
                    break;
                case "6":
                    h = "18";
                    break;
                case "7":
                    h = "19";
                    break;
                case "8":
                    h = "20";
                    break;
                case "9":
                    h = "21";
                    break;
                case "10":
                    h = "22";
                    break;
                case "11":
                    h = "23";
                    break;
                case "12":
                    h = "0";
                    break;
            }
            return h;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            MoKhoaDieuKhien();
            IsInsert = true;
            XoaText();
            txtMaHD.Text = CreateKey("HD");
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaHD.Text.Trim().Length == 0 || dtpTimngaylap.Text.Trim().Length == 0 || cbxMaNV.Text.Trim().Length == 0 || cbxMaNCC.Text.Trim().Length == 0 || txtSoluong.Text.Trim().Length == 0 || txtDongia.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập đầy đủ thông tin cần thiết", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaHD.Focus();
                return;
            }
            HoaDonNhap.MaHDN = txtMaHD.Text;
            HoaDonNhap.NgayLap = dtpTimngaylap.Text;
            HoaDonNhap.MaNV = cbxMaNV.Text;
            HoaDonNhap.MaNCC = cbxMaNCC.Text;
            HoaDonNhap.TongTien = txtThanhtien.Text;
            CTHoaDonNhap.MaHDN = txtMaHD.Text;
            CTHoaDonNhap.MaXe = cbxMaxe.Text;
            CTHoaDonNhap.SoLuong = int.Parse(txtSoluong.Text);
            CTHoaDonNhap.DonGia = float.Parse(txtDongia.Text);

            if (IsInsert == true)
            {
                string sql = "SELECT MaHDN FROM HoaDonNhap WHERE MaHDN=N'" + txtMaHD.Text.Trim() + "'";
                if (dbConnect.CheckKey(sql))
                {
                    MessageBox.Show("Mã hóa đơn nhập này đã tồn tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtMaHD.Focus();
                    return;
                }
                //insert
                HoaDonNhapBUS.Insert(HoaDonNhap);
                CTHoaDonNhapBUS.Insert(CTHoaDonNhap);
                MessageBox.Show("Thêm thông tin thành công");
                HienThi();
                XoaText();
                KhoaDieuKhien();
            }
            else
            {
                //update
                HoaDonNhapBUS.Update(HoaDonNhap);
                CTHoaDonNhapBUS.Update(CTHoaDonNhap);
                MessageBox.Show("Sửa thông tin thành công");
                HienThi();
                XoaText();
                KhoaDieuKhien();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            MoKhoaDieuKhien();
            txtMaHD.Enabled = false;
            IsInsert = false;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn xóa thông tin này không ?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // Lấy số lượng xe hiện tại trong kho
                DataTable sl = HoaDonNhapBUS.SelectSoLuong(cbxMaxe.Text);
                int soLuongHienTai = int.Parse(sl.Rows[0][0].ToString());
                // Cập nhật số lượng xe trong kho
                ThongTinXe.MaXe = cbxMaxe.Text;
                ThongTinXe.SoLuongTon = soLuongHienTai - int.Parse(txtSoluong.Text);
                ThongTinXeBUS.UpdateSoLuongXe(ThongTinXe);
                // Xóa hóa đơn
                HoaDonNhapBUS.Delete(txtMaHD.Text);
                MessageBox.Show("Đã xóa thông tin thành công");
                XoaText();
                KhoaDieuKhien();
                HienThi();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            KhoaDieuKhien();
            XoaText();
            HienThi();
        }

        private void dgvHDN_Click(object sender, EventArgs e)
        {
            KhoaDieuKhien();
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Đang ở chế độ thêm mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaHD.Focus();
                return;
            }
            if (dgvHDN.RowCount == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtMaHD.Text = dgvHDN.CurrentRow.Cells["MaHDN"].Value.ToString();
            dtpNgaylap.Text = dgvHDN.CurrentRow.Cells["NgayLap"].Value.ToString();
            cbxMaNV.Text = dgvHDN.CurrentRow.Cells["MaNV"].Value.ToString();
            cbxMaNCC.Text = dgvHDN.CurrentRow.Cells["MaNCC"].Value.ToString();
            cbxMaxe.Text = dgvHDN.CurrentRow.Cells["MaXe"].Value.ToString();
            txtSoluong.Text = dgvHDN.CurrentRow.Cells["SoLuong"].Value.ToString();
            txtDongia.Text = dgvHDN.CurrentRow.Cells["DonGia"].Value.ToString();
            txtThanhtien.Text = dgvHDN.CurrentRow.Cells["TongTien"].Value.ToString();
        }

        private void txtSoluong_TextChanged(object sender, EventArgs e)
        {
            int sl;
            double tt, dg;
            if (txtSoluong.Text == "")
                sl = 0;
            else
                sl = int.Parse(txtSoluong.Text);
            if (txtDongia.Text == "")
                dg = 0;
            else
                dg = Double.Parse(txtDongia.Text);
            tt = sl * dg;
            txtThanhtien.Text = tt.ToString();
        }

        private void txtDongia_TextChanged(object sender, EventArgs e)
        {
            int sl;
            double tt, dg;
            if (txtSoluong.Text == "")
                sl = 0;
            else
                sl = int.Parse(txtSoluong.Text);
            if (txtDongia.Text == "")
                dg = 0;
            else
                dg = Double.Parse(txtDongia.Text);
            tt = sl * dg;
            txtThanhtien.Text = tt.ToString();
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            dgvHDN.DataSource = HoaDonNhapBUS.SearchHDNByDate(dtpTimngaylap.Text);
        }

        private void cbxMaNV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxMaNV.SelectedItem != null)
            {
                string maNV = cbxMaNV.SelectedValue.ToString(); // Sử dụng SelectedValue thay vì SelectedItem
                DataTable tenNV = NhanVienBUS.GetTenNVByMaNV(maNV);
                if (tenNV.Rows.Count > 0)
                {
                    txtTenNV.Text = tenNV.Rows[0]["TenNV"].ToString();
                }
                else
                {
                    txtTenNV.Text = "";
                }
            }
        }

        private void cbxMaNCC_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxMaNCC.SelectedItem != null)
            {
                string maNCC = cbxMaNCC.SelectedValue.ToString(); // Sử dụng SelectedValue thay vì SelectedItem
                DataTable tenKH = NhaCungCapBUS.GetTenNCCByMaNCC(maNCC);
                if (tenKH.Rows.Count > 0)
                {
                    txtTenNCC.Text = tenKH.Rows[0]["TenNCC"].ToString();
                }
                else
                {
                    txtTenNCC.Text = "";
                }
            }
        }

        private void cbxMaxe_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxMaxe.SelectedItem != null)
            {
                string maXe = cbxMaxe.SelectedValue.ToString(); // Sử dụng SelectedValue thay vì SelectedItem
                DataTable tenXe = ThongTinXeBUS.GetTenXeByMaXe(maXe);
                if (tenXe.Rows.Count > 0)
                {
                    txtTenxe.Text = tenXe.Rows[0]["TenXe"].ToString();
                    txtHangxe.Text = tenXe.Rows[0]["HangXe"].ToString();
                    txtDongia.Text = tenXe.Rows[0]["GiaThanh"].ToString();
                }
                else
                {
                    txtTenxe.Text = "";
                    txtHangxe.Text = "";
                    txtDongia.Text = "";
                }
            }
        }

        private void txtDongia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                txtDongia.Text = "";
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
