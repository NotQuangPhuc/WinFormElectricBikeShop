using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ValueObject;
using System.Data;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class HoaDonBanDAO
    {
        dbConnect db = new dbConnect();

        public DataTable GetData()
        {
            return db.GetData("SelectAllHoaDonBan", null);

        }
        public DataTable GetDataByID(string ID)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaHDB", ID)
            };
            return db.GetData("SelectMaHoaDonBan", para);
        }
        public int Insert(HoaDonBan obj)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaHDB", obj.MaHDB),
                new SqlParameter("MaNV", obj.MaNV),
                new SqlParameter("MaKH", obj.MaKH),
                new SqlParameter("NgayLap", obj.NgayLap),
                new SqlParameter("TongTien", obj.TongTien)
            };
            return db.ExecuteSQL("InsertHoaDonBan", para);
        }
        public int Update(HoaDonBan obj)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaHDB", obj.MaHDB),
                new SqlParameter("MaNV", obj.MaNV),
                new SqlParameter("MaKH", obj.MaKH),
                new SqlParameter("NgayLap", obj.NgayLap),
                new SqlParameter("TongTien", obj.TongTien)
            };
            return db.ExecuteSQL("UpdateHoaDonBan", para);
        }
        public int Delete(string ID)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaHDB", ID)
            };
            return db.ExecuteSQL("DeleteHoaDonBan", para);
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
            return db.GetData("GroupHDBCTHDB", null);

        }
        public DataTable SearchHDBByDate(string date)
        {
            SqlParameter[] para =
            {
                new SqlParameter("NgayLap", date)
            };
            return db.GetData("SearchHDBByDate", para);
        }
        public DataTable SelectDoanhThuTheoThang(string beginmonth, string endmonth)
        {
            SqlParameter[] para =
            {
                new SqlParameter("NgayBatDau", beginmonth),
                new SqlParameter("NgayKetThuc", endmonth),
            };
            return db.GetData("SelectDoanhThuTheoThang", para);
        }
        public DataTable TongThuNhap()
        {
            return db.GetData("TongThuNhap", null);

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
