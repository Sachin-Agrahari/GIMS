using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using GIMS.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Reports_ReportGetData : System.Web.UI.Page
{
    private ReportDocument ReportGen;
    //protected static Queue reportQueue = new Queue();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string ReportName = Request.QueryString["ReportName"].ToString();

            string CheckSession = "1";
            if (Request.QueryString["CheckSession"] != null)
                CheckSession = Request.QueryString["CheckSession"].ToString();
            //&& CheckSession == "1"
            if (ReportName != "BindBOReportMulti")
            {
                if (Request.QueryString["Login"] != null)
                {
                    Session["CompanyID"] = Request.QueryString["CompanyID"].ToString();
                    Session["LoginName"] = Request.QueryString["Login"].ToString();
                    Session["CompanyName"] = Request.QueryString["CompName"].ToString().Replace("*", "&");
                    Session["CookieConnection"] = Request.QueryString["CookieConnection"].ToString();
                }
                else
                {
                    if (Session["LoginName"] == null)
                    {
                        string AppPort = ConfigurationManager.AppSettings["AppPort"].ToString();
                        Session["RedirectURL"] = AppPort + Request.RawUrl.ToString();
                        Response.Redirect("/LoginNew.aspx");
                    }

                    string Reportportno = ConfigurationManager.AppSettings["Reportportno"].ToString();
                    string Login = Session["LoginName"].ToString();
                    string CompName = Session["CompanyName"].ToString().Replace("&", "*");
                    string CookieConnection = Session["CookieConnection"].ToString();
                    string CompanyID = Session["CompanyID"].ToString();
                    string url = Reportportno + Request.RawUrl + "&Login=" + Login + "&CompName=" + CompName + "&CompanyID=" + CompanyID + "&CookieConnection=" + CookieConnection;
                    Response.Redirect(url, false);        //write redirect
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                if (Session["LoginName"] == null)
                {
                    HttpCookie LoginName = Request.Cookies["LoginName"];
                    HttpCookie Password = Request.Cookies["Password"];
                    HttpCookie CompCode = Request.Cookies["CompCode"];
                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expired');", true);
                    return;
                }
            }

            string PrintMode = "L";

            if (Request.QueryString["PrintMode"] != null)
                PrintMode = Request.QueryString["PrintMode"].ToString();


            if (ReportName == "Accessory")
            {
                if (PrintMode == "F")
                    BindAccPortrait();
                else
                    BindAccReport();
            }
            else if (ReportName == "Fabric")
            {

                if (Request.QueryString["PreviewType"] != null)
                {
                    string PreviewType = Request.QueryString["PreviewType"].ToString();
                    if (PrintMode == "F")
                    {
                        BindFabricIssueChallanFULL();
                    }
                    else
                    {
                        BindFabricIssueChallan();
                    }
                }
                else
                {
                    if (PrintMode == "F")
                        BindFabPortrait();
                    else
                        BindFabReport();
                }

                //if (PrintMode == "F")
                //    BindFabPortrait();
                //else
                //    BindFabReport();
            }
            else if (ReportName == "Production")
            {
                if (PrintMode == "F")
                    BindProdPortrait();
                else
                    BindProdReport();
            }

            else if (ReportName == "ReqFab")
            {
                if (PrintMode == "F")
                    BindRequisitionFab();
            }
            else if (ReportName == "ReqAcc")
            {
                if (PrintMode == "F")
                    BindRequisitionAcc();
            }
            else if (ReportName == "ReqProcessFlow")
            {
                BindProcessFlowReport();
            }
            else if (ReportName == "PO_Fab")
            {
                BindPOFabReport();
            }
            else if (ReportName == "PO_Acc")
            {
                BindPOAccReport();
            }
            else if (ReportName == "SAMPLE_RECEIVE")
            {
                BindSampleRecReport();
            }
            else if (ReportName == "GRN_FAB")
            {
                BindGRNFabricReport();
            }
            else if (ReportName == "GRN_ACC")
            {
                BindGRNAccessoryReport();
            }
            else if (ReportName == "GRN_FABNew")
            {
                BindGRNFabricReportNew();
            }
            else if (ReportName == "GRN_ACCNew")
            {
                BindGRNAccessoryReportNew();
            }
            else if (ReportName == "BuyerOrder")
            {
                BindBuyerOrder();
            }
            else if (ReportName == "BOReport")
            {
                BindBOReport();
            }
            else if (ReportName == "BindBOReportMulti")
            {
                BindBOReportMulti();
            }
            else if (ReportName == "ISSUECHALLANACC")
            {
                BindIssuechallanAccReport();
            }
            else if (ReportName == "Style_FabAcc_Report")
            {
                BindStyle_FabAcc_Report();
            }
            else if (ReportName == "ACCESSORY_STATUS")
            {
                Bind_ACCESSORY_STATUS_Report();
            }
            else if (ReportName == "SampleChallanCheckList")
            {
                Bind_SampleChallan_CheckList_Report();
            }
            else if (ReportName == "Testing_Request")
            {
                Bind_Testing_Request_Chico_Report();
            }
            else if (ReportName == "LABTesting_Request")
            {
                BindLabTestingReport();
            }
            else if (ReportName == "DailyProductionReport")
            {
                BindDailyProductionReport();
            }
            else if (ReportName == "DailyIncentiveReport")
            {
                BindDailyIncentiveReport();
            }
            else if (ReportName == "ShortShipSummaryReport")
            {
                BindDailyShortShipSummaryReport();
            }
            else if (ReportName == "REQWORKSHEET")
            {
                BindReqWorksheet();
            }
            else if (ReportName == "MRCA")
            {
                BindMRCAReport();
            }
            else if (ReportName == "WFXReview")
            {
                BindWFXReview();
            }
            else if (ReportName == "ImportBOND_Detail")
            {
                BindImportBondReport();
            }
            else if (ReportName == "ConsumptionSheet")
            {
                BindConsumptionSheetReport();
            }
            else if (ReportName == "BOImport")
            {
                BindBOImportReport();
            }
            else if (ReportName == "OBSewing")
            {
                BindOBSewing();
            }
        }
    }

    public DataSet GetData()
    {
        DataSet dt = new DataSet();
        string str = " sp_Calculate_ISS_GST 'A', '" + Request.QueryString["Compcode"].ToString() + "', '" + Request.QueryString["ChallanNo"].ToString() + "'";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        str = " Sp_Ol_ChallanReport '" + Request.QueryString["ChallanNo"].ToString() + "','A','" + Request.QueryString["Compcode"].ToString() + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        return dt;
    }
    public void Redirect(string msg)
    {
        if (Request.QueryString["Login"] == null && msg == "Load report failed.")
        {
            //string Reportportno = ConfigurationManager.AppSettings["Reportportno"].ToString();
            //string Login = Session["LoginName"].ToString();
            //string CompName = Session["CompanyName"].ToString();
            //string url = Reportportno + Request.RawUrl + "&Login=" + Login + "&CompName=" + CompName;
            //Response.Redirect(url);
        }
    }
    public void BindAccPortrait()
    {
        try
        {
            DataSet dt = GetData();

            string CheckGSTType = "";
            CheckGSTType = dt.Tables[0].Rows[0]["CheckGSTType"].ToString();

            DataTable copyDataTable;
            copyDataTable = dt.Tables[0].Copy();
            copyDataTable.Rows.Clear();

            int count = 0;
            string s1 = "";
            int Preview = 0;
            if (Request.QueryString["PreviewType"] != null)
                Preview = int.Parse(Request.QueryString["PreviewType"].ToString());

            string[] ReportType = Request.QueryString["PrintCopy"].ToString().Split(',');
            for (int j = 0; j < ReportType.Length; j++)
            {

                s1 = ReportType[j];
                if (s1 != "")
                {
                    ++count;
                    foreach (DataRow MyDataRow in dt.Tables[0].Select())
                    {
                        MyDataRow["PPage"] = count;
                        MyDataRow["LText"] = s1;
                        copyDataTable.ImportRow(MyDataRow);
                    }
                    s1 = "";
                }

            }

            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();


            ReportGen = new ReportDocument();
            if (CheckGSTType == "I")
                ReportGen.Load(Server.MapPath("IssueChallanAccF_IGST.rpt"));
            else
                ReportGen.Load(Server.MapPath("IssueChallanAccF.rpt"));

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.Database.Tables[0].SetDataSource(copyDataTable);
            ReportGen.Database.Tables[1].SetDataSource(dt.Tables[1]);
            ReportGen.Database.Tables[2].SetDataSource(dt.Tables[2]);
            ReportGen.Database.Tables[3].SetDataSource(dt.Tables[3]);

            ReportGen.SetParameterValue("COPY_NAME", "Gate Copy");
            ReportGen.SetParameterValue("SUBTOT", "0");
            ReportGen.SetParameterValue("SubLedger", "No");
            ReportGen.SetParameterValue("Comp", "");
            ReportGen.SetParameterValue("Add1", "");
            ReportGen.SetParameterValue("Add2", "");
            ReportGen.SetParameterValue("Add3", "");
            ReportGen.SetParameterValue("FacType", "W");
            ReportGen.SetParameterValue("aliasprint", "n");
            ReportGen.SetParameterValue("S_ALIAS", "n");
            ReportGen.SetParameterValue("General", "G");
            ReportGen.SetParameterValue("Hide_Style", "0");
            ReportGen.SetParameterValue("Preview", Preview);

            //ReportGen.Load(Server.MapPath("IssueChallanAcc_GST_L.rpt"));

            //ReportGen.Database.Tables[0].SetDataSource(copyDataTable);
            //ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            //ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            //// ReportGen.Subreports["Test"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            //ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Database.Tables[0].SetDataSource(copyDataTable);//GRnSlip
            //ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Database.Tables[1].SetDataSource(dt.Tables[1]); //Grn
            //ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Database.Tables[2].SetDataSource(dt.Tables[2]);//Company
            //ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Database.Tables[3].SetDataSource(dt.Tables[3]); //Party

            //ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Database.Tables[0].SetDataSource(copyDataTable);
            //ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Database.Tables[1].SetDataSource(dt.Tables[1]);
            //ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Database.Tables[2].SetDataSource(dt.Tables[2]);
            //ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Database.Tables[3].SetDataSource(dt.Tables[3]);

            //ReportGen.SetParameterValue("SUBTOT_1", "0", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("aliasprint_1", "n", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("SubLedger_1", "No", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("Comp_1", "", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("Add1_1", "", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("Add2_1", "", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("Add3_1", "", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("FacType_1", "W", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("PrintBy_1", "", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("ReportPath_1", "", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("S_ALIAS_1", "G", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("Hide_Style_1", "0", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("General_1", "0", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());


            //ReportGen.SetParameterValue("SUBTOT_2", "0", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("aliasprint_2", "n", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("SubLedger_2", "No", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("Comp_2", "", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("Add1_2", "", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("Add2_2", "", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("Add3_2", "", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("FacType_2", "W", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("PrintBy_2", "", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("ReportPath_2", "", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("S_ALIAS_2", "G", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("Hide_Style_2", "0", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            //ReportGen.SetParameterValue("General_2", "0", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();
            // ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

            ExportReport(ReportGen);

            //ReportGen.Close();
            //ReportGen.Dispose();
            //GC.Collect();
            //GC.WaitForPendingFinalizers();
        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','BindAccPortrait')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }
    public void BindAccReport()
    {
        try
        {
            DataSet dt = GetData();

            DataTable copyDataTable;
            copyDataTable = dt.Tables[0].Copy();
            copyDataTable.Rows.Clear();

            int count = 0;
            string s1 = "";
            string s2 = "";
            int Preview = 0;
            int checkAccountCopy = 0;

            if (Request.QueryString["PreviewType"] != null)
                Preview = int.Parse(Request.QueryString["PreviewType"].ToString());

            string[] ReportType = Request.QueryString["PrintCopy"].ToString().Split(',');

            for (int j = 0; j < ReportType.Length; j++)
            {

                if (ReportType[j].Trim().ToUpper() == "ACCOUNTS COPY")
                {
                    checkAccountCopy = 1;
                }

                s1 = ReportType[j];
                if (s1 != "")
                {
                    ++count;
                    foreach (DataRow MyDataRow in dt.Tables[0].Select())
                    {
                        MyDataRow["PPage"] = count;
                        MyDataRow["LText"] = s1;
                        copyDataTable.ImportRow(MyDataRow);
                    }
                    s1 = "";
                }

            }


            //string[] ReportType = Request.QueryString["PrintCopy"].ToString().Split(',');
            //for (int j = 0; j < ReportType.Length; j++)
            //{
            //    if (s1 == "")
            //        s1 = ReportType[j];
            //    else if (s2 == "")
            //        s2 = ReportType[j];

            //    if (s1 != "" && s2 != "")
            //    {
            //        ++count;
            //        foreach (DataRow MyDataRow in dt.Tables[0].Select())
            //        {
            //            MyDataRow["PPage"] = count;
            //            MyDataRow["LText"] = s1;
            //            MyDataRow["RText"] = s2;
            //            copyDataTable.ImportRow(MyDataRow);
            //        }
            //        s1 = "";
            //        s2 = "";
            //    }
            //}

            //if (s1 != "" && s2 == "")
            //{
            //    ++count;
            //    foreach (DataRow MyDataRow in dt.Tables[0].Select())
            //    {
            //        MyDataRow["PPage"] = count;
            //        MyDataRow["LText"] = s1;
            //        MyDataRow["RText"] = s2;
            //        copyDataTable.ImportRow(MyDataRow);
            //    }
            //    s1 = "";
            //    s2 = "";
            //}

            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();
            ReportGen = new ReportDocument();
            //  ReportDocument ReportGen = new ReportDocument();

            ReportGen.Load(Server.MapPath("IssueChallanAcc_GST_L.rpt"));

            ReportGen.Database.Tables[0].SetDataSource(copyDataTable);
            ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            // ReportGen.Subreports["Test"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Database.Tables[0].SetDataSource(copyDataTable);//GRnSlip
            ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Database.Tables[1].SetDataSource(dt.Tables[1]); //Grn
            ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Database.Tables[2].SetDataSource(dt.Tables[2]);//Company
            ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Database.Tables[3].SetDataSource(dt.Tables[3]); //Party

            ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Database.Tables[0].SetDataSource(copyDataTable);
            ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Database.Tables[1].SetDataSource(dt.Tables[1]);
            ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Database.Tables[2].SetDataSource(dt.Tables[2]);
            ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Database.Tables[3].SetDataSource(dt.Tables[3]);

            ReportGen.SetParameterValue("SUBTOT_1", "0", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("aliasprint_1", "n", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("SubLedger_1", "No", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("Comp_1", "", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("Add1_1", "", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("Add2_1", "", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("Add3_1", "", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("FacType_1", "W", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("PrintBy_1", "", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("ReportPath_1", "", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("S_ALIAS_1", "G", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("Hide_Style_1", "0", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("General_1", "0", ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("Preview", Preview, ReportGen.Subreports["IssueChallanAccF_CGST_H.rpt"].Name.ToString());

            ReportGen.SetParameterValue("SUBTOT_2", "0", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("aliasprint_2", "n", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("SubLedger_2", "No", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("Comp_2", "", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("Add1_2", "", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("Add2_2", "", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("Add3_2", "", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("FacType_2", "W", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("PrintBy_2", "", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("ReportPath_2", "", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("S_ALIAS_2", "G", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("Hide_Style_2", "0", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("General_2", "0", ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("Preview", Preview, ReportGen.Subreports["IssueChallanAccF_IGST_H.rpt"].Name.ToString());

            //ReportGen.Load(Server.MapPath("IssueChallanAcc_L.rpt"));

            //ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            //ReportGen.Subreports[0].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            //ReportGen.Subreports[1].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);


            //ReportGen.Database.Tables[0].SetDataSource(copyDataTable);
            //ReportGen.Database.Tables[1].SetDataSource(dt.Tables[1]);
            //ReportGen.Database.Tables[2].SetDataSource(dt.Tables[2]);
            //ReportGen.Database.Tables[3].SetDataSource(dt.Tables[3]);


            //ReportGen.Subreports[0].Database.Tables[0].SetDataSource(copyDataTable);
            //ReportGen.Subreports[0].Database.Tables[1].SetDataSource(dt.Tables[1]);
            //ReportGen.Subreports[0].Database.Tables[2].SetDataSource(dt.Tables[2]);
            //ReportGen.Subreports[0].Database.Tables[3].SetDataSource(dt.Tables[3]);

            //ReportGen.Subreports[1].Database.Tables[0].SetDataSource(copyDataTable);
            //ReportGen.Subreports[1].Database.Tables[1].SetDataSource(dt.Tables[1]);
            //ReportGen.Subreports[1].Database.Tables[2].SetDataSource(dt.Tables[2]);
            //ReportGen.Subreports[1].Database.Tables[3].SetDataSource(dt.Tables[3]);


            //ReportGen.SetParameterValue("COPY_NAME", "Gate Copy");

            //ReportGen.SetParameterValue("COPY_NAME1", "Gate Copy");
            //ReportGen.SetParameterValue("COPY_NAME_1", "Gate Copy", ReportGen.Subreports[0].Name.ToString());
            //ReportGen.SetParameterValue("SUBTOT_1", "0", ReportGen.Subreports[0].Name.ToString());
            //ReportGen.SetParameterValue("SubLedger_1", "No", ReportGen.Subreports[0].Name.ToString());
            //ReportGen.SetParameterValue("Comp_1", "", ReportGen.Subreports[0].Name.ToString());
            //ReportGen.SetParameterValue("Add1_1", "", ReportGen.Subreports[0].Name.ToString());
            //ReportGen.SetParameterValue("Add2_1", "", ReportGen.Subreports[0].Name.ToString());
            //ReportGen.SetParameterValue("Add3_1", "", ReportGen.Subreports[0].Name.ToString());
            //ReportGen.SetParameterValue("FacType_1", "W", ReportGen.Subreports[0].Name.ToString());
            //ReportGen.SetParameterValue("aliasprint_1", "n", ReportGen.Subreports[0].Name.ToString());
            //ReportGen.SetParameterValue("S_ALIAS_1", "n", ReportGen.Subreports[0].Name.ToString());
            //ReportGen.SetParameterValue("General", "G", ReportGen.Subreports[0].Name.ToString());
            //ReportGen.SetParameterValue("Hide_Style_1", "0", ReportGen.Subreports[0].Name.ToString());

            //ReportGen.SetParameterValue("COPY_NAME_2", "Gate Copy", ReportGen.Subreports[1].Name.ToString());
            //ReportGen.SetParameterValue("SUBTOT_2", "0", ReportGen.Subreports[1].Name.ToString());
            //ReportGen.SetParameterValue("SubLedger_2", "No", ReportGen.Subreports[1].Name.ToString());
            //ReportGen.SetParameterValue("Comp_2", "", ReportGen.Subreports[1].Name.ToString());
            //ReportGen.SetParameterValue("Add1_2", "", ReportGen.Subreports[1].Name.ToString());
            //ReportGen.SetParameterValue("Add2_2", "", ReportGen.Subreports[1].Name.ToString());
            //ReportGen.SetParameterValue("Add3_2", "", ReportGen.Subreports[1].Name.ToString());
            //ReportGen.SetParameterValue("FacType_2", "W", ReportGen.Subreports[1].Name.ToString());
            //ReportGen.SetParameterValue("aliasprint_2", "n", ReportGen.Subreports[1].Name.ToString());
            //ReportGen.SetParameterValue("S_ALIAS_2", "n", ReportGen.Subreports[1].Name.ToString());
            //ReportGen.SetParameterValue("General_1", "G", ReportGen.Subreports[1].Name.ToString());
            //ReportGen.SetParameterValue("Hide_Style_2", "0", ReportGen.Subreports[1].Name.ToString());

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();
            //ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");
            ExportReport(ReportGen);
            //ReportGen.Close();
            //ReportGen.Dispose();
            //GC.Collect();
            //// ReportGen = null;
            //GC.WaitForPendingFinalizers();
        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','BindAccReport')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }

    }
    public void BindFabReport()
    {
        try
        {
            DataSet dt = new DataSet();
            string str = " Sp_Ol_ChallanReport  '" + Request.QueryString["ChallanNo"].ToString() + "','F','" + Request.QueryString["Compcode"].ToString() + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            DataTable copyDataTable;
            copyDataTable = dt.Tables[0].Copy();
            copyDataTable.Rows.Clear();

            int count = 0;
            string s1 = "";
            string s2 = "";

            string[] ReportType = Request.QueryString["PrintCopy"].ToString().Split(',');
            for (int j = 0; j < ReportType.Length; j++)
            {
                if (s1 == "")
                    s1 = ReportType[j];
                else if (s2 == "")
                    s2 = ReportType[j];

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



            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen = new ReportDocument();
            // ReportDocument ReportGen = new ReportDocument();
            ReportGen.Load(Server.MapPath("IssueChallanFab_L.rpt"));

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.Subreports[0].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.Subreports[1].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);


            ReportGen.Database.Tables[0].SetDataSource(copyDataTable);
            ReportGen.Database.Tables[1].SetDataSource(dt.Tables[1]);
            ReportGen.Database.Tables[2].SetDataSource(dt.Tables[2]);
            ReportGen.Database.Tables[3].SetDataSource(dt.Tables[3]);
            ReportGen.Database.Tables[4].SetDataSource(dt.Tables[4]);


            ReportGen.Subreports[0].Database.Tables[0].SetDataSource(copyDataTable);
            ReportGen.Subreports[0].Database.Tables[1].SetDataSource(dt.Tables[1]);
            ReportGen.Subreports[0].Database.Tables[2].SetDataSource(dt.Tables[2]);
            ReportGen.Subreports[0].Database.Tables[3].SetDataSource(dt.Tables[3]);
            ReportGen.Subreports[0].Database.Tables[4].SetDataSource(dt.Tables[4]);


            ReportGen.Subreports[1].Database.Tables[0].SetDataSource(copyDataTable);
            ReportGen.Subreports[1].Database.Tables[1].SetDataSource(dt.Tables[1]);
            ReportGen.Subreports[1].Database.Tables[2].SetDataSource(dt.Tables[2]);
            ReportGen.Subreports[1].Database.Tables[3].SetDataSource(dt.Tables[3]);
            ReportGen.Subreports[1].Database.Tables[4].SetDataSource(dt.Tables[4]);


            ReportGen.SetParameterValue("COPY_NAME", "Gate Copy");
            ReportGen.SetParameterValue("COPY_NAME1", "Store Copy");


            ReportGen.SetParameterValue("COPY_NAME_1", "Gate Copy", ReportGen.Subreports[0].Name.ToString());
            ReportGen.SetParameterValue("SubLedger_1", "No", ReportGen.Subreports[0].Name.ToString());
            ReportGen.SetParameterValue("Comp_1", "", ReportGen.Subreports[0].Name.ToString());
            ReportGen.SetParameterValue("Add1_1", "", ReportGen.Subreports[0].Name.ToString());
            ReportGen.SetParameterValue("Add2_1", "", ReportGen.Subreports[0].Name.ToString());
            ReportGen.SetParameterValue("Add3_1", "", ReportGen.Subreports[0].Name.ToString());
            ReportGen.SetParameterValue("FacType_1", "W", ReportGen.Subreports[0].Name.ToString());
            ReportGen.SetParameterValue("aliasprint_1", "n", ReportGen.Subreports[0].Name.ToString());
            ReportGen.SetParameterValue("S_ALIAS_1", "n", ReportGen.Subreports[0].Name.ToString());
            ReportGen.SetParameterValue("General", "G", ReportGen.Subreports[0].Name.ToString());


            ReportGen.SetParameterValue("COPY_NAME_2", "Store Copy", ReportGen.Subreports[1].Name.ToString());
            ReportGen.SetParameterValue("SubLedger_2", "No", ReportGen.Subreports[1].Name.ToString());
            ReportGen.SetParameterValue("Comp_2", "", ReportGen.Subreports[1].Name.ToString());
            ReportGen.SetParameterValue("Add1_2", "", ReportGen.Subreports[1].Name.ToString());
            ReportGen.SetParameterValue("Add2_2", "", ReportGen.Subreports[1].Name.ToString());
            ReportGen.SetParameterValue("Add3_2", "", ReportGen.Subreports[1].Name.ToString());
            ReportGen.SetParameterValue("FacType_2", "W", ReportGen.Subreports[1].Name.ToString());
            ReportGen.SetParameterValue("aliasprint_2", "n", ReportGen.Subreports[1].Name.ToString());
            ReportGen.SetParameterValue("S_ALIAS_2", "n", ReportGen.Subreports[1].Name.ToString());
            ReportGen.SetParameterValue("General_1", "G", ReportGen.Subreports[1].Name.ToString());

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();
            ExportReport(ReportGen);
            //ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");
            //ReportGen.Close();
            //ReportGen.Dispose();
            //GC.Collect();
            //// ReportGen = null;
            //GC.WaitForPendingFinalizers();

        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','BindFabReport')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }
    public void BindFabPortrait()
    {
        try
        {
            DataSet dt = new DataSet();
            string str = " Sp_Ol_ChallanReport  '" + Request.QueryString["ChallanNo"].ToString() + "','F','" + Request.QueryString["Compcode"].ToString() + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            string CheckGSTType = "";
            CheckGSTType = dt.Tables[0].Rows[0]["CheckGSTType"].ToString();


            DataTable copyDataTable;
            copyDataTable = dt.Tables[0].Copy();
            copyDataTable.Rows.Clear();

            int count = 0;
            string s1 = "";

            string[] ReportType = Request.QueryString["PrintCopy"].ToString().Split(',');

            for (int j = 0; j < ReportType.Length; j++)
            {

                s1 = ReportType[j];
                if (s1 != "")
                {
                    ++count;
                    foreach (DataRow MyDataRow in dt.Tables[0].Select())
                    {
                        MyDataRow["PPage"] = count;
                        MyDataRow["LText"] = s1;
                        copyDataTable.ImportRow(MyDataRow);
                    }
                    s1 = "";
                }
            }

            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            //  ReportDocument ReportGen = new ReportDocument();
            //

            ReportGen = new ReportDocument();

            if (CheckGSTType == "I")
                ReportGen.Load(Server.MapPath("IssueChallanFabF_IGST.rpt"));
            else
                ReportGen.Load(Server.MapPath("IssueChallanFabF.rpt"));

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            ReportGen.Database.Tables[0].SetDataSource(copyDataTable);
            ReportGen.Database.Tables[1].SetDataSource(dt.Tables[1]);
            ReportGen.Database.Tables[2].SetDataSource(dt.Tables[2]);
            ReportGen.Database.Tables[3].SetDataSource(dt.Tables[3]);
            ReportGen.Database.Tables[4].SetDataSource(dt.Tables[4]);

            if (ReportType[0] != "")
                ReportGen.SetParameterValue("COPY_NAME", ReportType[0]);
            else
                ReportGen.SetParameterValue("COPY_NAME", "Gate Copy");

            ReportGen.SetParameterValue("SubLedger", "No");
            ReportGen.SetParameterValue("Comp", "");
            ReportGen.SetParameterValue("Add1", "");
            ReportGen.SetParameterValue("Add2", "");
            ReportGen.SetParameterValue("Add3", "");
            ReportGen.SetParameterValue("FacType", "W");
            ReportGen.SetParameterValue("aliasprint", "n");
            ReportGen.SetParameterValue("S_ALIAS", "n");
            ReportGen.SetParameterValue("General", "G");
            ReportGen.SetParameterValue("ChallanType", "");

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();
            ExportReport(ReportGen);
            //ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");
            //ReportGen.Close();
            //ReportGen.Dispose();
            //GC.Collect();
            //// ReportGen = null;
            //GC.WaitForPendingFinalizers();
        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','BindFabPortrait')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }
    public void BindProdPortrait()
    {
        try
        {
            string ch_no = Request.QueryString["ChallanNo"].ToString();
            String Str = "sp_PrintChallan '" + ch_no + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).Tables[0];

            DataTable copyDataTable;
            copyDataTable = dt.Copy();
            copyDataTable.Rows.Clear();

            int count = 0;
            string s1 = "";
            string[] ReportType = Request.QueryString["PrintCopy"].ToString().Split(',');
            for (int j = 0; j < ReportType.Length; j++)
            {

                s1 = ReportType[j];
                if (s1 != "")
                {
                    ++count;
                    foreach (DataRow MyDataRow in dt.Select())
                    {
                        MyDataRow["PPage"] = count;
                        MyDataRow["LText"] = s1;
                        copyDataTable.ImportRow(MyDataRow);
                    }
                    s1 = "";
                }

            }

            ReportGen = new ReportDocument();
            // ReportDocument ReportGen = new ReportDocument();
            if (dt.Rows[0]["Process_type"].ToString().ToUpper() == "DISPATCH")
            {
                ReportGen.Load(Server.MapPath("ProductionPortraitShipTo.rpt"));
            }
            else
                ReportGen.Load(Server.MapPath("ProductionPortrait.rpt"));

            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBUser);
            ReportGen.Subreports[0].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBUser);
            ReportGen.Subreports[1].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBUser);

            ReportGen.SetDataSource(copyDataTable);

            Str = "Select * from FABISSVIEW where Po_No = '" + ch_no + "'";
            DataTable dtF = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).Tables[0];
            ReportGen.Subreports["PFabric"].SetDataSource(dtF);

            //Str = "Select * from AccISSVIEW where Po_No = '" + ch_no + "'";
            Str = "Select * from AccISSVIEW where Po_No = '" + ch_no + "' and  required_for in  ";
            Str += "(Select item from dbo.split(  (Select J.required_for+','+isnull(J.required_for2,'')  from JOBCODE J where Code in (Select poProcessType  from Production where Ch_Ord_No = '" + ch_no + "')),','))";

            DataTable dtA = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).Tables[0];
            ReportGen.Subreports["PAcc"].SetDataSource(dtA);

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();
            ExportReport(ReportGen);
            // ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

            //ReportGen.Close();
            //ReportGen.Dispose();
            //GC.Collect();
            ////  ReportGen = null;
            //GC.WaitForPendingFinalizers();
        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','BindProdPortrait')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }
    public void BindProdReport()
    {
        try
        {
            string ch_no = Request.QueryString["ChallanNo"].ToString();
            String Str = "sp_PrintChallan '" + Request.QueryString["ChallanNo"].ToString() + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).Tables[0];

            DataTable copyDataTable;
            copyDataTable = dt.Copy();
            copyDataTable.Rows.Clear();

            int count = 0;
            string s1 = "";
            string s2 = "";

            string[] ReportType = Request.QueryString["PrintCopy"].ToString().Split(',');
            for (int j = 0; j < ReportType.Length; j++)
            {
                if (s1 == "")
                    s1 = ReportType[j];
                else if (s2 == "")
                    s2 = ReportType[j];

                if (s1 != "" && s2 != "")
                {
                    ++count;
                    foreach (DataRow MyDataRow in dt.Select())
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
                foreach (DataRow MyDataRow in dt.Select())
                {
                    MyDataRow["PPage"] = count;
                    MyDataRow["LText"] = s1;
                    MyDataRow["RText"] = s2;
                    copyDataTable.ImportRow(MyDataRow);
                }
                s1 = "";
                s2 = "";
            }



            //  ReportDocument ReportGen = new ReportDocument();

            ReportGen = new ReportDocument();
            ReportGen.Load(Server.MapPath("CrystalReport.rpt"));


            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBUser);
            ReportGen.Subreports[0].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBUser);
            ReportGen.Subreports[1].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBUser);


            ReportGen.SetDataSource(copyDataTable);

            Str = "Select * from FABISSVIEW where Po_No = '" + ch_no + "'";
            DataTable dtF = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).Tables[0];
            ReportGen.Subreports["PFabric"].SetDataSource(dtF);

            // Str = "Select * from AccISSVIEW where Po_No = '" + ch_no + "'";
            Str = "Select * from AccISSVIEW where Po_No = '" + ch_no + "' and  required_for in  ";
            Str += "(Select item from dbo.split(  (Select J.required_for+','+isnull(J.required_for2,'')  from JOBCODE J where Code in (Select poProcessType  from Production where Ch_Ord_No = '" + ch_no + "')),','))";

            DataTable dtA = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).Tables[0];
            ReportGen.Subreports["PAcc"].SetDataSource(dtA);


            ReportGen.Subreports[2].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBUser);
            Str = "Select * from FABISSVIEW where Po_No = '" + ch_no + "'";
            DataTable dtR = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).Tables[0];
            ReportGen.Subreports["RFabric"].SetDataSource(dtR);

            ReportGen.Subreports[3].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBUser);
            Str = "Select * from AccISSVIEW where Po_No = '" + ch_no + "'";
            DataTable dtAR = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).Tables[0];
            ReportGen.Subreports["RAcc"].SetDataSource(dtAR);

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();
            ExportReport(ReportGen);
            // ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");


            //ReportGen.Close();
            //ReportGen.Dispose();
            //GC.Collect();
            ////  ReportGen = null;
            //GC.WaitForPendingFinalizers();
        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','BindProdReport')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }
    public void BindRequisitionFab()
    {
        try
        {



            string LoginName = Session["LoginName"].ToString();
            string CompName = Session["CompanyName"].ToString();
            string ReqNo = Request.QueryString["ChallanNo"].ToString();
            string Compcode = Request.QueryString["Compcode"].ToString();
            string block = Request.QueryString["block"].ToString();
            string Mattype = "F";

            if (ReqNo.ToUpper().IndexOf("S") == 0)
            {
                BindSampleFabricRequisition(ReqNo, CompName, Compcode, LoginName, Mattype);
                return;
            }

            string str = " Select* from Style_fabric where Id in (Select Style_Fab_Id from req_fab where Req_no ='" + ReqNo + "')    and DTTM >= '2023-01-24' and isnull(Approve,'') = 'N'   ";
            DataTable dtCheck = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dtCheck.Rows.Count > 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('BOM not approved by Merchant.');", true);
            }


            str = "OL_SPBindRequision_Report '" + ReqNo + "','" + Compcode + "','" + Mattype + "'," + block + "";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


            DataTable copyDataTable;
            copyDataTable = ds.Tables[0].Copy();
            copyDataTable.Rows.Clear();

            int count = 0;
            string s1 = "";
            string[] ReportType = Request.QueryString["PrintCopy"].ToString().Split(',');
            for (int j = 0; j < ReportType.Length; j++)
            {

                s1 = ReportType[j];
                if (s1 != "")
                {
                    ++count;
                    foreach (DataRow MyDataRow in ds.Tables[0].Select())
                    {
                        MyDataRow["PPage"] = count;
                        MyDataRow["LText"] = s1;
                        copyDataTable.ImportRow(MyDataRow);
                    }
                    s1 = "";
                }

            }

            ReportGen = new ReportDocument();
            // ReportDocument ReportGen = new ReportDocument();
            if (Request.QueryString["RepType"].ToString() == "0")
            {
                ReportGen.Load(Server.MapPath("requisition_Fab.rpt"));
            }
            else
                ReportGen.Load(Server.MapPath("Colour_requisition_Fab.rpt"));

            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            if (Request.QueryString["RepType"].ToString() != "0")
            {
                ReportGen.Subreports["remarkss"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                ReportGen.Subreports["Item"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                ReportGen.Subreports["Style_Image"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            }

            ReportGen.Database.Tables["reque"].SetDataSource(copyDataTable);
            ReportGen.Database.Tables["Company"].SetDataSource(ds.Tables[1]);
            ReportGen.Database.Tables["Export_Order_Detail"].SetDataSource(ds.Tables[2]);
            ReportGen.Database.Tables["STYLE_SIZE_DELIVERY"].SetDataSource(ds.Tables[3]);
            ReportGen.Database.Tables["EXPORT_ORDER"].SetDataSource(ds.Tables[4]);
            ReportGen.Database.Tables["req_remark_fabric"].SetDataSource(ds.Tables[5]);
            ReportGen.Database.Tables["USER_RIGHT"].SetDataSource(ds.Tables[6]);
            ReportGen.Database.Tables["User_right_Prod"].SetDataSource(ds.Tables[7]);
            ReportGen.Database.Tables["brand"].SetDataSource(ds.Tables[8]);
            ReportGen.Database.Tables["SmallestPCD"].SetDataSource(ds.Tables[9]);
            ReportGen.Database.Tables["Vw_Req_OrderWise"].SetDataSource(ds.Tables[10]);


            ReportGen.Subreports["remarkss"].Database.Tables["reque"].SetDataSource(copyDataTable);

            //  ReportGen.Subreports["remarkss"].Database.Tables["reque"].SetDataSource(ds.Tables[10]);

            if (Request.QueryString["RepType"].ToString() == "0")
            {
                ReportGen.Subreports["REQ_SIZE"].Database.Tables["REQ_SIZE"].SetDataSource(copyDataTable);
            }
            ReportGen.Subreports["Item"].Database.Tables["reque"].SetDataSource(copyDataTable);
            ReportGen.Subreports["Item"].Database.Tables["Export_Order_Detail"].SetDataSource(ds.Tables[2]);
            ReportGen.Subreports["Item"].Database.Tables["STYLE_SIZE_DELIVERY"].SetDataSource(ds.Tables[3]);
            ReportGen.Subreports["Style_Image"].Database.Tables["TempStyleImage"].SetDataSource(ds.Tables[12]);

            //  CrystalReportViewer2.ReportSource = TPTDoc;
            ReportGen.SetParameterValue("Break", false);
            //  ReportGen.SetParameterValue("copy_name", "Record Copy");
            ReportGen.SetParameterValue("Grop", "Yes");
            ReportGen.SetParameterValue("Company_Name", CompName);
            ReportGen.SetParameterValue("ADDRESS", "");
            ReportGen.SetParameterValue("suppress", 1);
            ReportGen.SetParameterValue("merchandiserType", 0);
            ReportGen.SetParameterValue("PrintBy", LoginName);

            ///////////**
            if (Request.QueryString["RepType"].ToString() != "0")
            {
                if (Request.QueryString["RepType"].ToString() == "1")
                {
                    ReportGen.SetParameterValue("PRINT_WISE", "N");
                    ReportGen.SetParameterValue("ReportPath", "");
                }
                else
                {
                    if (Request.QueryString["RepType"].ToString() == "3")
                        ReportGen.SetParameterValue("PRINT_WISE", "B");
                    else
                        ReportGen.SetParameterValue("PRINT_WISE", "Y");

                    ReportGen.SetParameterValue("ReportPath", "");
                }
            }


            if (copyDataTable.Rows[0]["Mismatch"].ToString() == "1")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Something wrong Please contact to administrator');", true);
            }
            else
                ExportReport(ReportGen);

        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','ReqFab')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }
    public void BindRequisitionAcc()
    {
        try
        {
            string LoginName = Session["LoginName"].ToString();

            string CompName = Session["CompanyName"].ToString();
            string ReqNo = Request.QueryString["ChallanNo"].ToString();
            string Compcode = Request.QueryString["Compcode"].ToString();
            string Mattype = "A";

            if (ReqNo.IndexOf("S") == 0)
            {
                BindSampleAccessoryRequisition(ReqNo, CompName, Compcode, LoginName, Mattype);
                return;
            }

            string str = " Select* from Style_Accessory where Id in (Select Style_Fab_Id from req_acc where Req_no ='" + ReqNo + "')    and DTTM >= '2023-01-24'  and isnull(Approve,'') = 'N' ";
            DataTable dtCheck = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dtCheck.Rows.Count > 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('BOM not approved by Merchant.');", true);
            }

            str = "OL_SPBindRequision_Report '" + ReqNo + "','" + Compcode + "','" + Mattype + "'";
            //  DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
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

            DataTable copyDataTable;
            copyDataTable = ds.Tables[0].Copy();
            copyDataTable.Rows.Clear();

            int count = 0;
            string s1 = "";
            string[] ReportType = Request.QueryString["PrintCopy"].ToString().Split(',');
            for (int j = 0; j < ReportType.Length; j++)
            {

                s1 = ReportType[j];
                if (s1 != "")
                {
                    ++count;
                    foreach (DataRow MyDataRow in ds.Tables[0].Select())
                    {
                        MyDataRow["PPage"] = count;
                        MyDataRow["LText"] = s1;
                        copyDataTable.ImportRow(MyDataRow);
                    }
                    s1 = "";
                }

            }

            ReportGen = new ReportDocument();
            if (Request.QueryString["RepType"].ToString() == "3")
            {
                ReportGen.Load(Server.MapPath("requisitionaAcc1.rpt"));//requisitiona_detailAcc2
            }
            else if (Request.QueryString["RepType"].ToString() == "4")
                ReportGen.Load(Server.MapPath("requisitiona1_CLR.rpt"));
            else if (Request.QueryString["RepType"].ToString() == "5")
                ReportGen.Load(Server.MapPath("requisitionaAcc3_extra.rpt"));
            else if (Request.QueryString["RepType"].ToString() == "6")
                ReportGen.Load(Server.MapPath("requisitionaAcc4_extra_CLR.rpt"));

            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);


            if (Request.QueryString["RepType"].ToString() == "3" || Request.QueryString["RepType"].ToString() == "4" || Request.QueryString["RepType"].ToString() == "5" || Request.QueryString["RepType"].ToString() == "6")
            {

                ReportGen.Database.Tables["REQUEa"].SetDataSource(copyDataTable);
                ReportGen.Database.Tables["Company"].SetDataSource(ds.Tables[1]);
                ReportGen.Database.Tables["EXPORT_ORDER"].SetDataSource(ds.Tables[2]);

                ReportGen.Database.Tables["req_remark_Accessory"].SetDataSource(ds.Tables[3]);
                ReportGen.Database.Tables["USER_RIGHT"].SetDataSource(ds.Tables[4]);
                ReportGen.Database.Tables["User_right_Prod"].SetDataSource(ds.Tables[5]);
                ReportGen.Database.Tables["brand"].SetDataSource(ds.Tables[6]);
                ReportGen.Database.Tables["SmallestPCD"].SetDataSource(ds.Tables[7]);
                ReportGen.Database.Tables["Vw_Req_OrderWise"].SetDataSource(ds.Tables[8]);
                ReportGen.Database.Tables["Vw_RA_Fabric_Content"].SetDataSource(ds.Tables[9]);

            }




            if (Request.QueryString["RepType"].ToString() == "3" || Request.QueryString["RepType"].ToString() == "4" || Request.QueryString["RepType"].ToString() == "5" || Request.QueryString["RepType"].ToString() == "6")
            {

                ReportGen.SetParameterValue("Grop", "Yes");
                ReportGen.SetParameterValue("Company_Name", CompName);
                ReportGen.SetParameterValue("Break Up", false);
                // ReportGen.SetParameterValue("copy_name", "Record Copy");
                ReportGen.SetParameterValue("suppress", 1);
                ReportGen.SetParameterValue("ADDRESS", "");
                ReportGen.SetParameterValue("merchandiserType", 0);
                ReportGen.SetParameterValue("IMP", "");
                ReportGen.SetParameterValue("ReportPath", "");
                ReportGen.SetParameterValue("PrintBy", LoginName);
                if (Request.QueryString["RepType"].ToString() == "4")
                    ReportGen.SetParameterValue("copy_name", "Record Copy");
            }


            if (copyDataTable.Rows[0]["Mismatch"].ToString() == "1")
            {

                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Something wrong Please contact to administrator');", true);
            }
            else
                ExportReport(ReportGen);

            //ReportGen.Close();
            //ReportGen.Dispose();

        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','ReqAcc')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }
    public void BindSampleFabricRequisition(string ReqNo, string CompName, string Compcode, string LoginName, string Mattype)
    {
        try
        {
            string str = "OL_SPBindSampleRequision_Report '" + ReqNo + "','" + Compcode + "','" + Mattype + "'";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


            DataTable copyDataTable;
            copyDataTable = ds.Tables[1].Copy();
            copyDataTable.Rows.Clear();

            int count = 0;
            string s1 = "";
            string[] ReportType = Request.QueryString["PrintCopy"].ToString().Split(',');
            for (int j = 0; j < ReportType.Length; j++)
            {

                s1 = ReportType[j];
                if (s1 != "")
                {
                    ++count;
                    foreach (DataRow MyDataRow in ds.Tables[1].Select())
                    {
                        MyDataRow["PPage"] = count;
                        MyDataRow["LText"] = s1;
                        copyDataTable.ImportRow(MyDataRow);
                    }
                    s1 = "";
                }

            }

            ReportGen = new ReportDocument();

            ReportGen.Load(Server.MapPath("Srequisition1.rpt"));


            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            ReportGen.Database.Tables["Req_Remark"].SetDataSource(ds.Tables[0]);
            ReportGen.Database.Tables["sampleReqFab"].SetDataSource(copyDataTable);

            ReportGen.SetParameterValue("Grop", "Yes");
            ReportGen.SetParameterValue("COPY_NAME", "Record Copy");
            ReportGen.SetParameterValue("Break", 0);
            ReportGen.SetParameterValue("SUPPRESS", 1);
            ReportGen.SetParameterValue("ReportPath", "");
            ReportGen.SetParameterValue("PrintBy", LoginName);

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();
            ExportReport(ReportGen);
            // ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

            //ReportGen.Close();
            //ReportGen.Dispose();
            //GC.Collect();
            ////  ReportGen = null;
            //GC.WaitForPendingFinalizers();
        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','SampleFabReq')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }
    public void BindSampleAccessoryRequisition(string ReqNo, string CompName, string Compcode, string LoginName, string Mattype)
    {
        try
        {
            string str = "OL_SPBindSampleRequision_Report '" + ReqNo + "','" + Compcode + "','" + Mattype + "'";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


            DataTable copyDataTable;
            copyDataTable = ds.Tables[1].Copy();
            copyDataTable.Rows.Clear();

            int count = 0;
            string s1 = "";
            string[] ReportType = Request.QueryString["PrintCopy"].ToString().Split(',');
            for (int j = 0; j < ReportType.Length; j++)
            {

                s1 = ReportType[j];
                if (s1 != "")
                {
                    ++count;
                    foreach (DataRow MyDataRow in ds.Tables[1].Select())
                    {
                        MyDataRow["PPage"] = count;
                        MyDataRow["LText"] = s1;
                        copyDataTable.ImportRow(MyDataRow);
                    }
                    s1 = "";
                }

            }

            ReportGen = new ReportDocument();

            ReportGen.Load(Server.MapPath("SrequisitionA1.rpt"));


            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            ReportGen.Database.Tables["Req_Remark"].SetDataSource(ds.Tables[0]);
            ReportGen.Database.Tables["sampleReqAcc"].SetDataSource(copyDataTable);


            ReportGen.SetParameterValue("Grop", "Yes");
            ReportGen.SetParameterValue("Company_Name", "");
            ReportGen.SetParameterValue("Break Up", 0);
            ReportGen.SetParameterValue("COPY_NAME", "Record Copy");

            ReportGen.SetParameterValue("SUPPRESS", 1);
            ReportGen.SetParameterValue("ReportPath", "");
            ReportGen.SetParameterValue("PrintBy", LoginName);

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();
            ExportReport(ReportGen);
            //  ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

            //ReportGen.Close();
            //ReportGen.Dispose();
            //GC.Collect();
            ////  ReportGen = null;
            //GC.WaitForPendingFinalizers();
        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','SampleAccReq')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }
    public void BindProcessFlowReport()
    {
        try
        {

            string LoginName = Session["LoginName"].ToString();

            string CompName = Session["CompanyName"].ToString();
            string ReqNo = Request.QueryString["ChallanNo"].ToString();
            string Compcode = Request.QueryString["Compcode"].ToString();
            string Mattype = "O";

            string str = "OL_SPBindRequision_Report '" + ReqNo + "','" + Compcode + "','" + Mattype + "'";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            ReportGen = new ReportDocument();

            ReportGen.Load(Server.MapPath("RptProcess_Flow.rpt"));


            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            ReportGen.Database.Tables["reque"].SetDataSource(ds.Tables[0]);
            ReportGen.Database.Tables["Company"].SetDataSource(ds.Tables[1]);
            ReportGen.Database.Tables["Export_Order_Detail"].SetDataSource(ds.Tables[2]);
            ReportGen.Database.Tables["STYLE_SIZE_DELIVERY"].SetDataSource(ds.Tables[3]);
            ReportGen.Database.Tables["EXPORT_ORDER"].SetDataSource(ds.Tables[4]);
            ReportGen.Database.Tables["req_remark_fabric"].SetDataSource(ds.Tables[5]);
            ReportGen.Database.Tables["USER_RIGHT"].SetDataSource(ds.Tables[6]);
            ReportGen.Database.Tables["User_right_Prod"].SetDataSource(ds.Tables[7]);
            ReportGen.Database.Tables["brand"].SetDataSource(ds.Tables[8]);
            ReportGen.Database.Tables["SmallestPCD"].SetDataSource(ds.Tables[9]);

            ReportGen.Subreports["PROCESS_FLOW"].Database.Tables["Vw_ProcessFlow"].SetDataSource(ds.Tables[10]);

            ReportGen.SetParameterValue("Grop", "Yes");
            ReportGen.SetParameterValue("Break", false);
            ReportGen.SetParameterValue("copy_name", "Record Copy");
            ReportGen.SetParameterValue("PrintBy", LoginName);

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();
            ExportReport(ReportGen);
            // ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

            //ReportGen.Close();
            //ReportGen.Dispose();
            //GC.Collect();
            ////  ReportGen = null;
            //GC.WaitForPendingFinalizers();
        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','ProcessFlow')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }
    public void BindPOFabReport()
    {
        try
        {
            string LoginName = Session["LoginName"].ToString();

            string CompName = Session["CompanyName"].ToString();
            string Po_No = Request.QueryString["ChallanNo"].ToString();
            string Compcode = Request.QueryString["Compcode"].ToString();
            string POType = Request.QueryString["POType"].ToString();
            string WithoutRemarkPrint = "0";
            if (Request.QueryString["POType"] != null)
                WithoutRemarkPrint = Request.QueryString["WithoutRemarkPrint"].ToString();

            string Mattype = "F";


            string str = "";
            str = "OL_SPBindPOReport '" + Po_No + "','" + Compcode + "','" + Mattype + "','" + POType + "'";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


            DataTable copyDataTable;
            copyDataTable = ds.Tables[0].Copy();
            copyDataTable.Rows.Clear();

            int count = 0;
            string s1 = "";
            string[] ReportType = Request.QueryString["PrintCopy"].ToString().Split(',');
            for (int j = 0; j < ReportType.Length; j++)
            {

                s1 = ReportType[j];
                if (s1 != "")
                {
                    ++count;
                    foreach (DataRow MyDataRow in ds.Tables[0].Select())
                    {
                        if (WithoutRemarkPrint == "1")
                            MyDataRow["remark"] = "";
                        MyDataRow["PPage"] = count;
                        MyDataRow["LText"] = s1;
                        copyDataTable.ImportRow(MyDataRow);
                    }
                    s1 = "";
                }

            }

            if (copyDataTable.Rows.Count <= 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('No record found to Print');", true);
                return;
            }

            ReportGen = new ReportDocument();
            if (ds.Tables[5].Rows[0][0].ToString() == "N")
                ReportGen.Load(Server.MapPath("poorder.rpt"));
            else
                ReportGen.Load(Server.MapPath("poorder_NEW.rpt"));

            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.Subreports["reqno"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.Subreports["YARN_DET.RPT"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.Subreports["REMARK"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.Subreports["List_view"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            ReportGen.Database.Tables["poFView"].SetDataSource(copyDataTable);
            ReportGen.Database.Tables["POView_Fab_Tax"].SetDataSource(ds.Tables[3]);

            ReportGen.Subreports["reqno"].Database.Tables["poFView"].SetDataSource(ds.Tables[0]);
            ReportGen.Subreports["YARN_DET.RPT"].Database.Tables[0].SetDataSource(ds.Tables[4]);
            ReportGen.Subreports["REMARK"].Database.Tables["Po_Reference"].SetDataSource(ds.Tables[2]);
            ReportGen.Subreports["List_view"].Database.Tables["po_Order_View"].SetDataSource(ds.Tables[1]);


            ReportGen.SetParameterValue("COPY_NAME", "Record Copy");
            ReportGen.SetParameterValue("COPY_NAME_1", "Record Copy");
            ReportGen.SetParameterValue("PrintBy", LoginName);
            ReportGen.SetParameterValue("ReportPath", "");
            ReportGen.SetParameterValue("Preview", Request.QueryString["PreviewType"].ToString());

            //ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");
            ExportReport(ReportGen);

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();

            //ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");


            //ReportGen.Close();
            //ReportGen.Dispose();
            //GC.Collect();
            ////  ReportGen = null;
            //GC.WaitForPendingFinalizers();
        }
        catch (Exception e)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Something wrong try again !');", true);
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','PoFab')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }

    public void BindPOAccReport()
    {
        try
        {
            int checkAccountCopy = 0;
            int checkMOQ = 0;
            string LoginName = Session["LoginName"].ToString();
            string CompName = Session["CompanyName"].ToString();
            string Po_No = Request.QueryString["ChallanNo"].ToString();
            string Compcode = Request.QueryString["Compcode"].ToString();
            string POType = Request.QueryString["POType"].ToString();
            string Mattype = "A";

            string str = "";
            str = "OL_SPBindPOReport '" + Po_No + "','" + Compcode + "','" + Mattype + "','" + POType + "'";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            DataTable copyDataTable;
            copyDataTable = ds.Tables[0].Copy();
            copyDataTable.Rows.Clear();

            int count = 0;
            string s1 = "";
            string[] ReportType = Request.QueryString["PrintCopy"].ToString().Split(',');
            for (int j = 0; j < ReportType.Length; j++)
            {
                if (ReportType[j].Trim().ToUpper() == "VENDOR COPY" || ReportType[j].Trim().ToUpper() == "VENDOR COPY (WITH STYLE)")
                {
                    checkMOQ = 0;
                }

                if (ReportType[j].Trim().ToUpper() == "ACCOUNTS COPY")
                {
                    checkAccountCopy = 1;
                }

                s1 = ReportType[j];
                if (s1 != "")
                {
                    ++count;
                    foreach (DataRow MyDataRow in ds.Tables[0].Select())
                    {
                        MyDataRow["PPage"] = count;
                        MyDataRow["LText"] = s1;
                        copyDataTable.ImportRow(MyDataRow);
                    }
                    s1 = "";
                }

            }


            if (copyDataTable.Rows.Count <= 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('No record found to Print');", true);
                return;
            }

            double MaxMOQ = (double)copyDataTable.Compute("Max(MOQ)", "");

            //var MaxMOQ = copyDataTable.Select("MOQ = MAX(MOQ)");
            ReportGen = new ReportDocument();

            int ListView = 1;
            if (MaxMOQ.ToString() == "0")
            {
                if (ds.Tables[5].Rows[0][0].ToString() == "N")
                    ReportGen.Load(Server.MapPath("poordera.rpt"));
                else
                    ReportGen.Load(Server.MapPath("poordera_NEW.rpt"));
            }
            else
            {
                if (checkMOQ == 0)
                {
                    if (ds.Tables[5].Rows[0][0].ToString() == "N")
                        ReportGen.Load(Server.MapPath("poordera.rpt"));
                    else
                        ReportGen.Load(Server.MapPath("poordera_NEW.rpt"));

                }
                else
                {
                    if (ds.Tables[5].Rows[0][0].ToString() == "N")
                        ReportGen.Load(Server.MapPath("poordera_MOQ.rpt"));
                    else
                    {
                        ListView = 0;
                        ReportGen.Load(Server.MapPath("poordera_NEW_MOQ.rpt"));
                    }
                }
            }



            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.Subreports["reqqq"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            if (ListView == 1)
                ReportGen.Subreports["List_View"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            ReportGen.Subreports["PO_Summary"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            ReportGen.Database.Tables["POView_Acc"].SetDataSource(copyDataTable);
            ReportGen.Database.Tables["Unit"].SetDataSource(ds.Tables[4]);
            ReportGen.Database.Tables["Po_Reference"].SetDataSource(ds.Tables[1]);
            ReportGen.Database.Tables["POView_Acc_Tax"].SetDataSource(ds.Tables[2]);

            ReportGen.Subreports["reqqq"].Database.Tables["POView_Acc"].SetDataSource(ds.Tables[0]);
            if (ListView == 1)
                ReportGen.Subreports["List_View"].Database.Tables["Po_Order_View"].SetDataSource(ds.Tables[3]);

            //Detailed Report
            ReportGen.Subreports["PO_Summary"].Database.Tables[0].SetDataSource(ds.Tables[6]);


            ReportGen.SetParameterValue("FacType", "");
            ReportGen.SetParameterValue("copy_name", "Record Copy");
            ReportGen.SetParameterValue("PrintBy", LoginName);
            ReportGen.SetParameterValue("ReportPath", "");
            ReportGen.SetParameterValue("Preview", Request.QueryString["PreviewType"].ToString());


            if (checkAccountCopy == 1 && Request.QueryString["PreviewType"].ToString() == "0")
            {
                str = "update  po_acc set AccountCopy='Y',AccountCopy_Date=getdate() ";
                str += " where po_no in(select item from dbo.split('" + Po_No + "',','))  and Compcode='" + Compcode + "'";

                str += "   insert into PoAccountCopyLog (MatType,PO_No,AccountCopy,DTTM,SCompName,SUName,GUName,CompCode) ";
                str += "  Select Distinct 'ACCESSORY',PO_No,'Y',GETDATE(),'" + HttpContext.Current.Request.UserHostAddress + "'";
                str += " ,'" + LoginName + "','" + LoginName + "',CompCode from po_Acc  ";
                str += " where po_no in(select item from dbo.split('" + Po_No + "',','))  and Compcode='" + Compcode + "'";

                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);


            }

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();
            ExportReport(ReportGen);
            // ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

            //ReportGen.Close();
            //ReportGen.Dispose();
            //GC.Collect();
            ////  ReportGen = null;
            //GC.WaitForPendingFinalizers();
        }
        catch (Exception e)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Something wrong try again !');", true);
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','PoAcc')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }
    public void BindSampleRecReport()
    {
        try
        {

            string LoginName = Session["LoginName"].ToString();

            string CompName = Session["CompanyName"].ToString();
            string Grn_No = Request.QueryString["ChallanNo"].ToString();
            string InvNo = Request.QueryString["InvNo"].ToString();
            string Compcode = Request.QueryString["Compcode"].ToString();
            string Mattype = "A";
            string CheckGSTType = "";

            string str = "";
            str = "OL_SPBindSampleReceiveReport '" + Grn_No + "','" + InvNo + "','" + Compcode + "'";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


            CheckGSTType = ds.Tables[0].Rows[0]["CheckGSTType"].ToString();

            DataTable copyDataTable;
            copyDataTable = ds.Tables[0].Copy();
            copyDataTable.Rows.Clear();

            int count = 0;
            string s1 = "";
            string s2 = "";

            string[] ReportType = Request.QueryString["PrintCopy"].ToString().Split(',');
            for (int j = 0; j < ReportType.Length; j++)
            {
                if (s1 == "")
                    s1 = ReportType[j];
                else if (s2 == "")
                    s2 = ReportType[j];

                if (s1 != "" && s2 != "")
                {
                    ++count;
                    foreach (DataRow MyDataRow in ds.Tables[0].Select())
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
                foreach (DataRow MyDataRow in ds.Tables[0].Select())
                {
                    MyDataRow["PPage"] = count;
                    MyDataRow["LText"] = s1;
                    MyDataRow["RText"] = s2;
                    copyDataTable.ImportRow(MyDataRow);
                }
                s1 = "";
                s2 = "";
            }

            ReportGen = new ReportDocument();

            if (CheckGSTType == "I")
                ReportGen.Load(Server.MapPath("SampleReceive_IGST.rpt"));
            else
                ReportGen.Load(Server.MapPath("SampleReceive.rpt"));

            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            ReportGen.Database.Tables["grnslipacc"].SetDataSource(copyDataTable);
            ReportGen.Database.Tables["Company"].SetDataSource(ds.Tables[1]);
            ReportGen.Database.Tables["PTY_MT"].SetDataSource(ds.Tables[2]);
            ReportGen.Database.Tables["PREMISES"].SetDataSource(ds.Tables[3]);

            ReportGen.Subreports[0].Database.Tables["grnslipacc"].SetDataSource(copyDataTable);
            ReportGen.Subreports[0].Database.Tables["Company"].SetDataSource(ds.Tables[1]);
            ReportGen.Subreports[0].Database.Tables["PTY_MT"].SetDataSource(ds.Tables[2]);
            ReportGen.Subreports[0].Database.Tables["PREMISES"].SetDataSource(ds.Tables[3]);

            ReportGen.Subreports[1].Database.Tables["grnslipacc"].SetDataSource(copyDataTable);
            ReportGen.Subreports[1].Database.Tables["Company"].SetDataSource(ds.Tables[1]);
            ReportGen.Subreports[1].Database.Tables["PTY_MT"].SetDataSource(ds.Tables[2]);
            ReportGen.Subreports[1].Database.Tables["PREMISES"].SetDataSource(ds.Tables[3]);

            ReportGen.SetParameterValue("COPY_NAME", "Record Copy");
            ReportGen.SetParameterValue("COPY_NAME1", "Record Copy");

            ReportGen.SetParameterValue("COPY_NAME_1", "Record Copy");
            ReportGen.SetParameterValue("SubLedger_1", "Y");

            ReportGen.SetParameterValue("COPY_NAME_2", "Record Copy");
            ReportGen.SetParameterValue("SubLedger_2", "Y");

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();
            ExportReport(ReportGen);
            //ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

            //ReportGen.Close();
            //ReportGen.Dispose();
            //GC.Collect();
            ////  ReportGen = null;
            //GC.WaitForPendingFinalizers();
        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','SampleRec')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }
    public void BindGRNFabricReport()
    {
        try
        {

            string LoginName = Session["LoginName"].ToString();

            string CompName = Session["CompanyName"].ToString();
            string GRN_NO = Request.QueryString["GRN_NO"].ToString();
            string Compcode = Request.QueryString["Compcode"].ToString();

            string str = "OL_BindGRN_Report '" + GRN_NO + "','" + Compcode + "','F'";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            ReportGen = new ReportDocument();

            if (ds.Tables[7].Rows[0][1].ToString().Trim() == "CGST")
                ReportGen.Load(Server.MapPath("grnslipfab_CGSTN.rpt"));
            else if (ds.Tables[7].Rows[0][1].ToString().Trim() == "IGST")
                ReportGen.Load(Server.MapPath("grnslipfab_IGSTN.rpt"));


            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.Subreports[0].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            if (ds.Tables[7].Rows[0][1].ToString().Trim() == "IGST")
            {
                ReportGen.Subreports[1].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            }

            //ReportGen.Database.Tables["Grnslip"].SetDataSource(ds.Tables["Grnslip"]);
            //ReportGen.Database.Tables["vwSupprecvqty"].SetDataSource(ds.Tables["vwSupprecvqty"]);
            //ReportGen.Database.Tables["company"].SetDataSource(ds.Tables["company"]);
            //ReportGen.Database.Tables["PTY_MT"].SetDataSource(ds.Tables["PTY_MT"]);
            //ReportGen.Database.Tables["PTY_MT1"].SetDataSource(ds.Tables["PTY_MT1"]);
            //ReportGen.Database.Tables["PREMISES"].SetDataSource(ds.Tables["PREMISES"]);
            //ReportGen.Subreports["bale"].Database.Tables["bale_detail"].SetDataSource(ds.Tables["bale_detail"]);

            ReportGen.Database.Tables[0].SetDataSource(ds.Tables[0]);
            ReportGen.Database.Tables[1].SetDataSource(ds.Tables[1]);
            ReportGen.Database.Tables[2].SetDataSource(ds.Tables[2]);
            ReportGen.Database.Tables[3].SetDataSource(ds.Tables[3]);
            ReportGen.Database.Tables[4].SetDataSource(ds.Tables[4]);
            ReportGen.Database.Tables[5].SetDataSource(ds.Tables[5]);
            ReportGen.Subreports[0].Database.Tables[0].SetDataSource(ds.Tables[6]);


            if (ds.Tables[7].Rows[0][1].ToString().Trim() == "IGST")
            {
                ReportGen.Subreports[1].Database.Tables[0].SetDataSource(ds.Tables[8]);
            }


            var Location = Request.QueryString["Locaton"].ToString();

            ReportGen.SetParameterValue("COPY_NAME", "Account Copy");
            ReportGen.SetParameterValue("SubLedger", "");
            ReportGen.SetParameterValue("Comp", "");
            ReportGen.SetParameterValue("Add1", "");
            ReportGen.SetParameterValue("Add2", "");
            ReportGen.SetParameterValue("Add3", "");
            ReportGen.SetParameterValue("GreyB108", "");
            ReportGen.SetParameterValue("FacType", "");

            ReportGen.SetParameterValue("ReportPath", Location);
            ReportGen.SetParameterValue("PrintBy", LoginName);
            ReportGen.SetParameterValue("PrintGateEntry", "");

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();
            ExportReport(ReportGen);
            // ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

            //ReportGen.Close();
            //ReportGen.Dispose();
            //GC.Collect();
            //// ReportGen = null;
            //GC.WaitForPendingFinalizers();
        }

        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','grnFab')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }
    public void BindGRNAccessoryReport()
    {
        try
        {
            string LoginName = Session["LoginName"].ToString();

            string CompName = Session["CompanyName"].ToString();
            string GRN_NO = Request.QueryString["GRN_NO"].ToString();
            string Compcode = Request.QueryString["Compcode"].ToString();

            string str = "OL_BindGRN_Report '" + GRN_NO + "','" + Compcode + "','A'";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            ReportGen = new ReportDocument();
            if (ds.Tables[6].Rows[0][1].ToString().Trim() == "CGST")
                ReportGen.Load(Server.MapPath("grnslipAcc_CGSTN.rpt"));
            else if (ds.Tables[6].Rows[0][1].ToString().Trim() == "IGST")
                ReportGen.Load(Server.MapPath("grnslipAcc_IGSTN.rpt"));


            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            if (ds.Tables[6].Rows[0][1].ToString().Trim() == "IGST")
                ReportGen.Subreports[0].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            ReportGen.Database.Tables[0].SetDataSource(ds.Tables[0]);
            ReportGen.Database.Tables[1].SetDataSource(ds.Tables[1]);
            ReportGen.Database.Tables[2].SetDataSource(ds.Tables[2]);
            ReportGen.Database.Tables[3].SetDataSource(ds.Tables[3]);
            ReportGen.Database.Tables[4].SetDataSource(ds.Tables[4]);
            ReportGen.Database.Tables[5].SetDataSource(ds.Tables[5]);

            if (ds.Tables[6].Rows[0][1].ToString().Trim() == "IGST")
                ReportGen.Subreports[0].Database.Tables[0].SetDataSource(ds.Tables[7]);

            var Location = Request.QueryString["Locaton"].ToString();

            ReportGen.SetParameterValue("COPY_NAME", "Account Copy");
            ReportGen.SetParameterValue("SubLedger", "");
            ReportGen.SetParameterValue("Comp", "");
            ReportGen.SetParameterValue("Add1", "");
            ReportGen.SetParameterValue("Add2", "");
            ReportGen.SetParameterValue("Add3", "");
            ReportGen.SetParameterValue("FacType", "");
            ReportGen.SetParameterValue("ReportPath", Location);
            ReportGen.SetParameterValue("PrintBy", LoginName);
            ReportGen.SetParameterValue("PrintGateEntry", "");

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();
            ExportReport(ReportGen);
            //ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");
            //ReportGen.Close();
            //ReportGen.Dispose();
            //GC.Collect();
            ////  ReportGen = null;
            //GC.WaitForPendingFinalizers();
        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','GRNAcc')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }
    public void BindBuyerOrder()
    {       ReportDocument report = new ReportDocument();
        try
        {
            string LoginName = Session["LoginName"].ToString();
            string KeyNo = Request.QueryString["KeyNo"].ToString();

            string DBServer = "vgem2";//ConfigurationManager.AppSettings["DBServer"].ToString();//"vgem2"; 
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();
            string StyleID = "0";
            if (Request.QueryString["StyleID"] != null)
                StyleID = Request.QueryString["StyleID"].ToString();

             
            string ReportPath = Server.MapPath("Export_order_summ_Style.rpt").ToString();
            report.Load(ReportPath);
            report.FileName = ReportPath;

            // lblName.Text = ReportPath;


            report.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            //TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
            //TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
            //ConnectionInfo crConnectionInfo = new ConnectionInfo();
            //Tables CrTables;
            //crConnectionInfo.ServerName = DBServer;
            //crConnectionInfo.DatabaseName = DBName;
            //crConnectionInfo.UserID = DBUser;
            //crConnectionInfo.Password = DBPassword;
            //CrTables = report.Database.Tables;
            //foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
            //{
            //    crtableLogoninfo = CrTable.LogOnInfo;
            //    crtableLogoninfo.ConnectionInfo = crConnectionInfo;
            //    CrTable.ApplyLogOnInfo(crtableLogoninfo);
            //}


            string str = " Select PR.PREMISES ,C.Company_Alias   from EXPORT_ORDER EO left Join PREMISES PR on EO.CompCode = PR.CompCode ";
            str += " Left Join company C on C.id = PR.companyid  where EO.KEY_NUMBER =  '" + KeyNo + "' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            //report.RecordSelectionFormula = " {EXPORT_ORDER_DETAIL.KEY_NUMBER} = '" + KeyNo + "' ";
            // report.SetParameterValue("qty", 0);
            //  report.SetParameterValue("type", "");
            report.SetParameterValue("KeyNo", KeyNo);
            report.SetParameterValue("company", dt.Rows[0][1].ToString());
            report.SetParameterValue("premises", dt.Rows[0][0].ToString());
            report.SetParameterValue("PrintBy", LoginName);
            report.SetParameterValue("Style", StyleID);
            //report.SetParameterValue("Location", "");

            //   report.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, false, "BuyerOrder");
            //ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

            ExportReport(report);

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = report.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //report.Close();
            //report.Dispose();

        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','BuyerOrder')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        { report.Close();
            report.Dispose();
       
        }

    }

    public void BindBOReport()
    {
        try
        {
            string LoginName = Session["LoginName"].ToString();
            string CompName = Session["CompanyName"].ToString();

            // string Status = "Un Shipped";// Session["CompanyName"].ToString();

            var ReportType = Request.QueryString["ReportType"].ToString();
            var ReportGroup = Request.QueryString["ReportGroup"].ToString();
            var CompCode = Request.QueryString["Premises"].ToString();
            var BuyerIds = Request.QueryString["BuyerIds"].ToString();
            var FromDate = Request.QueryString["Fromdate"].ToString();
            var ToDate = Request.QueryString["ToDate"].ToString();
            var RepStatus = Request.QueryString["Status"].ToString();
            var Segment = Request.QueryString["SegmentText"].ToString();
            var Brand = Request.QueryString["Brand"].ToString();
            var Division = Request.QueryString["Division"].ToString();
            var SampleMerchant = Request.QueryString["SMerchandiser"].ToString();
            var ProdMerchant = Request.QueryString["ProdMerchandiser"].ToString();
            var GroupDate = Request.QueryString["GroupDate"].ToString();
            var QC_Qty = Request.QueryString["QC_Qty"].ToString();
            var DataGroupBy = Request.QueryString["DataGroupBy"].ToString();
            var WithData = Request.QueryString["WithData"].ToString();
            string Status = "Un Shipped,Partial,Projected";
            var Consolidate = Request.QueryString["Consolidate"].ToString();

            string DetailReportType = "0"; // Style Wise Report
            // DetailReportType = "1"; // PO Wise Report
            //DetailReportType = "2"; // Print +Colour Wise

            string WithCompCode = "", WithBuyerIds = "";
            if (ReportType == "2")
            {
                DataTable dtFilter = new DataTable();
                string strFilter = "Select (Select ',' + Filter_Code from  Buyer_Filter where Filter_Type ='PREMISES' for xml path('')) Premises ";
                strFilter += " ,(Select  Filter_Code + ',' from  Buyer_Filter where Filter_Type ='BUYER' for xml path('')) BUYER ";
                dtFilter = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strFilter).Tables[0];
                if (dtFilter.Rows.Count > 0)
                {
                    WithCompCode = dtFilter.Rows[0]["Premises"].ToString();
                    WithBuyerIds = dtFilter.Rows[0]["BUYER"].ToString();
                }
            }

            DetailReportType = Request.QueryString["ReportTypeSelecor"].ToString();
            var DelDateType = 0;

            DelDateType = int.Parse(Request.QueryString["DelDateType"].ToString());
            var Season = Request.QueryString["Season"].ToString();
            var TBD = Request.QueryString["TBD"].ToString();

            if (RepStatus == "0")
            {
                Status = "Un Shipped";
            }
            else if (RepStatus == "1")
            {
                Status = "Shipped";
            }
            else if (RepStatus == "2")
            {
                Status = "Un Shipped,Projected";
            }
            else if (RepStatus == "7")
            {
                Status = "Projected";
            }

            string str = "", ReportGroup2 = "0";

            if (ReportGroup == "Premises C")
            {
                ReportGroup = "Premises";
                ReportGroup2 = "1";
            }

            if (ReportGroup == "Buyer C")
            {
                ReportGroup = "Buyer";
                ReportGroup2 = "1";
            }

            if (ReportGroup == "Buyer (Style Count)  C")
            {
                ReportGroup = "Buyer";
                ReportGroup2 = "2";
            }
            if (ReportGroup == "Buyer (Style Count)")
            {
                ReportGroup = "Buyer";
                ReportGroup2 = "3";
            }



            //  var LoginName = Session["LoginName"];

            // ReportType = "1";
            if (DelDateType == 1)
            {
                str = "[OL_BuyerOrder_Report] '" + GroupDate + "','1','" + ReportGroup + "','" + FromDate + "','" + ToDate + "','" + RepStatus + "'";
                str += ",'" + Segment + "','" + CompCode + "','" + BuyerIds + "','" + Brand + "','" + Division + "','" + SampleMerchant + "','" + ProdMerchant + "'";
                str += " ,'" + WithData + "' ,'" + QC_Qty + "','" + DelDateType + "','" + Season + "','" + WithCompCode + "','" + WithBuyerIds + "'," + ReportType + ",'" + LoginName + "'," + TBD + "";
            }
            else
            {
                str = "[OL_BuyerOrder_ReportExcountry] '" + GroupDate + "','1','" + ReportGroup + "','" + FromDate + "','" + ToDate + "','" + RepStatus + "'";
                str += ",'" + Segment + "','" + CompCode + "','" + BuyerIds + "','" + Brand + "','" + Division + "','" + SampleMerchant + "','" + ProdMerchant + "'";
                str += " ,'" + WithData + "' ,'" + QC_Qty + "','" + DelDateType + "','" + Season + "','" + WithCompCode + "','" + WithBuyerIds + "'," + ReportType + ",'" + LoginName + "'," + TBD + "";
            }

            if (ReportGroup == "BuyerSegment" || ReportGroup == "BuyerActualSegment")
            {
                ReportGroup = "Buyer";
                ReportGroup2 = "4";
            }

            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen = new ReportDocument();

            if (ReportType == "0")
            {
                if (RepStatus == "1")
                {
                    if (ReportGroup.Trim().ToUpper() == "BUYERBRAND")
                        ReportGen.Load(Server.MapPath("summBrand_V_Q.rpt"));
                    else
                        ReportGen.Load(Server.MapPath("summBuyer_V_Q.rpt"));
                }
                else
                {
                    if (ReportGroup.Trim().ToUpper() == "BUYERSTYLE")
                    {
                        ReportGen.Load(Server.MapPath("SUMM_orderby.rpt"));
                    }
                    if (ReportGroup.Trim().ToUpper() == "BUYERBRAND")
                    {
                        if (WithData == "0")
                        {
                            if (DelDateType == 1)
                            {
                                ReportGen.Load(Server.MapPath("SummaryBrand.rpt"));// Ex-Factory
                            }
                            else
                                ReportGen.Load(Server.MapPath("SummaryBrand.rpt"));// Ex-Country
                        }
                        if (WithData == "1")
                        {
                            ReportGen.Load(Server.MapPath("summBrand_V_Q.rpt"));
                        }
                    }
                    if (ReportGroup.Trim().ToUpper() == "BUYER")
                    {
                        if (ReportGroup2 == "2")
                        {
                            if (DelDateType == 1)
                                ReportGen.Load(Server.MapPath("exSummaryBuyer_Status_sc.rpt"));
                            else
                                ReportGen.Load(Server.MapPath("SummaryBuyer_Status_sc.rpt"));
                        }
                        else if (ReportGroup2 == "3")
                        {
                            if (DelDateType == 1)
                                ReportGen.Load(Server.MapPath("exSummaryBuyer_sc.rpt"));
                            else
                                ReportGen.Load(Server.MapPath("SummaryBuyer_sc.rpt"));
                        }
                        else if (ReportGroup2 == "4")
                        {
                            // if (DelDateType == 1)
                            ReportGen.Load(Server.MapPath("exSummaryBuyer_SegmentNew.rpt"));
                            //ReportGen.Load(Server.MapPath("exSummaryBuyer_Segment.rpt"));
                            //else
                            //    ReportGen.Load(Server.MapPath("SummaryBuyer_Segment.rpt"));
                        }
                        else if (ReportGroup2 == "1")
                        {
                            if (DelDateType == 1)
                                ReportGen.Load(Server.MapPath("exSummaryBuyer_Status.rpt"));
                            else
                                ReportGen.Load(Server.MapPath("SummaryBuyer_Status.rpt"));
                        }
                        else
                        {
                            if (WithData == "0")
                            {
                                if (DelDateType == 1)
                                {
                                    ReportGen.Load(Server.MapPath("exSummaryBuyer.rpt"));// Ex-Factory
                                }
                                else
                                    ReportGen.Load(Server.MapPath("SummaryBuyer.rpt"));// Ex-Country
                            }
                            if (WithData == "1")
                            {
                                ReportGen.Load(Server.MapPath("summBuyer_V_Q.rpt"));
                            }
                        }
                    }
                    else if (ReportGroup.Trim().ToUpper() == "PREMISES")
                    {
                        if (WithData == "0")
                        {
                            if (ReportGroup2 == "1")
                            {
                                if (DelDateType == 1)
                                    ReportGen.Load(Server.MapPath("ExsummaryfactoryWCP.rpt"));
                                else
                                    ReportGen.Load(Server.MapPath("summaryfactoryWCP.rpt"));
                            }
                            else
                            {
                                if (DelDateType == 1)
                                    ReportGen.Load(Server.MapPath("ExSummaryfactory.rpt"));//ExSummaryfactory //ExsummaryfactoryConsolidate
                                else
                                    ReportGen.Load(Server.MapPath("Summaryfactory.rpt"));
                            }
                        }
                        if (WithData == "1")
                        {
                            ReportGen.Load(Server.MapPath("summfactory_V_Q.rpt"));
                        }
                    }

                    //else if (ReportGroup.Trim().ToUpper() == "PREMISES")
                    //{
                    //    if (DelDateType == 1)
                    //        ReportGen.Load(Server.MapPath("ExSummaryfactory.rpt"));
                    //    else
                    //        ReportGen.Load(Server.MapPath("Summaryfactory.rpt"));
                    //}
                    //else if ((ReportGroup.Trim().ToUpper() == "BUYER" || ReportGroup.Trim().ToUpper() == "BUYERBRAND") && RepStatus == "2")
                    //{
                    //    if (DelDateType == 1)
                    //        ReportGen.Load(Server.MapPath("ExsummaryfactoryWCP.rpt"));
                    //    else
                    //        ReportGen.Load(Server.MapPath("summaryfactoryWCP.rpt"));
                    //}

                }
            }
            else if (ReportType == "1")
            {
                if (RepStatus != "1")//|| RepStatus == "9" || RepStatus == "10"
                {
                    if (DetailReportType == "1") // orderInfo_225  PO wISE rEPORT // orderInfo2 Print Colour Wise 
                    {
                        ReportGen.Load(Server.MapPath("orderInfo2_Po.rpt"));
                        // ReportGen.Load(Server.MapPath("orderInfo_225.rpt")); // Un shipped  Style WIse Report
                    }
                    else if (DetailReportType == "2")
                    {
                        ReportGen.Load(Server.MapPath("orderInfo2.rpt")); // Print Colour Wise 
                    }
                    else if (DetailReportType == "0")
                    {
                        ReportGen.Load(Server.MapPath("orderInfo - Copy.rpt")); // Currency Wise 
                        // ReportGen.Load(Server.MapPath("orderInfo_Curr.rpt")); // Currency Wise 
                    }
                }
                else
                {
                    ReportGen.Load(Server.MapPath("shipped_buyerorder_Lpo.rpt"));
                }
            }
            else if (ReportType == "2")
            {
                ReportGen.Load(Server.MapPath("summaryOrderBook.rpt"));// Alwayas second Report  Opend in all cases  
            }

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.Database.Tables[0].SetDataSource(ds.Tables[0]);

            //ReportGen.Load(Server.MapPath("ExSummaryfactoryWCP.rpt"));
            string Premises = "", Company = "", BuyerName = "";
            if (ds.Tables[0].Rows.Count > 0)
            {
                // Premises = ds.Tables[0].Rows[0]["Premises"].ToString();
                Premises = ds.Tables[0].Rows[0]["Company"].ToString() + " " + ds.Tables[0].Rows[0]["Premises"].ToString();
                Company = ds.Tables[0].Rows[0]["Company"].ToString() + " " + ds.Tables[0].Rows[0]["Premises"].ToString();
                BuyerName = ds.Tables[0].Rows[0]["Name"].ToString();
            }

            string ShipStatus = string.Empty;
            if (Status != "" && Status != "Un Shipped,Projected")//"Unshipped Orders (Including Projected)")
            {
                if (Status == "Shipped (Full)")
                    ShipStatus = "";
                else if (Status == "Shipped")
                    ShipStatus = "Partial";
                else if (Status == "Un Shipped")
                    ShipStatus = "Un Shipped";
                else if (Status == "Partial")
                    ShipStatus = "Partial";
                else if (Status == "QC Passed")
                    ShipStatus = "QC Passed";
                else
                    ShipStatus = "";
            }
            else if (Status != "" && Status == "Un Shipped,Projected")//"Unshipped Orders (Including Projected)")
                ShipStatus = "Un Shipped";
            else
                ShipStatus = "";

            string ShipStatus1 = string.Empty;
            if (Status == "Shipped")
                ShipStatus1 = "Shipped";
            else if (Status == "Short Shipped")
                ShipStatus1 = "Un Shipped";
            else
                ShipStatus1 = "";

            if (Status == "Un Shipped")
                Status = "Unshipped Orders";
            else if (Status == "Shipped (Full)")
                Status = "Shipped Orders";
            else if (Status == "Shipped")
                Status = "Shipped Orders";
            else if (Status == "Partial")
                Status = "Partial Orders";
            else if (Status == "Cancelled" || RepStatus == "9")
                Status = "Cancelled Orders";
            else if (Status == "Projected")
                Status = "Projected Orders";
            else if (Status == "Un Shipped,Projected")
                Status = "Unshipped Orders (Including Projected) ";
            //Status = "<span style='color:Green;'>Unshipped Orders (</span> <span style='background: yellow;color:red;'>Including Projected </span><span style='color:Green;'>)</span> ";
            else if (Status == "Short Shipped")
                Status = "Short Shipped Orders";
            else if (Status == "QC Passed")
                Status = "QC Passed Orders";
            else if (RepStatus == "10")
                Status = "Hold Orders";
            else
                Status = "All Orders";

            var dateTitle = "";

            if (DelDateType == 0)
                dateTitle = "Shipped Date";

            if (DelDateType == 2)
                dateTitle = "Ex-Country Date";

            if (DelDateType == 1)
                dateTitle = "Ex-Factory Date";

            if (DelDateType == 4)
                dateTitle = "Order Entry Date";

            string Daterange = FromDate + " To " + ToDate;
            if (ReportType == "0")
            {
                if (ReportGroup.Trim().ToUpper() == "BUYERBRAND")
                {
                    if (WithData == "0")
                    {
                        ReportGen.SetParameterValue("dateRange", Daterange);
                        ReportGen.SetParameterValue("avgRate", 0);
                        ReportGen.SetParameterValue("Status1", Status);
                        ReportGen.SetParameterValue("Company", Company);
                        ReportGen.SetParameterValue("Premises", Premises);
                        ReportGen.SetParameterValue("ShipStatus", ShipStatus);
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("BasedOn", dateTitle);
                        else
                            ReportGen.SetParameterValue("BasedOn", dateTitle);
                        ReportGen.SetParameterValue("RptStyle", "Summary Brand Wise");
                        ReportGen.SetParameterValue("PrintBy", LoginName);
                        ReportGen.SetParameterValue("Location", "");
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("RptCriteria", "Report Criteria:-" + dateTitle);
                        else if (DelDateType == 4)
                            ReportGen.SetParameterValue("RptCriteria", "Report Criteria:-" + dateTitle);
                        else
                            ReportGen.SetParameterValue("RptCriteria", "Report Criteria:-" + dateTitle);

                        ReportGen.SetParameterValue("ShipStatus1", ShipStatus1);
                    }
                    else
                    {
                        ReportGen.SetParameterValue("typeOrd", Status);
                        ReportGen.SetParameterValue("dateRange", Daterange);
                        ReportGen.SetParameterValue("Status1", Status);
                        ReportGen.SetParameterValue("ordLbl", 0);
                        ReportGen.SetParameterValue("avgRate", 0);
                        ReportGen.SetParameterValue("Company", Company);
                        ReportGen.SetParameterValue("Premises", Premises);
                        ReportGen.SetParameterValue("us_dollar", 0);
                        ReportGen.SetParameterValue("ShipStatus", ShipStatus);
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("BasedOn", dateTitle);
                        else if (DelDateType == 4)
                            ReportGen.SetParameterValue("BasedOn", dateTitle);
                        else
                            ReportGen.SetParameterValue("BasedOn", dateTitle);

                        ReportGen.SetParameterValue("RptStyle", "Summary Buyer Wise");

                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("RptCriteria", "Buyer, Status, " + dateTitle);
                        else if (DelDateType == 4)
                            ReportGen.SetParameterValue("RptCriteria", "Buyer, Status, " + dateTitle);
                        else
                            ReportGen.SetParameterValue("RptCriteria", "Buyer, Status, " + dateTitle);
                        ReportGen.SetParameterValue("Location", "");
                        ReportGen.SetParameterValue("PrintBy", LoginName);
                        ReportGen.SetParameterValue("ShipStatus1", ShipStatus1);

                    }

                }
                else if (ReportGroup.Trim().ToUpper() == "BUYERSTYLE")// && RepStatus != "2"
                {
                    ReportGen.SetParameterValue("typeOrd", "style");
                    ReportGen.SetParameterValue("dateRange", Daterange);
                    ReportGen.SetParameterValue("Status1", Status);
                    ReportGen.SetParameterValue("ordLbl", "Style");
                    ReportGen.SetParameterValue("avgRate", 0);
                    ReportGen.SetParameterValue("company", Company);
                    ReportGen.SetParameterValue("Premises", Premises);
                    ReportGen.SetParameterValue("ShipStatus", ShipStatus);
                    if (DelDateType == 1)
                        ReportGen.SetParameterValue("BasedOn", dateTitle);
                    else
                        ReportGen.SetParameterValue("BasedOn", dateTitle);

                    ReportGen.SetParameterValue("RptStyle", "Summary Buyer Wise");
                    if (DelDateType == 1)
                        ReportGen.SetParameterValue("RptCriteria", "Buyer, Status, " + dateTitle);
                    else
                        ReportGen.SetParameterValue("RptCriteria", "Buyer, Status, " + dateTitle);
                    ReportGen.SetParameterValue("Location", "");
                    ReportGen.SetParameterValue("PrintBy", LoginName);
                    ReportGen.SetParameterValue("ShipStatus1", ShipStatus1);
                }
                else if (ReportGroup.Trim().ToUpper() == "BUYER")// && RepStatus != "2"
                {
                    if (ReportGroup2 == "1" || ReportGroup2 == "2" || ReportGroup2 == "3")
                    {
                        ReportGen.SetParameterValue("dateRange", Daterange);
                        ReportGen.SetParameterValue("Status1", Status);

                        ReportGen.SetParameterValue("Filtering", "");
                        ReportGen.SetParameterValue("PREMISES", Premises);
                        ReportGen.SetParameterValue("Company", Company);
                        ReportGen.SetParameterValue("Buyer", BuyerName);

                        ReportGen.SetParameterValue("ShipStatus", ShipStatus);
                        ReportGen.SetParameterValue("PrintBy", LoginName);
                        ReportGen.SetParameterValue("Location", "");
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("RptCriteria", "Report Criteria:-" + dateTitle);
                        else if (DelDateType == 4)
                            ReportGen.SetParameterValue("RptCriteria", "Report Criteria:-" + dateTitle);
                        else
                            ReportGen.SetParameterValue("RptCriteria", "Report Criteria:-" + dateTitle);

                        ReportGen.SetParameterValue("ShipStatus1", ShipStatus1);
                        if (ReportGroup2 == "3")
                            ReportGen.SetParameterValue("ItemGroup", "N");
                    }
                    else
                    {
                        if (RepStatus == "1")
                        {
                            ReportGen.SetParameterValue("typeOrd", Status);
                            ReportGen.SetParameterValue("dateRange", Daterange);
                            ReportGen.SetParameterValue("Status1", Status);
                            ReportGen.SetParameterValue("ordLbl", 0);
                            ReportGen.SetParameterValue("avgRate", 0);
                            ReportGen.SetParameterValue("Company", Company);
                            ReportGen.SetParameterValue("Premises", Premises);
                            ReportGen.SetParameterValue("us_dollar", 0);
                            ReportGen.SetParameterValue("ShipStatus", ShipStatus);
                            if (DelDateType == 1)
                                ReportGen.SetParameterValue("BasedOn", DelDateType);
                            else if (DelDateType == 4)
                                ReportGen.SetParameterValue("BasedOn", DelDateType);
                            else
                                ReportGen.SetParameterValue("BasedOn", DelDateType);

                            ReportGen.SetParameterValue("RptStyle", "Summary Buyer Wise");

                            if (DelDateType == 1)
                                ReportGen.SetParameterValue("RptCriteria", "Buyer, Status, " + dateTitle);
                            else if (DelDateType == 4)
                                ReportGen.SetParameterValue("RptCriteria", "Buyer, Status, " + dateTitle);
                            else
                                ReportGen.SetParameterValue("RptCriteria", "Buyer, Status, " + dateTitle);

                            ReportGen.SetParameterValue("Location", "");
                            ReportGen.SetParameterValue("PrintBy", LoginName);
                            ReportGen.SetParameterValue("ShipStatus1", ShipStatus1);
                        }
                        else if (WithData == "0")
                        {
                            ReportGen.SetParameterValue("Status1", Status);
                            ReportGen.SetParameterValue("ShipStatus", ShipStatus);
                            ReportGen.SetParameterValue("PrintBy", LoginName);
                            ReportGen.SetParameterValue("Location", "");


                            //if (DelDateType == 1)
                            //    ReportGen.SetParameterValue("RptCriteria", dateTitle);
                            //else if (DelDateType == 4)
                            //    ReportGen.SetParameterValue("RptCriteria", dateTitle);
                            //else
                            //    ReportGen.SetParameterValue("RptCriteria", dateTitle);

                            if (DelDateType == 1)
                                ReportGen.SetParameterValue("RptCriteria", "Report Criteria:-" + dateTitle);
                            else if (DelDateType == 4)
                                ReportGen.SetParameterValue("RptCriteria", "Report Criteria:-" + dateTitle);
                            else
                                ReportGen.SetParameterValue("RptCriteria", "Report Criteria:-" + dateTitle);

                            ReportGen.SetParameterValue("ShipStatus1", ShipStatus1);
                            if (RepStatus != "1")
                                ReportGen.SetParameterValue("ItemGroup", "N");
                        }
                        else
                        {
                            ReportGen.SetParameterValue("typeOrd", Status);
                            ReportGen.SetParameterValue("dateRange", Daterange);
                            ReportGen.SetParameterValue("Status1", Status);
                            ReportGen.SetParameterValue("ordLbl", 0);
                            ReportGen.SetParameterValue("avgRate", 0);
                            ReportGen.SetParameterValue("Company", Company);
                            ReportGen.SetParameterValue("Premises", Premises);
                            ReportGen.SetParameterValue("us_dollar", 0);
                            ReportGen.SetParameterValue("ShipStatus", ShipStatus);
                            if (DelDateType == 1)
                                ReportGen.SetParameterValue("BasedOn", DelDateType);
                            else if (DelDateType == 4)
                                ReportGen.SetParameterValue("BasedOn", DelDateType);
                            else
                                ReportGen.SetParameterValue("BasedOn", DelDateType);

                            ReportGen.SetParameterValue("RptStyle", "Summary Buyer Wise");

                            if (DelDateType == 1)
                                ReportGen.SetParameterValue("RptCriteria", "Buyer, Status, " + dateTitle);
                            else if (DelDateType == 4)
                                ReportGen.SetParameterValue("RptCriteria", "Buyer, Status, " + dateTitle);
                            else
                                ReportGen.SetParameterValue("RptCriteria", "Buyer, Status, " + dateTitle);

                            ReportGen.SetParameterValue("Location", "");
                            ReportGen.SetParameterValue("PrintBy", LoginName);
                            ReportGen.SetParameterValue("ShipStatus1", ShipStatus1);
                        }

                    }

                }
                else if (ReportGroup.Trim().ToUpper() == "PREMISES" || ((ReportGroup.Trim().ToUpper() == "BUYER" || ReportGroup.Trim().ToUpper() == "BUYERBRAND")))// && RepStatus == "2"
                {
                    if (WithData == "0")
                    {
                        ReportGen.SetParameterValue("dateRange", Daterange);
                        ReportGen.SetParameterValue("Status1", Status);
                        ReportGen.SetParameterValue("avgRate", 0);
                        ReportGen.SetParameterValue("Company", Company);
                        ReportGen.SetParameterValue("Premises", "");
                        ReportGen.SetParameterValue("Filtering", "");
                        ReportGen.SetParameterValue("buyer", BuyerName);

                        ReportGen.SetParameterValue("ShipStatus", ShipStatus);
                        ReportGen.SetParameterValue("PrintBy", LoginName);
                        ReportGen.SetParameterValue("Location", "");
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("RptCriteria", "Report Criteria:-" + dateTitle);
                        else if (DelDateType == 4)
                            ReportGen.SetParameterValue("RptCriteria", "Buyer, Status, " + dateTitle);
                        else
                            ReportGen.SetParameterValue("RptCriteria", "Report Criteria:-" + dateTitle);
                        ReportGen.SetParameterValue("ShipStatus1", ShipStatus1);
                        ReportGen.SetParameterValue("Consolidate", Consolidate);
                    }
                    else
                    {
                        ReportGen.SetParameterValue("typeOrd", Status);
                        ReportGen.SetParameterValue("dateRange", Daterange);
                        ReportGen.SetParameterValue("Status1", Status);
                        ReportGen.SetParameterValue("ordLbl", 0);
                        ReportGen.SetParameterValue("avgRate", 0);
                        ReportGen.SetParameterValue("Company", Company);
                        ReportGen.SetParameterValue("Premises", Premises);
                        ReportGen.SetParameterValue("us_dollar", 0);
                        ReportGen.SetParameterValue("ShipStatus", ShipStatus);
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("BasedOn", dateTitle);
                        else
                            ReportGen.SetParameterValue("BasedOn", dateTitle);

                        ReportGen.SetParameterValue("RptStyle", "Summary Buyer Wise");
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("RptCriteria", "Buyer, Status, " + dateTitle);
                        else
                            ReportGen.SetParameterValue("RptCriteria", "Buyer, Status, " + dateTitle);
                        ReportGen.SetParameterValue("Location", "");
                        ReportGen.SetParameterValue("PrintBy", LoginName);
                        ReportGen.SetParameterValue("ShipStatus1", ShipStatus1);
                        ReportGen.SetParameterValue("Consolidate", Consolidate);
                    }
                }
            }
            else if (ReportType == "1")
            {
                if (RepStatus != "1") // Unshipped Style Wise || RepStatus == "10" || RepStatus == "9"
                {
                    ReportGen.SetParameterValue("PREMISES", Premises);
                    ReportGen.SetParameterValue("dateRange", Daterange);
                    ReportGen.SetParameterValue("ShipStatus", ShipStatus);
                    if (DetailReportType == "0")
                    {
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("BasedOn", dateTitle);
                        else
                            ReportGen.SetParameterValue("BasedOn", dateTitle);
                        ReportGen.SetParameterValue("RptStyle", "Detail For Merchandiser");
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("RptCriteria", "Buyer,Status," + dateTitle);
                        else
                            ReportGen.SetParameterValue("RptCriteria", "Buyer,Status," + dateTitle);

                    }
                    else if (DetailReportType == "1")
                    {
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("BasedOn", dateTitle);
                        else
                            ReportGen.SetParameterValue("BasedOn", dateTitle);
                        ReportGen.SetParameterValue("RptStyle", "Detail For Merchandiser");
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("RptCriteria", "Buyer,Status," + dateTitle);
                        else
                            ReportGen.SetParameterValue("RptCriteria", "Buyer,Status," + dateTitle);
                    }

                    else if (DetailReportType == "2")
                    {
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("BasedOn", dateTitle);
                        else
                            ReportGen.SetParameterValue("BasedOn", dateTitle);
                        ReportGen.SetParameterValue("RptStyle", "Detail For Merchandiser");
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("RptCriteria", "Buyer,Status," + dateTitle);
                        else
                            ReportGen.SetParameterValue("RptCriteria", "Buyer,Status," + dateTitle);
                    }
                    ReportGen.SetParameterValue("PrintBy", LoginName);
                    ReportGen.SetParameterValue("Location", "");
                    ReportGen.SetParameterValue("ShipStatus1", ShipStatus1);
                    if (QC_Qty == "1")
                        QC_Qty = "Y";
                    ReportGen.SetParameterValue("QC", QC_Qty);
                }
                else
                {

                    ReportGen.SetParameterValue("dateRange", Daterange);
                    ReportGen.SetParameterValue("Status1", ShipStatus1);
                    ReportGen.SetParameterValue("gtype", "1");
                    ReportGen.SetParameterValue("Company", Company);
                    ReportGen.SetParameterValue("PREMISES", Premises);
                    ReportGen.SetParameterValue("BasedOn", dateTitle);
                    ReportGen.SetParameterValue("RptStyle", "Shipped PO Number Wise");
                    ReportGen.SetParameterValue("RptCriteria", "Buyer," + dateTitle);
                    ReportGen.SetParameterValue("PrintBy", LoginName);
                    ReportGen.SetParameterValue("Location", "");
                }
            }
            else if (ReportType == "2")
            {

                string LastMonth = "";
                ReportGen.SetParameterValue("dateRange", Daterange);
                ReportGen.SetParameterValue("Status1", ShipStatus1);
                ReportGen.SetParameterValue("ShipStatus", ShipStatus);
                ReportGen.SetParameterValue("BasedOn", dateTitle);
                ReportGen.SetParameterValue("RptStyle", "Shipped PO Number Wise");
                ReportGen.SetParameterValue("RptCriteria", "Buyer," + dateTitle);
                ReportGen.SetParameterValue("PrintBy", LoginName);
                ReportGen.SetParameterValue("Location", "");
                ReportGen.SetParameterValue("ShipStatus1", ShipStatus1);

                // if (ds.Tables[0].Rows.Count > 0)
                {

                    //  DataTable DtExpr1 = ds.Tables[0].DefaultView.ToTable(true, "Expr1", "Expr3", "Expr2");
                    //  DataView objDV = new DataView(DtExpr1);
                    //  objDV.Sort = "Expr3,Expr2 ASC";

                    string Sql = " Select LEFT(DATENAME(month, DDate), 3) + ' - ' + DATENAME(year,DDate) Expr1 ";
                    Sql += "    from  DaysList  ";
                    Sql += " where DDate Between  '" + FromDate + "' and '" + ToDate + "'  ";
                    Sql += " group by LEFT(DATENAME(month, DDate), 3), DATENAME(year,DDate), year(DDate),month(DDate)  ";
                    Sql += " Order by  year(DDate),month(DDate)  ";
                    DataTable dtMonth = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Sql).Tables[0];

                    DataView objDV = new DataView(dtMonth);

                    LastMonth = DateTime.Now.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd");

                    for (int M = 0; M < objDV.Table.Rows.Count; M++)
                    {
                        int RowCount = (M + 1);
                        //LastMonth = (Convert.ToInt16(objDV.ToTable().Rows[M]["Expr2"].ToString()) + 1).ToString() + "-" + objDV.ToTable().Rows[M]["Expr1"].ToString();
                        if (RowCount <= 6)
                            LastMonth = Convert.ToDateTime(("01-" + objDV.ToTable().Rows[M]["Expr1"].ToString()).Replace(" ", "")).AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd");
                        //if (RowCount == 6)
                        //{
                        //    LastMonth = Convert.ToDateTime(("01-" + LastMonth).Replace(" ", "")).AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd");
                        //}

                        if (RowCount < 10 && RowCount != 7)
                        {
                            ReportGen.SetParameterValue("M0" + RowCount, objDV.ToTable().Rows[M]["Expr1"].ToString());
                        }
                        else if (RowCount == 7)
                        {
                            ReportGen.SetParameterValue("M0" + RowCount, "> Remaining");
                        }
                        else
                        {
                            ReportGen.SetParameterValue("M" + RowCount, objDV.ToTable().Rows[M]["Expr1"].ToString());
                        }
                    }

                    for (int M = objDV.Table.Rows.Count; M < 12; M++)
                    {
                        int RowCount = (M + 1);
                        if (RowCount < 10 && RowCount != 7)
                        {
                            ReportGen.SetParameterValue("M0" + RowCount, "");
                        }
                        else if (RowCount == 7)
                        {
                            ReportGen.SetParameterValue("M0" + RowCount, "> Remaining");
                        }
                        else
                        {
                            ReportGen.SetParameterValue("M" + RowCount, "");
                        }
                    }
                }

                ReportGen.SetParameterValue("Company", Company);
                ReportGen.SetParameterValue("PREMISES", Premises);
                ReportGen.SetParameterValue("Filtering", "");
                ReportGen.SetParameterValue("Buyer", BuyerName);
                ReportGen.SetParameterValue("EndDate", LastMonth);

                if (ReportType == "1")
                    ReportGen.SetParameterValue("DateFilter", "BYDD");
                else if (ReportType == "2")
                    ReportGen.SetParameterValue("DateFilter", "EXFD");
                else
                    ReportGen.SetParameterValue("DateFilter", "SHPD");

                ReportGen.SetParameterValue("group", "");
            }

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();
             ExportReport(ReportGen);
            //ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");
            //ReportGen.Close();
            //ReportGen.Dispose();
            //GC.Collect();
            ////  ReportGen = null;
            //GC.WaitForPendingFinalizers();

        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','BOReport')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
           // ReportGen.Close();
           // ReportGen.Dispose();
        }
    }
    public void BindIssuechallanAccReport()
    {
        //  string LoginName = Session["LoginName"].ToString();

        //   DataSet dt = GetData();
        try
        {
            DataSet dt = new DataSet();
            string str = " Sp_Ol_ChallanReport '" + Request.QueryString["ChallanNo"].ToString() + "','A','" + Request.QueryString["Compcode"].ToString() + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


            DataTable copyDataTable;
            copyDataTable = dt.Tables[0].Copy();
            copyDataTable.Rows.Clear();


            int count = 0;
            string s1 = "", s2 = "";
            string[] ReportType = Request.QueryString["PrintCopy"].ToString().Split(',');
            for (int j = 0; j < ReportType.Length; j++)
            {

                if (s1 == "")
                    s1 = ReportType[j];
                else if (s2 == "")
                    s2 = ReportType[j];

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


                //s1 = ReportType[j];
                //if (s1 != "")
                //{
                //    ++count;
                //    foreach (DataRow MyDataRow in dt.Tables[0].Select())
                //    {
                //        MyDataRow["PPage"] = count;
                //        MyDataRow["LText"] = s1;
                //        copyDataTable.ImportRow(MyDataRow);
                //    }
                //    s1 = "";
                //}

            }


            ReportGen = new ReportDocument();

            ReportGen.Load(Server.MapPath("IssueChallanAcc_L.rpt"));

            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();



            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.Subreports[0].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.Subreports[1].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);


            ReportGen.Database.Tables[0].SetDataSource(copyDataTable);
            ReportGen.Database.Tables[1].SetDataSource(dt.Tables[1]);
            ReportGen.Database.Tables[2].SetDataSource(dt.Tables[2]);
            ReportGen.Database.Tables[3].SetDataSource(dt.Tables[3]);

            ReportGen.Subreports[0].Database.Tables[0].SetDataSource(copyDataTable);
            ReportGen.Subreports[0].Database.Tables[1].SetDataSource(dt.Tables[1]);
            ReportGen.Subreports[0].Database.Tables[2].SetDataSource(dt.Tables[2]);
            ReportGen.Subreports[0].Database.Tables[3].SetDataSource(dt.Tables[3]);

            ReportGen.Subreports[1].Database.Tables[0].SetDataSource(copyDataTable);
            ReportGen.Subreports[1].Database.Tables[1].SetDataSource(dt.Tables[1]);
            ReportGen.Subreports[1].Database.Tables[2].SetDataSource(dt.Tables[2]);
            ReportGen.Subreports[1].Database.Tables[3].SetDataSource(dt.Tables[3]);

            ReportGen.SetParameterValue("COPY_NAME", "Gate Copy");
            ReportGen.SetParameterValue("COPY_NAME1", "Gate Copy");

            ReportGen.SetParameterValue("COPY_NAME_1", "Gate Copy", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
            ReportGen.SetParameterValue("SUBTOT_1", "0", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
            ReportGen.SetParameterValue("SubLedger_1", "No", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
            ReportGen.SetParameterValue("Comp_1", "", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
            ReportGen.SetParameterValue("Add1_1", "", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
            ReportGen.SetParameterValue("Add2_1", "", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
            ReportGen.SetParameterValue("Add3_1", "", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
            ReportGen.SetParameterValue("FacType_1", "W", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
            ReportGen.SetParameterValue("aliasprint_1", "n", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
            ReportGen.SetParameterValue("S_ALIAS_1", "n", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
            ReportGen.SetParameterValue("General", "G", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());
            ReportGen.SetParameterValue("Hide_Style_1", "0", CrystalReportSource1.ReportDocument.Subreports[0].Name.ToString());

            ReportGen.SetParameterValue("COPY_NAME_2", "Gate Copy", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
            ReportGen.SetParameterValue("SUBTOT_2", "0", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
            ReportGen.SetParameterValue("SubLedger_2", "No", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
            ReportGen.SetParameterValue("Comp_2", "", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
            ReportGen.SetParameterValue("Add1_2", "", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
            ReportGen.SetParameterValue("Add2_2", "", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
            ReportGen.SetParameterValue("Add3_2", "", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
            ReportGen.SetParameterValue("FacType_2", "W", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
            ReportGen.SetParameterValue("aliasprint_2", "n", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
            ReportGen.SetParameterValue("S_ALIAS_2", "n", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
            ReportGen.SetParameterValue("General_1", "G", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());
            ReportGen.SetParameterValue("Hide_Style_2", "0", CrystalReportSource1.ReportDocument.Subreports[1].Name.ToString());

            ExportReport(ReportGen);

            //ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();
        }
        catch { }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }


    }
    public void BindGRNAccessoryReportNew()
    {
        try
        {
            string LoginName = Session["LoginName"].ToString();

            string CompName = Session["CompanyName"].ToString();
            string GRN_NO = Request.QueryString["GRN_NO"].ToString();
            string Compcode = Request.QueryString["Compcode"].ToString();
            string RepMode = Request.QueryString["RepMode"].ToString();
            string Preview = "1";

            if (Request.QueryString["Preview"] != null)
                Preview = Request.QueryString["Preview"].ToString();

            // RepMode = "1";

            //TempAliasSanjay
            string str = "OL_BindGRN_Report_New '" + GRN_NO + "','" + Compcode + "','A'," + RepMode + "";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            // Start
            DataTable copyDataTable;
            copyDataTable = ds.Tables[0].Copy();
            copyDataTable.Rows.Clear();

            int count = 0;
            string s1 = "";
            int checkAccountCopy = 0;
            string[] ReportType = Request.QueryString["PrintCopy"].ToString().Split(',');
            for (int j = 0; j < ReportType.Length; j++)
            {

                if (ReportType[j].Trim().ToUpper() == "ACCOUNTS COPY")
                {
                    checkAccountCopy = 1;
                }

                s1 = ReportType[j];
                if (s1 != "")
                {
                    ++count;
                    foreach (DataRow MyDataRow in ds.Tables[0].Select())
                    {
                        MyDataRow["PPage"] = count;
                        MyDataRow["LText"] = s1;
                        copyDataTable.ImportRow(MyDataRow);
                    }
                    s1 = "";
                }

            }

            //Stop

            ReportGen = new ReportDocument();
            if (RepMode == "1")
            {
                if (ds.Tables[6].Rows[0][1].ToString().Trim() == "CGST")
                    ReportGen.Load(Server.MapPath("grnslipAcc_CGST_New.rpt"));
                else if (ds.Tables[6].Rows[0][1].ToString().Trim() == "IGST")
                    ReportGen.Load(Server.MapPath("grnslipAcc_IGST_New.rpt"));
            }
            else
            {
                ReportGen.Load(Server.MapPath("grnSlipAcc_GST_L_New.rpt"));
            }


            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            if (RepMode == "1")
            {
                if (ds.Tables[6].Rows[0][1].ToString().Trim() == "IGST")
                    ReportGen.Subreports[0].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

                ReportGen.Database.Tables[0].SetDataSource(copyDataTable);
                ReportGen.Database.Tables[1].SetDataSource(ds.Tables[1]);
                ReportGen.Database.Tables[2].SetDataSource(ds.Tables[2]);
                ReportGen.Database.Tables[3].SetDataSource(ds.Tables[3]);
                ReportGen.Database.Tables[4].SetDataSource(ds.Tables[4]);
                ReportGen.Database.Tables[5].SetDataSource(ds.Tables[5]);

                if (ds.Tables[6].Rows[0][1].ToString().Trim() == "IGST")
                    ReportGen.Subreports[0].Database.Tables[0].SetDataSource(ds.Tables[8]);



                var Location = Request.QueryString["Locaton"].ToString();

                ReportGen.SetParameterValue("COPY_NAME", "Account Copy");
                ReportGen.SetParameterValue("SubLedger", "");
                ReportGen.SetParameterValue("Comp", "");
                ReportGen.SetParameterValue("Add1", "");
                ReportGen.SetParameterValue("Add2", "");
                ReportGen.SetParameterValue("Add3", "");
                ReportGen.SetParameterValue("FacType", "");
                ReportGen.SetParameterValue("ReportPath", Location);
                ReportGen.SetParameterValue("PrintBy", LoginName);
                ReportGen.SetParameterValue("PrintGateEntry", "Y");
                ReportGen.SetParameterValue("Preview", Preview);
            }

            else
            {

                ReportGen.Database.Tables[0].SetDataSource(copyDataTable);
                ReportGen.Subreports["grnslipAcc_CGST_H.rpt"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                ReportGen.Subreports["grnslipAcc_IGST_H.rpt"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

                // ReportGen.Subreports["Test"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);



                ReportGen.Subreports["grnslipAcc_CGST_H.rpt"].Database.Tables[0].SetDataSource(copyDataTable);//GRnSlip
                ReportGen.Subreports["grnslipAcc_CGST_H.rpt"].Database.Tables[1].SetDataSource(ds.Tables[1]); //Grn
                ReportGen.Subreports["grnslipAcc_CGST_H.rpt"].Database.Tables[2].SetDataSource(ds.Tables[2]);//Company
                ReportGen.Subreports["grnslipAcc_CGST_H.rpt"].Database.Tables[3].SetDataSource(ds.Tables[3]); //Party
                ReportGen.Subreports["grnslipAcc_CGST_H.rpt"].Database.Tables[4].SetDataSource(ds.Tables[4]);//Premises 
                ReportGen.Subreports["grnslipAcc_CGST_H.rpt"].Database.Tables[5].SetDataSource(ds.Tables[5]);//Party
                ReportGen.Subreports["grnslipAcc_CGST_H.rpt"].Database.Tables[6].SetDataSource(copyDataTable);//Alias Master

                ReportGen.Subreports["grnslipAcc_IGST_H.rpt"].Database.Tables[0].SetDataSource(copyDataTable);
                ReportGen.Subreports["grnslipAcc_IGST_H.rpt"].Database.Tables[1].SetDataSource(ds.Tables[1]);
                ReportGen.Subreports["grnslipAcc_IGST_H.rpt"].Database.Tables[2].SetDataSource(ds.Tables[2]);
                ReportGen.Subreports["grnslipAcc_IGST_H.rpt"].Database.Tables[3].SetDataSource(ds.Tables[3]);
                ReportGen.Subreports["grnslipAcc_IGST_H.rpt"].Database.Tables[4].SetDataSource(ds.Tables[4]);
                ReportGen.Subreports["grnslipAcc_IGST_H.rpt"].Database.Tables[5].SetDataSource(ds.Tables[5]);
                ReportGen.Subreports["grnslipAcc_IGST_H.rpt"].Database.Tables[6].SetDataSource(ds.Tables[7]);

                //  ReportGen.Subreports["Test"].Database.Tables[0].SetDataSource(copyDataTable);//GRnSlip


                var Location = Request.QueryString["Locaton"].ToString();

                ReportGen.SetParameterValue("COPY_NAME_1", "Account Copy", ReportGen.Subreports["grnslipAcc_CGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("SubLedger_1", "", ReportGen.Subreports["grnslipAcc_CGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("Comp_1", "", ReportGen.Subreports["grnslipAcc_CGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("Add1_1", "", ReportGen.Subreports["grnslipAcc_CGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("Add2_1", "", ReportGen.Subreports["grnslipAcc_CGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("Add3_1", "", ReportGen.Subreports["grnslipAcc_CGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("FacType_1", "", ReportGen.Subreports["grnslipAcc_CGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("ReportPath_1", Location, ReportGen.Subreports["grnslipAcc_CGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("PrintBy_1", LoginName, ReportGen.Subreports["grnslipAcc_CGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("PrintGateEntry_1", "Y", ReportGen.Subreports["grnslipAcc_CGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("Preview", Preview, ReportGen.Subreports["grnslipAcc_CGST_H.rpt"].Name.ToString());



                ReportGen.SetParameterValue("COPY_NAME_2", "Account Copy", ReportGen.Subreports["grnslipAcc_IGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("SubLedger_2", "", ReportGen.Subreports["grnslipAcc_IGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("Comp_2", "", ReportGen.Subreports["grnslipAcc_IGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("Add1_2", "", ReportGen.Subreports["grnslipAcc_IGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("Add2_2", "", ReportGen.Subreports["grnslipAcc_IGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("Add3_2", "", ReportGen.Subreports["grnslipAcc_IGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("FacType_2", "", ReportGen.Subreports["grnslipAcc_IGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("ReportPath_2", Location, ReportGen.Subreports["grnslipAcc_IGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("PrintBy_2", LoginName, ReportGen.Subreports["grnslipAcc_IGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("PrintGateEntry_2", "Y", ReportGen.Subreports["grnslipAcc_IGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("Preview", Preview, ReportGen.Subreports["grnslipAcc_IGST_H.rpt"].Name.ToString());
            }


            if (checkAccountCopy == 1 && Request.QueryString["PreviewType"].ToString() == "0")
            {
                str = "update  GRN_acc set AccountCopy='Y'  where po_no in(select item from dbo.split('" + GRN_NO + "',','))  and Compcode='" + Compcode + "'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            }

            ExportReport(ReportGen);

            // ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();


        }
        catch (Exception e)
        {//P1812-25-E-0534
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','GRNAcc')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }
    public void BindGRNFabricReportNew()
    {
        try
        {


            string LoginName = Session["LoginName"].ToString();
            string CompName = Session["CompanyName"].ToString();
            string GRN_NO = Request.QueryString["GRN_NO"].ToString();
            string Compcode = Request.QueryString["Compcode"].ToString();
            string RepMode = Request.QueryString["RepMode"].ToString();
            string Preview = "1";

            if (Request.QueryString["Preview"] != null)
                Preview = Request.QueryString["Preview"].ToString();

            //TempAliasSanjay
            string str = "OL_BindGRN_Report_New '" + GRN_NO + "','" + Compcode + "','F'," + RepMode + "";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            // Start
            DataTable copyDataTable;
            copyDataTable = ds.Tables[0].Copy();
            copyDataTable.Rows.Clear();

            int count = 0;
            string s1 = "";
            int checkAccountCopy = 0;

            string[] ReportType = Request.QueryString["PrintCopy"].ToString().Split(',');
            for (int j = 0; j < ReportType.Length; j++)
            {
                if (ReportType[j].Trim().ToUpper() == "ACCOUNTS COPY")
                {
                    checkAccountCopy = 1;
                }

                s1 = ReportType[j];
                if (s1 != "")
                {
                    ++count;
                    foreach (DataRow MyDataRow in ds.Tables[0].Select())
                    {
                        MyDataRow["PPage"] = count;
                        MyDataRow["LText"] = s1;
                        copyDataTable.ImportRow(MyDataRow);
                    }
                    s1 = "";
                }

            }


            //Stop

            ReportGen = new ReportDocument();
            if (RepMode == "1")
            {
                if (ds.Tables[7].Rows[0][1].ToString().Trim() == "CGST")
                    ReportGen.Load(Server.MapPath("grnslipfab_CGST_New.rpt"));
                else if (ds.Tables[7].Rows[0][1].ToString().Trim() == "IGST")
                    ReportGen.Load(Server.MapPath("grnslipfab_IGST_New.rpt"));
            }
            else
            {
                ReportGen.Load(Server.MapPath("grnSlipFab_GST_L_New.rpt"));
            }


            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            if (RepMode == "1")
            {
                if (ds.Tables[7].Rows[0][1].ToString().Trim() == "IGST")
                {
                    ReportGen.Subreports[0].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                    ReportGen.Subreports[1].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                }
                else
                {
                    ReportGen.Subreports[0].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                }

                ReportGen.Database.Tables[0].SetDataSource(copyDataTable);
                ReportGen.Database.Tables[1].SetDataSource(ds.Tables[1]);
                ReportGen.Database.Tables[2].SetDataSource(ds.Tables[2]);
                ReportGen.Database.Tables[3].SetDataSource(ds.Tables[3]);
                ReportGen.Database.Tables[4].SetDataSource(ds.Tables[4]);
                ReportGen.Database.Tables[5].SetDataSource(ds.Tables[5]);
                if (ds.Tables[7].Rows[0][1].ToString().Trim() == "IGST")
                {
                    ReportGen.Subreports[1].Database.Tables[0].SetDataSource(ds.Tables[6]);
                    ReportGen.Subreports[0].Database.Tables[0].SetDataSource(ds.Tables[9]);
                }
                else
                    ReportGen.Subreports[0].Database.Tables[0].SetDataSource(ds.Tables[6]);

                //  if (ds.Tables[7].Rows[0][1].ToString().Trim() == "IGST")
                //ReportGen.Subreports[0].Database.Tables[0].SetDataSource(ds.Tables[7]);


                var Location = Request.QueryString["Locaton"].ToString();
                ReportGen.SetParameterValue("COPY_NAME", "Account Copy");
                ReportGen.SetParameterValue("SubLedger", "");
                ReportGen.SetParameterValue("Comp", "");
                ReportGen.SetParameterValue("Add1", "");
                ReportGen.SetParameterValue("Add2", "");
                ReportGen.SetParameterValue("Add3", "");
                ReportGen.SetParameterValue("GreyB108", "");
                ReportGen.SetParameterValue("FacType", "");
                ReportGen.SetParameterValue("ReportPath", Location);
                ReportGen.SetParameterValue("PrintBy", LoginName);
                ReportGen.SetParameterValue("PrintGateEntry", "Y");
                ReportGen.SetParameterValue("Preview", Preview);
            }

            else
            {

                ReportGen.Database.Tables[0].SetDataSource(copyDataTable);
                ReportGen.Subreports["grnslipfab_CGST_H.rpt"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                ReportGen.Subreports["grnslipfab_IGST_H.rpt"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

                // ReportGen.Subreports["Test"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

                ReportGen.Subreports["grnslipfab_CGST_H.rpt"].Database.Tables[0].SetDataSource(copyDataTable);//GRnSlip
                ReportGen.Subreports["grnslipfab_CGST_H.rpt"].Database.Tables[1].SetDataSource(ds.Tables[1]); //Grn
                ReportGen.Subreports["grnslipfab_CGST_H.rpt"].Database.Tables[2].SetDataSource(ds.Tables[2]);//Company
                ReportGen.Subreports["grnslipfab_CGST_H.rpt"].Database.Tables[3].SetDataSource(ds.Tables[3]); //Party
                ReportGen.Subreports["grnslipfab_CGST_H.rpt"].Database.Tables[4].SetDataSource(ds.Tables[4]);//Premises 
                ReportGen.Subreports["grnslipfab_CGST_H.rpt"].Database.Tables[5].SetDataSource(ds.Tables[5]);//Party
                ReportGen.Subreports["grnslipfab_CGST_H.rpt"].Database.Tables[6].SetDataSource(ds.Tables[8]);//Alias Master

                ReportGen.Subreports["grnslipfab_IGST_H.rpt"].Database.Tables[0].SetDataSource(copyDataTable);
                ReportGen.Subreports["grnslipfab_IGST_H.rpt"].Database.Tables[1].SetDataSource(ds.Tables[1]);
                ReportGen.Subreports["grnslipfab_IGST_H.rpt"].Database.Tables[2].SetDataSource(ds.Tables[2]);
                ReportGen.Subreports["grnslipfab_IGST_H.rpt"].Database.Tables[3].SetDataSource(ds.Tables[3]);
                ReportGen.Subreports["grnslipfab_IGST_H.rpt"].Database.Tables[4].SetDataSource(ds.Tables[4]);
                ReportGen.Subreports["grnslipfab_IGST_H.rpt"].Database.Tables[5].SetDataSource(ds.Tables[5]);
                ReportGen.Subreports["grnslipfab_IGST_H.rpt"].Database.Tables[6].SetDataSource(ds.Tables[8]);

                //  ReportGen.Subreports["Test"].Database.Tables[0].SetDataSource(copyDataTable);//GRnSlip


                var Location = Request.QueryString["Locaton"].ToString();

                ReportGen.SetParameterValue("COPY_NAME_2", "Account Copy", ReportGen.Subreports["grnslipfab_CGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("SubLedger_2", "", ReportGen.Subreports["grnslipfab_CGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("Comp_2", "", ReportGen.Subreports["grnslipfab_CGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("Add1_2", "", ReportGen.Subreports["grnslipfab_CGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("Add2_2", "", ReportGen.Subreports["grnslipfab_CGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("Add3_2", "", ReportGen.Subreports["grnslipfab_CGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("GreyB108_2", "", ReportGen.Subreports["grnslipfab_CGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("FacType_2", "", ReportGen.Subreports["grnslipfab_CGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("ReportPath_2", Location, ReportGen.Subreports["grnslipfab_CGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("PrintBy_2", LoginName, ReportGen.Subreports["grnslipfab_CGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("PrintGateEntry_2", "Y", ReportGen.Subreports["grnslipfab_CGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("Preview", Preview, ReportGen.Subreports["grnslipfab_CGST_H.rpt"].Name.ToString());


                ReportGen.SetParameterValue("COPY_NAME_1", "Account Copy", ReportGen.Subreports["grnslipfab_IGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("SubLedger_1", "", ReportGen.Subreports["grnslipfab_IGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("Comp_1", "", ReportGen.Subreports["grnslipfab_IGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("Add1_1", "", ReportGen.Subreports["grnslipfab_IGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("Add2_1", "", ReportGen.Subreports["grnslipfab_IGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("Add3_1", "", ReportGen.Subreports["grnslipfab_IGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("GreyB108_1", "", ReportGen.Subreports["grnslipfab_IGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("FacType_1", "", ReportGen.Subreports["grnslipfab_IGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("ReportPath_1", Location, ReportGen.Subreports["grnslipfab_IGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("PrintBy_1", LoginName, ReportGen.Subreports["grnslipfab_IGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("PrintGateEntry_1", "Y", ReportGen.Subreports["grnslipfab_IGST_H.rpt"].Name.ToString());
                ReportGen.SetParameterValue("Preview", Preview, ReportGen.Subreports["grnslipfab_IGST_H.rpt"].Name.ToString());


            }

            if (checkAccountCopy == 1 && Request.QueryString["Preview"].ToString() == "0")
            {
                str = "update Grn_Fab set AccountCopy='Y'  where GRN_NO in(select item from dbo.split('" + GRN_NO + "',','))  and Compcode='" + Compcode + "'";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            }
            ExportReport(ReportGen);
            // ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();


        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','GRNAcc')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }
    public void BindStyle_FabAcc_Report()
    {
        try
        {
            string LoginName = Session["LoginName"].ToString();
            string CompName = Session["CompanyName"].ToString();

            string KeyNo = Request.QueryString["KeyNo"].ToString();
            string StyleNo = Request.QueryString["StyleNo"].ToString();

            string Preview = "1";

            if (Request.QueryString["Preview"] != null)
                Preview = Request.QueryString["Preview"].ToString();

            string str = "Sp_Style_FabAcc_Report '" + KeyNo + "','" + StyleNo + "'";
            //  DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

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

            ReportGen = new ReportDocument();
            ReportGen.Load(Server.MapPath("gbosummary.rpt"));

            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            ReportGen.Database.Tables[0].SetDataSource(ds.Tables[0]);
            ReportGen.Database.Tables[1].SetDataSource(ds.Tables[1]);
            ReportGen.Database.Tables[2].SetDataSource(ds.Tables[2]);
            ReportGen.Database.Tables[3].SetDataSource(ds.Tables[3]);
            ReportGen.Database.Tables[4].SetDataSource(ds.Tables[4]);
            ReportGen.Database.Tables[5].SetDataSource(ds.Tables[5]);
            ReportGen.Database.Tables[6].SetDataSource(ds.Tables[6]);
            ReportGen.Database.Tables[7].SetDataSource(ds.Tables[7]);
            ReportGen.Database.Tables[8].SetDataSource(ds.Tables[8]);
            ReportGen.Database.Tables[9].SetDataSource(ds.Tables[9]);
            ReportGen.Database.Tables[10].SetDataSource(ds.Tables[10]);
            ReportGen.Database.Tables[11].SetDataSource(ds.Tables[11]);
            ReportGen.Database.Tables[12].SetDataSource(ds.Tables[12]);

            if (ds.Tables[13].Rows.Count > 0)
            {
                ReportGen.SetParameterValue("tqty", ds.Tables[13].Rows[0]["First_Quantity"]);
                ReportGen.SetParameterValue("company", ds.Tables[13].Rows[0]["Company"]);
                ReportGen.SetParameterValue("Key_no", KeyNo);
                ReportGen.SetParameterValue("PrintBy", "");
                ReportGen.SetParameterValue("Location", "");
                ReportGen.SetParameterValue("CL", "");
                ReportGen.SetParameterValue("qtys", "");
                ReportGen.SetParameterValue("dldate", ds.Tables[13].Rows[0]["FIRST_DELIVERY_DATE"]);
                ReportGen.SetParameterValue("Qtys1", ds.Tables[13].Rows[0][0]);
                ReportGen.SetParameterValue("DlDate1", LoginName);
                ReportGen.SetParameterValue("OrderRecDate", "Y");
                ReportGen.SetParameterValue("PCDDate", Preview);
            }

            string Export = "0";
            if (Request.QueryString["Export"] != null)
                Export = Request.QueryString["Export"].ToString();

            if (Export == "1")
            {
                ReportGen.ExportToHttpResponse(ExportFormatType.Excel, System.Web.HttpContext.Current.Response, false, "CrReport");
            }
            else
            {
                ExportReport(ReportGen);
                //ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

                //System.IO.Stream oStream = null;
                //byte[] byteArray = null;
                //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                //byteArray = new byte[oStream.Length];
                //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                //Response.ClearContent();
                //Response.ClearHeaders();
                //Response.ContentType = "application/pdf";
                //Response.BinaryWrite(byteArray);
                //Response.Flush();
                //Response.Close();
                //ReportGen.Close();
                //ReportGen.Dispose();
            }

        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','GRNAcc')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }

    }
    public void Bind_ACCESSORY_STATUS_Report()
    {
        try
        {
            string LoginName = Session["LoginName"].ToString();
            string CompName = Session["CompanyName"].ToString();

            string KeyNo = Request.QueryString["KeyNo"].ToString();
            string StyleNo = Request.QueryString["StyleNo"].ToString();
            string compcode = Request.QueryString["compcode"].ToString();
            string RecordType = Request.QueryString["RecordType"].ToString();

            string Preview = "1";

            if (Request.QueryString["Preview"] != null)
                Preview = Request.QueryString["Preview"].ToString();

            string str = "Sp_AccessoryStatus '" + compcode + "','" + KeyNo + "','" + StyleNo + "'";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            ReportGen = new ReportDocument();
            ReportGen.Load(Server.MapPath("Accessory_status.rpt"));

            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            ReportGen.Database.Tables[0].SetDataSource(ds.Tables[0]);
            ReportGen.Database.Tables[1].SetDataSource(ds.Tables[1]);
            ReportGen.Database.Tables[2].SetDataSource(ds.Tables[2]);
            ReportGen.Database.Tables[3].SetDataSource(ds.Tables[3]);
            ReportGen.Database.Tables[4].SetDataSource(ds.Tables[4]);


            ReportGen.SetParameterValue("ReportPath", "");
            ReportGen.SetParameterValue("PrintBy", LoginName);
            ReportGen.SetParameterValue("Closing", RecordType);
            ReportGen.SetParameterValue("Compname", ds.Tables[5].Rows[0]["Company"].ToString());
            ReportGen.SetParameterValue("Address", ds.Tables[5].Rows[0]["ADDRESS1"].ToString());

            string Export = "0";
            if (Request.QueryString["Export"] != null)
                Export = Request.QueryString["Export"].ToString();

            if (Export == "1")
            {
                ReportGen.ExportToHttpResponse(ExportFormatType.Excel, System.Web.HttpContext.Current.Response, false, "CrReport");
            }
            else
            {
                ExportReport(ReportGen);

            }

        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','GRNAcc')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }

    }
    public void Bind_SampleChallan_CheckList_Report()
    {
        try
        {
            string LoginName = Session["LoginName"].ToString();
            string CompName = Session["CompanyName"].ToString();

            string compcode = Request.QueryString["compcode"].ToString();
            string FDate = Request.QueryString["FDate"].ToString();
            string TDate = Request.QueryString["TDate"].ToString();
            string party = Request.QueryString["party"].ToString();
            string Buyer = Request.QueryString["Buyer"].ToString();

            string KeyNo = Request.QueryString["KeyNo"].ToString();
            string StyleNo = Request.QueryString["StyleNo"].ToString();

            string ChallanType = Request.QueryString["ChallanType"].ToString();

            string Inhouse = Request.QueryString["Inhouse"].ToString();

            string str = "sp_SampleChallanCheckList '" + compcode + "','" + FDate + "','" + TDate + "','" + party + "','" + Buyer + "','" + StyleNo
                + "','" + KeyNo + "','" + ChallanType + "','" + Inhouse + "'";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            ReportGen = new ReportDocument();
            ReportGen.Load(Server.MapPath("samplechallan_summ.rpt"));

            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            ReportGen.Database.Tables[0].SetDataSource(ds.Tables[0]);
            ReportGen.Database.Tables[1].SetDataSource(ds.Tables[1]);

            if (ds.Tables[2].Rows.Count > 0)
            {
                ReportGen.SetParameterValue("tod1", FDate);
                ReportGen.SetParameterValue("tod2", TDate);
                ReportGen.SetParameterValue("Location", "");
                ReportGen.SetParameterValue("PrintBy", "");
                ReportGen.SetParameterValue("Company", ds.Tables[2].Rows[0][0].ToString());
                ReportGen.SetParameterValue("Premises", ds.Tables[2].Rows[0][1].ToString());
                ReportGen.SetParameterValue("RptType", "Sample Challan");
                ReportGen.SetParameterValue("RptGroup", "");
                if (ChallanType == "1")
                    ReportGen.SetParameterValue("Status", "All");
                if (ChallanType == "2")
                    ReportGen.SetParameterValue("Status", "Returnable");
                if (ChallanType == "3")
                    ReportGen.SetParameterValue("Status", "Non Returnable");
            }
            ExportReport(ReportGen);

            //ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();

        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','GRNAcc')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }

    }
    public void Bind_Testing_Request_Chico_Report()
    {
        try
        {
            string LoginName = Session["LoginName"].ToString();
            string CompName = Session["CompanyName"].ToString();

            string Request_No = Request.QueryString["Request_No"].ToString();
            string ReportType = Request.QueryString["ReportType"].ToString();

            string str = "Sp_Report_TestingRequest '" + Request_No + "','Chico'";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            ReportGen = new ReportDocument();
            if (ReportType == "Class_Chico")
                ReportGen.Load(Server.MapPath("RptTesting_Chico.rpt"));

            if (ReportType == "Class_JILL")
                ReportGen.Load(Server.MapPath("rptTesting_JJill.rpt"));

            if (ReportType == "Class_JCREW")
                ReportGen.Load(Server.MapPath("rptTesting_JCrew.rpt"));

            if (ReportType == "Class_A_and_F")
                ReportGen.Load(Server.MapPath("rptTesting_A_and_F.rpt"));

            if (ReportType == "Class_Belk_Trim")
                ReportGen.Load(Server.MapPath("rptTesting_Belk_Trim.rpt"));

            if (ReportType == "Class_Belk_Apparel")
                ReportGen.Load(Server.MapPath("rptTesting_Belk_Apparel.rpt"));

            if (ReportType == "Class_Nordstrom")
                ReportGen.Load(Server.MapPath("rptTesting_Nordstrom.rpt"));

            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.Database.Tables[0].SetDataSource(ds.Tables[0]);
            // ReportGen.Database.Tables[1].SetDataSource(ds.Tables[1]);

            if (ReportType != "Class_A_and_F")
                ReportGen.SetParameterValue("StyleNo", ds.Tables[1].Rows[0][0].ToString());

            ExportReport(ReportGen);

            //ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();

        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','GRNAcc')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }

    }
    public void BindFabricIssueChallan()
    {
        try
        {
            DataSet dt = new DataSet();
            string str = " Sp_Ol_FabricChallanReport '" + Request.QueryString["ChallanNo"].ToString() + "','F'";
            str += " ,'" + Request.QueryString["Compcode"].ToString() + "','" + Request.QueryString["IssueType"].ToString() + "'";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


            DataTable copyDataTable;
            copyDataTable = dt.Tables[0].Copy();
            copyDataTable.Rows.Clear();

            int count = 0;
            string s1 = "";
            string s2 = "";
            int Preview = 1;
            int checkAccountCopy = 0;

            if (Request.QueryString["PreviewType"] != null)
                Preview = int.Parse(Request.QueryString["PreviewType"].ToString());

            string[] ReportType = Request.QueryString["PrintCopy"].ToString().Split(',');

            for (int j = 0; j < ReportType.Length; j++)
            {

                if (ReportType[j].Trim().ToUpper() == "ACCOUNTS COPY")
                {
                    checkAccountCopy = 1;
                }

                s1 = ReportType[j];
                if (s1 != "")
                {
                    ++count;
                    foreach (DataRow MyDataRow in dt.Tables[0].Select())
                    {
                        MyDataRow["PPage"] = count;
                        MyDataRow["LText"] = s1;
                        copyDataTable.ImportRow(MyDataRow);
                    }
                    s1 = "";
                }

            }



            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();
            ReportGen = new ReportDocument();

            ReportGen.Load(Server.MapPath("issuechallanfab_gst_l_New.rpt"));

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.Subreports["IssueChallanFabF_CGST_H.rpt"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.Subreports["IssueChallanFabF_IGST_H.rpt"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);


            ReportGen.Database.Tables[0].SetDataSource(copyDataTable);

            ReportGen.Subreports["IssueChallanFabF_CGST_H.rpt"].Database.Tables[0].SetDataSource(copyDataTable);//Issue challan
            ReportGen.Subreports["IssueChallanFabF_CGST_H.rpt"].Database.Tables[1].SetDataSource(dt.Tables[1]); //Bale
            ReportGen.Subreports["IssueChallanFabF_CGST_H.rpt"].Database.Tables[2].SetDataSource(dt.Tables[2]);//Company
            ReportGen.Subreports["IssueChallanFabF_CGST_H.rpt"].Database.Tables[3].SetDataSource(dt.Tables[3]); //Party
            ReportGen.Subreports["IssueChallanFabF_CGST_H.rpt"].Database.Tables[4].SetDataSource(dt.Tables[4]); //Premises
            ReportGen.Subreports["IssueChallanFabF_CGST_H.rpt"].Database.Tables[5].SetDataSource(dt.Tables[5]); //Vendor


            ReportGen.Subreports["IssueChallanFabF_IGST_H.rpt"].Database.Tables[0].SetDataSource(copyDataTable);
            ReportGen.Subreports["IssueChallanFabF_IGST_H.rpt"].Database.Tables[1].SetDataSource(dt.Tables[1]);
            ReportGen.Subreports["IssueChallanFabF_IGST_H.rpt"].Database.Tables[2].SetDataSource(dt.Tables[2]);
            ReportGen.Subreports["IssueChallanFabF_IGST_H.rpt"].Database.Tables[3].SetDataSource(dt.Tables[3]);
            ReportGen.Subreports["IssueChallanFabF_IGST_H.rpt"].Database.Tables[4].SetDataSource(dt.Tables[4]); //Premises
            ReportGen.Subreports["IssueChallanFabF_IGST_H.rpt"].Database.Tables[5].SetDataSource(dt.Tables[5]); //Vendor



            ReportGen.SetParameterValue("COPY_NAME_1", "", ReportGen.Subreports["IssueChallanFabF_CGST_H.rpt"].Name.ToString());

            ReportGen.SetParameterValue("SubLedger_1", "No", ReportGen.Subreports["IssueChallanFabF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("Comp_1", "", ReportGen.Subreports["IssueChallanFabF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("Add1_1", "", ReportGen.Subreports["IssueChallanFabF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("Add2_1", "", ReportGen.Subreports["IssueChallanFabF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("Add3_1", "", ReportGen.Subreports["IssueChallanFabF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("FacType_1", "W", ReportGen.Subreports["IssueChallanFabF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("PrintBy_1", "", ReportGen.Subreports["IssueChallanFabF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("ReportPath_1", "", ReportGen.Subreports["IssueChallanFabF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("aliasprint_1", "n", ReportGen.Subreports["IssueChallanFabF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("S_ALIAS_1", "G", ReportGen.Subreports["IssueChallanFabF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("General_1", "0", ReportGen.Subreports["IssueChallanFabF_CGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("Preview", Preview, ReportGen.Subreports["IssueChallanFabF_CGST_H.rpt"].Name.ToString());

            ReportGen.SetParameterValue("COPY_NAME_2", "", ReportGen.Subreports["IssueChallanFabF_IGST_H.rpt"].Name.ToString());

            ReportGen.SetParameterValue("SubLedger_2", "No", ReportGen.Subreports["IssueChallanFabF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("Comp_2", "", ReportGen.Subreports["IssueChallanFabF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("Add1_2", "", ReportGen.Subreports["IssueChallanFabF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("Add2_2", "", ReportGen.Subreports["IssueChallanFabF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("Add3_2", "", ReportGen.Subreports["IssueChallanFabF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("FacType_2", "W", ReportGen.Subreports["IssueChallanFabF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("PrintBy_2", "", ReportGen.Subreports["IssueChallanFabF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("ReportPath_2", "", ReportGen.Subreports["IssueChallanFabF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("aliasprint_2", "n", ReportGen.Subreports["IssueChallanFabF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("S_ALIAS_2", "G", ReportGen.Subreports["IssueChallanFabF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("General_2", "0", ReportGen.Subreports["IssueChallanFabF_IGST_H.rpt"].Name.ToString());
            ReportGen.SetParameterValue("Preview", Preview, ReportGen.Subreports["IssueChallanFabF_IGST_H.rpt"].Name.ToString());

            ExportReport(ReportGen);

            // ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();
        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','BindAccReport')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }

    }
    public void BindFabricIssueChallanFULL()
    {
        try
        {
            DataSet dt = new DataSet();
            //string str = " Sp_Ol_FabricChallanReport '" + Request.QueryString["ChallanNo"].ToString() + "','F','" + Request.QueryString["Compcode"].ToString() + "'";

            string str = " Sp_Ol_FabricChallanReport '" + Request.QueryString["ChallanNo"].ToString() + "','F'";
            str += " ,'" + Request.QueryString["Compcode"].ToString() + "','" + Request.QueryString["IssueType"].ToString() + "'";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            string RepType = "";

            RepType = dt.Tables[0].Rows[0]["Rept_Name"].ToString();

            DataTable copyDataTable;
            copyDataTable = dt.Tables[0].Copy();
            copyDataTable.Rows.Clear();

            int count = 0;
            string s1 = "";
            string s2 = "";
            int Preview = 1;
            int checkAccountCopy = 0;

            if (Request.QueryString["PreviewType"] != null)
                Preview = int.Parse(Request.QueryString["PreviewType"].ToString());

            string[] ReportType = Request.QueryString["PrintCopy"].ToString().Split(',');

            for (int j = 0; j < ReportType.Length; j++)
            {

                if (ReportType[j].Trim().ToUpper() == "ACCOUNTS COPY")
                {
                    checkAccountCopy = 1;
                }

                s1 = ReportType[j];
                if (s1 != "")
                {
                    ++count;
                    foreach (DataRow MyDataRow in dt.Tables[0].Select())
                    {
                        MyDataRow["PPage"] = count;
                        MyDataRow["LText"] = s1;
                        copyDataTable.ImportRow(MyDataRow);
                    }
                    s1 = "";
                }

            }



            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();
            ReportGen = new ReportDocument();

            if (RepType != "CGST")
            {
                ReportGen.Load(Server.MapPath("issuechallanfabf_igst_New.rpt"));
            }
            else
            {
                ReportGen.Load(Server.MapPath("IssueChallanFabF_CGST.rpt"));
            }
            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            ReportGen.Subreports["Lot_Detail"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);


            ReportGen.Database.Tables[0].SetDataSource(copyDataTable);//Issue challan
            ReportGen.Database.Tables[1].SetDataSource(dt.Tables[1]); //Bale
            ReportGen.Database.Tables[2].SetDataSource(dt.Tables[2]);//Company
            ReportGen.Database.Tables[3].SetDataSource(dt.Tables[3]); //Party
            ReportGen.Database.Tables[4].SetDataSource(dt.Tables[4]); //Premises
            ReportGen.Database.Tables[5].SetDataSource(dt.Tables[5]); //Vendor


            ReportGen.Subreports["Lot_Detail"].Database.Tables[0].SetDataSource(dt.Tables[6]); //Lot

            ReportGen.SetParameterValue("COPY_NAME", "");
            ReportGen.SetParameterValue("SubLedger", "No");
            ReportGen.SetParameterValue("Comp", "");
            ReportGen.SetParameterValue("Add1", "");
            ReportGen.SetParameterValue("Add2", "");
            ReportGen.SetParameterValue("Add3", "");
            ReportGen.SetParameterValue("FacType", "W");
            ReportGen.SetParameterValue("PrintBy", "");
            ReportGen.SetParameterValue("ReportPath", "");
            ReportGen.SetParameterValue("aliasprint", "n");
            ReportGen.SetParameterValue("S_ALIAS", "G");
            ReportGen.SetParameterValue("General", "0");

            ReportGen.SetParameterValue("Preview", Preview);

            ExportReport(ReportGen);

            //ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();
        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','BindAccReport')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }

    }
    public void BindLabTestingReport()
    {
        try
        {
            DataTable dt = new DataTable();

            string str = "  Select * from View_LabTesting Where  Compcode='" + Request.QueryString["Compcode"].ToString() + "' ";
            str += " and RequestNo ='" + Request.QueryString["RequestNo"].ToString() + "'";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();
            ReportGen = new ReportDocument();

            ReportGen.Load(Server.MapPath("LabTestReport.rpt"));
            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.Database.Tables[0].SetDataSource(dt);
            //ReportGen.SetParameterValue("RefNo", Request.QueryString["RequestNo"].ToString());
            //ReportGen.SetParameterValue("Compcode", Request.QueryString["Compcode"].ToString());
            ExportReport(ReportGen);


        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','LabTestingReport')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }

    }
    public void BindDailyProductionReport()
    {
        try
        {
            var Floor = "";
            if (Request.QueryString["Floor"] != null)
            {
                Floor = Request.QueryString["Floor"].ToString();
            }
            string Loginname = Session["LoginName"].ToString();
            DataSet ds = new DataSet();//Sp_DailyProductionReport Sp_DailyProductionReport_FR_Style
            string str = " Sp_DailyProductionReport_New  '" + Request.QueryString["Premises"].ToString() + "','" + Request.QueryString["Date"].ToString()
                + "' ,'" + Request.QueryString["RDateType"].ToString() + "','" + Floor + "'";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            ReportGen = new ReportDocument();

            if (Request.QueryString["RDateType"].ToString() == "2")
            {

                if (Request.QueryString["Premises"].ToString() == "GINOIDA001")
                    ReportGen.Load(Server.MapPath("DailyProdReport1_9_Color.rpt"));
                else
                {
                    if (int.Parse(ds.Tables[1].Rows[0][0].ToString()) <= 8)
                        ReportGen.Load(Server.MapPath("DailyProdReport_Color.rpt"));
                    else if (int.Parse(ds.Tables[1].Rows[0][0].ToString()) > 8 && int.Parse(ds.Tables[1].Rows[0][0].ToString()) <= 14)
                        ReportGen.Load(Server.MapPath("DailyProdReport14_Color.rpt"));
                    else
                        ReportGen.Load(Server.MapPath("DailyProdReport20_Color.rpt"));
                    //ReportGen.Load(Server.MapPath("DailyProdReport24.rpt"));
                }
            }
            else
            {
                if (Request.QueryString["Premises"].ToString() == "GINOIDA001")
                    ReportGen.Load(Server.MapPath("DailyProdReport1_9.rpt"));
                else
                {
                    if (int.Parse(ds.Tables[1].Rows[0][0].ToString()) <= 8)
                        ReportGen.Load(Server.MapPath("DailyProdReport.rpt"));
                    else if (int.Parse(ds.Tables[1].Rows[0][0].ToString()) > 8 && int.Parse(ds.Tables[1].Rows[0][0].ToString()) <= 14)
                        ReportGen.Load(Server.MapPath("DailyProdReport14.rpt"));
                    else
                        ReportGen.Load(Server.MapPath("DailyProdReport20.rpt"));
                    //ReportGen.Load(Server.MapPath("DailyProdReport24.rpt"));
                }
            }

            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.Database.Tables[0].SetDataSource(ds.Tables[0]);
            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.SetParameterValue("Compcode", ds.Tables[1].Rows[0][2].ToString() + " " + Floor);
            ReportGen.SetParameterValue("ReportDate", Request.QueryString["Date"].ToString());
            ReportGen.SetParameterValue("PrintBy", Loginname);
            ReportGen.SetParameterValue("MonthProduction", ds.Tables[1].Rows[0][1].ToString());

            //ReportGen.SetParameterValue("RefNo", Request.QueryString["RequestNo"].ToString());
            //ReportGen.SetParameterValue("Compcode", Request.QueryString["Compcode"].ToString());
            ExportReport(ReportGen);


        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','DailyProductionReport')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }

    public void BindDailyIncentiveReport()
    {
        try
        {

            DataSet ds = new DataSet();
            string str = "Sp_Report_Incentive '" + Request.QueryString["FromDate"].ToString() + "','" + Request.QueryString["Todate"].ToString()
                + "','" + Request.QueryString["Premises"].ToString() + "','" + Request.QueryString["RDateType"].ToString() + "'";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            ReportGen = new ReportDocument();


            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.Load(Server.MapPath("DailyIncentiveReport.rpt"));
            ReportGen.Database.Tables[0].SetDataSource(ds.Tables[0]);
            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            var Excel = "0";
            if (Request.QueryString["Excel"] != null)
                Excel = Request.QueryString["Excel"].ToString();

            if (Excel == "0")
                ExportReport(ReportGen);
            else
                ExportReportExcel(ReportGen);

        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','DailyIncentiveReport')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }

    public void BindConsumptionSheetReport()
    {
        try
        {
            var key_number = "";
            if (Request.QueryString["key_number"] != null)
                key_number = Request.QueryString["key_number"].ToString();

            var StyleID = "";
            if (Request.QueryString["StyleID"] != null)
                StyleID = Request.QueryString["StyleID"].ToString();

            var FabricID = "";
            if (Request.QueryString["FabricID"] != null)
                FabricID = Request.QueryString["FabricID"].ToString();

            var PrintID = "";
            if (Request.QueryString["PrintID"] != null)
                PrintID = Request.QueryString["PrintID"].ToString();

            var ColourID = "";
            if (Request.QueryString["ColourID"] != null)
                ColourID = Request.QueryString["ColourID"].ToString();

            var QualityID = "";
            if (Request.QueryString["QualityID"] != null)
                QualityID = Request.QueryString["QualityID"].ToString();

            var Process = "";
            if (Request.QueryString["Process"] != null)
                Process = Request.QueryString["Process"].ToString();

            string Loginname = Session["LoginName"].ToString();
            DataSet ds = new DataSet();//Sp_DailyProductionReport Sp_DailyProductionReport_FR_Style
            string str = " Sp_Cutting_Details_ConsumptionSheet '" + key_number + "','','" + FabricID + "','" + PrintID + "','" + ColourID + "','" + QualityID + "','" + Process + "','Y','','" + StyleID + "',1";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            ReportGen = new ReportDocument();

            ReportGen.Load(Server.MapPath("CryConsumptionSheet.rpt"));

            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.Database.Tables[0].SetDataSource(ds.Tables[0]);
            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ExportReport(ReportGen);

        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','DailyProductionReport')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }

    public void BindDailyShortShipSummaryReport()
    {
        try
        {
            string Loginname = Session["LoginName"].ToString();
            DataSet ds = new DataSet();

            string FDate = Request.QueryString["FDate"].ToString(), TDate = Request.QueryString["TDate"].ToString();
            string Summary = Request.QueryString["Summary"].ToString();
            string str = "SP_DailyFRShipData '" + Request.QueryString["FDate"].ToString() + "','" + Request.QueryString["TDate"].ToString() + "','"
                + Request.QueryString["Compcode"].ToString() + "','" + Request.QueryString["Buyer"].ToString() + "','" + Request.QueryString["Style"].ToString() + "','"
                + Request.QueryString["KeyNo"].ToString() + "'," + Request.QueryString["ShortShipped"].ToString() + "," + Request.QueryString["ShortShippedQty"].ToString()
                + "," + Summary + "," + Request.QueryString["ChkShortShippedRemark"].ToString() + "";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            ReportGen = new ReportDocument();

            if (Summary == "1")
                ReportGen.Load(Server.MapPath("ShortShipSummary.rpt"));
            else
                ReportGen.Load(Server.MapPath("ShortShipDetail.rpt"));

            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.Database.Tables[0].SetDataSource(ds.Tables[0]);
            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.SetParameterValue("Fromdate", (FDate == TDate ? (" on " + FDate) : (FDate + " - " + TDate)));

            //ReportGen.SetParameterValue("RefNo", Request.QueryString["RequestNo"].ToString());
            //ReportGen.SetParameterValue("Compcode", Request.QueryString["Compcode"].ToString());
            ExportReport(ReportGen);


        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','DailyProductionReport')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }
    public void BindBOReportMulti()
    {
        // ExportReport(Get_BOReport("Premises"));
        // ExportReport(Get_BOReport("Buyer"));
        List<byte[]> files = new List<byte[]>();

        var FromDate = Request.QueryString["Fromdate"].ToString();
        var ToDate = Request.QueryString["ToDate"].ToString();
        var Status = Request.QueryString["Status"].ToString();
        var DelDateType = Request.QueryString["DelDateType"].ToString();

        var FactoryReportType = "0";
        if (Request.QueryString["FactoryReportType"] != null)
            FactoryReportType = Request.QueryString["FactoryReportType"].ToString();

        ReportDocument ReportGen;
        ReportDocument ReportGen1;
        ReportDocument ReportGen2;

        if (FactoryReportType == "0")
        {
            ReportGen = Get_BOReport("Premises", "0", "01-Mar-2020", "31-Mar-2021", "");
            ReportGen1 = Get_BOReport("Buyer", "0", "01-Mar-2020", "31-Mar-2021", "");
            ReportGen2 = Get_BOReport("Buyer", "1", "01-Mar-2020", "31-May-2020", "");

            System.IO.Stream oStream = null;
            byte[] byteArray = null;
            oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            byteArray = new byte[oStream.Length];
            oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            files.Add(byteArray);

            System.IO.Stream oStream1 = null;
            byte[] byteArray1 = null;
            oStream1 = ReportGen1.ExportToStream(ExportFormatType.PortableDocFormat);
            byteArray1 = new byte[oStream1.Length];
            oStream1.Read(byteArray1, 0, Convert.ToInt32(oStream1.Length - 1));
            files.Add(byteArray1);

            System.IO.Stream oStream2 = null;
            byte[] byteArray2 = null;
            oStream2 = ReportGen2.ExportToStream(ExportFormatType.PortableDocFormat);
            byteArray2 = new byte[oStream2.Length];
            oStream2.Read(byteArray2, 0, Convert.ToInt32(oStream2.Length - 1));
            files.Add(byteArray2);


            //file.SaveAs(fname); 
        }
        else
        {
            ReportGen = Get_BOReport("Premises", "0", "01-Mar-2020", "31-Mar-2021", "");
            System.IO.Stream oStream = null;
            byte[] byteArray = null;
            oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            byteArray = new byte[oStream.Length];
            oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            files.Add(byteArray);
            ReportGen.Dispose();

            var Premises = "";
            //-------VIETNAM-1
            Premises = "VIETNAM-1";
            var str = " Select * from STYLE_SIZE_DELIVERY where PREMISES  in (Select item from dbo.Split('" + Premises + "',',')) ";
            str += "  and ((STATUS1 = 'Hold' and  " + Status + " = 10) OR (STATUS1 = 'Cancelled' and  " + Status + " = 9) )  ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0 && DelDateType == "2")
            {
                ReportGen = Get_BOReport("Buyer", "0", "01-Mar-2020", "31-Mar-2021", Premises);
                oStream = null;
                byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                files.Add(byteArray);
                ReportGen.Dispose();

                ReportGen = Get_BOReport("Buyer", "1", "01-Mar-2020", "31-Mar-2021", Premises);
                oStream = null;
                byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                files.Add(byteArray);
                ReportGen.Dispose();
            }

            //-------UNIT-193,UNIT-192
            Premises = "UNIT-193,UNIT-192";
            str = " Select * from STYLE_SIZE_DELIVERY where PREMISES  in (Select item from dbo.Split('" + Premises + "',',')) ";
            str += "  and ((STATUS1 = 'Hold' and  " + Status + " = 10) OR (STATUS1 = 'Cancelled' and  " + Status + " = 9) )  ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0 || Status == "2")
            {
                ReportGen = Get_BOReport("Buyer", "0", "01-Mar-2020", "31-Mar-2021", Premises);
                oStream = null;
                byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                files.Add(byteArray);
                ReportGen.Dispose();
                ReportGen = Get_BOReport("Buyer", "1", "01-Mar-2020", "31-Mar-2021", Premises);
                oStream = null;
                byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                files.Add(byteArray);
                ReportGen.Dispose();
            }

            //------- UNIT-239
            Premises = "UNIT-239";
            str = " Select * from STYLE_SIZE_DELIVERY where PREMISES  in (Select item from dbo.Split('" + Premises + "',',')) ";
            str += "  and ((STATUS1 = 'Hold' and  " + Status + " = 10) OR (STATUS1 = 'Cancelled' and  " + Status + " = 9) )  ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0 || Status == "2")
            {
                ReportGen = Get_BOReport("Buyer", "0", "01-Mar-2020", "31-Mar-2021", Premises);
                oStream = null;
                byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                files.Add(byteArray);
                ReportGen.Dispose();
                ReportGen = Get_BOReport("Buyer", "1", "01-Mar-2020", "31-Mar-2021", Premises);
                oStream = null;
                byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                files.Add(byteArray);
                ReportGen.Dispose();
            }

            //------- MANESAR 2/5
            Premises = "MANESAR 2/5";
            str = " Select * from STYLE_SIZE_DELIVERY where PREMISES  in (Select item from dbo.Split('" + Premises + "',',')) ";
            str += "  and ((STATUS1 = 'Hold' and  " + Status + " = 10) OR (STATUS1 = 'Cancelled' and  " + Status + " = 9) )  ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0 || Status == "2")
            {
                ReportGen = Get_BOReport("Buyer", "0", "01-Mar-2020", "31-Mar-2021", Premises);
                oStream = null;
                byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                files.Add(byteArray);
                ReportGen.Dispose();

                ReportGen = Get_BOReport("Buyer", "1", "01-Mar-2020", "31-Mar-2021", Premises);
                oStream = null;
                byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                files.Add(byteArray);
                ReportGen.Dispose();
            }
            //------- UNIT-236
            Premises = "UNIT-236";
            str = " Select * from STYLE_SIZE_DELIVERY where PREMISES  in (Select item from dbo.Split('" + Premises + "',',')) ";
            str += "  and ((STATUS1 = 'Hold' and  " + Status + " = 10) OR (STATUS1 = 'Cancelled' and  " + Status + " = 9) )  ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0 || Status == "2")
            {
                ReportGen = Get_BOReport("Buyer", "0", "01-Mar-2020", "31-Mar-2021", Premises);
                oStream = null;
                byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                files.Add(byteArray);
                ReportGen.Dispose();

                ReportGen = Get_BOReport("Buyer", "1", "01-Mar-2020", "31-Mar-2021", Premises);
                oStream = null;
                byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                files.Add(byteArray);
                ReportGen.Dispose();

            }
            //------- UNIT-225
            Premises = "UNIT-225";
            str = " Select * from STYLE_SIZE_DELIVERY where PREMISES  in (Select item from dbo.Split('" + Premises + "',',')) ";
            str += "  and ((STATUS1 = 'Hold' and  " + Status + " = 10) OR (STATUS1 = 'Cancelled' and  " + Status + " = 9) )  ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0 || Status == "2")
            {
                ReportGen = Get_BOReport("Buyer", "0", "01-Mar-2020", "31-Mar-2021", Premises);
                oStream = null;
                byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                files.Add(byteArray);
                ReportGen.Dispose();

                ReportGen = Get_BOReport("Buyer", "1", "01-Mar-2020", "31-Mar-2021", Premises);
                oStream = null;
                byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                files.Add(byteArray);
                ReportGen.Dispose();
            }

            //------- RC-411
            Premises = "RC-411";
            str = " Select * from STYLE_SIZE_DELIVERY where PREMISES  in (Select item from dbo.Split('" + Premises + "',',')) ";
            str += "  and ((STATUS1 = 'Hold' and  " + Status + " = 10) OR (STATUS1 = 'Cancelled' and  " + Status + " = 9) )  ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0 || Status == "2")
            {
                ReportGen = Get_BOReport("Buyer", "0", "01-Mar-2020", "31-Mar-2021", Premises);
                oStream = null;
                byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                files.Add(byteArray);
                ReportGen.Dispose();

                ReportGen = Get_BOReport("Buyer", "1", "01-Mar-2020", "31-Mar-2021", Premises);
                oStream = null;
                byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                files.Add(byteArray);
                ReportGen.Dispose();
            }

            //------- UNIT-389
            Premises = "UNIT-389";
            str = " Select * from STYLE_SIZE_DELIVERY where PREMISES  in (Select item from dbo.Split('" + Premises + "',',')) ";
            str += "  and ((STATUS1 = 'Hold' and  " + Status + " = 10) OR (STATUS1 = 'Cancelled' and  " + Status + " = 9) )  ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0 || Status == "2")
            {
                ReportGen = Get_BOReport("Buyer", "0", "01-Mar-2020", "31-Mar-2021", Premises);
                oStream = null;
                byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                files.Add(byteArray);
                ReportGen.Dispose();

                ReportGen = Get_BOReport("Buyer", "1", "01-Mar-2020", "31-Mar-2021", Premises);
                oStream = null;
                byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                files.Add(byteArray);
                ReportGen.Dispose();
            }
            //------- MANESAR 30/6
            Premises = "MANESAR 30/6";
            str = " Select * from STYLE_SIZE_DELIVERY where PREMISES  in (Select item from dbo.Split('" + Premises + "',',')) ";
            str += "  and ((STATUS1 = 'Hold' and  " + Status + " = 10) OR (STATUS1 = 'Cancelled' and  " + Status + " = 9) )  ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0 || Status == "2")
            {
                ReportGen = Get_BOReport("Buyer", "0", "01-Mar-2020", "31-Mar-2021", Premises);
                oStream = null;
                byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                files.Add(byteArray);
                ReportGen.Dispose();

                ReportGen = Get_BOReport("Buyer", "1", "01-Mar-2020", "31-Mar-2021", Premises);
                oStream = null;
                byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                files.Add(byteArray);
                ReportGen.Dispose();
            }

            //------- RC-17/22
            Premises = "RC-17/22";
            str = " Select * from STYLE_SIZE_DELIVERY where PREMISES  in (Select item from dbo.Split('" + Premises + "',',')) ";
            str += "  and ((STATUS1 = 'Hold' and  " + Status + " = 10) OR (STATUS1 = 'Cancelled' and  " + Status + " = 9) )  ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0 || Status == "2")
            {
                ReportGen = Get_BOReport("Buyer", "0", "01-Mar-2020", "31-Mar-2021", Premises);
                oStream = null;
                byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                files.Add(byteArray);
                ReportGen.Dispose();

                ReportGen = Get_BOReport("Buyer", "1", "01-Mar-2020", "31-Mar-2021", Premises);
                oStream = null;
                byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                files.Add(byteArray);
                ReportGen.Dispose();
            }
            //------- H.F. DIV-198
            Premises = "H.F. DIV-198";
            str = " Select * from STYLE_SIZE_DELIVERY where PREMISES  in (Select item from dbo.Split('" + Premises + "',',')) ";
            str += "  and ((STATUS1 = 'Hold' and  " + Status + " = 10) OR (STATUS1 = 'Cancelled' and  " + Status + " = 9) )  ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0 || Status == "2")
            {
                ReportGen = Get_BOReport("Buyer", "0", "01-Mar-2020", "31-Mar-2021", Premises);
                oStream = null;
                byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                files.Add(byteArray);
                ReportGen.Dispose();

                ReportGen = Get_BOReport("Buyer", "1", "01-Mar-2020", "31-Mar-2021", Premises);
                oStream = null;
                byteArray = null;
                oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                files.Add(byteArray);
                ReportGen.Dispose();
            }
        }

        var URL = "";
        if (Status == "2")
            URL = Server.MapPath("~/ExportOrder/Report/BuyerOrder_Report/") + "Unshipped.pdf";

        if (Status == "9")
            URL = Server.MapPath("~/ExportOrder/Report/BuyerOrder_Report/") + "Cancelled.pdf";

        if (Status == "10")
            URL = Server.MapPath("~/ExportOrder/Report/BuyerOrder_Report/") + "Hold.pdf";

        if (File.Exists(URL)) //check if exit
        {
            File.Delete(URL); // if exit then delete this file
        }
        File.WriteAllBytes(URL, MergeReports(files, "Order Status").ToArray());

        Response.ClearContent();
        Response.ClearHeaders();
        Response.ContentType = "application/pdf";
        Response.BinaryWrite(MergeReports(files, "Order Status").ToArray());
        Response.Flush();
        ReportGen.Close();
        ReportGen.Dispose();

    }
    private MemoryStream MergeReports(List<byte[]> files, string pdfName)
    {

        if (files.Count > 1)
        {
            PdfReader pdfFile;
            Document doc;
            PdfWriter pCopy;
            MemoryStream msOutput = new MemoryStream();

            pdfFile = new PdfReader(files[0]);

            doc = new Document();
            pCopy = new PdfSmartCopy(doc, msOutput);
            doc.AddTitle(pdfName);
            doc.Open();

            for (int k = 0; k < files.Count; k++)
            {
                pdfFile = new PdfReader(files[k]);
                for (int i = 1; i <= pdfFile.NumberOfPages; i++)
                {
                    ((PdfSmartCopy)pCopy).AddPage(pCopy.GetImportedPage(pdfFile, i));
                }
                pCopy.FreeReader(pdfFile);
            }


            pdfFile.Close();
            pCopy.Close();
            doc.Close();


            return msOutput;
        }
        else if (files.Count == 1)
        {

            return new MemoryStream(files[0]);
        }

        return null;
    }
    public ReportDocument Get_BOReport(string P_ReportGroup, string P_ReportType, string FromDate, string ToDate, string P_CompCode)
    {
        try
        {
            string LoginName = Session["LoginName"].ToString();
            string CompName = Session["CompanyName"].ToString();

            // string Status = "Un Shipped";// Session["CompanyName"].ToString();

            var ReportType = Request.QueryString["ReportType"].ToString();
            if (P_ReportType != "")
                ReportType = P_ReportType;
            var ReportGroup = Request.QueryString["ReportGroup"].ToString();
            if (P_ReportGroup != "")
                ReportGroup = P_ReportGroup;
            var CompCode = Request.QueryString["Premises"].ToString();
            if (P_CompCode != "")
                CompCode = P_CompCode;

            var BuyerIds = Request.QueryString["BuyerIds"].ToString();

            var RepStatus = Request.QueryString["Status"].ToString();
            var Segment = "Accessories,Home Furnishing,Knitted,Woven";//Request.QueryString["SegmentText"].ToString();
            var Brand = "0";//Request.QueryString["Brand"].ToString();
            var Division = "0";// Request.QueryString["Division"].ToString();
            var SampleMerchant = "0";// Request.QueryString["SMerchandiser"].ToString();
            var ProdMerchant = "0";// Request.QueryString["ProdMerchandiser"].ToString();
            var GroupDate = "1";// Request.QueryString["GroupDate"].ToString();
            var QC_Qty = Request.QueryString["QC_Qty"].ToString();
            var DataGroupBy = Request.QueryString["DataGroupBy"].ToString();
            var WithData = Request.QueryString["WithData"].ToString();
            string Status = "Un Shipped,Partial,Projected";

            string DetailReportType = "0"; // Style Wise Report
            // DetailReportType = "1"; // PO Wise Report
            //DetailReportType = "2"; // Print +Colour Wise



            string WithCompCode = "", WithBuyerIds = "";
            if (ReportType == "2")
            {
                DataTable dtFilter = new DataTable();
                string strFilter = "Select (Select ',' + Filter_Code from  Buyer_Filter where Filter_Type ='PREMISES' for xml path('')) Premises ";
                strFilter += " ,(Select  Filter_Code + ',' from  Buyer_Filter where Filter_Type ='BUYER' for xml path('')) BUYER ";
                dtFilter = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strFilter).Tables[0];
                if (dtFilter.Rows.Count > 0)
                {
                    WithCompCode = dtFilter.Rows[0]["Premises"].ToString();
                    WithBuyerIds = dtFilter.Rows[0]["BUYER"].ToString();
                }
            }

            DetailReportType = Request.QueryString["ReportTypeSelecor"].ToString();
            var DelDateType = 0;

            DelDateType = int.Parse(Request.QueryString["DelDateType"].ToString());
            var Season = Request.QueryString["Season"].ToString();


            if (RepStatus == "0")
            {
                Status = "Un Shipped";
            }
            else if (RepStatus == "1")
            {
                Status = "Shipped";
            }
            else if (RepStatus == "2")
            {
                Status = "Un Shipped,Projected";
            }
            else if (RepStatus == "7")
            {
                Status = "Projected";
            }

            string str = "", ReportGroup2 = "0";

            if (ReportGroup == "Premises C")
            {
                ReportGroup = "Premises";
                ReportGroup2 = "1";
            }

            if (ReportGroup == "Buyer C")
            {
                ReportGroup = "Buyer";
                ReportGroup2 = "1";
            }

            if (ReportGroup == "Buyer (Style Count)  C")
            {
                ReportGroup = "Buyer";
                ReportGroup2 = "2";
            }
            if (ReportGroup == "Buyer (Style Count)")
            {
                ReportGroup = "Buyer";
                ReportGroup2 = "3";
            }

            // ReportType = "1";
            if (DelDateType == 1)
            {
                str = "[OL_BuyerOrder_Report] '" + GroupDate + "','1','" + ReportGroup + "','" + FromDate + "','" + ToDate + "','" + RepStatus + "'";
                str += ",'" + Segment + "','" + CompCode + "','" + BuyerIds + "','" + Brand + "','" + Division + "','" + SampleMerchant + "','" + ProdMerchant + "'";
                str += " ,'" + WithData + "' ,'" + QC_Qty + "','" + DelDateType + "','" + Season + "','" + WithCompCode + "','" + WithBuyerIds + "'";
            }
            else
            {
                str = "[OL_BuyerOrder_ReportExcountry] '" + GroupDate + "','1','" + ReportGroup + "','" + FromDate + "','" + ToDate + "','" + RepStatus + "'";
                str += ",'" + Segment + "','" + CompCode + "','" + BuyerIds + "','" + Brand + "','" + Division + "','" + SampleMerchant + "','" + ProdMerchant + "'";
                str += " ,'" + WithData + "' ,'" + QC_Qty + "','" + DelDateType + "','" + Season + "','" + WithCompCode + "','" + WithBuyerIds + "'," + ReportType + "";
            }

            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen = new ReportDocument();

            if (ReportType == "0")
            {
                if (RepStatus == "1")
                {
                    ReportGen.Load(Server.MapPath("summBuyer_V_Q.rpt"));
                }
                else
                {
                    if (ReportGroup.Trim().ToUpper() == "BUYERBRAND")
                    {
                        if (WithData == "0")
                        {
                            if (DelDateType == 1)
                            {
                                ReportGen.Load(Server.MapPath("SummaryBrand.rpt"));// Ex-Factory
                            }
                            else
                                ReportGen.Load(Server.MapPath("SummaryBrand.rpt"));// Ex-Country
                        }
                        if (WithData == "1")
                        {
                            ReportGen.Load(Server.MapPath("summBrand_V_Q.rpt"));
                        }
                    }
                    if (ReportGroup.Trim().ToUpper() == "BUYER")
                    {
                        if (ReportGroup2 == "2")
                        {
                            if (DelDateType == 1)
                                ReportGen.Load(Server.MapPath("exSummaryBuyer_Status_sc.rpt"));
                            else
                                ReportGen.Load(Server.MapPath("SummaryBuyer_Status_sc.rpt"));
                        }
                        else if (ReportGroup2 == "3")
                        {
                            if (DelDateType == 1)
                                ReportGen.Load(Server.MapPath("exSummaryBuyer_sc.rpt"));
                            else
                                ReportGen.Load(Server.MapPath("SummaryBuyer_sc.rpt"));
                        }
                        else if (ReportGroup2 == "1")
                        {
                            if (DelDateType == 1)
                                ReportGen.Load(Server.MapPath("exSummaryBuyer_Status.rpt"));
                            else
                                ReportGen.Load(Server.MapPath("SummaryBuyer_Status.rpt"));
                        }
                        else
                        {
                            if (WithData == "0")
                            {
                                if (DelDateType == 1)
                                {
                                    ReportGen.Load(Server.MapPath("exSummaryBuyer.rpt"));// Ex-Factory
                                }
                                else
                                    ReportGen.Load(Server.MapPath("SummaryBuyer.rpt"));// Ex-Country
                            }
                            if (WithData == "1")
                            {
                                ReportGen.Load(Server.MapPath("summBuyer_V_Q.rpt"));
                            }
                        }
                    }
                    else if (ReportGroup.Trim().ToUpper() == "PREMISES")
                    {
                        if (ReportGroup2 == "1")
                        {
                            if (DelDateType == 1)
                                ReportGen.Load(Server.MapPath("ExsummaryfactoryWCP.rpt"));
                            else
                                ReportGen.Load(Server.MapPath("summaryfactoryWCP.rpt"));
                        }
                        else
                        {
                            if (DelDateType == 1)
                                ReportGen.Load(Server.MapPath("ExSummaryfactory.rpt"));
                            else
                                ReportGen.Load(Server.MapPath("Summaryfactory.rpt"));
                        }
                    }

                    //else if (ReportGroup.Trim().ToUpper() == "PREMISES")
                    //{
                    //    if (DelDateType == 1)
                    //        ReportGen.Load(Server.MapPath("ExSummaryfactory.rpt"));
                    //    else
                    //        ReportGen.Load(Server.MapPath("Summaryfactory.rpt"));
                    //}
                    //else if ((ReportGroup.Trim().ToUpper() == "BUYER" || ReportGroup.Trim().ToUpper() == "BUYERBRAND") && RepStatus == "2")
                    //{
                    //    if (DelDateType == 1)
                    //        ReportGen.Load(Server.MapPath("ExsummaryfactoryWCP.rpt"));
                    //    else
                    //        ReportGen.Load(Server.MapPath("summaryfactoryWCP.rpt"));
                    //}

                }
            }
            else if (ReportType == "1")
            {
                if (RepStatus == "2" || RepStatus == "9" || RepStatus == "10")
                {
                    if (DetailReportType == "1") // orderInfo_225  PO wISE rEPORT // orderInfo2 Print Colour Wise 
                    {
                        ReportGen.Load(Server.MapPath("orderInfo_225.rpt")); // Un shipped  Style WIse Report
                    }
                    else if (DetailReportType == "2")
                    {
                        ReportGen.Load(Server.MapPath("orderInfo2.rpt")); // Print Colour Wise 
                    }
                    else if (DetailReportType == "0")
                    {
                        ReportGen.Load(Server.MapPath("orderInfo.rpt")); // Currency Wise 
                        // ReportGen.Load(Server.MapPath("orderInfo_Curr.rpt")); // Currency Wise 
                    }
                }
                else
                {
                    ReportGen.Load(Server.MapPath("shipped_buyerorder_Lpo.rpt"));
                }
            }
            else if (ReportType == "2")
            {
                ReportGen.Load(Server.MapPath("summaryOrderBook.rpt"));// Alwayas second Report  Opend in all cases  
            }

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.Database.Tables[0].SetDataSource(ds.Tables[0]);

            //ReportGen.Load(Server.MapPath("ExSummaryfactoryWCP.rpt"));
            string Premises = "", Company = "", BuyerName = "";
            if (ds.Tables[0].Rows.Count > 0)
            {
                // Premises = ds.Tables[0].Rows[0]["Premises"].ToString();
                Premises = ds.Tables[0].Rows[0]["Company"].ToString() + " " + ds.Tables[0].Rows[0]["Premises"].ToString();
                Company = ds.Tables[0].Rows[0]["Company"].ToString() + " " + ds.Tables[0].Rows[0]["Premises"].ToString();
                BuyerName = ds.Tables[0].Rows[0]["Name"].ToString();
            }

            string ShipStatus = string.Empty;
            if (Status != "" && Status != "Un Shipped,Projected")//"Unshipped Orders (Including Projected)")
            {
                if (Status == "Shipped (Full)")
                    ShipStatus = "";
                else if (Status == "Shipped")
                    ShipStatus = "Partial";
                else if (Status == "Un Shipped")
                    ShipStatus = "Un Shipped";
                else if (Status == "Partial")
                    ShipStatus = "Partial";
                else if (Status == "QC Passed")
                    ShipStatus = "QC Passed";
                else
                    ShipStatus = "";
            }
            else if (Status != "" && Status == "Un Shipped,Projected")//"Unshipped Orders (Including Projected)")
                ShipStatus = "Un Shipped";
            else
                ShipStatus = "";

            string ShipStatus1 = string.Empty;
            if (Status == "Shipped")
                ShipStatus1 = "Shipped";
            else if (Status == "Short Shipped")
                ShipStatus1 = "Un Shipped";
            else
                ShipStatus1 = "";

            if (Status == "Un Shipped")
                Status = "Unshipped Orders";
            else if (Status == "Shipped (Full)")
                Status = "Shipped Orders";
            else if (Status == "Shipped")
                Status = "Shipped Orders";
            else if (Status == "Partial")
                Status = "Partial Orders";
            else if (Status == "Cancelled" || RepStatus == "9")
                Status = "Cancelled Orders";
            else if (Status == "Projected")
                Status = "Projected Orders";
            else if (Status == "Un Shipped,Projected")
                Status = "Unshipped Orders (Including Projected)";
            else if (Status == "Short Shipped")
                Status = "Short Shipped Orders";
            else if (Status == "QC Passed")
                Status = "QC Passed Orders";
            else if (RepStatus == "10")
                Status = "Hold Orders";
            else
                Status = "All Orders";



            string Daterange = FromDate + " To " + ToDate;
            if (ReportType == "0")
            {
                if (ReportGroup.Trim().ToUpper() == "BUYERBRAND")
                {
                    if (WithData == "0")
                    {
                        ReportGen.SetParameterValue("dateRange", Daterange);
                        ReportGen.SetParameterValue("avgRate", 0);
                        ReportGen.SetParameterValue("Status1", Status);
                        ReportGen.SetParameterValue("Company", Company);
                        ReportGen.SetParameterValue("Premises", Premises);
                        ReportGen.SetParameterValue("ShipStatus", ShipStatus);
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("BasedOn", "Ex-Factory Date");
                        else
                            ReportGen.SetParameterValue("BasedOn", "Ex-Country Date");
                        ReportGen.SetParameterValue("RptStyle", "Summary Brand Wise");
                        ReportGen.SetParameterValue("PrintBy", LoginName);
                        ReportGen.SetParameterValue("Location", "");
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("RptCriteria", "Report Criteria:-Ex Factory Date");
                        else
                            ReportGen.SetParameterValue("RptCriteria", "Report Criteria:-Ex Country Date");

                        ReportGen.SetParameterValue("ShipStatus1", ShipStatus1);
                    }
                    else
                    {
                        ReportGen.SetParameterValue("typeOrd", Status);
                        ReportGen.SetParameterValue("dateRange", Daterange);
                        ReportGen.SetParameterValue("Status1", Status);
                        ReportGen.SetParameterValue("ordLbl", 0);
                        ReportGen.SetParameterValue("avgRate", 0);
                        ReportGen.SetParameterValue("Company", Company);
                        ReportGen.SetParameterValue("Premises", Premises);
                        ReportGen.SetParameterValue("us_dollar", 0);
                        ReportGen.SetParameterValue("ShipStatus", ShipStatus);
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("BasedOn", "Ex-Factory Date");
                        else
                            ReportGen.SetParameterValue("BasedOn", "Ex-Country Date");
                        ReportGen.SetParameterValue("RptStyle", "Summary Buyer Wise");
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("RptCriteria", "Buyer, Status, Ex-Factory Date");
                        else
                            ReportGen.SetParameterValue("RptCriteria", "Buyer, Status, Ex-Country Date");
                        ReportGen.SetParameterValue("Location", "");
                        ReportGen.SetParameterValue("PrintBy", LoginName);
                        ReportGen.SetParameterValue("ShipStatus1", ShipStatus1);

                    }

                }
                else if (ReportGroup.Trim().ToUpper() == "BUYER")// && RepStatus != "2"
                {
                    if (ReportGroup2 == "1" || ReportGroup2 == "2" || ReportGroup2 == "3")
                    {
                        ReportGen.SetParameterValue("dateRange", Daterange);
                        ReportGen.SetParameterValue("Status1", Status);

                        ReportGen.SetParameterValue("Filtering", "");
                        ReportGen.SetParameterValue("PREMISES", Premises);
                        ReportGen.SetParameterValue("Company", Company);
                        ReportGen.SetParameterValue("Buyer", BuyerName);

                        ReportGen.SetParameterValue("ShipStatus", ShipStatus);
                        ReportGen.SetParameterValue("PrintBy", LoginName);
                        ReportGen.SetParameterValue("Location", "");
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("RptCriteria", "Report Criteria:-Ex Factory Date");
                        else
                            ReportGen.SetParameterValue("RptCriteria", "Report Criteria:-Ex Country Date");

                        ReportGen.SetParameterValue("ShipStatus1", ShipStatus1);

                    }
                    else
                    {
                        if (WithData == "0")
                        {
                            ReportGen.SetParameterValue("Status1", Status);
                            ReportGen.SetParameterValue("ShipStatus", ShipStatus);
                            ReportGen.SetParameterValue("PrintBy", LoginName);
                            ReportGen.SetParameterValue("Location", "");
                            if (DelDateType == 1)
                                ReportGen.SetParameterValue("RptCriteria", "Report Criteria:-Ex Factory Date");
                            else
                                ReportGen.SetParameterValue("RptCriteria", "Report Criteria:-Ex Country Date");

                            ReportGen.SetParameterValue("ShipStatus1", ShipStatus1);
                            if (RepStatus != "1")
                                ReportGen.SetParameterValue("ItemGroup", "N");
                        }
                        else
                        {
                            ReportGen.SetParameterValue("typeOrd", Status);
                            ReportGen.SetParameterValue("dateRange", Daterange);
                            ReportGen.SetParameterValue("Status1", Status);
                            ReportGen.SetParameterValue("ordLbl", 0);
                            ReportGen.SetParameterValue("avgRate", 0);
                            ReportGen.SetParameterValue("Company", Company);
                            ReportGen.SetParameterValue("Premises", Premises);
                            ReportGen.SetParameterValue("us_dollar", 0);
                            ReportGen.SetParameterValue("ShipStatus", ShipStatus);
                            if (DelDateType == 1)
                                ReportGen.SetParameterValue("BasedOn", "Ex-Factory Date");
                            else
                                ReportGen.SetParameterValue("BasedOn", "Ex-Country Date");

                            ReportGen.SetParameterValue("RptStyle", "Summary Buyer Wise");
                            if (DelDateType == 1)
                                ReportGen.SetParameterValue("RptCriteria", "Buyer, Status, Ex-Factory Date");
                            else
                                ReportGen.SetParameterValue("RptCriteria", "Buyer, Status, Ex-Country Date");
                            ReportGen.SetParameterValue("Location", "");
                            ReportGen.SetParameterValue("PrintBy", LoginName);
                            ReportGen.SetParameterValue("ShipStatus1", ShipStatus1);
                        }

                    }

                }
                else if (ReportGroup.Trim().ToUpper() == "PREMISES" || ((ReportGroup.Trim().ToUpper() == "BUYER" || ReportGroup.Trim().ToUpper() == "BUYERBRAND")))// && RepStatus == "2"
                {
                    ReportGen.SetParameterValue("dateRange", Daterange);
                    ReportGen.SetParameterValue("Status1", Status);
                    ReportGen.SetParameterValue("avgRate", 0);
                    ReportGen.SetParameterValue("Company", Company);
                    ReportGen.SetParameterValue("Premises", "");
                    ReportGen.SetParameterValue("Filtering", "");
                    ReportGen.SetParameterValue("buyer", BuyerName);

                    ReportGen.SetParameterValue("ShipStatus", ShipStatus);
                    ReportGen.SetParameterValue("PrintBy", LoginName);
                    ReportGen.SetParameterValue("Location", "");
                    if (DelDateType == 1)
                        ReportGen.SetParameterValue("RptCriteria", "Report Criteria:-Ex Factory Date");
                    else
                        ReportGen.SetParameterValue("RptCriteria", "Report Criteria:-Ex Country Date");
                    ReportGen.SetParameterValue("ShipStatus1", ShipStatus1);
                }
            }
            else if (ReportType == "1")
            {
                if (RepStatus == "2" || RepStatus == "10" || RepStatus == "9") // Unshipped Style Wise 
                {
                    ReportGen.SetParameterValue("PREMISES", Premises);
                    ReportGen.SetParameterValue("dateRange", Daterange);
                    ReportGen.SetParameterValue("ShipStatus", ShipStatus);
                    if (DetailReportType == "0")
                    {
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("BasedOn", "Ex-Factory Date");
                        else
                            ReportGen.SetParameterValue("BasedOn", "Ex-Country Date");
                        ReportGen.SetParameterValue("RptStyle", "Detail For Merchandiser");
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("RptCriteria", "Buyer,Status,Ex-Factory Date");
                        else
                            ReportGen.SetParameterValue("RptCriteria", "Buyer,Status,Ex-Country Date");

                    }
                    else if (DetailReportType == "1")
                    {
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("BasedOn", "Ex-Factory Date");
                        else
                            ReportGen.SetParameterValue("BasedOn", "Ex-Country Date");
                        ReportGen.SetParameterValue("RptStyle", "Detail For Merchandiser");
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("RptCriteria", "Buyer,Status,Ex-Factory Date");
                        else
                            ReportGen.SetParameterValue("RptCriteria", "Buyer,Status,Ex-Country Date");
                    }

                    else if (DetailReportType == "2")
                    {
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("BasedOn", "Ex-Factory Date");
                        else
                            ReportGen.SetParameterValue("BasedOn", "Ex-Country Date");
                        ReportGen.SetParameterValue("RptStyle", "Detail For Merchandiser");
                        if (DelDateType == 1)
                            ReportGen.SetParameterValue("RptCriteria", "Buyer,Status,Ex-Factory Date");
                        else
                            ReportGen.SetParameterValue("RptCriteria", "Buyer,Status,Ex-Country Date");
                    }
                    ReportGen.SetParameterValue("PrintBy", LoginName);
                    ReportGen.SetParameterValue("Location", "");
                    ReportGen.SetParameterValue("ShipStatus1", ShipStatus1);
                    if (QC_Qty == "1")
                        QC_Qty = "Y";
                    ReportGen.SetParameterValue("QC", QC_Qty);
                }
                else
                {

                    ReportGen.SetParameterValue("dateRange", Daterange);
                    ReportGen.SetParameterValue("Status1", ShipStatus1);
                    ReportGen.SetParameterValue("gtype", "1");
                    ReportGen.SetParameterValue("Company", Company);
                    ReportGen.SetParameterValue("PREMISES", Premises);
                    ReportGen.SetParameterValue("BasedOn", "Shipped Date");
                    ReportGen.SetParameterValue("RptStyle", "Shipped PO Number Wise");
                    ReportGen.SetParameterValue("RptCriteria", "Buyer,Shipped Date");
                    ReportGen.SetParameterValue("PrintBy", LoginName);
                    ReportGen.SetParameterValue("Location", "");
                }
            }
            else if (ReportType == "2")
            {

                string LastMonth = "";
                ReportGen.SetParameterValue("dateRange", Daterange);
                ReportGen.SetParameterValue("Status1", ShipStatus1);
                ReportGen.SetParameterValue("ShipStatus", ShipStatus);
                ReportGen.SetParameterValue("BasedOn", "Shipped Date");
                ReportGen.SetParameterValue("RptStyle", "Shipped PO Number Wise");
                ReportGen.SetParameterValue("RptCriteria", "Buyer,Shipped Date");
                ReportGen.SetParameterValue("PrintBy", LoginName);
                ReportGen.SetParameterValue("Location", "");
                ReportGen.SetParameterValue("ShipStatus1", ShipStatus1);

                // if (ds.Tables[0].Rows.Count > 0)
                {

                    DataTable DtExpr1 = ds.Tables[0].DefaultView.ToTable(true, "Expr1", "Expr3", "Expr2");
                    DataView objDV = new DataView(DtExpr1);
                    objDV.Sort = "Expr3,Expr2 ASC";

                    LastMonth = DateTime.Now.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd");

                    for (int M = 0; M < objDV.Table.Rows.Count; M++)
                    {
                        int RowCount = (M + 1);
                        //LastMonth = (Convert.ToInt16(objDV.ToTable().Rows[M]["Expr2"].ToString()) + 1).ToString() + "-" + objDV.ToTable().Rows[M]["Expr1"].ToString();
                        if (RowCount <= 6)
                            LastMonth = Convert.ToDateTime(("01-" + objDV.ToTable().Rows[M]["Expr1"].ToString()).Replace(" ", "")).AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd");
                        //if (RowCount == 6)
                        //{
                        //    LastMonth = Convert.ToDateTime(("01-" + LastMonth).Replace(" ", "")).AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd");
                        //}

                        if (RowCount < 10 && RowCount != 7)
                        {
                            ReportGen.SetParameterValue("M0" + RowCount, objDV.ToTable().Rows[M]["Expr1"].ToString());
                        }
                        else if (RowCount == 7)
                        {
                            ReportGen.SetParameterValue("M0" + RowCount, "> Remaining");
                        }
                        else
                        {
                            ReportGen.SetParameterValue("M" + RowCount, objDV.ToTable().Rows[M]["Expr1"].ToString());
                        }
                    }

                    for (int M = objDV.Table.Rows.Count; M < 12; M++)
                    {
                        int RowCount = (M + 1);
                        if (RowCount < 10 && RowCount != 7)
                        {
                            ReportGen.SetParameterValue("M0" + RowCount, "");
                        }
                        else if (RowCount == 7)
                        {
                            ReportGen.SetParameterValue("M0" + RowCount, "> Remaining");
                        }
                        else
                        {
                            ReportGen.SetParameterValue("M" + RowCount, "");
                        }
                    }
                }

                ReportGen.SetParameterValue("Company", Company);
                ReportGen.SetParameterValue("PREMISES", Premises);
                ReportGen.SetParameterValue("Filtering", "");
                ReportGen.SetParameterValue("Buyer", BuyerName);
                ReportGen.SetParameterValue("EndDate", LastMonth);

                if (ReportType == "1")
                    ReportGen.SetParameterValue("DateFilter", "BYDD");
                else if (ReportType == "2")
                    ReportGen.SetParameterValue("DateFilter", "EXFD");
                else
                    ReportGen.SetParameterValue("DateFilter", "SHPD");

                ReportGen.SetParameterValue("group", "");
            }

            //System.IO.Stream oStream = null;
            //byte[] byteArray = null;
            //oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            //byteArray = new byte[oStream.Length];
            //oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
            //Response.ClearContent();
            //Response.ClearHeaders();
            //Response.ContentType = "application/pdf";
            //Response.BinaryWrite(byteArray);
            //Response.Flush();
            //Response.Close();
            //ReportGen.Close();
            //ReportGen.Dispose();
            //   ExportReport(ReportGen);
            //ReportGen.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");
            //ReportGen.Close();
            //ReportGen.Dispose();
            //GC.Collect();
            ////  ReportGen = null;
            //GC.WaitForPendingFinalizers();

        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','BOReport')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        return ReportGen;
    }

    void ExportReport(ReportDocument ReportGen)
    {
        try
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
        }
        catch 
        {

        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
        //Response.Close();
    }

    public void ExportReportExcel(ReportDocument ReportGen)
    {
        try
        {
            System.IO.Stream oStream = null;
        byte[] byteArray = null;
        oStream = ReportGen.ExportToStream(ExportFormatType.Excel);
        byteArray = new byte[oStream.Length];
        oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
        Response.ClearContent();
        Response.ClearHeaders();
        Response.ContentType = "application/vnd.ms-excel";
        Response.BinaryWrite(byteArray);
        Response.Flush();
            //   Response.Close();
        }
        catch
        {

        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }

    }

    public void BindReqWorksheet()
    {
        try
        {
            string Key_Number = "";
            if (Request.QueryString["Key_Number"] != null)
                Key_Number = Request.QueryString["Key_Number"].ToString();

            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            string str = "Ol_SpvwBuyStReqDtl '" + Key_Number + "'";

            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            ReportGen = new ReportDocument();

            ReportGen.Load(Server.MapPath("ReqBuyStl.rpt"));
            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.Database.Tables[0].SetDataSource(ds.Tables[0]);
            ReportGen.Database.Tables[1].SetDataSource(ds.Tables[1]);
            ExportReport(ReportGen);
        }
        catch
        {

        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }

    public void BindMRCAReport()
    {
        try
        {

            string LoginName = Session["LoginName"].ToString();

            string CompName = Session["CompanyName"].ToString();
            string Key_Number = Request.QueryString["Key_Number"].ToString();
            string StyleNo = Request.QueryString["StyleNo"].ToString();
            string Compcode = Request.QueryString["Compcode"].ToString();
            string Descr = Request.QueryString["Descr"].ToString();
            string Buyer = Request.QueryString["Buyer"].ToString();
            string ShippedQty = Request.QueryString["ShippedQty"].ToString();
            string BoQty = Request.QueryString["BoQty"].ToString();
            string Status = Request.QueryString["Status"].ToString();
            string MatType = Request.QueryString["MatType"].ToString();

            string str = "";

            str = "  SP_BindMRCAReport '" + Key_Number + "','" + StyleNo + "','" + Compcode + "','" + MatType + "'";

            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);


            ReportGen = new ReportDocument();
            ReportGen.Load(Server.MapPath("Material_req_POST.rpt"));


            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            ReportGen.Database.Tables["MatFabReq1"].SetDataSource(ds.Tables[0]);

            ReportGen.Database.Tables["PomatAcc"].SetDataSource(ds.Tables[1]);
            ReportGen.Database.Tables["poMatFab"].SetDataSource(ds.Tables[2]);

            ReportGen.Database.Tables["grnMatAcc"].SetDataSource(ds.Tables[3]);
            ReportGen.Database.Tables["grnMatFab"].SetDataSource(ds.Tables[4]);

            ReportGen.Database.Tables["issMatAcc"].SetDataSource(ds.Tables[5]);
            ReportGen.Database.Tables["IssMatFab"].SetDataSource(ds.Tables[6]);

            ReportGen.Database.Tables["grnMatAcc_RET"].SetDataSource(ds.Tables[7]);
            ReportGen.Database.Tables["GrnMatFab_RET"].SetDataSource(ds.Tables[8]);

            ReportGen.Database.Tables["ExportTotalPost"].SetDataSource(ds.Tables[9]);

            ReportGen.Database.Tables["ReqMatAcc"].SetDataSource(ds.Tables[10]);
            ReportGen.Database.Tables["ReqMatFab"].SetDataSource(ds.Tables[11]);
            //   ReportGen.Database.Tables["Company"].SetDataSource(ds.Tables[12]);


            ReportGen.Subreports["company1.rpt"].Database.Tables["Company"].SetDataSource(ds.Tables[12]);
            ReportGen.Subreports["GA.RPT"].Database.Tables["GrnMatAcc_Stock_Temp"].SetDataSource(ds.Tables[13]);
            ReportGen.Subreports["GF.RPT"].Database.Tables["GrnMatFab_Stock_Temp"].SetDataSource(ds.Tables[14]);
            ReportGen.Subreports["IA.RPT"].Database.Tables["IssMatAcc_Stock_Temp"].SetDataSource(ds.Tables[15]);
            ReportGen.Subreports["IF.RPT"].Database.Tables["IssMatFab_Stock_Temp"].SetDataSource(ds.Tables[16]);


            ReportGen.SetParameterValue("PrintBy", "Developer");
            ReportGen.SetParameterValue("Location", "");
            ReportGen.SetParameterValue("CL", "");
            ReportGen.SetParameterValue("buyerName", Buyer);
            ReportGen.SetParameterValue("OrderQty", BoQty);
            ReportGen.SetParameterValue("styleNo", StyleNo);
            ReportGen.SetParameterValue("keyNo", Key_Number);
            ReportGen.SetParameterValue("desc", Descr);
            ReportGen.SetParameterValue("ShippedQty", ShippedQty);
            ReportGen.SetParameterValue("Status", (Status.ToUpper() == "SHIPPED" ? "After Shipped" : Status));
            ReportGen.SetParameterValue("Print_Acc", "N");



            ExportReport(ReportGen);

        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','SampleRec')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }

    public void BindImportBondReport()
    {
        try
        {
            string LoginName = Session["LoginName"].ToString();
            string CompName = Session["CompanyName"].ToString();
            string CompID = Session["CompanyID"].ToString();

            string CINo = Request.QueryString["CINo"].ToString();

            string str = "";

            str = "  Sp_Import_BondReport '" + CINo + "',''," + CompID + "";

            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            ReportGen = new ReportDocument();
            ReportGen.Load(Server.MapPath("Cry_ImportBond.rpt"));

            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.Database.Tables[0].SetDataSource(ds.Tables[0]);
            ExportReport(ReportGen);

        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','Import_BondReport')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }

    public void BindWFXReview()
    {
        string Email = "";
        if (Request.QueryString["Email"] != null)
            Email = Request.QueryString["Email"].ToString();

        string ReviewType = "";
        if (Request.QueryString["ReviewType"] != null)
            ReviewType = Request.QueryString["ReviewType"].ToString();

        string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
        string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
        string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
        string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

        //  string str = " Select * from ol_tblReviewUser where Email='" + Email + "' and ReviewType='" + ReviewType + "'  ";

        string str = "   Select U.Email,isnull((Select top 1 EMPL_NAME from Pads..View_EmpPersonalDetail where E_MAIL= '" + Email + "' ),U.Name) Name,U.ReviewType,U.ReviewSrNo ";
        str += " ,isnull(M.Review_Function,M.Review_Function) Review_Function,isnull(M.Review_Action,M.Review_Action) Review_Action  ";
        str += " ,isnull(M.WFX_Transcation,M.WFX_Transcation) WFX_Transcation,isnull(M.Review_Role,M.Review_Role) Review_Role   ";
        str += " ,isnull(U.Review_Frequency,M.Review_Frequency) Review_Frequency,isnull(U.Review_Time_Taken_per_Tansaction,M.Review_Time_Taken_per_Tansaction) Review_Time_Taken_per_Tansaction   ";
        str += " ,isnull(m.Review_CurrentProcess,M.Review_CurrentProcess) Review_CurrentProcess   ";
        str += " ,isnull(m.Review_Challenges_CurrentProcess,M.Review_Challenges_CurrentProcess) Review_Challenges_CurrentProcess   ";
        str += " ,isnull(m.Review_ToBeProcess,M.Review_ToBeProcess) Review_ToBeProcess  ,isnull(M.Review_Advantages_ToBeProcess,M.Review_Advantages_ToBeProcess) Review_Advantages_ToBeProcess  ";
        str += " ,isnull(U.Review_Additional_Requirements,'') Review_Additional_Requirements   ";
        str += " ,isnull(U.Review_Time_Estimated_WFX_Application,M.Review_Time_Estimated_WFX_Application) Review_Time_Estimated_WFX_Application  ";
        str += " ,isnull(U.Review_Savings_In_Min,M.Review_Savings_In_Min) Review_Savings_In_Min  from ol_tblReviewMaster M    ";
        str += " Left Join [ol_tblReviewUser] U  on U.ReviewType = M.ReviewType and  U.ReviewSrNo = M.SrNo  ";
        str += " 	and Email = '" + Email + "'  where isnull(M.DeActive,0) = 0 and M.ReviewType ='" + ReviewType + "' Order by M.SrNo ";

        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        ReportGen = new ReportDocument();

        ReportGen.Load(Server.MapPath("WFXReview.rpt"));
        ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
        ReportGen.Database.Tables[0].SetDataSource(ds.Tables[0]);
        ExportReport(ReportGen);
    }

    public void BindBOImportReport()
    {
        try
        {
            string Key_Number = Request.QueryString["Key_Number"].ToString();

            string str = "";

            str = "  sp_BO_Import '" + Key_Number + "'";

            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            ReportGen = new ReportDocument();
            ReportGen.Load(Server.MapPath("RptBoImport.rpt"));

            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ReportGen.Database.Tables[0].SetDataSource(ds.Tables[0]);
            ExportReport(ReportGen);

        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','Import_BondReport')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }

    }

    public void BindOBSewing()
    {
        try
        {
            string LoginName = Session["LoginName"].ToString();
            string TASRNO = Request.QueryString["TASRNO"].ToString();
            string CompCode = Request.QueryString["CompCode"].ToString();
            string str = "";
            str = "  SELECT * FROM   VIEW_OPERATION_BREAKDOWN1  WHERE UNIT = '" + CompCode + "' AND TASRNO = '" + TASRNO + "'   ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            ReportGen = new ReportDocument();
            ReportGen.Load(Server.MapPath("TALinePlanning.rpt"));
            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            ReportGen.Database.Tables[0].SetDataSource(dt);
            ReportGen.Subreports[0].Database.Tables[0].SetDataSource(dt);
            ReportGen.Subreports[1].Database.Tables[0].SetDataSource(dt);
            ReportGen.SetParameterValue("PrintBy", LoginName);
            ReportGen.SetParameterValue("Location", "");
            ExportReport(ReportGen);

        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','SampleRec')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
            Redirect(e.Message);
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
    }

    public byte[] BindMahchineBarcode(List<int> MachineIDs)
    {
        byte[] byteArray = null;
        try
        { 
            string str = " Select M.*,D.Barcode from ol_MachineDetails M Left join ol_MachineDetail D on M.MachineCode = D.MachineCode where M.id in (Select item from dbo.split('" + string.Join(",", MachineIDs)  + "',',')) ";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            ReportGen = new ReportDocument();
            ReportGen.Load(Server.MapPath("~/Reports/CryMachineBarcode.rpt"));
            ReportGen.Database.Tables[0].SetDataSource(ds.Tables[0]);

            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);


            System.IO.Stream oStream = null;
   
            oStream = ReportGen.ExportToStream(ExportFormatType.PortableDocFormat);
            byteArray = new byte[oStream.Length];
            oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));

        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','GRNAcc')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);
         
        }
        finally
        {
            ReportGen.Close();
            ReportGen.Dispose();
        }
        return byteArray;
    }
}