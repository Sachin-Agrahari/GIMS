using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
   public class TNA
   {
        string conStr1 = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

        public DataTable GetTimeUpdationData(string fromDate, string toDate, string status, int page, string search)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[6];
                param[0] = new SqlParameter("@Action", "GetTimeActionUpdationData");
                param[1] = new SqlParameter("@Search", search);
                param[2] = new SqlParameter("@FromDate", fromDate);
                param[3] = new SqlParameter("@Todate", toDate);
                param[4] = new SqlParameter("@Status", status);
                param[5] = new SqlParameter("@Page", page);
                DataTable dt = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_TimeAction_Updation", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
   }
}
