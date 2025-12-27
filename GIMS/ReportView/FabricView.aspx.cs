using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Microsoft.ApplicationBlocks.Data;
using System.IO;

public partial class ReportView_FabricView : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserProfile"] == null || Session["CookieConnection"] == null)
            {
                Response.Redirect("../Default.aspx");
            }
            if (Convert.ToString(Request.QueryString["ID"]) != "")
            {
                BindFabric(Convert.ToString(Request.QueryString["ID"]));
            }
        }
    }
    public void BindFabric(string KeyNo)
    {
        //**************************Start Fabric Status ****************
        DataTable dt1 = GetFabricStatus(KeyNo);
        if (dt1.Rows.Count > 0)
        {
            string strBuyerOrder = "";
            strBuyerOrder += "<table width='100%' border='1' cellspacing='2' cellpadding='5' bordercolor='#7e7e7e' style='font: normal 15px Arial, Helvetica, sans-serif; border-collapse: collapse;' id='tblFabric'>";
            strBuyerOrder += "<tr style='background-color: #c0c0c0'><td colspan='8' align='center' style='font: bold 15px/25px Arial, Helvetica, sans-serif;'>Fabric Status </td></tr>";

            strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;font-size:14px;'><td align='left' valign='top' width='30%' style='font-weight:bold'>Supplier</td>";
            strBuyerOrder += "<td align='left' valign='top' width='17%' style='font-weight:bold'>Fabric / Type</td>";
            strBuyerOrder += "<td align='left' valign='top'  width='13%' style='font-weight:bold'>Qlty / Colour</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Req Raised</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Order Qty</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Recd Qty</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Bal Qty</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Supp. Del.Dt.</td></tr>";

            for (int i = 0; i < dt1.Rows.Count; i++)
            {
                strBuyerOrder += "<tr style='font-size:14px'><td rowspan='2' width='30%' align='left' valign='top'>" + dt1.Rows[i]["Vendor"] + "<br><span style='text-align:right'><b>Avg :</b>" + dt1.Rows[i]["Cutting_Avg"] + "</span></td>";
                strBuyerOrder += "<td width='17%' align='left' valign='top'>" + dt1.Rows[i]["Fabric"] + "</td>";
                strBuyerOrder += "<td width='13%' align='left' valign='top'>" + dt1.Rows[i]["Quality"] + "</td>";
                strBuyerOrder += "<td align='right' valign='top'>" + dt1.Rows[i]["Req_Qty"] + "</td>";
                strBuyerOrder += "<td align='right' valign='top'>" + dt1.Rows[i]["Ordered_Qty"] + "</td>";
                strBuyerOrder += "<td align='right' valign='top'>" + Math.Round(Convert.ToDecimal(Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : dt1.Rows[i]["Rec_Qty"]), 2) + "</td>";
                if (((Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"])) - (Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"]))) > 0)
                {
                    strBuyerOrder += "<td align='right' valign='top'><b>+" + Math.Round(Convert.ToDecimal((Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"])) - (Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"]))), 2) + "</b></td>";
                }
                else if (((Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"])) - (Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"]))) < 0)
                {
                    strBuyerOrder += "<td align='right' valign='top'>" + Math.Round(Convert.ToDecimal((Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"])) - (Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"]))), 2) + "</td>";
                }
                else
                {
                    strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                }

                if (((Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"])) - (Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"]))) >= 0)
                {
                    strBuyerOrder += "<td align='center' valign='top'>INH</td></tr>";
                }
                else
                {
                    strBuyerOrder += "<td align='center' valign='top'>" + (Convert.ToString(dt1.Rows[i]["Del_Date"]) == "" ? " " : (Convert.ToDateTime(dt1.Rows[i]["Del_Date"]).ToString("dd-MMM"))) + "</td></tr>";
                }

                strBuyerOrder += "<tr><td>" + dt1.Rows[i]["Fabric_type"] + "</td>";
                strBuyerOrder += "<td colspan='5' >" + dt1.Rows[i]["Colour"] + " " + dt1.Rows[i]["P_Print"] + "</td>";
                if (Convert.ToString(dt1.Rows[i]["NuDel_Date"]) != "")
                {
                    if (Convert.ToDateTime(dt1.Rows[i]["NuDel_Date"]) > System.DateTime.Now)
                    {
                        strBuyerOrder += "<td style='color:Red'>" + (Convert.ToString(dt1.Rows[i]["NuDel_Date"]) == "" ? " " : (Convert.ToDateTime(dt1.Rows[i]["NuDel_Date"]).ToString("dd-MMM"))) + "</td></tr>";
                    }
                    else
                    {
                        strBuyerOrder += "<td>&nbsp;</td></tr>";
                    }
                }
            }
            strBuyerOrder += "</table>";
            litFabricStatus.Text = strBuyerOrder;

        }
        //******************************End Fabric Status ******************
    }
    public static DataTable GetFabricStatus(string KeyNo)
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect = "select *,CONVERT(nvarchar(10),Del_Date,103) as Del_Date," +
" CONVERT(nvarchar(10),NuDel_Date,103) as NuDel_Date " +
" from Vw_Merchant_Fabric_QQ_REQ_225 where Key_number = '" + KeyNo + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }
    protected void btnExpertToExcelAll_Click(object sender, EventArgs e)
    {
        string attachment = "attachment; filename=Export.xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        StringWriter sw = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(sw);
        tblReport.RenderControl(htw);
        Response.Write(sw.ToString());
        Response.End();
    }
}
