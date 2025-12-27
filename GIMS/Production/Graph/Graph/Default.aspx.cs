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

public partial class Production_ProdDateWiseEntry : System.Web.UI.Page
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
    CommanClass commanclass = new CommanClass();
    #endregion

    #region Pageload
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            Is_LinePlanFirstVisit = "Yes";
            Is_LineAvalibilityFirstVisit = "Yes";

            Session["ActiveBtn"] = "Graph";
            string str_Permission = "Select PARENT_NODE from TBL_USER_Permissions_New where LOGIN_NAME = '" + Session["LoginName"].ToString() + "' and   MenuID = 33 "; // PageText = 'ACTUAL v/s PLANNED'";
            string[] ret_str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Permission).ToString().Split(',');

            if (ret_str.Contains("All"))
                Permission = 1;
            else if (ret_str.Contains("View"))
                Permission = 0;
            else
                Permission = 0;

            if (ret_str.Contains("LinePlan"))
                btnLinePlan.Visible = true;
            else
                btnLinePlan.Visible = false;

            if (ret_str.Contains("OBDownload"))
                btnOBDownload.Visible = true;
            else
                btnOBDownload.Visible = false;

            ddlDepart.SelectedValue = "5";

            DataTable Dt = new DataTable();
            Dt = a.GetPremises(ddlDepart.SelectedValue);
            ddlPremises.DataSource = Dt;
            ddlPremises.DataTextField = "PREMISES";
            ddlPremises.DataValueField = "CompCode";
            ddlPremises.DataBind();

          //  ProductionReportUC1.Visible = false;
            ProductionReportUC1.Visible = true;

            if (DateTime.Now.AddDays(-1).DayOfWeek.ToString() == "Sunday")
                txtDate.Text = DateTime.Now.AddDays(-2).ToString("dd-MMM-yyyy");
            else
                txtDate.Text = DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");
            if (ddlPremises.SelectedItem.Text == "All")
            {
                if (Request.QueryString["ID"] != null)
                {
                    BindView();
                    btn_LinePlan_Avaliable.Visible = false;
                    btnGraph.Visible = false;
                    btnLinePlan.Visible = false;
                    btnOBDownload.Visible = false;
                    btnSalesGraph.Visible = false;
                    btnShipmentAnalysis.Visible = false;
                    ddlDepart.Enabled = false;
                }
                else
                {
                    ShowGraph("");
                }
            }
            else
            {
                ShowDeptGraph();
            }
           // TimeCheck(ddlDepart.SelectedValue, Session["CookieConnection"].ToString());
        }
    }
    #endregion
    #region TimeCheck
    public void TimeCheck(string Dept, string Premises)
    {
        DataTable dt = commanclass.GetTimeCheck(Dept, Premises);
        if (dt.Rows.Count > 0)
        {
            if (dt.Rows[0]["TimeCheck"].ToString().ToUpper() == "Y")
            {
                DateTime CDate = DateTime.Now.AddDays(-(int.Parse(dt.Rows[0]["AddDays"].ToString())));
                chkHoliday(CDate);
            }
            else
            {
                txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                Cal_DateTo.EndDate = DateTime.Now;

            }
        }
    }
    void chkHoliday(DateTime CDate)
    {
        string holidays = string.Empty;
        holidays = commanclass.GetHoliDays(CDate.ToString("dd-MMM-yyyy"));
        string endTime = "3:00 PM";
        if (holidays != "")
        {
            DataTable dtholi = commanclass.HoliDays(CDate.ToString("dd-MMM-yyyy"));
            if (dtholi.Rows.Count > 0)
            {

                lblholidays.Text = dtholi.Rows[0]["Holidays"].ToString();
            }
            else
            {
                lblholidays.Text = lblholidays.Text + "," + dtholi.Rows[0]["Holidays"].ToString();
            }
            CDate = CDate.AddDays(-1);
            chkHoliday(CDate);
        }
        else
        {
            endTime = "11:00 AM";
            string startTime = DateTime.Now.ToString("h:mm:ss tt");
            TimeSpan duration = DateTime.Parse(endTime).Subtract(DateTime.Parse(startTime));
            if (duration <= TimeSpan.Parse("00:00:00"))
            {
                txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                Cal_DateTo.EndDate = DateTime.Now;
                Cal_DateTo.StartDate = DateTime.Now;
            }
            else
            {
                txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                Cal_DateTo.EndDate = DateTime.Now;
                Cal_DateTo.StartDate = CDate;
            }
        }
    }
    #endregion
    #region Button Event : Detail, Graph, LinePlan
    protected void BtnView_Click(object sender, EventArgs e)
    {
        Is_LastEvent = 0;
        if (ddlPremises.SelectedItem.Text == "All")
        {
            Is_LinePlanFirstVisit = "Yes";
            Is_LineAvalibilityFirstVisit = "Yes";
        }
        LoadOnLinePlan = "No";
        LoadOnLineAvalablity = "No";
        tbl_All.Visible = true;
        SetColorForExecute(0);
        if (ddlDepart.SelectedValue == "0" && ddlPremises.Items[0].Text == "All")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Comming Soon...');", true);
            return;
        }


        if (ddlDepart.SelectedValue == "5")
        {
            Panal_AllUC.Visible = true;
            ProductionReport_LineHourWiseViewUC1.Visible = false;
            BindGrid();
        }
        else if (ddlDepart.SelectedValue == "94,166,196,200")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
            Panal_AllUC.Visible = false;
            ProductionReport_LineHourWiseViewUC1.Visible = false;
        }
        else
        {
            Panal_AllUC.Visible = false;
            ProductionReport_LineHourWiseViewUC1.Visible = true;
            ProductionReport_LineHourWiseViewUC1.BindGrid();
        }
    }

    public void BindView()
    {
        Is_LastEvent = 0;
        if (ddlPremises.SelectedItem.Text == "All")
        {
            Is_LinePlanFirstVisit = "Yes";
            Is_LineAvalibilityFirstVisit = "Yes";
        }
        LoadOnLinePlan = "No";
        LoadOnLineAvalablity = "No";
        tbl_All.Visible = true;
        SetColorForExecute(0);
        if (ddlDepart.SelectedValue == "0" && ddlPremises.Items[0].Text == "All")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Comming Soon...');", true);
            return;
        }


        if (ddlDepart.SelectedValue == "5")
        {
            Panal_AllUC.Visible = true;
            ProductionReport_LineHourWiseViewUC1.Visible = false;
            BindGrid();
        }
        else if (ddlDepart.SelectedValue == "94,166,196,200")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
            Panal_AllUC.Visible = false;
            ProductionReport_LineHourWiseViewUC1.Visible = false;
        }
        else
        {
            Panal_AllUC.Visible = false;
            ProductionReport_LineHourWiseViewUC1.Visible = true;
            ProductionReport_LineHourWiseViewUC1.BindGrid();
        }
    }

    protected void btnGraph_Click(object sender, EventArgs e)
    {
        Is_LastEvent = 0;
        if (ddlPremises.SelectedItem.Text == "All")
        {
            Is_LinePlanFirstVisit = "Yes";
            Is_LineAvalibilityFirstVisit = "Yes";
        }
        LoadOnLinePlan = "No";
        LoadOnLineAvalablity = "No";
        tbl_All.Visible = true;
        SetColorForExecute(0);

        if (ddlPremises.SelectedItem.Text == "All")
        {
            if (ddlDepart.SelectedValue == "0")
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Comming Soon...');", true);
            else
            {
                Session["Graph"] = null;
                ShowGraph("");
            }
        }
        else
        {
            if (ddlDepart.SelectedValue == "5")
            {
                Session["Graph"] = 1;
                ShowGraph(ddlPremises.SelectedValue);
            }
            else if (ddlDepart.SelectedValue == "0")
            {
                Panal_AllUC.Visible = true;
                ProductionReport_LineHourWiseViewUC1.Visible = false;
                ShowDeptGraph();
            }
            else if (ddlDepart.SelectedValue == "94,166,196,200")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
                Panal_AllUC.Visible = false;
                ProductionReport_LineHourWiseViewUC1.Visible = false;
            }
            else
            {
                Panal_AllUC.Visible = false;
                ProductionReport_LineHourWiseViewUC1.Visible = true;
                ProductionReport_LineHourWiseViewUC1.BindGrid();
            }
        }


    }

    protected void btnLinePlan_Click(object sender, EventArgs e)
    {
        try
        {

            if (ddlPremises.SelectedItem.Text == "All" && LinePlan1.Visible == false)
            {
                Is_LineAvalibilityFirstVisit = "Yes";
            }
            SetColorForExecute(0);
            if (Is_LinePlanFirstVisit != "Yes")
            {
                tbl_All.Visible = true;
                if (LinePlan1.Visible == false)
                {
                    LinePlan_Available1.Visible = false;
                    txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                    txtDateTo.Text = DateTime.Now.AddDays(30).ToString("dd-MMM-yyyy");
                }

                ProductionReportUC1.Visible = false;
                Panal_Graph.Visible = false;
                Graph_DeptWise1.Visible = false;
                txtDateTo.Visible = true;

                Panal_AllUC.Visible = true;
                ProductionReport_LineHourWiseViewUC1.Visible = false;
                LinePlan1.Visible = true;
                LinePlan1.FillData(GetPermises(), txtDate.Text, txtDateTo.Text);
                ddlPremises.OpenDropDownOnLoad = false;
                LoadOnLineAvalablity = "No";
            }
            else
            {
                if (ddlPremises.SelectedItem.Text == "All" && LinePlan1.Visible == false)
                {
                    Is_LinePlanFirstVisit = "No";
                    tbl_All.Visible = false;
                    ddlPremises.OpenDropDownOnLoad = true;
                    LoadOnLinePlan = "Yes";

                }
                else
                {
                    tbl_All.Visible = true;
                    if (LinePlan1.Visible == false)
                    {
                        LinePlan_Available1.Visible = false;
                        txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                        txtDateTo.Text = DateTime.Now.AddDays(30).ToString("dd-MMM-yyyy");
                    }

                    ProductionReportUC1.Visible = false;
                    Panal_Graph.Visible = false;
                    Graph_DeptWise1.Visible = false;
                    txtDateTo.Visible = true;

                    Panal_AllUC.Visible = true;
                    ProductionReport_LineHourWiseViewUC1.Visible = false;
                    LinePlan1.Visible = true;
                    LinePlan1.FillData(GetPermises(), txtDate.Text, txtDateTo.Text);
                    ddlPremises.OpenDropDownOnLoad = false;
                    LoadOnLineAvalablity = "No";

                }
            }

            Is_LastEvent = 1;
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

    #region Methods : Bind Detail
    public void BindGrid()
    {
        Session["ActiveBtn"] = "Detail";
        Panal_AllUC.Visible = true;
        ProductionReport_LineHourWiseViewUC1.Visible = false;

        ProductionReportUC1.Visible = true;
        LinePlan1.Visible = false;
        Panal_Graph.Visible = false;
        Graph_DeptWise1.Visible = false;
        txtDateTo.Visible = false;
        LinePlan_Available1.Visible = false;

        lbl_Date.Text = "Date : " + txtDate.Text;
        lbl_Dept.Text = "  |  Department : " + ddlDepart.SelectedItem.Text;
        lbl_Date.Visible = true;
        lbl_Dept.Visible = true;
        try
        {
            ProductionReportUC1.BindGrid();
        }
        catch
        {
        }
    }

    #endregion

    #region Textbox Change Event & Dropdown Selected INdix Event
    protected void txtDate_TextChanged(object sender, EventArgs e)
    {
        SetColorForExecute(1);
        if (lblholidays.Text != "")
        {
            if (DateTime.Parse(txtDate.Text) == DateTime.Parse(lblholidays.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Selected Date Is Holiday Date.Please Choose Another Date');", true);
                txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            }
        }
        //if (ProductionReportUC1.Visible == true && Session["ActiveBtn"].ToString() == "Detail")
        //{
        //    if (ddlDepart.SelectedValue == "5")
        //    {
        //        Panal_AllUC.Visible = true;
        //        ProductionReport_LineHourWiseViewUC1.Visible = false;
        //        BindGrid();
        //    }
        //    else if (ddlDepart.SelectedValue == "94,166,196,200")
        //    {
        //        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
        //        Panal_AllUC.Visible = false;
        //        ProductionReport_LineHourWiseViewUC1.Visible = false;
        //    }
        //    else
        //    {
        //        Panal_AllUC.Visible = false;
        //        ProductionReport_LineHourWiseViewUC1.Visible = true;
        //        ProductionReport_LineHourWiseViewUC1.BindGrid();
        //    }
        //}
        //else if (Panal_Graph.Visible == true && Session["ActiveBtn"].ToString() == "Graph")
        //{
        //    if (ddlPremises.SelectedItem.Text == "All")
        //    {
        //        if (Session["ActiveBtn"].ToString() == "Graph")
        //            ShowGraph("");
        //        else
        //            if (ddlDepart.SelectedValue == "5")
        //            {

        //                Panal_AllUC.Visible = true;
        //                ProductionReport_LineHourWiseViewUC1.Visible = false;
        //                if (Session["ActiveBtn"].ToString() == "Graph")
        //                    ShowDeptGraph();
        //                else
        //                    BindGrid();

        //            }
        //            else if (ddlDepart.SelectedValue == "94,166,196,200")
        //            {
        //                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
        //                Panal_AllUC.Visible = false;
        //                ProductionReport_LineHourWiseViewUC1.Visible = false;
        //            }
        //            else
        //            {
        //                Panal_AllUC.Visible = false;
        //                ProductionReport_LineHourWiseViewUC1.Visible = true;
        //                ProductionReport_LineHourWiseViewUC1.BindGrid();
        //            }
        //    }
        //    else
        //    {
        //        if (ddlDepart.SelectedValue == "5")
        //        {

        //            Panal_AllUC.Visible = true;
        //            ProductionReport_LineHourWiseViewUC1.Visible = false;

        //            if (Session["ActiveBtn"].ToString() == "Graph")
        //                ShowDeptGraph();
        //            else
        //                BindGrid();
        //        }
        //        else if (ddlDepart.SelectedValue == "94,166,196,200")
        //        {
        //            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
        //            Panal_AllUC.Visible = false;
        //            ProductionReport_LineHourWiseViewUC1.Visible = false;
        //        }
        //        else
        //        {
        //            Panal_AllUC.Visible = false;
        //            ProductionReport_LineHourWiseViewUC1.Visible = true;
        //            ProductionReport_LineHourWiseViewUC1.BindGrid();
        //        }
        //    }

        //}
        //else
        //{
        //    if (LinePlan1.Visible == true)
        //    {
        //        if (ddlDepart.SelectedValue == "5")
        //        {
        //            Panal_AllUC.Visible = true;
        //            ProductionReport_LineHourWiseViewUC1.Visible = false;
        //            LinePlan1.Visible = true;
        //            LinePlan1.FillData(GetPermises(), txtDate.Text, txtDateTo.Text);
        //        }
        //        else if (ddlDepart.SelectedValue == "94,166,196,200")
        //        {
        //            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
        //            Panal_AllUC.Visible = false;
        //            ProductionReport_LineHourWiseViewUC1.Visible = false;
        //        }
        //        else
        //        {
        //            Panal_AllUC.Visible = false;
        //            ProductionReport_LineHourWiseViewUC1.Visible = true;
        //            ProductionReport_LineHourWiseViewUC1.BindGrid();
        //        }

        //    }
        //    else
        //    {
        //        if (ddlPremises.SelectedItem.Text == "All")
        //        {
        //            if (Session["ActiveBtn"].ToString() == "Graph")
        //                ShowGraph("");
        //            else
        //                BindGrid();
        //        }
        //        else
        //        {
        //            if (ddlDepart.SelectedValue == "5")
        //            {

        //                Panal_AllUC.Visible = true;
        //                ProductionReport_LineHourWiseViewUC1.Visible = false;
        //                if (Session["ActiveBtn"].ToString() == "Graph")
        //                    ShowDeptGraph();
        //                else
        //                    BindGrid();
        //            }
        //            else if (ddlDepart.SelectedValue == "94,166,196,200")
        //            {
        //                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
        //                Panal_AllUC.Visible = false;
        //                ProductionReport_LineHourWiseViewUC1.Visible = false;
        //            }
        //            else
        //            {
        //                Panal_AllUC.Visible = false;
        //                ProductionReport_LineHourWiseViewUC1.Visible = true;
        //                ProductionReport_LineHourWiseViewUC1.BindGrid();
        //            }
        //        }

        //    }
        //}
    }

    public void SetColorForExecute(int Status)
    {

        if (Status == 1)
        {
            btnGraph.BackColor = System.Drawing.Color.OrangeRed;
            BtnView.BackColor = System.Drawing.Color.OrangeRed;
            btn_LinePlan_Avaliable.BackColor = System.Drawing.Color.OrangeRed;
            btnLinePlan.BackColor = System.Drawing.Color.OrangeRed;
        }
        else
        {
            btnGraph.BackColor = btnOBDownload.BackColor;
            BtnView.BackColor = btnOBDownload.BackColor;
            btn_LinePlan_Avaliable.BackColor = btnOBDownload.BackColor;
            btnLinePlan.BackColor = btnOBDownload.BackColor;
        }
    }

    protected void ddlPremises_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlPremises.OpenDropDownOnLoad = false;
        if (LoadOnLinePlan == "Yes")
        {
            tbl_All.Visible = true;
            if (LinePlan1.Visible == false)
            {
                LinePlan_Available1.Visible = false;
                //ddlPremises.Items.RemoveAt(0);
                //ddlPremises.SelectedValue = Session["CookieConnection"].ToString().Trim();
                txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                txtDateTo.Text = DateTime.Now.AddDays(30).ToString("dd-MMM-yyyy");
            }

            ProductionReportUC1.Visible = false;
            Panal_Graph.Visible = false;
            Graph_DeptWise1.Visible = false;
            txtDateTo.Visible = true;

            Panal_AllUC.Visible = true;
            ProductionReport_LineHourWiseViewUC1.Visible = false;
            LinePlan1.Visible = true;
            LinePlan1.FillData(GetPermises(), txtDate.Text, txtDateTo.Text);
            LoadOnLinePlan = "No";
        }
        else if (LoadOnLineAvalablity == "Yes")
        {
            tbl_All.Visible = true;
            if (LinePlan_Available1.Visible == false)
            {
                LinePlan1.Visible = false;
                //ddlPremises.Items.RemoveAt(0);
                //ddlPremises.SelectedValue = Session["CookieConnection"].ToString().Trim();
                txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                txtDateTo.Text = DateTime.Now.AddDays(30).ToString("dd-MMM-yyyy");
            }

            LinePlan_Availble();
            LoadOnLineAvalablity = "No";
        }
        else
        {
            SetColorForExecute(1);
        }

    }

    protected void ddlDepart_SelectedIndexChanged(object sender, EventArgs e)
    {

        SetColorForExecute(1);

        //////string str_Permises = ddlPremises.SelectedValue;
        //////DataTable Dt = new DataTable();
        //////Dt = a.GetPremises(ddlDepart.SelectedValue);
        //////ddlPremises.DataSource = Dt;
        //////ddlPremises.DataTextField = "PREMISES";
        //////ddlPremises.DataValueField = "CompCode";
        //////ddlPremises.DataBind();
        //////try
        //////{
        //////    ddlPremises.SelectedValue = str_Permises;
        //////}
        //////catch

        //////{ }

        //////if (ProductionReportUC1.Visible == true && Session["ActiveBtn"].ToString() == "Detail")
        //////{
        //////    if (ddlDepart.SelectedValue == "5")
        //////    {
        //////        Panal_AllUC.Visible = true;
        //////        ProductionReport_LineHourWiseViewUC1.Visible = false;
        //////        BindGrid();
        //////    }
        //////    else if (ddlDepart.SelectedValue == "94,166,196,200")
        //////    {
        //////        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
        //////        Panal_AllUC.Visible = false;
        //////        ProductionReport_LineHourWiseViewUC1.Visible = false;
        //////    }
        //////    else
        //////    {
        //////        Panal_AllUC.Visible = false;
        //////        ProductionReport_LineHourWiseViewUC1.Visible = true;
        //////        ProductionReport_LineHourWiseViewUC1.BindGrid();
        //////    }
        //////}
        //////else if (Panal_Graph.Visible == true && Session["ActiveBtn"].ToString() == "Graph")
        //////{
        //////    if (ddlPremises.SelectedItem.Text == "All")
        //////    {
        //////        if (Session["ActiveBtn"].ToString() == "Graph")
        //////            ShowGraph("");
        //////        else
        //////            if (ddlDepart.SelectedValue == "5")
        //////            {

        //////                Panal_AllUC.Visible = true;
        //////                ProductionReport_LineHourWiseViewUC1.Visible = false;
        //////                if (Session["ActiveBtn"].ToString() == "Graph")
        //////                    ShowDeptGraph();
        //////                else
        //////                    BindGrid();

        //////            }
        //////            else if (ddlDepart.SelectedValue == "94,166,196,200")
        //////            {
        //////                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
        //////                Panal_AllUC.Visible = false;
        //////                ProductionReport_LineHourWiseViewUC1.Visible = false;
        //////            }
        //////            else
        //////            {
        //////                Panal_AllUC.Visible = false;
        //////                ProductionReport_LineHourWiseViewUC1.Visible = true;
        //////                ProductionReport_LineHourWiseViewUC1.BindGrid();
        //////            }
        //////    }
        //////    else
        //////    {
        //////        if (ddlDepart.SelectedValue == "5")
        //////        {

        //////            Panal_AllUC.Visible = true;
        //////            ProductionReport_LineHourWiseViewUC1.Visible = false;

        //////            if (Session["ActiveBtn"].ToString() == "Graph")
        //////                ShowDeptGraph();
        //////            else
        //////                if (ddlDepart.SelectedValue == "5")
        //////                {

        //////                    Panal_AllUC.Visible = true;
        //////                    ProductionReport_LineHourWiseViewUC1.Visible = false;
        //////                    if (Session["ActiveBtn"].ToString() == "Graph")
        //////                        ShowDeptGraph();
        //////                    else
        //////                        BindGrid();

        //////                }
        //////                else if (ddlDepart.SelectedValue == "94,166,196,200")
        //////                {
        //////                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
        //////                    Panal_AllUC.Visible = false;
        //////                    ProductionReport_LineHourWiseViewUC1.Visible = false;
        //////                }
        //////                else
        //////                {
        //////                    Panal_AllUC.Visible = false;
        //////                    ProductionReport_LineHourWiseViewUC1.Visible = true;
        //////                    ProductionReport_LineHourWiseViewUC1.BindGrid();
        //////                }
        //////        }
        //////        else if (ddlDepart.SelectedValue == "94,166,196,200")
        //////        {
        //////            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
        //////            Panal_AllUC.Visible = false;
        //////            ProductionReport_LineHourWiseViewUC1.Visible = false;
        //////        }
        //////        else
        //////        {
        //////            Panal_AllUC.Visible = false;
        //////            ProductionReport_LineHourWiseViewUC1.Visible = true;
        //////            ProductionReport_LineHourWiseViewUC1.BindGrid();
        //////        }
        //////    }
        //////}
        //////else
        //////{
        //////    if (LinePlan1.Visible == true)
        //////    {
        //////        if (ddlDepart.SelectedValue == "5")
        //////        {
        //////            Panal_AllUC.Visible = true;
        //////            ProductionReport_LineHourWiseViewUC1.Visible = false;
        //////            LinePlan1.Visible = true;
        //////            LinePlan1.FillData(GetPermises(), txtDate.Text, txtDateTo.Text);
        //////        }
        //////        else if (ddlDepart.SelectedValue == "94,166,196,200")
        //////        {
        //////            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
        //////            Panal_AllUC.Visible = false;
        //////            ProductionReport_LineHourWiseViewUC1.Visible = false;
        //////        }
        //////        else
        //////        {
        //////            Panal_AllUC.Visible = false;
        //////            ProductionReport_LineHourWiseViewUC1.Visible = true;
        //////            ProductionReport_LineHourWiseViewUC1.BindGrid();
        //////        }
        //////    }
        //////    else
        //////    {
        //////        if (ddlPremises.SelectedItem.Text == "All")
        //////        {
        //////            if (Session["ActiveBtn"].ToString() == "Graph")
        //////                ShowGraph("");
        //////            else
        //////                if (ddlDepart.SelectedValue == "5")
        //////                {

        //////                    Panal_AllUC.Visible = true;
        //////                    ProductionReport_LineHourWiseViewUC1.Visible = false;
        //////                    if (Session["ActiveBtn"].ToString() == "Graph")
        //////                        ShowDeptGraph();
        //////                    else
        //////                        BindGrid();

        //////                }
        //////                else if (ddlDepart.SelectedValue == "94,166,196,200")
        //////                {
        //////                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
        //////                    Panal_AllUC.Visible = false;
        //////                    ProductionReport_LineHourWiseViewUC1.Visible = false;
        //////                }
        //////                else
        //////                {
        //////                    Panal_AllUC.Visible = false;
        //////                    ProductionReport_LineHourWiseViewUC1.Visible = true;
        //////                    ProductionReport_LineHourWiseViewUC1.BindGrid();
        //////                }
        //////        }
        //////        else
        //////        {
        //////            if (ddlDepart.SelectedValue == "5")
        //////            {

        //////                Panal_AllUC.Visible = true;
        //////                ProductionReport_LineHourWiseViewUC1.Visible = false;
        //////                if (Session["ActiveBtn"].ToString() == "Graph")
        //////                    ShowDeptGraph();
        //////                else
        //////                    BindGrid();

        //////            }
        //////            else if (ddlDepart.SelectedValue == "94,166,196,200")
        //////            {
        //////                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
        //////                Panal_AllUC.Visible = false;
        //////                ProductionReport_LineHourWiseViewUC1.Visible = false;
        //////            }
        //////            else
        //////            {
        //////                Panal_AllUC.Visible = false;
        //////                ProductionReport_LineHourWiseViewUC1.Visible = true;
        //////                ProductionReport_LineHourWiseViewUC1.BindGrid();
        //////            }
        //////        }

        //////    }
        //////}
    }

    protected void txtDateTo_TextChanged(object sender, EventArgs e)
    {

        if (ProductionReportUC1.Visible == true && Session["ActiveBtn"].ToString() == "Detail")
        {
            if (ddlDepart.SelectedValue == "5")
            {
                Panal_AllUC.Visible = true;
                ProductionReport_LineHourWiseViewUC1.Visible = false;
                BindGrid();
            }
            else if (ddlDepart.SelectedValue == "94,166,196,200")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
                Panal_AllUC.Visible = false;
                ProductionReport_LineHourWiseViewUC1.Visible = false;
            }
            else
            {
                Panal_AllUC.Visible = false;
                ProductionReport_LineHourWiseViewUC1.Visible = true;
                ProductionReport_LineHourWiseViewUC1.BindGrid();
            }
        }
        else if (Panal_Graph.Visible == true && Session["ActiveBtn"].ToString() == "Graph")
        {
            if (ddlPremises.SelectedItem.Text == "All")
            {
                if (Session["ActiveBtn"].ToString() == "Graph")
                    ShowGraph("");
                else
                    if (ddlDepart.SelectedValue == "5")
                    {

                        Panal_AllUC.Visible = true;
                        ProductionReport_LineHourWiseViewUC1.Visible = false;
                        if (Session["ActiveBtn"].ToString() == "Graph")
                            ShowDeptGraph();
                        else
                            BindGrid();

                    }
                    else if (ddlDepart.SelectedValue == "94,166,196,200")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
                        Panal_AllUC.Visible = false;
                        ProductionReport_LineHourWiseViewUC1.Visible = false;
                    }
                    else
                    {
                        Panal_AllUC.Visible = false;
                        ProductionReport_LineHourWiseViewUC1.Visible = true;
                        ProductionReport_LineHourWiseViewUC1.BindGrid();
                    }
            }
            else
            {
                if (ddlDepart.SelectedValue == "5")
                {

                    Panal_AllUC.Visible = true;
                    ProductionReport_LineHourWiseViewUC1.Visible = false;
                    if (Session["ActiveBtn"].ToString() == "Graph")
                        ShowDeptGraph();
                    else
                        BindGrid();
                }
                else if (ddlDepart.SelectedValue == "94,166,196,200")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
                    Panal_AllUC.Visible = false;
                    ProductionReport_LineHourWiseViewUC1.Visible = false;
                }
                else
                {
                    Panal_AllUC.Visible = false;
                    ProductionReport_LineHourWiseViewUC1.Visible = true;
                    ProductionReport_LineHourWiseViewUC1.BindGrid();
                }
            }

        }
        else
        {
            if (LinePlan1.Visible == true)
            {
                if (ddlDepart.SelectedValue == "5")
                {
                    Panal_AllUC.Visible = true;
                    ProductionReport_LineHourWiseViewUC1.Visible = false;
                    LinePlan1.Visible = true;
                    LinePlan1.FillData(GetPermises(), txtDate.Text, txtDateTo.Text);
                }
                else if (ddlDepart.SelectedValue == "94,166,196,200")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
                    Panal_AllUC.Visible = false;
                    ProductionReport_LineHourWiseViewUC1.Visible = false;
                }
                else
                {
                    Panal_AllUC.Visible = false;
                    ProductionReport_LineHourWiseViewUC1.Visible = true;
                    ProductionReport_LineHourWiseViewUC1.BindGrid();
                }
            }
            else
            {
                if (ddlPremises.SelectedItem.Text == "All")
                {
                    if (Session["ActiveBtn"].ToString() == "Graph")
                        ShowGraph("");
                    else
                        if (ddlDepart.SelectedValue == "5")
                        {

                            Panal_AllUC.Visible = true;
                            ProductionReport_LineHourWiseViewUC1.Visible = false;
                            if (Session["ActiveBtn"].ToString() == "Graph")
                                ShowDeptGraph();
                            else
                                BindGrid();

                        }
                        else if (ddlDepart.SelectedValue == "94,166,196,200")
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
                            Panal_AllUC.Visible = false;
                            ProductionReport_LineHourWiseViewUC1.Visible = false;
                        }
                        else
                        {
                            Panal_AllUC.Visible = false;
                            ProductionReport_LineHourWiseViewUC1.Visible = true;
                            ProductionReport_LineHourWiseViewUC1.BindGrid();
                        }
                }
                else
                {
                    if (ddlDepart.SelectedValue == "5")
                    {

                        Panal_AllUC.Visible = true;
                        ProductionReport_LineHourWiseViewUC1.Visible = false;
                        if (Session["ActiveBtn"].ToString() == "Graph")
                            ShowDeptGraph();
                        else
                            BindGrid();
                    }
                    else if (ddlDepart.SelectedValue == "94,166,196,200")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
                        Panal_AllUC.Visible = false;
                        ProductionReport_LineHourWiseViewUC1.Visible = false;
                    }
                    else
                    {
                        Panal_AllUC.Visible = false;
                        ProductionReport_LineHourWiseViewUC1.Visible = true;
                        ProductionReport_LineHourWiseViewUC1.BindGrid();
                    }
                }

            }
        }
    }
    #endregion

    #region Methods : Show Graph
    public void ShowGraph(string compcode)
    {
        Panal_AllUC.Visible = true;
        ProductionReport_LineHourWiseViewUC1.Visible = false;

        Session["ActiveBtn"] = "Graph";


        ProductionReportUC1.Visible = false;
        Panal_Graph.Visible = true;
        LinePlan1.Visible = false;
        Graph_DeptWise1.Visible = false;
        txtDateTo.Visible = false;
        LinePlan_Available1.Visible = false;

        lbl_Date.Text = "Date : " + txtDate.Text;
        lbl_Dept.Text = "Department : " + ddlDepart.SelectedItem.Text;
        lbl_Date.Visible = false;
        lbl_Dept.Visible = false;
        try
        {

            Graph_PremisesWise1.ShowGraph(compcode);


        }
        catch
        {
        }
    }

    public void ShowDeptGraph()
    {
        ProductionReportUC1.Visible = false;
        Panal_Graph.Visible = true;
        LinePlan1.Visible = false;
        Graph_DeptWise1.Visible = false;
        txtDateTo.Visible = false;
        LinePlan_Available1.Visible = false;

        lbl_Date.Text = "Date : " + txtDate.Text;
        lbl_Dept.Text = "Department : " + ddlDepart.SelectedItem.Text;
        lbl_Date.Visible = false;
        lbl_Dept.Visible = false;
        try
        {

            BindDepartment_Graph(ddlPremises.SelectedValue);



        }
        catch
        {
        }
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

    public void BindDepartment_Graph(string Compcode)
    {
        try
        {
            Graph_DeptWise1.Visible = true;
            Panal_Graph.Visible = false;
            ProductionReportUC1.Visible = false;
            LinePlan1.Visible = false;
            txtDateTo.Visible = false;
            LinePlan_Available1.Visible = false;

            Graph_DeptWise1.BindGrid(txtDate.Text, Compcode);
        }
        catch
        {
        }
    }

    public void BindGraph(string abc)
    {
        try
        {

            //txtDate.Text = DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");
            ddlPremises.SelectedIndex = 0;

            if (ddlPremises.SelectedItem.Text == "All")
                ShowGraph("");
            else
                ShowDeptGraph();
        }
        catch
        {
        }
    }

    protected void btnSalesGraph_Click(object sender, EventArgs e)
    {
        try
        {
            string url = "../../../ShippedOrders/Graph/SalesGraph/DefaultPopup.aspx?Mode=Premises";
            string s = "window.open('" + url + "', 'Popup', 'width=860,height=630,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
        }
        catch
        {
        }
    }

    public void HourwiseProduction(string Dept, string compcode)
    {
        try
        {
            ddlDepart.SelectedValue = Dept;
            DataTable Dt = new DataTable();
            Dt = a.GetPremises(ddlDepart.SelectedValue);
            ddlPremises.DataSource = Dt;
            ddlPremises.DataTextField = "PREMISES";
            ddlPremises.DataValueField = "CompCode";
            ddlPremises.DataBind();
            ddlPremises.SelectedValue = compcode;
            if (ddlDepart.SelectedValue == "5")
            {
                Panal_AllUC.Visible = true;
                ProductionReport_LineHourWiseViewUC1.Visible = false;

            }
            else if (ddlDepart.SelectedValue == "94,166,196,200")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
                Panal_AllUC.Visible = false;
                ProductionReport_LineHourWiseViewUC1.Visible = false;

            }
            else
            {

                Panal_AllUC.Visible = false;
                ProductionReport_LineHourWiseViewUC1.Visible = true;
                ProductionReport_LineHourWiseViewUC1.BindGrid();
            }
        }
        catch
        {
        }
    }

    public void LinePlan()
    {
        ProductionReportUC1.Visible = false;
        Panal_Graph.Visible = false;
        Graph_DeptWise1.Visible = false;
        txtDateTo.Visible = true;
        if (ddlDepart.SelectedValue == "5")
        {
            Panal_AllUC.Visible = true;
            ProductionReport_LineHourWiseViewUC1.Visible = false;
            LinePlan1.Visible = true;
            LinePlan1.FillData(GetPermises(), txtDate.Text, txtDateTo.Text);
            LinePlan_Available1.Visible = false;
        }
        else if (ddlDepart.SelectedValue == "94,166,196,200")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
            Panal_AllUC.Visible = false;
            ProductionReport_LineHourWiseViewUC1.Visible = false;
        }
        else
        {
            Panal_AllUC.Visible = false;
            ProductionReport_LineHourWiseViewUC1.Visible = true;
            ProductionReport_LineHourWiseViewUC1.BindGrid();
        }
    }

    protected void btn_LinePlan_Avaliable_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlPremises.SelectedItem.Text == "All")
            {
                Is_LinePlanFirstVisit = "Yes";
            }
            SetColorForExecute(0);
            if (Is_LineAvalibilityFirstVisit != "Yes")
            {
                tbl_All.Visible = true;
                if (LinePlan_Available1.Visible == false)
                {
                    LinePlan1.Visible = false;
                    //ddlPremises.Items.RemoveAt(0);
                    //ddlPremises.SelectedValue = Session["CookieConnection"].ToString().Trim();
                    txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                    txtDateTo.Text = DateTime.Now.AddDays(30).ToString("dd-MMM-yyyy");
                }

                LinePlan_Availble();
                ddlPremises.OpenDropDownOnLoad = false;
                LoadOnLinePlan = "No";
            }
            else
            {
                if (ddlPremises.SelectedItem.Text == "All")
                {
                    Is_LineAvalibilityFirstVisit = "No";
                    tbl_All.Visible = false;
                    ddlPremises.OpenDropDownOnLoad = true;
                    LoadOnLineAvalablity = "Yes";
                }
                else
                {
                    tbl_All.Visible = true;
                    if (LinePlan_Available1.Visible == false)
                    {
                        LinePlan1.Visible = false;
                        //ddlPremises.Items.RemoveAt(0);
                        //ddlPremises.SelectedValue = Session["CookieConnection"].ToString().Trim();
                        txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                        txtDateTo.Text = DateTime.Now.AddDays(30).ToString("dd-MMM-yyyy");
                    }

                    LinePlan_Availble();
                    ddlPremises.OpenDropDownOnLoad = false;
                    LoadOnLinePlan = "No";
                }
            }

        }
        catch
        {

        }
    }

    public void LinePlan_Availble()
    {
        ProductionReportUC1.Visible = false;
        Panal_Graph.Visible = false;
        Graph_DeptWise1.Visible = false;
        txtDateTo.Visible = true;
        if (ddlDepart.SelectedValue == "5")
        {
            Panal_AllUC.Visible = true;
            ProductionReport_LineHourWiseViewUC1.Visible = false;
            LinePlan1.Visible = false;
            LinePlan_Available1.Visible = true;
            LinePlan_Available1.FillData(GetPermises(), txtDate.Text, txtDateTo.Text);

        }
        else if (ddlDepart.SelectedValue == "94,166,196,200")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Production Not Available.');", true);
            Panal_AllUC.Visible = false;
            ProductionReport_LineHourWiseViewUC1.Visible = false;
        }
        else
        {
            Panal_AllUC.Visible = false;
            ProductionReport_LineHourWiseViewUC1.Visible = true;
            ProductionReport_LineHourWiseViewUC1.BindGrid();
        }
    }

    protected void btnShipmentAnalysis_Click(object sender, EventArgs e)
    {
        try
        {
            string url = "../../../ShippedOrders/Graph/SalesGraph/DefaultPopup.aspx?Mode=Shipment";
            string s = "window.open('" + url + "', 'Popup', 'width=860,height=630,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
        }
        catch
        {
        }
    }
}