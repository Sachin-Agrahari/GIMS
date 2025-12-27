using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_StyleWise_Costing_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack == true)
        {
            BindDepartment();
            BindPremises();
            ddl_Premises.SelectedValue = Session["CookieConnection"].ToString().Trim();
            DDLDept.SelectedValue = "SEWING";
            PDate.Text = DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");
            StyleWiseCosting_Rep1.BindGrid(PDate.Text, ddl_Premises.SelectedValue, ddl_Premises.SelectedItem.Text, "", DDLDept.SelectedValue);
        }
    }

    #region Bind DropDown
    public void BindDepartment()
    {
        GGWebService WService = new GGWebService();
        DataTable dt = new DataTable();
        dt = WService.GetPermissions("Style Wise Costing Report","Developer");

        int i = 0;
        try
        {
            DDLDept.Items.Clear();
          //  string str = "select distinct department from [Linker].[dbo].IE_Cst_Summary";
           // dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {

              //  DDLDept.Items.Add("All");

                for (i = 0; i <= dt.Rows.Count - 1; i++)
                {
                    DDLDept.Items.Add(dt.Rows[i]["PermissionName"].ToString());
                }
            }
        }
        catch { }
    }

    public void BindPremises()
    {
        try
        {
            ddl_Premises.Items.Clear();

            //string str = " Select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode,N_CompCode  from Premises where  Work_Prod  = 'Y' and id not in (88,89)";
            //DataTable dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


            //ddl_Premises.DataSource = dtt;
            //ddl_Premises.DataTextField = "N_CompCode";
            //ddl_Premises.DataValueField = "CompCode";
            //ddl_Premises.DataBind();

            GGWebService a = new GGWebService();
            DataTable Dt = new DataTable();
            Dt = a.GetPremises("5");
            ddl_Premises.DataSource = Dt;
            ddl_Premises.DataTextField = "PREMISES";
            ddl_Premises.DataValueField = "CompCode";
            ddl_Premises.DataBind();

        }
        catch { }
    }
    #endregion

    protected void Btn_View_Click(object sender, EventArgs e)
    {

        StyleWiseCosting_Rep1.BindGrid(PDate.Text, ddl_Premises.SelectedValue, ddl_Premises.SelectedItem.Text, "", DDLDept.SelectedValue);
    }
}