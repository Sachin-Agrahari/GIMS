using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MainMasterPageJS : System.Web.UI.Page
{
    public static string UserGroupPremises { get; set; }
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string Master_Timer(string MS_LoginName)
    {

        string str = " if not exists (Select * from User_right_Session (nolock) where login= '" + MS_LoginName + "'  ) ";
        str += " begin ";
        str += " 	insert into User_right_Session WITH(ROWLOCK) ([login]) values('" + MS_LoginName + "' ) ";
        str += " end ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        str = " update User_right_Session  Set Logged_Dt=GETDATE()  where [LOGIN] ='" + MS_LoginName + "' ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        str = "Select * from  User_right_Session (nolock)  where [LOGIN] ='" + MS_LoginName + "' and isnull(ForceLogout,0) = 1";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        string logout = "0";
        if (dt.Rows.Count > 0)
        {
            logout = "1";
        }

        return "30000*" + logout;
    }

    #region "Fill" "Menu"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] Master_FillMainParent(string MS_LoginName)
    {
        string Cont = "";
        // var URL = HttpContext.Current.Request.Url.Authority.ToString();
        string URL = ConfigurationManager.AppSettings["portno"].ToString();
        //if (URL == "180.151.12.214:89")
        //    Cont = " and onlineFlag =1 ";

        var clientIP = System.Web.HttpContext.Current.Request.UserHostAddress;
        bool isIntranetUser = clientIP.StartsWith("192.") || clientIP.StartsWith("172.") || clientIP.StartsWith("10.") || HttpContext.Current.Request.IsLocal;
        if(!isIntranetUser)
            Cont = " and onlineFlag =1 ";

        DataTable dtPremises = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        // string LoginName = HttpContext.Current.Session["LoginName"].ToString();
        string str = " Select distinct * from (Select * from ol_tblmainmenu where [Type] ='GIMS' " + Cont + " and ID in (select MenuID from TBL_USER_Permissions_New where LOGIN_NAME ='" + MS_LoginName + "' and View_Page = 1)  ";
        str += " Union All ";
        str += " Select * from ol_tblmainmenu where ID in (Select item from dbo.Split( ";
        str += " (select  STUFF((Select ',' + show + '' as [text()] from ol_tblmainmenu where [Type] ='GIMS' " + Cont + " and ID in (select MenuID from TBL_USER_Permissions_New ";
        str += "where LOGIN_NAME ='" + MS_LoginName + "' and View_Page = 1) Group By show for xml PATH('')), 1, 1, '')),',')) ) TY  where Parent_Id=0  order by ParentSeq,Seq ";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass user = new CommonClass();
            user.ID = dtrow["ID"].ToString();
            user.Menu_Name = dtrow["Menu_Name"].ToString();
            user.Parent_Id = dtrow["ID"].ToString();
            user.URL = (dtrow["ID"].ToString() == "744" && MS_LoginName.ToUpper() == "AJAYGUPTA") ? "dashboard/index.aspx" : dtrow["URL"].ToString();
            details.Add(user);
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] Master_FillSubParent(string MS_ParentID, string MS_LoginName)
    {
        string Cont = "0";
        //var URL = HttpContext.Current.Request.Url.Authority.ToString();
        string URL = ConfigurationManager.AppSettings["portno"].ToString();
        if (URL == "180.151.12.214:89")
            Cont = "1";

        var clientIP = System.Web.HttpContext.Current.Request.UserHostAddress;
        bool isIntranetUser = clientIP.StartsWith("192.") || clientIP.StartsWith("172.") || clientIP.StartsWith("10.") || HttpContext.Current.Request.IsLocal;
        if (!isIntranetUser)
            Cont = "1";

        DataTable dtPremises = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        string str = "Sp_BindMenu " + MS_ParentID + ",'" + MS_LoginName + "','GIMS'," + Cont + "";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass user = new CommonClass();
            user.ID = dtrow["ID"].ToString();
            user.Menu_Name = dtrow["Menu_Name"].ToString();
            user.Parent_Id = dtrow["ID"].ToString();
            user.URL = dtrow["URL"].ToString();
            user.Tooltip = dtrow["Tooltip"].ToString();
            user.ProdEntry = dtrow["ProdEntry"].ToString();
            details.Add(user);
        }
        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] Master_fillSubChild(string MS_ParentID, string MS_LoginName)
    {
        string Cont = "0";
        //var URL = HttpContext.Current.Request.Url.Authority.ToString();
        string URL = ConfigurationManager.AppSettings["portno"].ToString();
        if (URL == "180.151.12.214:89")
            Cont = "1";


        var clientIP = System.Web.HttpContext.Current.Request.UserHostAddress;
        bool isIntranetUser = clientIP.StartsWith("192.") || clientIP.StartsWith("172.") || clientIP.StartsWith("10.") || HttpContext.Current.Request.IsLocal;
        if (!isIntranetUser)
            Cont = "1";

        DataTable dtPremises = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        //  string MS_LoginName = HttpContext.Current.Session["MS_LoginName"].ToString();
        string str = "Sp_BindMenu " + MS_ParentID + ",'" + MS_LoginName + "','GIMS'," + Cont + "";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass user = new CommonClass();
            user.ID = dtrow["ID"].ToString();
            user.Menu_Name = dtrow["Menu_Name"].ToString();
            user.Parent_Id = dtrow["ID"].ToString();
            user.URL = dtrow["URL"].ToString();
            user.Tooltip = dtrow["Tooltip"].ToString();
            user.ProdEntry = dtrow["ProdEntry"].ToString();
            details.Add(user);
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] Master_fillSubParentChild(string MS_ParentID, string MS_LoginName)
    {
        string Cont = "0";
        //var URL = HttpContext.Current.Request.Url.Authority.ToString();
        string URL = ConfigurationManager.AppSettings["portno"].ToString();
        if (URL == "180.151.12.214:89")
            Cont = "1";


        var clientIP = System.Web.HttpContext.Current.Request.UserHostAddress;
        bool isIntranetUser = clientIP.StartsWith("192.") || clientIP.StartsWith("172.") || clientIP.StartsWith("10.") || HttpContext.Current.Request.IsLocal;
        if (!isIntranetUser)
            Cont = "1";

        DataTable dtPremises = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        //string MS_LoginName = HttpContext.Current.Session["MS_LoginName"].ToString();
        string str = "Sp_BindMenuSubParentChild " + MS_ParentID + ",'" + MS_LoginName + "','GIMS'," + Cont + "";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        DataView Dv = dt.DefaultView;
        Dv.RowFilter = "Groupingvalue='Order'";
        int countOrder = Dv.Count;

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass user = new CommonClass();
            user.ID = dtrow["ID"].ToString();
            user.Menu_Name = dtrow["Menu_Name"].ToString();
            user.Parent_Id = dtrow["ID"].ToString();
            user.URL = dtrow["URL"].ToString();
            user.Tooltip = dtrow["Tooltip"].ToString();
            user.Groupingvalue = dtrow["Groupingvalue"].ToString();
            user.CountRow = dt.Rows.Count.ToString();
            user.ProdEntry = dtrow["ProdEntry"].ToString();
            details.Add(user);
        }
        return details.ToArray();
    }

    //[WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    //public static string Round(decimal Value, int Round)
    //{
    //    string str = " Select round(" + Value + "," + Round + ")";
    //    str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
    //    return str.ToString();
    //}


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] EMBfillSubParentChildParent(string MS_ParentID, string MS_LoginName)
    {
        DataTable dtPremises = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        //string MS_LoginName = HttpContext.Current.Session["MS_LoginName"].ToString();
        string str = "Sp_BindMenu " + MS_ParentID + ",'" + MS_LoginName + "','GIMS'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass user = new CommonClass();
            user.ID = dtrow["ID"].ToString();
            user.Menu_Name = dtrow["Menu_Name"].ToString();
            user.Parent_Id = dtrow["ID"].ToString();
            user.URL = dtrow["URL"].ToString();
            user.Tooltip = dtrow["Tooltip"].ToString();
            user.CountRow = dt.Rows.Count.ToString();
            user.ProdEntry = dtrow["ProdEntry"].ToString();
            details.Add(user);
        }
        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] Master_fillSubParentChildParent(string MS_ParentID, string MS_LoginName)
    {

        DataTable dtPremises = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        string str = "Sp_BindMenuEmbroidery " + MS_ParentID + ",'" + MS_LoginName + "','GIMS'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass user = new CommonClass();
            user.ID = dtrow["ID"].ToString();
            user.Menu_Name = dtrow["Menu_Name"].ToString();
            user.Parent_Id = dtrow["ID"].ToString();
            user.URL = dtrow["URL"].ToString();
            user.Tooltip = dtrow["Tooltip"].ToString();
            user.Groupingvalue = dtrow["Groupingvalue"].ToString();
            user.CountRow = dt.Rows.Count.ToString();
            user.ProdEntry = dtrow["ProdEntry"].ToString();
            details.Add(user);
        }
        return details.ToArray();
    }
    #endregion
    #region  "Bind" "Premises"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] Master_FillPREMISES(string Cs_premisesid)
    {
        //UserGroupPremises = Session["UserGroupPremises"].ToString();
        UserGroupPremises = HttpContext.Current.Session["UserGroupPremises"].ToString();
        DataTable dtPremises = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        string strget = String.Empty;
        if (UserGroupPremises != null && UserGroupPremises != "")
            strget = "select id,PREMISES , CompCode from PREMISES (nolock)  where SHOWINLOGIN ='1'  and id in (" + UserGroupPremises + ") order by [select] desc";
        // else
        //   strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'   order by [select] desc";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass user = new CommonClass();
            user.ID = dtrow["id"].ToString();
            user.value = dtrow["PREMISES"].ToString();
            user.CompCode = dtrow["CompCode"].ToString();
            details.Add(user);
        }
        return details.ToArray();
    }
    #endregion
    #region "Log" "Out"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string logOut()
    {


        string MachinName = HttpContext.Current.Request.UserHostAddress; //System.Net.Dns.GetHostEntry(HttpContext.Current.Request.UserHostAddress).HostName.Replace(".richagroup.com", "");
        string IP = HttpContext.Current.Request.UserHostAddress;
        string COMP_USER = HttpContext.Current.Request.UserHostAddress;
        string str = " update USER_COUNTER_SESSION set  STATUS =0,Logout_DTTM=getdate() ";
        str += "where COMP_IP = '" + IP + "' and COMP_NAME ='" + MachinName + "' and [App_Name] = 'GIMS-ONLINE' ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        str = "  insert into [USER_COUNTER_LOG](App_Name,App_id,[login],Comp_Name,Comp_IP,Comp_User,DTTM,Status) ";
        str += " values('GIMS-ONLINE',-1,'" + HttpContext.Current.Session["LoginName"] + "','" + MachinName + "','"
            + IP + "','" + COMP_USER + "',getdate(),'LOGOUT') ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        str = " update User_right Set Logged_Dt=GETDATE(),LoggedIn = 'N'  where [LOGIN] ='" + HttpContext.Current.Session["LoginName"] + "' ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


        if (HttpContext.Current.Session["UID"] != null)
            HttpContext.Current.Session["UID"] = null;
        if (HttpContext.Current.Session["LoginName"] != null)
            HttpContext.Current.Session["LoginName"] = null;
        if (HttpContext.Current.Session["UserProfile"] != null)
            HttpContext.Current.Session["UserProfile"] = null;
        if (HttpContext.Current.Session["CookieConnection"] != null)
            HttpContext.Current.Session["CookieConnection"] = null;
        if (HttpContext.Current.Session["CompanyName"] != null)
            HttpContext.Current.Session["CompanyName"] = null;
        if (HttpContext.Current.Session["CompanyUnit"] != null)
            HttpContext.Current.Session["CompanyUnit"] = null;

        HttpContext.Current.Session.Abandon();
        //string defaultPort = ConfigurationManager.AppSettings["portno"].ToString();
        string defaultPort = "/LoginNew.aspx";
        //HttpContext.Current.Response.Redirect("http://" + defaultPort + "/Default.aspx");

        return defaultPort.ToString();
    }
    #endregion
    #region "Festival" "Session Out"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string FestivalSessionRemove()
    {
        string Check = string.Empty;
        if (HttpContext.Current.Session["Festival"] != null)
        {
            HttpContext.Current.Session["Festival"] = null;
            Check = "0";
        }
        return Check;
    }
    #endregion
    #region "Session"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static void SessionCompcode(string SessionCompcode, string SessionCompcodetext, string jSessionPremisesId, string UserProfile)
    {

        DataTable dtcomp = GetCompCode_PremisesID(jSessionPremisesId);
        HttpContext.Current.Session["CookieConnection"] = dtcomp.Rows[0]["Compcode"].ToString();
        HttpContext.Current.Session["CompanyName"] = dtcomp.Rows[0]["CompanyName"].ToString();
        HttpContext.Current.Session["CompanyID"] = dtcomp.Rows[0]["CompanyID"].ToString();
        HttpContext.Current.Session["CompanyUnit"] = dtcomp.Rows[0]["Premises"].ToString();
        HttpContext.Current.Session["PrmisesID"] = dtcomp.Rows[0]["PrmisesID"].ToString();
        HttpContext.Current.Session["UserProfile"] = UserProfile;

    }
    #endregion
    #region "Check" "Session"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CountSession(string UID, string MS_LoginName, string UserProfile, string mFlag, string PremisesR, string CookieConnection
        , string CompanyName, string CompanyID, string CompanyUnit, string PrmisesID, string UserGroupPremises)
    {
        string retVal = "1";

        string str1 = "Select ISNULL(Emerg_lock,0) from User_right where Id=" + UID + " and ISNULL(Emerg_lock,0)=1";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str1).Tables[0];

        if (dt.Rows.Count > 0)
        {
            retVal = "0";
            return retVal + '$' + HttpContext.Current.Session["PrmisesID"] + '$' + HttpContext.Current.Session["LoginName"];
        }

        UserGroupPremises = UserGroupPremises.Replace("~", "'");

        if (HttpContext.Current.Session["LoginName"] == null)
        {
            retVal = "0";
        }
        else if (HttpContext.Current.Session["LoginName"].ToString() == "" || HttpContext.Current.Session["LoginName"] == null || HttpContext.Current.Session["CookieConnection"] == null || HttpContext.Current.Session["CookieConnection"].ToString() == "")
        {
            retVal = "0";
        }
        else if (HttpContext.Current.Session.Count == 0)
        {
            retVal = "0";
        }

        else if (HttpContext.Current.Session.Count > 0)
        {
            retVal = "1";
        }
        if (retVal == "0")
        {
            string str = "insert into Ol_Session_log(UserName,DTTM) values('" + MS_LoginName + "',getdate())";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            retVal = "1";
            HttpContext.Current.Session["UID"] = UID;
            HttpContext.Current.Session["LoginName"] = MS_LoginName;
            HttpContext.Current.Session["mFlag"] = mFlag;
            HttpContext.Current.Session["PremisesR"] = PremisesR;
            HttpContext.Current.Session["UserGroupPremises"] = UserGroupPremises;
            HttpContext.Current.Session["CookieConnection"] = CookieConnection;
            HttpContext.Current.Session["CompanyName"] = CompanyName;
            HttpContext.Current.Session["CompanyID"] = CompanyID;
            HttpContext.Current.Session["CompanyUnit"] = CompanyUnit;
            HttpContext.Current.Session["PrmisesID"] = PrmisesID;
            HttpContext.Current.Session["UserProfile"] = UserProfile;
        }
        return retVal + '$' + HttpContext.Current.Session["PrmisesID"] + '$' + HttpContext.Current.Session["LoginName"];
    }

    public static DataTable GetCompCode_PremisesID(string premisesid)
    {
        string strget = "select P.id PrmisesID,P.PREMISES, P.CompCode ,C.COMPANY CompanyName, C.id CompanyID,c.UnitId CompanyUnit from PREMISES P Left Join company C On  p.companyid=C.id where P.SHOWINLOGIN ='1' and P.id='" + premisesid + "'";
        //string strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and id='" + premisesid + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt;
    }
    #endregion
    #region "Forget" "Password"
    [WebMethod]
    public static string ForgetPassword(string Pass, string OldPwd)
    {
        Globle a = new Globle();
        string ret = string.Empty;
        DataTable dtPremises = new DataTable();
        string LoginName = HttpContext.Current.Session["LoginName"].ToString();
        string str = "select id,[LOGIN] from USER_RIGHT where [LOGIN] = '" + HttpContext.Current.Session["LoginName"].ToString() + "' and PASSWORD='" + OldPwd + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            string GetUserid = dt.Rows[0]["id"].ToString();
            if (LoginName == "AJAYGUPTA")
            {
                Pass = a.Encrypt(Pass);
            }

            string strupdate = "update USER_RIGHT set PASSWORD='" + Pass + "',PRDATE=Convert(varchar,getdate(),106) where id=" + GetUserid + " and PASSWORD='" + OldPwd + "'";
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strupdate).ToString();
        }
        else
        {
            ret = "0";
        }
        return ret.ToString();

    }
    #endregion
    #region "All" "Class"
    public class CommonClass
    {
        public string ID { get; set; }
        public string value { get; set; }
        public string Menu_Name { get; set; }
        public string Parent_Id { get; set; }
        public string URL { get; set; }
        public string Accessory { get; set; }
        public string LocalImp { get; set; }
        public string Seq { get; set; }
        public string ParentSeq { get; set; }
        public string Show { get; set; }
        public string Tooltip { get; set; }
        public string View_MenuName { get; set; }
        public string width { get; set; }
        public string CompCode { get; set; }
        public string Groupingvalue { get; set; }
        public string CountRow { get; set; }
        public string ProdEntry { get; set; }
    }
    #endregion
    #region Bind StyelGrid
    [WebMethod]
    public static List<Dictionary<string, object>> GridStyle(string StyleID, string CustomStyle, string Fabric, string UserId)
    {
        UserId = HttpContext.Current.Session["UID"].ToString();

        DataTable dt = new DataTable();
        string str = "sp_SelectOnStyleEntering '" + StyleID + "',0,'" + Fabric + "','" + UserId + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (CustomStyle != "")
        {
            DataView dv = new DataView();
            string Condition = "STYLENO like '" + CustomStyle.Trim() + "%'";

            if (CustomStyle != "")
            {
                dv = dt.DefaultView;
                dv.RowFilter = Condition;
                dt = dv.ToTable();
            }
        }

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }
        return rows;
    }
    #endregion
    #region "Save Default Style"
    [WebMethod]
    public static string SaveDefaultStyle(string Styles, string Key_Numbers, string MasterLoginName)
    {
        Globle a = new Globle();
        string ret = string.Empty;
        DataTable dtPremises = new DataTable();
      //  string LoginName = HttpContext.Current.Session["LoginName"].ToString();
        string strupdate = "update USER_RIGHT set DefaultKeyNo='" + Key_Numbers + "' where [User]='" + MasterLoginName + "'";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strupdate).ToString();

        return ret.ToString();

    }
    #endregion

    #region "Notification Style"
    [WebMethod]
    public static string NotificationStyle(string Styles, string Key_Number)
    {
        Globle a = new Globle();
        string ret = string.Empty;
        DataTable dtPremises = new DataTable();
        string LoginName = HttpContext.Current.Session["LoginName"].ToString();
        string strupdate = "update EXPORT_ORDER set Notification=1 where KEY_NUMBER in (Select Item from dbo.split('" + Key_Number + "',',')) ";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strupdate).ToString();

        return ret.ToString();

    }
    #endregion


    #region "SetReportHtmlInSession"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static void SessionHtmlReport(string htmlContent)
    {
        HttpContext.Current.Session["htmlContent"] = htmlContent;
    }
    #endregion

}