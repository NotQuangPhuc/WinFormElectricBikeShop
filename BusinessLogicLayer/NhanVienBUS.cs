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
    public class NhanVienBUS
    {
        NhanVienDAO dao = new NhanVienDAO();

        public DataTable GetData()
        {
            return dao.GetData();
        }
        public DataTable GetDataByID(string ID)
        {
            return dao.GetDataByID(ID);
        }
        public int Insert(NhanVien obj)
        {
            return dao.Insert(obj);
        }
        public int Update(NhanVien obj)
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
        public DataTable GetTenNVByMaNV(string IDname)
        {
            return dao.GetTenNVByMaNV(IDname);
        }
        public DataTable GetDataMaNV()
        {
            return dao.GetDataMaNV();
        }
    }
}
