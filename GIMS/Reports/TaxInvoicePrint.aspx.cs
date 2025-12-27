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
using System.Web.Script.Services;
using System.Web.Services;
using System.Drawing.Printing;
using System.Runtime.InteropServices;
//using System.Windows.Forms;
using System.IO;
using QRCoder;
using System.Drawing;
using GIMS.Models;

public partial class Reports_TaxInvoiceprint : System.Web.UI.Page
{
    [DllImport("Winspool.drv")]
    private static extern bool SetDefaultPrinter(string printerName);
   // PrintDialog dialog1 = new PrintDialog();


    #region Page Pre-Init: force uplevel browser setting
    protected void Page_PreInit(object sender, EventArgs e)
    {
        //if (BrowserCompatibility.IsUplevel)
        //{
        //    Page.ClientTarget = "uplevel";
        //}
    }
    #endregion


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            PrintReport(Request.QueryString["ChallanNo"].ToString(), Request.QueryString["CompCode"].ToString(), Request.QueryString["MatType"].ToString());
        //ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Request.QueryString["ChNo"].ToString() + "');", true);
        //if (!IsPostBack)
        //{
        //    BindCheckBoxList();
        //}
        //else
        //{
        //    PrintReport(Request.QueryString["ChallanNo"].ToString(), Request.QueryString["CompCode"].ToString(), Request.QueryString["MatType"].ToString());
        //}
    }
    //ReportDocument crystalReport = new ReportDocument();
    void BindCheckBoxList()
    {
        // pnlPrint.CssClass = "Pnl_Show";
        if (Request.QueryString["ChallanType"].ToString().Contains("CUTTING ORDER"))
        {
            chprint.Items.Add(new ListItem("Cutting Copy", "0"));
            chprint.Items.Add(new ListItem("EDP Copy", "3"));
            chprint.Items.Add(new ListItem("Merchant Copy", "5"));
            chprint.Items.Add(new ListItem("Fab Store Copy", "4"));

            chprint.Items.Add(new ListItem("Accounts Copy", "7"));
            chprint.Items.Add(new ListItem("Prod. Store Copy", "11"));
        }

        if (!Request.QueryString["ChallanType"].ToString().Contains("Kaj"))
        {


            chprint.Items.Add(new ListItem("AccStore", "6"));
            if (SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select Party_Copy from Production  where Ch_Ord_No='" + Request.QueryString["ChNo"].ToString() + "'").ToString() == "N")
                chprint.Items.Add(new ListItem("Party Copy", "1"));



        }
        chprint.Items.Add(new ListItem("Record Copy", "2"));
        chprint.Items.Add(new ListItem("Gate Copy", "8"));
        chprint.Items.Add(new ListItem("Gate Copy(In)", "9"));
        chprint.Items.Add(new ListItem("Gate Copy(Out)", "10"));
        //  chprint.Items.Add(new ListItem("Test Copy", "12"));
    }

    void PrintReport(string ChallanNo, string CompCode, string MatType)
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

        String Str = "";
        Str = "sp_PrintTaxInvoice '" + ChallanNo + "','" + CompCode + "','" + MatType + "'";
        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str);
        if (MatType == "S" && ds.Tables[0].Rows.Count > 0)
        {
            string code = ChallanNo + " " + Convert.ToDateTime(ds.Tables[0].Rows[0]["Tax_Invoice_dt"].ToString()).ToString("dd/MM/yyyy") + " " + ds.Tables[1].Rows[0]["Name"].ToString();
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeGenerator.QRCode qrCode = qrGenerator.CreateQrCode(code, QRCodeGenerator.ECCLevel.Q);
            System.Web.UI.WebControls.Image imgBarCode = new System.Web.UI.WebControls.Image();
            imgBarCode.Height = 200;
            imgBarCode.Width = 200;
            using (Bitmap bitMap = qrCode.GetGraphic(20))
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    bitMap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    byte[] byteImage = ms.ToArray();


                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString);
                    Str = "update SampleOrderChallan Set QrCode = @QrCode where Tax_Invoice_No = '" + ChallanNo + "' ";
                    SqlCommand cmd = new SqlCommand(Str, con);
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add(new SqlParameter("@QrCode", byteImage));
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();


                    //  imgBarCode.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(byteImage);
                }
                // plBarCode.Controls.Add(imgBarCode);
            }

        }

        Str = "sp_PrintTaxInvoice '" + ChallanNo + "','" + CompCode + "','" + MatType + "'";
        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str);

        // crystalReport = new ReportDocument();
        if (MatType == "A" && ChallanNo.Contains("L"))
        {
            try
            {
                if (ds.Tables[1].Rows[0]["GST_NO"].ToString().Substring(0, 2) == ds.Tables[2].Rows[0]["GST_NO_1"].ToString())
                    CrystalReportSource1.ReportDocument.Load(Server.MapPath("GST_InvoiceAcc_CGST_Agre.rpt"));
                else
                    CrystalReportSource1.ReportDocument.Load(Server.MapPath("GST_InvoiceAcc_IGST_Agre.rpt"));
            }
            catch
            {
                CrystalReportSource1.ReportDocument.Load(Server.MapPath("GST_InvoiceAcc_IGST_Agre.rpt"));
            }
        }     
        else if (MatType == "A")
        {
            try
            {
                if (ds.Tables[1].Rows[0]["GST_NO"].ToString().Substring(0, 2) == ds.Tables[2].Rows[0]["GST_NO_1"].ToString())
                    CrystalReportSource1.ReportDocument.Load(Server.MapPath("GST_InvoiceAcc_CGST.rpt"));
                else
                    CrystalReportSource1.ReportDocument.Load(Server.MapPath("GST_InvoiceAcc_IGST.rpt"));
            }
            catch
            {
                CrystalReportSource1.ReportDocument.Load(Server.MapPath("GST_InvoiceAcc_IGST.rpt"));
            }
        }
        if (MatType == "F" || MatType == "P")
        {
            try
            {
                if (ds.Tables[1].Rows[0]["GST_NO"].ToString().Substring(0, 2) == ds.Tables[2].Rows[0]["GST_NO_1"].ToString())
                    CrystalReportSource1.ReportDocument.Load(Server.MapPath("GST_InvoiceFab_CGST.rpt"));
                else
                    CrystalReportSource1.ReportDocument.Load(Server.MapPath("GST_InvoiceFab_IGST.rpt"));
            }
            catch
            {
                CrystalReportSource1.ReportDocument.Load(Server.MapPath("GST_InvoiceFab_IGST.rpt"));
            }
        }

        if (MatType == "S")
        {
            try
            {
                if (ds.Tables[1].Rows[0]["StateCode"].ToString().Substring(0, 2) == ds.Tables[2].Rows[0]["GST_NO_1"].ToString())
                    CrystalReportSource1.ReportDocument.Load(Server.MapPath("GST_InvoiceSample_CGST.rpt"));
                else
                    CrystalReportSource1.ReportDocument.Load(Server.MapPath("GST_InvoiceSample_IGST.rpt"));
            }
            catch
            {
                CrystalReportSource1.ReportDocument.Load(Server.MapPath("GST_InvoiceSample_IGST.rpt"));
            }
        }

        string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
        string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
        string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
        string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

        //CrystalReport.RecordSelectionFormula = " {IssueChallan.Challanno}= 'P1707-86-W-0001' ";
        //CrystalReportViewer1.ReportSource = CrystalReportSource1;  
        //CrystalReport.Subreports[1].SetDatabaseLogon("sa", "Cry$t@L", "192.168.41.19", "VGEMS2005");             

        CrystalReportSource1.ReportDocument.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
        CrystalReportSource1.ReportDocument.Database.Tables[0].SetDataSource(ds.Tables[0]);
        CrystalReportSource1.ReportDocument.Database.Tables[1].SetDataSource(ds.Tables[1]);
        CrystalReportSource1.ReportDocument.Database.Tables[2].SetDataSource(ds.Tables[2]);
        CrystalReportSource1.ReportDocument.Database.Tables[3].SetDataSource(ds.Tables[3]);

        if (MatType != "A")
            CrystalReportSource1.ReportDocument.SetParameterValue("MatType", MatType);

        General.CreateReportLog(CrystalReportSource1.ReportDocument.FileName);

        CrystalReportSource1.ReportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

        CrystalReportSource1.ReportDocument.Close();
        CrystalReportSource1.ReportDocument.Dispose();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        //Response.Clear();
        //Response.ClearHeaders();
        //Response.ClearContent();

        //string physicalFolder = Server.MapPath("~/TempPDF/");
        //System.IO.DirectoryInfo di = new DirectoryInfo(physicalFolder);

        //foreach (FileInfo file in di.GetFiles())
        //{
        //    if (file.Name.Contains("TaxInvoice"))
        //    file.Delete();
        //}

        //string filepath = Server.MapPath("~/TempPDF/TaxInvoice" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf");
        //crystalReport.ExportToDisk(ExportFormatType.PortableDocFormat, filepath);

        //FileInfo fileinfo = new FileInfo(filepath);
        //Response.AddHeader("Content-Disposition", "inline;filenam=demo.pdf");
        //Response.ContentType = "application/pdf";
        //Response.WriteFile(fileinfo.FullName);  


        //crystalReport.Close();
        //crystalReport.Dispose();
        //GC.Collect();
        //crystalReport = null;
        //GC.WaitForPendingFinalizers();



    }
    protected void btnPrint_Click(object sender, EventArgs e)
    {
        //PrinterSettings getprinterName = new PrinterSettings();
        //crystalReport.PrintOptions.PrinterName = getprinterName.PrinterName;
        //crystalReport.PrintToPrinter(1, true, 1, 1);

        //crystalReport.PrintToPrinter(1, false, 0, 0);

        //        CrystalReportViewer1.PrintReport();
    }

    protected void CrystalReportViewer1_Unload(object sender, EventArgs e)
    {

        // crystalReport.Close();
        // crystalReport.Dispose();
    }
    protected void Page_Unload(object sender, EventArgs e)
    {
        //if (crystalReport != null)
        //{
        //    crystalReport.Close();
        //    crystalReport.Dispose();
        //}
    }

}

