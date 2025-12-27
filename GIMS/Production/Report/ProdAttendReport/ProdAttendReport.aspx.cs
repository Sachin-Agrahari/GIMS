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

public partial class Production_Report_ProdAttendReport : System.Web.UI.Page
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

            string CONFIRM = string.Empty;
            string SPECIAL = string.Empty;

            Compcode = Session["CookieConnection"].ToString();
            UserGroupPremises = Session["UserGroupPremises"].ToString().Replace("'", "");
            UserProfile = Session["UserProfile"].ToString().ToUpper();
            LoginName = Session["LoginName"].ToString();
            Factory = Session["PrmisesID"].ToString();



            GGWebService WService = new GGWebService();
            DataTable dt = new DataTable();
            List<Permission> details = new List<Permission>();
            Permission Permision = new Permission();
            dt = WService.GetPermissions("ProductionAttendance", LoginName);

            DataView Dv = dt.DefaultView;

            Dv.RowFilter = " PermissionName = 'CONFIRM' ";
            CONFIRM = Dv.Count == 0 ? "0" : "1";

            Dv.RowFilter = " PermissionName = 'SPECIAL' ";
            SPECIAL = Dv.Count == 0 ? "0" : "1";


            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','" + UserGroupPremises
                + "','" + UserProfile + "','" + LoginName + "','" + Factory + "','" + CONFIRM + "','" + SPECIAL + "');", true);
        }
    }

    #region Bind Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PremisesNameDet[] BindPremises(string LoginName)
    {
        DataTable dtPremises = new DataTable();
        List<PremisesNameDet> details = new List<PremisesNameDet>();

        string strget = String.Empty;
        //if (GroupPremises != null && GroupPremises != "")
        //    strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'  and id in (" + GroupPremises + ") order by [select] desc";
        //else
        //  strget = "select id,PREMISES , CompCode from PREMISES where Work_Prod = 'Y' Or id = 59  order by 2 -- SHOWINLOGIN ='1'   Or id = 59   order by [select] desc";

        strget = " Select id,PREMISES , CompCode from PREMISES where id ";
        strget += " in (select item from dbo.Split((Select top 1 PremisesIDs from Ol_UserPermissions where UserName = '" + LoginName + "' ";
        strget += " and Status = 1 and PermissionID in (199,200,201)),',')) order by [select] desc";

        dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];

        //PremisesNameDet user = new PremisesNameDet();
        //user.Id = "0";
        //user.PREMISES = "Select All / None";
        //user.Compcode = "";

        // details.Add(user);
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
        , string DateTo, string DateFilter, string ShippedStatus, string Compcode, string Login, string ProdPremises)
    {

        DataTable dtPremises = new DataTable();
        List<BuyerMerchantDet> details = new List<BuyerMerchantDet>();
        DataTable dtBuyer = new DataTable();

        if (UserProfile.ToUpper() == "ADMIN")
        {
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
            paramsToStore[6].Value = ProdPremises;

            dtBuyer = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectBuyerMarchant_ForWeb", paramsToStore).Tables[0];
        }
        else
        {
            dtBuyer = GetBuyerwiseDtls_DropDown(Compcode, Login, DateFrom, DateTo, ShippedStatus, BuyerMer, DateFilter);
        }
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
        paramsToStore[7].Value = ProdPremises;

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
        paramsToStore[8].Value = ProdPremises;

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
    #region Bind Key Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static KeyNumberNameDet[] BindKeyNumber(string Compcode, string LoginName, string FromDate, string ToDate, string ShippedStatus, string SelBuyerMerch
        , string SelDates, string AllSelPremises, string AllBuyer, string Brand, string style, string ProdPremises)
    {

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

        paramsToStore[8] = new SqlParameter("@Style", SqlDbType.VarChar);
        paramsToStore[8].Value = style;

        paramsToStore[9] = new SqlParameter("@ProdPremises", SqlDbType.NVarChar);
        paramsToStore[9].Value = ProdPremises;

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
    public static string BindReportEmployee(string ProdPremises, string FromDate, string ToDate, string Department, string Compcode, string LoginName, string Status, string EmpCode, string chkAll, string ReportType)
    {
        StringBuilder ReportString = new StringBuilder();
        string str = "";

        str = "Sp_AttDate '" + ProdPremises + "','" + FromDate + "','" + ToDate + "','" + Department + "','" + LoginName + "','" + LoginName + "','" + Status + "','" + EmpCode + "','" + chkAll + "'," + ReportType + "";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        ReportString.Append(" <table id='MainTable' width='750px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 10.2px Tahoma; border-collapse: collapse;'>");
        ReportString.Append(" <thead>");

        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");

        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'></td>");
        ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'>Code</td>");
        ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'>Name</td>");
        ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'>Designation</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Salary</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Hrs</td>");

        ReportString.Append(" </tr> </thead> <tbody>");
        float OTDuration = 0;

        if (dt.Rows.Count > 0)
        {
            int count = 1;
            foreach (DataRow row in dt.Rows)
            {
                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='left' valign='top' >" + count++ + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["PayCode"].ToString() + "</td>");
                ReportString.Append(" <td align='Left' valign='top' style='text-align:Left' >" + row["EMPL_NAME"].ToString() + "</td>");
                ReportString.Append(" <td align='Left' valign='top' style='text-align:Left' >" + row["Department_name"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["GS"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["OTDuration"].ToString() + "</td>");
                ReportString.Append(" </tr>");
                OTDuration += row["OTDuration"].ToString() == "" ? 0 : float.Parse(row["OTDuration"].ToString());
            }
        }

        ReportString.Append(" <tr> ");
        ReportString.Append(" <td align='left' valign='top' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='Left' valign='top' style='text-align:Left' ></td>");
        ReportString.Append(" <td align='Left' valign='top' style='text-align:Left;font-weight: bold;' >Total</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' ></td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + OTDuration.ToString() + "</td>");
        ReportString.Append(" </tr>");

        ReportString.Append(" </tbody></table>");

        return ReportString.ToString();
    }

    public static string BindReportSummary(string ProdPremises, string FromDate)
    {
        StringBuilder ReportString = new StringBuilder();
        string str = "";
        

        str = "Sp_AttSummaryDate '" + ProdPremises + "','" + FromDate + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        ReportString.Append(" <table id='MainTable' width='1180px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 10.2px Tahoma; border-collapse: collapse;'>");
        ReportString.Append(" <thead><tr><td align='center'  style='border: 2px solid ;font-size: 14px;' colspan=16>  <b style=''>  Report </b> <b> as on </b> " + FromDate + "</td></tr>");

        ReportString.Append(" <tr style='background-color: #c0c0c0; '>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;' rowspan=2 ></td>");
        ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;' rowspan=2 >Location</td>");
        ReportString.Append(" <td align='Center' valign='top' style='font-weight: bold;' Colspan=3  >Upto 2 Hrs</td>");
        ReportString.Append(" <td align='Center' valign='top' style='font-weight: bold;' Colspan=3  >Above 2 Hrs</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;' rowspan=2>Total Amount</td>");
        ReportString.Append(" </tr>");

        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");

        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Emp</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Hrs</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Amount</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Emp</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Hrs</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Amount</td>");

        ReportString.Append(" </tr> </thead> <tbody>");

        if (dt.Rows.Count > 0)
        {
            int count = 1;

            float Upto2Emp = 0;
            float Upto2Hrs = 0;
            float Upto2Amount = 0;
            float Above2Emp = 0;
            float Above2Hrs = 0;
            float Above2Amount = 0;
            float Amount = 0;

            float TotalUpto2Emp = 0;
            float TotalUpto2Hrs = 0;
            float TotalUpto2Amount = 0;
            float TotalAbove2Emp = 0;
            float TotalAbove2Hrs = 0;
            float TotalAbove2Amount = 0;
            float TotalAmount = 0;

            string CompanyName = "";
            foreach (DataRow row in dt.Rows)
            {
                if (CompanyName != row["CompanyName"].ToString())
                {
                    count = 1;

                    if (CompanyName != "")
                    {
                        ReportString.Append(" <tr> ");
                        ReportString.Append(" <td align='left' valign='top' ></td>");
                        ReportString.Append(" <td align='left' valign='top' style='text-align:left;font-weight: bold;' > Total </td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Upto2Emp.ToString("###") + "</td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Upto2Hrs.ToString("###.##") + "</td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Upto2Amount.ToString("###.##") + "</td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Above2Emp.ToString("###") + "</td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Above2Hrs.ToString("###.##") + "</td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Above2Amount.ToString("###.##") + "</td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Amount.ToString("###.##") + "</td>");
                        ReportString.Append(" </tr>");
                    }

                    CompanyName = row["CompanyName"].ToString();

                    Upto2Emp = 0;
                    Upto2Hrs = 0;
                    Upto2Amount = 0;
                    Above2Emp = 0;
                    Above2Hrs = 0;
                    Above2Amount = 0;
                    Amount = 0;

                    ReportString.Append(" <tr style=' border-bottom: solid 2px #000000; border-Top: solid 2px #000000'> ");
                    ReportString.Append(" <td align='left' valign='top' ></td>");
                    ReportString.Append(" <td align='left' valign='top' style='text-align:left;font-weight: bold;' Colspan=8 >" + CompanyName + "</td>");
                    ReportString.Append(" </tr>");
                }

                Upto2Emp += row["Upto 2 Emp"].ToString() == "" ? 0 : float.Parse(row["Upto 2 Emp"].ToString());
                Upto2Hrs += row["Upto 2 Hrs"].ToString() == "" ? 0 : float.Parse(row["Upto 2 Hrs"].ToString());
                Upto2Amount += row["Upto 2 Amount"].ToString() == "" ? 0 : float.Parse(row["Upto 2 Amount"].ToString());
                Above2Emp += row["Above 2 Emp"].ToString() == "" ? 0 : float.Parse(row["Above 2 Emp"].ToString());
                Above2Hrs += row["Above 2 Hrs"].ToString() == "" ? 0 : float.Parse(row["Above 2 Hrs"].ToString());
                Above2Amount += row["Above 2 Amount"].ToString() == "" ? 0 : float.Parse(row["Above 2 Amount"].ToString());
                Amount += row["TotalAmount"].ToString() == "" ? 0 : float.Parse(row["TotalAmount"].ToString());

                TotalUpto2Emp += Upto2Emp;
                TotalUpto2Hrs += Upto2Hrs;
                TotalUpto2Amount += Upto2Amount;
                TotalAbove2Emp += Above2Emp;
                TotalAbove2Hrs += Above2Hrs;
                TotalAbove2Amount += Above2Amount;
                TotalAmount += Amount;

                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='left' valign='top' >" + count++ + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' onClick='OpenPopUp(\"" + row["ProdPremises"].ToString() + "\")' > <u>" + row["Location"].ToString() + " </u></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Upto 2 Emp"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Upto 2 Hrs"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Upto 2 Amount"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Above 2 Emp"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Above 2 Hrs"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Above 2 Amount"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["TotalAmount"].ToString() + "</td>");
                ReportString.Append(" </tr>");
            }

            ReportString.Append(" <tr> ");
            ReportString.Append(" <td align='left' valign='top' ></td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:left;font-weight: bold;' > Total </td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Upto2Emp.ToString("###") + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Upto2Hrs.ToString("###.##") + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Upto2Amount.ToString("###.##") + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Above2Emp.ToString("###") + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Above2Hrs.ToString("###.##") + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Above2Amount.ToString("###.##") + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Amount.ToString("###.##") + "</td>");
            ReportString.Append(" </tr>");

            ReportString.Append(" <tr> ");
            ReportString.Append(" <td align='left' valign='top' ></td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:left;font-weight: bold;' > Grand Total </td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;'>" + TotalUpto2Emp.ToString("###") + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;'>" + TotalUpto2Hrs.ToString("###.##") + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;'>" + TotalUpto2Amount.ToString("###.##") + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;'>" + TotalAbove2Emp.ToString("###") + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;'>" + TotalAbove2Hrs.ToString("###.##") + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;'>" + TotalAbove2Amount.ToString("###.##") + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;'>" + TotalAmount.ToString("###.##") + "</td>");
            ReportString.Append(" </tr>");

        }

        ReportString.Append(" </tbody></table>");
        return ReportString.ToString();
    }

    public static string BindReportDetail(string ProdPremises, string FromDate, string ToDate, string Compcode, string LoginName, string Status, string EmpCode, string chkAll, string ReportType)
    {
        StringBuilder ReportString = new StringBuilder();
        string str = "";

        str = "Sp_AttDate '" + ProdPremises + "','" + FromDate + "','" + ToDate + "','','" + LoginName + "','" + LoginName + "','" + Status + "','" + EmpCode + "','" + chkAll + "'," + ReportType + "";
        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        DataTable dt = ds.Tables[0];

        ReportString.Append(" <table id='MainTable' width='1180px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 10.2px Tahoma; border-collapse: collapse;'>");
        ReportString.Append(" <thead><tr><td align='center'  style='border: 2px solid ;font-size: 14px;' colspan=16>  <b style=''>  Report (" + ProdPremises + ") </b> <b> as on </b> " + FromDate + "</td></tr>");

        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'></td>");
        ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'>Department</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Strength</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Present</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H1</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H2</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H3</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H4</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H5</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H6</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H7</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H8</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H9</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>>= 10</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>TOTAL PERSONS</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>TOTAL HRS</td>");
        ReportString.Append(" </tr> </thead> <tbody>");

        if (dt.Rows.Count > 0)
        {
            int count = 1;
            foreach (DataRow row in dt.Rows)
            {
                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='left' valign='top' >" + count++ + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' onClick='OpenPopUp(\"" + row["DEPARTMENT_NAME"].ToString() + "\")' > <u>" + row["DEPARTMENT_NAME"].ToString() + " </u></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Strength"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["PresentValue"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["1"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["2"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["3"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["4"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["5"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["6"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["7"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["8"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["9"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["HRS >= 10"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["TOT (OT) PERSONS"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["TOT (OT) HRS"].ToString() + "</td>");
                ReportString.Append(" </tr>");
            }

            ReportString.Append(" <tr> ");
            ReportString.Append(" <td valign='top' ></td>");
            ReportString.Append(" <td valign='top' style='text-align:left' > Total </td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum(Strength)", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum(PresentValue)", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([1])", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([2])", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([3])", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([4])", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([5])", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([6])", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([7])", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([8])", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([9])", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([HRS >= 10])", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([TOT (OT) PERSONS])", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([TOT (OT) HRS])", "").ToString() + "</td>");
            ReportString.Append(" </tr>");
        }
        ReportString.Append(" </tbody></table>");

        if (ds.Tables[1].Rows.Count > 0)
            ReportString.Append("@*" + ds.Tables[1].Rows[0]["Cnt"]);

        return ReportString.ToString();
    }

    public static string BindReportGroupDate(string ProdPremises, string FromDate, string ToDate, string Compcode, string LoginName, string Status, string EmpCode, string chkAll, string ReportType)
    {
        StringBuilder ReportString = new StringBuilder();
        string str = "";

        str = "Sp_AttDate '" + ProdPremises + "','" + FromDate + "','" + ToDate + "','','" + LoginName + "','" + LoginName + "','" + Status + "','" + EmpCode + "','" + chkAll + "'," + ReportType + "";
        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        DataTable dt = ds.Tables[0];

        string strHead = "";

        if (EmpCode != "")
            strHead = " " + EmpCode + " ( " + ds.Tables[1].Rows[0]["EmployeeName"].ToString() + " )";

        ReportString.Append(" <table id='MainTable' width='1180px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 10.2px Tahoma; border-collapse: collapse;'>");
        ReportString.Append(" <thead><tr><td align='center'  style='border: 2px solid ;font-size: 14px;' colspan=16>  <b style=''>  Report (" + ProdPremises + ") </b> <b> as on </b> " + FromDate + "</td></tr>");

        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'></td>");
        ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'>Department</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Strength</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Present</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H1</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H2</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H3</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H4</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H5</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H6</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H7</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H8</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H9</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>>= 10</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>TOTAL PERSONS</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>TOTAL HRS</td>");
        ReportString.Append(" </tr> </thead> <tbody>");

        if (dt.Rows.Count > 0)
        {
            int count = 1;
            string DEPARTMENT_NAME = "";
            foreach (DataRow row in dt.Rows)
            {

                if (DEPARTMENT_NAME != row["DEPARTMENT_NAME"].ToString())
                {
                    count = 1;
                    ReportString.Append(" <tr> ");
                    ReportString.Append(" <td Colspan=16  style='font-weight: bold;'> ");
                    ReportString.Append(row["DEPARTMENT_NAME"].ToString() + strHead);
                    ReportString.Append(" </td> ");
                    ReportString.Append(" </tr> ");
                    DEPARTMENT_NAME = row["DEPARTMENT_NAME"].ToString();
                }

                DEPARTMENT_NAME = row["DEPARTMENT_NAME"].ToString();
                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='left' valign='top' >" + count++ + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' onClick='OpenDatePopUp(\"" + Convert.ToDateTime(row["DateOffice"]).ToString("dd-MMM-yyyy") + "\")' > <u>" + Convert.ToDateTime(row["DateOffice"]).ToString("dd-MMM-yyyy") + " </u></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Strength"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["PresentValue"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["1"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["2"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["3"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["4"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["5"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["6"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["7"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["8"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["9"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["HRS >= 10"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["TOT (OT) PERSONS"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["TOT (OT) HRS"].ToString() + "</td>");
                ReportString.Append(" </tr>");
            }

            ReportString.Append(" <tr> ");
            ReportString.Append(" <td valign='top' ></td>");
            ReportString.Append(" <td valign='top' style='text-align:left' > Total </td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum(Strength)", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum(PresentValue)", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([1])", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([2])", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([3])", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([4])", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([5])", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([6])", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([7])", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([8])", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([9])", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([HRS >= 10])", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([TOT (OT) PERSONS])", "").ToString() + "</td>");
            ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([TOT (OT) HRS])", "").ToString() + "</td>");
            ReportString.Append(" </tr>");
        }
        ReportString.Append(" </tbody></table>");

        if (ds.Tables[1].Rows.Count > 0)
            ReportString.Append("@*" + ds.Tables[1].Rows[0]["Cnt"]);

        return ReportString.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string Login(string Username, string Password)
    {
        string Lastchar = Password.Substring(Password.Length - 1, 1);

        string ret = "1";
        if (Lastchar == "*")
        {
            ret = "2";
            Password = Password.Substring(0, Password.Length - 1);
        }

        Globle a = new Globle();
        DataTable dt = CommonFunction.GetLoginDtls(Username, Username.ToUpper() == "AJAYGUPTA" ? a.Encrypt(Password) : Password);

        if (dt.Rows.Count == 0)
            ret = "0";

        return ret;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string ProdPremises, string FromDate, string ToDate, string ReportType, string Department
        , string Compcode, string LoginName, string Status, string EmpCode, string chkAll, string RType)
    {
        if (ReportType == "1")
        {
            if (Department != "")
                return BindReportEmployee(ProdPremises, FromDate, ToDate, Department, Compcode, LoginName, Status, EmpCode, chkAll, RType);
            else
            {
                if (FromDate == ToDate)
                    return BindReportDetail(ProdPremises, FromDate, ToDate, Compcode, LoginName, Status, EmpCode, chkAll, RType);
                else
                    return BindReportGroupDate(ProdPremises, FromDate, ToDate, Compcode, LoginName, Status, EmpCode, chkAll, RType);
            }
        }
        else
        {
            return BindReportSummary(ProdPremises, FromDate);
            //return BindReportDetail(KeyNumber, ProdPremises, FromDate, Todate);
        }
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
        dt = WService.GetPermissions("ProductionAttendance", LoginName);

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

}