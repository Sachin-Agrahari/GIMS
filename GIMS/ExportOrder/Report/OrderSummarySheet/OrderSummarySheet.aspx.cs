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

public partial class ExportOrder_Report_OrderSummarySheet : System.Web.UI.Page
{
    CommanClass obj = new CommanClass();
    protected void Page_Load(object sender, EventArgs e)
    {
        // GeneratePIN();
        if (!Page.IsPostBack == true)
        {
            if (Session["Key_Number"] != null)
                BindOrderSummaryStatus(Session["Key_Number"].ToString());
            else if (Request.QueryString["Key_Number"] != null)
                BindOrderSummaryStatus(Request.QueryString["Key_Number"].ToString());
            //BindOrderSummaryStatus("15-8071");
        }
    }

    public void BindOrderSummaryStatus(string Key_Number)
    {
        try
        {
            //SqlParameter[] paramsToStore = new SqlParameter[1];
            //paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
            //paramsToStore[0].Value = Key_Number;

            string sql = "sp_SelectOrderSummarySheet '" + Key_Number + "','','','','','','',''," + (rdExFactory.Checked ? '1' : '0');
            if (Request.QueryString["StyleNO"] != null)
            {
                sql = "sp_SelectOrderSummarySheet '" + Key_Number + "','" + Request.QueryString["StyleNO"].ToString() + "','"
                    + Request.QueryString["Garment"].ToString() + "','" + Request.QueryString["Currency"].ToString() + "','"
                    + Request.QueryString["Rate"].ToString() + "','" + Request.QueryString["Exfact"].ToString() + "','"
                    + Request.QueryString["Delivery"].ToString() + "','" + Request.QueryString["Mode"].ToString() + "'," + (rdExFactory.Checked ? '1' : '0');

            }

            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, sql);

            string str = "", str_Upper = "", str_Lower = "";

            #region Upper Table
            str_Upper += "<table width='100%'>";
            str_Upper += "<tr>";
            str_Upper += "<td colspan='8' align='center'  style='  font-weight: bold; font-size: 22px; font-family: Arial'>" + ds.Tables[0].Rows[0]["CompName"].ToString() + "</td>";
            str_Upper += "</tr>";
            str_Upper += "<tr >";
            str_Upper += "<td colspan='8' align='center' style=' font-weight: bold; font-size: 16px; font-family: Arial'>" + ds.Tables[0].Rows[0]["CompCode"].ToString() + "</td>";
            str_Upper += "</tr>";
            str_Upper += "<tr >";
            str_Upper += "<td colspan='8' align='left' style='text-decoration: underline; font-weight: bold; font-size: 14px; font-family: Arial'>Order Summary Sheet</td>";
            str_Upper += "</tr>";

            str_Upper += "<tr>";
            str_Upper += "<td class='ts_Class'>Buyer</td><td class='ts_Class2'>:&nbsp; " + ds.Tables[0].Rows[0]["Buyer"].ToString() + "</td>";
            str_Upper += "<td class='ts_Class'>Merchandiser</td><td class='ts_Class2'>:&nbsp;" + ds.Tables[0].Rows[0]["MERCHANDISER"].ToString() + "</td>";
            str_Upper += "<td class='ts_Class'>Permises</td><td class='ts_Class2'>:&nbsp;" + ds.Tables[0].Rows[0]["PREMISES"].ToString() + "</td>";
            if (ds.Tables[0].Rows[0]["StyleImage"].ToString() == "0")
                str_Upper += "<td class='ts_Class' Rowspan='5'> <img src='/images/No_Image_Available.png' style='width:120px;' /> </td>";
            else
                str_Upper += "<td class='ts_Class' Rowspan='5'> <img src='/ImageGenerator/getBOMimgBoth.aspx?id=" + ds.Tables[0].Rows[0]["StyleImage"].ToString() + "' style='width:130px;height:130px' /> </td>";
            str_Upper += "</tr>";

            str_Upper += "<tr>";
            str_Upper += "<td class='ts_Class'>Brand</td><td class='ts_Class2'>:&nbsp; " + ds.Tables[0].Rows[0]["brand"].ToString() + "</td>";
            str_Upper += "<td class='ts_Class'>Prod Merchandiser</td><td class='ts_Class2'>:&nbsp;" + ds.Tables[0].Rows[0]["prodMerchandiser"].ToString() + "</td>";

            str_Upper += "<td class='ts_Class'>Order Qty</td><td class='ts_Class2'>:&nbsp;" + ds.Tables[0].Rows[0]["OrderQty"].ToString() + "</td>";
            str_Upper += "</tr>";

            str_Upper += "<tr>";
            str_Upper += "<td class='ts_Class'>Style No.</td><td class='ts_Class2'> " + obj.ReplaceStyleText(":&nbsp;" + ds.Tables[0].Rows[0]["MainStyle"].ToString(), ds.Tables[0].Rows[0]["MainStyle"].ToString(), Key_Number) + "</td>";
            str_Upper += "<td class='ts_Class'>Season</td><td class='ts_Class2'>:&nbsp;" + ds.Tables[0].Rows[0]["season"].ToString() + "</td>";

            str_Upper += "<td class='ts_Class'>Price</td><td class='ts_Class2'>:&nbsp;" + ds.Tables[0].Rows[0]["Price"].ToString() + "</td>";
            str_Upper += "</tr>";

            str_Upper += "<tr>";
            str_Upper += "<td class='ts_Class'> Key Number</td><td class='ts_Class2'>:&nbsp;" + Key_Number + "</td>";
            str_Upper += "<td class='ts_Class'>Type/Segment</td><td class='ts_Class2'>:&nbsp;" + ds.Tables[0].Rows[0]["Type"].ToString() + " / " + ds.Tables[0].Rows[0]["SEGMENTS"].ToString() + "</td>";

            str_Upper += "<td class='ts_Class'>Total Value</td><td colspan='3' class='ts_Class2'>:&nbsp;" + ds.Tables[0].Rows[0]["TotalValue"].ToString() + "</td>";

            str_Upper += "</tr>";

            str_Upper += "<tr>";
            str_Upper += "<td class='ts_Class'>Order Date</td><td class='ts_Class2'>: &nbsp;" + ds.Tables[0].Rows[0]["ORDER_DATE"].ToString() + "</td>";

            str_Upper += "<td class='ts_Class'>Description</td><td class='ts_Class2'>:&nbsp;" + ds.Tables[0].Rows[0]["AllDesc"].ToString() + "</td>";
            str_Upper += "<td class='ts_Class'>Mode</td><td class='ts_Class2'>:&nbsp;" + ds.Tables[0].Rows[0]["Mode2"].ToString() + "</td>";

            str_Upper += "</tr>";

            str_Upper += "</table>";
            str_Upper += "<br>";
            #endregion
            DataTable dt = new DataTable();
            string Style = "", PoNumber = "";
            decimal S1 = 0, S2 = 0, S3 = 0, S4 = 0, S5 = 0, S6 = 0, S7 = 0, S8 = 0, S9 = 0, S10 = 0, S11 = 0, S12 = 0, S13 = 0, S14 = 0, S15 = 0, Total = 0, ShippTotal = 0;
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                {

                    #region Total Row Creation
                    if ((PoNumber != ds.Tables[0].Rows[j]["PONUMBER"].ToString() || Style != ds.Tables[0].Rows[j]["STYLENO"].ToString()) && j != 0 && rdPO.Checked)
                    {
                        S1 = S1 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S1)", " isnull(PONUMBER,'') ='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
                        S2 = S2 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S2)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
                        S3 = S3 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S3)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
                        S4 = S4 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S4)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
                        S5 = S5 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S5)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
                        S6 = S6 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S6)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
                        S7 = S7 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S7)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
                        S8 = S8 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S8)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
                        S9 = S9 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S9)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
                        S10 = S10 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S10)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
                        S11 = S11 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S11)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
                        S12 = S12 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S12)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
                        S13 = S13 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S13)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
                        S14 = S14 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S14)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
                        S15 = S15 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S15)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
                        Total = Total + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(Total)", "isnull(PONUMBER,'')='" + PoNumber + "'  and STYLENO = '" + Style + "' ")));
                        ShippTotal = ShippTotal + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(Shipped_Quantity)", "isnull(PONUMBER,'')='" + PoNumber + "'  and STYLENO = '" + Style + "' ")));

                        str += "<tr  style='  border-top: solid 2px #000000' >";
                        str += "<td align='right' valign='top' Colspan='13' style='font-weight:bold;'>  Total For PO No.(" + PoNumber + ") </td>";
                        if (dt.Rows[0][2].ToString() != "")
                            str += "<td align='right' valign='top'>" + ((S1.ToString() == "0") ? "" : S1.ToString()) + " </td>";
                        if (dt.Rows[0][3].ToString() != "")
                            str += "<td align='right' valign='top'>" + ((S2.ToString() == "0") ? "" : S2.ToString()) + " </td>";
                        if (dt.Rows[0][4].ToString() != "")
                            str += "<td align='right' valign='top'>" + ((S3.ToString() == "0") ? "" : S3.ToString()) + " </td>";
                        if (dt.Rows[0][5].ToString() != "")
                            str += "<td align='right' valign='top'>" + ((S4.ToString() == "0") ? "" : S4.ToString()) + " </td>";
                        if (dt.Rows[0][6].ToString() != "")
                            str += "<td align='right' valign='top'>" + ((S5.ToString() == "0") ? "" : S5.ToString()) + " </td>";
                        if (dt.Rows[0][7].ToString() != "")
                            str += "<td align='right' valign='top'>" + ((S6.ToString() == "0") ? "" : S6.ToString()) + " </td>";
                        if (dt.Rows[0][8].ToString() != "")
                            str += "<td align='right' valign='top'>" + ((S7.ToString() == "0") ? "" : S7.ToString()) + " </td>";
                        if (dt.Rows[0][9].ToString() != "")
                            str += "<td align='right' valign='top'>" + ((S8.ToString() == "0") ? "" : S8.ToString()) + " </td>";
                        if (dt.Rows[0][10].ToString() != "")
                            str += "<td align='right' valign='top'>" + ((S9.ToString() == "0") ? "" : S9.ToString()) + " </td>";
                        if (dt.Rows[0][11].ToString() != "")
                            str += "<td align='right' valign='top'>" + ((S10.ToString() == "0") ? "" : S10.ToString()) + " </td>";
                        if (dt.Rows[0][12].ToString() != "")
                            str += "<td align='right' valign='top'>" + ((S11.ToString() == "0") ? "" : S11.ToString()) + " </td>";
                        if (dt.Rows[0][13].ToString() != "")
                            str += "<td align='right' valign='top'>" + ((S12.ToString() == "0") ? "" : S12.ToString()) + " </td>";
                        if (dt.Rows[0][14].ToString() != "")
                            str += "<td align='right' valign='top'>" + ((S13.ToString() == "0") ? "" : S13.ToString()) + " </td>";
                        if (dt.Rows[0][15].ToString() != "")
                            str += "<td align='right' valign='top'>" + ((S14.ToString() == "0") ? "" : S14.ToString()) + " </td>";
                        if (dt.Rows[0][16].ToString() != "")
                            str += "<td align='right' valign='top'>" + ((S15.ToString() == "0") ? "" : S15.ToString()) + " </td>";
                        str += "<td align='right' valign='top'>" + ((Total.ToString() == "0") ? "" : Total.ToString()) + " </td>";
                        str += "<td align='right' valign='top' Colspan='3'></td>";
                        str += "<td align='right' valign='top'>" + ((ShippTotal.ToString() == "0") ? "" : ShippTotal.ToString()) + " </td>";
                        str += "</tr>";

                        S1 = 0;
                        S2 = 0;
                        S3 = 0;
                        S4 = 0;
                        S5 = 0;
                        S6 = 0;
                        S7 = 0;
                        S8 = 0;
                        S9 = 0;
                        S10 = 0;
                        S11 = 0;
                        S12 = 0;
                        S13 = 0;
                        S14 = 0;
                        S15 = 0;
                        Total = 0;
                        ShippTotal = 0;
                        PoNumber = ds.Tables[0].Rows[j]["PONUMBER"].ToString();
                    }
                    #endregion


                    if (Style != ds.Tables[0].Rows[j]["STYLENO"].ToString())
                    {
                        PoNumber = ds.Tables[0].Rows[j]["PONUMBER"].ToString();
                        #region Header Row
                        if (j != 0)
                        {
                            #region Grand Total Row Creation
                            str += "<tr  style='  border-top: solid 2px #000000' >";
                            str += "<td align='right' valign='top' Colspan='13'  style='font-weight:bold;'> Total  </td>";
                            if (dt.Rows[0][2].ToString() != "")
                                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S1)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S1)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
                            if (dt.Rows[0][3].ToString() != "")
                                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S2)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S2)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
                            if (dt.Rows[0][4].ToString() != "")
                                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S3)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S3)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
                            if (dt.Rows[0][5].ToString() != "")
                                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S4)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S4)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
                            if (dt.Rows[0][6].ToString() != "")
                                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S5)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S5)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
                            if (dt.Rows[0][7].ToString() != "")
                                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S6)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S6)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
                            if (dt.Rows[0][8].ToString() != "")
                                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S7)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S7)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
                            if (dt.Rows[0][9].ToString() != "")
                                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S8)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S8)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
                            if (dt.Rows[0][10].ToString() != "")
                                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S9)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S9)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
                            if (dt.Rows[0][11].ToString() != "")
                                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S10)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S10)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
                            if (dt.Rows[0][12].ToString() != "")
                                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S11)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S11)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
                            if (dt.Rows[0][13].ToString() != "")
                                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S12)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S12)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
                            if (dt.Rows[0][14].ToString() != "")
                                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S13)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S13)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
                            if (dt.Rows[0][15].ToString() != "")
                                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S14)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S14)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
                            if (dt.Rows[0][16].ToString() != "")
                                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S15)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S15)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
                            str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(Total)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(Total)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
                            str += "<td align='left' valign='top' Colspan='3'></td>";
                            str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(Shipped_Quantity)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(Shipped_Quantity)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
                            str += "</tr>";

                            #endregion
                            str += "</table> <br/> <br/>";

                        }
                        Style = ds.Tables[0].Rows[j]["STYLENO"].ToString();

                        str += " <table  width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                        str += "<thead>";
                        str += " <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";

                        str += " <th align='left' valign='top' style='font-weight: bold' >Style</th>";
                        str += " <th align='left' valign='top' style='font-weight: bold' >EDP #</th>";
                        str += " <th align='left' valign='top' style='font-weight: bold;' >PO No.</th>";
                        str += " <th align='left' valign='top' style='font-weight: bold;' >PO Type</th>";
                        str += " <th align='left' valign='top' style='font-weight: bold;' >Store</th>";
                        str += " <th align='left' valign='top' style='font-weight: bold;' >Country</th>";
                        str += " <th align='left' valign='top' style='font-weight: bold;' >Description</th>";
                        str += " <th align='left' valign='top' style='font-weight: bold;' >Fabric</th>";
                        str += " <th align='left' valign='top' style='font-weight: bold;' >Quality</th>";
                        str += " <th align='left' valign='top' style='font-weight: bold;' >Print/Color</th>";
                        str += " <th align='left' valign='top' style='font-weight: bold;' >Production<br>Premises</th>";
                        str += " <th align='left' valign='top' style='font-weight: bold;' >Mode</th>";
                        str += " <th align='left' valign='top' style='font-weight: bold;' >Order Rate <br><br> Pre Rate</th>";

                        string str_Qry = "select * from SIZE_MA  where id=" + Convert.ToInt32(ds.Tables[0].Rows[j]["SIZE_TYPE"]) + "";
                        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str_Qry).Tables[0];

                        for (int x = 2; x < dt.Columns.Count - 3; x++)
                        {
                            if (dt.Rows[0][x].ToString() != "")
                                str += "<th align='right' valign='top' style='width:30px' >" + dt.Rows[0][x].ToString() + " </th>";
                        }
                        str += " <th align='left' valign='top' style='font-weight: bold;' >Total</th>";
                        str += " <th align='left' valign='top' style='font-weight: bold;width:110px' >Ex-Factory <br> Date</th>";
                        str += " <th align='left' valign='top' style='font-weight: bold;width:110px' >Ex-Country<br>Date</th>";
                        str += " <th align='left' valign='top' style='font-weight: bold;width:110px' >BO Del <br> Date</th>";
                        str += " <th align='left' valign='top' style='font-weight: bold;' >Status<br>Ship.Qty<br>Ship.Date</th>";
                        str += " </tr>";
                        str += "</thead><tbody>";
                        #endregion
                    }

                    #region Row Creation
                    str += "<tr>";
                    str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["STYLENO"].ToString() + " </td>";
                    str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["EDP_NUMBER"].ToString() + " </td>";
                    str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["PONUMBER"].ToString() + " </td>";
                    str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["POType"].ToString() + " </td>";
                    str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["Store"].ToString() + " </td>";
                    str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["COUNTRY"].ToString() + " </td>";
                    str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["DESCRIPTION"].ToString() + " </td>";
                    str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["FABRIC"].ToString() + " </td>";
                    str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["QUALITY"].ToString() + " </td>";
                    str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["PrintColor"].ToString() + " </td>";
                    str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["ProdPremises"].ToString() + " </td>";
                    str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["Mode"].ToString() + " </td>";
                    str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["ord_rate"].ToString() + " <br/><br/> " + ds.Tables[0].Rows[j]["OldRate"].ToString() + " </td>";
                    if (dt.Rows[0][2].ToString() != "")
                        str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S1"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S1"].ToString()) + " </td>";
                    if (dt.Rows[0][3].ToString() != "")
                        str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S2"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S2"].ToString()) + " </td>";
                    if (dt.Rows[0][4].ToString() != "")
                        str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S3"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S3"].ToString()) + " </td>";
                    if (dt.Rows[0][5].ToString() != "")
                        str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S4"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S4"].ToString()) + " </td>";
                    if (dt.Rows[0][6].ToString() != "")
                        str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S5"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S5"].ToString()) + " </td>";
                    if (dt.Rows[0][7].ToString() != "")
                        str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S6"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S6"].ToString()) + " </td>";
                    if (dt.Rows[0][8].ToString() != "")
                        str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S7"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S7"].ToString()) + " </td>";
                    if (dt.Rows[0][9].ToString() != "")
                        str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S8"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S8"].ToString()) + " </td>";
                    if (dt.Rows[0][10].ToString() != "")
                        str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S9"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S9"].ToString()) + " </td>";
                    if (dt.Rows[0][11].ToString() != "")
                        str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S10"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S10"].ToString()) + " </td>";
                    if (dt.Rows[0][12].ToString() != "")
                        str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S11"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S11"].ToString()) + " </td>";
                    if (dt.Rows[0][13].ToString() != "")
                        str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S12"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S12"].ToString()) + " </td>";
                    if (dt.Rows[0][14].ToString() != "")
                        str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S13"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S13"].ToString()) + " </td>";
                    if (dt.Rows[0][15].ToString() != "")
                        str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S14"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S14"].ToString()) + " </td>";
                    if (dt.Rows[0][16].ToString() != "")
                        str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S15"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S15"].ToString()) + " </td>";
                    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["Total"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["Total"].ToString()) + " </td>";
                    str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["Ex_Factory_Dt"].ToString() + " </td>";
                    str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["Ex_Country_Dt"].ToString() + " </td>";
                    str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["BO_Del_Dt"].ToString() + " </td>";
                    string Shipped_Quantity = ds.Tables[0].Rows[j]["Shipped_Quantity"].ToString() == "0" ? "" : ds.Tables[0].Rows[j]["Shipped_Quantity"].ToString();
                    str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["STATUS"].ToString() + " <br/> " + Shipped_Quantity + " <br/> " + ds.Tables[0].Rows[j]["Shipped_Date"].ToString() + " </td>";
                    str += "</tr>";
                    #endregion





                }
            }


            //if (ds.Tables[0].Rows.Count > 0)
            //{
            //    DataTable dt_uniqe = new DataTable();
            //    dt_uniqe = ds.Tables[0].DefaultView.ToTable(true, "PONUMBER");


            //    for (int i = 0; i < dt_uniqe.Rows.Count; i++)
            //    {
            //        for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
            //        {
            //            if (dt_uniqe.Rows[i]["PONUMBER"].ToString().Trim() == ds.Tables[0].Rows[j]["PONUMBER"].ToString().Trim())
            //            {
            //                #region Row Creation
            //                str += "<tr   >";
            //                str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["STYLENO"].ToString() + " </td>";
            //                str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["EDP_NUMBER"].ToString() + " </td>";
            //                str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["PONUMBER"].ToString() + " </td>";
            //                str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["Store"].ToString() + " </td>";
            //                str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["COUNTRY"].ToString() + " </td>";
            //                str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["DESCRIPTION"].ToString() + " </td>";
            //                str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["FABRIC"].ToString() + " </td>";
            //                str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["QUALITY"].ToString() + " </td>";
            //                str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["PrintColor"].ToString() + " </td>";
            //                str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["ProdPremises"].ToString() + " </td>";
            //                str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["Mode"].ToString() + " </td>";
            //                str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["ord_rate"].ToString() + " </td>";

            //                if (dt.Rows[0][2].ToString() != "")
            //                    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S1"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S1"].ToString()) + " </td>";
            //                if (dt.Rows[0][3].ToString() != "")
            //                    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S2"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S2"].ToString()) + " </td>";
            //                if (dt.Rows[0][4].ToString() != "")
            //                    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S3"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S3"].ToString()) + " </td>";
            //                if (dt.Rows[0][5].ToString() != "")
            //                    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S4"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S4"].ToString()) + " </td>";
            //                if (dt.Rows[0][6].ToString() != "")
            //                    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S5"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S5"].ToString()) + " </td>";
            //                if (dt.Rows[0][7].ToString() != "")
            //                    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S6"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S6"].ToString()) + " </td>";
            //                if (dt.Rows[0][8].ToString() != "")
            //                    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S7"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S7"].ToString()) + " </td>";
            //                if (dt.Rows[0][9].ToString() != "")
            //                    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S8"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S8"].ToString()) + " </td>";
            //                if (dt.Rows[0][10].ToString() != "")
            //                    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S9"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S9"].ToString()) + " </td>";
            //                if (dt.Rows[0][11].ToString() != "")
            //                    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S10"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S10"].ToString()) + " </td>";
            //                if (dt.Rows[0][12].ToString() != "")
            //                    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S11"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S11"].ToString()) + " </td>";
            //                if (dt.Rows[0][13].ToString() != "")
            //                    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S12"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S12"].ToString()) + " </td>";
            //                if (dt.Rows[0][14].ToString() != "")
            //                    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S13"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S13"].ToString()) + " </td>";
            //                if (dt.Rows[0][15].ToString() != "")
            //                    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S14"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S14"].ToString()) + " </td>";
            //                if (dt.Rows[0][16].ToString() != "")
            //                    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["S15"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["S15"].ToString()) + " </td>";
            //                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Rows[j]["Total"].ToString() == "0") ? "" : ds.Tables[0].Rows[j]["Total"].ToString()) + " </td>";
            //                str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["Ex_Factory_Dt"].ToString() + " </td>";
            //                str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["Ex_Country_Dt"].ToString() + " </td>";
            //                str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["BO_Del_Dt"].ToString() + " </td>";
            //                string Shipped_Quantity = ds.Tables[0].Rows[j]["Shipped_Quantity"].ToString() == "0" ? "" : ds.Tables[0].Rows[j]["Shipped_Quantity"].ToString();

            //                str += "<td align='left' valign='top'>" + ds.Tables[0].Rows[j]["STATUS"].ToString() + " <br/> " + Shipped_Quantity + " <br/> " + ds.Tables[0].Rows[j]["Shipped_Date"].ToString() + " </td>";
            //                str += "</tr>";
            //                #endregion
            //            }
            //        }

            //        #region PO Total Row Creation
            //        str += "<tr  style='  border-top: solid 2px #000000' >";

            //        str += "<td align='right' valign='top' Colspan='11' style='font-weight:bold;'> Total For PO No.(" + dt_uniqe.Rows[i]["PONUMBER"].ToString().Trim() + ") </td>";
            //        if (dt.Rows[0][2].ToString() != "")
            //            str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S1)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S1)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString()) + " </td>";
            //        if (dt.Rows[0][3].ToString() != "")
            //            str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S2)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S2)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString()) + " </td>";
            //        if (dt.Rows[0][4].ToString() != "")
            //            str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S3)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S3)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString()) + " </td>";
            //        if (dt.Rows[0][5].ToString() != "")
            //            str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S4)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S4)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString()) + " </td>";
            //        if (dt.Rows[0][6].ToString() != "")
            //            str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S5)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S5)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString()) + " </td>";
            //        if (dt.Rows[0][7].ToString() != "")
            //            str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S6)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S6)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString()) + " </td>";
            //        if (dt.Rows[0][8].ToString() != "")
            //            str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S7)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S7)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString()) + " </td>";
            //        if (dt.Rows[0][9].ToString() != "")
            //            str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S8)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S8)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString()) + " </td>";
            //        if (dt.Rows[0][10].ToString() != "")
            //            str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S9)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S9)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString()) + " </td>";
            //        if (dt.Rows[0][11].ToString() != "")
            //            str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S10)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S10)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString()) + " </td>";
            //        if (dt.Rows[0][12].ToString() != "")
            //            str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S11)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S11)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString()) + " </td>";
            //        if (dt.Rows[0][13].ToString() != "")
            //            str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S12)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S12)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString()) + " </td>";
            //        if (dt.Rows[0][14].ToString() != "")
            //            str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S13)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S13)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString()) + " </td>";
            //        if (dt.Rows[0][15].ToString() != "")
            //            str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S14)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S14)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString()) + " </td>";
            //        if (dt.Rows[0][16].ToString() != "")
            //            str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S15)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S15)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString() + "'").ToString()) + " </td>";
            //        str += "<td align='right' valign='top'>" + ds.Tables[0].Compute("Sum(Total)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString().Trim() + "'") + " </td>";
            //        str += "<td align='left' valign='top' Colspan='3'></td>";
            //        string TotalShippedPO = ds.Tables[0].Compute("Sum(Shipped_Quantity)", "PONUMBER='" + dt_uniqe.Rows[i]["PONUMBER"].ToString().Trim() + "'").ToString();
            //        str += "<td align='right' valign='top'>" + (TotalShippedPO == "0" ? "" : TotalShippedPO) + " </td>";
            //        str += "</tr>";
            //        string PONumber = "";
            //        if (dt_uniqe.Rows[i]["PONUMBER"] != DBNull.Value)
            //            PONumber = dt_uniqe.Rows[i]["PONUMBER"].ToString().Trim();

            //        S1 = S1 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S1)", " isnull(PONUMBER,'') ='" + PONumber + "'")));
            //        S2 = S2 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S2)", "isnull(PONUMBER,'')='" + PONumber + "'")));
            //        S3 = S3 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S3)", "isnull(PONUMBER,'')='" + PONumber + "'")));
            //        S4 = S4 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S4)", "isnull(PONUMBER,'')='" + PONumber + "'")));
            //        S5 = S5 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S5)", "isnull(PONUMBER,'')='" + PONumber + "'")));
            //        S6 = S6 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S6)", "isnull(PONUMBER,'')='" + PONumber + "'")));
            //        S7 = S7 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S7)", "isnull(PONUMBER,'')='" + PONumber + "'")));
            //        S8 = S8 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S8)", "isnull(PONUMBER,'')='" + PONumber + "'")));
            //        S9 = S9 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S9)", "isnull(PONUMBER,'')='" + PONumber + "'")));
            //        S10 = S10 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S10)", "isnull(PONUMBER,'')='" + PONumber + "'")));
            //        S11 = S11 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S11)", "isnull(PONUMBER,'')='" + PONumber + "'")));
            //        S12 = S12 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S12)", "isnull(PONUMBER,'')='" + PONumber + "'")));
            //        S13 = S13 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S13)", "isnull(PONUMBER,'')='" + PONumber + "'")));
            //        S14 = S14 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S14)", "isnull(PONUMBER,'')='" + PONumber + "'")));
            //        S15 = S15 + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S15)", "isnull(PONUMBER,'')='" + PONumber + "'")));
            //        Total = Total + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(Total)", "isnull(PONUMBER,'')='" + PONumber + "'")));
            //        ShippTotal = ShippTotal + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(Shipped_Quantity)", "isnull(PONUMBER,'')='" + PONumber + "'")));

            //        #endregion

            //        if (i > 0)
            //        {
            //            #region Total Row Creation
            //            str += "<tr  style='  border-top: solid 2px #000000' >";

            //            str += "<td align='right' valign='top' Colspan='11' style='font-weight:bold;'> Total </td>";
            //            if (dt.Rows[0][2].ToString() != "")
            //                str += "<td align='right' valign='top'>" + ((S1.ToString() == "0") ? "" : S1.ToString()) + " </td>";
            //            if (dt.Rows[0][3].ToString() != "")
            //                str += "<td align='right' valign='top'>" + ((S2.ToString() == "0") ? "" : S2.ToString()) + " </td>";
            //            if (dt.Rows[0][4].ToString() != "")
            //                str += "<td align='right' valign='top'>" + ((S3.ToString() == "0") ? "" : S3.ToString()) + " </td>";
            //            if (dt.Rows[0][5].ToString() != "")
            //                str += "<td align='right' valign='top'>" + ((S4.ToString() == "0") ? "" : S4.ToString()) + " </td>";
            //            if (dt.Rows[0][6].ToString() != "")
            //                str += "<td align='right' valign='top'>" + ((S5.ToString() == "0") ? "" : S5.ToString()) + " </td>";
            //            if (dt.Rows[0][7].ToString() != "")
            //                str += "<td align='right' valign='top'>" + ((S6.ToString() == "0") ? "" : S6.ToString()) + " </td>";
            //            if (dt.Rows[0][8].ToString() != "")
            //                str += "<td align='right' valign='top'>" + ((S7.ToString() == "0") ? "" : S7.ToString()) + " </td>";
            //            if (dt.Rows[0][9].ToString() != "")
            //                str += "<td align='right' valign='top'>" + ((S8.ToString() == "0") ? "" : S8.ToString()) + " </td>";
            //            if (dt.Rows[0][10].ToString() != "")
            //                str += "<td align='right' valign='top'>" + ((S9.ToString() == "0") ? "" : S9.ToString()) + " </td>";
            //            if (dt.Rows[0][11].ToString() != "")
            //                str += "<td align='right' valign='top'>" + ((S10.ToString() == "0") ? "" : S10.ToString()) + " </td>";
            //            if (dt.Rows[0][12].ToString() != "")
            //                str += "<td align='right' valign='top'>" + ((S11.ToString() == "0") ? "" : S11.ToString()) + " </td>";
            //            if (dt.Rows[0][13].ToString() != "")
            //                str += "<td align='right' valign='top'>" + ((S12.ToString() == "0") ? "" : S12.ToString()) + " </td>";
            //            if (dt.Rows[0][14].ToString() != "")
            //                str += "<td align='right' valign='top'>" + ((S13.ToString() == "0") ? "" : S13.ToString()) + " </td>";
            //            if (dt.Rows[0][15].ToString() != "")
            //                str += "<td align='right' valign='top'>" + ((S14.ToString() == "0") ? "" : S14.ToString()) + " </td>";
            //            if (dt.Rows[0][16].ToString() != "")
            //                str += "<td align='right' valign='top'>" + ((S15.ToString() == "0") ? "" : S15.ToString()) + " </td>";
            //            str += "<td align='right' valign='top'>" + ((Total.ToString() == "0") ? "" : Total.ToString()) + " </td>";
            //            str += "<td align='right' valign='top' Colspan='3'></td>";
            //            str += "<td align='right' valign='top'>" + ((ShippTotal.ToString() == "0") ? "" : ShippTotal.ToString()) + " </td>";
            //            str += "</tr>";
            //            #endregion
            //        }
            //    }

            //#region Grand Total Row Creation
            //str += "<tr  style='  border-top: solid 2px #000000' >";
            //str += "<td align='right' valign='top' Colspan='11'  style='font-weight:bold;'> Grand Total  </td>";
            //if (dt.Rows[0][2].ToString() != "")
            //    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S1)", "").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S1)", "").ToString()) + " </td>";
            //if (dt.Rows[0][3].ToString() != "")
            //    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S2)", "").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S2)", "").ToString()) + " </td>";
            //if (dt.Rows[0][4].ToString() != "")
            //    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S3)", "").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S3)", "").ToString()) + " </td>";
            //if (dt.Rows[0][5].ToString() != "")
            //    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S4)", "").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S4)", "").ToString()) + " </td>";
            //if (dt.Rows[0][6].ToString() != "")
            //    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S5)", "").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S5)", "").ToString()) + " </td>";
            //if (dt.Rows[0][7].ToString() != "")
            //    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S6)", "").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S6)", "").ToString()) + " </td>";
            //if (dt.Rows[0][8].ToString() != "")
            //    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S7)", "").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S7)", "").ToString()) + " </td>";
            //if (dt.Rows[0][9].ToString() != "")
            //    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S8)", "").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S8)", "").ToString()) + " </td>";
            //if (dt.Rows[0][10].ToString() != "")
            //    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S9)", "").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S9)", "").ToString()) + " </td>";
            //if (dt.Rows[0][11].ToString() != "")
            //    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S10)", "").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S10)", "").ToString()) + " </td>";
            //if (dt.Rows[0][12].ToString() != "")
            //    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S11)", "").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S11)", "").ToString()) + " </td>";
            //if (dt.Rows[0][13].ToString() != "")
            //    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S12)", "").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S12)", "").ToString()) + " </td>";
            //if (dt.Rows[0][14].ToString() != "")
            //    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S13)", "").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S13)", "").ToString()) + " </td>";
            //if (dt.Rows[0][15].ToString() != "")
            //    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S14)", "").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S14)", "").ToString()) + " </td>";
            //if (dt.Rows[0][16].ToString() != "")
            //    str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S15)", "").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S15)", "").ToString()) + " </td>";
            //str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(Total)", "").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(Total)", "").ToString()) + " </td>";
            //str += "<td align='left' valign='top' Colspan='3'></td>";
            //str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(Shipped_Quantity)", "").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(Shipped_Quantity)", "").ToString()) + " </td>";
            //str += "</tr>";

            //#endregion

            //}
            //else
            //{
            //    str += "<tr >";
            //    str += "<td align='left' valign='top' colspan='" + ds.Tables[0].Columns.Count + "'  style='font-weight: bold'>No Records Found. </td>";
            //    str += " </tr>";
            //}

            S1 = Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S1)", " isnull(PONUMBER,'') ='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
            S2 = Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S2)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
            S3 = Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S3)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
            S4 = Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S4)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
            S5 = Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S5)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
            S6 = Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S6)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
            S7 = Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S7)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
            S8 = Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S8)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
            S9 = Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S9)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
            S10 = Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S10)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
            S11 = Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S11)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
            S12 = Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S12)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
            S13 = Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S13)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
            S14 = Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S14)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
            S15 = Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(S15)", "isnull(PONUMBER,'')='" + PoNumber + "' and STYLENO = '" + Style + "' ")));
            Total = Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(Total)", "isnull(PONUMBER,'')='" + PoNumber + "'  and STYLENO = '" + Style + "' ")));

            ShippTotal = ShippTotal + Math.Round(Convert.ToDecimal(ds.Tables[0].Compute("Sum(Shipped_Quantity)", "isnull(PONUMBER,'')='" + PoNumber + "'  and STYLENO = '" + Style + "' ")));

            if (rdPO.Checked)
            {
                str += "<tr  style='  border-top: solid 2px #000000' >";
                str += "<td align='right' valign='top' Colspan='13' style='font-weight:bold;'>  Total For PO No.(" + PoNumber + ") </td>";
                if (dt.Rows[0][2].ToString() != "")
                    str += "<td align='right' valign='top'>" + ((S1.ToString() == "0") ? "" : S1.ToString()) + " </td>";
                if (dt.Rows[0][3].ToString() != "")
                    str += "<td align='right' valign='top'>" + ((S2.ToString() == "0") ? "" : S2.ToString()) + " </td>";
                if (dt.Rows[0][4].ToString() != "")
                    str += "<td align='right' valign='top'>" + ((S3.ToString() == "0") ? "" : S3.ToString()) + " </td>";
                if (dt.Rows[0][5].ToString() != "")
                    str += "<td align='right' valign='top'>" + ((S4.ToString() == "0") ? "" : S4.ToString()) + " </td>";
                if (dt.Rows[0][6].ToString() != "")
                    str += "<td align='right' valign='top'>" + ((S5.ToString() == "0") ? "" : S5.ToString()) + " </td>";
                if (dt.Rows[0][7].ToString() != "")
                    str += "<td align='right' valign='top'>" + ((S6.ToString() == "0") ? "" : S6.ToString()) + " </td>";
                if (dt.Rows[0][8].ToString() != "")
                    str += "<td align='right' valign='top'>" + ((S7.ToString() == "0") ? "" : S7.ToString()) + " </td>";
                if (dt.Rows[0][9].ToString() != "")
                    str += "<td align='right' valign='top'>" + ((S8.ToString() == "0") ? "" : S8.ToString()) + " </td>";
                if (dt.Rows[0][10].ToString() != "")
                    str += "<td align='right' valign='top'>" + ((S9.ToString() == "0") ? "" : S9.ToString()) + " </td>";
                if (dt.Rows[0][11].ToString() != "")
                    str += "<td align='right' valign='top'>" + ((S10.ToString() == "0") ? "" : S10.ToString()) + " </td>";
                if (dt.Rows[0][12].ToString() != "")
                    str += "<td align='right' valign='top'>" + ((S11.ToString() == "0") ? "" : S11.ToString()) + " </td>";
                if (dt.Rows[0][13].ToString() != "")
                    str += "<td align='right' valign='top'>" + ((S12.ToString() == "0") ? "" : S12.ToString()) + " </td>";
                if (dt.Rows[0][14].ToString() != "")
                    str += "<td align='right' valign='top'>" + ((S13.ToString() == "0") ? "" : S13.ToString()) + " </td>";
                if (dt.Rows[0][15].ToString() != "")
                    str += "<td align='right' valign='top'>" + ((S14.ToString() == "0") ? "" : S14.ToString()) + " </td>";
                if (dt.Rows[0][16].ToString() != "")
                    str += "<td align='right' valign='top'>" + ((S15.ToString() == "0") ? "" : S15.ToString()) + " </td>";
                str += "<td align='right' valign='top'>" + ((Total.ToString() == "0") ? "" : Total.ToString()) + " </td>";
                str += "<td align='right' valign='top' Colspan='3'></td>";
                str += "<td align='right' valign='top'>" + ((ShippTotal.ToString() == "0") ? "" : ShippTotal.ToString()) + " </td>";
                str += "</tr>";
            }

            str += "<tr  style='  border-top: solid 2px #000000' >";
            str += "<td align='right' valign='top' Colspan='13'  style='font-weight:bold;'> Total  </td>";
            if (dt.Rows[0][2].ToString() != "")
                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S1)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S1)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
            if (dt.Rows[0][3].ToString() != "")
                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S2)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S2)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
            if (dt.Rows[0][4].ToString() != "")
                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S3)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S3)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
            if (dt.Rows[0][5].ToString() != "")
                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S4)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S4)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
            if (dt.Rows[0][6].ToString() != "")
                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S5)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S5)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
            if (dt.Rows[0][7].ToString() != "")
                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S6)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S6)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
            if (dt.Rows[0][8].ToString() != "")
                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S7)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S7)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
            if (dt.Rows[0][9].ToString() != "")
                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S8)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S8)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
            if (dt.Rows[0][10].ToString() != "")
                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S9)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S9)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
            if (dt.Rows[0][11].ToString() != "")
                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S10)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S10)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
            if (dt.Rows[0][12].ToString() != "")
                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S11)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S11)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
            if (dt.Rows[0][13].ToString() != "")
                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S12)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S12)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
            if (dt.Rows[0][14].ToString() != "")
                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S13)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S13)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
            if (dt.Rows[0][15].ToString() != "")
                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S14)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S14)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
            if (dt.Rows[0][16].ToString() != "")
                str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(S15)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(S15)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
            str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(Total)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(Total)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
            str += "<td align='left' valign='top' Colspan='3'></td>";
            str += "<td align='right' valign='top'>" + ((ds.Tables[0].Compute("Sum(Shipped_Quantity)", "STYLENO = '" + Style + "'").ToString() == "0") ? "" : ds.Tables[0].Compute("Sum(Shipped_Quantity)", "STYLENO = '" + Style + "'").ToString()) + " </td>";
            str += "</tr>";

            str += "</tbody></table>";


            #region Lower Table

            Style = "";
            if (ds.Tables[1].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {

                    if (Style != ds.Tables[1].Rows[i]["StyleNo"].ToString())
                    {
                        if (i != 0)
                        {
                            #region Total Row Creation
                            str_Lower += "<tr  style='  border-top: solid 2px #000000' >";

                            str_Lower += "<td align='left' valign='top' style='font-weight:bold' Colspan=2 > Total </td>";
                            str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S1)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S1)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                            str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S2)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S2)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                            str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S3)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S3)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                            str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S4)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S4)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                            str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S5)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S5)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                            str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S6)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S6)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                            str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S7)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S7)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                            str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S8)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S8)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                            str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S9)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S9)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                            str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S10)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S10)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                            str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S11)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S11)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                            str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S12)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S12)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                            str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S13)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S13)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                            str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S14)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S14)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                            str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S15)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S15)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                            str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(Total)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(Total)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";

                            str_Lower += "</tr></table><br/>";


                            #endregion
                        }
                        str_Lower += " <table  width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                        str_Lower += " <thead>";
                        str_Lower += " <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                        str_Lower += " <th align='left' valign='top' style='font-weight: bold;width:100px;' >Style</th>";
                        str_Lower += " <th align='left' valign='top' style='font-weight: bold;width:100px;' >Color</th>";

                        string str_Qry = "select * from SIZE_MA  where id=" + Convert.ToInt32(ds.Tables[1].Rows[i]["SIZE_TYPE"]) + "";
                        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str_Qry).Tables[0];

                        for (int x = 2; x < dt.Columns.Count - 2; x++)
                        {
                            str_Lower += "<th align='right' valign='top' >" + dt.Rows[0][x].ToString() + " </th>";
                        }
                        str_Lower += " <th align='left' valign='top' style='font-weight: bold;width:30px' >Total</th>";
                        str_Lower += " </tr>";
                        str_Lower += " </thead><tbody>";
                        Style = ds.Tables[1].Rows[i]["StyleNo"].ToString();
                    }

                    #region Row Creation
                    str_Lower += "<tr>";
                    str_Lower += "<td align='left' valign='top'>" + ds.Tables[1].Rows[i]["StyleNO"].ToString() + " </td>";
                    str_Lower += "<td align='left' valign='top'>" + ds.Tables[1].Rows[i]["Color"].ToString() + " </td>";
                    str_Lower += "<td align='right' valign='top'>" + ((ds.Tables[1].Rows[i]["S1"].ToString() == "0") ? "" : ds.Tables[1].Rows[i]["S1"].ToString()) + " </td>";
                    str_Lower += "<td align='right' valign='top'>" + ((ds.Tables[1].Rows[i]["S2"].ToString() == "0") ? "" : ds.Tables[1].Rows[i]["S2"].ToString()) + " </td>";
                    str_Lower += "<td align='right' valign='top'>" + ((ds.Tables[1].Rows[i]["S3"].ToString() == "0") ? "" : ds.Tables[1].Rows[i]["S3"].ToString()) + " </td>";
                    str_Lower += "<td align='right' valign='top'>" + ((ds.Tables[1].Rows[i]["S4"].ToString() == "0") ? "" : ds.Tables[1].Rows[i]["S4"].ToString()) + " </td>";
                    str_Lower += "<td align='right' valign='top'>" + ((ds.Tables[1].Rows[i]["S5"].ToString() == "0") ? "" : ds.Tables[1].Rows[i]["S5"].ToString()) + " </td>";
                    str_Lower += "<td align='right' valign='top'>" + ((ds.Tables[1].Rows[i]["S6"].ToString() == "0") ? "" : ds.Tables[1].Rows[i]["S6"].ToString()) + " </td>";
                    str_Lower += "<td align='right' valign='top'>" + ((ds.Tables[1].Rows[i]["S7"].ToString() == "0") ? "" : ds.Tables[1].Rows[i]["S7"].ToString()) + " </td>";
                    str_Lower += "<td align='right' valign='top'>" + ((ds.Tables[1].Rows[i]["S8"].ToString() == "0") ? "" : ds.Tables[1].Rows[i]["S8"].ToString()) + " </td>";
                    str_Lower += "<td align='right' valign='top'>" + ((ds.Tables[1].Rows[i]["S9"].ToString() == "0") ? "" : ds.Tables[1].Rows[i]["S9"].ToString()) + " </td>";
                    str_Lower += "<td align='right' valign='top'>" + ((ds.Tables[1].Rows[i]["S10"].ToString() == "0") ? "" : ds.Tables[1].Rows[i]["S10"].ToString()) + " </td>";
                    str_Lower += "<td align='right' valign='top'>" + ((ds.Tables[1].Rows[i]["S11"].ToString() == "0") ? "" : ds.Tables[1].Rows[i]["S11"].ToString()) + " </td>";
                    str_Lower += "<td align='right' valign='top'>" + ((ds.Tables[1].Rows[i]["S12"].ToString() == "0") ? "" : ds.Tables[1].Rows[i]["S12"].ToString()) + " </td>";
                    str_Lower += "<td align='right' valign='top'>" + ((ds.Tables[1].Rows[i]["S13"].ToString() == "0") ? "" : ds.Tables[1].Rows[i]["S13"].ToString()) + " </td>";
                    str_Lower += "<td align='right' valign='top'>" + ((ds.Tables[1].Rows[i]["S14"].ToString() == "0") ? "" : ds.Tables[1].Rows[i]["S14"].ToString()) + " </td>";
                    str_Lower += "<td align='right' valign='top'>" + ((ds.Tables[1].Rows[i]["S15"].ToString() == "0") ? "" : ds.Tables[1].Rows[i]["S15"].ToString()) + " </td>";
                    str_Lower += "<td align='right' valign='top'>" + ((ds.Tables[1].Rows[i]["Total"].ToString() == "0") ? "" : ds.Tables[1].Rows[i]["Total"].ToString()) + " </td>";
                    str_Lower += "</tr>";

                    #endregion
                }

                #region Total Row Creation
                str_Lower += "<tr  style='  border-top: solid 2px #000000' >";

                str_Lower += "<td align='left' valign='top' style='font-weight:bold' colspan=2 > Total </td>";
                str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S1)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S1)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S2)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S2)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S3)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S3)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S4)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S4)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S5)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S5)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S6)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S6)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S7)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S7)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S8)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S8)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S9)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S9)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S10)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S10)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S11)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S11)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S12)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S12)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S13)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S13)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S14)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S14)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(S15)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(S15)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";
                str_Lower += "<td align='right' valign='top' style='font-weight:bold'>" + ((ds.Tables[1].Compute("Sum(Total)", "StyleNo = '" + Style + "' ").ToString() == "0") ? "" : ds.Tables[1].Compute("Sum(Total)", "StyleNo = '" + Style + "' ").ToString()) + " </td>";

                str_Lower += "</tr>";


                #endregion
            }
            else
            {
                str_Lower += "<tr >";
                str_Lower += "<td align='left' valign='top' colspan='" + ds.Tables[1].Columns.Count + "'  style='font-weight: bold'>No Records Found. </td>";
                str_Lower += " </tr>";
            }

            str_Lower += "</tbody></table>";
            #endregion

            Literal1.Text = str_Upper + str + "<br><table><tr><td  style=' font-weight: bold; font-size: medium; font-family: Calibri'>Colour Wise Summary(Cancelled Not Included)</td></tr></table>" + str_Lower; ;

        }
        catch
        {
        }


    }

    public static string GeneratePIN()
    {
        string strget = "";
        String NewPIN = "";
        for (int i = 0; i < 8; i++)
        {
            System.Threading.Thread.Sleep(1000);
            NewPIN += "," + CreateRandomPassword(8);
        }
        return strget;
    }

    public static string CreateRandomPassword(int PasswordLength)
    {
        string _allowedChars = "0123456789abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNOPQRSTUVWXYZ";
        Random randNum = new Random();
        char[] chars = new char[PasswordLength];
        int allowedCharCount = _allowedChars.Length;
        for (int i = 0; i < PasswordLength; i++)
        {
            chars[i] = _allowedChars[(int)((_allowedChars.Length) * randNum.NextDouble())];
        }
        return new string(chars);
    }

    protected void rdPO_CheckedChanged(object sender, EventArgs e)
    {
        if (Session["Key_Number"] != null)
            BindOrderSummaryStatus(Session["Key_Number"].ToString());
        else if (Request.QueryString["Key_Number"] != null)
            BindOrderSummaryStatus(Request.QueryString["Key_Number"].ToString());
    }
}