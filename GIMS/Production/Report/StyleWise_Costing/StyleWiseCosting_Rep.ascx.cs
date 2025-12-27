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

public partial class Production_StyleWiseCosting_Rep : System.Web.UI.UserControl
{

    string PlanDate;
    String Prems;
    String LineNo;
    String Dept;

    protected void Page_Load(object sender, EventArgs e)
    {

        if (Request.QueryString["Date"] != null && !IsPostBack)
        {
            PlanDate = Request.QueryString["Date"].ToString();
            Prems = Request.QueryString["Premises"].ToString();
            Dept = Request.QueryString["Dept"].ToString();
            if (Request.QueryString["Line"] != null)
                LineNo = Request.QueryString["Line"].ToString();
            else
                LineNo = "";
            BindGrid(PlanDate, Prems, Prems, LineNo, Dept);
        }

    }

    public void BindGrid(string Pdate, string Prmises, string N_Compcode, string LineNo, string Dept)
    {
        try
        {

            Prems = Prmises;
            PlanDate = Pdate;

            string Premises = Prmises;
            SqlParameter[] paramsToStore = new SqlParameter[3];
            paramsToStore[0] = new SqlParameter("@Date", SqlDbType.NVarChar);
            paramsToStore[0].Value = Pdate;
            paramsToStore[1] = new SqlParameter("@Premises", SqlDbType.NVarChar);
            paramsToStore[1].Size = 50;
            paramsToStore[1].Value = Premises;
            paramsToStore[2] = new SqlParameter("@Lineno", SqlDbType.NVarChar);
            paramsToStore[2].Value = LineNo;
            paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.NVarChar);
            paramsToStore[2].Value = Dept;

            DataSet ds = new DataSet();

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_StyleWise_Costing", paramsToStore);

            DataTable dt = new DataTable();
            dt = ds.Tables[0];
            ViewState["DtData"] = dt;
            DataView view = new DataView(dt);
            DataTable distinctDept = view.ToTable(true, "Department");

            Prems = N_Compcode;

            CreateHTMBODY(ds.Tables[1].Rows[0][0].ToString());
        }
        catch
        {
        }
    }

    //protected void DtLstStyleWiseCosting_ItemDataBound(object sender, DataListItemEventArgs e)
    //{
    //    if (e.Item.ItemType == ListItemType.Item)
    //    {

    //        try
    //        {
    //            Label LblDept = (Label)e.Item.FindControl("LblDept");

    //            //  DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "SP_StyleWise_Costing '" + LblDept.Text + "'").Tables[0];
    //            DataTable dt1 = ViewState["DtData"] as DataTable;
    //            // DataTable dt = dt1.Select("StyleNO"='"+ LblDept.Text +"')

    //            string _sqlWhere = "Department = '" + LblDept.Text + "'";
    //            //    string _sqlOrder = "StyleNO DESC";
    //            // DataTable dt = dt1.Select(_sqlWhere, _sqlOrder).CopyToDataTable();

    //            DataTable dt = dt1.Select(_sqlWhere).CopyToDataTable();
    //            string DTr = "", Department = "";

    //            for (int i = 0; i < dt.Rows.Count; i++)
    //            {
    //                if (Department != dt1.Rows[i]["Department"].ToString())
    //                {
    //                    DTr = "";
    //                    Department = dt1.Rows[i]["Department"].ToString();

    //                    if (i != 0)
    //                    {

    //                    }
    //                }

    //                DTr = DTr + " <tr class='GridRow_Office2007' > ";
    //                DTr = DTr + " <td style='width:10%;' align='left'  class='GridRow_Vista' >      ";
    //                DTr = DTr + " ";
    //                DTr = DTr + " </td><td style='width:9%;' align='right'  class='GridRow_Vista' > ";
    //                DTr = DTr + "  " + dt.Rows[i]["StyleNO"].ToString() + " ";
    //                DTr = DTr + "  </td><td style='width:9%;' align='right'  class='GridRow_Vista' > ";
    //                DTr = DTr + "  " + dt.Rows[i]["SMV"].ToString() + " ";
    //                DTr = DTr + "  </td><td style='width:9%;' align='right'  class='GridRow_Vista' > ";
    //                DTr = DTr + "  " + dt.Rows[i]["Qty"].ToString() + " ";
    //                DTr = DTr + "  </td><td style='width:9%;' align='right' class='GridRow_Vista' > ";
    //                DTr = DTr + "  " + dt.Rows[i]["Qty"].ToString() + " ";
    //                DTr = DTr + " </td><td style='width:9%;' align='right' class='GridRow_Vista' > ";
    //                DTr = DTr + " " + dt.Rows[i]["TodaysQty"].ToString() + " ";
    //                DTr = DTr + " </td><td style='width:9%;' align='right' class='GridRow_Vista' > ";
    //                DTr = DTr + " " + dt.Rows[i]["TodaysCost"].ToString() + " ";
    //                DTr = DTr + " </td><td style='width:9%;' align='right' class='GridRow_Vista' >  ";
    //                DTr = DTr + " " + dt.Rows[i]["TodayAvg"].ToString() + " ";
    //                DTr = DTr + " </td><td style='width:9%;' align='right' class='GridRow_Vista' > ";
    //                DTr = DTr + " " + dt.Rows[i]["TotalQTy"].ToString() + " ";
    //                DTr = DTr + " </td><td style='width:9%;' align='right' class='GridRow_Vista' > ";
    //                DTr = DTr + " " + dt.Rows[i]["TotalAmount"].ToString() + " ";
    //                DTr = DTr + " </td><td style='width:9%;' align='right' class='GridRow_Vista' > ";
    //                DTr = DTr + " " + dt.Rows[i]["TodayAvg"].ToString() + " ";
    //                DTr = DTr + " </td> </tr>  ";
    //            }

    //            Literal Literal1 = (Literal)e.Item.FindControl("Literal1");
    //            Literal1.Text = DTr;
    //        }

    //        catch { }
    //    }
    //}

    public void CreateHTMBODY(string Company)
    {

        decimal TodayQty = 0, TodayAmount = 0, TodayOthers = 0, TodayTotalAmount = 0, TotalAmount = 0, TotalOthers = 0, TodayAvg = 0, StyleQty = 0, StylAmount = 0, StylOthers = 0, StylAvg = 0;
        decimal GTodayQty = 0, GTodayAmount = 0, GTodayOthers = 0, GTodayAvg = 0, GTodayTotalAmount = 0, GTotalAmount = 0, GTotalOthers = 0, GStyleQty = 0, GStylAmount = 0, GStylOthers = 0, GStylAvg = 0;
        DataTable dt = ViewState["DtData"] as DataTable;

        #region Header
        string DTr1 = "<table style='width:800px'>";

        DTr1 = DTr1 + "<tr style='font-weight: bold; cursor: move; font-family: Calibri; font: 12px;' > ";
        DTr1 = DTr1 + "<td colspan=12 > ";
        DTr1 = DTr1 + Company.ToUpper();
        DTr1 = DTr1 + " </td> </tr> ";

        DTr1 = DTr1 + "<tr style='font-weight: bold; cursor: move; font-family: Calibri; font: 12px;' > ";
        DTr1 = DTr1 + "<td colspan=10 style='text-align:right;padding-right: 80px;'> ";
        DTr1 = DTr1 + "  Style Wise Costing Report ";
        DTr1 = DTr1 + " </td><td style='width:250px;font-weight: bold; font-family: Calibri; font: 12px;text-align:right'> ";
        DTr1 = DTr1 + " Date:" + PlanDate + " ";
        DTr1 = DTr1 + " </td> </tr> ";
        DTr1 = DTr1 + " </table> ";
        LitralHead.Text = DTr1;
        #endregion

        string narration = "";

        if (dt.Rows.Count > 0)
        {
            string fixedCost = "0";
            int HeadColspan = 4;

            fixedCost = dt.Rows[0]["FixedCost"].ToString();
            if (fixedCost != "0")
                HeadColspan = 6;

            string DTr = "", Department = "";
            DTr = "<table cellspacing='0' class='MasterTable_Vista' style='font-family:Calibri; border: 1px; border-color:darkgray; border-style: solid; width:800px'>";
            DTr = DTr + "<tr>";
            DTr = DTr + "<td style='font-weight: bold; cursor: move; font-family: Calibri; font: 12px;font-size: small;text-align:left;' colspan='4'>";
            DTr = DTr + " Premises : " + Prems + " ";
            DTr = DTr + " </td> ";
            DTr = DTr + "<td style='font-weight: bold; cursor: move; font-family: Calibri; font: 12px;font-size: small;border-left: medium solid;border-color:black;text-algin:center;' colspan='" + HeadColspan + "'>";
            DTr = DTr + " Today's Cost ";
            DTr = DTr + " </td> ";
            DTr = DTr + "<td style='font-weight: bold; cursor: move; font-family: Calibri; font: 12px;font-size: small;border-left: medium solid;border-color:black;text-algin:center;' colspan='" + HeadColspan + "'>";
            DTr = DTr + " Cumulative Cost 	 ";
            DTr = DTr + " </td> ";
            DTr = DTr + " </tr> ";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                narration = dt.Rows[i]["Narration"].ToString();


                if (Department != dt.Rows[i]["Department"].ToString())
                {
                    if (i != 0)
                    {


                        DTr = DTr + " <tr class='GridFooter_Office2007' style='color: White; background-color: #b0afaf' > ";
                        DTr = DTr + " <td colspan='4' style='width:1%;padding-right: 9px;font-size: small; text-align:left;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' > ";
                        DTr = DTr + " Total ";
                        DTr = DTr + "   ";
                        DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small; text-align:right;border-left: medium solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' > ";
                        DTr = DTr + " " + TodayQty + " ";
                        DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small;text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista'> ";
                        DTr = DTr + " " + TodayAmount + " ";
                        DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small;text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista'> ";
                        DTr = DTr + " " + TodayOthers + " ";
                        DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small;text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' >  ";
                        DTr = DTr + " " + TodayAvg + " ";
                        if (fixedCost != "0")
                        {
                            DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small;text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' >  ";
                            DTr = DTr + " ";
                            DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small;text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' >  ";
                            DTr = DTr + " " + TodayTotalAmount + " ";
                        }
                        DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small;text-align:right;border-left: medium solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista'  > ";
                        DTr = DTr + " " + StyleQty + " ";
                        DTr = DTr + " </td><td style='width:10%;padding-right: 9px;font-size: small;text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' > ";
                        DTr = DTr + " " + StylAmount + " ";
                        DTr = DTr + " </td><td style='width:10%;padding-right: 9px;font-size: small;text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' > ";
                        DTr = DTr + " " + StylOthers + " ";
                        DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small;text-align:right;border-left: thin solid;border-right: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' > ";
                        DTr = DTr + " " + StylAvg + " ";
                        if (fixedCost != "0")
                        {
                            DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small;text-align:right;border-left: thin solid;border-right: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' > ";
                            DTr = DTr + "  ";
                            DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small;text-align:right;border-left: thin solid;border-right: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' > ";
                            DTr = DTr + " " + TotalAmount + " ";
                        }
                        DTr = DTr + " </td> </tr>  ";

                        DTr = DTr + " <tr> <td colspan='10' > .</td> </tr>  ";

                        TodayQty = 0; TodayAmount = 0; TodayOthers = 0; TodayAvg = 0; StyleQty = 0; StylAmount = 0; StylAvg = 0; StylOthers = 0;
                    }



                    DTr = DTr + " <tr style='border: 1px; border-color:darkgray;background-color:gray; border-style: solid; height :5px'> ";
                    DTr = DTr + " </td><td class='GridHeader_Vista' style='font-weight: bold; cursor: move; font-family: Calibri; font: 12px;font-size: small; Text-align:left;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;' > ";
                    DTr = DTr + "  " + dt.Rows[i]["Department"].ToString() + " ";
                    DTr = DTr + " </td><td class='GridHeader_Vista' style='font-weight: bold;padding-right:10px; cursor: move; font-family: Calibri; font: 12px; font-size: small;Text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;' > ";
                    DTr = DTr + "SMV";
                    DTr = DTr + " </td><td class='GridHeader_Vista' style='font-weight: bold;padding-right:10px; cursor: move; font-family: Calibri; font: 12px; font-size: small;Text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid; '> ";
                    DTr = DTr + "BO Qty";

                    DTr = DTr + " </td><td class='GridHeader_Vista' style='font-weight: bold;padding-right:10px; cursor: move; font-family: Calibri; font: 12px; font-size: small;Text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;' > ";
                    DTr = DTr + "Target";
                    DTr = DTr + " </td><td class='GridHeader_Vista' style='font-weight: bold;padding-right:10px; cursor: move; font-family: Calibri; font: 12px; font-size: small;Text-align:right;border-left: medium solid; border-top: thin solid; border-bottom: thin solid;' > ";
                    DTr = DTr + "Qty";
                    DTr = DTr + " </td><td class='GridHeader_Vista' style='font-weight: bold;padding-right:10px; cursor: move; font-family: Calibri; font: 12px; font-size: small;Text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;'> ";
                    DTr = DTr + "Amount";
                    DTr = DTr + " </td><td class='GridHeader_Vista' style='font-weight: bold;padding-right:10px; cursor: move; font-family: Calibri; font: 12px; font-size: small;Text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;'> ";
                    DTr = DTr + "Others";
                    DTr = DTr + " </td><td class='GridHeader_Vista' style='font-weight: bold;padding-right:10px; cursor: move; font-family: Calibri; font: 12px; font-size: small;Text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;' > ";
                    DTr = DTr + "Avg.";
                    if (fixedCost != "0")
                    {
                        DTr = DTr + " </td><td class='GridHeader_Vista' style='font-weight: bold;padding-right:10px; cursor: move; font-family: Calibri; font: 12px; font-size: small; Text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;'> ";
                        DTr = DTr + "Fixed Cost";
                        DTr = DTr + " </td><td class='GridHeader_Vista' style='font-weight: bold;padding-right:10px; cursor: move; font-family: Calibri; font: 12px; font-size: small; Text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;'> ";
                        DTr = DTr + "Total Cost";
                    }
                    DTr = DTr + " </td><td class='GridHeader_Vista' style='font-weight: bold;padding-right:10px; cursor: move; font-family: Calibri; font: 12px; font-size: small; Text-align:right;border-left: medium solid; border-top: thin solid; border-bottom: thin solid;'> ";
                    DTr = DTr + "Qty";
                    DTr = DTr + " </td><td class='GridHeader_Vista' style='font-weight: bold;padding-right:10px; cursor: move; font-family: Calibri; font: 12px; font-size: small;Text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;'> ";
                    DTr = DTr + "Amount";
                    DTr = DTr + " </td><td class='GridHeader_Vista' style='font-weight: bold;padding-right:10px; cursor: move; font-family: Calibri; font: 12px; font-size: small;Text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;'> ";
                    DTr = DTr + "Others";
                    DTr = DTr + " </td><td class='GridHeader_Vista' style='font-weight: bold;padding-right:10px; cursor: move; font-family: Calibri; font: 12px; font-size: small;Text-align:right;border-left: thin solid;border-right: thin solid; border-top: thin solid; border-bottom: thin solid;'> ";
                    DTr = DTr + "Avg.";
                    if (fixedCost != "0")
                    {
                        DTr = DTr + " </td><td class='GridHeader_Vista' style='font-weight: bold;padding-right:10px; cursor: move; font-family: Calibri; font: 12px; font-size: small; Text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;'> ";
                        DTr = DTr + "Fixed Cost";
                        DTr = DTr + " </td><td class='GridHeader_Vista' style='font-weight: bold;padding-right:10px; cursor: move; font-family: Calibri; font: 12px; font-size: small; Text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;'> ";
                        DTr = DTr + "Total Cost";
                    }
                    DTr = DTr + " </td> </tr>  ";
                    Department = dt.Rows[i]["Department"].ToString();
                }

                DTr = DTr + " <tr  style=' border-color:black;border: 0px;'  > ";//background-color:#d5f3fa;
                DTr = DTr + " </td><td style='width:1%;padding-right:10px; Text-align:left; font-size: small; border-left: thin solid; border-top: thin solid; border-bottom: thin solid;  class='GridRow_Vista' > ";
                DTr = DTr + "  " + dt.Rows[i]["StyleNO"].ToString() + " ";
                DTr = DTr + "  </td><td style='width:8%;padding-right:10px; Text-align:right; font-size: small; border-left: thin solid; border-top: thin solid; border-bottom: thin solid;'  class='GridRow_Vista' > ";
                DTr = DTr + "  " + dt.Rows[i]["SMV"].ToString() + " ";
                DTr = DTr + "  </td><td style='width:8%;padding-right:10px; Text-align:right; font-size: small;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;'  class='GridRow_Vista' > ";
                DTr = DTr + "  " + dt.Rows[i]["Qty"].ToString() + " ";
                DTr = DTr + "  </td><td style='width:8%;padding-right:10px; Text-align:right; font-size: small;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;'  class='GridRow_Vista'> ";
                DTr = DTr + "  " + dt.Rows[i]["Rate"].ToString() + " ";

                DTr = DTr + " </td><td style='width:8%;padding-right:10px; Text-align:right; font-size: small;border-left: medium solid; border-top: thin solid; border-bottom: thin solid;'  class='GridRow_Vista' > ";
                DTr = DTr + " " + dt.Rows[i]["TodaysQty"].ToString() + " ";
                DTr = DTr + " </td><td style='width:8%;padding-right:10px; Text-align:right; font-size: small;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;'  class='GridRow_Vista'> ";
                DTr = DTr + " " + dt.Rows[i]["TodaysCost"].ToString() + " ";
                DTr = DTr + " </td><td style='width:8%;padding-right:10px; Text-align:right; font-size: small;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;'  class='GridRow_Vista'> ";
                DTr = DTr + " " + dt.Rows[i]["TodayOtherCost"].ToString() + " ";
                DTr = DTr + " </td><td style='width:8%;padding-right:10px; Text-align:right; font-size: small;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;'  class='GridRow_Vista' >  ";
                DTr = DTr + " " + dt.Rows[i]["TodayAvg"].ToString() + " ";
                if (fixedCost != "0")
                {
                    DTr = DTr + " </td><td style='width:8%;padding-right:10px; Text-align:right; font-size: small;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;'  class='GridRow_Vista' > ";
                    DTr = DTr + " " + dt.Rows[i]["FixedCost"].ToString() + " ";
                    DTr = DTr + " </td><td style='width:8%;padding-right:10px; Text-align:right; font-size: small;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;'  class='GridRow_Vista' > ";
                    DTr = DTr + " " + dt.Rows[i]["TodayAvgWithFixed"].ToString() + " ";
                }

                DTr = DTr + " </td><td style='width:8%;padding-right:10px; Text-align:right; font-size: small;border-left: medium solid; border-top: thin solid; border-bottom: thin solid;'  class='GridRow_Vista' > ";
                DTr = DTr + " " + dt.Rows[i]["TotalQTy"].ToString() + " ";
                DTr = DTr + " </td><td style='width:10%;padding-right:10px; Text-align:right; font-size: small;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;'  class='GridRow_Vista'> ";
                DTr = DTr + " " + dt.Rows[i]["TotalAmount"].ToString() + " ";
                DTr = DTr + " </td><td style='width:10%;padding-right:10px; Text-align:right; font-size: small;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;'  class='GridRow_Vista'> ";
                DTr = DTr + " " + dt.Rows[i]["TotalOtherCost"].ToString() + " ";
                DTr = DTr + " </td><td style='width:8%;padding-right:10px; Text-align:right; font-size: small;border-left: thin solid;border-right: thin solid; border-top: thin solid; border-bottom: thin solid;'  class='GridRow_Vista'> ";
                DTr = DTr + " " + dt.Rows[i]["TotalAvg"].ToString() + " ";
                if (fixedCost != "0")
                {
                    DTr = DTr + " </td><td style='width:8%;padding-right:10px; Text-align:right; font-size: small;border-left: thin solid;border-right: thin solid; border-top: thin solid; border-bottom: thin solid;'  class='GridRow_Vista'> ";
                    DTr = DTr + " " + dt.Rows[i]["FixedCost"].ToString() + " ";
                    DTr = DTr + " </td><td style='width:8%;padding-right:10px; Text-align:right; font-size: small;border-left: thin solid;border-right: thin solid; border-top: thin solid; border-bottom: thin solid;'  class='GridRow_Vista'> ";
                    DTr = DTr + " " + dt.Rows[i]["TotalAvgWithFixed"].ToString() + " ";
                }
                DTr = DTr + " </td> </tr>  ";


                try
                {
                    TodayTotalAmount += Convert.ToDecimal(dt.Rows[i]["TodayAvgWithFixed"]);
                    GTodayTotalAmount += Convert.ToDecimal(dt.Rows[i]["TodayAvgWithFixed"]);
                }
                catch { }
                try
                {
                    TotalAmount += Convert.ToDecimal(dt.Rows[i]["TotalAvgWithFixed"]);
                    GTotalAmount += Convert.ToDecimal(dt.Rows[i]["TotalAvgWithFixed"]);
                }
                catch { }

                try
                {
                    TotalOthers += Convert.ToDecimal(dt.Rows[i]["TotalOtherCost"]);
                    GTotalOthers += Convert.ToDecimal(dt.Rows[i]["TotalOtherCost"]);
                }
                catch { }

                try
                {
                    TodayQty += Convert.ToDecimal(dt.Rows[i]["TodaysQty"]);
                    GTodayQty += Convert.ToDecimal(dt.Rows[i]["TodaysQty"]);
                }
                catch { }

                try
                {
                    TodayAmount += Convert.ToDecimal(dt.Rows[i]["TodaysCost"]);
                    GTodayAmount += Convert.ToDecimal(dt.Rows[i]["TodaysCost"]);
                }
                catch { }

                try
                {
                    TodayOthers += Convert.ToDecimal(dt.Rows[i]["TodayOtherCost"]);
                    GTodayOthers += Convert.ToDecimal(dt.Rows[i]["TodayOtherCost"]);
                }
                catch { }

                try
                {
                    TodayAvg = Math.Round((TodayAmount+ TodayOthers) / TodayQty, 2);
                    GTodayAvg = Math.Round(GTodayAmount / GTodayQty, 2);

                    //TodayAvg += Convert.ToDecimal(dt.Rows[i]["TodayAvg"]);
                    //GTodayAvg += Convert.ToDecimal(dt.Rows[i]["TodayAvg"]);
                }
                catch { }
                try
                {
                    StyleQty += Convert.ToDecimal(dt.Rows[i]["TotalQTy"]);
                    GStyleQty += Convert.ToDecimal(dt.Rows[i]["TotalQTy"]);
                }
                catch { }
                try
                {
                    StylAmount += Convert.ToDecimal(dt.Rows[i]["TotalAmount"]);
                    GStylAmount += Convert.ToDecimal(dt.Rows[i]["TotalAmount"]);
                }
                catch { }

                try
                {
                    StylOthers += Convert.ToDecimal(dt.Rows[i]["TotalOtherCost"]);
                    GStylOthers += Convert.ToDecimal(dt.Rows[i]["TotalOtherCost"]);
                }
                catch { }

                try
                {
                    StylAvg = Math.Round((StylAmount + StylOthers) / StyleQty, 2);
                    GStylAvg = Math.Round((GStylAmount + GStylOthers) / GStyleQty, 2);

                    //StylAvg += Convert.ToDecimal(dt.Rows[i]["TotalAvg"]);
                    //GStylAvg += Convert.ToDecimal(dt.Rows[i]["TotalAvg"]);
                }
                catch { }




            }
            DTr = DTr + " <tr class='GridFooter_Office2007' style='color: White; background-color: #b0afaf' > ";
            DTr = DTr + " <td colspan='4' style='width:1%;padding-right: 9px;font-size: small; text-align:left;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' > ";
            DTr = DTr + " Total ";
            DTr = DTr + "   ";
            DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small; text-align:right;border-left: medium solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' > ";
            DTr = DTr + " " + TodayQty + " ";
            DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small;text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista'> ";
            DTr = DTr + " " + TodayAmount + " ";
            DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small;text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista'> ";
            DTr = DTr + " " + TodayOthers + " ";
            DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small;text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' >  ";
            DTr = DTr + " " + TodayAvg + " ";
            if (fixedCost != "0")
            {
                DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small;text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' >  ";
                DTr = DTr + " ";
                DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small;text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' >  ";
                DTr = DTr + " " + (TodayAvg + Convert.ToDecimal(fixedCost)) + " ";
            }
            DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small;text-align:right;border-left: medium solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista'  > ";
            DTr = DTr + " " + StyleQty + " ";
            DTr = DTr + " </td><td style='width:10%;padding-right: 9px;font-size: small;text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' > ";
            DTr = DTr + " " + StylAmount + " ";
            DTr = DTr + " </td><td style='width:10%;padding-right: 9px;font-size: small;text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' > ";
            DTr = DTr + " " + StylOthers+ " ";
            DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small;text-align:right;border-left: thin solid;border-right: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' > ";
            DTr = DTr + " " + StylAvg + " ";
            if (fixedCost != "0")
            {
                DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small;text-align:right;border-left: thin solid;border-right: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' > ";
                DTr = DTr + "  ";
                DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small;text-align:right;border-left: thin solid;border-right: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' > ";
                DTr = DTr + " " + (StylAvg + Convert.ToDecimal(fixedCost)) + " ";
            }
            DTr = DTr + " </td> </tr>  ";


            DTr = DTr + " <tr class='GridFooter_Office2007' style='color: White; background-color: #808080;' > ";
            DTr = DTr + " </td><td colspan='4' style='width:1%;padding-right: 9px;font-size: small; text-align:left;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' > ";
            DTr = DTr + " Grand Total ";
            DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small; text-align:right;border-left: medium solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista'  > ";
            DTr = DTr + " " + GTodayQty + " ";
            DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small; text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' > ";
            DTr = DTr + " " + GTodayAmount + " ";
            DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small; text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' > ";
            DTr = DTr + " " + GTodayOthers + " ";
            DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small; text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' >  ";
            DTr = DTr + " ";
            if (fixedCost != "0")
            {
                DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small; text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' >  ";
                DTr = DTr + "  ";
                DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small; text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' >  ";
            }
            DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small; text-align:right;border-left: medium solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista'  > ";
            DTr = DTr + " " + GStyleQty + " ";
            DTr = DTr + " </td><td style='width:10%;padding-right: 9px;font-size: small; text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' > ";
            DTr = DTr + " " + GStylAmount + " ";
            DTr = DTr + " </td><td style='width:10%;padding-right: 9px;font-size: small; text-align:right;border-left: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black' class='GridRow_Vista' > ";
            DTr = DTr + " " + GStylOthers + " ";
            DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small; text-align:right;border-left: thin solid;border-right: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black;border-left-color:#000000' class='GridRow_Vista' > ";
            DTr = DTr + " ";
            if (fixedCost != "0")
            {
                DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small; text-align:right;border-left: thin solid;border-right: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black;border-left-color:#000000' class='GridRow_Vista' > ";
                DTr = DTr + "  ";
                DTr = DTr + " </td><td style='width:8%;padding-right: 9px;font-size: small; text-align:right;border-left: thin solid;border-right: thin solid; border-top: thin solid; border-bottom: thin solid;border-color:black;border-left-color:#000000' class='GridRow_Vista' > ";
            }
            DTr = DTr + " </td> </tr>  ";
            DTr = DTr + " </table> ";
            //DTr = DTr + "<div Style='text-algin:left;font-weight:bold;' > *" + narration + "<div>";

            DTr = DTr + "<table style='width:800px'>";
            DTr = DTr + "<tr style='font-weight: bold; cursor: move; font-family: Calibri; font: 12px;' > ";
            DTr = DTr + "<td colspan=12  style='text-align:right;' > *";
          //  DTr = DTr + narration;
            DTr = DTr + " </td>  ";
            DTr = DTr + " </table> ";

            LitralBody.Text = DTr;



        }
        else
        {
            string DTr = "<table cellspacing='0' class='MasterTable_Vista' style='font-family:Calibri; border: 1px; border-color:darkgray; border-style: solid; width:800px'>";

            DTr = DTr + "<tr> ";
            DTr = DTr + "<td > No Records Found.";

            DTr = DTr + " </td> </tr> </table> ";
            LitralBody.Text = DTr;
        }
    }

}