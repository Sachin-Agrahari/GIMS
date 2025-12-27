using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Dailymail_DailyMail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        var ReportType = Request.QueryString["ReportType"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallMethod('" + ReportType + "');", true);


    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindReport(int ReportType)
    {
        if (ReportType == 1)
            return BindPendingSampleTNAReport();
        else if (ReportType == 3)
            return BindSevenDaysDiffReport(ReportType);
        else if (ReportType == 4)
            return BindWash_ProcessReport(ReportType);
        else if (ReportType == 5)
            return BindApproxReport(ReportType);
        else
            return "";
    }

    public static string BindPendingSampleTNAReport()
    {
        string str = "TNAPending_Summary '','" + DateTime.Now.ToString("dd-MMM-yyyy") + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        StringBuilder strReport = new StringBuilder();


        string mvColour = "mvColour";


        //Str = " TNAPending_Summary '" & Trim(rsMain.Fields("Merchant")) & "', '" & Format(Date, "dd-mmm-yyyy") & "' "
        //If rs.State Then rs.Close
        //rs.Open Str, cnGI, adOpenDynamic, adLockOptimistic
        //If Not rs.EOF Then

        //strHTML = strHTML & "<Span style='font: normal 16px Calibri;'>"
        //strHTML = strHTML & "<b>Sampling T & A Delayed As On : " & Format(Date, "dd/MM/yyyy") & "</b>"
        //strHTML = strHTML & "<br><br>"
        //strHTML = strHTML & "<b>" & Trim(UCase(rsMain("Merchant"))) & "</b>"
        //strHTML = strHTML & "<br>"
        //strHTML = strHTML & "</Span>"
        int CCcount = 0;
        if (Convert.ToInt32(dt.Rows[0]["CCcount"].ToString()) > 0)
            CCcount = 1;
        strReport.Append("<table id='Tblmain' width=60% border='1' cellspacing='0' class='cell-border tblGD' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;' >");

        strReport.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        strReport.Append("<TH Rowspan=2><b> Sr.No </b>");
        strReport.Append("<TH Rowspan=2><b> Buyer</b>");
        strReport.Append("<TH Rowspan=2><b> Style No</b>");
        strReport.Append("<TH Rowspan=2><b> Sampling Type </b>");
        strReport.Append("<TH Rowspan=2><b> Qty </b>");

        strReport.Append("<TH align=Center nowrap><b> SRF date </b>");
        strReport.Append("<TH align=Center nowrap><b> Pattern </b>");
        strReport.Append("<TH align=Center nowrap><b> Cutting </b>");
        strReport.Append("<TH align=Center nowrap><b> Stitching </b>");
        strReport.Append("<TH align=Center nowrap><b> Sampling QA </b>");
        if (CCcount > 0)
            strReport.Append("<TH align=Center nowrap><b> Activity / Person Res.</b>");


        strReport.Append("</TR>");
        strReport.Append("<tr style='background-color: #c0c0c0; border-bottom: solid 1px #000000;'>");
        strReport.Append("<TH align=Center nowrap><b> DUE Date </b>");
        strReport.Append("<TH align=Center nowrap><b> Target<br>Actual<br>Responsible</b>");
        strReport.Append("<TH align=Center nowrap><b> Target<br>Actual<br>Responsible</b>");
        strReport.Append("<TH align=Center nowrap><b> Target<br>Actual<br>Responsible</b>");
        strReport.Append("<TH align=Center nowrap><b> Target<br>Actual<br>Responsible</b>");

        if (CCcount > 0)
            strReport.Append("<TH align=Center nowrap><b> Target<br>Actual</b>");


        strReport.Append("</TR>");


        int Sno = 0;
        string mvBuyer = "";
        foreach (DataRow row in dt.Rows)
        {
            if (mvColour == "")
                mvColour = "style='background-color: #f2f7d6;'";
            else
                mvColour = "";

            if (mvBuyer.ToString().ToUpper() != row["Merchant"].ToString().ToUpper())
            {
                strReport.Append("<TR  style='border-top: solid 2px;'>");
                if (CCcount > 0)
                {
                    //strReport.Append("<TD colspan=9 align=Left style='font: normal 16px Calibri;'><b></b></td>");
                    strReport.Append("<TD colspan=11 align=center style='font: normal 16px Calibri;'><b>" + row["Merchant"].ToString() + "</b></td>");
                }
                else
                {
                    //strReport.Append("<TD colspan=8 align=Left style='font: normal 16px Calibri;'><b></b></td>");
                    strReport.Append("<TD colspan=10 align=center style='font: normal 16px Calibri;'><b>" + row["Merchant"].ToString() + "</b></td>");
                }
                strReport.Append("</TR>");

                Sno = 0;

                mvBuyer = row["Merchant"].ToString();

            }


            Sno = Sno + 1;

            strReport.Append("<TR " + mvColour + ">");
            strReport.Append("<TD Rowspan=3 align=center> " + Sno + "</td>");
            strReport.Append("<TD Rowspan=3 align=left>" + row["Buyer"].ToString() + "</td>");
            strReport.Append("<TD Rowspan=3 align=left>" + row["StyleNo"].ToString() + "</td>");
            strReport.Append("<TD Rowspan=3 align=left>" + row["Sampling_Type"].ToString() + "</td>");
            strReport.Append("<TD Rowspan=3 align=right>" + row["Qty"].ToString() + "</td>");
            strReport.Append("<TD align=left nowrap>" + row["srf_Date"].ToString() + "</td>");

            if (row["PATTERN_Date"].ToString() != row["PATTERN_Act_Complete_Date"].ToString())
                strReport.Append("<TD align=left nowrap>" + row["PATTERN_Date"].ToString() + "</td>");
            else
                strReport.Append("<TD align=left nowrap></td>");

            if (row["CUTTING_Date"].ToString() != row["CUTTING_Act_Complete_Date"].ToString())
                strReport.Append("<TD align=left nowrap>" + row["CUTTING_Date"].ToString() + "</td>");
            else
                strReport.Append("<TD align=left nowrap></td>");

            if (row["STITCHING_Date"].ToString() != row["STITCHING_Act_Complete_Date"].ToString())
                strReport.Append("<TD align=left nowrap>" + row["STITCHING_Date"].ToString() + "</td>");
            else
                strReport.Append("<TD align=left nowrap></td>");

            if (row["SAMPLINGQA_Date"].ToString() != row["SAMPLINGQA_Act_Complete_Date"].ToString())

                strReport.Append("<TD align=left nowrap>" + row["SAMPLINGQA_Date"].ToString() + "</td>");
            else
                strReport.Append("<TD align=left nowrap></td>");


            if (CCcount > 0)
                strReport.Append("<TD Rowspan=3 align=left>" + row["Description"].ToString().Replace("~", "<br>") + "</td>");


            strReport.Append("</Tr>");

            strReport.Append("<TR " + mvColour + ">");
            strReport.Append("<TD align=left nowrap>" + row["due_date"].ToString() + "</td>");

            if (row["PATTERN_Date"].ToString() != row["PATTERN_Act_Complete_Date"].ToString())
                strReport.Append("<TD align=left nowrap><strike>" + row["PATTERN_Act_Complete_Date"].ToString() + "</strike></td>");
            else
                strReport.Append("<TD align=left nowrap><strike>" + row["PATTERN_Act_Complete_Date"].ToString() + "</strike></td>");

            if (row["CUTTING_Date"].ToString() != row["CUTTING_Act_Complete_Date"].ToString())
                strReport.Append("<TD align=left nowrap><strike>" + row["CUTTING_Act_Complete_Date"].ToString() + "</strike></td>");
            else
                strReport.Append("<TD align=left nowrap><strike>" + row["CUTTING_Act_Complete_Date"].ToString() + "</strike></td>");


            if (row["STITCHING_Date"].ToString() != row["STITCHING_Act_Complete_Date"].ToString())
                strReport.Append("<TD align=left nowrap><strike>" + row["STITCHING_Act_Complete_Date"].ToString() + "</strike></td>");
            else
                strReport.Append("<TD align=left nowrap><strike>" + row["STITCHING_Act_Complete_Date"].ToString() + "</strike></td>");

            if (row["SAMPLINGQA_Date"].ToString() != row["SAMPLINGQA_Act_Complete_Date"].ToString())
                strReport.Append("<TD align=left nowrap><strike>" + row["SAMPLINGQA_Act_Complete_Date"].ToString() + "</strike></td>");
            else
                strReport.Append("<TD align=left nowrap><strike>" + row["SAMPLINGQA_Act_Complete_Date"].ToString() + "</strike></td>");

            strReport.Append("</Tr>");



            strReport.Append("<TR " + mvColour + ">");
            strReport.Append("<TD align=left></td>");

            if (row["PATTERN_Date"].ToString() != row["PATTERN_Act_Complete_Date"].ToString())
                strReport.Append("<TD align=left nowrap>" + row["PATTERN_User_name"].ToString() + "</td>");
            else
                strReport.Append("<TD align=left nowrap></td>");


            if (row["CUTTING_Date"].ToString() != row["CUTTING_Act_Complete_Date"].ToString())
                strReport.Append("<TD align=left nowrap>" + row["CUTTING_User_name"].ToString() + "</td>");
            else
                strReport.Append("<TD align=left nowrap></td>");


            if (row["STITCHING_Date"].ToString() != row["STITCHING_Act_Complete_Date"].ToString())
                strReport.Append("<TD align=left nowrap>" + row["STITCHING_User_name"].ToString() + "</td>");
            else
                strReport.Append("<TD align=left nowrap></td>");

            if (row["SAMPLINGQA_Date"].ToString() != row["SAMPLINGQA_Act_Complete_Date"].ToString())
                strReport.Append("<TD align=left nowrap>" + row["SAMPLINGQA_User_name"].ToString() + "</td>");
            else
                strReport.Append("<TD align=left nowrap></td>");


            strReport.Append("</Tr>");

        }


        strReport.Append("</table>");





        //strReport.Append("<table border='1' cellspacing='2' class='cell-border tblGD table table-fixed' cellpadding='2' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");
        //strReport.Append("<thead>");
        //strReport.Append("<tr>");
        //strReport.Append("<th> Merchant </th>");
        //strReport.Append("<th> Buyer </th>");
        //strReport.Append("<th> StyleNo </th>");
        //strReport.Append("<th> Sampling_Type </th>");
        //strReport.Append("<th style='text-align:right;' > QTY </th>");
        //strReport.Append("<th> SRF date  <br/> Due date </th>");
        //strReport.Append("<th> PATTERN <br/>(Target/Actual/ Responsible) </th>");
        //strReport.Append("<th> CUTTING <br/>(Target/Actual/ Responsible)</th>");
        //strReport.Append("<th> STITCHING <br/>(Target/Actual/ Responsible)</th>");
        //strReport.Append("<th> Remark </th>");
        //strReport.Append("</tr>");
        //strReport.Append("</thead>");
        //strReport.Append("<tbody>");
        //foreach (DataRow row in dt.Rows)
        //{
        //    strReport.Append("<tr>");
        //    strReport.Append("<td> " + row["Merchant"] + " </td>");
        //    strReport.Append("<td> " + row["Buyer"] + " </td>");
        //    strReport.Append("<td> " + row["StyleNo"] + " </td>");
        //    strReport.Append("<td>  " + row["Sampling_Type"] + " </td>");
        //    strReport.Append("<td style='text-align:right;' > " + row["QTY"] + " </td>");
        //    strReport.Append("<td> " + row["SRF_DATE"] + "  <br/> " + row["DUE_DATE"] + " </td>");

        //    if (row["PATTERN_Date"].ToString() != "")
        //    {
        //        if (row["PATTERN_Status"].ToString() == "Complete" || row["PATTERN_Status"].ToString() == "N/A" || row["CUTTING_Status"].ToString() == "Complete" || row["CUTTING_Status"].ToString() == "N/A")
        //            strReport.Append("<td > " + row["PATTERN_Date"] + "<br/> <div Style=' text-decoration: line-through;'  > " + row["PATTERN_Act_Complete_Date"] + "</div>  " + row["PATTERN_User_name"] + "    </td>");
        //        else
        //            strReport.Append("<td> " + row["PATTERN_Date"] + " <br/> <br/> " + row["PATTERN_User_name"] + "   </td>");
        //    }

        //    if (row["CUTTING_Date"].ToString() != "")
        //    {
        //        if (row["CUTTING_Status"].ToString() == "Complete" || row["CUTTING_Status"].ToString() == "N/A" || row["STITCHING_Status"].ToString() == "Complete" || row["STITCHING_Status"].ToString() == "N/A")
        //            strReport.Append("<td> " + row["CUTTING_Date"] + "<br/> <div Style=' text-decoration: line-through;'  > " + row["CUTTING_Act_Complete_Date"] + "</div>   " + row["CUTTING_User_name"] + " </td>");
        //        else
        //            strReport.Append("<td> " + row["CUTTING_Date"] + " <br/> <br/> " + row["CUTTING_User_name"] + "  </td>");
        //    }

        //    if (row["STITCHING_Date"].ToString() != "")
        //    {
        //        if (row["STITCHING_Status"].ToString() == "Complete" || row["STITCHING_Status"].ToString() == "N/A")
        //            strReport.Append("<td Style=' text-decoration: line-through;' > " + row["STITCHING_Date"] + "<br/> <div Style=' text-decoration: line-through;'  > " + row["STITCHING_Act_Complete_Date"] + "</div>   " + row["STITCHING_User_name"] + "  </td>");
        //        else
        //            strReport.Append("<td> " + row["STITCHING_Date"] + " <br/> <br/> " + row["STITCHING_User_name"] + "  </td>");
        //    }
        //    strReport.Append("<td>  </td>");
        //    strReport.Append("</tr>");
        //}
        //strReport.Append("</tbody>");
        //strReport.Append("</table>");

        return strReport.ToString();
    }

    public static string BindPendingBulkTNAReport()
    {

        string str = "  SELECT [User] as UName, EMail, BO_Alias, PPC_HEAD_MAIL, max(Case When Segments  = 'Knitted' Then 1 Else 0 End) Knits_Flag ";
        str += "  From vwTnAMailPo  ";
        str += " WHERE Status <> 'Complete' And Status <> 'Cancelled' And Status <> 'Done' And Status <> 'Approved' And Status <> 'N/A'  ";
        str += " And NOT KEY_NO LIKE 'SO%' And Not Act_Name Like 'FABRIC STATUS%' And not Act_name Like 'ACCESSORY STATUS%'  ";
        str += " AND IsNull(Ex_Closure_Dt, TARGETDATE) <= '" + DateTime.Now.ToString("dd-MMM-yyyy") + "'  ";
        str += " Group by [User], EMail, BO_Alias, PPC_HEAD_MAIL  ";
        str += " Order by 1,3 ";
        
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        StringBuilder strReport = new StringBuilder();


        string mvColour = "mvColour";

        int CCcount = 0;
        if (Convert.ToInt32(dt.Rows[0]["CCcount"].ToString()) > 0)
            CCcount = 1;

        ///strReport.Append("<font size=5><B>Activities Delayed As On : " & Format(Date, "dd/MM/yyyy") & " </B></font>");
           strReport.Append("<table border=1 width=70%>");
           strReport.Append("<TR>");
           strReport.Append("<TH valign=top><Font size=2> S.No. </Font>");
           strReport.Append("<TH valign=top><Font size=2> User Name </Font>");
           strReport.Append("<TH valign=top><Font size=2> Buyer </Font>");
           strReport.Append("<TH valign=top><Font size=2> Style No </Font>");
           strReport.Append("<TH valign=top><Font size=2> Key Number (Po No.)</Font>");
           strReport.Append("<TH valign=top><Font size=2> Ex-Factory Date </Font>");
           strReport.Append("<TH valign=top><Font size=2> Activity </Font>");
           strReport.Append("<TH valign=top><Font size=2> Target Date </Font>");
           strReport.Append("<TH valign=top><Font size=2> Expected Date </Font>");
           strReport.Append("<TH valign=top><Font size=2> Actual Date </Font>");
           strReport.Append("<TH valign=top><Font size=2> Days Delayed </Font>");
           strReport.Append("<TH valign=top><Font size=2> Status </Font>");
           strReport.Append("</TR>");


        int Sno = 0;
        string mvBuyer = "";
        foreach (DataRow row in dt.Rows)
        {
            if (mvColour == "")
                mvColour = "style='background-color: #f2f7d6;'";
            else
                mvColour = "";

            if (mvBuyer.ToString().ToUpper() != row["Merchant"].ToString().ToUpper())
            {
                strReport.Append("<TR  style='border-top: solid 2px;'>");
                if (CCcount > 0)
                {
                    //strReport.Append("<TD colspan=9 align=Left style='font: normal 16px Calibri;'><b></b></td>");
                    strReport.Append("<TD colspan=11 align=center style='font: normal 16px Calibri;'><b>" + row["Merchant"].ToString() + "</b></td>");
                }
                else
                {
                    //strReport.Append("<TD colspan=8 align=Left style='font: normal 16px Calibri;'><b></b></td>");
                    strReport.Append("<TD colspan=10 align=center style='font: normal 16px Calibri;'><b>" + row["Merchant"].ToString() + "</b></td>");
                }
                strReport.Append("</TR>");

                Sno = 0;

                mvBuyer = row["Merchant"].ToString();

            }


            Sno = Sno + 1;

            strReport.Append("<TR " + mvColour + ">");
            strReport.Append("<TD Rowspan=3 align=center> " + Sno + "</td>");
            strReport.Append("<TD Rowspan=3 align=left>" + row["Buyer"].ToString() + "</td>");
            strReport.Append("<TD Rowspan=3 align=left>" + row["StyleNo"].ToString() + "</td>");
            strReport.Append("<TD Rowspan=3 align=left>" + row["Sampling_Type"].ToString() + "</td>");
            strReport.Append("<TD Rowspan=3 align=right>" + row["Qty"].ToString() + "</td>");
            strReport.Append("<TD align=left nowrap>" + row["srf_Date"].ToString() + "</td>");

            if (row["PATTERN_Date"].ToString() != row["PATTERN_Act_Complete_Date"].ToString())
                strReport.Append("<TD align=left nowrap>" + row["PATTERN_Date"].ToString() + "</td>");
            else
                strReport.Append("<TD align=left nowrap></td>");

            if (row["CUTTING_Date"].ToString() != row["CUTTING_Act_Complete_Date"].ToString())
                strReport.Append("<TD align=left nowrap>" + row["CUTTING_Date"].ToString() + "</td>");
            else
                strReport.Append("<TD align=left nowrap></td>");

            if (row["STITCHING_Date"].ToString() != row["STITCHING_Act_Complete_Date"].ToString())
                strReport.Append("<TD align=left nowrap>" + row["STITCHING_Date"].ToString() + "</td>");
            else
                strReport.Append("<TD align=left nowrap></td>");

            if (row["SAMPLINGQA_Date"].ToString() != row["SAMPLINGQA_Act_Complete_Date"].ToString())

                strReport.Append("<TD align=left nowrap>" + row["SAMPLINGQA_Date"].ToString() + "</td>");
            else
                strReport.Append("<TD align=left nowrap></td>");


            if (CCcount > 0)
                strReport.Append("<TD Rowspan=3 align=left>" + row["Description"].ToString().Replace("~", "<br>") + "</td>");


            strReport.Append("</Tr>");

            strReport.Append("<TR " + mvColour + ">");
            strReport.Append("<TD align=left nowrap>" + row["due_date"].ToString() + "</td>");

            if (row["PATTERN_Date"].ToString() != row["PATTERN_Act_Complete_Date"].ToString())
                strReport.Append("<TD align=left nowrap><strike>" + row["PATTERN_Act_Complete_Date"].ToString() + "</strike></td>");
            else
                strReport.Append("<TD align=left nowrap><strike>" + row["PATTERN_Act_Complete_Date"].ToString() + "</strike></td>");

            if (row["CUTTING_Date"].ToString() != row["CUTTING_Act_Complete_Date"].ToString())
                strReport.Append("<TD align=left nowrap><strike>" + row["CUTTING_Act_Complete_Date"].ToString() + "</strike></td>");
            else
                strReport.Append("<TD align=left nowrap><strike>" + row["CUTTING_Act_Complete_Date"].ToString() + "</strike></td>");


            if (row["STITCHING_Date"].ToString() != row["STITCHING_Act_Complete_Date"].ToString())
                strReport.Append("<TD align=left nowrap><strike>" + row["STITCHING_Act_Complete_Date"].ToString() + "</strike></td>");
            else
                strReport.Append("<TD align=left nowrap><strike>" + row["STITCHING_Act_Complete_Date"].ToString() + "</strike></td>");

            if (row["SAMPLINGQA_Date"].ToString() != row["SAMPLINGQA_Act_Complete_Date"].ToString())
                strReport.Append("<TD align=left nowrap><strike>" + row["SAMPLINGQA_Act_Complete_Date"].ToString() + "</strike></td>");
            else
                strReport.Append("<TD align=left nowrap><strike>" + row["SAMPLINGQA_Act_Complete_Date"].ToString() + "</strike></td>");

            strReport.Append("</Tr>");



            strReport.Append("<TR " + mvColour + ">");
            strReport.Append("<TD align=left></td>");

            if (row["PATTERN_Date"].ToString() != row["PATTERN_Act_Complete_Date"].ToString())
                strReport.Append("<TD align=left nowrap>" + row["PATTERN_User_name"].ToString() + "</td>");
            else
                strReport.Append("<TD align=left nowrap></td>");


            if (row["CUTTING_Date"].ToString() != row["CUTTING_Act_Complete_Date"].ToString())
                strReport.Append("<TD align=left nowrap>" + row["CUTTING_User_name"].ToString() + "</td>");
            else
                strReport.Append("<TD align=left nowrap></td>");


            if (row["STITCHING_Date"].ToString() != row["STITCHING_Act_Complete_Date"].ToString())
                strReport.Append("<TD align=left nowrap>" + row["STITCHING_User_name"].ToString() + "</td>");
            else
                strReport.Append("<TD align=left nowrap></td>");

            if (row["SAMPLINGQA_Date"].ToString() != row["SAMPLINGQA_Act_Complete_Date"].ToString())
                strReport.Append("<TD align=left nowrap>" + row["SAMPLINGQA_User_name"].ToString() + "</td>");
            else
                strReport.Append("<TD align=left nowrap></td>");


            strReport.Append("</Tr>");

        }


        strReport.Append("</table>");





        //strReport.Append("<table border='1' cellspacing='2' class='cell-border tblGD table table-fixed' cellpadding='2' bordercolor='#7e7e7e' style='border-collapse: collapse;width:100%;' >");
        //strReport.Append("<thead>");
        //strReport.Append("<tr>");
        //strReport.Append("<th> Merchant </th>");
        //strReport.Append("<th> Buyer </th>");
        //strReport.Append("<th> StyleNo </th>");
        //strReport.Append("<th> Sampling_Type </th>");
        //strReport.Append("<th style='text-align:right;' > QTY </th>");
        //strReport.Append("<th> SRF date  <br/> Due date </th>");
        //strReport.Append("<th> PATTERN <br/>(Target/Actual/ Responsible) </th>");
        //strReport.Append("<th> CUTTING <br/>(Target/Actual/ Responsible)</th>");
        //strReport.Append("<th> STITCHING <br/>(Target/Actual/ Responsible)</th>");
        //strReport.Append("<th> Remark </th>");
        //strReport.Append("</tr>");
        //strReport.Append("</thead>");
        //strReport.Append("<tbody>");
        //foreach (DataRow row in dt.Rows)
        //{
        //    strReport.Append("<tr>");
        //    strReport.Append("<td> " + row["Merchant"] + " </td>");
        //    strReport.Append("<td> " + row["Buyer"] + " </td>");
        //    strReport.Append("<td> " + row["StyleNo"] + " </td>");
        //    strReport.Append("<td>  " + row["Sampling_Type"] + " </td>");
        //    strReport.Append("<td style='text-align:right;' > " + row["QTY"] + " </td>");
        //    strReport.Append("<td> " + row["SRF_DATE"] + "  <br/> " + row["DUE_DATE"] + " </td>");

        //    if (row["PATTERN_Date"].ToString() != "")
        //    {
        //        if (row["PATTERN_Status"].ToString() == "Complete" || row["PATTERN_Status"].ToString() == "N/A" || row["CUTTING_Status"].ToString() == "Complete" || row["CUTTING_Status"].ToString() == "N/A")
        //            strReport.Append("<td > " + row["PATTERN_Date"] + "<br/> <div Style=' text-decoration: line-through;'  > " + row["PATTERN_Act_Complete_Date"] + "</div>  " + row["PATTERN_User_name"] + "    </td>");
        //        else
        //            strReport.Append("<td> " + row["PATTERN_Date"] + " <br/> <br/> " + row["PATTERN_User_name"] + "   </td>");
        //    }

        //    if (row["CUTTING_Date"].ToString() != "")
        //    {
        //        if (row["CUTTING_Status"].ToString() == "Complete" || row["CUTTING_Status"].ToString() == "N/A" || row["STITCHING_Status"].ToString() == "Complete" || row["STITCHING_Status"].ToString() == "N/A")
        //            strReport.Append("<td> " + row["CUTTING_Date"] + "<br/> <div Style=' text-decoration: line-through;'  > " + row["CUTTING_Act_Complete_Date"] + "</div>   " + row["CUTTING_User_name"] + " </td>");
        //        else
        //            strReport.Append("<td> " + row["CUTTING_Date"] + " <br/> <br/> " + row["CUTTING_User_name"] + "  </td>");
        //    }

        //    if (row["STITCHING_Date"].ToString() != "")
        //    {
        //        if (row["STITCHING_Status"].ToString() == "Complete" || row["STITCHING_Status"].ToString() == "N/A")
        //            strReport.Append("<td Style=' text-decoration: line-through;' > " + row["STITCHING_Date"] + "<br/> <div Style=' text-decoration: line-through;'  > " + row["STITCHING_Act_Complete_Date"] + "</div>   " + row["STITCHING_User_name"] + "  </td>");
        //        else
        //            strReport.Append("<td> " + row["STITCHING_Date"] + " <br/> <br/> " + row["STITCHING_User_name"] + "  </td>");
        //    }
        //    strReport.Append("<td>  </td>");
        //    strReport.Append("</tr>");
        //}
        //strReport.Append("</tbody>");
        //strReport.Append("</table>");

        return strReport.ToString();
    }


    public static string BindSevenDaysDiffReport(int ReportType)
    {
        string str = "Sp_DailyMails " + ReportType;
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        StringBuilder strReport = new StringBuilder();

        strReport.Append("<table border='1' cellspacing='2' class='cell-border G_FixedTableHeader' table table-fixed' cellpadding='2' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;' >");
        strReport.Append("<thead>");
        strReport.Append("<tr>");
        strReport.Append("<th> Buyer </th>");
        strReport.Append("<th> Style No </th>");
        strReport.Append("<th> Qty </th>");
        strReport.Append("<th> Ship_Qty </th>");
        strReport.Append("<th> Type </th>");
        strReport.Append("<th> Description  </th>");
        strReport.Append("<th> RATE </th>");
        strReport.Append("<th> CurrencyType </th>");
        strReport.Append("<th> Ex-Factoty</th>");
        strReport.Append("<th> Ex-Country</th>");
        strReport.Append("<th> Mode </th>");
        strReport.Append("<th> Country </th>");
        strReport.Append("<th> Store </th>");
        strReport.Append("<th> Status </th>");
        strReport.Append("<th> Premises </th>");
        strReport.Append("<th> PoNumber </th>");
        //strReport.Append("<th> Fabric </th>");
        //strReport.Append("<th> Print </th>");
        //strReport.Append("<th> Colour </th>");
        //strReport.Append("<th> Quality </th>");
        strReport.Append("<th> Season </th>");
        strReport.Append("<th> Segments </th>");
        strReport.Append("<th> Days </th>");
        strReport.Append("</tr>");
        strReport.Append("</thead>");
        strReport.Append("<tbody>");
        foreach (DataRow row in dt.Rows)
        {
            strReport.Append("<tr>");
            strReport.Append("<td> " + row["ptymt"] + " </td>");
            strReport.Append("<td> " + row["Styleno"] + " </td>");
            strReport.Append("<td style='text-align:right;' >" + row["Qty"] + " </td>");
            strReport.Append("<td  style='text-align:right;' >" + row["Ship_Qty"] + " </td>");
            strReport.Append("<td  > " + row["type"] + " </td>");
            strReport.Append("<td> " + row["EDP_WISE_RATE"] + " </td>");
            strReport.Append("<td> " + row["Currency_Type"] + " </td>");
            strReport.Append("<td> " + row["Description"] + " </td>");
            strReport.Append("<td> " + row["FIRST_DELIVERY_DATE"] + " </td>");
            strReport.Append("<td> " + row["SECOND_DELIVERY_DATE"] + " </td>");
            strReport.Append("<td> " + row["First_mode"] + " </td>");
            strReport.Append("<td> " + row["Country"] + " </td>");
            strReport.Append("<td> " + row["Store"] + " </td>");
            strReport.Append("<td> " + row["Status"] + " </td>");
            strReport.Append("<td> " + row["Premises"] + " </td>");
            strReport.Append("<td> " + row["PoNumber"] + " </td>");
            //strReport.Append("<td> " + row["Fabric"] + " </td>");
            //strReport.Append("<td> " + row["Print"] + " </td>");
            //strReport.Append("<td> " + row["Colour"] + " </td>");
            //strReport.Append("<td> " + row["Quality"] + " </td>");
            strReport.Append("<td> " + row["Season"] + " </td>");
            strReport.Append("<td> " + row["Segments"] + " </td>");
            strReport.Append("<td> " + row["Days"] + " </td>");
            strReport.Append("</tr>");
        }
        strReport.Append("</tbody>");
        strReport.Append("</table>");

        return strReport.ToString();
    }

    public static string BindWash_ProcessReport(int ReportType)
    {
        string str = "Sp_DailyMails " + ReportType;
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        StringBuilder strReport = new StringBuilder();

        strReport.Append("<table border='1' cellspacing='2' class='cell-border G_FixedTableHeader' table table-fixed' cellpadding='2' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;' >");
        strReport.Append("<thead>");
        strReport.Append("<tr>");
        strReport.Append("<th> Buyer </th>");
        strReport.Append("<th> Style No </th>");
        strReport.Append("<th> Qty </th>");
        strReport.Append("<th> Ship_Qty </th>");
        strReport.Append("<th> Type </th>");
        strReport.Append("<th> Description  </th>");
        strReport.Append("<th> RATE </th>");
        strReport.Append("<th> CurrencyType </th>");
        strReport.Append("<th> Ex-Factoty</th>");
        strReport.Append("<th> Ex-Country</th>");
        strReport.Append("<th> Mode </th>");
        strReport.Append("<th> Country </th>");
        strReport.Append("<th> Store </th>");
        strReport.Append("<th> Status </th>");
        strReport.Append("<th> Premises </th>");
        strReport.Append("<th> PoNumber </th>");
        //strReport.Append("<th> Fabric </th>");
        //strReport.Append("<th> Print </th>");
        //strReport.Append("<th> Colour </th>");
        //strReport.Append("<th> Quality </th>");
        strReport.Append("<th> Season </th>");
        strReport.Append("<th> Segments </th>");
        strReport.Append("<th> Wash Process </th>");
        strReport.Append("</tr>");
        strReport.Append("</thead>");
        strReport.Append("<tbody>");
        foreach (DataRow row in dt.Rows)
        {
            strReport.Append("<tr>");
            strReport.Append("<td> " + row["ptymt"] + " </td>");
            strReport.Append("<td> " + row["Styleno"] + " </td>");
            strReport.Append("<td style='text-align:right;' >" + row["Qty"] + " </td>");
            strReport.Append("<td  style='text-align:right;' >" + row["Ship_Qty"] + " </td>");
            strReport.Append("<td  > " + row["type"] + " </td>");
            strReport.Append("<td> " + row["EDP_WISE_RATE"] + " </td>");
            strReport.Append("<td> " + row["Currency_Type"] + " </td>");
            strReport.Append("<td> " + row["Description"] + " </td>");
            strReport.Append("<td> " + row["FIRST_DELIVERY_DATE"] + " </td>");
            strReport.Append("<td> " + row["SECOND_DELIVERY_DATE"] + " </td>");
            strReport.Append("<td> " + row["First_mode"] + " </td>");
            strReport.Append("<td> " + row["Country"] + " </td>");
            strReport.Append("<td> " + row["Store"] + " </td>");
            strReport.Append("<td> " + row["Status"] + " </td>");
            strReport.Append("<td> " + row["Premises"] + " </td>");
            strReport.Append("<td> " + row["PoNumber"] + " </td>");
            //strReport.Append("<td> " + row["Fabric"] + " </td>");
            //strReport.Append("<td> " + row["Print"] + " </td>");
            //strReport.Append("<td> " + row["Colour"] + " </td>");
            //strReport.Append("<td> " + row["Quality"] + " </td>");
            strReport.Append("<td> " + row["Season"] + " </td>");
            strReport.Append("<td> " + row["Segments"] + " </td>");
            strReport.Append("<td> </td>");
            strReport.Append("</tr>");
        }
        strReport.Append("</tbody>");
        strReport.Append("</table>");

        return strReport.ToString();
    }


    public static string BindApproxReport(int ReportType)
    {
        string str = "Sp_DailyMails " + ReportType;
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        StringBuilder strReport = new StringBuilder();

        strReport.Append("<table border='1' cellspacing='2' class='cell-border G_FixedTableHeader' table table-fixed' cellpadding='2' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;' >");
        strReport.Append("<thead>");
        strReport.Append("<tr>");
        strReport.Append("<th> Buyer </th>");
        strReport.Append("<th> Style No </th>");
        strReport.Append("<th> Qty </th>");
        strReport.Append("<th> Ship_Qty </th>");
        strReport.Append("<th> Type </th>");
        strReport.Append("<th> Description  </th>");
        strReport.Append("<th> RATE </th>");
        strReport.Append("<th> CurrencyType </th>");
        strReport.Append("<th> Ex-Factoty</th>");
        strReport.Append("<th> Ex-Country</th>");
        strReport.Append("<th> Mode </th>");
        strReport.Append("<th> Country </th>");
        strReport.Append("<th> Store </th>");
        strReport.Append("<th> Status </th>");
        strReport.Append("<th> Premises </th>");
        strReport.Append("<th> PoNumber </th>");
        //strReport.Append("<th> Fabric </th>");
        //strReport.Append("<th> Print </th>");
        //strReport.Append("<th> Colour </th>");
        //strReport.Append("<th> Quality </th>");
        strReport.Append("<th> Season </th>");
        strReport.Append("<th> Segments </th>");
        strReport.Append("<th> Wash Process </th>");
        strReport.Append("</tr>");
        strReport.Append("</thead>");
        strReport.Append("<tbody>");
        foreach (DataRow row in dt.Rows)
        {
            strReport.Append("<tr>");
            strReport.Append("<td> " + row["ptymt"] + " </td>");
            strReport.Append("<td> " + row["Styleno"] + " </td>");
            strReport.Append("<td style='text-align:right;' >" + row["Qty"] + " </td>");
            strReport.Append("<td  style='text-align:right;' >" + row["Ship_Qty"] + " </td>");
            strReport.Append("<td  > " + row["type"] + " </td>");
            strReport.Append("<td> " + row["EDP_WISE_RATE"] + " </td>");
            strReport.Append("<td> " + row["Currency_Type"] + " </td>"); 
            strReport.Append("<td> " + row["Description"] + " </td>");
            strReport.Append("<td> " + row["FIRST_DELIVERY_DATE"] + " </td>");
            strReport.Append("<td> " + row["SECOND_DELIVERY_DATE"] + " </td>");
            strReport.Append("<td> " + row["First_mode"] + " </td>");
            strReport.Append("<td> " + row["Country"] + " </td>");
            strReport.Append("<td> " + row["Store"] + " </td>");
            strReport.Append("<td> " + row["Status"] + " </td>");
            strReport.Append("<td> " + row["Premises"] + " </td>");
            strReport.Append("<td> " + row["PoNumber"] + " </td>");
            //strReport.Append("<td> " + row["Fabric"] + " </td>");
            //strReport.Append("<td> " + row["Print"] + " </td>");
            //strReport.Append("<td> " + row["Colour"] + " </td>");
            //strReport.Append("<td> " + row["Quality"] + " </td>");
            strReport.Append("<td> " + row["Season"] + " </td>");
            strReport.Append("<td> " + row["Segments"] + " </td>");
            strReport.Append("<td> </td>");
            //strReport.Append("<td> " + row["Days"] + " </td>");
            strReport.Append("</tr>");
        }
        strReport.Append("</tbody>");
        strReport.Append("</table>");

        return strReport.ToString();
    }

}