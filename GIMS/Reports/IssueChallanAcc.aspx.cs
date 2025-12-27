using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_IssueChallanAcc : System.Web.UI.Page
{
    //  ReportDocument TPTDoc = new ReportDocument();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["Login"] != null)
            {
                Session["LoginName"] = Request.QueryString["Login"].ToString();
                Session["CompanyName"] = Request.QueryString["CompName"].ToString();
                Session["CookieConnection"] = Request.QueryString["CookieConnection"].ToString();
            }
            else
            {
                string Reportportno = ConfigurationManager.AppSettings["Reportportno"].ToString();
                string Login = Session["LoginName"].ToString();
                string CompName = Session["CompanyName"].ToString();
                string CookieConnection = Session["CookieConnection"].ToString();
                string url = Reportportno + Request.RawUrl + "&Login=" + Login + "&CompName=" + CompName + "&CookieConnection=" + CookieConnection;
                Response.Redirect(url);
            }

            BindCheckList();
            //if ((Session["____CrystalDecisions.Web.CrystalReportSource.DUMMY_SESSION_STATE_KEY"] != null && Session.Count <= 1) || Request.QueryString["ChallanNo"] == null)
            //{
            //    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire.');", true);
            //    return;
            //}

            BindReport();
        }
        else
        {
            //  BindReport();
        }




        //TPTDoc.ExportToDisk(ExportFormatType.PortableDocFormat, @"D:\IssueChallanNew.pdf");

        // TPTDoc.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, true, "ExportedReport");

    }
    public DataSet GetData()
    {
        DataSet dt = new DataSet();
        string str = " Sp_Ol_ChallanReport '" + Request.QueryString["ChallanNo"].ToString() + "','A','" + Request.QueryString["Compcode"].ToString() + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        return dt;
    }
    protected void CrystalReportViewer2_Unload(object sender, EventArgs e)
    {
        //    if (TPTDoc != null)
        //    {
        //        TPTDoc.Close();
        //        TPTDoc.Dispose();
        //    }
    }
    protected void Page_Unload(object sender, EventArgs e)
    {
        //if (TPTDoc != null)
        //{
        //    TPTDoc.Close();
        //    TPTDoc.Dispose();
        //}
    }
    protected void chprint_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindReport();
    }
    public void BindCheckList()
    {
        string str = "Select * From Print_Type Where Print_For = 'Issue_Acc' And Isnull(CompCode,'') = '' Order by Top_Down";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        chprint.DataTextField = "Print_Type";
        chprint.DataValueField = "Top_Down";
        chprint.DataSource = dt;
        chprint.DataBind();
        if (Request.QueryString["Direct"] == null)
            chprint.Items.FindByValue("1").Selected = true;
        chprint.Items.FindByValue("2").Selected = true;

    }
    public void BindReport()
    {
        //  string LoginName = Session["LoginName"].ToString();

        DataSet dt = GetData();

        DataTable copyDataTable;
        copyDataTable = dt.Tables[0].Copy();
        copyDataTable.Rows.Clear();

        int count = 0;
        string s1 = "";
        string s2 = "";
        for (int j = 0; j < chprint.Items.Count; j++)
        {
            if (chprint.Items[j].Selected == true)
            {
                if (s1 == "")
                    s1 = chprint.Items[j].Text;
                else if (s2 == "")
                    s2 = chprint.Items[j].Text;
            }

            if (s1 != "" && s2 != "")
            {
                ++count;
                foreach (DataRow MyDataRow in dt.Tables[0].Select())
                {
                    MyDataRow["PPage"] = count;
                    MyDataRow["LText"] = s1;
                    MyDataRow["RText"] = s2;
                    copyDataTable.ImportRow(MyDataRow);
                }
                s1 = "";
                s2 = "";
            }
        }

        if (s1 != "" && s2 == "")
        {
            ++count;
            foreach (DataRow MyDataRow in dt.Tables[0].Select())
            {
                MyDataRow["PPage"] = count;
                MyDataRow["LText"] = s1;
                MyDataRow["RText"] = s2;
                copyDataTable.ImportRow(MyDataRow);
            }
            s1 = "";
            s2 = "";
        }



        CrystalReportSource1.ReportDocument.Load(Server.MapPath("IssueChallanAcc_L.rpt"));

        string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
        string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
        string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
        string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();



        CrystalReportSource1.ReportDocument.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
        CrystalReportSource1.ReportDocument.Subreports[0].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
        CrystalReportSource1.ReportDocument.Subreports[1].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);


        CrystalReportSource1.ReportDocument.Database.Tables[0].SetDataSource(copyDataTable);
        CrystalReportSource1.ReportDocument.Database.Tables[1].SetDataSource(dt.Tables[1]);
        CrystalReportSource1.ReportDocument.Database.Tables[2].SetDataSource(dt.Tables[2]);
        CrystalReportSource1.ReportDocument.Database.Tables[3].SetDataSource(dt.Tables[3]);

        CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[0].SetDataSource(copyDataTable);
        CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[1].SetDataSource(dt.Tables[1]);
        CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[2].SetDataSource(dt.Tables[2]);
        CrystalReportSource1.ReportDocument.Subreports[0].Database.Tables[3].SetDataSource(dt.Tables[3]);

        CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[0].SetDataSource(copyDataTable);
        CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[1].SetDataSource(dt.Tables[1]);
        CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[2].SetDataSource(dt.Tables[2]);
        CrystalReportSource1.ReportDocument.Subreports[1].Database.Tables[3].SetDataSource(dt.Tables[3]);

        CrystalReportSource1.ReportDocument.SetParameterValue("COPY_NAME", "Gate Copy");
        CrystalReportSource1.ReportDocument.SetParameterValue("COPY_NAME1", "Gate Copy");

        CrystalReportSource1.ReportDocument.SetParameterValue("COPY_NAME_1", "Gate Copy", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("SUBTOT_1", "0", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("SubLedger_1", "No", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("Comp_1", "", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("Add1_1", "", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("Add2_1", "", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("Add3_1", "", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("FacType_1", "W", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("aliasprint_1", "n", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("S_ALIAS_1", "n", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("General", "G", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("Hide_Style_1", "0", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());

        CrystalReportSource1.ReportDocument.SetParameterValue("COPY_NAME_2", "Gate Copy", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("SUBTOT_2", "0", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("SubLedger_2", "No", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("Comp_2", "", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("Add1_2", "", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("Add2_2", "", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("Add3_2", "", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("FacType_2", "W", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("aliasprint_2", "n", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("S_ALIAS_2", "n", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("General_1", "G", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
        CrystalReportSource1.ReportDocument.SetParameterValue("Hide_Style_2", "0", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());

        General.CreateReportLog(CrystalReportSource1.ReportDocument.FileName);

        if (Request.QueryString["Direct"] != null)
            CrystalReportSource1.ReportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

        //
        //  Session["ReportDocument"] = dt;


        // TPTDoc.Database.Tables[0].SetDataSource(dt);



        //TPTDoc.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
        //CrystalReportViewer2.ReportSource = TPTDoc;
        // CrystalReportViewer2.RefreshReport();

        //if (Request.QueryString["MatType"].ToString() == "A")
        //{
        //    if (Request.QueryString["ChallanNo"].ToString().Contains("IE"))
        //        TPTDoc.SetParameterValue("HeaderName", "IE CHALLAN");
        //    else
        //        TPTDoc.SetParameterValue("HeaderName", "ACCESSORY ISSUE CHALLAN");
        //}
        //else
        //{
        //    TPTDoc.SetParameterValue("HeaderName", "FABRIC ISSUE CHALLAN");
        //}


        //TPTDoc.SetParameterValue("PrintBy", LoginName);

        //TPTDoc.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response,false,"CrReport");

        //TPTDoc.Dispose();

    }
}