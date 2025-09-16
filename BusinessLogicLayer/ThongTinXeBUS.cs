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
    public class ThongTinXeBUS
    {
        ThongTinXeDAO dao = new ThongTinXeDAO();

        public DataTable GetData()
        {
            return dao.GetData();
        }
        public DataTable GetDataByID(string ID) 
        {
            return dao.GetDataByID(ID);
        }
        public int Insert(ThongTinXe obj) 
        {
            return dao.Insert(obj);
        }
        public int Update(ThongTinXe obj)
        {
            return dao.Update(obj);
        }
        public int Delete(string ID)
        {
            return dao.Delete(ID);
        }
        public DataTable SearchTenXe(string name)
        {
            return dao.SearchTenXe(name);
        }
        public DataTable SearchHangXe(string hang)
        {
            return dao.SearchHangXe(hang);
        }
        public int UpdateSoLuongXe(ThongTinXe obj)
        {
            return dao.UpdateSoLuongXe(obj);
        }
        public DataTable GetTenXeByMaXe(string IDname)
        {
            return dao.GetTenXeByMaXe(IDname);
        }
        public DataTable GetDataMaXe()
        {
            return dao.GetDataMaXe();
        }
    }
}
