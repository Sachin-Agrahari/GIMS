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
using Telerik.Web.UI;
public partial class ExportOrder_OrderBreakup_OrderSecondPO : System.Web.UI.Page
{

    #region Bind On Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
            return;
        }

        string Company = "0";
        string Factory = "0";
        string Username = "";
        string CompCode = "";
        string Compname = "";
        string BuyerId = "";
        string StyleType = "";
        string Del_term = "";
        string SamePremises = "0";
        string Stylecategory = "";
        string Key_number = "17-3039";
        string StyleId = "73255";
        Company = Session["CompanyID"].ToString();
        Factory = Session["PrmisesID"].ToString();
        Username = Session["LoginName"].ToString();
        Compname = HttpContext.Current.Request.UserHostAddress;
        CompCode = Session["CookieConnection"].ToString();

        Key_number = Request.QueryString["KeyNo"].ToString();
        StyleId = Request.QueryString["StyleId"].ToString();

        BuyerId = Request.QueryString["BuyerId"].ToString();
        StyleType = Request.QueryString["StyleType"].ToString();
        Del_term = Request.QueryString["Del_term"].ToString();

        DataTable dt = new DataTable();
        string str = "select Style_Category,Compcode from export_order where KEY_NUMBER ='" + Key_number + "' ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                        CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            if (dt.Rows[0]["CompCode"].ToString() == CompCode)
                SamePremises = "1";

            Stylecategory = dt.Rows[0]["Style_Category"].ToString();
        }

        string MinDeliveryDate = "01-10-2017";

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + CompCode + "','" + Company + "','"
            + Factory + "','" + Username + "','" + Compname + "','" + Key_number + "','" + StyleId + "','" + dt.Rows[0]["Style_Category"].ToString()
            + "','" + BuyerId + "','" + StyleType + "','" + Del_term + "','" + SamePremises + "','" + MinDeliveryDate + "');", true);


        if (!IsPostBack)
        {
        }
    }
    #endregion
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindmainGrid(string KeyNo, string StyleId)
    {
        DataTable dt = null;
     //   string str = "";
        SqlParameter[] paramsToStore = new SqlParameter[3];

        paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
        paramsToStore[0].Value = KeyNo;

        paramsToStore[1] = new SqlParameter("@StyleId", SqlDbType.NVarChar);
        paramsToStore[1].Value = StyleId;

        paramsToStore[2] = new SqlParameter("@StyleType", SqlDbType.NVarChar);
        paramsToStore[2].Value = "";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "OL_SP_MainOrderbreakup", paramsToStore).Tables[0];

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
    #region Bind Common Drop Down
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindCommonDropDown(string KeyNo, int BindType, string Fabric, string SearchText)
    {

        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();

            str = "OL_SpBindDropDownTest '" + KeyNo + "','" + Fabric + "','" + SearchText + "'," + BindType + "";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str);

            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataId = dtrow["DataId"].ToString();
                Common.DataValue = dtrow["DataValue"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }
    public class CCommon
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetMinEXFactDate(string EDPNo)
    {
        string CalDays = "0", CurrentDate = "";
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            str = " if exists(Select * from Export_Order_Detail where EDP_NUMBER = '" + EDPNo + "') ";
            str += " begin ";
            // str += " Select top 1 BoDelivery_Dt from stylecheck 		";

            str += "  Select case when DateDiff(dd,GEtDate(),FIRST_DELIVERY_DATE) <  (Select top 1 BoDelivery_Dt from stylecheck) ";
            str += " then DateDiff(dd,GEtDate(),FIRST_DELIVERY_DATE) Else (Select top 1 BoDelivery_Dt from stylecheck) end    ";
            str += " from STYLE_SIZE_DELIVERY where EDP_NUMBER = '" + EDPNo + "' ";

            str += " end	";
            str += " else ";
            str += " begin ";
            str += " 	Select 0 BoDelivery_Dt ";
            str += " end ";
            CalDays = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str).ToString();

            CurrentDate = DateTime.Now.AddMonths(-1).AddDays(int.Parse(CalDays)).ToString("dd-MM-yyyy");

            //CalDays = dt.Rows[0]["AddDays"].ToString();
        }
        return CurrentDate;
    }

    #region Find PCD Days
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetPCDDays(string Compcode, int PCDType, string OrderQty)
    {
        string CalDays = "0";
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataTable dt = new DataTable();
            str = "SELECT dbo.OL_FUN_GetPCDValues ('" + Compcode + "'," + PCDType + "," + OrderQty + ") as AddDays";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str).Tables[0];
            CalDays = dt.Rows[0]["AddDays"].ToString();
        }
        return CalDays;
    }
    #endregion
    #region Check Holidays
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckHoliday(string CheckDate)
    {
        BuyerOrder buyer_order = new BuyerOrder();
        string Ret = "0";
        Ret = buyer_order.ChkHoliday_Sunday(CheckDate).ToString();

        return Ret;
    }

    #endregion
    #region Max Buyer Rate
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetMaxBuyerRate(string Compcode, string BuyerId)
    {
        string OrdRate = "0";
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataTable dt = new DataTable();
            str = "SP_CheckBuyerOrderQty '" + BuyerId + "','" + Compcode + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str).Tables[0];
            OrdRate = dt.Rows[0]["Ord_rate"].ToString();
        }
        return OrdRate;
    }
    #endregion
    #region Get Header Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CHeader[] GetHeaderDetail(string Key_Number, int Style, string StyleType)
    {

        List<CHeader> details = new List<CHeader>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();

            str = "SP_OLGetGHeaderDetail '" + Key_Number + "'," + Style + " ,'" + StyleType + "'";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str);

            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CHeader Common = new CHeader();
                Common.Buyer = dtrow["Buyer"].ToString();
                Common.Style = dtrow["Style"].ToString();
                Common.OrderQty = dtrow["Order_Qty"].ToString();
                Common.CurrencyType = dtrow["CurrencyType"].ToString();
                Common.TypeName = dtrow["TypeName"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }
    public class CHeader
    {
        public string Buyer { get; set; }
        public string Style { get; set; }
        public string OrderQty { get; set; }
        public string CurrencyType { get; set; }
        public string TypeName { get; set; }
    }
    #endregion
    #region Max EDP No
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetMaxEDPNo(string Key_number, string EDPNO)
    {
        string FindEDPNumber = "";
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataTable dt = new DataTable();
            str = "Select * from Export_Order_Detail where EDP_NUMBER = '" + Key_number + "-'+ replicate('0',2- LEN(" + EDPNO + "))+cast(" + EDPNO + " as varchar(5))   ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            if (dt.Rows.Count > 0)
            {
                str = " SELECT  Max(isnull(substring(EDP_NUMBER,Len(EDP_NUMBER)-1,Len(EDP_NUMBER)+1),0))+1 EDPNo  FROM   Export_Order_Detail   WHERE  Key_number='" + Key_number + "' ";

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                             CommandType.Text, str).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    if (Convert.ToInt32(dt.Rows[0]["EDPNo"].ToString()) < 10)
                    {
                        FindEDPNumber = dt.Rows[0]["EDPNo"].ToString();
                    }
                    else
                    {
                        FindEDPNumber = dt.Rows[0]["EDPNo"].ToString();
                    }

                }
            }
            else
            {
                FindEDPNumber = EDPNO;
            }

        }
        return FindEDPNumber;
    }
    #endregion

    #region Save GridData
    [WebMethod]
    public static string SaveRecord(Grddata[] Grddata, string CompCode, string Key_number, string StyleId, string Style_Category, string StyleType
        , string Company, string Factory, string Username, string Compname, string BuyerId, string OrderQty)
    {
        string ret = "0";
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();
        using (SqlTransaction trans = conn.BeginTransaction())
        {

            try
            {
                string EODLogID = "0";
                string str = " Select isnull(max(LogID),0)+1 from Export_Order_Detaillog ";
                EODLogID = SqlHelper.ExecuteScalar(trans, CommandType.Text, str).ToString();

                foreach (Grddata row in Grddata.ToList())
                {

                    if (row.RowColor == "2")
                    {
                        str = " delete from Export_Order_Detail where EDP_NUMBER ='" + row.EDPNo + "' and KEY_NUMBER='" + Key_number + "' and compcode='" + CompCode + "'";
                        str += " delete from STYLE_SIZE_DELIVERY where EDP_NUMBER ='" + row.EDPNo + "' and KEY_NUMBER='" + Key_number + "' and compcode='" + CompCode + "'   Select 1";
                        ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString();
                    }
                    else
                    {

                        SqlParameter[] paramsToStore = new SqlParameter[41];
                        paramsToStore[0] = new SqlParameter("@EDP_Number", SqlDbType.NVarChar);
                        paramsToStore[0].Value = row.EDPNo;

                        paramsToStore[1] = new SqlParameter("@PO_No", SqlDbType.NVarChar);
                        paramsToStore[1].Value = row.PONo;

                        paramsToStore[2] = new SqlParameter("@Country", SqlDbType.NVarChar);
                        paramsToStore[2].Value = row.CountryID;

                        paramsToStore[3] = new SqlParameter("@Fabric", SqlDbType.NVarChar);
                        paramsToStore[3].Value = row.FabricID;

                        paramsToStore[4] = new SqlParameter("@Print", SqlDbType.NVarChar);
                        paramsToStore[4].Value = row.PrintID;

                        paramsToStore[5] = new SqlParameter("@Color", SqlDbType.NVarChar);
                        paramsToStore[5].Value = row.ColorID;

                        paramsToStore[6] = new SqlParameter("@Quality", SqlDbType.NVarChar);
                        paramsToStore[6].Value = row.QualityID;

                        paramsToStore[7] = new SqlParameter("@Desc", SqlDbType.NVarChar);
                        paramsToStore[7].Value = row.Desc;

                        paramsToStore[8] = new SqlParameter("@ExFactoryDate", SqlDbType.DateTime);
                        paramsToStore[8].Value = row.FIRST_DELIVERY_DATE;

                        paramsToStore[9] = new SqlParameter("@ExCountryDate", SqlDbType.DateTime);
                        paramsToStore[9].Value = row.SECOND_DELIVERY_DATE;

                        paramsToStore[10] = new SqlParameter("@Permises", SqlDbType.NVarChar);
                        paramsToStore[10].Value = row.PREMISES;

                        paramsToStore[11] = new SqlParameter("@Qty", SqlDbType.NVarChar);
                        paramsToStore[11].Value = row.Qty;

                        paramsToStore[12] = new SqlParameter("@Extra", SqlDbType.NVarChar);
                        paramsToStore[12].Value = row.ExtraPer;

                        paramsToStore[13] = new SqlParameter("@FirstMode", SqlDbType.NVarChar);
                        paramsToStore[13].Value = row.FIRST_MODE;

                        paramsToStore[14] = new SqlParameter("@FirstQty", SqlDbType.NVarChar);
                        paramsToStore[14].Value = 0;

                        paramsToStore[15] = new SqlParameter("@STATUS", SqlDbType.NVarChar);
                        paramsToStore[15].Value = row.STATUS;

                        paramsToStore[16] = new SqlParameter("@PartialShipQty", SqlDbType.NVarChar);
                        paramsToStore[16].Value = row.PARTIAL_QTY;

                        paramsToStore[17] = new SqlParameter("@CostingRef", SqlDbType.NVarChar);
                        paramsToStore[17].Value = row.Refrence_No;

                        paramsToStore[18] = new SqlParameter("@DlvTerms", SqlDbType.NVarChar);
                        paramsToStore[18].Value = row.del_term;

                        paramsToStore[19] = new SqlParameter("@OrderPrice", SqlDbType.NVarChar);
                        paramsToStore[19].Value = row.ord_rate;

                        paramsToStore[20] = new SqlParameter("@PreviousMode", SqlDbType.NVarChar);
                        paramsToStore[20].Value = row.previous_mode;

                        paramsToStore[21] = new SqlParameter("@PCD", SqlDbType.DateTime);
                        paramsToStore[21].Value = row.PCD;

                        paramsToStore[22] = new SqlParameter("@BuyerDel", SqlDbType.DateTime);
                        paramsToStore[22].Value = row.BUYER_DELIVERY_DATE;

                        paramsToStore[23] = new SqlParameter("@Type", SqlDbType.NVarChar);
                        paramsToStore[23].Value = row.TYPE;

                        paramsToStore[24] = new SqlParameter("@ShippedMode", SqlDbType.NVarChar);
                        paramsToStore[24].Value = row.shipped_mode;

                        paramsToStore[25] = new SqlParameter("@Store", SqlDbType.NVarChar);
                        paramsToStore[25].Value = row.StoreID;

                        paramsToStore[26] = new SqlParameter("@PriceType", SqlDbType.NVarChar);
                        paramsToStore[26].Value = row.Approx;


                        paramsToStore[27] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
                        paramsToStore[27].Value = Key_number;


                        paramsToStore[28] = new SqlParameter("@CompCode", SqlDbType.NVarChar);

                        paramsToStore[28].Value = CompCode;

                        paramsToStore[29] = new SqlParameter("@Style", SqlDbType.NVarChar);
                        paramsToStore[29].Size = 2000;
                        paramsToStore[29].Value = row.STYLE;


                        paramsToStore[30] = new SqlParameter("@Sets", SqlDbType.NVarChar);
                        paramsToStore[30].Value = 1;


                        paramsToStore[31] = new SqlParameter("@SetType", SqlDbType.NVarChar);
                        paramsToStore[31].Value = "PCS";

                        if (row.TYPE == "PCS")
                        {
                            paramsToStore[32] = new SqlParameter("@GROUP", SqlDbType.NVarChar);
                            paramsToStore[32].Value = "NO";
                        }
                        else
                        {
                            paramsToStore[32] = new SqlParameter("@GROUP", SqlDbType.NVarChar);
                            paramsToStore[32].Value = "YES";
                        }

                        paramsToStore[33] = new SqlParameter("@GROUP_NM", SqlDbType.NVarChar);
                        paramsToStore[33].Value = row.Group_Num;

                        paramsToStore[34] = new SqlParameter("@Total_Quantity", SqlDbType.NVarChar);
                        paramsToStore[34].Value = OrderQty;

                        paramsToStore[35] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                        paramsToStore[35].Value = Compname + "-" + HttpContext.Current.Request.UserHostAddress;

                        paramsToStore[36] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                        paramsToStore[36].Value = Username;

                        paramsToStore[37] = new SqlParameter("@PoType", SqlDbType.NVarChar);
                        paramsToStore[37].Value = (row.PO_TYPE.Trim() == "-Select-" ? "0" : row.PO_TYPE);

                        paramsToStore[38] = new SqlParameter("@PODate", SqlDbType.NVarChar);
                        paramsToStore[38].Value = (row.PO_Date == "" ? null : row.PO_Date);

                        paramsToStore[39] = new SqlParameter("@Styletype", SqlDbType.NVarChar);
                        paramsToStore[39].Value = StyleType;

                        paramsToStore[40] = new SqlParameter("@EODLogID", SqlDbType.NVarChar);
                        paramsToStore[40].Value = EODLogID;


                        ret = SqlHelper.ExecuteScalar(trans, CommandType.StoredProcedure, "OL_SPFinalSaveOrderBreakup", paramsToStore).ToString();
                    }


                }

                string str1 = "Sp_AutoEDPSIzeBreakupwithration '" + Key_number + "'";
                ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str1).ToString();

                trans.Commit();
                conn.Close();

            }
            catch
            {
                trans.Rollback();
                conn.Close();
            }
        }

        return ret.ToString();
    }

    public class Grddata
    {

        public string ChallanNo { get; set; }
        public string ChallanDate { get; set; }
        public string STYLENO { get; set; }
        public string EDPNo { get; set; }
        public string PONo { get; set; }
        public string Country { get; set; }
        public string Fabric { get; set; }
        public string Print { get; set; }
        public string Color { get; set; }
        public string Quality { get; set; }
        public string Desc { get; set; }
        public string Qty { get; set; }
        public string TYPE { get; set; }
        public string ExtraPer { get; set; }
        public string shipped_mode { get; set; }
        public string Store { get; set; }
        public string FIRST_DELIVERY_DATE { get; set; }
        public string FIRST_MODE { get; set; }
        public string FIRST_QUANTITY { get; set; }
        public string SECOND_DELIVERY_DATE { get; set; }
        public string PREMISES { get; set; }
        public string PARTIAL_QTY { get; set; }
        public string Refrence_No { get; set; }
        public string del_term { get; set; }
        public string ord_rate { get; set; }
        public string previous_mode { get; set; }
        public string PCD { get; set; }
        public string BUYER_DELIVERY_DATE { get; set; }
        public string STATUS { get; set; }
        public string CountryID { get; set; }
        public string FabricID { get; set; }
        public string PrintID { get; set; }
        public string ColorID { get; set; }
        public string STYLE { get; set; }
        public string RowColor { get; set; }
        public string QualityID { get; set; }
        public string Shipp_Stat { get; set; }
        public string StoreID { get; set; }
        public string Group_Num { get; set; }
        public string Approx { get; set; }
        public string PO_TYPE { get; set; }
        public string PO_Date { get; set; }
        public string TotalGrop_nm { get; set; }
        public string ProdQty { get; set; }
        public string RCcount { get; set; }
        public string RFcount { get; set; }
    }
    #endregion

    #region Bind Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Style[] BindStyle(string BuyerID, string FilterText, string KeyNO)
    {

        DataTable dt = new DataTable();
        List<Style> details = new List<Style>();

        SqlParameter[] paramsToStore = new SqlParameter[3];

        paramsToStore[0] = new SqlParameter("@BuyerID", SqlDbType.NVarChar);
        paramsToStore[0].Value = BuyerID;

        paramsToStore[1] = new SqlParameter("@FilterText", SqlDbType.NVarChar);
        paramsToStore[1].Value = FilterText;

        paramsToStore[2] = new SqlParameter("@KeyNO", SqlDbType.NVarChar);
        paramsToStore[2].Value = KeyNO;

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Ol_PopulateStyle", paramsToStore).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Style StyleDetail = new Style();
            StyleDetail.Id = dtrow["Id"].ToString();
            StyleDetail.StyleNo = dtrow["StyleNo"].ToString();
            details.Add(StyleDetail);
        }


        return details.ToArray();
    }
    public class Style
    {
        public string Id { get; set; }
        public string StyleNo { get; set; }
    }
    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ChangeStyle(string KeyNo, string EdpNo, string StyleType, string Style)
    {
        string ret = "";
        string str = "Sp_ChangeStyle '" + KeyNo + "','" + EdpNo + "','" + StyleType + "','" + Style + "'";
        ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return ret;
    }

}


