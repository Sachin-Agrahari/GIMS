using DataAccess;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;

namespace GIMS.Models
{
    public class General
    {
        private int Admin = 0;
        private int Edp = 0;
        private int ShowMenu = 0;
        private int Online = 0;
        private int AllowDrillDown = 0;
        private string CompCode = string.Empty;

        public General()
        {
            if (HttpContext.Current.Session["LoginName"] != null)
            {
                string str = " Select * from dbo.[Fun_GetPermissions]( '" + GetUser() + "','PENDING ACTIVITY','') where PermissionName = 'ADMIN'";
                if (SqlConnect.ExecuteData(str).Tables[0].Rows.Count > 0)
                    Admin = 1;

                str = " Select * from dbo.[Fun_GetPermissions]( '" + GetUser() + "','PENDING ACTIVITY','') where PermissionName = 'EDP'";
                if (SqlConnect.ExecuteData(str).Tables[0].Rows.Count > 0)
                    Edp = 1;

                str = " Select isnull(ShowMenu,0) ShowMenu,isnull(Online,0) Online,isnull(DrillDown,0) DrillDown from USER_RIGHT where [LOGIN] = '" + GetUser() + "'  ";
                DataTable dt = SqlConnect.ExecuteData(str).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    ShowMenu = Convert.ToInt32(dt.Rows[0]["ShowMenu"].ToString());
                    Online = Convert.ToInt32(dt.Rows[0]["Online"].ToString());
                    AllowDrillDown = Convert.ToInt32(dt.Rows[0]["DrillDown"].ToString());
                }
            }
        }

        public static void CreateReportLog(string ReportGen)
        {
            General objGen = new General();
            string error = "insert into REPORT_VIEW_LOG(REPORT_NAME,[USER_NAME],REPORT_PATH,DT_TIME) values('" + ReportGen + "','" + objGen.GetUser() + "','WebReport',getdate())";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
        }

        public static Boolean ValidSubPermission(string PageName, string SubPermission)
        {
            GGWebService ggService = new GGWebService();
            DataTable dtt = new DataTable();
            General objGen = new General();
            Boolean ret = false;

            dtt = ggService.GetPermissions(PageName, objGen.GetUser());
            DataView BOMPermission = new DataView();
            BOMPermission = dtt.DefaultView;
            BOMPermission.RowFilter = "PermissionName = '" + SubPermission + "' ";

            if (BOMPermission.Count > 0)
            {
                ret = true;
            }
            return ret;

        }
        public int GetAdmin()
        {
            return Admin;
        }

        public int GetEdp()
        {
            return Edp;
        }

        public int GetShowMenu()
        {
            return ShowMenu;
        }
        public int GetOnline()
        {
            return Online;
        }
        public int GetAllowDrillDown()
        {
            return AllowDrillDown;
        }
        public string GetUser()
        {
            return HttpContext.Current.Session["LoginName"].ToString();
        }

        public string GetUserID()
        {
            return HttpContext.Current.Session["UID"].ToString();
        }

        public string GetLoginCompanyID()
        {
            return HttpContext.Current.Session["CompanyID"].ToString();
        }

        public string GetLoginCompCode()
        {
            return HttpContext.Current.Session["CookieConnection"].ToString();
        }

        public string GetUserIP()
        {
            return HttpContext.Current.Request.UserHostAddress.ToString();
        }

        public Boolean ValidForPO(string CompCode)
        {
            Boolean ret = true;
            string str = " Select ID from company where id in (Select companyid from PREMISES where CompCode ='" + CompCode + "') ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            foreach (DataRow row in dt.Rows)
            {
                if (row[0].ToString() == "1")
                    ret = false;
            }
            return ret;
        }


        public Boolean ValidKeyForPO(string Key_Number)
        {
            Boolean ret = true;
            string str = " Select * from Export_Order where KEY_NUMBER = '" + Key_Number + "'  and PO_Allowed = 2 ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            if (dt.Rows.Count > 0)
                ret = false;

            return ret;
        }

    }
}