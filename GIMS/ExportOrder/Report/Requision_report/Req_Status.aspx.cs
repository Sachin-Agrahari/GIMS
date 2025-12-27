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

public partial class ExportOrder_report_Requision_Req_Status : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string LoginCompCode = "", LoginCompname = "", LoginUserName = "", Company = "", Factory = "", SoftUserName = "", CompanyUnit = ""
        , PurchaseType = "2", compname = "", UserId = "0", MatType = "F", Style = "0", KeyNo = "", Buyer = "0", UserGroupPremises = "", UserProfile = "";

        if (Session["CookieConnection"] != null)
        {
            LoginCompCode = Session["CookieConnection"].ToString();
            LoginCompname = System.Net.Dns.GetHostName() + "-" + Request.UserHostAddress;
            Company = Session["CompanyID"].ToString();
            Factory = Session["PrmisesID"].ToString();
            SoftUserName = Session["LoginName"].ToString();
            LoginUserName = Environment.UserName;

            compname = Session["CompanyName"].ToString();
            CompanyUnit = Session["CompanyUnit"].ToString();
            UserId = Session["UID"].ToString();

            if (Request.QueryString["PurchaseType"] != null)
                PurchaseType = Request.QueryString["PurchaseType"].ToString();

            if (Request.QueryString["MatType"] != null)
                MatType = Request.QueryString["MatType"].ToString();

            if (Request.QueryString["Style"] != null)
                Style = Request.QueryString["Style"].ToString();

            if (Request.QueryString["KeyNo"] != null)
                KeyNo = Request.QueryString["KeyNo"].ToString();

            if (Request.QueryString["Buyer"] != null)
                Buyer = Request.QueryString["Buyer"].ToString();

            UserProfile = Session["UserProfile"].ToString();
            UserGroupPremises = Session["UserGroupPremises"].ToString().Replace("'", "");
        }


        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + LoginCompCode + "','" + LoginCompname
            + "','" + LoginUserName + "','" + Company + "' ,'" + Factory + "','" + SoftUserName + "' ,'" + PurchaseType
            + "' ,'" + UserId + "','" + MatType + "','" + compname + "' ,'" + CompanyUnit + "' ,'" + Style + "','" + KeyNo + "','" + Buyer
            + "','" + UserGroupPremises + "','" + UserProfile + "');", true);


    }

    #region Bind:Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindPremises(string Compcode, string UserGroupPremises)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strget = String.Empty;
            if (UserGroupPremises != null && UserGroupPremises != "")
                strget = "select  id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'  and id in (" + UserGroupPremises + ") order by [select] desc";
            else
                strget = "select  id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'   order by [select] desc";


            using (SqlCommand cmd = new SqlCommand(strget, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon user = new CCommon();
                    user.DataId = dtrow["Id"].ToString();
                    user.DataValue = dtrow["PREMISES"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Bind:Buyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindBuyer(string Premises, string Status, string DelExfact, string FDate, string TDate, string BuyerMerchant, string Compcode, string LoginUser, string UserProfile)
    {
        List<CCommon> details = new List<CCommon>();

        DataTable dt = new DataTable();
        if (UserProfile != "ADMIN")
        {
            dt = GetBuyerwiseDtls_DropDown(BuyerMerchant, LoginUser, Compcode, DelExfact, Status, FDate, TDate);
        }
        else
        {
            SqlParameter[] paramsToStore = new SqlParameter[6];

            paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
            paramsToStore[0].Value = Convert.ToInt32(BuyerMerchant);

            paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
            paramsToStore[1].Value = Premises;

            paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
            paramsToStore[2].Value = FDate;

            paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
            paramsToStore[3].Value = TDate;

            paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
            paramsToStore[4].Value = Convert.ToInt32(DelExfact);

            paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
            paramsToStore[5].Value = Convert.ToInt32(Status);

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectBuyerMarchant_ForWeb", paramsToStore).Tables[0];
        }


        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon user = new CCommon();

            user.DataId = dtrow["Id"].ToString();

            if (Convert.ToInt32(BuyerMerchant) == 0)
                user.DataValue = dtrow["Buyer"].ToString();
            else
                user.DataValue = dtrow["Marchant"].ToString();

            details.Add(user);
        }

        // }
        return details.ToArray();
    }

    public static DataTable GetBuyerwiseDtls_DropDown(string BuyerMerchant, string LoginUser, string Compcode, string DelExfact, string Status, string FDate, string TDate)
    {
        string Qry = "";
        string QryPendingStatus = "";
        string strget = "";
        if (BuyerMerchant == "0")
        {
            strget = "SELECT distinct buyer as Buyer,ID from tbl_BuyerWisePerformance where compcode='" + Compcode + "'  and Merchant like '" + LoginUser + "%'  and ";
        }
        else
        {
            strget = "SELECT distinct Merchant as Marchant from tbl_BuyerWisePerformance where compcode='" + Compcode + "' and Merchant like '" + LoginUser + "%' and ";

        }
        if (DelExfact == "0")
        {
            strget += " DATEADD(dd, 0, DATEDIFF(dd, 0, PCD))<=DATEADD(dd, 0, DATEDIFF(dd, 0, '" + TDate + "')) ";
            if (Status == "0")
            {
                Qry = Qry + " and (StatusShipped='Un Shipped' or StatusShipped='Partial') ";
            }
            else
            {
                Qry = Qry + " and (StatusShipped='Short Shipped' or StatusShipped='Shipped') ";
                strget += " and DATEADD(dd, 0, DATEDIFF(dd, 0, PCD)) >=DATEADD(dd, 0, DATEDIFF(dd, 0, '" + FDate + "')) ";
            }
        }
        else
        {
            strget += " DATEADD(dd, 0, DATEDIFF(dd, 0, first_delivery_date))<=DATEADD(dd, 0, DATEDIFF(dd, 0, '" + TDate + "')) ";
            if (Status == "0")
            {
                Qry = Qry + " and (StatusShipped='Un Shipped' or StatusShipped='Partial') ";
            }
            else
            {
                Qry = Qry + " and (StatusShipped='Short Shipped' or StatusShipped='Shipped') ";
                strget += " and DATEADD(dd, 0, DATEDIFF(dd, 0, first_delivery_date)) >= DATEADD(dd, 0, DATEDIFF(dd, 0, '" + FDate + "')) ";
            }
        }
        strget += "  " + Qry + QryPendingStatus;
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt;

    }

    #endregion
    #region Bind:Brand
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindBrand(string Premises, string Status, string DelExfact, string FDate, string TDate, string BuyerMerchant, string Compcode, string LoginUser, string UserProfile, string BuyerId)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();


        string str = "Select id,Brand  from Brand where buyer=" + BuyerId + "";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        //SqlParameter[] paramsToStore = new SqlParameter[7];

        //paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
        //paramsToStore[0].Value = Convert.ToInt32(BuyerMerchant);

        //paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
        //paramsToStore[1].Value = Premises;

        //paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
        //paramsToStore[2].Value = Convert.ToDateTime(FDate);


        //paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
        //paramsToStore[3].Value = Convert.ToDateTime(TDate);

        //paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
        //paramsToStore[4].Value = Convert.ToInt32(DelExfact);

        //paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
        //paramsToStore[5].Value = Convert.ToInt32(Status);

        //paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);
        //paramsToStore[6].Value = BuyerId;


        //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectBrandForBuyerWise_ForWeb", paramsToStore).Tables[0];

        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon Style = new CCommon();
            Style.DataId = dtrow["Id"].ToString();
            Style.DataValue = dtrow["brand"].ToString();
            details.Add(Style);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind:Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindStyle(string Premises, string Status, string DelExfact, string FDate, string TDate, string BuyerMerchant, string Compcode, string LoginUser, string UserProfile, string BuyerId, string Brand)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        SqlParameter[] paramsToStore = new SqlParameter[8];

        paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
        paramsToStore[0].Value = Convert.ToInt32(BuyerMerchant);

        paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
        paramsToStore[1].Value = Premises;

        paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
        paramsToStore[2].Value = Convert.ToDateTime(FDate);

        paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
        paramsToStore[3].Value = Convert.ToDateTime(TDate);

        paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
        paramsToStore[4].Value = Convert.ToInt32(DelExfact);

        paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
        paramsToStore[5].Value = Convert.ToInt32(Status);

        paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);

        paramsToStore[6].Value = BuyerId;

        paramsToStore[7] = new SqlParameter("@BrandID", SqlDbType.Int);
        paramsToStore[7].Value = Convert.ToInt32(Brand);


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectStyleForBuyerWise_ForWeb", paramsToStore).Tables[0];

        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon Style = new CCommon();
            Style.DataId = dtrow["Id"].ToString();
            Style.DataValue = dtrow["StyleNo"].ToString();
            details.Add(Style);
        }


        return details.ToArray();
    }
    #endregion
    #region Bind:Key  Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindKeyNumber(string Premises, string Status, string DelExfact, string FDate, string TDate, string BuyerMerchant, string Compcode, string LoginUser, string UserProfile, string BuyerId, string Brand, string Style)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        SqlParameter[] paramsToStore = new SqlParameter[9];

        paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
        paramsToStore[0].Value = Convert.ToInt32(BuyerMerchant);

        paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
        paramsToStore[1].Value = Premises;

        paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.VarChar);
        paramsToStore[2].Value = FDate;

        paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.VarChar);
        paramsToStore[3].Value = TDate;

        paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
        paramsToStore[4].Value = Convert.ToInt32(DelExfact);

        paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
        paramsToStore[5].Value = Convert.ToInt32(Status);

        paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);
        paramsToStore[6].Value = BuyerId;

        paramsToStore[7] = new SqlParameter("@BrandID", SqlDbType.Int);
        paramsToStore[7].Value = Convert.ToInt32(Brand);

        paramsToStore[8] = new SqlParameter("@Style", SqlDbType.NVarChar);
        paramsToStore[8].Value = Style;


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectKey_NumberForBuyerWise", paramsToStore).Tables[0];

        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon KeyDet = new CCommon();
            KeyDet.DataId = dtrow["Key_number"].ToString();
            KeyDet.DataValue = dtrow["Key_number"].ToString();
            details.Add(KeyDet);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind:Vendor
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindVendor(string Search, string KeyNumbers)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        string str = "";
        if (Search == "")
        {
            str = "Select top 5  P.Alias Vendor, P.id from po_fab PF Left Join PTY_MT P on PF.vendor=P.Id WHERE Order_type='BO' ";
            str += " and Pf.Key_Number in(Select item from dbo.split('" + KeyNumbers + "',',')) and P.Alias like '" + Search + "%' group by P.Alias, P.id order by P.Alias";
        }
        else
        {

            str = "Select  P.Alias Vendor, P.id from po_fab PF Left Join PTY_MT P on PF.vendor=P.Id WHERE Order_type='BO' ";
            str += " and Pf.Key_Number in(Select item from dbo.split('" + KeyNumbers + "',',')) and P.Alias like '" + Search + "%' group by P.Alias, P.id order by P.Alias";
        }

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon KeyDet = new CCommon();
            KeyDet.DataId = dtrow["id"].ToString();
            KeyDet.DataValue = dtrow["Vendor"].ToString();
            details.Add(KeyDet);
        }

        return details.ToArray();
    }
    #endregion
    #region Common Class
    public class CCommon
    {

        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
    #region Method : Globle Key Number Finder
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetKeyNumber(string Premises, string Status, string DelExfact, string FDate, string TDate, string BuyerMerchant, string Compcode, string LoginUser, string UserProfile, string BuyerId, string Brand, string Style, string Key_Number)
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
            cmd.Parameters.AddWithValue("@ShippedStatus", Status);
            //================================================================         
            cmd.Parameters.AddWithValue("@Premisses", Premises);
            //==================================================================
            cmd.Parameters.AddWithValue("@Date", TDate);

            if (DelExfact == "0")
                cmd.Parameters.AddWithValue("@DateFrom", FDate);
            else
                cmd.Parameters.AddWithValue("@DateFrom", null);
            //===================================================================
            // cmd.Parameters.AddWithValue("@IsPCD", 5);

            if (DelExfact == "0")
                cmd.Parameters.AddWithValue("@IsPCD", 3);
            else if (DelExfact == "1")
                cmd.Parameters.AddWithValue("@IsPCD", 2);

            //===================================================================
            cmd.Parameters.AddWithValue("@Buyer", BuyerId);
            //====================================================================
            if (Brand != "0")
                cmd.Parameters.AddWithValue("@Brand", Brand);
            else
                cmd.Parameters.AddWithValue("@Brand", "");
            //=====================================================================

            if (Style != "0")
                cmd.Parameters.AddWithValue("@Style", Style);
            else
                cmd.Parameters.AddWithValue("@Style", "");
            //======================================================================
            //if (Key_Number != "0")
            //    cmd.Parameters.AddWithValue("@Key_NUmber", Key_Number);
            //else
            cmd.Parameters.AddWithValue("@Key_NUmber", "");
            //=======================================================================

            cmd.Parameters.AddWithValue("@ProductionPremises", "");

            cmd.Parameters.AddWithValue("@Description", "");

            Key_Nos = cmd.ExecuteScalar().ToString();
            //if (Key_Nos == "")
            // {
            //    Key_Nos = Key_Number;
            // }
            con.Close();

        }
        catch
        {

        }
        return Key_Nos.TrimEnd(',');
    }
    #endregion
    #region Method : Globle Key Number Finder By Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetKeyNumberByStyle(string Style)
    {
        string Key_Nos = String.Empty;

        try
        {

            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("sp_SelectOnStyleEntering_ForWeb", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataTable dt = new DataTable();

            if (Style != "0")
                cmd.Parameters.AddWithValue("@Style", Style);
            else
                cmd.Parameters.AddWithValue("@Style", "");

            Key_Nos = cmd.ExecuteScalar().ToString();
            con.Close();

        }
        catch
        {

        }
        return Key_Nos.TrimEnd(',');
    }
    #endregion
    #region Method : BindReport

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string KeyNos, string MatID, string ColorId, string PrintID, string QualityId
        , string DelFromDate, string DelToDate, string SampleMerchant, string ProdMerchant, string Units, string Process
        , string PurchaseType, string POFromDate, string POToDate, string PONOFrom, string PONOTo, string ExpectedFromDate, string ExpectedToDate
        , string Vendor, string Status, string OrderType, string Sorting
        , string Premises, string ShippedStatus, string DelExfact, string FDate, string TDate, string BuyerMerchant, string BuyerId, string Brand, string Style
        , string POCoordinator, string ReqUserName, string MatType, string ReqdateFillter, string ReqNoFillter, string ExfactFillter
        , string Segment
        )
    {
        string str_CompCode = string.Empty;
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[38];


            paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
            if (KeyNos != "")
                paramsToStore[0].Value = KeyNos;
            else
                paramsToStore[0].Value = "";

            paramsToStore[1] = new SqlParameter("@MatType", SqlDbType.Char);
            paramsToStore[1].Value = MatType;

            paramsToStore[2] = new SqlParameter("@MatID", SqlDbType.Int);
            paramsToStore[2].Value = (MatID == "" ? "0" : MatID);

            paramsToStore[3] = new SqlParameter("@ColorId", SqlDbType.Int);
            paramsToStore[3].Value = (ColorId == "" ? "0" : ColorId);

            paramsToStore[4] = new SqlParameter("@Type_PrintID", SqlDbType.Int);
            paramsToStore[4].Value = (PrintID == "" ? "0" : PrintID);

            paramsToStore[5] = new SqlParameter("@SizeQualityId", SqlDbType.Int);
            paramsToStore[5].Value = (QualityId == "" ? "0" : QualityId);

            paramsToStore[6] = new SqlParameter("@DelFromDate", SqlDbType.VarChar);
            paramsToStore[6].Value = DelFromDate;

            paramsToStore[7] = new SqlParameter("@DelToDate", SqlDbType.VarChar);
            paramsToStore[7].Value = DelToDate;

            paramsToStore[8] = new SqlParameter("@SampleMerchant", SqlDbType.Int);
            paramsToStore[8].Value = (SampleMerchant == "" ? "0" : SampleMerchant);

            paramsToStore[9] = new SqlParameter("@ProdMerchant", SqlDbType.Int);
            paramsToStore[9].Value = (ProdMerchant == "" ? "0" : ProdMerchant);

            paramsToStore[10] = new SqlParameter("@Units", SqlDbType.NVarChar);
            paramsToStore[10].Value = Units;

            paramsToStore[11] = new SqlParameter("@Process", SqlDbType.NVarChar);
            paramsToStore[11].Value = Process;

            paramsToStore[12] = new SqlParameter("@Vendor", SqlDbType.Int);
            paramsToStore[12].Value = int.Parse((Vendor == "" ? "0" : Vendor));

            paramsToStore[13] = new SqlParameter("@PurchaseType", SqlDbType.Int);
            paramsToStore[13].Value = int.Parse((PurchaseType == "" ? "0" : PurchaseType));

            paramsToStore[14] = new SqlParameter("@POFromDate", SqlDbType.VarChar);
            paramsToStore[14].Value = POFromDate;

            paramsToStore[15] = new SqlParameter("@POToDate", SqlDbType.VarChar);
            paramsToStore[15].Value = POToDate;

            paramsToStore[16] = new SqlParameter("@PONOFrom", SqlDbType.VarChar);
            paramsToStore[16].Value = PONOFrom;

            paramsToStore[17] = new SqlParameter("@PONOTo", SqlDbType.VarChar);
            paramsToStore[17].Value = PONOTo;

            paramsToStore[18] = new SqlParameter("@ExpectedFromDate", SqlDbType.VarChar);
            paramsToStore[18].Value = ExpectedFromDate;

            paramsToStore[19] = new SqlParameter("@ExpectedToDate", SqlDbType.VarChar);
            paramsToStore[19].Value = ExpectedToDate;

            paramsToStore[20] = new SqlParameter("@Status", SqlDbType.Int);
            paramsToStore[20].Value = Status;

            paramsToStore[21] = new SqlParameter("@OrderType", SqlDbType.VarChar);
            paramsToStore[21].Value = OrderType;

            paramsToStore[22] = new SqlParameter("@Sorting", SqlDbType.VarChar);
            paramsToStore[22].Value = Sorting;

            paramsToStore[23] = new SqlParameter("@Premises", SqlDbType.VarChar);
            paramsToStore[23].Value = Premises;

            paramsToStore[24] = new SqlParameter("@ShippedStatus", SqlDbType.VarChar);
            paramsToStore[24].Value = ShippedStatus;

            paramsToStore[25] = new SqlParameter("@DelExfact", SqlDbType.VarChar);
            paramsToStore[25].Value = DelExfact;

            paramsToStore[26] = new SqlParameter("@FDate", SqlDbType.VarChar);
            paramsToStore[26].Value = FDate;

            paramsToStore[27] = new SqlParameter("@TDate", SqlDbType.VarChar);
            paramsToStore[27].Value = TDate;

            paramsToStore[28] = new SqlParameter("@BuyerMerchant", SqlDbType.VarChar);
            paramsToStore[28].Value = BuyerMerchant;

            paramsToStore[29] = new SqlParameter("@BuyerId", SqlDbType.VarChar);
            paramsToStore[29].Value = (BuyerId == "" ? "0" : BuyerId);

            paramsToStore[30] = new SqlParameter("@Brand", SqlDbType.VarChar);
            paramsToStore[30].Value = (Brand == "" ? "0" : Brand);

            paramsToStore[31] = new SqlParameter("@Style", SqlDbType.VarChar);
            paramsToStore[31].Value = (Style == "" ? "0" : Style);

            paramsToStore[32] = new SqlParameter("@POCoordinator", SqlDbType.VarChar);
            paramsToStore[32].Value = (POCoordinator == "" ? "0" : POCoordinator);

            paramsToStore[33] = new SqlParameter("@ReqUserName", SqlDbType.VarChar);
            paramsToStore[33].Value = ReqUserName;

            paramsToStore[34] = new SqlParameter("@ReqdateFillter", SqlDbType.VarChar);
            paramsToStore[34].Value = ReqdateFillter;

            paramsToStore[35] = new SqlParameter("@ReqNoFillter", SqlDbType.VarChar);
            paramsToStore[35].Value = ReqNoFillter;

            paramsToStore[36] = new SqlParameter("@ExfactFillter", SqlDbType.VarChar);
            paramsToStore[36].Value = ExfactFillter;

            paramsToStore[37] = new SqlParameter("@Segment", SqlDbType.VarChar);
            paramsToStore[37].Value = Segment;

            string StrArr = "";
            for (int i = 0; i < paramsToStore.Length; i++)
            {
                if (paramsToStore[i].SqlDbType == SqlDbType.Float || paramsToStore[i].SqlDbType == SqlDbType.Int)
                    StrArr += paramsToStore[i].SqlValue + ",";
                else
                    StrArr += "'" + paramsToStore[i].SqlValue + "',";
            }
            StrArr = "Ol_BindReqStatusReport " + StrArr;


            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Ol_BindReqStatusReport", paramsToStore).Tables[0];

        }
        catch
        {
        }

        if (MatType == "F")
            return CreateFabricReport(dt, ProdMerchant) + "@" + CreateFabricReportExport(dt, ProdMerchant);
        else {
            var strReport = CreateAccessoryReport(dt, ProdMerchant);
            return strReport + "@" + strReport;
        }
           
    
    }

    public static string CreateFabricReport(DataTable dt, string ProdMerchant)
    {
        StringBuilder StrRep = new StringBuilder();
        StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");
        StrRep.Append("<thead>");
        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th colspan='13' style='Font-size:bold;font-size:15px;'>Fabric Requisition Status Report</h>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>S.No</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;min-width:70px;'>Req.# & Date </th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Buyer</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Style</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Item</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Process</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Req.<br/>Qty.</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Unit</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>PO<br/>Qty</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;min-width:70px;'>PO#</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>PO Date</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Status</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Authorised By</th>");
        StrRep.Append("</tr>");
        StrRep.Append("</thead>");

        float TotalReqQty = 0;
        float TotalPO_Qty = 0;

        StrRep.Append("<tbody>");
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr style='height:25px;'>");
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;'>" + (i + 1) + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Req_No"].ToString() + "<br/>" + dt.Rows[i]["Req_date"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Buyer"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Style"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["MaterialName"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Process"].ToString() + "</td>");

            if (dt.Rows[i]["RowNumber"].ToString() == "1")
            {
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;' rowspan=" + dt.Rows[i]["GroupCnt"].ToString() + " >" + dt.Rows[i]["Req_Qty"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;' rowspan=" + dt.Rows[i]["GroupCnt"].ToString() + " >" + dt.Rows[i]["Units"].ToString() + "</td>");
                TotalReqQty += Convert.ToSingle(dt.Rows[i]["Req_Qty"].ToString());
            }
            else
            {
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;display:none;'></td>");
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;display:none;'></td>");
            }

            TotalPO_Qty += Convert.ToSingle(dt.Rows[i]["PO_Qty"].ToString());
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["PO_Qty"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["PO_NO"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["PO_date"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Status"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + (dt.Rows[i]["AuthorizedBy"].ToString() == "0" ? "" : dt.Rows[i]["AuthorizedBy"].ToString()) + "</td>");

            StrRep.Append("</tr>");


        }
        StrRep.Append("</tbody>");
        StrRep.Append("<tFooter>");
        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;min-width:70px;'></td");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'><b>Total</b></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'></td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>" + TotalReqQty + "</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'></td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>" + TotalPO_Qty + "</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;min-width:70px;'><b>Balance</b></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>" + (TotalReqQty - TotalPO_Qty )+ "</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'></td>");
        StrRep.Append("</tr>");
        StrRep.Append("</tFooter>");
        StrRep.Append("</table>");

        return StrRep.ToString();
    }

    public static string CreateFabricReportExport(DataTable dt, string ProdMerchant)
    {
        StringBuilder StrRep = new StringBuilder();
        StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");
        StrRep.Append("<thead>");
        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th colspan='13' style='Font-size:bold;font-size:15px;'>Fabric Requisition Status Report</h>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>S.No</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;min-width:70px;'>Req.#</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;min-width:70px;'>Date </th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Buyer</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Style</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Item</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Colour/Qualitiy</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Process</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Cuttable Width</th>");        
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Req.<br/>Qty.</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Unit</th>");        
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;min-width:70px;'>PO#</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>PO Date</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>PO<br/>Qty</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Status</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Authorised By</th>");
        StrRep.Append("</tr>");
        StrRep.Append("</thead>");

        float TotalReqQty = 0;
        float TotalPO_Qty = 0;

        StrRep.Append("<tbody>");
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr style='height:25px;'>");
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;'>" + (i + 1) + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Req_No"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Req_date"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Buyer"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Style"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Item"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["ColourPrint"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Process"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Width"].ToString() + "</td>");

            if (dt.Rows[i]["RowNumber"].ToString() == "1")
            {               
                TotalReqQty += Convert.ToSingle(dt.Rows[i]["Req_Qty"].ToString());
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;' rowspan=" + dt.Rows[i]["GroupCnt"].ToString() + "  >" + dt.Rows[i]["Req_Qty"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;' rowspan=" + dt.Rows[i]["GroupCnt"].ToString() + "  >" + dt.Rows[i]["Units"].ToString() + "</td>");
            }         
        

            TotalPO_Qty += Convert.ToSingle(dt.Rows[i]["PO_Qty"].ToString());
            
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["PO_NO"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["PO_date"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["PO_Qty"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Status"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + (dt.Rows[i]["AuthorizedBy"].ToString() == "0" ? "" : dt.Rows[i]["AuthorizedBy"].ToString()) + "</td>");

            StrRep.Append("</tr>");


        }
        StrRep.Append("</tbody>");

        StrRep.Append("<tFooter>");
        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;min-width:70px;'></td");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'><b>Total</b></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'></td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>" + TotalReqQty + "</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'></td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>" + TotalPO_Qty + "</td>");
        //StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;min-width:70px;'><b>Balance</b></td>");
        //StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>" + (TotalReqQty - TotalPO_Qty) + "</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'></td>");
        StrRep.Append("</tr>");
        StrRep.Append("</tFooter>");

        StrRep.Append("</table>");

        return StrRep.ToString();

    }

    public static string CreateAccessoryReport(DataTable dt, string ProdMerchant)
    {
        StringBuilder StrRep = new StringBuilder();

        StrRep.Append("<table id='Tblmain'  border='1' cellspacing='0' class='cell-border tblGD' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");

        StrRep.Append("<thead>");
        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th colspan='13' style='Font-size:bold;font-size:15px;'>Accessory Requisition Status Report</th>");
        //StrRep.Append("<th style='display:none;'></th>");
        //StrRep.Append("<th style='display:none;'></th>");
        //StrRep.Append("<th style='display:none;'></th>");
        //StrRep.Append("<th style='display:none;'></th>");
        //StrRep.Append("<th style='display:none;'></th>");
        //StrRep.Append("<th style='display:none;'></th>");
        //StrRep.Append("<th style='display:none;'></th>");
        //StrRep.Append("<th style='display:none;'></th>");
        //StrRep.Append("<th style='display:none;'></th>");
        //StrRep.Append("<th style='display:none;'></th>");
        //StrRep.Append("<th style='display:none;'></th>");
        //StrRep.Append("<th style='display:none;'></th>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th style='text-align:Right;vertical-align:top;font-weight:bold;'>S.No</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;'>Req.# & Date </th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;'>Buyer</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;'>Style</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;'>Item</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;'>Process</th>");
        StrRep.Append("<th style='text-align:Right;vertical-align:top;font-weight:bold;'>Req.Qty.</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;'>Unit</th>");
        StrRep.Append("<th style='text-align:Right;vertical-align:top;font-weight:bold;'>PO<br/>Qty</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;'>PO#</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;'>PO Date</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;'>Status</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;'>Authorised By</th>");
        StrRep.Append("</tr>");

        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");
        int cnt = 0;

        string ReqNO = "";
        string MaterialName = "";
        string Style = "";
        float TotalPO_Qty = 0, TotalReqQty = 0;

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr style='height:25px;'>");       

            if (ReqNO != dt.Rows[i]["Req_No"].ToString() || Style != dt.Rows[i]["Style"].ToString() || MaterialName != dt.Rows[i]["MaterialName"].ToString())
            {
                StrRep.Append("<td  style='text-align:center;'>" + ++cnt + "</td>");
                StrRep.Append("<td  style='text-align:left;'>" + dt.Rows[i]["Req_No"].ToString() + "<br/> " + dt.Rows[i]["Req_date"].ToString() + " </td>");
                StrRep.Append("<td  style='text-align:left;'>" + dt.Rows[i]["Buyer"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;'>" + dt.Rows[i]["Style"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;'>" + dt.Rows[i]["MaterialName"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;'>" + dt.Rows[i]["Process"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;'>" + dt.Rows[i]["Req_Qty"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;'>" + dt.Rows[i]["Units"].ToString() + "</td>");
                ReqNO = dt.Rows[i]["Req_No"].ToString();
                Style = dt.Rows[i]["Style"].ToString();
                MaterialName = dt.Rows[i]["MaterialName"].ToString();
                TotalReqQty += Convert.ToSingle(dt.Rows[i]["Req_Qty"].ToString());
            }
            else
            {
                StrRep.Append("<td  style='text-align:center;'></td>");
                StrRep.Append("<td  style='text-align:left;'> </td>");
                StrRep.Append("<td  style='text-align:left;'> </td>");
                StrRep.Append("<td  style='text-align:left;'> </td>");
                StrRep.Append("<td  style='text-align:left;'> </td>");
                StrRep.Append("<td  style='text-align:left;'> </td>");
                StrRep.Append("<td  style='text-align:right;'></td>");
                StrRep.Append("<td  style='text-align:left;'></td>");
            }

            TotalPO_Qty += Convert.ToSingle(dt.Rows[i]["PO_Qty"].ToString());

            StrRep.Append("<td  style='text-align:right;'>" + dt.Rows[i]["PO_Qty"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;'>" + dt.Rows[i]["PO_NO"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;'>" + dt.Rows[i]["PO_date"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;'>" + dt.Rows[i]["Status"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;'>" + dt.Rows[i]["AuthorizedBy"].ToString() + "</td>");

            StrRep.Append("</tr>");
        }

        StrRep.Append("</tbody>");


        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<td style='text-align:Right;vertical-align:top;font-weight:bold;'></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;'></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;'></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;'></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;'></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;'>Total</td>");
        StrRep.Append("<td style='text-align:Right;vertical-align:top;font-weight:bold;'>" + TotalReqQty + "</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;'></td>");
        StrRep.Append("<td style='text-align:Right;vertical-align:top;font-weight:bold;'>" + TotalPO_Qty + "</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;'><b>Balance</b></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;'>" + (TotalReqQty - TotalPO_Qty) + "</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;'></td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;'></td>");
        StrRep.Append("</tr>");

        StrRep.Append("</table>");

        //StrRep.Append("<table id='Tblmain'  border='1' cellspacing='0' class='cell-border tblGD' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");

        //StrRep.Append("<thead>");
        //StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        //StrRep.Append("<th colspan='13' style='Font-size:bold;font-size:15px;'>Accessory Requisition Status Report</h>");
        //StrRep.Append("</tr>");

        //StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        //StrRep.Append("<th style='text-align:Right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>S.No</th>");
        //StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;;min-width:70px;'>Req.# & Date </th>");        
        //StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Buyer</th>");
        //StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Style</th>");
        //StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;max-width:100px'>Item</th>");
        //StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Process</th>");
        //StrRep.Append("<th style='text-align:Right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Req.<br/>Qty.</th>");
        //StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Unit</th>");
        //StrRep.Append("<th style='text-align:Right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>PO<br/>Qty</th>");
        //StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>PO#</th>");
        //StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>PO Date</th>");
        //StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Status</th>");
        //StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Authorised By</th>");
        //StrRep.Append("</tr>");

        //StrRep.Append("</thead>");
        //StrRep.Append("<tbody>");
        //int cnt = 0;

        //string ReqNO = "";
        //string MaterialName = "";
        //string Style = "";
        //for (int i = 0; i < dt.Rows.Count; i++)
        //{
        //    StrRep.Append("<tr style='height:25px;'>");            

        //    if (ReqNO != dt.Rows[i]["Req_No"].ToString() || Style != dt.Rows[i]["Style"].ToString() || MaterialName != dt.Rows[i]["MaterialName"].ToString())
        //    {
        //        StrRep.Append("<td  style='text-align:center;font-size:12px;padding-left:2px;'>" + ++cnt + "</td>");
        //        StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Req_No"].ToString() + "<br/> " + dt.Rows[i]["Req_date"].ToString() + " </td>");
        //        StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Buyer"].ToString() + "</td>");
        //        StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Style"].ToString() + "</td>");
        //        StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["MaterialName"].ToString() + "</td>");
        //        StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Process"].ToString() + "</td>");
        //        StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Req_Qty"].ToString() + "</td>");
        //        StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Units"].ToString() + "</td>");
        //        ReqNO = dt.Rows[i]["Req_No"].ToString();
        //        Style = dt.Rows[i]["Style"].ToString();
        //        MaterialName = dt.Rows[i]["MaterialName"].ToString();
        //    }
        //    else
        //    {
        //        StrRep.Append("<td  style='text-align:center;font-size:12px;padding-left:2px;'></td>");
        //        StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'> </td>");
        //        StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'> </td>");
        //        StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'> </td>");
        //        StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'> </td>");
        //        StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'> </td>");
        //        StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;'></td>");
        //        StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'></td>");
        //    }

        //    StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["PO_Qty"].ToString() + "</td>");
        //    StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["PO_NO"].ToString() + "</td>");
        //    StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["PO_date"].ToString() + "</td>");
        //    StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Status"].ToString() + "</td>");
        //    StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["AuthorizedBy"].ToString() + "</td>");

        //    StrRep.Append("</tr>");          
        //}

        //StrRep.Append("</tbody>");

        //StrRep.Append("</table>");

        return StrRep.ToString();
    }
    #endregion
    #region Bind:Fabric
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindFabric(string Search, string KeyNumbers)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        string str = "";


        //if (Search == "")
        //{
        //    str = "Select top 10  F.ID,F.Fabric from Req_fab R Left Join Fabric F on R.Fabric=F.id ";
        //    str += " where R.Key_number in(select item from dbo.split('" + KeyNumbers + "',','))";
        //    str += " group by F.ID,F.Fabric order by F.Fabric";
        //}
        //else
        //{
        //    str = "Select  F.ID,F.Fabric from Req_fab R Left Join Fabric F on R.Fabric=F.id ";
        //    str += " where R.Key_number in(select item from dbo.split('" + KeyNumbers + "',',')) and F.Fabric like '" + Search + "%'";
        //    str += " group by F.ID,F.Fabric order by F.Fabric";
        //}

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon Style = new CCommon();
            Style.DataId = dtrow["Id"].ToString();
            Style.DataValue = dtrow["Fabric"].ToString();
            details.Add(Style);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind:Print
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindPrint(string Search, string KeyNumbers)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        string str = "";

        if (Search == "")
        {
            str = "Select top 10 P.ID,P.[Print] from Req_fab R Left Join [Print] P on R.[Print]=P.id ";
            str += " where R.Key_number in(select item from dbo.split('" + KeyNumbers + "',','))";
            str += " group by P.ID,P.[Print]  order by P.[Print] ";
        }
        else
        {
            str = "Select P.ID,P.[Print] from Req_fab R Left Join [Print] P on R.[Print]=P.id ";
            str += " where R.Key_number in(select item from dbo.split('" + KeyNumbers + "',',')) and P.[Print] like '" + Search + "%'";
            str += " group by P.ID,P.[Print]  order by P.[Print] ";
        }

        //  string str = "Select ID,[Print] from [Print] order by [Print]";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon Style = new CCommon();
            Style.DataId = dtrow["Id"].ToString();
            Style.DataValue = dtrow["Print"].ToString();
            details.Add(Style);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind:Colour
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindColour(string Search, string KeyNumbers)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        string str = "";
        if (str == " ")
        {
            str = "Select C.ID,C.Name from Req_fab R Left Join [Colour] C on Po.[Colour]=C.id ";
            str += " where R.Key_number in(select item from dbo.split('" + KeyNumbers + "',','))";
            str += " group by C.ID,C.Name order by C.Name ";
        }
        else
        {
            str = "Select C.ID,C.Name from Req_fab R Left Join [Colour] C on Po.[Colour]=C.id ";
            str += " where R.Key_number in(select item from dbo.split('" + KeyNumbers + "',',')) and C.Name like '" + Search + "%'";
            str += " group by C.ID,C.Name order by C.Name ";

        }

        // string str = "Select id,Name from Colour order by Name";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon Style = new CCommon();
            Style.DataId = dtrow["Id"].ToString();
            Style.DataValue = dtrow["Name"].ToString();
            details.Add(Style);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind:Quality
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindQuality(string Search, string KeyNumbers, string Fabric)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        string str = "";
        if (Search == "")
            str = "Select top 10 id,Quality from Quality where Fabric='" + Fabric + "' order by Quality";
        else
            str = "Select id,Quality from Quality where Fabric='" + Fabric + "' and Quality like '" + Search + "%' order by Quality";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon Style = new CCommon();
            Style.DataId = dtrow["Id"].ToString();
            Style.DataValue = dtrow["Quality"].ToString();
            details.Add(Style);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind:Process
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindProcess(string AllKeyNumbers)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        // string str = "Select Process_Type from Process where Active=1 order by Process_Type";
        string str = "Select Process Process_Type  from Req_fab where Key_Number in(select item from dbo.Split('" + AllKeyNumbers + "',',')) Group by Process order by Process ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon Style = new CCommon();
            Style.DataId = dtrow["Process_Type"].ToString();
            Style.DataValue = dtrow["Process_Type"].ToString();
            details.Add(Style);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind:Sampling Merchant
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindSamplingMerchant(string AllKeyNumbers)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        string str = " Select U.id,U.[User] Merchant from Export_Order EO ";
        str += " inner Join User_right U on Eo.Merchandiser=U.id where EO.key_number in(select item from dbo.split('" + AllKeyNumbers + "',',')) ";
        str += " Group by U.id,U.[User] order by U.[User]";


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon Style = new CCommon();
            Style.DataId = dtrow["id"].ToString();
            Style.DataValue = dtrow["Merchant"].ToString();
            details.Add(Style);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind:Prod. Merchant
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindProdMerchant(string AllKeyNumbers)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        string str = " Select U.id,U.[User] Merchant from Export_Order EO ";
        str += " Left Join User_right U on Eo.ProdMerchandiser=U.id where EO.key_number in(select item from dbo.split('" + AllKeyNumbers + "',',')) ";
        str += " Group by U.id,U.[User] order by U.[User]";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon Style = new CCommon();
            Style.DataId = dtrow["id"].ToString();
            Style.DataValue = dtrow["Merchant"].ToString();
            details.Add(Style);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind:PO coordinator
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindPoCoordiantor(string MatType)
    {
        string str = "";
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        if (MatType == "F")
        {
            str = " SELECT Id DataId,User_Display_Name DataValue FROM USER_RIGHT WHERE PO_Fab_COORDINATOR = 'TRUE' ";
            str += "    And Isnull(User_Display_Name,'') <> '' ORDER BY User_Display_Name  ";
        }
        else
        {
            str = " SELECT Id DataId,User_Display_Name DataValue FROM USER_RIGHT WHERE PO_Acc_COORDINATOR = 'TRUE' ";
            str += "    And Isnull(User_Display_Name,'') <> '' ORDER BY User_Display_Name  ";
        }


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon Style = new CCommon();
            Style.DataId = dtrow["DataId"].ToString();
            Style.DataValue = dtrow["DataValue"].ToString();
            details.Add(Style);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind:PO Req User
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindReqUserName(string MatType)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        string str = "";
        if (MatType == "F")
            str = " Select Add_UserName from Req_Fab group by Add_UserName order by Add_UserName";
        else
            str = " Select Add_UserName from Req_Acc group by Add_UserName order by Add_UserName";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon Style = new CCommon();
            Style.DataId = dtrow["Add_UserName"].ToString();
            Style.DataValue = dtrow["Add_UserName"].ToString();
            details.Add(Style);
        }

        return details.ToArray();
    }
    #endregion

}