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

public partial class ExportOrder_report_StyleShip_Report_StyleShip_Status : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        string LoginCompCode = "", LoginCompname = "", LoginUserName = "", Company = "", Factory = "", SoftUserName = "", CompanyUnit = ""
        , PurchaseType = "2", compname = "", UserId = "0", MatType = "F", Style = "0", KeyNo = "", Buyer = "0", UserGroupPremises = "", UserProfile = "";

        if (Session["CookieConnection"] != null)
        {
            LoginCompCode = Session["CookieConnection"].ToString();
            LoginCompname = System.Net.Dns.GetHostName() + "-" + Request.UserHostAddress;
            Company = Session["CompanyID"].ToString();
            Factory = Session["PrmisesID"].ToString();
            SoftUserName = Session["LoginName"].ToString();
            LoginUserName = Environment.UserName;

            compname = Session["CompanyName"].ToString();
            CompanyUnit = Session["CompanyUnit"].ToString();
            UserId = Session["UID"].ToString();

            if (Request.QueryString["PurchaseType"] != null)
                PurchaseType = Request.QueryString["PurchaseType"].ToString();

            if (Request.QueryString["MatType"] != null)
                MatType = Request.QueryString["MatType"].ToString();

            if (Request.QueryString["Style"] != null)
                Style = Request.QueryString["Style"].ToString();

            if (Request.QueryString["KeyNo"] != null)
                KeyNo = Request.QueryString["KeyNo"].ToString();

            if (Request.QueryString["Buyer"] != null)
                Buyer = Request.QueryString["Buyer"].ToString();

            UserProfile = Session["UserProfile"].ToString();
            UserGroupPremises = Session["UserGroupPremises"].ToString().Replace("'", "");
        }


        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + LoginCompCode + "','" + LoginCompname
            + "','" + LoginUserName + "','" + Company + "' ,'" + Factory + "','" + SoftUserName + "' ,'" + PurchaseType
            + "' ,'" + UserId + "','" + MatType + "','" + compname + "' ,'" + CompanyUnit + "' ,'" + Style + "','" + KeyNo + "','" + Buyer
            + "','" + UserGroupPremises + "','" + UserProfile + "');", true);

    }

    #region Bind:Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CCommon[] BindPremises(string Compcode, string UserGroupPremises)
    {

        DataTable dt = new DataTable();
        List<CCommon> details = new List<CCommon>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strget = String.Empty;
            if (UserGroupPremises != null && UserGroupPremises != "")
                strget = "select  id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'  and id in (" + UserGroupPremises + ") order by [select] desc";
            else
                strget = "select  id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'   order by [select] desc";


            using (SqlCommand cmd = new SqlCommand(strget, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CCommon user = new CCommon();
                    user.DataId = dtrow["CompCode"].ToString();
                    user.DataValue = dtrow["PREMISES"].ToString();
                    details.Add(user);
                }
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Common Class
    public class CCommon
    {

        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion
    #region Method : BindReport

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string Units, string FromDate, string ToDate, string Premises, string BuyerId
        , string Brand, string Style, string KeyNumbers

        )
    {

        string str_CompCode = string.Empty;
        DataTable dt = new DataTable();
        try
        {
            string str = "";

            str = " Select PMT.Alias Buyer,S.Styleno,EOD.KEY_NUMBER,SD.invno,P.Ch_Ord_No,P.Ch_Ord_dt ";
            str += "  ,Sum(P.s1+P.s2+P.s3+P.s4+P.s5+P.s6+P.s7+P.s8+P.s9+P.s10+P.S11+P.S12+P.S13+P.S14+P.S15) Qty into #Prod ";
            str += " from Production P  ";
            str += "  Left Join SHP_DETAIL SD on P.id=SD.prod_ref_id ";
            str += " Left Join Export_Order_Detail EOD on P.keyNo=EOD.KEY_NUMBER and  (case when len(P.edpNo) =13 then Left(P.edpNo,10)  when len(P.edpNo) =14 then Left(P.edpNo,11) else P.edpNo end )=EOD.EDP_NUMBER  ";
            str += " Left Join Export_order EO on EOD.KEY_NUMBER=EO.KEY_NUMBER   ";
            str += " Left Join PTY_MT PMT on EO.BUYER_NAME=PMT.id ";
            str += "  Left Join Style S on EOD.Style=S.id ";
            str += "  Where P.party<>6269 and  P.Compcode='" + Premises + "' and P.Ch_ord_dt between '" + FromDate + "'  and '" + ToDate + "' and P.poProcessType=31 ";

            if (BuyerId != "" && BuyerId != "0")
                str += "  and EO.BUYER_NAME ='" + BuyerId + "' ";

            if (Brand != "" && Brand != "0")
                str += "  and EO.Brand ='" + Brand + "' ";

            if (Style != "" && Style != "0")
                str += "  and EOD.Style ='" + Style + "' ";

            if (KeyNumbers != "" && KeyNumbers != "0")
                str += "  and P.keyNo in(select item from dbo.split('" + KeyNumbers + "',',')) ";

            str += "  Group by EO.BUYER_NAME,PMT.Alias,S.Styleno,EOD.KEY_NUMBER,SD.invno,P.Ch_Ord_No,P.Ch_Ord_dt";
            str += " Order by  PMT.Alias ";

            str += " Select Buyer,StyleNO,KEY_Number ,STUFF(  ";
            str += " 									 (SELECT  DISTINCT  ', ' + invNo ";
            str += " 									   FROM #Prod P where P.StyleNO = #Prod.StyleNO and P.Key_number = #Prod.Key_number  ";

            str += " 									  FOR XML PATH (''))  ";
            str += " 									  , 1, 1, '')  ";
            str += " 				as  InvNo	 ";
            str += " ,STUFF( ";
            str += " 									 (SELECT  DISTINCT  ',' + P.Ch_ord_No ";
            str += " 									   FROM #Prod P where P.StyleNO = #Prod.StyleNO and P.Key_number = #Prod.Key_number ";

            str += " 									  FOR XML PATH ('')) ";
            str += " 									  , 1, 1, '') ";
            str += " 				as  Ch_ord_No ";
            str += " ,Sum(Qty) Qty,Convert(varchar,Max(Ch_Ord_dt),106) Ch_Ord_dt ";
            str += " from  #Prod ";
            str += " Group By Buyer,StyleNO,KEY_Number ";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        }
        catch
        {
        }
        return CreateShipmentReport(dt, "");

    }

    public static string CreateShipmentReport(DataTable dt, string ProdMerchant)
    {
        StringBuilder StrRep = new StringBuilder();



        StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");
        StrRep.Append("<thead>");
        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th colspan='13' style='Font-size:bold;font-size:15px;'>Shipment Status Report</h>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>S.No</h>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Buyer</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Style</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Key Number</th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Invoice# </th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Challan# </th>");
        StrRep.Append("<th style='text-align:left;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;min-width: 100px;'>Challan Date</th>");
        StrRep.Append("<th style='text-align:right;vertical-align:top;font-weight:bold;font-size:12px;padding-left:2px;'>Qty</th>");
        StrRep.Append("</tr>");
        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");

        int cnt = 0;
        string KeyNO = "";

        for (int i = 0; i < dt.Rows.Count; i++)
        {


            if (KeyNO != dt.Rows[i]["KEY_NUMBER"].ToString())
            {
                StrRep.Append("<tr style='height:25px;'>");
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;border-top: 1px;'>" + ++cnt + "</td>");
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["Buyer"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["Styleno"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["KEY_NUMBER"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["invno"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;border-top: 1px;'>" + dt.Rows[i]["Ch_Ord_No"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;border-top: 1px;min-width: 100px;'>" + dt.Rows[i]["Ch_Ord_dt"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;border-top: 1px;'>" + dt.Rows[i]["Qty"].ToString() + "</td>");
                KeyNO = dt.Rows[i]["KEY_NUMBER"].ToString();
            }
            else
            {
                StrRep.Append("<tr style='height:25px;'>");
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-left:2px;'></td>");
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'></td>");
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'></td>");
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'></td>");
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["invno"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;'>" + dt.Rows[i]["Ch_Ord_No"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:left;font-size:12px;padding-left:2px;min-width: 100px;'>" + dt.Rows[i]["Ch_Ord_dt"].ToString() + "</td>");
                StrRep.Append("<td  style='text-align:right;font-size:12px;padding-right:2px;'>" + dt.Rows[i]["Qty"].ToString() + "</td>");
            }
            StrRep.Append("</tr>");
        }
        StrRep.Append("</tbody>");

        StrRep.Append("</table>");

        return StrRep.ToString();
    }

    #endregion


}