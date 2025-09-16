using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ValueObject;

namespace BusinessLogicLayer
{
    public class HoaDonNhapBUS
    {
        HoaDonNhapDAO dao = new HoaDonNhapDAO();

        public DataTable GetData()
        {
            return dao.GetData();
        }
        public DataTable GetDataByID(string ID)
        {
            return dao.GetDataByID(ID);
        }
        public int Insert(HoaDonNhap obj)
        {
            return dao.Insert(obj);
        }
        public int Update(HoaDonNhap obj)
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
        public DataTable SearchHDNByDate(string date)
        {
            return dao.SearchHDNByDate(date);
        }
        public DataTable SelectSoLuong(string masl)
        {
            return dao.SelectSoLuong(masl);
        }
    }
}
