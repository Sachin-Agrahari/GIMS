using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Dashboard_OrderSummary : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
      //  string CompCode = Session["CookieConnection"].ToString();
        var ApiPort = "http://localhost:50229/api/";
        ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();

        var CompCode = "";
        if (Request.QueryString["CompCode"] != null)
            CompCode = Request.QueryString["CompCode"].ToString();

        var ReportType = "";
        if (Request.QueryString["ReportType"] != null)
            ReportType = Request.QueryString["ReportType"].ToString();

        var ReportGroup = "";
        if (Request.QueryString["ReportGroup"] != null)
            ReportGroup = Request.QueryString["ReportGroup"].ToString();

        var Status = "";
        if (Request.QueryString["Status"] != null)
            Status = Request.QueryString["Status"].ToString();

        var DelDateType = "";
        if (Request.QueryString["DelDateType"] != null)
            DelDateType = Request.QueryString["DelDateType"].ToString();

        var FromDate = "";
        if (Request.QueryString["FromDate"] != null)
            FromDate = Request.QueryString["FromDate"].ToString();

        var ToDate = "";
        if (Request.QueryString["ToDate"] != null)
            ToDate = Request.QueryString["ToDate"].ToString();

        var Buyer = "";
        if (Request.QueryString["Buyer"] != null)
            Buyer = Request.QueryString["Buyer"].ToString();

        var PDMerchant = "";
        if (Request.QueryString["PDMerchant"] != null)
            PDMerchant = Request.QueryString["PDMerchant"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + CompCode + "','" + ApiPort
            + "','" + ReportType + "','" + ReportGroup + "','" + Status + "','" + DelDateType + "','" + FromDate + "','" + ToDate + "','" + Buyer + "','" + PDMerchant + "');", true);
    }


    #region History Budgeting
    [WebMethod]
    public static string HistoryBudgeting(string Key_number, string Style)
    {
        DataTable dt = new DataTable();
        StringBuilder StrRep = new StringBuilder();
        string str = "";

        str = "Sp_GetStyle_History '" + Key_number + "','" + Style + "' ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        //   StrRep.Append("<span style='Font-size:13px;float:right;color:red'>* ( Included Fixed cost=11 )</span>");

        StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:100%' >");
        StrRep.Append("<thead>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<td style='font-weight:bold;text-align:Left;'> Date </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:Left;'> StyleNo </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:Left;'> EDP No# </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:Left;'> Qty </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:center;'>Fabric  </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:center;'>Ex-Factory </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:center;'>Ex-Country </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:center;'>Status </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:center;'>UserName </td>");
        StrRep.Append("</tr>");

        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");

        //  string  Qty = "";

        foreach (DataRow Row in dt.Rows)
        {
            StrRep.Append("<tr >");
            if (Row["RowNo"].ToString() == "1")
                StrRep.Append("<td style='text-align:Left;width:80px;' rowspan='" + Row["GroupNo"].ToString() + "' > " + Row["LogDate"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:Left;width:100px;'> " + Row["STYLENO"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:Left;width:100px;'> " + Row["EDP_NUmber"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:Left;width:50px;' > " + Row["Qty"].ToString() + " </td>");
            // if (Row["RowNo"].ToString() == "1")
            ///      StrRep.Append("<td style='text-align:Left;width:50px;' rowspan='" + Row["GroupNo"].ToString() + "' > " + Row["Qty"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;width:100px;'> " + Row["FABRIC"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;width:80px;'> " + Row["FIRST_DELIVERY_DATE"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;width:80px;'> " + Row["SECOND_DELIVERY_DATE"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;width:80px;'> " + Row["Status"].ToString() + " </td>");
            StrRep.Append("<td style='text-align:right;width:80px;'> " + Row["UserName"].ToString() + " </td>");
            StrRep.Append("</tr>");
        }

        StrRep.Append("</tbody>");
        StrRep.Append("</table>");

        return StrRep.ToString();

    }
    #endregion
}