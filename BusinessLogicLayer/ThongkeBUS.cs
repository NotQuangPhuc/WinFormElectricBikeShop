using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
    public class ThongkeBUS
    {
        ThongKeDAO dao = new ThongKeDAO();

        public DataTable GetData()
        {
            return dao.GetData();
        }
        public DataTable SelectTop()
        {
            return dao.SelectTop();
        }
    }
}
