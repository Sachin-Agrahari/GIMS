using GIMS.Models;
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

public partial class ExportOrder_Entry_OrderBreakup : System.Web.UI.Page
{

    #region Bind On Load Event
    GGWebService ggService = new GGWebService();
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
        string holdEnable = "0";
        string Stylecategory = "";
        string Key_number = "17-3039";
        string StyleId = "73255";
        string BoBreakup = "0";
        string CANCELLEDStyle = "0";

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

        string EditPCD = "0";
        if (BuyerId == "11614" || BuyerId == "13636" || BuyerId == "13637")
            EditPCD = "1";

        string strProject = " Select Count(*) from STYLE_SIZE_DELIVERY   where Key_number = '" + Key_number + "' and [STATUS] = 'Projected' ";
        strProject = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                        CommandType.Text, strProject).ToString();

        DataTable dtt = new DataTable();
        dtt = ggService.GetPermissions("ORDER BREAKUP", Username);
        DataView Permission = new DataView();
        Permission = dtt.DefaultView;
        Permission.RowFilter = "PermissionName = 'BOBREAKUP' ";
        if (Permission.Count > 0)
        {
            BoBreakup = "1";
        }

        Permission.RowFilter = "PermissionName = 'CANCELLED' ";
        if (Permission.Count > 0)
        {
            CANCELLEDStyle = "1";
        }

        DataView HoldEnable = new DataView();
        HoldEnable = dtt.DefaultView;
        HoldEnable.RowFilter = "PermissionName = 'HOLDENABLE' ";
        if (HoldEnable.Count > 0)
        {
            holdEnable = "1";
        }
        holdEnable = "0";
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + CompCode + "','" + Company + "','"
            + Factory + "','" + Username + "','" + Compname + "','" + Key_number + "','" + StyleId + "','" + dt.Rows[0]["Style_Category"].ToString()
            + "','" + BuyerId + "','" + StyleType + "','" + Del_term + "','" + SamePremises + "','" + MinDeliveryDate + "','" + EditPCD
            + "'," + strProject + "," + BoBreakup + "," + holdEnable + "," + CANCELLEDStyle + ");", true);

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
        // string str = "";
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

            str = "OL_SpBindDropDown '" + KeyNo + "','" + Fabric + "','" + SearchText + "'," + BindType + "";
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

    #region Get Max Exfactory Date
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
    #endregion

    #region Get Size
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetSizeDetail(string EDPNo)
    {
        string SizeHead = "";
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataTable Dt = new DataTable();
            str = " Select S.size_type,S.S1 Size1,S.S2 Size2,S.S3 Size3,S.S4 Size4,S.S5 Size5,S.S6 Size6,S.S7 Size7,S.S8 Size8,S.S9 Size9,S.S10 Size10 ";
            str += " ,S.S11 Size11,S.S12 Size12,S.S13 Size13,S.S14 Size14,S.S15 Size15,SSD.S1 ,SSD.S2 ,SSD.S3 ,SSD.S4 ,SSD.S5 ,SSD.S6 ,SSD.S7 ,SSD.S8 ,SSD.S9 ";
            str += " ,SSD.S10,SSD.S11,SSD.S12,SSD.S13,SSD.S14,SSD.S15 ";
            str += "   from  STYLE_SIZE_DELIVERY SSD Left Join SIZE_MA S on SSD.SIZE_TYPE = S.ID  where EDP_NUMBER = '" + EDPNo + "' ";
            Dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str).Tables[0];

            foreach (DataRow row in Dt.Rows)
            {
                SizeHead = "<table cellspacing='0' cellpadding='0' border='1' style='border-collapse: collapse; border-color: rgb(10, 10, 11); display: table; font-size: 13px; width: 48%; margin-top: 10px;'><tr>";
                SizeHead += "<td> " + row["size_type"].ToString() + "  </td> ";
                SizeHead += "<td> " + row["Size1"].ToString() + "  </td> ";
                SizeHead += "<td> " + row["Size2"].ToString() + "  </td> ";
                SizeHead += "<td> " + row["Size3"].ToString() + "  </td> ";
                if (row["Size4"].ToString() != "")
                    SizeHead += "<td> " + row["Size4"].ToString() + "  </td> ";
                if (row["Size5"].ToString() != "")
                    SizeHead += "<td> " + row["Size5"].ToString() + "  </td> ";
                if (row["Size6"].ToString() != "")
                    SizeHead += "<td> " + row["Size6"].ToString() + "  </td> ";
                if (row["Size7"].ToString() != "")
                    SizeHead += "<td> " + row["Size7"].ToString() + "  </td> ";
                if (row["Size8"].ToString() != "")
                    SizeHead += "<td> " + row["Size8"].ToString() + "  </td> ";
                if (row["Size9"].ToString() != "")
                    SizeHead += "<td> " + row["Size9"].ToString() + "  </td> ";
                if (row["Size10"].ToString() != "")
                    SizeHead += "<td> " + row["Size10"].ToString() + "  </td> ";
                if (row["Size11"].ToString() != "")
                    SizeHead += "<td> " + row["Size11"].ToString() + "  </td> ";
                if (row["Size12"].ToString() != "")
                    SizeHead += "<td> " + row["Size12"].ToString() + "  </td> ";
                if (row["Size13"].ToString() != "")
                    SizeHead += "<td> " + row["Size13"].ToString() + "  </td> ";
                if (row["Size14"].ToString() != "")
                    SizeHead += "<td> " + row["Size14"].ToString() + "  </td> ";
                if (row["Size15"].ToString() != "")
                    SizeHead += "<td> " + row["Size15"].ToString() + "  </td> </tr>";
                SizeHead += "<tr>";
                SizeHead += "<td>   </td> ";
                SizeHead += "<td> " + row["S1"].ToString() + "  </td> ";
                SizeHead += "<td> " + row["S2"].ToString() + "  </td> ";
                SizeHead += "<td> " + row["S3"].ToString() + "  </td> ";
                if (row["Size4"].ToString() != "")
                    SizeHead += "<td> " + row["S4"].ToString() + "  </td> ";
                if (row["Size5"].ToString() != "")
                    SizeHead += "<td> " + row["S5"].ToString() + "  </td> ";
                if (row["Size6"].ToString() != "")
                    SizeHead += "<td> " + row["S6"].ToString() + "  </td> ";
                if (row["Size7"].ToString() != "")
                    SizeHead += "<td> " + row["S7"].ToString() + "  </td> ";
                if (row["Size8"].ToString() != "")
                    SizeHead += "<td> " + row["S8"].ToString() + "  </td> ";
                if (row["Size9"].ToString() != "")
                    SizeHead += "<td> " + row["S9"].ToString() + "  </td> ";
                if (row["Size10"].ToString() != "")
                    SizeHead += "<td> " + row["S10"].ToString() + "  </td> ";
                if (row["Size11"].ToString() != "")
                    SizeHead += "<td> " + row["S11"].ToString() + "  </td> ";
                if (row["Size12"].ToString() != "")
                    SizeHead += "<td> " + row["S12"].ToString() + "  </td> ";
                if (row["Size13"].ToString() != "")
                    SizeHead += "<td> " + row["S13"].ToString() + "  </td> ";
                if (row["Size14"].ToString() != "")
                    SizeHead += "<td> " + row["S14"].ToString() + "  </td> ";
                if (row["Size15"].ToString() != "")
                    SizeHead += "<td> " + row["S15"].ToString() + "  </td> ";

                SizeHead += "<td><input type='button' id='BTNSizeBreakup' class='Button' value='Edit' onClick=OpenSizeBreakup() />  </td> </tr>";

                SizeHead += "</table>";
            }

        }
        return SizeHead;
    }
    #endregion

    #region Find PCD Days
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetPCDDays(string Compcode, int PCDType, string OrderQty, string KeyNo)
    {

        string str = "Select Sum(FIRST_QUANTITY) FIRST_QUANTITY from  STYLE_SIZE_DELIVERY where KEY_NUMBER = '" + KeyNo + "' and [STATUS] <> 'Cancelled' ";
        OrderQty = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        string CalDays = "0";
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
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
                Common.Avg_Rate = dtrow["Avg_Rate"].ToString();
                Common.ApproxRate = dtrow["Approx"].ToString();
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
        public string Avg_Rate { get; set; }
        public string ApproxRate { get; set; }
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
            str = "Select * from Export_Order_Detail where EDP_NUMBER = '" + Key_number + "-'+ isnull(replicate('0',2- LEN(" + EDPNO + ")),'') +cast(" + EDPNO + " as varchar(5))   ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            if (dt.Rows.Count > 0)
            {
               // str = " SELECT  Max(isnull(substring(EDP_NUMBER,Len(EDP_NUMBER)-1,Len(EDP_NUMBER)+1),0))+1 EDPNo  FROM   Export_Order_Detail   WHERE  Key_number='" + Key_number + "' ";
                str = " SELECT max(cast(REPLACE(EDP_Number,'" + Key_number + "-','0') as int) ) +1 EDPNo  FROM   Export_Order_Detail   WHERE  Key_number='" + Key_number + "' ";

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                             CommandType.Text, str).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    if (Convert.ToInt32(dt.Rows[0]["EDPNo"].ToString()) < 10)
                    {
                        FindEDPNumber =   dt.Rows[0]["EDPNo"].ToString();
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
        , string Company, string Factory, string Username, string Compname, string BuyerId, string OrderQty, string AvgPrice, string ApproxRate)
    {
        string ret = "0";
        General objGen = new General();
        int CntProject = 0, CntOther = 0;
        foreach (Grddata row in Grddata.ToList())
        {
            if (row.STATUS == "Projected")
                CntProject++;

            if (row.STATUS != "Projected")
                CntOther++;
        }

        if (CntProject > 0 && CntOther > 0)
        {
            return "Status Not Matched";
        }
        int StatusChange = 0;
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();
        using (SqlTransaction trans = conn.BeginTransaction())
        {
            try
            {
                string EODLogID = "0";
                string NewEODLogID = "0";
                string str = " ", style = "0";

                if (Key_number != "")
                {
                    str = "Sp_CreateExportOrder_OldLog '" + Key_number + "','OrderBreakup','" + Username + "'";
                    SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str);
                }

                str = " Select isnull(max(LogID),0)+1 from Export_Order_Detaillog ";
                EODLogID = SqlHelper.ExecuteScalar(trans, CommandType.Text, str).ToString();

                str = " Select isnull(max(TranNo),0)+1 from Export_order_LOG ";
                NewEODLogID = SqlHelper.ExecuteScalar(trans, CommandType.Text, str).ToString();

                str = "Sp_BOOrder_Log '" + Key_number + "','"+ NewEODLogID + "','Before','" + Username + "','"+ objGen.GetUserIP() + "','OrderBreakup'";
                SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString();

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
                        style = row.EDPNo;

                        SqlParameter[] paramsToStore = new SqlParameter[47];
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
                        paramsToStore[22].Value = row.BUYER_DELIVERY_DATE == "" ? row.SECOND_DELIVERY_DATE : row.BUYER_DELIVERY_DATE;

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

                        paramsToStore[41] = new SqlParameter("@LongDesc", SqlDbType.NVarChar);
                        paramsToStore[41].Value = row.LongDesc;

                        paramsToStore[42] = new SqlParameter("@RateConfirm_date", SqlDbType.NVarChar);
                        paramsToStore[42].Value = row.RateConfirm_date;

                        paramsToStore[43] = new SqlParameter("@NDCDate", SqlDbType.NVarChar);
                        paramsToStore[43].Value = row.NDCDate;

                        paramsToStore[44] = new SqlParameter("@StyleActSegments", SqlDbType.NVarChar);
                        paramsToStore[44].Value = row.StyleActSegments;

                        paramsToStore[45] = new SqlParameter("@PackingType", SqlDbType.NVarChar);
                        paramsToStore[45].Value = row.PackingType;

                        paramsToStore[46] = new SqlParameter("@FIRSTMODEPAYMENT", SqlDbType.NVarChar);
                        paramsToStore[46].Value = row.FIRSTMODEPAYMENT;

                        ret = SqlHelper.ExecuteScalar(trans, CommandType.StoredProcedure, "OL_SPFinalSaveOrderBreakup", paramsToStore).ToString();

                        if (row.LastStatus != row.STATUS && row.STATUS == "Cancelled")
                            StatusChange++;
                    }
                }

                string str1 = "Sp_AutoEDPSIzeBreakupwithration '" + Key_number + "'";
                ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str1).ToString();

                str1 = "update Export_ORder Set Avg_Rate = '" + AvgPrice + "',Approx = '" + ApproxRate + "' where Key_number = '" + Key_number + "'";
                ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str1).ToString();

                str = "Sp_BOOrder_Log '" + Key_number + "','" + NewEODLogID + "','After','" + Username + "','" + objGen.GetUserIP() + "','OrderBreakup'";
                SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString();

                if (Key_number != "")
                {
                    str = "GenerateBOMail '" + Key_number + "','" + Username + "','" + Key_number + "'";
                    SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str);
                }

              
                trans.Commit();

                if (StatusChange > 0)
                {
                    str = "  insert into Ol_Material_Requirement_Cancelled(Edp_Number, MatType, Fab_Acc_ID, Process, SizeID, ReqQty, P_CompCode, Key_Number, Fabric, Colour,[Print] ";
                    str += "     , Quality, P_Unit, C_Unit, Fit_Avg, Fit_CPL_Per, Fit_Wastage, Fit_Width, PP_Width, PP_Avg, FinalFabric, PP_CPL_Per, PP_Wastage, Accessory, AccType, OrderSize, Acc_Avg, PP_Remark, FF_Remark, LogID, DTTM) ";
                    str += " Select Edp_Number, MatType, Fab_Acc_ID, Process, SizeID, ReqQty, P_CompCode, Key_Number, Fabric, Colour,[Print], Quality, P_Unit, C_Unit, Fit_Avg, Fit_CPL_Per, Fit_Wastage, Fit_Width ";
                    str += " , PP_Width, PP_Avg, FinalFabric, PP_CPL_Per, PP_Wastage, Accessory, AccType, OrderSize, Acc_Avg, PP_Remark, FF_Remark, " + EODLogID + ", GETDATE() ";
                    str += " from Ol_Material_Requirement where Key_Number = '" + Key_number + "' ";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                    str = "  Sp_CompairReq '" + Key_number + "','F' ";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                }

                str = "Sp_Ol_UpdateBOMBreakup '" + Key_number + "'," + EODLogID + "";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


                str = "Sp_Ol_GenrateMaterialRequirment '" + Key_number + "','F'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                str = "Sp_Ol_GenrateMaterialRequirment '" + Key_number + "','A'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                str = " update ORDERWISE Set QUANTITY =( ";
                str += " Select sum(QUANTITY) from Export_Order_Detail EOD Inner Join STYLE_SIZE_DELIVERY SSD on SSD.EDP_NUMBER = EOD.EDP_NUMBER  ";
                str += " 	where SSD.[STATUS] <> 'Cancelled' and EOD.EDP_NUMBER = EOD.GROUP_NM ";
                str += "  and EOD.KEY_NUMBER = ORDERWISE.KEY_NO and EOD.Style= ORDERWISE.STYLE_NO)  where KEY_NO ='" + Key_number + "' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                str = " if( (Select Count(distinct ord_rate) from STYLE_SIZE_DELIVERY  where KEY_NUMBER = '" + Key_number + "') = 1) ";
                str += " begin ";
                str += " 	update STYLE_SIZE_DELIVERY Set ord_rate = (Select Avg_Rate  from EXPORT_ORDER  where KEY_NUMBER = '" + Key_number + "') where KEY_NUMBER = '" + Key_number + "' and Status <> 'Cancelled' ";
                str += " end";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


                str = " update Export_Order_Detaillog Set Edit = 1 where   KEY_NUMBER ='" + Key_number + "'and LogID =  " + EODLogID;
                str += " and EDP_NUMBER in ( ";
                str += "     Select EDP_NUMBER from ( ";
                str += "         Select KEY_NUMBER,EDP_NUMBER,STYLE,PONUMBER,COUNTRY,EXTRA_PER,Fabric,[PRINT],COLOUR,QUALTITY,QUANTITY,[TYPE],GROUP_NM,[DESCRIPTION],[GROUP] ";
                str += "             ,ENT_DATE,Id,width,QUOTA,Item_Number,long_fabric,long_description,KEY_NUMBER1,EDP_NUMBER1,KEY_NUMBER2,EDP_NUMBER2,group_nm1,orderBreak,CompCode,UnitId ";
                str += "             ,Store,Final_Quantity,MPremises,MKey_Number,MEdp_Number,Remarks,Canceldate,Count,GSM,Tube,Order_Dt,ORDER_DATE,Colour_Type	,HangerPack ";
                str += "         from Export_Order_Detail where KEY_NUMBER = '" + Key_number + "'";
                str += "         except ";
                str += "         Select KEY_NUMBER,EDP_NUMBER,STYLE,PONUMBER,COUNTRY,EXTRA_PER,Fabric,[PRINT],COLOUR,QUALTITY,QUANTITY,[TYPE],GROUP_NM,[DESCRIPTION],[GROUP] ";
                str += "             ,ENT_DATE,Id,width,QUOTA,Item_Number,long_fabric,long_description,KEY_NUMBER1,EDP_NUMBER1,KEY_NUMBER2,EDP_NUMBER2,group_nm1,orderBreak,CompCode,UnitId ";
                str += "             ,Store,Final_Quantity,MPremises,MKey_Number,MEdp_Number,Remarks,Canceldate,Count,GSM,Tube,Order_Dt,ORDER_DATE,Colour_Type,HangerPack	 ";
                str += "         from Export_Order_Detaillog  ";
                str += "         where LogID = " + EODLogID;
                str += "     ) A ";
                str += " ) ";

                str += " update Export_Order_Detaillog Set Edit = 1 where   KEY_NUMBER ='" + Key_number + "' and LogID = " + EODLogID;
                str += " and EDP_NUMBER in ( ";
                str += "     Select EDP_NUMBER from ( ";
                str += "     Select KEY_NUMBER,EDP_NUMBER,SIZE_TYPE,S1,S2,S3,S4,S5,S6,S7,S8,S9,S10,FIRST_DELIVERY_DATE,FIRST_MODE,FIRST_QUANTITY,SECOND_DELIVERY_DATE,SECOND_MODE,SECOND_QUANTITY ";
                str += "         ,PREMISES,STATUS,PARTIAL_QTY,Refrence_No,Shipped_Status,Shipped_Quantity,Shipped_Date,S11,S12,S13,S14,S15,shipped_mode,previous_mode,pcd,del_term,ord_rate ";
                str += "         ,transfer_Dt,BUYER_DELIVERY_DATE,Approx,CompCode,Curr_Rate,Ship_Rate,Vessel_Date,Cutof_Date,QC_Status,QC_Quantity,New_Ex_Factory,UnitId ";
                str += "         ,KEY_NUMBER100,EDP_NUMBER100,DC_Date,PD_Date,CD_SHEET,ACTUALDATE,ML_PlannedStitchingDt,EffPer_ML,ProdEndDt,SHIP_Destination,SHIP_Booking_No ";
                str += "         ,SHIP_Booking_Date,SHIP_Description,Ship_Colour,SHIP_Import,Ship_Remarks,Forward_Book_Date,Cancel_Dt,Cut_Qty,P_CompCode,Cancel_reason,Ship_CompCode ";
                str += "         ,End_PCD,T_CompCode,RateConfirm_date,NDCDate ";
                str += "     from STYLE_SIZE_DELIVERY where KEY_NUMBER = '" + Key_number + "' ";
                str += "     except ";
                str += "     Select KEY_NUMBER,EDP_NUMBER,SIZE_TYPE,S1,S2,S3,S4,S5,S6,S7,S8,S9,S10,FIRST_DELIVERY_DATE,FIRST_MODE,FIRST_QUANTITY,SECOND_DELIVERY_DATE,SECOND_MODE,SECOND_QUANTITY ";
                str += "         ,PREMISES,STATUS,PARTIAL_QTY,Refrence_No,Shipped_Status,Shipped_Quantity,Shipped_Date,S11,S12,S13,S14,S15,shipped_mode,previous_mode,pcd,del_term,ord_rate ";
                str += "         ,transfer_Dt,BUYER_DELIVERY_DATE,Approx,CompCode,Curr_Rate,Ship_Rate,Vessel_Date,Cutof_Date,QC_Status,QC_Quantity,New_Ex_Factory,UnitId ";
                str += "         ,KEY_NUMBER100,EDP_NUMBER100,DC_Date,PD_Date,CD_SHEET,ACTUALDATE,ML_PlannedStitchingDt,EffPer_ML,ProdEndDt,SHIP_Destination,SHIP_Booking_No ";
                str += "         ,SHIP_Booking_Date,SHIP_Description,Ship_Colour,SHIP_Import,Ship_Remarks,Forward_Book_Date,Cancel_Dt,Cut_Qty,P_CompCode,Cancel_reason,Ship_CompCode ";
                str += "         ,End_PCD,T_CompCode,RateConfirm_date,NDCDate ";
                str += "     from STYLE_SIZE_DELIVERYlog  ";
                str += "     where LogID = " + EODLogID;
                str += "     ) A ";
                str += " ) ";

                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);




                conn.Close();
                ret = "Record Saved successfully ! ";
            }
            catch(Exception e)
            {
                trans.Rollback();
                conn.Close();
                ret = e.Message;// "Some Error";
            }
        }

        return ret.ToString();
    }

    public class Grddata
    {
        public string RateConfirm_date { get; set; }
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
        public string LongDesc { get; set; }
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
        public string NDCDate { get; set; }
        public string LastStatus { get; set; }
        public string StyleActSegments { get; set; }
        public string PackingType { get; set; }
        public string FIRSTMODEPAYMENT { get; set; }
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

    #region Change Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ChangeStyle(string KeyNo, string EdpNo, string StyleType, string Style)
    {
        string ret = "";
        string str = "Sp_ChangeStyle '" + KeyNo + "','" + EdpNo + "','" + StyleType + "','" + Style + "'";
        ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return ret;
    }
    #endregion

}


