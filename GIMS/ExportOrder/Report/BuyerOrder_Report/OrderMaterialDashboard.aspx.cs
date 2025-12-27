using GIMS.Models;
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

public partial class ExportOrder_Report_BuyerOrder_Report_OrderMaterialDashboard : System.Web.UI.Page
{
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {

        string CompCode = Session["CookieConnection"].ToString();
        var ApiPort = "http://localhost:50229/api/";
        ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();
        string LoginName = Session["LoginName"].ToString();
        int admin = 0;
        if (LoginName == "AJAYGUPTA" || LoginName == "DEVELOPER")
            admin = 1;
        var DataType = "0";
        if (Request.QueryString["DataType"] != null)
            DataType = Request.QueryString["DataType"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + CompCode + "','" + ApiPort + "'," + DataType + "," + admin + ");", true);
    }
    #endregion

    #region Bind Drop Down
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindVendor(string DataType)
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select 0 id,''  Name union All Select ID,Alias from  PTY_MT where [TYPE] Like'Acces%' Order by NAME   ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataId = dtrow["id"].ToString();
                Common.DataValue = dtrow["Name"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindPremises()
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select 0 id,'' PREMISES,'' PREMISES1,'' CompCode union All select id,PREMISES PREMISES,RTRIM(LTRIM(PREMISES)) PREMISES1,CompCode from Premises where  Active=1  Or id = 59   Order by PREMISES ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataId = dtrow["CompCode"].ToString(); //dtrow["PREMISES1"].ToString();
                Common.DataValue = dtrow["PREMISES"].ToString();
                Common.CompCode = dtrow["CompCode"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindDivision(string Buyers)
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select ID,Division from Division   where Buyer in(select item from dbo.Split('" + Buyers + "',','))";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),

                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataId = dtrow["ID"].ToString();
                Common.DataValue = dtrow["Division"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindSeason()
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = "Select id DataId,season DataValue from season where season<>'' Order by Season";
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
        public string CompCode { get; set; }
        public string DataValue { get; set; }
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindStyle(string BuyerIds)
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select S.StyleNo DataValue,S.id DataId ";
            str += " from EXPORT_ORDER EO  ";
            str += "     Left JOIN Export_Order_Detail EOD on EO.KEY_NUMBER = EOD.KEY_NUMBER ";
            str += "     Left Join STYLE S on S.id = EOD.STYLE ";
            str += " where EO.ShippedStatus  <> 1 and EO.Job_Buyer = 'B' and  S.StyleNo <> '' ";
            str += "     and EO.BUYER_NAME in (Select Item from dbo.split('" + BuyerIds + "',','))  ";
            str += " Group by S.StyleNo,S.id ";
            str += " Order by S.StyleNo ";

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


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindKey(string StyleIds)
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select EO.KEY_NUMBER DataValue,EO.KEY_NUMBER DataId ";
            str += " from EXPORT_ORDER EO  ";
            str += "     Left JOIN Export_Order_Detail EOD on EO.KEY_NUMBER = EOD.KEY_NUMBER ";
            str += " where EO.ShippedStatus  <> 1 and EO.Job_Buyer = 'B'   ";
            str += "     and EOD.Style in (Select Item from dbo.split('" + StyleIds + "',','))  ";
            str += " Group by EO.KEY_NUMBER ";
            str += " Order by EO.KEY_NUMBER ";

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


    #endregion
    #region Worst Code Here
    //[WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string Status, string DataType)
    {
        string modal = "";
        System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
        var result = js.Deserialize<List<DashBoard>>(modal);

        //string ReportType = result[0].ReportType;
        //string ReportGroup = result[0].ReportGroup;
        //string CompCode = result[0].Premises;
        //string BuyerIds = result[0].BuyerIds;
        //string Buyers = result[0].Buyers;
        //string FromDate = result[0].Fromdate;
        //string ToDate = result[0].ToDate;
        ////string Status = result[0].Status;
        //string Segment = result[0].SegmentText;
        //string Brand = result[0].Brand;
        //string Division = result[0].Division;
        //string SampleMerchant = result[0].SMerchandiser;
        //string ProdMerchant = result[0].ProdMerchandiser;
        //string GroupDate = result[0].GroupDate;
        //string DataGroupBy = result[0].DataGroupBy;
        //string WithData = (result[0].WithData == "" ? "0" : result[0].WithData);
        //string ChkQC_Qty = result[0].ChkQC_Qty;
        //string DelDateType = result[0].DelDateType;
        //string Season = result[0].Season;
        //string SampleMerchantName = result[0].SampleMerchantName;
        //string ProdMerchandiserName = result[0].ProdMerchandiserName;
        //string Key_Numbers = result[0].Key_Numbers;
        //string StyleIds = result[0].StyleIds;
        //string txtKeyNo = result[0].txtKeyNo;


        //if (CompCode == "-Select-" || CompCode == "0")
        //    CompCode = "";

        // int project = result[0].project;
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();

        string TScript = string.Empty;

        string strQry = "";
        //  SampleMerchantName = "";
        //Sp_FabAccReport
        //strQry = "Sp_PendingDashboard_Detail " + DataType + ",'" + FromDate + "','" + ToDate + "'," + Status + ",'" + Segment + "','" + CompCode + "','" + Buyers + "','" + Brand + "','"
        //    + Division + "','" + SampleMerchantName + "','" + ProdMerchandiserName + "','" + DelDateType + "','" + Season + "','" + Key_Numbers + "','"
        //    + StyleIds + "','" + txtKeyNo + "','" + HttpContext.Current.Session["LoginName"] + "',1,'" + HttpContext.Current.Session["CookieConnection"] + "'";
        string CompCode = HttpContext.Current.Session["CookieConnection"].ToString();
        strQry = "  Sp_PendingDashboard_Detail " + DataType + ",'01-Apr-2020','31-Mar-2021'," + Status + ",'Accessories,Home Furnishing,Knitted,Woven,','','','0','0','','0','2','0','','','','DEVELOPER',1,'" + CompCode + "' ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strQry).Tables[0];

        StringBuilder strReport = new StringBuilder();

        strReport.Append("<table border='1' cellspacing='2' class='cell-border tblGD table table-fixed' cellpadding='2' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");
        strReport.Append("<thead>");
        strReport.Append("<tr>");
        strReport.Append("<th> Buyer </th>");
        strReport.Append("<th> StyleNo </th>");
        strReport.Append("<th> KeyNo </th>");
        strReport.Append("<th style='text-align:right;' > QTY </th>");
        strReport.Append("<th> Description </th>");
        //  strReport.Append("<th> Season </th>");
        strReport.Append("<th> Segment </th>");
        //strReport.Append("<th> FOB </th>");
        //strReport.Append("<th> Currency</th>");
        //  strReport.Append("<th> Mode</th>");
        // strReport.Append("<th> Country </th>");
        strReport.Append("<th> Prod. Premises </th>");
        //  strReport.Append("<th> Status </th>");
        strReport.Append("<th> PCD </th>");
        strReport.Append("<th> Ex-Fact </th>");

        strReport.Append("<th> WashProcess </th>");
        strReport.Append("<th> Wash Premises </th>");
        strReport.Append("</tr>");
        strReport.Append("</thead>");
        strReport.Append("<tbody>");
        foreach (DataRow row in dt.Rows)
        {
            strReport.Append("<tr>");
            strReport.Append("<td> " + row["ptymt"] + " </td>");
            strReport.Append("<td> " + row["Styleno"] + " </td>");
            strReport.Append("<td> " + row["Key_number"] + " </td>");
            strReport.Append("<td style='text-align:right;' > " + row["QTY"] + " </td>");
            strReport.Append("<td>  " + row["Description"] + " </td>");

            //strReport.Append("<td>  " + row["Season"] + " </td>");
            strReport.Append("<td>  " + row["Segments"] + " </td>");
            // strReport.Append("<td>  " + row["First_mode"] + " </td>");
            // strReport.Append("<td>  " + row["Country"] + " </td>");
            strReport.Append("<td>  " + row["PREMISES"] + " </td>");
            //strReport.Append("<td>  " + row["Status"] + " </td>");
            strReport.Append("<td>  " + row["PCD"] + " </td>");
            strReport.Append("<td>  " + row["FIRST_DELIVERY_DATE"] + " </td>");

            strReport.Append("<td>  " + row["WashName"] + " </td>");
            strReport.Append("<td>  " + row["WashPremises"] + " </td>");
            strReport.Append("</tr>");
        }
        strReport.Append("</tbody>");
        strReport.Append("</table>");

        return strReport.ToString();
    }
    #endregion

    #region Bind Main Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindmainGrid(string modal, string DataType)
    {
        System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
        var result = js.Deserialize<List<DashBoard>>(modal);

        string ReportType = result[0].ReportType;
        string ReportGroup = result[0].ReportGroup;
        string CompCode = result[0].Premises;
        string BuyerIds = result[0].BuyerIds;
        string Buyers = result[0].Buyers;
        string FromDate = result[0].Fromdate;
        string ToDate = result[0].ToDate;
        string Status = result[0].Status;
        string Segment = result[0].SegmentText;
        string Brand = result[0].Brand;
        string Division = result[0].Division;
        string SampleMerchant = result[0].SMerchandiser;
        string ProdMerchant = result[0].ProdMerchandiser;
        string GroupDate = result[0].GroupDate;
        string DataGroupBy = result[0].DataGroupBy;
        string WithData = (result[0].WithData == "" ? "0" : result[0].WithData);
        string ChkQC_Qty = result[0].ChkQC_Qty;
        string DelDateType = result[0].DelDateType;
        string Season = result[0].Season;
        string SampleMerchantName = result[0].SampleMerchantName;
        string ProdMerchandiserName = result[0].ProdMerchandiserName;
        string Key_Numbers = result[0].Key_Numbers;
        string StyleIds = result[0].StyleIds;
        string txtKeyNo = result[0].txtKeyNo;
        string History = result[0].History;


        if (CompCode == "-Select-" || CompCode == "0")
            CompCode = "";

        int project = result[0].project;
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();

        string TScript = string.Empty;

        string strQry = "";
        SampleMerchantName = "";
        //Sp_FabAccReport
        strQry = "Sp_PendingDashboard_Detail " + DataType + ",'" + FromDate + "','" + ToDate + "'," + Status + ",'" + Segment + "','" + CompCode + "','" + Buyers + "','" + Brand + "','"
            + Division + "','" + SampleMerchantName + "','" + ProdMerchandiserName + "','" + DelDateType + "','" + Season + "','" + Key_Numbers + "','"
            + StyleIds + "','" + txtKeyNo + "','" + HttpContext.Current.Session["LoginName"] + "',1,'" + HttpContext.Current.Session["CookieConnection"] + "','" + History + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strQry).Tables[0];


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
        if (DataType == "701")
        {
            CommanClass o = new CommanClass();
            o.CheckStatusT();
        }
        return rows;
    }
    #endregion

    [WebMethod]
    public static string SaveRecord(GridJdata[] GridJdata, string DataType)
    {
        General objGen = new General();
        var Username = HttpContext.Current.Session["LoginName"].ToString();
        try
        {
            string qry = "", TranNo = "";
            if (DataType == "784" || DataType == "783")
            {
                var ChkKey_Number = "";
                if (DataType == "784")
                {
                    qry = " Select isnull(MAX(Tran_No),0)+1 from BOM_Style_Accessory  ";
                    TranNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, qry).ToString();

                    foreach (GridJdata row in GridJdata.ToList())
                    {
                        if (!ChkKey_Number.Contains(row.Key_number))
                        {
                            qry = " Sp_CreateBomLog 'Before','" + objGen.GetUser() + "','" + objGen.GetUser() + "','" + objGen.GetUser() + "','" + row.Key_number + "','A'," + TranNo + " ";
                            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);
                            ChkKey_Number += row.Key_number + ",";
                        }
                    }
                }
                if (DataType == "783")
                {
                    qry = " Select isnull(MAX(Tran_No),0)+1 from Bom_Style_Fabric  ";
                    TranNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, qry).ToString();

                    foreach (GridJdata row in GridJdata.ToList())
                    {
                        if (!ChkKey_Number.Contains(row.Key_number))
                        {
                            qry = " Sp_CreateBomLog 'Before','" + objGen.GetUser() + "','" + objGen.GetUser() + "','" + objGen.GetUser() + "','" + row.Key_number + "','F'," + TranNo + " ";
                            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);
                            ChkKey_Number += row.Key_number + ",";
                        }
                    }
                }

            }

            foreach (GridJdata row in GridJdata.ToList())
            {
                string Qry = "";
                if (DataType == "757")
                {
                    Qry = "  update Style_Fabric Set Approve='Y', ApproveDTTM = GETDATE(), ApproveBy ='" + Username + "' where Id = " + row.Fab_Acc_ID;
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);
                }
                else if (DataType == "758")
                {
                    Qry = "  update Style_Accessory Set Approve='Y',ApproveDTTM = GETDATE(), ApproveBy ='" + Username + "' where Id = " + row.Fab_Acc_ID;
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);
                }
                else if (DataType == "784" || DataType == "783")
                {
                    Qry = "  sp_Approve_Task " + DataType + ", " + row.RequestID + "," + objGen.GetUserID() + "";
                   SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Qry);
                }
            }

            if (DataType == "784" || DataType == "783")
            {
                var ChkKey_Number = "";
                if (DataType == "784")
                {
                    foreach (GridJdata row in GridJdata.ToList())
                    {
                        if (!ChkKey_Number.Contains(row.Key_number))
                        {
                            qry = " Sp_CreateBomLog 'After','" + objGen.GetUser() + "','" + objGen.GetUser() + "','" + objGen.GetUser() + "','" + row.Key_number + "','A'," + TranNo + ",'BOM Avg Approval' ";
                            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);

                            qry = "Sp_Ol_GenrateMaterialRequirment '" + row.Key_number + "','A'";
                            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);
                            ChkKey_Number += row.Key_number + ",";
                        }
                    }
                }
                if (DataType == "783")
                {
                    foreach (GridJdata row in GridJdata.ToList())
                    {
                        if (!ChkKey_Number.Contains(row.Key_number))
                        {
                            qry = " Sp_CreateBomLog 'After','" + objGen.GetUser() + "','" + objGen.GetUser() + "','" + objGen.GetUser() + "','" + row.Key_number + "','F'," + TranNo + ",'BOM Avg Approval'  ";
                            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);

                            qry = "Sp_Ol_GenrateMaterialRequirment '" + row.Key_number + "','F'";
                            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);

                            ChkKey_Number += row.Key_number + ",";
                        }
                    }
                }

            }


        }
        catch
        {
        }
        return "";
    }

    public class GridJdata
    {
        public string Styleno { get; set; }
        public string Key_number { get; set; }
        public string PoNumber { get; set; }
        public string Qty { get; set; }
        public string StatusNew { get; set; }
        public string ExFactory { get; set; }
        public string ExCountry { get; set; }
        public string NewQty { get; set; }
        public string NewMode { get; set; }
        public string NewProdPremises { get; set; }
        public string Remarks { get; set; }
        public string EDP_NO { get; set; }
        public string WashProcess { get; set; }
        public string Approxstitches { get; set; }
        public string StyleID { get; set; }
        public string RateType { get; set; }
        public string ApproxRate { get; set; }
        public string ApproxRateDate { get; set; }

        public string WashPremises { get; set; }
        public string WashStartDate { get; set; }
        public string WashEndDate { get; set; }
        public string RequestID { get; set; }
        public string Vendor { get; set; }
        public string Fab_Acc_ID { get; set; }

    }

    public class DashBoard
    {

        public string FDate { get; set; }
        public string TDate { get; set; }

        public string FDate1 { get; set; }
        public string TDate1 { get; set; }
        public string FDate2 { get; set; }
        public string TDate2 { get; set; }

        public string Neg { get; set; }
        public int project { get; set; }
        public string Bar1 { get; set; }
        public string Bar2 { get; set; }
        public string CompCode { get; set; }
        public string Buyer { get; set; }
        public string PDMerch { get; set; }
        public string ProdMerch { get; set; }
        public string RepGroup { get; set; }
        public string ExcelType { get; set; }
        public string Segment { get; set; }
        public string State { get; set; }
        public string LoginName { get; set; }
        public string BuyerID { get; set; }
        //Buyer Order

        public string ReportType { get; set; }
        public string ReportGroup { get; set; }
        public string Premises { get; set; }
        public string BuyerIds { get; set; }
        public string Buyers { get; set; }
        public string Fromdate { get; set; }
        public string ToDate { get; set; }
        public string Status { get; set; }
        public string Brand { get; set; }
        public string Division { get; set; }
        public string SMerchandiser { get; set; }
        public string ProdMerchandiser { get; set; }
        public string GroupDate { get; set; }
        public string SegmentText { get; set; }
        public string DataGroupBy { get; set; }
        public string WithData { get; set; }
        public string ChkQC_Qty { get; set; }
        public string DelDateType { get; set; }
        public string Season { get; set; }
        public string SampleMerchantName { get; set; }
        public string ProdMerchandiserName { get; set; }
        public string Key_Numbers { get; set; }
        public string StyleIds { get; set; }
        public string txtKeyNo { get; set; }
        public string History { get; set; }
    }
}