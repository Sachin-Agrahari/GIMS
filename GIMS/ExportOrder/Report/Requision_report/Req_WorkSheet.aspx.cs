using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_Requision_report_Req_WorkSheet : System.Web.UI.Page
{
    private ReportDocument ReportGen;
    string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
    string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
    string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
    string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    public static void BindReport()
    {
        ExportOrder_Report_Requision_report_Req_WorkSheet foo = new ExportOrder_Report_Requision_report_Req_WorkSheet();

        try
        {

            string LoginName = "";
            if (foo.Session["LoginName"] != null)
                LoginName = foo.Session["LoginName"].ToString();

            string CompanyUnit = "";
            if (foo.Session["CompanyUnit"] != null)
                CompanyUnit = foo.Session["CompanyUnit"].ToString();
            string CompanyName = "";
            if (foo.Session["CompanyName"] != null)
                CompanyName = foo.Session["CompanyName"].ToString();

            string str = "Select * from VwBuyStReqDtl where StyleNo='001-19W11236'";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


            foo.ReportGen = new ReportDocument();
        

            foo.ReportGen.Load(foo.Server.MapPath("../../../Reports/ReqBuyStl.rpt"));
            foo.ReportGen.SetDatabaseLogon(foo.DBUser, foo.DBPassword, foo.DBServer, foo.DBName);           
            foo.ReportGen.Database.Tables[0].SetDataSource(ds.Tables[0]);

            //foo.ReportGen.Database.Tables["Premises"].SetDataSource(ds.Tables[1]);
            //foo.ReportGen.Database.Tables["GRN"].SetDataSource(ds.Tables[2]);

            //foo.ReportGen.SetParameterValue("tod1", minLavel);
            //foo.ReportGen.SetParameterValue("tod2", maxLavel);
            //foo.ReportGen.SetParameterValue("SubLedger", "");
            //foo.ReportGen.SetParameterValue("Selection", "");
            //foo.ReportGen.SetParameterValue("Alias", "");
            //foo.ReportGen.SetParameterValue("PrintBy", LoginName);
            //foo.ReportGen.SetParameterValue("ReportPath", "");


            foo.ConvertPDF();

        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','Inventory checkList Report')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);

        }
    }
    public void ConvertPDF()
    {
        #region Report Print Part


        System.IO.Stream oStream = null;
        byte[] byteArray = null;
        oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
        byteArray = new byte[oStream.Length];
        oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
        Response.ClearContent();
        Response.ClearHeaders();
        Response.ContentType = "application/pdf";
        Response.BinaryWrite(byteArray);
        Response.Flush();

        //   Response.Close();
        ReportGen.Close();
        ReportGen.Dispose();

        #endregion
    }
}