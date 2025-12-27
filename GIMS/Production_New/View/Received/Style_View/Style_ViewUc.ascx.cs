using CommonLogic;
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

public partial class Production_New_View_Received_Style_View_Style_ViewUc : System.Web.UI.UserControl
{
    string Styles = "";
    string ColorIDs = "";
    string PrintIDs = "";
    string StylesPrintColor = "";
    CommanClass commanclass = new CommanClass();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            // Session["CookieConnection"] = Request.QueryString["Premises"].ToString();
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
                BindTimeCheck();

                if (Session["CookieConnection"].ToString() == "GG411")
                {
                    Cal_DateTo.EndDate = Convert.ToDateTime("30-Jun-2017");
                    Cal_DateTo.StartDate = Convert.ToDateTime("30-Jun-2017");
                    txtDate.Text = "30-Jun-2017";// Convert.ToDateTime(txtDate.Text).AddDays(-1).ToString("dd-MMM-yyyy");
                }

                if (Session["CookieConnection"].ToString() == "RC411")
                {
                    // Cal_DateTo.EndDate = DateTime.Now;
                    Cal_DateTo.StartDate = Convert.ToDateTime("01-July-2017");
                    //  txtDate.Text = DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");
                }



                commonMethod();
                txtDate.Attributes.Add("readonly", "true");
            }


            Dt = commanclass.FillStyle(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString());
            if (Dt.Rows.Count > 0)
            {
                DataRow dr = Dt.NewRow();
                dr["stylename"] = "- Select -";
                dr["styleid"] = "0";
                Dt.Rows.InsertAt(dr, 0);
                ddl_styleOld.Items.Clear();
                ddl_styleOld.DataSource = Dt;
                ddl_styleOld.DataTextField = "stylename";
                ddl_styleOld.DataValueField = "styleid";
                ddl_styleOld.DataBind();
            }

        }


    }

    void BindTimeCheck()
    {
        //if (Request.QueryString["dep_id"].ToString() == "5" || Request.QueryString["dep_id"].ToString() == "13" || Request.QueryString["dep_id"].ToString() == "94" || Request.QueryString["dep_id"].ToString() == "200" || Request.QueryString["dep_id"].ToString() == "196" || Request.QueryString["dep_id"].ToString() == "166")
        //{
        //    btnopen.Visible = false;
        //    if (DateTime.Now.AddDays(-1).DayOfWeek.ToString() == "Sunday")
        //        txtDate.Text = DateTime.Now.AddDays(-2).ToString("dd-MMM-yyyy");
        //    else
        //        txtDate.Text = DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");
        //         Cal_DateTo.EndDate = DateTime.Now;

        //}
        //else
        //{
        TimeCheckOthers(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString());
        //  }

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
                txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                Cal_DateTo.EndDate = DateTime.Now;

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

                //Cal_DateTo.EndDate = DateTime.Now;
                // Cal_DateTo.StartDate = CDate;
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
            //if (Request.QueryString["Dep_id"].ToString() == "3")
            //{
            //    string str = "Select count(*) from LINKER..IE_Cst_Summary where PlanDate = '" + CDate.ToString("dd-MMM-yyyy") + "' and Department ='CUTTING' and Premises ='" + Session["CookieConnection"].ToString() + "'";
            //    if (SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString() == "0")
            //    {
            //        txtDate.Text = commanclass.GetHoliDays(DateTime.Now.ToString("dd-MMM-yyyy")) == "" ? DateTime.Now.ToString("dd-MMM-yyyy") : DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");

            //        Cal_DateTo.EndDate = commanclass.GetHoliDays(DateTime.Now.ToString("dd-MMM-yyyy")) == "" ? DateTime.Now : DateTime.Now.AddDays(-1);

            //        //Cal_DateTo.EndDate = DateTime.Now;
            //        Cal_DateTo.StartDate = CDate;
            //    }
            //    else
            //    {
            //        CDate = CDate.AddDays(1);
            //        chkHolidayN(CDate);
            //    }
            //}
            //else
            //{
            //}
            txtDate.Text = commanclass.GetHoliDays(DateTime.Now.ToString("dd-MMM-yyyy")) == "" ? DateTime.Now.ToString("dd-MMM-yyyy") : DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");

            Cal_DateTo.EndDate = commanclass.GetHoliDays(DateTime.Now.ToString("dd-MMM-yyyy")) == "" ? DateTime.Now : DateTime.Now.AddDays(-1);

            //Cal_DateTo.EndDate = DateTime.Now;
            Cal_DateTo.StartDate = CDate;

        }
    }
    protected void txtDate_TextChanged(object sender, EventArgs e)
    {
        SetColorForExecute(1);
        ValidDate(txtDate.Text);
        if (lblholidays.Text != "")
        {
            if (DateTime.Parse(txtDate.Text) == DateTime.Parse(lblholidays.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Selected Date Is Holiday Date.Please Choose Another Date');", true);
                txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            }
        }
    }

    void ValidDate(string Dttime)
    {
        string str = "  ";

        str = "Select top 1 Convert(varchar(20), DDate,106) DDate1,DDate from daysList where Holiday = 0  and   DDate <= '" + Dttime + "' ORder By DDate desc";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                Dttime = dtrow["DDate1"].ToString();
            }
        }
        txtDate.Text = Dttime;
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
        // commonMethod();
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
            if (Request.QueryString["dep_id"].ToString() == "5")
                dep_name = "Fabrication";
            else if (Request.QueryString["dep_id"].ToString() == "13")
                dep_name = "Finishing";
            else if (Request.QueryString["dep_id"].ToString() == "94" || Request.QueryString["dep_id"].ToString() == "200" || Request.QueryString["dep_id"].ToString() == "196" || Request.QueryString["dep_id"].ToString() == "166")
            {
                dep_name = "Embroidery";
                if (Request.QueryString["dep_id"].ToString() == "200")
                    ddl_EmbType.SelectedValue = "MACHINE";
            }
            else
                dep_name = lbl_Dept.Text;
            if (Request.QueryString["dep_id"].ToString() == "5" || Request.QueryString["dep_id"].ToString() == "13" || Request.QueryString["dep_id"].ToString() == "222"
                || Request.QueryString["dep_id"].ToString() == "94" || Request.QueryString["dep_id"].ToString() == "200"
                || Request.QueryString["dep_id"].ToString() == "196" || Request.QueryString["dep_id"].ToString() == "166")
            {
                if (Request.QueryString["dep_id"].ToString() == "166" || Request.QueryString["dep_id"].ToString() == "94" || Request.QueryString["dep_id"].ToString() == "200")
                    ddl_EmbType.Visible = true;
                ProdEntry_View.BindGrid(Request.QueryString["Dep_id"].ToString(), dep_name);
                ProdEntry_View.Visible = true;
                gv_EditMain.Visible = false;
            }
            else
            {
                SessionCheck();
                BindGridMain(ddlPremises.SelectedItem.Text, txtDate.Text, dep_name, Request.QueryString["dep_id"].ToString(), lblprocesscode.Text, lblOrdercode.Text, lbl_RecCode.Text);
                ProdEntry_View.Visible = false;
                gv_EditMain.Visible = true;
            }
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
                //if(Request.QueryString["dep_id"].ToString() == "3")


                url = "../../../Reports/Default.aspx?Type=edit&dep_id=" + Request.QueryString["dep_id"].ToString() + "&ProcessName=" + lbl_Dept.Text + "&Jobber=" + jobber + "&ChNo=" + ddl_ChallanNo.SelectedValue + "&Premises=" + Session["CookieConnection"].ToString() + "&Process_code=" + lblprocesscode.Text + "&pr_ordercode=" + lblOrdercode.Text + "&pr_recieveall=" + lbl_RecCode.Text + "&style=" + ddl_style.SelectedValue + "&ChallanType=Fabrication Return";

                //url = "../../Entry/Received/CuttingEntry_SizeWise/DefaultPopup.aspx?Type=edit&dep_id=" + Request.QueryString["dep_id"].ToString() + "&ProcessName=" + lbl_Dept.Text + "&Jobber=" + jobber + "&ChOrdNo=" + ddl_ChallanNo.SelectedValue + "&Premises=" + Session["CookieConnection"].ToString() + "&Process_code=" + lblprocesscode.Text + "&pr_ordercode=" + lblOrdercode.Text + "&pr_recieveall=" + lbl_RecCode.Text + "&style=" + ddl_style.SelectedValue + "";
                // else
                //url = "../../Entry/Received/ProductionEntry_SizeWise/DefaultPopup.aspx?Type=edit&dep_id=" + Request.QueryString["dep_id"].ToString() + "&ProcessName=" + lbl_Dept.Text + "&Jobber=" + jobber + "&ChOrdNo=" + ddl_ChallanNo.SelectedValue + "&Premises=" + Session["CookieConnection"].ToString() + "&Process_code=" + lblprocesscode.Text + "&pr_ordercode=" + lblOrdercode.Text + "&pr_recieveall=" + lbl_RecCode.Text + "&style=" + ddl_style.SelectedValue + "";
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
                dt = commanclass.FillStyle(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString());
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
            FillJobber(commanclass.GetJobberRec(int.Parse(Request.QueryString["dep_id"].ToString())));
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
            paramsToStore[0].Value = comcode;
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
            paramsToStore[5].Value = ddl_styleOld.SelectedValue;
            paramsToStore[6] = new SqlParameter("@dep_id", SqlDbType.VarChar);
            paramsToStore[6].Value = dep_id;
            paramsToStore[7] = new SqlParameter("@process_code", SqlDbType.VarChar);
            paramsToStore[7].Value = ProcessCode;
            paramsToStore[8] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
            paramsToStore[8].Value = OrderCode;
            paramsToStore[9] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
            paramsToStore[9].Value = pr_recievecode;
            dt = SqlData.GetDataSetParameter(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), "Sp_SelecthourWiseprodPlanEntry_new", paramsToStore).Tables[0];
            //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_SelecthourWiseprodPlanEntry_new", paramsToStore).Tables[0];
            ViewState["dt"] = dt;
            gv_EditMain.DataSource = dt;
            gv_EditMain.DataBind();

        }
        catch(Exception e)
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
    #region UnUsed
    //public void BindGridMainOtherProcess(string comcode, string Date, string Department, string dep_id, string ProcessCode, string OrderCode, string pr_recievecode)
    //{
    //    try
    //    {
    //        DataTable dt = new DataTable();
    //        SqlParameter[] paramsToStore = new SqlParameter[10];
    //        paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
    //        paramsToStore[0].Size = 500;
    //        paramsToStore[0].Value = comcode;
    //        paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
    //        paramsToStore[1].Size = 100;
    //        paramsToStore[1].Value = Date;
    //        paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.NVarChar);
    //        paramsToStore[2].Size = 100;
    //        paramsToStore[2].Value = Department;
    //        paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
    //        paramsToStore[3].Size = 100;
    //        paramsToStore[3].Value = "";
    //        paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.VarChar);
    //        paramsToStore[4].Value = "0";
    //        paramsToStore[5] = new SqlParameter("@StyleID", SqlDbType.VarChar);
    //        paramsToStore[5].Value = "0";
    //        paramsToStore[6] = new SqlParameter("@dep_id", SqlDbType.VarChar);
    //        paramsToStore[6].Value = dep_id;
    //        paramsToStore[7] = new SqlParameter("@process_code", SqlDbType.VarChar);
    //        paramsToStore[7].Value = ProcessCode;
    //        paramsToStore[8] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
    //        paramsToStore[8].Value = OrderCode;
    //        paramsToStore[9] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
    //        paramsToStore[9].Value = pr_recievecode;
    //        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_BindPrdReciecveOtherProcess", paramsToStore).Tables[0];
    //        ViewState["dt"] = dt;
    //        gv_EditMain.DataSource = dt;
    //        gv_EditMain.DataBind();

    //    }
    //    catch
    //    {
    //    }
    //}
    //public DataTable BindGridCuttingRecOtherProcess(string compcode, string date, string style, string dep_id, string ProcessCode, string OrderCode, string Rec_Code, string dep_Name)
    //{
    //    DataTable dt = new DataTable();
    //    try
    //    {
    //        SqlParameter[] paramsToStore = new SqlParameter[10];
    //        paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
    //        paramsToStore[0].Size = 500;
    //        paramsToStore[0].Value = compcode;
    //        paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
    //        paramsToStore[1].Size = 100;
    //        paramsToStore[1].Value = date;
    //        paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.NVarChar);
    //        paramsToStore[2].Size = 100;
    //        paramsToStore[2].Value = dep_Name;
    //        paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
    //        paramsToStore[3].Size = 100;
    //        paramsToStore[3].Value = "0";
    //        paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.VarChar);
    //        paramsToStore[4].Value = "0";
    //        paramsToStore[5] = new SqlParameter("@StyleID", SqlDbType.VarChar);
    //        paramsToStore[5].Value = style;
    //        paramsToStore[6] = new SqlParameter("@dep_id", SqlDbType.VarChar);
    //        paramsToStore[6].Value = dep_id;

    //        paramsToStore[7] = new SqlParameter("@process_code", SqlDbType.VarChar);
    //        paramsToStore[7].Value = ProcessCode;

    //        paramsToStore[8] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
    //        paramsToStore[8].Value = OrderCode;

    //        paramsToStore[9] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
    //        paramsToStore[9].Value = Rec_Code;

    //        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_BindPrdReciecveOtherProcess", paramsToStore).Tables[0];

    //    }

    //    catch
    //    {
    //    }
    //    return dt;
    //}
    //public void BindDetail(string Dep_id, string Department)
    //{
    //    //SessionCheck();
    //    //ddlPremises.SelectedItem.Text = Session["CookieConnection"].ToString();
    //    //DataTable dtpcode = new DataTable();
    //    //SqlParameter[] param = new SqlParameter[1];
    //    //param[0] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
    //    //param[0].Value = Dep_id;
    //    //dtpcode = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_getProcess", param).Tables[0];
    //    //if (dtpcode.Rows.Count < 0)
    //    //    return;
    //    //string processcode = string.Empty;
    //    //processcode = dtpcode.Rows[0]["orderAdd"].ToString() + "," + dtpcode.Rows[0]["OrderSub"].ToString();
    //    //lblprocesscode.Text = processcode;
    //    //lblOrdercode.Text = dtpcode.Rows[0]["orderAdd"].ToString();
    //    //lbl_RecCode.Text = dtpcode.Rows[0]["OrderSub"].ToString();
    //   // BindGridMain(ddlPremises.SelectedValue, txtDate.Text, Department, Dep_id, lblprocesscode.Text, lblOrdercode.Text, lbl_RecCode.Text);
    //   // ProdEntry_View.Visible = false;
    //}
    //protected void lnkbtn_BalQty_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        Panel pnlView = (Panel)this.Parent.FindControl("pnlView");
    //        pnlView.Visible = false;
    //        Button btnopen = (Button)this.Parent.FindControl("btnopen");
    //        if (btnopen.Text == "Close")
    //        {
    //            btnopen.Text = "Edit";
    //        }
    //        LinkButton lbkbtn_BalQty = (LinkButton)sender;

    //        GridDataItem gv_Item = (GridDataItem)lbkbtn_BalQty.NamingContainer;
    //        Label lbl_Style = (Label)gv_Item.FindControl("lbl_Style");
    //        Label buyerid = (Label)gv_Item.FindControl("buyerid");
    //        Label lbl_StyleID = (Label)gv_Item.FindControl("lbl_StyleID");
    //        RadComboBox ddl_Premises = (RadComboBox)this.Parent.FindControl("ddlPremises");
    //        Label lbl_ProcessCode = (Label)this.Parent.FindControl("lblprocesscode");
    //        Label lblOrdercode = (Label)this.Parent.FindControl("lblOrdercode");
    //        Label lbl_RecCode = (Label)this.Parent.FindControl("lbl_RecCode");
    //        Label lbl_Dept = (Label)this.Parent.FindControl("lbl_Dept");
    //        TextBox txtDate = (TextBox)this.Parent.FindControl("txtDate");
    //        Label lblkeyNo = (Label)gv_Item.FindControl("lblkeyNo");
    //        //if (Request.QueryString["dep_id"].ToString() == "3")
    //        //{
    //        //DataTable dtcut = BindGridCuttingRec(ddl_Premises.SelectedValue, txtDate.Text, lbl_StyleID.Text, Request.QueryString["dep_id"].ToString(),lbl_ProcessCode.Text,lblOrdercode.Text,lbl_RecCode.Text,lbl_Dept.Text);
    //        //for (int i = 0; i < dtcut.Rows.Count; i++)
    //        //{
    //        //    try
    //        //    {
    //        //        Styles = Styles + lbl_StyleID.Text + ",";
    //        //        ColorIDs = ColorIDs + Convert.ToInt32(dtcut.Rows[i]["ColorId"].ToString()) + ",";
    //        //        PrintIDs = PrintIDs + Convert.ToInt32(dtcut.Rows[i]["PrintId"].ToString()) + ",";
    //        //        StylesPrintColor += lbl_StyleID.Text + "/" + dtcut.Rows[i]["PrintId"].ToString() + "/" + dtcut.Rows[i]["ColorId"].ToString() + ",";
    //        //    }
    //        //    catch
    //        //    {
    //        //    }
    //        //}
    //        //Styles = Styles.TrimEnd(',');
    //        //ColorIDs = ColorIDs.TrimEnd(',');
    //        //PrintIDs = PrintIDs.TrimEnd(',');
    //        //StylesPrintColor = StylesPrintColor.TrimEnd(',');

    //        string url = "../../Entry/Received/ProductionEntry_SizeWise/DefaultPopup.aspx?Type=Size_entry&Styles=" + lbl_StyleID.Text + "&StylesPrintColor=" + StylesPrintColor + "&Color=" + ColorIDs + "&Print=" + PrintIDs + "&Premises=" + ddl_Premises.SelectedValue + "&Department=" + lbl_Dept.Text + "&Date=" + txtDate.Text + "&LineNO=0&Hour=0&Mode=ForSize&Check=1&dep_id=" + Request.QueryString["dep_id"].ToString() + "&Process_code=" + lbl_ProcessCode.Text + "&pr_ordercode=" + lblOrdercode.Text + "&pr_recieveall=" + lbl_RecCode.Text + "&key_number=" + lblkeyNo.Text + "&styleName=" + lbl_Style.Text + "&buyerid=" + buyerid.Text + "";
    //        string s = "window.open('" + url + "', 'mywindow', 'width=1250,height=700,left=30,top=50,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
    //        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    //        //}
    //    }
    //    catch { }
    //}


    //public DataTable BindGridCuttingRec(string compcode, string date, string style, string dep_id, string ProcessCode, string OrderCode, string Rec_Code, string dep_Name)
    //{
    //    DataTable dt = new DataTable();
    //    try
    //    {
    //        SqlParameter[] paramsToStore = new SqlParameter[10];
    //        paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
    //        paramsToStore[0].Size = 500;
    //        paramsToStore[0].Value = compcode;
    //        paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
    //        paramsToStore[1].Size = 100;
    //        paramsToStore[1].Value = date;
    //        paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.NVarChar);
    //        paramsToStore[2].Size = 100;
    //        paramsToStore[2].Value = dep_Name;
    //        paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
    //        paramsToStore[3].Size = 100;
    //        paramsToStore[3].Value = "0";
    //        paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.VarChar);
    //        paramsToStore[4].Value = "0";
    //        paramsToStore[5] = new SqlParameter("@StyleID", SqlDbType.VarChar);
    //        paramsToStore[5].Value = style;
    //        paramsToStore[6] = new SqlParameter("@dep_id", SqlDbType.VarChar);
    //        paramsToStore[6].Value = dep_id;

    //        paramsToStore[7] = new SqlParameter("@process_code", SqlDbType.VarChar);
    //        paramsToStore[7].Value = ProcessCode;

    //        paramsToStore[8] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
    //        paramsToStore[8].Value = OrderCode;

    //        paramsToStore[9] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
    //        paramsToStore[9].Value = Rec_Code;

    //        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_SelecthourWiseprodPlanEntry_new", paramsToStore).Tables[0];

    //    }

    //    catch
    //    {
    //    }
    //    return dt;
    //}
    #endregion

}