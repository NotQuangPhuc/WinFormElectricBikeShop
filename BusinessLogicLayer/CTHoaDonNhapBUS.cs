using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ValueObject;

namespace BusinessLogicLayer
{
    public class CTHoaDonNhapBUS
    {
        CTHoaDonNhapDAO dao = new CTHoaDonNhapDAO();

        public DataTable GetData()
        {
            return dao.GetData();
        }
        public DataTable GetDataByID(string ID)
        {
            return dao.GetDataByID(ID);
        }
        public int Insert(CTHoaDonNhap obj)
        {
            return dao.Insert(obj);
        }
        public int Update(CTHoaDonNhap obj)
        {
            return dao.Update(obj);
        }
        public int Delete(string ID)
        {
            return dao.Delete(ID);
        }
    }
}
