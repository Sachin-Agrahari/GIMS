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

public partial class ExportOrder_Report_BuyerLibReport_Default : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        string MatType = "F";
        if (Request.QueryString["MatType"] != null)
            MatType = Request.QueryString["MatType"].ToString();

        string ReportType = "";
        if (Request.QueryString["ReportType"] != null)
            ReportType = Request.QueryString["ReportType"].ToString();

        string Lib_Type = "";
        if (Request.QueryString["Lib_Type"] != null)
            Lib_Type = Request.QueryString["Lib_Type"].ToString();

        string KeyNo = "";
        if (Request.QueryString["KeyNo"] != null)
            KeyNo = Request.QueryString["KeyNo"].ToString();

        string Export = "0";
        string UserProfile = Session["UserProfile"].ToString().ToUpper();

        GGWebService WService = new GGWebService();
        DataTable dtt = new DataTable();
        dtt = WService.GetPermissions("LIABILITY REPORT", Session["LoginName"].ToString());

        DataView Dv = dtt.DefaultView;
        Dv.RowFilter = " PermissionName = 'LIABILITY EXPORT' ";
        if (Dv.Count > 0)
            Export = "1";

        string BuyerID = "0";
        string StyleIDs = "0";

        string str = " Select BuyerId, Key_number, STRING_AGG(StyleID, ',') AS StyleIDs from VW_FR_SubStyle where Key_number = '" + KeyNo + "' Group by BuyerId,Key_number ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow row in dt.Rows)
        {
            BuyerID = row["BuyerId"].ToString();
            StyleIDs = row["StyleIDs"].ToString();
        }

        string CompCode = Session["CookieConnection"].ToString();
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "CommonLoad('" + CompCode + "','" + MatType + "','"
            + UserProfile + "','" + Export + "','" + ReportType + "','" + Lib_Type + "','" + KeyNo + "');", true);
    }

    #region Bind Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CParty[] BindPremises()
    {
        // string Search = "";
        DataTable dt = new DataTable();
        List<CParty> details = new List<CParty>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {

            string str = "select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode from Premises where Work_Prod = 'Y' Order by id ";
            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dtrow in dt.Rows)
                {
                    CParty Party = new CParty();
                    Party.DataID = dtrow["CompCode"].ToString();
                    Party.DataValue = dtrow["PREMISES"].ToString();

                    details.Add(Party);
                }
            }
        }
        return details.ToArray();
    }
    public class CParty
    {
        public string DataID { get; set; }
        public string DataValue { get; set; }
    }
    #endregion

    #region Bind Buyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CParty[] BindBuyer(string MatType)
    {
        // string Search = "";
        DataTable dt = new DataTable();
        List<CParty> details = new List<CParty>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";
            if (MatType == "A")
            {
                str = "Select * from PTY_MT where id in ( ";
                str += "Select buyer From Req_Acc       where(lIB_QTY) > 0 Group by buyer  ";
                str += ") Order by Alias  ";
            }
            else
            {
                str = "Select * from PTY_MT where id in ( ";
                str += "Select buyer From Req_fab       where(lIB_QTY) > 0 Group by buyer  ";
                str += ") Order by Alias  ";
            }
            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dtrow in dt.Rows)
                {
                    CParty Party = new CParty();
                    Party.DataID = dtrow["id"].ToString();
                    Party.DataValue = dtrow["Alias"].ToString();

                    details.Add(Party);
                }
            }
        }
        return details.ToArray();
    }
    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string FromDate, string ToDate, string Premises, string BuyerId, string Style, string KeyNumbers
        , string ReportType, string MatType, string Lib_Type, string MKeyno)
    {
        string str = " Sp_BuyerLib_Report '" + Premises + "','" + BuyerId + "','" + Style + "','" + KeyNumbers
            + "','" + FromDate + "','" + ToDate + "','" + ReportType + "','" + MatType + "','" + Lib_Type + "','" + MKeyno + "'";
        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        if (MatType == "A")
            str = AccReport(ds.Tables[0], Lib_Type);
        if (MatType == "F")
            str = FabReport(ds.Tables[0], Lib_Type);

        return str;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string FabReport(DataTable dt, string Lib_Type)
    {
        StringBuilder StrRep = new StringBuilder();

        StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");
        StrRep.Append("<thead>");
        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        if (Lib_Type.ToUpper() == "Merchant".ToUpper())
            StrRep.Append("<th colspan='18' style='Font-size:bold;font-size:15px;'>LIABILITY REPORT(MERCHANT)</th>");
        else
            StrRep.Append("<th colspan='17' style='Font-size:bold;font-size:15px;'>LIABILITY REPORT</th>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>S.No</h>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Buyer</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Style</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Key Number</th>");
        if (Lib_Type.ToUpper() == "Merchant".ToUpper())
            StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Lib. Merchant</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Fabric </th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Print </th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Colour </th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Quality </th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Process </th>");

        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Lib. Date </th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Unit </th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;'>Lib. Req. Qty</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;'>Lib. Grn Qty</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;'>Lib. Issue Qty</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;'>Lib. Amount</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Currency</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;'>Lib. Entry DTTM</th>");
        StrRep.Append("</tr>");
        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");

        int cnt = 0;
        //  string KeyNO = "";

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr style='height:25px;'>");
            StrRep.Append("<td  style='text-align:right;font-size:10px;padding-right:2px;border-top: 1px;'>" + ++cnt + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["Buyer"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["Styleno"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["KEY_NUMBER"].ToString() + "</td>");

            if (Lib_Type.ToUpper() == "Merchant".ToUpper())
                StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["Lib_Merchant"].ToString() + "</td>");

            StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["FABRIC"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["PrintName"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["ColourName"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["QUALITY"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["Process"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["lib_date"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["UNITS"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:10px;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["Req_Lib_Qty"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:10px;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["Grn_Lib_Qty"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:10px;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["Issue_Lib_Qty"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:10px;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["Grn_Lib_Amount"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["Currency"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:10px;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["Lib_Entry_DTTM"].ToString() + "</td>");
            StrRep.Append("</tr>");
        }
        StrRep.Append("</tbody>");

        StrRep.Append("</table>");

        return StrRep.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string AccReport(DataTable dt, string Lib_Type)
    {
        StringBuilder StrRep = new StringBuilder();

        StrRep.Append("<table id='Tblmain' border='1' cellspacing='2' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");
        StrRep.Append("<thead>");
        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        if (Lib_Type.ToUpper() == "Merchant".ToUpper())
            StrRep.Append("<th colspan='18' style='Font-size:bold;font-size:15px;'>LIABILITY REPORT(MERCHANT)</th>");
        else
            StrRep.Append("<th colspan='17' style='Font-size:bold;font-size:15px;'>LIABILITY REPORT</th>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>S.No</h>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Buyer</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Style</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Key Number</th>");
        if (Lib_Type.ToUpper() == "Merchant".ToUpper())
            StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Lib. Merchant</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Accessory </th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Type </th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Size </th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Colour </th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Lib. Date </th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Unit </th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;'>Lib. Req. Qty</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;'>Lib. Grn Qty</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;'>Lib. Issue Qty</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;'>Lib. Amount</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Currency</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-right:2px;'>Lib. Entry DTTM</th>");
        StrRep.Append("</tr>");
        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");

        int cnt = 0;
        // string KeyNO = "";

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr style='height:25px;'>");
            StrRep.Append("<td  style='text-align:right;font-size:10px;padding-left:2px;padding-right:2px;border-top: 1px;'>" + ++cnt + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["Buyer"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["Styleno"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["KEY_NUMBER"].ToString() + "</td>");
            if (Lib_Type.ToUpper() == "Merchant".ToUpper())
                StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["Lib_Merchant"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["ACCESSORY"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["TYPE"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["ColourName"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["SIZEs"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["lib_date"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["UNITS"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:10px;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["Req_Lib_Qty"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:10px;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["Grn_Lib_Qty"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:10px;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["Issue_Lib_Qty"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:10px;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["Grn_Lib_Amount"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:10px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["Currency"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:10px;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["Lib_Entry_DTTM"].ToString() + "</td>");
            StrRep.Append("</tr>");
        }
        StrRep.Append("</tbody>");

        StrRep.Append("</table>");

        return StrRep.ToString();
    }

}
