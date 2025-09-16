using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;
using ValueObject;
using System.Data;

namespace BusinessLogicLayer
{
    public class HoaDonBanBUS
    {
        HoaDonBanDAO dao = new HoaDonBanDAO();

        public DataTable GetData()
        {
            return dao.GetData();
        }
        public DataTable GetDataByID(string ID)
        {
            return dao.GetDataByID(ID);
        }
        public int Insert(HoaDonBan obj)
        {
            return dao.Insert(obj);
        }
        public int Update(HoaDonBan obj)
        {
            return dao.Update(obj);
        }
        public int Delete(string ID)
        {
            return dao.Delete(ID);
        }
        public DataTable GetDGData(string dg)
        {
            return dao.GetDGData(dg);
        }
        public DataTable GetData2Table()
        {
            return dao.GetData2Table();
        }
        public DataTable SearchHDBByDate(string date)
        {
            return dao.SearchHDBByDate(date);
        }
        public DataTable SelectDoanhThuTheoThang(string beginmonth, string endmonth)
        {
            return dao.SelectDoanhThuTheoThang(beginmonth, endmonth);
        }
        public DataTable TongThuNhap()
        {
            return dao.TongThuNhap();
        }
        public DataTable SelectSoLuong(string masl)
        {
            return dao.SelectSoLuong(masl);
        }
    }
}
