using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Report_ManPower_Detail_ManPowerDetail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack == true)
        {
            ManPowerDetailUC1.BindGrid(Request.QueryString["Date"].ToString(), Request.QueryString["Dept"].ToString(), Request.QueryString["CompCode"].ToString(), Request.QueryString["Cat"].ToString());

        }
    }
}