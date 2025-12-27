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

public partial class ExportOrder_report_Fabric_Requirement_Fabric_ReqDetail : System.Web.UI.Page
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
    public static string BindReport(string LoginCompCode, string FromDate, string ToDate)
    {
        string str = string.Empty;
        DataTable dt = new DataTable();
        str = "Sp_FabricDetailReport '" + LoginCompCode + "','" + FromDate + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        return CreateFabricRequirementReport(dt, FromDate, ToDate);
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
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>S.No</h>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;min-width:70px;'>Req.# & Date </h>");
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
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Req_Qty"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Units"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["PO_Qty"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["PO_NO"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["PO_date"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Status"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + (dt.Rows[i]["AuthorizedBy"].ToString() == "0" ? "" : dt.Rows[i]["AuthorizedBy"].ToString()) + "</td>");

            StrRep.Append("</tr>");


        }
        StrRep.Append("</tbody>");

        StrRep.Append("</table>");

        return StrRep.ToString();
    }
    public static string CreateAccessoryReport(DataTable dt, string ProdMerchant)
    {
        StringBuilder StrRep = new StringBuilder();


        StrRep.Append("<table id='Tblmain'  border='1' cellspacing='0' class='cell-border tblGD' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");

        StrRep.Append("<thead>");
        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th colspan='13' style='Font-size:bold;font-size:15px;'>Accessory Requisition Status Report</h>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th style='text-align:Right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>S.No</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;;min-width:70px;'>Req.# & Date </th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Buyer</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Style</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;max-width:100px'>Item</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Process</th>");
        StrRep.Append("<th style='text-align:Right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Req.<br/>Qty.</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Unit</th>");
        StrRep.Append("<th style='text-align:Right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>PO<br/>Qty</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>PO#</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>PO Date</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Status</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Authorised By</th>");
        StrRep.Append("</tr>");

        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr style='height:25px;'>");
            StrRep.Append("<td  style='text-align:center;font-size:12px;padding-left:2px;'>" + (i + 1) + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Req_No"].ToString() + "<br/> " + dt.Rows[i]["Req_date"].ToString() + " </td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Buyer"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Style"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["MaterialName"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Process"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Req_Qty"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Units"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["PO_Qty"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["PO_NO"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["PO_date"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Status"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["AuthorizedBy"].ToString() + "</td>");

            StrRep.Append("</tr>");


        }

        StrRep.Append("</tbody>");

        StrRep.Append("</table>");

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
    public static string CreateFabricRequirementReport(DataTable dt, string FromDate, string ToDate)
    {
        StringBuilder StrRep = new StringBuilder();


        StrRep.Append("<table id='Tblmain'  border='1' cellspacing='0' class='cell-border tblGD' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");

        StrRep.Append("<thead>");
        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th colspan='14' style='Font-size:bold;font-size:15px;'>Fabric Details Required & Received Update  " + FromDate + " </h>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;min-width:60px;'>Style No</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;min-width:100px;'>Type Of Fabric </th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;min-width:80px;'>Colour</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:40px;'>Docket Qty</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:30px;'>Cutting<br/> Avg</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:40px;'>Fabric Reqd<br/>As Per Docket</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:40px;'>PO Qty</th>");
        StrRep.Append("<th style='text-align:Right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:40px;'>Today<br/>Recvd.</th>");
        StrRep.Append("<th style='text-align:Right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:40px;'>Total<br/>Recvd.</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:40px;'>PO Bal. Qty</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:40px;'>Hold/<br/>Reject</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:40px;'>Width</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;min-width:130px;'>Supplier Name</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;min-width:100px;'>Remarks</th>");
        StrRep.Append("</tr>");

        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");

        string BuyerGroup = "";
        for (int i = 0; i < dt.Rows.Count; i++)
        {


            if (BuyerGroup != dt.Rows[i]["BuyerName"].ToString())
            {
                StrRep.Append("<tr style='height:25px;'>");
                StrRep.Append("<td name='TdHide' style='text-align:left;font-size:12px;font-weight:bold;padding-left:2px;' Colspan=14 >" + dt.Rows[i]["BuyerName"].ToString() + "</td>");
                StrRep.Append("<td class='TdHide' style='text-align:left;font-size:12px;padding-left:2px;display:none'></td>");
                StrRep.Append("<td class='TdHide' style='text-align:left;font-size:12px;padding-left:2px;display:none'></td>");
                StrRep.Append("<td class='TdHide' style='text-align:left;font-size:12px;padding-left:2px;display:none'></td>");
                StrRep.Append("<td class='TdHide' style='text-align:right;font-size:12px;padding-left:2px;display:none'></td>");
                StrRep.Append("<td class='TdHide' style='text-align:right;font-size:12px;padding-left:2px;display:none'></td>");
                StrRep.Append("<td class='TdHide' style='text-align:right;font-size:12px;padding-left:2px;display:none'></td>");
                StrRep.Append("<td class='TdHide' style='text-align:right;font-size:12px;padding-left:2px;display:none'></td>");
                StrRep.Append("<td class='TdHide' style='text-align:right;font-size:12px;padding-left:2px;display:none'></td>");
                StrRep.Append("<td class='TdHide' style='text-align:right;font-size:12px;padding-left:2px;display:none'></td>");
                StrRep.Append("<td class='TdHide' style='text-align:right;font-size:12px;padding-left:2px;display:none'></td>");
                StrRep.Append("<td class='TdHide' style='text-align:right;font-size:12px;padding-left:2px;display:none'></td>");
                StrRep.Append("<td class='TdHide' style='text-align:right;font-size:12px;padding-left:2px;display:none'></td>");
                StrRep.Append("<td class='TdHide' style='text-align:left;font-size:12px;padding-left:2px;display:none'></td>");

                StrRep.Append("</tr>");
            }

            BuyerGroup = dt.Rows[i]["BuyerName"].ToString();

            try
            {

                StrRep.Append("<tr style='height:25px;'>");
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["StyleNo"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Fabric"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Colour"].ToString() + "</td>");

                float pcQy = float.Parse(dt.Rows[i]["pcQy"].ToString());
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;' onclick='BindChallanReport(\"" + dt.Rows[i]["Key_number"].ToString() + "\",\"" + dt.Rows[i]["FabricID"].ToString() + "\",\"" + dt.Rows[i]["PrintID"].ToString() + "\",\"" + dt.Rows[i]["COLOURID"].ToString() + "\",\"" + dt.Rows[i]["QUALITYID"].ToString() + "\");'  > <u> " + (pcQy == 0 ? "" : pcQy.ToString("#######")) + " </u></td>");

                float prd_Avg = float.Parse((dt.Rows[i]["prd_Avg"].ToString() == "" ? "0" : dt.Rows[i]["prd_Avg"].ToString()));
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'>" + (prd_Avg == 0 ? "" : prd_Avg.ToString("######0.00")) + "</td>");

                float RequiredQty = float.Parse((dt.Rows[i]["RequiredQty"].ToString() == "" ? "0" : dt.Rows[i]["RequiredQty"].ToString()));
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'>" + (RequiredQty == 0 ? "" : RequiredQty.ToString("#######")) + "</td>");



                string URL = "javascript:window.open('/TandAapproval/POStatusPopUp.aspx?KeyNumber=" + dt.Rows[i]["Key_Number"].ToString() + "";
                URL += "&MatId=" + dt.Rows[i]["FabricID"].ToString() + "&Colorid=" + dt.Rows[i]["ColourID"].ToString() + "&Print=" + dt.Rows[i]["PrintID"].ToString() + "&Quality=" + dt.Rows[i]["QualityID"].ToString() + "&Type=F&Size=0&AccType=0&Process=" + dt.Rows[i]["Process"].ToString() + "&Import='";

                float PO_qty = float.Parse((dt.Rows[i]["PO_qty"].ToString() == "" ? "0" : dt.Rows[i]["PO_qty"].ToString()));
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'><u> <a herf='#' onClick=\"" + URL + ",'POwindow','width=930,height=500,left=250,top=150,scrollbars=1')\" > " + (PO_qty == 0 ? " " : PO_qty.ToString("#######")) + " </a> </u></td>");

                float TodayGrn_qty = float.Parse((dt.Rows[i]["TodayGrn_qty"].ToString() == "" ? "0" : dt.Rows[i]["TodayGrn_qty"].ToString()));
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'>" + (TodayGrn_qty == 0 ? " " : TodayGrn_qty.ToString("#######")) + "</td>");


                URL = "javascript:window.open('/TandAapproval/ProcessFabricLaser.aspx?Style=&Key_Number=" + dt.Rows[i]["Key_Number"].ToString() + "";
                URL += "&Fab_ID=" + dt.Rows[i]["FabricID"].ToString() + "&ColorID=" + dt.Rows[i]["ColourID"].ToString() + "&PrintID=" + dt.Rows[i]["PrintID"].ToString() + "&QualityID=" + dt.Rows[i]["QualityID"].ToString() + "&MType=F&Size=0&AccType=0&Filter=GRN&Process=" + dt.Rows[i]["Process"].ToString() + "&Import=&Units='";

                float Grn_qty = float.Parse((dt.Rows[i]["Grn_qty"].ToString() == "" ? "0" : dt.Rows[i]["Grn_qty"].ToString()));
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'> <u> <a herf='#' onClick=\"" + URL + ",'POwindow','width=930,height=500,left=250,top=150,scrollbars=1')\" >  " + (Grn_qty == 0 ? " " : Grn_qty.ToString("#######")) + " </a> </u> </td>");

                float POBal = float.Parse((dt.Rows[i]["POBal"].ToString() == "" ? "0" : dt.Rows[i]["POBal"].ToString()));
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'>" + (POBal == 0 ? " " : POBal.ToString("#######")) + "</td>");

                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;'> </td>");
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'>" + dt.Rows[i]["width"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Supplier"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'></td>");

                StrRep.Append("</tr>");
            }
            catch
            {

            }

        }

        StrRep.Append("</tbody>");

        StrRep.Append("</table>");

        return StrRep.ToString();
    }

    #region Bind:Challan Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ChallanDetail(string Key_Number, string FabricID, string PrintID, string COLOURID, string QUALITYID)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();


        string str = "Select * from FABISSVIEWAvg where Key_Number ='" + Key_Number + "' and FabricID =" + FabricID + " and  PrintID =" + PrintID + " and COLOURID =" + COLOURID + " and QUALITYID =" + QUALITYID + "";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];



        CCommon userBlank = new CCommon();
        userBlank.DataId = "";
        userBlank.DataValue = "";
        details.Add(userBlank);

        StringBuilder StrRep = new StringBuilder();


        StrRep.Append("<table id='Tblmain'  border='1' cellspacing='0' class='cell-border tblGD' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");

        StrRep.Append("<thead>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;min-width:100px;'>Challan No </th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;min-width:100px;'>Challan Date</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:40px;'>Fabric</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:40px;'>Qty</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:40px;'>Avg.</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:40px;'>CPL %</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:40px;'>Lawyer Wastage</th>");
        StrRep.Append("<th style='text-align:Right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:40px;'>RequiredQty</th>");


        StrRep.Append("</tr>");

        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");

      //  string BuyerGroup = "";
        for (int i = 0; i < dt.Rows.Count; i++)
        {

            try
            {

                StrRep.Append("<tr style='height:25px;'>");
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Po_no"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["challandt"].ToString() + "</td>");

                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["fabdet"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["pcQy"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["prd_Avg"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["PP_CPL_Wastage"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["PP_CUT_Wastage"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["RequiredQty"].ToString() + "</td>");


                StrRep.Append("</tr>");
            }
            catch
            {

            }

        }

        StrRep.Append("</tbody>");

        StrRep.Append("</table>");

        return StrRep.ToString();
    }

    #endregion

}