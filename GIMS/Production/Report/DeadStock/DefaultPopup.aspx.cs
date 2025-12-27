using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Report_DeadStock_DefaultPopup : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            string KeyNumber = Request.QueryString["KeyNumber"].ToString();
            string Comcode=Session["CookieConnection"].ToString();
            string MatType="F";
            DeadStock_UC1.BindReport(KeyNumber, Comcode, MatType);
        }

    }
}