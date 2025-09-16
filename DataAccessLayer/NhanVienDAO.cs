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
    public class NhanVienDAO
    {
        dbConnect db = new dbConnect();

        public DataTable GetData()
        {
            return db.GetData("SelectAllNhanVien", null);

        }
        public DataTable GetDataByID(string ID)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaNV", ID)
            };
            return db.GetData("SelectMaNhanVien", para);
        }
        public int Insert(NhanVien obj)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaNV", obj.MaNV),
                new SqlParameter("TenNV", obj.TenNV),
                new SqlParameter("Sdt", obj.Sdt),
                new SqlParameter("DiaChi", obj.DiaChi),
                new SqlParameter("ChucVu", obj.ChucVu),
                new SqlParameter("MatKhau", obj.MatKhau),
            };
            return db.ExecuteSQL("InsertNhanVien", para);
        }
        public int Update(NhanVien obj)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaNV", obj.MaNV),
                new SqlParameter("TenNV", obj.TenNV),
                new SqlParameter("Sdt", obj.Sdt),
                new SqlParameter("DiaChi", obj.DiaChi),
                new SqlParameter("ChucVu", obj.ChucVu),
                new SqlParameter("MatKhau", obj.MatKhau),
            };
            return db.ExecuteSQL("UpdateNhanVien", para);
        }
        public int Delete(string ID)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaNV", ID)
            };
            return db.ExecuteSQL("DeleteNhanVien", para);
        }
        public DataTable Search(string name)
        {
            SqlParameter[] para =
            {
                new SqlParameter("TenNV", name)
            };
            return db.GetData("SearchNhanVienByName", para);
        }
        public DataTable GetTenNVByMaNV(string IDname)
        {
            SqlParameter[] para =
            {
                new SqlParameter("MaNV", IDname)
            };
            return db.GetData("SelectTenNVByMaNV", para);
        }
        public DataTable GetDataMaNV()
        {
            return db.GetData("SelectMaNV", null);

        }
    }
}
