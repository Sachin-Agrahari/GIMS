using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_Export_Order_Report_SummaryPopup : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string KeyNo = "";
        var ApiPort = "";
        ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();
        if (Request.QueryString["KeyNo"] != null)
            KeyNo = Request.QueryString["KeyNo"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + KeyNo + "','" + ApiPort + "');", true);
    }
}