using CrystalDecisions.CrystalReports.Engine;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_DailyProduction_Report : System.Web.UI.Page
{

    ReportDocument TPTDoc = new ReportDocument();
    string Compcode = "";
    string ReportDate = "";
    string ReportLine = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            if (Session.Count > 0)
            {
                ////if (Request.QueryString["Login"] != null)
                ////{
                ////    Session["LoginName"] = Request.QueryString["Login"].ToString();
                ////    Session["CompanyName"] = Request.QueryString["CompName"].ToString().Replace("*", "&");
                ////    Session["CookieConnection"] = Request.QueryString["CookieConnection"].ToString();
                ////}
                ////else
                ////{
                ////    string Reportportno = ConfigurationManager.AppSettings["Reportportno"].ToString();
                ////    string Login = Session["LoginName"].ToString();
                ////    string CompName = Session["CompanyName"].ToString();
                ////    string CookieConnection = Session["CookieConnection"].ToString();
                ////    string url = Reportportno + Request.RawUrl + "&Login=" + Login + "&CompName=" + CompName.Replace("&", "*") + "&CookieConnection=" + CookieConnection;
                ////    Response.Redirect(url, false);        //write redirect
                ////    Context.ApplicationInstance.CompleteRequest();
                ////}

                if (Session["CookieConnection"] != null)
                {

                    GGWebService a = new GGWebService();
                    DataTable dt = a.GetPremises("5");
                    DDLPremises.DataSource = dt;
                    DDLPremises.DataTextField = "N_CompCode";
                    DDLPremises.DataValueField = "compcode";
                    DDLPremises.DataBind();

                    try
                    {
                        //DDLPremises.SelectedValue = DDLPremises.Items.FindByText(Session["CookieConnection"].ToString()).Value;
                        DDLPremises.SelectedValue = Session["CookieConnection"].ToString();
                        BindFloor(DDLPremises.SelectedValue);
                    }
                    catch { }                   

                    if (Session["UserProfile"].ToString().ToUpper() != "ADMIN")
                    {
                        DDLPremises.Enabled = false;
                    }

                    CalendarExtender1.EndDate = DateTime.Now.AddDays(0);
                    txtdate.Text = DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");

                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
                return;
            }


            Compcode = DDLPremises.SelectedItem.Text;
            ReportDate = txtdate.Text;

          //  BindReport();
        }
        else
        {

            // BindReport();
        }

    }

    public DataSet GetData()
    {
        int ReportType = 1;
        if (RdCheckBox.Checked) 
        {
            ReportType = 2;
        }
        DataSet dt = new DataSet();
        string str = "Sp_DailyProductionReport '" + DDLPremises.SelectedValue + "','" + txtdate.Text + "' ,'" + ReportType + "'";//RdDatatype.SelectedValue
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        return dt;
    }

    protected void Page_Init(object sender, EventArgs e)
    {
    //    if (Session["InRept"] != null)
    //    {
    //        ReportDocument doc = (ReportDocument)Session["InRept"];
    //        CrystalReportViewer2.ReportSource = doc;
    //    }
    }

    protected void _reportViewer_DataBinding(object sender, EventArgs e)
    {
        //if (!IsPostBack)
        //{
        //    //ReportDocument crystalReportDocument = new ReportDocumment();
        //    TPTDoc.SetDataSource(Session["ReportDocument"]);
        //    CrystalReportViewer2.ReportSource = TPTDoc;

        //}
        //else
        //{
        //   // ReportDocument doc = (ReportDocument)Session["ReportDocument"];
        //    CrystalReportViewer2.ReportSource = TPTDoc;
        //}
    }

    protected void CrystalReportViewer2_Unload(object sender, EventArgs e)
    {
        //    TPTDoc.Close();
        //    TPTDoc.Dispose();
    }
    //protected void Page_Unload(object sender, EventArgs e)
    //{
    //    if (TPTDoc != null)
    //    {
    //        TPTDoc.Close();
    //        TPTDoc.Dispose();
    //    }
    //}
    protected void chprint_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindReport();
    }
    public void BindReport()
    {
        int ReportType = 1;
        if (RdCheckBox.Checked)
        {
            ReportType = 2;
        }
        //RdDatatype.SelectedValue 
        iframe.Attributes.Add("src", "/Reports/ReportGetData.aspx?Premises=" + DDLPremises.SelectedValue + "&Date=" + txtdate.Text
            + "&RDateType=" + ReportType + "&Floor=" + DDLFloor.SelectedValue + "&ReportName=DailyProductionReport");

        //string LoginName = Session["LoginName"].ToString();
        //DataSet ds = GetData();

        //if (ds.Tables.Count > 1) 
        //{

        //    Session["ReportDocument"] = ds.Tables[0];
        //    CrystalReportViewer2.Visible = true;
        //    if (int.Parse(ds.Tables[1].Rows[0][0].ToString()) <= 8)
        //        TPTDoc.Load(Server.MapPath("DailyProdReport.rpt"));
        //    else if (int.Parse(ds.Tables[1].Rows[0][0].ToString()) > 8 && int.Parse(ds.Tables[1].Rows[0][0].ToString()) <= 14)
        //        TPTDoc.Load(Server.MapPath("DailyProdReport14.rpt"));
        //    else
        //        TPTDoc.Load(Server.MapPath("DailyProdReport24.rpt"));

        //    string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
        //    string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
        //    string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
        //    string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

        //    TPTDoc.Database.Tables[0].SetDataSource(ds.Tables[0]);
        //    TPTDoc.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
        //    CrystalReportViewer2.ReportSource = TPTDoc;

        //    TPTDoc.SetParameterValue("Compcode", DDLPremises.SelectedItem.Text);
        //    TPTDoc.SetParameterValue("ReportDate", txtdate.Text);
        //    TPTDoc.SetParameterValue("PrintBy", LoginName);

        //    Session["InRept"] = TPTDoc;

        //}
        //else
        //{
        //    CrystalReportViewer2.Visible = false;
        //}

    }
    protected void btnshow_Click(object sender, EventArgs e)
    {
        BindReport();

    }

    public void BindFloor(string compcode)
    {
        GGWebService a = new GGWebService();
        DataTable dt = a.GetPremisesFloor("SEWING", compcode);
        if (dt.Rows.Count > 0)
        {
            DDLFloor.DataSource = dt;
            DDLFloor.DataTextField = "FloorAlias";
            DDLFloor.DataValueField = "FloorAlias";
            DDLFloor.DataBind();
        }
    }

    protected void DDLPremises_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindFloor(DDLPremises.SelectedValue);
    }
}