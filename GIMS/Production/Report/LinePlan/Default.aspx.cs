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

public partial class Production_Report_LinePlan_Default : System.Web.UI.Page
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

    void Page_PreInit(Object sender, EventArgs e)
    {
        if (Request.QueryString["ChangeMasterPage"] != null)
        {
            if (Request.QueryString["ChangeMasterPage"].ToString() == "true")
                this.MasterPageFile = "~/Dashboard/MasterPage_Blank.master";
        }
    }

    #region Pageload
    protected void Page_Load(object sender, EventArgs e)
    {
        HProdData.Value = "0";
        if (!Page.IsPostBack)
        {


            ddlDepart.SelectedValue = "5";
            DataTable Dt = new DataTable();
            Dt = a.GetPremises(ddlDepart.SelectedValue);
            ddlPremises.DataSource = Dt;
            ddlPremises.DataTextField = "PREMISES";
            ddlPremises.DataValueField = "CompCode";
            ddlPremises.DataBind();
            if (Request.QueryString["CompCode"] != null)
            {
                ddlPremises.SelectedValue = Request.QueryString["CompCode"].ToString();// Session["CookieConnection"].ToString();               
            }
            else
                ddlPremises.SelectedValue = Session["CookieConnection"].ToString();

            if (Request.QueryString["ActProd"] != null)
            {
                ddlDepart.Enabled = false;
                lblRptHeader.Text = "Actual Production Detail";
                txtDate.Text = DateTime.Now.AddDays(-30).ToString("dd-MMM-yyyy");
                txtDateTo.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            }
            else
            {
                txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                txtDateTo.Text = DateTime.Now.AddDays(30).ToString("dd-MMM-yyyy");
            }


            if (Request.QueryString["compcode"] != null)
            {
                if (Request.QueryString["compcode"].ToString() != "")
                {
                    ddlPremises.SelectedValue = Request.QueryString["compcode"].ToString();

                    txtDate.Text = Request.QueryString["FromDate"].ToString();
                    txtDateTo.Text = Request.QueryString["Todate"].ToString();
                    LinePlan1.FillData(Request.QueryString["compcode"].ToString(), txtDate.Text, txtDateTo.Text);
                    LinePlan1.Visible = true;
                }
                else
                {
                    HProdData.Value = "0";
                    LinePlan1.FillData(GetPermises(), txtDate.Text, txtDateTo.Text);
                    LinePlan1.Visible = true;
                }
            }
            else
            {
                HProdData.Value = "0";
                LinePlan1.FillData(GetPermises(), txtDate.Text, txtDateTo.Text);
                LinePlan1.Visible = false;
            }

            if (ddlPremises.Text == "All")
            {
                PlanProductionSummaryUC1.Visible = true;
                LinePlan1.Visible = false;
            }
            else
            {
                PlanProductionSummaryUC1.Visible = false;
                LinePlan1.Visible = true;
            }


        }
    }
    #endregion

    #region Button Event : Detail, Graph, LinePlan
    protected void btnLinePlan_Click(object sender, EventArgs e)
    {
        lblRptHeader.Text = "LINE PLAN IN GIMS";
        try
        {
            SetColorForExecute(0);
            if (ddlPremises.SelectedItem.Text.Trim().ToUpper() != "ALL")
            {
                LinePlan1.Visible = true;
                PlanProductionSummaryUC1.Visible = false;
                HProdData.Value = "0";
                var CompCode = GetPermises();
                LinePlan1.FillData(CompCode, txtDate.Text, txtDateTo.Text);
            }
            else
            {
                LinePlan1.Visible = false;
                PlanProductionSummaryUC1.Visible = true;
                PlanProductionSummaryUC1.BindDatalist(txtDate.Text, txtDateTo.Text);
                //Response.Redirect("ActualProductionSummary/Default.aspx?compcode=" + ddlPremises.SelectedValue + "&FromDate=" + txtDate.Text + "&Todate=" + txtDateTo.Text + "");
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
            btnLinePlan.BackColor = btnOBDownload.BackColor;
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

    protected void DdlReportType_SelectedIndexChanged(object sender, EventArgs e)
    {
        var ChangeMasterPage = "";
        if (Request.QueryString["ChangeMasterPage"] != null)
            ChangeMasterPage = "&ChangeMasterPage=true";

        var URL = "";
        var compcode = ddlPremises.SelectedValue;
        var FromDate = txtDate.Text;
        var ToDate = txtDateTo.Text;
        if (DdlReportType.SelectedValue == "Planned")
            URL = "/Production/Report/LinePlan/Default.aspx?CompCode=" + compcode + "&FromDate=" + FromDate + "&ToDate=" + ToDate + "" + ChangeMasterPage;
        if (DdlReportType.SelectedValue == "Available")
            URL = "/Production/Report/LinePlan_Available/Default.aspx?CompCode=" + compcode + "&FromDate=" + FromDate + "&ToDate=" + ToDate + ChangeMasterPage;
        if (DdlReportType.SelectedValue == "Both")
            URL = "/Production/Report/LinePlan/LinePlanVSAct.aspx?CompCode=" + compcode + "&FromDate=" + FromDate + "&ToDate=" + ToDate + ChangeMasterPage;
        Response.Redirect(URL);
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

}