using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_BuyerOrder_Report_OrderHistory : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string Key_number = "", Style = "0";
        if (Request.QueryString["KeyNumber"] != null)
            Key_number = Request.QueryString["KeyNumber"].ToString();

        if (Request.QueryString["Style"] != null)
            Style = Request.QueryString["Style"].ToString();

        HistoryBudgeting(Key_number, Style);
    }

    public void HistoryBudgeting(string Key_number, string Style)
    {
        DataTable dt = new DataTable();
        StringBuilder StrRep = new StringBuilder();
        string str = "";

        str = "Sp_GetStyle_History_Test '" + Key_number + "','" + Style + "' ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        //   StrRep.Append("<span style='Font-size:13px;float:right;color:red'>* ( Included Fixed cost=11 )</span>");

        StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:100%' >");
        StrRep.Append("<thead>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<td style='font-weight:bold;text-align:Left;'> Update Date </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:Left;'> StyleNo </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:Left;'> EDP No# </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:right;'> Qty </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:right;'> Rate </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:center;'>Fabric  </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:center;'>Ex-Factory </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:center;'>Ex-Country </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:center;'>Status </td>");
        StrRep.Append("<td style='font-weight:bold;text-align:center;'>UserName </td>");
        StrRep.Append("</tr>");

        StrRep.Append("</thead>");
        StrRep.Append("<tbody>");

        //string LogDate = "", Qty = "";

        foreach (DataRow Row in dt.Rows)
        {
            if (
                (chkChange.Checked == true && (Row["Edp_Flag"].ToString() == "1" || Row["Qty_Flag"].ToString() == "1"
                    || Row["Fabric_Flag"].ToString() == "1" || Row["First_Delivery_Flag"].ToString() == "1"
                    || Row["Second_Delivery_Flag"].ToString() == "1" || Row["Status_Flag"].ToString() == "1"))
                || chkAll.Checked == true)
            {
                StrRep.Append("<tr >");
                if (Row["RowNo"].ToString() == "1")
                    StrRep.Append("<td style='text-align:Left;width:80px;' rowspan='" + Row["GroupNo"].ToString() + "' > " + Row["LogDate"].ToString() + " </td>");
                StrRep.Append("<td style='text-align:Left;width:100px;'> " + Row["STYLENO"].ToString() + " </td>");
                StrRep.Append("<td style='text-align:Left;width:100px;" + (Row["Edp_Flag"].ToString() == "1" ? "background-color: yellow;" : "") + "'> " + Row["EDP_NUmber"].ToString() + " </td>");

                StrRep.Append("<td style='text-align:right;width:50px;" + (Row["Qty_Flag"].ToString() == "1" ? "background-color: yellow;" : "") + "' > " + Row["Qty"].ToString() + " </td>");
                StrRep.Append("<td style='text-align:right;width:50px;" + (Row["Ord_rate_Flag"].ToString() == "1" ? "background-color: yellow;" : "") + "' > " + Row["Ord_rate"].ToString() + " </td>");
                // if (Row["RowNo"].ToString() == "1")
                ///      StrRep.Append("<td style='text-align:Left;width:50px;' rowspan='" + Row["GroupNo"].ToString() + "' > " + Row["Qty"].ToString() + " </td>");
                StrRep.Append("<td style='text-align:right;width:100px;" + (Row["Fabric_Flag"].ToString() == "1" ? "background-color: yellow;" : "") + "'> " + Row["FABRIC"].ToString() + " </td>");
                StrRep.Append("<td style='text-align:right;width:80px;" + (Row["First_Delivery_Flag"].ToString() == "1" ? "background-color: yellow;" : "") + "'> " + Row["FIRST_DELIVERY_DATE"].ToString() + " </td>");
                StrRep.Append("<td style='text-align:right;width:80px;" + (Row["Second_Delivery_Flag"].ToString() == "1" ? "background-color: yellow;" : "") + "'> " + Row["SECOND_DELIVERY_DATE"].ToString() + " </td>");
                StrRep.Append("<td style='text-align:right;width:80px;" + (Row["Status_Flag"].ToString() == "1" ? "background-color: yellow;" : "") + "'> " + Row["Status"].ToString() + " </td>");
                StrRep.Append("<td style='text-align:right;width:80px;'> " + Row["UserName"].ToString() + " </td>");
                StrRep.Append("</tr>");
            }

            if (Row["RowNo"].ToString() == Row["GroupNo"].ToString())
            {
                StrRep.Append("<tr >");
                StrRep.Append("<td style='font-weight:bold;text-align:Left;'>  </td>");
                StrRep.Append("<td style='font-weight:bold;text-align:Left;'>  </td>");
                StrRep.Append("<td style='font-weight:bold;text-align:Left;'> Total </td>");
                StrRep.Append("<td style='font-weight:bold;text-align:right;'> " + Row["TotalQty"].ToString() + "  </td>");
                StrRep.Append("<td style='font-weight:bold;text-align:center;'>  </td>");
                StrRep.Append("<td style='font-weight:bold;text-align:center;'>  </td>");
                StrRep.Append("<td style='font-weight:bold;text-align:center;'> </td>");
                StrRep.Append("<td style='font-weight:bold;text-align:center;'> </td>");
                StrRep.Append("<td style='font-weight:bold;text-align:center;'> </td>");
                StrRep.Append("<td style='font-weight:bold;text-align:center;'> </td>");
                StrRep.Append("</tr>");
            }
        }

        StrRep.Append("</tbody>");
        StrRep.Append("</table>");

        ltrReport.Text = StrRep.ToString();

    }

}