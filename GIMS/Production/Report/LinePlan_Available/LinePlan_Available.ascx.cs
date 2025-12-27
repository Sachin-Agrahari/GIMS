using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Controls_LinePlan_Available : System.Web.UI.UserControl
{
    int id = 0;
    int Style = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            ViewState["Size"] = "11";
        }
    }

    static string SetToolTip(string PlanDate, string Compcode, string LineNo)
    {
        string str = "  <div class='tooltiptext'> <b style='font-size:14px;' > ";// +row["V_name"].ToString();
        //str += "  </b><br/> " + row["MV_ADDRESS"].ToString();
        //str += " <br/> <br/>  <table> ";
        //str += "    <tr><td style='font-weight: bold;' >Contact Person :-</td><td>" + row["MV_PERSON"].ToString() + "</td></tr> ";
        //str += "    <tr><td style='font-weight: bold;' >PH No. :-</td><td>" + row["MV_PHONE"].ToString() + "</td></tr> ";
        //str += "    <tr><td style='font-weight: bold;' >Email :-</td><td>" + row["MV_EMAIL"].ToString() + "</td></tr> ";
        //str += "    <tr><td style='font-weight: bold;' >Tin No. :-</td><td>" + row["MV_TIN_NO"].ToString() + "</td></tr> ";
        //str += "    <tr><td style='font-weight: bold;' >GSTIN :-</td><td>" + row["MV_GST_NO"].ToString() + "</td></tr> ";
        //str += "    <tr><td style='font-weight: bold;' >Pan No. :-</td><td>" + row["MV_IT"].ToString() + "</td></tr> ";
        //str += "    <tr><td style='font-weight: bold;' >TAN No. :-</td><td>" + row["mv_TAN"].ToString() + "</td></tr> ";
        //str += "  </table></div> ";
        return str;
    }

    public void FillData_New(string CompCode, string FDate, string TDate)
    {
        string strSelect = "";
        strSelect = " [Sp_AvailablePlan] '" + FDate + "','" + TDate + "','" + CompCode + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSelect).Tables[0];

        StringBuilder strReport = new StringBuilder();
        if (dt.Rows.Count > 0)
        {
            strReport.Append("<table border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;width: 100%;'  class='fancyTable' id='myTable05' >");
            strReport.Append("<thead> ");
            strReport.Append("<tr> ");
            string stylecss = "";
            foreach (DataColumn Col in dt.Columns)
            {
                if (Col.ColumnName == "PlanDate")
                    stylecss = "text-align:left;max-width: 70px;";
                else
                    stylecss = "text-align:right;";

                strReport.Append("<th class='GridHeader_Vista' style='border:1px solid black;font: bold 13px Arial, Helvetica, sans-serif;" + stylecss + " border-collapse: collapse; background-color:#7FFFD4;'> ");

                if (Col.ColumnName == "PlanDate")
                    strReport.Append("Availability of lines in % ");
                else
                    strReport.Append(Col.ColumnName.Split('*')[0]);
                strReport.Append("</th>");
            }
            strReport.Append("</tr> ");
            strReport.Append("</thead> ");

            strReport.Append("<tbody> ");
            foreach (DataRow Row in dt.Rows)
            {
                strReport.Append("<tr> ");
                var PlanDate = "";
                foreach (DataColumn Col in dt.Columns)
                {
                    if (Col.ColumnName == "PlanDate")
                        stylecss = "text-align:left;";
                    else
                        stylecss = "text-align:right;";

                    strReport.Append("<td style='" + stylecss + "'>");
                    if (Col.ColumnName == "PlanDate")
                    {
                        strReport.Append(Row[Col].ToString());
                        PlanDate = Row[Col].ToString();
                    }
                    else
                    {
                        strReport.Append("<a href='javascript:void(0);'  onclick='javascript:window.open(\"/Production/Report/LinePlan_Available/Default.aspx?ChangeMasterPage=true&FromDate=" + FDate + "&ToDate=" + TDate + "&Compcode=" + Col.ColumnName.Split('*')[1] + "\",\"_Self\")' >" + Row[Col].ToString() + "</a>");
                    }
                    strReport.Append("</td>");
                }
                strReport.Append("</tr> ");
            }
            strReport.Append("</tbody> ");
            strReport.Append("</table>");
            Literal1.Text = strReport.ToString();
        }

    }

    public void FillData(string CompCode, string FDate, string TDate)
    {
        try
        {
            string[] str_Comp = CompCode.Split(',');
            string strSelect = "";
            ViewState["Size"] = "11";

            //if (Request.QueryString["StyleNo"] != null || Style == 1)
            //{
            //    if (Style == 1)
            //        ViewState["StyleNo"] = txtStyle.Text.Trim();
            //    else
            //        ViewState["StyleNo"] = Request.QueryString["StyleNo"].ToString();
            //    strSelect = " Sp_LinePlanAll '" + CompCode + "','" + FDate + "','" + TDate + "','" + ViewState["StyleNo"].ToString() + "'";
            //}
            //else
            //{
            //    if (str_Comp[0].ToString() == "All")
            //        strSelect = " [Sp_LineAvilable] '" + "" + "','" + FDate + "','" + TDate + "'";
            //    else
            //        strSelect = " [Sp_LineAvilable] '" + CompCode + "','" + FDate + "','" + TDate + "'";
            //}
            strSelect = " [Sp_AvailablePlan] '" + FDate + "','" + TDate + "','" + CompCode + "',2";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSelect);
            DataTable Dt_Cpoy = ds.Tables[0].Copy();
            DataTable Dt = ds.Tables[0];

            string str_CompCodeVal = "";
            if (str_Comp[0].ToString() == "All")
                str_CompCodeVal = "All";
            else
                str_CompCodeVal = CompCode;

            string str_ToolTipData = "";
            DataTable Dt_ToolTipData = new DataTable();
            //try
            //{
            //    if (Request.QueryString["StyleNo"] != null || Style == 1)
            //    {
            //        str_ToolTipData = " sp_SelectSketchData '" + "All" + "','" + FDate + "','" + TDate + "','" + ViewState["StyleNo"].ToString() + "'";
            //    }
            //    else
            //    {
            //        str_ToolTipData = " sp_SelectSketchData '" + str_CompCodeVal + "','" + FDate + "','" + TDate + "'";
            //    }
            //    Dt_ToolTipData = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str_ToolTipData).Tables[0];
            //}
            //catch
            //{
            //}

            int LineCount = (Dt.Columns.Count - 2) / 2;

            for (int k = 0; k < Dt.Rows.Count - 1; k++)
            {
                try
                {
                    if (Dt.Rows[k]["PlanDate"].ToString() == Dt.Rows[k + 1]["PlanDate"].ToString())
                    {
                        for (int y = 2; y < Dt.Columns.Count; y++)
                        {
                            if (Dt.Rows[k + 1][y].ToString() == "" && Dt.Rows[k][y].ToString() != "")
                                Dt.Rows[k + 1][y] = Dt.Rows[k][y].ToString();
                        }
                    }
                    if (Dt.Rows[k - 1]["PlanDate"].ToString() == Dt.Rows[k]["PlanDate"].ToString())
                    {
                        for (int y = 2; y < Dt.Columns.Count; y++)
                        {
                            if (Dt.Rows[k - 1][y].ToString() == "" && Dt.Rows[k][y].ToString() != "")
                                Dt.Rows[k - 1][y] = Dt.Rows[k][y].ToString();
                        }
                    }

                }
                catch { }
            }

            int Colc = Dt.Columns.Count;

            Colc = (Colc - 2) * 140;
            if (Colc > 1200)
                Colc = 1200;
            if (Dt.Rows.Count > 0)
            {

                string str = " <div class='grid_4 height400' style='width:" + Colc + "px;'> <table  border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'  class='fancyTable' id='myTable05' > ";

                str += "  <thead >  <tr style=\"line-height:25px\">";
                str += "<th class='GridHeader_Vista' style='border:1px solid black; padding-right: 5px;font: normal 13px Arial, Helvetica, sans-serif; border-collapse: collapse;width:80px;'  ><Strong><Center> Unit </Center> </Strong> </th> ";
                for (int p = 0; p < ds.Tables[1].Rows.Count; p++)
                {
                    str += "<th class='GridHeader_Vista' style='width:" + Convert.ToInt32(ds.Tables[1].Rows[p]["spanCount"]) * 163 + "px;border:1px solid black;font: normal 13px Arial, Helvetica, sans-serif; border-collapse: collapse;text-align:Center; background-color:#7FFFD4;' colspan=" + (Convert.ToInt32(ds.Tables[1].Rows[p]["spanCount"]) * 2) + "> <Strong>" + ds.Tables[1].Rows[p]["CompCode"].ToString() + " </Strong> </th> ";
                }
                str += "</tr>  ";

                str += " <tr style=\"line-height:25px\"> <th style='border:1px solid black; padding-left: 5px;width:80px;' ><center Class=\"style2_width\"> <Strong></Strong> </center>  </th> ";

                for (int j = 2; j < LineCount + 2; j++)
                {
                    int LineIndex = Dt.Columns[j].ColumnName.ToString().IndexOf("-");
                    //string str_CompCode = Dt.Columns[j].ColumnName.ToString().Substring(0, ColorIndex);
                    string str_Line = Dt.Columns[j].ColumnName.ToString().Substring(LineIndex + 1, (Dt.Columns[j].ColumnName.ToString().Length - LineIndex) - 1);
                    str += "  <th   style='border:1px solid black; padding-left: 10px;font: normal 13px Arial, Helvetica, sans-serif; border-collapse: collapse'  colspan=2 ><center Class=\"style1_width\"> <Strong>" + str_Line + "</Strong> </center> </th> ";
                }
                str += " </tr> </thead> <tbody > ";

                string[] Line = new string[LineCount];

                for (int i = 0; i < Dt.Rows.Count; i++)
                {
                    //*****************************

                    DataView dv = new DataView(Dt);//For getting Grouping row count
                    dv.RowFilter = "PlanDate='" + Dt.Rows[i]["PlanDate"].ToString() + "'";
                    int rowspan_count = 0;
                    rowspan_count = dv.Count;

                    str += " <tr style=\"line-height:25px\"> <td  style='border:1px solid black; padding-right: 5px;width:80px;background-color:White;'  >  &nbsp;&nbsp;" + Convert.ToDateTime(Dt.Rows[i]["PlanDate"]).ToString("dd-MMM-yyyy") + " </td>";



                    for (int j = 2; j < LineCount + 2; j++)
                    {
                        string str_LineName = Dt.Columns[j].ColumnName;
                        string Style_Color = Dt.Rows[i][j].ToString();


                        string Style_Split = "";
                        int ColorIndex = Dt.Rows[i][j].ToString().IndexOf(",");
                        string styleNo = String.Empty;
                        string ColorCode = String.Empty;
                        try
                        {
                            styleNo = Dt.Rows[i][j].ToString().Substring(0, ColorIndex);
                            ColorCode = Dt.Rows[i][j].ToString().Substring(ColorIndex + 1, (Dt.Rows[i][j].ToString().Length - styleNo.Length) - 1);

                            if (styleNo.Length < 10)
                                Style_Split = styleNo;
                            else
                                Style_Split = Dt.Rows[i][j].ToString().Substring(0, 10);
                        }
                        catch { }

                        if (Dt.Rows[i][j].ToString() == Line[j - 2])
                        {
                            if (Dt.Rows[i]["PlanDate"].ToString() == Dt.Rows[i - 1]["PlanDate"].ToString() && Dt.Rows[i][j].ToString() == Dt.Rows[i - 1][j].ToString())
                            {
                            }
                            else
                            {
                                string TempLine = Dt.Rows[i][j].ToString();
                                int DateCount = 0;
                                for (int Row = i; Row < (i + rowspan_count); Row++)
                                {
                                    if ((Row) > Dt.Rows.Count - 1)
                                        break;

                                    if (Dt.Rows[Row]["PlanDate"].ToString() == Dt.Rows[i]["PlanDate"].ToString())
                                    {
                                        if (TempLine != Dt.Rows[Row][j].ToString())
                                        {
                                            break;
                                        }
                                        DateCount++;
                                    }
                                }

                                //if (Convert.ToInt32(Dt.Rows[i][j + LineCount].ToString()) > 0)
                                //    DateCount

                                if (Dt.Rows.Count - 1 == i)
                                {
                                    str += "  <td  class='TtdBottom' style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' >  " + Dt.Rows[i][j + LineCount].ToString() + " </td>";
                                }
                                else
                                {
                                    if (DateCount == 1)
                                        str += "  <td  class='TtdlastColumn' style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' > <div  class='tooltip' > " + Dt.Rows[i][j + LineCount].ToString() + SetToolTip(Dt.Rows[i]["PlanDate"].ToString(), Dt.Columns[j].ColumnName.ToString().Split('-')[0], Dt.Columns[j].ColumnName.ToString().Split('-')[1]) + "  </div> </td>";
                                    else
                                        str += "  <td  rowspan='" + DateCount + "' class='TtdlastColumn' style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' > <div  class='tooltip' > " + Dt.Rows[i][j + LineCount].ToString() + SetToolTip(Dt.Rows[i]["PlanDate"].ToString(), Dt.Columns[j].ColumnName.ToString().Split('-')[0], Dt.Columns[j].ColumnName.ToString().Split('-')[1]) + "  </div> </td>";

                                    // str += "  <td  class='TtdlastColumn' style=' background-color:" + ColorCode + ";' >  " + Dt.Rows[i][j + LineCount].ToString() + " </td>";
                                }
                            }
                        }
                        else
                        {
                            Line[j - 2] = Dt.Rows[i][j].ToString();
                            string TempLine = Dt.Rows[i][j].ToString();
                            string DateLine = Dt.Rows[i][j + LineCount].ToString();
                            int colCount = 0;
                            int DateCount = 0;

                            for (int Row = i; Row < Dt.Rows.Count; Row++)
                            {

                                if (TempLine != Dt.Rows[Row][j].ToString())
                                {
                                    break;
                                }
                                colCount++;
                            }

                            for (int Row = i; Row < (i + rowspan_count); Row++)
                            {
                                if ((Row) > Dt.Rows.Count - 1)
                                    break;

                                if (Dt.Rows[Row]["PlanDate"].ToString() == Dt.Rows[i]["PlanDate"].ToString())
                                {
                                    if (TempLine != Dt.Rows[Row][j].ToString())
                                    {
                                        break;
                                    }
                                    DateCount++;
                                }

                            }
                            string Q_str = "";
                            string divID = "div" + i.ToString();
                            string imgID = "img" + i.ToString();
                            //string AncherID = "ancher" + i.ToString();
                            //string Buyer = "", Brand = "", long_description = "", Quantity = "", Shipped_Quantity = "", DDate = "",
                            //    pREMISES = "", SpecSheetID = "", MERCHANDISER = "", TotalPlanQty = "", ProdDays = "", MinPlanDate = "", MaxPlanDate = "",
                            //    SMV = "", ActualSMV = "", FOB = "";

                            try
                            {
                                //DataView dv_ToolTipData = new DataView(Dt_ToolTipData);
                                //dv_ToolTipData.RowFilter = "StyleNo='" + styleNo.Trim() + "'";


                                //if (dv_ToolTipData.Count > 0)
                                //{
                                //    Buyer = dv_ToolTipData.ToTable().Rows[0]["BuyerAlias"].ToString();
                                //    Brand = dv_ToolTipData.ToTable().Rows[0]["Brand"].ToString();
                                //    long_description = dv_ToolTipData.ToTable().Rows[0]["long_description"].ToString();
                                //    Quantity = dv_ToolTipData.ToTable().Rows[0]["Quantity"].ToString();
                                //    Shipped_Quantity = dv_ToolTipData.ToTable().Rows[0]["Shipped_Quantity"].ToString();
                                //    DDate = dv_ToolTipData.ToTable().Rows[0]["DDate"].ToString();
                                //    pREMISES = dv_ToolTipData.ToTable().Rows[0]["pREMISES"].ToString();
                                //    SpecSheetID = dv_ToolTipData.ToTable().Rows[0]["SpecSheetID"].ToString();
                                //    MERCHANDISER = dv_ToolTipData.ToTable().Rows[0]["MERCHANDISER"].ToString();
                                //    TotalPlanQty = dv_ToolTipData.ToTable().Rows[0]["TotalPlanQty"].ToString();
                                //    ProdDays = dv_ToolTipData.ToTable().Rows[0]["ProdDays"].ToString();
                                //    MinPlanDate = dv_ToolTipData.ToTable().Rows[0]["MinPlanDate"].ToString();
                                //    MaxPlanDate = dv_ToolTipData.ToTable().Rows[0]["MaxPlanDate"].ToString();
                                //    SMV = dv_ToolTipData.ToTable().Rows[0]["SMV"].ToString();
                                //    ActualSMV = dv_ToolTipData.ToTable().Rows[0]["SMV"].ToString();
                                //    FOB = dv_ToolTipData.ToTable().Rows[0]["FOB"].ToString();
                                //}
                            }
                            catch
                            {
                            }
                            int CurrentQty = 0;
                            try
                            {
                                string str_QtyLine = "Q" + str_LineName;
                                CurrentQty = Convert.ToInt32(Dt_Cpoy.Compute("sum([" + str_QtyLine + "])", "[" + str_LineName + "]='" + Style_Color + "'"));
                            }
                            catch
                            {
                            }
                            string parent = this.Parent.ID;

                            Q_str = "";
                            //if (Request.QueryString["StyleNo"] != null)
                            //    Q_str = "javascript:window.open('LinePlan_SketchPopup.aspx?width=450&CurrentQty=" + CurrentQty.ToString() + "&Buyer=" + Buyer + "&Brand=" + Brand + "&styleNo=" + styleNo + "&long_description=" + long_description + "&Quantity=" + Quantity + "&Shipped_Quantity=" + Shipped_Quantity + "&DDate=" + DDate + "&pREMISES=" + pREMISES + "&SpecSheetID=" + SpecSheetID + "&MERCHANDISER=" + MERCHANDISER + "&TotalPlanQty=" + TotalPlanQty + "&Parent=" + this.Parent.ID + "&ProdDays=" + ProdDays + "&MinPlanDate=" + MinPlanDate + "&MaxPlanDate=" + MaxPlanDate + "&SMV=" + @SMV + "&ActualSMV=" + ActualSMV + "&FOB=" + @FOB + "&CompCode=" + CompCode + "','mywindow','width=500,height=400,scrollbars=1')";
                            //else
                            //    Q_str = "javascript:window.open('Popup/LinePlan_SketchPopup.aspx?width=450&CurrentQty=" + CurrentQty.ToString() + "&Buyer=" + Buyer + "&Brand=" + Brand + "&styleNo=" + styleNo + "&long_description=" + long_description + "&Quantity=" + Quantity + "&Shipped_Quantity=" + Shipped_Quantity + "&DDate=" + DDate + "&pREMISES=" + pREMISES + "&SpecSheetID=" + SpecSheetID + "&MERCHANDISER=" + MERCHANDISER + "&TotalPlanQty=" + TotalPlanQty + "&Parent=" + this.Parent.ID + "&ProdDays=" + ProdDays + "&MinPlanDate=" + MinPlanDate + "&MaxPlanDate=" + MaxPlanDate + "&SMV=" + @SMV + "&ActualSMV=" + ActualSMV + "&FOB=" + @FOB + "&CompCode=" + CompCode + "','mywindow','width=500,height=400,scrollbars=1')";


                            if (colCount == 1)
                            {
                                id = id + 1;
                                str += " <td   class='Ttd' style='background-color:" + ColorCode + ";' > <Span class='SpanCSS'> ";
                                str += " <a href=\"#\" onClick=\"" + Q_str + "\"     ><span style=\"color:Black;padding-left:5px\">  " + Style_Split + "</span></a> </Span></td>";
                            }
                            else
                            {
                                id = id + 1;
                                str += " <td rowspan='" + colCount + "'  class='Ttd' style='background-color:" + ColorCode + ";' >  <Span class='SpanCSS'>";
                                str += " <a href=\"#\" onClick=\"" + Q_str + "\"        ><span style=\"color:Black;padding-left:5px\"> " + Style_Split + "</span></a> </Span></td>";

                            }
                            string Class = "class='TtdTop'";
                            if (Dt.Rows.Count == i + DateCount)
                                Class = "class='TtdLast'";

                            if (DateCount == 1)
                                str += "  <td  " + Class + " style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' > <div  class='tooltip' > " + Dt.Rows[i][j + LineCount].ToString() + SetToolTip(Dt.Rows[i]["PlanDate"].ToString(), Dt.Columns[j].ColumnName.ToString().Split('-')[0], Dt.Columns[j].ColumnName.ToString().Split('-')[1]) + " </div> </td>";
                            else
                                str += "  <td  rowspan='" + DateCount + "'  " + Class + " style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' > <div  class='tooltip' > " + Dt.Rows[i][j + LineCount].ToString() + SetToolTip(Dt.Rows[i]["PlanDate"].ToString(), Dt.Columns[j].ColumnName.ToString().Split('-')[0], Dt.Columns[j].ColumnName.ToString().Split('-')[1]) + " </div> </td>";

                        }
                    }
                    str += " </tr>";
                }

                str += "</tbody> </table> </div>";
                Literal1.Text = str;

            }

        }
        catch
        {
        }
    }

    protected void ImgStyle_Click(object sender, ImageClickEventArgs e)
    {
        if (txtStyle.Text != "")
        {
            Style = 1;
            FillData_New("", "", "");
            Style = 0;
        }
    }
}