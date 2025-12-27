using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Logout : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["LoginName"] != null)
        {
            //string MachinName = System.Net.Dns.GetHostEntry(HttpContext.Current.Request.UserHostAddress).HostName.Replace(".richagroup.com", "");
            //string IP = HttpContext.Current.Request.UserHostAddress;
            //string COMP_USER = System.Environment.MachineName;
            //string str = " update USER_COUNTER_SESSION set  STATUS =0,Logout_DTTM=getdate() ";
            //str += "where COMP_IP = '" + IP + "' and COMP_NAME ='" + MachinName + "' and [App_Name] = 'GIMS-ONLINE' ";
            //SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();


            //str = "  insert into [USER_COUNTER_LOG](App_Name,App_id,[login],Comp_Name,Comp_IP,Comp_User,DTTM,Status) ";
            //str += " values('GIMS-ONLINE',-1,'" + Session["LoginName"] + "','" + MachinName + "','"
            //    + HttpContext.Current.Request.UserHostAddress + "','" + COMP_USER + "',getdate(),'LOGOUT') ";            
            //SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            string str = " update User_right Set Logged_Dt=GETDATE(),LoggedIn = 'N'  where [LOGIN] ='" + Session["LoginName"].ToString() + "' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

           // var RedirectURL = Session["RedirectURL"];
            Session.Abandon();
           // Session["RedirectURL"] = RedirectURL;
            Response.Redirect("LoginNew.aspx");
        }

        ClientScript.RegisterStartupScript(typeof(Page), "closePage", "window.close();", true);

    }
}