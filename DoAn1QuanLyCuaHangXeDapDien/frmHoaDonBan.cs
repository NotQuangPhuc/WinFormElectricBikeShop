using BusinessLogicLayer;
using DataAccessLayer;
using DevExpress.Utils.Extensions;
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
using COMExcel = Microsoft.Office.Interop.Excel;

namespace DoAn1QuanLyCuaHangXeDapDien
{
    public partial class frmHoaDonBan : Form
    {
        public frmHoaDonBan()
        {
            InitializeComponent();
        }
        HoaDonBan HoaDonBan = new HoaDonBan();
        HoaDonBanBUS HoaDonBanBUS = new HoaDonBanBUS();
        CTHoaDonBan CTHoaDonBan = new CTHoaDonBan();
        CTHoaDonBanBUS CTHoaDonBanBUS = new CTHoaDonBanBUS();
        ThongTinXe ThongTinXe = new ThongTinXe();
        ThongTinXeBUS ThongTinXeBUS = new ThongTinXeBUS();
        NhanVien NhanVien = new NhanVien();
        NhanVienBUS NhanVienBUS = new NhanVienBUS();
        KhachHang KhachHang = new KhachHang();
        KhachHangBUS KhachHangBUS = new KhachHangBUS();
        bool IsInsert = false;

        void KhoaDieuKhien()
        {
            txtMaHD.Enabled = false;
            dtpNgaylap.Enabled = false;
            cbxMaNV.Enabled = false;
            cbxMaKH.Enabled = false;
            cbxMaxe.Enabled = false;
            txtSoluong.Enabled = false;
            txtDongia.Enabled = false;
            txtThanhtien.Enabled = false;
            txtTenNV.Enabled = false;
            txtTenKH.Enabled = false;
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
            cbxMaKH.Enabled = true;
            cbxMaxe.Enabled = true;
            txtSoluong.Enabled = true;
            txtDongia.Enabled = true;
            txtThanhtien.Enabled = false;
            txtTenNV.Enabled = true;
            txtTenKH.Enabled = true;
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
            cbxMaKH.Text = String.Empty;
            cbxMaxe.Text = String.Empty;
            txtSoluong.Text = String.Empty;
            txtDongia.Text = String.Empty;
            txtThanhtien.Text = String.Empty;
            cbxMaNV.Text = String.Empty;
            cbxMaKH.Text = String.Empty;
            cbxMaxe.Text = String.Empty;
            txtTenNV.Text = String.Empty;
            txtTenKH.Text= String.Empty;
            txtTenxe.Text = String.Empty;
            txtHangxe.Text = String.Empty;
        }
        void HienThi()
        {
            dgvHD.DataSource = HoaDonBanBUS.GetData2Table();
            cbxMaNV.DataSource = NhanVienBUS.GetDataMaNV();
            cbxMaNV.SelectedIndex = -1;
            cbxMaNV.DisplayMember = "MaNV";
            cbxMaNV.ValueMember = "MaNV";
            cbxMaKH.DataSource = KhachHangBUS.GetDataMaKH();
            cbxMaKH.SelectedIndex = -1;
            cbxMaKH.DisplayMember = "MaKH";
            cbxMaKH.ValueMember = "MaKH";
            cbxMaxe.DataSource = ThongTinXeBUS.GetDataMaXe();
            cbxMaxe.SelectedIndex = -1;
            cbxMaxe.DisplayMember = "MaXe";
            cbxMaxe.ValueMember = "MaXe";

        }

        private void frmHoaDonBan_Load(object sender, EventArgs e)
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
            
            if (txtMaHD.Text.Trim().Length == 0 || dtpTimngaylap.Text.Trim().Length == 0 || cbxMaNV.Text.Trim().Length == 0 || cbxMaKH.Text.Trim().Length == 0 || txtSoluong.Text.Trim().Length == 0 || txtDongia.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập đầy đủ thông tin cần thiết", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaHD.Focus();
                return;
            }
            DataTable sl = HoaDonBanBUS.SelectSoLuong(cbxMaxe.Text);
            if (int.Parse(txtSoluong.Text) > int.Parse(sl.Rows[0][0].ToString())) // So sánh số lượng yêu cầu với số lượng xe hiện có
            {
                MessageBox.Show("Số lượng xe này chỉ còn " + sl.Rows[0][0].ToString(), "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSoluong.Text = "";
                txtSoluong.Focus();
                return;
            }
            HoaDonBan.MaHDB = txtMaHD.Text;
            HoaDonBan.NgayLap = dtpTimngaylap.Text;
            HoaDonBan.MaNV = cbxMaNV.Text;
            HoaDonBan.MaKH = cbxMaKH.Text;
            HoaDonBan.TongTien = txtThanhtien.Text;
            CTHoaDonBan.MaHDB = txtMaHD.Text;
            CTHoaDonBan.MaXe = cbxMaxe.Text;
            CTHoaDonBan.SoLuong = int.Parse(txtSoluong.Text);
            CTHoaDonBan.DonGia = float.Parse(txtDongia.Text);

            if (IsInsert == true)
            {
                string sql = "SELECT MaHDB FROM HoaDonBan WHERE MaHDB=N'" + txtMaHD.Text.Trim() + "'";
                if (dbConnect.CheckKey(sql))
                {
                    MessageBox.Show("Mã hóa đơn bán này đã tồn tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtMaHD.Focus();
                    return;
                }
                //insert
                HoaDonBanBUS.Insert(HoaDonBan);
                CTHoaDonBanBUS.Insert(CTHoaDonBan);
                MessageBox.Show("Thêm thông tin thành công");
                HienThi();
                XoaText();
                KhoaDieuKhien();
            }
            else
            {

                //update
                HoaDonBanBUS.Update(HoaDonBan);
                CTHoaDonBanBUS.Update(CTHoaDonBan);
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
                DataTable sl = HoaDonBanBUS.SelectSoLuong(cbxMaxe.Text);
                int soLuongHienTai = int.Parse(sl.Rows[0][0].ToString());
                // Cập nhật số lượng xe trong kho
                ThongTinXe.MaXe = cbxMaxe.Text;
                ThongTinXe.SoLuongTon = soLuongHienTai + int.Parse(txtSoluong.Text);
                ThongTinXeBUS.UpdateSoLuongXe(ThongTinXe);
                HoaDonBanBUS.Delete(txtMaHD.Text);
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

        private void dgvTTxe_Click(object sender, EventArgs e)
        {
            KhoaDieuKhien();
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Đang ở chế độ thêm mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaHD.Focus();
                return;
            }
            if (dgvHD.RowCount == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtMaHD.Text = dgvHD.CurrentRow.Cells["MaHDB"].Value.ToString();
            dtpNgaylap.Text = dgvHD.CurrentRow.Cells["NgayLap"].Value.ToString();
            cbxMaNV.Text = dgvHD.CurrentRow.Cells["MaNV"].Value.ToString();
            cbxMaKH.Text = dgvHD.CurrentRow.Cells["MaKH"].Value.ToString();
            cbxMaxe.Text = dgvHD.CurrentRow.Cells["MaXe"].Value.ToString();
            txtSoluong.Text = dgvHD.CurrentRow.Cells["SoLuong"].Value.ToString();
            txtDongia.Text = dgvHD.CurrentRow.Cells["DonGia"].Value.ToString();
            txtThanhtien.Text = dgvHD.CurrentRow.Cells["TongTien"].Value.ToString();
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
            dgvHD.DataSource = HoaDonBanBUS.SearchHDBByDate(dtpTimngaylap.Text);
        }

        private void txtMaNV_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMaKH_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMaxe_TextChanged(object sender, EventArgs e)
        {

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
        private void cbxMaKH_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxMaKH.SelectedItem != null)
            {
                string maKH = cbxMaKH.SelectedValue.ToString(); // Sử dụng SelectedValue thay vì SelectedItem
                DataTable tenKH = KhachHangBUS.GetTenKHByMaKH(maKH);
                if (tenKH.Rows.Count > 0)
                {
                    txtTenKH.Text = tenKH.Rows[0]["TenKH"].ToString();
                }
                else
                {
                    txtTenKH.Text = "";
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

        private void btnIn_Click(object sender, EventArgs e)
        {
            COMExcel.Application exApp = new COMExcel.Application();
            COMExcel.Workbook exBook;
            COMExcel.Worksheet exSheet;
            COMExcel.Range exRange;
            int hang = 0;
            DataTable tblThongtinHD, tblThongTinXe, tblThongtinKH, tblThongtinNV;
            exBook = exApp.Workbooks.Add(COMExcel.XlWBATemplate.xlWBATWorksheet);
            exSheet = exBook.Worksheets[1];
            exRange = exSheet.Cells[1, 1];
            exRange.Range["A1:Z300"].Font.Name = "Times new roman";
            exRange.Range["A1:B3"].Font.Size = 10;
            exRange.Range["A1:B3"].Font.Bold = true;
            exRange.Range["A1:B3"].Font.ColorIndex = 5;
            exRange.Range["A1:A1"].ColumnWidth = 7;
            exRange.Range["B1:B1"].ColumnWidth = 15;
            exRange.Range["A1:B1"].MergeCells = true;
            exRange.Range["A1:B1"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["A1:B1"].Value = "Cửa hàng xe điện QuangPhuc.";
            exRange.Range["A2:B2"].MergeCells = true;
            exRange.Range["A2:B2"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["A2:B2"].Value = "Mĩ Hào - Hưng Yên";
            exRange.Range["A3:B3"].MergeCells = true;
            exRange.Range["A3:B3"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["A3:B3"].Value = "Điện thoại: 0362410819";
            exRange.Range["C2:E2"].Font.Size = 16;
            exRange.Range["C2:E2"].Font.Bold = true;
            exRange.Range["C2:E2"].Font.ColorIndex = 3;
            exRange.Range["C2:E2"].MergeCells = true;
            exRange.Range["C2:E2"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["C2:E2"].Value = "HÓA ĐƠN BÁN";
            tblThongtinHD = HoaDonBanBUS.GetData2Table();
            tblThongtinKH = KhachHangBUS.GetDataByID(cbxMaKH.ToString());
            exRange.Range["B6:C9"].Font.Size = 12;
            exRange.Range["B6:B6"].Value = "Mã hóa đơn:";
            exRange.Range["C6:E6"].MergeCells = true;
            exRange.Range["C6:E6"].Value = txtMaHD.Text;
            exRange.Range["B7:B7"].Value = "Khách hàng:";
            exRange.Range["C7:E7"].MergeCells = true;
            exRange.Range["C7:E7"].Value = txtTenKH.Text;
            //exRange.Range["B8:B8"].Value = "Địa chỉ:";
            //exRange.Range["C8:E8"].MergeCells = true;
            //exRange.Range["C8:E8"].Value = tblThongtinKH.Columns[3].ToString();
            //exRange.Range["B9:B9"].Value = "Điện thoại:";
            //exRange.Range["C9:E9"].MergeCells = true;
            //exRange.Range["C9:E9"].Value = tblThongtinKH.Columns[2].ToString();
            tblThongTinXe = ThongTinXeBUS.GetData();
            exRange.Range["A11:G11"].Font.Bold = true;
            exRange.Range["A11:F15"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["C11:F12"].ColumnWidth = 20;
            //exRange.Range["A11:A11"].Value = "STT";
            exRange.Range["B11:B11"].Value = "Mã xe";
            exRange.Range["B12:B12"].MergeCells = true;
            exRange.Range["B12:B12"].Value = cbxMaxe.Text;
            exRange.Range["C11:C11"].Value = "Tên xe";
            exRange.Range["C12:C12"].MergeCells = true;
            exRange.Range["C12:C12"].Value = txtTenxe.Text;
            exRange.Range["D11:D11"].Value = "Hãng xe";
            exRange.Range["D12:D12"].MergeCells = true;
            exRange.Range["D12:D12"].Value = txtHangxe.Text;
            exRange.Range["E11:E11"].Value = "Số lượng";
            exRange.Range["E12:E12"].MergeCells = true;
            exRange.Range["E12:E12"].Value = txtSoluong.Text;
            exRange.Range["F11:F11"].Value = "Giá thành";
            exRange.Range["F12:F12"].MergeCells = true;
            exRange.Range["F12:F12"].Value = txtDongia.Text;
            exRange.Range["B15:B15"].Font.Bold = true;
            exRange.Range["E15:E15"].Value = "Tổng tiền";
            exRange.Range["E15:E15"].Font.Bold = true;
            exRange.Range["F15:F15"].MergeCells = true;
            exRange.Range["F15:F15"].Value = txtThanhtien.Text;

            for (hang = 0; hang < tblThongTinXe.Rows.Count; hang++)
            //{
            //    exSheet.Cells[1][hang + 12] = hang + 1;
            //}

            exRange = exSheet.Cells[1][hang + 15]; //Ô A1 
            exRange.Range["A1:F1"].MergeCells = true;
            exRange.Range["A1:F1"].Font.Bold = true;
            exRange.Range["A1:F1"].Font.Italic = true;
            exRange.Range["A1:F1"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignRight;
            exRange = exSheet.Cells[4][hang + 17]; //Ô A1 
            exRange.Range["A1:C1"].MergeCells = true;
            exRange.Range["A1:C1"].Font.Italic = true;
            exRange.Range["A1:C1"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            DateTime d = Convert.ToDateTime(tblThongtinHD.Rows[0][1]);
            exRange.Range["A1:C1"].Value = "Hưng Yên, ngày " + d.Day + " tháng " + d.Month + " năm " + d.Year;
            exRange.Range["A2:C2"].MergeCells = true;
            exRange.Range["A2:C2"].Font.Italic = true;
            exRange.Range["A2:C2"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["A2:C2"].Value = "Nhân viên bán hàng";
            exRange.Range["A6:C6"].MergeCells = true;
            exRange.Range["A6:C6"].Font.Italic = true;
            exRange.Range["A6:C6"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            tblThongtinNV = NhanVienBUS.GetData();
            exRange.Range["A6:C6"].Value = txtTenNV.Text;
            exSheet.Name = "Hóa đơn nhập";
            exApp.Visible = true;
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
