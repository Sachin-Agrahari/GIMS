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
    public class User_Right
    {
        public string GetDashboardDefaultPage(string UserName)
        {
            string URL = "";
            string str = "    Select URL from ol_tblmainmenu_Dashboard where ID = (Select DashboardDefaultPageID from USER_RIGHT where [LOGIN] = '" + UserName + "') ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                URL = dt.Rows[0]["URL"].ToString();
            }
            return URL;
        }

        public string DefaultKeyNo(string UserName)
        {
            string DirectkeyNo = "";
            string str = "select DefaultKeyNo  from USER_RIGHT  where [User]='" + UserName + "'";
            DirectkeyNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

            return DirectkeyNo;
        }

        public DataTable GetPermissions(string UserName, string PageName)
        {
            string str = "sp_GetPermissions '" + UserName + "','" + PageName + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            return dt;
        }

    }
}