using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_New_Entry_Received_ProducttionEntry_StyleWise_DefaultPopupStyle : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["Type"] == "View")
            {

                ProductionReport_LineWiseHourWise.Visible = false;
            }
            else if (Request.QueryString["Type"] == "entry")
            {
                ProductionReport_LineWiseHourWise.BindGrid();

                ProductionReport_LineWiseHourWise.Visible = true;
            }
            else if (Request.QueryString["Type"]=="SizeReBind")
            {
                ProductionReport_LineWiseHourWise.BindGridReBind();

                ProductionReport_LineWiseHourWise.Visible = true;
            }
        }
    }
}