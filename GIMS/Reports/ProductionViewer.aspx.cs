using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
//using Microsoft.SqlServer.Management.Smo;
using Microsoft.Win32;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_Production_Viewer : System.Web.UI.Page
{
    void Page_PreInit(Object sender, EventArgs e)
    {
        if (Request.QueryString["ChangeMasterPage"] != null)
        {
            if (Request.QueryString["ChangeMasterPage"].ToString() == "true")
                this.MasterPageFile = "~/Dashboard/MasterPage_Blank.master";
        }
    }

    GGWebService WService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        int ADMIN = 0;
        string Username = "";
        Username = Session["LoginName"].ToString();

        string ReportType = "0", MultiPremises = "0";
        if (Request.QueryString["ReportType"] != null)
            ReportType = Request.QueryString["ReportType"].ToString();

        if (Request.QueryString["MultiPremises"] != null)
            MultiPremises = Request.QueryString["MultiPremises"].ToString();

        string UserProfile = Session["UserProfile"].ToString().ToUpper();

        string MailFlag = "0", Premises = "", FDate = "", TDate = "", ShortQty = "0", DirectkeyNo = "";

        string CompCode = Session["CookieConnection"].ToString();

        if (Request.QueryString["MailFlag"] != null)
            MailFlag = Request.QueryString["MailFlag"].ToString();

        if (Request.QueryString["Premises"] != null)
            CompCode = Request.QueryString["Premises"].ToString();

        if (Request.QueryString["FDate"] != null)
            FDate = Request.QueryString["FDate"].ToString();

        if (Request.QueryString["TDate"] != null)
            TDate = Request.QueryString["TDate"].ToString();

        if (Request.QueryString["ShortQty"] != null)
            ShortQty = Request.QueryString["ShortQty"].ToString();

        if (Request.QueryString["DirectkeyNo"] != null)
            DirectkeyNo = Request.QueryString["DirectkeyNo"].ToString();

        DataTable dt = new DataTable();
        dt = WService.GetPermissions("ADMIN", Username);

        DataView Dv = dt.DefaultView;
        Dv.RowFilter = "PermissionName = 'ADMIN' ";
        ADMIN = (Dv.Count == 0 ? 0 : 1);


        if (DirectkeyNo == "" && ReportType == "21")
        {
            string str = "select DefaultKeyNo  from USER_RIGHT  where [User]='" + Username + "'";
            DirectkeyNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        }

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "CommonLoad('" + CompCode + "','" + ReportType + "','"
            + UserProfile + "','" + MultiPremises + "','" + MailFlag + "','" + FDate + "','" + TDate + "','" + ShortQty +
            "','" + DirectkeyNo + "','" + ADMIN + "');", true);


    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CParty[] BindDesc()
    {
        string Search = "";
        DataTable dt = new DataTable();
        List<CParty> details = new List<CParty>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string str = "Select distinct DESCRIPTION from Export_Order_Detail where KEY_NUMBER in (Select KEY_NUMBER from EXPORT_ORDER where Final_Ship_Date between '01-Feb-2019' and '01-Apr-2020') Order by 1  ";
            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dtrow in dt.Rows)
                {
                    CParty Party = new CParty();
                    Party.DataID = dtrow["DESCRIPTION"].ToString();
                    Party.DataValue = dtrow["DESCRIPTION"].ToString();

                    details.Add(Party);
                }
            }
        }
        return details.ToArray();
    }

    #region Bind Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CParty[] BindPremises()
    {
        string Search = "";
        DataTable dt = new DataTable();
        List<CParty> details = new List<CParty>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string str = "select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode from Premises where Work_Prod = 'Y'    Order by id ";
            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dtrow in dt.Rows)
                {
                    CParty Party = new CParty();
                    Party.DataID = dtrow["CompCode"].ToString();
                    Party.DataValue = dtrow["PREMISES"].ToString();

                    details.Add(Party);
                }
            }
        }
        return details.ToArray();
    }
    public class CParty
    {
        public string DataID { get; set; }
        public string DataValue { get; set; }
    }
    #endregion

    #region Bind Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CParty[] BindVendor(int ReportType)
    {
        DataTable dt = new DataTable();
        List<CParty> details = new List<CParty>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string str = "  ";
            if (ReportType == 13)
                str = " Select [Name],Id from PTY_MT where id in (select vendor   from Ol_OrderSpecification  where  materialType='A' and  Vendor not Like '%,%') Order by 1  ";
            if (ReportType == 25)
                str = " Select [Name],Id from PTY_MT where id in (select vendor   from Ol_OrderSpecification  where  materialType='F' and  Vendor not Like '%,%') Order by 1  ";
            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dtrow in dt.Rows)
                {
                    CParty Party = new CParty();
                    Party.DataID = dtrow["Id"].ToString();
                    Party.DataValue = dtrow["Name"].ToString();

                    details.Add(Party);
                }
            }
        }
        return details.ToArray();
    }
    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string Compcode, string FDate, string TDate, string Buyer, string Style, string KeyNo
        , string ProdCompcode
        , string SampleMerchant, string ProdMerchant, string Qty, string QtyType, string Status, int Cutting, int Sewing
        , int Washing, int Packing, int Finishing, string Accessory, string AccType, string ReportType, string ReportPattern
        , string GroupSupplier
        , string DDLStatus, string R_MOQ, string ShortShipped, string ShortShippedQty, string DDLCutToShip, string ChkShortShippedRemark, string ChkShowRemark
        , string download, string ddl_Desc, string row, string DirectkeyNo, int ADMINRight, string ddl_Segment, string DetailReport, string Vendor)
    {
        string str = "";
        General objGen = new General();
        if (ReportType == "11")
        {
            if (DirectkeyNo != "")
                KeyNo = DirectkeyNo;

            str = " Sp_ShipData '" + Compcode + "','" + FDate + "','" + TDate + "','" + Buyer + "','" + Style + "','" + KeyNo + "','" + ProdCompcode
                + "','" + SampleMerchant + "','" + ProdMerchant + "','" + Qty + "','" + QtyType + "','" + Status + "'";
        }
        if (ReportType == "12")
        {
            str = " OL_SP_Grn_Analysis '" + Compcode + "','" + FDate + "','" + TDate + "','" + ReportPattern + "','" + Accessory
                + "','" + AccType + "','" + GroupSupplier + "'";
        }
        if (ReportType == "13")
        {
            //Sp_Report_PendingAcc_New_TEST Sp_Report_PendingFab_New_TEST Sp_Report_PendingAcc_New
            str = " Sp_Report_PendingAcc_New  '" + Compcode + "','" + FDate + "','" + TDate + "','" + Buyer + "','" + Style + "','" + KeyNo + "','" + Accessory
                + "','" + AccType + "','" + SampleMerchant + "','" + ProdMerchant + "','" + (Qty == "" ? "0" : Qty) + "','" + QtyType + "'," + R_MOQ + ",'" + DirectkeyNo + "',0,'" + objGen.GetUser() + "',0,'" + Vendor + "' ";
        }
        if (ReportType == "14")
        {
            str = "sp_Report_SewingCostComparison 0,'" + FDate + "','" + Compcode + "'," + DDLStatus + "";
        }
        if (ReportType == "15")
        {
            str = "sp_Report_SewingCostComparison 1,'" + FDate + "','" + Compcode + "'";
        }
        if (ReportType == "17")
        {

            str = " Select Buyer.NAME Buyer, S.STYLENO,EOD.DESCRIPTION,isnull(C.NAME,'') Colour,sum(SSD.FIRST_QUANTITY) Qty ";
            str += " ,convert(varchar,Min(SSD.FIRST_DELIVERY_DATE),106)  DeliveryDate,SSD.FIRST_MODE,Max(isnull(EOD.SMV,0)) SMV,PR.N_CompCode  ";
            str += " from EXPORT_ORDER EO  ";
            str += " Left Join Export_Order_Detail EOD on EOD.KEY_NUMBER= EO.KEY_NUMBER and EOD.CompCode = EO.CompCode ";
            str += " Left Join STYLE_SIZE_DELIVERY SSD on EOD.EDP_NUMBER= SSD.EDP_NUMBER and SSD.CompCode = EO.CompCode ";
            str += " Left Join PTY_MT Buyer on Buyer.Id = EO.BUYER_NAME ";
            str += " Left Join Style S on S.id = EO.Style ";
            str += " Left Join COLOUR C on C.Id = EOD.COLOUR ";
            str += " Left Join PREMISES PR on PR.PREMISES = SSD.PREMISES ";
            str += " where EO.Job_Buyer ='B' and   SSD.STATUS <> 'Cancelled'  ";
            str += " and PR.CompCode = '" + Compcode + "'  ";
            str += " group BY Buyer.NAME, S.STYLENO,EOD.[DESCRIPTION],isnull(C.NAME,''),SSD.FIRST_MODE,PR.N_CompCode  ";
            str += " Having Min(SSD.FIRST_DELIVERY_DATE) between '" + FDate + "' and '" + TDate + "' Order by 1,2";

        }
        if (ReportType == "19")
        {
            str = "SP_DailyFRShipData '" + FDate + "','" + TDate + "','" + Compcode + "','" + Buyer + "','" + Style + "','" + KeyNo + "',"
                + ShortShipped + "," + (ShortShippedQty == "" ? "0" : ShortShippedQty) + ",0," + ChkShortShippedRemark + ",''," + ChkShowRemark + "";
        }
        if (ReportType == "22")
            str = "sp_BalProductionShip '" + Compcode + "','" + FDate + "','" + TDate + "','" + Buyer + "','" + Style + "','" + KeyNo
                + "'," + (ShortShippedQty == "" ? "0" : ShortShippedQty) + ",'" + QtyType + "'," + download + ",'" + ddl_Desc + "','" + row
                + "','" + DirectkeyNo + "','" + ddl_Segment + "','" + DetailReport + "','" + DDLStatus + "'";
        if (ReportType == "23")
            str = "Sp_YarnPO_Report '" + Compcode + "','" + FDate + "','" + TDate + "','" + Buyer + "','" + Style + "','" + KeyNo + "','" + DirectkeyNo + "'";
        if (ReportType == "24")
        {
            if (DirectkeyNo != "")
                KeyNo = DirectkeyNo;

            str = " Sp_ShipBudvsActData '" + Compcode + "','" + FDate + "','" + TDate + "','" + Buyer + "','" + Style + "','" + KeyNo + "','" + ProdCompcode
                + "','" + SampleMerchant + "','" + ProdMerchant + "','" + Qty + "','" + QtyType + "','" + Status + "','" + ReportPattern + "'";
        }
        if (ReportType == "25")
        {
            //Sp_Report_PendingAcc_New_TEST Sp_Report_PendingFab_New_TEST
            str = " Sp_Report_PendingFab_New_TEST  '" + Compcode + "','" + FDate + "','" + TDate + "','" + Buyer + "','" + Style + "','" + KeyNo + "','" + Accessory
                + "','" + AccType + "','" + SampleMerchant + "','" + ProdMerchant + "','" + Qty + "','" + QtyType + "'," + R_MOQ + ",'" + DirectkeyNo + "','" + Vendor + "' ";


        }

        SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(connection.ConnectionString);
        DataSet ds = new DataSet();
        connectionStringBuilder.ConnectTimeout = 0;
        connection.ConnectionString = connectionStringBuilder.ConnectionString;
        //connection.Open();
        SqlCommand command = new SqlCommand(str, connection);
        command.CommandType = CommandType.Text;
        command.CommandTimeout = connection.ConnectionTimeout;
        SqlDataAdapter da = new SqlDataAdapter(command);
        //command.ExecuteNonQuery();            
        //  connection.Close();                  
        da.Fill(ds);

        //   DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        if (ReportType == "11")
            str = Report(ds.Tables[0], Cutting, Sewing, Washing, Packing, Finishing);
        else if (ReportType == "13")//PendingFabricReport PendingAccessoryReport  PendingFabricReport(ds, FDate, TDate, R_MOQ, download, DirectkeyNo);
            str = PendingAccessoryReport(ds, FDate, TDate, R_MOQ, download, DirectkeyNo);
        else if (ReportType == "14")
            str = PreSewingCostComparisonReport(ds.Tables[0], FDate);
        else if (ReportType == "15")
            str = PostSewingCostComparisonReport(ds.Tables[0]);
        else if (ReportType == "16")
            str = StyleFabricAccessoryStatusReport(ds);
        else if (ReportType == "17")
            str = BuyerOrderDetailReport(ds, FDate, TDate);
        else if (ReportType == "19")
        {
            CommanClass Rt = new CommanClass();
            str = Rt.ShippedStyleReport(ds, FDate, TDate, ShortShippedQty, DDLCutToShip, ShortShipped
                , HttpContext.Current.Request.QueryString["MailFlag"], ChkShortShippedRemark, ChkShowRemark);
            //str = ShippedStyleReport(ds, FDate, TDate, ShortShippedQty, DDLCutToShip, ShortShipped);
            //  Comman T = new ShipmentReport();
            // str = T.ShippedStyleReport(ds, FDate, TDate, ShortShippedQty, DDLCutToShip, ShortShipped);
        }
        else if (ReportType == "22")
        {


            //  if (download != "0")
            //  {
            //      Reports_Production_Viewer t = new Reports_Production_Viewer();
            //      str = t.Export_PDF_Report(ds, FDate, TDate, download);


            // string handlerUrl = "http://localhost:52762//Reports/ExportToPDF.ashx?FDate=" + FDate + "&TDate=" + TDate + "&ShortShippedQty=" + ShortShippedQty + "&QtyType=" + QtyType + "";
            // string response = (new WebClient()).DownloadString(handlerUrl);
            //   }
            //   else
            //  {
            Reports_Production_Viewer t = new Reports_Production_Viewer();
            if (DetailReport == "0")
                str = t.StyleBalReport(ds.Tables[0], FDate, TDate, download, ADMINRight, DirectkeyNo);
            else if (DetailReport == "2")
                str = t.StyleBalReportExcel(ds.Tables[0], FDate, TDate, download, ADMINRight, DirectkeyNo);
            else if (DetailReport == "1")
                str = t.StyleBalReportSummary(ds.Tables[0], FDate, TDate, download, ADMINRight);

            //   }
            //string handlerUrl = "~/Reports/ExportToPDF.ashx";
            //string response = (new WebClient()).DownloadString(handlerUrl);

            //HttpWebRequest request = (HttpWebRequest)WebRequest.Create("~/Reports/ExportToPDF.ashx");
            //HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            //HttpContext.Current.Items["ModuleInfo"] = str;

        }
        else if (ReportType == "23")
            str = YarnPOStatusReport(ds, FDate, TDate, "");
        else if (ReportType == "24")
            str = BuyerOrderBudVsActReport(ds.Tables[0], FDate, TDate);
        else if (ReportType == "25")//PendingFabricReport PendingAccessoryReport  PendingFabricReport(ds, FDate, TDate, R_MOQ, download, DirectkeyNo);
            str = PendingFabricReport(ds, FDate, TDate, R_MOQ);
        else
        {
            str = ReportMaterial(ds.Tables[0], ds.Tables[1], GroupSupplier);
        }
        return str;

    }


    [WebMethod]
    public static List<Dictionary<string, object>> OrderReportSummaryEdit(string Compcode, string FDate, string TDate, string Buyer, string Style, string KeyNo, string ShortShippedQty, string QtyType)
    {
        string str = "";
        str = "sp_BalProductionShip '" + Compcode + "','" + FDate + "','" + TDate + "','" + Buyer + "','" + Style + "','" + KeyNo + "'," + (ShortShippedQty == "" ? "0" : ShortShippedQty) + ",'" + QtyType + "',0";
        DataTable Dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        //DataView dv = Dtt.DefaultView;
        // dv.Sort = "BuyerName Asc";
        // Dtt = dv.ToTable();

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        if (Dtt.Rows.Count > 0)
        {
            foreach (DataRow dr in Dtt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in Dtt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
        }

        return rows;
    }

    #region Save
    [WebMethod]
    public static int InsertData(GridJdata[] GridJdata)
    {
        int ret = 0;

        foreach (GridJdata row in GridJdata.ToList())
        {

            SqlParameter[] param = new SqlParameter[11];
            param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
            param[0].Value = row.Key_Number;
            param[1] = new SqlParameter("@Premises", SqlDbType.VarChar);
            param[1].Value = row.Premises;
            param[2] = new SqlParameter("@Fresh_First", SqlDbType.Float);
            param[2].Value = row.Fresh_First;
            param[3] = new SqlParameter("@Fresh_Second", SqlDbType.Float);
            param[3].Value = row.Fresh_Second;
            param[4] = new SqlParameter("@Reject", SqlDbType.Float);
            param[4].Value = row.Reject;
            param[5] = new SqlParameter("@PCS_Reject", SqlDbType.Float);
            param[5].Value = row.PCS_Reject;
            param[6] = new SqlParameter("@Others", SqlDbType.Float);
            param[6].Value = row.Others;
            param[7] = new SqlParameter("@Short", SqlDbType.Float);
            param[7].Value = row.Short;

            param[8] = new SqlParameter("@Top_Sample", SqlDbType.Float);
            param[8].Value = row.Top_Sample;

            param[9] = new SqlParameter("@Remarks", SqlDbType.NVarChar);
            param[9].Value = row.Remarks;

            param[10] = new SqlParameter("@StyleId", SqlDbType.NVarChar);
            param[10].Value = row.StyleId;

            ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_Insert_Costing_Surplus", param);


        }

        return ret;
    }

    public class GridJdata
    {

        public string Key_Number { get; set; }
        public string Premises { get; set; }
        public string Fresh_First { get; set; }
        public string Fresh_Second { get; set; }
        public string Reject { get; set; }
        public string PCS_Reject { get; set; }
        public string Top_Sample { get; set; }
        public string Others { get; set; }
        public string Short { get; set; }
        public string Remarks { get; set; }
        public string StyleId { get; set; }
    }
    #endregion


    //public string Export_PDF_Report(DataSet ds, string FDate, string TDate, string download)
    //{
    //    DataTable dt = ds.Tables[0];
    //    //foreach (DataRow row in ds.Tables[1].Rows)
    //    //{
    //    //    DataView Dv = dt.DefaultView;
    //    var flitername = "TETS";// row[0].ToString();
    //    //    Dv.RowFilter = " Premises = '" + flitername + "' ";

    //    //var str = StyleBalReport(Dv.ToTable(), FDate, TDate, download);
    //    var str = StyleBalReport(dt, FDate, TDate, download, 0);

    //    string htmlString = str;
    //    string baseUrl = "";
    //    try
    //    {
    //        //var htmlToPdf = new NReco.PdfGenerator.HtmlToPdfConverter();
    //        //var URL = Server.MapPath("~/") + "export.pdf";

    //        //htmlToPdf.Margins.Left = 20;
    //        //htmlToPdf.Margins.Right = 10;
    //        //htmlToPdf.Margins.Top = 30;
    //        //htmlToPdf.Margins.Bottom = 30;

    //        //// set converter options
    //        //htmlToPdf.Orientation = NReco.PdfGenerator.PageOrientation.Portrait;
    //        //htmlToPdf.PageWidth = 1300;
    //        ////  htmlToPdf.Options.WebPageHeight = webPageHeight;

    //        //var pdfBytes = htmlToPdf.GeneratePdf(str);

    //        //Response.ClearContent();
    //        //Response.ClearHeaders();
    //        //Response.ContentType = "application/pdf";
    //        //Response.BinaryWrite(pdfBytes.ToArray());
    //        //Response.Flush();

    //        //  var URL = Server.MapPath("~/Reports/Download/") + FileName + ".pdf";


    //        // save pdf document
    //        //   doc.Save(HttpContext.Current.Response, true, "Sample.pdf");


    //        //  doc.Save(URL);

    //        // close pdf document
    //        // doc.Close();
    //    }
    //    catch (Exception e) { }

    //    //string handlerUrl = "http://localhost:52762//Reports/ExportToPDF.ashx";
    //    //string response = (new WebClient()).DownloadString(handlerUrl);
    //    //  }

    //    return "";
    //}

    public string StyleBalReport(DataTable dt, string FDate, string TDate, string download, int ADMINRight, string DirectkeyNo)
    {
        //ExportToPDF obj = new ExportToPDF();
        //obj.ProcessRequest(HttpContext);

        //  DataTable dt = ds.Tables[0];
        StringBuilder ReportString = new StringBuilder();
        string str = "";
        int OrderQty = 0, CutQty = 0, CutDiff = 0, SewQty = 0, FinQty = 0, ShippedQty = 0, ShipDiff = 0, SurplusQty = 0, Fresh_First = 0, Fresh_Second = 0
        , Reject = 0, PCS_Reject = 0, Top_Sample = 0, Others = 0, Short = 0, PackQty = 0;


        ReportString.Append(" <table id='Tblmain' width='1180px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 10.2px Tahoma; border-collapse: collapse;'>");
        ReportString.Append(" <thead>");

        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border: 2px solid grey'>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' >Sr. No.</th>");

        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;Min-width:80px' >Buyer <br/> Style <br/> Key#<br/>Premises</th>");
        //ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' >Key Number</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;Min-width:60px' >Descr.<br/><br/>Final Ship Date</th>");

        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' >Order Qty <br/> Cutting <br/>    Short/Excs </th>");

        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' >Sewing </th>");
        //  ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' >Finished Qty</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' >Finished <br/>  Packing <br/> Shipped</th>");
        // ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' >Shipped Qty</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;Max-width:40px'>Order Qty <br/> Shipped <hr/>Short/ Excs Ship</th>");
        //  ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;Max-width:40px'>Short/ Excs Ship%</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' >Surplus Qty</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;'>Fresh (First)</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;'>Fresh (Second)</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;'>Reject</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;'>P/C Reject</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;'>Top / Sample</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;'>Other</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;'>Short</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' >Remark</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' >Garment Image</th>");


        if (ADMINRight == 1)
        {
            ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' >Surplus Image</th>");
            ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;min-width:125px;' > ");
            ReportString.Append(" <table style='font-size:9px;border-collapse: collapse;width:100%;background-color: transparent;font-weight: bold;' > ");
            ReportString.Append(" <tr style='background-color: #c0c0c0;' >");
            ReportString.Append(" <td  style='border-bottom: 1px solid #111;border-right: 1px solid #111;width:50%;text-align:left;' >");
            ReportString.Append(" Fab. Value<br/>LeftOver</td> <td style='border-bottom: 1px solid #111;text-align:left;' >Acc. Value<br/>LeftOver</td></tr> ");

            ReportString.Append(" <tr style='background-color: #c0c0c0;' ><td  style='border-bottom: 1px solid #111;border-right: 1px solid #111;width:50%;'>Dead</td> <td style='border-bottom: 1px solid #111;' >Dead</td></tr> ");
            ReportString.Append(" <tr style='background-color: #c0c0c0;' ><td  style='border-bottom: 1px solid #111;border-right: 1px solid #111;width:50%;'>Re-Usable</td> <td style='border-bottom: 1px solid #111;' >Re-Usable</td></tr> ");
            ReportString.Append(" <tr style='background-color: #c0c0c0;' ><td  style='border-bottom: 1px solid #111;border-right: 1px solid #111;width:50%;'>Used</td> <td style='border-bottom: 1px solid #111;' >Used</td></tr> ");
            ReportString.Append(" </table> ");
            ReportString.Append(" </th>");

            // ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;min-width:50px;' >Fabric<br/>Value<br/>LeftOver<br/><br/>Dead<br/><br/>Re-Usable<br/><br/>Used </th>");
            // ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' >Accessory<br/>Value<br/>LeftOver<br/><br/>Dead<br/><br/>Re-Usable<br/><br/>Used </th>");
        }


        ReportString.Append(" </tr> </thead> <tbody>");

        if (dt.Rows.Count > 0)
        {
            int count = 1;
            foreach (DataRow row in dt.Rows)
            {
                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='left' valign='top'  >" + count++ + "");
                if (download != "2" && DirectkeyNo == "")
                    ReportString.Append("   <input type='checkbox' name='chkkeyno' value='" + row["Row"].ToString() + "' /> ");
                ReportString.Append(" </td>");
                //   ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Premises"].ToString() + "</td>");
                //ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Buyer"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >");

                string StyleURL = "<a href='javascript:void(0);'  onclick='OpenStyleDetail(\"" + row["Key_number"] + "\",\"" + row["STYLENO"] + "\");'>" + row["STYLENO"].ToString() + "</a>";

                ReportString.Append(" " + row["Buyer"].ToString() + "<br/><br/>" + StyleURL + "<br/><br/>" + row["Key_Number"].ToString() + "<br/><br/>" + row["Premises"].ToString() + " </td>");

                //  ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Key_Number"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["DESCRIPTION"].ToString() + "<br/><br/>" + row["Final_Ship_Date"].ToString() + "</td>");
                //ReportString.Append(" <td align='right' valign='top' style='text-align:right;Max-width:40px' >" + row["OrderQty"].ToString() + "</td>");
                if (row["OrderQty"].ToString() != "")
                    OrderQty += int.Parse(row["OrderQty"].ToString());
                //   ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["DESCRIPTION"].ToString() + "</td>");

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >");
                //   ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["BuyerId"] + "\",\"CUTTING\",\"" + row["DESCRIPTION"] + "\");'>");
                ReportString.Append(" " + row["OrderQty"].ToString() + "<br/><br/>" + row["CutQty"].ToString() + "</a><hr/>" + row["CutDiff"].ToString() + "<br/><br/>" + row["CutDiffPer"].ToString() + "%</td>");

                if (row["CutQty"].ToString() != "")
                    CutQty += int.Parse(row["CutQty"].ToString());

                //   ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["CutDiff"].ToString() + "</td>");
                if (row["CutDiff"].ToString() != "")
                    CutDiff += int.Parse(row["CutDiff"].ToString());

                //  ReportString.Append(" <td  valign='top' style='text-align:right' >" + row["CutDiffPer"].ToString() + "</td>");

                ReportString.Append(" <td valign='top' style='text-align:right' >");
                //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["BuyerId"] + "\",\"SEWING\",\"" + row["DESCRIPTION"] + "\");'></a>");
                ReportString.Append(" " + row["SewQty"].ToString() + "</td>");

                if (row["SewQty"].ToString() != "")
                    SewQty += int.Parse(row["SewQty"].ToString());

                //  ReportString.Append(" <td valign='top' style='text-align:right' >");
                //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["BuyerId"] + "\",\"FINISHING\",\"" + row["DESCRIPTION"] + "\");'></a>");
                //  ReportString.Append(" " + row["FinQty"].ToString() + "</td>");

                if (row["FinQty"].ToString() != "")
                    FinQty += int.Parse(row["FinQty"].ToString());

                ReportString.Append(" <td valign='top' style='text-align:right' >");
                // ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["BuyerId"] + "\",\"PACKING\",\"" + row["DESCRIPTION"] + "\");'></a>");
                ReportString.Append(" " + row["FinQty"].ToString() + "<br/><br/>" + row["PackQty"].ToString() + "<br/><br/>" + row["ShippedQty"].ToString() + "</td>");

                if (row["PackQty"].ToString() != "")
                    PackQty += int.Parse(row["PackQty"].ToString());

                // ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["ShippedQty"].ToString() + "</td>");
                if (row["ShippedQty"].ToString() != "")
                    ShippedQty += int.Parse(row["ShippedQty"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["OrderQty"].ToString() + "<br/><br/>" + row["ShippedQty"].ToString() + "<hr/>" + row["ShipDiff"].ToString() + " <br/><br/> " + row["ShipDiffPer"].ToString() + " </td>");
                if (row["ShipDiff"].ToString() != "")
                    ShipDiff += int.Parse(row["ShipDiff"].ToString());

                // ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["ShipDiffPer"].ToString() + "</td>");

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["SurplusQty"].ToString() + "</td>");
                if (row["SurplusQty"].ToString() != "")
                    SurplusQty += int.Parse(row["SurplusQty"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Fresh_First"].ToString() + "</td>");
                if (row["Fresh_First"].ToString() != "")
                    Fresh_First += int.Parse(row["Fresh_First"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Fresh_Second"].ToString() + "</td>");
                if (row["Fresh_Second"].ToString() != "")
                    Fresh_Second += int.Parse(row["Fresh_Second"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Reject"].ToString() + "</td>");
                if (row["Reject"].ToString() != "")
                    Reject += int.Parse(row["Reject"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["PCS_Reject"].ToString() + "</td>");
                if (row["PCS_Reject"].ToString() != "")
                    PCS_Reject += int.Parse(row["PCS_Reject"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Top_Sample"].ToString() + "</td>");
                if (row["Top_Sample"].ToString() != "")
                    Top_Sample += int.Parse(row["Top_Sample"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Others"].ToString() + "</td>");
                if (row["Others"].ToString() != "")
                    Others += int.Parse(row["Others"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Short"].ToString() + "</td>");
                if (row["Short"].ToString() != "")
                    Short += int.Parse(row["Short"].ToString());

                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Remarks"].ToString() + "</td>");
                //if (row["img2"].ToString() == "1")
                //    ReportString.Append("<td  style='text-align:right;border-top: 1px;' height='102px' width='100px'><img alt='Sketch' height='102px' width='100px' style='height: 102px;width: 100px;' class='PopImg' src='http://192.168.41.4:89/ImageGenerator/getBOMimg2.aspx?id=" + row["imageID"].ToString() + "'> </td>");
                //else
                //    ReportString.Append("<td  style='text-align:right;border-top: 1px;' height='102px' width='100px'><img alt='Sketch' height='102px' width='100px' style='height: 102px;width: 100px;' class='PopImg' src='http://192.168.41.4:89/ImageGenerator/getBOMimg.aspx?id=" + row["imageID"].ToString() + "'> </td>");
                if (row["img2"].ToString() == "1")
                    ReportString.Append("<td  style='text-align:right;border-top: 1px;' height='102px' width='100px'><img alt='Sketch' height='102px' width='100px' style='height: 102px;width: 100px;' class='PopImg' src='http://192.168.41.4:89/ImageGenerator/getBOMimg2.aspx?Style=" + row["StyleId"].ToString() + "&Key_number=" + row["Key_number"].ToString() + "&Default=1'> </td>");
                else
                    ReportString.Append("<td  style='text-align:right;border-top: 1px;' height='102px' width='100px'><img alt='Sketch' height='102px' width='100px' style='height: 102px;width: 100px;' class='PopImg' src='http://192.168.41.4:89/ImageGenerator/getBOMimg.aspx?Style=" + row["StyleId"].ToString() + "&Key_number=" + row["Key_number"].ToString() + "&Default=1'> </td>");


                if (ADMINRight == 1)
                {

                    if (row["SurplusImagePath"].ToString() != "")
                        ReportString.Append("<td  style='text-align:right;border-top: 1px;' height='102px' width='100px'><img alt='Sketch' height='102px' width='100px' style='height: 102px;width: 100px;' class='PopImg' src='" + row["SurplusImagePath"].ToString() + "'> </td>");
                    else
                        ReportString.Append("<td  style='text-align:right;border-top: 1px;' height='102px' width='100px'>  </td>");

                    if (int.Parse(row["GroupSRN"].ToString()) == 1)
                    {
                        if (int.Parse(row["GroupCnt"].ToString()) > 1)
                        {
                            ReportString.Append(" <td valign='top' style='text-align:right' rowspan=" + row["GroupCnt"].ToString() + " >");
                            ReportString.Append(" <table  style='font-size:10px;border-collapse: collapse;width:100%;text-align:right' > ");
                            ReportString.Append(" <tr style='height: 20px;' ><td style='border-bottom: 1px solid #111;border-right: 1px solid #111;width:50%;' > " + Numberformat(row["FabLeftOverAmt"].ToString()) + "</td> <td style='border-bottom: 1px solid #111;' > " + Numberformat(row["Acc_Reuse_Stock_Qty"].ToString()) + " </td></tr> ");
                            ReportString.Append(" <tr style='height: 20px;' ><td style='border-bottom: 1px solid #111;border-right: 1px solid #111;width:50%;' > " + Numberformat(row["Fab_Dead_Stock_Qty"].ToString()) + "</td> <td style='border-bottom: 1px solid #111;' > " + Numberformat(row["Acc_Dead_Stock_Qty"].ToString()) + " </td></tr> ");
                            ReportString.Append(" <tr style='height: 20px;' ><td style='border-bottom: 1px solid #111;border-right: 1px solid #111;width:50%;' > " + Numberformat(row["Fab_Reuse_Stock_Qty"].ToString()) + "</td> <td style='border-bottom: 1px solid #111;' > " + Numberformat(row["Acc_Reuse_Stock_Qty"].ToString()) + " </td></tr> ");
                            ReportString.Append(" <tr style='height: 20px;' ><td style='border-bottom: 1px solid #111;border-right: 1px solid #111;width:50%;' > " + Numberformat(row["Fab_Used_Qty"].ToString()) + "</td> <td style='border-bottom: 1px solid #111;' > " + Numberformat(row["Acc_Used_Qty"].ToString()) + " </td></tr> ");
                            ReportString.Append(" </table> ");
                            ReportString.Append(" </td>");

                            //ReportString.Append(" <td valign='top' style='text-align:right' rowspan=" + row["GroupCnt"].ToString() + " >" + Numberformat(row["FabLeftOverAmt"].ToString())
                            //    + " <br/><hr/> " + Numberformat(row["Fab_Dead_Stock_Qty"].ToString()) + "<br/><hr/> " + Numberformat(row["Fab_Reuse_Stock_Qty"].ToString()) + " <br/><hr/> " + Numberformat(row["Fab_Used_Qty"].ToString()) + " </td>");
                            //ReportString.Append(" <td valign='top' style='text-align:right' rowspan=" + row["GroupCnt"].ToString() + " >" + Numberformat(row["AccLeftOverAmt"].ToString())
                            //    + " <br/><hr/> " + Numberformat(row["Acc_Dead_Stock_Qty"].ToString()) + " <br/><hr/> " + Numberformat(row["Acc_Reuse_Stock_Qty"].ToString()) + " <br/><hr/>" + Numberformat(row["Acc_Used_Qty"].ToString()) + "</td>");
                        }
                        else
                        {
                            ReportString.Append(" <td valign='top' style='text-align:right' >");
                            ReportString.Append(" <table  style='font-size:10px;border-collapse: collapse;width:100%;text-align:right' > ");
                            ReportString.Append(" <tr style='height: 20px;' ><td style='border-bottom: 1px solid #111;border-right: 1px solid #111;width:50%;' > " + Numberformat(row["FabLeftOverAmt"].ToString()) + "</td> <td style='border-bottom: 1px solid #111;' > " + Numberformat(row["Acc_Reuse_Stock_Qty"].ToString()) + " </td></tr> ");
                            ReportString.Append(" <tr style='height: 20px;' ><td style='border-bottom: 1px solid #111;border-right: 1px solid #111;width:50%;' > " + Numberformat(row["Fab_Dead_Stock_Qty"].ToString()) + "</td> <td style='border-bottom: 1px solid #111;' > " + Numberformat(row["Acc_Dead_Stock_Qty"].ToString()) + " </td></tr> ");
                            ReportString.Append(" <tr style='height: 20px;' ><td style='border-bottom: 1px solid #111;border-right: 1px solid #111;width:50%;' > " + Numberformat(row["Fab_Reuse_Stock_Qty"].ToString()) + "</td> <td style='border-bottom: 1px solid #111;' > " + Numberformat(row["Acc_Reuse_Stock_Qty"].ToString()) + " </td></tr> ");
                            ReportString.Append(" <tr style='height: 20px;' ><td style='border-bottom: 1px solid #111;border-right: 1px solid #111;width:50%;' > " + Numberformat(row["Fab_Used_Qty"].ToString()) + "</td> <td style='border-bottom: 1px solid #111;' > " + Numberformat(row["Acc_Used_Qty"].ToString()) + " </td></tr> ");
                            ReportString.Append(" </table> ");
                            ReportString.Append(" </td>");

                            //ReportString.Append(" <td valign='top' style='text-align:right' >" + Numberformat(row["FabLeftOverAmt"].ToString())
                            //    + "<br/><hr/> " + Numberformat(row["Fab_Dead_Stock_Qty"].ToString()) + " <br/><hr/> " + Numberformat(row["Fab_Reuse_Stock_Qty"].ToString()) + "<br/><hr/> " + Numberformat(row["Fab_Used_Qty"].ToString()) + " </td>");
                            //ReportString.Append(" <td valign='top' style='text-align:right' >" + Numberformat(row["AccLeftOverAmt"].ToString())
                            //    + " <br/><hr/> " + Numberformat(row["Acc_Dead_Stock_Qty"].ToString()) + " <br/><hr/>" + Numberformat(row["Acc_Reuse_Stock_Qty"].ToString()) + " <br/><hr/> " + Numberformat(row["Acc_Used_Qty"].ToString()) + "</td>");
                        }
                    }
                    else
                    {
                        // ReportString.Append(" <td valign='top' style='text-align:right;display:none;'  ></td>");
                        ReportString.Append(" <td valign='top' style='text-align:right;display:none;'  ></td>");
                    }

                }


                ReportString.Append(" </tr>");
            }
        }

        ReportString.Append("</tbody><tfoot> <tr> ");
        ReportString.Append(" <td align='left' valign='top'  style='text-align:left;font-weight: bold;'  >  </td>");
        //  ReportString.Append(" <td align='left' valign='top'  style='text-align:left;font-weight: bold;' >  </td>");
        //ReportString.Append(" <td align='left' valign='top'  style='text-align:left;font-weight: bold;' >  </td>");
        //  ReportString.Append(" <td align='left' valign='top'  style='text-align:left;font-weight: bold;' >  </td>");
        // ReportString.Append(" <td align='left' valign='top'  style='text-align:left;font-weight: bold;' >  </td>");
        ReportString.Append(" <td align='left' valign='top'  style='text-align:left;font-weight: bold;'> Grand Total </td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + OrderQty.ToString() + "</td>");
        // ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + CutQty.ToString() + "</td>");
        //  ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + CutDiff.ToString() + "</td>");
        //   ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round((((Convert.ToSingle(CutQty) - Convert.ToSingle(OrderQty)) * 100) / Convert.ToSingle(OrderQty)), 2).ToString() + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + SewQty.ToString() + "</td>");
        // ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + FinQty.ToString() + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
        //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + PackQty.ToString() + "</td>");
        // ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + ShippedQty.ToString() + "</td>");
        //  ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + ShipDiff.ToString() + "</td>");

        //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round((((Convert.ToSingle(ShippedQty) - Convert.ToSingle(OrderQty)) * 100) / Convert.ToSingle(OrderQty)), 2).ToString() + "</td>");

        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + SurplusQty.ToString() + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + (Fresh_First == 0 ? "" : Fresh_First.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + (Fresh_Second == 0 ? "" : Fresh_Second.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + (Reject == 0 ? "" : Reject.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + (PCS_Reject == 0 ? "" : PCS_Reject.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + (Top_Sample == 0 ? "" : Top_Sample.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + (Others == 0 ? "" : Others.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + (Short == 0 ? "" : Short.ToString()) + "</td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        if (ADMINRight == 1)
        {
            ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
            //ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        }
        ReportString.Append(" </tr>");

        ReportString.Append(" </tfoot> </table>");


        return ReportString.ToString();
    }

    public string Numberformat(string var)
    {
        return (var == "0" ? " " : var);
    }

    public string StyleBalReportExcel(DataTable dt, string FDate, string TDate, string download, int ADMINRight, string DirectkeyNo)
    {
        StringBuilder ReportString = new StringBuilder();
        string str = "";
        int OrderQty = 0, CutQty = 0, CutDiff = 0, SewQty = 0, FinQty = 0, ShippedQty = 0, ShipDiff = 0, SurplusQty = 0, Fresh_First = 0, Fresh_Second = 0
        , Reject = 0, PCS_Reject = 0, Top_Sample = 0, Others = 0, Short = 0, PackQty = 0;


        ReportString.Append(" <table id='Tblmain' width='1180px' border='1' class='G_FixedTableHeader' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 10.2px Tahoma; border-collapse: collapse;'>");
        ReportString.Append(" <thead>");

        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border: 2px solid grey'>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'  class='G_FixedTableCol'  >Sr. No.</th>");

        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;Min-width:80px'  class='G_FixedTableCol'  >Buyer</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;Min-width:80px'  class='G_FixedTableCol'  >Style</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;Min-width:80px'  class='G_FixedTableCol'  >Key#</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;Min-width:80px'  class='G_FixedTableCol'  >Premises</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;Min-width:60px'  class='G_FixedTableCol'  >Descr.</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;Min-width:60px'  class='G_FixedTableCol'  >Final Ship Date</th>");

        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' class='G_FixedTableCol'  >Order Qty</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' class='G_FixedTableCol'  >Cutting</th>");
       // ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' >Short/Excs </th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' class='G_FixedTableCol'  >Extra Cut% </th>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;'  class='G_FixedTableCol' >Shipped Qty</th>");

        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;Max-width:40px'  class='G_FixedTableCol' >Short/ Excs Ship</th>");

        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;'   class='G_FixedTableCol' >Sewing </th>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;'   class='G_FixedTableCol' >Finished Qty</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;'  class='G_FixedTableCol' >Packing </th>");


        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' class='G_FixedTableCol' >Surplus Qty</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' class='G_FixedTableCol' >Fresh (First)</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' class='G_FixedTableCol' >Fresh (Second)</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' class='G_FixedTableCol' >Reject</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' class='G_FixedTableCol' >P/C Reject</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' class='G_FixedTableCol' >Top / Sample</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' class='G_FixedTableCol' >Other</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' class='G_FixedTableCol' >Short</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'  class='G_FixedTableCol' >Remark</th>");
        if (ADMINRight == 1)
        {
            ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'  class='G_FixedTableCol'  >Fabric Left Over</th>");
            ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'  class='G_FixedTableCol'  >Fabric Dead</th>");
            ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'  class='G_FixedTableCol'  >Fabric Re-Usable</th>");
            ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'  class='G_FixedTableCol'  >Fabric Used</th>");

            ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'  class='G_FixedTableCol'  >Accessory Left Over</th>");
            ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'  class='G_FixedTableCol'  >Accessory Dead</th>");
            ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'  class='G_FixedTableCol'  >Accessory Re-Usable</th>");
            ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'  class='G_FixedTableCol'  >Accessory Used</th>");

        }


        ReportString.Append(" </tr> </thead> <tbody>");

        if (dt.Rows.Count > 0)
        {
            int count = 1;
            foreach (DataRow row in dt.Rows)
            {
                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='left' valign='top'  >" + count++ + "");
               
                ReportString.Append(" </td>");

                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Buyer"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["STYLENO"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Key_Number"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Premises"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["DESCRIPTION"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Final_Ship_Date"].ToString() + "</td>");


                ReportString.Append(" <td align='right' valign='top' style='text-align:right' > " + row["OrderQty"].ToString() + " </td>");


                ReportString.Append(" <td align='right' valign='top' style='text-align:right' > " + row["CutQty"].ToString() + " </td>");
              //  ReportString.Append(" <td align='right' valign='top' style='text-align:right' > " + row["CutDiff"].ToString() + " </td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' > " + row["CutDiffPer"].ToString() + "% </td>");
                ReportString.Append(" <td  valign='top' style='text-align:right' >" + row["ShippedQty"].ToString() + "</td>");
                ReportString.Append(" <td  valign='top' style='text-align:right' >" + row["ShipDiff"].ToString() + "</td>");

                ReportString.Append(" <td  valign='top' style='text-align:right' >" + row["SewQty"].ToString() + "</td>");
                ReportString.Append(" <td  valign='top' style='text-align:right' >" + row["FinQty"].ToString() + "</td>");
                ReportString.Append(" <td  valign='top' style='text-align:right' >" + row["PackQty"].ToString() + "</td>");





                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["SurplusQty"].ToString() + "</td>");
                if (row["SurplusQty"].ToString() != "")
                    SurplusQty += int.Parse(row["SurplusQty"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Fresh_First"].ToString() + "</td>");
                if (row["Fresh_First"].ToString() != "")
                    Fresh_First += int.Parse(row["Fresh_First"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Fresh_Second"].ToString() + "</td>");
                if (row["Fresh_Second"].ToString() != "")
                    Fresh_Second += int.Parse(row["Fresh_Second"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Reject"].ToString() + "</td>");
                if (row["Reject"].ToString() != "")
                    Reject += int.Parse(row["Reject"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["PCS_Reject"].ToString() + "</td>");
                if (row["PCS_Reject"].ToString() != "")
                    PCS_Reject += int.Parse(row["PCS_Reject"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Top_Sample"].ToString() + "</td>");
                if (row["Top_Sample"].ToString() != "")
                    Top_Sample += int.Parse(row["Top_Sample"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Others"].ToString() + "</td>");
                if (row["Others"].ToString() != "")
                    Others += int.Parse(row["Others"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Short"].ToString() + "</td>");
                if (row["Short"].ToString() != "")
                    Short += int.Parse(row["Short"].ToString());

                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Remarks"].ToString() + "</td>");


                if (ADMINRight == 1)
                {


                    if (int.Parse(row["GroupSRN"].ToString()) == 1)
                    {
                        if (int.Parse(row["GroupCnt"].ToString()) > 1)
                        {
                            ReportString.Append(" <td valign='top' style='text-align:right' rowspan=" + row["GroupCnt"].ToString() + " >" + Numberformat(row["FabLeftOverAmt"].ToString()) + "</td>");
                            ReportString.Append(" <td valign='top' style='text-align:right' rowspan=" + row["GroupCnt"].ToString() + " >" + Numberformat(row["Fab_Dead_Stock_Qty"].ToString()) + "</td>");
                            ReportString.Append(" <td valign='top' style='text-align:right' rowspan=" + row["GroupCnt"].ToString() + " >" + Numberformat(row["Fab_Reuse_Stock_Qty"].ToString()) + "</td>");
                            ReportString.Append(" <td valign='top' style='text-align:right' rowspan=" + row["GroupCnt"].ToString() + " >" + Numberformat(row["Fab_Used_Qty"].ToString()) + "</td>");

                            ReportString.Append(" <td valign='top' style='text-align:right' rowspan=" + row["GroupCnt"].ToString() + " >" + Numberformat(row["Acc_Reuse_Stock_Qty"].ToString()) + "</td>");
                            ReportString.Append(" <td valign='top' style='text-align:right' rowspan=" + row["GroupCnt"].ToString() + " >" + Numberformat(row["Acc_Dead_Stock_Qty"].ToString()) + "</td>");
                            ReportString.Append(" <td valign='top' style='text-align:right' rowspan=" + row["GroupCnt"].ToString() + " >" + Numberformat(row["Acc_Reuse_Stock_Qty"].ToString()) + "</td>");
                            ReportString.Append(" <td valign='top' style='text-align:right' rowspan=" + row["GroupCnt"].ToString() + " >" + Numberformat(row["Acc_Used_Qty"].ToString()) + "</td>");
                        }
                        else
                        {
                            ReportString.Append(" <td valign='top' style='text-align:right' >" + Numberformat(row["FabLeftOverAmt"].ToString()) + "</td>");
                            ReportString.Append(" <td valign='top' style='text-align:right' >" + Numberformat(row["Fab_Dead_Stock_Qty"].ToString()) + "</td>");
                            ReportString.Append(" <td valign='top' style='text-align:right' >" + Numberformat(row["Fab_Reuse_Stock_Qty"].ToString()) + "</td>");
                            ReportString.Append(" <td valign='top' style='text-align:right' >" + Numberformat(row["Fab_Used_Qty"].ToString()) + "</td>");

                            ReportString.Append(" <td valign='top' style='text-align:right' >" + Numberformat(row["Acc_Reuse_Stock_Qty"].ToString()) + "</td>");
                            ReportString.Append(" <td valign='top' style='text-align:right' >" + Numberformat(row["Acc_Dead_Stock_Qty"].ToString()) + "</td>");
                            ReportString.Append(" <td valign='top' style='text-align:right' >" + Numberformat(row["Acc_Reuse_Stock_Qty"].ToString()) + "</td>");
                            ReportString.Append(" <td valign='top' style='text-align:right' >" + Numberformat(row["Acc_Used_Qty"].ToString()) + "</td>");
                        }
                    }
                    else
                    {
                        // ReportString.Append(" <td valign='top' style='text-align:right;display:none;'  ></td>");
                       
                    }

                }


                ReportString.Append(" </tr>");
            }
        }

        ReportString.Append("</tbody> </table>");


        return ReportString.ToString();
    }

    public string StyleBalReportSummary(DataTable dt, string FDate, string TDate, string download, int ADMINRight)
    {
        //ExportToPDF obj = new ExportToPDF();
        //obj.ProcessRequest(HttpContext);

        //  DataTable dt = ds.Tables[0];
        StringBuilder ReportString = new StringBuilder();
        string str = "";
        int OrderQty = 0, CutQty = 0, CutDiff = 0, SewQty = 0, FinQty = 0, ShippedQty = 0, ShipDiff = 0, SurplusQty = 0, Fresh_First = 0, Fresh_Second = 0
        , Reject = 0, PCS_Reject = 0, Top_Sample = 0, Others = 0, Short = 0, PackQty = 0;


        ReportString.Append(" <table id='Tblmain' width='500px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 10.2px Tahoma; border-collapse: collapse;'>");
        ReportString.Append(" <thead>");


        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border: 2px solid grey'>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;Min-width:80px' >Premises</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' > Style Count  </th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' > Cutting  </th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;Max-width:40px'>Shipped </th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' >Surplus Qty</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' >Fresh First</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' >Fresh Second</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' >Reject</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' >PCS Reject</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' >Top Sample</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' >Others</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;' >Short</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;'>%</th>");
        ReportString.Append(" </tr> </thead> <tbody>");

        if (dt.Rows.Count > 0)
        {
            int count = 1;
            foreach (DataRow row in dt.Rows)
            {
                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >");
                ReportString.Append(row["Premises"].ToString() + " </td>");
                ReportString.Append(" <td valign='top' style='text-align:right' >");
                ReportString.Append(" " + row["StyleCount"].ToString() + "</td>");

                ReportString.Append(" <td valign='top' style='text-align:right' >");
                ReportString.Append(" " + row["CutQty"].ToString() + "</td>");

                ReportString.Append(" <td valign='top' style='text-align:right' >");
                ReportString.Append(" " + row["ShippedQty"].ToString() + "</td>");

                ReportString.Append(" <td valign='top' style='text-align:right' >");
                ReportString.Append(" " + row["SurplusQty"].ToString() + "</td>");

                ReportString.Append(" <td valign='top' style='text-align:right' >" + row["Fresh_First"].ToString() + "</td>");
                ReportString.Append(" <td valign='top' style='text-align:right' >" + row["Fresh_Second"].ToString() + "</td>");
                ReportString.Append(" <td valign='top' style='text-align:right' >" + row["Reject"].ToString() + "</td>");
                ReportString.Append(" <td valign='top' style='text-align:right' >" + row["PCS_Reject"].ToString() + "</td>");
                ReportString.Append(" <td valign='top' style='text-align:right' >" + row["Top_Sample"].ToString() + "</td>");
                ReportString.Append(" <td valign='top' style='text-align:right' >" + row["Others"].ToString() + "</td>");
                ReportString.Append(" <td valign='top' style='text-align:right' >" + row["Short"].ToString() + "</td>");

                ReportString.Append(" <td valign='top' style='text-align:right' >");
                ReportString.Append(" " + row["Sup_Per"].ToString() + "</td>");

                ReportString.Append(" </tr>");
            }
        }

        ReportString.Append("</tbody> ");

        ReportString.Append(" </table>");


        return ReportString.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string StyleFabricAccessoryStatusReport(DataSet ds)
    {
        DataTable dt = ds.Tables[0];

        StringBuilder StrRep = new StringBuilder();
        StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:100%' >");
        StrRep.Append("<thead>");

        StrRep.Append("<tr>");
        StrRep.Append("<td style='font-weight:bold;text-align:center;' colspan=9 > BUYER ORDER DETAIL REPORT FOR UNIT " + dt.Rows[0]["N_CompCode"].ToString() + " </td>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<th style='text-align:left;' >Fabric/Accessory</th>");
        StrRep.Append("<th style='text-align:right;' >Avg.</th>");
        StrRep.Append("<th style='text-align:left;' >Con.UOM</th>");
        StrRep.Append("<th style='text-align:right;' >Required</th>");
        StrRep.Append("<th style='text-align:left;' >Pur.UOM</th>");
        StrRep.Append("<th style='text-align:right;'>Req. Raised</th>");
        StrRep.Append("<th style='text-align:right;'>Reorder Qty</th>");
        StrRep.Append("<th style='text-align:right;'>P.O. Qty</th>");
        StrRep.Append("<th style='text-align:right;'>Recieved Qty </th>");
        StrRep.Append("<th style='text-align:right;'>Bal. Qty to be Rec.</th>");
        StrRep.Append("<th style='text-align:right;'>Issue Qty </th>");
        StrRep.Append("<th style='text-align:right;'>Qty in Stock </th>");
        StrRep.Append("<th style='text-align:right;'>Qty In Stock (%)</th>");
        StrRep.Append("</tr>");

        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr>");
            StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Fabdet"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["AvgOfcutting_avg"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["UOM"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["SumOfConsumption"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Purchase_unit"].ToString() + "</td>");

            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["AvgOfcutting_avg"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["AvgOfcutting_avg"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["AvgOfcutting_avg"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["AvgOfcutting_avg"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["AvgOfcutting_avg"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["AvgOfcutting_avg"].ToString() + "</td>");

            StrRep.Append("</tr>");
        }
        StrRep.Append("</tbody>");
        StrRep.Append("</table>");
        return StrRep.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BuyerOrderDetailReport(DataSet ds, string FDate, string TDate)
    {
        DataTable dt = ds.Tables[0];

        StringBuilder StrRep = new StringBuilder();
        StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:100%' >");
        StrRep.Append("<thead>");

        StrRep.Append("<tr>");
        StrRep.Append("<td style='font-weight:bold;text-align:center;' colspan=9 >  ORDER DETAIL(WITH SMV) FOR UNIT " + dt.Rows[0]["N_CompCode"].ToString() + " </td>");
        StrRep.Append("</tr>");
        StrRep.Append("<tr>");
        StrRep.Append("<td style='font-weight:bold;text-align:center;' colspan=9 > " + FDate + " To " + TDate + "  </td>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<th style='text-align:left;' >Buyer</th>");
        StrRep.Append("<th style='text-align:left;' >Style</th>");
        StrRep.Append("<th style='text-align:left;' >Description</th>");
        StrRep.Append("<th style='text-align:left;' >Colour</th>");
        StrRep.Append("<th style='text-align:right;'>Qty</th>");
        StrRep.Append("<th style='text-align:left;' >Delivery Date</th>");
        StrRep.Append("<th style='text-align:left;' >Mode</th>");
        StrRep.Append("<th style='text-align:left;' >SMV</th>");
        StrRep.Append("<th style='text-align:left;' >Remark</th>");
        StrRep.Append("</tr>");

        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr>");

            StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Buyer"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["STYLENO"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["DESCRIPTION"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Colour"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Qty"].ToString() + "</td>");

            StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["DeliveryDate"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["FIRST_MODE"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["SMV"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;border-top: 1px;'></td>");

            StrRep.Append("</tr>");
        }
        StrRep.Append("</tbody>");
        StrRep.Append("</table>");
        return StrRep.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string PreSewingCostComparisonReport(DataTable dtt, string Date)
    {

        StringBuilder StrRep = new StringBuilder();

        StrRep.Append("<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ");
        StrRep.Append("<tr> <td class='GridHeader_Vista' style='border:None; padding-right: 2px;font-weight: bold; font-Size: 16px;text-align:Center'  Colspan=12>  RICHA GROUP <span style='text-align:right;font-size: 10px;float: right;' > As on " + Date + " </span></td></tr>");
        StrRep.Append("<tr> <td class='GridHeader_Vista' style='border:None; padding-right: 2px;font-weight: bold; font-Size: 16px;text-align:Center' Colspan=12> Cost Comparison of IE Target & Actual Production Cost </td></tr>");

        StrRep.Append("<tr> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'Rowspan=2 >  Premises </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'  Rowspan=2> Buyer  </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'  Rowspan=2 > Style No. </td> ");
        //StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'  Rowspan=2 > Key Number </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'  Rowspan=2 > Desc </td> ");
        //StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'  Rowspan=2> PD Merchant </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' Rowspan=2 > Bo. Qty </td> ");

        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:Center' Colspan=2 > Qty </td> ");

        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:Center'  Rowspan=2> Sewing SMV</td> ");

        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' Rowspan=2 > IE Target </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' Rowspan=2 > Merchant Target Cost </td> ");

        //  StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' Rowspan=2 > Taken In Costing </td> ");

        //   StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' Rowspan=2 >  Prod. Days </td> ");

        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:Center' Colspan=2 > Rate </td> ");


        StrRep.Append("</tr><tr> ");


        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Plan Till Date </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Achieved Till Date </td> ");

        //StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  SMV</td> ");
        //StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Per Min Cost </td> ");
        //StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Eff. </td> ");
        //StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Target </td> ");

        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Plan Till Date </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Achieved Till Date </td> ");
        //StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Plan For <br/> " + Date + "  </td> ");
        //StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Achieved <br/> " + Date + " </td> ");

        //StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Plan For <br/> " + Date + "  </td> ");
        //StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Achieved <br/> " + Date + " </td> ");

        StrRep.Append("</tr><tr> ");

        foreach (DataRow row in dtt.Rows)
        {
            StrRep.Append(" <tr> ");
            StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["Premises"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["Buyer"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["StyleNo"].ToString() + " </td> ");
            //  StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["key_number"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["Descr"].ToString() + " </td> ");
            //  StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["PDMerchant"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >  " + row["Qty"].ToString() + " </td> ");


            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["PlanQty"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["ProdQty"].ToString() + " </td> ");


            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["SMV"].ToString() + " </td> ");
            //StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["Per_min_Cost"].ToString() + " </td> ");
            //StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["FR_EFF"].ToString() + " </td> ");
            //StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["Target"].ToString() + " </td> ");

            // StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["ProdQty"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["Target"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["Mer_TargetCost"].ToString() + " </td> ");
            // StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["Budget"].ToString() + " </td> ");

            //   StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["ProdCount"].ToString() + " </td> ");

            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["TargetProdCost"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["ActProdCost"].ToString() + " </td> ");
            //StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["TodayTargetProdCost"].ToString() + " </td> ");
            //StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["TodayActProdCost"].ToString() + " </td> ");


            //StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["TodayPlan"].ToString() + " </td> ");
            //StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["TodayProduction"].ToString() + " </td> ");

            StrRep.Append(" </tr> ");
        }


        StrRep.Append(" </table> ");


        return StrRep.ToString();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string PreSewingCostComparisonReportOld(DataTable dtt, string Date)
    {

        StringBuilder StrRep = new StringBuilder();

        StrRep.Append("<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ");
        StrRep.Append("<tr> <td class='GridHeader_Vista' style='border:None; padding-right: 2px;font-weight: bold; font-Size: 16px;text-align:Center'  Colspan=21>  RICHA GROUP <span style='text-align:right;font-size: 10px;float: right;' > As on " + Date + " </span></td></tr>");
        StrRep.Append("<tr> <td class='GridHeader_Vista' style='border:None; padding-right: 2px;font-weight: bold; font-Size: 16px;text-align:Center' Colspan=21> Cost Comparison of IE Target & Actual Production Cost </td></tr>");

        StrRep.Append("<tr> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'Rowspan=2 >  Premises </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'  Rowspan=2> Buyer  </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'  Rowspan=2 > Style No. </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'  Rowspan=2 > Key Number </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'  Rowspan=2 > Desc </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'  Rowspan=2> PD Merchant </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' Rowspan=2 > Qty </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:Center' Colspan=4> Sewing </td> ");
        //  StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' Rowspan=2 > Produced Qty </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' Rowspan=2 > IE Target </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' Rowspan=2 > Merchant Target Cost </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' Rowspan=2 > Taken In Costing </td> ");

        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:Center' Colspan=4 > Rate </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:Center' Colspan=4 > Qty </td> ");

        //StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:Center' Colspan=2 > Target Till Date </td> ");
        //StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:Center' Colspan=2 > Achieve Till Date </td> ");
        //StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:Center' Colspan=2 > Target For <br/> "+ Date + "  </td> ");
        //StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:Center' Colspan=2 > Achieve For<br/> " + Date + "  </td> ");

        StrRep.Append("</tr><tr> ");

        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  SMV</td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Per Min Cost </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Eff. </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Target </td> ");

        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Plan Till Date </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Achieved Till Date </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Plan For <br/> " + Date + "  </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Achieved <br/> " + Date + " </td> ");

        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Plan Till Date </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Achieved Till Date </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Plan For <br/> " + Date + "  </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Achieved <br/> " + Date + " </td> ");

        //StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Qty </td> ");
        //StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Avg. Rate </td> ");
        //StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Qty </td> ");
        //StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Avg. Rate </td> ");
        //StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Qty </td> ");
        //StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Avg. Rate </td> ");
        //StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Qty </td> ");
        //StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Avg. Rate </td> ");

        StrRep.Append("</tr><tr> ");

        foreach (DataRow row in dtt.Rows)
        {
            StrRep.Append(" <tr> ");
            StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["Premises"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["Buyer"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["StyleNo"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["key_number"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["Descr"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["PDMerchant"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >  " + row["Qty"].ToString() + " </td> ");

            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["SMV"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["Per_min_Cost"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["FR_EFF"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["Target"].ToString() + " </td> ");

            // StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["ProdQty"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["Target"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["Mer_TargetCost"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["Budget"].ToString() + " </td> ");


            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["TargetProdCost"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["ActProdCost"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["TodayTargetProdCost"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["TodayActProdCost"].ToString() + " </td> ");

            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["PlanQty"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["ProdQty"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["TodayPlan"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >" + row["TodayProduction"].ToString() + " </td> ");

            StrRep.Append(" </tr> ");
        }


        StrRep.Append(" </table> ");


        return StrRep.ToString();
    }
    //[WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    //public static string PreSewingCostComparisonReport(DataTable dtt)
    //{
    //    StringBuilder StrRep = new StringBuilder();

    //    StrRep.Append("<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ");
    //    StrRep.Append("<tr> <td class='GridHeader_Vista' style='border:None; padding-right: 2px;font-weight: bold; font-Size: 16px;text-align:Center'  Colspan=15>  RICHA GROUP</td></tr>");
    //    StrRep.Append("<tr> <td class='GridHeader_Vista' style='border:None; padding-right: 2px;font-weight: bold; font-Size: 16px;text-align:Center' Colspan=15> Cost Comparison of IE Target & Actual Production Cost </td></tr>");

    //    StrRep.Append("<tr> ");
    //    StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'Rowspan=2 >  Premises </td> ");
    //    StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'  Rowspan=2> Buyer  </td> ");
    //    StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'  Rowspan=2 > Style No. </td> ");
    //    StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'  Rowspan=2 > Key Number </td> ");
    //    StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'  Rowspan=2 > Desc </td> ");
    //    StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'  Rowspan=2> PD Merchant </td> ");
    //    StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' Rowspan=2 > Qty </td> ");        
    //    StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:Center' Colspan=4> Sewing </td> ");        
    //    StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' Rowspan=2 > Produced Qty </td> ");
    //    StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' Rowspan=2 > IE Target </td> ");
    //    StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' Rowspan=2 > Taken In Costing </td> ");
    //    StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' Rowspan=2 > Actual Prod. Cost </td> ");
    //    StrRep.Append("</tr><tr> ");

    //    StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  SMV</td> ");
    //    StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Per Min Cost </td> ");
    //    StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Eff. </td> ");
    //    StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Target </td> ");

    //    StrRep.Append("</tr><tr> ");

    //    foreach (DataRow row in dtt.Rows)
    //    {
    //        StrRep.Append(" <tr> ");
    //        StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["Premises"].ToString() + " </td> ");
    //        StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["Buyer"].ToString() + " </td> ");
    //        StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["StyleNo"].ToString() + " </td> ");
    //        StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["key_number"].ToString() + " </td> ");
    //        StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["Descr"].ToString() + " </td> ");
    //        StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["PDMerchant"].ToString() + " </td> ");
    //        StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >  " + row["Qty"].ToString() + " </td> ");

    //        StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >  " + row["SMV"].ToString() + " </td> ");
    //        StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >  " + row["Per_min_Cost"].ToString() + " </td> ");
    //        StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >  " + row["FR_EFF"].ToString() + " </td> ");
    //        StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >  " + row["Target"].ToString() + " </td> ");

    //        StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >  " + row["ProdQty"].ToString() + " </td> ");
    //        StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >  " + row["Target"].ToString() + " </td> ");
    //        StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >  " + row["Budget"].ToString() + " </td> ");
    //        StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >  " + row["ActProdCost"].ToString() + " </td> ");
    //        StrRep.Append(" </tr> ");
    //    }


    //    StrRep.Append(" </table> ");


    //    return StrRep.ToString();
    //}
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string PostSewingCostComparisonReport(DataTable dtt)
    {
        StringBuilder StrRep = new StringBuilder();

        StrRep.Append("<table width='100%' border='1' cellspacing='2' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ");
        StrRep.Append("<tr> <td class='GridHeader_Vista' style='border:None; padding-right: 2px;font-weight: bold; font-Size: 16px;text-align:Center'  Colspan=13>  RICHA GROUP</td></tr>");
        StrRep.Append("<tr> <td class='GridHeader_Vista' style='border:None; padding-right: 2px;font-weight: bold; font-Size: 16px;text-align:Center' Colspan=13> Post Sewing Cost Comparison</td></tr>");

        StrRep.Append("<tr> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'  Rowspan=2> Buyer  </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'  Rowspan=2 > Style No. </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'  Rowspan=2 > Key Number </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'  Rowspan=2 > Desc </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' Rowspan=2 > Qty </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' Rowspan=2 >  Shipped Qty </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' Rowspan=2 >  Shipped Date </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'Rowspan=2 >  Prod Unit </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'  Rowspan=2> PD Merchant </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:Center'  Colspan=6> Sewing </td> ");
        StrRep.Append("</tr><tr> ");

        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Budget </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  SMV</td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > PMC </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Eff </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  As Per I.E </td> ");
        StrRep.Append("<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Actual </td> ");
        StrRep.Append("</tr><tr> ");

        foreach (DataRow row in dtt.Rows)
        {
            StrRep.Append(" <tr> ");
            StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["Buyer"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["StyleNo"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["key_number"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["Descr"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >  " + row["Qty"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >  " + row["ShippedQty"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["Final_Ship_Date"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["ProdPremises"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-left: 2px'  >  " + row["PDMerchant"].ToString() + " </td> ");

            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >  " + row["Budget"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >  " + row["SMV"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >  " + row["Per_min_Cost"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >  " + row["FR_EFF"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >  " + row["Target"].ToString() + " </td> ");
            StrRep.Append(" <td style='border:1px solid black; padding-right: 2px; text-align:right;' >  " + row["ActRate"].ToString() + " </td> ");
            StrRep.Append(" </tr> ");
        }
        StrRep.Append(" </table> ");
        return StrRep.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string PendingAccessoryReport(DataSet ds, string FDate, string TDate, string R_MOQ, string download, string DirectkeyNo)
    {
        DataTable dt = ds.Tables[0];

        StringBuilder StrRep = new StringBuilder();

        if (download != "2")
        {
            StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD G_FixedTableHeader' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;' >");
            StrRep.Append("<thead>");


            //if (ds.Tables[1].Rows.Count > 0)
            //    StrRep.Append("<td style='font-weight:bold;text-align:left;' colspan=3 > Production Premises : " + ds.Tables[1].Rows[0][0].ToString() + "  </td>");
            //else
            //    StrRep.Append("<td style='font-weight:bold;text-align:right;' colspan=3 >  </td>");

            if (DirectkeyNo == "")
            {
                StrRep.Append("<tr>");
                StrRep.Append("<td style='font-weight:bold;text-align:right;' colspan=28> " + FDate + " To " + TDate + "  </td>");
                StrRep.Append("</tr>");
            }
            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
            StrRep.Append("<th style='text-align:left;' RowSpan=2  class='G_FixedTableCol' >Buyer</th>");
            StrRep.Append("<th style='text-align:left;' RowSpan=2   class='G_FixedTableCol'>Style</th>");
            StrRep.Append("<th style='text-align:left;' >PD Merchant </th>");
            StrRep.Append("<th style='text-align:left;' RowSpan=2 >Description</th>");
            StrRep.Append("<th style='min-width:60px;max-width:60px;text-align:left' RowSpan=2  > Ship Date</th>");
            StrRep.Append("<th style='min-width:60px;max-width:60px;text-align:right;'  > BO Qty.</th>");
            StrRep.Append("<th style='text-align:left;'  RowSpan=2  >Accessory</th>");
            StrRep.Append("<th style='text-align:left;'  RowSpan=2 >Type</th>");
            StrRep.Append("<th style='text-align:left;'  RowSpan=2 >Size</th>");
            StrRep.Append("<th style='text-align:left;'  RowSpan=2 >Colour</th>");

            StrRep.Append("<th style='text-align:left;'  RowSpan=2 >UOM</th>");
            StrRep.Append("<th style='text-align:Center;' Colspan=2 > Rate</th>");
            // StrRep.Append("<th style='text-align:Center;'  Colspan=2 > Qty</th>");

            StrRep.Append("<th style='text-align:right;'  RowSpan=2 > Required </th>");
            StrRep.Append("<th style='text-align:right;'  RowSpan=2 > Requsition </th>");

            StrRep.Append("<th style='text-align:Center;' Colspan=2 > Extra </th>");
            if (R_MOQ != "2")
                StrRep.Append("<th style='text-align:Center;' Colspan=2  > MOQ  </th>");

            StrRep.Append("<th style='text-align:right;min-width:60px;max-width:60px;'> Order Qty.</th>");
            StrRep.Append("<th style='text-align:right;'  RowSpan=2  > Reordered Qty</th>");

            StrRep.Append("<th style='text-align:Center;' RowSpan=2 > Transfer From Reusable </ th>");
            StrRep.Append("<th style='text-align:Center;' RowSpan=2 > Used </ th>");

            StrRep.Append("<th style='text-align:Center;' Colspan=3 > Balance</th>");
            StrRep.Append("<th style='text-align:right;' RowSpan=2 > Used In Reusable </th>");
            StrRep.Append("<th style='text-align:right;' RowSpan=2 > Avg. Rate</th>");
            StrRep.Append("<th style='text-align:right;' RowSpan=2 > Value </th>");
            StrRep.Append("<th style='text-align:right;' ' RowSpan=2  ></th>");
            StrRep.Append("</tr>");


            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");

            StrRep.Append("<th style='text-align:left;' > Prod Merchant</th>");
            StrRep.Append("<th style='min-width:60px;max-width:60px;text-align:right;' >  Ship Qty.</th>");
            StrRep.Append("<th style='text-align:right;'> Budget </th>");
            StrRep.Append("<th style='text-align:right;'> Actual </th>");



            StrRep.Append("<th style='text-align:right;'> Qty </th>");
            StrRep.Append("<th style='text-align:right;'> % </th>");
            if (R_MOQ != "2")
            {
                StrRep.Append("<th style='text-align:right;'> Qty</th>");
                StrRep.Append("<th style='text-align:right;'> % </th>");
            }
            StrRep.Append("<th style='text-align:right;min-width:60px;max-width:60px;'> Rec Qty.</th>");

            StrRep.Append("<th style='text-align:right;' >In Store</th>");
            StrRep.Append("<th style='text-align:right;' >In Reusable</th>");
            StrRep.Append("<th style='text-align:right;' >In Dead Stock</th>");
            //StrRep.Append("<th style='text-align:right;' ></th>");
            StrRep.Append("</tr>");

            StrRep.Append("</thead>");
            StrRep.Append("<tbody>");

            int cnt = 0;

            string ProdPremises = "";

            string buyer = "", KeyNo = "", FR_StyleNO = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i]["ProdPremises"].ToString() != ProdPremises)
                {
                    ProdPremises = dt.Rows[i]["ProdPremises"].ToString();

                    StrRep.Append("<tr>");
                    StrRep.Append("<td style='font-weight:bold;text-align:Left;' colspan=27 > Production Premises :- " + ProdPremises + "  </td>");
                    StrRep.Append("</tr>");

                }

                StrRep.Append("<tr>");
                if (dt.Rows[i]["keySrNo"].ToString() == "1")
                {
                    string keyRowCount = "1", RowSpan = "";
                    if (keyRowCount != dt.Rows[i]["keyRowCount"].ToString())
                        RowSpan = "RowSpan='" + dt.Rows[i]["keyRowCount"].ToString() + "'";


                    StrRep.Append("<td  style='text-align:left;border-top: 1px;' " + RowSpan + " class='G_FixedTableCol' >" + dt.Rows[i]["Buyer"].ToString() + "</td>");
                    StrRep.Append("<td  style='text-align:left;border-top: 1px;' " + RowSpan + " class='G_FixedTableCol'>" + dt.Rows[i]["FR_StyleNO"].ToString() + "<br/> " + dt.Rows[i]["KEY_NUMBER"].ToString() + "</td>");
                    StrRep.Append("<td  style='text-align:left;border-top: 1px;' " + RowSpan + ">" + dt.Rows[i]["PDMerchant"].ToString() + "<br/> " + dt.Rows[i]["ProdMerchant"].ToString() + "</td>");
                    StrRep.Append("<td  style='text-align:left;border-top: 1px;' " + RowSpan + ">" + dt.Rows[i]["Descr"].ToString() + "</td>");
                    StrRep.Append("<td  style='text-align:left;border-top: 1px;min-width:60px;max-width:60px;' " + RowSpan + ">" + dt.Rows[i]["Final_Ship_Date"].ToString() + "</td>");
                    StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;' " + RowSpan + ">" + dt.Rows[i]["OrderQty"].ToString() + "<br/> " + dt.Rows[i]["ShippedQty"].ToString() + "</td>");
                }

                //if (buyer != dt.Rows[i]["Buyer"].ToString() || FR_StyleNO != dt.Rows[i]["FR_StyleNO"].ToString() || KeyNo != dt.Rows[i]["KEY_NUMBER"].ToString())
                //{
                //    StrRep.Append("<td  style='text-align:left;border-top: 1px;' >" + dt.Rows[i]["Buyer"].ToString() + "</td>");
                //    StrRep.Append("<td  style='text-align:left;border-top: 1px;' >" + dt.Rows[i]["FR_StyleNO"].ToString() + "<br/> " + dt.Rows[i]["KEY_NUMBER"].ToString() + "</td>");
                //    StrRep.Append("<td  style='text-align:left;border-top: 1px;' >" + dt.Rows[i]["PDMerchant"].ToString() + "<br/> " + dt.Rows[i]["ProdMerchant"].ToString() + "</td>");
                //    StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Descr"].ToString() + "</td>");
                //    StrRep.Append("<td  style='text-align:left;border-top: 1px;min-width:60px;max-width:60px;'>" + dt.Rows[i]["Final_Ship_Date"].ToString() + "</td>");
                //    StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;' >" + dt.Rows[i]["OrderQty"].ToString() + "<br/> " + dt.Rows[i]["ShippedQty"].ToString() + "</td>");

                //    buyer = dt.Rows[i]["Buyer"].ToString();
                //    FR_StyleNO = dt.Rows[i]["FR_StyleNO"].ToString();
                //    KeyNo = dt.Rows[i]["KEY_NUMBER"].ToString();
                //}
                //else
                //{
                //    StrRep.Append("<td  style='text-align:left;border-top: 1px;'  ></td>");
                //    StrRep.Append("<td  style='text-align:left;border-top: 1px;' ></td>");
                //    StrRep.Append("<td  style='text-align:left;border-top: 1px;' ></td>");
                //    StrRep.Append("<td  style='text-align:left;border-top: 1px;' ></td>");
                //    StrRep.Append("<td  style='text-align:left;border-top: 1px;min-width:60px;max-width:60px;' </td>");
                //    StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;'></td>");

                //}
                //}
                //else
                //{
                //    StrRep.Append("<td  style='text-align:left;border-top: 1px;display:none;'></td>");
                //    StrRep.Append("<td  style='text-align:left;border-top: 1px;display:none;'></td>");
                //    StrRep.Append("<td  style='text-align:left;border-top: 1px;display:none;'></td>");
                //    StrRep.Append("<td  style='text-align:left;border-top: 1px;display:none;'></td>");
                //    StrRep.Append("<td  style='text-align:left;border-top: 1px;display:none;'></td>");
                //    StrRep.Append("<td  style='text-align:left;border-top: 1px;display:none;'></td>");
                //}

                StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Accessory"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Type"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["SIZEs"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Colour"].ToString() + "</td>");

                StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Units"].ToString() + "</td>");

                // if (dt.Rows[i]["MaterialSrNo"].ToString() == "1")
                //  {
                //   string MaterialRowCount = "1", RowSpan = "";
                //   if (MaterialRowCount != dt.Rows[i]["MaterialRowCount"].ToString())
                //       RowSpan = "RowSpan='" + dt.Rows[i]["MaterialRowCount"].ToString() + "'";  " + RowSpan + "
                StrRep.Append("<td  style='text-align:right;border-top: 1px;' >" + dt.Rows[i]["Budget"].ToString() + "</td>");
                //  }
                //else
                //{
                //    StrRep.Append("<td  style='text-align:left;border-top: 1px;display:none;'></td>");
                //}

                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["ActualValue"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Req_qty"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Requsition_qty"].ToString() + "</td>");
                //StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;'>" + dt.Rows[i]["ExtraQty"].ToString() + "</td>");
                //StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;'>" + dt.Rows[i]["ExtraPer"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["ExtraQty"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["ExtraPer"].ToString() + "</td>");
                if (R_MOQ != "2")
                {
                    StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Moq_Qty"].ToString() + "</td>");
                    StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["MoqPer"].ToString() + "</td>");
                }
                StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;'>" + dt.Rows[i]["po_Qty"].ToString() + "<br/> " + dt.Rows[i]["Grn_Fresh_Qty"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Reordered_Qty"].ToString() + "</td>");

                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Grn_Stock_Qty"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["UsedQty"].ToString() + "</td>");

                //StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Qty_In_Stock"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Qty_In_Stock"].ToString());
                StrRep.Append("</td>");

                //StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["InStockAmt"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Reuse_Stock_qty"].ToString() + "</td>");
                //StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Transfer_Amt"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Dead_Stock_Qty"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["ReuseQty"].ToString() + "</td>");

                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Qty_In_StockRate"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Qty_In_StockAmt"].ToString() + "</td>");

                StrRep.Append("<td>");
                if (dt.Rows[i]["Qty_In_Stock"].ToString() != "0")
                {
                    StrRep.Append("<img id='imgReusable-1' src='/images/AddImange.jpg' style='height:20px;width:20px;vertical-align:middle' class='no-print' ");
                    StrRep.Append(" onclick='OpenAccLeftOverPopup(\"" + dt.Rows[i]["Key_Number"].ToString() + "\",\"" + dt.Rows[i]["MaterialID"].ToString()
                        + "\",\"" + dt.Rows[i]["AccType"].ToString() + "\",\"" + dt.Rows[i]["SizeID"].ToString() + "\",\"" + dt.Rows[i]["ColorID"].ToString()
                        + "\",\"" + dt.Rows[i]["Purchase_Type"].ToString() + "\",\"" + dt.Rows[i]["Process"].ToString() + "\",\"" + dt.Rows[i]["ID"].ToString()
                        + "\",\"" + dt.Rows[i]["Units"].ToString() + "\",\"" + dt.Rows[i]["Rate"].ToString() + "\");'>");
                }
                StrRep.Append("</td>");

                StrRep.Append("</tr>");
            }
            StrRep.Append("</tbody>");
            StrRep.Append("</table>");
        }
        else
        {

            StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;' >");
            StrRep.Append("<thead>");
            StrRep.Append("<tr>");

            //if (ds.Tables[1].Rows.Count > 0)
            //    StrRep.Append("<td style='font-weight:bold;text-align:left;' colspan=3 > Production Premises : " + ds.Tables[1].Rows[0][0].ToString() + "  </td>");
            //else
            //    StrRep.Append("<td style='font-weight:bold;text-align:right;' colspan=3 >  </td>");


            StrRep.Append("<td style='font-weight:bold;text-align:right;' colspan=26 > " + FDate + " To " + TDate + "  </td>");
            StrRep.Append("</tr>");
            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
            StrRep.Append("<th style='text-align:left;'  >Premises</th>");
            StrRep.Append("<th style='text-align:left;'  >Buyer</th>");
            StrRep.Append("<th style='text-align:left;'  >Style</th>");
            StrRep.Append("<th style='text-align:left;'  >Key#</th>");
            StrRep.Append("<th style='text-align:left;'  >PD Merchant </th>");
            StrRep.Append("<th style='text-align:left;'  >Prod Merchant </th>");
            StrRep.Append("<th style='text-align:left;'  >Description</th>");
            StrRep.Append("<th style='min-width:60px;max-width:60px;text-align:left'    > Ship Date</th>");
            StrRep.Append("<th style='min-width:60px;max-width:60px;text-align:right;'    > BO Qty.</th>");
            StrRep.Append("<th style='min-width:60px;max-width:60px;text-align:right;'   >  Ship Qty.</th>");
            StrRep.Append("<th style='text-align:left;'     >Accessory</th>");
            StrRep.Append("<th style='text-align:left;'    >Type</th>");
            StrRep.Append("<th style='text-align:left;'    >Size</th>");
            StrRep.Append("<th style='text-align:left;'    >Colour</th>");
            StrRep.Append("<th style='text-align:left;'    >UOM</th>");
            StrRep.Append("<th style='text-align:Center;'  > Budget Rate</th>");
            StrRep.Append("<th style='text-align:Center;'  > Actual Rate</th>");
            // StrRep.Append("<th style='text-align:Center;'  Colspan=2 > Qty</th>");

            StrRep.Append("<th style='text-align:right;'   > Required </th>");
            StrRep.Append("<th style='text-align:right;'   > Requsition </th>");

            StrRep.Append("<th style='text-align:Center;'   > Extra Qty </th>");
            StrRep.Append("<th style='text-align:Center;'   > Extra % </th>");
            if (R_MOQ != "2")
            {
                StrRep.Append("<th style='text-align:Center;'  > MOQ Qty  </th>");
                StrRep.Append("<th style='text-align:Center;'  > MOQ % </th>");
            }

            StrRep.Append("<th style='text-align:right;min-width:60px;max-width:60px;'   > Order Qty.</th>");
            StrRep.Append("<th style='text-align:right;min-width:60px;max-width:60px;'  > Rec Qty.</th>");

            StrRep.Append("<th style='text-align:right;'    > Reorder </th>");
            StrRep.Append("<th style='text-align:Center;'  > Transfer From Reusable </ th>");
            StrRep.Append("<th style='text-align:Center;'  > Used </ th>");

            StrRep.Append("<th style='text-align:Center;'  > Balance In Store</th>");
            StrRep.Append("<th style='text-align:Center;'  > Balance In Reusable</th>");
            StrRep.Append("<th style='text-align:Center;'  > Balance In Dead Stock</th>");

            StrRep.Append("<th style='text-align:right;'   > Used In Reusable </th>");
            StrRep.Append("<th style='text-align:right;'   > Avg. Rate</th>");
            StrRep.Append("<th style='text-align:right;'   > Value </th>");
            StrRep.Append("<th style='text-align:right;'    ></th>");
            StrRep.Append("</tr>");


            //StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");


            //StrRep.Append("<th style='text-align:right;'> Budget </th>");
            //StrRep.Append("<th style='text-align:right;'> Actual </th>");



            //StrRep.Append("<th style='text-align:right;'> Qty </th>");
            //StrRep.Append("<th style='text-align:right;'> % </th>");
            //if (R_MOQ != "2")
            //{
            //    StrRep.Append("<th style='text-align:right;'> Qty</th>");
            //    StrRep.Append("<th style='text-align:right;'> % </th>");
            //}


            //StrRep.Append("<th style='text-align:right;' >In Store</th>");
            //StrRep.Append("<th style='text-align:right;' >In Reusable</th>");
            //StrRep.Append("<th style='text-align:right;' >In Dead Stock</th>");

            //StrRep.Append("</tr>");

            StrRep.Append("</thead>");
            StrRep.Append("<tbody>");

            int cnt = 0;

            string ProdPremises = "";

            string buyer = "", KeyNo = "", FR_StyleNO = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i]["ProdPremises"].ToString() != ProdPremises)
                {
                    ProdPremises = dt.Rows[i]["ProdPremises"].ToString();

                    //StrRep.Append("<tr>");
                    //StrRep.Append("<td style='font-weight:bold;text-align:Left;' colspan=25 > Production Premises :- " + ProdPremises + "  </td>");
                    //StrRep.Append("</tr>");

                }

                StrRep.Append("<tr>");
                StrRep.Append("<td style='text-align:Left;'  >  " + dt.Rows[i]["ProdPremises"].ToString() + "  </td>");

                //if (dt.Rows[i]["keySrNo"].ToString() == "1")
                //{
                //    string keyRowCount = "1", RowSpan = "";
                //    if (keyRowCount != dt.Rows[i]["keyRowCount"].ToString())
                //        RowSpan = "RowSpan='" + dt.Rows[i]["keyRowCount"].ToString() + "'";


                    StrRep.Append("<td  style='text-align:left;border-top: 1px;'  >" + dt.Rows[i]["Buyer"].ToString() + "</td>");
                    StrRep.Append("<td  style='text-align:left;border-top: 1px;' >" + dt.Rows[i]["FR_StyleNO"].ToString() + "</td>");
                    StrRep.Append("<td  style='text-align:left;border-top: 1px;' >" + dt.Rows[i]["KEY_NUMBER"].ToString() + "</td>");
                    StrRep.Append("<td  style='text-align:left;border-top: 1px;' >" + dt.Rows[i]["PDMerchant"].ToString() + "</td>");
                    StrRep.Append("<td  style='text-align:left;border-top: 1px;' >" + dt.Rows[i]["ProdMerchant"].ToString() + "</td>");
                    StrRep.Append("<td  style='text-align:left;border-top: 1px;' >" + dt.Rows[i]["Descr"].ToString() + "</td>");
                    StrRep.Append("<td  style='text-align:left;border-top: 1px;min-width:60px;max-width:60px;'   >" + dt.Rows[i]["Final_Ship_Date"].ToString() + "</td>");
                    StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;'  >" + dt.Rows[i]["OrderQty"].ToString() + "</td>");
                    StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;'  >" + dt.Rows[i]["ShippedQty"].ToString() + "</td>");
              //  }


                StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Accessory"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Type"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["SIZEs"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Colour"].ToString() + "</td>");

                StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Units"].ToString() + "</td>");

                // if (dt.Rows[i]["MaterialSrNo"].ToString() == "1")
                //  {
                //   string MaterialRowCount = "1", RowSpan = "";
                //   if (MaterialRowCount != dt.Rows[i]["MaterialRowCount"].ToString())
                //       RowSpan = "RowSpan='" + dt.Rows[i]["MaterialRowCount"].ToString() + "'";  " + RowSpan + "
                StrRep.Append("<td  style='text-align:right;border-top: 1px;' >" + dt.Rows[i]["Budget"].ToString() + "</td>");
                //  }
                //else
                //{
                //    StrRep.Append("<td  style='text-align:left;border-top: 1px;display:none;'></td>");
                //}

                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["ActualValue"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Req_qty"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Requsition_qty"].ToString() + "</td>");
                //StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;'>" + dt.Rows[i]["ExtraQty"].ToString() + "</td>");
                //StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;'>" + dt.Rows[i]["ExtraPer"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["ExtraQty"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["ExtraPer"].ToString() + "</td>");
                if (R_MOQ != "2")
                {
                    StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Moq_Qty"].ToString() + "</td>");
                    StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["MoqPer"].ToString() + "</td>");
                }
                StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;'>" + dt.Rows[i]["po_Qty"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;'>" + dt.Rows[i]["Grn_Fresh_Qty"].ToString() + "</td>");

                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Reordered_Qty"].ToString() + "</td>");

                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Grn_Stock_Qty"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["UsedQty"].ToString() + "</td>");

                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Qty_In_Stock"].ToString());

                StrRep.Append("</td>");


                //StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["InStockAmt"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Reuse_Stock_qty"].ToString() + "</td>");
                //StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Transfer_Amt"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Dead_Stock_Qty"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["ReuseQty"].ToString() + "</td>");

                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Qty_In_StockRate"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Qty_In_StockAmt"].ToString() + "</td>");
                StrRep.Append("<td>");
                if (dt.Rows[i]["Qty_In_Stock"].ToString() != "0")
                {
                    StrRep.Append("<img id='imgReusable-1' src='/images/AddImange.jpg' style='height:20px;width:20px;vertical-align:middle' class='no-print' ");
                    StrRep.Append(" onclick='OpenAccLeftOverPopup(\"" + dt.Rows[i]["Key_Number"].ToString() + "\",\"" + dt.Rows[i]["MaterialID"].ToString()
                        + "\",\"" + dt.Rows[i]["AccType"].ToString() + "\",\"" + dt.Rows[i]["SizeID"].ToString() + "\",\"" + dt.Rows[i]["ColorID"].ToString()
                        + "\",\"" + dt.Rows[i]["Purchase_Type"].ToString() + "\",\"" + dt.Rows[i]["Process"].ToString() + "\",\"" + dt.Rows[i]["ID"].ToString()
                        + "\",\"" + dt.Rows[i]["Units"].ToString() + "\",\"" + dt.Rows[i]["Rate"].ToString() + "\");'>");
                }
                StrRep.Append("</td>");

                StrRep.Append("</tr>");
            }
            StrRep.Append("</tbody>");
            StrRep.Append("</table>");
        }

        return StrRep.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string PendingFabricReport(DataSet ds, string FDate, string TDate, string R_MOQ)
    {
        DataTable dt = ds.Tables[0];

        StringBuilder StrRep = new StringBuilder();
        StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;' >");
        StrRep.Append("<thead>");
        StrRep.Append("<tr>");

        //if (ds.Tables[1].Rows.Count > 0)
        //    StrRep.Append("<td style='font-weight:bold;text-align:left;' colspan=3 > Production Premises : " + ds.Tables[1].Rows[0][0].ToString() + "  </td>");
        //else
        //    StrRep.Append("<td style='font-weight:bold;text-align:right;' colspan=3 >  </td>");

        StrRep.Append("<td style='font-weight:bold;text-align:right;' colspan=25 > " + FDate + " To " + TDate + "  </td>");
        StrRep.Append("</tr>");
        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<th style='text-align:left;' RowSpan=2 >Production Premises</th>");
        StrRep.Append("<th style='text-align:left;' RowSpan=2 >Buyer</th>");
        StrRep.Append("<th style='text-align:left;' RowSpan=2 >Style</th>");
        StrRep.Append("<th style='text-align:left;' >PD Merchant </th>");
        StrRep.Append("<th style='text-align:left;' RowSpan=2 >Description</th>");
        StrRep.Append("<th style='min-width:60px;max-width:60px;text-align:left' RowSpan=2  > Ship Date</th>");
        StrRep.Append("<th style='min-width:60px;max-width:60px;text-align:right;' RowSpan=2 > BO Qty.</th>");
        StrRep.Append("<th style='min-width:60px;max-width:60px;text-align:right;' RowSpan=2 > Ship Qty.</th>");
        StrRep.Append("<th style='text-align:left;'  RowSpan=2  >Fabric</th>");
        StrRep.Append("<th style='text-align:left;'  RowSpan=2  >Print/Colour</th>");
        StrRep.Append("<th style='text-align:left;'  RowSpan=2 >Quality</th>");
        StrRep.Append("<th style='text-align:left;'  RowSpan=2 >Process</th>");
        StrRep.Append("<th style='text-align:left;'  RowSpan=2 >UOM</th>");
        //StrRep.Append("<th style='text-align:Center;' Colspan=2 > Rate</th>");
        // StrRep.Append("<th style='text-align:Center;'  Colspan=2 > Qty</th>");

        StrRep.Append("<th style='text-align:right;'  RowSpan=2  > Required </th>");
        StrRep.Append("<th style='text-align:Center;' Colspan=2 > Extra </th>");
        StrRep.Append("<th style='text-align:right;'   RowSpan=2 > Requsition </th>");

        if (R_MOQ != "2")
            StrRep.Append("<th style='text-align:Center;' Colspan=2  > MOQ  </th>");

        StrRep.Append("<th style='text-align:right;min-width:60px;max-width:60px;'  RowSpan=2 > Order Qty.</th>");
        StrRep.Append("<th style='text-align:right;min-width:60px;max-width:60px;'  RowSpan=2 > Rec Qty.</th>");
        // StrRep.Append("<th style='text-align:right;'  RowSpan=2  > Reordered Qty</th>");

        StrRep.Append("<th style='text-align:Center;' Colspan=2 > Balance</th>");
        StrRep.Append("<th style='text-align:right;' RowSpan=2 > Used In Reusable </th>");
        StrRep.Append("<th style='text-align:right;' RowSpan=2 > Avg. Rate</th>");
        StrRep.Append("<th style='text-align:right;' RowSpan=2 > Value </th>");
        StrRep.Append("<th style='text-align:right;' ' RowSpan=2  ></th>");
        StrRep.Append("</tr>");


        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");

        StrRep.Append("<th style='text-align:left;' > Prod Merchant</th>");
        //StrRep.Append("<th style='min-width:60px;max-width:60px;text-align:right;' >  Ship Qty.</th>");
        //StrRep.Append("<th style='text-align:right;'> Budget </th>");
        //StrRep.Append("<th style='text-align:right;'> Actual </th>");



        StrRep.Append("<th style='text-align:right;'> Qty </th>");
        StrRep.Append("<th style='text-align:right;'> % </th>");




        if (R_MOQ != "2")
        {
            StrRep.Append("<th style='text-align:right;'> Qty</th>");
            StrRep.Append("<th style='text-align:right;'> % </th>");
        }
        // StrRep.Append("<th style='text-align:right;min-width:60px;max-width:60px;'> Rec Qty.</th>");

        StrRep.Append("<th style='text-align:right;' >In Store</th>");
        StrRep.Append("<th style='text-align:right;' >In Reusable</th>");

        StrRep.Append("</tr>");

        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");

        int cnt = 0;

        string ProdPremises = "";

        string buyer = "", KeyNo = "", FR_StyleNO = "";

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (dt.Rows[i]["ProdPremises"].ToString() != ProdPremises)
            {
                ProdPremises = dt.Rows[i]["ProdPremises"].ToString();

                //StrRep.Append("<tr>");
                //StrRep.Append("<td style='font-weight:bold;text-align:Left;' colspan=23 > Production Premises :- " + ProdPremises + "  </td>");
                //StrRep.Append("</tr>");

            }

            StrRep.Append("<tr>");
            StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["ProdPremises"].ToString() + "</td>");
            if (dt.Rows[i]["keySrNo"].ToString() == "1")
            {
                string keyRowCount = "1", RowSpan = "";
                if (keyRowCount != dt.Rows[i]["keyRowCount"].ToString())
                    RowSpan = "RowSpan='" + dt.Rows[i]["keyRowCount"].ToString() + "'";


                StrRep.Append("<td  style='text-align:left;border-top: 1px;' " + RowSpan + " >" + dt.Rows[i]["Buyer"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;border-top: 1px;' " + RowSpan + ">" + dt.Rows[i]["FR_StyleNO"].ToString() + "<br/> " + dt.Rows[i]["KEY_NUMBER"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;border-top: 1px;' " + RowSpan + ">" + dt.Rows[i]["PDMerchant"].ToString() + "<br/> " + dt.Rows[i]["ProdMerchant"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;border-top: 1px;' " + RowSpan + ">" + dt.Rows[i]["Descr"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;border-top: 1px;min-width:60px;max-width:60px;' " + RowSpan + ">" + dt.Rows[i]["Final_Ship_Date"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;' " + RowSpan + ">" + dt.Rows[i]["OrderQty"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;' " + RowSpan + ">" + dt.Rows[i]["ShippedQty"].ToString() + "</td>");
            }

            //if (buyer != dt.Rows[i]["Buyer"].ToString() || FR_StyleNO != dt.Rows[i]["FR_StyleNO"].ToString() || KeyNo != dt.Rows[i]["KEY_NUMBER"].ToString())
            //{
            //    StrRep.Append("<td  style='text-align:left;border-top: 1px;' >" + dt.Rows[i]["Buyer"].ToString() + "</td>");
            //    StrRep.Append("<td  style='text-align:left;border-top: 1px;' >" + dt.Rows[i]["FR_StyleNO"].ToString() + "<br/> " + dt.Rows[i]["KEY_NUMBER"].ToString() + "</td>");
            //    StrRep.Append("<td  style='text-align:left;border-top: 1px;' >" + dt.Rows[i]["PDMerchant"].ToString() + "<br/> " + dt.Rows[i]["ProdMerchant"].ToString() + "</td>");
            //    StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Descr"].ToString() + "</td>");
            //    StrRep.Append("<td  style='text-align:left;border-top: 1px;min-width:60px;max-width:60px;'>" + dt.Rows[i]["Final_Ship_Date"].ToString() + "</td>");
            //    StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;' >" + dt.Rows[i]["OrderQty"].ToString() + "<br/> " + dt.Rows[i]["ShippedQty"].ToString() + "</td>");

            //    buyer = dt.Rows[i]["Buyer"].ToString();
            //    FR_StyleNO = dt.Rows[i]["FR_StyleNO"].ToString();
            //    KeyNo = dt.Rows[i]["KEY_NUMBER"].ToString();
            //}
            //else
            //{
            //    StrRep.Append("<td  style='text-align:left;border-top: 1px;'  ></td>");
            //    StrRep.Append("<td  style='text-align:left;border-top: 1px;' ></td>");
            //    StrRep.Append("<td  style='text-align:left;border-top: 1px;' ></td>");
            //    StrRep.Append("<td  style='text-align:left;border-top: 1px;' ></td>");
            //    StrRep.Append("<td  style='text-align:left;border-top: 1px;min-width:60px;max-width:60px;' </td>");
            //    StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;'></td>");

            //}
            //}
            //else
            //{
            //    StrRep.Append("<td  style='text-align:left;border-top: 1px;display:none;'></td>");
            //    StrRep.Append("<td  style='text-align:left;border-top: 1px;display:none;'></td>");
            //    StrRep.Append("<td  style='text-align:left;border-top: 1px;display:none;'></td>");
            //    StrRep.Append("<td  style='text-align:left;border-top: 1px;display:none;'></td>");
            //    StrRep.Append("<td  style='text-align:left;border-top: 1px;display:none;'></td>");
            //    StrRep.Append("<td  style='text-align:left;border-top: 1px;display:none;'></td>");
            //}

            StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Fabric"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["PrintColour"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Quality"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Process"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Units"].ToString() + "</td>");

            // if (dt.Rows[i]["MaterialSrNo"].ToString() == "1")
            //  {
            //   string MaterialRowCount = "1", RowSpan = "";
            //   if (MaterialRowCount != dt.Rows[i]["MaterialRowCount"].ToString())
            //       RowSpan = "RowSpan='" + dt.Rows[i]["MaterialRowCount"].ToString() + "'";  " + RowSpan + "
            //  StrRep.Append("<td  style='text-align:right;border-top: 1px;' >" + dt.Rows[i]["Budget"].ToString() + "</td>");
            //  }
            //else
            //{
            //    StrRep.Append("<td  style='text-align:left;border-top: 1px;display:none;'></td>");
            //}

            //  StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["ActualValue"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Req_qty"].ToString() + "</td>");

            //StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;'>" + dt.Rows[i]["ExtraQty"].ToString() + "</td>");
            //StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;'>" + dt.Rows[i]["ExtraPer"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["ExtraQty"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["ExtraPer"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Requsition_qty"].ToString() + "</td>");

            if (R_MOQ != "2")
            {
                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Moq_Qty"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["MoqPer"].ToString() + "</td>");
            }
            StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;'>" + dt.Rows[i]["po_Qty"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;'>" + dt.Rows[i]["Grn_Fresh_Qty"].ToString() + "</td>");

            //StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Reordered_Qty"].ToString() + "</td>");

            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Qty_In_Stock"].ToString());

            StrRep.Append("</td>");

            //StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["InStockAmt"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Transfer_Qty"].ToString() + "</td>");
            //StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Transfer_Amt"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["ReuseQty"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Qty_In_StockRate"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Qty_In_StockAmt"].ToString() + "</td>");

            StrRep.Append("<td>");
            if (dt.Rows[i]["Qty_In_Stock"].ToString() != "0")
            {
                StrRep.Append("<img id='imgReusable-1' src='/images/AddImange.jpg' style='height:20px;width:20px;vertical-align:middle' class='no-print' ");
                StrRep.Append(" onclick='OpenFabLeftOverPopup(\"" + dt.Rows[i]["Key_Number"].ToString() + "\",\"" + dt.Rows[i]["FabricID"].ToString()
                    + "\",\"" + dt.Rows[i]["PrintID"].ToString() + "\",\"" + dt.Rows[i]["ColourID"].ToString() + "\",\"" + dt.Rows[i]["QualityID"].ToString()
                    + "\",\"" + dt.Rows[i]["Purchase_Type"].ToString() + "\",\"" + dt.Rows[i]["Process"].ToString() + "\",\"" + dt.Rows[i]["ID"].ToString()
                    + "\",\"" + dt.Rows[i]["Units"].ToString() + "\",\"" + dt.Rows[i]["Rate"].ToString() + "\");'>");
            }
            StrRep.Append("</td>");

            StrRep.Append("</tr>");
        }
        StrRep.Append("</tbody>");
        StrRep.Append("</table>");
        return StrRep.ToString();
    }


    //public static string PendingAccessoryReport(DataSet ds, string FDate, string TDate)
    //{
    //    DataTable dt = ds.Tables[0];

    //    StringBuilder StrRep = new StringBuilder();
    //    StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;' >");
    //    StrRep.Append("<thead>");
    //    StrRep.Append("<tr>");

    //    if (ds.Tables[1].Rows.Count > 0)
    //        StrRep.Append("<td style='font-weight:bold;text-align:left;' colspan=3 > Production Premises : " + ds.Tables[1].Rows[0][0].ToString() + "  </td>");
    //    else
    //        StrRep.Append("<td style='font-weight:bold;text-align:right;' colspan=3 >  </td>");

    //    StrRep.Append("<td style='font-weight:bold;text-align:right;' colspan=18 > " + FDate + " To " + TDate + "  </td>");
    //    StrRep.Append("</tr>");
    //    StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
    //    StrRep.Append("<th style='text-align:left;' >Buyer</th>");
    //    StrRep.Append("<th style='text-align:left;' >Style</th>");
    //    StrRep.Append("<th style='text-align:left;' >PD Merchant /<br/> Prod Merchant</th>");
    //    StrRep.Append("<th style='text-align:left;' >Description</th>");
    //    StrRep.Append("<th style='min-width:60px;max-width:60px;text-align:left' > Ship Date</th>");
    //    StrRep.Append("<th style='min-width:60px;max-width:60px;text-align:right;' > BO Qty./<br/> Ship Qty.</th>");
    //    StrRep.Append("<th style='text-align:left;' >Accessory</th>");
    //    StrRep.Append("<th style='text-align:left;' >Type</th>");
    //    StrRep.Append("<th style='text-align:left;' >UOM</th>");
    //    StrRep.Append("<th style='text-align:right;'> Budget Rate</th>");
    //    StrRep.Append("<th style='text-align:right;'> Actual Rate</th>");
    //    StrRep.Append("<th style='text-align:right;'> Required Qty</th>");
    //    StrRep.Append("<th style='text-align:right;'> Requsition Qty</th>");
    //    StrRep.Append("<th style='text-align:right;'> Extra Qty /<br/> Extra % </th>");
    //    StrRep.Append("<th style='text-align:right;'> Moq Qty /<br/> Moq % </th>");
    //    StrRep.Append("<th style='text-align:right;min-width:60px;max-width:60px;'> Order Qty./<br/> Rec Qty.</th>");
    //    StrRep.Append("<th style='text-align:right;'> Reordered Qty</th>");

    //    StrRep.Append("<th style='text-align:right;'> Balance Accessory in Store</th>");
    //    StrRep.Append("<th style='text-align:right;'> Accessory in Reusable</th>");
    //    StrRep.Append("<th style='text-align:right;'> Avg. Rate</th>");
    //    StrRep.Append("<th style='text-align:right;'> Value </th>");
    //    StrRep.Append("</tr>");
    //    StrRep.Append("</thead>");
    //    StrRep.Append("<tbody>");

    //    int cnt = 0;

    //    for (int i = 0; i < dt.Rows.Count; i++)
    //    {
    //        StrRep.Append("<tr>");

    //        //  if (dt.Rows[i]["keySrNo"].ToString() == "1")
    //        //  {
    //        string keyRowCount = "1", RowSpan = "";
    //        //if (keyRowCount != dt.Rows[i]["keyRowCount"].ToString())
    //        //    RowSpan = "RowSpan='" + dt.Rows[i]["keyRowCount"].ToString() + "'";

    //        StrRep.Append("<td  style='text-align:left;border-top: 1px;' " + RowSpan + " >" + dt.Rows[i]["Buyer"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:left;border-top: 1px;' " + RowSpan + ">" + dt.Rows[i]["FR_StyleNO"].ToString() + "<br/> " + dt.Rows[i]["KEY_NUMBER"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:left;border-top: 1px;' " + RowSpan + ">" + dt.Rows[i]["PDMerchant"].ToString() + "<br/> " + dt.Rows[i]["ProdMerchant"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:left;border-top: 1px;' " + RowSpan + ">" + dt.Rows[i]["Descr"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:left;border-top: 1px;min-width:60px;max-width:60px;' " + RowSpan + ">" + dt.Rows[i]["Final_Ship_Date"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;' " + RowSpan + ">" + dt.Rows[i]["OrderQty"].ToString() + "<br/> " + dt.Rows[i]["ShippedQty"].ToString() + "</td>");
    //        //}
    //        //else
    //        //{
    //        //    StrRep.Append("<td  style='text-align:left;border-top: 1px;display:none;'></td>");
    //        //    StrRep.Append("<td  style='text-align:left;border-top: 1px;display:none;'></td>");
    //        //    StrRep.Append("<td  style='text-align:left;border-top: 1px;display:none;'></td>");
    //        //    StrRep.Append("<td  style='text-align:left;border-top: 1px;display:none;'></td>");
    //        //    StrRep.Append("<td  style='text-align:left;border-top: 1px;display:none;'></td>");
    //        //    StrRep.Append("<td  style='text-align:left;border-top: 1px;display:none;'></td>");
    //        //}

    //        StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Accessory"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Type"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Units"].ToString() + "</td>");

    //        // if (dt.Rows[i]["MaterialSrNo"].ToString() == "1")
    //        //  {
    //        //   string MaterialRowCount = "1", RowSpan = "";
    //        //   if (MaterialRowCount != dt.Rows[i]["MaterialRowCount"].ToString())
    //        //       RowSpan = "RowSpan='" + dt.Rows[i]["MaterialRowCount"].ToString() + "'"; 
    //        StrRep.Append("<td  style='text-align:right;border-top: 1px;' " + RowSpan + ">" + dt.Rows[i]["Budget"].ToString() + "</td>");
    //        //  }
    //        //else
    //        //{
    //        //    StrRep.Append("<td  style='text-align:left;border-top: 1px;display:none;'></td>");
    //        //}

    //        StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["ActualValue"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Req_qty"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Requsition_qty"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;'>" + dt.Rows[i]["ExtraQty"].ToString() + "<br/> " + dt.Rows[i]["ExtraPer"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;'>" + dt.Rows[i]["Moq_Qty"].ToString() + "<br/> " + dt.Rows[i]["MoqPer"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;'>" + dt.Rows[i]["po_Qty"].ToString() + "<br/> " + dt.Rows[i]["Grn_Fresh_Qty"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Reordered_Qty"].ToString() + "</td>");

    //        StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Qty_In_Stock"].ToString() + "</td>");
    //        //StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["InStockAmt"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Transfer_Qty"].ToString() + "</td>");
    //        //StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Transfer_Amt"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Qty_In_StockRate"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Qty_In_StockAmt"].ToString() + "</td>");
    //        StrRep.Append("</tr>");
    //    }
    //    StrRep.Append("</tbody>");
    //    StrRep.Append("</table>");
    //    return StrRep.ToString();
    //}


    //[WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    //public static string PendingAccessoryReport(DataTable dt, string FDate, string TDate)
    //{
    //    StringBuilder StrRep = new StringBuilder();
    //    StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='0' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;' >");
    //    StrRep.Append("<thead>");
    //    StrRep.Append("<tr>");
    //    StrRep.Append("<td style='font-weight:bold;text-align:right;' colspan=15 > " + FDate + " To " + TDate + "  </td>");
    //    StrRep.Append("</tr'>");
    //    StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
    //    StrRep.Append("<th style='text-align:left;' >Buyer</th>");
    //    StrRep.Append("<th style='text-align:left;' >Style</th>");
    //    StrRep.Append("<th style='text-align:left;' >PD Merchant /<br/> Prod Merchant</th>");
    //    StrRep.Append("<th style='text-align:left;' >Description</th>");
    //    StrRep.Append("<th style='min-width:60px;max-width:60px;text-align:left' > Ship Date</th>");
    //    StrRep.Append("<th style='min-width:60px;max-width:60px;text-align:right;' > BO Qty./<br/> Ship Qty.</th>");
    //    StrRep.Append("<th style='text-align:left;' >Accessory</th>");
    //    StrRep.Append("<th style='text-align:left;' >Type</th>");
    //    StrRep.Append("<th style='text-align:left;' >UOM</th>");
    //    StrRep.Append("<th style='text-align:right;'> Avg.</th>");
    //    StrRep.Append("<th style='text-align:right;min-width:60px;max-width:60px;'> Order Qty./<br/> Rec Qty.</th>");
    //    StrRep.Append("<th style='text-align:right;'> Rate</th>");
    //    StrRep.Append("<th style='text-align:right;'> Balance Accessory in Store</th>");
    //    StrRep.Append("<th style='text-align:right;'> Accessory in Reusable</th>");
    //    StrRep.Append("<th style='text-align:right;'> Value </th>");
    //    StrRep.Append("</tr>");

    //    //StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
    //    //StrRep.Append("<th style='Font-size:bold;font-size:13px;display:none;'  ></th>");
    //    //StrRep.Append("<th style='Font-size:bold;font-size:13px;display:none;'  ></th>");
    //    //StrRep.Append("<th style='Font-size:bold;font-size:13px;display:none;'  ></th>");
    //    //StrRep.Append("<th style='Font-size:bold;font-size:13px;display:none;'  ></th>");
    //    //StrRep.Append("<th style='Font-size:bold;font-size:13px;display:none;'  ></th>");
    //    //StrRep.Append("<th style='Font-size:bold;font-size:13px;display:none;'  ></th>");
    //    //StrRep.Append("<th style='Font-size:bold;font-size:13px;display:none;'  ></th>");
    //    //StrRep.Append("<th style='Font-size:bold;font-size:13px;display:none;'  ></th>");
    //    //StrRep.Append("<th style='Font-size:bold;font-size:13px;display:none;'  ></th>");
    //    //StrRep.Append("<th style='Font-size:bold;font-size:13px;display:none;'  ></th>");
    //    //StrRep.Append("<th style='Font-size:bold;font-size:13px;display:none;'  ></th>");
    //    //StrRep.Append("<th style='Font-size:bold;font-size:13px;display:none;'  ></th>");        
    //    //StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Qty</th>");
    //    //StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Value</th>");
    //    //StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Qty</th>");
    //    //StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Value</th>");
    //    //StrRep.Append("</tr>");

    //    StrRep.Append("</thead>");
    //    StrRep.Append("<tbody>");

    //    int cnt = 0;

    //    for (int i = 0; i < dt.Rows.Count; i++)
    //    {
    //        StrRep.Append("<tr>");
    //        StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Buyer"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["FR_StyleNO"].ToString() + "<br/> " + dt.Rows[i]["KEY_NUMBER"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["PDMerchant"].ToString() + "<br/> " + dt.Rows[i]["ProdMerchant"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Descr"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:left;border-top: 1px;min-width:60px;max-width:60px;'>" + dt.Rows[i]["Final_Ship_Date"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;'>" + dt.Rows[i]["OrderQty"].ToString() + "<br/> " + dt.Rows[i]["ShippedQty"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Accessory"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Type"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Units"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Consumption"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;'>" + dt.Rows[i]["po_Qty"].ToString() + "<br/> " + dt.Rows[i]["Grn_Fresh_Qty"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Rate"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Qty_In_Stock"].ToString() + "</td>");
    //        //StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["InStockAmt"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Transfer_Qty"].ToString() + "</td>");
    //        //StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Transfer_Amt"].ToString() + "</td>");
    //        StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Value"].ToString() + "</td>");
    //        StrRep.Append("</tr>");
    //    }
    //    StrRep.Append("</tbody>");
    //    StrRep.Append("</table>");
    //    return StrRep.ToString();
    //}
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string Report(DataTable dt, int Cutting, int Sewing, int Washing, int Packing, int Finishing)
    {
        StringBuilder StrRep = new StringBuilder();
        StrRep.Append("<table id='Tblmain' border='1' cellspacing='2' class='cell-border tblGD' cellpadding='2' bordercolor='#7e7e7e' style='font-size:11px;border-collapse: collapse;width:100%;' >");
        StrRep.Append("<thead>");
        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th style='Font-size:bold;font-size:12px;' rowspan='2'>Key#</th>");
        StrRep.Append("<th style='Font-size:bold;font-size:12px;' rowspan='2'>Buyer</th>");
        StrRep.Append("<th style='Font-size:bold;font-size:12px;' rowspan='2'>Style</th>");
        StrRep.Append("<th style='Font-size:bold;font-size:12px;' rowspan='2'>Item</th>");
        StrRep.Append("<th style='text-align:right;Font-size:bold;font-size:12px;' rowspan='2'>Qty</th>");
        StrRep.Append("<th style='text-align:right;Font-size:bold;font-size:12px;' rowspan='2'>Shipped Qty</th>");
        StrRep.Append("<th style='Font-size:bold;font-size:12px;' rowspan='2'>Shipped Date</th>");
        StrRep.Append("<th style='Font-size:bold;font-size:12px;' rowspan='2'>Prod. Unit</th>");
        StrRep.Append("<th style='Font-size:bold;font-size:12px;' rowspan='2'>PD Merchant</th>");
        if (Cutting == 1)
            StrRep.Append("<th style='Font-size:bold;font-size:12px;' colspan='2'>Cutting</th>");
        if (Sewing == 1)
            StrRep.Append("<th style='Font-size:bold;font-size:12px;' colspan='2'>Sewing</th>");
        if (Washing == 1)
            StrRep.Append("<th style='Font-size:bold;font-size:12px;' colspan='2'>Washing</th>");
        if (Packing == 1)
            StrRep.Append("<th style='Font-size:bold;font-size:12px;' colspan='2'>Packing</th>");
        if (Finishing == 1)
            StrRep.Append("<th style='Font-size:bold;font-size:12px;' colspan='2'>Finishing</th>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        if (Cutting == 1)
        {
            StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Budget</th>");
            StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Actual</th>");
        }
        if (Sewing == 1)
        {
            StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Budget</th>");
            StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Actual</th>");
        }
        if (Washing == 1)
        {
            StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Budget</th>");
            StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Actual</th>");
        }
        if (Packing == 1)
        {
            StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Budget</th>");
            StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Actual</th>");
        }
        if (Finishing == 1)
        {
            StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Budget</th>");
            StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Actual</th>");
        }
        StrRep.Append("</tr>");
        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");

        int cnt = 0;

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr style='height:25px;'>");
            StrRep.Append("<td  style='text-align:left;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["KEY_NUMBER"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["Buyer"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["STYLENO"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["DESCRIPTION"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["Quantity"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["Shipped_Quantity"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["Final_Ship_Date"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["PREMISES"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["PDMerchant"].ToString() + "</td>");
            if (Cutting == 1)
            {
                StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["BudCUTTING"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["ActCUTTING"].ToString() + "</td>");
            }
            if (Sewing == 1)
            {
                StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["BudSEWING"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["ActSEWING"].ToString() + "</td>");
            }
            if (Washing == 1)
            {
                StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["BudWASHING"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["ActWASHING"].ToString() + "</td>");
            }
            if (Packing == 1)
            {
                StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["BudPaking"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["ActPaking"].ToString() + "</td>");
            }
            if (Finishing == 1)
            {
                StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["BudFINISHING"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["ActFINISHING"].ToString() + "</td>");
            }
            StrRep.Append("</tr>");
        }
        StrRep.Append("</tbody>");

        StrRep.Append("</table>");

        return StrRep.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BuyerOrderBudVsActReport(DataTable dt, string FDate, string TDate)
    {
        StringBuilder StrRep = new StringBuilder();
        StrRep.Append("<table id='Tblmain' border='1' cellspacing='2' class='cell-border tblGD G_FixedTableHeader' cellpadding='2' bordercolor='#7e7e7e' style='font-size:11px;border-collapse: collapse;width:100%;' >");
        StrRep.Append("<thead>");
        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th style='Font-size:bold;font-size:12px;' rowspan='2'>Key#</th>");
        StrRep.Append("<th style='Font-size:bold;font-size:12px;' rowspan='2'>Buyer</th>");
        StrRep.Append("<th style='Font-size:bold;font-size:12px;' rowspan='2'>Style</th>");
        StrRep.Append("<th style='Font-size:bold;font-size:12px;' rowspan='2'>Item</th>");
        StrRep.Append("<th style='text-align:right;Font-size:bold;font-size:12px;' rowspan='2'>Qty</th>");
        StrRep.Append("<th style='text-align:right;Font-size:bold;font-size:12px;' rowspan='2'>Shipped Qty</th>");
        StrRep.Append("<th style='Font-size:bold;font-size:12px;' rowspan='2'>Shipped Date</th>");
        StrRep.Append("<th style='Font-size:bold;font-size:12px;' rowspan='2'>Prod. Unit</th>");
        StrRep.Append("<th style='Font-size:bold;font-size:12px;' rowspan='2'>PD Merchant</th>");

        StrRep.Append("<th style='Font-size:bold;font-size:12px;text-align:center;' colspan='2'>Fabric</th>");

        StrRep.Append("<th style='Font-size:bold;font-size:12px;text-align:center;' colspan='2'>Accessory</th>");

        StrRep.Append("<th style='Font-size:bold;font-size:12px;text-align:center;' colspan='2'>Production</th>");

        StrRep.Append("<th style='Font-size:bold;font-size:12px;text-align:center;' colspan='2'>Other</th>");

        StrRep.Append("<th style='Font-size:bold;font-size:12px;text-align:center;' colspan='2'>Total</th>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");

        StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Budget</th>");
        StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Actual</th>");

        StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Budget</th>");
        StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Actual</th>");

        StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Budget</th>");
        StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Actual</th>");

        StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Budget</th>");
        StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Actual</th>");

        StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Budget</th>");
        StrRep.Append("<th style='text-align:right;font-weight:bold;font-size:12px;padding-right:2px;'>Actual</th>");

        StrRep.Append("</tr>");
        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");

        int cnt = 0;

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr style='height:25px;'>");
            StrRep.Append("<td  style='text-align:left;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["KEY_NUMBER"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["Buyer"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["STYLENO"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["DESCRIPTION"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["Quantity"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["Shipped_Quantity"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["Final_Ship_Date"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["PREMISES"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["PDMerchant"].ToString() + "</td>");

            StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["FabricAllocate"].ToString() + "</td>");
            string URL = "<a href='javascript:void(0);'  onclick='OpenCostSummary(\"" + dt.Rows[i]["KEY_NUMBER"].ToString() + "\",\"F\");'>" + dt.Rows[i]["FabricActual"].ToString() + "</a>";
            StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + URL + "</td>");

            StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["AccessoryAllocate"].ToString() + "</td>");
            URL = "<a href='javascript:void(0);'  onclick='OpenCostSummary(\"" + dt.Rows[i]["KEY_NUMBER"].ToString() + "\",\"A\");'>" + dt.Rows[i]["AccessoryActual"].ToString() + "</a>";
            StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + URL + "</td>");

            StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["ProductionAllocate"].ToString() + "</td>");
            URL = "<a href='javascript:void(0);'  onclick='OpenCostSummary(\"" + dt.Rows[i]["KEY_NUMBER"].ToString() + "\",\"P\");'>" + dt.Rows[i]["ProductionActual"].ToString() + "</a>";
            StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + URL + "</td>");

            StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["OtherAllocate"].ToString() + "</td>");
            URL = "<a href='javascript:void(0);'  onclick='OpenCostSummary(\"" + dt.Rows[i]["KEY_NUMBER"].ToString() + "\",\"O\");'>" + dt.Rows[i]["OtherActual"].ToString() + "</a>";
            StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + URL + "</td>");

            StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["TotalAllocate"].ToString() + "</td>");
            URL = "<a href='javascript:void(0);'  onclick='OpenCostSummary(\"" + dt.Rows[i]["KEY_NUMBER"].ToString() + "\",\"All\");'>" + dt.Rows[i]["TotalActual"].ToString() + "</a>";
            StrRep.Append("<td  style='text-align:right;padding-right:2px;border-top: 1px;'>" + URL + "</td>");

            StrRep.Append("</tr>");
        }
        StrRep.Append("</tbody>");

        StrRep.Append("</table>");

        return StrRep.ToString();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ReportMaterial(DataTable dt, DataTable dtHeader, string GroupSupplier)
    {
        Globle Gbl = new Globle();

        StringBuilder StrRep = new StringBuilder();

        try
        {
            //StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='0' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:100%;' >");
            string FooterTot = string.Empty;
            decimal POQty = 0;
            decimal RecQty = 0;
            decimal Extra = 0;
            decimal TotOrdQty = 0;
            string ExFooterTot = string.Empty;

            string strElementFont = "align='Left' valign='top' style='font-size:15px;font-weight:normal;font-family:Calibri;border-right:solid;'";
            string strHeadFont = "align='Right' valign='top' style='font-size:16px;font-weight:bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'";

            string StrNormalElementFont = "align='right' valign='top' style='font-size:large;font-family:Calibri;'";

            StrRep.Append("  <table id='tblReport' width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse; border-bottom: solid; border-top:solid; border-Left:solid;border-Right:solid'> ");
            int colspan = dt.Columns.Count - (dt.Columns.Count / 4);

            StrRep.Append(" <tr> ");

            if (dt.Rows.Count <= 0)
            {
                StrRep.Append(" <td align='center' valign='Center' colspan=5>No Record Found</td> ");
                StrRep.Append(" </tr> ");
            }
            else
            {

                if (GroupSupplier == "0")
                    StrRep.Append(" <td align='right' valign='top' style='font-size:13px;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' ></td> ");
                else
                    StrRep.Append(" <td align='right' valign='top' style='font-size:13px;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'  colspan=2></td> ");

                StrRep.Append(" <td align='right' valign='top' style='width:50px;font-size:13px;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></td> ");

                for (int head = 0; head < dtHeader.Rows.Count; head++)
                {
                    StrRep.Append(" <td align='Center' valign='top' style='font-size:13px;font-weight: bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' colspan=3>" + dtHeader.Rows[head]["GroupName"].ToString() + "</td> ");
                }

                StrRep.Append(" </tr> ");

                StrRep.Append(" <tr> ");
                foreach (DataColumn c in dt.Columns)
                {
                    if (c.ColumnName != "MaterialGroup" && !c.ColumnName.Contains("MaterialRow") && !c.ColumnName.Contains("Unit")
                        && !c.ColumnName.Contains("HeadName") && !c.ColumnName.Contains("UOM") && !c.ColumnName.Contains("Supplier"))
                    {
                        StrRep.Append(" <td align='Right' valign='top' style='width:100px;font-size:13px;font-weight: bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (c.ColumnName.Contains("Qty") ? "Qty" : (c.ColumnName.Contains("Rate") ? "Rate" : "Amount")) + "</td> ");
                    }
                    else if (c.ColumnName.Contains("Supplier"))
                    {
                        if (GroupSupplier == "1")
                            StrRep.Append(" <td align='Left' valign='top' style='width:80px;font-size:13px;font-weight: bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + c.ColumnName + "</td> ");
                    }
                    else if (c.ColumnName.Contains("UOM"))
                    {
                        StrRep.Append(" <td align='Left' valign='top' style='width:50px;font-size:13px;;font-weight: bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (c.ColumnName == "HeadName" ? "Accessory" : "") + "</td> ");
                    }
                    else if (!c.ColumnName.Contains("Keys") && c.ColumnName != "MaterialGroup" && !c.ColumnName.Contains("MaterialRow") && !c.ColumnName.Contains("Unit") && !c.ColumnName.Contains("Supplier"))
                    {
                        StrRep.Append(" <td align='Left' valign='top' style='width:100px;font-size:13px;font-weight: bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (c.ColumnName == "HeadName" ? "Accessory" : "") + "</td> ");
                    }
                }
                StrRep.Append(" </tr> ");

                int cnt = 0;
                string Unit = "";
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (Unit != dt.Rows[i]["Unit"].ToString())
                    {
                        colspan = (dt.Columns.Count - 4);
                        if (GroupSupplier == "1")
                            colspan = (dt.Columns.Count - 3);

                        StrRep.Append(" <tr> ");
                        StrRep.Append(" <td align='Left' valign='top' style='font-size:13px;font-family:Calibri;border-right:solid;width:250px' colspan="
                            + colspan + "><b>" + dt.Rows[i]["Unit"].ToString() + "</b></td> ");
                        StrRep.Append(" </tr> ");

                        if (Unit != "")
                        {
                            colspan = 2;
                            if (GroupSupplier == "1")
                                colspan = 3;

                            StrRep.Append(" <tr> ");
                            StrRep.Append(" <td align='Left' valign='top' style='font-size:13px;font-family:Calibri;border-right:solid;width:250px' colspan='" + colspan + "'>"
                                    + Unit + " Total </td> ");
                            for (int head = 0; head < dtHeader.Rows.Count; head++)
                            {
                                DataView Dv = dt.DefaultView;
                                Dv.RowFilter = "  [Qty" + dtHeader.Rows[head]["GroupName"] + "] IS NOT NULL";
                                if (Dv.Count != 0)
                                    TotOrdQty = Convert.ToDecimal(Dv.ToTable().Compute("sum([Qty" + dtHeader.Rows[head]["GroupName"] + "])", " Unit = '" + Unit + "' "));
                                else
                                    TotOrdQty = 0;
                                StrRep.Append(" <td align='right' valign='top' >" + TotOrdQty.ToString("######") + "</td> ");

                                Dv = dt.DefaultView;
                                Dv.RowFilter = "  [Rate" + dtHeader.Rows[head]["GroupName"] + "] IS NOT NULL";
                                if (Dv.Count != 0)
                                    TotOrdQty = Convert.ToDecimal(Dv.ToTable().Compute("sum([Qty" + dtHeader.Rows[head]["GroupName"] + "])", " Unit = '" + Unit + "' "));
                                else
                                    TotOrdQty = 0;
                                StrRep.Append(" <td align='right' valign='top' >" + TotOrdQty.ToString("######") + "</td> ");

                                Dv = dt.DefaultView;
                                Dv.RowFilter = "  [Amount" + dtHeader.Rows[head]["GroupName"] + "] IS NOT NULL";
                                if (Dv.Count != 0)
                                    TotOrdQty = Convert.ToDecimal(Dv.ToTable().Compute("sum([Amount" + dtHeader.Rows[head]["GroupName"] + "])", " Unit = '" + Unit + "' "));
                                else
                                    TotOrdQty = 0;
                                StrRep.Append(" <td align='right' valign='top' style='border-Right:solid;'>" + TotOrdQty.ToString("######") + "</td> ");

                            }
                            StrRep.Append(" </tr> ");
                        }

                        Unit = dt.Rows[i]["Unit"].ToString();

                    }

                    StrRep.Append(" <tr> ");
                    for (int j = 3; j < dt.Columns.Count; j++)
                    {
                        if (j <= 5)
                        {

                            if (!(GroupSupplier == "0" && j == 5))
                            {
                                if (dt.Columns[j].ColumnName == "UOM")
                                    StrRep.Append(" <td align='Left' valign='top' style='border-right:solid;width:50px'>" + dt.Rows[i][j] + "</td> ");
                                else
                                    StrRep.Append(" <td align='Left' valign='top' style='border-right:solid;width:250px'>" + dt.Rows[i][j] + "</td> ");
                            }
                        }
                        else
                        {

                            if (dt.Columns[j].ColumnName.Contains("Amount"))
                                StrRep.Append(" <td align='right' valign='top' style='border-Right:solid;'>" + ((dt.Rows[i][j].ToString() == "0" || dt.Rows[i][j].ToString() == "") ? "" : Convert.ToDecimal(dt.Rows[i][j].ToString()).ToString("#######")) + "</td> ");
                            else if (dt.Columns[j].ColumnName.Contains("Rate"))
                                StrRep.Append(" <td align='right' valign='top' >" + ((dt.Rows[i][j].ToString() == "0" || dt.Rows[i][j].ToString() == "") ? "" : Convert.ToDecimal(dt.Rows[i][j].ToString()).ToString("####0.00")) + "</td> ");
                            else
                                StrRep.Append(" <td align='right' valign='top' >" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ");

                        }
                    }
                    StrRep.Append(" </tr> ");
                }

                if (Unit != "")
                {
                    colspan = 2;
                    if (GroupSupplier == "1")
                        colspan = 3;
                    StrRep.Append(" <tr> ");
                    StrRep.Append(" <td align='Left' valign='top' style='font-size:13px;font-family:Calibri;border-right:solid;width:250px' colspan='" + colspan + "'>"
                            + Unit + " Total </td> ");
                    for (int head = 0; head < dtHeader.Rows.Count; head++)
                    {
                        DataView Dv = dt.DefaultView;
                        Dv.RowFilter = "  [Qty" + dtHeader.Rows[head]["GroupName"] + "] IS NOT NULL";
                        if (Dv.Count != 0)
                            TotOrdQty = Convert.ToDecimal(Dv.ToTable().Compute("sum([Qty" + dtHeader.Rows[head]["GroupName"] + "])", " Unit = '" + Unit + "' "));
                        else
                            TotOrdQty = 0;
                        StrRep.Append(" <td align='right' valign='top' style='font-size:13px;font-family:Calibri;'>" + TotOrdQty + "</td> ");

                        Dv = dt.DefaultView;
                        Dv.RowFilter = "  [Rate" + dtHeader.Rows[head]["GroupName"] + "] IS NOT NULL";
                        if (Dv.Count != 0)
                            TotOrdQty = Convert.ToDecimal(Dv.ToTable().Compute("sum([Qty" + dtHeader.Rows[head]["GroupName"] + "])", " Unit = '" + Unit + "' "));
                        else
                            TotOrdQty = 0;
                        StrRep.Append(" <td align='right' valign='top' style='font-size:13px;font-family:Calibri;'>" + TotOrdQty + "</td> ");

                        Dv = dt.DefaultView;
                        Dv.RowFilter = "  [Amount" + dtHeader.Rows[head]["GroupName"] + "] IS NOT NULL";
                        if (Dv.Count != 0)
                            TotOrdQty = Convert.ToDecimal(Dv.ToTable().Compute("sum([Amount" + dtHeader.Rows[head]["GroupName"] + "])", " Unit = '" + Unit + "' "));
                        else
                            TotOrdQty = 0;
                        StrRep.Append(" <td align='right' valign='top' style='font-size:13px;font-family:Calibri;border-Right:solid;'>" + TotOrdQty + "</td> ");

                    }
                    StrRep.Append(" </tr> ");

                    colspan = 2;
                    if (GroupSupplier == "1")
                        colspan = 3;

                    StrRep.Append(" <tr> ");
                    StrRep.Append(" <td align='Left' valign='top' style='font-size:13px;font-family:Calibri;border-right:solid;width:250px' colspan='" + colspan + "'>"
                            + Unit + " Grand Total </td> ");
                    for (int head = 0; head < dtHeader.Rows.Count; head++)
                    {
                        DataView Dv = dt.DefaultView;
                        Dv.RowFilter = "  [Qty" + dtHeader.Rows[head]["GroupName"] + "] IS NOT NULL";
                        if (Dv.Count != 0)
                            TotOrdQty = Convert.ToDecimal(Dv.ToTable().Compute("sum([Qty" + dtHeader.Rows[head]["GroupName"] + "])", " "));
                        else
                            TotOrdQty = 0;
                        StrRep.Append(" <td align='right' valign='top' style='font-size:13px;font-family:Calibri;'>" + TotOrdQty + "</td> ");

                        Dv = dt.DefaultView;
                        Dv.RowFilter = "  [Rate" + dtHeader.Rows[head]["GroupName"] + "] IS NOT NULL";
                        if (Dv.Count != 0)
                            TotOrdQty = Convert.ToDecimal(Dv.ToTable().Compute("sum([Qty" + dtHeader.Rows[head]["GroupName"] + "])", " "));
                        else
                            TotOrdQty = 0;
                        StrRep.Append(" <td align='right' valign='top' style='font-size:13px;font-family:Calibri;'>" + TotOrdQty + "</td> ");

                        Dv = dt.DefaultView;
                        Dv.RowFilter = "  [Amount" + dtHeader.Rows[head]["GroupName"] + "] IS NOT NULL";
                        if (Dv.Count != 0)
                            TotOrdQty = Convert.ToDecimal(Dv.ToTable().Compute("sum([Amount" + dtHeader.Rows[head]["GroupName"] + "])", " "));
                        else
                            TotOrdQty = 0;
                        StrRep.Append(" <td align='right' valign='top' style='font-size:13px;font-family:Calibri;border-Right:solid;'>" + TotOrdQty + "</td> ");

                    }
                    StrRep.Append(" </tr> ");
                }

            }
            //StrRep.Append( " <tr>  <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>Total</td> " + FooterTot + " </tr> ");        

            StrRep.Append("</table>");


        }
        catch { }



        return StrRep.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string YarnPOStatusReport(DataSet ds, string FDate, string TDate, string R_MOQ)
    {
        DataTable dt = ds.Tables[0];

        StringBuilder StrRep = new StringBuilder();
        StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;' >");
        StrRep.Append("<thead>");
        // StrRep.Append("<tr>");

        //if (ds.Tables[1].Rows.Count > 0)
        //    StrRep.Append("<td style='font-weight:bold;text-align:left;' colspan=3 > Production Premises : " + ds.Tables[1].Rows[0][0].ToString() + "  </td>");
        //else
        //    StrRep.Append("<td style='font-weight:bold;text-align:right;' colspan=3 >  </td>");

        // StrRep.Append("<td style='font-weight:bold;text-align:right;' colspan=25 > " + FDate + " To " + TDate + "  </td>");
        //  StrRep.Append("</tr>");
        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<th style='text-align:left;' >PO No </th>");
        StrRep.Append("<th style='text-align:left;' >PO Date </th>");
        StrRep.Append("<th style='text-align:left;' >Style </th>");
        StrRep.Append("<th style='text-align:left;' >Key Number </th>");
        StrRep.Append("<th style='text-align:left;' >Req. No </th>");
        StrRep.Append("<th style='text-align:left;' > Material</th>");

        StrRep.Append("<th style='text-align:right;' > PO Qty</th>");
        StrRep.Append("<th style='text-align:right;' > Rate</th>");
        StrRep.Append("<th style='text-align:left;' > Issue Material</th>");
        StrRep.Append("<th style='text-align:left;' > Process</th>");

        StrRep.Append("<th style='text-align:right;' > Processed Qty</th>");
        StrRep.Append("<th style='text-align:right;' > Yarn %</th>");
        StrRep.Append("<th style='text-align:right;' > Shrink %</th>");

        StrRep.Append("<th style='text-align:right;' > Yarn To Be Issue</th>");
        StrRep.Append("<th style='text-align:right;' > Qty Issue</th>");
        StrRep.Append("<th style='text-align:right;' > Extra/Less Issue</th>");
        StrRep.Append("<th style='text-align:right;' > Received Qty</th>");
        StrRep.Append("</tr>");

        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");

        int cnt = 0;

        string ProdPremises = "";

        string buyer = "", KeyNo = "", FR_StyleNO = "";

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr>");
            //if (dt.Rows[i]["keySrNo"].ToString() == "1")
            //{
            //    string keyRowCount = "1", RowSpan = "";
            //    if (keyRowCount != dt.Rows[i]["keyRowCount"].ToString())
            //        RowSpan = "RowSpan='" + dt.Rows[i]["keyRowCount"].ToString() + "'";


            //    StrRep.Append("<td  style='text-align:left;border-top: 1px;' " + RowSpan + " >" + dt.Rows[i]["Buyer"].ToString() + "</td>");
            //    StrRep.Append("<td  style='text-align:left;border-top: 1px;' " + RowSpan + ">" + dt.Rows[i]["FR_StyleNO"].ToString() + "<br/> " + dt.Rows[i]["KEY_NUMBER"].ToString() + "</td>");
            //    StrRep.Append("<td  style='text-align:left;border-top: 1px;' " + RowSpan + ">" + dt.Rows[i]["PDMerchant"].ToString() + "<br/> " + dt.Rows[i]["ProdMerchant"].ToString() + "</td>");
            //    StrRep.Append("<td  style='text-align:left;border-top: 1px;' " + RowSpan + ">" + dt.Rows[i]["Descr"].ToString() + "</td>");
            //    StrRep.Append("<td  style='text-align:left;border-top: 1px;min-width:60px;max-width:60px;' " + RowSpan + ">" + dt.Rows[i]["Final_Ship_Date"].ToString() + "</td>");
            //    StrRep.Append("<td  style='text-align:right;border-top: 1px;min-width:60px;max-width:60px;' " + RowSpan + ">" + dt.Rows[i]["OrderQty"].ToString() + "<br/> " + dt.Rows[i]["ShippedQty"].ToString() + "</td>");
            //}

            if (dt.Rows[i]["RowSrn"].ToString() == "1")
            {
                var RowSpan = dt.Rows[i]["RowCnt"].ToString();
                StrRep.Append("<td  style='text-align:left;border-top: 1px;' rowspan='" + RowSpan + "' >" + dt.Rows[i]["PO_No"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;border-top: 1px;' rowspan='" + RowSpan + "' >" + dt.Rows[i]["PO_Date"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;border-top: 1px;' rowspan='" + RowSpan + "' >" + dt.Rows[i]["StyleNo"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;border-top: 1px;' rowspan='" + RowSpan + "' >" + dt.Rows[i]["Key_Number"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;border-top: 1px;' rowspan='" + RowSpan + "' >" + dt.Rows[i]["Req_No"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;border-top: 1px;' rowspan='" + RowSpan + "' >" + dt.Rows[i]["MainItem"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;' rowspan='" + RowSpan + "' >" + dt.Rows[i]["Ordered_Qty"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;border-top: 1px;' rowspan='" + RowSpan + "' >" + dt.Rows[i]["rate"].ToString() + "</td>");
            }
            StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["SubItem"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Process"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + ((dt.Rows[i]["ProcessedQty"].ToString() == "" || dt.Rows[i]["ProcessedQty"].ToString() == "0") ? "" : Convert.ToSingle(dt.Rows[i]["ProcessedQty"].ToString()).ToString("#####0.0")) + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Yarn_Per"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Detail_Shrink"].ToString() + "</td>");

            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + (dt.Rows[i]["Yarn_Tobe_Issue"].ToString() == "" ? "" : Convert.ToSingle(dt.Rows[i]["Yarn_Tobe_Issue"].ToString()).ToString("######.0")) + "</td>");


            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + ((dt.Rows[i]["Qty_Issue"].ToString() == "" || dt.Rows[i]["Qty_Issue"].ToString() == "0") ? "" : Convert.ToSingle(dt.Rows[i]["Qty_Issue"].ToString()).ToString("#####0.0")) + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + ((dt.Rows[i]["ExtraIssue"].ToString() == "" || dt.Rows[i]["ExtraIssue"].ToString() == "0") ? "" : Convert.ToSingle(dt.Rows[i]["ExtraIssue"].ToString()).ToString("#####0.0")) + "</td>");
            StrRep.Append("<td  style='text-align:right;border-top: 1px;'>" + ((dt.Rows[i]["Recvd_Qty"].ToString() == "" || dt.Rows[i]["Recvd_Qty"].ToString() == "0") ? "" : Convert.ToSingle(dt.Rows[i]["Recvd_Qty"].ToString()).ToString("#####0.0")) + "</td>");

            StrRep.Append("</tr>");
        }
        StrRep.Append("</tbody>");
        StrRep.Append("</table>");
        return StrRep.ToString();
    }

}
