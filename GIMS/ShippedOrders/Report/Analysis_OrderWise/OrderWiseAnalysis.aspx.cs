using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShippedOrders_Report_OrderWiseAnalysis_Default : System.Web.UI.Page
{
    #region Load Event
    //static string ExportString = String.Empty;
    static StringBuilder ExportString = new StringBuilder();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            TxtFromDate.Text = DateTime.Now.AddDays(-20).ToString("dd-MMM-yyyy");
            TxtToDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            HFDate.Value = TxtFromDate.Text;
            HTdate.Value = TxtToDate.Text;
            // HKeys.Value = "14-3168,14-3225";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select SEGMENTS  from EXPORT_ORDER Group by SEGMENTS").Tables[0];
            DDl_Segment.DataSource = dt;
            DDl_Segment.DataTextField = "SEGMENTS";
            DDl_Segment.DataValueField = "SEGMENTS";
            DDl_Segment.DataBind();

            BindReport();
        }
    }
    #endregion

    void Page_PreInit(Object sender, EventArgs e)
    {
        if (Request.QueryString["ChangeMasterPage"] != null)
        {
            if (Request.QueryString["ChangeMasterPage"].ToString() == "true")
                this.MasterPageFile = "~/Dashboard/MasterPage_Blank.master";
        }
    }

    public string GetSEGMENTS()
    {
        string s = "";
        try
        {
            for (int i = 0; i < DDl_Segment.Items.Count; i++)
            {
                if (((CheckBox)DDl_Segment.Items[i].FindControl("cbxItem")).Checked == true)
                {
                    s = s + DDl_Segment.Items[i].Text + ",";
                }
            }

        }
        catch
        {
        }
        return s.TrimEnd(',');
    }

    #region Bind Financial Year Report
    public void BindFinancialYearReport()
    {

        int Schedule = int.Parse(DDLSchedule.SelectedValue);
        int RepType = int.Parse(DDLReportType.SelectedValue);

        // string str = string.Empty;
        StringBuilder str = new StringBuilder();
        DataTable dt = new DataTable();
        DataTable dtHeader = new DataTable();
        ExportString.Clear();
        LblType.Text = (Schedule == 1 ? "Monthly" : (Schedule == 3 ? "Quarterly" : (Schedule == 6 ? "Half Yearly" : "Yearly")));

        string ProStr = "OL_SPOrderWiseanalysis_New '" + HFDate.Value + "','" + HTdate.Value + "'," + Schedule + ",'" + GetSEGMENTS() + "','" + HKeys.Value + "'," + RepType + "," + RBQtyType.SelectedValue + ",''," + (Chkfabric.Checked == false ? 1 : 0);
        //string ProStr = "OL_SPOrderWiseanalysis '" + HFDate.Value + "','" + HTdate.Value + "'," + Schedule + ",'" + HKeys.Value + "'";
        Session["OWKeys"] = "OL_SPOrderWiseanalysis_New '" + HFDate.Value + "','" + HTdate.Value + "'," + Schedule + ",'" + GetSEGMENTS() + "'";
        Session["RigthKeys"] = "," + RepType + "," + RBQtyType.SelectedValue;

        SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());

        SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(connection.ConnectionString);
        DataSet ds = new DataSet();


        connectionStringBuilder.ConnectTimeout = 0;
        connection.ConnectionString = connectionStringBuilder.ConnectionString;

        //connection.Open();
        SqlCommand command = new SqlCommand(ProStr, connection);
        command.CommandType = CommandType.Text;
        command.CommandTimeout = connection.ConnectionTimeout;
        SqlDataAdapter da = new SqlDataAdapter(command);
        //command.ExecuteNonQuery();            
        //  connection.Close();                  
        da.Fill(ds);

        // DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, ProStr);

        if (ds.Tables.Count > 2)
        {
            GridView1.DataSource = ds.Tables[2];
            GridView1.DataBind();
        }

        LblFDate.Text = HFDate.Value;
        LblTodate.Text = HTdate.Value;

        string strElementFont = "align='Left' valign='top' style='font-size:15px;font-weight:normal;font-family:Calibri;border-right:solid;'";
        string strHeadFont = "align='Right' valign='top' style='font-size:16px;font-weight:bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'";

        string StrNormalElementFont = "align='right' valign='top' style='font-size:large;font-family:Calibri;'";


        dt = ds.Tables[0];
        dtHeader = ds.Tables[1];

        str.Append("  <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse; border-bottom: solid; border-top:solid; border-Left:solid;border-Right:solid'> ");
        ExportString.Append("  <table border='1 bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");
        int colspan = dt.Columns.Count - (dt.Columns.Count / 7);
        ExportString.Append(" <tr><td align='center' valign='top' style='font-size:20px;font-weight:bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' colspan=" + colspan + ">OrderWise Analysis </td> ");
        ExportString.Append(" </tr> ");
        str.Append(" <tr> ");
        ExportString.Append(" <tr> ");
        if (dt.Rows.Count <= 0)
        {
            str.Append(" <td align='center' valign='Center' colspan=5>No Record Found</td> ");
            str.Append(" </tr> ");
            ExportString.Append(" <td align='center' valign='Center' colspan=5>No Record Found</td> ");
            ExportString.Append(" </tr> ");
        }
        else
        {

            str.Append(" <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></td> ");
            ExportString.Append(" <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></td> ");
            for (int head = 0; head < dtHeader.Rows.Count; head++)
            {
                str.Append(" <td align='Center' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' colspan=7>" + dtHeader.Rows[head]["Item"].ToString() + "</td> ");
                ExportString.Append(" <td align='Center' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' colspan=7>" + dtHeader.Rows[head]["Item"].ToString() + "</td> ");
            }

            str.Append(" </tr> ");
            ExportString.Append(" </tr> ");

            str.Append(" <tr> ");
            ExportString.Append(" <tr> ");
            string FooterTot = string.Empty;
            string ExFooterTot = string.Empty;
            string Keys = string.Empty;
            decimal OrdQty = 0;
            decimal CutQty = 0;
            decimal ShippQty = 0;
            decimal Extra = 0;
            decimal LeftOver = 0;

            foreach (DataColumn c in dt.Columns)
            {
                if (c.ColumnName != "HeadName" && !c.ColumnName.Contains("Keys") && !c.ColumnName.Contains("Fillter"))
                {
                    //str.Append(" <td align='Right' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (c.ColumnName.Contains("Required") ? "PO Qty" : (c.ColumnName.Contains("Received") ? "Received" : "Extra%")) + "</td> ");

                    string fillter = "";

                    if (DDLReportType.SelectedValue == "1")
                        fillter = "BuyerID";
                    if (DDLReportType.SelectedValue == "2")
                        fillter = "Compcode";
                    if (DDLReportType.SelectedValue == "3")
                        fillter = "MERCHID";
                    if (DDLReportType.SelectedValue == "4")
                        fillter = "ProdMERCHID";

                    str.Append(" <td align='Right' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (c.ColumnName.Contains("OrderQty") ? "Order Qty" : c.ColumnName.Contains("cutting") ? "Cut Qty" : c.ColumnName.Contains("Shipped") ? "Shipped Qty" : c.ColumnName.Contains("orderShipp") ? "Order to Ship %" : c.ColumnName.Contains("CutShipp") ? "Cut to Ship %" : c.ColumnName.Contains("Extra") ? "Extra cut %" : c.ColumnName.Contains("LeftOver") ? "Left Over" : "") + "</td> ");
                    ExportString.Append(" <td " + strHeadFont + ">" + (c.ColumnName.Contains("OrderQty") ? "Order Qty" : c.ColumnName.Contains("cutting") ? "Cut Qty" : c.ColumnName.Contains("Shipped") ? "Shipped Qty" : c.ColumnName.Contains("orderShipp") ? "Order to Ship %" : c.ColumnName.Contains("CutShipp") ? "Cut to Ship %" : c.ColumnName.Contains("Extra") ? "Extra cut %" : "") + "</td> ");
                    decimal TotOrdQty = Convert.ToDecimal(dt.Compute("sum([" + c.ColumnName + "])", ""));

                    if (c.ColumnName.Contains("OrderQty"))
                    {
                        FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + TotOrdQty + "</td> ";
                        ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid'>" + TotOrdQty + "</td> ";
                        OrdQty = TotOrdQty;
                    }
                    else if (c.ColumnName.Contains("cutting"))
                    {
                        FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + TotOrdQty + "</td> ";
                        ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid;'>" + TotOrdQty + "</td> ";
                        CutQty = TotOrdQty;
                    }
                    else if (c.ColumnName.Contains("Shipped"))
                    {
                        FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + TotOrdQty + "</td> ";
                        ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid;'>" + TotOrdQty + "</td> ";
                        ShippQty = TotOrdQty;
                    }
                    else if (c.ColumnName.Contains("Extra"))
                    {
                        //" + TotOrdQty + "
                        FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'> " + (OrdQty == 0 ? 0 : (Math.Round(((CutQty - OrdQty) * 100) / OrdQty, 0))) + "  </td> ";
                        ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid;'> " + (OrdQty == 0 ? 0 : (Math.Round(((CutQty - OrdQty) * 100) / OrdQty, 0))) + "  </td> ";
                        Extra = TotOrdQty;
                    }

                    else if (c.ColumnName.Contains("orderShipp"))
                    {
                        FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + (OrdQty == 0 ? 0 : (Math.Round((ShippQty * 100) / OrdQty, 2))) + "</td> ";
                        ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid;'>" + (OrdQty == 0 ? 0 : (Math.Round((ShippQty * 100) / OrdQty, 2))) + "</td> ";
                    }
                    else if (c.ColumnName.Contains("CutShipp"))
                    {
                        FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + (CutQty == 0 ? 0 : (Math.Round((ShippQty * 100) / CutQty, 2))) + "</td> ";
                        ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid;'>" + (CutQty == 0 ? 0 : (Math.Round((ShippQty * 100) / CutQty, 2))) + "</td> ";
                    }
                    else if (c.ColumnName.Contains("LeftOver"))
                    {
                        FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + LeftOver + "</td> ";
                        ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid;'>" + LeftOver + "</td> ";
                    }

                }
                else if (!c.ColumnName.Contains("Keys") && !c.ColumnName.Contains("Fillter"))
                {
                    //str.Append(" <td align='Left' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + c.ColumnName + "</td> ");
                    str.Append(" <td align='Left' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (RepType == 1 ? "Buyer" : RepType == 2 ? "Premises" : "Merchant") + "</td> ");
                    ExportString.Append(" <td align='Left' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (RepType == 1 ? "Buyer" : RepType == 2 ? "Premises" : "Merchant") + "</td> ");
                }
            }

            str.Append(" </tr> ");
            ExportString.Append(" </tr> ");

            int cnt = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {

                ExportString.Append(" <tr> ");
                str.Append(" <tr> ");
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    if (dt.Columns[j].ColumnName.Contains("Keys") || dt.Columns[j].ColumnName.Contains("Fillter"))
                        continue;

                    if (j == 0)
                    {
                        ExportString.Append(" <td " + strElementFont + ">" + dt.Rows[i][j] + "</td> ");
                        str.Append(" <td align='Left' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;width:250px'>" + dt.Rows[i][j] + "</td> ");
                    }
                    else if ((j + 2) % 9 == 0)
                    {
                        string key = dt.Rows[i][j + 1].ToString();
                        string Fillter = dt.Rows[i][j + 2].ToString();
                        Keys += key + ",";
                        string URL_Req = "javascript:window.open('../Fab_Sum_After_Shipped/Fab_SumAfterCutting.aspx?Key_Number=" + key + "";
                        string URL_PODetail = "javascript:window.open('../../../TandAapproval/POStatusPopUp.aspx?KeyNumber=" + key + "&Type=F";
                        string URL_ShippData = "javascript:window.open('../../../../ShippedOrders/Report/Fab_FinalExcel/Default.aspx?Key_Number=" + key + "&Type=F&DataType=5&Fillter=" + Fillter;

                        str.Append(" <td align='right'  style='font-family:Calibri;border-Right:solid;width:10px'> ");

                        ExportString.Append(" <td align='right' valign='top' style='font-size:14px;font-weight:normal;font-family:Calibri;border-right:solid;'>  " + (dt.Rows[i][j].ToString() == "0.00" ? "" : dt.Rows[i][j].ToString()) + " </td> ");

                        str.Append(" <ul id='menu-bar' > ");
                        str.Append(" <li style='height:0px;Padding-right:0 !important;text-align:right'> <a href='#'>" + (dt.Rows[i][j].ToString() == "0.00" ? "" : dt.Rows[i][j].ToString()) + " </a> ");
                        str.Append(" <ul style='Background:#f2ecec;position:absolute;color:#0c0808; width:100px;border-radius: 10px;' > ");
                        str.Append(" <li style='text-align:left'><u><a   herf=\"#\"   onClick=\"" + URL_PODetail + "','myPoDet +" + cnt + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> PO Detail </a> </u></li> ");
                        str.Append(" <li style='text-align:left'><u><a  herf=\"#\"    onClick=\"" + URL_Req + "','mywiFabDetail +" + cnt + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> Fabric Detail </a></u> </li> ");
                        str.Append(" <li style='text-align:left'><u><a  herf=\"#\"    onClick=\"" + URL_ShippData + "','mywiFabDetail +" + cnt + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> Style Detail </a></u> </li> ");
                        str.Append(" </ul> ");
                        str.Append(" </li> ");
                        str.Append(" </ul></td> ");

                        //str.Append(" <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;'>" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ");

                    }
                    else
                    {
                        ExportString.Append(" <td " + strElementFont + ">" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ");
                        str.Append(" <td " + StrNormalElementFont + ">" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ");
                    }
                    cnt++;
                }

                ExportString.Append(" </tr> ");
                str.Append(" </tr> ");
            }

            str.Append(" <tr>  <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>Total</td> " + FooterTot + " </tr> ");
            ExportString.Append(" <tr>  <td align='right' valign='top' style='font-size:15px;font-weight:Bold;font-family:Calibri;border-right:solid;border-top:solid;'>Total</td> " + ExFooterTot + " </tr> ");



            //Session["OWKeys"] = Keys;

        }
        str.Append("</table> ");
        ExportString.Append("</table> ");
        LtrOrderAnalysis.Text = str.ToString(); ;
    }
    #endregion

    #region BindReport
    public void BindReport()
    {
        int Schedule = int.Parse(DDLSchedule.SelectedValue);
        int RepType = int.Parse(DDLReportType.SelectedValue);

        if (Schedule == 13)
        {
            BindFinancialYearReport();
        }
        else
        {
            // string str = string.Empty;

            StringBuilder str = new StringBuilder();
            ExportString.Clear();
            DataTable dt = new DataTable();
            DataTable dtHeader = new DataTable();

            LblType.Text = (Schedule == 1 ? "Monthly" : (Schedule == 3 ? "Quarterly" : (Schedule == 6 ? "Half Yearly" : "Yearly")));

            string ProStr = "OL_SPOrderWiseanalysis '" + HFDate.Value + "','" + HTdate.Value + "'," + Schedule + ",'" + GetSEGMENTS() + "','" + HKeys.Value + "'," + RepType + "," + RBQtyType.SelectedValue + ",''," + (Chkfabric.Checked == false ? 1 : 0);
            //string ProStr = "OL_SPOrderWiseanalysis '" + HFDate.Value + "','" + HTdate.Value + "'," + Schedule + ",'" + HKeys.Value + "'";
            Session["OWKeys"] = "OL_SPOrderWiseanalysis '" + HFDate.Value + "','" + HTdate.Value + "'," + Schedule + ",'" + GetSEGMENTS() + "'";
            Session["RigthKeys"] = "," + RepType + "," + RBQtyType.SelectedValue;

            SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());

            SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(connection.ConnectionString);
            DataSet ds = new DataSet();


            connectionStringBuilder.ConnectTimeout = 0;
            connection.ConnectionString = connectionStringBuilder.ConnectionString;

            //connection.Open();
            SqlCommand command = new SqlCommand(ProStr, connection);
            command.CommandType = CommandType.Text;
            command.CommandTimeout = connection.ConnectionTimeout;
            SqlDataAdapter da = new SqlDataAdapter(command);
            //command.ExecuteNonQuery();            
            //  connection.Close();                  
            da.Fill(ds);

            // DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, ProStr);

            if (ds.Tables.Count > 2)
            {
                GridView1.DataSource = ds.Tables[2];
                GridView1.DataBind();
            }

            LblFDate.Text = HFDate.Value;
            LblTodate.Text = HTdate.Value;

            string strElementFont = "align='Left' valign='top' style='font-size:15px;font-weight:normal;font-family:Calibri;border-right:solid;'";
            string strHeadFont = "align='Right' valign='top' style='font-size:16px;font-weight:bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'";

            string StrNormalElementFont = "align='right' valign='top' style='font-size:large;font-family:Calibri;'";


            dt = ds.Tables[0];
            dtHeader = ds.Tables[1];

            str.Append("  <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' class='G_FixedTableHeader' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse; border-bottom: solid; border-top:solid; border-Left:solid;border-Right:solid'> ");
            ExportString.Append("  <table border='1 bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ");
            int colspan = dt.Columns.Count - (dt.Columns.Count / 6);
            if (Chkfabric.Checked)
                colspan = dt.Columns.Count - (dt.Columns.Count / 7);
            ExportString.Append(" <tr><td align='center' valign='top' style='font-size:20px;font-weight:bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' colspan=" + colspan + ">OrderWise Analysis </td> ");
            ExportString.Append(" </tr> ");
            str.Append("<thead> <tr> ");
            ExportString.Append(" <tr> ");
            if (dt.Rows.Count <= 0)
            {
                str.Append(" <td align='center' valign='Center' colspan=5>No Record Found</td> ");
                str.Append(" </tr> ");
                ExportString.Append(" <td align='center' valign='Center' colspan=5>No Record Found</td> ");
                ExportString.Append(" </tr> ");
            }
            else
            {

                str.Append(" <th align='right' valign='top' class='G_FixedTableCol'  style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ");
                ExportString.Append(" <th align='right' valign='top'  style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ");
                for (int head = 0; head < dtHeader.Rows.Count; head++)
                {
                    str.Append(" <th align='Center' valign='top' class='G_FixedTableCol'  style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' colspan=" + (Chkfabric.Checked ? 7 : 6) + ">" + dtHeader.Rows[head]["Item"].ToString() + "</th> ");
                    ExportString.Append(" <th align='Center' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' colspan=" + (Chkfabric.Checked ? 7 : 6) + ">" + dtHeader.Rows[head]["Item"].ToString() + "</th> ");
                }

                str.Append(" </tr> ");
                ExportString.Append(" </tr> ");

                str.Append(" <tr> ");
                ExportString.Append(" <tr> ");
                string FooterTot = string.Empty;
                string ExFooterTot = string.Empty;
                string Keys = string.Empty;
                decimal OrdQty = 0;
                decimal CutQty = 0;
                decimal ShippQty = 0;
                decimal Extra = 0;

                foreach (DataColumn c in dt.Columns)
                {
                    if (c.ColumnName != "HeadName" && !c.ColumnName.Contains("Keys") && !c.ColumnName.Contains("Fillter"))
                    {
                        //str.Append(" <td align='Right' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (c.ColumnName.Contains("Required") ? "PO Qty" : (c.ColumnName.Contains("Received") ? "Received" : "Extra%")) + "</td> ");

                        string fillter = "";

                        if (DDLReportType.SelectedValue == "1")
                            fillter = "BuyerID";
                        if (DDLReportType.SelectedValue == "2")
                            fillter = "Compcode";
                        if (DDLReportType.SelectedValue == "3")
                            fillter = "MERCHID";
                        if (DDLReportType.SelectedValue == "4")
                            fillter = "ProdMERCHID";



                        str.Append(" <th align='Right' valign='top' class='G_FixedTableCol'  style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (c.ColumnName.Contains("OrderQty") ? "Order Qty" : c.ColumnName.Contains("cutting") ? "Cut Qty" : c.ColumnName.Contains("Shipped") ? "Shipped Qty" : c.ColumnName.Contains("orderShipp") ? "Order to Ship %" : c.ColumnName.Contains("CutShipp") ? "Cut to Ship %" : c.ColumnName.Contains("Extra") ? "Extra cut %" : c.ColumnName.Contains("FabricLeftOverAmount") ? "Fabric Left Over Amount" : "") + "</th> ");
                        ExportString.Append(" <td " + strHeadFont + ">" + (c.ColumnName.Contains("OrderQty") ? "Order Qty" : c.ColumnName.Contains("cutting") ? "Cut Qty" : c.ColumnName.Contains("Shipped") ? "Shipped Qty" : c.ColumnName.Contains("orderShipp") ? "Order to Ship %" : c.ColumnName.Contains("CutShipp") ? "Cut to Ship %" : c.ColumnName.Contains("Extra") ? "Extra cut %" : c.ColumnName.Contains("FabricLeftOverAmount") ? "Fabric Left Over Amount" : "") + " </td> ");
                        decimal TotOrdQty = Convert.ToDecimal(dt.Compute("sum(" + c.ColumnName + ")", ""));

                        if (c.ColumnName.Contains("OrderQty"))
                        {
                            FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + TotOrdQty + "</td> ";
                            ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid'>" + TotOrdQty + "</td> ";
                            OrdQty = TotOrdQty;
                        }
                        else if (c.ColumnName.Contains("cutting"))
                        {
                            FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + TotOrdQty + "</td> ";
                            ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid;'>" + TotOrdQty + "</td> ";
                            CutQty = TotOrdQty;
                        }
                        else if (c.ColumnName.Contains("Shipped"))
                        {
                            FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + TotOrdQty + "</td> ";
                            ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid;'>" + TotOrdQty + "</td> ";
                            ShippQty = TotOrdQty;
                        }
                        else if (c.ColumnName.Contains("Extra"))
                        {
                            //" + TotOrdQty + "
                            FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'> " + (OrdQty == 0 ? 0 : (Math.Round(((CutQty - OrdQty) * 100) / OrdQty, 0))) + "  </td> ";
                            ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid;'> " + (OrdQty == 0 ? 0 : (Math.Round(((CutQty - OrdQty) * 100) / OrdQty, 0))) + "  </td> ";
                            Extra = TotOrdQty;
                        }

                        else if (c.ColumnName.Contains("orderShipp"))
                        {
                            FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + (OrdQty == 0 ? 0 : (Math.Round((ShippQty * 100) / OrdQty, 2))) + "</td> ";
                            ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid;'>" + (OrdQty == 0 ? 0 : (Math.Round((ShippQty * 100) / OrdQty, 2))) + "</td> ";
                        }
                        else if (c.ColumnName.Contains("CutShipp"))
                        {
                            FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + (CutQty == 0 ? 0 : (Math.Round((ShippQty * 100) / CutQty, 2))) + "</td> ";
                            ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid;'>" + (CutQty == 0 ? 0 : (Math.Round((ShippQty * 100) / CutQty, 2))) + "</td> ";
                        }
                        else if (c.ColumnName.Contains("FabricLeftOverAmount"))
                        {
                            FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'> </td> ";
                            ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid;'> </td> ";
                        }

                    }
                    else if (!c.ColumnName.Contains("Keys") && !c.ColumnName.Contains("Fillter"))
                    {
                        //str.Append(" <td align='Left' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + c.ColumnName + "</td> ");
                        str.Append(" <th align='Left' valign='top' class='G_FixedTableCol G_FixedTableCol'  style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (RepType == 1 ? "Buyer" : RepType == 2 ? "Premises" : "Merchant") + "</th> ");
                        ExportString.Append(" <td align='Left' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (RepType == 1 ? "Buyer" : RepType == 2 ? "Premises" : "Merchant") + "</td> ");
                    }
                }

                str.Append(" </tr> </thead> <tbody> ");
                ExportString.Append(" </tr> ");

                int cnt = 0;
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    ExportString.Append(" <tr> ");
                    str.Append(" <tr> ");
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        if (dt.Columns[j].ColumnName.Contains("Keys") || dt.Columns[j].ColumnName.Contains("Fillter"))
                            continue;

                        if (j == 0)
                        {
                            ExportString.Append(" <td " + strElementFont + ">" + dt.Rows[i][j] + "</td> ");
                            str.Append(" <td align='Left' valign='top' class='G_FixedTableCol' style='font-size:large;font-family:Calibri;border-right:solid;width:250px'>" + dt.Rows[i][j] + "</td> ");
                        }
                        else if ((j + 2) % 9 == 0 && Chkfabric.Checked)
                        {
                            ExportString.Append(" <td align='right' valign='top'  " + (Chkfabric.Checked ? strElementFont : StrNormalElementFont) + ">" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ");
                            str.Append(" <td align='right' valign='top'  " + (Chkfabric.Checked ? strElementFont : StrNormalElementFont) + ">" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ");
                        }
                        else if ((j + 2) % 8 == 0)
                        {
                            string key = dt.Rows[i][j + 1].ToString();
                            string Fillter = dt.Rows[i][j + 2].ToString();
                            Keys += key + ",";
                            string URL_Req = "javascript:window.open('../Fab_Sum_After_Shipped/Fab_SumAfterCutting.aspx?Key_Number=" + key + "";
                            string URL_PODetail = "javascript:window.open('../../../TandAapproval/POStatusPopUp.aspx?KeyNumber=" + key + "&Type=F";
                            string URL_ShippData = "javascript:window.open('../../../../ShippedOrders/Report/Fab_FinalExcel/Default.aspx?Key_Number=" + key + "&Type=F&DataType=5&Fillter=" + Fillter;

                            str.Append(" <td align='right'  " + (Chkfabric.Checked ? StrNormalElementFont :strElementFont  ) + " > ");
                            // style='font-size:14px;font-weight:normal;font-family:Calibri;border-right:solid;'
                            ExportString.Append(" <td align='right' valign='top' " + (Chkfabric.Checked ? StrNormalElementFont : strElementFont) + ">  " + (dt.Rows[i][j].ToString() == "0.00" ? "" : dt.Rows[i][j].ToString()) + " </td> ");

                            str.Append(" <ul id='menu-bar' > ");
                            str.Append(" <li style='height:0px;Padding-right:0 !important;text-align:right'> <a href='#'>" + (dt.Rows[i][j].ToString() == "0.00" ? "" : dt.Rows[i][j].ToString()) + " </a> ");
                            str.Append(" <ul style='Background:#f2ecec;position:absolute;color:#0c0808; width:100px;border-radius: 10px;' > ");
                            str.Append(" <li style='text-align:left'><u><a   herf=\"#\"   onClick=\"" + URL_PODetail + "','myPoDet +" + cnt + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> PO Detail </a> </u></li> ");
                            str.Append(" <li style='text-align:left'><u><a  herf=\"#\"    onClick=\"" + URL_Req + "','mywiFabDetail +" + cnt + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> Fabric Detail </a></u> </li> ");
                            str.Append(" <li style='text-align:left'><u><a  herf=\"#\"    onClick=\"" + URL_ShippData + "','mywiFabDetail +" + cnt + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> Style Detail </a></u> </li> ");
                            str.Append(" </ul> ");
                            str.Append(" </li> ");
                            str.Append(" </ul></td> ");

                            //str.Append(" <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;'>" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ");

                        }
                        else
                        {
                            ExportString.Append(" <td " + strElementFont + ">" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ");
                            str.Append(" <td " + StrNormalElementFont + ">" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ");
                        }
                        cnt++;
                    }

                    ExportString.Append(" </tr> ");
                    str.Append(" </tr> ");
                }

                str.Append("  </tbody> <tfoot> <tr>  <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>Total</td> " + FooterTot + " </tr> ");
                ExportString.Append(" <tr>  <td align='right' valign='top' style='font-size:15px;font-weight:Bold;font-family:Calibri;border-right:solid;border-top:solid;'>Total</td> " + ExFooterTot + " </tr> ");



                //Session["OWKeys"] = Keys;

            }
            str.Append(" </tfoot> </table> ");
            ExportString.Append("</table> ");
            LtrOrderAnalysis.Text = str.ToString();
        }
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

    #region Rendering Method for Export
    public override void VerifyRenderingInServerForm(Control control)
    {
        return;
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

    protected void BtnEXP_Click(object sender, EventArgs e)
    {
        //Session["OWKeys"] 

        if (GridView1.Rows.Count > 0)
        {
            //  Page.Form.Controls.Add(GridView1);

            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "BuyerWise.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            GridView1.Visible = true;
            GridView1.AllowPaging = false;
            GridView1.HeaderRow.Style.Add("background-color", "#6B696B");
            GridView1.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
            GridView1.Visible = false;

        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "key_name", "alert('No Data to Download')", true);
        }

        // Response.Redirect("../Fab_FinalExcel/Default.aspx?Key_Number=&Type=F&DataType=1");
    }

    protected void BtnExport_Click1(object sender, EventArgs e)
    {
        ExporttoExcel();
    }
}
