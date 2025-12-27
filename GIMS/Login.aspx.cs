using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EntityClass;
using DataAccess;
using System.Data;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Net;
using System.Net.Security;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;

namespace GIMS
{
    public partial class LoginDefault : System.Web.UI.Page
    {
        [DllImport("Iphlpapi.dll")]
        private static extern int SendARP(Int32 dest, Int32 host, ref Int64 mac, ref Int32 length);
        [DllImport("Ws2_32.dll")]
        private static extern Int32 inet_addr(string ip);
        string IP = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect("LoginNew.aspx");

            string ipaddress;
            ipaddress = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (ipaddress == "" || ipaddress == null)
            {
                ipaddress = Request.ServerVariables["REMOTE_ADDR"];
                if (ipaddress == "192.168.41.43")
                {
                    Response.Redirect("Default4.aspx");
                }
            }

            if (!IsPostBack)
            {
                Session["ApprovalType"] = null;
                fillCompany();

                TXT_Uname.Text = "";

                //fillPremises(DDL_Company.SelectedValue.ToString());
                //  GetPremisesDtls_ID(DDL_Company.SelectedValue.ToString());
                TXT_Uname.Focus();
                #region check Local system is configure in server
                TraceIPAddress();
                #endregion

            }
            //  BTN_Login.Attributes.Add("onKeyPress", "javascript:if (event.keyCode == 13) __doPostBack('" + BTN_Login.UniqueID + "','')");
        }
        private void fillCompany()
        {
            DataTable dt = new DataTable();
            dt = CommonFunction.GetCompanyDtls();
            DDL_Company.DataSource = dt;
            DDL_Company.DataValueField = "CompanyID";
            DDL_Company.DataTextField = "CompanyName";
            DDL_Company.DataBind();
        }
        private void fillPremises(string CompanyID)
        {
            DataTable dt = new DataTable();
            dt = CommonFunction.GetPremisesDtls(CompanyID);
            DDL_Premisis.DataSource = dt;
            DDL_Premisis.DataValueField = "CompCode";
            DDL_Premisis.DataTextField = "Premises";
            DDL_Premisis.DataBind();
        }
        protected void BTN_Login_Click(object sender, EventArgs e)
        {
            BTN_Login.Visible = false;
            Globle a = new Globle();
            int checkDefaut = 0;
            checkDefaut = GetDefaultpagePermission(TXT_Uname.Text);

            if (DDL_Premisis.Text == "")
            {
                BTN_Login.Visible = true;
                this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('Please Select Premises');", true);
                return;
            }

            if (checkDefaut == 0)
            {
                BTN_Login.Visible = true;
                this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('Authentication failed ! Please contact with administrator');", true);
                return;
            }
            DataTable dt = CommonFunction.GetLoginDtls(TXT_Uname.Text, TXT_Uname.Text.ToUpper() == "AJAYGUPTA" ? a.Encrypt(TXT_Password.Text) : TXT_Password.Text);
            if (dt.Rows.Count > 0)
            {
                Session["UID"] = dt.Rows[0]["id"].ToString();
                Session["LoginName"] = dt.Rows[0]["LOGIN"].ToString();
                Session["UserProfile"] = dt.Rows[0]["profile"].ToString();
                Session["mFlag"] = dt.Rows[0]["mFlag"].ToString();
                Session["PremisesR"] = dt.Rows[0]["PremisesR"].ToString();
                Session["UserGroupPremises"] = dt.Rows[0]["UserGroupPremises"].ToString();
                //Session["CookieConnection"] = DDL_Premisis.SelectedValue.ToString().Trim();

                Session["CookieConnection"] = GetCompCode_PremisesID(DDL_Premisis.SelectedValue.ToString().Trim()).Trim();
                Session["CompanyName"] = DDL_Company.SelectedItem.Text;
                Session["CompanyID"] = DDL_Company.SelectedValue;
                Session["CompanyUnit"] = DDL_Premisis.SelectedItem.Text;
                if (dt.Rows[0]["URL"] == DBNull.Value)
                    Response.Redirect(TXT_Uname.Text.ToUpper() == "AJAYGUPTA" ? "DashBoard.aspx" : "TandAapproval/buyerwise-performance.aspx?id=3");
                else
                    Response.Redirect(TXT_Uname.Text.ToUpper() == "AJAYGUPTA" ? "DashBoard.aspx" : dt.Rows[0]["URL"].ToString());
            }
            else
            {
                string[] computer_name = System.Net.Dns.GetHostEntry(System.Web.HttpContext.Current.Request.ServerVariables["remote_addr"]).HostName.Split(new Char[] { '.' });
                string MachinName = computer_name[0];
                string str = "sp_UserLockLog '" + TXT_Uname.Text + "','" + MachinName + "','" + HttpContext.Current.Request.UserHostAddress + "'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

                BTN_Login.Visible = true;
                this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('Invalid Login Details!');", true);
                return;
            }
        }



        protected void TXT_Uname_TextChanged(object sender, EventArgs e)
        {

            DataTable dt = GetCompany_Permisses(TXT_Uname.Text);
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["user_lock"].ToString() == "1")
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "myScript", "alert('Your Account has been locked.');document.getElementById('TXT_Uname').value = '';", true);
                    TXT_Uname.Text = "";
                    TXT_Uname.Focus();
                }
                else
                {
                    //if (dt.Rows[0]["def_company"].ToString() != "0" && dt.Rows[0]["def_premises"].ToString() != "0")
                    //{
                    //    string companyID = dt.Rows[0]["def_company"].ToString();
                    //    DDL_Company.SelectedValue = companyID;
                    //    GetPremisesDtls_ID(companyID);
                    //    DDL_Premisis.SelectedValue = dt.Rows[0]["def_premises"].ToString();
                    //}
                    //else
                    //{
                    //    fillCompany();
                    //    GetPremisesDtls_ID(DDL_Company.SelectedValue.ToString());
                    //}
                    DataTable dtt = GetPremisesByUser(TXT_Uname.Text);
                    DDL_Premisis.DataSource = dtt;
                    DDL_Premisis.DataValueField = "Id";
                    DDL_Premisis.DataTextField = "Premises";
                    DDL_Premisis.DataBind();
                    if (dtt.Rows.Count > 0)
                        GetCompanyByPremisesId(DDL_Premisis.SelectedValue);
                }
            }
        }
        public static DataTable GetCompany_Permisses(string UserID)
        {
            DataTable dt = new DataTable();
            try
            {
                string StrSelect = "select isnull(user_lock,1) as user_lock,isnull(def_company,'0') as def_company,isnull(def_premises,'0') as def_premises from user_right	where isnull(USER_STATUS,0) = 0 and login='" + UserID + "'";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                  CommandType.Text, StrSelect).Tables[0];
            }
            catch (Exception)
            {
            }
            return dt;
        }
        public void GetPremisesDtls_ID(string CompanyID)
        {
            string strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and companyid=" + CompanyID + "  order by [select] desc";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];

            DDL_Premisis.DataSource = dt;
            DDL_Premisis.DataValueField = "id";
            DDL_Premisis.DataTextField = "Premises";
            DDL_Premisis.DataBind();
        }
        public static string GetCompCode_PremisesID(string premisesid)
        {

            string strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and id='" + premisesid + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
            return dt.Rows[0]["CompCode"].ToString();

        }
        protected void BTN_Login_Command(object sender, CommandEventArgs e)
        {

        }
        protected void DDL_Company_TextChanged(object sender, EventArgs e)
        {

        }
        #region Tracing Local system IP is configure
        public void TraceIPAddress()
        {
            try
            {

                //strHostName = System.Net.Dns.GetHostName();
                //IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
                //IPAddress[] addr = ipEntry.AddressList;
                //IP = addr[1].ToString();

                GetComputer_LanIP();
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

                    DataTable dt = CommonFunction.GetLoginDtls(UserName, Passwd);
                    if (dt.Rows.Count > 0)
                    {
                        Session["UID"] = dt.Rows[0]["id"].ToString();
                        Session["LoginName"] = dt.Rows[0]["LOGIN"].ToString();
                        Session["UserProfile"] = dt.Rows[0]["profile"].ToString();
                        Session["mFlag"] = dt.Rows[0]["mFlag"].ToString();
                        Session["PremisesR"] = dt.Rows[0]["PremisesR"].ToString();
                        Session["UserGroupPremises"] = dt.Rows[0]["UserGroupPremises"].ToString();
                        Session["CookieConnection"] = GetCompCode_PremisesID(DDL_Premisis.SelectedValue.ToString().Trim()).Trim();
                        Session["CompanyName"] = DDL_Company.SelectedItem.Text;
                        Session["CompanyID"] = DDL_Company.SelectedValue;
                        Session["CompanyUnit"] = DDL_Premisis.SelectedItem.Text;
                        Session["PrmisesID"] = DDL_Premisis.SelectedValue;
                        if (dt.Rows[0]["URL"] == DBNull.Value)
                            Response.Redirect("TandAapproval/buyerwise-performance.aspx");
                        else
                            Response.Redirect(dt.Rows[0]["URL"].ToString());
                    }
                }

            }
            catch { }
        }
        #endregion
        private void GetComputer_LanIP()
        {


            //string VisitorsIPAddr = string.Empty;
            //if (HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null)
            //{
            //    VisitorsIPAddr = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"].ToString();
            //}
            //else if (HttpContext.Current.Request.UserHostAddress.Length != 0)
            //{
            //    VisitorsIPAddr = HttpContext.Current.Request.UserHostAddress;
            //}
            //Session["IPAddress"] = VisitorsIPAddr;
            //IP = VisitorsIPAddr;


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

            //Response.Write("welcome" + userip + "<br>" + ",the mac address is" + mac_dest + "."

            // + "<br>");

            Session["IPAddress"] = mac_dest;
            IP = mac_dest;

        }
        public int GetDefaultpagePermission(string LoginName)
        {
            DataTable dt = new DataTable();

            string str = string.Empty;
            str = "select * from TBL_USER_Permissions_New TU inner join USER_RIGHT U on TU.LOGIN_NAME=[LOGIN] and U.TNADefaultPageID=TU.MenuID where isnull(USER_STATUS,0) = 0 and  LOGIN_NAME='" + LoginName + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                return 1;
            }
            else
            {

                //    str = "update USER_RIGHT Set USER_LOCK = case when USER_COUNTER >= 1 then 1 else 0  end,USER_COUNTER=USER_COUNTER+1  where  LOGIN='" + LoginName + "' ";
                //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
                return 0;

            }

        }
        public DataTable GetPremisesByUser(string username)
        {
            DataTable dtPremises = null;
            string str = "Select  id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode from Premises wHERE iD IN(Select item from dbo.split((Select Replace(UserGroupPremises,'''','') from USER_RIGHT wHERE  [LOGIN]='" + username + "'),',')) ";

            dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            return dtPremises;
        }
        public void GetCompanyByPremisesId(string premisesId)
        {
            DataTable dtComapny = null;
            // string str = "Select id CompanyID,COMPANY CompanyName from company where id='" + premisesId + "'";

            string str = "Select id CompanyId,COMPANY CompanyName from Company where id=(Select companyid from PREMISES where id=" + premisesId + ")";
            dtComapny = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            DDL_Company.DataSource = dtComapny;
            DDL_Company.DataValueField = "CompanyId";
            DDL_Company.DataTextField = "CompanyName";
            DDL_Company.DataBind();


        }
        protected void DDL_Premisis_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetCompanyByPremisesId(DDL_Premisis.SelectedValue);

        }
    }

}
