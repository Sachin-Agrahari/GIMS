using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using Telerik.Web.UI;
using System.IO;
using System.Text;

public partial class RichaMAster : System.Web.UI.MasterPage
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
        Page.Header.DataBind();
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



        string defaultPort = ConfigurationManager.AppSettings["portno"].ToString();

        if ((Session["LoginName"] == null) || (Session["CookieConnection"] == null) || (Session["UserProfile"] == null) || (Session["UID"] == null))
        {
            //  Session.Abandon();
            if (Session["CompanyName"] == null)
            {
                string AppPort = ConfigurationManager.AppSettings["AppPort"].ToString();
                Session["RedirectURL"] = "/" + Request.RawUrl.ToString();
                Response.Redirect("/LoginNew.aspx");
            }
            Response.Redirect("http://" + defaultPort + "/Default.aspx");
        }
        else
        {
            //string str = "Select Count(*) from TBL_USER_Permissions_New T inner join  ol_tblmainmenu M on T.MenuID=M.id where URL Like '" + CurrentURL + "%' and LOGIN_NAME='" + Session["LoginName"].ToString() + "'";
            //string Ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

            //if (Ret == "0")
            //{
            //    // Response.Redirect("http://localhost:58825/" + "errorpage.aspx");
            //    // Response.Redirect("http://" + defaultPort + "/errorpage.aspx");
            //    Response.Redirect("/LoginNew.aspx");
            //}

            CommanClass CCS = new CommanClass();
            CCS.PageAuthentication();


            MasterLoginName = Session["LoginName"].ToString();
            MasterCompanyUnit = Session["CompanyUnit"].ToString();

            var MainURL = Request.RawUrl.ToString().TrimStart('/');

            string str = " insert into tblLastVisit(UserID,MenuID,DTTM) values(" + Session["UID"] + ",(Select ID from ol_tblmainmenu where URL ='" + MainURL + "'),GetDate())";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            if (Request.QueryString["PopupEnable"] != null)
            {
                if (Request.QueryString["PopupEnable"].ToString() == "1")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", " $('#2Div1024').hide(); $('#Mastermainmenu').hide();  $('body').removeAttr('style'); ", true);
                }
            }

        }

        //if (!IsPostBack)
        //{

        if (Session["UID"] != null)
        {
            MasterUID = Session["UID"].ToString();
        }
        if (Session["LoginName"] != null)
        {
            MasterLoginName = Session["LoginName"].ToString();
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

        //    }
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "FunMasterJSfirstLoad('" + MasterUID + "','" + MasterLoginName + "','" + MasterUserProfile + "','"
            + MastermFlag + "','" + MasterPremisesR + "','" + MasterCookieConnection + "','" + MasterCompanyName + "','" + MasterCompanyID + "','" + MasterCompanyUnit + "','"
            + MasterPrmisesID + "','" + MasterUserGroupPremises + "','" + Festival + "');", true);

        //CommanClass o = new CommanClass();
        //o.CheckStatusT();

    }

    protected void Timer1_Tick(object sender, EventArgs e)
    {
        var LoginName = Session["LoginName"].ToString();
        string str = " update User_right Set Logged_Dt=GETDATE()  where [LOGIN] ='" + LoginName + "' ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        str = "Select * from  User_right where [LOGIN] ='" + LoginName + "' and isnull(ForceLogout,0) = 1";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            Response.Redirect("LoginNew.aspx");
        }

    }
}
