using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_LeftOverMarking_LeftOverNew : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        GGWebService WService = new GGWebService();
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
            DataTable dtt = WService.GetPermissions("OCR", LoginName);
            DataView Dv = dtt.DefaultView;
            int OcrPending = 0;
            Dv.RowFilter = " PermissionName = 'ACTLEFTOVERUPDATION' ";
            OcrPending = Dv.Count == 0 ? 0 : 1;

          
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','" + UserGroupPremises
                + "','" + UserProfile + "','" + LoginName + "','" + OcrPending + "');", true);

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
        if (GroupPremises != null && GroupPremises != "")
            strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'  and id in (" + GroupPremises + ") order by [select] desc";
        else
            strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'   order by [select] desc";

        strget = " select id,PREMISES , CompCode from PREMISES where Work_Buyer ='Y' and CompCode in (select EO.CompCode from EXPORT_ORDER EO ";
        strget += " where EO.Job_Buyer ='B' and EO.ORDER_DATE > '01-Jan-2017') Order By 2 ";
        dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];

        PremisesNameDet user = new PremisesNameDet();
        user.Id = "0";
        user.PREMISES = "Select All / None";
        user.compcode = "Select All / None";
        details.Add(user);

        foreach (DataRow dtrow in dtPremises.Rows)
        {

            user = new PremisesNameDet();
            user.Id = dtrow["id"].ToString();
            user.PREMISES = dtrow["PREMISES"].ToString();
            user.compcode = dtrow["compcode"].ToString();
            details.Add(user);
        }

        return details.ToArray();
    }
    public class PremisesNameDet
    {
        public string Id { get; set; }
        public string PREMISES { get; set; }
        public string compcode { get; set; }

    }
    #endregion
    #region Bind Buyer Merchant
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static BuyerMerchantDet[] BindBuyerMerchant(string UserProfile, string BuyerMer, string SelPremises, string DateFrom, string DateTo, string DateFilter, string ShippedStatus, string Compcode, string Login)
    {

        DataTable dtPremises = new DataTable();
        List<BuyerMerchantDet> details = new List<BuyerMerchantDet>();
        DataTable dtBuyer = new DataTable();

        if (UserProfile.ToUpper() == "ADMIN")
        {
            SqlParameter[] paramsToStore = new SqlParameter[6];
            paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
            paramsToStore[0].Value = Convert.ToInt32(BuyerMer);
            paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
            paramsToStore[1].Size = 500;
            paramsToStore[1].Value = SelPremises;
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

    public static DataTable GetBuyerwiseDtls_DropDown(string Compcode, string LoginName, string FromDate, string ToDate, string ShippedStatus, string SelBuyerMerch, string SelDates)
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
    public static BrandNameDet[] BindBrand(string Compcode, string LoginName, string FromDate, string ToDate, string ShippedStatus, string SelBuyerMerch, string SelDates, string AllSelPremises, string AllBuyer)
    {

        List<BrandNameDet> details = new List<BrandNameDet>();

        SqlParameter[] paramsToStore = new SqlParameter[7];

        paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
        paramsToStore[0].Value = Convert.ToInt32(SelBuyerMerch);
        paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
        paramsToStore[1].Size = 500;
        paramsToStore[1].Value = AllSelPremises;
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
    public static StyleNameDet[] BindStyle(string Compcode, string LoginName, string FromDate, string ToDate, string ShippedStatus, string SelBuyerMerch, string SelDates, string AllSelPremises, string AllBuyer, string Brand)
    {

        List<StyleNameDet> details = new List<StyleNameDet>();

        SqlParameter[] paramsToStore = new SqlParameter[8];

        paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
        paramsToStore[0].Value = Convert.ToInt32(SelBuyerMerch);
        paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
        paramsToStore[1].Size = 500;
        paramsToStore[1].Value = AllSelPremises;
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
    public static KeyNumberNameDet[] BindKeyNumber(string Compcode, string LoginName, string FromDate, string ToDate, string ShippedStatus, string SelBuyerMerch, string SelDates, string AllSelPremises, string AllBuyer, string Brand, string style)
    {

        List<KeyNumberNameDet> details = new List<KeyNumberNameDet>();

        SqlParameter[] paramsToStore = new SqlParameter[9];

        paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
        paramsToStore[0].Value = Convert.ToInt32(SelBuyerMerch);
        paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
        paramsToStore[1].Size = 500;
        paramsToStore[1].Value = AllSelPremises;
        paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
        if (FromDate != "")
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

        paramsToStore[8] = new SqlParameter("@Style", SqlDbType.VarChar);
        paramsToStore[8].Value = style;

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
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> GetLeftOverData(string KeyNumber, int OcrPending)
    {
        DataTable dt = null;
        General objGen = new General();
        
        string str = "[sp_LeftOverFilterCase] '" + KeyNumber + "'";
        if(OcrPending == 1)
            str = "[sp_LeftOverFilterCase] '" + KeyNumber + "','" + objGen.GetLoginCompCode() + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        DataView Dv = dt.DefaultView;
        if (OcrPending == 1)
            Dv.RowFilter = " FabricLeftOverAmt > 0 or AccessoryLeftOverAmt > 0 ";

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;

        DataTable dtN = Dv.ToTable();

        foreach (DataRow dr in dtN.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dtN.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }

            rows.Add(row);
        }

        return rows;
    }
    #endregion
    #region Method : Globle Key Number Finder
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetKeyNumber(string Compcode, string LoginName, string FromDate, string ToDate, string ShippedStatus, string SelBuyerMerch
        , string SelDates, string AllSelPremises, string AllBuyer, string Brand, string style, string Key_number, int OcrPending)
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
            cmd.Parameters.AddWithValue("@Premisses", AllSelPremises);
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

            cmd.Parameters.AddWithValue("@ProductionPremises", "");

            cmd.Parameters.AddWithValue("@Description", "");
            cmd.Parameters.AddWithValue("@OcrPending", OcrPending);
            Key_Nos = cmd.ExecuteScalar().ToString();
            con.Close();

        }
        catch (Exception e)
        {

        }


        return Key_Nos.TrimEnd(',');
    }
    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string RefreshAcc(string KeyNumber)
    {
        string ret = "0";
        string strQuery = "";
        try
        {
            strQuery = " Sp_UpdateIssue_Acc '" + KeyNumber + "'  ";
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strQuery).ToString();
        }
        catch
        {
        }
        return ret;
    }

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

        Dv.RowFilter = "PermissionName = 'FABRICSUMMARY' ";
        Permision.FABRICSUMMARY = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = "PermissionName = 'ACCSUMMARY' ";
        Permision.ACCSUMMARY = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = "PermissionName = 'OCRREMARK' ";
        Permision.OCRRemark = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = " PermissionName = 'ARefresh' ";
        Permision.ARefresh = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = " PermissionName = 'SHIPPEDREMARK' ";
        Permision.SHIPPEDREMARK = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = " PermissionName = 'BUDGETING' ";
        Permision.Budgeting = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = " PermissionName = 'DEBITREMARK' ";
        Permision.DebitRemark = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = " PermissionName = 'KEYSETTING' ";
        Permision.KEYSETTING = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = " PermissionName = 'Production' ";
        Permision.Production = Dv.Count == 0 ? "0" : "1";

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
        public string FABRICSUMMARY { get; set; }
        public string ACCSUMMARY { get; set; }
        public string OCRRemark { get; set; }
        public string ARefresh { get; set; }
        public string Budgeting { get; set; }
        public string DebitRemark { get; set; }
        public string SHIPPEDREMARK { get; set; }
        public string KEYSETTING { get; set; }
        public string Production { get; set; }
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
    #region Remark Saving
    [WebMethod]
    // [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string SaveOCRRemark(string Key_Number, string Remark, string LoginName)
    {
        string ret = "0";

        string strQuery = "";
        try
        {
            strQuery = " if not exists (Select * from ol_OCR_Remark where Key_number='" + Key_Number + "')  ";
            strQuery += " Begin ";
            strQuery += "  insert into ol_OCR_Remark(Key_Number,Remark,UserName,DTTM) ";
            strQuery += " values('" + Key_Number + "','" + Remark + "','" + LoginName + "',getdate()) ";
            strQuery += " End  Else Begin";
            strQuery += "  Update ol_OCR_Remark set Remark='" + Remark + "',UserName='" + LoginName + "',DTTM=getdate() where Key_Number='" + Key_Number + "' ";
            strQuery += "  End";


            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strQuery).ToString();
        }
        catch
        {

        }


        return ret;
    }
    #endregion
}