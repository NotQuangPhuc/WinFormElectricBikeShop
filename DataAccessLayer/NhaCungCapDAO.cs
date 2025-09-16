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
    public class NhaCungCapDAO
    {
        dbConnect db = new dbConnect();

        public DataTable GetData()
        {
            return db.GetData("SelectAllNhaCungCap", null);

        }
        public DataTable GetDataByID(string ID)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaNCC", ID)
            };
            return db.GetData("SelectMaNhaCungCap", para);
        }
        public int Insert(NhaCungCap obj)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaNCC", obj.MaNCC),
                new SqlParameter("TenNCC", obj.TenNCC),
                new SqlParameter("Sdt", obj.Sdt),
                new SqlParameter("DiaChi", obj.DiaChi),
                new SqlParameter("Email", obj.Email)
            };
            return db.ExecuteSQL("InsertNhaCungCap", para);
        }
        public int Update(NhaCungCap obj)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaNCC", obj.MaNCC),
                new SqlParameter("TenNCC", obj.TenNCC),
                new SqlParameter("Sdt", obj.Sdt),
                new SqlParameter("DiaChi", obj.DiaChi),
                new SqlParameter("Email", obj.Email)
            };
            return db.ExecuteSQL("UpdateNhaCungCap", para);
        }
        public int Delete(string ID)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaNCC", ID)
            };
            return db.ExecuteSQL("DeleteNhaCungCap", para);
        }
        public DataTable Search(string name)
        {
            SqlParameter[] para =
            {
                new SqlParameter("TenNCC", name)
            };
            return db.GetData("SearchNCCByName", para);
        }
        public DataTable SearchID(string ID)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaNCC", ID)
            };
            return db.GetData("SearchNCCByMa", para);
        }
        public DataTable GetTenNCCByMaNCC(string IDname)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaNCC", IDname)
            };
            return db.GetData("SelectTenNCCByMaNCC", para);
        }
        public DataTable GetDataMaNCC()
        {
            return db.GetData("SelectMaNCC", null);

        }
    }
}
