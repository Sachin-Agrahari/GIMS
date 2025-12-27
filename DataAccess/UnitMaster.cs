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
    public class UnitMaster
    {
        string conStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

        #region UnitMaster

        public string ManageUnitMaster(Ol_Unit Units,string UserName,string TranIP)
        {
            SqlParameter[] param = new SqlParameter[6];
            if (Units.UnitID != 0)
            {
                param[0] = new SqlParameter("@Action", "ManageEditUnit");

            }
            else
            {
                param[0] = new SqlParameter("@Action", "ManageUnit");
            }
            param[1] = new SqlParameter("@UnitID", Units.UnitID);
            param[2] = new SqlParameter("@Unit",Units.Unit);
            param[3] = new SqlParameter("@ReturnValue", SqlDbType.VarChar, 100);
            param[4] = new SqlParameter("@TranIP", TranIP);
            param[5] = new SqlParameter("@UserName", UserName);
            param[3].Direction = ParameterDirection.Output;
            int r = SqlHelper.ExecuteNonQuery(conStr, CommandType.StoredProcedure, "Proc_Unit", param);
            string result = param[3].Value.ToString();
            return result;
        }
        
        public List<Ol_Unit> GetUnit(int page = 1, string searchQuery = "")
        {
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Action", "GetUnit");
            param[1] = new SqlParameter("@Search", searchQuery);
            param[2] = new SqlParameter("@PageNumber", page);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_Unit", param).Tables[0];
            List<Ol_Unit> _parts = new List<Ol_Unit>();
            foreach (DataRow dr in dt.Rows)
            {
                _parts.Add(new Ol_Unit
                {
                    Unit = dr["UNITS"].ToString(),
                    UnitID = Convert.ToInt32(dr["id"]),
                    TotalCount = Convert.ToInt32(dr["TotalCount"]),
                });
            }
            return _parts;
        }

        public DataTable SetUnit(int UnitID)
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Action", "SetUnit");
            param[1] = new SqlParameter("@UnitID", UnitID);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_Unit", param).Tables[0];
            return dt;
        }

        #endregion UnitMaster

        #region ConversionFormula

        public DataTable GetUnitMaster()
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Action", "GetUnitMaster");
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_ConversionFormula", param).Tables[0];
            return dt;
        }

        public string ManageConversion(Ol_UnitConversion Conv_Unit)
        {
            SqlParameter[] param = new SqlParameter[8];
            param[0] = new SqlParameter("@Action", "ManageConversion");
            param[1] = new SqlParameter("@iunit", Conv_Unit.IUnit);
            param[2] = new SqlParameter("@Punit", Conv_Unit.PUnit);
            param[3] = new SqlParameter("@Symbol", Conv_Unit.Symbol);
            param[4] = new SqlParameter("@value1", Conv_Unit.Value);
            param[5] = new SqlParameter("@Description", Conv_Unit.Description);
            param[6] = new SqlParameter("@UnitId", Conv_Unit.UnitID);
            param[7] = new SqlParameter("@ReturnValue", SqlDbType.VarChar, 100);
            param[7].Direction = ParameterDirection.Output;
            int r = SqlHelper.ExecuteNonQuery(conStr, CommandType.StoredProcedure, "Proc_ConversionFormula", param);
            string result = param[7].Value.ToString();
            return result;
        }

        public List<Ol_UnitConversion> GetConversionFormula(int page = 1, string searchQuery = "")
        {
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Action", "GetConvUnit");
            param[1] = new SqlParameter("@Search", searchQuery);
            param[2] = new SqlParameter("@PageNumber", page);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_ConversionFormula", param).Tables[0];
            List<Ol_UnitConversion> _parts = new List<Ol_UnitConversion>();
            foreach (DataRow dr in dt.Rows)
            {
                _parts.Add(new Ol_UnitConversion
                {
                    VPUnit = dr["VPUnit"].ToString(),
                    VIUnit = dr["VIUnit"].ToString(),
                    Symbol = dr["Symbol"].ToString(),
                    Description = dr["Description"].ToString(),
                    UnitID = Convert.ToInt32(dr["id"]),
                    TotalCount = Convert.ToInt32(dr["TotalCount"]),
                });
            }
            return _parts;
        }

        public DataTable SetConversionUnit(int UnitID)
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Action", "SetConvUnit");
            param[1] = new SqlParameter("@UnitId", UnitID);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_ConversionFormula", param).Tables[0];
            return dt;
        }

        #endregion ConversionFormula
    }
}
