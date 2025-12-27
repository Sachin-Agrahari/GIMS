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
using Telerik.Web.UI;

public partial class ExportOrder_OrderBreakup : System.Web.UI.Page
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
        string Key_number = "";
        string MatType = "";
        string PCDDate = "";
        string SamePremises = "1";
        string Style = "0";

        if (Request.QueryString["Style"] != null)
            Style = Request.QueryString["Style"].ToString();

        Company = Session["CompanyID"].ToString();
        Factory = Session["PrmisesID"].ToString();
        Username = Session["LoginName"].ToString();
        Compname = HttpContext.Current.Request.UserHostAddress;
        CompCode = Session["CookieConnection"].ToString();
        Key_number = Request.QueryString["KeyNo"].ToString();
        MatType = Request.QueryString["Type"].ToString();

        string str = "select   CONVERT(varchar(15),min(pcd),106)pcd,status from  STYLE_SIZE_DELIVERY where KEY_NUMBER='" + Key_number + "' and STATUS <> 'Cancelled' group by status";
        DataTable dtPCDDate = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dtPCDDate.Rows.Count > 0)
        {
            PCDDate = dtPCDDate.Rows[0][0].ToString();
        }

        if (Session["CookieConnection"] != null)
        {
            str = "Select P_Compcode from Export_ORder where key_Number = '" + Key_number + "' and ( CompCode = '" + CompCode + "' or P_Compcode ='" + CompCode + "') ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
                CompCode = dt.Rows[0][0].ToString();
            else
            {
                SamePremises = "0";
            }
        }

        DataTable dtt = ggService.GetPermissions("BUDGETING", Username);
        DataView DVBudegting = new DataView();
        DVBudegting = dtt.DefaultView;
        string POLOCKPer = "0", POREFRESH = "0";
        DVBudegting.RowFilter = "PermissionName = 'POLOCK' ";
        if (DVBudegting.Count > 0)
        {
            POLOCKPer = "1";
        }
        DVBudegting.RowFilter = "PermissionName = 'POREFRESH' ";
        if (DVBudegting.Count > 0)
        {
            POREFRESH = "1";
        }



        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + CompCode + "','" + Company + "','"
            + Factory + "','" + Username + "','" + Compname + "','" + Key_number + "','" + MatType + "','"
            + PCDDate + "','" + SamePremises + "','" + Style + "','" + POLOCKPer + "','" + POREFRESH + "');", true);


    }
    #endregion

    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string KeyNo, string MatType, string CompCode, string Style)
    {
        var Username = HttpContext.Current.Session["LoginName"].ToString();

        DataTable dt = null;
        SqlParameter[] paramsToStore = new SqlParameter[5];
        paramsToStore[0] = new SqlParameter("@keyNumber", SqlDbType.NVarChar);
        paramsToStore[0].Value = KeyNo;

        paramsToStore[1] = new SqlParameter("@MatType", SqlDbType.NVarChar);
        paramsToStore[1].Value = MatType;

        paramsToStore[2] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
        paramsToStore[2].Value = CompCode;

        paramsToStore[3] = new SqlParameter("@Style", SqlDbType.NVarChar);
        paramsToStore[3].Value = Style;

        paramsToStore[4] = new SqlParameter("@UserName", SqlDbType.NVarChar);
        paramsToStore[4].Value = Username;

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_sp_export_Bom_FabricView", paramsToStore).Tables[0];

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

    #region Bind Grid PO Lock
    [WebMethod]
    public static List<Dictionary<string, object>> BindPOLockGrid(string Key_number)
    {
        DataTable dt = null;

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text
            , "GetLockedPO '" + Key_number + "'").Tables[0];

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

    #region Lock Refresh PO
    [WebMethod]
    public static string RefreshPO(string CompCode, string PoNO, string MatType)
    {
        string str_POLock = "Sp_PoLock '" + PoNO + "' ,'" + CompCode + "','" + MatType + "'";
        str_POLock = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_POLock).ToString();

        if (str_POLock == "")
            str_POLock = "Data Update Successfully.";

        return str_POLock;
    }

    [WebMethod]
    public static string UnlockPO(string CompCode, string PoNO, string MatType, string AccID, string TypePrintID
        , string ColourID, string SizeQualityID, string process
        , string UnclockType, string UnclockRemark)
    {
        string str = "";

        if (MatType == "F")
        {

            str = "Sp_PoLog '" + PoNO + "','" + CompCode + "','Before','UnlockPO','" + HttpContext.Current.Session["LoginName"].ToString() + "','F' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

            str = " update po_fab Set RateApproval = 3,UnclockType='" + UnclockType + "',UnclockRemark='" + UnclockRemark + "' where po_no = '" + PoNO
                + "' and CompCode = '" + CompCode + "' and [Fabric] = " + AccID + " and [Print] = " + TypePrintID + " and Colour = " + ColourID
                + " and Quality = " + SizeQualityID + " And  case when isnull(PA.ProcessWF,'') = '' then PA.Process else PA.ProcessWF end = '" + process + "' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

            str = "Sp_PoLog '" + PoNO + "','" + CompCode + "','After','UnlockPO','" + HttpContext.Current.Session["LoginName"].ToString() + "','F' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        }
        else if (MatType == "A")
        {
            str = "Sp_PoLog '" + PoNO + "','" + CompCode + "','Before','UnlockPO','" + HttpContext.Current.Session["LoginName"].ToString() + "','A' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

            str = " update po_acc Set RateApproval = 3,UnclockType='" + UnclockType + "',UnclockRemark='" + UnclockRemark + "' where po_no = '" + PoNO
               + "' and CompCode = '" + CompCode + "' and [Accessory] = " + AccID + " and [Type] = " + TypePrintID + " and Colour = " + ColourID
               + " and Size = " + SizeQualityID + " And Process = '" + process + "' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

            str = "Sp_PoLog '" + PoNO + "','" + CompCode + "','After','UnlockPO','" + HttpContext.Current.Session["LoginName"].ToString() + "','A' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        }

        return str;
    }
    #endregion

    #region Get Header Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CHeader[] GetHeaderDetail(string Key_Number, string Style)
    {
        List<CHeader> details = new List<CHeader>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();

            str = "SP_OLGetGHeaderDetail '" + Key_Number + "'," + Style + ",''";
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

                Common.Fabric_Cost = dtrow["Fabric_Cost"].ToString();
                Common.Accessory_Cost = dtrow["Accessory_Cost"].ToString();
                Common.Production_Cost = dtrow["Production_Cost"].ToString();
                Common.Other_Cost = dtrow["Other_Cost"].ToString();
                Common.FOB = dtrow["FOB"].ToString();
                Common.SEGMENTS = dtrow["SEGMENTS"].ToString();
                Common.SewingCost = dtrow["SewingCost"].ToString();
                Common.Style_Category = dtrow["Style_Category"].ToString();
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
        public string Fabric_Cost { get; set; }
        public string Accessory_Cost { get; set; }
        public string Production_Cost { get; set; }
        public string Other_Cost { get; set; }
        public string FOB { get; set; }
        public string SEGMENTS { get; set; }
        public string SewingCost { get; set; }
        public string Style_Category { get; set; }
    }
    #endregion

    #region Lead Time
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Grddata[] GetLeadTime(string Item, string Import, string RIHDays, string Matype, string CompCode)
    {
        List<Grddata> details = new List<Grddata>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();

            str = "Select LeadTime,RIHDays  from Budgeted_Days where CompCode = '" + CompCode + "' and Type = '" + Matype + "' and Fab_Acc = "
                + Item + " and  Import =" + Import + " and RIHType  = '" + RIHDays + "'";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str);

            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                Grddata Common = new Grddata();
                Common.LeadTime = dtrow["LeadTime"].ToString();
                Common.RIH = dtrow["RIHDays"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }
    #endregion

    #region Bind Item
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindItem(string MatType, string Type, string GroupAccessory, string ActMat)
    {

        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            DataSet ds = new DataSet();
            string strvalt = string.Empty;
            if (MatType == "F")
            {
                strvalt = " select * from(select '0' as DataId,'- Select -' as DataValue  union select id,fabric from fabric)p order by DataValue asc ";
            }
            else if (MatType == "A")
            {
                if (Type == "1")
                {
                    strvalt = "select * from(select '0' as DataId,'- Select -' as DataValue  union select id,ACCESSORY from ACCESSORY ";
                    strvalt += " where BudGroup='A' or BudGroup_Prod='A' )p order by DataValue asc ";



                }
                else
                {
                    if (ActMat == "P")
                    {
                        strvalt = "select * from(select '0' as DataId,'- Select -' as DataValue  union select id,ACCESSORY from ACCESSORY ";
                        strvalt += " where BudGroup='A' or (BudGroup_Prod='A' and BudGroup<>'G'))p order by DataValue asc ";
                    }
                    else
                    {
                        strvalt = "select * from(select '0' as DataId,'- Select -' as DataValue  union select id,ACCESSORY from ACCESSORY ";
                        strvalt += " where (BudGroup='A' or (BudGroup_Prod='A' and BudGroup<>'G')) and GroupAccessory=" + GroupAccessory + " )p order by DataValue asc ";
                    }
                }
            }
            else if (MatType == "P")
            {
                strvalt = "select id DataId,ACCESSORY DataValue from ACCESSORY where BudGroup='G' and BudGroup_Prod='p'  order by DataValue asc ";
            }
            else if (MatType == "O")
            {
                strvalt = "select id DataId,ACCESSORY DataValue from ACCESSORY where BudGroup='G' and BudGroup_Prod='o' order by DataValue asc ";
            }
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                       CommandType.Text, strvalt);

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
        public string Title { get; set; }

    }
    #endregion

    #region Bind Authorized Person
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindAuthorisedPer()
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            DataSet ds = new DataSet();
            string strvalt = string.Empty;
            strvalt = " Select id DataId,LOGIN DataValue from User_right order by LOGIN asc ";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                       CommandType.Text, strvalt);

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

    #endregion

    #region Bind UOM
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] Bindunits()
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            DataSet ds = new DataSet();
            string strvalt = string.Empty;
            strvalt = " Select 8 DataId,'NOS' DataValue Union select  Unit.ID DataId,Units DataValue from Fabric ";
            strvalt += " inner Join Unit on Unit.Units = Fabric.UOM  group by Unit.ID ,Units  order by DataValue";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                       CommandType.Text, strvalt);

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

    #endregion

    #region Save GridData
    [WebMethod]
    public static string SaveRecord(Grddata[] Grddata, string CompCode, string Key_number, string Company, string Factory, string Username
            , string Compname, string UConfirm)
    {

        string ret = "0";
        int Done = 0;
        try
        {
            string Style = "0";
            //string str = "   Select  * from EXPORT_ORDER where Key_Number = '" + Key_number + "' and Style_Category = 1 ";
            //SqlDataReader dr = SqlHelper.ExecuteReader(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            //int CheckThread = 0, CheckEmb = 0;
            //if (dr.HasRows)
            //{
            //    foreach (Grddata row in Grddata.ToList())
            //    {
            //        if (row.MatType.ToUpper() != "FABRIC")
            //        {
            //            if (row.FabricID == "1025")
            //                CheckThread++;

            //            if (row.FabricID == "266" || row.FabricID == "923"|| row.FabricID == "924")
            //                CheckEmb++;
            //        }
            //    }
            //}

            string str = " Sp_CreateBudgetingLog 'Before','" + CompCode + "','" + Username + "','" + Compname + "','" + Key_number + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            foreach (Grddata row in Grddata.ToList())
            {
                int MatType = (row.MatType.ToUpper() == "FABRIC" ? 1 : 2);
                if (row.RowColor == "2")
                    FinalDelete(Key_number, int.Parse(row.BudId), MatType);
                else
                {
                    SqlParameter[] paramsToStore = new SqlParameter[33];
                    paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
                    paramsToStore[0].Value = Key_number;

                    paramsToStore[1] = new SqlParameter("@Fabric", SqlDbType.BigInt);
                    paramsToStore[1].Value = row.FabricID;

                    paramsToStore[2] = new SqlParameter("@Consumption", SqlDbType.Decimal);
                    paramsToStore[2].Value = row.Consumption;

                    paramsToStore[3] = new SqlParameter("@Rate", SqlDbType.Decimal);
                    paramsToStore[3].Value = row.Rate;

                    paramsToStore[4] = new SqlParameter("@DaysType", SqlDbType.NVarChar);
                    paramsToStore[4].Value = row.DaysType;

                    paramsToStore[5] = new SqlParameter("@FabricDays", SqlDbType.Int);
                    paramsToStore[5].Value = (row.FabricDays == "" ? "0" : row.FabricDays);

                    paramsToStore[6] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
                    paramsToStore[6].Value = CompCode;

                    paramsToStore[7] = new SqlParameter("@Cost", SqlDbType.Decimal);
                    paramsToStore[7].Value = (row.Cost == "" ? "0" : row.Cost);

                    paramsToStore[8] = new SqlParameter("@PCD", SqlDbType.VarChar);
                    paramsToStore[8].Value = row.pcd_Min;

                    paramsToStore[9] = new SqlParameter("@Import", SqlDbType.VarChar);
                    paramsToStore[9].Value = row.importID;

                    paramsToStore[10] = new SqlParameter("@LeadTime", SqlDbType.Decimal);
                    paramsToStore[10].Value = (row.LeadTime == "" ? "0" : row.LeadTime);

                    paramsToStore[11] = new SqlParameter("@RIH", SqlDbType.VarChar);
                    paramsToStore[11].Value = row.RIH;

                    paramsToStore[12] = new SqlParameter("@MOD", SqlDbType.VarChar);
                    paramsToStore[12].Value = row.mod;

                    paramsToStore[13] = new SqlParameter("@Extra_Per", SqlDbType.Decimal);
                    paramsToStore[13].Value = 0;

                    paramsToStore[14] = new SqlParameter("@Style_Fab_ID", SqlDbType.NVarChar);
                    paramsToStore[14].Value = 0;

                    paramsToStore[15] = new SqlParameter("@Rate_FOC", SqlDbType.Decimal);
                    paramsToStore[15].Value = (row.Rate_FOC == "NO" ? 0 : 1);

                    paramsToStore[16] = new SqlParameter("@U_DTTM", SqlDbType.VarChar);
                    paramsToStore[16].Value = DateTime.Now.ToString("dd-MMM-yyyy");

                    paramsToStore[17] = new SqlParameter("@U_CUserName", SqlDbType.NVarChar);
                    paramsToStore[17].Value = Username;

                    paramsToStore[18] = new SqlParameter("@U_SUserName", SqlDbType.NVarChar);
                    paramsToStore[18].Value = Username;

                    paramsToStore[19] = new SqlParameter("@U_CompName", SqlDbType.NVarChar);
                    paramsToStore[19].Value = Compname;

                    paramsToStore[20] = new SqlParameter("@Confirmed", SqlDbType.VarChar);
                    paramsToStore[20].Value = row.Confirmed;// (row.Confirmed == "TBC" ? row.Confirmed : "");

                    paramsToStore[21] = new SqlParameter("@Authorised_By", SqlDbType.BigInt);
                    paramsToStore[21].Value = (row.AuthID == "" ? "0" : row.AuthID);

                    paramsToStore[22] = new SqlParameter("@UOM", SqlDbType.Int);
                    paramsToStore[22].Value = (row.UOMID == "" ? "8" : row.UOMID);

                    paramsToStore[23] = new SqlParameter("@ItemRate", SqlDbType.Decimal);
                    paramsToStore[23].Value = (row.ItemRate == "" ? "0" : row.ItemRate);

                    paramsToStore[24] = new SqlParameter("@MatType", SqlDbType.Int);
                    paramsToStore[24].Value = MatType;

                    paramsToStore[25] = new SqlParameter("@Main_Id", SqlDbType.Int);
                    paramsToStore[25].Value = row.BudId;

                    paramsToStore[26] = new SqlParameter("@dependentID", SqlDbType.VarChar);
                    paramsToStore[26].Value = 0;

                    paramsToStore[27] = new SqlParameter("@Style", SqlDbType.VarChar);
                    paramsToStore[27].Value = row.Style;

                    paramsToStore[28] = new SqlParameter("@ApprovedBY", SqlDbType.VarChar);
                    paramsToStore[28].Value = row.ApprovedBY;

                    paramsToStore[29] = new SqlParameter("@ApprovedDate", SqlDbType.VarChar);
                    paramsToStore[29].Value = (row.ApprovedBY == "" ? null : row.ApprovedDate);

                    paramsToStore[30] = new SqlParameter("@ApprovedRemark", SqlDbType.VarChar);
                    paramsToStore[30].Value = row.ApprovedRemark;

                    paramsToStore[31] = new SqlParameter("@Process", SqlDbType.VarChar);
                    paramsToStore[31].Value = row.Process;

                    paramsToStore[32] = new SqlParameter("@Approx_dt", SqlDbType.VarChar);
                    paramsToStore[32].Value = row.Approx_dt;

                    //paramsToStore[28] = new SqlParameter("@TRate", SqlDbType.VarChar);
                    //paramsToStore[28].Value = TRate;

                    Style = row.Style;
                    //string MainID = "0";
                    string MainID = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OlBudgetingIU", paramsToStore).ToString();
                    string Breakup = row.Breakup;

                    if (MainID != "0")
                        Done += 1;

                    #region Save BreakUp Data

                    string AllColorBreakup = row.AllColorBreakup;
                    string AllPrintBreakup = row.AllPrintBreakup;
                    string AllCountryBreakup = row.AllCountryBreakup;
                    string AllPONOBreakup = row.AllPONOBreakup;
                    string AllItemBreakup = row.AllItemBreakup;
                    string AllEDPNOBreakup = row.AllEDPNOBreakup;
                    string AllStyleBreakup = row.AllStyleBreakup;
                    string Process = row.Process;
                    string OldProcess = row.OldProcess;

                    if (Breakup == "Y" || Breakup == "1")
                    {
                        if (AllColorBreakup != "" || AllPrintBreakup != "" || AllCountryBreakup != "" || AllPONOBreakup != "" || AllItemBreakup != "" || AllEDPNOBreakup != "" || AllStyleBreakup != "")
                        {
                            string strCmd = "sp_InsertBudBreakup  '" + MatType + "','" + Key_number + "','" + row.FabricID + "','" + CompCode + "'";
                            strCmd += " ,'" + AllColorBreakup.TrimEnd(',') + "','" + AllPrintBreakup.TrimEnd(',') + "',";
                            strCmd += "'" + AllCountryBreakup.TrimEnd(',') + "','" + AllPONOBreakup.TrimEnd(',') + "', '" + AllEDPNOBreakup.TrimEnd(',') + "',";
                            strCmd += "'" + AllItemBreakup.TrimEnd(',') + "','" + Username + "','" + Compname + "','" + AllStyleBreakup + "','" + Process + "','" + OldProcess + "'";

                            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strCmd).ToString();
                        }
                    }
                    else
                    {
                        string strCmd = " DELETE BudBreakup_F WHERE Key_Number ='" + Key_number + "'  and FABRIC='" + row.FabricID + "' and isnull(Process,'') ='" + row.Process + "' ";
                        strCmd += "   UPDATE Export_Bom_Fabric SET Breakup = 0 WHERE Key_Number ='" + Key_number + "'  and FABRIC='" + row.FabricID + "' and isnull(Process,'') ='" + row.Process + "' ";

                        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strCmd).ToString();
                    }

                    #endregion
                    //  string[] SubRow =new string[10];

                    String[] SubRow = new String[] { };

                    if (row.BreakupData != null)
                        SubRow = row.BreakupData.Split('@');

                    for (int i = 0; i < SubRow.Length; i++)
                    {
                        if (SubRow[i] != "" && SubRow[i].ToString().ToUpper() != "FALSE")
                        {
                            string[] SubCol = SubRow[i].Split('~');
                            paramsToStore = new SqlParameter[28];
                            paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
                            paramsToStore[0].Value = Key_number;

                            paramsToStore[1] = new SqlParameter("@Fabric", SqlDbType.BigInt);
                            paramsToStore[1].Value = SubCol[18];

                            paramsToStore[2] = new SqlParameter("@Consumption", SqlDbType.Decimal);
                            paramsToStore[2].Value = SubCol[5];

                            paramsToStore[3] = new SqlParameter("@Rate", SqlDbType.Decimal);
                            paramsToStore[3].Value = SubCol[8];

                            paramsToStore[4] = new SqlParameter("@DaysType", SqlDbType.NVarChar);
                            paramsToStore[4].Value = SubCol[12];

                            paramsToStore[5] = new SqlParameter("@FabricDays", SqlDbType.Int);
                            paramsToStore[5].Value = (SubCol[13] == "" ? 0 : int.Parse(SubCol[13]));

                            paramsToStore[6] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
                            paramsToStore[6].Value = CompCode;

                            paramsToStore[7] = new SqlParameter("@Cost", SqlDbType.Decimal);
                            paramsToStore[7].Value = (SubCol[9] == "" ? 0 : float.Parse(SubCol[9]));

                            paramsToStore[8] = new SqlParameter("@PCD", SqlDbType.VarChar);
                            paramsToStore[8].Value = SubCol[11];

                            paramsToStore[9] = new SqlParameter("@Import", SqlDbType.VarChar);
                            paramsToStore[9].Value = SubCol[19];

                            paramsToStore[10] = new SqlParameter("@LeadTime", SqlDbType.Decimal);
                            paramsToStore[10].Value = (SubCol[10] == "" ? 0 : float.Parse(SubCol[10]));

                            paramsToStore[11] = new SqlParameter("@RIH", SqlDbType.VarChar);
                            paramsToStore[11].Value = SubCol[14];

                            paramsToStore[12] = new SqlParameter("@MOD", SqlDbType.VarChar);
                            paramsToStore[12].Value = SubCol[15];

                            paramsToStore[13] = new SqlParameter("@Extra_Per", SqlDbType.Decimal);
                            paramsToStore[13].Value = 0;

                            paramsToStore[14] = new SqlParameter("@Style_Fab_ID", SqlDbType.NVarChar);
                            paramsToStore[14].Value = 0;

                            paramsToStore[15] = new SqlParameter("@Rate_FOC", SqlDbType.Decimal);
                            paramsToStore[15].Value = (SubCol[17] == "NO" ? 0 : 1);

                            paramsToStore[16] = new SqlParameter("@U_DTTM", SqlDbType.VarChar);
                            paramsToStore[16].Value = DateTime.Now.ToString("dd-MMM-yyyy");

                            paramsToStore[17] = new SqlParameter("@U_CUserName", SqlDbType.NVarChar);
                            paramsToStore[17].Value = Username;

                            paramsToStore[18] = new SqlParameter("@U_SUserName", SqlDbType.NVarChar);
                            paramsToStore[18].Value = Username;

                            paramsToStore[19] = new SqlParameter("@U_CompName", SqlDbType.NVarChar);
                            paramsToStore[19].Value = Compname;

                            paramsToStore[20] = new SqlParameter("@Confirmed", SqlDbType.VarChar);
                            paramsToStore[20].Value = (SubCol[3] == "TBC" ? SubCol[3] : "");

                            paramsToStore[21] = new SqlParameter("@Authorised_By", SqlDbType.BigInt);
                            paramsToStore[21].Value = (SubCol[21] == "" ? "0" : SubCol[21]);

                            paramsToStore[22] = new SqlParameter("@UOM", SqlDbType.Int);
                            paramsToStore[22].Value = (SubCol[20] == "" ? "8" : SubCol[20]);

                            paramsToStore[23] = new SqlParameter("@ItemRate", SqlDbType.Decimal);
                            paramsToStore[23].Value = (SubCol[7] == "" ? "0" : SubCol[7]);

                            paramsToStore[24] = new SqlParameter("@MatType", SqlDbType.Int);
                            paramsToStore[24].Value = MatType;

                            paramsToStore[25] = new SqlParameter("@Main_Id", SqlDbType.Int);
                            paramsToStore[25].Value = SubCol[16];

                            paramsToStore[26] = new SqlParameter("@dependentID", SqlDbType.Int);
                            paramsToStore[26].Value = MainID;

                            paramsToStore[27] = new SqlParameter("@Style", SqlDbType.VarChar);
                            paramsToStore[27].Value = row.Style;

                            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OlBudgetingIU", paramsToStore).ToString();

                        }
                    }
                }

            }

            str = "Sp_UpdateBudgeting '" + Key_number + "','" + Style + "','" + UConfirm + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        }
        catch
        {
        }
        finally
        {
            string str = " Sp_CreateBudgetingLog 'After','" + CompCode + "','" + Username + "','" + Compname + "','" + Key_number + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        }
        return Done.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindMainProcess()
    {
        List<CCommon> details = new List<CCommon>();
        DataTable dt = new DataTable();
        string str = "select id,Process_Type from process order by Process_Type ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommon VendorDet = new CCommon();
            VendorDet.DataId = dtrow["Process_Type"].ToString();
            VendorDet.DataValue = dtrow["Process_Type"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }

    public class Grddata
    {
        public string MatType { get; set; }
        public string Fabric { get; set; }
        public string Process { get; set; }
        public string OldProcess { get; set; }
        public string Import { get; set; }
        public string Confirmed { get; set; }
        public string Approx_dt { get; set; }
        public string Authorised_By { get; set; }
        public string Consumption { get; set; }
        public string UOM { get; set; }
        public string Rate { get; set; }
        public string ItemRate { get; set; }
        public string Cost { get; set; }
        public string LeadTime { get; set; }
        public string pcd_Min { get; set; }
        public string DaysType { get; set; }
        public string FabricDays { get; set; }
        public string RIH { get; set; }
        public string mod { get; set; }
        public string BudId { get; set; }
        public string Rate_FOC { get; set; }
        public string FabricID { get; set; }
        public string importID { get; set; }
        public string UOMID { get; set; }
        public string AuthID { get; set; }
        public string OldRate { get; set; }
        public string ShippedStatus { get; set; }
        public string RowColor { get; set; }
        public string BreakupData { get; set; }
        public string Style { get; set; }
        public string Key_Number { get; set; }
        public string AllColorBreakup { get; set; }
        public string AllPrintBreakup { get; set; }
        public string AllCountryBreakup { get; set; }
        public string AllPONOBreakup { get; set; }
        public string AllItemBreakup { get; set; }
        public string AllEDPNOBreakup { get; set; }
        public string AllStyleBreakup { get; set; }
        public string Breakup { get; set; }
        public string ApprovedBY { get; set; }
        public string ApprovedDate { get; set; }
        public string ApprovedRemark { get; set; }
    }

    public static void FinalDelete(string Key_Number, int BudId, int MatType)
    {
        try
        {

            int ret = 0;
            SqlParameter[] paramsToStore = new SqlParameter[3];
            paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
            paramsToStore[0].Value = Key_Number;
            paramsToStore[1] = new SqlParameter("@id", SqlDbType.BigInt);
            paramsToStore[1].Value = BudId;
            paramsToStore[2] = new SqlParameter("@MatType", SqlDbType.Int);
            paramsToStore[2].Value = MatType;
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_OlBudgetingDelete", paramsToStore);
        }
        catch
        {

        }
    }
    #endregion

    #region Validate Budgeting
    [WebMethod]
    //  [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ValidateBudgeting(string Key_number, string CompCode, string FRate, string ARate, string PRate, string ORate, string Active)
    {
        string str = "", retMsg = "";
        str = "OL_Sp_BudgetingControl '" + Key_number + "','" + CompCode + "','" + FRate + "','" + ARate + "','" + PRate + "','" + ORate + "','" + Active + "'";
        retMsg = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        return retMsg;
    }

    #endregion

    #region Bind Break Up
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindBreakupColour(string Key_Number)
    {
        DataTable dt = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        string cmdstr = "SELECT DISTINCT COLOUR.NAME,COLOUR.ID FROM EXPORT_ORDER_DETAIL,COLOUR , Style_size_delivery WHERE Export_order_detail.Key_number = Style_size_delivery.Key_number ";
        cmdstr += " And Export_order_detail.EDP_number = Style_size_delivery.Edp_number And Export_order_detail.CompCode = Style_size_delivery.CompCode And  ";
        cmdstr += " EXPORT_ORDER_DETAIL.COLOUR =COLOUR.ID AND ";
        cmdstr += " Export_order_detail.KEY_NUMBER ='" + Key_Number + "' AND LEN(RTRIM(COLOUR.NAME)) >0 And STYLE_SIZE_DELIVERY.STATUS <> 'Cancelled'";

        cmdstr = " SELECT  C.NAME,C.ID ";
        cmdstr += "     FROM EXPORT_ORDER_DETAIL EOD  ";
        cmdstr += "        Left Join Style_size_delivery  SSD on EOD.EDP_NUMBER = SSD.EDP_NUMBER ";
        cmdstr += "         Left Join COLOUR C on C.id = EOD.COLOUR ";
        cmdstr += "  where  LEN(RTRIM(C.NAME)) >0 And SSD.STATUS <> 'Cancelled' and EOD.KEY_NUMBER = '" + Key_Number + "' ";
        cmdstr += "  Group by C.NAME,C.ID ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, cmdstr).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["ID"].ToString();
            VendorDet.Value = dtrow["NAME"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CommonClass[] BindBreakupPrint(string Key_Number)
    {
        DataTable dt = new DataTable();
        List<CommonClass> details = new List<CommonClass>();
        string cmdstr = "";
        cmdstr = "SELECT DISTINCT [PRINT].[PRINT],[PRINT].ID FROM EXPORT_ORDER_DETAIL,[PRINT] , Style_size_delivery WHERE Export_order_detail.Key_number = Style_size_delivery.Key_number ";
        cmdstr += " And Export_order_detail.EDP_number = Style_size_delivery.Edp_number And Export_order_detail.CompCode = Style_size_delivery.CompCode And  ";
        cmdstr += "  EXPORT_ORDER_DETAIL.[PRINT] =[PRINT].ID AND ";
        cmdstr += " Export_order_detail.KEY_NUMBER ='" + Key_Number + "' AND LEN(RTRIM([PRINT].[PRINT])) >0 And STYLE_SIZE_DELIVERY.STATUS <> 'Cancelled' ";


        cmdstr = " SELECT  P.[PRINT],P.ID ";
        cmdstr += "     FROM EXPORT_ORDER_DETAIL EOD  ";
        cmdstr += "        Left Join Style_size_delivery  SSD on EOD.EDP_NUMBER = SSD.EDP_NUMBER ";
        cmdstr += "         Left Join [PRINT] P on P.id = EOD.[PRINT] ";
        cmdstr += "  where  LEN(RTRIM(P.[PRINT])) >0 And SSD.STATUS <> 'Cancelled' and EOD.KEY_NUMBER = '" + Key_Number + "' ";
        cmdstr += "  Group by P.[PRINT],P.ID ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, cmdstr).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CommonClass VendorDet = new CommonClass();
            VendorDet.Id = dtrow["ID"].ToString();
            VendorDet.Value = dtrow["PRINT"].ToString();
            details.Add(VendorDet);
        }

        return details.ToArray();
    }

    public class CommonClass
    {
        public string Id { get; set; }
        public string Value { get; set; }
        public string Style { get; set; }
    }
    #endregion

    #region Bind Selected Break up
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CSelBreakup[] BindSelectedBreakup(string FabricId, string Process, string Key_Number)
    {

        List<CSelBreakup> details = new List<CSelBreakup>();
        DataTable dt = new DataTable();
        string str = "Select BreakType,BreakValue from BudBreakup_F where Key_Number = '" + Key_Number + "' and Fabric='" + FabricId + "' and isnull(Process,'') ='" + Process + "' order by BreakType ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CSelBreakup BreakDet = new CSelBreakup();
            BreakDet.BreakType = dtrow["BreakType"].ToString();
            BreakDet.BreakValue = dtrow["BreakValue"].ToString();
            details.Add(BreakDet);
        }

        return details.ToArray();
    }

    public class CSelBreakup
    {
        public string BreakType { get; set; }
        public string BreakValue { get; set; }


    }

    #endregion

    #region Bind Imported Items Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindImportedGrid(string Key_number, string MatType, string CompCode, string Style)
    {
        DataTable dt = new DataTable();

        string Query = "";
        //  Query = " sp_sp_export_Bom_FabricView '" + Key_number + "','" + MatType + "','" + CompCode + "','" + Style + "',1";
        Query = " sp_sp_export_Bom_FabricView_Import '" + Key_number + "','" + MatType + "','" + CompCode + "','" + Style + "',1"; //sp_sp_export_Bom_FabricView_test
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Query).Tables[0];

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

    #region Import Data
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ImportData(Grddata[] Grddata, string Key_number, string CompCode, string MatType)
    {

        string strvalt = string.Empty;
        if (MatType == "F")
        {
            foreach (Grddata row in Grddata.ToList())
            {
                strvalt = " insert into Export_Bom_Fabric (";

                strvalt += " Key_Number,Fabric,Consumption,Rate,DaysType,FabricDays,CompCode,Cost,PCD,Import,LeadTime,RIH,[MOD] ";
                strvalt += " ,Extra_Per,Style_Fab_ID,Rate_FOC,U_DTTM,U_CUserName,U_SUserName,U_CompName,Confirmed,Authorised_By,UOM,Required_For";
                strvalt += " ,ItemRate,Bud_Lock,dependentID,Style,Breakup )";

                strvalt += " SELECT '" + Key_number + "',Fabric,Consumption,Rate,DaysType,FabricDays,'" + CompCode + "',Cost,PCD,Import,LeadTime,RIH,[MOD] ";
                strvalt += " ,Extra_Per,Style_Fab_ID,Rate_FOC,U_DTTM,U_CUserName,U_SUserName,U_CompName,Confirmed,Authorised_By,UOM,Required_For ";
                strvalt += " ,ItemRate,Bud_Lock,dependentID,Style,Breakup ";
                strvalt += "  from Export_Bom_Fabric Where Key_Number= '" + row.Key_Number + "' and Fabric='" + row.FabricID + "'";

                //    Ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strvalt).ToString());
            }
        }
        else
        {
            foreach (Grddata row in Grddata.ToList())
            {
                strvalt = " insert into Export_Bom_Accessory (";

                strvalt += " Key_Number,Accessory,Consumption,Rate,DaysType,AccessoryDays,CompCode,Cost,PCD,Import,LeadTime,RIH,[MOD] ";
                strvalt += " ,Extra_Per,Style_Fab_ID,Rate_FOC,U_DTTM,U_CUserName,U_SUserName,U_CompName,Confirmed,Authorised_By,UOM,Required_For";
                strvalt += " ,ItemRate,Bud_Lock,dependentID,Style,Breakup )";

                strvalt += " SELECT '" + Key_number + "',EBA.Accessory,EBA.Consumption,EBA.Rate,DaysType,AccessoryDays,'" + CompCode + "',Cost,PCD,Import,LeadTime,RIH,[MOD] ";
                strvalt += " ,EBA.Extra_Per,Style_Fab_ID,Rate_FOC,U_DTTM,U_CUserName,U_SUserName,U_CompName,Confirmed,Authorised_By,EBA.UOM,EBA.Required_For ";
                strvalt += " ,ItemRate,Bud_Lock,dependentID,Style,EBA.Breakup ";
                strvalt += "  from Export_Bom_Accessory EBA  ";
                strvalt += "  Left Join Accessory A  On EBA.Accessory=A.id";
                strvalt += "  Where Key_Number= '" + row.Key_Number + "' and EBA.Accessory='" + row.FabricID + "' and isnull(EBA.dependentID,0) = 0 ";

                if (MatType == "A")
                    strvalt += " And IsNull(BudGroup,'') <> 'G' ";
                if (MatType == "P")
                    strvalt += " And IsNull(BudGroup,'') = 'G' And IsNull(BudGroup_Prod,'') = 'P' ";
                if (MatType == "O")
                    strvalt += " And IsNull(BudGroup,'') = 'G' And IsNull(BudGroup_Prod,'') = 'O' ";

                //   Ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strvalt).ToString());
            }

        }


        return "1";

    }

    #endregion

    #region Validate Rate
    [WebMethod]
    public static string ValidateRate(string ItemType, string Item, string Key_Number, float CurrRate)
    {

        string str = String.Empty;
        string Count = "0";
        string ActualRate = "1";

        str = " Select isnull(Allow_Budgeting,0) Allow_Budgeting from EXPORT_ORDER where KEY_NUMBER ='" + Key_Number + "'";
        str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        if (str == "0")
        {
            if (ItemType.Trim().ToUpper() == "FABRIC")
                str = "Select count(*)  from po_fab where isnull(RateApproval,0) =1 and isnull(RowQtyLock,0) = 1 and Key_Number ='" + Key_Number + "' and Fabric = " + Item + "";
            else
                str = "Select count(*)  from po_acc where isnull(RateApproval,0) =1 and isnull(RowQtyLock,0) = 1 and Key_Number ='" + Key_Number + "' and Accessory = " + Item + "";
            Count = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        }

        // if (ItemType == "PRODUCTION" && Item == "858" && CurrRate)
        //     Count = "0";
        // str = "Select count(*) from po_fab where po_no='" + POno + "' and CompCode='" + Compcode + "'";
        //  Count = int.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString());

        return ActualRate + '$' + Count;
    }
    #endregion

    [WebMethod]
    public static string MinRate(string ItemType, string Item, string Key_Number, float CurrRate)
    {
        string MinActRate = "0", MaxActRate = "4000";
        DataTable dt;
        string str = " select Eo.smv,isnull(Eo.smv*0.90,0) MinSmv,isnull(Eo.smv *1.1,0) MaxSmv ";
        //str += " ,O.OrderQty,O.OrderQty -2000  MinQty,O.OrderQty +5000  MaxQty,Eo.BUYER_NAME,O.DescrGroup  ";
        //str += " from EXPORT_ORDER Eo ";
        //str += " 	Left Join OrderCalcQty O on Eo.KEY_NUMBER = O.KEY_NUMBER";
        //str += " where Eo.Key_number = '" + Key_Number + "'  ";
        //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

        //str = " Select top 10 Key_number,sum(case when FabAcc Like 'FINISHING%'  then Actrate  else 0 end)  Actrate,OrderQty,SMV into #Cost ";
        //str += " From  Vw_CostRange V ";
        //str += " Left join PTY_MT M on V.BUYER_NAME = M.Id";
        //str += " Where buyer_name = " + dt.Rows[0]["BUYER_NAME"].ToString() + " and '" + dt.Rows[0]["DescrGroup"].ToString() + "'  Like '%'+DESCRGROUP+ '%' ";
        //str += " 	and fabAcc = 'FINISHING'  "; // AND DESCRIPTION = '" + dt.Rows[0]["Descr"].ToString() + "' 
        //if (dt.Rows[0]["MinSmv"].ToString() != "0")
        //    str += " 	and smv >= " + dt.Rows[0]["MinSmv"].ToString() + " and smv <= " + dt.Rows[0]["MaxSmv"].ToString() + " ";
        //else
        //    str += " 	and (orderqty >=  " + dt.Rows[0]["MinQty"].ToString() + " and  orderqty <= " + dt.Rows[0]["MaxQty"].ToString() + " ) ";
        //str += " Group by Key_number,Shipdate,OrderQty,SMV ";
        //str += " having sum(case when FabAcc Like 'FINISHING%'  then Actrate  else 0 end)  > 0 ";
        //str += " ORder by Convert(Date, Shipdate) desc;  ";

        //if (dt.Rows[0]["MinSmv"].ToString() != "0")
        //{
        //    //str += " Select Min(Actrate) Actrate,Max(Actrate) MaxActRate from #Cost ";
        //    //  str += " ) A ";

        //    str += "  WITH CTE ";
        //    str += " AS ((SELECT TOP 10 * ";
        //    str += "   FROM   #Cost ";
        //    str += "   WHERE  SMV > " + dt.Rows[0]["SMV"].ToString() + "  ";
        //    str += "    ORDER  BY SMV ASC) ";
        //    str += "   UNION ALL ";
        //    str += "   (SELECT TOP 10 * ";
        //    str += "   FROM   #Cost ";
        //    str += "   WHERE  SMV <= " + dt.Rows[0]["SMV"].ToString() + "  ";
        //    str += "   ORDER  BY SMV DESC)) ";
        //    str += "  SELECT TOP 1 * ";
        //    str += "  FROM   CTE ";
        //    str += "  ORDER  BY ABS(SMV - " + dt.Rows[0]["SMV"].ToString() + " ) ASC ";
        //}
        //else
        //{
        //    str += "  WITH CTE ";
        //    str += " AS ((SELECT TOP 10 * ";
        //    str += "   FROM   #Cost ";
        //    str += "   WHERE  OrderQty > " + dt.Rows[0]["OrderQty"].ToString() + "  ";
        //    str += "    ORDER  BY OrderQty ASC) ";
        //    str += "   UNION ALL ";
        //    str += "   (SELECT TOP 10 * ";
        //    str += "   FROM   #Cost ";
        //    str += "   WHERE  OrderQty <= " + dt.Rows[0]["OrderQty"].ToString() + "  ";
        //    str += "   ORDER  BY OrderQty DESC)) ";
        //    str += "  SELECT TOP 1 * ";
        //    str += "  FROM   CTE ";
        //    str += "  ORDER  BY ABS(OrderQty - " + dt.Rows[0]["OrderQty"].ToString() + " ) ASC ";

        //}
        str = "  Select * from dbo.Fun_getHistoryCost( '" + Key_Number + "','" + Item + "',0,1)";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0 && Item == "FINISHING")
        {
            MinActRate = dt.Rows[0]["Actrate"].ToString();
            // MaxActRate = dt.Rows[0]["MaxActRate"].ToString();
        }
        str = "  Select DescrGroup from OrderCalcQty where Key_number = '" + Key_Number + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        if (dt.Rows[0]["DescrGroup"].ToString() == "HAIRBAND" && Item == "FINISHING")
        {
            MinActRate = "5";
            MaxActRate = "5";
        }

        return MinActRate + '$' + MaxActRate;
    }

    #region GetAvg
    [WebMethod]
    public static string GetAvg(string Colour, string Print, string Key_Number, float CurrRate)
    {
        string str = String.Empty;

        string ActualRate = "1";
        str = " Select distinct  ";
        str += " Round( (Sum(QUANTITY) * " + CurrRate + ")/  ";
        str += " (	Select O.OrderQty from OrderCalcQty O where O.KEY_NUMBER = EOD.KEY_NUMBER ),2) AvgRate  ";
        str += " from Export_Order_Detail EOD  ";
        str += " Left join STYLE_SIZE_DELIVERY SSD on EOD.EDP_NUMBER = SSD.EDP_NUMBER ";
        str += " where SSD.STATUS <> 'Cancelled' and EOD.KEY_NUMBER = '" + Key_Number + "'  ";
        if (Colour != "")
            str += " and COLOUR in (select item from dbo.Split('" + Colour + "',',')) ";
        if (Print != "")
            str += " and [Print] in (select item from dbo.Split('" + Print + "',',')) ";
        str += "  Group by  EOD.KEY_NUMBER ";

        ActualRate = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        return ActualRate;
    }
    #endregion

    #region GetRequireSubAccessory
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] GetRequireSubAccessory(string Mattype, string Accessory)
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            DataSet ds = new DataSet();
            string strvalt = string.Empty;
            strvalt = " Select ID,ACCESSORY from ACCESSORY where ID in ( Select item from dbo.Split((Select RequireSubAccessory from ACCESSORY where  ID = " + Accessory + "),',')) ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                       CommandType.Text, strvalt);

            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataId = dtrow["ID"].ToString();
                Common.DataValue = dtrow["ACCESSORY"].ToString();
                details.Add(Common);
            }
        }
        return details.ToArray();
    }

    #endregion

    #region Bind Accessory Group Type
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindGroupDetail(string Mattype, string Accessory)
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            DataSet ds = new DataSet();
            string strvalt = string.Empty;
            strvalt = " select BudGroup,BudGroup_Prod,GroupAccessory from ACCESSORY where id=" + Accessory + "";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                       CommandType.Text, strvalt);

            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataId = dtrow["BudGroup"].ToString();
                Common.DataValue = dtrow["BudGroup_Prod"].ToString();
                Common.Title = dtrow["GroupAccessory"].ToString();
                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    #endregion

}


