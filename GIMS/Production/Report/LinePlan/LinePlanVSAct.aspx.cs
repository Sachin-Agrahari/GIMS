using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Report_LinePlan_LinePlanVsAvt : System.Web.UI.Page
{

    int Style = 0;

    void Page_PreInit(Object sender, EventArgs e)
    {
        if (Request.QueryString["ChangeMasterPage"] != null)
        {
            if (Request.QueryString["ChangeMasterPage"].ToString() == "true")
                this.MasterPageFile = "~/Dashboard/MasterPage_Blank.master";
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack == true)
        {

        }
    }

    #region Bind DropDown

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyDet[] BindPremises()
    {

        List<CKeyDet> details = new List<CKeyDet>();
        // GGWebService a = new GGWebService();
        DataTable dt = new DataTable();
        // dt = a.GetPremises("5");
        CommonProduction obj = new CommonProduction();
        dt = obj.BindPremises(HttpContext.Current.Session["LoginName"].ToString().Trim());

        foreach (DataRow dtrow in dt.Rows)
        {
            CKeyDet StKey = new CKeyDet();
            StKey.DataValue = dtrow["PREMISES"].ToString();
            StKey.DataID = dtrow["CompCode"].ToString();

            details.Add(StKey);
        }

        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CKeyDet[] BindLineNo(string compcode)
    {
        List<CKeyDet> details = new List<CKeyDet>();
        string str = "Select [lineNo] from [lineNo] where compcode='" + compcode + "' and Process='Sewing' order by sno";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        CKeyDet StKey = new CKeyDet();
        StKey.DataValue = "";
        StKey.DataID = "";
        details.Add(StKey);
        foreach (DataRow dtrow in dt.Rows)
        {
            StKey = new CKeyDet();
            StKey.DataValue = dtrow["lineNo"].ToString();
            StKey.DataID = dtrow["lineNo"].ToString();

            details.Add(StKey);
        }

        return details.ToArray();
    }


    public class CKeyDet
    {
        public string DataValue { get; set; }
        public string DataID { get; set; }
        public string KeyStyleID { get; set; }
    }

    #endregion
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string FillData(string CompCode, string FDate, string TDate, string Lineno, string KeyNo)
    {

        string strSelect = "";
        // KeyNo = "21-9075,21-9084";
        strSelect = " Sp_LinePlan_new '" + (CompCode.Trim().ToUpper() == "ALL" ? "" : CompCode) + "','" + FDate + "','" + TDate + "','','" + KeyNo + "','" + Lineno + "'";

        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strSelect);

        //  if (FDate == TDate)
        //     strSelect = BindReportDate(ds, FDate);
        //  else
        strSelect = BindReport(ds, FDate, TDate, Lineno, KeyNo);
        return strSelect;

    }

    static string BindReportDate(DataSet ds, string Date)
    {

        string str = " <table  border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'  class='fancyTable' id='myTable05' > ";
        str += "  <thead>  <tr style=\"line-height:25px\">";
        str += "<th style='border:1px solid black; padding-right: 5px;font: normal 13px Arial, Helvetica, sans-serif; border-collapse: collapse;width:80px;' ><Strong> Unit </Strong> </th> ";
        str += "<th style='border:1px solid black; padding-right: 5px;font: normal 13px Arial, Helvetica, sans-serif; border-collapse: collapse;width:20px;' ><Strong> Line </Strong> </th> ";
        str += "<th style='border:1px solid black; padding-right: 5px;font: normal 13px Arial, Helvetica, sans-serif; border-collapse: collapse;width:170px;' ><Strong> Style No </Strong> </th> ";
        str += "<th style='border:1px solid black; padding-right: 5px;font: normal 13px Arial, Helvetica, sans-serif; border-collapse: collapse;width:120px;' ><Strong> Key Number </Strong> </th> ";
        str += "<th style='border:1px solid black; padding-right: 5px;font: normal 13px Arial, Helvetica, sans-serif; border-collapse: collapse;width:50px;text-align:right;' ><Strong> Target </Strong> </th> ";
        str += "<th style='border:1px solid black; padding-right: 5px;font: normal 13px Arial, Helvetica, sans-serif; border-collapse: collapse;width:50px;text-align:right;' ><Strong> Actual </Strong> </th> ";
        str += "<th style='border:1px solid black; padding-right: 5px;font: normal 13px Arial, Helvetica, sans-serif; border-collapse: collapse;width:50px;text-align:right;' ><Strong> Diff </Strong> </th> ";
        str += "</tr> </thead> <tbody> ";
        str += " <tr style=\"line-height:20px\"> <td  style='border:1px solid black; padding-right: 5px;width:80px;background-color:White;' Colspan='7' > <Strong>" + Date + "</Strong> </td> </tr>";
        foreach (DataRow row in ds.Tables[3].Rows)
        {
            str += " <tr style=\"line-height:20px\">";
            if (row["SrRow"].ToString() == "1")
                str += " <td  style='border:1px solid black; padding-right: 5px;background-color:White;' rowspan='" + row["MaxRow"].ToString() + "' > " + row["N_Compcode"] + " </td>";

            str += " <td  style='border:1px solid black; padding-right: 5px;background-color:White;' > " + row["Line"] + " </td>";
            str += " <td  style='border:1px solid black; padding-right: 5px;background-color:White;' > " + row["StyleNO"] + " </td>";
            str += " <td  style='border:1px solid black; padding-right: 5px;background-color:White;' > " + row["Key_Number"] + " </td>";
            str += " <td  style='border:1px solid black; padding-right: 5px;background-color:White;text-align:right;' > " + row["PlanQty"] + " </td>";
            str += " <td  style='border:1px solid black; padding-right: 5px;background-color:White;text-align:right;' > " + row["ProdQty"] + " </td>";
            str += " <td  style='border:1px solid black; padding-right: 5px;background-color:White;text-align:right;' > " + row["Diff"] + " </td>";
            str += " </tr>";
        }
        str += " </tbody>  </table>";
        return str;
    }

    static string BindReport(DataSet ds, string FDate, string TDate, string Lineno, string KeyNo)
    {
        int id = 0;
        string str = "";
        string PlanQty = "";
        string ProdQty = "";
        string Eff = "";
        DataTable Dt_Cpoy = new DataTable();
        DataTable Dt = new DataTable();
        //Label lblRptHeader = (Label)Parent.FindControl("lblRptHeader");
        //Label lblRptHeader1 = (Label)Parent.FindControl("lblRptHeader1");
        //Label lblRptHeader2 = (Label)Parent.FindControl("lblRptHeader2");

        //   Literal1.Text = "";
        ds.Tables[0].Columns.Remove("PlanDate2");
        Dt_Cpoy = ds.Tables[0].Copy();
        Dt = ds.Tables[0];

        int LineCount = (Dt.Columns.Count - 4) / 2;


        for (int r = 1; r < ds.Tables[0].Rows.Count; r++)
        {
            if (ds.Tables[0].Rows[r]["holiday"].ToString() == "1")
            {
                for (int j = 0; j < (ds.Tables[0].Columns.Count - 4) / 2; j++)
                {
                    int col = j + 2;
                    if (!ds.Tables[0].Columns[col].ColumnName.Contains("Q"))
                    {
                        string Pre = ds.Tables[0].Rows[r - 1][col].ToString();
                        string Post = ds.Tables[0].Rows[r + 1][col].ToString();
                        if (Pre == Post)
                        {
                            ds.Tables[0].Rows[r][col] = Post;
                        }
                    }
                }
            }
        }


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
                else if (Dt.Rows[k - 1]["PlanDate"].ToString() == Dt.Rows[k]["PlanDate"].ToString())
                {
                    for (int y = 2; y < Dt.Columns.Count; y++)
                    {
                        if (Dt.Rows[k - 1][y].ToString() == "" && Dt.Rows[k][y].ToString() != "")
                            Dt.Rows[k - 1][y] = Dt.Rows[k][y].ToString();
                    }
                }
                else if (Dt.Rows[k - 2]["PlanDate"].ToString() == Dt.Rows[k]["PlanDate"].ToString())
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


        int Colc = Dt.Columns.Count;

        Colc = (Colc - 2) * 140;
        if (Colc > 1200)
            Colc = 1200;
        if (Dt.Rows.Count > 0)
        {

            str = " <div class='grid_4 height400' style='width:" + Colc + "px;'> <table  border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'  class='fancyTable' id='myTable05' > ";

            str += "  <thead >  <tr style=\"line-height:25px\">";
            str += "<th class='GridHeader_Vista' style='border:1px solid black; padding-right: 5px;font: normal 13px Arial, Helvetica, sans-serif; border-collapse: collapse;width:80px;'  ><Strong><Center> Unit </Center> </Strong> </th> ";
            for (int p = 0; p < ds.Tables[1].Rows.Count; p++)
            {
                string CompName = ds.Tables[1].Rows[p]["PREMISES"].ToString() + " ( Planned " + ds.Tables[1].Rows[p]["planQty"].ToString()
                    + " / Produced  " + ds.Tables[1].Rows[p]["prodQty"].ToString() + " )  Eff " + ds.Tables[1].Rows[p]["Eff"].ToString() + "%";  //+ " (" + getPlanQtyPremiseswise(ds.Tables[1].Rows[p]["CompCode"].ToString(), FDate, TDate, Lineno) + ")";

                str += "<th class='GridHeader_Vista' style='width:" + Convert.ToInt32(ds.Tables[1].Rows[p]["spanCount"]) * 163 + "px;border:1px solid black;font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;text-align:Center; background-color:#7FFFD4;' colspan=" + (Convert.ToInt32(ds.Tables[1].Rows[p]["spanCount"]) * 4) + "> <Strong>" + CompName + " </Strong> </th> ";
            }
            str += "</tr>  ";

            str += " <tr style=\"line-height:25px\"> <th style='border:1px solid black; padding-left: 5px;width:80px;' ><center Class=\"style2_width\"> <Strong></Strong> </center>  </th> ";
            string[] AllLine = new string[LineCount];
            int NoCount = 0;
            decimal TotPlanQty = 0;
            for (int j = 2; j < LineCount + 2; j++)
            {
                int LineIndex = Dt.Columns[j].ColumnName.ToString().IndexOf("-");
                string str_Line = Dt.Columns[j].ColumnName.ToString().Substring(LineIndex + 1, (Dt.Columns[j].ColumnName.ToString().Length - LineIndex) - 1);
                str += " <th  style='border:1px solid black; padding-left: 5px;font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse'  > <Strong>" + str_Line + "</Strong>  </th> ";
                str += " <th>Plan</th>";
                str += " <th>Actual</th>";
                str += " <th>Eff</th>";
            }
            str += " </tr> ";

            str += " <tr style=\"line-height:25px\"> ";
            str += " <th style='border:1px solid black; padding-left: 5px;width:80px;' ><center Class=\"style2_width\"> <Strong></Strong> </center>  </th> ";
            for (int j = 2; j < LineCount + 2; j++)
            {
                int LineIndex = Dt.Columns[j].ColumnName.ToString().IndexOf("-");
                string str_Line = Dt.Columns[j].ColumnName.ToString().Substring(LineIndex + 1, (Dt.Columns[j].ColumnName.ToString().Length - LineIndex) - 1);

                string Compcode = Dt.Columns[j].ColumnName.ToString().Substring(0, LineIndex);

                AllLine[NoCount] = str_Line;
                string[] TobeDistinct = { "PlanDate", Dt.Columns[j].ColumnName.ToString(), "Q" + Dt.Columns[j].ColumnName.ToString() };

                DataView dv = new DataView();
                dv = ds.Tables[2].DefaultView;
                dv.RowFilter = " Compcode='" + Compcode + "' and  Line='" + str_Line + "'";

                //DataTable dtUniqRecords = new DataTable();
                //dtUniqRecords = ds.Tables[2].DefaultView.ToTable(true, TobeDistinct);
                //string QtyColumn = "[Q" + Dt.Columns[j].ColumnName.ToString() + "]";
                //str_Line += " (" + dtUniqRecords.Compute("Sum(" + QtyColumn + ")", "" + QtyColumn + " IS NOT NULL ").ToString() + ")";
                // str_Line += " (" + dtUniqRecords.Compute("Sum(PlanQty)", "PlanQty IS NOT NULL ").ToString() + ")";

                string PerPlanProd = "0";
                if (dv.ToTable().Rows[0]["PlanQty"].ToString() != "0")
                    PerPlanProd = Math.Round(((Convert.ToDecimal(dv.ToTable().Rows[0]["ProdQty"].ToString()) / Convert.ToDecimal(dv.ToTable().Rows[0]["PlanQty"].ToString())) * 100), 0).ToString();

                str_Line = " (<span style='color: rgb(0, 12, 255);'>" + dv.ToTable().Rows[0]["PlanQty"].ToString() + "</span> / <span style='color: rgb(210, 60, 11);'>" + dv.ToTable().Rows[0]["ProdQty"].ToString() + "</span>-<span style='color: rgb(32, 29, 28);'>" + PerPlanProd + "%</span>)";
                str_Line += " Line Eff " + dv.ToTable().Rows[0]["Eff"].ToString() + "%";
                str += "  <th  style='border:1px solid black; padding-left: 5px;font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;text-align: center;'  colspan=4 > <Strong>" + str_Line + "</Strong>  </th> ";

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
                    string Style_Detail = "";
                    int ColorIndex = Dt.Rows[i][j].ToString().IndexOf(",");
                    string styleNo = String.Empty;
                    string styleKey = String.Empty;
                    string ColorCode = String.Empty;
                    string key_number = String.Empty;
                    string FR_Style = String.Empty;
                    string Description = String.Empty;

                    string OrderQty = String.Empty;
                    string ExFactory = String.Empty;
                    string ShippedQty = String.Empty;
                    string Shipdate = String.Empty;


                    try
                    {

                        string[] StyleInfo = Dt.Rows[i][j].ToString().Split('~');
                        key_number = StyleInfo[0].ToString();
                        styleNo = StyleInfo[1].ToString();
                        FR_Style = StyleInfo[3].ToString();
                        Description = StyleInfo[4].ToString();
                        // if (ViewState["StyleNo"] == null || ViewState["StyleNo"] == "")
                        ColorCode = StyleInfo[2].ToString();

                        OrderQty = StyleInfo[5].ToString();
                        ExFactory = StyleInfo[6].ToString();
                        ShippedQty = StyleInfo[7].ToString();
                        Shipdate = StyleInfo[8].ToString();
                        //else
                        //{
                        //    string[] str_Style = ViewState["StyleNo"].ToString().Split(',');
                        //    ColorCode = "";
                        //    for (int o = 0; o < str_Style.Count(); o++)
                        //    {
                        //        if (str_Style[0].ToString().Trim() == styleNo.Trim())
                        //            ColorCode = StyleInfo[2].ToString();

                        //    }
                        //}
                        //  if (styleNo.Length < 10)
                        Style_Split = styleNo;
                        //   else
                        //       Style_Split = styleNo.Substring(0, 10);
                        Style_Split = Style_Split + " " + Description;

                        Style_Detail = "<Br/><Br/> Order Qty : " + OrderQty + "<Br/> Ex-Factory : " + ExFactory;
                        if (ShippedQty != "0")
                            Style_Detail = Style_Detail + "<Br/> Shipped Qty : " + ShippedQty + "<Br/> Shipped Date : " + Shipdate;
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

                            if (Dt.Rows[i]["Holiday"].ToString() == "1")
                            {
                                DateTime dt = Convert.ToDateTime(Dt.Rows[i]["PlanDate"].ToString());
                                string DayName = dt.ToString("dddd").ToUpper();
                                if (DayName == "SUNDAY")
                                    str += "  <td  class='TtdBottom' style='background-color:#8E8B84;;text-align:center;Color:white' colspan=3 >  Sunday </td>";
                                else
                                    str += "  <td  class='TtdBottom' style='background-color:#8E8B84;text-align:center;Color:white' colspan=3 >  Holiday </td>";
                            }
                            else if (Dt.Rows.Count - 1 == i)
                            {
                                PlanQty = "";
                                ProdQty = "";
                                Eff = "";
                                string[] PlanProdQty = Dt.Rows[i][j + LineCount].ToString().Split('~');
                                PlanQty = PlanProdQty[0].ToString();
                                if (PlanProdQty.Length > 1)
                                {
                                    ProdQty = PlanProdQty[1].ToString();
                                    Eff = PlanProdQty[2].ToString();
                                }
                                str += "  <td  class='TtdBottom' style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' >  " + PlanQty + " </td>";
                                str += "  <td  class='TtdBottom' style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' >  " + ProdQty + " </td>";
                                str += "  <td  class='TtdBottom' style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' >  " + Eff + " </td>";
                            }
                            else
                            {
                                if (DateCount == 1)
                                {
                                    PlanQty = "";
                                    ProdQty = "";
                                    Eff = "";
                                    string[] PlanProdQty = Dt.Rows[i][j + LineCount].ToString().Split('~');
                                    PlanQty = PlanProdQty[0].ToString();
                                    if (PlanProdQty.Length > 1)
                                    {
                                        ProdQty = PlanProdQty[1].ToString();
                                        Eff = PlanProdQty[2].ToString();
                                    }



                                    str += "  <td  class='TtdlastColumn' style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' >  " + PlanQty + " </td>";
                                    str += "  <td  class='TtdlastColumn' style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' >  " + ProdQty + " </td>";
                                    str += "  <td  class='TtdlastColumn' style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' >  " + Eff + " </td>";
                                }
                                else
                                {
                                    PlanQty = "";
                                    ProdQty = "";
                                    Eff = "";
                                    string[] PlanProdQty = Dt.Rows[i][j + LineCount].ToString().Split('~');
                                    PlanQty = PlanProdQty[0].ToString();

                                    if (PlanProdQty.Length > 1)
                                    {
                                        ProdQty = PlanProdQty[1].ToString();
                                        Eff = PlanProdQty[2].ToString();
                                    }

                                    str += "  <td  rowspan='" + DateCount + "' class='TtdlastColumn' style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' >  " + PlanQty + " </td>";
                                    str += "  <td  rowspan='" + DateCount + "' class='TtdlastColumn' style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' >  " + ProdQty + "</td>";
                                    str += "  <td  rowspan='" + DateCount + "' class='TtdlastColumn' style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' >  " + Eff + " </td>";
                                }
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
                        CompCode2 = Dt.Columns[j].ColumnName.Substring(0, 5);
                        try
                        {
                            string str_QtyLine = "Q" + str_LineName;
                            CurrentQty = Convert.ToInt32(Dt_Cpoy.Compute("sum([" + str_QtyLine + "])", "[" + str_LineName + "]='" + Style_Color + "'"));
                        }
                        catch
                        {
                        }
                        //if (Request.QueryString["StyleNo"] != null)
                        //    Q_str = "javascript:window.open('../../Report/LinePlan/LinePlan_SketchPopup.aspx?width=450&styleNo=" + styleNo + "&CurrentQty=" + CurrentQty + "&CompCode=" + CompCode2 + "&FDate=" + FDate + "&TDate=" + TDate + "','mywindow','width=500,height=400,scrollbars=1')";
                        //else
                        //    Q_str = "javascript:window.open('../../Report/LinePlan/LinePlan_SketchPopup.aspx?width=450&styleNo=" + styleNo + "&CurrentQty=" + CurrentQty + "&CompCode=" + CompCode2 + "&FDate=" + FDate + "&TDate=" + TDate + "','mywindow','width=500,height=400,scrollbars=1')";
                        string LineNo = AllLine[j - 2];


                        string Cum_Str = "javascript:window.open('../../../Production/Report/LinePlan/ActVsPlanedSL.aspx?Lineno=" + LineNo + "&Compcode=" + CompCode2 + "&Key_number=" + key_number + "','mywindow','width=600,height=800,left=200,scrollbars=1')";
                        if (colCount == 1)
                        {
                            id = id + 1;
                            str += " <td   class='Ttd' style='background-color:" + ColorCode + ";' > <Span class='SpanCSS'> ";
                            //str += " <a href=\"#\" onClick=\"" + Q_str + "\"     ><span style=\"color:Black;padding-left:5px\">  " + Style_Split + "</span></a> </Span></td>";
                            str += " <span style=\"color:Black;padding-left:5px\"><a href=\"javascript:void(0)\" onClick=\"" + Cum_Str + "\" title=" + FR_Style + "><span style=\"color:Black;padding-left:5px\"> " + Style_Split + "</span> </a>" + Style_Detail + "</Span></td>";
                        }
                        else
                        {
                            id = id + 1;
                            str += " <td rowspan='" + colCount + "'  class='Ttd' style='background-color:" + ColorCode + ";' >  <Span class='SpanCSS'>";
                            //str += " <a href=\"#\" onClick=\"" + Q_str + "\"        ><span style=\"color:Black;padding-left:5px\"> " + Style_Split + "</span></a> </Span></td>";
                            str += " <span style=\"color:Black;padding-left:5px\"><a href=\"javascript:void(0)\" onClick=\"" + Cum_Str + "\" title=" + FR_Style + "><span style=\"color:Black;padding-left:5px\"> " + Style_Split + "</span> </a>" + Style_Detail + "</Span></td>";
                            // str += " <span style=\"color:Black;padding-left:5px\">  " + Style_Split + "</span> </Span></td>";
                        }


                        string Class = "class='TtdTop'";
                        if (Dt.Rows.Count == i + DateCount)
                            Class = "class='TtdLast'";

                        if (DateCount == 1)
                        {
                            PlanQty = "";
                            ProdQty = "";
                            Eff = "";
                            string[] PlanProdQty = Dt.Rows[i][j + LineCount].ToString().Split('~');
                            PlanQty = PlanProdQty[0].ToString();
                            if (PlanProdQty.Length > 1)
                            {
                                ProdQty = PlanProdQty[1].ToString();
                                Eff = PlanProdQty[2].ToString();
                            }

                            str += "  <td  " + Class + " style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' >  " + PlanQty + " </td>";
                            str += "  <td  " + Class + " style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' >  " + ProdQty + " </td>";
                            str += "  <td  " + Class + " style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' >  " + Eff + " </td>";
                        }
                        else
                        {
                            PlanQty = "";
                            ProdQty = "";
                            Eff = "";
                            string[] PlanProdQty = Dt.Rows[i][j + LineCount].ToString().Split('~');
                            PlanQty = PlanProdQty[0].ToString();
                            if (PlanProdQty.Length > 1)
                            {
                                ProdQty = PlanProdQty[1].ToString();
                                Eff = PlanProdQty[2].ToString();
                            }


                            str += "  <td  rowspan='" + DateCount + "'  " + Class + " style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' >  " + PlanQty + " </td>";
                            str += "  <td  rowspan='" + DateCount + "'  " + Class + " style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' >  " + ProdQty + "</td>";
                            str += "  <td  rowspan='" + DateCount + "'  " + Class + " style='background-color:" + ColorCode + ";text-align:right;padding-right:10px' >  " + Eff + "</td>";
                        }

                    }
                }
                str += " </tr>";
            }

            str += "</tbody> </table> </div>";

            //   lblRptHeader.Text = "PLANNED /";
            // lblRptHeader1.Text = "ACTUAL";
            //lblRptHeader2.Text = "PRODUCTION DETAIL";
        }
        return str;
    }


}