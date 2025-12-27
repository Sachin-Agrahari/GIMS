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

public partial class Assets_AssetView : System.Web.UI.Page 
{
    protected void Page_Load(object sender, EventArgs e)
    {

        PrintReport(Session["Query"].ToString(),Request.QueryString["Type"].ToString());
                
    }

    ReportDocument crystalReport = new ReportDocument();


    void PrintReport(string Str, string Type)
    {
        //String Str = "ViewAsset 10,'','','','','','','','','','L-110'";
       
        //String Str = "sp_PrintChallan 'RC-25-COR-15-05-0066'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).Tables[0];

     

         

            crystalReport.Close();
            crystalReport.Dispose();

            crystalReport = new ReportDocument();
            if (Type == "1")
            {
                crystalReport.Load(Server.MapPath("AssetWithBill.rpt"));
            }
            if (Type == "2")
            {
                crystalReport.Load(Server.MapPath("AssetBill.rpt"));
            }
            if (Type == "3")
            {
                crystalReport.Load(Server.MapPath("AssetTag.rpt"));
            }


            crystalReport.SetDatabaseLogon("sa", "Cry$t@L", "192.168.41.19", ConfigurationManager.AppSettings["DBName"].ToString());

            crystalReport.SetDataSource(dt);

           
        
        crystalReport.ExportToHttpResponse(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, 
    Response, true, "AssetDetails");

            //CrystalReportViewer1.ReportSource = crystalReport;
            //CrystalReportViewer1.RefreshReport();

        

            

           // crystalReport.Close();
         //  crystalReport.Dispose();
        
    }


        protected void CrystalReportViewer1_Unload(object sender, EventArgs e)
        {
            
            crystalReport.Close();
            crystalReport.Dispose();
        }
        protected void Page_Unload(object sender, EventArgs e)
        {
            if (crystalReport != null)
            {
                crystalReport.Close();
                crystalReport.Dispose();
            }
        }

}

