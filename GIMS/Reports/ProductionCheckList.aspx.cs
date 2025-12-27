using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using CrystalDecisions.CrystalReports.Engine;
using GIMS.Models;

public partial class Reports_ProductionCheckList : System.Web.UI.Page
{
   // ReportDocument TPTDoc = new ReportDocument();
    protected void Page_Load(object sender, EventArgs e)
    {

        //if (Request.QueryString["Login"] != null)
        //{
        //    Session["LoginName"] = Request.QueryString["Login"].ToString();
        //    Session["CompanyName"] = Request.QueryString["CompName"].ToString().Replace("*", "&");
        //    Session["CookieConnection"] = Request.QueryString["CookieConnection"].ToString();
        //}
        //else
        //{
        //    string Reportportno = ConfigurationManager.AppSettings["Reportportno"].ToString();
        //    string Login = Session["LoginName"].ToString();
        //    string CompName = Session["CompanyName"].ToString();
        //    string CookieConnection = Session["CookieConnection"].ToString();
        //    string url = Reportportno + Request.RawUrl + "?Login=" + Login + "&CompName=" + CompName.Replace("&", "*") + "&CookieConnection=" + CookieConnection;
        //    Response.Redirect(url);
        //}

     //   Session["LoginName"] = Request.QueryString["Login"].ToString();
       // Session["CompanyName"] = Request.QueryString["CompName"].ToString().Replace("*", "&");
      //  Session["CookieConnection"] = Request.QueryString["CookieConnection"].ToString();

        //if (Request.QueryString["Login"] != null)
        //{
        //    Session["LoginName"] = Request.QueryString["Login"].ToString();
        //    Session["CompanyName"] = Request.QueryString["CompName"].ToString().Replace("*", "&");
        //    Session["CookieConnection"] = Request.QueryString["CookieConnection"].ToString();
        //}
        //else
        //{
        //    string Reportportno = ConfigurationManager.AppSettings["Reportportno"].ToString();
        //    string Login = Session["LoginName"].ToString();
        //    string CompName = Session["CompanyName"].ToString().Replace("&", "*");
        //    string CookieConnection = Session["CookieConnection"].ToString();
        //    string url = Reportportno + Request.RawUrl + "?Login=" + Login + "&CompName=" + CompName + "&CookieConnection=" + CookieConnection;
        //    Response.Redirect(url, false);        //write redirect
        //    Context.ApplicationInstance.CompleteRequest();
        //    return;
        //}

        if (!IsPostBack)
        {
            TxtFromDt.Text = DateTime.Now.AddDays(-2).ToString("dd-MMM-yyyy");
            TxtToDt.Text = DateTime.Now.ToString("dd-MMM-yyyy");

            DataTable dt = new DataTable();
            string Compcode = "";

            if (Session["CookieConnection"] != null)
            {
                Compcode = Session["CookieConnection"].ToString();
            }

            BindDropdown(Compcode);
            BindReport();
        }
    }

    public void BindReport()
    {
        ReportDocument TPTDoc1 = new ReportDocument();
        string LoginName = Session["LoginName"].ToString();
        DataSet ds = GetData();
        if (ds.Tables[0].Rows.Count > 0)
        {
            Session["ReportDocument"] = ds.Tables[0];
            //TPTDoc1.Load(Server.MapPath("ProdBillPrint.rpt"));
            TPTDoc1.Load(Server.MapPath("~/Reports/ProdBillPrint.rpt"));
            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            TPTDoc1.Database.Tables[0].SetDataSource(ds.Tables[0]);
            TPTDoc1.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            //CrystalReportViewer2.ReportSource = TPTDoc1;

            string StatusId = RdComplete.SelectedItem.Value;
            string Status = "";
            if (StatusId == "0")
            {
                Status = "Pending Details of Bills to be entered in A/c";
            }
            else
            {
                Status = "Details of Bills";
            }

            TPTDoc1.SetParameterValue("tod1", TxtFromDt.Text);
            TPTDoc1.SetParameterValue("tod2", TxtToDt.Text);
            TPTDoc1.SetParameterValue("Party", DDLParty.SelectedValue);
            TPTDoc1.SetParameterValue("Pending", Status);
            TPTDoc1.SetParameterValue("Location", "");
            TPTDoc1.SetParameterValue("PrintBy", LoginName);
            TPTDoc1.SetParameterValue("Company", Session["CompanyName"].ToString());
            TPTDoc1.SetParameterValue("Premises", Session["CookieConnection"].ToString());

            General.CreateReportLog(TPTDoc1.FileName);

            Session["InRept"] = TPTDoc1;
          // CrystalReportViewer2.Visible = true;

        }
        else
        {
           //CrystalReportViewer2.Visible = false;
        }

    }
    public DataSet GetData()
    {

        DataSet dt = new DataSet();
        string Compcode = Session["CookieConnection"].ToString();
        string str = "Ol_SpBindprodCheckList '" + RdComplete.SelectedItem.Value + "','" + DDLParty.SelectedValue + "',";
        str += "'" + DDLBuyer.SelectedValue + "','" + DDLStyle.SelectedValue + "',";
        str += "'" + DDLKeyNo.SelectedValue + "','" + DDLProcess.SelectedValue + "'";
        str += ",'" + TxtFromDt.Text + "','" + TxtToDt.Text + "','" + Compcode + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        return dt;
    }

    protected void BtnShow_Click(object sender, EventArgs e)
    {
        BindReport();
    }

    protected void CrystalReportViewer2_Unload(object sender, EventArgs e)
    {
      //  TPTDoc.Dispose();
        //Session["InRept"] = null;
        //Session["ReportDocument"] = null;
    }
    protected void CrystalReportViewer2_DataBinding(object sender, EventArgs e)
    {

    }
    protected void Page_Init(object sender, EventArgs e)
    {
        if (Session["InRept"] != null)
        {
            ReportDocument doc = (ReportDocument)Session["InRept"];
           // CrystalReportViewer2.ReportSource = doc;
        }
    }
    public void BindDropdown(string Compcode)
    {
        string str = "";
        DataTable dt = new DataTable();
    
        str = "   Select * from(";
        str += " Select 0 dataId,'-Select-' datavalue";
        str += " union  ";
        str += " Select PB.party dataId,P.Alias datavalue from ProdBill  PB Left Join PTY_MT P  on PB.party=P.id ";
        str += " where CompCode='" + Compcode + "' and PB.Billdt between '" + TxtFromDt.Text + "' and '" + TxtToDt.Text + "'  and isnull(PB.party,0) <>0";
        str += " group By PB.party,P.Alias ) p order by case when dataId='0' then cast(dataId as varchar(20)) else datavalue end";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        DDLParty.DataSource = dt;
        DDLParty.DataValueField = "dataId";
        DDLParty.DataTextField = "datavalue";
        DDLParty.DataBind();  

   
        str = "   Select * from(";
        str += " Select '0' dataId,'-Select-' datavalue";
        str += " union  ";
        str += " Select PoProcessCode dataId,PoProcessType datavalue from ProdBill ";
        str += "  where CompCode='" + Compcode + "'   group By PoProcessType,PoProcessCode ) p order by case when dataId='0' then cast(dataId as varchar(20)) else datavalue end";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        DDLProcess.DataSource = dt;
        DDLProcess.DataValueField = "dataId";
        DDLProcess.DataTextField = "datavalue";
        DDLProcess.DataBind();
    }

    public void BindBuyer()
    {
        string Compcode = Session["CookieConnection"].ToString();
        string Party = DDLParty.SelectedItem.Value;
        string str = "   Select * from(";
        str += " Select 0 dataId,'-Select-' datavalue";
        str += " union  ";
        str += " Select PB.Buyer dataId,P.Alias datavalue from ProdBill  PB Left Join PTY_MT P  on PB.Buyer=P.id ";
        str += " where CompCode='" + Compcode + "'  and PB.Billdt between '" + TxtFromDt.Text + "' and '" + TxtToDt.Text + "' and PB.party = " + Party + "   ";
        str += " group By PB.Buyer,P.Alias ) p order by case when dataId='0' then cast(dataId as varchar(20)) else datavalue end";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        DDLBuyer.DataSource = dt;
        DDLBuyer.DataValueField = "dataId";
        DDLBuyer.DataTextField = "datavalue";
        DDLBuyer.DataBind();
    }

    public void BindStyle()
    {
        string Compcode = Session["CookieConnection"].ToString();
        string Party = DDLParty.SelectedItem.Value;
        string Buyer = DDLBuyer.SelectedItem.Value;

        string str = "   Select * from(";
        str += " Select 0 dataId,'-Select-' datavalue";
        str += " union  ";
        str += " Select PB.Style dataId,S.styleNo datavalue from ProdBill  PB Left Join Style S  on PB.Style=S.id ";
        str += " where CompCode='" + Compcode + "' and PB.Billdt between '" + TxtFromDt.Text + "' and '" + TxtToDt.Text
            + "' and PB.party = " + Party + " and PB.Buyer = " + Buyer + "    ";
        str += " group By PB.Style,S.styleNo ) p order by case when dataId='0' then cast(dataId as varchar(20)) else datavalue end";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        DDLStyle.DataSource = dt;
        DDLStyle.DataValueField = "dataId";
        DDLStyle.DataTextField = "datavalue";
        DDLStyle.DataBind();

    }

    public void BindKeyNo()
    {
        string Compcode = Session["CookieConnection"].ToString();
        string Party = DDLParty.SelectedItem.Value;
        string Buyer = DDLBuyer.SelectedItem.Value;
        string styleid = DDLStyle.SelectedItem.Value;

        string str = "   Select * from(";
        str += " Select '0' dataId,'-Select-' datavalue";
        str += " union  ";
        str += " Select Key_Number dataId,Key_Number datavalue from ProdBill PB ";
        str += "  where CompCode='" + Compcode + "'  and PB.Billdt between '" + TxtFromDt.Text + "' and '" + TxtToDt.Text
            + "' and PB.party = " + Party + " and PB.Buyer = " + Buyer + "  "; 
        str += " and Style= " + styleid;

        str += " group By Key_Number  ) p order by case when dataId='0' then cast(dataId as varchar(20)) else datavalue end";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        DDLKeyNo.DataSource = dt;
        DDLKeyNo.DataValueField = "dataId";
        DDLKeyNo.DataTextField = "datavalue";
        DDLKeyNo.DataBind();
    }
    protected void DDLStyle_SelectedIndexChanged(object sender, EventArgs e)
    {      
       BindKeyNo();
    }
    protected void DDLParty_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindBuyer();
    }
    protected void DDLBuyer_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindStyle();
    }
    protected void TxtToDt_TextChanged(object sender, EventArgs e)
    {        
        string Compcode = Session["CookieConnection"].ToString();        

        BindDropdown(Compcode);
    }
}