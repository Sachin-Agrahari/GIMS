using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_Budgeting_DefaultPopup : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Session["KeyNumbers"] = Request.QueryString["Key_Number"].ToString();
        if (Request.QueryString["Report"] != null)
            BudgetingReport1.Visible = true;

    }
}