using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_Popup_OtherDetail : System.Web.UI.Page
{
    public Globle GBmethod = new Globle();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["Department"].ToString() == "DISCOUNT")
            {
                FillDataForDiscount(Request.QueryString["Key_Number"].ToString(), Request.QueryString["Department"].ToString());
            }
            else
            {
                string Depart = Request.QueryString["Department"].ToString().Replace("^", "&");
                FillData(Request.QueryString["Key_Number"].ToString(), Depart);
            }
        }
    }

    public void FillData(string Key_Number, string Department)
    {
        try
        {
            DataTable dtt = new DataTable();
            string strSelect = " Select R.Grn_no, Convert(varchar,R.Grn_dt,106) Grn_dt, Ve.Name As Vendor,Convert(varchar,R.Invoice_dt,106) Invoice_dt, R.Invoice_No,cast(round(R.Bill_Amount,2) as numeric(10,2)) Bill_Amount,Bo.Name As Buyer, St.StyleNo, R.CompCode,  ";
            strSelect += "  R.Exp_Inv_No,Convert(varchar,R.Exp_Inv_Date,106)  Exp_Inv_Date, isnull(B.bill_type,'')  + '-' + isnull(BI.Bill_type_Items,'')  bill_type ,  R.Key_number ";
            strSelect += "      , (Select isnull(Qty,0) from OrderCalcQty where KEY_NUMBER='" + Key_Number + "') as Qty  ";
            strSelect += "  , (Select isnull(Avg_Rate,0) from OrderCalcQty where KEY_NUMBER='" + Key_Number + "') as Avg_Rate ";
            strSelect += " , (Select isnull(CCurr_Conv,0) from OrderCalcQty where KEY_NUMBER='" + Key_Number + "') as CCurr_Conv ";
            strSelect += " From Receive_Bill R Left Join Pty_Mt Ve On R.Vendor = Ve.ID ";
            strSelect += "  Left Join Pty_Mt Bo On R.Buyer = Bo.ID Left Join Style St On R.Style = St.ID ";
            strSelect += "  Left Join Bill_type          B             On R.Bill_Type = B.ID  ";
            strSelect += "  Left Join Bill_Type_Items BI  On R.Bill_Type_Items = BI.ID ";
            strSelect += " where R.Key_Number = '" + Key_Number + "' and B.bill_type= '" + Department + "' ORder BY Vendor";

            dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, strSelect).Tables[0];

            //DataTable Dt = dtt;
            string strHeader = "<table style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;font-weight:bold'><tr > <td style='text-align:center;Padding-Left:280px;font-size:medium'> " + Department + " DETAIL</td></tr><tr><td>Key Number : " + Key_Number + " </td> </tr></table>";

            string str = "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ";
            str += "<tr style='background-color:lightgray;'><td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;'  > Receipt No.<br/> Export Inv. No.  </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Receipt Date<br/> Exp. Inv. Dt. </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Buyer <br/> Style No </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Bill Type </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Bill No. </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Bill Date </td> ";
            str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Bill Amount</td> ";
            str += "</tr> ";

            string Party = "";
            Double BillAmount = 0;
            if (dtt.Rows.Count > 0)
            {
                for (int i = 0; i < dtt.Rows.Count; i++)
                {
                    if (dtt.Rows[i]["Vendor"].ToString().ToUpper() != Party.ToUpper())//Grouping of Permises                        
                    {
                        //if (i != 0)
                        //    str += "</table><div style='text-align:right;font: Bold 11px Arial, Helvetica, sans-serif;padding-right:10px'> Party Wise Total : &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + BillAmount + " </div><table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                        //BillAmount = 0;
                        str += "<tr><td Colspan='7'><strong>" + dtt.Rows[i]["Vendor"].ToString() + "</strong></td>  </tr>";
                        Party = dtt.Rows[i]["Vendor"].ToString();
                    }

                    str += "<tr><td style='width:80px;'>" + dtt.Rows[i]["Grn_No"].ToString() + " <br/> " + dtt.Rows[i]["Exp_Inv_no"].ToString() + "</td>  ";
                    str += "<td style='width:80px;'>" + dtt.Rows[i]["grn_dt"].ToString() + " <br/> " + dtt.Rows[i]["Exp_Inv_Date"].ToString() + "</td>  ";
                    str += "<td style='width:200px;' >" + dtt.Rows[i]["Buyer"].ToString() + " <br/> " + dtt.Rows[i]["StyleNo"].ToString() + "</td>  ";
                    str += "<td style='width:150px;' >" + dtt.Rows[i]["bill_Type"].ToString() + " </td>  ";
                    str += "<td style='width:100px;'>" + dtt.Rows[i]["Invoice_No"].ToString() + " </td>  ";
                    str += "<td style='width:80px;'>" + dtt.Rows[i]["Invoice_dt"].ToString() + " </td>  ";
                    str += "<td style='width:80px;text-align:right;padding-right:10px;'>" + GBmethod.ConvertToFloat(dtt.Rows[i]["Bill_Amount"].ToString(), 2) + " </td>  </tr>";
                    BillAmount += Convert.ToDouble(dtt.Rows[i]["Bill_Amount"].ToString());

                }

                str += "<tr style='background:#bfbbbb'><td Colspan='6' Style='text-align:right;padding-right:15px;font-weight:bold'> Total Bill Amount </td>  ";
                str += "<td style='width:80px;text-align:right;padding-right:10px'>" + GBmethod.ConvertToFloat(BillAmount.ToString(), 2) + " </td>  </tr>";

                str += "<tr style='background:#bfbbbb'><td Colspan='6' Style='text-align:right;padding-right:15px;font-weight:bold'> Ordered Qty </td>  ";
                str += "<td style='width:80px;text-align:right;padding-right:10px;'>" + dtt.Rows[0]["Qty"].ToString() + " </td>  </tr>";

                //str += "<tr style='background:#bfbbbb'><td Colspan='6' Style='text-align:right;padding-right:15px;font-weight:bold'> Avg. Rate </td>  ";
                //str += "<td style='width:80px;text-align:right;padding-right:10px;'>" + GBmethod.ConvertToFloat(dtt.Rows[0]["Avg_Rate"].ToString(),2) + " </td>  </tr>";


                //str += "<tr style='background:#bfbbbb'><td Colspan='6' Style='text-align:right;padding-right:15px;font-weight:bold'> Actual Avg. : ((Total Bill Amount / Order Qty) * 100) / (Avg. Rate * Currency Conversion Rate ( " + GBmethod.ConvertToFloat(dtt.Rows[0]["CCurr_Conv"].ToString(),2) + " ))</td>  ";
                //str += "<td style='width:80px;text-align:right;padding-right:10px;'>" + GBmethod.ConvertToFloat(((BillAmount / Convert.ToDouble((((dtt.Rows[0]["Qty"].ToString() == "") ? "1" : (dtt.Rows[0]["Qty"].ToString()))))) * 100 / (Convert.ToDouble((((dtt.Rows[0]["Avg_Rate"].ToString() == "") ? "1" : (dtt.Rows[0]["Avg_Rate"].ToString())))) * Convert.ToDouble((((dtt.Rows[0]["CCurr_Conv"].ToString() == "") ? "1" : (dtt.Rows[0]["CCurr_Conv"].ToString())))))).ToString(), 2) + " </td>  </tr>";

                str += "<tr style='background:#bfbbbb'><td Colspan='6' Style='text-align:right;padding-right:15px;font-weight:bold'> Actual Value : Total Bill Amount / Order Qty </td>  ";
                str += "<td style='width:80px;text-align:right;padding-right:10px;'>" + GBmethod.ConvertToFloat((BillAmount / Convert.ToDouble((((dtt.Rows[0]["Qty"].ToString() == "") ? "1" : (dtt.Rows[0]["Qty"].ToString()))))).ToString(), 2) + " </td>  </tr>";
            }
            else
            {
                str += "<tr  ><td Colspan='7' Style='text-align:left;padding-right:15px;font-weight:bold'> No Records Found. </td>  </tr>";
            }

            str += " </table>";
            Literal1.Text = strHeader + "<br>" + str;
        }
        catch
        {
        }
    }

    public void FillDataForDiscount(string Key_Number, string Department)
    {
        try
        {


            //string strSelect = " sp_SelectOtherDetailForDiscount '" + Key_Number + "'";
            //string strSelect = " Sp_Inv_DiscountDetail '" + Key_Number + "'";

            //dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSelect).Tables[0];
            //DataTable Dt = dtt;

            string strHeader = "";// "<table style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;font-weight:bold'><tr > <td style='text-align:center;Padding-Left:200px;font-size:medium'> " + Department + " DETAIL</td></tr><tr><td>Key Number : " + Key_Number + " </td> </tr></table>";


            //string str = "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ";
            //str += "<tr style='background-color:lightgray;'><td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;width:200px;font-weight: bold;'  > Invoice No.   </td> ";
            //str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width:200px' >Invoice Date </td> ";
            //str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;padding-right:15px' > Type </td> ";
            //str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;padding-right:15px' > Qty </td> ";            
            //str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;padding-right:15px' > Discount </td> ";
            //str += "</tr> ";

            //string Party = "";
            //double BillAmount = 0;
            //decimal Discount = 0;
            //for (int i = 0; i < dtt.Rows.Count; i++)
            //{
            //    if (Math.Round(Convert.ToDecimal(dtt.Rows[i]["Discount"].ToString()), 0) != 0)
            //    {
            //        //str += "<tr><td style='width:80px;'>" + dtt.Rows[i]["Inv_No"].ToString() + "  </td>  ";
            //        //str += "<td style='width:80px;'>" + dtt.Rows[i]["inv_dt"].ToString() + "  </td>  ";
            //        //str += "<td style='width:200px;text-align:right;padding-right:15px' >" + dtt.Rows[i]["Qty"].ToString() + "  </td>  ";
            //        //str += "<td style='width:150px;text-align:right;padding-right:15px' >" + GBmethod.ConvertToFloat(Convert.ToDecimal(dtt.Rows[i]["Discount"]).ToString(), 2) + " </td>    </tr>";
            //        str += "<tr><td style='width:80px;'>" + dtt.Rows[i]["InvNo"].ToString() + "  </td>  ";
            //        str += "<td style='width:80px;'>" + dtt.Rows[i]["invdt"].ToString() + "  </td>  ";
            //        str += "<td style='width:200px;text-align:Left;padding-Left:15px' >" + dtt.Rows[i]["type"].ToString() + "  </td>  ";
            //        str += "<td style='width:200px;text-align:right;padding-right:15px' >" + Math.Round(Convert.ToDecimal(dtt.Rows[i]["Qty"]),0).ToString() + "  </td>  ";

            //        str += "<td style='width:150px;text-align:right;padding-right:15px' >" + GBmethod.ConvertToFloat(Convert.ToDecimal(dtt.Rows[i]["Discount"]).ToString(), 2) + " </td>    </tr>";
            //        BillAmount += Convert.ToDouble(dtt.Rows[i]["Qty"].ToString());
            //        Discount += Convert.ToDecimal(dtt.Rows[i]["Discount"].ToString());
            //    }

            //}

            //if (BillAmount == 0)
            //{
            //    str += "<tr ><td Colspan='4' Style='text-align:left;padding-right:15px;font-weight:bold'> No Records Found.  </td>    </tr>";
            //}
            //else
            //{
            //    str += "<tr style='background:#bfbbbb'><td Colspan='3' Style='text-align:right;padding-right:15px;font-weight:bold'> Total  </td>  ";
            //    str += "<td style='width:80px;text-align:right;padding-right:15px'>" +GBmethod.ConvertToFloat(BillAmount.ToString(),0) + " </td> ";
            //    str += "<td style='width:80px;text-align:right;padding-right:15px'> " + GBmethod.ConvertToFloat(Discount.ToString(), 2) + " </td>  </tr>";
            //}

            //str += " </table>";

            string strSelect = "  sp_SelectOrderSummaryDetail '" + Key_Number + "'";
            DataTable dtAll = new DataTable();
            dtAll = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSelect).Tables[0];

            string str = "";
            DataView dtt = dtAll.DefaultView;
            dtt.RowFilter = " ChallanType = 0 ";
            str = CreateString(dtt.ToTable(), "Shipping Details");

            dtt.RowFilter = " ChallanType = 1 ";
            if (dtt.Count > 0)
            {
                str += "<br/>" + CreateString(dtt.ToTable(), "Other Shipping Details");
            }

            Literal1.Text = strHeader + "<br/>" + str;
        }
        catch
        {
        }
    }

    string CreateString(DataTable dtt, string Head)
    {
        string str = "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif; '> ";
        str += "<tr>";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font: normal 15px;font-weight: bold;text-align:center'  colspan=10>" + Head + "</td>";
        str += "</tr>";
        str += "<tr> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width: 100px;' > Invoice No.  </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width: 150px;' > Challan  No  </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width: 80px;' > Unit </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right' > Rate  </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right' > Conv. Rate  </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right' > Qty  </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Invoice Value(INR)  </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Type  </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Discount Remark  </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > Discount </td> ";
        str += "</tr> ";
        decimal total = 0;
        decimal Invvalue = 0;
        decimal Discount = 0;
        foreach (DataRow row in dtt.Rows)
        {
            str += "<tr> ";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["InvNo"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["Ch_Ord_NO"].ToString() + " <br/> " + row["Ch_ord_dt"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["N_Compcode"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["rate"].ToString() + " " + row["Curr"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["cur_rt"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Qty"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["InvoiceAmt"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["Type"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["Discount_remarks"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Discount"].ToString() + " </td>";
            str += "</tr> ";
            total += Convert.ToDecimal(row["Qty"].ToString());
            Invvalue += Convert.ToDecimal(row["InvoiceAmt"].ToString());
            Discount += Convert.ToDecimal(row["Discount"].ToString() == "" ? "0" : row["Discount"].ToString());
        }

        str += "<tr> ";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='left'>  </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='left'>  </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='left'>  </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='left'>  </td>";
        str += " <td  style='border:1px solid black;font-weight: bold;  padding-right: 5px' align='left'> Total : </td>";
        str += " <td  style='border:1px solid black;font-weight: bold; padding-right: 5px' align='right'>  " + Math.Round(total).ToString() + " </td>";
        str += " <td  style='border:1px solid black;font-weight: bold;  padding-right: 5px' align='right'>  " + Math.Round(Invvalue).ToString() + "  </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='left'>  </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='left'>  </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Math.Round(Discount).ToString() + " </td>";
        str += "</tr> ";

        str += "</table> ";

        return str;
    }

}