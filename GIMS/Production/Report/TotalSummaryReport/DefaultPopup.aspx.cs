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
public partial class Production_Report_TotalSummaryReport_DefaultPopup : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            DataTable dt = new DataTable();

            SqlParameter[] param = new SqlParameter[1];
            //param[0] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
            //param[0].Value = Request.QueryString["Dep_id"].ToString();
            param[0] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
            param[0].Value = "5";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_getProcess", param).Tables[0];
            if (dt.Rows.Count > 0)
            {

                //ProductionReport_TotalWise.BindGrid(Request.QueryString["CompCode"].ToString(), Request.QueryString["LineNo"].ToString(), Request.QueryString["Date"].ToString(), Request.QueryString["Dep_Id"].ToString(), (dt.Rows[0]["orderAdd"].ToString() + "," + dt.Rows[0]["OrderSub"].ToString()), dt.Rows[0]["orderAdd"].ToString(), dt.Rows[0]["OrderSub"].ToString());
                ProductionReport_TotalWise.BindGrid("GG165","B1","24-apr-2015", "5", (dt.Rows[0]["orderAdd"].ToString() + "," + dt.Rows[0]["OrderSub"].ToString()), dt.Rows[0]["orderAdd"].ToString(), dt.Rows[0]["OrderSub"].ToString());
                ProductionReport_TotalWise.Visible = true;
            }
              
        }
    }
}