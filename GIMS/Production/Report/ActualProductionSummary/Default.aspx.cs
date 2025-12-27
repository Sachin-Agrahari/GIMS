using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
//using ServiceReference1;
using Microsoft.ApplicationBlocks.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Reflection;

public partial class Production_Report_ActualProductionSummary : System.Web.UI.Page
{
    #region Globle
    int Permission = 0, graph = 0;
    private static string Is_LinePlanFirstVisit = "";
    private static string Is_LineAvalibilityFirstVisit = "";
    private static string LoadOnLinePlan = "";
    private static string LoadOnLineAvalablity = "";
    private static int Is_LastEvent = 0;
    #endregion

    #region Web Service
    GGWebService a = new GGWebService();
    #endregion

    #region Pageload
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {


            ddlDepart.SelectedValue = "5";
            DataTable Dt = new DataTable();
            Dt = a.GetPremises(ddlDepart.SelectedValue);
            ddlPremises.DataSource = Dt;
            ddlPremises.DataTextField = "PREMISES";
            ddlPremises.DataValueField = "CompCode";
            ddlPremises.DataBind();
            ddlPremises.SelectedValue = Session["CookieConnection"].ToString();
            if (Request.QueryString["ActProd"] != null)
            {
                ddlDepart.Enabled = false;
                lblName.Text = "Actual Production Detail";
                txtDate.Text = DateTime.Now.AddDays(-30).ToString("dd-MMM-yyyy");
                txtDateTo.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            }
            else
            {
                txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                txtDateTo.Text = DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");
            }
            ddlPremises.SelectedValue = "ALL";

            if (ddlPremises.SelectedItem.Text.Trim().ToUpper() == "ALL")
            {

                if (Request.QueryString["compcode"].ToString() != "")
                {
                    txtDate.Text = Request.QueryString["FromDate"].ToString();
                    txtDateTo.Text = Request.QueryString["Todate"].ToString();

                    ActualProductionSummaryUC1.BindDatalist(txtDate.Text, txtDateTo.Text);
                }
                else
                {
                    ActualProductionSummaryUC1.BindDatalist(txtDate.Text, txtDateTo.Text);
                }
            }
        }
    }
    #endregion

    #region Button Event : Detail, Graph, LinePlan
    protected void btnLinePlan_Click(object sender, EventArgs e)
    {
        try
        {
            SetColorForExecute(0);

            if (ddlPremises.SelectedItem.Text.Trim().ToUpper() == "ALL")
            {
                ActualProductionSummaryUC1.BindDatalist(txtDate.Text, txtDateTo.Text);
            }
            else
            {
                Response.Redirect("../LinePlan/Default.aspx?ActProd=1&compcode=" + ddlPremises.SelectedValue + "&FromDate=" + txtDate.Text + "&Todate=" + txtDateTo.Text + "");
            }

        }
        catch
        {
        }
    }

    protected void btnOBDownload_Click(object sender, EventArgs e)
    {
        string url = "../../Report/OperationBreakDownReport/DefaultPopup.aspx?Mode=Premises";
        string s = "window.open('" + url + "', 'popup_windowFaebL2aser', 'width=1350,height=700,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }
    #endregion


    #region Textbox Change Event & Dropdown Selected INdix Event
    protected void txtDate_TextChanged(object sender, EventArgs e)
    {
        SetColorForExecute(1);

    }

    public void SetColorForExecute(int Status)
    {

        if (Status == 1)
        {
            btnLinePlan.BackColor = System.Drawing.Color.OrangeRed;
        }
        else
        {
            //   btnLinePlan.BackColor = btnOBDownload.BackColor;
        }
    }

    protected void ddlPremises_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlPremises.OpenDropDownOnLoad = false;
        SetColorForExecute(1);

    }

    protected void ddlDepart_SelectedIndexChanged(object sender, EventArgs e)
    {
        SetColorForExecute(1);
    }

    protected void txtDateTo_TextChanged(object sender, EventArgs e)
    {
        SetColorForExecute(1);
    }
    #endregion



    public string GetPermises()
    {
        string s = "";
        try
        {
            if (ddlPremises.SelectedItem.Text == "All")
            {
                for (int k = 0; k < ddlPremises.Items.Count; k++)
                {
                    s = s + ddlPremises.Items[k].Value.ToString() + ",";
                }
                s = s.TrimEnd(',');
            }
            else
            {
                s = ddlPremises.SelectedValue.Trim();
            }
        }
        catch
        {
        }
        return s;
    }





    protected void ddlPremises_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
    {

    }
}