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

public partial class ExportOrder_Entry_IssueChallan_Accessory_JobberChallan : System.Web.UI.Page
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
        int TRANSFERSTOCK = 0;
        string ChallanType = "0";

        if (!IsPostBack)
        {

        }

        if (Request.QueryString["MatType"] != null)
            MatType = Request.QueryString["MatType"].ToString();

        if (Request.QueryString["Mode"] != null)
            Mode = Request.QueryString["Mode"].ToString();

        if (Request.QueryString["ChallanType"] != null)
            ChallanType = Request.QueryString["ChallanType"].ToString();


        Company = Session["CompanyID"].ToString();
        Factory = Session["PrmisesID"].ToString();
        Username = Session["LoginName"].ToString();
        Compname = HttpContext.Current.Request.UserHostAddress;
        CompCode = Session["CookieConnection"].ToString();
        int DaysRight = 0;
        //  if (Mode == "0")
        //   {
        string str = "Ol_SPGetEditRecordDays 'Issue','" + MatType + "', '" + CompCode + "', '" + Username + "'";
        DaysRight = int.Parse(SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString());
        // }

        DataTable dt = new DataTable();
        dt = WService.GetPermissions("ISSUECHALLAN", Username);

        DataView Dv = dt.DefaultView;
        Dv.RowFilter = " PermissionName = 'SPLITGRN' ";
        SPLITGRN = (Dv.Count == 0 ? 0 : 1);

        Dv.RowFilter = " PermissionName = 'TRANSFERSTOCK' ";
        TRANSFERSTOCK = (Dv.Count == 0 ? 0 : 1);

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + CompCode + "','" + MatType + "','" + Company + "','" + Factory + "','" + Username + "','" + Compname + "','" + Mode + "','" + DaysRight + "'," + SPLITGRN + "," + TRANSFERSTOCK + ",'" + ChallanType + "');", true);
        
    }

    #region Generate Challan No
    [WebMethod]
    public static string GenerateChallanNo(string CompCode, string Process, string MatType, string IssueType, string Status, string ChallanDate, string Party)
    {
        string str = String.Empty;
        string NewGRNNO = String.Empty;

        if (Status == "Reject")
            Status = "Debit";
        else
            Status = "";

        //str = "Select dbo.OL_GenrateIssueChallan('" + Process + "','" + CompCode + "','" + MatType + "','" + Status + "','" + ChallanDate + "')";
        str = "Select dbo.OL_GenrateIssueChallan('" + Process + "','" + CompCode + "','" + MatType + "','" + Status + "','','N'," + Party + ")";

        NewGRNNO = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        return NewGRNNO;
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
    public static CCommon[] BindCommonDropDown(string Compcode, string Type, string PurStatus, string PurchaseType, string IssueTo, string Party, string Buyer, string Style, string Key_Number, string Bind, string AccIds, string Typeids, string Sizeids, string colourids, string Process)
    {
        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";

            str = "OL_SPBindChallan_Jobber '" + Compcode + "','" + Type + "','" + PurStatus + "','" + PurchaseType + "','" + IssueTo + "','" + Party + "','" + Buyer + "','" + Style + "','" + Key_Number + "','','" + AccIds + "','" + Typeids + "','" + Sizeids + "','" + colourids + "','" + Process + "', " + Bind + "";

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
    public static List<Dictionary<string, object>> BindGrid(string Compcode, string Type, string PurStatus, string PurchaseType, string IssueTo, string Party, string Buyer, string Style, string Key_Number, string Bind, string ReferenceNo, string AccIds, string Typeids, string Sizeids, string colourids, string Process, string Mode
        , string ChallanNo, string DaysRight)
    {
        DataTable dt = null;
        string str = "";
        if (Mode == "0" && (Bind == "5" || Bind == "11"))
        {
            str = "OL_SPBindChallan_Jobber '" + Compcode + "','" + Type + "','" + PurStatus + "','" + PurchaseType + "','" + IssueTo + "','" + Party + "','" + Buyer + "','" + Style + "','" + Key_Number + "','" + ReferenceNo + "','" + AccIds + "','" + Typeids + "','" + Sizeids + "','" + colourids + "','" + Process + "', " + Bind + "";
        }
        else if (Mode == "1")
        {
            str = "OL_SPOpenChallan '" + Compcode + "','" + ChallanNo + "','" + DaysRight + "','" + Bind + "'";
        }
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
    #region Bind Stock Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindStockDetail(string Compcode, string AccID, string TypeID, string SizeID, string ColorID, string Key_Number, string Style, string CurrQty,
        string Mode, string ChallanNo, string Process, string UOMID, string SPLITGRN, string TRANSFERSTOCK, string Import)
    {
        string TableStr = "";
        DataSet ds = new DataSet();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            //str = "OL_SP_Acc_Stock '" + Compcode + "','" + Style + "','" + Key_Number + "','" + AccID + "','" + TypeID + "','" + SizeID + "','" + ColorID + "',";
            //str += "'" + CurrQty + "','" + ChallanNo + "','" + Process + "','" + UOMID + "'";

            str = "OL_SP_Acc_Stock '" + Compcode + "','" + Style + "','" + Key_Number + "','" + AccID + "','" + TypeID + "','" + SizeID + "','" + ColorID + "',";
            str += "'" + Import + "','" + UOMID + "','" + Process + "','" + CurrQty + "','" + ChallanNo + "',1";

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
                            TableStr += "<td style='width:100px;text-align:right'> " + Math.Round(float.Parse(dtrow["OPQty"].ToString()), 2) + " </td>";
                            TableStr += "<td style='width:100px;text-align:right'>" + Math.Round(float.Parse(dtrow["RecQty"].ToString()), 2) + " </td>";
                            TableStr += "<td style='width:60px;text-align:right'>" + Math.Round(float.Parse(dtrow["IssQty"].ToString()), 2) + " </td>";
                            TableStr += "<td style='width:60px;text-align:right'>" + Math.Round(float.Parse(dtrow["CloseBal"].ToString()), 2) + " </td>";
                            TableStr += "<td style='width:60px;text-align:left'>" + dtrow["UOM"].ToString() + " </td>";
                            TableStr += "<td style='width:60px;text-align:left'>" + dtrow["StockType"].ToString() + " </td>";
                            TableStr += "</tr>";

                        }
                    }


                    TableStr += "</table><br/><br/>";

                    TableStr += "    <div class='DvTab' id='DvTab'>";
                    TableStr += "<a href='javascript:void(0)' id='Tab1' class='tablinks DvTabactive' onclick='openTabStock(this, 1)'>Style Stock</a>";
                    if (SPLITGRN == "1")
                        TableStr += "<a href='javascript:void(0)' id='Tab2' class='tablinks' onclick='openTabStock(this, 2)'>Other Stock</a>";
                    if (TRANSFERSTOCK == "1")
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
                    OtherTableStr += "<th style='width:60px;text-align:right'><input type='button' id='BtnSplit' value='Split' class='ButtonNormal' style='font-family: Calibri; font-size: 10px !important; width: 47px;height:25px' onclick='SplitGRNStock();' </th>";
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
                            OtherTableStr += "  onkeypress='return restrictInput(this, event,  integerOnly,3);'></td>";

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
                    StrTblereuse += "   onkeypress='return restrictInput(this, event,  integerOnly,3);' />";
                    StrTblereuse += " <input type='button' id='BtnTransfer' value='Transfer' class='ButtonNormal' style='font-family: Calibri; font-size: 10px !important; width: 47px;height:25px' onclick='TransferStock();' />";
                    StrTblereuse += " </th>";
                    //StrTblereuse += "<th style='width:60px;text-align:right'></th>";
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
                    StrTblprod += " <input type='button' id='BtnProdTransfer' value='Transfer' class='ButtonNormal' style='font-family: Calibri; font-size: 10px !important; width: 47px;height:25px' onclick='ProdTransferStock();' />";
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
       string Compcode, string Company, string Factory, string Username, string Compname, string Mode, string Type)
    {
        string ret = "0";

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();
        string str = "";
        if (Mode == "0")
        {
            string strStatus = "";
            if (Status == "Reject")
                strStatus = "Debit";
            else
                strStatus = "";

            //str = "Select dbo.OL_GenrateIssueChallan('" + Type + "','" + Compcode + "','A','" + strStatus + "','" + Challandate + "')";

            str = "Select dbo.OL_GenrateIssueChallan('" + Type + "','" + Compcode + "','A','" + strStatus + "','','N'," + Party + ")";

            ChallanNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();
        }

        using (SqlTransaction trans = conn.BeginTransaction())
        {

            str = "Delete issueA where ChallanNo='" + ChallanNo + "' and CompCode='" + Compcode + "'";
            ret = SqlHelper.ExecuteNonQuery(trans, CommandType.Text, str).ToString();

            try
            {
                foreach (Gridmaindata row in Gridmaindata.ToList())
                {

                    if (float.Parse(row.CurrQty) != 0)
                    {


                        SqlParameter[] paramsToStore = new SqlParameter[28];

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
                        paramsToStore[11].Value = Buyer;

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

                        ret = SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "Ol_SpSaveIssueChallanAcc", paramsToStore).ToString();
                    }
                }

                foreach (GridSummarydata rowS in GridSummarydata.ToList())
                {

                    string StockBal = "";

                    //StockBal = "OL_SP_Acc_Stock '" + Compcode + "','" + rowS.StyleId + "','" + rowS.Key_Number + "','" + rowS.AccID + "','" + rowS.TypeID + "',";
                    //StockBal += "'" + rowS.SizeID + "','" + rowS.ColorID + "','" + rowS.CurrQty + "','" + ChallanNo + "','" + rowS.Process + "','" + rowS.UOM + "'";

                    StockBal = "OL_SP_Acc_Stock '" + Compcode + "','" + rowS.StyleId + "','" + rowS.Key_Number + "','" + rowS.AccID + "','" + rowS.TypeID + "'";
                    StockBal += ",'" + rowS.SizeID + "','" + rowS.ColorID + "',";
                    StockBal += "'" + PurchaseType + "','" + rowS.UOM + "','" + rowS.Process + "','" + rowS.CurrQty + "','" + ChallanNo + "',1";

                    DataSet dtt = SqlHelper.ExecuteDataset(trans, CommandType.Text, StockBal);

                    if (dtt.Tables.Count == 5)
                    {
                        if (dtt.Tables[4].Rows.Count > 0)
                        {
                            if (float.Parse(dtt.Tables[4].Rows[0]["Qty"].ToString()) < float.Parse(rowS.CurrQty))
                            {
                                trans.Rollback();
                                ret = "A";
                                ChallanNo = rowS.ShowItem + dtt.Tables[4].Rows[0]["Qty"].ToString();

                                return ret + "$" + ChallanNo.ToString();
                            }
                        }
                        else
                        {
                            trans.Rollback();
                            ret = "A";
                            ChallanNo = rowS.ShowItem + 0;

                            return ret + "$" + ChallanNo.ToString();
                        }
                    }
                    else
                    {
                        trans.Rollback();
                        ret = "A";
                        ChallanNo = rowS.ShowItem + 0;

                        return ret + "$" + ChallanNo.ToString();
                    }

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


        return ret + "$" + ChallanNo.ToString();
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
    public static List<Dictionary<string, object>> BindopenGrid(string Compcode, string ChallanNo, string DaysRight, string Party, string Buyer, string Style)
    {
        DataTable dt = null;
        string str = "";
        ChallanNo = (ChallanNo == "XXXX" ? "" : ChallanNo);

        str = "OL_SPOpenChallan '" + Compcode + "','" + ChallanNo.Trim() + "'," + DaysRight + ",1,'" + Party + "','" + Buyer + "','" + Style + "'";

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
}


