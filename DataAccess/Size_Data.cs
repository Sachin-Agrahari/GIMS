using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using EntityClass;
using System.Collections.Generic;
using System;

namespace DataAccess
{
    public class Size_Data
    {
        string conStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

        public DataTable GetAccessoryData()
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Action", "GetAccessoryData");
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_Size", param).Tables[0];
            return dt;
        }

        public string ManageSize(Ol_Size Sizes,string UserName,string TranIP)
        {
            SqlParameter[] param = new SqlParameter[8];
            if (Sizes.SizeID != 0)
            {
                param[0] = new SqlParameter("@Action", "ManageEditSize");
            }
            else
            {
                param[0] = new SqlParameter("@Action", "ManageSize");
            }
            param[1] = new SqlParameter("@Accessory", Sizes.Accessory);
            param[2] = new SqlParameter("@Active", Sizes.Active);
            param[3] = new SqlParameter("@Size", Sizes.Size);
            param[4] = new SqlParameter("@SizeID", Sizes.SizeID);
            param[5] = new SqlParameter("@ReturnValue", SqlDbType.VarChar, 100);
            param[6] = new SqlParameter("@UserName", UserName);
            param[7] = new SqlParameter("@TranIP", TranIP);
            param[5].Direction = ParameterDirection.Output;
            int r = SqlHelper.ExecuteNonQuery(conStr, CommandType.StoredProcedure, "Proc_Size", param);
            string result = param[5].Value.ToString();
            return result;
        }

        public List<Ol_Size> ViewSizeMaster(int page = 1, string searchQuery = "")
        {
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Action", "GetSizeData");
            param[1] = new SqlParameter("@Search", searchQuery);
            param[2] = new SqlParameter("@PageNumber", page);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_Size", param).Tables[0];
            List<Ol_Size> _parts = new List<Ol_Size>();
            foreach (DataRow dr in dt.Rows)
            {
                _parts.Add(new Ol_Size
                {
                    SizeID = CommonModule.ConvertStringToInt(dr["id"].ToString()),
                    Size = dr["SIZEs" +
                    ""].ToString(),
                    AccessoryName = dr["ACCESSORYNAME"].ToString(),
                    Active = CommonModule.ConvertStringToBoolean(dr["Active"].ToString()),
                    TotalCount = Convert.ToInt32(dr["TotalCount"]),
                });
            }
            return _parts;
        }

        public DataTable SetSize(int SizeID)
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Action", "SetSizeData");
            param[1] = new SqlParameter("@SizeID", SizeID);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_Size", param).Tables[0];
            return dt;
        }
    }
}
