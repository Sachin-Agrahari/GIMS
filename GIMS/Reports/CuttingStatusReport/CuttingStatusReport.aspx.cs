using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Web;
using Microsoft.ApplicationBlocks.Data;


public partial class Reports_CuttingStatusReport_CuttingStatusReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            PrintReport(GetDataForReport());
        }

    }

    public void PrintReport(DataTable dt)
    {
        ReportDocument crystalReport = new ReportDocument();
        crystalReport.Load(Server.MapPath("CutStatusReport.rpt"));
        crystalReport.SetDatabaseLogon("sa", "Cry$t@L", "192.168.41.19", "VGEMS2005");
        crystalReport.SetDataSource(dt);
       // CrystalReportViewer1.SelectionFormula = "{CORDER.Ch_Ord_Dt}=DateTime('" + DateTime.Now.ToString("dd-MMM-yyyy") + "')";
        CrystalReportViewer1.ReportSource = crystalReport;
        crystalReport.SetParameterValue("@DateOn", DateTime.Now.ToString("dd-MMM-yyyy"));
        crystalReport.SetParameterValue("@Compcode", "GG236");
        crystalReport.SetParameterValue("@Head", Session["CompanyName"].ToString());
        crystalReport.SetParameterValue("@Fparty", "1");

        crystalReport.SetParameterValue("@TS5", "Gg198");
        crystalReport.SetParameterValue("@TS6", "GG236");
        crystalReport.SetParameterValue("@TS7", "Gg225");
        crystalReport.SetParameterValue("@TS8", "Gg239");
        crystalReport.SetParameterValue("@TS9", "GI108");

        CrystalReportViewer1.RefreshReport();
    }

    public DataTable GetDataForReport()
    {
        DataTable dt = new DataTable();
        SqlParameter[] param = new SqlParameter[2];

        param[0] = new SqlParameter("@DateOn", SqlDbType.VarChar);
        param[0].Value = "21-Jul-2015";
        param[1] = new SqlParameter("@Compcode", SqlDbType.VarChar);
        param[1].Value = "Gg236";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_OLCuttingStatusReport", param).Tables[0];
        return dt;
    }
    protected void Page_UnLoad(object sender, EventArgs e)
    {

        CrystalReportViewer1.Dispose();
        
        GC.Collect();

    }

}