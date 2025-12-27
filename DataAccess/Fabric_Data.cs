using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Microsoft.ApplicationBlocks.Data;
using EntityClass;

namespace DataAccess
{
   public class Fabric_Data
   {
        string conStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        
        #region Fabric
        public DataTable BindUOM()
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Action","GetUOM");
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_OL_Fabric", param).Tables[0];
            return dt;
        }

        public string ManageFabricData(Ol_Fabric FabricData,string UserName,string TranIP)
        {
            SqlParameter[] param = new SqlParameter[9];
            if (FabricData.FabricID != 0)
            {
                param[0] = new SqlParameter("@Action", "ManageFabricEditData");
            }
            else
            {
                param[0] = new SqlParameter("@Action", "ManageFabricData");
            }
            param[1] = new SqlParameter("@Fabric", FabricData.FABRIC);
            param[2] = new SqlParameter("@UOM", FabricData.UOM);
            param[3] = new SqlParameter("@DECIMALS", FabricData.DECIMALS);
            param[4] = new SqlParameter("@Exclude", FabricData.Exclude);
            param[5] = new SqlParameter("@FabricID", FabricData.FabricID);
            param[6] = new SqlParameter("@ReturnValue", SqlDbType.VarChar, 100);
            param[7] = new SqlParameter("@UserName", UserName);
            param[8] = new SqlParameter("@TranIP", TranIP);
            param[6].Direction = ParameterDirection.Output;
            int r = SqlHelper.ExecuteNonQuery(conStr, CommandType.StoredProcedure, "Proc_OL_Fabric", param);
            string res = param[6].Value.ToString();
            return res;
        }
        
        public List<Ol_Fabric> ViewFabric(int page = 1, string searchQuery = "")
        {
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Action", "GetFabricData");
            param[1] = new SqlParameter("@Search", searchQuery);
            param[2] = new SqlParameter("@PageNumber", page);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_OL_Fabric", param).Tables[0];
            List<Ol_Fabric> _parts = new List<Ol_Fabric>();
            foreach (DataRow dr in dt.Rows)
            {
                _parts.Add(new Ol_Fabric
                {
                    FABRIC = dr["FABRIC"].ToString(),
                    UOM = dr["UOM"].ToString(),
                    Exclude = dr["Exclude"].ToString(),
                    DECIMALS = (float)Convert.ToDecimal(dr["DECIMALS"]),
                    FabricID = Convert.ToInt32( dr["id"]),
                    TotalCount = Convert.ToInt32(dr["TotalCount"]),
                });
            }
            return _parts;
        }

        public DataTable SetFabricData(int FabricID)
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Action", "SetFabricData");
            param[1] = new SqlParameter("@FabricID", FabricID);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_OL_Fabric", param).Tables[0];
            return dt;
        }
        #endregion Fabric
    }
}
