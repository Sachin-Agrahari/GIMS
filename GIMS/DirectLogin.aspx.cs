using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class DirectLogin : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Session["UID"] = 509;
        Session["LoginName"] = "AJAYGUPTA";
        Session["UserProfile"] = "ADMIN";
        Session["mFlag"] = "G";
        Session["PremisesR"] = "1";
        Session["CookieConnection"] = "GG236";
        Session["CompanyUnit"] = "UNIT-236";
        Session["CompanyName"] = "GAURAV INTERNATIONAL";
        Session["CompanyID"] = "1";
        Session["UserGroupPremises"] = "'25','9','20','24','8','31','35','36','48','51','62','73','75','77','78','81','83'";
        Response.Redirect("TandAapproval/buyerwise-performance.aspx?id=1");

    }
}