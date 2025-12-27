using DataAccess;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GIMS.Production.Report.IE_Manpower_Costing
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
        public static string BindReport(string FromDate, string ToDate, string Premises, string Department, string ReportType)
        {
            DataSet dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text
                , "sp_SelectIE_ManpowerCosting '" + FromDate + "','" + ToDate + "'");

            // ViewState["AllData"] = dt;
            DataTable dtd = new DataTable();
            if (Premises == "All" || Premises == "")
            {
                //  gv_ManpowerCosting.DataSource = dt.Tables[0];
                //   gv_ManpowerCosting.DataBind();
                if (dt.Tables[0].Rows.Count > 0)
                {
                    if (ReportType == "2")
                        dtd = dt.Tables[1];

                    if (ReportType == "1")
                        dtd = dt.Tables[0];
                    //  lblNarration.Text = dt.Tables[0].Rows[0]["OtherCostNarration"].ToString() + " And in Finishing include Fixed cost";
                }
            }
            else
            {
                if (dt.Tables[0].Rows.Count > 0)
                {
                    //   DataView dv;
                    //    dv = new DataView(dt.Tables[0], "Premises='" + Premises + "'", "Premises asc", DataViewRowState.CurrentRows);
                    //      gv_ManpowerCosting.DataSource = dv;
                    //    gv_ManpowerCosting.DataBind();

                    DataView dvV;
                    dvV = new DataView(dt.Tables[0], "Premises in ('" + Premises.Replace(",", "','") + "')", "Premises asc", DataViewRowState.CurrentRows);
                    dtd = dvV.ToTable();
                    // lblNarration.Text = dt.Tables[0].Rows[0]["OtherCostNarration"].ToString() + " And in Finishing include Fixed cost";
                }

            }
            return ExcelExport(dt, dtd, FromDate, ToDate, 0, Department, ReportType);

        }

        public static string ExcelExport(DataSet ds, DataTable dt, string FromDate, string Todate, int Type, string Department, string ReportType)
        {
            if(Department == "")
            {
                Department = "All";
            }
            var colspan = "20";
            if (Department == "All" || Department == "")
                colspan = ReportType == "1" ? "21" : "20";
            else
                colspan = ReportType == "1" ? "5" : "4";

            //DataTable dt = (DataTable)ViewState["ExcelData"];
            //DataSet ds = (DataSet)ViewState["AllData"];


            StringBuilder objStr = new StringBuilder();
            objStr.Append(@"<style> .textmode { mso-number-format:\@; } </style>");

            objStr.Append("<table width='100%' border='1' cellspacing='0' class='G_FixedTableHeader' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'><thead> ");
            objStr.Append("<tr style='background-color: #c0c0c0'>");
            objStr.Append("<th class=' ' style='border:1px solid black;font-weight: bold;text-align:left;width:70px' > Date </th> ");
            objStr.Append("<th  style='border:1px solid black;font-weight: bold;text-align:left' > Premises </th> ");
            if (Department.Contains("All") || Department.Contains("Cutting"))
            {
                objStr.Append("<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Cutting Qty </th> ");
                objStr.Append("<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Cutting Amount </th> ");
                objStr.Append("<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Cutting Avg. Cost </th> ");
            }
            if (Department.Contains("All") || Department.Contains("Sewing"))
            {
                objStr.Append("<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Sewing Qty </th> ");
                objStr.Append("<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Sewing Amount </th> ");
                objStr.Append("<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Sewing Avg. Cost </th> ");
            }
            if (Department.Contains("All") || Department.Contains("Embroidery"))
            {
                objStr.Append("<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Embroidery Qty </th> ");
                objStr.Append("<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Embroidery Amount </th> ");
                objStr.Append("<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Embroidery Avg. Cost </th> ");
            }
            if (Department.Contains("All") || Department.Contains("Finishing"))
            {
                objStr.Append("<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Finishing Qty </th> ");
                objStr.Append("<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Finishing Amount </th> ");
                objStr.Append("<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Finishing Avg. Cost </th> ");
            }
            if (Department.Contains("All") || Department.Contains("Washing"))
            {
                objStr.Append("<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Washing Qty </th> ");
                objStr.Append("<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Washing Amount </th> ");
                objStr.Append("<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Washing Avg. Cost </th> ");
            }
            if (Department.Contains("All") || Department.Contains("Packing"))
            {
                objStr.Append("<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Packing Qty </th> ");
                objStr.Append("<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Packing Amount </th> ");
                objStr.Append("<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Packing Avg. Cost </th> ");
            }
            if (Department.Contains("All") || Department == "")
                objStr.Append("<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Total Amount</th> ");


            objStr.Append("</tr> </thead> <tbody> ");

            float TotcutQty = 0;
            float TotcutCost = 0;
            float TotcutAvg = 0;

            float TotSewingQty = 0;
            float TotSewingCost = 0;
            float TotSewingAvg = 0;

            float TotEMBROIDERYQty = 0;
            float TotEMBROIDERYCost = 0;
            float TotEMBROIDERYAvg = 0;


            float TotFINISHINGQty = 0;
            float TotFINISHINGCost = 0;
            float TotFINISHINGAvg = 0;
            float TotFINISHINGCost_New = 0;

            float TotWASHINGQty = 0;
            float TotWASHINGCost = 0;
            float TotWASHINGAvg = 0;

            float TotPACKINGQty = 0;
            float TotPACKINGCost = 0;
            float TotPACKINGAvg = 0;

            float GrandTotal = 0;


            for (int i = 0; i < dt.Rows.Count; i++)
            {
                objStr.Append("<tr>  ");
                if (ReportType == "1")
                    objStr.Append("<td style='text-align:Left'> " + dt.Rows[i]["PlanDate"].ToString() + "  </td> ");

                objStr.Append("<td style='text-align:Left'>  " + dt.Rows[i]["PREMISESNAME"].ToString() + dt.Rows[i]["Shift"].ToString() + "  </td> ");
                string URL = "";
                if (Department.Contains("All") || Department.Contains("Cutting"))
                {
                    objStr.Append("<td style='text-align:right'> " + dt.Rows[i]["CUTTING_Qty"].ToString() + "  </td> ");

                    objStr.Append("<td style='text-align:right'>  " + CommonModule.ConvertStringToFloat(dt.Rows[i]["CUTTING_Cost"].ToString()) + "  </td> ");

                    if (Type == 1 || dt.Rows[i]["CUTTING_AvgCost"].ToString() == "-" || dt.Rows[i]["CUTTING_AvgCost"].ToString() == "N/A")
                        objStr.Append("<td style='text-align:right'> " + dt.Rows[i]["CUTTING_AvgCost"].ToString() + " </td> ");
                    else
                    {
                        URL = "javascript:window.open('../ManPowerStatus/ProductionManPowerStatus.aspx?Dept=CUTTING&Date=" + dt.Rows[i]["PlanDate"].ToString().Replace(" ", "-") + "&Premises=" + dt.Rows[i]["Premises"].ToString() + "&Lineno=&Style=','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')";
                        objStr.Append("<td style='text-align:right'> <a herf='javascript:void(0);' onclick=" + URL + " > <u>" + CommonModule.ConvertNumberToString(dt.Rows[i]["CUTTING_AvgCost"].ToString(), 0) + "</u> <a> </td> ");
                    }
                }

                if (dt.Rows[i]["CUTTING_Qty"].ToString() != "N/A" && dt.Rows[i]["CUTTING_Qty"].ToString() != "" && dt.Rows[i]["CUTTING_Qty"].ToString() != "-")
                    TotcutQty += float.Parse(dt.Rows[i]["CUTTING_Qty"].ToString());
                if (dt.Rows[i]["CUTTING_Cost"].ToString() != "N/A" && dt.Rows[i]["CUTTING_Cost"].ToString() != "" && dt.Rows[i]["CUTTING_Cost"].ToString() != "-")
                    TotcutCost += float.Parse(dt.Rows[i]["CUTTING_Cost"].ToString());
                if (dt.Rows[i]["CUTTING_AvgCost"].ToString() != "N/A" && dt.Rows[i]["CUTTING_AvgCost"].ToString() != "" && dt.Rows[i]["CUTTING_AvgCost"].ToString() != "-")
                    TotcutAvg += float.Parse(dt.Rows[i]["CUTTING_AvgCost"].ToString());

                if (Department.Contains("All") || Department.Contains("Sewing"))
                {
                    objStr.Append("<td style='text-align:right'> " + dt.Rows[i]["SEWING_Qty"].ToString() + "  </td> ");
                    objStr.Append("<td style='text-align:right'> " + CommonModule.ConvertStringToFloat(dt.Rows[i]["SEWING_Cost"].ToString()) + "  </td>");
                    if (Type == 1 || dt.Rows[i]["SEWING_AvgCost"].ToString() == "-" || dt.Rows[i]["SEWING_AvgCost"].ToString() == "N/A")
                        objStr.Append("<td style='text-align:right'> " + dt.Rows[i]["SEWING_AvgCost"].ToString() + " </td> ");
                    else
                    {
                        URL = "javascript:window.open('../ManPowerStatus/ProductionManPowerStatus.aspx?Dept=Sewing&Date=" + dt.Rows[i]["PlanDate"].ToString().Replace(" ", "-") + "&Premises=" + dt.Rows[i]["Premises"].ToString() + "&Lineno=&Style=','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')";
                        objStr.Append("<td style='text-align:right'> <a herf='javascript:void(0);' onclick=" + URL + " > <u>" + CommonModule.ConvertNumberToString(dt.Rows[i]["SEWING_AvgCost"].ToString(), 0) + "</u> <a> </td> ");
                    }
                }

                if (dt.Rows[i]["SEWING_Qty"].ToString() != "N/A" && dt.Rows[i]["SEWING_Qty"].ToString() != "" && dt.Rows[i]["SEWING_Qty"].ToString() != "-")
                    TotSewingQty += float.Parse(dt.Rows[i]["SEWING_Qty"].ToString());
                if (dt.Rows[i]["SEWING_Cost"].ToString() != "N/A" && dt.Rows[i]["SEWING_Cost"].ToString() != "" && dt.Rows[i]["SEWING_Cost"].ToString() != "-")
                    TotSewingCost += float.Parse(dt.Rows[i]["SEWING_Cost"].ToString());
                if (dt.Rows[i]["SEWING_AvgCost"].ToString() != "N/A" && dt.Rows[i]["SEWING_AvgCost"].ToString() != "" && dt.Rows[i]["SEWING_AvgCost"].ToString() != "-")
                    TotSewingAvg += float.Parse(dt.Rows[i]["SEWING_AvgCost"].ToString());

                if (Department.Contains("All") || Department.Contains("Embroidery"))
                {
                    objStr.Append("<td style='text-align:right'> " + dt.Rows[i]["EMBROIDERY_Qty"].ToString() + " </td> ");
                    objStr.Append("<td style='text-align:right'>  " + CommonModule.ConvertStringToFloat(dt.Rows[i]["EMBROIDERY_Cost"].ToString()) + " </td>");

                    if (Type == 1 || dt.Rows[i]["EMBROIDERY_AvgCost"].ToString() == "-" || dt.Rows[i]["EMBROIDERY_AvgCost"].ToString() == "N/A")
                        objStr.Append("<td style='text-align:right'> " + dt.Rows[i]["EMBROIDERY_AvgCost"].ToString() + " </td> ");
                    else
                    {
                        URL = "javascript:window.open('../ManPowerStatus/ProductionManPowerStatus.aspx?Dept=EMBROIDERY&Date=" + dt.Rows[i]["PlanDate"].ToString().Replace(" ", "-") + "&Premises=" + dt.Rows[i]["Premises"].ToString() + "&Lineno=&Style=','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')";
                        objStr.Append("<td style='text-align:right'> <a herf='javascript:void(0);' onclick=" + URL + " > <u>" + CommonModule.ConvertNumberToString(dt.Rows[i]["EMBROIDERY_AvgCost"].ToString(), 0) + "</u> <a> </td> ");
                    }
                }


                if (dt.Rows[i]["EMBROIDERY_Qty"].ToString() != "N/A" && dt.Rows[i]["EMBROIDERY_Qty"].ToString() != "" && dt.Rows[i]["EMBROIDERY_Qty"].ToString() != "-")
                    TotEMBROIDERYQty += float.Parse(dt.Rows[i]["EMBROIDERY_Qty"].ToString());
                if (dt.Rows[i]["EMBROIDERY_Cost"].ToString() != "N/A" && dt.Rows[i]["EMBROIDERY_Cost"].ToString() != "" && dt.Rows[i]["EMBROIDERY_Cost"].ToString() != "-")
                    TotEMBROIDERYCost += float.Parse(dt.Rows[i]["EMBROIDERY_Cost"].ToString());
                if (dt.Rows[i]["EMBROIDERY_AvgCost"].ToString() != "N/A" && dt.Rows[i]["EMBROIDERY_AvgCost"].ToString() != "" && dt.Rows[i]["EMBROIDERY_AvgCost"].ToString() != "-")
                    TotEMBROIDERYAvg += float.Parse(dt.Rows[i]["EMBROIDERY_AvgCost"].ToString());


                if (Department.Contains("All") || Department.Contains("Finishing"))
                {
                    objStr.Append("<td style='text-align:right'> " + dt.Rows[i]["FINISHING_Qty"].ToString() + " </td> ");
                    objStr.Append("<td style='text-align:right'>  " + CommonModule.ConvertStringToFloat(dt.Rows[i]["FINISHING_Cost"].ToString()) + " </td>");
                    if (Type == 1 || dt.Rows[i]["FINISHING_AvgCost"].ToString() == "-" || dt.Rows[i]["FINISHING_AvgCost"].ToString() == "N/A")
                        objStr.Append("<td style='text-align:right'> " + dt.Rows[i]["FINISHING_AvgCost"].ToString() + " </td> ");
                    else
                    {
                        URL = "javascript:window.open('../ManPowerStatus/ProductionManPowerStatus.aspx?Dept=FINISHING&Date=" + dt.Rows[i]["PlanDate"].ToString().Replace(" ", "-") + "&Premises=" + dt.Rows[i]["Premises"].ToString() + "&Lineno=&Style=','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')";
                        objStr.Append("<td style='text-align:right'> <a herf='javascript:void(0);' onclick=" + URL + " > <u>" + CommonModule.ConvertNumberToString(dt.Rows[i]["FINISHING_AvgCost"].ToString(), 0) + "</u> <a> </td>");
                    }
                }

                if (dt.Rows[i]["FINISHING_Qty"].ToString() != "N/A" && dt.Rows[i]["FINISHING_Qty"].ToString() != "" && dt.Rows[i]["FINISHING_Qty"].ToString() != "-")
                    TotFINISHINGQty += float.Parse(dt.Rows[i]["FINISHING_Qty"].ToString());
                if (dt.Rows[i]["FINISHING_Cost"].ToString() != "N/A" && dt.Rows[i]["FINISHING_Cost"].ToString() != "" && dt.Rows[i]["FINISHING_Cost"].ToString() != "-")
                    TotFINISHINGCost += float.Parse(dt.Rows[i]["FINISHING_Cost"].ToString());
                if (dt.Rows[i]["FINISHING_AvgCost"].ToString() != "N/A" && dt.Rows[i]["FINISHING_AvgCost"].ToString() != "" && dt.Rows[i]["FINISHING_AvgCost"].ToString() != "-")
                    TotFINISHINGCost_New += (float.Parse(dt.Rows[i]["FINISHING_Qty"].ToString()) * float.Parse(dt.Rows[i]["FINISHING_AvgCost"].ToString()));


                if (Department.Contains("All") || Department.Contains("Washing"))
                {
                    objStr.Append("<td style='text-align:right'> " + dt.Rows[i]["WASHING_Qty"].ToString() + "  </td>");
                    objStr.Append("<td style='text-align:right'> " + CommonModule.ConvertStringToFloat(dt.Rows[i]["WASHING_Cost"].ToString()) + "  </td> ");
                    if (Type == 1 || dt.Rows[i]["WASHING_AvgCost"].ToString() == "-" || dt.Rows[i]["WASHING_AvgCost"].ToString() == "N/A")
                        objStr.Append("<td style='text-align:right'> " + dt.Rows[i]["WASHING_AvgCost"].ToString() + " </td> ");
                    else
                    {
                        URL = "javascript:window.open('../ManPowerStatus/ProductionManPowerStatus.aspx?Dept=WASHING&Date=" + dt.Rows[i]["PlanDate"].ToString().Replace(" ", "-") + "&Premises=" + dt.Rows[i]["Premises"].ToString() + "&Lineno=&Style=','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')";
                        objStr.Append("<td style='text-align:right'> <a herf='javascript:void(0);' onclick=" + URL + " > <u>" + CommonModule.ConvertNumberToString(dt.Rows[i]["WASHING_AvgCost"].ToString(), 0) + "</u> <a> </td> ");
                    }
                }

                if (dt.Rows[i]["WASHING_Qty"].ToString() != "N/A" && dt.Rows[i]["WASHING_Qty"].ToString() != "" && dt.Rows[i]["WASHING_Qty"].ToString() != "-")
                    TotWASHINGQty += float.Parse(dt.Rows[i]["WASHING_Qty"].ToString());
                if (dt.Rows[i]["WASHING_Cost"].ToString() != "N/A" && dt.Rows[i]["WASHING_Cost"].ToString() != "" && dt.Rows[i]["WASHING_Cost"].ToString() != "-")
                    TotWASHINGCost += float.Parse(dt.Rows[i]["WASHING_Cost"].ToString());
                if (dt.Rows[i]["WASHING_AvgCost"].ToString() != "N/A" && dt.Rows[i]["WASHING_AvgCost"].ToString() != "" && dt.Rows[i]["WASHING_AvgCost"].ToString() != "-")
                    TotWASHINGAvg += float.Parse(dt.Rows[i]["WASHING_AvgCost"].ToString());

                if (Department.Contains("All") || Department.Contains("Packing"))
                {
                    objStr.Append("<td style='text-align:right'> " + dt.Rows[i]["PACKING_Qty"].ToString() + "  </td> ");
                    objStr.Append("<td style='text-align:right'> " + CommonModule.ConvertStringToFloat(dt.Rows[i]["PACKING_Cost"].ToString()) + "  </td> ");
                    if (Type == 1 || dt.Rows[i]["PACKING_AvgCost"].ToString() == "-" || dt.Rows[i]["PACKING_AvgCost"].ToString() == "N/A")
                        objStr.Append("<td style='text-align:right'> " + dt.Rows[i]["PACKING_AvgCost"].ToString() + " </td> ");
                    else
                    {
                        URL = "javascript:window.open('../ManPowerStatus/ProductionManPowerStatus.aspx?Dept=PACKING&Date=" + dt.Rows[i]["PlanDate"].ToString().Replace(" ", "-") + "&Premises=" + dt.Rows[i]["Premises"].ToString() + "&Lineno=&Style=','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')";
                        objStr.Append("<td style='text-align:right'> <a herf='javascript:void(0);' onclick=" + URL + " > <u>" + CommonModule.ConvertNumberToString(dt.Rows[i]["PACKING_AvgCost"].ToString(), 0) + "</u> <a> </td> ");
                    }
                }

                if (dt.Rows[i]["PACKING_Qty"].ToString() != "N/A" && dt.Rows[i]["PACKING_Qty"].ToString() != "" && dt.Rows[i]["PACKING_Qty"].ToString() != "-")
                    TotPACKINGQty += float.Parse(dt.Rows[i]["PACKING_Qty"].ToString());
                if (dt.Rows[i]["PACKING_Cost"].ToString() != "N/A" && dt.Rows[i]["PACKING_Cost"].ToString() != "" && dt.Rows[i]["PACKING_Cost"].ToString() != "-")
                    TotPACKINGCost += float.Parse(dt.Rows[i]["PACKING_Cost"].ToString());
                if (dt.Rows[i]["PACKING_AvgCost"].ToString() != "N/A" && dt.Rows[i]["PACKING_AvgCost"].ToString() != "" && dt.Rows[i]["PACKING_AvgCost"].ToString() != "-")
                    TotPACKINGAvg += float.Parse(dt.Rows[i]["PACKING_AvgCost"].ToString());

                if (Department.Contains("All") || Department == "")
                    objStr.Append("<td style='text-align:right'>" + dt.Rows[i]["Total_Qty"].ToString() + "</td> ");

                if (dt.Rows[i]["Total_Qty"].ToString() != "N/A" && dt.Rows[i]["Total_Qty"].ToString() != "" && dt.Rows[i]["Total_Qty"].ToString() != "-")
                    GrandTotal += float.Parse(dt.Rows[i]["Total_Qty"].ToString());

                objStr.Append("</tr> ");
            }


            objStr.Append("<tr style='background-color: #c0c0c0'> ");
            if (ReportType == "1")
                objStr.Append("<td class=' ' style='border:1px solid black; padding-right: 2px;font-weight: bold;'  >   </td> ");
            objStr.Append("<td class=' ' style='border:1px solid black;font-weight: bold;text-align:left' > Total(s) </td>");
            if (Department.Contains("All") || Department.Contains("Cutting"))
            {
                objStr.Append("<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' > " + TotcutQty.ToString("###########.##") + " </td>");
                objStr.Append("<td class='  textmode' style='border:1px solid black;font-weight: bold;text-align:right' > " + TotcutCost.ToString("###########") + "  </td> ");
                objStr.Append("<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' > " + CommonModule.ConvertStringToFloat((TotcutCost / TotcutQty).ToString()).ToString("###########") + " </td>");
            }
            if (Department.Contains("All") || Department.Contains("Sewing"))
            {
                objStr.Append("<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' > " + TotSewingQty.ToString("###########.##") + " </td>");
                objStr.Append("<td class='  textmode' style='border:1px solid black;font-weight: bold;text-align:right' > " + TotSewingCost.ToString("###########") + " </td> ");
                objStr.Append("<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' > " + CommonModule.ConvertStringToFloat((TotSewingCost / TotSewingQty).ToString()).ToString("###########") + " </td> ");
            }
            if (Department.Contains("All") || Department.Contains("Embroidery"))
            {
                objStr.Append("<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' > " + TotEMBROIDERYQty.ToString("###########.##") + " </td> ");
                objStr.Append("<td class='  textmode' style='border:1px solid black;font-weight: bold;text-align:right' > " + TotEMBROIDERYCost.ToString("###########") + "  </td> ");
                objStr.Append("<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' > " + CommonModule.ConvertStringToFloat((TotEMBROIDERYCost / TotEMBROIDERYQty).ToString()).ToString("###########") + "  </td>");
            }
            if (Department.Contains("All") || Department.Contains("Finishing"))
            {
                objStr.Append("<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' > " + TotFINISHINGQty.ToString("###########.##") + "  </td> ");
                objStr.Append("<td class='  textmode' style='border:1px solid black;font-weight: bold;text-align:right' > " + TotFINISHINGCost.ToString("###########") + " </td>");
                objStr.Append("<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' > " + CommonModule.ConvertStringToFloat((TotFINISHINGCost_New / TotFINISHINGQty).ToString()).ToString("###########") + " </td>");
            }
            if (Department.Contains("All") || Department.Contains("Washing"))
            {
                objStr.Append("<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' > " + TotWASHINGQty.ToString("###########.##") + "  </td>");
                objStr.Append("<td class='  textmode' style='border:1px solid black;font-weight: bold;text-align:right' >  " + TotWASHINGCost.ToString("###########") + "  </td>");
                objStr.Append("<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >  " + CommonModule.ConvertStringToFloat((TotWASHINGCost / TotWASHINGQty).ToString()).ToString("###########") + "  </td> ");
            }
            if (Department.Contains("All") || Department.Contains("Packing"))
            {
                objStr.Append("<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' > " + TotPACKINGQty.ToString("###########.##") + "  </td> ");
                objStr.Append("<td class='  textmode' style='border:1px solid black;font-weight: bold;text-align:right' > " + TotPACKINGCost.ToString("###########") + "  </td> ");
                objStr.Append("<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' > " + CommonModule.ConvertStringToFloat((TotPACKINGCost / TotPACKINGQty).ToString()).ToString("###########") + " </td> ");
            }
            if (Department.Contains("All"))
                objStr.Append("<td class='  textmode' style='border:1px solid black;font-weight: bold;text-align:right' >" + GrandTotal.ToString("###########.##") + "</td> ");
            objStr.Append("</tr> ");

            if (ds.Tables.Count == 3)
            {
                if (ds.Tables[2].Rows.Count > 0)
                {
                    foreach (DataRow row in ds.Tables[2].Rows)
                    {
                        if (row["Group"].ToString() == "0")
                            break;
                        objStr.Append("<tr style='background-color: #c0c0c0'> ");
                        if (ReportType == "1")
                            objStr.Append("<td class=' ' style='border:1px solid black; padding-right: 2px;font-weight: bold;'  >   </td> ");
                        objStr.Append("<td class=' ' style='border:1px solid black;font-weight: bold;text-align:left' > " + row["Premises"] + " </td> ");
                        if (Department.Contains("All") || Department.Contains("Cutting"))
                        {
                            objStr.Append("<td style='border:1px solid black;font-weight: bold;text-align:right'> " + row["CUTTING_Qty"].ToString() + "  </td> ");
                            objStr.Append("<td style='border:1px solid black;font-weight: bold;text-align:right'> " + CommonModule.ConvertStringToFloat(row["CUTTING_Cost"].ToString()) + "  </td> ");
                            objStr.Append("<td style='border:1px solid black;font-weight: bold;text-align:right'> " + CommonModule.ConvertStringToFloat(row["CUTTING_AvgCost"].ToString()).ToString("###########") + " </td>");
                        }

                        if (Department.Contains("All") || Department.Contains("Sewing"))
                        {
                            objStr.Append("<td style='border:1px solid black;font-weight: bold;text-align:right'> " + row["SEWING_Qty"].ToString() + "  </td> ");
                            objStr.Append("<td style='border:1px solid black;font-weight: bold;text-align:right'> " + CommonModule.ConvertStringToFloat(row["SEWING_Cost"].ToString()) + "  </td>");
                            objStr.Append("<td style='border:1px solid black;font-weight: bold;text-align:right'> " + CommonModule.ConvertStringToFloat(row["SEWING_AvgCost"].ToString()).ToString("###########") + " </td>");
                        }

                        if (Department.Contains("All") || Department.Contains("Embroidery"))
                        {
                            objStr.Append("<td style='border:1px solid black;font-weight: bold;text-align:right'> " + row["EMBROIDERY_Qty"].ToString() + " </td> ");
                            objStr.Append("<td style='border:1px solid black;font-weight: bold;text-align:right'>  " + CommonModule.ConvertStringToFloat(row["EMBROIDERY_Cost"].ToString()) + " </td> ");
                            objStr.Append("<td style='border:1px solid black;font-weight: bold;text-align:right'>  " + CommonModule.ConvertStringToFloat(row["EMBROIDERY_AvgCost"].ToString()).ToString("###########") + " </td> ");
                        }

                        if (Department.Contains("All") || Department.Contains("Finishing"))
                        {
                            objStr.Append("<td style='border:1px solid black;font-weight: bold;text-align:right'> " + row["FINISHING_Qty"].ToString() + " </td> ");
                            objStr.Append("<td style='border:1px solid black;font-weight: bold;text-align:right'>  " + CommonModule.ConvertStringToFloat(row["FINISHING_Cost"].ToString()) + " </td>");
                            objStr.Append("<td style='border:1px solid black;font-weight: bold;text-align:right'>" + CommonModule.ConvertStringToFloat(row["FINISHING_AvgCost"].ToString()).ToString("###########") + " </td>");
                        }

                        if (Department.Contains("All") || Department.Contains("Washing"))
                        {
                            objStr.Append("<td style='border:1px solid black;font-weight: bold;text-align:right'> " + row["WASHING_Qty"].ToString() + "  </td> ");
                            objStr.Append("<td style='border:1px solid black;font-weight: bold;text-align:right'> " + CommonModule.ConvertStringToFloat(row["WASHING_Cost"].ToString()) + "  </td> ");
                            objStr.Append("<td style='border:1px solid black;font-weight: bold;text-align:right'> " + CommonModule.ConvertStringToFloat(row["WASHING_AvgCost"].ToString()).ToString("###########") + "  </td> ");
                        }

                        if (Department.Contains("All") || Department.Contains("Packing"))
                        {
                            objStr.Append("<td style='border:1px solid black;font-weight: bold;text-align:right'> " + row["PACKING_Qty"].ToString() + "  </td> ");
                            objStr.Append("<td style='border:1px solid black;font-weight: bold;text-align:right'> " + CommonModule.ConvertStringToFloat(row["PACKING_Cost"].ToString()) + "  </td>");
                            objStr.Append("<td style='border:1px solid black;font-weight: bold;text-align:right'>" + CommonModule.ConvertStringToFloat(row["PACKING_AvgCost"].ToString()).ToString("###########") + " </td>");
                        }
                        if (Department.Contains("All") || Department == "")
                        {
                            objStr.Append("<td style='border:1px solid black;font-weight: bold;text-align:right'>" + row["Total_Qty"].ToString() + "</td> ");
                        }
                        objStr.Append("</tr> ");
                    }
                }
            }

            //str += "<tr>";
            //if (Department == "All" || Department == "Finishing")
            //    str += "<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' colspan='" + colspan + "'  > " + dt.Rows[0]["OtherCostNarration"].ToString() + " And in Finishing include Fixed cost" + " </td> ";
            //else
            //    str += "<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' colspan='" + colspan + "'  > " + dt.Rows[0]["OtherCostNarration"].ToString() + " </td> ";
            //str += "</tr>";



            objStr.Append("<tbody></Table> ");


            //if (Type == 1)
            //{
            //    HttpContext.Current.Response.Buffer = true;
            //    HttpContext.Current.Response.ContentType = "application/ms-excel";
            //    HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
            //    HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=ManPowerCosting.xls");
            //    HttpContext.Current.Response.Charset = "utf-8";
            //    HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

            //    HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
            //    HttpContext.Current.Response.Write(str);
            //    HttpContext.Current.Response.Write("</font>");
            //    HttpContext.Current.Response.Flush();
            //    HttpContext.Current.Response.End();
            //}

            return objStr.ToString();

        }

        #region Bind Premises
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
        public static CParty[] BindPremises()
        {
            string Search = "";
            DataTable dt = new DataTable();
            List<CParty> details = new List<CParty>();
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {

                string str = "select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode from Premises where Work_Prod = 'Y'    Order by id ";
                using (SqlCommand cmd = new SqlCommand(str, con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);

                    foreach (DataRow dtrow in dt.Rows)
                    {
                        CParty Party = new CParty();
                        Party.DataID = dtrow["CompCode"].ToString();
                        Party.DataValue = dtrow["PREMISES"].ToString();

                        details.Add(Party);
                    }
                }
            }
            return details.ToArray();
        }
        public class CParty
        {
            public string DataID { get; set; }
            public string DataValue { get; set; }
        }
        #endregion
    }
}