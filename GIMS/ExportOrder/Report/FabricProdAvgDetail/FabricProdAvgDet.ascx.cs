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
using Telerik.Web.UI;


public partial class ExportOrder_Report_FabricProdAvgDetail_FabricProdAvgDet : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        
    }

    public void BinDGrid(string StyleFabId,string Avg_type,int fabric,int print,int color,int quality,string process)
    {
        try
        {
            string str = "Sp_GetFinalAvg '" + StyleFabId + "','" + Avg_type + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            DataView dv = dt.AsDataView();
            string filtter = "Fabricid = " + fabric + " and Printid = " + print + " and Colorid  = " + color + " and Qualityid  = " + quality + " and Process = '" + process + "'";
            dv.RowFilter = filtter;

            GvFabFinalDet.DataSource = dv.ToTable();
            GvFabFinalDet.DataBind();

            lblTotalQty.Text = dt.Compute("sum(Qty)", filtter).ToString();
            Single QtyAvg = Convert.ToSingle(dt.Compute("sum(QtyAvg)", filtter).ToString());
            lblMeanAvg.Text = (Math.Round(QtyAvg / Convert.ToSingle(lblTotalQty.Text),2)).ToString();

        }
        catch { }

    }

    public void BinDGrid(string StyleFabId, string Avg_type)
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