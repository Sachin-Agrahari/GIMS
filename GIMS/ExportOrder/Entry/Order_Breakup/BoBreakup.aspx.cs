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
public partial class ExportOrder_Entry_OrderBreakup_BoBreakup : System.Web.UI.Page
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
        string SamePremises = "0";
        string Key_number = "";
        string Buyer = "";
        string Style = "";
        string Qty = "";
        string Edp_Number = "";

        string STATUS = "";
        string FIRST_MODE = "";
        string ord_rate = "";

        Company = Session["CompanyID"].ToString();
        Factory = Session["PrmisesID"].ToString();
        Username = Session["LoginName"].ToString();
        Compname = HttpContext.Current.Request.UserHostAddress;
        CompCode = Session["CookieConnection"].ToString();
        Edp_Number = Request.QueryString["Edp_Number"].ToString();

        DataTable dt = new DataTable();
        string EdpQty = "Select EOD.KEY_NUMBER, P.Alias Buyer,S.STYLENO,EOD.QUANTITY,EOD.Compcode,SSD.STATUS,SSD.FIRST_MODE,SSD.ord_rate from Export_Order_Detail EOD ";
        EdpQty += " Left join STYLE_SIZE_DELIVERY SSD on SSD.EDP_NUMBER = EOD.EDP_NUMBER and SSD.CompCode = EOD.CompCode ";
        EdpQty += " Left join EXPORT_ORDER EO on EOD.KEY_NUMBER = EO.KEY_NUMBER and EOD.CompCode = EO.CompCode ";
        EdpQty += " Left Join Style S on EOD.STYLE = S.id ";
        EdpQty += " Left Join PTY_MT P on P.Id = EO.BUYER_NAME ";
        EdpQty += " where EOD.EDP_NUMBER ='" + Edp_Number + "' ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                        CommandType.Text, EdpQty).Tables[0];
        foreach (DataRow row in dt.Rows)
        {
            Key_number = row["KEY_NUMBER"].ToString();
            Buyer = row["Buyer"].ToString();
            Style = row["STYLENO"].ToString();
            Qty = row["QUANTITY"].ToString();
            if (CompCode == row["Compcode"].ToString())
            {
                SamePremises = "1";
            }

            STATUS = row["STATUS"].ToString();
            FIRST_MODE = row["FIRST_MODE"].ToString();
            ord_rate = row["ord_rate"].ToString();
        }


        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + CompCode + "','" + Company + "','"
            + Factory + "','" + Username + "','" + Compname + "','" + Key_number + "','" + Buyer + "','" + Style
            + "','" + Qty + "','" + SamePremises + "','" + Edp_Number + "','" + STATUS + "','" + FIRST_MODE + "','" + ord_rate + "');", true);

        if (!IsPostBack)
        {

        }
    }
    #endregion

    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindmainGrid(string Edp_Number)
    {
        DataTable dt = null;
      //  string str = "";
        SqlParameter[] paramsToStore = new SqlParameter[1];

        paramsToStore[0] = new SqlParameter("@Edp_Number", SqlDbType.NVarChar);
        paramsToStore[0].Value = Edp_Number;

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()
            , CommandType.StoredProcedure, "OL_SP_BObreakup", paramsToStore).Tables[0];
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
    public static SizeDetail[] GetSizeDetail(string EDPNo)
    {
        List<SizeDetail> details = new List<SizeDetail>();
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
                SizeDetail SD = new SizeDetail();
                SD.SizeType = row["size_type"].ToString();

                SD.SizeName1 = row["Size1"].ToString();
                SD.SizeName2 = row["Size2"].ToString();
                SD.SizeName3 = row["Size3"].ToString();
                SD.SizeName4 = row["Size4"].ToString();
                SD.SizeName5 = row["Size5"].ToString();
                SD.SizeName6 = row["Size6"].ToString();
                SD.SizeName7 = row["Size7"].ToString();
                SD.SizeName8 = row["Size8"].ToString();
                SD.SizeName9 = row["Size9"].ToString();
                SD.SizeName10 = row["Size10"].ToString();
                SD.SizeName11 = row["Size11"].ToString();
                SD.SizeName12 = row["Size12"].ToString();
                SD.SizeName13 = row["Size13"].ToString();
                SD.SizeName14 = row["Size14"].ToString();
                SD.SizeName15 = row["Size15"].ToString();

                //SD.SizeQty1 = row["S1"].ToString();
                //SD.SizeQty2 = row["S2"].ToString();
                //SD.SizeQty3 = row["S3"].ToString();
                //SD.SizeQty4 = row["S4"].ToString();
                //SD.SizeQty5 = row["S5"].ToString();
                //SD.SizeQty6 = row["S6"].ToString();
                //SD.SizeQty7 = row["S7"].ToString();
                //SD.SizeQty8 = row["S8"].ToString();
                //SD.SizeQty9 = row["S9"].ToString();
                //SD.SizeQty10 = row["S10"].ToString();
                //SD.SizeQty11 = row["S11"].ToString();
                //SD.SizeQty12 = row["S12"].ToString();
                //SD.SizeQty13 = row["S13"].ToString();
                //SD.SizeQty14 = row["S14"].ToString();
                //SD.SizeQty15 = row["S15"].ToString();

                details.Add(SD);
            }

        }
        return details.ToArray();
    }

    public class SizeDetail
    {
        public string SizeType { get; set; }

        public string SizeName1 { get; set; }
        public string SizeName2 { get; set; }
        public string SizeName3 { get; set; }
        public string SizeName4 { get; set; }
        public string SizeName5 { get; set; }
        public string SizeName6 { get; set; }
        public string SizeName7 { get; set; }
        public string SizeName8 { get; set; }
        public string SizeName9 { get; set; }
        public string SizeName10 { get; set; }
        public string SizeName11 { get; set; }
        public string SizeName12 { get; set; }
        public string SizeName13 { get; set; }
        public string SizeName14 { get; set; }
        public string SizeName15 { get; set; }

        public string SizeQty1 { get; set; }
        public string SizeQty2 { get; set; }
        public string SizeQty3 { get; set; }
        public string SizeQty4 { get; set; }
        public string SizeQty5 { get; set; }
        public string SizeQty6 { get; set; }
        public string SizeQty7 { get; set; }
        public string SizeQty8 { get; set; }
        public string SizeQty9 { get; set; }
        public string SizeQty10 { get; set; }
        public string SizeQty11 { get; set; }
        public string SizeQty12 { get; set; }
        public string SizeQty13 { get; set; }
        public string SizeQty14 { get; set; }
        public string SizeQty15 { get; set; }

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
    public static string GetMaxEDPNo(string EDPNO, string MaxEDP)
    {
        string FindEDPNumber = "";
        List<CCommon> details = new List<CCommon>();

        String NewEdp = "";
        if (Convert.ToInt32(MaxEDP) < 10)
        {
            NewEdp = EDPNO + "-0" + MaxEDP;
        }
        else
        {
            NewEdp = EDPNO + "-" + MaxEDP;
        }

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataTable dt = new DataTable();
            str = "Select * from BOBreakup where EDP_NUMBER_BREAKUP = '" + NewEdp + "' ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            if (dt.Rows.Count > 0)
            {
                str = "  Select isnull(Max(cast( Replace(EDP_NUMBER_BREAKUP,EDP_NUMBER+'-',0) as int)),0)+1 MaxNo from BOBreakup where EDP_NUMBER = '" + EDPNO + "' ";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                             CommandType.Text, str).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    if (Convert.ToInt32(dt.Rows[0]["MaxNo"].ToString()) < 10)
                    {
                        FindEDPNumber = "0" + dt.Rows[0]["MaxNo"].ToString();
                    }
                    else
                    {
                        FindEDPNumber = dt.Rows[0]["MaxNo"].ToString();
                    }
                }

            }
            else
            {
                FindEDPNumber = MaxEDP;
            }

        }
        return FindEDPNumber;
    }
    #endregion

    static void BoBreakup_Log(string Key_number, string Username, string Type)
    {
        string LogID = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()
            , CommandType.Text, "Select isnull(max(LogID),0)+1 from BOBreakupLog").ToString();

        string qry = " insert into BOBreakupLog(KEY_NUMBER,EDP_NUMBER,PONUMBER,QUANTITY,GROUP_NM,EDP_NUMBER_BREAKUP,GROUP_NM_BREAKUP,PONUMBER_BREAKUP ";
        qry += " ,QUANTITY_BREAKUP,EX_FACTORY_DATE,EX_COUNTRY_DATE,BO_DELIVERY_DATE,MODE_BREAKUP,SHIPPED_STATUS,SHIPPED_QUANTITY ";
        qry += "    ,SHIPPED_DATE,SHIPPED_MODE,AVG_RATE,s1,s2,s3,s4,s5,s6,s7,s8,s9,s10,s11,s12,s13,s14,s15,[group],breakNo,CompCode,[STATUS] ";
        qry += "    ,Curr_Rate,Ship_Rate,New_Ex_Factory,Cutof_Date,Vessel_Date,SHIP_Destination,SHIP_Booking_No,SHIP_Booking_Date,SHIP_Description ";
        qry += "    ,Ship_Colour,SHIP_Import,Ship_Remarks,QC_Quantity,po_Date,PO_Type,LogID,LogUserName,LogType,LogDate,COUNTRY)	 ";
        qry += " Select KEY_NUMBER,EDP_NUMBER,PONUMBER,QUANTITY,GROUP_NM,EDP_NUMBER_BREAKUP,GROUP_NM_BREAKUP,PONUMBER_BREAKUP ";
        qry += "    ,QUANTITY_BREAKUP,EX_FACTORY_DATE,EX_COUNTRY_DATE,BO_DELIVERY_DATE,MODE_BREAKUP,SHIPPED_STATUS,SHIPPED_QUANTITY ";
        qry += "    ,SHIPPED_DATE,SHIPPED_MODE,AVG_RATE,s1,s2,s3,s4,s5,s6,s7,s8,s9,s10,s11,s12,s13,s14,s15,[group],breakNo,CompCode,[STATUS] ";
        qry += "    ,Curr_Rate,Ship_Rate,New_Ex_Factory,Cutof_Date,Vessel_Date,SHIP_Destination,SHIP_Booking_No,SHIP_Booking_Date,SHIP_Description ";
        qry += "    ,Ship_Colour,SHIP_Import,Ship_Remarks,QC_Quantity,po_Date,PO_Type," + LogID + ",'" + Username + "','" + Type + "',Getdate(),COUNTRY ";
        qry += " from BOBreakup where KEY_NUMBER = '" + Key_number + "' ";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, qry).ToString();
    }

    #region Save GridData
    [WebMethod]
    public static string SaveRecord(Grddata[] Grddata, string CompCode, string Key_number, string Username, string Compname)
    {
        string ret = "0";
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();
        using (SqlTransaction trans = conn.BeginTransaction())
        {
            try
            {
                BoBreakup_Log(Key_number, Username, "Before");

                foreach (Grddata row in Grddata.ToList())
                {
                    SqlParameter[] paramsToStore = new SqlParameter[34];
                    paramsToStore[0] = new SqlParameter("@KEY_NUMBER", SqlDbType.NVarChar);
                    paramsToStore[0].Value = Key_number;

                    paramsToStore[1] = new SqlParameter("@EDP_NUMBER", SqlDbType.NVarChar);
                    paramsToStore[1].Value = row.EDP_NUMBER;

                    paramsToStore[2] = new SqlParameter("@EDP_NUMBER_BREAKUP ", SqlDbType.NVarChar);
                    paramsToStore[2].Value = row.EDP_NUMBER_BREAKUP;

                    paramsToStore[3] = new SqlParameter("@GROUP_NM_BREAKUP ", SqlDbType.NVarChar);
                    paramsToStore[3].Value = row.GROUP_NM_BREAKUP;

                    paramsToStore[4] = new SqlParameter("@PONUMBER_BREAKUP ", SqlDbType.NVarChar);
                    paramsToStore[4].Value = row.PONUMBER_BREAKUP;

                    paramsToStore[5] = new SqlParameter("@QUANTITY_BREAKUP ", SqlDbType.NVarChar);
                    paramsToStore[5].Value = row.QUANTITY_BREAKUP;

                    paramsToStore[6] = new SqlParameter("@EX_FACTORY_DATE ", SqlDbType.NVarChar);
                    paramsToStore[6].Value = row.EX_FACTORY_DATE;

                    paramsToStore[7] = new SqlParameter("@EX_COUNTRY_DATE  ", SqlDbType.NVarChar);
                    paramsToStore[7].Value = row.EX_COUNTRY_DATE;

                    paramsToStore[8] = new SqlParameter("@BO_DELIVERY_DATE ", SqlDbType.NVarChar);
                    paramsToStore[8].Value = row.BO_DELIVERY_DATE;

                    paramsToStore[9] = new SqlParameter("@MODE_BREAKUP ", SqlDbType.NVarChar);
                    paramsToStore[9].Value = row.MODE_BREAKUP;

                    paramsToStore[10] = new SqlParameter("@AVG_RATE ", SqlDbType.NVarChar);
                    paramsToStore[10].Value = row.AVG_RATE;

                    paramsToStore[11] = new SqlParameter("@s1", SqlDbType.NVarChar);
                    paramsToStore[11].Value = row.s1;

                    paramsToStore[12] = new SqlParameter("@s2", SqlDbType.NVarChar);
                    paramsToStore[12].Value = row.s2;

                    paramsToStore[13] = new SqlParameter("@s3", SqlDbType.NVarChar);
                    paramsToStore[13].Value = row.s3;

                    paramsToStore[14] = new SqlParameter("@s4", SqlDbType.NVarChar);
                    paramsToStore[14].Value = row.s4;

                    paramsToStore[15] = new SqlParameter("@s5", SqlDbType.NVarChar);
                    paramsToStore[15].Value = row.s5;

                    paramsToStore[16] = new SqlParameter("@s6", SqlDbType.NVarChar);
                    paramsToStore[16].Value = row.s6;

                    paramsToStore[17] = new SqlParameter("@s7", SqlDbType.NVarChar);
                    paramsToStore[17].Value = row.s7;

                    paramsToStore[18] = new SqlParameter("@s8", SqlDbType.NVarChar);
                    paramsToStore[18].Value = row.s8;

                    paramsToStore[19] = new SqlParameter("@s9", SqlDbType.NVarChar);
                    paramsToStore[19].Value = row.s9;

                    paramsToStore[20] = new SqlParameter("@s10", SqlDbType.NVarChar);
                    paramsToStore[20].Value = row.s10;

                    paramsToStore[21] = new SqlParameter("@s11", SqlDbType.NVarChar);
                    paramsToStore[21].Value = row.s11;

                    paramsToStore[22] = new SqlParameter("@s12", SqlDbType.NVarChar);
                    paramsToStore[22].Value = row.s12;

                    paramsToStore[23] = new SqlParameter("@s13", SqlDbType.NVarChar);
                    paramsToStore[23].Value = row.s13;

                    paramsToStore[24] = new SqlParameter("@s14", SqlDbType.NVarChar);
                    paramsToStore[24].Value = row.s14;

                    paramsToStore[25] = new SqlParameter("@s15", SqlDbType.NVarChar);
                    paramsToStore[25].Value = row.s15;

                    paramsToStore[26] = new SqlParameter("@group", SqlDbType.NVarChar);
                    paramsToStore[26].Value = row.group;

                    paramsToStore[27] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
                    paramsToStore[27].Value = CompCode;

                    paramsToStore[28] = new SqlParameter("@STATUS", SqlDbType.NVarChar);
                    paramsToStore[28].Value = row.STATUS;

                    paramsToStore[29] = new SqlParameter("@po_Date", SqlDbType.NVarChar);
                    paramsToStore[29].Value = row.po_Date;

                    paramsToStore[30] = new SqlParameter("@PO_Type", SqlDbType.NVarChar);
                    paramsToStore[30].Value = row.PO_Type;

                    paramsToStore[31] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                    paramsToStore[31].Value = Compname + "-" + HttpContext.Current.Request.UserHostAddress;

                    paramsToStore[32] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                    paramsToStore[32].Value = Username;

                    paramsToStore[33] = new SqlParameter("@Country", SqlDbType.NVarChar);
                    paramsToStore[33].Value = row.Country;

                    ret = SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "Sp_InsertBoBreakup", paramsToStore).ToString();

                }
                trans.Commit();
                conn.Close();

                BoBreakup_Log(Key_number, Username, "After");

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
        public string EDP_NUMBER { get; set; }
        public string QUANTITY { get; set; }
        public string EDP_NUMBER_BREAKUP { get; set; }
        public string GROUP_NM_BREAKUP { get; set; }
        public string PONUMBER_BREAKUP { get; set; }
        public string QUANTITY_BREAKUP { get; set; }
        public string EX_FACTORY_DATE { get; set; }
        public string EX_COUNTRY_DATE { get; set; }
        public string BO_DELIVERY_DATE { get; set; }
        public string MODE_BREAKUP { get; set; }
        public string SHIPPED_STATUS { get; set; }
        public string AVG_RATE { get; set; }
        public string s1 { get; set; }
        public string s2 { get; set; }
        public string s3 { get; set; }
        public string s4 { get; set; }
        public string s5 { get; set; }
        public string s6 { get; set; }
        public string s7 { get; set; }
        public string s8 { get; set; }
        public string s9 { get; set; }
        public string s10 { get; set; }
        public string s11 { get; set; }
        public string s12 { get; set; }
        public string s13 { get; set; }
        public string s14 { get; set; }
        public string s15 { get; set; }
        public string group { get; set; }
        public string breakNo { get; set; }
        public string CompCode { get; set; }
        public string STATUS { get; set; }
        public string BoBreak_ID { get; set; }
        public string po_Date { get; set; }
        public string PO_Type { get; set; }
        public string RowColor { get; set; }
        public string size_type { get; set; }
        public string Country { get; set; }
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


