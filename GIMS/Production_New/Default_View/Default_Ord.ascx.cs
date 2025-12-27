using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.ApplicationBlocks.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Reflection;
using System.Data;
using System.Configuration;

public partial class Production_New_Default_View_Default_Ord : System.Web.UI.UserControl
{
    #region Globle
    int Permission = 0, graph = 0;
    private static string Is_LinePlanFirstVisit = "";
    private static string Is_LineAvalibilityFirstVisit = "";
    private static string LoadOnLinePlan = "";
    private static string LoadOnLineAvalablity = "";
    private static int Is_LastEvent = 0;
    #endregion
    #region Web Service
    GGWebService a = new GGWebService();
    CommanClass cclass = new CommanClass();
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Request.QueryString["dep_id"] != null)
            {
                Permission = 1;
                DataTable Dt = new DataTable();
                Dt = a.GetPremises(Request.QueryString["dep_id"].ToString());
                ddlPremises.DataSource = Dt;
                ddlPremises.DataTextField = "PREMISES";
                ddlPremises.DataValueField = "CompCode";
                ddlPremises.DataBind();
                TimeCheck(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString());

                BindView();
                DataTable DCom = new DataTable();
                DCom = a.GetCompName(Session["CookieConnection"].ToString());
                LblCompName.Text = DCom.Rows[0]["COMPANY"].ToString();
                LblAddress.Text = DCom.Rows[0]["ADDRESS1"].ToString();

            }
        }
    }
    #region TimeCheck
    public void TimeCheck(string Dept, string Premises)
    {
        DataTable dt = cclass.GetTimeCheck(Dept, Premises);
        if (dt.Rows.Count > 0)
        {
            if (dt.Rows[0]["TimeCheck"].ToString().ToUpper() == "Y")
            {
                DateTime CDate = DateTime.Now.AddDays(-(int.Parse(dt.Rows[0]["AddDays"].ToString())));
                chkHoliday(CDate);
            }
            else
            {
                txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                Cal_DateTo.EndDate = DateTime.Now;

            }
        }

    }
    void chkHoliday(DateTime CDate)
    {
        string holidays = string.Empty;
        holidays = cclass.GetHoliDays(CDate.ToString("dd-MMM-yyyy"));
        if (holidays != "")
        {
            DataTable dtholi = cclass.HoliDays(CDate.ToString("dd-MMM-yyyy"));
            if (dtholi.Rows.Count > 0)
            {

                lblholidays.Text = dtholi.Rows[0]["Holidays"].ToString();
            }
            else
            {
                lblholidays.Text = lblholidays.Text + "," + dtholi.Rows[0]["Holidays"].ToString();
            }
            CDate = CDate.AddDays(-1);
            chkHoliday(CDate);
        }
        else
        {
            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            Cal_DateTo.EndDate = DateTime.Now;
            Cal_DateTo.StartDate = CDate;
        }
    }
    #endregion
    #region BindView
    public void BindView()
    {
        Is_LastEvent = 0;
        if (ddlPremises.SelectedItem.Text == "All")
        {
            Is_LinePlanFirstVisit = "Yes";
            Is_LineAvalibilityFirstVisit = "Yes";
        }

        SetColorForExecute(0);
        if (Request.QueryString["dep_id"].ToString() == "0" && ddlPremises.Items[0].Text == "All")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Comming Soon...');", true);
            return;
        }
        BindGrid();
    }
    public void SetColorForExecute(int Status)
    {
        if (Status == 1)
        {
            BtnView.BackColor = System.Drawing.Color.OrangeRed;

        }
        else
        {
            BtnView.BackColor = System.Drawing.Color.WhiteSmoke;
        }
    }
    #endregion
    #region All Bind
    #region Methods : Bind Detail
    public void BindGrid()
    {
        Session["ActiveBtn"] = "Detail";
        lbl_Dept.Text = cclass.GetProcess_Name(Request.QueryString["dep_id"].ToString());
        lbl_Dept.Visible = true;
        try
        {
            CommonUserControl.Visible = true;
            CommonUserControl.BindGrid(Request.QueryString["dep_id"].ToString(), lbl_Dept.Text);
        }
        catch
        {
        }

    }

    #endregion

    protected void btnopen_Click(object sender, EventArgs e)
    {
        if (pnlView.Visible == true)
        {
            pnlView.Visible = false;
            btnopen.Text = "Edit";
        }

        else
        {
            pnlView.Visible = true;
            btnopen.Text = "Close";
        }

        if (pnlView.Visible == true)
        {
            SessionCheck();
            try
            {
                DataTable dt = new DataTable();
                dt = cclass.FillStyle(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString());
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.NewRow();
                    dr["stylename"] = "- Select -";
                    dr["styleid"] = "0";
                    dt.Rows.InsertAt(dr, 0);
                    ddl_style.Items.Clear();
                    ddl_style.DataSource = dt;
                    ddl_style.DataTextField = "stylename";
                    ddl_style.DataValueField = "styleid";
                    ddl_style.DataBind();
                }
            }
            catch { }
            FillJobber(cclass.GetJobber(int.Parse(Request.QueryString["dep_id"].ToString())));
            ddl_ChallanNo.Items.Clear();

            DataTable dtchalan = cclass.FillDefaultChallanNo(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString());
            if (dtchalan.Rows.Count > 0)
            {
                DataRow dr = dtchalan.NewRow();
                dr["Ch_Ord_No"] = "- Select -";
                dtchalan.Rows.InsertAt(dr, 0);
                ddl_ChallanNo.Items.Clear();
                ddl_ChallanNo.DataTextField = "Ch_Ord_No";
                ddl_ChallanNo.DataValueField = "Ch_Ord_No";
                ddl_ChallanNo.DataSource = dtchalan;
                ddl_ChallanNo.DataBind();
            }
        }
    }
    #region Methods
    void FillJobber(string jobType)
    {
        SqlParameter[] param = new SqlParameter[1];
        param[0] = new SqlParameter("@jobtype", SqlDbType.VarChar);
        param[0].Value = jobType;
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_FillJobber", param).Tables[0];
        if (dt.Rows.Count > 0)
            ddl_Jobber.DataTextField = "NAME";
        ddl_Jobber.DataValueField = "ptyName";
        ddl_Jobber.DataSource = dt;
        ddl_Jobber.DataBind();

    }
    void BindOrderNo()
    {
        try
        {
            SessionCheck();
            DataTable dt = cclass.GetOrderNo(Session["CookieConnection"].ToString(), int.Parse(ddl_Jobber.SelectedValue), Request.QueryString["dep_id"].ToString());
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.NewRow();
                dr["Ch_Ord_No"] = "- Select -";
                dt.Rows.InsertAt(dr, 0);
                ddl_ChallanNo.Items.Clear();
                ddl_ChallanNo.DataTextField = "Ch_Ord_No";
                ddl_ChallanNo.DataValueField = "Ch_Ord_No";
                ddl_ChallanNo.DataSource = dt;
                ddl_ChallanNo.DataBind();
            }
        }
        catch { }
    }
    protected void BtnView_Click(object sender, EventArgs e)
    {
        BindView();
        DataTable DCom = new DataTable();
        DCom = a.GetCompName(Session["CookieConnection"].ToString());
        LblCompName.Text = DCom.Rows[0]["COMPANY"].ToString();
        LblAddress.Text = DCom.Rows[0]["ADDRESS1"].ToString();
        pnlView.Visible = false;
        btnopen.Text = "Edit";
    }
    protected void ddlPremises_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        BindView();
    }
    protected void txtDate_TextChanged(object sender, EventArgs e)
    {
        try
        {
            SetColorForExecute(1);
            if (lblholidays.Text != "")
            {
                if (DateTime.Parse(txtDate.Text) == DateTime.Parse(lblholidays.Text))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Selected Date Is Holiday Date.Please Choose Another Date');", true);
                    txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                }
            }
        }

        catch { }

    }
    #endregion
    protected void ddl_Jobber_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (ddl_Jobber.SelectedValue != "0")
        {
            if (ddl_style.SelectedValue != "0")
            {
                DataTable dt = new DataTable();
                dt = cclass.FillOrderNo(ddl_style.SelectedValue, ddl_Jobber.SelectedValue, Request.QueryString["dep_id"].ToString());
                DataRow dr = dt.NewRow();
                dr["Ch_Ord_No"] = "- Select -";
                dt.Rows.InsertAt(dr, 0);
                ddl_ChallanNo.Items.Clear();
                ddl_ChallanNo.DataTextField = "Ch_Ord_No";
                ddl_ChallanNo.DataValueField = "Ch_Ord_No";
                ddl_ChallanNo.DataSource = dt;
                ddl_ChallanNo.DataBind();
            }
            else if (ddl_style.SelectedValue == "0")
            {
                BindOrderNo();
            }



        }

        else
        {
            ddl_ChallanNo.Items.Clear();
        }
        //BindOrderNo();

    }
    protected void ddl_ChallanNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_ChallanNo.SelectedValue != "- Select -")
        {
            string jobber = "";
            if (ddl_Jobber.SelectedValue == "0")
            {
                DataTable dt = cclass.GetJobberCodeBasedOnChallan(ddl_ChallanNo.SelectedValue, Request.QueryString["dep_id"].ToString());
                if (dt.Rows.Count > 0)
                {
                    jobber = dt.Rows[0]["Id"].ToString();
                }
            }
            else
            {
                jobber = ddl_Jobber.SelectedValue;
            }
            string url = string.Empty;
            url = "../../Entry/Order/Production_Order_Style_Wise_Entry/DefaultPopup.aspx?edit=edit&Dept=" + Request.QueryString["dep_id"].ToString() + "&ProcessName=" + lbl_Dept.Text + "&Jobber=" + jobber + "&challanNo=" + ddl_ChallanNo.SelectedValue + "&Premises=" + Session["CookieConnection"].ToString() + "&style=" + ddl_style.SelectedValue + "";
            string s = "window.open('" + url + "', 'popup_window322ippedDetai', 'width=1310,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1' );";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }
    }
    void SessionCheck()
    {
        if (Session.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Session Expired!Please Re-Login To continue');", true);
            return;
        }
    }
    protected void ddl_style_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_style.SelectedValue != "0")
        {
            DataTable dt = cclass.FillJobberEditMode(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString(), ddl_style.SelectedValue);
            if (dt.Rows.Count > 0)
            {
                ddl_Jobber.DataSource = dt;
                ddl_Jobber.DataTextField = "NAME";
                ddl_Jobber.DataValueField = "Id";
                ddl_Jobber.DataBind();
            }
            ddl_ChallanNo.Items.Clear();

            DataTable dtchallan = cclass.FillChallanNoBasedStyle(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString(), ddl_style.SelectedValue);
            if (dtchallan.Rows.Count > 0)
            {
                DataRow dr = dtchallan.NewRow();
                dr["Ch_Ord_No"] = "- Select -";
                dtchallan.Rows.InsertAt(dr, 0);
                ddl_ChallanNo.Items.Clear();
                ddl_ChallanNo.DataTextField = "Ch_Ord_No";
                ddl_ChallanNo.DataValueField = "Ch_Ord_No";
                ddl_ChallanNo.DataSource = dtchallan;
                ddl_ChallanNo.DataBind();
            }
        }
        else if (ddl_style.SelectedValue == "0")
        {
            FillJobber(cclass.GetJobber(int.Parse(Request.QueryString["dep_id"].ToString())));
            ddl_ChallanNo.Items.Clear();
            DataTable dtchalan = cclass.FillDefaultChallanNo(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString());
            if (dtchalan.Rows.Count > 0)
            {
                DataRow dr = dtchalan.NewRow();
                dr["Ch_Ord_No"] = "- Select -";
                dtchalan.Rows.InsertAt(dr, 0);
                ddl_ChallanNo.Items.Clear();
                ddl_ChallanNo.DataTextField = "Ch_Ord_No";
                ddl_ChallanNo.DataValueField = "Ch_Ord_No";
                ddl_ChallanNo.DataSource = dtchalan;
                ddl_ChallanNo.DataBind();
            }
        }

        // FillJobber(cclass.GetJobber(int.Parse(Request.QueryString["dep_id"].ToString())));

    }
    #endregion

}