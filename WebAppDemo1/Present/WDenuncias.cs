using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace WebAppDemo1.Present
{
    public class WDenuncias   
    {
        ManagerBD managerBD;

        public WDenuncias()
        {
            manager = new ManagerBD();
        }
        public DataSet ListaDatos() { 
            DataSet ds = new DataSet();

            List<SqlParameter> parameters = new List<SqlParameter>();
            parameters.Add(new SqlParameter("@opcion", SqlDbType.int) { Value=opcion});
            ds = managerBD.GetData("", parameters.ToArray());

            return ds;
        }

    }
}