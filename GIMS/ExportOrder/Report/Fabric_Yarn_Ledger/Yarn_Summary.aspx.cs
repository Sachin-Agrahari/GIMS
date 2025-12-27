using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_Fabric_Yarn_Ledger_YarnSummary : System.Web.UI.Page
{

    GGWebService WService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        string Factory = "0";
        string Username = "";
        string CompCode = "";
        string Compname = "";
        string Company = "";
        string GrpPermission = "0";
        var ApiPort = "http://localhost:50229/api/";

        Company = Session["CompanyID"].ToString();
        Factory = Session["PrmisesID"].ToString();
        Username = Session["LoginName"].ToString();
        Compname = HttpContext.Current.Request.UserHostAddress;
        CompCode = Session["CookieConnection"].ToString();
        ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();


        string Key_Number = "";
        if (Request.QueryString["Key_Number"] != null)
        {
            Key_Number = Request.QueryString["Key_Number"].ToString();
        }


        string Strfin = "";

        Strfin += "Declare @Fdate varchar(15),@FromDate varchar(15)=convert(varchar(15),Getdate(),106)";
        Strfin += " Select @Fdate = Convert(Varchar,Fabdate,106) From Company Where [Select] = 1 And Fabdate <= @FromDate ";
        Strfin += " if  @Fdate is null";
        Strfin += " Select @Fdate = Case When Month(@FromDate) = 3 Then '01-Apr-' + Convert(Varchar, Year(@FromDate) - 1) Else '01-Apr-' + Convert(Varchar,Year(@FromDate)) End";
        Strfin += "  Select CONVERT(CHAR(11),convert(datetime,@Fdate),120)";
        string Fdate = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Strfin).ToString();



        DataTable dt = new DataTable();
        dt = WService.GetPermissions("YARN", Session["LoginName"].ToString());
        DataView Dv = dt.DefaultView;
        Dv.RowFilter = "PermissionName = 'GROUPING' ";
        if (Dv.Count != 0)
            GrpPermission = "1";

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadMethod('" + CompCode + "','" + Company + "','" + Factory + "','"
            + Username + "','" + Compname + "'," + GrpPermission + ",'" + ApiPort + "','" + Fdate + "','" + Key_Number + "');", true);

    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(string FromDate, string ToDate, string GroupBy, string Party, string Fabric, string Quality,
        string Process, string CompCode)
    {


        DataTable dt = new DataTable();

        string str = "ol_SPBindYarnLedger 0,'" + FromDate + "','" + ToDate + "','" + GroupBy + "','" + Party + "','" + Fabric + "','" + Quality + "','" + Process + "','" + CompCode + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        StringBuilder StrRep = new StringBuilder();
        StrRep.Append("<table  border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' class='table' >");
        if (dt.Rows.Count > 0)
        {
            StrRep.Append("<tr id='TrHeading1' style='display:none'>");
            StrRep.Append("<td class='TRGroup' colspan='7' style='text-align:center'> ");
            StrRep.Append("<h3 >" + dt.Rows[0]["HeaderName"].ToString() + "</h3></td>");
            StrRep.Append("</tr>");
        }


        StrRep.Append("<tr id='TrHeading2' style='display:none'>");
        StrRep.Append("<td class='TRGroup' colspan='7' style='text-align:center'> <h4 >");
        StrRep.Append("Closing Stock of Yar Yarn/fabric Lying with Knitters and Dyers " + FromDate + " to " + ToDate + "</h4></td>");
        StrRep.Append("</tr>");



        StrRep.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;height:25px;'>");
        StrRep.Append("<td class='TdLeftHeader'>DESCRIPTION</td>");
        StrRep.Append("<td class='TdLeftHeader'>Item</td>");
        StrRep.Append("<td class='TdRightHeader'>O. BAL</td>");
        StrRep.Append("<td class='TdRightHeader'>ISSUED</td>");
        StrRep.Append("<td class='TdRightHeader'>RECD.</td>");
        StrRep.Append("<td class='TdRightHeader'>BALANCE</td>");
        StrRep.Append("<td class='TdRightHeader'>RATE</td>");
        StrRep.Append("<td class='TdRightHeader'>AMOUNT</td>");
        StrRep.Append("</tr>");

        decimal TotOpBal = 0;
        decimal TotIssuedQty = 0;
        decimal TotRecQtyQty = 0;
        decimal TotBalQtyQty = 0;
        decimal TotAmount = 0;
        string PartyName = "";
        int count = 0;
        foreach (DataRow dtrow in dt.Rows)
        {



            if (PartyName != dtrow["billin"].ToString())
            {
                if (count != 0)
                {
                    StrRep.Append("<tr style='border-top: 2px solid black;border-bottom: 2px solid;black;background-color: #d5d5d5;'>");
                    StrRep.Append("<td class='TRGroup'></td>");
                    StrRep.Append("<td class='TRGroupHead'>Total</td>");
                    StrRep.Append("<td class='TRGroupTotal'>" + TotOpBal + "</td>");
                    StrRep.Append("<td class='TRGroupTotal'>" + TotIssuedQty + "</td>");
                    StrRep.Append("<td class='TRGroupTotal'>" + TotRecQtyQty + "</td>");
                    StrRep.Append("<td class='TRGroupTotal'>" + TotBalQtyQty + "</td>");
                    StrRep.Append("<td class='TRGroupTotal'></td>");
                    StrRep.Append("<td class='TRGroupTotal'>" + TotAmount + "</td>");
                    StrRep.Append("</tr>");

                }

                StrRep.Append("<tr>");
                StrRep.Append("<td class='TRGroup' colspan='8'>" + dtrow["billin"].ToString() + "</td>");
                StrRep.Append("</tr>");

                TotOpBal = 0;
                TotIssuedQty = 0;
                TotRecQtyQty = 0;
                TotBalQtyQty = 0;
                TotAmount = 0;

                PartyName = dtrow["billin"].ToString();

            }


            StrRep.Append("<tr>");
            StrRep.Append("<td class='TdLeft'>" + dtrow["ItemDesc"].ToString() + "</td>");
            StrRep.Append("<td class='TdLeft'>" + dtrow["Item"].ToString() + "</td>");
            StrRep.Append("<td class='TdRight'>" + dtrow["OPQty"].ToString() + "</td>");
            StrRep.Append("<td class='TdRight'>" + dtrow["IssuedQty"].ToString() + "</td>");
            StrRep.Append("<td class='TdRight'>" + dtrow["RecQty"].ToString() + "</td>");
            StrRep.Append("<td class='TdRight'>" + dtrow["BalQty"].ToString() + "</td>");
            StrRep.Append("<td class='TdRight'>" + dtrow["Rate"].ToString() + "</td>");
            StrRep.Append("<td class='TdRight'>" + dtrow["Amount"].ToString() + "</td>");
            StrRep.Append("</tr>");

            TotOpBal += decimal.Parse(dtrow["OPQty"].ToString() == "" ? "0" : dtrow["OPQty"].ToString());
            TotIssuedQty += decimal.Parse(dtrow["IssuedQty"].ToString() == "" ? "0" : dtrow["IssuedQty"].ToString());
            TotRecQtyQty += decimal.Parse(dtrow["RecQty"].ToString() == "" ? "0" : dtrow["RecQty"].ToString());
            TotBalQtyQty += decimal.Parse(dtrow["BalQty"].ToString() == "" ? "0" : dtrow["BalQty"].ToString());
            TotAmount += decimal.Parse(dtrow["Amount"].ToString() == "" ? "0" : dtrow["Amount"].ToString());
            count += 1;
        }

        if ((count) == dt.Rows.Count)
        {
            StrRep.Append("<tr style='border-top: 2px solid black;border-bottom: 2px solid;black;background-color: #d5d5d5;'>");
            StrRep.Append("<td class='TRGroup'></td>");
            StrRep.Append("<td class='TRGroupHead'>Total</td>");
            StrRep.Append("<td class='TRGroupTotal'>" + TotOpBal + "</td>");
            StrRep.Append("<td class='TRGroupTotal'>" + TotIssuedQty + "</td>");
            StrRep.Append("<td class='TRGroupTotal'>" + TotRecQtyQty + "</td>");
            StrRep.Append("<td class='TRGroupTotal'>" + TotBalQtyQty + "</td>");
            StrRep.Append("<td class='TRGroupTotal'></td>");
            StrRep.Append("<td class='TRGroupTotal'>" + TotAmount + "</td>");
            StrRep.Append("</tr>");

        }


        StrRep.Append("</table>");
        return StrRep.ToString();
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Common[] BindDropDown(string FromDate, string ToDate, string GroupBy, string Party, string Fabric, string Quality,
        string Process, string CompCode, string Type)
    {
        List<Common> details = new List<Common>();

        DataTable dt = new DataTable();

        string str = "ol_SPBindYarnLedger " + Type + ",'" + FromDate + "','" + ToDate + "','" + GroupBy + "','" + Party + "','" + Fabric + "','" + Quality + "','" + Process + "','" + CompCode + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            Common CommonDet = new Common();
            CommonDet.DataId = dtrow["DataId"].ToString();
            CommonDet.DataValue = dtrow["DataValue"].ToString();
            details.Add(CommonDet);
        }


        return details.ToArray();
    }
    public class Common
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
    }

    #region Check Session
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CountSession()
    {

        string retVal = "1";
        if (HttpContext.Current.Session.Count <= 0)
        {
            retVal = "0";
        }

        return retVal;

    }
    #endregion

}