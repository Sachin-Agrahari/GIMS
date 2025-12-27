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

public partial class ExportOrder_Report_BuyerOrder_Report_Default : System.Web.UI.Page
{
    GGWebService WService = new GGWebService();

    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        string LoginName = Session["LoginName"].ToString();
        string CompCode = Session["CookieConnection"].ToString();
        var ApiPort = "http://localhost:50229/api/";
        ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();

        var ReportGroup = "0";
        if (Request.QueryString["ReportGroup"] != null)
        {
            ReportGroup = Request.QueryString["ReportGroup"].ToString();
        }

        var ExCountryEnable = 0;
        DataTable dtt = WService.GetPermissions("BUYER ORDER REPORTS", LoginName);

        DataView Dv = dtt.DefaultView;
        Dv.RowFilter = " PermissionName = 'EXCOUNTRY' ";
        if (Dv.Count > 0)
        {
            ExCountryEnable = 1;
        }

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + CompCode + "','" + ApiPort + "','" + ReportGroup + "','" + LoginName + "'," + ExCountryEnable + ");", true);
    }

    #endregion
    #region Bind Drop Down
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindPremises()
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            //Select 0 id,'' PREMISES,'' CompCode union All
            str = "  select id,PREMISES PREMISES,RTRIM(LTRIM(PREMISES)) CompCode from Premises where Work_Prod = 'Y' Or id = 59   Order by PREMISES ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataID = dtrow["CompCode"].ToString();
                Common.DataValue = dtrow["PREMISES"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindDivision(string Buyers)
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = " Select ID,Division from Division   where Buyer in(select item from dbo.Split('" + Buyers + "',','))";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),

                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataID = dtrow["ID"].ToString();
                Common.DataValue = dtrow["Division"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindSeason()
    {
        List<CCommon> details = new List<CCommon>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            DataSet ds = new DataSet();
            str = "Select id DataId,season DataValue from season where season<>'' Order by Season";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),

                         CommandType.Text, str);
            foreach (DataRow dtrow in ds.Tables[0].Rows)
            {
                CCommon Common = new CCommon();
                Common.DataID = dtrow["DataId"].ToString();
                Common.DataValue = dtrow["DataValue"].ToString();

                details.Add(Common);
            }

        }
        return details.ToArray();
    }

    public class CCommon
    {
        public string DataID { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
    #region Worst Code Here
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string ReportType, string ReportGroup, string Premises, string Buyers, string Fromdate, string ToDate, string Status
        , string Segment, string Brand, string Division, string SMerchandiser, string ProdMerchandiser)
    {

        return "";
    }
    #endregion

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