using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_UpDation_Invoice_Detail_BillPassingReport : System.Web.UI.Page
{
    public static string InvoiceNO { get; set; }
   // public static string ID { get; set; }
    public static string Compcode { get; set; }
    public static string MatType { get; set; }
    public static string Vendor { get; set; }
    public static string Filtreid { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        Compcode = Session["CookieConnection"].ToString();// "GG225";
        MatType = Request.QueryString["MatType"].ToString();
        Vendor = Request.QueryString["Vendor"].ToString();
        //InvoiceNO = Request.QueryString["InvoiceNO"].ToString();
        Filtreid = Request.QueryString["Filtreid"].ToString();
        BillPassingSummaryStatus();

    }

    public void BillPassingSummaryStatus()
    {

        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[5];

            paramsToStore[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
            paramsToStore[0].Value = Compcode;

            paramsToStore[1] = new SqlParameter("@MatType", SqlDbType.VarChar);
            paramsToStore[1].Value = MatType;

            paramsToStore[2] = new SqlParameter("@Filtreid", SqlDbType.VarChar);
            paramsToStore[2].Value = Filtreid;

            paramsToStore[3] = new SqlParameter("@Vendor", SqlDbType.Int);
            paramsToStore[3].Value = Vendor;

            paramsToStore[4] = new SqlParameter("@RepType", SqlDbType.Int);
            paramsToStore[4].Value = 1;

            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLBindTagGRn_New", paramsToStore);
            string str = "";


            #region Header Row

            str += "<table width='100%'> <tr style='background-color:white;border:none' height=30px>";
            str += "<td  align='center' style='width=100%;text-decoration: underline; font-weight: bold; font-size: 14px; font-family: Arial' colspan='13'>BillPassing Summary Sheet</td>";
            str += "</tr></table>";
            str += "<table width='100%'> <tr style='background-color:white;border:none' height=25px>";
            str += "<tr>";
            str += "<td class='ts_Class'>Pass Date</td><td class='ts_Class2'>:&nbsp; " + ds.Tables[0].Rows[0]["PassDt"].ToString() + "</td>";
            str += "<td class='ts_Class'>Pass By</td><td class='ts_Class2'>:&nbsp; " + ds.Tables[0].Rows[0]["PASS_SUserName"].ToString() + "</td>";
            str += "</tr>";
            str += "</tr>";
            str += "<td class='ts_Class'>Invoice No</td><td class='ts_Class2'>:&nbsp; " + ds.Tables[0].Rows[0]["Invoice_no"].ToString() + "</td>";
            str += "<td class='ts_Class'>Challan No</td><td class='ts_Class2'>:&nbsp; " + ds.Tables[0].Rows[0]["Challanno"].ToString() + "</td>";
            str += "<td class='ts_Class'>Grn No</td><td class='ts_Class2'>:&nbsp;" + ds.Tables[0].Rows[0]["Grn_no"].ToString() + "</td>";
            str += "</tr>";
            str += "<tr>";
            str += "<td class='ts_Class'>Invoice Date</td><td class='ts_Class2'>:&nbsp; " + ds.Tables[0].Rows[0]["invoice_dt"].ToString() + "</td>";
            str += "<td class='ts_Class'>Challan Date</td><td class='ts_Class2'>: &nbsp;" + ds.Tables[0].Rows[0]["Challandt"].ToString() + "</td>";
            str += "<td class='ts_Class'>Grn Date</td><td class='ts_Class2'>:&nbsp;" + ds.Tables[0].Rows[0]["Grn_dt"].ToString() + "</td>";
            str += "</tr>";

            str += "<tr>";
            str += "<td style='height:20px;'></td>";
            str += "</tr>";

            str += "</table>";

            str += " <table  width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            str += " <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
            str += " <td align='left' valign='top' style='font-weight: bold;' >Vendor</td>";
            str += " <td align='left' valign='top' style='font-weight: bold;' >Bill In</td>";            
            str += " <td align='left' valign='top' style='font-weight: bold;' >Item</td>";
            str += " <td align='left' valign='top' style='font-weight: bold;' >TC</td>";
            str += " <td align='left' valign='top' style='font-weight: bold;' >Voucher No.</td>";
            str += " <td align='left' valign='top' style='font-weight: bold;' >Rec Qty</td>";
            str += " <td align='left' valign='top' style='font-weight: bold;' >Rate</td>";
            str += " <td align='left' valign='top' style='font-weight: bold;' >Amount</td>";

            str += "</tr>";
            #endregion

            if (ds.Tables[0].Rows.Count > 0)
            {
                DataTable dt_uniqe = new DataTable();

                decimal TotRec = 0;
                decimal TotAmount = 0;
                for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                {
                    #region Row Creation
                    str += "<tr>";
                    str += "<td class='ts_Class2'>" + ds.Tables[0].Rows[j]["VendorName"].ToString() + "</td>";
                    str += "<td class='ts_Class2'>" + ds.Tables[0].Rows[j]["BillIn"].ToString() + "</td>";                    
                    str += "<td class='ts_Class2'>" + ds.Tables[0].Rows[j]["Item"].ToString() + "</td>";
                    str += "<td class='ts_Class2' >" + ds.Tables[0].Rows[j]["TC"].ToString() + "</td>";
                    str += "<td class='ts_Class2'>" + ds.Tables[0].Rows[j]["VoucherNO"].ToString() + "</td>";
                    str += "<td class='ts_Class2' align='right'>" + ds.Tables[0].Rows[j]["Recvd_qty"].ToString() + "</td>";
                    str += "<td class='ts_Class2' align='right'>" + ds.Tables[0].Rows[j]["rate"].ToString() + "</td>";
                    str += "<td class='ts_Class2' align='right'>" + float.Parse(ds.Tables[0].Rows[j]["Recvd_qty"].ToString()) * float.Parse(ds.Tables[0].Rows[j]["rate"].ToString()) + "</td>";
                    str += "</tr>";
                    TotRec += Convert.ToDecimal(ds.Tables[0].Rows[j]["Recvd_qty"].ToString());
                    TotAmount += Convert.ToDecimal(ds.Tables[0].Rows[j]["Recvd_qty"].ToString()) * Convert.ToDecimal(ds.Tables[0].Rows[j]["rate"].ToString());

                    #endregion

                }

                str += "<tr  style='background-color: #FFFCFC; border-bottom: solid 2px #000000' >";
                str += "<td class='ts_Class2'></td>";
                str += "<td class='ts_Class2'></td>";
                str += "<td class='ts_Class2'></td>";
                str += "<td class='ts_Class2'></td>";
                str += "<td class='ts_Class2'></td>";
                str += "<td align='right' valign='top'>" + TotRec + " </td>";
                str += "<td class='ts_Class2'></td>";
                str += "<td align='right' valign='top'>" + TotAmount + " </td>";
                str += "</tr>";

                DataTable dttax = GetTaxData(ds.Tables[0].Rows[0]["Allids"].ToString());
                if (dttax.Rows.Count > 0)
                {
                    str += "<table width='100%'> <tr style='background-color:white;border:none' height=30px>";
                    str += "<td  align='center' style='width=100%;text-decoration: underline; font-weight: bold; font-size: 14px; font-family: Arial' colspan='13'></td>";
                    str += "</tr></table>";
                    str += "<table width='100%'> <tr style='background-color:white;border:none' height=25px>";
                    str += "</tr>";
                    str += "<td class='ts_Class'>Sales Tax 	</td><td class='ts_Class2'>:&nbsp; " + dttax.Rows[0]["SALESTAX"].ToString() + "</td>";
                    str += "<td class='ts_Class'>Excise</td><td class='ts_Class2'>:&nbsp; " + dttax.Rows[0]["EXCISE"].ToString() + "</td>";
                    str += "<td class='ts_Class'>Freight</td><td class='ts_Class2'>:&nbsp;" + dttax.Rows[0]["FREIGHT"].ToString() + "</td>";
                    str += "<td class='ts_Class'>Other</td><td class='ts_Class2'>:&nbsp; " + dttax.Rows[0]["OTHER"].ToString() + "</td>";
                    str += "<td class='ts_Class'>Discount</td><td class='ts_Class2'>:&nbsp; " + dttax.Rows[0]["Discount"].ToString() + "</td>";
                    //str += "<td class='ts_Class'>Debit</td><td class='ts_Class2'>:&nbsp; " + dttax.Rows[0]["Discount"].ToString() + "</td>";
                    str += "<td class='ts_Class'>Total Amount </td><td class='ts_Class2'>:&nbsp;" + dttax.Rows[0]["Total_Amount"].ToString() + "</td>";
                    str += "<td class='ts_Class'>Invoice Amount </td><td class='ts_Class2'>:&nbsp;" + dttax.Rows[0]["InvoiceAmount"].ToString() + "</td>";
                    str += "</tr>";
                    str += "<tr>";
                    str += "<td style='height:20px;'></td>";
                    str += "</tr>";

                    str += "</table>";

                }
                else
                {
                    str += "<table width='100%'> <tr style='background-color:white;border:none' height=30px>";
                    str += "<td  align='center' style='width=100%;text-decoration: underline; font-weight: bold; font-size: 14px; font-family: Arial' colspan='13'></td>";
                    str += "</tr></table>";
                    str += "<table width='100%'> <tr style='background-color:white;border:none' height=25px>";
                    str += "</tr>";
                    str += "<td class='ts_Class'>Sales Tax 	</td><td class='ts_Class2'>:&nbsp; 0</td>";
                    str += "<td class='ts_Class'>Excise</td><td class='ts_Class2'>:&nbsp; 0</td>";
                    str += "<td class='ts_Class'>Freight</td><td class='ts_Class2'>:&nbsp;0</td>";
                    str += "<td class='ts_Class'>Other</td><td class='ts_Class2'>:&nbsp; 0</td>";
                    str += "<td class='ts_Class'>Discount</td><td class='ts_Class2'>:&nbsp; 0</td>";
                    //str += "<td class='ts_Class'>Debit</td><td class='ts_Class2'>:&nbsp;0</td>";
                    str += "<td class='ts_Class'>Total Amount </td><td class='ts_Class2'>:&nbsp;0</td>";
                    str += "<td class='ts_Class'>Invoice Amount </td><td class='ts_Class2'>:&nbsp;0</td>";
                    str += "</tr>";
                    str += "<tr>";
                    str += "<td style='height:20px;'></td>";
                    str += "</tr>";

                    str += "</table>";
                }

                LiteralBillReport.Text = str;
            }
        }
        catch
        {
        }

    }

    public DataTable GetTaxData(string GRNId)
    {
        DataTable dt = new DataTable();
        string str = "";
        if (MatType.Trim().ToUpper() == "F")
        {
            str = "Select * from Grn_Fab_Head where id in (Select isnull(grnheadid,0) from grn_fab where id in(Select item from dbo.split('" + GRNId + "',',')))";
        }
        else
        {
            str = "Select * from Grn_Acc_Head where id in (Select isnull(grnheadid,0) from grn_acc where id in(Select item from dbo.split('" + GRNId + "',',')))";
        }
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }
}