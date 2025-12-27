using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;


public partial class ExportOrder_Report_FabricSampleAvgDetail_FabricSampleAvgDetUC : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        
    }

    public void BinDGrid(int StyleFabId,string Avg_type)
    {
        try
        {
            string str = "Sp_GetFinalAvg '" + StyleFabId + "','" + Avg_type + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

            GvFabFinalDet.DataSource = dt;
            GvFabFinalDet.DataBind();
        }
        catch { }

    }
}