using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using EntityClass;
using DataAccess;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

public partial class ReportView_TAndAView : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserProfile"] == null || Session["CookieConnection"] == null)
            {
                Response.Redirect("../Default.aspx");
            }

            if (Convert.ToString(Session["CookieConnection"]) != "")
            {
                if (Convert.ToString(Request.QueryString["ID"]) != "")
                {
                    BindTAndAStatus(Convert.ToString(Request.QueryString["ID"]));
                }
            }
        }
    }
    private void BindTAndAStatus(string KeyNo)
    {
        //**************************Start TA Status **********************
        CultureInfo ci = new CultureInfo("en-GB");
        //DataTable dtta = GetTAStatus("12-8038");
        DataTable dtta = TimeNAction.GetTNABuyerWise(DateTime.Now.AddYears(1), Session["CookieConnection"].ToString(), KeyNo);
        if (dtta.Rows.Count > 0)
        {
            //GV__BOM.DataSource = dt;
            //GV__BOM.DataBind();
            string strBuyerOrder = "";
            strBuyerOrder += "<table width='100%' border='1' cellspacing='0' cellpadding='0' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            //strBuyerOrder += "<tr style='background-color: #c0c0c0'><td colspan='" + dtta.Rows.Count + "' align='center' style='font: bold 15px/25px Arial, Helvetica, sans-serif;'>T &amp; A Status</td></tr>";

            //strBuyerOrder += "<tr style='background-color: #c0c0c0; font-size:15px; border-bottom: solid 0px #c0c0c0;font-weight:bold;vertical-align:top'>";
            //for (int i = 0; i < dtta.Rows.Count; i++)
            //{
            //    if (Convert.ToString(dtta.Rows[i]["act_name"]) != "")
            //    {
            //        if (Convert.ToInt32(dtta.Rows[i]["act_name"].ToString().Length) > 10)
            //        {
            //            strBuyerOrder += "<td>" + Convert.ToString(dtta.Rows[i]["act_name"]).Substring(1, 8) + "..</td>";
            //        }
            //        else
            //        {
            //            strBuyerOrder += "<td>" + Convert.ToString(dtta.Rows[i]["act_name"]) + "</td>";
            //        }
            //    }
            //}
            //strBuyerOrder += "</tr>";

            //strBuyerOrder += "<tr style='background-color: #c0c0c0; font-size:15px; border-bottom: solid 2px #000000;font-weight:bold;vertical-align:top'>";
            //for (int i = 0; i < dtta.Rows.Count; i++)
            //{
            //    try
            //    {
            //        //strBuyerOrder += (Convert.ToString(dtta.Rows[i]["TargetDate1"]) == "" ? " " : (Convert.ToDateTime(dtta.Rows[i]["TargetDate1"]).ToString("dd-MMM"))) + "</td>";
            //        strBuyerOrder += "<td>" + (Convert.ToString(dtta.Rows[i]["TargetDate1"]) == "" ? " " : (Convert.ToDateTime(Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci)).ToString("dd-MMM"))) + "</td>";
            //    }
            //    catch (Exception ex)
            //    {
            //        strBuyerOrder += dtta.Rows[i]["TargetDate1"] + "</td>";
            //    }
            //}
            //strBuyerOrder += "</tr>";

            //strBuyerOrder += "<tr style='font-weight:bold;font-size:15px'>";
            //for (int i = 0; i < dtta.Rows.Count; i++)
            //{
            //    strBuyerOrder += "<td>" + dtta.Rows[i]["StatusComplete"] + "</td>";
            //}
            //strBuyerOrder += "</tr>";

            //strBuyerOrder += "<tr style='font-weight:bold;font-size:15px'>";
            //for (int i = 0; i < dtta.Rows.Count; i++)
            //{
            //    try
            //    {
            //        strBuyerOrder += "<td align='left' valign='top'>" + (Convert.ToString(dtta.Rows[i]["statusDateRevised"]) == "" ? " " : (Convert.ToDateTime(Convert.ToDateTime(dtta.Rows[i]["statusDateRevised"], ci)).ToString("dd-MMM"))) + "</td>";
            //    }
            //    catch (Exception ex)
            //    {
            //        strBuyerOrder += "<td align='left' valign='top'>" + dtta.Rows[i]["statusDateRevised"] + "</td>";
            //    }
            //}
            //strBuyerOrder += "</tr>";

            //strBuyerOrder += "<tr style='font-size:15px'>";
            //for (int i = 0; i < dtta.Rows.Count; i++)
            //{
            //    strBuyerOrder += "<td align='left' valign='top'>" + dtta.Rows[i]["Remark"] + "</td>";
            //}
            //strBuyerOrder += "</tr>";


            //strBuyerOrder += "<tr style='font-size:15px'><td colspan='" + dtta.Rows.Count + "'><b>Remarks : </b><br>";

            //************************* Start
            strBuyerOrder += "<tr style='background-color: #c0c0c0'><td colspan='7' align='center' style='font: bold 15px/25px Arial, Helvetica, sans-serif;'>T &amp; A Status</td></tr>";
            strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Activity Action</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Responsible</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Target Date</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Actual Date</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Status</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Remark</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Delayed Days</td>";
            strBuyerOrder += "</tr>";

            string actgroup = "a";
            for (int i = 0; i < dtta.Rows.Count; i++)
            {
                if (Convert.ToString(dtta.Rows[i]["act_group"]) != actgroup)
                {
                    if (actgroup == "a")
                    {
                        strBuyerOrder += "<tr style='font-size:15px'><td align='left' style='font-weight:bold' colspan='7'>OTHERS</td></tr> ";
                        actgroup = Convert.ToString(dtta.Rows[i]["act_group"]);
                    }
                    else
                    {

                        strBuyerOrder += "<tr style='font-size:15px'><td align='left' style='font-weight:bold' colspan='7'>" + Convert.ToString(dtta.Rows[i]["act_group"]).ToUpper() + "</td></tr> ";
                        actgroup = Convert.ToString(dtta.Rows[i]["act_group"]);
                    }
                }
                strBuyerOrder += "<tr style='font-size:15px'><td align='left' valign='top'>" + dtta.Rows[i]["act_name"] + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + dtta.Rows[i]["Login"] + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + (Convert.ToString(dtta.Rows[i]["TargetDate1"]) == "" ? " " : (Convert.ToDateTime(Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci)).ToString("dd-MMM"))) + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + (Convert.ToString(dtta.Rows[i]["statusDateRevised"]) == "" ? " " : (Convert.ToDateTime(Convert.ToDateTime(dtta.Rows[i]["statusDateRevised"], ci)).ToString("dd-MMM"))) + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + dtta.Rows[i]["StatusComplete"] + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + dtta.Rows[i]["Remark"] + "</td>";


                if (Convert.ToString(dtta.Rows[i]["TargetDate1"]) != "" && Convert.ToString(dtta.Rows[i]["statusDateRevised"]) != "")
                {
                    if (Convert.ToDateTime(dtta.Rows[i]["statusDateRevised"], ci) <= Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci))
                    {
                        strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                    }
                    else
                    {
                        //strBuyerOrder += "<td align='left' valign='top'>" + Convert.ToDateTime(Convert.ToDateTime((Convert.ToString(dtta.Rows[i]["TargetDate1"]) == "" ? DateTime.Now : (Convert.ToDateTime(Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci)))).ToShortDateString()) - Convert.ToDateTime((Convert.ToString(dtta.Rows[i]["statusDateRevised"]) == "" ? DateTime.Now : (Convert.ToDateTime(Convert.ToDateTime(dtta.Rows[i]["statusDateRevised"], ci)))).ToShortDateString())).ToString("dd-MMM");
                        //string str=(Convert.ToDateTime(Convert.ToString(dtta.Rows[i]["statusDateRevised"]) == "" ? DateTime.Now : dtta.Rows[i]["statusDateRevised"]) - Convert.ToDateTime(Convert.ToString(dtta.Rows[i]["TargetDate1"]) == "" ? DateTime.Now : dtta.Rows[i]["TargetDate1"])).ToString();
                        string str = (Convert.ToDateTime(Convert.ToString(dtta.Rows[i]["statusDateRevised"]) == "" ? DateTime.Now : (Convert.ToDateTime(dtta.Rows[i]["statusDateRevised"], ci))) - Convert.ToDateTime(Convert.ToString(dtta.Rows[i]["TargetDate1"]) == "" ? DateTime.Now : (Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci)))).Days.ToString();
                        strBuyerOrder += "<td align='left' valign='top'>" + str + "</td>";
                    }
                }
                else
                {
                    strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                }
                strBuyerOrder += "</tr>";

            }
            strBuyerOrder += "<tr style='font-size:15px'><td colspan='5'><b>Remarks : </b><br>";
            //************************** End

            List<TandAentity> le = new List<TandAentity>();
            le = TimeNAction.Get_TandA_Descriptive_Remarks(Convert.ToInt32(dtta.Rows[0]["ID"]));
            //le = Get_Remarks_KeyNumber(Convert.ToString(ddlKeyNo.SelectedValue));

            strBuyerOrder += le.FirstOrDefault().Remarks + "<br><br></td></tr>";

            strBuyerOrder += "</table>";
            litTAStatus.Text = strBuyerOrder;
        }

        //**************************End TA Status **********************
    }
    protected void btnExpertToExcelAll_Click(object sender, EventArgs e)
    {
        string attachment = "attachment; filename=Export.xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        StringWriter sw = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(sw);
        tblReport.RenderControl(htw);
        Response.Write(sw.ToString());
        Response.End();
    }
}
