using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_BOM_ConsumptionReport_UC : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
            return;
        }

        if (!Page.IsPostBack == true)
        {
            if (Request.QueryString["Type"] != null && Request.QueryString["key_number"] != null)
            {
                string MatType = Request.QueryString["Type"];
                string Key = Request.QueryString["key_number"].ToString(); //((string[])Session["BSKQ"])[2];
                string Compcode = Session["CookieConnection"].ToString();

                BindData(Key, Compcode, MatType);
            }
            else
                Response.Write("Data Not Found");


        }
    }

    public void BindData(string Key_Number, string CompCode, string MatType)
    {
        try
        {
            string str = "Select P_CompCode from Export_Order where Key_Number = '" + Key_Number + "'";
            CompCode = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            string RepName = "Consumption Report";
            ReportHeader_UC1.BindReportHeader(CompCode, RepName);
            str = "SP_ConsumptionReport '" + Key_Number + "','" + CompCode + "','" + MatType + "' ";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            #region Upper Table

            string str_Upper = "";

            str_Upper = " <table width='1200px' border='0' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            str_Upper += " <tr>";
            str_Upper += " <td>";
            str_Upper += " <table width='800px'  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            str_Upper += " <tr>";
            str_Upper += " <td align='left' valign='top' width='200px' style='font-weight: bold;'>Company</td>";
            str_Upper += " <td align='left' valign='top' width='200px'>" + ds.Tables[0].Rows[0]["COMPANY"].ToString() + "</td>";
            str_Upper += " <td align='left' valign='top' width='200px'></td>";
            str_Upper += " <td align='left' valign='top' width='200px'></td>";
            str_Upper += " </tr>";
            str_Upper += " <tr>";
            str_Upper += " <td align='left' valign='top' style='font-weight: bold;'>Cost Sheet No.</td>";
            str_Upper += " <td align='left' valign='top'>" + ds.Tables[0].Rows[0]["Cost_Sheet_No"].ToString() + "</td>";

            str_Upper += " <td align='left' valign='top' style='font-weight: bold;'>Cost Sheet Date</td>";
            str_Upper += " <td align='left' valign='top'>" + ds.Tables[0].Rows[0]["Cost_Sheet_Date"].ToString() + "</td>";
            str_Upper += " </tr>";
            str_Upper += " <tr>";
            str_Upper += " <td align='left' valign='top' style='font-weight: bold;'>Buyer Name </td>";
            str_Upper += " <td align='left' valign='top'>" + ds.Tables[0].Rows[0]["BuyerName"].ToString() + "</td>";
            str_Upper += " <td align='left' valign='top' style='font-weight: bold;'>Contract Terms </td>";
            str_Upper += " <td align='left' valign='top'>" + ds.Tables[0].Rows[0]["del_term"].ToString() + "</td>";

            str_Upper += " </tr>";
            str_Upper += " <tr>";
            str_Upper += " <td align='left' valign='top' style='font-weight: bold;'>Style No</td>";
            str_Upper += " <td align='left' valign='top'>" + ds.Tables[0].Rows[0]["STYLENO"].ToString() + "</td>";
            str_Upper += " <td align='left' valign='top' style='font-weight: bold;'>Country Of Origin </td>";
            str_Upper += " <td align='left' valign='top'>" + ds.Tables[0].Rows[0]["COUNTRY"].ToString() + "</td>";
            str_Upper += " </tr>";
            str_Upper += " <tr>";
            str_Upper += " <td align='left' valign='top' style='font-weight: bold;'>Garment Description</td>";
            str_Upper += " <td align='left' valign='top' >" + ds.Tables[0].Rows[0]["DESCRIPTION"].ToString() + "</td>";
            str_Upper += " <td align='left' valign='top' style='font-weight: bold;'>Currency </td>";
            str_Upper += " <td align='left' valign='top'>" + ds.Tables[0].Rows[0]["Currency_Type"].ToString() + "</td>";
            str_Upper += " </tr>";

            str_Upper += " <tr>";
            str_Upper += " <td align='left' valign='top' style='font-weight: bold;'>Order Qty </td>";
            str_Upper += " <td align='left' valign='top' >" + ds.Tables[0].Rows[0]["Order_Qty"].ToString() + "</td>";
            str_Upper += " <td align='left' valign='top' style='font-weight: bold;'>Exchange Rate</td>";
            str_Upper += " <td align='left' valign='top'>" + ds.Tables[0].Rows[0]["Rate"].ToString() + "</td>";
            str_Upper += " </tr>";

            str_Upper += " <tr>";
            str_Upper += " <td align='left' valign='top' style='font-weight: bold;' >Production Unit</td>";
            str_Upper += " <td align='left' valign='top' >" + ds.Tables[0].Rows[0]["Prod_Unit"].ToString() + "</td>";
            str_Upper += " <td align='left' valign='top' style='font-weight: bold;'>Payment Terms</td>";
            str_Upper += " <td align='left' valign='top'>" + ds.Tables[0].Rows[0]["Payment_Terms"].ToString() + "</td>";
            str_Upper += " </tr>";


            str_Upper += " <tr>";
            str_Upper += " <td align='left' valign='top' style='font-weight: bold;'>Division</td>";
            str_Upper += " <td align='left' valign='top' >" + ds.Tables[0].Rows[0]["Division"].ToString() + "</td>";
            str_Upper += " </tr>";

            str_Upper += " <tr>";
            str_Upper += " <td align='left' valign='top' style='font-weight: bold;'>Season</td>";
            str_Upper += " <td align='left' valign='top' >" + ds.Tables[0].Rows[0]["season"].ToString() + "</td>";
            str_Upper += " </tr>";

            str_Upper += " </table>";
            str_Upper += " </td>";
            str_Upper += "<td>";

            if (ds.Tables[3].Rows.Count > 0)
            {
                str_Upper += "<table width='300px' border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                str_Upper += " <tr>";
                str_Upper += " <td align='left' valign='top'  width='300px' style='font-weight: bold;'>Working/Days in Minutes </td>";
                str_Upper += " <td align='right' valign='top'  width='100px' style='padding-right:2px'> " + ds.Tables[3].Rows[0]["WorkDays"].ToString() + "</td>";
                str_Upper += " </tr>";
                str_Upper += " <tr>";
                str_Upper += " <td align='left' valign='top' style='font-weight: bold;'>No of Machines in a line </td>";
                str_Upper += " <td align='right' valign='top' style='padding-right:2px'> " + ds.Tables[3].Rows[0]["No_Of_Machine"].ToString() + "</td>";
                str_Upper += " </tr>";
                str_Upper += " <tr>";
                str_Upper += " <td align='left' valign='top' style='font-weight: bold;'>Number of Lines </td>";
                str_Upper += " <td align='right' valign='top' style='padding-right:2px'>" + ds.Tables[3].Rows[0]["NOofline"].ToString() + "</td>";
                str_Upper += " </tr>";
                str_Upper += " <tr>";
                str_Upper += " <td align='left' valign='top' style='font-weight: bold;'>Startup Loss(DAYS)</td>";
                str_Upper += " <td align='right' valign='top' style='padding-right:2px'>" + ds.Tables[3].Rows[0]["StartupLossDays"].ToString() + "</td>";
                str_Upper += " </tr>";
                str_Upper += " <tr>";
                str_Upper += " <td align='left' valign='top' style='font-weight: bold;'>Extra Cutting(%)Wash Type </td>";
                str_Upper += " <td align='right' valign='top' style='padding-right:2px'>5.0/</td>";
                str_Upper += " </tr>";

                str_Upper += " <tr>";
                str_Upper += " <td align='left' valign='top' style='font-weight: bold;'>Total Line Days</td>";
                str_Upper += " <td align='right' valign='top' style='padding-right:2px'>" + ds.Tables[3].Rows[0]["NoOfDays"].ToString() + "</td>";
                str_Upper += " </tr>";
                str_Upper += " <tr>";
                str_Upper += " <td align='left' valign='top' style='font-weight: bold;'>SMV(Sewing) MINUTES</td>";
                str_Upper += " <td align='right' valign='top' style='padding-right:2px'>" + ds.Tables[3].Rows[0]["SMV"].ToString() + "</td>";
                str_Upper += " </tr>";
                str_Upper += " <tr>";
                str_Upper += " <td align='left' valign='top' style='font-weight: bold;'>Efficiency(%) </td>";
                str_Upper += " <td align='right' valign='top' style='padding-right:2px'>" + ds.Tables[3].Rows[0]["Eff"].ToString() + "</td>";
                str_Upper += " </tr>";

                str_Upper += " <tr>";
                str_Upper += " <td align='left' valign='top' style='font-weight: bold;'>Per Minute Cost</td>";
                str_Upper += " <td align='right' valign='top' style='padding-right:2px' >" + ds.Tables[3].Rows[0]["Per_Min_Cost"].ToString() + "</td>";
                str_Upper += " </tr>";
                str_Upper += " <tr>";
                str_Upper += " <td align='left' valign='top' style='font-weight: bold;'>Prod. Remarks</td>";
                str_Upper += " <td align='right' valign='top' style='padding-right:2px'></td>";
                str_Upper += " </tr>";
                str_Upper += " </table>";
                str_Upper += " </td>";
                str_Upper += " </tr>";
                str_Upper += " </table>";
            }

            #endregion

            #region Middle Table
            string Styles = "", Colours = "", Prints = "", Stores = "", PONos = "", Countrys = "", msg = "";

            string str_Mid = "";
            if (ds.Tables[1].Rows.Count > 0)
            {
                str_Upper += " <tr  style='border-right-style: none !important'>";
                str_Upper += " <td style='text-decoration: underline; font-style: italic; font-weight: bold; font-size: medium'><u><b>Fabric Consumption</b></u></td>";
                str_Upper += " </tr>";

                str_Mid = " <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";

                str_Mid += " <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                str_Mid += " <td align='left' valign='top' style='font-weight: bold'>Fabric</td>";
                str_Mid += " <td align='left' valign='top' style='font-weight: bold;text-align:left'>Print</td>";
                str_Mid += " <td align='left' valign='top' style='font-weight: bold;text-align:left'>Colour</td>";
                str_Mid += " <td align='left' valign='top' style='font-weight: bold;text-align:center'>Quality</td>";
                str_Mid += " <td align='right' valign='top' style='font-weight: bold;text-align:center'>Width</td>";
                str_Mid += " <td align='center' valign='top' style='font-weight: bold;text-align:center'>Fabric Type</td>";
                str_Mid += " <td align='center' valign='top' style='font-weight: bold;text-align:center'>Cutting<br>Avg.</td>";
                str_Mid += " <td align='center' valign='top' style='font-weight: bold;text-align:center'>Cutting<br>Wst.</td>";
                str_Mid += " <td align='center' valign='top' style='font-weight: bold;text-align:center'>Cons<br>Unit</td>";
                str_Mid += " <td align='center' valign='top' style='font-weight: bold;text-align:center'>Purchase<br>Unit</td>";
                str_Mid += " <td align='center' valign='top' style='font-weight: bold;text-align:center'>Purchase<br>Type</td>";
                str_Mid += " <td align='center' valign='top' style='font-weight: bold;text-align:center'>Breakup</td>";
                str_Mid += " </tr>";


                int Count = ds.Tables[1].Rows.Count;
                for (int i = 0; i < Count; i++)
                {
                    str_Mid += "<tr>";
                    str_Mid += "<td align='left' valign='top'>" + ds.Tables[1].Rows[i]["FABRIC"].ToString() + " </td>";
                    str_Mid += "<td align='left' valign='top'>" + ds.Tables[1].Rows[i]["Print"].ToString() + " </td>";
                    str_Mid += "<td align='left' valign='top'>" + ds.Tables[1].Rows[i]["Color"].ToString() + " </td>";
                    str_Mid += "<td align='left' valign='top'>" + ds.Tables[1].Rows[i]["Quality"].ToString() + " </td>";
                    str_Mid += "<td align='right' valign='top'>" + ds.Tables[1].Rows[i]["width"].ToString() + " </td>";
                    str_Mid += "<td align='left' valign='top'>" + ds.Tables[1].Rows[i]["fabric_type"].ToString() + " </td>";
                    str_Mid += "<td align='right' valign='top'>" + ds.Tables[1].Rows[i]["cutting_avg"].ToString() + " </td>";
                    str_Mid += "<td align='right' valign='top'>" + ds.Tables[1].Rows[i]["cutting_wastage"].ToString() + " </td>";
                    str_Mid += "<td align='left' valign='top'>" + ds.Tables[1].Rows[i]["ConsUnit"].ToString() + " </td>";
                    str_Mid += "<td align='left' valign='top'>" + ds.Tables[1].Rows[i]["PurUnit"].ToString() + " </td>";
                    str_Mid += "<td align='left' valign='top'>" + ds.Tables[1].Rows[i]["Purchase_Type"].ToString() + " </td>";
                    // str_Mid += "<td align='left' valign='top'>" + ds.Tables[1].Rows[i]["SPLAttach"].ToString() + " </td>";


                    Styles = ds.Tables[1].Rows[i]["Styles"].ToString();
                    Colours = ds.Tables[1].Rows[i]["Colours"].ToString();
                    Prints = ds.Tables[1].Rows[i]["Prints"].ToString();
                    Stores = ds.Tables[1].Rows[i]["Stores"].ToString();
                    PONos = ds.Tables[1].Rows[i]["PONos"].ToString();
                    Countrys = ds.Tables[1].Rows[i]["Countrys"].ToString();

                    if (Styles != "" || Colours != "" || Prints != "" || Stores != "" || PONos != "" || Countrys != "")
                    {
                        msg = Styles;
                        if (msg == "")
                            msg = Colours;
                        else
                            msg = msg + (Colours == "" ? "" : ("<br/>" + Colours));

                        if (msg == "")
                            msg = Prints;
                        else
                            msg = msg + (Prints == "" ? "" : ("<br/>" + Prints));

                        if (msg == "")
                            msg = Stores;
                        else
                            msg = msg + (Stores == "" ? "" : ("<br/>" + Stores));

                        //if (msg == "")
                        //     msg = PONos;
                        // else
                        //     msg = msg + (PONos == "" ? "" : ("<br/>" + PONos));

                        if (msg == "")
                            msg = Countrys;
                        else
                            msg = msg + (Countrys == "" ? "" : ("<br/>" + Countrys));


                        str_Mid += "<td align='left' valign='top'  >" + msg + " </td>";
                        str_Mid += " </tr>";
                    }
                }

                //else
                //{
                //    str_Mid += "<tr>";
                //    str_Mid += "<td align='left' valign='top' colspan='11'> No Records Found.</td>";
                //    str_Mid += " </tr>";
                //}
                str_Mid += " </table>";
            }
            #endregion

            #region Lower Table
            string str_Lower = "";
            if (ds.Tables[2].Rows.Count > 0)
            {
                str_Lower = "<br><span style='text-decoration: underline; font-style: italic; font-weight: bold; font-size: medium'>Accessory Consumption</span><br>";
                str_Lower = " <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                str_Mid += " <tr style='border-bottom: 0;'>";
                str_Mid += " <td style='text-decoration: underline; font-style: italic; font-weight: bold; font-size: medium'><u><b>Accessory Consumption</b></u></td>";
                str_Mid += " </tr>";

                str_Lower += " <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                str_Lower += " <td align='left' valign='top' style='font-weight: bold'>Accessory</td>";
                str_Lower += " <td align='left' valign='top' style='font-weight: bold;text-align:left'>Type</td>";
                str_Lower += " <td align='left' valign='top' style='font-weight: bold;text-align:left'>Size</td>";
                str_Lower += " <td align='left' valign='top' style='font-weight: bold;text-align:center'>Colour</td>";
                str_Lower += " <td align='right' valign='top' style='font-weight: bold;text-align:center'>Cons</td>";
                str_Lower += " <td align='center' valign='top' style='font-weight: bold;text-align:center'>Cons On</td>";
                str_Lower += " <td align='center' valign='top' style='font-weight: bold;text-align:center'>Cons Unit </td>";
                str_Lower += " <td align='center' valign='top' style='font-weight: bold;text-align:center'>Purchase Unit</td>";
                str_Lower += " <td align='center' valign='top' style='font-weight: bold;text-align:center'>Required At</td>";
                str_Lower += " <td align='center' valign='top' style='font-weight: bold;text-align:center'>Purchase<br>Type</td>";
                str_Lower += " <td align='center' valign='top' style='font-weight: bold;text-align:center'>Breakup</td>";
                str_Lower += " </tr>";

                int Count = ds.Tables[2].Rows.Count;
                for (int i = 0; i < Count; i++)
                {
                    str_Lower += "<tr>";
                    str_Lower += "<td align='left' valign='top'>" + ds.Tables[2].Rows[i]["ACCESSORY"].ToString() + " </td>";
                    str_Lower += "<td align='left' valign='top'>" + ds.Tables[2].Rows[i]["AccType"].ToString() + " </td>";
                    str_Lower += "<td align='left' valign='top'>" + ds.Tables[2].Rows[i]["Size"].ToString() + " </td>";
                    str_Lower += "<td align='left' valign='top'>" + ds.Tables[2].Rows[i]["Color"].ToString() + " </td>";
                    str_Lower += "<td align='right' valign='top'>" + ds.Tables[2].Rows[i]["consumption"].ToString() + " </td>";
                    str_Lower += "<td align='left' valign='top'>" + ds.Tables[2].Rows[i]["consumption_on"].ToString() + " </td>";
                    str_Lower += "<td align='right' valign='top'>" + ds.Tables[2].Rows[i]["ConsUnit"].ToString() + " </td>";
                    str_Lower += "<td align='right' valign='top'>" + ds.Tables[2].Rows[i]["PurUnit"].ToString() + " </td>";
                    str_Lower += "<td align='left' valign='top'>" + ds.Tables[2].Rows[i]["required_for"].ToString() + " </td>";
                    str_Lower += "<td align='left' valign='top'>" + ds.Tables[2].Rows[i]["purchase_type"].ToString() + " </td>";


                    Styles = ds.Tables[2].Rows[i]["Styles"].ToString();
                    Colours = ds.Tables[2].Rows[i]["Colours"].ToString();
                    Prints = ds.Tables[2].Rows[i]["Prints"].ToString();
                    Stores = ds.Tables[2].Rows[i]["Stores"].ToString();
                    PONos = ds.Tables[2].Rows[i]["PONos"].ToString();
                    Countrys = ds.Tables[2].Rows[i]["Countrys"].ToString();

                    if (Styles != "" || Colours != "" || Prints != "" || Stores != "" || PONos != "" || Countrys != "")
                    {
                        msg = Styles;
                        if (msg == "")
                            msg = Colours;
                        else
                            msg = msg + (Colours == "" ? "" : ("<br/>" + Colours));

                        if (msg == "")
                            msg = Prints;
                        else
                            msg = msg + (Prints == "" ? "" : ("<br/>" + Prints));

                        if (msg == "")
                            msg = Stores;
                        else
                            msg = msg + (Stores == "" ? "" : ("<br/>" + Stores));

                        //   if (msg == "")
                        //       msg = PONos;
                        //    else
                        //       msg = msg + (PONos == "" ? "" : ("<br/>" + PONos));

                        if (msg == "")
                            msg = Countrys;
                        else
                            msg = msg + (Countrys == "" ? "" : ("<br/>" + Countrys));

                        // str_Lower += "<tr>";
                        // str_Lower += "<td align='left' valign='top'> </td>";
                        str_Lower += "<td align='left' valign='top' Colspan=10 >" + msg + " </td>";
                        str_Lower += " </tr>";
                    }

                }
            }

            #endregion
            Literal1.Text = str_Upper + "<br>" + str_Mid + "<br>" + str_Lower;

        }
        catch
        {
        }
    }
}