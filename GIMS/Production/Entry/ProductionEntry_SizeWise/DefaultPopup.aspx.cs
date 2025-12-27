using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_ProductionEntry_SizeWise_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Request.QueryString["Type"] == "Size_entry")
            {
                ProductionEntry_SizeWiseUC1.Bind(); 
                ProductionEntry_SizeWiseUC1.Visible = true;
            }
        }
    }
}