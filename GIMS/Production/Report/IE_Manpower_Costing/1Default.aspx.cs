using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_IE_Manpower_Costing_1Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            BindPremises();
            RadDatePicker1.Text = DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");
            RadDatePicker2.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            IE_ManPowerCosting1.BindGrid(RadDatePicker1.Text, RadDatePicker2.Text, ddl_Premises.SelectedValue, ddl_Department.SelectedValue, ddl_ReportType.SelectedValue );
        }
    }

    #region Bind DropDown
    public void BindPremises()
    {
        try
        {
            ddl_Premises.Items.Clear();

            string str = " Select '0' as 'id', 'All' as PREMISES, 'All' as CompCode union Select id,PREMISES,RTRIM(LTRIM(CompCode)) CompCode  from Premises where  Work_Online = 'Y' and Work_Prod ='Y' ";
            DataTable dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            ddl_Premises.DataSource = dtt;
            ddl_Premises.DataTextField = "PREMISES";
            ddl_Premises.DataValueField = "CompCode";
            ddl_Premises.DataBind();
        }
        catch { }
    }
    #endregion

    protected void btn_View_Click(object sender, EventArgs e)
    {
        if (RadDatePicker1.Text != "" && RadDatePicker2.Text != "")
        {
            IE_ManPowerCosting1.BindGrid(RadDatePicker1.Text, RadDatePicker2.Text, ddl_Premises.SelectedValue, ddl_Department.SelectedValue, ddl_ReportType.SelectedValue);
        }
        else
        {
            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('Please Select From Date and To Date.');", true);
        }

    }
    protected void btn_Excel_Click(object sender, EventArgs e)
    {
        IE_ManPowerCosting1.ExcelExport(RadDatePicker1.Text, RadDatePicker2.Text, 1, ddl_Department.SelectedValue, ddl_ReportType.SelectedValue);
    }
}