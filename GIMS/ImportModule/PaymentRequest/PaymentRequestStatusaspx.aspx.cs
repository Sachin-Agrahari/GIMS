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

public partial class Accessory_PaymentRequestStatusaspx : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string CompCode = Session["CookieConnection"].ToString();
        string Type = "Pending";

        if (Request.QueryString["Type"] != null)
            Type = Request.QueryString["Type"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + CompCode + "','" + Type + "');", true);
    }



    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindVendor(string CompCode)
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select 0 id,'' WashName union All Select id,WashName from Wash_Process Order by 2  ";

            str = "   Select V.id,v.Name Vendor ";
            str += "    From TT_Payment_Detail S  ";
            str += "  Inner Join TT_Payment   m On m.compcode=s.compcode And m.entryNo= s.entryNo And m.entryDate= s.entryDate  ";
            str += "  Left Join Premises      P on s.ci_premises = p.ID  ";
            str += "  Left Join Pty_mt    V On S.Vendor = V.ID  ";
            str += "   Where S.MatType = 'ACCESSORY'  ";
            str += "  And S.CompCode In (Select CompCode From Premises Where CompCode <> '' And CompanyID In ( Select Item From Dbo.Split( (SELECT groupCompanyID fROM pREMISES Where CompCode = '" + CompCode + "'), ',') ))  ";
            str += "  And Isnull( m.BillType,0) = 1  ";
            str += "  And S.EntryDate >= '2021-04-01'  ";
            str += "  Group by V.id,v.Name  ";
            str += "   Order by 2  ";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataId = dtrow["id"].ToString();
                Common.DataValue = dtrow["Vendor"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    public class CCommon
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }


    public class GridJdata
    {
        public string EntryNo { get; set; }
        public string Status { get; set; }
        public string ReceviedDate { get; set; }
        public string Bank_Rec_Date { get; set; }
        public string TTDetail { get; set; }
        public string TTDate { get; set; }
        public string Remark { get; set; }
        public string ApproxRateDate { get; set; }
    }

    [WebMethod]
    public static string SaveRecord(GridJdata[] GridJdata, string Type
        )
    {
        var Username = HttpContext.Current.Session["LoginName"].ToString();
        try
        {
            string str = "";
            string Pay_Req_No = "";
            str = " Select isnull(max(Pay_Req_No),0) + 1  from TT_Payment_Detail ";
            Pay_Req_No = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

            foreach (GridJdata row in GridJdata.ToList())
            {
                if (Type == "FORWARD_TO_BANK")
                    str = " update TT_Payment_Detail Set Pay_Req_No='" + Pay_Req_No + "',Pay_Req_Date='" + row.ReceviedDate + "',Remark='" + row.Remark + "' where entryno = '" + row.EntryNo + "'";
                if (Type == "BANK_CONFIRMATION")
                    str = " update TT_Payment_Detail Set TT_Rec_No='" + row.TTDetail + "',TT_Rec_Date='" + row.TTDate + "',Bank_Rec_Date='" + row.Bank_Rec_Date + "' where entryno = '" + row.EntryNo + "'";
                if (Type == "PAYMENT_ENTRY")
                    str = " update TT_Payment_Detail Set TT_Rec_No='" + row.TTDetail + "',TT_Rec_Date='" + row.TTDate + "' where entryno = '" + row.EntryNo + "'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }
        }
        catch { }
        return "";
    }

    public static DataTable GetData(string CompCode, string FromDate, string ToDate, string vendor, string status, string Type, string EntryNo, int DataType)
    {

        string MvQry = "";
        if (DataType == 0)
        {
            MvQry = " Select S.EntryNo, Convert(varchar,S.EntryDate,106) EntryDate , v.Name Vendor, SUM(S.Amount) AMOUNT,'BOE' Mode , Convert(varchar,S.PayDate,106)  PayDate, S.Pay_Req_no, isnull(Convert(varchar,Max(S.Pay_Req_Date),106),'')  Pay_Req_Date_nu ,isnull(AttchedFileName,'') AttchedFileName ";
            MvQry += " ,isnull(Max(TT_Rec_No),'') TT_Rec_No,  isnull(Convert(varchar,Max(TT_Rec_Date),106),'') TT_Rec_Date,isnull(Max(S.Remark),'') Remark,S.Curr  ,  isnull(Convert(varchar,Max(S.Bank_Rec_Date),106),'')   Bank_Rec_Date ";
            MvQry += " ,max(p1.Port_Type) Port_Loading, max(p2.Port_Type) Port_Delv, max(ad_Code) ad_Code, max(p3.Port_Type) CustomSTN    ";
        }
        else
        {
            MvQry = " Select S.EntryNo, Convert(varchar,S.EntryDate,106) EntryDate , v.Name Vendor ";
            MvQry += " , S.BOENO, Convert(varchar, S.BOEDATE,106) BOEDATE, SUM(S.Amount) AMOUNT ";
            MvQry += " , max(ad_Code) ad_Code ,max(p1.Port_Type) Port_Loading, max(p2.Port_Type) Port_Delv, max(p3.Port_Type) CustomSTN     ";
        }
        MvQry += " From TT_Payment_Detail S ";
        MvQry += " Inner Join TT_Payment   m On m.compcode=s.compcode And m.entryNo= s.entryNo And m.entryDate= s.entryDate ";
        MvQry += " Left Join Premises      P on s.ci_premises = p.ID ";
        MvQry += " Left Join Pty_mt    V On S.Vendor = V.ID ";

        MvQry += "  Left Join ( ";
        MvQry += "    Select CINO, max(LoadingPort) LoadingPort, max(DelPlace) DelPlace, max(ad_code) ad_code , max(CustomSTN) CustomSTN, Vendor   ";
        MvQry += "    From Commercial_invoice  ";
        MvQry += "   Where CompCode In (Select CompCode From Premises Where CompCode <> '' And CompanyID In ( Select Item From Dbo.Split( (SELECT groupCompanyID fROM pREMISES Where CompCode = '" + CompCode + "'), ',') ))   ";
        MvQry += "   Group by CINO, Vendor ";
        MvQry += "   ) As CI On Ci.Cino = S.Invoiceno And Ci.Vendor = S.Vendor ";
        MvQry += "  Left Join PORT_Type p1 On Ci.LoadingPort = p1.id ";
        MvQry += "  Left Join PORT_Type p2 On Ci.DelPlace = p2.id ";
        MvQry += "  Left Join PORT_Type p3 On Ci.CustomSTN = p3.id  ";
        MvQry += " Where S.MatType = 'ACCESSORY' ";
        MvQry += " And S.CompCode In (Select CompCode From Premises Where CompCode <> '' And CompanyID In ( Select Item From Dbo.Split( (SELECT groupCompanyID fROM pREMISES Where CompCode = '" + CompCode + "'), ',') )) ";
        MvQry += " And Isnull( m.BillType,0) = 1 ";
        MvQry += " And S.EntryDate >= '2021-04-01' ";
        MvQry += " And S.EntryDate >= '" + FromDate + "' ";
        MvQry += " And S.EntryDate <= '" + ToDate + "' ";

        if (EntryNo != "")
        {
            MvQry += " And   S.EntryNo in (Select item from dbo.split('" + EntryNo + "',','))  ";
        }

        if (vendor != "0" && vendor != "")
            MvQry += " And S.Vendor = " + vendor;

        if (Type == "FORWARD_TO_BANK")
        {
            if (status.ToString().ToUpper() == "PENDING")
                MvQry += " And Isnull(S.Pay_Req_no,0) = 0";
            else
                MvQry += " And Isnull(S.Pay_Req_no,0) <> 0";
        }

        if (Type == "BANK_CONFIRMATION")
        {
            MvQry += " And Isnull(S.Pay_Req_no,0) <> 0";
            if (status.ToString().ToUpper() == "PENDING")
                MvQry += " And Bank_Rec_Date is null ";
            else
                MvQry += " And Bank_Rec_Date  is not null ";
        }

        if (Type == "PAYMENT_ENTRY")
        {
            MvQry += " And Isnull(S.Pay_Req_no,0) <> 0";
            MvQry += " And Bank_Rec_Date is not null ";
            if (status.ToString().ToUpper() == "PENDING")
                MvQry += " And isnull(TT_Rec_No,'') = '' ";
            else
                MvQry += " And isnull(TT_Rec_No,'') <> '' ";
        }

        if (DataType == 0)
        {
            MvQry += " Group by S.EntryNo, S.EntryDate, v.Name, S.PayDate, S.Pay_Req_no, S.Pay_Req_Date ,isnull(AttchedFileName,''),S.Curr ";
        }
        else
        {
            MvQry += " Group by S.EntryNo, S.EntryDate, v.Name, S.PayDate, S.Pay_Req_no, S.Pay_Req_Date ,isnull(AttchedFileName,''),S.Curr , S.BOENO,  Convert(varchar, S.BOEDATE,106) ";
        }

        MvQry += " Order by 1 ";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, MvQry).Tables[0];
        return dt;
    }

    #region Bind Main Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindmainGrid(string CompCode, string FromDate, string ToDate, string vendor, string status, string Type)
    {
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();


        dt = GetData(CompCode, FromDate, ToDate, vendor, status, Type, "", 0);

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                if (col.ColumnName == "AMOUNT")
                    row.Add(col.ColumnName, Convert.ToSingle(dr[col].ToString()).ToString("########.00"));
                else
                    row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }
        return rows;
    }
    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ExportData(string CompCode, string FromDate, string ToDate, string vendor, string status, string Type, string EntryNo, int DataType)
    {
        if (DataType == 0)
            return ExportReport(CompCode, FromDate, ToDate, vendor, status, Type, EntryNo, DataType);
        else
            return ExportDetailReport(CompCode, FromDate, ToDate, vendor, status, Type, EntryNo, DataType);
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ExportReport(string CompCode, string FromDate, string ToDate, string vendor, string status, string Type, string EntryNo, int DataType)
    {
        DataTable dt = GetData(CompCode, FromDate, ToDate, vendor, status, Type, EntryNo, DataType);
        StringBuilder strReport = new StringBuilder();

        strReport.Append("<table border='1' cellspacing='2' class='cell-border tblGD table table-fixed' cellpadding='2' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");
        strReport.Append("<thead>");
        strReport.Append("<tr>");
        strReport.Append("<th> EntryNo </th>");
        strReport.Append("<th> EntryDate </th>");
        strReport.Append("<th> Vendor </th>");
        strReport.Append("<th style='text-align:right;' > AMOUNT </th>");
        strReport.Append("<th> Curr </th>");
        strReport.Append("<th> Mode </th>");

        strReport.Append("<th> PayDate </th>");
        strReport.Append("<th> Pay_Req_no </th>");
        strReport.Append("<th> Pay_Req_Date_nu</th>");
        strReport.Append("<th> TT_Rec_No </th>");
        strReport.Append("<th> TT_Rec_Date </th>");
        strReport.Append("<th> Remark </th>");
        strReport.Append("<th> Bank_Rec_Date </th>");
        strReport.Append("<th> AD CODE </th>");
        strReport.Append("<th> PORT OF LOADING </th>");
        strReport.Append("<th> PORT OF DESTINATION </th>");
        strReport.Append("<th> CUSTOM STN </th>");
        strReport.Append("</tr>");
        strReport.Append("</thead>");
        strReport.Append("<tbody>");
        foreach (DataRow row in dt.Rows)
        {
            strReport.Append("<tr>");
            strReport.Append("<td> " + row["EntryNo"] + " </td>");
            strReport.Append("<td> " + row["EntryDate"] + " </td>");
            strReport.Append("<td> " + row["Vendor"] + " </td>");
            strReport.Append("<td style='text-align:right;' > " + row["AMOUNT"] + " </td>");
            strReport.Append("<td>  " + row["Curr"] + " </td>");
            strReport.Append("<td> " + row["Mode"] + " </td>");
            strReport.Append("<td> " + row["PayDate"] + " </td>");
            strReport.Append("<td> " + row["Pay_Req_no"] + " </td>");
            strReport.Append("<td> " + row["Pay_Req_Date_nu"] + " </td>");
            strReport.Append("<td> " + row["TT_Rec_No"] + " </td>");
            strReport.Append("<td> " + row["TT_Rec_Date"] + " </td>");
            strReport.Append("<td> " + row["Remark"] + " </td>");
            strReport.Append("<td> " + row["Bank_Rec_Date"] + " </td>");
            strReport.Append("<td> " + row["ad_Code"] + " </td>");
            strReport.Append("<td> " + row["Port_Loading"] + " </td>");
            strReport.Append("<td> " + row["Port_Delv"] + " </td>");
            strReport.Append("<td> " + row["CustomSTN"] + " </td>");
            strReport.Append("</tr>");
        }
        strReport.Append("</tbody>");
        strReport.Append("</table>");

        return strReport.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ExportDetailReport(string CompCode, string FromDate, string ToDate, string vendor, string status, string Type, string EntryNo, int DataType)
    {
        DataTable dt = GetData(CompCode, FromDate, ToDate, vendor, status, Type, EntryNo, DataType);
        StringBuilder strReport = new StringBuilder();

        strReport.Append("<table border='1' cellspacing='2' class='cell-border tblGD table table-fixed' cellpadding='2' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");
        strReport.Append("<thead>");
        strReport.Append("<tr>");
        strReport.Append("<th> EntryNo </th>");
        strReport.Append("<th> EntryDate </th>");
        strReport.Append("<th> Vendor </th>");
        strReport.Append("<th> BOE# </th>");
        strReport.Append("<th> BOE DATE </th>");
        strReport.Append("<th style='text-align:right;' > AMOUNT </th>");
        strReport.Append("<th> AD CODE </th>");
        strReport.Append("<th> Port_Loading </th>");
        strReport.Append("<th> Port_Delv </th>");
        strReport.Append("<th> Custom STN </th>");
        strReport.Append("</tr>");
        strReport.Append("</thead>");
        strReport.Append("<tbody>");
        foreach (DataRow row in dt.Rows)
        {
            strReport.Append("<tr>");
            strReport.Append("<td> " + row["EntryNo"] + " </td>");
            strReport.Append("<td> " + row["EntryDate"] + " </td>");
            strReport.Append("<td> " + row["Vendor"] + " </td>");
            strReport.Append("<td> " + row["BOENO"] + " </td>");
            strReport.Append("<td> " + row["BOEDATE"] + " </td>");
            strReport.Append("<td style='text-align:right;' > " + row["AMOUNT"] + " </td>");
            strReport.Append("<td> " + row["ad_Code"] + " </td>");
            strReport.Append("<td> " + row["Port_Loading"] + " </td>");
            strReport.Append("<td> " + row["Port_Delv"] + " </td>");
            strReport.Append("<td> " + row["CustomSTN"] + " </td>");
            strReport.Append("</tr>");
        }
        strReport.Append("</tbody>");
        strReport.Append("</table>");

        return strReport.ToString();
    }



}