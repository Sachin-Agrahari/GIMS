using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Controls_Production_Report_Actual_Vs_Planned : System.Web.UI.UserControl
{

    decimal Produced = 0;
    string filter;
    object sumObject;
    public DataTable dt_Salary;
    public DataTable dt_Salary2;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
           // BindProd("30-july-2014", "Sewing", "0");
        }
    }

    public void BindProd(string PDate, string Dept, string CmpCode)
    {
        try
        {
            decimal PFR = 0, PDPR = 0, Sfal = 0, PNFR = 0, PAchieve = 0;
            decimal TotPFR = 0, TotPDPR = 0, TotSfal = 0, TotPNFR = 0, TotPAchieve = 0;

            SqlParameter[] paramsToStore = new SqlParameter[2];
            paramsToStore[0] = new SqlParameter("@DDate", SqlDbType.Date);
            paramsToStore[0].Value = PDate;
            paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
            paramsToStore[1].Value = CmpCode;


            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_ActualVsPlanned", paramsToStore).Tables[0];


            if (dt.Rows.Count > 0)
            {
                DateTime PDate1 = Convert.ToDateTime(PDate);
                TimeSpan t = new TimeSpan(1, 0, 0, 0);
                PDate1 = PDate1.Add(t);



                string str = "<table width='800px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ";
                str += "  <tr style='border: solid 2px #000000'>";
                str += "  <td class='GridHeader_Vista' style='border: 2px solid black; padding-right: 2px; font-weight: bolder;vertical-align:top' rowspan='2'>Premises  </td>";
                str += "  <td class='GridHeader_Vista' style='border: 2px solid black; padding-right: 2px; font-weight: bolder; width:100px;vertical-align:top' rowspan='2'>Buyer  </td>";
                str += "  <td class='GridHeader_Vista' style='border: 2px solid black; font-weight: bolder; text-align: left;vertical-align:top' rowspan='2'>Style No  </td>";
                str += "  <td class='GridHeader_Vista' style='border: 2px solid black; font-weight: bolder; text-align: center;vertical-align:top' rowspan='2'>SMV </td>";
                str += "  <td class='GridHeader_Vista' style='border: 2px solid black; font-weight: bolder; text-align: right;vertical-align:top' rowspan='2'>Line No </td>";
                str += "  <td class='GridHeader_Vista' style='border: 2px solid black; font-weight: bolder; text-align: center;vertical-align:top' colspan='3'>" + String.Format("{0:dd MMM yyyy}", PDate) + "  </td>";
                str += "  <td class='GridHeader_Vista' style='border: 2px solid black; font-weight: bolder; text-align: Center; width:90px;vertical-align:top' rowspan='2'>Short Fall</td>";
                str += "  <td class='GridHeader_Vista' style='border: 2px solid black; font-weight: bolder; text-align: Center;width:150px;vertical-align:top' rowspan='2'>" + String.Format("{0:dd MMM yyyy}", PDate1) + " <br> Planed <br>(As Per FR) </td>";
                str += " </tr>";
                str += "  <tr style='border: solid 2px #000000'>";
                str += "  <td class='GridHeader_Vista' style='border: 2px solid black; font-weight: bold; text-align: Center; width:90px;;vertical-align:top'>Planned<br />(As Per FR) </td>";
                str += "  <td class='GridHeader_Vista' style='border: 2px solid black; font-weight: bold; text-align: Center; width:90px;vertical-align:top'>Produced<br />(As Per DPR) </td>";
                str += "  <td class='GridHeader_Vista' style='border: 2px solid black; font-weight: bold; text-align: Center; width:90px;vertical-align:top'>Plan<br />Achieved %</td>";
                //   str += "  <td class='GridHeader_Vista' style='border: 1px solid black; font-weight: bold; text-align: Center; width:90px'>Planed(As Per FR)</td>";
                str += " </tr>";
                string compcode = "";

                //SqlParameter[] paramsToStore3 = new SqlParameter[2];

                //paramsToStore3[0] = new SqlParameter("@Date", SqlDbType.VarChar);
                //paramsToStore3[0].Size = 15;
                //paramsToStore3[0].Value = PDate;
                //paramsToStore3[1] = new SqlParameter("@Dept", SqlDbType.VarChar);
                //paramsToStore3[1].Size = 15;
                //paramsToStore3[1].Value = Dept;

                string sql = "Sp_SelectSalary '" + PDate + "','" + Dept + "'";
                dt_Salary = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionStringSaviorGaurav"].ToString(), CommandType.Text, sql).Tables[0];

                dt_Salary2 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionStringSaviorRicha"].ToString(), CommandType.Text, sql).Tables[0];

                dt_Salary.Merge(dt_Salary2);

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    //*****************************

                    if (i != 0)//Grouping of Permises(Rowspan exculde first row)
                    {
                        if (dt.Rows[i]["COmpCode"].ToString() == compcode)//Grouping of Permises 
                        {
                            str += "<tr>  ";
                        }
                        else
                        {
                            if (i != 0)
                            {
                                str += "<tr style='background:#bfbbbb; border=2px;'>";
                                str += "  <td  style='border:2px solid black;  padding-left: 10px'> </td> ";
                                str += "  <td  style='border:2px solid black;  padding-left: 10px' >   </td> ";
                                str += "  <td  style='border:2px solid black;  padding-left: 5px' ><b> Total For</b> </td>";
                                str += "  <td  style='border:2px solid black;  padding-right: 5px' align='left' ><b>" + compcode + " </b></td>";
                                str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' > <b><i>Pcs<i></b></td>";
                                str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' > <b>" + PFR + "</b> </td>";
                                str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' > <b>" + PDPR + " </b></td>";
                                str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' ><b>" + PAchieve + " </b> </td>";
                                if (Sfal < 0)
                                    str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' ><b>(+) " + Sfal.ToString().TrimStart('-') + " </b></td>";
                                else
                                    str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' ><b>" + Sfal + " </b></td>";
                                str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' ><b>" + PNFR + "</b></td></tr>";

                                PFR = 0; PDPR = 0; Sfal = 0; PNFR = 0;
                                //******************Call Premises call*************************
                                
                                //***********************************************************
                            }
                            compcode = dt.Rows[i]["COmpCode"].ToString();
                            DataView dv = new DataView(dt);//For getting Grouping row count
                            dv.RowFilter = "COmpCode='" + compcode + "'";

                            filter = "CompCode='" + compcode + "'";
                            sumObject = dt.Compute("Sum(Produced)", filter);
                            PremiseWise_Count(PDate, compcode, Dept);

                            string rowspan_count = "";
                            if (compcode.Trim() != "<b>Total</b>" && compcode.Trim() != "<b>Grand Total</b>" && compcode.Trim() != "<b>(Extra 20%)</b>" && compcode.Trim() != "<b>Total Cost</b>")
                            {


                                rowspan_count = dv.Count.ToString();
                                str += "<tr >";
                                if (rowspan_count == "0")
                                    str += "  <td  style='border:2px solid black;  padding-left: 10px;vertical-align:top'> " + Literal1.Text + "</td> ";
                                else
                                    str += "  <td  style='border:2px solid black;  padding-left: 10px;vertical-align:top' rowspan='" + rowspan_count + "'> " + Literal1.Text + "</td> ";


                            }
                            else if (compcode.Trim() == "<b>Total</b>")
                            {


                                //******************Call Premises call*************************
                                filter = "CompCode='" + compcode + "'";
                                sumObject = dt.Compute("Sum(Produced)", filter);
                             //   PremiseWise_Count(PDate, compcode, Dept);
                                //***********************************************************

                                rowspan_count = "1";
                                str += "<tr style='background:#bfacba' >";
                                str += "  <td  style='border:2px solid black;  padding-left: 10px;vertical-align:top'> " + Literal1.Text + "</td> ";

                            }

                            else
                            {
                                filter = "CompCode='" + compcode + "'";
                                sumObject = dt.Compute("Sum(Produced)", filter);
                           //     PremiseWise_Count(PDate, compcode, Dept);
                                rowspan_count = "1";
                                str += "<tr style='background:#bfbbbb' >";
                                str += "  <td  style='border:2px solid black;  padding-left: 10px;vertical-align:top' rowspan='" + rowspan_count + "'> " + Literal1.Text + "</td> ";

                            }


                        }
                    }

                    else
                    {

                        compcode = dt.Rows[i]["COmpCode"].ToString();
                        DataView dv = new DataView(dt);//For getting Grouping row count
                        dv.RowFilter = "COmpCode='" + compcode + "'";
                        string rowspan_count = "";
                        dv.RowFilter = "COmpCode='" + compcode + "'";
                        rowspan_count = dv.Count.ToString();
                        //******************Call Premises call*************************


                        filter = "CompCode='" + compcode + "'";
                        sumObject = dt.Compute("Sum(Produced)", filter);


                    ///    PremiseWise_Count(PDate, compcode, Dept);
                        //***********************************************************
                        str += "  <td  style='border:2px solid black;  padding-left: 10px;vertical-align:top' rowspan='" + rowspan_count + "'> " + Literal1.Text + "</td> ";


                    }
                    str += " <td  style='border:2px solid black;  padding-left: 10px' >  " + dt.Rows[i]["BuyerName"].ToString() + " </td> ";
                    str += "  <td  style='border:2px solid black;  padding-left: 5px' > " + dt.Rows[i]["StyleNo"].ToString() + "  </td>";
                    str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' > " + dt.Rows[i]["SMV"].ToString() + "</td>";
                    str += "  <td  style='border:2px solid black;  padding-right: 5px' align='left' > " + dt.Rows[i]["Line"].ToString() + "</b></td>";
                    str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' >" + dt.Rows[i]["CurrentPlan"].ToString() + " </td>";
                    str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' > " + dt.Rows[i]["Produced"].ToString() + " </td>";
                    str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' ></td>";


                    if (dt.Rows[i]["ShortFall"].ToString() != "" && dt.Rows[i]["ShortFall"].ToString() != null)
                    {
                        if (Convert.ToDecimal(dt.Rows[i]["ShortFall"].ToString()) < 0)
                            str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' >(+)" + dt.Rows[i]["ShortFall"].ToString().TrimStart('-') + " </td>";
                        else
                            str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' >" + dt.Rows[i]["ShortFall"].ToString() + " </td>";
                    }
                    else
                    {
                        str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' >" + dt.Rows[i]["ShortFall"].ToString() + " </td>";
                    }


                    str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' >" + dt.Rows[i]["NextPlan"].ToString() + " </td></tr>";

                    try
                    {
                        PFR += Convert.ToDecimal(dt.Rows[i]["CurrentPlan"].ToString());
                    }
                    catch { }
                    try
                    {
                        PDPR += Convert.ToDecimal(dt.Rows[i]["Produced"].ToString());
                    }
                    catch { }
                    try
                    {
                        PAchieve = Math.Round(((PDPR / PFR) * 100), 2);
                    }
                    catch { }


                    try
                    {
                        Sfal += Convert.ToDecimal(dt.Rows[i]["ShortFall"].ToString());

                    }
                    catch { }

                    try
                    {
                        PNFR += Convert.ToDecimal(dt.Rows[i]["NextPlan"].ToString());
                    }
                    catch { }

                    TotPFR += PFR; TotPDPR += PDPR; TotSfal += Sfal; TotPNFR += PNFR; TotPAchieve = PAchieve;
                    Produced = PDPR;
                }

                if (CmpCode=="0")
                { 
                str += "<tr style='background:#bfbbbb'>";
                str += "  <td  style='border:2px solid black;  padding-left: 10px'> </td> ";
                str += "  <td  style='border:2px solid black;  padding-left: 10px' >   </td> ";
                str += "  <td  style='border:2px solid black;  padding-left: 5px' ><b> Total For</b> </td>";
                str += "  <td  style='border:2px solid black;  padding-right: 5px' align='left' ><b>" + compcode + " </b></td>";
                str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' > <b>Pcs</b></td>";
                str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' > <b>" + TotPFR + "</b> </td>";
                str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' > <b>" + TotPDPR + " </b></td>";
                str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' > <b>" + TotPAchieve + " </b> </td>";
                str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' ><b>" + TotSfal + " </b></td>";
                str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' ><b>" + TotPNFR + "</b></td></tr>";
                }
                else
                {
                    str += "<tr style='background:#bfbbbb; border=2px;'>";
                    str += "  <td  style='border:2px solid black;  padding-left: 10px'> </td> ";
                    str += "  <td  style='border:2px solid black;  padding-left: 10px' >   </td> ";
                    str += "  <td  style='border:2px solid black;  padding-left: 5px' ><b> Total For</b> </td>";
                    str += "  <td  style='border:2px solid black;  padding-right: 5px' align='left' ><b>" + compcode + " </b></td>";
                    str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' > <b><i>Pcs<i></b></td>";
                    str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' > <b>" + PFR + "</b> </td>";
                    str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' > <b>" + PDPR + " </b></td>";
                    str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' ><b>" + PAchieve + " </b> </td>";
                    if (Sfal < 0)
                        str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' ><b>(+) " + Sfal.ToString().TrimStart('-') + " </b></td>";
                    else
                        str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' ><b>" + Sfal + " </b></td>";
                    str += "  <td  style='border:2px solid black;  padding-right: 5px' align='right' ><b>" + PNFR + "</b></td></tr>";
                }

                str += " </table>";
                LitProdPlan.Text = str;
            }
        }
        catch { }
    }


    public void PremiseWise_Count(string Pdate, string premises, string dept)
    {
        try
        {
            string Premises;
            string Date = Pdate;
            if (premises == "0")
            {
                Premises = "";
            }
            else
            {
                Premises = premises;
            }


            string Dept = dept;
            Int16 CountTailor = 0, CountHelper = 0, CountChecker = 0;

            SqlParameter[] paramsToStore = new SqlParameter[3];

            paramsToStore[0] = new SqlParameter("@DDate", SqlDbType.VarChar);
            paramsToStore[0].Size = 500;
            paramsToStore[0].Value = Date;

            paramsToStore[1] = new SqlParameter("@Depart", SqlDbType.VarChar);
            paramsToStore[1].Size = 15;
            paramsToStore[1].Value = Dept;

            paramsToStore[2] = new SqlParameter("@CompCode", SqlDbType.VarChar);
            paramsToStore[2].Size = 15;
            paramsToStore[2].Value = Premises;

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_SelectTailorSummary", paramsToStore).Tables[0];

            string str = "";
            if (dt.Rows.Count > 0)
            {

                //***************** For New Line

                ////SqlParameter[] paramsToStore3 = new SqlParameter[2];

                ////paramsToStore3[0] = new SqlParameter("@Date", SqlDbType.VarChar);
                ////paramsToStore3[0].Size = 15; 
                ////paramsToStore3[0].Value = Date;
                ////paramsToStore3[1] = new SqlParameter("@Dept", SqlDbType.VarChar);
                ////paramsToStore3[1].Size = 15;
                ////paramsToStore3[1].Value = Dept;

                ////DataTable dt_Salary = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionStringSaviorGaurav"].ToString(), CommandType.StoredProcedure, "Sp_SelectSalary", paramsToStore3).Tables[0];

                ////DataTable dt_Salary2 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionStringSaviorRicha"].ToString(), CommandType.StoredProcedure, "Sp_SelectSalary", paramsToStore3).Tables[0];

                ////dt_Salary.Merge(dt_Salary2);
                ViewState["dt_Salary"] = dt_Salary;
                DataTable dt_uniqe = new DataTable();
                dt_uniqe = dt_Salary;

                DataView dv = new DataView(dt_uniqe);
                dv.RowFilter = "CompCode='" + premises + "'";
                DataTable dt_filtered = dv.ToTable();

                //******************************
                string strLine = "select top(1) NoofLine from Production where CompCode='" + Premises + "'  AND poProcessType=5 AND Ch_Ord_Dt='" + Date + "'";
                DataTable dtLine = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strLine).Tables[0];

                str = str + "<table width='130px' border='0' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
              //  str = str + " <tr> <td colspan='2'><table width='100%'> <tr><td> <b>" + dt.Rows[0]["CompCode"].ToString() + " </b> </td> <td style='width:40%;padding-left:2px'>  " + dtLine.Rows[0]["NoofLine"].ToString() + " " + "<i>Lines<i>" + " </td></tr></table></td></tr>";

                str = str + " <tr style='border-bottom: solid 2px #000000'>";
                str = str + "<td align='left' valign='top' style='padding-left:3px;font-weight: bold'> " + dt.Rows[0]["CompCode"].ToString() + " </td>";
                str = str + "<td align='left' valign='top' style='padding-left:1px'>" + dtLine.Rows[0]["NoofLine"].ToString() + " " + "<i>Lines<i>" + "</td>";
                str = str + "</tr>";
                
                int Total = 0;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    Total = Total + Convert.ToInt32(dt.Rows[i]["E_Count"]);
                    str = str + "<tr>";
                    str = str + "<td align='left' valign='top' style='padding-left:3px'>" + dt.Rows[i]["Costing_Category"].ToString() + "</td>";
                    str = str + "<td align='right' valign='top' style='padding-right:3px'>" + dt.Rows[i]["E_Count"].ToString() + "</td>";
                    str = str + "</tr>";
                    if (dt.Rows[i]["Costing_Category"].ToString().Trim().ToUpper() == "Tailor".Trim().ToUpper())
                        CountTailor = Convert.ToInt16(dt.Rows[i]["E_Count"].ToString());
                    else if (dt.Rows[i]["Costing_Category"].ToString().Trim().ToUpper() == "Checker".Trim().ToUpper())
                        CountChecker = Convert.ToInt16(dt.Rows[i]["E_Count"].ToString());
                    else if (dt.Rows[i]["Costing_Category"].ToString().Trim().ToUpper() == "Helper".Trim().ToUpper())
                        CountHelper = Convert.ToInt16(dt.Rows[i]["E_Count"].ToString());

                }
                str = str + "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                str = str + "<td align='left' valign='top' style='font-weight: bold;padding-left:3px'>Total</td>";
                str = str + "<td align='right' valign='top' style='font-weight: bold;padding-right:3px'>" + Total + "</td>";
                str = str + "</tr>";

                str = str + "<tr style='background-color: #f2e8e8; border-top: solid 2px #000000'>";
                str = str + "<td  colspan='1' align='left' valign='top' style='font-weight: bold;padding-left:3px'>Tailor Hour eff%</td>";
                str = str + "<td align='right' valign='top' style='font-weight: bold;padding-right:3px'>" + dt_filtered.Rows[0]["Hourworked"].ToString() + "</td>";
                str = str + "</tr>";

                str = str + "<tr>";
                str = str + "<td  colspan='1' align='left' valign='top' style='padding-left:3px'>Sewing Cost</td>";
                str = str + "<td align='right' valign='top' style='padding-right:3px'> " + dt_filtered.Rows[0]["Salary"].ToString() + " </td>";
                str = str + "</tr>";

                str = str + "<tr style='border-bottom: solid 2px #000000'>";
                str = str + "<td  colspan='1' align='left' valign='top' style='padding-left:3px'>Avg Cost per pcs</td>";
                str = str + "<td align='right' valign='top' style='padding-right:3px'>  " +Math.Round(Convert.ToDecimal(dt_filtered.Rows[0]["Salary"].ToString())/ Convert.ToDecimal(sumObject.ToString() ),0)+ " </td>";
                str = str + "</tr>";

                str = str + "</table>";

                str = str + "<table width='130px' border='0' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                str = str + " <tr> <td > Tailor: </td> <td > Helper: </td><td > Checker: </td></tr>";
                str = str + " <tr> <td align='left' style='padding-left:12px'> " + CountTailor / Convert.ToInt16(dtLine.Rows[0]["NoofLine"].ToString()) + " </td> <td align='left' style='padding-left:12px' > " + CountHelper / Convert.ToInt16(dtLine.Rows[0]["NoofLine"].ToString()) + " </td><td align='left' style='padding-left:12px'>  " + CountChecker / Convert.ToInt16(dtLine.Rows[0]["NoofLine"].ToString()) + " </td></tr>";

                str = str + "</table>";
                //*******************************

            }
            else
            {
                str = str + "<table  width='130px'  border='0' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                str = str + "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                str = str + "<td>No Record Found.</td>";
                str = str + "</tr>";
                str = str + "</table>";
            }
            Literal1.Text = str;
        }
        catch
        {
            string str = "";
            str = str + "<table  width='130px'  border='0' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            str = str + "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
            str = str + "<td>No Record Found.</td>";
            str = str + "</tr>";
            str = str + "</table>";
            Literal1.Text = str;
        }
    }


}