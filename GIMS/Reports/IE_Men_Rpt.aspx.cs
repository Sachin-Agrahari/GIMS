using CrystalDecisions.CrystalReports.Engine;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CrystalDecisions.Shared;
using GIMS.Models;

public partial class Reports_IEManPower_IE_Men_Rpt : System.Web.UI.Page
{
    ReportDocument TPTDoc = new ReportDocument();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["LoginName"] == "")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
            return;
        }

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

        //   BindReport();
        BindReportText();
    }

    protected void Page_Init(object sender, EventArgs e)
    {    

    }

    public void BindReportText()
    {
        try
        {
            string LoginName = Session["LoginName"].ToString();
            DataSet ds = new DataSet();
            DataSet ds1 = new DataSet();
            string str = "Sp_Report_Ie_ManPower '" + Request.QueryString["Date"].ToString() + "' , '" + Request.QueryString["Unit"].ToString()
                + "' , '" + Request.QueryString["Dept"].ToString() + "' ,'" + Request.QueryString["Shift"].ToString() + "' ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            if (ds.Tables[5].Rows.Count == 0)
            {
                string str1 = "select c.company,p.n_compcode from PREMISES P inner join company c on c.id = p.companyid where p.CompCode='" + Request.QueryString["Unit"].ToString()
                    + "' ";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str1).Tables[0];

                if (Request.QueryString["Dept"].ToString() == "CUTTING" || Request.QueryString["Dept"].ToString() == "WASHING" || Request.QueryString["Dept"].ToString() == "PACKING")
                {
                    TPTDoc.Load(Server.MapPath("RptManPower_Other.rpt"));
                }
                else if (Request.QueryString["Dept"].ToString() == "FINISHING" && (Request.QueryString["Unit"].ToString() == "GG236" || Request.QueryString["Unit"].ToString() == "RC236"))
                {
                    TPTDoc.Load(Server.MapPath("RptManPower_Finishing_20.rpt"));
                }
                else if (Request.QueryString["Dept"].ToString() == "FINISHING")
                {
                    TPTDoc.Load(Server.MapPath("RptManPower_Finishing.rpt"));
                }
                else if (Request.QueryString["Unit"].ToString() == "GGMAN" || Request.QueryString["Unit"].ToString() == "GG198")
                {
                    TPTDoc.Load(Server.MapPath("RptManPower_Sewing_20.rpt"));
                }
                else if (Request.QueryString["Dept"].ToString() == "SEWING")
                {
                    TPTDoc.Load(Server.MapPath("RptManPower_Sewing_20.rpt")); //RptManPower_Sewing
                }
                else
                {
                    TPTDoc.Load(Server.MapPath("RptManPower_Other.rpt"));
                }

                TPTDoc.Database.Tables[0].SetDataSource(ds.Tables[0]);
                TPTDoc.Database.Tables[1].SetDataSource(ds.Tables[1]);

                TPTDoc.Subreports[0].Database.Tables[0].SetDataSource(ds.Tables[2]);
                TPTDoc.Subreports[0].Database.Tables[1].SetDataSource(ds.Tables[3]);

                TPTDoc.Subreports[1].Database.Tables[0].SetDataSource(ds.Tables[4]);

                string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
                string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
                string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
                string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();
                TPTDoc.SetDatabaseLogon(DBUser, DBPassword, DBServer, "LINKER");

                //TPTDoc.SetDatabaseLogon("sa", "Cry$t@L", "192.168.41.19", "LINKER");
                TPTDoc.SetParameterValue("Company", dt.Rows[0]["company"].ToString() + "(" + dt.Rows[0]["n_compcode"].ToString().Trim() + ")");
                TPTDoc.SetParameterValue("Location", "");
                TPTDoc.SetParameterValue("PrintBy", LoginName.ToUpper());
                CrystalReportViewer2.ReportSource = TPTDoc;
                CrystalReportViewer2.Visible = true;

                General.CreateReportLog(TPTDoc.FileName);

                System.IO.Stream oStream = null;
                byte[] byteArray = null;
                oStream = TPTDoc.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                Response.ClearContent();
                Response.ClearHeaders();
                Response.ContentType = "application/pdf";
                Response.BinaryWrite(byteArray);
                Response.Flush();
                //Response.Close();
           
            }
            else
            {
                lblMsg.Text = "Please Re-Save data";
                CrystalReportViewer2.Visible = false;

            }
        }
        catch { }
        finally
        {
            CrystalReportSource2.ReportDocument.Close();
            CrystalReportSource2.ReportDocument.Dispose();
            TPTDoc.Close();
            TPTDoc.Dispose();
        }

    }






}