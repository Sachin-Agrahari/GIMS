using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_ProductionReport_LineHourWiseView_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Request.QueryString["Type"] == "View")
            {
                ProductionReport_LineHourWiseViewUC1.BindGrid();
                ProductionReport_LineHourWiseViewUC1.Visible = true;
                ProductionEntry_StyleWiseUC1.Visible = false;
            }
            else if (Request.QueryString["Type"] == "entry")
            {
                ProductionEntry_StyleWiseUC1.BindGrid();            
                ProductionReport_LineHourWiseViewUC1.Visible = false;
                ProductionEntry_StyleWiseUC1.Visible = true;
            }
            

             
        }
    }
}