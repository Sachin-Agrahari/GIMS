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
    public class DashBoardController : ApiController
    {
        [HttpGet]
        public TBL[] BindSalesGraph(string modal)
        {

            System.Web.Script.Serialization.JavaScriptSerializer js = new System.Web.Script.Serialization.JavaScriptSerializer();
            var result = js.Deserialize<List<DashBoard>>(modal);

            string FDate = result[0].FDate, TDate = result[0].TDate, Neg = result[0].Neg, Bar1 = result[0].Bar1, Bar2 = result[0].Bar2
                , CompCode = result[0].CompCode, Buyer = result[0].Buyer, PDMerch = result[0].PDMerch, ProdMerch = result[0].ProdMerch
                , RepGroup = result[0].RepGroup, ExcelType = result[0].ExcelType
                , Segment = result[0].Segment, LoginName = result[0].LoginName
                , BuyerID = result[0].BuyerID;

            if (CompCode == "-Select-")
                CompCode = "";
            int project = result[0].project;

            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            List<CData> details = new List<CData>();
            List<TBL> TBLdetail = new List<TBL>();
            TBL StKey = new TBL();
            // Old Backup [SP_GenrateGraph04OCT17]
            string str = "[SP_GenrateGraph] '" + FDate + "','" + TDate + "'," + Neg + "," + project + ",'" + CompCode
                        + "','" + Buyer + "','" + PDMerch + "','" + ProdMerch + "','" + RepGroup + "'," + ExcelType + ",'" + Segment + "','" + BuyerID + "'";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            dt = ds.Tables[0];

            if (CompCode != "" || RepGroup != "Premises")
                StKey.table1 = BindSalesGraphDetail(dt, Bar1, Bar2, FDate, TDate, "", "", project, LoginName);
            else
            {
                int CountColumn = Convert.ToInt32(dt.Compute("Count(CompCode)", ""));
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
                    Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin, 150, 200);
                    var OnClickEvent = "onClick='FirstGraphClick(\"" + dt.Rows[i]["Compcode"].ToString() + "\",\"" + dt.Rows[i]["BuyerName"].ToString()
                        + "\",\"" + dt.Rows[i]["PDMerchant"].ToString() + "\",\"" + dt.Rows[i]["ProdMerchant"].ToString() + "\",\""
                        + Bar1.ToUpper() + "\",\"" + FDate + "\",\"" + TDate + "\",1)'";

                    str1.Append(" <div id='lblBar_A" + i + "' " + OnClickEvent + "  class='DashDiv' style='background:#4573A7;Float:Left;margin-top:" + DivMargin
                        + "px;width:10px;height:" + DivHeight + "px'>");

                    str1.Append(" <label class='TopHeader rotate'  " + OnClickEvent + " >" + CurrValue + "</label> ");

                    str1.Append(" </div>");

                    if (Bar2 != "")
                    {
                        CurrValue = dt.Rows[i][Bar2].ToString();
                        Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin, 150, 200);
                        string Color = "";
                        if (float.Parse(CurrValue) < 0)
                            Color = "#AA4644";
                        else
                            Color = "Green";
                        str1.Append(" <div id='lblBar_B1' onClick='SecondGraphClick()' class='DashDiv' style='background:" + Color + ";Float:Left;margin-top:" + DivMargin + "px;width:10px;height:" + DivHeight + "px'>");
                        str1.Append(" <label class='TopHeader rotate' style='Color:" + Color + "'  onClick='SecondGraphClick() '>" + CurrValue + "</label>");
                        str1.Append(" </div>");
                    }
                    str += " </td> ";
                    str1.Append(" </td>");

                    _trBottom.Append("<td style='height:30px'>");

                    string Q_str = dt.Rows[i][0].ToString();

                    if (dt.Rows[i]["KEy_Number"].ToString() != "")
                    {
                        if ((LoginName.ToString().ToUpper() == "AJAYGUPTA" || LoginName.ToString().ToUpper() == "DEVELOPER") && project == 1)
                            URL = "/TandAapproval/StyleCostPrint.aspx?HeadData=1&Key=" + dt.Rows[i]["KEy_Number"].ToString() + ",&KeyVisibility=1";
                        else
                            URL = "/ExportOrder/Report/OrderSummarySheet/OrderSummarySheet.aspx?Key_Number=" + dt.Rows[i]["KEy_Number"].ToString() + "&FinId=1";
                        //URL = "/ExportOrder/Entry/Main/Default.aspx?key_Number=" + dt.Rows[i]["KEy_Number"].ToString() + "&FinId=1";

                        Q_str = "<a href=\"#\" onClick=\"javascript:window.open('" + URL + "','mywind1ow','width=1024,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][0].ToString() + "</a>";
                    }
                    else
                    {
                        Q_str = dt.Rows[i][0].ToString();
                    }

                    float Val_Per = 0;
                    if (Bar2 != "")
                    {
                        float val1 = Convert.ToSingle(dt.Rows[i][Bar1].ToString());
                        float val2 = Convert.ToSingle(dt.Rows[i][Bar2].ToString());
                        Val_Per = val2 * 100 / val1;
                        _trBottom.Append(" <label class='BottomHeader' " + OnClickEvent + " > <u> " + Q_str + " <br/>" + (CompCode == "" ? Math.Round(Val_Per, 1) + "%" : "") + " </u> </label>");
                    }
                    else
                        _trBottom.Append(" <label class='BottomHeader' " + OnClickEvent + ">  <u> " + Q_str + " </u>  </label>");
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

                Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin, 250, 300);
                str1.Append(" <label class='TopHeaderDetail' >" + CurrValue + "</label> ");
                str1.Append(" <div id='lblBar'  class='DashDivDetail'   style='background:#4573A7;Float:Left;width:" + DivHeight + "px;height:10px'>");
                str1.Append(" </div>");
                str1.Append("  </div>  ");//<br/>


                if (Bar2 != "")
                {
                    str1.Append("  <div> ");
                    CurrValue = ds.Tables[1].Rows[0][Bar2].ToString();
                    string Color = "";
                    if (float.Parse(CurrValue) < 0)
                        Color = "#AA4644";
                    else
                        Color = "Green";
                    Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin, 250, 300);
                    str1.Append(" <label class='TopHeaderDetail' >" + CurrValue + "</label> ");
                    str1.Append(" <div id='lblBar'  class='DashDivDetail'   style='background:" + Color + ";Float:Left;width:" + DivHeight + "px;height:10px'>");
                    str1.Append(" </div>");

                }
                else
                {
                    str1.Append("  <div style='height: 12px;'> ");
                    str1.Append("  </div> ");
                }

                str1.Append(" </td> </tr> ");

                StKey.table1 = str1.ToString() + " </table>";

            }

            string TScript = string.Empty;
            //ExcelType = "3";
            //if (ExcelType == "3")
            //{
            //    if (RepGroup != "BuyerBrand")
            //        TScript = ExcelScript(ds.Tables[4], FDate, TDate, project, CompCode.Trim(), Buyer.Trim(), PDMerch.Trim(), ProdMerch.Trim(), RepGroup.Trim(), Segment.Trim(), ExcelType);
            //    else
            //        TScript = ExcelBuyerBrand(ds.Tables[4], FDate, TDate, project, CompCode.Trim(), Buyer.Trim(), PDMerch.Trim(), ProdMerch.Trim(), RepGroup.Trim(), Segment.Trim(), ExcelType);
            //}
            //else
            //{

            StringBuilder str2 = new StringBuilder();
            str2.Append("<table border='1' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;' >");
            str2.Append(" <tr> ");
            str2.Append("<th style='font-weight:bold;' >" + dt.Columns[0].ColumnName + "</th>");
            str2.Append("<th style='font-weight:bold;' >Cost</th>");
            str2.Append("<th style='font-weight:bold;'  >Net</th>");
            str2.Append(" </tr> ");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                str2.Append(" <tr> ");
                str2.Append("<td >" + dt.Rows[i][0].ToString() + "</td>");
                str2.Append("<td >" + dt.Rows[i]["Cost"].ToString() + "</td>");
                str2.Append("<td >" + dt.Rows[i]["Net"].ToString() + "</td>");
                str2.Append(" </tr> ");
            }
            str2.Append(" </table> ");
            TScript = str2.ToString();

            //if (RepGroup != "BuyerBrand")
            //    TScript = ExcelScript(ds.Tables[3], FDate, TDate, project, CompCode.Trim(), Buyer.Trim(), PDMerch.Trim(), ProdMerch.Trim()
            //        , RepGroup.Trim(), Segment.Trim(), ExcelType, BuyerID);
            //else
            //    TScript = ExcelBuyerBrand(ds.Tables[3], FDate, TDate, project, CompCode.Trim(), Buyer.Trim(), PDMerch.Trim()
            //        , ProdMerch.Trim(), RepGroup.Trim(), Segment.Trim(), ExcelType, BuyerID);
            //}

            StKey.table2 = TScript;

            TBLdetail.Add(StKey);
            //return str1.ToString() + _trBottom.ToString() + " </table>";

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
                Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin, 500, 450);
                str1.Append(" <label class='TopHeaderDetail' " + OnClick + " ><u> " + CurrValue + " </u> </label> ");
                str1.Append(" <div id='lblBar_C" + i + "'  class='DashDivDetail' " + OnClick + "  style='background:#FF9933;Float:Left;width:" + DivHeight + "px;height:10px'>");
                str1.Append(" </div>");

                if (Bar2 != "")
                {
                    OnClick = " onClick='FirstGraphClick(\"" + dt.Rows[i]["Compcode"].ToString() + "\",\"" + dt.Rows[i]["BuyerName"].ToString()
                    + "\",\"" + dt.Rows[i]["PdMerchant"].ToString() + "\",\"" + dt.Rows[i]["ProdMerchant"].ToString() + "\",\""
                    + Bar1.ToUpper() + "\",\"" + FDate2 + "\",\"" + TDate2 + "\",1)' ";

                    CurrValue = dt.Rows[i][Bar2].ToString();
                    Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin, 500, 450);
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


        public string ExcelScript(DataTable table, string FDate, string TDate, int project, string Premises, string Buyer, string PDMerchant,
            string ProdMerchant, string ReportType, string Segment, string ExcelType, string BuyerID)
        {
            StringBuilder str = new StringBuilder();
            str.Append("<table  id='personDataTable' border='1' bgColor='#ffffff' " +
              "borderColor='#000000' cellSpacing='0' cellPadding='4' " +
              "style='font-size:10.0pt; font-family:Calibri; background:white;width:100%'> ");

            string Company = " RICHA GROUP";

            if (Premises != "")
            {
                string str_qur = " Select COMPANY from company where id in (Select companyid  from PREMISES where N_CompCode = '" + Premises + "' or PREMISES = '" + Premises + "') ";
                Company = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str_qur).ToString();
            }

            str.Append("<thead><tr>");//style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border-top: solid 2px #000000' >");

            string OrderType = "";
            if (project == 0)
                OrderType = "Unshipped";
            if (project == 2)
                OrderType = "Unshipped(Including Project)";
            if (project == 1)
                OrderType = "Shipped";

            str.Append("<th style='font-size:24px;text-align:center;' colspan=" + table.Columns.Count + " >" + Company + " <span style='font-size:10px;float:right;'> <i>" + OrderType + " </i></span>   <br/><span style='font-size:14px;'>" + Premises
                + " </span>  <span style='font-size:10px;float:left;'> " + ReportType + " Wise Summary Report  </span> <span style='font-size:10px;float:right;'>" + FDate + " To " + TDate + " </span> </th></tr>");

            //str.Append("<tr><th style='font-size:10px;text-align:left;' colspan=" + table.Columns.Count + " > " + ReportType + " Wise Summary Report   ");

            //str.Append(" <span style='float:right;'>" + FDate + " To " + TDate + " </span> </th></tr>");

            str.Append("<tr>");
            for (int i = 0; i < table.Columns.Count; i++)
            {
                if (i < 2)
                    str.Append("<th Style='text-align:left;'>");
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
                str.Append("<tr>");

                if (FirstCell != row[0].ToString())
                {
                    if (GCount < 2 && FirstCell != "")
                    {
                        RowCnt++;
                        str.Append("<td Style='text-align:left;padding-left:5px;'>" + FirstCell + "</td>");
                        str.Append("<td Style='text-align:left;padding-left:5px;'>SET</td>");
                        for (int i = 2; i < table.Columns.Count; i++)
                        {
                            //str.Append("<td Style='text-align:right;padding-right:5px;'>0</td>");
                            str.Append("<td Style='text-align:right;padding-right:5px;'> <a href=\"#\" id='ah-" + RowCnt + "-" + (i + 1) + "'>0</a></td>");
                        }
                        str.Append("</tr>");
                        str.Append("<tr>");

                    }
                    FirstCell = row[0].ToString();

                    if (ReportType == "Premises")
                        Premises = FirstCell;
                    else if (ReportType == "Buyer")
                        Buyer = FirstCell;
                    else if (ReportType == "PD Merchant")
                        PDMerchant = FirstCell;
                    else if (ReportType == "Prod Merchant")
                        ProdMerchant = FirstCell;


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
                        str.Append("<td Style='text-align:left;padding-left:5px;'>");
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

                    if ((i > 3 && ReportType == "BuyerBrand" || (i > 1 && ReportType != "BuyerBrand")) && i < table.Columns.Count)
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
                            if (i == 2 && table.Columns[i].ColumnName.Substring(0, 6).Contains("Before"))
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

                        td_Data = " <a href=\"#\"  id='ah-" + RowCnt + "-" + (i + 1) + "' onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate="
                              + FDat + "&TDate=" + TDat + "&IsProjected=" + project + "&CompCode=" + Premises.Trim();
                        if (Buyer != "")
                            td_Data += "&Buyer=" + Buyer;
                        else
                            td_Data += "&Buyer=";

                        if (PDMerchant != "")
                            td_Data += "&Merchant=" + PDMerchant;
                        else
                            td_Data += "&Merchant=";

                        if (ProdMerchant != "")
                            td_Data += "&ProdMerchant=" + ProdMerchant;
                        else
                            td_Data += "&ProdMerchant=";

                        if (project != 0 && project != 2)
                            td_Data += "&ReportType=" + ReportType;

                        td_Data += "&Segment=" + Segment + "&Type=" + Type + "&BuyerID=" + BuyerID;

                        td_Data += "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >"
                            + row[i].ToString() + "</a> ";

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
                RowCnt++;
                str.Append("<tr>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + FirstCell + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>SET</td>");
                for (int i = 2; i < table.Columns.Count; i++)
                {
                    //str.Append("<td Style='text-align:right;padding-right:5px;'>0</td>");
                    str.Append("<td Style='text-align:right;padding-right:5px;'> <a href=\"#\" id='ah-" + RowCnt + "-" + (i + 1) + "'>0</a></td>");
                }
                str.Append("</tr>");

            }
            str.Append("</tbody><tfoot><tr>");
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
            str.Append("</table>");

            return str.ToString();
        }

        public string ExcelBuyerBrand(DataTable table, string FDate, string TDate, int project, string Premises, string Buyer, string PDMerchant,
            string ProdMerchant, string ReportType, string Segment, string ExcelType, string BuyerID)
        {
            StringBuilder str = new StringBuilder();
            str.Append("<table id='personDataTable' border='1' bgColor='#ffffff' " +
              "borderColor='#000000' cellSpacing='0' cellPadding='0' " +
              "style='font-size:10.0pt; font-family:Calibri; background:white;width:100%'> ");

            str.Append("<thead><tr>");// style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border-top: solid 2px #000000' >");

            string Company = " RICHA GROUP";

            if (Premises != "" && Premises != "-Select-")
            {
                string str_qur = " Select COMPANY from company where id in (Select companyid  from PREMISES where N_CompCode = '" + Premises + "' or PREMISES = '" + Premises + "'  or Compcode = '" + Premises + "') ";
                Company = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str_qur).ToString();
            }

            string OrderType = "";
            if (project == 0)
                OrderType = "Unshipped";
            if (project == 2)
                OrderType = "Unshipped(Including Project)";
            if (project == 1)
                OrderType = "Shipped";

            str.Append("<th style='font-size:24px;text-align:center;' colspan=" + table.Columns.Count + " >" + Company + " <span style='font-size:10px;float:right;'> <i>" + OrderType + " </i></span>  <br/><span style='font-size:14px;'>" + Premises + " </span>");
            str.Append(" <span style='font-size:10px;float:left;'> " + ReportType + " Wise Summary Report  </span> ");
            str.Append(" <span style='font-size:10px;float:right;'>" + FDate + " To " + TDate + "   </span> ");

            str.Append("  </th></tr>");



            str.Append("<tr>");


            for (int i = 0; i < table.Columns.Count; i++)
            {
                if (i < 3)
                {
                    //str.Append("<th Style='text-align:left;padding-left:5px;max-width: 150px;'>");
                    str.Append("<th>");
                    str.Append("<B>");
                    str.Append(table.Columns[i].ColumnName);
                    str.Append("</B>");
                    str.Append("</th>");
                }
                else
                {
                    //                    str.Append("<th Style='text-align:right;padding-right:5px;min-width: 58px;'>");
                    str.Append("<th>");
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
                        RowCnt++;
                        str.Append("<td Style='text-align:left;padding-left:5px;'>" + FirstCell + "</td>");
                        str.Append("<td Style='text-align:left;padding-left:5px;'>" + BrandCell + "</td>");
                        str.Append("<td Style='text-align:left;padding-left:5px;'>SET</td>");
                        for (int i = 3; i < table.Columns.Count; i++)
                        {
                            str.Append("<td Style='text-align:right;padding-right:5px;'> <a href=\"#\" id='ah-" + RowCnt + "-" + (i + 1) + "'>0</a></td>");
                            //str.Append("<td Style='text-align:right;padding-right:5px;'>0</td>");
                        }
                        str.Append("</tr>");
                        str.Append("<tr>");
                    }
                    FirstCell = row[0].ToString();
                    BrandCell = row[1].ToString();

                    if (ReportType == "Premises")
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

                        td_Data = " <a href=\"#\" id='ah-" + RowCnt + "-" + (i + 1) + "' onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate="
                              + FDat + "&TDate=" + TDat + "&IsProjected=" + project + "&CompCode=" + Premises.Trim();

                        td_Data += "&Buyer=" + FirstCell.Replace("&", "~") + "&Brand=" + BrandCell.Replace("&", "~");
                        //if (Buyer != "")
                        //if (PDMerchant != "")
                        //    td_Data += "&Merchant=" + PDMerchant;

                        //if (ProdMerchant != "")
                        //    td_Data += "&ProdMerchant=" + ProdMerchant;

                        if (project != 0 && project != 2)
                            td_Data += "&ReportType=" + ReportType;

                        td_Data += "&Segment=" + Segment + "&Type=" + Type + "&BuyerID=" + BuyerID; ;

                        td_Data += "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >"
                            + row[i].ToString() + "</a> ";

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
                RowCnt++;
                str.Append("<tr>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + FirstCell + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>" + BrandCell + "</td>");
                str.Append("<td Style='text-align:left;padding-left:5px;'>SET</td>");
                for (int i = 3; i < table.Columns.Count; i++)
                {
                    str.Append("<td Style='text-align:right;padding-right:5px;'> <a href=\"#\" id='ah-" + RowCnt + "-" + (i + 1) + "'>0</a></td>");
                }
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
             , compcode = result[0].CompCode, State = result[0].State, FDate2 = result[0].FDate2, TDate2 = result[0].TDate2
             , LoginName = result[0].LoginName, Projected = result[0].Projected, ShowProjected = result[0].ShowProjected;
            int project = result[0].project;

            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            List<CData> details = new List<CData>();
            List<TBL> TBLdetail = new List<TBL>();
            TBL StKey = new TBL();


            string str = " sp_CompareOrderQtyGraph  '" + FDate1 + "','" + TDate1 + "','" + FDate2 + "','" + TDate2 + "'," + State + ",'" + compcode.Trim() + "',''," + Projected + "," + ShowProjected + "";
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
                Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin, 150, 200);
                str1.Append(" <div id='lblBar_A" + i + "'  onClick='FirstGraphClick(\"" + dt.Rows[i][0].ToString().Trim()
                        + "\",\"\",\"\",\"\",\"OrderQty\",\"" + FDate1 + "\",\"" + TDate1
                        + "\",2)'   class='DashDiv' style='background:#FF9933;Float:Left;margin-top:" + DivMargin
                    + "px;width:10px;height:" + DivHeight + "px'>");
                str1.Append(" <label class='TopHeader rotate' style='margin-left: -4px;'>" + CurrValue + "</label> ");
                str1.Append(" </div>");

                if (Bar2 != "")
                {
                    CurrValue = dt.Rows[i][Bar2].ToString();
                    Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin, 150, 200);
                    string Color = "";
                    if (float.Parse(CurrValue) < 0)
                        Color = "#AA4644";
                    else
                        Color = "Green";
                    str1.Append(" <div id='lblBar_B1' onClick='FirstGraphClick(\"" + dt.Rows[i][0].ToString().Trim()
                        + "\",\"\",\"\",\"\",\"OrderQty\",\"" + FDate2 + "\",\"" + TDate2
                        + "\",2)'class='DashDiv' style='background:" + Color + ";Float:Left;margin-top:" + DivMargin + "px;width:10px;height:" + DivHeight + "px'>");
                    str1.Append(" <label class='TopHeader rotate' style='Color:" + Color + ";margin-left: -4px;'>" + CurrValue + "</label>");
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

            Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin, 300, 100);
            str1.Append(" <label class='TopHeaderDetail' >" + CurrValue + "</label> ");
            str1.Append(" <div id='lblBar'  class='DashDivDetail'   style='background:#FF9933;float:Left;width:" + DivHeight + "px;height:10px'>");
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
                Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin, 300, 100);
                str1.Append(" <label class='TopHeaderDetail' >" + CurrValue + "</label> ");
                str1.Append(" <div id='lblBar'  class='DashDivDetail'   style='background:" + Color + ";float:Left;width:" + DivHeight + "px;height:10px'>");
                str1.Append(" </div>");
            }
            str1.Append("  </div> ");

            if (Bar2 == "Cost2")
                CurrValue = ds.Tables[1].Rows[0]["UnShippedValue2"].ToString();
            else
                CurrValue = ds.Tables[1].Rows[0]["UnShippedQty2"].ToString();

            if (CurrValue.ToString() != "0" && ShowProjected == "1")
            {
                str1.Append("  <div> ");
                if (Bar2 != "")
                {
                    string Color = "";
                    Color = "Yellow";
                    Calculate(MaxValue, CurrValue, out  DivHeight, out  DivMargin, 300, 100);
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

        public class CData
        {
            public string Compcode { get; set; }
            public string Cost { get; set; }
            public string Net { get; set; }
        }
    }
}
