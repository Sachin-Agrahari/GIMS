using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Data.SqlClient;
public partial class Production_Report_DailyProduction_DailyProduction_Report : System.Web.UI.Page
{
    string Linevalue = "";
    string compcode = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session.Count > 0)
            {
                if (Session["CookieConnection"].ToString() != null)
                {

                    string str = "select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode from Premises where Work_Online = 'Y' Order by id ";
                    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                    DropDownList1.DataSource = dt;
                    DropDownList1.DataTextField = "compcode";
                    DropDownList1.DataValueField = "id";
                    DropDownList1.DataBind();
                    if (Session["UserProfile"].ToString().ToUpper() != "ADMIN")
                    {
                        DropDownList1.SelectedValue = DropDownList1.Items.FindByText(Session["CookieConnection"].ToString()).Value;
                        DropDownList1.Enabled = false;
                    }
                    CalendarExtender1.EndDate = DateTime.Now.AddDays(-1);
                    txtdate.Text = DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");
                    BindData(DropDownList1.SelectedItem.Text, txtdate.Text);
                    ReportHeader_UC1.BindReportHeader(DropDownList1.SelectedItem.Text, "Daily Production Report");
                    
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
                return;
            }

        }
        //txtdate.Text = DateTime.Now.AddDays(-1).ToString("dd/MMM/yyyy");
    }
    public void BindData(string permises, string date)
    {
        try
        {
            ReportHeader_UC1.BindReportHeader(permises, "Daily Production Report"); 

            SqlParameter[] paramsToStore = new SqlParameter[2];
            paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
            paramsToStore[0].Value = permises;
            paramsToStore[1] = new SqlParameter("@DDate", SqlDbType.NVarChar);
            paramsToStore[1].Value = date;
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_DailyProductionReport", paramsToStore).Tables[0];
            string str = "";
            try
            {
                str = " <table width='1200px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 13px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                str += " <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                str += " <td align='left' valign='top' style='font-weight: bold' Rowspan='2'>Buyer</td>";
                str += " <td align='left' valign='top' style='font-weight: bold;' Rowspan='2'>Style No<br/>/Item</td>";
                str += " <td align='left' valign='top' style='font-weight: bold;' Rowspan='2'>Colour</td>";
                str += " <td align='left' valign='top' style='font-weight: bold;' Rowspan='2'>P.O.Qty.</td>";
                str += " <td align='left' valign='top' style='font-weight: bold;' Rowspan='2'>Dly Date</td>";
                str += " <td align='left' valign='top' style='font-weight: bold;' Rowspan='2'>Today Cut<br/> Recieved</td>";
                str += " <td align='left' valign='top' style='font-weight: bold;' Rowspan='2'>Total Cut.<br />Recieved</td>";
                for (int i = 4; i < dt.Columns.Count - 7; i++)
                {
                    string[] splitstr = dt.Columns[i].ToString().Split('-');

                    str += " <td align='left' valign='top' style='font-weight: bold;'>" + splitstr[0] + "</td>";

                }
                str += " <td align='left' valign='top' style='font-weight: bold;' Rowspan='2'>Total</td>";
                str += " <td align='left' valign='top' style='font-weight: bold;' Rowspan='2'>Previous<br/>Total</td>";
                str += " <td align='left' valign='top' style='font-weight: bold;' Rowspan='2'>Grand<br/>Total</td>";
                str += " <td align='left' valign='top' style='font-weight: bold;' Rowspan='2'>Cutting <br/>In Hand</td>";
                str += " <td align='left' valign='top' style='font-weight: bold;' Rowspan='2'>Dispatch</td>";
                str += " <td align='left' valign='top' style='font-weight: bold;' Rowspan='2'>Remark</td>";
                str += " </tr>";

                str += " <tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000'>";

                for (int i = 4; i < dt.Columns.Count - 7; i++)
                {
                    string[] splitstr = dt.Columns[i].ToString().Split('-');

                    str += " <td align='left' valign='top' style='font-weight: bold;'>" + splitstr[1] + "</td>";

                }
                str += " </tr>";

                if (dt.Rows.Count > 0)
                {
                    int PreTotal = 0;
                    int CutInHand = 0;
                    pnlreport.Visible = true;
                    imgprint.Visible = true;
                    DateTime dtlb = Convert.ToDateTime(date);
                    lbldate.Text = dtlb.ToString("dd-MM-yyyy");
                    for (int j = 0; j < dt.Rows.Count; j++)
                    {
                        if (j != 0)
                        {
                            if (dt.Rows[j - 1]["Buyer"].ToString().Trim() != dt.Rows[j]["Buyer"].ToString().Trim())
                            {
                                str += "<tr  style='  border-top: solid 2px #000000;' >";
                            }
                        }
                        else
                        {
                            str += "<tr>";
                        }
                        str += "<td align='left' valign='top'>" + dt.Rows[j]["Buyer"].ToString() + " </td>";
                        str += "<td align='left' valign='top'>" + dt.Rows[j]["StyleNo"].ToString() + " </td>";
                        str += "<td align='left' valign='top'>" + dt.Rows[j]["Color"].ToString() + " </td>";
                        str += "<td align='right' valign='top'>" + dt.Rows[j]["PoQty"].ToString() + " </td>";
                        str += "<td align='right' valign='top'>" + dt.Rows[j]["DELDt"].ToString() + " </td>";
                        str += "<td align='right' valign='top'>" + dt.Rows[j]["TodayOQty"].ToString() + " </td>";
                        str += "<td align='right' valign='top'>" + dt.Rows[j]["TotalCut"].ToString() + " </td>";
                        decimal TotalValue = 0;
                        for (int i = 4; i < dt.Columns.Count - 7; i++)
                        {
                            str += "<td align='right' valign='top'>" + ((dt.Rows[j][i].ToString() == "0") ? "" : dt.Rows[j][i].ToString()) + " </td>";
                            TotalValue += Convert.ToDecimal(((dt.Rows[j][i].ToString().Trim() == "") ? "0" : dt.Rows[j][i].ToString()));
                        }
                        str += "<td align='right' valign='top'>" + (Convert.ToInt32((dt.Rows[j]["Total"].ToString() == "") ? "0" : dt.Rows[j]["Total"].ToString())).ToString() + "</td>";
                        str += "<td align='right' valign='top'>" + (Convert.ToInt32((dt.Rows[j]["RecOQty"].ToString() == "") ? "0" : dt.Rows[j]["RecOQty"].ToString()) - Convert.ToInt32((dt.Rows[j]["Total"].ToString() == "") ? "0" : dt.Rows[j]["Total"].ToString())).ToString() + " </td>";
                        str += "<td align='right' valign='top'>" + (Convert.ToInt32((dt.Rows[j]["RecOQty"].ToString() == "") ? "0" : dt.Rows[j]["RecOQty"].ToString())).ToString() + " </td>";
                        str += "<td align='right' valign='top'>" + (Convert.ToInt32((dt.Rows[j]["TotalCut"].ToString() == "") ? "0" : dt.Rows[j]["TotalCut"].ToString()) - Convert.ToInt32((dt.Rows[j]["RecOQty"].ToString() == "") ? "0" : dt.Rows[j]["RecOQty"].ToString())).ToString() + " </td>";
                        str += "<td align='right' valign='top'>" + dt.Rows[j]["DespQty"].ToString() + " </td>";
                        str += "<td align='right' valign='top'> </td>";
                        str += " </tr>";
                        PreTotal += (Convert.ToInt32((dt.Rows[j]["RecOQty"].ToString() == "") ? "0" : dt.Rows[j]["RecOQty"].ToString()) - Convert.ToInt32((dt.Rows[j]["Total"].ToString() == "") ? "0" : dt.Rows[j]["Total"].ToString()));
                        CutInHand += (Convert.ToInt32((dt.Rows[j]["TotalCut"].ToString() == "") ? "0" : dt.Rows[j]["TotalCut"].ToString()) - Convert.ToInt32((dt.Rows[j]["RecOQty"].ToString() == "") ? "0" : dt.Rows[j]["RecOQty"].ToString()));
                    }

                    str += " <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;'>";
                    str += " <td align='left' valign='top' style='font-weight: bold' >Grand Total</td>";
                    str += " <td align='left' valign='top' style='font-weight: bold;' > </td>";
                    str += " <td align='left' valign='top' style='font-weight: bold;' > </td>";
                    str += " <td align='left' valign='top' style='font-weight: bold;' > </td>";
                    str += " <td align='left' valign='top' style='font-weight: bold;'> </td>";
                    str += " <td align='right' valign='top' style='font-weight: bold;' >" + dt.Compute("Sum(TodayOQty)", "").ToString() + "   </td>";
                    str += " <td align='right' valign='top' style='font-weight: bold;' >" + dt.Compute("Sum(TotalCut)", "").ToString() + "</td>";
                    for (int i = 4; i < dt.Columns.Count - 7; i++)
                    {
                        string splitstr = dt.Columns[i].ToString();

                        str += " <td align='right' valign='top' style='font-weight: bold;'>" + dt.Compute("Sum([" + splitstr + "])", "").ToString() + "</td>";

                    }
                    str += " <td align='right' valign='top' style='font-weight: bold;' >" + dt.Compute("Sum(Total)", "").ToString() + "</td>";
                    str += " <td align='right' valign='top' style='font-weight: bold;' >" + PreTotal.ToString() + "</td>";
                    str += " <td align='right' valign='top' style='font-weight: bold;'>" + dt.Compute("Sum(RecOQty)", "").ToString() + "</td>";
                    str += " <td align='right' valign='top' style='font-weight: bold;' >" + CutInHand.ToString() + "</td>";
                    str += " <td align='right' valign='top' style='font-weight: bold;'>" + dt.Compute("Sum(DespQty)", "").ToString() + "</td>";
                    str += " <td align='right' valign='top' style='font-weight: bold;' > </td>";
                    str += " </tr>";
                }
                else
                {



                    imgprint.Visible = false;
                    str += "<tr >";
                    str += "<td align='left' valign='top' colspan='" + dt.Columns.Count + "'  style='font-weight: bold'>No Records Found. </td>";
                    str += " </tr>";
                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('No Record Found on This Date');", true);
                }
            }
            catch
            {
            }
            str += "</table>";
            litdailyreport.Text = str;
        }
        catch
        {
        }
    }
    protected void btnshow_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session.Count > 0)
            {
                if (Session["CookieConnection"].ToString() != null)
                {
                    BindData(DropDownList1.SelectedItem.Text, txtdate.Text);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
                return;
            }
        }
        catch
        { }
    }
}