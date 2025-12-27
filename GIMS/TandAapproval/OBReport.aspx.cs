using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

using Microsoft.ApplicationBlocks.Data;
using Telerik.Web.UI;
public partial class Production_OBEntry : System.Web.UI.Page
{
    int Permission = 1;

    GGWebService a = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        string str_Permission = "Select PARENT_NODE from TBL_USER_Permissions_New where LOGIN_NAME = '" + Session["LoginName"].ToString() + "' and PageText = 'ACTUAL v/s PLANNED' ";
        string[] ret_str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Permission).ToString().Split(',');

        if (ret_str.Contains("All"))
            Permission = 1;
        else if (ret_str.Contains("View"))
            Permission = 0;
        else
            Permission = 0;

        if (!IsPostBack)
        {
            DataTable Dt = new DataTable();
            Dt = a.GetPremises(ddlDepart.SelectedValue);
            ddlPremises.DataSource = Dt;
            ddlPremises.DataTextField = "PREMISES";
            ddlPremises.DataValueField = "CompCode";
            ddlPremises.DataBind();

            ddlPremises.SelectedValue = Session["CookieConnection"].ToString();

            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            BindGrid();
        }


    }
    protected void BtnView_Click(object sender, EventArgs e)
    {
        BindGrid();
    }

    public void BindGrid()
    {
        lbl_Date.Text = "Date : " + txtDate.Text;
        lbl_Dept.Text = "Department : " + ddlDepart.Text;
        try
        {
            DataTable Dtt = new DataTable();
            Dtt = a.GetHourGird(ddlPremises.Text, txtDate.Text, "5","8");
            Dtt.Columns.Remove("H9");
            Dtt.Columns.Remove("H10");
            Dtt.Columns.Remove("H11");
            Dtt.Columns.Remove("H12");


            DataTable Dt = AddTotalRow(Dtt);
            var URL = "javascript:window.open('ProductionWiseEntryPopup.aspx?Type=View&Department=" + ddlDepart.Text + "&Date=" + txtDate.Text + "";
            string str = "<Table  style='border:1px solid black;border-collapse:collapse;width:100%;'> ";
            str += "<tr><th class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;'  >  Permises </th> ";
            str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left' > LineNo </th> ";
            str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H1 </th> ";
            str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H2 </th> ";
            str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H3 </th> ";
            str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H4 </th> ";
            str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H5 </th> ";
            str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H6 </th> ";
            str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H7 </th> ";
            str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H8 </th> ";
            //str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H9 </th> ";
            //str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H10 </th> ";
            //str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H11 </th> ";
            //str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > H12 </th> ";
            str += "<th class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > Total </th> </tr> ";

            string compcode = "";

            if (Dt.Rows.Count > 0)
            {
                for (int i = 0; i < Dt.Rows.Count; i++)
                {
                    if (Permission == 1)
                    {
                        #region Edit Permission
                        if (i != 0)//Grouping of Permises(Rowspan exculde first row)
                        {
                            if (Dt.Rows[i]["CompCode"].ToString() == compcode)//Grouping of Permises 
                            {
                                if ((i % 2) == 0)//Chnaging Alternate Row Color
                                    str += "<tr style='background:#F1F9FE'> ";
                                else
                                    str += "<tr>  ";
                            }
                            else
                            {
                                compcode = Dt.Rows[i]["CompCode"].ToString();
                                DataView dv = new DataView(Dt);//For getting Grouping row count
                                dv.RowFilter = "CompCode='" + compcode + "'";
                                string rowspan_count = "";
                                if (compcode != "Total")
                                {
                                    rowspan_count = dv.Count.ToString();
                                    if ((i % 2) == 0)//Chnaging Alternate Row Color
                                        str += "<tr style='background:#F1F9FE'><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                                    else
                                        str += "<tr><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                                }
                                else
                                {
                                    rowspan_count = "1";
                                    if ((i % 2) == 0)//Chnaging Alternate Row Color
                                        str += "<tr style='background:#bfbbbb'><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                                    else
                                        str += "<tr style='background:#bfbbbb'><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                                }
                            }
                        }
                        else//Grouping of Permises(First Rowspan)
                        {
                            compcode = Dt.Rows[i]["CompCode"].ToString();
                            DataView dv = new DataView(Dt);//For getting Grouping row count
                            dv.RowFilter = "CompCode='" + compcode + "'";
                            string rowspan_count = "";

                            rowspan_count = dv.Count.ToString();
                            if ((i % 2) == 0)//Chnaging Alternate Row Color
                                str += "<tr style='background:#F1F9FE'><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                            else
                                str += "<tr><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                        }
                        //Loop on columns for seting values
                        for (int c = 1; c < Dt.Columns.Count; c++)
                        {
                            if (c != Dt.Columns.Count - 1)// For Last column design
                            {
                                if (c == 1)// For line No left align
                                {
                                    if (Dt.Rows[i][0].ToString().Trim() != "Total")//Set Total Row Design
                                        str += " <td style='border:1px solid black; text-decoration: underline; padding-right: 5px;' align='left' > <a herf=\"#\" onClick=\"" + URL + "&LineNO=" + Dt.Rows[i][1].ToString() + "&Hour=" + (c - 1).ToString() + "&Premises=" + Dt.Rows[i][0].ToString() + "','mywindow','width=800,height=500,scrollbars=1')\">" + Dt.Rows[i][c].ToString() + "</a></td>";
                                    else
                                        str += " <td style='border:1px solid black;  padding-right: 5px;font-weight:Bold' align='left' > " + Dt.Rows[i][c].ToString() + " </td>";
                                }
                                else
                                {
                                    if (Dt.Rows[i][0].ToString().Trim() != "Total") //Set Total Row Design
                                        str += " <td style='border:1px solid black; text-decoration: underline; padding-right: 5px;' align='right' > <a herf=\"#\" onClick=\"" + URL + "&LineNO=" + Dt.Rows[i][1].ToString() + "&Hour=" + (c - 1).ToString() + "&Premises=" + Dt.Rows[i][0].ToString() + "','mywindow','width=800,height=500,scrollbars=1')\">" + Dt.Rows[i][c].ToString() + "</a></td>";
                                    else
                                        str += " <td style='border:1px solid black;   padding-right: 5px;font-weight:Bold' align='right' > " + Dt.Rows[i][c].ToString() + " </td>";
                                }
                            }
                            else
                            {
                                if (c == 1)// For line No left align
                                    str += " <td style='border:1px solid black; padding-right: 5px;text-align:right;font-weight:Bold' align='left' > " + Dt.Rows[i][c].ToString() + "</td>";
                                else
                                    str += " <td style='border:1px solid black; padding-right: 5px;text-align:right;font-weight:Bold' align='right' > " + Dt.Rows[i][c].ToString() + "</td>";
                            }
                        }
                        str += " </tr>";
                        #endregion
                    }
                    else
                    {
                        #region View Permission
                        if (i != 0)//Grouping of Permises(Rowspan exculde first row)
                        {
                            if (Dt.Rows[i]["CompCode"].ToString() == compcode)//Grouping of Permises 
                            {
                                if ((i % 2) == 0)//Chnaging Alternate Row Color
                                    str += "<tr style='background:#F1F9FE'> ";
                                else
                                    str += "<tr> ";
                            }
                            else
                            {
                                compcode = Dt.Rows[i]["CompCode"].ToString();
                                DataView dv = new DataView(Dt);//For getting Grouping row count
                                dv.RowFilter = "CompCode='" + compcode + "'";
                                string rowspan_count = "";
                                if (compcode.Trim() != "Total")
                                {
                                    rowspan_count = dv.Count.ToString();
                                    if ((i % 2) == 0)//Chnaging Alternate Row Color
                                        str += "<tr style='background:#F1F9FE'><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                                    else
                                        str += "<tr><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                                }
                                else
                                {
                                    rowspan_count = "1";
                                    if ((i % 2) == 0)//Chnaging Alternate Row Color
                                        str += "<tr style='background:#bfbbbb'><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                                    else
                                        str += "<tr style='background:#bfbbbb'><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                                }
                            }
                        }
                        else
                        {
                            compcode = Dt.Rows[i]["CompCode"].ToString();
                            DataView dv = new DataView(Dt);//For getting Grouping row count
                            dv.RowFilter = "CompCode='" + compcode + "'";
                            string rowspan_count = "";

                            rowspan_count = dv.Count.ToString();
                            if ((i % 2) == 0)//Chnaging Alternate Row Color
                                str += "<tr style='background:#F1F9FE'><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                            else
                                str += "<tr><td rowspan='" + rowspan_count + "' style='border:1px solid black; padding-left: 10px' >  " + Dt.Rows[i][0].ToString() + " </td> ";
                        }
                        for (int c = 1; c < Dt.Columns.Count; c++)
                        {
                            if (c != Dt.Columns.Count - 1)// For Last column design
                            {
                                if (Dt.Rows[i][c].ToString() != "0")
                                {
                                    if (c == 1)// For line No left align
                                    {
                                        if (Dt.Rows[i][0].ToString().Trim() != "Total")//Set Total Row Design
                                            str += " <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='left' > <a herf=\"#\" onClick=\"" + URL + "&LineNO=" + Dt.Rows[i][1].ToString() + "&Hour=" + (c - 1).ToString() + "&Premises=" + Dt.Rows[i][0].ToString() + "','mywindow','width=800,height=500,scrollbars=1')\">" + Dt.Rows[i][c].ToString() + "</a></td>";
                                        else
                                            str += " <td  style='border:1px solid black;  padding-right: 5px;font-weight:Bold' align='left' > " + Dt.Rows[i][c].ToString() + "</td>";
                                    }
                                    else
                                    {
                                        if (Dt.Rows[i][0].ToString().Trim() != "Total")//Set Total Row Design
                                            str += " <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='right' > <a herf=\"#\" onClick=\"" + URL + "&LineNO=" + Dt.Rows[i][1].ToString() + "&Hour=" + (c - 1).ToString() + "&Premises=" + Dt.Rows[i][0].ToString() + "','mywindow','width=800,height=500,scrollbars=1')\">" + Dt.Rows[i][c].ToString() + "</a></td>";
                                        else
                                            str += " <td  style='border:1px solid black;  padding-right: 5px;font-weight:Bold' align='right' > " + Dt.Rows[i][c].ToString() + " </td>";
                                    }
                                }
                                else// For Last column design
                                {
                                    str += " <td  style='border:1px solid black; text-decoration: underline; padding-right: 5px' align='right' >  </td>";
                                }
                            }
                            else
                            {
                                if (Dt.Rows[i][c].ToString() != "0")
                                    str += " <td   style='border:1px solid black; padding-right: 5px;text-align:right;font-weight:Bold' align='right' > " + Dt.Rows[i][c].ToString() + "</td>";
                                else
                                    str += " <td    style='border:1px solid black; padding-right: 5px;text-align:right;font-weight:Bold' align='right' >  </td>";
                            }
                        }
                        str += " </tr>";
                        #endregion
                    }
                }
            }
            else
            {
                str += "<tr style='background:#F1F9FE'><td colspan='15'>No Records Found.</td>";
            }
            str += " </tr></table>";
            Literal1.Text = str;
        }
        catch
        {
        }
    }

    public DataTable AddTotalRow(DataTable dt)
    {
        DataTable dt_merged = new DataTable();
        try
        {
            DataTable dt_uniqe = new DataTable();
            dt_uniqe = dt.DefaultView.ToTable(true, "Compcode");
            for (int j = 0; j < dt_uniqe.Rows.Count; j++)
            {
                DataView dv = new DataView(dt);
                dv.RowFilter = "CompCode='" + dt_uniqe.Rows[j]["Compcode"].ToString() + "'";
                DataTable dt_filtered = dv.ToTable();
                AddLastRow(dt_filtered);
                dt_merged.Merge(dt_filtered);
            }
        }
        catch
        {
        }
        return dt_merged;
    }

    public void AddLastRow(DataTable dt)
    {
        DataRow dr_Total = dt.NewRow();

        #region Set Initial Value To Cells
        try
        {
            dr_Total["Compcode"] = "Total";
        }
        catch
        {
        }
        try
        { dr_Total["H1"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["H2"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["H3"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["H4"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["H5"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["H6"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["H7"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["H8"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["H9"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["H10"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["H11"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["H12"] = "0"; }
        catch
        {
        }
        try
        { dr_Total["Total"] = "0"; }
        catch
        {
        }

        #endregion
        dt.Rows.InsertAt(dr_Total, dt.Rows.Count);

        int Count = dt.Rows.Count;
        for (int i = 0; i < Count - 1; i++)
        {
            #region set Total Manpoer row values
            try
            {
                dt.Rows[Count - 1]["H1"] = (Convert.ToInt32(dt.Rows[Count - 1]["H1"]) + Convert.ToInt32(dt.Rows[i]["H1"])).ToString();
            }
            catch
            {
            } try
            {
                dt.Rows[Count - 1]["H2"] = (Convert.ToInt32(dt.Rows[Count - 1]["H2"]) + Convert.ToInt32(dt.Rows[i]["H2"])).ToString();
            }
            catch
            {
            } try
            {
                dt.Rows[Count - 1]["H3"] = (Convert.ToInt32(dt.Rows[Count - 1]["H3"]) + Convert.ToInt32(dt.Rows[i]["H3"])).ToString();
            }
            catch
            {
            } try
            {
                dt.Rows[Count - 1]["H4"] = (Convert.ToInt32(dt.Rows[Count - 1]["H4"]) + Convert.ToInt32(dt.Rows[i]["H4"])).ToString();
            }
            catch
            {
            } try
            {
                dt.Rows[Count - 1]["H5"] = (Convert.ToInt32(dt.Rows[Count - 1]["H5"]) + Convert.ToInt32(dt.Rows[i]["H5"])).ToString();
            }
            catch
            {
            } try
            {
                dt.Rows[Count - 1]["H6"] = (Convert.ToInt32(dt.Rows[Count - 1]["H6"]) + Convert.ToInt32(dt.Rows[i]["H6"])).ToString();
            }
            catch
            {
            } try
            {
                dt.Rows[Count - 1]["H7"] = (Convert.ToInt32(dt.Rows[Count - 1]["H7"]) + Convert.ToInt32(dt.Rows[i]["H7"])).ToString();
            }
            catch
            {
            } try
            {
                dt.Rows[Count - 1]["H8"] = (Convert.ToInt32(dt.Rows[Count - 1]["H8"]) + Convert.ToInt32(dt.Rows[i]["H8"])).ToString();
            }
            catch
            {
            } try
            {
                dt.Rows[Count - 1]["H9"] = (Convert.ToInt32(dt.Rows[Count - 1]["H9"]) + Convert.ToInt32(dt.Rows[i]["H9"])).ToString();
            }
            catch
            {
            } try
            {
                dt.Rows[Count - 1]["H10"] = (Convert.ToInt32(dt.Rows[Count - 1]["H10"]) + Convert.ToInt32(dt.Rows[i]["H10"])).ToString();
            }
            catch
            {
            } try
            {
                dt.Rows[Count - 1]["H11"] = (Convert.ToInt32(dt.Rows[Count - 1]["H11"]) + Convert.ToInt32(dt.Rows[i]["H11"])).ToString();
            }
            catch
            {
            } try
            {
                dt.Rows[Count - 1]["H12"] = (Convert.ToInt32(dt.Rows[Count - 1]["H12"]) + Convert.ToInt32(dt.Rows[i]["H12"])).ToString();
            }
            catch
            { }
            try
            {
                dt.Rows[Count - 1]["Total"] = (Convert.ToInt32(dt.Rows[Count - 1]["Total"]) + Convert.ToInt32(dt.Rows[i]["Total"])).ToString();
            }
            catch
            { }
            #endregion
        }
    }

    protected void txtDate_TextChanged(object sender, EventArgs e)
    {
        BindGrid();
    }

    protected void ddlPremises_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindGrid();
    }
}
