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
    public class CTHoaDonNhapDAO
    {
        dbConnect db = new dbConnect();

        public DataTable GetData()
        {
            return db.GetData("SelectAllChiTietHDN", null);

        }
        public DataTable GetDataByID(string ID)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaHDN", ID),
                new SqlParameter("MaXe", ID)
            };
            return db.GetData("SelectMaChiTietHDN", para);
        }
        public int Insert(CTHoaDonNhap obj)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaHDN", obj.MaHDN),
                new SqlParameter("MaXe", obj.MaXe),
                new SqlParameter("SoLuong", obj.SoLuong),
                new SqlParameter("DonGia", obj.DonGia)
            };
            return db.ExecuteSQL("InsertChiTietHDN", para);
        }
        public int Update(CTHoaDonNhap obj)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaHDN", obj.MaHDN),
                new SqlParameter("MaXe", obj.MaXe),
                new SqlParameter("SoLuong", obj.SoLuong),
                new SqlParameter("DonGia", obj.DonGia)
            };
            return db.ExecuteSQL("UpdateChiTietHDN", para);
        }
        public int Delete(string ID)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaHDN", ID),
                new SqlParameter("MaXe", ID)
            };
            return db.ExecuteSQL("DeleteChiTietHDN", para);
        }
    }
}
