using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_ExportOrderReport_BOM_DetailReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var ApiPort = "";
        ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();
        string Key = "", MatType = "";
        if (Request.QueryString["KeyNo"] != "")
            Key = Request.QueryString["KeyNo"].ToString();
        if (Request.QueryString["MatType"] != "")
            MatType = Request.QueryString["MatType"].ToString();
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadMethod('" + ApiPort + "','" + Key + "','" + MatType + "');", true);
    }
}