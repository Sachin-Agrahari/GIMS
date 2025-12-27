using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using ServiceReference1;
using Telerik.Web.UI;

public partial class Production_New_View_Received_WithoutLine_StyleViewUcWL : System.Web.UI.UserControl
{
    string Styles = "";
    string ColorIDs = "";
    string PrintIDs = "";
    string StylesPrintColor = "";

    CommanClass commanclass=new CommanClass();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
           
            if (ddlPremises.SelectedValue == "All")
            {
                ddlPremises.SelectedValue = Session["CookieConnection"].ToString();
            }
            DataTable Dt = new DataTable();
            if (Request.QueryString["Dep_id"].ToString() != null)
            {
                // Dt = a.GetPremises(Request.QueryString["Dep_id"].ToString());
                Dt = commanclass.GetPremises(Request.QueryString["Dep_id"].ToString());
                ddlPremises.DataSource = Dt;
                ddlPremises.DataTextField = "PREMISES";
                ddlPremises.DataValueField = "CompCode";
                ddlPremises.DataBind();
                if (Request.QueryString["dep_id"].ToString()=="5")
                    TimeCheck(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString());
                else
                    TimeCheckOthers(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString());
                  commonMethod();
                txtDate.Attributes.Add("readonly", "true");
                if (Convert.ToDateTime(txtDate.Text).DayOfWeek.ToString() == "Sunday")
                    txtDate.Text = Convert.ToDateTime(txtDate.Text).AddDays(-1).ToString("dd-MMM-yyyy");

               // DataTable dt = commanclass.FillJobberByProcStyleBase(Session["CookieConnection"].ToString(), Request.QueryString["pr_ordercode"].ToString(), style);  
            }
        }

        if (Session["CookieConnection"].ToString() == "GG411")
        {
            Cal_DateTo.EndDate = DateTime.Now.AddDays(-1);
            Cal_DateTo.StartDate = DateTime.Now.AddDays(-1);
            txtDate.Text = Convert.ToDateTime(txtDate.Text).AddDays(-1).ToString("dd-MMM-yyyy");
        }

        if (Session["CookieConnection"].ToString() == "RC411")
        {
            Cal_DateTo.EndDate = DateTime.Now;
            Cal_DateTo.StartDate = DateTime.Now;
        }

    }
    void FillJobberWlIne( string compcode,  string OrdCode,string Style)
    {
        string str = string.Empty;
        DataTable dt = new DataTable();
        SqlParameter[] param = new SqlParameter[3];
        param[0] = new SqlParameter("@compcode", SqlDbType.VarChar);
        param[0].Value = compcode;
        param[1] = new SqlParameter("@processCode", SqlDbType.VarChar);
        param[1].Value = OrdCode;
        param[2] = new SqlParameter("@styleId", SqlDbType.VarChar);
        param[2].Value = Style;
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_fillJobberWline", param).Tables[0];
      if (dt.Rows.Count>0)
      {
          ddl_Party.DataTextField = "NAME";
          ddl_Party.DataValueField = "Id";
          ddl_Party.DataSource = dt;
          ddl_Party.DataBind();

          ddl_Jobber.DataTextField = "NAME";
          ddl_Jobber.DataValueField = "Id";
          ddl_Jobber.DataSource = dt;
          ddl_Jobber.DataBind();
      }
    }
    public void TimeCheck(string Dept, string Premises)
    {
        DataTable dt = commanclass.GetTimeCheck(Dept, Premises);
        if (dt.Rows.Count > 0)
        {
            if (dt.Rows[0]["TimeCheck"].ToString().ToUpper() == "Y")
            {
                DateTime CDate = DateTime.Now.AddDays(-(int.Parse(dt.Rows[0]["AddDays"].ToString())));
                chkHoliday(CDate);
            }
            else
            {
                DateTime CDate = DateTime.Now.AddDays(-(int.Parse(dt.Rows[0]["AddDays"].ToString())));
                chkHolidayN(CDate);
                //txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                //Cal_DateTo.EndDate = DateTime.Now;

            }
        }
    }
   
    public void TimeCheckOthers(string Dept, string Premises)
    {
        DataTable dt = commanclass.GetTimeCheckOthers(Dept, Premises);
        if (dt.Rows.Count > 0)
        {
            if (dt.Rows[0]["TimeCheck_Others"].ToString().ToUpper() == "Y")
            {
                DateTime CDate = DateTime.Now.AddDays(-(int.Parse(dt.Rows[0]["AddDays"].ToString())));
                chkHoliday(CDate);
            }
            else
            {
                DateTime CDate = DateTime.Now.AddDays(-(int.Parse(dt.Rows[0]["AddDays"].ToString())));
                chkHolidayN(CDate);
                //txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                //Cal_DateTo.EndDate = DateTime.Now;

            }
        }
    }
    void chkHoliday(DateTime CDate)
    {
        string holidays = string.Empty;
        holidays = commanclass.GetHoliDays(CDate.ToString("dd-MMM-yyyy"));
        string endTime = "3:00 PM";
        if (holidays != "")
        {
            DataTable dtholi = commanclass.HoliDays(CDate.ToString("dd-MMM-yyyy"));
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
            if (Request.QueryString["dep_id"].ToString() == "5")
            {
                endTime = "11:00 AM";
            }
            else
            {
                endTime = "3:00 PM";
            }
            string startTime = DateTime.Now.ToString("h:mm:ss tt");
            TimeSpan duration = DateTime.Parse(endTime).Subtract(DateTime.Parse(startTime));
            if (duration <= TimeSpan.Parse("00:00:00"))
            {
                txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                Cal_DateTo.EndDate = DateTime.Now;
                Cal_DateTo.StartDate = DateTime.Now;
            }
            else
            {
                txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                Cal_DateTo.EndDate = DateTime.Now;
                Cal_DateTo.StartDate = CDate;
            }
        }
    }
    void chkHolidayN(DateTime CDate)
    {
        string holidays = string.Empty;
        holidays = commanclass.GetHoliDays(CDate.ToString("dd-MMM-yyyy"));
        if (holidays != "")
        {
            DataTable dtholi = commanclass.HoliDays(CDate.ToString("dd-MMM-yyyy"));
            if (dtholi.Rows.Count > 0)
            {

                lblholidays.Text = dtholi.Rows[0]["Holidays"].ToString();
            }
            else
            {
                lblholidays.Text = lblholidays.Text + "," + dtholi.Rows[0]["Holidays"].ToString();
            }
            CDate = CDate.AddDays(-1);
            chkHolidayN(CDate);
        }
        else
        {
            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            Cal_DateTo.EndDate = DateTime.Now;
            Cal_DateTo.StartDate = CDate;
        }
    }
    protected void txtDate_TextChanged(object sender, EventArgs e)
    {
        SetColorForExecute(1);
        if (Convert.ToDateTime(txtDate.Text).DayOfWeek.ToString() == "Sunday")
            txtDate.Text = Convert.ToDateTime(txtDate.Text).AddDays(-1).ToString("dd-MMM-yyyy");

        if (lblholidays.Text != "")
        {
            if (DateTime.Parse(txtDate.Text) == DateTime.Parse(lblholidays.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Selected Date Is Holiday Date.Please Choose Another Date');", true);
                txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            }
        }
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
    protected void ddlPremises_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {  
        SetColorForExecute(1);
    }
    protected void BtnView_Click(object sender, EventArgs e)
    {
        //BindGrid();
        commonMethod();
        SetColorForExecute(0);
        pnlView.Visible = false;
        btnopen.Text = "Edit";
        commonMethod();
    }
    protected void commonMethod()
    {
        BindGridSetup();
    }
    public void BindGridSetup()
    {
        
        Label lbl_Dept = (Label)this.Parent.FindControl("lbl_Dept");
        lbl_Dept.Text = commanclass.GetProcess_Name(Request.QueryString["Dep_Id"].ToString());
        ddlPremises.SelectedItem.Text = Session["CookieConnection"].ToString();
        string dep_name = string.Empty;
        lbl_Dept.Visible = true;
        try
        {
                BindProcessCode(Request.QueryString["dep_id"].ToString());
                FillJobberWlIne(Session["CookieConnection"].ToString(), lblOrdercode.Text, "");
                BindGridMain(ddlPremises.SelectedItem.Text, txtDate.Text, dep_name, Request.QueryString["dep_id"].ToString(), lblprocesscode.Text, lblOrdercode.Text, lbl_RecCode.Text);
                gv_EditMain.Visible = true;
            // ProdEntry_View.BindGrid(Request.QueryString["Dep_id"].ToString(), dep_name);
        }
        catch
        {
        }
    }
    void BindProcessCode(string Dep_id)
    {
        DataTable dtpcode = new DataTable();
        SqlParameter[] param = new SqlParameter[1];
        param[0] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
        param[0].Value = Dep_id;
        dtpcode = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_getProcess", param).Tables[0];
        if (dtpcode.Rows.Count < 0)
            return;
        string processcode = string.Empty;
        processcode = dtpcode.Rows[0]["orderAdd"].ToString() + "," + dtpcode.Rows[0]["OrderSub"].ToString();
        lblprocesscode.Text = processcode;
        lblOrdercode.Text = dtpcode.Rows[0]["orderAdd"].ToString();
        lbl_RecCode.Text = dtpcode.Rows[0]["OrderSub"].ToString();
    }
    void SessionCheck()
    {
        if (Session.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Session Expired!Please Re-Login To continue');", true);
            return;
        }
    }
    #region BindView
    protected void ddl_Jobber_SelectedIndexChanged(object sender, EventArgs e)
    {
        //    if (ddl_Jobber.SelectedValue != "0")
        //    BindOrderNo();
        if (ddl_Jobber.SelectedValue != "0")
        {
            if (ddl_style.SelectedValue != "0")
            {
                DataTable dt = new DataTable();
                dt = commanclass.FillOrderNo(ddl_style.SelectedValue, ddl_Jobber.SelectedValue, Request.QueryString["dep_id"].ToString());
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
        else if (ddl_Jobber.SelectedValue == "0")
        {
            ddl_ChallanNo.Items.Clear();
            DataTable dtchalan = commanclass.FillDefaultChallanNoOutHouse(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString());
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
        else
        {
            ddl_ChallanNo.Items.Clear();
        }
    }
    void BindOrderNo()
    {
        try
        {
            if (Session.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Session Expired!Please Re-Login To continue');", true);
                return;
            }
            DataTable dt = commanclass.GetOrderNo(Session["CookieConnection"].ToString(), int.Parse(ddl_Jobber.SelectedValue), Request.QueryString["dep_id"].ToString());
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
            else
            {
                ddl_ChallanNo.Items.Clear();
            }
        }
        catch { }
    }
    protected void ddl_ChallanNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_ChallanNo.SelectedValue != "- Select -")
            {
                SessionCheck();
                Label lbl_Dept = (Label)this.Parent.FindControl("lbl_Dept");
                string jobber = "";
                if (ddl_Jobber.SelectedValue == "0")
                {
                    DataTable dt = commanclass.GetJobberCodeBasedOnChallan(ddl_ChallanNo.SelectedValue, Request.QueryString["dep_id"].ToString());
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

                url = " ../../../Entry/Received/ProductionEntry_SizeWise/DefaultPopup_WLine.aspx?Type=edit&dep_id=" + Request.QueryString["dep_id"].ToString() + "&ProcessName=" + lbl_Dept.Text + "&Jobber=" + jobber + "&ChOrdNo=" + ddl_ChallanNo.SelectedValue + "&Premises=" + Session["CookieConnection"].ToString() + "&Process_code=" + lblprocesscode.Text + "&pr_ordercode=" + lblOrdercode.Text + "&pr_recieveall=" + lbl_RecCode.Text + "&style=" + ddl_style.SelectedValue + "";
                string s = "window.open('" + url + "', 'popup_window322ippedDetai', 'width=1310,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1' );";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
            }
        }
        catch { }
    }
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
                dt = commanclass.FillStyleOutHouse(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString());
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
         //  FillJobber(commanclass.GetJobberRec(int.Parse(Request.QueryString["dep_id"].ToString())));
           FillJobberWlIne(Session["CookieConnection"].ToString(), lblOrdercode.Text, "");
            ddl_ChallanNo.Items.Clear();
            DataTable dtchalan = commanclass.FillDefaultChallanNoOutHouse(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString());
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
    protected void ddl_style_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_style.SelectedValue != "0")
        {
            DataTable dt = commanclass.FillJobberEditMode(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString(), ddl_style.SelectedValue);
            if (dt.Rows.Count > 0)
            {
                ddl_Jobber.DataSource = dt;
                ddl_Jobber.DataTextField = "NAME";
                ddl_Jobber.DataValueField = "Id";
                ddl_Jobber.DataBind();
            }
            ddl_ChallanNo.Items.Clear();
            DataTable dtchallan = commanclass.FillChallanNoBasedStyle(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString(), ddl_style.SelectedValue);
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
            FillJobber(commanclass.GetJobber(int.Parse(Request.QueryString["dep_id"].ToString())));
            ddl_ChallanNo.Items.Clear();
            DataTable dtchalan = commanclass.FillDefaultChallanNo(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString());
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
    #endregion
    protected void gv_EditMain_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        DataTable dt = (DataTable)ViewState["dt"];
        gv_EditMain.DataSource = dt;
    }
    public void BindGridMain(string comcode, string Date, string Department, string dep_id, string ProcessCode, string OrderCode, string pr_recievecode)
    {
        try
        {

            DataTable dt = new DataTable();
            SqlParameter[] paramsToStore = new SqlParameter[10];
            paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
            paramsToStore[0].Size = 500;
            paramsToStore[0].Value =comcode;

            paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
            paramsToStore[1].Size = 100;
            paramsToStore[1].Value = Date;

            paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.NVarChar);
            paramsToStore[2].Size = 100;
            paramsToStore[2].Value = Department;

            paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
            paramsToStore[3].Size = 100;
            paramsToStore[3].Value = "";

            paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.VarChar);
            paramsToStore[4].Value = "0";

            paramsToStore[5] = new SqlParameter("@StyleID", SqlDbType.VarChar);
            paramsToStore[5].Value = "0";

            paramsToStore[6] = new SqlParameter("@dep_id", SqlDbType.VarChar);
            paramsToStore[6].Value = dep_id;

            paramsToStore[7] = new SqlParameter("@process_code", SqlDbType.VarChar);
            paramsToStore[7].Value = ProcessCode;

            paramsToStore[8] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
            paramsToStore[8].Value = OrderCode;

            paramsToStore[9] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
            paramsToStore[9].Value = pr_recievecode;
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_BindWithoutLineRecMain", paramsToStore).Tables[0];
                    ViewState["dt"] = dt;
                    gv_EditMain.DataSource = dt;
                    gv_EditMain.DataBind();  
        }
        catch
        {
        }
    }
    public void BindGridPartyWise(string comcode, string Date,  string dep_id, string ProcessCode, string OrderCode, string pr_recievecode,string Party)
    {
        try
        {
            DataTable dt = new DataTable();
            SqlParameter[] paramsToStore = new SqlParameter[8];
            paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
            paramsToStore[0].Value = comcode;
            paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
            paramsToStore[1].Value = Date;
            paramsToStore[2] = new SqlParameter("@dep_id", SqlDbType.VarChar);
            paramsToStore[2].Value = dep_id;
            paramsToStore[3] = new SqlParameter("@process_code", SqlDbType.VarChar);
            paramsToStore[3].Value = ProcessCode;
            paramsToStore[4] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
            paramsToStore[4].Value = OrderCode;
            paramsToStore[5] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
            paramsToStore[5].Value = pr_recievecode;
            paramsToStore[6] = new SqlParameter("@Jobber", SqlDbType.VarChar);
            paramsToStore[6].Value = Party;
            paramsToStore[7] = new SqlParameter("@Hour_no", SqlDbType.VarChar);
            paramsToStore[7].Value = "0";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_BindWLinePartyBase", paramsToStore).Tables[0];
            ViewState["dt"] = dt;
            gv_EditMain.DataSource = dt;
            gv_EditMain.DataBind();
        }
        catch
        {
        }
    }

    protected void gv_EditMain_ItemDataBound(object sender, GridItemEventArgs e)
    {
        try
        {
            if (e.Item is GridDataItem)
            {
                Label lbl_CurrentQty = ((Label)e.Item.FindControl("lbl_CQTy"));
                if (lbl_CurrentQty.Text != "" && lbl_CurrentQty.Text != "0")
                {
                        e.Item.ForeColor = System.Drawing.Color.Red;
                }
            }
        }
        catch
        { }
    }

    protected void ddl_Party_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_Party.SelectedValue!="0")
            {
                BindGridPartyWise(ddlPremises.SelectedItem.Text, txtDate.Text, Request.QueryString["dep_id"].ToString(), lblprocesscode.Text, lblOrdercode.Text, lbl_RecCode.Text,ddl_Party.SelectedValue);
            }
            else
            {
                commonMethod();
            }
        }
       catch
       {}        
    }
}