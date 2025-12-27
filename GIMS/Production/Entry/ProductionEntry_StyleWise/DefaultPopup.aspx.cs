using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_ProductionEntry_StyleWise_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Request.QueryString["Type"] == "Style_entry")
            {
                ProductionEntry_StyleWiseUC1.BindGrid();
            }
            else if (Request.QueryString["Type"] == "ViewFromLineGraph")
            {
                ProductionEntry_StyleWiseUC1.BindGrid();
            }
        }
    }
}