using CrystalDecisions.CrystalReports.Engine;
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

public partial class Reports_BudgetingReport : System.Web.UI.Page
{
    General objGen = new General();
    ReportDocument TPTDoc = new ReportDocument();
    protected void Page_Load(object sender, EventArgs e)
    {
        string KeyNo = "";
        string CompCode = "";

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

        if (Request.QueryString["KeyNo"] != null)
            KeyNo = Request.QueryString["KeyNo"].ToString();

        if (Request.QueryString["CompCode"] != null)
            CompCode = Request.QueryString["CompCode"].ToString();

        BindReport(KeyNo);
    }
    public void BindReport(string KeyNo)
    {
        string LoginName = Session["LoginName"].ToString();
        string CompName = Session["CompanyName"].ToString();

        DataSet dsMain = GetData(KeyNo);

        TPTDoc.Load(Server.MapPath("Export_Order_Consolidate_Summary.rpt"));


        string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
        string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
        string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
        string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

        TPTDoc.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

        TPTDoc.Database.Tables[0].SetDataSource(dsMain.Tables[0]);
        TPTDoc.Database.Tables[1].SetDataSource(dsMain.Tables[1]);

        TPTDoc.Subreports[0].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
        TPTDoc.Subreports[0].Database.Tables[0].SetDataSource(dsMain.Tables[2]);
        TPTDoc.Subreports[0].Database.Tables[1].SetDataSource(dsMain.Tables[3]);
        TPTDoc.Subreports[0].Database.Tables[2].SetDataSource(dsMain.Tables[4]);


        CrystalReportViewer2.ReportSource = TPTDoc;


        TPTDoc.SetParameterValue("Company", CompName);
    //    TPTDoc.SetParameterValue("ADDRESS", "Time And Action-> TNA ENTRY");
        TPTDoc.SetParameterValue("PrintBy", LoginName);
        TPTDoc.SetParameterValue("Location", "");

        General.CreateReportLog(TPTDoc.FileName);
        //  TPTDoc.SetParameterValue("Premises", "");
    }

    public DataSet GetData(string KeyNo)
    {
        DataSet ds = new DataSet();
        try
        {
            string str = "OL_SPBudgetingReport '" + KeyNo + "'";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        }
        catch
        {

        }
        return ds;
    }
    protected void CrystalReportViewer2_Unload(object sender, EventArgs e)
    {

    }
}