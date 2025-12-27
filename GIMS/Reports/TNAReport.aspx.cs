using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Report_TNAReport : System.Web.UI.Page
{
    ReportDocument TPTDoc = new ReportDocument();
    protected void Page_Load(object sender, EventArgs e)
    {
        string KeyNo = "";
        string Buyer = "";
        string Styles = "";
        string BillNo = "";
        string BillDate = "";
        string PoProcessTypes = "";
        string CompCode = "";
        string Prodno = "";
        string Temp_Type = "";

        if (Request.QueryString["KeyNo"] != null)
            KeyNo = Request.QueryString["KeyNo"].ToString();

        if (Request.QueryString["Style"] != null)
            Styles = Request.QueryString["Style"].ToString();


        if (Request.QueryString["CompCode"] != null)
            CompCode = Request.QueryString["CompCode"].ToString();

        if (Request.QueryString["Temp_Type"] != null)
            Temp_Type = Request.QueryString["Temp_Type"].ToString();

       // BindReport(KeyNo);
        BindTnAReport(KeyNo, Styles, Temp_Type);
    }
    public void BindTnAReport(string KeyNo, string Styles, string Temp_Type)
    {
        if (Request.QueryString["Login"] != null)
        {
            Session["LoginName"] = Request.QueryString["Login"].ToString();
            Session["CompanyName"] = Request.QueryString["CompName"].ToString();
            Session["CookieConnection"] = Request.QueryString["CookieConnection"].ToString();
        }
        else
        {
            string Reportportno = ConfigurationManager.AppSettings["Reportportno"].ToString();
            string Login = Session["LoginName"].ToString();
            string CompName = Session["CompanyName"].ToString();
            string CookieConnection = Session["CookieConnection"].ToString();
            string url = Reportportno + Request.RawUrl + "&Login=" + Login + "&CompName=" + CompName + "&CookieConnection=" + CookieConnection;
            Response.Redirect(url);
        }  

        string LoginName = Session["LoginName"].ToString();
        DataSet ds = GetData1(KeyNo, Styles, Temp_Type);

        CrystalReportSource2.ReportDocument.Load(Server.MapPath("RptMerStatus.rpt"));
        

        string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
        string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
        string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
        string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

        CrystalReportSource2.ReportDocument.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

        try
        {
            CrystalReportSource2.ReportDocument.Database.Tables[0].SetDataSource(ds.Tables[0]);
            CrystalReportSource2.ReportDocument.Database.Tables[1].SetDataSource(ds.Tables[1]);
            CrystalReportSource2.ReportDocument.Database.Tables[2].SetDataSource(ds.Tables[2]);
            CrystalReportSource2.ReportDocument.Database.Tables[3].SetDataSource(ds.Tables[3]);
            CrystalReportSource2.ReportDocument.Database.Tables[4].SetDataSource(ds.Tables[4]);
            CrystalReportSource2.ReportDocument.Database.Tables[5].SetDataSource(ds.Tables[5]);

            CrystalReportSource2.ReportDocument.Database.Tables[6].SetDataSource(ds.Tables[6]);
            CrystalReportSource2.ReportDocument.Database.Tables[7].SetDataSource(ds.Tables[7]);
            CrystalReportSource2.ReportDocument.Database.Tables[8].SetDataSource(ds.Tables[8]);
            CrystalReportSource2.ReportDocument.Database.Tables[9].SetDataSource(ds.Tables[9]);
            CrystalReportSource2.ReportDocument.Database.Tables[10].SetDataSource(ds.Tables[10]);
            CrystalReportSource2.ReportDocument.Database.Tables[11].SetDataSource(ds.Tables[11]);
            CrystalReportSource2.ReportDocument.Database.Tables[12].SetDataSource(ds.Tables[12]);
            CrystalReportSource2.ReportDocument.Database.Tables[13].SetDataSource(ds.Tables[13]);
            CrystalReportSource2.ReportDocument.Database.Tables[14].SetDataSource(ds.Tables[14]);
            CrystalReportSource2.ReportDocument.Database.Tables[15].SetDataSource(ds.Tables[15]);
            CrystalReportSource2.ReportDocument.Database.Tables[16].SetDataSource(ds.Tables[16]);


            CrystalReportSource2.ReportDocument.Subreports["company1.rpt"].Database.Tables[0].SetDataSource(ds.Tables[17]);
            CrystalReportSource2.ReportDocument.Subreports["DEL_STATUS.RPT"].Database.Tables[0].SetDataSource(ds.Tables[19]);
            CrystalReportSource2.ReportDocument.Subreports["DEL_STATUS.RPT - 01"].Database.Tables[0].SetDataSource(ds.Tables[20]);
            CrystalReportSource2.ReportDocument.Subreports["FPCQ.RPT"].Database.Tables[0].SetDataSource(ds.Tables[20]);
            CrystalReportSource2.ReportDocument.Subreports["ACCESSORY - 01"].Database.Tables[0].SetDataSource(ds.Tables[21]);
            CrystalReportSource2.ReportDocument.Subreports["ACCESSORY"].Database.Tables[0].SetDataSource(ds.Tables[22]);
            CrystalReportSource2.ReportDocument.Subreports["FABRIC"].Database.Tables[0].SetDataSource(ds.Tables[23]);


            CrystalReportSource2.ReportDocument.SetParameterValue("PrintBy", LoginName);
            CrystalReportSource2.ReportDocument.SetParameterValue("Location", "1");
            CrystalReportSource2.ReportDocument.SetParameterValue("First_Mode", "1");
            CrystalReportSource2.ReportDocument.SetParameterValue("Sort_Status", "1");
            CrystalReportSource2.ReportDocument.SetParameterValue("Mer_filter", "1");


            General.CreateReportLog(CrystalReportSource2.ReportDocument.FileName);

            CrystalReportSource2.ReportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");
            CrystalReportSource2.ReportDocument.Close();
            CrystalReportSource2.ReportDocument.Dispose();
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
        catch
        {

        }
    }

    public void BindReport(string KeyNo, string Temp_Type)
        //  CrystalReportSource1.ReportDocument = null;
    {
        string LoginName = Session["LoginName"].ToString();

        DataSet dsMain = GetData1(KeyNo, "", Temp_Type);

        TPTDoc.Load(Server.MapPath("RptMerStatus.rpt"));

        // TPTDoc.Database.Tables[0].SetDataSource(dsMain);

        string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
        string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
        string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
        string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

        TPTDoc.RecordSelectionFormula = "{ORDERWISE.KEY_NO} = '" + KeyNo + "'";

        //TPTDoc.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
        setDbInfo(TPTDoc, DBServer, DBName, DBUser, DBPassword);

        // CrystalReportViewer2.ReportDocument.Database.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

        ////////TPTDoc.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

        ////////TPTDoc.Subreports[0].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
        ////////TPTDoc.Subreports[1].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
        ////////TPTDoc.Subreports[2].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
        ////////TPTDoc.Subreports[3].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
        ////////TPTDoc.Subreports[4].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
        ////////TPTDoc.Subreports[5].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

        //  CrystalReportViewer2.ReportSource = TPTDoc;        

        TPTDoc.SetParameterValue("PrintBy", LoginName);
        TPTDoc.SetParameterValue("Location", "1");
        TPTDoc.SetParameterValue("First_Mode", "1");
        TPTDoc.SetParameterValue("Sort_Status", "1");
        TPTDoc.SetParameterValue("Mer_filter", "1");

        General.CreateReportLog(TPTDoc.FileName);
        //  CrystalReportViewer2.SelectionFormula = "{ORDERWISE.KEY_NO} = '" + KeyNo + "'";

        ///   TPTDoc.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");
    }

    protected void setDbInfo(ReportDocument rpt, string ServerName, string DatabaseName, string UserName, string Password)
    {
        TableLogOnInfo logoninfo = new TableLogOnInfo();
        foreach (CrystalDecisions.CrystalReports.Engine.Table t in rpt.Database.Tables)
        {
            logoninfo = t.LogOnInfo;
            logoninfo.ReportName = rpt.Name;
            logoninfo.ConnectionInfo.ServerName = ServerName;
            logoninfo.ConnectionInfo.DatabaseName = DatabaseName;
            logoninfo.ConnectionInfo.UserID = UserName;
            logoninfo.ConnectionInfo.Password = Password;
            logoninfo.TableName = t.Name;
            t.ApplyLogOnInfo(logoninfo);
            t.Location = t.Name;
        }
    }

    public DataSet GetData1(string KeyNo, string Styles, string Temp_Type)
    {
        DataSet ds = new DataSet();
        try
        {
            string str = "OL_SPBindTNAEntryReport '" + KeyNo + "','" + Styles + "','" + Temp_Type + "'";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        }
        catch
        {
        }
        return ds;
    }

    protected void CrystalReportViewer2_Unload(object sender, EventArgs e)
    {
        TPTDoc.Dispose();
    }
    protected void Page_Unload(object sender, EventArgs e)
    {
        TPTDoc.Dispose();
    }
}