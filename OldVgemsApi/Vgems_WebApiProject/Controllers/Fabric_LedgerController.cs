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
    public class Fabric_LedgerController : ApiController
    {
      

        [HttpGet]
        public string BindReport(string modal)
        {
            System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
            var result = js.Deserialize<List<Fabric_Yarn_Ledger>>(modal);
            DataTable dt = new DataTable();

            string str = "ol_SPBindFabricLedger  0,'" + result[0].FromDate + "','" + result[0].ToDate + "','" + result[0].GroupBy + "'";
            str += "  ,'" + result[0].Party + "','" + result[0].Fabric + "','" + result[0].Quality + "'";
            str += "  ,'" + result[0].Process + "','" + result[0].CompCode + "','" + result[0].WithZero + "'";
            str += "  ,'" + result[0].PO_No + "','" + result[0].SortPONo + "','" + result[0].Key_Number + "'";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            var NewGroup = result[0].GroupBy.Replace("'", "").Replace("+ +", ",").Replace("+", "");

            StringBuilder StrRep = new StringBuilder();
            StrRep.Append("<table  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' class='table' >");
            if (dt.Rows.Count > 0)
            {
                StrRep.Append("<tr id='TrHeading1' style='display:none'>");
                StrRep.Append("<td class='TRGroup' colspan='9' style='text-align:center'> ");
                StrRep.Append("<h3 >" + dt.Rows[0]["HeaderName"].ToString() + "</h3></td>");
                StrRep.Append("</tr>");
            }

            StrRep.Append("<tr id='TrHeading2' style='display:none'>");
            StrRep.Append("<td class='TRGroup' colspan='9' style='text-align:center'> <h4 >");
            StrRep.Append("Closing Stock of fabric Lying with Processors " + result[0].FromDate + " to " + result[0].ToDate + "</h4></td>");
            StrRep.Append("</tr>");
            
            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
            StrRep.Append("<td class='TdLeftHeader'>DESCRIPTION</td>");
            StrRep.Append("<td class='TdRightHeader'>Opening Bal</td>");
            StrRep.Append("<td class='TdRightHeader'>Issued</td>");
            StrRep.Append("<td class='TdRightHeader'>Received</td>");
            StrRep.Append("<td class='TdRightHeader'>Shrink Qty.</td>");
            StrRep.Append("<td class='TdRightHeader'>Closing Bal</td>");
            StrRep.Append("<td class='TdLeftHeader' style='width:20px;'>UOM</td>");
            StrRep.Append("<td class='TdRightHeader'>Rate</td>");
            StrRep.Append("<td class='TdRightHeader'>Amount</td>");
            StrRep.Append("</tr>");

            decimal TotOpBal = 0;
            decimal TotIssuedQty = 0;
            decimal TotRecQtyQty = 0;
            decimal TotShrinkQty = 0;
            decimal TotBalQtyQty = 0;
            decimal TotAmount = 0;

            decimal GrandOpBal = 0;
            decimal GrandIssuedQty = 0;
            decimal GrandRecQtyQty = 0;
            decimal GrandShrinkQty = 0;
            decimal GrandBalQtyQty = 0;
            decimal GrandAmount = 0;
            string PartyName = "";
            int count = 0;
            foreach (DataRow dtrow in dt.Rows)
            {
                if (PartyName != dtrow["billin"].ToString())
                {
                    if (count != 0)
                    {
                        StrRep.Append("<tr style='border-top: 2px solid black;border-bottom: 2px solid;black;background-color: #d5d5d5;'>");
                        StrRep.Append("<td class='TRGroupHead'>Total</td>");
                        StrRep.Append("<td class='TRGroupTotal'>");
                        StrRep.Append("" + (TotOpBal == 0 ? "" : TotOpBal.ToString()) + "");
                        StrRep.Append(" </td>");

                        StrRep.Append("<td class='TRGroupTotal'>" + (TotIssuedQty == 0 ? "" : TotIssuedQty.ToString()) + "</td>");
                        StrRep.Append("<td class='TRGroupTotal'>" + (TotRecQtyQty == 0 ? "" : TotRecQtyQty.ToString()) + "</td>");
                        StrRep.Append("<td class='TRGroupTotal'>" + (TotShrinkQty == 0 ? "" : TotShrinkQty.ToString()) + "</td>");//Shrink
                        StrRep.Append("<td class='TRGroupTotal'>" + (TotBalQtyQty == 0 ? "" : TotBalQtyQty.ToString()) + "</td>");
                        StrRep.Append("<td class='TRGroupTotal'></td>");
                        StrRep.Append("<td class='TRGroupTotal'></td>");
                        StrRep.Append("<td class='TRGroupTotal'>" + (TotAmount == 0 ? "" : TotAmount.ToString()) + "</td>");
                        StrRep.Append("</tr>");

                        GrandOpBal = GrandOpBal + TotOpBal;
                        GrandIssuedQty = GrandIssuedQty + TotIssuedQty;
                        GrandRecQtyQty = GrandRecQtyQty + TotRecQtyQty;
                        GrandShrinkQty = GrandShrinkQty + TotShrinkQty;
                        GrandBalQtyQty = GrandBalQtyQty + TotBalQtyQty;
                        GrandAmount = GrandAmount + TotAmount;

                    }

                    StrRep.Append("<tr>");
                    StrRep.Append("<td class='TRGroup' colspan='8'>" + dtrow["billin"].ToString() + "</td>");
                    StrRep.Append("</tr>");

                    TotOpBal = 0;
                    TotIssuedQty = 0;
                    TotRecQtyQty = 0;
                    TotShrinkQty = 0;
                    TotBalQtyQty = 0;
                    TotAmount = 0;
                    PartyName = dtrow["billin"].ToString();

                }

                StrRep.Append("<tr>");
                StrRep.Append("<td class='TdLeft' style='width:300px' ");

                StrRep.Append("onclick='OpenDetailPop(\"" + result[0].Key_Number + "\",\"" + dtrow["PO_No"].ToString() + "\",\"" + NewGroup + "\"," + dtrow["Vendor"].ToString() + "," + dtrow["FabricId"].ToString() + "");
                if (dtrow["Process"].ToString() == "" && result[0].Process == "")
                    StrRep.Append("," + dtrow["QualityId"].ToString() + ",\"\")'>");
                else
                {
                    var Process = result[0].Process;
                    if (Process == "")
                        Process = dtrow["Process"].ToString();
                    StrRep.Append("," + dtrow["QualityId"].ToString() + ",\"" + Process + "\")'>");
                }

                StrRep.Append("<a href='JavaScript:Void(0);'>" + dtrow["ItemDesc"].ToString() + "</a></td>");
                StrRep.Append("<td class='TdRight' style='width:80px'>");

                //StrRep.Append("onclick='OpenDetailPop(\"" + NewGroup + "\"," + dtrow["Vendor"].ToString() + "," + dtrow["FabricId"].ToString() + "");
                //if (dtrow["Process"].ToString() == "")
                //    StrRep.Append("," + dtrow["QualityId"].ToString() + ",\"\")'>");
                //else
                //    StrRep.Append("," + dtrow["QualityId"].ToString() + ",\"" + dtrow["Process"].ToString() + "\")'>");
                // StrRep.Append("<a href='JavaScript:Void(0);'>" + (dtrow["OPQty"].ToString() == "0" ? "" : dtrow["OPQty"].ToString()) + "</a></td>");

                StrRep.Append("" + (double.Parse(dtrow["OPQty"].ToString()) == 0 ? "" : dtrow["OPQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:80px'>" + (double.Parse(dtrow["IssuedQty"].ToString()) == 0 ? "" : dtrow["IssuedQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:80px'>" + (double.Parse(dtrow["RecQty"].ToString()) == 0 ? "" : dtrow["RecQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:80px'>" + (double.Parse(dtrow["Shrink_Qty"].ToString()) == 0 ? "" : dtrow["Shrink_Qty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:80px'>" + (double.Parse(dtrow["BalQty"].ToString()) == 0 ? "" : dtrow["BalQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdLeft' style='width:20px'>" + dtrow["Units"].ToString() + "</td>");
                StrRep.Append("<td class='TdRight' style='width:20px'>" + (double.Parse(dtrow["Rate"].ToString()) == 0 ? "" : dtrow["Rate"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:20px'>" + (double.Parse(dtrow["Amount"].ToString()) == 0 ? "" : dtrow["Amount"].ToString()) + "</td>");
                StrRep.Append("</tr>");

                TotOpBal += decimal.Parse(dtrow["OPQty"].ToString() == "" ? "0" : dtrow["OPQty"].ToString());
                TotIssuedQty += decimal.Parse(dtrow["IssuedQty"].ToString() == "" ? "0" : dtrow["IssuedQty"].ToString());
                TotRecQtyQty += decimal.Parse(dtrow["RecQty"].ToString() == "" ? "0" : dtrow["RecQty"].ToString());
                TotShrinkQty += decimal.Parse(dtrow["Shrink_Qty"].ToString() == "" ? "0" : dtrow["Shrink_Qty"].ToString());
                TotBalQtyQty += decimal.Parse(dtrow["BalQty"].ToString() == "" ? "0" : dtrow["BalQty"].ToString());
                TotAmount += decimal.Parse(dtrow["Amount"].ToString() == "" ? "0" : dtrow["Amount"].ToString());
                count += 1;
            }

            if ((count) == dt.Rows.Count)
            {
                StrRep.Append("<tr style='border-top: 2px solid black;border-bottom: 2px solid;black;background-color: #d5d5d5;'>");

                StrRep.Append("<td class='TRGroupHead'>Total</td>");
                StrRep.Append("<td class='TRGroupTotal'>" + (TotOpBal == 0 ? "" : TotOpBal.ToString()) + "</td>");
                StrRep.Append("<td class='TRGroupTotal'>" + (TotIssuedQty == 0 ? "" : TotIssuedQty.ToString()) + "</td>");
                StrRep.Append("<td class='TRGroupTotal'>" + (TotRecQtyQty == 0 ? "" : TotRecQtyQty.ToString()) + "</td>");
                StrRep.Append("<td class='TRGroupTotal'>" + (TotShrinkQty == 0 ? "" : TotShrinkQty.ToString()) + "</td>");//Shrink Qty

                StrRep.Append("<td class='TRGroupTotal'>" + (TotBalQtyQty == 0 ? "" : TotBalQtyQty.ToString()) + "</td>");
                StrRep.Append("<td class='TRGroupTotal'></td>");
                StrRep.Append("<td class='TRGroupTotal'></td>");
                StrRep.Append("<td class='TRGroupTotal'>" + (TotAmount == 0 ? "" : TotAmount.ToString()) + "</td>");
                StrRep.Append("</tr>");

                GrandOpBal = GrandOpBal + TotOpBal;
                GrandIssuedQty = GrandIssuedQty + TotIssuedQty;
                GrandRecQtyQty = GrandRecQtyQty + TotRecQtyQty;
                GrandShrinkQty = GrandShrinkQty + TotShrinkQty;
                GrandBalQtyQty = GrandBalQtyQty + TotBalQtyQty;
                GrandAmount = GrandAmount + TotAmount;

            }

            StrRep.Append("<tr style='border-top: 2px solid black;border-bottom: 2px solid;black;background-color: #d5d5d5;'>");

            StrRep.Append("<td class='TRGroupHead'>Grand Total</td>");
            StrRep.Append("<td class='TRGroupTotal'>" + (GrandOpBal == 0 ? "" : GrandOpBal.ToString()) + "</td>");
            StrRep.Append("<td class='TRGroupTotal'>" + (GrandIssuedQty == 0 ? "" : GrandIssuedQty.ToString()) + "</td>");
            StrRep.Append("<td class='TRGroupTotal'>" + (GrandRecQtyQty == 0 ? "" : GrandRecQtyQty.ToString()) + "</td>");
            StrRep.Append("<td class='TRGroupTotal'>" + (GrandShrinkQty == 0 ? "" : GrandShrinkQty.ToString()) + "</td>");//Shrink Qty

            StrRep.Append("<td class='TRGroupTotal'>" + (GrandBalQtyQty == 0 ? "" : GrandBalQtyQty.ToString()) + "</td>");
            StrRep.Append("<td class='TRGroupTotal'></td>");
            StrRep.Append("<td class='TRGroupTotal'></td>");
            StrRep.Append("<td class='TRGroupTotal'>" + (GrandAmount == 0 ? "" : GrandAmount.ToString()) + "</td>");
            StrRep.Append("</tr>");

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

            string str = "ol_SPBindFabricLedger " + result[0].Type + ",'" + result[0].FromDate + "','" + result[0].ToDate + "','" + result[0].GroupBy + "'";
            str += "  ,'" + result[0].Party + "','" + result[0].Fabric + "','" + result[0].Quality + "'";
            str += "  ,'" + result[0].Process + "','" + result[0].CompCode + "'";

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
