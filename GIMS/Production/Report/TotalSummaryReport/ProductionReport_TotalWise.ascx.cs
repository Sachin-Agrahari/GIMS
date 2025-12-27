using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Data.SqlClient;

public partial class Production_Report_ProductionReport_LineHourWiseView_ProductionReport_TotalWise : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

        }
        catch { }
    }
    public void BindGrid(string Compcode,string lineNo,string Date,string Dep_id,string ProcessCode,string OrdCode,string RecCode)
    {
        DataTable dt = new DataTable();
      SqlParameter [] param=new SqlParameter[7];
        param[0]=new SqlParameter("@compcode",SqlDbType.VarChar);
        param[0].Value=Compcode;
        param[1]=new SqlParameter("@Dep_id",SqlDbType.VarChar);
        param[1].Value=Dep_id;
        param[2]=new SqlParameter("@DDAte",SqlDbType.VarChar);
        param[2].Value=Date;
        param[3]=new SqlParameter("@processCode",SqlDbType.VarChar);
        param[3].Value=ProcessCode;
        param[4]=new SqlParameter("@OrdCode",SqlDbType.VarChar);
        param[4].Value=OrdCode;
        param[5]=new SqlParameter("@RecCode",SqlDbType.VarChar);
        param[5].Value=RecCode;
        param[6]=new SqlParameter("@Line",SqlDbType.VarChar);
        param[6].Value=lineNo;
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_BindSewingRecTotal", param).Tables[0];
        if (dt.Rows.Count>0)
        {
            gv_ProdHourEntry.DataSource = dt;
            ViewState["dt"] = dt;
            gv_ProdHourEntry.DataBind();
        }
        else
        {
            gv_ProdHourEntry.DataSource = dt;
            gv_ProdHourEntry.DataBind();
        }
    }

    protected void gv_ProdHourEntry_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        gv_ProdHourEntry.DataSource = (DataTable)ViewState["dt"];
    }
}