using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Controls_GraphDetailUC : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!Page.IsPostBack)
        {
            try
            {
            }
            catch
            {
            }
        }

    }

    public void BindGrid(DataTable dt, int TailorEff, int SewCost, int PerPCSCost)
    {
        try
        {
            //SqlParameter[] paramsToStore = new SqlParameter[3];

            //paramsToStore[0] = new SqlParameter("@DDate", SqlDbType.VarChar);
            //paramsToStore[0].Size = 500;
            //paramsToStore[0].Value = Date;
            //paramsToStore[1] = new SqlParameter("@Depart", SqlDbType.VarChar);
            //paramsToStore[1].Size = 15;
            //paramsToStore[1].Value = Dept;
            //paramsToStore[2] = new SqlParameter("@CompCode", SqlDbType.VarChar);
            //paramsToStore[2].Size = 15;
            //paramsToStore[2].Value = Premises;

            //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_SelectTailorSummary", paramsToStore).Tables[0];

            string str = "";
            int NoOfLines = Convert.ToInt32(dt.Rows[0]["NoOfLine"]);
            if (dt.Rows.Count > 0)
            {
                str = str + "<table width='210px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                str = str + " <tr> <td  colspan='3' style='background-color: #c0c0c0; border-bottom: solid 2px #000000'><table width='100%'> <tr><td style='background-color: #c0c0c0; '> <span style='text-align::left;font-weight: bold;'>" + dt.Rows[0]["CompCode"].ToString() + "</span><span style='text-align::right;font-style: italic;'> - " + NoOfLines.ToString() + " Lines </span> </td></tr></table></td></tr>";
                int Total = 0;
                int Tailor = 0;
                int Helper = 0;
                int Checker = 0;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    Total = Total + Convert.ToInt32(dt.Rows[i]["E_Count"]);
                    if (dt.Rows[i]["Costing_Category"].ToString() == "TAILOR")
                        Tailor = Convert.ToInt32(dt.Rows[i]["E_Count"]);
                    else if (dt.Rows[i]["Costing_Category"].ToString() == "HELPER")
                        Helper = Convert.ToInt32(dt.Rows[i]["E_Count"]);
                    else if (dt.Rows[i]["Costing_Category"].ToString() == "CHECKER")
                        Checker = Convert.ToInt32(dt.Rows[i]["E_Count"]);
                    str = str + "<tr>";
                    str = str + "<td colspan='2' align='left' valign='top' style=';padding-left:3px'>" + dt.Rows[i]["Costing_Category"].ToString() + "</td>";
                    str = str + "<td align='right' valign='top' style=';padding-right:3px'>" + dt.Rows[i]["E_Count"].ToString() + "</td>";
                    str = str + "</tr>";
                }
                str = str + "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                str = str + "<td colspan='2' align='left' valign='top' style='font-weight: bold;padding-left:3px'>Total</td>";
                str = str + "<td align='right' valign='top' style='font-weight: bold;padding-right:3px'>" + Total + "</td>";
                str = str + "</tr>";
                str = str + "<tr  style='background-color: #c0c0c0;'>";
                str = str + "<td colspan='2' align='left' valign='top' style='font-weight: bold;padding-left:3px'>Tailor Hour Eff %</td>";
                str = str + "<td align='right' valign='top' style='font-weight: bold;padding-right:3px'>" + TailorEff.ToString() + "</td>";
                str = str + "</tr>";
                str = str + "<tr style='background-color: #c0c0c0;'>";
                str = str + "<td colspan='2' align='left' valign='top' style='padding-left:3px'>Sewing Cost</td>";
                str = str + "<td align='right' valign='top' style=' padding-right:3px'>" + SewCost.ToString() + "</td>";
                str = str + "</tr>";
                str = str + "<tr  >";
                str = str + "<td colspan='2' align='left' valign='top' style=' padding-left:3px'>Avg. Cost per pcs</td>";
                str = str + "<td align='right' valign='top' style=' padding-right:3px'>" + PerPCSCost + "</td>";
                str = str + "</tr>";
                str = str + "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000' >";
                str = str + "<td align='center' valign='top' style='font-weight: bold;padding-left:3px'><span style='text-align::left;font-weight: normal;'>Tailor</span><br/>" + Tailor / NoOfLines + "</td>";
                str = str + "<td align='center' valign='top' style='font-weight: bold;padding-left:3px'><span style='text-align::left;font-weight: normal;'>Helper</span><br/>" + Helper / NoOfLines + "</td>";
                str = str + "<td align='center' valign='top' style='font-weight: bold;padding-left:3px'><span style='text-align::left;font-weight: normal;'>Checker</span><br/>" + Checker / NoOfLines + "</td>";
                str = str + "</tr>";
                str = str + "</table>";
            }
            else
            {
                str = str + "<table  width='210px'  border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                str = str + "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                str = str + "<td>No Record Found.</td>";
                str = str + "</tr>";
                str = str + "</table>";
            }
            Literal1.Text = str;
        }
        catch
        {
            string str = "";
            str = str + "<table  width='210px'  border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            str = str + "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
            str = str + "<td>No Record Found.</td>";
            str = str + "</tr>";
            str = str + "</table>";
            Literal1.Text = str;
        }
    }
}