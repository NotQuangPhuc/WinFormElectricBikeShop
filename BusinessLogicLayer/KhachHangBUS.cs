using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;
using ValueObject;
using System.Data;


namespace BusinessLogicLayer
{
    public class KhachHangBUS
    {
        KhachHangDAO dao = new KhachHangDAO();

        public DataTable GetData()
        {
            return dao.GetData();
        }
        public DataTable GetDataByID(string ID)
        {
            return dao.GetDataByID(ID);
        }
        public int Insert(KhachHang obj)
        {
            return dao.Insert(obj);
        }
        public int Update(KhachHang obj)
        {
            return dao.Update(obj);
        }
        public int Delete(string ID)
        {
            return dao.Delete(ID);
        }
        public DataTable Search(string name)
        {
            return dao.Search(name);
        }
        public DataTable GetTenKHByMaKH(string IDname)
        {
            return dao.GetTenKHByMaKH(IDname);
        }
        public DataTable GetDataMaKH()
        {
            return dao.GetDataMaKH();
        }
    }
}
