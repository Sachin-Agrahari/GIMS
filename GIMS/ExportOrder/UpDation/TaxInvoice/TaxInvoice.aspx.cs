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

public partial class ExportOrder_Updation_Taxinvoice : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var compcode = Session["CookieConnection"].ToString();
        var LoginName = Session["LoginName"].ToString();

        var type = "1";
        if (Request.QueryString["type"] != null)
        {
            type = Request.QueryString["type"].ToString();
        }

        int ViewRights = 0;
        GGWebService WService = new GGWebService();
        DataTable dtt = new DataTable();
        dtt = WService.GetPermissions("TaxInvoice", Session["LoginName"].ToString());
        DataView Dv = dtt.DefaultView;
        Dv.RowFilter = " PermissionName = 'VIEWONLY' ";
        if (Dv.Count != 0)
        {
            ViewRights = 1;
        }
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + compcode + "','" + LoginName + "','" + type + "','" + ViewRights + "');", true);
    }


    #region Bind Grid

    [WebMethod]
    public static List<Dictionary<string, object>> BindTaxInvoice(string Universalsearch, string FromDate,
            string ToDate, string Company, string ChallanType, string JW)
    {
        DataTable dt = null;
        string str = "Sp_TaxInvoice '" + Universalsearch + "','" + FromDate + "','" + ToDate + "','" + Company + "'," + ChallanType + "," + JW + "";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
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


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindTaxInvoice_Export(string ChallanNo, string FromDate,
            string ToDate, string Company, string ChallanType, string JW)
    {
        DataTable dt = null;
        string str = "Sp_TaxInvoice_Export '" + ChallanNo + "','" + FromDate + "','" + ToDate + "','" + Company + "'," + ChallanType + "," + JW + "";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
      
        StringBuilder strReport = new StringBuilder();

        strReport.Append("<table border='1' cellspacing='2' class='cell-border tblGD table table-fixed' cellpadding='2' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");
        strReport.Append("<thead>");
        strReport.Append("<tr>");
        strReport.Append("<th> UNIT </th>");
        strReport.Append("<th> BUYER </th>");
        strReport.Append("<th> CH. NO. </th>");
        strReport.Append("<th> DATE </th>");
        strReport.Append("<th> STYLE  </th>");
        strReport.Append("<th style='text-align:right;' > FOB </th>");
        strReport.Append("<th style='text-align:right;' > QTY. </th>");
        strReport.Append("</tr>");
        strReport.Append("</thead>");
        strReport.Append("<tbody>");
        foreach (DataRow row in dt.Rows)
        {
            strReport.Append("<tr>");
            strReport.Append("<td> " + row["Premises"] + " </td>");
            strReport.Append("<td> " + row["BuyerName"] + " </td>");
            strReport.Append("<td> " + row["ChallanNo"] + " </td>");
            strReport.Append("<td> " + row["Challandate"] + " </td>");
            strReport.Append("<td  style='text-align:left;' > " + row["StyleNo"] + " </td>");

            strReport.Append("<td style='text-align:right;' > " + row["ord_rate"] + " </td>");
            strReport.Append("<td style='text-align:right;' > " + row["QTY"] + " </td>");
          
            strReport.Append("</tr>");
        }
        strReport.Append("</tbody>");
        strReport.Append("</table>");

        return strReport.ToString();

    }

    //[WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    //public static string GetChallanDetail(string Compcode, string ChallanNo, string MatType)
    //{
    //    string str = "";
    //    if (MatType == "F")
    //    {
    //        str = " Select top 1  * from IssueF  where ChallanNo = '" + ChallanNo + "' and  CompCode= '" + Compcode + "'";
    //        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
    //    }

    //    if (MatType == "A")
    //    {
    //        str = " Select top 1  * from IssueA  where ChallanNo = '" + ChallanNo + "' and  CompCode= '" + Compcode + "'";
    //        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
    //    }

    //    return str;
    //}

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string Voucher_Fabric_Purchase(string VoucherType, string Tax_Invoice_No, string txtTaxInvoiceDt, string txtVoucherDate
        , string LoginName, string Party, string ExpenseHead, string ChallanType)
    {

        string str = " SP_Save_Voucher_Purchase_And_Sale '" + VoucherType + "','" + txtVoucherDate + "','" + Tax_Invoice_No + "','" + txtTaxInvoiceDt
            + "','" + Party + "','" + ExpenseHead + "','" + LoginName.ToUpper() + "','" + HttpContext.Current.Request.UserHostAddress + "','" + ChallanType + "'";

        str = "Voucher No. - " + SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return str;

    }



    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    [WebMethod]
    public static string Update_TaxInvoiceNo(ChallanNos[] ChallanNo, string ChallanDt, string txtTaxInvoiceDt, string GST_Bill_Type
        , string GST_BillNo, string ApproxValue, string Compcode, string LoginName, string MatType, string Transportation_mode
        , string Vehicle_No, string DateOfSupply, string PlaceOfSupply, string BillTo, string ShipTo, string HSNCode
        , string GSTPER, string Rate, string DriverName, string JobWork, string Tax_Invoice_No, string InvoiceType
        , string OtherTaxable, string OtherTaxablePer
        , string OtherNonTaxable, string Discount, string Tcs_Per)
    {
        if (UpdateTaxInvoicedt(Tax_Invoice_No, txtTaxInvoiceDt, MatType) != "Data Updated Successfully")
        {
            return "Please Check TaxInvoice Date";
        }

        string Challan = "";
        foreach (ChallanNos row in ChallanNo.ToList())
        {
            if (!Challan.Contains(row.ChallanNo))
            {
                Challan += row.ChallanNo + ",";
            }
        }

        string TaxChallanNo = " Sp_GenerateTaxInvoiceChallan_Test '" + Challan + "','" + ChallanDt + "','" + txtTaxInvoiceDt + "','" + GST_Bill_Type
            + "','" + GST_BillNo + "','" + ApproxValue + "','" + Compcode + "','" + LoginName + "','" + MatType
            + "','" + Transportation_mode + "','" + Vehicle_No + "','" + DateOfSupply + "','" + PlaceOfSupply
            + "','" + BillTo + "','" + ShipTo + "','" + HSNCode + "','" + GSTPER + "','" + Rate + "','" + DriverName + "','" + JobWork
            + "','" + InvoiceType + "','" + OtherTaxable + "','" + OtherTaxablePer + "','" + OtherNonTaxable + "','" + Discount + "','" + Tcs_Per + "'";


        TaxChallanNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, TaxChallanNo).ToString();

        return TaxChallanNo;
    }

    public class ChallanNos
    {
        public string ChallanNo { get; set; }
        public string Compcode { get; set; }
        public string MatType { get; set; }
        public string Status { get; set; }
        public string EwayBillNo { get; set; }
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckInvoiceDate(string Compcode, string ChallanNo, string MatType, string TaxInvoicNo)
    {
        string str = " Sp_CheckTaxInvoiceDt '" + Compcode + "','" + ChallanNo + "','" + TaxInvoicNo + "','" + MatType + "'";
        str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return str;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GenerateGRN(ChallanNos[] ChallanNos)
    {
        string GrnNo = "";
        string Challan = "";
        string Chk = "0";

        foreach (ChallanNos row in ChallanNos.ToList())
        {
            if (!Challan.Contains(row.ChallanNo))
            {
                string str = " Select count(*) from Grn_fab where Invoice_no = '" + row.ChallanNo + "'";
                Chk = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
                if (Chk != "0")
                {
                    GrnNo = "GRN Already Exists against Tax Invoice " + row.ChallanNo;
                    break;
                }
            }
        }

        if (Chk == "0")
        {
            var LoginName = HttpContext.Current.Session["LoginName"].ToString();
            foreach (ChallanNos row in ChallanNos.ToList())
            {
                if (!Challan.Contains(row.ChallanNo))
                {
                    Challan = row.ChallanNo + ",";
                    string str = " Sp_GenerateGRN '" + row.ChallanNo + "','" + LoginName + "'";
                    GrnNo = GrnNo + "," + SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
                }
            }
        }

        return GrnNo;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ExcludeEwayBill(string ChallanNo, string Head)
    {
        string str = "";
        if (Head == "6")
        {
            str = " insert into Ol_EwayExcludeParty(Compcode,party) Select top 1 CompCode,Party   from Production where Ch_ord_No  ='" + ChallanNo + "'";
        }
        else if (Head == "7")
        {
            str = " insert into Ol_EwayExcludeParty(Compcode,party) Select top 1 CompCode,Vendor   from issueF where Challanno  ='" + ChallanNo + "'";
        }
        else if (Head == "8")
        {
            str = " insert into Ol_EwayExcludeParty(Compcode,party) Select top 1 CompCode,Vendor   from issueA where Challanno  ='" + ChallanNo + "'";
        }
        else if (Head == "9")
        {
            str = " insert into Ol_EwayExcludeParty(Compcode,party) Select top 1 CompCode,Vendor   from SampleOrderChallan where Challanno  ='" + ChallanNo + "'";
        }
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        return "";
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string UpdateTaxInvoicedt(string TaxInvNo, string TaxInvdt, string MatType)
    {
        string str = "", ret = "";

        str = " Select isnull(Max(tax_invoice_Dt),'') tax_invoice_Dt ";
        str += "  From 	( ";
        str += " 	        Select Tax_invoice_no, tax_invoice_Dt From IssueA Where tax_Invoice_no < '" + TaxInvNo + "' And tax_Invoice_no Like LEFT('" + TaxInvNo + "',LEN('" + TaxInvNo + "')-4) +'%'  ";
        str += "         Union ";
        str += "         Select Tax_invoice_no, tax_invoice_Dt From IssueF Where tax_Invoice_no < '" + TaxInvNo + "' And tax_Invoice_no Like LEFT('" + TaxInvNo + "',LEN('" + TaxInvNo + "')-4) +'%'  ";
        str += " 	        Union ";
        str += "        Select Tax_invoice_no, tax_invoice_Dt From Production Where tax_Invoice_no < '" + TaxInvNo + "' And tax_Invoice_no Like LEFT('" + TaxInvNo + "',LEN('" + TaxInvNo + "')-4) +'%'  ";
        str += "       ) ";
        str += "    As Q ";
        DataTable DT = new DataTable();
        DT = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        str = " Select isnull(min(tax_invoice_Dt),getdate()) tax_invoice_Dt ";
        str += "  From 	( ";
        str += " 	        Select Tax_invoice_no, tax_invoice_Dt From IssueA Where tax_Invoice_no > '" + TaxInvNo + "' And tax_Invoice_no Like LEFT('" + TaxInvNo + "',LEN('" + TaxInvNo + "')-4) +'%'  ";
        str += "         Union ";
        str += "         Select Tax_invoice_no, tax_invoice_Dt From IssueF Where tax_Invoice_no > '" + TaxInvNo + "' And tax_Invoice_no Like LEFT('" + TaxInvNo + "',LEN('" + TaxInvNo + "')-4) +'%'  ";
        str += " 	        Union ";
        str += "        Select Tax_invoice_no, tax_invoice_Dt From Production Where tax_Invoice_no > '" + TaxInvNo + "' And tax_Invoice_no Like LEFT('" + TaxInvNo + "',LEN('" + TaxInvNo + "')-4) +'%'  ";
        str += "       ) ";
        str += "    As Q ";
        DataTable DT2 = new DataTable();
        DT2 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (DT.Rows.Count > 0)
        {
            DateTime LastDate = Convert.ToDateTime(DT.Rows[0][0].ToString() == "" ? TaxInvdt : DT.Rows[0][0]);

            DateTime LastDate2 = Convert.ToDateTime(DT2.Rows[0][0].ToString() == "" ? TaxInvdt : DT2.Rows[0][0]);

            if (LastDate > Convert.ToDateTime(TaxInvdt))
            {
                ret = "Tax Invoice can't be less Than " + LastDate.ToString("dd-MMM-yyyy");
            }
            else if (LastDate2 < Convert.ToDateTime(TaxInvdt))
            {
                ret = "Tax Invoice can't be Greater Than " + LastDate2.ToString("dd-MMM-yyyy");
            }
            else
            {
                if (MatType == "P")
                    str = "Update Production Set Tax_Invoice_dt='" + TaxInvdt + "' where Tax_Invoice_No ='" + TaxInvNo + "' ";

                if (MatType == "F")
                    str = "Update IssueF Set Tax_Invoice_dt='" + TaxInvdt + "' where Tax_Invoice_No ='" + TaxInvNo + "' ";

                if (MatType == "A")
                    str = "Update IssueA Set Tax_Invoice_dt='" + TaxInvdt + "' where Tax_Invoice_No ='" + TaxInvNo + "' ";

                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                ret = "Data Updated Successfully";
            }

        }
        return ret;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string Update_EwayBillNo(ChallanNos[] ChallanNos, string Head)
    {
        var LoginName = HttpContext.Current.Session["LoginName"].ToString();
        foreach (ChallanNos row in ChallanNos.ToList())
        {
            if (row.ChallanNo != "" && row.MatType != "")
            {
                string str = "";
                if (Head == "6")
                {
                    if (row.EwayBillNo == "")
                        str = "Update Production Set EwayBillLock=2,GST_BillNo='" + row.EwayBillNo + "',EwayBillUnLock_user='" + LoginName + "', EwayBillUnLock_Date=getdate() where Ch_ord_no ='" + row.ChallanNo + "' ";
                    else
                        str = "Update Production Set EwayBillLock=1,GST_BillNo='" + row.EwayBillNo + "',EwayBillUnLock_user='" + LoginName + "', EwayBillUnLock_Date=getdate() where Ch_ord_no ='" + row.ChallanNo + "' ";
                }
                else if (Head == "7")
                {
                    if (row.EwayBillNo == "")
                        str = "Update IssueF Set EwayBillLock=2,GST_BillNo='" + row.EwayBillNo + "',EwayBillUnLock_user='" + LoginName + "', EwayBillUnLock_Date=getdate() where ChallanNo ='" + row.ChallanNo + "' ";
                    else
                        str = "Update IssueF Set EwayBillLock=1,GST_BillNo='" + row.EwayBillNo + "',EwayBillUnLock_user='" + LoginName + "', EwayBillUnLock_Date=getdate() where ChallanNo ='" + row.ChallanNo + "' ";
                }
                else if (Head == "8")
                {
                    if (row.EwayBillNo == "")
                        str = "Update IssueA Set EwayBillLock=2,GST_BillNo='" + row.EwayBillNo + "',EwayBillUnLock_user='" + LoginName + "', EwayBillUnLock_Date=getdate() where ChallanNo ='" + row.ChallanNo + "' ";
                    else
                        str = "Update IssueA Set EwayBillLock=1,GST_BillNo='" + row.EwayBillNo + "',EwayBillUnLock_user='" + LoginName + "', EwayBillUnLock_Date=getdate() where ChallanNo ='" + row.ChallanNo + "' ";
                }
                else if (Head == "9")
                {
                    if (row.EwayBillNo == "")
                        str = "Update SampleOrderChallan Set EwayBillLock=2,GST_BillNo='" + row.EwayBillNo + "',EwayBillUnLock_user='" + LoginName + "', EwayBillUnLock_Date=getdate() where ChallanNo ='" + row.ChallanNo + "' ";
                    else
                        str = "Update SampleOrderChallan Set EwayBillLock=1,GST_BillNo='" + row.EwayBillNo + "',EwayBillUnLock_user='" + LoginName + "', EwayBillUnLock_Date=getdate() where ChallanNo ='" + row.ChallanNo + "' ";
                }
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            }
        }
        return "0";
    }


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string Update_ChallanStatus(ChallanNos[] ChallanNos)
    {
        var LoginName = HttpContext.Current.Session["LoginName"].ToString();
        foreach (ChallanNos row in ChallanNos.ToList())
        {
            if (row.ChallanNo != "" && row.MatType != "")
            {
                string str = "";
                if (row.MatType == "F")
                {
                    str = "Update IssueF Set Req_TaxInvoice='J',Req_TaxUpdateTime= Convert(varchar,getdate(),106),Req_TaxUpdateUser='" + LoginName + "' where ChallanNo ='" + row.ChallanNo + "' and Compcode= '" + row.Compcode + "'";
                }
                else if (row.MatType == "A")
                {
                    str = "Update IssueA Set Req_TaxInvoice='J',Req_TaxUpdateTime= Convert(varchar,getdate(),106),Req_TaxUpdateUser='" + LoginName + "' where ChallanNo ='" + row.ChallanNo + "' and Compcode= '" + row.Compcode + "'";
                }
                else if (row.MatType == "P")
                {
                    str = "Update Production Set Req_TaxInvoice='J',Req_TaxUpdateTime= Convert(varchar,getdate(),106),Req_TaxUpdateUser='" + LoginName + "' where CH_Ord_No ='" + row.ChallanNo + "' ";
                }
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            }
        }
        return "0";
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string Unlock_Challan(ChallanNos[] ChallanNos)
    {
        var LoginName = HttpContext.Current.Session["LoginName"].ToString();
        foreach (ChallanNos row in ChallanNos.ToList())
        {
            if (row.ChallanNo != "" && row.MatType != "")
            {
                string str = "";
                str = "update Production Set Lock=2,UnLockdate= Convert(varchar,getdate(),106),UnLockUser='" + LoginName + "' where Ch_Ord_No ='" + row.ChallanNo + "' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            }
        }
        return "0";
    }

    #region Excel
    [WebMethod]
    public static string ExcelExport(string Universalsearch, string FromDate, string ToDate, string Selbuyer, string SelBrand, string SelStyle, string SelMerchant, string Status, string SketchStatus)
    {
        DataTable table = null;
        string str = "OL_SPBindOrderDetail '" + FromDate + "','" + ToDate + "','" + Universalsearch + "','" + Selbuyer + "','" + SelBrand + "','" + SelStyle + "','" + SelMerchant + "'," + Status + ",'',0," + SketchStatus + "";
        table = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        StringBuilder ExcelString = new StringBuilder();


        ExcelString.Append(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");

        ExcelString.Append("<Table border='1' bgColor='#ffffff' " +
          "borderColor='#000000' cellSpacing='0' cellPadding='0' " +
          "style='font-size:12.0pt; font-family:Calibri; background:white;'> ");
        ExcelString.Append("<TR>");
        ExcelString.Append("<Td colspan=11 align='center' style='font-size:14.0pt;'>");
        ExcelString.Append("<strong>");
        ExcelString.Append("  Production Sample :  " + FromDate + " - " + ToDate);
        ExcelString.Append("</strong>");
        ExcelString.Append("</Td>");
        ExcelString.Append("</TR>");


        for (int i = 0; i < table.Columns.Count; i++)
        {
            if (table.Columns[i].ColumnName == "StyleID" || table.Columns[i].ColumnName == "BUYER_NAME")
                continue;

            ExcelString.Append("<Td>");
            ExcelString.Append("<B>");
            if (Status == "1" && table.Columns[i].ColumnName == "Final_Ship_Date")
                ExcelString.Append("Shipped Date");
            else if (Status == "0" && table.Columns[i].ColumnName == "Final_Ship_Date")
                ExcelString.Append("Ex-Fact Date");
            else
                ExcelString.Append(table.Columns[i].ColumnName);

            ExcelString.Append("</B>");
            ExcelString.Append("</Td>");
        }

        foreach (DataRow row in table.Rows)
        {
            ExcelString.Append("<TR>");
            for (int i = 0; i < table.Columns.Count; i++)
            {
                if (table.Columns[i].ColumnName == "StyleID" || table.Columns[i].ColumnName == "BUYER_NAME")
                    continue;

                ExcelString.Append("<Td>");
                ExcelString.Append(row[i].ToString());
                ExcelString.Append("</Td>");

            }

            ExcelString.Append("</TR>");
        }
        ExcelString.Append("</Table>");

        return ExcelString.ToString();
    }
    #endregion


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CDropDown[] BindDropDownControl(string BindType, string FilterValue, string Dependval)
    {

        List<CDropDown> details = new List<CDropDown>();
        DataTable dt = new DataTable();

        string str = "Ol_SPBindSample_Merch_order " + BindType + ",'" + FilterValue + "','" + Dependval + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CDropDown DropDownDet = new CDropDown();
            DropDownDet.DataId = dtrow["DataId"].ToString();
            DropDownDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(DropDownDet);
        }

        return details.ToArray();
    }
    public class CDropDown
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GenerateTaxInvoice(string Compcode, string Jobwork, string taxInvoiceDate, string InvoiceType)
    {
        string ret = "";

        string str = " Select top 1 Convert(varchar,DDate,106) DDate1 from DaysList where Holiday =0 and DDate <= '" + taxInvoiceDate + "' Order by DDate desc ";
        taxInvoiceDate = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        str = "Select dbo.[OL_GenrateTaxInvoiceNo] ('" + Compcode + "','" + Jobwork + "','" + taxInvoiceDate + "'," + InvoiceType + ")";
        ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        ret = ret + "*" + taxInvoiceDate;

        return ret;
    }

    #region Bind Get Challan Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Challan_Class[] GetChallanDetail(string Compcode, string ChallanNo, string MatType, string Jobwork)
    {
        List<Challan_Class> details = new List<Challan_Class>();
        DataTable dt = new DataTable();

        string str = "";
        //if (MatType == "F")
        //{
        //    str = " Select  I.ChallanNo, convert(varchar,I.ChallanDt,106) ChallanDt, P.NAme, isnull(I.Tax_Invoice_No,dbo.[OL_GenrateTaxInvoiceNo](I.CompCode)) Tax_Invoice_No ";
        //    str += " ,convert(varchar, isnull(I.Tax_Invoice_Dt,getdate()),106) Tax_Invoice_Dt, I.GST_Bill_Type, I.GST_BillNo,sum(I.Qty_issue * I.rate) GST_ApproxVal,'F' MatType ";
        //    str += "   from IssueF I inner Join PTY_MT P on P.id= I.Vendor  where ChallanNo = '" + ChallanNo + "' and  CompCode= '" + Compcode + "'";
        //    str += " group by I.ChallanNo, convert(varchar,I.ChallanDt,106), P.NAme,I.Tax_Invoice_No,I.CompCode,I.Tax_Invoice_Dt,I.GST_Bill_Type,I.GST_BillNo ";
        //}

        //if (MatType == "A")
        //{
        //    str = " Select top 1 I.ChallanNo,convert(varchar,I.ChallanDt,106) ChallanDt, P.NAme, isnull(I.Tax_Invoice_No,dbo.[OL_GenrateTaxInvoiceNo](I.CompCode)) Tax_Invoice_No ";
        //    str += " , convert(varchar, isnull(I.Tax_Invoice_Dt,getdate()),106)  Tax_Invoice_Dt, I.GST_Bill_Type, I.GST_BillNo, sum(I.Qty_issue * I.rate)  GST_ApproxVal,'A' MatType ";
        //    str += "   from IssueA I inner Join PTY_MT P on P.id= I.Vendor  where ChallanNo = '" + ChallanNo + "' and  CompCode= '" + Compcode + "'";
        //    str += " group by I.ChallanNo, convert(varchar,I.ChallanDt,106), P.NAme,I.Tax_Invoice_No,I.CompCode,I.Tax_Invoice_Dt,I.GST_Bill_Type,I.GST_BillNo ";
        //}

        str = "Sp_GetTaxInvoiceChallanDetail '" + ChallanNo + "','" + Compcode + "','" + MatType + "'," + Jobwork + "";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            Challan_Class _Challan = new Challan_Class();
            _Challan.ChallanNo = dtrow["ChallanNo"].ToString();
            _Challan.ChallanDt = dtrow["ChallanDt"].ToString();
            _Challan.Party = dtrow["NAme"].ToString();
            _Challan.Tax_Invoice_No = dtrow["Tax_Invoice_No"].ToString();
            _Challan.Tax_Invoice_Dt = dtrow["Tax_Invoice_Dt"].ToString();

            _Challan.GST_Bill_Type = dtrow["GST_Bill_Type"].ToString();
            _Challan.GST_BillNo = dtrow["GST_BillNo"].ToString();

            _Challan.ApproxValue = dtrow["GST_ApproxVal"].ToString();
            _Challan.MatType = dtrow["MatType"].ToString();

            _Challan.OtherTaxable = dtrow["OtherTaxable"].ToString();
            _Challan.OtherTaxablePer = dtrow["OtherTaxablePer"].ToString();
            _Challan.OtherTaxableAmount = dtrow["OtherTaxableAmount"].ToString();
            _Challan.OtherNonTaxable = dtrow["OtherNonTaxable"].ToString();
            _Challan.Discount = dtrow["Discount"].ToString();
            _Challan.Tcs_Per = dtrow["Tcs_Per"].ToString();
            _Challan.TCS_Value = dtrow["TCS_Value"].ToString();
            _Challan.TotalAmount = dtrow["TotalAmount"].ToString();

            details.Add(_Challan);
        }

        return details.ToArray();
    }

    public class Challan_Class
    {
        public string ChallanNo { get; set; }
        public string ChallanDt { get; set; }
        public string Party { get; set; }
        public string Tax_Invoice_No { get; set; }
        public string Tax_Invoice_Dt { get; set; }

        public string GST_Bill_Type { get; set; }
        public string GST_BillNo { get; set; }
        public string ApproxValue { get; set; }
        public string MatType { get; set; }

        public string OtherTaxable { get; set; }
        public string OtherTaxablePer { get; set; }
        public string OtherTaxableAmount { get; set; }
        public string OtherNonTaxable { get; set; }
        public string Discount { get; set; }
        public string Tcs_Per { get; set; }
        public string TCS_Value { get; set; }
        public string TotalAmount { get; set; }


    }

    #endregion

    #region BindBillToShippTo
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Party[] BindBillToShippTo(string FilterText)
    {
        List<Party> details = new List<Party>();
        DataTable dt = new DataTable();
        string str = "";
        if (FilterText == "")
        {
            str = "select top 30 ID,NAME,Address_1+ ' ' +Address_2 +','+ City +',' + State Address from PTY_MT where  [TYPE]  <> 'NOT IN USE'";
        }
        else
        {
            str = "select top 30 ID,NAME,Address_1+ ' ' +Address_2 +','+ City +',' + State Address from PTY_MT where  NAME like '" + FilterText + "%'  and [TYPE]  <> 'NOT IN USE'";
        }

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Party GSTDet = new Party();
            GSTDet.Id = dtrow["ID"].ToString();
            GSTDet.PartyName = dtrow["NAME"].ToString();
            GSTDet.PartyAddress = dtrow["Address"].ToString();
            details.Add(GSTDet);
        }
        return details.ToArray();
    }
    public class Party
    {
        public string Id { get; set; }
        public string PartyName { get; set; }
        public string PartyAddress { get; set; }
    }

    #endregion


    #region BindAccParty
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Party[] BindAccParty(string FilterText, string DDate, string Type, string TaxInvoice_No, string PartyType)
    {
        List<Party> details = new List<Party>();
        DataTable dt = new DataTable();
        string str = "";



        str = "Sp_GetAccountParty '" + DDate + "','" + FilterText + "'," + Type + ",'" + TaxInvoice_No + "'," + PartyType + "";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Party GSTDet = new Party();
            GSTDet.Id = dtrow["v_ecode"].ToString();
            GSTDet.PartyName = dtrow["v_name"].ToString();
            details.Add(GSTDet);
        }
        return details.ToArray();
    }
    #endregion


    #region Bind GST ChallanType
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static GSTChallanType[] BindGST_ChallanType()
    {
        List<GSTChallanType> details = new List<GSTChallanType>();
        DataTable dt = new DataTable();
        string str = "Select Challan_Type,ID from GSTChallan_Type";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            GSTChallanType GSTDet = new GSTChallanType();
            GSTDet.Id = dtrow["Challan_Type"].ToString();
            GSTDet.Challan_Type = dtrow["Challan_Type"].ToString();
            details.Add(GSTDet);
        }
        return details.ToArray();
    }
    public class GSTChallanType
    {
        public string Id { get; set; }
        public string Challan_Type { get; set; }
    }

    #endregion

    #region Bind Company
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Company[] BindCompany(string UserName)
    {
        List<Company> details = new List<Company>();
        DataTable dt = new DataTable();
        string str = "Select distinct Tax_Invoice_Prefix, Alias  from PREMISES where Work_Prod  ='Y' and id ";
        str += " in (Select item from dbo.Split((Select replace(UserGroupPremises,'''','')  from USER_RIGHT where [LOGIN] = '" + UserName + "'),','))  and Tax_Invoice_Prefix <> '' ";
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
}