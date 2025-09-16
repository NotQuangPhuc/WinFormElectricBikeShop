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
    public class CTHoaDonBanDAO
    {
        dbConnect db = new dbConnect();

        public DataTable GetData()
        {
            return db.GetData("SelectAllChiTietHDB", null);

        }
        public DataTable GetDataByID(string ID)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaHDB", ID),
                new SqlParameter("MaXe", ID)
            };
            return db.GetData("SelectMaChiTietHDB", para);
        }
        public int Insert(CTHoaDonBan obj)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaHDB", obj.MaHDB),
                new SqlParameter("MaXe", obj.MaXe),
                new SqlParameter("SoLuong", obj.SoLuong),
                new SqlParameter("DonGia", obj.DonGia)
            };
            return db.ExecuteSQL("InsertChiTietHDB", para);
        }
        public int Update(CTHoaDonBan obj)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaHDB", obj.MaHDB),
                new SqlParameter("MaXe", obj.MaXe),
                new SqlParameter("SoLuong", obj.SoLuong),
                new SqlParameter("DonGia", obj.DonGia)
            };
            return db.ExecuteSQL("UpdateChiTietHDB", para);
        }
        public int Delete(string ID)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaHDB", ID),
                new SqlParameter("MaXe", ID)
            };
            return db.ExecuteSQL("DeleteChiTietHDB", para);
        }
    }
}
