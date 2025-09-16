using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ValueObject;

namespace DataAccessLayer
{
    public class HoaDonNhapDAO
    {
        dbConnect db = new dbConnect();

        public DataTable GetData()
        {
            return db.GetData("SelectAllHoaDonNhap", null);

        }
        public DataTable GetDataByID(string ID)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaHDB", ID)
            };
            return db.GetData("SelectMaHoaDonNhap", para);
        }
        public int Insert(HoaDonNhap obj)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaHDN", obj.MaHDN),
                new SqlParameter("MaNV", obj.MaNV),
                new SqlParameter("MaNCC", obj.MaNCC),
                new SqlParameter("NgayLap", obj.NgayLap),
                new SqlParameter("TongTien", obj.TongTien)
            };
            return db.ExecuteSQL("InsertHoaDonNhap", para);
        }
        public int Update(HoaDonNhap obj)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaHDN", obj.MaHDN),
                new SqlParameter("MaNV", obj.MaNV),
                new SqlParameter("MaNCC", obj.MaNCC),
                new SqlParameter("NgayLap", obj.NgayLap),
                new SqlParameter("TongTien", obj.TongTien)
            };
            return db.ExecuteSQL("UpdateHoaDonNhap", para);
        }
        public int Delete(string ID)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaHDN", ID)
            };
            return db.ExecuteSQL("DeleteHoaDonNhap", para);
        }
        public DataTable GetDGData(string dg)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaXe", dg)
            };
            return db.GetData("SelectDonGia", para);
        }
        public DataTable GetData2Table()
        {
            return db.GetData("GroupHDNCTHDN", null);

        }
        public DataTable SearchHDNByDate(string date)
        {
            SqlParameter[] para =
            {
                new SqlParameter("NgayLap", date)
            };
            return db.GetData("SearchHDNByDate", para);
        }
        public DataTable SelectSoLuong(string masl)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaXe", masl)
            };
            return db.GetData("SelectSoLuong", para);
        }
    }
}
