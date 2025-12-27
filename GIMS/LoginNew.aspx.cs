using DataAccess;
using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LoginNew_Form_T : System.Web.UI.Page
{
    [DllImport("Iphlpapi.dll")]
    private static extern int SendARP(Int32 dest, Int32 host, ref Int64 mac, ref Int32 length);
    [DllImport("Ws2_32.dll")]
    private static extern Int32 inet_addr(string ip);

    string IP = "";
    private static string Premises_Id = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        //if (ConfigurationManager.AppSettings["EnableRedirect"].ToString() == "1")
        //    Response.Redirect("http://192.168.10.5:89");


            //var t = DateTime.Now.ToString("MMM dd yyyy 00:00:00");

            //string strget = "SELECT USER_RIGHT.*,ol_tblmainmenu.URL FROM [USER_RIGHT] Left Join ol_tblmainmenu On USER_RIGHT.TNADefaultPageID = ol_tblmainmenu.ID  where LOGIN='AJAYGUPTA'   and isnull([USER_STATUS],0) =0 and isnull(UserGroupPremises,'') <> '' ";

            //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];

            //Globle dr = new Globle();
            //dr.Decrypt(dt.Rows[0]["Password"].ToString());

            //CommanClass cc = new CommanClass();        
            //cc.AccountLockMail("dagarwal", "", "");

            //Globle a = new Globle();
            //DataTable dt = new DataTable();
            //string str = " Select * from Pads..Users";
            //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            //foreach (DataRow dr in dt.Rows)
            //{
            //    str = " update  Pads..Users Set PASSWORD='" + a.Encrypt(dr["NPASS"].ToString()) + "' where USER_NAME ='" + dr["USER_NAME"].ToString() + "'";
            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);          
            //}

            //str = " Select * from PADS_CONT_192_NEW..Users";
            //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            //foreach (DataRow dr in dt.Rows)
            //{
            //    str = " update  PADS_CONT_192_NEW..Users Set PASSWORD='" + a.Encrypt(dr["NPASS"].ToString()) + "' where USER_NAME ='" + dr["USER_NAME"].ToString() + "'";
            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            //}

            //str = " Select * from PADS_CONT_225..Users";
            //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            //foreach (DataRow dr in dt.Rows)
            //{
            //    str = " update  PADS_CONT_225..Users Set PASSWORD='" + a.Encrypt(dr["NPASS"].ToString()) + "' where USER_NAME ='" + dr["USER_NAME"].ToString() + "'";
            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            //}

            //str = " Select * from PADS_CONT_236_PF..Users";
            //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            //foreach (DataRow dr in dt.Rows)
            //{
            //    str = " update  PADS_CONT_236_PF..Users Set PASSWORD='" + a.Encrypt(dr["NPASS"].ToString()) + "' where USER_NAME ='" + dr["USER_NAME"].ToString() + "'";
            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            //}

            //str = " Select * from Pads_Cont_389..Users";
            //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            //foreach (DataRow dr in dt.Rows)
            //{
            //    str = " update  Pads_Cont_389..Users Set PASSWORD='" + a.Encrypt(dr["NPASS"].ToString()) + "' where USER_NAME ='" + dr["USER_NAME"].ToString() + "'";
            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            //}

            //str = " Select * from PADS_CONT_MANESOR..Users";
            //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            //foreach (DataRow dr in dt.Rows)
            //{
            //    str = " update  PADS_CONT_MANESOR..Users Set PASSWORD='" + a.Encrypt(dr["NPASS"].ToString()) + "' where USER_NAME ='" + dr["USER_NAME"].ToString() + "'";
            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            //}

            //str = " Select * from PADS_CONT_RC2..Users";
            //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            //foreach (DataRow dr in dt.Rows)
            //{
            //    str = " update  PADS_CONT_RC2..Users Set PASSWORD='" + a.Encrypt(dr["NPASS"].ToString()) + "' where USER_NAME ='" + dr["USER_NAME"].ToString() + "'";
            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            //}

            //str = " Select * from PADS_CONT_RICHA..Users";
            //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            //foreach (DataRow dr in dt.Rows)
            //{
            //    str = " update  PADS_CONT_RICHA..Users Set PASSWORD='" + a.Encrypt(dr["NPASS"].ToString()) + "' where USER_NAME ='" + dr["USER_NAME"].ToString() + "'";
            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            //}

            //str = " Select * from PADS_RC2..Users";
            //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            //foreach (DataRow dr in dt.Rows)
            //{
            //    str = " update  PADS_RC2..Users Set PASSWORD='" + a.Encrypt(dr["NPASS"].ToString()) + "' where USER_NAME ='" + dr["USER_NAME"].ToString() + "'";
            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            //}


            //str = " Select * from PADS_RC2_TEMP..Users";
            //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            //foreach (DataRow dr in dt.Rows)
            //{
            //    str = " update  PADS_RC2_TEMP..Users Set PASSWORD='" + a.Encrypt(dr["NPASS"].ToString()) + "' where USER_NAME ='" + dr["USER_NAME"].ToString() + "'";
            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            //}


            //str = " Select * from PADS_RICHA..Users";
            //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            //foreach (DataRow dr in dt.Rows)
            //{
            //    str = " update  PADS_RICHA..Users Set PASSWORD='" + a.Encrypt(dr["NPASS"].ToString()) + "' where USER_NAME ='" + dr["USER_NAME"].ToString() + "'";
            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            //}


            //str = " Select * from PADS_RICHA_1510..Users";
            //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            //foreach (DataRow dr in dt.Rows)
            //{
            //    str = " update  PADS_RICHA_1510..Users Set PASSWORD='" + a.Encrypt(dr["NPASS"].ToString()) + "' where USER_NAME ='" + dr["USER_NAME"].ToString() + "'";
            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            //}

            //str = " Select * from PADS_RICHA_BACKUP..Users";
            //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            //foreach (DataRow dr in dt.Rows)
            //{
            //    str = " update  PADS_RICHA_BACKUP..Users Set PASSWORD='" + a.Encrypt(dr["NPASS"].ToString()) + "' where USER_NAME ='" + dr["USER_NAME"].ToString() + "'";
            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            //}

            //str = " Select * from PADS_RINT..Users";
            //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            //foreach (DataRow dr in dt.Rows)
            //{
            //    str = " update  PADS_RINT..Users Set PASSWORD='" + a.Encrypt(dr["NPASS"].ToString()) + "' where USER_NAME ='" + dr["USER_NAME"].ToString() + "'";
            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            //}

            //if (Session["LoginName"] != null && !IsPostBack)
            //{
            //    string MachinName = System.Net.Dns.GetHostEntry(HttpContext.Current.Request.UserHostAddress).HostName.Replace(".richagroup.com", "");
            //    string IP = HttpContext.Current.Request.UserHostAddress;
            //    string COMP_USER = System.Environment.MachineName;
            //    string str = " update USER_COUNTER_SESSION set  STATUS =0,Logout_DTTM=getdate() ";
            //    str += "where COMP_IP = '" + IP + "' and COMP_NAME ='" + MachinName + "' and [App_Name] = 'GIMS-ONLINE' ";
            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

            //    str = "  insert into [USER_COUNTER_LOG](App_Name,App_id,[login],Comp_Name,Comp_IP,Comp_User,DTTM,Status) ";
            //    str += " values('GIMS-ONLINE',-1,'" + Session["LoginName"] + "','" + MachinName + "','"
            //        + HttpContext.Current.Request.UserHostAddress + "','" + COMP_USER + "',getdate(),'LOGOUT') ";
            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

            //    Session.Abandon();
            //}

        string ipaddress;
        ipaddress = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
        if (ipaddress == "" || ipaddress == null)
        {
            ipaddress = Request.ServerVariables["REMOTE_ADDR"];
            if (ipaddress == "192.168.41.43")
            {
                // Response.Redirect("Default4.aspx");
            }
        }

        if (Request.QueryString["Type"] != null)
        {
            Premises_Id = "9";
            TraceIPAddress("192.168.11.11");
        }
        //ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + Request.QueryString["Type"] + "','" + Request.QueryString["Type"] + "');", true);

        if (!IsPostBack)
        {
            Session["ApprovalType"] = null;
            #region check Local system is configure in server
            TraceIPAddress("");
            #endregion
        }

        //if (Session["LoginName"] != null)
        //{
        //    string defaultPort = ConfigurationManager.AppSettings["portno"].ToString();

        //    // Session.Abandon();
        //    if (Session["CompanyName"] == null)
        //    {
        //        string AppPort = ConfigurationManager.AppSettings["AppPort"].ToString();
        //        Session["RedirectURL"] = AppPort + Request.RawUrl.ToString();
        //        Response.Redirect("/LoginNew.aspx");
        //    }
        //    //Response.Redirect("http://" + defaultPort + "/Default.aspx");
        //}

        var UrlAuthority = Request.Url.AbsoluteUri;

        var RedirectURL = UrlAuthority;
        if (Session["RedirectURL"] != null)
        {

            RedirectURL = Session["RedirectURL"].ToString();
            // Session.Abandon();
            // Session["RedirectURL"] = RedirectURL;
        }

        

        if (UrlAuthority.Contains("180.151") && RedirectURL.Contains("raghav@richagroup.com"))
        {
            Premises_Id = "9";
            CheckAndFiLL(Convert.ToInt16(5));
        }

    }

    private static IEnumerable<HttpStatusCode> onlineStatusCodes = new[]
    {
        HttpStatusCode.Accepted,
        HttpStatusCode.Found,
        HttpStatusCode.OK,
        // add more codes as needed
    };

    private static bool IsSiteOnline(string url, int timeout)
    {
        try
        {
            HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
            {
                if (request != null)
                {
                    // request.Method = "HEAD"; // get headers only
                    request.Timeout = timeout;
                    using (var response = request.GetResponse() as HttpWebResponse)
                    {
                        return response != null && onlineStatusCodes.Contains(response.StatusCode);
                    }
                }
            }
            return false;
        }
        catch { return false; }
    }


    #region Bind:Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static C_Premises[] BindPremise(string Username)
    {
        DataTable dtt = GetPremisesByUser(Username);
        List<C_Premises> details = new List<C_Premises>();
        foreach (DataRow dtrow in dtt.Rows)
        {
            C_Premises user = new C_Premises();
            user.Comp_Code = dtrow["Id"].ToString();
            user.Premises = dtrow["Premises"].ToString();
            user.LastActive = dtrow["LastActive"].ToString();
            details.Add(user);
        }
        return details.ToArray();
    }
    public class C_Premises
    {
        public string LastActive { get; set; }
        public string Comp_Code { get; set; }
        public string Premises { get; set; }
    }
    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string Btn_UpdateProfile(string Username, string MobileNo)
    {

        string str = " update USER_RIGHT Set  ContactNo = " + MobileNo + " ";
        str += " where  ( ";
        str += " 		(LOGIN='" + Username + "' and isnull(LoginWith_UserName,0) = 1 )  ";
        str += " 		or  ([Mail1]='" + Username + "' and isnull(LoginWith_MailID,0) = 1 ) ";
        str += " 		or  (PayCode ='" + Username + "' and isnull(LoginWith_PayCode,0) = 1 )  ";
        str += " 	) ";
        //where [LOGIN] = '" + Username + "' or ([Mail1] = '" + Username + "' and [Mail1] != '' ) ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return "";
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string Btn_Login(string Username, string PremisesId, string Password)
    {
        Globle a = new Globle();

        string CheckLogin = "";

        string str = " update User_right Set LoggedIn ='N' where [login] in (Select [LOGIN] from User_right_Session where DATEDIFF(MINUTE, Logged_Dt, GetDate()) > 1 ) ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        DataTable dt = GetActualData(Username, Password);
        if (dt.Rows.Count > 0 && Password != "")
        {
            if (dt.Rows[0]["PRDATE"] == null)
            {
                CheckLogin = "2";
                return CheckLogin;
            }

            if (dt.Rows[0]["LoggedIn"].ToString().ToUpper() == "Y" && dt.Rows[0]["LoginCheck"].ToString().ToUpper() == "1")
            {
                CheckLogin = "3";
                return CheckLogin;
            }

            str = " update USER_RIGHT Set  LastLogin_Premises = " + PremisesId + ",LoggedIn='Y' ";
            str += " where  ( ";
            str += " 		(LOGIN='" + Username + "' and isnull(LoginWith_UserName,0) = 1 )  ";
            str += " 		or  ([Mail1]='" + Username + "' and isnull(LoginWith_MailID,0) = 1 ) ";
            str += " 		or  (PayCode ='" + Username + "' and isnull(LoginWith_PayCode,0) = 1 )  ";
            str += " 	) ";
            //where [LOGIN] = '" + Username + "' or ([Mail1] = '" + Username + "' or isnull([Mail1],'') <> '')  ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();


            HttpContext.Current.Session["UID"] = dt.Rows[0]["id"].ToString();
            HttpContext.Current.Session["LoginName"] = dt.Rows[0]["LOGIN"].ToString();
            HttpContext.Current.Session["UserProfile"] = dt.Rows[0]["profile"].ToString();
            HttpContext.Current.Session["mFlag"] = dt.Rows[0]["mFlag"].ToString();
            HttpContext.Current.Session["PremisesR"] = dt.Rows[0]["PremisesR"].ToString();
            HttpContext.Current.Session["UserGroupPremises"] = dt.Rows[0]["UserGroupPremises"].ToString();
            DataTable dtcomp = GetCompCode_PremisesID(PremisesId);
            HttpContext.Current.Session["CookieConnection"] = dtcomp.Rows[0]["CompCode"].ToString().Trim();
            HttpContext.Current.Session["CompanyName"] = dtcomp.Rows[0]["CompanyName"];
            HttpContext.Current.Session["CompanyID"] = dtcomp.Rows[0]["CompanyID"];
            HttpContext.Current.Session["CompanyUnit"] = dtcomp.Rows[0]["PREMISES"];
            HttpContext.Current.Session["PrmisesID"] = dtcomp.Rows[0]["PrmisesID"];
            HttpContext.Current.Session["Festival"] = "0";//1";

            //window.location.href = 'DashBoard.aspx';
            //else if (dtCheck == null || dtCheck == "") {
            //    if ($("#txtusername").val() == "AJAYGUPTA") {
            //        window.location.href = 'DashBoard.aspx';
            //    }
            //    else {
            //        window.location.href = 'TandAapproval/buyerwise-performance.aspx?id=1';
            //        // window.location.href = 'TandAapproval/BuyerWise_Performance.aspx?id=3';
            //    }
            //}
            //else if ($("#txtusername").val().toUpperCase() == "AJAYGUPTA") {
            //    window.location.href = 'DashBoard.aspx';
            //}

            if (HttpContext.Current.Session["RedirectURL"] == null)
            {
                if (dt.Rows[0]["LOGIN"].ToString() == "AJAYGUPTA")
                    // CheckLogin = "DashBoard.aspx";
                    CheckLogin = dt.Rows[0]["URL"].ToString();
                else if (dt.Rows[0]["LOGIN"].ToString() == "DEVELOPER" || dt.Rows[0]["LOGIN"].ToString() == "raghav@richagroup.com")
                    CheckLogin = dt.Rows[0]["URL"].ToString();
                else
                    CheckLogin = "http://180.151.12.214:89//LeaveApplication/Leaverequest_popup.aspx";

                //var OnlinePort = ConfigurationManager.AppSettings["OnlinePort"].ToString();
                General objGen = new General();

                if (ConfigurationManager.AppSettings["OnlinePort"].ToString() == "1" && objGen.GetOnline() == 0)
                {
                    CheckLogin = "0";
                    return CheckLogin;
                }

                if (ConfigurationManager.AppSettings["OnlinePort"].ToString() == "1" && objGen.GetOnline() == 1)
                {
                    if (dt.Rows[0]["Online"].ToString() == "1" || dt.Rows[0]["LOGIN"].ToString() == "DEVELOPER" || dt.Rows[0]["LOGIN"].ToString() == "raghav@richagroup.com" || dt.Rows[0]["LOGIN"].ToString() == "RU" || dt.Rows[0]["LOGIN"].ToString() == "AJAYGUPTA")
                    {
                        CheckLogin = "/dashboard/index.aspx";
                    }
                }
                else
                {
                    CheckLogin = dt.Rows[0]["URL"].ToString();
                    ///CheckLogin = "PendingDashboard.aspx";

                    if (dt.Rows[0]["AllowPendingActivity"].ToString() == "1")
                    {
                        CheckLogin = "/PendingDashboard.aspx";
                    }
                }
            }
            else
            {
                CheckLogin = HttpContext.Current.Session["RedirectURL"].ToString();
                HttpContext.Current.Session["RedirectURL"] = null;
            }

            HttpContext.Current.Session["RedirectURL"] = null;
            Premises_Id = PremisesId;

            try
            {
                str = " update USER_RIGHT Set  USER_COUNTER = 0 ";// where [LOGIN] = '" + Username + "' Or ([Mail1] = '" + Username + "' and isnull([Mail1],'') <> '') ";
                str += " where  ( ";
                str += " 		(LOGIN='" + Username + "' and isnull(LoginWith_UserName,0) = 1 )  ";
                str += " 		or  ([Mail1]='" + Username + "' and isnull(LoginWith_MailID,0) = 1 ) ";
                str += " 		or  (PayCode ='" + Username + "' and isnull(LoginWith_PayCode,0) = 1 )  ";
                str += " 	) ";

                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

                string MachinName = "";

                //MachinName = HttpContext.Current.Request.ServerVariables["REMOTE_USER"];
                // MachinName = System.Environment.MachineName;
                //string MachinName = System.Environment.MachineName;
                //MachinName = HttpContext.Current.Request.UserHostName;
                //MachinName = System.Net.Dns.GetHostEntry(HttpContext.Current.Request.UserHostAddress).HostName.Replace(".richagroup.com", ""); // computer_name[0];

                MachinName = "";// System.Net.Dns.GetHostEntry(HttpContext.Current.Request.UserHostAddress).HostName.Replace(".richagroup.com", ""); // computer_name[0];
                string IP = HttpContext.Current.Request.UserHostAddress;
                string COMP_USER = IP;// System.Environment.MachineName;

                //MachinName = "";
                //if (dt.Rows[0]["LOGIN"].ToString() != "DEVELOPER")
                //{

                DataTable dtCheck = new DataTable();
                str = " Select * from [USER_COUNTER_SESSION] where COMP_IP = '" + IP + "' and COMP_NAME ='" + MachinName + "' and [App_Name] = 'GIMS-ONLINE' ";
                dtCheck = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

                string status = "0";

                if (dtCheck.Rows.Count == 0)
                {
                    str = " insert into [USER_COUNTER_SESSION](App_Name,App_ID,COMP_NAME,COMP_IP,COMP_USER,Login_DTTM,Logout_DTTM,STATUS) ";
                    str += " Values('GIMS-ONLINE',-1,'" + MachinName + "','" + IP + "','" + dt.Rows[0]["LOGIN"].ToString() + "',getdate(),null,1)";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
                }
                else
                {
                    str = " update USER_COUNTER_SESSION set  STATUS =1,Login_DTTM=getdate(),Logout_DTTM=null ";
                    str += "where COMP_IP = '" + IP + "' and COMP_NAME ='" + MachinName + "' and [App_Name] = 'GIMS-ONLINE' ";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

                    status = dtCheck.Rows[0]["STATUS"].ToString();
                }

                //if (status == "1")
                //    return "1";

                str = "  insert into [USER_COUNTER_LOG](App_Name,App_id,[login],Comp_Name,Comp_IP,Comp_User,DTTM,Status) ";
                str += " values('GIMS-ONLINE',-1,'" + dt.Rows[0]["LOGIN"].ToString().ToUpper() + "','" + MachinName + "','"
                    + HttpContext.Current.Request.UserHostAddress + "','" + COMP_USER + "',getdate(),'LOGIN') ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

                str = "insert into USER_LOG([LOGIN],[STATUS],COMP_NAME,COMP_IP,DATE_N_TIME,PREMISES,COMPANY,OnlineFlag)";
                str += "values('" + dt.Rows[0]["LOGIN"].ToString().ToUpper() + "','SUCCESSFULLY','" + MachinName + "','" + HttpContext.Current.Request.UserHostAddress + "','" + DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss.fff") + "','" + dtcomp.Rows[0]["PrmisesID"].ToString() + "','" + dtcomp.Rows[0]["CompanyID"].ToString() + "',1)";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
                //}
            }
            catch { }
        }
        else
        {
            CheckLogin = "0";
        }

        return CheckLogin;
    }

    public static DataTable GetActualData(string Username, string Password)
    {
        Globle a = new Globle();
        //DataTable dt = CommonFunction.GetLoginDtls(Username, Username.ToUpper() == "AJAYGUPTA" ? a.Encrypt(Password) : Password);
        DataTable dt = GetLoginDtls(Username, Username.ToUpper() == "AJAYGUPTA" ? a.Encrypt(Password) : Password);

        return dt;
    }

    public static DataTable GetLoginDtls(string loginname, string password)
    {
        //string strget = "SELECT USER_RIGHT.*,ol_tblmainmenu.URL FROM [USER_RIGHT] Left Join ol_tblmainmenu On USER_RIGHT.TNADefaultPageID = ol_tblmainmenu.ID  where ( [Mail1] = '" + loginname + "' Or LOGIN='" + loginname
        //    + "') and PASSWORD='" + password + "'  and isnull([USER_STATUS],0) =0 and isnull(UserGroupPremises,'') <> '' ";

        string strget = " SELECT USER_RIGHT.*,ol_tblmainmenu.URL  ";
        strget += " FROM [USER_RIGHT]  ";
        strget += " 	Left Join ol_tblmainmenu On USER_RIGHT.TNADefaultPageID = ol_tblmainmenu.ID   ";
        strget += " where  ( ";
        strget += " 		(LOGIN='" + loginname + "' and isnull(LoginWith_UserName,0) = 1 )  ";
        strget += " 		or  ([Mail1]='" + loginname + "' and isnull(LoginWith_MailID,0) = 1 ) ";
        strget += " 		or  (PayCode ='" + loginname + "' and isnull(LoginWith_PayCode,0) = 1 )  ";
        strget += " 	) ";
        strget += " and PASSWORD='" + password + "'  and isnull([USER_STATUS],0) =0 and isnull(UserGroupPremises,'') <> '' ";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt;
    }

    public static DataTable GetPremisesByUser(string username)
    {
        DataTable dtPremises = null;
        string str = "SP_OLGetPremisesbyUser '" + username + "'";
        dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dtPremises;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetCompany_Permisses(string UserID)
    {
        DataTable dt = new DataTable();
        string RetVal = "", StrSelect = "", OldPwd = "", REPassword = "0";

        try
        {
            StrSelect = "select case when (GETDATE() > DATEADD(d,15,PRDATE) OR PRDATE is null) and isnull(Exclude_Lock,0) = 0 then 1 else 0 end REPassword, case when isnull(Exclude_Lock,0) = 0 then isnull(user_lock,0) else 0 end as user_lock,isnull(def_company,'0') as def_company,isnull(def_premises,'0') as def_premises ,isnull(Password,'') Pwd ";
            StrSelect += " , case when isnull(Exclude_Lock,0) <> 1 and GETDATE() > (Select  DATEADD(d,15,Max(Date_N_Time)) As Date_N_Time FROM USER_LOG where USER_LOG.[Login]= user_right.[Login] ) then 1 else 0 end ChkPassword ";
            StrSelect += " ,isnull(USER_STATUS,0) USER_STATUS from user_right ";//	where  login= '" + UserID + "' Or [Mail1] = '" + UserID + "'  ";
            StrSelect += " where  ( ";
            StrSelect += " 		(LOGIN='" + UserID + "' and isnull(LoginWith_UserName,0) = 1 )  ";
            StrSelect += " 		or  ([Mail1]='" + UserID + "' and isnull(LoginWith_MailID,0) = 1 ) ";
            StrSelect += " 		or  (PayCode ='" + UserID + "' and isnull(LoginWith_PayCode,0) = 1 )  ";
            StrSelect += " 	) ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception)
        {
        }

        if (dt.Rows.Count > 0)
        {
            RetVal = dt.Rows[0]["user_lock"].ToString();
            OldPwd = dt.Rows[0]["Pwd"].ToString();
            if (dt.Rows[0]["ChkPassword"].ToString() == "1")
                REPassword = "1";
            else
                REPassword = dt.Rows[0]["REPassword"].ToString();

            if (RetVal == "1")
            {

                //CommanClass cc = new CommanClass();
                //cc.AccountLockMail(UserID, "", "");
            }

            if (dt.Rows[0]["USER_STATUS"].ToString() == "1")
                RetVal = "L";

        }
        else
        {
            RetVal = "??";
        }

        return RetVal + "#" + OldPwd + "#" + REPassword;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static int GetDefaultpagePermission(string LoginName, string Pwd)
    {
        DataTable dt = new DataTable();
        Globle a = new Globle();
        string str = string.Empty;
        // str = "select * from TBL_USER_Permissions_New TU inner join USER_RIGHT U on TU.LOGIN_NAME=[LOGIN] and U.TNADefaultPageID=TU.MenuID where LOGIN_NAME='" + LoginName + "'";
        //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        dt = GetActualData(LoginName, Pwd);

        int Retval = 1;

        if (dt.Rows.Count > 0)
        {
            if (dt.Rows[0]["ContactNo"].ToString() == "")
                Retval = 5;
            else
                Retval = 1;
        }
        else if (dt.Rows.Count == 0)
        {
            //  string[] computer_name = System.Net.Dns.GetHostEntry(System.Web.HttpContext.Current.Request.ServerVariables["remote_addr"]).HostName.Split(new Char[] { '.' });
            // string MachinName = computer_name[0];
            string MachinName = HttpContext.Current.Request.UserHostAddress;// System.Net.Dns.GetHostEntry(HttpContext.Current.Request.UserHostAddress).HostName.Replace(".richagroup.com", ""); // computer_name[0];

            str = "sp_UserLockLog '" + LoginName + "','" + MachinName + "','" + HttpContext.Current.Request.UserHostAddress + "'";
            str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            if (str == "1")
            {
                CommanClass cc = new CommanClass();
                cc.AccountLockMail(LoginName, "", "");
            }
            Retval = 0;
        }
        return Retval;
    }

    public static DataTable GetCompCode_PremisesID(string premisesid)
    {
        string strget = "select P.id PrmisesID,P.PREMISES, P.CompCode ,C.COMPANY CompanyName, C.id CompanyID,c.UnitId CompanyUnit from PREMISES P Left Join company C On  p.companyid=C.id where P.SHOWINLOGIN ='1' and P.id='" + premisesid + "'";
        //string strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and id='" + premisesid + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static C_CompanyByPremises[] GetCompanyByPremisesId(string premisesId)
    {
        DataTable dtComapny = null;
        string str = "Select id CompanyId,COMPANY CompanyName from Company where id=(Select companyid from PREMISES where id=" + premisesId + ")";

        dtComapny = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        List<C_CompanyByPremises> details = new List<C_CompanyByPremises>();
        foreach (DataRow dtrow in dtComapny.Rows)
        {
            C_CompanyByPremises user = new C_CompanyByPremises();
            user.CompanyId = dtrow["CompanyId"].ToString();
            user.CompanyName = dtrow["CompanyName"].ToString();
            details.Add(user);
        }
        return details.ToArray();
    }
    public class C_CompanyByPremises
    {
        public string CompanyId { get; set; }
        public string CompanyName { get; set; }
    }



    #region Tracing Local system IP is configure
    public void TraceIPAddress(string IPN)
    {
        try
        {
            GetComputer_LanIP();
            if (IPN != "")
                IP = IPN;
            string UserName = Environment.UserName;
            string StrIP = "select * from  OL_IP_AddressTracer where IP_Address='" + IP + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrIP).Tables[0];

            if (dt.Rows.Count > 0)
            {
                CheckAndFiLL(Convert.ToInt16(dt.Rows[0]["Id"]));
            }

        }
        catch
        {

        }
    }

    #endregion
    private void GetComputer_LanIP()
    {

        string userip = Request.UserHostAddress;
        Session["CurrentIP"] = Request.UserHostAddress;
        string strClientIP = Request.UserHostAddress.ToString().Trim();
        Int32 ldest = inet_addr(strClientIP);
        Int32 lhost = inet_addr("");
        Int64 macinfo = new Int64();
        Int32 len = 6;
        int res = SendARP(ldest, 0, ref macinfo, ref len);
        string mac_src = macinfo.ToString("X");
        if (mac_src == "0")
        {
            if (userip == "127.0.0.1")
                Response.Write("visited Localhost!");
            else
                Response.Write("the IP from" + userip + "" + "<br>");
            return;
        }

        while (mac_src.Length < 12)
        {
            mac_src = mac_src.Insert(0, "0");
        }

        string mac_dest = "";

        for (int i = 0; i < 11; i++)
        {
            if (0 == (i % 2))
            {
                if (i == 10)
                {
                    mac_dest = mac_dest.Insert(0, mac_src.Substring(i, 2));
                }
                else
                {
                    mac_dest = "-" + mac_dest.Insert(0, mac_src.Substring(i, 2));
                }
            }
        }
        Session["IPAddress"] = mac_dest;
        IP = mac_dest;

    }

    #region Check User on depend on IP So auto login on main form
    public void CheckAndFiLL(int IPAddressID)
    {
        try
        {
            String UserName = "", Passwd = "";

            string StrIP = "select * from  user_right where isnull(IP_ID,0)=isnull('" + IPAddressID + "',0)";
            DataTable dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StrIP).Tables[0];
            if (dtt.Rows.Count > 0)
            {
                UserName = dtt.Rows[0]["LOGIN"].ToString();
                Passwd = dtt.Rows[0]["PASSWORD"].ToString();

                DataTable dt = GetLoginDtls(UserName, Passwd);
                if (dt.Rows.Count > 0)
                {
                    HttpContext.Current.Session["UID"] = dt.Rows[0]["id"].ToString();
                    HttpContext.Current.Session["LoginName"] = dt.Rows[0]["LOGIN"].ToString();
                    HttpContext.Current.Session["UserProfile"] = dt.Rows[0]["profile"].ToString();
                    HttpContext.Current.Session["mFlag"] = dt.Rows[0]["mFlag"].ToString();
                    HttpContext.Current.Session["PremisesR"] = dt.Rows[0]["PremisesR"].ToString();
                    HttpContext.Current.Session["UserGroupPremises"] = dt.Rows[0]["UserGroupPremises"].ToString();
                    DataTable dtcomp = GetCompCode_PremisesID(Premises_Id);
                    HttpContext.Current.Session["CookieConnection"] = dtcomp.Rows[0]["CompCode"];
                    HttpContext.Current.Session["CompanyName"] = dtcomp.Rows[0]["CompanyName"];
                    HttpContext.Current.Session["CompanyID"] = dtcomp.Rows[0]["CompanyID"];
                    HttpContext.Current.Session["CompanyUnit"] = dtcomp.Rows[0]["PREMISES"];
                    HttpContext.Current.Session["PrmisesID"] = dtcomp.Rows[0]["PrmisesID"];

                    //if (dt.Rows[0]["URL"] == DBNull.Value)
                    //    Response.Redirect("TandAapproval/buyerwise-performance.aspx");
                    //else
                    //    Response.Redirect(dt.Rows[0]["URL"].ToString());

                    Response.Redirect(Session["RedirectURL"].ToString());
                }
            }

        }
        catch { }
    }
    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string UpdateDefaultPage(string Compcode, string Login)
    {
        int ret = 0;
        string str = "Update USER_RIGHT set Default_Premise='" + Compcode + "' ";//where  LOGIN='" + Login + "' Or (Mail1 ='" + Login + "' and isnull(Mail1,'') <> '') ";
        str += " where  ( ";
        str += " 		(LOGIN='" + Login + "' and isnull(LoginWith_UserName,0) = 1 )  ";
        str += " 		or  ([Mail1]='" + Login + "' and isnull(LoginWith_MailID,0) = 1 ) ";
        str += " 		or  (PayCode ='" + Login + "' and isnull(LoginWith_PayCode,0) = 1 )  ";
        str += " 	) ";
        ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString());
        return "1";
    }

    [WebMethod]
    ///  [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ChangePassword(string UserName, string Oldpwd, string NewPwd)
    {
        int ret = 0;
        Globle a = new Globle();
        string IP = "";
        string COMP_USER = "";
        string MachinName = "";

        try
        {
            IP = HttpContext.Current.Request.UserHostAddress;
            MachinName = IP;// System.Net.Dns.GetHostEntry(HttpContext.Current.Request.UserHostAddress).HostName.Replace(".richagroup.com", ""); // computer_name[0];

            COMP_USER = System.Environment.MachineName;
        }
        catch (Exception e)
        { }

        string str = "  insert into USER_PWD_LOG([LOGIN],OLDPWD,NEWPWD,COMP_NAME,COMP_IP,DATE_N_TIME,COMPANY,PREMISES) values('" + UserName + "','" + Oldpwd + "','" + NewPwd + "','" + COMP_USER + "','" + IP + "',GETDATE(),0,0) ";
        ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString());

        str = " Update USER_RIGHT set Password='" + (UserName.ToUpper() == "AJAYGUPTA" ? a.Encrypt(NewPwd) : NewPwd) + "',PRDATE=Convert(varchar,getdate(),106) ";//where LOGIN='" + UserName + "' Or Mail1 ='" + UserName + "'  ";
        str += " where  ( ";
        str += " 		(LOGIN='" + UserName + "' and isnull(LoginWith_UserName,0) = 1 )  ";
        str += " 		or  ([Mail1]='" + UserName + "' and isnull(LoginWith_MailID,0) = 1 ) ";
        str += " 		or  (PayCode ='" + UserName + "' and isnull(LoginWith_PayCode,0) = 1 )  ";
        str += " 	) ";
        ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString());

        return ret.ToString();
    }

}
