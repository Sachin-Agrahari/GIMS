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
    public class ProcessStockController : ApiController
    {
        NumberFormatter NumObj = new NumberFormatter();

        [HttpGet]
        public string BindReport(string modal)
        {
            System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
            var result = js.Deserialize<List<Fabric_Yarn_Ledger>>(modal);
            DataTable dt = new DataTable();

            string str = "ol_SPBindProcessStockLedger 0,'" + result[0].FromDate + "','" + result[0].ToDate + "','" + result[0].GroupBy + "'";
            str += "  ,'" + result[0].ItemType + "','" + result[0].Fabric + "','" + result[0].Quality + "'";
            str += "  ,'" + result[0].Process + "','" + result[0].CompCode + "','" + result[0].WithZero + "','" + result[0].Status + "'";
            str += "  ,'" + result[0].WithoutLiability + "','" + result[0].Key_Number + "','" + result[0].Liability + "','" + result[0].PartyType + "'";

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
            int CountCol = 0;

            StringBuilder StrRep = new StringBuilder();
            StrRep.Append("<table id='TblMain1' width='100%' border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' class='table' >");
            StrRep.Append("<thead>");


            if (dt.Rows.Count > 0)
            {
                StrRep.Append("<tr id='TrHeading1' style='display:none'>");
                StrRep.Append("<th class='TRGroup' colspan='Colheader1' style='text-align:center'> ");

                StrRep.Append("<span style='font-weight:bold;font-size:15px'>" + dt.Rows[0]["HeaderName"].ToString()
                    + "<br/> <span style='font-size:10px'>" + dt.Rows[0]["HeaderName1"].ToString() + "</span></span> ");

                StrRep.Append(" <span style='float: right !important;margin-left: 420px;position: absolute;'> " + Statusname + "</span></th>");

                ///////////////////////

                StrRep.Append("<th class='TRGroupHead' style='display:none'></th>");
                StrRep.Append("<th class='TRGroupHead' style='display:none'></th>");
                StrRep.Append("<th class='TRGroupHead' style='display:none'></th>");
                StrRep.Append("<th class='TRGroupHead' style='display:none'></th>");
                StrRep.Append("<th class='TRGroupHead' style='display:none'></th>");
                StrRep.Append("<th class='TRGroupHead' style='display:none'></th>");

                if (result[0].GroupBy != "Fabric,Process")
                {
                    StrRep.Append("<th class='TRGroupHead' style='display:none'></th>");
                    StrRep.Append("<th class='TRGroupHead' style='display:none'></th>");
                }
                else
                {
                    StrRep.Append("<th class='TRGroupHead' style='display:none'></th>");
                }

                if (dt.Columns.Contains("Style"))
                {
                    StrRep.Append("<th class='TdLeftHeader' style='display:none'></th>");
                }

                if (dt.Columns.Contains("Width"))
                {
                    StrRep.Append("<th class='TdLeftHeader' style='display:none'></th>");

                }

                //    /////////////////////
                StrRep.Append("</tr>");
            }

            StrRep.Append("<tr id='TrHeading2' style='display:none'>");
            StrRep.Append("<th class='TRGroup' colspan='Colheader2'  style='text-align:center'> <h4 >");
            StrRep.Append("Stock Statement of Process Fabric as on " + result[0].ToDate + "</h4></th>");

            /////////////////////

            StrRep.Append("<th class='TRGroupHead' style='display:none'></th>");
            StrRep.Append("<th class='TRGroupHead' style='display:none'></th>");
            StrRep.Append("<th class='TRGroupHead' style='display:none'></th>");
            StrRep.Append("<th class='TRGroupHead' style='display:none'></th>");
            StrRep.Append("<th class='TRGroupHead' style='display:none'></th>");
            StrRep.Append("<th class='TRGroupHead' style='display:none'></th>");


            if (result[0].GroupBy != "Fabric,Process")
            {
                StrRep.Append("<th class='TRGroupHead' style='display:none'></th>");
                StrRep.Append("<th class='TRGroupHead' style='display:none'></th>");
            }
            else
            {
                StrRep.Append("<th class='TRGroupHead' style='display:none'></th>");
            }

            if (dt.Columns.Contains("Style"))
            {
                StrRep.Append("<th class='TdLeftHeader' style='display:none'></th>");
            }

            if (dt.Columns.Contains("Width"))
            {
                StrRep.Append("<th class='TdLeftHeader' style='display:none'></th>");

            }

            ///////////////////

            StrRep.Append("</tr>");
            StrRep.Append("</thead>");
            StrRep.Append("</table>");

            StrRep.Append("<table id='TblMain' border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' class='table' >");
            StrRep.Append("<thead>");

            StringBuilder strHeaderMain = new StringBuilder();

            strHeaderMain.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
            strHeaderMain.Append("<th class='TdLeftHeader'>DESCRIPTION</th>");
            CountCol += 1;
            if (result[0].GroupBy != "Fabric,Process")
            {
                strHeaderMain.Append("<th class='TdLeftHeader'>Process</th>");
                CountCol += 1;
            }

            if (dt.Columns.Contains("Style"))
            {
                strHeaderMain.Append("<th class='TdLeftHeader'>Buyer</th>");
                strHeaderMain.Append("<th class='TdLeftHeader'>Style</th>");
                CountCol += 2;

            }
            if (dt.Columns.Contains("Width"))
            {
                strHeaderMain.Append("<th class='TdLeftHeader' style='width:20px!important'>Width</th>");
                CountCol += 1;
            }



            strHeaderMain.Append("<th class='TdRightHeader'>Opening Bal</th>");
            CountCol += 1;
            strHeaderMain.Append("<th class='TdRightHeader'>Received</th>");
            CountCol += 1;
            strHeaderMain.Append("<th class='TdRightHeader'>Issued</th>");
            CountCol += 1;
            strHeaderMain.Append("<th class='TdRightHeader'>Closing Bal</th>");
            CountCol += 1;
            strHeaderMain.Append("<th class='TdLeftHeader' style='width:20px;'>UOM</th>");
            CountCol += 1;
            strHeaderMain.Append("<th class='TdRightHeader'>Rate</th>");
            CountCol += 1;
            strHeaderMain.Append("<th class='TdRightHeader'>Amount</th>");
            CountCol += 1;
            strHeaderMain.Append("</tr>");

            StrRep.Replace("Colheader1", CountCol.ToString(), 0, StrRep.Length);
            StrRep.Replace("Colheader2", CountCol.ToString(), 0, StrRep.Length);

            StrRep.Append(strHeaderMain);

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


            int Itemwidth = 400;
            int count = 0;
            var ProcessName = "";
            StrRep.Append("</thead><tbody>");
            foreach (DataRow dtrow in dt.Rows)
            {

                var NoItem = result[0].GroupBy.Split(',');
                if (NoItem.Length > 2)
                    Itemwidth = 350;

                string Style = "0";
                string Width = "0";
                string Quality = "";
                var ItemName = "";

                if (result[0].GroupBy == "Fabric,Process")
                {
                    if (dtrow["Process"].ToString() != ProcessName)
                    {
                        if (count != 0)
                        {
                            StrRep.Append("<tr style='border-top: 2px solid black;border-bottom: 2px solid;black;'>");

                            if (result[0].GroupBy != "Fabric,Process")
                            {
                                StrRep.Append("<td class='TRGroupTotal'></td>");
                                StrRep.Append("<td class='TRGroupTotal'>Total</td>");
                            }
                            else
                            {
                                StrRep.Append("<td class='TRGroupTotal'>Process Wise Total</td>");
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

                            TotOpBal = 0;
                            TotIssuedQty = 0;
                            TotRecQtyQty = 0;
                            TotBalQtyQty = 0;
                            TotAmount = 0;
                        }

                        StrRep.Append("<tr style='border-top: 2px solid black;border-bottom: 2px solid;black'>");
                        StrRep.Append("<td class='TRGroupHead' style='text-align:left' colspan=" + CountCol + ">" + dtrow["Process"].ToString() + "</td>");
                        StrRep.Append("<td class='TRGroupHead' style='display:none'></td>");
                        StrRep.Append("<td class='TRGroupHead' style='display:none'></td>");
                        StrRep.Append("<td class='TRGroupHead' style='display:none'></td>");
                        StrRep.Append("<td class='TRGroupHead' style='display:none'></td>");
                        StrRep.Append("<td class='TRGroupHead' style='display:none'></td>");
                        StrRep.Append("<td class='TRGroupHead' style='display:none'></td>");

                        if (result[0].GroupBy != "Fabric,Process")
                        {
                            StrRep.Append("<td class='TRGroupHead' style='display:none'></td>");
                            StrRep.Append("<td class='TRGroupHead' style='display:none'>Total</td>");
                        }
                        else
                        {
                            StrRep.Append("<td class='TRGroupHead' style='display:none'>Process Wise Total</td>");
                        }

                        if (dt.Columns.Contains("Style"))
                        {
                            StrRep.Append("<td class='TdLeftHeader' style='display:none'></td>");
                        }

                        if (dt.Columns.Contains("Width"))
                        {
                            StrRep.Append("<td class='TdLeftHeader' style='display:none'></td>");

                        }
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



                var URLPar = "\"" + Style + "\",\"\" , \"" + dtrow["FabricId"].ToString() + "\", \"" + PrintId + "\",  \"" + ColourId + "\", ";
                URLPar += "\"" + Quality + "\" ,\"F\",\"\",0,\"" + dtrow["Process"].ToString() + "\"";
                URLPar += " ,0,\"\" ,\"" + dtrow["units"].ToString() + "\",\"" + Width + "\"";


                StrRep.Append("<tr>");
                StrRep.Append("<td class='TdLeft' style='width:" + Itemwidth + "px' ");

                StrRep.Append("onclick='OpenDetailPop(" + URLPar + ")'>");

                ItemName = dtrow["Fabric"].ToString() + "  " + ItemName;

                StrRep.Append("<a href='JavaScript:Void(0);'>" + ItemName + "</a></td>");
                if (result[0].GroupBy != "Fabric,Process")
                {
                    StrRep.Append("<td class='TdLeft'>" + dtrow["Process"].ToString() + "</td>");
                }

                if (dt.Columns.Contains("Style"))
                {
                    StrRep.Append("<td class='TdLeft'>" + dtrow["Buyer"].ToString() + "</td>");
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

            if ((count) == dt.Rows.Count && dt.Rows.Count > 0)
            {
                StrRep.Append("<tr style='border-top: 2px solid black;border-bottom: 2px solid;black;background-color: #d5d5d5;'>");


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

            if (result[0].GroupBy == "Fabric,Process" && dt.Rows.Count > 0)
            {

                StrRep.Append("<tr style='border-top: 2px solid black;border-bottom: 2px solid;black;background-color: #d5d5d5;'>");


                if (result[0].GroupBy != "Fabric,Process")
                {
                    StrRep.Append("<td class='TRGroupHead'></td>");
                }
                StrRep.Append("<td class='TRGroupHead'>Grand Total</td>");


                if (dt.Columns.Contains("Style"))
                {
                    StrRep.Append("<td class='TdLeftHeader'></td>");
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

            StrRep.Append("</tbody></table>");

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
