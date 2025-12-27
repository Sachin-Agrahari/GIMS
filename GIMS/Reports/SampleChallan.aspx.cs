using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_SampleChallan : System.Web.UI.Page
{
    protected static Queue reportQueue = new Queue();
    // ReportDocument TPTDoc = new ReportDocument();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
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

            BindCheckList();

           // System.Threading.Thread.Sleep(5000);

            BindReport();
        }
        //else
        //  {
        //  BindReport();
        // }
        //TPTDoc.ExportToDisk(ExportFormatType.PortableDocFormat, @"D:\IssueChallanNew.pdf");

        // TPTDoc.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, true, "ExportedReport");

    }
    public DataSet GetData()
    {

        DataSet dt = new DataSet();
        string str = " Sp_Ol_SampleChallanReport '" + Request.QueryString["ChallanNo"].ToString() + "','" + Request.QueryString["Compcode"].ToString() + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        return dt;
    }
    protected void CrystalReportViewer2_Unload(object sender, EventArgs e)
    {      

        //    if (TPTDoc != null)
        //    {
        //        TPTDoc.Close();
        //        TPTDoc.Dispose();
        //    }
    }
    protected void Page_Unload(object sender, EventArgs e)
    {
        //CrystalDecisions.CrystalReports.Engine.ReportDocument crReportDocument = new ReportDocument();

        //crReportDocument = ReportFactory.GetReport(crReportDocument.GetType());

       // GetReport(CrystalReportSource1.ReportDocument.GetType());

        //CrystalReportSource1.ReportDocument.Close();
        //CrystalReportSource1.ReportDocument.Dispose();
        //GC.Collect();
        //GC.WaitForPendingFinalizers();

        //reportQueue.Enqueue(CrystalReportSource1.ReportDocument);

        //if (reportQueue.Count > 5)
        //    ((ReportDocument)reportQueue.Dequeue()).Close();

        //CrystalDecisions.CrystalReports.Engine.ReportDocument crReportDocument = new ReportDocument();

        //GetReport(crReportDocument.GetType());

        //if (TPTDoc != null)
        //{
        //    TPTDoc.Close();
        //    TPTDoc.Dispose();
        //}
    }

    protected static ReportClass CreateReport(Type reportClass)
    {
        object report = Activator.CreateInstance(reportClass);
        reportQueue.Enqueue(report);
        return (ReportClass)report;
    }

    public static void GetReport(Type reportClass)
    {
        //75 is my print job limit.
        if (reportQueue.Count > 5) ((ReportDocument)reportQueue.Dequeue()).Close();

        object report = Activator.CreateInstance(reportClass);
        reportQueue.Enqueue(report);

      //  return CreateReport(reportClass);
    }


    protected void chprint_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindReport();
    }
    public void BindCheckList()
    {
        //string str = "Select * From Print_Type Where Print_For = 'Issue_Acc' And Isnull(CompCode,'') = '' Order by Top_Down";
        //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        //chprint.DataTextField = "Print_Type";
        //chprint.DataValueField = "Top_Down";
        //chprint.DataSource = dt;
        //chprint.DataBind();
        //chprint.Items.FindByValue("1").Selected = true;
        //chprint.Items.FindByValue("2").Selected = true;

    }
    public void BindReport()
    {
        DataSet dt = GetData();
        DataTable copyDataTable;
        copyDataTable = dt.Tables[0].Copy();
        copyDataTable.Rows.Clear();

        int count = 0;
        string s1 = "";
        string s2 = "";

        string[] ReportType = Request.QueryString["ReportType"].ToString().Split(',');
        for (int j = 0; j < ReportType.Length; j++)
        {
            if (s1 == "")
                s1 = ReportType[j];
            else if (s2 == "")
                s2 = ReportType[j];

            if (s1 != "" && s2 != "")
            {
                ++count;
                foreach (DataRow MyDataRow in dt.Tables[0].Select())
                {
                    MyDataRow["PPage"] = count;
                    MyDataRow["LText"] = s1;
                    MyDataRow["RText"] = s2;
                    copyDataTable.ImportRow(MyDataRow);
                }
                s1 = "";
                s2 = "";
            }
        }

        if (s1 != "" && s2 == "")
        {
            ++count;
            foreach (DataRow MyDataRow in dt.Tables[0].Select())
            {
                MyDataRow["PPage"] = count;
                MyDataRow["LText"] = s1;
                MyDataRow["RText"] = s2;
                copyDataTable.ImportRow(MyDataRow);
            }
            s1 = "";
            s2 = "";
        }

        //ReportDocument crReport = new ReportDocument();

        //reportQueue.Enqueue(crReport);      

        if (reportQueue.Count > 5)
            ((ReportDocument)reportQueue.Dequeue()).Close();

        //crReport = new ReportDocument();
        CrystalReportSource1.ReportDocument.Load(Server.MapPath("SampleChallan.rpt"));

        string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
        string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
        string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
        string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

        CrystalReportSource1.ReportDocument.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
        CrystalReportSource1.ReportDocument.Subreports[0].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
        CrystalReportSource1.ReportDocument.Subreports[1].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

        CrystalReportSource1.ReportDocument.Database.Tables[0].SetDataSource(copyDataTable);
        CrystalReportSource1.ReportDocument.Database.Tables[1].SetDataSource(dt.Tables[1]);
        CrystalReportSource1.ReportDocument.Database.Tables[2].SetDataSource(dt.Tables[2]);
        CrystalReportSource1.ReportDocument.Database.Tables[3].SetDataSource(dt.Tables[3]);


        CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[0].SetDataSource(copyDataTable);
        CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[1].SetDataSource(dt.Tables[1]);
        CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[2].SetDataSource(dt.Tables[2]);
        CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[3].SetDataSource(dt.Tables[3]);

        CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[0].SetDataSource(copyDataTable);
        CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[1].SetDataSource(dt.Tables[1]);
        CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[2].SetDataSource(dt.Tables[2]);
        CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[3].SetDataSource(dt.Tables[3]);

        CrystalReportSource1.ReportDocument.SetParameterValue("COPY_NAME", "Gate Copy");
        CrystalReportSource1.ReportDocument.SetParameterValue("COPY_NAME1", "Gate Copy");


        CrystalReportSource1.ReportDocument.SetParameterValue("COPY_NAME_1", "Gate Copy", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("SubLedger_1", "No", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());

        CrystalReportSource1.ReportDocument.SetParameterValue("COPY_NAME_2", "Gate Copy", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("SubLedger_2", "No", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());

        reportQueue.Enqueue(CrystalReportSource1.ReportDocument);

        General.CreateReportLog(CrystalReportSource1.ReportDocument.FileName);

        CrystalReportSource1.ReportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

        CrystalReportSource1.ReportDocument.Close();
        CrystalReportSource1.ReportDocument.Dispose();
        //GC.Collect();        
        //GC.WaitForPendingFinalizers();      

    }
}