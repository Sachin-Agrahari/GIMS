
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProgressbarPoc;

public partial class PendingDashboard : System.Web.UI.Page
{
    private const string sessionKey = "progress";
    
    public Progress Progress
    {
        get
        {
            if (Session[sessionKey] == null)
                Session.Add(sessionKey, new Progress());
            return Session[sessionKey] as Progress;
        }
        set
        {
            Session[sessionKey] = value;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        var MerchantName = "";

        if (Request.QueryString["MerchantName"] != null)
        {
            MerchantName = Request.QueryString["MerchantName"].ToString();
        }
        MerchantName = Session["LoginName"].ToString();
        var Compcode = Session["CookieConnection"].ToString();
        int Adminparent = 0;
        Page p = this.Context.Handler as Page;
        if (p != null)
        {
            if (p.MasterPageFile == "/Dashboard/MasterPage_Blank.master")
                Adminparent = 1;
        }
        StartDownload(MerchantName, MerchantName, Compcode, Adminparent);

        ltrRecentLink.Text = BindRecentLink();
    }

    public void StartDownload(string Currentuser, string LoginName, string Compcode,int Adminparent)
    {
        Progress = null;
        Progress.Add(new ProgressStep(" <center>  <img src='images/Process.gif' /> </center>", "0", string.Format("Step # {0}", "Please select a company."), ProgressStatus.InProgress));

        Run run = new Run(BindContent);
        IAsyncResult res = run.BeginInvoke(Currentuser, LoginName, Compcode, 1, Adminparent, (IAsyncResult ar) =>
        {
        }, null);

        res = run.BeginInvoke(Currentuser, LoginName, Compcode, 0, Adminparent, (IAsyncResult ar) =>
        {
        }, null);

    }

    public delegate void Run(string Currentuser, string LoginName, string Compcode, int type,int Adminparent);



    [WebMethod(EnableSession = true)]
    public static string CheckDownload()
    {
        return HttpContext.Current.Session[sessionKey] == null ? string.Empty : ((Progress)HttpContext.Current.Session[sessionKey]).ToString();
        //return HttpContext.Current.Session[sessionKey] == null ? string.Empty : ((Progress)HttpContext.Current.Session[sessionKey]).ToString();
    }

    [WebMethod(EnableSession = true)]
    public static string ChangeUser(string User)
    {
        var Compcode = HttpContext.Current.Session["CookieConnection"].ToString();
        var LoginName = HttpContext.Current.Session["LoginName"].ToString();

        PendingDashboard P = new PendingDashboard();
        P.StartDownload(User, LoginName, Compcode, 1);
        return "";
    }

    public void BindContent(string Currentuser, string LoginName, string Compcode, int type, int Adminparent)
    {
        DataTable dtPremises = new DataTable();
        StringBuilder ContentStr = new StringBuilder();

        int adminFlag = 0;
        //if (MerchantName != "")
        //{
        //    adminFlag = 0;
        //}
        //else
        //{
        //    adminFlag = 1;
        //    MerchantName = Session["LoginName"].ToString();
        //}

        string strget = String.Empty;
        strget = "sp_PendingDashboard '" + Currentuser + "'," + adminFlag + ",'" + Compcode + "'," + type;
        //   strget = "sp_PendingDashboard 'BIKRAM'";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            //ContentStr.Append(" <div class='col-md-4 col-sm-6 col-xs-12'> ");
            //ContentStr.Append("   <div class='info-box'> ");
            //ContentStr.Append("     <span class='info-box-icon " + dtrow["Cname"].ToString() + "'><i class='fa fa-envelope-o'></i></span> ");
            //if (LoginName == Currentuser)
            //    ContentStr.Append("     <div class='info-box-content' onclick='OpenPendingPopup(\"" + dtrow["URL"].ToString() + "\",\"" + dtrow["width"].ToString() + "\",\"" + dtrow["height"].ToString() + "\",\"" + dtrow["DialogName"].ToString() + "\",\"" + dtrow["Popup"].ToString() + "\")' > ");
            //else
            //    ContentStr.Append("     <div class='info-box-content' onclick='OpenValidPopup(\"" + Currentuser + "\")' > ");
            //ContentStr.Append("       <span class='info-box-text'>" + dtrow["name"].ToString() + "</span> ");
            //ContentStr.Append("       <span class='info-box-number'>" + dtrow["Cnt"].ToString() + "</span> ");
            //ContentStr.Append("     </div> ");
            //ContentStr.Append("   </div> ");
            //ContentStr.Append(" </div> ");
            
            ContentStr.Append(" <div class='animated flipInY col-12 col-md-4 '> ");
            ContentStr.Append("     <div class=\"small-box " + dtrow["Cname"].ToString() + "\">");
            ContentStr.Append("         <div class=\"inner\">");
            ContentStr.Append("             <label for=\"Company Employee\">" + dtrow["name"].ToString() + "</label>");
            if (type == 0)
                ContentStr.Append("             <span class=\"info-box-number\">" + dtrow["Cnt"].ToString() + "</span>");
            ContentStr.Append("         </div>");
            ContentStr.Append("         <div class=\"icon\">");
            ContentStr.Append("             <i class=\"fa fa-address-book-o\"></i>");
            ContentStr.Append("         </div>");
            if (LoginName == Currentuser)
                ContentStr.Append("         <a  href=\"javascript:void(0);\" onclick='OpenPendingPopup(\"" + dtrow["URL"].ToString() + "\",\"" + (Adminparent == 1 ? "100%" :dtrow["width"].ToString()) + "\",\"" + dtrow["height"].ToString() + "\",\"" + dtrow["DialogName"].ToString() + "\",\"" + dtrow["Popup"].ToString() + "\")'  class=\"small-box-footer\">More info <i class=\"fa fa-arrow-circle-right\"></i></a>");
            else
                ContentStr.Append("         <a  href=\"javascript:void(0);\"  onclick='OpenValidPopup(\"" + Currentuser + "\")'  class=\"small-box-footer\">More info <i class=\"fa fa-arrow-circle-right\"></i></a>");
            ContentStr.Append("     </div>");
            ContentStr.Append(" </div> ");
        }
        Progress.Add(new ProgressStep(ContentStr.ToString(), "0", string.Format("Step # {0}", "Please select a company."), ProgressStatus.InProgress));
        //return ContentStr.ToString();
        //ltrReport.Text = ContentStr.ToString();
    }

    public string BindRecentLink()
    {
        DataTable dtPremises = new DataTable();
        StringBuilder ContentStr = new StringBuilder();
        string strget = String.Empty;
        //strget = "sp_PendingDashboard '" + Session["LoginName"] + "'";
        strget = "   Select top 15 UserID,MenuID,M.URL,M.View_MenuName,Max(DTTM) DTTM_N ";
        strget += "   from tblLastVisit L ";
        strget += "     left Join ol_tblmainmenu M on L.MenuID = M.ID ";
        strget += " where MenuID is not null and L.UserID =  (Select id from USER_RIGHT where [LOGIN] =  '" + Session["LoginName"].ToString() + "') ";
        strget += " Group by UserID,MenuID,M.URL,M.View_MenuName ";
        strget += " Order by DTTM_N Desc ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];

        var ChangeMaster = Request.QueryString["ChangeMasterPage"];

        foreach (DataRow dtrow in dt.Rows)
        {
            ContentStr.Append("  <article class='media event' Style='text-align: left;' > ");
            ContentStr.Append("  <div class='media-body'  > ");//style='padding-top: 10px;'
            if (ChangeMaster == null)
            {
                ContentStr.Append("  <a class='title' href='" + dtrow["URL"].ToString() + "' >" + dtrow["View_MenuName"].ToString() + "</a>   ");
            }
            else
            {
                if (dtrow["URL"].ToString().Contains("?"))
                {
                    ContentStr.Append("  <a class='title' href='" + dtrow["URL"].ToString() + "&ChangeMasterPage=true' >" + dtrow["View_MenuName"].ToString() + "</a>   ");
                }
                else
                {
                    ContentStr.Append("  <a class='title' href='" + dtrow["URL"].ToString() + "?ChangeMasterPage=true' >" + dtrow["View_MenuName"].ToString() + "</a>   ");
                }

            }
            ContentStr.Append("  </div> ");
            ContentStr.Append(" <div style='border-bottom: 1px dotted; ' > </div> ");
            ContentStr.Append("  </article> ");
        }

        return ContentStr.ToString();

    }

    [WebMethod(EnableSession = true)]
    public static CCommon[] BindUser()
    {
        var LoginName = HttpContext.Current.Session["LoginName"].ToString();

        string str = "";
        DataSet ds = new DataSet();
        List<CCommon> details = new List<CCommon>();
        str = "Select [Login],ID from USER_RIGHT where (Merchant_head = '" + LoginName + "'  Or [login] = '" + LoginName + "' or ('" + LoginName + "' in ('AJAYGUPTA','POONAM','DEVELOPER') and AllowPendingActivity = 1 and UserRole ='PDMerchant' )) and USER_STATUS = 0 Order by  case when  [login] = '" + LoginName + "' then 0 else 1 end,1  ";
        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                     CommandType.Text, str);
        foreach (DataRow dtrow in ds.Tables[0].Rows)
        {
            CCommon Common = new CCommon();
            Common.DataId = dtrow["id"].ToString();
            Common.DataValue = dtrow["Login"].ToString();
            details.Add(Common);
        }

        return details.ToArray();
    }

    public class CCommon
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }

}