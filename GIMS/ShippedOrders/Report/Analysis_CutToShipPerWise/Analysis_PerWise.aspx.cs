using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShippedOrders_Report_Default : System.Web.UI.Page
{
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

    #region BindReport
    public void BindReport()
    {
        int Schedule = int.Parse(DDLSchedule.SelectedValue);
        int RepType = int.Parse(DDLReportType.SelectedValue);

        string str = string.Empty;
        DataTable dt = new DataTable();
        DataTable dtHeader = new DataTable();

        LblType.Text = (Schedule == 1 ? "Monthly" : (Schedule == 3 ? "Quarterly" : (Schedule == 6 ? "Half Yearly" : "Yearly")));

        string ProStr = "OL_SP_CutShipp_analysis '" + HFDate.Value + "','" + HTdate.Value + "'," + Schedule + ",'" + GetSEGMENTS() + "','" + HKeys.Value + "'," + RepType + "," + RBQtyType.SelectedValue + "";
        //string ProStr = "OL_SPOrderWiseanalysis '" + HFDate.Value + "','" + HTdate.Value + "'," + Schedule + ",'" + HKeys.Value + "'";
        Session["OWKeys"] = "OL_SP_CutShipp_analysis '" + HFDate.Value + "','" + HTdate.Value + "'," + Schedule + ",'" + GetSEGMENTS() + "'";
        Session["RigthKeys"] = "," + RepType + "," + RBQtyType.SelectedValue;

        SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(connection.ConnectionString);
        connectionStringBuilder.ConnectTimeout = 0;
        connection.ConnectionString = connectionStringBuilder.ConnectionString;
        DataSet ds = new DataSet();
        SqlCommand command = new SqlCommand(ProStr, connection);
        command.CommandType = CommandType.Text;
        command.CommandTimeout = connection.ConnectionTimeout;
        SqlDataAdapter da = new SqlDataAdapter(command);                      
        da.Fill(ds);

       // DataSet ds = SqlHelper.ExecuteDataset(connection, CommandType.Text, ProStr);

        LblFDate.Text = HFDate.Value;
        LblTodate.Text = HTdate.Value;

        string strElementFont = "align='Left' valign='top' style='font-size:15px;font-weight:normal;font-family:Calibri;border-right:solid;'";
        string strHeadFont = "align='Right' valign='top' style='font-size:16px;font-weight:bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'";

        string StrNormalElementFont = "align='right' valign='top' style='font-size:large;font-family:Calibri;'";

        dt = ds.Tables[0];
        dtHeader = ds.Tables[1];

        str = "  <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse; border-bottom: solid; border-top:solid; border-Left:solid;border-Right:solid'> ";
        ExportString = "  <table border='1 bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> ";
        int colspan = 1 + dt.Columns.Count / 2;
        ExportString += " <tr><td align='center' valign='top' style='font-size:20px;font-weight:bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' colspan=" + colspan + ">Shipped Analysis </td> ";
        ExportString += " </tr> ";
        str += " <tr> ";
        ExportString += " <tr> ";
        if (dt.Rows.Count <= 0)
        {
            str += " <td align='center' valign='Center' colspan=3>No Record Found</td> ";
            str += " </tr> ";
            ExportString += " <td align='center' valign='Center' colspan=5>No Record Found</td> ";
            ExportString += " </tr> ";
        }
        else
        {


            int OrderToShip = 0;
            int CutToShip = 0;

            if (ddlColumn.SelectedValue == "Bo to ship" || ddlColumn.SelectedValue == "Both")
                OrderToShip = 1;

            if (ddlColumn.SelectedValue == "Cut to ship" || ddlColumn.SelectedValue == "Both")
                CutToShip = 1;

            str += " <td align='left' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'> " + (RepType == 1 ? "Buyer" : RepType == 2 ? "Premises" : "Merchant") + " </td> ";
            ExportString += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'> " + (RepType == 1 ? "Buyer" : RepType == 2 ? "Premises" : "Merchant") + "  </td> ";
            for (int head = 0; head < dtHeader.Rows.Count; head++)
            {
                str += " <td align='Center' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'  colspan=" + (OrderToShip + CutToShip) + " >" + dtHeader.Rows[head]["Item"].ToString() + "</td> ";
                ExportString += " <td align='Center' valign='top' style='font-size:14px;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'  colspan=" + (OrderToShip + CutToShip) + " >" + dtHeader.Rows[head]["Item"].ToString() + "</td> ";
            }

            str += " </tr> ";
            ExportString += " </tr> ";

            str += " <tr> ";
            ExportString += " <tr> ";
            string FooterTot = " <tr> ";
            string ExFooterTot = string.Empty;
            string Keys = string.Empty;
            decimal OrdQty = 0;
            decimal CutQty = 0;
            decimal ShippQty = 0;
            decimal Extra = 0;
            decimal TotShipp = 0;
            decimal TotCutting = 0;
            decimal TotOrder = 0;
            decimal OrdToShip = 0;
            decimal CutShipp = 0;


            foreach (DataColumn c in dt.Columns)
            {          

                if (c.ColumnName != "HeadName" && !c.ColumnName.Contains("Keys")  && !c.ColumnName.Contains("Fillter"))
                {
                    //str += " <td align='Right' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (c.ColumnName.Contains("Required") ? "PO Qty" : (c.ColumnName.Contains("Received") ? "Received" : "Extra%")) + "</td> ";

                    string fillter = "";

                    if (DDLReportType.SelectedValue == "1")
                        fillter = "BuyerID";
                    if (DDLReportType.SelectedValue == "2")
                        fillter = "Compcode";
                    if (DDLReportType.SelectedValue == "3")
                        fillter = "MERCHID";
                    if (DDLReportType.SelectedValue == "4")
                        fillter = "ProdMERCHID";

                    if (!c.ColumnName.Contains("Tot"))
                    {
                        if ((c.ColumnName.Contains("orderShipp") && OrderToShip == 1) || (c.ColumnName.Contains("CutShipp") && CutToShip == 1))
                        {
                            str += " <td align='Right' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (c.ColumnName.Contains("OrderQty") ? "Order Qty" : c.ColumnName.Contains("cutting") ? "Cut Qty" : c.ColumnName.Contains("Shipped") ? "Shipped Qty" : c.ColumnName.Contains("orderShipp") ? "Order to Ship %" : c.ColumnName.Contains("CutShipp") ? "Cut to Ship %" : c.ColumnName.Contains("Extra") ? "Extra cut %" : "") + "</td> ";
                            ExportString += " <td " + strHeadFont + ">" + (c.ColumnName.Contains("OrderQty") ? "Order Qty" : c.ColumnName.Contains("cutting") ? "Cut Qty" : c.ColumnName.Contains("Shipped") ? "Shipped Qty" : c.ColumnName.Contains("orderShipp") ? "Order to Ship %" : c.ColumnName.Contains("CutShipp") ? "Cut to Ship %" : c.ColumnName.Contains("Extra") ? "Extra cut %" : "") + "</td> ";
                        }
                    }

                    if (c.ColumnName.Contains("Tot"))
                    {

                        if (c.ColumnName.Contains("TotShipp"))
                            TotShipp = Convert.ToDecimal(dt.Compute("sum(" + c.ColumnName + ")", ""));
                        if (c.ColumnName.Contains("TotCutting"))
                            TotCutting = Convert.ToDecimal(dt.Compute("sum(" + c.ColumnName + ")", ""));
                        if (c.ColumnName.Contains("TotOrder"))
                            TotOrder = Convert.ToDecimal(dt.Compute("sum(" + c.ColumnName + ")", ""));

                        if (TotShipp != 0 && TotOrder != 0)
                            OrdToShip = (TotShipp / TotOrder) * 100;
                        if (TotShipp != 0 && TotCutting != 0)
                            CutShipp = (TotShipp / TotCutting) * 100;
                    }

                    if (c.ColumnName.Contains("orderShipp") && OrderToShip == 1)
                        FooterTot += " <td align='right' valign='top' style='font-size:14px;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + Math.Round(OrdToShip, 2) + "</td> ";

                    if (c.ColumnName.Contains("CutShipp") && CutToShip == 1)
                        FooterTot += " <td align='right' valign='top' style='font-size:14px;font-family:Calibri;border-right:solid;border-top:solid;width:250px'> " + Math.Round(CutShipp) + " </td> ";
                    
                    // decimal TotOrdQty = Convert.ToDecimal(dt.Compute("sum(" + c.ColumnName + ")", ""));
                    //if (c.ColumnName.Contains("CutShipp"))
                    //{
                    //    FooterTot += " <td align='right' valign='top' style='font-size:14px;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + TotOrdQty + "</td> ";
                    //    ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid;'>" + TotOrdQty + "</td> ";
                    //    //ShippQty = TotOrdQty;
                    //}

                }
                else if (!c.ColumnName.Contains("Keys") && !c.ColumnName.Contains("Fillter") && !c.ColumnName.Contains("Tot"))
                {
                    //str += " <td align='Left' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + c.ColumnName + "</td> ";
                    str += " <td align='Left' valign='top' style='font-size:large;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (RepType == 1 ? "Buyer" : RepType == 2 ? "Premises" : "Merchant") + "</td> ";
                    ExportString += " <td align='Left' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (RepType == 1 ? "Buyer" : RepType == 2 ? "Premises" : "Merchant") + "</td> ";
                    FooterTot += " <td align='right' valign='top' style='font-size:14px;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>Total</td> ";
                }
            }

            str += " </tr> ";
            ExportString += " </tr> ";

            int cnt = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {

                ExportString += " <tr> ";
                str += " <tr> ";
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    if (dt.Columns[j].ColumnName.Contains("Keys") || dt.Columns[j].ColumnName.Contains("Fillter") || dt.Columns[j].ColumnName.Contains("Tot"))
                        continue;

                    if (j == 0)
                    {
                        ExportString += " <td " + strElementFont + ">" + dt.Rows[i][j] + "</td> ";
                        str += " <td align='Left' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;width:250px'>" + dt.Rows[i][j] + "</td> ";
                    }

                    else if (!dt.Columns[j].ColumnName.Contains("Tot") && ((dt.Columns[j].ColumnName.Contains("orderShipp") && OrderToShip == 1) || (dt.Columns[j].ColumnName.Contains("CutShipp") && CutToShip == 1)))
                    {
                        string URL_ShippData = "";
                        string key = "";

                        if (dt.Columns[j].ColumnName.Contains("orderShipp"))
                            key = dt.Rows[i][j + 2].ToString();
                        if (dt.Columns[j].ColumnName.Contains("CutShipp"))
                            key = dt.Rows[i][j + 1].ToString();

                        URL_ShippData = "javascript:window.open('../../../../ShippedOrders/Report/Fab_FinalExcel/Default.aspx?Key_Number=" + key + "&Type=F&DataType=1&Fillter=";

                        ExportString += " <td align='right' " + strElementFont + ">" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ";
                        str += " <td " + StrNormalElementFont + "><u> <a  herf=\"#\"    onClick=\"" + URL_ShippData + "','mywiFabDetail +" + cnt + "','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\"> " + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + " </a> </u>  </td> ";
                    }
                    cnt++;
                }

                FooterTot += " </tr> ";
                ExportString += " </tr> ";
                str += " </tr> ";
            }
            str += FooterTot;
            //    str += " <tr>  <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>Total</td> " + FooterTot + " </tr> ";
            //    ExportString += " <tr>  <td align='right' valign='top' style='font-size:15px;font-weight:Bold;font-family:Calibri;border-right:solid;border-top:solid;'>Total</td> " + ExFooterTot + " </tr> ";
            //Session["OWKeys"] = Keys;

        }
        str += "</table>";
        ExportString += "</table>";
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
