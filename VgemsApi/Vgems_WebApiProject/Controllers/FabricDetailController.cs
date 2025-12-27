using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;
using Vgems_WebApi.Models;

namespace Vgems_WebApi.Controllers
{
    public class FabricDetailController : ApiController
    {
        [HttpGet]
        [Route("api/FabricDetail/BindFabricStockReport")]
        public List<Dictionary<string, object>> BindFabricStockReport(int Type = 5, string fromDate = "", string toDate = "", string key_number = "", int FabricID = 0, int PrintID = 0, int ColourID = 0
            , int QualityID = 0, string GroupStyle="Y")
        {
            List<Premises> details = new List<Premises>();
            DataTable dt = new DataTable();

            string str = string.Empty;
            str = " OL_SpStockReportDetail 0,0,'',0,0,0,0,'5','" + Type + "','RCMAN403','01-Apr-2016','24-Nov-2023','1','','1','','',0,0 ";
            if (fromDate == "" || fromDate == null)
                fromDate = "01-Apr-2016";
            var status = 5;
            if (toDate == "" || toDate == null)
                toDate = DateTime.Now.ToString("dd-MMM-yyy");
            else
            {
                status = 1;
            }
            str = "[Sp_StockReportDetail_New] 0,0,'" + key_number + "',"+ FabricID + "," + PrintID + "," + ColourID + "," + QualityID + ",'" + status + "','" + Type + "','RCMAN403','" + fromDate + "','" + toDate + "','1','','1','','',0,0,'','','','','"+ GroupStyle.ToUpper() + "' ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    if (col.ColumnName == "Img" && dr["ImgID"].ToString() != "0")
                    {
                        //str = " Select Img from ol_StyleMaterialImage where id = " + dr["ImgID"].ToString();
                        //var base64String = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                        //row.Add(col.ColumnName,base64String);
                        row.Add(col.ColumnName, "");
                    }
                    else
                        row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;

        }

        //[HttpGet]
        //[Route("api/FabricDetail/BindFabricStockReport")]
        //public List<Dictionary<string, object>> BindFabricStockReportToolTip(int Type = 5, string fromDate = "", string toDate = "", string key_number = "", int FabricID = 0, int PrintID = 0, int ColourID = 0
        //    , int QualityID = 0, string GroupStyle="Y")
        //{
        //    List<Premises> details = new List<Premises>();
        //    DataTable dt = new DataTable();

        //    string str = string.Empty;
        //    str = " OL_SpStockReportDetail 0,0,'',0,0,0,0,'5','" + Type + "','RCMAN403','01-Apr-2016','24-Nov-2023','1','','1','','',0,0 ";
        //    if (fromDate == "" || fromDate == null)
        //        fromDate = "01-Apr-2016";
        //    var status = 5;
        //    if (toDate == "" || toDate == null)
        //        toDate = DateTime.Now.ToString("dd-MMM-yyy");
        //    else
        //    {
        //        status = 1;
        //    }
        //    string str = "OL_SpStockReportDetail 0,0,''," + FabricID + "," + PrintID + "," + ColourID + "," + QualityID + ",'" + status + "','" + Type + "','" + Premises + "','" + DateFrom + "','" + DateTo + "','" + PType + "','" + Process + "'";

        //    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        //    List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        //    Dictionary<string, object> row;
        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        row = new Dictionary<string, object>();
        //        foreach (DataColumn col in dt.Columns)
        //        {
        //            if (col.ColumnName == "Img" && dr["ImgID"].ToString() != "0")
        //            {
        //                //str = " Select Img from ol_StyleMaterialImage where id = " + dr["ImgID"].ToString();
        //                //var base64String = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        //                //row.Add(col.ColumnName,base64String);
        //                row.Add(col.ColumnName, "");
        //            }
        //            else
        //                row.Add(col.ColumnName, dr[col]);
        //        }
        //        rows.Add(row);
        //    }
        //    return rows;

        //}


        [HttpGet]
        [Route("api/FabricDetail/GetFabricImageByte")]
        public Byte[] GetFabricImageByte(int imgId)
        {
            System.IO.MemoryStream myResult = new System.IO.MemoryStream();
            string str = " Select Img from ol_StyleMaterialImage where id = " + imgId;
            var base64String = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            if (imgId != 0)
            {
                System.IO.MemoryStream myMemStream = new System.IO.MemoryStream((byte[])base64String);
                System.Drawing.Image fullsizeImage = System.Drawing.Image.FromStream(myMemStream);
                System.Drawing.Image newImage = fullsizeImage.GetThumbnailImage(400, 400, null, IntPtr.Zero);

                newImage.Save(myResult, System.Drawing.Imaging.ImageFormat.Png);
            }

            return (byte[])myResult.ToArray();// (byte[])base64String;
                                              //  return (byte[])base64String;

        }

        [Route("api/FabricDetail/GetFabricImage")]
        public HttpResponseMessage GetFabricImage(int imgId)
        {
            string str = " Select Img from ol_StyleMaterialImage where id = " + imgId;
            var base64String = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            byte[] imgData = (byte[])base64String;
            MemoryStream ms = new MemoryStream(imgData);
            HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
            response.Content = new StreamContent(ms);
            response.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/png");
            return response;
        }


        //[Route("api/FabricDetail/GetFabricImageByte")]
        //public HttpResponseMessage GetFabricImageByte(int imgId)
        //{
        //    string str = " Select Img from ol_StyleMaterialImage where id = " + imgId;
        //    var base64String = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        //    byte[] imgData = (byte[])base64String;
        //    MemoryStream ms = new MemoryStream(imgData);
        //    HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
        //    response.Content = new StreamContent(ms);
        //    response.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/png");
        //    return response;
        //}

        [HttpGet]
        public string BindReport(string modal)
        {
            System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
            var result = js.Deserialize<List<Fabric_Yarn_Ledger>>(modal);

            DataSet ds = new DataSet();

            string str = "ol_SPBindFabricLedger 5,'" + result[0].FromDate + "','" + result[0].ToDate + "','" + result[0].GroupBy + "'";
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
            StrRep.Append("</tr>");
            StrRep.Append("<tr style='height:25px;'>");
            StrRep.Append("<td style='font-size:12px;font-weight:bold'>" + ds.Tables[3].Rows[0]["ItemDesc"].ToString() + "</td>");

            StrRep.Append("<td style='font-size:12px;font-weight:bold;text-align:right'> From " + result[0].FromDate + " to " + result[0].ToDate + "</td>");
            StrRep.Append("</tr>");

            StrRep.Append("</table>");

            StrRep.Append("<table width='100%'  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' class='table'>");

            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;height:25px;'>");
            StrRep.Append("<td colspan='2' class='TdLeftHeader'>G.R /CHALLAN</td>");
            StrRep.Append("<td class='TdLeftHeader' rowspan='3' >Po/Bill<br />Invoice No </td>");
            StrRep.Append("<td class='TdLeftHeader' rowspan='3' >Process</td>");
            StrRep.Append("<td class='TdLeftHeader' rowspan='3'>Quality</td>");
            StrRep.Append("<td class='TdLeftHeader' rowspan='3' >Width</td>");
            StrRep.Append("<td colspan='2' class='TdCenterHeader'>Issue</td>");
            StrRep.Append("<td colspan='3' class='TdCenterHeader'>Receipt</td>");
            StrRep.Append("<td class='TdRightHeader'>Net Qty.</td>");
            StrRep.Append("<td class='TdRightHeader'>Running <br/> Balance</td>");

            StrRep.Append("</tr>");

            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;height:25px;'>");
            StrRep.Append("<td rowspan='2' class='TdLeftHeader'>No.</td>");
            StrRep.Append("<td rowspan='2' class='TdLeftHeader'>Date</td>");
            StrRep.Append("<td rowspan='2' class='TdRightHeader'>(IN  " + ds.Tables[3].Rows[0]["UNITS"].ToString() + ".)</td>");
            StrRep.Append("<td rowspan='2' class='TdRightHeader'>L</td>");

            StrRep.Append("<td rowspan='2' class='TdCenterHeader'>(IN  " + ds.Tables[3].Rows[0]["UNITS"].ToString() + ".)</td>");
            StrRep.Append("<td colspan='2' class='TdCenterHeader'>Shrinkage</td>");
            StrRep.Append("<td rowspan='2' class='TdRightHeader'>(IN  " + ds.Tables[3].Rows[0]["UNITS"].ToString() + ".)</td>");
            StrRep.Append("<td rowspan='2' class='TdRightHeader'>(IN  " + ds.Tables[3].Rows[0]["UNITS"].ToString() + ".)</td>");

            StrRep.Append("</tr>");

            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;height:25px;'>");
            StrRep.Append("<td class='TdRightHeader'>%</td>");
            StrRep.Append("<td class='TdRightHeader'>Qty</td>");
            StrRep.Append("</tr>");
            StrRep.Append("<tr>");
            StrRep.Append("<td colspan='9' style='border:0;text-align:center;font-weight:bold;font-size:13px;'>Opening Balance</td>");
            StrRep.Append("<td style='border:0;' class='TdRightHeader'>" + (double.Parse(ds.Tables[4].Rows[0]["OPQty"].ToString()) == 0 ? "Nill" : ds.Tables[4].Rows[0]["OPQty"].ToString()) + "</td>");
            StrRep.Append("<td style='border:0px;'></td>");
            StrRep.Append("</tr>");

            decimal RunQty = decimal.Parse(ds.Tables[4].Rows[0]["OPQty"].ToString());
            decimal RunIssueQty = 0;
            decimal RunRecQty = 0;
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                if (Convert.ToDecimal(dtrow["IssuedQty"].ToString()) > 0)
                {
                    RunIssueQty = Convert.ToDecimal(dtrow["NetQty"].ToString());
                }
                else
                {
                    RunIssueQty = 0;
                }

                if (Convert.ToDecimal(dtrow["RecQty"].ToString()) > 0)
                {
                    RunRecQty = Convert.ToDecimal(dtrow["NetQty"].ToString());
                }
                else
                {
                    RunRecQty = 0;
                }



                RunQty += RunIssueQty - RunRecQty;// - Convert.ToDecimal(dtrow["NetQty"].ToString());


                StrRep.Append("<tr>");
                StrRep.Append("<td class='TdLeft' style='width:60px;min-width:50px;'>" + dtrow["grn_no"].ToString() + "<br/>" + dtrow["Write_ChallanNo"].ToString() + "</td>");
                StrRep.Append("<td class='TdLeft' style='width:60px;min-width:50px;'>" + dtrow["grn_dt"].ToString() + "</td>");
                StrRep.Append("<td class='TdLeft' style='width:60px;min-width:50px;'>" + dtrow["PO_No"].ToString() + "<br/>" + dtrow["InvoiceNO"].ToString() + "</td>");

                StrRep.Append("<td class='TdLeft' style='width:80px;min-width:70px;'>" + (dtrow["Status"].ToString() == "Fresh" ? "" : dtrow["Status"].ToString()) + " " + dtrow["Process"].ToString() + " <br/><span style='font-size:10px;'>" + dtrow["Status2"].ToString() + "</span> </td>");

                StrRep.Append("<td class='TdLeft' style='width:120px;min-width:115px;white-space:nowrap'>" + dtrow["Show_Quality"].ToString() + "</td>");
                StrRep.Append("<td class='TdLeft' style='width:30px;min-width:30px;white-space:nowrap'>" +
                    (dtrow["width"].ToString() == "0" ? "" : dtrow["width"].ToString() + "''" + "") + " </td>");//Width

                StrRep.Append("<td class='TdRight' style='width:50px;min-width:40px;'>" + (double.Parse(dtrow["IssuedQty"].ToString()) == 0 ? "" : dtrow["IssuedQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:50px;min-width:40px;'>" + (double.Parse(dtrow["L_size"].ToString()) == 0 ? "" : dtrow["L_size"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:50px;min-width:40px;'>" + (double.Parse(dtrow["RecQty"].ToString()) == 0 ? "" : dtrow["RecQty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:50px;min-width:40px'>" + (double.Parse(dtrow["shr_per"].ToString()) == 0 ? dtrow["Chk_Shrink_per"].ToString() : dtrow["shr_per"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:50px;min-width:40px;'>" + (double.Parse(dtrow["Shrink_Qty"].ToString()) == 0 ? "" : dtrow["Shrink_Qty"].ToString()) + "</td>");
                StrRep.Append("<td class='TdRight' style='width:50px;min-width:40px;'>" + (double.Parse(dtrow["NetQty"].ToString()) == 0 ? "" : dtrow["NetQty"].ToString()) + "</td>");

                StrRep.Append("<td class='TdRight' style='width:50px;min-width:40px;'>" + (RunQty == 0 ? "" : RunQty.ToString()) + "</td>");

                StrRep.Append("</tr>");


            }


            StrRep.Append("</table>");

            StrRep.Append("<br/>");

            Decimal GrandTotal = 0;
            decimal TotOpQty = 0;
            decimal TotIssQty = 0;
            decimal TotRecQty = 0;
            decimal TotShrinkQty = 0;
            decimal TotNetQty = 0;
            decimal TotCloseBalQty = 0;
            decimal TotGrandTotal = 0;

            StrRep.Append("<table width='100%' border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' class='table'>");
            StrRep.Append("<tr>");
            StrRep.Append("<td colspan='9' style='border:0;font-style:italic' class='TdLeftHeader'>Summary (Process)</td>");
            StrRep.Append("<td style='border:0' class='TdCenterHeader'>&nbsp;</td>");
            StrRep.Append("</tr>");
            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;height:25px;'>");
            StrRep.Append("<td  rowspan='2' class='TdLeftHeader'>Process</td>");
            StrRep.Append("<td rowspan='2' class='TdRightHeader'>Opening<br />Balance</td>");
            StrRep.Append("<td  rowspan='2' class='TdRightHeader'>Issues</td>");
            StrRep.Append("<td  rowspan='2' class='TdRightHeader'>L.Diff</td>");
            StrRep.Append("<td  rowspan='2'class='TdRightHeader'>Grand Total</td>");
            StrRep.Append("<td  rowspan='2' class='TdRightHeader'>Receipt</td>");
            StrRep.Append("<td colspan='2' class='TdCenterHeader'>Shrinkage</td>");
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

            decimal TotOpQtyProces = 0;
            decimal TotIssQtyProces = 0;
            decimal TotRecQtyProces = 0;
            decimal TotShrinkQtyProces = 0;
            decimal TotNetQtyProces = 0;
            decimal TotCloseBalQtyProces = 0;
            decimal TotGrandTotalProces = 0;
            int Count = 0;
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



                if (dtrow["Status"].ToString().IndexOf("Reprocess") > -1)
                {


                    if (Count == 0)
                    {
                        StrRep.Append("<tr style='border-top: 2px solid black;border-bottom: 2px solid;black;background-color: #d5d5d5;'>");
                        StrRep.Append("<td class='TdLeft' style='width:80px;min-width:80px;'>Total</td>");
                        StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(TotOpQtyProces.ToString()) == 0 ? "" : TotOpQtyProces.ToString()) + "</td>");
                        StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(TotIssQtyProces.ToString()) == 0 ? "" : TotIssQtyProces.ToString()) + "</td>");
                        StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'></td>");
                        StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(TotGrandTotalProces.ToString()) == 0 ? "" : TotGrandTotalProces.ToString()) + "</td>");
                        StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(TotRecQtyProces.ToString()) == 0 ? "" : TotRecQtyProces.ToString()) + "</td>");
                        StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'></td>");
                        StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(TotShrinkQtyProces.ToString()) == 0 ? "" : TotShrinkQtyProces.ToString()) + "</td>");
                        StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(TotNetQtyProces.ToString()) == 0 ? "" : TotNetQtyProces.ToString()) + "</td>");
                        StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(TotCloseBalQtyProces.ToString()) == 0 ? "" : TotCloseBalQtyProces.ToString()) + "</td>");
                        StrRep.Append("</tr>");


                        TotOpQtyProces = 0;
                        TotIssQtyProces = 0;
                        TotRecQtyProces = 0;
                        TotShrinkQtyProces = 0;
                        TotNetQtyProces = 0;
                        TotCloseBalQtyProces = 0;
                        TotGrandTotalProces = 0;


                        StrRep.Append("<tr>");
                        StrRep.Append("<td class='TdLeft' style='width:285px;min-width:80px;font-weight:bold;font-size:15px;'>Reprocess </td>");
                        StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'> </td>");
                        StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'></td>");
                        StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'></td>");
                        StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'></td>");
                        StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'></td>");
                        StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'></td>");
                        StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'></td>");
                        StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'></td>");
                        StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'></td>");
                        StrRep.Append("</tr>");
                        Count += 1;
                    }

                    TotOpQtyProces += Convert.ToDecimal(dtrow["OPQty"].ToString());
                    TotIssQtyProces += Convert.ToDecimal(dtrow["IssuedQty"].ToString());
                    TotRecQtyProces += Convert.ToDecimal(dtrow["RecQty"].ToString());
                    TotShrinkQtyProces += Convert.ToDecimal(dtrow["Shrink_Qty"].ToString());
                    TotNetQtyProces += Convert.ToDecimal(dtrow["NetQty"].ToString());
                    TotCloseBalQtyProces += Convert.ToDecimal(dtrow["BalQty"].ToString());
                    TotGrandTotalProces += GrandTotal;
                }
                else
                {

                    TotOpQtyProces += Convert.ToDecimal(dtrow["OPQty"].ToString());
                    TotIssQtyProces += Convert.ToDecimal(dtrow["IssuedQty"].ToString());
                    TotRecQtyProces += Convert.ToDecimal(dtrow["RecQty"].ToString());
                    TotShrinkQtyProces += Convert.ToDecimal(dtrow["Shrink_Qty"].ToString());
                    TotNetQtyProces += Convert.ToDecimal(dtrow["NetQty"].ToString());
                    TotCloseBalQtyProces += Convert.ToDecimal(dtrow["BalQty"].ToString());
                    TotGrandTotalProces += GrandTotal;
                }


                StrRep.Append("<tr>");
                StrRep.Append("<td class='TdLeft' style='width:285px;min-width:80px;'>" + (dtrow["Status"].ToString() == "Fresh" ? "" : dtrow["Status"].ToString()) + " " + dtrow["Process"].ToString() + "  <span style='font-size:10px;'>" + dtrow["Status2"].ToString() + "</span> </td>");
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
            StrRep.Append("<td class='TdLeft' style='width:80px;min-width:80px;'>Total</td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(TotOpQtyProces.ToString()) == 0 ? "" : TotOpQtyProces.ToString()) + "</td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(TotIssQtyProces.ToString()) == 0 ? "" : TotIssQtyProces.ToString()) + "</td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'></td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(TotGrandTotalProces.ToString()) == 0 ? "" : TotGrandTotalProces.ToString()) + "</td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(TotRecQtyProces.ToString()) == 0 ? "" : TotRecQtyProces.ToString()) + "</td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'></td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(TotShrinkQtyProces.ToString()) == 0 ? "" : TotShrinkQtyProces.ToString()) + "</td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(TotNetQtyProces.ToString()) == 0 ? "" : TotNetQtyProces.ToString()) + "</td>");
            StrRep.Append("<td class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(TotCloseBalQtyProces.ToString()) == 0 ? "" : TotCloseBalQtyProces.ToString()) + "</td>");
            StrRep.Append("</tr>");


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

            StrRep.Append("<br/>");

            StrRep.Append("<table width='100%' border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' class='table'>");
            StrRep.Append("<tr>");
            StrRep.Append("<td colspan='9' style='border:0;font-style:italic' class='TdLeftHeader'>Summary (Fabric &amp; Quality with Width)</td>");
            StrRep.Append("<td style='border:0' class='TdCenterHeader'>&nbsp;</td>");
            StrRep.Append("</tr>");

            StrRep.Append("<tr>");
            StrRep.Append("<td colspan='9' style='border:0;font-style:italic' class='TdLeftHeader'>Fabric : " + ds.Tables[3].Rows[0]["FABRIC"].ToString() + "</td>");
            StrRep.Append("<td style='border:0' class='TdLeftHeader'></td>");
            StrRep.Append("</tr>");


            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;height:25px;'>");
            StrRep.Append("<td  rowspan='2' class='TdLeftHeader'>Quality &amp; Width</td>");
            StrRep.Append("<td rowspan='2' class='TdRightHeader'>Opening<br />Balance</td>");
            StrRep.Append("<td  rowspan='2' class='TdRightHeader'>Issues</td>");
            StrRep.Append("<td  rowspan='2' class='TdRightHeader'>L.Diff</td>");
            StrRep.Append("<td  rowspan='2'class='TdRightHeader'>Grand Total</td>");
            StrRep.Append("<td  rowspan='2' class='TdRightHeader'>Receipt</td>");
            StrRep.Append("<td colspan='2' class='TdCenterHeader'>Shrinkage</td>");
            StrRep.Append("<td rowspan='2' class='TdRightHeader'>Net Receipt</td>");
            StrRep.Append("<td  rowspan='2' class='TdRightHeader'>Balance</td>");
            StrRep.Append("</tr>");
            StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;height:25px;'>");
            StrRep.Append("<td class='TdRightHeader'>%</td>");
            StrRep.Append("<td class='TdRightHeader'>Qty.</td>");
            StrRep.Append("</tr>");
            //Fabric Quality Wise


            TotOpQty = 0;
            TotIssQty = 0;
            TotRecQty = 0;
            TotShrinkQty = 0;
            TotNetQty = 0;
            TotCloseBalQty = 0;
            TotGrandTotal = 0;
            GrandTotal = 0;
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
                    ShrPer = (ShrPer == "No Shrinkage" ? ShrPer : ShrPer + "%");
                }
                else
                    ShrPer = "";

                StrRep.Append("<tr>");
                StrRep.Append("<td  class='TdLeft' style='width:285px;min-width:80px;'>" + dtrow["ItemDesc"].ToString() + "'' " + ShrPer + "  </td>");
                StrRep.Append("<td  class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(dtrow["OPQty"].ToString()) == 0 ? "" : dtrow["OPQty"].ToString()) + "</td>");
                StrRep.Append("<td  class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(dtrow["IssuedQty"].ToString()) == 0 ? "" : dtrow["IssuedQty"].ToString()) + "</td>");
                StrRep.Append("<td  class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(dtrow["LDiff"].ToString()) == 0 ? "" : dtrow["LDiff"].ToString()) + "</td>");
                StrRep.Append("<td  class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(GrandTotal.ToString()) == 0 ? "" : GrandTotal.ToString()) + "</td>");
                StrRep.Append("<td  class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(dtrow["RecQty"].ToString()) == 0 ? "" : dtrow["RecQty"].ToString()) + "</td>");
                StrRep.Append("<td  class='TdRight' style='width:80px;min-width:80px;'>" + (double.Parse(dtrow["shr_per"].ToString()) == 0 ? "" : dtrow["shr_per"].ToString()) + "</td>");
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

            return StrRep.ToString();

        }
    }
}
