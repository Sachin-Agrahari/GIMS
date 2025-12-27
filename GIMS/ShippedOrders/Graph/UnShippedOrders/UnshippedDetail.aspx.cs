using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShippedOrders_Graph_UnShippedOrders_UnshippedDetail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string FDate = DateTime.Now.AddDays(-30).ToString("dd-MMM-yyyy");
            string TDate = DateTime.Now.AddDays(30).ToString("dd-MMM-yyyy");
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + FDate + "','" + TDate + "');", true);
        }
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindData(string FDate, string TDate, string Mode, string Is_Projected, string Filter, int Stage)
    {
        string str = "";
        if (Mode == "BUYERWISE")
            str = "sp_OrderQtyGraph '" + FDate + "','" + TDate + "','" + Is_Projected + "','" + 5 + "','" + Filter.Trim() + "'";
        else
            str = "sp_OrderQtyGraph '" + FDate + "','" + TDate + "','" + Is_Projected + "','" + 4 + "','" + Filter.Trim() + "'";
            //str = "sp_OrderQtyGraph '" + FDate + "','" + TDate + "','" + Is_Projected + "','" + 5 + "','" + Filter.Trim() + "'";
        
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        SetMissingRows(dt);
        string Header1 = dt.Columns[0].ColumnName;
        DataView dv = new DataView(dt);
        dv.Sort = Header1 + " ASC";
        DataTable dtt = dv.ToTable();
        AddTotalRow(dtt);

        return SetTable(dtt, FDate, TDate, Is_Projected, Mode, Stage, Filter.Trim()).ToString();

    }


    #region Methods : Report Part
    public static DataTable SetMissingRows(DataTable dt)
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
        return dt;
    }

    public static DataTable AddTotalRow(DataTable dt)
    {
        try
        {
            DataRow dr = dt.NewRow();
            dr[dt.Columns[0].ColumnName.ToString()] = "<span style='text-align:left'>Total</span>";
            dr[dt.Columns[1].ColumnName.ToString()] = "<span style='text-align:left'>PCS</span>";
            for (int i = 2; i < dt.Columns.Count; i++)
            {               

                dr[dt.Columns[i].ColumnName.ToString()] = dt.Compute("Sum([" + dt.Columns[i].ColumnName.ToString() + "])", "Type Like 'PCS%' ");
            }
            dt.Rows.Add(dr);

            DataRow dr2 = dt.NewRow();
            dr2[dt.Columns[0].ColumnName.ToString()] = "";
            dr2[dt.Columns[1].ColumnName.ToString()] = "<span style='text-align:left'>SET</span>";
            for (int i = 2; i < dt.Columns.Count; i++)
            {
                dr2[dt.Columns[i].ColumnName.ToString()] = dt.Compute("Sum([" + dt.Columns[i].ColumnName.ToString() + "])", "Type Like 'SET%'");
            }
            dt.Rows.Add(dr2);

        }
        catch
        {
        }
        return dt;
    }

    public static string SetTable(DataTable dt, string FDate, string TDate, string Is_Projected, string Mode, int Stage,string Filter)
    {
        
       // string str = "";
        StringBuilder str = new StringBuilder();
        try
        {
            string Class = "";
            Class = Filter.Trim().Replace(" ", "").Replace(".", "").Replace("/", "");
            str.Append(" <table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;' id='" + Class + "' class='" + Class + "'>");
            
            if (Stage == 2)
            {                
                str.Append(" <tr><td colspan=" + (dt.Columns.Count ) + ">  </td></tr>");
                str.Append(" <tr  style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border-top: solid 2px #000000'><td  colspan=" + (dt.Columns.Count) + "> <b>" + Filter.Trim() + " </b><span style='Float:right;'><img src='/images/Delete.png' style='width:20px;height:20px' onClick='StyleDisplay(\"" + Class + "\")' /></span> </td></tr>");                
            }

            str.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border-top: solid 2px #000000' >");//class='" + Class + "'

            for (int i = 0; i < dt.Columns.Count; i++)//Set Header Row
            {
                if (i == 0)
                {
                    if (Stage == 2)
                        str.Append("<td  colspan='2' valign='top' style='font-weight: bold;text-align:left;'> Buyer </td>");
                    else
                        str.Append("<td  colspan='2' valign='top' style='font-weight: bold;text-align:left;'> Factory </td>");
                }
                else if (i != 1)
                    str.Append("<td align='center' valign='top' style='font-weight: bold;text-align:right'>" + dt.Columns[i].ColumnName + "</td>");
            }
            str.Append("</tr>");

            if (dt.Rows.Count > 0)
            {
                string MinDate = "",QtyType="";
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    str.Append("<tr class='" + Class + "'>");
                    if (i == dt.Rows.Count - 2 || i == dt.Rows.Count - 1)//set Last Two Rows
                    {
                        string a = "";
                        if (i == dt.Rows.Count - 2)//Set Second Last Row
                            a = "border-bottom: solid 2px #c0c0c0";

                        for (int j = 0; j < dt.Columns.Count; j++)
                        {
                            if (j == 0)
                                str.Append("<td   align='left' valign='top' Style='font-weight:bold;border-bottom-color:white;font-weight:bold ;background-color: #c0c0c0;" + a + "'>" + dt.Rows[i][j].ToString() + " </td>");
                            else if (j == 1)
                                str.Append("<td   align='left' valign='top' Style='font-weight:bold;border-bottom-color:white; ;background-color: #c0c0c0;" + a + "'>" + dt.Rows[i][j].ToString() + " </td>");
                            else
                                str.Append("<td   align='right' valign='top' Style='font-weight:bold;border-bottom-color:white; ;background-color: #c0c0c0;" + a + "'>" + dt.Rows[i][j].ToString() + " </td>");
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
                                Q_str = "<a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + FDate + "&TDate=" + TDate + "&IsProjected=" + Is_Projected + "&Buyer=" + Column1Val + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a>";
                            }
                            else if (Stage == 1)
                            {
                                Q_str = "<a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + FDate + "&TDate=" + TDate + "&IsProjected=" + Is_Projected + "&CompCode=" + Column1Val + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a>";
                            }
                            else
                                Q_str = dt.Rows[i][j].ToString();

                            string Factory = "", RowStyle = "style='width:115px'", RowStyle2 = "style='width:30px'";
                            if ((i % 2) == 0)//Set Even No Row
                            {
                                Factory = dt.Rows[i][j].ToString();// Q_str;
                                RowStyle = "Style='border-bottom-color:white;font-weight:bold;width:115px'";
                                RowStyle2 = "Style='border-bottom-color:white;width:30px'";
                            }
                            else//Set Odd No Row
                            {
                                Factory = "";
                                RowStyle = "Style='border-top-color:white;width:115px'";
                                RowStyle2 = "Style='border-top-color:white;width:30px'";
                            }

                            if (j == 0)
                                str.Append("<td   align='left' valign='top' " + RowStyle + "'  > <a href=\"#\" onClick='PremisesClick(\"" + Factory.Trim().Replace(" ", "").Replace(".", "").Replace("/", "") + "\",\"" + Factory + "\")' >" + Factory + " </a> </td>");
                            else if (j == 1)
                            {
                                string[] arr = dt.Rows[i][j].ToString().Split('*');
                                if (arr.Length > 1)
                                MinDate = dt.Rows[i][j].ToString().Split('*')[1];
                                QtyType = dt.Rows[i][j].ToString().Split('*')[0];
                                str.Append("<td   align='left' valign='top' " + RowStyle2 + ">" + dt.Rows[i][j].ToString().Split('*')[0] + " </td>");
                            }

                            else if (j == 2 && dt.Columns[j].ColumnName.Substring(0, 6) == "Before")
                            {
                                string FDat = "";
                                if (MinDate == "")
                                    FDat = FDate;
                                else
                                    FDat = MinDate;

                                string TDat = Convert.ToDateTime(FDate).AddDays(-1).ToString("dd-MMM-yyyy");
                                Column1Val = dt.Rows[i][0].ToString().Replace("&", "~");

                                if (Stage == 2 && j != dt.Columns.Count - 1)
                                {
                                    str.Append("<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + FDat + "&TDate=" + TDat + "&IsProjected=" + Is_Projected + "&CompCode=" + Filter.Trim() + "&Buyer=" + Column1Val + "&Type=" + QtyType + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>");

                                }
                                else if (Stage == 1 && j != dt.Columns.Count - 1)
                                {
                                    str.Append("<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + FDat + "&TDate=" + TDat + "&IsProjected=" + Is_Projected + "&CompCode=" + Column1Val + "&Type=" + QtyType + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>");
                                }
                                else
                                {
                                    if (Stage == 1)
                                        str.Append("<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + FDat + "&TDate=" + TDat + "&IsProjected=" + Is_Projected + "&CompCode=" + Column1Val + "&Type=" + QtyType + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>");
                                    else
                                        str.Append("<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + FDat + "&TDate=" + TDat + "&IsProjected=" + Is_Projected + "&CompCode=" + Filter.Trim() + "&Buyer=" + Column1Val + "&Type=" + QtyType + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>");
                                }
                            }
                            else
                            {
                                Column1Val = dt.Rows[i][0].ToString().Replace("&", "~");
                                if (Stage == 2 && j != dt.Columns.Count - 1)
                                {
                                    if (j == dt.Columns.Count - 2)
                                    {
                                        str.Append("<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=01-" + dt.Columns[j].ColumnName.Trim() + "&TDate=" + TDate + "&IsProjected=" + Is_Projected + "&CompCode=" + Filter.Trim() + "&Buyer=" + Column1Val + "&Type=" + QtyType + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>");
                                    }
                                    else
                                    {
                                        int monthindex = Convert.ToDateTime("15-" + dt.Columns[j].ColumnName.Trim()).Month;
                                        int totalDays = System.DateTime.DaysInMonth(Convert.ToInt32(dt.Columns[j].ColumnName.Trim().Substring(4)), monthindex);

                                        string TDat = totalDays + "-" + dt.Columns[j].ColumnName.Trim();
                                        str.Append("<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=01-" + dt.Columns[j].ColumnName.Trim() + "&TDate=" + TDat + "&IsProjected=" + Is_Projected + "&CompCode=" + Filter.Trim() + "&Buyer=" + Column1Val + "&Type=" + QtyType + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>");
                                    }
                                }
                                else if (Stage == 1 && j != dt.Columns.Count - 1)
                                {
                                    
                                    if (j == dt.Columns.Count - 2)
                                    {
                                        str.Append("<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=01-" + dt.Columns[j].ColumnName.Trim() + "&TDate=" + TDate + "&IsProjected=" + Is_Projected + "&CompCode=" + Column1Val + "&Type=" + QtyType + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>");
                                    }
                                    else
                                    {
                                        int monthindex = Convert.ToDateTime("15-" + dt.Columns[j].ColumnName.Trim()).Month;
                                        int totalDays = System.DateTime.DaysInMonth(Convert.ToInt32(dt.Columns[j].ColumnName.Trim().Substring(4)), monthindex);
                                        int currMonthindex = Convert.ToDateTime(FDate).Month;
                                        string TDat = totalDays + "-" + dt.Columns[j].ColumnName.Trim();

                                        if (currMonthindex == monthindex)
                                            str.Append("<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + FDate + "&TDate=" + TDat + "&IsProjected=" + Is_Projected + "&CompCode=" + Column1Val + "&Type=" + QtyType + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>");
                                        else
                                            str.Append("<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=01-" + dt.Columns[j].ColumnName.Trim() + "&TDate=" + TDat + "&IsProjected=" + Is_Projected + "&CompCode=" + Column1Val + "&Type=" + QtyType + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>");
                                    }

                                }
                                else
                                {
                                    string FDat = "";
                                    if (MinDate == "")
                                        FDat = FDate;
                                    else
                                        FDat = MinDate;

                                    if (Stage == 1)
                                        str.Append("<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + FDat + "&TDate=" + TDate + "&IsProjected=" + Is_Projected + "&CompCode=" + Column1Val + "&Type=" + QtyType + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>");
                                    else if (Stage == 2 && Mode == "")
                                        str.Append("<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + FDat + "&TDate=" + TDate + "&IsProjected=" + Is_Projected + "&CompCode=" + Column1Val + "&Buyer=" + Column1Val + "&Type=" + QtyType + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>");
                                    else if (Stage == 2 && Mode == "BUYERWISE")
                                        str.Append("<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + FDat + "&TDate=" + TDate + "&IsProjected=" + Is_Projected + "&CompCode=" + Filter.Trim() + "&Buyer=" + Column1Val + "&Type=" + QtyType + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>");
                                    else
                                        str.Append("<td   align='right' valign='top' " + RowStyle2 + "><a href=\"#\" onClick=\"javascript:window.open('../../Report/UnShippedOrders_StyleWise/DefaultPopup.aspx?FDate=" + FDat + "&TDate=" + TDate + "&IsProjected=" + Is_Projected + "&Buyer=" + Column1Val + "&Type=" + QtyType + "','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')\" >" + dt.Rows[i][j].ToString() + "</a> </td>");

                                }
                            }
                        }
                    }
                    str.Append(" </tr>");
                }
            }
        }
        catch
        {
        }
       return str.ToString();
    }

    #endregion
}