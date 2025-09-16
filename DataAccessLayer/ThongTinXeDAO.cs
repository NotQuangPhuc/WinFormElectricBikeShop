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
    public class ThongTinXeDAO
    {
        dbConnect db = new dbConnect();

        public DataTable GetData()
        {
            return db.GetData("SelectAllThongTinXe", null);
            
        }
        public DataTable GetDataByID(string ID)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaXe", ID)
            };
            return db.GetData("SelectMaThongTinXe", para);
        }
        public int Insert(ThongTinXe obj)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaXe", obj.MaXe),
                new SqlParameter("TenXe", obj.TenXe),
                new SqlParameter("HangXe", obj.HangXe),
                new SqlParameter("NamSX", obj.NamSX),
                new SqlParameter("GiaThanh", obj.GiaThanh),
                new SqlParameter("SoLuongTon", obj.SoLuongTon),
                new SqlParameter("MoTa", obj.MoTa)
            };
            return db.ExecuteSQL("InsertThongTinXe", para);
        }
        public int Update(ThongTinXe obj)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaXe", obj.MaXe),
                new SqlParameter("TenXe", obj.TenXe),
                new SqlParameter("HangXe", obj.HangXe),
                new SqlParameter("NamSX", obj.NamSX),
                new SqlParameter("GiaThanh", obj.GiaThanh),
                new SqlParameter("SoLuongTon", obj.SoLuongTon),
                new SqlParameter("MoTa", obj.MoTa)
            };
            return db.ExecuteSQL("UpdateThongTinXe", para);
        }
        public int Delete(string ID)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaXe", ID)
            };
            return db.ExecuteSQL("DeleteThongTinXe", para);
        }
        public DataTable SearchTenXe(string name)
        {
            SqlParameter[] para =
            {
                new SqlParameter("TenXe", name)
            };
            return db.GetData("SearchThongTinXeByName", para);
        }
        public DataTable SearchHangXe(string hang)
        {
            SqlParameter[] para =
            {
                new SqlParameter("HangXe", hang)
            };
            return db.GetData("SearchThongTinXeByHang", para);
        }
        public int UpdateSoLuongXe(ThongTinXe obj)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaXe", obj.MaXe),
                new SqlParameter("SoLuongTon", obj.SoLuongTon)
            };
            return db.ExecuteSQL("UpdateSoLuongXe", para);
        }
        public DataTable GetTenXeByMaXe(string IDname)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaXe", IDname)
            };
            return db.GetData("SelectTenXeByMaXe", para);
        }
        public DataTable GetDataMaXe()
        {
            return db.GetData("SelectMaXe", null);

        }
    }
}
