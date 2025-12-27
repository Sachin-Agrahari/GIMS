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

public partial class Reports_ProdBillReport : System.Web.UI.Page
{
    ReportDocument TPTDoc = new ReportDocument();
    protected void Page_Load(object sender, EventArgs e)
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

        if (Session["LoginName"] == null || Session["CompanyName"] == null)
        {
            lblMsg.Text = "Session Expired Please Re-Login..";
        }
        else
        {   

            string Jobber = "";
            string Buyer = "";
            string Styles = "";
            string BillNo = "";
            string BillDate = "";
            string PoProcessTypes = "";
            string CompCode = "";
            string Prodno = "";
            string LedgerDt = "";


            if (Request.QueryString["Jobber"] != null)
                Jobber = Request.QueryString["Jobber"].ToString();

            if (Request.QueryString["Buyer"] != null)
            {
                Buyer = Request.QueryString["Buyer"].ToString().Replace("*", "&");
            }

            if (Request.QueryString["Styles"] != null)
                Styles = Request.QueryString["Styles"].ToString();
            if (Request.QueryString["Prodno"] != null)
                Prodno = Request.QueryString["Prodno"].ToString();

            if (Request.QueryString["LedgerDt"] != null)
                LedgerDt = Request.QueryString["LedgerDt"].ToString();


            if (Request.QueryString["BillNo"] != null)
                BillNo = Request.QueryString["BillNo"].ToString();

            if (Request.QueryString["BillDate"] != null)
                BillDate = Request.QueryString["BillDate"].ToString();

            if (Request.QueryString["ProcessTypes"] != null)
                PoProcessTypes = Request.QueryString["ProcessTypes"].ToString();
            if (Request.QueryString["CompCode"] != null)
                CompCode = Request.QueryString["CompCode"].ToString();

            BindReport(Jobber, Buyer, Styles, PoProcessTypes, Prodno, CompCode, BillNo, BillDate, LedgerDt);
        }
    }

    public void BindReport(string Jobber, string Buyer, string Styles, string PoProcessTypes, string Prodno, string CompCode, string BillNo, string BillDate, string LedgerDt)
    {
        string LoginName = Session["LoginName"].ToString();

        DataTable dtMain = GetData1(PoProcessTypes, Prodno, CompCode).Tables[0];
        DataTable dt1 = GetData2(PoProcessTypes, Prodno, CompCode).Tables[0];
        DataTable dt2 = GetData3(PoProcessTypes, Prodno, CompCode).Tables[0];
        DataTable dt3 = GetData4(PoProcessTypes, Prodno, CompCode).Tables[0];
        DataTable dt4 = GetData5(PoProcessTypes, Prodno, CompCode).Tables[0];
        DataTable dt5 = GetData6(PoProcessTypes, Prodno, CompCode).Tables[0];


        TPTDoc.Load(Server.MapPath("sisProdLedg_Bill.rpt"));
        TPTDoc.Database.Tables[0].SetDataSource(dtMain);

        TPTDoc.Subreports["AMT_TOTAL.rpt"].Database.Tables[0].SetDataSource(dt1);
        TPTDoc.Subreports["BillSummary.rpt"].Database.Tables[0].SetDataSource(dt2);

        TPTDoc.Subreports["ACC_ISS.rpt"].Database.Tables[0].SetDataSource(dt3);

        TPTDoc.Subreports["ACC_REC.rpt"].Database.Tables[0].SetDataSource(dt4);
        TPTDoc.Subreports["ACC_SUMM.rpt"].Database.Tables[0].SetDataSource(dt5);

        string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
        string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
        string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
        string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

        TPTDoc.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
        CrystalReportViewer2.ReportSource = TPTDoc;

        DataTable dt = new DataTable();
        string str = " Select PM.NAME,PM.GST_No   from ProdBill P Inner join PTY_MT PM on PM.Id = P.Party  where Prod_no ='" + Prodno + "' and CompCode = '" + CompCode + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        Jobber = Jobber + "   - " + dt.Rows[0][1].ToString();

        TPTDoc.SetParameterValue("company", HttpContext.Current.Session["CompanyName"]);
        TPTDoc.SetParameterValue("Premises", dtMain.Rows[0]["N_compcode"].ToString());// HttpContext.Current.Session["CookieConnection"]);
        TPTDoc.SetParameterValue("Remarks", "");

        TPTDoc.SetParameterValue("Jobber", Jobber);
        TPTDoc.SetParameterValue("Buyer", Buyer);
        TPTDoc.SetParameterValue("Styles", Styles.TrimEnd(','));

        TPTDoc.SetParameterValue("Prod_No", Prodno);
        TPTDoc.SetParameterValue("Prod_dt", LedgerDt);

        TPTDoc.SetParameterValue("BillNo", BillNo, TPTDoc.Subreports["AMT_TOTAL.rpt"].Name.ToString());
        TPTDoc.SetParameterValue("BillDate", BillDate, TPTDoc.Subreports["AMT_TOTAL.rpt"].Name.ToString());

        General.CreateReportLog(TPTDoc.FileName);

    }
    public DataSet GetData1(string PoProcessTypes, string Prodno, string CompCode)
    {
        DataSet dt = new DataSet();
        string str = "OL_SPBindBillPassRep '" + Prodno + "','" + CompCode + "','" + PoProcessTypes + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        return dt;
    }
    public DataSet GetData2(string PoProcessTypes, string Prodno, string CompCode)
    {
        DataSet dt = new DataSet();
        string str = "Ol_SPSummaryReport '" + Prodno + "','" + CompCode + "','" + PoProcessTypes + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        return dt;
    }
    public DataSet GetData3(string PoProcessTypes, string Prodno, string CompCode)
    {
        DataSet dt = new DataSet();
        string str = "OL_SPBindBillSummary '" + Prodno + "','" + CompCode + "','" + PoProcessTypes + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        return dt;
    }
    public DataSet GetData4(string PoProcessTypes, string Prodno, string CompCode)
    {
        DataSet dt = new DataSet();
        string str = "Ol_SPBindInventory  '" + CompCode + "','',0,'',3,'" + Prodno + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        return dt;
    }
    public DataSet GetData5(string PoProcessTypes, string Prodno, string CompCode)
    {
        DataSet dt = new DataSet();
        string str = "Ol_SPBindInventory  '" + CompCode + "','',0,'',4,'" + Prodno + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        return dt;
    }
    public DataSet GetData6(string PoProcessTypes, string Prodno, string CompCode)
    {
        DataSet dt = new DataSet();
        string str = "Ol_SPBindInventory  '" + CompCode + "','','','',2,'" + Prodno + "','1'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        return dt;
    }
    protected void CrystalReportViewer2_Unload(object sender, EventArgs e)
    {

    }
}