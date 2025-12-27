using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;

namespace DataAccess
{
    public class PremisesU
    {
        public string GetPremisesName(string compcode)
        {
            string PREMISES = "";
            string str = "    Select PREMISES from PREMISES where CompCode ='" + compcode + "' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                PREMISES = dt.Rows[0]["PREMISES"].ToString();
            }
            return PREMISES;
        }

        public List<tblPremises> GetPremises(string compcode)
        {
            string str = " Select id,PREMISES,CompCode,N_CompCode,companyid,Work_Prod,Active,PremisesTime from PREMISES where 1=1 ";
            if (compcode != "")
                str += " and CompCode ='" + compcode + "' ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<tblPremises> _premises = new List<tblPremises>();
            foreach (DataRow dr in dt.Rows)
            {
                _premises.Add(new tblPremises
                {
                    id = CommonModule.ConvertStringToInt(dr["id"].ToString()),
                    PREMISES = dr["PREMISES"].ToString(),
                    CompCode = dr["CompCode"].ToString(),
                    N_CompCode = dr["N_CompCode"].ToString(),
                    companyid = CommonModule.ConvertStringToInt(dr["companyid"].ToString()),
                    Work_Prod = dr["Work_Prod"].ToString(),
                    Active = CommonModule.ConvertStringToInt(dr["Active"].ToString()),
                    PremisesTime = CommonModule.ConvertStringToDate(dr["PremisesTime"].ToString())
                });
            }

            return _premises;
        }


        public string GetFourPointPermissionUnitQuery(string LoginCode)
        {
            string str = @" Select PremisesID into #tempPre from Ol_UserPagePremises UP 
            Left join Ol_PagePermissions PP on UP.PermissionID = PP.PermissionID
            Left Join Ol_Page PA on PA.PageID = PP.PageID
            where [Login] = '" + LoginCode + @"' and PA.PageName = 'FOUR POINT APP' and PermissionName = 'Premises' and UP.Active = 0
            ";
            return str;
        }
    }
}