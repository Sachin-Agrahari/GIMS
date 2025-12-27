using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Entry_Schiffli_Calculation_Schiffli : System.Web.UI.Page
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

            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadJsMethod('" + Compcode + "','" + UserGroupPremises + "','" + UserProfile + "','" + LoginName + "');", true);
        }
    }

    #region Bind "All Method" "DropDownList"
    #region Bind Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonC[] BindPremises(string GroupPremises)
    {

        DataTable dtPremises = new DataTable();
        List<CommonC> details = new List<CommonC>();
        string strget = String.Empty;
        if (GroupPremises != null && GroupPremises != "")
            strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'  and id in (" + GroupPremises + ") order by [select] desc";
        else
            strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'   order by [select] desc";
        dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];

        foreach (DataRow dtrow in dtPremises.Rows)
        {

            CommonC user = new CommonC();
            user.Id = dtrow["id"].ToString();
            user.Value = dtrow["PREMISES"].ToString();

            details.Add(user);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind Buyer Merchant
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonC[] BindBuyerMerchant(string UserProfile, string BuyerMer, string SelPremises, string DateFrom, string DateTo, string DateFilter, string ShippedStatus, string Compcode, string Login)
    {

        DataTable dtPremises = new DataTable();
        List<CommonC> details = new List<CommonC>();
        DataTable dtBuyer = new DataTable();

        //if (UserProfile.ToUpper() == "ADMIN")
        //{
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
        //}
        //else
        //{
        //    dtBuyer = GetBuyerwiseDtls_DropDown(Compcode, Login, DateFrom, DateTo, ShippedStatus, BuyerMer, DateFilter);
        //}
        foreach (DataRow dtrow in dtBuyer.Rows)
        {

            CommonC user = new CommonC();
            user.Id = dtrow["id"].ToString();
            user.Value = dtrow["Buyer"].ToString();

            details.Add(user);
        }

        return details.ToArray();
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
    public static CommonC[] BindBrand(string Compcode, string LoginName, string FromDate, string ToDate, string ShippedStatus, string SelBuyerMerch, string SelDates, string AllSelPremises, string AllBuyer)
    {

        List<CommonC> details = new List<CommonC>();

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

            CommonC user = new CommonC();
            user.Id = dtrow["id"].ToString();
            user.Value = dtrow["Brand"].ToString();

            details.Add(user);
        }

        return details.ToArray();
    }
    #endregion
    #region Bind Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonC[] BindStyle(string Compcode, string LoginName, string FromDate, string ToDate, string ShippedStatus, string SelBuyerMerch, string SelDates, string AllSelPremises, string AllBuyer, string Brand)
    {

        List<CommonC> details = new List<CommonC>();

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

            CommonC user = new CommonC();
            user.Id = dtrow["id"].ToString();
            user.Value = dtrow["STYLENO"].ToString();

            details.Add(user);
        }

        return details.ToArray();
    }

    #endregion
    #region Bind Key Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonC[] BindKeyNumber(string Compcode, string LoginName, string FromDate, string ToDate, string ShippedStatus, string SelBuyerMerch, string SelDates, string AllSelPremises, string AllBuyer, string Brand, string style)
    {

        List<CommonC> details = new List<CommonC>();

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

            CommonC user = new CommonC();
            user.Id = dtrow["Keyno_Orderdate"].ToString();
            user.Value = dtrow["Key_Number"].ToString();

            details.Add(user);
        }

        return details.ToArray();
    }

    #endregion
    #region Method : Globle Key Number Finder
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetKeyNumber(string Compcode, string LoginName, string FromDate, string ToDate, string ShippedStatus, string SelBuyerMerch, string SelDates, string AllSelPremises, string AllBuyer, string Brand, string style, string Key_number)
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
    public static string GetKeyNoStyleWise(string StyleNo)
    {
        StyleNo = StyleNo.Trim();

        string KeyString = string.Empty;
        string str = string.Empty;
        str = " Select  (Select EO.Key_NUmber +','   	 FROM    EXPORT_ORDER_DEtail  EO 	 LEFT  JOIN   STYLE S ON EO.STYLE = S.id  ";
        str += " where S.STYLENO Like '" + StyleNo + "%' and KEY_NUMBER not like '%SO%' and KEY_NUMBER not like '%JO%'";
        str += " Group By  EO.Key_NUmber  for xml path('')) as Key_Number";

        KeyString = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();


        return KeyString;
    }

    #endregion
    #region Bind Key Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ChekKeynumber(string KeyNumber)
    {

        string Keynumber = "";
        string str = "select isnull(Key_Number,0) Key_Number from SchiffilCalculation where Key_Number='" + KeyNumber + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            Keynumber = dt.Rows[0]["Key_Number"].ToString();
        }
        else
        {
            Keynumber = "0";
        }

        return Keynumber;

    }

    #endregion
    #endregion
    #region "Bind" "GRid"
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindSchiffil(string KeyNumber)
    {
        DataTable dt = null;
        string str = "Sp_Schiffli_Calculation '" + KeyNumber + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }
        return rows;
    }
    #endregion
    #endregion
    #region "All" "Common Class"
    public class CommonC
    {
        public string Id { get; set; }
        public string Value { get; set; }

    }
    #endregion

}
