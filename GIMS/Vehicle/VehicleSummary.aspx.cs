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

public partial class Vehicle_VehicleSummary : System.Web.UI.Page
{


    protected void Page_Load(object sender, EventArgs e)
    {
        string CompCode = Session["CookieConnection"].ToString();
        var Avg = "0";

        if (Request.QueryString["Avg"] != null)
            Avg = Request.QueryString["Avg"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "CommonLoad('" + CompCode + "','" + Avg + "');", true);
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string FromDate, string ToDate, string ScheduleType, string ReportType, string EmpCode, string Type, string Party, string Avg)
    {

        string str = string.Empty;
        try
        {

            string ProStr = "OL_SP_VehicleSummary '" + FromDate + "','" + ToDate + "'," + ScheduleType + ",'" + EmpCode + "'," + ReportType + ",'" + Type + "','" + Party + "','" + Avg + "'";

            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, ProStr);

            if (ReportType == "1")
                str = VehicleSummaryReport(ds, ScheduleType, Avg);
            else if (ReportType == "3")
                str = PartySummaryReport(ds, ScheduleType);
            else if (ReportType == "4")
                str = RegNumberDetailReport(ds, ScheduleType);
            else
                str = VehicleDetailReport(ds, ScheduleType);

        }
        catch (Exception e)
        {

        }
        return str;
    }

    static string VehicleSummaryReport(DataSet ds, string ScheduleType, string Avg)
    {

        Globle Gbl = new Globle();

        string str = string.Empty;
        string ExportString = string.Empty;
        DataTable dt = new DataTable();
        DataTable dtHeader = new DataTable();

        str = "<b>" + (ScheduleType == "1" ? "Monthly" : (ScheduleType == "3" ? "Quarterly" : (ScheduleType == "6" ? "Half Yearly" : (ScheduleType == "12" ? "Yearly" : "Total")))) + "</b>";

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

        str += "  <table width='100%' border='1' cellspacing='0' cellpadding='3' id='tblReport' class='G_FixedTableHeader' bordercolor='#7e7e7e' style='font: normal 14px Arial, Helvetica, sans-serif; border-collapse: collapse; border-bottom: solid; border-top:solid; border-Left:solid;border-Right:solid'> ";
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
            str += " <th align='Center' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
            str += " <th align='Center' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
            str += " <th align='Center' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
            str += " <th align='Center' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
            str += " <th align='Center' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
            str += " <th align='Center' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
            for (int head = 0; head < dtHeader.Rows.Count; head++)
            {
                if (Avg == "1")
                    str += " <th align='Center' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' colspan=3>" + dtHeader.Rows[head]["Item"].ToString() + "</th> ";
                else
                    str += " <th align='Center' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' colspan=2>" + dtHeader.Rows[head]["Item"].ToString() + "</th> ";
            }
            str += " </tr> ";

            str += " <tr> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Department</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Code</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Name</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Premises</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Vehicle#</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Type</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Make#</th> ";

            FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid'></td> ";
            FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid'></td> ";
            FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid'></td> ";
            FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid'></td> ";
            FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid'></td> ";
            FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid'></td> ";
            FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid'>Total</td> ";

            // double fuel_amount = 0, repair_amount = 0;
            foreach (DataColumn c in dt.Columns)
            {
                if (c.ColumnName.Contains("avg_amount") || c.ColumnName.Contains("fuel_amount") || c.ColumnName.Contains("repair_amount"))
                {
                    //if (c.ColumnName.Contains("fuel_amount"))
                    //{
                    //    fuel_amount = Convert.ToDouble(dt.Compute("sum(" + c.ColumnName + ")", ""));
                    //}
                    //if (c.ColumnName.Contains("repair_amount"))
                    //{
                    //    repair_amount = Convert.ToDouble(dt.Compute("sum(" + c.ColumnName + ")", ""));
                    //}

                    if (c.ColumnName.Contains("avg_amount"))
                        str += " <th align='Right' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Avg.</th> ";
                    else
                        str += " <th align='Right' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (c.ColumnName.Contains("fuel_amount") ? "Fuel Amount" : " Repair Amount") + "</th> ";

                    //if (c.ColumnName.Contains("fuel_amount"))
                    //{
                    //    FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + fuel_amount + "</td> ";
                    //}
                    //if (c.ColumnName.Contains("repair_amount"))
                    //{
                    //    FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + repair_amount + "</td> ";
                    //}
                }
            }
            str += " </tr> </thead> <tbody> ";

            int cnt = 0;


            for (int i = 0; i < dt.Rows.Count; i++)
            {
                str += " <tr> ";
                for (int j = 1; j < dt.Columns.Count; j++)
                {
                    if (j == 1 || j == 2 || j == 3 || j == 4 || j == 6 || j == 7)
                    {
                        if (j == 2)
                            str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'> <a  herf=\"#\"    onClick='BindReport(1,\"" + dt.Rows[i]["EMPCODE"] + "\",\"01-Jan-2003\",\"" + DateTime.Now.ToString("dd-MMM-yyyy") + "\",2,\"" + (dt.Columns[j].ColumnName.Contains("repair_amount") ? "REPAIR" : "FUEL") + "\",\"\")' > <u>" + dt.Rows[i][j] + "</u> ";
                            //str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'> <a  herf=\"#\"    onClick='OpenEmployeeDetailPopup(\"" + dt.Rows[i]["CompanyID"] + "\",\"" + dt.Rows[i]["EMPCODE"] + "\")' > " + dt.Rows[i][j] + " ";
                        else
                            str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i][j] + "</td> ";
                                               

                    }
                    else
                    {
                        cnt++;
                        var data = dt.Rows[i][j].ToString().Split('*');
                        var value = "";
                        var From = "";
                        var To = "";

                        if (j == 5)
                        {
                            str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'> <a  herf=\"#\"    onClick='BindReport(1,\"" + dt.Rows[i]["REGNUMBER"] + "\",\"01-Jan-2003\",\"" + DateTime.Now.ToString("dd-MMM-yyyy") + "\",2,\"" + (dt.Columns[j].ColumnName.Contains("repair_amount") ? "REPAIR" : "FUEL") + "\",\"\")' > <u>" + dt.Rows[i][j] + "</u> ";
                            //str += " <td align='left' valign='top' style='font-family:Calibri;border-right:solid;'> <a  herf=\"#\"    onClick='BindReport(1,\"" + dt.Rows[i]["REGNUMBER"] + "\",\"" + "01 APR 2021" + "\",\"" + "01 APR 2021" + "\",4,\"" + "" + "\",\"\")' > " + dt.Rows[i]["REGNUMBER"] + " ";
                        }
                        else
                        {
                            if (data.Length > 1)
                            {
                                value = (data[0] == "0" || data[0].ToString() == "") ? "" : Convert.ToSingle(data[0].ToString()).ToString("########.00");
                                From = data[1];
                                To = data[2];
                            }
                            // ExportString += " <td " + strElementFont + ">" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ";
                            str += " <td align='right' valign='top' style='font-family:Calibri;border-right:solid;'> <a  herf=\"#\"    onClick='BindReport(1,\"" + dt.Rows[i]["EMPCODE"] + "\",\"" + From + "\",\"" + To + "\",2,\"" + (dt.Columns[j].ColumnName.Contains("repair_amount") ? "REPAIR" : "FUEL") + "\",\"\")' > " + value + " ";
                        }
                        str += "</td>";


                    }
                }

                str += " </tr> ";
            }

            double Totalfuel_amount = 0, Totalrepair_amount = 0;
            for (int j = 8; j < dt.Columns.Count; j++)
            {
                Totalfuel_amount = 0;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    var data = dt.Rows[i][j].ToString().Split('*');
                    Totalfuel_amount += (data[0] == "0" || data[0].ToString() == "") ? 0 : Convert.ToSingle(data[0].ToString());
                }
                FooterTot += " <td align='right' valign='top' style='font-family:Calibri;border-right:solid;border-top:solid;'>" + Totalfuel_amount.ToString("########.00") + "</td> ";
            }

        }
        str += "</tbody> ";
        str += "<tfooter><tr>";
        str += FooterTot;
        str += "</tr></tfooter>";
        str += "</table>";

        return str;
    }

    static string PartySummaryReport(DataSet ds, string ScheduleType)
    {

        Globle Gbl = new Globle();

        string str = string.Empty;
        string ExportString = string.Empty;
        DataTable dt = new DataTable();
        DataTable dtHeader = new DataTable();

        str = "<b>" + (ScheduleType == "1" ? "Monthly" : (ScheduleType == "3" ? "Quarterly" : (ScheduleType == "6" ? "Half Yearly" : (ScheduleType == "12" ? "Yearly" : "Total")))) + "</b>";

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

        str += "  <table width='100%' border='1' cellspacing='0' cellpadding='3' id='tblReport' class='G_FixedTableHeader' bordercolor='#7e7e7e' style='font: normal 14px Arial, Helvetica, sans-serif; border-collapse: collapse; border-bottom: solid; border-top:solid; border-Left:solid;border-Right:solid'> ";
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
            str += " <th align='Center' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
            for (int head = 0; head < dtHeader.Rows.Count; head++)
            {
                str += " <th align='Center' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;' colspan=2>" + dtHeader.Rows[head]["Item"].ToString() + "</th> ";
            }
            str += " </tr> ";

            str += " <tr> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Party</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Type</th> ";

            FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid'></td> ";
            FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid'>Total</td> ";

            // double fuel_amount = 0, repair_amount = 0;
            foreach (DataColumn c in dt.Columns)
            {
                if (c.ColumnName.Contains("Qty") || c.ColumnName.Contains("Amount"))
                {
                    //if (c.ColumnName.Contains("fuel_amount"))
                    //{
                    //    fuel_amount = Convert.ToDouble(dt.Compute("sum(" + c.ColumnName + ")", ""));
                    //}
                    //if (c.ColumnName.Contains("repair_amount"))
                    //{
                    //    repair_amount = Convert.ToDouble(dt.Compute("sum(" + c.ColumnName + ")", ""));
                    //}

                    str += " <th align='Right' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (c.ColumnName.Contains("Qty") ? "Qty" : " Amount") + "</th> ";

                    //if (c.ColumnName.Contains("fuel_amount"))
                    //{
                    //    FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + fuel_amount + "</td> ";
                    //}
                    //if (c.ColumnName.Contains("repair_amount"))
                    //{
                    //    FooterTot += " <td align='right' valign='top' style='font-size:large;font-family:Calibri;border-right:solid;border-top:solid;width:250px'>" + repair_amount + "</td> ";
                    //}
                }
            }
            str += " </tr> </thead> <tbody> ";

            int cnt = 0;


            for (int i = 0; i < dt.Rows.Count; i++)
            {
                str += " <tr> ";
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    if (j == 1 || j == 0)
                    {
                        str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i][j] + "</td> ";
                    }
                    else
                    {
                        cnt++;
                        var data = dt.Rows[i][j].ToString().Split('*');
                        var value = "";
                        var From = "";
                        var To = "";

                        if (data.Length > 1)
                        {
                            value = (data[0] == "0" || data[0].ToString() == "") ? "" : Convert.ToSingle(data[0].ToString()).ToString("########.00");
                            From = data[1];
                            To = data[2];
                        }
                        // ExportString += " <td " + strElementFont + ">" + (dt.Rows[i][j].ToString() == "0" ? "" : dt.Rows[i][j].ToString()) + "</td> ";
                        str += " <td align='right' valign='top' style='font-family:Calibri;border-right:solid;'> <a  herf=\"#\"    onClick='BindReport(1,\"\",\"" + From + "\",\"" + To + "\",2,\"" + dt.Rows[i]["FUELTYPE"] + "\",\"" + dt.Rows[i]["PARTYCODE"] + "\")' > " + value + " ";
                        str += "</td>";


                    }
                }

                str += " </tr> ";
            }

            double Totalfuel_amount = 0, Totalrepair_amount = 0;
            for (int j = 2; j < dt.Columns.Count; j++)
            {
                Totalfuel_amount = 0;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    var data = dt.Rows[i][j].ToString().Split('*');
                    Totalfuel_amount += (data[0] == "0" || data[0].ToString() == "") ? 0 : Convert.ToSingle(data[0].ToString());
                }
                FooterTot += " <td align='right' valign='top' style='font-family:Calibri;border-right:solid;border-top:solid;'>" + Totalfuel_amount.ToString("########.00") + "</td> ";
            }

        }
        str += "</tbody> ";
        str += "<tfooter><tr>";
        str += FooterTot;
        str += "</tr></tfooter>";
        str += "</table>";

        return str;
    }


    static string VehicleDetailReport(DataSet ds, string ScheduleType)
    {

        Globle Gbl = new Globle();

        string str = string.Empty;
        string ExportString = string.Empty;
        DataTable dt = new DataTable();
        DataTable dtHeader = new DataTable();

        str = "<b>" + (ScheduleType == "1" ? "Monthly" : (ScheduleType == "3" ? "Quarterly" : (ScheduleType == "6" ? "Half Yearly" : (ScheduleType == "12" ? "Yearly" : "Total")))) + "</b>";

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

        str += "  <table width='100%' border='1' cellspacing='0' cellpadding='3' id='tblReport' class='G_FixedTableHeader' bordercolor='#7e7e7e' style='font: normal 14px Arial, Helvetica, sans-serif; border-collapse: collapse; border-bottom: solid; border-top:solid; border-Left:solid;border-Right:solid'> ";
        float FirstKm = 0, LastKm = 0, FulQty = 0;
        str += "<thead> <tr> ";
        if (dt.Rows.Count <= 0)
        {
            str += " <th align='center' valign='Center' colspan=5>No Record Found</th> ";
            str += " </tr> ";
        }
        else
        {

            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>TRXNO#</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>TRX DATE</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>NAME</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>REGNUMBER</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>DEPARTMENT</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>DESIGNATION</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>SLIPNO</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>SLIP DATE</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>PARTY</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>TYPE</th> ";
            str += " <th align='RIGHT' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>KMS</th> ";
            str += " <th align='RIGHT' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Qty</th> ";
            str += " <th align='RIGHT' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>AVG</th> ";
            str += " <th align='RIGHT' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>RATE</th> ";
            str += " <th align='RIGHT' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>AMOUNT</th> ";




            str += " </tr> </thead> <tbody> ";

            int cnt = 0;


            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (i == 0)
                {
                    FirstKm = Convert.ToSingle(dt.Rows[i]["MILEAGE"].ToString() == "" ? "0" : dt.Rows[i]["MILEAGE"].ToString());
                }

                if (i == dt.Rows.Count - 1)
                {
                    LastKm = Convert.ToSingle(dt.Rows[i]["MILEAGE"].ToString() == "" ? "0" : dt.Rows[i]["MILEAGE"].ToString());
                }

                if (dt.Rows[i]["FUELQTY"].ToString() != "0" && dt.Rows[i]["FUELQTY"].ToString() != "" && i < dt.Rows.Count - 1)
                    FulQty += Convert.ToSingle(dt.Rows[i]["FUELQTY"].ToString());

                str += " <tr> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["TRXNO"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["TRXDATE"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["EMPNAME"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["REGNUMBER"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["Department"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["DESIGNATION"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["SLIPNO"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["SLIPDATE"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["PARTYCODE"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["FUELTYPE"] + "</td> ";
                str += " <td align='Right' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["MILEAGE"] + "</td> ";
                str += " <td align='Right' valign='top' style='font-family:Calibri;border-right:solid;'>" + ((dt.Rows[i]["FUELQTY"].ToString() == "0" || dt.Rows[i]["FUELQTY"].ToString() == "") ? "" : Convert.ToSingle(dt.Rows[i]["FUELQTY"].ToString()).ToString("########.00")) + "</td> ";
                str += " <td align='Right' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["AVG"] + "</td> ";
                str += " <td align='Right' valign='top' style='font-family:Calibri;border-right:solid;'>" + ((dt.Rows[i]["RATE"].ToString() == "0" || dt.Rows[i]["RATE"].ToString() == "") ? "" : Convert.ToSingle(dt.Rows[i]["RATE"].ToString()).ToString("########.00")) + "</td> ";
                str += " <td align='Right' valign='top' style='font-family:Calibri;border-right:solid;'>" + ((dt.Rows[i]["AMOUNT"].ToString() == "0" || dt.Rows[i]["AMOUNT"].ToString() == "") ? "" : Convert.ToSingle(dt.Rows[i]["AMOUNT"].ToString()).ToString("########.00")) + "</td> ";

                str += " </tr> ";
            }

        }
        str += "</tbody> ";
        str += "<tfooter><tr>";

        FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        FooterTot += " <th align='RIGHT' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        FooterTot += " <th align='RIGHT' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + (FulQty > 0 ? ((LastKm - FirstKm) / FulQty).ToString("########.0") : "") + "</th> ";
        FooterTot += " <th align='RIGHT' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        FooterTot += " <th align='RIGHT' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>" + Convert.ToDouble(dt.Compute("sum(AMOUNT)", "")).ToString("########.00") + "</th> ";
        str += FooterTot;
        str += "</tr></tfooter>";
        str += "</table>";

        return str;
    }

    static string RegNumberDetailReport(DataSet ds, string ScheduleType)
    {

        Globle Gbl = new Globle();

        string str = string.Empty;
        string ExportString = string.Empty;
        DataTable dt = new DataTable();
        DataTable dtHeader = new DataTable();

        //str = "<b>" + (ScheduleType == "1" ? "Monthly" : (ScheduleType == "3" ? "Quarterly" : (ScheduleType == "6" ? "Half Yearly" : "Yearly"))) + "</b>";

        str = "";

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

        str += "  <table width='100%' border='1' cellspacing='0' cellpadding='3' id='tblReport' class='G_FixedTableHeader' bordercolor='#7e7e7e' style='font: normal 14px Arial, Helvetica, sans-serif; border-collapse: collapse; border-bottom: solid; border-top:solid; border-Left:solid;border-Right:solid'> ";

        str += "<thead> <tr> ";
        if (dt.Rows.Count <= 0)
        {
            str += " <th align='center' valign='Center' colspan=5>No Record Found</th> ";
            str += " </tr> ";
        }
        else
        {


            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>CODE</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>NAME</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>DEPARTMENT</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>TYPE</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>CODE</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>REGNUMBER</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>MAKE</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>PURCHASE DATE</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>EXPIRY DATE</th> ";
            str += " <th align='RIGHT' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>LAST MILEAGE</th> ";
            str += " <th align='RIGHT' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>LAST SERVICE KMS</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>INSURANCE COMPANY</th> ";
            str += " <th align='RIGHT' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>AMOUNT</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>UPTO</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>POLLUTION UPTO</th> ";


            str += " </tr> </thead> <tbody> ";

            int cnt = 0;

            for (int i = 0; i < dt.Rows.Count; i++)
            {

                str += " <tr> ";

                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["EMPCODE"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["EmpName"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["Department"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["VechicleCategory"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["VECHICLECODE"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["REGNUMBER"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["Make"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["DATEOFPURCHASE"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["Expiry_Dt"] + "</td> ";
                str += " <td align='Right' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["Last_Mileage"] + "</td> ";
                str += " <td align='Right' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["Last_Service_Mileage"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["InsuranceCompany"] + "</td> ";
                str += " <td align='Right' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["InsuredAmount"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["InsuranceDue"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["Pollution_upto"] + "</td> ";
                str += " </tr> ";
            }

        }
        str += "</tbody> ";
        //str += "<tfooter><tr>";

        //FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        //FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        //FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        //FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        //FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        //FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        //FooterTot += " <th align='RIGHT' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        //FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";
        //FooterTot += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'></th> ";

        //str += FooterTot;
        //str += "</tr></tfooter>";
        str += "</table>";

        return str;
    }

}