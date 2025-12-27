using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_UpDation_TaxInvoice_MonthlyTaxInvoice : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    #region Bind Report
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string FromDate, string ToDate, string Company, string Party)
    {
        string strbind = "", StrRep = "";
        DataTable dt = new DataTable();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            strbind = "Ol_SpBindAccountBook '" + FromDate + "','" + ToDate + "','" + Company + "','" + Party + "',0";

            using (SqlCommand cmd = new SqlCommand(strbind, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                StrRep = GetReportString(dt, FromDate, ToDate);
            }
        }

        return StrRep;
    }
    #endregion
    #region Get Report String
    public static string GetReportString(DataTable dt, string FromDate, string ToDate)
    {
        StringBuilder StrRep = new StringBuilder();



        StrRep.Append("<table id='Tblmain'  border='1' cellspacing='0' class='cell-border tblGD' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");

        StrRep.Append("<thead>");
        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th colspan='8' style='Font-size:bold;font-size:15px;'>TAX INVOICES SUMMARY </h>");
        StrRep.Append("<th colspan='3' style='Font-size:bold;font-size:12px;'>" + FromDate + " To " + ToDate + " </h>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;min-width:40px;'>S.No</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;max-width:80px;'>Date of Tax Invoice  </th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;max-width:120px;'>Tax Invoice No.</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;max-width:80px;'>Generated<br/>/Cancelled</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Vendor </th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>GSTIN </th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;'>Amount </th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px'>IGST </th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;'>SGST</th>");
        StrRep.Append("<th style='text-align:Right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;'>CGST</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;'> Grand Total</th>");

        StrRep.Append("</tr>");

        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");
        int cnt = 0;

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            int Rowno = ++cnt;

            StrRep.Append("<tr id='" + Rowno + "' style='height:25px;' >");

            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;min-width:40px;' class='details-control'>" + Rowno + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["DateOfTaxInvoice"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>");
            StrRep.Append("<a href='javascript:void(0);' onclick='OpenReport(" + Rowno + ")'>");

            StrRep.Append("" + dt.Rows[i]["Tax_Invoice_No"].ToString() + "</a> <span class='DownLoadAll'  onclick='OpenDownloadAll(" + Rowno + ")'></span></td>");

            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["GeneratedCancelled"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Vendor"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["GST_No"].ToString() + "</td>");

            double Amount = double.Parse(dt.Rows[i]["Amount"].ToString());

            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'>" + (Amount == 0 ? "" : Amount.ToString("############.#0")) + "</td>");

            double IGST_VAlue = double.Parse(dt.Rows[i]["IGST_VAlue"].ToString());

            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'>" + (IGST_VAlue == 0 ? "" : IGST_VAlue.ToString("############.00")) + "</td>");
            double SGST_VAlue = double.Parse(dt.Rows[i]["SGST_VAlue"].ToString());
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'>" + (SGST_VAlue == 0 ? "" : SGST_VAlue.ToString("############.00")) + "</td>");
            double CGST_VAlue = double.Parse(dt.Rows[i]["CGST_VAlue"].ToString());
            StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'>" + (CGST_VAlue == 0 ? "" : CGST_VAlue.ToString("############.00")) + "</td>");
            double GrandTotal = double.Parse(dt.Rows[i]["GrandTotal"].ToString());
            StrRep.Append("<td style='text-align:right;font-size:12px;padding-right:2px;'>" + (GrandTotal == 0 ? "" : GrandTotal.ToString("############.00")) + "");

            StrRep.Append("<input type='hidden' id='HTax_Invoice_No" + Rowno + "' value='" + dt.Rows[i]["Tax_Invoice_No"].ToString() + "'/>");
            StrRep.Append("<input type='hidden' id='HDatatype" + Rowno + "' value='" + dt.Rows[i]["Data_Type"].ToString() + "'/>");
            StrRep.Append("<input type='hidden' id='HVendor" + Rowno + "' value='" + dt.Rows[i]["VendorId"].ToString() + "'/>");
            StrRep.Append("<input type='hidden' id='HCompCode" + Rowno + "' value='" + dt.Rows[i]["CompCode"].ToString() + "'/>");

            StrRep.Append("</td>");

            StrRep.Append("</tr>");

        }

        StrRep.Append("</tbody>");

        StrRep.Append("</table>");

        return StrRep.ToString();
    }
    #endregion
    #region Bind Company
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Company[] BindCompany()
    {
        List<Company> details = new List<Company>();
        DataTable dt = new DataTable();
        string str = "Select distinct Tax_Invoice_Prefix, Alias  from PREMISES where Work_Prod  ='Y' ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Company GSTDet = new Company();
            GSTDet.Id = dtrow["Tax_Invoice_Prefix"].ToString();
            GSTDet.CompanyName = dtrow["Alias"].ToString();
            details.Add(GSTDet);
        }
        return details.ToArray();
    }
    public class Company
    {
        public string Id { get; set; }
        public string CompanyName { get; set; }
    }

    #endregion
    #region Bind Party
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Cparty[] BindParty(string FromDate, string ToDate, string Company)
    {
        List<Cparty> details = new List<Cparty>();
        DataTable dt = new DataTable();
        string str = "Ol_SpBindAccountBook '" + FromDate + "','" + ToDate + "','" + Company + "',0,1";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        Cparty GSTDet = new Cparty();
        GSTDet.Id = "0";
        GSTDet.Vendor = "";
        details.Add(GSTDet);

        foreach (DataRow dtrow in dt.Rows)
        {
            GSTDet = new Cparty();
            GSTDet.Id = dtrow["DataId"].ToString();
            GSTDet.Vendor = dtrow["DataValue"].ToString();
            details.Add(GSTDet);
        }
        return details.ToArray();
    }
    public class Cparty
    {
        public string Id { get; set; }
        public string Vendor { get; set; }
    }

    #endregion
    #region Bind Invoice Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    //alert(Datatype);
    //                 alert(Vendor);
    //                 alert(CompCode);
    public static CInvoiceDet[] BindInvoiceDetail(string Datatype, string Vendor, string CompCode, string Tax_Invoice_No)
    {
        List<CInvoiceDet> details = new List<CInvoiceDet>();
        DataTable dt = new DataTable();
        string str = "";
        if (Datatype == "Fabric")
        {
            str = "Select Challanno,sum(isnull(Qty_issue*rate,0)+isnull(IGST_VAlue,0)+ isnull(SGST_VAlue,0)+isnull(CGST_VAlue,0) ) Amount";
            str += "  from issueF where Tax_Invoice_No='" + Tax_Invoice_No + "' Group by Challanno ";
        }
        else if (Datatype == "Accessory")
        {
            str = "Select Challanno,sum(isnull(Qty_issue*rate,0)+isnull(IGST_VAlue,0)+ isnull(SGST_VAlue,0)+isnull(CGST_VAlue,0) ) Amount";
            str += "  from issueA where Tax_Invoice_No='" + Tax_Invoice_No + "' Group by Challanno ";
        }

        else if (Datatype == "Production")
        {
            str = "Select Ch_ord_No Challanno,SUM(((P.S1+P.S2+P.S3+P.S4+P.S5+P.S6+P.S7+P.S8+P.S9+P.S10+P.S11+P.S12+P.S13+P.S14+P.S15)*P.Cost)+isnull(IGST_VAlue,0)";
            str += "  + isnull(SGST_VAlue,0)+isnull(CGST_VAlue,0) ) Amount from Production P where Tax_Invoice_No='" + Tax_Invoice_No + "' Group by Ch_ord_No  ";
        }
        else if (Datatype == "Sample")
        {
            str = "Select ChallanNo Challanno,SUM(((P.Qty)*P.FOB*P.ExchangeRate)+isnull(IGST_VAlue,0)";
            str += "  + isnull(SGST_VAlue,0)+isnull(CGST_VAlue,0) ) Amount from SampleOrderChallan P where Tax_Invoice_No='" + Tax_Invoice_No + "' Group by ChallanNo  ";
        }
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CInvoiceDet GSTDet = new CInvoiceDet();
            GSTDet.ChallanNo = dtrow["Challanno"].ToString();
            GSTDet.Amount = float.Parse(dtrow["Amount"].ToString()).ToString("####.00");
            details.Add(GSTDet);
        }
        return details.ToArray();
    }
    public class CInvoiceDet
    {
        public string ChallanNo { get; set; }
        public string Amount { get; set; }
    }

    #endregion
}