using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_GST_DATA_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(int Company, int DateType
            ,string chkGSTInvoice, string FromDate, string ToDate
        ,string chkInvoice,string ddlInvoiceDate, string InvoiceFrom, string InvoiceTo
        ,string chkGRN,string ddlGrnDate, string GrnFrom, string GrnTo
        ,string chkVoucher,string ddlVoucherDate, string VoucherFrom, string VoucherTo
    )
    {
        DataTable dt = new DataTable();
        string str = "";
        if (DateType == 1)
            str = "Sp_RC_GST_Summary_New_New_Date_Flt  " + Company + ",'" + FromDate + "','" + ToDate + "','" + GrnFrom + "','" + GrnTo + "','"
                + InvoiceFrom + "','" + InvoiceTo + "','" + VoucherFrom + "','" + VoucherTo + "','"
                + chkGSTInvoice + "','" + chkGRN + "','" + chkInvoice + "','" + chkVoucher + "','"
                + ddlGrnDate + "','" + ddlInvoiceDate + "','" + ddlVoucherDate + "'";
        else
            str = "Sp_RC_GST_Summary_Ship_New_Date_FLT  " + Company + ",'" + FromDate + "','" + ToDate + "','" + GrnFrom + "','" + GrnTo + "','"
                + InvoiceFrom + "','" + InvoiceTo + "','" + VoucherFrom + "','" + VoucherTo + "','" 
                + chkGSTInvoice + "','" + chkGRN + "','" + chkInvoice + "','" + chkVoucher + "','"                 
                + ddlGrnDate + "','" + ddlInvoiceDate + "','" + ddlVoucherDate + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return CreateReport(dt, Company);
    }
    public static string FunRound(string Amt)
    {
        string CAmt = "0.00";
        if (Amt != "")
        {
            CAmt = Convert.ToDouble(Amt).ToString("########0.00");
        }
        return CAmt;
    }
    public static double FundoubleRound(string Amt)
    {
        double CAmt = 0;
        if (Amt != "")
        {
            CAmt = Convert.ToDouble(Amt);
        }
        return CAmt;
    }
    public static string CreateReport(DataTable dt, int Company)
    {
        StringBuilder StrRep = new StringBuilder();


        StrRep.Append("<table  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");

        if (dt.Rows.Count > 0)
        {
            StrRep.Append("<tr>");
            StrRep.Append("<td  style='text-align:Center;font-size:12px;padding-left:2px;font-weight: bold;' rowspan=2>Account_Head</td>");
            StrRep.Append("<td  style='text-align:Center;font-size:12px;padding-left:2px;font-weight: bold;' colspan=2>Before 01/07/2017 </td>");
            StrRep.Append("<td  style='text-align:Center;font-size:12px;padding-left:2px;font-weight: bold;' colspan=2> 01/07/2017 To 30/09/2017   </td>");
            StrRep.Append("<td  style='text-align:Center;font-size:12px;padding-left:2px;font-weight: bold;' colspan=2>After 30/09/2017</td>");
            StrRep.Append("<td  style='text-align:Center;font-size:12px;padding-left:2px;font-weight: bold;' colspan=2>Mix</td>");
            StrRep.Append("<td  style='text-align:Center;font-size:12px;padding-left:2px;font-weight: bold;' colspan=2>Total</td>");
            StrRep.Append("<td  style='text-align:Center;font-size:12px;padding-left:2px;font-weight: bold;' colspan=2>Purchase After 30/09/2017</td>");
            StrRep.Append("</tr>");

            StrRep.Append("<tr>");
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;font-weight: bold;'>Amount</td>");
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;font-weight: bold;'>GST</td>");

            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;font-weight: bold;'>Amount</td>");
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;font-weight: bold;'>GST</td>");

            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;font-weight: bold;'>Amount</td>");
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;font-weight: bold;'>GST</td>");

            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;font-weight: bold;'>Amount</td>");
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;font-weight: bold;'>GST</td>");

            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;font-weight: bold;'>Amount</td>");
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;font-weight: bold;'>GST</td>");

            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;font-weight: bold;'>Amount</td>");
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;font-weight: bold;'>GST</td>");
            StrRep.Append("</tr>");

        }

        double Amount_Before_July = 0, GST_Before_July = 0, Amount_July_To_Sep = 0, GST_July_To_Sep = 0, Amount_After_Sep = 0
            , GST_After_Sep = 0, Amount_Mix = 0, GST_Mix = 0, Amount_Total = 0, GST_Total = 0, Amount_Pur_After_Sep = 0, GST_Pur_After_Sep = 0;

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr style='height:25px;'>");

            string URL = "";

            URL = "<a herf='javascript:void(0);'  onclick='OpenLink(\"" + Company + "\",\"" + dt.Rows[i]["Account_Head"].ToString().Replace("&", "*") + "\",5);' >"
                + dt.Rows[i]["Account_Head"].ToString() + "</a>";

            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;font-weight: bold;'>" + URL + "</td>");

            Amount_Before_July += FundoubleRound(dt.Rows[i]["Amount_Before_July"].ToString());
            URL = "<a herf='javascript:void(0);'  onclick='OpenLink(\"" + Company + "\",\"" + dt.Rows[i]["Account_Head"].ToString().Replace("&", "*") + "\",1);' >"
                + FunRound(dt.Rows[i]["Amount_Before_July"].ToString()) + "</a>";
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;'><u>" + URL + "</u></td>");

            GST_Before_July += FundoubleRound(dt.Rows[i]["GST_Before_July"].ToString());
            URL = "<a herf='javascript:void(0);'  onclick='OpenLink(\"" + Company + "\",\"" + dt.Rows[i]["Account_Head"].ToString().Replace("&", "*") + "\",1);' >"
                + FunRound(dt.Rows[i]["GST_Before_July"].ToString()) + "</a>";
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;'><u>" + URL + "</u></td>");

            Amount_July_To_Sep += FundoubleRound(dt.Rows[i]["Amount_July_To_Sep"].ToString());
            URL = "<a herf='javascript:void(0);'  onclick='OpenLink(\"" + Company + "\",\"" + dt.Rows[i]["Account_Head"].ToString().Replace("&", "*") + "\",2);' >"
                + FunRound(dt.Rows[i]["Amount_July_To_Sep"].ToString()) + "</a>";
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;'><u>" + URL + "</u></td>");

            GST_July_To_Sep += FundoubleRound(dt.Rows[i]["GST_July_To_Sep"].ToString());
            URL = "<a herf='javascript:void(0);'  onclick='OpenLink(\"" + Company + "\",\"" + dt.Rows[i]["Account_Head"].ToString().Replace("&", "*") + "\",2);' >"
                + FunRound(dt.Rows[i]["GST_July_To_Sep"].ToString()) + "</a>";
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;'><u>" + URL + "</u></td>");

            Amount_After_Sep += FundoubleRound(dt.Rows[i]["Amount_After_Sep"].ToString());
            URL = "<a herf='javascript:void(0);'  onclick='OpenLink(\"" + Company + "\",\"" + dt.Rows[i]["Account_Head"].ToString().Replace("&", "*") + "\",3);' >"
                + FunRound(dt.Rows[i]["Amount_After_Sep"].ToString()) + "</a>";
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;'><u>" + URL + "</u></td>");

            GST_After_Sep += FundoubleRound(dt.Rows[i]["GST_After_Sep"].ToString());
            URL = "<a herf='javascript:void(0);'  onclick='OpenLink(\"" + Company + "\",\"" + dt.Rows[i]["Account_Head"].ToString().Replace("&", "*") + "\",3);' >"
                + FunRound(dt.Rows[i]["GST_After_Sep"].ToString()) + "</a>";
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;'><u>" + URL + "</u></td>");

            Amount_Mix += FundoubleRound(dt.Rows[i]["Amount_Mix"].ToString());
            URL = "<a herf='javascript:void(0);'  onclick='OpenLink(\"" + Company + "\",\"" + dt.Rows[i]["Account_Head"].ToString().Replace("&", "*") + "\",4);' >"
               + FunRound(dt.Rows[i]["Amount_Mix"].ToString()) + "</a>";
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;'><u>" + URL + "</u></td>");

            GST_Mix += FundoubleRound(dt.Rows[i]["GST_Mix"].ToString());
            URL = "<a herf='javascript:void(0);'  onclick='OpenLink(\"" + Company + "\",\"" + dt.Rows[i]["Account_Head"].ToString().Replace("&", "*") + "\",4);' >"
              + FunRound(dt.Rows[i]["GST_Mix"].ToString()) + "</a>";
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;'><u>" + URL + "</u></td>");

            Amount_Total += FundoubleRound(dt.Rows[i]["Amount_Total"].ToString());
            URL = "<a herf='javascript:void(0);'  onclick='OpenLink(\"" + Company + "\",\"" + dt.Rows[i]["Account_Head"].ToString().Replace("&", "*") + "\",5);' >"
             + FunRound(dt.Rows[i]["Amount_Total"].ToString()) + "</a>";
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;'><u>" + URL + "</u></td>");

            GST_Total += FundoubleRound(dt.Rows[i]["GST_Total"].ToString());
            URL = "<a herf='javascript:void(0);'  onclick='OpenLink(\"" + Company + "\",\"" + dt.Rows[i]["Account_Head"].ToString().Replace("&", "*") + "\",5);' >"
             + FunRound(dt.Rows[i]["GST_Total"].ToString()) + "</a>";
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;'><u>" + URL + "</u></td>");

            Amount_Pur_After_Sep += FundoubleRound(dt.Rows[i]["Amount_After_Sep_Purchase"].ToString());
            URL = "<a herf='javascript:void(0);'  onclick='OpenLink(\"" + Company + "\",\"" + dt.Rows[i]["Account_Head"].ToString().Replace("&", "*") + "\",6);' >"
             + FunRound(dt.Rows[i]["Amount_After_Sep_Purchase"].ToString()) + "</a>";
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;'><u>" + URL + "</u></td>");

            GST_Pur_After_Sep += FundoubleRound(dt.Rows[i]["GST_After_Sep_Purchase"].ToString());
            URL = "<a herf='javascript:void(0);'  onclick='OpenLink(\"" + Company + "\",\"" + dt.Rows[i]["Account_Head"].ToString().Replace("&", "*") + "\",6);' >"
             + FunRound(dt.Rows[i]["GST_After_Sep_Purchase"].ToString()) + "</a>";
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;'><u>" + URL + "</u></td>");

            StrRep.Append("</tr>");

        }

        StrRep.Append("<tr>");
        StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;font-weight: bold;'> Total </td>");
        StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;font-weight: bold;'> " + Amount_Before_July.ToString("########0.00") + " </td>");
        StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;font-weight: bold;'> " + GST_Before_July.ToString("########0.00") + " </td>");
        StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;font-weight: bold;'> " + Amount_July_To_Sep.ToString("########0.00") + " </td>");
        StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;font-weight: bold;'> " + GST_July_To_Sep.ToString("########0.00") + " </td>");
        StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;font-weight: bold;'> " + Amount_After_Sep.ToString("########0.00") + " </td>");
        StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;font-weight: bold;'> " + GST_After_Sep.ToString("########0.00") + " </td>");
        StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;font-weight: bold;'> " + Amount_Mix.ToString("########0.00") + " </td>");
        StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;font-weight: bold;'> " + GST_Mix.ToString("########0.00") + " </td>");
        StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;font-weight: bold;'> " + Amount_Total.ToString("########0.00") + " </td>");
        StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;font-weight: bold;'> " + GST_Total.ToString("########0.00") + " </td>");
        StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;font-weight: bold;'> " + Amount_Pur_After_Sep.ToString("########0.00") + " </td>");
        StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:80px;font-weight: bold;'> " + GST_Pur_After_Sep.ToString("########0.00") + " </td>");

        StrRep.Append("</tr>");

        StrRep.Append("</table>");

        return StrRep.ToString();
    }
    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string CompanyID, string AccountHead, string ReportType
        , int DateType,string chkGSTInvoice, string FromDate, string ToDate, string chkInvoice, string ddlInvoiceDate, string InvoiceFrom, string InvoiceTo
        , string chkGRN, string ddlGrnDate, string GrnFrom, string GrnTo
        , string chkVoucher, string ddlVoucherDate, string VoucherFrom, string VoucherTo)
    {
        string str = "";
        if (DateType == 1)
            str = " Sp_RC_GST_Detail_update_Date_FLT " + CompanyID + ",'" + AccountHead + "','" + ReportType + "',0," + FromDate + "," + ToDate 
                + "," + GrnFrom + "," + GrnTo + ","
                + InvoiceFrom + "," + InvoiceTo + "," + VoucherFrom + "," + VoucherTo + ","
                + chkGSTInvoice + "," + chkGRN + "," + chkInvoice + "," + chkVoucher + ","
                + ddlGrnDate + "," + ddlInvoiceDate + "," + ddlVoucherDate + "";
        else if (DateType == 2)
            str = " Sp_RC_GST_Detail_Ship_update_Date_FLT " + CompanyID + ",'" + AccountHead + "','" + ReportType + "',0," + FromDate + "," + ToDate
                + "," + GrnFrom + "," + GrnTo + ","
                + InvoiceFrom + "," + InvoiceTo + "," + VoucherFrom + "," + VoucherTo + ","
                + chkGSTInvoice + "," + chkGRN + "," + chkInvoice + "," + chkVoucher + ","
                + ddlGrnDate + "," + ddlInvoiceDate + "," + ddlVoucherDate + "";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }
        return rows;
    }
    #endregion
    #region Update Record
    [WebMethod]
    public static string UpdateRecord(GridMaindata[] GridMaindata, int Mattype, int Compnay)
    {
        string str = "";
        int MainRet = 0;

        foreach (GridMaindata rowS in GridMaindata.ToList())
        {
            if (Compnay == 1) //Richa
            {
                if (rowS.Mattype == "F")
                {
                    str = "update RCD_Fabric_Data set ";
                    str += " N_Key_Number='" + rowS.N_Key_Number + "'";
                    str += " ,N_Buyer='" + rowS.N_Buyer + "'";
                    str += " ,N_styleno='" + rowS.N_styleno + "'";
                    str += " ,N_Export_invoice_no='" + rowS.N_Export_invoice_no + "'";
                    str += " ,N_Export_Invoice_DT='" + rowS.N_Export_Invoice_DT + "'";
                    str += " ,N_Export_GST_Invoice_no='" + rowS.N_Export_GST_Invoice_no + "'";
                    str += " ,N_Export_GST_Invoice_date='" + rowS.N_Export_GST_Invoice_date + "'";
                    str += " ,N_SB_No='" + rowS.N_SB_No + "'";
                    str += " ,N_SB_Date='" + rowS.N_SB_Date + "'";
                    str += " ,N_SB_DataType='" + rowS.N_SB_DataType + "'";
                    str += " ,N_DataType='" + rowS.N_DataType + "'";
                    str += " where id='" + rowS.RecordId + "'";

                }
                else if (rowS.Mattype == "A")
                {
                    str = "update RCD_Accessory_Data set ";
                    str += " N_Key_Number='" + rowS.N_Key_Number + "'";
                    str += " ,N_Buyer='" + rowS.N_Buyer + "'";
                    str += " ,N_styleno='" + rowS.N_styleno + "'";
                    str += " ,N_Export_invoice_no='" + rowS.N_Export_invoice_no + "'";
                    str += " ,N_Export_Invoice_DT='" + rowS.N_Export_Invoice_DT + "'";
                    str += " ,N_Export_GST_Invoice_no='" + rowS.N_Export_GST_Invoice_no + "'";
                    str += " ,N_Export_GST_Invoice_date='" + rowS.N_Export_GST_Invoice_date + "'";
                    str += " ,N_SB_No='" + rowS.N_SB_No + "'";
                    str += " ,N_SB_Date='" + rowS.N_SB_Date + "'";
                    str += " ,N_SB_DataType='" + rowS.N_SB_DataType + "'";
                    str += " ,N_DataType='" + rowS.N_DataType + "'";
                    str += " where id='" + rowS.RecordId + "'";
                }

                else if (rowS.Mattype == "P")
                {
                    str = "update RCD_Production_Data set ";
                    str += " N_Key_Number='" + rowS.N_Key_Number + "'";
                    str += " ,N_Buyer='" + rowS.N_Buyer + "'";
                    str += " ,N_styleno='" + rowS.N_styleno + "'";
                    str += " ,N_Export_invoice_no='" + rowS.N_Export_invoice_no + "'";
                    str += " ,N_Export_Invoice_DT='" + rowS.N_Export_Invoice_DT + "'";
                    str += " ,N_Export_GST_Invoice_no='" + rowS.N_Export_GST_Invoice_no + "'";
                    str += " ,N_Export_GST_Invoice_date='" + rowS.N_Export_GST_Invoice_date + "'";
                    str += " ,N_SB_No='" + rowS.N_SB_No + "'";
                    str += " ,N_SB_Date='" + rowS.N_SB_Date + "'";
                    str += " ,N_SB_DataType='" + rowS.N_SB_DataType + "'";
                    str += " ,N_DataType='" + rowS.N_DataType + "'";
                    str += " where id='" + rowS.RecordId + "'";
                }
                else if (rowS.Mattype == "T")
                {
                    str = "update RCD_Testing_Data set ";
                    str += " N_Key_Number='" + rowS.N_Key_Number + "'";
                    str += " ,N_Buyer='" + rowS.N_Buyer + "'";
                    str += " ,N_styleno='" + rowS.N_styleno + "'";
                    str += " ,N_Export_invoice_no='" + rowS.N_Export_invoice_no + "'";
                    str += " ,N_Export_Invoice_DT='" + rowS.N_Export_Invoice_DT + "'";
                    str += " ,N_Export_GST_Invoice_no='" + rowS.N_Export_GST_Invoice_no + "'";
                    str += " ,N_Export_GST_Invoice_date='" + rowS.N_Export_GST_Invoice_date + "'";
                    str += " ,N_SB_No='" + rowS.N_SB_No + "'";
                    str += " ,N_SB_Date='" + rowS.N_SB_Date + "'";
                    str += " ,N_SB_DataType='" + rowS.N_SB_DataType + "'";
                    str += " ,N_DataType='" + rowS.N_DataType + "'";
                    str += " where id='" + rowS.RecordId + "'";
                }

            }
            else if (Compnay == 2)  ///Gaurav
            {
                if (rowS.Mattype == "F")
                {
                    str = "update GI_Fabric_Data set ";
                    str += " N_Key_Number='" + rowS.N_Key_Number + "'";
                    str += " ,N_Buyer='" + rowS.N_Buyer + "'";
                    str += " ,N_styleno='" + rowS.N_styleno + "'";
                    str += " ,N_Export_invoice_no='" + rowS.N_Export_invoice_no + "'";
                    str += " ,N_Export_Invoice_DT='" + rowS.N_Export_Invoice_DT + "'";
                    str += " ,N_Export_GST_Invoice_no='" + rowS.N_Export_GST_Invoice_no + "'";
                    str += " ,N_Export_GST_Invoice_date='" + rowS.N_Export_GST_Invoice_date + "'";
                    str += " ,N_SB_No='" + rowS.N_SB_No + "'";
                    str += " ,N_SB_Date='" + rowS.N_SB_Date + "'";
                    str += " ,N_SB_DataType='" + rowS.N_SB_DataType + "'";
                    str += " ,N_DataType='" + rowS.N_DataType + "'";
                    str += " where id='" + rowS.RecordId + "'";

                }
                else if (rowS.Mattype == "A")
                {
                    str = "update GI_Accessory_Data set ";
                    str += " N_Key_Number='" + rowS.N_Key_Number + "'";
                    str += " ,N_Buyer='" + rowS.N_Buyer + "'";
                    str += " ,N_styleno='" + rowS.N_styleno + "'";
                    str += " ,N_Export_invoice_no='" + rowS.N_Export_invoice_no + "'";
                    str += " ,N_Export_Invoice_DT='" + rowS.N_Export_Invoice_DT + "'";
                    str += " ,N_Export_GST_Invoice_no='" + rowS.N_Export_GST_Invoice_no + "'";
                    str += " ,N_Export_GST_Invoice_date='" + rowS.N_Export_GST_Invoice_date + "'";
                    str += " ,N_SB_No='" + rowS.N_SB_No + "'";
                    str += " ,N_SB_Date='" + rowS.N_SB_Date + "'";
                    str += " ,N_SB_DataType='" + rowS.N_SB_DataType + "'";
                    str += " ,N_DataType='" + rowS.N_DataType + "'";
                    str += " where id='" + rowS.RecordId + "'";
                }

                else if (rowS.Mattype == "P")
                {
                    str = "update GI_Production_Data set ";
                    str += " N_Key_Number='" + rowS.N_Key_Number + "'";
                    str += " ,N_Buyer='" + rowS.N_Buyer + "'";
                    str += " ,N_styleno='" + rowS.N_styleno + "'";
                    str += " ,N_Export_invoice_no='" + rowS.N_Export_invoice_no + "'";
                    str += " ,N_Export_Invoice_DT='" + rowS.N_Export_Invoice_DT + "'";
                    str += " ,N_Export_GST_Invoice_no='" + rowS.N_Export_GST_Invoice_no + "'";
                    str += " ,N_Export_GST_Invoice_date='" + rowS.N_Export_GST_Invoice_date + "'";
                    str += " ,N_SB_No='" + rowS.N_SB_No + "'";
                    str += " ,N_SB_Date='" + rowS.N_SB_Date + "'";
                    str += " ,N_SB_DataType='" + rowS.N_SB_DataType + "'";
                    str += " ,N_DataType='" + rowS.N_DataType + "'";
                    str += " where id='" + rowS.RecordId + "'";
                }
                else if (rowS.Mattype == "T")
                {
                    str = "update GI_Testing_Data set ";
                    str += " N_Key_Number='" + rowS.N_Key_Number + "'";
                    str += " ,N_Buyer='" + rowS.N_Buyer + "'";
                    str += " ,N_styleno='" + rowS.N_styleno + "'";
                    str += " ,N_Export_invoice_no='" + rowS.N_Export_invoice_no + "'";
                    str += " ,N_Export_Invoice_DT='" + rowS.N_Export_Invoice_DT + "'";
                    str += " ,N_Export_GST_Invoice_no='" + rowS.N_Export_GST_Invoice_no + "'";
                    str += " ,N_Export_GST_Invoice_date='" + rowS.N_Export_GST_Invoice_date + "'";
                    str += " ,N_SB_No='" + rowS.N_SB_No + "'";
                    str += " ,N_SB_Date='" + rowS.N_SB_Date + "'";
                    str += " ,N_SB_DataType='" + rowS.N_SB_DataType + "'";
                    str += " ,N_DataType='" + rowS.N_DataType + "'";
                    str += " where id='" + rowS.RecordId + "'";
                }
            }
            else if (Compnay == 3)  ///RIcha Delhi
            {
                if (rowS.Mattype == "F")
                {
                    str = "update RCD_Fabric_Data set ";
                    str += " N_Key_Number='" + rowS.N_Key_Number + "'";
                    str += " ,N_Buyer='" + rowS.N_Buyer + "'";
                    str += " ,N_styleno='" + rowS.N_styleno + "'";
                    str += " ,N_Export_invoice_no='" + rowS.N_Export_invoice_no + "'";
                    str += " ,N_Export_Invoice_DT='" + rowS.N_Export_Invoice_DT + "'";
                    str += " ,N_Export_GST_Invoice_no='" + rowS.N_Export_GST_Invoice_no + "'";
                    str += " ,N_Export_GST_Invoice_date='" + rowS.N_Export_GST_Invoice_date + "'";
                    str += " ,N_SB_No='" + rowS.N_SB_No + "'";
                    str += " ,N_SB_Date='" + rowS.N_SB_Date + "'";
                    str += " ,N_SB_DataType='" + rowS.N_SB_DataType + "'";
                    str += " ,N_DataType='" + rowS.N_DataType + "'";
                    str += " where id='" + rowS.RecordId + "'";

                }
                else if (rowS.Mattype == "A")
                {
                    str = "update RCD_Accessory_Data set ";
                    str += " N_Key_Number='" + rowS.N_Key_Number + "'";
                    str += " ,N_Buyer='" + rowS.N_Buyer + "'";
                    str += " ,N_styleno='" + rowS.N_styleno + "'";
                    str += " ,N_Export_invoice_no='" + rowS.N_Export_invoice_no + "'";
                    str += " ,N_Export_Invoice_DT='" + rowS.N_Export_Invoice_DT + "'";
                    str += " ,N_Export_GST_Invoice_no='" + rowS.N_Export_GST_Invoice_no + "'";
                    str += " ,N_Export_GST_Invoice_date='" + rowS.N_Export_GST_Invoice_date + "'";
                    str += " ,N_SB_No='" + rowS.N_SB_No + "'";
                    str += " ,N_SB_Date='" + rowS.N_SB_Date + "'";
                    str += " ,N_SB_DataType='" + rowS.N_SB_DataType + "'";
                    str += " ,N_DataType='" + rowS.N_DataType + "'";
                    str += " where id='" + rowS.RecordId + "'";
                }

                else if (rowS.Mattype == "P")
                {
                    str = "update RCD_Production_Data set ";
                    str += " N_Key_Number='" + rowS.N_Key_Number + "'";
                    str += " ,N_Buyer='" + rowS.N_Buyer + "'";
                    str += " ,N_styleno='" + rowS.N_styleno + "'";
                    str += " ,N_Export_invoice_no='" + rowS.N_Export_invoice_no + "'";
                    str += " ,N_Export_Invoice_DT='" + rowS.N_Export_Invoice_DT + "'";
                    str += " ,N_Export_GST_Invoice_no='" + rowS.N_Export_GST_Invoice_no + "'";
                    str += " ,N_Export_GST_Invoice_date='" + rowS.N_Export_GST_Invoice_date + "'";
                    str += " ,N_SB_No='" + rowS.N_SB_No + "'";
                    str += " ,N_SB_Date='" + rowS.N_SB_Date + "'";
                    str += " ,N_SB_DataType='" + rowS.N_SB_DataType + "'";
                    str += " ,N_DataType='" + rowS.N_DataType + "'";
                    str += " where id='" + rowS.RecordId + "'";
                }
                else if (rowS.Mattype == "T")
                {
                    str = "update RCD_Testing_Data set ";
                    str += " N_Key_Number='" + rowS.N_Key_Number + "'";
                    str += " ,N_Buyer='" + rowS.N_Buyer + "'";
                    str += " ,N_styleno='" + rowS.N_styleno + "'";
                    str += " ,N_Export_invoice_no='" + rowS.N_Export_invoice_no + "'";
                    str += " ,N_Export_Invoice_DT='" + rowS.N_Export_Invoice_DT + "'";
                    str += " ,N_Export_GST_Invoice_no='" + rowS.N_Export_GST_Invoice_no + "'";
                    str += " ,N_Export_GST_Invoice_date='" + rowS.N_Export_GST_Invoice_date + "'";
                    str += " ,N_SB_No='" + rowS.N_SB_No + "'";
                    str += " ,N_SB_Date='" + rowS.N_SB_Date + "'";
                    str += " ,N_SB_DataType='" + rowS.N_SB_DataType + "'";
                    str += " ,N_DataType='" + rowS.N_DataType + "'";
                    str += " where id='" + rowS.RecordId + "'";
                }
            }



            MainRet = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString());


            str = " OL_SpUpdateGSTDetail '" + Compnay + "','" + rowS.Mattype + "','" + rowS.RecordId + "'";

            int RetUp = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString());

        }

        return MainRet.ToString();
    }

    public class GridMaindata
    {
        public string N_Key_Number { get; set; }
        public string N_Buyer { get; set; }
        public string N_styleno { get; set; }
        public string N_Export_invoice_no { get; set; }
        public string N_Export_Invoice_DT { get; set; }
        public string N_Export_GST_Invoice_no { get; set; }
        public string N_Export_GST_Invoice_date { get; set; }
        public string N_SB_No { get; set; }
        public string N_SB_Date { get; set; }
        public string N_SB_DataType { get; set; }
        public string N_DataType { get; set; }
        public string RecordId { get; set; }
        public string Mattype { get; set; }
    }

    #endregion SaveRecord
    #region Bind Buyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommaonClass[] BindBuyer(string buyerName)
    {
        //
        DataTable dt = new DataTable();
        List<CCommaonClass> details = new List<CCommaonClass>();
        string str = "";

        str = "  Select Distinct P.Id DataId,P.NAME  DataValue from  PTY_MT P";
        str += " left Join EXPORT_ORDER EO On P.id=EO.BUYER_NAME ";
        str += " where EO.Job_Buyer='B' and EO.ORDER_DATE>='01-Jan-2011' ";
        str += " Order By 2";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommaonClass ArrItems = new CCommaonClass();
            ArrItems.DataValue = dtrow["DataValue"].ToString();
            ArrItems.DataId = dtrow["DataId"].ToString();
            if (buyerName == dtrow["DataValue"].ToString())
                ArrItems.SelectItem = "1";
            else
                ArrItems.SelectItem = "0";

            details.Add(ArrItems);
        }


        return details.ToArray();
    }

    #endregion
    #region Bind Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommaonClass[] BindStyle(string buyerName, string Style)
    {
        //
        DataTable dt = new DataTable();
        List<CCommaonClass> details = new List<CCommaonClass>();
        string str = "";
        str = "   Select Distinct S.Id DataId,S.STYLENO DataValue from  PTY_MT P ";
        str += " left Join EXPORT_ORDER EO On P.id=EO.BUYER_NAME ";
        str += " left Join Export_Order_Detail EOD On EOD.KEY_NUMBER=EO.KEY_NUMBER";
        str += " left Join Style S On S.id=EOD.STYLE";
        str += " where EO.Job_Buyer='B' and EO.ORDER_DATE>='01-Jan-2011'";
        str += " and P.NAME='" + buyerName + "'";
        str += " Order By 2";


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommaonClass ArrItems = new CCommaonClass();
            ArrItems.DataValue = dtrow["DataValue"].ToString();
            ArrItems.DataId = dtrow["DataId"].ToString();
            if (Style == dtrow["DataValue"].ToString())
                ArrItems.SelectItem = "1";
            else
                ArrItems.SelectItem = "0";

            details.Add(ArrItems);
        }


        return details.ToArray();
    }
    #endregion
    #region Bind Key Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommaonClass[] BindKeyNumber(string buyerName, string Style, string Key_Number)
    {
        //
        DataTable dt = new DataTable();
        List<CCommaonClass> details = new List<CCommaonClass>();
        string str = "";
        str = "   Select distinct EO.KEY_NUMBER DataId, EO.KEY_NUMBER DataValue from  PTY_MT P ";
        str += " left Join EXPORT_ORDER EO On P.id=EO.BUYER_NAME ";
        str += " left Join Export_Order_Detail EOD On EOD.KEY_NUMBER=EO.KEY_NUMBER";
        str += " left Join Style S On S.id=EOD.STYLE";
        str += " where EO.Job_Buyer='B' and EO.ORDER_DATE>='01-Jan-2011'";
        str += " and P.NAME='" + buyerName + "' and S.StyleNo='" + Style + "'";
        str += " Order By 2";


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommaonClass ArrItems = new CCommaonClass();
            ArrItems.DataValue = dtrow["DataValue"].ToString();
            ArrItems.DataId = dtrow["DataId"].ToString();
            if (Key_Number == dtrow["DataValue"].ToString())
                ArrItems.SelectItem = "1";
            else
                ArrItems.SelectItem = "0";

            details.Add(ArrItems);
        }


        return details.ToArray();
    }

    #endregion
    #region Bind GST Invoice No
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommaonClass[] BindGSTInVoiceNo(string Key_Number, string Type, string GSTInvoiceNo)
    {
        //
        DataTable dt = new DataTable();
        List<CCommaonClass> details = new List<CCommaonClass>();
        string str = "";
        if (Type == "0")
            str = " Select Distinct I.gstInv_no ";
        else
        {
            str = " Select p.KeyNo, S.InvNo,convert(varchar(15),I.invDT,106) invDT , I.gstInv_no,Sb.SBNO ";
            str += " , convert(varchar(15),I.GstInv_Dt,106) GstInv_Dt, convert(varchar(15),Sb.SBDT,106)  SBDT";
        }
        str += " From Production                              P";
        str += " Inner Join Shp_Detail     S On S.Prod_ref_ID = P.ID";
        str += " Left Join               ( ";
        str += "                                                 Select Invno, invDT, gstInv_no, GstInv_Dt ";
        str += "                                                 From Ndoc_Test..Export_Sales";
        str += "                                                 Where Isnull(InvNo,'') <> ''";
        str += "                                                 Group by Invno, invDT, gstInv_no, GstInv_Dt ";
        str += "                                ) As I On I.InvNo = S.invNo";
        str += " Left Join SBNO SB On S.InvNo = SB.INVno";
        str += " Where P.poProcessType = 31";
        str += " And p.KeyNo = '" + Key_Number + "'";

        if (Type != "0" && GSTInvoiceNo != "")
            str += " And  I.gstInv_no = '" + GSTInvoiceNo + "'";

        str += " Group by p.KeyNo, S.InvNo, I.invDT, I.gstInv_no, I.GstInv_Dt, Sb.SBNO, Sb.SBDT  ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CCommaonClass ArrItems = new CCommaonClass();
            if (Type == "0")
                ArrItems.gstInv_no = dtrow["gstInv_no"].ToString();
            else
            {
                ArrItems.InvNo = dtrow["InvNo"].ToString();
                ArrItems.invDT = dtrow["invDT"].ToString();
                ArrItems.GstInv_Dt = dtrow["GstInv_Dt"].ToString();
                ArrItems.SBNO = dtrow["SBNO"].ToString();
                ArrItems.SBDT = dtrow["SBDT"].ToString();
            }

            details.Add(ArrItems);
        }


        return details.ToArray();
    }

    #endregion
    public class CCommaonClass
    {
        public string DataValue { get; set; }
        public string DataId { get; set; }
        public string SelectItem { get; set; }

        public string InvNo { get; set; }
        public string invDT { get; set; }
        public string gstInv_no { get; set; }
        public string GstInv_Dt { get; set; }
        public string SBNO { get; set; }
        public string SBDT { get; set; }

    }
}
