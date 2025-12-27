using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using GIMS.Models;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_DailyFinishing_Report : System.Web.UI.Page
{
    ReportDocument TPTDoc = new ReportDocument();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindReport();
        }
    }

    public void BindReport()
    {
        try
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
                string CompName = Session["CompanyName"].ToString();
                string CookieConnection = Session["CookieConnection"].ToString();
                string url = Reportportno + Request.RawUrl + "&Login=" + Login + "&CompName=" + CompName.Replace("&", "*") + "&CookieConnection=" + CookieConnection;
                Response.Redirect(url, false);        //write redirect
                Context.ApplicationInstance.CompleteRequest(); 
            }

            string FDate = Request.QueryString["FDate"].ToString();
            string TDate = Request.QueryString["TDate"].ToString();


            string ReportType = "0";
            if (Request.QueryString["ReportType"] != null)
                ReportType = Request.QueryString["ReportType"].ToString();

            string LoginName = "";
            if (Session["LoginName"] != null)
                LoginName = Session["LoginName"].ToString();

            string CompanyUnit = "";
            if (Session["CompanyUnit"] != null)
                CompanyUnit = Session["CompanyUnit"].ToString();
            string CompanyName = "";
            if (Session["CompanyName"] != null)
                CompanyName = Session["CompanyName"].ToString();


            DataSet ds = GetData(ReportType);

            Session["ReportDocument"] = ds.Tables[0];

            TPTDoc = new ReportDocument();

            if (ReportType == "0")
            {
                if (Request.QueryString["Export"] == null)
                    TPTDoc.Load(Server.MapPath("FinishingReport.rpt"));

                if (Request.QueryString["Export"] != null)
                {
                    CreateExcelMonthlyfinData(ds);
                    return;
                }
            }

            else if (ReportType == "1")
            {
                if (Request.QueryString["Export"] == null)
                    TPTDoc.Load(Server.MapPath("WashingReport.rpt"));

                if (Request.QueryString["Export"] != null)
                {
                    CreateExcelMonthlyWashingData(ds);
                    return;
                }
            }
            else if (ReportType == "2")
            {
                if (Request.QueryString["Export"] == null)
                    TPTDoc.Load(Server.MapPath("CUTTINGSTATUSFIX_UD_new3.rpt"));

                if (Request.QueryString["Export"] != null)
                {
                    CreateCuttingStatus(ds);
                    return;
                }

            }

            else if (ReportType == "3")
            {
                if (Request.QueryString["Export"] == null)
                    TPTDoc.Load(Server.MapPath("prdchecklistsh.rpt"));
                if (Request.QueryString["Export"] != null)
                {
                    CreateExcelMonthlyCheckListData(ds);
                    return;
                }

            }

            else if (ReportType == "4")
            {
                TPTDoc.Load(Server.MapPath("Shipped_MonthWise.rpt"));
            }

            if (Request.QueryString["Export"] != null && ReportType == "4")
            {
                CreateExcelMonthlyShipData(ds);
            }

            else if (ReportType == "6")
            {
                if (Request.QueryString["Export"] == null)
                    TPTDoc.Load(Server.MapPath("Shipped_Summary.rpt"));
                if (Request.QueryString["Export"] != null)
                {
                    CreateStyleWiseShipmCheckListData(ds);
                    return;
                }

            }

            else if (ReportType == "9")
            {
                if (Request.QueryString["Export"] == null)
                    TPTDoc.Load(Server.MapPath("ShipmentSummary.rpt"));
            }

            else if (ReportType == "7")
            {
                if (Request.QueryString["Export"] == null)
                    TPTDoc.Load(Server.MapPath("PackingReport.rpt"));
                if (Request.QueryString["Export"] != null)
                {
                    CreateExcelDailyPackingData(ds);
                    return;
                }

            }

            else if (ReportType == "8")  //Fabricator Status Report
            {
                if (Request.QueryString["Export"] == null)
                    TPTDoc.Load(Server.MapPath("FabricatorStatus2.rpt"));

                //  TPTDoc.Load(Server.MapPath("FabricatorStatus.rpt"));

                if (Request.QueryString["Export"] != null)
                {
                    CreateExcelFabricatorStatusData(ds);
                    return;
                }

            }

            if (ReportType != "8")
            {
                TPTDoc.Database.Tables[0].SetDataSource(ds.Tables[0]);
            }

            if (ReportType == "8")
            {
                TPTDoc.Database.Tables[0].SetDataSource(ds.Tables[0]);
                TPTDoc.Database.Tables[1].SetDataSource(ds.Tables[3]);

                TPTDoc.Subreports["f"].Database.Tables[0].SetDataSource(ds.Tables[2]);
                TPTDoc.Subreports["h"].Database.Tables[0].SetDataSource(ds.Tables[3]);
            }


            string DBServer = ConfigurationManager.AppSettings["DBServer"].ToString();
            string DBName = ConfigurationManager.AppSettings["DBName"].ToString();
            string DBUser = ConfigurationManager.AppSettings["DBUser"].ToString();
            string DBPassword = ConfigurationManager.AppSettings["DBPassword"].ToString();

            TPTDoc.SetDatabaseLogon(DBUser, DBPassword, DBServer, DBName);

            Session["InRept"] = TPTDoc;

            //  CrystalReportViewer2.ReportSource = TPTDoc;
            General.CreateReportLog(TPTDoc.FileName);

            if (ReportType == "0")
            {
                TPTDoc.SetParameterValue("PrintedBy", LoginName);
                TPTDoc.SetParameterValue("ReportDate", FDate);

            }
            else if (ReportType == "1")
            {
                //'WASHING ORDER','Washing Received','Dispatch Order','Re-Washing Order','Re-Washing Received'

                TPTDoc.SetParameterValue("P1", "WASHING ORDER");
                TPTDoc.SetParameterValue("P2", "Washing Received");
                TPTDoc.SetParameterValue("P3", "Dispatch Order");
                TPTDoc.SetParameterValue("P4", "Re-Washing Order");
                TPTDoc.SetParameterValue("P5", "Re-Washing Order");
                TPTDoc.SetParameterValue("P6", "Re-Washing Received");
                TPTDoc.SetParameterValue("tod", FDate);
                TPTDoc.SetParameterValue("GPTYPE", "Style/Item/Colour/Print");
                TPTDoc.SetParameterValue("company", ds.Tables[1].Rows[0]["Company"].ToString());
                TPTDoc.SetParameterValue("Premises", ds.Tables[1].Rows[0]["Premises"].ToString());
                TPTDoc.SetParameterValue("FrParty", "");
                TPTDoc.SetParameterValue("Location", "");
                TPTDoc.SetParameterValue("PrintBy", LoginName);
                TPTDoc.SetParameterValue("D_TYPE", "");
                TPTDoc.SummaryInfo.ReportTitle = "Daily Washing Report";
            }

            else if (ReportType == "2")
            {
                TPTDoc.SetParameterValue("tod", FDate);
                TPTDoc.SetParameterValue("GPTYPE", "Style/Item/Colour/Print");
                TPTDoc.SetParameterValue("company", ds.Tables[1].Rows[0]["Company"].ToString());
                TPTDoc.SetParameterValue("PrintBy", LoginName);
                TPTDoc.SetParameterValue("Premises", ds.Tables[1].Rows[0]["Premises"].ToString());
                TPTDoc.SummaryInfo.ReportTitle = "CUTTING STATUS REPORT";

            }

            else if (ReportType == "3")
            {
                TPTDoc.SetParameterValue("eject", "0");
                //   TPTDoc.SetParameterValue("MAX_DATE", "");
                TPTDoc.SetParameterValue("tod1", FDate);
                TPTDoc.SetParameterValue("tod2", TDate);
                TPTDoc.SetParameterValue("company", ds.Tables[1].Rows[0]["Company"].ToString());
                TPTDoc.SetParameterValue("Premises", "");// ds.Tables[1].Rows[0]["Premises"].ToString());
                TPTDoc.SetParameterValue("ChallanWise", "Order");
                TPTDoc.SetParameterValue("PrintBy", LoginName);
                TPTDoc.SetParameterValue("Location", "");
                TPTDoc.SetParameterValue("FacType", "");
                TPTDoc.SetParameterValue("RptType", "S");

                TPTDoc.SummaryInfo.ReportTitle = "SHIPMENT CHECKLIST";

            }

            else if (ReportType == "4")
            {
                TPTDoc.SetParameterValue("fromDate", FDate);
                TPTDoc.SetParameterValue("toDate", TDate);
                TPTDoc.SetParameterValue("company", ds.Tables[1].Rows[0]["Company"].ToString());
                TPTDoc.SetParameterValue("Premises", ds.Tables[1].Rows[0]["Premises"].ToString());
                TPTDoc.SetParameterValue("PrintBy", LoginName);
                TPTDoc.SetParameterValue("Location", "");
                TPTDoc.SetParameterValue("RptType", "Shipment");

            }
            else if (ReportType == "6")
            {
                TPTDoc.SetParameterValue("fromDate", FDate);
                TPTDoc.SetParameterValue("toDate", TDate);
                TPTDoc.SetParameterValue("company", ds.Tables[1].Rows[0]["Company"].ToString());
                TPTDoc.SetParameterValue("Premises", ds.Tables[1].Rows[0]["Premises"].ToString());
                TPTDoc.SetParameterValue("PrintBy", LoginName);
                TPTDoc.SetParameterValue("Location", "");
                TPTDoc.SetParameterValue("RptType", "Shipment");

            }
            else if (ReportType == "9")
            {
                TPTDoc.SetParameterValue("company", ds.Tables[1].Rows[0]["Company"].ToString());
                TPTDoc.SetParameterValue("Premises", ds.Tables[1].Rows[0]["Premises"].ToString());
                TPTDoc.SetParameterValue("PrintBy", LoginName);
                TPTDoc.SetParameterValue("Location", "");
                TPTDoc.SetParameterValue("fromDate", FDate);
                TPTDoc.SetParameterValue("toDate", TDate);
                TPTDoc.SetParameterValue("TOD", FDate);

            }

            else if (ReportType == "7")
            {
                TPTDoc.SetParameterValue("tod", FDate);
                TPTDoc.SetParameterValue("GPTYPE", "Style/Item/Colour/Print");
                TPTDoc.SetParameterValue("company", ds.Tables[1].Rows[0]["Company"].ToString());
                TPTDoc.SetParameterValue("Premises", "");// ds.Tables[1].Rows[0]["Premises"].ToString());
                TPTDoc.SetParameterValue("FrParty", "");
                TPTDoc.SetParameterValue("Location", "");
                TPTDoc.SetParameterValue("PrintBy", LoginName);
                TPTDoc.SummaryInfo.ReportTitle = "Daily Packing Report";
            }

            else if (ReportType == "8")
            {
                TPTDoc.SetParameterValue("Company", ds.Tables[4].Rows[0]["Company"].ToString());
                TPTDoc.SetParameterValue("Premises", ds.Tables[4].Rows[0]["Premises"].ToString());
                TPTDoc.SetParameterValue("tod", FDate);
                TPTDoc.SetParameterValue("AliasName", "Y");
                TPTDoc.SetParameterValue("PrintBy", LoginName);
                TPTDoc.SetParameterValue("Location", "");
                TPTDoc.SetParameterValue("Address", ds.Tables[4].Rows[0]["Address1"].ToString());
                TPTDoc.SetParameterValue("S_ALIAS", "");
                TPTDoc.SetParameterValue("PARTY_GROUP", "");
                TPTDoc.SetParameterValue("buyer_alias", "");
                TPTDoc.SetParameterValue("rpt_type", "");
                TPTDoc.SummaryInfo.ReportTitle = "Fabricator Report";

                TPTDoc.SetParameterValue("rpt_type_f", "", TPTDoc.Subreports[0].Name.ToString());
                TPTDoc.SetParameterValue("rpt_type_h", "", TPTDoc.Subreports[1].Name.ToString());
            }


            // if (Request.QueryString["Export"] == null)
            //    TPTDoc.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");


            if (Request.QueryString["Export"] != null)
            {
                //TPTDoc.ExportToHttpResponse(ExportFormatType.Excel, System.Web.HttpContext.Current.Response, false, "CrReport");
                System.IO.Stream oStream = null;
                byte[] byteArray = null;
                oStream = TPTDoc.ExportToStream(ExportFormatType.Excel);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                Response.ClearContent();
                Response.ClearHeaders();
                Response.ContentType = "application/Excel";
                Response.BinaryWrite(byteArray);
                Response.Flush();
                Response.Close();
                //TPTDoc.Close();
                //TPTDoc.Dispose();
            }
            else
            {
                //  TPTDoc.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");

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
               // Response.Close();
                //TPTDoc.Close();
                //TPTDoc.Dispose();
            }

        }
        catch (Exception e)
        {
            string error = "insert into ErrorLog(DTTM,Msg,Report) values(getdate(),'" + e.Message + "','MIS Report')";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, error);

        }
        finally
        {
            TPTDoc.Close();
            TPTDoc.Dispose();
        }
        //TPTDoc.Close();
        //TPTDoc.Dispose();
        //GC.Collect();
        ////  CrystalReportSource1.ReportDocument = null;
        //GC.WaitForPendingFinalizers();

    }

    void CreateCuttingStatus(DataSet ds)
    {

        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=MonthlyCuttingStatusRep.xls");
        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

        //sets font

        string FDate = Request.QueryString["FDate"].ToString();
        string TDate = Request.QueryString["TDate"].ToString();

        string str = "<table style='font-size:16px; border-collapse: collapse;' border='1' cellspacing=0; width='100%' > <tr> <td style='font-size:20px;'";
        str += " colspan=25><Strong>   <Center> Cutting Status  Report Date " + FDate + "  </Center> </Strong>  </td> </tr>";

        str += " <tr style='background-color:silver'>  ";
        str += "<td rowspan='3' style='font-weight:bold;text-align:left;vertical-align:top'> Buyer<br/> Fabric Description  </td>";
        str += "<td rowspan='3' style='font-weight:bold;text-align:left;vertical-align:top'> Style No <br/> Item  </td>";
        str += "<td rowspan='3' style='font-weight:bold;text-align:left;vertical-align:top'> Buyer <br/> Order <br/> Qty </td>";
        str += "<td rowspan='3' style='font-weight:bold;text-align:right;vertical-align:top'> Cutting <br/> Order <br/> Qty  </td>";

        str += "<td  colspan='2' style='font-weight:bold;text-align:center;vertical-align:top''>  Cutting  </td>";
        str += "<td  colspan='2' style='font-weight:bold;text-align:center;vertical-align:top''> Emb. Issue  </td>";
        str += "<td  colspan='2' style='font-weight:bold;text-align:center;vertical-align:top'> Recvd. From  </td>";
        str += "<td  colspan='2' style='font-weight:bold;text-align:center;vertical-align:top'> Cutting Issue  </td>";

        str += "<td colspan='10' style='font-weight:bold;text-align:right;vertical-align:top'>  </td>";
        str += "<td rowspan='3'  style='font-weight:bold;text-align:right;vertical-align:top'> Stock </td>";
        str += "<td rowspan='3'  style='font-weight:bold;text-align:right;vertical-align:top'> Rem. </td>";
        str += "</tr>";


        str += " <tr style='background-color:silver'>  ";

        str += "<td rowspan='2'  style='font-weight:bold;text-align:right;vertical-align:top'> Today  </td>";
        str += "<td rowspan='2'  style='font-weight:bold;text-align:right;vertical-align:top'> Total </td>";

        str += "<td rowspan='2'  style='font-weight:bold;text-align:right;vertical-align:top'> Today  </td>";
        str += "<td rowspan='2'  style='font-weight:bold;text-align:right;vertical-align:top'> Total </td>";

        str += "<td rowspan='2'  style='font-weight:bold;text-align:right;vertical-align:top'> Today  </td>";
        str += "<td rowspan='2'  style='font-weight:bold;text-align:right;vertical-align:top'> Total </td>";

        str += "<td rowspan='2'  style='font-weight:bold;text-align:right;vertical-align:top'> Today  </td>";
        str += "<td rowspan='2'  style='font-weight:bold;text-align:right;vertical-align:top'> Total </td>";
        //

        str += "<td colspan='2' style='font-weight:bold;text-align:center'>HEAD1</td>";
        str += "<td colspan='2' style='font-weight:bold;text-align:center'>HEAD2</td>";
        str += "<td colspan='2' style='font-weight:bold;text-align:center'>HEAD3</td>";
        str += "<td colspan='2' style='font-weight:bold;text-align:center'>HEAD4</td>";
        str += "<td colspan='2' style='font-weight:bold;text-align:center'>HEAD5</td>";

        str += "</tr>";


        str += " <tr style='background-color:silver'>  ";
        str += "<td style='font-weight:bold;text-align:right'> Today  </td>";
        str += "<td style='font-weight:bold;text-align:right'> Total </td>";

        str += "<td style='font-weight:bold;text-align:right'> Today  </td>";
        str += "<td style='font-weight:bold;text-align:right'> Total </td>";

        str += "<td style='font-weight:bold;text-align:right'> Today  </td>";
        str += "<td style='font-weight:bold;text-align:right'> Total </td>";

        str += "<td style='font-weight:bold;text-align:right'> Today  </td>";
        str += "<td style='font-weight:bold;text-align:right'> Total </td>";

        str += "<td style='font-weight:bold;text-align:right'> Today  </td>";
        str += "<td style='font-weight:bold;text-align:right'> Total </td>";


        str += "</tr>";

        double TotalCutToday = 0, TotalCutTotal = 0, TotalCutEmbToday = 0, TotalCutEmbTotal = 0, TotalCutEmbRecToday = 0, TotalCutEmbRecTotal = 0,
            TotalCutIssueToday = 0, TotalCutIssueTotal = 0, TotalFirstToday = 0, TotalFirstTotal = 0, TotalSecondToday = 0, TotalSecondTotal = 0,
            TotalThirdToday = 0, TotalThirdTotal = 0, TotalFourthToday = 0, TotalFourthTotal = 0, TotalFifthToday = 0, TotalFifthTotal = 0, TotalStock = 0;

        foreach (DataRow Row in ds.Tables[0].Rows)
        {
            if (Row["Head1"].ToString() != "")
                str = str.Replace("HEAD1", Row["Head1"].ToString());
            if (Row["Head2"].ToString() != "")
                str = str.Replace("HEAD2", Row["Head2"].ToString());
            if (Row["Head3"].ToString() != "")
                str = str.Replace("HEAD3", Row["Head3"].ToString());
            if (Row["Head4"].ToString() != "")
                str = str.Replace("HEAD4", Row["Head4"].ToString());
            if (Row["Head5"].ToString() != "")
                str = str.Replace("HEAD5", Row["Head5"].ToString());

            str += " <tr>  ";
            str += "<td style='font-weight:normal;text-align:left'> " + Row["Buyer"].ToString() + "<br/>" + Row["Fabric"].ToString() + " </td>";
            str += "<td style='font-weight:normal;text-align:left'> " + Row["StyleNo"].ToString() + "<br/>" + Row["DESCRIPTION"].ToString() + " </td>";
            str += "<td style='font-weight:normal;text-align:left'> " + Row["DESCRIPTION"].ToString() + " </td>";
            str += "<td style='font-weight:normal;text-align:right'> " + Row["BOQty"].ToString() + " </td>";
            str += "<td style='font-weight:normal;text-align:right'> " + Row["CutOrdQty"].ToString() + " </td>";

            float CutToday = float.Parse(Row["CutToday"].ToString() == "" ? "0" : Row["CutToday"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (CutToday == 0 ? "" : CutToday.ToString()) + " </td>";

            float CutTotal = float.Parse((Row["CutTotal"].ToString() == "" ? "0" : Row["CutTotal"].ToString()));
            str += "<td style='font-weight:normal;text-align:right'> " + (CutTotal == 0 ? "" : CutTotal.ToString()) + " </td>";

            float CutEmbToday = float.Parse((Row["CutEmbToday"].ToString() == "" ? "0" : Row["CutEmbToday"].ToString()));
            str += "<td style='font-weight:normal;text-align:right'> " + (CutEmbToday == 0 ? "" : CutEmbToday.ToString()) + " </td>";

            float CutEmbTotal = float.Parse((Row["CutEmbTotal"].ToString() == "" ? "0" : Row["CutEmbTotal"].ToString()));
            str += "<td style='font-weight:normal;text-align:right'> " + (CutEmbTotal == 0 ? "" : CutEmbTotal.ToString()) + " </td>";


            float CutEmbRecToday = float.Parse((Row["CutEmbRecToday"].ToString() == "" ? "0" : Row["CutEmbRecToday"].ToString()));
            str += "<td style='font-weight:normal;text-align:right'> " + (CutEmbRecToday == 0 ? "" : CutEmbRecToday.ToString()) + " </td>";

            float CutEmbRecTotal = float.Parse((Row["CutEmbRecTotal"].ToString() == "" ? "0" : Row["CutEmbRecTotal"].ToString()));
            str += "<td style='font-weight:normal;text-align:right'> " + (CutEmbRecTotal == 0 ? "" : CutEmbRecTotal.ToString()) + " </td>";

            float CutIssueToday = float.Parse((Row["CutIssueToday"].ToString() == "" ? "0" : Row["CutIssueToday"].ToString()));
            str += "<td style='font-weight:normal;text-align:right'> " + (CutIssueToday == 0 ? "" : CutIssueToday.ToString()) + " </td>";

            float CutIssueTotal = float.Parse((Row["CutIssueTotal"].ToString() == "" ? "0" : Row["CutIssueTotal"].ToString()));
            str += "<td style='font-weight:normal;text-align:right'> " + (CutIssueTotal == 0 ? "" : CutIssueTotal.ToString()) + " </td>";

            float FirstToday = float.Parse((Row["FirstToday"].ToString() == "" ? "0" : Row["FirstToday"].ToString()));
            str += "<td style='font-weight:normal;text-align:right'> " + (FirstToday == 0 ? "" : FirstToday.ToString()) + " </td>";

            float FirstTotal = float.Parse((Row["FirstTotal"].ToString() == "" ? "0" : Row["FirstTotal"].ToString()));
            str += "<td style='font-weight:normal;text-align:right'> " + (FirstTotal == 0 ? "" : FirstTotal.ToString()) + " </td>";

            float SecondToday = float.Parse((Row["SecondToday"].ToString() == "" ? "0" : Row["SecondToday"].ToString()));
            str += "<td style='font-weight:normal;text-align:right'> " + (SecondToday == 0 ? "" : SecondToday.ToString()) + " </td>";

            float SecondTotal = float.Parse((Row["SecondTotal"].ToString() == "" ? "0" : Row["SecondTotal"].ToString()));
            str += "<td style='font-weight:normal;text-align:right'> " + (SecondTotal == 0 ? "" : SecondTotal.ToString()) + " </td>";

            float ThirdToday = float.Parse((Row["ThirdToday"].ToString() == "" ? "0" : Row["ThirdToday"].ToString()));
            str += "<td style='font-weight:normal;text-align:right'> " + (ThirdToday == 0 ? "" : ThirdToday.ToString()) + " </td>";

            float ThirdTotal = float.Parse((Row["ThirdTotal"].ToString() == "" ? "0" : Row["ThirdTotal"].ToString()));
            str += "<td style='font-weight:normal;text-align:right'> " + (ThirdTotal == 0 ? "" : ThirdTotal.ToString()) + " </td>";

            float FourthToday = float.Parse((Row["FourthToday"].ToString() == "" ? "0" : Row["FourthToday"].ToString()));
            str += "<td style='font-weight:normal;text-align:right'> " + (FourthToday.ToString() == "0" ? "" : FourthToday.ToString()) + " </td>";

            float FourthTotal = float.Parse((Row["FourthTotal"].ToString() == "" ? "0" : Row["FourthTotal"].ToString()));
            str += "<td style='font-weight:normal;text-align:right'> " + (FourthTotal == 0 ? "" : FourthTotal.ToString()) + " </td>";


            float FifthToday = float.Parse((Row["FifthToday"].ToString() == "" ? "0" : Row["FifthToday"].ToString()));
            str += "<td style='font-weight:normal;text-align:right'> " + (FifthToday == 0 ? "" : FifthToday.ToString()) + " </td>";


            float FifthTotal = float.Parse((Row["FifthTotal"].ToString() == "" ? "0" : Row["FifthTotal"].ToString()));
            str += "<td style='font-weight:normal;text-align:right'> " + (FifthTotal == 0 ? "" : FifthTotal.ToString()) + " </td>";

            float Stock = float.Parse((Row["Stock"].ToString() == "" ? "0" : Row["Stock"].ToString()));
            str += "<td style='font-weight:normal;text-align:right'> " + (Stock == 0 ? "" : Stock.ToString()) + " </td>";

            str += "<td style='font-weight:normal;text-align:left'> " + Row["Remark"].ToString() + " </td>";

            str += "</tr>";

            TotalCutToday += CutToday;
            TotalCutTotal += CutTotal;
            TotalCutEmbToday += CutEmbToday;
            TotalCutEmbTotal += CutEmbTotal;
            TotalCutEmbRecToday += CutEmbRecToday;
            TotalCutEmbRecTotal += CutEmbRecTotal;
            TotalCutIssueToday += CutIssueToday;
            TotalCutIssueTotal += CutIssueTotal;
            TotalFirstToday += FirstToday;
            TotalFirstTotal += FirstTotal;
            TotalSecondToday += SecondToday;
            TotalSecondTotal += SecondTotal;
            TotalThirdToday += ThirdToday;
            TotalThirdTotal += ThirdTotal;
            TotalFourthToday += FourthToday;
            TotalFourthTotal += FourthTotal;
            TotalFifthToday += FifthToday;
            TotalFifthTotal += FifthTotal;
            TotalStock += Stock;
        }

        str += " <tr style='background-color:silver'>  ";
        str += "<td style='font-weight:bold;text-align:left'> Grand Total</td>";
        str += "<td style='font-weight:bold;text-align:left'> </td>";
        str += "<td style='font-weight:bold;text-align:left'> </td>";
        str += "<td style='font-weight:bold;text-align:right'> </td>";
        str += "<td style='font-weight:bold;text-align:right'></td>";


        str += "<td style='font-weight:bold;text-align:right'> " + (TotalCutToday == 0 ? "" : TotalCutToday.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalCutTotal == 0 ? "" : TotalCutTotal.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalCutEmbToday == 0 ? "" : TotalCutEmbToday.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalCutEmbTotal == 0 ? "" : TotalCutEmbTotal.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalCutEmbRecToday == 0 ? "" : TotalCutEmbRecToday.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalCutEmbRecTotal == 0 ? "" : TotalCutEmbRecTotal.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalCutIssueToday == 0 ? "" : TotalCutIssueToday.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalCutIssueTotal == 0 ? "" : TotalCutIssueTotal.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalFirstToday == 0 ? "" : TotalFirstToday.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalFirstTotal == 0 ? "" : TotalFirstTotal.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalSecondToday == 0 ? "" : TotalSecondToday.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalSecondTotal == 0 ? "" : TotalSecondTotal.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalThirdToday == 0 ? "" : TotalThirdToday.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalThirdTotal == 0 ? "" : TotalThirdTotal.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalFourthToday.ToString() == "0" ? "" : TotalFourthToday.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalFourthTotal == 0 ? "" : TotalFourthTotal.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalFifthToday == 0 ? "" : TotalFifthToday.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalFifthTotal == 0 ? "" : TotalFifthTotal.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalStock == 0 ? "" : TotalStock.ToString()) + " </td>";

        str += "<td style='font-weight:normal;text-align:left'> </td>";

        str += "</tr>";

        str += " </table> ";


        str = str.Replace("HEAD1", "");
        str = str.Replace("HEAD2", "");
        str = str.Replace("HEAD3", "");
        str = str.Replace("HEAD4", "");
        str = str.Replace("HEAD5", "");

        HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
        HttpContext.Current.Response.Write(str);
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();



    }

    void CreateExcelMonthlyfinData(DataSet ds)
    {

        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=MonthlyFinishingRep.xls");
        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

        //sets font

        string FDate = Request.QueryString["FDate"].ToString();
        string TDate = Request.QueryString["TDate"].ToString();

        string str = "<table style='font-size:16px; border-collapse: collapse;' border='1' cellspacing=0; width='100%' > <tr> <td style='font-size:20px;'";
        str += " colspan=13><Strong>   <Center> Daily Finishing Report Date " + FDate + "  </Center> </Strong>  </td> </tr>";

        str += " <tr>  ";
        str += "<td colspan='4' style='font-weight:bold;text-align:center'> Style Details  </td>";
        str += "<td colspan='2' style='font-weight:bold;text-align:center'> Receipt  </td>";
        str += "<td colspan='3' style='font-weight:bold;text-align:center'> Finished </td>";
        str += "<td colspan='2' style='font-weight:bold;text-align:center'> Dispatch  </td>";
        str += "<td rowspan='2' style='font-weight:bold;text-align:right'> Balance  </td>";
        str += "<td  rowspan='2' style='font-weight:bold;text-align:right'> Shipped  </td>";
        str += "</tr>";


        str += " <tr>  ";
        str += "<td style='font-weight:bold;text-align:left'> Buyer<br/>Fabric Desc.  </td>";
        str += "<td style='font-weight:bold;text-align:left'> Style No. </td>";
        str += "<td style='font-weight:bold;text-align:left'> Item  </td>";
        str += "<td style='font-weight:bold;text-align:right'> Buyer</br> Order  </td>";
        str += "<td style='font-weight:bold;text-align:right'> Today </td>";
        str += "<td style='font-weight:bold;text-align:right'> Total </td>";
        str += "<td style='font-weight:bold;text-align:right'> Previous </td>";
        str += "<td style='font-weight:bold;text-align:right'> Today  </td>";
        str += "<td style='font-weight:bold;text-align:right'> Total  </td>";
        str += "<td style='font-weight:bold;text-align:right'> Today </td>";
        str += "<td style='font-weight:bold;text-align:right'> Total </td>";
        str += "</tr>";

        double TotalTodayCut = 0, TotalTotalCut = 0, TotalPreRec = 0, TotalTodayRec = 0, TotalTotalRec = 0, TotalTodayDispatch = 0,
            TotalDispatch = 0, TotalBalance = 0, TotalShipped = 0;

        foreach (DataRow Row in ds.Tables[0].Rows)
        {
            str += " <tr>  ";
            str += "<td style='font-weight:normal;text-align:left'> " + Row["Buyer"].ToString() + "<br/>" + Row["Color"].ToString() + " </td>";
            str += "<td style='font-weight:normal;text-align:left'> " + Row["STYLENO"].ToString() + " </td>";
            str += "<td style='font-weight:normal;text-align:left'> " + Row["DESCRIPTION"].ToString() + " </td>";
            str += "<td style='font-weight:normal;text-align:right'> " + Row["QUANTITY"].ToString() + " </td>";

            float TodayCut = float.Parse(Row["TodayCut"].ToString() == "" ? "0" : Row["TodayCut"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (TodayCut == 0 ? "" : TodayCut.ToString()) + " </td>";

            float TotalCut = float.Parse(Row["TotalCut"].ToString() == "" ? "0" : Row["TotalCut"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (TotalCut == 0 ? "" : TotalCut.ToString()) + " </td>";

            float PreRec = float.Parse(Row["PreRec"].ToString() == "" ? "0" : Row["PreRec"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (PreRec == 0 ? "" : PreRec.ToString()) + " </td>";

            float TodayRec = float.Parse(Row["TodayRec"].ToString() == "" ? "0" : Row["TodayRec"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (TodayRec == 0 ? "" : TodayRec.ToString()) + " </td>";

            float TotalRec = float.Parse(Row["TotalRec"].ToString() == "" ? "0" : Row["TotalRec"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (TotalRec == 0 ? "" : TotalRec.ToString()) + " </td>";

            float TodayDispatch = float.Parse(Row["TodayDispatch"].ToString() == "" ? "0" : Row["TodayDispatch"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (TodayDispatch == 0 ? "" : TodayDispatch.ToString()) + " </td>";

            float Dispatch = float.Parse(Row["Dispatch"].ToString() == "" ? "0" : Row["Dispatch"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (Dispatch == 0 ? "" : Dispatch.ToString()) + " </td>";

            float Balance = float.Parse(Row["Balance"].ToString() == "" ? "0" : Row["Balance"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (Balance == 0 ? "" : Balance.ToString()) + " </td>";

            float Shipped = float.Parse(Row["Shipped"].ToString() == "" ? "0" : Row["Shipped"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (Shipped == 0 ? "" : Shipped.ToString()) + " </td>";

            str += "</tr>";

            TotalTodayCut += TodayCut;
            TotalTotalCut += TotalCut;
            TotalPreRec += PreRec;
            TotalTodayRec += TodayRec;
            TotalTotalRec += TotalRec;
            TotalTodayDispatch += TodayDispatch;
            TotalDispatch += Dispatch;
            TotalBalance += Balance;
            TotalShipped += Shipped;
        }

        str += " <tr style='background:silver'>  ";
        str += "<td style='font-weight:Bold;text-align:left'> Grand Total </td>";
        str += "<td style='font-weight:Bold;text-align:left'>  </td>";
        str += "<td style='font-weight:Bold;text-align:left'>  </td>";
        str += "<td style='font-weight:Bold;text-align:right'> </td>";
        str += "<td style='font-weight:Bold;text-align:right'> " + (TotalTodayCut == 0 ? "" : TotalTodayCut.ToString()) + " </td>";
        str += "<td style='font-weight:Bold;text-align:right'> " + (TotalTotalCut == 0 ? "" : TotalTotalCut.ToString()) + " </td>";
        str += "<td style='font-weight:Bold;text-align:right'> " + (TotalPreRec == 0 ? "" : TotalPreRec.ToString()) + " </td>";
        str += "<td style='font-weight:Bold;text-align:right'> " + (TotalTodayRec == 0 ? "" : TotalTodayRec.ToString()) + " </td>";
        str += "<td style='font-weight:Bold;text-align:right'> " + (TotalTotalRec == 0 ? "" : TotalTotalRec.ToString()) + " </td>";
        str += "<td style='font-weight:Bold;text-align:right'> " + (TotalTodayDispatch == 0 ? "" : TotalTodayDispatch.ToString()) + " </td>";
        str += "<td style='font-weight:Bold;text-align:right'> " + (TotalDispatch == 0 ? "" : TotalDispatch.ToString()) + " </td>";
        str += "<td style='font-weight:Bold;text-align:right'> " + (TotalBalance == 0 ? "" : TotalBalance.ToString()) + " </td>";
        str += "<td style='font-weight:Bold;text-align:right'> " + (TotalShipped == 0 ? "" : TotalShipped.ToString()) + " </td>";
        str += "</tr>";
        str += " </table> ";


        HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
        HttpContext.Current.Response.Write(str);
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();



    }
    void CreateExcelMonthlyWashingData(DataSet ds)
    {

        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=MonthlyWashingRep.xls");
        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

        //sets font

        string FDate = Request.QueryString["FDate"].ToString();
        string TDate = Request.QueryString["TDate"].ToString();

        string str = "<table style='font-size:16px; border-collapse: collapse;' border='1' cellspacing=0; width='100%' > <tr> <td style='font-size:20px;'";
        str += " colspan=21><Strong>   <Center> Daily Washing Report Date " + FDate + "  </Center> </Strong>  </td> </tr>";

        str += " <tr style='background-color:silver'>  ";
        str += "<td colspan='4' style='font-weight:bold;text-align:center'> Style Details  </td>";
        str += "<td colspan='3' style='font-weight:bold;text-align:center'> To Be Washed  </td>";
        str += "<td colspan='3' style='font-weight:bold;text-align:center'> Washed </td>";
        str += "<td colspan='2' style='font-weight:bold;text-align:center'> Dispatch  </td>";
        str += "<td colspan='3' style='font-weight:bold;text-align:right'> Re-Washing Issued  </td>";
        str += "<td colspan='3' style='font-weight:bold;text-align:right'> Re-Washing Received  </td>";
        str += "<td rowspan='2' style='font-weight:bold;text-align:right;vertical-align:top'> Re-Wash Balance  </td>";
        str += "<td rowspan='2' style='font-weight:bold;text-align:right;vertical-align:top'> Balance  </td>";
        str += "<td rowspan='2' style='font-weight:bold;text-align:right;vertical-align:top'> Remarks </td>";
        str += "</tr>";


        str += " <tr style='background-color:silver'>  ";

        str += "<td style='font-weight:bold;text-align:left'> Buyer<br/>Colour  </td>";
        str += "<td style='font-weight:bold;text-align:left'> Style No. </td>";
        str += "<td style='font-weight:bold;text-align:left'> Item  </td>";
        str += "<td style='font-weight:bold;text-align:right'> Order</br> Qty  </td>";

        str += "<td style='font-weight:bold;text-align:right'> Previous </td>";
        str += "<td style='font-weight:bold;text-align:right'> Today </td>";
        str += "<td style='font-weight:bold;text-align:right'> Total </td>";

        str += "<td style='font-weight:bold;text-align:right'> Previous  </td>";
        str += "<td style='font-weight:bold;text-align:right'> Today  </td>";
        str += "<td style='font-weight:bold;text-align:right'> Total </td>";

        str += "<td style='font-weight:bold;text-align:right'> Today  </td>";
        str += "<td style='font-weight:bold;text-align:right'> Total </td>";

        str += "<td style='font-weight:bold;text-align:right'> Previous  </td>";
        str += "<td style='font-weight:bold;text-align:right'> Today  </td>";
        str += "<td style='font-weight:bold;text-align:right'> Total </td>";

        str += "<td style='font-weight:bold;text-align:right'> Previous  </td>";
        str += "<td style='font-weight:bold;text-align:right'> Today  </td>";
        str += "<td style='font-weight:bold;text-align:right'> Total </td>";
        str += "</tr>";

        double TotalTobeWashedPre = 0, TotalTobeWashedtODAY = 0, TotalTobeWashedTotal = 0, TotalWashedPre = 0, TotalWashedtODAY = 0,
            TotalWashedTotal = 0, TotalDispatchTODAY = 0, TotalDispatchTotal = 0, TotalReWashIssPre = 0, TotalReWashIssToday = 0, TotalReWashIssTotal = 0,
            TotalReWashReceivePre = 0, TotalReWashReceiveToday = 0, TotalReWashReceiveTotal = 0, TotalReWashBalance = 0, TotalBalance = 0;
        foreach (DataRow Row in ds.Tables[0].Rows)
        {
            str += " <tr>  ";
            str += "<td style='font-weight:normal;text-align:left'> " + Row["Name"].ToString() + "<br/>" + Row["COLOUR"].ToString() + " </td>";
            str += "<td style='font-weight:normal;text-align:left'> " + Row["STYLENO"].ToString() + " </td>";
            str += "<td style='font-weight:normal;text-align:left'> " + Row["DESCRIPTION"].ToString() + " </td>";
            str += "<td style='font-weight:normal;text-align:right'> " + Row["QUANTITY"].ToString() + " </td>";

            float TobeWashedPre = float.Parse(Row["TobeWashedPre"].ToString() == "" ? "0" : Row["TobeWashedPre"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (TobeWashedPre == 0 ? "" : TobeWashedPre.ToString()) + " </td>";

            float TobeWashedtODAY = float.Parse(Row["TobeWashedtODAY"].ToString() == "" ? "0" : Row["TobeWashedtODAY"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (TobeWashedtODAY == 0 ? "" : TobeWashedtODAY.ToString()) + " </td>";

            float TobeWashedTotal = float.Parse(Row["TobeWashedTotal"].ToString() == "" ? "0" : Row["TobeWashedTotal"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (TobeWashedTotal == 0 ? "" : TobeWashedTotal.ToString()) + " </td>";

            float WashedPre = float.Parse(Row["WashedPre"].ToString() == "" ? "0" : Row["WashedPre"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (WashedPre == 0 ? "" : WashedPre.ToString()) + " </td>";

            float WashedtODAY = float.Parse(Row["WashedtODAY"].ToString() == "" ? "0" : Row["WashedtODAY"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (WashedtODAY == 0 ? "" : WashedtODAY.ToString()) + " </td>";

            float WashedTotal = float.Parse(Row["WashedTotal"].ToString() == "" ? "0" : Row["WashedTotal"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (WashedTotal == 0 ? "" : WashedTotal.ToString()) + " </td>";

            float DispatchTODAY = float.Parse(Row["DispatchTODAY"].ToString() == "" ? "0" : Row["DispatchTODAY"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (DispatchTODAY == 0 ? "" : DispatchTODAY.ToString()) + " </td>";

            float DispatchTotal = float.Parse(Row["DispatchTotal"].ToString() == "" ? "0" : Row["DispatchTotal"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (DispatchTotal == 0 ? "" : DispatchTotal.ToString()) + " </td>";

            float ReWashIssPre = float.Parse(Row["ReWashIssPre"].ToString() == "" ? "0" : Row["ReWashIssPre"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (ReWashIssPre == 0 ? "" : ReWashIssPre.ToString()) + " </td>";

            float ReWashIssToday = float.Parse(Row["ReWashIssToday"].ToString() == "" ? "0" : Row["ReWashIssToday"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (ReWashIssToday == 0 ? "" : ReWashIssToday.ToString()) + " </td>";

            float ReWashIssTotal = float.Parse(Row["ReWashIssTotal"].ToString() == "" ? "0" : Row["ReWashIssTotal"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (ReWashIssTotal == 0 ? "" : ReWashIssTotal.ToString()) + " </td>";

            float ReWashReceivePre = float.Parse(Row["ReWashReceivePre"].ToString() == "" ? "0" : Row["ReWashReceivePre"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (ReWashReceivePre == 0 ? "" : ReWashReceivePre.ToString()) + " </td>";

            float ReWashReceiveToday = float.Parse(Row["ReWashReceiveToday"].ToString() == "" ? "0" : Row["ReWashReceiveToday"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (ReWashReceiveToday == 0 ? "" : ReWashReceiveToday.ToString()) + " </td>";

            float ReWashReceiveTotal = float.Parse(Row["ReWashReceiveTotal"].ToString() == "" ? "0" : Row["ReWashReceiveTotal"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (ReWashReceiveTotal == 0 ? "" : ReWashReceiveTotal.ToString()) + " </td>";

            float ReWashBalance = float.Parse(Row["ReWashBalance"].ToString() == "" ? "0" : Row["ReWashBalance"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (ReWashBalance == 0 ? "" : ReWashBalance.ToString()) + " </td>";

            float Balance = float.Parse(Row["Balance"].ToString() == "" ? "0" : Row["Balance"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (Balance == 0 ? "" : Balance.ToString()) + " </td>";

            str += "<td style='font-weight:normal;text-align:right'> " + Row["Remark"].ToString() + " </td>";


            str += "</tr>";

            TotalTobeWashedPre += TobeWashedPre;
            TotalTobeWashedtODAY += TobeWashedtODAY;
            TotalTobeWashedTotal += TobeWashedTotal;
            TotalWashedPre += WashedPre;
            TotalWashedtODAY += WashedtODAY;
            TotalWashedTotal += WashedTotal;
            TotalDispatchTODAY += DispatchTODAY;
            TotalDispatchTotal += DispatchTotal;
            TotalReWashIssPre += ReWashIssPre;
            TotalReWashIssToday += ReWashIssToday;
            TotalReWashIssTotal += ReWashIssTotal;
            TotalReWashReceivePre += ReWashReceivePre;
            TotalReWashReceiveToday += ReWashReceiveToday;
            TotalReWashReceiveTotal += ReWashReceiveTotal;
            TotalReWashBalance += ReWashBalance;
            TotalBalance += Balance;

        }

        str += " <tr style='background-color:silver'>  ";
        str += "<td style='font-weight:bold;text-align:left'> Grand Total</td>";
        str += "<td style='font-weight:bold;text-align:left'>  </td>";
        str += "<td style='font-weight:bold;text-align:left'> </td>";
        str += "<td style='font-weight:bold;text-align:right'></td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalTobeWashedPre == 0 ? "" : TotalTobeWashedPre.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalTobeWashedtODAY == 0 ? "" : TotalTobeWashedtODAY.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalTobeWashedTotal == 0 ? "" : TotalTobeWashedTotal.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalWashedPre == 0 ? "" : TotalWashedPre.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalWashedtODAY == 0 ? "" : TotalWashedtODAY.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalWashedTotal == 0 ? "" : TotalWashedTotal.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalDispatchTODAY == 0 ? "" : TotalDispatchTODAY.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalDispatchTotal == 0 ? "" : TotalDispatchTotal.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalReWashIssPre == 0 ? "" : TotalReWashIssPre.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalReWashIssToday == 0 ? "" : TotalReWashIssToday.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalReWashIssTotal == 0 ? "" : TotalReWashIssTotal.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalReWashReceivePre == 0 ? "" : TotalReWashReceivePre.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalReWashReceiveToday == 0 ? "" : TotalReWashReceiveToday.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalReWashReceiveTotal == 0 ? "" : TotalReWashReceiveTotal.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalReWashBalance == 0 ? "" : TotalReWashBalance.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + (TotalBalance == 0 ? "" : TotalBalance.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> </td>";

        str += "</tr>";

        str += " </table> ";


        HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
        HttpContext.Current.Response.Write(str);
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();



    }
    void CreateExcelMonthlyCheckListData(DataSet ds)
    {

        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=ShipmentCheckListRep.xls");
        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

        //sets font

        string FDate = Request.QueryString["FDate"].ToString();
        string TDate = Request.QueryString["TDate"].ToString();

        string str = @"<style> .textmode { mso-number-format:\@; } </style>";
        str += "<table style='font-size:16px; border-collapse: collapse;' border='1' cellspacing=0; width='100%' > <tr> <td style='font-size:20px;'";
        str += " colspan='27'><Strong>   <Center> Shipment CheckList Date  From " + FDate + "To" + TDate + " </Center> </Strong>  </td> </tr>";

        str += " <tr style='background-color:silver'>  ";
        str += "<td colspan='5' style='font-weight:bold;text-align:center'> Challan Detail  </td>";
        str += "<td colspan='15' rowspan='2' style='font-weight:bold;text-align:center'>Size Ratio <br/> Size Quantity (in Pcs.)</td>";
        str += "<td rowspan='2' style='font-weight:bold;text-align:right'>Total </td>";
        str += "<td colspan='6' style='font-weight:bold;text-align:center'> Shipment Detail </td>";
        str += "</tr>";

        str += " <tr  style='background-color:silver'>  ";
        str += "<td  style='font-weight:bold;text-align:center;vertical-align:top'> Challan No.  </td>";
        str += "<td  style='font-weight:bold;text-align:center;vertical-align:top'>Buyer Name <br/> Party Name </td>";
        str += "<td  style='font-weight:bold;text-align:center;vertical-align:top'> Style# <br/> EDP# </td>";
        str += "<td  style='font-weight:bold;text-align:center;vertical-align:top'> Item Description <br/> Fabric Detail   </td>";
        str += "<td  style='font-weight:bold;text-align:left;vertical-align:top'> Country <br/>Ship Mode<br/>PO No  </td>";
        str += "<td style='font-weight:bold;text-align:left;vertical-align:top'> Invoice No. <br/> No. Of Boxes </td>";
        str += "<td style='font-weight:bold;text-align:right;vertical-align:top'> Rate <br/> Currency  </td>";
        str += "<td style='font-weight:bold;text-align:right;vertical-align:top'> Amt<br/>FC </td>";
        str += "<td style='font-weight:bold;text-align:right;vertical-align:top'> Disc<br/>Amt. </td>";
        str += "<td style='font-weight:bold;text-align:right;vertical-align:top'> Conv.<br/>Rate </td>";
        str += "<td style='font-weight:bold;text-align:right;vertical-align:top'> Amt.<br/>INR </td>";

        str += "</tr>";

        string ChckStyle = "";
        int count = 0;
        float TotS1 = 0, TotS2 = 0, TotS3 = 0, TotS4 = 0, TotS5 = 0, TotS6 = 0, TotS7 = 0, TotS8 = 0, TotS9 = 0, TotS10 = 0, TotS11 = 0
            , TotS12 = 0, TotS13 = 0, TotS14 = 0, TotS15 = 0, TotBoxes = 0, TotAmtFC = 0, TotalAmtINR = 0;

        double GTotS1 = 0, GTotS2 = 0, GTotS3 = 0, GTotS4 = 0, GTotS5 = 0, GTotS6 = 0, GTotS7 = 0, GTotS8 = 0, GTotS9 = 0, GTotS10 = 0, GTotS11 = 0
           , GTotS12 = 0, GTotS13 = 0, GTotS14 = 0, GTotS15 = 0, GTotBoxes = 0, GTotAmtFC = 0, GTotalAmtINR = 0;

        foreach (DataRow Row in ds.Tables[0].Rows)
        {
            if (ChckStyle != Row["STYLENO"].ToString())
            {
                if (count != 0)
                {
                    str += " <tr style='background-color:silver'>  ";
                    str += "<td style='font-weight:bold;text-align:left'>Sub Total </td>";
                    str += "<td style='font-weight:bold;text-align:left'></td>";
                    str += "<td style='font-weight:bold;text-align:left'></td>";
                    str += "<td style='font-weight:bold;text-align:right'></td>";
                    str += "<td style='font-weight:bold;text-align:right'></td>";
                    str += "<td style='font-weight:bold;text-align:right;'> " + (TotS1 == 0 ? "" : TotS1.ToString()) + " </td>";
                    str += "<td style='font-weight:bold;text-align:right;'> " + (TotS2 == 0 ? "" : TotS2.ToString()) + " </td>";
                    str += "<td style='font-weight:bold;text-align:right;'> " + (TotS3 == 0 ? "" : TotS3.ToString()) + " </td>";
                    str += "<td style='font-weight:bold;text-align:right;'> " + (TotS4 == 0 ? "" : TotS4.ToString()) + " </td>";
                    str += "<td style='font-weight:bold;text-align:right;'> " + (TotS5 == 0 ? "" : TotS5.ToString()) + " </td>";
                    str += "<td style='font-weight:bold;text-align:right;'> " + (TotS6 == 0 ? "" : TotS6.ToString()) + " </td>";
                    str += "<td style='font-weight:bold;text-align:right;'> " + (TotS7 == 0 ? "" : TotS7.ToString()) + " </td>";
                    str += "<td style='font-weight:bold;text-align:right;'> " + (TotS8 == 0 ? "" : TotS8.ToString()) + " </td>";
                    str += "<td style='font-weight:bold;text-align:right;'> " + (TotS9 == 0 ? "" : TotS9.ToString()) + " </td>";
                    str += "<td style='font-weight:bold;text-align:right;'> " + (TotS10 == 0 ? "" : TotS10.ToString()) + " </td>";
                    str += "<td style='font-weight:bold;text-align:right;'> " + (TotS11 == 0 ? "" : TotS11.ToString()) + " </td>";
                    str += "<td style='font-weight:bold;text-align:right;'> " + (TotS12 == 0 ? "" : TotS12.ToString()) + " </td>";
                    str += "<td style='font-weight:bold;text-align:right;'> " + (TotS13 == 0 ? "" : TotS13.ToString()) + " </td>";
                    str += "<td style='font-weight:bold;text-align:right;'> " + (TotS14 == 0 ? "" : TotS14.ToString()) + " </td>";
                    str += "<td style='font-weight:bold;text-align:right;'> " + (TotS15 == 0 ? "" : TotS15.ToString()) + " </td>";
                    str += "<td style='font-weight:bold;text-align:right'>  </td>";
                    str += "<td style='font-weight:bold;text-align:right'> " + TotBoxes + " </td>";
                    str += "<td style='font-weight:bold;text-align:right'> </td>";
                    str += "<td style='font-weight:bold;text-align:right'> " + TotAmtFC + " </td>";
                    str += "<td style='font-weight:bold;text-align:right'> </td>";
                    str += "<td style='font-weight:bold;text-align:right'></td>";
                    str += "<td style='font-weight:normal;text-align:right'> " + TotalAmtINR + " </td>";

                    str += "</tr>";

                    TotS1 = 0; TotS2 = 0; TotS3 = 0; TotS4 = 0; TotS5 = 0; TotS6 = 0; TotS7 = 0; TotS8 = 0; TotS9 = 0; TotS10 = 0; TotS11 = 0;
                    TotS12 = 0; TotS13 = 0; TotS14 = 0; TotS15 = 0; TotBoxes = 0; TotAmtFC = 0; TotalAmtINR = 0;

                }
                str += " <tr style='height:20px;'>  ";
                str += "<td colspan='27' style='font-weight:normal;text-align:left;font-weight:bold'> " + Row["STYLENO"].ToString() + " </td></tr>";

            }

            ChckStyle = Row["STYLENO"].ToString();
            count++;

            str += " <tr>  ";
            str += "<td rowspan='2' style='font-weight:normal;text-align:left'> " + Row["Ch_Ord_No"].ToString() + " </td>";
            str += "<td rowspan='2' style='font-weight:normal;text-align:left'> " + Row["PName"].ToString() + "<br/> " + Row["Party"].ToString() + "  </td>";
            str += "<td rowspan='2' style='font-weight:normal;text-align:left'> " + Row["STYLENO"].ToString() + "<br/> " + Row["GROUP_NM"].ToString() + "  </td>";
            str += "<td rowspan='2' style='font-weight:normal;text-align:left'> " + Row["long_description"].ToString() + " <br/> " + Row["Expr1"].ToString() + " </td>";

            str += "<td rowspan='2' style='font-weight:normal;text-align:left'> " + Row["Country"].ToString() + " <br/>" + Row["shipped_mode"].ToString() + " <br/> " + Row["PONUMBER"].ToString() + " </td>";

            string S_S1 = Row["S_S1"].ToString();
            str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + S_S1 + " </td>";

            string S_S2 = Row["S_S2"].ToString();
            str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + S_S2 + " </td>";

            string S_S3 = Row["S_S3"].ToString();
            str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + S_S3 + " </td>";

            string S_S4 = Row["S_S4"].ToString();
            str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + S_S4 + " </td>";

            string S_S5 = Row["S_S5"].ToString();
            str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + S_S5 + " </td>";

            string S_S6 = Row["S_S6"].ToString();
            str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + S_S6 + " </td>";

            string S_S7 = Row["S_S7"].ToString();
            str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + S_S7 + " </td>";

            string S_S8 = Row["S_S8"].ToString();
            str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + S_S8 + " </td>";

            string S_S9 = Row["S_S9"].ToString();
            str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + S_S9 + " </td>";

            string S_S10 = Row["S_S10"].ToString();
            str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + S_S10 + " </td>";

            string S_S11 = Row["S_S11"].ToString();
            str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + S_S11 + " </td>";

            string S_S12 = Row["S_S12"].ToString();
            str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + S_S12 + " </td>";

            string S_S13 = Row["S_S13"].ToString();
            str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + S_S13 + " </td>";

            string S_S14 = (Row["S_S14"].ToString() == "0" ? "" : Row["S_S14"].ToString());
            str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + S_S14 + " </td>";

            string S_S15 = Row["S_S15"].ToString();
            str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + S_S15 + " </td>";
            str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:bottom'>  </td>";


            float CurrCorton = 0;
            float contto = float.Parse(Row["contto"].ToString());
            float contfr = float.Parse(Row["contfr"].ToString());
            if (contto == 0)
                CurrCorton = contto - contfr;
            else
                CurrCorton = (contto - contfr) + 1;

            str += "<td rowspan='2' style='font-weight:normal;text-align:right'> " + Row["invno"].ToString() + " <br/>" + CurrCorton.ToString() + " </td>";

            string rate = (Row["rate"].ToString() == "0" ? "" : Row["rate"].ToString());
            str += "<td rowspan='2' style='font-weight:normal;text-align:right'> " + rate + "<br/>" + Row["curr"].ToString() + " </td>";

            float amt = float.Parse(Row["amt"].ToString() == "" ? "0" : Row["amt"].ToString());
            str += "<td rowspan='2' style='font-weight:normal;text-align:right;vertical-align:top'> " + amt + " </td>";

            string disc_amt = (Row["disc_amt"].ToString() == "0" ? "" : Row["disc_amt"].ToString());
            str += "<td rowspan='2' style='font-weight:normal;text-align:right'> " + disc_amt + "<br/>" + Row["curr"].ToString() + " </td>";

            string cur_rt = (Row["cur_rt"].ToString() == "0" ? "" : Row["cur_rt"].ToString());
            str += "<td rowspan='2' style='font-weight:normal;text-align:right;vertical-align:top'> " + cur_rt + " </td>";

            float amt_inr = float.Parse(Row["amt_inr"].ToString() == "" ? "0" : Row["amt_inr"].ToString());
            str += "<td rowspan='2' style='font-weight:normal;text-align:right;vertical-align:top'> " + amt_inr + " </td>";

            str += "</tr>";

            str += " <tr>  ";

            float S1 = float.Parse(Row["S1"].ToString() == "" ? "0" : Row["S1"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S1 == 0 ? "" : S1.ToString()) + " </td>";

            float S2 = float.Parse(Row["S2"].ToString() == "" ? "0" : Row["S2"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S2 == 0 ? "" : S2.ToString()) + " </td>";

            float S3 = float.Parse(Row["S3"].ToString() == "" ? "0" : Row["S3"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S3 == 0 ? "" : S3.ToString()) + " </td>";

            float S4 = float.Parse(Row["S4"].ToString() == "" ? "0" : Row["S4"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S4 == 0 ? "" : S4.ToString()) + " </td>";

            float S5 = float.Parse(Row["S5"].ToString() == "" ? "0" : Row["S5"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S5 == 0 ? "" : S5.ToString()) + " </td>";

            float S6 = float.Parse(Row["S6"].ToString() == "" ? "0" : Row["S6"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S6 == 0 ? "" : S6.ToString()) + " </td>";

            float S7 = float.Parse(Row["S7"].ToString() == "" ? "0" : Row["S7"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S7 == 0 ? "" : S7.ToString()) + " </td>";

            float S8 = float.Parse(Row["S8"].ToString() == "" ? "0" : Row["S8"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S8 == 0 ? "" : S8.ToString()) + " </td>";

            float S9 = float.Parse(Row["S9"].ToString() == "" ? "0" : Row["S9"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S9 == 0 ? "" : S9.ToString()) + " </td>";

            float S10 = float.Parse(Row["S10"].ToString() == "" ? "0" : Row["S10"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S10 == 0 ? "" : S10.ToString()) + " </td>";

            float S11 = float.Parse(Row["S11"].ToString() == "" ? "0" : Row["S11"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S11 == 0 ? "" : S11.ToString()) + " </td>";

            float S12 = float.Parse(Row["S12"].ToString() == "" ? "0" : Row["S12"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S12 == 0 ? "" : S12.ToString()) + " </td>";

            float S13 = float.Parse(Row["S13"].ToString() == "" ? "0" : Row["S13"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S13 == 0 ? "" : S13.ToString()) + " </td>";

            float S14 = float.Parse(Row["S14"].ToString() == "" ? "0" : Row["S14"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S14 == 0 ? "" : S14.ToString()) + " </td>";

            float S15 = float.Parse(Row["S15"].ToString() == "" ? "0" : Row["S15"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S15 == 0 ? "" : S15.ToString()) + " </td>";
            float TotalQty = S1 + S2 + S3 + S4 + S5 + S6 + S7 + S8 + S9 + S10 + S11 + S12 + S13 + S14 + S15;

            str += "<td style='font-weight:normal;text-align:right'> " + (TotalQty == 0 ? "" : TotalQty.ToString()) + " </td>";

            str += "</tr>";

            TotS1 += S1;
            TotS2 += S2;
            TotS3 += S3;
            TotS4 += S4;
            TotS5 += S5;
            TotS6 += S6;
            TotS7 += S7;
            TotS8 += S8;
            TotS9 += S9;
            TotS10 += S10;
            TotS11 += S11;
            TotS12 += S12;
            TotS13 += S13;
            TotS14 += S14;
            TotS15 += S15;
            TotBoxes += CurrCorton;
            TotAmtFC += amt;
            TotalAmtINR += amt_inr;

            GTotS1 += S1;
            GTotS2 += S2;
            GTotS3 += S3;
            GTotS4 += S4;
            GTotS5 += S5;
            GTotS6 += S6;
            GTotS7 += S7;
            GTotS8 += S8;
            GTotS9 += S9;
            GTotS10 += S10;
            GTotS11 += S11;
            GTotS12 += S12;
            GTotS13 += S13;
            GTotS14 += S14;
            GTotS15 += S15;
            GTotBoxes += CurrCorton;
            GTotAmtFC += amt;
            GTotalAmtINR += amt_inr;
        }

        str += " <tr style='background-color:silver'>  ";
        str += "<td style='font-weight:bold;text-align:left'>Sub Total </td>";
        str += "<td style='font-weight:bold;text-align:left'></td>";
        str += "<td style='font-weight:bold;text-align:left'></td>";
        str += "<td style='font-weight:bold;text-align:right'></td>";
        str += "<td style='font-weight:bold;text-align:right'></td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS1 == 0 ? "" : TotS1.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS2 == 0 ? "" : TotS2.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS3 == 0 ? "" : TotS3.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS4 == 0 ? "" : TotS4.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS5 == 0 ? "" : TotS5.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS6 == 0 ? "" : TotS6.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS7 == 0 ? "" : TotS7.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS8 == 0 ? "" : TotS8.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS9 == 0 ? "" : TotS9.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS10 == 0 ? "" : TotS10.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS11 == 0 ? "" : TotS11.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS12 == 0 ? "" : TotS12.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS13 == 0 ? "" : TotS13.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS14 == 0 ? "" : TotS14.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS15 == 0 ? "" : TotS15.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'>  </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + TotBoxes.ToString() + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + TotAmtFC.ToString() + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> </td>";
        str += "<td style='font-weight:bold;text-align:right'></td>";

        str += "<td style='font-weight:normal;text-align:right;'> " + TotalAmtINR.ToString() + " </td>";
        str += "</tr>";


        str += " <tr style='background-color:silver'>  ";
        str += "<td style='font-weight:bold;text-align:left'>Grand Total </td>";
        str += "<td style='font-weight:bold;text-align:left'></td>";
        str += "<td style='font-weight:bold;text-align:left'></td>";
        str += "<td style='font-weight:bold;text-align:right'></td>";
        str += "<td style='font-weight:bold;text-align:right'></td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (GTotS1 == 0 ? "" : GTotS1.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (GTotS2 == 0 ? "" : GTotS2.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (GTotS3 == 0 ? "" : GTotS3.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (GTotS4 == 0 ? "" : GTotS4.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (GTotS5 == 0 ? "" : GTotS5.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (GTotS6 == 0 ? "" : GTotS6.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (GTotS7 == 0 ? "" : GTotS7.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (GTotS8 == 0 ? "" : GTotS8.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (GTotS9 == 0 ? "" : GTotS9.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (GTotS10 == 0 ? "" : GTotS10.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (GTotS11 == 0 ? "" : GTotS11.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (GTotS12 == 0 ? "" : GTotS12.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (GTotS13 == 0 ? "" : GTotS13.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (GTotS14 == 0 ? "" : GTotS14.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (GTotS15 == 0 ? "" : GTotS15.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'>  </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + GTotBoxes + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + GTotAmtFC + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> </td>";
        str += "<td style='font-weight:bold;text-align:right'></td>";
        str += "<td style='font-weight:normal;text-align:right' class='textmode'> " + GTotalAmtINR + " </td>";
        str += "</tr>";


        str += " </table> ";

        str += "<table style='font-size:16px; border-collapse: collapse;' border='1' cellspacing=0; width='100%' > <tr> <td style='font-size:20px;'";
        str += " colspan='27'><Strong> Colour Wise Summary  </Center> </Strong>  </td> </tr>";

        str += " <tr  style='background-color:silver'>  ";
        str += "<td  rowspan='2' style='font-weight:bold;text-align:center;vertical-align:top'> Style No  </td>";
        str += "<td  rowspan='2' style='font-weight:bold;text-align:center;vertical-align:top'>Print / Colour </td>";
        str += "<td  colspan='16' style='font-weight:bold;text-align:center;vertical-align:top'>Size Ratio </td>";
        str += "<td  rowspan='2' style='font-weight:bold;text-align:center;vertical-align:top'> Amount (FC)   </td>";
        str += "<td  rowspan='2' style='font-weight:bold;text-align:right;vertical-align:top'> Curr  </td>";
        str += "<td rowspan='2' style='font-weight:bold;text-align:right;vertical-align:top'> Amount (INR) </td>";
        str += "</tr>";

        str += " <tr style='background-color:silver'>  ";

        string C_S_S1 = ds.Tables[2].Rows[0]["S_S1"].ToString();
        str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + C_S_S1 + " </td>";

        string C_S_S2 = ds.Tables[2].Rows[0]["S_S2"].ToString();
        str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + C_S_S2 + " </td>";

        string C_S_S3 = ds.Tables[2].Rows[0]["S_S3"].ToString();
        str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + C_S_S3 + " </td>";

        string C_S_S4 = ds.Tables[2].Rows[0]["S_S4"].ToString();
        str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + C_S_S4 + " </td>";

        string C_S_S5 = ds.Tables[2].Rows[0]["S_S5"].ToString();
        str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + C_S_S5 + " </td>";

        string C_S_S6 = ds.Tables[2].Rows[0]["S_S6"].ToString();
        str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + C_S_S6 + " </td>";

        string C_S_S7 = ds.Tables[2].Rows[0]["S_S7"].ToString();
        str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + C_S_S7 + " </td>";

        string C_S_S8 = ds.Tables[2].Rows[0]["S_S8"].ToString();
        str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + C_S_S8 + " </td>";

        string C_S_S9 = ds.Tables[2].Rows[0]["S_S9"].ToString();
        str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + C_S_S9 + " </td>";

        string C_S_S10 = ds.Tables[2].Rows[0]["S_S10"].ToString();
        str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + C_S_S10 + " </td>";

        string C_S_S11 = ds.Tables[2].Rows[0]["S_S11"].ToString();
        str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + C_S_S11 + " </td>";

        string C_S_S12 = ds.Tables[2].Rows[0]["S_S12"].ToString();
        str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + C_S_S12 + " </td>";

        string C_S_S13 = ds.Tables[2].Rows[0]["S_S13"].ToString();
        str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + C_S_S13 + " </td>";

        string C_S_S14 = ds.Tables[2].Rows[0]["S_S14"].ToString();
        str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + C_S_S14 + " </td>";

        string C_S_S15 = ds.Tables[2].Rows[0]["S_S15"].ToString();
        str += "<td style='font-weight:normal;text-align:right;background-color:silver;vertical-align:top'> " + C_S_S15 + " </td>";
        str += "<td  style='font-weight:bold;text-align:right;vertical-align:top'>Total </td>";
        str += "</tr>";

        TotS1 = 0; TotS2 = 0; TotS3 = 0; TotS4 = 0; TotS5 = 0; TotS6 = 0; TotS7 = 0; TotS8 = 0; TotS9 = 0; TotS10 = 0; TotS11 = 0;
        TotS12 = 0; TotS13 = 0; TotS14 = 0; TotS15 = 0; TotBoxes = 0; TotAmtFC = 0; TotalAmtINR = 0;

        string CheckStyleGroup = "";
        int CountG = 0;
        int CountStyle = 0;
        foreach (DataRow Row in ds.Tables[2].Rows)
        {
            if (Row["STYLENO"].ToString() != CheckStyleGroup && CountG != 0)
            {
                str += " <tr style='background-color:silver'>  ";

                str += "<td style='font-weight:bold;text-align:right'></td>";
                str += "<td style='font-weight:bold;text-align:right'>Total</td>";
                str += "<td style='font-weight:bold;text-align:right;'> " + (TotS1 == 0 ? "" : TotS1.ToString()) + " </td>";
                str += "<td style='font-weight:bold;text-align:right;'> " + (TotS2 == 0 ? "" : TotS2.ToString()) + " </td>";
                str += "<td style='font-weight:bold;text-align:right;'> " + (TotS3 == 0 ? "" : TotS3.ToString()) + " </td>";
                str += "<td style='font-weight:bold;text-align:right;'> " + (TotS4 == 0 ? "" : TotS4.ToString()) + " </td>";
                str += "<td style='font-weight:bold;text-align:right;'> " + (TotS5 == 0 ? "" : TotS5.ToString()) + " </td>";
                str += "<td style='font-weight:bold;text-align:right;'> " + (TotS6 == 0 ? "" : TotS6.ToString()) + " </td>";
                str += "<td style='font-weight:bold;text-align:right;'> " + (TotS7 == 0 ? "" : TotS7.ToString()) + " </td>";
                str += "<td style='font-weight:bold;text-align:right;'> " + (TotS8 == 0 ? "" : TotS8.ToString()) + " </td>";
                str += "<td style='font-weight:bold;text-align:right;'> " + (TotS9 == 0 ? "" : TotS9.ToString()) + " </td>";
                str += "<td style='font-weight:bold;text-align:right;'> " + (TotS10 == 0 ? "" : TotS10.ToString()) + " </td>";
                str += "<td style='font-weight:bold;text-align:right;'> " + (TotS11 == 0 ? "" : TotS11.ToString()) + " </td>";
                str += "<td style='font-weight:bold;text-align:right;'> " + (TotS12 == 0 ? "" : TotS12.ToString()) + " </td>";
                str += "<td style='font-weight:bold;text-align:right;'> " + (TotS13 == 0 ? "" : TotS13.ToString()) + " </td>";
                str += "<td style='font-weight:bold;text-align:right;'> " + (TotS14 == 0 ? "" : TotS14.ToString()) + " </td>";
                str += "<td style='font-weight:bold;text-align:right;'> " + (TotS15 == 0 ? "" : TotS15.ToString()) + " </td>";
                str += "<td style='font-weight:bold;text-align:right'> </td>";
                str += "<td style='font-weight:bold;text-align:right'> " + TotAmtFC + " </td>";
                str += "<td style='font-weight:bold;text-align:right'> </td>";
                str += "<td style='font-weight:normal;text-align:right'> " + TotalAmtINR + " </td>";
                str += "</tr>";
                TotS1 = 0; TotS2 = 0; TotS3 = 0; TotS4 = 0; TotS5 = 0; TotS6 = 0; TotS7 = 0; TotS8 = 0; TotS9 = 0; TotS10 = 0; TotS11 = 0;
                TotS12 = 0; TotS13 = 0; TotS14 = 0; TotS15 = 0; TotBoxes = 0; TotAmtFC = 0; TotalAmtINR = 0;
                CountStyle = 0;
            }

            CountG += 1;
            CheckStyleGroup = Row["STYLENO"].ToString();

            str += " <tr>  ";
            if (CountStyle == 0)
                str += "<td style='font-weight:normal;text-align:left'> " + Row["STYLENO"].ToString() + " </td>";
            else
                str += "<td style='font-weight:normal;text-align:left'> </td>";

            str += "<td style='font-weight:normal;text-align:left'> " + Row["Print_Name"].ToString() + "<br/> " + Row["Colour_Name"].ToString() + "  </td>";

            float S1 = float.Parse(Row["S1"].ToString() == "" ? "0" : Row["S1"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S1 == 0 ? "" : S1.ToString()) + " </td>";

            float S2 = float.Parse(Row["S2"].ToString() == "" ? "0" : Row["S2"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S2 == 0 ? "" : S2.ToString()) + " </td>";

            float S3 = float.Parse(Row["S3"].ToString() == "" ? "0" : Row["S3"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S3 == 0 ? "" : S3.ToString()) + " </td>";

            float S4 = float.Parse(Row["S4"].ToString() == "" ? "0" : Row["S4"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S4 == 0 ? "" : S4.ToString()) + " </td>";

            float S5 = float.Parse(Row["S5"].ToString() == "" ? "0" : Row["S5"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S5 == 0 ? "" : S5.ToString()) + " </td>";

            float S6 = float.Parse(Row["S6"].ToString() == "" ? "0" : Row["S6"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S6 == 0 ? "" : S6.ToString()) + " </td>";

            float S7 = float.Parse(Row["S7"].ToString() == "" ? "0" : Row["S7"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S7 == 0 ? "" : S7.ToString()) + " </td>";

            float S8 = float.Parse(Row["S8"].ToString() == "" ? "0" : Row["S8"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S8 == 0 ? "" : S8.ToString()) + " </td>";

            float S9 = float.Parse(Row["S9"].ToString() == "" ? "0" : Row["S9"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S9 == 0 ? "" : S9.ToString()) + " </td>";

            float S10 = float.Parse(Row["S10"].ToString() == "" ? "0" : Row["S10"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S10 == 0 ? "" : S10.ToString()) + " </td>";

            float S11 = float.Parse(Row["S11"].ToString() == "" ? "0" : Row["S11"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S11 == 0 ? "" : S11.ToString()) + " </td>";

            float S12 = float.Parse(Row["S12"].ToString() == "" ? "0" : Row["S12"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S12 == 0 ? "" : S12.ToString()) + " </td>";

            float S13 = float.Parse(Row["S13"].ToString() == "" ? "0" : Row["S13"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S13 == 0 ? "" : S13.ToString()) + " </td>";

            float S14 = float.Parse(Row["S14"].ToString() == "" ? "0" : Row["S14"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S14 == 0 ? "" : S14.ToString()) + " </td>";

            float S15 = float.Parse(Row["S15"].ToString() == "" ? "0" : Row["S15"].ToString());
            str += "<td style='font-weight:normal;text-align:right'> " + (S15 == 0 ? "" : S15.ToString()) + " </td>";

            float TotalQty = S1 + S2 + S3 + S4 + S5 + S6 + S7 + S8 + S9 + S10 + S11 + S12 + S13 + S14 + S15;
            str += "<td style='font-weight:normal;text-align:right'> " + (TotalQty == 0 ? "" : TotalQty.ToString()) + " </td>";

            float amt = float.Parse(Row["amt"].ToString() == "" ? "0" : Row["amt"].ToString());
            str += "<td style='font-weight:normal;text-align:right;vertical-align:top'> " + amt + " </td>";

            str += "<td style='font-weight:normal;text-align:right'> " + Row["curr"].ToString() + " </td>";

            float amt_inr = float.Parse(Row["amt_inr"].ToString() == "" ? "0" : Row["amt_inr"].ToString());
            str += "<td style='font-weight:normal;text-align:right;vertical-align:top'> " + amt_inr + " </td>";

            str += "</tr>";

            TotS1 += S1;
            TotS2 += S2;
            TotS3 += S3;
            TotS4 += S4;
            TotS5 += S5;
            TotS6 += S6;
            TotS7 += S7;
            TotS8 += S8;
            TotS9 += S9;
            TotS10 += S10;
            TotS11 += S11;
            TotS12 += S12;
            TotS13 += S13;
            TotS14 += S14;
            TotS15 += S15;
            TotAmtFC += amt;
            TotalAmtINR += amt_inr;
            CountStyle += 1;

        }

        str += " <tr style='background-color:silver'>  ";

        str += "<td style='font-weight:bold;text-align:right'></td>";
        str += "<td style='font-weight:bold;text-align:right'>Total</td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS1 == 0 ? "" : TotS1.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS2 == 0 ? "" : TotS2.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS3 == 0 ? "" : TotS3.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS4 == 0 ? "" : TotS4.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS5 == 0 ? "" : TotS5.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS6 == 0 ? "" : TotS6.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS7 == 0 ? "" : TotS7.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS8 == 0 ? "" : TotS8.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS9 == 0 ? "" : TotS9.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS10 == 0 ? "" : TotS10.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS11 == 0 ? "" : TotS11.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS12 == 0 ? "" : TotS12.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS13 == 0 ? "" : TotS13.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS14 == 0 ? "" : TotS14.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (TotS15 == 0 ? "" : TotS15.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> </td>";
        str += "<td style='font-weight:bold;text-align:right'> " + TotAmtFC + " </td>";
        str += "<td style='font-weight:bold;text-align:right'> </td>";
        str += "<td style='font-weight:normal;text-align:right'> " + TotalAmtINR + " </td>";
        str += "</tr>";
        str += " </table> ";


        HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
        HttpContext.Current.Response.Write(str);
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();



    }
    void CreateStyleWiseShipmCheckListData(DataSet ds)
    {

        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=ShipmentCheckListRep.xls");
        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

        //sets font

        string FDate = Request.QueryString["FDate"].ToString();
        string TDate = Request.QueryString["TDate"].ToString();

        string str = @"<style> .textmode { mso-number-format:\@; } </style>";
        str += "<table style='font-size:16px; border-collapse: collapse;' border='1' cellspacing=0; width='100%' > <tr> <td style='font-size:20px;'";
        str += " colspan='4'><Strong>   <Center>Shipment CheckList Date  From " + FDate + "To" + TDate + " </Center> </Strong>  </td> </tr>";
        str += " <tr  style='background-color:silver'>  ";

        str += "<td  style='font-weight:bold;text-align:center;vertical-align:top'>Buyer Name </td>";
        str += "<td  style='font-weight:bold;text-align:center;vertical-align:top'> Style# </td>";
        str += "<td style='font-weight:bold;text-align:right;vertical-align:top'> Buyer Order Quantity </td>";
        str += "<td style='font-weight:bold;text-align:right;vertical-align:top'>Shipped Quantity</td>";

        str += "</tr>";



        double GTotS1 = 0, GTotS2 = 0;

        foreach (DataRow Row in ds.Tables[0].Rows)
        {

            str += " <tr>  ";
            str += "<td style='font-weight:normal;text-align:left'> " + Row["BUYER"].ToString() + " </td>";
            str += "<td style='font-weight:normal;text-align:left'> " + Row["STYLENO"].ToString() + " </td>";
            str += "<td style='font-weight:normal;text-align:right'> " + Row["Qty"].ToString() + " </td>";
            str += "<td style='font-weight:normal;text-align:right'> " + Row["SHIPPED_QTY"].ToString() + "  </td>";
            str += "</tr>";

            GTotS1 += float.Parse(Row["Qty"].ToString());
            GTotS2 += float.Parse(Row["SHIPPED_QTY"].ToString());

        }


        str += " <tr style='background-color:silver'>  ";
        str += "<td style='font-weight:bold;text-align:left'>Grand Total </td>";
        str += "<td style='font-weight:bold;text-align:left'></td>";
        str += "<td style='font-weight:bold;text-align:right'>" + (GTotS1 == 0 ? "" : GTotS1.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right'>" + (GTotS2 == 0 ? "" : GTotS2.ToString()) + " </td>";

        str += "</tr>";


        str += " </table> ";




        HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
        HttpContext.Current.Response.Write(str);
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();



    }
    void CreateExcelMonthlyShipData(DataSet ds)
    {
        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=MonthlyShipment.xls");
        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");
        //sets font
        string FDate = Request.QueryString["FDate"].ToString();
        string TDate = Request.QueryString["TDate"].ToString();


        //string LBorder = " border-left:solid 1px  #808080; cellspacing=0; ";
        //string RBorder = " border-right:solid 1px  #808080; cellspacing=0; ";
        //string TBorder = " border-Top:solid 1px  #808080; cellspacing=0; ";
        //string BBorder = " border-bottom:solid 1px  #808080 ;  cellspacing=0;";

        StringBuilder str = new StringBuilder();
        str.Append("<table style='font-size:16px; border-collapse: collapse;' border='1' cellspacing=0; width='1000px' > <tr> <td style='font-size:20px;'");
        str.Append("colspan=16><Strong>   <Center> Shipment between Date from " + FDate + " to Date upto " + TDate + "  </Center> </Strong>  </td> </tr>");
        // Border=1;
        str.Append(" <tr>  ");
        str.Append("<td > Challan #  </td>");
        str.Append("<td > Style  </td>");
        str.Append("<td > Description  </td>");
        str.Append("<td > Segment  </td>");
        str.Append("<td > PO NO  </td>");
        str.Append("<td > Buyer  </td>");
        str.Append("<td > Invoice #  </td>");
        str.Append("<td > No. Of. Box  </td>");
        str.Append("<td > Order Qty </td>");
        str.Append("<td > Type  </td>");
        str.Append("<td > Shipped Date  </td>");
        str.Append("<td > Shipped Qty  </td>");
        str.Append("<td > Mode  </td>");
        str.Append("<td > Rate  </td>");
        str.Append("<td > Curr.  </td>");
        str.Append("<td > Conv.  </td>");
        str.Append("<td > Discount %  </td>");
        str.Append("<td > Amt. in INR  </td>");
        str.Append("</tr>");

        foreach (DataRow Row in ds.Tables[0].Rows)
        {

            str.Append( " <tr>  ");
            str.Append( "<td> " + Row["Ch_Ord_No"].ToString() + " </td>");
            str.Append( "<td> " + Row["STYLENO"].ToString() + " </td>");
            str.Append( "<td> " + Row["Description"].ToString() + " </td>");
            str.Append( "<td> " + Row["Segments"].ToString() + " </td>");
            str.Append( "<td> " + Row["POno"].ToString() + " </td>");
            str.Append( "<td> " + Row["BUYER"].ToString() + " </td>");
            str.Append( "<td> " + Row["invno"].ToString() + " </td>");
            str.Append( "<td> " + Row["Boxes"].ToString() + " </td>");
            str.Append( "<td> " + Row["QUANTITY"].ToString() + " </td>");
            str.Append( "<td> " + Row["TYPE"].ToString() + " </td>");
            str.Append( "<td> " + Convert.ToDateTime(Row["SHIP_DATE"].ToString()).ToString("dd-MMM-yyyy") + " </td>");
            str.Append( "<td> " + Row["SHIPPED_QTY"].ToString() + " </td>");
            str.Append( "<td> " + Row["SHIPPED_MODE"].ToString() + " </td>");
            str.Append( "<td> " + Row["RATE"].ToString() + " </td>");
            str.Append( "<td> " + Row["Curr"].ToString() + " </td>");
            str.Append( "<td> " + Row["cur_rt"].ToString() + " </td>");
            str.Append( "<td> " + Row["disc_per"].ToString() + " </td>");
            str.Append( "<td> " + Row["AMT_INR"].ToString() + " </td>");
            str.Append( "</tr>");

        }



        str.Append(" </table> ");

        HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
        HttpContext.Current.Response.Write(str);
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();



    }
    void CreateExcelDailyPackingData(DataSet ds)
    {

        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=ShipmentCheckListRep.xls");
        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

        //sets font

        string FDate = Request.QueryString["FDate"].ToString();
        string TDate = Request.QueryString["TDate"].ToString();

        string str = @"<style> .textmode { mso-number-format:\@; } </style>";
        str += "<table style='font-size:16px; border-collapse: collapse;' border='1' cellspacing=0; width='100%' > <tr> <td style='font-size:20px;'";
        str += " colspan='10'><Strong>   <Center> Daily Packing Report   Date :-" + FDate + " </Center> </Strong>  </td> </tr>";

        str += " <tr  style='background-color:silver'>  ";
        str += "<td  style='font-weight:bold;text-align:center;vertical-align:top' colspan='5'>Style Details </td>";
        str += "<td  style='font-weight:bold;text-align:center;vertical-align:top' colspan='4'>Packing</td>";
        str += "<td  style='font-weight:bold;text-align:center;vertical-align:top' rowspan='2'> Remark</td>";
        str += "</tr>";


        str += " <tr  style='background-color:silver'>  ";
        str += "<td  style='font-weight:bold;text-align:center;vertical-align:top'>Buyer Name </td>";
        str += "<td  style='font-weight:bold;text-align:center;vertical-align:top'>Style No.</td>";
        str += "<td  style='font-weight:bold;text-align:center;vertical-align:top'> Colour</td>";
        str += "<td  style='font-weight:bold;text-align:center;vertical-align:top'> Item  </td>";
        str += "<td  style='font-weight:bold;text-align:left;vertical-align:top'> Order Qty </td>";
        str += "<td style='font-weight:bold;text-align:left;vertical-align:top'> Previous</td>";
        str += "<td style='font-weight:bold;text-align:right;vertical-align:top'> Today  </td>";
        str += "<td style='font-weight:bold;text-align:right;vertical-align:top'> Total </td>";
        str += "<td style='font-weight:bold;text-align:right;vertical-align:top'> Balance </td>";

        str += "</tr>";

        string ChckStyle = "";


        double GQUANTITY = 0, GPreQty = 0, GTodayQty = 0, GTotalQty = 0, GBalQty = 0;
        foreach (DataRow Row in ds.Tables[2].Rows)
        {


            //  ChckStyle = Row["STYLENO"].ToString();
            //  count++;

            str += " <tr>  ";
            str += "<td style='font-weight:normal;text-align:left'> " + Row["Name"].ToString() + " </td>";
            str += "<td style='font-weight:normal;text-align:left'> " + Row["STYLENO"].ToString() + "</td>";
            str += "<td style='font-weight:normal;text-align:left'> " + Row["COLOUR"].ToString() + "  " + Row["PRINT_NAME"].ToString() + "  </td>";
            str += "<td style='font-weight:normal;text-align:left'> " + Row["DESCRIPTION"].ToString() + "</td>";
            str += "<td style='font-weight:normal;text-align:right'> " + Row["QUANTITY"].ToString() + " </td>";
            str += "<td  style='font-weight:normal;text-align:right'> " + Row["PreQty"].ToString() + " </td>";
            str += "<td  style='font-weight:normal;text-align:right'> " + Row["TodayQty"].ToString() + " </td>";
            str += "<td  style='font-weight:normal;text-align:right'> " + Row["TotalQty"].ToString() + " </td>";
            str += "<td  style='font-weight:normal;text-align:right'> " + Row["BalQty"].ToString() + " </td>";
            str += "<td  style='font-weight:normal;text-align:left'> </td>";
            str += "</tr>";


            GQUANTITY += float.Parse(Row["QUANTITY"].ToString() == "" ? "0" : Row["QUANTITY"].ToString());
            GPreQty += float.Parse(Row["PreQty"].ToString() == "" ? "0" : Row["PreQty"].ToString());
            GTodayQty += float.Parse(Row["TodayQty"].ToString() == "" ? "0" : Row["TodayQty"].ToString());
            GTotalQty += float.Parse(Row["TotalQty"].ToString() == "" ? "0" : Row["TotalQty"].ToString());
            GBalQty += float.Parse(Row["BalQty"].ToString() == "" ? "0" : Row["BalQty"].ToString());

        }



        str += " <tr style='background-color:silver'>  ";
        str += "<td style='font-weight:bold;text-align:left'>Grand Total </td>";
        str += "<td style='font-weight:bold;text-align:left'></td>";
        str += "<td style='font-weight:bold;text-align:left'></td>";
        str += "<td style='font-weight:bold;text-align:right'></td>";

        str += "<td style='font-weight:bold;text-align:right;'> " + (GQUANTITY == 0 ? "" : GQUANTITY.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (GPreQty == 0 ? "" : GPreQty.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (GTodayQty == 0 ? "" : GTodayQty.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (GTotalQty == 0 ? "" : GTotalQty.ToString()) + " </td>";
        str += "<td style='font-weight:bold;text-align:right;'> " + (GBalQty == 0 ? "" : GBalQty.ToString()) + " </td>";

        str += "<td style='font-weight:normal;text-align:right' class='textmode'> </td>";
        str += "</tr>";

        str += " </table> ";



        HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
        HttpContext.Current.Response.Write(str);
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();



    }
    void CreateExcelFabricatorStatusData(DataSet ds)
    {

        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=FabricatorReport.xls");
        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

        //sets font

        string FDate = Request.QueryString["FDate"].ToString();
        string TDate = Request.QueryString["TDate"].ToString();

        string str = @"<style> .textmode { mso-number-format:\@; } </style>";
        str += "<table style='font-size:16px; border-collapse: collapse;' border='1' cellspacing=0; width='100%' > <tr> <td style='font-size:20px;'";
        str += " colspan='10'><Strong>   <Center> Fabricator Status Report   Date :-" + FDate + " </Center> </Strong>  </td> </tr>";



        str += " <tr  style='background-color:silver'>  ";
        str += "<td  style='font-weight:bold;text-align:center;vertical-align:top'>Fabric Description <br/> Unit </td>";
        str += "<td  style='font-weight:bold;text-align:center;vertical-align:top'>Style No.</td>";
        str += "<td  style='font-weight:bold;text-align:center;vertical-align:top'> Buyer Name <br/> Order Qty.</td>";
        str += "<td  style='font-weight:bold;text-align:center;vertical-align:top'> Colour/Print/Description  </td>";
        str += "<td  style='font-weight:bold;text-align:left;vertical-align:top'>Delivery Date <br/>Shipped Qty </td>";
        str += "<td style='font-weight:bold;text-align:left;vertical-align:top'> Total <br/> Cutting</td>";
        str += "<td style='font-weight:bold;text-align:right;vertical-align:top'> Issue Today</td>";
        str += "<td style='font-weight:bold;text-align:right;vertical-align:top'> Issue Total</td>";
        str += "<td style='font-weight:bold;text-align:right;vertical-align:top'> Received Today </td>";
        str += "<td style='font-weight:bold;text-align:right;vertical-align:top'> Received Total </td>";
        str += "<td style='font-weight:bold;text-align:right;vertical-align:top'> Balance </td>";

        str += "<td style='font-weight:bold;text-align:right;vertical-align:top'> Alt. Issue Today</td>";
        str += "<td style='font-weight:bold;text-align:right;vertical-align:top'> Alt. Issue Total</td>";
        str += "<td style='font-weight:bold;text-align:right;vertical-align:top'> Alt. Received Today </td>";
        str += "<td style='font-weight:bold;text-align:right;vertical-align:top'> Alt. Received Total </td>";
        str += "<td style='font-weight:bold;text-align:right;vertical-align:top'> Alt. Balance </td>";


        str += "</tr>";

        string MainBuyer = "", MainStyle = "", MainPrint = "", MainColour = "";


        double TotOrderedQty = 0, TotTodayIssueQty = 0, TotTotalIssueQty = 0, TotTodayReceiveQty = 0, TotTotalReceiveQty = 0, TotBal = 0;
        double TotAltTodayIssueQty = 0, TotAltTotalIssueQty = 0, TotAltTodayReceiveQty = 0, TotAltTotalReceiveQty = 0, TotAltBal = 0;

        double StyleTotOrderedQty = 0, StyleTotTodayIssueQty = 0, StyleTotTotalIssueQty = 0, StyleTotTodayReceiveQty = 0, StyleTotTotalReceiveQty = 0, StyleTotBal = 0;
        double StyleTotAltTodayIssueQty = 0, StyleTotAltTotalIssueQty = 0, StyleTotAltTodayReceiveQty = 0, StyleTotAltTotalReceiveQty = 0, StyleTotAltBal = 0;

        int CountRow = 0;
        foreach (DataRow Row in ds.Tables[0].Rows)
        {
            if (CountRow > 0)
            {
                // && MainPrint != Row["PRINT_NAME"].ToString() && 
                if (MainStyle != Row["STYLENO"].ToString() || MainBuyer != Row["Name"].ToString() || MainColour != Row["COLOUR_NAME"].ToString())
                {


                    str += " <tr style='Background-color:silver'>  ";
                    str += "<td style='font-weight:normal;text-align:left;vertical-align:top'> </td>";
                    str += "<td style='font-weight:bold;text-align:left'> Grand Total</td>";
                    str += "<td style='font-weight:bold;text-align:left'> " + TotOrderedQty + "  </td>";
                    str += "<td style='font-weight:bold;text-align:left'> </td>";
                    str += "<td style='font-weight:bold;text-align:right'> </td>";
                    str += "<td  style='font-weight:bold;text-align:right'></td>";
                    str += "<td  style='font-weight:bold;text-align:right'> " + TotTodayIssueQty + " </td>";
                    str += "<td  style='font-weight:bold;text-align:right'> " + TotTotalIssueQty + " </td>";
                    str += "<td  style='font-weight:bold;text-align:right'> " + TotTodayReceiveQty + " </td>";
                    str += "<td  style='font-weight:bold;text-align:right'> " + TotTotalReceiveQty + " </td>";
                    str += "<td  style='font-weight:bold;text-align:right'> " + TotBal + " </td>";

                    str += "<td  style='font-weight:bold;text-align:right'> " + TotAltTodayIssueQty + " </td>";
                    str += "<td  style='font-weight:bold;text-align:right'> " + TotAltTotalIssueQty + " </td>";
                    str += "<td  style='font-weight:bold;text-align:right'> " + TotAltTodayReceiveQty + " </td>";
                    str += "<td  style='font-weight:bold;text-align:right'> " + TotAltTotalReceiveQty + " </td>";
                    str += "<td  style='font-weight:bold;text-align:right'> " + TotAltBal + " </td>";
                    str += "</tr>";

                    TotOrderedQty = 0; TotTodayIssueQty = 0; TotTotalIssueQty = 0; TotTodayReceiveQty = 0; TotTotalReceiveQty = 0; TotBal = 0;
                    TotAltTodayIssueQty = 0; TotAltTotalIssueQty = 0; TotAltTodayReceiveQty = 0; TotAltTotalReceiveQty = 0; TotAltBal = 0;


                    if (MainStyle != Row["STYLENO"].ToString())
                    {
                        str += " <tr style='Background-color:silver'>  ";
                        str += "<td style='font-weight:bold;text-align:left;vertical-align:top'> </td>";
                        str += "<td style='font-weight:bold;text-align:left'> Style Total</td>";
                        str += "<td style='font-weight:bold;text-align:left'> " + StyleTotOrderedQty + "  </td>";
                        str += "<td style='font-weight:normal;text-align:left'> </td>";
                        str += "<td style='font-weight:bold;text-align:right'> </td>";
                        str += "<td  style='font-weight:bold;text-align:right'></td>";
                        str += "<td  style='font-weight:bold;text-align:right'> " + StyleTotTodayIssueQty + " </td>";
                        str += "<td  style='font-weight:bold;text-align:right'> " + StyleTotTotalIssueQty + " </td>";
                        str += "<td  style='font-weight:bold;text-align:right'> " + StyleTotTodayReceiveQty + " </td>";
                        str += "<td  style='font-weight:bold;text-align:right'> " + StyleTotTotalReceiveQty + " </td>";
                        str += "<td  style='font-weight:bold;text-align:right'> " + StyleTotBal + " </td>";
                        str += "<td  style='font-weight:bold;text-align:right'> " + StyleTotAltTodayIssueQty + " </td>";
                        str += "<td  style='font-weight:bold;text-align:right'> " + StyleTotAltTotalIssueQty + " </td>";
                        str += "<td  style='font-weight:bold;text-align:right'> " + StyleTotAltTodayReceiveQty + " </td>";
                        str += "<td  style='font-weight:bold;text-align:right'> " + StyleTotAltTotalReceiveQty + " </td>";
                        str += "<td  style='font-weight:bold;text-align:right'> " + StyleTotAltBal + " </td>";
                        str += "</tr>";

                        StyleTotOrderedQty = 0; StyleTotTodayIssueQty = 0; StyleTotTotalIssueQty = 0; StyleTotTodayReceiveQty = 0; StyleTotTotalReceiveQty = 0; StyleTotBal = 0;
                        StyleTotAltTodayIssueQty = 0; StyleTotAltTotalIssueQty = 0; StyleTotAltTodayReceiveQty = 0; StyleTotAltTotalReceiveQty = 0; StyleTotAltBal = 0;
                    }

                }


            }

            CountRow++;

            MainStyle = Row["STYLENO"].ToString();
            MainBuyer = Row["Name"].ToString();
            MainPrint = Row["PRINT_NAME"].ToString();
            MainColour = Row["COLOUR_NAME"].ToString();

            str += " <tr>  ";
            str += "<td style='font-weight:normal;text-align:left;vertical-align:top'> " + Row["FABRIC_NAME"].ToString() + " <br/>" + Row["Party"].ToString() + "</td>";
            str += "<td style='font-weight:normal;text-align:left'> " + Row["STYLENO"].ToString() + "</td>";
            str += "<td style='font-weight:normal;text-align:left'> " + Row["Name"].ToString() + " <br/> " + Row["QUANTITY"].ToString() + "  </td>";
            str += "<td style='font-weight:normal;text-align:left'> " + Row["COLOUR_NAME"].ToString() + "<br/>" + Row["PRINT_NAME"].ToString() + " " + Row["DESCRIPTION"].ToString() + "</td>";
            str += "<td style='font-weight:normal;text-align:right'>" + Row["FIRST_DELIVERY_DATE"].ToString() + " </td>";

            str += "<td  style='font-weight:normal;text-align:right'>" + Row["TodayIssueQty"].ToString() + " </td>";
            str += "<td  style='font-weight:normal;text-align:right'>" + Row["TodayIssueQty"].ToString() + " </td>";
            str += "<td  style='font-weight:normal;text-align:right'> " + Row["TotalIssueQty"].ToString() + " </td>";
            str += "<td  style='font-weight:normal;text-align:right'> " + Row["TodayReceiveQty"].ToString() + " </td>";
            str += "<td  style='font-weight:normal;text-align:right'> " + Row["TotalReceiveQty"].ToString() + " </td>";
            str += "<td  style='font-weight:normal;text-align:right'> " + Row["BalStitchQty"].ToString() + " </td>";

            str += "<td  style='font-weight:normal;text-align:right'> " + Row["TodayAltIssueQty"].ToString() + " </td>";
            str += "<td  style='font-weight:normal;text-align:right'> " + Row["TotalAltIssueQty"].ToString() + " </td>";
            str += "<td  style='font-weight:normal;text-align:right'> " + Row["TodayAltReceiveQty"].ToString() + " </td>";
            str += "<td  style='font-weight:normal;text-align:right'> " + Row["TotalAltReceiveQty"].ToString() + " </td>";
            str += "<td  style='font-weight:normal;text-align:right'> " + Row["BalAltReceiveQty"].ToString() + " </td>";

            str += "</tr>";


            TotTodayIssueQty += float.Parse(Row["TodayIssueQty"].ToString() == "" ? "0" : Row["TodayIssueQty"].ToString());
            TotTotalIssueQty += float.Parse(Row["TotalIssueQty"].ToString() == "" ? "0" : Row["TotalIssueQty"].ToString());
            TotTodayReceiveQty += float.Parse(Row["TodayReceiveQty"].ToString() == "" ? "0" : Row["TodayReceiveQty"].ToString());
            TotTotalReceiveQty += float.Parse(Row["TotalReceiveQty"].ToString() == "" ? "0" : Row["TotalReceiveQty"].ToString());
            TotBal += float.Parse(Row["BalStitchQty"].ToString() == "" ? "0" : Row["BalStitchQty"].ToString());

            TotAltTodayIssueQty += float.Parse(Row["TodayAltIssueQty"].ToString() == "" ? "0" : Row["TodayAltIssueQty"].ToString());
            TotAltTotalIssueQty += float.Parse(Row["TotalAltIssueQty"].ToString() == "" ? "0" : Row["TotalAltIssueQty"].ToString());
            TotAltTodayReceiveQty += float.Parse(Row["TodayAltReceiveQty"].ToString() == "" ? "0" : Row["TodayAltReceiveQty"].ToString());
            TotAltTotalReceiveQty += float.Parse(Row["TotalAltReceiveQty"].ToString() == "" ? "0" : Row["TotalAltReceiveQty"].ToString());
            TotAltBal += float.Parse(Row["BalAltReceiveQty"].ToString() == "" ? "0" : Row["BalAltReceiveQty"].ToString());
            TotOrderedQty += float.Parse(Row["QUANTITY"].ToString() == "" ? "0" : Row["QUANTITY"].ToString());



            StyleTotTodayIssueQty += float.Parse(Row["TodayIssueQty"].ToString() == "" ? "0" : Row["TodayIssueQty"].ToString());
            StyleTotTotalIssueQty += float.Parse(Row["TotalIssueQty"].ToString() == "" ? "0" : Row["TotalIssueQty"].ToString());
            StyleTotTodayReceiveQty += float.Parse(Row["TodayReceiveQty"].ToString() == "" ? "0" : Row["TodayReceiveQty"].ToString());
            StyleTotTotalReceiveQty += float.Parse(Row["TotalReceiveQty"].ToString() == "" ? "0" : Row["TotalReceiveQty"].ToString());
            StyleTotBal += float.Parse(Row["BalStitchQty"].ToString() == "" ? "0" : Row["BalStitchQty"].ToString());

            StyleTotAltTodayIssueQty += float.Parse(Row["TodayAltIssueQty"].ToString() == "" ? "0" : Row["TodayAltIssueQty"].ToString());
            StyleTotAltTotalIssueQty += float.Parse(Row["TotalAltIssueQty"].ToString() == "" ? "0" : Row["TotalAltIssueQty"].ToString());
            StyleTotAltTodayReceiveQty += float.Parse(Row["TodayAltReceiveQty"].ToString() == "" ? "0" : Row["TodayAltReceiveQty"].ToString());
            StyleTotAltTotalReceiveQty += float.Parse(Row["TotalAltReceiveQty"].ToString() == "" ? "0" : Row["TotalAltReceiveQty"].ToString());
            StyleTotAltBal += float.Parse(Row["BalAltReceiveQty"].ToString() == "" ? "0" : Row["BalAltReceiveQty"].ToString());
            StyleTotOrderedQty += float.Parse(Row["QUANTITY"].ToString() == "" ? "0" : Row["QUANTITY"].ToString());



        }


        str += " <tr style='Background-color:silver'>  ";
        str += "<td style='font-weight:bold;text-align:left;vertical-align:top'> </td>";
        str += "<td style='font-weight:bold;text-align:left'> Grand Total</td>";
        str += "<td style='font-weight:bold;text-align:left'> " + TotOrderedQty + "  </td>";
        str += "<td style='font-weight:bold;text-align:left'> </td>";
        str += "<td style='font-weight:bold;text-align:right'> </td>";
        str += "<td  style='font-weight:bold;text-align:right'></td>";
        str += "<td  style='font-weight:bold;text-align:right'> " + TotTodayIssueQty + " </td>";
        str += "<td  style='font-weight:bold;text-align:right'> " + TotTotalIssueQty + " </td>";
        str += "<td  style='font-weight:bold;text-align:right'> " + TotTodayReceiveQty + " </td>";
        str += "<td  style='font-weight:bold;text-align:right'> " + TotTotalReceiveQty + " </td>";
        str += "<td  style='font-weight:bold;text-align:right'> " + TotBal + " </td>";

        str += "<td  style='font-weight:bold;text-align:right'> " + TotAltTodayIssueQty + " </td>";
        str += "<td  style='font-weight:bold;text-align:right'> " + TotAltTotalIssueQty + " </td>";
        str += "<td  style='font-weight:bold;text-align:right'> " + TotAltTodayReceiveQty + " </td>";
        str += "<td  style='font-weight:bold;text-align:right'> " + TotAltTotalReceiveQty + " </td>";
        str += "<td  style='font-weight:bold;text-align:right'> " + TotAltBal + " </td>";
        str += "</tr>";

        str += " <tr style='Background-color:silver'>  ";
        str += "<td style='font-weight:bold;text-align:left;vertical-align:top'> </td>";
        str += "<td style='font-weight:bold;text-align:left'> Style Total</td>";
        str += "<td style='font-weight:bold;text-align:left'> " + StyleTotOrderedQty + "  </td>";
        str += "<td style='font-weight:bold;text-align:left'> </td>";
        str += "<td style='font-weight:bold;text-align:right'> </td>";
        str += "<td  style='font-weight:bold;text-align:right'></td>";
        str += "<td  style='font-weight:bold;text-align:right'> " + StyleTotTodayIssueQty + " </td>";
        str += "<td  style='font-weight:bold;text-align:right'> " + StyleTotTotalIssueQty + " </td>";
        str += "<td  style='font-weight:bold;text-align:right'> " + StyleTotTodayReceiveQty + " </td>";
        str += "<td  style='font-weight:bold;text-align:right'> " + StyleTotTotalReceiveQty + " </td>";
        str += "<td  style='font-weight:bold;text-align:right'> " + StyleTotBal + " </td>";
        str += "<td  style='font-weight:bold;text-align:right'> " + StyleTotAltTodayIssueQty + " </td>";
        str += "<td  style='font-weight:bold;text-align:right'> " + StyleTotAltTotalIssueQty + " </td>";
        str += "<td  style='font-weight:bold;text-align:right'> " + StyleTotAltTodayReceiveQty + " </td>";
        str += "<td  style='font-weight:bold;text-align:right'> " + StyleTotAltTotalReceiveQty + " </td>";
        str += "<td  style='font-weight:bold;text-align:right'> " + StyleTotAltBal + " </td>";
        str += "</tr>";
        str += " </table> ";

        HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
        HttpContext.Current.Response.Write(str);
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();
    }

    public DataSet GetData(string ReportType)
    {
        int ExcelType = 0;
        if (Request.QueryString["Export"] != null)
            ExcelType = 1;

        DataSet dt = new DataSet();
        string ProdPremises = Request.QueryString["ProdPremises"].ToString();
        string Premises = Request.QueryString["Premises"].ToString();
        string FDate = Request.QueryString["FDate"].ToString();
        string TDate = Request.QueryString["TDate"].ToString();
        //  string ReportType = Request.QueryString["PrintCopy"].ToString();
        string Buyer = Request.QueryString["Buyer"].ToString();
        string Style = Request.QueryString["Style"].ToString();
        string Key_Number = Request.QueryString["Key_Number"].ToString();
        string Segment ="";
        if (Request.QueryString["Segment"] != null)
            Segment = Request.QueryString["Segment"].ToString();


        string LoginName = Session["LoginName"].ToString();

        string str = "";

        if (Request.QueryString["Export"] != null && ReportType == "1")
        {
            str = "Sp_DailyFinishingReport_Test '" + Premises + "','" + FDate + "',5,'" + TDate + "',";
            str += "'" + Buyer + "','" + Style + "','" + Key_Number + "'";
            str += " ,'" + ProdPremises + "',0,'','" + LoginName + "'";
        }
        else
        {
            str = "Sp_DailyFinishingReport_Test '" + Premises + "','" + FDate + "'," + ReportType + ",'" + TDate + "',";
            str += "'" + Buyer + "','" + Style + "','" + Key_Number + "'";
            str += " ,'" + ProdPremises + "','" + ExcelType + "','" + Segment + "','" + LoginName + "'";
        }
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        return dt;
    }

}