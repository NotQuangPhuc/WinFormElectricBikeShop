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
    public class TaiKhoanDAO: dbConnect
    {
        public TaiKhoan CheckLogin(TaiKhoan taikhoan)
        {
            TaiKhoan info = CheckLoginVO(taikhoan);
            return info;
        }
    }
    public class TaiKhoanDAL
    {
        dbConnect db = new dbConnect();
        public DataTable GetData()
        {
            return db.GetData("SelectAllTaiKhoan", null);
        }
        public DataTable GetDataByTen(string ID)
        {
            SqlParameter[] para =
            {
                new SqlParameter("TenTaiKhoan", ID)
            };
            return db.GetData("SelectTenTaiKhoan", para);
        }
        public DataTable UpdateTK(TaiKhoan obj)
        {
            SqlParameter[] para =
            {
                new SqlParameter("TenTaiKhoan", obj.TenTaiKhoan),
                new SqlParameter("MatKhau", obj.MatKhau)
            };
            return db.GetData("UpdateTK", para);
        }
    }
}
