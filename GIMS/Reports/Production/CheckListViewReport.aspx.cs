using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Printing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Web;
using GIMS.Models;

public partial class Reports_Production_CheckListViewReport : System.Web.UI.Page
{
    ReportDocument rd = new ReportDocument();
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
            string CompName = Session["CompanyName"].ToString();
            string CookieConnection = Session["CookieConnection"].ToString();
            string url = Reportportno + Request.RawUrl + "&Login=" + Login + "&CompName=" + CompName.Replace("&", "*") + "&CookieConnection=" + CookieConnection;
            Response.Redirect(url);
        }

        if (Session["LoginName"] == null)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expired Please Re-login');", true);
            CrystalReportViewer2.Visible = false;
        }
        else
        {
            string ReportType = "0";

            if (Request.QueryString["ReportType"] != null)
                ReportType = Request.QueryString["ReportType"].ToString();
            if (ReportType == "2")
            {
                LineWiseCheckListReport();
            }
            else
            {
                CrystalReportViewer2.Visible = true;
                DataTable dt = GetData();
                Print(dt);
            }

        }

    }
    private DataTable GetData()
    {
        string ReportType = "0";

        if (Request.QueryString["ReportType"] != null)
            ReportType = Request.QueryString["ReportType"].ToString();

        string LogiD = "";
        string Str = " Select ISNULL(max(LogID),0)+1 from Chklistdata ";
        LogiD = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).ToString();

        Str = " insert into Chklistdata(KEY_NUMBER,DT,LogID,UserName,Activity) values('" + Request.QueryString["key_number"].ToString() + "',GETDATE(),'" + LogiD + "','" + Session["LoginName"].ToString() + "','Start')";
        // SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str);

        DataTable dt = new DataTable();
        SqlParameter[] param = new SqlParameter[22];
        param[0] = new SqlParameter("@Dep_id", SqlDbType.VarChar);
        param[0].Value = Request.QueryString["JobCode"].ToString();
        param[1] = new SqlParameter("@FromDt", SqlDbType.VarChar);
        param[1].Value = Request.QueryString["DtFrom"].ToString();
        param[2] = new SqlParameter("@ToDt", SqlDbType.VarChar);
        param[2].Value = Request.QueryString["DtTo"].ToString();
        param[3] = new SqlParameter("@buyerId", SqlDbType.Int);
        param[3].Value = Request.QueryString["Buyer"].ToString();
        param[4] = new SqlParameter("@compcode", SqlDbType.VarChar);
        param[4].Value = Request.QueryString["CompCode"].ToString();
        param[5] = new SqlParameter("@key_number", SqlDbType.VarChar);
        param[5].Value = Request.QueryString["key_number"].ToString();
        param[6] = new SqlParameter("@Style", SqlDbType.VarChar);
        param[6].Value = Request.QueryString["Style"].ToString();
        param[7] = new SqlParameter("@fabric", SqlDbType.VarChar);
        param[7].Value = Request.QueryString["Fabric"].ToString();
        param[8] = new SqlParameter("@Print", SqlDbType.VarChar);
        param[8].Value = Request.QueryString["Print"].ToString();
        param[9] = new SqlParameter("@Colour", SqlDbType.VarChar);
        param[9].Value = Request.QueryString["Colour"].ToString();
        param[10] = new SqlParameter("@Quality", SqlDbType.VarChar);
        param[10].Value = Request.QueryString["Quality"].ToString();
        param[11] = new SqlParameter("@Edp_Number", SqlDbType.VarChar);
        param[11].Value = Request.QueryString["Edp_Number"].ToString();
        param[12] = new SqlParameter("@Party", SqlDbType.VarChar);
        param[12].Value = Request.QueryString["party"].ToString();
        param[13] = new SqlParameter("@unit", SqlDbType.VarChar);
        param[13].Value = Request.QueryString["unit"].ToString();
        param[14] = new SqlParameter("@mode", SqlDbType.Int);
        param[14].Value = int.Parse(Request.QueryString["mode"].ToString());
        param[15] = new SqlParameter("@mis", SqlDbType.Int);
        param[15].Value = int.Parse(Request.QueryString["mis"].ToString());
        param[16] = new SqlParameter("@User", SqlDbType.VarChar);
        param[16].Value = Session["LoginName"].ToString();
        param[17] = new SqlParameter("@ChallanType", SqlDbType.Int);
        param[17].Value = int.Parse(Request.QueryString["ChallanType"].ToString());

        param[18] = new SqlParameter("@LogID", SqlDbType.Int);
        param[18].Value = int.Parse(LogiD);

        param[19] = new SqlParameter("@Descript", SqlDbType.VarChar);
        param[19].Value = Request.QueryString["Descript"].ToString();

        param[20] = new SqlParameter("@LoginCompcode", SqlDbType.VarChar);
        param[20].Value = Session["CookieConnection"].ToString();

        param[21] = new SqlParameter("@Groups", SqlDbType.VarChar);
        param[21].Value = Request.QueryString["Group"].ToString();

        if (ReportType == "0")
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_CheckListAll", param).Tables[0];
        else if (ReportType == "1")
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_CheckListAll1", param).Tables[0];
        else if (ReportType == "3")
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_CheckListAll1", param).Tables[1];

        string StrArr = "";
        for (int i = 0; i < param.Length; i++)
        {
            if (param[i].SqlDbType == SqlDbType.Float || param[i].SqlDbType == SqlDbType.Int)
                StrArr += param[i].SqlValue + ",";
            else
                StrArr += "'" + param[i].SqlValue + "',";
        }
        StrArr = "sp_CheckListAll " + StrArr;
        StrArr = StrArr.Remove(StrArr.Length - 1);

        Str = " insert into Chklistdata(KEY_NUMBER,DT,LogID,UserName,Activity) values('" + Request.QueryString["key_number"].ToString() + "',GETDATE(),'" + LogiD + "','" + Session["LoginName"].ToString() + "','End')";

        // SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str);
        //Str = " Select * from Chklistdata where LogID = 76 order by Sr_no  ";
        //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str).Tables[0];
        return dt;
    }

    public void Print(DataTable dt)
    {
        try
        {
            string Period = "From Dt : " + Request.QueryString["DtFrom"].ToString() + " To  :" + Request.QueryString["DtTo"].ToString();

            Session["ReportDocument"] = dt;
            if (Session.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myScript", "alert('Session has been expired !');", true);
                return;
            }
            var Excel = "0";
            if (Request.QueryString["Excel"] != null)
            {
                Excel = Request.QueryString["Excel"].ToString();
            }

            string ReportType = "0";

            if (Request.QueryString["ReportType"] != null)
                ReportType = Request.QueryString["ReportType"].ToString();

            if (Excel == "0")
            {
                rd = new ReportDocument();
                if (ReportType == "0")
                {
                    rd.Load(Server.MapPath("CheckList.rpt"));
                }
                else if (ReportType == "1")
                {
                    rd.Load(Server.MapPath("PrdCheckListStyleMonth.rpt"));
                }

                var Summary = "0";
                if (Request.QueryString["Summary"] != null)
                    Summary = Request.QueryString["Summary"].ToString();

                rd.Database.Tables[0].SetDataSource(dt);
                if (ReportType == "0")
                {
                    rd.SetParameterValue("CHHead", Session["CompanyName"].ToString());
                    rd.SetParameterValue("TDate", Request.QueryString["DtTo"].ToString());
                    rd.SetParameterValue("FDate", Request.QueryString["DtFrom"].ToString());
                    rd.SetParameterValue("PrintedBy", Session["LoginName"].ToString());
                    rd.SetParameterValue("Summary", Summary);
                }
                else if (ReportType == "1")
                {

                    rd.SetParameterValue("Company", Session["CompanyName"].ToString());
                    rd.SetParameterValue("PERIOD", Period);
                    rd.SetParameterValue("PrintBy", Session["LoginName"].ToString());
                    rd.SetParameterValue("Location", "");

                    DataView view = new DataView(dt);
                    DataTable distinctMonth = view.ToTable(true, "Mnth");
                    DataTable distinctPremises = view.ToTable(true, "Premises");

                    for (int I = 0; I < 12; I++)
                    {
                        int MCount = I + 1;
                        if (MCount <= distinctMonth.Rows.Count)
                        {
                            rd.SetParameterValue("M" + MCount, distinctMonth.Rows[I][0].ToString());
                        }
                        else
                        {
                            rd.SetParameterValue("M" + MCount, "");
                        }
                    }
                    if (distinctPremises.Rows.Count == 1)
                        rd.SetParameterValue("Premises", distinctPremises.Rows[0][0].ToString());
                    else
                    {
                        rd.SetParameterValue("Premises", "");
                    }
                }
                 

                General.CreateReportLog(rd.FileName);

                //   rd.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "CrReport");
                System.IO.Stream oStream = null;
                byte[] byteArray = null;
                oStream = rd.ExportToStream(ExportFormatType.PortableDocFormat);
                byteArray = new byte[oStream.Length];
                oStream.Read(byteArray, 0, Convert.ToInt32(oStream.Length - 1));
                Response.ClearContent();
                Response.ClearHeaders();
                Response.ContentType = "application/pdf";
                Response.BinaryWrite(byteArray);
                Response.Flush();
                //  Response.Close();
                rd.Close();
                rd.Dispose();

            }
            else if (ReportType == "0")
            {
                DailyCheckListExcelExport(dt);
            }
            else if (ReportType == "3")
            {
                MonthlyCheckListExcelEdit(dt, Period);
            }
            else
            {
                MonthlyCheckListExcelExport(dt, Period);
            }

            //rd.ExportToHttpResponse(ExportFormatType.ExcelRecord, System.Web.HttpContext.Current.Response, false, "CheckList");

            //CrystalReportViewer2.ReportSource = rd;
            //   CrystalReportViewer2.RefreshReport();
            //CrystalReportSource1.ReportDocument.Close();
            //CrystalReportSource1.Dispose();
            //GC.Collect();



        }
        catch
        {

        }


    }
    protected void Page_Init(object sender, EventArgs e)
    {
        // rd.Close();
        //rd.Dispose();
        // GC.Collect();
        //if (Session["ReportDocument"] != null && Session["LoginName"] != null)
        //{
        //    CrystalReportSource1.ReportDocument.Database.Tables[0].SetDataSource(Session["ReportDocument"]);
        //}
    }
    void DailyCheckListExcelExport(DataTable ds)
    {
        DataView dv = ds.DefaultView;
        dv.Sort = "POPROCESSTYPE asc,STYLENO  asc, PNAME asc,COUNTRY asc,DESCRIPTION asc,Ch_Ord_No asc";
        ds = null;
        ds = dv.ToTable();

        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=CheckListReport.xls");
        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

        string CompanyName = "";
        if (Session["CompanyName"] != null)
        {
            CompanyName = Session["CompanyName"].ToString();
        }

        string str = "<table style='font-size:16px; border-collapse: collapse;' border='1' cellspacing=0; width='100%' > <tr>";
        str += "   <td style='font-size:20px;border:none' colspan='12'><Strong>   <Center> " + CompanyName + "</Center> </Strong>  </td>";
        str += "   <td style='font-size:20px;border:none' colspan='7'><Strong>   <Center> Checklist </Center> </Strong>  </td>";
        str += "  </tr>";

        str += " <tr style='background-color:silver'>  ";
        str += "<td  style='font-weight:bold;text-align:left;vertical-align:top'> Challan# </td>";
        str += "<td  style='font-weight:bold;text-align:left;vertical-align:top'> Challan Date  </td>";
        str += "<td  style='font-weight:bold;text-align:left;vertical-align:top'> Party Name </td>";
        str += "<td  colspan='15' style='font-weight:bold;text-align:center;vertical-align:top'> Size Ratio  </td>";
        str += "<td  style='font-weight:bold;text-align:center;vertical-align:top'>  Total  </td>";
        str += "</tr>";



        var MainPoprocessType = ""; var MainBuyer = ""; var MainStyle = ""; var MainCountry = ""; var MainItem = "";
        float TotS1 = 0; float TotS2 = 0; float TotS3 = 0; float TotS4 = 0; float TotS5 = 0; float TotS6 = 0; float TotS7 = 0; float TotS8 = 0; float TotS9 = 0;
        float TotS10 = 0; float TotS11 = 0; float TotS12 = 0; float TotS13 = 0; float TotS14 = 0; float TotS15 = 0; float TotTotal = 0;

        var CountRow = 0;
        foreach (DataRow Row in ds.Rows)
        {
            if (MainPoprocessType != Row["POPROCESSTYPE"].ToString())
            {
                //if (MainBuyer != Row["PNAME"].ToString() && MainStyle != Row["STYLENO"].ToString()
                //       || MainCountry != Row["COUNTRY"].ToString() || MainItem != Row["DESCRIPTION"].ToString())
                str += " <tr style='background-color:silver'>  ";
                str += "<td  colspan='19' style='font-weight:bold;text-align:center;vertical-align:top'> " + Row["POPROCESSTYPE"].ToString() + "  </td>";
                str += "</tr>";
            }

            if (MainStyle != Row["STYLENO"].ToString())
            {


                if (CountRow > 0)
                {
                    str += " <tr>  ";
                    str += "<td style='font-weight:bold;text-align:left'> " + MainPoprocessType + "</td>";
                    str += "<td style='font-weight:bold;text-align:left' colspan='2'>( " + MainStyle + " ) Total===>> </td>";
                    str += "<td style='font-weight:bold;text-align:center'> " + TotS1 + "</td>";
                    str += "<td style='font-weight:bold;text-align:center'> " + TotS2 + "</td>";
                    str += "<td style='font-weight:bold;text-align:center'> " + TotS3 + "</td>";
                    str += "<td style='font-weight:bold;text-align:center'> " + TotS4 + "</td>";
                    str += "<td style='font-weight:bold;text-align:center'> " + TotS5 + "</td>";
                    str += "<td style='font-weight:bold;text-align:center'> " + TotS6 + "</td>";
                    str += "<td style='font-weight:bold;text-align:center'> " + TotS7 + "</td>";
                    str += "<td style='font-weight:bold;text-align:center'> " + TotS8 + "</td>";
                    str += "<td style='font-weight:bold;text-align:center'> " + TotS9 + "</td>";
                    str += "<td style='font-weight:bold;text-align:center'> " + TotS10 + "</td>";
                    str += "<td style='font-weight:bold;text-align:center'> " + TotS11 + "</td>";
                    str += "<td style='font-weight:bold;text-align:center'> " + TotS12 + "</td>";
                    str += "<td style='font-weight:bold;text-align:center'> " + TotS13 + "</td>";
                    str += "<td style='font-weight:bold;text-align:center'> " + TotS14 + "</td>";
                    str += "<td style='font-weight:bold;text-align:center'> " + TotS15 + "</td>";
                    str += "<td style='font-weight:bold;text-align:right'>" + TotTotal + " </td>";
                    str += "</tr>";

                }





                str += " <tr>  ";
                str += "<td style='font-weight:bold;text-align:left;border:none'> Buyer Name : " + Row["PNAME"].ToString() + "</td>";
                str += "<td style='font-weight:bold;text-align:left;border:none' colspan='2'> Style# : " + Row["STYLENO"].ToString() + " </td>";
                str += "<td style='font-weight:bold;text-align:left;border:none' colspan='8'>Country : " + Row["COUNTRY"].ToString() + " </td>";
                str += "<td style='font-weight:bold;text-align:left;border:none' colspan='8'>Item : " + Row["DESCRIPTION"].ToString() + " </td>";
                str += "</tr>";

                str += " <tr>  ";
                str += "<td style='font-weight:normal;text-align:left'> </td>";
                str += "<td style='font-weight:normal;text-align:left'> </td>";
                str += "<td style='font-weight:normal;text-align:left'> </td>";
                str += "<td style='font-weight:bold;text-align:center'> " + Row["S_S1"].ToString() + "</td>";
                str += "<td style='font-weight:bold;text-align:center'> " + Row["S_S2"].ToString() + "</td>";
                str += "<td style='font-weight:bold;text-align:center'> " + Row["S_S3"].ToString() + "</td>";
                str += "<td style='font-weight:bold;text-align:center'> " + Row["S_S4"].ToString() + "</td>";
                str += "<td style='font-weight:bold;text-align:center'> " + Row["S_S5"].ToString() + "</td>";
                str += "<td style='font-weight:bold;text-align:center'> " + Row["S_S6"].ToString() + "</td>";
                str += "<td style='font-weight:bold;text-align:center'> " + Row["S_S7"].ToString() + "</td>";
                str += "<td style='font-weight:bold;text-align:center'> " + Row["S_S8"].ToString() + "</td>";
                str += "<td style='font-weight:bold;text-align:center'> " + Row["S_S9"].ToString() + "</td>";
                str += "<td style='font-weight:bold;text-align:center'> " + Row["S_S10"].ToString() + "</td>";
                str += "<td style='font-weight:bold;text-align:center'> " + Row["S_S11"].ToString() + "</td>";
                str += "<td style='font-weight:bold;text-align:center'> " + Row["S_S12"].ToString() + "</td>";
                str += "<td style='font-weight:bold;text-align:center'> " + Row["S_S13"].ToString() + "</td>";
                str += "<td style='font-weight:bold;text-align:center'> " + Row["S_S14"].ToString() + "</td>";
                str += "<td style='font-weight:bold;text-align:center'> " + Row["S_S15"].ToString() + "</td>";
                str += "<td style='font-weight:bold;text-align:right'>Total </td>";

                str += "</tr>";



                TotS1 = 0;
                TotS2 = 0;
                TotS3 = 0;
                TotS4 = 0;
                TotS5 = 0;
                TotS6 = 0;
                TotS7 = 0;
                TotS8 = 0;
                TotS9 = 0;
                TotS10 = 0;
                TotS11 = 0;
                TotS12 = 0;
                TotS13 = 0;
                TotS14 = 0;
                TotS15 = 0;
                TotTotal = 0;

            }

            MainPoprocessType = Row["POPROCESSTYPE"].ToString();
            MainBuyer = Row["PNAME"].ToString();
            MainStyle = Row["STYLENO"].ToString();
            MainCountry = Row["COUNTRY"].ToString();
            MainItem = Row["DESCRIPTION"].ToString();

            CountRow++;

            str += " <tr>  ";
            str += "<td style='font-weight:normal;text-align:left'> " + Row["Ch_Ord_No"].ToString() + "</td>";
            str += "<td style='font-weight:normal;text-align:left'> " + Convert.ToDateTime(Row["Ch_Ord_Dt"]).ToString("dd-MMM-yyyy") + "</td>";
            str += "<td style='font-weight:normal;text-align:left'> " + Row["PARTY"].ToString() + "</td>";
            str += "<td style='font-weight:normal;text-align:center'> " + Row["S1"].ToString() + "</td>";
            str += "<td style='font-weight:normal;text-align:center'> " + Row["S2"].ToString() + "</td>";
            str += "<td style='font-weight:normal;text-align:center'> " + Row["S3"].ToString() + "</td>";
            str += "<td style='font-weight:normal;text-align:center'> " + Row["S4"].ToString() + "</td>";
            str += "<td style='font-weight:normal;text-align:center'> " + Row["S5"].ToString() + "</td>";
            str += "<td style='font-weight:normal;text-align:center'> " + Row["S6"].ToString() + "</td>";
            str += "<td style='font-weight:normal;text-align:center'> " + Row["S7"].ToString() + "</td>";
            str += "<td style='font-weight:normal;text-align:center'> " + Row["S8"].ToString() + "</td>";
            str += "<td style='font-weight:normal;text-align:center'> " + Row["S9"].ToString() + "</td>";
            str += "<td style='font-weight:normal;text-align:center'> " + Row["S10"].ToString() + "</td>";
            str += "<td style='font-weight:normal;text-align:center'> " + Row["S11"].ToString() + "</td>";
            str += "<td style='font-weight:normal;text-align:center'> " + Row["S12"].ToString() + "</td>";
            str += "<td style='font-weight:normal;text-align:center'> " + Row["S13"].ToString() + "</td>";
            str += "<td style='font-weight:normal;text-align:center'> " + Row["S14"].ToString() + "</td>";
            str += "<td style='font-weight:normal;text-align:center'> " + Row["S15"].ToString() + "</td>";
            float TotalQty = 0;

            TotalQty = float.Parse(Row["S1"].ToString()) + float.Parse(Row["S2"].ToString()) + float.Parse(Row["S3"].ToString()) + float.Parse(Row["S4"].ToString());
            TotalQty += float.Parse(Row["S5"].ToString()) + float.Parse(Row["S6"].ToString()) + float.Parse(Row["S7"].ToString());
            TotalQty += float.Parse(Row["S8"].ToString()) + float.Parse(Row["S9"].ToString()) + float.Parse(Row["S10"].ToString()) + float.Parse(Row["S11"].ToString());
            TotalQty += float.Parse(Row["S12"].ToString()) + float.Parse(Row["S13"].ToString()) + float.Parse(Row["S14"].ToString()) + float.Parse(Row["S15"].ToString());

            str += "<td style='font-weight:normal;text-align:right'> " + TotalQty.ToString() + "</td>";
            str += "</tr>";

            TotS1 += float.Parse(Row["S1"].ToString());
            TotS2 += float.Parse(Row["S2"].ToString());
            TotS3 += float.Parse(Row["S3"].ToString());
            TotS4 += float.Parse(Row["S4"].ToString());
            TotS5 += float.Parse(Row["S5"].ToString());
            TotS6 += float.Parse(Row["S6"].ToString());
            TotS7 += float.Parse(Row["S7"].ToString());
            TotS8 += float.Parse(Row["S8"].ToString());
            TotS9 += float.Parse(Row["S9"].ToString());
            TotS10 += float.Parse(Row["S10"].ToString());
            TotS11 += float.Parse(Row["S11"].ToString());
            TotS12 += float.Parse(Row["S12"].ToString());
            TotS13 += float.Parse(Row["S13"].ToString());
            TotS14 += float.Parse(Row["S14"].ToString());
            TotS15 += float.Parse(Row["S15"].ToString());
            TotTotal += TotalQty;

        }


        str += " <tr>  ";
        str += "<td style='font-weight:bold;text-align:left'> " + MainPoprocessType + "</td>";
        str += "<td style='font-weight:bold;text-align:left' colspan='2'>( " + MainStyle + " ) Total===>> </td>";
        str += "<td style='font-weight:bold;text-align:center'> " + TotS1 + "</td>";
        str += "<td style='font-weight:bold;text-align:center'> " + TotS2 + "</td>";
        str += "<td style='font-weight:bold;text-align:center'> " + TotS3 + "</td>";
        str += "<td style='font-weight:bold;text-align:center'> " + TotS4 + "</td>";
        str += "<td style='font-weight:bold;text-align:center'> " + TotS5 + "</td>";
        str += "<td style='font-weight:bold;text-align:center'> " + TotS6 + "</td>";
        str += "<td style='font-weight:bold;text-align:center'> " + TotS7 + "</td>";
        str += "<td style='font-weight:bold;text-align:center'> " + TotS8 + "</td>";
        str += "<td style='font-weight:bold;text-align:center'> " + TotS9 + "</td>";
        str += "<td style='font-weight:bold;text-align:center'> " + TotS10 + "</td>";
        str += "<td style='font-weight:bold;text-align:center'> " + TotS11 + "</td>";
        str += "<td style='font-weight:bold;text-align:center'> " + TotS12 + "</td>";
        str += "<td style='font-weight:bold;text-align:center'> " + TotS13 + "</td>";
        str += "<td style='font-weight:bold;text-align:center'> " + TotS14 + "</td>";
        str += "<td style='font-weight:bold;text-align:center'> " + TotS15 + "</td>";
        str += "<td style='font-weight:bold;text-align:right'>" + TotTotal + " </td>";
        str += "</tr>";

        str += " </table> ";




        HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
        HttpContext.Current.Response.Write(str);
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();



    }
    void MonthlyCheckListExcelExport(DataTable ds, string Period)
    {

        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=StyleCheckListReport.xls");
        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

        string CompanyName = "";
        if (Session["CompanyName"] != null)
        {
            CompanyName = Session["CompanyName"].ToString();
        }

        string str = "<table style='font-size:16px; border-collapse: collapse;' border='1' cellspacing=0; width='100%' >";
        str += "  <tr>  <td style='font-size:20px;border:none' colspan='15'><Strong>   <Center> " + CompanyName + "</Center> </Strong>  </td>";
        //    str += "   <td style='font-size:20px;border:none' colspan='4'><Strong>   <Center> Checklist </Center> </Strong>  </td>";
        str += "  </tr>";

        str += "  <tr>  <td style='font-size:15px;border:none' colspan='15'><Strong>   <Center> " + Period + "</Center> </Strong>  </td>";
        // str += "   <td style='font-size:20px;border:none' colspan='4'> </td>";
        str += "  </tr>";


        str += " <tr style='background-color:silver'>  ";
        str += "<td  style='font-weight:bold;text-align:left;vertical-align:top'> Key# </td>";
        str += "<td  style='font-weight:bold;text-align:left;vertical-align:top'> Buyer </td>";

        DataView viewMonth = new DataView(ds);
        DataTable distinctMnth = viewMonth.ToTable(true, "Mnth");

        for (int M = 0; M < distinctMnth.Rows.Count; M++)
        {
            str += "<td  style='font-weight:bold;text-align:left;vertical-align:top'> " + distinctMnth.Rows[M]["Mnth"].ToString() + "  </td>";
        }
        for (int M = distinctMnth.Rows.Count; M < 12; M++)
        {
            str += "<td  style='font-weight:bold;text-align:left;vertical-align:top'></td>";
        }

        str += "<td  style='font-weight:bold;text-align:left;vertical-align:top'>Total</td>";
        str += "</tr>";




        DataView view = new DataView(ds);
        DataTable distinctPOPROCESSTYPE = view.ToTable(true, "POPROCESSTYPE");

        for (int p = 0; p < distinctPOPROCESSTYPE.Rows.Count; p++)
        {
            // DataView viewBuyer = new DataView(ds);
            DataView viewBuyer = new DataView(ds);
            viewBuyer.RowFilter = "POPROCESSTYPE ='" + distinctPOPROCESSTYPE.Rows[p]["POPROCESSTYPE"] + "'";

            str += " <tr>  ";
            str += "<td style='font-weight:bold;text-align:left;font-size:18px;' colspan='15'> " + distinctPOPROCESSTYPE.Rows[p]["POPROCESSTYPE"].ToString() + "</td>";
            str += " </tr>  ";
            viewBuyer.Sort = "PNAME asc";

            DataTable distinctBuyer = viewBuyer.ToTable(true, "PNAME");

            for (int B = 0; B < distinctBuyer.Rows.Count; B++)
            {
                DataView viewSTYLENO = new DataView(ds);
                viewSTYLENO.RowFilter = "PNAME ='" + distinctBuyer.Rows[B]["PNAME"] + "' and POPROCESSTYPE ='" + distinctPOPROCESSTYPE.Rows[p]["POPROCESSTYPE"] + "'";

                str += " <tr style='background-color:#CCC'>  ";
                str += "<td style='font-weight:bold;text-align:left;font-size:10px;' colspan='15'> " + distinctBuyer.Rows[B]["PNAME"].ToString() + "</td>";
                str += " </tr>  ";

                viewSTYLENO.Sort = "STYLENO asc";
                //  DataView viewSTYLENO = new DataView(ds);

                DataTable distinctSTYLENO = viewSTYLENO.ToTable(true, "STYLENO", "Key_Number");
                for (int S = 0; S < distinctSTYLENO.Rows.Count; S++)
                {
                    str += " <tr>  ";
                    str += "<td style='font-weight:normal;text-align:left'> " + distinctSTYLENO.Rows[S]["Key_number"].ToString() + "</td>";
                    str += "<td style='font-weight:normal;text-align:left'> " + distinctSTYLENO.Rows[S]["STYLENO"].ToString() + "</td>";
                    float RowWiseTotal = 0;
                    for (int M = 0; M < distinctMnth.Rows.Count; M++)
                    {
                        float TotQty = 0;
                        DataView viewMonthWiseQty = new DataView(ds);
                        viewMonthWiseQty.RowFilter = "PNAME ='" + distinctBuyer.Rows[B]["PNAME"] + "' and POPROCESSTYPE ='" + distinctPOPROCESSTYPE.Rows[p]["POPROCESSTYPE"] + "' and Mnth='" + distinctMnth.Rows[M]["Mnth"].ToString() + "' and  STYLENO='" + distinctSTYLENO.Rows[S]["STYLENO"].ToString() + "'";
                        if (viewMonthWiseQty.ToTable().Rows.Count > 0)
                        {
                            object toS1 = viewMonthWiseQty.ToTable().Compute("Sum(s1)", "");
                            object toS2 = viewMonthWiseQty.ToTable().Compute("Sum(s2)", "");
                            object toS3 = viewMonthWiseQty.ToTable().Compute("Sum(s3)", "");
                            object toS4 = viewMonthWiseQty.ToTable().Compute("Sum(s4)", "");
                            object toS5 = viewMonthWiseQty.ToTable().Compute("Sum(s5)", "");
                            object toS6 = viewMonthWiseQty.ToTable().Compute("Sum(s6)", "");
                            object toS7 = viewMonthWiseQty.ToTable().Compute("Sum(s7)", "");
                            object toS8 = viewMonthWiseQty.ToTable().Compute("Sum(s8)", "");
                            object toS9 = viewMonthWiseQty.ToTable().Compute("Sum(s9)", "");
                            object toS10 = viewMonthWiseQty.ToTable().Compute("Sum(s10)", "");
                            object toS11 = viewMonthWiseQty.ToTable().Compute("Sum(s11)", "");
                            object toS12 = viewMonthWiseQty.ToTable().Compute("Sum(s12)", "");
                            object toS13 = viewMonthWiseQty.ToTable().Compute("Sum(s13)", "");
                            object toS14 = viewMonthWiseQty.ToTable().Compute("Sum(s14)", "");
                            object toS15 = viewMonthWiseQty.ToTable().Compute("Sum(s15)", "");

                            TotQty = float.Parse(toS1.ToString()) + float.Parse(toS2.ToString()) + float.Parse(toS3.ToString()) + float.Parse(toS4.ToString()) + float.Parse(toS5.ToString()) + float.Parse(toS6.ToString()) + float.Parse(toS7.ToString()) + float.Parse(toS8.ToString()) + float.Parse(toS9.ToString()) + float.Parse(toS10.ToString()) + float.Parse(toS11.ToString()) + float.Parse(toS12.ToString()) + float.Parse(toS13.ToString()) + float.Parse(toS14.ToString()) + float.Parse(toS15.ToString());

                            RowWiseTotal += TotQty;
                        }

                        str += "<td  style='font-weight:normal;text-align:right;vertical-align:top'> " + TotQty + "  </td>";
                    }
                    for (int M = distinctMnth.Rows.Count; M < 12; M++)
                    {
                        str += "<td  style='font-weight:bold;text-align:left;vertical-align:top'></td>";
                    }

                    str += "<td  style='font-weight:normal;text-align:right;vertical-align:top'>" + RowWiseTotal + "</td>";
                    str += " </tr>  ";
                }
            }

        }

        str += " </table> ";



        HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
        HttpContext.Current.Response.Write(str);
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();



    }
    void LineWiseCheckListReport()
    {
        DataTable dt = new DataTable();
        SqlParameter[] param = new SqlParameter[9];

        param[0] = new SqlParameter("@Dep_id", SqlDbType.VarChar);
        param[0].Value = Request.QueryString["JobCode"].ToString();

        param[1] = new SqlParameter("@FromDt", SqlDbType.VarChar);
        param[1].Value = Request.QueryString["DtFrom"].ToString();

        param[2] = new SqlParameter("@ToDt", SqlDbType.VarChar);
        param[2].Value = Request.QueryString["DtTo"].ToString();

        param[3] = new SqlParameter("@buyerId", SqlDbType.Int);
        param[3].Value = Request.QueryString["Buyer"].ToString();

        param[4] = new SqlParameter("@compcode", SqlDbType.VarChar);
        param[4].Value = Request.QueryString["CompCode"].ToString();

        param[5] = new SqlParameter("@key_number", SqlDbType.VarChar);
        param[5].Value = Request.QueryString["key_number"].ToString();

        param[6] = new SqlParameter("@Style", SqlDbType.VarChar);
        param[6].Value = Request.QueryString["Style"].ToString();


        param[7] = new SqlParameter("@ChallanType", SqlDbType.Int);
        param[7].Value = int.Parse(Request.QueryString["ChallanType"].ToString());

        param[8] = new SqlParameter("@SortBy", SqlDbType.Int);
        param[8].Value = int.Parse(Request.QueryString["SortBy"].ToString());


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_OLLineWiseCheckList", param).Tables[0];
        if (Request.QueryString["Excel"] != null && Request.QueryString["Excel"].ToString() != "0")
        {
            HttpContext.Current.Response.Buffer = true;
            HttpContext.Current.Response.ContentType = "application/ms-excel";
            HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
            HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=LineWiseCheckListReport.xls");
            HttpContext.Current.Response.Charset = "utf-8";
            HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");
        }

        LtrLineWiseChcklist.Text = "";
        string str = "<div  id='DvReport'><div style='text-align:center;font-weight:bold;font-size:14px;'>";
        str += " Line Wise CheckList";
        if (Request.QueryString["Excel"] == null || Request.QueryString["Excel"].ToString() == "0")
            str += "   <img onclick='printpage(\"DvReport\");' src='/images/Print.png' style='width:25px;height:25px;float:right' class='print' />";
        str += " </div>";

        str += "<table style='border-collapse: collapse;' border='1' cellspacing=0; width='100%;font-family:Calibri' border='1' >";
        str += "  <tr> ";
        str += "  <td style='font-size:12px;text-align:right;padding-right:5px;width:30px;'><Strong>   S.No.  </Strong>  </td>";
        str += "  <td style='font-size:12px;text-align:left;padding-left:5px;width:80px;'><Strong>  Premises  </Strong>  </td>";
        str += "  <td style='font-size:12px;text-align:left;padding-left:5px;width:80px;'><Strong>   Date  </Strong>  </td>";
        str += "  <td style='font-size:12px;text-align:left;padding-left:5px;width:250px;'><Strong>   Party  </Strong>  </td>";
        str += "  <td style='font-size:12px;text-align:left;padding-left:5px;'><Strong>   STYLE NO  </Strong>  </td>";
        str += "  <td style='font-size:12px;text-align:right;padding-right:5px;width:60px;'><Strong>   Working Hour  </Strong>  </td>";
        str += "  <td style='font-size:12px;text-align:left;padding-left:5px;width:50px;'><Strong>   Line No.  </Strong>  </td>";
        str += "  <td style='font-size:12px;text-align:right;padding-right:5px;width:60px;'><Strong>   Qty  </Strong>  </td>";
        str += "  </tr>";


        int RowNo = 0, totalqty = 0;
        string ChangeGroupData = "", GroupData = "";
        foreach (DataRow DrItem in dt.Rows)
        {
            RowNo++;
            if (int.Parse(Request.QueryString["SortBy"].ToString()) == 0)
            {
                GroupData = DrItem["STYLENO"].ToString();
            }
            else
            {
                GroupData = DrItem["lineNo"].ToString();
            }

            if (ChangeGroupData != GroupData)
            {
                if (RowNo != 1)
                {
                    str += "  <tr> ";
                    str += "<td  style='font-weight:normal;text-align:right;vertical-align:top;font-size:12px;padding-right:5px'> </td>";
                    str += "<td  style='font-weight:normal;text-align:left;vertical-align:top;font-size:12px;padding-left:5px'>  </td>";
                    str += "<td  style='font-weight:normal;text-align:left;vertical-align:top;font-size:12px;padding-left:5px'>  </td>";
                    str += "<td  style='font-weight:normal;text-align:left;vertical-align:top;font-size:12px;padding-left:5px'>  </td>";
                    str += "<td  style='font-weight:normal;text-align:left;vertical-align:top;font-size:12px;padding-left:5px'>  </td>";
                    str += "<td  style='font-weight:normal;text-align:right;vertical-align:top;font-size:12px;padding-right:5px'>   </td>";
                    str += "<td  style='font-weight:normal;text-align:left;vertical-align:top;font-size:12px;padding-left:5px;font-weight: bold;'> Total </td>";
                    str += "<td  style='font-weight:normal;text-align:right;vertical-align:top;font-size:12px;padding-right:5px;font-weight: bold;'> " + totalqty + "  </td>";
                    str += "  </tr>";
                }

                if (int.Parse(Request.QueryString["SortBy"].ToString()) == 0)
                {
                    ChangeGroupData = DrItem["STYLENO"].ToString();
                }
                else
                {
                    ChangeGroupData = DrItem["lineNo"].ToString();
                }
                totalqty = 0;
            }

            str += "  <tr> ";
            str += "<td  style='font-weight:normal;text-align:right;vertical-align:top;font-size:12px;padding-right:5px'> " + RowNo + "  </td>";
            str += "<td  style='font-weight:normal;text-align:left;vertical-align:top;font-size:12px;padding-left:5px'> " + DrItem["PREMISES"] + "  </td>";
            str += "<td  style='font-weight:normal;text-align:left;vertical-align:top;font-size:12px;padding-left:5px'> " + DrItem["Ch_Ord_Dt"] + "  </td>";
            str += "<td  style='font-weight:normal;text-align:left;vertical-align:top;font-size:12px;padding-left:5px'> " + DrItem["Party"] + "  </td>";
            str += "<td  style='font-weight:normal;text-align:left;vertical-align:top;font-size:12px;padding-left:5px'> " + DrItem["STYLENO"] + "  </td>";
            str += "<td  style='font-weight:normal;text-align:right;vertical-align:top;font-size:12px;padding-right:5px'> " + DrItem["Hour_no"] + "  </td>";
            str += "<td  style='font-weight:normal;text-align:left;vertical-align:top;font-size:12px;padding-left:5px'> " + DrItem["lineNo"] + "  </td>";
            str += "<td  style='font-weight:normal;text-align:right;vertical-align:top;font-size:12px;padding-right:5px'> " + DrItem["Qty"] + "  </td>";
            str += "  </tr>";
            totalqty += int.Parse(DrItem["Qty"].ToString());
        }
        str += "<tr> ";
        str += "<td  style='font-weight:normal;text-align:right;vertical-align:top;font-size:12px;padding-right:5px'> </td>";
        str += "<td  style='font-weight:normal;text-align:left;vertical-align:top;font-size:12px;padding-left:5px'>  </td>";
        str += "<td  style='font-weight:normal;text-align:left;vertical-align:top;font-size:12px;padding-left:5px'>  </td>";
        str += "<td  style='font-weight:normal;text-align:left;vertical-align:top;font-size:12px;padding-left:5px'>  </td>";
        str += "<td  style='font-weight:normal;text-align:left;vertical-align:top;font-size:12px;padding-left:5px'>  </td>";
        str += "<td  style='font-weight:normal;text-align:right;vertical-align:top;font-size:12px;padding-right:5px'>   </td>";
        str += "<td  style='font-weight:normal;text-align:left;vertical-align:top;font-size:12px;padding-left:5px;font-weight: bold;'> Total </td>";
        str += "<td  style='font-weight:normal;text-align:right;vertical-align:top;font-size:12px;padding-right:5px;font-weight: bold;'> " + totalqty + "  </td>";
        str += "</tr>";

        str += "  </table></div>";

        if (Request.QueryString["Excel"] == null || Request.QueryString["Excel"].ToString() == "0")
        {
            LtrLineWiseChcklist.Text = str;
        }
        else
        {
            HttpContext.Current.Response.Write("<font style='font-family:Calibri;'>");
            HttpContext.Current.Response.Write(str);
            HttpContext.Current.Response.Write("</font>");
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.End();
        }



    }

    void MonthlyCheckListExcelEdit(DataTable ds, string Period)
    {

        //HttpContext.Current.Response.Buffer = true;
        //HttpContext.Current.Response.ContentType = "application/ms-excel";
        //HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        //HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=StyleCheckListReport.xls");
        //HttpContext.Current.Response.Charset = "utf-8";
        //HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");

        DataView viewMonth = new DataView(ds);
        DataTable distinctMnth = viewMonth.ToTable(true, "MnthName", "mnth", "YR", "mnthNo");

        distinctMnth.DefaultView.Sort = "YR,mnthNo,mnth ASC";

        distinctMnth = distinctMnth.DefaultView.ToTable();

        int ColCnt = distinctMnth.Rows.Count + 6;

        string CompanyName = "";
        if (Session["CompanyName"] != null)
        {
            CompanyName = Session["CompanyName"].ToString();
        }
        string str = " <input type='button' class='btnNew' id='btnSave' value='Save' onclick=Save() /> ";
        str += "<table style='font-size:14px; border-collapse: collapse;' border='1' cellspacing=0; width='100%' >";
        //str += "  <tr>  <td style='font-size:20px;border:none' colspan='" + ColCnt + "'><Strong>   <Center> " + CompanyName + "</Center> </Strong>  </td>";
        //str += "  </tr>";

        //str += "  <tr>  <td style='font-size:15px;border:none' colspan='" + ColCnt + "'><Strong>   <Center> " + Period + "</Center> </Strong>  </td>";
        //str += "  </tr>";

        str += "<tr style='background-color:silver'>  ";
        str += "<td  style='font-weight:bold;text-align:left;vertical-align:top'> Key# </td>";
        str += "<td  style='font-weight:bold;text-align:left;vertical-align:top'> Style </td>";
        str += "<td  style='font-weight:bold;text-align:left;vertical-align:top'> Premises </td>";
        str += "<td  style='font-weight:bold;text-align:left;vertical-align:top'> Process </td>";
        str += "<td  style='font-weight:bold;text-align:left;vertical-align:top'>  </td>";



        for (int M = 0; M < distinctMnth.Rows.Count; M++)
        {
            str += "<td  style='font-weight:bold;text-align:right;vertical-align:top'> " + distinctMnth.Rows[M]["MnthName"].ToString() + "  </td>";
        }
        //for (int M = distinctMnth.Rows.Count; M < 12; M++)
        //{
        //    str += "<td  style='font-weight:bold;text-align:left;vertical-align:top'></td>";
        //}

        str += "<td  style='font-weight:bold;text-align:right;vertical-align:top'>Total</td>";
        str += "</tr>";

        DataView view = new DataView(ds);
        DataTable distinctPOPROCESSTYPE = view.ToTable(true, "POPROCESSTYPE", "CODE");

        int RowCnt = 0;

        for (int p = 0; p < distinctPOPROCESSTYPE.Rows.Count; p++)
        {
            // DataView viewBuyer = new DataView(ds);
            DataView viewBuyer = new DataView(ds);
            viewBuyer.RowFilter = "POPROCESSTYPE ='" + distinctPOPROCESSTYPE.Rows[p]["POPROCESSTYPE"] + "'";

            //str += " <tr>  ";
            //str += "<td style='font-weight:bold;text-align:left;font-size:15px;' colspan='" + ColCnt + "'> " + distinctPOPROCESSTYPE.Rows[p]["POPROCESSTYPE"].ToString() + "</td>";
            //str += " </tr>  ";
            viewBuyer.Sort = "PNAME asc";

            DataTable distinctBuyer = viewBuyer.ToTable(true, "PNAME");

            for (int B = 0; B < distinctBuyer.Rows.Count; B++)
            {
                DataView viewSTYLENO = new DataView(ds);
                viewSTYLENO.RowFilter = "PNAME ='" + distinctBuyer.Rows[B]["PNAME"] + "' and POPROCESSTYPE ='" + distinctPOPROCESSTYPE.Rows[p]["POPROCESSTYPE"] + "'";

                //str += " <tr style='background-color:#CCC'>  ";
                //str += "<td style='font-weight:bold;text-align:left;font-size:10px;' colspan='" + ColCnt + "'> " + distinctBuyer.Rows[B]["PNAME"].ToString() + "</td>";
                //str += " </tr>  ";

                viewSTYLENO.Sort = "STYLENO asc";
                //  DataView viewSTYLENO = new DataView(ds);

                DataTable distinctSTYLENO = viewSTYLENO.ToTable(true, "STYLENO", "Key_Number", "StyleID", "Premises", "ProdCompcode");
                for (int S = 0; S < distinctSTYLENO.Rows.Count; S++)
                {
                    RowCnt++;

                    str += " <tr>  ";
                    str += "<td style='font-weight:normal;text-align:left'> " + distinctSTYLENO.Rows[S]["Key_number"].ToString() + "</td>";
                    str += "<td style='font-weight:normal;text-align:left'> " + distinctSTYLENO.Rows[S]["STYLENO"].ToString() + "</td>";
                    str += "<td style='font-weight:normal;text-align:left'> " + distinctSTYLENO.Rows[S]["Premises"].ToString() + "</td>";
                    str += "<td style='font-weight:normal;text-align:left'> " + distinctPOPROCESSTYPE.Rows[p]["POPROCESSTYPE"] + "</td>";
                    str += "<td  style='font-weight:normal;text-align:right;vertical-align:top'> Old Qty </td>";
                    float RowWiseTotal = 0;
                    for (int M = 0; M < distinctMnth.Rows.Count; M++)
                    {
                        float TotQty = 0;
                        DataView viewMonthWiseQty = new DataView(ds);
                        viewMonthWiseQty.RowFilter = "PNAME ='" + distinctBuyer.Rows[B]["PNAME"] + "' and ProdCompcode ='" + distinctSTYLENO.Rows[S]["ProdCompcode"] + "'  and POPROCESSTYPE ='" + distinctPOPROCESSTYPE.Rows[p]["POPROCESSTYPE"] + "' and MnthName='" + distinctMnth.Rows[M]["MnthName"].ToString() + "' and  STYLENO='" + distinctSTYLENO.Rows[S]["STYLENO"].ToString() + "'";
                        if (viewMonthWiseQty.ToTable().Rows.Count > 0)
                        {
                            TotQty = float.Parse(viewMonthWiseQty.ToTable().Compute("Sum(OldQty)", "").ToString());
                            RowWiseTotal += TotQty;
                        }

                        str += "<td  style='font-weight:normal;text-align:right;vertical-align:top'> <label  id='lblQty" + RowCnt + "-" + (M + 1) + "' > " + TotQty + " </label> </td>";
                    }
                    //for (int M = distinctMnth.Rows.Count; M < 12; M++)
                    //{
                    //    str += "<td  style='font-weight:bold;text-align:left;vertical-align:top'></td>";
                    //}
                    str += "<td  style='font-weight:normal;text-align:right;vertical-align:top'>" + RowWiseTotal + "<label id='lblActTotal-" + RowCnt + "' style='display:none;'  >" + RowWiseTotal + "</label> </td>";
                    str += " </tr>  ";


                    str += " <tr>  ";
                    str += "<td style='font-weight:normal;text-align:left'></td>";
                    str += "<td style='font-weight:normal;text-align:left'></td>";
                    str += "<td style='font-weight:normal;text-align:left'></td>";
                    str += "<td style='font-weight:normal;text-align:left'></td>";
                    str += "<td  style='font-weight:normal;text-align:right;vertical-align:top'> New Qty </td>";
                    RowWiseTotal = 0;
                    for (int M = 0; M < distinctMnth.Rows.Count; M++)
                    {
                        float NewQty = 0;
                        DataView viewMonthWiseQty = new DataView(ds);
                        viewMonthWiseQty.RowFilter = "PNAME ='" + distinctBuyer.Rows[B]["PNAME"] + "' and ProdCompcode ='" + distinctSTYLENO.Rows[S]["ProdCompcode"] + "' and POPROCESSTYPE ='" + distinctPOPROCESSTYPE.Rows[p]["POPROCESSTYPE"] + "' and MnthName='" + distinctMnth.Rows[M]["MnthName"].ToString() + "' and  STYLENO='" + distinctSTYLENO.Rows[S]["STYLENO"].ToString() + "'";
                        if (viewMonthWiseQty.ToTable().Rows.Count > 0)
                        {
                            NewQty = float.Parse(viewMonthWiseQty.ToTable().Compute("Sum(NewQty)", "").ToString());
                            // NewQty = NewQty == 0 ? float.Parse(viewMonthWiseQty.ToTable().Compute("Sum(OldQty)", "").ToString()) : NewQty;
                            RowWiseTotal += NewQty;
                        }
                        if ((distinctMnth.Rows[M]["mnthNo"].ToString() == "11" && distinctMnth.Rows[M]["YR"].ToString() == "2021")
                            || (distinctMnth.Rows[M]["mnthNo"].ToString() == "9" && distinctMnth.Rows[M]["YR"].ToString() == "2021")
                            || (distinctMnth.Rows[M]["mnthNo"].ToString() == "10" && distinctMnth.Rows[M]["YR"].ToString() == "2021")
                            || (distinctMnth.Rows[M]["mnthNo"].ToString() == "2" && distinctMnth.Rows[M]["YR"].ToString() == "2022")
                            || (distinctMnth.Rows[M]["mnthNo"].ToString() == "3" && distinctMnth.Rows[M]["YR"].ToString() == "2022")
                            || (distinctMnth.Rows[M]["mnthNo"].ToString() == "4" && distinctMnth.Rows[M]["YR"].ToString() == "2022")
                            )
                        {
                            str += "<td  style='font-weight:normal;text-align:right;vertical-align:top'> <input type='text' class='csQty-" + RowCnt + "' onchange=GetTotal(" + RowCnt + ") id='txtQty" + RowCnt + "-" + (M + 1) + "' onkeypress='return restrictInput(this, event, integerOnly);' style='width:50px;text-align:right;background-color: lightyellow;' value='" + NewQty + "' />  ";
                        }
                        else
                            str += "<td  style='font-weight:normal;text-align:right;vertical-align:top'> <input type='text' class='csQty-" + RowCnt + "' id='txtQty" + RowCnt + "-" + (M + 1) + "' style='width:50px;text-align:right;' disabled='disabled' value='" + viewMonthWiseQty.ToTable().Compute("Sum(OldQty)", "").ToString() + "' />  ";


                        str += " <input type='hidden' id='hdmnth" + RowCnt + "-" + (M + 1) + "'  value='" + distinctMnth.Rows[M]["mnth"].ToString() + "' /> ";
                        str += " <input type='hidden' id='hdYR" + RowCnt + "-" + (M + 1) + "'  value='" + distinctMnth.Rows[M]["YR"].ToString() + "' /> ";

                        str += "</td>";
                    }
                    //for (int M = distinctMnth.Rows.Count; M < 12; M++)
                    //{
                    //    str += "<td  style='font-weight:bold;text-align:left;vertical-align:top'></td>";
                    //}
                    str += "<td  style='font-weight:normal;text-align:right;vertical-align:top'><label id='lblTotal-" + RowCnt + "'  >" + RowWiseTotal + "</label> ";
                    str += " <input type='hidden' id='hdKey_Number-" + RowCnt + "'  value='" + distinctSTYLENO.Rows[S]["Key_number"].ToString() + "' /> ";
                    str += " <input type='hidden' id='hdStyleID-" + RowCnt + "'  value='" + distinctSTYLENO.Rows[S]["StyleID"].ToString() + "' /> ";
                    str += " <input type='hidden' id='hdPoProcessType-" + RowCnt + "'  value='" + distinctPOPROCESSTYPE.Rows[p]["CODE"].ToString() + "' /> ";
                    str += " <input type='hidden' id='hdProdCompcode-" + RowCnt + "'  value='" + distinctSTYLENO.Rows[S]["ProdCompcode"].ToString() + "' /> ";
                    str += " <input type='hidden' id='hdRow" + RowCnt + "' class='RowQty'  value='" + RowCnt + "' /> ";
                    str += " <input type='hidden' id='hdMis" + RowCnt + "'  value='" + Request.QueryString["mis"].ToString() + "' /> ";
                    str += "</td>";
                    str += " </tr>  ";

                }
            }
        }
        str += " </table> ";

        LtrLineWiseChcklist.Text = str;

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "AutoTotal();", true);

    }

    [WebMethod]
    public static string SaveRecord(CSummarySave[] GridMaindata)
    {


        string str = "";
        foreach (CSummarySave Mainrow in GridMaindata.ToList())
        {
            str = "Delete from ol_tblProdMonthSummary where Key_Number ='" + Mainrow.Key_Number + "' and StyleID=" + Mainrow.StyleID + " and Compcode= '" + Mainrow.Compcode + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        }
        foreach (CSummarySave Mainrow in GridMaindata.ToList())
        {
            str = "insert into ol_tblProdMonthSummary(Key_Number,StyleID,Compcode,PoProcessType,Mnth,Yr,OldQty,NewQty,mis) values('" + Mainrow.Key_Number + "'," + Mainrow.StyleID
                + ",'" + Mainrow.Compcode + "','" + Mainrow.PoProcessType + "','" + Mainrow.mnth + "','" + Mainrow.Yr + "'," + Mainrow.OldQty + ","
                + (Mainrow.NewQty == "" ? "0" : Mainrow.NewQty) + "," + Mainrow.mis + ")";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        }

        return "";
    }

    public class CSummarySave
    {
        public string Compcode { get; set; }
        public string Key_Number { get; set; }
        public string StyleID { get; set; }
        public string PoProcessType { get; set; }
        public string mnth { get; set; }
        public string Yr { get; set; }
        public string OldQty { get; set; }
        public string NewQty { get; set; }
        public string mis { get; set; }
    }
}