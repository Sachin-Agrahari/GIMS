using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using EntityClass;
using DataAccess;
using Telerik.Web;
using System.Data;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Drawing;
using Telerik.Web.UI.GridExcelBuilder;
using System.Web.Services;
using System.Web.Script.Services;

public partial class TandAapproval_MarchentUC : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //  BindReport(HMerchantKey.Value);
        // BindReport(string Buyer, string StyleNumber, string KeyNumber)
    }

    public DataTable GetBOMDtls(string KeyNo)
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect = "select *,isnull(t1.SMV,0) as SMVN,style_size_delivery.Status,CONVERT(varchar(20),t1.ORDER_DATE,106) as ORDER_DATE1,CONVERT(varchar(20),t1.Ex_Factory_Date,106) as Ex_Factory_Date1," +
                                " CONVERT(varchar(20),t1.First_delivery_date,106) as First_delivery_date1," +
                                " CONVERT(varchar(20),t1.SECOND_DELIVERY_DATE,106) as SECOND_DELIVERY_DATE1," +
                                " CONVERT(varchar(20),t1.Ex_Factory_Date,106) as Ex_Factory_Date1," +
                                " CONVERT(varchar(20),t1.PCD,106) as PCD1,t1.ord_rate+' '+t1.Currency_Type AS FOB,PONUMBER,case when t1.DELVERY_TERM ='FOB' then t1.ord_rate +' ' +t1.Currency_Type Else t1.DELVERY_TERM+' '+ t1.ord_rate +' ' +t1.Currency_Type end FOBC,EO.Buyer_name  " +
                                " from vwConsolidate_Export_Order as t1 " +
                                " left join Export_Order EO on EO.Key_Number = t1.Key_number" +
                                " inner join style_size_delivery on t1.Edp_Number= style_size_delivery.EDP_Number and t1.Key_Number= style_size_delivery.Key_Number ";
            StrSelect += " where t1.key_number = '" + KeyNo + "' and StyleID =" + HMerchantStyle.Value + " ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;
    }

    //public void BindReport(string Buyer, string StyleNumber, string KeyNumber)
    public void BindReport(string KeyNumber)
    {
        CultureInfo ci = new CultureInfo("en-GB");
        string Buyer, StyleNumber;
        DataTable dt = GetBOMDtls(KeyNumber);
        //PrintRpt.Visible = true;
        //tblReport.Visible = true;

        GGWebService Service = new GGWebService();

        DataTable DTCompname = Service.GetCompName(dt.Rows[0]["Compcode"].ToString());
        lblCompanyName.Text = DTCompname.Rows[0]["COMPANY"].ToString();
        lblCompPremises.Text = DTCompname.Rows[0]["premises"].ToString();
        Buyer = dt.Rows[0]["Buyer_Name"].ToString();
        StyleNumber = dt.Rows[0]["StyleNO"].ToString();
        ReportPart(Buyer, StyleNumber, KeyNumber);
        lblStyleNo.Text = StyleNumber;
        try
        {
            lblOrderDate.Text = (Convert.ToString(dt.Rows[0]["ORDER_DATE1"]) == "" ? " " : (Convert.ToDateTime(Convert.ToDateTime(dt.Rows[0]["ORDER_DATE1"], ci)).ToString("dd-MMM-yyyy")));

        }
        catch
        {
            lblOrderDate.Text = dt.Rows[0]["ORDER_DATE1"].ToString();
        }
        lblDescRep.Text = dt.Rows[0]["long_description"].ToString();
        lblBuyerRep.Text = Buyer;

        lblBrand.Text = dt.Rows[0]["brand"].ToString();
        lblSMV.Text = dt.Rows[0]["SMV"].ToString();
        lblPCD.Text = dt.Rows[0]["PCD1"].ToString();
        lblSeason.Text = dt.Rows[0]["Season"].ToString();
        lblPremises.Text = dt.Rows[0]["PREMISES"].ToString();
        lblFOB.Text = dt.Rows[0]["FOB"].ToString();
        lblMerRep.Text = dt.Rows[0]["ProdMerchant"].ToString();
        imgCloth.ImageUrl = "getBOMimg.aspx?id=" + dt.Rows[0]["SpecSheetID"].ToString() + "";
        //**************************Start Buy Order ****************

        string sqrQry = "OL_BindMerchantReport '','N','4','All','','','" + dt.Rows[0]["Buyer_Name2"] + "','0','" + HMerchantStyle.Value + "','','N','N','','0'";
        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, sqrQry);

        DataTable dtRPT = ds.Tables[2];// GetBOMDtlsRPT(KeyNumber);
        if (dtRPT.Rows.Count > 0)
        {
            //GV__BOM.DataSource = dt;
            //GV__BOM.DataBind();
            string strBuyerOrder = "";
            double sum1 = 0, sum2 = 0, sum3 = 0, sum4 = 0, sum5 = 0;

            strBuyerOrder += "<table width='100%' border='1' cellspacing='0' cellpadding='1' bordercolor='#7e7e7e' style='font: normal 10px   Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            strBuyerOrder += "<tr style='background-color: #c0c0c0'><td colspan='9' align='center' style='font: bold 12px /25px Arial, Helvetica, sans-serif;'>Buyer Order </td><td align='right'>";
            //strBuyerOrder += " <a title='Large Size' href='/ReportView/BuyerOrderVw.aspx?ID=" + KeyNumber + "' target='_blank'><img src='/images/magnifier.png' height='25' width='25' /> </a> ";
            strBuyerOrder += " </td></tr>";
            //strBuyerOrder += "<tr style='background-color: #c0c0c0'><td colspan='8' align='center' style='font: bold 12px /25px Arial, Helvetica, sans-serif;'>Buyer Order &nbsp; <a href='../ReportView/BuyerOrderVw.aspx?ID=" + ddlKeyNo.SelectedValue.ToString() + "' target='_blank' onclick='window.open(this.href, 'mywin','left=20,top=20,width=500,height=500,toolbar=1,resizable=0'); return false;'>Large View</a></td></tr>";



            strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'><td align='left' valign='top' style='font-weight:bold'>Po No.</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Colour</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Qty</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Cut<br>Qty</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Ex Factory</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Ex Country</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Ship<br>Qty</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Bal<br>Qty</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Desti-<br>nation</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Mode</td></tr>";
            for (int i = 0; i < dtRPT.Rows.Count; i++)
            {
                if (dtRPT.Rows[i]["colour"].ToString() == "ZZZZZZZZZZ" || dtRPT.Rows[i]["fab_Premises"].ToString() == "COLOUR")
                    break;
                sum1 += Convert.ToDouble(Convert.ToString(dtRPT.Rows[i]["quantity"]) == "" ? 0 : dtRPT.Rows[i]["quantity"]);
                sum5 += Convert.ToDouble(Convert.ToString(dtRPT.Rows[i]["Cut_Ord_Qty"]) == "" ? 0 : dtRPT.Rows[i]["Cut_Ord_Qty"]);
                sum2 += Convert.ToDouble(Convert.ToString(dtRPT.Rows[i]["Cut_rec_Qty"]) == "" ? 0 : dtRPT.Rows[i]["Cut_rec_Qty"]);
                sum3 += Convert.ToDouble(Convert.ToString(dtRPT.Rows[i]["Shipped_Qty"]) == "" ? 0 : dtRPT.Rows[i]["Shipped_Qty"]);
                sum4 += Convert.ToDouble((Convert.ToString(dtRPT.Rows[i]["quantity"]) == "" ? 0 : Convert.ToDecimal(dtRPT.Rows[i]["quantity"])) - (Convert.ToString(dtRPT.Rows[i]["Shipped_Qty"]) == "" ? 0 : Convert.ToDecimal(dtRPT.Rows[i]["Shipped_Qty"])));

                strBuyerOrder += "<tr><td align='left' valign='top'>" + dtRPT.Rows[i]["PONUmber"] + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + dtRPT.Rows[i]["colour"] + "</td>";
                strBuyerOrder += "<td align='right' valign='top'>" + dtRPT.Rows[i]["quantity"] + "</td>";
                strBuyerOrder += "<td align='right' valign='top'>" + dtRPT.Rows[i]["Cut_Ord_Qty"] + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + (Convert.ToString(dtRPT.Rows[i]["First_delivery_date"]) == "" ? " " : (Convert.ToDateTime(dtRPT.Rows[i]["First_delivery_date"]).ToString("dd-MMM"))) + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + (Convert.ToString(dtRPT.Rows[i]["SECOND_DELIVERY_DATE"]) == "" ? " " : (Convert.ToDateTime(dtRPT.Rows[i]["SECOND_DELIVERY_DATE"]).ToString("dd-MMM"))) + "</td>";
                strBuyerOrder += "<td align='right' valign='top'>" + dtRPT.Rows[i]["Shipped_Qty"] + "</td>";

                strBuyerOrder += "<td align='right' valign='top'>" + ((Convert.ToString(dtRPT.Rows[i]["quantity"]) == "" ? 0 : Convert.ToDecimal(dtRPT.Rows[i]["quantity"])) - (Convert.ToString(dtRPT.Rows[i]["Shipped_Qty"]) == "" ? 0 : Convert.ToDecimal(dtRPT.Rows[i]["Shipped_Qty"]))) + "</td>";

                strBuyerOrder += "<td align='left' valign='top'>" + dtRPT.Rows[i]["Country"] + "</td>";

                if (dtRPT.Rows[i]["First_Mode"].ToString().ToLower().Equals("air"))
                    strBuyerOrder += "<td align='left' valign='top' Style='color:red;font-weight:bold;background-color:silver;font-size:12px'>" + dtRPT.Rows[i]["First_Mode"].ToString() + "</td>";
                else
                    strBuyerOrder += "<td align='left' valign='top'>" + dtRPT.Rows[i]["First_Mode"] + "</td></tr>";


            }
            strBuyerOrder += "<tr><td colspan='8'>&nbsp;</td></tr>";

            strBuyerOrder += "<tr><td align='left' valign='top'><b>Total Qty</b></td>";
            strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
            strBuyerOrder += "<td align='right' valign='top'><b>" + sum1 + "</b></td>";
            strBuyerOrder += "<td align='right' valign='top'><b>" + sum2 + "</b></td>";
            strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
            strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
            strBuyerOrder += "<td align='right' valign='top'><b>" + sum3 + "</b></td>";
            strBuyerOrder += "<td align='right' valign='top'><b>" + sum4 + "</b></td>";
            strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
            strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td></tr>";
            strBuyerOrder += "</table>";
            litBuyerOrder.Text = strBuyerOrder;

            lblCuttingRecv.Text = sum2.ToString();
            lblCuttingOrder.Text = sum5.ToString();
        }
        //**************************End Buy Order ****************


        DataTable dtProc = GetProcess(KeyNumber);
        if (dtProc.Rows.Count > 0)
        {
            //trProcess.Visible = true;
            //GV__BOM.DataSource = dt;
            //GV__BOM.DataBind();

            string strTable = "<table width='100%' border='1' cellspacing='0' cellpadding='1' bordercolor='#7e7e7e' style='font: normal 10px   Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            strTable = "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border-left:none;border-right:none'>";
            //strTable += "<tr style='background-color: #c0c0c0'>";
            ;
            strTable += "<td colspan='4' align='center' style='font: bold 12px /25px Arial, Helvetica, sans-serif;'>Production Status</td>";
            strTable += "<td align='right'>";
            //strTable += "<a title='Report' href='javascript:popitup3(\"?keyno=" + KeyNumber + "&Buyer=" + Buyer.Replace("&", "amp;") + "~" + StyleNumber + "\")'><img src='/images/ddreport.png' height='25' width='25' /></a>&nbsp;&nbsp;";
            //strTable += "<a title='Large Size' href='/ReportView/Process.aspx?ID=" + KeyNumber + "' target='_blank'><img src='/images/magnifier.png' height='25' width='25' /></a>";
            strTable += "</td></tr>";

            strTable += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border-left:none;border-right:none'>";
            strTable += "<td style='padding:4px; border-bottom:solid 2px #000000'><strong>Process Type</strong></td>";
            strTable += "<td style='padding:4px; border-bottom:solid 2px #000000'><strong>Process</strong></td>";
            strTable += "<td style='padding:4px;text-align:right; border-bottom:solid 2px #000000'><strong>Order</strong></td>";
            strTable += "<td style='padding:4px;text-align:right; border-bottom:solid 2px #000000'><strong>Receive</strong></td>";
            strTable += "<td style='padding:4px;text-align:right; border-bottom:solid 2px #000000'><strong>Balance</strong></td>";
            strTable += "</tr>";


            for (int i = 0; i < dtProc.Rows.Count; i++)
            {
                strTable += "<tr style='border-left:none;border-right:none'>";
                strTable += "<td>" + dtProc.Rows[i]["PoProcessType"] + "</td>";
                strTable += "<td>" + dtProc.Rows[i]["Embtype"] + "</td>";
                strTable += "<td style='text-align:right;'>" + dtProc.Rows[i]["OrderQty"] + "</td>";
                strTable += "<td style='text-align:right;'>" + dtProc.Rows[i]["ReceivedQty"] + "</td>";
                strTable += "<td style='text-align:right;' >" + dtProc.Rows[i]["BalQty"] + "</td>";
                strTable += "</tr>";
            }
            //strTable += "</table>";
            litProcess.Text = strTable;
        }
    }

    public void ReportPart(string Buyer, string StyleNumber, string KeyNumber)
    {
        CultureInfo ci = new CultureInfo("en-GB");

        #region Fabric Status
        //**************************Start Fabric Status ****************
        string strFabric = GetFabricStatus(Convert.ToString(KeyNumber));
        litFabricStatus.Text = strFabric;

        //******************************End Fabric Status ******************
        #endregion
        #region TA Status
        //**************************Start TA Status **********************

        //DataTable dtta = GetTAStatus("12-8038");
        // DataTable dtta = TimeNAction.GetTNABuyerWise(DateTime.Now.AddYears(1), Session["CookieConnection"].ToString(), Convert.ToString(KeyNumber));
        DataTable dtta = GetActData(Convert.ToString(KeyNumber));
        if (dtta.Rows.Count > 0)
        {
            //GV__BOM.DataSource = dt;
            //GV__BOM.DataBind();
            string strBuyerOrder = "";
            strBuyerOrder += "<table width='100%' border='1' cellspacing='0' cellpadding='1' bordercolor='#7e7e7e' style='font: normal 10px   Arial, Helvetica, sans-serif; border-collapse: collapse;'>";


            //************************* Start
            strBuyerOrder += "<tr style='background-color: #c0c0c0'><td colspan='4' align='center' style='font: bold 12px /25px Arial, Helvetica, sans-serif;'>T &amp; A Status  </td> </tr>";
            //strBuyerOrder += "<td  align='right'> <a title='Print' href='javascript:printTAStatus()'><img src='/images/printerImage.jpg' height='25' width='25' /></a></td></tr>";

            strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Activity</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Status</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Expc.<br/>Date</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Date</td>";

            //strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Log</td>";
            strBuyerOrder += "</tr>";
            for (int i = 0; i < dtta.Rows.Count; i++)
            {

                strBuyerOrder += "<tr><td align='left' valign='top'>" + dtta.Rows[i]["ACt_Name"] + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + dtta.Rows[i]["Status"] + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + (Convert.ToString(dtta.Rows[i]["Expc-Date"]) == "" ? " " : (Convert.ToDateTime(Convert.ToDateTime(dtta.Rows[i]["Expc-Date"], ci)).ToString("dd-MMM"))) + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + (Convert.ToString(dtta.Rows[i]["Act_Complete_Date"]) == "" ? " " : (Convert.ToDateTime(Convert.ToDateTime(dtta.Rows[i]["Act_Complete_Date"], ci)).ToString("dd-MMM"))) + "</td>";

                strBuyerOrder += "</tr>";
            }

            strBuyerOrder += "</table>";

            litTAStatus.Text = strBuyerOrder;
        }

        //**************************End TA Status **********************
        #endregion
        #region Trim Status
        //***************************Start Trim Status ******************

        //DataTable dttrim = GetTrimStatus(Convert.ToString(KeyNumber));

        string st = GetTrimStatus(Convert.ToString(KeyNumber));
        litTrimStatus.Text = st;
        //**************************End Trim Status **********************
        #endregion

        //#region IE
        ////************************* Start IE Part ************************
        //double sum1 = 0.00, sum2 = 0.00, sum3 = 0.00;


        //try
        //{
        //    DataTable dtProc = GetIE(ddlStyle.SelectedValue.ToString(), ddlKeyNo.SelectedValue.ToString());

        //    string strTable = "";
        //    strTable += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border-left:none;border-right:none'>";

        //    if (dtProc.Rows.Count > 0)
        //    {
        //        strTable += "<tr style='background-color: #c0c0c0'><td colspan='3' align='center' style='font: bold 12px /25px Arial, Helvetica, sans-serif;'>IE Status</td><td align='right'><a title='Large Size' href='../ReportView/IEProcess.aspx?STLID=" + ddlStyle.SelectedValue.ToString() + "&Key=" + ddlKeyNo.SelectedValue.ToString() + "' target='_blank'><img src='../images/magnifier.png' height='25' width='25' /></a></td></tr>";

        //    }
        //    else
        //    {   
        //        strTable += "<tr style='background-color: #c0c0c0'><td colspan='3' align='center' style='font: bold 12px /25px Arial, Helvetica, sans-serif;'>IE Status</td><td align='right'>&nbsp;</td></tr>";
        //    }
        //    strTable += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border-left:none;border-right:none'>";
        //    strTable += "<td style='padding:4px; border-bottom:solid 2px #000000'><strong>Department</strong></td>";
        //    strTable += "<td style='padding:4px; border-bottom:solid 2px #000000'><strong>Cost</strong></td>";
        //    strTable += "<td style='padding:4px; border-bottom:solid 2px #000000'><strong>Output</strong></td>";
        //    strTable += "<td style='padding:4px; border-bottom:solid 2px #000000'><strong>Cost Per Pc.</strong></td>";
        //    strTable += "</tr>";

        //    if (dtProc.Rows.Count > 0)
        //    {

        //        int cnt = dtProc.Rows.Count;
        //        for (int i = 0; i < dtProc.Rows.Count; i++)
        //        {

        //            sum1 += Math.Round(Convert.ToDouble(Convert.ToString(dtProc.Rows[i]["TotalCost"]) == "" ? 0 : dtProc.Rows[i]["TotalCost"]), 2);
        //            sum2 += Math.Round(Convert.ToDouble(Convert.ToString(dtProc.Rows[i]["TotalQty"]) == "" ? 0 : dtProc.Rows[i]["TotalQty"]), 2);
        //            sum3 += Math.Round(Convert.ToDouble(Convert.ToString(dtProc.Rows[i]["CostperDay"]) == "" ? 0 : dtProc.Rows[i]["CostperDay"]), 2);

        //            strTable += "<tr style='border-left:none;border-right:none'>";
        //            //strTable += "<td><a title='Large Size' href='../DrillDownReport/ie-status.aspx?STLID=" + ddlStyle.SelectedValue.ToString() + "&Key=" + ddlKeyNo.SelectedValue.ToString() + "&PgName=" + dtProc.Rows[i]["DepartMent"].ToString() + "' target='_blank'>" + dtProc.Rows[i]["DepartMent"].ToString() + "</a></td>";

        //            strTable += "<td align='left'><a title='Report' href='javascript:popitup4(\"?STLID=" + ddlStyle.SelectedValue.ToString() + "&Key=" + ddlKeyNo.SelectedValue.ToString() + "&PgName=" + dtProc.Rows[i]["DepartMent"].ToString() + "\")'>" + dtProc.Rows[i]["DepartMent"].ToString() + "</a></td>";

        //            strTable += "<td align='right'>" + Convert.ToDecimal(dtProc.Rows[i]["TotalCost"]).ToString("N0") + "</td>";
        //            strTable += "<td align='right'>" + Convert.ToDecimal(dtProc.Rows[i]["TotalQty"]).ToString("N0") + "</td>";
        //            strTable += "<td align='right'>" + Math.Round(Convert.ToDecimal(dtProc.Rows[i]["CostperDay"].ToString()), 2).ToString("N") + "</td>";
        //            strTable += "</tr>";

        //        }

        //        strTable += "<tr style='border-left:none;border-right:none'>";
        //        strTable += "<td><strong>GRAND TOTAL</strong></td>";
        //        strTable += "<td align='right'><strong>" + sum1.ToString("N0") + "</strong></td>";
        //        strTable += "<td align='right'><strong>" + sum2.ToString("N0") + "</strong></td>";
        //        strTable += "<td align='right'><strong>" + Math.Round(Convert.ToDecimal(sum1 / sum2), 2).ToString("N") + "</strong></td>";
        //        strTable += "</tr>";

        //    }
        //    else
        //    {
        //        strTable += "<tr style='border-left:none;border-right:none'>";
        //        strTable += "<td rowspan='4'>No Record To Dispaly.</td>";
        //        strTable += "</tr>";
        //    }
        //    litIE.Text = strTable;

        //}
        //catch (Exception ex)
        //{

        //}

        ////************************* End IE Part ************************
        //#endregion
        //*******************End Report****************************************
    }

    public DataTable GetProcess(string KeyNo)
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect = "select * from Vw_Merchant_Status_ProdSummary where KeyNo = '" + KeyNo + "' ";
            StrSelect = " Sp_Merchant_ProdData '" + KeyNo + "'," + HMerchantStyle.Value + " ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }

    public DataTable GetActData(string KeyNo)
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect = "Sp_MerchantStatus_ActData '" + KeyNo + "'," + HMerchantStyle.Value + " ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }

    public DataTable GetBOMDtlsRPT(string KeyNo)
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect = "select *," +
            " CONVERT(nvarchar(20),First_delivery_date,103) as First_delivery_date1," +
            " CONVERT(nvarchar(20),SECOND_DELIVERY_DATE,103) as SECOND_DELIVERY_DATE1" +
            " from [vwConsolidate_Export_OrderRPT_Style] where key_number = '" + KeyNo + "' and StyleID = " + HMerchantStyle.Value + " ";


            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public string GetFabricStatus(string KeyNo)
    {
        string strBuyerOrder = "";

        DataTable dt1 = new DataTable();
        try
        {
            string StrSelect = "select *,CONVERT(nvarchar(10),Del_Date,103) as Del_Date," +
                " CONVERT(nvarchar(10),NuDel_Date,103) as NuDel_Date " +
                " from Vw_Merchant_Fabric_QQ_REQ_225_StyleID where Key_number = '" + KeyNo + "' and Style ORder By Fabric_type desc";

            StrSelect = " Sp_MS_Merchant_Fabric_QQ_REQ_225 'Y','" + KeyNo + "'," + HMerchantStyle.Value + " ";
            dt1 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];


            if (dt1.Rows.Count > 0)
            {

                strBuyerOrder += "<table width='100%' border='1' cellspacing='0' cellpadding='1' bordercolor='#7e7e7e' style='font: normal 10px   Arial, Helvetica, sans-serif; border-collapse: collapse;' id='tblFabric'>";
                strBuyerOrder += "<tr style='background-color: #c0c0c0'><td colspan='12' align='center' style='font: bold 12px /25px Arial, Helvetica, sans-serif;'>Fabric Status  </td> </tr>";

                //strBuyerOrder += "<td align='right'><a title='Report' href='javascript:popitup1(\"?keyno=" + KeyNumber + "&Buyer=" + Buyer.Replace("&", "amp;") + "~" + StyleNumber + "\")'><img src='/images/ddreport.png' height='25' width='25' /></a></td>";
                //strBuyerOrder += "<td align='right'> <a title='Large Size' href='/ReportView/FabricView.aspx?ID=" + KeyNumber.ToString() + "' target='_blank'><img src='/images/magnifier.png' height='25' width='25' /></a></td></tr>";


                strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'><td align='left' valign='top' style='font-weight:bold'>Supplier</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Fabric/<br>Type</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Qlty /<br>Colour</td>";

                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Req<br>Date</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Req<br>Raised</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Order<br>Date</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Order<br>Qty</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Recd<br>Qty</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Bal<br>Qty</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Supp.<br>Del.Dt.</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>End<br>Date</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>BulkIn<br>House</td></tr>";

                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    strBuyerOrder += "<tr><td rowspan='2' width='30%' align='left' valign='top'>" + dt1.Rows[i]["Vendor"] + "<br><span style='text-align:right'><b>Avg :</b>" + dt1.Rows[i]["Cutting_Avg"] + "</span></td>";
                    strBuyerOrder += "<td width='17%' align='left' valign='top'>" + dt1.Rows[i]["Fabric"] + "</td>";
                    strBuyerOrder += "<td width='13%' align='left' valign='top'>" + dt1.Rows[i]["Quality"] + "</td>";
                    strBuyerOrder += "<td align='right' valign='top'>" +
                        (Convert.ToString(dt1.Rows[i]["Req_Date"]) == "" ? " " : (Convert.ToDateTime(dt1.Rows[i]["Req_Date"]).ToString("dd-MMM")))
                        + "</td>";

                    //http://192.168.41.4:89/TandAapproval/Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=17-3045&MatId=2%20&Colorid=34633&Print=0&Size=0&AccType=&Type=F&Quality=1034&Process=DYED&Import=2&Units=MTR&Reorder=0


                    //   string URL = "/TandAapproval/Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + KeyNumber + "&MatId="
                    //+ dttrim.Rows[i]["AccessoryID"] + "&Colorid=" + ColourID + "&Print=0&Size=0&AccType="
                    //+ TypeID + "&Type=A&Quality=&Process=0&Import=0&Units=&Reorder=0";
                    //  URL = "javascript:window.open('" + URL + "";
                    //http://192.168.41.4:89/TandAapproval/POStatusPopUp.aspx?KeyNumber=17-3045&MatId=534&Colorid=34640&Print=0&Quality=1570&Type=F&Size=0&AccType=&Process=Washed&Import=2&Units=KGS


                    string URL = "/TandAapproval/Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + KeyNo + "&";
                    URL += "MatId=" + dt1.Rows[i]["FabricId"] + "&Colorid=" + dt1.Rows[i]["ColourId"] + "&Print=" + dt1.Rows[i]["PrintId"] + "&";
                    URL += "Size=0&AccType=&Type=F&Quality=" + dt1.Rows[i]["QualityId"] + "&Process=" + dt1.Rows[i]["Process"] + "&";
                    URL += "Import=" + dt1.Rows[i]["Import"] + "&Units=" + dt1.Rows[i]["UNITS"] + "&Reorder=0";

                    URL = "javascript:window.open('" + URL + "";

                    strBuyerOrder += "<td align='right' valign='top'> ";
                    strBuyerOrder += "<a herf=\"#\" onClick=\"" + URL + "','mywinProd','width=1200,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\"><u> "
                        + dt1.Rows[i]["Req_Qty"] + " </u> </a> </td> ";
                    //   strBuyerOrder += "<td align='right' valign='top'>" + dt1.Rows[i]["Req_Qty"] + "</td>";

                    string POURL = "/TandAapproval/POStatusPopUp.aspx?KeyNumber=" + KeyNo + "&";
                    POURL += "MatId=" + dt1.Rows[i]["FabricId"] + "&Colorid=" + dt1.Rows[i]["ColourId"] + "&Print=" + dt1.Rows[i]["PrintId"] + "&";
                    POURL += "Size=0&AccType=&Type=F&Quality=" + dt1.Rows[i]["QualityId"] + "&Process=" + dt1.Rows[i]["Process"] + "&";
                    POURL += "Import=" + dt1.Rows[i]["Import"] + "&Units=" + dt1.Rows[i]["UNITS"] + "&Reorder=0";
                    POURL = "javascript:window.open('" + POURL + "";

                    strBuyerOrder += "<td align='right' valign='top'>" +
                        (Convert.ToString(dt1.Rows[i]["PO_Date"]) == "" ? " " : (Convert.ToDateTime(dt1.Rows[i]["PO_Date"]).ToString("dd-MMM")))
                        + "</td>";
                    //  strBuyerOrder += "<td align='right' valign='top'>" + dt1.Rows[i]["Ordered_Qty"] + "</td>";

                    strBuyerOrder += "<td align='right' valign='top'> ";
                    strBuyerOrder += "<a herf=\"#\" onClick=\"" + POURL + "','mywinProd','width=1200,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\"><u>"
                            + dt1.Rows[i]["Ordered_Qty"] + " </u> </a> </td> ";

                    strBuyerOrder += "<td align='right' valign='top'>" + Math.Round(Convert.ToDecimal(Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : dt1.Rows[i]["Rec_Qty"]), 2) + "</td>";

                    if (((Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"])) - (Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"]))) > 0)
                    {

                        //strBuyerOrder += "<td align='right' valign='top'> ";
                        //strBuyerOrder += "<a herf=\"#\" onClick=\"" + POURL + "','mywinProd','width=1200,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\"><u><b>+" + Math.Round(Convert.ToDecimal((Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"])) - (Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"]))), 2) + "</b> </u> </a> </td> ";

                        strBuyerOrder += "<td align='right' valign='top'><b>+" + Math.Round(Convert.ToDecimal((Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"])) - (Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"]))), 2) + "</b></td>";
                    }
                    else if (((Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"])) - (Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"]))) < 0)
                    {
                        //strBuyerOrder += "<td align='right' valign='top'> ";
                        //strBuyerOrder += "<a herf=\"#\" onClick=\"" + POURL + "','mywinProd','width=1200,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\"><u><b>+" + Math.Round(Convert.ToDecimal((Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"])) - (Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"]))), 2) + "</b> </u> </a> </td> ";

                        strBuyerOrder += "<td align='right' valign='top'>" + Math.Round(Convert.ToDecimal((Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"])) - (Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"]))), 2) + "</td>";
                    }
                    else
                    {
                        strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                    }


                    if (((Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"])) - (Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"]))) >= 0)
                    {
                        strBuyerOrder += "<td align='center' valign='top'>INH</td>";
                    }
                    else
                    {
                        strBuyerOrder += "<td align='center' valign='top'>" + (Convert.ToString(dt1.Rows[i]["Del_Date"]) == "" ? " " : (Convert.ToDateTime(dt1.Rows[i]["Del_Date"]).ToString("dd-MMM"))) + "</td>";
                    }

                    strBuyerOrder += "<td align='center' valign='top'>" +
                        (Convert.ToString(dt1.Rows[i]["NuDel_Date"]) == "" ? " " : (Convert.ToDateTime(dt1.Rows[i]["NuDel_Date"]).ToString("dd-MMM")))
                        + "</td>";


                    if (((Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"])) - (Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"]))) >= 0)
                    {
                        strBuyerOrder += "<td align='center' valign='top'>" +
                            (Convert.ToString(dt1.Rows[i]["Grn_DT"]) == "" ? " " : (Convert.ToDateTime(dt1.Rows[i]["Grn_DT"]).ToString("dd-MMM")))
                            + "</td></tr>";
                    }
                    else
                    {
                        strBuyerOrder += "<td align='center' valign='top'> </td></tr>";
                    }

                    string FabricType = "";
                    if (dt1.Rows[i]["Fabric_type"].ToString() == "4")
                        FabricType = "Main";
                    else if (dt1.Rows[i]["Fabric_type"].ToString() == "3")
                        FabricType = "Linning";
                    else if (dt1.Rows[i]["Fabric_type"].ToString() == "2")
                        FabricType = "Other Fabric";

                    strBuyerOrder += "<tr><td>" + FabricType + "</td>";
                    strBuyerOrder += "<td colspan='5' >" + dt1.Rows[i]["Colour"] + " " + dt1.Rows[i]["P_Print"] + "</td>";
                    if (Convert.ToString(dt1.Rows[i]["NuDel_Date"]) != "")
                    {
                        if (Convert.ToDateTime(dt1.Rows[i]["NuDel_Date"]) > System.DateTime.Now)
                        {
                            strBuyerOrder += "<td style='color:Red'>" + (Convert.ToString(dt1.Rows[i]["NuDel_Date"]) == "" ? " " : (Convert.ToDateTime(dt1.Rows[i]["NuDel_Date"]).ToString("dd-MMM"))) + "</td></tr>";
                        }
                        else
                        {
                            strBuyerOrder += "<td>&nbsp;</td></tr>";
                        }
                    }
                }
                strBuyerOrder += "</table>";
                //  litFabricStatus.Text = strBuyerOrder;

            }

        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return strBuyerOrder;

    }

    public string GetTrimStatus(string KeyNo)
    {
        DataTable dttrim = new DataTable();
        string strBuyerOrder = "";
        try
        {

            string StrSelect = "select *,CONVERT(nvarchar(10),Del_Date,103) as Del_Date," +
                " CONVERT(nvarchar(10),NuDel_Date,103) as NuDel_Date " +
                " from Vw_Merchant_Accessory_239 where Key_number = '" + KeyNo + "' Order by Accessory,Type ";

            StrSelect = " Sp_MS_Merchant_Accessory_225_Style 'Y','" + KeyNo + "'," + HMerchantStyle.Value + " ";

            dttrim = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];

            if (dttrim.Rows.Count > 0)
            {

                strBuyerOrder += "<table width='100%' border='1' cellspacing='0' cellpadding='1' bordercolor='#7e7e7e' style='font: normal 10px   Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                strBuyerOrder += "<tr style='background-color: #c0c0c0'><td colspan='11' align='center' style='font: bold 12px /25px Arial, Helvetica, sans-serif;'>Trims Status</td></tr>";
                //strBuyerOrder += "<td align='right'><a title='Report' href='javascript:popitup2(\"?keyno=" + KeyNumber + "&Buyer=" + Buyer.Replace("&", "amp;") + "~" + StyleNumber + "\")'><img src='/images/ddreport.png' height='25' width='25' /></a></td>";
                //strBuyerOrder += "<td  align='right'><a title='Large Size' href='/ReportView/TrimView.aspx?ID=" + KeyNumber + "' target='_blank'><img src='/images/magnifier.png' height='25' width='25' /></a></td></tr>";

                strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;font-weight:bold'><td align='left' valign='top'>Accessory</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Type</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Colour</td>";

                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Req<br>Date</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Req<br>Raised</td>";

                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Order<br>Date</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Order<br>Qty</td>";

                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Recd<br>Qty</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Bal<br>Qty</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Supp.<br>Del.Dt.</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>End<br>Date</td></tr>";



                for (int i = 0; i < dttrim.Rows.Count; i++)
                {


                    //strBuyerOrder += "<tr><td width='16%' align='left' valign='top'>";
                    //string str = Convert.ToString(dttrim.Rows[i]["Accessory"]);
                    //strBuyerOrder += "<a id='a2' runat='server' class='thickbox' title='aaa' href='../DrillDownReport/material-status-required.aspx?keyno=" + ddlKeyNo.SelectedValue.ToString() + "&accessory=" + dttrim.Rows[i]["Accessory"] + "&Type=" + dttrim.Rows[i]["Type"] + "&Rnd=&amp;TB_iframe=true&amp;height=400&amp;width=980'>" + dttrim.Rows[i]["Accessory"] + "</a></td>";
                    //strBuyerOrder += "<a href='javascript:popitup1(\"?keyno=" + ddlKeyNo.SelectedValue + "&accessory=" + dttrim.Rows[i]["Accessory"] + "\")'>" + dttrim.Rows[i]["Accessory"] + "</a></td>";

                    strBuyerOrder += "<tr style='max-height:30px;'><td style='min-width:70px' align='left' valign='top'>" + dttrim.Rows[i]["Accessory"] + "</td>";
                    strBuyerOrder += "<td Style='Max-width:80px' align='left' valign='top'>" + dttrim.Rows[i]["Type"].ToString().Substring(0, dttrim.Rows[i]["Type"].ToString().Length > 15 ? 15 : dttrim.Rows[i]["Type"].ToString().Length) + "</td>";
                    strBuyerOrder += "<td Style='Max-width:70px' align='left' valign='top'>" + dttrim.Rows[i]["Colour"] + "</td>";

                    string ColourID = dttrim.Rows[i]["ColourID"].ToString() == "" ? "0" : dttrim.Rows[i]["ColourID"].ToString();
                    string TypeID = dttrim.Rows[i]["TypeID"].ToString() == "" ? "0" : dttrim.Rows[i]["TypeID"].ToString();

                    string URL = "/TandAapproval/Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + KeyNo + "&MatId="
                        + dttrim.Rows[i]["AccessoryID"] + "&Colorid=" + ColourID + "&Print=0&Size=0&AccType="
                        + TypeID + "&Type=A&Quality=&Process=0&Import=0&Units=&Reorder=0";

                    URL = "javascript:window.open('" + URL + "";

                    strBuyerOrder += "<td width='12%' align='left' valign='top'>" + (Convert.ToString(dttrim.Rows[i]["Req_Date"]) == "" ? "<span style='Color:red;' ><b>TBO</b></span>" : (Convert.ToDateTime(dttrim.Rows[i]["Req_Date"]).ToString("dd-MMM"))) + "</td>";
                    strBuyerOrder += "<td width='12%' align='right' valign='top' >";
                    strBuyerOrder += "<a herf=\"#\" onClick=\"" + URL + "','mywinProd','width=1200,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\"><u> " + Math.Round(Convert.ToDecimal(Convert.ToString(dttrim.Rows[i]["Req_Qty"]) == "" ? 0 : dttrim.Rows[i]["Req_Qty"]), 2) + " </u> </a> </td> ";
                    strBuyerOrder += "<td width='12%' align='left' valign='top'>" + (Convert.ToString(dttrim.Rows[i]["Po_Date"]) == "" ? "<span style='Color:red;' ><b>TBO</b></span>" : (Convert.ToDateTime(dttrim.Rows[i]["Po_Date"]).ToString("dd-MMM"))) + "</td>";

                    URL = " /TandAapproval/POStatusPopUp.aspx?KeyNumber=" + KeyNo + "&MatId=" + dttrim.Rows[i]["AccessoryID"]
                    + "&Colorid=" + ColourID + "&Print=0&Quality=&Type=A&Size=0&AccType=" + TypeID + "&Process=0&Import=0&Units=";
                    URL = "javascript:window.open('" + URL + "";

                    strBuyerOrder += "<td width='12%' align='right' valign='top' >";
                    strBuyerOrder += "<a herf=\"#\" onClick=\"" + URL + "','mywinProd','width=1200,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\"><u> " + Math.Round(Convert.ToDecimal(Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : dttrim.Rows[i]["Po_Qty"]), 2) + " </u> </a> </td> ";

                    //  strBuyerOrder += "<td width='12%' align='right' valign='top'></td>";

                    strBuyerOrder += "<td width='12%' align='right' valign='top'>" + Math.Round(Convert.ToDecimal(Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : dttrim.Rows[i]["Rec_Qty"]), 2) + "</td>";
                    if (((Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Rec_Qty"])) - (Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Po_Qty"]))) > 0)
                    {
                        strBuyerOrder += "<td width='12%' align='right' valign='top'><b>+" + Math.Round(Convert.ToDecimal((Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Rec_Qty"])) - (Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Po_Qty"]))), 2) + "</b></td>";
                    }
                    else if (((Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Rec_Qty"])) - (Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Po_Qty"]))) < 0)
                    {
                        strBuyerOrder += "<td width='12%' align='right' valign='top'>" + Math.Round(Convert.ToDecimal((Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Po_Qty"])) - (Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Rec_Qty"]))), 2) + "</td>";
                    }
                    else
                    {
                        strBuyerOrder += "<td width='12%' align='left' valign='top'>&nbsp;</td>";
                    }
                    float PoQty = 0, RecQty = 0;
                    if (dttrim.Rows[i]["Po_Qty"] != DBNull.Value)
                        PoQty = Convert.ToSingle(dttrim.Rows[i]["Po_Qty"]);

                    if (dttrim.Rows[i]["Rec_Qty"] != DBNull.Value)
                        RecQty = Convert.ToSingle(dttrim.Rows[i]["Rec_Qty"]);

                    if (dttrim.Rows[i]["POClose"].ToString() == "Y" || (RecQty >= PoQty && PoQty > 0))
                        strBuyerOrder += "<td width='12%' align='center' valign='top'>INH</td>";
                    else if (PoQty > 0 && dttrim.Rows[i]["POClose"].ToString() == "N")
                        strBuyerOrder += "<td width='12%' align='center' valign='top'>" + (Convert.ToString(dttrim.Rows[i]["Del_Date"]) == "" ? " " : (Convert.ToDateTime(dttrim.Rows[i]["Del_Date"]).ToString("dd-MMM"))) + "</td>";
                    else
                        strBuyerOrder += "<td width='12%' align='center' valign='top'></td>";

                    //if (((Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Rec_Qty"])) - (Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Po_Qty"]))) >= 0)
                    //{
                    //    strBuyerOrder += "<td width='12%' align='center' valign='top'>INH</td>";
                    //}
                    //else
                    //{
                    //    strBuyerOrder += "<td width='12%' align='center' valign='top'>" + (Convert.ToString(dttrim.Rows[i]["Del_Date"]) == "" ? " " : (Convert.ToDateTime(dttrim.Rows[i]["Del_Date"]).ToString("dd-MMM"))) + "</td>";
                    //}

                    if (Convert.ToString(dttrim.Rows[i]["NuDel_Date"]) != "")
                    {
                        if (dttrim.Rows[i]["POClose"].ToString() == "Y" || (RecQty >= PoQty && PoQty > 0))
                            strBuyerOrder += "<td></td>";
                        else if (Convert.ToDateTime(dttrim.Rows[i]["NuDel_Date"]) < System.DateTime.Now)
                        {
                            strBuyerOrder += "<td style='color:Red'>" + (Convert.ToString(dttrim.Rows[i]["NuDel_Date"]) == "" ? " " : (Convert.ToDateTime(dttrim.Rows[i]["NuDel_Date"]).ToString("dd-MMM"))) + "</td> ";
                        }
                        else
                        {
                            strBuyerOrder += "<td>" + (Convert.ToString(dttrim.Rows[i]["NuDel_Date"]) == "" ? " " : (Convert.ToDateTime(dttrim.Rows[i]["NuDel_Date"]).ToString("dd-MMM"))) + "</td> ";
                        }
                        strBuyerOrder += " </tr>";
                    }

                }
                strBuyerOrder += "</table>";
                //litTrimStatus.Text = strBuyerOrder;

            }
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return strBuyerOrder;

    }

    public void BindData(string Buyer, string StyleNumber, string KeyNumber)
    {
        if (((System.Web.UI.HtmlControls.HtmlGenericControl)this.Parent.FindControl("PrintRpt")).Visible == false)
        {
            ((System.Web.UI.HtmlControls.HtmlGenericControl)this.Parent.FindControl("PrintRpt")).Visible = true;
            tblReport.Visible = true;
            ((LinkButton)this.Parent.FindControl("lnkRpt")).Text = "Hide Merchant report";
            ((System.Web.UI.HtmlControls.HtmlImage)this.Parent.FindControl("imgMerchantreport")).Src = "images/Minus.png";

            BindReport(KeyNumber);
            CultureInfo ci = new CultureInfo("en-GB");
            DataTable dt = TimeNAction.GetBOMDtls(KeyNumber);

            //ReportPart();
            lblStyleNo.Text = StyleNumber;
            try
            {
                lblOrderDate.Text = (Convert.ToString(dt.Rows[0]["ORDER_DATE1"]) == "" ? " " : (Convert.ToDateTime(Convert.ToDateTime(dt.Rows[0]["ORDER_DATE1"], ci)).ToString("dd-MMM-yyyy")));

            }
            catch
            {
                lblOrderDate.Text = dt.Rows[0]["ORDER_DATE1"].ToString();
            }

            ////tblBom.Visible = false;
            ((LinkButton)this.Parent.FindControl("lnkViewBom")).Text = "View Order Details";
            ((System.Web.UI.HtmlControls.HtmlImage)this.Parent.FindControl("imgBOM")).Src = "images/Plus1.png";

            ////GV_MS.Visible = false;
            ////GV__BOM.Visible = false;
            ////GV_BomDtlsAccFab.Visible = false;
            ////GV_TandA.Visible = false;  


            //BindGlobalValues();

        }
        else
        {
            ((System.Web.UI.HtmlControls.HtmlGenericControl)this.Parent.FindControl("PrintRpt")).Visible = false;
            tblReport.Visible = false;
            ((LinkButton)this.Parent.FindControl("lnkRpt")).Text = "Merchant report";
            ((System.Web.UI.HtmlControls.HtmlImage)this.Parent.FindControl("imgMerchantreport")).Src = "images/Plus1.png";
        }

    }
}