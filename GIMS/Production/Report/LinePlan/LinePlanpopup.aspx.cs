using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Report_LinePlan_LinePlanpopup : System.Web.UI.Page
{
    #region Web Service
    GGWebService a = new GGWebService();
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            txtDate.Text = DateTime.Now.AddDays(-20).ToString("dd-MMM-yyyy");
            txtDateTo.Text = DateTime.Now.ToString("dd-MMM-yyyy");


            ddlDepart.SelectedValue = "5";
            DataTable Dt = new DataTable();
            Dt = a.GetPremises(ddlDepart.SelectedValue);
            ddlPremises.DataSource = Dt;
            ddlPremises.DataTextField = "PREMISES";
            ddlPremises.DataValueField = "CompCode";
            ddlPremises.DataBind();

            string strkey = "";
            if (Request.QueryString["Key_number"] != null)
                strkey = Request.QueryString["Key_number"].ToString();

            if (Session["CookieConnection"] != null)
                ddlPremises.SelectedValue = Session["CookieConnection"].ToString();
            BindLinenO();
            string FromDate = txtDate.Text;
            string ToDate = txtDateTo.Text;
            string CompCode = ddlPremises.SelectedItem.Value;
            string LineNo = ddlLinenO.SelectedItem.Value;

        //    LinePlan_New1.FillData(CompCode, FromDate, ToDate, LineNo, strkey);
            HProdData.Value = "0";
        }
    }
    protected void txtDate_TextChanged(object sender, EventArgs e)
    {

    }
    protected void txtDateTo_TextChanged(object sender, EventArgs e)
    {

    }
    protected void btnLinePlan_Click(object sender, EventArgs e)
    {
        string FromDate = txtDate.Text;
        string ToDate = txtDateTo.Text;
        string CompCode = ddlPremises.SelectedItem.Value;
        string LineNo = ddlLinenO.SelectedItem.Value;
        LinePlan_New1.FillData(CompCode, FromDate, ToDate, LineNo,"");
        HProdData.Value = "0";
    }
    public void BindLinenO()
    {
        string str = "";

        str = "Select [lineNo] from [lineNo] where compcode='" + ddlPremises.SelectedValue + "' and Process='Sewing' order by sno";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        ddlLinenO.DataSource = dt;
        ddlLinenO.DataTextField = "lineNo";
        ddlLinenO.DataValueField = "lineNo";
        ddlLinenO.DataBind();
     
        ddlLinenO.Items.Insert(0,new ListItem("-Select-",""));

    }
}