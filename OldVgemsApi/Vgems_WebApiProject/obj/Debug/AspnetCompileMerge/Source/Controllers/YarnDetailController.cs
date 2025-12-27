using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;
using Vgems_WebApi.Models;
using System.Web.Script.Serialization;

namespace Vgems_WebApi.Controllers
{
    public class YarnDetailController : ApiController
    {
        [HttpGet]
        public string BindReportDetail(string modalArr)
        {
            System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
            var result = js.Deserialize<List<Fabric_Yarn_Ledger>>(modalArr);

            DataSet ds = new DataSet();

            string str = "ol_SPBindYarnLedger 5,'" + result[0].FromDate + "','" + result[0].ToDate + "','" + result[0].GroupBy + "'";
            str += "  ,'" + result[0].Party + "','" + result[0].Fabric + "','" + result[0].Quality + "'";
            str += "  ,'" + result[0].Process + "','" + result[0].CompCode + "','" + result[0].WithZero + "'";
            str += "  ,'" + result[0].PO_No + "','" + result[0].SortPONo + "','" + result[0].Key_Number + "'";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            StringBuilder StrRep = new StringBuilder();

            StrRep.Append("<table width='100%'  border='0' cellspacing='0' cellpadding='0'  class='table'>");

            StrRep.Append("<tr style='height:25px;'>");
            StrRep.Append("<td style='font-size:15px;font-weight:bold' colspan='2'>" + ds.Tables[3].Rows[0]["HeaderName"].ToString() + "</td>");
            StrRep.Append("</tr>");

            StrRep.Append("<tr style='height:25px;'>");
            StrRep.Append("<td style='font-size:13px;font-weight:bold' colspan='2'><label id='LblVendor'>" + ds.Tables[3].Rows[0]["VendorName"].ToString() + "</label></td>");
            //StrRep.Append("<td style='font-size:13px;font-weight:bold' colspan='2'>" + ds.Tables[3].Rows[0]["VendorName"].ToString() + "</td>");
            StrRep.Append("</tr>");
            StrRep.Append("<tr style='height:25px;'>");
            StrRep.Append("<td style='font-size:12px;font-weight:bold'>" + ds.Tables[3].Rows[0]["ItemDesc"].ToString() + "</td>");

            StrRep.Append("<td style='font-size:12px;font-weight:bold;text-align:right'> From " + result[0].FromDate + " to " + result[0].ToDate + "</td>");
            StrRep.Append("</tr>");

            StrRep.Append("</table>");

            StrRep.Append("<table width='100%'  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' class='table'>");

            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;height:25px;'>");
            StrRep.Append("<td colspan='2' class='TdLeftHeader'>G.R /CHALLAN</td>");
            StrRep.Append("<td class='TdLeftHeader'>Po/Bill<br />Invoice No </td>");
            StrRep.Append("<td class='TdLeftHeader'>Yarn</td>");
            StrRep.Append("<td class='TdLeftHeader'>Print/Color</td>");
            StrRep.Append("<td class='TdLeftHeader'>Construct</td>");
            StrRep.Append("<td class='TdLeftHeader'>Process</td>");
            StrRep.Append("<td colspan='2' class='TdCenterHeader'>Issue</td>");
            StrRep.Append("<td colspan='4' class='TdCenterHeader'>Receipt/Yarn Used</td>");
            StrRep.Append("<td class='TdRightHeader'>Net Qty.</td>");
            StrRep.Append("<td class='TdRightHeader'>Running <br/> Balance</td>");
            StrRep.Append("</tr>");

            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;height:25px;'>");
            StrRep.Append("<td rowspan='2' class='TdLeftHeader'>No.</td>");
            StrRep.Append("<td rowspan='2' class='TdLeftHeader'>Date</td>");
            StrRep.Append("<td rowspan='2' class='TdLeftHeader'>&nbsp;</td>");
            StrRep.Append("<td rowspan='2' class='TdLeftHeader'>&nbsp;</td>");
            StrRep.Append("<td rowspan='2' class='TdLeftHeader'>&nbsp;</td>");
            StrRep.Append("<td rowspan='2' class='TdLeftHeader'>&nbsp;</td>");
            StrRep.Append(" <td rowspan='2' class='TdLeftHeader'>&nbsp;</td>");
            StrRep.Append("<td rowspan='2' class='TdRightHeader'>(IN KGS.)</td>");
            StrRep.Append("<td rowspan='2' class='TdRightHeader'>LOSS</td>");
            StrRep.Append("<td rowspan='2' class='TdRightHeader'>(IN KGS.)</td>");
            StrRep.Append("<td rowspan=2' class='TdRightHeader'>YARN(%)</td>");
            StrRep.Append("<td colspan='2' class='TdCenterHeader'>Loss</td>");
            StrRep.Append("<td rowspan='2' class='TdRightHeader'>(IN KGS.)</td>");
            StrRep.Append("<td rowspan='2' class='TdRightHeader'>(IN KGS.)</td>");
            StrRep.Append("</tr>");

            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;height:25px;'>");
            StrRep.Append("<td class='TdRightHeader'>%</td>");
            StrRep.Append("<td class='TdRightHeader'>Qty</td>");
            StrRep.Append("</tr>");

            StrRep.Append("<tr>");
            StrRep.Append("<td colspan='12' style='border:0;text-align:center;font-weight:bold;font-size:13px;'>Opening Balance</td>");
            StrRep.Append("<td style='border:0;' class='TdRightHeader'>" + (double.Parse(ds.Tables[4].Rows[0]["OPQty"].ToString()) == 0 ? "Nill" : ds.Tables[4].Rows[0]["OPQty"].ToString()) + "</td>");
            StrRep.Append("<td style='border:0px;'></td>");
            StrRep.Append("</tr>");

            decimal RunQty = decimal.Parse(ds.Tables[4].Rows[0]["OPQty"].ToString());

            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                RunQty += Convert.ToDecimal(dtrow["IssuedQty"].ToString()) - Convert.ToDecimal(dtrow["NetQty"].ToString());

                StrRep.Append("<tr>");
                StrRep.Append("<td class='TdLeft' style='width:60px;min-width:50px;'>" + dtrow["grn_no"].ToString() + "<br/>" + dtrow["Write_ChallanNo"].ToString() + "</td>");
                StrRep.Append("<td class='TdLeft' style='width:60px;min-width:50px;'>" + dtrow["grn_dt"].ToString() + "</td>");
                StrRep.Append("<td class='TdLeft' style='width:60px;min-width:50px;'>" + dtrow["PO_No"].ToString() + "<br/>" + dtrow["InvoiceNO"].ToString() + "</td>");
                StrRep.Append("<td class='TdLeft' style='width:130px;min-width:120px;'>" + dtrow["Show_fabric"].ToString() + "</td>");
                StrRep.Append("<td class='TdLeft' style='width:80px;min-width:70px;'>" + dtrow["Show_Print"].ToString() + "<br/>" + dtrow["Show_Colour"].ToString() + "</td>");
                StrRep.Append("<td class='TdLeft' style='width:120px;min-width:115px;white-space:nowrap'>" + dtrow["Show_Quality"].ToString() + "</td>");
                StrRep.Append("<td class='TdLeft' style='width:80px;min-width:70px;'>" + dtrow["Process"].ToString() + " <br/><span style='font-size:10px;'>" + dtrow["Status2"].ToString() + "</span> </td>");

                string convUnit ="";
                if (dtrow["Conv"].ToString() != "" )
                    if (float.Parse(dtrow["Conv"].ToString()) > 1 )
                    convUnit = " <br/><span style='font-size:8px;'>" + dtrow["PUnitS"].ToString() + " @" + dtrow["Conv"].ToString() + "</span>";

                StrRep.Append("<td class='TdRight' style='width:50px;min-width:40px;'>" + (double.Parse(dtrow["IssuedQty"].ToString()) == 0 ? "" : dtrow["IssuedQty"].ToString()) + convUnit +"</td>");
                StrRep.Append("<td class='TdRight' style='width:50px;min-width:40px;'>" + (double.Parse(dtrow["LDiff"].ToString()) == 0 ? "" : dtrow["LDiff"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:50px;min-width:40px;'>" + (double.Parse(dtrow["RecQty"].ToString()) == 0 ? "" : dtrow["RecQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:50px;min-width:40px;'>" + (double.Parse(dtrow["ord_qty_per"].ToString()) == 0 ? "" : dtrow["ord_qty_per"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:50px;min-width:40px'>" + (double.Parse(dtrow["shr_per"].ToString()) == 0 ? dtrow["Chk_Shrink_per"].ToString() : dtrow["shr_per"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:50px;min-width:40px;'>" + (double.Parse(dtrow["Shrink_Qty"].ToString()) == 0 ? "" : dtrow["Shrink_Qty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:50px;min-width:40px;'>" + (double.Parse(dtrow["NetQty"].ToString()) == 0 ? "" : dtrow["NetQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:50px;min-width:40px;'>" + (RunQty == 0 ? "" : RunQty.ToString()) + "</td>");
                StrRep.Append("</tr>");


            }


            StrRep.Append("</table>");

            StrRep.Append("<br/>");
            StrRep.Append("<table width='100%' border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' class='table'>");
            StrRep.Append("<tr>");
            StrRep.Append("<td colspan='9' style='border:0;font-style:italic' class='TdLeftHeader'>Summary (Yarn &amp; Quality)</td>");
            StrRep.Append("<td style='border:0' class='TdCenterHeader'>&nbsp;</td>");
            StrRep.Append("</tr>");
            //StrRep.Append("<tr>");
            //StrRep.Append("<td colspan='9' style='border:0;font-style:italic' class='TdLeftHeader'>Fabric :28`S cotton YARN</td>");
            //StrRep.Append("<td style='border:0' class='TdCenterHeader'>&nbsp;</td>");
            //StrRep.Append("</tr>");
            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;height:25px;'>");
            StrRep.Append("<td  rowspan='2' class='TdLeftHeader'>Yarn &amp; Construct</td>");
            StrRep.Append("<td rowspan='2' class='TdRightHeader'>Opening<br />Balance</td>");
            StrRep.Append("<td  rowspan='2' class='TdRightHeader'>Issue</td>");
            StrRep.Append("<td  rowspan='2' class='TdRightHeader'>L.Diff/Loss</td>");
            StrRep.Append("<td  rowspan='2'class='TdRightHeader'>Grand Total</td>");
            StrRep.Append("<td  rowspan='2' class='TdRightHeader'>Receipt/Yarn Used</td>");
            StrRep.Append("<td colspan='2' class='TdCenterHeader'>Loss</td>");
            StrRep.Append("<td rowspan='2' class='TdRightHeader'>Net Receipt</td>");
            StrRep.Append("<td  rowspan='2' class='TdRightHeader'>Closing Balance</td>");
            StrRep.Append("</tr>");
            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;height:25px;'>");
            StrRep.Append("<td class='TdRightHeader'>%</td>");
            StrRep.Append("<td class='TdRightHeader'>Qty</td>");
            StrRep.Append("</tr>");
            //Fabric Quality Wise
            Decimal GrandTotal = 0;
            decimal TotOpQty = 0;
            decimal TotIssQty = 0;
            decimal TotRecQty = 0;
            decimal TotShrinkQty = 0;
            decimal TotNetQty = 0;
            decimal TotCloseBalQty = 0;
            decimal TotGrandTotal = 0;

            foreach (DataRow dtrow in ds.Tables[1].Rows)
            {
                GrandTotal = 0;
                GrandTotal += Convert.ToDecimal(dtrow["IssuedQty"].ToString());

                TotGrandTotal += GrandTotal;

                TotOpQty += Convert.ToDecimal(dtrow["OPQty"].ToString());
                TotIssQty += Convert.ToDecimal(dtrow["IssuedQty"].ToString());
                TotRecQty += Convert.ToDecimal(dtrow["RecQty"].ToString());
                TotShrinkQty += Convert.ToDecimal(dtrow["Shrink_Qty"].ToString());
                TotNetQty += Convert.ToDecimal(dtrow["NetQty"].ToString());
                TotCloseBalQty += Convert.ToDecimal(dtrow["BalQty"].ToString());

                string ShrPer = (double.Parse(dtrow["shr_per"].ToString()) == 0 ? dtrow["Chk_Shrink_per"].ToString() : dtrow["shr_per"].ToString());
                if (ShrPer != "")
                {
                    ShrPer = ShrPer + (ShrPer == "No shrinkage" ? "" : "%");
                }
                else
                    ShrPer = "";

                StrRep.Append("<tr>");
                StrRep.Append("<td  class='TdLeft' style='width:285px;min-width:80px;'>" + dtrow["ItemDesc"].ToString() + " " + ShrPer + "  </td>");
                StrRep.Append("<td  class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(dtrow["OPQty"].ToString()) == 0 ? "" : dtrow["OPQty"].ToString()) + "</td>");
                StrRep.Append("<td  class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(dtrow["IssuedQty"].ToString()) == 0 ? "" : dtrow["IssuedQty"].ToString()) + "</td>");
                StrRep.Append("<td  class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(dtrow["LDiff"].ToString()) == 0 ? "" : dtrow["LDiff"].ToString()) + "</td>");
                StrRep.Append("<td  class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(GrandTotal.ToString()) == 0 ? "" : GrandTotal.ToString()) + "</td>");
                StrRep.Append("<td  class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(dtrow["RecQty"].ToString()) == 0 ? "" : dtrow["RecQty"].ToString()) + "</td>");
                StrRep.Append("<td  class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(dtrow["shr_per"].ToString()) == 0 ? dtrow["Chk_Shrink_per"].ToString() : dtrow["shr_per"].ToString()) + "</td>");
                StrRep.Append("<td  class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(dtrow["Shrink_Qty"].ToString()) == 0 ? "" : dtrow["Shrink_Qty"].ToString()) + "</td>");
                StrRep.Append("<td  class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(dtrow["NetQty"].ToString()) == 0 ? "" : dtrow["NetQty"].ToString()) + "</td>");
                StrRep.Append("<td  class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(dtrow["BalQty"].ToString()) == 0 ? "" : dtrow["BalQty"].ToString()) + "</td>");
                StrRep.Append("</tr>");
            }

            StrRep.Append("<tr style='border-top: 2px solid black;border-bottom: 2px solid;black;background-color: #d5d5d5;'>");
            StrRep.Append("<td class='TdLeft' style='width:80px;min-width:80px;'>Grand Total</td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (TotOpQty == 0 ? "" : TotOpQty.ToString()) + "</td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (TotIssQty == 0 ? "" : TotIssQty.ToString()) + "</td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'></td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (TotGrandTotal == 0 ? "" : TotGrandTotal.ToString()) + "</td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (TotRecQty == 0 ? "" : TotRecQty.ToString()) + "</td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'></td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (TotShrinkQty == 0 ? "" : TotShrinkQty.ToString()) + "</td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (TotNetQty == 0 ? "" : TotNetQty.ToString()) + "</td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (TotCloseBalQty == 0 ? "" : TotCloseBalQty.ToString()) + "</td>");
            StrRep.Append("</tr>");

            StrRep.Append("</table>");


            StrRep.Append("<br/>");
            StrRep.Append("<table width='100%' border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' class='table'>");
            StrRep.Append("<tr>");
            StrRep.Append("<td colspan='9' style='border:0;font-style:italic' class='TdLeftHeader'>Summary (Process)</td>");
            StrRep.Append("<td style='border:0' class='TdCenterHeader'>&nbsp;</td>");
            StrRep.Append("</tr>");
            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;height:25px;'>");
            StrRep.Append("<td  rowspan='2' class='TdLeftHeader'>Process</td>");
            StrRep.Append("<td rowspan='2' class='TdRightHeader'>Opening<br />Balance</td>");
            StrRep.Append("<td  rowspan='2' class='TdRightHeader'>Issues</td>");
            StrRep.Append("<td  rowspan='2' class='TdRightHeader'>L.Diff/Loss</td>");
            StrRep.Append("<td  rowspan='2'class='TdRightHeader'>Grand Total</td>");
            StrRep.Append("<td  rowspan='2' class='TdRightHeader'>Receipt</td>");
            StrRep.Append("<td colspan='2' class='TdCenterHeader'>Loss</td>");
            StrRep.Append("<td rowspan='2' class='TdRightHeader'>Net Receipt</td>");
            StrRep.Append("<td  rowspan='2' class='TdRightHeader'>Closing Balance</td>");
            StrRep.Append("</tr>");
            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;height:25px;'>");
            StrRep.Append("<td class='TdRightHeader'>%</td>");
            StrRep.Append("<td class='TdRightHeader'>Qty</td>");
            //Sumary

            StrRep.Append("</tr>");

            TotOpQty = 0;
            TotIssQty = 0;
            TotRecQty = 0;
            TotShrinkQty = 0;
            TotNetQty = 0;
            TotCloseBalQty = 0;
            TotGrandTotal = 0;


            foreach (DataRow dtrow in ds.Tables[2].Rows)
            {
                GrandTotal = 0;
                GrandTotal += Convert.ToDecimal(dtrow["IssuedQty"].ToString());

                TotGrandTotal += GrandTotal;

                TotOpQty += Convert.ToDecimal(dtrow["OPQty"].ToString());
                TotIssQty += Convert.ToDecimal(dtrow["IssuedQty"].ToString());
                TotRecQty += Convert.ToDecimal(dtrow["RecQty"].ToString());
                TotShrinkQty += Convert.ToDecimal(dtrow["Shrink_Qty"].ToString());
                TotNetQty += Convert.ToDecimal(dtrow["NetQty"].ToString());
                TotCloseBalQty += Convert.ToDecimal(dtrow["BalQty"].ToString());

                StrRep.Append("<tr>");
                StrRep.Append("<td class='TdLeft' style='width:285px;min-width:80px;'>" + dtrow["Process"].ToString() + "  <span style='font-size:10px;'>" + dtrow["Status2"].ToString() + "</span> </td>");
                StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(dtrow["OPQty"].ToString()) == 0 ? "" : dtrow["OPQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(dtrow["IssuedQty"].ToString()) == 0 ? "" : dtrow["IssuedQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(dtrow["LDiff"].ToString()) == 0 ? "" : dtrow["LDiff"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(GrandTotal.ToString()) == 0 ? "" : GrandTotal.ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(dtrow["RecQty"].ToString()) == 0 ? "" : dtrow["RecQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(dtrow["shr_per"].ToString()) == 0 ? dtrow["Chk_Shrink_per"].ToString() : dtrow["shr_per"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(dtrow["Shrink_Qty"].ToString()) == 0 ? "" : dtrow["Shrink_Qty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(dtrow["NetQty"].ToString()) == 0 ? "" : dtrow["NetQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(dtrow["BalQty"].ToString()) == 0 ? "" : dtrow["BalQty"].ToString()) + "</td>");
                StrRep.Append("</tr>");
            }

            StrRep.Append("<tr style='border-top: 2px solid black;border-bottom: 2px solid;black;background-color: #d5d5d5;'>");
            StrRep.Append("<td class='TdLeft' style='width:80px;min-width:80px;'>Grand Total</td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(TotOpQty.ToString()) == 0 ? "" : TotOpQty.ToString()) + "</td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(TotIssQty.ToString()) == 0 ? "" : TotIssQty.ToString()) + "</td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'></td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(TotGrandTotal.ToString()) == 0 ? "" : TotGrandTotal.ToString()) + "</td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(TotRecQty.ToString()) == 0 ? "" : TotRecQty.ToString()) + "</td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'></td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(TotShrinkQty.ToString()) == 0 ? "" : TotShrinkQty.ToString()) + "</td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(TotNetQty.ToString()) == 0 ? "" : TotNetQty.ToString()) + "</td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(TotCloseBalQty.ToString()) == 0 ? "" : TotCloseBalQty.ToString()) + "</td>");
            StrRep.Append("</tr>");

            StrRep.Append("</table>");

            return StrRep.ToString();

        }
    }
}
