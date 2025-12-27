using DataAccess;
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

public partial class Production_Report_OrderClosingReport : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string Compcode = string.Empty;
            string UserGroupPremises = string.Empty;
            string UserProfile = string.Empty;
            string LoginName = string.Empty;
            string Factory = string.Empty;
            Compcode = Session["CookieConnection"].ToString();
            UserGroupPremises = Session["UserGroupPremises"].ToString().Replace("'", "");
            UserProfile = Session["UserProfile"].ToString().ToUpper();
            LoginName = Session["LoginName"].ToString();
            Factory = Session["PrmisesID"].ToString();

            int Audit = 0;
            GGWebService ggService = new GGWebService();
            DataTable dtt = ggService.GetPermissions("ORDERCLOSINGREPORT", LoginName);
            DataView AUDITPermission = new DataView();
            AUDITPermission = dtt.DefaultView;
            AUDITPermission.RowFilter = "PermissionName = 'AUDIT' ";
            if (AUDITPermission.Count > 0)
            {
                Audit = 1;
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','" + UserGroupPremises + "','" + UserProfile + "','" + LoginName + "','" + Factory + "','" + Audit + "');", true);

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
        strget = "select id,PREMISES , CompCode from PREMISES where Work_Prod = 'Y' Or id = 59  order by 2 -- SHOWINLOGIN ='1'   Or id = 59   order by [select] desc";
        dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];

        //PremisesNameDet user = new PremisesNameDet();
        //user.Id = "0";
        //user.PREMISES = "Select All / None";
        //user.Compcode = "";

        // details.Add(user);
        foreach (DataRow dtrow in dtPremises.Rows)
        {
            PremisesNameDet user = new PremisesNameDet();
            if (dtrow["PREMISES"].ToString() != "RC-17/22")
            {
                user.Id = dtrow["id"].ToString();
                user.PREMISES = dtrow["PREMISES"].ToString();
                user.Compcode = dtrow["CompCode"].ToString();
                details.Add(user);
            }
            else
            {
                user.Id = dtrow["id"].ToString();
                user.PREMISES = "RC-17/22 (2nd Floor)";
                user.Compcode = "RC-17/22 (2nd Floor)";
                details.Add(user);

                user = new PremisesNameDet();
                user.Id = dtrow["id"].ToString();
                user.PREMISES = "RC-17/22 (1st Floor)";
                user.Compcode = "RC-17/22 (1st Floor)";
                details.Add(user);
            }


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
        , string DateTo, string DateFilter, string ShippedStatus, string Compcode, string Login, string ProdPremises)
    {

        DataTable dtPremises = new DataTable();
        List<BuyerMerchantDet> details = new List<BuyerMerchantDet>();
        DataTable dtBuyer = new DataTable();

        // if (UserProfile.ToUpper() == "ADMIN")
        //{
        SqlParameter[] paramsToStore = new SqlParameter[7];
        paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
        paramsToStore[0].Value = Convert.ToInt32(BuyerMer);
        paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
        paramsToStore[1].Size = 500;
        paramsToStore[1].Value = "";
        paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
        if (DateFrom != "")
            paramsToStore[2].Value = DateFrom;
        else
            paramsToStore[2].Value = null;

        paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
        paramsToStore[3].Value = DateTo;
        paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
        paramsToStore[4].Value = Convert.ToInt32(DateFilter);
        paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
        paramsToStore[5].Value = Convert.ToInt32(ShippedStatus);
        paramsToStore[6] = new SqlParameter("@ProdPremises", SqlDbType.NVarChar);
        paramsToStore[6].Value = ProdPremises.Contains("RC-17/22") ? (ProdPremises + ",RC-17/22") : ProdPremises;

        dtBuyer = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectBuyerMarchant_ForWeb", paramsToStore).Tables[0];
        // }
        // else
        //  {
        //      dtBuyer = GetBuyerwiseDtls_DropDown(Compcode, Login, DateFrom, DateTo, ShippedStatus, BuyerMer, DateFilter);
        //  }
        if (BuyerMer == "1")
            dtBuyer.Columns["Marchant"].ColumnName = "Buyer";

        foreach (DataRow dtrow in dtBuyer.Rows)
        {

            BuyerMerchantDet user = new BuyerMerchantDet();
            user.Id = dtrow["id"].ToString();
            user.Buyer = dtrow["Buyer"].ToString();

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

        SqlParameter[] paramsToStore = new SqlParameter[8];

        paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
        paramsToStore[0].Value = Convert.ToInt32(SelBuyerMerch);
        paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
        paramsToStore[1].Size = 500;
        paramsToStore[1].Value = "";
        paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
        if (SelDates != "")
            paramsToStore[2].Value = Convert.ToDateTime(FromDate);
        else
            paramsToStore[2].Value = null;
        paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
        paramsToStore[3].Value = Convert.ToDateTime(ToDate); ;
        paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
        paramsToStore[4].Value = Convert.ToInt32(SelDates);
        paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
        paramsToStore[5].Value = Convert.ToInt32(ShippedStatus);
        paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);
        paramsToStore[6].Size = 1000;
        paramsToStore[6].Value = AllBuyer;

        paramsToStore[7] = new SqlParameter("@ProdPremises", SqlDbType.NVarChar);
        paramsToStore[7].Value = ProdPremises.Contains("RC-17/22") ? (ProdPremises + ",RC-17/22") : ProdPremises;;

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectBrandForBuyerWise_ForWeb", paramsToStore).Tables[0];


        foreach (DataRow dtrow in dt.Rows)
        {

            BrandNameDet user = new BrandNameDet();
            user.Id = dtrow["id"].ToString();
            user.Brand = dtrow["Brand"].ToString();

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

        SqlParameter[] paramsToStore = new SqlParameter[9];

        paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
        paramsToStore[0].Value = Convert.ToInt32(SelBuyerMerch);
        paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
        paramsToStore[1].Size = 500;
        paramsToStore[1].Value = "";
        paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
        if (SelDates != "")
            paramsToStore[2].Value = FromDate;
        else
            paramsToStore[2].Value = null;
        paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
        paramsToStore[3].Value = ToDate;
        paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
        paramsToStore[4].Value = Convert.ToInt32(SelDates);
        paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
        paramsToStore[5].Value = Convert.ToInt32(ShippedStatus);
        paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);
        paramsToStore[6].Size = 1000;
        paramsToStore[6].Value = AllBuyer;
        paramsToStore[7] = new SqlParameter("@BrandID", SqlDbType.Int);
        paramsToStore[7].Value = Convert.ToInt32(Brand);

        paramsToStore[8] = new SqlParameter("@ProdPremises", SqlDbType.NVarChar);
        paramsToStore[8].Value = ProdPremises.Contains("RC-17/22") ? (ProdPremises + ",RC-17/22") : ProdPremises;;

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectStyleForBuyerWise_ForWeb", paramsToStore).Tables[0];


        foreach (DataRow dtrow in dt.Rows)
        {

            StyleNameDet user = new StyleNameDet();
            user.Id = dtrow["id"].ToString();
            user.STYLENO = dtrow["STYLENO"].ToString();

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

    static string getStartDate(string FromDate)
    {
        string str = "	Declare @StartFDate datetime = '01-01-1990' ";
        str += "   if exists(Select * from Reports_Control where Report_Type ='Invoice Bill Passing' and Active = 1) ";
        str += "   begin ";
        str += "       Select @StartFDate=FromDate from Reports_Control where Report_Type ='Invoice Bill Passing' and Active = 1	  ";
        str += "   end";
        str += "   Select convert(varchar,case when @StartFDate > '" + FromDate + "' then @StartFDate else '" + FromDate + "' end ,106) ";
        FromDate = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return FromDate;
    }

    #region Bind Key Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static KeyNumberNameDet[] BindKeyNumber(string Compcode, string LoginName, string FromDate, string ToDate, string ShippedStatus, string SelBuyerMerch
        , string SelDates, string AllSelPremises, string AllBuyer, string Brand, string style, string ProdPremises)
    {

        FromDate = getStartDate(FromDate);

        List<KeyNumberNameDet> details = new List<KeyNumberNameDet>();

        SqlParameter[] paramsToStore = new SqlParameter[10];

        paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
        paramsToStore[0].Value = Convert.ToInt32(SelBuyerMerch);
        paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
        paramsToStore[1].Size = 500;
        paramsToStore[1].Value = "";
        paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
        if (FromDate != "")
            paramsToStore[2].Value = FromDate;
        else
            paramsToStore[2].Value = null;
        paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
        paramsToStore[3].Value = ToDate;
        paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
        paramsToStore[4].Value = 0;
        paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
        paramsToStore[5].Value = Convert.ToInt32(ShippedStatus);
        paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);
        paramsToStore[6].Size = 1000;
        paramsToStore[6].Value = AllBuyer;
        paramsToStore[7] = new SqlParameter("@BrandID", SqlDbType.Int);
        paramsToStore[7].Value = Convert.ToInt32(Brand);

        paramsToStore[8] = new SqlParameter("@StyleID", SqlDbType.VarChar);
        paramsToStore[8].Value = style;

        paramsToStore[9] = new SqlParameter("@ProdPremises", SqlDbType.NVarChar);
        paramsToStore[9].Value = ProdPremises.Contains("RC-17/22") ? (ProdPremises + ",RC-17/22") : ProdPremises;;

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectKey_NumberForBuyerWise", paramsToStore).Tables[0];


        foreach (DataRow dtrow in dt.Rows)
        {

            KeyNumberNameDet user = new KeyNumberNameDet();
            user.Key_Number = dtrow["Keyno_Orderdate"].ToString();
            user.IdKey_Number = dtrow["Key_Number"].ToString();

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
    #region Report Binding
    public static string BindReportSummary(string KeyNumber, string ProdPremises, string FromDate, string Todate, string segment, string valueType, string SurPlus)
    {

        StringBuilder ReportString = new StringBuilder();
        string str = "";
        int OrderQty = 0, CutQty = 0, CutDiff = 0, SewQty = 0, FinQty = 0, ShippedQty = 0, ShipDiff = 0, SurplusQty = 0, Fresh_First = 0, Fresh_Second = 0
        , Reject = 0, PCS_Reject = 0, Top_Sample = 0, Others = 0, Short = 0, PackQty = 0;
        str = "Sp_OrderclosingReport '" + KeyNumber + "', '" + ProdPremises + "','" + segment + "',0,'" + SurPlus + "','" + valueType + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        ReportString.Append(" <table id='MainTable' width='1250px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 10.2px Tahoma; border-collapse: collapse;'>");
        ReportString.Append(" <thead>");
        ReportString.Append(" <tr>");
        ReportString.Append(" <th align='center'  style='border: 2px solid ;font-size: 14px;' colspan=28>  <b style=''>");
        ReportString.Append(" Order Closing Report (Style Wise) </b> <b> From </b> " + FromDate + " <b>To</b> " + Todate + "");
        ReportString.Append(" </th>");

        ReportString.Append(" </tr>");
        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border: 2px solid grey'>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;width:20px' rowspan=2>Sr. No.</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' rowspan=2>Premises </th>");
        
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' rowspan=2>Buyer</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' rowspan=2>Style No</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' rowspan=2>Key Number</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' rowspan=2>Final Shipped Date</th>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' rowspan=2>Order Qty</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' rowspan=2>Description</th>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' rowspan=2>Cutting Qty</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;min-width:85px' Colspan=2>Short/Excs cut</th>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' rowspan=2>Sewed Qty</th>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' rowspan=2>Finished Qty</th>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' rowspan=2>Packing <br/>Qty</th>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' rowspan=2>Shipped Qty</th>");
        ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;min-width:90px' Colspan=2>Short/Excs Ship</th>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' rowspan=2>Order To<br/> Ship %</th>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' rowspan=2>Cut To<br/> Ship %</th>");

        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' rowspan=2>Surplus Qty</th>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' Colspan=7>Physical Surplus Qty</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' rowspan=2>Remark</th>");
        
        ReportString.Append(" </tr>");

        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;'>Qty</th>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;'>%</th>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;'>Qty</th>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;'>%</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>Fresh (First)</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>Fresh (Second)</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>Reject</td>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>P/C Reject</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>Top / Sample</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>Other</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>Short</th>");

        ReportString.Append(" </tr> </thead> <tbody>");



        if (dt.Rows.Count > 0)
        {
            int count = 1;
            foreach (DataRow row in dt.Rows)
            {
                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='left' valign='top' >" + count++ + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left;white-space: nowrap' >" + row["Premises"].ToString() + "</td>");
                
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Buyer"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >");
                ReportString.Append("<a href='javascript:void(0);'  onclick='OpenStylePopUp(\"" + row["Key_number"] + "\",\"" + row["BuyerId"] + "\",\"" + row["STYLENO"] + "\",\"" + row["DESCRIPTION"] + "\");'>");
                ReportString.Append(" " + row["STYLENO"].ToString() + "</a></td>");

                //  ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["STYLENO"].ToString() + "</td>");

                //   ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["SEGMENTS"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Key_Number"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left;white-space: nowrap' >" + row["Final_Ship_Date"].ToString() + "</td>");

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["OrderQty"].ToString() + "</td>");
                if (row["OrderQty"].ToString() != "")
                    OrderQty += int.Parse(row["OrderQty"].ToString());
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["DESCRIPTION"].ToString() + "</td>");

                //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
                //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
                //ReportString.Append(" " + (row["OffMC"].ToString() == "0" ? "" : row["OffMC"].ToString()) + "</a></td>");

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >");
                ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["BuyerId"] + "\",\"CUTTING\",\"" + row["DESCRIPTION"] + "\");'>");
                ReportString.Append(" " + row["CutQty"].ToString() + "</a></td>");

                if (row["CutQty"].ToString() != "")
                    CutQty += int.Parse(row["CutQty"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["CutDiff"].ToString() + "</td>");
                if (row["CutDiff"].ToString() != "")
                    CutDiff += int.Parse(row["CutDiff"].ToString());

                ReportString.Append(" <td  valign='top' style='text-align:right' >" + row["CutDiffPer"].ToString() + "</td>");

                ReportString.Append(" <td valign='top' style='text-align:right' >");
                ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["BuyerId"] + "\",\"SEWING\",\"" + row["DESCRIPTION"] + "\");'>");
                ReportString.Append(" " + row["SewQty"].ToString() + "</a></td>");

                //  ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["SewQty"].ToString() + "</td>");
                if (row["SewQty"].ToString() != "")
                    SewQty += int.Parse(row["SewQty"].ToString());

                ReportString.Append(" <td valign='top' style='text-align:right' >");
                ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["BuyerId"] + "\",\"FINISHING\",\"" + row["DESCRIPTION"] + "\");'>");
                ReportString.Append(" " + row["FinQty"].ToString() + "</a></td>");

                // ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["FinQty"].ToString() + "</td>");
                if (row["FinQty"].ToString() != "")
                    FinQty += int.Parse(row["FinQty"].ToString());

                ReportString.Append(" <td valign='top' style='text-align:right' >");
                ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["BuyerId"] + "\",\"PACKING\",\"" + row["DESCRIPTION"] + "\");'>");
                ReportString.Append(" " + row["PackQty"].ToString() + "</a></td>");

                //  ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["PackQty"].ToString() + "</td>");
                if (row["PackQty"].ToString() != "")
                    PackQty += int.Parse(row["PackQty"].ToString());



                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["ShippedQty"].ToString() + "</td>");
                if (row["ShippedQty"].ToString() != "")
                    ShippedQty += int.Parse(row["ShippedQty"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["ShipDiff"].ToString() + "</td>");
                if (row["ShipDiff"].ToString() != "")
                    ShipDiff += int.Parse(row["ShipDiff"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["ShipDiffPer"].ToString() + "</td>");

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + CommonModule.ConvertStringToFloat(row["OrderToShip"].ToString()).ToString("###0.00") + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + CommonModule.ConvertStringToFloat(row["CutToShip"].ToString()).ToString("###0.00")  + "</td>");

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
                ReportString.Append(" </tr>");
            }
        }

        ReportString.Append(" <tr> ");
        ReportString.Append(" <td align='left' valign='top'  style='text-align:left;font-weight: bold;' Colspan=6 > Grand Total </td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + OrderQty.ToString() + "</td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + CutQty.ToString() + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + CutDiff.ToString() + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round((((Convert.ToSingle(CutQty) - Convert.ToSingle(OrderQty)) * 100) / Convert.ToSingle(OrderQty)), 2).ToString() + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + SewQty.ToString() + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + FinQty.ToString() + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + PackQty.ToString() + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + ShippedQty.ToString() + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + ShipDiff.ToString() + "</td>");
        //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + (((ShippedQty - CutQty) * 100) / CutQty).ToString() + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round((((Convert.ToSingle(ShippedQty) - Convert.ToSingle(OrderQty)) * 100) / Convert.ToSingle(OrderQty)), 2).ToString() + "</td>");

        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");

        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + SurplusQty.ToString() + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (Fresh_First == 0 ? "" : Fresh_First.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (Fresh_Second == 0 ? "" : Fresh_Second.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (Reject == 0 ? "" : Reject.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (PCS_Reject == 0 ? "" : PCS_Reject.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (Top_Sample == 0 ? "" : Top_Sample.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (Others == 0 ? "" : Others.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (Short == 0 ? "" : Short.ToString()) + "</td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" </tr>");

        ReportString.Append(" </tbody></table>");
        return ReportString.ToString();
    }

    //public static string BindReportSummary(string KeyNumber, string ProdPremises, string FromDate, string Todate, string segment, string valueType, string SurPlus)
    //{

    //    StringBuilder ReportString = new StringBuilder();
    //    string str = "";
    //    int OrderQty = 0, CutQty = 0, CutDiff = 0, SewQty = 0, FinQty = 0, ShippedQty = 0, ShipDiff = 0, SurplusQty = 0, Fresh_First = 0, Fresh_Second = 0
    //    , Reject = 0, PCS_Reject = 0, Top_Sample = 0, Others = 0, Short = 0, PackQty = 0;
    //    str = "Sp_OrderclosingReport '" + KeyNumber + "', '" + ProdPremises + "','" + segment + "',0,'" + SurPlus + "','" + valueType + "'";
    //    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


    //    ReportString.Append(" <table id='MainTable' width='1250px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 10.2px Tahoma; border-collapse: collapse;'>");
    //    ReportString.Append(" <thead>");
    //    ReportString.Append(" <tr>");
    //    ReportString.Append(" <th align='center'  style='border: 2px solid ;font-size: 14px;' colspan=25>  <b style=''>");
    //    ReportString.Append(" Order Closing Report (Style Wise) </b> <b> From </b> " + FromDate + " <b>To</b> " + Todate + "");
    //    ReportString.Append(" </th>");

    //    ReportString.Append(" </tr>");
    //    ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border: 2px solid grey'>");
    //    ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;width:20px' rowspan=2>Sr. No.</th>");
    //    ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' rowspan=2>Premises /<br/> Final Shipped Date</th>");
    //    ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' rowspan=2>Buyer</th>");
    //    ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' rowspan=2>Style No</th>");
    //    ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' rowspan=2>Key Number</th>");
    //    ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' rowspan=2>Order Qty</th>");
    //    ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' rowspan=2>Description</th>");
    //    ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' rowspan=2>Cutting Qty</th>");
    //    ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;min-width:85px' Colspan=2>Short/Excs cut</th>");
    //    ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' rowspan=2>Sewed Qty</th>");
    //    ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' rowspan=2>Finished Qty</th>");
    //    ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' rowspan=2>Packing <br/>Qty</th>");
    //    ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' rowspan=2>Shipped Qty</th>");
    //    ReportString.Append(" <th align='right' valign='top' style='font-weight: bold;min-width:90px' Colspan=2>Short/Excs Ship</th>");
    //    ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' rowspan=2>Surplus Qty</th>");
    //    ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' Colspan=7>Physical Surplus Qty</th>");
    //    ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' rowspan=2>Remark</th>");
    //    ReportString.Append(" </tr>");

    //    ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");
    //    ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;'>Qty</th>");
    //    ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;'>%</th>");
    //    ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;'>Qty</th>");
    //    ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;'>%</th>");
    //    ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>Fresh (First)</th>");
    //    ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>Fresh (Second)</th>");
    //    ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>Reject</td>");
    //    ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>P/C Reject</th>");
    //    ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>Top / Sample</th>");
    //    ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>Other</th>");
    //    ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>Short</th>");

    //    ReportString.Append(" </tr> </thead> <tbody>");



    //    if (dt.Rows.Count > 0)
    //    {
    //        int count = 1;
    //        foreach (DataRow row in dt.Rows)
    //        {
    //            ReportString.Append(" <tr> ");
    //            ReportString.Append(" <td align='left' valign='top' >" + count++ + "</td>");
    //            ReportString.Append(" <td align='left' valign='top' style='text-align:left;white-space: nowrap' >" + row["Premises"].ToString() + "<br/><br/>" + row["Final_Ship_Date"].ToString() + "</td>");
    //            ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Buyer"].ToString() + "</td>");
    //            ReportString.Append(" <td align='left' valign='top' style='text-align:left' >");
    //            ReportString.Append("<a href='javascript:void(0);'  onclick='OpenStylePopUp(\"" + row["Key_number"] + "\",\"" + row["BuyerId"] + "\",\"" + row["STYLENO"] + "\",\"" + row["DESCRIPTION"] + "\");'>");
    //            ReportString.Append(" " + row["STYLENO"].ToString() + "</a></td>");

    //            //  ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["STYLENO"].ToString() + "</td>");

    //            //   ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["SEGMENTS"].ToString() + "</td>");
    //            ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Key_Number"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["OrderQty"].ToString() + "</td>");
    //            if (row["OrderQty"].ToString() != "")
    //                OrderQty += int.Parse(row["OrderQty"].ToString());
    //            ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["DESCRIPTION"].ToString() + "</td>");

    //            //ReportString.Append("<td style='text-align:right;padding-right:5px;width: 20px;'>");
    //            //ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["Buyer"] + "\",\"" + Department + "\");'>");
    //            //ReportString.Append(" " + (row["OffMC"].ToString() == "0" ? "" : row["OffMC"].ToString()) + "</a></td>");

    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >");
    //            ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["BuyerId"] + "\",\"CUTTING\",\"" + row["DESCRIPTION"] + "\");'>");
    //            ReportString.Append(" " + row["CutQty"].ToString() + "</a></td>");

    //            if (row["CutQty"].ToString() != "")
    //                CutQty += int.Parse(row["CutQty"].ToString());

    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["CutDiff"].ToString() + "</td>");
    //            if (row["CutDiff"].ToString() != "")
    //                CutDiff += int.Parse(row["CutDiff"].ToString());

    //            ReportString.Append(" <td  valign='top' style='text-align:right' >" + row["CutDiffPer"].ToString() + "</td>");

    //            ReportString.Append(" <td valign='top' style='text-align:right' >");
    //            ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["BuyerId"] + "\",\"SEWING\",\"" + row["DESCRIPTION"] + "\");'>");
    //            ReportString.Append(" " + row["SewQty"].ToString() + "</a></td>");

    //            //  ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["SewQty"].ToString() + "</td>");
    //            if (row["SewQty"].ToString() != "")
    //                SewQty += int.Parse(row["SewQty"].ToString());

    //            ReportString.Append(" <td valign='top' style='text-align:right' >");
    //            ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["BuyerId"] + "\",\"FINISHING\",\"" + row["DESCRIPTION"] + "\");'>");
    //            ReportString.Append(" " + row["FinQty"].ToString() + "</a></td>");

    //            // ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["FinQty"].ToString() + "</td>");
    //            if (row["FinQty"].ToString() != "")
    //                FinQty += int.Parse(row["FinQty"].ToString());

    //            ReportString.Append(" <td valign='top' style='text-align:right' >");
    //            ReportString.Append("<a href='javascript:void(0);'  onclick='OpenPopup(\"" + row["Key_number"] + "\",\"" + row["BuyerId"] + "\",\"PACKING\",\"" + row["DESCRIPTION"] + "\");'>");
    //            ReportString.Append(" " + row["PackQty"].ToString() + "</a></td>");

    //            //  ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["PackQty"].ToString() + "</td>");
    //            if (row["PackQty"].ToString() != "")
    //                PackQty += int.Parse(row["PackQty"].ToString());



    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["ShippedQty"].ToString() + "</td>");
    //            if (row["ShippedQty"].ToString() != "")
    //                ShippedQty += int.Parse(row["ShippedQty"].ToString());

    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["ShipDiff"].ToString() + "</td>");
    //            if (row["ShipDiff"].ToString() != "")
    //                ShipDiff += int.Parse(row["ShipDiff"].ToString());

    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["ShipDiffPer"].ToString() + "</td>");

    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["SurplusQty"].ToString() + "</td>");
    //            if (row["SurplusQty"].ToString() != "")
    //                SurplusQty += int.Parse(row["SurplusQty"].ToString());

    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Fresh_First"].ToString() + "</td>");
    //            if (row["Fresh_First"].ToString() != "")
    //                Fresh_First += int.Parse(row["Fresh_First"].ToString());

    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Fresh_Second"].ToString() + "</td>");
    //            if (row["Fresh_Second"].ToString() != "")
    //                Fresh_Second += int.Parse(row["Fresh_Second"].ToString());

    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Reject"].ToString() + "</td>");
    //            if (row["Reject"].ToString() != "")
    //                Reject += int.Parse(row["Reject"].ToString());

    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["PCS_Reject"].ToString() + "</td>");
    //            if (row["PCS_Reject"].ToString() != "")
    //                PCS_Reject += int.Parse(row["PCS_Reject"].ToString());

    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Top_Sample"].ToString() + "</td>");
    //            if (row["Top_Sample"].ToString() != "")
    //                Top_Sample += int.Parse(row["Top_Sample"].ToString());

    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Others"].ToString() + "</td>");
    //            if (row["Others"].ToString() != "")
    //                Others += int.Parse(row["Others"].ToString());

    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Short"].ToString() + "</td>");
    //            if (row["Short"].ToString() != "")
    //                Short += int.Parse(row["Short"].ToString());

    //            ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Remarks"].ToString() + "</td>");
    //            ReportString.Append(" </tr>");
    //        }
    //    }

    //    ReportString.Append(" <tr> ");
    //    ReportString.Append(" <td align='left' valign='top'  style='text-align:left;font-weight: bold;' Colspan=5 > Grand Total </td>");
    //    ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + OrderQty.ToString() + "</td>");
    //    ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
    //    ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + CutQty.ToString() + "</td>");
    //    ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + CutDiff.ToString() + "</td>");
    //    ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round((((Convert.ToSingle(CutQty) - Convert.ToSingle(OrderQty)) * 100) / Convert.ToSingle(OrderQty)), 2).ToString() + "</td>");
    //    ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + SewQty.ToString() + "</td>");
    //    ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + FinQty.ToString() + "</td>");
    //    ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + PackQty.ToString() + "</td>");
    //    ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + ShippedQty.ToString() + "</td>");
    //    ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + ShipDiff.ToString() + "</td>");
    //    //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + (((ShippedQty - CutQty) * 100) / CutQty).ToString() + "</td>");
    //    ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round((((Convert.ToSingle(ShippedQty) - Convert.ToSingle(OrderQty)) * 100) / Convert.ToSingle(OrderQty)), 2).ToString() + "</td>");

    //    ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + SurplusQty.ToString() + "</td>");
    //    ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (Fresh_First == 0 ? "" : Fresh_First.ToString()) + "</td>");
    //    ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (Fresh_Second == 0 ? "" : Fresh_Second.ToString()) + "</td>");
    //    ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (Reject == 0 ? "" : Reject.ToString()) + "</td>");
    //    ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (PCS_Reject == 0 ? "" : PCS_Reject.ToString()) + "</td>");
    //    ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (Top_Sample == 0 ? "" : Top_Sample.ToString()) + "</td>");
    //    ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (Others == 0 ? "" : Others.ToString()) + "</td>");
    //    ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (Short == 0 ? "" : Short.ToString()) + "</td>");
    //    ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
    //    ReportString.Append(" </tr>");

    //    ReportString.Append(" </tbody></table>");
    //    return ReportString.ToString();
    //}
    public static string BindReportDetail(string KeyNumber, string ProdPremises, string FromDate, string Todate, string segment, string valueType,string SurPlus)
    {
        int OrderQty = 0, RecCutQty = 0, OrderSewQty = 0, CutWastage = 0, RecSewQty = 0, BalSewQty = 0, RejSewQty = 0, ShortSewQty = 0, TOrderEmbComp = 0, TRecEmbComp = 0, TShortPallaComp = 0
            , TOrderEmbMachine = 0, TRecEmbMachine = 0, TShortEmbMachine = 0, TOrderPallaMachine = 0, TRecPallaMachine = 0, TShortPallaMachine = 0
            , TOrderEmbHand = 0, TRecEmbHand = 0, TOrderPallaHand = 0, TRecPallaHand = 0, TShortPallaHand = 0, Rates = 0, Remarks = 0, TIssuedPallaComp = 0
         , TIssuedComp = 0, TRecComp = 0, TRecPallaComp = 0, TShortComp = 0, TShortHand = 0, ShortPallaHand = 0, TRecHand = 0, RecPallaHand = 0, TIssuedHand = 0
         , IssuedHand = 0, IssuedPallaHand = 0, TIssuedPallaHand = 0;
        StringBuilder ReportString = new StringBuilder();
        string str = "Sp_OrderclosingReportDetail '" + KeyNumber + "', '" + ProdPremises + "','" + segment + "'";//,'" + SurPlus + "','" + valueType + "'

        // string str = "Sp_OrderclosingReportDetail '16-0043,16-0206,16-5245', ''";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        ReportString.Append(" <table id='MainTable' width='1090px' border='1' cellspacing='0' cellpadding='3'  style='font: normal 11px Tahoma; border-collapse: collapse;'>");
        ReportString.Append(" <thead>");
        ReportString.Append("<tr>");
        ReportString.Append(" <th align='center'  style='border: 2px solid ;font-size: 14px;' colspan=25>");
        ReportString.Append(" <b> Order Closing Report (Style Wise) </b> <b> From </b> " + FromDate + " <b>To</b> " + Todate + "");
        ReportString.Append("</th>");

        ReportString.Append("</tr>");
        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px ;border: 2px solid '>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;width:20px' rowspan=2>Sr. No.</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' rowspan=2>Premises</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' rowspan=2>Buyer</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;min-width:70px' rowspan=2>Style No</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' rowspan=2>Key Number</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' rowspan=2>Description</th>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' rowspan=2>Order Qty</th>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' Colspan=3>Cutting</th>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;min-width:85px' Colspan=5>Stitching</th>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' Colspan=3>Comp/Machine</th>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;' Colspan=3>Hand Emb. / Job Work</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' rowspan=2>Rates</td>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;' rowspan=2>Remarks</td>");
        ReportString.Append(" </tr>");

        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px;border: 2px solid '>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;'>Pcs. Cut</th>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;'>Issued</th>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;'>Wastage</th>");
        ReportString.Append(" <th align='center' valign='top' style='font-weight: bold;'>Issued</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>Recevd</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>Balance</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>Reject</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>Short</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>Issued Palla/ PCS</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>Recevd Palla/ PCS</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>Short Palla/ PCS</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>Issued Palla/ PCS</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>Recevd Palla/ PCS</th>");
        ReportString.Append(" <th align='left' valign='top' style='font-weight: bold;'>Short Palla/ PCS</th>");

        ReportString.Append(" </tr> </thead> <tbody>");

        if (dt.Rows.Count > 0)
        {
            int count = 1;
            foreach (DataRow row in dt.Rows)
            {
                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='left' valign='top' >" + count++ + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Premises"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Buyer"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["STYLENO"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Key_Number"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["DESCRIPTION"].ToString() + "</td>");

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (row["OrderQty"].ToString() == "0" ? "" : row["OrderQty"].ToString()) + "</td>");

                if (row["OrderQty"].ToString() != "")
                    OrderQty += int.Parse(row["OrderQty"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (row["RecCutQty"].ToString() == "0" ? "" : row["RecCutQty"].ToString()) + "</td>");

                if (row["RecCutQty"].ToString() != "")
                    RecCutQty += int.Parse(row["RecCutQty"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (row["OrderSewQty"].ToString() == "0" ? "" : row["OrderSewQty"].ToString()) + "</td>");
                if (row["OrderSewQty"].ToString() != "")
                    OrderSewQty += int.Parse(row["OrderSewQty"].ToString());



                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (row["CutWastage"].ToString() == "0" ? "" : row["CutWastage"].ToString()) + "</td>");
                if (row["CutWastage"].ToString() != "")
                    CutWastage += int.Parse(row["CutWastage"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (row["OrderSewQty"].ToString() == "0" ? "" : row["OrderSewQty"].ToString()) + "</td>");


                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (row["RecSewQty"].ToString() == "0" ? "" : row["RecSewQty"].ToString()) + "</td>");
                if (row["RecSewQty"].ToString() != "")
                    RecSewQty += int.Parse(row["RecSewQty"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (row["BalSewQty"].ToString() == "0" ? "" : row["BalSewQty"].ToString()) + "</td>");
                if (row["BalSewQty"].ToString() != "")
                    BalSewQty += int.Parse(row["BalSewQty"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (row["RejSewQty"].ToString() == "0" ? "" : row["RejSewQty"].ToString()) + "</td>");
                if (row["RejSewQty"].ToString() != "")
                    RejSewQty += int.Parse(row["RejSewQty"].ToString());

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + (row["ShortSewQty"].ToString() == "0" ? "" : row["ShortSewQty"].ToString()) + "</td>");
                if (row["ShortSewQty"].ToString() != "")
                    ShortSewQty += int.Parse(row["ShortSewQty"].ToString());

                int IssuedPallaComp = 0;
                if (row["OrderPallaComp"].ToString() == "0" && row["OrderPallaMachine"].ToString() != "0")
                    IssuedPallaComp = int.Parse(row["OrderPallaMachine"].ToString());
                if (row["OrderPallaComp"].ToString() != "0" && row["OrderPallaMachine"].ToString() == "0")
                    IssuedPallaComp = int.Parse(row["OrderPallaComp"].ToString());

                TIssuedPallaComp += IssuedPallaComp;

                int IssuedComp = 0;
                if (row["OrderEmbComp"].ToString() == "0" && row["OrderEmbMachine"].ToString() != "0")
                    IssuedComp = int.Parse(row["OrderEmbMachine"].ToString());
                if (row["OrderEmbComp"].ToString() != "0" && row["OrderEmbMachine"].ToString() == "0")
                    IssuedComp = int.Parse(row["OrderEmbComp"].ToString());

                TIssuedComp += IssuedComp;
                str = "";
                if (IssuedPallaComp != 0)
                    str = IssuedPallaComp.ToString();

                if (IssuedComp != 0)
                    str += "</br>" + IssuedComp.ToString();

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + str + "</td>");

                int RecPallaComp = 0;
                if (row["RecPallaComp"].ToString() == "0" && row["RecPallaMachine"].ToString() != "0")
                    RecPallaComp = int.Parse(row["RecPallaMachine"].ToString());
                if (row["RecPallaComp"].ToString() != "0" && row["RecPallaMachine"].ToString() == "0")
                    RecPallaComp = int.Parse(row["RecPallaComp"].ToString());

                TRecPallaComp += RecPallaComp;

                int RecComp = 0;
                if (row["RecEmbComp"].ToString() == "0" && row["RecEmbMachine"].ToString() != "0")
                    RecComp = int.Parse(row["RecEmbMachine"].ToString());
                if (row["RecEmbComp"].ToString() != "0" && row["RecEmbMachine"].ToString() == "0")
                    RecComp = int.Parse(row["RecEmbComp"].ToString());

                TRecComp += RecComp;

                str = "";
                if (RecPallaComp != 0)
                    str = RecPallaComp.ToString();

                if (RecComp != 0)
                    str += "</br>" + RecComp.ToString();

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + str + "</td>");


                int ShortPallaComp = 0;
                if (row["ShortPallaComp"].ToString() == "0" && row["ShortPallaMachine"].ToString() != "0")
                    ShortPallaComp = int.Parse(row["ShortPallaMachine"].ToString());
                if (row["ShortPallaComp"].ToString() != "0" && row["ShortPallaMachine"].ToString() == "0")
                    ShortPallaComp = int.Parse(row["ShortPallaComp"].ToString());

                TShortPallaComp += ShortPallaComp;

                int ShortComp = 0;
                if (row["ShortEmbComp"].ToString() == "0" && row["ShortEmbMachine"].ToString() != "0")
                    ShortComp = int.Parse(row["ShortEmbMachine"].ToString());
                if (row["ShortEmbComp"].ToString() != "0" && row["ShortEmbMachine"].ToString() == "0")
                    ShortComp = int.Parse(row["ShortEmbComp"].ToString());

                TShortComp += ShortComp;
                str = "";
                if (ShortPallaComp != 0)
                    str = ShortPallaComp.ToString();

                if (ShortComp != 0)
                    str += "</br>" + ShortComp.ToString();

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + str + "</td>");

                IssuedPallaHand = 0;
                if (row["OrderPallaHand"].ToString() != "0")
                    IssuedPallaHand = int.Parse(row["OrderPallaHand"].ToString());

                TIssuedPallaHand += IssuedPallaHand;

                IssuedHand = 0;
                if (row["OrderEmbHand"].ToString() != "0")
                    IssuedHand = int.Parse(row["OrderEmbHand"].ToString());

                TIssuedHand += IssuedHand;
                str = "";
                if (IssuedPallaHand != 0)
                    str = IssuedPallaHand.ToString();

                if (IssuedHand != 0)
                    str += "</br>" + IssuedHand.ToString();

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + str + "</td>");

                RecPallaHand = 0;
                if (row["RecPallaHand"].ToString() != "0")
                    RecPallaHand = int.Parse(row["RecPallaHand"].ToString());

                TRecPallaHand += RecPallaHand;

                int RecHand = 0;
                if (row["RecEmbHand"].ToString() != "0")
                    RecHand = int.Parse(row["RecEmbHand"].ToString());

                TRecHand += RecHand;
                str = "";
                if (RecPallaHand != 0)
                    str = RecPallaHand.ToString();

                if (RecHand != 0)
                    str += "</br>" + RecHand.ToString();

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + str + "</td>");

                ShortPallaHand = 0;
                if (row["ShortPallaHand"].ToString() != "0")
                    ShortPallaHand = int.Parse(row["ShortPallaHand"].ToString());

                TShortPallaHand += ShortPallaHand;
                int ShortHand = 0;
                if (row["ShortEmbHand"].ToString() != "0")
                    ShortHand = int.Parse(row["ShortEmbHand"].ToString());

                TShortHand += ShortHand;
                str = "";
                if (ShortPallaHand != 0)
                    str = ShortPallaHand.ToString();

                if (ShortHand != 0)
                    str += "</br>" + ShortHand.ToString();

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + str + "</td>");

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Rates"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left;text-transform: uppercase;font-weight: bold;' >" + row["Remarks"].ToString() + "</td>");

                // Fresh_First,CS.Fresh_Second,CS.Reject,CS.PCS_Reject,CS.Others,CS.Short,CS.Remarks
                ReportString.Append(" </tr>");
            }
        }

        ReportString.Append(" <tr> ");
        ReportString.Append(" <td align='left' valign='top'  style='text-align:left;font-weight: bold;' Colspan=5 > Grand Total </td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + (OrderQty == 0 ? "" : OrderQty.ToString()) + "</td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + (RecCutQty == 0 ? "" : RecCutQty.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + (OrderSewQty == 0 ? "" : OrderSewQty.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + (CutWastage == 0 ? "" : CutWastage.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + (CutWastage == 0 ? "" : OrderSewQty.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + (RecSewQty == 0 ? "" : RecSewQty.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + (BalSewQty == 0 ? "" : BalSewQty.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + (RejSewQty == 0 ? "" : RejSewQty.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + (ShortSewQty == 0 ? "" : ShortSewQty.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + (TIssuedPallaComp == 0 ? "" : TIssuedPallaComp.ToString()) + "</br>" + (TIssuedComp == 0 ? "" : TIssuedComp.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold' >" + (TRecPallaComp == 0 ? "" : TRecPallaComp.ToString()) + "</br>" + (TRecComp == 0 ? "" : TRecComp.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold' >" + (TShortPallaComp == 0 ? "" : TShortPallaComp.ToString()) + "</br>" + (TShortComp == 0 ? "" : TShortComp.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold' >" + (TIssuedPallaHand == 0 ? "" : TIssuedPallaHand.ToString()) + "</br>" + (TIssuedHand == 0 ? "" : TIssuedHand.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold' >" + (TShortPallaHand == 0 ? "" : TShortPallaHand.ToString()) + "</br>" + (TRecHand == 0 ? "" : TRecHand.ToString()) + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold' >" + (TRecPallaHand == 0 ? "" : TRecPallaHand.ToString()) + "</br>" + (TShortHand == 0 ? "" : TShortHand.ToString()) + "</td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" </tr>");

        ReportString.Append(" </tbody></table>");
        return ReportString.ToString();
    }

    //[WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]

    [WebMethod]
    public static string BindReport(string KeyNumber, string ProdPremises, string FromDate, string Todate, string OrderReport, string segment,string valueType,string SurPlus)
    {
        FromDate = getStartDate(FromDate);
        if (OrderReport == "1")
        {
            return BindReportSummary(KeyNumber, ProdPremises, FromDate, Todate, segment, valueType, SurPlus);
        }
        else if (OrderReport == "2")
        {
            return BindReportDetail(KeyNumber, ProdPremises, FromDate, Todate, segment, valueType, SurPlus);
        }
        else
        {
            return BindReportPremisesWise(KeyNumber, ProdPremises, FromDate, Todate, segment, valueType, SurPlus);
        }
    }

    [WebMethod]
    public static List<Dictionary<string, object>> OrderReportSummaryEdit(string KeyNumber, string ProdPremises, string segment, string valueType, string SurPlus)
    {

        string str = "";
        str = "Sp_OrderclosingReport '" + KeyNumber + "', '" + ProdPremises + "','" + segment + "',0,'" + SurPlus + "','" + valueType + "'";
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
    #endregion
    #region Save
    [WebMethod]
    public static int InsertData(GridJdata[] GridJdata)
    {
        int ret = 0;

        foreach (GridJdata row in GridJdata.ToList())
        {

            SqlParameter[] param = new SqlParameter[19];
            param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
            param[0].Value = row.Key_Number;
            param[1] = new SqlParameter("@Premises", SqlDbType.VarChar);
            param[1].Value = row.Premises.Contains("RC-17/22") ? "RC-17/22" : row.Premises;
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

            param[11] = new SqlParameter("@Fresh_First_Audit", SqlDbType.Float);
            param[11].Value = row.Fresh_First_Audit;
            param[12] = new SqlParameter("@Fresh_Second_Audit", SqlDbType.Float);
            param[12].Value = row.Fresh_Second_Audit;
            param[13] = new SqlParameter("@Reject_Audit", SqlDbType.Float);
            param[13].Value = row.Reject_Audit;
            param[14] = new SqlParameter("@PCS_Reject_Audit", SqlDbType.Float);
            param[14].Value = row.PCS_Reject_Audit;
            param[15] = new SqlParameter("@Others_Audit", SqlDbType.Float);
            param[15].Value = row.Others_Audit;
            param[16] = new SqlParameter("@Short_Audit", SqlDbType.Float);
            param[16].Value = row.Short_Audit;
            param[17] = new SqlParameter("@Top_Sample_Audit", SqlDbType.Float);
            param[17].Value = row.Top_Sample_Audit;
            param[18] = new SqlParameter("@Remarks_Audit", SqlDbType.NVarChar);
            param[18].Value = row.Remarks_Audit;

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

        public string Fresh_First_Audit { get; set; }
        public string Fresh_Second_Audit { get; set; }
        public string Reject_Audit { get; set; }
        public string PCS_Reject_Audit { get; set; }
        public string Top_Sample_Audit { get; set; }
        public string Others_Audit { get; set; }
        public string Short_Audit { get; set; }
        public string Remarks_Audit { get; set; }

    }

    #endregion
    #region Method : Globle Key Number Finder
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetKeyNumber(string Compcode, string LoginName, string FromDate, string ToDate, string ShippedStatus, string SelBuyerMerch
        , string SelDates, string AllSelPremises, string AllBuyer, string Brand, string style, string Key_number, string StyleID)
    {

        string Key_Nos = String.Empty;

        try
        {
            FromDate = getStartDate(FromDate);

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

            if ((StyleID != "-Select-") && StyleID != "")
                cmd.Parameters.AddWithValue("@StyleID", StyleID);
            else
                cmd.Parameters.AddWithValue("@StyleID", "");

            cmd.Parameters.AddWithValue("@Style", style);

            //======================================================================

            string[] Keys = Key_number.Split(' ');

            if (Key_number != "")
                cmd.Parameters.AddWithValue("@Key_NUmber", "");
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
    #region Export in Excel
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ExportData(string Key_number, string MatType, string Type)
    {
        string str_CompCode = string.Empty;
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[6];
            paramsToStore[0] = new SqlParameter("@Premises", SqlDbType.VarChar);
            paramsToStore[0].Value = "";
            paramsToStore[1] = new SqlParameter("@FromDate", SqlDbType.VarChar);
            paramsToStore[1].Value = "";
            paramsToStore[2] = new SqlParameter("@ToDate", SqlDbType.VarChar);
            paramsToStore[2].Value = "";
            paramsToStore[3] = new SqlParameter("@ChallanType", SqlDbType.VarChar);
            paramsToStore[3].Value = "";
            paramsToStore[4] = new SqlParameter("@MatType", SqlDbType.VarChar);
            paramsToStore[4].Value = MatType;

            paramsToStore[5] = new SqlParameter("@KeyNumber", SqlDbType.VarChar);
            paramsToStore[5].Value = Key_number;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure
                , "Sp_GSTCheckListReport", paramsToStore).Tables[0];
        }
        catch
        {
        }


        string Strrep = "";
        if (Type == "0")
            Strrep = CreateFabricReport(dt, MatType, "", "");
        else
            Strrep = CreateProdSummaryReport(dt, MatType, "", "");

        return Strrep;
    }
    public static string CreateFabricReport(DataTable dt, string MatType, string FromDate, string ToDate)
    {
        StringBuilder StrRep = new StringBuilder();


        StrRep.Append("<table id='tblReport'  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");

        int Colspan = 19;
        string ItemType = "Production";
        if (MatType == "F")
        {
            Colspan = 21;
            ItemType = "Fabric";
        }

        if (MatType == "A")
        {
            Colspan = 20;
            ItemType = "Accessory";
        }

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;' colspan=2>" + ItemType + "</td>");
        StrRep.Append("<td style='text-align:Center;vertical-align:top;font-weight:bold;font-size:16px;' Colspan=" + Colspan + "> CHECK LIST </td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>" + FromDate + " - " + ToDate + "</td>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>Sr No.</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>Unit</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:125px'>Challan No. </td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:70px'>Challan Date</td>");
        StrRep.Append("<td rowspan=2 style='text-align:center;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:160px'>Vendor</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:110px'>Buyer</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:110px'>StyleNo</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>Key Number</td>");


        if (MatType != "P")
            StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:150px'>" + ItemType + "</td>");

        StrRep.Append("<td rowspan=2 style='text-align:center;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:" + (MatType == "P" ? 150 : 80) + "px'>Process Type</td>");

        if (MatType == "F")
            StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>Process</td>");

        StrRep.Append("<td rowspan=2 style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Qty</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>UOM</td>");
        StrRep.Append("<td rowspan=2 style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Rate</td>");
        StrRep.Append("<td rowspan=2 style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Value</td>");
        StrRep.Append("<td colspan=2 style='text-align:Center;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>CGST</td>");
        StrRep.Append("<td colspan=2 style='text-align:Center;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>SGST</td>");
        StrRep.Append("<td colspan=2 style='text-align:Center;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>IGST</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:80px'>Tax Invoice No.</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:80px'>Tax Invoice Dt</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:250px'>GST Inv No.</td>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Per</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Value</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Per</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Value</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Per</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Value</td>");
        StrRep.Append("</tr>");

        float Qty = 0;
        float Value = 0;
        float CGSTValue = 0;
        float SGSTValue = 0;
        float IGSTValue = 0;

        float TotalQty = 0;
        float TotalValue = 0;
        float TotalCGSTValue = 0;
        float TotalSGSTValue = 0;
        float TotalIGSTValue = 0;


        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr style=''>");

            StrRep.Append("<td  style='text-align:center;font-size:11px;padding-left:2px;'>" + (i + 1) + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["N_CompCode"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Challanno"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["ChallanDt"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Vendor"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Buyer"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["StyleNo"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Key_number"].ToString() + "</td>");

            if (MatType == "F")
                StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Fabric"].ToString() + "</td>");
            if (MatType == "A")
                StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Accessory"].ToString() + "</td>");

            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Process_Type"].ToString() + "</td>");

            if (MatType == "F")
                StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Process"].ToString() + "</td>");

            Qty = dt.Rows[i]["Qty"].ToString() == "" ? 0 : float.Parse(dt.Rows[i]["Qty"].ToString());
            TotalQty += Qty;
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + Qty.ToString("#####.##") + "</td>");

            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["UOM"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + dt.Rows[i]["rate"].ToString() + "</td>");

            Value = dt.Rows[i]["Value"].ToString() == "" ? 0 : float.Parse(dt.Rows[i]["Value"].ToString());
            TotalValue += Value;
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + Value.ToString("####0.00") + "</td>");

            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + dt.Rows[i]["CGST_Per"].ToString() + "</td>");

            CGSTValue = dt.Rows[i]["CGST_VAlue"].ToString() == "" ? 0 : float.Parse(dt.Rows[i]["CGST_VAlue"].ToString());
            TotalCGSTValue += CGSTValue;
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;padding-left:2px;'>" + CGSTValue.ToString("####0.00") + "</td>");

            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;padding-left:2px;'>" + dt.Rows[i]["SGST_Per"].ToString() + "</td>");

            SGSTValue = dt.Rows[i]["SGST_VAlue"].ToString() == "" ? 0 : float.Parse(dt.Rows[i]["SGST_VAlue"].ToString());
            TotalSGSTValue += SGSTValue;
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;padding-left:2px;'>" + SGSTValue.ToString("####0.00") + "</td>");

            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;padding-left:2px;'>" + dt.Rows[i]["IGST_Per"].ToString() + "</td>");

            IGSTValue = dt.Rows[i]["IGST_VAlue"].ToString() == "" ? 0 : float.Parse(dt.Rows[i]["IGST_VAlue"].ToString());
            TotalIGSTValue += IGSTValue;
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;padding-left:2px;'>" + IGSTValue.ToString("####0.00") + "</td>");

            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Tax_Invoice_No"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Tax_Invoice_dt"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["InvNo"].ToString() + "</td>");

            StrRep.Append("</tr>");

        }

        StrRep.Append("<tr style='height:25px;'>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:10px;' colspan='" + (MatType == "F" ? 11 : (MatType == "P" ? 9 : 10)) + "'>Total :</td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:2px;'>" + TotalQty.ToString("######.##") + "</td>");

        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:10px;' colspan='2'></td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:2px;'>" + TotalValue.ToString("#####0.00") + "</td>");

        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:10px;' ></td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:2px;'>" + TotalCGSTValue.ToString("#####0.00") + "</td>");

        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:10px;' ></td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:2px;'>" + TotalSGSTValue.ToString("#####0.00") + "</td>");

        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:10px;' ></td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:2px;'>" + TotalIGSTValue.ToString("#####0.00") + "</td>");

        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:10px;' colspan='3'></td>");

        StrRep.Append("</tr>");

        StrRep.Append("</table>");

        return StrRep.ToString();
    }

    public static string CreateProdSummaryReport(DataTable dt, string MatType, string FromDate, string ToDate)
    {
        StringBuilder StrRep = new StringBuilder();


        StrRep.Append("<table id='tblReport'  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");

        int Colspan = 19;
        string ItemType = "Production";

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;' colspan=2>" + ItemType + "</td>");
        StrRep.Append("<td style='text-align:Center;vertical-align:top;font-weight:bold;font-size:16px;' Colspan=4> CHECK LIST SUMMARY </td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>" + FromDate + " - " + ToDate + "</td>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>Sr No.</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:110px'>Buyer</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:110px'>StyleNo</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>Key Number</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>Process</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>From</td>");
        StrRep.Append("<td style='text-align:center;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:160px'>To</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>UOM</td>");
        StrRep.Append("</tr>");

        float Qty = 0;
        float TotalQty = 0;

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr style=''>");

            StrRep.Append("<td  style='text-align:center;font-size:11px;padding-left:2px;'>" + (i + 1) + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Buyer"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["StyleNo"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Key_number"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Process_Type"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["N_CompCode"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Vendor"].ToString() + "</td>");
            Qty = dt.Rows[i]["Qty"].ToString() == "" ? 0 : float.Parse(dt.Rows[i]["Qty"].ToString());
            TotalQty += Qty;
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + Qty.ToString("#####.##") + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["UOM"].ToString() + "</td>");

            StrRep.Append("</tr>");

        }

        StrRep.Append("<tr style='height:25px;'>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:10px;' colspan='7'>Total :</td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:2px;'>" + TotalQty.ToString("######.##") + "</td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:10px;'></td>");

        StrRep.Append("</tr>");

        StrRep.Append("</table>");

        return StrRep.ToString();
    }

    #endregion
    public static string BindReportPremisesWise(string KeyNumber, string ProdPremises, string FromDate, string Todate, string segment, string valueType, string SurPlus)
    {
        StringBuilder ReportString = new StringBuilder();


        string str = "Sp_OrderClosingReport '" + KeyNumber + "', '" + ProdPremises + "','" + segment + "',1,'" + SurPlus + "','" + valueType + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        ReportString.Append(" <table id='MainTable' width='90%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e'");
        ReportString.Append(" style='font: normal 18px Tahoma; border-collapse: collapse;margin-top:30px;margin-left: 50px;'>");


        ReportString.Append(" <thead>");
        ReportString.Append(" <tr Style='height:50px;'>");
        ReportString.Append(" <th align='center'  style='border: 2px solid ;font-size: 18px;' colspan='8' >");
        ReportString.Append(" Order Closing Report  ( " + FromDate + " <b> To </b> " + Todate + " ) </th>");
        ReportString.Append(" </tr>");

        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border: 2px solid grey'>");

        ReportString.Append(" <th style='font-weight: bold;text-align:left;vertical-align:top;height:50px;'>Premises</th>");
        ReportString.Append(" <th style='font-weight: bold;text-align:right;vertical-align:top' >Order Qty</th>");
        ReportString.Append(" <th style='font-weight: bold;text-align:right;vertical-align:middle'>Cutting <br/> Qty</th>");
        ReportString.Append(" <th style='font-weight: bold;text-align:right;vertical-align:middle'>Shipped <br/> Qty</th>");
        ReportString.Append(" <th style='font-weight: bold;text-align:right;vertical-align:middle'>Exces<br/>Cut %</th>");
        ReportString.Append(" <th style='font-weight: bold;text-align:right;vertical-align:middle'>Order to <br/>Ship %</th>");
        ReportString.Append(" <th style='font-weight: bold;text-align:right;vertical-align:middle'>Cut to <br/>Ship %</th>");
        ReportString.Append(" <th style='font-weight: bold;text-align:right;vertical-align:middle'>Wastage<br/> %</th>");
        ReportString.Append(" </tr>");
        ReportString.Append(" </thead>");

        ReportString.Append("<tbody>");
        decimal TotalOrderQty = 0;
        decimal TotalCutQty = 0;
        decimal TotalShippedQty = 0;
        decimal ExecutPer = 0;
        decimal OrderToshipPer = 0;
        decimal CuttoshipPer = 0;
        decimal WastagePer = 0;

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dr in dt.Rows)
            {
                ReportString.Append(" <tr Style='height:50px;'>");

                ReportString.Append(" <td style='text-align:left;vertical-align:bottom;font: bold 14px Tahoma;'>" + dr["Premises"] + "</td>");
                ReportString.Append(" <td style='text-align:right;vertical-align:bottom' >" + dr["OrderQty"] + "</td>");
                ReportString.Append(" <td style='text-align:right;vertical-align:bottom'>" + dr["CutQty"] + "</td>");
                ReportString.Append(" <td style='text-align:right;vertical-align:bottom'>" + dr["ShippedQty"] + "</td>");
                ReportString.Append(" <td style='text-align:right;vertical-align:bottom'>" + dr["ExceCutPer"] + "</td>");
                ReportString.Append(" <td style='text-align:right;vertical-align:bottom'>" + dr["OrderToShipPer"] + "</td>");
                ReportString.Append(" <td style='text-align:right;vertical-align:bottom'>" + dr["CutToshipPer"] + "</td>");
                ReportString.Append(" <td style='text-align:right;vertical-align:bottom'>" + dr["WastagePer"] + "</td>");
                ReportString.Append(" </tr>");


                TotalOrderQty += Convert.ToDecimal(dr["OrderQty"].ToString());
                TotalCutQty += Convert.ToDecimal(dr["CutQty"].ToString());
                TotalShippedQty += Convert.ToDecimal(dr["ShippedQty"].ToString());

            }

            ExecutPer = ((TotalCutQty * 100) / TotalOrderQty) - 100;
            OrderToshipPer = (TotalShippedQty / TotalOrderQty) * 100;
            CuttoshipPer = (TotalShippedQty / TotalCutQty) * 100;
            WastagePer = 100 - CuttoshipPer;

            ReportString.Append(" <tr style='border-top:2px solid black;height:50px;'>");

            ReportString.Append(" <td style='font-weight:bold;text-align:Left;vertical-align:bottom'>Total</td>");
            ReportString.Append(" <td style='font-weight:bold;text-align:right;vertical-align:bottom'>" + TotalOrderQty + "</td>");
            ReportString.Append(" <td style='font-weight:bold;text-align:right;vertical-align:bottom' >" + TotalCutQty + "</td>");
            ReportString.Append(" <td style='font-weight:bold;text-align:right;vertical-align:bottom'>" + TotalShippedQty + "</td>");
            ReportString.Append(" <td style='font-weight:bold;text-align:right;vertical-align:bottom'>" + ExecutPer.ToString("###0.00") + "</td>");
            ReportString.Append(" <td style='font-weight:bold;text-align:right;vertical-align:bottom'>" + OrderToshipPer.ToString("###0.00") + "</td>");
            ReportString.Append(" <td style='font-weight:bold;text-align:right;vertical-align:bottom'>" + CuttoshipPer.ToString("###0.00") + "</td>");
            ReportString.Append(" <td style='font-weight:bold;text-align:right;vertical-align:bottom'>" + WastagePer.ToString("###0.00") + "</td>");

            ReportString.Append(" </tr>");


        }
        return ReportString.ToString();
    }
}