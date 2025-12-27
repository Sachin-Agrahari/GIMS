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

public partial class Reports_DailyIncentive_Report : System.Web.UI.Page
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
                //if (Request.QueryString["Login"] != null)
                //{
                //    Session["LoginName"] = Request.QueryString["Login"].ToString();
                //    Session["CompanyName"] = Request.QueryString["CompName"].ToString();
                //    Session["CookieConnection"] = Request.QueryString["CookieConnection"].ToString();
                //}
                //else
                //{
                //    string Reportportno = ConfigurationManager.AppSettings["Reportportno"].ToString();
                //    string Login = Session["LoginName"].ToString();
                //    string CompName = Session["CompanyName"].ToString();
                //    string CookieConnection = Session["CookieConnection"].ToString();
                //    string url = Reportportno + Request.RawUrl + "?Login=" + Login + "&CompName=" + CompName + "&CookieConnection=" + CookieConnection;
                //    Response.Redirect(url);
                //}  

                if (Session["CookieConnection"] != null)
                {
                    GGWebService a = new GGWebService();      
                    DataTable dt = a.GetPremises("5");
                    DDLPremises.DataSource = dt;
                    DDLPremises.DataTextField = "PREMISES";
                    DDLPremises.DataValueField = "CompCode";
                    DDLPremises.DataBind();
                    DDLPremises.SelectedValue = "GG236";
                    //DDLPremises.SelectedValue = DDLPremises.Items.FindByValue(Session["CookieConnection"].ToString()).Value;

                    if (Session["UserProfile"].ToString().ToUpper() != "ADMIN")
                    {
                        DDLPremises.Enabled = false;
                    }


                    txtfromdate.Text = DateTime.Now.AddDays(-30).ToString("dd-MMM-yyyy");
                    txtTodate.Text = DateTime.Now.ToString("dd-MMM-yyyy");

                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
                return;
            }




          //  BindReport();
        }
        else
        {
            //BindReport();
        }

    }

    protected void Page_Init(object sender, EventArgs e)
    {
        //if (Session["InRept"] != null)
        //{
        //    ReportDocument doc = (ReportDocument)Session["InRept"];
        //    CrystalReportViewer2.ReportSource = doc;
        //    CrystalReportViewer2.SeparatePages = false;
        //}

    }

    public DataSet GetData()
    {
        DataSet dt = new DataSet();
        string str = "Sp_Report_Incentive '" + txtfromdate.Text + "','" + txtTodate.Text + "','" + DDLPremises.SelectedValue + "','" + RdDatatype.SelectedValue + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        return dt;
    }

    protected void CrystalReportViewer2_Unload(object sender, EventArgs e)
    {
        //  TPTDoc.Close();
        // TPTDoc.Dispose();
    }

    protected void Page_Unload(object sender, EventArgs e)
    {
        if (TPTDoc != null)
        {
            //   TPTDoc.Close();
            //   TPTDoc.Dispose();
        }
    }
    protected void chprint_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindReport(0);
    }
    public void BindReport(int Excel)
    {
        iframe.Attributes.Add("src", "/Reports/ReportGetData.aspx?Premises=" + DDLPremises.SelectedValue + "&FromDate=" + txtfromdate.Text + "&Todate=" + txtTodate.Text
           + "&RDateType=" + RdDatatype.SelectedValue + "&ReportName=DailyIncentiveReport&Excel="+ Excel);

        //string LoginName = Session["LoginName"].ToString();
        //DataSet ds = GetData();
        //Session["ReportDocument"] = ds.Tables[0];
        //TPTDoc.Load(Server.MapPath("DailyIncentiveReport.rpt"));
        //TPTDoc.Database.Tables[0].SetDataSource(ds.Tables[0]);

        //string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
        //string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
        //string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
        //string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

        //TPTDoc.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
        //Session["InRept"] = TPTDoc;
        //CrystalReportViewer2.ReportSource = TPTDoc;

        ////TPTDoc.SetParameterValue("Compcode", DDLPremises.SelectedItem.Text);
        ////TPTDoc.SetParameterValue("FDate", txtfromdate.Text);
        ////TPTDoc.SetParameterValue("TDate", txtTodate.Text);


        //CrystalReportViewer2.SeparatePages = false;

     //   TPTDoc.Close();
      //  TPTDoc.Dispose();
    }
    protected void btnshow_Click(object sender, EventArgs e)
    {
        if (RdDatatype.SelectedValue == "1")
        {
            txtfromdate.Enabled = false;
            txtTodate.Enabled = false;
        }
        else
        {
            txtfromdate.Enabled = true;
            txtTodate.Enabled = true;
        }
        BindReport(0);
    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        if (RdDatatype.SelectedValue == "1")
        {
            txtfromdate.Enabled = false;
            txtTodate.Enabled = false;
        }
        else
        {
            txtfromdate.Enabled = true;
            txtTodate.Enabled = true;
        }
        BindReport(1);
    }
    protected void RdDatatype_SelectedIndexChanged(object sender, EventArgs e)
    {
  
    }
}