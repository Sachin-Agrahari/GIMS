using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShippedOrders_Report_SalesAnalysis_SalesAnalysis : System.Web.UI.Page
{
    void Page_PreInit(Object sender, EventArgs e)
    {
        if (Request.QueryString["ChangeMasterPage"] != null)
        {
            if (Request.QueryString["ChangeMasterPage"].ToString() == "true")
                this.MasterPageFile = "~/Dashboard/MasterPage_Blank.master";
        }
    }

    #region Load Event
    static string ExportString = String.Empty;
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

        string ProStr = "OL_SP_SalesCostAnalysis '" + HFDate.Value + "','" + HTdate.Value + "'," + Schedule + ",'" + HKeys.Value + "'," + RepType + "";


        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, ProStr);

        LblFDate.Text = HFDate.Value;
        LblTodate.Text = HTdate.Value;

        string strElementFont = "align='Left' valign='top' style='font-size:16px;font-weight:normal;font-family:Calibri;border-right:solid;'";
        string strHeadFont = "align='Right' valign='top' style='font-size:16px;font-weight:bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'";

        string StrNormalElementFont = "align='right' valign='top' style='font-size:large;font-family:Calibri;'";


        dt = ds.Tables[0];
        dtHeader = ds.Tables[1];

        str = "  <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse; border-bottom: solid; border-top:solid; border-Left:solid;border-Right:solid'> ";
        ExportString = "  <table border='1 bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ";
        int colspan = dt.Columns.Count - (dt.Columns.Count / 7);
        ExportString += " <tr><td align='center' valign='top' style='font-size:20px;font-weight:bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' colspan=" + colspan + ">Cost  Analysis </td> ";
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
                str += " <td align='Center' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' colspan=4>" + dtHeader.Rows[head]["Item"].ToString() + "</td> ";
                ExportString += " <td align='Center' valign='top' style='font-size:16px;font-weight:bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' colspan=4>" + dtHeader.Rows[head]["Item"].ToString() + "</td> ";
            }

            str += " </tr> ";
            ExportString += " </tr> ";

            str += " <tr> ";
            ExportString += " <tr> ";
            string FooterTot = string.Empty;
            string ExFooterTot = string.Empty;

            decimal OrdQty = 0;
            decimal CutQty = 0;
            decimal ShippQty = 0;
            decimal Extra = 0;

            foreach (DataColumn c in dt.Columns)
            {
                if (c.ColumnName != "HeadName" && !c.ColumnName.Contains("Keys") && !c.ColumnName.Contains("FDate") && !c.ColumnName.Contains("TDate"))
                {

                    str += " <td align='Right' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (c.ColumnName.Contains("Sale") ? "Sale" : c.ColumnName.Contains("Cost") ? "Cost" : c.ColumnName.Contains("Net") ? "Net" : c.ColumnName.Contains("Per") ? "Net %" : "") + "</td> ";
                    ExportString += " <td " + strHeadFont + ">" + (c.ColumnName.Contains("Sale") ? "Sale" : c.ColumnName.Contains("Cost") ? "Cost" : c.ColumnName.Contains("Net") ? "Net" : c.ColumnName.Contains("Per") ? "Net %" : "") + "</td> ";

                    decimal TotOrdQty = Convert.ToDecimal(dt.Compute("sum([" + c.ColumnName + "])", ""));

                    if (c.ColumnName.Contains("Sale"))
                    {
                        FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + TotOrdQty + "</td> ";
                        ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid'>" + TotOrdQty + "</td> ";
                        OrdQty = TotOrdQty;
                    }
                    else if (c.ColumnName.Contains("Cost"))
                    {
                        FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + TotOrdQty + "</td> ";
                        ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid;'>" + TotOrdQty + "</td> ";
                        CutQty = TotOrdQty;
                    }
                    else if (c.ColumnName.Contains("Net"))
                    {
                        FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + TotOrdQty + "</td> ";
                        ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid;'>" + TotOrdQty + "</td> ";
                        ShippQty = TotOrdQty;
                    }
                    else if (c.ColumnName.Contains("Per"))
                    {

                        FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'> " + Math.Round(((ShippQty) * 100) / OrdQty, 0) + "  </td> ";
                        //  ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid;'> " + Math.Round(((ShippQty) * 100) / OrdQty, 0) + "  </td> ";
                        //  FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>  </td> ";
                        ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid;'> " + Math.Round(((ShippQty) * 100) / OrdQty, 0) + "   </td> ";
                        Extra = TotOrdQty;
                    }

                }
                else if (!c.ColumnName.Contains("Keys") && !c.ColumnName.Contains("FDate") && !c.ColumnName.Contains("TDate"))
                {

                    str += " <td align='Left' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (RepType == 1 ? "Buyer" : RepType == 2 ? "Premises" : "Merchant") + "</td> ";
                    ExportString += " <td align='Left' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (RepType == 1 ? "Buyer" : RepType == 2 ? "Premises" : "Merchant") + "</td> ";
                }
            }

            str += " </tr> ";
            ExportString += " </tr> ";

            int cnt = 0;
            string URLStyleWiseGraph = string.Empty;
            for (int i = 0; i < dt.Rows.Count; i++)
            {

                ExportString += " <tr> ";
                str += " <tr> ";
                string ToDate = "";
                string FromDate = "";
                for (int j = 0; j < dt.Columns.Count; j++)
                {

                    if (dt.Columns[j].ColumnName.Contains("Keys"))
                        continue;
                    if (dt.Columns[j].ColumnName.Contains("FDate"))
                        continue;
                    if (dt.Columns[j].ColumnName.Contains("TDate"))
                        continue;


                    if (j == 0)
                    {

                        ExportString += " <td " + strElementFont + ">" + dt.Rows[i][j] + "</td> ";

                        URLStyleWiseGraph = "javascript:window.open('../../../ShippedOrders/Graph/SalesGraph/DefaultPopup.aspx?BuyerName=" + dt.Rows[i][0].ToString().Replace('&', '@') + "&Mode=" + (RepType == 2 ? "Premises" : (RepType == 3 ? "PD" : "Buyer")) + "&Stage=2&fromDate=" + LblFDate.Text + "&ToDate=" + LblTodate.Text + "";

                        // str += " <td align='Left' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;width:250px'>" + dt.Rows[i][j] + "</td> ";
                        str += " <td align='Left' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;width:250px'><u><a  title='Sales Graph'  herf=\"#\"    onClick=\"" + URLStyleWiseGraph + "','sss1 +" + cnt + "','width=900,height=650,Left=200 ,Top=100, scrollbars=yes,resizable=yes ')\"> " + dt.Rows[i][j].ToString() + "</a> </u></td> ";


                    }
                    else if (dt.Columns[j].ColumnName.Contains("Perce"))  //if ((j + 2) % 5 == 0)
                    {
                        string key = dt.Rows[i][j + 1].ToString();
                        FromDate = dt.Rows[i][j + 2].ToString();
                        ToDate = dt.Rows[i][j + 3].ToString();


                        URLStyleWiseGraph = "javascript:window.open('../../../ShippedOrders/Graph/SalesGraph/DefaultPopup.aspx?BuyerName=" + dt.Rows[i][0].ToString().Replace('&', '@') + "&Mode=" + (RepType == 2 ? "Premises" : (RepType == 3 ? "PD" : "Buyer")) + "&Stage=2&fromDate=" + FromDate + "&ToDate=" + ToDate + "";

                        string URL_Req = "javascript:window.open('../Fab_Sum_After_Shipped/Fab_SumAfterCutting.aspx?Key_Number=" + key + "";
                        string URL_StyleSummary = "javascript:window.open('../../../TandAapproval/StyleCostPrint.aspx?HeadData=1&Key=" + key + "&KeyVisibility=1";
                        string URL_ShippData = "javascript:window.open('../../../../ShippedOrders/Report/Fab_FinalExcel/Default.aspx?Key_Number=" + key + "&Type=F&DataType=1";

                        str += " <td align='right'  style='font-family:Calibri;border-Right:solid;width:10px'> ";

                        ExportString += " <td align='right' valign='top' style='font-size:14px;font-weight:normal;font-family:Calibri;border-right:solid;'>  " + (dt.Rows[i][j].ToString() == "0.00" ? "" : dt.Rows[i][j].ToString()) + " </td> ";

                        str += " <ul id='menu-bar' >  <li style='height:0px;Padding-right:0 !important;text-align:right'> <a href='#'>" + (dt.Rows[i][j].ToString() == "0.00" ? "" : dt.Rows[i][j].ToString()) + " </a> ";
                        str += " <ul style='Background:#f2ecec;position:absolute;color:#0c0808; width:120px;border-radius: 10px;' > ";
                        str += " <li style='text-align:left'><u><a   herf=\"#\"    onClick=\"" + URL_StyleSummary + "','myPoDet +" + cnt + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> Cost Summary </a> </u></li> ";
                        str += " <li style='text-align:left'><u><a  herf=\"#\"    onClick=\"" + URL_Req + "','mywiFabDetail +" + cnt + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> Fabric Detail </a></u> </li> ";
                        str += " <li style='text-align:left'><u><a  herf=\"#\"    onClick=\"" + URL_ShippData + "','mywiFabDetail +" + cnt + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> Style Detail </a></u> </li> ";
                        str += " <li style='text-align:left'><u><a  herf=\"#\"    onClick=\"" + URLStyleWiseGraph + "','mywiFabDetail +" + cnt + "','width=900,height=650,Left=200 ,Top=100, scrollbars=yes,resizable=yes')\"> Sales Graph </a></u> </li> ";
                        str += " </ul>";
                        str += " </li>";
                        str += " </ul></td>";


                        //str += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;'>" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ";
                    }
                    else
                    {
                        ExportString += " <td " + strElementFont + ">" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ";
                        str += " <td " + StrNormalElementFont + ">" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ";
                    }
                    cnt++;
                }

                ExportString += " </tr> ";
                str += " </tr> ";
            }

            str += " <tr>  <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>Total</td> " + FooterTot + " </tr> ";
            ExportString += " <tr>  <td align='right' valign='top' style='font-size:15px;font-weight:Bold;font-family:Calibri;border-right:solid;border-top:solid;'>Total</td> " + ExFooterTot + " </tr> ";

        }
        str += "</table>";
        ExportString += "</table>";
        LtrCostAnalysis.Text = str;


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
    private void ExporttoExcel()
    {
        // GridView GridView1 = new GridView();
        // GridView1.AllowPaging = false;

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
    protected void BtnExecute_Click(object sender, EventArgs e)
    {
        HFDate.Value = TxtFromDate.Text;
        HTdate.Value = TxtToDate.Text;
        BindReport();
    }
    protected void BtnExcel_Click(object sender, EventArgs e)
    {
        ExporttoExcel();
    }
}