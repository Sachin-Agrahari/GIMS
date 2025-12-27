using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Report_ProductionSummary_ProductionSummary : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
      
    }

    public void BindData()
    {
        DataTable dtt = new DataTable();
        dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "[sp_ProductionAllSummary] '28-Apr-2015'" ).Tables[0];
        GV_ProdSummary.DataSource = dtt;
        GV_ProdSummary.DataBind();
    }

}