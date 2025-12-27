using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Vehicle_DashboardMaster : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if ((Session["LoginName"] == null) || (Session["CookieConnection"] == null) || (Session["UserProfile"] == null) || (Session["UID"] == null))
        {
            string defaultPort = ConfigurationManager.AppSettings["portno"].ToString();

            // Session.Abandon();
            if (Session["CompanyName"] == null)
            {
                //string AppPort = ConfigurationManager.AppSettings["AppPort"].ToString();
                //Session["RedirectURL"] = AppPort + Request.RawUrl.ToString();
                Session["RedirectURL"] = Request.Url.OriginalString;
                Response.Redirect("~/LoginNew.aspx");
            }
            //Response.Redirect("http://" + defaultPort + "/Default.aspx");
        }

       // string sty = BindMenu();
        var FromDate = "01-Jan-" + DateTime.Now.Year.ToString();
        var ToDate = DateTime.Now.ToString("dd-MMM-yyyy");
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + Session["LoginName"].ToString() + "','" + FromDate + "','" + ToDate + "');", true);


    }

    

}
