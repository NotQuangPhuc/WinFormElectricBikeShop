using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ValueObject;
using DataAccessLayer;
using System.Data;

namespace BusinessLogicLayer
{
    public class TaiKhoanBUS
    {
        TaiKhoanDAO taikhoandao = new TaiKhoanDAO();
        TaiKhoanDAL TaiKhoanDAL = new TaiKhoanDAL();
        public TaiKhoan CheckLogin(TaiKhoan taikhoan)
        {
            //Kiểm tra nghiệp vụ
            if (taikhoan.TenTaiKhoan == "")
                return null;
            if (taikhoan.MatKhau == "")
                return null;
            TaiKhoan info = taikhoandao.CheckLogin(taikhoan);
            return info;
        }
        public DataTable GetData()
        {
            return TaiKhoanDAL.GetData();
        }
        public DataTable GetDataByTen(string ID)
        {
            return TaiKhoanDAL.GetDataByTen(ID);
        }
        public DataTable UpdateTK(TaiKhoan obj)
        {
            return TaiKhoanDAL.UpdateTK(obj);
        }
    }
}
