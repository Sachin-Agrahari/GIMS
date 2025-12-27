using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShippedOrders_Report_MaterialAnalysis_MaterialAnalysisUC : System.Web.UI.UserControl
{
    Globle Gbl = new Globle();
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void BindReport(string FDate, string TDate, int Schedule, string Keys)
    {

        string str = string.Empty;
        DataTable dt = new DataTable();
        DataTable dtHeader = new DataTable();

        LblType.Text = (Schedule == 1 ? "Monthly" : (Schedule == 3 ? "Quarterly" : (Schedule == 6 ? "Half Yearly" : "Yearly") ));

        string ProStr = "OL_SP_MaterialAnalysis '" + FDate + "','" + TDate + "'," + Schedule + ",'" + Keys + "'";
        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, ProStr);

        LblFDate.Text = FDate;
        LblTodate.Text = TDate;

        dt = ds.Tables[0];
        dtHeader = ds.Tables[1];

        str = "  <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse; border-bottom: solid; border-top:solid; border-Left:solid;border-Right:solid'> ";


        str += " <tr> ";

        if (dt.Rows.Count <= 0)
        {
            str += " <td align='center' valign='Center' colspan=5>No Record Found</td> ";
            str += " </tr> ";
        }
        else
        {

            str += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></td> ";
            for (int head = 0; head < dtHeader.Rows.Count; head++)
            {
                str += " <td align='Center' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' colspan=3>" + dtHeader.Rows[head]["Item"].ToString() + "</td> ";

            }

            str += " </tr> ";


            str += " <tr> ";

            foreach (DataColumn c in dt.Columns)
            {
                if (c.ColumnName != "Buyer")
                {

                    str += " <td align='Right' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (c.ColumnName.Contains("Required") ? "Required" : (c.ColumnName.Contains("Received") ? "Received" : "Extra%")) + "</td> ";


                }
                else
                {
                    str += " <td align='Left' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + c.ColumnName + "</td> ";

                }
            }

            str += " </tr> ";


            for (int i = 0; i < dt.Rows.Count; i++)
            {

                str += " <tr> ";
                for (int j = 0; j < dt.Columns.Count; j++)
                {

                    if (j == 0)
                    {
                        str += " <td align='Left' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;width:250px'>" + dt.Rows[i][j] + "</td> ";
                    }
                    else
                    {
                        if (j > 3 && j % 3 == 1)
                        {
                          //  str += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:none;border-right:none;border-Left:solid;border-top:solid;'>" + (Gbl.ConvertToFloat(dt.Rows[i][j].ToString(), 2) == "0.00" ? "" : Gbl.ConvertToFloat(dt.Rows[i][j].ToString(), 2)) + "</td> ";
                            str += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-Left:solid;'>" + (dt.Rows[i][j].ToString() == "0.00" ? "" : dt.Rows[i][j].ToString()) + "</td> ";
                        }
                        else
                        {
                            str += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;'>" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ";
                        }

                    }

                }

                str += " </tr> ";
            }

        }
        str += "</table>";

        LtrMaterialAnalysis.Text = str;


    }

 
}