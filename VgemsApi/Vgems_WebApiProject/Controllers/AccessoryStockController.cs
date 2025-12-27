using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;
using Vgems_WebApi.Models;
namespace Vgems_WebApi.Controllers
{
    public class AccessoryStockController : ApiController
    {

        NumberFormatter NumObj = new NumberFormatter();

        [HttpGet]
        public string BindClosingStockReport(string modal)
        {

            System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
            var result = js.Deserialize<List<AccessoryStock>>(modal);
            DataTable dt = new DataTable();

            //string str = "ol_SPBindAccessoryStock_Test 0,'01-Apr-2017','05-Jun-2017','Accessory' ,'0','0','0','0','0','','GG236','0','2'";
            string str = "ol_SPBindAccessoryStock 0,'" + result[0].FromDate + "','" + result[0].ToDate + "','" + result[0].ReportType + "'";
            str += " ,'" + result[0].Accessory + "','" + result[0].CompCode + "','" + result[0].WithZero + "','" + result[0].RateWithZero + "'";
            str += " ,'" + result[0].Status + "','" + result[0].QuantityType + "','" + result[0].ItemType + "','" + result[0].WithStyle + "'";
            str += " ,'" + result[0].StyleId + "','" + result[0].WithGroup + "','" + result[0].AccType + "','" + result[0].AccSize + "'";
            str += " ,'" + result[0].AccColour + "','" + result[0].WithProcess + "','" + result[0].WithProcessGroup + "','" + result[0].Process
                + "','" + result[0].Vendor + "','" + result[0].Buyer + "','" + result[0].PartyType + "'";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            StringBuilder StrRep = new StringBuilder();

            if (dt.Rows.Count > 0)
            {
                StrRep.Append("<table id='TblHeader' style='width:100%;display:none'  border='0' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e'  >");
                StrRep.Append("<tr>");
                StrRep.Append("<td colspan='5' style='text-align:center;font-weight: bold;font-size: 25px;'>" + dt.Rows[0]["HeaderName"].ToString() + "</td>");
                StrRep.Append("</tr>");

                StrRep.Append("<tr>");
                StrRep.Append("<td colspan='5' style='text-align:center'>" + dt.Rows[0]["HeaderName1"].ToString() + "</td>");
                StrRep.Append("</tr>");

                StrRep.Append("<tr>");
                StrRep.Append("<td colspan='5' style='text-align:center;font-weight: bold;'>Accessory Stock Statement as on  " + result[0].ToDate + "</td>");
                StrRep.Append("</tr></table>");
            }


            StrRep.Append("<table id='TblMain' width='480px;'  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' class='cell-border table' >");
            StrRep.Append("<thead><tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
            StrRep.Append("<th class='TdLeftHeader'>Group   Description of Goods</th>");
            if (result[0].ReportType == "4")
                StrRep.Append("<th class='TdRightHeader'>GRN Qty.</th>");
            else
                StrRep.Append("<th class='TdRightHeader'>Closing Bal</th>");
            StrRep.Append("<th class='TdLeftHeader' style='width:50px !important;'>UOM</th>");
            StrRep.Append("<th class='TdRightHeader'>Rate</th>");
            StrRep.Append("<th class='TdRightHeader'>Amount</th>");
            StrRep.Append("</tr></thead><tbody>");
            if (dt.Rows.Count == 0)
                return StrRep.ToString();


            int count = 0;
            Decimal TotAmount = 0;
            Decimal GTotAmount = 0;
            string ItemGroup = "";

            foreach (DataRow dtrow in dt.Rows)
            {
                string ItemDesc = dtrow["Accessory"].ToString() + " " + dtrow["Type"].ToString() + " " + dtrow["Size"].ToString() + dtrow["Colour"].ToString();

                if (dtrow["groupCat"].ToString() != ItemGroup)
                {
                    if (count != 0)
                    {

                        StrRep.Append("<tr>");
                        StrRep.Append("<td class='TRGroupHead' style='font-weight:bold;text-align:left'>Total</td>");
                        StrRep.Append("<td class='TRGroupHead'></td>");
                        StrRep.Append("<td class='TRGroupHead'></td>");
                        StrRep.Append("<td class='TRGroupHead'></td>");
                        StrRep.Append("<td class='TRGroupHead' style='font-weight:bold;text-align:right'>" + NumObj.NumberWithAccountFormat(TotAmount.ToString()) + "</td>");
                        StrRep.Append("</tr>");
                        TotAmount = 0;

                    }
                    StrRep.Append("<tr style='border-top: 2px solid black;border-bottom: 2px solid;black;'>");
                    StrRep.Append("<td class='TRGroupHead' style='text-align:left;border-right:none'>" + dtrow["groupCat"].ToString() + "</td>");
                    StrRep.Append("<td class='BorderNone'></td>");
                    StrRep.Append("<td class='BorderNone'></td>");
                    StrRep.Append("<td class='BorderNone'></td>");
                    StrRep.Append("<td class='BorderNone'></td>");
                    StrRep.Append("</tr>");

                    ItemGroup = dtrow["groupCat"].ToString();

                }

                string AccId = "0";
                string TypeId = "0";
                string SizeId = "0";
                string ColourId = "0";

                string Style = "0";
                string Width = "0";


                if (dt.Columns.Contains("AccId"))
                {
                    AccId = dtrow["AccId"].ToString();
                }

                if (dt.Columns.Contains("TypeId"))
                {
                    TypeId = dtrow["TypeId"].ToString();
                }

                if (dt.Columns.Contains("SizeId"))
                {
                    SizeId = (dtrow["SizeId"].ToString() == "0" ? "" : dtrow["SizeId"].ToString());
                }

                if (dt.Columns.Contains("ColourId"))
                {
                    ColourId = dtrow["ColourId"].ToString();
                }

                if (dt.Columns.Contains("Style"))
                {
                    Style = dtrow["Style"].ToString();
                }


                //   Fab_ID, AccType, Size, ColorID, Units

                var URLPar = "\"" + dtrow["AccId"].ToString() + "\", \"" + TypeId + "\",  \"" + SizeId + "\", ";
                URLPar += "\"" + ColourId + "\" ,\"" + dtrow["units"].ToString() + "\",\"" + dtrow["mg"].ToString() + "\",\"" + Style + "\",\"" + result[0].Vendor + "\",\"" + result[0].Buyer + "\"";
                 
                StrRep.Append("<tr>");
                StrRep.Append("<td class='TdLeft' >");

                StrRep.Append("<a href='JavaScript:Void(0);'  onclick='OpenClosingStock(" + URLPar + ");'>" + ItemDesc + "</a></td>");

                StrRep.Append("<td class='TdRight'>" + (double.Parse(dtrow["BalQty"].ToString()) == 0 ? "" : dtrow["BalQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdLeft' style='width:50px !important;'>" + dtrow["units"].ToString() + "</td>");
                StrRep.Append("<td class='TdRight'>" + NumObj.NumberRound(dtrow["Rate"].ToString(), 2) + "</td>");
                //  StrRep.Append("<td class='TdRight'>" + (double.Parse(dtrow["Amount"].ToString()) == 0 ? "" : dtrow["Amount"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight'>" + NumObj.NumberWithAccountFormat(dtrow["Amount"].ToString()) + "</td>");
                StrRep.Append("</tr>");

                TotAmount += decimal.Parse((dtrow["Amount"].ToString() == "" ? "0" : dtrow["Amount"].ToString()));
                GTotAmount += decimal.Parse((dtrow["Amount"].ToString() == "" ? "0" : dtrow["Amount"].ToString()));
                count++;
            }


            StrRep.Append("<tr>");
            StrRep.Append("<td class='TRGroupHead' style='font-weight:bold;text-align:left'>Total</td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead' style='font-weight:bold;text-align:right'>" + NumObj.NumberWithAccountFormat(TotAmount.ToString()) + "</td>");
            StrRep.Append("</tr>");

            StrRep.Append("<tr>");
            StrRep.Append("<td class='TRGroupHead' style='font-weight:bold;text-align:left'>Grand Total</td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead' style='font-weight:bold;text-align:right'>" + NumObj.NumberWithAccountFormat(GTotAmount.ToString()) + "</td>");
            StrRep.Append("</tr>");
            StrRep.Append("</tbody></table>");
            return StrRep.ToString();

        }

        [HttpGet]
        public string BindClosingStockDetReport(string modal1)
        {

            System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
            var result = js.Deserialize<List<AccessoryStock>>(modal1);
            DataTable dt = new DataTable();

            //string str = "ol_SPBindAccessoryStock_Test 0,'01-Apr-2017','05-Jun-2017','Accessory' ,'0','0','0','0','0','','GG236','0','2'";
            string str = "ol_SPBindAccessoryStock 4,'" + result[0].FromDate + "','" + result[0].ToDate + "','" + result[0].ReportType + "'";
            str += " ,'" + result[0].Accessory + "','" + result[0].CompCode + "','" + result[0].WithZero + "','" + result[0].RateWithZero + "'";
            str += " ,'" + result[0].Status + "','" + result[0].QuantityType + "','" + result[0].ItemType + "','" + result[0].WithStyle + "'";
            str += ",'" + result[0].StyleId + "','" + result[0].WithGroup + "','" + result[0].AccType + "','" + result[0].AccSize + "',";
            str += "'" + result[0].AccColour + "','" + result[0].WithProcess + "','" + result[0].WithProcessGroup + "','" + result[0].Process
                + "','" + result[0].Vendor + "','" + result[0].Buyer + "','" + result[0].PartyType + "'";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            StringBuilder StrRep = new StringBuilder();

            if (dt.Rows.Count > 0)
            {
                StrRep.Append("<table id='TblHeader' style='width:100%;display:none'  border='0' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e'  >");
                StrRep.Append("<tr>");
                StrRep.Append("<td colspan='5' style='text-align:center;font-weight: bold;font-size: 25px;'>" + dt.Rows[0]["HeaderName"].ToString() + "</td>");
                StrRep.Append("</tr>");

                StrRep.Append("<tr>");
                StrRep.Append("<td colspan='5' style='text-align:center'>" + dt.Rows[0]["HeaderName1"].ToString() + "</td>");
                StrRep.Append("</tr>");

                StrRep.Append("<tr>");
                StrRep.Append("<td colspan='5' style='text-align:center;font-weight: bold;'>Accessory Stock Statement as on  " + result[0].ToDate);
                if (result[0].Status == "0")
                    StrRep.Append("<div Style='width:100px;Float:right' >Shipped </div>");
                if (result[0].Status == "1")
                    StrRep.Append("<div Style='width:100px;Float:right' > Un Shipped </div>");
                StrRep.Append("</td>");

                StrRep.Append("</tr></table>");
            }


            StrRep.Append("<table id='TblMain' width='480px;'  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' class='cell-border table' >");
            StrRep.Append("<thead><tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
            StrRep.Append("<th class='TdLeftHeader'>Accessory</th>");
            StrRep.Append("<th class='TdLeftHeader'>Type</th>");
            StrRep.Append("<th class='TdLeftHeader'>Size</th>");
            StrRep.Append("<th class='TdLeftHeader'>Colour</th>");
            if (result[0].WithStyle == "1")
            {
                StrRep.Append("<th class='TdLeftHeader'>Buyer</th>");
                StrRep.Append("<th class='TdLeftHeader'>Style</th>");
            }
            if (result[0].WithProcess == "1")
            {
                StrRep.Append("<th class='TdLeftHeader'>Process</th>");
            }
            StrRep.Append("<th class='TdRightHeader'>Opening Bal</th>");
            StrRep.Append("<th class='TdRightHeader'>Received</th>");
            if (result[0].ReportType == "3")
                StrRep.Append("<th class='TdRightHeader'>Received Value</th>");
            StrRep.Append("<th class='TdRightHeader'>Issued</th>");
            StrRep.Append("<th class='TdRightHeader'>Closing Bal</th>");
            StrRep.Append("<th class='TdRightHeader'>UOM</th>");
            StrRep.Append("<th class='TdRightHeader'>Rate</th>");
            StrRep.Append("<th class='TdRightHeader'>Amount</th>");
            StrRep.Append("</tr></thead><tbody>");
            if (dt.Rows.Count == 0)
                return StrRep.ToString();


            int count = 0;
            Decimal TotAmount = 0;
            Decimal GTotAmount = 0;
            string ItemGroup = "";

            foreach (DataRow dtrow in dt.Rows)
            {


                string AccId = "0";
                string TypeId = "0";
                string SizeId = "0";
                string ColourId = "0";
                string Style = "0";

                if (dt.Columns.Contains("AccId"))
                {
                    AccId = dtrow["AccId"].ToString();
                }

                if (dt.Columns.Contains("TypeId"))
                {
                    TypeId = dtrow["TypeId"].ToString();
                }

                if (dt.Columns.Contains("SizeId"))
                {
                    SizeId = (dtrow["SizeId"].ToString() == "0" ? "" : dtrow["SizeId"].ToString());
                }

                if (dt.Columns.Contains("ColourId"))
                {
                    ColourId = dtrow["ColourId"].ToString();
                }
                if (dt.Columns.Contains("Style"))
                {
                    Style = dtrow["Style"].ToString();
                }

                var GroupName = "ATSC";

                var URLPar = "\"" + dtrow["AccId"].ToString() + "\", \"" + TypeId + "\",  \"" + SizeId + "\", ";
                URLPar += "\"" + ColourId + "\" ,\"" + dtrow["units"].ToString() + "\",\"" + GroupName + "\",\"" + Style + "\",\"" + result[0].Vendor + "\",\"" + result[0].Buyer + "\"";

                StrRep.Append("<tr>");
                //StrRep.Append("<td class='TdLeft'>" + dtrow["Accessory"].ToString() + "</td>");

                StrRep.Append("<td class='TdLeft' >");
                StrRep.Append("<a href='JavaScript:Void(0);'  onclick='OpenClosingStock(" + URLPar + ");'>" + dtrow["Accessory"].ToString() + "</a></td>");


                StrRep.Append("<td class='TdLeft' style='max-width:100px;'>" + dtrow["Type"].ToString() + "</td>");
                StrRep.Append("<td class='TdLeft'>" + dtrow["Size"].ToString() + "</td>");
                StrRep.Append("<td class='TdLeft'>" + dtrow["Colour"].ToString() + "</td>");
                if (result[0].WithStyle == "1")
                {
                    StrRep.Append("<td class='TdLeft' Style='Max-width:150px'>" + dtrow["Buyer"].ToString() + "</td>");
                    StrRep.Append("<td class='TdLeft' Style='Max-width:150px'>" + dtrow["StyleNO"].ToString() + "</td>");
                }
                if (result[0].WithProcess == "1")
                {
                    StrRep.Append("<td class='TdLeft' Style='Max-width:150px'>" + dtrow["Process"].ToString() + "</td>");
                }
                StrRep.Append("<td class='TdRight'>" + (double.Parse(dtrow["OPQty"].ToString()) == 0 ? "" : dtrow["OPQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight'>" + (double.Parse(dtrow["RecQty"].ToString()) == 0 ? "" : dtrow["RecQty"].ToString()) + "</td>");
                if (result[0].ReportType == "3")
                    StrRep.Append("<td class='TdRight'>" + (double.Parse(dtrow["Rec_Value"].ToString()) == 0 ? "" : dtrow["Rec_Value"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight'>" + (double.Parse(dtrow["IssuedQty"].ToString()) == 0 ? "" : dtrow["IssuedQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight'>" + (double.Parse(dtrow["BalQty"].ToString()) == 0 ? "" : dtrow["BalQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdLeft'>" + dtrow["units"].ToString() + "</td>");
                StrRep.Append("<td class='TdRight'>" + NumObj.NumberRound(dtrow["Rate"].ToString(), 2) + "</td>");
                StrRep.Append("<td class='TdRight'>" + NumObj.NumberWithAccountFormat(dtrow["Amount"].ToString()) + "</td>");
                StrRep.Append("</tr>");

                TotAmount += decimal.Parse((dtrow["Amount"].ToString() == "" ? "0" : dtrow["Amount"].ToString()));
                GTotAmount += decimal.Parse((dtrow["Amount"].ToString() == "" ? "0" : dtrow["Amount"].ToString()));
                count++;
            }


            //StrRep.Append("<tr>");
            //StrRep.Append("<td class='TRGroupHead' style='font-weight:bold;text-align:left'>Total</td>");
            //StrRep.Append("<td class='TRGroupHead'></td>");
            //StrRep.Append("<td class='TRGroupHead'></td>");
            //StrRep.Append("<td class='TRGroupHead'></td>");
            //StrRep.Append("<td class='TRGroupHead' style='font-weight:bold;text-align:right'>" + (TotAmount == 0 ? "" : TotAmount.ToString()) + "</td>");
            //StrRep.Append("</tr>");

            StrRep.Append("<tr>");
            StrRep.Append("<td class='TRGroupHead' style='font-weight:bold;text-align:left'>Grand Total</td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            if (result[0].WithStyle == "1")
            {
                StrRep.Append("<td class='TRGroupHead'></td>");
                StrRep.Append("<td class='TRGroupHead'></td>");
            }
            if (result[0].WithProcess == "1")
            {
                StrRep.Append("<td class='TRGroupHead'></td>");
            }
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            if (result[0].ReportType == "3")
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead' style='font-weight:bold;text-align:right'>" + NumObj.NumberWithAccountFormat(GTotAmount.ToString()) + "</td>");
            StrRep.Append("</tr>");
            StrRep.Append("</tbody></table>");
            return StrRep.ToString();

        }
        
        [HttpGet]
        public string BindClosingStockOPReport(string modal2)
        {

            System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
            var result = js.Deserialize<List<AccessoryStock>>(modal2);
            DataTable dt = new DataTable();

            //string str = "ol_SPBindAccessoryStock_Test 0,'01-Apr-2017','05-Jun-2017','Accessory' ,'0','0','0','0','0','','GG236','0','2'";
            string str = "ol_SPBindAccessoryStock 0,'" + result[0].FromDate + "','" + result[0].ToDate + "','" + result[0].ReportType + "'";
            str += " ,'" + result[0].Accessory + "','" + result[0].CompCode + "','" + result[0].WithZero + "','" + result[0].RateWithZero + "'";
            str += " ,'" + result[0].Status + "','" + result[0].QuantityType + "','" + result[0].ItemType + "','" + result[0].WithStyle + "'";
            str += " ,'" + result[0].StyleId + "','" + result[0].WithGroup + "','" + result[0].AccType + "','" + result[0].AccSize + "'";
            str += ",'" + result[0].AccColour + "','" + result[0].WithProcess + "','" + result[0].WithProcessGroup + "','" + result[0].Process
                + "','" + result[0].Vendor + "','" + result[0].Buyer + "','" + result[0].PartyType + "'";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            StringBuilder StrRep = new StringBuilder();

            if (dt.Rows.Count > 0)
            {
                StrRep.Append("<table id='TblHeader' style='width:100%;display:none'  border='0' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e'  >");
                StrRep.Append("<tr>");
                StrRep.Append("<td colspan='5' style='text-align:center;font-weight: bold;font-size: 25px;'>" + dt.Rows[0]["HeaderName"].ToString() + "</td>");
                StrRep.Append("</tr>");

                StrRep.Append("<tr>");
                StrRep.Append("<td colspan='5' style='text-align:center'>" + dt.Rows[0]["HeaderName1"].ToString() + "</td>");
                StrRep.Append("</tr>");

                StrRep.Append("<tr>");
                StrRep.Append("<td colspan='5' style='text-align:center;font-weight: bold;'>Accessory Stock Statement as on  " + result[0].ToDate + "</td>");
                StrRep.Append("</tr></table>");
            }


            StrRep.Append("<table id='TblMain' width='560px;'  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' class='cell-border table' >");
            StrRep.Append("<thead><tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
            StrRep.Append("<th class='TdLeftHeader'>Group   Description of Goods</th>");
            StrRep.Append("<th class='TdRightHeader'>Opening Bal</th>");
            StrRep.Append("<th class='TdRightHeader'>Receiving</th>");
            StrRep.Append("<th class='TdRightHeader'>Issued</th>");
            StrRep.Append("<th class='TdRightHeader'>Closing Bal</th>");
            StrRep.Append("<th class='TdLeftHeader' style='width:50px !important;'>UOM</th>");
            StrRep.Append("<th class='TdRightHeader'>Rate</th>");
            StrRep.Append("<th class='TdRightHeader'>Amount</th>");
            StrRep.Append("</tr></thead><tbody>");
            if (dt.Rows.Count == 0)
                return StrRep.ToString();


            int count = 0;
            Decimal TotAmount = 0;
            Decimal GTotAmount = 0;
            string ItemGroup = "";

            foreach (DataRow dtrow in dt.Rows)
            {
                string ItemDesc = dtrow["Accessory"].ToString() + " " + dtrow["Type"].ToString() + " " + dtrow["Size"].ToString() + dtrow["Colour"].ToString();

                if (dtrow["groupCat"].ToString() != ItemGroup)
                {
                    if (count != 0)
                    {

                        StrRep.Append("<tr>");
                        StrRep.Append("<td class='TRGroupHead' style='font-weight:bold;text-align:left'>Total</td>");
                        StrRep.Append("<td class='TRGroupHead'></td>");
                        StrRep.Append("<td class='TRGroupHead'></td>");
                        StrRep.Append("<td class='TRGroupHead'></td>");
                        StrRep.Append("<td class='TRGroupHead'></td>");
                        StrRep.Append("<td class='TRGroupHead'></td>");
                        StrRep.Append("<td class='TRGroupHead'></td>");
                        StrRep.Append("<td class='TRGroupHead' style='font-weight:bold;text-align:right'>" + NumObj.NumberWithAccountFormat(TotAmount.ToString()) + "</td>");
                        StrRep.Append("</tr>");
                        TotAmount = 0;

                    }
                    StrRep.Append("<tr style='border-top: 2px solid black;border-bottom: 2px solid;black;'>");
                    StrRep.Append("<td class='TRGroupHead' style='text-align:left;border-right:none'>" + dtrow["groupCat"].ToString() + "</td>");
                    StrRep.Append("<td class='BorderNone'></td>");
                    StrRep.Append("<td class='BorderNone'></td>");
                    StrRep.Append("<td class='BorderNone'></td>");
                    StrRep.Append("<td class='BorderNone'></td>");
                    StrRep.Append("<td class='BorderNone'></td>");
                    StrRep.Append("<td class='BorderNone'></td>");
                    StrRep.Append("<td class='BorderNone'></td>");
                    StrRep.Append("</tr>");

                    ItemGroup = dtrow["groupCat"].ToString();

                }

                string AccId = "0";
                string TypeId = "0";
                string SizeId = "0";
                string ColourId = "0";

                string Style = "0";
                string Width = "0";


                if (dt.Columns.Contains("AccId"))
                {
                    AccId = dtrow["AccId"].ToString();
                }

                if (dt.Columns.Contains("TypeId"))
                {
                    TypeId = dtrow["TypeId"].ToString();
                }

                if (dt.Columns.Contains("SizeId"))
                {
                    SizeId = (dtrow["SizeId"].ToString() == "0" ? "" : dtrow["SizeId"].ToString());
                }

                if (dt.Columns.Contains("ColourId"))
                {
                    ColourId = dtrow["ColourId"].ToString();
                }
                if (dt.Columns.Contains("Style"))
                {
                    Style = dtrow["Style"].ToString();
                }


                var URLPar = "\"" + dtrow["AccId"].ToString() + "\", \"" + TypeId + "\",  \"" + SizeId + "\", ";
                URLPar += "\"" + ColourId + "\" ,\"" + dtrow["units"].ToString() + "\",\"" + dtrow["mg"].ToString() + "\",\"" + Style + "\",\"" + result[0].Vendor + "\",\"" + result[0].Buyer + "\"";

                StrRep.Append("<tr>");
                StrRep.Append("<td class='TdLeft' >");
                StrRep.Append("<a href='JavaScript:Void(0);'  onclick='OpenClosingStock(" + URLPar + ");'>" + ItemDesc + "</a></td>");

                StrRep.Append("<td class='TdRight'>" + (double.Parse(dtrow["OPQty"].ToString()) == 0 ? "" : dtrow["OPQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight'>" + (double.Parse(dtrow["RecQty"].ToString()) == 0 ? "" : dtrow["RecQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight'>" + (double.Parse(dtrow["IssuedQty"].ToString()) == 0 ? "" : dtrow["IssuedQty"].ToString()) + "</td>");

                StrRep.Append("<td class='TdRight'>" + (double.Parse(dtrow["BalQty"].ToString()) == 0 ? "" : dtrow["BalQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdLeft' style='width:50px !important;'>" + dtrow["units"].ToString() + "</td>");
                StrRep.Append("<td class='TdRight'>" + NumObj.NumberRound(dtrow["Rate"].ToString(), 2) + "</td>");
                StrRep.Append("<td class='TdRight'>" + NumObj.NumberWithAccountFormat(dtrow["Amount"].ToString()) + "</td>");

                StrRep.Append("</tr>");

                TotAmount += decimal.Parse((dtrow["Amount"].ToString() == "" ? "0" : dtrow["Amount"].ToString()));
                GTotAmount += decimal.Parse((dtrow["Amount"].ToString() == "" ? "0" : dtrow["Amount"].ToString()));
                count++;
            }


            StrRep.Append("<tr>");
            StrRep.Append("<td class='TRGroupHead' style='font-weight:bold;text-align:left'>Total</td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead' style='font-weight:bold;text-align:right'>" + NumObj.NumberWithAccountFormat(TotAmount.ToString()) + "</td>");
            StrRep.Append("</tr>");

            StrRep.Append("<tr>");
            StrRep.Append("<td class='TRGroupHead' style='font-weight:bold;text-align:left'>Grand Total</td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead'></td>");
            StrRep.Append("<td class='TRGroupHead' style='font-weight:bold;text-align:right'>" + NumObj.NumberWithAccountFormat(GTotAmount.ToString()) + "</td>");
            StrRep.Append("</tr>");
            StrRep.Append("</tbody></table>");
            return StrRep.ToString();

        }

        [HttpGet]
        public IList<AccessoryStock> BindDropDown(string ItemModal, int index)
        {

            System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
            var result = js.Deserialize<List<AccessoryStock>>(ItemModal);

            List<AccessoryStock> details = new List<AccessoryStock>();
            DataTable dt = new DataTable();

            string str = string.Empty;

            str = "ol_SPBindAccessoryStock  " + index + ",'" + result[0].FromDate + "','" + result[0].ToDate + "','" + result[0].ReportType + "'";
            str += " ,'" + result[0].Accessory + "','" + result[0].CompCode + "','" + result[0].WithZero + "','" + result[0].RateWithZero + "'";
            str += " ,'" + result[0].Status + "','" + result[0].QuantityType + "','" + result[0].ItemType + "','" + result[0].PartyType + "'";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                AccessoryStock CommonDet = new AccessoryStock();
                CommonDet.DataId = dtrow["DataId"].ToString();
                CommonDet.DataValue = dtrow["DataValue"].ToString();
                details.Add(CommonDet);
            }

            return details.ToArray();

        }


    }
}
