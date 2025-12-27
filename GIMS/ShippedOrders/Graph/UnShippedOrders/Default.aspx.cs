using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShippedOrders_Graph_UnShippedOrders_Default : System.Web.UI.Page
{

    void Page_PreInit(Object sender, EventArgs e)
    {
        if (Request.QueryString["ChangeMasterPage"] != null)
        {
            if (Request.QueryString["ChangeMasterPage"].ToString() == "true")
                this.MasterPageFile = "~/Dashboard/MasterPage_Blank.master";
        }
    }


    #region Globle
    private static int Pre_Stage = 0;
    private static int Stage = 1;
    private static string PreFilter = "";
    private static string Mode = "";
    #endregion

    #region Pageload
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                if (Request.QueryString["FromDate"] != null)
                    txt_DateFrom.Text = Request.QueryString["FromDate"].ToString();
                else
                    txt_DateFrom.Text = DateTime.Now.AddDays(-30).ToString("dd-MMM-yyyy");

                if (Request.QueryString["ToDate"] != null)
                    txt_DateTo.Text = Request.QueryString["ToDate"].ToString();
                else
                    txt_DateTo.Text = DateTime.Now.AddDays(30).ToString("dd-MMM-yyyy");

                if (Request.QueryString["Mode"] == "")
                {
                    Pre_Stage = 0;
                    Stage = 1;
                }
                else if (Request.QueryString["Mode"] == "BUYERWISE")
                {
                    Pre_Stage = 1;
                    Stage = 2;
                    imgbtn_Home.Visible = false;
                    imbbtn_Back.Visible = false;
                }
                else if (Request.QueryString["Mode"] == "PREMISESWISE")
                {
                    Pre_Stage = 0;
                    Stage = 1;
                    imgbtn_Home.Visible = false;
                    imbbtn_Back.Visible = false;
                }
                PreFilter = "";
                BindData();

            }
            if (Request.QueryString["Mode"] == "BUYERWISE")
            {
                imbbtn_Back.Visible = false;
            }
        }
        catch
        {
        }
    }
    #endregion

    #region Methods : Bind Data
    public void BindData()
    {
        string Filter = "";
        if (ViewState["Filter"] != null)
            Filter = ViewState["Filter"].ToString().Trim();
        try
        {
            DataTable dt = new DataTable();
            string Bar1 = "";
            string Bar2 = "";

            int Is_Projected = 0;

            if (chk_IsProjected.Checked == true)
                Is_Projected = 1;
            else
                Is_Projected = 0;

            if (Stage == 1)
            {
                imbbtn_Back.Visible = false;
                if (img_ViewType.ImageUrl == "~/images/GraphView.png")
                {
                    if (Request.QueryString["Mode"].ToString() == "")
                        img_ViewType.Visible = true;
                    #region Graph
                    string str = "sp_OrderQtyGraph '" + txt_DateFrom.Text + "','" + txt_DateTo.Text + "','" + Is_Projected + "','" + 1 + "'";
                    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

                    Bar1 = "Quantity";
                    lbl_Head.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold'>Premises wise Unshipped Orders</span>";
                    lbl_DateHead.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:small' >" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + "&nbsp;&nbsp;&nbsp;&nbsp;   Include Projected</span>";
                    lbl_BarAreaName.Text = "";
                    lbl_Bar1_Total.Text = "Quantity";
                    DataList1.Enabled = true;
                    #endregion
                }
                else
                {
                    if (Request.QueryString["Mode"].ToString() == "")
                        img_ViewType.Visible = true;
                    #region Report
                    string str = "sp_OrderQtyGraph '" + txt_DateFrom.Text + "','" + txt_DateTo.Text + "','" + Is_Projected + "','" + 4 + "'";
                    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

                    lbl_Head2.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold'>Premises wise Unshipped Orders</span>";
                    lbl_DateHead2.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:small' >" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + "&nbsp;&nbsp;&nbsp;&nbsp;   Include Projected</span>";
                    lbl_BarAreaName2.Text = "";
                    #endregion
                }
            }
            else if (Stage == 2)
            {

                if (img_ViewType.ImageUrl == "~/images/GraphView.png")
                {
                    if (Request.QueryString["Mode"].ToString() == "")
                    {
                        imbbtn_Back.Visible = true;
                        img_ViewType.Visible = false;
                    }
                    else
                    {
                        imbbtn_Back.Visible = false;
                        img_ViewType.Visible = true;
                    }
                    #region Graph
                    string str = "";
                    if (Request.QueryString["Mode"] == "BUYERWISE")
                        str = "sp_OrderQtyGraph '" + txt_DateFrom.Text + "','" + txt_DateTo.Text + "','" + Is_Projected + "','" + 9 + "','" + Filter.Trim() + "'";
                    else
                        str = "sp_OrderQtyGraph '" + txt_DateFrom.Text + "','" + txt_DateTo.Text + "','" + Is_Projected + "','" + 2 + "','" + Filter.Trim() + "'";
                    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

                    Bar1 = "Quantity";
                    lbl_Head.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold'>Buyerwise Unshipped Orders</span>";
                    lbl_DateHead.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:small' >" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + "&nbsp;&nbsp;&nbsp;&nbsp;   Include Projected</span>";

                    lbl_Bar1_Total.Text = "Quantity";
                    DataList1.Enabled = true;
                    #endregion
                }
                else
                {
                    if (Request.QueryString["Mode"].ToString() == "")
                    {
                        imbbtn_Back.Visible = true;
                        img_ViewType.Visible = false;
                    }
                    else
                    {
                        imbbtn_Back.Visible = false;
                        img_ViewType.Visible = true;
                    }
                    #region Report
                    string str = "";
                    if (Request.QueryString["Mode"] == "BUYERWISE")
                        str = "sp_OrderQtyGraph '" + txt_DateFrom.Text + "','" + txt_DateTo.Text + "','" + Is_Projected + "','" + 10 + "','" + Filter.Trim() + "'";
                    else
                        str = "sp_OrderQtyGraph '" + txt_DateFrom.Text + "','" + txt_DateTo.Text + "','" + Is_Projected + "','" + 5 + "','" + Filter.Trim() + "'";
                    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

                    lbl_Head2.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold'>Buyerwise Unshipped Orders</span>";
                    lbl_DateHead2.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:small' >" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + "&nbsp;&nbsp;&nbsp;&nbsp;   Include Projected</span>";

                    #endregion
                }

            }
            else if (Stage == 3)
            {
                imbbtn_Back.Visible = true;
                if (img_ViewType.ImageUrl == "~/images/GraphView.png")
                {
                    #region Graph
                    string str = "sp_OrderQtyGraph '" + txt_DateFrom.Text + "','" + txt_DateTo.Text + "','" + Is_Projected + "','" + 3 + "','" + ViewState["CompCode"].ToString().Trim() + "','" + Filter + "'";
                    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

                    Bar1 = "Quantity";
                    lbl_Head.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold'>Stylewise Unshipped Orders</span>";
                    lbl_DateHead.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:small' >" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + " &nbsp;&nbsp;&nbsp;&nbsp;  Include Projected</span>";

                    lbl_Bar1_Total.Text = "Quantity";


                    #endregion
                }
                else
                {

                }
            }
            if (img_ViewType.ImageUrl == "~/images/GraphView.png")
            {
                lbl_PageTitle.Text = "Unshipped Orders";
                dt.Columns[0].ColumnName = "BarAreaName";
                CreateGraph(dt, Bar1, Bar2);

                img_ViewType.ImageUrl = "~/images/GridView.jpg";
                img_ViewType.ToolTip = "Grid View";

                tbl_Grid.Visible = false;
                tbl_Graph.Visible = true;
                img_Print.Visible = false;
            }
            else
            {
                SetMissingRows(dt);
                string Header1 = dt.Columns[0].ColumnName;
                DataView dv = new DataView(dt);
                dv.Sort = Header1 + " ASC";
                DataTable dtt = dv.ToTable();
                AddTotalRow(dtt);
                ViewState["dt"] = dtt;

                SetTable(dtt);

                img_ViewType.ImageUrl = "~/images/GraphView.png";
                img_ViewType.ToolTip = "Graph View";

                tbl_Grid.Visible = true;
                tbl_Graph.Visible = false;
                img_Print.Visible = true;
            }
        }
        catch
        {
        }
    }
    #endregion

    #region Methods : Report Part
    public void SetMissingRows(DataTable dt)
    {
        try
        {
            int dt_Count = dt.Rows.Count;
            for (int i = 0; i < dt_Count; i++)
            {
                string Header1 = dt.Columns[0].ColumnName;
                string Item1 = dt.Rows[i][0].ToString();
                DataView dv = new DataView(dt);

                int n = Item1.IndexOf("'");
                if (n != -1)
                {
                    dv.RowFilter = "" + Header1 + " like '" + Item1.Substring(0, n) + "*'";
                }
                else
                {
                    dv.RowFilter = "" + Header1 + "='" + Item1 + "'";
                }
                if (dv.Count == 1)
                {
                    DataRow dr = dt.NewRow();
                    dr[dt.Columns[0].ColumnName.ToString()] = Item1;
                    if (dt.Rows[i][1].ToString() == "PCS")
                        dr[dt.Columns[1].ColumnName.ToString()] = "SET";
                    else
                        dr[dt.Columns[1].ColumnName.ToString()] = "PCS";

                    dt.Rows.Add(dr);
                }
            }
        }
        catch
        {
        }
    }

    public void AddTotalRow(DataTable dt)
    {
        try
        {
            DataRow dr = dt.NewRow();
            dr[dt.Columns[0].ColumnName.ToString()] = "<span style='text-align:left'>Total</span>";
            dr[dt.Columns[1].ColumnName.ToString()] = "<span style='text-align:left'>PCS</span>";
            for (int i = 2; i < dt.Columns.Count; i++)
            {
                dr[dt.Columns[i].ColumnName.ToString()] = dt.Compute("Sum([" + dt.Columns[i].ColumnName.ToString() + "])", "Type='PCS'");
            }
            dt.Rows.Add(dr);

            DataRow dr2 = dt.NewRow();
            dr2[dt.Columns[0].ColumnName.ToString()] = "";
            dr2[dt.Columns[1].ColumnName.ToString()] = "<span style='text-align:left'>SET</span>";
            for (int i = 2; i < dt.Columns.Count; i++)
            {
                dr2[dt.Columns[i].ColumnName.ToString()] = dt.Compute("Sum([" + dt.Columns[i].ColumnName.ToString() + "])", "Type='SET'");
            }
            dt.Rows.Add(dr2);

        }
        catch
        {
        }
    }

    public void SetTable(DataTable dt)
    {
        int Is_Projected = 0;
        if (chk_IsProjected.Checked == true)
            Is_Projected = 1;
        else
            Is_Projected = 0;
        string str = "";
        try
        {
            str = " <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            str += " <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border-top: solid 2px #000000'>";

            for (int i = 0; i < dt.Columns.Count; i++)//Set Header Row
            {
                if (i == 0)
                {
                    if (Stage == 2)
                        str += " <td  colspan='2' valign='top' style='font-weight: bold;text-align:left'> Buyer </td>";
                    else
                        str += " <td  colspan='2' valign='top' style='font-weight: bold;text-align:left'> Factory </td>";
                }
                else if (i != 1)
                    str += " <td align='center' valign='top' style='font-weight: bold;text-align:right'>" + dt.Columns[i].ColumnName + "</td>";
            }
            str += " </tr>";
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    str += "<tr>";
                    if (i == dt.Rows.Count - 2 || i == dt.Rows.Count - 1)//set Last Two Rows
                    {
                        string a = "";
                        if (i == dt.Rows.Count - 2)//Set Second Last Row
                            a = "border-bottom: solid 2px #c0c0c0";

                        for (int j = 0; j < dt.Columns.Count; j++)
                        {
                            if (j == 0)
                                str += "<td   align='left' valign='top' Style='font-weight:bold;border-bottom-color:white;font-weight:bold ;background-color: #c0c0c0;" + a + "'>" + dt.Rows[i][j].ToString() + " </td>";
                            else if (j == 1)
                                str += "<td   align='left' valign='top' Style='font-weight:bold;border-bottom-color:white; ;background-color: #c0c0c0;" + a + "'>" + dt.Rows[i][j].ToString() + " </td>";
                            else
                                str += "<td   align='right' valign='top' Style='font-weight:bold;border-bottom-color:white; ;background-color: #c0c0c0;" + a + "'>" + dt.Rows[i][j].ToString() + " </td>";
                        }
                    }
                    else
                    {
                        for (int j = 0; j < dt.Columns.Count; j++)
                        {
                            string Column1Val = dt.Rows[i][j].ToString().Replace("&", "~");

                            string Q_str = "";
                            if (Stage == 2)
                            {
                                if (lbl_BarAreaName2.Text.Trim() != "")
                                    Q_str = "<a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + txt_DateFrom.Text + "&TDate=" + txt_DateTo.Text + "&IsProjected=" + Is_Projected + "&CompCode=" + lbl_BarAreaName2.Text + "&Buyer=" + Column1Val + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a>";
                                else
                                    Q_str = "<a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + txt_DateFrom.Text + "&TDate=" + txt_DateTo.Text + "&IsProjected=" + Is_Projected + "&Buyer=" + Column1Val + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a>";
                            }
                            else if (Stage == 1)
                            {
                                Q_str = "<a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + txt_DateFrom.Text + "&TDate=" + txt_DateTo.Text + "&IsProjected=" + Is_Projected + "&CompCode=" + Column1Val + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a>";
                            }
                            else
                                Q_str = dt.Rows[i][j].ToString();

                            string Factory = "", RowStyle = "", RowStyle2 = "";
                            if ((i % 2) == 0)//Set Even No Row
                            {
                                Factory = dt.Rows[i][j].ToString();// Q_str;
                                RowStyle = "Style='border-bottom-color:white;font-weight:bold '";
                                RowStyle2 = "Style='border-bottom-color:white; '";
                            }
                            else//Set Odd No Row
                            {
                                Factory = "";
                                RowStyle = "Style='border-top-color:white; '";
                                RowStyle2 = "Style='border-top-color:white; '";
                            }

                            if (j == 0)
                                str += "<td   align='left' valign='top' " + RowStyle + "'>" + Factory + " </td>";
                            else if (j == 1)
                                str += "<td   align='left' valign='top' " + RowStyle2 + ">" + dt.Rows[i][j].ToString() + " </td>";
                            else if (j == 2 && dt.Columns[j].ColumnName.Substring(0, 6) == "Before")
                            {
                                string FDate = "01" + dt.Columns[j].ColumnName.Trim().Replace("Before", "-") + "-1990";
                                string TDate = txt_DateFrom.Text;

                                Column1Val = dt.Rows[i][0].ToString().Replace("&", "~");
                                if (Stage == 2 && j != dt.Columns.Count - 1)
                                {
                                    if (j == dt.Columns.Count - 2)
                                    {
                                        //FDate = txt_DateFrom.Text;
                                        TDate = txt_DateTo.Text;
                                    }

                                    if (lbl_BarAreaName2.Text.Trim() != "")
                                        str += "<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + FDate + "&TDate=" + TDate + "&IsProjected=" + Is_Projected + "&CompCode=" + lbl_BarAreaName2.Text + "&Buyer=" + Column1Val + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>";
                                    else
                                        str += "<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + FDate + "&TDate=" + TDate + "&IsProjected=" + Is_Projected + "&Buyer=" + Column1Val + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>";

                                }
                                else if (Stage == 1 && j != dt.Columns.Count - 1)
                                {
                                    if (j == dt.Columns.Count - 2)
                                        TDate = txt_DateTo.Text;
                                    str += "<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + FDate + "&TDate=" + TDate + "&IsProjected=" + Is_Projected + "&CompCode=" + Column1Val + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>";
                                }
                                else
                                {
                                    if (Stage == 1)
                                        str += "<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + txt_DateFrom.Text + "&TDate=" + txt_DateTo.Text + "&IsProjected=" + Is_Projected + "&CompCode=" + Column1Val + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>";
                                    else
                                        str += "<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + txt_DateFrom.Text + "&TDate=" + txt_DateTo.Text + "&IsProjected=" + Is_Projected + "&Buyer=" + Column1Val + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>";
                                }
                            }
                            else
                            {
                                Column1Val = dt.Rows[i][0].ToString().Replace("&", "~");
                                if (Stage == 2 && j != dt.Columns.Count - 1)
                                {
                                    if (j == dt.Columns.Count - 2)
                                    {
                                        string TDate = txt_DateTo.Text;
                                        if (lbl_BarAreaName2.Text.Trim() != "")
                                            str += "<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=01-" + dt.Columns[j].ColumnName.Trim() + "&TDate=" + TDate + "&IsProjected=" + Is_Projected + "&CompCode=" + lbl_BarAreaName2.Text + "&Buyer=" + Column1Val + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>";
                                        else
                                            str += "<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=01-" + dt.Columns[j].ColumnName.Trim() + "&TDate=" + TDate + "&IsProjected=" + Is_Projected + "&Buyer=" + Column1Val + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>";
                                    }
                                    else
                                    {
                                        int monthindex = Convert.ToDateTime("15-" + dt.Columns[j].ColumnName.Trim()).Month;
                                        int totalDays = System.DateTime.DaysInMonth(Convert.ToInt32(dt.Columns[j].ColumnName.Trim().Substring(4)), monthindex);

                                        string TDate = totalDays + "-" + dt.Columns[j].ColumnName.Trim();
                                        if (lbl_BarAreaName2.Text.Trim() != "")
                                            str += "<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=01-" + dt.Columns[j].ColumnName.Trim() + "&TDate=" + TDate + "&IsProjected=" + Is_Projected + "&CompCode=" + lbl_BarAreaName2.Text + "&Buyer=" + Column1Val + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>";
                                        else
                                            str += "<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=01-" + dt.Columns[j].ColumnName.Trim() + "&TDate=" + TDate + "&IsProjected=" + Is_Projected + "&Buyer=" + Column1Val + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>";
                                    }
                                }
                                else if (Stage == 1 && j != dt.Columns.Count - 1)
                                {
                                    if (j == dt.Columns.Count - 2)
                                    {
                                        string TDate = txt_DateTo.Text;
                                        str += "<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=01-" + dt.Columns[j].ColumnName.Trim() + "&TDate=" + TDate + "&IsProjected=" + Is_Projected + "&CompCode=" + Column1Val + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>";
                                    }
                                    else
                                    {
                                        int monthindex = Convert.ToDateTime("15-" + dt.Columns[j].ColumnName.Trim()).Month;
                                        int totalDays = System.DateTime.DaysInMonth(Convert.ToInt32(dt.Columns[j].ColumnName.Trim().Substring(4)), monthindex);

                                        string TDate = totalDays + "-" + dt.Columns[j].ColumnName.Trim();

                                        str += "<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=01-" + dt.Columns[j].ColumnName.Trim() + "&TDate=" + TDate + "&IsProjected=" + Is_Projected + "&CompCode=" + Column1Val + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>";
                                    }
                                }
                                else
                                {
                                    if (Stage == 1)
                                        str += "<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + txt_DateFrom.Text + "&TDate=" + txt_DateTo.Text + "&IsProjected=" + Is_Projected + "&CompCode=" + Column1Val + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>";
                                    else if (Stage == 2 && Mode == "")
                                        str += "<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + txt_DateFrom.Text + "&TDate=" + txt_DateTo.Text + "&IsProjected=" + Is_Projected + "&CompCode=" + lbl_BarAreaName2.Text + "&Buyer=" + Column1Val + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>";
                                    else if (Stage == 2 && Mode == "BUYERWISE")
                                        str += "<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + txt_DateFrom.Text + "&TDate=" + txt_DateTo.Text + "&IsProjected=" + Is_Projected + "&Buyer=" + Column1Val + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>";

                                    else
                                        str += "<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + txt_DateFrom.Text + "&TDate=" + txt_DateTo.Text + "&IsProjected=" + Is_Projected + "&Buyer=" + Column1Val + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>";

                                }
                            }
                        }
                    }
                    str += " </tr>";
                }
            }
        }
        catch
        {
        }
        Literal1.Text = str;
    }
    #endregion

    #region Methods : Graph Part
    public void CreateGraph(DataTable dt, string Bar1, string Bar2)
    {
        try
        {
            if (dt.Rows.Count > 0)
            {
                DataList1.DataSource = dt;
                DataList1.DataBind();

                int max_Bar1 = Convert.ToInt32(dt.Compute("MAX(" + Bar1 + ")", ""));

                int max = max_Bar1;

                int count = DataList1.Items.Count;
                for (int i = 0; i < count; i++)
                {
                    LinkButton lnkbtn_Bar1 = (LinkButton)DataList1.Items[i].FindControl("lnkbtn_Bar1");
                    Label lbl_Bar1 = (Label)DataList1.Items[i].FindControl("lbl_Bar1");
                    try
                    {
                        decimal per_Bar1 = (Convert.ToDecimal(lbl_Bar1.Text) * 100) / Convert.ToDecimal(max);

                        lnkbtn_Bar1.Height = (int)((per_Bar1 * 300) / 100);
                    }
                    catch
                    {
                    }

                }

                decimal sum_Bar1 = Convert.ToDecimal(dt.Compute("SUM(" + Bar1 + ")", ""));
                decimal per_SumCost = (sum_Bar1 * 100) / sum_Bar1;
                lbl_bottamBar1.Width = (int)((per_SumCost * 450) / 100);
                lbl_bottamBar1Value.Text = Math.Round(sum_Bar1).ToString();
            }
        }
        catch
        {
        }
    }
    #endregion

    #region Texbox Event
    protected void txt_DateFrom_TextChanged(object sender, EventArgs e)
    {
        if (img_ViewType.ImageUrl == "~/images/GraphView.png")
            img_ViewType.ImageUrl = "~/images/GridView.jpg";
        else
            img_ViewType.ImageUrl = "~/images/GraphView.png";
        BindData();
    }

    protected void txt_DateTo_TextChanged(object sender, EventArgs e)
    {
        if (img_ViewType.ImageUrl == "~/images/GraphView.png")
            img_ViewType.ImageUrl = "~/images/GridView.jpg";
        else
            img_ViewType.ImageUrl = "~/images/GraphView.png";
        BindData();
    }
    #endregion

    #region Image Button Event
    protected void imgbtn_Refress_Click(object sender, ImageClickEventArgs e)
    {
        if (img_ViewType.ImageUrl == "~/images/GraphView.png")
            img_ViewType.ImageUrl = "~/images/GridView.jpg";
        else
            img_ViewType.ImageUrl = "~/images/GraphView.png";

        BindData();
    }

    protected void imbbtn_Back_Click(object sender, ImageClickEventArgs e)
    {
        if (Stage == 2 && tbl_Graph.Visible == true)
        {
            BindData();
        }
        else
        {
            if (tbl_Graph.Visible == true)
            {
                if (img_ViewType.ImageUrl == "~/images/GraphView.png")
                    img_ViewType.ImageUrl = "~/images/GridView.jpg";
                else
                    img_ViewType.ImageUrl = "~/images/GraphView.png";
            }
            Stage = Pre_Stage;
            if (Stage == 2)
            {
                ViewState["Filter"] = PreFilter;
                Pre_Stage = 1;
                lbl_BarAreaName.Text = PreFilter;
                lbl_BarAreaName2.Text = PreFilter;
            }
            else if (Stage == 1)
            {
                Pre_Stage = 0;
                lbl_BarAreaName.Text = "";
            }
            BindData();
        }
    }

    protected void imgbtn_Home_Click(object sender, ImageClickEventArgs e)
    {
        if (img_ViewType.ImageUrl == "~/images/GraphView.png")
            img_ViewType.ImageUrl = "~/images/GridView.jpg";
        else
            img_ViewType.ImageUrl = "~/images/GraphView.png";
        Pre_Stage = 0;
        Stage = 1;
        PreFilter = "";
        BindData();
    }

    protected void img_ViewType_Click(object sender, ImageClickEventArgs e)
    {
        //BindData();
        Response.Redirect("UnshippedDetail.aspx?PopupEnable=1");
    }
    #endregion

    #region Checkbox Event
    protected void chk_IsProjected_CheckedChanged(object sender, EventArgs e)
    {
        if (img_ViewType.ImageUrl == "~/images/GraphView.png")
            img_ViewType.ImageUrl = "~/images/GridView.jpg";
        else
            img_ViewType.ImageUrl = "~/images/GraphView.png";
        BindData();
    }
    #endregion

    #region Datalist Event : Link Buntton
    protected void lnkbtn_Bar1_Click(object sender, EventArgs e)
    {
        LinkButton lnkbtn_Bar1 = (LinkButton)sender;
        DataListItem gvRow = (DataListItem)lnkbtn_Bar1.NamingContainer;
        LinkButton lnkbtn_BarAreaName = (LinkButton)gvRow.FindControl("lnkbtn_BarAreaName");




        if (Stage == 1)
        {

            Pre_Stage = Stage;
            ViewState["Filter"] = lnkbtn_BarAreaName.Text;
            lbl_BarAreaName.Text = lnkbtn_BarAreaName.Text;
            lbl_BarAreaName2.Text = lnkbtn_BarAreaName.Text;
            if (Request.QueryString["Mode"] == "PREMISESWISE")
            {
                int Is_Projected = 0;
                if (chk_IsProjected.Checked == true)
                    Is_Projected = 1;
                else
                    Is_Projected = 0;
                string url = "../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + txt_DateFrom.Text + "&TDate=" + txt_DateTo.Text + "&IsProjected=" + Is_Projected + "&CompCode=" + ViewState["Filter"].ToString().Trim().Replace("&", "~") + " ";
                string s = "window.open('" + url + "', 'Powpup', 'width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "popopupop", s, true);
            }
            else
            {
                Pre_Stage = Stage;
                ViewState["CompCode"] = lnkbtn_BarAreaName.Text;
                PreFilter = lnkbtn_BarAreaName.Text;
                Stage = 2;
                img_ViewType.ImageUrl = "~/images/GridView.jpg";
                BindData();
            }
        }
        else if (Stage == 2)
        {
            ViewState["Filter"] = lnkbtn_BarAreaName.Text;
            if (Request.QueryString["Mode"] == "PREMISESWISE")
            {
                lbl_BarAreaName.Text = lnkbtn_BarAreaName.Text;
                lbl_BarAreaName2.Text = lnkbtn_BarAreaName.Text;
            }
            if (Request.QueryString["Mode"] == "BUYERWISE")
            {
                int Is_Projected = 0;
                if (chk_IsProjected.Checked == true)
                    Is_Projected = 1;
                else
                    Is_Projected = 0;



                string url = "";
                if (ViewState["CompCode"] != null)
                    url = "../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + txt_DateFrom.Text + "&TDate=" + txt_DateTo.Text + "&IsProjected=" + Is_Projected + "&CompCode=" + ViewState["CompCode"].ToString().Trim() + " &Buyer=" + ViewState["Filter"].ToString().Trim().Replace("&", "~") + "";
                else
                    url = "../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + txt_DateFrom.Text + "&TDate=" + txt_DateTo.Text + "&IsProjected=" + Is_Projected + "&Buyer=" + ViewState["Filter"].ToString().Trim().Replace("&", "~") + "";
                string s = "window.open('" + url + "', 'Powpup', 'width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "popopupop", s, true);
            }
            else
            {
                Stage = 3;
                img_ViewType.ImageUrl = "~/images/GraphView.png";
                BindData();
            }
        }
        else
        {
            int Is_Projected = 0;
            if (chk_IsProjected.Checked == true)
                Is_Projected = 1;
            else
                Is_Projected = 0;
            string url = "../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + txt_DateFrom.Text + "&TDate=" + txt_DateTo.Text + "&IsProjected=" + Is_Projected + "&CompCode=" + ViewState["CompCode"].ToString().Trim() + "&Buyer=" + ViewState["Filter"].ToString().Trim() + "&Style=" + lnkbtn_BarAreaName.Text.Replace("&", "~") + "";
            string s = "window.open('" + url + "', 'Powpup', 'width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "popopupop", s, true);


        }


    }

    protected void lnkbtn_BarAreaName_Click(object sender, EventArgs e)
    {

        LinkButton lnkbtn_BarAreaName = (LinkButton)sender;



        if (Stage == 1)
        {
            Pre_Stage = Stage;
            ViewState["Filter"] = lnkbtn_BarAreaName.Text;
            lbl_BarAreaName.Text = lnkbtn_BarAreaName.Text;
            lbl_BarAreaName2.Text = lnkbtn_BarAreaName.Text;
            if (Request.QueryString["Mode"] == "PREMISESWISE")
            {
                int Is_Projected = 0;
                if (chk_IsProjected.Checked == true)
                    Is_Projected = 1;
                else
                    Is_Projected = 0;
                string url = "../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + txt_DateFrom.Text + "&TDate=" + txt_DateTo.Text + "&IsProjected=" + Is_Projected + "&CompCode=" + ViewState["Filter"].ToString().Trim().Replace("&", "~") + "";
                string s = "window.open('" + url + "', 'Powpup', 'width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "popopupop", s, true);
            }
            else
            {

                ViewState["CompCode"] = lnkbtn_BarAreaName.Text;
                PreFilter = lnkbtn_BarAreaName.Text;
                Stage = 2;
                img_ViewType.ImageUrl = "~/images/GridView.jpg";
                BindData();

            }
        }
        else if (Stage == 2)
        {
            Pre_Stage = Stage;
            ViewState["Filter"] = lnkbtn_BarAreaName.Text;
            lbl_BarAreaName.Text = lnkbtn_BarAreaName.Text;
            lbl_BarAreaName2.Text = lnkbtn_BarAreaName.Text;
            if (Request.QueryString["Mode"] == "BUYERWISE")
            {
                int Is_Projected = 0;
                if (chk_IsProjected.Checked == true)
                    Is_Projected = 1;
                else
                    Is_Projected = 0;
                string url = "";
                if (ViewState["CompCode"] != null)
                    url = "../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + txt_DateFrom.Text + "&TDate=" + txt_DateTo.Text + "&IsProjected=" + Is_Projected + "&CompCode=" + ViewState["CompCode"].ToString().Trim() + " &Buyer=" + ViewState["Filter"].ToString().Trim().Replace("&", "~") + " ";
                else
                    url = "../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + txt_DateFrom.Text + "&TDate=" + txt_DateTo.Text + "&IsProjected=" + Is_Projected + " &Buyer=" + ViewState["Filter"].ToString().Trim().Replace("&", "~") + " ";
                string s = "window.open('" + url + "', 'Powpup', 'width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "popopupop", s, true);
            }
            else
            {
                Stage = 3;
                img_ViewType.ImageUrl = "~/images/GraphView.png";
                BindData();
            }
        }
        else
        {
            int Is_Projected = 0;
            if (chk_IsProjected.Checked == true)
                Is_Projected = 1;
            else
                Is_Projected = 0;
            string url = "../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + txt_DateFrom.Text + "&TDate=" + txt_DateTo.Text + "&IsProjected=" + Is_Projected + "&CompCode=" + ViewState["CompCode"].ToString().Trim() + "&Buyer=" + ViewState["Filter"].ToString().Trim() + "&Style=" + lnkbtn_BarAreaName.Text.Replace("&", "~") + "";
            string s = "window.open('" + url + "', 'Powpup', 'width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "popopupop", s, true);


        }


    }
    #endregion


}