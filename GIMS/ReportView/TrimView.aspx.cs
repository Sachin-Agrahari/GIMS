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

public partial class ReportView_TrimView : System.Web.UI.Page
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
                BindTrim(Convert.ToString(Request.QueryString["ID"]));
            }
        }
    }
    private void BindTrim(string KeyID)
    {
        //***************************Start Trim Status ******************

        DataTable dttrim = GetTrimStatus(Convert.ToString(KeyID));
        if (dttrim.Rows.Count > 0)
        {
            //GV__BOM.DataSource = dt;
            //GV__BOM.DataBind();
            string strBuyerOrder = "";
            strBuyerOrder += "<table width='100%' border='1' cellspacing='0' cellpadding='5' bordercolor='#7e7e7e' style='font: normal 15px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            strBuyerOrder += "<tr style='background-color: #c0c0c0'><td colspan='10' align='center' style='font: bold 15px/25px Arial, Helvetica, sans-serif;'>Trims Status</td></tr>";

            strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;font-weight:bold;font-size:14px;'><td align='left' valign='top'>Accessory</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Type</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Colour</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Req Raised</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Req Data</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Order Qty</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Recd Qty</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Bal Qty</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Supp. Del.Dt.</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>End Date</td></tr>";

            for (int i = 0; i < dttrim.Rows.Count; i++)
            {

                strBuyerOrder += "<tr style='font-size:14px'><td width='16%' align='left' valign='top'>" + dttrim.Rows[i]["Accessory"] + "</td>";
                strBuyerOrder += "<td width='12%' align='left' valign='top'>" + dttrim.Rows[i]["Type"] + "</td>";
                strBuyerOrder += "<td width='12%' align='left' valign='top'>" + dttrim.Rows[i]["Colour"] + "</td>";
                strBuyerOrder += "<td width='12%' align='right' valign='top'>" + Math.Round(Convert.ToDecimal(Convert.ToString(dttrim.Rows[i]["Req_Qty"]) == "" ? 0 : dttrim.Rows[i]["Req_Qty"]), 2) + "</td>";
                strBuyerOrder += "<td width='12%' align='left' valign='top'>" + (Convert.ToString(dttrim.Rows[i]["Req_Date"]) == "" ? " " : (Convert.ToDateTime(dttrim.Rows[i]["Req_Date"]).ToString("dd-MMM"))) + "</td>";
                strBuyerOrder += "<td width='12%' align='right' valign='top'>" + Math.Round(Convert.ToDecimal(Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : dttrim.Rows[i]["Po_Qty"]), 2) + "</td>";
                strBuyerOrder += "<td width='12%' align='right' valign='top'>" + Math.Round(Convert.ToDecimal(Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : dttrim.Rows[i]["Rec_Qty"]), 2) + "</td>";


                
                if (((Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Rec_Qty"])) - (Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Po_Qty"]))) > 0)
                {
                    strBuyerOrder += "<td width='12%' align='right' valign='top'><b>+" + Math.Round(Convert.ToDecimal((Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Rec_Qty"])) - (Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Po_Qty"]))), 2) + "</b></td>";
                }
                else if (((Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Rec_Qty"])) - (Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Po_Qty"]))) < 0)
                {
                    strBuyerOrder += "<td width='12%' align='right' valign='top'>" + Math.Round(Convert.ToDecimal((Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Po_Qty"])) - (Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Rec_Qty"]))), 2) + "</td>";
                }
                else
                {
                    strBuyerOrder += "<td width='12%' align='left' valign='top'>&nbsp;</td>";
                }

                if (((Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Rec_Qty"])) - (Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Po_Qty"]))) >= 0)
                {
                    strBuyerOrder += "<td width='12%' align='center' valign='top'>INH</td>";
                }
                else
                {
                    strBuyerOrder += "<td width='12%' align='center' valign='top'>" + (Convert.ToString(dttrim.Rows[i]["Del_Date"]) == "" ? " " : (Convert.ToDateTime(dttrim.Rows[i]["Del_Date"]).ToString("dd-MMM"))) + "</td>";
                }

                if (Convert.ToString(dttrim.Rows[i]["NuDel_Date"]) != "")
                {
                    if (Convert.ToDateTime(dttrim.Rows[i]["NuDel_Date"]) > System.DateTime.Now)
                    {
                        strBuyerOrder += "<td style='color:Red'>" + (Convert.ToString(dttrim.Rows[i]["NuDel_Date"]) == "" ? " " : (Convert.ToDateTime(dttrim.Rows[i]["NuDel_Date"]).ToString("dd-MMM"))) + "</td></tr>";
                    }
                    else
                    {
                        strBuyerOrder += "<td>&nbsp;</td></tr>";
                    }
                }

            }
            strBuyerOrder += "</table>";
            litTrimStatus.Text = strBuyerOrder;
        }

        //**************************End Trim Status **********************
    }
    public static DataTable GetTrimStatus(string KeyNo)
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect = "select *,CONVERT(nvarchar(10),Del_Date,103) as Del_Date," +
" CONVERT(nvarchar(10),NuDel_Date,103) as NuDel_Date " +
" from Vw_Merchant_Accessory_239 where Key_number = '" + KeyNo + "'";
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
