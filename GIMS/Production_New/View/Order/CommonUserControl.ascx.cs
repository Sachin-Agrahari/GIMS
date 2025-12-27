using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
//using ServiceReference1;
using Microsoft.ApplicationBlocks.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Reflection;
using System.Data;

public partial class Production_New_View_Order_CommonUserControl : System.Web.UI.UserControl
{
    #region Globle
    int Permission = 1;
    #endregion
    #region Web Service
    GGWebService CompDet = new GGWebService();
    CommanClass commanclass = new CommanClass();
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        
        if(!IsPostBack)
        {
            DataTable Dt = new DataTable();
        //    Dt = CompDet.GetPremises(Request.QueryString["dep_id"].ToString());
            Dt=commanclass.GetPremises(Request.QueryString["dep_id"].ToString());
            ddlPremises.DataSource = Dt;
            ddlPremises.DataTextField = "PREMISES";
            ddlPremises.DataValueField = "CompCode";

            ddlPremises.DataBind();

            SessionCheck();
          //  TimeCheck(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString());
            BindTimeCheck();
            Label lbl_Dept = (Label)this.Parent.FindControl("lbl_Dept");
            BindGrid(Request.QueryString["dep_id"].ToString(), lbl_Dept.Text);
            txtDate.Attributes.Add("readonly", "true");

            if (Convert.ToDateTime(txtDate.Text).DayOfWeek.ToString() == "Sunday")
                txtDate.Text = Convert.ToDateTime(txtDate.Text).AddDays(-1).ToString("dd-MMM-yyyy");

         

       
        }

       // txtDate.Enabled = false;
        if (Session["CookieConnection"].ToString() == "GG411")
        {
            Cal_DateTo.EndDate = Convert.ToDateTime("30-Jun-2017");
            Cal_DateTo.StartDate = Convert.ToDateTime("30-Jun-2017");
            txtDate.Text = "30-Jun-2017";  //Convert.ToDateTime(txtDate.Text).AddDays(-1).ToString("dd-MMM-yyyy");
        }

        //if (Session["CookieConnection"].ToString() == "RC411")
        //{
        //    Cal_DateTo.EndDate = DateTime.Now;
        //    Cal_DateTo.StartDate = DateTime.Now;
        //}
        //txtDate.Text = "30-Jun-2017";
    }

    #region BindView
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

    protected void txtDate_TextChanged(object sender, EventArgs e)
    {
        try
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

        catch { }
    }

    protected void ddlDepart_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        SetColorForExecute(1);
    }

    protected void BtnView_Click(object sender, EventArgs e)
    {
        Label lbl_Dept = (Label)this.Parent.FindControl("lbl_Dept");
        BindGrid(Request.QueryString["dep_id"].ToString(), lbl_Dept.Text);
        SetColorForExecute(0);
        pnlView.Visible = false;
        btnopen.Text = "Edit";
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
    void SessionCheck()
    {
        if (Session.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Session Expired!Please Re-Login To continue');", true);
            return;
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

    void BindOrderNo()
    {
        try
        {
            SessionCheck();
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

    protected void ddl_Jobber_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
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
        else
        {
            ddl_ChallanNo.Items.Clear();
        }
        }
        catch { }
    }
    protected void ddlPremises_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
      
    }
    protected void ddl_ChallanNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_ChallanNo.SelectedValue != "- Select -")
        {
            SessionCheck();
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
            Label lbl_Dept = (Label)this.Parent.FindControl("lbl_Dept");
           // ../../Entry/Order/Production_Order_Style_Wise_Entry/DefaultPopup.aspx
            url = "../../Entry/Order/Production_Order_Style_Wise_Entry/DefaultPopup.aspx?edit=edit&Dept=" + Request.QueryString["dep_id"].ToString() + "&ProcessName=" + lbl_Dept.Text + "&Jobber=" + jobber + "&challanNo=" + ddl_ChallanNo.SelectedValue + "&Premises=" + Session["CookieConnection"].ToString() + "&style=" + ddl_style.SelectedValue + "";
            string s = "window.open('" + url + "', 'popup_window322ippedDetai', 'width=1310,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1' );";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }
    }

    protected void ddl_style_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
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
        }
        catch { }
    }
    #endregion

    #region TimeCheck
    //public void TimeCheck(string Dept, string Premises)
    //{
    //    DataTable dt = commanclass.GetTimeCheckOthers(Dept, Premises);
    //    if (dt.Rows.Count > 0)
    //    {
    //        if (dt.Rows[0]["TimeCheck_Others"].ToString().ToUpper() == "Y")
    //        {
    //            DateTime CDate = DateTime.Now.AddDays(-(int.Parse(dt.Rows[0]["AddDays"].ToString())));
    //            chkHoliday(CDate);
    //        }
    //        else
    //        {
    //            DateTime CDate = DateTime.Now;
    //            chkHoliday(CDate);
 
    //        }
    //    }
    //}
    //void chkHoliday(DateTime CDate)
    //{
    //    string holidays = string.Empty;
    //    holidays = commanclass.GetHoliDays(CDate.ToString("dd-MMM-yyyy"));
    //    if (holidays != "")
    //    {
    //        DataTable dtholi = commanclass.HoliDays(CDate.ToString("dd-MMM-yyyy"));
    //        if (dtholi.Rows.Count > 0)
    //        {

    //            lblholidays.Text = dtholi.Rows[0]["Holidays"].ToString();
    //        }
    //        else
    //        {
    //            lblholidays.Text = lblholidays.Text + "," + dtholi.Rows[0]["Holidays"].ToString();
    //        }
    //        CDate = CDate.AddDays(-1);
    //        chkHoliday(CDate);
    //    }
    //    else
    //    {
    //        txtDate.Text = CDate.ToString("dd-MMM-yyyy");
    //        Cal_DateTo.EndDate = DateTime.Now;
    //        Cal_DateTo.StartDate = CDate;
    //    }
    //}
    #endregion

    #region MainBind
    public DataTable GetData(string CompCode, string Date, string Depart,string styleId)
    {
            DataTable dtRecipie = null;
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@chOrderDate", SqlDbType.VarChar);
            param[0].Value = Date;
            param[1] = new SqlParameter("@processId", SqlDbType.VarChar);
            param[1].Value = Depart;
            param[2] = new SqlParameter("@StyleId", SqlDbType.VarChar);
            param[2].Value = styleId;
            param[3] = new SqlParameter("@loginPremises", SqlDbType.VarChar);
            param[3].Value = CompCode;
            dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectOrderDetail_new", param).Tables[0];
            return dtRecipie;
    }
    public DataTable GetDataAll(string CompCode, string Date, string Depart, string styleId)
    {

        SqlParameter[] ParamCode = new SqlParameter[1];
        ParamCode[0] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
        ParamCode[0].Value = Depart;
        DataTable dtCode = new DataTable();
        dtCode = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_getProcess", ParamCode).Tables[0];
        if (dtCode.Rows.Count>0)
        {  }
        DataTable dtRecipie = null;
        SqlParameter[] param = new SqlParameter[6];
        param[0] = new SqlParameter("@chOrderDate", SqlDbType.VarChar);
        param[0].Value = Date;
        param[1] = new SqlParameter("@processId", SqlDbType.VarChar);
        param[1].Value = Depart;
        param[2] = new SqlParameter("@StyleId", SqlDbType.VarChar);
        param[2].Value = styleId;
        param[3] = new SqlParameter("@loginPremises", SqlDbType.VarChar);
        param[3].Value = CompCode;
        param[4] = new SqlParameter("@ProcessOrderCode", SqlDbType.VarChar);
        param[4].Value = dtCode.Rows[0]["OrderAdd"].ToString();   //commanclass.GetProcessType(int.Parse(Depart));
        param[5] = new SqlParameter("@ProcesssubCode", SqlDbType.VarChar);
        param[5].Value = dtCode.Rows[0]["orderSub"].ToString();
        dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectOrderDetail_All", param).Tables[0];
        return dtRecipie;
    }
    public DataTable BindGridCuttingTop(string comcode, string Date, string dep_id)
    {
       
            DataTable dt = new DataTable();
            SqlParameter[] paramsToStore = new SqlParameter[4];
            paramsToStore[0] = new SqlParameter("@Dept", SqlDbType.NVarChar);
            paramsToStore[0].Value = dep_id;
            paramsToStore[1] = new SqlParameter("@compcode", SqlDbType.VarChar);
            paramsToStore[1].Value = comcode;
            paramsToStore[2] = new SqlParameter("@style", SqlDbType.NVarChar);
            paramsToStore[2].Value = "0";
            paramsToStore[3] = new SqlParameter("@Date", SqlDbType.VarChar);
            paramsToStore[3].Value = Date;
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_CuttingTop", paramsToStore).Tables[0];
            return dt;
    }
    #endregion
    void FillStyle(DataTable dt)
    {
           RadComboBox ddlStyle = (RadComboBox)this.Parent.FindControl("ddlStyle");
           DataTable dt_uniqe = new DataTable();
           dt_uniqe = dt.DefaultView.ToTable(true, "StyleName");
           DataTable dt_Sn = new DataTable();
            dt_Sn = dt.DefaultView.ToTable(true, "StyleNo");
            dt_uniqe.Merge(dt_Sn);
           ddlStyle.DataTextField = "StyleNo";
           ddlStyle.DataValueField = "StyleName";
          ddlStyle.DataSource = dt_uniqe;
          ddlStyle.DataBind();
    }
    protected void gv_ProdHourEntry_ItemDataBound(object sender, GridItemEventArgs e)
    {

    }
    protected void gv_ProdHourEntry_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {
        DataTable dt = (DataTable)ViewState["olddt"];
        gv_ProdHourEntry.DataSource = dt;
       // lnkbtn_BalQty_Click(new object(), new EventArgs());
    }
    protected void lnkbtn_BalQty_Click(object sender, EventArgs e)
    {
        Panel pnlView = (Panel)this.Parent.FindControl("pnlView");
        pnlView.Visible = false;
        Button btnopen = (Button)this.Parent.FindControl("btnopen");
       if (btnopen.Text=="Close")
       {
           btnopen.Text = "Edit";
       }
       Label lbl_Dept = (Label)this.Parent.FindControl("lbl_Dept");
       if( lbl_Dept.Text.ToUpper() !="CUTTING ORDER")
       changeHeaderText(commanclass.GetProcessNameAgainstOrder(int.Parse(Request.QueryString["dep_id"].ToString())));
    }
    protected void gv_ProdHourEntry_PageIndexChanged(object source, GridPageChangedEventArgs e)
    {
        gv_ProdHourEntry.CurrentPageIndex = e.NewPageIndex;
        DataTable dt = (DataTable)ViewState["olddt"];
        gv_ProdHourEntry.DataSource = dt;
        gv_ProdHourEntry.DataBind();
    }
    #region BindGrid
    public void BindGrid(string Dep_id,string Dep_Name)
    {
       // ddlPremises.SelectedValue = Session["CookieConnection"].ToString();
        try
        {
            DataTable Dtt = new DataTable();
            Permission = 1;
            ddlPremises.SelectedItem.Text = Session["CookieConnection"].ToString();
            if (Dep_id == "2" || Dep_id == "27")
            {
                Dtt = GetData(ddlPremises.SelectedItem.Text, txtDate.Text, Dep_id, "0");
                DataTable dt = commanclass.GetSizeType(Dtt.Rows[0]["KeyNo"].ToString());
                lblsizeType.Text = dt.Rows[0]["SIZE_TYPE"].ToString();  
            }
           else if (Dep_id=="493" || Dep_id=="494")
            {
                Dtt = BindGridCuttingTop(ddlPremises.SelectedItem.Text, txtDate.Text, Dep_id);
            }
            else
            {
                Dtt = GetDataAll(ddlPremises.SelectedItem.Text, txtDate.Text, Dep_id, "0");
            }
            //Call Production Order Page  
            if (Dtt.Rows.Count>0)
            {
                gv_ProdHourEntry.DataSource = Dtt;
                ViewState["olddt"] = Dtt;
                ViewState["Dep_Name"] = Dep_Name;
                gv_ProdHourEntry.DataBind();         
            }
            else
            {
                DataTable dt = new DataTable();
                gv_ProdHourEntry.DataSource = dt;
                gv_ProdHourEntry.DataBind();
            }
       
        }
        catch { }
    }
    #endregion
    void changeHeaderText( string Prod_name)
    {
            GridHeaderItem headerItem = gv_ProdHourEntry.MasterTableView.GetItems(GridItemType.Header)[0] as GridHeaderItem;
            headerItem["BOQty"].Text =Prod_name + " QUANTITY";
            headerItem["Production_Qty"].Text = ViewState["Dep_Name"].ToString() + "   QUANTITY";
    }
    protected void gv_ProdHourEntry_PreRender(object sender, EventArgs e)
    {
        try
        {
            Label lbl_Dept = (Label)this.Parent.FindControl("lbl_Dept");
            //DropDownList ddl_Job = (DropDownList)this.Parent.FindControl("ddl_Job");

            if (lbl_Dept.Text.ToUpper() != "CUTTING ORDER" && lbl_Dept.Text.ToUpper() != "CUTTING ORDER (TOP)" && lbl_Dept.Text.ToUpper() != "CUTTING ORDER (SIZE SET)")
            {
                string str = GetRecNameAgainstOrder(Request.QueryString["dep_id"].ToString());
                // string str = GetRecNameAgainstOrder(ddl_Job.SelectedValue);
                foreach (GridColumn col in gv_ProdHourEntry.Columns)
                {
                    if (col.UniqueName == "BOQty")
                        col.HeaderText = str;
                    if (col.UniqueName == "Production_Qty")
                        col.HeaderText = ViewState["Dep_Name"].ToString() + "   QUANTITY";
                }
                gv_ProdHourEntry.Rebind();
            }
        }
        catch { }
    }
    string GetRecNameAgainstOrder(string JobCode)
    {
        string Proc_name = string.Empty;
        try
        {
            DataTable dt = new DataTable();
            string str = string.Empty;
            str = "GetRecNameAgaintOrder '" + JobCode + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];     
            if (dt.Rows.Count>0)
            {
                Proc_name = dt.Rows[0]["Job"].ToString();
            }
        }
        catch { }
        return Proc_name;
    }

    void BindTimeCheck()
    {
    
        TimeCheckOthers(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString());
  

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

        if (Session["CookieConnection"].ToString() == "GG411")
        {
            Cal_DateTo.EndDate = DateTime.Now.AddDays(-1);
            Cal_DateTo.StartDate = DateTime.Now.AddDays(-1);
        }

        if (Session["CookieConnection"].ToString() == "RC411")
        {
            Cal_DateTo.EndDate = DateTime.Now;
            Cal_DateTo.StartDate = DateTime.Now;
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
            txtDate.Text = commanclass.GetHoliDays(DateTime.Now.ToString("dd-MMM-yyyy")) == "" ? DateTime.Now.ToString("dd-MMM-yyyy") : DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");

            Cal_DateTo.EndDate = commanclass.GetHoliDays(DateTime.Now.ToString("dd-MMM-yyyy")) == "" ? DateTime.Now : DateTime.Now.AddDays(-1);

            //Cal_DateTo.EndDate = DateTime.Now;
            Cal_DateTo.StartDate = CDate;
        }
    }
}