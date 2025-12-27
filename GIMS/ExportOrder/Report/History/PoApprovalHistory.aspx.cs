using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_History_POApprovalHistory : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var KeyNo = "";
        var Accessory = "";
        var MatType = "";
        var Process = "";

        if (Request.QueryString["KeyNo"] != null)
        {
            KeyNo = Request.QueryString["KeyNo"].ToString();
        }
        if (Request.QueryString["Accessory"] != null)
        {
            Accessory = Request.QueryString["Accessory"].ToString();
        }
        if (Request.QueryString["MatType"] != null)
        {
            MatType = Request.QueryString["MatType"].ToString();
        }
        string str = " ";

        string strReport = " ";
        DataTable dt;


        str = "Sp_POHistory '" + KeyNo + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

        strReport = "  <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif;max-width: 900px; '> ";
        strReport += "<tr> ";
        strReport += "<th style='padding-left: 2px;border-color:black;font-weight: bold;text-align:left' > Item  </th> ";
        strReport += "<th style='padding-left: 2px;border-color:black;font-weight: bold;text-align:left' > PO No  </th> ";        
        strReport += "<th style='padding-left: 2px;border-color:black;font-weight: bold;text-align:left' > PO Date </th> ";
        strReport += "<th style='padding-right: 2px;border-color:black;font-weight: bold;text-align:left' > Status </th> ";
        strReport += "<th style='padding-left: 2px;border-color:black;font-weight: bold;text-align:left' >   </th> ";
        strReport += "<th style='padding-left: 2px;border-color:black;font-weight: bold;text-align:left' > DTTM  </th> ";
        strReport += "<th style='padding-left: 2px;border-color:black;font-weight: bold;text-align:left' > Remark  </th> ";        
        strReport += "</tr> ";

        var MatName = "";
        var Mattype = "";
        foreach (DataRow row in dt.Rows)
        {
            if(row["Mattype"].ToString() != Mattype)
            {
                strReport += "<tr> ";
                strReport += "<td style='padding-left: 2px;text-align:center;font-weight: bold;' colspan='7' > " + row["Mattype"].ToString() + " </td> ";
                strReport += "</tr> ";
                Mattype = row["Mattype"].ToString();
            }
            strReport += "<tr> ";
            strReport += "<td style='padding-left: 2px;text-align:left' > " + row["ACCESSORY"].ToString() + " </td> ";
            strReport += "<td style='padding-left: 2px;text-align:left' > " + row["po_no"].ToString() + " </td> ";
            strReport += "<td style='padding-left: 2px;text-align:left' > " + row["Po_date"].ToString() + " </td> ";
            strReport += "<td style='padding-left: 2px;text-align:left' > " + row["Status"].ToString() + " </td> ";
            strReport += "<td style='padding-left: 2px;text-align:left' > " + row["BUD_UNLOCK_USER"].ToString() + " </td> ";
            strReport += "<td style='padding-left: 2px;text-align:left' > " + row["Bud_Unlock_DTTM"].ToString() + " </td> ";
            strReport += "<td style='padding-left: 2px;text-align:left' > " + row["UNCLOCKREMARK"].ToString() + " </td> ";

            strReport += "</tr> ";
        }
        strReport += "</table> ";


        //}

        ltrReport.Text = strReport;
    }
}