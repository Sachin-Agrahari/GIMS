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

public partial class Production_Controls_ProductionRep_ActVsPlanned : System.Web.UI.UserControl
{
    decimal TotLine = 0, TotTailor = 0, TotChecker = 0, TotHelper = 0, TotTailorHours = 0, TotHPlanned = 0, TotPlanPer = 0,TotProdHPlanned = 0, TotProdHProduced = 0, TotProdPer = 0, TotLineCost = 0, TotAvgCostPer = 0;

    decimal TotProdPQty = 0, TotProdQProd = 0, TotProdPerQty = 0, TotPerCost = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        // BindProd("16-Aug-2014", "Sewing");

    }

    public void BindProd(string  PDate, string Dept)
    {
        try
        {
            LblDept.Text = Dept.ToString();
            LblDate.Text = PDate;

            SqlParameter[] paramsToStore = new SqlParameter[2];
            paramsToStore[0] = new SqlParameter("@DDate", SqlDbType.VarChar);
            paramsToStore[0].Value = PDate;
            paramsToStore[1] = new SqlParameter("@Dept", SqlDbType.NVarChar);
            paramsToStore[1].Value = Dept;
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "[Sp_ProdRep_VsActual]", paramsToStore).Tables[0];

            if (dt.Rows.Count > 0)
            {
                DateTime PDate1 = Convert.ToDateTime(PDate);
                TimeSpan t = new TimeSpan(1, 0, 0, 0);
                PDate1 = PDate1.Add(t);

                string str = "  <table width='1200px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                str += " <tr style='border: solid 0px #000000'>";
                str += "  <td style='padding-right: 2px; font-weight: bolder; border:none; outline:none;' colspan='5' >  </td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder;font-size:medium; text-align: center; vertical-align: top' colspan='3'> Planned(Hours)</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top' colspan='3' >Produced(Hours)</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder;font-size:medium; text-align: center; vertical-align: top' colspan='3' >Produced(Qty)</td>";
                str += "  <td style='border: none ; padding-right: 2px; font-weight: bolder;font-size:medium;' colspan='2' >  </td>";
                str += "  </tr>";
                str += "  <tr style='border: solid 2px #000000'>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium; text-align: left; vertical-align: top; width:110px'>Premises</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top; width:50px'>No of Line Running</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>No of Tailor</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Checker</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Helper</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Tailor Hours</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Hours Planned</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Plan %</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Hours Planned</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Hours Produced</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Prod %</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Qty Planned</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Qty Produced</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Prod. %</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Line Cost<br />";
                str += "   (in Rs.)</td>";
                str += "   <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top; width:70px'>Avg. Cost Per Pcs.</td>";
                str += "  </tr>";

                string URL_EmpDetail = "javascript:window.open('../ManPowerDetail/ManPowerDetail.aspx?Date=" + PDate + "&Dept=" + Dept + "";

                string URL_StyleWiseCosting = "javascript:window.open('../ManPowerStatus/ProductionManPowerStatus.aspx?Dept=" + Dept + "";

                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    //*****************************
                    str += "<tr>";
                    str += "  <td  style='border:2px solid black;font-size:small;  padding-right: 10px;text-align: Left'> " + dt.Rows[i]["N_CompCode"].ToString() + "</td> ";
                    str += "  <td  style='border:2px solid black; font-size:small;  padding-right: 5px;text-align: right' > " + dt.Rows[i]["NoofLine"].ToString() + " </td> ";
                    str += "  <td  style='border:2px solid black; font-size:small;  padding-right: 5px;text-align: right;text-decoration: underline;' ><a herf=\"#\" onClick=\"" + URL_EmpDetail + "&CompCode=" + dt.Rows[i]["CompCode"].ToString() + "&Cat=TAILOR','mywi2ndow','width=650,height=600,scrollbars=1')\"> " + dt.Rows[i]["TAILOR"].ToString() + "</a></td>";
                    str += "  <td  style='border:2px solid black;text-decoration: underline;font-size:small;  padding-right: 5px' align='right' ><a herf=\"#\" onClick=\"" + URL_EmpDetail + "&CompCode=" + dt.Rows[i]["CompCode"].ToString() + "&Cat=CHECKER','mywi2endow','width=650,height=600,scrollbars=1')\"> " + dt.Rows[i]["CHECKER"].ToString() + " </a></td>";
                    str += "  <td  style='border:2px solid black;text-decoration: underline; font-size:small;  padding-right: 5px' align='right' ><a herf=\"#\" onClick=\"" + URL_EmpDetail + "&CompCode=" + dt.Rows[i]["CompCode"].ToString() + "&Cat=HELPER','mywi24ndow','width=650,height=600,scrollbars=1')\"> " + dt.Rows[i]["HELPER"].ToString() + " </a></td>";
                    str += "  <td  style='border:2px solid black; font-size:small;  padding-right: 5px' align='right' > " + dt.Rows[i]["TAILORHours"].ToString() + "</td>";
                    str += "  <td  style='border:2px solid black; font-size:small;  padding-right: 5px' align='right' >" + dt.Rows[i]["HoursPlanned"].ToString() + " </b></td>";
                    str += "  <td  style='border:2px solid black; font-size:small;  padding-right: 5px' align='right' >" + dt.Rows[i]["PlanHPer"].ToString() + " </td>";
                    str += "  <td  style='border:2px solid black; font-size:small;  padding-right: 5px' align='right'>" + dt.Rows[i]["HoursPlanned"].ToString() + "</td> ";
                    str += "  <td  style='border:2px solid black; font-size:small;  padding-right: 5px' align='right'>" + dt.Rows[i]["HoursProd"].ToString() + "  </td> ";
                    str += "  <td  style='border:2px solid black; font-size:small;  padding-right: 5px' align='right'> " + dt.Rows[i]["ProdHPer"].ToString() + "</td>";
                    str += "  <td  style='border:2px solid black; font-size:small;  padding-right: 5px' align='right' >" + dt.Rows[i]["PlannedQty"].ToString() + "</td>";

                    string URL = "javascript:window.open('../StyleWise_Costing/DefaultPopup.aspx?Dept=" + Dept + "&Date=" + LblDate.Text + "&Premises=" + dt.Rows[i]["Compcode"].ToString() + "&Line=";

                    str += " <td style='border:2px solid black; font-size:small; text-decoration: underline; padding-right: 5px;' align='right' > <a herf=\"#\" onClick=\"" + URL + "','mywindow','width=800,height=400,scrollbars=1')\"> " + dt.Rows[i]["ProdQty"].ToString() + "</a></td>";

                    str += "  <td  style='border:2px solid black;font-size:small;  padding-right: 5px' align='right' >" + dt.Rows[i]["ProdPer"].ToString() + " </td>";
                    str += "  <td  style='border:2px solid black;font-size:small;  padding-right: 5px' align='right' >" + dt.Rows[i]["Salary"].ToString() + " </td>";
                    str += "  <td  style='border:2px solid black;font-size:small; text-decoration: underline; padding-right: 5px' align='right' ><a herf=\"#\" onClick=\"" + URL_StyleWiseCosting + "&Date=" + PDate + "&Premises=" + dt.Rows[i]["CompCode"].ToString() + "&Lineno=&Style=','mywi2ndow','width=650,height=600,scrollbars=1')\">" + dt.Rows[i]["CostPerPcs"].ToString() + "</a></td>";

                    str += "</tr>";
                    //***********************************************************
                    TotLine += Convert.ToDecimal(dt.Rows[i]["NoofLine"].ToString());
                    TotTailor += Convert.ToDecimal(dt.Rows[i]["TAILOR"].ToString());
                    TotChecker += Convert.ToDecimal(dt.Rows[i]["CHECKER"].ToString());
                    TotHelper += Convert.ToDecimal(dt.Rows[i]["HELPER"].ToString());

                    TotTailorHours += Convert.ToDecimal(dt.Rows[i]["TAILORHours"].ToString());
                    TotHPlanned += Convert.ToDecimal(dt.Rows[i]["HoursPlanned"].ToString());

                    TotProdHPlanned += Convert.ToDecimal(dt.Rows[i]["HoursPlanned"].ToString());
                    TotProdHProduced += Convert.ToDecimal(dt.Rows[i]["HoursProd"].ToString());

                    TotProdPQty += Convert.ToDecimal(dt.Rows[i]["PlannedQty"].ToString());
                    TotProdQProd += Convert.ToDecimal(dt.Rows[i]["ProdQty"].ToString());

                    TotLineCost += Convert.ToDecimal(dt.Rows[i]["Salary"].ToString());
                    TotPerCost += Convert.ToDecimal(dt.Rows[i]["CostPerPcs"].ToString());
                    TotAvgCostPer = 0;
                }

                TotPlanPer = Math.Round((TotHPlanned / TotTailorHours) * 100, 0);
                TotProdPer = Math.Round((TotProdHProduced / TotProdHPlanned) * 100, 0);
                TotProdPerQty = Math.Round((TotProdQProd / TotProdPQty) * 100, 0);
                TotAvgCostPer = Math.Round((TotLineCost / TotProdQProd), 0);
                str += "<tr  style='background:#bfbbbb'>";
                str += "  <td  style='border:2px solid black;font-weight: bolder; font-size:medium; padding-right: 10px' align='left'> Grand Total </td> ";
                str += "  <td  style='border:2px solid black;font-weight: bolder; font-size:medium; padding-right: 5px' align='right'> " + TotLine + "  </td> ";
                str += "  <td  style='border:2px solid black;font-weight: bolder; font-size:medium; padding-right: 5px' align='right' >" + TotTailor + " </td>";
                str += "  <td  style='border:2px solid black;font-weight: bolder; font-size:medium; padding-right: 5px' align='right' >" + TotChecker + " </td>";
                str += "  <td  style='border:2px solid black;font-weight: bolder; font-size:medium; padding-right: 5px' align='right' >" + TotHelper + " </td>";
                str += "  <td  style='border:2px solid black;font-weight: bolder; font-size:medium; padding-right: 5px' align='right' >" + TotTailorHours + " </td>";
                str += "  <td  style='border:2px solid black;font-weight: bolder; font-size:medium; padding-right: 5px' align='right' >" + TotHPlanned + " </b></td>";
                str += "  <td  style='border:2px solid black;font-weight: bolder; font-size:medium; padding-right: 5px' align='right' >" + TotPlanPer + " </td>";
                str += "  <td  style='border:2px solid black;font-weight: bolder; font-size:medium; padding-right: 5px' align='right'>" + TotProdHPlanned + "</td> ";
                str += "  <td  style='border:2px solid black;font-weight: bolder; font-size:medium; padding-right: 5px' align='right'> " + TotProdHProduced + " </td> ";
                str += "  <td  style='border:2px solid black;font-weight: bolder; font-size:medium; padding-right: 5px' align='right'>" + TotProdPer + "</td>";
                str += "  <td  style='border:2px solid black;font-weight: bolder; font-size:medium; padding-right: 5px' align='right'>" + TotProdPQty + "</td>";
                str += "  <td  style='border:2px solid black;font-weight: bolder; font-size:medium; padding-right: 5px' align='right' >" + TotProdQProd + " </td>";
                str += "  <td  style='border:2px solid black;font-weight: bolder; font-size:medium; padding-right: 5px' align='right' >" + TotProdPerQty + " </td>";
                str += "  <td  style='border:2px solid black;font-weight: bolder; font-size:medium; padding-right: 5px' align='right' >" + TotLineCost + " </td>";
                str += "  <td  style='border:2px solid black;font-weight: bolder; font-size:medium; padding-right: 5px' align='right' >" + TotAvgCostPer + "</td>";

                str += "</tr>";

                str += " </table>";// <div style='text-align:right;'> <b>*Above Cost Includes (pf @ 6% + esi @ 4% + bonus @ 4% + (Leave + Gratuity) @ 2%) 16% Approx </b> </div>";
                LtrlPRepActvsPlaned.Text = str;
            }
            else
            {
                string str = "  <table width='1200px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                str += " <tr style='border: solid 0px #000000'>";
                str += "  <td style='padding-right: 2px; font-weight: bolder; border:none; outline:none;' colspan='5' >  </td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder;font-size:medium; text-align: center; vertical-align: top' colspan='3'>Planned(Hours)</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top' colspan='3' >Produced(Hours)</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder;font-size:medium; text-align: center; vertical-align: top' colspan='3' >Produced(Qty)</td>";
                str += "  <td style='border: none ; padding-right: 2px; font-weight: bolder;font-size:medium;' colspan='2' >  </td>";
                str += "  </tr>";
                str += "  <tr style='border: solid 2px #000000'>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium; text-align: left; vertical-align: top; width:110px'>Premises</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top; width:50px'>No of Line Running</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>No of Tailor</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Checker</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Helper</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Tailor Hours</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Hours Planned</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Plan %</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Hours Planned</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Hours Produced</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Prod %</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Qty Planned</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Qty Produced</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Prod. %</td>";
                str += "  <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top'>Line Cost<br />";
                str += "   (in Rs.)</td>";
                str += "   <td style='border: 2px solid black; font-weight: bolder; font-size:medium;text-align: center; vertical-align: top; width:70px'>Avg. Cost Per Pcs.</td>";
                str += "  </tr>";

                str += "<tr>";
                str += "  <td colspan='16'  style='border:2px solid black;font-size:small;  padding-right: 10px;text-align: Left'> No Records Found.</td> ";

                str += "</tr>";
                str += " </table> ";//<div style='text-align:right;'> <b>*Above Cost Includes (pf @ 6% + esi @ 4% + bonus @ 4% + (Leave + Gratuity) @ 2%) 16% Approx </b> </div>";
                LtrlPRepActvsPlaned.Text = str;
            }
        }
        catch { }
    }
}