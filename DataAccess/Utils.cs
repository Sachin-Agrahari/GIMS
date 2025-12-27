using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class Utils
    {
        public List<Dictionary<string, object>> GetLiveConnection(int Refresh)
        {
            DataTable dt = new DataTable();
            string str = "";
            if (Refresh == 1)
            {
                str = "sp_LiveConnection ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }

            str = "  Declare @DTTM DateTime ";
            str += " Select @DTTM = Max(DTTM) from tblDatabaseConnection  ";
            str += " Select cast(cast(DTTM as smalldatetime) as varchar(50)) DTTM,GroupName,DBName,NumberOfConnections from tblDatabaseConnection where DTTM = @DTTM Order by 2 desc,3 desc  ";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }
    }
}
