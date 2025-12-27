using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class Production_Report_ManPower_Detail_ManPowerDetailUC : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack == true)
        {
        }
    }

    public void BindGrid(string Date, string Dept, string CompCode, string Cat)
    {
        try
        {
            lbl_Date.Text = "Date : " + Date;
            string str = "sp_SelectManpowerDetail  '" + Date + "','" + Dept + "','" + CompCode.Trim() + "','" + Cat + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            RadGrid_ManPower.DataSource = dt;
            RadGrid_ManPower.DataBind();

            GridFooterItem footerItem = (GridFooterItem)RadGrid_ManPower.MasterTableView.GetItems(GridItemType.Footer)[0];
            Label lbl_TSalary = (Label)footerItem.FindControl("lbl_TSalary");
            lbl_TSalary.Text = dt.Compute("sum(Salary)", "1=1").ToString();

            Label lbl_EmpNo = (Label)footerItem.FindControl("lbl_EmpNo");
            lbl_EmpNo.Text += dt.Compute("count(Salary)", "1=1").ToString();

        }
        catch
        {
        }
    }

}