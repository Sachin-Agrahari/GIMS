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



    public partial class LoginRedirectDefault : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    string ipaddress = Session["RedirectURL"].ToString();
                    fillCompany();
                    //fillPremises(DDL_Company.SelectedValue.ToString());
                    GetPremisesDtls_ID(DDL_Company.SelectedValue.ToString());
                    TXT_Uname.Focus();
                    TXT_Uname.Text = Request.QueryString["UserName"].ToString();
                    TXT_Password.Text = Request.QueryString["pwd"].ToString();

                    Globle a = new Globle();
                    DataTable dt = CommonFunction.GetLoginDtls(TXT_Uname.Text, TXT_Uname.Text.ToUpper() == "AJAYGUPTA" ? a.Encrypt(TXT_Password.Text) : TXT_Password.Text);
                    if (dt.Rows.Count > 0)
                    {
                        Session["UID"] = dt.Rows[0]["id"].ToString();
                        Session["LoginName"] = dt.Rows[0]["LOGIN"].ToString();
                        Session["UserProfile"] = dt.Rows[0]["profile"].ToString();
                        //Session["CookieConnection"] = DDL_Premisis.SelectedValue.ToString().Trim();

                        Session["CookieConnection"] = GetCompCode_PremisesID(DDL_Premisis.SelectedValue.ToString().Trim()).Trim();
                        Session["CompanyName"] = DDL_Company.SelectedItem.Text;
                        Session["CompanyID"] = DDL_Company.SelectedValue;
                        Session["CompanyUnit"] = DDL_Premisis.SelectedItem.Text;
                        Response.Redirect("TandAapproval/buyerwise-performance.aspx");
                    }
                    else
                    {
                        Response.Redirect("Default.aspx");
                        return;
                    }
                }
                catch
                {
                    //Response.Redirect("Default.aspx");
                }
            }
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
            Globle a = new Globle();
            DataTable dt = CommonFunction.GetLoginDtls(TXT_Uname.Text, TXT_Uname.Text.ToUpper() == "AJAYGUPTA" ? a.Encrypt(TXT_Password.Text) : TXT_Password.Text);
            if (dt.Rows.Count > 0)
            {
                Session["UID"] = dt.Rows[0]["id"].ToString();
                Session["LoginName"] = dt.Rows[0]["LOGIN"].ToString();
                Session["UserProfile"] = dt.Rows[0]["profile"].ToString();
                //Session["CookieConnection"] = DDL_Premisis.SelectedValue.ToString().Trim();

                Session["CookieConnection"] = GetCompCode_PremisesID(DDL_Premisis.SelectedValue.ToString().Trim()).Trim();
                Session["CompanyName"] = DDL_Company.SelectedItem.Text;
                Session["CompanyID"] = DDL_Company.SelectedValue;
                Session["CompanyUnit"] = DDL_Premisis.SelectedItem.Text;

                if (Session["RedirectURL"] == null)
                {
                    Response.Redirect("TandAapproval/buyerwise-performance.aspx");
                }
                else
                {
                    Response.Redirect(Session["RedirectURL"].ToString());
                }


            }
            else
            {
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
                    if (dt.Rows[0]["def_company"].ToString() != "0" && dt.Rows[0]["def_premises"].ToString() != "0")
                    {
                        string companyID = dt.Rows[0]["def_company"].ToString();
                        DDL_Company.SelectedValue = companyID;
                        GetPremisesDtls_ID(companyID);
                        DDL_Premisis.SelectedValue = dt.Rows[0]["def_premises"].ToString();
                    }
                    else
                    {
                        fillCompany();
                        GetPremisesDtls_ID(DDL_Company.SelectedValue.ToString());
                    }
                }
            }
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
        }

        public static string GetCompCode_PremisesID(string premisesid)
        {

            string strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and id='" + premisesid + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
            return dt.Rows[0]["CompCode"].ToString();

        }
    }
