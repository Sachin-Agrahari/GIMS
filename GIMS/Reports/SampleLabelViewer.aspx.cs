using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
//using System.Windows.Forms;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing.Printing;
using System.IO;
using GIMS.Models;

public partial class Reports_SampleLabelViewer : System.Web.UI.Page
{
    ReportDocument TPTDoc = new ReportDocument();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["Login"] != null)
        {
            Session["LoginName"] = Request.QueryString["Login"].ToString();
            Session["CompanyName"] = Request.QueryString["CompName"].ToString();
            Session["CookieConnection"] = Request.QueryString["CookieConnection"].ToString();
            BindReport();
        }
        else
        {
            string Reportportno = ConfigurationManager.AppSettings["Reportportno"].ToString();
            string Login = Session["LoginName"].ToString();
            string CompName = Session["CompanyName"].ToString();
            string CookieConnection = Session["CookieConnection"].ToString();
            string url = Reportportno + Request.RawUrl + "?Login=" + Login + "&CompName=" + CompName + "&CookieConnection=" + CookieConnection;
            Response.Redirect(url);
        }  

        if (!IsPostBack)
        {

            if (Session.Count > 0)
            {

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
                return;
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod();", true);


            
        }

    }
    protected void Page_Init(object sender, EventArgs e)
    {
        if (Session["InRept"] != null)
        {
            ReportDocument doc = (ReportDocument)Session["InRept"];
            CrystalReportViewer2.ReportSource = doc;
        }
    }

    public DataSet GetData()
    {
        string Keys = Request.Form["HAllSelKey1"];
        //string Keys = Request.Form["TxtAllprintKey"];        
        DataSet dt = new DataSet();
        string str = "OL_SPBindFabricLabel '" + Keys + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        //barcodeClass b = new barcodeClass();
        //foreach (DataRow row in dt.Tables[0].Rows)
        //{
        //    string BarString = b.Code25I(row["barcode"].ToString());
        //    row["barcode"] = BarString;
        //}
        return dt;
    }
    protected void CrystalReportViewer2_Unload(object sender, EventArgs e)
    {
        //  TPTDoc.Close();
        // TPTDoc.Dispose();
    }
    protected void Page_Unload(object sender, EventArgs e)
    {
        if (TPTDoc != null)
        {
            //   TPTDoc.Close();
            //   TPTDoc.Dispose();
        }
    }
    protected void chprint_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindReport();
    }

    private ReportDocument ReportGen;
    public void BindReport()
    {
        string Keys = Request.Form["HAllSelKey1"];

        if (Keys != null)
        {
            DataSet ds = GetData();
            //Session["ReportDocument"] = ds.Tables[0];
            //TPTDoc.Load(Server.MapPath("SampleLabel.rpt"));
            //TPTDoc.Database.Tables[0].SetDataSource(ds.Tables[0]);
            //TPTDoc.SetDatabaseLogon("sa", "Cry$t@L", "192.168.41.19", "VGEMS2005");
            //Session["InRept"] = TPTDoc;
            //CrystalReportViewer2.ReportSource = TPTDoc;
            //CrystalReportSource2.ReportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");


            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen = new ReportDocument();
            string ReportPath = Server.MapPath("SampleLabel.rpt").ToString();
            ReportGen.Load(ReportPath);
            ReportGen.FileName = ReportPath;
            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            ReportGen.Database.Tables[0].SetDataSource(ds.Tables[0]);

            General.CreateReportLog(ReportGen.FileName);

            System.IO.Stream oStream = null;
            byte[] byteArray = null;
            oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            byteArray = new byte[oStream.Length];
            oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            Response.ClearContent();
           // Response.ClearHeaders();
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(byteArray);
            Response.Flush();
            Response.Close();
            ReportGen.Close();
            ReportGen.Dispose();
        }

    }
    protected void btnshow_Click(object sender, EventArgs e)
    {
        BindReport();
    }

  
}