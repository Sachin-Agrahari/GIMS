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

public partial class Production_Report_ProdSalaryReport : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string Compcode = string.Empty;
            string UserGroupPremises = string.Empty;
            string UserProfile = string.Empty;
            string LoginName = string.Empty;
            string Factory = string.Empty;

            string CONFIRM = string.Empty;
            string SPECIAL = string.Empty;

            Compcode = Session["CookieConnection"].ToString();
            UserGroupPremises = Session["UserGroupPremises"].ToString().Replace("'", "");
            UserProfile = Session["UserProfile"].ToString().ToUpper();
            LoginName = Session["LoginName"].ToString();
            Factory = Session["PrmisesID"].ToString();

            GGWebService WService = new GGWebService();
            DataTable dt = new DataTable();
            List<Permission> details = new List<Permission>();
            Permission Permision = new Permission();
            dt = WService.GetPermissions("ProductionAttendance", LoginName);

            DataView Dv = dt.DefaultView;

            Dv.RowFilter = " PermissionName = 'CONFIRM' ";
            CONFIRM = Dv.Count == 0 ? "0" : "1";

            Dv.RowFilter = " PermissionName = 'SPECIAL' ";
            SPECIAL = Dv.Count == 0 ? "0" : "1";


            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','" + UserGroupPremises
                + "','" + UserProfile + "','" + LoginName + "','" + Factory + "','" + CONFIRM + "','" + SPECIAL + "');", true);
        }
    }

    #region Bind Month
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static BindClass[] BindMonth(string LoginName)
    {
        DataTable dtPremises = new DataTable();
        List<BindClass> details = new List<BindClass>();


        foreach (DataRow dtrow in dtPremises.Rows)
        {
            BindClass user = new BindClass();
            user.DataID = dtrow["id"].ToString();
            user.DataValue = dtrow["PREMISES"].ToString();
            details.Add(user);
        }
        return details.ToArray();
    }

    public class BindClass
    {
        public string DataID { get; set; }
        public string DataValue { get; set; }
    }

    #endregion
    #region Report Binding

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string DDLMonth, string DDLYear, string chkDept, string Department, string Location, string chkOther, string QtyFlag
        , bool Comapare, string DDLMonthCompare, string DDLYearCompare, string Allpremiess, string DDLCompany, string Showship, string CompCode, string Preview)
    {
        if (DDLCompany == "GI")
            DDLCompany = "1";
        else if (DDLCompany == "RC")
            DDLCompany = "2";
        else
            DDLCompany = "0";

        if (QtyFlag == "1" || QtyFlag == "2" || QtyFlag == "3" || QtyFlag == "4")
        {
            if (QtyFlag == "4")
                return BindReportBillDetail(DDLMonth, DDLYear, Location, CompCode, Department, Preview);
            else if (QtyFlag == "3")
                return BindReportAvg(DDLMonth, DDLYear, Location, CompCode, Department, Preview);
            else if (QtyFlag == "2")
                return BindReportQtyDepartment(DDLMonth, DDLYear, Location, CompCode, Department, Preview);
            else// (Department == "OTHER SALARY")
                return BindReportQty(DDLMonth, DDLYear, Location, CompCode, Preview);

        }
        else
        {
            if (Location == "")
            {
                if (Comapare == false)
                    return BindReportSummary(DDLMonth, DDLYear, chkDept, chkOther, Allpremiess, DDLCompany, Showship, Preview);
                else
                    return BindReportSummaryCompare(DDLMonth, DDLYear, chkDept, chkOther, DDLMonthCompare, DDLYearCompare, Allpremiess, DDLCompany, Showship, Preview);
            }
            else
                return BindReportEmployee(DDLMonth, DDLYear, chkDept, Department, Location, chkOther, Preview);
        }
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReportQty(string DDLMonth, string DDLYear, string CompnayID, string CompCode, string Preview)
    {
        StringBuilder ReportString = new StringBuilder();
        string str = "";

        str = "Sp_SalaryShipDetail " + DDLMonth + "," + DDLYear + ",'" + CompnayID + "','" + CompCode + "','',1";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (Preview == "0")
            Preview = "MainTableDetail";
        else
            Preview = "Tbl-" + Preview;

        ReportString.Append(" <table id='" + Preview + "' width='700px'  border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 10.2px Tahoma; border-collapse: collapse;'>");
        ReportString.Append(" <thead>");

        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'> </th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'> </th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>" + DDLMonth + "-" + DDLYear + "</th>");
        ReportString.Append(" </tr> ");


        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>Srno</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>Premises</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>Prod Premises</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>Buyer</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>Style</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>InvNo</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>Challan No</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>Challan Date</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>Qty</th>");
        ReportString.Append(" </tr> </thead> <tbody>");

        double Qty = 0;
        double ProdQty = 0;
        string ProdUnit = "";

        if (dt.Rows.Count > 0)
        {
            int count = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (ProdUnit != row["ProdUnit"].ToString() && ProdUnit != "")
                {
                    ReportString.Append(" <tr> ");
                    ReportString.Append(" <td align='right' valign='top' ></td>");
                    ReportString.Append(" <td align='left' valign='top' style='text-align:left;' ></td>");
                    ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                    ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                    ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                    ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                    ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                    ReportString.Append(" <td align='left' valign='top' style='text-align:left;font-weight: bold' >Total</td>");
                    ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold' >" + ProdQty.ToString("########") + "</td>");
                    ReportString.Append(" </tr>");
                    ProdQty = 0;
                    ProdUnit = row["ProdUnit"].ToString();
                }
                if (ProdUnit == "")
                    ProdUnit = row["ProdUnit"].ToString();

                ProdQty += row["ShipQty"].ToString() == "" ? 0 : double.Parse(row["ShipQty"].ToString());
                Qty += row["ShipQty"].ToString() == "" ? 0 : double.Parse(row["ShipQty"].ToString());

                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='right' valign='top' >" + ++count + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["N_CompCode"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["ProdUnit"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Buyer"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["STYLENO"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["InvNo"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Ch_Ord_No"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Ch_Ord_Dt"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["ShipQty"].ToString() + "</td>");
                ReportString.Append(" </tr>");

            }
        }
        ReportString.Append(" <tr> ");
        ReportString.Append(" <td align='right' valign='top' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left;font-weight: bold' >Total</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold' >" + ProdQty.ToString("########") + "</td>");
        ReportString.Append(" </tr>");

        ReportString.Append("</tbody> <tfoot> <tr> ");
        ReportString.Append(" <th align='left' valign='top' ></th>");
        ReportString.Append(" <th align='left' valign='top' style='text-align:left' ></th>");
        ReportString.Append(" <th align='left' valign='top' style='text-align:left' ></th>");
        ReportString.Append(" <th align='left' valign='top' style='text-align:left' ></th>");
        ReportString.Append(" <th align='left' valign='top' style='text-align:left' ></th>");
        ReportString.Append(" <th align='left' valign='top' style='text-align:left' ></th>");
        ReportString.Append(" <th align='left' valign='top' style='text-align:left' ></th>");
        ReportString.Append(" <th align='left' valign='top' style='text-align:left' ><b> Grand Total</b></th>");
        ReportString.Append(" <th align='right' valign='top' style='text-align:right;font-weight: bold' >" + Qty.ToString("########") + "</th>");
        ReportString.Append(" </tr> ");

        ReportString.Append(" </tfoot></table>");

        return ReportString.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReportBillDetail(string DDLMonth, string DDLYear, string CompnayID, string CompCode, string Depart, string Preview)
    {
        StringBuilder ReportString = new StringBuilder();
        string str = "";

        str = "Sp_SalaryShipDetail " + DDLMonth + "," + DDLYear + ",'" + CompnayID + "','" + CompCode + "','" + Depart + "',4";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (Preview == "0")
            Preview = "MainTableDetail";
        else
            Preview = "Tbl-" + Preview;

        ReportString.Append(" <table id='" + Preview + "' width='1000px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 10.2px Tahoma; border-collapse: collapse;'>");
        ReportString.Append(" <thead>");


        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");

        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>" + Depart + "</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>" + DDLMonth + "-" + DDLYear + "</th>");
        ReportString.Append(" </tr> ");


        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");

        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>Srno</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>Premises</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>Buyer</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>Style</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>KeyNo</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>Inv No</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>Inv Dt.</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>Challan No</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>JOB</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>Qty</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>Rate</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>GST</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>Amount</th>");
        ReportString.Append(" </tr> </thead> <tbody>");

        double Qty = 0;
        double Amt = 0;

        if (dt.Rows.Count > 0)
        {
            int count = 0;
            foreach (DataRow row in dt.Rows)
            {
                Qty += row["Qty"].ToString() == "" ? 0 : double.Parse(row["Qty"].ToString());
                Amt += row["Amt"].ToString() == "" ? 0 : double.Parse(row["Amt"].ToString());

                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='left' valign='top' >" + ++count + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["CompCode"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Buyer"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["STYLENO"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Key_number"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Invoice_no"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["invoice_dt"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Ch_Ord_No"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["JOB"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Qty"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Rate"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["GST_Per"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Amt"].ToString() + "</td>");
                ReportString.Append(" </tr>");

            }
        }

        ReportString.Append("</tbody> <tfoot> <tr> ");
        ReportString.Append(" <th align='left' valign='top' ></th>");
        ReportString.Append(" <th align='left' valign='top' style='text-align:left' ></th>");
        ReportString.Append(" <th align='left' valign='top' style='text-align:left' ></th>");
        ReportString.Append(" <th align='left' valign='top' style='text-align:left' ></th>");
        ReportString.Append(" <th align='left' valign='top' style='text-align:left' ></th>");
        ReportString.Append(" <th align='left' valign='top' style='text-align:left' ></th>");
        ReportString.Append(" <th align='left' valign='top' style='text-align:left' ></th>");
        ReportString.Append(" <th align='left' valign='top' style='text-align:left' ></th>");
        ReportString.Append(" <th align='left' valign='top' style='text-align:left' ><b> Total</b></th>");
        ReportString.Append(" <th align='right' valign='top' style='text-align:right' >" + Qty.ToString("########") + "</th>");
        ReportString.Append(" <th align='right' valign='top' style='text-align:right' ></th>");
        ReportString.Append(" <th align='right' valign='top' style='text-align:right' ></th>");
        ReportString.Append(" <th align='right' valign='top' style='text-align:right' >" + Amt.ToString("########") + "</th>");
        ReportString.Append(" </tr> ");

        ReportString.Append(" </tfoot></table>");

        return ReportString.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReportQtyDepartment(string DDLMonth, string DDLYear, string CompnayID, string CompCode, string Department, string Preview)
    {
        StringBuilder ReportString = new StringBuilder();
        string str = "";

        str = "Sp_SalaryShipDetail " + DDLMonth + "," + DDLYear + ",'" + CompnayID + "','" + CompCode + "','" + Department + "',2";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (Preview == "0")
            Preview = "MainTableDetail";
        else
            Preview = "Tbl-" + Preview;

        ReportString.Append(" <table id='" + Preview + "' width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 10.2px Tahoma; border-collapse: collapse;'>");
        ReportString.Append(" <thead>");

        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");

        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>" + Department + "</td>");
        ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'></td>");
        ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'></td>");
        ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'></td>");
        ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'> </td>");
        ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'> </td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>" + DDLMonth + "-" + DDLYear + "</td>");

        ReportString.Append(" </tr> ");

        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");

        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'></td>");
        ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'>Premises</td>");
        ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'>Buyer</td>");
        ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'>Style</td>");
        ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'>Key No</td>");
        ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'>Prod Date</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Qty</td>");
        ReportString.Append(" </tr> </thead> <tbody>");

        double Qty = 0;

        if (dt.Rows.Count > 0)
        {
            int count = 0;
            foreach (DataRow row in dt.Rows)
            {
                Qty += row["ProdQty"].ToString() == "" ? 0 : double.Parse(row["ProdQty"].ToString());

                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='left' valign='top' >" + ++count + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Premises"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Alias"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["STYLENO"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Key_number"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["PlanDate"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["ProdQty"].ToString() + "</td>");
                ReportString.Append(" </tr>");

            }
        }

        ReportString.Append(" <tr> ");
        ReportString.Append(" <td align='left' valign='top' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ><b> Total</b></td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Qty.ToString("########") + "</td>");
        ReportString.Append(" </tr>");

        ReportString.Append(" </tbody></table>");

        return ReportString.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReportAvg(string DDLMonth, string DDLYear, string CompnayID, string CompCode, string Department, string Preview)
    {
        StringBuilder ReportString = new StringBuilder();
        string str = "";

        str = "Sp_SalaryShipDetail " + DDLMonth + "," + DDLYear + ",'" + CompnayID + "','" + CompCode + "','" + Department + "',3";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (Preview == "0")
            Preview = "MainTableDetail";
        else
            Preview = "Tbl-" + Preview;

        ReportString.Append(" <table id='" + Preview + "' width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 10.2px Tahoma; border-collapse: collapse;'>");
        ReportString.Append(" <thead>");

        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");

        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>" + Department + "</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'> </th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'> </th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'> </th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'> </th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>" + DDLMonth + "-" + DDLYear + "</th>");
        ReportString.Append(" </tr> ");

        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");

        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>Premises</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>Buyer</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>Style</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>Key No</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>Prod Date</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>Prod Qty</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>Avg rate</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>Currency</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>Conv.</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>Avg. Cost</th>");
        ReportString.Append(" </tr> </thead> <tbody>");

        double Qty = 0;
        double AVG_COST = 0;

        if (dt.Rows.Count > 0)
        {
            int count = 0;
            foreach (DataRow row in dt.Rows)
            {
                Qty += row["ProdQty"].ToString() == "" ? 0 : double.Parse(row["ProdQty"].ToString());
                AVG_COST += row["AVG_COST"].ToString() == "" ? 0 : double.Parse(row["AVG_COST"].ToString());

                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='left' valign='top' >" + ++count + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Premises"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Alias"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["STYLENO"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Key_number"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["PlanDate"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["ProdQty"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Avg_rate"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Currency_type"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Ecurr_Conv"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["AVG_COST"].ToString() + "</td>");
                ReportString.Append(" </tr>");

            }
        }

        ReportString.Append(" <tr> ");
        ReportString.Append(" <td align='left' valign='top' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ><b> Total</b></td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Qty.ToString("########") + "</td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + AVG_COST.ToString("########") + "</td>");
        ReportString.Append(" </tr>");

        ReportString.Append(" <tr> ");
        ReportString.Append(" <td align='left' valign='top' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ><b> Avg. Cost</b></td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Math.Round(AVG_COST / Qty, 0) + "</td>");
        ReportString.Append(" </tr>");

        ReportString.Append(" </tbody></table>");

        return ReportString.ToString();
    }
    
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReportEmployee(string DDLMonth, string DDLYear, string chkDept, string Department, string Location, string chkOther, string Preview)
    {
        StringBuilder ReportString = new StringBuilder();
        string str = "";

        str = "Sp_SalaryDetail " + DDLMonth + "," + DDLYear + ",'" + Location + "','" + Department + "','" + chkOther + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (Preview == "0")
            Preview = "MainTableDetail";
        else
            Preview = "Tbl-" + Preview;

        ReportString.Append(" <table id='" + Preview + "' width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 10.2px Tahoma; border-collapse: collapse;'>");
        ReportString.Append(" <thead>");

        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");

        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'></td>");
        ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'>Premises</td>");
        ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'>Code</td>");
        ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'>Employee</td>");
        ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'>Costing Head</td>");
        ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'>Department</td>");
        ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'>Designation</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Earning</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>OTHER</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>PF</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>ESI</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Bonus</td>");
        ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Gratuity</td>");
        ReportString.Append(" </tr> </thead> <tbody>");

        double Total_Earning = 0;
        double Total_OT_amount = 0;
        double Total_Employer_PF = 0;
        double Total_Employer_ESI = 0;
        double Total_Bonus = 0;
        double Total_Gratuity = 0;

        double Earning = 0;
        double OT_amount = 0;
        double Employer_PF = 0;
        double Employer_ESI = 0;
        double Bonus = 0;
        double Gratuity = 0;

        double Location_Earning = 0;
        double Location_OT_amount = 0;
        double Location_Employer_PF = 0;
        double Location_Employer_ESI = 0;
        double Location_Bonus = 0;
        double Location_Gratuity = 0;

        double Earn = 0;
        double OT = 0;
        double PF = 0;
        double ESI = 0;
        double dBonus = 0;
        double dGratuity = 0;

        string GroupLocation = "";
        string GroupName = "";
        if (dt.Rows.Count > 0)
        {
            int count = 0;
            foreach (DataRow row in dt.Rows)
            {

                if (GroupLocation != row["Location_Name"].ToString())
                {
                    if (GroupLocation != "")
                    {
                        ReportString.Append(" <tr> ");
                        ReportString.Append(" <td align='left' valign='top' ></td>");
                        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ><b>Total</b></td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Earning.ToString("########") + "</td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + OT_amount.ToString("########") + "</td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Employer_PF.ToString("########") + "</td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Employer_ESI.ToString("########") + "</td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Bonus.ToString("########") + "</td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Gratuity.ToString("########") + "</td>");
                        ReportString.Append(" </tr>");
                        Earning = 0;
                        OT_amount = 0;
                        Employer_PF = 0;
                        Employer_ESI = 0;
                        Gratuity = 0;
                        Bonus = 0;

                        ReportString.Append(" <tr> ");
                        ReportString.Append(" <td align='left' valign='top' ></td>");
                        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ><b>" + GroupLocation + " Total</b></td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Location_Earning.ToString("########") + "</td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Location_OT_amount.ToString("########") + "</td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Location_Employer_PF.ToString("########") + "</td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Location_Employer_ESI.ToString("########") + "</td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Location_Bonus.ToString("########") + "</td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Location_Gratuity.ToString("########") + "</td>");
                        ReportString.Append(" </tr>");

                        Location_Earning = 0;
                        Location_OT_amount = 0;
                        Location_Employer_PF = 0;
                        Location_Employer_ESI = 0;
                        Location_Bonus = 0;
                        Location_Gratuity = 0;
                    }

                    count = 0;
                    ReportString.Append(" <tr> ");
                    ReportString.Append(" <td Colspan=13  style='font-weight: bold;'> ");
                    ReportString.Append(row["Location_Name"].ToString());
                    ReportString.Append(" </td> ");
                    ReportString.Append(" </tr> ");
                    GroupLocation = row["Location_Name"].ToString();
                }

                if (GroupName != row["GroupName"].ToString())
                {
                    if (GroupName != "")
                    {
                        ReportString.Append(" <tr> ");
                        ReportString.Append(" <td align='left' valign='top' ></td>");
                        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ><b>Total</b></td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Earning.ToString("########") + "</td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + OT_amount.ToString("########") + "</td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Employer_PF.ToString("########") + "</td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Employer_ESI.ToString("########") + "</td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Bonus.ToString("########") + "</td>");
                        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Gratuity.ToString("########") + "</td>");
                        ReportString.Append(" </tr>");
                        Earning = 0;
                        OT_amount = 0;
                        Employer_PF = 0;
                        Employer_ESI = 0;
                        Gratuity = 0;
                        Bonus = 0;
                    }

                    ReportString.Append(" <tr> ");
                    ReportString.Append(" <td Colspan=13  style='font-weight: bold;'> ");
                    ReportString.Append(row["GroupName"].ToString());
                    ReportString.Append(" </td> ");
                    ReportString.Append(" </tr> ");
                    GroupName = row["GroupName"].ToString();
                }


                Earn = row["Total_Earning"].ToString() == "" ? 0 : double.Parse(row["Total_Earning"].ToString());
                OT = row["OT_amount"].ToString() == "" ? 0 : double.Parse(row["OT_amount"].ToString());
                PF = row["Employer_PF"].ToString() == "" ? 0 : double.Parse(row["Employer_PF"].ToString());
                ESI = row["Employer_ESI"].ToString() == "" ? 0 : double.Parse(row["Employer_ESI"].ToString());
                dBonus = row["Bonus"].ToString() == "" ? 0 : double.Parse(row["Bonus"].ToString());
                dGratuity = row["Gratuity"].ToString() == "" ? 0 : double.Parse(row["Gratuity"].ToString());


                Earning += Earn;
                OT_amount += OT;
                Employer_PF += PF;
                Employer_ESI += ESI;
                Bonus += dBonus;
                Gratuity += dGratuity;

                Location_Earning += Earn;
                Location_OT_amount += OT;
                Location_Employer_PF += PF;
                Location_Employer_ESI += ESI;
                Location_Bonus += dBonus;
                Location_Gratuity += dGratuity;

                Total_Earning += Earning;
                Total_OT_amount += OT_amount;
                Total_Employer_PF += Employer_PF;
                Total_Employer_ESI += Employer_ESI;
                Total_Bonus += Bonus;
                Total_Gratuity += Gratuity;

                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='left' valign='top' >" + ++count + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Location_Name"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Code"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Empl_name"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Costing_Head"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Department_name"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Designation_Name"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Earn.ToString("########") + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + OT.ToString("########") + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + PF.ToString("########") + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + ESI.ToString("########") + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + dBonus.ToString("########") + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + dGratuity.ToString("########") + "</td>");
                ReportString.Append(" </tr>");

            }
        }

        ReportString.Append(" <tr> ");
        ReportString.Append(" <td align='left' valign='top' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ><b>Total</b></td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Earning + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + OT_amount + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Employer_PF + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Employer_ESI + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Bonus.ToString("########") + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Gratuity.ToString("########") + "</td>");
        ReportString.Append(" </tr>");

        ReportString.Append(" <tr> ");
        ReportString.Append(" <td align='left' valign='top' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        ReportString.Append(" <td align='left' valign='top' style='text-align:left' ><b>" + GroupLocation + " Total</b></td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Location_Earning.ToString("########") + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Location_OT_amount.ToString("########") + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Location_Employer_PF.ToString("########") + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Location_Employer_ESI.ToString("########") + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Location_Bonus.ToString("########") + "</td>");
        ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Location_Gratuity.ToString("########") + "</td>");
        ReportString.Append(" </tr>");

        //ReportString.Append(" <tr> ");
        //ReportString.Append(" <td align='left' valign='top' ></td>");
        //ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        //ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        //ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        //ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        //ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
        //ReportString.Append(" <td align='left' valign='top' style='text-align:left' ><b>Grand Total</b></td>");
        //ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Total_Earning + "</td>");
        //ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Total_OT_amount + "</td>");
        //ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Total_Employer_PF + "</td>");
        //ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Total_Employer_ESI + "</td>");
        //ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Total_Bonus.ToString("########") + "</td>");
        //ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Total_Gratuity.ToString("########") + "</td>");
        //ReportString.Append(" </tr>");

        ReportString.Append(" </tbody></table>");

        return ReportString.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReportSummary(string DDLMonth, string DDLYear, string chkDept, string chkOther, string Allpremiess, string DDLCompany, string Showship, string Preview)
    {
        StringBuilder ReportString = new StringBuilder();
        string str = "";

        str = "Sp_SalarySummaryTest1 '" + Allpremiess + "'," + DDLMonth + "," + DDLYear + "," + chkDept + "," + chkOther + "," + DDLCompany + "";
        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        DataTable dt = ds.Tables[0];

        string StyleCss = "width='900px'";
        if (Preview == "0")
            Preview = "MainTable";
        else
        {
            Preview = "Tbl-" + Preview;
            StyleCss = "width='100%'";
        }

        ReportString.Append(" <table id='" + Preview + "' Class='table2excel' " + StyleCss + " border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Tahoma; border-collapse: collapse;'>");
        ReportString.Append(" <thead>");

        ReportString.Append(" <tr style='background-color: #c0c0c0; '>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 30px;'></th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 30px;'>Srno</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;width: 70px;'>Premises</th>");
        if (chkDept == "1")
            ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;width: 100px;'>Department</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 80px;'>Total Earning</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 70px;'>OTHER</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>PF</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>ESI</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>LV /Bonus /Gratuity</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>Total</th>");

        if (chkDept == "1")
            ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>Qty</th>");
        else
            ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>Sewing Qty</th>");

        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>Per Pcs Cost </th>");
        // ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Avg Price <br/> (Qty * Order Rate <br/>* ConvRate)</td>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>Avg Selling Price </th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>Cost % </th>");
        ReportString.Append(" </tr> </thead> <tbody>");

        double Earning = 0;
        double OT_amount = 0;
        double Employer_PF = 0;
        double Employer_ESI = 0;
        double Total = 0;
        double OverHead = 0;
        double GTotal = 0;
        double Qty = 0;
        double Per_PCS = 0;
        double AVG_COST = 0;
        double AvgSellingPrice = 0;
        double FinCost = 0;
        double FinCost2 = 0;
        //double Total_Earning = 0;
        //double Total_OT_amount = 0;
        //double Total_Employer_PF = 0;
        double C_Total_Earning = 0;
        double C_OT_Amount = 0;
        double C_Employer_PF = 0;
        double C_Employer_ESI = 0;
        double C_Bonus = 0;
        double CTotal = 0;
        double ShipQty = 0;
        double SCost = 0;
        double Bonus = 0;

        double ShipQtyUnit = 0;

        string Location_name = "";
        string Group = "";
        int count = 0;
        int AvgSellingPriceCount = 0;
        double CompanyID = 0;

        int Fincount = 0;

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                if (chkDept == "1" && Group != row["Location_name"].ToString())
                {
                    if (Group != "")
                    {
                        if (ShipQty != 0)
                        {
                            ReportString.Append(" <tr> ");
                            ReportString.Append(" <td align='left' valign='top' >" + Group + "</td>");
                            ReportString.Append(" <td align='left' valign='top' ></td>");
                            ReportString.Append(" <td align='left' valign='top' style='text-align:left;font-weight: bold;' > </td>");
                            ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Earning.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + OT_amount.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Employer_PF.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Employer_ESI.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Bonus.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Total.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");//" + Qty.ToString() + "
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Per_PCS.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            ReportString.Append(" </tr>");

                            ReportString.Append(" <tr> ");
                            ReportString.Append(" <td align='left' valign='top' >" + Group + "</td>");
                            ReportString.Append(" <td align='left' valign='top' ></td>");
                            ReportString.Append(" <td align='left' valign='top' style='text-align:left' > </td>");
                            ReportString.Append(" <td align='left' valign='top' style='text-align:left'  onClick='OpenPopUp(\"" + CompanyID + "\",\"OTHER SALARY\",0,\"\",\"" + DDLMonth + "\",\"" + DDLYear + "\")' ><u> STAFF SALARY </u></td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + C_Total_Earning + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + C_OT_Amount + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + C_Employer_PF + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + C_Employer_ESI + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + C_Bonus + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + CTotal + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;'  onClick='OpenPopUp(\"" + CompanyID + "\",\"OTHER SALARY\",1,\"\",\"" + DDLMonth + "\",\"" + DDLYear + "\")'  > <u> " + ShipQty + " </u> </td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + SCost + "</td>");
                            if (Showship == "1")
                            {
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >Ship Qty</td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' onClick='OpenPopUp(\"" + CompanyID + "\",\"OTHER SALARY\",1,\"" + Location_name + "\",\"" + DDLMonth + "\",\"" + DDLYear + "\")'  > <u> " + ShipQtyUnit + " </u> </td>");
                            }
                            else
                            {
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            }
                            ReportString.Append(" </tr>");

                            if (Fincount == 1)
                            {
                                ReportString.Append(" <tr> ");
                                ReportString.Append(" <td align='left' valign='top' >" + Group + "</td>");
                                ReportString.Append(" <td align='left' valign='top' ></td>");
                                ReportString.Append(" <td align='left' valign='top' style='text-align:left' > </td>");
                                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >FINISHING FIXED</td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + FinCost + "</td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                                ReportString.Append(" </tr>");
                                Per_PCS = Per_PCS + SCost + FinCost;
                            }
                            else
                                Per_PCS = Per_PCS + SCost;

                            ReportString.Append(" <tr  style='border-bottom: solid 2px #000000' > ");
                            ReportString.Append(" <td align='left' valign='top' >" + Group + "</td>");
                            ReportString.Append(" <td align='left' valign='top' ></td>");
                            ReportString.Append(" <td align='left' valign='top' style='text-align:left' > </td>");
                            ReportString.Append(" <td align='left' valign='top' style='text-align:left;font-weight: bold;' >TOTAL</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Per_PCS + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(AvgSellingPrice / AvgSellingPriceCount, 0) + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(((Per_PCS * 100) / Math.Round(AvgSellingPrice / AvgSellingPriceCount, 0)), 0) + "%</td>");
                            ReportString.Append(" </tr>");

                            //ReportString.Append(" <tr  style='border-bottom: solid 2px #000000'> ");
                            //ReportString.Append(" <td align='left' valign='top' ></td>");
                            //ReportString.Append(" <td align='left' valign='top' style='text-align:left' > </td>");
                            //ReportString.Append(" <td align='left' valign='top' style='text-align:left' >O/H</td>");
                            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >20</td>");
                            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            //ReportString.Append(" </tr>");

                        }
                        else
                        {
                            ReportString.Append(" <tr  style='border-bottom: solid 2px #000000' > ");
                            ReportString.Append(" <td align='left' valign='top' >" + Group + "</td>");
                            ReportString.Append(" <td align='left' valign='top' ></td>");
                            ReportString.Append(" <td align='left' valign='top' style='text-align:left;font-weight: bold;' > </td>");
                            ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Earning.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + OT_amount.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Employer_PF.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Employer_ESI.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Bonus.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Total.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Qty.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Per_PCS.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(AvgSellingPrice / AvgSellingPriceCount, 0) + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(((Per_PCS * 100) / Math.Round(AvgSellingPrice / AvgSellingPriceCount, 0)), 0) + "%</td>");
                            ReportString.Append(" </tr>");

                        }
                        Earning = 0;
                        OT_amount = 0;
                        Employer_PF = 0;
                        Employer_ESI = 0;
                        Total = 0;
                        OverHead = 0;
                        GTotal = 0;
                        Qty = 0;
                        Per_PCS = 0;
                        AVG_COST = 0;
                        AvgSellingPrice = 0;
                        count = 0;
                        AvgSellingPriceCount = 0;
                        Bonus = 0;
                        Fincount = 0;
                        CompanyID = 0;
                    }
                    Group = row["Location_name"].ToString();
                }


                Earning += row["Total_Earning"].ToString() == "" ? 0 : double.Parse(row["Total_Earning"].ToString());
                OT_amount += row["OT_amount"].ToString() == "" ? 0 : double.Parse(row["OT_amount"].ToString());
                Employer_PF += row["Employer_PF"].ToString() == "" ? 0 : double.Parse(row["Employer_PF"].ToString());
                Employer_ESI += row["Employer_ESI"].ToString() == "" ? 0 : double.Parse(row["Employer_ESI"].ToString());
                Total += row["Total"].ToString() == "" ? 0 : double.Parse(row["Total"].ToString());
                Qty += row["Qty"].ToString() == "" ? 0 : double.Parse(row["Qty"].ToString());
                Per_PCS += row["Per_PCS"].ToString() == "" ? 0 : double.Parse(row["Per_PCS"].ToString());
                AVG_COST += row["AVG_COST"].ToString() == "" ? 0 : double.Parse(row["AVG_COST"].ToString());
                AvgSellingPrice += row["AvgSellingPrice"].ToString() == "" ? 0 : double.Parse(row["AvgSellingPrice"].ToString());
                Bonus += row["Bonus"].ToString() == "" ? 0 : double.Parse(row["Bonus"].ToString());

                if (row["AvgSellingPrice"].ToString() != "" && row["AvgSellingPrice"].ToString() != "0")
                    AvgSellingPriceCount++;

                C_Total_Earning = row["C_Total_Earning"].ToString() == "" ? 0 : double.Parse(row["C_Total_Earning"].ToString());
                C_OT_Amount = row["C_OT_Amount"].ToString() == "" ? 0 : double.Parse(row["C_OT_Amount"].ToString());
                C_Employer_PF = row["C_Employer_PF"].ToString() == "" ? 0 : double.Parse(row["C_Employer_PF"].ToString());
                C_Employer_ESI = row["C_Employer_ESI"].ToString() == "" ? 0 : double.Parse(row["C_Employer_ESI"].ToString());
                CTotal = row["CTotal"].ToString() == "" ? 0 : double.Parse(row["CTotal"].ToString());
                ShipQty = row["ShipQty"].ToString() == "" ? 0 : double.Parse(row["ShipQty"].ToString());
                SCost = row["SCost"].ToString() == "" ? 0 : double.Parse(row["SCost"].ToString());
                C_Bonus = row["C_Bonus"].ToString() == "" ? 0 : double.Parse(row["C_Bonus"].ToString());

                ShipQtyUnit = row["ShipQtyUnit"].ToString() == "" ? 0 : double.Parse(row["ShipQtyUnit"].ToString());

                CompanyID = row["CompanyID"].ToString() == "" ? 0 : double.Parse(row["CompanyID"].ToString());
                Location_name = row["CompCode"].ToString();

                FinCost = row["FinCost"].ToString() == "" ? 0 : double.Parse(row["FinCost"].ToString());
                if (row["Depatment"].ToString() == "FINISHING")
                    Fincount = 1;

                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='left' valign='top' >" + Group + "</td>");
                ReportString.Append(" <td align='left' valign='top' >" + ++count + "</td>");

                ReportString.Append(" <td align='left' valign='top' style='text-align:left' onClick='BindPreviewReport(\"" + row["Location_name"].ToString() + "\",\"" + row["Compcode"].ToString() + "\")' > <u> " + row["Location_name"].ToString() + " </u></td>");
                //ReportString.Append(" <td align='left' valign='top' style='text-align:left' onClick='OpenPopUp(\"" + row["Location_name"].ToString() + "\",\"\",0,\"\",\"" + DDLMonth + "\",\"" + DDLYear + "\")' > <u> " + row["Location_name"].ToString() + " </u></td>");
                if (chkDept == "1")
                {
                    if (row["Depatment"].ToString() == "EMBROIDERY-77")
                    ReportString.Append(" <td align='left' valign='top' style='text-align:left'  onClick='OpenPopUp(\"" + row["Location_name"].ToString() + "\",\"" + row["Depatment"].ToString() + "\",5,\"\",\"" + DDLMonth + "\",\"" + DDLYear + "\")'  > <u>" + row["Depatment"].ToString() + "</u></td>");
                    else if (row["Depatment"].ToString() == "EMBROIDERY-389 RI")
                        ReportString.Append(" <td align='left' valign='top' style='text-align:left'  onClick='OpenPopUp(\"" + row["Location_name"].ToString() + "\",\"" + row["Depatment"].ToString() + "\",6,\"\",\"" + DDLMonth + "\",\"" + DDLYear + "\")'  > <u>" + row["Depatment"].ToString() + "</u></td>");
                    else
                        ReportString.Append(" <td align='left' valign='top' style='text-align:left'  onClick='OpenPopUp(\"" + row["Location_name"].ToString() + "\",\"" + row["Depatment"].ToString() + "\",0,\"\",\"" + DDLMonth + "\",\"" + DDLYear + "\")'  > <u>" + row["Depatment"].ToString() + "</u></td>");
                }

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Total_Earning"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["OT_amount"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Employer_PF"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Employer_ESI"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;' >" + row["Bonus"].ToString() + "</td>");

                if (row["Depatment"].ToString().Contains("1") || row["Depatment"].ToString() == "OTHER COST")
                    ReportString.Append(" <td align='right' valign='top' style='text-align:right' onClick='OpenPopUp(\"" + CompanyID + "\",\"" + row["Depatment"].ToString() + "\",4,\"" + Location_name + "\",\"" + DDLMonth + "\",\"" + DDLYear + "\")' > <u> " + row["Total"].ToString() + " </u></td>");
                else
                    ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Total"].ToString() + "</td>");

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' onClick='OpenPopUp(\"" + CompanyID + "\",\"" + row["Depatment"].ToString() + "\",2,\"" + Location_name + "\",\"" + DDLMonth + "\",\"" + DDLYear + "\")' > <u> " + row["Qty"].ToString() + " </u></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Per_PCS"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' onClick='OpenPopUp(\"" + CompanyID + "\",\"" + row["Depatment"].ToString() + "\",3,\"" + Location_name + "\",\"" + DDLMonth + "\",\"" + DDLYear + "\")' > <u> " + row["AvgSellingPrice"].ToString() + " </u></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Sewing Cost %"].ToString() + "</td>");
                ReportString.Append(" </tr>");

            }
        }


        if (ShipQty != 0)
        {
            ReportString.Append(" <tr> ");
            ReportString.Append(" <td align='left' valign='top' >" + Group + "</td>");
            ReportString.Append(" <td align='left' valign='top' ></td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:left;font-weight: bold;' > </td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Earning.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + OT_amount.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Employer_PF.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Employer_ESI.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Bonus.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Total.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");//" + Qty.ToString() + "
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Per_PCS.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            ReportString.Append(" </tr>");


            ReportString.Append(" <tr> ");
            ReportString.Append(" <td align='left' valign='top' >" + Group + "</td>");
            ReportString.Append(" <td align='left' valign='top' ></td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:left' > </td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:left'  onClick='OpenPopUp(\"" + CompanyID + "\",\"OTHER SALARY\",0,\"\",\"" + DDLMonth + "\",\"" + DDLYear + "\")' ><u> STAFF SALARY </u></td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + C_Total_Earning + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + C_OT_Amount + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + C_Employer_PF + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + C_Employer_ESI + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + C_Bonus + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + CTotal + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' onClick='OpenPopUp(\"" + CompanyID + "\",\"OTHER SALARY\",1,\"\",\"" + DDLMonth + "\",\"" + DDLYear + "\")'  > <u> " + ShipQty + "  </u> </td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + SCost + "</td>");
            if (Showship == "1")
            {
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >Ship Qty</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' onClick='OpenPopUp(\"" + CompanyID + "\",\"OTHER SALARY\",1,\"" + Location_name + "\",\"" + DDLMonth + "\",\"" + DDLYear + "\")'  > <u> " + ShipQtyUnit + " </u> </td>");
            }
            else
            {
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            }
            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            ReportString.Append(" </tr>");


            if (Fincount == 1)
            {
                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='left' valign='top' >" + Group + "</td>");
                ReportString.Append(" <td align='left' valign='top' ></td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' > </td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >FINISHING FIXED</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + FinCost + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                ReportString.Append(" </tr>");
                Per_PCS = Per_PCS + SCost + FinCost;
            }
            else
                Per_PCS = Per_PCS + SCost;

            ReportString.Append(" <tr style='border-bottom: solid 2px #000000'  > ");
            ReportString.Append(" <td align='left' valign='top' >" + Group + "</td>");
            ReportString.Append(" <td align='left' valign='top' ></td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:left' > </td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:left;font-weight: bold;' >TOTAL</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Per_PCS + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(AvgSellingPrice / AvgSellingPriceCount, 0) + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(((Per_PCS * 100) / Math.Round(AvgSellingPrice / AvgSellingPriceCount, 0)), 0) + "%</td>");
            ReportString.Append(" </tr>");


            //ReportString.Append(" <tr  style='border-bottom: solid 2px #000000' > ");
            //ReportString.Append(" <td align='left' valign='top' ></td>");
            //ReportString.Append(" <td align='left' valign='top' style='text-align:left' > </td>");
            //ReportString.Append(" <td align='left' valign='top' style='text-align:left' >O/H</td>");
            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >20</td>");
            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            //ReportString.Append(" </tr>");

        }
        else
        {
            ReportString.Append(" <tr  style='border-bottom: solid 2px #000000' > ");
            ReportString.Append(" <td align='left' valign='top' >" + Group + "</td>");
            ReportString.Append(" <td align='left' valign='top' ></td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:left;font-weight: bold;' > </td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Earning.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + OT_amount.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Employer_PF.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Employer_ESI.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Bonus.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Total.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Qty.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Per_PCS.ToString() + "</td>");
            // ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(AvgSellingPrice / AvgSellingPriceCount, 0) + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(((Per_PCS * 100) / Math.Round(AvgSellingPrice / AvgSellingPriceCount, 0)), 0) + "%</td>");
            ReportString.Append(" </tr>");

        }

        ReportString.Append(" </tbody></table>");

        ReportString.Append("@*" + ds.Tables[1].Rows[0][0]);
        ReportString.Append("@*" + Group);


        ReportString.Append("@*<table  border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 10.2px Tahoma; border-collapse: collapse;'>");
        ReportString.Append(" <thead>");
        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>Cost of GI77</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>" + DDLMonth + "-" + DDLYear + "</th>");
        ReportString.Append(" </tr> ");
        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>Srno</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>Booked Premises</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>Sewing Qty</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>Per Pcs Cost</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>Cost Taken In Premises</th>");
        ReportString.Append(" </tr> </thead> <tbody>");

        double Qty77 = 0;
        double Cost77 = 0;
        if (dt.Rows.Count > 0)
        {
            count = 0;
            foreach (DataRow row in ds.Tables[2].Rows)
            {
                Qty77 += (row["Qty"].ToString() == "" ? 0 : double.Parse(row["Qty"].ToString()));
                Cost77 += (row["Cost"].ToString() == "" ? 0 : double.Parse(row["Cost"].ToString()));
                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='left' valign='top' >" + ++count + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Booked_Premises"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:right' >" + row["Qty"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:right' >" + row["Avgrate"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:right' >" + row["Cost"].ToString() + "</td>");
                ReportString.Append(" </tr> ");
            }

            ReportString.Append(" <tr> ");
            ReportString.Append(" <td align='left' valign='top' ></td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:left' ><b>Total</b></td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:right' ><b>" + Qty77 + "</b></td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:right' ></td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:right' ><b>" + Cost77 + "</b></td>");
            ReportString.Append(" </tr> </tbody></table> ");
        }


        ReportString.Append("@*<table border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 10.2px Tahoma; border-collapse: collapse;'>");
        ReportString.Append(" <thead>");
        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>Cost of RI389</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'></th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>" + DDLMonth + "-" + DDLYear + "</th>");
        ReportString.Append(" </tr> ");
        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>Srno</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;'>Booked Premises</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>Sewing Qty</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>Per Pcs Cost</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;'>Cost Taken In Premises</th>");
        ReportString.Append(" </tr></thead> <tbody>");

        double Qty389RI = 0;
        double Cost389RI = 0;
        if (dt.Rows.Count > 0)
        {
            count = 0;
            foreach (DataRow row in ds.Tables[3].Rows)
            {
                Qty389RI += (row["Qty"].ToString() == "" ? 0 : double.Parse(row["Qty"].ToString()));
                Cost389RI += (row["Cost"].ToString() == "" ? 0 : double.Parse(row["Cost"].ToString()));
                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='left' valign='top' >" + ++count + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >" + row["Booked_Premises"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:right' >" + row["Qty"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:right' >" + row["Avgrate"].ToString() + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:right' >" + row["Cost"].ToString() + "</td>");
                ReportString.Append(" </tr> ");
            }

            ReportString.Append(" <tr> ");
            ReportString.Append(" <td align='left' valign='top' ></td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:left' ><b>Total </b> </td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:right' ><b>" + Qty389RI + "</b></td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:right' ></td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:right' ><b>" + Cost389RI + "</b></td>");
            ReportString.Append(" </tr></tbody></table> ");
        }

        return ReportString.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReportSummaryCompare(string DDLMonth, string DDLYear, string chkDept, string chkOther, string DDLMonthCompare,
        string DDLYearCompare, string Allpremiess, string DDLCompany, string Showship, string Preview)
    {
        StringBuilder ReportString = new StringBuilder();
        string str = "";

        str = "Sp_SalarySummaryMultiTest1 '" + Allpremiess + "'," + DDLMonth + "," + DDLYear + "," + chkDept + "," + chkOther + ",'"
            + DDLMonthCompare + "','" + DDLYearCompare + "'," + DDLCompany + "";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (Preview == "0")
            Preview = "MainTable";
        else
            Preview = "Tbl-" + Preview;

        ReportString.Append(" <table id='" + Preview + "' width='900px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Tahoma; border-collapse: collapse;'>");
        ReportString.Append(" <thead>");

        ReportString.Append(" <tr style='background-color: #c0c0c0;'>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 30px;'></th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;width: 70px;'></th>");
        if (chkDept == "1")
            ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;width: 100px;'></th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'></th>");
        if (chkDept == "1")
            ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'></th>");
        else
            ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'></th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>" + DDLMonth + " -" + DDLYear + "</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'> </th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'></th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'></th>");//New
        if (chkDept == "1")
            ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'></th>");
        else
            ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'></th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'> " + DDLMonthCompare + "-" + DDLYearCompare + "</th>");
        // ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Avg Price <br/> (Qty * Order Rate <br/>* ConvRate)</td>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'> </th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'></th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>Diff % </th>");
        ReportString.Append(" </tr>");


        ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 30px;'>Srno</th>");
        ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;width: 70px;'>Premises</th>");
        if (chkDept == "1")
            ReportString.Append(" <th align='Left' valign='top' style='font-weight: bold;width: 100px;'>Department</th>");
        //ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 80px;'>Total Earning</th>");
        //ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 70px;'>OTHER</th>");
        //ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>PF</th>");
        //ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>ESI</th>");
        //ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>LV /Bonus /Gratuity</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'  >Total</th>");
        if (chkDept == "1")
            ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>Qty</th>");
        else
            ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>Sewing Qty</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>Per Pcs Cost </th>");
        // ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Avg Price <br/> (Qty * Order Rate <br/>* ConvRate)</td>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>Avg Selling Price </th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>Sewing Cost % </th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>Total</th>");//New
        if (chkDept == "1")
            ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>Qty</th>");
        else
            ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>Sewing Qty</th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>Per Pcs Cost </th>");
        // ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Avg Price <br/> (Qty * Order Rate <br/>* ConvRate)</td>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>Avg Selling Price </th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'>Cost % </th>");
        ReportString.Append(" <th align='Right' valign='top' style='font-weight: bold;width: 60px;'> </th>");
        ReportString.Append(" </tr>");

        ReportString.Append("</thead> <tbody>");

        double Earning = 0;
        double OT_amount = 0;
        double Employer_PF = 0;
        double Employer_ESI = 0;
        double Total = 0;
        double Qty = 0;
        double Per_PCS = 0;
        double AVG_COST = 0;
        double AvgSellingPrice = 0;

        double C_Total_Earning = 0;
        double C_OT_Amount = 0;
        double C_Employer_PF = 0;
        double C_Employer_ESI = 0;
        double C_Bonus = 0;
        double CTotal = 0;
        double ShipQty = 0;
        double SCost = 0;
        double Bonus = 0;

        string CompCode = "";
        string CompCode2 = "";
        string Group = "";
        int count = 0;
        int AvgSellingPriceCount = 0;
        double CompanyID = 0;

        double FinCost = 0;
        double FinCost2 = 0;

        double Earning2 = 0;
        double OT_amount2 = 0;
        double Employer_PF2 = 0;
        double Employer_ESI2 = 0;
        double Total2 = 0;
        double Qty2 = 0;
        double Per_PCS2 = 0;
        double AVG_COST2 = 0;
        double AvgSellingPrice2 = 0;

        double C_Total_Earning2 = 0;
        double C_OT_Amount2 = 0;
        double C_Employer_PF2 = 0;
        double C_Employer_ESI2 = 0;
        double C_Bonus2 = 0;
        double CTotal2 = 0;
        double ShipQty2 = 0;
        double SCost2 = 0;
        double Bonus2 = 0;
        double Cost1 = 0;
        double Cost2 = 0;

        double ShipQtyUnit = 0;
        double ShipQtyUnit2 = 0;

        string Group2 = "";
        int count2 = 0;
        int AvgSellingPriceCount2 = 0;
        double CompanyID2 = 0;


        int Fincount = 0;
        int Fincount2 = 0;

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                if (chkDept == "1" && Group != row["Location_name"].ToString())
                {
                    if (Group != "")
                    {
                        if (ShipQty != 0)
                        {
                            ReportString.Append(" <tr> ");
                            ReportString.Append(" <td align='left' valign='top' ></td>");
                            ReportString.Append(" <td align='left' valign='top' style='text-align:left;font-weight: bold;' > </td>");
                            ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Total.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");//" + Qty.ToString() + "
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Per_PCS.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");

                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Total2.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");//" + Qty2.ToString() + "
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Per_PCS2.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            ReportString.Append(" </tr>");

                            ReportString.Append(" <tr> ");
                            ReportString.Append(" <td align='left' valign='top' ></td>");
                            ReportString.Append(" <td align='left' valign='top' style='text-align:left' > </td>");
                            ReportString.Append(" <td align='left' valign='top' style='text-align:left'  onClick='OpenPopUp(\"" + CompanyID + "\",\"OTHER SALARY\",0,\"\",\"" + DDLMonth + "\",\"" + DDLYear + "\")' ><u> STAFF SALARY </u></td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + CTotal + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;'  onClick='OpenPopUp(\"" + CompanyID + "\",\"OTHER SALARY\",1,\"\",\"" + DDLMonth + "\",\"" + DDLYear + "\")'  > <u> " + ShipQty + " </u> </td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + SCost + "</td>");
                            if (Showship == "1")
                            {
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >Shipped Qty</td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;'  onClick='OpenPopUp(\"" + CompanyID + "\",\"OTHER SALARY\",1,\"" + CompCode + "\",\"" + DDLMonth + "\",\"" + DDLYear + "\")' > <u> " + ShipQtyUnit + " </u> </td>");
                            }
                            else
                            {
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            }


                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + CTotal2 + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;'  onClick='OpenPopUp(\"" + CompanyID + "\",\"OTHER SALARY\",1,\"\",\"" + DDLMonthCompare + "\",\"" + DDLYearCompare + "\")'  > <u> " + ShipQty2 + " </u> </td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + SCost2 + "</td>");
                            if (Showship == "1")
                            {
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >Ship Qty</td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' onClick='OpenPopUp(\"" + CompanyID + "\",\"OTHER SALARY\",1,\"" + CompCode2 + "\",\"" + DDLMonthCompare + "\",\"" + DDLYearCompare + "\")'> <u> " + ShipQtyUnit2 + " </u></td>");
                            }
                            else
                            {
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            }
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            ReportString.Append(" </tr>");

                            if (Fincount == 1)
                            {
                                ReportString.Append(" <tr> ");
                                ReportString.Append(" <td align='left' valign='top' ></td>");
                                ReportString.Append(" <td align='left' valign='top' style='text-align:left' > </td>");
                                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >FINISHING FIXED</td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + FinCost + "</td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");

                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + FinCost2 + "</td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                                ReportString.Append(" </tr>");
                                Per_PCS = Per_PCS + SCost + FinCost;
                                Per_PCS2 = Per_PCS2 + SCost2 + FinCost2;
                            }
                            else
                            {
                                Per_PCS = Per_PCS + SCost;
                                Per_PCS2 = Per_PCS2 + SCost2;
                            }


                            ReportString.Append(" <tr style='border-bottom: solid 2px #000000' > ");
                            ReportString.Append(" <td align='left' valign='top' ></td>");
                            ReportString.Append(" <td align='left' valign='top' style='text-align:left' > </td>");
                            ReportString.Append(" <td align='left' valign='top' style='text-align:left;font-weight: bold;' >TOTAL</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Per_PCS + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(AvgSellingPrice / AvgSellingPriceCount, 0) + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(((Per_PCS * 100) / Math.Round(AvgSellingPrice / AvgSellingPriceCount, 0)), 0) + "%</td>");

                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Per_PCS2 + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(AvgSellingPrice2 / AvgSellingPriceCount2, 0) + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(((Per_PCS2 * 100) / Math.Round(AvgSellingPrice2 / AvgSellingPriceCount2, 0)), 0) + "%</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >"
                                + Math.Abs(Math.Round(((Per_PCS * 100) / Math.Round(AvgSellingPrice / AvgSellingPriceCount, 0)), 0) - Math.Round(((Per_PCS2 * 100) / Math.Round(AvgSellingPrice2 / AvgSellingPriceCount2, 0)), 0))
                                + "</td>");
                            ReportString.Append(" </tr>");

                            //ReportString.Append(" <tr  style='border-bottom: solid 2px #000000' > ");
                            //ReportString.Append(" <td align='left' valign='top' ></td>");
                            //ReportString.Append(" <td align='left' valign='top' style='text-align:left' > </td>");
                            //ReportString.Append(" <td align='left' valign='top' style='text-align:left' >O/H</td>");
                            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >20</td>");
                            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");

                            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >20</td>");
                            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");

                            //ReportString.Append(" </tr>");
                        }
                        else
                        {
                            ReportString.Append(" <tr  style='border-bottom: solid 2px #000000' > ");
                            ReportString.Append(" <td align='left' valign='top' ></td>");
                            ReportString.Append(" <td align='left' valign='top' style='text-align:left;font-weight: bold;' > </td>");
                            ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Total.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Qty.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Per_PCS.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(AvgSellingPrice / AvgSellingPriceCount, 0) + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(((Per_PCS * 100) / Math.Round(AvgSellingPrice / AvgSellingPriceCount, 0)), 0) + "%</td>");


                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Total2.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Qty2.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Per_PCS2.ToString() + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(AvgSellingPrice2 / AvgSellingPriceCount2, 0) + "</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(((Per_PCS2 * 100) / Math.Round(AvgSellingPrice2 / AvgSellingPriceCount2, 0)), 0) + "%</td>");
                            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >"
                                + Math.Abs(Math.Round(((Per_PCS * 100) / Math.Round(AvgSellingPrice / AvgSellingPriceCount, 0)), 0) - Math.Round(((Per_PCS2 * 100) / Math.Round(AvgSellingPrice2 / AvgSellingPriceCount2, 0)), 0))
                                + "</td>");
                            ReportString.Append(" </tr>");

                        }
                        Earning = 0;
                        OT_amount = 0;
                        Employer_PF = 0;
                        Employer_ESI = 0;
                        Total = 0;
                        //   OverHead = 0;
                        //  GTotal = 0;
                        Qty = 0;
                        Per_PCS = 0;
                        AVG_COST = 0;
                        AvgSellingPrice = 0;
                        count = 0;
                        AvgSellingPriceCount = 0;
                        Bonus = 0;
                        Fincount = 0;
                        CompanyID = 0;


                        Earning2 = 0;
                        OT_amount2 = 0;
                        Employer_PF2 = 0;
                        Employer_ESI2 = 0;
                        Total2 = 0;
                        //  OverHead2 = 0;
                        //  GTotal2 = 0;
                        Qty2 = 0;
                        Per_PCS2 = 0;
                        AVG_COST2 = 0;
                        AvgSellingPrice2 = 0;
                        count2 = 0;
                        AvgSellingPriceCount2 = 0;
                        Bonus2 = 0;
                        //  Fincount2 = 0;
                        CompanyID2 = 0;
                    }
                    Group = row["Location_name"].ToString();
                }


                Earning += row["Total_Earning"].ToString() == "" ? 0 : double.Parse(row["Total_Earning"].ToString());
                OT_amount += row["OT_amount"].ToString() == "" ? 0 : double.Parse(row["OT_amount"].ToString());
                Employer_PF += row["Employer_PF"].ToString() == "" ? 0 : double.Parse(row["Employer_PF"].ToString());
                Employer_ESI += row["Employer_ESI"].ToString() == "" ? 0 : double.Parse(row["Employer_ESI"].ToString());
                Total += row["Total"].ToString() == "" ? 0 : double.Parse(row["Total"].ToString());
                Qty += row["Qty"].ToString() == "" ? 0 : double.Parse(row["Qty"].ToString());
                Per_PCS += row["Per_PCS"].ToString() == "" ? 0 : double.Parse(row["Per_PCS"].ToString());
                AVG_COST += row["AVG_COST"].ToString() == "" ? 0 : double.Parse(row["AVG_COST"].ToString());
                AvgSellingPrice += row["AvgSellingPrice"].ToString() == "" ? 0 : double.Parse(row["AvgSellingPrice"].ToString());
                Bonus += row["Bonus"].ToString() == "" ? 0 : double.Parse(row["Bonus"].ToString());


                Earning2 += row["Total_Earning2"].ToString() == "" ? 0 : double.Parse(row["Total_Earning2"].ToString());
                OT_amount2 += row["OT_amount2"].ToString() == "" ? 0 : double.Parse(row["OT_amount2"].ToString());
                Employer_PF2 += row["Employer_PF2"].ToString() == "" ? 0 : double.Parse(row["Employer_PF2"].ToString());
                Employer_ESI2 += row["Employer_ESI2"].ToString() == "" ? 0 : double.Parse(row["Employer_ESI2"].ToString());
                Total2 += row["Total2"].ToString() == "" ? 0 : double.Parse(row["Total2"].ToString());
                Qty2 += row["Qty2"].ToString() == "" ? 0 : double.Parse(row["Qty2"].ToString());
                Per_PCS2 += row["Per_PCS2"].ToString() == "" ? 0 : double.Parse(row["Per_PCS2"].ToString());
                AVG_COST2 += row["AVG_COST2"].ToString() == "" ? 0 : double.Parse(row["AVG_COST2"].ToString());
                AvgSellingPrice2 += row["AvgSellingPrice2"].ToString() == "" ? 0 : double.Parse(row["AvgSellingPrice2"].ToString());
                Bonus2 += row["Bonus2"].ToString() == "" ? 0 : double.Parse(row["Bonus2"].ToString());



                if (row["AvgSellingPrice"].ToString() != "" && row["AvgSellingPrice"].ToString() != "0")
                    AvgSellingPriceCount++;

                C_Total_Earning = row["C_Total_Earning"].ToString() == "" ? 0 : double.Parse(row["C_Total_Earning"].ToString());
                C_OT_Amount = row["C_OT_Amount"].ToString() == "" ? 0 : double.Parse(row["C_OT_Amount"].ToString());
                C_Employer_PF = row["C_Employer_PF"].ToString() == "" ? 0 : double.Parse(row["C_Employer_PF"].ToString());
                C_Employer_ESI = row["C_Employer_ESI"].ToString() == "" ? 0 : double.Parse(row["C_Employer_ESI"].ToString());
                CTotal = row["CTotal"].ToString() == "" ? 0 : double.Parse(row["CTotal"].ToString());
                ShipQty = row["ShipQty"].ToString() == "" ? 0 : double.Parse(row["ShipQty"].ToString());
                SCost = row["SCost"].ToString() == "" ? 0 : double.Parse(row["SCost"].ToString());
                C_Bonus = row["C_Bonus"].ToString() == "" ? 0 : double.Parse(row["C_Bonus"].ToString());


                if (row["AvgSellingPrice2"].ToString() != "" && row["AvgSellingPrice2"].ToString() != "0")
                    AvgSellingPriceCount2++;

                C_Total_Earning2 = row["C_Total_Earning2"].ToString() == "" ? 0 : double.Parse(row["C_Total_Earning2"].ToString());
                C_OT_Amount2 = row["C_OT_Amount2"].ToString() == "" ? 0 : double.Parse(row["C_OT_Amount2"].ToString());
                C_Employer_PF2 = row["C_Employer_PF2"].ToString() == "" ? 0 : double.Parse(row["C_Employer_PF2"].ToString());
                C_Employer_ESI2 = row["C_Employer_ESI2"].ToString() == "" ? 0 : double.Parse(row["C_Employer_ESI2"].ToString());
                CTotal2 = row["CTotal2"].ToString() == "" ? 0 : double.Parse(row["CTotal2"].ToString());
                ShipQty2 = row["ShipQty2"].ToString() == "" ? 0 : double.Parse(row["ShipQty2"].ToString());
                SCost2 = row["SCost2"].ToString() == "" ? 0 : double.Parse(row["SCost2"].ToString());
                C_Bonus2 = row["C_Bonus2"].ToString() == "" ? 0 : double.Parse(row["C_Bonus2"].ToString());

                ShipQtyUnit = row["ShipQtyUnit1"].ToString() == "" ? 0 : double.Parse(row["ShipQtyUnit1"].ToString());
                ShipQtyUnit2 = row["ShipQtyUnit2"].ToString() == "" ? 0 : double.Parse(row["ShipQtyUnit2"].ToString());

                CompCode = row["CompCode"].ToString();
                CompCode2 = row["CompCode2"].ToString();

                CompanyID = row["CompanyID"].ToString() == "" ? 0 : double.Parse(row["CompanyID"].ToString());
                FinCost = row["FinCost"].ToString() == "" ? 0 : double.Parse(row["FinCost"].ToString());
                FinCost2 = row["FinCost2"].ToString() == "" ? 0 : double.Parse(row["FinCost2"].ToString());
                Cost1 = row["Sewing Cost %"].ToString() == "" ? 0 : double.Parse(row["Sewing Cost %"].ToString());
                Cost2 = row["Sewing Cost %2"].ToString() == "" ? 0 : double.Parse(row["Sewing Cost %2"].ToString());

                if (row["Depatment"].ToString() == "FINISHING")
                    Fincount = 1;

                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='left' valign='top' >" + ++count + "</td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >  " + row["Location_name"].ToString() + " </td>");
                if (chkDept == "1")
                    ReportString.Append(" <td align='left' valign='top' style='text-align:left'  > " + row["Depatment"].ToString() + " </td>");
                if (row["Depatment"].ToString().Contains("1") || row["Depatment"].ToString() == "OTHER COST")
                    ReportString.Append(" <td align='right' valign='top' style='text-align:right' onClick='OpenPopUp(\"" + CompanyID + "\",\"" + row["Depatment"].ToString() + "\",4,\"" + CompCode + "\",\"" + DDLMonth + "\",\"" + DDLYear + "\")' > <u> " + row["Total"].ToString() + " </u></td>");
                else
                    ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Total"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' onClick='OpenPopUp(\"" + CompanyID + "\",\"" + row["Depatment"].ToString() + "\",2,\"" + CompCode + "\",\"" + DDLMonth + "\",\"" + DDLYear + "\")' > <u> " + row["Qty"].ToString() + " </u></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Per_PCS"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' onClick='OpenPopUp(\"" + CompanyID + "\",\"" + row["Depatment"].ToString() + "\",3,\"" + CompCode + "\",\"" + DDLMonth + "\",\"" + DDLYear + "\")' > <u> " + row["AvgSellingPrice"].ToString() + " </u></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Cost1 + "</td>");



                //ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Total2"].ToString() + "</td>");
                if (row["Depatment"].ToString().Contains("1") || row["Depatment"].ToString() == "OTHER COST")
                    ReportString.Append(" <td align='right' valign='top' style='text-align:right' onClick='OpenPopUp(\"" + CompanyID + "\",\"" + row["Depatment"].ToString() + "\",4,\"" + CompCode2 + "\",\"" + DDLMonthCompare + "\",\"" + DDLYearCompare + "\")' > <u> " + row["Total2"].ToString() + " </u></td>");
                else
                    ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Total2"].ToString() + "</td>");
                //ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Qty2"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' onClick='OpenPopUp(\"" + CompanyID + "\",\"" + row["Depatment"].ToString() + "\",2,\"" + CompCode2 + "\",\"" + DDLMonthCompare + "\",\"" + DDLYearCompare + "\")' > <u> " + row["Qty2"].ToString() + " </u></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Per_PCS2"].ToString() + "</td>");
                //ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["AvgSellingPrice2"].ToString() + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' onClick='OpenPopUp(\"" + CompanyID + "\",\"" + row["Depatment"].ToString() + "\",3,\"" + CompCode2 + "\",\"" + DDLMonthCompare + "\",\"" + DDLYearCompare + "\")' > <u> " + row["AvgSellingPrice2"].ToString() + " </u></td>");

                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Cost2 + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + Math.Abs(Cost1 - Cost2) + "</td>");
                ReportString.Append(" </tr>");

            }
        }


        if (ShipQty != 0)
        {
            ReportString.Append(" <tr> ");
            ReportString.Append(" <td align='left' valign='top' ></td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:left;font-weight: bold;' > </td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");

            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Total.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");//" + Qty.ToString() + "
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Per_PCS.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");


            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Total2.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");//" + Qty2.ToString() + "
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Per_PCS2.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            ReportString.Append(" </tr> ");

            ReportString.Append(" <tr> ");
            ReportString.Append(" <td align='left' valign='top' ></td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:left' > </td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:left'  onClick='OpenPopUp(\"" + CompanyID + "\",\"OTHER SALARY\",0,\"\",\"" + DDLMonth + "\",\"" + DDLYear + "\")' ><u> STAFF SALARY </u></td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + CTotal + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' onClick='OpenPopUp(\"" + CompanyID + "\",\"OTHER SALARY\",1,\"\",\"" + DDLMonth + "\",\"" + DDLYear + "\")'  > <u> " + ShipQty + "  </u> </td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + SCost + "</td>");
            if (Showship == "1")
            {
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >Shipped Qty</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' onClick='OpenPopUp(\"" + CompanyID + "\",\"OTHER SALARY\",1,\"" + CompCode + "\",\"" + DDLMonth + "\",\"" + DDLYear + "\")'> <u> " + ShipQtyUnit + " </u></td>");
            }
            else
            {
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            }

            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + CTotal2 + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' onClick='OpenPopUp(\"" + CompanyID + "\",\"OTHER SALARY\",1,\"\",\"" + DDLMonthCompare + "\",\"" + DDLYearCompare + "\")'  > <u> " + ShipQty2 + "  </u> </td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + SCost2 + "</td>");
            if (Showship == "1")
            {
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >Ship Qty</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' onClick='OpenPopUp(\"" + CompanyID + "\",\"OTHER SALARY\",1,\"" + CompCode2 + "\",\"" + DDLMonthCompare + "\",\"" + DDLYearCompare + "\")'> <u> " + ShipQtyUnit2 + " </u></td>");
            }
            else
            {
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            }
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            ReportString.Append(" </tr>");

            ReportString.Append(" </tr>");
            if (Fincount == 1)
            {
                ReportString.Append(" <tr> ");
                ReportString.Append(" <td align='left' valign='top' ></td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' > </td>");
                ReportString.Append(" <td align='left' valign='top' style='text-align:left' >FINISHING FIXED</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + FinCost + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");

                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + FinCost2 + "</td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
                ReportString.Append(" </tr>");
                Per_PCS = Per_PCS + SCost + FinCost;
                Per_PCS2 = Per_PCS2 + SCost2 + FinCost2;
            }
            else
            {
                Per_PCS = Per_PCS + SCost;
                Per_PCS2 = Per_PCS2 + SCost2;
            }

            ReportString.Append(" <tr  style='border-bottom: solid 2px #000000'> ");
            ReportString.Append(" <td align='left' valign='top' ></td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:left' > </td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:left;font-weight: bold;' >TOTAL</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Per_PCS + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(AvgSellingPrice / AvgSellingPriceCount, 0) + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(((Per_PCS * 100) / Math.Round(AvgSellingPrice / AvgSellingPriceCount, 0)), 0) + "%</td>");

            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Per_PCS2 + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(AvgSellingPrice2 / AvgSellingPriceCount2, 0) + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(((Per_PCS2 * 100) / Math.Round(AvgSellingPrice2 / AvgSellingPriceCount2, 0)), 0) + "%</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >"
                + Math.Abs(Math.Round(((Per_PCS * 100) / Math.Round(AvgSellingPrice / AvgSellingPriceCount, 0)), 0) - Math.Round(((Per_PCS2 * 100) / Math.Round(AvgSellingPrice2 / AvgSellingPriceCount2, 0)), 0))
                + "</td>");
            ReportString.Append(" </tr>");

            //ReportString.Append(" <tr  style='border-bottom: solid 2px #000000' > ");
            //ReportString.Append(" <td align='left' valign='top' ></td>");
            //ReportString.Append(" <td align='left' valign='top' style='text-align:left' > </td>");
            //ReportString.Append(" <td align='left' valign='top' style='text-align:left' >O/H</td>");
            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >20</td>");
            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");

            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >20</td>");
            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");
            //ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' ></td>");

            //ReportString.Append(" </tr>");

        }
        else
        {
            ReportString.Append(" <tr  style='border-bottom: solid 2px #000000' > ");
            ReportString.Append(" <td align='left' valign='top' ></td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:left;font-weight: bold;' > </td>");
            ReportString.Append(" <td align='left' valign='top' style='text-align:left' ></td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Total.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Qty.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Per_PCS.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(AvgSellingPrice / AvgSellingPriceCount, 0) + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(((Per_PCS * 100) / Math.Round(AvgSellingPrice / AvgSellingPriceCount, 0)), 0) + "%</td>");

            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Total2.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Qty2.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Per_PCS2.ToString() + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(AvgSellingPrice2 / AvgSellingPriceCount2, 0) + "</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Math.Round(((Per_PCS2 * 100) / Math.Round(AvgSellingPrice2 / AvgSellingPriceCount2, 0)), 0) + "%</td>");
            ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >"
                + Math.Abs(Math.Round(((Per_PCS * 100) / Math.Round(AvgSellingPrice / AvgSellingPriceCount, 0)), 0) - Math.Round(((Per_PCS2 * 100) / Math.Round(AvgSellingPrice2 / AvgSellingPriceCount2, 0)), 0))
                + "</td>");
            ReportString.Append(" </tr>");
        }

        ReportString.Append(" </tbody></table>");

        return ReportString.ToString();
    }

    //public static string BindReportSummary(string ProdPremises, string FromDate)
    //{
    //    StringBuilder ReportString = new StringBuilder();
    //    string str = "";


    //    str = "Sp_AttSummaryDate '" + ProdPremises + "','" + FromDate + "'";
    //    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

    //    ReportString.Append(" <table id='MainTable' width='1180px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 10.2px Tahoma; border-collapse: collapse;'>");
    //    ReportString.Append(" <thead><tr><td align='center'  style='border: 2px solid ;font-size: 14px;' colspan=16>  <b style=''>  Report </b> <b> as on </b> " + FromDate + "</td></tr>");

    //    ReportString.Append(" <tr style='background-color: #c0c0c0; '>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;' rowspan=2 ></td>");
    //    ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;' rowspan=2 >Location</td>");
    //    ReportString.Append(" <td align='Center' valign='top' style='font-weight: bold;' Colspan=3  >Upto 2 Hrs</td>");
    //    ReportString.Append(" <td align='Center' valign='top' style='font-weight: bold;' Colspan=3  >Above 2 Hrs</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;' rowspan=2>Total Amount</td>");
    //    ReportString.Append(" </tr>");

    //    ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");

    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Emp</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Hrs</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Amount</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Emp</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Hrs</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Amount</td>");

    //    ReportString.Append(" </tr> </thead> <tbody>");

    //    if (dt.Rows.Count > 0)
    //    {
    //        int count = 1;

    //        float Upto2Emp = 0;
    //        float Upto2Hrs = 0;
    //        float Upto2Amount = 0;
    //        float Above2Emp = 0;
    //        float Above2Hrs = 0;
    //        float Above2Amount = 0;
    //        float Amount = 0;

    //        float TotalUpto2Emp = 0;
    //        float TotalUpto2Hrs = 0;
    //        float TotalUpto2Amount = 0;
    //        float TotalAbove2Emp = 0;
    //        float TotalAbove2Hrs = 0;
    //        float TotalAbove2Amount = 0;
    //        float TotalAmount = 0;

    //        string CompanyName = "";
    //        foreach (DataRow row in dt.Rows)
    //        {
    //            if (CompanyName != row["CompanyName"].ToString())
    //            {
    //                count = 1;

    //                if (CompanyName != "")
    //                {
    //                    ReportString.Append(" <tr> ");
    //                    ReportString.Append(" <td align='left' valign='top' ></td>");
    //                    ReportString.Append(" <td align='left' valign='top' style='text-align:left;font-weight: bold;' > Total </td>");
    //                    ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Upto2Emp.ToString("###") + "</td>");
    //                    ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Upto2Hrs.ToString("###.##") + "</td>");
    //                    ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Upto2Amount.ToString("###.##") + "</td>");
    //                    ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Above2Emp.ToString("###") + "</td>");
    //                    ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Above2Hrs.ToString("###.##") + "</td>");
    //                    ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Above2Amount.ToString("###.##") + "</td>");
    //                    ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Amount.ToString("###.##") + "</td>");
    //                    ReportString.Append(" </tr>");
    //                }

    //                CompanyName = row["CompanyName"].ToString();

    //                Upto2Emp = 0;
    //                Upto2Hrs = 0;
    //                Upto2Amount = 0;
    //                Above2Emp = 0;
    //                Above2Hrs = 0;
    //                Above2Amount = 0;
    //                Amount = 0;

    //                ReportString.Append(" <tr style=' border-bottom: solid 2px #000000; border-Top: solid 2px #000000'> ");
    //                ReportString.Append(" <td align='left' valign='top' ></td>");
    //                ReportString.Append(" <td align='left' valign='top' style='text-align:left;font-weight: bold;' Colspan=8 >" + CompanyName + "</td>");
    //                ReportString.Append(" </tr>");
    //            }

    //            Upto2Emp += row["Upto 2 Emp"].ToString() == "" ? 0 : float.Parse(row["Upto 2 Emp"].ToString());
    //            Upto2Hrs += row["Upto 2 Hrs"].ToString() == "" ? 0 : float.Parse(row["Upto 2 Hrs"].ToString());
    //            Upto2Amount += row["Upto 2 Amount"].ToString() == "" ? 0 : float.Parse(row["Upto 2 Amount"].ToString());
    //            Above2Emp += row["Above 2 Emp"].ToString() == "" ? 0 : float.Parse(row["Above 2 Emp"].ToString());
    //            Above2Hrs += row["Above 2 Hrs"].ToString() == "" ? 0 : float.Parse(row["Above 2 Hrs"].ToString());
    //            Above2Amount += row["Above 2 Amount"].ToString() == "" ? 0 : float.Parse(row["Above 2 Amount"].ToString());
    //            Amount += row["TotalAmount"].ToString() == "" ? 0 : float.Parse(row["TotalAmount"].ToString());

    //            TotalUpto2Emp += Upto2Emp;
    //            TotalUpto2Hrs += Upto2Hrs;
    //            TotalUpto2Amount += Upto2Amount;
    //            TotalAbove2Emp += Above2Emp;
    //            TotalAbove2Hrs += Above2Hrs;
    //            TotalAbove2Amount += Above2Amount;
    //            TotalAmount += Amount;

    //            ReportString.Append(" <tr> ");
    //            ReportString.Append(" <td align='left' valign='top' >" + count++ + "</td>");
    //            ReportString.Append(" <td align='left' valign='top' style='text-align:left' onClick='OpenPopUp(\"" + row["ProdPremises"].ToString() + "\")' > <u>" + row["Location"].ToString() + " </u></td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Upto 2 Emp"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Upto 2 Hrs"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Upto 2 Amount"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Above 2 Emp"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Above 2 Hrs"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Above 2 Amount"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["TotalAmount"].ToString() + "</td>");
    //            ReportString.Append(" </tr>");
    //        }

    //        ReportString.Append(" <tr> ");
    //        ReportString.Append(" <td align='left' valign='top' ></td>");
    //        ReportString.Append(" <td align='left' valign='top' style='text-align:left;font-weight: bold;' > Total </td>");
    //        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Upto2Emp.ToString("###") + "</td>");
    //        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Upto2Hrs.ToString("###.##") + "</td>");
    //        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Upto2Amount.ToString("###.##") + "</td>");
    //        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Above2Emp.ToString("###") + "</td>");
    //        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Above2Hrs.ToString("###.##") + "</td>");
    //        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Above2Amount.ToString("###.##") + "</td>");
    //        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;' >" + Amount.ToString("###.##") + "</td>");
    //        ReportString.Append(" </tr>");

    //        ReportString.Append(" <tr> ");
    //        ReportString.Append(" <td align='left' valign='top' ></td>");
    //        ReportString.Append(" <td align='left' valign='top' style='text-align:left;font-weight: bold;' > Grand Total </td>");
    //        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;'>" + TotalUpto2Emp.ToString("###") + "</td>");
    //        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;'>" + TotalUpto2Hrs.ToString("###.##") + "</td>");
    //        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;'>" + TotalUpto2Amount.ToString("###.##") + "</td>");
    //        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;'>" + TotalAbove2Emp.ToString("###") + "</td>");
    //        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;'>" + TotalAbove2Hrs.ToString("###.##") + "</td>");
    //        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;'>" + TotalAbove2Amount.ToString("###.##") + "</td>");
    //        ReportString.Append(" <td align='right' valign='top' style='text-align:right;font-weight: bold;'>" + TotalAmount.ToString("###.##") + "</td>");
    //        ReportString.Append(" </tr>");

    //    }

    //    ReportString.Append(" </tbody></table>");
    //    return ReportString.ToString();
    //}

    //public static string BindReportDetail(string ProdPremises, string FromDate, string ToDate, string Compcode, string LoginName, string Status, string EmpCode, string chkAll, string ReportType)
    //{
    //    StringBuilder ReportString = new StringBuilder();
    //    string str = "";

    //    str = "Sp_AttDate '" + ProdPremises + "','" + FromDate + "','" + ToDate + "','','" + LoginName + "','" + LoginName + "','" + Status + "','" + EmpCode + "','" + chkAll + "'," + ReportType + "";
    //    DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
    //    DataTable dt = ds.Tables[0];

    //    ReportString.Append(" <table id='MainTable' width='1180px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 10.2px Tahoma; border-collapse: collapse;'>");
    //    ReportString.Append(" <thead><tr><td align='center'  style='border: 2px solid ;font-size: 14px;' colspan=16>  <b style=''>  Report (" + ProdPremises + ") </b> <b> as on </b> " + FromDate + "</td></tr>");

    //    ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'></td>");
    //    ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'>Department</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Strength</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Present</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H1</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H2</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H3</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H4</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H5</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H6</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H7</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H8</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H9</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>>= 10</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>TOTAL PERSONS</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>TOTAL HRS</td>");
    //    ReportString.Append(" </tr> </thead> <tbody>");

    //    if (dt.Rows.Count > 0)
    //    {
    //        int count = 1;
    //        foreach (DataRow row in dt.Rows)
    //        {
    //            ReportString.Append(" <tr> ");
    //            ReportString.Append(" <td align='left' valign='top' >" + count++ + "</td>");
    //            ReportString.Append(" <td align='left' valign='top' style='text-align:left' onClick='OpenPopUp(\"" + row["DEPARTMENT_NAME"].ToString() + "\")' > <u>" + row["DEPARTMENT_NAME"].ToString() + " </u></td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Strength"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["PresentValue"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["1"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["2"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["3"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["4"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["5"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["6"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["7"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["8"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["9"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["HRS >= 10"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["TOT (OT) PERSONS"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["TOT (OT) HRS"].ToString() + "</td>");
    //            ReportString.Append(" </tr>");
    //        }

    //        ReportString.Append(" <tr> ");
    //        ReportString.Append(" <td valign='top' ></td>");
    //        ReportString.Append(" <td valign='top' style='text-align:left' > Total </td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum(Strength)", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum(PresentValue)", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([1])", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([2])", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([3])", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([4])", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([5])", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([6])", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([7])", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([8])", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([9])", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([HRS >= 10])", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([TOT (OT) PERSONS])", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([TOT (OT) HRS])", "").ToString() + "</td>");
    //        ReportString.Append(" </tr>");
    //    }
    //    ReportString.Append(" </tbody></table>");

    //    if (ds.Tables[1].Rows.Count > 0)
    //        ReportString.Append("@*" + ds.Tables[1].Rows[0]["Cnt"]);

    //    return ReportString.ToString();
    //}

    //public static string BindReportGroupDate(string ProdPremises, string FromDate, string ToDate, string Compcode, string LoginName, string Status, string EmpCode, string chkAll, string ReportType)
    //{
    //    StringBuilder ReportString = new StringBuilder();
    //    string str = "";

    //    str = "Sp_AttDate '" + ProdPremises + "','" + FromDate + "','" + ToDate + "','','" + LoginName + "','" + LoginName + "','" + Status + "','" + EmpCode + "','" + chkAll + "'," + ReportType + "";
    //    DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
    //    DataTable dt = ds.Tables[0];

    //    string strHead = "";

    //    if (EmpCode != "")
    //        strHead = " " + EmpCode + " ( " + ds.Tables[1].Rows[0]["EmployeeName"].ToString() + " )";

    //    ReportString.Append(" <table id='MainTable' width='1180px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 10.2px Tahoma; border-collapse: collapse;'>");
    //    ReportString.Append(" <thead><tr><td align='center'  style='border: 2px solid ;font-size: 14px;' colspan=16>  <b style=''>  Report (" + ProdPremises + ") </b> <b> as on </b> " + FromDate + "</td></tr>");

    //    ReportString.Append(" <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'></td>");
    //    ReportString.Append(" <td align='Left' valign='top' style='font-weight: bold;'>Department</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Strength</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>Present</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H1</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H2</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H3</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H4</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H5</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H6</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H7</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H8</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>H9</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>>= 10</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>TOTAL PERSONS</td>");
    //    ReportString.Append(" <td align='Right' valign='top' style='font-weight: bold;'>TOTAL HRS</td>");
    //    ReportString.Append(" </tr> </thead> <tbody>");

    //    if (dt.Rows.Count > 0)
    //    {
    //        int count = 1;
    //        string DEPARTMENT_NAME = "";
    //        foreach (DataRow row in dt.Rows)
    //        {

    //            if (DEPARTMENT_NAME != row["DEPARTMENT_NAME"].ToString())
    //            {
    //                count = 1;
    //                ReportString.Append(" <tr> ");
    //                ReportString.Append(" <td Colspan=16  style='font-weight: bold;'> ");
    //                ReportString.Append(row["DEPARTMENT_NAME"].ToString() + strHead);
    //                ReportString.Append(" </td> ");
    //                ReportString.Append(" </tr> ");
    //                DEPARTMENT_NAME = row["DEPARTMENT_NAME"].ToString();
    //            }

    //            DEPARTMENT_NAME = row["DEPARTMENT_NAME"].ToString();
    //            ReportString.Append(" <tr> ");
    //            ReportString.Append(" <td align='left' valign='top' >" + count++ + "</td>");
    //            ReportString.Append(" <td align='left' valign='top' style='text-align:left' onClick='OpenDatePopUp(\"" + Convert.ToDateTime(row["DateOffice"]).ToString("dd-MMM-yyyy") + "\")' > <u>" + Convert.ToDateTime(row["DateOffice"]).ToString("dd-MMM-yyyy") + " </u></td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["Strength"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["PresentValue"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["1"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["2"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["3"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["4"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["5"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["6"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["7"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["8"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["9"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["HRS >= 10"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["TOT (OT) PERSONS"].ToString() + "</td>");
    //            ReportString.Append(" <td align='right' valign='top' style='text-align:right' >" + row["TOT (OT) HRS"].ToString() + "</td>");
    //            ReportString.Append(" </tr>");
    //        }

    //        ReportString.Append(" <tr> ");
    //        ReportString.Append(" <td valign='top' ></td>");
    //        ReportString.Append(" <td valign='top' style='text-align:left' > Total </td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum(Strength)", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum(PresentValue)", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([1])", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([2])", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([3])", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([4])", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([5])", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([6])", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([7])", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([8])", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([9])", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([HRS >= 10])", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([TOT (OT) PERSONS])", "").ToString() + "</td>");
    //        ReportString.Append(" <td valign='top' style='font-weight: bold;text-align:right' >" + dt.Compute("Sum([TOT (OT) HRS])", "").ToString() + "</td>");
    //        ReportString.Append(" </tr>");
    //    }
    //    ReportString.Append(" </tbody></table>");

    //    if (ds.Tables[1].Rows.Count > 0)
    //        ReportString.Append("@*" + ds.Tables[1].Rows[0]["Cnt"]);

    //    return ReportString.ToString();
    //}

    //[WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    //public static string Login(string Username, string Password)
    //{
    //    string Lastchar = Password.Substring(Password.Length - 1, 1);

    //    string ret = "1";
    //    if (Lastchar == "*")
    //    {
    //        ret = "2";
    //        Password = Password.Substring(0, Password.Length - 1);
    //    }

    //    Globle a = new Globle();
    //    DataTable dt = CommonFunction.GetLoginDtls(Username, Username.ToUpper() == "AJAYGUPTA" ? a.Encrypt(Password) : Password);

    //    if (dt.Rows.Count == 0)
    //        ret = "0";

    //    return ret;
    //}

    #endregion
    #region Set Permission
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Permission[] GetPermission(string LoginName)
    {
        GGWebService WService = new GGWebService();
        DataTable dt = new DataTable();
        List<Permission> details = new List<Permission>();
        Permission Permision = new Permission();
        dt = WService.GetPermissions("ProductionAttendance", LoginName);

        DataView Dv = dt.DefaultView;

        Dv.RowFilter = " PermissionName = 'FABRIC' ";
        Permision.Fabric = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = "PermissionName = 'FABRICDetail' ";
        Permision.Detail = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = "PermissionName = 'ExportExcel' ";
        Permision.Excel = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = "PermissionName = 'ACCESSORY' ";
        Permision.Accessory = Dv.Count == 0 ? "0" : "1";

        dt = WService.GetPermissions("OCR", LoginName);

        Dv = dt.DefaultView;


        Dv.RowFilter = " PermissionName = 'FABRICUPDATION' ";
        Permision.FabricLeftOver = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = " PermissionName = 'ACCESSORYUPDATION' ";
        Permision.AccLeftOver = Dv.Count == 0 ? "0" : "1";

        details.Add(Permision);

        return details.ToArray();
    }

    public class Permission
    {
        public string Fabric { get; set; }
        public string Accessory { get; set; }
        public string Excel { get; set; }
        public string Detail { get; set; }
        public string FabricLeftOver { get; set; }
        public string AccLeftOver { get; set; }

    }
    #endregion
    #region get key No styleWise
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetKeyNoStyleWise(string StyleNo)
    {
        StyleNo = StyleNo.Trim();

        string KeyString = string.Empty;
        string str = string.Empty;
        str = " Select  (Select EO.Key_NUmber +','   	 FROM    EXPORT_ORDER  EO 	 LEFT  JOIN   STYLE S ON EO.STYLE = S.id  ";
        str += " where S.STYLENO Like '" + StyleNo + "%' and KEY_NUMBER not like '%SO%' and KEY_NUMBER not like '%JO%'";
        str += " Group By  EO.Key_NUmber  for xml path('')) as Key_Number";

        KeyString = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();


        return KeyString;
    }

    #endregion
    #region Export in Excel
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ExportData(string Key_number, string MatType, string Type)
    {
        string str_CompCode = string.Empty;
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[6];
            paramsToStore[0] = new SqlParameter("@Premises", SqlDbType.VarChar);
            paramsToStore[0].Value = "";
            paramsToStore[1] = new SqlParameter("@FromDate", SqlDbType.VarChar);
            paramsToStore[1].Value = "";
            paramsToStore[2] = new SqlParameter("@ToDate", SqlDbType.VarChar);
            paramsToStore[2].Value = "";
            paramsToStore[3] = new SqlParameter("@ChallanType", SqlDbType.VarChar);
            paramsToStore[3].Value = "";
            paramsToStore[4] = new SqlParameter("@MatType", SqlDbType.VarChar);
            paramsToStore[4].Value = MatType;

            paramsToStore[5] = new SqlParameter("@KeyNumber", SqlDbType.VarChar);
            paramsToStore[5].Value = Key_number;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure
                , "Sp_GSTCheckListReport", paramsToStore).Tables[0];
        }
        catch
        {
        }


        string Strrep = "";
        if (Type == "0")
            Strrep = CreateFabricReport(dt, MatType, "", "");
        else
            Strrep = CreateProdSummaryReport(dt, MatType, "", "");

        return Strrep;
    }
    public static string CreateFabricReport(DataTable dt, string MatType, string FromDate, string ToDate)
    {
        StringBuilder StrRep = new StringBuilder();


        StrRep.Append("<table id='tblReport'  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");

        int Colspan = 19;
        string ItemType = "Production";
        if (MatType == "F")
        {
            Colspan = 21;
            ItemType = "Fabric";
        }

        if (MatType == "A")
        {
            Colspan = 20;
            ItemType = "Accessory";
        }

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;' colspan=2>" + ItemType + "</td>");
        StrRep.Append("<td style='text-align:Center;vertical-align:top;font-weight:bold;font-size:16px;' Colspan=" + Colspan + "> CHECK LIST </td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>" + FromDate + " - " + ToDate + "</td>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>Sr No.</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>Unit</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:125px'>Challan No. </td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:70px'>Challan Date</td>");
        StrRep.Append("<td rowspan=2 style='text-align:center;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:160px'>Vendor</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:110px'>Buyer</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:110px'>StyleNo</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>Key Number</td>");


        if (MatType != "P")
            StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:150px'>" + ItemType + "</td>");

        StrRep.Append("<td rowspan=2 style='text-align:center;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:" + (MatType == "P" ? 150 : 80) + "px'>Process Type</td>");

        if (MatType == "F")
            StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>Process</td>");

        StrRep.Append("<td rowspan=2 style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Qty</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>UOM</td>");
        StrRep.Append("<td rowspan=2 style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Rate</td>");
        StrRep.Append("<td rowspan=2 style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Value</td>");
        StrRep.Append("<td colspan=2 style='text-align:Center;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>CGST</td>");
        StrRep.Append("<td colspan=2 style='text-align:Center;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>SGST</td>");
        StrRep.Append("<td colspan=2 style='text-align:Center;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>IGST</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:80px'>Tax Invoice No.</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:80px'>Tax Invoice Dt</td>");
        StrRep.Append("<td rowspan=2 style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:250px'>GST Inv No.</td>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Per</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Value</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Per</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Value</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Per</td>");
        StrRep.Append("<td style='text-align:right;vertical-align:top;font-weight:bold;font-size:11px;padding-right:2px;'>Value</td>");
        StrRep.Append("</tr>");

        float Qty = 0;
        float Value = 0;
        float CGSTValue = 0;
        float SGSTValue = 0;
        float IGSTValue = 0;

        float TotalQty = 0;
        float TotalValue = 0;
        float TotalCGSTValue = 0;
        float TotalSGSTValue = 0;
        float TotalIGSTValue = 0;


        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr style=''>");

            StrRep.Append("<td  style='text-align:center;font-size:11px;padding-left:2px;'>" + (i + 1) + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["N_CompCode"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Challanno"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["ChallanDt"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Vendor"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Buyer"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["StyleNo"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Key_number"].ToString() + "</td>");

            if (MatType == "F")
                StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Fabric"].ToString() + "</td>");
            if (MatType == "A")
                StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Accessory"].ToString() + "</td>");

            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Process_Type"].ToString() + "</td>");

            if (MatType == "F")
                StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Process"].ToString() + "</td>");

            Qty = dt.Rows[i]["Qty"].ToString() == "" ? 0 : float.Parse(dt.Rows[i]["Qty"].ToString());
            TotalQty += Qty;
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + Qty.ToString("#####.##") + "</td>");

            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["UOM"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + dt.Rows[i]["rate"].ToString() + "</td>");

            Value = dt.Rows[i]["Value"].ToString() == "" ? 0 : float.Parse(dt.Rows[i]["Value"].ToString());
            TotalValue += Value;
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + Value.ToString("####0.00") + "</td>");

            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + dt.Rows[i]["CGST_Per"].ToString() + "</td>");

            CGSTValue = dt.Rows[i]["CGST_VAlue"].ToString() == "" ? 0 : float.Parse(dt.Rows[i]["CGST_VAlue"].ToString());
            TotalCGSTValue += CGSTValue;
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;padding-left:2px;'>" + CGSTValue.ToString("####0.00") + "</td>");

            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;padding-left:2px;'>" + dt.Rows[i]["SGST_Per"].ToString() + "</td>");

            SGSTValue = dt.Rows[i]["SGST_VAlue"].ToString() == "" ? 0 : float.Parse(dt.Rows[i]["SGST_VAlue"].ToString());
            TotalSGSTValue += SGSTValue;
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;padding-left:2px;'>" + SGSTValue.ToString("####0.00") + "</td>");

            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;padding-left:2px;'>" + dt.Rows[i]["IGST_Per"].ToString() + "</td>");

            IGSTValue = dt.Rows[i]["IGST_VAlue"].ToString() == "" ? 0 : float.Parse(dt.Rows[i]["IGST_VAlue"].ToString());
            TotalIGSTValue += IGSTValue;
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;padding-left:2px;'>" + IGSTValue.ToString("####0.00") + "</td>");

            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Tax_Invoice_No"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Tax_Invoice_dt"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["InvNo"].ToString() + "</td>");

            StrRep.Append("</tr>");

        }

        StrRep.Append("<tr style='height:25px;'>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:10px;' colspan='" + (MatType == "F" ? 11 : (MatType == "P" ? 9 : 10)) + "'>Total :</td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:2px;'>" + TotalQty.ToString("######.##") + "</td>");

        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:10px;' colspan='2'></td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:2px;'>" + TotalValue.ToString("#####0.00") + "</td>");

        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:10px;' ></td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:2px;'>" + TotalCGSTValue.ToString("#####0.00") + "</td>");

        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:10px;' ></td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:2px;'>" + TotalSGSTValue.ToString("#####0.00") + "</td>");

        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:10px;' ></td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:2px;'>" + TotalIGSTValue.ToString("#####0.00") + "</td>");

        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:10px;' colspan='3'></td>");

        StrRep.Append("</tr>");

        StrRep.Append("</table>");

        return StrRep.ToString();
    }

    public static string CreateProdSummaryReport(DataTable dt, string MatType, string FromDate, string ToDate)
    {
        StringBuilder StrRep = new StringBuilder();


        StrRep.Append("<table id='tblReport'  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");

        int Colspan = 19;
        string ItemType = "Production";

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;' colspan=2>" + ItemType + "</td>");
        StrRep.Append("<td style='text-align:Center;vertical-align:top;font-weight:bold;font-size:16px;' Colspan=4> CHECK LIST SUMMARY </td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>" + FromDate + " - " + ToDate + "</td>");
        StrRep.Append("</tr>");

        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>Sr No.</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:110px'>Buyer</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:110px'>StyleNo</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>Key Number</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>Process</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>From</td>");
        StrRep.Append("<td style='text-align:center;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;min-width:160px'>To</td>");
        StrRep.Append("<td style='text-align:left;vertical-align:top;font-weight:bold;font-size:11px;padding-left:2px;'>UOM</td>");
        StrRep.Append("</tr>");

        float Qty = 0;
        float TotalQty = 0;

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            StrRep.Append("<tr style=''>");

            StrRep.Append("<td  style='text-align:center;font-size:11px;padding-left:2px;'>" + (i + 1) + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Buyer"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["StyleNo"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Key_number"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Process_Type"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["N_CompCode"].ToString() + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["Vendor"].ToString() + "</td>");
            Qty = dt.Rows[i]["Qty"].ToString() == "" ? 0 : float.Parse(dt.Rows[i]["Qty"].ToString());
            TotalQty += Qty;
            StrRep.Append("<td  style='text-align:right;font-size:11px;padding-right:2px;'>" + Qty.ToString("#####.##") + "</td>");
            StrRep.Append("<td  style='text-align:left;font-size:11px;padding-left:2px;'>" + dt.Rows[i]["UOM"].ToString() + "</td>");

            StrRep.Append("</tr>");

        }

        StrRep.Append("<tr style='height:25px;'>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:10px;' colspan='7'>Total :</td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:2px;'>" + TotalQty.ToString("######.##") + "</td>");
        StrRep.Append("<td  style='text-align:right;font-size:11px;font-weight:bold;padding-right:10px;'></td>");

        StrRep.Append("</tr>");

        StrRep.Append("</table>");

        return StrRep.ToString();
    }

    #endregion
    #region Bind Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CReqNo[] Bindpremises(string Type)
    {
        if (Type == "RC")
            Type = "R";
        else if (Type == "GI")
            Type = "G";
        else
            Type = "";

        DataTable dt = new DataTable();
        List<CReqNo> details = new List<CReqNo>();
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string str = "";

            if (Type == "")
            {
                str = " Select P.N_compcode,OL.compcode from Pads..Ol_Location  OL inner Join Premises P on OL.compcode=P.Compcode ";
                str += " Where OL.Active=1 order by P.N_compcode ";
            }
            else
            {
                str = " Select P.N_compcode,OL.compcode from Pads..Ol_Location  OL inner Join Premises P on OL.compcode=P.Compcode ";
                str += " Where OL.Active=1 and P.N_compcode Like '" + Type + "%'  order by P.N_compcode ";
            }


            using (SqlCommand cmd = new SqlCommand(str, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                foreach (DataRow dtrow in dt.Rows)
                {
                    CReqNo DReqNo = new CReqNo();
                    DReqNo.DataId = dtrow["compcode"].ToString();
                    DReqNo.DataValue = dtrow["N_compcode"].ToString();
                    details.Add(DReqNo);
                }
            }
        }
        return details.ToArray();
    }
    public class CReqNo
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }
    #endregion

}