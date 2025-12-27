using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_POSummary_PoStatus_New : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string ReportType = "0";
        if (Request.QueryString["ReportType"] != null)
            ReportType = Request.QueryString["ReportType"].ToString();

        string UserProfile = Session["UserProfile"].ToString().ToUpper();

        string CompCode = Session["CookieConnection"].ToString();
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "CommonLoad('" + CompCode + "','" + ReportType + "','" + UserProfile + "');", true);
    }
    #region Bind:Requisition  Summary

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReqSummary(string Req_No, string StyleId, string Compcode, string KeyNo)
    {
        DataTable dt = new DataTable();
        string str = "Sp_PO_StatusSummary_Test '" + KeyNo + "'";

        // string str = "SP_ReqSummary";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        StringBuilder st = new StringBuilder();

        st.AppendLine("  <table id='Tblmain'  border='0' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='width: 97%;font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse; '> ");
        st.AppendLine("<thead>");

        st.AppendLine("<tr id='TRHeader' style='Display:none'>");
        st.AppendLine("<th align='center' colspan='12' style='font-weight:bold;font-size:15px;'>PO Status Summary</th>");
        st.AppendLine("</tr> ");

        st.AppendLine(" <tr style='background-color: #C0C0C0;border-bottom: 2px solid #000;' class='tablehead'> ");
        st.AppendLine("<th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;min-width:250px; width=300px' ></th>");
        st.AppendLine("<th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;min-width:200px; width=200px' >Item</th>");
        st.AppendLine("<th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' >Sub Item</th>");
        st.AppendLine("<th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black; width=60px' >Process</th>");
        st.AppendLine("<th align='left' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;min-width:20px; width=220px' >Party Name</th>");
        st.AppendLine("<th align='center' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black; width:60px'>OrderNO/<br/>Date/Del.Date</th>");
        st.AppendLine("<th align='right' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' >Rate</th>");
        st.AppendLine("<th align='right' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' >PO Qty</th>");
        st.AppendLine("<th align='Center' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black;' >Receiving </th>");
        st.AppendLine("<th align='Center' valign='Center' style='font-weight: bold;border-Top:1px solid black;border-Bottom:1px solid black;border-Left:1px solid black;border-right:1px solid black; width:40px' >Issue Grey/<br/>Process</th>");
        st.AppendLine("</tr> ");

        st.AppendLine("</thead> <tbody>");

        str = " Select * from ViewStyleCostPrint where KEY_NUMBER  ='" + KeyNo + "'";
        DataTable dtStyle = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        string MainProcess = "", MainReqNO = "", MainItem = "", MainUOM = "", MainParty = "", MainImgId = "";
        int CountReqNoSpan = 0, CountProcessSpan = 0, CountItemSpan = 0, CountUOMSpan = 0, Countparty = 0, CountStyleDetSpan = 0;

        for (int k = 0; k < dt.Rows.Count; k++)
        {
            //st.AppendLine("<tr> ");
            //st.AppendLine("<td style='border: 1px solid black;'>" + MainParty + "</td>");
            //st.AppendLine("<td style='border: 1px solid black;'>" + MainParty + "</td>");
            //st.AppendLine("<td style='border: 1px solid black;'>" + MainParty + "</td>");
            //st.AppendLine("<td style='border: 1px solid black;'>" + MainParty + "</td>");
            //st.AppendLine("<td style='border: 1px solid black;'>" + MainParty + "</td>");
            //st.AppendLine("<td style='border: 1px solid black;'>" + MainParty + "</td>");
            //st.AppendLine("<td style='border: 1px solid black;'>" + MainParty + "</td>");
            //st.AppendLine("<td style='border: 1px solid black;'>" + MainParty + "</td>");
            //st.AppendLine("<td style='border: 1px solid black;'>" + MainParty + "</td>");
            //st.AppendLine("<td style='border: 1px solid black;'>" + MainParty + "</td>");

            string ImgId = dtStyle.Rows[0]["SpecSheetID"].ToString();
            if (MainImgId != ImgId || ImgId == "")
            {
                st.Replace("StyleDetSpan", "rowspan='" + CountStyleDetSpan + "'");
                CountStyleDetSpan = 0;

                st.AppendLine("<td style='border: 1px solid black;' StyleDetSpan><table style='font-size:10px;' cellspacing='0' cellpadding='0'> ");              

                st.AppendLine("<tr>");
                if (ImgId == "" || ImgId == "0")
                {

                    st.AppendLine("<td style='Padding-right:10px;'> <img alt='Garment Image' style='height: 130px;width:100px;' src='/images/NoImageAvailable.jpg'  /></td> ");
                }
                else
                {
                    st.AppendLine("<td style='Padding-right:10px;'> <img alt='Garment Image' style='height: 130px;width:100px;' src='/ImageGenerator/getBOMimg.aspx?id=" + ImgId + "'  /></td> ");
                }

                st.AppendLine("<td style='width: 264px;'> <table style='font-size:10px;' cellspacing='0' cellpadding='0'> ");
                st.AppendLine("<tr>");
                st.AppendLine("<td> <span style='color: #0099cc'>" + dtStyle.Rows[0]["PMerchant"].ToString() + "</span>");
                st.AppendLine("'/ <span style='color: Blue'>" + dtStyle.Rows[0]["SMerchant"].ToString() + "</span></td> ");
                st.AppendLine("<tr>");

                st.AppendLine("<tr>");
                st.AppendLine("<td> <span style='font-weight:bold'>Buyer Name :</span>" + dtStyle.Rows[0]["BuyerAlias"].ToString() + "</td> ");
                st.AppendLine("<tr>");

                st.AppendLine("<tr>");
                st.AppendLine("<td><span style='font-weight:bold'>Brand :</span> " + dtStyle.Rows[0]["Brand"].ToString() + "</td> ");
                st.AppendLine("<tr>");

                st.AppendLine("<tr>");
                st.AppendLine("<td> <span style='font-weight:bold'>Style No:</span>" + dtStyle.Rows[0]["StyleNo"].ToString() + "</td> ");
                st.AppendLine("<tr>");

                st.AppendLine("<tr>");
                st.AppendLine("<td> <span style='font-weight:bold'>Key Number:</span> " + dtStyle.Rows[0]["KEY_NUMBER"].ToString() + "</td> ");
                st.AppendLine("<tr>");

                st.AppendLine("<tr>");
                st.AppendLine("<td> <span style='font-weight:bold'>Desc:</span> " + dtStyle.Rows[0]["long_description"].ToString() + "</td> ");
                st.AppendLine("<tr>");

                st.AppendLine("<tr>");
                st.AppendLine("<td> <span style='font-weight:bold'>Ord / Cut:</span> " + dtStyle.Rows[0]["Quantity"].ToString() + "");
                st.AppendLine("  /" + dtStyle.Rows[0]["CuttingQty"].ToString() + "</td> ");
                st.AppendLine("<tr>");

                st.AppendLine("<tr>");
                st.AppendLine("<td> <span style='font-weight:bold'> Ship / Shipped Dt:</span> " + dtStyle.Rows[0]["ShippedQty"].ToString() + " ");
                st.AppendLine("/" + dtStyle.Rows[0]["Final_Ship_Date"].ToString() + "</td> ");

                st.AppendLine("<tr>");

                st.AppendLine("<tr>");
                st.AppendLine("<td> <span style='font-weight:bold'>Del:</span> " + dtStyle.Rows[0]["DDate"].ToString() + " </td> ");
                st.AppendLine("<tr>");

                st.AppendLine("<tr>");
                st.AppendLine("<td> <span style='color: #0099cc'>" + dtStyle.Rows[0]["CompCode"].ToString() + "</span> ");
                st.AppendLine("<span style='color: blue'>" + dtStyle.Rows[0]["pREMISES"].ToString() + "</span> </td> ");
                st.AppendLine("<tr>");

                st.AppendLine("</table>");

                st.AppendLine("</table></td>");

            }
            else
            {
                st.AppendLine("<td style='border: 1px solid black;display:none'></td>");
            }


            if (MainItem != dt.Rows[k]["Item"].ToString())
            {
                st.Replace("ItemSpan", "rowspan='" + CountItemSpan + "'");
                CountItemSpan = 0;
                st.AppendLine("<td style='border: 1px solid black;' ItemSpan>" + dt.Rows[k]["Item"].ToString() + "</td>");
            }
            else
            {
                st.AppendLine("<td style='border: 1px solid black;display:none'></td>");
            }

            st.AppendLine("<td style='border: 1px solid black;'>" + (dt.Rows[k]["Req_Process"].ToString().Contains("Re-Process") ? "" : dt.Rows[k]["SubItem"].ToString()) + "</td>");

            if (MainProcess != dt.Rows[k]["Req_Process"].ToString())
            {
                st.Replace("ProcessSpan", "rowspan='" + CountProcessSpan + "'");
                CountProcessSpan = 0;

                st.AppendLine("<td style='border: 1px solid black;' ProcessSpan>" + dt.Rows[k]["Req_Process"].ToString() + "</td>");            }
            else
            {
                st.AppendLine("<td style='border: 1px solid black;display:none'></td>");
            }


            if (MainParty != dt.Rows[k]["Req_Party"].ToString())
            {
                st.Replace("PartySpan", "rowspan='" + Countparty + "'");
                Countparty = 0;
                st.AppendLine("<td style='border: 1px solid black;' PartySpan>" + dt.Rows[k]["Req_Party"].ToString() + "</td>");
            }
            else
            {
                st.AppendLine("<td style='border: 1px solid black;display:none'></td>");
            }

            string Path = "/Reports/PrintReport.aspx?ChallanNo=" + dt.Rows[k]["Po_No"].ToString() + "&MatType=F&Compcode=" + dt.Rows[k]["PO_CompCode"].ToString() + "&ReportName=PO_Fab&Option=0&RepType=F&PreviewType=1&ReportType=Purchase Copy&POType=BO";
            string URL_EmpDetail = "javascript:window.open('" + Path;

            st.AppendLine("<td style='border: 1px solid black;text-align:left'>" + (dt.Rows[k]["Req_Process"].ToString().Contains("Re-Process") ? "" : "<u><a herf=\"#\" onClick=\"" + URL_EmpDetail + "','mywi2ndow','width=650,height=600,scrollbars=1')\"> " + dt.Rows[k]["Po_No"].ToString() + " </a></u> <br/>" + dt.Rows[k]["Po_Date"].ToString() + "<br/>" + dt.Rows[k]["Del_Date"].ToString()) + "</td>");
            st.AppendLine("<td style='border: 1px solid black;text-align:right'>" + (dt.Rows[k]["Req_Process"].ToString().Contains("Re-Process") ? "" : dt.Rows[k]["PO_rate"].ToString()) + "</td>");
            st.AppendLine("<td style='border: 1px solid black;text-align:right'>" +(dt.Rows[k]["Req_Process"].ToString().Contains("Re-Process") ? "" :  dt.Rows[k]["POQty"].ToString()) + "</td>");
            st.AppendLine("<td style='border: 1px solid black;text-align:left'><table class='CTable' border='1'>" + dt.Rows[k]["RecDet"].ToString() + "</table></td>");
            st.AppendLine("<td style='border: 1px solid black;text-align:left'><table class='CTable' border='1'>" + dt.Rows[k]["IssueDet"].ToString() + "</table></td>");

            CountReqNoSpan += 1;
            CountItemSpan += 1;
            CountProcessSpan += 1;
            CountUOMSpan += 1;
            Countparty += 1;
            CountStyleDetSpan += 1;

            MainItem = dt.Rows[k]["Item"].ToString();
            MainReqNO = dt.Rows[k]["Req_No"].ToString();
            MainProcess = dt.Rows[k]["Req_Process"].ToString();
            MainUOM = dt.Rows[k]["Units"].ToString();
            MainParty = dt.Rows[k]["Req_Party"].ToString();
            MainImgId = ImgId;


            st.AppendLine(" </tr>");

        }

        st.Replace("ReqnoSpan", "rowspan='" + CountReqNoSpan + "'");
        st.Replace("ItemSpan", "rowspan='" + CountItemSpan + "'");
        st.Replace("ProcessSpan", "rowspan='" + CountProcessSpan + "'");
        st.Replace("UOMSpan", "rowspan='" + CountUOMSpan + "'");
        st.Replace("PartySpan", "rowspan='" + Countparty + "'");
        st.Replace("StyleDetSpan", "rowspan='" + CountStyleDetSpan + "'");

        st.AppendLine("</tbody> </table>");

        return st.ToString();
    }
    #endregion
}