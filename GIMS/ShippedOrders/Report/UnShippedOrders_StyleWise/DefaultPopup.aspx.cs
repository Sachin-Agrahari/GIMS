using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Order_Qty_Graph_StyleWiseUnshippedOrders_Default : System.Web.UI.Page
{

    GGWebService ggService = new GGWebService();
    CommanClass obj = new CommanClass();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            //if (Request.QueryString["Style"] != "")
            //lbl_Head.Text = "PERMISES : " + Request.QueryString["CompCode"].ToString().Replace("~", "&") + "&nbsp;|&nbsp;BUYER : " + Request.QueryString["Buyer"].ToString().Replace("~", "&") + "&nbsp;|&nbsp;STYLE : " + Request.QueryString["Style"].ToString().Replace("~", "&");lbl_Head.Text = "PERMISES : " + Request.QueryString["CompCode"].ToString().Replace("~", "&") + "&nbsp;|&nbsp;BUYER : " + Request.QueryString["Buyer"].ToString().Replace("~", "&") + "&nbsp;|&nbsp;STYLE : " + Request.QueryString["Style"].ToString().Replace("~", "&");
            //   lbl_Head.Text = "STYLE : " + Request.QueryString["Style"].ToString().Replace("~", "&");

            if (Request.QueryString["Buyer"] != "" && Request.QueryString["Buyer"] != "0" && Request.QueryString["Buyer"] != null)
                lbl_Head.Text = "BUYER : " + Request.QueryString["Buyer"].ToString().Replace("~", "&");

            if (Request.QueryString["CompCode"] != "" && Request.QueryString["CompCode"] != null)
                lbl_Head.Text = "PERMISES : " + Request.QueryString["CompCode"].ToString().Replace("~", "&");

            if (Request.QueryString["SampleMerchantName"] != null)
                if (Request.QueryString["SampleMerchantName"] != "" && Request.QueryString["SampleMerchantName"] != "0")
                    lbl_Head.Text = "SampleMerchantName : " + Request.QueryString["SampleMerchantName"].ToString().Replace("~", "&");

            if (Request.QueryString["Merchant"] != null)
                if (Request.QueryString["Merchant"] != "" && Request.QueryString["Merchant"] != "0")
                    lbl_Head.Text = "MERCHANT : " + Request.QueryString["Merchant"].ToString().Replace("~", "&");

            BindData();

            try
            {
                //DataTable dt = ggService.GetCompName(Session["CookieConnection"].ToString());
                //lbl_HeaderAddress.Text = dt.Rows[0][0].ToString() + "  " + dt.Rows[0][2].ToString();
                DataTable dt = ggService.GetCompanyName(Request.QueryString["CompCode"].ToString().Replace("~", "&"));
                lbl_HeaderAddress.Text = dt.Rows[0][0].ToString();// +"  " + dt.Rows[0][2].ToString();
                Label1.Text = "Date from " + Request.QueryString["FDate"].ToString() + " to " + Request.QueryString["TDate"].ToString();
            }
            catch
            {
            }
        }
    }

    public void BindData()
    {
        General objGen = new General();
        try
        {
            string str2 = "";
            string IsProjected = Request.QueryString["IsProjected"].ToString();

            string ProdMerchant = "", Buyer = "", Style = "", Brand = "", Merchant = "", CompCode = "", Segment = "", Type = "PCS", BuyerID = "", Season = "0"
                , DelDateType = "1", Status = "8", statusType = "", BuyingHouse = "", WithValue = "0", WashProcess = "", ReportType = "", Currency = "",TBD="0";

            if (Request.QueryString["ProdMerchant"] != null)
                ProdMerchant = Request.QueryString["ProdMerchant"].ToString();
            if (Request.QueryString["Buyer"] != null)
                Buyer = Request.QueryString["Buyer"].ToString().Replace("~", "&");
            if (Request.QueryString["Style"] != null)
                Style = Request.QueryString["Style"].ToString();
            if (Request.QueryString["Brand"] != null)
                Brand = Request.QueryString["Brand"].ToString().Replace("~", "&");
            if (Request.QueryString["Merchant"] != null)
                Merchant = Request.QueryString["Merchant"].ToString();
            if (Request.QueryString["CompCode"] != null)
                CompCode = Request.QueryString["CompCode"].ToString();
            if (Request.QueryString["Segment"] != null)
                Segment = Request.QueryString["Segment"].ToString();

            if (Request.QueryString["Type"] != null)
                Type = Request.QueryString["Type"].ToString();

            if (Request.QueryString["BuyerID"] != null)
                BuyerID = Request.QueryString["BuyerID"].ToString();

            if (Request.QueryString["Season"] != null)
                Season = Request.QueryString["Season"].ToString();

            if (Request.QueryString["DelDateType"] != null)
                DelDateType = Request.QueryString["DelDateType"].ToString();

            if (Request.QueryString["Status"] != null)
                Status = Request.QueryString["Status"].ToString();

            if (Request.QueryString["statusType"] != null)
                statusType = Request.QueryString["statusType"].ToString();

            if (Request.QueryString["BuyingHouse"] != null)
                BuyingHouse = Request.QueryString["BuyingHouse"].ToString();

            if (Request.QueryString["WithValue"] != null)
                WithValue = Request.QueryString["WithValue"].ToString();

            if (Request.QueryString["WashProcess"] != null)
                WashProcess = Request.QueryString["WashProcess"].ToString();

            if (Request.QueryString["ReportType"] != null)
                ReportType = Request.QueryString["ReportType"].ToString();

            if (Request.QueryString["Currency"] != null)
                Currency = Request.QueryString["Currency"].ToString();

            if (Request.QueryString["TBD"] != null)
                TBD = Request.QueryString["TBD"].ToString();

            //if (Request.QueryString["ReportType"] != null)
            //    str2 = "[SP_GenrateGraph] '" + Request.QueryString["FDate"].ToString() + "','" + Request.QueryString["TDate"].ToString() + "',3,1,'" + Request.QueryString["CompCode"].ToString().Trim()
            //        + "','" + Request.QueryString["Buyer"].ToString().Trim().Replace("~", "&") + "','" + Request.QueryString["Merchant"].ToString().Trim() + "','"
            //        + Request.QueryString["ProdMerchant"].ToString().Trim() + "','" + Request.QueryString["ReportType"].ToString().Trim()
            //        + "',0,'" + Segment + "','" + Type + "','" + Season + "'";

            //else if (Request.QueryString["Style"] != null)
            //    str2 = "sp_OrderQtyGraph '" + Request.QueryString["FDate"].ToString() + "','" + Request.QueryString["TDate"].ToString() + "','" + IsProjected + "','" + 7 + "','" + Request.QueryString["CompCode"].ToString().Replace("~", "&") + "','" + Request.QueryString["Buyer"].ToString().Replace("~", "&") + "','" + Request.QueryString["Style"].ToString().Replace("~", "&") + "','','','','',1,'" + Segment + "','" + Type + "'";
            //else if (Buyer != "")
            //{
            //    if (Request.QueryString["CompCode"] != null && Request.QueryString["CompCode"].ToString() != "")
            //        str2 = "sp_OrderQtyGraph '" + Request.QueryString["FDate"].ToString() + "','" + Request.QueryString["TDate"].ToString() + "','" + IsProjected + "','" + 14 + "','" + Request.QueryString["CompCode"].ToString().Replace("~", "&") + "','" + Request.QueryString["Buyer"].ToString().Replace("~", "&") + "','','','','','" + Brand + "',1,'" + Segment + "','" + Type + "'";
            //    else
            //        str2 = "sp_OrderQtyGraph '" + Request.QueryString["FDate"].ToString() + "','" + Request.QueryString["TDate"].ToString() + "','" + IsProjected + "','" + 11 + "','','" + Request.QueryString["Buyer"].ToString().Replace("~", "&") + "','','','','','" + Brand + "',1,'" + Segment + "','" + Type + "'";
            //}
            //else if (ProdMerchant != "")
            //    str2 = "sp_OrderQtyGraph '" + Request.QueryString["FDate"].ToString() + "','" + Request.QueryString["TDate"].ToString() + "','" + IsProjected + "','" + 17 + "','" + Request.QueryString["CompCode"].ToString().Replace("~", "&") + "','','','','','" + ProdMerchant.ToString().Replace("~", "&") + "','',1,'" + Segment + "','" + Type + "'";
            //else if (Merchant != "")
            //    str2 = "sp_OrderQtyGraph '" + Request.QueryString["FDate"].ToString() + "','" + Request.QueryString["TDate"].ToString() + "','" + IsProjected + "','" + 13 + "','" + CompCode + "','','','" + Merchant.ToString().Replace("~", "&") + "','','','',1,'" + Segment + "','" + Type + "'";
            //else if (CompCode != "")
            //    str2 = "sp_OrderQtyGraph '" + Request.QueryString["FDate"].ToString() + "','" + Request.QueryString["TDate"].ToString() + "','" + IsProjected + "','" + 12 + "','" + CompCode.ToString().Replace("~", "&") + "','','','','','','',1,'" + Segment + "','" + Type + "'";

            str2 = "sp_OrderQtyGraph '" + Request.QueryString["FDate"].ToString() + "','" + Request.QueryString["TDate"].ToString() + "','"
                + IsProjected + "',19,'" + CompCode.ToString().Replace("~", "&") + "','" + Buyer + "','" + Style + "','" + Merchant + "','','"
                + ProdMerchant + "','" + Brand + "',1,'" + Segment + "','" + Type + "','" + BuyerID + "' ,0,'" + Season + "','" + DelDateType
                + "'," + Status + ",'" + statusType + "','" + BuyingHouse + "','" + WashProcess + "','" + ReportType + "','" + objGen.GetUser() + "','" + Currency + "','" + TBD + "'";

            // Brand

            DataTable dt;
            //if (Request.QueryString["ReportType"] != null)
            //    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str2).Tables[2];
            //else
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str2).Tables[0];

            string str = "";

            lblDate.Text = Request.QueryString["FDate"].ToString() + " To " + Request.QueryString["TDate"].ToString();
            str = " <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            str += " <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
            str += " <td align='left' valign='top' style='font-weight: bold'>S.No.</td>";
            str += " <td align='left' valign='top' style='font-weight: bold'>Merchant Name</td>";
            // if ((Request.QueryString["Buyer"] != null && Request.QueryString["CompCode"] == null) || Request.QueryString["Merchant"] != null)
            //foreach (DataColumn col in dt.Columns)
            //{ 
            //    if (col.ColumnName == "StyleOnly")
            //        str += " <td align='left' valign='top' style='font-weight: bold'>Premises</td>";
            //}
            str += " <td align='left' valign='top' style='font-weight: bold'>Prod. Premises</td>";
            str += " <td align='left' valign='top' style='font-weight: bold;text-align:left'>Buyer</td>";
            str += " <td align='left' valign='top' style='font-weight: bold;text-align:left'>Style No</td>";
            str += " <td align='left' valign='top' style='font-weight: bold;text-align:left'>Key#</td>";
            str += " <td align='left' valign='top' style='font-weight: bold;text-align:left'>Brand</td>";
            str += " <td align='left' valign='top' style='font-weight: bold;text-align:left'>Garment Description</td>";

            //  if (WashProcess != "")
            str += " <td align='left' valign='top' style='font-weight: bold;text-align:left'>Wash Process</td>";
            str += " <td align='left' valign='top' style='font-weight: bold;text-align:left'>Wash Premises</td>";

            str += " <td align='left' valign='top' style='font-weight: bold;text-align:left'>Unit</td>";
            str += " <td align='left' valign='top' style='font-weight: bold;text-align:left'>Currency</td>";
            str += " <td align='right' valign='top' style='font-weight: bold;text-align:right'>Quantity</td>";
            str += " <td align='right' valign='top' style='font-weight: bold;text-align:right;'></td>";
            str += " <td align='right' valign='top' style='font-weight: bold;text-align:right;width:60px'>Rate</td>";
            if (WithValue.Contains("1"))
                str += " <td align='right' valign='top' style='font-weight: bold;text-align:right;width:60px'>Value</td>";
            if (WithValue.Contains("2"))
                str += " <td align='right' valign='top' style='font-weight: bold;text-align:right;width:60px'>Value (Rs.)</td>";
            str += " <td align='left' valign='top' style='font-weight: bold;text-align:left'>Ex-Factory Date</td>";
            str += " <td align='left' valign='top' style='font-weight: bold;text-align:left'>Delivery Date</td>";
            str += " <td align='left' valign='top' style='font-weight: bold;text-align:left'>Mode</td>";

            str += " </tr>";

            string GroupName = "", MerchantName = "";
            int rcnt = 1, groupCnt = 1, imgCnt = 0;// PREMISES = 0;

            if (dt.Rows.Count > 0)
            {
                DataTable dt_uniqe = new DataTable();
                dt_uniqe = dt.DefaultView.ToTable(true, "GroupName", "Merchant");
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
                        else if (GroupName != dt_filtered.Rows[i]["GroupName"].ToString() || MerchantName != dt_filtered.Rows[i]["Merchant"].ToString())
                        {
                            str += "<tr >";
                            str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                            str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                            str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                            // if (WashProcess != "")
                            str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                            str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                            str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                            str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                            str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                            str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                            str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                            str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                            str += "<td align='left' valign='top'  style='font-weight: bold'>Total</td>";
                            str += "<td align='right' valign='top' style='font-weight: bold'>" + dt.Compute("SUM(QUANTITY)", "GroupName ='" + GroupName + "' and Merchant = '" + MerchantName + "' ").ToString() + "</td>";
                            str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                            str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                            if (WithValue.Contains("1"))
                                str += "<td align='right' valign='top'    style='font-weight: bold'>" + Convert.ToSingle(dt.Compute("SUM(valueInUSD)", "GroupName ='" + GroupName + "' and Merchant = '" + MerchantName + "' ").ToString()).ToString("########.0") + "</td>";
                            if (WithValue.Contains("2"))
                                str += "<td align='right' valign='top'    style='font-weight: bold'>" + Convert.ToSingle(dt.Compute("SUM(value)", "GroupName ='" + GroupName + "' and Merchant = '" + MerchantName + "' ").ToString()).ToString("########.0") + "</td>";
                            //str += "<td align='right' valign='top' colspan='2'  style='font-weight: bold'></td>";
                            str += "<td align='right' valign='top' style='font-weight: bold'></td>";
                            str += "<td align='right' valign='top' style='font-weight: bold'></td>";
                            str += "<td align='right' valign='top' style='font-weight: bold'></td>";
                            str += " </tr>";
                            GroupName = dt_filtered.Rows[i]["GroupName"].ToString();
                            groupCnt++;
                        }
                        //PREMISES = 0;
                        MerchantName = dt_uniqe.Rows[j]["Merchant"].ToString();
                        string style = "";
                        if (dt_filtered.Rows[i]["Projected"].ToString() == "1")
                        {
                            style = " Style='background-color: #0ff3;' ";
                        }

                        str += "<tr " + style + ">";
                        str += "<td align='center' valign='top'>" + (i + 1).ToString() + " </td>";
                        if (i == 0)
                        {
                            if (dt_filtered.Rows.Count <= 1)
                                str += "<td align='left' valign='top' Style='Font-weight:bold' >" + dt_filtered.Rows[i]["Merchant"].ToString() + " </td>";
                            else
                                str += "<td align='left' valign='top' Style='Font-weight:bold' Rowspan=" + dt_filtered.Rows.Count + ">" + dt_filtered.Rows[i]["Merchant"].ToString() + " </td>";
                        }
                        //if ((Request.QueryString["Buyer"] != null && Request.QueryString["CompCode"] == null) || Request.QueryString["Merchant"] != null)
                        //{
                        if (i == 0)
                        {
                            // PREMISES = 1;
                            DataView dv2 = new DataView(dt_filtered);
                            dv2.RowFilter = "PREMISES='" + dt_filtered.Rows[i]["PREMISES"].ToString() + "' ";
                            DataTable dt_filtered2 = dv2.ToTable();

                            if (dv2.Count <= 1)
                                str += "<td align='left' valign='top' >" + dt_filtered.Rows[i]["PREMISES"].ToString() + " </td>";
                            else
                                str += "<td align='left' valign='top' Rowspan='" + dv2.Count + "'>" + dt_filtered.Rows[i]["PREMISES"].ToString() + " </td>";
                        }
                        else
                        {
                            if (dt_filtered.Rows[i - 1]["PREMISES"].ToString() != dt_filtered.Rows[i]["PREMISES"].ToString()
                               )
                            {
                                // PREMISES = 1;
                                DataView dv2 = new DataView(dt_filtered);
                                dv2.RowFilter = "PREMISES='" + dt_filtered.Rows[i]["PREMISES"].ToString() + "' ";
                                DataTable dt_filtered2 = dv2.ToTable();

                                str += "<td align='left' valign='top' Rowspan='" + dv2.Count + "'>" + dt_filtered.Rows[i]["PREMISES"].ToString() + " </td>";
                            }
                        }
                        //}

                        str += "<td align='left' valign='top'>" + dt_filtered.Rows[i]["Alias"].ToString() + " </td>";

                        string link = "<a href=\"#\" onClick=\"javascript:window.open('/ExportOrder/Report/OrderSummarySheet/OrderSummarySheet.aspx?Key_Number=" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "&FinId=1','_Blank','width=1200,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt_filtered.Rows[i]["STYLENO"].ToString() + "</a>";

                        //if (dt_filtered.Rows[i]["StyleRow"].ToString() == "1")
                        //    str += "<td align='left' valign='center' rowspan='" + dt_filtered.Rows[i]["StyleCnt"].ToString() + "'>" + link + " </td>";

                        str += "<td align='left' valign='center' >" + obj.ReplaceStyleText(link, dt_filtered.Rows[i]["STYLENO"].ToString(), dt_filtered.Rows[i]["KEY_NUMBER"].ToString()) + " </td>";
                        str += "<td align='left' valign='top'>" + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + " </td>";
                        str += "<td align='left' valign='top'>" + dt_filtered.Rows[i]["brand"].ToString() + " </td>";
                        //   str += "<td align='left' valign='top'>" + dt_filtered.Rows[i]["DESCRIPTION"].ToString() + " </td>";

                        if (dt_filtered.Rows[i]["ImageID"].ToString() == "" || dt_filtered.Rows[i]["ImageID"].ToString() == "0")
                        {
                            str += " <td align='left' valign='top'>" + dt_filtered.Rows[i]["DESCRIPTION"].ToString() + "</td>";
                        }
                        else
                        {
                            str += " <td align='left' valign='top' onmouseout='MouseOut(" + imgCnt + ",event)'  ><a style='display:none' id='ImageID-" + imgCnt + "' href='/ExportOrder/Search/ImageHander.ashx?ImgID=" + dt_filtered.Rows[i]["ImageID"].ToString() + "'></a><a onmouseover='MouseOver(" + imgCnt + ",event)' href='javascript:void(0)'>" + dt_filtered.Rows[i]["DESCRIPTION"].ToString() + "<a></td>";
                        }
                        imgCnt++;

                        //     if (WashProcess != "")
                        str += "<td align='left' valign='top'>" + dt_filtered.Rows[i]["WashProcess"].ToString() + " </td>";
                        str += "<td align='left' valign='top'>" + dt_filtered.Rows[i]["WashPremises"].ToString() + " </td>";

                        str += "<td align='left' valign='top'>" + dt_filtered.Rows[i]["TYPE"].ToString() + " </td>";
                        str += "<td align='left' valign='top'>" + dt_filtered.Rows[i]["Currency_Type"].ToString() + " </td>";

                        link = "<a href=\"#\" onClick=\"javascript:window.open('/ExportOrder/Report/OrderSummarySheet/OrderSummarySheet.aspx?Key_Number="
                            + dt_filtered.Rows[i]["KEY_NUMBER"].ToString() + "&StyleNO=" + dt_filtered.Rows[i]["STYLENO"].ToString() + "&Garment="
                            + dt_filtered.Rows[i]["DESCRIPTION"].ToString() + "&Currency=" + dt_filtered.Rows[i]["Currency_Type"].ToString() + "&Rate="
                            + dt_filtered.Rows[i]["ord_rate"].ToString() + "&Exfact=" + dt_filtered.Rows[i]["ExFactDate"].ToString() + "&Delivery="
                            + dt_filtered.Rows[i]["DeliveryDate"].ToString() + "&Mode=" + dt_filtered.Rows[i]["FIRST_MODE"].ToString() + "','_Blank','width=1200,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt_filtered.Rows[i]["QUANTITY"].ToString() + "</a>";

                        str += "<td align='right' valign='top'>" + link + " </td>";
                        str += "<td align='right' valign='top'><span Style='font-size:xx-small;font-style: italic'>" + (dt_filtered.Rows[i]["Approx"].ToString() == "TBD" ? "TBD" : "") + "</span> </td>";
                        str += "<td align='right' valign='top'>" + dt_filtered.Rows[i]["ord_rate"].ToString() + " </td>";
                        if (WithValue.Contains("1"))
                            str += "<td align='right' valign='top'>" + Convert.ToSingle(dt_filtered.Rows[i]["valueInUSD"].ToString()).ToString("########.0") + " </td>";
                        if (WithValue.Contains("2"))
                            str += "<td align='right' valign='top'>" + Convert.ToSingle(dt_filtered.Rows[i]["value"].ToString()).ToString("########.0") + " </td>";
                        str += "<td align='left' valign='top'>" + dt_filtered.Rows[i]["ExFactDate"].ToString() + " </td>";
                        str += "<td align='left' valign='top'>" + dt_filtered.Rows[i]["DeliveryDate"].ToString() + " </td>";
                        str += "<td align='left' valign='top'>" + dt_filtered.Rows[i]["FIRST_MODE"].ToString() + " </td>";
                        // str += "<td align='left' valign='top'>" + dt_filtered.Rows[i][""].ToString() + " </td>";
                        str += " </tr>";

                    }

                }

                if (groupCnt > 1)
                {
                    str += "<tr >";
                    str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                    str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                    str += "<td align='left' valign='top' style='font-weight: bold'></td>";

                    //if (WashProcess != "")
                    str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                    str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                    str += "<td align='left' valign='top' style='font-weight: bold'></td>";

                    str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                    str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                    str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                    str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                    str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                    str += "<td align='left' valign='top'  style='font-weight: bold'>Total</td>";
                    str += "<td align='right' valign='top'    style='font-weight: bold'>" + dt.Compute("SUM(QUANTITY)", "GroupName ='" + GroupName + "' and Merchant = '" + MerchantName + "' ").ToString() + "</td>";
                    str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                    str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                    if (WithValue.Contains("1"))
                        str += "<td align='right' valign='top'    style='font-weight: bold'>" + Convert.ToSingle(dt.Compute("SUM(valueInUSD)", "GroupName ='" + GroupName + "' and Merchant = '" + MerchantName + "' ").ToString()).ToString("########.0") + "</td>";
                    if (WithValue.Contains("2"))
                        str += "<td align='right' valign='top'    style='font-weight: bold'>" + Convert.ToSingle(dt.Compute("SUM(value)", "GroupName ='" + GroupName + "' and Merchant = '" + MerchantName + "' ").ToString()).ToString("########.0") + "</td>";
                    str += "<td align='right' valign='top' style='font-weight: bold'></td>";
                    str += "<td align='right' valign='top' style='font-weight: bold'></td>";
                    str += "<td align='right' valign='top' style='font-weight: bold'></td>";
                    str += " </tr>";
                }

                str += "<tr >";
                //if ((Request.QueryString["Buyer"] != null && Request.QueryString["CompCode"] != null) || (Request.QueryString["Buyer"] == null && Request.QueryString["CompCode"] != null))
                //    str += "<td align='left' valign='top' colspan='6'  style='font-weight: bold'>Total</td>";
                //else
                // if (WashProcess != "")
                str += "<td align='right' valign='top' colspan='12'  style='font-weight: bold'>Grand Total</td>";
                //  else
                //    str += "<td align='right' valign='top' colspan='9'  style='font-weight: bold'>Grand Total</td>";
                str += "<td align='right' valign='top'    style='font-weight: bold'>" + dt.Compute("SUM(QUANTITY)", "").ToString() + "</td>";
                str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                str += "<td align='left' valign='top' style='font-weight: bold'></td>";
                if (WithValue.Contains("1"))
                    str += "<td align='right' valign='top'    style='font-weight: bold'>" + Convert.ToSingle(dt.Compute("SUM(valueInUSD)", "").ToString()).ToString("########.0") + "</td>";
                if (WithValue.Contains("2"))
                    str += "<td align='right' valign='top'    style='font-weight: bold'>" + Convert.ToSingle(dt.Compute("SUM(value)", "").ToString()).ToString("########.0") + "</td>";
                str += "<td align='right' valign='top' style='font-weight: bold'></td>";
                str += "<td align='right' valign='top' style='font-weight: bold'></td>";
                str += "<td align='right' valign='top' style='font-weight: bold'></td>";
                str += " </tr>";

            }
            else
            {
                str += "<tr >";
                str += "<td align='left' valign='top' colspan='11'  style='font-weight: bold'>No Records Found. </td>";
                str += " </tr>";
            }

            Literal1.Text = str;
        }
        catch
        { }
    }
}