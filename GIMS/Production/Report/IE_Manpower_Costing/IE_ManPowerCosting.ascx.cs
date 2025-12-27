
using DataAccess;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class TandAapproval_Controls_IE_ManPowerCostingUC : System.Web.UI.UserControl
{

    decimal CUTTING_Qty = 0, CUTTING_Cost = 0, CUTTING_AvgCost = 0,
      FINISHING_Qty = 0, FINISHING_Cost = 0, FINISHING_AvgCost = 0,
      PACKING_Qty = 0, PACKING_Cost = 0, PACKING_AvgCost = 0,
      SEWING_Qty = 0, SEWING_Cost = 0, SEWING_AvgCost = 0,
      WASHING_Qty = 0, WASHING_Cost = 0, WASHING_AvgCost = 0
      , EMBROIDERY_Qty = 0, EMBROIDERY_Cost = 0, EMBROIDERY_AvgCost = 0, SumTotalCost;

    public Globle GBmethod = new Globle();

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void BindGrid(string FromDate, string ToDate, string Premises, string Department, string ReportType)
    {
        try
        {
            DataSet dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text
                , "sp_SelectIE_ManpowerCosting '" + FromDate + "','" + ToDate + "'");

            ViewState["AllData"] = dt;

            if (Premises == "All")
            {
                //  gv_ManpowerCosting.DataSource = dt.Tables[0];
                //   gv_ManpowerCosting.DataBind();
                if (dt.Tables[0].Rows.Count > 0)
                {
                    if (ReportType == "2")
                        ViewState["ExcelData"] = dt.Tables[1];

                    if (ReportType == "1")
                        ViewState["ExcelData"] = dt.Tables[0];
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
                    dvV = new DataView(dt.Tables[0], "Premises='" + Premises + "'", "Premises asc", DataViewRowState.CurrentRows);
                    ViewState["ExcelData"] = dvV.ToTable();
                    // lblNarration.Text = dt.Tables[0].Rows[0]["OtherCostNarration"].ToString() + " And in Finishing include Fixed cost";
                }

            }
            ExcelExport(FromDate, ToDate, 0, Department, ReportType);
            //Response.ClearContent();
            //Response.Buffer = true;
            //Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "BuyerWise.xls"));
            //Response.ContentType = "application/ms-excel";
            //StringWriter sw = new StringWriter();
            //HtmlTextWriter htw = new HtmlTextWriter(sw);
            //GridView DataGrid2 = new GridView();
            //DataGrid2.DataSource = dt;
            //DataGrid2.DataBind();
            //DataGrid2.Visible = true;
            //DataGrid2.AllowPaging = false;
            //DataGrid2.HeaderRow.Style.Add("background-color", "#6B696B");
            //DataGrid2.RenderControl(htw);
            //Response.Write(sw.ToString());
            //Response.End();
            //DataGrid2.Visible = false;
        }
        catch
        {
        }
    }

    public void ExcelExport()
    {
        //CreateStringFORExcel(string FromDate,string Todate);
        //Response.ClearContent();
        //Response.Buffer = true;
        //Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Production.xls"));
        //Response.ContentType = "application/ms-excel";
        //StringWriter sw = new StringWriter();
        //HtmlTextWriter htw = new HtmlTextWriter(sw);
        //GridView DataGrid2 = new GridView();
        //DataGrid2.DataSource = (DataTable)ViewState["ExcelData"];
        //DataGrid2.DataBind();
        //DataGrid2.Visible = true;
        //DataGrid2.AllowPaging = false;
        //DataGrid2.HeaderRow.Style.Add("background-color", "#6B696B");
        //DataGrid2.RenderControl(htw);
        //Response.Write(sw.ToString());
        //Response.End();
    }

    protected void gv_ManpowerCosting_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            #region Get Sum
            try
            {
                if ((((Label)e.Item.FindControl("Lbl_CutQty")).Text != "") && (((Label)e.Item.FindControl("Lbl_CutQty")).Text != "N/A"))
                {
                    CUTTING_Qty += Convert.ToDecimal(((Label)e.Item.FindControl("Lbl_CutQty")).Text);
                }
                //else
                //{
                //    ((Label)e.Item.FindControl("Lbl_CutQty")).Text = "";
                //}
            }
            catch
            { }
            try
            {
                if ((((Label)e.Item.FindControl("lbl_CutCost")).Text != "") && (((Label)e.Item.FindControl("lbl_CutCost")).Text != "N/A"))
                {
                    CUTTING_Cost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_CutCost")).Text);
                }
                //else
                //{
                //    ((Label)e.Item.FindControl("lbl_CutCost")).Text = "";
                //}
            }
            catch
            { }
            try
            {
                if ((((Label)e.Item.FindControl("lbl_CutAvg")).Text != "") && (((Label)e.Item.FindControl("lbl_CutAvg")).Text != "N/A"))
                {
                    CUTTING_AvgCost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_CutAvg")).Text);
                }
                //else
                //{
                //    ((Label)e.Item.FindControl("lbl_CutAvg")).Text = "";
                //}
            }
            catch
            { }
            try
            {
                if ((((Label)e.Item.FindControl("Lbl_FinishQty")).Text != "") && (((Label)e.Item.FindControl("Lbl_FinishQty")).Text != "N/A"))
                {
                    FINISHING_Qty += Convert.ToDecimal(((Label)e.Item.FindControl("Lbl_FinishQty")).Text);
                }
                //else
                //{
                //    ((Label)e.Item.FindControl("Lbl_FinishQty")).Text = "";
                //}
            }
            catch
            { }
            try
            {
                if ((((Label)e.Item.FindControl("lbl_FinishCost")).Text != "") && (((Label)e.Item.FindControl("lbl_FinishCost")).Text != "N/A"))
                {
                    FINISHING_Cost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_FinishCost")).Text);
                }
                //else
                //{
                //    ((Label)e.Item.FindControl("lbl_FinishCost")).Text = "";
                //}
            }
            catch
            { }
            try
            {
                if ((((Label)e.Item.FindControl("lbl_FinishAvg")).Text != "") && (((Label)e.Item.FindControl("lbl_FinishAvg")).Text != "N/A"))
                {
                    FINISHING_AvgCost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_FinishAvg")).Text);
                }
                //else
                //{
                //    ((Label)e.Item.FindControl("lbl_FinishAvg")).Text = "";
                //}
            }
            catch
            { }
            try
            {
                if ((((Label)e.Item.FindControl("Lbl_PackQty")).Text != "") && (((Label)e.Item.FindControl("Lbl_PackQty")).Text != "N/A"))
                {
                    PACKING_Qty += Convert.ToDecimal(((Label)e.Item.FindControl("Lbl_PackQty")).Text);
                }
                //else
                //{
                //    ((Label)e.Item.FindControl("Lbl_PackQty")).Text = "";
                //}
            }
            catch
            { }
            try
            {
                if ((((Label)e.Item.FindControl("lbl_PackCost")).Text != "") && (((Label)e.Item.FindControl("lbl_PackCost")).Text != "N/A"))
                {
                    PACKING_Cost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_PackCost")).Text);
                }
                //else
                //{
                //    ((Label)e.Item.FindControl("lbl_PackCost")).Text = "";
                //}
            }
            catch
            { }
            try
            {
                if ((((Label)e.Item.FindControl("lbl_PackAvg")).Text != "") && (((Label)e.Item.FindControl("lbl_PackAvg")).Text != "N/A"))
                {
                    PACKING_AvgCost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_PackAvg")).Text);
                }
                //else
                //{
                //    ((Label)e.Item.FindControl("lbl_PackAvg")).Text = "";
                //}
            }
            catch { }
            try
            {
                if ((((Label)e.Item.FindControl("Lbl_SewQty")).Text != "") && (((Label)e.Item.FindControl("Lbl_SewQty")).Text != "N/A"))
                {
                    SEWING_Qty += Convert.ToDecimal(((Label)e.Item.FindControl("Lbl_SewQty")).Text);
                }
                //else
                //{
                //    ((Label)e.Item.FindControl("Lbl_SewQty")).Text = "";
                //}
            }
            catch
            { }
            try
            {
                if ((((Label)e.Item.FindControl("lbl_SewCost")).Text != "") && (((Label)e.Item.FindControl("lbl_SewCost")).Text != "N/A"))
                {
                    SEWING_Cost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_SewCost")).Text);
                }
                //else
                //{
                //    ((Label)e.Item.FindControl("lbl_SewCost")).Text = "";
                //}
            }
            catch
            { }
            try
            {
                if ((((Label)e.Item.FindControl("lbl_SewAvg")).Text != "") && (((Label)e.Item.FindControl("lbl_SewAvg")).Text != "N/A"))
                {
                    SEWING_AvgCost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_SewAvg")).Text);
                }
                //else
                //{
                //    ((Label)e.Item.FindControl("lbl_SewAvg")).Text = "";
                //}
            }
            catch
            { }
            try
            {
                if ((((Label)e.Item.FindControl("Lbl_WashQty")).Text != "") && (((Label)e.Item.FindControl("Lbl_WashQty")).Text != "N/A"))
                {
                    WASHING_Qty += Convert.ToDecimal(((Label)e.Item.FindControl("Lbl_WashQty")).Text);
                }
                //else
                //{
                //    ((Label)e.Item.FindControl("Lbl_WashQty")).Text = "";
                //}
            }
            catch
            { }
            try
            {
                if ((((Label)e.Item.FindControl("lbl_WashCost")).Text != "") && (((Label)e.Item.FindControl("lbl_WashCost")).Text != "N/A"))
                {
                    WASHING_Cost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_WashCost")).Text);
                }
                //else
                //{
                //    ((Label)e.Item.FindControl("lbl_WashCost")).Text = "";
                //}
            }
            catch
            { }
            try
            {
                if ((((Label)e.Item.FindControl("lbl_WashAvg")).Text != "") && (((Label)e.Item.FindControl("lbl_WashAvg")).Text != "N/A"))
                {
                    WASHING_AvgCost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_WashAvg")).Text);
                }
                //else
                //{
                //    ((Label)e.Item.FindControl("lbl_WashAvg")).Text = "";
                //}

            }
            catch
            { }
            try
            {
                if ((((Label)e.Item.FindControl("Lbl_EmbroideryQty")).Text != "") && (((Label)e.Item.FindControl("Lbl_EmbroideryQty")).Text != "N/A"))
                {
                    EMBROIDERY_Qty += Convert.ToDecimal(((Label)e.Item.FindControl("Lbl_EmbroideryQty")).Text);
                }
                //else
                //{
                //    ((Label)e.Item.FindControl("Lbl_EmbroideryQty")).Text = "";
                //}

            }
            catch
            { }
            try
            {
                if ((((Label)e.Item.FindControl("lbl_EmbroiderytCost")).Text != "") && (((Label)e.Item.FindControl("lbl_EmbroiderytCost")).Text != "N/A"))
                {
                    EMBROIDERY_Cost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_EmbroiderytCost")).Text);
                }
                //else
                //{
                //    ((Label)e.Item.FindControl("lbl_EmbroiderytCost")).Text = "";
                //}
            }
            catch
            { }
            try
            {
                if ((((Label)e.Item.FindControl("lbl_EmbroideryAvg")).Text != "") && (((Label)e.Item.FindControl("lbl_EmbroideryAvg")).Text != "N/A"))
                {
                    EMBROIDERY_AvgCost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_EmbroideryAvg")).Text);
                }
                //else
                //{
                //    ((Label)e.Item.FindControl("lbl_EmbroideryAvg")).Text = "";
                //}

            }
            catch
            { }
            try
            {
                if ((((Label)e.Item.FindControl("lbl_Total_Qty")).Text != ""))
                {
                    SumTotalCost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_Total_Qty")).Text);
                }
                else
                {
                    ((Label)e.Item.FindControl("lbl_Total_Qty")).Text = "";
                }
            }
            catch
            { }
            #endregion
        }

        if (e.Item is GridFooterItem)
        {
            #region Set Sum
            try
            {
                ((Label)e.Item.FindControl("Lbl_TotalCutQty")).Text = CUTTING_Qty.ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_TotalCutCost")).Text = CUTTING_Cost.ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_TotalCutAvg")).Text = GBmethod.ConvertToFloat((CUTTING_Cost / CUTTING_Qty).ToString(), 2);
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("Lbl_TotalFinishQty")).Text = FINISHING_Qty.ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_TotalFinishCost")).Text = FINISHING_Cost.ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_TotalFinishAvg")).Text = GBmethod.ConvertToFloat((FINISHING_Cost / FINISHING_Qty).ToString(), 2);
            }
            catch
            { }
            try
            {

                ((Label)e.Item.FindControl("Lbl_TotalPackQty")).Text = PACKING_Qty.ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_TotalPackCost")).Text = PACKING_Cost.ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_TotalPackAvg")).Text = GBmethod.ConvertToFloat((PACKING_Cost / PACKING_Qty).ToString(), 2);
            }
            catch { }
            try
            {

                ((Label)e.Item.FindControl("Lbl_TotalSewQty")).Text = SEWING_Qty.ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_TotalSewCost")).Text = SEWING_Cost.ToString();
            }
            catch
            { }
            try
            {

                ((Label)e.Item.FindControl("lbl_TotalSewAvg")).Text = GBmethod.ConvertToFloat((SEWING_Cost / SEWING_Qty).ToString(), 2);
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("Lbl_TotalWashQty")).Text = WASHING_Qty.ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_TotalWashCost")).Text = WASHING_Cost.ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_TotalWashAvg")).Text = GBmethod.ConvertToFloat((WASHING_Cost / WASHING_Qty).ToString(), 2);
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("Lbl_TotalEmbroideryQty")).Text = EMBROIDERY_Qty.ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_TotalEmbroideryCost")).Text = EMBROIDERY_Cost.ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_TotalEmbroideryAvg")).Text = GBmethod.ConvertToFloat((EMBROIDERY_Cost / EMBROIDERY_Qty).ToString(), 2);
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_SumTotal_Qty")).Text = SumTotalCost.ToString();
            }
            catch
            { }

            #endregion
        }
    }

    string ConvertFloat(string data)
    {
        var CDate = "";
        if (data != "N/A" && data.Trim() != "" && data != "-")
            CDate = Convert.ToDouble(data).ToString("########");
        else if (data == "-" || data == "N/A")
            CDate = "N/A";

        return CDate;
    }

    public void ExcelExport(string FromDate, string Todate, int Type, string Department, string ReportType)
    {
        var colspan = "20";
        if (Department == "All")
            colspan = ReportType == "1" ? "21" : "20";
        else
            colspan = ReportType == "1" ? "5" : "4";

        DataTable dt = (DataTable)ViewState["ExcelData"];
        DataSet ds = (DataSet)ViewState["AllData"];

        string str = @"<style> .textmode { mso-number-format:\@; } </style>";

        str += "<table width='100%' border='1' cellspacing='0' class='G_FixedTableHeader' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'><thead> ";

        //if (FromDate == Todate)
        //{
        //    str += "<tr>";
        //    str += "<th  style='border:1px solid black;font-weight: bold;text-align:left' colspan='" + colspan + "'  >  " + FromDate + " </th> ";
        //    str += "</tr>";
        //}
        //else
        //{
        //    str += "<tr>";
        //    str += "<th  style='border:1px solid black;font-weight: bold;text-align:left' colspan='" + colspan + "'  > From  " + FromDate + " To  " + Todate + " </th> ";
        //    str += "</tr>";
        //}
        //str += "<tr>";
        //str += "<td class=' ' style='border:1px solid black;font-weight: bold;text-align:left' colspan='21'  >  </td> ";
        //str += "</tr>";

        //str += "<tr style='background-color: #c0c0c0;'> ";//<td class=' ' style='border:1px solid black; padding-right: 2px;font-weight: bold;min-width:70px; '  > Date  </td> ";

        //if (ReportType == "1")
        //    str += " <th class=' ' style='border:1px solid black; padding-right: 2px;font-weight: bold;min-width:70px; ' Rowspan='2'  > Date  </th> ";

        //str += "<th  style='border:1px solid black;font-weight: bold;text-align:left' > Premises </th> ";
        //if (Department == "All" || Department == "Cutting")
        //    str += "<th  style='border:1px solid black;font-weight: bold;text-align:center' colspan='3'> Cutting </th> ";

        //if (Department == "All" || Department == "Sewing")
        //    str += "<th  style='border:1px solid black;font-weight: bold;text-align:center' colspan='3'> Sewing </th> ";

        //if (Department == "All" || Department == "Embroidery")
        //    str += "<th  style='border:1px solid black;font-weight: bold;text-align:center' colspan='3'> Embroidery </th> ";

        //if (Department == "All" || Department == "Finishing")
        //    str += "<th style='border:1px solid black;font-weight: bold;text-align:center' colspan='3'> Finishing </th> ";

        //if (Department == "All" || Department == "Washing")
        //    str += "<th  style='border:1px solid black;font-weight: bold;text-align:center'  colspan='3'> Washing </th> ";

        //if (Department == "All" || Department == "Packing")
        //    str += "<th  style='border:1px solid black;font-weight: bold;text-align:center' colspan='3'> Packing </th> ";

        //if (Department == "All")
        //    str += "<th  style='border:1px solid black;font-weight: bold;text-align:right' >Total Amount</th> ";
        //str += "</tr>";

        str += "<tr style='background-color: #c0c0c0'>";//<td class=' ' style='border:1px solid black; padding-right: 2px;font-weight: bold;'  >   </td> ";
        str += "<th class=' ' style='border:1px solid black;font-weight: bold;text-align:left' > Date </th> ";
        str += "<th  style='border:1px solid black;font-weight: bold;text-align:left' > Premises </th> ";
        if (Department == "All" || Department == "Cutting")
        {
            str += "<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Cutting Qty </th> ";
            str += "<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Cutting Amount </th> ";
            str += "<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Cutting Avg. Cost </th> ";
        }
        if (Department == "All" || Department == "Sewing")
        {
            str += "<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Sewing Qty </th> ";
            str += "<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Sewing Amount </th> ";
            str += "<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Sewing Avg. Cost </th> ";
        }
        if (Department == "All" || Department == "Embroidery")
        {
            str += "<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Embroidery Qty </th> ";
            str += "<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Embroidery Amount </th> ";
            str += "<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Embroidery Avg. Cost </th> ";
        }
        if (Department == "All" || Department == "Finishing")
        {
            str += "<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Finishing Qty </th> ";
            str += "<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Finishing Amount </th> ";
            str += "<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Finishing Avg. Cost </th> ";
        }
        if (Department == "All" || Department == "Washing")
        {
            str += "<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Washing Qty </th> ";
            str += "<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Washing Amount </th> ";
            str += "<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Washing Avg. Cost </th> ";
        }
        if (Department == "All" || Department == "Packing")
        {
            str += "<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Packing Qty </th> ";
            str += "<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Packing Amount </th> ";
            str += "<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Packing Avg. Cost </th> ";
        }
        if (Department == "All")
            str += "<th class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >Total Amount</th> ";


        str += "</tr> </thead> <tbody> ";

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
            // str += "<tr><td style='text-align:Left'> " + dt.Rows[i]["PlanDate"].ToString() + "  </td> ";
            str += "<tr>  ";
            if (ReportType == "1")
                str += "<td style='text-align:Left'> " + dt.Rows[i]["PlanDate"].ToString() + "  </td> ";

            str += "<td style='text-align:Left'>  " + dt.Rows[i]["PREMISESNAME"].ToString() + dt.Rows[i]["Shift"].ToString() + "  </td> ";
            string URL = "";
            if (Department == "All" || Department == "Cutting")
            {
                str += "<td style='text-align:right'> " + dt.Rows[i]["CUTTING_Qty"].ToString() + "  </td> ";

                str += "<td style='text-align:right'>  " + ConvertFloat(dt.Rows[i]["CUTTING_Cost"].ToString()) + "  </td> ";

                if (Type == 1 || dt.Rows[i]["CUTTING_AvgCost"].ToString() == "-" || dt.Rows[i]["CUTTING_AvgCost"].ToString() == "N/A")
                    str += "<td style='text-align:right'> " + dt.Rows[i]["CUTTING_AvgCost"].ToString() + " </td> ";
                else
                {
                    URL = "javascript:window.open('../ManPowerStatus/ProductionManPowerStatus.aspx?Dept=CUTTING&Date=" + dt.Rows[i]["PlanDate"].ToString().Replace(" ", "-") + "&Premises=" + dt.Rows[i]["Premises"].ToString() + "&Lineno=&Style=','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')";
                    str += "<td style='text-align:right'> <a herf='javascript:void(0);' onclick=" + URL + " > <u>" + CommonModule.ConvertNumberToString(dt.Rows[i]["CUTTING_AvgCost"].ToString(), 0) + "</u> <a> </td> ";
                }
            }

            if (dt.Rows[i]["CUTTING_Qty"].ToString() != "N/A" && dt.Rows[i]["CUTTING_Qty"].ToString() != "" && dt.Rows[i]["CUTTING_Qty"].ToString() != "-")
                TotcutQty += float.Parse(dt.Rows[i]["CUTTING_Qty"].ToString());
            if (dt.Rows[i]["CUTTING_Cost"].ToString() != "N/A" && dt.Rows[i]["CUTTING_Cost"].ToString() != "" && dt.Rows[i]["CUTTING_Cost"].ToString() != "-")
                TotcutCost += float.Parse(dt.Rows[i]["CUTTING_Cost"].ToString());
            if (dt.Rows[i]["CUTTING_AvgCost"].ToString() != "N/A" && dt.Rows[i]["CUTTING_AvgCost"].ToString() != "" && dt.Rows[i]["CUTTING_AvgCost"].ToString() != "-")
                TotcutAvg += float.Parse(dt.Rows[i]["CUTTING_AvgCost"].ToString());

            if (Department == "All" || Department == "Sewing")
            {
                str += "<td style='text-align:right'> " + dt.Rows[i]["SEWING_Qty"].ToString() + "  </td> ";
                str += "<td style='text-align:right'> " + ConvertFloat(dt.Rows[i]["SEWING_Cost"].ToString()) + "  </td> ";
                //  str += "<td style='text-align:right'> " + dt.Rows[i]["SEWING_AvgCost"].ToString() + " </td> ";
                if (Type == 1 || dt.Rows[i]["SEWING_AvgCost"].ToString() == "-" || dt.Rows[i]["SEWING_AvgCost"].ToString() == "N/A")
                    str += "<td style='text-align:right'> " + dt.Rows[i]["SEWING_AvgCost"].ToString() + " </td> ";
                else
                {
                    URL = "javascript:window.open('../ManPowerStatus/ProductionManPowerStatus.aspx?Dept=Sewing&Date=" + dt.Rows[i]["PlanDate"].ToString().Replace(" ", "-") + "&Premises=" + dt.Rows[i]["Premises"].ToString() + "&Lineno=&Style=','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')";
                    str += "<td style='text-align:right'> <a herf='javascript:void(0);' onclick=" + URL + " > <u>" + CommonModule.ConvertNumberToString(dt.Rows[i]["SEWING_AvgCost"].ToString(), 0) + "</u> <a> </td> ";
                }
            }

            if (dt.Rows[i]["SEWING_Qty"].ToString() != "N/A" && dt.Rows[i]["SEWING_Qty"].ToString() != "" && dt.Rows[i]["SEWING_Qty"].ToString() != "-")
                TotSewingQty += float.Parse(dt.Rows[i]["SEWING_Qty"].ToString());
            if (dt.Rows[i]["SEWING_Cost"].ToString() != "N/A" && dt.Rows[i]["SEWING_Cost"].ToString() != "" && dt.Rows[i]["SEWING_Cost"].ToString() != "-")
                TotSewingCost += float.Parse(dt.Rows[i]["SEWING_Cost"].ToString());
            if (dt.Rows[i]["SEWING_AvgCost"].ToString() != "N/A" && dt.Rows[i]["SEWING_AvgCost"].ToString() != "" && dt.Rows[i]["SEWING_AvgCost"].ToString() != "-")
                TotSewingAvg += float.Parse(dt.Rows[i]["SEWING_AvgCost"].ToString());

            if (Department == "All" || Department == "Embroidery")
            {
                str += "<td style='text-align:right'> " + dt.Rows[i]["EMBROIDERY_Qty"].ToString() + " </td> ";
                str += "<td style='text-align:right'>  " + ConvertFloat(dt.Rows[i]["EMBROIDERY_Cost"].ToString()) + " </td> ";
                //str += "<td style='text-align:right'>  " + dt.Rows[i]["EMBROIDERY_AvgCost"].ToString() + " </td> ";
                if (Type == 1 || dt.Rows[i]["EMBROIDERY_AvgCost"].ToString() == "-" || dt.Rows[i]["EMBROIDERY_AvgCost"].ToString() == "N/A")
                    str += "<td style='text-align:right'> " + dt.Rows[i]["EMBROIDERY_AvgCost"].ToString() + " </td> ";
                else
                {
                    URL = "javascript:window.open('../ManPowerStatus/ProductionManPowerStatus.aspx?Dept=EMBROIDERY&Date=" + dt.Rows[i]["PlanDate"].ToString().Replace(" ", "-") + "&Premises=" + dt.Rows[i]["Premises"].ToString() + "&Lineno=&Style=','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')";
                    str += "<td style='text-align:right'> <a herf='javascript:void(0);' onclick=" + URL + " > <u>" + CommonModule.ConvertNumberToString(dt.Rows[i]["EMBROIDERY_AvgCost"].ToString(), 0) + "</u> <a> </td> ";
                }
            }


            if (dt.Rows[i]["EMBROIDERY_Qty"].ToString() != "N/A" && dt.Rows[i]["EMBROIDERY_Qty"].ToString() != "" && dt.Rows[i]["EMBROIDERY_Qty"].ToString() != "-")
                TotEMBROIDERYQty += float.Parse(dt.Rows[i]["EMBROIDERY_Qty"].ToString());
            if (dt.Rows[i]["EMBROIDERY_Cost"].ToString() != "N/A" && dt.Rows[i]["EMBROIDERY_Cost"].ToString() != "" && dt.Rows[i]["EMBROIDERY_Cost"].ToString() != "-")
                TotEMBROIDERYCost += float.Parse(dt.Rows[i]["EMBROIDERY_Cost"].ToString());
            if (dt.Rows[i]["EMBROIDERY_AvgCost"].ToString() != "N/A" && dt.Rows[i]["EMBROIDERY_AvgCost"].ToString() != "" && dt.Rows[i]["EMBROIDERY_AvgCost"].ToString() != "-")
                TotEMBROIDERYAvg += float.Parse(dt.Rows[i]["EMBROIDERY_AvgCost"].ToString());


            if (Department == "All" || Department == "Finishing")
            {
                str += "<td style='text-align:right'> " + dt.Rows[i]["FINISHING_Qty"].ToString() + " </td> ";
                str += "<td style='text-align:right'>  " + ConvertFloat(dt.Rows[i]["FINISHING_Cost"].ToString()) + " </td> ";
                //  str += "<td style='text-align:right'>" + dt.Rows[i]["FINISHING_AvgCost"].ToString() + " </td> ";
                if (Type == 1 || dt.Rows[i]["FINISHING_AvgCost"].ToString() == "-" || dt.Rows[i]["FINISHING_AvgCost"].ToString() == "N/A")
                    str += "<td style='text-align:right'> " +  dt.Rows[i]["FINISHING_AvgCost"].ToString() + " </td> ";
                else
                {
                    URL = "javascript:window.open('../ManPowerStatus/ProductionManPowerStatus.aspx?Dept=FINISHING&Date=" + dt.Rows[i]["PlanDate"].ToString().Replace(" ", "-") + "&Premises=" + dt.Rows[i]["Premises"].ToString() + "&Lineno=&Style=','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')";
                    str += "<td style='text-align:right'> <a herf='javascript:void(0);' onclick=" + URL + " > <u>" + CommonModule.ConvertNumberToString(dt.Rows[i]["FINISHING_AvgCost"].ToString(), 0) + "</u> <a> </td> ";
                }
            }

            if (dt.Rows[i]["FINISHING_Qty"].ToString() != "N/A" && dt.Rows[i]["FINISHING_Qty"].ToString() != "" && dt.Rows[i]["FINISHING_Qty"].ToString() != "-")
                TotFINISHINGQty += float.Parse(dt.Rows[i]["FINISHING_Qty"].ToString());
            if (dt.Rows[i]["FINISHING_Cost"].ToString() != "N/A" && dt.Rows[i]["FINISHING_Cost"].ToString() != "" && dt.Rows[i]["FINISHING_Cost"].ToString() != "-")
                TotFINISHINGCost += float.Parse(dt.Rows[i]["FINISHING_Cost"].ToString());
            if (dt.Rows[i]["FINISHING_AvgCost"].ToString() != "N/A" && dt.Rows[i]["FINISHING_AvgCost"].ToString() != "" && dt.Rows[i]["FINISHING_AvgCost"].ToString() != "-")
                // TotFINISHINGAvg += float.Parse(dt.Rows[i]["FINISHING_AvgCost"].ToString());
                TotFINISHINGCost_New += (float.Parse(dt.Rows[i]["FINISHING_Qty"].ToString()) * float.Parse(dt.Rows[i]["FINISHING_AvgCost"].ToString()));


            if (Department == "All" || Department == "Washing")
            {
                str += "<td style='text-align:right'> " + dt.Rows[i]["WASHING_Qty"].ToString() + "  </td> ";
                str += "<td style='text-align:right'> " + ConvertFloat(dt.Rows[i]["WASHING_Cost"].ToString()) + "  </td> ";
                // str += "<td style='text-align:right'> " + dt.Rows[i]["WASHING_AvgCost"].ToString() + "  </td> ";
                if (Type == 1 || dt.Rows[i]["WASHING_AvgCost"].ToString() == "-" || dt.Rows[i]["WASHING_AvgCost"].ToString() == "N/A")
                    str += "<td style='text-align:right'> " + dt.Rows[i]["WASHING_AvgCost"].ToString() + " </td> ";
                else
                {
                    URL = "javascript:window.open('../ManPowerStatus/ProductionManPowerStatus.aspx?Dept=WASHING&Date=" + dt.Rows[i]["PlanDate"].ToString().Replace(" ", "-") + "&Premises=" + dt.Rows[i]["Premises"].ToString() + "&Lineno=&Style=','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')";
                    str += "<td style='text-align:right'> <a herf='javascript:void(0);' onclick=" + URL + " > <u>" + CommonModule.ConvertNumberToString(dt.Rows[i]["WASHING_AvgCost"].ToString(), 0) + "</u> <a> </td> ";
                }
            }

            if (dt.Rows[i]["WASHING_Qty"].ToString() != "N/A" && dt.Rows[i]["WASHING_Qty"].ToString() != "" && dt.Rows[i]["WASHING_Qty"].ToString() != "-")
                TotWASHINGQty += float.Parse(dt.Rows[i]["WASHING_Qty"].ToString());
            if (dt.Rows[i]["WASHING_Cost"].ToString() != "N/A" && dt.Rows[i]["WASHING_Cost"].ToString() != "" && dt.Rows[i]["WASHING_Cost"].ToString() != "-")
                TotWASHINGCost += float.Parse(dt.Rows[i]["WASHING_Cost"].ToString());
            if (dt.Rows[i]["WASHING_AvgCost"].ToString() != "N/A" && dt.Rows[i]["WASHING_AvgCost"].ToString() != "" && dt.Rows[i]["WASHING_AvgCost"].ToString() != "-")
                TotWASHINGAvg += float.Parse(dt.Rows[i]["WASHING_AvgCost"].ToString());

            if (Department == "All" || Department == "Packing")
            {
                str += "<td style='text-align:right'> " + dt.Rows[i]["PACKING_Qty"].ToString() + "  </td> ";
                str += "<td style='text-align:right'> " + ConvertFloat(dt.Rows[i]["PACKING_Cost"].ToString()) + "  </td> ";
                // str += "<td style='text-align:right'>" + dt.Rows[i]["PACKING_AvgCost"].ToString() + " </td> ";
                if (Type == 1 || dt.Rows[i]["PACKING_AvgCost"].ToString() == "-" || dt.Rows[i]["PACKING_AvgCost"].ToString() == "N/A")
                    str += "<td style='text-align:right'> " +  dt.Rows[i]["PACKING_AvgCost"].ToString() + " </td> ";
                else
                {
                    URL = "javascript:window.open('../ManPowerStatus/ProductionManPowerStatus.aspx?Dept=PACKING&Date=" + dt.Rows[i]["PlanDate"].ToString().Replace(" ", "-") + "&Premises=" + dt.Rows[i]["Premises"].ToString() + "&Lineno=&Style=','mywind1ow','width=960,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no')";
                    str += "<td style='text-align:right'> <a herf='javascript:void(0);' onclick=" + URL + " > <u>" + CommonModule.ConvertNumberToString(dt.Rows[i]["PACKING_AvgCost"].ToString(), 0) + "</u> <a> </td> ";
                }
            }

            if (dt.Rows[i]["PACKING_Qty"].ToString() != "N/A" && dt.Rows[i]["PACKING_Qty"].ToString() != "" && dt.Rows[i]["PACKING_Qty"].ToString() != "-")
                TotPACKINGQty += float.Parse(dt.Rows[i]["PACKING_Qty"].ToString());
            if (dt.Rows[i]["PACKING_Cost"].ToString() != "N/A" && dt.Rows[i]["PACKING_Cost"].ToString() != "" && dt.Rows[i]["PACKING_Cost"].ToString() != "-")
                TotPACKINGCost += float.Parse(dt.Rows[i]["PACKING_Cost"].ToString());
            if (dt.Rows[i]["PACKING_AvgCost"].ToString() != "N/A" && dt.Rows[i]["PACKING_AvgCost"].ToString() != "" && dt.Rows[i]["PACKING_AvgCost"].ToString() != "-")
                TotPACKINGAvg += float.Parse(dt.Rows[i]["PACKING_AvgCost"].ToString());

            if (Department == "All")
                str += "<td style='text-align:right'>" + dt.Rows[i]["Total_Qty"].ToString() + "</td> ";

            if (dt.Rows[i]["Total_Qty"].ToString() != "N/A" && dt.Rows[i]["Total_Qty"].ToString() != "" && dt.Rows[i]["Total_Qty"].ToString() != "-")
                GrandTotal += float.Parse(dt.Rows[i]["Total_Qty"].ToString());

            str += "</tr> ";
        }


        str += "<tr style='background-color: #c0c0c0'>";
        if (ReportType == "1")
            str += "<td class=' ' style='border:1px solid black; padding-right: 2px;font-weight: bold;'  >   </td> ";
        str += "<td class=' ' style='border:1px solid black;font-weight: bold;text-align:left' > Total(s) </td> ";
        if (Department == "All" || Department == "Cutting")
        {
            str += "<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' > " + TotcutQty.ToString("###########.##") + " </td> ";
            str += "<td class='  textmode' style='border:1px solid black;font-weight: bold;text-align:right' > " + TotcutCost.ToString("###########") + "  </td> ";
            str += "<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' > " + GBmethod.ConvertToFloat((TotcutCost / TotcutQty).ToString(), 0) + " </td> ";
        }
        if (Department == "All" || Department == "Sewing")
        {
            str += "<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' > " + TotSewingQty.ToString("###########.##") + " </td> ";
            str += "<td class='  textmode' style='border:1px solid black;font-weight: bold;text-align:right' > " + TotSewingCost.ToString("###########") + " </td> ";
            str += "<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' > " + GBmethod.ConvertToFloat((TotSewingCost / TotSewingQty).ToString(), 0) + " </td> ";
        }
        if (Department == "All" || Department == "Embroidery")
        {
            str += "<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' > " + TotEMBROIDERYQty.ToString("###########.##") + " </td> ";
            str += "<td class='  textmode' style='border:1px solid black;font-weight: bold;text-align:right' > " + TotEMBROIDERYCost.ToString("###########") + "  </td> ";
            str += "<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' > " + GBmethod.ConvertToFloat((TotEMBROIDERYCost / TotEMBROIDERYQty).ToString(), 0) + "  </td> ";
        }
        if (Department == "All" || Department == "Finishing")
        {
            str += "<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' > " + TotFINISHINGQty.ToString("###########.##") + "  </td> ";
            str += "<td class='  textmode' style='border:1px solid black;font-weight: bold;text-align:right' > " + TotFINISHINGCost.ToString("###########") + " </td> ";
            str += "<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' > " + GBmethod.ConvertToFloat((TotFINISHINGCost_New / TotFINISHINGQty).ToString(), 0) + " </td> ";
        }
        if (Department == "All" || Department == "Washing")
        {
            str += "<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' > " + TotWASHINGQty.ToString("###########.##") + "  </td> ";
            str += "<td class='  textmode' style='border:1px solid black;font-weight: bold;text-align:right' >  " + TotWASHINGCost.ToString("###########") + "  </td> ";
            str += "<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' >  " + GBmethod.ConvertToFloat((TotWASHINGCost / TotWASHINGQty).ToString(),0) + "  </td> ";
        }
        if (Department == "All" || Department == "Packing")
        {
            str += "<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' > " + TotPACKINGQty.ToString("###########.##") + "  </td> ";
            str += "<td class='  textmode' style='border:1px solid black;font-weight: bold;text-align:right' > " + TotPACKINGCost.ToString("###########") + "  </td> ";
            str += "<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' > " + GBmethod.ConvertToFloat((TotPACKINGCost / TotPACKINGQty).ToString(), 0) + " </td> ";
        }
        if (Department == "All")
            str += "<td class='  textmode' style='border:1px solid black;font-weight: bold;text-align:right' >" + GrandTotal.ToString("###########.##") + "</td> ";
        str += "</tr> ";

        if (ds.Tables.Count == 3)
        {
            if (ds.Tables[2].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[2].Rows)
                {
                    if (row["Group"].ToString() == "0")
                        break;
                    str += "<tr style='background-color: #c0c0c0'> ";
                    if (ReportType == "1")
                        str += "<td class=' ' style='border:1px solid black; padding-right: 2px;font-weight: bold;'  >   </td> ";
                    str += "<td class=' ' style='border:1px solid black;font-weight: bold;text-align:left' > " + row["Premises"] + " </td> ";
                    str += "<td style='border:1px solid black;font-weight: bold;text-align:right'> " + row["CUTTING_Qty"].ToString() + "  </td> ";
                    str += "<td style='border:1px solid black;font-weight: bold;text-align:right'> " + ConvertFloat(row["CUTTING_Cost"].ToString()) + "  </td> ";
                    str += "<td style='border:1px solid black;font-weight: bold;text-align:right'> " + GBmethod.ConvertToFloat(row["CUTTING_AvgCost"].ToString(), 0) + " </td> ";


                    str += "<td style='border:1px solid black;font-weight: bold;text-align:right'> " + row["SEWING_Qty"].ToString() + "  </td> ";
                    str += "<td style='border:1px solid black;font-weight: bold;text-align:right'> " + ConvertFloat(row["SEWING_Cost"].ToString()) + "  </td> ";
                    str += "<td style='border:1px solid black;font-weight: bold;text-align:right'> " + GBmethod.ConvertToFloat(row["SEWING_AvgCost"].ToString(), 0) + " </td> ";


                    str += "<td style='border:1px solid black;font-weight: bold;text-align:right'> " + row["EMBROIDERY_Qty"].ToString() + " </td> ";
                    str += "<td style='border:1px solid black;font-weight: bold;text-align:right'>  " + ConvertFloat(row["EMBROIDERY_Cost"].ToString()) + " </td> ";
                    str += "<td style='border:1px solid black;font-weight: bold;text-align:right'>  " + GBmethod.ConvertToFloat(row["EMBROIDERY_AvgCost"].ToString(), 0) + " </td> ";

                    str += "<td style='border:1px solid black;font-weight: bold;text-align:right'> " + row["FINISHING_Qty"].ToString() + " </td> ";
                    str += "<td style='border:1px solid black;font-weight: bold;text-align:right'>  " + ConvertFloat(row["FINISHING_Cost"].ToString()) + " </td> ";
                    str += "<td style='border:1px solid black;font-weight: bold;text-align:right'>" + GBmethod.ConvertToFloat(row["FINISHING_AvgCost"].ToString(), 0) + " </td> ";

                    str += "<td style='border:1px solid black;font-weight: bold;text-align:right'> " + row["WASHING_Qty"].ToString() + "  </td> ";
                    str += "<td style='border:1px solid black;font-weight: bold;text-align:right'> " + ConvertFloat(row["WASHING_Cost"].ToString()) + "  </td> ";
                    str += "<td style='border:1px solid black;font-weight: bold;text-align:right'> " + GBmethod.ConvertToFloat(row["WASHING_AvgCost"].ToString(), 0) + "  </td> ";

                    str += "<td style='border:1px solid black;font-weight: bold;text-align:right'> " + row["PACKING_Qty"].ToString() + "  </td> ";
                    str += "<td style='border:1px solid black;font-weight: bold;text-align:right'> " + ConvertFloat(row["PACKING_Cost"].ToString()) + "  </td> ";
                    str += "<td style='border:1px solid black;font-weight: bold;text-align:right'>" + GBmethod.ConvertToFloat(row["PACKING_AvgCost"].ToString(), 0) + " </td> ";
                    str += "<td style='border:1px solid black;font-weight: bold;text-align:right'>" + row["Total_Qty"].ToString() + "</td> ";

                    str += "</tr> ";
                }
            }
        }

        //str += "<tr>";
        //if (Department == "All" || Department == "Finishing")
        //    str += "<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' colspan='" + colspan + "'  > " + dt.Rows[0]["OtherCostNarration"].ToString() + " And in Finishing include Fixed cost" + " </td> ";
        //else
        //    str += "<td class=' ' style='border:1px solid black;font-weight: bold;text-align:right' colspan='" + colspan + "'  > " + dt.Rows[0]["OtherCostNarration"].ToString() + " </td> ";
        //str += "</tr>";



        str += "<tbody></Table> ";
        Literal1.Text = str;

        if (Type == 1)
        {
            HttpContext.Current.Response.Buffer = true;
            HttpContext.Current.Response.ContentType = "application/ms-excel";
            HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
            HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=ManPowerCosting.xls");
            HttpContext.Current.Response.Charset = "utf-8";
            HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

            HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
            HttpContext.Current.Response.Write(str);
            HttpContext.Current.Response.Write("</font>");
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.End();
        }
    }

    protected void RadGrid1_PreRender(object sender, EventArgs e)
    {
        AddFooterRow(sender as RadGrid);
    }
    int lastFooterPos = 1;
    private void AddFooterRow(RadGrid grid)
    {
        if (grid != null)
        {
            GridItem[] footerItems = grid.MasterTableView.GetItems(GridItemType.Footer);

            if (footerItems.Count() == 1)
            {
                GridTFoot foot = footerItems[0].Parent.Controls[0].Parent as GridTFoot;

                for (int i = 0; i < foot.Controls.Count; i++)
                {
                    GridFooterItem item = foot.Controls[i] as GridFooterItem;

                    if (item != null)
                    {
                        lastFooterPos = i;
                        break;
                    }
                }

                GridFooterItem existingFooter = foot.Controls[lastFooterPos] as GridFooterItem;
                GridFooterItem newFooterItem = new GridFooterItem(grid.MasterTableView, 0, 0);

                //foreach (TableCell fc in existingFooter.Cells)
                //{
                //    TableCell newFooterCell = new TableCell();
                //    newFooterCell.Text = "allo";
                //    newFooterItem.Cells.Add(newFooterCell);
                //}

                DataSet ds = (DataSet)ViewState["AllData"];
                if (ds.Tables.Count == 3)
                {
                    foreach (DataRow row in ds.Tables[2].Rows)
                    {
                        TableCell newFooterCell = new TableCell();
                        newFooterCell.Text = " ";
                        newFooterItem.Cells.Add(newFooterCell);

                        newFooterCell = new TableCell();
                        newFooterCell.Text = row["Premises"].ToString();
                        newFooterItem.Cells.Add(newFooterCell);

                        newFooterCell = new TableCell();
                        newFooterCell.Text = "<div style='width: 35px; float: left; padding-right: 5px; text-align: right;'>" + row["CUTTING_Qty"].ToString()
                            + "</div> <div style='width: 35px; float: left; padding-left: 10px; text-align: right'>" + row["CUTTING_Cost"].ToString()
                            + " </div> <div style='width: 35px; float: right; padding-right: 5px; text-align: right'>" + row["CUTTING_AvgCost"].ToString() + "</div>";
                        newFooterItem.Cells.Add(newFooterCell);

                        newFooterCell = new TableCell();
                        newFooterCell.Text = "<div style='width: 35px; float: left; padding-right: 5px; text-align: right;'>" + row["SEWING_Qty"].ToString()
                          + "</div> <div style='width: 35px; float: left; padding-left: 10px; text-align: right'>" + row["SEWING_Cost"].ToString()
                          + " </div> <div style='width: 35px; float: right; padding-right: 5px; text-align: right'>" + row["SEWING_AvgCost"].ToString() + "</div>";
                        newFooterItem.Cells.Add(newFooterCell);

                        newFooterCell = new TableCell();
                        newFooterCell.Text = "<div style='width: 35px; float: left; padding-right: 5px; text-align: right;'>" + row["EMBROIDERY_Qty"].ToString()
                            + "</div> <div style='width: 35px; float: left; padding-left: 10px; text-align: right'>" + row["EMBROIDERY_Cost"].ToString()
                            + " </div> <div style='width: 35px; float: right; padding-right: 5px; text-align: right'>" + row["EMBROIDERY_AvgCost"].ToString() + "</div>";
                        newFooterItem.Cells.Add(newFooterCell);

                        newFooterCell = new TableCell();
                        newFooterCell.Text = "<div style='width: 35px; float: left; padding-right: 5px; text-align: right;'>" + row["FINISHING_Qty"].ToString()
                           + "</div> <div style='width: 35px; float: left; padding-left: 10px; text-align: right'>" + row["FINISHING_Cost"].ToString()
                           + " </div> <div style='width: 35px; float: right; padding-right: 5px; text-align: right'>" + row["FINISHING_AvgCost"].ToString() + "</div>";
                        newFooterItem.Cells.Add(newFooterCell);

                        newFooterCell = new TableCell();
                        newFooterCell.Text = "<div style='width: 35px; float: left; padding-right: 5px; text-align: right;'>" + row["WASHING_Qty"].ToString()
                          + "</div> <div style='width: 35px; float: left; padding-left: 10px; text-align: right'>" + row["WASHING_Cost"].ToString()
                          + " </div> <div style='width: 35px; float: right; padding-right: 5px; text-align: right'>" + row["WASHING_AvgCost"].ToString() + "</div>";
                        newFooterItem.Cells.Add(newFooterCell);

                        newFooterCell = new TableCell();
                        newFooterCell.Text = "<div style='width: 35px; float: left; padding-right: 5px; text-align: right;'>" + row["PACKING_Qty"].ToString()
                          + "</div> <div style='width: 35px; float: left; padding-left: 10px; text-align: right'>" + row["PACKING_Cost"].ToString()
                          + " </div> <div style='width: 35px; float: right; padding-right: 5px; text-align: right'>" + row["PACKING_AvgCost"].ToString() + "</div>";
                        newFooterItem.Cells.Add(newFooterCell);

                        newFooterCell = new TableCell();
                        newFooterCell.Text = row["Total_Qty"].ToString();
                        newFooterItem.Cells.Add(newFooterCell);

                    }
                }


                foot.Controls.AddAt(lastFooterPos + 1, newFooterItem);
            }
        }
    }

}