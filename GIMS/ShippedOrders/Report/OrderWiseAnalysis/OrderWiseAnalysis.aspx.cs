using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShippedOrders_Report_OrderWiseAnalysis_OrderWiseAnalysis : System.Web.UI.Page
{
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            TxtFromDate.Text = DateTime.Now.AddDays(-20).ToString("dd-MMM-yyyy");
            TxtToDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            HFDate.Value = TxtFromDate.Text;
            HTdate.Value = TxtToDate.Text;
            // HKeys.Value = "14-3168,14-3225";

            BindReport();
        }
    }
    #endregion

    #region BindReport
    public void BindReport()
    {

        int Schedule = int.Parse(DDLSchedule.SelectedValue);
        int RepType = int.Parse(DDLReportType.SelectedValue);

        string str = string.Empty;
        DataTable dt = new DataTable();
        DataTable dtHeader = new DataTable();

        LblType.Text = (Schedule == 1 ? "Monthly" : (Schedule == 3 ? "Quarterly" : (Schedule == 6 ? "Half Yearly" : "Yearly")));

        string ProStr = "OL_SPOrderWiseanalysis '" + HFDate.Value + "','" + HTdate.Value + "'," + Schedule + ",'" + HKeys.Value + "'," + RepType + "";
        //string ProStr = "OL_SPOrderWiseanalysis '" + HFDate.Value + "','" + HTdate.Value + "'," + Schedule + ",'" + HKeys.Value + "'";

        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, ProStr);

        LblFDate.Text = HFDate.Value;
        LblTodate.Text = HTdate.Value;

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
                str += " <td align='Center' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' colspan=6>" + dtHeader.Rows[head]["Item"].ToString() + "</td> ";
            }

            str += " </tr> ";


            str += " <tr> ";
            string FooterTot = string.Empty;
            decimal OrdQty = 0;
            decimal CutQty = 0;
            decimal ShippQty = 0;
            decimal Extra = 0;

            foreach (DataColumn c in dt.Columns)
            {
                if (c.ColumnName != "HeadName" && !c.ColumnName.Contains("Keys"))
                {
                    //str += " <td align='Right' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (c.ColumnName.Contains("Required") ? "PO Qty" : (c.ColumnName.Contains("Received") ? "Received" : "Extra%")) + "</td> ";

                    str += " <td align='Right' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (c.ColumnName.Contains("OrderQty") ? "Order Qty" : c.ColumnName.Contains("cutting") ? "Cut Qty" : c.ColumnName.Contains("Shipped") ? "Shipped Qty" : c.ColumnName.Contains("orderShipp") ? "Order to Ship %" : c.ColumnName.Contains("CutShipp") ? "Cut to Shipp" : c.ColumnName.Contains("Extra") ? "Extra cut %" : "") + "</td> ";

                    decimal TotOrdQty = Convert.ToDecimal(dt.Compute("sum(" + c.ColumnName + ")", ""));

                    if (c.ColumnName.Contains("OrderQty"))
                    {
                        FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + TotOrdQty + "</td> ";
                        OrdQty = TotOrdQty;
                    }
                    else if (c.ColumnName.Contains("cutting"))
                    {
                        FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + TotOrdQty + "</td> ";
                        CutQty = TotOrdQty;
                    }
                    else if (c.ColumnName.Contains("Shipped"))
                    {
                        FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + TotOrdQty + "</td> ";
                        ShippQty = TotOrdQty;
                    }
                    else if (c.ColumnName.Contains("Extra"))
                    {
                        FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + TotOrdQty + "</td> ";
                        Extra = TotOrdQty;
                    }


                    else if (c.ColumnName.Contains("orderShipp"))
                    {
                        FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + Math.Round((ShippQty * 100) / OrdQty, 2) + "</td> ";
                    }
                    else if (c.ColumnName.Contains("CutShipp"))
                    {
                        FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + Math.Round((ShippQty * 100) / CutQty, 2) + "</td> ";
                    }

                }
                else if (!c.ColumnName.Contains("Keys"))
                {
                    //str += " <td align='Left' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + c.ColumnName + "</td> ";
                    str += " <td align='Left' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (RepType == 1 ? "Buyer" : RepType == 2 ? "Premises" : "Merchat") + "</td> ";

                }
            }

            str += " </tr> ";

            int cnt = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {


                str += " <tr> ";
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    if (dt.Columns[j].ColumnName.Contains("Keys"))
                        continue;

                    if (j == 0)
                    {

                        str += " <td align='Left' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;width:250px'>" + dt.Rows[i][j] + "</td> ";
                    }
                    else if ((j + 1) % 7 == 0)
                    {
                        string key = dt.Rows[i][j + 1].ToString();
                        string URL_Req = "javascript:window.open('../Fab_Sum_After_Shipped/Fab_SumAfterCutting.aspx?Key_Number=" + key + "";
                        string URL_PODetail = "javascript:window.open('../../../TandAapproval/POStatusPopUp.aspx?Key_Number=" + key + "&Type=F";
                        string URL_ShippData = "javascript:window.open('../../../../ShippedOrders/Report/Fab_FinalExcel/Default.aspx?Key_Number=" + key + "&Type=F&DataType=1";

                        str += " <td align='right'  style='font-family:Calibri;border-Right:solid;width:10px'> ";
                        str += " <ul id='menu-bar' >  <li style='height:0px;Padding-right:0 !important;text-align:right'> <a href='#'>" + (dt.Rows[i][j].ToString() == "0.00" ? "" : dt.Rows[i][j].ToString()) + " </a> ";
                        str += " <ul style='Background:#f2ecec;position:absolute;color:#0c0808; width:100px;border-radius: 10px;' > ";
                        str += " <li style='text-align:left'><u><a   herf=\"#\"    onClick=\"" + URL_PODetail + "','myPoDet +" + cnt + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> PO Detail </a> </u></li> ";
                        str += " <li style='text-align:left'><u><a  herf=\"#\"    onClick=\"" + URL_Req + "','mywiFabDetail +" + cnt + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> Fabric Detail </a></u> </li> ";
                        str += " <li style='text-align:left'><u><a  herf=\"#\"    onClick=\"" + URL_ShippData + "','mywiFabDetail +" + cnt + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> Style Detail </a></u> </li> ";
                        str += " </ul>";
                        str += " </li>";
                        str += " </ul></td>";


                        //str += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;'>" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ";
                    }
                    else
                    {
                        str += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;'>" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ";
                    }



                    cnt++;

                }

                str += " </tr> ";
            }

            str += " <tr>  <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>Total</td> " + FooterTot + " </tr> ";


        }
        str += "</table>";
        LtrOrderAnalysis.Text = str;


    }
    #endregion

    #region Shedule Change Event
    protected void DDLSchedule_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindReport();
    }
    #endregion
    #region Report Type change
    protected void DDLReportType_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindReport();
    }
    #endregion
    #region Date change event
    protected void TxtFromDate_TextChanged(object sender, EventArgs e)
    {

        HFDate.Value = TxtFromDate.Text;
        HTdate.Value = TxtToDate.Text;

        BindReport();
    }
    protected void TxtToDate_TextChanged(object sender, EventArgs e)
    {
        HFDate.Value = TxtFromDate.Text;
        HTdate.Value = TxtToDate.Text;
        BindReport();
    }
    #endregion

}