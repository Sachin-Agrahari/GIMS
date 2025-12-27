
using DataAccess;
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

public partial class ExportOrder_Entry_IssueChallan_Accessory_JobberChallanAcc : System.Web.UI.Page
{
    GGWebService WService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {

        string MatType = "A";
        string Company = "0";
        string Factory = "0";
        string Username = "";
        string CompCode = "";
        string Compname = "";
        string Mode = "0";
        int SPLITGRN = 0;
        int TRANSFERSTOCK = 0, ProdSTOCK = 0;
        int DELPER = 0;
        string ChallanType = "0";
        string IssueType = "";

        int EwayBillGen = 1;
        int EwayBillPrint = 1;
        int EwayBillCancel = 1;
        string PendingIssueCheckAcc = "N";
        //ChallanType 
        // 0-Processor
        // 1-Jobber
        // 2-General
        // 3-Other

        if (!IsPostBack)
        {
        }

        if (Request.QueryString["MatType"] != null)
            MatType = Request.QueryString["MatType"].ToString();

        if (Request.QueryString["Mode"] != null)
            Mode = Request.QueryString["Mode"].ToString();

        if (Request.QueryString["ChallanType"] != null)
            ChallanType = Request.QueryString["ChallanType"].ToString();

        if (Request.QueryString["IssueType"] != null)
            IssueType = Request.QueryString["IssueType"].ToString();


        Company = Session["CompanyID"].ToString();
        Factory = Session["PrmisesID"].ToString();
        Username = Session["LoginName"].ToString();
        Compname = HttpContext.Current.Request.UserHostAddress;
        CompCode = Session["CookieConnection"].ToString();
        int DaysRight = 0;
        //  if (Mode == "0")
        //   {

        string str = "Select top 1 PendingIssueCheckAcc from stylecheck where CompCode ='" + CompCode + "' ";
        PendingIssueCheckAcc = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        str = "Ol_SPGetEditRecordDays 'Issue','" + MatType + "', '" + CompCode + "', '" + Username + "'";
        DaysRight = int.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString());
        // }

        DataTable dt = new DataTable();
        dt = WService.GetPermissions("ISSUECHALLAN", Username);

        DataView Dv = dt.DefaultView;
        Dv.RowFilter = " PermissionName = 'SPLITGRN' ";
        SPLITGRN = (Dv.Count == 0 ? 0 : 1);

        Dv.RowFilter = " PermissionName = 'TRANSFERSTOCK' ";
        TRANSFERSTOCK = (Dv.Count == 0 ? 0 : 1);

        Dv.RowFilter = " PermissionName = 'PRODSTOCK' ";
        ProdSTOCK = (Dv.Count == 0 ? 0 : 1);

        Dv.RowFilter = " PermissionName = 'ISSUEDEL_ACC' ";
        DELPER = (Dv.Count == 0 ? 0 : 1);


        DataView Dv6 = dt.DefaultView;
        Dv6.RowFilter = "PermissionName = 'EWAYBILLPRINT'";
        EwayBillPrint = (Dv6.Count == 0 ? 0 : 1);

        DataView Dv7 = dt.DefaultView;
        Dv7.RowFilter = "PermissionName = 'EWAYBILLCANCEL'";
        EwayBillCancel = (Dv7.Count == 0 ? 0 : 1);


        string strLot = " delete  ChallanLotDetail_Temp  ";
        strLot += " Where IPAddress='" + Compname + "'";

        EwayBillGen = 0;
        EwayBillPrint = 1;
        EwayBillCancel = 1;


        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + CompCode + "','" + MatType + "','" + Company
            + "','" + Factory + "','" + Username + "','" + Compname + "','" + Mode + "','" + DaysRight + "'," + SPLITGRN + ","
            + TRANSFERSTOCK + ",'" + ChallanType + "','" + DELPER + "','" + ProdSTOCK + "','" + IssueType + "','" + EwayBillGen 
            + "','" + EwayBillPrint + "','" + EwayBillCancel + "','" + PendingIssueCheckAcc + "');", true);

    }

    #region GstType
    [WebMethod]
    public static string GetGstType(string CompCode, string Party)
    {
        string str = String.Empty;
        string GstType = String.Empty;
        str = "Select  dbo.GetGstType('" + CompCode + "'," + Party + ")";
        GstType = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        return GstType;
    }
    #endregion
    #region Generate Challan No
    [WebMethod]
    public static string GenerateChallanNo(string CompCode, string Process, string MatType, int Status, string taxJob, string ChallanDate, string Party, string ChallanType)
    {
        string str = String.Empty;
        string NewChallaNo = String.Empty;

        if (Status == 3 || Status == 5)
        {
            taxJob = "Y";
        }

        if (taxJob == "")
            taxJob = "N";

        str = "Select dbo.OL_GenrateIssueChallan('" + Process + "','" + CompCode + "','" + MatType + "','" + taxJob + "','" + ChallanDate + "','N'," + Party + ")";

        NewChallaNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        return NewChallaNo;
    }
    #endregion
    #region Bind Purchase type
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPurchaseType[] BindPurchaseType()
    {
        DataTable dt = new DataTable();
        List<CPurchaseType> details = new List<CPurchaseType>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";

            str = "Select * from Purchase_type order by  Purchase_type";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CPurchaseType LPurchaseType = new CPurchaseType();
                    LPurchaseType.id = dtrow["id"].ToString();
                    LPurchaseType.Purchase_type = dtrow["Purchase_type"].ToString();

                    details.Add(LPurchaseType);
                }
            }
        }
        return details.ToArray();
    }
    public class CPurchaseType
    {
        public string id { get; set; }
        public string Purchase_type { get; set; }
    }
    #endregion
    #region Bind Purchase Status
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPurchaseStatus[] BindPurchaseStatus()
    {
        DataTable dt = new DataTable();
        List<CPurchaseStatus> details = new List<CPurchaseStatus>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";

            str = "Select id,PurchaseStatus from fabpurstat order by PurchaseStatus";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CPurchaseStatus LPurchaseStatus = new CPurchaseStatus();
                    LPurchaseStatus.id = dtrow["id"].ToString();
                    LPurchaseStatus.PurchaseStatus = dtrow["PurchaseStatus"].ToString();

                    details.Add(LPurchaseStatus);
                }
            }
        }
        return details.ToArray();
    }
    public class CPurchaseStatus
    {
        public string id { get; set; }
        public string PurchaseStatus { get; set; }
    }
    #endregion
    #region Bind Common Drop Down
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindCommonDropDown(string Compcode, string Type, string PurStatus, string PurchaseType, string IssueTo, string Party
        , string Buyer, string Style, string Key_Number, string Bind, string AccIds, string Typeids, string Sizeids, string colourids, string Process
       )
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        try
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                string str = "";

                str = "OL_SPBindChallan_Jobber '" + Compcode + "','" + Type + "','" + PurStatus + "','" + PurchaseType + "','" + IssueTo + "','" + Party
                    + "','" + Buyer + "','" + Style + "','" + Key_Number + "','','" + AccIds + "','" + Typeids + "','" + Sizeids + "','" + colourids
                    + "','" + Process + "', " + Bind + "";

                using (SqlCommand cmd = new SqlCommand(str, con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    foreach (DataRow dtrow in dt.Rows)
                    {
                        CCommon Common = new CCommon();
                        Common.DataId = dtrow["DataId"].ToString();
                        Common.DataValue = dtrow["Datavalue"].ToString();
                        details.Add(Common);
                    }
                }
            }
        }
        catch
        {

        }
        return details.ToArray();
    }
    public class CCommon
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string Compcode, string Type, string PurStatus, string PurchaseType
        , string IssueTo, string Party, string Buyer, string Style, string Key_Number, string Bind, string ReferenceNo, string AccIds, string Typeids, string Sizeids, string colourids, string Process, string Mode, string ChallanNo, string DaysRight
        , string IssueType, int ExtraCheck, string Username, string ChallanDt
        )
    {
        DataTable dt = null;
        string str = "";
        if (ReferenceNo == "0")
            ReferenceNo = "";

        if (IssueTo.ToUpper() == "JOBBER")
        {
            str = "OL_SPBindChallan_Jobber '" + Compcode + "','" + Type + "','" + PurStatus + "',";
            str += " '" + PurchaseType + "','" + IssueTo + "','" + Party + "','" + Buyer + "' ";
            str += " ,'" + Style + "','" + Key_Number + "','" + ReferenceNo + "','" + AccIds + "' ";
            str += " ,'" + Typeids + "','" + Sizeids + "','" + colourids + "','" + Process + "', " + Bind + ", ";
            str += " '" + ChallanNo + "', " + Mode + ", '" + IssueType + "'," + ExtraCheck + ",'" + Username + "','" + ChallanDt + "'";
        }
        else if (IssueTo.ToUpper() == "PROCESSOR")
        {
            str = "OL_SPBindChallan_Processor '" + Compcode + "','" + Type + "','" + PurStatus + "',";
            str += " '" + PurchaseType + "','" + IssueTo + "','" + Party + "','" + Buyer + "','" + Style + "',";
            str += " '" + Key_Number + "','" + ReferenceNo + "','" + AccIds + "','" + Typeids + "',";
            str += " '" + Sizeids + "','" + colourids + "','" + Process + "', " + Bind + "";
            str += " ,'" + ChallanNo + "', " + Mode + ", '" + IssueType + "'," + ExtraCheck + ",'" + Username + "','" + ChallanDt + "'";

        }
        else if (IssueTo.ToUpper() == "OTHER" || IssueTo.ToUpper() == "GENERAL")
        {
            str = "OL_SPBindChallan_OtherGen '" + Compcode + "','" + Type + "','" + PurStatus + "','" + PurchaseType + "'";
            str += " ,'" + IssueTo + "','" + Party + "','" + Buyer + "','" + Style + "','" + Key_Number + "','" + ReferenceNo + "'";
            str += " ,'" + AccIds + "','" + Typeids + "','" + Sizeids + "','" + colourids + "','" + Process + "', " + Bind + "";
            str += " ,'" + ChallanNo + "', " + Mode + "";

        }
        //  dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        dt = SqlConnect.ExecuteData(str).Tables[0];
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
    #region Bind Stock Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindStockDetail(string Compcode, string AccID, string TypeID, string SizeID, string ColorID, string Key_Number, string Style, string CurrQty,
        string Mode, string ChallanNo, string Process, string UOMID, string SPLITGRN, string TRANSFERSTOCK, string ProdSTOCK, string Import, string ChallanDt)
    {
        string TableStr = "";
        DataSet ds = new DataSet();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            //str = "OL_SP_Acc_Stock '" + Compcode + "','" + Style + "','" + Key_Number + "','" + AccID + "','" + TypeID + "','" + SizeID + "','" + ColorID + "',";
            //str += "'" + CurrQty + "','" + ChallanNo + "','" + Process + "','" + UOMID + "'";

            str = "OL_SP_Acc_Stock '" + Compcode + "','" + Style + "','" + Key_Number + "','" + AccID + "','" + TypeID + "','" + SizeID + "','" + ColorID + "',";
            str += "'" + Import + "','" + UOMID + "','" + Process + "','" + CurrQty + "','" + ChallanNo + "',1,'" + ChallanDt + "'";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);

                TableStr += "<table border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                TableStr += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                TableStr += "<th style='width:100px;text-align:left'> Opening Qty </th>";
                TableStr += "<th style='width:100px;text-align:left'>Received Qty </th>";
                TableStr += "<th style='width:100px;text-align:right'> Issued Qty</th>";
                TableStr += "<th style='width:100px;text-align:right'> Closing. Bal</th>";
                TableStr += "<th style='width:100px;text-align:left'> UOM</th>";
                TableStr += "<th style='width:100px;text-align:left'> Stock</th>";
                TableStr += "</tr>";

                if (ds.Tables.Count != 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {

                        foreach (DataRow dtrow in ds.Tables[0].Rows)
                        {
                            TableStr += "<tr>";
                            TableStr += "<td style='width:100px;text-align:right'> " + Math.Round(float.Parse(dtrow["OPQty"].ToString()), 2).ToString() + " </td>";
                            TableStr += "<td style='width:100px;text-align:right'>" + Math.Round(float.Parse(dtrow["RecQty"].ToString()), 2).ToString() + " </td>";
                            TableStr += "<td style='width:60px;text-align:right'>" + Math.Round(float.Parse(dtrow["IssQty"].ToString()), 2).ToString() + " </td>";
                            TableStr += "<td style='width:60px;text-align:right'>" + Math.Round(float.Parse(dtrow["CloseBal"].ToString()), 2).ToString() + " </td>";
                            TableStr += "<td style='width:60px;text-align:left'>" + dtrow["UOM"].ToString() + " </td>";
                            TableStr += "<td style='width:60px;text-align:left'>" + dtrow["StockType"].ToString() + " </td>";
                            TableStr += "</tr>";

                        }
                    }


                    TableStr += "</table><br/><br/>";

                    TableStr += "    <div class='DvTab' id='DvTab'>";
                    TableStr += "<a href='javascript:void(0)' id='Tab1' class='tablinks DvTabactive' onclick='openTabStock(this, 1)'>Style Stock</a>";


                    TableStr += "<a href='javascript:void(0)' id='Tab2' class='tablinks' onclick='openTabStock(this, 2)'>Other Stock</a>";


                    TableStr += "<a href='javascript:void(0)' id='Tab3' class='tablinks' onclick='openTabStock(this, 3)'>Reusable Stock</a>";

                    TableStr += "<a href='javascript:void(0)' id='Tab3' class='tablinks' onclick='openTabStock(this, 4)'>Prod. Stock</a>";

                    TableStr += "</div>";


                    TableStr += "<table id='GrdStock' class='tabcontent' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' ";
                    TableStr += " style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";

                    TableStr += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                    TableStr += "<th style='width:100px;text-align:left'> Process </th>";
                    TableStr += "<th style='width:100px;text-align:left'> Style </th>";
                    TableStr += "<th style='width:100px;text-align:left'>Key number </th>";
                    TableStr += "<th style='width:60px;text-align:right'> Qty</th>";
                    TableStr += "<th style='width:60px;text-align:right'> Curr. Qty</th>";
                    TableStr += "</tr>";

                    var Row = 1;
                    if (ds.Tables.Count == 5)
                    {
                        foreach (DataRow dtrow in ds.Tables[4].Rows)
                        {
                            TableStr += "<tr id='Tr" + Row + "' >";
                            TableStr += "<td style='width:100px;text-align:left'> " + dtrow["Process"].ToString() + " <input type='hidden' id='HStyleVal" + Row + "' ";
                            TableStr += "  value=" + dtrow["CurrentQty"].ToString() + "> </td>";
                            TableStr += "<td style='width:100px;text-align:left'> " + dtrow["Style"].ToString() + " </td>";
                            TableStr += "<td style='width:100px;text-align:left'>" + dtrow["Key_number"].ToString() + " </td>";
                            TableStr += "<td style='width:60px;text-align:right'>" + Math.Round(float.Parse(dtrow["Qty"].ToString()), 2) + " </td>";
                            TableStr += "<td style='width:60px;text-align:right'>";
                            TableStr += "<input type='text' id='TxtStockQty" + Row + "' value=" + dtrow["CurrentQty"].ToString() + " disabled='disabled' ";
                            TableStr += "class='TextBoxGrid' onkeyup='CheckStockQty(this," + dtrow["Qty"].ToString() + ")' ";
                            TableStr += "  onkeypress='return restrictInput(this, event,  integerOnly,3);'></td>";
                            TableStr += "</tr>";
                            Row += 1;
                        }
                    }
                    TableStr += "</table>";
                    string OtherTableStr = "";
                    ///
                    OtherTableStr = "<table id='GrdOtherStock' class='tabcontent' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='display:none' ";
                    OtherTableStr += " style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";

                    OtherTableStr += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                    OtherTableStr += "<th style='width:100px;text-align:left'> Process </th>";
                    OtherTableStr += "<th style='width:100px;text-align:left'> Style </th>";
                    OtherTableStr += "<th style='width:100px;text-align:left'>Key number </th>";
                    OtherTableStr += "<th style='width:60px;text-align:right'> Qty</th>";

                    OtherTableStr += "<th style='width:60px;text-align:right'>";
                    if (SPLITGRN == "1")
                    {
                        OtherTableStr += " <input type='button' id='BtnSplit' value='Split' class='ButtonNormal' ";
                        OtherTableStr += " style='font-family: Calibri; font-size: 10px !important; width: 47px;height:25px' onclick='SplitGRNStock();' ";
                    }

                    OtherTableStr += "</th>";

                    OtherTableStr += "</tr>";

                    var RowOther = 1;
                    if (ds.Tables[1].Rows.Count != 0)
                    {
                        foreach (DataRow dtrow in ds.Tables[1].Rows)
                        {
                            OtherTableStr += "<tr id='Tr" + RowOther + "' >";
                            OtherTableStr += "<td style='width:100px;text-align:left'> " + dtrow["Process"].ToString() + " ";

                            OtherTableStr += "<input type='hidden' id='HStyleIdO" + RowOther + "' value=" + dtrow["StyleId"].ToString() + ">";
                            OtherTableStr += "<input type='hidden' id='HAccIdO" + RowOther + "' value=" + dtrow["Accessory"].ToString() + ">";
                            OtherTableStr += "<input type='hidden' id='HTypeIdO" + RowOther + "' value=" + dtrow["Type"].ToString() + ">";
                            OtherTableStr += "<input type='hidden' id='HSizeIdO" + RowOther + "' value=" + dtrow["Size"].ToString() + ">";
                            OtherTableStr += "<input type='hidden' id='HColourIdO" + RowOther + "' value=" + dtrow["Colour"].ToString() + ">";
                            OtherTableStr += "<input type='hidden' id='HKeyNumberO" + RowOther + "' value=" + dtrow["Key_number"].ToString() + ">";
                            OtherTableStr += "<input type='hidden' id='HStylewiseQtyO" + RowOther + "' value=" + dtrow["Qty"].ToString() + ">";
                            OtherTableStr += "<input type='hidden' id='HBuyerIDO" + RowOther + "' value=" + dtrow["BuyerId"].ToString() + ">";
                            OtherTableStr += "</td>";

                            // OtherTableStr += "  value=" + dtrow["CurrentQty"].ToString() + "> </td>";
                            OtherTableStr += "<td style='width:100px;text-align:left'> " + dtrow["Style"].ToString() + " </td>";
                            OtherTableStr += "<td style='width:100px;text-align:left'>" + dtrow["Key_number"].ToString() + " </td>";
                            OtherTableStr += "<td style='width:60px;text-align:right'>" + Math.Round(float.Parse(dtrow["Qty"].ToString()), 2) + " </td>";
                            OtherTableStr += "<td style='width:60px;text-align:right'>";
                            OtherTableStr += "<input type='text' id='TxtStockQtyO" + RowOther + "' value=" + dtrow["CurrentQty"].ToString() + "  ";
                            OtherTableStr += "class='TextBoxGrid' onkeyup='CheckStockQty(this," + dtrow["Qty"].ToString() + ")' ";
                            OtherTableStr += "  onkeypress='return restrictInput(this, event,  integerOnly,5);'></td>";

                            OtherTableStr += "</tr>";
                            RowOther += 1;
                        }
                    }

                    OtherTableStr += "</table>";


                    ///
                    string StrTblereuse = "";
                    StrTblereuse += "<table id='GrdReusableStock' class='tabcontent' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='display:none' ";
                    StrTblereuse += " style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                    StrTblereuse += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                    StrTblereuse += "<th style='width:100px;text-align:left'> Process </th>";
                    StrTblereuse += "<th style='width:100px;text-align:left'> Style </th>";
                    StrTblereuse += "<th style='width:100px;text-align:left'>Key number </th>";
                    StrTblereuse += "<th style='width:60px;text-align:right'> Qty</th>";
                    StrTblereuse += "<th style='width:90px;text-align:right' colspan='2'><input type='text' id='TxtBreakQty' value='0' onkeyup='BreakStock()'";
                    StrTblereuse += " style='font-family: Calibri; font-size: 11px; width:33px;text-align:right'";
                    StrTblereuse += "   onkeypress='return restrictInput(this, event,  integerOnly,4);' />";
                    if (TRANSFERSTOCK == "1")
                    {
                        StrTblereuse += " <input type='button' id='BtnTransfer' value='Transfer' class='ButtonNormal' ";
                        StrTblereuse += " style='font-family: Calibri; font-size: 10px !important; width: 47px;height:25px' onclick='TransferStock();' />";
                    }
                    StrTblereuse += " </th>";

                    StrTblereuse += "</tr>";

                    var Rowre = 1;

                    if (ds.Tables[2].Rows.Count > 0)
                    {
                        foreach (DataRow dtrow in ds.Tables[2].Rows)
                        {
                            StrTblereuse += "<tr id='Tr" + Rowre + "' >";
                            StrTblereuse += "<td style='width:100px;text-align:left'> " + dtrow["Process"].ToString() + "";
                            StrTblereuse += "<input type='hidden' id='HStyleIdR" + Rowre + "' value=" + dtrow["Style_ID"].ToString() + ">";
                            StrTblereuse += "<input type='hidden' id='HAccIdR" + Rowre + "' value=" + dtrow["Accessory_ID"].ToString() + ">";
                            StrTblereuse += "<input type='hidden' id='HTypeIdR" + Rowre + "' value=" + dtrow["Type_ID"].ToString() + ">";
                            StrTblereuse += "<input type='hidden' id='HSizeIdR" + Rowre + "' value=" + dtrow["Size_ID"].ToString() + ">";
                            StrTblereuse += "<input type='hidden' id='HColourIdR" + Rowre + "' value=" + dtrow["Colour_ID"].ToString() + ">";
                            StrTblereuse += "<input type='hidden' id='HKeyNumberR" + Rowre + "' value=" + dtrow["Key_Number"].ToString() + ">";
                            StrTblereuse += "<input type='hidden' id='HStylewiseQty" + Rowre + "' value=" + dtrow["Qty"].ToString() + ">";
                            StrTblereuse += "<input type='hidden' id='HBuyerID" + Rowre + "' value=" + dtrow["Buyer_ID"].ToString() + ">";
                            StrTblereuse += "<input type='hidden' id='HChallanno" + Rowre + "' value=" + dtrow["Challanno"].ToString() + ">";


                            StrTblereuse += " </td>";
                            StrTblereuse += "<td style='width:100px;text-align:left'> " + dtrow["StyleNo"].ToString() + " </td>";
                            StrTblereuse += "<td style='width:100px;text-align:left'>" + dtrow["Key_Number"].ToString() + " </td>";
                            StrTblereuse += "<td style='width:60px;text-align:right'>" + Math.Round(float.Parse(dtrow["Qty"].ToString()), 2) + " </td>";
                            StrTblereuse += "<td style='width:60px;text-align:right' colspan='2'>";
                            StrTblereuse += "<input type='text' id='TxtCurrStockQtyR" + Rowre + "' value='0' ";
                            StrTblereuse += "class='TextBoxGrid' onkeyup='CheckStockQtyR(this,this.value," + Rowre + ",event) ' disabled='disabled'";
                            StrTblereuse += "  onkeypress='return restrictInput(this, event,  integerOnly,3);'></td>";


                            StrTblereuse += "</tr>";
                            Rowre += 1;
                        }
                    }
                    else
                    {
                        StrTblereuse += "<tr id='Tr" + Rowre + "' >";
                        StrTblereuse += "<td colspan='5'>No Record Found !</td>";
                        StrTblereuse += "</tr>";

                    }

                    StrTblereuse += "</table>";

                    //

                    /// Production stock
                    string StrTblprod = "";
                    StrTblprod += "<table id='GrdProdStock' class='tabcontent' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='display:none' ";
                    StrTblprod += " style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                    StrTblprod += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                    StrTblprod += "<th style='width:100px;text-align:left'> Process </th>";
                    StrTblprod += "<th style='width:100px;text-align:left'> Style </th>";
                    StrTblprod += "<th style='width:100px;text-align:left'>Key number </th>";
                    StrTblprod += "<th style='width:60px;text-align:right'> Qty</th>";
                    StrTblprod += "<th style='width:60px;text-align:right' colspan='2'>";
                    if (ProdSTOCK == "1")
                    {
                        StrTblprod += " <input type='button' id='BtnProdTransfer' value='Transfer' class='ButtonNormal' style='font-family: Calibri; font-size: 10px !important; width: 47px;height:25px' onclick='ProdTransferStock();' />";
                    }

                    StrTblprod += " </th>";
                    StrTblprod += "</tr>";

                    var RowProd = 1;

                    if (ds.Tables[3].Rows.Count > 0)
                    {
                        foreach (DataRow dtrow in ds.Tables[3].Rows)
                        {
                            StrTblprod += "<tr id='Tr" + RowProd + "' >";
                            StrTblprod += "<td style='width:100px;text-align:left'> " + dtrow["Process"].ToString() + "";
                            StrTblprod += "<input type='hidden' id='HStyleIdprod" + RowProd + "' value=" + dtrow["StyleId"].ToString() + ">";
                            StrTblprod += "<input type='hidden' id='HAccIdprod" + RowProd + "' value=" + dtrow["Accessory_ID"].ToString() + ">";
                            StrTblprod += "<input type='hidden' id='HTypeIdprod" + RowProd + "' value=" + dtrow["TypeID"].ToString() + ">";
                            StrTblprod += "<input type='hidden' id='HSizeIdprod" + RowProd + "' value=" + dtrow["Size_ID"].ToString() + ">";
                            StrTblprod += "<input type='hidden' id='HColourIdprod" + RowProd + "' value=" + dtrow["Colour_ID"].ToString() + ">";
                            StrTblprod += "<input type='hidden' id='HKeyNumberprod" + RowProd + "' value=" + dtrow["Key_Number"].ToString() + ">";
                            StrTblprod += "<input type='hidden' id='HStylewiseQtyprod" + RowProd + "' value=" + dtrow["Qty"].ToString() + ">";
                            StrTblprod += "<input type='hidden' id='HBuyerIDprod" + RowProd + "' value=" + dtrow["BuyerId"].ToString() + ">";
                            StrTblprod += "<input type='hidden' id='HImportprod" + RowProd + "' value=" + dtrow["Import"].ToString() + ">";
                            StrTblprod += "<input type='hidden' id='HUOMIDprod" + RowProd + "' value=" + dtrow["UOM"].ToString() + ">";
                            StrTblprod += "<input type='hidden' id='HProcessprod" + RowProd + "' value=" + dtrow["Process"].ToString() + ">";
                            StrTblprod += "<input type='hidden' id='HVendorIdprod" + RowProd + "' value=" + dtrow["VendorId"].ToString() + ">";

                            StrTblprod += " </td>";
                            StrTblprod += "<td style='width:100px;text-align:left'> " + dtrow["StyleNo"].ToString() + " </td>";
                            StrTblprod += "<td style='width:100px;text-align:left'>" + dtrow["Key_Number"].ToString() + " </td>";
                            StrTblprod += "<td style='width:60px;text-align:right'>" + Math.Round(float.Parse(dtrow["Qty"].ToString()), 2) + " </td>";
                            StrTblprod += "<td style='width:60px;text-align:right' colspan='2'>";
                            StrTblprod += "<input type='text' id='TxtCurrStockQtyprod" + RowProd + "' value='0' ";
                            StrTblprod += "class='TextBoxGrid' onkeyup='CheckStockQtyprod(this,this.value," + RowProd + ",event) '  style='width:50px;'";
                            StrTblprod += "  onkeypress='return restrictInput(this, event,  integerOnly,3);'></td>";


                            StrTblprod += "</tr>";
                            Rowre += 1;
                        }
                    }
                    else
                    {
                        StrTblprod += "<tr id='Tr" + RowProd + "' >";
                        StrTblprod += "<td colspan='5'>No Record Found !</td>";
                        StrTblprod += "</tr>";

                    }

                    StrTblprod += "</table>";

                    //
                    TableStr = TableStr + OtherTableStr + StrTblereuse + StrTblprod;
                    ///
                    // }
                    //else
                    //{
                    //    TableStr = "1";
                    //}
                }
                else
                {
                    TableStr = "1";
                }
            }
        }
        return TableStr;
    }

    #endregion

    #region Save GridData
    [WebMethod]
    public static string SaveRecord(Gridmaindata[] Gridmaindata, GridSummarydata[] GridSummarydata, string Party, string Ch_WiseRemarks
        , string ChallanNo, string Challandate, string Status, string PurchaseType, string DIssueTo, string Buyer,
       string Compcode, string Company, string Factory, string Username, string Compname, string Mode, string Type
        , string taxJob, string ChallanType, string EwayBillNo, string IssueType, string TCSPer, string CheckPartyStatus)
    {
        string ret = "0";
        General objGen = new General();
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();

        if (IssueType == "Return")
            DIssueTo = "Jobber Return";

        int cnt = 0;

        if (CheckPartyStatus == "Yes")
        {

            string strLot = "SELECT * FROM Tbl_FabricRolls_temp WHERE ChallanNo = @ChallanNo";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ChallanNo", ChallanNo)
            };
            DataSet ds = SqlHelper.ExecuteDataset(conn, CommandType.Text, strLot, parameters);

            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (GridSummarydata rowS in GridSummarydata.ToList())
                {
                    string StockBal = "";

                    if (float.Parse(rowS.CurrQty) > 0)
                    {
                        #region Checking Till Challan Date
                        StockBal = "OL_SP_Acc_Stock '" + Compcode + "','" + rowS.StyleId + "','" + rowS.Key_Number + "','" + rowS.AccID + "','" + rowS.TypeID + "'";
                        StockBal += ",'" + rowS.SizeID + "','" + rowS.ColorID + "',";
                        StockBal += "'" + PurchaseType + "','" + rowS.UOM + "','" + rowS.Process + "','" + rowS.CurrQty + "'";
                        StockBal += ",'" + ChallanNo + "',1,'" + Challandate + "'";

                        DataSet dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StockBal);

                        if (dtt.Tables.Count == 5)
                        {
                            if (dtt.Tables[4].Rows.Count > 0)
                            {
                                if (float.Parse(dtt.Tables[0].Rows[0]["CloseBal"].ToString()) < float.Parse(rowS.CurrQty))
                                {
                                    ret = "A";
                                    ChallanNo = "Item Wise " + rowS.ShowItem + dtt.Tables[0].Rows[0]["CloseBal"].ToString();
                                    cnt = 1;
                                    return ret + "$" + ChallanNo.ToString();
                                }
                                if (float.Parse(dtt.Tables[4].Rows[0]["Qty"].ToString()) < float.Parse(rowS.CurrQty))
                                {
                                    ret = "A";
                                    ChallanNo = "Style Wise " + rowS.ShowItem + dtt.Tables[4].Rows[0]["Qty"].ToString();
                                    cnt = 1;
                                    return ret + "$" + ChallanNo.ToString();
                                }
                            }
                            else
                            {
                                ret = "A";
                                ChallanNo = "Style Wise " + rowS.ShowItem + "0";
                                cnt = 1;
                                return ret + "$" + ChallanNo.ToString();
                            }
                        }
                        else
                        {
                            ret = "A";
                            ChallanNo = rowS.ShowItem + "0";
                            cnt = 1;
                            return ret + "$" + ChallanNo.ToString();
                        }
                        #endregion
                        #region Overall Stock Checking

                        StockBal = "OL_SP_Acc_Stock '" + Compcode + "','" + rowS.StyleId + "','" + rowS.Key_Number + "','" + rowS.AccID + "','" + rowS.TypeID + "'";
                        StockBal += ",'" + rowS.SizeID + "','" + rowS.ColorID + "',";
                        StockBal += "'" + PurchaseType + "','" + rowS.UOM + "','" + rowS.Process + "','" + rowS.CurrQty + "'";
                        StockBal += ",'" + ChallanNo + "',1,''";

                        dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StockBal);

                        if (dtt.Tables.Count == 5)
                        {
                            if (dtt.Tables[4].Rows.Count > 0)
                            {
                                if (float.Parse(dtt.Tables[0].Rows[0]["CloseBal"].ToString()) < float.Parse(rowS.CurrQty))
                                {
                                    ret = "A";
                                    ChallanNo = "Till challan Date Item Wise " + rowS.ShowItem + dtt.Tables[0].Rows[0]["CloseBal"].ToString();
                                    cnt = 1;
                                    return ret + "$" + ChallanNo.ToString();
                                }

                                if (float.Parse(dtt.Tables[4].Rows[0]["Qty"].ToString()) < float.Parse(rowS.CurrQty))
                                {
                                    ret = "A";
                                    ChallanNo = "Till challan Date  Style Wise " + rowS.ShowItem + dtt.Tables[4].Rows[0]["Qty"].ToString();
                                    cnt = 1;
                                    return ret + "$" + ChallanNo.ToString();
                                }


                            }
                            else
                            {
                                ret = "A";
                                ChallanNo = "Style Wise " + rowS.ShowItem + "0";
                                cnt = 1;
                                return ret + "$" + ChallanNo.ToString();

                            }
                        }
                        else
                        {
                            ret = "A";
                            ChallanNo = rowS.ShowItem + "0";
                            cnt = 1;
                            return ret + "$" + ChallanNo.ToString();
                        }
                        #endregion
                    }
                }

                if (cnt == 0)
                {
                    string qry = " Select ISNULL(Max(TranNo),0) +1 from IssueA_Log";
                    var TranNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, qry).ToString();


                    using (SqlTransaction trans = conn.BeginTransaction(IsolationLevel.ReadUncommitted))
                    {

                        string str = "";
                        if (Mode == "0")
                        {

                            if (Status == "Debit Note" || Status == "Reject")
                            {
                                taxJob = "Y";
                            }

                            if (taxJob == "")
                                taxJob = "N";

                            str = "Select dbo.OL_GenrateIssueChallan('" + Type + "','" + Compcode + "','A','" + taxJob + "','" + Challandate + "','N'," + Party + ")";
                            ChallanNo = SqlHelper.ExecuteScalar(trans, CommandType.Text, str).ToString();

                            string strChall_M = "if(not exists(select * from IssueA_M where ChallanNo ='" + ChallanNo + "'";
                            strChall_M += " and compcode='" + Compcode + "'))  ";
                            strChall_M += "  insert into IssueA_M(ChallanNo,CompCode)   values('" + ChallanNo + "','" + Compcode + "')";
                            ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, strChall_M).ToString();

                        }

                        if (ChallanNo.Length < 15)
                        {
                            ret = "A";
                            return ret + "$" + " ChallanNO missmatch !";
                        }

                        qry = "Sp_IssueLog '" + ChallanNo + "','" + Compcode + "','Before','IssueAcc','" + objGen.GetUser() + "','A','" + objGen.GetUserIP() + "','" + TranNo + "' ";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);


                        try
                        {
                            string IssueIDs = "";
                            foreach (Gridmaindata row in Gridmaindata.ToList())
                            {
                                if (float.Parse(row.CurrQty) != 0)
                                {
                                    if ((ChallanNo.Contains("JA") || ChallanNo.Contains("SA")) && row.HSNCode.Length < 6)
                                    {
                                        trans.Rollback();
                                        ret = "A";
                                        return ret + "$" + " ChallanNO missmatch !";
                                    }


                                    SqlParameter[] paramsToStore = new SqlParameter[46];

                                    paramsToStore[0] = new SqlParameter("@Challanno", SqlDbType.VarChar);
                                    paramsToStore[0].Value = ChallanNo;

                                    paramsToStore[1] = new SqlParameter("@ChallannDt", SqlDbType.VarChar);
                                    paramsToStore[1].Value = Challandate;

                                    paramsToStore[2] = new SqlParameter("@Accessory", SqlDbType.VarChar);
                                    paramsToStore[2].Value = row.AccID;

                                    paramsToStore[3] = new SqlParameter("@AType", SqlDbType.VarChar);
                                    paramsToStore[3].Value = row.TypeID;

                                    paramsToStore[4] = new SqlParameter("@Size", SqlDbType.VarChar);
                                    paramsToStore[4].Value = row.SizeID;

                                    paramsToStore[5] = new SqlParameter("@Colour", SqlDbType.VarChar);
                                    paramsToStore[5].Value = row.ColorID;

                                    paramsToStore[6] = new SqlParameter("@Process", SqlDbType.VarChar);
                                    paramsToStore[6].Value = row.Process;

                                    paramsToStore[7] = new SqlParameter("@BalQty", SqlDbType.Decimal);
                                    paramsToStore[7].Value = row.CurrQty;

                                    paramsToStore[8] = new SqlParameter("@import", SqlDbType.VarChar);
                                    paramsToStore[8].Value = PurchaseType;

                                    paramsToStore[9] = new SqlParameter("@uom", SqlDbType.VarChar);
                                    paramsToStore[9].Value = row.UOM;

                                    paramsToStore[10] = new SqlParameter("@vendor", SqlDbType.VarChar);
                                    paramsToStore[10].Value = Party;

                                    paramsToStore[11] = new SqlParameter("@Buyer", SqlDbType.VarChar);
                                    paramsToStore[11].Value = row.Buyer;

                                    paramsToStore[12] = new SqlParameter("@Style", SqlDbType.VarChar);
                                    paramsToStore[12].Value = row.StyleId;

                                    paramsToStore[13] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                                    paramsToStore[13].Value = row.Key_Number;

                                    paramsToStore[14] = new SqlParameter("@LoginName", SqlDbType.VarChar);
                                    paramsToStore[14].Value = Username;

                                    paramsToStore[15] = new SqlParameter("@Compname", SqlDbType.VarChar);
                                    paramsToStore[15].Value = Compname;

                                    paramsToStore[16] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                                    paramsToStore[16].Value = Compcode;

                                    paramsToStore[17] = new SqlParameter("@Factory", SqlDbType.VarChar);
                                    paramsToStore[17].Value = Factory;

                                    paramsToStore[18] = new SqlParameter("@CompID", SqlDbType.VarChar);
                                    paramsToStore[18].Value = Company;

                                    paramsToStore[19] = new SqlParameter("@Grn_ID", SqlDbType.VarChar);
                                    paramsToStore[19].Value = 0;

                                    paramsToStore[20] = new SqlParameter("@Status", SqlDbType.VarChar);
                                    paramsToStore[20].Value = Status;

                                    paramsToStore[21] = new SqlParameter("@ItemWiseRemarks", SqlDbType.VarChar);
                                    paramsToStore[21].Value = row.Remarks;

                                    paramsToStore[22] = new SqlParameter("@BigRemark", SqlDbType.VarChar);
                                    paramsToStore[22].Value = Ch_WiseRemarks;

                                    paramsToStore[23] = new SqlParameter("@Po_no", SqlDbType.VarChar);
                                    paramsToStore[23].Value = row.Po_no;

                                    paramsToStore[24] = new SqlParameter("@Edp_Number", SqlDbType.VarChar);
                                    paramsToStore[24].Value = row.Edp_Number;

                                    paramsToStore[25] = new SqlParameter("@Style_fab_id", SqlDbType.VarChar);
                                    paramsToStore[25].Value = row.Style_fab_id;

                                    paramsToStore[26] = new SqlParameter("@IssueTo", SqlDbType.VarChar);
                                    paramsToStore[26].Value = DIssueTo;

                                    paramsToStore[27] = new SqlParameter("@Mode", SqlDbType.VarChar);
                                    paramsToStore[27].Value = Mode;

                                    paramsToStore[28] = new SqlParameter("@HSNCode", SqlDbType.VarChar);
                                    paramsToStore[28].Value = row.HSNCode;

                                    paramsToStore[29] = new SqlParameter("@Rate", SqlDbType.VarChar);
                                    paramsToStore[29].Value = row.Rate;

                                    paramsToStore[30] = new SqlParameter("@GSTPer", SqlDbType.VarChar);
                                    paramsToStore[30].Value = row.GSTPer;

                                    paramsToStore[31] = new SqlParameter("@Value", SqlDbType.VarChar);
                                    paramsToStore[31].Value = row.Value;

                                    paramsToStore[32] = new SqlParameter("@CGSTRate", SqlDbType.VarChar);
                                    paramsToStore[32].Value = row.CGSTRate;

                                    paramsToStore[33] = new SqlParameter("@CGSTValue", SqlDbType.VarChar);
                                    paramsToStore[33].Value = row.CGSTValue;

                                    paramsToStore[34] = new SqlParameter("@SGSTRate", SqlDbType.VarChar);
                                    paramsToStore[34].Value = row.SGSTRate;

                                    paramsToStore[35] = new SqlParameter("@SGSTValue", SqlDbType.VarChar);
                                    paramsToStore[35].Value = row.SGSTValue;

                                    paramsToStore[36] = new SqlParameter("@IGSTRate", SqlDbType.VarChar);
                                    paramsToStore[36].Value = row.IGSTRate;

                                    paramsToStore[37] = new SqlParameter("@IGSTValue", SqlDbType.VarChar);
                                    paramsToStore[37].Value = row.IGSTValue;

                                    paramsToStore[38] = new SqlParameter("@taxJob", SqlDbType.VarChar);
                                    paramsToStore[38].Value = taxJob;

                                    paramsToStore[39] = new SqlParameter("@ChallanType", SqlDbType.VarChar);
                                    paramsToStore[39].Value = ChallanType;

                                    paramsToStore[40] = new SqlParameter("@EwayBillNo", SqlDbType.VarChar);
                                    paramsToStore[40].Value = EwayBillNo;

                                    paramsToStore[41] = new SqlParameter("@IssueID", SqlDbType.Int);
                                    paramsToStore[41].Value = (row.IssueID == "" ? "0" : row.IssueID);

                                    paramsToStore[42] = new SqlParameter("@PO_id", SqlDbType.Int);
                                    paramsToStore[42].Value = row.PO_id;

                                    paramsToStore[43] = new SqlParameter("@PO_Acc_Issue_Id", SqlDbType.Int);
                                    paramsToStore[43].Value = (row.PO_Acc_Issue_Id == "" ? "0" : row.PO_Acc_Issue_Id);


                                    paramsToStore[44] = new SqlParameter("@TCSPer", SqlDbType.Float);
                                    paramsToStore[44].Value = (TCSPer.Trim() == "" ? "0" : TCSPer);

                                    paramsToStore[45] = new SqlParameter("@TCS_Value", SqlDbType.Float);
                                    paramsToStore[45].Value = (row.TCS_Value.Trim() == "" ? "0" : row.TCS_Value);


                                    ret += SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "Ol_SpSaveIssueChallanAcc_New", paramsToStore).ToString();



                                }
                                else
                                {
                                    IssueIDs += row.IssueID + ",";
                                }
                            }

                            str = "Delete from IssueA where id in (Select Item from dbo.split('" + IssueIDs + "',','))";
                            SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString();

                            string StStatus = "OL_SPUpdateStatus 'A','" + ChallanNo + "','" + Compcode + "'";
                            SqlHelper.ExecuteNonQuery(trans, CommandType.Text, StStatus).ToString();

                            trans.Commit();

                            qry = "Sp_IssueLog '" + ChallanNo + "','" + Compcode + "','After','IssueAcc','" + objGen.GetUser() + "','A','" + objGen.GetUserIP() + "','" + TranNo + "' ";
                            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);

                        }
                        catch
                        {
                            trans.Rollback();
                            ret = "0";
                        }
                        finally
                        {
                            conn.Close();

                        }
                    }
                }
                string strDelM = "";

                var IssueKeyList = from EO in Gridmaindata
                                   group EO by new { EO.Key_Number } into g
                                   select new
                                   {
                                       Key_Number = g.Key.Key_Number
                                   };

                foreach (var item in IssueKeyList)
                {
                    if (item.Key_Number != "")
                    {
                        strDelM = "Sp_Acc_PendingToBeIssue '" + item.Key_Number + "' ";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strDelM).ToString();
                    }
                }

                //foreach (Gridmaindata row in IssueKeyList.ToList())
                //{
                //    if (row.Key_Number != "")
                //    {
                //        strDelM = "Sp_Acc_PendingToBeIssue '" + row.Key_Number + "' ";
                //        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strDelM).ToString();
                //    }
                //}

                string Delflag = "0";

                strDelM = "if(not exists(select * from IssueA where ChallanNo ='" + ChallanNo + "' and compcode='" + Compcode + "'))   begin";
                strDelM += "  Delete IssueA_M where ChallanNo ='" + ChallanNo + "' and compcode='" + Compcode + "'";
                strDelM += "  Select '55555' end   else begin  select '" + ret + "' End";
                Delflag = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strDelM).ToString();
                if (Delflag == "55555")
                    ret = Delflag;

                return ret + "$" + ChallanNo.ToString();
            }
            else
            {
                ret = "Tag Rolls";
                return ret;
            }
        }
        else
        {
            foreach (GridSummarydata rowS in GridSummarydata.ToList())
            {
                string StockBal = "";

                if (float.Parse(rowS.CurrQty) > 0)
                {
                    #region Checking Till Challan Date
                    StockBal = "OL_SP_Acc_Stock '" + Compcode + "','" + rowS.StyleId + "','" + rowS.Key_Number + "','" + rowS.AccID + "','" + rowS.TypeID + "'";
                    StockBal += ",'" + rowS.SizeID + "','" + rowS.ColorID + "',";
                    StockBal += "'" + PurchaseType + "','" + rowS.UOM + "','" + rowS.Process + "','" + rowS.CurrQty + "'";
                    StockBal += ",'" + ChallanNo + "',1,'" + Challandate + "'";

                    DataSet dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StockBal);

                    if (dtt.Tables.Count == 5)
                    {
                        if (dtt.Tables[4].Rows.Count > 0)
                        {
                            if (float.Parse(dtt.Tables[0].Rows[0]["CloseBal"].ToString()) < float.Parse(rowS.CurrQty))
                            {
                                ret = "A";
                                ChallanNo = "Item Wise " + rowS.ShowItem + dtt.Tables[0].Rows[0]["CloseBal"].ToString();
                                cnt = 1;
                                return ret + "$" + ChallanNo.ToString();
                            }
                            if (float.Parse(dtt.Tables[4].Rows[0]["Qty"].ToString()) < float.Parse(rowS.CurrQty))
                            {
                                ret = "A";
                                ChallanNo = "Style Wise " + rowS.ShowItem + dtt.Tables[4].Rows[0]["Qty"].ToString();
                                cnt = 1;
                                return ret + "$" + ChallanNo.ToString();
                            }
                        }
                        else
                        {
                            ret = "A";
                            ChallanNo = "Style Wise " + rowS.ShowItem + "0";
                            cnt = 1;
                            return ret + "$" + ChallanNo.ToString();
                        }
                    }
                    else
                    {
                        ret = "A";
                        ChallanNo = rowS.ShowItem + "0";
                        cnt = 1;
                        return ret + "$" + ChallanNo.ToString();
                    }
                    #endregion
                    #region Overall Stock Checking

                    StockBal = "OL_SP_Acc_Stock '" + Compcode + "','" + rowS.StyleId + "','" + rowS.Key_Number + "','" + rowS.AccID + "','" + rowS.TypeID + "'";
                    StockBal += ",'" + rowS.SizeID + "','" + rowS.ColorID + "',";
                    StockBal += "'" + PurchaseType + "','" + rowS.UOM + "','" + rowS.Process + "','" + rowS.CurrQty + "'";
                    StockBal += ",'" + ChallanNo + "',1,''";

                    dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, StockBal);

                    if (dtt.Tables.Count == 5)
                    {
                        if (dtt.Tables[4].Rows.Count > 0)
                        {
                            if (float.Parse(dtt.Tables[0].Rows[0]["CloseBal"].ToString()) < float.Parse(rowS.CurrQty))
                            {
                                ret = "A";
                                ChallanNo = "Till challan Date Item Wise " + rowS.ShowItem + dtt.Tables[0].Rows[0]["CloseBal"].ToString();
                                cnt = 1;
                                return ret + "$" + ChallanNo.ToString();
                            }

                            if (float.Parse(dtt.Tables[4].Rows[0]["Qty"].ToString()) < float.Parse(rowS.CurrQty))
                            {
                                ret = "A";
                                ChallanNo = "Till challan Date  Style Wise " + rowS.ShowItem + dtt.Tables[4].Rows[0]["Qty"].ToString();
                                cnt = 1;
                                return ret + "$" + ChallanNo.ToString();
                            }


                        }
                        else
                        {
                            ret = "A";
                            ChallanNo = "Style Wise " + rowS.ShowItem + "0";
                            cnt = 1;
                            return ret + "$" + ChallanNo.ToString();

                        }
                    }
                    else
                    {
                        ret = "A";
                        ChallanNo = rowS.ShowItem + "0";
                        cnt = 1;
                        return ret + "$" + ChallanNo.ToString();
                    }
                    #endregion
                }
            }

            if (cnt == 0)
            {
                string qry = " Select ISNULL(Max(TranNo),0) +1 from IssueA_Log";
                var TranNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, qry).ToString();


                using (SqlTransaction trans = conn.BeginTransaction(IsolationLevel.ReadUncommitted))
                {

                    string str = "";
                    if (Mode == "0")
                    {

                        if (Status == "Debit Note" || Status == "Reject")
                        {
                            taxJob = "Y";
                        }

                        if (taxJob == "")
                            taxJob = "N";

                        str = "Select dbo.OL_GenrateIssueChallan('" + Type + "','" + Compcode + "','A','" + taxJob + "','" + Challandate + "','N'," + Party + ")";
                        ChallanNo = SqlHelper.ExecuteScalar(trans, CommandType.Text, str).ToString();

                        string strChall_M = "if(not exists(select * from IssueA_M where ChallanNo ='" + ChallanNo + "'";
                        strChall_M += " and compcode='" + Compcode + "'))  ";
                        strChall_M += "  insert into IssueA_M(ChallanNo,CompCode)   values('" + ChallanNo + "','" + Compcode + "')";
                        ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, strChall_M).ToString();

                    }

                    if (ChallanNo.Length < 15)
                    {
                        ret = "A";
                        return ret + "$" + " ChallanNO missmatch !";
                    }

                    qry = "Sp_IssueLog '" + ChallanNo + "','" + Compcode + "','Before','IssueAcc','" + objGen.GetUser() + "','A','" + objGen.GetUserIP() + "','" + TranNo + "' ";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);


                    try
                    {
                        string IssueIDs = "";
                        foreach (Gridmaindata row in Gridmaindata.ToList())
                        {
                            if (float.Parse(row.CurrQty) != 0)
                            {
                                if ((ChallanNo.Contains("JA") || ChallanNo.Contains("SA")) && row.HSNCode.Length < 6)
                                {
                                    trans.Rollback();
                                    ret = "A";
                                    return ret + "$" + " ChallanNO missmatch !";
                                }


                                SqlParameter[] paramsToStore = new SqlParameter[46];

                                paramsToStore[0] = new SqlParameter("@Challanno", SqlDbType.VarChar);
                                paramsToStore[0].Value = ChallanNo;

                                paramsToStore[1] = new SqlParameter("@ChallannDt", SqlDbType.VarChar);
                                paramsToStore[1].Value = Challandate;

                                paramsToStore[2] = new SqlParameter("@Accessory", SqlDbType.VarChar);
                                paramsToStore[2].Value = row.AccID;

                                paramsToStore[3] = new SqlParameter("@AType", SqlDbType.VarChar);
                                paramsToStore[3].Value = row.TypeID;

                                paramsToStore[4] = new SqlParameter("@Size", SqlDbType.VarChar);
                                paramsToStore[4].Value = row.SizeID;

                                paramsToStore[5] = new SqlParameter("@Colour", SqlDbType.VarChar);
                                paramsToStore[5].Value = row.ColorID;

                                paramsToStore[6] = new SqlParameter("@Process", SqlDbType.VarChar);
                                paramsToStore[6].Value = row.Process;

                                paramsToStore[7] = new SqlParameter("@BalQty", SqlDbType.Decimal);
                                paramsToStore[7].Value = row.CurrQty;

                                paramsToStore[8] = new SqlParameter("@import", SqlDbType.VarChar);
                                paramsToStore[8].Value = PurchaseType;

                                paramsToStore[9] = new SqlParameter("@uom", SqlDbType.VarChar);
                                paramsToStore[9].Value = row.UOM;

                                paramsToStore[10] = new SqlParameter("@vendor", SqlDbType.VarChar);
                                paramsToStore[10].Value = Party;

                                paramsToStore[11] = new SqlParameter("@Buyer", SqlDbType.VarChar);
                                paramsToStore[11].Value = row.Buyer;

                                paramsToStore[12] = new SqlParameter("@Style", SqlDbType.VarChar);
                                paramsToStore[12].Value = row.StyleId;

                                paramsToStore[13] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                                paramsToStore[13].Value = row.Key_Number;

                                paramsToStore[14] = new SqlParameter("@LoginName", SqlDbType.VarChar);
                                paramsToStore[14].Value = Username;

                                paramsToStore[15] = new SqlParameter("@Compname", SqlDbType.VarChar);
                                paramsToStore[15].Value = Compname;

                                paramsToStore[16] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                                paramsToStore[16].Value = Compcode;

                                paramsToStore[17] = new SqlParameter("@Factory", SqlDbType.VarChar);
                                paramsToStore[17].Value = Factory;

                                paramsToStore[18] = new SqlParameter("@CompID", SqlDbType.VarChar);
                                paramsToStore[18].Value = Company;

                                paramsToStore[19] = new SqlParameter("@Grn_ID", SqlDbType.VarChar);
                                paramsToStore[19].Value = 0;

                                paramsToStore[20] = new SqlParameter("@Status", SqlDbType.VarChar);
                                paramsToStore[20].Value = Status;

                                paramsToStore[21] = new SqlParameter("@ItemWiseRemarks", SqlDbType.VarChar);
                                paramsToStore[21].Value = row.Remarks;

                                paramsToStore[22] = new SqlParameter("@BigRemark", SqlDbType.VarChar);
                                paramsToStore[22].Value = Ch_WiseRemarks;

                                paramsToStore[23] = new SqlParameter("@Po_no", SqlDbType.VarChar);
                                paramsToStore[23].Value = row.Po_no;

                                paramsToStore[24] = new SqlParameter("@Edp_Number", SqlDbType.VarChar);
                                paramsToStore[24].Value = row.Edp_Number;

                                paramsToStore[25] = new SqlParameter("@Style_fab_id", SqlDbType.VarChar);
                                paramsToStore[25].Value = row.Style_fab_id;

                                paramsToStore[26] = new SqlParameter("@IssueTo", SqlDbType.VarChar);
                                paramsToStore[26].Value = DIssueTo;

                                paramsToStore[27] = new SqlParameter("@Mode", SqlDbType.VarChar);
                                paramsToStore[27].Value = Mode;

                                paramsToStore[28] = new SqlParameter("@HSNCode", SqlDbType.VarChar);
                                paramsToStore[28].Value = row.HSNCode;

                                paramsToStore[29] = new SqlParameter("@Rate", SqlDbType.VarChar);
                                paramsToStore[29].Value = row.Rate;

                                paramsToStore[30] = new SqlParameter("@GSTPer", SqlDbType.VarChar);
                                paramsToStore[30].Value = row.GSTPer;

                                paramsToStore[31] = new SqlParameter("@Value", SqlDbType.VarChar);
                                paramsToStore[31].Value = row.Value;

                                paramsToStore[32] = new SqlParameter("@CGSTRate", SqlDbType.VarChar);
                                paramsToStore[32].Value = row.CGSTRate;

                                paramsToStore[33] = new SqlParameter("@CGSTValue", SqlDbType.VarChar);
                                paramsToStore[33].Value = row.CGSTValue;

                                paramsToStore[34] = new SqlParameter("@SGSTRate", SqlDbType.VarChar);
                                paramsToStore[34].Value = row.SGSTRate;

                                paramsToStore[35] = new SqlParameter("@SGSTValue", SqlDbType.VarChar);
                                paramsToStore[35].Value = row.SGSTValue;

                                paramsToStore[36] = new SqlParameter("@IGSTRate", SqlDbType.VarChar);
                                paramsToStore[36].Value = row.IGSTRate;

                                paramsToStore[37] = new SqlParameter("@IGSTValue", SqlDbType.VarChar);
                                paramsToStore[37].Value = row.IGSTValue;

                                paramsToStore[38] = new SqlParameter("@taxJob", SqlDbType.VarChar);
                                paramsToStore[38].Value = taxJob;

                                paramsToStore[39] = new SqlParameter("@ChallanType", SqlDbType.VarChar);
                                paramsToStore[39].Value = ChallanType;

                                paramsToStore[40] = new SqlParameter("@EwayBillNo", SqlDbType.VarChar);
                                paramsToStore[40].Value = EwayBillNo;

                                paramsToStore[41] = new SqlParameter("@IssueID", SqlDbType.Int);
                                paramsToStore[41].Value = (row.IssueID == "" ? "0" : row.IssueID);

                                paramsToStore[42] = new SqlParameter("@PO_id", SqlDbType.Int);
                                paramsToStore[42].Value = row.PO_id;

                                paramsToStore[43] = new SqlParameter("@PO_Acc_Issue_Id", SqlDbType.Int);
                                paramsToStore[43].Value = (row.PO_Acc_Issue_Id == "" ? "0" : row.PO_Acc_Issue_Id);


                                paramsToStore[44] = new SqlParameter("@TCSPer", SqlDbType.Float);
                                paramsToStore[44].Value = (TCSPer.Trim() == "" ? "0" : TCSPer);

                                paramsToStore[45] = new SqlParameter("@TCS_Value", SqlDbType.Float);
                                paramsToStore[45].Value = (row.TCS_Value.Trim() == "" ? "0" : row.TCS_Value);


                                ret += SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "Ol_SpSaveIssueChallanAcc_New", paramsToStore).ToString();



                            }
                            else
                            {
                                IssueIDs += row.IssueID + ",";
                            }
                        }

                        str = "Delete from IssueA where id in (Select Item from dbo.split('" + IssueIDs + "',','))";
                        SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString();

                        string StStatus = "OL_SPUpdateStatus 'A','" + ChallanNo + "','" + Compcode + "'";
                        SqlHelper.ExecuteNonQuery(trans, CommandType.Text, StStatus).ToString();

                        trans.Commit();

                        qry = "Sp_IssueLog '" + ChallanNo + "','" + Compcode + "','After','IssueAcc','" + objGen.GetUser() + "','A','" + objGen.GetUserIP() + "','" + TranNo + "' ";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);

                    }
                    catch
                    {
                        trans.Rollback();
                        ret = "0";
                    }
                    finally
                    {
                        conn.Close();

                    }
                }
            }
            string strDelM = "";

            var IssueKeyList = from EO in Gridmaindata
                               group EO by new { EO.Key_Number } into g
                               select new
                               {
                                   Key_Number = g.Key.Key_Number
                               };

            foreach (var item in IssueKeyList)
            {
                if (item.Key_Number != "")
                {
                    strDelM = "Sp_Acc_PendingToBeIssue '" + item.Key_Number + "' ";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strDelM).ToString();
                }
            }

            //foreach (Gridmaindata row in IssueKeyList.ToList())
            //{
            //    if (row.Key_Number != "")
            //    {
            //        strDelM = "Sp_Acc_PendingToBeIssue '" + row.Key_Number + "' ";
            //        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strDelM).ToString();
            //    }
            //}

            string Delflag = "0";

            strDelM = "if(not exists(select * from IssueA where ChallanNo ='" + ChallanNo + "' and compcode='" + Compcode + "'))   begin";
            strDelM += "  Delete IssueA_M where ChallanNo ='" + ChallanNo + "' and compcode='" + Compcode + "'";
            strDelM += "  Select '55555' end   else begin  select '" + ret + "' End";
            Delflag = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strDelM).ToString();
            if (Delflag == "55555")
                ret = Delflag;

            return ret + "$" + ChallanNo.ToString();
        }
    }

    public class Gridmaindata
    {

        public string Key_Number { get; set; }
        public string StyleId { get; set; }
        public string AccID { get; set; }
        public string TypeID { get; set; }
        public string SizeID { get; set; }
        public string ColorID { get; set; }
        public string CurrQty { get; set; }
        public string Remarks { get; set; }
        public string UniqueName { get; set; }
        public string Process { get; set; }
        public string UOM { get; set; }
        public string Po_no { get; set; }
        public string Edp_Number { get; set; }
        public string Style_fab_id { get; set; }
        public string ShowItem { get; set; }

        public string HSNCode { get; set; }
        public string Rate { get; set; }
        public string GSTPer { get; set; }
        public string Value { get; set; }
        public string CGSTRate { get; set; }
        public string CGSTValue { get; set; }
        public string SGSTRate { get; set; }
        public string SGSTValue { get; set; }
        public string IGSTRate { get; set; }
        public string IGSTValue { get; set; }
        public string IssueID { get; set; }
        public string Buyer { get; set; }
        public string PO_id { get; set; }
        public string PO_Acc_Issue_Id { get; set; }
        public string TCS_Value { get; set; }
    }
    public class GridSummarydata
    {

        public string Key_Number { get; set; }
        public string StyleId { get; set; }
        public string AccID { get; set; }
        public string TypeID { get; set; }
        public string SizeID { get; set; }
        public string ColorID { get; set; }
        public string CurrQty { get; set; }
        public string Remarks { get; set; }
        public string UniqueName { get; set; }
        public string Process { get; set; }
        public string UOM { get; set; }
        public string Po_no { get; set; }
        public string Edp_Number { get; set; }
        public string Style_fab_id { get; set; }
        public string ShowItem { get; set; }
        public string TCS_Value { get; set; }

    }
    #endregion
    #region Bind Grid Grnwise data
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrnWise(string Compcode, string Type, string PurStatus, string PurchaseType, string IssueTo, string Party, string Buyer, string Style, string Key_Number, string Bind, string ReferenceNo, string AccIds, string Typeids, string Sizeids, string colourids, string UOMID, string Process)
    {
        DataTable dt = null;
        string str = "";
        str = "OL_SPBindGrnWise '" + Compcode + "','" + Type + "','" + PurStatus + "','" + PurchaseType + "','" + IssueTo + "','" + Party + "','" + Buyer + "','" + Style + "','" + Key_Number + "','" + ReferenceNo + "','" + AccIds + "','" + Typeids + "','" + Sizeids + "','" + colourids + "','" + UOMID + "','" +
            Process + "', " + Bind + "";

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
    #region Bind Open Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindopenGrid(string Compcode, string ChallanNo, string DaysRight
        , string Party, string Buyer, string Style, string FabricTypeEdit, string PurchaseTypeEdit, string PurchaseStatusEdit, string ChallanType)
    {
        DataTable dt = null;
        string str = "";
        ChallanNo = (ChallanNo == "XXXX" ? "" : ChallanNo);

        str = "OL_SPOpenChallan_New '" + Compcode + "','" + ChallanNo.Trim() + "'," + DaysRight + ",1,'" + Party + "','" + Buyer + "','" + Style + "',";
        str += "'" + FabricTypeEdit + "','" + PurchaseTypeEdit + "' ,'" + PurchaseStatusEdit + "','" + ChallanType + "'  ";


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
    #region Bind Challan No at open Time
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CChallan[] BindChallan(string Compcode, string ChallanNo, string DaysRight, string Party, string Buyer, string Style)
    {
        DataTable dt = new DataTable();
        List<CChallan> details = new List<CChallan>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            ChallanNo = (ChallanNo == "XXXX" ? "" : ChallanNo);
            str = "OL_SPOpenChallan '" + Compcode + "','" + ChallanNo.Trim() + "'," + DaysRight + ",0,'" + Party + "','" + Buyer + "','" + Style + "'";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CChallan Common = new CChallan();
                    Common.DataId = dtrow["ChallanNo"].ToString();
                    Common.DataValue = dtrow["ChallanNo"].ToString();

                    details.Add(Common);
                }
            }
        }
        return details.ToArray();
    }
    public class CChallan
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
    #region  Transfer StockQty
    [WebMethod]
    public static string TransferStockData(StockClass[] StockClass, string Compcode, string Company, string Factory, string USERNM)
    {
        string ret = "0";

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();

        string str = "Select dbo.ol_GenrateGRN_No('2','" + Compcode + "','A','',338)";
        string NewqGRnNo = "";
        NewqGRnNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();


        using (SqlTransaction trans = conn.BeginTransaction())
        {
            try
            {

                foreach (StockClass row in StockClass.ToList())
                {
                    SqlParameter[] paramsToStore = new SqlParameter[25];

                    paramsToStore[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
                    paramsToStore[0].Value = Compcode;

                    paramsToStore[1] = new SqlParameter("@NewKey_Number", SqlDbType.VarChar);
                    paramsToStore[1].Value = row.NewKey_Number;

                    paramsToStore[2] = new SqlParameter("@NewBuyer", SqlDbType.VarChar);
                    paramsToStore[2].Value = row.NewBuyer;

                    paramsToStore[3] = new SqlParameter("@NewStyleId", SqlDbType.VarChar);
                    paramsToStore[3].Value = row.NewStyleId;

                    paramsToStore[4] = new SqlParameter("@NewAccId", SqlDbType.VarChar);
                    paramsToStore[4].Value = row.NewAccId;

                    paramsToStore[5] = new SqlParameter("@NewTypeId", SqlDbType.VarChar);
                    paramsToStore[5].Value = row.NewTypeId;

                    paramsToStore[6] = new SqlParameter("@NewSizeId", SqlDbType.VarChar);
                    paramsToStore[6].Value = row.NewSizeId;

                    paramsToStore[7] = new SqlParameter("@NewColourId", SqlDbType.Decimal);
                    paramsToStore[7].Value = row.NewColourId;

                    paramsToStore[8] = new SqlParameter("@NewUOMID", SqlDbType.VarChar);
                    paramsToStore[8].Value = row.NewUOMID;

                    paramsToStore[9] = new SqlParameter("@NewProcess", SqlDbType.VarChar);
                    paramsToStore[9].Value = row.NewProcess;

                    paramsToStore[10] = new SqlParameter("@OldKey_Number", SqlDbType.VarChar);
                    paramsToStore[10].Value = row.OldKey_Number;

                    paramsToStore[11] = new SqlParameter("@OldStyleId", SqlDbType.VarChar);
                    paramsToStore[11].Value = row.OldStyleId;

                    paramsToStore[12] = new SqlParameter("@OldAccId", SqlDbType.VarChar);
                    paramsToStore[12].Value = row.OldAccId;

                    paramsToStore[13] = new SqlParameter("@OldTypeId", SqlDbType.VarChar);
                    paramsToStore[13].Value = row.OldTypeId;

                    paramsToStore[14] = new SqlParameter("@OldSizeId", SqlDbType.VarChar);
                    paramsToStore[14].Value = row.OldSizeId;

                    paramsToStore[15] = new SqlParameter("@OldColourId", SqlDbType.VarChar);
                    paramsToStore[15].Value = row.OldColourId;

                    paramsToStore[16] = new SqlParameter("@OldBuyerId", SqlDbType.VarChar);
                    paramsToStore[16].Value = row.OldBuyerId;

                    paramsToStore[17] = new SqlParameter("@CurrQty", SqlDbType.VarChar);
                    paramsToStore[17].Value = row.CurrQty;

                    paramsToStore[18] = new SqlParameter("@GRNQty", SqlDbType.VarChar);
                    paramsToStore[18].Value = 0;

                    paramsToStore[19] = new SqlParameter("@Company", SqlDbType.VarChar);
                    paramsToStore[19].Value = Company;

                    paramsToStore[20] = new SqlParameter("@Factory", SqlDbType.VarChar);
                    paramsToStore[20].Value = Factory;

                    paramsToStore[21] = new SqlParameter("@USERNM", SqlDbType.VarChar);
                    paramsToStore[21].Value = USERNM;

                    paramsToStore[22] = new SqlParameter("@compname", SqlDbType.VarChar);
                    paramsToStore[22].Value = HttpContext.Current.Request.UserHostAddress;

                    paramsToStore[23] = new SqlParameter("@IssueChallan", SqlDbType.VarChar);
                    paramsToStore[23].Value = row.IssChallanNo;

                    paramsToStore[24] = new SqlParameter("@Grn_no", SqlDbType.VarChar);
                    paramsToStore[24].Value = NewqGRnNo;

                    ret = SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "Ol_TransferReusable", paramsToStore).ToString();
                }

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                ret = "0";
            }
            finally
            {
                conn.Close();
            }
        }


        return ret.ToString();
    }
    public class StockClass
    {

        public string NewKey_Number { get; set; }
        public string NewBuyer { get; set; }
        public string NewStyleId { get; set; }
        public string NewAccId { get; set; }
        public string NewTypeId { get; set; }
        public string NewSizeId { get; set; }
        public string NewColourId { get; set; }
        public string NewUOMID { get; set; }
        public string NewProcess { get; set; }
        public string OldKey_Number { get; set; }
        public string OldStyleId { get; set; }
        public string OldAccId { get; set; }
        public string OldTypeId { get; set; }
        public string OldSizeId { get; set; }
        public string OldColourId { get; set; }
        public string OldBuyerId { get; set; }
        public string CurrQty { get; set; }
        public string GRNQty { get; set; }
        public string Compcode { get; set; }
        public string Company { get; set; }
        public string Factory { get; set; }
        public string USERNM { get; set; }
        public string IssChallanNo { get; set; }
        public string IssCompcode { get; set; }
        public string OldProcess { get; set; }
        public string OldUOMId { get; set; }
        public string OldImport { get; set; }
        public string OldVendorId { get; set; }
    }

    #endregion
    #region  Split GRn Stock
    [WebMethod]
    public static string SplitGrnStock(StockClass[] StockClass, string Compcode, string Company, string Factory, string USERNM)
    {
        string ret = "0";

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();

        //string str = "Select dbo.ol_GenrateGRN_No('2','" + Compcode + "','A','')";
        string NewqGRnNo = "";
        //NewqGRnNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();


        using (SqlTransaction trans = conn.BeginTransaction())
        {
            try
            {

                foreach (StockClass row in StockClass.ToList())
                {
                    SqlParameter[] paramsToStore = new SqlParameter[25];

                    paramsToStore[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
                    paramsToStore[0].Value = Compcode;

                    paramsToStore[1] = new SqlParameter("@NewKey_Number", SqlDbType.VarChar);
                    paramsToStore[1].Value = row.NewKey_Number;

                    paramsToStore[2] = new SqlParameter("@NewBuyer", SqlDbType.VarChar);
                    paramsToStore[2].Value = row.NewBuyer;

                    paramsToStore[3] = new SqlParameter("@NewStyleId", SqlDbType.VarChar);
                    paramsToStore[3].Value = row.NewStyleId;

                    paramsToStore[4] = new SqlParameter("@NewAccId", SqlDbType.VarChar);
                    paramsToStore[4].Value = row.NewAccId;

                    paramsToStore[5] = new SqlParameter("@NewTypeId", SqlDbType.VarChar);
                    paramsToStore[5].Value = row.NewTypeId;

                    paramsToStore[6] = new SqlParameter("@NewSizeId", SqlDbType.VarChar);
                    paramsToStore[6].Value = row.NewSizeId;

                    paramsToStore[7] = new SqlParameter("@NewColourId", SqlDbType.Decimal);
                    paramsToStore[7].Value = row.NewColourId;

                    paramsToStore[8] = new SqlParameter("@NewUOMID", SqlDbType.VarChar);
                    paramsToStore[8].Value = row.NewUOMID;

                    paramsToStore[9] = new SqlParameter("@NewProcess", SqlDbType.VarChar);
                    paramsToStore[9].Value = row.NewProcess;

                    paramsToStore[10] = new SqlParameter("@OldKey_Number", SqlDbType.VarChar);
                    paramsToStore[10].Value = row.OldKey_Number;

                    paramsToStore[11] = new SqlParameter("@OldStyleId", SqlDbType.VarChar);
                    paramsToStore[11].Value = row.OldStyleId;

                    paramsToStore[12] = new SqlParameter("@OldAccId", SqlDbType.VarChar);
                    paramsToStore[12].Value = row.OldAccId;

                    paramsToStore[13] = new SqlParameter("@OldTypeId", SqlDbType.VarChar);
                    paramsToStore[13].Value = row.OldTypeId;

                    paramsToStore[14] = new SqlParameter("@OldSizeId", SqlDbType.VarChar);
                    paramsToStore[14].Value = row.OldSizeId;

                    paramsToStore[15] = new SqlParameter("@OldColourId", SqlDbType.VarChar);
                    paramsToStore[15].Value = row.OldColourId;

                    paramsToStore[16] = new SqlParameter("@OldBuyerId", SqlDbType.VarChar);
                    paramsToStore[16].Value = row.OldBuyerId;

                    paramsToStore[17] = new SqlParameter("@CurrQty", SqlDbType.VarChar);
                    paramsToStore[17].Value = row.CurrQty;

                    paramsToStore[18] = new SqlParameter("@Company", SqlDbType.VarChar);
                    paramsToStore[18].Value = Company;

                    paramsToStore[19] = new SqlParameter("@Factory", SqlDbType.VarChar);
                    paramsToStore[19].Value = Factory;

                    paramsToStore[20] = new SqlParameter("@USERNM", SqlDbType.VarChar);
                    paramsToStore[20].Value = USERNM;

                    paramsToStore[21] = new SqlParameter("@compname", SqlDbType.VarChar);
                    paramsToStore[21].Value = HttpContext.Current.Request.UserHostAddress;

                    paramsToStore[22] = new SqlParameter("@IssChallanNo", SqlDbType.VarChar);
                    paramsToStore[22].Value = row.IssChallanNo;

                    paramsToStore[23] = new SqlParameter("@IssCompcode", SqlDbType.VarChar);
                    paramsToStore[23].Value = row.IssCompcode;

                    paramsToStore[24] = new SqlParameter("@Grn_no", SqlDbType.VarChar);
                    paramsToStore[24].Value = NewqGRnNo;

                    ret = SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "Ol_SplitGRN", paramsToStore).ToString();
                }

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                ret = "0";
            }
            finally
            {
                conn.Close();
            }
        }


        return ret.ToString();
    }


    #endregion
    #region  Transfer Production Stock
    [WebMethod]
    public static string TransferProdStock(StockClass[] StockClass, string Compcode, string Company, string Factory, string USERNM, string Vendor)
    {
        string ret = "0";

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();

        using (SqlTransaction trans = conn.BeginTransaction())
        {
            try
            {
                string NewqGRnNo = "";
                int cnt = 0;
                foreach (StockClass row in StockClass.ToList())
                {
                    if (cnt == 0)
                    {
                        string str = "Select dbo.ol_GenrateGRN_No('2','" + Compcode + "','A',''," + row.OldVendorId + ")";
                        NewqGRnNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
                        cnt++;
                    }

                    SqlParameter[] paramsToStore = new SqlParameter[29];
                    paramsToStore[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
                    paramsToStore[0].Value = Compcode;

                    paramsToStore[1] = new SqlParameter("@NewKey_Number", SqlDbType.VarChar);
                    paramsToStore[1].Value = row.NewKey_Number;

                    paramsToStore[2] = new SqlParameter("@NewBuyer", SqlDbType.VarChar);
                    paramsToStore[2].Value = row.NewBuyer;

                    paramsToStore[3] = new SqlParameter("@NewStyleId", SqlDbType.VarChar);
                    paramsToStore[3].Value = row.NewStyleId;

                    paramsToStore[4] = new SqlParameter("@NewAccId", SqlDbType.VarChar);
                    paramsToStore[4].Value = row.NewAccId;

                    paramsToStore[5] = new SqlParameter("@NewTypeId", SqlDbType.VarChar);
                    paramsToStore[5].Value = row.NewTypeId;

                    paramsToStore[6] = new SqlParameter("@NewSizeId", SqlDbType.VarChar);
                    paramsToStore[6].Value = row.NewSizeId;

                    paramsToStore[7] = new SqlParameter("@NewColourId", SqlDbType.Decimal);
                    paramsToStore[7].Value = row.NewColourId;

                    paramsToStore[8] = new SqlParameter("@NewUOMID", SqlDbType.VarChar);
                    paramsToStore[8].Value = row.NewUOMID;

                    paramsToStore[9] = new SqlParameter("@NewProcess", SqlDbType.VarChar);
                    paramsToStore[9].Value = row.NewProcess;

                    paramsToStore[10] = new SqlParameter("@OldKey_Number", SqlDbType.VarChar);
                    paramsToStore[10].Value = row.OldKey_Number;

                    paramsToStore[11] = new SqlParameter("@OldStyleId", SqlDbType.VarChar);
                    paramsToStore[11].Value = row.OldStyleId;

                    paramsToStore[12] = new SqlParameter("@OldAccId", SqlDbType.VarChar);
                    paramsToStore[12].Value = row.OldAccId;

                    paramsToStore[13] = new SqlParameter("@OldTypeId", SqlDbType.VarChar);
                    paramsToStore[13].Value = row.OldTypeId;

                    paramsToStore[14] = new SqlParameter("@OldSizeId", SqlDbType.VarChar);
                    paramsToStore[14].Value = row.OldSizeId;

                    paramsToStore[15] = new SqlParameter("@OldColourId", SqlDbType.VarChar);
                    paramsToStore[15].Value = row.OldColourId;

                    paramsToStore[16] = new SqlParameter("@OldBuyerId", SqlDbType.VarChar);
                    paramsToStore[16].Value = row.OldBuyerId;

                    paramsToStore[17] = new SqlParameter("@CurrQty", SqlDbType.VarChar);
                    paramsToStore[17].Value = row.CurrQty;

                    paramsToStore[18] = new SqlParameter("@Company", SqlDbType.VarChar);
                    paramsToStore[18].Value = Company;

                    paramsToStore[19] = new SqlParameter("@Factory", SqlDbType.VarChar);
                    paramsToStore[19].Value = Factory;

                    paramsToStore[20] = new SqlParameter("@USERNM", SqlDbType.VarChar);
                    paramsToStore[20].Value = USERNM;

                    paramsToStore[21] = new SqlParameter("@compname", SqlDbType.VarChar);
                    paramsToStore[21].Value = HttpContext.Current.Request.UserHostAddress;

                    paramsToStore[22] = new SqlParameter("@IssChallanNo", SqlDbType.VarChar);
                    paramsToStore[22].Value = row.IssChallanNo;

                    paramsToStore[23] = new SqlParameter("@IssCompcode", SqlDbType.VarChar);
                    paramsToStore[23].Value = row.IssCompcode;

                    paramsToStore[24] = new SqlParameter("@Grn_no", SqlDbType.VarChar);
                    paramsToStore[24].Value = NewqGRnNo;

                    paramsToStore[25] = new SqlParameter("@VendorId", SqlDbType.VarChar);
                    paramsToStore[25].Value = row.OldVendorId;

                    paramsToStore[26] = new SqlParameter("@OldProcess", SqlDbType.VarChar);
                    paramsToStore[26].Value = row.OldProcess;

                    paramsToStore[27] = new SqlParameter("@OldUOMId", SqlDbType.VarChar);
                    paramsToStore[27].Value = row.OldUOMId;

                    paramsToStore[28] = new SqlParameter("@OldImport", SqlDbType.VarChar);
                    paramsToStore[28].Value = row.OldImport;

                    ret = SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "Ol_TransferProdStock", paramsToStore).ToString();

                }

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                ret = "0";
            }
            finally
            {
                conn.Close();
            }
        }


        return ret.ToString();
    }


    #endregion
    #region Bind Print Criteria
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CPrintCriteria[] BindPrintCriteria()
    {
        DataTable dt = new DataTable();
        List<CPrintCriteria> details = new List<CPrintCriteria>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            str = "  Select Sel,Print_Type From Print_Type Where ";
            str += "   Print_For = 'Issue_Acc' And Isnull(CompCode,'') = '' Order by Top_Down";

            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CPrintCriteria LPrintCriteria = new CPrintCriteria();
                    LPrintCriteria.Sel = dtrow["Sel"].ToString();
                    LPrintCriteria.Print_Type = dtrow["Print_Type"].ToString();

                    details.Add(LPrintCriteria);
                }
            }
        }
        return details.ToArray();
    }
    public class CPrintCriteria
    {
        public string Sel { get; set; }
        public string Print_Type { get; set; }
    }
    #endregion
    #region Get All Locked Unlocked Challan
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] GetAllTypeGRN(string MatType, string Compcode, string FromPrintChalanNo, string TOPrintChalanNo)
    {

        DataTable dt = new DataTable();
        List<CCommonClass> details = new List<CCommonClass>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strbind = "";


            strbind = "   Select I.ChallanNo,max(case when Left(isNull(C.Gst_no,''),2) <> Left(Isnull(V.Gst_no,''),2)  ";
            strbind += "  then 'SGST' else 'IGST' end)  PTYGST,";
            strbind += " max(isnull(case when (Not ISNULL(EwayBillLock,0) In (1,2) and Isnull(Vpm.CompCode,'') <> I.Compcode ";
            strbind += " and I.ChallanDt >= '05-MAY-2018' And Isnull(GST_BillNo,'') = '' And Isnull(Q.Amount,0) > 50000) ";
            strbind += " then 1 else 0 End,0))  EWAY_Lock ";
            strbind += "  into #TempChallan ";
            strbind += "  from issueA I ";
            strbind += "  Left Join 	( ";
            strbind += "  Select Challanno, CompCode, Sum((Qty_issue * Rate) + Isnull(SGST_VAlue,0) + isNull(CGST_VAlue,0) + ";
            strbind += "  isNull (IGST_VAlue,0)) Amount ";
            strbind += "  From IssueA ";
            strbind += "  Group by Challanno, CompCode ";
            strbind += "  ) As Q  ";
            strbind += "  On I.Challanno = Q.Challanno And I.CompCode = Q.CompCode ";
            strbind += "  Left Join Pty_mt   		V		On I.Vendor = V.id     ";
            strbind += " Left Join Premises   	Vpm 	On v.Premises = Vpm.id   ";
            strbind += " Left Join company		c		on		Vpm.CompanyID = C.ID   ";
            strbind += " Where I.ChallanNo between '" + FromPrintChalanNo + "' and  '" + TOPrintChalanNo + "' ";
            strbind += "Group by I.ChallanNo ";

            strbind += " Select  distinct    ";
            strbind += " STUFF(( SELECT ',' +    ChallanNo   FROM #TempChallan T1     ";
            strbind += " Where  PTYGST ='IGST'   and  EWAY_Lock=0  ";
            strbind += " group by ChallanNo  ";
            strbind += " FOR XML PATH('')), 1, 1, '') IGSTChallan ";

            strbind += " ,STUFF(( SELECT ',' +    ChallanNo   FROM #TempChallan T1     ";
            strbind += " Where   PTYGST ='SGST' and  EWAY_Lock=0  ";
            strbind += " group by ChallanNo  ";
            strbind += " FOR XML PATH('')), 1, 1, '') SGSTChallan   ";

            strbind += " ,STUFF(( SELECT ',' +    ChallanNo   FROM #TempChallan T1     ";
            strbind += " Where    EWAY_Lock=1  ";
            strbind += " group by ChallanNo  ";
            strbind += " FOR XML PATH('')), 1, 1, '') LockedChallan   ";

            strbind += " from #TempChallan  ";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommonClass user = new CCommonClass();
                    user.DataId = dtrow["IGSTChallan"].ToString();
                    user.DataValue = dtrow["SGSTChallan"].ToString();
                    user.LockedData = dtrow["LockedChallan"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }
    #endregion
    #region COmmon Class
    public class CCommonClass
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
        public string LockedData { get; set; }
    }
    #endregion
    #region Validate Po. No. for Editable
    [WebMethod]
    public static string CheckChallanDaysValid(string ChallanNO, string ChallanDate, string Compcode, string Username, string Mattype, string Form_Type)
    {
        string str = String.Empty;
        int Count = 0;
        int check = 0;
        str = "Ol_SPGetEditRecordDays '" + Form_Type + "','" + Mattype + "', '" + Compcode + "', '" + Username + "'";
        Count = int.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString());

        string CalDate = DateTime.Now.AddDays(-Count).ToString("dd-MMM-yyyy");
        string ActualChallanDate = RetActualDate(ChallanDate);

        if (Convert.ToDateTime(ChallanDate) >= Convert.ToDateTime(CalDate))
        {
            check = 1;
            if (Convert.ToDateTime(ChallanDate) != Convert.ToDateTime(ActualChallanDate))
            {
                check = 0;
            }
        }
        else
        {
            check = 0;
        }

        return check + "$" + ActualChallanDate;

    }
    #endregion
    #region Get Actual date
    public static string RetActualDate(string PODate)
    {
        string retActDate = "";
        string str = "  Select top 1 replace(convert(varchar(15),DDate,106),' ','-') PODate from DaysList ";
        str += "  where  Holiday=0 and DDate <= '" + PODate + "' order by DDate desc ";
        retActDate = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return retActDate;
    }
    #endregion
    #region Bind HSN Code Help
    [WebMethod]
    public static List<Dictionary<string, object>> BindHSNCodeHelp(string Compcode, string AccId, string TypeId, string SizeId, string ColourId)
    {
        DataTable dt = null;
        string str = "";
        str = "OL_SpHSCodeHelp '" + Compcode + "','" + AccId + "','" + TypeId + "','" + SizeId + "','" + ColourId + "','A'";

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
    #region Validate Challan Perfect Date Located
    [WebMethod]
    public static string ValidatePerfectDate(string ChallanNo, string ChallanType, string ChallanDt, string Compcode, string MatType)
    {
        string str = string.Empty;
        string retVal = "1";

        str = " OL_CheckBlakChallanNo '" + ChallanNo + "','" + ChallanDt + "','" + ChallanType + "'";
        str += " ,'" + Compcode + "','" + MatType + "'";

        retVal = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        return retVal;
    }
    #endregion
    #region Get Party Type
    [WebMethod]
    public static string GetPartyType(string CompCode, string Party)
    {
        DataSet ds = new DataSet();

        string str = String.Empty;
        string PartyType = String.Empty;
        int InternalPartyCheck = 0;

        str = "select dbo.CalcInhouseFunda('" + Party + "','" + CompCode + "')";

        str += " Select P.Name ";
        str += " from Pty_Mt P ";
        str += " Left Join Premises  PR ON P.Premises=PR.id";
        str += " Where iSNULL(PR.COmpcode,'') <>  '" + CompCode + "' ";
        str += " And P.ID = " + Party + "";

        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString
            , CommandType.Text, str);

        PartyType = ds.Tables[0].Rows[0][0].ToString();

        if (ds.Tables[1].Rows.Count > 0)
            InternalPartyCheck = 1;

        return PartyType + "$" + InternalPartyCheck;
    }
    #endregion
    #region  Validate E-Way Edit
    [WebMethod]
    public static string ValidateEditMode(string ChallanDate, string ChallanNo)
    {
        string str = String.Empty;
        int Count = 0;
        int check = 0;
        //str = "Select case when '" + ChallanDate + "'=convert(varchar(15),GETDATE(),106) then 1 else 0 end";
        str = " Select  case when DATEDIFF(dd,'" + ChallanDate + "',GETDATE())<2 then 1 else 0 end ";
        Count = int.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString());

        return Count.ToString();

    }
    #endregion
    #region Bind Party Address
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommonClass[] BindPartyAddress(string Vendor)
    {
        DataTable dt = new DataTable();
        List<CCommonClass> details = new List<CCommonClass>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            str = " Select top 1 isnull(P.ADDRESS_1,'') +' ' + isnull(P.ADDRESS_2,'') +' '+ isnull(P.ADDRESS_3,'') +'</br>' + isnull(City,'')  ";
            str += "  +' '+ isnull([State],'') +' '+ isnull(Country,'')  ";
            str += "  +'</br>  Phone:- '+ isnull(TELEPHONE,'') ";
            str += " +'</br>  Email:- '+ isnull(EMAIL,'') ";
            str += " +'</br>  GSTIN:- '+ isnull(GST_No,'') VendorAddress  from PTY_MT P where  P.id='" + Vendor + "'";


            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommonClass LTaxt = new CCommonClass();

                    LTaxt.DataValue = dtrow["VendorAddress"].ToString();

                    details.Add(LTaxt);
                }
            }
        }
        return details.ToArray();
    }

    #endregion

    #region Bind -To Be Issue
    [WebMethod]
    public static List<Dictionary<string, object>> BindGdToBeIssue(string Compcode, int Lock)
    {
        DataTable dt = null;
        string str = "";

        str = " Select * from Ol_PendingIssue where CompCode =  '" + Compcode + "'";
        if (Lock == 1)
            str += " and isnull(ProdLock,0) = 1 ";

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
    #region HSN CODE
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetHSN_CODE(string HSN_Code)
    {
        string str = "";
        string mvRet = "0";
        DataTable dt = new DataTable();
        str = " Select HSN_Code From HSN_SAC_CODE Where HSN_COde = '" + HSN_Code + "' ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            mvRet = "1";
        }
        return mvRet;
    }
    #endregion
}


