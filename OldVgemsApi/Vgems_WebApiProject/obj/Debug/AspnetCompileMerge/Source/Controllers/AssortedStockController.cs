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
    public class AssortedStockController : ApiController
    {
        NumberFormatter NumObj = new NumberFormatter();

        [HttpGet]
        public string BindReport(string modal)
        {
            System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
            var result = js.Deserialize<List<Fabric_Yarn_Ledger>>(modal);
            DataTable dt = new DataTable();

            string str = "ol_SPBindAssortedStockLedger 0,'" + result[0].FromDate + "','" + result[0].ToDate + "','" + result[0].GroupBy + "'";
            str += "  ,'" + result[0].ItemType + "','" + result[0].Fabric + "','" + result[0].Quality + "'";
            str += "  ,'" + result[0].Process + "','" + result[0].CompCode + "','" + result[0].WithZero + "','" + result[0].Status + "'";
            str += "  ,'" + result[0].Liability + "'";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            var NewGroup = result[0].GroupBy.Replace("'", "").Replace("+ +", ",").Replace("+", "");
            var Statusname = "";
            if (result[0].Status == "0")
            {
                Statusname = "Shipped";
            }
            if (result[0].Status == "1")
            {
                Statusname = "Un Shipped";
            }

            StringBuilder StrRep = new StringBuilder();
            StrRep.Append("<table  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' class='table G_FixedTableHeader' >");
            StrRep.Append("<thead>");
            if (dt.Rows.Count > 0)
            {
                StrRep.Append("<tr id='TrHeading1' style='display:none'>");
                StrRep.Append("<th class='TRGroup' colspan='11' style='text-align:center'> ");
                StrRep.Append("<span style='font-weight:bold;font-size:15px'>" + dt.Rows[0]["HeaderName"].ToString()
                    + "<br/> <span style='font-size:10px'>" + dt.Rows[0]["HeaderName1"].ToString() + "</span></span> ");

                StrRep.Append(" <span style='float: right !important;margin-left: 420px;position: absolute;'> " + Statusname + "</span></th>");



                StrRep.Append("</tr>");
            }

            StrRep.Append("<tr id='TrHeading2' style='display:none'>");
            StrRep.Append("<th class='TRGroup' colspan='11' style='text-align:center'> <h4 >");
            StrRep.Append("Stock Statement of Assorted Fabric as on " + result[0].ToDate + "</h4></th>");
            StrRep.Append("</tr>");



            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
            StrRep.Append("<th class='TdLeftHeader'>Premises</th>");
            StrRep.Append("<th class='TdLeftHeader'>DESCRIPTION</th>");
            if (result[0].GroupBy != "Fabric,Process")
            {
                StrRep.Append("<th class='TdLeftHeader'>Process</th>");
            }

            if (dt.Columns.Contains("Style"))
            {
                StrRep.Append("<th class='TdLeftHeader'>Style</th>");
            }
            if (dt.Columns.Contains("Width"))
            {
                StrRep.Append("<th class='TdLeftHeader' style='width:20px!important'>Width</th>");
            }


            StrRep.Append("<th class='TdRightHeader'>Opening Bal</th>");
            StrRep.Append("<th class='TdRightHeader'>Received</th>");
            StrRep.Append("<th class='TdRightHeader'>Issued</th>");
            StrRep.Append("<th class='TdRightHeader'>Closing Bal</th>");
            StrRep.Append("<th class='TdLeftHeader' style='width:20px;'>UOM</th>");
            StrRep.Append("<th class='TdRightHeader'>Rate</th>");
            StrRep.Append("<th class='TdRightHeader'>Amount</th>");
            StrRep.Append("</tr>");
            StrRep.Append("</thead>");


            decimal TotOpBal = 0;
            decimal TotIssuedQty = 0;
            decimal TotRecQtyQty = 0;
            decimal TotBalQtyQty = 0;
            decimal TotAmount = 0;

            decimal GTotOpBal = 0;
            decimal GTotIssuedQty = 0;
            decimal GTotRecQtyQty = 0;
            decimal GTotBalQtyQty = 0;
            decimal GTotAmount = 0;

            StrRep.Append("<tbody>");
            int Itemwidth = 400;
            int count = 0;
            var ProcessName = "";
            foreach (DataRow dtrow in dt.Rows)
            {

                var NoItem = result[0].GroupBy.Split(',');
                if (NoItem.Length > 2)
                    Itemwidth = 350;

                string Style = "0";
                string Width = "0";
                string Quality = "0";
                var ItemName = "";

                if (result[0].GroupBy == "Fabric,Process")
                {
                    if (dtrow["Process"].ToString() != ProcessName)
                    {
                        if (count != 0)
                        {
                            StrRep.Append("<tr style='border-top: 2px solid black;border-bottom: 2px solid;black;'>");


                            StrRep.Append("<td></td>");
                            if (result[0].GroupBy != "Fabric,Process")
                            {
                                StrRep.Append("<td class='TRGroupHead'></td>");
                                StrRep.Append("<td class='TRGroupHead'>Total</td>");
                            }
                            else
                            {
                                StrRep.Append("<td class='TRGroupHead'>Process Wise Total</td>");
                            }

                            if (dt.Columns.Contains("Style"))
                            {
                                StrRep.Append("<td class='TdLeftHeader'></td>");
                            }

                            if (dt.Columns.Contains("Width"))
                            {
                                StrRep.Append("<td class='TdLeftHeader'></td>");

                            }
                            StrRep.Append("<td class='TRGroupTotal'>" + (TotOpBal == 0 ? "" : TotOpBal.ToString()) + "</td>");
                            StrRep.Append("<td class='TRGroupTotal'>" + (TotRecQtyQty == 0 ? "" : TotRecQtyQty.ToString()) + "</td>");
                            StrRep.Append("<td class='TRGroupTotal'>" + (TotIssuedQty == 0 ? "" : TotIssuedQty.ToString()) + "</td>");
                            StrRep.Append("<td class='TRGroupTotal'>" + (TotBalQtyQty == 0 ? "" : TotBalQtyQty.ToString()) + "</td>");
                            StrRep.Append("<td class='TRGroupTotal'></td>");
                            StrRep.Append("<td class='TRGroupTotal'></td>");
                            StrRep.Append("<td class='TRGroupTotal'>" + NumObj.NumberWithAccountFormat(TotAmount.ToString()) + "</td>");
                            //  StrRep.Append("<td class='TRGroupTotal'>" + (TotAmount == 0 ? "" : TotAmount.ToString()) + "</td>");
                            StrRep.Append("</tr>");

                            TotOpBal = 0;
                            TotIssuedQty = 0;
                            TotRecQtyQty = 0;
                            TotBalQtyQty = 0;
                            TotAmount = 0;
                        }

                        StrRep.Append("<tr style='border-top: 2px solid black;border-bottom: 2px solid;black'>");
                        StrRep.Append("<td class='TRGroupHead' colspan='11' style='text-align:left'>" + dtrow["Process"].ToString() + "</td>");
                        StrRep.Append("</tr>");
                        ProcessName = dtrow["Process"].ToString();


                    }
                }

                string PrintId = "0";
                string ColourId = "0";
                if (dt.Columns.Contains("Print"))
                {
                    ItemName += dtrow["Print"].ToString();
                    PrintId = dtrow["PrintId"].ToString();
                }

                if (dt.Columns.Contains("Colour"))
                {
                    ItemName += " " + dtrow["Colour"].ToString();
                    ColourId = dtrow["ColourId"].ToString();
                }
                if (dt.Columns.Contains("Quality"))
                {
                    Quality = (dtrow["QualityId"].ToString() == "0" ? "" : dtrow["QualityId"].ToString());
                    ItemName += " " + dtrow["Quality"].ToString();
                }


                if (dt.Columns.Contains("Style"))
                {
                    Style = dtrow["StyleId"].ToString();
                }

                if (dt.Columns.Contains("Width"))
                {
                    Width = (dtrow["Width"].ToString() == "0" ? "" : dtrow["Width"].ToString());
                }
                if (dtrow["FabricId"].ToString() == "1495")
                {
                    string a = "0";
                }


                var URLPar = "\"" + Style + "\",\"\" , \"" + dtrow["FabricId"].ToString() + "\", \"" + PrintId + "\",  \"" + ColourId + "\", ";
                URLPar += "\"" + Quality + "\" ,\"F\",\"\",0,\"" + dtrow["Process"].ToString() + "\"";
                URLPar += " ,0,\"\" ,\"" + dtrow["units"].ToString() + "\",\"" + Width + "\"";


                StrRep.Append("<tr>");
                StrRep.Append("<td class='TdLeft' style='width:20px'>" + dtrow["Compcode"].ToString() + "</td>");

                StrRep.Append("<td class='TdLeft' style='width:" + Itemwidth + "px' ");

                // StrRep.Append("onclick='OpenDetailPop(" + URLPar + ")'>");
                StrRep.Append(">");
                ItemName = dtrow["Fabric"].ToString() + "  " + ItemName;

                StrRep.Append("" + ItemName + "</td>");
                //StrRep.Append("<a href='JavaScript:Void(0);'>" + ItemName + "</a></td>");
                if (result[0].GroupBy != "Fabric,Process")
                {
                    StrRep.Append("<td class='TdLeft'>" + dtrow["Process"].ToString() + "</td>");
                }

                if (dt.Columns.Contains("Style"))
                {
                    StrRep.Append("<td class='TdLeft'>" + dtrow["Style"].ToString() + "</td>");
                }

                if (dt.Columns.Contains("Width"))
                {
                    StrRep.Append("<td class='TdLeft' style='width:40px;max-width:40px;'>" + (dtrow["Width"].ToString() == "0" ? "" : dtrow["Width"].ToString() + "''") + "</td>");
                }

                StrRep.Append("<td class='TdRight' style='width:80px'>");

                StrRep.Append("" + (double.Parse(dtrow["OPQty"].ToString()) == 0 ? "" : dtrow["OPQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:80px'>" + (double.Parse(dtrow["RecQty"].ToString()) == 0 ? "" : dtrow["RecQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:80px'>" + (double.Parse(dtrow["IssuedQty"].ToString()) == 0 ? "" : dtrow["IssuedQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:80px'>" + (double.Parse(dtrow["BalQty"].ToString()) == 0 ? "" : dtrow["BalQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdLeft' style='width:20px'>" + dtrow["units"].ToString() + "</td>");//Units
                StrRep.Append("<td class='TdRight' style='width:20px'>" + (double.Parse(dtrow["Rate"].ToString()) == 0 ? "" : dtrow["Rate"].ToString()) + "</td>");
                //              StrRep.Append("<td class='TdRight' style='width:20px'>" + (double.Parse(dtrow["Amount"].ToString()) == 0 ? "" : dtrow["Amount"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:20px'>" + NumObj.NumberWithAccountFormat(dtrow["Amount"].ToString()) + "</td>");
                StrRep.Append("</tr>");

                TotOpBal += decimal.Parse(dtrow["OPQty"].ToString() == "" ? "0" : dtrow["OPQty"].ToString());
                TotRecQtyQty += decimal.Parse(dtrow["RecQty"].ToString() == "" ? "0" : dtrow["RecQty"].ToString());
                TotIssuedQty += decimal.Parse(dtrow["IssuedQty"].ToString() == "" ? "0" : dtrow["IssuedQty"].ToString());
                TotBalQtyQty += decimal.Parse(dtrow["BalQty"].ToString() == "" ? "0" : dtrow["BalQty"].ToString());
                TotAmount += decimal.Parse(dtrow["Amount"].ToString() == "" ? "0" : dtrow["Amount"].ToString());

                GTotOpBal += decimal.Parse(dtrow["OPQty"].ToString() == "" ? "0" : dtrow["OPQty"].ToString());
                GTotRecQtyQty += decimal.Parse(dtrow["RecQty"].ToString() == "" ? "0" : dtrow["RecQty"].ToString());
                GTotIssuedQty += decimal.Parse(dtrow["IssuedQty"].ToString() == "" ? "0" : dtrow["IssuedQty"].ToString());
                GTotBalQtyQty += decimal.Parse(dtrow["BalQty"].ToString() == "" ? "0" : dtrow["BalQty"].ToString());
                GTotAmount += decimal.Parse(dtrow["Amount"].ToString() == "" ? "0" : dtrow["Amount"].ToString());


                count += 1;
            }

            if ((count) == dt.Rows.Count)
            {
                StrRep.Append("<tr style='border-top: 2px solid black;border-bottom: 2px solid;black;background-color: #d5d5d5;'>");

                StrRep.Append("<td></td>");

                if (result[0].GroupBy != "Fabric,Process")
                {
                    StrRep.Append("<td class='TRGroupHead'></td>");
                    StrRep.Append("<td class='TRGroupHead'>Total</td>");
                }
                else
                {
                    StrRep.Append("<td class='TRGroupHead'>Process Wise Total</td>");
                }

                if (dt.Columns.Contains("Style"))
                {
                    StrRep.Append("<td class='TdLeftHeader'></td>");
                }

                if (dt.Columns.Contains("Width"))
                {
                    StrRep.Append("<td class='TdLeftHeader'></td>");

                }
                StrRep.Append("<td class='TRGroupTotal'>" + (TotOpBal == 0 ? "" : TotOpBal.ToString()) + "</td>");
                StrRep.Append("<td class='TRGroupTotal'>" + (TotRecQtyQty == 0 ? "" : TotRecQtyQty.ToString()) + "</td>");
                StrRep.Append("<td class='TRGroupTotal'>" + (TotIssuedQty == 0 ? "" : TotIssuedQty.ToString()) + "</td>");
                StrRep.Append("<td class='TRGroupTotal'>" + (TotBalQtyQty == 0 ? "" : TotBalQtyQty.ToString()) + "</td>");
                StrRep.Append("<td class='TRGroupTotal'></td>");
                StrRep.Append("<td class='TRGroupTotal'></td>");
                StrRep.Append("<td class='TRGroupTotal'>" + NumObj.NumberWithAccountFormat(TotAmount.ToString()) + "</td>");
                StrRep.Append("</tr>");

            }

            if (result[0].GroupBy == "Fabric,Process")
            {

                StrRep.Append("<tr style='border-top: 2px solid black;border-bottom: 2px solid;black;background-color: #d5d5d5;'>");

                StrRep.Append("<td></td>");

                if (result[0].GroupBy != "Fabric,Process")
                {
                    StrRep.Append("<td class='TRGroupHead'></td>");
                }
                StrRep.Append("<td class='TRGroupHead'>Grand Total</td>");


                if (dt.Columns.Contains("Style"))
                {
                    StrRep.Append("<td class='TdLeftHeader'></td>");
                }

                if (dt.Columns.Contains("Width"))
                {
                    StrRep.Append("<td class='TdLeftHeader'></td>");

                }
                StrRep.Append("<td class='TRGroupTotal'>" + (GTotOpBal == 0 ? "" : GTotOpBal.ToString()) + "</td>");
                StrRep.Append("<td class='TRGroupTotal'>" + (GTotRecQtyQty == 0 ? "" : GTotRecQtyQty.ToString()) + "</td>");
                StrRep.Append("<td class='TRGroupTotal'>" + (GTotIssuedQty == 0 ? "" : GTotIssuedQty.ToString()) + "</td>");
                StrRep.Append("<td class='TRGroupTotal'>" + (GTotBalQtyQty == 0 ? "" : GTotBalQtyQty.ToString()) + "</td>");
                StrRep.Append("<td class='TRGroupTotal'></td>");
                StrRep.Append("<td class='TRGroupTotal'></td>");
                StrRep.Append("<td class='TRGroupTotal'>" + NumObj.NumberWithAccountFormat(GTotAmount.ToString()) + "</td>");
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