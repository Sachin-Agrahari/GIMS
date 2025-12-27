using EntityClass;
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
    public class Quality_Data
    {
        string conStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

        #region Quality
        public DataTable GetFabric()
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Action", "GetFabric");
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_OL_Quality", param).Tables[0];
            return dt;
        }

        public string ManageQualityData(Ol_Quality QualityData,string UserName,string TranIP)
        {
            string result;
            SqlParameter[] param = new SqlParameter[8];
            if (QualityData.QualityId == null)
            {
                param[0] = new SqlParameter("@Action", "ManageQuality");
            }
            else
            {
                param[0] = new SqlParameter("@Action", "ManageEditQuality");
            }
            param[1] = new SqlParameter("@FABRIC", QualityData.Fabric);
            param[2] = new SqlParameter("@QUALITY", QualityData.Quality);
            param[3] = new SqlParameter("@DESC", QualityData.Description);
            param[4] = new SqlParameter("@QualityId", QualityData.QualityId);
            param[5] = new SqlParameter("@ReturnValue", SqlDbType.VarChar, 100);
            param[6] = new SqlParameter("@UserName", UserName);
            param[7] = new SqlParameter("@TranIP", TranIP);
            param[5].Direction = ParameterDirection.Output;
            int r = SqlHelper.ExecuteNonQuery(conStr, CommandType.StoredProcedure, "Proc_Ol_Quality", param);
            result = param[5].Value.ToString();
            return result;
        }

        public List<Ol_Quality> ViewQuality(int page = 1, string searchQuery = "")
        {
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Action", "GetQualityData");
            param[1] = new SqlParameter("@Search", searchQuery);
            param[2] = new SqlParameter("@PageNumber", page);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_Ol_Quality", param).Tables[0];
            List<Ol_Quality> _parts = new List<Ol_Quality>();
            foreach (DataRow dr in dt.Rows)
            {
                _parts.Add(new Ol_Quality
                {
                    Fabric = dr["FABRICNAME"].ToString(),
                    Quality = dr["QUALITY"].ToString(),
                    Description = dr["Description"].ToString(),
                    QualityId = dr["id"].ToString(),
                    TotalCount = Convert.ToInt32(dr["TotalCount"]),
                });
            }
            return _parts;
        }

        public DataTable SetQualityData(string QualityID)
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Action", "SetQualityData");
            param[1] = new SqlParameter("@QualityId", QualityID);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_Ol_Quality", param).Tables[0];
            return dt;
        }
        #endregion Quality
    }
}
