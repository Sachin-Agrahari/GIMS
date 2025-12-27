using Microsoft.ApplicationBlocks.Data;
using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Reflection;
using System.IO;


public partial class ShippedOrders_Report_KeyNo_Detail_Default : System.Web.UI.Page
{

    public static Decimal TotalLit = 0;
    public String Key_Number;
    Globle gr = new Globle();

    public static DataTable dtExcel = new DataTable();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //StyleCost_DS DS1 = new StyleCost_DS();
            //DS1.Merge(Dt);
            //ReportViewer1.ProcessingMode = ProcessingMode.Local;
            //ReportViewer1.LocalReport.ReportPath = Server.MapPath("KeyNoDetail_Report.rdlc");

            //ReportDataSource datasource = new ReportDataSource("DS1", Dt);
            //ReportViewer1.LocalReport.DataSources.Clear();
            //ReportViewer1.LocalReport.DataSources.Add(datasource);
            //ReportViewer1.ShowPrintButton = true;

            // Session["KeyNumbers"] = "14-5038";

            // BindReport(Session["KeyNumbers"].ToString());
            if (Request.QueryString["Key_number"] != null)
            {
                string keyNos = Request.QueryString["Key_number"].ToString();
                string str = "Select Item from dbo.split('" + keyNos + "',',') ";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                DtListMulKeys.DataSource = dt;
                DtListMulKeys.DataBind();
                //   Key_Number = Request.QueryString["Key_number"].ToString();

                keyNos = dt.Rows[0]["Item"].ToString();
                Getvalue(keyNos);
                BindReport(keyNos);
            }

        }
    }

    protected void Page_Init(Object sender, EventArgs e)
    {
        //Session["KeyNumbers"] = "14-3169";
        HiddenField1.Value = Request.QueryString["Key_number"].ToString();
        // HiddenField1.Value = Session["KeyNumbers"].ToString();
        //  BindReportNew();
    }

    void BindReport(string key_Number)
    {
        User_FabricSummary.BindGrid(key_Number);
        User_AccSummary.BindGrid(key_Number, "A");
        //ProductionDetail_IEUC.FillData(key_Number, "CUTTING");
        //if (((HiddenField)ProductionDetail_IEUC.FindControl("HdataChk")).Value == "0")
        //    DCutting.Visible = false;

        //ProductionDetail_IEUC0.FillData(key_Number, "SEWING");
        //if (((HiddenField)ProductionDetail_IEUC0.FindControl("HdataChk")).Value == "0")
        //    DSewing.Visible = false;

        //ProductionDetail_IEUC1.FillData(key_Number, "FINISHING");
        //if (((HiddenField)ProductionDetail_IEUC1.FindControl("HdataChk")).Value == "0")
        //    DFinish.Visible = false;

        //ProductionDetail_IEUC2.FillData(key_Number, "WASHING");
        //if (((HiddenField)ProductionDetail_IEUC2.FindControl("HdataChk")).Value == "0")
        //    DFinish.Visible = false;


        //ProductionDetail_IEUC3.FillData(key_Number, "PACKING");
        //if (((HiddenField)ProductionDetail_IEUC3.FindControl("HdataChk")).Value == "0")

        //    DFinish.Visible = false;
        BindReportNew();


        JobWork.BindGrid(key_Number, "Palla Job Work (J)");
        if (((HiddenField)JobWork.FindControl("HdataChk")).Value == "0")
            DPalla.Visible = false;

        FillData(key_Number, "TESTING CHARGES");

        try
        {

            decimal net = (((Convert.ToDecimal(lbl_PreCost.Text) - Convert.ToDecimal(LblTotal.Text)) * 100) / Convert.ToDecimal(lbl_PreCost.Text));

            lbl_Cost.Text = lbl_Cost.Text + " - " + LblTotal.Text + " = <span style='color:" + (net < 0 ? "Red' >" : "Green' >") + (Convert.ToDecimal(lbl_PreCost.Text) - Convert.ToDecimal(LblTotal.Text)).ToString() + " (" + Math.Round(Math.Abs(net), 0) + ") </span> ";

            dtExcel.Rows[10]["Col1"] = dtExcel.Rows[10]["Col1"] + " - " + Convert.ToDecimal(LblTotal.Text).ToString() + " (" + gr.ConvertToFloat(Math.Abs(net).ToString(), 0) + ") ";
            dtExcel.Rows[10]["Col2"] = "";
            dtExcel.Rows[10]["Col3"] = "";
        }
        catch { }

    }

    public void Getvalue(string Key_Number)
    {
        string str = "Sp_ORderDetail '" + Key_Number + "'";
        SqlDataReader z;
        z = SqlHelper.ExecuteReader(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

        if (z.Read())
        {
            dtExcel = new DataTable();
            dtExcel.NewRow();

            dtExcel.Columns.Add("Col1");
            dtExcel.Columns.Add("Col2");
            dtExcel.Columns.Add("Col3");

            dtExcel.Rows.Add();
            dtExcel.Rows[0]["Col1"] = "";
            dtExcel.Rows[0]["Col2"] = z["SMerchant"].ToString() + "/" + z["PMerchant"].ToString();
            dtExcel.Rows[0]["Col3"] = "";

            dtExcel.Rows.Add();
            dtExcel.Rows[1]["Col1"] = "Buyer Name";
            dtExcel.Rows[1]["Col2"] = z["BuyerAlias"].ToString();
            dtExcel.Rows[1]["Col3"] = "";


            dtExcel.Rows.Add();
            dtExcel.Rows[2]["Col1"] = "Brand";
            dtExcel.Rows[2]["Col2"] = z["Brand"].ToString();
            dtExcel.Rows[2]["Col3"] = "";

            dtExcel.Rows.Add();
            dtExcel.Rows[3]["Col1"] = "StyleNo";
            dtExcel.Rows[3]["Col2"] = z["StyleNo"].ToString();
            dtExcel.Rows[3]["Col3"] = "";

            dtExcel.Rows.Add();
            dtExcel.Rows[4]["Col1"] = "Key Number";
            dtExcel.Rows[4]["Col2"] = z["Key_Number"].ToString();
            dtExcel.Rows[4]["Col3"] = "";

            dtExcel.Rows.Add();
            dtExcel.Rows[5]["Col1"] = "Description";
            dtExcel.Rows[5]["Col2"] = z["long_description"].ToString();
            dtExcel.Rows[5]["Col3"] = "";

            dtExcel.Rows.Add();
            dtExcel.Rows[6]["Col1"] = "Order Qty";
            dtExcel.Rows[6]["Col2"] = z["Quantity"].ToString() + "   Cut Qty :   " + z["Cut_Qty"].ToString();
            dtExcel.Rows[6]["Col3"] = "";

            dtExcel.Rows.Add();
            dtExcel.Rows[7]["Col1"] = "Shipped Qty";
            dtExcel.Rows[7]["Col2"] = z["Shipped_Quantity"].ToString() + "   " + z["ShippedStatus"].ToString();
            dtExcel.Rows[7]["Col3"] = "";

            dtExcel.Rows.Add();
            dtExcel.Rows[8]["Col1"] = "Delivery";
            dtExcel.Rows[8]["Col2"] = z["DDate"].ToString();
            dtExcel.Rows[8]["Col3"] = "";

            dtExcel.Rows.Add();
            dtExcel.Rows[9]["Col1"] = z["CompCode"].ToString() + "/" + z["pREMISES"].ToString();
            dtExcel.Rows[9]["Col2"] = "";
            dtExcel.Rows[9]["Col3"] = "";

            dtExcel.Rows.Add();
            dtExcel.Rows[10]["Col1"] = z["Cost"].ToString();
            dtExcel.Rows[10]["Col2"] = "";
            dtExcel.Rows[10]["Col3"] = "";


            dtExcel.Rows.Add();
            dtExcel.Rows[11]["Col1"] = "Left Over Fabric";
            dtExcel.Rows[11]["Col2"] = z["leftOver"].ToString();
            dtExcel.Rows[11]["Col3"] = "";

            dtExcel.Rows.Add();
            dtExcel.Rows[12]["Col1"] = "";
            dtExcel.Rows[12]["Col2"] = "";
            dtExcel.Rows[12]["Col3"] = "";

            dtExcel.Rows.Add();
            dtExcel.Rows[13]["Col1"] = "";
            dtExcel.Rows[13]["Col2"] = "";
            dtExcel.Rows[13]["Col3"] = "";

            dtExcel.Rows.Add();
            dtExcel.Rows[14]["Col1"] = "Fabric";
            dtExcel.Rows[14]["Col2"] = z["FabricActual"].ToString();
            dtExcel.Rows[14]["Col3"] = "";

            dtExcel.Rows.Add();
            dtExcel.Rows[15]["Col1"] = "Accessory";
            dtExcel.Rows[15]["Col2"] = z["AccessoryActual"].ToString();
            dtExcel.Rows[15]["Col3"] = "";


            lbl_Mearch.Text = z["SMerchant"].ToString();
            lbl_PMearch.Text = z["PMerchant"].ToString();
            lbl_Buyer.Text = z["BuyerAlias"].ToString();
            lbl_Brand.Text = z["Brand"].ToString();
            lbl_Style.Text = z["StyleNo"].ToString();
            lbl_KeyNO.Text = z["Key_Number"].ToString();
            lbl_Desc.Text = z["long_description"].ToString();
            lbl_OrdQty.Text = z["Quantity"].ToString() + (z["Cancelled_Qty"].ToString() == "0" ? "" : "    (Cancelled : " + z["Cancelled_Qty"].ToString() + ")") + "&nbsp;&nbsp; Cut Qty : &nbsp;" + z["Cut_Qty"].ToString();

            lbl_ShipQty.Text = z["Shipped_Quantity"].ToString() + " &nbsp;&nbsp;&nbsp;" + z["ShippedStatus"].ToString();
            lbl_Del.Text = z["DDate"].ToString();
            lbl_ShipDt.Text = z["Final_Ship_Date"].ToString();
            lbl_CompCodeP_CompCode.Text = z["CompCode"].ToString() + "/" + z["pREMISES"].ToString();
            lbl_PreCost.Text = z["PreCost"].ToString();
            lbl_Cost.Text = z["Cost"].ToString();// +" - " + LblTotal.Text + "=" + (Convert.ToDecimal(z["PreCost"].ToString()) - Convert.ToDecimal(LblTotal.Text)).ToString();

            if (z["leftOver"].ToString() != "0" && z["leftOver"].ToString() != "")
            {
                lbl_LeftOver.Text = "In Store : " + z["leftOver"].ToString();
            }

            if (z["ReusableFab"].ToString() != "0" && z["ReusableFab"].ToString() != "")
            {
                lbl_Reusablefab.Text = "Reusable : " + z["ReusableFab"].ToString();
            }

            if (z["DeadStockFabAmt"].ToString() != "0" && z["DeadStockFabAmt"].ToString() != "")
            {
                lbl_DeadFab.Text = " Dead Stock :" + z["DeadStockFabAmt"].ToString();
            }

            if (z["leftOverAcc"].ToString() != "0" && z["leftOverAcc"].ToString() != "")
            {
                lbl_LeftOverAcc.Text = "In Store : " + z["leftOverAcc"].ToString();
            }
            if (z["ReusableAcc"].ToString() != "0" && z["ReusableAcc"].ToString() != "")
            {
                lbl_ReusableAcc.Text = "Reusable : " + z["ReusableAcc"].ToString();
            }
            if (z["DeadStockAccAmt"].ToString() != "0" && z["DeadStockAccAmt"].ToString() != "")
            {
                lbl_DeadAcc.Text = " Dead Stock :" + z["DeadStockAccAmt"].ToString();
            }
            LblActCost.Text = z["ActCOST"].ToString();
            lbl_Fabric.Text = z["FabricActual"].ToString();
            lbl_Accessory.Text = z["AccessoryActual"].ToString();

            LblDiscountVal.Text = z["Discount"].ToString();
            if (float.Parse(LblDiscountVal.Text) > 0)
            {
                LblHeadDiscount.Visible = true;
                LblDiscountVal.Visible = true;
                TdDiscountHead.Visible = true;
                TdDiscountVal.Visible = true;
            }
            LblTotal.Text = (Convert.ToDecimal(LblTotal.Text) + Convert.ToDecimal(z["FabricActual"].ToString()) + Convert.ToDecimal(z["AccessoryActual"].ToString())).ToString();// + Convert.ToDecimal(z["Discount"].ToString()
            Tr_remark.Visible = false;

            if (z["Remarks"].ToString() != "")
            {
                Tr_remark.Visible = true;
                lbl_Remark.Text = z["Remarks"].ToString();
            }

            if (z["SpecsheetID"].ToString() != null && z["SpecsheetID"].ToString() != "")
            {
                lbl_Img.Text = " <img id='ImgSktech' src='http://192.168.41.4:89/ImageGenerator/getBOMimgBoth.aspx?id=" + z["SpecsheetID"].ToString() + "' width='140' height='140' /> ";

               // img_Sketch.ImageUrl = "http://192.168.41.4:89/ImageGenerator/getBOMimgBoth.aspx?id=" + z["SpecsheetID"].ToString() + "";
            }
            else
            {
                lbl_Img.Text = " <img id='ImgSktech' src'http://192.168.41.4:89/images/NoImageAvailable.jpg' width='140' height='140' /> ";
               // img_Sketch.ImageUrl = "/images/NoImageAvailable.jpg";
            }


        }
    }

    public void FillData(string Key_Number, string Department)
    {
        try
        {
            DataTable dtt = new DataTable();
            string strSelect = " Select R.Grn_no, Convert(varchar,R.Grn_dt,106) Grn_dt, Ve.Name As Vendor,Convert(varchar,R.Invoice_dt,106) Invoice_dt, R.Invoice_No,cast(round(R.Bill_Amount,2) as numeric(10,2)) Bill_Amount,Bo.Name As Buyer, St.StyleNo, R.CompCode,  ";
            strSelect += "  R.Exp_Inv_No,Convert(varchar,R.Exp_Inv_Date,106)  Exp_Inv_Date,  isnull(B.bill_type,'')  + '-' + isnull(BI.Bill_type_Items,'')  bill_type,  R.Key_number ";
            strSelect += "      , (Select isnull(Qty,0) from OrderCalcQty where KEY_NUMBER='" + Key_Number + "') as Qty  ";
            strSelect += "  , (Select isnull(Avg_Rate,0) from OrderCalcQty where KEY_NUMBER='" + Key_Number + "') as Avg_Rate ";
            strSelect += " , (Select isnull(CCurr_Conv,0) from OrderCalcQty where KEY_NUMBER='" + Key_Number + "') as CCurr_Conv  From Receive_Bill R Left Join Pty_Mt Ve On R.Vendor = Ve.ID ";
            strSelect += "  Left Join Pty_Mt Bo On R.Buyer = Bo.ID Left Join Style St On R.Style = St.ID ";
            strSelect += "  Left Join Bill_type      B   On R.Bill_Type = B.ID  ";
            strSelect += "  Left Join Bill_Type_Items BI  On R.Bill_Type_Items = BI.ID ";
            strSelect += "  where R.Key_Number = '" + Key_Number + "' and B.bill_type= '" + Department + "' ORder BY Vendor";

            dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, strSelect).Tables[0];

            if (dtt.Rows.Count == 0)
                DTesting.Visible = false;

            //DataTable Dt = dtt;

            string strHeader = "<table style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;font-weight:bold'><tr > <td style='text-align:Left;font-size:medium'> " + Department + " DETAIL</td></tr></table>";

            string str = "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; '> ";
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
                    str += "<td style='width:80px;text-align:right;padding-right:10px;'>" + dtt.Rows[i]["Bill_Amount"].ToString() + " </td>  </tr>";
                    BillAmount += Convert.ToDouble(dtt.Rows[i]["Bill_Amount"].ToString());

                }

                str += "<tr style='background:#bfbbbb'><td Colspan='6' Style='text-align:right;padding-right:15px;font-weight:bold'> Total Bill Amount </td>  ";
                str += "<td style='width:80px;text-align:right;padding-right:10px'>" + BillAmount + " </td>  </tr>";

                str += "<tr style='background:#bfbbbb'><td Colspan='6' Style='text-align:right;padding-right:15px;font-weight:bold'> Shipped Qty </td>  ";
                str += "<td style='width:80px;text-align:right;padding-right:10px;'>" + dtt.Rows[0]["Qty"].ToString() + " </td>  </tr>";

                //str += "<tr style='background:#bfbbbb'><td Colspan='6' Style='text-align:right;padding-right:15px;font-weight:bold'> Avg. Rate </td>  ";
                //str += "<td style='width:80px;text-align:right;padding-right:10px;'>" + dtt.Rows[0]["Avg_Rate"].ToString() + " </td>  </tr>";


                //str += "<tr style='background:#bfbbbb'><td Colspan='6' Style='text-align:right;padding-right:15px;font-weight:bold'> Actual Avg. : ((Total Bill Amount / Shipped Qty) * 100) / (Avg. Rate * Currency Conversion Rate ( " + dtt.Rows[0]["CCurr_Conv"].ToString() + " ))</td>  ";
                //str += "<td style='width:80px;text-align:right;padding-right:10px;'>" + Math.Round(((BillAmount / Convert.ToDouble((((dtt.Rows[0]["Qty"].ToString() == "") ? "1" : (dtt.Rows[0]["Qty"].ToString()))))) * 100 / (Convert.ToDouble((((dtt.Rows[0]["Avg_Rate"].ToString() == "") ? "1" : (dtt.Rows[0]["Avg_Rate"].ToString())))) * Convert.ToDouble((((dtt.Rows[0]["CCurr_Conv"].ToString() == "") ? "1" : (dtt.Rows[0]["CCurr_Conv"].ToString())))))), 1).ToString() + " </td>  </tr>";

                str += "<tr style='background:#bfbbbb'><td Colspan='6' Style='text-align:right;padding-right:15px;font-weight:bold'> Actual Value : Total Bill Amount / Shipped Qty </td>  ";
                str += "<td style='width:80px;text-align:right;padding-right:10px;'>" + Math.Round((BillAmount / Convert.ToDouble((((dtt.Rows[0]["Qty"].ToString() == "") ? "1" : (dtt.Rows[0]["Qty"].ToString()))))), 1).ToString() + " </td>  </tr>";
            }
            else
            {
                str += "<tr  ><td Colspan='7' Style='text-align:left;padding-right:15px;font-weight:bold'> No Records Found. </td>  </tr>";
            }

            str += " </table>";
            Literal1.Text = strHeader + "<br>" + str;

            //  string str;
            str = "select fabAcc,round(ActRate,2) ActRate from Ol_ProdutionData Where Key_Number='" + Key_Number + "'  and ActRate <> 0 order by 1";
            //   str = "select top 100 fabAcc,ceiling(ActRate) ActRate from Ol_ProdutionData  order by 1";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            string strTable = "";
            strTable += " <table width='100%' height='210px' border='1' style='font: normal 11px Times New Roman, Times, serif;border-top:none;border-Left:none;border-right:none;border-bottom:none'>";

            TotalLit = Convert.ToDecimal(dt.Compute("sum(ActRate)", "").ToString());

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                //if (Convert.ToInt32(gr.ConvertToFloat(dt.Rows[i]["ActRate"].ToString(), 0)) > 0)
                //{
                strTable += " <tr>";
                strTable += " <td align='left' valign='center' width='175px' height=20px style='border-Left:none;font-size: small;'>" + dt.Rows[i]["fabAcc"].ToString() + "</td>";
                strTable += " <td align='right' valign='center' width='70px' style='border-right:none;font-weight:bold;font-size: small;'>" + gr.ConvertToFloat(dt.Rows[i]["ActRate"].ToString(), 0) + "</td>";
                dtExcel.Rows.Add();
                dtExcel.Rows[16 + i]["Col1"] = dt.Rows[i]["fabAcc"].ToString();
                dtExcel.Rows[16 + i]["Col2"] = gr.ConvertToFloat(dt.Rows[i]["ActRate"].ToString(), 0);
                //dtExcel.Rows[11 + i]["Col3"] = "";

                if (i == 0)
                {
                    strTable += " <td align='right' valign='center' width='110px' style='border-right:none;font-weight:bold;font-size: small;' rowspan=" + dt.Rows.Count.ToString() + ">" + gr.ConvertToFloat(TotalLit.ToString(), 0) + "</td>";
                    dtExcel.Rows[16 + i]["Col3"] = gr.ConvertToFloat(TotalLit.ToString(), 0);
                }
                strTable += " </tr>";
                // }
                // TotalLit = TotalLit + Convert.ToDecimal(dt.Rows[i]["ActRate"].ToString());
            }

            str = "select Bill_Type,round(ActValue,2) ActRate from OL_OtherActual  Where Key_Number='" + Key_Number + "' and Actvalue <> 0 and Bill_Type <> 'DISCOUNT'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            decimal Totalother = Convert.ToDecimal(dt.Compute("sum(ActRate)", "").ToString());

            int maxrow = dtExcel.Rows.Count;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                //if (Convert.ToInt32(gr.ConvertToFloat(dt.Rows[i]["ActRate"].ToString(), 0)) > 0)
                // {
                strTable += " <tr>";
                strTable += " <td align='left' valign='center' width='175px' height=20px style='border-Left:none;font-size: small;'>" + dt.Rows[i]["Bill_Type"].ToString() + "</td>";
                strTable += " <td align='right' valign='center' width='70px' style='border-right:none;font-weight:bold;font-size: small;'>" + gr.ConvertToFloat(dt.Rows[i]["ActRate"].ToString(), 0) + "</td>";

                dtExcel.Rows.Add();
                dtExcel.Rows[maxrow + i]["Col1"] = dt.Rows[i]["Bill_Type"].ToString();
                dtExcel.Rows[maxrow + i]["Col2"] = gr.ConvertToFloat(dt.Rows[i]["ActRate"].ToString(), 0);
                //dtExcel.Rows[11 + i]["Col3"] = "";

                if (i == 0)
                {
                    strTable += " <td align='right' valign='center' width='110px' style='border-right:none;font-weight:bold;font-size: small;' rowspan=" + dt.Rows.Count.ToString() + ">" + gr.ConvertToFloat(Totalother.ToString(), 0) + "</td>";
                    dtExcel.Rows[maxrow + i]["Col3"] = gr.ConvertToFloat(Totalother.ToString(), 0);
                }

                strTable += " </tr>";
                // }
            }

            int maxrow2 = dtExcel.Rows.Count;
            dtExcel.Rows.Add();
            dtExcel.Rows[maxrow2]["Col1"] = "Total";
            dtExcel.Rows[maxrow2]["Col2"] = gr.ConvertToFloat((Convert.ToDecimal(LblTotal.Text) + TotalLit + Totalother).ToString(), 0);
            dtExcel.Rows[maxrow2]["Col3"] = "";

            LblTotal.Text = gr.ConvertToFloat((Convert.ToDecimal(LblTotal.Text) + TotalLit + Totalother).ToString(), 0);
            strTable += " </table>";
            Literal2.Text = strTable;

            ViewState["Dtexcel"] = dtExcel;
            //Literal1.Text =  "<br>" + str;
        }
        catch
        {
        }
    }

    public void BindReportNew()
    {
        string str = string.Empty;
        string key_Number = Request.QueryString["Key_number"].ToString();
        int count = 0;

        //  str = "select distinct(FabAcc) from Ol_ProdutionData where Key_Number='" + key_Number + "' and ActRate <> 0  order by 1";

        str = "OL_SPBindProductionData '" + key_Number + "'";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            count = i;

            Label lblTitle = new Label();

            if ((dt.Rows.Count - 1) == i)
            {

                ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br style='page-break-before: initial;'/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));

                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));

                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));

                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));
                //ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br/>"));

            }
            else
            {
                ProdPlaceHolder_UC.Controls.Add(new LiteralControl("<br class='PageBreakAfter'/>"));
            }

            lblTitle.Text = "<H2>" + dt.Rows[i]["FabAcc"].ToString() + "</H2>";



            ProdPlaceHolder_UC.Controls.Add(lblTitle);

            if (lblTitle.Text.Contains("(J)"))
            {
                var ProdDetControl = LoadControl("~/Production/Report/JobWork/JobWork.ascx");
                ProdPlaceHolder_UC.Controls.Add(ProdDetControl);
                Type T1 = ProdDetControl.GetType();
                MethodInfo mymethod1 = T1.GetMethod("BindGrid");
                mymethod1.Invoke(ProdDetControl, new object[] { key_Number, dt.Rows[i]["FabAcc"].ToString() });
                ProdDetControl.EnableViewState = false;
                ProdDetControl.ID = (ProdPlaceHolder_UC.Controls.Count - 1).ToString();
            }

            else
            {

                var ProdDetControl = LoadControl("~/Production/Report/ProductionDetails_IE/ProductionDetail_IEUC.ascx");
                ProdPlaceHolder_UC.Controls.Add(ProdDetControl);
                Type T1 = ProdDetControl.GetType();
                MethodInfo mymethod1 = T1.GetMethod("FillData");
                mymethod1.Invoke(ProdDetControl, new object[] { key_Number, dt.Rows[i]["FabAcc"].ToString() });
                ProdDetControl.EnableViewState = false;
                ProdDetControl.ID = (ProdPlaceHolder_UC.Controls.Count - 1).ToString();
            }
        }
    }

    protected void ImgBtnExcel_Click(object sender, ImageClickEventArgs e)
    {
        ExporttoExcel((DataTable)ViewState["Dtexcel"]);
    }

    private void ExporttoExcel(DataTable table)
    {
        GridView GridView1 = new GridView();
        GridView1.AllowPaging = false;

        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.ClearContent();
        HttpContext.Current.Response.ClearHeaders();
        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        //  HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment;filename=Reports.xls");
        HttpContext.Current.Response.AddHeader("content-disposition",
           "attachment;filename=OCRReport(Key_Number=" + Request.QueryString["Key_number"].ToString() + ").xls");


        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");
        //sets font
        HttpContext.Current.Response.Write("<font style='font-size:15.0pt; font-family:Calibri;'>");
        HttpContext.Current.Response.Write("<BR><BR><BR>");
        //sets the table border, cell spacing, border color, font of the text, background, foreground, font height
        HttpContext.Current.Response.Write("<Table border='1' bgColor='#ffffff' " +
          "borderColor='#000000' cellSpacing='0' cellPadding='0' " +
          "style='font-size:15.0pt; font-family:Calibri; background:white;'> ");
        //am getting my grid's column headers
        int columnscount = GridView1.Columns.Count;

        //for (int j = 0; j < columnscount; j++)
        //{      //write in new column
        //    HttpContext.Current.Response.Write("<Td>");
        //    //Get column headers  and make it as bold in excel columns
        //    HttpContext.Current.Response.Write("<B>");
        //    HttpContext.Current.Response.Write(GridView1.Columns[j].HeaderText.ToString());
        //    HttpContext.Current.Response.Write("</B>");
        //    HttpContext.Current.Response.Write("</Td>");
        //}
        //HttpContext.Current.Response.Write("</TR>");

        HttpContext.Current.Response.Write("<TR>");
        HttpContext.Current.Response.Write("<Td colspan=3 align='center' style='font-size:20.0pt;'>");
        HttpContext.Current.Response.Write("<strong>");
        HttpContext.Current.Response.Write("Style Costing");
        HttpContext.Current.Response.Write("</strong>");
        HttpContext.Current.Response.Write("</Td>");
        HttpContext.Current.Response.Write("</TR>");
        //HttpContext.Current.Response.Write("<TR>");
        //HttpContext.Current.Response.Write("<Td colspan=3>");
        //HttpContext.Current.Response.Write("</Td>");
        //HttpContext.Current.Response.Write("<TR>");
        foreach (DataRow row in table.Rows)
        {//write in new row
            HttpContext.Current.Response.Write("<TR>");
            for (int i = 0; i < table.Columns.Count; i++)
            {
                if (row.ItemArray[0].ToString().Contains("$"))
                {
                    HttpContext.Current.Response.Write("<Td colspan=3 align='Center'>");
                    HttpContext.Current.Response.Write("");
                    HttpContext.Current.Response.Write(row[i].ToString());
                    HttpContext.Current.Response.Write("");
                    HttpContext.Current.Response.Write("</Td>");
                    break;
                }
                if (i == 0)
                {
                    HttpContext.Current.Response.Write("<Td>");
                    HttpContext.Current.Response.Write("");
                    HttpContext.Current.Response.Write(row[i].ToString());
                    HttpContext.Current.Response.Write("");
                    HttpContext.Current.Response.Write("</Td>");
                }
                else
                {
                    HttpContext.Current.Response.Write("<Td>");
                    HttpContext.Current.Response.Write(row[i].ToString());
                    HttpContext.Current.Response.Write("</Td>");
                }

            }

            HttpContext.Current.Response.Write("</TR>");
        }
        HttpContext.Current.Response.Write("</Table>");
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();
    }
    protected void BtnKeys_Click(object sender, EventArgs e)
    {
        LinkButton BtnKeys = (LinkButton)sender;
        LblTotal.Text = "0";
        Getvalue(BtnKeys.Text);
        BindReport(BtnKeys.Text);
    }
    protected void DtListMulKeys_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}
