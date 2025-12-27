using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Vgems_WebApi.Models;
using System.Data.SqlClient;
using DataAccess;

namespace Vgems_WebApi.Controllers
{
    public class BuyerOrder_reportController : ApiController
    {

        [HttpGet]
        [Route("api/BuyerOrder_report/BindOrderFabAccReport")]
        public TBL[] BindOrderFabAccReport(string modal)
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

            if (CompCode == "-Select-" || CompCode == "0")
                CompCode = "";
            int project = result[0].project;
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            List<CData> details = new List<CData>();
            List<TBL> TBLdetail = new List<TBL>();
            TBL StKey = new TBL();

            string TScript = string.Empty;

            string strQry = "";


            strQry = " SELECT ptymt, Styleno, Key_number, Sum(isnull(Quantity,0)) As Qty, Sum(IsNull(Shipped_Quantity,0)) As Ship_Qty, type, Description, EDP_WISE_RATE,Currency_Type  ";
            strQry += ", Convert(varchar,FIRST_DELIVERY_DATE,106) FIRST_DELIVERY_DATE, Convert(varchar,SECOND_DELIVERY_DATE,106) SECOND_DELIVERY_DATE, First_mode, Country, Store, Status ";
            strQry += ", Isnull(PONumber,'') PoNumber  ";
            strQry += ", Fabric, [Print], Name Colour, Quality  ";
            strQry += ", isnull(Status1,'') Status1, '' New_Delivery_Date, Isnull(Remarks1,'') Remarks1, Isnull(Season,'') Season, Segments  ";
            strQry += " From ritreport_Status_Pawan  ";
            strQry += " Where Final_Ship_Date Is Null  ";

            if (Status == "0")
                strQry += " and (ssd_STATUS IN ('Un Shipped', 'Partial') And STATUS IN ('Un Shipped', 'Partial'))  ";
            if (Status == "2")
                strQry += " and IsNull(Status1,'') = 'Hold'  ";
            if (Status == "1")
                strQry += " and IsNull(Status1,'') = 'Cancelled'  ";

            if (Status == "3")
                strQry += " and  ( (ssd_STATUS IN ('Un Shipped', 'Partial') And STATUS IN ('Un Shipped', 'Partial')) Or IsNull(Status1,'') = 'Cancelled' Or IsNull(Status1,'') = 'Hold' ) ";

            if (SampleMerchantName != "" && SampleMerchantName != "0")
                strQry += " And Merchandiser = '" + SampleMerchantName + "'  ";
            if (ProdMerchandiserName != "" && ProdMerchandiserName != "0")
                strQry += " And ProdMerchandiser = '" + ProdMerchandiserName + "'  ";
            if (DelDateType == "1")
                strQry += " And FIRST_DELIVERY_DATE between '" + FromDate + "' and '" + ToDate + "'  ";
            if (DelDateType == "2")
                strQry += " And SECOND_DELIVERY_DATE between '" + FromDate + "' and '" + ToDate + "'  ";

            if (Segment != "")
            {
                strQry += " and Segments in (Select item from dbo.Split('" + Segment + "',',')) ";
            }

            strQry += "  Group by ptymt, Styleno, Key_number, type, Description, EDP_WISE_RATE, Currency_Type ";
            strQry += " , FIRST_DELIVERY_DATE, SECOND_DELIVERY_DATE, First_mode, Country, Store, Status, isnull(Status1,'')  ";
            strQry += "  , Isnull(PONumber,''), Fabric, [Print], Name , Quality, Isnull(Remarks1,''), Isnull(Season,''), Segments  ";
            strQry += "   hAVING Sum(isnull(Quantity,0))  - Sum(IsNull(Shipped_Quantity,0)) > 0 ";
            strQry += "  order by FIRST_DELIVERY_DATE,1,2,3   ";

            strQry = "Sp_FabAccReport '" + FromDate + "','" + ToDate + "'," + Status + ",'" + Segment + "','" + CompCode + "','" + Buyers + "','" + Brand + "','"
                + Division + "','" + SampleMerchantName + "','" + ProdMerchandiserName + "','" + DelDateType + "','" + Season + "'";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strQry);

            string statusType = "";
            StringBuilder str = new StringBuilder();
            str.Append("<table  id='personDataTable' border='1' bgColor='#ffffff' " +
              "borderColor='#000000' cellSpacing='0' cellPadding='4' " +
              "style='font-size:10.0pt; font-family:Calibri; background:white;width:100%'> ");
            str.Append("<thead><tr>");
            str.Append("<th Style='text-align:left;'><b>Buyer</b></th>");
            str.Append("<th Style='text-align:left;'><b>Style#</b></th>");
            str.Append("<th Style='text-align:left;'><b>Key#</b></th>");
            str.Append("<th Style='text-align:left;'><b>PO Number</b></th>");
            str.Append("<th Style='text-align:right;'><b>Qty</b></th>");
            str.Append("<th Style='text-align:left;'><b>Description</b></th>");
            str.Append("<th Style='text-align:right;'><b>FOB</b></th>");
            str.Append("<th Style='text-align:left;'><b>Currency</b></th>");
            str.Append("<th Style='text-align:left;'><b>Ex-Factory</b></th>");
            str.Append("<th Style='text-align:left;'><b>Ex-Country</b></th>");
            str.Append("<th Style='text-align:left;'><b>Mode</b></th>");
            str.Append("<th Style='text-align:left;'><b>Country</b></th>");
            str.Append("<th Style='text-align:left;'><b>Store</b></th>");
            str.Append("<th Style='text-align:left;'><b>Prod. Premises</b></th>");
            str.Append("<th Style='text-align:left;'><b>Status</b></th>");
            str.Append("<th Style='text-align:left;background-color:yellow'><b>Status New</b></th>");
            str.Append("<th Style='text-align:left;background-color:yellow'><b>Ex-Factory New</b></th>");
            str.Append("<th Style='text-align:left;background-color:yellow'><b>Ex-Country New</b></th>");
            str.Append("<th Style='text-align:left;background-color:yellow'><b>Qty New</b></th>");
            str.Append("<th Style='text-align:left;background-color:yellow'><b>Mode New</b></th>");
            str.Append("<th Style='text-align:left;background-color:yellow'><b>Prod. Premises New</b></th>");
            str.Append("<th Style='text-align:left;background-color:yellow'><b>Remarks</b></th>");
            str.Append("<th Style='text-align:left;'><b>Fabric</b></th>");
            str.Append("<th Style='text-align:left;'><b>Print</b></th>");
            str.Append("<th Style='text-align:left;'><b>Colour</b></th>");
            str.Append("<th Style='text-align:left;'><b>Quality</b></th>");
            str.Append("<th Style='text-align:left;'><b>Season</b></th>");
            str.Append("<th Style='text-align:left;'><b>Segment</b></th>");
            str.Append("</tr></thead><tbody>");
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                str.Append("<tr>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["ptymt"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["StyleNo"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Key_Number"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["PoNumber"].ToString() + "</td>");
                str.Append("<td Style='text-align:right;padding-right:5px;'>" + row["Qty"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Description"].ToString() + "</td>");
                str.Append("<td Style='text-align:right;padding-right:5px;'>" + row["EDP_Wise_Rate"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Currency_Type"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["FIRST_DELIVERY_DATE"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["SECOND_DELIVERY_DATE"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["First_mode"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Country"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Store"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Premises"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Status"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
                str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
                str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
                str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
                str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
                str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
                str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Fabric"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Print"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Colour"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Quality"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Season"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Segments"].ToString() + "</td>");
                str.Append("</tr>");
            }
            str.Append("</tbody></table>");
            StKey.table1 = str.ToString();
            TBLdetail.Add(StKey);
            return TBLdetail.ToArray();
        }

        [HttpGet]
        [Route("api/BuyerOrder_report/BindOrderStatusReport")]
        public TBL[] BindOrderStatusReport(string modal)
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


            if (CompCode == "-Select-" || CompCode == "0")
                CompCode = "";
            int project = result[0].project;
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            List<CData> details = new List<CData>();
            List<TBL> TBLdetail = new List<TBL>();
            TBL StKey = new TBL();

            string TScript = string.Empty;

            string strQry = "";

            strQry = "Sp_FabAccReport 2,'" + FromDate + "','" + ToDate + "'," + Status + ",'" + Segment + "','" + CompCode + "','" + Buyers + "','" + Brand + "','"
            + Division + "','" + SampleMerchantName + "','" + ProdMerchandiserName + "','" + DelDateType + "','" + Season + "','" + Key_Numbers + "','" + StyleIds + "','" + txtKeyNo + "'";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strQry);

            string statusType = "";
            StringBuilder str = new StringBuilder();
            str.Append(@"<style> .textmode { mso-number-format:\@; } </style>");
            str.Append("<table  id='personDataTable' border='1' bgColor='#ffffff' " +
              "borderColor='#000000' cellSpacing='0' cellPadding='4' " +
              "style='font-size:10.0pt; font-family:Calibri; background:white;width:100%'> ");
            str.Append("<thead><tr>");
            str.Append("<th Style='text-align:left;'><b>Buyer</b></th>");
            str.Append("<th Style='text-align:left;'><b>Style#</b></th>");
            str.Append("<th Style='text-align:left;'><b>Key#</b></th>");
            str.Append("<th Style='text-align:left;'><b>PO Number</b></th>");
            str.Append("<th Style='text-align:right;'><b>Qty</b></th>");
            str.Append("<th Style='text-align:left;'><b>Description</b></th>");
            str.Append("<th Style='text-align:right;'><b>FOB</b></th>");
            str.Append("<th Style='text-align:left;'><b>Currency</b></th>");
            str.Append("<th Style='text-align:left;'><b>Ex-Factory</b></th>");
            str.Append("<th Style='text-align:left;'><b>Ex-Country</b></th>");
            str.Append("<th Style='text-align:left;'><b>Mode</b></th>");
            str.Append("<th Style='text-align:left;'><b>Country</b></th>");
            str.Append("<th Style='text-align:left;'><b>Store</b></th>");
            str.Append("<th Style='text-align:left;'><b>Prod. Premises</b></th>");
            str.Append("<th Style='text-align:left;'><b>Status</b></th>");
            str.Append("<th Style='text-align:left;background-color:yellow'><b>Status New</b></th>");
            str.Append("<th Style='text-align:left;background-color:yellow'><b>Ex-Factory New</b></th>");
            str.Append("<th Style='text-align:left;background-color:yellow'><b>Ex-Country New</b></th>");
            str.Append("<th Style='text-align:left;background-color:yellow'><b>Qty New</b></th>");
            str.Append("<th Style='text-align:left;background-color:yellow'><b>Mode New</b></th>");
            str.Append("<th Style='text-align:left;background-color:yellow'><b>Prod. Premises New</b></th>");
            str.Append("<th Style='text-align:left;background-color:yellow'><b>Remarks</b></th>");
            str.Append("<th Style='text-align:left;'><b>Fabric</b></th>");
            str.Append("<th Style='text-align:left;'><b>Print</b></th>");
            str.Append("<th Style='text-align:left;'><b>Colour</b></th>");
            str.Append("<th Style='text-align:left;'><b>Quality</b></th>");
            str.Append("<th Style='text-align:left;'><b>Season</b></th>");
            str.Append("<th Style='text-align:left;'><b>Segment</b></th>");
            str.Append("</tr></thead><tbody>");
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                str.Append("<tr>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["ptymt"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["StyleNo"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Key_Number"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'  class='textmode' >" + row["PoNumber"].ToString() + "</td>");
                str.Append("<td Style='text-align:right;padding-right:5px;'>" + row["Qty"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Description"].ToString() + "</td>");
                str.Append("<td Style='text-align:right;padding-right:5px;'>" + row["EDP_Wise_Rate"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Currency_Type"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["FIRST_DELIVERY_DATE"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["SECOND_DELIVERY_DATE"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["First_mode"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Country"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Store"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Premises"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Status"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
                str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
                str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
                str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
                str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
                str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
                str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'>" + row["Remarks1"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Fabric"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Print"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Colour"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Quality"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Season"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Segments"].ToString() + "</td>");
                str.Append("</tr>");
            }
            str.Append("</tbody></table>");
            StKey.table1 = str.ToString();
            TBLdetail.Add(StKey);
            return TBLdetail.ToArray();
        }

        [HttpGet]
        [Route("api/BuyerOrder_report/BindOrderStatusReportExport")]
        public TBL[] BindOrderStatusReport()
        {
            //System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
            //var result = js.Deserialize<List<DashBoard>>(modal);

            //string ReportType = result[0].ReportType;
            //string ReportGroup = result[0].ReportGroup;
            //string CompCode = result[0].Premises;
            //string BuyerIds = result[0].BuyerIds;
            //string Buyers = result[0].Buyers;
            //string FromDate = result[0].Fromdate;
            //string ToDate = result[0].ToDate;
            //string Status = result[0].Status;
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

            //if (CompCode == "-Select-" || CompCode == "0")
            //    CompCode = "";
            //int project = result[0].project;
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            List<CData> details = new List<CData>();
            List<TBL> TBLdetail = new List<TBL>();
            TBL StKey = new TBL();

            string TScript = string.Empty;

            string strQry = "";

            strQry = "Sp_FabAccReport 0,'','',3,'','','','','','','','2','0'";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strQry);

            string statusType = "";
            StringBuilder str = new StringBuilder();
            str.Append("<table  id='personDataTable' border='1' bgColor='#ffffff' " +
              "borderColor='#000000' cellSpacing='0' cellPadding='4' " +
              "style='font-size:10.0pt; font-family:Calibri; background:white;width:100%'> ");
            str.Append("<thead><tr>");
            str.Append("<th Style='text-align:left;'><b>Buyer</b></th>");
            str.Append("<th Style='text-align:left;'><b>Style#</b></th>");
            str.Append("<th Style='text-align:left;'><b>Key#</b></th>");
            str.Append("<th Style='text-align:left;'><b>PO Number</b></th>");
            str.Append("<th Style='text-align:right;'><b>Qty</b></th>");
            str.Append("<th Style='text-align:left;'><b>Description</b></th>");
            str.Append("<th Style='text-align:right;'><b>FOB</b></th>");
            str.Append("<th Style='text-align:left;'><b>Currency</b></th>");
            str.Append("<th Style='text-align:left;'><b>Ex-Factory</b></th>");
            str.Append("<th Style='text-align:left;'><b>Ex-Country</b></th>");
            str.Append("<th Style='text-align:left;'><b>Mode</b></th>");
            str.Append("<th Style='text-align:left;'><b>Country</b></th>");
            str.Append("<th Style='text-align:left;'><b>Store</b></th>");
            str.Append("<th Style='text-align:left;'><b>Prod. Premises</b></th>");
            str.Append("<th Style='text-align:left;background-color:yellow'><b>Current Status</b></th>");
            str.Append("<th Style='text-align:left;background-color:yellow'><b>Remarks</b></th>");
            str.Append("<th Style='text-align:left;'><b>Old Status</b></th>");
            str.Append("<th Style='text-align:left;'><b>Fabric</b></th>");
            str.Append("<th Style='text-align:left;'><b>Print</b></th>");
            str.Append("<th Style='text-align:left;'><b>Colour</b></th>");
            str.Append("<th Style='text-align:left;'><b>Quality</b></th>");
            str.Append("<th Style='text-align:left;'><b>Season</b></th>");
            str.Append("<th Style='text-align:left;'><b>Segment</b></th>");
            str.Append("</tr></thead><tbody>");
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                str.Append("<tr>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["ptymt"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["StyleNo"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Key_Number"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["PoNumber"].ToString() + "</td>");
                str.Append("<td Style='text-align:right;padding-right:5px;'>" + row["Qty"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Description"].ToString() + "</td>");
                str.Append("<td Style='text-align:right;padding-right:5px;'>" + row["EDP_Wise_Rate"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Currency_Type"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["FIRST_DELIVERY_DATE"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["SECOND_DELIVERY_DATE"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["First_mode"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Country"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Store"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Premises"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'>" + row["Status1"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'>" + row["Remarks1"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Status"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Fabric"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Print"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Colour"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Quality"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Season"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Segments"].ToString() + "</td>");
                str.Append("</tr>");
            }
            str.Append("</tbody></table>");
            StKey.table1 = str.ToString();
            TBLdetail.Add(StKey);
            return TBLdetail.ToArray();
        }

        [HttpGet]
        public TBL[] BindBuyerOrderReport(string modal)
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
            string Export = result[0].Export;
            string UserName = result[0].UserName;
            string TBD = result[0].TBD;
            string Description = result[0].Description;

            if (CompCode == "-Select-" || CompCode == "0")
                CompCode = "";
            int project = result[0].project;
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            List<CData> details = new List<CData>();
            List<TBL> TBLdetail = new List<TBL>();
            TBL StKey = new TBL();

            string TScript = string.Empty;

            string str = "";

            //str = "[OL_BuyerOrder_Report] '" + FromDate + "','" + ToDate + "',3,0,'" + CompCode + "',";
            //str += "'','','','" + ReportGroup + "','" + GroupDate + "','" + Segment + "','" + BuyerIds + "','" + DataGroupBy + "'";

            // ChkQC_Qty = "1";
            if (DelDateType == "1")
            {
                str = "[OL_BuyerOrder_Report] '" + GroupDate + "','" + ReportType + "','" + ReportGroup + "','" + FromDate + "','" + ToDate + "','" + Status + "'";
                str += ",'" + Segment + "','" + CompCode + "','" + BuyerIds + "','" + Brand + "','" + Division + "','" + SampleMerchant + "','" + ProdMerchant + "'";
                str += " ,'" + (WithData != "0" ? 1 : 0) + "','" + ChkQC_Qty + "','" + DelDateType + "','" + Season + "','','',0,'" + UserName + "','" + TBD + "','" + Description + "'";
            }
            else if (DelDateType == "5")
            {
                str = "[OL_BuyerOrder_ReportExcountry_OrderUpdate] '" + GroupDate + "','" + ReportType + "','" + ReportGroup + "','" + FromDate + "','" + ToDate + "','" + Status + "'";
                str += ",'" + Segment + "','" + CompCode + "','" + BuyerIds + "','" + Brand + "','" + Division + "','" + SampleMerchant + "','" + ProdMerchant + "'";
                str += " ,'" + (WithData != "0" ? 1 : 0) + "','" + ChkQC_Qty + "','" + DelDateType + "','" + Season + "'";
            }
            else
            {
                str = "[OL_BuyerOrder_ReportExcountry] '" + GroupDate + "','" + ReportType + "','" + ReportGroup + "','" + FromDate + "','" + ToDate + "','" + Status + "'";
                str += ",'" + Segment + "','" + CompCode + "','" + BuyerIds + "','" + Brand + "','" + Division + "','" + SampleMerchant + "','" + ProdMerchant + "'";
                str += " ,'" + (WithData != "0" ? 1 : 0) + "','" + ChkQC_Qty + "','" + DelDateType + "','" + Season + "','','',0,'" + UserName + "','" + TBD + "','" + Description + "'";
            }

            //  ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(connection.ConnectionString);
            connectionStringBuilder.ConnectTimeout = 0;
            connection.ConnectionString = connectionStringBuilder.ConnectionString;
            SqlCommand command = new SqlCommand(str, connection);
            command.CommandType = CommandType.Text;
            command.CommandTimeout = connection.ConnectionTimeout;
            SqlDataAdapter da = new SqlDataAdapter(command);

            da.Fill(ds);

            if (ReportType == "1")
            {
                string DetRet = "";
                if (DelDateType == "5")
                    DetRet = BindDetailReport_New(ds, FromDate, ToDate, DataGroupBy);
                else
                {
                    if (Export == "1")
                        DetRet = BindDetailReportExport(ds, FromDate, ToDate, DataGroupBy);
                    else
                        DetRet = BindDetailReport(ds, FromDate, ToDate, DataGroupBy, Status);
                }

                StKey.table2 = DetRet;
                TBLdetail.Add(StKey);
                return TBLdetail.ToArray();
            }
            else
            {
                //SampleMerchant = SampleMerchant.Replace("+", "@");
                //ProdMerchant = ProdMerchant.Replace("+", "@");

                if (WithData == "1" && GroupDate == "8")
                    TScript = ExcelData_Shipped(ds.Tables[1], FromDate, ToDate, project, CompCode.Trim(), Buyers, SampleMerchant
                        , ProdMerchant, ReportGroup.Trim(), Segment.Trim(), GroupDate, BuyerIds, ChkQC_Qty, Season, DelDateType, Status, SampleMerchantName, ProdMerchandiserName, WithData, TBD);
                else if (ReportGroup == "Buyer (Style Count)" || ReportGroup == "Buyer (Style Count)  C")
                {

                    TScript = ExcelBuyerBrandStyleCount(ds.Tables[0], FromDate, ToDate, project, CompCode.Trim(), Buyers, SampleMerchant
                        , ProdMerchant, ReportGroup.Trim(), Segment.Trim(), GroupDate, BuyerIds, ChkQC_Qty, Season, DelDateType, Status, SampleMerchantName, ProdMerchandiserName, WithData, TBD);
                }
                else if (ReportGroup == "BuyerCurrency")
                {
                    TScript = ExcelBuyerCurrencyScript(ds.Tables[0], FromDate, ToDate, project, CompCode.Trim(), Buyers, SampleMerchant, ProdMerchant
                        , ReportGroup, Segment.Trim(), GroupDate, BuyerIds, ChkQC_Qty, Season, DelDateType, SampleMerchantName, Status, ProdMerchandiserName, WithData, TBD);
                }
                else if (ReportGroup != "BuyerBrand" && ReportGroup != "BuyingHouse Buyer" && ReportGroup != "BuyerWashProcess"
                    && ReportGroup != "BuyerSegment" && ReportGroup != "BuyerActualSegment" && ReportGroup != "PremisesWashProcess")
                {
                    TScript = ExcelScript(ds.Tables[0], FromDate, ToDate, project, CompCode.Trim(), Buyers, SampleMerchant, ProdMerchant
                        , ReportGroup, Segment.Trim(), GroupDate, BuyerIds, ChkQC_Qty, Season, DelDateType, SampleMerchantName, Status, ProdMerchandiserName, WithData, TBD);
                } 
                else
                {

                    TScript = ExcelBuyerBrand(ds.Tables[0], FromDate, ToDate, project, CompCode.Trim(), Buyers, SampleMerchant
                        , ProdMerchant, ReportGroup.Trim(), Segment.Trim(), GroupDate, BuyerIds, ChkQC_Qty, Season, DelDateType, Status, SampleMerchantName, ProdMerchandiserName, WithData, TBD);
                }
            }
            StKey.table2 = TScript;

            TBLdetail.Add(StKey);
            return TBLdetail.ToArray();
        }

        void Calculate(float MaxValue, string CurrValue, out float DivHeight, out float DivMargin, int Height, int margin)
        {
            float DivPer = float.Parse(CurrValue.ToString()) * 100 / MaxValue;
            DivHeight = Math.Abs((Height * Convert.ToInt16(DivPer)) / 100);
            DivMargin = Math.Abs(margin - DivHeight);
            //return CurrValue;
        }

        [HttpGet]
        public string BindSalesGraphDetail(DataTable dt, string Bar1, string Bar2, string FDate1, string TDate1, string FDate2
            , string TDate2, int project, string LoginName)
        {
            int CountColumn = Convert.ToInt32(dt.Compute("Count(CompCode)", ""));
            int MaxHeigth = 200;
            float MaxValue = Convert.ToSingle(dt.Compute("MAX(" + Bar1 + ")", ""));


            MaxValue = Convert.ToSingle(dt.Compute("MAX(" + Bar1 + ")", ""));
            if (Bar2 != "")
            {
                if (Convert.ToSingle(dt.Compute("MAX(" + Bar2 + ")", "")) > MaxValue)
                    MaxValue = Convert.ToSingle(dt.Compute("MAX(" + Bar2 + ")", ""));
            }

            if (FDate2 == "")
            {
                FDate2 = FDate1;
                TDate2 = TDate1;
            }
            string CurrValue = "";
            float DivPer = 29 * 100 / MaxValue;
            float DivHeight = 200 * DivPer / 100;
            float DivMargin = 300 - DivHeight;

            StringBuilder str1 = new StringBuilder();
            StringBuilder _trBottom = new StringBuilder();

            _trBottom.Append("<tr>");

            string header = "", URL = "";

            str1.Append("<table style='border:1px solid; width:100%' >");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                str1.Append(" <tr> ");

                string OnClick = "";
                if (dt.Rows[i]["KEy_Number"].ToString() != "")
                {
                    //URL = "/TandAapproval/StyleCostPrint.aspx?HeadData=1&Key=" + dt.Rows[i]["KEy_Number"].ToString() + ",&KeyVisibility=1";

                    //   URL = "/ExportOrder/Entry/Main/Default.aspx?key_Number=" + dt.Rows[i]["KEy_Number"].ToString() + "&FinId=1";
                    if ((LoginName.ToString().ToUpper() == "AJAYGUPTA" || LoginName.ToString().ToUpper() == "DEVELOPER") && project == 1)
                        URL = "/TandAapproval/StyleCostPrint.aspx?HeadData=1&Key=" + dt.Rows[i]["KEy_Number"].ToString() + ",&KeyVisibility=1";
                    else
                        URL = "/ExportOrder/Report/OrderSummarySheet/OrderSummarySheet.aspx?Key_Number=" + dt.Rows[i]["KEy_Number"].ToString() + "&FinId=1";

                    OnClick = "onClick=\"javascript:window.open('" + URL + "','mywind1ow','width=1024,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" ";
                }
                else
                {
                    OnClick = " onClick='FirstGraphClick(\"" + dt.Rows[i]["Compcode"].ToString() + "\",\"" + dt.Rows[i]["BuyerName"].ToString()
                    + "\",\"" + dt.Rows[i]["PdMerchant"].ToString() + "\",\"" + dt.Rows[i]["ProdMerchant"].ToString() + "\",\"" + Bar1.ToUpper()
                    + "\",\"" + FDate1 + "\",\"" + TDate1 + "\",1)' ";
                }

                string Q_str = dt.Rows[i][0].ToString();

                str1.Append("<td style='width:200px' >");
                str1.Append(" <label class='BottomHeader' " + OnClick + " > <u> " + Q_str + " </u> </label>");
                str1.Append("</td>");

                str1.Append(" <td style='border-bottom:1px solid grey;'>");
                CurrValue = dt.Rows[i][Bar1].ToString();
                Calculate(MaxValue, CurrValue, out DivHeight, out DivMargin, 500, 450);
                str1.Append(" <label class='TopHeaderDetail' " + OnClick + " ><u> " + CurrValue + " </u> </label> ");
                str1.Append(" <div id='lblBar_C" + i + "'  class='DashDivDetail' " + OnClick + "  style='background:#FF9933;Float:Left;width:" + DivHeight + "px;height:10px'>");
                str1.Append(" </div>");

                if (Bar2 != "")
                {
                    OnClick = " onClick='FirstGraphClick(\"" + dt.Rows[i]["Compcode"].ToString() + "\",\"" + dt.Rows[i]["BuyerName"].ToString()
                    + "\",\"" + dt.Rows[i]["PdMerchant"].ToString() + "\",\"" + dt.Rows[i]["ProdMerchant"].ToString() + "\",\""
                    + Bar1.ToUpper() + "\",\"" + FDate2 + "\",\"" + TDate2 + "\",1)' ";

                    CurrValue = dt.Rows[i][Bar2].ToString();
                    Calculate(MaxValue, CurrValue, out DivHeight, out DivMargin, 500, 450);
                    string Color = "";
                    if (float.Parse(CurrValue) < 0)
                        Color = "#AA4644";
                    else
                        Color = "Green";
                    str1.Append(" <br/> <label  class='TopHeaderDetail' style='Color:" + Color + "'  " + OnClick + " > <u> " + CurrValue + " </u> </label>");
                    str1.Append("  <div id='lblBar_B1'  " + OnClick + " class='DashDivDetail' style='background:" + Color + ";Float:Left;width:" + DivHeight + "px;height:10px'>");
                    str1.Append(" </div>");

                }

                str1.Append(" </td>");

                str1.Append("  </tr> ");

            }
            str1.Append("</table>");
            return str1.ToString();
        }
        public class TBL
        {
            public string table1 { get; set; }
            public string table2 { get; set; }
            public string table3 { get; set; }
        }

        public string ExcelBuyerCurrencyScript(DataTable table, string FDate, string TDate, int project, string Premises, string Buyer, string PDMerchant,
           string ProdMerchant, string ReportType, string Segment, string ExcelType, string BuyerID, string ChkQC_Qty, string Season
           , string DelDateType, string SampleMerchantName, string Status, string ProdMerchandiserName, string WithData,string  TBD)
        {
            string statusType = "", BuyingHouse = "", WashProcess = "";
            StringBuilder str = new StringBuilder();
            str.Append("<table  id='personDataTable' border='1' bgColor='#ffffff' " +
              "borderColor='#000000' cellSpacing='0' cellPadding='4' " +
              "style='font-size:10.0pt; font-family:Calibri; background:white;width:100%;color: black;'  class='table table-bordered'> ");

            string Company = " RICHA GROUP";

            if (Premises != "")
            {
                string str_qur = " Select COMPANY from company where id in (Select companyid  from PREMISES where Compcode = '" + Premises + "' or  PREMISES = '" + Premises + "' ) ";
                Company = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str_qur).ToString();
            }

            str.Append("<thead><tr>");

            string OrderType = "";
            if (project == 0)
                OrderType = "Unshipped";
            if (project == 2)
                OrderType = "Unshipped (Including Project)";
            if (project == 1)
                OrderType = "Shipped";

            if (DelDateType == "0")
                OrderType = "Shipped";
            if (Status == "0")
                OrderType = "Unshipped";
            if (Status == "1")
                OrderType = "Shipped";
            if (Status == "2")
                OrderType = "Unshipped (Including Project)";
            if (Status == "7")
                OrderType = "Projected";
            if (Status == "9")
                OrderType = "Cancelled";
            if (Status == "10")
                OrderType = "Hold";

            //str.Append("<th style='font-size:24px;text-align:center;' colspan=" + table.Columns.Count + " >" + Company + " <span style='font-size:10px;float:right;'> <i>" + OrderType + " </i></span>   <br/><span style='font-size:14px;'>" + Premises
            //    + " </span>  <span style='font-size:10px;float:left;'> " + ReportType + " Wise Summary Report  </span> <span style='font-size:10px;float:right;'>" + FDate + " To " + TDate + " </span> </th></tr>");

            str.Append("<th style='font-size:24px;text-align:center;' colspan=" + table.Columns.Count + " >" + Company + "  <br/>  <span style='font-size:10px;float:center;'> " + ReportType + " Wise " + OrderType + " Summary Report " + FDate + " To " + TDate + " </span> <span style='font-size:10px;float:right;'>"+DateTime.Now.ToString("dd-MMM-yyyy HH:mm")+"</span></th></tr>");

            //str.Append("<tr><th style='font-size:10px;text-align:left;' colspan=" + table.Columns.Count + " > " + ReportType + " Wise Summary Report   ");

            //str.Append(" <span style='float:right;'>" + FDate + " To " + TDate + " </span> </th></tr>");

            str.Append("<tr>");
            var columnHeader = "";
            StringBuilder str_Sub = new StringBuilder();
            for (int i = 0; i < table.Columns.Count; i++)
            {
                if (i < 2)
                {
                    var Fillter = "";
                    if (i == 0)
                    {
                        if (Premises != "" && Premises != "0")
                            Fillter = Premises;
                        if (Buyer != "" && Buyer != "0")
                            Fillter = Buyer;
                        if (SampleMerchantName != "" && SampleMerchantName != "0")
                            Fillter = SampleMerchantName;
                        if (ProdMerchandiserName != "" && ProdMerchandiserName != "0")
                            Fillter = ProdMerchandiserName;
                        str.Append("<th Style='text-align:left;max-width:270px'>" + Fillter + "</th>");
                        str_Sub.Append("<th Style='text-align:left;max-width:270px'>" + Fillter + "</th>");
                    }
                    else
                    {
                        str.Append("<th Style='text-align:left;'>" + Fillter + "</th>");
                        str_Sub.Append("<th Style='text-align:left;'>" + Fillter + "</th>");
                    }
                }
                else
                {
                    if (!columnHeader.Contains(table.Columns[i].ColumnName.Split('_')[0]))
                    {
                        str.Append("<th Style='text-align:center;' colspan='2' >");
                        str.Append("<B>");
                        str.Append(table.Columns[i].ColumnName.Split('_')[0]);
                        str.Append("</B>");
                        str.Append("</th>");

                        str_Sub.Append("<th Style='text-align:center;'><B> PCS </B></th>");
                        str_Sub.Append("<th Style='text-align:center;'><B> Value </B></th>");

                        columnHeader += "," + table.Columns[i].ColumnName.Split('_')[0];

                    }

                }
            }
            str.Append("</tr>");
            str.Append("<tr>");
            str.Append(str_Sub.ToString());
            str.Append("</tr></thead><tbody>");

            string FirstCell = "", rowspan = "rowspan=2";
            int GCount = 0; int RowCnt = 0; ;
            foreach (DataRow row in table.Rows)
            {

                int index = table.Rows.IndexOf(row);
                if ((table.Rows.Count - index) <= 5)
                {
                    // str.Append("</tbody><tfoot>");

                    if (row[0].ToString().Contains("Conversion"))
                    {
                        str.Append("<tr>");
                        str.Append("<th style='text-align:left;' >" + row[0].ToString() + "</th>");
                        str.Append("<th style='text-align:left;' colspan='" + (table.Columns.Count - 1) + "' >" + row[1].ToString() + "  </th>");
                        for (int i = 0; i < table.Columns.Count - 2; i++)
                        {
                            str.Append("<th align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></th>");
                        }
                        str.Append("</tr>");
                    }
                    else
                    {
                        str.Append(" <tr>");
                        for (int j = 0; j < table.Columns.Count; j++)
                        {
                            str.Append("<th style='text-align:" + (j <= 1 ? "left" : "right") + "'>");
                            str.Append("<B>" + row[j].ToString() + "</B>");
                            str.Append("</th>");
                        }
                        str.Append("</tr>");
                    }
                    // str.Append("</tfoot>");
                }
                else
                {

                    str.Append("<tr>");

                    if (FirstCell != row[0].ToString())
                    {

                        FirstCell = row[0].ToString();

                        if (ReportType == "Premises")
                            Premises = FirstCell;
                        else if (ReportType == "Buyer")
                            Buyer = FirstCell;
                        else if (ReportType == "BuyerCurrency")
                            Buyer = FirstCell;
                        else if (ReportType == "PD Merchant")
                            PDMerchant = FirstCell;
                        else if (ReportType == "Prod Merchant")
                            ProdMerchant = FirstCell;
                        else if (ReportType == "Status")
                            statusType = FirstCell;
                        else if (ReportType == "BuyingHouse")
                            BuyingHouse = FirstCell;
                        else if (ReportType == "WashProcess")
                            WashProcess = FirstCell;

                        //rowspan = "rowspan=2";
                        rowspan = "";
                        GCount = 0;
                    }
                    RowCnt++;
                    GCount++;
                    string Type = "";
                    for (int i = 0; i < table.Columns.Count; i++)
                    {

                        if (i == 0)
                        {
                            str.Append("<td Style='text-align:left;padding-left:5px;max-width:270px'>");
                            // if (rowspan != "")
                            //  str.Append("<td Style='text-align:left;padding-left:5px;' " + rowspan + ">");
                        }
                        else if (i == 1)
                        {
                            str.Append("<td Style='text-align:left;padding-left:5px;' >");
                        }
                        else
                            str.Append("<td Style='text-align:right;padding-right:5px;'>");

                        //if (i != 0 )
                        //{

                        if ((i > 3 && ReportType == "BuyerBrand" || i >= 3 && ReportType == "BuyerCurrency" || (i > 1 && ReportType != "BuyerBrand" && ReportType != "BuyerCurrency")) && i < table.Columns.Count)
                        {
                            string td_Data = "", FDat = "", TDat = "";
                            if (int.Parse(ExcelType) >= 3)
                            {
                                if (table.Columns[i].ColumnName.Split('*').Length > 1)
                                {
                                    FDat = table.Columns[i].ColumnName.Split('*')[0];
                                    TDat = table.Columns[i].ColumnName.Split('*')[1];
                                }
                            }
                            else
                            {
                                if (ReportType == "DatePremisesWise")
                                {
                                    FDat = row[0].ToString();
                                    TDat = row[0].ToString();
                                }
                                //if (ReportType == "BuyerCurrency")
                                //{
                                //    if (row[1].ToString().Split('*').Length > 1)
                                //        FDat = row[0].ToString().Split('*')[1];
                                //    else
                                //        FDat = row[0].ToString();

                                //    TDat = row[0].ToString();
                                //}
                                else if (i == 2 && table.Columns[i].ColumnName.Substring(0, 6).Contains("Before"))
                                {
                                    FDat = row[1].ToString().Split('*')[1];
                                    TDat = FDate;
                                }
                                else if (i == table.Columns.Count - 2)
                                {
                                    FDat = "1-" + table.Columns[i].ColumnName.Trim();
                                    TDat = TDate;
                                }
                                else if (i == table.Columns.Count - 1)
                                {
                                    if (ReportType == "BuyerBrand" || ReportType == "BuyerCurrency")
                                        FDat = FDate;
                                    else
                                        FDat = row[1].ToString().Split('*')[1];
                                    TDat = TDate;
                                }
                                else
                                {
                                    var ColumnName = table.Columns[i].ColumnName.Split('_');
                                    int monthindex = Convert.ToDateTime("15-" + ColumnName[0].Trim()).Month;
                                    int totalDays = System.DateTime.DaysInMonth(Convert.ToInt32(ColumnName[0].Trim().Substring(4)), monthindex);

                                    if (project == 1 && i == 2)
                                        FDat = FDate;
                                    else
                                        FDat = "1-" + ColumnName[0].Trim();
                                    TDat = totalDays + "-" + ColumnName[0].Trim();
                                }
                            }
                            Buyer = Buyer.Replace("&", "~");

                            if (table.Columns[i].ColumnName.Trim() == "Total")
                            {
                                FDat = FDate;
                                TDat = TDate;
                            }


                            if (table.Columns[i].ColumnName.Contains("PCS"))
                            {
                                td_Data = " <a href=\"javascript:void(0);\"  id='ah-" + RowCnt + "-" + (i + 1) + "' onClick=\"javascript:window.open('../../../ShippedOrders/Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate="
                                      + FDat + "&TDate=" + TDat + "&IsProjected=" + project + "&Season=" + Season + "&DelDateType=" + DelDateType;

                                if (Premises.Trim() != "")
                                {
                                    td_Data += "&CompCode=" + Premises.Trim();
                                }
                                if (ReportType == "DatePremisesWise")
                                {
                                    td_Data += "&CompCode=" + table.Columns[i].ColumnName.Trim();

                                }

                                if (Buyer != "")
                                    td_Data += "&Buyer=" + Buyer;
                                else
                                    td_Data += "&Buyer=";

                                if (PDMerchant != "")
                                {
                                    td_Data += "&Merchant=" + PDMerchant;
                                    td_Data += "&SampleMerchantName=" + SampleMerchantName;
                                }
                                else
                                {
                                    td_Data += "&Merchant=";
                                    td_Data += "&SampleMerchantName=";
                                }

                                if (ProdMerchant != "")
                                    td_Data += "&ProdMerchant=" + ProdMerchant;
                                else
                                    td_Data += "&ProdMerchant=";

                                if (statusType != "")
                                    td_Data += "&statusType=" + statusType;
                                else
                                    td_Data += "&statusType=";

                                if (project != 0 && project != 2)
                                    td_Data += "&ReportType=" + ReportType;

                                if (ReportType == "WashProcess")
                                    td_Data += "&WashProcess=" + WashProcess.Replace("+", "@").Replace("&", "~"); ;

                                if (ReportType == "BuyerCurrency")
                                    td_Data += "&Currency=" + row[1].ToString();

                                td_Data += "&Segment=" + Segment + "&Type=&BuyerID=" + BuyerID + "&QcQty=" + ChkQC_Qty + "&Status=" + Status + "&BuyingHouse=" + BuyingHouse + "&WithValue=" + WithData+ "&TBD=" + TBD; //" + Type + "

                                td_Data += "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >"
                                    + String.Format("{0:n0}", Convert.ToInt64(row[i].ToString() == "" ? "0" : row[i].ToString())) + "</a> ";

                                //td_Data = " <a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate="
                                //     + FDat + "&TDate=" + TDat + "&IsProjected=" + project + "&CompCode=" + Premises + "&Buyer=" + Buyer + "&Merchant=" + PDMerchant
                                //     + "&ProdMerchant=" + ProdMerchant + "&ReportType=" + ReportType + "&Segment=" + Segment
                                //     + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >"
                                //     + row[i].ToString() + "</a> ";

                                str.Append(td_Data);
                            }
                            else
                            {
                                if (row[i].ToString().Split('*').Length > 1)
                                    td_Data = row[i].ToString().Split('*')[0];
                                else
                                    td_Data = row[i].ToString();

                                //    td_Data = row[i].ToString();
                                str.Append(td_Data);
                            }

                        }
                        else
                        {
                            str.Append(row[i].ToString().Split('*')[0]);
                            Type = row[i].ToString().Split('*')[0];
                        }

                        str.Append("</td>");

                        //}
                    }
                    rowspan = "";
                    str.Append("</tr>");
                }
            }

            if (GCount < 2)
            {
                // RowCnt++;
                //str.Append("<tr>");
                //str.Append("<td Style='text-align:left;padding-left:5px;'>" + FirstCell + "</td>");
                //str.Append("<td Style='text-align:left;padding-left:5px;'>SET</td>");
                //for (int i = 2; i < table.Columns.Count; i++)
                //{
                //    //str.Append("<td Style='text-align:right;padding-right:5px;'>0</td>");
                //    str.Append("<td Style='text-align:right;padding-right:5px;'> <a href=\"javascript:void(0);\" id='ah-" + RowCnt + "-" + (i + 1) + "'>0</a></td>");
                //}
                //str.Append("</tr>");

            }
            //   str.Append("</tbody>");
            if (ReportType != "BuyerCurrency")
            {
                str.Append(" <tfoot><tr>");
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    if (i < 2)
                    {
                        str.Append("<th>");

                        str.Append("</th>");
                    }
                    else
                    {
                        str.Append("<th style='text-align:right;'>");
                        str.Append("<B>");
                        str.Append("</B>");
                        str.Append("</th>");
                    }
                }
                str.Append("</tr></tfoot>");
            }
            str.Append("</tbody></table>");

            return str.ToString();
        }


        public string ExcelScript(DataTable table, string FDate, string TDate, int project, string Premises, string Buyer, string PDMerchant,
            string ProdMerchant, string ReportType, string Segment, string ExcelType, string BuyerID, string ChkQC_Qty, string Season
            , string DelDateType, string SampleMerchantName, string Status, string ProdMerchandiserName, string WithData,string TBD)
        {
            string statusType = "", BuyingHouse = "", WashProcess = "";
            StringBuilder str = new StringBuilder();
            str.Append("<table  id='personDataTable' border='1' bgColor='#ffffff' " +
              "borderColor='#000000' cellSpacing='0' cellPadding='4' " +
              "style='font-size:10.0pt; font-family:Calibri; background:white;width:100%;color: black;'  class='table table-bordered'> ");

            string Company = " RICHA GROUP";

            if (Premises != "")
            {
                string str_qur = " Select COMPANY from company where id in (Select companyid  from PREMISES where Compcode = '" + Premises + "' or  PREMISES = '" + Premises + "' ) ";
                Company = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str_qur).ToString();
            }

            str.Append("<thead><tr>");

            string OrderType = "";
            if (project == 0)
                OrderType = "Unshipped";
            if (project == 2)
                OrderType = "Unshipped (Including Project)";
            if (project == 1)
                OrderType = "Shipped";

            if (DelDateType == "0")
                OrderType = "Shipped";
            if (Status == "0")
                OrderType = "Unshipped";
            if (Status == "1")
                OrderType = "Shipped";
            if (Status == "2")
                OrderType = "Unshipped (Including Project)";
            if (Status == "7")
                OrderType = "Projected";
            if (Status == "9")
                OrderType = "Cancelled";
            if (Status == "10")
                OrderType = "Hold";

            //str.Append("<th style='font-size:24px;text-align:center;' colspan=" + table.Columns.Count + " >" + Company + " <span style='font-size:10px;float:right;'> <i>" + OrderType + " </i></span>   <br/><span style='font-size:14px;'>" + Premises
            //    + " </span>  <span style='font-size:10px;float:left;'> " + ReportType + " Wise Summary Report  </span> <span style='font-size:10px;float:right;'>" + FDate + " To " + TDate + " </span> </th></tr>");

            str.Append("<th style='font-size:24px;text-align:center;' colspan=" + table.Columns.Count + " >" + Company + "  <br/>  <span style='font-size:10px;float:center;'> " + ReportType + " Wise " + OrderType + " Summary Report " + FDate + " To " + TDate + " </span> </th></tr>");

            //str.Append("<tr><th style='font-size:10px;text-align:left;' colspan=" + table.Columns.Count + " > " + ReportType + " Wise Summary Report   ");

            //str.Append(" <span style='float:right;'>" + FDate + " To " + TDate + " </span> </th></tr>");

            str.Append("<tr>");
            for (int i = 0; i < table.Columns.Count; i++)
            {
                if (i < 2)
                {
                    var Fillter = "";
                    if (i == 0)
                    {
                        if (Premises != "" && Premises != "0")
                            Fillter = Premises;
                        if (Buyer != "" && Buyer != "0")
                            Fillter = Buyer;
                        if (SampleMerchantName != "" && SampleMerchantName != "0")
                            Fillter = SampleMerchantName;
                        if (ProdMerchandiserName != "" && ProdMerchandiserName != "0")
                            Fillter = ProdMerchandiserName;
                        str.Append("<th Style='text-align:left;max-width:270px'>" + Fillter + "</th>");
                    }
                    else
                        str.Append("<th Style='text-align:left;'>" + Fillter + "</th>");
                }
                //str.Append("<th Style='text-align:left;padding-left:5px;max-width: 150px;'>");
                else
                {
                    str.Append("<th Style='text-align:right;'>");
                    //str.Append("<th Style='text-align:right;padding-right:5px;min-width: 58px;'>");
                    str.Append("<B>");
                    if (int.Parse(ExcelType) >= 3 && table.Columns[i].ColumnName.Split('*').Length > 1)
                    {
                        str.Append(table.Columns[i].ColumnName.Split('*')[0] + "<br/>" + "To" + "<br/>" + table.Columns[i].ColumnName.Split('*')[1]);
                    }
                    else
                        str.Append(table.Columns[i].ColumnName);

                    str.Append("</B>");
                    str.Append("</th>");
                }
            }
            str.Append("</tr></thead><tbody>");

            string FirstCell = "", rowspan = "rowspan=2";
            int GCount = 0; int RowCnt = 0; ;
            foreach (DataRow row in table.Rows)
            {
                if (ReportType == "BuyerCurrency")
                {
                    if (row[1].ToString() == "Break")
                    {
                        str.Append("<tr>");
                        str.Append("<td >" + row[0].ToString() + "</td>");
                        str.Append("<td colspan='" + (table.Columns.Count) + "' > </td>");
                        for (int i = 0; i < table.Columns.Count - 2; i++)
                        {
                            str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                        }
                        str.Append("</tr>");
                        continue;
                    }
                    else if (row[1].ToString().Contains("Conversion"))
                    {
                        str.Append("<tr>");
                        str.Append("<td >" + row[0].ToString() + "</td>");
                        str.Append("<td >" + row[1].ToString() + " </td>");
                        str.Append("<td colspan='" + (table.Columns.Count - 2) + "' >" + row[2].ToString() + "  </td>");
                        for (int i = 0; i < table.Columns.Count - 3; i++)
                        {
                            str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                        }
                        str.Append("</tr>");
                        continue;
                    }

                }
                str.Append("<tr>");

                if (FirstCell != row[0].ToString())
                {
                    if (GCount < 2 && FirstCell != "")
                    {
                        // RowCnt++;
                        //str.Append("<td Style='text-align:left;padding-left:5px;'>" + FirstCell + "</td>");
                        //str.Append("<td Style='text-align:left;padding-left:5px;'>SET</td>");
                        //for (int i = 2; i < table.Columns.Count; i++)
                        //{
                        //    //str.Append("<td Style='text-align:right;padding-right:5px;'>0</td>");
                        //    str.Append("<td Style='text-align:right;padding-right:5px;'> <a href=\"javascript:void(0);\" id='ah-" + RowCnt + "-" + (i + 1) + "'>0</a></td>");
                        //}
                        //str.Append("</tr>");
                        //str.Append("<tr>");

                    }
                    FirstCell = row[0].ToString();

                    if (ReportType == "Premises")
                        Premises = FirstCell;
                    else if (ReportType == "Buyer")
                        Buyer = FirstCell;
                    else if (ReportType == "BuyerCurrency")
                        Buyer = FirstCell;
                    else if (ReportType == "PD Merchant")
                        PDMerchant = FirstCell;
                    else if (ReportType == "Prod Merchant")
                        ProdMerchant = FirstCell;
                    else if (ReportType == "Status")
                        statusType = FirstCell;
                    else if (ReportType == "BuyingHouse")
                        BuyingHouse = FirstCell;
                    else if (ReportType == "WashProcess")
                        WashProcess = FirstCell;

                    //rowspan = "rowspan=2";
                    rowspan = "";
                    GCount = 0;
                }
                RowCnt++;
                GCount++;
                string Type = "";
                for (int i = 0; i < table.Columns.Count; i++)
                {

                    if (i == 0)
                    {
                        str.Append("<td Style='text-align:left;padding-left:5px;max-width:270px'>");
                        // if (rowspan != "")
                        //  str.Append("<td Style='text-align:left;padding-left:5px;' " + rowspan + ">");
                    }
                    else if (i == 1)
                    {
                        str.Append("<td Style='text-align:left;padding-left:5px;' >");
                    }
                    else
                        str.Append("<td Style='text-align:right;padding-right:5px;'>");

                    //if (i != 0 )
                    //{

                    if ((i > 3 && ReportType == "BuyerBrand" || i >= 3 && ReportType == "BuyerCurrency" || (i > 1 && ReportType != "BuyerBrand" && ReportType != "BuyerCurrency")) && i < table.Columns.Count)
                    {
                        string td_Data = "", FDat = "", TDat = "";
                        if (int.Parse(ExcelType) >= 3)
                        {
                            if (table.Columns[i].ColumnName.Split('*').Length > 1)
                            {
                                FDat = table.Columns[i].ColumnName.Split('*')[0];
                                TDat = table.Columns[i].ColumnName.Split('*')[1];
                            }
                        }
                        else
                        {
                            if (ReportType == "DatePremisesWise")
                            {
                                FDat = row[0].ToString();
                                TDat = row[0].ToString();
                            }
                            //if (ReportType == "BuyerCurrency")
                            //{
                            //    if (row[1].ToString().Split('*').Length > 1)
                            //        FDat = row[0].ToString().Split('*')[1];
                            //    else
                            //        FDat = row[0].ToString();

                            //    TDat = row[0].ToString();
                            //}
                            else if (i == 2 && table.Columns[i].ColumnName.Substring(0, 6).Contains("Before"))
                            {
                                FDat = row[1].ToString().Split('*')[1];
                                TDat = FDate;
                            }
                            else if (i == table.Columns.Count - 2)
                            {
                                FDat = "1-" + table.Columns[i].ColumnName.Trim();
                                TDat = TDate;
                            }
                            else if (i == table.Columns.Count - 1)
                            {
                                if (ReportType == "BuyerBrand" || ReportType == "BuyerCurrency")
                                    FDat = FDate;
                                else
                                    FDat = row[1].ToString().Split('*')[1];
                                TDat = TDate;
                            }
                            else
                            {
                                int monthindex = Convert.ToDateTime("15-" + table.Columns[i].ColumnName.Trim()).Month;
                                int totalDays = System.DateTime.DaysInMonth(Convert.ToInt32(table.Columns[i].ColumnName.Trim().Substring(4)), monthindex);

                                if (project == 1 && i == 2)
                                    FDat = FDate;
                                else
                                    FDat = "1-" + table.Columns[i].ColumnName.Trim();
                                TDat = totalDays + "-" + table.Columns[i].ColumnName.Trim();
                            }
                        }
                        Buyer = Buyer.Replace("&", "~");

                        if (table.Columns[i].ColumnName.Trim() == "Total")
                        {
                            FDat = FDate;
                            TDat = TDate;
                        }

                        if (ReportType == "BuyerCurrency" && row[0].ToString() == "")
                        {
                            if (row[i].ToString().Split('*').Length > 1)
                                td_Data = row[i].ToString().Split('*')[0];
                            else
                                td_Data = row[i].ToString();

                            //    td_Data = row[i].ToString();
                            str.Append(td_Data);
                        }
                        else
                        {
                            td_Data = " <a href=\"javascript:void(0);\"  id='ah-" + RowCnt + "-" + (i + 1) + "' onClick=\"javascript:window.open('../../../ShippedOrders/Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate="
                                  + FDat + "&TDate=" + TDat + "&IsProjected=" + project + "&Season=" + Season + "&DelDateType=" + DelDateType;

                            if (Premises.Trim() != "")
                            {
                                td_Data += "&CompCode=" + Premises.Trim();
                            }
                            if (ReportType == "DatePremisesWise")
                            {
                                td_Data += "&CompCode=" + table.Columns[i].ColumnName.Trim();

                            }

                            if (Buyer != "")
                                td_Data += "&Buyer=" + Buyer;
                            else
                                td_Data += "&Buyer=";

                            if (PDMerchant != "")
                            {
                                td_Data += "&Merchant=" + PDMerchant;
                                td_Data += "&SampleMerchantName=" + SampleMerchantName;
                            }
                            else
                            {
                                td_Data += "&Merchant=";
                                td_Data += "&SampleMerchantName=";
                            }

                            if (ProdMerchant != "")
                                td_Data += "&ProdMerchant=" + ProdMerchant;
                            else
                                td_Data += "&ProdMerchant=";

                            if (statusType != "")
                                td_Data += "&statusType=" + statusType;
                            else
                                td_Data += "&statusType=";

                            if (project != 0 && project != 2)
                                td_Data += "&ReportType=" + ReportType;

                            if (ReportType == "WashProcess")
                                td_Data += "&WashProcess=" + WashProcess.Replace("+", "@").Replace("&", "~"); ;

                            if (ReportType == "BuyerCurrency")
                                td_Data += "&Currency=" + row[1].ToString();

                            td_Data += "&Segment=" + Segment + "&Type=" + Type + "&BuyerID=" + BuyerID + "&QcQty=" + ChkQC_Qty + "&Status=" + Status + "&BuyingHouse=" + BuyingHouse + "&WithValue=" + WithData+ "&TBD=" + TBD; 

                            td_Data += "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >"
                                + String.Format("{0:n0}", Convert.ToInt64(row[i].ToString() == "" ? "0" : row[i].ToString())) + "</a> ";

                            //td_Data = " <a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate="
                            //     + FDat + "&TDate=" + TDat + "&IsProjected=" + project + "&CompCode=" + Premises + "&Buyer=" + Buyer + "&Merchant=" + PDMerchant
                            //     + "&ProdMerchant=" + ProdMerchant + "&ReportType=" + ReportType + "&Segment=" + Segment
                            //     + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >"
                            //     + row[i].ToString() + "</a> ";

                            str.Append(td_Data);
                        }
                    }
                    else
                    {
                        str.Append(row[i].ToString().Split('*')[0]);
                        Type = row[i].ToString().Split('*')[0];
                    }

                    str.Append("</td>");

                    //}
                }
                rowspan = "";
                str.Append("</tr>");
            }

            if (GCount < 2)
            {
                // RowCnt++;
                //str.Append("<tr>");
                //str.Append("<td Style='text-align:left;padding-left:5px;'>" + FirstCell + "</td>");
                //str.Append("<td Style='text-align:left;padding-left:5px;'>SET</td>");
                //for (int i = 2; i < table.Columns.Count; i++)
                //{
                //    //str.Append("<td Style='text-align:right;padding-right:5px;'>0</td>");
                //    str.Append("<td Style='text-align:right;padding-right:5px;'> <a href=\"javascript:void(0);\" id='ah-" + RowCnt + "-" + (i + 1) + "'>0</a></td>");
                //}
                //str.Append("</tr>");

            }
            str.Append("</tbody>");
            if (ReportType != "BuyerCurrency")
            {
                str.Append(" <tfoot><tr>");
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    if (i < 2)
                    {
                        str.Append("<th>");

                        str.Append("</th>");
                    }
                    else
                    {
                        str.Append("<th style='text-align:right;'>");
                        str.Append("<B>");
                        str.Append("</B>");
                        str.Append("</th>");
                    }
                }
                str.Append("</tr></tfoot>");
            }
            str.Append("</table>");

            return str.ToString();
        }

     public string ExcelBuyerBrandStyleCount(DataTable table, string FDate, string TDate, int project, string Premises, string Buyer, string PDMerchant,
     string ProdMerchant, string ReportType, string Segment, string ExcelType, string BuyerID, string ChkQC_Qty, string Season
     , string DelDateType, string Status, string SampleMerchantName, string ProdMerchandiserName, string WithData, string TBD)
        {
            StringBuilder str = new StringBuilder();
            str.Append("<table id='personDataTable' border='1' bgColor='#ffffff' " +
              "borderColor='#000000' cellSpacing='0' cellPadding='0' " +
              "style='font-size:10.0pt; font-family:Calibri; background:white;width:100%;color: black;' class='table table-bordered' > ");

            str.Append("<thead><tr>");// style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border-top: solid 2px #000000' >");

            string Company = " RICHA GROUP";

            if (Premises != "" && Premises != "-Select-")
            {
                string str_qur = " Select COMPANY from company where id in (Select companyid  from PREMISES where N_CompCode in (Select item from dbo.split('" + Premises + "',',')) or PREMISES  in (Select item from dbo.split('" + Premises + "',','))  or Compcode  in (Select item from dbo.split('" + Premises + "',',')) ) ";
                Company = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str_qur).ToString();
            }

            string OrderType = "";
            if (project == 0)
                OrderType = "Unshipped";
            if (project == 2)
                OrderType = "Unshipped(Including Project)";
            if (project == 1)
                OrderType = "Shipped";

            if (DelDateType == "0")
                OrderType = "Shipped";

            if (Status == "0")
                OrderType = "Unshipped";
            if (Status == "1")
                OrderType = "Shipped";
            if (Status == "2")
                OrderType = "Unshipped (Including Project)";
            if (Status == "7")
                OrderType = "Projected";
            if (Status == "9")
                OrderType = "Cancelled";
            if (Status == "10")
                OrderType = "Hold";
             

            str.Append("<th style='font-size:24px;text-align:center;' colspan=" + table.Columns.Count + " >" + Company + "  <br/>  <span style='font-size:10px;float:center;'> " + ReportType + " Wise " + OrderType + " Summary Report " + FDate + " To " + TDate + " </span> </th></tr>");

            str.Append("<tr>");

            var BuyingHouse = 0;
            if (ReportType == "BuyingHouse Buyer")
                BuyingHouse = 1;

            if (ReportType == "BuyerWashProcess")
                BuyingHouse = 2;

            if (ReportType == "BuyerSegment")
                BuyingHouse = 3;

            if (ReportType == "BuyerActualSegment")
                BuyingHouse = 4;

            if (ReportType == "PremisesWashProcess")
                BuyingHouse = 5;

            ReportType = "BuyerBrand";

            for (int i = 0; i < table.Columns.Count; i++)
            {
                if (i < 3)
                {
                    var Fillter = "";
                    if (i == 0)
                    {
                        if (Premises != "" && Premises != "0")
                            Fillter = Premises;
                        if (Buyer != "" && Buyer != "0")
                            Fillter = Buyer;
                        if (SampleMerchantName != "" && SampleMerchantName != "0")
                            Fillter = SampleMerchantName;
                        if (ProdMerchandiserName != "" && ProdMerchandiserName != "0")
                            Fillter = ProdMerchandiserName;
                        str.Append("<th Style='text-align:left;'>" + Fillter + "</th>");
                    }
                    else
                    {

                        //str.Append("<th Style='text-align:left;padding-left:5px;max-width: 150px;'>");
                        str.Append("<th>");
                        str.Append("<B>");
                        str.Append(table.Columns[i].ColumnName);
                        str.Append("</B>");
                        str.Append("</th>");
                    }
                }
                else
                {
                    //                    str.Append("<th Style='text-align:right;padding-right:5px;min-width: 58px;'>");
                    str.Append("<th Style='text-align: right;'>");
                    str.Append("<B>");
                    if (int.Parse(ExcelType) >= 3 && table.Columns[i].ColumnName.Split('*').Length > 1)
                    {
                        str.Append(table.Columns[i].ColumnName.Split('*')[0] + "<br/>" + "To" + "<br/>" + table.Columns[i].ColumnName.Split('*')[1]);
                    }
                    else
                        str.Append(table.Columns[i].ColumnName);

                    str.Append("</B>");
                    str.Append("</th>");
                }
            }




            str.Append("</tr></thead><tbody>");

            string FirstCell = "", BrandCell = "", rowspan = "rowspan=2";
            int GCount = 0; int RowCnt = 0;
            foreach (DataRow row in table.Rows)
            {
                str.Append("<tr>");

                if (FirstCell != row[0].ToString() || BrandCell != row[1].ToString())
                {
                    if (GCount < 2 && BrandCell != "")
                    {
                        // RowCnt++;
                        //str.Append("<td Style='text-align:left;padding-left:5px;'>" + FirstCell + "</td>");
                        //str.Append("<td Style='text-align:left;padding-left:5px;'>" + BrandCell + "</td>");
                        //str.Append("<td Style='text-align:left;padding-left:5px;'>SET</td>");
                        //for (int i = 3; i < table.Columns.Count; i++)
                        //{
                        //    str.Append("<td Style='text-align:right;padding-right:5px;'> <a href=\"javascript:void(0);\" id='ah-" + RowCnt + "-" + (i + 1) + "'>0</a></td>");
                        //    //str.Append("<td Style='text-align:right;padding-right:5px;'>0</td>");
                        //}
                        //str.Append("</tr>");
                        //str.Append("<tr>");
                    }
                    FirstCell = row[0].ToString();
                    BrandCell = row[1].ToString();

                    if (ReportType == "Premises" || ReportType == "Premises")
                        Premises = FirstCell;
                    else if (ReportType == "Buyer")
                        Buyer = FirstCell;
                    else if (ReportType == "PD Merchant")
                        PDMerchant = FirstCell;
                    else if (ReportType == "Prod Merchant")
                        ProdMerchant = FirstCell;


                    rowspan = "rowspan=2";
                    rowspan = "";
                    GCount = 0;
                }

                RowCnt++;
                GCount++;
                string Type = "";
                for (int i = 0; i < table.Columns.Count; i++)
                {

                    if (i == 0)
                    {
                        // if (rowspan != "")
                        str.Append("<td Style='text-align:left;padding-left:5px;' " + rowspan + ">");
                    }
                    else if (i < 3 && i != 0)
                    {
                        str.Append("<td Style='text-align:left;padding-left:5px;' >");
                    }
                    else
                        str.Append("<td Style='text-align:right;padding-right:5px;'>");

                    //if (i != 0 || rowspan != "")
                    //{

                    if ((i > 2 && ReportType == "BuyerBrand" || (i > 1 && ReportType != "BuyerBrand")) && i < table.Columns.Count)
                    {
                        string td_Data = "", FDat = "", TDat = "";

                        if (int.Parse(ExcelType) >= 3)
                        {
                            if (table.Columns[i].ColumnName.Split('*').Length > 1)
                            {
                                FDat = table.Columns[i].ColumnName.Split('*')[0];
                                TDat = table.Columns[i].ColumnName.Split('*')[1];
                            }
                        }
                        else
                        {
                            if (i == table.Columns.Count - 2)
                            {
                                FDat = "1-" + table.Columns[i].ColumnName.Trim();
                                TDat = TDate;
                            }
                            else if (i == table.Columns.Count - 1)
                            {
                                if (ReportType == "BuyerBrand")
                                    FDat = FDate;
                                else
                                    FDat = row[1].ToString().Split('*')[1];
                                TDat = TDate;
                            }
                            else
                            {
                                
                            }
                        }

                        Buyer = Buyer.Replace("&", "~");

                        if (table.Columns[i].ColumnName.Trim() == "Total")
                        {
                            FDat = FDate;
                            TDat = TDate;
                        }

                        td_Data = " <a href=\"javascript:void(0);\" id='ah-" + RowCnt + "-" + (i + 1) + "' onClick=\"javascript:window.open('../../../ShippedOrders/Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate="
                              + FDat + "&TDate=" + TDat + "&IsProjected=" + project + "&Season=" + Season + "&DelDateType=" + DelDateType;

                        if (Premises.Trim() != "")
                            td_Data += "&CompCode=" + Premises.Trim();

                        if (BuyingHouse == 1)
                            td_Data += "&Buyer=" + BrandCell.Replace("&", "~") + "&Brand=";
                        else if (BuyingHouse == 2)
                            td_Data += "&Buyer=" + FirstCell.Replace("&", "~") + "&Brand=&WashProcess=" + BrandCell.Replace("&", "~").Replace("+", "@");
                        else if (BuyingHouse == 3 || BuyingHouse == 4)
                            td_Data += "&Buyer=" + FirstCell.Replace("&", "~") + "&Brand=&Segment=" + BrandCell.Replace("&", "~");
                        else if (BuyingHouse == 5)
                            td_Data += "&CompCode=" + FirstCell.Replace("&", "~") + "&Brand=&WashProcess=" + BrandCell.Replace("&", "~");
                        else
                            td_Data += "&Buyer=" + FirstCell.Replace("&", "~") + "&Brand=" + BrandCell.Replace("&", "~");



                        //if (Buyer != "")
                        if (PDMerchant != "")
                            td_Data += "&Merchant=" + PDMerchant;

                        if (ProdMerchant != "")
                            td_Data += "&ProdMerchant=" + ProdMerchant;

                        if (BuyingHouse == 3)
                            td_Data += "&ReportType=BuyerSegment";
                        else if (BuyingHouse == 4)
                            td_Data += "&ReportType=BuyerActualSegment";
                        else if (BuyingHouse == 2)
                            td_Data += "&ReportType=WashProcess";
                        else if (BuyingHouse == 5)
                            td_Data += "&ReportType=PremisesWashProcess";
                        else if (project != 0 && project != 2)
                            td_Data += "&ReportType=" + ReportType;

                        if (BuyingHouse != 3 && BuyingHouse != 4)
                            td_Data += "&Segment=" + Segment;

                        td_Data += "&Type=" + Type + "&BuyerID=" + BuyerID + "&QcQty=" + ChkQC_Qty + "&Status=" + Status + "&WithValue=" + WithData + "&TBD=" + TBD;
                        td_Data += "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >"
                            + String.Format("{0:n0}", row[i].ToString()) + "</a> ";

                        //td_Data = " <a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate="
                        //     + FDat + "&TDate=" + TDat + "&IsProjected=" + project + "&CompCode=" + Premises + "&Buyer=" + Buyer + "&Merchant=" + PDMerchant
                        //     + "&ProdMerchant=" + ProdMerchant + "&ReportType=" + ReportType + "&Segment=" + Segment
                        //     + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >"
                        //     + row[i].ToString() + "</a> ";

                        str.Append(td_Data);
                    }
                    else
                    {
                        str.Append(row[i].ToString().Split('*')[0]);
                        Type = row[i].ToString().Split('*')[0];
                    }

                    str.Append("</td>");

                    //}
                }
                rowspan = "";
                str.Append("</tr>");
            }

            

            str.Append("</tbody><tfoot><tr>");
            for (int i = 0; i < table.Columns.Count; i++)
            {
                if (i < 3)
                {
                    str.Append("<th>");

                    str.Append("</th>");
                }
                else
                {
                    str.Append("<th style='text-align:right;'>");
                    str.Append("<B>");
                    str.Append("</B>");
                    str.Append("</th>");
                }
            }
            str.Append("</tr></tfoot>");
            str.Append("</table>");

            return str.ToString();
        }


        public string ExcelBuyerBrand(DataTable table, string FDate, string TDate, int project, string Premises, string Buyer, string PDMerchant,
            string ProdMerchant, string ReportType, string Segment, string ExcelType, string BuyerID, string ChkQC_Qty, string Season
            , string DelDateType, string Status, string SampleMerchantName, string ProdMerchandiserName, string WithData,string TBD)
        {
            StringBuilder str = new StringBuilder();
            str.Append("<table id='personDataTable' border='1' bgColor='#ffffff' " +
              "borderColor='#000000' cellSpacing='0' cellPadding='0' " +
              "style='font-size:10.0pt; font-family:Calibri; background:white;width:100%;color: black;' class='table table-bordered' > ");

            str.Append("<thead><tr>");// style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border-top: solid 2px #000000' >");

            string Company = " RICHA GROUP";

            if (Premises != "" && Premises != "-Select-")
            {
                string str_qur = " Select COMPANY from company where id in (Select companyid  from PREMISES where N_CompCode in (Select item from dbo.split('" + Premises + "',',')) or PREMISES  in (Select item from dbo.split('" + Premises + "',','))  or Compcode  in (Select item from dbo.split('" + Premises + "',',')) ) ";
                Company = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str_qur).ToString();
            }

            string OrderType = "";
            if (project == 0)
                OrderType = "Unshipped";
            if (project == 2)
                OrderType = "Unshipped(Including Project)";
            if (project == 1)
                OrderType = "Shipped";

            if (DelDateType == "0")
                OrderType = "Shipped";

            if (Status == "0")
                OrderType = "Unshipped";
            if (Status == "1")
                OrderType = "Shipped";
            if (Status == "2")
                OrderType = "Unshipped (Including Project)";
            if (Status == "7")
                OrderType = "Projected";
            if (Status == "9")
                OrderType = "Cancelled";
            if (Status == "10")
                OrderType = "Hold";

            //str.Append("<th style='font-size:24px;text-align:center;' colspan=" + table.Columns.Count + " >" + Company + " <span style='font-size:10px;float:right;'> <i>" + OrderType + " </i></span>  <br/><span style='font-size:14px;'>" + Premises + " </span>");
            //str.Append(" <span style='font-size:10px;float:left;'> " + ReportType + " Wise Summary Report  </span> ");
            //str.Append(" <span style='font-size:10px;float:right;'>" + FDate + " To " + TDate + "   </span> ");

            //str.Append("  </th></tr>");

            str.Append("<th style='font-size:24px;text-align:center;' colspan=" + table.Columns.Count + " >" + Company + "  <br/>  <span style='font-size:10px;float:center;'> " + ReportType + " Wise " + OrderType + " Summary Report " + FDate + " To " + TDate + " </span> </th></tr>");

            str.Append("<tr>");

            var BuyingHouse = 0;
            if (ReportType == "BuyingHouse Buyer")
                BuyingHouse = 1;

            if (ReportType == "BuyerWashProcess")
                BuyingHouse = 2;

            if (ReportType == "BuyerSegment")
                BuyingHouse = 3;

            if (ReportType == "BuyerActualSegment")
                BuyingHouse = 4;

            if (ReportType == "PremisesWashProcess")
                BuyingHouse = 5;

            ReportType = "BuyerBrand";

            for (int i = 0; i < table.Columns.Count; i++)
            {
                if (i < 3)
                {
                    var Fillter = "";
                    if (i == 0)
                    {
                        if (Premises != "" && Premises != "0")
                            Fillter = Premises;
                        if (Buyer != "" && Buyer != "0")
                            Fillter = Buyer;
                        if (SampleMerchantName != "" && SampleMerchantName != "0")
                            Fillter = SampleMerchantName;
                        if (ProdMerchandiserName != "" && ProdMerchandiserName != "0")
                            Fillter = ProdMerchandiserName;
                        str.Append("<th Style='text-align:left;'>" + Fillter + "</th>");
                    }
                    else
                    {

                        //str.Append("<th Style='text-align:left;padding-left:5px;max-width: 150px;'>");
                        str.Append("<th>");
                        str.Append("<B>");
                        str.Append(table.Columns[i].ColumnName);
                        str.Append("</B>");
                        str.Append("</th>");
                    }
                }
                else
                {
                    //                    str.Append("<th Style='text-align:right;padding-right:5px;min-width: 58px;'>");
                    str.Append("<th Style='text-align: right;'>");
                    str.Append("<B>");
                    if (int.Parse(ExcelType) >= 3 && table.Columns[i].ColumnName.Split('*').Length > 1)
                    {
                        str.Append(table.Columns[i].ColumnName.Split('*')[0] + "<br/>" + "To" + "<br/>" + table.Columns[i].ColumnName.Split('*')[1]);
                    }
                    else
                        str.Append(table.Columns[i].ColumnName);

                    str.Append("</B>");
                    str.Append("</th>");
                }
            }




            str.Append("</tr></thead><tbody>");

            string FirstCell = "", BrandCell = "", rowspan = "rowspan=2";
            int GCount = 0; int RowCnt = 0;
            foreach (DataRow row in table.Rows)
            {
                str.Append("<tr>");

                if (FirstCell != row[0].ToString() || BrandCell != row[1].ToString())
                {
                    if (GCount < 2 && BrandCell != "")
                    {
                        // RowCnt++;
                        //str.Append("<td Style='text-align:left;padding-left:5px;'>" + FirstCell + "</td>");
                        //str.Append("<td Style='text-align:left;padding-left:5px;'>" + BrandCell + "</td>");
                        //str.Append("<td Style='text-align:left;padding-left:5px;'>SET</td>");
                        //for (int i = 3; i < table.Columns.Count; i++)
                        //{
                        //    str.Append("<td Style='text-align:right;padding-right:5px;'> <a href=\"javascript:void(0);\" id='ah-" + RowCnt + "-" + (i + 1) + "'>0</a></td>");
                        //    //str.Append("<td Style='text-align:right;padding-right:5px;'>0</td>");
                        //}
                        //str.Append("</tr>");
                        //str.Append("<tr>");
                    }
                    FirstCell = row[0].ToString();
                    BrandCell = row[1].ToString();

                    if (ReportType == "Premises" || ReportType == "Premises")
                        Premises = FirstCell;
                    else if (ReportType == "Buyer")
                        Buyer = FirstCell;
                    else if (ReportType == "PD Merchant")
                        PDMerchant = FirstCell;
                    else if (ReportType == "Prod Merchant")
                        ProdMerchant = FirstCell;


                    rowspan = "rowspan=2";
                    rowspan = "";
                    GCount = 0;
                }

                RowCnt++;
                GCount++;
                string Type = "";
                for (int i = 0; i < table.Columns.Count; i++)
                {

                    if (i == 0)
                    {
                        // if (rowspan != "")
                        str.Append("<td Style='text-align:left;padding-left:5px;' " + rowspan + ">");
                    }
                    else if (i < 3 && i != 0)
                    {
                        str.Append("<td Style='text-align:left;padding-left:5px;' >");
                    }
                    else
                        str.Append("<td Style='text-align:right;padding-right:5px;'>");

                    //if (i != 0 || rowspan != "")
                    //{

                    if ((i > 2 && ReportType == "BuyerBrand" || (i > 1 && ReportType != "BuyerBrand")) && i < table.Columns.Count)
                    {
                        string td_Data = "", FDat = "", TDat = "";

                        if (int.Parse(ExcelType) >= 3)
                        {
                            if (table.Columns[i].ColumnName.Split('*').Length > 1)
                            {
                                FDat = table.Columns[i].ColumnName.Split('*')[0];
                                TDat = table.Columns[i].ColumnName.Split('*')[1];
                            }
                        }
                        else
                        {
                            if (i == table.Columns.Count - 2)
                            {
                                FDat = "1-" + table.Columns[i].ColumnName.Trim();
                                TDat = TDate;
                            }
                            else if (i == table.Columns.Count - 1)
                            {
                                if (ReportType == "BuyerBrand")
                                    FDat = FDate;
                                else
                                    FDat = row[1].ToString().Split('*')[1];
                                TDat = TDate;
                            }
                            else
                            {
                                int monthindex = Convert.ToDateTime("15-" + table.Columns[i].ColumnName.Trim()).Month;
                                int totalDays = System.DateTime.DaysInMonth(Convert.ToInt32(table.Columns[i].ColumnName.Trim().Substring(4)), monthindex);

                                if (i == 3)
                                    FDat = FDate;
                                else
                                    FDat = "1-" + table.Columns[i].ColumnName.Trim();
                                TDat = totalDays + "-" + table.Columns[i].ColumnName.Trim();
                            }
                        }

                        Buyer = Buyer.Replace("&", "~");

                        if (table.Columns[i].ColumnName.Trim() == "Total")
                        {
                            FDat = FDate;
                            TDat = TDate;
                        }

                        td_Data = " <a href=\"javascript:void(0);\" id='ah-" + RowCnt + "-" + (i + 1) + "' onClick=\"javascript:window.open('../../../ShippedOrders/Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate="
                              + FDat + "&TDate=" + TDat + "&IsProjected=" + project + "&Season=" + Season + "&DelDateType=" + DelDateType;

                        if (Premises.Trim() != "")
                            td_Data += "&CompCode=" + Premises.Trim();

                        if (BuyingHouse == 1)
                            td_Data += "&Buyer=" + BrandCell.Replace("&", "~") + "&Brand=";
                        else if (BuyingHouse == 2)
                            td_Data += "&Buyer=" + FirstCell.Replace("&", "~") + "&Brand=&WashProcess=" + BrandCell.Replace("&", "~").Replace("+", "@");
                        else if (BuyingHouse == 3 || BuyingHouse == 4)
                            td_Data += "&Buyer=" + FirstCell.Replace("&", "~") + "&Brand=&Segment=" + BrandCell.Replace("&", "~");
                        else if (BuyingHouse == 5)
                            td_Data += "&CompCode=" + FirstCell.Replace("&", "~") + "&Brand=&WashProcess=" + BrandCell.Replace("&", "~");
                        else
                            td_Data += "&Buyer=" + FirstCell.Replace("&", "~") + "&Brand=" + BrandCell.Replace("&", "~");



                        //if (Buyer != "")
                        if (PDMerchant != "")
                            td_Data += "&Merchant=" + PDMerchant;

                        if (ProdMerchant != "")
                            td_Data += "&ProdMerchant=" + ProdMerchant;

                        if (BuyingHouse == 3)
                            td_Data += "&ReportType=BuyerSegment";
                        else if (BuyingHouse == 4)
                            td_Data += "&ReportType=BuyerActualSegment";
                        else if (BuyingHouse == 2)
                            td_Data += "&ReportType=WashProcess";
                        else if (BuyingHouse == 5)
                            td_Data += "&ReportType=PremisesWashProcess";
                        else if (project != 0 && project != 2)
                            td_Data += "&ReportType=" + ReportType;

                        if (BuyingHouse != 3 && BuyingHouse != 4)
                            td_Data += "&Segment=" + Segment;

                        td_Data += "&Type=" + Type + "&BuyerID=" + BuyerID + "&QcQty=" + ChkQC_Qty + "&Status=" + Status + "&WithValue=" + WithData+ "&TBD=" + TBD;
                        td_Data += "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >"
                            + String.Format("{0:n0}", row[i].ToString()) + "</a> ";

                        //td_Data = " <a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate="
                        //     + FDat + "&TDate=" + TDat + "&IsProjected=" + project + "&CompCode=" + Premises + "&Buyer=" + Buyer + "&Merchant=" + PDMerchant
                        //     + "&ProdMerchant=" + ProdMerchant + "&ReportType=" + ReportType + "&Segment=" + Segment
                        //     + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >"
                        //     + row[i].ToString() + "</a> ";

                        str.Append(td_Data);
                    }
                    else
                    {
                        str.Append(row[i].ToString().Split('*')[0]);
                        Type = row[i].ToString().Split('*')[0];
                    }

                    str.Append("</td>");

                    //}
                }
                rowspan = "";
                str.Append("</tr>");
            }

            if (GCount < 2)
            {
                // RowCnt++;
                //str.Append("<tr>");
                //str.Append("<td Style='text-align:left;padding-left:5px;'>" + FirstCell + "</td>");
                //str.Append("<td Style='text-align:left;padding-left:5px;'>" + BrandCell + "</td>");
                //str.Append("<td Style='text-align:left;padding-left:5px;'>SET</td>");
                //for (int i = 3; i < table.Columns.Count; i++)
                //{
                //    str.Append("<td Style='text-align:right;padding-right:5px;'> <a href=\"javascript:void(0);\" id='ah-" + RowCnt + "-" + (i + 1) + "'>0</a></td>");
                //}
                //str.Append("</tr>");
            }

            str.Append("</tbody><tfoot><tr>");
            for (int i = 0; i < table.Columns.Count; i++)
            {
                if (i < 3)
                {
                    str.Append("<th>");

                    str.Append("</th>");
                }
                else
                {
                    str.Append("<th style='text-align:right;'>");
                    str.Append("<B>");
                    str.Append("</B>");
                    str.Append("</th>");
                }
            }
            str.Append("</tr></tfoot>");
            str.Append("</table>");

            return str.ToString();
        }


        public string ExcelData_Shipped(DataTable table, string FDate, string TDate, int project, string Premises, string Buyer, string PDMerchant,
              string ProdMerchant, string ReportType, string Segment, string ExcelType, string BuyerID, string ChkQC_Qty, string Season
              , string DelDateType, string Status, string SampleMerchantName, string ProdMerchandiserName, string WithData,string TBD)
        {
            StringBuilder str = new StringBuilder();
            str.Append("<table id='personDataTable' border='1' bgColor='#ffffff' " +
              "borderColor='#000000' cellSpacing='0' cellPadding='0' " +
              "style='font-size:10.0pt; font-family:Calibri; background:white;width:100%;color: black;' class='table table-bordered' > ");

            str.Append("<thead><tr>");// style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border-top: solid 2px #000000' >");

            string Company = " RICHA GROUP";

            if (Premises != "" && Premises != "-Select-")
            {
                string str_qur = " Select COMPANY from company where id in (Select companyid  from PREMISES where N_CompCode in (Select item from dbo.split('" + Premises + "',',')) or PREMISES  in (Select item from dbo.split('" + Premises + "',','))  or Compcode  in (Select item from dbo.split('" + Premises + "',',')) ) ";
                Company = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str_qur).ToString();
            }

            string OrderType = "";
            if (project == 0)
                OrderType = "Unshipped";
            if (project == 2)
                OrderType = "Unshipped(Including Project)";
            if (project == 1)
                OrderType = "Shipped";

            if (DelDateType == "0")
                OrderType = "Shipped";

            if (Status == "0")
                OrderType = "Unshipped";
            if (Status == "1")
                OrderType = "Shipped";
            if (Status == "2")
                OrderType = "Unshipped (Including Project)";
            if (Status == "7")
                OrderType = "Projected";
            if (Status == "9")
                OrderType = "Cancelled";
            if (Status == "10")
                OrderType = "Hold";

            str.Append("<th style='font-size:24px;text-align:center;' colspan=" + table.Columns.Count + " >" + Company + "  <br/>  <span style='font-size:10px;float:center;'> " + ReportType + " Wise " + OrderType + " Summary Report " + FDate + " To " + TDate + " </span> </th></tr>");

            str.Append("<tr>");

            var BuyingHouse = 0;
            if (ReportType == "BuyingHouse Buyer")
                BuyingHouse = 1;

            if (ReportType == "BuyerWashProcess")
                BuyingHouse = 2;

            if (ReportType == "BuyerSegment")
                BuyingHouse = 3;

            if (ReportType == "BuyerActualSegment")
                BuyingHouse = 4;

            if (ReportType == "PremisesWashProcess")
                BuyingHouse = 5;

            //if (ReportType ==)
            // ReportType = "BuyerBrand";

            int HeadCnt = 1;
            if (ReportType == "BuyerBrand")
                HeadCnt = 2;

            for (int i = 0; i < HeadCnt + 1; i++)
            {
                if (i < HeadCnt)
                {
                    var Fillter = "";
                    if (i == 0)
                    {
                        if (Premises != "" && Premises != "0")
                            Fillter = Premises;
                        if (Buyer != "" && Buyer != "0")
                            Fillter = Buyer;
                        if (SampleMerchantName != "" && SampleMerchantName != "0")
                            Fillter = SampleMerchantName;
                        if (ProdMerchandiserName != "" && ProdMerchandiserName != "0")
                            Fillter = ProdMerchandiserName;
                        str.Append("<th Style='text-align:left;'>" + Fillter + "</th>");
                    }
                    else
                    {

                        //str.Append("<th Style='text-align:left;padding-left:5px;max-width: 150px;'>");
                        str.Append("<th>");
                        str.Append("<B>");
                        str.Append(table.Columns[i].ColumnName);
                        str.Append("</B>");
                        str.Append("</th>");
                    }
                }
                else
                {
                    //                    str.Append("<th Style='text-align:right;padding-right:5px;min-width: 58px;'>");
                    str.Append("<th Style='text-align: Left;padding-left:5px;'><b>Month</b></th>");
                    str.Append("<th Style='text-align: Left;padding-left:5px;'><b>Type</b></th>");
                    str.Append("<th Style='text-align: Left;padding-left:5px;'><b>Currency</b></th>");
                    str.Append("<th Style='text-align: right;padding-right:5px;'><b>Shipped Qty</b></th>");
                    str.Append("<th Style='text-align: right;padding-right:5px;'><b>Tot. Value (FC)</b></th>");
                    str.Append("<th Style='text-align: right;padding-right:5px;'><b>Tot. Value (INR)</b></th>");

                }
            }




            str.Append("</tr></thead><tbody>");

            string FirstCell = "", BrandCell = "", rowspan = "rowspan=2";
            int GCount = 0; int RowCnt = 0;
            foreach (DataRow row in table.Rows)
            {
                str.Append("<tr>");

                if (FirstCell != row[0].ToString() || BrandCell != row[1].ToString())
                {
                    FirstCell = row[0].ToString();
                    if (ReportType == "BuyerBrand")
                        BrandCell = row[1].ToString();

                    if (ReportType == "Premises" || ReportType == "Premises")
                        Premises = FirstCell;
                    else if (ReportType == "Buyer")
                        Buyer = FirstCell;
                    else if (ReportType == "PD Merchant")
                        PDMerchant = FirstCell;
                    else if (ReportType == "Prod Merchant")
                        ProdMerchant = FirstCell;


                    rowspan = "rowspan=2";
                    rowspan = "";
                    GCount = 0;
                }

                RowCnt++;
                GCount++;
                string Type = "";
                for (int i = 0; i < table.Columns.Count; i++)
                {

                    if (i == 0)
                    {
                        // if (rowspan != "")
                        str.Append("<td Style='text-align:left;padding-left:5px;' " + rowspan + ">");
                    }
                    else if (i < HeadCnt + 3 && i != 0)
                    {
                        str.Append("<td Style='text-align:left;padding-left:5px;' >");
                    }
                    else
                        str.Append("<td Style='text-align:right;padding-right:5px;'>");

                    //if (i != 0 || rowspan != "")
                    //{


                    if ((i > 4 && ReportType == "BuyerBrand" || (i > 3 && ReportType != "BuyerBrand")) && i < table.Columns.Count)
                    {
                        string td_Data = "", FDat = "", TDat = "";

                        FDat = FDate;
                        TDat = TDate;
                        //    if (int.Parse(ExcelType) >= 3)
                        //    {
                        //        if (table.Columns[i].ColumnName.Split('*').Length > 1)
                        //        {
                        //            FDat = table.Columns[i].ColumnName.Split('*')[0];
                        //            TDat = table.Columns[i].ColumnName.Split('*')[1];
                        //        }
                        //    }
                        //    else
                        //    {
                        //        if (i == table.Columns.Count - 2)
                        //        {
                        //            FDat = "1-" + table.Columns[i].ColumnName.Trim();
                        //            TDat = TDate;
                        //        }
                        //        else if (i == table.Columns.Count - 1)
                        //        {
                        //            if (ReportType == "BuyerBrand")
                        //                FDat = FDate;
                        //            else
                        //                FDat = row[1].ToString().Split('*')[1];
                        //            TDat = TDate;
                        //        }
                        //        else
                        //        {
                        //            int monthindex = Convert.ToDateTime("15-" + table.Columns[i].ColumnName.Trim()).Month;
                        //            int totalDays = System.DateTime.DaysInMonth(Convert.ToInt32(table.Columns[i].ColumnName.Trim().Substring(4)), monthindex);

                        //            if (i == 3)
                        //                FDat = FDate;
                        //            else
                        //                FDat = "1-" + table.Columns[i].ColumnName.Trim();
                        //            TDat = totalDays + "-" + table.Columns[i].ColumnName.Trim();
                        //        }
                        //    }

                        Buyer = Buyer.Replace("&", "~");

                        if (table.Columns[i].ColumnName.Trim() == "Total")
                        {
                            FDat = FDate;
                            TDat = TDate;
                        }

                        td_Data = " <a href=\"javascript:void(0);\" id='ah-" + RowCnt + "-" + (i + 1) + "' onClick=\"javascript:window.open('../../../ShippedOrders/Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate="
                              + FDat + "&TDate=" + TDat + "&IsProjected=" + project + "&Season=" + Season + "&DelDateType=" + DelDateType;

                        if (Premises.Trim() != "")
                            td_Data += "&CompCode=" + Premises.Trim();

                        if (BuyingHouse == 1)
                            td_Data += "&Buyer=" + BrandCell.Replace("&", "~") + "&Brand=";
                        else if (BuyingHouse == 2)
                            td_Data += "&Buyer=" + FirstCell.Replace("&", "~") + "&Brand=&WashProcess=" + BrandCell.Replace("&", "~").Replace("+", "@");
                        else if (BuyingHouse == 3 || BuyingHouse == 4)
                            td_Data += "&Buyer=" + FirstCell.Replace("&", "~") + "&Brand=&Segment=" + BrandCell.Replace("&", "~");
                        else if (BuyingHouse == 5)
                            td_Data += "&CompCode=" + FirstCell.Replace("&", "~") + "&Brand=&WashProcess=" + BrandCell.Replace("&", "~");
                        else
                            td_Data += "&Buyer=" + FirstCell.Replace("&", "~") + "&Brand=" + BrandCell.Replace("&", "~");



                        //if (Buyer != "")
                        if (PDMerchant != "")
                            td_Data += "&Merchant=" + PDMerchant;

                        if (ProdMerchant != "")
                            td_Data += "&ProdMerchant=" + ProdMerchant;

                        if (BuyingHouse == 4)
                            td_Data += "&ReportType=BuyerActualSegment";
                        else if (BuyingHouse == 2)
                            td_Data += "&ReportType=WashProcess";
                        else if (BuyingHouse == 5)
                            td_Data += "&ReportType=PremisesWashProcess";
                        else if (project != 0 && project != 2)
                            td_Data += "&ReportType=" + ReportType;

                        if (BuyingHouse != 3)
                            td_Data += "&Segment=" + Segment;

                        td_Data += "&Type=" + row["Type"].ToString() + "&BuyerID=" + BuyerID + "&QcQty=" + ChkQC_Qty + "&Status=" + Status + "&WithValue=" + WithData + "&TBD=" + TBD;
                        td_Data += "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >"
                            + String.Format("{0:n0}", row[i].ToString()) + "</a> ";


                        str.Append(td_Data);
                    }
                    else
                    {
                        str.Append(row[i].ToString().Split('*')[0]);
                        Type = row[i].ToString().Split('*')[0];
                    }

                    str.Append("</td>");

                    //}
                }
                rowspan = "";
                str.Append("</tr>");
            }



            str.Append("</tbody><tfoot><tr>");
            for (int i = 0; i < table.Columns.Count; i++)
            {
                if (i < 3)
                {
                    str.Append("<th>");

                    str.Append("</th>");
                }
                else
                {
                    str.Append("<th style='text-align:right;'>");
                    str.Append("<B>");
                    str.Append("</B>");
                    str.Append("</th>");
                }
            }
            str.Append("</tr></tfoot>");
            str.Append("</table>");

            return str.ToString();
        }


        [HttpGet]
        public string BindSalesComparison(string CompModal)
        {
            System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
            var result = js.Deserialize<List<DashBoard>>(CompModal);


            string FDate1 = result[0].FDate1, TDate1 = result[0].TDate1, Bar1 = result[0].Bar1, Bar2 = result[0].Bar2
             , compcode = result[0].CompCode, State = result[0].State, FDate2 = result[0].FDate2, TDate2 = result[0].TDate2, LoginName = result[0].LoginName;
            int project = result[0].project;

            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            List<CData> details = new List<CData>();
            List<TBL> TBLdetail = new List<TBL>();
            TBL StKey = new TBL();


            string str = " sp_CompareOrderQtyGraph  '" + FDate1 + "','" + TDate1 + "','" + FDate2 + "','" + TDate2 + "'," + State + ",'" + compcode.Trim() + "'";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            dt = ds.Tables[0];

            if (State == "2")
                return BindSalesGraphDetail(dt, Bar1, Bar2, FDate1, TDate1, FDate2, TDate2, project, LoginName);

            int CountColumn = Convert.ToInt32(dt.Compute("Count(" + Bar1 + ")", ""));
            int MaxHeigth = 200;
            float MaxValue = Convert.ToSingle(dt.Compute("MAX(" + Bar1 + ")", ""));
            string CurrValue = "";
            float DivPer = 29 * 100 / MaxValue;
            float DivHeight = 200 * DivPer / 100;
            float DivMargin = 300 - DivHeight;

            StringBuilder str1 = new StringBuilder();
            StringBuilder _trBottom = new StringBuilder();

            _trBottom.Append("<tr>");

            string header = "", URL = "";

            str1.Append("<table style='border:1px solid; height:" + MaxHeigth + "px' >");

            //str1.Append(" <tr><td Colspan=" + CountColumn + " style='text-align:center'> <b>" + header + "</b> <td></tr> ");
            str1.Append(" <tr> ");
            for (int i = 0; i < dt.Rows.Count; i++)
            {

                str1.Append(" <td style='border-bottom:1px solid grey;width:100px'>");

                CurrValue = dt.Rows[i][Bar1].ToString();
                Calculate(MaxValue, CurrValue, out DivHeight, out DivMargin, 150, 200);
                str1.Append(" <div id='lblBar_A" + i + "'  onClick='FirstGraphClick(\"" + dt.Rows[i][0].ToString().Trim()
                        + "\",\"\",\"\",\"\",\"OrderQty\",\"" + FDate1 + "\",\"" + TDate1
                        + "\",2)'   class='DashDiv' style='background:#FF9933;Float:Left;margin-top:" + DivMargin
                    + "px;width:10px;height:" + DivHeight + "px'>");
                str1.Append(" <label class='TopHeader rotate' style='margin-left: -12px;'>" + CurrValue + "</label> ");
                str1.Append(" </div>");

                if (Bar2 != "")
                {
                    CurrValue = dt.Rows[i][Bar2].ToString();
                    Calculate(MaxValue, CurrValue, out DivHeight, out DivMargin, 150, 200);
                    string Color = "";
                    if (float.Parse(CurrValue) < 0)
                        Color = "#AA4644";
                    else
                        Color = "Green";
                    str1.Append(" <div id='lblBar_B1' onClick='FirstGraphClick(\"" + dt.Rows[i][0].ToString().Trim()
                        + "\",\"\",\"\",\"\",\"OrderQty\",\"" + FDate2 + "\",\"" + TDate2
                        + "\",2)'class='DashDiv' style='background:" + Color + ";Float:Left;margin-top:" + DivMargin + "px;width:10px;height:" + DivHeight + "px'>");
                    str1.Append(" <label class='TopHeader rotate' style='Color:" + Color + "'>" + CurrValue + "</label>");
                    str1.Append(" </div>");
                }
                str += " </td> ";
                str1.Append(" </td>");

                _trBottom.Append("<td style='height:30px'>");

                string Q_str = dt.Rows[i][0].ToString();

                float Val_Per = 0;
                if (Bar2 != "")
                {
                    float val1 = Convert.ToSingle(dt.Rows[i][Bar1].ToString());
                    float val2 = Convert.ToSingle(dt.Rows[i][Bar2].ToString());
                    Val_Per = val2 * 100 / val1;
                    _trBottom.Append(" <label class='BottomHeader'>  " + Q_str + " </label>");
                }
                else
                    _trBottom.Append(" <label class='BottomHeader'>  " + Q_str + " </label>");
                _trBottom.Append(" </td>");
            }

            str1.Append("  </tr> ");
            _trBottom.Append(" </tr>");

            str1.Append(_trBottom.ToString());

            str1.Append("  <tr> <td colspan=" + dt.Rows.Count + "> ");
            str1.Append("  <div> ");
            CurrValue = ds.Tables[1].Rows[0][Bar1].ToString();
            MaxValue = float.Parse(ds.Tables[1].Rows[0][Bar1].ToString());
            if (Bar2 != "")
            {

                if (float.Parse(ds.Tables[1].Rows[0][Bar2].ToString()) > float.Parse(CurrValue))
                    MaxValue = float.Parse(ds.Tables[1].Rows[0][Bar2].ToString());
            }

            Calculate(MaxValue, CurrValue, out DivHeight, out DivMargin, 300, 100);
            str1.Append(" <label class='TopHeaderDetail' >" + CurrValue + "</label> ");
            str1.Append(" <div id='lblBar'  class='DashDivDetail'   style='background:#FF9933;Float:Left;width:" + DivHeight + "px;height:10px'>");
            str1.Append(" </div>");
            str1.Append("  </div> ");// <br/>

            str1.Append("  <div> ");
            if (Bar2 != "")
            {
                CurrValue = ds.Tables[1].Rows[0][Bar2].ToString();
                string Color = "";
                if (float.Parse(CurrValue) < 0)
                    Color = "#AA4644";
                else
                    Color = "Green";
                Calculate(MaxValue, CurrValue, out DivHeight, out DivMargin, 300, 100);
                str1.Append(" <label class='TopHeaderDetail' >" + CurrValue + "</label> ");
                str1.Append(" <div id='lblBar'  class='DashDivDetail'   style='background:" + Color + ";Float:Left;width:" + DivHeight + "px;height:10px'>");
                str1.Append(" </div>");
            }
            str1.Append("  </div> ");

            if (Bar2 == "Cost2")
                CurrValue = ds.Tables[1].Rows[0]["UnShippedValue2"].ToString();
            else
                CurrValue = ds.Tables[1].Rows[0]["UnShippedQty2"].ToString();

            if (CurrValue.ToString() != "0")
            {
                str1.Append("  <div> ");
                if (Bar2 != "")
                {
                    string Color = "";
                    Color = "Yellow";
                    Calculate(MaxValue, CurrValue, out DivHeight, out DivMargin, 300, 100);
                    str1.Append(" <label class='TopHeaderDetail' >" + CurrValue + " (Projected)</label> ");//
                    str1.Append(" <div id='lblBar'  class='DashDivDetail'   style='background:" + Color + ";Float:Left;width:" + DivHeight + "px;height:10px'>");
                    str1.Append(" </div>");
                }
                str1.Append("  </div> ");
            }

            str1.Append(" </td> </tr> ");
            StKey.table1 = str1.ToString() + " </table>";

            return str1.ToString() + " </table>";
        }

        [HttpGet]
        //public string BindDetailReport(string IsProjected, string ProdMerchant, string Buyer, string Style, string Brand, string Merchant, string CompCode,
        //    string Segment, string Type, string BuyerID, string ReportType, string FDate, string TDate)
        public string BindDetailReportExport(DataSet ds, string FromDate, string ToDate, string DataGroupBy)
        {

            StringBuilder str = new StringBuilder();
            //string str = "";
            str.Append(@"<style> .textmode { mso-number-format:\@; } </style>");
            str.Append("<table  id='personDataTable' border='1' bgColor='#ffffff' " +
              "borderColor='#000000' cellSpacing='0' cellPadding='4' " +
              "style='font-size:10.0pt; font-family:Calibri; background:white;width:100%'> ");
            str.Append("<thead><tr>");
            str.Append("<th Style='text-align:left;'><b>Buyer</b></th>");
            str.Append("<th Style='text-align:left;'><b>Style#</b></th>");
            str.Append("<th Style='text-align:left;'><b>Key#</b></th>");
            str.Append("<th Style='text-align:left;'><b>PO Number</b></th>");
            str.Append("<th Style='text-align:right;'><b>UnShipped Qty</b></th>");
            str.Append("<th Style='text-align:left;'><b>Description</b></th>");
            str.Append("<th Style='text-align:left;'><b>Wash Process</b></th>");
            //str.Append("<th Style='text-align:right;'><b>FOB</b></th>");

            //  str.Append("<th Style='text-align:left;'><b>Currency</b></th>");
            str.Append("<th Style='text-align:right;'><b>PCD</b></th>");
            str.Append("<th Style='text-align:left;'><b>Ex-Factory</b></th>");
            str.Append("<th Style='text-align:left;'><b>Ex-Country</b></th>");
            str.Append("<th Style='text-align:left;'><b>Mode</b></th>");
            str.Append("<th Style='text-align:left;'><b>Country</b></th>");
            //  str.Append("<th Style='text-align:left;'><b>Store</b></th>");
            str.Append("<th Style='text-align:left;'><b>Prod. Premises</b></th>");
            str.Append("<th Style='text-align:left;'><b>Status</b></th>");
            //str.Append("<th Style='text-align:left;background-color:yellow'><b>Status New</b></th>");
            //str.Append("<th Style='text-align:left;background-color:yellow'><b>Ex-Factory New</b></th>");
            //str.Append("<th Style='text-align:left;background-color:yellow'><b>Ex-Country New</b></th>");
            //str.Append("<th Style='text-align:left;background-color:yellow'><b>Qty New</b></th>");
            //str.Append("<th Style='text-align:left;background-color:yellow'><b>Mode New</b></th>");
            //str.Append("<th Style='text-align:left;background-color:yellow'><b>Prod. Premises New</b></th>");
            //str.Append("<th Style='text-align:left;background-color:yellow'><b>Remarks</b></th>");
            str.Append("<th Style='text-align:left;'><b>Fabric</b></th>");
            str.Append("<th Style='text-align:left;'><b>Print</b></th>");
            str.Append("<th Style='text-align:left;'><b>Colour</b></th>");
            // str.Append("<th Style='text-align:left;'><b>Quality</b></th>");
            str.Append("<th Style='text-align:left;'><b>Season</b></th>");
            str.Append("<th Style='text-align:left;'><b>Segment</b></th>");
            str.Append("</tr></thead><tbody>");
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                str.Append("<tr>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["NAME"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["StyleNo"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Key_Number"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'  class='textmode' >" + row["PoNumber"].ToString() + "</td>");
                str.Append("<td Style='text-align:right;padding-right:5px;'>" + row["UnshipQUANTITY"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Description"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["WashName"].ToString() + "</td>");
                //str.Append("<td Style='text-align:right;padding-right:5px;'>" + row["EDP_Wise_Rate"].ToString() + "</td>");
                //  str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Currency_Type"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["PCD"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["FIRST_DELIVERY_DATE"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["SECOND_DELIVERY_DATE"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["First_mode"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Country"].ToString() + "</td>");
                //  str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Store"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Premises"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Status"].ToString() + "</td>");
                //str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
                //str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
                //str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
                //str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
                //str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
                //str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'></td>");
                //str.Append("<td Style='text-align:left;padding-left:5px;background-color:yellow'>" + row["Remarks1"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Fabric"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Print"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Colour"].ToString() + "</td>");
                //str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Quality"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Season"].ToString() + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + row["Segments"].ToString() + "</td>");
                str.Append("</tr>");
            }
            str.Append("</tbody></table>");

            //try
            //{

            //    DataTable dt = ds.Tables[0];

            //    int CountGroup = 0;
            //    int BuyerGroup = 0;
            //    int PoNOGroup = 0;
            //    int PrintColourGroup = 0;
            //    int PurchaseTypeGroup = 0;

            //    if (DataGroupBy.Contains("Alias") || DataGroupBy.Contains("Name"))
            //    {
            //        CountGroup += 1;
            //        BuyerGroup = 1;
            //    }
            //    if (DataGroupBy.Contains("Ponumber"))
            //    {
            //        CountGroup += 1;
            //        PoNOGroup = 1;
            //    }
            //    if (DataGroupBy.Contains("PrintColour"))
            //    {
            //        CountGroup += 1;
            //        PrintColourGroup = 1;
            //    }
            //    if (DataGroupBy.Contains("PurchaseType"))
            //    {
            //        //CountGroup += 1;
            //        PurchaseTypeGroup = 1;
            //    }

            //    str.Append(" <table id='personDataTable' width='100%' border='1' cellspacing='0' class='table table-bordered' cellpadding='3' bordercolor='#7e7e7e'");
            //    str.Append(" style='font: normal 11px Arial, Helvetica, sans-serif;color: black;' >");
            //    str.Append("<thead>");

            //    if (dt.Rows.Count > 0)
            //    {
            //        str.Append("  <tr style='height:30px;'>");

            //        int newrowspan = 12 + CountGroup;

            //        str.Append(" <th valign='top' style='font-weight: bold;text-align:left' colspan=" + newrowspan + ">");
            //        //str.Append("" + dt.Rows[0]["company"] + "  " + dt.Rows[0]["Premises"] + " </th>");
            //        str.Append("" + dt.Rows[0]["company"] + " </th>");

            //        if (PurchaseTypeGroup == 1)
            //        {
            //            str.Append("<th valign='top' style='font-weight: bold;text-align:left;border-left:none' colspan='5'>");
            //            str.Append(" " + FromDate + " To " + ToDate + " </th>");
            //        }
            //        else
            //        {
            //            str.Append(" <th valign='top' style='font-weight: bold;text-align:left;border-left:none' colspan='4'>");
            //            str.Append(" " + FromDate + " To " + ToDate + " </th>");
            //            str.Append(" </tr>");
            //        }
            //    }

            //    str.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");
            //    str.Append(" <th valign='top' style='font-weight: bold;text-align:right'>S.No.</th>");
            //    str.Append("<th valign='top' style='font-weight: bold;text-align:left'>Merchant Name</th>");
            //    str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Premises</th>");
            //    if (BuyerGroup == 1)
            //        str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Buyer</th>");

            //    str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Style No</th>");
            //    str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Brand</th>");
            //    str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Season</th>");
            //    str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Wash Process</th>");
            //    str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Garment Description</th>");
            //    if (PoNOGroup == 1)
            //        str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>PO#</th>");
            //    if (PrintColourGroup == 1)
            //        str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Print / Colour</th>");

            //    str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Fabric</th>");
            //    str.Append(" <th  valign='top' style='font-weight: bold;text-align:right'>Quantity</th>");
            //    str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Unit</th>");
            //    str.Append("<th valign='top' style='font-weight: bold;text-align:right'> Currency</th>");
            //   // str.Append(" <th  valign='top' style='font-weight: bold;text-align:right;width:60px'>Value</th>");
            //    str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>PCD Date</th>");
            //    str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Ex-Factory Date</th>");
            //    str.Append("<th valign='top' style='font-weight: bold;text-align:left'>Delivery Date</th>");
            //    str.Append("<th valign='top' style='font-weight: bold;text-align:left'>Mode</th>");
            //    if (PurchaseTypeGroup == 1)
            //        str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Fabric Type</th>");
            //    str.Append(" </tr></thead> <tbody>");

            //    string GroupName = "", MerchantName = "";
            //    int rcnt = 1;// PREMISES = 0;
            //    int SrnoCnt = 0;
            //    if (dt.Rows.Count > 0)
            //    {
            //        DataTable dt_uniqe = new DataTable();
            //        dt_uniqe = dt.DefaultView.ToTable(true, "GroupName", "Merchant");

            //        double TotalValue = 0, GrandTotalValue = 0;
            //        for (int j = 0; j < dt_uniqe.Rows.Count; j++)
            //        {
            //            DataView dv = new DataView(dt);
            //            dv.RowFilter = "Merchant='" + dt_uniqe.Rows[j]["Merchant"].ToString() + "' and GroupName='" + dt_uniqe.Rows[j]["GroupName"].ToString() + "'  ";
            //            DataTable dt_filtered = dv.ToTable();


            //            for (int i = 0; i < dt_filtered.Rows.Count; i++)
            //            {

            //                if (rcnt == 1)
            //                {
            //                    GroupName = dt_filtered.Rows[i]["GroupName"].ToString();
            //                    rcnt++;
            //                }

            //                //if (GroupName != dt_filtered.Rows[i]["GroupName"].ToString())
            //                //{
            //                //    int CountRow = 9 + CountGroup;

            //                //    str.Append("<tr >");
            //                //    str.Append("<td align='right' valign='top' colspan=" + CountRow + " style='font-weight: bold'>Total</td>");
            //                //    str.Append("<td align='right' valign='top'    style='font-weight: bold'>");
            //                //    str.Append("" + dt.Compute("SUM(FIRST_QUANTITY)", "GroupName ='" + GroupName + "'  and Merchant = '" + MerchantName + "'  ").ToString() + "</td>");

            //                //    if (BuyerGroup == 1)
            //                //    {
            //                //        str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
            //                //        str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");
            //                //    }
            //                //    else
            //                //        str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");

            //                //    if (PoNOGroup == 1)
            //                //    {
            //                //        str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
            //                //        str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");
            //                //    }
            //                //    else
            //                //        str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");


            //                //    str.Append("<td align='right' valign='top' style='font-weight: bold'>" + TotalValue + "</td>");

            //                //    if (PurchaseTypeGroup == 1)
            //                //    {
            //                //        str.Append("<td align='right' valign='top' colspan='4'  style='font-weight: bold'></td>");
            //                //        str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
            //                //    }
            //                //    else
            //                //    {
            //                //        str.Append("<td align='right' valign='top' colspan='3'  style='font-weight: bold'></td>");
            //                //    }

            //                //    if (PrintColourGroup == 1)
            //                //    {

            //                //        str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //                //    }
            //                //    else
            //                //    {
            //                //        str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //                //    }
            //                //    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //                //    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //                //    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //                //    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //                //    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //                //    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //                //    str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
            //                //    str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
            //                //    str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
            //                //    str.Append(" </tr>");



            //                //    TotalValue = 0;

            //                //}

            //                GroupName = dt_filtered.Rows[i]["GroupName"].ToString();
            //                MerchantName = dt_uniqe.Rows[j]["Merchant"].ToString();
            //                string style = "";
            //                //if (dt_filtered.Rows[i]["Projected"].ToString() == "1")
            //                //{
            //                //    style = " Style='background-color: #0ff3;' ";
            //                //}

            //                str.Append("<tr " + style + ">");
            //                //   str += "<td align='center' valign='top'>" + (i + 1).ToString() + " </td>";

            //                str.Append("<td align='center' valign='top' Style='Font-weight:bold;vertical-align:top'>" + ++SrnoCnt + " </td>");
            //                str.Append("<td align='left' valign='top' Style='Font-weight:bold;vertical-align:top' >");
            //                str.Append("" + dt_filtered.Rows[i]["Merchant"].ToString() + " </td>");

            //                //if (i == 0)
            //                //{
            //                //    int RowSpan = dt_filtered.Rows.Count;

            //                //    if (dt_filtered.Rows.Count <= 1)
            //                //    {
            //                //        str.Append("<td align='center' valign='top' Style='Font-weight:bold;vertical-align:top'>" + (j + 1).ToString() + " </td>");
            //                //        str.Append("<td align='left' valign='top' Style='Font-weight:bold;vertical-align:top' >");
            //                //        str.Append("" + dt_filtered.Rows[i]["Merchant"].ToString() + " </td>");
            //                //    }
            //                //    else
            //                //    {
            //                //        str.Append("<td align='center' Style='Font-weight:bold;vertical-align:top' Rowspan=" + RowSpan + ">" + (j + 1).ToString() + " </td>");
            //                //        str.Append("<td align='left' Style='Font-weight:bold;vertical-align:top' Rowspan=" + RowSpan + ">");
            //                //        str.Append("" + dt_filtered.Rows[i]["Merchant"].ToString() + " </td>");


            //                //    }
            //                //}
            //                //else
            //                //{
            //                //    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //                //    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //                //}

            //                str.Append("<td align='left' Style='Font-weight:bold;vertical-align:top'>" + dt_filtered.Rows[i]["PREMISES"].ToString() + " </td>");

            //                //if (i == 0)
            //                //{

            //                //    DataView dv2 = new DataView(dt_filtered);
            //                //    dv2.RowFilter = "PREMISES='" + dt_filtered.Rows[i]["PREMISES"].ToString() + "' ";
            //                //    DataTable dt_filtered2 = dv2.ToTable();

            //                //    //if (dv2.Count <= 1)
            //                //    //    str.Append("<td align='left' Style='Font-weight:bold;vertical-align:top'>" + dt_filtered.Rows[i]["PREMISES"].ToString() + " </td>");
            //                //    //else
            //                //    //    str.Append("<td align='left' Style='Font-weight:bold;vertical-align:top' Rowspan='" + dv2.Count + "'>");
            //                //    //str.Append("" + dt_filtered.Rows[i]["PREMISES"].ToString() + " </td>");
            //                //}
            //                //else
            //                //{
            //                //    if (dt_filtered.Rows[i - 1]["PREMISES"].ToString() != dt_filtered.Rows[i]["PREMISES"].ToString()
            //                //       )
            //                //    {

            //                //        DataView dv2 = new DataView(dt_filtered);
            //                //        dv2.RowFilter = "PREMISES='" + dt_filtered.Rows[i]["PREMISES"].ToString() + "' ";
            //                //        DataTable dt_filtered2 = dv2.ToTable();
            //                //        int PreRowspan = dv2.Count;

            //                //        if (PreRowspan <= 1)
            //                //            str.Append("<td align='left' Style='Font-weight:bold;vertical-align:top'>" + dt_filtered.Rows[i]["PREMISES"].ToString() + " </td>");
            //                //        else
            //                //        {
            //                //            str.Append("<td align='left' Style='Font-weight:bold;vertical-align:top' Rowspan='" + PreRowspan + "'>");
            //                //            str.Append("" + dt_filtered.Rows[i]["PREMISES"].ToString() + " </td>");
            //                //        }


            //                //    }
            //                //    else
            //                //    {
            //                //        str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //                //    }
            //                //}


            //                string link = "<a href=\"javascript:void(0);\" onClick=\"javascript:window.open('/ExportOrder/Report/OrderSummarySheet/OrderSummarySheet.aspx?Key_Number=" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "&FinId=1','_Blank','width=1200,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt_filtered.Rows[i]["STYLENO"].ToString() + "</a>";

            //                if (BuyerGroup == 1)
            //                    str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["NAME"].ToString() + " </td>");

            //                str.Append("<td align='left' valign='center' >" + link + " </td>");

            //                str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["brand"].ToString() + " </td>");
            //                str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["Season"].ToString() + " </td>");
            //                str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["WashName"].ToString() + " </td>");
            //                str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["DESCRIPTION"].ToString() + " </td>");
            //                str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["Fabric"].ToString() + " </td>");
            //                if (PoNOGroup == 1)
            //                    str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["POnumber"].ToString() + " </td>");
            //                if (PrintColourGroup == 1)
            //                    str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["PrintColour"].ToString() + " </td>");

            //                link = "<a href=\"javascript:void(0);\" onClick=\"javascript:window.open('/ExportOrder/Report/OrderSummarySheet/OrderSummarySheet.aspx?Key_Number="
            //                    + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "&StyleNO=" + dt_filtered.Rows[i]["STYLENO"].ToString() + "&Garment="
            //                    + dt_filtered.Rows[i]["DESCRIPTION"].ToString() + "&Currency=" + dt_filtered.Rows[i]["Currency_Type"].ToString() + "&Rate="
            //                    + dt_filtered.Rows[i]["ord_rate"].ToString() + "&Exfact=" + dt_filtered.Rows[i]["FIRST_DELIVERY_DATE"].ToString() + "&Delivery="
            //                    + dt_filtered.Rows[i]["SECOND_DELIVERY_DATE"].ToString() + "&Mode=" + dt_filtered.Rows[i]["FIRST_MODE"].ToString() + "','_Blank','width=1200,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt_filtered.Rows[i]["FIRST_QUANTITY"].ToString() + "</a>";



            //                str.Append("<td align='right' valign='top'>" + link + " </td>");
            //                str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["TYPE"].ToString() + " </td>");

            //                string Approx = (dt_filtered.Rows[i]["Approx"].ToString() == "1" ? "Approx" : "");

            //                str.Append("<td align='right' valign='top'>" + dt_filtered.Rows[i]["ord_rate"].ToString() + "<br/>");
            //                str.Append("" + dt_filtered.Rows[i]["Currency_Type"].ToString() + "<br/><span Style='font-size:xx-small;font-style: italic'> ");
            //                str.Append("" + Approx + "</span>  </td>");

            //                double Value = double.Parse(dt_filtered.Rows[i]["FIRST_QUANTITY"].ToString()) * double.Parse(dt_filtered.Rows[i]["ord_rate"].ToString());

            //                TotalValue += Value;
            //                GrandTotalValue += Value;

            //                //str.Append("<td align='right' valign='top'>" + Value + " </td>");
            //                str.Append("<td align='left' valign='top' style='min-width:65px;'>" + dt_filtered.Rows[i]["PCD"].ToString() + " </td>");
            //                str.Append("<td align='left' valign='top' style='min-width:65px;'>" + dt_filtered.Rows[i]["FIRST_DELIVERY_DATE"].ToString() + " </td>");
            //                str.Append("<td align='left' valign='top' style='min-width:65px;'>" + dt_filtered.Rows[i]["SECOND_DELIVERY_DATE"].ToString() + " </td>");
            //                str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["FIRST_MODE"].ToString() + " </td>");

            //                if (PurchaseTypeGroup == 1)
            //                    str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["PurchaseName"].ToString() + " </td>");

            //                str.Append(" </tr>");

            //            }

            //        }

            //        //str += "<tr >";

            //        int Countspn = 9 + CountGroup;



            //        str.Append("<tr >");
            //        str.Append("<td align='right' valign='top' colspan=" + Countspn + " style='font-weight: bold'>Total</td>");
            //        str.Append("<td align='right' valign='top'    style='font-weight: bold'>");
            //        str.Append("" + dt.Compute("SUM(FIRST_QUANTITY)", "GroupName ='" + GroupName + "'  and Merchant = '" + MerchantName + "'  ").ToString() + "</td>");

            //        if (BuyerGroup == 1)
            //        {
            //            str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
            //            str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");
            //        }
            //        else
            //            str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");

            //        if (PoNOGroup == 1)
            //        {
            //            str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
            //            str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");
            //        }
            //        else
            //            str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");


            //        str.Append("<td align='right' valign='top' style='font-weight: bold'>" + TotalValue + "</td>");

            //        if (PurchaseTypeGroup == 1)
            //        {
            //            str.Append("<td align='right' valign='top' colspan='4'  style='font-weight: bold'></td>");
            //            str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
            //        }
            //        else
            //        {
            //            str.Append("<td align='right' valign='top' colspan='3'  style='font-weight: bold'></td>");
            //        }

            //        if (PrintColourGroup == 1)
            //        {

            //            str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //        }
            //        else
            //        {
            //            str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //        }
            //        str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //        str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //        str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //        str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //        str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //        str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //        str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
            //        str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
            //        str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");

            //        str.Append(" </tr>");

            //        str.Append("<tr>");
            //        str.Append("<td align='right' valign='top' colspan=" + Countspn + " style='font-weight: bold'>Grand Total</td>");
            //        str.Append("<td align='right' valign='top'    style='font-weight: bold'>" + dt.Compute("SUM(FIRST_QUANTITY)", "").ToString() + "</td>");

            //        if (BuyerGroup == 1)
            //        {
            //            str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
            //            str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");
            //        }
            //        else
            //            str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");

            //        if (PoNOGroup == 1)
            //        {
            //            str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
            //            str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");
            //        }
            //        else
            //            str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");


            //        str.Append("<td align='right' valign='top' style='font-weight: bold'>" + GrandTotalValue + "</td>");

            //        if (PurchaseTypeGroup == 1)
            //        {
            //            str.Append("<td align='right' valign='top' colspan='4'  style='font-weight: bold'></td>");
            //            str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
            //        }
            //        else
            //        {
            //            str.Append("<td align='right' valign='top' colspan='3'  style='font-weight: bold'></td>");
            //        }

            //        if (PrintColourGroup == 1)
            //        {
            //            str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //        }
            //        else
            //        {
            //            str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //        }
            //        str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //        str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //        str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //        str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //        str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //        str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
            //        str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
            //        str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
            //        str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
            //        str.Append("</tr>");
            //    }
            //    else
            //    {
            //        str.Append("<tr>");
            //        str.Append("<td align='left' valign='top' colspan='17'  style='font-weight: bold'>No Records Found. </td>");
            //        str.Append("</tr>");
            //    }
            //}
            //catch
            //{ }
            //str.Append("</tbody></table>");
            return str.ToString();
        }



        [HttpGet]
        //public string BindDetailReport(string IsProjected, string ProdMerchant, string Buyer, string Style, string Brand, string Merchant, string CompCode,
        //    string Segment, string Type, string BuyerID, string ReportType, string FDate, string TDate)
        public string BindDetailReport(DataSet ds, string FromDate, string ToDate, string DataGroupBy, string Status)
        {

            StringBuilder str = new StringBuilder();
            //string str = "";
            int BackCnt = 0;
            try
            {

                DataTable dt = ds.Tables[0];

                int CountGroup = 0;
                int BuyerGroup = 0;
                int PoNOGroup = 0;
                int PrintColourGroup = 0;
                int PurchaseTypeGroup = 0;

                if (DataGroupBy.Contains("Alias") || DataGroupBy.Contains("Name"))
                {
                    CountGroup += 1;
                    BuyerGroup = 1;
                }
                if (DataGroupBy.Contains("Ponumber"))
                {
                    CountGroup += 1;
                    PoNOGroup = 1;
                }
                if (DataGroupBy.Contains("PrintColour"))
                {
                    CountGroup += 1;
                    PrintColourGroup = 1;
                }
                if (DataGroupBy.Contains("PurchaseType"))
                {
                    //CountGroup += 1;
                    PurchaseTypeGroup = 1;
                }

                str.Append(" <table id='personDataTable' width='100%' border='1' cellspacing='0' class='table table-bordered' cellpadding='3' bordercolor='#7e7e7e'");
                str.Append(" style='font: normal 11px Arial, Helvetica, sans-serif;color: black;' >");
                str.Append("<thead>");

                if (dt.Rows.Count > 0)
                {
                    str.Append("  <tr style='height:30px;'>");

                    int newrowspan = 12 + CountGroup;

                    str.Append(" <th valign='top' style='font-weight: bold;text-align:left' colspan=" + newrowspan + ">");
                    //str.Append("" + dt.Rows[0]["company"] + "  " + dt.Rows[0]["Premises"] + " </th>");
                    str.Append("" + dt.Rows[0]["company"] + " </th>");

                    if (PurchaseTypeGroup == 1)
                    {
                        str.Append("<th valign='top' style='font-weight: bold;text-align:left;border-left:none' colspan='5'>");
                        str.Append(" " + FromDate + " To " + ToDate + " </th>");
                    }
                    else
                    {
                        if (Status == "1")
                            str.Append(" <th valign='top' style='font-weight: bold;text-align:left;border-left:none' colspan='8'>");
                        else
                            str.Append(" <th valign='top' style='font-weight: bold;text-align:left;border-left:none' colspan='7'>");
                        str.Append(" " + FromDate + " To " + ToDate + " </th>");
                        str.Append(" </tr>");
                    }
                }

                str.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");
                str.Append(" <th valign='top' style='font-weight: bold;text-align:right'>S.No.</th>");
                str.Append("<th valign='top' style='font-weight: bold;text-align:left'>Merchant Name</th>");
                str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Premises</th>");
                if (BuyerGroup == 1)
                    str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Buyer</th>");

                str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Style No</th>");
                str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Key#</th>");
                str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Brand</th>");
                str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Division</th>");
                str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Season</th>");
                str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Wash Process</th>");
                str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Garment Description</th>");

                if (PrintColourGroup == 1)
                    str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Print / Colour</th>");

                str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Fabric</th>");

                if (PoNOGroup == 1)
                {
                    str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>PO#</th>");
                    str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Order Qty.</th>");
                }

                if (Status == "1")
                    str.Append(" <th  valign='top' style='font-weight: bold;text-align:right'>Shipped Qty.</th>");
                else
                    str.Append(" <th  valign='top' style='font-weight: bold;text-align:right'>Quantity</th>");

                str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Unit</th>");
                str.Append("<th valign='top' style='font-weight: bold;text-align:right'>Rate<br/>Currency</th>");
                str.Append(" <th  valign='top' style='font-weight: bold;text-align:right;width:60px'>Value</th>");
                str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Ex-Factory Date</th>");
                str.Append("<th valign='top' style='font-weight: bold;text-align:left'>Delivery Date</th>");
                if (Status == "1")
                    str.Append("<th valign='top' style='font-weight: bold;text-align:left'>Shipped Date</th>");
                str.Append("<th valign='top' style='font-weight: bold;text-align:left'>Mode</th>");
                str.Append("<th valign='top' style='font-weight: bold;text-align:left'>Country</th>");
                if (PurchaseTypeGroup == 1)
                    str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Fabric Type</th>");
                str.Append("<th Style='text-align:left;'><b>Segment</b></th>");
                str.Append("<th Style='text-align:left;'><b>Status</b></th>");
                str.Append(" </tr></thead> <tbody>");

                string GroupName = "", MerchantName = "";
                int rcnt = 1;// PREMISES = 0;

                if (dt.Rows.Count > 0)
                {
                    DataTable dt_uniqe = new DataTable();
                    dt_uniqe = dt.DefaultView.ToTable(true, "GroupName", "Merchant");

                    double TotalValue = 0, TotalOrderQty = 0, GrandOrderQty = 0, GrandTotalValue = 0;
                    for (int j = 0; j < dt_uniqe.Rows.Count; j++)
                    {
                        DataView dv = new DataView(dt);
                        dv.RowFilter = "Merchant='" + dt_uniqe.Rows[j]["Merchant"].ToString() + "' and GroupName='" + dt_uniqe.Rows[j]["GroupName"].ToString() + "'  ";
                        DataTable dt_filtered = dv.ToTable();


                        for (int i = 0; i < dt_filtered.Rows.Count; i++)
                        {

                            if (rcnt == 1)
                            {
                                GroupName = dt_filtered.Rows[i]["GroupName"].ToString();
                                rcnt++;
                            }

                            if (GroupName != dt_filtered.Rows[i]["GroupName"].ToString())
                            {
                                int CountRow = 10 + CountGroup;

                                str.Append("<tr >");
                                str.Append("<td align='right' valign='top' colspan=" + CountRow + " style='font-weight: bold'>Total</td>");
                                if (PoNOGroup == 1)
                                {
                                    str.Append("<td align='right' valign='top' style='font-weight: bold'>" + TotalOrderQty + "</td>");
                                }
                                str.Append("<td align='right' valign='top'    style='font-weight: bold'>");
                                str.Append("" + dt.Compute("SUM(FIRST_QUANTITY)", "GroupName ='" + GroupName + "'  and Merchant = '" + MerchantName + "'  ").ToString() + "</td>");

                                if (BuyerGroup == 1)
                                {
                                    str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                                    str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");
                                }
                                else
                                    str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");


                                if (PoNOGroup == 1)
                                {
                                    str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                                    str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");
                                }
                                else
                                {
                                    str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");
                                }

                                str.Append("<td align='right' valign='top' style='font-weight: bold'>" + TotalValue + "</td>");

                                BackCnt = 4;
                                if (Status == "1")
                                    BackCnt++;
                                if (PurchaseTypeGroup == 1)
                                {
                                    BackCnt++;
                                    str.Append("<td align='right' valign='top' colspan='" + BackCnt + "'  style='font-weight: bold'></td>");
                                    str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                                }
                                else
                                {
                                    str.Append("<td align='right' valign='top' colspan='" + BackCnt + "'  style='font-weight: bold'></td>");
                                }

                                if (PrintColourGroup == 1)
                                {

                                    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                                }
                                else
                                {
                                    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                                }
                                str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                                str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                                str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                                str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                                str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                                str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                                str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                                str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                                str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                                str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                                str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                                str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                                str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                                if (Status == "1")
                                    str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                                str.Append(" </tr>");



                                TotalValue = 0;
                                TotalOrderQty = 0;
                            }

                            GroupName = dt_filtered.Rows[i]["GroupName"].ToString();
                            MerchantName = dt_uniqe.Rows[j]["Merchant"].ToString();
                            string style = "";
                            //if (dt_filtered.Rows[i]["Projected"].ToString() == "1")
                            //{
                            //    style = " Style='background-color: #0ff3;' ";
                            //}

                            str.Append("<tr " + style + ">");
                            //   str += "<td align='center' valign='top'>" + (i + 1).ToString() + " </td>";


                            if (i == 0)
                            {
                                int RowSpan = dt_filtered.Rows.Count;

                                if (dt_filtered.Rows.Count <= 1)
                                {
                                    str.Append("<td align='center' valign='top' Style='Font-weight:bold;vertical-align:top'>" + (j + 1).ToString() + " </td>");
                                    str.Append("<td align='left' valign='top' Style='Font-weight:bold;vertical-align:top' >");
                                    str.Append("" + dt_filtered.Rows[i]["Merchant"].ToString() + " </td>");
                                }
                                else
                                {
                                    str.Append("<td align='center' Style='Font-weight:bold;vertical-align:top' Rowspan=" + RowSpan + ">" + (j + 1).ToString() + " </td>");
                                    str.Append("<td align='left' Style='Font-weight:bold;vertical-align:top' Rowspan=" + RowSpan + ">");
                                    str.Append("" + dt_filtered.Rows[i]["Merchant"].ToString() + " </td>");


                                }
                            }
                            else
                            {
                                str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                                str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                            }


                            if (i == 0)
                            {

                                DataView dv2 = new DataView(dt_filtered);
                                dv2.RowFilter = "PREMISES='" + dt_filtered.Rows[i]["PREMISES"].ToString() + "' ";
                                DataTable dt_filtered2 = dv2.ToTable();

                                if (dv2.Count <= 1)
                                    str.Append("<td align='left' Style='Font-weight:bold;vertical-align:top'>" + dt_filtered.Rows[i]["PREMISES"].ToString() + " </td>");
                                else
                                {
                                    str.Append("<td align='left' Style='Font-weight:bold;vertical-align:top' Rowspan='" + dv2.Count + "'>");
                                    str.Append("" + dt_filtered.Rows[i]["PREMISES"].ToString() + " </td>");
                                }
                            }
                            else
                            {
                                if (dt_filtered.Rows[i - 1]["PREMISES"].ToString() != dt_filtered.Rows[i]["PREMISES"].ToString()
                                   )
                                {

                                    DataView dv2 = new DataView(dt_filtered);
                                    dv2.RowFilter = "PREMISES='" + dt_filtered.Rows[i]["PREMISES"].ToString() + "' ";
                                    DataTable dt_filtered2 = dv2.ToTable();
                                    int PreRowspan = dv2.Count;

                                    if (PreRowspan <= 1)
                                        str.Append("<td align='left' Style='Font-weight:bold;vertical-align:top'>" + dt_filtered.Rows[i]["PREMISES"].ToString() + " </td>");
                                    else
                                    {
                                        str.Append("<td align='left' Style='Font-weight:bold;vertical-align:top' Rowspan='" + PreRowspan + "'>");
                                        str.Append("" + dt_filtered.Rows[i]["PREMISES"].ToString() + " </td>");
                                    }


                                }
                                else
                                {
                                    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                                }
                            }


                            string link = "<a href=\"javascript:void(0);\" onClick=\"javascript:window.open('/ExportOrder/Report/OrderSummarySheet/OrderSummarySheet.aspx?Key_Number=" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "&FinId=1','_Blank','width=1200,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt_filtered.Rows[i]["STYLENO"].ToString() + "</a>";

                            if (BuyerGroup == 1)
                                str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["NAME"].ToString() + " </td>");

                            str.Append("<td align='left' valign='center' >" + link + " </td>");
                            str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["Key_number"].ToString() + " </td>");
                            str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["brand"].ToString() + " </td>");
                            str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["Division"].ToString() + " </td>");
                            str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["Season"].ToString() + " </td>");
                            str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["WashName"].ToString() + " </td>");
                            str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["DESCRIPTION"].ToString() + " </td>");

                            if (PrintColourGroup == 1)
                                str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["PrintColour"].ToString() + " </td>");

                            str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["Fabric"].ToString() + " </td>");

                            if (PoNOGroup == 1)
                            {
                                str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["POnumber"].ToString() + " </td>");
                                str.Append("<td align='right' valign='top'>" + dt_filtered.Rows[i]["OrderQty"].ToString() + " </td>");
                                TotalOrderQty += double.Parse(dt_filtered.Rows[i]["OrderQty"].ToString());
                                GrandOrderQty += TotalOrderQty;
                            }

                            
                            link = "<a href=\"javascript:void(0);\" onClick=\"javascript:window.open('/ExportOrder/Report/OrderSummarySheet/OrderSummarySheet.aspx?Key_Number="
                                + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "&StyleNO=" + dt_filtered.Rows[i]["STYLENO"].ToString() + "&Garment="
                                + dt_filtered.Rows[i]["DESCRIPTION"].ToString() + "&Currency=" + dt_filtered.Rows[i]["Currency_Type"].ToString() + "&Rate="
                                + dt_filtered.Rows[i]["ord_rate"].ToString() + "&Exfact=" + dt_filtered.Rows[i]["ACT_FIRST_DELIVERY_DATE"].ToString() + "&Delivery="
                                + dt_filtered.Rows[i]["SECOND_DELIVERY_DATE"].ToString() + "&Mode=" + dt_filtered.Rows[i]["FIRST_MODE"].ToString() + "','_Blank','width=1200,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt_filtered.Rows[i]["FIRST_QUANTITY"].ToString() + "</a>";



                            str.Append("<td align='right' valign='top'>" + link + " </td>");
                            str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["TYPE"].ToString() + " </td>");

                            string Approx = (dt_filtered.Rows[i]["Approx"].ToString() == "1" ? "TBD" : "");

                            str.Append("<td align='right' valign='top'>" + dt_filtered.Rows[i]["ord_rate"].ToString() + "<br/>");
                            str.Append("" + dt_filtered.Rows[i]["Currency_Type"].ToString() + "<br/><span Style='font-size:xx-small;font-style: italic'> ");
                            str.Append("" + Approx + "</span>  </td>");

                            double Value = double.Parse(dt_filtered.Rows[i]["FIRST_QUANTITY"].ToString()) * double.Parse(dt_filtered.Rows[i]["ord_rate"].ToString());

                            TotalValue += Value;
                            GrandTotalValue += Value;

                            str.Append("<td align='right' valign='top'>" + Value + " </td>");
                            str.Append("<td align='left' valign='top' style='min-width:65px;'>" + CommonModule.ConvertStringToDate(dt_filtered.Rows[i]["ACT_FIRST_DELIVERY_DATE"].ToString()).ToString("dd-MMM-yyyy") + " </td>");
                            str.Append("<td align='left' valign='top' style='min-width:65px;'>" + CommonModule.ConvertStringToDate(dt_filtered.Rows[i]["SECOND_DELIVERY_DATE"].ToString()).ToString("dd-MMM-yyyy") + " </td>");
                            if (Status == "1")
                                str.Append("<td align='left' valign='top' style='min-width:65px;'>" + CommonModule.ConvertStringToDate(dt_filtered.Rows[i]["Shipped_date"].ToString()).ToString("dd-MMM-yyyy") + " </td>");
                            str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["FIRST_MODE"].ToString() + " </td>");
                            str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["Country"].ToString() + " </td>"); 
                            if (PurchaseTypeGroup == 1)
                                str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["PurchaseName"].ToString() + " </td>");

                            str.Append("<td Style='text-align:left;padding-left:5px;'>" + dt_filtered.Rows[i]["Segments"].ToString() + "</td>");
                            str.Append("<td Style='text-align:left;padding-left:5px;'>" + dt_filtered.Rows[i]["Status1"].ToString() + "</td>");
                            str.Append(" </tr>");

                        }

                    }

                    //str += "<tr >";

                    int Countspn = 11 + CountGroup;



                    str.Append("<tr >");
                    str.Append("<td align='right' valign='top' colspan=" + Countspn + " style='font-weight: bold'>Total</td>");


                    if (PoNOGroup == 1)
                    {
                        str.Append("<td align='right' valign='top'    style='font-weight: bold'>");
                        str.Append("" + dt.Compute("SUM(OrderQty)", "GroupName ='" + GroupName + "'  and Merchant = '" + MerchantName + "'  ").ToString() + "</td>");
                    }

                    str.Append("<td align='right' valign='top'    style='font-weight: bold'>");
                    str.Append("" + dt.Compute("SUM(FIRST_QUANTITY)", "GroupName ='" + GroupName + "'  and Merchant = '" + MerchantName + "'  ").ToString() + "</td>");

                    BackCnt = 5;
                    if (Status == "1")
                        BackCnt++;

                    if (BuyerGroup == 1)
                    {
                        str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                        str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");
                    }
                    else
                        str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");

                    if (PoNOGroup == 1)
                    {
                        str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                        str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");
                    }
                    else
                        str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");



                    str.Append("<td align='right' valign='top' style='font-weight: bold'>" + TotalValue + "</td>");

                    if (PurchaseTypeGroup == 1)
                    {
                        BackCnt++;
                        str.Append("<td align='right' valign='top' colspan='" + BackCnt + "'  style='font-weight: bold'></td>");
                        str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    }
                    else
                    {
                        str.Append("<td align='right' valign='top' colspan='" + BackCnt + "'  style='font-weight: bold'></td>");
                    }

                    if (PrintColourGroup == 1)
                    {
                        str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    }
                    else
                    {
                        str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    }
                    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    if (Status == "1")
                        str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    str.Append(" </tr>");

                    str.Append("<tr>");
                    str.Append("<td align='right' valign='top' colspan=" + Countspn + " style='font-weight: bold'>Grand Total</td>");

                    if (PoNOGroup == 1)
                    {
                        str.Append("<td align='right' valign='top'    style='font-weight: bold'>" + dt.Compute("SUM(OrderQty)", "").ToString() + "</td>");
                    }

                    str.Append("<td align='right' valign='top'    style='font-weight: bold'>" + dt.Compute("SUM(FIRST_QUANTITY)", "").ToString() + "</td>");

                    if (BuyerGroup == 1)
                    {
                        str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                        str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");


                    }
                    else
                        str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");

                    if (PoNOGroup == 1)
                    {
                        str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                        str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");
                    }
                    else
                        str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");


                    str.Append("<td align='right' valign='top' style='font-weight: bold'>" + GrandTotalValue + "</td>");

                    BackCnt = 6;
                    if (Status == "1")
                        BackCnt++;
                    if (PurchaseTypeGroup == 1)
                    {
                        BackCnt++;
                        str.Append("<td align='right' valign='top' colspan='" + BackCnt + "'  style='font-weight: bold'></td>");
                        str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    }
                    else
                    {
                        str.Append("<td align='right' valign='top' colspan='" + BackCnt + "'  style='font-weight: bold'></td>");
                    }

                    if (PrintColourGroup == 1)
                    {
                        str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    }
                    else
                    {
                        str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    }
                    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    if (Status == "1")
                        str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    str.Append("</tr>");
                }
                else
                {
                    str.Append("<tr>");
                    str.Append("<td align='left' valign='top' colspan='17'  style='font-weight: bold'>No Records Found. </td>");
                    str.Append("</tr>");
                }
            }
            catch
            { }
            str.Append("</tbody></table>");
            return str.ToString();
        }

        [HttpGet]
        public string BindDetailReport_New(DataSet ds, string FromDate, string ToDate, string DataGroupBy)
        {

            StringBuilder str = new StringBuilder();
            //string str = "";

            try
            {

                DataTable dt = ds.Tables[0];

                int CountGroup = 0;
                int BuyerGroup = 0;
                int PoNOGroup = 0;
                int PrintColourGroup = 0;
                int PurchaseTypeGroup = 0;

                if (DataGroupBy.Contains("Alias") || DataGroupBy.Contains("Name"))
                {
                    CountGroup += 1;
                    BuyerGroup = 1;
                }
                if (DataGroupBy.Contains("Ponumber"))
                {
                    CountGroup += 1;
                    PoNOGroup = 1;
                }
                if (DataGroupBy.Contains("PrintColour"))
                {
                    CountGroup += 1;
                    PrintColourGroup = 1;
                }
                if (DataGroupBy.Contains("PurchaseType"))
                {
                    //CountGroup += 1;
                    PurchaseTypeGroup = 1;
                }

                str.Append(" <table id='personDataTable' width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e'");
                str.Append(" style='font: normal 11px Arial, Helvetica, sans-serif; color: black;' class='table table-bordered' >");
                str.Append("<thead>");

                if (dt.Rows.Count > 0)
                {
                    str.Append("  <tr style='height:30px;'>");

                    int newrowspan = 10;

                    str.Append(" <th valign='top' style='font-weight: bold;text-align:left' colspan=" + newrowspan + ">");
                    str.Append(" </th>");


                    str.Append(" <th valign='top' style='font-weight: bold;text-align:left;border-left:none' colspan='3'>");
                    str.Append(" " + FromDate + " To " + ToDate + " </th>");
                    str.Append(" </tr>");

                }

                str.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");
                str.Append(" <th valign='top' style='font-weight: bold;text-align:right'>S.No.</th>");
                str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Premises</th>");
                str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Buyer</th>");
                str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Style No</th>");
                str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Brand</th>");
                str.Append("<th valign='top' style='font-weight: bold;text-align:left'>Merchant Name</th>");
                str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Garment Description</th>");


                str.Append(" <th  valign='top' style='font-weight: bold;text-align:right'>Quantity</th>");
                str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Unit</th>");
                str.Append("<th valign='top' style='font-weight: bold;text-align:right'>Rate<br/>Currency</th>");
                str.Append(" <th valign='top' style='font-weight: bold;text-align:left'>Ex-Factory Date<br/>(Min.)</th>");
                str.Append("<th valign='top' style='font-weight: bold;text-align:left'>Delivery Date<br/>(Min.)</th>");
                str.Append("<th valign='top' style='font-weight: bold;text-align:left'> </th>");

                str.Append(" </tr></thead> <tbody>");

                string GroupName = "", MerchantName = "";
                int rcnt = 1;// PREMISES = 0;

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        str.Append("<tr >");
                        str.Append("<td align='left' valign='top'>" + rcnt + " </td>");
                        str.Append("<td align='left' valign='top'>" + row["Premises"].ToString() + " </td>");
                        str.Append("<td align='left' valign='top'>" + row["BuyerName"].ToString() + " </td>");

                        str.Append("<td align='left' valign='top'>" + row["StyleNo"].ToString() + " </td>");
                        str.Append("<td align='left' valign='top'>" + row["Brand"].ToString() + " </td>");
                        str.Append("<td align='left' valign='top'>" + row["Merchant"].ToString() + " </td>");
                        str.Append("<td align='left' valign='top'>" + row["Description"].ToString() + " </td>");
                        str.Append("<td align='right' valign='top'>" + row["Qty"].ToString() + " </td>");
                        str.Append("<td align='left' valign='top'>" + row["Type"].ToString() + " </td>");
                        str.Append("<td align='right' valign='top'>" + row["ord_rate"].ToString() + "<br/>");
                        str.Append("" + row["Currency_Type"].ToString() + "</td>");

                        str.Append("<td align='left' valign='top'>" + row["FIRST_DELIVERY_DATE1"].ToString() + " </td>");
                        str.Append("<td align='left' valign='top'>" + row["SECOND_DELIVERY_DATE"].ToString() + " </td>");
                        str.Append("<td align='left' valign='top'> <img src='/images/Log.png' Style='Height:25px' class='CHistory' title='History of Record...' onclick='OpenHistory(\"" + row["StyleID"].ToString() + "\",\"" + row["KEY_NUMBER"].ToString() + "\");' /> </td>");
                        str.Append("</tr>");
                        rcnt++;
                    }
                    //DataTable dt_uniqe = new DataTable();
                    //dt_uniqe = dt.DefaultView.ToTable(true, "BuyerName");

                    //double TotalValue = 0, GrandTotalValue = 0;
                    //for (int j = 0; j < dt_uniqe.Rows.Count; j++)
                    //{
                    //    DataView dv = new DataView(dt);
                    //    dv.RowFilter = "BuyerName='" + dt_uniqe.Rows[j]["BuyerName"].ToString() + "' and GroupName='" + dt_uniqe.Rows[j]["GroupName"].ToString() + "'  ";
                    //    DataTable dt_filtered = dv.ToTable();


                    //    for (int i = 0; i < dt_filtered.Rows.Count; i++)
                    //    {

                    //        if (rcnt == 1)
                    //        {
                    //            GroupName = dt_filtered.Rows[i]["GroupName"].ToString();
                    //            rcnt++;
                    //        }

                    //        if (GroupName != dt_filtered.Rows[i]["GroupName"].ToString())
                    //        {
                    //            int CountRow = 7 + CountGroup;

                    //            str.Append("<tr >");
                    //            str.Append("<td align='right' valign='top' colspan=" + CountRow + " style='font-weight: bold'>Total</td>");
                    //            str.Append("<td align='right' valign='top'    style='font-weight: bold'>");
                    //            str.Append("" + dt.Compute("SUM(FIRST_QUANTITY)", "GroupName ='" + GroupName + "'  and Merchant = '" + MerchantName + "'  ").ToString() + "</td>");

                    //            if (BuyerGroup == 1)
                    //            {
                    //                str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    //                str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");
                    //            }
                    //            else
                    //                str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");

                    //            if (PoNOGroup == 1)
                    //            {
                    //                str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    //                str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");
                    //            }
                    //            else
                    //                str.Append("<td align='right' valign='top' style='font-weight: bold'></td>");


                    //            str.Append("<td align='right' valign='top' style='font-weight: bold'>" + TotalValue + "</td>");

                    //            if (PurchaseTypeGroup == 1)
                    //            {
                    //                str.Append("<td align='right' valign='top' colspan='4'  style='font-weight: bold'></td>");
                    //                str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    //            }
                    //            else
                    //            {
                    //                str.Append("<td align='right' valign='top' colspan='3'  style='font-weight: bold'></td>");
                    //            }

                    //            if (PrintColourGroup == 1)
                    //            {

                    //                str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    //            }
                    //            else
                    //            {
                    //                str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    //            }
                    //            str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    //            str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    //            str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    //            str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    //            str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    //            str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    //            str.Append("<td align='left' valign='top' style='font-weight: bold;display:none'  class='TDHide'></td>");
                    //            str.Append(" </tr>");



                    //            TotalValue = 0;

                    //        }

                    //        GroupName = dt_filtered.Rows[i]["GroupName"].ToString();
                    //        MerchantName = dt_uniqe.Rows[j]["Merchant"].ToString();
                    //        string style = "";
                    //        //if (dt_filtered.Rows[i]["Projected"].ToString() == "1")
                    //        //{
                    //        //    style = " Style='background-color: #0ff3;' ";
                    //        //}

                    //        str.Append("<tr " + style + ">");
                    //        //   str += "<td align='center' valign='top'>" + (i + 1).ToString() + " </td>";


                    //        if (i == 0)
                    //        {
                    //            int RowSpan = dt_filtered.Rows.Count;

                    //            if (dt_filtered.Rows.Count <= 1)
                    //            {
                    //                str.Append("<td align='center' valign='top' Style='Font-weight:bold;vertical-align:top'>" + (j + 1).ToString() + " </td>");
                    //                str.Append("<td align='left' valign='top' Style='Font-weight:bold;vertical-align:top' >");
                    //                str.Append("" + dt_filtered.Rows[i]["Merchant"].ToString() + " </td>");
                    //            }
                    //            else
                    //            {
                    //                str.Append("<td align='center' Style='Font-weight:bold;vertical-align:top' Rowspan=" + RowSpan + ">" + (j + 1).ToString() + " </td>");
                    //                str.Append("<td align='left' Style='Font-weight:bold;vertical-align:top' Rowspan=" + RowSpan + ">");
                    //                str.Append("" + dt_filtered.Rows[i]["Merchant"].ToString() + " </td>");


                    //            }
                    //        }
                    //        else
                    //        {
                    //            str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    //            str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    //        }


                    //        if (i == 0)
                    //        {

                    //            DataView dv2 = new DataView(dt_filtered);
                    //            dv2.RowFilter = "PREMISES='" + dt_filtered.Rows[i]["PREMISES"].ToString() + "' ";
                    //            DataTable dt_filtered2 = dv2.ToTable();

                    //            if (dv2.Count <= 1)
                    //                str.Append("<td align='left' Style='Font-weight:bold;vertical-align:top'>" + dt_filtered.Rows[i]["PREMISES"].ToString() + " </td>");
                    //            else
                    //                str.Append("<td align='left' Style='Font-weight:bold;vertical-align:top' Rowspan='" + dv2.Count + "'>");
                    //            str.Append("" + dt_filtered.Rows[i]["PREMISES"].ToString() + " </td>");
                    //        }
                    //        else
                    //        {
                    //            if (dt_filtered.Rows[i - 1]["PREMISES"].ToString() != dt_filtered.Rows[i]["PREMISES"].ToString()
                    //               )
                    //            {

                    //                DataView dv2 = new DataView(dt_filtered);
                    //                dv2.RowFilter = "PREMISES='" + dt_filtered.Rows[i]["PREMISES"].ToString() + "' ";
                    //                DataTable dt_filtered2 = dv2.ToTable();
                    //                int PreRowspan = dv2.Count;

                    //                if (PreRowspan <= 1)
                    //                    str.Append("<td align='left' Style='Font-weight:bold;vertical-align:top'>" + dt_filtered.Rows[i]["PREMISES"].ToString() + " </td>");
                    //                else
                    //                {
                    //                    str.Append("<td align='left' Style='Font-weight:bold;vertical-align:top' Rowspan='" + PreRowspan + "'>");
                    //                    str.Append("" + dt_filtered.Rows[i]["PREMISES"].ToString() + " </td>");
                    //                }


                    //            }
                    //            else
                    //            {
                    //                str.Append("<td align='right' valign='top' style='font-weight: bold;display:none' class='TDHide'></td>");
                    //            }
                    //        }


                    //        string link = "<a href=\"javascript:void(0);\" onClick=\"javascript:window.open('/ExportOrder/Report/OrderSummarySheet/OrderSummarySheet.aspx?Key_Number=" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "&FinId=1','_Blank','width=1200,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt_filtered.Rows[i]["STYLENO"].ToString() + "</a>";

                    //        if (BuyerGroup == 1)
                    //            str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["NAME"].ToString() + " </td>");

                    //        str.Append("<td align='left' valign='center' >" + link + " </td>");

                    //        str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["brand"].ToString() + " </td>");
                    //        str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["DESCRIPTION"].ToString() + " </td>");
                    //        str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["Fabric"].ToString() + " </td>");
                    //        if (PoNOGroup == 1)
                    //            str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["POnumber"].ToString() + " </td>");
                    //        if (PrintColourGroup == 1)
                    //            str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["PrintColour"].ToString() + " </td>");

                    //        link = "<a href=\"javascript:void(0);\" onClick=\"javascript:window.open('/ExportOrder/Report/OrderSummarySheet/OrderSummarySheet.aspx?Key_Number="
                    //            + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "&StyleNO=" + dt_filtered.Rows[i]["STYLENO"].ToString() + "&Garment="
                    //            + dt_filtered.Rows[i]["DESCRIPTION"].ToString() + "&Currency=" + dt_filtered.Rows[i]["Currency_Type"].ToString() + "&Rate="
                    //            + dt_filtered.Rows[i]["ord_rate"].ToString() + "&Exfact=" + dt_filtered.Rows[i]["FIRST_DELIVERY_DATE"].ToString() + "&Delivery="
                    //            + dt_filtered.Rows[i]["SECOND_DELIVERY_DATE"].ToString() + "&Mode=" + dt_filtered.Rows[i]["FIRST_MODE"].ToString() + "','_Blank','width=1200,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt_filtered.Rows[i]["FIRST_QUANTITY"].ToString() + "</a>";



                    //        str.Append("<td align='right' valign='top'>" + link + " </td>");
                    //        str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["TYPE"].ToString() + " </td>");

                    //        string Approx = (dt_filtered.Rows[i]["Approx"].ToString() == "1" ? "Approx" : "");

                    //        str.Append("<td align='right' valign='top'>" + dt_filtered.Rows[i]["ord_rate"].ToString() + "<br/>");
                    //        str.Append("" + dt_filtered.Rows[i]["Currency_Type"].ToString() + "<br/><span Style='font-size:xx-small;font-style: italic'> ");
                    //        str.Append("" + Approx + "</span>  </td>");

                    //        double Value = double.Parse(dt_filtered.Rows[i]["FIRST_QUANTITY"].ToString()) * double.Parse(dt_filtered.Rows[i]["ord_rate"].ToString());

                    //        TotalValue += Value;
                    //        GrandTotalValue += Value;

                    //        str.Append("<td align='right' valign='top'>" + Value + " </td>");
                    //        str.Append("<td align='left' valign='top' style='min-width:65px;'>" + dt_filtered.Rows[i]["FIRST_DELIVERY_DATE"].ToString() + " </td>");
                    //        str.Append("<td align='left' valign='top' style='min-width:65px;'>" + dt_filtered.Rows[i]["SECOND_DELIVERY_DATE"].ToString() + " </td>");
                    //        str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["FIRST_MODE"].ToString() + " </td>");

                    //        if (PurchaseTypeGroup == 1)
                    //            str.Append("<td align='left' valign='top'>" + dt_filtered.Rows[i]["PurchaseName"].ToString() + " </td>");

                    //        str.Append(" </tr>");

                    //    }

                    //}

                    ////str += "<tr >";

                    //int Countspn = 7 + CountGroup;


                }
            }
            catch
            { }
            str.Append("</tbody></table>");
            return str.ToString();
        }

        public class CData
        {
            public string Compcode { get; set; }
            public string Cost { get; set; }
            public string Net { get; set; }
        }
    }
}