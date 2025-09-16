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
    public class NhaCungCapBUS
    {
        NhaCungCapDAO dao = new NhaCungCapDAO();

        public DataTable GetData()
        {
            return dao.GetData();
        }
        public DataTable GetDataByID(string ID)
        {
            return dao.GetDataByID(ID);
        }
        public int Insert(NhaCungCap obj)
        {
            return dao.Insert(obj);
        }
        public int Update(NhaCungCap obj)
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
        public DataTable SearchID(string name)
        {
            return dao.SearchID(name);
        }
        public DataTable GetTenNCCByMaNCC(string IDname)
        {
            return dao.GetTenNCCByMaNCC(IDname);
        }
        public DataTable GetDataMaNCC()
        {
            return dao.GetDataMaNCC();
        }
    }
}
