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

public partial class Vehicle_VehicleMasterDetail : System.Web.UI.Page
{


    protected void Page_Load(object sender, EventArgs e)
    {
        string CompCode = Session["CookieConnection"].ToString();
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "CommonLoad('" + CompCode + "');", true);
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string FromDate, string ToDate, string ScheduleType, string ReportType, string EmpCode, string Type, string Party)
    {

        string str = string.Empty;
        try
        {

            string ProStr = "OL_SP_VehicleSummary '" + FromDate + "','" + ToDate + "'," + ScheduleType + ",'" + EmpCode + "'," + ReportType + ",'" + Type + "','" + Party + "'";

            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, ProStr);

            if (ReportType == "5")
                str = VehicleSummaryReport(ds, ScheduleType);

        }
        catch (Exception e)
        {

        }
        return str;
    }

    static string VehicleSummaryReport(DataSet ds, string ScheduleType)
    {

        Globle Gbl = new Globle();

        string str = string.Empty;
        string ExportString = string.Empty;
        DataTable dt = new DataTable();

        //str = "<b>" + (ScheduleType == "1" ? "Monthly" : (ScheduleType == "3" ? "Quarterly" : (ScheduleType == "6" ? "Half Yearly" : "Yearly"))) + "</b>";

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

        str += "  <table width='100%' border='1' cellspacing='0' cellpadding='3' id='tblReport' class='G_FixedTableHeader' bordercolor='#7e7e7e' style='font: normal 13px Arial, Helvetica, sans-serif; border-collapse: collapse; border-bottom: solid; border-top:solid; border-Left:solid;border-Right:solid'> ";

        str += "<thead> <tr> ";
        if (dt.Rows.Count <= 0)
        {
            str += " <th align='center' valign='Center' colspan=5>No Record Found</th> ";
            str += " </tr> ";
        }
        else
        {
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Department</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Code</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Name</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Premises</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Vehicle#</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Type</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Make#</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Purchase DATE</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Expiry DATE</th> ";
            str += " <th align='RIGHT' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Last Mileage</th> ";
            str += " <th align='RIGHT' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Last Service KMS</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Isurance Company</th> ";
            str += " <th align='RIGHT' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Amount</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Upto</th> ";
            str += " <th align='Left' valign='top' style='font-family:Calibri;border-Bottom:solid;border-right:solid;border-Left:solid;border-Top:solid;'>Pollution upto</th> ";

            str += " </tr> </thead> <tbody> ";

            int cnt = 0;

            for (int i = 0; i < dt.Rows.Count; i++)
            {

                str += " <tr> ";

                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["Department"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["EMPCODE"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["EmpName"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["PREMISES"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["REGNUMBER"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["VechicleCategory"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["Make"] + "</td> ";
                str += " <td align='Left' valign='top' nowrap style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["DATEOFPURCHASE"] + "</td> ";
                str += " <td align='Left' valign='top' nowrap style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["Expiry_Dt"] + "</td> ";
                str += " <td align='Right' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["Last_Mileage"] + "</td> ";
                str += " <td align='Right' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["Last_Service_Mileage"] + "</td> ";
                str += " <td align='Left' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["InsuranceCompany"] + "</td> ";
                str += " <td align='Right' valign='top' style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["InsuredAmount"] + "</td> ";
                str += " <td align='Left' valign='top' nowrap style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["InsuranceDue"] + "</td> ";
                str += " <td align='Left' valign='top' nowrap style='font-family:Calibri;border-right:solid;'>" + dt.Rows[i]["Pollution_upto"] + "</td> ";
                str += " </tr> ";
            }
        }

        str += "</tbody> ";
        str += "</table>";

        return str;
    }
}