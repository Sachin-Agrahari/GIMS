using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntityClass;

namespace DataAccess
{
    public class FabricWidth_Data
    {
        string conStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

        public DataSet GetMaster()
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Action", "GetMaster");
            DataSet ds = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_FabricWidth", param);
            return ds;
        }

        public string MangeFabricWidth(Ol_FabricWidth FabricWidth,string UserName,string TranIP)
        {
            SqlParameter[] param = new SqlParameter[8];
            if (FabricWidth.WidthId != 0)
            {
                param[0] = new SqlParameter("@Action", "ManageEditFabricWidth");
            }
            else
            {
                param[0] = new SqlParameter("@Action", "ManageFabricWidth");
            }
            param[1] = new SqlParameter("@Fabric", FabricWidth.FabricId);
            param[2] = new SqlParameter("@WidthId", FabricWidth.WidthId);
            param[3] = new SqlParameter("@Quality", FabricWidth.QualityId);
            param[4] = new SqlParameter("@Width", FabricWidth.Width);
            param[5] = new SqlParameter("@ReturnValue", SqlDbType.VarChar, 100);
            param[6] = new SqlParameter("@UserName", UserName);
            param[7] = new SqlParameter("@TranIP", TranIP);
            param[5].Direction = ParameterDirection.Output;
            int r = SqlHelper.ExecuteNonQuery(conStr, CommandType.StoredProcedure, "Proc_FabricWidth", param);
            return param[5].Value.ToString();
        }

        public List<Ol_FabricWidth> ViewFabricWidthMaster(int page = 1, string searchQuery = "")
        {
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Action", "GetFabricWidth");
            param[1] = new SqlParameter("@Search", searchQuery);
            param[2] = new SqlParameter("@PageNumber", page);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_FabricWidth", param).Tables[0];
            List<Ol_FabricWidth> _parts = new List<Ol_FabricWidth>();
            foreach (DataRow dr in dt.Rows)
            {
                _parts.Add(new Ol_FabricWidth
                {
                    FabricName = dr["FABRIC1"].ToString(),
                    QualityName = dr["QUALITY1"].ToString(),
                    Width = dr["Width"] != DBNull.Value ? Convert.ToInt32(dr["Width"]) : 0,
                    WidthId = Convert.ToInt32(dr["Id"]),
                    TotalCount = Convert.ToInt32(dr["TotalCount"]),
                });
            }
            return _parts;
        }

        public DataTable SetFabricWidth(int WidthId)
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Action", "SetFabricMaster");
            param[1] = new SqlParameter("@WidthId", WidthId);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_FabricWidth", param).Tables[0];
            return dt;
        }
    }
}
