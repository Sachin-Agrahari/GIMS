using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_CommonReport : System.Web.UI.Page
{
    #region initialize Report Document And Load Event
    ReportDocument crystalReport = new ReportDocument();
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

            // System.Diagnostics.Process.Start(@"C:\Windows\System32\iisreset.exe");

            GetReportInfo();
            //   BindLandScapeReport();
        }

    }
    #endregion
    #region Bind LandScape Report
    public void BindLandScapeReport(string RepName, string[] SubRepName, string[] Parameter, string[] SubRepParam, string SelFormula, string ProcName, string[] Proc_Param, string[] MainRepTable, string[] SubRepTable
        )
    {
        string StrParam = "";
        for (int j = 0; j < Proc_Param.Length; j++)
        {
            if (Request.QueryString[j] != null)
            {
                StrParam += "'" + Request.QueryString[j] + "',";
            }
        }
        StrParam = StrParam.TrimEnd(',');

        DataSet ds = new DataSet();
        string str = ProcName + " " + StrParam;
        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


        string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
        string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
        string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
        string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

        ReportDocument crystalReport = new ReportDocument();


        if (Request.QueryString["Type"] != null)
        {
            if (Request.QueryString["Type"].ToString() == "E")
                crystalReport.Load(Server.MapPath("Export_Order_Design.rpt"));
            else if (Request.QueryString["Type"].ToString() == "D")
                crystalReport.Load(Server.MapPath("Export_Order_Design_Pattern.rpt"));            
            else
                crystalReport.Load(Server.MapPath("Export_Order_Pattern.rpt"));
        }           
        else
            crystalReport.Load(Server.MapPath("Export_Order_Sample.rpt"));
        //crystalReport.Load(Server.MapPath(RepName + ".rpt"));

        crystalReport.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

        int CountrepTable = 0;
        for (int M = int.Parse(MainRepTable[0]); M <= int.Parse(MainRepTable[1]); M++)
        {
            crystalReport.Database.Tables[CountrepTable].SetDataSource(ds.Tables[M]);
            CountrepTable += 1;
        }

        int CountData = int.Parse(SubRepTable[0]);

     
            for (int j = 0; j < SubRepName.Length; j++)
            {
                crystalReport.Subreports[SubRepName[j]].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                crystalReport.Subreports[SubRepName[j]].Database.Tables[0].SetDataSource(ds.Tables[CountData]);
                CountData += 1;
            }
        

        for (int j = 0; j < Parameter.Length; j++)
        {
            crystalReport.SetParameterValue(Parameter[j], ds.Tables[0].Rows[0][Parameter[j]]);
        }

        // crystalReport.RecordSelectionFormula = SelFormula.Replace("@", "SO-15-0026");
        General.CreateReportLog(crystalReport.FileName);

        Response.Clear();

        //string physicalFolder = Server.MapPath("~/TempPDF/");

        //System.IO.DirectoryInfo di = new DirectoryInfo(physicalFolder);

        //foreach (FileInfo file in di.GetFiles())
        //{
        //    if (file.Name.Contains("SampleOrder"))
        //        file.Delete();
        //}
        //string filepath = Server.MapPath("~/TempPDF/SampleOrder" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf");
        ////  string filepath = Path.Combine(Path.GetTempPath(), DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf");
        //crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, filepath);
        //FileInfo fileinfo = new FileInfo(filepath);
        //Response.AddHeader("Content-Disposition", "inline;filenam=demo.pdf");
        //Response.ContentType = "application/pdf";
        //Response.WriteFile(fileinfo.FullName);


        crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

        //GC.Collect();
        //crystalReport = null;
        //GC.WaitForPendingFinalizers();
    }
    #endregion
    #region Bind Potrait Report
    public void BindPotraitReport(string RepName, string[] SubRepName, string[] Parameter, string[] SubRepParam, string SelFormula, string ProcName, string[] Proc_Param, string[] MainRepTable, string[] SubRepTable
     )
    {
        string StrParam = "";
        for (int j = 0; j < Proc_Param.Length; j++)
        {
            if (Request.QueryString[j] != null)
            {
                StrParam += "'" + Request.QueryString[j] + "',";
            }
        }
        StrParam = StrParam.TrimEnd(',');

        DataSet ds = new DataSet();
        string str = ProcName + " " + StrParam;
        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


        ds.Tables[1].Columns.Add("PPage", typeof(int));
        ds.Tables[1].Columns.Add("LText", typeof(string));
        ds.Tables[1].Columns.Add("RText", typeof(string));


        DataTable copyDataTable;
        copyDataTable = ds.Tables[1].Copy();
        copyDataTable.Rows.Clear();

        int count = 0;
        string s1 = "";
        string s2 = "";

        string[] ReportType = Request.QueryString["PrintCopy"].ToString().Split(',');
        for (int j = 0; j < ReportType.Length; j++)
        {
            if (s1 == "")
                s1 = ReportType[j];
            else if (s2 == "")
                s2 = ReportType[j];

            if (s1 != "" && s2 != "")
            {
                ++count;
                foreach (DataRow MyDataRow in ds.Tables[1].Select())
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
            foreach (DataRow MyDataRow in ds.Tables[1].Select())
            {
                MyDataRow["PPage"] = count;
                MyDataRow["LText"] = s1;
                MyDataRow["RText"] = s2;
                copyDataTable.ImportRow(MyDataRow);
            }
            s1 = "";
            s2 = "";
        }

        DataSet dsNew = new DataSet();

        for (int T = 0; T < ds.Tables.Count; T++)
        {
            if (T == 1)
            {
                dsNew.Tables.Add(copyDataTable);
            }
            else
            {
                DataTable dtX = new DataTable();
                dtX = ds.Tables[T];

                // dsNew.Tables.Add(dtX);
            }
        }



        string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
        string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
        string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
        string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

        ReportDocument crystalReport = new ReportDocument();
        crystalReport.Load(Server.MapPath(RepName + ".rpt"));

        crystalReport.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

        int CountrepTable = 0;
        for (int M = int.Parse(MainRepTable[0]); M <= int.Parse(MainRepTable[1]); M++)
        {
            crystalReport.Database.Tables[CountrepTable].SetDataSource(dsNew.Tables[M]);
            CountrepTable += 1;
        }

        int CountData = int.Parse(SubRepTable[0]);

        for (int j = 0; j < SubRepName.Length; j++)
        {
            crystalReport.Subreports[SubRepName[j]].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            crystalReport.Subreports[SubRepName[j]].Database.Tables[0].SetDataSource(dsNew.Tables[CountData]);
            CountData += 1;
        }

        for (int j = 0; j < Parameter.Length; j++)
        {
            crystalReport.SetParameterValue(Parameter[j], dsNew.Tables[0].Rows[0][Parameter[j]]);
        }

        // crystalReport.RecordSelectionFormula = SelFormula.Replace("@", "SO-15-0026");


        Response.Clear();

        string physicalFolder = Server.MapPath("~/TempPDF/");

        System.IO.DirectoryInfo di = new DirectoryInfo(physicalFolder);

        foreach (FileInfo file in di.GetFiles())
        {
            if (file.Name.Contains("SampleOrder"))
                file.Delete();
        }
        string filepath = Server.MapPath("~/TempPDF/SampleOrder" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf");
        //  string filepath = Path.Combine(Path.GetTempPath(), DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf");
        crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, filepath);
        FileInfo fileinfo = new FileInfo(filepath);
        Response.AddHeader("Content-Disposition", "inline;filenam=demo.pdf");
        Response.ContentType = "application/pdf";
        Response.WriteFile(fileinfo.FullName);


        // crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

        crystalReport.Close();
        crystalReport.Dispose();
    }
    #endregion
    #region Un Load Event
    protected void Page_Unload(object sender, EventArgs e)
    {
        if (crystalReport != null)
        {
            crystalReport.Close();
            crystalReport.Dispose();
            GC.Collect();
            crystalReport = null;
            GC.WaitForPendingFinalizers();
        }
    }
    #endregion
    #region Get Report Information
    public void GetReportInfo()
    {
        string RepType = "1";
        DataTable dt = new DataTable();
        string str = "Select * from Ol_ReportMaster where id='" + RepType + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        string[] SubRepName = new string[20];
        string RepName = dt.Rows[0]["Report_Name"].ToString();
        SubRepName = dt.Rows[0]["SubRepName"].ToString().Split('@');

        string[] Parameter = new string[20];
        string[] SubRepParam = new string[200];
        Parameter = dt.Rows[0]["Rep_Parameter"].ToString().Split('@');
        SubRepParam = dt.Rows[0]["SubRep_Parameter"].ToString().Split('@');
        string[] Proc_Param = new string[20];
        string SelFormula = dt.Rows[0]["Selection_Formula"].ToString();
        Proc_Param = dt.Rows[0]["Proc_Param"].ToString().Split('@');
        string ProcName = dt.Rows[0]["Procedure_name"].ToString();
        string[] MainRepTable = new string[20];
        MainRepTable = dt.Rows[0]["MainRepTable"].ToString().Split('@');
        string[] SubRepTable = new string[20];
        SubRepTable = dt.Rows[0]["SubRepTable"].ToString().Split('@');
        // BindPotraitReport(RepName, SubRepName, Parameter, SubRepParam, SelFormula, ProcName, Proc_Param, MainRepTable, SubRepTable);
        BindLandScapeReport(RepName, SubRepName, Parameter, SubRepParam, SelFormula, ProcName, Proc_Param, MainRepTable, SubRepTable);

    }
    #endregion
}