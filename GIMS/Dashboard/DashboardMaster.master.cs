
using DataAccess;
using GIMS.Models;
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

public partial class Dashboard_DashboardMaster : System.Web.UI.MasterPage
{
    General objGen = new General();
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
                Session["RedirectURL"] = "/" + Request.Url.OriginalString;
                Response.Redirect("~/LoginNew.aspx");
            }
            //Response.Redirect("http://" + defaultPort + "/Default.aspx");
        }

        // string sty = BindMenu();

        string MasterUID = string.Empty;
        string MasterLoginName = string.Empty;
        string MasterUserProfile = string.Empty;
        string MastermFlag = string.Empty;
        string MasterPremisesR = string.Empty;
        string MasterUserGroupPremises = string.Empty;
        string MasterCookieConnection = string.Empty;
        string MasterCompanyName = string.Empty;
        string MasterCompanyID = string.Empty;
        string MasterCompanyUnit = string.Empty;
        string MasterPrmisesID = string.Empty;
        string Festival = string.Empty;

        string CurrentURL = Request.FilePath.TrimStart('/');

        var Port = Request.Url.Port;

        if (Session["UID"] != null)
        {
            MasterUID = Session["UID"].ToString();
        }
        if (Session["LoginName"] != null)
        {
            MasterLoginName = objGen.GetUser();// Session["LoginName"].ToString();
        }
        if (Session["UserProfile"] != null)
        {
            MasterUserProfile = Session["UserProfile"].ToString();
        }
        if (Session["mFlag"] != null)
        {
            MastermFlag = Session["mFlag"].ToString();
        }
        if (Session["PremisesR"] != null)
        {
            MasterPremisesR = Session["PremisesR"].ToString();
        }
        if (Session["UserGroupPremises"] != null)
        {
            MasterUserGroupPremises = Session["UserGroupPremises"].ToString().Replace("'", "~");
        }
        if (Session["CookieConnection"] != null)
        {
            MasterCookieConnection = Session["CookieConnection"].ToString();
        }
        if (Session["CompanyName"] != null)
        {
            MasterCompanyName = Session["CompanyName"].ToString();
        }
        if (Session["CompanyID"] != null)
        {
            MasterCompanyID = Session["CompanyID"].ToString();
        }
        if (Session["CompanyUnit"] != null)
        {
            MasterCompanyUnit = Session["CompanyUnit"].ToString();
        }
        if (Session["PrmisesID"] != null)
        {
            MasterPrmisesID = Session["PrmisesID"].ToString();
        }
        if (Session["Festival"] != null)
        {
            Festival = Session["Festival"].ToString();
        }

        var FromDate = "01-Jan-" + DateTime.Now.Year.ToString();
        var ToDate = "31-Jan-" + (DateTime.Now.Year + 1).ToString();

        //    }
        //ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "FunMasterJSfirstLoad('" + MasterUID + "','" + MasterLoginName + "','" + MasterUserProfile + "','"
        //    + MastermFlag + "','" + MasterPremisesR + "','" + MasterCookieConnection + "','" + MasterCompanyName + "','" + MasterCompanyID + "','" + MasterCompanyUnit + "','"
        //    + MasterPrmisesID + "','" + MasterUserGroupPremises + "','" + Festival + "'); OnLoadCallMethod('" + Session["LoginName"].ToString() + "','" + FromDate + "','" + ToDate + "');", true);

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + MasterUID + "','" + MasterLoginName + "','" + MasterUserProfile + "','"
            + MastermFlag + "','" + MasterPremisesR + "','" + MasterCookieConnection + "','" + MasterCompanyName + "','" + MasterCompanyID + "','" + MasterCompanyUnit + "','"
            + MasterPrmisesID + "','" + MasterUserGroupPremises + "','" + Festival + "','" + Session["LoginName"].ToString() + "','" + FromDate + "','" + ToDate + "','" + objGen.GetShowMenu() + "');", true);

    }



}
