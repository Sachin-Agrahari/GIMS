using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using GIMS.Models;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_Inventory_Report : System.Web.UI.Page
{
    private ReportDocument ReportGen;
    string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
    string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
    string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
    string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

    protected void Page_Load(object sender, EventArgs e)
    {

        if (Request.QueryString["Login"] != null)
        {
            Session["LoginName"] = Request.QueryString["Login"].ToString();
            Session["CompanyName"] = Request.QueryString["CompName"].ToString().Replace("*", "&");
            Session["CookieConnection"] = Request.QueryString["CookieConnection"].ToString();
        }
        else
        {
            string Reportportno = ConfigurationManager.AppSettings["Reportportno"].ToString();
            string Login = Session["LoginName"].ToString();
            string CompName = Session["CompanyName"].ToString().Replace("&", "*");
            string CookieConnection = Session["CookieConnection"].ToString();
            string url = Reportportno + Request.RawUrl + "&Login=" + Login + "&CompName=" + CompName + "&CookieConnection=" + CookieConnection;
            Response.Redirect(url);
        }
        if (!IsPostBack)
        {
            string Merchant = "";
            int ReportNo = 0;

            if (Request.QueryString["Merchant"] != null)
                Merchant = Request.QueryString["Merchant"].ToString();
            if (Request.QueryString["ReportNo"] != null)
                ReportNo = int.Parse(Request.QueryString["ReportNo"].ToString());

            if (Merchant != "" || ReportNo == 1)
            {
                BindReport_Merchant();
            }
            else if (ReportNo == 2)
            {
                BindInvoiceReport(ReportNo);
            }
            else if (ReportNo == 0)
            {
                BindReport();
            }
            else if (ReportNo == 3)
            {
                BindOrderIssueReceving(ReportNo);
            }

        }
    }
    public void BindReport()
    {
        try
        {

            string LoginName = "";
            if (Session["LoginName"] != null)
                LoginName = Session["LoginName"].ToString();

            string CompanyUnit = "";
            if (Session["CompanyUnit"] != null)
                CompanyUnit = Session["CompanyUnit"].ToString();
            string CompanyName = "";
            if (Session["CompanyName"] != null)
                CompanyName = Session["CompanyName"].ToString();

            // LoginName = "DillipAudit";

            #region Query String
            string ReportType = "0";
            if (Request.QueryString["ReportType"] != null)
                ReportType = Request.QueryString["ReportType"].ToString();

            string KeyNos = Request.QueryString["KeyNos"].ToString();
            string MatID = Request.QueryString["MatID"].ToString();
            string ColorId = Request.QueryString["ColorId"].ToString();
            string PrintID = Request.QueryString["PrintID"].ToString();
            string QualityId = Request.QueryString["QualityId"].ToString();
            string DelFromDate = Request.QueryString["DelFromDate"].ToString();
            string DelToDate = Request.QueryString["DelToDate"].ToString();
            string SampleMerchant = Request.QueryString["SampleMerchant"].ToString();
            string ProdMerchant = Request.QueryString["ProdMerchant"].ToString();
            string Units = Request.QueryString["Units"].ToString();
            string Process = Request.QueryString["Process"].ToString();
            string PurchaseType = Request.QueryString["PurchaseType"].ToString();
            string POFromDate = Request.QueryString["POFromDate"].ToString();
            string POToDate = Request.QueryString["POToDate"].ToString();
            string PONOFrom = Request.QueryString["PONOFrom"].ToString();
            string PONOTo = Request.QueryString["PONOTo"].ToString();
            string ExpectedFromDate = Request.QueryString["ExpectedFromDate"].ToString();
            string ExpectedToDate = Request.QueryString["ExpectedToDate"].ToString();
            string Vendor = Request.QueryString["Vendor"].ToString();
            string Status = Request.QueryString["Status"].ToString();
            string OrderType = Request.QueryString["OrderType"].ToString();
            string Sorting = Request.QueryString["Sorting"].ToString();
            string Premises = Request.QueryString["Premises"].ToString();
            string ShippedStatus = Request.QueryString["ShippedStatus"].ToString();
            string DelExfact = Request.QueryString["DelExfact"].ToString();
            string FDate = Request.QueryString["FDate"].ToString();
            string TDate = Request.QueryString["TDate"].ToString();
            string BuyerMerchant = Request.QueryString["BuyerMerchant"].ToString();
            string BuyerId = Request.QueryString["BuyerId"].ToString();
            string Brand = Request.QueryString["Brand"].ToString();
            string Style = Request.QueryString["Style"].ToString();

            string YarnFabric = Request.QueryString["YarnFabric"].ToString();
            string Shrinkage = Request.QueryString["Shrinkage"].ToString();
            string GRNFromNo = Request.QueryString["GRNFromNo"].ToString();
            string GRNToNo = Request.QueryString["GRNToNo"].ToString();
            string GRNFromDate = Request.QueryString["GRNFromDate"].ToString();
            string GRNToDate = Request.QueryString["GRNToDate"].ToString();
            string InvoiceFrom = Request.QueryString["InvoiceFrom"].ToString();
            string InvoiceTo = Request.QueryString["InvoiceTo"].ToString();
            string GrnGroup = Request.QueryString["GrnGroup"].ToString();
            string ReturnTostore = Request.QueryString["ReturnTostore"].ToString();
            string Supplier = Request.QueryString["Supplier"].ToString();
            string Approved = Request.QueryString["Approved"].ToString();
            string Fabricator = Request.QueryString["Fabricator"].ToString();
            string ItemStatus = Request.QueryString["ItemStatus"].ToString();
            string StyleNo = Request.QueryString["StyleNo"].ToString();
            string POWiseSummary = Request.QueryString["POWiseSummary"].ToString();
            string Debit = Request.QueryString["Debit"].ToString();
            string Billable = Request.QueryString["Billable"].ToString();

            string Export = "0";
            if (Request.QueryString["Export"] != null)
                Export = Request.QueryString["Export"].ToString();

            #endregion
            #region Parameters
            SqlParameter[] paramsToStore = new SqlParameter[51];


            paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
            if (KeyNos != "")
                paramsToStore[0].Value = KeyNos;

            paramsToStore[1] = new SqlParameter("@MatType", SqlDbType.Char);
            paramsToStore[1].Value = ReportType;

            paramsToStore[2] = new SqlParameter("@MatID", SqlDbType.Int);
            paramsToStore[2].Value = (MatID == "" ? "0" : MatID);

            paramsToStore[3] = new SqlParameter("@ColorId", SqlDbType.Int);
            paramsToStore[3].Value = (ColorId == "" ? "0" : ColorId);

            paramsToStore[4] = new SqlParameter("@PrintID", SqlDbType.Int);
            paramsToStore[4].Value = (PrintID == "" ? "0" : PrintID);

            paramsToStore[5] = new SqlParameter("@QualityId", SqlDbType.Int);
            paramsToStore[5].Value = (QualityId == "" ? "0" : QualityId);

            paramsToStore[6] = new SqlParameter("@DelFromDate", SqlDbType.VarChar);
            paramsToStore[6].Value = DelFromDate;

            paramsToStore[7] = new SqlParameter("@DelToDate", SqlDbType.VarChar);
            paramsToStore[7].Value = DelToDate;

            paramsToStore[8] = new SqlParameter("@SampleMerchant", SqlDbType.Int);
            paramsToStore[8].Value = (SampleMerchant == "" ? "0" : SampleMerchant);

            paramsToStore[9] = new SqlParameter("@ProdMerchant", SqlDbType.Int);
            paramsToStore[9].Value = (ProdMerchant == "" ? "0" : ProdMerchant);

            paramsToStore[10] = new SqlParameter("@Units", SqlDbType.NVarChar);
            paramsToStore[10].Value = Units;

            paramsToStore[11] = new SqlParameter("@Process", SqlDbType.NVarChar);
            paramsToStore[11].Value = Process;

            paramsToStore[12] = new SqlParameter("@Vendor", SqlDbType.Int);
            paramsToStore[12].Value = int.Parse((Vendor == "" ? "0" : Vendor));

            paramsToStore[13] = new SqlParameter("@PurchaseType", SqlDbType.Int);
            paramsToStore[13].Value = int.Parse((PurchaseType == "" ? "0" : PurchaseType));

            paramsToStore[14] = new SqlParameter("@POFromDate", SqlDbType.VarChar);
            paramsToStore[14].Value = POFromDate;

            paramsToStore[15] = new SqlParameter("@POToDate", SqlDbType.VarChar);
            paramsToStore[15].Value = POToDate;

            paramsToStore[16] = new SqlParameter("@PONOFrom", SqlDbType.VarChar);
            paramsToStore[16].Value = PONOFrom;

            paramsToStore[17] = new SqlParameter("@PONOTo", SqlDbType.VarChar);
            paramsToStore[17].Value = PONOTo;

            paramsToStore[18] = new SqlParameter("@ExpectedFromDate", SqlDbType.VarChar);
            paramsToStore[18].Value = ExpectedFromDate;

            paramsToStore[19] = new SqlParameter("@ExpectedToDate", SqlDbType.VarChar);
            paramsToStore[19].Value = ExpectedToDate;

            paramsToStore[20] = new SqlParameter("@Status", SqlDbType.Int);
            paramsToStore[20].Value = Status;

            paramsToStore[21] = new SqlParameter("@OrderType", SqlDbType.VarChar);
            paramsToStore[21].Value = OrderType;

            paramsToStore[22] = new SqlParameter("@Sorting", SqlDbType.VarChar);
            paramsToStore[22].Value = Sorting;

            paramsToStore[23] = new SqlParameter("@Premises", SqlDbType.VarChar);
            paramsToStore[23].Value = Premises;

            paramsToStore[24] = new SqlParameter("@ShippedStatus", SqlDbType.VarChar);
            paramsToStore[24].Value = ShippedStatus;

            paramsToStore[25] = new SqlParameter("@DelExfact", SqlDbType.VarChar);
            paramsToStore[25].Value = DelExfact;

            paramsToStore[26] = new SqlParameter("@FDate", SqlDbType.VarChar);
            paramsToStore[26].Value = FDate;

            paramsToStore[27] = new SqlParameter("@TDate", SqlDbType.VarChar);
            paramsToStore[27].Value = TDate;

            paramsToStore[28] = new SqlParameter("@BuyerMerchant", SqlDbType.VarChar);
            paramsToStore[28].Value = BuyerMerchant;

            paramsToStore[29] = new SqlParameter("@BuyerId", SqlDbType.VarChar);
            paramsToStore[29].Value = (BuyerId == "" ? "0" : BuyerId);

            paramsToStore[30] = new SqlParameter("@Brand", SqlDbType.VarChar);
            paramsToStore[30].Value = (Brand == "" ? "0" : Brand);

            paramsToStore[31] = new SqlParameter("@Style", SqlDbType.VarChar);
            paramsToStore[31].Value = (Style == "" ? "0" : Style);

            paramsToStore[32] = new SqlParameter("@YarnFabric", SqlDbType.VarChar);
            paramsToStore[32].Value = YarnFabric;

            paramsToStore[33] = new SqlParameter("@Shrinkage", SqlDbType.VarChar);
            paramsToStore[33].Value = Shrinkage;

            paramsToStore[34] = new SqlParameter("@GRNFromNo", SqlDbType.VarChar);
            paramsToStore[34].Value = GRNFromNo;

            paramsToStore[35] = new SqlParameter("@GRNToNo", SqlDbType.VarChar);
            paramsToStore[35].Value = GRNToNo;

            paramsToStore[36] = new SqlParameter("@GRNFromDate", SqlDbType.VarChar);
            paramsToStore[36].Value = GRNFromDate;

            paramsToStore[37] = new SqlParameter("@GRNToDate", SqlDbType.VarChar);
            paramsToStore[37].Value = GRNToDate;

            paramsToStore[38] = new SqlParameter("@InvoiceFrom", SqlDbType.VarChar);
            paramsToStore[38].Value = InvoiceFrom;

            paramsToStore[39] = new SqlParameter("@InvoiceTo", SqlDbType.VarChar);
            paramsToStore[39].Value = InvoiceTo;

            paramsToStore[40] = new SqlParameter("@GrnGroup", SqlDbType.VarChar);
            paramsToStore[40].Value = GrnGroup;

            paramsToStore[41] = new SqlParameter("@User", SqlDbType.VarChar);
            paramsToStore[41].Value = LoginName;

            paramsToStore[42] = new SqlParameter("@ReturnTostore", SqlDbType.Int);
            paramsToStore[42].Value = ReturnTostore;

            paramsToStore[43] = new SqlParameter("@Supplier", SqlDbType.Int);
            paramsToStore[43].Value = Supplier;

            paramsToStore[44] = new SqlParameter("@Approved", SqlDbType.Int);
            paramsToStore[44].Value = Approved;

            paramsToStore[45] = new SqlParameter("@Fabricator", SqlDbType.Int);
            paramsToStore[45].Value = Fabricator;

            paramsToStore[46] = new SqlParameter("@ItemStatus", SqlDbType.VarChar);
            paramsToStore[46].Value = ItemStatus;

            paramsToStore[47] = new SqlParameter("@StyleNo", SqlDbType.VarChar);
            paramsToStore[47].Value = StyleNo;

            paramsToStore[48] = new SqlParameter("@POWiseSummary", SqlDbType.Int);
            paramsToStore[48].Value = POWiseSummary;

            paramsToStore[49] = new SqlParameter("@Debit", SqlDbType.Int);
            paramsToStore[49].Value = Debit;

            paramsToStore[50] = new SqlParameter("@Billable", SqlDbType.Char);
            paramsToStore[50].Value = Billable;

            #endregion

            string StrArr = "";
            for (int i = 0; i < paramsToStore.Length; i++)
            {
                if (paramsToStore[i].SqlDbType == SqlDbType.Float || paramsToStore[i].SqlDbType == SqlDbType.Int)
                    StrArr += paramsToStore[i].SqlValue + ",";
                else
                    StrArr += "'" + paramsToStore[i].SqlValue + "',";
            }
            StrArr = "OL_SPBindInv_Report_Test " + StrArr;

            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "OL_SPBindInv_Report", paramsToStore);


            ReportGen = new ReportDocument();
            string minLavel = DateTime.Now.ToString(), maxLavel = DateTime.Now.ToString();

            if ((ReportType == "1" || ReportType == "2" || ReportType == "3" || ReportType == "4") && Export == "1")
            {
                if (ReportType == "3")
                {
                    Export_GRN_Acc(ds.Tables[0]);
                }
                if (ReportType == "1")
                {
                    Export_GRN(ds.Tables[2]);
                }
                if (ReportType == "2")
                {
                    Export_ISSUE(ds.Tables[2], ReportType);
                }
                if (ReportType == "4")
                {
                    Export_ISSUE(ds.Tables[2], ReportType);
                }
                return;
            }

            if (ReportType == "1") /// GRN Fabric
            {
                #region GRN Fabric

                if (ds.Tables[2].Rows.Count > 0)
                {
                    minLavel = ds.Tables[2].Compute("min([Grn_Dt])", string.Empty).ToString();
                    maxLavel = ds.Tables[2].Compute("max([Grn_Dt])", string.Empty).ToString();
                }

                if (Approved == "0" && Debit == "0" && Shrinkage != "1" && POWiseSummary == "0")  /// Both
                {
                    ReportGen.Load(Server.MapPath("grnchecklforFAB.rpt"));
                }
                else if (Approved == "1" || Approved == "2" || Shrinkage == "1" && Debit == "0" && POWiseSummary == "0")
                {
                    ReportGen.Load(Server.MapPath("grnchecklforFAB_Summ.rpt"));
                }
                else if (Debit == "1" && Shrinkage != "1" && POWiseSummary == "0")
                    ReportGen.Load(Server.MapPath("grnchecklforFAB_Summ_Debit.rpt"));
                else if (POWiseSummary == "1")
                    ReportGen.Load(Server.MapPath("grnchecklforFAB_PO.rpt"));


                ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                if (POWiseSummary == "0")
                {
                    ReportGen.Subreports["SUMMARY.RPT"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                }

                ReportGen.Database.Tables["Company"].SetDataSource(ds.Tables[0]);
                ReportGen.Database.Tables["Premises"].SetDataSource(ds.Tables[1]);
                ReportGen.Database.Tables["GRN"].SetDataSource(ds.Tables[2]);
                if (POWiseSummary == "0")
                {
                    ReportGen.Subreports["SUMMARY.RPT"].Database.Tables["GRN"].SetDataSource(ds.Tables[2]);
                }

                if (GRNFromDate != "")
                {
                    ReportGen.SetParameterValue("tod1", GRNFromDate);
                    ReportGen.SetParameterValue("tod2", GRNToDate);
                }
                else
                {
                    ReportGen.SetParameterValue("tod1", minLavel);
                    ReportGen.SetParameterValue("tod2", maxLavel);
                }
                ReportGen.SetParameterValue("SubLedger", "");
                ReportGen.SetParameterValue("Selection", "");
                ReportGen.SetParameterValue("Alias", "");
                ReportGen.SetParameterValue("PrintBy", LoginName);
                ReportGen.SetParameterValue("ReportPath", "");
                if (Debit == "1")
                    ReportGen.SetParameterValue("status", "");
                #endregion
            }
            else if (ReportType == "2")  /// Issue Fabric 
            {
                #region Issue Fabric

                if (ds.Tables[2].Rows.Count > 0)
                {
                    minLavel = ds.Tables[2].Compute("min([Challandt])", string.Empty).ToString();
                    maxLavel = ds.Tables[2].Compute("max([Challandt])", string.Empty).ToString();
                }

                if (ItemStatus.Contains("Reject") != true)
                {
                    ReportGen.Load(Server.MapPath("issuechecklforfab.rpt"));
                    ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                    ReportGen.Subreports["SUMMARY.RPT"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

                }
                else
                {
                    ReportGen.Load(Server.MapPath("issuechecklforfab_Debit.rpt"));
                    ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                }

                ReportGen.Database.Tables["Company"].SetDataSource(ds.Tables[0]);
                ReportGen.Database.Tables["Premises"].SetDataSource(ds.Tables[1]);
                ReportGen.Database.Tables["issuecheckfab"].SetDataSource(ds.Tables[2]);

                if (ItemStatus.Contains("Reject") != true)
                {
                    ReportGen.Subreports["SUMMARY.RPT"].Database.Tables["Premises"].SetDataSource(ds.Tables[1]);
                    ReportGen.Subreports["SUMMARY.RPT"].Database.Tables["issuecheckfab"].SetDataSource(ds.Tables[2]);
                }

                ReportGen.SetParameterValue("tod1", minLavel);
                ReportGen.SetParameterValue("tod2", maxLavel);
                ReportGen.SetParameterValue("SubLedger", "");
                ReportGen.SetParameterValue("Comp", "");
                ReportGen.SetParameterValue("Add1", "");
                ReportGen.SetParameterValue("Selection", "");
                ReportGen.SetParameterValue("Alias", "");
                ReportGen.SetParameterValue("PrintBy", LoginName);
                ReportGen.SetParameterValue("ReportPath", "");
                #endregion
            }
            else if (ReportType == "3")  /// GRN Accessory
            {
                #region  GRN Accessory

                if (ds.Tables[0].Rows.Count > 0)
                {
                    minLavel = ds.Tables[0].Compute("min([Grn_Dt])", string.Empty).ToString();
                    maxLavel = ds.Tables[0].Compute("max([Grn_Dt])", string.Empty).ToString();
                }


                if (Approved == "0")  /// Both
                {
                    ReportGen.Load(Server.MapPath("grnchecklforacc.rpt"));
                }
                else if (Approved == "1" || Approved == "2") /// Approved Or Un Approved
                {
                    ReportGen.Load(Server.MapPath("grnchecklforAcc_Summ.rpt"));
                }

                ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

                if (Approved == "0")
                {
                    ReportGen.Database.Tables["GRNA"].SetDataSource(ds.Tables[0]);
                    ReportGen.Database.Tables["Company"].SetDataSource(ds.Tables[1]);
                    ReportGen.Database.Tables["Premises"].SetDataSource(ds.Tables[2]);
                    ReportGen.Database.Tables["VwActIssQtySumAccGRN"].SetDataSource(ds.Tables[3]);
                    ReportGen.Database.Tables["VWFabricator"].SetDataSource(ds.Tables[4]);
                }
                else if (Approved == "1" || Approved == "2")
                {
                    ReportGen.Database.Tables["GRNA"].SetDataSource(ds.Tables[0]);
                    ReportGen.Database.Tables["Company"].SetDataSource(ds.Tables[1]);
                    ReportGen.Database.Tables["Premises"].SetDataSource(ds.Tables[2]);
                }


                ReportGen.SetParameterValue("tod1", minLavel);
                ReportGen.SetParameterValue("tod2", maxLavel);
                ReportGen.SetParameterValue("SubLedger", "");
                ReportGen.SetParameterValue("Comp", "");
                ReportGen.SetParameterValue("Add1", "");
                ReportGen.SetParameterValue("Alias", "");
                ReportGen.SetParameterValue("PrintBy", LoginName);
                ReportGen.SetParameterValue("ReportPath", "");
                #endregion
            }
            else if (ReportType == "4") /// Issue Accessory Accessory
            {
                #region  Issue Accessory Accessory

                if (ds.Tables[2].Rows.Count > 0)
                {
                    minLavel = ds.Tables[2].Compute("min([Challandt])", string.Empty).ToString();
                    maxLavel = ds.Tables[2].Compute("max([Challandt])", string.Empty).ToString();
                }

                if (Fabricator == "1")   // On Selection Of Fabricator
                {
                    ReportGen.Load(Server.MapPath("issuechecklforaccf.rpt"));
                }
                else
                {
                    ReportGen.Load(Server.MapPath("issuechecklforacc.rpt"));
                }

                ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

                if (Fabricator == "1")
                {
                    ReportGen.Subreports["SUMM.rpt"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                }
                ReportGen.Database.Tables["Company"].SetDataSource(ds.Tables[0]);
                ReportGen.Database.Tables["Premises"].SetDataSource(ds.Tables[1]);
                ReportGen.Database.Tables["issuecheck"].SetDataSource(ds.Tables[2]);

                if (Fabricator == "1")
                {
                    ReportGen.Subreports["SUMM.rpt"].Database.Tables["Company"].SetDataSource(ds.Tables[0]);
                    ReportGen.Subreports["SUMM.rpt"].Database.Tables["Premises"].SetDataSource(ds.Tables[1]);
                    ReportGen.Subreports["SUMM.rpt"].Database.Tables["issuecheck"].SetDataSource(ds.Tables[2]);
                }
                //  ReportGen.Database.Tables["TempAlias_Master_1476"].SetDataSource(ds.Tables[3]);


                ReportGen.SetParameterValue("tod1", minLavel);
                ReportGen.SetParameterValue("tod2", maxLavel);
                ReportGen.SetParameterValue("SubLedger", "");
                ReportGen.SetParameterValue("Detail", "N");
                ReportGen.SetParameterValue("Comp", "");
                ReportGen.SetParameterValue("Add1", "");
                ReportGen.SetParameterValue("Alias", "");
                ReportGen.SetParameterValue("PrintBy", LoginName);
                ReportGen.SetParameterValue("ReportPath", "");
                #endregion
            }

         

            // ReportGen.PrintOptions.PaperSize = CrystalDecisions.Web.ZoomEventHandler(100);
            //   ReportGen.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperA4;

            //  ReportGen.PrintOptions.ApplyPageMargins(new CrystalDecisions.Shared.PageMargins(0, 0, 0, 0));

            ConvertPDF();



        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','Inventory checkList Report')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);

        }
    }

    public void Export_GRN_Acc(DataTable dt)
    {
        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=GRNCHECKLIST.xls");
        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

        StringBuilder strReport = new StringBuilder();
        strReport.Append("<table  style='font-size:16px; border-collapse: collapse;' border='1' cellspacing=0; width='100%'  >");
        strReport.Append("<thead>");
        strReport.Append("<tr>");
        strReport.Append("<td>GRN No.</td>");
        strReport.Append("<td>GRN Date</td>");
        strReport.Append("<td>Gate Entry Date</td>");
        strReport.Append("<td>PO No.</td>");
        strReport.Append("<td>PO Date</td>");
        strReport.Append("<td>Challan No.</td>");
        strReport.Append("<td>Challan Date</td>");
        strReport.Append("<td>Invoice No.</td>");
        strReport.Append("<td>Invoice Date</td>");
        strReport.Append("<td>Party</td>");
        strReport.Append("<td>Buyer</td>");
        strReport.Append("<td>Style</td>");
        strReport.Append("<td>Item</td>");
        strReport.Append("<td>Process</td>");
        strReport.Append("<td>Status</td>");

        strReport.Append("<td>Qty</td>");
        strReport.Append("<td>UOM</td>");
        strReport.Append("<td>Rate</td>");
        //strReport.Append("<td>Amount</td>");
        strReport.Append("<td>Remark</td>");
        strReport.Append("</tr>");
        strReport.Append("</thead>");

        strReport.Append("<tbody>");
        foreach (DataRow row in dt.Rows)
        {
            strReport.Append("<tr>");
            strReport.Append("<td>" + row["Grn_no"] + "</td>");
            strReport.Append("<td>" + (row["Grn_dt"].ToString() == "" ? "" : Convert.ToDateTime(row["Grn_dt"].ToString()).ToString("dd-MMM-yyyy")) + "</td>");
            strReport.Append("<td>" + (row["geDate"].ToString() == "" ? "" : Convert.ToDateTime(row["geDate"].ToString()).ToString("dd-MMM-yyyy")) + "</td>");
            strReport.Append("<td>" + row["po_no"] + "</td>");
            strReport.Append("<td>" + (row["po_dt"].ToString() == "" ? "" : Convert.ToDateTime(row["po_dt"].ToString()).ToString("dd-MMM-yyyy")) + "</td>");
            strReport.Append("<td>" + row["ChallanNo"] + "</td>");
            strReport.Append("<td>" + (row["Challandt"].ToString() == "" ? "" : Convert.ToDateTime(row["Challandt"].ToString()).ToString("dd-MMM-yyyy")) + "</td>");
            strReport.Append("<td>" + row["Invoice_no"] + "</td>");
            strReport.Append("<td>" + (row["Invoice_dt"].ToString() == "" ? "" : Convert.ToDateTime(row["Invoice_dt"].ToString()).ToString("dd-MMM-yyyy")) + "</td>");
            strReport.Append("<td>" + row["NAME"] + "</td>");
            strReport.Append("<td>" + row["bName"] + "</td>");
            strReport.Append("<td>" + row["StyleNo"] + "</td>");
            strReport.Append("<td>" + row["EXPR1"] + "</td>");
            strReport.Append("<td>" + row["process"] + "</td>");
            strReport.Append("<td>" + row["status"] + "</td>");

            strReport.Append("<td>" + row["Recvd_qty"] + "</td>");
            strReport.Append("<td>" + row["UNITS"] + "</td>");
            strReport.Append("<td>" + row["Rate"] + "</td>");
            strReport.Append("<td>" + row["Remark"] + "</td>");


            strReport.Append("</tr>");
        }

        strReport.Append("</tbody>");
        strReport.Append("</table>");


        HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
        HttpContext.Current.Response.Write(strReport.ToString());
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();

    }


    public void Export_GRN(DataTable dt)
    {
        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=GRNCHECKLIST.xls");
        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

        StringBuilder strReport = new StringBuilder();
        strReport.Append("<table  style='font-size:16px; border-collapse: collapse;' border='1' cellspacing=0; width='100%'  >");
        strReport.Append("<thead>");
        strReport.Append("<tr>");
        strReport.Append("<td>GRN No.</td>");
        strReport.Append("<td>GRN Date</td>");
        strReport.Append("<td>Gate Entry Date</td>");
        strReport.Append("<td>PO No.</td>");
        strReport.Append("<td>PO Date</td>");
        strReport.Append("<td>Challan No.</td>");
        strReport.Append("<td>Challan Date</td>");
        strReport.Append("<td>Invoice No.</td>");
        strReport.Append("<td>Invoice Date</td>");
        strReport.Append("<td>Party</td>");
        strReport.Append("<td>Buyer</td>");
        strReport.Append("<td>Style</td>");
        strReport.Append("<td>Item</td>");
        strReport.Append("<td>Process</td>");
        strReport.Append("<td>Status</td>");
        strReport.Append("<td>Width</td>");
        strReport.Append("<td>L.Size</td>");
        strReport.Append("<td>Qty</td>");
        strReport.Append("<td>UOM</td>");
        strReport.Append("<td>Rate</td>");
        //strReport.Append("<td>Amount</td>");
        strReport.Append("<td>Remark</td>");
        strReport.Append("</tr>");
        strReport.Append("</thead>");

        strReport.Append("<tbody>");
        foreach (DataRow row in dt.Rows)
        {
            strReport.Append("<tr>");
            strReport.Append("<td>" + row["Grn_no"] + "</td>");
            strReport.Append("<td>" + (row["Grn_dt"].ToString() == "" ? "" : Convert.ToDateTime(row["Grn_dt"].ToString()).ToString("dd-MMM-yyyy")) + "</td>");
            strReport.Append("<td>" + (row["geDate"].ToString() == "" ? "" : Convert.ToDateTime(row["geDate"].ToString()).ToString("dd-MMM-yyyy")) + "</td>");
            strReport.Append("<td>" + row["po_no"] + "</td>");
            strReport.Append("<td>" + (row["po_dt"].ToString() == "" ? "" : Convert.ToDateTime(row["po_dt"].ToString()).ToString("dd-MMM-yyyy")) + "</td>");
            strReport.Append("<td>" + row["ChallanNo"] + "</td>");
            strReport.Append("<td>" + (row["Challandt"].ToString() == "" ? "" : Convert.ToDateTime(row["Challandt"].ToString()).ToString("dd-MMM-yyyy")) + "</td>");
            strReport.Append("<td>" + row["Invoice_no"] + "</td>");
            strReport.Append("<td>" + (row["Invoice_dt"].ToString() == "" ? "" : Convert.ToDateTime(row["Invoice_dt"].ToString()).ToString("dd-MMM-yyyy")) + "</td>");
            strReport.Append("<td>" + row["PNAME"] + "</td>");
            strReport.Append("<td>" + row["buyer"] + "</td>");
            strReport.Append("<td>" + row["StyleNo"] + "</td>");
            strReport.Append("<td>" + row["EXPR1"] + "</td>");
            strReport.Append("<td>" + row["process"] + "</td>");
            strReport.Append("<td>" + row["status"] + "</td>");

            strReport.Append("<td>" + row["width"] + "</td>");
            strReport.Append("<td>" + row["l_size"] + "</td>");
            strReport.Append("<td>" + row["Recvd_qty"] + "</td>");
            strReport.Append("<td>" + row["UNITS"] + "</td>");
            strReport.Append("<td>" + row["Rate"] + "</td>");
            strReport.Append("<td>" + row["Remark"] + "</td>");


            strReport.Append("</tr>");
        }

        strReport.Append("</tbody>");
        strReport.Append("</table>");


        HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
        HttpContext.Current.Response.Write(strReport.ToString());
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();

    }


    public void Export_ISSUE(DataTable dt, string ReportType)
    {
        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=ISSUECHECKLIST.xls");
        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

        StringBuilder strReport = new StringBuilder();
        strReport.Append("<table  style='font-size:16px; border-collapse: collapse;' border='1' cellspacing=0; width='100%'  >");
        strReport.Append("<thead>");
        strReport.Append("<tr>");
        strReport.Append("<td>Challan No.</td>");
        strReport.Append("<td>Challan Date</td>");
        if (ReportType == "2")
            strReport.Append("<td>PO NO.</td>");
        strReport.Append("<td>Style</td>");
        strReport.Append("<td>Party Name</td>");
        strReport.Append("<td>Description of Goods</td>");
        strReport.Append("<td>Process</td>");
        strReport.Append("<td style='text-align:right'>Quantity</td>");
        strReport.Append("<td>UOM</td>");
        if (ReportType == "2")
        {
            strReport.Append("<td>Supplier</td>");
            strReport.Append("<td>L Size</td>");
            strReport.Append("<td>Width</td>");
        }
        strReport.Append("<td>Status</td>");
        strReport.Append("<td>Remark</td>");
        strReport.Append("</tr>");
        strReport.Append("</thead>");

        strReport.Append("<tbody>");
        foreach (DataRow row in dt.Rows)
        {
            strReport.Append("<tr>");
            strReport.Append("<td>" + row["ChallanNo"] + "</td>");
            strReport.Append("<td>" + (row["Challandt"].ToString() == "" ? "" : Convert.ToDateTime(row["Challandt"].ToString()).ToString("dd-MMM-yyyy")) + "</td>");
            if (ReportType == "2")
                strReport.Append("<td>" + row["po_no"] + "</td>");
            strReport.Append("<td>" + row["StyleNo"] + "</td>");
            strReport.Append("<td>" + row["Name"] + "</td>");
            strReport.Append("<td>" + row["Expr1"] + "</td>");
            strReport.Append("<td>" + row["Process"] + "</td>");
            strReport.Append("<td style='text-align:right'>" + row["Qty_Issue"] + "</td>");
            strReport.Append("<td>" + row["UNITS"] + "</td>");
            if (ReportType == "2")
            {
                strReport.Append("<td>" + row["SNAME"] + "</td>");
                strReport.Append("<td>" + row["LSize"] + "</td>");
                strReport.Append("<td>" + row["Width"] + "</td>");
            }
            strReport.Append("<td>" + row["status"] + "</td>");

            strReport.Append("<td>" + row["Remark"] + "</td>");

            strReport.Append("</tr>");
        }

        strReport.Append("</tbody>");
        strReport.Append("</table>");


        HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
        HttpContext.Current.Response.Write(strReport.ToString());
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();

    }

    public void Export_AccessoryStatus(DataSet ds)
    {
        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=AccessoryStatus.xls");
        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

        StringBuilder strReport = new StringBuilder();
        // strReport.Append(@"<style> .textmode { mso-number-format:\@; } </style>");
        strReport.Append("<table  style='font-size:12px; border-collapse: collapse;' border='1' cellspacing=0; width='100%'  >");
     //   strReport.Append("<thead>");

        strReport.Append("<tr style='background-color: #c0c0c0;font-weight: bold;' >");

        strReport.Append("<td  width='10%'  >BUYER <br/><br/> BRAND</td>");
        strReport.Append("<td  width='10%' >STYLE #</td>");

        strReport.Append("<td  width='10%' >DESC</td>");
        strReport.Append("<td  width='10%' >PO# <br/><br/> ExCountry Date </td>");

        strReport.Append("<td  width='10%' >Order QTY. <br/><br/> FOB </td>");


        strReport.Append("<td  width='50%' >Accessory Status</td>");
        strReport.Append("</tr>");

        //strReport.Append("</thead>");

        //strReport.Append("<tbody>");
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            strReport.Append("<tr>");
            //   strReport.Append("<td>" + row["NDC"] + "</td>");
            //   strReport.Append("<td> </td>");

            if (row["Group_Row"].ToString() == "1")
            {
                strReport.Append("<td width='10%' rowspan=" + row["Group_Cnt"].ToString() + ">" + row["BuyerName"] + "<br/><br/>" + row["Brand"] + "</td>");
                strReport.Append("<td width='10%' style='vertical-align: middle;' rowspan=" + row["Group_Cnt"].ToString() + " >" + row["STYLENO"] + "</td>");
                strReport.Append("<td width='10%' rowspan=" + row["Group_Cnt"].ToString() + ">" + row["DESCRIPTION"] + "</td>");

            }


            strReport.Append("<td width='10%' class='textmode' style='text-align:left;' >" + row["PONUMBER"] + "<br/><br/>" + row["ExCountry"] + "</td>");

            strReport.Append("<td width='10%' style='text-align:right;'>" + row["QUANTITY"] + "<br/><br/>" + row["ord_rate"] + " " + row["Currency_Type"] + "</td>");
          //  strReport.Append("<td>" + row["ord_rate"] + "<br/><br/>" + row["Currency_Type"] + "</td>");

            if (row["Group_row"].ToString() == "1")
            {
                strReport.Append("<td width='50%' rowspan='" + row["Group_Cnt"].ToString() + "' > ");
                DataView Dv = ds.Tables[1].DefaultView;
                Dv.RowFilter = " Key_number = '" + row["FR_KEY_NUMBER"].ToString() + "' ";
                if (Dv.Count != 0)
                {
                    strReport.Append("<table  style='font-size:10px; border-collapse: collapse;' border='1' cellspacing=0; width='100%'  >");
                    strReport.Append("<thead>");
                    strReport.Append("<tr style='background-color: #c0c0c0;font-weight: bold;'  >");
                    strReport.Append("<td>Accessory</td>");
                    strReport.Append("<td>Type</td>");
                    strReport.Append("<td>Colour</td>");
                    strReport.Append("<td>Req Date</td>");
                    strReport.Append("<td>Req Qty</td>");                    
                    strReport.Append("<td>PO Date</td>");
                    strReport.Append("<td>PO Qty</td>");
                    strReport.Append("<td>Rec Qty</td>");
                    strReport.Append("<td>Bal Qty</td>");
                    strReport.Append("<td>Supp Del. Date</td>");                    
                    strReport.Append("</tr>");
                    strReport.Append("</thead>");
                    strReport.Append("<tbody>");
                    foreach (DataRow row_Detail in Dv.ToTable().Rows)
                    {
                        strReport.Append("<tr>");
                        strReport.Append("<td style='vertical-align: middle;' >" + row_Detail["Accessory"] + "</td>");
                        strReport.Append("<td style='text-align:left;' >" + row_Detail["Type"] + " </td>");
                        strReport.Append("<td style='text-align:left;'  >" + row_Detail["Colour"] + "</td>");
                        strReport.Append("<td style='text-align:right;' >" + row_Detail["Req_Date"] + "</td>");
                        strReport.Append("<td style='text-align:right;' >" + row_Detail["Req_Qty"] + "</td>");
                        strReport.Append("<td style='text-align:right;' >" + row_Detail["PO_Date"] + "</td>");
                        strReport.Append("<td style='text-align:right;' >" + row_Detail["PO_Qty"] + "</td>");
                        strReport.Append("<td style='text-align:right;' >" + row_Detail["Rec_Qty"] + "</td>");
                        strReport.Append("<td style='text-align:right;' >" + row_Detail["BalQty"] + "</td>");
                        strReport.Append("<td style='text-align:right;' >" + row_Detail["Del_Date"] + "</td>");
                        strReport.Append("</tr>");
                    }
                    strReport.Append("</tbody>");
                    strReport.Append("</table>");
                }

                strReport.Append("</td>");
            }
            //}

            strReport.Append("</tr>");
        }

    //    strReport.Append("</tbody>");
        strReport.Append("</table>");

        //using (StringWriter sw = new StringWriter())
        //{
        //    using (HtmlTextWriter hw = new HtmlTextWriter(sw))
        //    {

        //            Document pdfDoc = new Document(PageSize.A2, 10f, 10f, 10f, 0f);
        //            HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
        //            PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
        //            pdfDoc.Open();
        //            //htmlparser.Add(strReport.ToString());
        //            pdfDoc.Add(strReport.ToString());
        //            pdfDoc.Close();
        //            Response.ContentType = "application/pdf";
        //            Response.AddHeader("content-disposition", "attachment;filename=HTMLExport.pdf");
        //            Response.Cache.SetCacheability(HttpCacheability.NoCache);
        //            Response.Write(pdfDoc);
        //            Response.End();



        //    }
        //}

        //HttpContext.Current.Response.ContentType = "application/pdf";
        //HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=AccessoryStatus.pdf");
        //HttpContext.Current.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        //StringWriter sw = new StringWriter();
        //sw.Write(strReport.ToString());
        //HtmlTextWriter hw = new HtmlTextWriter(sw);

        //StringReader sr = new StringReader(sw.ToString());
        ////  Document pdfDoc = new Document(PageSize.A4, 80f, 80f, -2f, 35f);
        //Document pdfDoc = new Document(PageSize.A4.Rotate(), 10f, 10f, 10f, 10f);
        //HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
        //PdfWriter writer = PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
        //pdfDoc.Open();
        //htmlparser.Parse(sr);
        //pdfDoc.Close();
        //HttpContext.Current.Response.Write(pdfDoc);
        //HttpContext.Current.Response.End();

        //HttpContext.Current.Response.Buffer = true;
        //HttpContext.Current.Response.ContentType = "application/pdf";
        //HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        //HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=FabricStatus.pdf");
        //HttpContext.Current.Response.Charset = "utf-8";
        //HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

        //HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
        //HttpContext.Current.Response.Write(strReport.ToString());
        //HttpContext.Current.Response.Write("</font>");
        //HttpContext.Current.Response.Flush();
        //HttpContext.Current.Response.End();

        HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
        HttpContext.Current.Response.Write(strReport.ToString());
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();
    }

    public void Export_FabricStatus(DataSet ds)
    {
        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=FabricStatus.xls");
        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

        StringBuilder strReport = new StringBuilder();
        strReport.Append(@"<style> .textmode { mso-number-format:\@; } </style>");
        strReport.Append("<table  style='font-size:16px; border-collapse: collapse;' border='1' cellspacing=0; width='100%'  >");
        strReport.Append("<thead>");
        strReport.Append("<tr style='background-color: #c0c0c0;font-weight: bold;' >");
        strReport.Append("<td>NDC MONTH</td>");
        strReport.Append("<td>Revised Window</td>");
        strReport.Append("<td>PO#</td>");
        strReport.Append("<td>STYLE #</td>");
        strReport.Append("<td>BUYER</td>");
        strReport.Append("<td>BRAND</td>");
        strReport.Append("<td>DESC</td>");
        strReport.Append("<td>COLOR DESC</td>");
        strReport.Append("<td>ExCountry Date</td>");
        strReport.Append("<td>NDC Date</td>");


        strReport.Append("<td>STYLING</td>");
        strReport.Append("<td>QUALITY</td>");
        strReport.Append("<td>Order QTY.</td>");
        strReport.Append("<td>FOB</td>");
        strReport.Append("<td>CURR.</td>");

        strReport.Append("<td>Fabric Status</td>");
        strReport.Append("<td>VENDOR ELC</td>");
        strReport.Append("<td>EARLY COMMIT</td>");

        strReport.Append("<td>1ST FIT SAMPLE SUBMISSION</td>");
        strReport.Append("<td>1ST FIT SAMPLE COMNTS/APRV</td>");
        strReport.Append("<td>2ND FIT SAMPLE SUBMISSION</td>");
        strReport.Append("<td>2ND FIT SAMPLE COMNTS/APRV</td>");
        strReport.Append("<td>PP SAMPLE APPROVAL</td>");
        strReport.Append("<td>GPT APPROVAL</td>");


        strReport.Append("</tr>");
        strReport.Append("</thead>");

        strReport.Append("<tbody>");
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            strReport.Append("<tr>");
            strReport.Append("<td>" + row["NDC"] + "</td>");
            strReport.Append("<td> </td>");
            strReport.Append("<td class='textmode' >" + row["PONUMBER"] + "</td>");
            if (row["Group_Row"].ToString() == "1")
            {
                strReport.Append("<td rowspan=" + row["Group_Cnt"].ToString() + " style='vertical-align: middle;'  >" + row["STYLENO"] + "</td>");
            }
            strReport.Append("<td>" + row["BuyerName"] + "</td>");
            strReport.Append("<td>" + row["Brand"] + "</td>");
            strReport.Append("<td>" + row["DESCRIPTION"] + "</td>");
            strReport.Append("<td>" + row["COLOUR_NAME"] + "</td>");
            strReport.Append("<td>" + row["ExCountry"] + "</td>");
            strReport.Append("<td>" + row["NDCDate"] + "</td>");
            strReport.Append("<td>" + row["DESCRIPTION"] + "</td>");
            if (row["QUALITY_Group_Row"].ToString() == "1")
            {
                strReport.Append("<td rowspan=" + row["QUALITY_Group_Cnt"].ToString() + " style='vertical-align: middle;' >" + row["QUALITY"] + "</td>");
            }
            strReport.Append("<td>" + row["QUANTITY"] + "</td>");
            strReport.Append("<td>" + row["ord_rate"] + "</td>");
            strReport.Append("<td>" + row["Currency_Type"] + "</td>");

            if (row["Group_Row"].ToString() == "1")
            {
                strReport.Append("<td rowspan=" + row["Group_Cnt"].ToString() + " >");
                DataView Dv = ds.Tables[1].DefaultView;
                Dv.RowFilter = " Key_number = '" + row["FR_KEY_NUMBER"].ToString() + "' ";
                if (Dv.Count != 0)
                {
                    strReport.Append("<table  style='font-size:16px; border-collapse: collapse;' border='1' cellspacing=0; width='100%'  >");
                    strReport.Append("<thead>");
                    strReport.Append("<tr  style='background-color: #c0c0c0;font-weight: bold;'  >");
                    strReport.Append("<td>FABRIC NAME</td>");
                    strReport.Append("<td>COLORWAY</td>");
                    strReport.Append("<td>FABRIC CODE</td>");
                    strReport.Append("<td>FABRIC TYPE</td>");
                    strReport.Append("<td>CUTTABLE WIDTH</td>");
                    strReport.Append("<td>AVG.</td>");
                    strReport.Append("<td>REQ. DATE</td>");
                    strReport.Append("<td>REQ. QTY</td>");
                    strReport.Append("<td>ORDER DATE</td>");
                    strReport.Append("<td>ORDER QTY</td>");
                    strReport.Append("<td>REC. QTY.</td>");
                    strReport.Append("<td>BAL QTY.</td>");
                    strReport.Append("<td>VENDOR</td>");
                    strReport.Append("</tr>");
                    strReport.Append("</thead>");
                    strReport.Append("<tbody>");
                    foreach (DataRow row_Detail in Dv.ToTable().Rows)
                    {
                        strReport.Append("<tr>");
                        if (row_Detail["Fabric_Group_Row"].ToString() == "1")
                        {
                            strReport.Append("<td rowspan=" + row_Detail["Fabric_Group_Cnt"].ToString() + " style='vertical-align: middle;' >" + row_Detail["Fabric"] + "</td>");
                        }
                        //strReport.Append("<td>" + row_Detail["Fabric"] + "</td>");
                        strReport.Append("<td>" + row_Detail["Colour"] + row_Detail["P_Print"] + " </td>");
                        strReport.Append("<td> </td>");
                        strReport.Append("<td>" + row_Detail["Process"] + "</td>");
                        strReport.Append("<td>" + row_Detail["Width"] + "</td>");
                        strReport.Append("<td>" + row_Detail["Cutting_Avg"] + "</td>");
                        strReport.Append("<td>" + row_Detail["Req_Date"] + "</td>");
                        strReport.Append("<td>" + row_Detail["Req_Qty"] + "</td>");
                        strReport.Append("<td>" + row_Detail["PO_Date"] + "</td>");
                        strReport.Append("<td>" + row_Detail["Ordered_Qty"] + "</td>");
                        strReport.Append("<td>" + row_Detail["Rec_Qty"] + "</td>");
                        strReport.Append("<td>" + row_Detail["Bal_Qty"] + "</td>");
                        //strReport.Append("<td>" + row_Detail["Vendor"] + "</td>");
                        if (row_Detail["F_Vendor_Group_Row"].ToString() == "1")
                        {
                            strReport.Append("<td rowspan=" + row_Detail["F_Vendor_Group_Cnt"].ToString() + " style='vertical-align: middle;' >" + row_Detail["Vendor"] + "</td>");
                        }
                        strReport.Append("</tr>");
                    }
                    strReport.Append("</tbody>");
                    strReport.Append("</table>");
                }

                strReport.Append("</td>");
            }
            strReport.Append("<td> </td>");
            strReport.Append("<td> </td>");

            strReport.Append("<td>" + row["1ST FIT SAMPLE SUBMISSION"] + "</td>");
            strReport.Append("<td>" + row["1ST FIT SAMPLE COMNTS/APRV"] + "</td>");
            strReport.Append("<td>" + row["2ND FIT SAMPLE SUBMISSION"] + "</td>");
            strReport.Append("<td>" + row["2ND FIT SAMPLE COMNTS/APRV"] + "</td>");
            strReport.Append("<td>" + row["PP SAMPLE APPROVAL"] + "</td>");
            strReport.Append("<td>" + row["GPT APPROVAL"] + "</td>");

            strReport.Append("</tr>");
        }

        strReport.Append("</tbody>");
        strReport.Append("</table>");


        HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
        HttpContext.Current.Response.Write(strReport.ToString());
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();

    }

    public void BindReport_Merchant()
    {
        try
        {
            string Login = Session["LoginName"].ToString();
            string Compcode = Request.QueryString["Compcode"].ToString();
            string FR_WISE = Request.QueryString["Group"].ToString();
            string Status = Request.QueryString["Status"].ToString();
            string Segment = Request.QueryString["Segment"].ToString();
            string DateFrom = Request.QueryString["DateFrom"].ToString();
            string DateTo = Request.QueryString["DateTo"].ToString();
            string Buyer = Request.QueryString["Buyer"].ToString();
            string Brand = (Request.QueryString["Brand"].ToString() == "" ? "0" : Request.QueryString["Brand"].ToString());
            string Style = Request.QueryString["Style"].ToString();
            string ProdPremises = Request.QueryString["ProdPremises"].ToString();
            string ProductionSummary = Request.QueryString["ProductionSummary"].ToString();
            string PageEJect = Request.QueryString["PageEJect"].ToString();
            string PrintColour = Request.QueryString["PrintColour"].ToString();
            string StyleStatus = Request.QueryString["StyleStatus"].ToString();

            string FabricStatus = "0";
            if (Request.QueryString["FabricStatus"] != null)
            {
                FabricStatus = Request.QueryString["FabricStatus"].ToString();
            }

            string str = "OL_BindMerchantReport '" + Compcode + "','" + FR_WISE + "','" + Status + "','" + Segment + "',";
            str += "'" + DateFrom + "','" + DateTo + "','" + Buyer + "','" + Brand + "','" + Style + "',";
            str += "'" + ProdPremises + "','" + ProductionSummary + "','" + PageEJect + "','" + PrintColour + "','" + StyleStatus + "'";

            if (FabricStatus == "1")
            {
                str = "Sp_FabricStatus '" + Compcode + "','" + FR_WISE + "','" + Status + "','" + Segment + "',";
                str += "'" + DateFrom + "','" + DateTo + "','" + Buyer + "','" + Brand + "','" + Style + "',";
                str += "'" + ProdPremises + "','" + ProductionSummary + "','" + PageEJect + "','" + PrintColour + "','" + StyleStatus + "'";
            }
            if (FabricStatus == "2")
            {
                str = "Sp_AccessoryMerchStatus '" + Compcode + "','" + FR_WISE + "','" + Status + "','" + Segment + "',";
                str += "'" + DateFrom + "','" + DateTo + "','" + Buyer + "','" + Brand + "','" + Style + "',";
                str += "'" + ProdPremises + "','" + ProductionSummary + "','" + PageEJect + "','" + PrintColour + "','" + StyleStatus + "'";
            }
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

            if (FabricStatus == "2")
            {
                Export_AccessoryStatus(ds);
            }
            else if (FabricStatus == "1")
            {
                Export_FabricStatus(ds);
            }
            else
            {
                ReportGen = new ReportDocument();
                string Status_Param = "";

                if (StyleStatus == "1")
                    Status_Param = "Only Un Shipped";
                //else if (ProdPremises != "")
                //    Status_Param = "Partial";
                else
                    Status_Param = "Complete";

                if (Status == "2")
                    Status_Param = "Cancelled";

                ReportGen.Load(Server.MapPath("TA_Merchant_Status_CLR_225_A4_SUMM.rpt"));
                ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                ReportGen.Subreports["BO_SUM.RPT"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                ReportGen.Subreports["BO.RPT"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                ReportGen.Subreports["FABRIC"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                ReportGen.Subreports["ACCESSORY"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
                ReportGen.Subreports["PROD_SUMM"].SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

                ///Main Table
                ReportGen.Database.Tables["Vw_Merchant_Status"].SetDataSource(ds.Tables[2]);
                ReportGen.Database.Tables["VW_Merchant_Status_Style_Count"].SetDataSource(ds.Tables[0]);
                ///
                //Sub reports1
                ReportGen.Subreports["BO_SUM.RPT"].Database.Tables["VW_Merchant_Status_Style_Details"].SetDataSource(ds.Tables[1]);
                //Sub reports2
                ReportGen.Subreports["BO.RPT"].Database.Tables["Vw_Merchant_Status"].SetDataSource(ds.Tables[2]);
                //  ReportGen.Subreports["BO.RPT"].Database.Tables["Vw_Merchant_Production"].SetDataSource(ds.Tables[2]);

                //Sub reports3
                ReportGen.Subreports["FABRIC"].Database.Tables["Vw_Merchant_Fabric"].SetDataSource(ds.Tables[3]);
                ReportGen.Subreports["FABRIC"].Database.Tables["Temp_Final_Merchant_Image_940"].SetDataSource(ds.Tables[6]);
                ///
                //Sub reports4
                ReportGen.Subreports["ACCESSORY"].Database.Tables["Vw_Merchant_Accessory"].SetDataSource(ds.Tables[4]);
                ///
                //Sub reports5
                ReportGen.Subreports["PROD_SUMM"].Database.Tables["Vw_Merchant_Status_ProdSummary"].SetDataSource(ds.Tables[5]);

                ReportGen.Subreports["ShipDetail"].Database.Tables["Vw_ShipDetail"].SetDataSource(ds.Tables[8]);

                ReportGen.SetParameterValue("Company", ds.Tables[7].Rows[0]["Company"].ToString());
              //  if (ProdPremises == "")
                {
                    ProdPremises = ds.Tables[7].Rows[0]["Premises"].ToString();
                }
                ReportGen.SetParameterValue("Premises", ProdPremises);
                ReportGen.SetParameterValue("Location", "");
                ReportGen.SetParameterValue("PrintBy", Login);
                ReportGen.SetParameterValue("Page_Eject", PageEJect);
                ReportGen.SetParameterValue("FR_WISE", FR_WISE);

                ReportGen.SetParameterValue("BCompCode", "", ReportGen.Subreports["BO.RPT"].Name.ToString());
                ReportGen.SetParameterValue("Status", Status_Param, ReportGen.Subreports["BO.RPT"].Name.ToString());
                ReportGen.SetParameterValue("Colour", PrintColour, ReportGen.Subreports["BO.RPT"].Name.ToString());

                ReportGen.SetParameterValue("pono_01", ProductionSummary, ReportGen.Subreports["PROD_SUMM"].Name.ToString());
                ConvertPDF();

            }


        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','MERCHANT STATUS REPORT')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);

        }

    }
    public void BindInvoiceReport(int ReportNo)
    {
        try
        {


            string LoginName = "";
            if (Session["LoginName"] != null)
                LoginName = Session["LoginName"].ToString();

            string CompanyUnit = "";
            if (Session["CompanyUnit"] != null)
                CompanyUnit = Session["CompanyUnit"].ToString();
            string CompanyName = "";
            if (Session["CompanyName"] != null)
                CompanyName = Session["CompanyName"].ToString();


            string Compcode = Request.QueryString["Compcode"].ToString();
            string Vendor = Request.QueryString["Vendor"].ToString();
            string Buyer = Request.QueryString["Buyer"].ToString();
            string DateFrom = Request.QueryString["DateFrom"].ToString();
            string DateTo = Request.QueryString["DateTo"].ToString();
            string ProcessType = Request.QueryString["ProcessType"].ToString();
            string ReportType = Request.QueryString["ReportType"].ToString();
            string DateType = Request.QueryString["DateType"].ToString();
            string Mattype = Request.QueryString["Mattype"].ToString();
            string str = "", Pendingstr = "", FilterDate = "";

            string minLavel = DateTime.Now.ToString(), maxLavel = DateTime.Now.ToString();

            str = "	Declare @StartFDate datetime = '01-01-1990' ";
            str += "   if exists(Select * from Reports_Control where Report_Type ='Invoice Bill Passing' and Active = 1) ";
            str += "   begin ";
            str += "       Select @StartFDate=FromDate from Reports_Control where Report_Type ='Invoice Bill Passing' and Active = 1	  ";
            str += "   end";
            str += "   Select @StartFDate";
            string StartFDate = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

            if (Mattype == "F")
                str = "Select * from grnfabInv  where (Compcode in(select item from dbo.split('" + Compcode + "' ,',')) or '" + Compcode + "' = '') and convert(date,Grn_dt,106)>='" + StartFDate + "' ";
            else if (Mattype == "A")
                str = "Select * from grnAccInv  where (Compcode in(select item from dbo.split('" + Compcode + "' ,',')) or '" + Compcode + "' = '') and convert(date,Grn_dt,106)>='" + StartFDate + "' ";

            if (DateFrom != "")
            {
                if (ReportType == "0" || ReportType == "3")
                    str += " and convert(date,Grn_dt,106)>='" + DateFrom + "' AND convert(date,Grn_dt,106)<= '" + DateTo + "' ";
                else if (ReportType == "1")
                    str += " and convert(date,Passdt,106)>='" + DateFrom + "' AND convert(date,Passdt,106)<= '" + DateTo + "' ";
                else if (ReportType == "2" || ReportType == "6")
                {
                    if (DateType == "1" || DateType == "")
                        str += " and convert(date,Grn_dt,106)>='" + DateFrom + "' AND convert(date,Grn_dt,106)<= '" + DateTo + "' ";
                    else if (DateType == "0")
                        str += " and convert(date,Invoice_dt,106) >='" + DateFrom + "' AND convert(date,Invoice_dt,106)<= '" + DateTo + "' ";
                    else if (DateType == "2")
                        str += " and convert(date,GeDate,106) >='" + DateFrom + "' AND convert(date,GeDate,106) <= '" + DateTo + "' ";
                }
            }

            if (Vendor != "" && Vendor != "0")
            {
                str += " and Vendor='" + Vendor + "'  ";
            }

            if (Buyer != "" && Buyer != "0")
            {
                str += " and BuyerId='" + Buyer + "'  ";
            }

            if (ProcessType != "Both")
            {
                if (ProcessType == "Grey")
                    str += " and Process='Grey'";
                else
                    str += " and Process<>'Grey'";
            }

            if (ReportType == "1")
                str += " and PassDt is not NULL";
            else if (ReportType == "2")
            {
                str += " and PassDt is  NULL";
                str += " and isnull(Invoice_No,'')<>''";
            }
            else if (ReportType == "3")
                str += " and isnull(Invoice_No,'')=''";
            else if (ReportType == "6")
                str += " and PassDt is not NULL and isnull(Tc,'')=''";


            if (Compcode == "")
            {
                str += " select 'Richa Group' COMPANY,'' Address1  ";
            }
            else
            {
                str += " select C.COMPANY,P.Address1  from Premises P";
                str += " Left Join Company C on P.Companyid=C.id ";
                str += " where P.COmpcode in(select item from dbo.split('" + Compcode + "',','))";
            }


            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            ReportGen = new ReportDocument();

            if (ds.Tables[0].Rows.Count > 0)
            {

                minLavel = DateFrom;// Convert.ToDateTime(ds.Tables[0].Compute("min([Grn_dt])", string.Empty)).ToString("dd-MMM-yyyy");
                maxLavel = DateTo;// Convert.ToDateTime(ds.Tables[0].Compute("max([Grn_dt])", string.Empty)).ToString("dd-MMM-yyyy");
            }

            string RemarksFlag = "";

            if (ReportType == "0")
                Pendingstr = "Summary of Bills";
            else if (ReportType == "1")
                Pendingstr = "Summary of Passed Bills";
            else if (ReportType == "2")
            {
                Pendingstr = "Summary of Bills To Be Passed";
                RemarksFlag = "Y";
            }
            else if (ReportType == "3")
                Pendingstr = "Summary of Bills To Be Receive in Store";
            else if (ReportType == "4")
                Pendingstr = "Summary of Passed Bills";
            else if (ReportType == "5")
                Pendingstr = "Summary of Passed Bills";
            else if (ReportType == "6")
                Pendingstr = "Summary of Bills To Be Entered In Accounts";

            if (ReportType == "0" || ReportType == "3")
                FilterDate = "GRN Date ";
            else if (ReportType == "1")
                FilterDate = "Pass Date ";
            else if (ReportType == "2" || ReportType == "6")
            {
                if (DateType == "0")
                    FilterDate = "Invoice Date ";
                else if (DateType == "2")
                    FilterDate = "Gate Entry Date ";
                else
                    FilterDate = "GRN Date ";
            }

            if (Mattype == "F")
                ReportGen.Load(Server.MapPath("fabbillprint_Summ.rpt"));
            else
                ReportGen.Load(Server.MapPath("accbillprint_Summ_L.rpt"));

            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            ///Main Table
            ReportGen.Database.Tables[0].SetDataSource(ds.Tables[0]);
            ReportGen.SetParameterValue("tod1", minLavel);
            ReportGen.SetParameterValue("tod2", maxLavel);
            ReportGen.SetParameterValue("Party", "");
            ReportGen.SetParameterValue("Pending", Pendingstr);
            ReportGen.SetParameterValue("PrintBy", LoginName);
            ReportGen.SetParameterValue("Location", "");
            if (ds.Tables[1].Rows.Count > 1)
            {
                ReportGen.SetParameterValue("Company", CompanyName);
                ReportGen.SetParameterValue("Premises", CompanyUnit);
            }
            else
            {
                ReportGen.SetParameterValue("Company", ds.Tables[1].Rows[0]["COMPANY"].ToString());
                ReportGen.SetParameterValue("Premises", ds.Tables[1].Rows[0]["Address1"].ToString());
            }
            ReportGen.SetParameterValue("Remarks", RemarksFlag);
            ReportGen.SetParameterValue("FilterDate", FilterDate);

            if (Mattype == "A")
            {
                ReportGen.SetParameterValue("Purchase", "N");
                ReportGen.SummaryInfo.ReportTitle = "Accessory Bill Status";
            }

            ConvertPDF();

        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','Invoice Report')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);

        }

    }
    public void BindOrderIssueReceving(int ReportNo)
    {
        try
        {


            string LoginName = "";
            if (Session["LoginName"] != null)
                LoginName = Session["LoginName"].ToString();

            string CompanyUnit = "", Address = "";
            if (Session["CompanyUnit"] != null)
                CompanyUnit = Session["CompanyUnit"].ToString();
            string CompanyName = "";
            if (Session["CompanyName"] != null)
                CompanyName = Session["CompanyName"].ToString();


            string Compcode = Request.QueryString["Compcode"].ToString();
            string OrderNo = Request.QueryString["OrderNo"].ToString();
            string FabricType = Request.QueryString["FabricType"].ToString();
            string ReportType = Request.QueryString["ReportType"].ToString();
            string Mattype = Request.QueryString["Mattype"].ToString();
            string RptDetailSummary = "0";
            RptDetailSummary = Request.QueryString["RepDetailSummary"].ToString();

            string RPTseparate = "0";
            RPTseparate = Request.QueryString["Seprate"].ToString();
            string KeyNo = "";
            if (Request.QueryString["KeyNo"] != null)
                KeyNo = Request.QueryString["KeyNo"].ToString();

            string str = "";

            string minLavel = DateTime.Now.ToString(), maxLavel = DateTime.Now.ToString();

            str = "OL_BindOrderRec_Issue '" + OrderNo + "','" + Compcode + "','" + FabricType + "'";
            str += ",'" + ReportType + "','" + Mattype + "','" + KeyNo + "'";

            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            Address = ds.Tables[1].Rows[0]["Address1"].ToString();
            CompanyName = ds.Tables[1].Rows[0]["COMPANY"].ToString();

            ReportGen = new ReportDocument();
            if (RPTseparate == "0")
            {
                if (RptDetailSummary == "0")
                    ReportGen.Load(Server.MapPath("OrderWiseRecIssue.rpt"));
                else if (RptDetailSummary == "1")
                    ReportGen.Load(Server.MapPath("OrderWiseRecIssue_New.rpt"));
            }
            else
            {
                if (ReportType == "1")
                {
                    ReportGen.Load(Server.MapPath("OrderWiseRec.rpt"));
                }
                else if (ReportType == "2")
                {
                    ReportGen.Load(Server.MapPath("OrderWiseIssue.rpt"));
                }
            }



            ReportGen.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);
            ///Main Table


            if (RPTseparate == "0")
            {
                ReportGen.Database.Tables[0].SetDataSource(ds.Tables[0]);

                if (RptDetailSummary == "0")
                {

                    ReportGen.SetParameterValue("Company", CompanyName);
                    ReportGen.SetParameterValue("Address", Address);
                    ReportGen.SetParameterValue("PrintBy", LoginName);
                }
                else if (RptDetailSummary == "1")
                {
                    ReportGen.Subreports["GREY.rpt"].Database.Tables[0].SetDataSource(ds.Tables[0]);
                    ReportGen.Subreports["PROCESS.rpt"].Database.Tables[0].SetDataSource(ds.Tables[0]);
                    ReportGen.Subreports["PROCESS.rpt"].Database.Tables[1].SetDataSource(ds.Tables[2]);

                    ReportGen.SetParameterValue("Company", CompanyName);
                    ReportGen.SetParameterValue("Address", Address);
                    ReportGen.SetParameterValue("PrintBy", LoginName);
                    ReportGen.SetParameterValue("ReportPath", "");
                }
            }
            else
            {
                ReportGen.Database.Tables[0].SetDataSource(ds.Tables[0]);
                ReportGen.SetParameterValue("Company", CompanyName);
                ReportGen.SetParameterValue("Address", Address);
                ReportGen.SetParameterValue("PrintBy", LoginName);

            }


            ConvertPDF();

        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','Invoice Report')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);

        }

    }
    public void ConvertPDF()
    {
        #region Report Print Part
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

        #endregion
    }
}
