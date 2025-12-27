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
    public class Colour_Data
    {
        string conStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        public List<tblColour> GetColours()
        {
            string str = "  Select * from COLOUR Order by Name "; 

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<tblColour> _Colour = new List<tblColour>();
            foreach (DataRow dr in dt.Rows)
            {
                _Colour.Add(new tblColour
                {
                    id = CommonModule.ConvertStringToInt(dr["id"].ToString()),
                    NAME = dr["Name"].ToString(), 
                    Active = CommonModule.ConvertStringToInt(dr["Active"].ToString())
                });
            }

            return _Colour;
        }


        #region Colour
        public string ManageColourData(Ol_ColourData _Colour, string UserName, string TranIP)
        {
            string resultMessage;
            SqlParameter[] param = new SqlParameter[7];
            if (_Colour.ColourId == 0)
            {
                param[0] = new SqlParameter("@Action", "ManageColourData");
            }
            else
            {
                param[0] = new SqlParameter("@Action", "ManageEditColourData");
            }
            param[1] = new SqlParameter("@ColourID", _Colour.ColourId);
            param[2] = new SqlParameter("@Colour", _Colour.Colour);
            param[3] = new SqlParameter("@Active", _Colour.Active);
            param[4] = new SqlParameter("@Result", SqlDbType.VarChar, 200);
            param[5] = new SqlParameter("@UserName", UserName);
            param[6] = new SqlParameter("@TranIP", TranIP);
            param[4].Direction = ParameterDirection.Output;
            int result = SqlHelper.ExecuteNonQuery(conStr, CommandType.StoredProcedure, "Proc_OL_Colour", param);
            resultMessage = param[4].Value.ToString();
            return resultMessage;

        }

        public DataTable GetColourByCondition(string colour)
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Action", "GetColourByCondition");
            param[1] = new SqlParameter("@Colour", colour);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_OL_Colour", param).Tables[0];
            return dt;
        }

        public List<Ol_ColourData> GetViewColourData(string searchQuery = "", int page = 1)
        {
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Action", "GetViewColourData");
            param[1] = new SqlParameter("@Search", searchQuery);
            param[2] = new SqlParameter("@PageNumber", page);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_OL_Colour", param).Tables[0];
            List<Ol_ColourData> _parts = new List<Ol_ColourData>();
            foreach (DataRow dr in dt.Rows)
            {
                _parts.Add(new Ol_ColourData
                {
                    ColourId = CommonModule.ConvertStringToInt(dr["id"].ToString()),
                    Colour = dr["NAME"].ToString(),
                    Active = CommonModule.ConvertStringToBoolean(dr["Active"].ToString()),
                    TotalCount = Convert.ToInt32(dr["TotalCount"]),
                });
            }
            return _parts;
        }

        public DataTable GetEditColourData(int ColourID)
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Action", "GetEditColourData");
            param[1] = new SqlParameter("@ColourId", ColourID);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_OL_Colour", param).Tables[0];
            return dt;
        }
        #endregion Colour
    }
}