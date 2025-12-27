using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Costing_And_Eff_Percentage_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack==true)
        {
            BindDepartment();
            DDLDept.SelectedValue = "SEWING";
            DDLDept.Enabled = false;
            PDate.Text  = DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");
            Costing_And_Eff_Percentage1.BindProd(PDate.Text, DDLDept.SelectedValue);

        }
    }

    #region Bind DropDown
    public void BindDepartment()
    {
        int i = 0;
        try
        {
            DDLDept.Items.Clear();
            string str = "select distinct department from [Linker].[dbo].IE_Cst_Summary";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            { 
                for (i = 0; i < dt.Rows.Count - 1; i++)
                {
                    DDLDept.Items.Add(dt.Rows[i]["department"].ToString());
                }


            }
        }
        catch { }
    }
    #endregion

    protected void Btn_View_Click(object sender, EventArgs e)
    {
        Costing_And_Eff_Percentage1.BindProd(PDate.Text, DDLDept.SelectedValue);
    }
}