using System;
using System.Data;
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
public partial class ProductionNew_View_Received_Default : System.Web.UI.Page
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
            lbl_Dept.Text = cclass.GetProcess_Name(Request.QueryString["Dep_Id"].ToString());
            ////if (ddlPremises.SelectedValue == "All")
            ////{
            ////    ddlPremises.SelectedValue = Session["CookieConnection"].ToString();
            ////}
            ////Permission = 1;
            ////DataTable Dt = new DataTable();
            ////if (Request.QueryString["Dep_id"].ToString() !=null)
            ////{
            ////Dt = a.GetPremises(Request.QueryString["Dep_id"].ToString());
            ////ddlPremises.DataSource = Dt;
            ////ddlPremises.DataTextField = "PREMISES";
            ////ddlPremises.DataValueField = "CompCode";
            ////ddlPremises.DataBind();
         
            //ddlPremises.SelectedItem.Text = Session["CookieConnection"].ToString();
            //if (DateTime.Now.AddDays(-1).DayOfWeek.ToString() == "Sunday")
            //    txtDate.Text = DateTime.Now.AddDays(-2).ToString("dd-MMM-yyyy");
            //else
            //    txtDate.Text = DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");
            //TimeCheck(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString());
            //if (ddlPremises.SelectedItem.Text == "All")
            //{
            //        BindView();
            //}
        }
       
    }
    //public void TimeCheck(string Dept, string Premises)
    //{
    //    DataTable dt = cclass.GetTimeCheck(Dept, Premises);
    //    if (dt.Rows.Count > 0)
    //    {
    //        if (dt.Rows[0]["TimeCheck"].ToString().ToUpper() == "Y")
    //        {
    //            DateTime CDate = DateTime.Now.AddDays(-(int.Parse(dt.Rows[0]["AddDays"].ToString())));
    //            chkHoliday(CDate);
    //        }
    //        else
    //        {
    //            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
    //            Cal_DateTo.EndDate = DateTime.Now;

    //        }
    //    }
    //}

    //void chkHoliday(DateTime CDate)
    //{
    //    string holidays = string.Empty;
    //    holidays = cclass.GetHoliDays(CDate.ToString("dd-MMM-yyyy"));
    //    string endTime = "3:00 PM";
    //    if (holidays != "")
    //    {
    //        DataTable dtholi = cclass.HoliDays(CDate.ToString("dd-MMM-yyyy"));
    //        if (dtholi.Rows.Count>0)
    //        {
              
    //         lblholidays.Text = dtholi.Rows[0]["Holidays"].ToString();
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
    //        if (Request.QueryString["dep_id"].ToString()=="5")
    //        {
    //           endTime = "11:00 AM";
    //        }
    //        else
    //        {
    //            endTime = "3:00 PM";
    //        }
    //        string startTime = DateTime.Now.ToString("h:mm:ss tt");
    //        TimeSpan duration = DateTime.Parse(endTime).Subtract(DateTime.Parse(startTime));
    //        if (duration <= TimeSpan.Parse("00:00:00"))
    //        {
    //            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
    //            Cal_DateTo.EndDate = DateTime.Now;
    //            Cal_DateTo.StartDate = DateTime.Now;
    //        }
    //        else
    //        {
    //            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
    //            Cal_DateTo.EndDate = DateTime.Now;
    //            Cal_DateTo.StartDate = CDate;
    //        }    
    //    }
    //}
    //public void BindView()
    //{
    //    Is_LastEvent = 0;
    //    if (ddlPremises.SelectedItem.Text == "All")
    //    {
    //        Is_LinePlanFirstVisit = "Yes";
    //        Is_LineAvalibilityFirstVisit = "Yes";
    //    }
    //    SetColorForExecute(0);
    //    commonMethod(); 
    //}
    #region Methods : Bind Detail
    //public void BindGrid()
    //{
    //    Session["ActiveBtn"] = "Detail";
    //    lbl_Dept.Text = cclass.GetProcess_Name(Request.QueryString["Dep_Id"].ToString());
    //    string dep_name = string.Empty;
    //    lbl_Dept.Visible = true;
    //        try
    //        {
    //            BindProcessCode(Request.QueryString["dep_id"].ToString());
    //            if (Request.QueryString["dep_id"].ToString() == "5" )
    //            {
    //                dep_name = "Fabrication";
    //                ProdEntry_View.BindGrid(Request.QueryString["Dep_id"].ToString(), dep_name);
    //                Style_ViewUc2.Visible = false;
    //                ProdEntry_View.Visible = true;   
    //            }
    //            else if (Request.QueryString["dep_id"].ToString() == "13")
    //            {
    //                dep_name = "Finishing";
    //                ProdEntry_View.BindGrid(Request.QueryString["Dep_id"].ToString(), dep_name);
    //                Style_ViewUc2.Visible = false;
    //                ProdEntry_View.Visible = true;
    //            }
    //            else if (Request.QueryString["dep_id"].ToString() == "94")
    //            {
    //                dep_name = "Embroidery";
    //                ProdEntry_View.BindGrid(Request.QueryString["Dep_id"].ToString(), dep_name);
    //                Style_ViewUc2.Visible = false;
    //                ProdEntry_View.Visible = true;
    //            }
              
    //            else
    //            {
    //                dep_name = lbl_Dept.Text;
    //                BindDetail(Request.QueryString["dep_id"].ToString(), dep_name);
    //            }
               
    //           // ProdEntry_View.BindGrid(Request.QueryString["Dep_id"].ToString(), dep_name);
              
    //        }
    //        catch
    //        {
    //        }
    //    }
       


    #endregion
    //public void SetColorForExecute(int Status)
    //{

    //    if (Status == 1)
    //    {
    //        BtnView.BackColor = System.Drawing.Color.OrangeRed;
          
    //    }
    //    else
    //    {
    //        BtnView.BackColor = System.Drawing.Color.WhiteSmoke;
    //    }
    //}
   
    //protected void ddlPremises_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    //{
    //   // BindGrid();
    //  //  commonMethod();
    //    SetColorForExecute(1);
    //}
    //protected void ddlDepart_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    //{
    //    SetColorForExecute(1);
    //}
    //protected void txtDate_TextChanged(object sender, EventArgs e)
    //{
    //    SetColorForExecute(1);
    //    if (lblholidays.Text !="")
    //    {
    //        if (DateTime.Parse(txtDate.Text) == DateTime.Parse(lblholidays.Text))
    //        {
    //            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Selected Date Is Holiday Date.Please Choose Another Date');", true);
    //            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
    //        }
    //    }
    //}
    //protected void BtnView_Click(object sender, EventArgs e)
    //{
    //    //BindGrid();
    //    commonMethod();
    //    SetColorForExecute(0);
    //    DataTable DCom = new DataTable();
    //    DCom = a.GetCompName(Session["CookieConnection"].ToString());
    //    pnlView.Visible = false;
    //    btnopen.Text = "Edit";
    //}
    protected void ddl_Type_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
    {
      //  commonMethod();
    }
    //protected void commonMethod()
    //{
    //    BindGrid();
    //}
    //public void BindDetail(string Dep_id,string Department)
    //{
    //    DataTable dtpcode = new DataTable();
    //    SqlParameter[] param = new SqlParameter[1];
    //    param[0] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
    //    param[0].Value = Dep_id;
    //    dtpcode = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_getProcess", param).Tables[0];
    //    if (dtpcode.Rows.Count < 0)
    //        return;
    //    string processcode = string.Empty;
    //    processcode = dtpcode.Rows[0]["orderAdd"].ToString() + "," + dtpcode.Rows[0]["OrderSub"].ToString();
    //    lblprocesscode.Text = processcode;
    //    lblOrdercode.Text = dtpcode.Rows[0]["orderAdd"].ToString();
    //    lbl_RecCode.Text = dtpcode.Rows[0]["OrderSub"].ToString();
    //    Style_ViewUc2.BindGridMain(ddlPremises.SelectedValue, txtDate.Text, Department, Dep_id, processcode, dtpcode.Rows[0]["orderAdd"].ToString(), dtpcode.Rows[0]["OrderSub"].ToString());
    //    Style_ViewUc2.Visible = true;
    //    ProdEntry_View.Visible = false;  
    //}
    //protected void ddl_Jobber_SelectedIndexChanged(object sender, EventArgs e)
    //{
    ////    if (ddl_Jobber.SelectedValue != "0")
    ////    BindOrderNo();
    //     if (ddl_Jobber.SelectedValue!="0")
    //    {
    //        if (ddl_style.SelectedValue!="0")
    //        {
    //            DataTable dt = new DataTable();
    //            dt = cclass.FillOrderNo(ddl_style.SelectedValue, ddl_Jobber.SelectedValue, Request.QueryString["dep_id"].ToString());
    //            DataRow dr = dt.NewRow();
    //            dr["Ch_Ord_No"] = "- Select -";
    //            dt.Rows.InsertAt(dr, 0);
    //            ddl_ChallanNo.Items.Clear();
    //            ddl_ChallanNo.DataTextField = "Ch_Ord_No";
    //            ddl_ChallanNo.DataValueField = "Ch_Ord_No";
    //            ddl_ChallanNo.DataSource = dt;
    //            ddl_ChallanNo.DataBind();  
    //        }
    //        else if (ddl_style.SelectedValue=="0")
    //        {
    //            BindOrderNo();
    //        }
         


    //    }
    //         else if(ddl_Jobber.SelectedValue=="0")
    //     {
    //         ddl_ChallanNo.Items.Clear();
    //         DataTable dtchalan = cclass.FillDefaultChallanNo(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString());
    //         if (dtchalan.Rows.Count > 0)
    //         {
    //             DataRow dr = dtchalan.NewRow();
    //             dr["Ch_Ord_No"] = "- Select -";
    //             dtchalan.Rows.InsertAt(dr, 0);
    //             ddl_ChallanNo.Items.Clear();
    //             ddl_ChallanNo.DataTextField = "Ch_Ord_No";
    //             ddl_ChallanNo.DataValueField = "Ch_Ord_No";
    //             ddl_ChallanNo.DataSource = dtchalan;
    //             ddl_ChallanNo.DataBind();
    //         }
    //     }

    //    else
    //    {
    //        ddl_ChallanNo.Items.Clear();
    //    }
    //}
    //protected void ddl_ChallanNo_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //   //try
    //   //{
    //   //    if (ddl_ChallanNo.SelectedValue != "- Select -")
    //   //    {

    //   //        string url = string.Empty;
    //   //        url = "../../Entry/Received/ProductionEntry_SizeWise/DefaultPopup.aspx?Type=edit&dep_id=" + Request.QueryString["dep_id"].ToString() + "&ProcessName=" + lbl_Dept.Text + "&Jobber=" + ddl_Jobber.SelectedValue + "&ChOrdNo=" + ddl_ChallanNo.SelectedValue + "&Premises=" + ddlPremises.SelectedValue + "&Process_code=" + lblprocesscode.Text + "&pr_ordercode=" + lblOrdercode.Text + "&pr_recieveall=" + lbl_RecCode.Text + "";
    //   //        string s = "window.open('" + url + "', 'popup_window322ippedDetai', 'width=1310,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1' );";
    //   //        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    //   //    }
    //   //}
    //   //catch { }
    //    try
    //    {
    //        if (ddl_ChallanNo.SelectedValue != "- Select -")
    //        {
    //            string jobber = "";
    //            if (ddl_Jobber.SelectedValue == "0")
    //            {
    //                DataTable dt = cclass.GetJobberCodeBasedOnChallan(ddl_ChallanNo.SelectedValue, Request.QueryString["dep_id"].ToString());
    //                if (dt.Rows.Count > 0)
    //                {
    //                    jobber = dt.Rows[0]["Id"].ToString();
    //                }
    //            }
    //            else
    //            {
    //                jobber = ddl_Jobber.SelectedValue;
    //            }
    //            string url = string.Empty;
    //            url = "../../Entry/Received/ProductionEntry_SizeWise/DefaultPopup.aspx?Type=edit&dep_id=" + Request.QueryString["dep_id"].ToString() + "&ProcessName=" + lbl_Dept.Text + "&Jobber=" + jobber + "&ChOrdNo=" + ddl_ChallanNo.SelectedValue + "&Premises=" + ddlPremises.SelectedValue + "&Process_code=" + lblprocesscode.Text + "&pr_ordercode=" + lblOrdercode.Text + "&pr_recieveall=" + lbl_RecCode.Text + "&style="+ddl_style.SelectedValue+"";
    //            string s = "window.open('" + url + "', 'popup_window322ippedDetai', 'width=1310,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1' );";
    //            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    //        }
    //    }
    //    catch { }
       
    //}
    //protected void btnopen_Click(object sender, EventArgs e)
    //{
    //    //if (pnlView.Visible == true)
    //    //{
    //    //    pnlView.Visible = false;
    //    //    btnopen.Text = "Edit";
    //    //}

    //    //else
    //    //{
    //    //    pnlView.Visible = true;
    //    //    btnopen.Text = "Close";
    //    //}

    //    //if (pnlView.Visible == true)
    //    //{

    //    //    FillJobber(cclass.GetJobber(int.Parse(Request.QueryString["dep_id"].ToString())));
    //    //    ddl_ChallanNo.Items.Clear();
    //    //}
    //    if (pnlView.Visible == true)
    //    {
    //        pnlView.Visible = false;
    //        btnopen.Text = "Edit";
    //    }

    //    else
    //    {
    //        pnlView.Visible = true;
    //        btnopen.Text = "Close";
    //    }

    //    if (pnlView.Visible == true)
    //    {
    //        SessionCheck();
    //        try
    //        {
    //            DataTable dt = new DataTable();
    //            dt = cclass.FillStyle(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString());
    //            if (dt.Rows.Count > 0)
    //            {
    //                DataRow dr = dt.NewRow();
    //                dr["stylename"] = "- Select -";
    //                dr["styleid"] = "0";
    //                dt.Rows.InsertAt(dr, 0);
    //                ddl_style.Items.Clear();
    //                ddl_style.DataSource = dt;
    //                ddl_style.DataTextField = "stylename";
    //                ddl_style.DataValueField = "styleid";
    //                ddl_style.DataBind();
    //            }
    //        }
    //        catch { }
    //        FillJobber(cclass.GetJobberRec(int.Parse(Request.QueryString["dep_id"].ToString())));
    //        ddl_ChallanNo.Items.Clear();
    //        DataTable dtchalan = cclass.FillDefaultChallanNo(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString());
    //        if (dtchalan.Rows.Count > 0)
    //        {
    //            DataRow dr = dtchalan.NewRow();
    //            dr["Ch_Ord_No"] = "- Select -";
    //            dtchalan.Rows.InsertAt(dr, 0);
    //            ddl_ChallanNo.Items.Clear();
    //            ddl_ChallanNo.DataTextField = "Ch_Ord_No";
    //            ddl_ChallanNo.DataValueField = "Ch_Ord_No";
    //            ddl_ChallanNo.DataSource = dtchalan;
    //            ddl_ChallanNo.DataBind();
    //        }
    //    }

    //}
    #region Methods
    //void FillJobber(string jobType)
    //{

    //    SqlParameter[] param = new SqlParameter[1];
    //    param[0] = new SqlParameter("@jobtype", SqlDbType.VarChar);
    //    param[0].Value = jobType;
    //    DataTable dt = new DataTable();
    //    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_FillJobber", param).Tables[0];
    //    if (dt.Rows.Count > 0)
    //        ddl_Jobber.DataTextField = "NAME";
    //    ddl_Jobber.DataValueField = "ptyName";
    //    ddl_Jobber.DataSource = dt;
    //    ddl_Jobber.DataBind();

    //}
    //void BindOrderNo()
    //{
    //    try
    //    {
    //        if (Session.Count == 0)
    //        {
    //            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Session Expired!Please Re-Login To continue');", true);
    //            return;
    //        }
    //        DataTable dt = cclass.GetOrderNo(Session["CookieConnection"].ToString(), int.Parse(ddl_Jobber.SelectedValue), Request.QueryString["dep_id"].ToString());
    //        if (dt.Rows.Count > 0)
    //        {
    //            DataRow dr = dt.NewRow();
    //            dr["Ch_Ord_No"] = "- Select -";
    //            dt.Rows.InsertAt(dr, 0); 
    //            ddl_ChallanNo.Items.Clear();
    //            ddl_ChallanNo.DataTextField = "Ch_Ord_No";
    //            ddl_ChallanNo.DataValueField = "Ch_Ord_No";
    //            ddl_ChallanNo.DataSource = dt;
    //            ddl_ChallanNo.DataBind();
    //        }
    //    }
    //    catch { }
    //}
    //void BindProcessCode(string Dep_id)
    //{
    //    DataTable dtpcode = new DataTable();
    //    SqlParameter[] param = new SqlParameter[1];
    //    param[0] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
    //    param[0].Value = Dep_id;
    //    dtpcode = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_getProcess", param).Tables[0];
    //    if (dtpcode.Rows.Count < 0)
    //        return;
    //    string processcode = string.Empty;
    //    processcode = dtpcode.Rows[0]["orderAdd"].ToString() + "," + dtpcode.Rows[0]["OrderSub"].ToString();
    //    lblprocesscode.Text = processcode;
    //    lblOrdercode.Text = dtpcode.Rows[0]["orderAdd"].ToString();
    //    lbl_RecCode.Text = dtpcode.Rows[0]["OrderSub"].ToString();
    //    if (ddlPremises.SelectedValue == "All")
    //    {
    //        ddlPremises.SelectedValue = Session["CookieConnection"].ToString();
    //    }
    //    else
    //    {
    //        ddlPremises.SelectedValue = Session["CookieConnection"].ToString();
    //    }
    //}
    #endregion
    //protected void ddl_style_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (ddl_style.SelectedValue != "0")
    //    {
    //        DataTable dt = cclass.FillJobberEditMode(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString(), ddl_style.SelectedValue);
    //        if (dt.Rows.Count > 0)
    //        {
    //            ddl_Jobber.DataSource = dt;
    //            ddl_Jobber.DataTextField = "NAME";
    //            ddl_Jobber.DataValueField = "Id";
    //            ddl_Jobber.DataBind();
    //        }
    //        ddl_ChallanNo.Items.Clear();
    //        DataTable dtchallan = cclass.FillChallanNoBasedStyle(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString(), ddl_style.SelectedValue);
    //        if (dtchallan.Rows.Count > 0)
    //        {
    //            DataRow dr = dtchallan.NewRow();
    //            dr["Ch_Ord_No"] = "- Select -";
    //            dtchallan.Rows.InsertAt(dr, 0);
    //            ddl_ChallanNo.Items.Clear();
    //            ddl_ChallanNo.DataTextField = "Ch_Ord_No";
    //            ddl_ChallanNo.DataValueField = "Ch_Ord_No";
    //            ddl_ChallanNo.DataSource = dtchallan;
    //            ddl_ChallanNo.DataBind();
    //        }
    //    }
    //    else if (ddl_style.SelectedValue == "0")
    //    {
    //        FillJobber(cclass.GetJobber(int.Parse(Request.QueryString["dep_id"].ToString())));
    //        ddl_ChallanNo.Items.Clear();
    //        DataTable dtchalan = cclass.FillDefaultChallanNo(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString());
    //        if (dtchalan.Rows.Count > 0)
    //        {
    //            DataRow dr = dtchalan.NewRow();
    //            dr["Ch_Ord_No"] = "- Select -";
    //            dtchalan.Rows.InsertAt(dr, 0);
    //            ddl_ChallanNo.Items.Clear();
    //            ddl_ChallanNo.DataTextField = "Ch_Ord_No";
    //            ddl_ChallanNo.DataValueField = "Ch_Ord_No";
    //            ddl_ChallanNo.DataSource = dtchalan;
    //            ddl_ChallanNo.DataBind();
    //        }
    //    }
    //}
    void SessionCheck()
    {
        if (Session.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Session Expired!Please Re-Login To continue');", true);
            return;
        }
    }
    protected void Cal_DateTo_PreRender(object sender, EventArgs e)
    {

      
    }
 
}