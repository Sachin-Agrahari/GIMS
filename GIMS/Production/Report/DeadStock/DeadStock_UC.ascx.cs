using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Report_DeadStock_DeadStock_UC : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //string KeyNumber = "14-3003";
        //string Compcode="GG236";
        //string MatType = "";
        //BindReport(KeyNumber, Compcode, MatType);
    }

    public void BindReport(string key_number,string comp_code,string Mat_Type)
    {

        string RepName = "Dead Stock Report";
        ReportHeader_UC1.BindReportHeader(comp_code, RepName);

        string str = "Ol_SP_DeadStock '" + key_number + "','" + Mat_Type + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        string str_Upper = string.Empty;

        str_Upper += " <table width='900px'  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;border-radius: 10px'>";
        str_Upper += " <tr>";
        str_Upper += " <td align='left' valign='top' width='150px' style='font-weight: bold;font-size:13px;padding-left:5px;padding-right:5px'>Buyer</td>";
        str_Upper += " <td align='left' valign='top' style='font-weight: bold;font-size:13px;padding-left:5px;padding-right:5px' >Style</td>";

        str_Upper += " <td align='left' valign='top' width='80px'style='font-weight: bold;font-size:13px;padding-left:5px;padding-right:5px'>Key Number</td>";
        str_Upper += " <td align='left' valign='top' style='font-weight: bold;font-size:13px;padding-left:5px;padding-right:5px'>Material Name</td>";       


        str_Upper += " <td align='left' valign='top' style='font-weight: bold; font-size:13px; padding-left:5px;padding-right:5px'>Process</td>";
        str_Upper += " <td align='left' valign='top' style='font-weight: bold;font-size:13px;padding-left:5px;padding-right:5px'>Unit</td>";
        str_Upper += " <td align='left' valign='top' width=80px' style='font-weight: bold;font-size:13px;padding-left:5px;padding-right:5px'>Dead Stock</td>";
        str_Upper += " <td align='left' valign='top' style='font-weight: bold;font-size:13px;padding-left:5px;padding-right:5px'>Rate</td>";
        str_Upper += " <td align='left' valign='top' style='font-weight: bold;font-size:13px;padding-left:5px;padding-right:5px'>Amount</td>";
        str_Upper += " </tr>";
        if (dt.Rows.Count > 0)
        {
            DataTable Dfilter = dt.DefaultView.ToTable(true, "materialtype");

            for (int k = 0; k < Dfilter.Rows.Count; k++)
            {
                string GroupItem = Dfilter.Rows[k]["materialtype"].ToString();
                DataView dv = dt.DefaultView;
                dv.RowFilter = "materialtype='" + GroupItem + "' ";
                DataTable dtt = dv.ToTable();

                str_Upper += " <tr style='height:20px'>";
                if (GroupItem.Trim().ToUpper() == "A")
                    str_Upper += " <td align='left' valign='Center' colspan=9 style='font-weight: bold;padding-left:5px'>Accessory</td>";
                if (GroupItem.Trim().ToUpper() == "F")
                    str_Upper += " <td align='left' valign='Center' colspan=9 style='font-weight: bold;padding-left:5px;'>Fabric</td>";
                str_Upper += " </tr>";

                for (int i = 0; i < dtt.Rows.Count; i++)
                {
                    str_Upper += " <tr>";
                    str_Upper += " <td align='left' valign='Center' width='200px' Style='padding-left:5px;padding-right:5px'>" + dtt.Rows[i]["Buyer"].ToString() + "</td>";
                    str_Upper += " <td align='left' valign='Center' Style='padding-left:5px;padding-right:5px'>" + dtt.Rows[i]["StyleNo"].ToString() + "</td>";
                    str_Upper += " <td align='left' valign='Center' Style='padding-left:5px;padding-right:5px'>" + dtt.Rows[i]["Key_Number"].ToString() + "</td>";
                    str_Upper += " <td align='left' valign='top' Style='padding-left:5px;padding-right:5px'>" + dtt.Rows[i]["Item"].ToString() + "</td>";                    

                    str_Upper += " <td align='left' valign='Center' Style='padding-left:5px'>" + dtt.Rows[i]["Process"].ToString() + "</td>";
                    str_Upper += " <td align='left' valign='Center' Style='padding-left:5px'>" + dtt.Rows[i]["Pur_UOM"].ToString() + "</td>";
                    str_Upper += " <td align='right' valign='Center' Style='padding-right:5px;padding-right:5px'>" + dtt.Rows[i]["Transfer_Qty"].ToString() + "</td>";
                    str_Upper += " <td align='right' valign='Center' Style='padding-right:5px'>" + dtt.Rows[i]["Rate"].ToString() + "</td>";
                    str_Upper += " <td align='right' valign='Center' Style='padding-right:5px'>" + dtt.Rows[i]["Amount"].ToString() + "</td>";
                    str_Upper += " </tr>";
                }
            }
        }
        else
        {
            str_Upper += " <tr>";
            str_Upper += " <td align='left' valign='top' colspan=9>No Record Found</td>";
            str_Upper += " </tr>";
        }
        str_Upper += " </table>";
        Literal1.Text = str_Upper;
    }
}