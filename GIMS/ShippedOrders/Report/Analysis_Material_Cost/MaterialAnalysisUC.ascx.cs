using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShippedOrders_Report_MaterialCost_MaterialAnalysis_MaterialAnalysisUC : System.Web.UI.UserControl
{
    #region Load Event
    Globle Gbl = new Globle();
    static string ExportString = String.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {


        }
    }
    #endregion
    #region BindReport
    public void BindReport(string FDate, string TDate, int Schedule, string Keys, int RepType)
    {

        HFDate.Value = FDate;
        HTdate.Value = TDate;
        HKeys.Value = Keys;

        string str = string.Empty;
        DataTable dt = new DataTable();
        DataTable dtHeader = new DataTable();

        LblType.Text = (Schedule == 1 ? "Monthly" : (Schedule == 3 ? "Quarterly" : (Schedule == 6 ? "Half Yearly" : "Yearly")));

        string ProStr = "OL_SP_MaterialAnalysis '" + HFDate.Value + "','" + HTdate.Value + "'," + Schedule + ",'" + HKeys.Value + "'," + RepType + "";


        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, ProStr);

        LblFDate.Text = HFDate.Value;
        LblTodate.Text = HTdate.Value;
        string FooterTot = string.Empty;
        decimal POQty = 0;
        decimal RecQty = 0;
        decimal Extra = 0;
        decimal TotOrdQty = 0;
        string ExFooterTot = string.Empty;

        string strElementFont = "align='Left' valign='top' style='font-size:15px;font-weight:normal;font-family:Calibri;border-right:solid;'";
        string strHeadFont = "align='Right' valign='top' style='font-size:16px;font-weight:bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'";

        string StrNormalElementFont = "align='right' valign='top' style='font-size:large;font-family:Calibri;'";


        dt = ds.Tables[0];
        dtHeader = ds.Tables[1];

        str = "  <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse; border-bottom: solid; border-top:solid; border-Left:solid;border-Right:solid'> ";
        ExportString = "  <table border='1 bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ";
        int colspan = dt.Columns.Count - (dt.Columns.Count / 4);
        ExportString += " <tr><td align='center' valign='top' style='font-size:20px;font-weight:bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' colspan=" + colspan + ">Material Analysis </td> ";
        ExportString += " </tr> ";

        str += " <tr> ";
        ExportString += " <tr> ";
        if (dt.Rows.Count <= 0)
        {
            str += " <td align='center' valign='Center' colspan=5>No Record Found</td> ";
            str += " </tr> ";
            ExportString += " <td align='center' valign='Center' colspan=5>No Record Found</td> ";
            ExportString += " </tr> ";
        }
        else
        {

            str += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></td> ";
            ExportString += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></td> ";
            for (int head = 0; head < dtHeader.Rows.Count; head++)
            {
                str += " <td align='Center' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' colspan=3>" + dtHeader.Rows[head]["Item"].ToString() + "</td> ";
                ExportString += " <td align='Center' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' colspan=3>" + dtHeader.Rows[head]["Item"].ToString() + "</td> ";
            }

            str += " </tr> ";
            ExportString += " </tr> ";

            str += " <tr> ";
            ExportString += " <tr> ";
           
            foreach (DataColumn c in dt.Columns)
            {
                if (c.ColumnName != "HeadName" && !c.ColumnName.Contains("Keys"))
                {
                    str += " <td align='Right' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (c.ColumnName.Contains("Required") ? "PO Qty" : (c.ColumnName.Contains("Received") ? "Received" : "Extra%")) + "</td> ";
                    ExportString += " <td " + strHeadFont + ">" + (c.ColumnName.Contains("Required") ? "PO Qty" : (c.ColumnName.Contains("Received") ? "Received" : "Extra%")) + "</td> ";

                    if (!c.ColumnName.Contains("Extra"))
                    {

                        TotOrdQty = Convert.ToDecimal(dt.Compute("sum(" + c.ColumnName + ")", ""));
                    }
                    if (c.ColumnName.Contains("Required"))
                    {
                        FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + TotOrdQty + "</td> ";
                        ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid'>" + TotOrdQty + "</td> ";
                        POQty = TotOrdQty;
                    }

                    else if (c.ColumnName.Contains("Received"))
                    {
                        FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + TotOrdQty + "</td> ";
                        ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid'>" + TotOrdQty + "</td> ";
                        RecQty = TotOrdQty;
                    }

                    else if (c.ColumnName.Contains("Extra"))
                    {
                        FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + Gbl.ConvertToFloat((((POQty - RecQty) * 100) / POQty).ToString(), 2) + "</td> ";
                        ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid'>" + TotOrdQty + "</td> ";
                        RecQty = TotOrdQty;
                    }

                }
                else if (!c.ColumnName.Contains("Keys"))
                {
                    str += " <td align='Left' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (RepType == 1 ? "Buyer" : RepType == 2 ? "Premises" : "Merchant") + "</td> ";
                    ExportString += " <td align='Left' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (RepType == 1 ? "Buyer" : RepType == 2 ? "Premises" : "Merchant") + "</td> ";

                }
            }

            str += " </tr> ";
            ExportString += " </tr> ";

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
                        ExportString += " <td " + strElementFont + ">" + dt.Rows[i][j] + "</td> ";
                        str += " <td align='Left' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;width:250px'>" + dt.Rows[i][j] + "</td> ";
                    }
                    else
                    {
                        if (dt.Columns[j].ColumnName.Contains("Extra"))
                        {
                            string key = dt.Rows[i][j + 1].ToString();
                            string URL_Req = "javascript:window.open('../Fab_Sum_After_Shipped/Fab_SumAfterCutting.aspx?Key_Number=" + key + "";
                            string URL_PODetail = "javascript:window.open('../../../TandAapproval/POStatusPopUp.aspx?KeyNumber=" + key + "&Type=F&Grey=1";






                            str += " <td align='right' style='font-family:Calibri;border-Right:solid;width:10px'> ";

                            ExportString += " <td align='right' valign='top' style='font-size:14px;font-weight:normal;font-family:Calibri;border-right:solid;'>  " + (dt.Rows[i][j].ToString() == "0.00" ? "" : dt.Rows[i][j].ToString()) + " </td> ";

                            str += " <ul id='menu-bar' >  <li style='height:0px'> <a href='#'>" + (dt.Rows[i][j].ToString() == "0.00" ? "" : dt.Rows[i][j].ToString()) + " </a> ";
                            str += " <ul style='Background:#f2ecec;position:absolute;color:#0c0808; width:100px;border-radius: 10px;'> ";
                            str += " <li style='text-align:left'><u><a   herf=\"#\"    onClick=\"" + URL_PODetail + "','myPoDet +" + cnt + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> PO Detail </a> </u></li> ";
                            str += " <li style='text-align:left'><u><a  herf=\"#\"    onClick=\"" + URL_Req + "','mywiFabDetail +" + cnt + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> Fabric Detail </a></u> </li> ";
                            str += " </ul>";
                            str += " </li>";
                            str += " </ul></td>";

                            //    str += " <table id='MaterialAnalysisUC1_PnlTag" + cnt + "' onMouseOut=HideLink(" + cnt + "); style='display:none;position:absolute;Background:#6680b0;padding-top:0px;' > <tr><td> <u> <a  herf=\"#\"  onClick=\"" + URL_Req + "','mywiMaterial','width=1250,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\">Click </a></u> <td></tr></table> </td> ";

                            cnt++;
                        }
                        else
                        {
                            ExportString += " <td " + strElementFont + ">" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ";
                            str += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;'>" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ";
                        }



                    }
                }

                ExportString += " </tr> ";
                str += " </tr> ";
            }

        }

        str += " <tr>  <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>Total</td> " + FooterTot + " </tr> ";
        ExportString += " <tr>  <td align='right' valign='top' style='font-size:15px;font-weight:Bold;font-family:Calibri;border-right:solid;border-top:solid;'>Total</td> " + ExFooterTot + " </tr> ";

        str += "</table>";
        ExportString += "</table>";
        LtrMaterialAnalysis.Text = str;


    }
    #endregion
    

    public void ExporttoExcel()
    {

        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.ClearContent();
        HttpContext.Current.Response.ClearHeaders();
        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=Shipp.xls");

        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

        HttpContext.Current.Response.Write("<font style='font-size:12.0pt; font-family:Calibri;'>");

        HttpContext.Current.Response.Write(ExportString);
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();
    }



}