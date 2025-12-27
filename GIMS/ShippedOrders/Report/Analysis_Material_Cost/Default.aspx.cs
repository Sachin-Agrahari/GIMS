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

public partial class ShippedOrders_Report_MaterialAnalysis_Default2 : System.Web.UI.Page
{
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
        string CompCode = Session["CookieConnection"].ToString();
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "CommonLoad('" + CompCode + "');", true);
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string MatType, string FromDate, string ToDate, string ScheduleType, string ReportType, string Accessory
        , string Type, string Buyer, string proddept)
    {

        string str = string.Empty;
        try
        {

            //string ProStr = "OL_SP_MaterialAnalysis_Fillter '" + FromDate + "','" + ToDate + "'," + ScheduleType + ",''," + ReportType + ",'" + MatType + "','" + Accessory + "','" + Type + "','" + Buyer + "'";
            //if (ReportType == "6")
            //    ProStr = "OL_SP_ProdAnalysis_Fillter '" + FromDate + "','" + ToDate + "'," + ScheduleType + ",''," + ReportType + ",'" + MatType + "','" + Accessory + "','" + Type + "','" + Buyer + "','" + proddept + "'";

            string ProStr = "";
            if (ReportType == "6")
                ProStr = "OL_SP_ProdAnalysis_Fillter '" + FromDate + "','" + ToDate + "'," + ScheduleType + ",''," + ReportType + ",'" + MatType + "','" + Accessory + "','" + Type + "','" + Buyer + "','" + proddept + "'";
            else if (ReportType == "5")
                ProStr = "OL_SP_MaterialAnalysis_Fillter '" + FromDate + "','" + ToDate + "'," + ScheduleType + ",''," + ReportType + ",'" + MatType + "','" + Accessory + "','" + Type + "','" + Buyer + "'";
            else
                ProStr = "OL_SP_CostAnalysis_Fillter '" + FromDate + "','" + ToDate + "'," + ScheduleType + ",''," + ReportType + ",'" + MatType + "','" + Accessory + "','" + Type + "','" + Buyer + "'";

            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, ProStr);

            //str = GenerateReoport(ds, ScheduleType, proddept, ReportType, MatType);
            if (ReportType == "6")
                str = GenerateProdReoport(ds, ScheduleType, proddept);
            else if (ReportType == "5")
                str = GenerateFabAccReoport(ds, ScheduleType, ReportType);
            else
                str = GenerateReoport(ds, ScheduleType, proddept, ReportType, MatType);
        }
        catch (Exception e)
        {

        }
        return str;
    }

    static string GenerateReoport(DataSet ds, string ScheduleType, string proddept, string ReportType, string MatType)
    {

        Globle Gbl = new Globle();

        string str = string.Empty;
        string ExportString = string.Empty;
        DataTable dt = new DataTable();
        DataTable dtHeader = new DataTable();

        str = (ScheduleType == "1" ? "Monthly" : (ScheduleType == "3" ? "Quarterly" : (ScheduleType == "6" ? "Half Yearly" : "Yearly")));

        string FooterTot = string.Empty;
        decimal POQty = 0;
        decimal RecQty = 0;
        decimal Extra = 0;
        double TotOrdQty = 0;
        string ExFooterTot = string.Empty;

        string strElementFont = "align='Left' valign='top' style='font-size:15px;font-weight:normal;font-family:Calibri;border-right:solid;'";
        string strHeadFont = "align='Right' valign='top' style='font-size:16px;font-weight:bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'";

        string StrNormalElementFont = "align='right' valign='top' style='font-size:large;font-family:Calibri;'";


        dt = ds.Tables[0];
        dtHeader = ds.Tables[1];

        str += "  <table width='100%' border='1' cellspacing='0' cellpadding='3' class='G_FixedTableHeader' bordercolor='#7e7e7e' style='font: normal 14px Arial, Helvetica, sans-serif; border-collapse: collapse; border-bottom: solid; border-top:solid; border-Left:solid;border-Right:solid'> ";
        int colspan = dt.Columns.Count - (dt.Columns.Count / 2);
        str += "<thead> <tr> ";
        if (dt.Rows.Count <= 0)
        {
            str += " <th align='center' valign='Center' colspan=5>No Record Found</th> ";
            str += " </tr> ";
        }
        else
        {
            str += " <th align='Center' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
            //  str += " <th align='Center' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
            for (int head = 0; head < dtHeader.Rows.Count; head++)
            {
                int colHead = 2;// +(MatType.Split(',').Length == 4 ? 8 : MatType.Split(',').Length);
                if (MatType.Contains("Fabric"))
                    colHead++;
                if (MatType.Contains("Accessory"))
                    colHead++;
                if (MatType.Contains("Production"))
                    colHead = colHead + 5;

                str += " <th align='Center' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' colspan=" + colHead + ">" + dtHeader.Rows[head]["Item"].ToString() + "</th> ";
            }
            str += " </tr> ";

            str += " <tr> ";

            var Header = "";
            if (ReportType == "1")
                Header = "Buyer";
            else if (ReportType == "2")
                Header = "Premises";
            else if (ReportType == "3")
                Header = "Merchant";
            else if (ReportType == "4")
                Header = "PDMerchant";
            else
                Header = "Material";

            str += " <th align='left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + Header + "</th> ";
            FooterTot += " <td align='left' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + Header + "</td> ";

            //str += " <th align='left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Currency </th> ";
            //FooterTot += " <td align='left' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;'>Currency </td> ";

            double ItmValue = 0, ProdQty = 0;
            foreach (DataColumn c in dt.Columns)
            {
                //if (c.ColumnName.Contains("DayCost"))
                //{
                //    ItmValue = Convert.ToDouble(dt.Compute("sum(" + c.ColumnName + ")", ""));
                //}

                if (c.ColumnName != "HeadName" && !c.ColumnName.Contains("Keys") && !c.ColumnName.Contains("Curr"))
                {
                    str += " <th align='Right' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + c.ColumnName + "</th> ";
                    //if (!c.ColumnName.Contains("Extra"))
                    //{
                    //    TotOrdQty = Convert.ToDouble(dt.Compute("sum(" + c.ColumnName + ")", ""));
                    //}
                    //if (c.ColumnName.Contains("ProdQty"))
                    //{
                    //    ProdQty = TotOrdQty;
                    //    FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + TotOrdQty + "</td> ";
                    //    //    ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid'>" + TotOrdQty + "</td> ";
                    //    //   POQty = TotOrdQty;
                    //}

                    //else if (c.ColumnName.Contains("PerPcs"))
                    //{
                    //    FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + (ProdQty > 0 ? (ItmValue / ProdQty) : 0).ToString("########.00") + "</td> ";
                    //    //    ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid'>" + TotOrdQty + "</td> ";
                    //    //     RecQty = TotOrdQty;
                    //}
                }
                //else if (!c.ColumnName.Contains("Keys") && !c.ColumnName.Contains("ProdQty") && !c.ColumnName.Contains("DayCost"))
                //{
                //    str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Premises</th> ";
                //    FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'></td> ";
                //}

            }
            str += " </tr> </thead> <tbody> ";

            int cnt = 0;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                str += " <tr> ";
                string keyNo = "";
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    if (j == 0)
                    {
                        str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;width:250px'>" + dt.Rows[i][j] + "</td> ";
                    }
                    //else if (j == 1)
                    //{
                    //    str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i][j] + "</td> ";
                    //}
                    else
                    {

                        if (dt.Columns[j].ColumnName.Contains("Keys"))
                        {
                            keyNo = dt.Rows[i][j].ToString();
                        }

                        if (dt.Columns[j].ColumnName != "HeadName" && !dt.Columns[j].ColumnName.Contains("Keys"))
                        {
                            cnt++;
                            // ExportString += " <td " + strElementFont + ">" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ";
                            //str += " <td align='right' valign='top' style='font-family:Calibri;border-right:solid;'>" + ((dt.Rows[i][j].ToString() == "0" || dt.Rows[i][j].ToString() == "") ? "" : Convert.ToSingle(dt.Rows[i][j].ToString()).ToString("########.00")) + "</td> ";

                            str += " <td align='right' valign='top' style='font-family:Calibri;border-right:solid;'> <a  herf=\"#\"    onClick='BindDetail(\"" + keyNo + "\")' > " + ((dt.Rows[i][j].ToString() == "0" || dt.Rows[i][j].ToString() == "") ? "" : Convert.ToSingle(dt.Rows[i][j].ToString()).ToString("########.00")) + " ";

                        }
                    }
                }

                str += " </tr> ";
            }

        }
        str += "</tbody> ";
        str += "<tfooter><tr>";
        //  str += FooterTot;
        str += "</tr></tfooter>";
        str += "</table>";

        return str;
    }

    static string SetHeadAliasName(string Name, int type)
    {
        string ret = "";
        if (type == 1)
        {
            if (Name.ToUpper().Contains("CUTTING"))
            {
                ret = "Cutting ";
            }
            if (Name.ToUpper().Contains("SEWING"))
            {
                ret = "Sewing ";
            }
            if (Name.ToUpper().Contains("PACKING"))
            {
                ret = "Packing ";
            }
            if (Name.ToUpper().Contains("FINISHING"))
            {
                ret = "Finishing ";
            }
            if (Name.ToUpper().Contains("WASHING"))
            {
                ret = "Washing ";
            }
            if (Name.ToUpper().Contains("PERPCS"))
            {
                ret += "Per PCS";
            }
            if (Name.ToUpper().Contains("QTY"))
            {
                ret += "Qty";
            }
        }
        return ret;
    }

    static string GenerateProdReoport(DataSet ds, string ScheduleType, string proddept)
    {

        Globle Gbl = new Globle();

        string str = string.Empty;
        string ExportString = string.Empty;
        DataTable dt = new DataTable();
        DataTable dtHeader = new DataTable();

        str = (ScheduleType == "1" ? "Monthly" : (ScheduleType == "3" ? "Quarterly" : (ScheduleType == "6" ? "Half Yearly" : "Yearly")));

        string FooterTot = string.Empty;
        decimal POQty = 0;
        decimal RecQty = 0;
        decimal Extra = 0;
        double TotOrdQty = 0;
        string ExFooterTot = string.Empty;

        string strElementFont = "align='Left' valign='top' style='font-size:15px;font-weight:normal;font-family:Calibri;border-right:solid;'";
        string strHeadFont = "align='Right' valign='top' style='font-size:16px;font-weight:bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'";

        string StrNormalElementFont = "align='right' valign='top' style='font-size:large;font-family:Calibri;'";


        dt = ds.Tables[0];
        dtHeader = ds.Tables[1];

        str += "  <table width='100%' border='1' cellspacing='0' cellpadding='3' class='G_FixedTableHeader' bordercolor='#7e7e7e' style='font: normal 14px Arial, Helvetica, sans-serif; border-collapse: collapse; border-bottom: solid; border-top:solid; border-Left:solid;border-Right:solid'> ";
        int colspan = dt.Columns.Count - (dt.Columns.Count / 2);
        str += "<thead> <tr> ";
        if (dt.Rows.Count <= 0)
        {
            str += " <th align='center' valign='Center' colspan=5>No Record Found</th> ";
            str += " </tr> ";
        }
        else
        {

            str += " <th align='Center' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
            for (int head = 0; head < dtHeader.Rows.Count; head++)
            {
                str += " <th align='Center' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' colspan='" + (proddept.Split(',').Length - 1) * 2 + "'>" + dtHeader.Rows[head]["Item"].ToString() + "</th> ";
            }
            str += " </tr> ";

            str += " <tr> ";

            double ItmValue = 0, ProdQty = 0;
            foreach (DataColumn c in dt.Columns)
            {
                if (c.ColumnName.Contains("DayCost"))
                {
                    ItmValue = Convert.ToDouble(dt.Compute("sum(" + c.ColumnName + ")", ""));
                }

                if (c.ColumnName != "HeadName" && !c.ColumnName.Contains("DayCost"))
                {
                    str += " <th align='Right' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + SetHeadAliasName(c.ColumnName, 1) + "</th> ";
                    if (!c.ColumnName.Contains("Extra"))
                    {
                        TotOrdQty = Convert.ToDouble(dt.Compute("sum(" + c.ColumnName + ")", ""));
                    }
                    if (c.ColumnName.Contains("Qty"))
                    {
                        ProdQty = TotOrdQty;
                        FooterTot += " <td align='right' valign='top' style='font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + TotOrdQty + "</td> ";
                        //    ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid'>" + TotOrdQty + "</td> ";
                        //   POQty = TotOrdQty;
                    }

                    else if (c.ColumnName.Contains("PerPcs"))
                    {
                        FooterTot += " <td align='right' valign='top' style='font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + (ProdQty > 0 ? (ItmValue / ProdQty) : 0).ToString("########.00") + "</td> ";
                        //    ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid'>" + TotOrdQty + "</td> ";
                        //     RecQty = TotOrdQty;
                    }
                }
                else if (!c.ColumnName.Contains("Keys") && !c.ColumnName.Contains("Qty") && !c.ColumnName.Contains("DayCost"))
                {
                    str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Premises</th> ";
                    FooterTot += " <td align='right' valign='top' style='font-family:Calibri;border-right:solid;border-top:solid;width:250px'></td> ";
                }

            }
            str += " </tr> </thead> <tbody> ";

            int cnt = 0;
            string strrow = "";
            long rowTotal = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                
                strrow = "";
                rowTotal = 0;

                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    if (dt.Columns[j].ColumnName.Contains("Required") || dt.Columns[j].ColumnName.Contains("Received") || dt.Columns[j].ColumnName.Contains("Keys"))
                        continue;

                    if (j == 0)
                    {
                        strrow += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;width:250px'>" + dt.Rows[i][j] + "</td> ";
                    }
                    else
                    {
                        if (dt.Columns[j].ColumnName.Contains("PerPcs"))
                        {
                            cnt++;
                            // ExportString += " <td " + strElementFont + ">" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ";
                            strrow += " <td align='right' valign='top' style='font-family:Calibri;border-right:solid;'>" + ((dt.Rows[i][j].ToString() == "0" || dt.Rows[i][j].ToString() == "") ? "" : Convert.ToSingle(dt.Rows[i][j].ToString()).ToString("########.00")) + "</td> ";
                        }
                        else if (dt.Columns[j].ColumnName.Contains("Qty"))
                        {
                            rowTotal += Convert.ToInt64(dt.Rows[i][j].ToString() == "" ? "0" : dt.Rows[i][j].ToString());

                            // ExportString += " <td " + strElementFont + ">" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ";
                            strrow += " <td align='right' valign='top' style='font-family:Calibri;'>" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ";
                        }
                    }
                }
                if (rowTotal > 0)
                    str += " <tr> " + strrow + " </tr> "; 

            }

        }
        str += "</tbody> ";
        str += "<tfooter><tr>";
        str += FooterTot;
        str += "</tr></tfooter>";
        str += "</table>";

        return str;
    }

    static string GenerateFabAccReoport(DataSet ds, string ScheduleType, string ReportType)
    {

        Globle Gbl = new Globle();

        string str = string.Empty;
        string ExportString = string.Empty;
        DataTable dt = new DataTable();
        DataTable dtHeader = new DataTable();

        str = (ScheduleType == "1" ? "Monthly" : (ScheduleType == "3" ? "Quarterly" : (ScheduleType == "6" ? "Half Yearly" : "Yearly")));

        string FooterTot = string.Empty;
        decimal POQty = 0;
        decimal RecQty = 0;
        decimal Extra = 0;
        double TotOrdQty = 0;
        string ExFooterTot = string.Empty;

        string strElementFont = "align='Left' valign='top' style='font-size:15px;font-weight:normal;font-family:Calibri;border-right:solid;'";
        string strHeadFont = "align='Right' valign='top' style='font-size:16px;font-weight:bold;font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'";

        string StrNormalElementFont = "align='right' valign='top' style='font-size:large;font-family:Calibri;'";


        dt = ds.Tables[0];
        dtHeader = ds.Tables[1];

        str += "  <table width='100%' border='1' cellspacing='0' cellpadding='3' class='G_FixedTableHeader' bordercolor='#7e7e7e' style='font: normal 14px Arial, Helvetica, sans-serif; border-collapse: collapse; border-bottom: solid; border-top:solid; border-Left:solid;border-Right:solid'> ";
        int colspan = dt.Columns.Count - (dt.Columns.Count / 6);
        str += "<thead> <tr> ";
        if (dt.Rows.Count <= 0)
        {
            str += " <th align='center' valign='Center' colspan=5>No Record Found</th> ";
            str += " </tr> ";
        }
        else
        {

            str += " <th align='right' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
            for (int head = 0; head < dtHeader.Rows.Count; head++)
            {
                str += " <th align='Center' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' colspan=2>" + dtHeader.Rows[head]["Item"].ToString() + "</th> ";
            }
            str += " </tr> ";

            str += " <tr> ";
            double ItmValue = 0, ShipQty = 0;
            foreach (DataColumn c in dt.Columns)
            {
                if (c.ColumnName.Contains("Received"))
                {
                    ItmValue = Convert.ToDouble(dt.Compute("sum(" + c.ColumnName + ")", ""));
                }

                if (c.ColumnName != "HeadName" && !c.ColumnName.Contains("Keys") && !c.ColumnName.Contains("Received") && !c.ColumnName.Contains("Required") && !c.ColumnName.Contains("Extra"))
                {
                    str += " <th align='Right' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (c.ColumnName.Contains("ShippedQty") ? "Shipped Qty" : (c.ColumnName.Contains("PerPCS") ? "Per PCS" : "")) + "</th> ";
                    if (!c.ColumnName.Contains("Extra"))
                    {
                        TotOrdQty = Convert.ToDouble(dt.Compute("sum(" + c.ColumnName + ")", ""));
                    }

                    if (c.ColumnName.Contains("ShippedQty"))
                    {
                        ShipQty = TotOrdQty;

                        FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + TotOrdQty + "</td> ";
                        ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid'>" + TotOrdQty + "</td> ";
                        //  POQty = TotOrdQty;
                    }

                    else if (c.ColumnName.Contains("PerPCS"))
                    {
                        FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + (ItmValue / ShipQty).ToString("##########.00") + "</td> ";
                        ExFooterTot += " <td align='right' valign='top' style='font-size:14px;font-weight:bold;font-family:Calibri;border-right:solid;border-top:solid'>" + TotOrdQty + "</td> ";
                        // RecQty = TotOrdQty;
                    }
                }
                else if (!c.ColumnName.Contains("Keys") && !c.ColumnName.Contains("Received") && !c.ColumnName.Contains("Required") && !c.ColumnName.Contains("Extra"))
                {
                    str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (ReportType == "1" ? "Buyer" : ReportType == "2" ? "Premises" : "Merchant") + "</th> ";
                    FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'></td> ";
                }
            }

            str += " </tr> </thead> <tbody> ";

            int cnt = 0;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                str += " <tr> ";
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    if (dt.Columns[j].ColumnName.Contains("Required") || dt.Columns[j].ColumnName.Contains("Received") || dt.Columns[j].ColumnName.Contains("Keys"))
                        continue;

                    if (j == 0)
                    {
                        str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;width:250px'>" + dt.Rows[i][j] + "</td> ";
                    }
                    else
                    {
                        if (dt.Columns[j].ColumnName.Contains("Extra"))
                        {

                            cnt++;
                        }
                        else if (dt.Columns[j].ColumnName.Contains("PerPCS"))
                        {
                            // ExportString += " <td " + strElementFont + ">" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ";
                            str += " <td align='right' valign='top' style='font-family:Calibri;border-right:solid;'>" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ";
                        }
                        else
                        {
                            // ExportString += " <td " + strElementFont + ">" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ";
                            str += " <td align='right' valign='top' style='font-family:Calibri;'>" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ";
                        }



                    }
                }

                str += " </tr> ";
            }

        }

        str += "</tbody> ";
        str += "<tfooter><tr>";
        str += FooterTot;
        str += "</tr></tfooter>";
        str += "</table>";
        return str;
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindDetail(string KeyNo)
    {

        string str = string.Empty;
        try
        {
            string ProStr = "";
            ProStr = "OL_SP_CostStyleDetail '" + KeyNo + "'";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, ProStr);
            str = DetailReport(ds);

        }
        catch (Exception e)
        {

        }
        return str;
    }

    static string DetailReport(DataSet ds)
    {

        Globle Gbl = new Globle();

        string str = string.Empty;
        string ExportString = string.Empty;
        DataTable dt = new DataTable();
        DataTable dtHeader = new DataTable();


        string FooterTot = string.Empty;

        string ExFooterTot = string.Empty;




        dt = ds.Tables[0];

        str += "  <table width='100%' border='1' cellspacing='0' cellpadding='3' id='tblReport' class='G_FixedTableHeader' bordercolor='#7e7e7e' style='font: normal 14px Arial, Helvetica, sans-serif; border-collapse: collapse; border-bottom: solid; border-top:solid; border-Left:solid;border-Right:solid'> ";

        str += "<thead> <tr> ";
        if (dt.Rows.Count <= 0)
        {
            str += " <th align='center' valign='Center' colspan=5>No Record Found</th> ";
            str += " </tr> ";
        }
        else
        {

            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Buyer</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>STYLENO</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Merchant</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>PDMerchant</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Final Ship Date</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Shipped_Quantity</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Fabric</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Accessory</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Cutting</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Sewing</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Washing</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Finishing</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Packing</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Other</th> ";

            str += " </tr> </thead> <tbody> ";

            int cnt = 0;

            for (int i = 0; i < dt.Rows.Count; i++)
            {

                str += " <tr> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["Buyer"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["STYLENO"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["Merchant"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["PDMerchant"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["FinalShipDate"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["Shipped_Quantity"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["FabricActual"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["AccessoryActual"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["CUTTING"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["SEWING"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["WASHING"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["FINISHING"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["PACKING"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["OtherActual"] + "</td> ";





                str += " </tr> ";
            }

        }
        str += "</tbody> ";
        str += "<tfooter><tr>";

        //FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        //FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        //FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        //FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        //FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        //FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        //FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        //FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        //FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        //FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        //FooterTot += " <th align='RIGHT' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        //FooterTot += " <th align='RIGHT' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        //FooterTot += " <th align='RIGHT' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + Convert.ToDouble(dt.Compute("sum(AMOUNT)", "")).ToString("########.00") + "</th> ";
        //str += FooterTot;
        str += "</tr></tfooter>";
        str += "</table>";

        return str;
    }


    //protected void DDLSchedule_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    BindReport();

    //}

    //public void BindReport()
    //{
    //    string Fdate = HFDate.Value;
    //    string Tdate = HTdate.Value;
    //    MaterialAnalysisUC1.BindReport(Fdate, Tdate, int.Parse(DDLSchedule.SelectedValue), HKeys.Value, int.Parse(DDlReportType.SelectedValue));
    //}


    //#region Date change event
    //protected void TxtFromDate_TextChanged(object sender, EventArgs e)
    //{

    //    HFDate.Value = TxtFromDate.Text;
    //    HTdate.Value = TxtToDate.Text;

    //    BindReport();
    //}
    //protected void TxtToDate_TextChanged(object sender, EventArgs e)
    //{
    //    HFDate.Value = TxtFromDate.Text;
    //    HTdate.Value = TxtToDate.Text;
    //    BindReport();
    //}
    //#endregion
    //protected void BtnExecute_Click(object sender, EventArgs e)
    //{
    //    string Fdate = TxtFromDate.Text;
    //    string Tdate = TxtToDate.Text;
    //    MaterialAnalysisUC1.BindReport(Fdate, Tdate, int.Parse(DDLSchedule.SelectedValue), HKeys.Value, int.Parse(DDlReportType.SelectedValue));
    //}

    //protected void DDlReportType_SelectedIndexChanged(object sender, EventArgs e)
    //{

    //} 


    //protected void Button2_Click(object sender, EventArgs e)
    //{
    //    MaterialAnalysisUC1.ExporttoExcel();
    //}
}