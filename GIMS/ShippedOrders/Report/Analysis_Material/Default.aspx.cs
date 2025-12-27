using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShippedOrders_Report_Analysis_Material_Default : System.Web.UI.Page
{
    void Page_PreInit(Object sender, EventArgs e)
    {
        if (Request.QueryString["ChangeMasterPage"] != null)
        {
            if (Request.QueryString["ChangeMasterPage"].ToString() == "true")
                this.MasterPageFile = "~/Dashboard/MasterPage_Blank.master";
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            TxtFromDate.Text = Request.QueryString["FDate"] == null ?  DateTime.Now.AddDays(-20).ToString("dd-MMM-yyyy") : Request.QueryString["FDate"] ;
            TxtToDate.Text = Request.QueryString["Todate"]== null ?  DateTime.Now.ToString("dd-MMM-yyyy") :  Request.QueryString["Todate"];
            HFDate.Value = Request.QueryString["FDate"] == null ? DateTime.Now.AddDays(-20).ToString("dd-MMM-yyyy") : Request.QueryString["FDate"];
            HTdate.Value = Request.QueryString["Todate"] == null ? DateTime.Now.ToString("dd-MMM-yyyy") : Request.QueryString["Todate"];
            HKeys.Value = Request.QueryString["Key_number"];
            BindReport();
            HKeys.Value = "";
        }
    }

    protected void DDLSchedule_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindReport();

    }

    public void BindReport()
    {
        string Fdate = HFDate.Value;
        string Tdate = HTdate.Value;
        MaterialAnalysisUC1.BindReport(Fdate, Tdate, int.Parse(DDLSchedule.SelectedValue), HKeys.Value, int.Parse(DDlReportType.SelectedValue));
    }
  

    #region Date change event
    protected void TxtFromDate_TextChanged(object sender, EventArgs e)
    {

        HFDate.Value = TxtFromDate.Text;
        HTdate.Value = TxtToDate.Text;

        BindReport();
    }
    protected void TxtToDate_TextChanged(object sender, EventArgs e)
    {
        HFDate.Value = TxtFromDate.Text;
        HTdate.Value = TxtToDate.Text;
        BindReport();
    }
    #endregion
    protected void BtnExecute_Click(object sender, EventArgs e)
    {
        string Fdate = TxtFromDate.Text;
        string Tdate = TxtToDate.Text;
        MaterialAnalysisUC1.BindReport(Fdate, Tdate, int.Parse(DDLSchedule.SelectedValue), HKeys.Value, int.Parse(DDlReportType.SelectedValue));
    }

    protected void DDlReportType_SelectedIndexChanged(object sender, EventArgs e)
    {

    } 


    protected void Button2_Click(object sender, EventArgs e)
    {
        MaterialAnalysisUC1.ExporttoExcel();
    }
}