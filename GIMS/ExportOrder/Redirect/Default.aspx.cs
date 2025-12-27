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

public partial class ExportOrder_Redirect_Default : System.Web.UI.Page
{
    string IP = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Session["ApprovalType"] = Request.QueryString["ApprovalType"].ToString();
            fillCompany();
            //fillPremises(DDL_Company.SelectedValue.ToString());
            GetPremisesDtls_ID(DDL_Company.SelectedValue.ToString());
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

        string str = " select top(1) companyid from PREMISES  where CompCode='" + Request.QueryString["CompCode"].ToString().Trim() + "'";
        string CompID = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        DDL_Company.SelectedValue = CompID;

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

    public string GetCompany
    {
        get { return DDL_Company.SelectedItem.Text; }
    }

    public string GetPremises
    {
        get { return DDL_Premisis.SelectedItem.Text; }
    }

    protected void BTN_Login_Click(object sender, EventArgs e)
    {
        BTN_Login.Visible = false;
        DataTable dt = CommonFunction.GetLoginDtls(TXT_Uname.Text, TXT_Password.Text);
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
                Response.Redirect("../Entry/Approval/Approval.aspx");
            else
                Response.Redirect("../Entry/Approval/Approval.aspx");


        }
        else
        {
            BTN_Login.Visible = true;
            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('Invalid Login Details!');", true);
            return;
        }
    }

    protected void DDL_Company_SelectedIndexChanged(object sender, EventArgs e)
    {
        //fillPremises(DDL_Company.SelectedValue.ToString());
        GetPremisesDtls_ID(DDL_Company.SelectedValue.ToString());
    }

    protected void TXT_Uname_TextChanged(object sender, EventArgs e)
    {
        //DataTable dt = GetCompany_Permisses(TXT_Uname.Text);
        //if (dt.Rows.Count > 0)
        //{
        //    if (dt.Rows[0]["user_lock"].ToString() == "1")
        //    {
        //        ScriptManager.RegisterStartupScript(Page, this.GetType(), "myScript", "alert('Your Account has been locked.');document.getElementById('TXT_Uname').value = '';", true);
        //        TXT_Uname.Text = "";
        //        TXT_Uname.Focus();
        //    }
        //    else
        //    {
        //        if (dt.Rows[0]["def_company"].ToString() != "0" && dt.Rows[0]["def_premises"].ToString() != "0")
        //        {
        //            string companyID = dt.Rows[0]["def_company"].ToString();
        //            DDL_Company.SelectedValue = companyID;
        //            GetPremisesDtls_ID(companyID);
        //            DDL_Premisis.SelectedValue = dt.Rows[0]["def_premises"].ToString();
        //        }
        //        else
        //        {
        //            fillCompany();
        //            GetPremisesDtls_ID(DDL_Company.SelectedValue.ToString());
        //        }
        //    }
        //}
    }

    public static DataTable GetCompany_Permisses(string UserID)
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect = "select isnull(user_lock,1) as user_lock,isnull(def_company,'0') as def_company,isnull(def_premises,'0') as def_premises from user_right	where login='" + UserID + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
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

        try
        {
            string str = " select top(1) ID from PREMISES  where CompCode='" + Request.QueryString["CompCode"].ToString().Trim() + "'";
            string CompCodeID = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
            DDL_Premisis.SelectedValue = CompCodeID;


        }
        catch
        {
        }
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
                        Response.Redirect("../Approval/Approval.aspx");
                    else
                        Response.Redirect("../Approval/Approval.aspx");
                }
            }

        }
        catch { }
    }
    #endregion

    private void GetComputer_LanIP()
    {
        string strHostName = System.Net.Dns.GetHostName();

        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);

        foreach (IPAddress ipAddress in ipEntry.AddressList)
        {
            if (ipAddress.AddressFamily.ToString() == "InterNetwork")
            {
                IP = ipAddress.ToString();
            }
        }


    }
}