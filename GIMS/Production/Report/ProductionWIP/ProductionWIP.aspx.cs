using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_ProductionWIP : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string Compcode = string.Empty;
            string UserGroupPremises = string.Empty;
            string UserProfile = string.Empty;
            string LoginName = string.Empty;
            Compcode = Session["CookieConnection"].ToString();
            UserGroupPremises = Session["UserGroupPremises"].ToString().Replace("'", "");
            UserProfile = Session["UserProfile"].ToString().ToUpper();
            LoginName = Session["LoginName"].ToString();
            string ReportType = "0";

            if (Request.QueryString["ReportType"] != null)
                ReportType = Request.QueryString["ReportType"].ToString();

            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','"
                + UserGroupPremises + "','" + UserProfile + "','" + LoginName + "'," + ReportType + ");", true);

        }
    }

    #region Bind Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PremisesNameDet[] BindPremises(string GroupPremises)
    {

        DataTable dtPremises = new DataTable();
        List<PremisesNameDet> details = new List<PremisesNameDet>();

        string strget = String.Empty;
        //if (GroupPremises != null && GroupPremises != "")
        //    strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'  and id in (" + GroupPremises + ") order by [select] desc";
        //else
        strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'   Or id = 59   order by [select] desc";
        dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];


        foreach (DataRow dtrow in dtPremises.Rows)
        {

            PremisesNameDet user = new PremisesNameDet();
            user.Id = dtrow["id"].ToString();
            user.PREMISES = dtrow["PREMISES"].ToString();
            user.Compcode = dtrow["CompCode"].ToString();
            details.Add(user);
        }

        return details.ToArray();
    }
    public class PremisesNameDet
    {
        public string Id { get; set; }
        public string PREMISES { get; set; }
        public string Compcode { get; set; }

    }
    #endregion
    #region Bind Buyer Merchant
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static BuyerMerchantDet[] BindBuyerMerchant(string UserProfile, string BuyerMer, string SelPremises, string DateFrom
        , string DateTo, string DateFilter, string ShippedStatus, string Compcode, string Login, string ProdPremises, string Buyers)
    {

        DataTable dtPremises = new DataTable();
        List<BuyerMerchantDet> details = new List<BuyerMerchantDet>();
        DataTable dtBuyer = new DataTable();

        string str = "OL_SPProductionWIPDropDown " + BuyerMer + ",'" + SelPremises + "','" + DateFrom + "','" + DateTo + "',0,'" + Buyers + "',0,0,'" + ShippedStatus + "'";

        dtBuyer = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dtBuyer.Rows)
        {

            BuyerMerchantDet user = new BuyerMerchantDet();
            user.Id = dtrow["DataId"].ToString();
            user.Buyer = dtrow["DataValue"].ToString();

            details.Add(user);
        }

        return details.ToArray();
    }
    public class BuyerMerchantDet
    {
        public string Id { get; set; }
        public string Buyer { get; set; }

    }

    public static DataTable GetBuyerwiseDtls_DropDown(string Compcode, string LoginName, string FromDate
        , string ToDate, string ShippedStatus, string SelBuyerMerch, string SelDates)
    {
        string Qry = "";
        string QryPendingStatus = "";
        string strget = "";
        if (SelBuyerMerch == "0")
        {
            strget = "SELECT distinct buyer as Buyer,ID from tbl_BuyerWisePerformance where compcode='" + Compcode + "'  and Merchant like '" + LoginName + "%'  and ";
        }
        else
        {
            strget = "SELECT distinct Merchant as Marchant from tbl_BuyerWisePerformance where compcode='" + Compcode + "' and Merchant like '" + LoginName + "%' and ";

        }
        if (SelDates == "0")
        {
            strget += " DATEADD(dd, 0, DATEDIFF(dd, 0, PCD))<=DATEADD(dd, 0, DATEDIFF(dd, 0, '" + ToDate + "')) ";
            if (ShippedStatus == "0")
            {
                Qry = Qry + " and (StatusShipped='Un Shipped' or StatusShipped='Partial') ";
            }
            else
            {
                Qry = Qry + " and (StatusShipped='Short Shipped' or StatusShipped='Shipped') ";
                strget += " and DATEADD(dd, 0, DATEDIFF(dd, 0, PCD)) >=DATEADD(dd, 0, DATEDIFF(dd, 0, '" + FromDate + "')) ";
            }
        }
        else
        {
            strget += " DATEADD(dd, 0, DATEDIFF(dd, 0, first_delivery_date))<=DATEADD(dd, 0, DATEDIFF(dd, 0, '" + ToDate + "')) ";
            if (ShippedStatus == "0")
            {
                Qry = Qry + " and (StatusShipped='Un Shipped' or StatusShipped='Partial') ";
            }
            else
            {
                Qry = Qry + " and (StatusShipped='Short Shipped' or StatusShipped='Shipped') ";
                strget += " and DATEADD(dd, 0, DATEDIFF(dd, 0, first_delivery_date)) >= DATEADD(dd, 0, DATEDIFF(dd, 0, '" + FromDate + "')) ";
            }
        }
        strget += "  " + Qry + QryPendingStatus;
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt;

    }
    #endregion
    #region Bind Brand
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static BrandNameDet[] BindBrand(string Compcode, string LoginName, string FromDate, string ToDate
        , string ShippedStatus, string SelBuyerMerch, string SelDates, string AllSelPremises, string AllBuyer, string ProdPremises)
    {

        List<BrandNameDet> details = new List<BrandNameDet>();


        string str = "OL_SPProductionWIPDropDown 0,'" + AllSelPremises + "','" + FromDate + "','" + ToDate + "',1,'" + AllBuyer + "',0,0,'" + ShippedStatus + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        foreach (DataRow dtrow in dt.Rows)
        {

            BrandNameDet user = new BrandNameDet();
            user.Id = dtrow["DataId"].ToString();
            user.Brand = dtrow["DataValue"].ToString();

            details.Add(user);
        }

        return details.ToArray();
    }
    public class BrandNameDet
    {
        public string Id { get; set; }
        public string Brand { get; set; }

    }
    #endregion
    #region Bind Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static StyleNameDet[] BindStyle(string Compcode, string LoginName, string FromDate, string ToDate, string ShippedStatus, string SelBuyerMerch
        , string SelDates, string AllSelPremises, string AllBuyer, string Brand, string ProdPremises)
    {

        List<StyleNameDet> details = new List<StyleNameDet>();
        string str = "OL_SPProductionWIPDropDown 0,'" + AllSelPremises + "','" + FromDate + "','" + ToDate + "',2,'" + AllBuyer + "','" + Brand + "',0,'" + ShippedStatus + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {

            StyleNameDet user = new StyleNameDet();
            user.Id = dtrow["DataId"].ToString();
            user.STYLENO = dtrow["DataValue"].ToString();

            details.Add(user);
        }

        return details.ToArray();
    }
    public class StyleNameDet
    {
        public string Id { get; set; }
        public string STYLENO { get; set; }

    }
    #endregion
    #region Bind Key Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static KeyNumberNameDet[] BindKeyNumber(string Compcode, string LoginName, string FromDate, string ToDate, string ShippedStatus, string SelBuyerMerch
        , string SelDates, string AllSelPremises, string AllBuyer, string Brand, string style, string ProdPremises)
    {

        List<KeyNumberNameDet> details = new List<KeyNumberNameDet>();
        string str = "OL_SPProductionWIPDropDown 0,'" + AllSelPremises + "','" + FromDate + "','" + ToDate + "',3,'" + AllBuyer + "','" + Brand + "','" + style + "','" + ShippedStatus + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {

            KeyNumberNameDet user = new KeyNumberNameDet();
            user.Key_Number = dtrow["DataId"].ToString();
            user.IdKey_Number = dtrow["DataValue"].ToString();

            details.Add(user);
        }

        return details.ToArray();
    }
    public class KeyNumberNameDet
    {
        public string Key_Number { get; set; }
        public string IdKey_Number { get; set; }

    }
    #endregion

    #region Bind Report
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string KeyNumber, string ProdPremises, string FromDate,
        string Todate, string OrderReport, string Compcode, string BuyerMerchat, string Buyers, string Brand, string Style
        , string shippedStatus, string PoWise, string ReportType, string BreakType, string ChkRateAvgWise, int poSummary, string ProdReport)
    {
        return BindWIPReport(KeyNumber, ProdPremises, FromDate, Todate, OrderReport, Compcode, BuyerMerchat, Buyers, Brand, Style, shippedStatus, PoWise, ReportType, BreakType, ChkRateAvgWise, poSummary, ProdReport);
    }
    #endregion

    #region Method : Globle Key Number Finder
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetKeyNumber(string Compcode, string LoginName, string FromDate, string ToDate, string ShippedStatus, string SelBuyerMerch
        , string SelDates, string AllSelPremises, string AllBuyer, string Brand, string style, string Key_number)
    {

        string Key_Nos = String.Empty;

        try
        {

            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("sp_SelectKeyNumber_ForWeb", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataTable dt = new DataTable();
            //================================================================
            cmd.Parameters.AddWithValue("@ShippedStatus", ShippedStatus);
            //================================================================         
            cmd.Parameters.AddWithValue("@Premisses", "");
            //==================================================================


            if (SelDates != "")
                cmd.Parameters.AddWithValue("@DateFrom", FromDate);
            else
                cmd.Parameters.AddWithValue("@DateFrom", null);
            //===================================================================
            cmd.Parameters.AddWithValue("@Date", ToDate);
            //===================================================================
            if (SelDates == "0")
                cmd.Parameters.AddWithValue("@IsPCD", 3);
            else if (SelDates == "1")
                cmd.Parameters.AddWithValue("@IsPCD", 1);
            else if (SelDates == "2")
                cmd.Parameters.AddWithValue("@IsPCD", 2);
            //===================================================================
            cmd.Parameters.AddWithValue("@Buyer", AllBuyer);
            //====================================================================
            if ((Brand != "-Select-") && Brand != "")
                cmd.Parameters.AddWithValue("@Brand", Brand);
            else
                cmd.Parameters.AddWithValue("@Brand", "");
            //=====================================================================

            if ((style != "-Select-") && style != "")
                cmd.Parameters.AddWithValue("@Style", style);
            else
                cmd.Parameters.AddWithValue("@Style", "");
            //======================================================================

            string[] Keys = Key_number.Split(' ');

            if (Key_number != "")
                cmd.Parameters.AddWithValue("@Key_NUmber", Keys[0]);
            else
                cmd.Parameters.AddWithValue("@Key_NUmber", "");
            //=======================================================================

            cmd.Parameters.AddWithValue("@ProductionPremises", AllSelPremises);

            cmd.Parameters.AddWithValue("@Description", "");
            Key_Nos = cmd.ExecuteScalar().ToString();
            con.Close();

        }
        catch
        {

        }


        return Key_Nos.TrimEnd(',');
    }
    #endregion

    #region Set Permission
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Permission[] GetPermission(string LoginName)
    {
        GGWebService WService = new GGWebService();
        DataTable dt = new DataTable();
        List<Permission> details = new List<Permission>();
        Permission Permision = new Permission();
        dt = WService.GetPermissions("LEFT OVER", LoginName);

        DataView Dv = dt.DefaultView;

        Dv.RowFilter = " PermissionName = 'FABRIC' ";
        Permision.Fabric = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = "PermissionName = 'FABRICDetail' ";
        Permision.Detail = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = "PermissionName = 'ExportExcel' ";
        Permision.Excel = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = "PermissionName = 'ACCESSORY' ";
        Permision.Accessory = Dv.Count == 0 ? "0" : "1";

        dt = WService.GetPermissions("OCR", LoginName);

        Dv = dt.DefaultView;


        Dv.RowFilter = " PermissionName = 'FABRICUPDATION' ";
        Permision.FabricLeftOver = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = " PermissionName = 'ACCESSORYUPDATION' ";
        Permision.AccLeftOver = Dv.Count == 0 ? "0" : "1";




        details.Add(Permision);

        return details.ToArray();
    }

    public class Permission
    {
        public string Fabric { get; set; }
        public string Accessory { get; set; }
        public string Excel { get; set; }
        public string Detail { get; set; }
        public string FabricLeftOver { get; set; }
        public string AccLeftOver { get; set; }

    }
    #endregion

    #region get key No styleWise
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetKeyNoStyleWise(string StyleNo)
    {
        StyleNo = StyleNo.Trim();

        string KeyString = string.Empty;
        string str = string.Empty;
        str = " Select  (Select EO.Key_NUmber +','   	 FROM    EXPORT_ORDER  EO 	 LEFT  JOIN   STYLE S ON EO.STYLE = S.id  ";
        str += " where S.STYLENO Like '" + StyleNo + "%' and KEY_NUMBER not like '%SO%' and KEY_NUMBER not like '%JO%'";
        str += " Group By  EO.Key_NUmber  for xml path('')) as Key_Number";

        KeyString = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();


        return KeyString;
    }

    #endregion

    #region Bind WIPReport
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindWIPReport(string KeyNumber, string ProdPremises, string FromDate, string Todate, string OrderReport, string Compcode
        , string BuyerMerchat, string Buyers, string Brand, string Style, string shippedStatus, string PoWise, string ReportType, string BreakType, string ChkRateAvgWise, int poSummary, string ProdReport)
    {

         string str = "Ol_SPProductionWIP '" + Compcode + "','" + FromDate + "','" + Todate + "','" + BuyerMerchat + "','" + Buyers + "','" + Brand + "'";
        str += " ,'" + Style + "','" + (KeyNumber == "0" ? "" : KeyNumber) + "','" + shippedStatus + "','" + PoWise + "','" + BreakType + "','" + ChkRateAvgWise + "','" + ProdReport + "' ";

        if (shippedStatus == "4" || shippedStatus == "6")
        {
            str = "Ol_SPProductionWIP_Unshipped '" + Compcode + "','" + FromDate + "','" + Todate + "','" + BuyerMerchat + "','" + Buyers + "','" + Brand + "'";
            str += " ,'" + Style + "','" + (KeyNumber == "0" ? "" : KeyNumber) + "','" + shippedStatus + "','" + PoWise + "'," + poSummary + " ";
        }

        if (ReportType == "1")
        {
            str = "Ol_SPProductionWIP_Prod '" + Compcode + "','" + FromDate + "','" + Todate + "','" + BuyerMerchat + "','" + Buyers + "','" + Brand + "'";
            str += " ,'" + Style + "','" + (KeyNumber == "0" ? "" : KeyNumber) + "','" + shippedStatus + "','" + PoWise + "' ";
        }
        if (ReportType == "2")
        {
            str = "Sp_WIPReport_New '" + Compcode + "','" + FromDate + "','" + Todate + "','" + BuyerMerchat + "','" + Buyers + "','" + Brand + "'";
            str += " ,'" + Style + "','" + (KeyNumber == "0" ? "" : KeyNumber) + "','" + shippedStatus + "','" + PoWise + "' ";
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

    //    ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        DataTable dt = new DataTable();
        dt = ds.Tables[0];

        if (ReportType == "1")
            return CreateProductionSummaryReport(ds, FromDate, Todate, shippedStatus);
        else if (ReportType == "2")
            return CreateWIPReport_New(ds, FromDate, Todate, shippedStatus, PoWise);
        else
        {
            if (ProdReport == "0")
                return CreateWIPReport(ds, FromDate, Todate, shippedStatus, PoWise, ChkRateAvgWise, ProdReport);
            else
                return CreateWIPReport_Summary(ds, FromDate, Todate, shippedStatus, PoWise, ChkRateAvgWise, ProdReport);
        }
            
    }
    #endregion

    public static string CreateProductionSummaryReport(DataSet ds, string FromDate, string Todate, string shippedStatus)
    {
        DataTable dt = new DataTable();
        dt = ds.Tables[0];

        StringBuilder ReportString = new StringBuilder();

        ReportString.Append("<table  id='Tblheader' style='width: 100%;display:none'>");
        ReportString.Append("<tr>");
        ReportString.Append("<td colspan='16' style='text-align:center'><span  style='font-weight:bold;font-size:15px'>" +
            ds.Tables[1].Rows[0]["COMPANY"].ToString() + "</span> ");

        //+ " (" + ds.Tables[1].Rows[0]["City"].ToString() + ")
        ReportString.Append("<span style='font-weight:bold;font-size:12px'>" + ds.Tables[1].Rows[0]["PREMISES"].ToString() + "</span></td>");
        ReportString.Append("</tr>");
        ReportString.Append("<tr>");
        if (shippedStatus == "0")
            ReportString.Append("<td colspan='5' style='font-weight:bold;font-size:12px'>Production Report as on :-" + FromDate + "</td>");
        else
            ReportString.Append("<td colspan='5' style='font-weight:bold;font-size:12px'>Production Report  Between " + FromDate + "  and  " + Todate + "</td>");

        ReportString.Append("<td colspan='6' style='text-align:center'></td>");
        ReportString.Append("<td colspan='5' style='text-align:right'><span style='font-weight:bold;font-size:12px'>Group On:</span>");
        ReportString.Append("<span style='font-weight:bold;font-size:12px'>Style/Key_No/Colour/PO/Country</span></td>");
        ReportString.Append("</tr></table>");

        ReportString.Append("<table id='TblMain' border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='width: 100%;font: normal 9px Arial, Helvetica, sans-serif;'>");
        ReportString.Append("<thead>");
        ReportString.Append("<tr style='background-color: #c0c0c0; height: 25px;font-size:9px'>");
        ReportString.Append("<th style='min-width:52px;max-width:55px;text-align:left;Padding-left:3px;'>Buyer</th>");
        ReportString.Append("<th style='min-width:50px;max-width:55px;text-align:left;Padding-left:3px;'>Style No</th>");
        ReportString.Append("<th style='min-width:40px;max-width:45px;text-align:left;Padding-left:3px;'>Del. Date<br /> Country</th>");
        ReportString.Append("<th style='min-width:45px;max-width:50px;text-align:left;Padding-left:3px;'>Fabric </th>");
        ReportString.Append("<th style='min-width:50px;max-width:52px;text-align:left;Padding-left:3px;'>Print/<br />Colour</th>");
        ReportString.Append("<th style='min-width:26px;max-width:36px;text-align:right;Padding-right:3px;'>Order Qty</th>");
        ReportString.Append("<th style='min-width:40px;max-width:40px;text-align:center;Padding-right:3px;'>Cutting</th>");
        ReportString.Append("<th style='min-width:40px;max-width:40px;text-align:center;Padding-right:3px;'>Stitching</th>");
        ReportString.Append("<th style='min-width:60px;max-width:40px;text-align:center;Padding-right:3px;'>Comp/Machine</th>");
        ReportString.Append("<th style='min-width:60px;max-width:40px;text-align:center;Padding-right:3px;'>Hand Emb.</th>");
        ReportString.Append("<th style='min-width:60px;max-width:40px;text-align:center;Padding-right:3px;'>Washing</th>");
        ReportString.Append("<th style='min-width:60px;max-width:40px;text-align:center;Padding-right:3px;'>Finishing</th>");
        ReportString.Append("<th style='min-width:60px;max-width:40px;text-align:center;Padding-right:3px;'>Packing</th>");
        ReportString.Append("</tr>");

        //ReportString.Append("<tr style='background-color: #c0c0c0; height: 25px;'>");
        //ReportString.Append("<th style='width: 20px;'>CUT</th>");
        //ReportString.Append("<th style='width: 20px;'>Dis-<br/>patch</th>");
        //ReportString.Append("<th>Today</th>");
        //ReportString.Append("<th>Total</th>");
        //ReportString.Append("<th>Off M/C</th>");
        //ReportString.Append("<th>Bal. Rec.</th>");
        //ReportString.Append("<th>Issue</th>");
        //ReportString.Append("<th>Rec.</th>");
        //ReportString.Append("<th>Disp.</th>");
        //ReportString.Append("<th>Bal. Rec.</th>");
        //ReportString.Append("<th>Issue</th>");
        //ReportString.Append("<th>Rec.</th>");
        //ReportString.Append("<th>Disp.</th>");
        //ReportString.Append("<th>Bal. Rec.</th>");
        //ReportString.Append("<th>Today</th>");
        //ReportString.Append("<th>Total</th>");
        //ReportString.Append("<th>Bal.to Wash</th>");
        //ReportString.Append("<th>Today</th>");
        //ReportString.Append("<th>Total</th>");
        //ReportString.Append("<th>Bal.to Finish</th>");
        //ReportString.Append(" <th>Today</th>");
        //ReportString.Append("<th>Total</th>");
        //ReportString.Append("<th>Bal.to Pack</th>");
        //ReportString.Append("<th>&nbsp;</th>");
        //ReportString.Append("<th>/Rem.</th>");
        //ReportString.Append("</tr>");
        ReportString.Append("</thead>");
        ReportString.Append("<tbody>");

        float BOOrdQty = 0, Cut = 0, OffMC = 0, CompMachineRec = 0, HandEmbRec = 0, TodayRecWashQty = 0, TodayRecFinQty = 0, TodayRecPackQty = 0;

        foreach (DataRow row in dt.Rows)
        {

            BOOrdQty += float.Parse(row["BOOrdQty"].ToString());
            Cut += float.Parse(row["Cut"].ToString());
            OffMC += float.Parse(row["OffMC"].ToString());
            CompMachineRec += float.Parse(row["CompMachineRec"].ToString());
            HandEmbRec += float.Parse(row["HandEmbRec"].ToString());
            TodayRecWashQty += float.Parse(row["TodayRecWashQty"].ToString());
            TodayRecFinQty += float.Parse(row["TodayRecFinQty"].ToString());
            TodayRecPackQty += float.Parse(row["TodayRecPackQty"].ToString());


            ReportString.Append("<tr>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;min-width:52px;max-width:55px;'>" + row["Buyer"].ToString() + "</td>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;min-width:50px;max-width:55px;'>" + row["STYLENO"].ToString() + "</td>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;min-width:40px;max-width:45px;'>" + row["FIRST_DELIVERY_DATE"].ToString() + "<br/>" + row["COUNTRY"].ToString() + "</td>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;min-width:45px;max-width:50px;'>" + row["FABRIC"].ToString() + "<br/>" + row["PONUMBER"].ToString() + "</td>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;min-width:50px;max-width:52px;'>" + row["Print"].ToString() + "<br/> " + row["Colour"].ToString() + "</td>");
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 26px;'>" + (row["BOOrdQty"].ToString() == "0" ? "" : row["BOOrdQty"].ToString()) + "</td>");

            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            ReportString.Append(" " + (row["Cut"].ToString() == "0" ? "" : row["Cut"].ToString()) + "</td>");

            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>"); ;
            ReportString.Append(" " + (row["OffMC"].ToString() == "0" ? "" : row["OffMC"].ToString()) + "</td>");

            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            ReportString.Append(" " + (row["CompMachineRec"].ToString() == "0" ? "" : row["CompMachineRec"].ToString()) + "</td>");

            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["HandEmbRec"].ToString() == "0" ? "" : row["HandEmbRec"].ToString()) + "</td>");

            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            ReportString.Append(" " + (row["TodayRecWashQty"].ToString() == "0" ? "" : row["TodayRecWashQty"].ToString()) + "</td>");

            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            ReportString.Append(" " + (row["TodayRecFinQty"].ToString() == "0" ? "" : row["TodayRecFinQty"].ToString()) + "</a></td>");

            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            ReportString.Append(" " + (row["TodayRecPackQty"].ToString() == "0" ? "" : row["TodayRecPackQty"].ToString()) + "</a></td>");

            ReportString.Append("</tr>");
        }

        ReportString.Append("<tr style='background-color: #c0c0c0;border-bottom: solid 1px #000000;height: 25px;font-weight:bold'>");
        ReportString.Append("<td style='font-weight:bold;text-align:right;'  ></td>");
        ReportString.Append("<td style='font-weight:bold;text-align:right;'  ></td>");
        ReportString.Append("<td style='font-weight:bold;text-align:right;'  ></td>");
        ReportString.Append("<td style='font-weight:bold;text-align:right;'  ></td>");  
        ReportString.Append("<td style='font-weight:bold;text-align:right;' >Grand Total</td>");        
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (BOOrdQty == 0 ? "" : BOOrdQty.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (Cut == 0 ? "" : Cut.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (OffMC == 0 ? "" : OffMC.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (CompMachineRec == 0 ? "" : CompMachineRec.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (HandEmbRec == 0 ? "" : HandEmbRec.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TodayRecWashQty == 0 ? "" : TodayRecWashQty.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TodayRecFinQty == 0 ? "" : TodayRecFinQty.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TodayRecPackQty == 0 ? "" : TodayRecPackQty.ToString()) + "</td>");
        ReportString.Append("</tr>");

        ReportString.Append("</tbody>");
        ReportString.Append("</table>");

        return ReportString.ToString();
    }

    public static string CreateWIPReport_New(DataSet ds, string FromDate, string Todate, string shippedStatus, string PoWise)
    {
        DataTable dt = new DataTable();
        dt = ds.Tables[0];

        StringBuilder ReportString = new StringBuilder();

        //ReportString.Append("<table  id='Tblheader' style='width: 100%;display:none'>");
        //ReportString.Append("<tr>");
        //ReportString.Append("<td colspan='16' style='text-align:center'><span  style='font-weight:bold;font-size:15px'>" +
        //    ds.Tables[1].Rows[0]["COMPANY"].ToString() + "</span> ");

        ////+ " (" + ds.Tables[1].Rows[0]["City"].ToString() + ")
        //ReportString.Append("<span style='font-weight:bold;font-size:12px'>" + ds.Tables[1].Rows[0]["PREMISES"].ToString() + "</span></td>");
        //ReportString.Append("</tr>");
        //ReportString.Append("<tr>");
        //if (shippedStatus == "0")
        //    ReportString.Append("<td colspan='5' style='font-weight:bold;font-size:12px'>Production Report as on :-" + FromDate + "</td>");
        //else
        //    ReportString.Append("<td colspan='5' style='font-weight:bold;font-size:12px'>Production Report  Between " + FromDate + "  and  " + Todate + "</td>");

        //ReportString.Append("<td colspan='6' style='text-align:center'></td>");
        //ReportString.Append("<td colspan='5' style='text-align:right'><span style='font-weight:bold;font-size:12px'>Group On:</span>");
        //ReportString.Append("<span style='font-weight:bold;font-size:12px'>Style/Key_No/Colour/PO/Country</span></td>");
        //ReportString.Append("</tr></table>");

        ReportString.Append("<table id='TblMain' border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='width: 100%;font: normal 11px Arial, Helvetica, sans-serif;'>");
        ReportString.Append("<thead>");

        ReportString.Append("<tr style='background-color: #c0c0c0; height: 25px;font-size:11px;font-weight:bold;'> ");
        ReportString.Append("<td Colspan=6> PARTICULARS </td>");
        ReportString.Append("<td Colspan=7> FABRIC STORE </td>");
        ReportString.Append("<td Colspan=8> CUTTING </td>");
        ReportString.Append("<td Colspan=3> PRINTING </td>");
        ReportString.Append("<td Colspan=3> EMBROIDERY </td>");
        ReportString.Append("<td Colspan=4> STITCHING </td>");
        ReportString.Append("<td Colspan=4> FINISHING </td>");
        ReportString.Append("<td Colspan=4> PACKING </td>");
        ReportString.Append("<td Colspan=3> SHIPPING DETAIL </td>");
        ReportString.Append("</tr>");

        ReportString.Append("<tr style='background-color: #c0c0c0; height: 25px;font-size:11px;font-weight:bold;'>");
        ReportString.Append("<td style='text-align:left;Padding-left:3px;'>Buyer</td>");
        ReportString.Append("<td style='text-align:left;Padding-left:3px;'>Style No</td>");
        ReportString.Append("<td style='text-align:left;Padding-left:3px;'>Key#</td>");
        ReportString.Append("<td style='text-align:left;Padding-left:3px;'>PO Qty</td>");
        ReportString.Append("<td style='text-align:left;Padding-left:3px;'>FOB </td>");
        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>Exchange Rate</td>");
        ReportString.Append("<td style='text-align:center;Padding-right:3px;'>ITEM DESCRIPTION (PRINT / COLOUR / QUAUALITY)</td>");
        ReportString.Append("<td style='text-align:center;Padding-right:3px;'>GRN PRICE</td>");
        ReportString.Append("<td style='text-align:center;Padding-right:3px;'>GRN QUANTITY RECEIVED</td>");
        ReportString.Append("<td style='text-align:center;Padding-right:3px;'>DOCKET CUT. AVG.</td>");
        ReportString.Append("<td style='text-align:center;Padding-right:3px;'>ISSUED TO CUTTING DEPTT </td>");
        ReportString.Append("<td style='text-align:center;Padding-right:3px;'>FABRIC QTY BALANCE IN STORE</td>");
        ReportString.Append("<td style='text-align:center;Padding-right:3px;'>FABRIC AMOUNT BALANCE IN STORE</td>");
        ReportString.Append("<td style='text-align:center;Padding-right:3px;'>FABRIC CONSUMED</td>");
        ReportString.Append("<td style='text-align:center;Padding-right:3px;'>FAB-BAL IN CUTTING</td>");

        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>CUTTING QUANTITY</td>");
        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>ACTUAL CUT. AVG.</td>");
        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>QTY ISSUE TO PRODUCTION</td>");
        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>QTY ISSUE TO PRINTING</td>");
        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>QTY ISSUE TO EMBROIDERY</td>");
        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>CUTTING BAL.IN CUTTING DEPT.</td>");

        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>QTY -RECEIVED (PRINTED)</td>");
        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>BAL. QTY. WITH PRINTER</td>");
        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>QTY. ISSUE TO PRODUCTION</td>");

        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>QTY  RECEIVED FROM EMBROIDERY</td>");
        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>BAL. QTY. WITH EMBROIDER</td>");
        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>ISSUED TO PRODUCTION</td>");

        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>QTY -OFF MACHINE</td>");        
        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>BAL. QTY. TO STITCH</td>");
        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>QTY. ISSUE TO FINISHING</td>");
        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>BAL. QTY. STITCHED</td>");

        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>QUANTITY FINISHED</td>");
        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>BAL. QTY. TO FINISH</td>");
        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>QTY. ISSUE TO PACKING</td>");
        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>BAL. QTY. FINISHED</td>");

        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>QUANTITY PACKED</td>");
        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>BAL. QTY. TO PACK</td>");
        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>QUANTITY SHIPPED</td>");
        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>BAL. QTY. PACKED (UN-SHIPPED)</td>");

        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>DATE OF SHIPMENT</td>");
        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>EXPORT CH. NO.</td>");
        ReportString.Append("<td style='text-align:right;Padding-right:3px;'>EXPORT INV. NO</td>");
        ReportString.Append("</tr>");

        ReportString.Append("</thead>");
        ReportString.Append("<tbody>");

        foreach (DataRow row in dt.Rows)
        {
      
            string Department = "";


            ReportString.Append("<tr>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;'>" + row["Buyer"].ToString() + "</td>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;'>" + row["STYLENO"].ToString() + "</td>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;'>" + row["Key_NUmber"].ToString() +  "</td>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;'>" + row["OrderQty"].ToString() +  "</td>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;'>" + row["Avg_Rate_NU"].ToString() +"</td>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;'> </td>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;'>" + row["Fabric"].ToString() + " " + row["Print"].ToString() + " " + row["Colour"].ToString() + " " + row["Quality"].ToString() + " " + row["fab_Acc_Process"].ToString() + "</td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["rate"].ToString() + " </td>");//+ " " + row["Currency"].ToString()
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["Rec_Qty"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["PP_Avg_Total"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["CutIssueQty"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["Left_Over"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["LeftOverAmt"].ToString() + " </td>");

            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["Fabric_Consumed"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["Fab_Bal_in_Cutting"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["CutQty"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["Actual_Cut_Avg"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["Qty_Issue_To_Production"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["Qty_Issue_To_Printing"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["Qty_Issue_To_Embroidery"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["Bal_In_Cut"].ToString() + " </td>");

            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["Qty_Received_Printed"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["Bal_Qty_Printed"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'> </td>");

            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["Qty_Received_from_Embroidery"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["Bal_Qty_with_Embroid"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'> </td>");

            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["SewRecQty"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["Bal_Qty_TO_STITCH"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["FinOrderQty"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["Bal_To_STITCHED"].ToString() + " </td>");

            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["FinRecQty"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["Bal_To_Fin"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["PackOrderQty"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["Bal_Qty_To_Packing"].ToString() + " </td>");
            
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["PackQty"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["Bal_Qty_To_Pack"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["ShipQty"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["Bal_Qty_Packed"].ToString() + " </td>");

            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["Ch_Ord_dt"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["Ch_Ord_No"].ToString() + " </td>");
            ReportString.Append("<td style='text-align:right;padding-right:2px;'>" + row["Invno"].ToString() + " </td>");

            
            ReportString.Append("</tr>");
        }


        ReportString.Append("</tbody>");
        ReportString.Append("</table>");

        return ReportString.ToString();
    }
    
    public static string CreateWIPReport(DataSet ds, string FromDate, string Todate, string shippedStatus, string PoWise, string RateAvgWise, string ProdReport)
    {
        DataTable dt = new DataTable();
        dt = ds.Tables[0];

        StringBuilder ReportString = new StringBuilder();

        ReportString.Append("<table  id='Tblheader' style='width: 100%;display:none'>");
        ReportString.Append("<tr>");
        ReportString.Append("<td colspan='16' style='text-align:center'><span  style='font-weight:bold;font-size:15px'>" +
            ds.Tables[1].Rows[0]["COMPANY"].ToString() + "</span> ");

        //+ " (" + ds.Tables[1].Rows[0]["City"].ToString() + ")
        ReportString.Append("<span style='font-weight:bold;font-size:12px'>" + ds.Tables[1].Rows[0]["PREMISES"].ToString() + "</span></td>");
        ReportString.Append("</tr>");
        ReportString.Append("<tr>");
        if (shippedStatus == "0")
            ReportString.Append("<td colspan='5' style='font-weight:bold;font-size:12px'>Production Report as on :-" + FromDate + "</td>");
        else
            ReportString.Append("<td colspan='5' style='font-weight:bold;font-size:12px'>Production Report  Between " + FromDate + "  and  " + Todate + "</td>");

        ReportString.Append("<td colspan='6' style='text-align:center'></td>");
        ReportString.Append("<td colspan='5' style='text-align:right'><span style='font-weight:bold;font-size:12px'>Group On:</span>");
        ReportString.Append("<span style='font-weight:bold;font-size:12px'>Style/Key_No/Colour/PO/Country</span></td>");
        ReportString.Append("</tr></table>");

        ReportString.Append("<table id='TblMain' border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='width: 100%;font: normal 9px Arial, Helvetica, sans-serif;'>");
        ReportString.Append("<thead>");
        ReportString.Append("<tr style='background-color: #c0c0c0; height: 25px;font-size:9px'>");
        ReportString.Append("<th rowspan='2' style='min-width:52px;max-width:55px;text-align:left;Padding-left:3px;'>Buyer</th>");
        ReportString.Append("<th rowspan='2' style='min-width:50px;max-width:55px;text-align:left;Padding-left:3px;'>Style No</th>");
        ReportString.Append("<th rowspan='2' style='min-width:50px;max-width:55px;text-align:left;Padding-left:3px;'>Order Unit</th>");
        ReportString.Append("<th rowspan='2' style='min-width:50px;max-width:55px;text-align:left;Padding-left:3px;'>Production Unit</th>");
        ReportString.Append("<th rowspan='2' style='min-width:40px;max-width:45px;text-align:left;Padding-left:3px;'>Del. Date<br /> Country</th>");
        ReportString.Append("<th rowspan='2' style='min-width:45px;max-width:50px;text-align:left;Padding-left:3px;'>Fabric " + (PoWise == "1" ? "<br/> PO Number" : "") + "</th>");
        ReportString.Append("<th rowspan='2' style='min-width:50px;max-width:52px;text-align:left;Padding-left:3px;'>Print/<br />Colour</th>");
        
        if (RateAvgWise == "1")
        {
            ReportString.Append("<th rowspan='2' style='min-width:50px;max-width:52px;text-align:right;Padding-left:3px;'>FOB(Avg)</th>");
            ReportString.Append("<th rowspan='2' style='min-width:100px;max-width:100px;text-align:left;Padding-left:3px;'>Cutt /<br />Avg.</th>");          
        }
        ReportString.Append("<th rowspan='2' style='min-width:26px;max-width:36px;text-align:right;Padding-right:3px;'>Order Qty</th>");
        ReportString.Append("<th colspan='2' style='min-width:40px;max-width:40px;text-align:center;Padding-right:3px;'>Cutting</th>");
        ReportString.Append("<th colspan='2' style='min-width:40px;max-width:40px;text-align:center;Padding-right:3px;'>Semi Stitch</th>");
        ReportString.Append("<th colspan='2' style='min-width:40px;max-width:40px;text-align:center;Padding-right:3px;'>Stitching</th>");
        ReportString.Append("<th colspan='4' style='min-width:60px;max-width:40px;text-align:center;Padding-right:3px;'>Comp/Machine</th>");
        ReportString.Append("<th colspan='4' style='min-width:60px;max-width:40px;text-align:center;Padding-right:3px;'>Hand Emb.</th>");
        ReportString.Append("<th colspan='3' style='min-width:60px;max-width:40px;text-align:center;Padding-right:3px;'>Washing</th>");
        ReportString.Append("<th colspan='3' style='min-width:60px;max-width:40px;text-align:center;Padding-right:3px;'>Finishing</th>");
        ReportString.Append("<th colspan='3' style='min-width:60px;max-width:40px;text-align:center;Padding-right:3px;'>Packing</th>");
        ReportString.Append("<th style='min-width:30px;max-width:30px;text-align:right;Padding-right:3px;'>Shipped</th>");
        ReportString.Append("<th style='min-width:30px;max-width:30px;text-align:left;Padding-left:3px;'>Un Ship.</th>");
        ReportString.Append("</tr>");
        ReportString.Append("<tr style='background-color: #c0c0c0; height: 25px;'>");
        ReportString.Append("<th style='width: 20px;'>CUT</th>");
        ReportString.Append("<th style='width: 20px;'>Dis-<br/>patch</th>");
        ReportString.Append("<th>Today</th>");
        ReportString.Append("<th>Total</th>");
        ReportString.Append("<th>Off M/C</th>");
        ReportString.Append("<th>Bal. Rec.</th>");
        ReportString.Append("<th>Issue</th>");
        ReportString.Append("<th>Rec.</th>");
        ReportString.Append("<th>Disp.</th>");
        ReportString.Append("<th>Bal. Rec.</th>");
        ReportString.Append("<th>Issue</th>");
        ReportString.Append("<th>Rec.</th>");
        ReportString.Append("<th>Disp.</th>");
        ReportString.Append("<th>Bal. Rec.</th>");
        ReportString.Append("<th>Today</th>");
        ReportString.Append("<th>Total</th>");
        ReportString.Append("<th>Bal.to Wash</th>");
        ReportString.Append("<th>Today</th>");
        ReportString.Append("<th>Total</th>");
        ReportString.Append("<th>Bal.to Finish</th>");
        ReportString.Append(" <th>Today</th>");
        ReportString.Append("<th>Total</th>");
        ReportString.Append("<th>Bal.to Pack</th>");
        ReportString.Append("<th>&nbsp;</th>");
        ReportString.Append("<th>/Rem.</th>");
        ReportString.Append("</tr>");
        ReportString.Append("</thead>");
        ReportString.Append("<tbody>");

        var GroupStyle = "";
        int CountRow = 0;

        int totOrdQty = 0;
        int totCUTQty = 0;
        int totDispatchQty = 0;
        int TotSemiToday = 0;
        int TotSemiTotal = 0;
        int TotStitchingOff = 0;
        int TotStitchingBalRec = 0;

        int TotCompIssue = 0;
        int TotCompRec = 0;
        int TotCompBalRec = 0;

        int TotHandIssue = 0;
        int TotHandRec = 0;
        int TotHandBalRec = 0;

        int TotWashToday = 0;
        int TotWashTotal = 0;
        int TotWashBal = 0;

        int TotFinToday = 0;
        int TotFinTotal = 0;
        int TotFinBal = 0;

        int TotPackToday = 0;
        int TotPackTotal = 0;
        int TotPackBal = 0;

        int TotShippedQty = 0;
        int TotUnShippedQty = 0;
        int TotCompMachineDisp = 0;
        int TotHandEmbDisp = 0;
        ///
        int GtotOrdQty = 0;
        int GtotCUTQty = 0;
        int GtotDispatchQty = 0;
        int GTotSemiToday = 0;
        int GTotSemiTotal = 0;
        int GTotStitchingOff = 0;
        int GTotStitchingBalRec = 0;

        int GTotCompIssue = 0;
        int GTotCompRec = 0;
        int GTotCompBalRec = 0;

        int GTotHandIssue = 0;
        int GTotHandRec = 0;
        int GTotHandBalRec = 0;

        int GTotWashToday = 0;
        int GTotWashTotal = 0;
        int GTotWashBal = 0;

        int GTotFinToday = 0;
        int GTotFinTotal = 0;
        int GTotFinBal = 0;

        int GTotPackToday = 0;
        int GTotPackTotal = 0;
        int GTotPackBal = 0;

        int GTotShippedQty = 0;
        int GTotUnShippedQty = 0;
        int GTotCompMachineDisp = 0;
        int GTotHandEmbDisp = 0;

        foreach (DataRow row in dt.Rows)
        {
            if (GroupStyle != row["STYLENO"].ToString() && CountRow != 0)
            {

                ReportString.Append("<tr style='background-color: #c0c0c0;border-bottom: solid 1px #000000;height: 25px;font-weight:bold'>");
                ReportString.Append("<td style='font-weight:bold;padding-left:2px;'>Style Total</td>");
                ReportString.Append("<td></td>");
                ReportString.Append("<td>&nbsp;</td>");
                ReportString.Append("<td>&nbsp;</td>");
                ReportString.Append("<td>&nbsp;</td>");
                ReportString.Append("<td>&nbsp;</td>");
                ReportString.Append("<td>&nbsp;</td>");
                if (RateAvgWise == "1")
                {
                    ReportString.Append("<td>&nbsp;</td>");
                    ReportString.Append("<td>&nbsp;</td>");
                }
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (totOrdQty == 0 ? "" : totOrdQty.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (totCUTQty == 0 ? "" : totCUTQty.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (totDispatchQty == 0 ? "" : totDispatchQty.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotSemiToday == 0 ? "" : TotSemiToday.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotSemiTotal == 0 ? "" : TotSemiTotal.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotStitchingOff == 0 ? "" : TotStitchingOff.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotStitchingBalRec == 0 ? "" : TotStitchingBalRec.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotCompIssue == 0 ? "" : TotCompIssue.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotCompRec == 0 ? "" : TotCompRec.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotCompMachineDisp == 0 ? "" : TotCompMachineDisp.ToString()) + "</td>");//Disp

                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotCompBalRec == 0 ? "" : TotCompBalRec.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotHandIssue == 0 ? "" : TotHandIssue.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotHandRec == 0 ? "" : TotHandRec.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotHandEmbDisp == 0 ? "" : TotHandEmbDisp.ToString()) + "</td>");//IssueDisp

                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotHandBalRec == 0 ? "" : TotHandBalRec.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotWashToday == 0 ? "" : TotWashToday.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotWashTotal == 0 ? "" : TotWashTotal.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotWashBal == 0 ? "" : TotWashBal.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotFinToday == 0 ? "" : TotFinToday.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotFinTotal == 0 ? "" : TotFinTotal.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotFinBal == 0 ? "" : TotFinBal.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotPackToday == 0 ? "" : TotPackToday.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotPackTotal == 0 ? "" : TotPackTotal.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotPackBal == 0 ? "" : TotPackBal.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotShippedQty == 0 ? "" : TotShippedQty.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotUnShippedQty == 0 ? "" : TotUnShippedQty.ToString()) + "</td>");
                ReportString.Append("</tr>");

                totOrdQty = 0; totCUTQty = 0; totDispatchQty = 0; TotSemiToday = 0; TotSemiTotal = 0; TotStitchingOff = 0;
                TotStitchingBalRec = 0; TotCompIssue = 0; TotCompRec = 0; TotCompBalRec = 0; TotHandIssue = 0;
                TotHandRec = 0; TotHandBalRec = 0; TotWashToday = 0; TotWashTotal = 0; TotWashBal = 0;
                TotFinToday = 0; TotFinTotal = 0; TotFinBal = 0; TotPackToday = 0; TotPackTotal = 0;
                TotPackBal = 0; TotShippedQty = 0; TotUnShippedQty = 0; TotCompMachineDisp = 0;

            }
            GroupStyle = row["STYLENO"].ToString();
            CountRow += 1;

            totOrdQty += int.Parse(row["BOOrdQty"].ToString());
            totCUTQty += int.Parse(row["Cut"].ToString());
            totDispatchQty += int.Parse(row["Dispatch"].ToString());
            TotSemiToday += int.Parse(row["TodaySemiStitch"].ToString());
            TotSemiTotal += int.Parse(row["TotalSemiStitch"].ToString());
            TotStitchingOff += int.Parse(row["OffMC"].ToString());
            TotStitchingBalRec += int.Parse(row["BalRec"].ToString());
            TotCompIssue += int.Parse(row["CompMachineIssue"].ToString());
            TotCompRec += int.Parse(row["CompMachineRec"].ToString());
            TotCompBalRec += int.Parse(row["CompMachineBal"].ToString());
            TotHandIssue += int.Parse(row["HandEmbIssue"].ToString());
            TotHandRec += int.Parse(row["HandEmbRec"].ToString());
            TotHandBalRec += int.Parse(row["HandEmbBal"].ToString());
            TotWashToday += int.Parse(row["TodayRecWashQty"].ToString());
            TotWashTotal += int.Parse(row["TotalRecWashQty"].ToString());
            TotWashBal += int.Parse(row["WashBal"].ToString());
            TotFinToday += int.Parse(row["TodayRecFinQty"].ToString());
            TotFinTotal += int.Parse(row["TotalRecFinQty"].ToString());
            TotFinBal += int.Parse(row["FinBal"].ToString());
            TotPackToday += int.Parse(row["TodayRecPackQty"].ToString());
            TotPackTotal += int.Parse(row["TotalRecPackQty"].ToString());
            TotPackBal += int.Parse(row["PackBal"].ToString());
            TotShippedQty += int.Parse(row["Shipped_Quantity"].ToString());
            TotUnShippedQty += int.Parse(row["UnshippedQty"].ToString());
            TotCompMachineDisp += int.Parse(row["CompMachineDisp"].ToString());
            TotHandEmbDisp += int.Parse(row["HandEmbDisp"].ToString());

            GtotOrdQty += int.Parse(row["BOOrdQty"].ToString());
            GtotCUTQty += int.Parse(row["Cut"].ToString());
            GtotDispatchQty += int.Parse(row["Dispatch"].ToString());
            GTotSemiToday += int.Parse(row["TodaySemiStitch"].ToString());
            GTotSemiTotal += int.Parse(row["TotalSemiStitch"].ToString());
            GTotStitchingOff += int.Parse(row["OffMC"].ToString());
            GTotStitchingBalRec += int.Parse(row["BalRec"].ToString());
            GTotCompIssue += int.Parse(row["CompMachineIssue"].ToString());
            GTotCompRec += int.Parse(row["CompMachineRec"].ToString());
            GTotCompBalRec += int.Parse(row["CompMachineBal"].ToString());
            GTotHandIssue += int.Parse(row["HandEmbIssue"].ToString());
            GTotHandRec += int.Parse(row["HandEmbRec"].ToString());
            GTotHandBalRec += int.Parse(row["HandEmbBal"].ToString());
            GTotWashToday += int.Parse(row["TodayRecWashQty"].ToString());
            GTotWashTotal += int.Parse(row["TotalRecWashQty"].ToString());
            GTotWashBal += int.Parse(row["WashBal"].ToString());
            GTotFinToday += int.Parse(row["TodayRecFinQty"].ToString());
            GTotFinTotal += int.Parse(row["TotalRecFinQty"].ToString());
            GTotFinBal += int.Parse(row["FinBal"].ToString());
            GTotPackToday += int.Parse(row["TodayRecPackQty"].ToString());
            GTotPackTotal += int.Parse(row["TotalRecPackQty"].ToString());
            GTotPackBal += int.Parse(row["PackBal"].ToString());
            GTotShippedQty += int.Parse(row["Shipped_Quantity"].ToString());
            GTotUnShippedQty += int.Parse(row["UnshippedQty"].ToString());
            GTotCompMachineDisp += int.Parse(row["CompMachineDisp"].ToString());
            GTotHandEmbDisp += int.Parse(row["HandEmbDisp"].ToString());
            string Department = "";


            ReportString.Append("<tr>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;min-width:52px;max-width:55px;'>" + row["Buyer"].ToString() + "</td>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;min-width:50px;max-width:55px;'>" + row["STYLENO"].ToString() + "<br/><br/>" + row["Key_number"].ToString() + "<br/><br/>" + row["KI_number"].ToString() + "</td>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;min-width:52px;max-width:55px;'>" + row["OrderUnit"].ToString() + "</td>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;min-width:52px;max-width:55px;'>" + row["ProdUnit"].ToString() + "</td>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;min-width:40px;max-width:45px;'>" + row["FIRST_DELIVERY_DATE"].ToString() + "<br/>" + row["COUNTRY"].ToString() + "</td>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;min-width:45px;max-width:50px;'>" + row["FABRIC"].ToString() + "<br/>" + row["PONUMBER"].ToString() + "</td>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;min-width:50px;max-width:52px;'>" + row["Print"].ToString() + "<br/> " + row["Colour"].ToString() + "</td>");

            if (RateAvgWise == "1")
            {
                ReportString.Append("<td style='text-align:right;padding-right:2px;min-width:52px;max-width:55px;'>" + row["OrderAvgRate"].ToString() + "<br/>" + row["Currency_Type"].ToString() + "</td>");
                ReportString.Append("<td style='text-align:left;padding-left:2px;min-width:52px;max-width:100px;'>" + row["Cutt_Avg_PP"].ToString().Replace(",", "<br/>") + "</td>");
            }

            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 26px;'>" + (row["BOOrdQty"].ToString() == "0" ? "" : row["BOOrdQty"].ToString()) + "</td>");

            Department = "CUTTING";
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            ReportString.Append(" " + (row["Cut"].ToString() == "0" ? "" : row["Cut"].ToString()) + "</a></td>");

            //Department = "DISPATCH";
            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 26px;'>");
            //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            //ReportString.Append(" " + (row["Dispatch"].ToString() == "0" ? "" : row["Dispatch"].ToString()) + "</a></td>");

            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["Dispatch"].ToString() == "0" ? "" : row["Dispatch"].ToString()) + "</td>");

            //Department = "SEMISTITCH";
            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 26px;'>");
            //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            //ReportString.Append(" " + (row["TodaySemiStitch"].ToString() == "0" ? "" : row["TodaySemiStitch"].ToString()) + "</a></td>");

            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["TodaySemiStitch"].ToString() == "0" ? "" : row["TodaySemiStitch"].ToString()) + "</td>");

            Department = "SEMISTITCH";
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            ReportString.Append(" " + (row["TotalSemiStitch"].ToString() == "0" ? "" : row["TotalSemiStitch"].ToString()) + "</a></td>");


            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 21px;'>" + (row["TotalSemiStitch"].ToString() == "0" ? "" : row["TotalSemiStitch"].ToString()) + "</td>");


            Department = "SEWING";
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            ReportString.Append(" " + (row["OffMC"].ToString() == "0" ? "" : row["OffMC"].ToString()) + "</a></td>");

            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 23px;'>" + (row["OffMC"].ToString() == "0" ? "" : row["OffMC"].ToString()) + "</td>");
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["BalRec"].ToString() == "0" ? "" : row["BalRec"].ToString()) + "</td>");

            Department = "EMBROIDERY (MACHINE)";
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            ReportString.Append(" " + (row["CompMachineIssue"].ToString() == "0" ? "" : row["CompMachineIssue"].ToString()) + "</a></td>");



            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 24px;'>" + (row["CompMachineIssue"].ToString() == "0" ? "" : row["CompMachineIssue"].ToString()) + "</td>");
            Department = "EMBROIDERY (MACHINE)";
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            ReportString.Append(" " + (row["CompMachineRec"].ToString() == "0" ? "" : row["CompMachineRec"].ToString()) + "</a></td>");

            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["CompMachineDisp"].ToString() == "0" ? "" : row["CompMachineDisp"].ToString()) + "</td>");

            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["CompMachineRec"].ToString() == "0" ? "" : row["CompMachineRec"].ToString()) + "</td>");

            Department = "EMBROIDERY (MACHINE)";
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            ReportString.Append(" " + (row["CompMachineBal"].ToString() == "0" ? "" : row["CompMachineBal"].ToString()) + "</a></td>");


            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 27px;'>" + (row["CompMachineBal"].ToString() == "0" ? "" : row["CompMachineBal"].ToString()) + "</td>");
            //Department = "HandEmbIssue";
            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 26px;'>");
            //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            //ReportString.Append(" " + (row["HandEmbIssue"].ToString() == "0" ? "" : row["HandEmbIssue"].ToString()) + "</a></td>");


            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["HandEmbIssue"].ToString() == "0" ? "" : row["HandEmbIssue"].ToString()) + "</td>");

            //Department = "HandEmbRec";
            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 26px;'>");
            //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            //ReportString.Append(" " + (row["HandEmbRec"].ToString() == "0" ? "" : row["HandEmbRec"].ToString()) + "</a></td>");

            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["HandEmbRec"].ToString() == "0" ? "" : row["HandEmbRec"].ToString()) + "</td>");

            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["HandEmbDisp"].ToString() == "0" ? "" : row["HandEmbDisp"].ToString()) + "</td>");
            //Department = "HandEmbBal";
            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 26px;'>");
            //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            //ReportString.Append(" " + (row["HandEmbBal"].ToString() == "0" ? "" : row["HandEmbBal"].ToString()) + "</a></td>");

            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["HandEmbBal"].ToString() == "0" ? "" : row["HandEmbBal"].ToString()) + "</td>");
            Department = "WASHING";
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            ReportString.Append(" " + (row["TodayRecWashQty"].ToString() == "0" ? "" : row["TodayRecWashQty"].ToString()) + "</a></td>");

            //  ReportString.Append("<td style='text-align:right;padding-right:5px;width: 21px;'>" + (row["TodayRecWashQty"].ToString() == "0" ? "" : row["TodayRecWashQty"].ToString()) + "</td>");
            Department = "WASHING";
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            ReportString.Append(" " + (row["TotalRecWashQty"].ToString() == "0" ? "" : row["TotalRecWashQty"].ToString()) + "</a></td>");

            //  ReportString.Append("<td style='text-align:right;padding-right:5px;width: 36px;'>" + (row["TotalRecWashQty"].ToString() == "0" ? "" : row["TotalRecWashQty"].ToString()) + "</td>");
            //Department = "WashBal";
            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 26px;'>");
            //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            //ReportString.Append(" " + (row["WashBal"].ToString() == "0" ? "" : row["WashBal"].ToString()) + "</a></td>");
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["WashBal"].ToString() == "0" ? "" : row["WashBal"].ToString()) + "</td>");


            Department = "FINISHING";
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            ReportString.Append(" " + (row["TodayRecFinQty"].ToString() == "0" ? "" : row["TodayRecFinQty"].ToString()) + "</a></td>");

            //  ReportString.Append("<td style='text-align:right;padding-right:5px;width: 21px;'>" + (row["TodayRecFinQty"].ToString() == "0" ? "" : row["TodayRecFinQty"].ToString()) + "</td>");

            Department = "FINISHING";
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            ReportString.Append(" " + (row["TotalRecFinQty"].ToString() == "0" ? "" : row["TotalRecFinQty"].ToString()) + "</a></td>");

            //  ReportString.Append("<td style='text-align:right;padding-right:5px;width: 40px;'>" + (row["TotalRecFinQty"].ToString() == "0" ? "" : row["TotalRecFinQty"].ToString()) + "</td>");

            //Department = "FinBal";
            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 26px;'>");
            //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            //ReportString.Append(" " + (row["FinBal"].ToString() == "0" ? "" : row["FinBal"].ToString()) + "</a></td>");

            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["FinBal"].ToString() == "0" ? "" : row["FinBal"].ToString()) + "</td>");

            Department = "PACKING";
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            ReportString.Append(" " + (row["TodayRecPackQty"].ToString() == "0" ? "" : row["TodayRecPackQty"].ToString()) + "</a></td>");

            // ReportString.Append("<td style='text-align:right;padding-right:5px;width: 21px;'>" + (row["TodayRecPackQty"].ToString() == "0" ? "" : row["TodayRecPackQty"].ToString()) + "</td>");
            Department = "PACKING";
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            ReportString.Append(" " + (row["TotalRecPackQty"].ToString() == "0" ? "" : row["TotalRecPackQty"].ToString()) + "</a></td>");

            //  ReportString.Append("<td style='text-align:right;padding-right:5px;width: 32px;'>" + (row["TotalRecPackQty"].ToString() == "0" ? "" : row["TotalRecPackQty"].ToString()) + "</td>");
            // Department = "PackBal";
            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 26px;'>");
            //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            //ReportString.Append(" " + (row["PackBal"].ToString() == "0" ? "" : row["PackBal"].ToString()) + "</a></td>");

            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["PackBal"].ToString() == "0" ? "" : row["PackBal"].ToString()) + "</td>");

            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 30px;'>" + (row["Shipped_Quantity"].ToString() == "0" ? "" : row["Shipped_Quantity"].ToString()) + "</td>");
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 30px;'>" + (row["UnshippedQty"].ToString() == "0" ? "" : row["UnshippedQty"].ToString()) + "</td>");
            ReportString.Append("</tr>");
        }

        ReportString.Append("<tr style='background-color: #c0c0c0;border-bottom: solid 1px #000000;height: 25px;font-weight:bold'>");
        ReportString.Append("<td style='font-weight:bold'>Style Total</td>");
        ReportString.Append("<td></td>");
        ReportString.Append("<td>&nbsp;</td>");
        ReportString.Append("<td>&nbsp;</td>");
        ReportString.Append("<td>&nbsp;</td>");
        ReportString.Append("<td>&nbsp;</td>");
        ReportString.Append("<td>&nbsp;</td>");
        if (RateAvgWise == "1")
        {
            ReportString.Append("<td>&nbsp;</td>");
            ReportString.Append("<td>&nbsp;</td>");
        }
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (totOrdQty == 0 ? "" : totOrdQty.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (totCUTQty == 0 ? "" : totCUTQty.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (totDispatchQty == 0 ? "" : totDispatchQty.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotSemiToday == 0 ? "" : TotSemiToday.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotSemiTotal == 0 ? "" : TotSemiTotal.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotStitchingOff == 0 ? "" : TotStitchingOff.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotStitchingBalRec == 0 ? "" : TotStitchingBalRec.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotCompIssue == 0 ? "" : TotCompIssue.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotCompRec == 0 ? "" : TotCompRec.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotCompMachineDisp == 0 ? "" : TotCompMachineDisp.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotCompBalRec == 0 ? "" : TotCompBalRec.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotHandIssue == 0 ? "" : TotHandIssue.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotHandRec == 0 ? "" : TotHandRec.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotHandEmbDisp == 0 ? "" : TotHandEmbDisp.ToString()) + "</td>");

        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotHandBalRec == 0 ? "" : TotHandBalRec.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotWashToday == 0 ? "" : TotWashToday.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotWashTotal == 0 ? "" : TotWashTotal.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotWashBal == 0 ? "" : TotWashBal.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotFinToday == 0 ? "" : TotFinToday.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotFinTotal == 0 ? "" : TotFinTotal.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotFinBal == 0 ? "" : TotFinBal.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotPackToday == 0 ? "" : TotPackToday.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotPackTotal == 0 ? "" : TotPackTotal.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotPackBal == 0 ? "" : TotPackBal.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotShippedQty == 0 ? "" : TotShippedQty.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotUnShippedQty == 0 ? "" : TotUnShippedQty.ToString()) + "</td>");
        ReportString.Append("</tr>");

        ReportString.Append("<tr style='background-color: #c0c0c0;border-bottom: solid 1px #000000;height: 25px;font-weight:bold'>");
        ReportString.Append("<td style='font-weight:bold'>Grand Total</td>");
        ReportString.Append("<td></td>");
        ReportString.Append("<td>&nbsp;</td>");
        ReportString.Append("<td>&nbsp;</td>");
        ReportString.Append("<td>&nbsp;</td>");
        ReportString.Append("<td>&nbsp;</td>");
        ReportString.Append("<td>&nbsp;</td>");
        if (RateAvgWise == "1")
        {
            ReportString.Append("<td>&nbsp;</td>");
            ReportString.Append("<td>&nbsp;</td>");
        }
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GtotOrdQty == 0 ? "" : GtotOrdQty.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GtotCUTQty == 0 ? "" : GtotCUTQty.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GtotDispatchQty == 0 ? "" : GtotDispatchQty.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotSemiToday == 0 ? "" : GTotSemiToday.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotSemiTotal == 0 ? "" : GTotSemiTotal.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotStitchingOff == 0 ? "" : GTotStitchingOff.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotStitchingBalRec == 0 ? "" : GTotStitchingBalRec.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotCompIssue == 0 ? "" : GTotCompIssue.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotCompRec == 0 ? "" : GTotCompRec.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotCompMachineDisp == 0 ? "" : GTotCompMachineDisp.ToString()) + "</td>");

        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotCompBalRec == 0 ? "" : GTotCompBalRec.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotHandIssue == 0 ? "" : GTotHandIssue.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotHandRec == 0 ? "" : GTotHandRec.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotHandEmbDisp == 0 ? "" : GTotHandEmbDisp.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotHandBalRec == 0 ? "" : GTotHandBalRec.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotWashToday == 0 ? "" : GTotWashToday.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotWashTotal == 0 ? "" : GTotWashTotal.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotWashBal == 0 ? "" : GTotWashBal.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotFinToday == 0 ? "" : GTotFinToday.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotFinTotal == 0 ? "" : GTotFinTotal.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotFinBal == 0 ? "" : GTotFinBal.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotPackToday == 0 ? "" : GTotPackToday.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotPackTotal == 0 ? "" : GTotPackTotal.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotPackBal == 0 ? "" : GTotPackBal.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotShippedQty == 0 ? "" : GTotShippedQty.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotUnShippedQty == 0 ? "" : GTotUnShippedQty.ToString()) + "</td>");
        ReportString.Append("</tr>");

        ReportString.Append("</tbody>");
        ReportString.Append("</table>");

        return ReportString.ToString();
    }

    public static string CreateWIPReport_Summary(DataSet ds, string FromDate, string Todate, string shippedStatus, string PoWise, string RateAvgWise, string ProdReport)
    {
        DataTable dt = new DataTable();
        dt = ds.Tables[0];

        StringBuilder ReportString = new StringBuilder();

        ReportString.Append("<table  id='Tblheader' style='width: 100%;display:none'>");
        ReportString.Append("<tr>");
        ReportString.Append("<td colspan='16' style='text-align:center'><span  style='font-weight:bold;font-size:15px'>" +
            ds.Tables[1].Rows[0]["COMPANY"].ToString() + "</span> ");

        //+ " (" + ds.Tables[1].Rows[0]["City"].ToString() + ")
        ReportString.Append("<span style='font-weight:bold;font-size:12px'>" + ds.Tables[1].Rows[0]["PREMISES"].ToString() + "</span></td>");
        ReportString.Append("</tr>");
        ReportString.Append("<tr>");
        if (shippedStatus == "0")
            ReportString.Append("<td colspan='5' style='font-weight:bold;font-size:12px'>Production Report as on :-" + FromDate + "</td>");
        else
            ReportString.Append("<td colspan='5' style='font-weight:bold;font-size:12px'>Production Report  Between " + FromDate + "  and  " + Todate + "</td>");

        ReportString.Append("<td colspan='6' style='text-align:center'></td>");
        ReportString.Append("<td colspan='5' style='text-align:right'><span style='font-weight:bold;font-size:12px'>Group On:</span>");
        ReportString.Append("<span style='font-weight:bold;font-size:12px'>Style/Key_No/Colour/PO/Country</span></td>");
        ReportString.Append("</tr></table>");

        ReportString.Append("<table id='TblMain' border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='width: 100%;font: normal 11px Arial, Helvetica, sans-serif;'>");
        ReportString.Append("<thead>");
        ReportString.Append("<tr style='background-color: #c0c0c0; height: 25px;font-size:9px'>");
        ReportString.Append("<th rowspan='2' style='min-width:52px;max-width:55px;text-align:left;Padding-left:3px;'>Buyer</th>");
        ReportString.Append("<th rowspan='2' style='min-width:50px;max-width:55px;text-align:left;Padding-left:3px;'>Style No</th>");
        ReportString.Append("<th rowspan='2' style='min-width:40px;max-width:45px;text-align:left;Padding-left:3px;'>Del. Date</th>");
        ReportString.Append("<th rowspan='2' style='min-width:50px;max-width:52px;text-align:left;Padding-left:3px;'>Print/<br />Colour</th>");
        ReportString.Append("<th rowspan='2' style='min-width:26px;max-width:36px;text-align:right;Padding-right:3px;'>Order Qty</th>");
        ReportString.Append("<th rowspan='2' style='min-width:40px;max-width:40px;text-align:center;Padding-right:3px;'>Cutting</th>");
        //ReportString.Append("<th colspan='2' style='min-width:40px;max-width:40px;text-align:center;Padding-right:3px;'>Semi Stitch</th>");
        ReportString.Append("<th rowspan='2' style='min-width:40px;max-width:40px;text-align:center;Padding-right:3px;'>Stitching</th>");
        ReportString.Append("<th rowspan='2' style='min-width:26px;max-width:40px;text-align:right;Padding-right:3px;'>Sewing Dispatch</th>");
        //ReportString.Append("<th colspan='4' style='min-width:60px;max-width:40px;text-align:center;Padding-right:3px;'>Comp/Machine</th>");
        //ReportString.Append("<th colspan='4' style='min-width:60px;max-width:40px;text-align:center;Padding-right:3px;'>Hand Emb.</th>");
        ReportString.Append("<th rowspan='3' style='min-width:60px;max-width:40px;text-align:center;Padding-right:3px;'>Washing</th>");
        ReportString.Append("<th rowspan='3' style='min-width:60px;max-width:40px;text-align:center;Padding-right:3px;'>Finishing</th>");
        ReportString.Append("<th rowspan='3' style='min-width:60px;max-width:40px;text-align:center;Padding-right:3px;'>Packing</th>");
        ReportString.Append("<th colspan='2' style='min-width:40px;max-width:40px;text-align:center;Padding-right:3px;'>WIP From</th>");
        ReportString.Append("<th style='min-width:30px;max-width:30px;text-align:right;Padding-right:3px;'>Shipped</th>");
        ReportString.Append("<th style='min-width:30px;max-width:30px;text-align:left;Padding-left:3px;'>Un Ship.</th>");
        ReportString.Append("</tr>");
        ReportString.Append("<tr style='background-color: #c0c0c0; height: 25px;'>");
        //ReportString.Append("<th style='width: 20px;'>CUT</th>");
        //ReportString.Append("<th style='width: 20px;'>Dis-<br/>patch</th>");

        ////ReportString.Append("<th>Today</th>");
        ////ReportString.Append("<th>Total</th>");

        //ReportString.Append("<th>Off M/C</th>");
        //ReportString.Append("<th>Bal. Rec.</th>");

        ////ReportString.Append("<th>Issue</th>");
        ////ReportString.Append("<th>Rec.</th>");
        ////ReportString.Append("<th>Disp.</th>");
        ////ReportString.Append("<th>Bal. Rec.</th>");

        ////ReportString.Append("<th>Issue</th>");
        ////ReportString.Append("<th>Rec.</th>");
        ////ReportString.Append("<th>Disp.</th>");
        ////ReportString.Append("<th>Bal. Rec.</th>");

        //ReportString.Append("<th>Today</th>");
        //ReportString.Append("<th>Total</th>");
        //ReportString.Append("<th>Bal.to Wash</th>");
        //ReportString.Append("<th>Today</th>");
        //ReportString.Append("<th>Total</th>");
        //ReportString.Append("<th>Bal.to Finish</th>");
        //ReportString.Append(" <th>Today</th>");
        //ReportString.Append("<th>Total</th>");
        //ReportString.Append("<th>Bal.to Pack</th>");
        ReportString.Append("<th>O Qty</th>");
        ReportString.Append("<th>Sewing</th>");
        ReportString.Append("<th>&nbsp;</th>");
        ReportString.Append("<th>/Rem.</th>");
        ReportString.Append("</tr>");
        ReportString.Append("</thead>");
        ReportString.Append("<tbody>");

        var GroupStyle = "";
        int CountRow = 0;

        int totOrdQty = 0;
        int totCUTQty = 0;
        int totDispatchQty = 0;
        int TotSemiToday = 0;
        int TotSemiTotal = 0;
        int TotStitchingOff = 0;
        int TotStitchingBalRec = 0;

        int TotSewingDispatch = 0;
        int TotOQty_NU = 0;
        int TotSewing_NU = 0;

        int TotCompIssue = 0;
        int TotCompRec = 0;
        int TotCompBalRec = 0;

        int TotHandIssue = 0;
        int TotHandRec = 0;
        int TotHandBalRec = 0;

        int TotWashToday = 0;
        int TotWashTotal = 0;
        int TotWashBal = 0;

        int TotFinToday = 0;
        int TotFinTotal = 0;
        int TotFinBal = 0;

        int TotPackToday = 0;
        int TotPackTotal = 0;
        int TotPackBal = 0;

        int TotShippedQty = 0;
        int TotUnShippedQty = 0;
        int TotCompMachineDisp = 0;
        int TotHandEmbDisp = 0;
        ///
        int GtotOrdQty = 0;
        int GtotCUTQty = 0;
        int GtotDispatchQty = 0;
        int GTotSemiToday = 0;
        int GTotSemiTotal = 0;
        int GTotStitchingOff = 0;
        int GTotStitchingBalRec = 0;

        int GTotCompIssue = 0;
        int GTotCompRec = 0;
        int GTotCompBalRec = 0;

        int GTotHandIssue = 0;
        int GTotHandRec = 0;
        int GTotHandBalRec = 0;

        int GTotWashToday = 0;
        int GTotWashTotal = 0;
        int GTotWashBal = 0;

        int GTotFinToday = 0;
        int GTotFinTotal = 0;
        int GTotFinBal = 0;

        int GTotPackToday = 0;
        int GTotPackTotal = 0;
        int GTotPackBal = 0;

        int GTotShippedQty = 0;
        int GTotUnShippedQty = 0;
        int GTotCompMachineDisp = 0;
        int GTotHandEmbDisp = 0;

        int GTotSewingDispatch = 0;
        int GTotOQty_NU = 0;
        int GTotSewing_NU = 0;

        foreach (DataRow row in dt.Rows)
        {
            if (GroupStyle != row["STYLENO"].ToString() && CountRow != 0)
            {

                ReportString.Append("<tr style='background-color: #c0c0c0;border-bottom: solid 1px #000000;height: 25px;font-weight:bold'>");
                ReportString.Append("<td style='font-weight:bold;padding-left:2px;'>Style Total</td>");
                ReportString.Append("<td></td>");
                ReportString.Append("<td>&nbsp;</td>");
                ReportString.Append("<td>&nbsp;</td>");

                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (totOrdQty == 0 ? "" : totOrdQty.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (totCUTQty == 0 ? "" : totCUTQty.ToString()) + "</td>");
             //   ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (totDispatchQty == 0 ? "" : totDispatchQty.ToString()) + "</td>");

                //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotSemiToday == 0 ? "" : TotSemiToday.ToString()) + "</td>");
                //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotSemiTotal == 0 ? "" : TotSemiTotal.ToString()) + "</td>");

                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotStitchingOff == 0 ? "" : TotStitchingOff.ToString()) + "</td>");
             //   ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotStitchingBalRec == 0 ? "" : TotStitchingBalRec.ToString()) + "</td>");

                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotSewingDispatch == 0 ? "" : TotSewingDispatch.ToString()) + "</td>");

                //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotCompIssue == 0 ? "" : TotCompIssue.ToString()) + "</td>");
                //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotCompRec == 0 ? "" : TotCompRec.ToString()) + "</td>");
                //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotCompMachineDisp == 0 ? "" : TotCompMachineDisp.ToString()) + "</td>");//Disp
                //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotCompBalRec == 0 ? "" : TotCompBalRec.ToString()) + "</td>");

                //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotHandIssue == 0 ? "" : TotHandIssue.ToString()) + "</td>");
                //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotHandRec == 0 ? "" : TotHandRec.ToString()) + "</td>");
                //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotHandEmbDisp == 0 ? "" : TotHandEmbDisp.ToString()) + "</td>");//IssueDisp
                //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotHandBalRec == 0 ? "" : TotHandBalRec.ToString()) + "</td>");

                //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotWashToday == 0 ? "" : TotWashToday.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotWashTotal == 0 ? "" : TotWashTotal.ToString()) + "</td>");
                //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotWashBal == 0 ? "" : TotWashBal.ToString()) + "</td>");
             //   ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotFinToday == 0 ? "" : TotFinToday.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotFinTotal == 0 ? "" : TotFinTotal.ToString()) + "</td>");
              //  ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotFinBal == 0 ? "" : TotFinBal.ToString()) + "</td>");
              //  ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotPackToday == 0 ? "" : TotPackToday.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotPackTotal == 0 ? "" : TotPackTotal.ToString()) + "</td>");
               // ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotPackBal == 0 ? "" : TotPackBal.ToString()) + "</td>");

                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotOQty_NU == 0 ? "" : TotOQty_NU.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotSewing_NU == 0 ? "" : TotSewing_NU.ToString()) + "</td>");

                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotShippedQty == 0 ? "" : TotShippedQty.ToString()) + "</td>");
                ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotUnShippedQty == 0 ? "" : TotUnShippedQty.ToString()) + "</td>");
                ReportString.Append("</tr>");

                totOrdQty = 0; totCUTQty = 0; totDispatchQty = 0; TotSemiToday = 0; TotSemiTotal = 0; TotStitchingOff = 0;
                TotStitchingBalRec = 0; TotCompIssue = 0; TotCompRec = 0; TotCompBalRec = 0; TotHandIssue = 0;
                TotHandRec = 0; TotHandBalRec = 0; TotWashToday = 0; TotWashTotal = 0; TotWashBal = 0;
                TotFinToday = 0; TotFinTotal = 0; TotFinBal = 0; TotPackToday = 0; TotPackTotal = 0;
                TotPackBal = 0; TotShippedQty = 0; TotUnShippedQty = 0; TotCompMachineDisp = 0;
                TotSewingDispatch = 0; TotOQty_NU = 0; TotSewing_NU = 0;
            }
            GroupStyle = row["STYLENO"].ToString();
            CountRow += 1;

            totOrdQty += int.Parse(row["BOOrdQty"].ToString());
            totCUTQty += int.Parse(row["Cut"].ToString());
            totDispatchQty += int.Parse(row["Dispatch"].ToString());
            TotSemiToday += int.Parse(row["TodaySemiStitch"].ToString());
            TotSemiTotal += int.Parse(row["TotalSemiStitch"].ToString());
            TotStitchingOff += int.Parse(row["OffMC"].ToString());
            TotStitchingBalRec += int.Parse(row["BalRec"].ToString());
            TotCompIssue += int.Parse(row["CompMachineIssue"].ToString());
            TotCompRec += int.Parse(row["CompMachineRec"].ToString());
            TotCompBalRec += int.Parse(row["CompMachineBal"].ToString());
            TotHandIssue += int.Parse(row["HandEmbIssue"].ToString());
            TotHandRec += int.Parse(row["HandEmbRec"].ToString());
            TotHandBalRec += int.Parse(row["HandEmbBal"].ToString());
            TotWashToday += int.Parse(row["TodayRecWashQty"].ToString());
            TotWashTotal += int.Parse(row["TotalRecWashQty"].ToString());
            TotWashBal += int.Parse(row["WashBal"].ToString());
            TotFinToday += int.Parse(row["TodayRecFinQty"].ToString());
            TotFinTotal += int.Parse(row["TotalRecFinQty"].ToString());
            TotFinBal += int.Parse(row["FinBal"].ToString());
            TotPackToday += int.Parse(row["TodayRecPackQty"].ToString());
            TotPackTotal += int.Parse(row["TotalRecPackQty"].ToString());
            TotPackBal += int.Parse(row["PackBal"].ToString());
            TotShippedQty += int.Parse(row["Shipped_Quantity"].ToString());
            TotUnShippedQty += int.Parse(row["UnshippedQty"].ToString());
            TotCompMachineDisp += int.Parse(row["CompMachineDisp"].ToString());
            TotHandEmbDisp += int.Parse(row["HandEmbDisp"].ToString());

            TotSewingDispatch += int.Parse(row["SewingDispatchQty"].ToString());
            TotOQty_NU += int.Parse(row["OBal"].ToString());
            TotSewing_NU += int.Parse(row["FinBal"].ToString());

            GtotOrdQty += int.Parse(row["BOOrdQty"].ToString());
            GtotCUTQty += int.Parse(row["Cut"].ToString());
            GtotDispatchQty += int.Parse(row["Dispatch"].ToString());
            GTotSemiToday += int.Parse(row["TodaySemiStitch"].ToString());
            GTotSemiTotal += int.Parse(row["TotalSemiStitch"].ToString());
            GTotStitchingOff += int.Parse(row["OffMC"].ToString());
            GTotStitchingBalRec += int.Parse(row["BalRec"].ToString());
            GTotCompIssue += int.Parse(row["CompMachineIssue"].ToString());
            GTotCompRec += int.Parse(row["CompMachineRec"].ToString());
            GTotCompBalRec += int.Parse(row["CompMachineBal"].ToString());
            GTotHandIssue += int.Parse(row["HandEmbIssue"].ToString());
            GTotHandRec += int.Parse(row["HandEmbRec"].ToString());
            GTotHandBalRec += int.Parse(row["HandEmbBal"].ToString());
            GTotWashToday += int.Parse(row["TodayRecWashQty"].ToString());
            GTotWashTotal += int.Parse(row["TotalRecWashQty"].ToString());
            GTotWashBal += int.Parse(row["WashBal"].ToString());
            GTotFinToday += int.Parse(row["TodayRecFinQty"].ToString());
            GTotFinTotal += int.Parse(row["TotalRecFinQty"].ToString());
            GTotFinBal += int.Parse(row["FinBal"].ToString());
            GTotPackToday += int.Parse(row["TodayRecPackQty"].ToString());
            GTotPackTotal += int.Parse(row["TotalRecPackQty"].ToString());
            GTotPackBal += int.Parse(row["PackBal"].ToString());
            GTotShippedQty += int.Parse(row["Shipped_Quantity"].ToString());
            GTotUnShippedQty += int.Parse(row["UnshippedQty"].ToString());
            GTotCompMachineDisp += int.Parse(row["CompMachineDisp"].ToString());
            GTotHandEmbDisp += int.Parse(row["HandEmbDisp"].ToString());

            GTotSewingDispatch += int.Parse(row["SewingDispatchQty"].ToString());
            GTotOQty_NU += int.Parse(row["OBal"].ToString());
            GTotSewing_NU += int.Parse(row["FinBal"].ToString());

            string Department = "";


            ReportString.Append("<tr>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;min-width:52px;max-width:55px;'>" + row["Buyer"].ToString() + "</td>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;min-width:50px;max-width:55px;'>" + row["STYLENO"].ToString() + "<br/><br/>" + row["Key_number"].ToString() + "</td>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;min-width:40px;max-width:45px;'>" + row["FIRST_DELIVERY_DATE"].ToString() + "</td>");
            ReportString.Append("<td style='text-align:left;padding-left:2px;min-width:50px;max-width:52px;'>" + row["Print"].ToString() + "<br/> " + row["Colour"].ToString() + "</td>");

            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 26px;'>" + (row["BOOrdQty"].ToString() == "0" ? "" : row["BOOrdQty"].ToString()) + "</td>");

            Department = "CUTTING";
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            ReportString.Append(" " + (row["Cut"].ToString() == "0" ? "" : row["Cut"].ToString()) + "</a></td>");

            //Department = "DISPATCH";
            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 26px;'>");
            //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            //ReportString.Append(" " + (row["Dispatch"].ToString() == "0" ? "" : row["Dispatch"].ToString()) + "</a></td>");

          //  ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["Dispatch"].ToString() == "0" ? "" : row["Dispatch"].ToString()) + "</td>");

            //Department = "SEMISTITCH";
            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 26px;'>");
            //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            //ReportString.Append(" " + (row["TodaySemiStitch"].ToString() == "0" ? "" : row["TodaySemiStitch"].ToString()) + "</a></td>");

            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["TodaySemiStitch"].ToString() == "0" ? "" : row["TodaySemiStitch"].ToString()) + "</td>");

            //Department = "SEMISTITCH";
            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            //ReportString.Append(" " + (row["TotalSemiStitch"].ToString() == "0" ? "" : row["TotalSemiStitch"].ToString()) + "</a></td>");


            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 21px;'>" + (row["TotalSemiStitch"].ToString() == "0" ? "" : row["TotalSemiStitch"].ToString()) + "</td>");


            Department = "SEWING";
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            ReportString.Append(" " + (row["OffMC"].ToString() == "0" ? "" : row["OffMC"].ToString()) + "</a></td>");

            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 23px;'>" + (row["OffMC"].ToString() == "0" ? "" : row["OffMC"].ToString()) + "</td>");
            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["BalRec"].ToString() == "0" ? "" : row["BalRec"].ToString()) + "</td>");

            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["SewingDispatchQty"].ToString() == "0" ? "" : row["SewingDispatchQty"].ToString()) + "</td>");

            //Department = "EMBROIDERY (MACHINE)";
            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            //ReportString.Append(" " + (row["CompMachineIssue"].ToString() == "0" ? "" : row["CompMachineIssue"].ToString()) + "</a></td>");



            ////ReportString.Append("<td style='text-align:right;padding-right:5px;width: 24px;'>" + (row["CompMachineIssue"].ToString() == "0" ? "" : row["CompMachineIssue"].ToString()) + "</td>");
            //Department = "EMBROIDERY (MACHINE)";
            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            //ReportString.Append(" " + (row["CompMachineRec"].ToString() == "0" ? "" : row["CompMachineRec"].ToString()) + "</a></td>");

            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["CompMachineDisp"].ToString() == "0" ? "" : row["CompMachineDisp"].ToString()) + "</td>");

            ////ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["CompMachineRec"].ToString() == "0" ? "" : row["CompMachineRec"].ToString()) + "</td>");

            //Department = "EMBROIDERY (MACHINE)";
            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            //ReportString.Append(" " + (row["CompMachineBal"].ToString() == "0" ? "" : row["CompMachineBal"].ToString()) + "</a></td>");


            ////ReportString.Append("<td style='text-align:right;padding-right:5px;width: 27px;'>" + (row["CompMachineBal"].ToString() == "0" ? "" : row["CompMachineBal"].ToString()) + "</td>");
            ////Department = "HandEmbIssue";
            ////ReportString.Append("<td style='text-align:right;padding-right:5px;width: 26px;'>");
            ////ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            ////ReportString.Append(" " + (row["HandEmbIssue"].ToString() == "0" ? "" : row["HandEmbIssue"].ToString()) + "</a></td>");


            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["HandEmbIssue"].ToString() == "0" ? "" : row["HandEmbIssue"].ToString()) + "</td>");

            ////Department = "HandEmbRec";
            ////ReportString.Append("<td style='text-align:right;padding-right:5px;width: 26px;'>");
            ////ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            ////ReportString.Append(" " + (row["HandEmbRec"].ToString() == "0" ? "" : row["HandEmbRec"].ToString()) + "</a></td>");

            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["HandEmbRec"].ToString() == "0" ? "" : row["HandEmbRec"].ToString()) + "</td>");

            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["HandEmbDisp"].ToString() == "0" ? "" : row["HandEmbDisp"].ToString()) + "</td>");
            ////Department = "HandEmbBal";
            ////ReportString.Append("<td style='text-align:right;padding-right:5px;width: 26px;'>");
            ////ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            ////ReportString.Append(" " + (row["HandEmbBal"].ToString() == "0" ? "" : row["HandEmbBal"].ToString()) + "</a></td>");

            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["HandEmbBal"].ToString() == "0" ? "" : row["HandEmbBal"].ToString()) + "</td>");


            Department = "WASHING";
            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            //ReportString.Append(" " + (row["TodayRecWashQty"].ToString() == "0" ? "" : row["TodayRecWashQty"].ToString()) + "</a></td>");

            //  ReportString.Append("<td style='text-align:right;padding-right:5px;width: 21px;'>" + (row["TodayRecWashQty"].ToString() == "0" ? "" : row["TodayRecWashQty"].ToString()) + "</td>");
            Department = "WASHING";
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            ReportString.Append(" " + (row["TotalRecWashQty"].ToString() == "0" ? "" : row["TotalRecWashQty"].ToString()) + "</a></td>");

            //  ReportString.Append("<td style='text-align:right;padding-right:5px;width: 36px;'>" + (row["TotalRecWashQty"].ToString() == "0" ? "" : row["TotalRecWashQty"].ToString()) + "</td>");
            //Department = "WashBal";
            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 26px;'>");
            //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            //ReportString.Append(" " + (row["WashBal"].ToString() == "0" ? "" : row["WashBal"].ToString()) + "</a></td>");
          //  ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["WashBal"].ToString() == "0" ? "" : row["WashBal"].ToString()) + "</td>");


            Department = "FINISHING";
            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            //ReportString.Append(" " + (row["TodayRecFinQty"].ToString() == "0" ? "" : row["TodayRecFinQty"].ToString()) + "</a></td>");

            //  ReportString.Append("<td style='text-align:right;padding-right:5px;width: 21px;'>" + (row["TodayRecFinQty"].ToString() == "0" ? "" : row["TodayRecFinQty"].ToString()) + "</td>");

            Department = "FINISHING";
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            ReportString.Append(" " + (row["TotalRecFinQty"].ToString() == "0" ? "" : row["TotalRecFinQty"].ToString()) + "</a></td>");

            //  ReportString.Append("<td style='text-align:right;padding-right:5px;width: 40px;'>" + (row["TotalRecFinQty"].ToString() == "0" ? "" : row["TotalRecFinQty"].ToString()) + "</td>");

            //Department = "FinBal";
            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 26px;'>");
            //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            //ReportString.Append(" " + (row["FinBal"].ToString() == "0" ? "" : row["FinBal"].ToString()) + "</a></td>");

         //   ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["FinBal"].ToString() == "0" ? "" : row["FinBal"].ToString()) + "</td>");

            Department = "PACKING";
            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            //ReportString.Append(" " + (row["TodayRecPackQty"].ToString() == "0" ? "" : row["TodayRecPackQty"].ToString()) + "</a></td>");

            // ReportString.Append("<td style='text-align:right;padding-right:5px;width: 21px;'>" + (row["TodayRecPackQty"].ToString() == "0" ? "" : row["TodayRecPackQty"].ToString()) + "</td>");
            Department = "PACKING";
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
            ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            ReportString.Append(" " + (row["TotalRecPackQty"].ToString() == "0" ? "" : row["TotalRecPackQty"].ToString()) + "</a></td>");

            //  ReportString.Append("<td style='text-align:right;padding-right:5px;width: 32px;'>" + (row["TotalRecPackQty"].ToString() == "0" ? "" : row["TotalRecPackQty"].ToString()) + "</td>");
            // Department = "PackBal";
            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 26px;'>");
            //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
            //ReportString.Append(" " + (row["PackBal"].ToString() == "0" ? "" : row["PackBal"].ToString()) + "</a></td>");

           // ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["PackBal"].ToString() == "0" ? "" : row["PackBal"].ToString()) + "</td>");

            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["OBal"].ToString() == "0" ? "" : row["OBal"].ToString()) + "</td>");
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>" + (row["FinBal"].ToString() == "0" ? "" : row["FinBal"].ToString()) + "</td>");

            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 30px;'>" + (row["Shipped_Quantity"].ToString() == "0" ? "" : row["Shipped_Quantity"].ToString()) + "</td>");
            ReportString.Append("<td style='text-align:right;padding-right:5px;width: 30px;'>" + (row["UnshippedQty"].ToString() == "0" ? "" : row["UnshippedQty"].ToString()) + "</td>");
            ReportString.Append("</tr>");
        }

        ReportString.Append("<tr style='background-color: #c0c0c0;border-bottom: solid 1px #000000;height: 25px;font-weight:bold'>");
        ReportString.Append("<td style='font-weight:bold'>Style Total</td>");
        ReportString.Append("<td></td>");
        ReportString.Append("<td>&nbsp;</td>");
        ReportString.Append("<td>&nbsp;</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (totOrdQty == 0 ? "" : totOrdQty.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (totCUTQty == 0 ? "" : totCUTQty.ToString()) + "</td>");
      //  ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (totDispatchQty == 0 ? "" : totDispatchQty.ToString()) + "</td>");

        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotSemiToday == 0 ? "" : TotSemiToday.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotSemiTotal == 0 ? "" : TotSemiTotal.ToString()) + "</td>");

        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotStitchingOff == 0 ? "" : TotStitchingOff.ToString()) + "</td>");
    //    ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotStitchingBalRec == 0 ? "" : TotStitchingBalRec.ToString()) + "</td>");

        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotSewingDispatch == 0 ? "" : TotSewingDispatch.ToString()) + "</td>");

        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotCompIssue == 0 ? "" : TotCompIssue.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotCompRec == 0 ? "" : TotCompRec.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotCompMachineDisp == 0 ? "" : TotCompMachineDisp.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotCompBalRec == 0 ? "" : TotCompBalRec.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotHandIssue == 0 ? "" : TotHandIssue.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotHandRec == 0 ? "" : TotHandRec.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotHandEmbDisp == 0 ? "" : TotHandEmbDisp.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotHandBalRec == 0 ? "" : TotHandBalRec.ToString()) + "</td>");

       // ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotWashToday == 0 ? "" : TotWashToday.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotWashTotal == 0 ? "" : TotWashTotal.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotWashBal == 0 ? "" : TotWashBal.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotFinToday == 0 ? "" : TotFinToday.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotFinTotal == 0 ? "" : TotFinTotal.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotFinBal == 0 ? "" : TotFinBal.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotPackToday == 0 ? "" : TotPackToday.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotPackTotal == 0 ? "" : TotPackTotal.ToString()) + "</td>");
        ///ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotPackBal == 0 ? "" : TotPackBal.ToString()) + "</td>");

        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotOQty_NU == 0 ? "" : TotOQty_NU.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotSewing_NU == 0 ? "" : TotSewing_NU.ToString()) + "</td>");

        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotShippedQty == 0 ? "" : TotShippedQty.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (TotUnShippedQty == 0 ? "" : TotUnShippedQty.ToString()) + "</td>");
        ReportString.Append("</tr>");

        ReportString.Append("<tr style='background-color: #c0c0c0;border-bottom: solid 1px #000000;height: 25px;font-weight:bold'>");
        ReportString.Append("<td style='font-weight:bold'>Grand Total</td>");
        ReportString.Append("<td></td>");
        ReportString.Append("<td>&nbsp;</td>");
        ReportString.Append("<td>&nbsp;</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GtotOrdQty == 0 ? "" : GtotOrdQty.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GtotCUTQty == 0 ? "" : GtotCUTQty.ToString()) + "</td>");
       // ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GtotDispatchQty == 0 ? "" : GtotDispatchQty.ToString()) + "</td>");

        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotSemiToday == 0 ? "" : GTotSemiToday.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotSemiTotal == 0 ? "" : GTotSemiTotal.ToString()) + "</td>");

        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotStitchingOff == 0 ? "" : GTotStitchingOff.ToString()) + "</td>");
       // ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotStitchingBalRec == 0 ? "" : GTotStitchingBalRec.ToString()) + "</td>");

        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotSewingDispatch == 0 ? "" : GTotSewingDispatch.ToString()) + "</td>");

        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotCompIssue == 0 ? "" : GTotCompIssue.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotCompRec == 0 ? "" : GTotCompRec.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotCompMachineDisp == 0 ? "" : GTotCompMachineDisp.ToString()) + "</td>");

        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotCompBalRec == 0 ? "" : GTotCompBalRec.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotHandIssue == 0 ? "" : GTotHandIssue.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotHandRec == 0 ? "" : GTotHandRec.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotHandEmbDisp == 0 ? "" : GTotHandEmbDisp.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotHandBalRec == 0 ? "" : GTotHandBalRec.ToString()) + "</td>");

    //    ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotWashToday == 0 ? "" : GTotWashToday.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotWashTotal == 0 ? "" : GTotWashTotal.ToString()) + "</td>");
      //  ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotWashBal == 0 ? "" : GTotWashBal.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotFinToday == 0 ? "" : GTotFinToday.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotFinTotal == 0 ? "" : GTotFinTotal.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotFinBal == 0 ? "" : GTotFinBal.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotPackToday == 0 ? "" : GTotPackToday.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotPackTotal == 0 ? "" : GTotPackTotal.ToString()) + "</td>");
        //ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotPackBal == 0 ? "" : GTotPackBal.ToString()) + "</td>");

        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotOQty_NU == 0 ? "" : GTotOQty_NU.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotSewing_NU == 0 ? "" : GTotSewing_NU.ToString()) + "</td>");

        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotShippedQty == 0 ? "" : GTotShippedQty.ToString()) + "</td>");
        ReportString.Append("<td style='text-align:right;padding-right:5px;'>" + (GTotUnShippedQty == 0 ? "" : GTotUnShippedQty.ToString()) + "</td>");
        ReportString.Append("</tr>");

        ReportString.Append("</tbody>");
        ReportString.Append("</table>");

        return ReportString.ToString();
    }

}