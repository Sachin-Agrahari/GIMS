using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Report_ManpowerCostDetail_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string Date = Request.QueryString["Date"].ToString();
        string Dept = Request.QueryString["Dept"].ToString();
        string Premises = Request.QueryString["Premises"].ToString();
        string Lineno = Request.QueryString["Lineno"].ToString();
        string KeyNo = "";
        if (Request.QueryString["KeyNo"] != null)
            KeyNo = Request.QueryString["KeyNo"].ToString();

        string Shift = Request.QueryString["Shift"].ToString();

        string Other = "0";
        if (Request.QueryString["Other"] != null)
            Other = Request.QueryString["Other"].ToString();

        if (Other == "1")
            ltrManpowerDetail.Text = BindOtherCostReport(Date, Dept, Premises, Lineno, KeyNo, Shift);
        else
            ltrManpowerDetail.Text = BindReport(Date, Dept, Premises, Lineno, KeyNo, Shift);
    }

    public string BindReport(string Date, string Dept, string Premises, string Lineno, string KeyNo, string Shift)
    {
        string strSelect = "  Linker..Sp_Report_Ie_ManPower_1 '" + Date + "', '" + Premises + "', '" + Dept + "','" + Shift + "','" + Lineno + "','" + KeyNo + "' ";
        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSelect);

        string FixedCost = " <br/><br/><table width='550px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif; '> ";

        FixedCost += "<tr>";
        FixedCost += "<td class='GridHeader_Vista' style='border:1px solid black;font-size: 18px;font: normal 20px;font-weight: bold;text-align:center' colspan=4> Fixed Cost </td>";
        FixedCost += "</tr>";

        FixedCost += "<tr> ";
        FixedCost += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width: 205px;' > Designation  </td> ";
        FixedCost += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width: 65px;' > Fixed Salary  </td> ";
        FixedCost += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;width: 65px;' > Salary </td> ";
        //FixedCost += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;width: 25px;' > OT </td> ";
        FixedCost += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;width: 65px;' > Fixed Amount </td> ";
        FixedCost += "</tr> ";

        decimal Fixed_Amount = 0;
        foreach (DataRow row in ds.Tables[1].Rows)
        {
            FixedCost += "<tr> ";
            FixedCost += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["Desig"].ToString() + " </td>";
            FixedCost += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Empl_Count"].ToString() + " </td>";
            FixedCost += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Salary"].ToString() + " </td>";
            //   FixedCost += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["OT"].ToString() + " </td>";
            FixedCost += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Fixed_Amount"].ToString() + " </td>";
            FixedCost += "</tr> ";

            Fixed_Amount += Convert.ToDecimal(row["Fixed_Amount"].ToString() == "" ? "0" : row["Fixed_Amount"].ToString());
        }

        FixedCost += "<tr> ";
        FixedCost += " <td  style='border:1px solid black;  padding-right: 5px' align='left' colspan=2> </td>";
        FixedCost += " <td  style='border:1px solid black;font-weight: bold;  padding-right: 5px' align='right' > Total  </td>";
        FixedCost += " <td  style='border:1px solid black;font-weight: bold;  padding-right: 5px' align='right'> " + Math.Round(Fixed_Amount, 0) + " </td>";
        FixedCost += "</tr> ";
        FixedCost += "</table> ";


        string str = "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif; '> ";
        str += "<tr>";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-size: 18px;font: normal 20px;font-weight: bold;text-align:center' colspan=12> Manpower Detail</td>";
        str += "</tr>";

        str += "<tr>";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font: normal 15px;font-weight: bold;text-align:left' colspan=1> " + ds.Tables[0].Rows[0]["CompCd"].ToString() + " - " + ds.Tables[0].Rows[0]["Dept"].ToString() + " </td>";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font: normal 15px;font-weight: bold;text-align:center' colspan=10> Line Cost </td>";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font: normal 15px;font-weight: bold;text-align:right' colspan=1> " + Convert.ToDateTime(ds.Tables[0].Rows[0]["Dt"]).ToString("dd-MMM-yyyy") + " </td>";
        str += "</tr>";

        str += "<tr> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width: 150px;' > Category  </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width: 205px;' > Designation  </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right;width: 65px;' > Employee  </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right;width: 70px;' > Salary  </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right;width: 56px;' > Daily Rate  </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;width: 65px;' > Single Rate </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;width: 70px;' > Double Rate  </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;width: 25px;' > OT </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;width: 65px;' > Work Hour </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;width: 50px;' > OT Hour </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;width: 62px;' > Salary </td> ";
        //    str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;width: 65px;' > Double Amt </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;width: 75px;' > Amount </td> ";
        str += "</tr> ";

        decimal Salary_Amt = 0;
        decimal Double_Amt = 0;
        decimal Single_Amt = 0;
        decimal Time_Percent = 0;
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            str += "<tr> ";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["Category"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["Designation"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Employee"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Salary"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Dailyrate"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["SingleRate"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Doublerate"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["OT"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["WorkHour"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["OtHour"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Convert.ToDecimal(row["Salary_Amt"].ToString() == "" ? "0" : row["Salary_Amt"].ToString()).ToString("########") + " </td>";
            // str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Double_Amt"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Convert.ToDecimal(row["Amount"].ToString() == "" ? "0" : row["Amount"].ToString()).ToString("########") + " </td>";
            str += "</tr> ";

            Salary_Amt += Convert.ToDecimal(row["Salary_Amt"].ToString() == "" ? "0" : row["Salary_Amt"].ToString());
            //  Double_Amt += Convert.ToDecimal(row["Double_Amt"].ToString() == "" ? "0" : row["Double_Amt"].ToString());
            Single_Amt += Convert.ToDecimal(row["Amount"].ToString() == "" ? "0" : row["Amount"].ToString());
            Time_Percent = Convert.ToDecimal(row["Time_Percent"].ToString() == "" ? "0" : row["Time_Percent"].ToString());

        }

        str += "<tr> ";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";
        str += " <td  style='border:1px solid black;font-weight: bold;  padding-right: 5px' align='right' >   </td>";
        str += " <td  style='border:1px solid black;font-weight: bold;  padding-right: 5px' align='right' > " + Salary_Amt.ToString("#######") + " </td>";
        //   str += " <td  style='border:1px solid black;font-weight: bold;  padding-right: 5px' align='right' > " + Double_Amt + " </td>";
        str += " <td  style='border:1px solid black;font-weight: bold;  padding-right: 5px' align='right' > " + Single_Amt.ToString("#######") + " </td>";
        str += "</tr> ";

        str += "<tr> ";
        str += " <td  style='border:1px solid black;font-weight: bold; padding-right: 5px' align='right' colspan=10> Line Cost </td>";
        str += " <td  style='border:1px solid black;font-weight: bold; padding-right: 5px' align='right' Colspan=2 > " + Math.Round((Salary_Amt + Double_Amt + Single_Amt), 0) + " </td>";
        str += "</tr> ";

        str += "<tr> ";
        str += " <td  style='border:1px solid black;font-weight: bold; padding-right: 5px' align='right' colspan=10> Fixed Cost </td>";
        str += " <td  style='border:1px solid black;font-weight: bold; padding-right: 5px' align='right' Colspan=2 > " + Math.Round((Fixed_Amount), 0) + " </td>";
        str += "</tr> ";

        str += "<tr> ";
        str += " <td  style='border:1px solid black;font-weight: bold; padding-right: 5px' align='right' colspan=10> Total Cost </td>";
        str += " <td  style='border:1px solid black;font-weight: bold; padding-right: 5px' align='right' Colspan=2 > " + Math.Round((Salary_Amt + Double_Amt + Single_Amt + Fixed_Amount), 0) + " </td>";
        str += "</tr> ";

        if (KeyNo != "")
        {
            str += "<tr> ";
            str += " <td  style='border:1px solid black;font-weight: bold; padding-right: 5px' align='right' colspan=10> In Style(" + Time_Percent.ToString("#####") + ")% </td>";
            str += " <td  style='border:1px solid black;font-weight: bold; padding-right: 5px' align='right' Colspan=2 > " + Math.Round((Salary_Amt + Double_Amt + Single_Amt + Fixed_Amount) * Time_Percent / 100, 0) + " </td>";
            str += "</tr> ";
        }

        str += "</table> ";


        return str + FixedCost;
    }

    public string BindOtherCostReport(string Date, string Dept, string Premises, string Lineno, string KeyNo, string Shift)
    {
        string strSelect = "  Linker..Sp_Report_Ie_ManPower_1 '" + Date + "', '" + Premises + "', '" + Dept + "','" + Shift + "','" + Lineno + "','" + KeyNo + "' ";
        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSelect);

        string FixedCost = " <br/><br/><table width='550px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif; '> ";

        //FixedCost += "<tr>";
        //FixedCost += "<td class='GridHeader_Vista' style='border:1px solid black;font-size: 18px;font: normal 20px;font-weight: bold;text-align:center' colspan=4> Fixed Cost </td>";
        //FixedCost += "</tr>";

        //FixedCost += "<tr> ";
        //FixedCost += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width: 205px;' > Designation  </td> ";
        //FixedCost += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width: 65px;' > Fixed Salary  </td> ";
        //FixedCost += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;width: 65px;' > Salary </td> ";
        ////FixedCost += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;width: 25px;' > OT </td> ";
        //FixedCost += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right;width: 65px;' > Fixed Amount </td> ";
        //FixedCost += "</tr> ";

        //decimal Fixed_Amount = 0;
        //foreach (DataRow row in ds.Tables[1].Rows)
        //{
        //    FixedCost += "<tr> ";
        //    FixedCost += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["Desig"].ToString() + " </td>";
        //    FixedCost += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Empl_Count"].ToString() + " </td>";
        //    FixedCost += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Salary"].ToString() + " </td>";
        //    //   FixedCost += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["OT"].ToString() + " </td>";
        //    FixedCost += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Fixed_Amount"].ToString() + " </td>";
        //    FixedCost += "</tr> ";

        //    Fixed_Amount += Convert.ToDecimal(row["Fixed_Amount"].ToString() == "" ? "0" : row["Fixed_Amount"].ToString());
        //}

        //FixedCost += "<tr> ";
        //FixedCost += " <td  style='border:1px solid black;  padding-right: 5px' align='left' colspan=2> </td>";
        //FixedCost += " <td  style='border:1px solid black;font-weight: bold;  padding-right: 5px' align='right' > Total  </td>";
        //FixedCost += " <td  style='border:1px solid black;font-weight: bold;  padding-right: 5px' align='right'> " + Math.Round(Fixed_Amount, 0) + " </td>";
        //FixedCost += "</tr> ";
        //FixedCost += "</table> ";

        FixedCost = " ";

        string str = "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif; '> ";
        str += "<tr>";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-size: 18px;font: normal 20px;font-weight: bold;text-align:center' colspan=18> Manpower Detail</td>";
        str += "</tr>";

        str += "<tr>";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font: normal 15px;font-weight: bold;text-align:left' colspan=1> " + ds.Tables[0].Rows[0]["CompCd"].ToString() + " - " + ds.Tables[0].Rows[0]["Dept"].ToString() + " </td>";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font: normal 15px;font-weight: bold;text-align:center' colspan=15> Other Cost </td>";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font: normal 15px;font-weight: bold;text-align:right' colspan=2> " + Convert.ToDateTime(ds.Tables[0].Rows[0]["Dt"]).ToString("dd-MMM-yyyy") + " </td>";
        str += "</tr>";

        str += "<tr> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width: 150px;' > Category  </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left;width: 205px;' > Designation  </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right;width: 65px;' > Employee  </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right;width: 70px;' > Salary  </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right;width: 56px;' > Basic </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right;width: 56px;' > PF Limit </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right;width: 56px;' > PF Sal </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right;width: 56px;' > ESI Limit </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right;width: 56px;' > ESI Sal </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right;width: 56px;' > Bouns Limit </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right;width: 56px;' > Bouns Sal </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right;width: 56px;' > Line Count </td> ";

        str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right;width: 56px;' > PF Amount </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right;width: 56px;' > ESI Amount </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right;width: 56px;' > Bouns Amount </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right;width: 56px;' > Leave Amount </td> ";

        str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right;width: 56px;' > Gratuity Amount </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;text-align:right;width: 56px;' > Total Amount </td> ";

        str += "</tr> ";

        decimal PF_Amount = 0;
        decimal ESI_Amount = 0;
        decimal Bonus_Amount = 0;
        decimal Leave_Amount = 0;
        decimal Gratuity_Amount = 0;
        decimal Total_Amount = 0;
        decimal Time_Percent = 0;
        str += "<tr>";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-size: 14px;font: normal 20px;font-weight: bold;text-align:left' colspan=18> Line Other Cost</td>";
        str += "</tr>";

        foreach (DataRow row in ds.Tables[2].Rows)
        {
            str += "<tr> ";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["Category"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["Designation"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Employee"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Salary"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Basic"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["PF_Limit"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["PF_Sal"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["ESI_Limit"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["ESI_Sal"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Bonus_Limit"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Bonus_Sal"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Line_count"].ToString() + " </td>";

            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Convert.ToDecimal(row["PF_Amount"].ToString() == "" ? "0" : row["PF_Amount"].ToString()).ToString("########") + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Convert.ToDecimal(row["ESI_Amount"].ToString() == "" ? "0" : row["ESI_Amount"].ToString()).ToString("########") + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Convert.ToDecimal(row["Bonus_Amount"].ToString() == "" ? "0" : row["Bonus_Amount"].ToString()).ToString("########") + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Convert.ToDecimal(row["Leave_Amount"].ToString() == "" ? "0" : row["Leave_Amount"].ToString()).ToString("########") + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Convert.ToDecimal(row["Gratuity_Amount"].ToString() == "" ? "0" : row["Gratuity_Amount"].ToString()).ToString("########") + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Convert.ToDecimal(row["Total_Amount"].ToString() == "" ? "0" : row["Total_Amount"].ToString()).ToString("########") + " </td>";

            str += "</tr> ";

            PF_Amount += Convert.ToDecimal(row["PF_Amount"].ToString() == "" ? "0" : row["PF_Amount"].ToString());
            ESI_Amount += Convert.ToDecimal(row["ESI_Amount"].ToString() == "" ? "0" : row["ESI_Amount"].ToString());
            Bonus_Amount += Convert.ToDecimal(row["Bonus_Amount"].ToString() == "" ? "0" : row["Bonus_Amount"].ToString());
            Leave_Amount += Convert.ToDecimal(row["Leave_Amount"].ToString() == "" ? "0" : row["Leave_Amount"].ToString());
            Gratuity_Amount += Convert.ToDecimal(row["Gratuity_Amount"].ToString() == "" ? "0" : row["Gratuity_Amount"].ToString());
            Total_Amount += Convert.ToDecimal(row["Total_Amount"].ToString() == "" ? "0" : row["Total_Amount"].ToString());

            Time_Percent = Convert.ToDecimal(row["Time_Percent"].ToString() == "" ? "0" : row["Time_Percent"].ToString());
        }

        str += "<tr>";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-size: 14px;font: normal 20px;font-weight: bold;text-align:Left' colspan=18> Fixed Other Cost</td>";
        str += "</tr>";

        foreach (DataRow row in ds.Tables[3].Rows)
        {
            str += "<tr> ";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["Category"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > " + row["Designation"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Employee"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Salary"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Basic"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["PF_Limit"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["PF_Sal"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["ESI_Limit"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["ESI_Sal"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Bonus_Limit"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Bonus_Sal"].ToString() + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + row["Line_count"].ToString() + " </td>";

            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Convert.ToDecimal(row["PF_Amount"].ToString() == "" ? "0" : row["PF_Amount"].ToString()).ToString("########") + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Convert.ToDecimal(row["ESI_Amount"].ToString() == "" ? "0" : row["ESI_Amount"].ToString()).ToString("########") + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Convert.ToDecimal(row["Bonus_Amount"].ToString() == "" ? "0" : row["Bonus_Amount"].ToString()).ToString("########") + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Convert.ToDecimal(row["Leave_Amount"].ToString() == "" ? "0" : row["Leave_Amount"].ToString()).ToString("########") + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Convert.ToDecimal(row["Gratuity_Amount"].ToString() == "" ? "0" : row["Gratuity_Amount"].ToString()).ToString("########") + " </td>";
            str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > " + Convert.ToDecimal(row["Total_Amount"].ToString() == "" ? "0" : row["Total_Amount"].ToString()).ToString("########") + " </td>";

            str += "</tr> ";

            PF_Amount += Convert.ToDecimal(row["PF_Amount"].ToString() == "" ? "0" : row["PF_Amount"].ToString());
            ESI_Amount += Convert.ToDecimal(row["ESI_Amount"].ToString() == "" ? "0" : row["ESI_Amount"].ToString());
            Bonus_Amount += Convert.ToDecimal(row["Bonus_Amount"].ToString() == "" ? "0" : row["Bonus_Amount"].ToString());
            Leave_Amount += Convert.ToDecimal(row["Leave_Amount"].ToString() == "" ? "0" : row["Leave_Amount"].ToString());
            Gratuity_Amount += Convert.ToDecimal(row["Gratuity_Amount"].ToString() == "" ? "0" : row["Gratuity_Amount"].ToString());
            Total_Amount += Convert.ToDecimal(row["Total_Amount"].ToString() == "" ? "0" : row["Total_Amount"].ToString());
         
        }

        str += "<tr> ";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='left' > </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";
        str += " <td  style='border:1px solid black;  padding-right: 5px' align='right' > </td>";

        str += " <td  style='border:1px solid black;font-weight: bold;  padding-right: 5px' align='right' > " + PF_Amount.ToString("#######") + " </td>";
        str += " <td  style='border:1px solid black;font-weight: bold;  padding-right: 5px' align='right' > " + ESI_Amount.ToString("#######") + " </td>";
        str += " <td  style='border:1px solid black;font-weight: bold;  padding-right: 5px' align='right' > " + Bonus_Amount.ToString("#######") + " </td>";
        str += " <td  style='border:1px solid black;font-weight: bold;  padding-right: 5px' align='right' > " + Leave_Amount.ToString("#######") + " </td>";
        str += " <td  style='border:1px solid black;font-weight: bold;  padding-right: 5px' align='right' > " + Gratuity_Amount.ToString("#######") + " </td>";
        str += " <td  style='border:1px solid black;font-weight: bold;  padding-right: 5px' align='right' > " + Total_Amount.ToString("#######") + " </td>";
        str += "</tr> ";

        //str += "<tr> ";
        //str += " <td  style='border:1px solid black;font-weight: bold; padding-right: 5px' align='right' colspan=10> Line Cost </td>";
        //str += " <td  style='border:1px solid black;font-weight: bold; padding-right: 5px' align='right' Colspan=2 > " + Math.Round((Salary_Amt + Double_Amt + Single_Amt), 0) + " </td>";
        //str += "</tr> ";

        //str += "<tr> ";
        //str += " <td  style='border:1px solid black;font-weight: bold; padding-right: 5px' align='right' colspan=10> Fixed Cost </td>";
        //str += " <td  style='border:1px solid black;font-weight: bold; padding-right: 5px' align='right' Colspan=2 > " + Math.Round((Fixed_Amount), 0) + " </td>";
        //str += "</tr> ";

        //str += "<tr> ";
        //str += " <td  style='border:1px solid black;font-weight: bold; padding-right: 5px' align='right' colspan=10> Total Cost </td>";
        //str += " <td  style='border:1px solid black;font-weight: bold; padding-right: 5px' align='right' Colspan=2 > " + Math.Round((Salary_Amt + Double_Amt + Single_Amt + Fixed_Amount), 0) + " </td>";
        //str += "</tr> ";

        if (KeyNo != "")
        {
            str += "<tr> ";
            str += " <td  style='border:1px solid black;font-weight: bold; padding-right: 5px' align='right' colspan=17> In Style(" + Time_Percent.ToString("#####") + ")% </td>";
            str += " <td  style='border:1px solid black;font-weight: bold; padding-right: 5px' align='right' Colspan=2 > " + Math.Round((Total_Amount) * Time_Percent / 100, 0) + " </td>";
            str += "</tr> ";
        }

        str += "</table> ";


        return str + FixedCost;
    }

}