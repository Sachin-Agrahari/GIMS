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

public partial class ExportOrder_Update_TaxInvoice_EwayBill : System.Web.UI.Page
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

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + compcode + "','" + LoginName + "','" + type + "');", true);
    }


    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindTaxInvoice(string Universalsearch, string FromDate,
            string ToDate, string Company, string ChallanType)
    {
        DataTable dt = null;
        string str = "Sp_TaxInvoiceEway '" + Universalsearch + "','" + FromDate + "','" + ToDate + "','" + Company + "'," + ChallanType + "";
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


    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string Update_TaxInvoiceNo(string ChallanNo, string ChallanDt, string txtTaxInvoiceDt, string GST_Bill_Type
        , string GST_BillNo, string ApproxValue, string Compcode, string LoginName, string MatType, string Transportation_mode
        , string Vehicle_No, string DateOfSupply, string PlaceOfSupply, string BillTo, string ShipTo, string HSNCode
        , string GSTPER, string Rate, string DriverName)
    {

        string TaxChallanNo = " Sp_GenerateTaxInvoiceChallan '" + ChallanNo + "','" + ChallanDt + "','" + txtTaxInvoiceDt + "','" + GST_Bill_Type
            + "','" + GST_BillNo + "','" + ApproxValue + "','" + Compcode + "','" + LoginName + "','" + MatType
            + "','" + Transportation_mode + "','" + Vehicle_No + "','" + DateOfSupply + "','" + PlaceOfSupply
            + "','" + BillTo + "','" + ShipTo + "','" + HSNCode + "','" + GSTPER + "','" + Rate + "','" + DriverName + "'";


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
    public static string UpdateProduction(string ChallanNo, string EwayBill, string SAC_Code, string HSN_Code, string Qty, string Rate, string GST, string GST_Type)
    {
        string str = "";
        double Amt = double.Parse(Qty) * double.Parse(Rate);

        double SGST_VAlue =0;
        double CGST_VAlue =0;
        double IGST_VAlue = 0;

        if (GST == "")
        {
            GST = "0";
        }
            SGST_VAlue = Amt * ((double.Parse(GST) / 2) / 100);
            CGST_VAlue = Amt * ((double.Parse(GST) / 2) / 100);
            IGST_VAlue = Amt * ((double.Parse(GST)) / 100);
        

        if (GST_Type == "C")
            str = " update  Production Set  GST_BillNo = '" + EwayBill + "',SAC_Code='" + SAC_Code + "', HSN_Code='" + HSN_Code
                + "', Cost='" + Rate + "',SGST_Per = " + GST + "/2.0, CGST_Per = " + GST + "/2.0, SGST_VAlue = " + SGST_VAlue + " , CGST_VAlue = " + CGST_VAlue + "  where Ch_ord_No  ='" + ChallanNo + "'";
        else
            str = " update  Production Set  GST_BillNo = '" + EwayBill + "',SAC_Code='" + SAC_Code + "', HSN_Code='" + HSN_Code
                + "', Cost='" + Rate + "',IGST_Per = " + GST + ", IGST_VAlue = " + IGST_VAlue + " where Ch_ord_No  ='" + ChallanNo + "'";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();


        str = " update  Production Set   GST_ApproxVal=" + Amt + "+ isnull(SGST_VAlue,0) + isnull(CGST_VAlue,0) + isnull(IGST_VAlue,0)   where Ch_ord_No  ='" + ChallanNo + "'";

        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        return "";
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
    public static string Update_EwayBillNo(ChallanNos[] ChallanNos, string Head)
    {
        var LoginName = HttpContext.Current.Session["LoginName"].ToString();
        foreach (ChallanNos row in ChallanNos.ToList())
        {
            if (row.ChallanNo != "" && row.Status == "Yes")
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
        foreach (ChallanNos row in ChallanNos.ToList())
        {
            if (row.ChallanNo != "" && row.MatType != "")
            {
                string str = "";
                if (row.MatType == "F")
                {
                    str = "Update IssueF Set Req_TaxInvoice='J' where ChallanNo ='" + row.ChallanNo + "' and Compcode= '" + row.Compcode + "'";
                }
                else if (row.MatType == "A")
                {
                    str = "Update IssueA Set Req_TaxInvoice='J' where ChallanNo ='" + row.ChallanNo + "' and Compcode= '" + row.Compcode + "'";
                }
                else if (row.MatType == "P")
                {
                    str = "Update Production Set Req_TaxInvoice='J' where CH_Ord_No ='" + row.ChallanNo + "' ";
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

    #region Bind Get Challan Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Challan_Class[] GetChallanDetail(string Compcode, string ChallanNo, string MatType)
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

        str = "Sp_GetTaxInvoiceChallanDetail '" + ChallanNo + "','" + Compcode + "','" + MatType + "'";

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
            str = "select top 20 ID,NAME from PTY_MT where  [TYPE]  <> 'NOT IN USE'";
        }
        else
        {
            str = "select top 20 ID,NAME from PTY_MT where  NAME like '" + FilterText + "%'  and [TYPE]  <> 'NOT IN USE'";
        }

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Party GSTDet = new Party();
            GSTDet.Id = dtrow["ID"].ToString();
            GSTDet.PartyName = dtrow["NAME"].ToString();
            details.Add(GSTDet);
        }
        return details.ToArray();
    }
    public class Party
    {
        public string Id { get; set; }
        public string PartyName { get; set; }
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
        str += " in (Select item from dbo.Split((Select replace(UserGroupPremises,'''','')  from USER_RIGHT where [LOGIN] = '" + UserName + "'),','))";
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