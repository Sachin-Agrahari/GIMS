using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_Fabric_Yarn_Ledger_FabricDetail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string Factory = "0";
        string Username = "";
        string CompCode = "";
        string Compname = "";
        string Company = "";
        string GrpPermission = "0";
        string WithZero = "0";
        string PO_No = "";
        string SortPONo = "0";
        var ApiPort = "http://localhost:50229/api/";

        Company = Session["CompanyID"].ToString();
        Factory = Session["PrmisesID"].ToString();
        Username = Session["LoginName"].ToString();
        Compname = HttpContext.Current.Request.UserHostAddress;
        //CompCode = Session["CookieConnection"].ToString();

        var GroupName = Request.QueryString["GroupBy"].ToString();
        var FromDate = Request.QueryString["FromDate"].ToString();
        var ToDate = Request.QueryString["ToDate"].ToString();
        var Party = Request.QueryString["Party"].ToString();
        var Fabric = Request.QueryString["Fabric"].ToString();
        var Quality = Request.QueryString["Quality"].ToString();
        var Process = Request.QueryString["Process"].ToString();
        CompCode = Request.QueryString["CompCode"].ToString();
        WithZero = Request.QueryString["WithZero"].ToString();
        PO_No = Request.QueryString["PO_No"].ToString();
        SortPONo = Request.QueryString["SortPONo"].ToString();

        ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();
        string Key_Number = "";
        if (Request.QueryString["Key_Number"] != null)
        {
            Key_Number = Request.QueryString["Key_Number"].ToString();
        }



        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadMethod('" + CompCode + "','" + Company + "','" + Factory + "','" +
            Username + "','" + Compname + "'," + GrpPermission + ",'" + GroupName + "','" + FromDate + "','" + ToDate + "','" + Party + "','" + Fabric + "','" + Quality
            + "','" + Process + "','" + WithZero + "','" + ApiPort + "','" + PO_No + "','" + SortPONo + "','" + Key_Number + "');", true);
    }
}