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
using EntityClass;
using DataAccess;

public partial class ReportView_BuyerOrderVw : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserProfile"] == null || Session["CookieConnection"]==null)
            {
                Response.Redirect("../Default.aspx");
            }
            if (Convert.ToString(Request.QueryString["ID"]) != "")
            {
                BindBuyerOrder(Convert.ToString(Request.QueryString["ID"]));

                DataTable dtProc = GetProcess(Convert.ToString(Request.QueryString["ID"]));
                 if (dtProc.Rows.Count > 0)
                 {
                     for (int i = 0; i < dtProc.Rows.Count; i++)
                     {
                         if (Convert.ToString(dtProc.Rows[i]["PoProcessType"]) == "Cutting Order")
                         {
                             lblCuttingOrder.Text = Convert.ToString(dtProc.Rows[i]["Qty"]);
                         }
                     }
                 }
                 DataTable dt = TimeNAction.GetBOMDtls(Convert.ToString(Request.QueryString["ID"]));
                 imgCloth.ImageUrl = "~/TandAapproval/getBOMimg.aspx?id=" + dt.Rows[0]["SpecSheetID"].ToString() + "";
            }
        }
    }

    public void BindBuyerOrder(string KeyNo)
    {
        DataTable dtRPT = GetBOMDtlsRPT(KeyNo);
        if (dtRPT.Rows.Count > 0)
        {
            //GV__BOM.DataSource = dt;
            //GV__BOM.DataBind();
            string strBuyerOrder = "";
            double sum1 = 0, sum2 = 0, sum3 = 0, sum4 = 0;

            strBuyerOrder += "<table width='100%' border='1' cellspacing='0' cellpadding='5' bordercolor='#7e7e7e' style='font: normal 15px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            strBuyerOrder += "<tr style='background-color: #c0c0c0'><td colspan='8' align='center' style='font: bold 15px/25px Arial, Helvetica, sans-serif;'>Buyer Order</td></tr>";



            strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;font-size:14px;'><td align='left' valign='top' style='font-weight:bold'>Po No.</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Colour</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Qty</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Cut Qty</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Ex Factory</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Ex Country</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Ship Qty</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Bal Qty</td></tr>";

            for (int i = 0; i < dtRPT.Rows.Count; i++)
            {
                sum1 += Convert.ToDouble(Convert.ToString(dtRPT.Rows[i]["quantity"]) == "" ? 0 : dtRPT.Rows[i]["quantity"]);
                sum2 += Convert.ToDouble(Convert.ToString(dtRPT.Rows[i]["Cut_Ord_Qty"]) == "" ? 0 : dtRPT.Rows[i]["Cut_Ord_Qty"]);
                sum3 += Convert.ToDouble(Convert.ToString(dtRPT.Rows[i]["Shipped_Qty"]) == "" ? 0 : dtRPT.Rows[i]["Shipped_Qty"]);
                sum4 += Convert.ToDouble((Convert.ToString(dtRPT.Rows[i]["quantity"]) == "" ? 0 : Convert.ToDecimal(dtRPT.Rows[i]["quantity"])) - (Convert.ToString(dtRPT.Rows[i]["Shipped_Qty"]) == "" ? 0 : Convert.ToDecimal(dtRPT.Rows[i]["Shipped_Qty"])));

                strBuyerOrder += "<tr style='font-size:14px'><td align='left' valign='top'>" + dtRPT.Rows[i]["PONUmber"] + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + dtRPT.Rows[i]["colour"] + "</td>";
                strBuyerOrder += "<td align='right' valign='top'>" + dtRPT.Rows[i]["quantity"] + "</td>";
                strBuyerOrder += "<td align='right' valign='top'>" + dtRPT.Rows[i]["Cut_Ord_Qty"] + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + (Convert.ToString(dtRPT.Rows[i]["First_delivery_date"]) == "" ? " " : (Convert.ToDateTime(dtRPT.Rows[i]["First_delivery_date"]).ToString("dd-MMM"))) + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + (Convert.ToString(dtRPT.Rows[i]["SECOND_DELIVERY_DATE"]) == "" ? " " : (Convert.ToDateTime(dtRPT.Rows[i]["SECOND_DELIVERY_DATE"]).ToString("dd-MMM"))) + "</td>";
                strBuyerOrder += "<td align='right' valign='top'>" + dtRPT.Rows[i]["Shipped_Qty"] + "</td>";

                strBuyerOrder += "<td align='right' valign='top'>" + ((Convert.ToString(dtRPT.Rows[i]["quantity"]) == "" ? 0 : Convert.ToDecimal(dtRPT.Rows[i]["quantity"])) - (Convert.ToString(dtRPT.Rows[i]["Shipped_Qty"]) == "" ? 0 : Convert.ToDecimal(dtRPT.Rows[i]["Shipped_Qty"]))) + "</td></tr>";


            }
            strBuyerOrder += "<tr><td colspan='8'>&nbsp;</td></tr>";

            strBuyerOrder += "<tr style='font-size:15px'><td align='left' valign='top'><b>Total Qty</b></td>";
            strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
            strBuyerOrder += "<td align='right' valign='top'><b>" + sum1 + "</b></td>";
            strBuyerOrder += "<td align='right' valign='top'><b>" + sum2 + "</b></td>";
            strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
            strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
            strBuyerOrder += "<td align='right' valign='top'><b>" + sum3 + "</b></td>";
            strBuyerOrder += "<td align='right' valign='top'><b>" + sum4 + "</b></td></tr>";
            strBuyerOrder += "</table>";
            litBuyerOrder.Text = strBuyerOrder;

            lblCuttingRecv.Text = sum2.ToString();
        }
    }

    public static DataTable GetBOMDtlsRPT(string KeyNo)
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect = "select *," +
" CONVERT(nvarchar(20),First_delivery_date,103) as First_delivery_date1," +
" CONVERT(nvarchar(20),SECOND_DELIVERY_DATE,103) as SECOND_DELIVERY_DATE1" +
" from vwConsolidate_Export_OrderRPT where key_number = '" + KeyNo + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }

    public static DataTable GetProcess(string KeyNo)
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect = "select * from vwConsolidate_PROC where KeyNo = '" + KeyNo + "' order by id";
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
