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
    public class CTHoaDonBanBUS
    {
        CTHoaDonBanDAO dao = new CTHoaDonBanDAO();

        public DataTable GetData()
        {
            return dao.GetData();
        }
        public DataTable GetDataByID(string ID)
        {
            return dao.GetDataByID(ID);
        }
        public int Insert(CTHoaDonBan obj)
        {
            return dao.Insert(obj);
        }
        public int Update(CTHoaDonBan obj)
        {
            return dao.Update(obj);
        }
        public int Delete(string ID)
        {
            return dao.Delete(ID);
        }
    }
}
