using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;
using Microsoft.ApplicationBlocks.Data;
using System.Data;

public partial class Production_New_Default_Production : System.Web.UI.Page
{
    
    #region Web Service
    GGWebService a = new GGWebService();
    CommanClass cclass = new CommanClass();
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            FillProdType();
        }
        
    }
    protected void ddl_Job_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_Job.SelectedValue!="0")
        {
            TimeCheck(ddl_Job.SelectedValue, Session["CookieConnection"].ToString());
            DataTable Dt = new DataTable();
            Dt = cclass.GetPremises(ddl_Job.SelectedValue);
            ddlPremises.DataSource = Dt;
            ddlPremises.DataTextField = "PREMISES";
            ddlPremises.DataValueField = "CompCode";
            ddlPremises.DataBind();
            ddlPremises.SelectedValue = Session["CookieConnection"].ToString();
            ddl_Mode.SelectedValue = "1";
            btnShow_Click(new object(), new EventArgs());
            
           
        }
    }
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

    protected void ddl_Type_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_Type.SelectedValue != "---Select---")
        {
            string str = string.Empty;
            str="select CODE,JOB from  JOBCODE where Process_type='"+ddl_Type.SelectedValue+"' order by JOB";
            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if(dt.Rows.Count>0)
            {
                ddl_Job.DataTextField = "JOB";
                ddl_Job.DataValueField = "CODE";
                ddl_Job.DataSource = dt;
                ddl_Job.Items.Clear();
                DataRow dr = dt.NewRow();
                dr["JOB"] = "---Select---";
                dt.Rows.InsertAt(dr, 0);
                ddl_Job.DataBind();
            }
        }
        else
        {

        }
    }
    void FillProdType()
    {
      
        string str = string.Empty;
        str = "select distinct process_Type from JOBCODE order by Process_type";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if(dt.Rows.Count>0)
        {
            ddl_Type.DataTextField = "Process_Type";
            ddl_Type.DataValueField = "Process_Type";
            ddl_Type.DataSource = dt;
            DataRow dr = dt.NewRow();
            dr["Process_Type"] = "---Select---";
            dt.Rows.InsertAt(dr, 0);
            ddl_Type.Items.Clear();
            ddl_Type.DataBind();

        }
        // SqlHelper

    }
    protected void btnShow_Click(object sender, EventArgs e)
    {
        try
        {
            //string url = string.Empty;
            //if (ddl_Type.SelectedValue == "Order" && ddl_Type.SelectedValue != "---Select---" && ddl_Job.SelectedValue != "0")
            //{
            //    url = "View/Order/default.aspx?dep_id=" + ddl_Job.SelectedValue + "";

            //}
            //else
            //{
            //    url = "View/Received/default.aspx?dep_id=" + ddl_Job.SelectedValue + "";
            //}
            //string s = "window.open('" + url + "', 'mywindow', 'width=1400,height=1000,left=30,top=50,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
            //Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
            //Default_OrdUC.Visible = true;
            if (ddl_Type.SelectedValue == "Order" && ddl_Type.SelectedValue != "---Select---" && ddl_Job.SelectedValue != "0")
            {
                BindGrid();
            }
        }
        catch { }
    }
    #region Methods : Bind Detail
    public void BindGrid()
    {
        lbl_Dept.Text = cclass.GetProcess_Name(ddl_Job.SelectedValue);
        // lbl_Dept.Text = Request.QueryString["dep_name"].ToString();
        lbl_Dept.Visible = true;
        try
        {
            ordUc.Visible = true;
            ordUc.BindGrid(ddl_Job.SelectedValue, lbl_Dept.Text);
        }
        catch
        {
        }

    }

    #endregion
    protected void ddl_Mode_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_Mode.SelectedValue!="0")
            {
                if(ddl_Mode.SelectedValue=="2")
                {

                }

            }
        }
        catch { }
    }
}