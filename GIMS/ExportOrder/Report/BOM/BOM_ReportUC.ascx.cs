using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_BOM_BOM_ReportUC : System.Web.UI.UserControl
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
            str = "sp_SelectConsumptionReport '" + Key_Number + "','" + CompCode + "','" + MatType + "' ";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            #region Upper Table
            string str_Upper = "";

            str_Upper = " <table width='100%'>";
            //str_Upper += " <tr>";
            //str_Upper += " <td align='left' valign='top' style='font-weight: bold; font-size:large'><u>Consumption Report</u></td>";
            //str_Upper += " </tr>";
            str_Upper += " <tr>";
            str_Upper += " <td align='left' valign='top'><b>Buyer :-</b>" + ds.Tables[0].Rows[0]["Alias"].ToString() + "</td>";
            str_Upper += " <td align='left' valign='top'><b>Style:-</b> " + ds.Tables[0].Rows[0]["StyleNo"].ToString() + "</td>";
            str_Upper += " </tr>";
            str_Upper += " <tr>";
            str_Upper += " <td align='left' valign='top'><b>Key Number :- </b>" + Key_Number + "</td>";
            str_Upper += " <td align='left' valign='top'><b>Description :-</b>" + ds.Tables[0].Rows[0]["Desc"].ToString() + "</td>";
            str_Upper += " <td align='left' valign='top' ><b>Costing  Reference :-</b>" + ds.Tables[0].Rows[0]["CostingRefNo"].ToString() + "</td>";
            str_Upper += " </tr>";
            str_Upper += " </table>";


            #endregion

            #region Middle Table

            //  string str_Mid = "<span style='text-decoration: underline; font-style: italic; font-weight: bold; font-size: medium'>Fabric Consumption</span><br>";

            //  string str_Mid = " <table width='100%' border='0' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";



            string str_Mid = " <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            str_Upper += " <tr  style='border-right-style: none !important'>";
            str_Upper += " <td style='text-decoration: underline; font-style: italic; font-weight: bold; font-size: medium'><u><b>Fabric Consumption</b></u></td>";
            str_Upper += " </tr>";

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
            str_Mid += " </tr>";

            if (ds.Tables[1].Rows.Count > 0)
            {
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
                    str_Mid += " </tr>";
                }
            }
            else
            {
                str_Mid += "<tr>";
                str_Mid += "<td align='left' valign='top' colspan='11'> No Records Found.</td>";
                str_Mid += " </tr>";
            }
            str_Mid += " </table>";
            #endregion

            #region Lower Table
            string str_Lower = "<br><span style='text-decoration: underline; font-style: italic; font-weight: bold; font-size: medium'>Accessory Consumption</span><br>";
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
            str_Lower += " </tr>";

            if (ds.Tables[2].Rows.Count > 0)
            {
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
                    str_Lower += " </tr>";
                }
            }
            else
            {
                str_Lower += "<tr>";
                str_Lower += "<td align='left' valign='top' colspan='10'> No Records Found.</td>";
                str_Lower += " </tr>";
            }
            #endregion
            Literal1.Text = str_Upper + "<br>" + str_Mid + "<br>" + str_Lower;

        }
        catch
        {
        }
    }
}