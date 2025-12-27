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

public partial class Production_Report_LinePlan_CosasperPlan : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["Key_Number"] != null)
        {
            BindReport(Request.QueryString["Key_Number"].ToString());
        }

    }
    void BindReport(string KeyNo)
    {
        string str = " Select top 1 Tran_No,Rate,Tran_SUserName,Convert(varchar,Tran_Date,106) Tran_Date ";
        str += "	from Export_Bom_Accessory_log  where KEY_NUMBER =  '" + KeyNo + "' and Accessory = 857  ";
        str += " Group by Tran_No,Rate,Tran_SUserName,Convert(varchar,Tran_Date,106)  ";
        str += " Having MIN(isnull(Budget_Lock,0)) = 0 and  Max(isnull(Budget_Lock,0)) = 1 ";
        str += " Order by 1 desc  ";
        DataTable Dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        StringBuilder StrRep = new StringBuilder();
        StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:300px;' >");
        StrRep.Append("<thead>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<th style='text-align:left;'> Date </th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text' > <div><span> IE Target </div></span></th>");
        StrRep.Append("<th style='text-align:right;' class='vertical-text'> <div><span> User Name </div></span></th>");
        StrRep.Append("</tr>");
        StrRep.Append("</thead>");

        StrRep.Append("<tbody>");

        string Style = "";
        foreach (DataRow row in Dt.Rows)
        {
            StrRep.Append("<tr>");
            StrRep.Append("<td style='text-align:Left;border-top: 1px;' class='details-control' >" + row["Tran_Date"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + row["Rate"].ToString() + "</td>");
            StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + row["Tran_SUserName"].ToString() + "</td>");
            StrRep.Append("</tr>");
        }
        StrRep.Append("</tbody>");
        StrRep.Append("</table>");

        LtReport.Text = StrRep.ToString();
    }


    //void BindReport(string KeyNo)
    //{
    //    string str = "OL_SPGetCostDetail '" + KeyNo + "'";
    //    DataTable Dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[1];

    //    StringBuilder StrRep = new StringBuilder();
    //    StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:600px;' >");
    //    StrRep.Append("<thead>");

    //    StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
    //    StrRep.Append("<th style='text-align:Center;'> Plan Date </th>");
    //    StrRep.Append("<th style='text-align:right;' class='vertical-text' > <div><span> Hours </div></span></th>");
    //    StrRep.Append("<th style='text-align:right;' class='vertical-text'> <div><span> OP</div></span></th>");
    //    StrRep.Append("<th style='text-align:right;' class='vertical-text'> <div><span> Line No</div></span></th>");
    //    StrRep.Append("<th style='text-align:right;' class='vertical-text'> <div><span> Plan Qty</div></span></th>");
    //    StrRep.Append("<th style='text-align:right;'class='vertical-text' > <div><span> Cost</div></span></th>");
    //    StrRep.Append("</tr>");
    //    StrRep.Append("</thead>");

    //    StrRep.Append("<tbody>");

    //    string Style = "";
    //    foreach (DataRow row in Dt.Rows)
    //    {
    //        StrRep.Append("<tr>");
    //        StrRep.Append("<td style='text-align:Left;border-top: 1px;' class='details-control' >" + row["PlanDate"].ToString() + "</td>");
    //        StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + row["No_OF_Hours"].ToString() + "</td>");
    //        StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + row["No_Of_Operator"].ToString() + "</td>");
    //        StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + row["lineNo"].ToString() + "</td>");
    //        StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + row["PlanQty"].ToString() + "</td>");
    //        StrRep.Append("<td style='text-align:right;border-top: 1px;' class='details-control' >" + row["Cost"].ToString() + "</td>");
    //        StrRep.Append("</tr>");
    //    }
    //    StrRep.Append("</tbody>");
    //    StrRep.Append("</table>");

    //    LtReport.Text = StrRep.ToString();
    //}

}