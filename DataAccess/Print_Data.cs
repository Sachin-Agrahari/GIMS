using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace DataAccess
{
    public class Print_Data
    {
        string conStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;


        public List<tblPrint> GetPrints()
        {
            string str = "  Select * from [PRINT] Order by Name "; 

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<tblPrint> _print = new List<tblPrint>();
            foreach (DataRow dr in dt.Rows)
            {
                _print.Add(new tblPrint
                {
                    id = CommonModule.ConvertStringToInt(dr["id"].ToString()),
                    Print = dr["Print"].ToString(), 
                    Active = CommonModule.ConvertStringToInt(dr["Active"].ToString())
                });
            }
            return _print;
        }


        #region Print
        public string ManagePrint(string Print, int Active, string PrintId, string Username, string TranIP)
        {
            string result;
            SqlParameter[] param = new SqlParameter[7];
            if (PrintId == "")
            {
                param[0] = new SqlParameter("@Action", "ManagePrintData");
            }
            else
            {
                param[0] = new SqlParameter("@Action", "ManagePrintEditData");
            }
            param[1] = new SqlParameter("@Print", Print);
            param[2] = new SqlParameter("@Active", Active);
            param[3] = new SqlParameter("@ReturnValue", SqlDbType.VarChar, 100);
            param[4] = new SqlParameter("@PrintId", PrintId);
            param[5] = new SqlParameter("@Username", Username);
            param[6] = new SqlParameter("@TranIP", TranIP);
            param[3].Direction = ParameterDirection.Output;
            int res = SqlHelper.ExecuteNonQuery(conStr, CommandType.StoredProcedure, "Proc_Ol_Print", param);
            result = param[3].Value.ToString();
            return result;
        }

        public List<Ol_PrintData> GetViewPrintData(string searchQuery = "", int page = 1)
        {
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Action", "GetPrintData");
            param[1] = new SqlParameter("@Search", searchQuery);
            param[2] = new SqlParameter("@PageNumber", page);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_Ol_Print", param).Tables[0];
            List<Ol_PrintData> _parts = new List<Ol_PrintData>();
            foreach (DataRow dr in dt.Rows)
            {
                _parts.Add(new Ol_PrintData
                {
                    PrintId = CommonModule.ConvertStringToInt(dr["id"].ToString()),
                    Name = dr["Name"].ToString(),
                    Print = dr["Name"].ToString(),
                    Active = CommonModule.ConvertStringToBoolean(dr["Active"].ToString()),
                    TotalCount = Convert.ToInt32(dr["TotalCount"]),
                });
            }
            return _parts;
        }

        public DataTable SetPrintData(int PrintId)
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Action", "SetPrintData");
            param[1] = new SqlParameter("@PrintId", PrintId);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_Ol_Print", param).Tables[0];
            return dt;
        }
        #endregion Print
    }
}