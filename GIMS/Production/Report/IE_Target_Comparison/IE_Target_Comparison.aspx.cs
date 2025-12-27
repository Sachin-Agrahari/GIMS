using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Report_IE_Target_Comparison_IE_Target_Comparison : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    //[WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    //public static string BindReport(string ReportType, string Premises, string txtFdate, string txtTdate, string LineNo, string Dept)
    //{

    //}

    //[WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    //public static string DOPReportSummary(DataSet ds, string FDate, string TDate, string Dept)
    //{
    //    DataTable dt = ds.Tables[0];

    //    StringBuilder StrRep = new StringBuilder();
    //    try
    //    {
    //        string header = "";
    //        if (dt.Rows.Count > 0)
    //        {
    //            header = "              Planning : " + dt.Rows[0]["PlanningPer"].ToString() + "%";
    //        }
   
    //        StrRep.Append("<table id='Tblmain' border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font-size:12px;border-collapse: collapse;width:1000px;' >");
    //        StrRep.Append("<thead>");

    //        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
    //        StrRep.Append("<th style='text-align:left;width:20px;font-size:13px;' ></th>");
    //        StrRep.Append("<th style='text-align:left;font-size:13px;width:60px;' >Factory</th>");
    //        StrRep.Append("<th style='text-align:left;font-size:13px;' >Line</th>");
    //        StrRep.Append("<th style='text-align:left;font-size:13px;' >Style</th>");
    //        StrRep.Append("<th style='text-align:right;font-size:13px;' >Plan Days</th>");
    //        StrRep.Append("<th style='text-align:right;font-size:13px;' >Plan PCS</th>");

    //        StrRep.Append("<th style='text-align:left;width:70px;font-size:13px;' >Load Dt</th>");
    //        StrRep.Append("<th style='text-align:left;font-size:13px;' >Day</th>");
    //        StrRep.Append("<th style='text-align:left;font-size:13px;'  > <div><span> SAM </div></span></th>");
    //        StrRep.Append("<th style='text-align:right;font-size:13px;' > <div><span> Act OP</div></span></th>");
    //        StrRep.Append("<th style='text-align:right;font-size:13px;' > <div><span> Plan OP</div></span></th>");            
    //        StrRep.Append("<th style='text-align:right;font-size:13px;' > <div><span> Target PCS</div></span></th>");
    //        StrRep.Append("<th style='text-align:right;font-size:13px;' > <div><span> Actual Out Pcs</div></span></th>");
    //        StrRep.Append("<th style='text-align:right;font-size:13px;'> <div><span>Variance </div></span></th>");
    //        StrRep.Append("<th style='text-align:right;font-size:13px;'> <div><span>Lost Revenue </div></span></th>");
    //        StrRep.Append("<th style='text-align:right;font-size:13px;' > <div><span> IE Target </div></span></th>");
    //        StrRep.Append("<th style='text-align:right;font-size:13px;' > <div><span> Today Cost </div></span></th>");
    //        StrRep.Append("<th style='text-align:right;font-size:13px;' > <div><span> Cumulative Cost </div></span></th>");
    //        StrRep.Append("<th style='text-align:right;font-size:13px;width:60px' > <div><span> Target Efficiency </div></span></th>");
    //        StrRep.Append("<th style='text-align:right;font-size:13px;width:60px' > <div><span> Actual Efficiency </div></span></th>");
    //        StrRep.Append("<th style='text-align:left;font-size:13px;' > <div><span> Remark </div></span></th>");
    //        StrRep.Append("</tr>");

    //        StrRep.Append("</thead>");
    //        StrRep.Append("<tbody>");

    //        float ActOP = 0, DRMP = 0, DRGW = 0, Target = 0, OutPcs = 0, LostPcs = 0, MinProduce = 0, MinAvailable = 0, MultiLine = 0, Dtype = 0, Revenue = 0;

    //        if (Dept.ToUpper() == "SEWING")
    //            Dtype = 1;

    //        int Cnt = 1;
    //        var OtherCostNarration = "";
    //        decimal TotalPlanQty = 0;
    //        decimal TotalPlanDays = 0;
    //        decimal TotalActOP = 0;
    //        decimal TotalPlanOP = 0;
    //        decimal TotalTargetPCS = 0;
    //        decimal TotalActOutPCS = 0;
    //        decimal TotalTarEff = 0;
    //        decimal TotalActEff = 0;
    //        decimal TotalRevenue = 0;
    //        for (int i = 0; i < dt.Rows.Count; i++)
    //        {
    //            DataView Dv = dt.DefaultView;
    //            Dv.RowFilter = " LineCount > 1 and LineRow = 1 ";

    //            StrRep.Append("<tr>");

    //            StrRep.Append("<td style='text-align:left;border-top: 1px;'>" + Cnt.ToString() + "</td>");

    //            if (dt.Rows[i]["UnitRow"].ToString() == "1")
    //            {
    //                // + FixCnt + Dv.Count

    //                int FixCnt = (dt.Rows[i]["Fixed_Count_OP"].ToString() != "0" && dt.Rows[i]["Fixed_Count_OP"].ToString() != "") ? 1 : 0;
    //                StrRep.Append("<td style='text-align:left;border-top: 1px;' RowSpan='" + (Convert.ToInt32(dt.Rows[i]["UnitCount"].ToString())) + "' >" + dt.Rows[i]["Premises"].ToString() + "</td>");

    //            }


    //            TotalPlanQty += Convert.ToDecimal(dt.Rows[i]["TotalPlanQty"].ToString());
    //            TotalPlanDays += Convert.ToDecimal(dt.Rows[i]["PlanDays"].ToString());

    //            TotalActOP += Convert.ToDecimal(dt.Rows[i]["Act OP"].ToString());
    //            TotalPlanOP += Convert.ToDecimal(dt.Rows[i]["No_Of_Operator"].ToString());
    //            TotalTargetPCS += Convert.ToDecimal(dt.Rows[i]["Target @"].ToString());
    //            TotalActOutPCS += Convert.ToDecimal(dt.Rows[i]["Out Pcs"].ToString());
    //            TotalTarEff += Convert.ToDecimal((dt.Rows[i]["Target Eff"].ToString() == "" ? "0" : dt.Rows[i]["Target Eff"].ToString()));
    //            TotalActEff += Convert.ToDecimal((dt.Rows[i]["Efficiency"].ToString() == "" ? "0" : dt.Rows[i]["Efficiency"].ToString()));

    //            TotalRevenue += Convert.ToDecimal((dt.Rows[i]["Revenue"].ToString() == "" ? "0" : dt.Rows[i]["Revenue"].ToString()));


    //            DataView DvShift = dt.DefaultView;
    //            DvShift.RowFilter = " LineCount > 1 and LineRow = 1 and Shift ='" + dt.Rows[i]["Shift"].ToString() + "' ";

    //            //  if (dt.Rows[i]["ShiftRow"].ToString() == "1")
    //            //       StrRep.Append("<td style='text-align:left;border-top: 1px;' RowSpan='" + (Convert.ToInt32(dt.Rows[i]["ShiftCount"].ToString()) + DvShift.Count) + "' >" + dt.Rows[i]["Shift"].ToString() + "</td>");

    //            StrRep.Append("<td style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Line_no"].ToString() + "</td>");

    //            //if (dt.Rows[i]["StyleRow"].ToString() == "1")
    //            //    StrRep.Append("<td style='text-align:left;border-top: 1px;' RowSpan='" + dt.Rows[i]["StyleCount"].ToString() + "' >" + dt.Rows[i]["StyleNo"].ToString() + "</td>");
    //            StrRep.Append("<td style='text-align:left;border-top: 1px;' >" + dt.Rows[i]["StyleNo"].ToString() + "</td>");
    //            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + (dt.Rows[i]["PlanDays"].ToString() == "0" ? "" : dt.Rows[i]["PlanDays"].ToString()) + "</td>");
    //            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + (dt.Rows[i]["TotalPlanQty"].ToString() == "0" ? "" : dt.Rows[i]["TotalPlanQty"].ToString()) + "</td>");

    //            StrRep.Append("<td style='text-align:left;border-top: 1px;min-width:70px'>" + dt.Rows[i]["LoadDt"].ToString() + "</td>");

    //            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + ((dt.Rows[i]["Days"].ToString() == "" || dt.Rows[i]["Days"].ToString() == "0") ? "" : dt.Rows[i]["Days"].ToString()) + "</td>");
    //            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + ((dt.Rows[i]["SMV"].ToString() == "" || dt.Rows[i]["SMV"].ToString() == "0") ? "" : Convert.ToSingle(dt.Rows[i]["SMV"].ToString()).ToString("#####.00")) + "</td>");

    //            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + ((dt.Rows[i]["Act OP"].ToString() == "" || dt.Rows[i]["Act OP"].ToString() == "0") ? "" : dt.Rows[i]["Act OP"].ToString()) + "</td>");
    //            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + ((dt.Rows[i]["No_Of_Operator"].ToString() == "" || dt.Rows[i]["No_Of_Operator"].ToString() == "0") ? "" : dt.Rows[i]["No_Of_Operator"].ToString()) + "</td>");
    //            //  StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["DR GW (Min)"].ToString() + "</td>");
    //            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + ((dt.Rows[i]["Target @"].ToString() == "" || dt.Rows[i]["Target @"].ToString() == "0") ? "" : dt.Rows[i]["Target @"].ToString()) + "</td>");
    //            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + ((dt.Rows[i]["Out Pcs"].ToString() == "" || dt.Rows[i]["Out Pcs"].ToString() == "0") ? "" : dt.Rows[i]["Out Pcs"].ToString()) + "</td>");
    //            var Style = "";
    //            OtherCostNarration = dt.Rows[i]["OtherCostNarration"].ToString();

    //            if (ConvertToFloat(dt.Rows[i]["Target @"].ToString()) > 0)
    //            {
    //                if (ConvertToFloat(dt.Rows[i]["Lost Pcs"].ToString()) > 0)
    //                {
    //                    Style = "color: red;";
    //                    StrRep.Append("<td style='text-align:right;border-top: 1px;" + Style + "'" + SetColor(dt.Rows[i]["Lost Pcs"].ToString()) + "'>-" + Math.Abs((ConvertToFloat(dt.Rows[i]["Lost Pcs"].ToString()) < 0 ? 0 : ConvertToFloat(dt.Rows[i]["Lost Pcs"].ToString()))) + "</td>");
    //                }
    //                else
    //                {
    //                    Style = "color: green;";
    //                    StrRep.Append("<td style='text-align:right;border-top: 1px;" + Style + "'" + SetColor(dt.Rows[i]["Lost Pcs"].ToString()) + "'>" + Math.Abs(ConvertToFloat(dt.Rows[i]["Lost Pcs"].ToString())) + "</td>");
    //                }
    //            }
    //            else
    //            {
    //                StrRep.Append("<td style='text-align:right;border-top: 1px;" + Style + "'" + SetColor(dt.Rows[i]["Lost Pcs"].ToString()) + "'> </td>");
    //            }

    //            StrRep.Append("<td style='text-align:right;border-top: 1px;" + Style + "'> " + dt.Rows[i]["Revenue"].ToString() + "</td>");

    //            // StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Min Produce"].ToString() + "</td>");
    //            // StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Min Available"].ToString() + "</td>");

    //            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + ((dt.Rows[i]["IE_Target"].ToString() == "" || dt.Rows[i]["IE_Target"].ToString() == "0") ? "" : Convert.ToSingle(dt.Rows[i]["IE_Target"].ToString()).ToString("#####.00")) + " </td>");
    //            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["TodayCost"].ToString() + " </td>");
    //            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["CumCost"].ToString() + " </td>");

    //            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + ((dt.Rows[i]["Target Eff"].ToString() == "" || dt.Rows[i]["Target Eff"].ToString() == "0") ? "" : Convert.ToSingle(dt.Rows[i]["Target Eff"].ToString()).ToString("#####.00")) + "</td>");


    //            //StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + dt.Rows[i]["Efficiency"].ToString() + "</td>");
    //            StrRep.Append("<td style='text-align:right;border-top: 1px;'>" + ((dt.Rows[i]["Efficiency"].ToString() == "" || dt.Rows[i]["Efficiency"].ToString() == "0") ? "" : Convert.ToSingle(dt.Rows[i]["Efficiency"].ToString()).ToString("#####.00")) + "</td>");

    //            StrRep.Append("<td style='text-align:left;border-top: 1px;'>" + dt.Rows[i]["Remark"].ToString() + "</td>");
               
    //            StrRep.Append("</tr>");


    //            if (dt.Rows[i]["LineRow"].ToString() != "1")
    //            {
    //                ActOP = 0;
    //                DRMP = 0;
    //                DRGW = 0;
    //                Target = 0;
    //                OutPcs = 0;
    //                LostPcs = 0;
    //                MinProduce = 0;
    //                MinAvailable = 0;
    //                Revenue = 0;
    //            }

    //            ActOP += ConvertFloat(dt.Rows[i]["Act OP"].ToString());
    //            DRMP += ConvertFloat(dt.Rows[i]["DR MP"].ToString());
    //            DRGW += ConvertFloat(dt.Rows[i]["DR GW (Min)"].ToString());
    //            Target += ConvertFloat(dt.Rows[i]["Target @"].ToString());
    //            OutPcs = ConvertFloat(dt.Rows[i]["Out Pcs"].ToString());
    //            LostPcs = ConvertFloat(dt.Rows[i]["Lost Pcs"].ToString());
    //            MinProduce = ConvertFloat(dt.Rows[i]["Min Produce"].ToString());
    //            MinAvailable = ConvertFloat(dt.Rows[i]["Min Available"].ToString());
    //            Revenue = ConvertFloat(dt.Rows[i]["Revenue"].ToString());
    

    //            Cnt++;

    //        }

    //        StrRep.Append("</tbody>");
    //        //StrRep.Append("</table><div style='text-align: right;font-weight: bold;' >" + OtherCostNarration + "</div>");
    //        StrRep.Append("</table><div style='text-align: right;font-weight: bold;' >* As Per Salary</div>");

    //        StrRep3.Append("<table>");
    //        StrRep3.Append("<tr>");
    //        StrRep3.Append("<td rowspan=2 style='vertical-align: top;'>");
    //        StrRep3.Append(StrRep.ToString());
    //        StrRep3.Append("</td>");
    //        //StrRep3.Append("<td style='vertical-align: top;'>");
    //        //StrRep3.Append(StrRep2.ToString());
    //        //StrRep3.Append("</td>");
    //        StrRep3.Append("</tr>");

    //        //StrRep3.Append("<tr>");
    //        //StrRep3.Append("<td> <div id='chart2b' style='width: 200px; height: 450px;' ></div>");
    //        //StrRep3.Append("</td>");
    //        //StrRep3.Append("</tr>");

    //        StrRep3.Append("</table>");
    //    }
    //    catch
    //    {
    //    }

    //    return StrRep3.ToString();
    //}


}