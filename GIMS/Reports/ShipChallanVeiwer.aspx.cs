using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Report_ShipChallanVeiwer : System.Web.UI.Page
{

    protected static Queue reportQueue = new Queue();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindCheckList();
        }
        BindReport();
    }

    public void BindReport()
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

        DataSet dt = GetData();
        ReportDocument TPTDoc = new ReportDocument();

        try
        {

            if (reportQueue.Count > 5) ((ReportDocument)reportQueue.Dequeue()).Close();

            string CheckGSTType = "";
            CheckGSTType = dt.Tables[0].Rows[0]["CheckGSTType"].ToString();

            DataTable copyDataTable;
            copyDataTable = dt.Tables[0].Copy();
            copyDataTable.Rows.Clear();


            int count = 0;
            string s1 = "";

            string PrintCopy = "";

            foreach (ListItem item in chprint.Items)
            {
                if (item.Selected)
                {
                    PrintCopy = PrintCopy + item.Text + ",";
                }
            }

            string[] ReportType = PrintCopy.Split(',');

            for (int j = 0; j < ReportType.Length; j++)
            {

                s1 = ReportType[j];

                if (s1 != "")
                {

                    ++count;

                    foreach (DataRow MyDataRow in dt.Tables[0].Select())
                    {

                        //   MyDataRow["PPage"] = count;

                        MyDataRow["ChallanType"] = s1;

                        copyDataTable.ImportRow(MyDataRow);

                    }

                    s1 = "";

                }
            }

            if (Request.QueryString["Ch_ord_No"].ToString().Contains("SLO"))
            {
                if (CheckGSTType == "I")
                    TPTDoc.Load(Server.MapPath("ship_Challan_IGST.rpt"));
                else
                    TPTDoc.Load(Server.MapPath("ship_Challan_CGST.rpt"));

                TPTDoc.Database.Tables[0].SetDataSource(copyDataTable);
                TPTDoc.Database.Tables[1].SetDataSource(dt.Tables[1]);
                TPTDoc.Database.Tables[2].SetDataSource(dt.Tables[2]);
                TPTDoc.Database.Tables[3].SetDataSource(dt.Tables[3]);
            }
            else
            {

                TPTDoc.Load(Server.MapPath("ship_Challan.rpt"));
                TPTDoc.Database.Tables[0].SetDataSource(copyDataTable);
                TPTDoc.Database.Tables[1].SetDataSource(dt.Tables[1]);
                TPTDoc.Database.Tables[2].SetDataSource(dt.Tables[2]);
                TPTDoc.Database.Tables[3].SetDataSource(dt.Tables[3]);

                TPTDoc.Subreports[0].Database.Tables[0].SetDataSource(dt.Tables[5]);
                TPTDoc.Subreports[1].Database.Tables[0].SetDataSource(dt.Tables[5]);
                TPTDoc.Subreports[2].Database.Tables[0].SetDataSource(dt.Tables[3]);
                TPTDoc.Subreports[3].Database.Tables[0].SetDataSource(dt.Tables[4]);

            }



            CrystalReportViewer2.ReportSource = TPTDoc;

            TPTDoc.SetParameterValue("name", dt.Tables[7].Rows[0]["name"].ToString());
            TPTDoc.SetParameterValue("add1", dt.Tables[7].Rows[0]["Add1"].ToString());
            TPTDoc.SetParameterValue("add2", dt.Tables[7].Rows[0]["Add2"].ToString());
            TPTDoc.SetParameterValue("city", dt.Tables[7].Rows[0]["city"].ToString());
            TPTDoc.SetParameterValue("state", dt.Tables[7].Rows[0]["state"].ToString());
            TPTDoc.SetParameterValue("country", dt.Tables[7].Rows[0]["country"].ToString());

            TPTDoc.SetParameterValue("remark", dt.Tables[6].Rows[0]["Remark"].ToString());
            TPTDoc.SetParameterValue("prm", dt.Tables[2].Rows[0]["PREMISES"].ToString());

            TPTDoc.SetParameterValue("PrintCopy", chprint.SelectedItem.Text);

            reportQueue.Enqueue(TPTDoc);

            if (dt.Tables[5].Rows.Count > 0)
            {
                TPTDoc.SetParameterValue("Carton_Print", "Y");
                TPTDoc.SetParameterValue("Carton_Copy", "Y");
            }
            else
            {
                TPTDoc.SetParameterValue("Carton_Print", "N");
                TPTDoc.SetParameterValue("Carton_Copy", "N");
            }

            ExportReport(TPTDoc);
        }
        catch { }
        finally
        {
            TPTDoc.Close();
            TPTDoc.Dispose();
        }
    }

    public void ExportReport(ReportDocument ReportGen)
    {
        General.CreateReportLog(ReportGen.FileName);
        System.IO.Stream oStream = null;
        byte[] byteArray = null;
        oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
        byteArray = new byte[oStream.Length];
        oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
        Response.ClearContent();
        Response.ClearHeaders();
        Response.ContentType = "application/pdf";
        Response.BinaryWrite(byteArray);
        Response.Flush();
        //   Response.Close();
        ReportGen.Close();
        ReportGen.Dispose();

    }
    public void BindCheckList()
    {
        string str = "Select * From Print_Type Where Print_For = 'Shipment' And Isnull(CompCode,'') = '' Order by Top_Down";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        chprint.DataTextField = "Print_Type";
        chprint.DataValueField = "Top_Down";
        chprint.DataSource = dt;
        chprint.DataBind();
        chprint.Items.FindByValue("3").Selected = true;
        //chprint.Items.FindByValue("2").Selected = true;

    }
    public DataSet GetData()
    {
        //string CompCode = Session["CookieConnection"].ToString();

      //  DataSet ds = new DataSet();
        string str = "SP_OLGetShipmetReport '" + Request.QueryString["Ch_ord_No"].ToString() + "'";

      //  ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(connection.ConnectionString);
        DataSet ds = new DataSet();
        connectionStringBuilder.ConnectTimeout = 0;
        connection.ConnectionString = connectionStringBuilder.ConnectionString;
        //connection.Open();
        SqlCommand command = new SqlCommand(str, connection);
        command.CommandType = CommandType.Text;
        command.CommandTimeout = connection.ConnectionTimeout;
        SqlDataAdapter da = new SqlDataAdapter(command);
        //command.ExecuteNonQuery();            
        //  connection.Close();                  
        da.Fill(ds);


        return ds;
    }
    protected void chprint_SelectedIndexChanged(object sender, EventArgs e)
    {

        BindReport();

    }
}