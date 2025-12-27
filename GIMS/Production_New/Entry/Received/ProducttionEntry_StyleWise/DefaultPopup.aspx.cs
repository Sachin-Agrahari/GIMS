using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_New_Entry_ProducttionEntry_StyleWise_DefaultPopup : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["Type"].ToString() == "View")
            {
                ProductionReport_LineWiseHourWise.Visible = false;
            }
            else if (Request.QueryString["Type"].ToString() == "Style_entry")
            {
                ProductionReport_LineWiseHourWise.BindGrid();

                ProductionReport_LineWiseHourWise.Visible = true;
            }
            else if (Request.QueryString["Type"].ToString()=="SizeReBind")
            {
                ProductionReport_LineWiseHourWise.BindGridReBind();
                ProductionReport_LineWiseHourWise.Visible = true;
            }
        }
    }
}