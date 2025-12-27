using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShippedOrders_Report_MaterialAnalysis_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            HFDate.Value = Request.QueryString["FDate"];
            HTdate.Value = Request.QueryString["Todate"];
            HKeys.Value = Request.QueryString["Key_number"];
            BindReport();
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
        MaterialAnalysisUC1.BindReport(Fdate, Tdate, int.Parse(DDLSchedule.SelectedValue), HKeys.Value);
    }
}