using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class ThongKeDAO
    {
        dbConnect db = new dbConnect();

        public DataTable GetData()
        {
            return db.GetData("ThongKeCuaHang", null);
        }
        public DataTable SelectTop()
        {
            return db.GetData("SelectTop", null);
        }
    }
}
