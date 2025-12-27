using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Dashboard_MasterPage_Blank : System.Web.UI.MasterPage
{
    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);
        if ((Session["LoginName"] == null) || (Session["CookieConnection"] == null) || (Session["UserProfile"] == null) || (Session["UID"] == null))
        {
            string defaultPort = ConfigurationManager.AppSettings["portno"].ToString();

            // Session.Abandon();
            if (Session["CompanyName"] == null)
            {
                string AppPort = ConfigurationManager.AppSettings["AppPort"].ToString();
                Session["RedirectURL"] = "/" + Request.RawUrl.ToString();
                Response.Redirect("/LoginNew.aspx");
            }
            //Response.Redirect("http://" + defaultPort + "/Default.aspx");
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if ((Session["LoginName"] == null) || (Session["CookieConnection"] == null) || (Session["UserProfile"] == null) || (Session["UID"] == null))
        {            
                Response.Redirect("~/LoginNew.aspx");     
        }
     

    }
}
