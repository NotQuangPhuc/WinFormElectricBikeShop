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
    public class KhachHangDAO
    {
        dbConnect db = new dbConnect();

        public DataTable GetData()
        {
            return db.GetData("SelectAllKhachHang", null);

        }
        public DataTable GetDataByID(string ID)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaKH", ID)
            };
            return db.GetData("SelectMaKhachHang", para);
        }
        public int Insert(KhachHang obj)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaKH", obj.MaKH),
                new SqlParameter("TenKH", obj.TenKH),
                new SqlParameter("Sdt", obj.Sdt),
                new SqlParameter("DiaChi", obj.DiaChi),
                new SqlParameter("Email", obj.Email)
            };
            return db.ExecuteSQL("InsertKhachHang", para);
        }
        public int Update(KhachHang obj)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaKH", obj.MaKH),
                new SqlParameter("TenKH", obj.TenKH),
                new SqlParameter("Sdt", obj.Sdt),
                new SqlParameter("DiaChi", obj.DiaChi),
                new SqlParameter("Email", obj.Email)
            };
            return db.ExecuteSQL("UpdateKhachHang", para);
        }
        public int Delete(string ID)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaKH", ID)
            };
            return db.ExecuteSQL("DeleteKhachHang", para);
        }
        public DataTable Search(string name)
        {
            SqlParameter[] para =
            {
                new SqlParameter("TenKH", name)
            };
            return db.GetData("SearchKhachHangByName", para);
        }
        public DataTable GetTenKHByMaKH(string IDname)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaKh", IDname)
            };
            return db.GetData("SelectTenKHByMaKH", para);
        }
        public DataTable GetDataMaKH()
        {
            return db.GetData("SelectMaKH", null);

        }
    }
}
