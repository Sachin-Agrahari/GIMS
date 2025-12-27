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

    public class Type_Data
    {
        string conStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

        public DataTable GetAccessoryData()
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Action", "GetAccessoryData");
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_Type", param).Tables[0];
            return dt;
        }

        public string ManageType(Ol_TypeMaster Types, string UserName, string TranIP)
        {
            SqlParameter[] param = new SqlParameter[8];
            if (Types.TypeID != 0)
            {
                param[0] = new SqlParameter("@Action", "ManageEditType");
            }
            else
            {
                param[0] = new SqlParameter("@Action", "ManageType");
            }
            param[1] = new SqlParameter("@Type", Types.Type);
            param[2] = new SqlParameter("@Accessory", Types.Accessory);
            param[3] = new SqlParameter("@AliasName", Types.AliasName);
            param[4] = new SqlParameter("@TypeID", Types.TypeID);
            param[5] = new SqlParameter("@UserName", UserName);
            param[6] = new SqlParameter("@TranIP", TranIP);
            param[7] = new SqlParameter("@ReturnValue", SqlDbType.VarChar, 100);
            param[7].Direction = ParameterDirection.Output;
            int r = SqlHelper.ExecuteNonQuery(conStr, CommandType.StoredProcedure, "Proc_Type", param);
            string result = param[7].Value.ToString();
            return result;
        }

        public List<Ol_TypeMaster> ViewTypeMaster(int page = 1, string searchQuery = "")
        {
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Action", "GetType");
            param[1] = new SqlParameter("@Search", searchQuery);
            param[2] = new SqlParameter("@PageNumber", page);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_Type", param).Tables[0];
            List<Ol_TypeMaster> _parts = new List<Ol_TypeMaster>();
            foreach (DataRow dr in dt.Rows)
            {
                _parts.Add(new Ol_TypeMaster
                {
                    Accessory = dr["Accessorys"].ToString(),
                    Type = dr["TYPE"].ToString(),
                    AliasName = dr["alias_name"].ToString(),
                    TypeID = Convert.ToInt32(dr["id"]),
                    TotalCount = Convert.ToInt32(dr["TotalCount"]),
                });
            }
            return _parts;
        }

        public DataTable SetType(int TypeID)
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Action", "SetType");
            param[1] = new SqlParameter("@TypeID", TypeID);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_Type", param).Tables[0];
            return dt;
        }

    }
}
