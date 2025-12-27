using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Controls_LinePlan_CTRL : System.Web.UI.UserControl
{
    int id = 0;
    int Style = 0;

    static bool actProd = false;

    public bool ActProd
    {
        get { return actProd; }
        set { actProd = value; }
        // set { if (Request.QueryString["ActProd"] != null || value == true) actProd = true; else   actProd = false; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            ViewState["Size"] = "11";

        }
    }

    string getPlanQtyPremiseswise(string compcode, string FDate, string TDate)
    {
        string str;
        if (//Request.QueryString["ActProd"] == null
            actProd == false)
        {
            if (Request.QueryString["StyleNo"] != null || txtStyle.Text.Trim() != "")
            {
                str = " Select Sum(PlanQty) PlanQty from View_Ol_FR_PlaningData VP inner Join Export_ORder Eo on EO.KEY_NUMBER = VP.Key_Number inner Join Style";
                str += " on Style.ID = Eo.Style where VP.CompCode = '" + compcode + "' and Style.StyleNO in (Select item from dbo.Split('" + ViewState["StyleNo"].ToString() + "',',')) ";
            }
            else
            {
                str = " Select Sum(PlanQty) PlanQty from View_Ol_FR_PlaningData VP inner Join Export_ORder Eo on EO.KEY_NUMBER = VP.Key_Number inner Join Style";
                str += " on Style.ID = Eo.Style where VP.CompCode = '" + compcode + "' and PlanDAte between '" + FDate + "' and '" + TDate + "' ";
            }

            //if (Request.QueryString["StyleNo"] != null || txtStyle.Text.Trim() != "")
            //{
            //    str = " Select Sum(PlanQty) PlanQty from ViewProductionPlan inner Join Export_ORder Eo on EO.KEY_NUMBER = ViewProductionPlan.Key_Number inner Join Style";
            //    str += " on Style.ID = Eo.Style where ViewProductionPlan.CompCode = '" + compcode + "' and Style.StyleNO in (Select item from dbo.Split('" + ViewState["StyleNo"].ToString() + "',',')) ";
            //}
            //else
            //{
            //    str = " Select Sum(PlanQty) PlanQty from ViewProductionPlan inner Join Export_ORder Eo on EO.KEY_NUMBER = ViewProductionPlan.Key_Number inner Join Style";
            //    str += " on Style.ID = Eo.Style where ViewProductionPlan.CompCode = '" + compcode + "' and PlanDAte between '" + FDate + "' and '" + TDate + "' ";
            //}
        }
        else
        {
            if (Request.QueryString["StyleNo"] != null || txtStyle.Text.Trim() != "")
            {
                str = " Select Sum(S1+S2+S3+S4+S5+S6+S7+S8+S9+S10+S11+S12+S13+S14+S15) PlanQty  from Production inner Join Export_ORder Eo on EO.KEY_NUMBER = Production.KeyNo inner Join Style";
                str += " on Style.ID = Eo.Style where Production.poProcessType = 5 and  Production.CompCode = '" + compcode + "' and Style.StyleNO in (Select item from dbo.Split('" + ViewState["StyleNo"].ToString() + "',',')) ";
            }
            else
            {
                str = " Select Sum(S1+S2+S3+S4+S5+S6+S7+S8+S9+S10+S11+S12+S13+S14+S15) PlanQty from Production where Production.poProcessType = 5 and CompCode = '" + compcode + "' and Ch_Ord_Dt between '" + FDate + "' and '" + TDate + "' ";
            }
        }
        DataTable ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (actProd == false && ds.Rows[0][0].ToString() == "")
        {
            if (Request.QueryString["StyleNo"] != null || txtStyle.Text.Trim() != "")
            {
                str = " Select Sum(PlanQty) PlanQty from ViewProductionPlan_FR inner Join Export_ORder Eo on EO.KEY_NUMBER = ViewProductionPlan_FR.Key_Number inner Join Style";
                str += " on Style.ID = Eo.Style where ViewProductionPlan_FR.CompCode = '" + compcode + "' and Style.StyleNO in (Select item from dbo.Split('" + ViewState["StyleNo"].ToString() + "',',')) ";
            }
            else
            {
                str = " Select Sum(PlanQty) PlanQty from ViewProductionPlan_FR inner Join Export_ORder Eo on EO.KEY_NUMBER = ViewProductionPlan_FR.Key_Number inner Join Style";
                str += " on Style.ID = Eo.Style where ViewProductionPlan_FR.CompCode = '" + compcode + "' and PlanDAte between '" + FDate + "' and '" + TDate + "' ";
            }
            ds = new DataTable();
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        }
        if (ds.Rows.Count > 0)
            return ds.Rows[0][0].ToString();
        else
            return "";
    }


    public void FillData(string CompCode, string FDate, string TDate)
    {
        try
        {
           // string HideCtr = Request.QueryString["HideCtr"].ToString();
          //  Page PlanProductionSummaryUC1 = this.Page.FindControl("PlanProductionSummaryUC1");



            HiddenField HProdData = (HiddenField)Parent.FindControl("HProdData");

            ViewState["StyleNo"] = "";
            Literal1.Text = "";
            string[] str_Comp = CompCode.Split(',');
            string strSelect = "";
            ViewState["Size"] = "11";
            if (Request.QueryString["ActProd"] != null || HProdData.Value == "1")
                actProd = true;
            else
                actProd = false;


            if (//Request.QueryString["ActProd"] == null
            actProd == false)
            {
                if (Request.QueryString["StyleNo"] != null || Style == 1 || txtStyle.Text != "")
                {
                    //if (Style == 1)
                    //    ViewState["StyleNo"] = txtStyle.Text.Trim();
                    //else
                    //    ViewState["StyleNo"] = Request.QueryString["StyleNo"].ToString();

                    if (Request.QueryString["StyleNo"] != null)
                        ViewState["StyleNo"] = Request.QueryString["StyleNo"].ToString();

                    if (txtStyle.Text != "")
                        ViewState["StyleNo"] = txtStyle.Text;

                    strSelect = " Sp_LinePlanAll '" + CompCode + "','" + FDate + "','" + TDate + "','" + ViewState["StyleNo"].ToString() + "'";
                }
                else
                {
                    if (str_Comp[0].ToString() == "All")
                        strSelect = " Sp_LinePlanAll '" + CompCode + "','" + FDate + "','" + TDate + "','','',0,";
                    else
                        strSelect = " Sp_LinePlan '" + CompCode + "','" + FDate + "','" + TDate + "'";
                }
            }
            else
            {
                if (Request.QueryString["StyleNo"] != null || txtStyle.Text != "")
                {
                    if (txtStyle.Text != "")
                        ViewState["StyleNo"] = txtStyle.Text.Trim();
                    else
                        ViewState["StyleNo"] = Request.QueryString["StyleNo"].ToString();
                    strSelect = " [Sp_ProductiionLineWise] '" + CompCode + "','" + FDate + "','" + TDate + "','" + ViewState["StyleNo"].ToString() + "'";
                }
                else
                    strSelect = " [Sp_ProductiionLineWise] '" + CompCode + "','" + FDate + "','" + TDate + "',''";
            }

            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSelect);
            // _SetStyleIndexing(ds.Tables[0]);

            DataTable Dt_Cpoy = new DataTable();
            DataTable Dt = new DataTable();
            Label lblRptHeader = (Label)Parent.FindControl("lblRptHeader");
            try
            {

                Literal1.Text = "";
                ds.Tables[0].Columns.Remove("PlanDate2");
                Dt_Cpoy = ds.Tables[0].Copy();
                Dt = ds.Tables[0];
                //           lblRptHeader.Text = "LINE PLAN IN GIMS)";

            }
            catch
            {
                if (ViewState["StyleNo"] != "" && (lblRptHeader.Text == "LINE PLAN IN GIMS" || lblRptHeader.Text == "LINE PLAN IN FR (NOT FOUND IN GIMS)"))
                {
                    ds = new DataSet();
                    strSelect = " Sp_LinePlanAllIN_FRData '" + CompCode + "','" + FDate + "','" + TDate + "','" + ViewState["StyleNo"].ToString() + "'";
                    ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSelect);

                    ds.Tables[0].Columns.Remove("PlanDate2");
                    Dt_Cpoy = ds.Tables[0].Copy();
                    Dt = ds.Tables[0];

                    lblRptHeader.Text = "LINE PLAN IN FR (NOT FOUND IN GIMS)";
                }

            }





            int LineCount = (Dt.Columns.Count - 2) / 2;

            for (int k = 0; k < Dt.Rows.Count - 1; k++)
            {
                //if (k == 7) 
                //k = 7;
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

                    if (Dt.Rows[k - 2]["PlanDate"].ToString() == Dt.Rows[k]["PlanDate"].ToString())
                    {
                        for (int y = 2; y < Dt.Columns.Count; y++)
                        {
                            if (Dt.Rows[k - 2][y].ToString() == "" && Dt.Rows[k][y].ToString() != "")
                                Dt.Rows[k - 2][y] = Dt.Rows[k][y].ToString();
                        }
                    }

                }
                catch { }

            }
            ////for (int k = 0; k < Dt.Rows.Count - 1; k++)
            ////{

            ////         DataView dv = new DataView(Dt);
            ////            dv.RowFilter = "PlanDate='" + Dt.Rows[k + 1]["PlanDate"].ToString() + "'";

            ////            if (dv.Count > 1)
            ////            {
            ////                try
            ////                {
            ////                    for (int y = 2; y < LineCount + 2; y++)
            ////                    {


            ////                        for (int z = k; z <= (k + dv.Count); z++)
            ////                        {
            ////                            if (Dt.Rows[k + dv.Count][y].ToString() == Dt.Rows[z][y].ToString())
            ////                            {
            ////                                if (Dt.Rows[k + dv.Count - 1][y].ToString() != ",#696969" && Dt.Rows[z][y].ToString() != ",#696969")
            ////                                {
            ////                                    string tempstyle = Dt.Rows[k + dv.Count - 1][y].ToString();
            ////                                    Dt.Rows[k + dv.Count - 1][y] = Dt.Rows[z][y].ToString();
            ////                                    Dt.Rows[z][y] = tempstyle;

            ////                                    string tempQty = Dt.Rows[k + dv.Count - 1][y + LineCount].ToString();
            ////                                    Dt.Rows[k + dv.Count - 1][y + LineCount] = Dt.Rows[z][y + LineCount].ToString();
            ////                                    Dt.Rows[z][y + LineCount] = tempQty;
            ////                                }
            ////                            }
            ////                        }
            ////                    }
            ////                }
            ////                catch {
            ////                }


            //try
            //{
            //    for (int y = 2; y < LineCount + 2; y++)
            //    {


            //        for (int z = k; z <= (k + dv.Count); z++)
            //        {
            //            if (Dt.Rows[k - dv.Count][y].ToString() == Dt.Rows[z][y].ToString())
            //            {
            //                if (Dt.Rows[k - dv.Count ][y].ToString() != ",#696969" && Dt.Rows[z][y].ToString() != ",#696969")
            //                {
            //                    string tempstyle = Dt.Rows[k - dv.Count ][y].ToString();
            //                    Dt.Rows[k - dv.Count ][y] = Dt.Rows[z][y].ToString();
            //                    Dt.Rows[z][y] = tempstyle;

            //                    string tempQty = Dt.Rows[k - dv.Count ][y + LineCount].ToString();
            //                    Dt.Rows[k - dv.Count ][y + LineCount] = Dt.Rows[z][y + LineCount].ToString();
            //                    Dt.Rows[z][y + LineCount] = tempQty;
            //                }
            //            }
            //        }
            //    }
            //}
            //catch { }


            ////   }

            //     try
            //     {

            //    if (Dt.Rows[k]["PlanDate"].ToString() == Dt.Rows[k - 1]["PlanDate"].ToString())
            //    {
            //        for (int y = 2; y < LineCount + 2; y++)
            //        {
            //            DataView dv = new DataView(Dt);
            //            dv.RowFilter = "PlanDate='" + Dt.Rows[k - 1]["PlanDate"].ToString() + "'";

            //            for (int z = k - 1; z >= (k - dv.Count); z--)
            //            {
            //                if (Dt.Rows[k][y].ToString() == Dt.Rows[z][y].ToString())
            //                {
            //                    string tempstyle = Dt.Rows[k - 1][y].ToString();
            //                    Dt.Rows[k - 1][y] = Dt.Rows[z][y].ToString();
            //                    Dt.Rows[z][y] = tempstyle;

            //                    string tempQty = Dt.Rows[k - 1][y + LineCount].ToString();
            //                    Dt.Rows[k - 1][y + LineCount] = Dt.Rows[z][y + LineCount].ToString();
            //                    Dt.Rows[z][y + LineCount] = tempQty;
            //                }
            //            }
            //        }
            //    }

            //    }
            //     catch { }

            ////  }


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
                    string CompName = ds.Tables[1].Rows[p]["CompCode"].ToString() + "(" + getPlanQtyPremiseswise(ds.Tables[1].Rows[p]["CompCode"].ToString(), FDate, TDate) + ")";

                    str += "<th class='GridHeader_Vista' style='width:" + Convert.ToInt32(ds.Tables[1].Rows[p]["spanCount"]) * 163 + "px;border:1px solid black;font: normal 13px Arial, Helvetica, sans-serif; border-collapse: collapse;text-align:Center; background-color:#7FFFD4;' colspan=" + (Convert.ToInt32(ds.Tables[1].Rows[p]["spanCount"]) * 2) + "> <Strong>" + CompName + " </Strong> </th> ";
                }
                str += "</tr>  ";

                str += " <tr style=\"line-height:25px\"> <th style='border:1px solid black; padding-left: 5px;width:80px;' ><center Class=\"style2_width\"> <Strong></Strong> </center>  </th> ";

                string[] AllLine = new string[LineCount];
                int NoCount = 0;
                for (int j = 2; j < LineCount + 2; j++)
                {
                    int LineIndex = Dt.Columns[j].ColumnName.ToString().IndexOf("-");
                    string str_Line = Dt.Columns[j].ColumnName.ToString().Substring(LineIndex + 1, (Dt.Columns[j].ColumnName.ToString().Length - LineIndex) - 1);
                    AllLine[NoCount] = str_Line;
                    string[] TobeDistinct = { "PlanDate", Dt.Columns[j].ColumnName.ToString(), "Q" + Dt.Columns[j].ColumnName.ToString() };
                    DataTable dtUniqRecords = new DataTable();
                    dtUniqRecords = Dt.DefaultView.ToTable(true, TobeDistinct);
                    string QtyColumn = "[Q" + Dt.Columns[j].ColumnName.ToString() + "]";
                    str_Line += " (" + dtUniqRecords.Compute("Sum(" + QtyColumn + ")", "" + QtyColumn + " IS NOT NULL ").ToString() + ")";
                    str += "  <th   style='border:1px solid black; padding-left: 10px;font: normal 13px Arial, Helvetica, sans-serif; border-collapse: collapse'  colspan=2 ><center Class=\"style1_width\"> <Strong>" + str_Line + "</Strong> </center> </th> ";
                    NoCount += 1;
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
                        string styleKey = String.Empty;
                        string ColorCode = String.Empty;
                        string key_number =String.Empty;
                        string FR_Style = String.Empty;

                        try
                        {

                            string[] StyleInfo = Dt.Rows[i][j].ToString().Split('~');
                            key_number = StyleInfo[0].ToString();
                            styleNo = StyleInfo[1].ToString();
                            FR_Style = StyleInfo[3].ToString();

                           // styleKey = Dt.Rows[i][j].ToString().Substring(0, ColorIndex);

                          //  int StyleKeyIndex = styleKey.IndexOf("~");

                           // key_number = styleKey.Substring(0, StyleKeyIndex);
                           // styleNo = styleKey.Substring(StyleKeyIndex + 1, (styleKey.Length - key_number.Length) - 1);


                            if (ViewState["StyleNo"] == null || ViewState["StyleNo"] == "")
                                 ColorCode = StyleInfo[2].ToString();
                                //ColorCode = Dt.Rows[i][j].ToString().Substring(ColorIndex + 1, (Dt.Rows[i][j].ToString().Length - styleKey.Length) - 1);
 
                            else
                            {
                                string[] str_Style = ViewState["StyleNo"].ToString().Split(',');
                                ColorCode = "";
                                for (int o = 0; o < str_Style.Count(); o++)
                                {
                                    if (str_Style[0].ToString().Trim() == styleNo.Trim())
                                        ColorCode = StyleInfo[2].ToString();
                                        //ColorCode = Dt.Rows[i][j].ToString().Substring(ColorIndex + 1, (Dt.Rows[i][j].ToString().Length - styleKey.Length) - 1);
                                }
                            }



                            if (styleNo.Length < 10)
                                Style_Split = styleNo;
                            else
                                Style_Split = styleNo.Substring(0, 10);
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
                                if (Dt.Rows.Count - 1 == i)
                                {
                                    str += "  <td  class='TtdBottom' style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' >  " + Dt.Rows[i][j + LineCount].ToString() + " </td>";
                                }
                                else
                                {
                                    if (DateCount == 1)
                                        str += "  <td  class='TtdlastColumn' style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' >  " + Dt.Rows[i][j + LineCount].ToString() + " </td>";
                                    else
                                        str += "  <td  rowspan='" + DateCount + "' class='TtdlastColumn' style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' >  " + Dt.Rows[i][j + LineCount].ToString() + " </td>";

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
                            string CompCode2 = "";
                            int CurrentQty = 0;
                            CompCode2 = Dt.Columns[j].ColumnName.Split('-')[0];//.Substring(0, 5);
                            try
                            {
                                string str_QtyLine = "Q" + str_LineName;
                                CurrentQty = Convert.ToInt32(Dt_Cpoy.Compute("sum([" + str_QtyLine + "])", "[" + str_LineName + "]='" + Style_Color + "'"));
                            }
                            catch
                            {
                            }
                            if (Request.QueryString["StyleNo"] != null)
                                Q_str = "javascript:window.open('../../Report/LinePlan/LinePlan_SketchPopup.aspx?width=450&styleNo=" + styleNo + "&CurrentQty=" + CurrentQty + "&CompCode=" + CompCode2 + "&FDate=" + FDate + "&TDate=" + TDate + "','mywindow','width=500,height=400,scrollbars=1')";
                            else
                                Q_str = "javascript:window.open('../../Report/LinePlan/LinePlan_SketchPopup.aspx?width=450&styleNo=" + styleNo + "&CurrentQty=" + CurrentQty + "&CompCode=" + CompCode2 + "&FDate=" + FDate + "&TDate=" + TDate + "','mywindow','width=500,height=400,scrollbars=1')";
                            string LineNo = AllLine[j - 2];

                            string Cum_Str = "javascript:window.open('../../../Production/Report/LinePlan/ActVsPlanedSL.aspx?Lineno=" + LineNo + "&Compcode=" + CompCode2 + "&Key_number=" + key_number + "','mywindow','width=600,height=800,left=200,scrollbars=1')";
                            if (colCount == 1)
                            {
                                id = id + 1;
                                str += " <td   class='Ttd' style='background-color:" + ColorCode + ";' > <Span class='SpanCSS'> ";
                                //str += " <a href=\"#\" onClick=\"" + Q_str + "\"     ><span style=\"color:Black;padding-left:5px\">  " + Style_Split + "</span></a> </Span></td>";

                                str += " <span style=\"color:Black;padding-left:5px\"><a href=\"javascript:void(0)\" onClick=\"" + Cum_Str + "\" title=" + FR_Style + "><span style=\"color:Black;padding-left:5px\"> " + Style_Split + "</span> </a></Span></td>";

                            }
                            else
                            {
                                id = id + 1;
                                str += " <td rowspan='" + colCount + "'  class='Ttd' style='background-color:" + ColorCode + ";' >  <Span class='SpanCSS'>";
                                //str += " <a href=\"#\" onClick=\"" + Q_str + "\"        ><span style=\"color:Black;padding-left:5px\"> " + Style_Split + "</span></a> </Span></td>";
                                str += " <span style=\"color:Black;padding-left:5px\"><a href=\"javascript:void(0)\" onClick=\"" + Cum_Str + "\" title=" + FR_Style + "><span style=\"color:Black;padding-left:5px\"> " + Style_Split + "</span> </a></Span></td>";

                                // str += " <span style=\"color:Black;padding-left:5px\">  " + Style_Split + "</span> </Span></td>";
                            }
                            string Class = "class='TtdTop'";
                            if (Dt.Rows.Count == i + DateCount)
                                Class = "class='TtdLast'";

                            if (DateCount == 1)
                                str += "  <td  " + Class + " style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' >  " + Dt.Rows[i][j + LineCount].ToString() + " </td>";
                            else
                                str += "  <td  rowspan='" + DateCount + "'  " + Class + " style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' >  " + Dt.Rows[i][j + LineCount].ToString() + " </td>";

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
            Literal1.Text = "";
        }
    }

    //protected void TextBox1_TextChanged(object sender, EventArgs e)
    //{
    //    string str = Literal1.Text;
    //    Literal1.Text = "";
    //    str = str.Replace("normal " + ViewState["Size"].ToString() + "px", "normal " + TextBox1.Text + "px");
    //    str = str.Replace("normal " + (Convert.ToInt32(ViewState["Size"].ToString()) + 2) + "px", "normal " + (Convert.ToInt32(TextBox1.Text) + 2) + "px");
    //    ViewState["Size"] = TextBox1.Text;
    //    Literal1.Text = str;
    //}

    protected void ImgStyle_Click(object sender, ImageClickEventArgs e)
    {

        if (txtStyle.Text != "")
        {
            //HiddenField HProdData = (HiddenField)Parent.FindControl("HProdData");
            //HProdData.Value = "0";
            Style = 1;
            FillData("", "", "");
            Style = 0;
        }
    }

    public void _SetStyleIndexing(DataTable dt)
    {
        DataTable dt_copy = dt.Copy();

        try
        {
            int count = dt.Rows.Count;
            for (int i = 0; i < count; i++)
            {
                if (i != 0 || i != count - 1)
                {
                    string date = dt.Rows[i]["PlanDate2"].ToString();
                    int rowsCount = dt.Select("PlanDate2=" + date + "").Count();
                    int start_rowNo = 1;
                    int end_rowNo = rowsCount - 1;
                    if (rowsCount > 1)
                    {
                        for (int k = 2; k < (dt.Columns.Count - 3) / 2; k++)
                        {
                            start_rowNo = 1;
                            end_rowNo = rowsCount - 1;
                            for (int j = i; j <= i + rowsCount; j++)
                            {
                                if (i != 0)
                                {
                                    if (j == i && dt.Rows[j][k].ToString() == dt.Rows[i - 1][k].ToString())
                                    {
                                        break;
                                    }
                                    else if (j == i + rowsCount && dt.Rows[j][k].ToString() == dt.Rows[i + rowsCount][k].ToString())
                                    {
                                        break;
                                    }
                                    else
                                    {
                                        int LastIndex = i - 1;
                                        int NextIndex = i + rowsCount;

                                        if (dt.Rows[LastIndex][k].ToString() == ",#696969")
                                        {
                                            LastIndex = i - 2;
                                        }

                                        if (dt.Rows[NextIndex][k].ToString() == ",#696969")
                                        {
                                            NextIndex = i + rowsCount + 1;
                                        }

                                        if (dt.Rows[j][k].ToString() == dt.Rows[LastIndex][k].ToString())
                                        {
                                            try
                                            {
                                                if (dt_copy.Rows[j][k].ToString() != "" && dt_copy.Rows[i + start_rowNo][k].ToString() != "")
                                                {
                                                    dt.Rows[i + start_rowNo][k] = dt_copy.Rows[j][k].ToString();
                                                    dt.Rows[j][k] = dt_copy.Rows[i + start_rowNo][k].ToString();
                                                }
                                            }
                                            catch
                                            {
                                            }
                                            try
                                            {
                                                if (dt_copy.Rows[j][(dt.Columns.Count - 3) / 2 + k].ToString() != "" && dt_copy.Rows[i + start_rowNo][(dt.Columns.Count - 3) / 2 + k].ToString() != "")
                                                {
                                                    dt.Rows[i + start_rowNo][(dt.Columns.Count - 3) / 2 + k] = dt_copy.Rows[j][(dt.Columns.Count - 3) / 2 + k].ToString();
                                                    dt.Rows[j][(dt.Columns.Count - 3) / 2 + k] = dt_copy.Rows[i + start_rowNo][(dt.Columns.Count - 3) / 2 + k].ToString();
                                                }
                                            }
                                            catch
                                            {
                                            }
                                            start_rowNo = start_rowNo + 1;
                                        }
                                        else if (dt.Rows[j][k].ToString() == dt.Rows[NextIndex][k].ToString())
                                        {
                                            try
                                            {
                                                if (dt_copy.Rows[j][k].ToString() != "" && dt_copy.Rows[i + end_rowNo][k].ToString() != "")
                                                {
                                                    dt.Rows[i + end_rowNo][k] = dt_copy.Rows[j][k].ToString();
                                                    dt.Rows[j][k] = dt_copy.Rows[i + end_rowNo][k].ToString();
                                                }
                                            }
                                            catch
                                            {
                                            }
                                            try
                                            {
                                                if (dt_copy.Rows[j][(dt.Columns.Count - 3) / 2 + k].ToString() != "" && dt_copy.Rows[i + end_rowNo][(dt.Columns.Count - 3) / 2 + k].ToString() != "")
                                                {
                                                    dt.Rows[i + end_rowNo][(dt.Columns.Count - 3) / 2 + k] = dt_copy.Rows[j][(dt.Columns.Count - 3) / 2 + k].ToString();
                                                    dt.Rows[j][(dt.Columns.Count - 3) / 2 + k] = dt_copy.Rows[i + end_rowNo][(dt.Columns.Count - 3) / 2 + k].ToString();
                                                }
                                            }
                                            catch
                                            {
                                            }
                                            end_rowNo = end_rowNo - 1;
                                        }
                                    }
                                }
                            }
                        }
                    }

                    if (rowsCount > 1)
                        i = i + rowsCount - 1;
                }
            }
        }
        catch
        {
        }

    }
}
