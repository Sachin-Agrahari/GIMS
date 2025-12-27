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
    public class GreyStockController : ApiController
    {
        [HttpGet]
        public string BindReport(string modal)
        {
            System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
            var result = js.Deserialize<List<Fabric_Yarn_Ledger>>(modal);
            DataTable dt = new DataTable();

            string str = "ol_SPBindGreyStockLedger 0,'" + result[0].FromDate + "','" + result[0].ToDate + "','" + result[0].GroupBy + "'";
            str += "  ,'" + result[0].ItemType + "','" + result[0].Fabric + "','" + result[0].Quality + "'";
            str += "  ,'" + result[0].Process + "','" + result[0].CompCode + "','" + result[0].WithZero + "'";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            var NewGroup = result[0].GroupBy.Replace("'", "").Replace("+ +", ",").Replace("+", "");

            StringBuilder StrRep = new StringBuilder();
            StrRep.Append("<table id='TblMain'  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' class='table' >");
            StrRep.Append("<thead>");

            if (dt.Rows.Count > 0)
            {
                StrRep.Append("<tr id='TrHeading1' style='display:none'>");
                StrRep.Append("<th class='TRGroup' colspan='10' style='text-align:center'> ");
                StrRep.Append("<span style='font-weight:bold;font-size:15px'>" + dt.Rows[0]["HeaderName"].ToString() + "</span><br/> <span style='font-size:10px'>" + dt.Rows[0]["HeaderName1"].ToString() + "</span> </th>");
                StrRep.Append("</tr>");
            }

            StrRep.Append("<tr id='TrHeading2' style='display:none'>");
            StrRep.Append("<th class='TRGroup' colspan='10' style='text-align:center'> <h4 >");
            StrRep.Append("Grey Fabric Stock Statement as on " + result[0].ToDate + "</h4></th>");
            StrRep.Append("</tr>");



            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
            StrRep.Append("<th class='TdLeftHeader'>DESCRIPTION</th>");
            if (dt.Columns.Contains("Style"))
            {
                StrRep.Append("<th class='TdLeftHeader'>Buyer</th>");
                StrRep.Append("<th class='TdLeftHeader'>Style</th>");
            }
            if (dt.Columns.Contains("Width"))
            {
                StrRep.Append("<th class='TdLeftHeader'>Width</th>");
            }


            StrRep.Append("<th class='TdRightHeader'>Opening Bal</th>");
            StrRep.Append("<th class='TdRightHeader'>Received</th>");
            StrRep.Append("<th class='TdRightHeader'>Issued</th>");
            StrRep.Append("<th class='TdRightHeader'>Closing Bal</th>");
            StrRep.Append("<th class='TdLeftHeader'>UOM</th>");
            StrRep.Append("<th class='TdRightHeader'>Rate</th>");
            StrRep.Append("<th class='TdRightHeader'>Amount</th>");
            StrRep.Append("</tr>");

            decimal TotOpBal = 0;
            decimal TotIssuedQty = 0;
            decimal TotRecQtyQty = 0;
            decimal TotBalQtyQty = 0;
            decimal TotAmount = 0;
            int Itemwidth = 400;
            int count = 0;
            StrRep.Append("</thead><tbody>");
            foreach (DataRow dtrow in dt.Rows)
            {

                var NoItem = result[0].GroupBy.Split(',');
                // if (NoItem.Length > 2)
                //  Itemwidth = 350;

                string Style = "0";
                string Width = "0";
                if (dt.Columns.Contains("Style"))
                    Style = dtrow["StyleId"].ToString();
                if (dt.Columns.Contains("Width"))
                    Width = (dtrow["Width"].ToString() == "0" ? "" : dtrow["Width"].ToString());



                var URLPar = "\"" + Style + "\",\"\" , \"" + dtrow["FabricId"].ToString() + "\", 0, 0, ";
                URLPar += "\"" + dtrow["QualityId"].ToString() + "\" ,\"F\",\"\",0,\"" + dtrow["Process"].ToString() + "\"";
                URLPar += " ,0,\"\" ,\"" + dtrow["units"].ToString() + "\",\"" + Width + "\"";


                StrRep.Append("<tr>");
                //style='width:" + Itemwidth + "px' "
                StrRep.Append("<td class='TdLeft'");

                StrRep.Append("onclick='OpenDetailPop(" + URLPar + ")'>");

                //   StrRep.Append("," + dtrow["QualityId"].ToString() + ",\"\")'>");


                StrRep.Append("<a href='JavaScript:Void(0);'>" + dtrow["Fabric"].ToString() + "  " + dtrow["Quality"].ToString() + "</a></td>");

                if (dt.Columns.Contains("Style"))
                {
                    StrRep.Append("<td class='TdLeft'>" + dtrow["Buyer"].ToString() + "</td>");
                    StrRep.Append("<td class='TdLeft'>" + dtrow["Style"].ToString() + "</td>");
                }

                if (dt.Columns.Contains("Width"))
                {
                    StrRep.Append("<td class='TdLeft'>" + (dtrow["Width"].ToString() == "0" ? "" : dtrow["Width"].ToString() + "''") + "</td>");
                }

                StrRep.Append("<td class='TdRight'>");

                StrRep.Append("" + (double.Parse(dtrow["OPQty"].ToString()) == 0 ? "" : dtrow["OPQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight'>" + (double.Parse(dtrow["RecQty"].ToString()) == 0 ? "" : dtrow["RecQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight'>" + (double.Parse(dtrow["IssuedQty"].ToString()) == 0 ? "" : dtrow["IssuedQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight'>" + (double.Parse(dtrow["BalQty"].ToString()) == 0 ? "" : dtrow["BalQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdLeft' >" + dtrow["units"].ToString() + "</td>");//Units
                StrRep.Append("<td class='TdRight'>" + (double.Parse(dtrow["Rate"].ToString()) == 0 ? "" : dtrow["Rate"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight'>" + (double.Parse(dtrow["Amount"].ToString()) == 0 ? "" : dtrow["Amount"].ToString()) + "</td>");
                StrRep.Append("</tr>");

                TotOpBal += decimal.Parse(dtrow["OPQty"].ToString() == "" ? "0" : dtrow["OPQty"].ToString());
                TotRecQtyQty += decimal.Parse(dtrow["RecQty"].ToString() == "" ? "0" : dtrow["RecQty"].ToString());
                TotIssuedQty += decimal.Parse(dtrow["IssuedQty"].ToString() == "" ? "0" : dtrow["IssuedQty"].ToString());
                TotBalQtyQty += decimal.Parse(dtrow["BalQty"].ToString() == "" ? "0" : dtrow["BalQty"].ToString());
                TotAmount += decimal.Parse(dtrow["Amount"].ToString() == "" ? "0" : dtrow["Amount"].ToString());
                count += 1;
            }

            if ((count) == dt.Rows.Count)
            {
                StrRep.Append("<tr style='border-top: 2px solid black;border-bottom: 2px solid;black;background-color: #d5d5d5;'>");

                StrRep.Append("<td class='TRGroupHead' >Total</td>");
                if (dt.Columns.Contains("Style"))
                {
                    StrRep.Append("<td class='TRGroupHead'></td>");
                    StrRep.Append("<td class='TRGroupHead'></td>");
                }

                if (dt.Columns.Contains("Width"))
                {
                    StrRep.Append("<td class='TRGroupHead' ></td>");

                }
                StrRep.Append("<td class='TRGroupHead'>" + (TotOpBal == 0 ? "" : TotOpBal.ToString()) + "</td>");
                StrRep.Append("<td class='TRGroupHead'>" + (TotRecQtyQty == 0 ? "" : TotRecQtyQty.ToString()) + "</td>");
                StrRep.Append("<td class='TRGroupHead'>" + (TotIssuedQty == 0 ? "" : TotIssuedQty.ToString()) + "</td>");
                StrRep.Append("<td class='TRGroupHead'>" + (TotBalQtyQty == 0 ? "" : TotBalQtyQty.ToString()) + "</td>");
                StrRep.Append("<td class='TRGroupHead' ></td>");
                StrRep.Append("<td class='TRGroupHead'></td>");
                StrRep.Append("<td class='TRGroupHead'>" + (TotAmount == 0 ? "" : TotAmount.ToString()) + "</td>");
                StrRep.Append("</tr>");

            }

            StrRep.Append("</tbody>");
            StrRep.Append("</table>");

            return StrRep.ToString();

        }


        [HttpGet]
        public string BindReport_Transfer(string modal,int Type)
        {
            System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
            var result = js.Deserialize<List<Fabric_Yarn_Ledger>>(modal);
            DataTable dt = new DataTable();

            string str = "ol_SPBindGreyStockLedger 0,'" + result[0].FromDate + "','" + result[0].ToDate + "','" + result[0].GroupBy + "'";
            str += "  ,'" + result[0].ItemType + "','" + result[0].Fabric + "','" + result[0].Quality + "'";
            str += "  ,'" + result[0].Process + "','" + result[0].CompCode + "','" + result[0].WithZero + "'";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            var NewGroup = result[0].GroupBy.Replace("'", "").Replace("+ +", ",").Replace("+", "");

            StringBuilder StrRep = new StringBuilder();
            StrRep.Append("<table id='TblMain'  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' class='table' >");
            StrRep.Append("<thead>");

            if (dt.Rows.Count > 0)
            {
                StrRep.Append("<tr id='TrHeading1' style='display:none'>");
                StrRep.Append("<th class='TRGroup' colspan='9' style='text-align:center'> ");
                StrRep.Append("<span style='font-weight:bold;font-size:15px'>" + dt.Rows[0]["HeaderName"].ToString() + "</span><br/> <span style='font-size:10px'>" + dt.Rows[0]["HeaderName1"].ToString() + "</span> </th>");
                StrRep.Append("</tr>");
            }

            StrRep.Append("<tr id='TrHeading2' style='display:none'>");
            StrRep.Append("<th class='TRGroup' colspan='9' style='text-align:center'> <h4 >");
            StrRep.Append("Grey Fabric Stock Statement as on " + result[0].ToDate + "</h4></th>");
            StrRep.Append("</tr>");



            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
            StrRep.Append("<th class='TdLeftHeader'>DESCRIPTION</th>");
            if (dt.Columns.Contains("Style"))
            {
                StrRep.Append("<th class='TdLeftHeader'>Buyer</th>");
                StrRep.Append("<th class='TdLeftHeader'>Style</th>");
            }
            if (dt.Columns.Contains("Width"))
            {
                StrRep.Append("<th class='TdLeftHeader'>Width</th>");
            }


            StrRep.Append("<th class='TdRightHeader'>Opening Bal</th>");
            StrRep.Append("<th class='TdRightHeader'>Received</th>");
            StrRep.Append("<th class='TdRightHeader'>Issued</th>");
            StrRep.Append("<th class='TdRightHeader'>Closing Bal</th>");
            StrRep.Append("<th class='TdLeftHeader'>UOM</th>");
            StrRep.Append("<th class='TdRightHeader'>Transfer Qty</th>");
            //StrRep.Append("<th class='TdRightHeader'>Amount</th>");
            StrRep.Append("</tr>");

            decimal TotOpBal = 0;
            decimal TotIssuedQty = 0;
            decimal TotRecQtyQty = 0;
            decimal TotBalQtyQty = 0;
            decimal TotAmount = 0;
            int Itemwidth = 400;
            int count = 0;
            StrRep.Append("</thead><tbody>");


            foreach (DataRow dtrow in dt.Rows)
            {

                var NoItem = result[0].GroupBy.Split(',');
                // if (NoItem.Length > 2)
                //  Itemwidth = 350;

                string Style = "0";
                string Width = "0";
                if (dt.Columns.Contains("Style"))
                    Style = dtrow["StyleId"].ToString();
                if (dt.Columns.Contains("Width"))
                    Width = (dtrow["Width"].ToString() == "0" ? "" : dtrow["Width"].ToString());



                var URLPar = "\"" + Style + "\",\"\" , \"" + dtrow["FabricId"].ToString() + "\", 0, 0, ";
                URLPar += "\"" + dtrow["QualityId"].ToString() + "\" ,\"F\",\"\",0,\"" + dtrow["Process"].ToString() + "\"";
                URLPar += " ,0,\"\" ,\"" + dtrow["units"].ToString() + "\",\"" + Width + "\"";


                StrRep.Append("<tr>");
                //style='width:" + Itemwidth + "px' "
                StrRep.Append("<td class='TdLeft'");

                StrRep.Append("onclick='OpenDetailPop(" + URLPar + ")'>");

                //   StrRep.Append("," + dtrow["QualityId"].ToString() + ",\"\")'>");


                StrRep.Append("<a href='JavaScript:Void(0);'>" + dtrow["Fabric"].ToString() + "  " + dtrow["Quality"].ToString() + "</a></td>");

                if (dt.Columns.Contains("Style"))
                {
                    StrRep.Append("<td class='TdLeft'>" + dtrow["Buyer"].ToString() + "</td>");
                    StrRep.Append("<td class='TdLeft'>" + dtrow["Style"].ToString() + "</td>");
                }

                if (dt.Columns.Contains("Width"))
                {
                    StrRep.Append("<td class='TdLeft'>" + (dtrow["Width"].ToString() == "0" ? "" : dtrow["Width"].ToString() + "''") + "</td>");
                }

                StrRep.Append("<td class='TdRight'>");

                StrRep.Append("" + (double.Parse(dtrow["OPQty"].ToString()) == 0 ? "" : dtrow["OPQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight'>" + (double.Parse(dtrow["RecQty"].ToString()) == 0 ? "" : dtrow["RecQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight'>" + (double.Parse(dtrow["IssuedQty"].ToString()) == 0 ? "" : dtrow["IssuedQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight'>" + (double.Parse(dtrow["BalQty"].ToString()) == 0 ? "" : dtrow["BalQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdLeft' >" + dtrow["units"].ToString() + "</td>");//Units

                StrRep.Append("<td class='TdRight'> <input id='txtTransferQty-" + count + "' type='text' /> </td>");

                //StrRep.Append("<td class='TdRight'>" + (double.Parse(dtrow["Rate"].ToString()) == 0 ? "" : dtrow["Rate"].ToString()) + "</td>");
                //StrRep.Append("<td class='TdRight'>" + (double.Parse(dtrow["Amount"].ToString()) == 0 ? "" : dtrow["Amount"].ToString()) + "</td>");
                StrRep.Append("</tr>");

                TotOpBal += decimal.Parse(dtrow["OPQty"].ToString() == "" ? "0" : dtrow["OPQty"].ToString());
                TotRecQtyQty += decimal.Parse(dtrow["RecQty"].ToString() == "" ? "0" : dtrow["RecQty"].ToString());
                TotIssuedQty += decimal.Parse(dtrow["IssuedQty"].ToString() == "" ? "0" : dtrow["IssuedQty"].ToString());
                TotBalQtyQty += decimal.Parse(dtrow["BalQty"].ToString() == "" ? "0" : dtrow["BalQty"].ToString());
              //  TotAmount += decimal.Parse(dtrow["Amount"].ToString() == "" ? "0" : dtrow["Amount"].ToString());
                count += 1;
            }

            if ((count) == dt.Rows.Count)
            {
                StrRep.Append("<tr style='border-top: 2px solid black;border-bottom: 2px solid;black;background-color: #d5d5d5;'>");

                StrRep.Append("<td class='TRGroupHead' >Total</td>");
                if (dt.Columns.Contains("Style"))
                {
                    StrRep.Append("<td class='TRGroupHead'></td>");
                    StrRep.Append("<td class='TRGroupHead'></td>");
                }

                if (dt.Columns.Contains("Width"))
                {
                    StrRep.Append("<td class='TRGroupHead' ></td>");

                }
                StrRep.Append("<td class='TRGroupHead'>" + (TotOpBal == 0 ? "" : TotOpBal.ToString()) + "</td>");
                StrRep.Append("<td class='TRGroupHead'>" + (TotRecQtyQty == 0 ? "" : TotRecQtyQty.ToString()) + "</td>");
                StrRep.Append("<td class='TRGroupHead'>" + (TotIssuedQty == 0 ? "" : TotIssuedQty.ToString()) + "</td>");
                StrRep.Append("<td class='TRGroupHead'>" + (TotBalQtyQty == 0 ? "" : TotBalQtyQty.ToString()) + "</td>");
                StrRep.Append("<td class='TRGroupHead' ></td>");
                StrRep.Append("<td class='TRGroupHead'></td>");
               // StrRep.Append("<td class='TRGroupHead'>" + (TotAmount == 0 ? "" : TotAmount.ToString()) + "</td>");
                StrRep.Append("</tr>");

            }

            StrRep.Append("</tbody>");
            StrRep.Append("</table>");

            return StrRep.ToString();

        }


        [HttpGet]
        public IList<Fabric_Yarn_Ledger> BindDropDown(string NewModal)
        {
            List<Fabric_Yarn_Ledger> details = new List<Fabric_Yarn_Ledger>();

            System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
            var result = js.Deserialize<List<Fabric_Yarn_Ledger>>(NewModal);

            DataTable dt = new DataTable();

            string str = "ol_SPBindGreyStockLedger " + result[0].Type + ",'" + result[0].FromDate + "','" + result[0].ToDate + "','" + result[0].GroupBy + "'";
            str += "  ,'" + result[0].ItemType + "','" + result[0].Fabric + "','" + result[0].Quality + "'";
            str += "  ,'" + result[0].Process + "','" + result[0].CompCode + "','" + result[0].WithZero + "'";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                Fabric_Yarn_Ledger CommonDet = new Fabric_Yarn_Ledger();
                CommonDet.DataId = dtrow["DataId"].ToString();
                CommonDet.DataValue = dtrow["DataValue"].ToString();
                details.Add(CommonDet);
            }


            return details.ToArray();



        }

    }
}
