using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using Microsoft.ApplicationBlocks.Data;
using System.Data;
using Telerik.Web.UI;

public partial class Production_New_Entry_Received_Fabric_Issue_Fabric_Issue : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

        }
    }
    protected void grd_FabricIssue_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {

    }

    protected void btnQuit_Click(object sender, EventArgs e)
    {
        Response.Write("<script language='javascript'> { self.close() }</script>");
       
    }
    public  void BindFabricIssue( string key_number,string compcode,string edp_number)
    {
        SqlParameter[] param = new SqlParameter[3];
        param[0] = new SqlParameter("@key_number", SqlDbType.VarChar);
        param[0].Value = key_number;
        param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
        param[1].Value = compcode;
        param[2] = new SqlParameter("@StrParam_1", SqlDbType.VarChar);
        param[2].Value = edp_number;
       
        DataTable dtfab = new DataTable();
        dtfab = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_Cutting_Avg_Check", param).Tables[0];
       if (dtfab.Rows.Count==0)
       {
           dtfab.Columns.Add(new DataColumn("Type", typeof(int)));
        
          
       }
        DataTable dtacc = new DataTable();
        dtacc = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_Cutting_Avg_Check_Accessory", param).Tables[0];
        if (dtacc.Rows.Count > 0)
        {
          
           // dtacc.Merge(dtfab);
            grd_FabricIssue.DataSource = dtacc;
            grd_FabricIssue.DataBind();
        }


    }

    protected void grd_FabricIssue_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item is  GridDataItem)
        {
            Label lblFabAIssued = (Label)e.Item.FindControl("lblFabAIssued");
            Label lblFabricToBeIsuse = (Label)e.Item.FindControl("lblFabricToBeIsuse");
            if (lblFabricToBeIsuse.Text == "")
                lblFabricToBeIsuse.Text = "0";
            int FabAlIsssued = 0;
            int FabricToBeIssue = 0;
           FabAlIsssued = Convert.ToInt32(lblFabAIssued.Text);
           FabricToBeIssue = Convert.ToInt32(lblFabricToBeIsuse.Text);
            Label lblBalFabric = (Label)e.Item.FindControl("lblBalFabric");
            if (FabAlIsssued - FabricToBeIssue >=0)
            {
                lblBalFabric.BackColor = System.Drawing.Color.Green;
            }
            else if (FabAlIsssued-FabricToBeIssue <0)
            {
                lblBalFabric.BackColor = System.Drawing.Color.Red;
            }
        }
    }
}