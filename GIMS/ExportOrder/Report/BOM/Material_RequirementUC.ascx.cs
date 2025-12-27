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


public partial class ExportOrder_Report_BOM_Material_RequirementUC : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
       // BindGrid("F", "95751");
    }

    public void BindGrid(string MatType, string Fab_Acc_Id)
    {
        try
        {
            string str = "SP_OLMatReq '" + MatType + "'," + Fab_Acc_Id + "";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            GVMaterialReq.DataSource = dt;
            GVMaterialReq.DataBind();
        }
        catch { }

    }
}