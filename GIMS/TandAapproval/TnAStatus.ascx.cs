using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using EntityClass;
using DataAccess;
using Telerik.Web;
//using System.Data;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
//using System.Globalization;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Drawing;
using Telerik.Web.UI.GridExcelBuilder;
using System.Text;

public partial class TandAapproval_TnAStatus : System.Web.UI.UserControl
{
    Globle Gobj = new Globle();
    protected void Page_Load(object sender, EventArgs e)
    {
        //HTnaKey_Number.Value = "14-9013";
        //HFilterType.Value = "";

        // BindGlobalTAStatus(HTnaKey_Number.Value.ToString(), HFilterType.Value.ToString());

    }

    public void BindGlobalTAStatus(string Key_Number, string FilterType)
    {
        CultureInfo ci = new CultureInfo("en-GB");
        DataSet ds = new DataSet();
        try
        {
            string StrSelect = "USP_GET_T_AND_A_BuyerWise '" + DateTime.Now.AddYears(1).ToString("dd-MMM-yyyy") + "','','" + Convert.ToString(Key_Number) + "','','" + HTnaStyle.Value + "'";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.Text, StrSelect);

            //ds = TimeNAction.GetTNABuyerWise_Updated(DateTime.Now.AddYears(1), "", Convert.ToString(Key_Number));
        }
        catch
        { }
        DataTable dtta = new DataTable();
        try
        {
            dtta = ds.Tables[0];
        }
        catch
        {
        }
        if (dtta.Rows.Count > 0)
        {
            string strBuyerOrder = "";
            strBuyerOrder += "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";

            //************************* Start
            // strBuyerOrder += "<tr style='background-color: #c0c0c0'><td colspan='8' align='center' style='font: bold 15px/25px Arial, Helvetica, sans-serif;'>T &amp; A Status  </td>";
            //strBuyerOrder += "<td  align='right'> <a title='Print' href='javascript:printTAStatus1()'><img src='../images/printerImage.jpg' height='25' width='25' /></a></td></tr>";



            string actgroup = "a";
            string ColorPrint_Grp = "";
            if (ds.Tables[1].Rows.Count > 0 && ds.Tables[1] != null)
                ColorPrint_Grp = ds.Tables[1].Rows[0]["ColorPrint"].ToString();

            for (int i = 0; i < dtta.Rows.Count; i++)
            {
                if (FilterType == "")
                {
                    #region All
                    if (dtta.Rows[i]["ColorPrint"].ToString().Trim() != string.Empty)
                    {
                        #region With Color & Print
                        string IsChange = "";
                        if (dtta.Rows[i]["ColorPrint"].ToString().Trim() != ColorPrint_Grp)
                        {
                            IsChange = "Yes";
                            ColorPrint_Grp = dtta.Rows[i]["ColorPrint"].ToString().Trim();
                        }
                        if (dtta.Rows[i]["ColorPrint"].ToString().Trim() == ColorPrint_Grp && IsChange == "Yes")
                        {
                            strBuyerOrder += "<tr><td align='left' style='font-weight:bold;background-color: #808080;' colspan='10'>" + ColorPrint_Grp + "</td></tr> ";
                            strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold' colspan='2'>" + Convert.ToString(dtta.Rows[i]["act_group"]).ToUpper() + "</td>";
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Target<br/>Date</td>";
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Expected<br/> Date</td>";
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Actual<br/> Date</td>";
                            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Status</td>";
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Log</td>";

                            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Remark</td>";
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Delayed <br> Days</td>";
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Expected<br>Delay</td>";

                            strBuyerOrder += "</tr>";
                            actgroup = Convert.ToString(dtta.Rows[i]["act_group"]);
                        }

                        strBuyerOrder += "<tr><td align='left' valign='top' style='font-size:X-small'>" + dtta.Rows[i]["act_name1"] + "</td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + dtta.Rows[i]["Login"] + "</td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + (Convert.ToString(dtta.Rows[i]["TargetDate1"])) + "</td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + (Convert.ToString(dtta.Rows[i]["Ex_Closure_dt"])) + "</td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + (Convert.ToString(dtta.Rows[i]["statusDateRevised"])) + "</td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + dtta.Rows[i]["StatusComplete"] + "</td>";
                        strBuyerOrder += "<td align='left' valign='top'><a href='javascript:popitupLogCodeBehind(\"?logID=" + dtta.Rows[i]["ID"] + "\\~" + dtta.Rows[i]["act_name1"] + "\")'><img src='images/log.png'/></a></td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + dtta.Rows[i]["Remark"] + "</td>";

                        if (Convert.ToString(dtta.Rows[i]["TargetDate1"]) != "")
                        {
                            if (dtta.Rows[i]["StatusComplete"].ToString() == "Complete" || dtta.Rows[i]["StatusComplete"].ToString() == "Approved" || dtta.Rows[i]["StatusComplete"].ToString() == "Done" || dtta.Rows[i]["StatusComplete"].ToString() == "Not Required")
                            {
                                strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                            }
                            else
                            {
                                string str = ((Convert.ToDateTime(DateTime.Now, ci)) - (Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci))).Days.ToString();
                                if (Convert.ToInt32(str) < 0)
                                {
                                    strBuyerOrder += "<td align='right' valign='top' style='color:#00CC00'>" + Convert.ToInt32(str) * (-1) + "</td>";
                                }
                                else
                                {
                                    strBuyerOrder += "<td align='right' valign='top' style='color:#FF0000'>" + str + "</td>";
                                }
                            }
                        }
                        else
                        {
                            strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                        }
                        //Expected Delay
                        if (Convert.ToString(dtta.Rows[i]["Ex_Closure_dt"]) != "")
                        {
                            if (dtta.Rows[i]["StatusComplete"].ToString() == "Complete" || dtta.Rows[i]["StatusComplete"].ToString() == "Approved" || dtta.Rows[i]["StatusComplete"].ToString() == "Done" || dtta.Rows[i]["StatusComplete"].ToString() == "Not Required")
                            {
                                strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                            }
                            else
                            {
                                string str = ((Convert.ToDateTime(DateTime.Now, ci)) - (Convert.ToDateTime(dtta.Rows[i]["Ex_Closure_dt"], ci))).Days.ToString();
                                if (Convert.ToInt32(str) < 0)
                                {
                                    strBuyerOrder += "<td align='right' valign='top' style='color:#00CC00'>" + Convert.ToInt32(str) * (-1) + "</td>";
                                }
                                else
                                {
                                    strBuyerOrder += "<td align='right' valign='top' style='color:#FF0000'>" + str + "</td>";
                                }
                            }
                        }
                        else
                        {
                            strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                        }


                        strBuyerOrder += "</tr>";
                        #endregion
                    }
                    else
                    {
                        #region Without Color & Print
                        if (Convert.ToString(dtta.Rows[i]["act_group"]) != actgroup)
                        {

                            if (actgroup == "a")
                            {
                                //strBuyerOrder += "<tr><td align='left' style='font-weight:bold;background-color: #808080;' colspan='9'>OTHERS</td></tr> ";
                                strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                                strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold' colspan='2'>Action</td>";
                                strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Target<br/>Date</td>";
                                strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Expected<br/> Date</td>";
                                strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Actual<br/> Date</td>";
                                strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Status</td>";
                                strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Log</td>";
                                strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Remark</td>";
                                strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Delayed <br> Days</td>";
                                strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Expected<br>Delay</td>";

                                strBuyerOrder += "</tr>";
                                actgroup = Convert.ToString(dtta.Rows[i]["act_group"]);
                            }
                            else
                            {
                                strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                                strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold' colspan='2'>" + Convert.ToString(dtta.Rows[i]["act_group"]).ToUpper() + "</td>";
                                strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Target<br/>Date</td>";
                                strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Expected<br/> Date</td>";
                                strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Actual<br/> Date</td>";
                                strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Status</td>";
                                strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Log</td>";
                                strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Remark</td>";
                                strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Delayed <br> Days</td>";
                                strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Expected<br>Delay</td>";

                                strBuyerOrder += "</tr>";
                                actgroup = Convert.ToString(dtta.Rows[i]["act_group"]);

                            }
                        }


                        strBuyerOrder += "<tr><td align='left' valign='top' style='font-size:X-small'>" + dtta.Rows[i]["act_name1"] + "</td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + dtta.Rows[i]["Login"] + "</td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + (Convert.ToString(dtta.Rows[i]["TargetDate1"])) + "</td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + (Convert.ToString(dtta.Rows[i]["Ex_Closure_dt"])) + "</td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + (Convert.ToString(dtta.Rows[i]["statusDateRevised"])) + "</td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + dtta.Rows[i]["StatusComplete"] + "</td>";
                        strBuyerOrder += "<td align='left' valign='top'><a href='javascript:popitupLogCodeBehind(\"?logID=" + dtta.Rows[i]["ID"] + "\\~" + dtta.Rows[i]["act_name1"] + "\")'><img src='images/log.png'/></a></td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + dtta.Rows[i]["Remark"] + "</td>";



                        if (Convert.ToString(dtta.Rows[i]["TargetDate1"]) != "")
                        {
                            if (dtta.Rows[i]["StatusComplete"].ToString() == "Complete" || dtta.Rows[i]["StatusComplete"].ToString() == "Approved" || dtta.Rows[i]["StatusComplete"].ToString() == "Done" || dtta.Rows[i]["StatusComplete"].ToString() == "Not Required" || dtta.Rows[i]["StatusComplete"].ToString() == "N/A")
                            {
                                strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                            }
                            else
                            {
                                string str = ((Convert.ToDateTime(DateTime.Now, ci)) - (Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci))).Days.ToString();
                                if (Convert.ToInt32(str) < 0)
                                {
                                    strBuyerOrder += "<td align='right' valign='top' style='color:#00CC00'>" + Convert.ToInt32(str) * (-1) + "</td>";
                                }
                                else
                                {
                                    strBuyerOrder += "<td align='right' valign='top' style='color:#FF0000'>" + str + "</td>";
                                }
                            }
                        }
                        else
                        {
                            strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                        }
                        //Expected Delay
                        if (Convert.ToString(dtta.Rows[i]["Ex_Closure_dt"]) != "")
                        {
                            if (dtta.Rows[i]["StatusComplete"].ToString() == "Complete" || dtta.Rows[i]["StatusComplete"].ToString() == "Approved" || dtta.Rows[i]["StatusComplete"].ToString() == "Done" || dtta.Rows[i]["StatusComplete"].ToString() == "Not Required")
                            {
                                strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                            }
                            else
                            {
                                string str = ((Convert.ToDateTime(DateTime.Now, ci)) - (Convert.ToDateTime(dtta.Rows[i]["Ex_Closure_dt"], ci))).Days.ToString();
                                if (Convert.ToInt32(str) < 0)
                                {
                                    strBuyerOrder += "<td align='right' valign='top' style='color:#00CC00'>" + Convert.ToInt32(str) * (-1) + "</td>";
                                }
                                else
                                {
                                    strBuyerOrder += "<td align='right' valign='top' style='color:#FF0000'>" + str + "</td>";
                                }
                            }
                        }
                        else
                        {
                            strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                        }


                        strBuyerOrder += "</tr>";
                        #endregion
                    }
                    #endregion
                }
                else if (FilterType == "Green")
                {
                    #region Green (Complete)
                    if (dtta.Rows[i]["StatusComplete"].ToString() == "Complete" || dtta.Rows[i]["StatusComplete"].ToString() == "N/A")
                    {
                        if (Convert.ToString(dtta.Rows[i]["act_group"]) != actgroup)
                        {
                            if (actgroup == "a")
                            {
                                //strBuyerOrder += "<tr><td align='left' style='font-weight:bold;background-color: #808080;' colspan='9'>OTHERS</td></tr> ";
                                strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                                strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold' colspan='2'>Action</td>";
                            }
                            else
                            {
                                //strBuyerOrder += "<tr><td align='left' style='font-weight:bold;background-color: #808080;' colspan='9'>" + Convert.ToString(dtta.Rows[i]["act_group"]).ToUpper() + "</td></tr> ";
                                strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                                strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold' colspan='2'>" + Convert.ToString(dtta.Rows[i]["act_group"]).ToUpper() + "</td>";
                            }
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Target<br/>Date</td>";
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Expected<br/> Date</td>";
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Actual<br/> Date</td>";
                            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Status</td>";
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Log</td>";
                            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Remark</td>";
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Delayed <br> Days</td>";
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Expected<br>Delay</td>";

                            strBuyerOrder += "</tr>";
                            actgroup = Convert.ToString(dtta.Rows[i]["act_group"]);
                        }


                        strBuyerOrder += "<tr><td align='left' valign='top' style='font-size:X-small'>" + dtta.Rows[i]["act_name1"] + "</td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + dtta.Rows[i]["Login"] + "</td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + (Convert.ToString(dtta.Rows[i]["TargetDate1"])) + "</td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + (Convert.ToString(dtta.Rows[i]["Ex_Closure_dt"])) + "</td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + (Convert.ToString(dtta.Rows[i]["statusDateRevised"])) + "</td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + dtta.Rows[i]["StatusComplete"] + "</td>";
                        strBuyerOrder += "<td align='left' valign='top'><a href='javascript:popitupLogCodeBehind(\"?logID=" + dtta.Rows[i]["ID"] + "\\~" + dtta.Rows[i]["act_name1"] + "\")'><img src='images/log.png'/></a></td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + dtta.Rows[i]["Remark"] + "</td>";


                        if (Convert.ToString(dtta.Rows[i]["TargetDate1"]) != "")
                        {
                            if (dtta.Rows[i]["StatusComplete"].ToString() == "Complete" || dtta.Rows[i]["StatusComplete"].ToString() == "Approved" || dtta.Rows[i]["StatusComplete"].ToString() == "Done" || dtta.Rows[i]["StatusComplete"].ToString() == "Not Required" || dtta.Rows[i]["StatusComplete"].ToString() == "N/A")
                            {
                                strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                            }
                            else
                            {
                                string str = ((Convert.ToDateTime(DateTime.Now, ci)) - (Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci))).Days.ToString();
                                if (Convert.ToInt32(str) < 0)
                                {
                                    strBuyerOrder += "<td align='right' valign='top' style='color:#00CC00'>" + Convert.ToInt32(str) * (-1) + "</td>";
                                }
                                else
                                {
                                    strBuyerOrder += "<td align='right' valign='top' style='color:#FF0000'>" + str + "</td>";
                                }
                            }
                        }
                        else
                        {
                            strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                        }
                        //Expected Delay
                        if (Convert.ToString(dtta.Rows[i]["Ex_Closure_dt"]) != "")
                        {
                            if (dtta.Rows[i]["StatusComplete"].ToString() == "Complete" || dtta.Rows[i]["StatusComplete"].ToString() == "Approved" || dtta.Rows[i]["StatusComplete"].ToString() == "Done" || dtta.Rows[i]["StatusComplete"].ToString() == "Not Required" || dtta.Rows[i]["StatusComplete"].ToString() == "N/A")
                            {
                                strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                            }
                            else
                            {
                                string str = ((Convert.ToDateTime(DateTime.Now, ci)) - (Convert.ToDateTime(dtta.Rows[i]["Ex_Closure_dt"], ci))).Days.ToString();
                                if (Convert.ToInt32(str) < 0)
                                {
                                    strBuyerOrder += "<td align='right' valign='top' style='color:#00CC00'>" + Convert.ToInt32(str) * (-1) + "</td>";
                                }
                                else
                                {
                                    strBuyerOrder += "<td align='right' valign='top' style='color:#FF0000'>" + str + "</td>";
                                }
                            }
                        }
                        else
                        {
                            strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                        }


                        strBuyerOrder += "</tr>";
                    }
                    #endregion
                }
                else if (FilterType == "Orange")
                {
                    #region Red (Delayed)
                    string str = "";
                    string str2 = "";
                    if (Convert.ToString(dtta.Rows[i]["TargetDate1"]) != "")
                    {
                        if (dtta.Rows[i]["StatusComplete"].ToString() != "Complete" || dtta.Rows[i]["StatusComplete"].ToString() != "Approved" || dtta.Rows[i]["StatusComplete"].ToString() != "Done" || dtta.Rows[i]["StatusComplete"].ToString() != "Not Required" || dtta.Rows[i]["StatusComplete"].ToString() == "N/A")
                        {
                            str = ((Convert.ToDateTime(DateTime.Now, ci)) - (Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci))).Days.ToString();
                        }
                    }

                    if (Convert.ToString(dtta.Rows[i]["Ex_Closure_dt"]) != "")
                    {
                        if (dtta.Rows[i]["StatusComplete"].ToString() != "Complete" || dtta.Rows[i]["StatusComplete"].ToString() != "Approved" || dtta.Rows[i]["StatusComplete"].ToString() != "Done" || dtta.Rows[i]["StatusComplete"].ToString() != "Not Required" || dtta.Rows[i]["StatusComplete"].ToString() == "N/A")
                        {
                            str2 = ((Convert.ToDateTime(DateTime.Now, ci)) - (Convert.ToDateTime(dtta.Rows[i]["Ex_Closure_dt"], ci))).Days.ToString();
                        }
                    }

                    if (Convert.ToInt32(str) < 0 && (dtta.Rows[i]["StatusComplete"].ToString() != "Complete" && dtta.Rows[i]["StatusComplete"].ToString() != "N/A"))
                    {
                        if (Convert.ToString(dtta.Rows[i]["act_group"]) != actgroup)
                        {
                            if (actgroup == "a")
                            {
                                //strBuyerOrder += "<tr><td align='left' style='font-weight:bold;background-color: #808080;' colspan='9'>OTHERS</td></tr> ";
                                strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                                strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold' colspan='2'>Action</td>";
                            }
                            else
                            {
                                //strBuyerOrder += "<tr><td align='left' style='font-weight:bold;background-color: #808080;' colspan='9'>" + Convert.ToString(dtta.Rows[i]["act_group"]).ToUpper() + "</td></tr> ";
                                strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                                strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold' colspan='2'>" + Convert.ToString(dtta.Rows[i]["act_group"]).ToUpper() + "</td>";
                            }
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Target<br/>Date</td>";
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Expected<br/> Date</td>";
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Actual<br/> Date</td>";
                            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Status</td>";
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Log</td>";
                            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Remark</td>";
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Delayed <br> Days</td>";
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Expected<br>Delay</td>";

                            strBuyerOrder += "</tr>";
                            actgroup = Convert.ToString(dtta.Rows[i]["act_group"]);
                        }

                        strBuyerOrder += "<tr><td align='left' valign='top'>" + dtta.Rows[i]["act_name1"] + "</td>";
                        strBuyerOrder += "<td align='left' valign='top'>" + dtta.Rows[i]["Login"] + "</td>";
                        strBuyerOrder += "<td align='left' valign='top'>" + (Convert.ToString(dtta.Rows[i]["TargetDate1"])) + "</td>";
                        strBuyerOrder += "<td align='left' valign='top'>" + (Convert.ToString(dtta.Rows[i]["Ex_Closure_dt"])) + "</td>";
                        strBuyerOrder += "<td align='left' valign='top'>" + (Convert.ToString(dtta.Rows[i]["statusDateRevised"])) + "</td>";
                        strBuyerOrder += "<td align='left' valign='top'>" + dtta.Rows[i]["StatusComplete"] + "</td>";
                        strBuyerOrder += "<td align='left' valign='top'><a href='javascript:popitupLogCodeBehind(\"?logID=" + dtta.Rows[i]["ID"] + "\\~" + dtta.Rows[i]["act_name1"] + "\")'><img src='images/log.png'/></a></td>";

                        strBuyerOrder += "<td align='left' valign='top'>" + dtta.Rows[i]["Remark"] + "</td>";


                        if (Convert.ToString(dtta.Rows[i]["TargetDate1"]) != "")
                        {
                            strBuyerOrder += "<td align='right' valign='top' style='color:#00CC00'>" + Convert.ToInt32(str) * (-1) + "</td>";
                        }
                        else
                        {
                            strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                        }
                        //Expected Delay
                        if (Convert.ToString(dtta.Rows[i]["Ex_Closure_dt"]) != "")
                        {
                            strBuyerOrder += "<td align='right' valign='top' style='color:#00CC00'>" + Convert.ToInt32(str2) * (-1) + "</td>";
                        }
                        else
                        {
                            strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                        }

                        strBuyerOrder += "</tr>";
                    }
                    #endregion
                }
                else if (FilterType == "Red")
                {
                    #region Orange (Due)
                    string str = "";
                    if (Convert.ToString(dtta.Rows[i]["TargetDate1"]) != "")
                    {
                        if (dtta.Rows[i]["StatusComplete"].ToString() != "Complete" || dtta.Rows[i]["StatusComplete"].ToString() != "Approved" || dtta.Rows[i]["StatusComplete"].ToString() != "Done" || dtta.Rows[i]["StatusComplete"].ToString() != "Not Required" || dtta.Rows[i]["StatusComplete"].ToString() == "N/A")
                        {
                            str = ((Convert.ToDateTime(DateTime.Now, ci)) - (Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci))).Days.ToString();
                        }
                    }
                    string str2 = "";
                    if (Convert.ToString(dtta.Rows[i]["TargetDate1"]) != "")
                    {
                        if (dtta.Rows[i]["StatusComplete"].ToString() != "Complete" || dtta.Rows[i]["StatusComplete"].ToString() != "Approved" || dtta.Rows[i]["StatusComplete"].ToString() != "Done" || dtta.Rows[i]["StatusComplete"].ToString() != "Not Required" || dtta.Rows[i]["StatusComplete"].ToString() == "N/A")
                        {
                            str2 = ((Convert.ToDateTime(DateTime.Now, ci)) - (Convert.ToDateTime(dtta.Rows[i]["Ex_Closure_dt"], ci))).Days.ToString();
                        }
                    }

                    if (Convert.ToInt32(str) > 0 && (dtta.Rows[i]["StatusComplete"].ToString() != "Complete" && dtta.Rows[i]["StatusComplete"].ToString() != "N/A"))
                    {
                        if (Convert.ToString(dtta.Rows[i]["act_group"]) != actgroup)
                        {
                            if (actgroup == "a")
                            {
                                //strBuyerOrder += "<tr><td align='left' style='font-weight:bold;background-color: #808080;' colspan='9'>OTHERS</td></tr> ";
                                strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                                strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold' colspan='2'>Action</td>";
                            }
                            else
                            {
                                //strBuyerOrder += "<tr><td align='left' style='font-weight:bold;background-color: #808080;' colspan='9'>" + Convert.ToString(dtta.Rows[i]["act_group"]).ToUpper() + "</td></tr> ";
                                strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                                strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold' colspan='2'>" + Convert.ToString(dtta.Rows[i]["act_group"]).ToUpper() + "</td>";
                            }
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Target<br/>Date</td>";
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Expected<br/> Date</td>";
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Actual<br/> Date</td>";
                            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Status</td>";
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Log</td>";
                            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Remark</td>";
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Delayed <br> Days</td>";
                            strBuyerOrder += "<td align='center' valign='top'style='font-weight:bold'>Expected<br>Delay</td>";

                            strBuyerOrder += "</tr>";
                            actgroup = Convert.ToString(dtta.Rows[i]["act_group"]);
                        }

                        strBuyerOrder += "<tr><td align='left' valign='top' style='font-size:X-small'>" + dtta.Rows[i]["act_name1"] + "</td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + dtta.Rows[i]["Login"] + "</td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + (Convert.ToString(dtta.Rows[i]["TargetDate1"])) + "</td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + (Convert.ToString(dtta.Rows[i]["Ex_Closure_dt"])) + "</td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + (Convert.ToString(dtta.Rows[i]["statusDateRevised"])) + "</td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + dtta.Rows[i]["StatusComplete"] + "</td>";
                        strBuyerOrder += "<td align='left' valign='top'><a href='javascript:popitupLogCodeBehind(\"?logID=" + dtta.Rows[i]["ID"] + "\\~" + dtta.Rows[i]["act_name1"] + "\")'><img src='images/log.png'/></a></td>";
                        strBuyerOrder += "<td align='left' valign='top' style='font-size:X-small'>" + dtta.Rows[i]["Remark"] + "</td>";


                        if (Convert.ToString(dtta.Rows[i]["TargetDate1"]) != "")
                        {
                            strBuyerOrder += "<td align='right' valign='top' style='color:#FF0000'>" + str + "</td>";
                        }
                        else
                        {
                            strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                        }
                        //Expected Delay
                        if (Convert.ToString(dtta.Rows[i]["Ex_Closure_dt"]) != "")
                        {
                            strBuyerOrder += "<td align='right' valign='top' style='color:#FF0000'>" + str2 + "</td>";
                        }
                        else
                        {
                            strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                        }

                        strBuyerOrder += "</tr>";
                    }
                    #endregion
                }
            }
            // strBuyerOrder += "<tr><td colspan='8'><b>Remarks : </b><br>";
            //************************** End

            List<TandAentity> le = new List<TandAentity>();
            le = TimeNAction.Get_TandA_Descriptive_Remarks(Convert.ToInt32(dtta.Rows[0]["ID"]));
            //le = Get_Remarks_KeyNumber(Convert.ToString(ddlKeyNo.SelectedValue));

            // strBuyerOrder += le.FirstOrDefault().Remarks + "<br><br></td></tr>";
            strBuyerOrder += "</table>";

            string strFITAvg = string.Empty;
            string Qry_FIT = "SELECT * FROM Vw_FIT_Avg WHERE key_number ='" + Key_Number + "' and Style = " + HTnaStyle.Value + "";
            DataTable dtFITDetail = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()
                , CommandType.Text, Qry_FIT).Tables[0];
            if (dtFITDetail.Rows.Count > 0)
            {
                strFITAvg = "<br/><Span> <b>FIT CLOSURE AVG.</b></Span>";
                strFITAvg += "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";

                strFITAvg += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                strFITAvg += "   <td align='center' valign='center'style='font-weight:bold;Width:25%' rowspan='2'>  FIT Clousre AVG. Details</td>";
                strFITAvg += "   <td align='center' valign='center'style='font-weight:bold;Width:25%px' rowspan='2'>Process</td>";
                strFITAvg += "   <td align='center' valign='center'style='font-weight:bold' rowspan='2'>UOM</td>";
                strFITAvg += "   <td align='Left' valign='center'style='font-weight:bold' rowspan='2'>Purchase Type</td>";
                strFITAvg += "   <td align='center' valign='center'style='font-weight:bold' colspan='4'>Sample AVG.</td>";
                strFITAvg += "   <td align='center' valign='center'style='font-weight:bold' colspan='4'>FIT AVG</td>";
                strFITAvg += "   <td align='right' valign='center'style='font-weight:bold' rowspan='2'>Received Qty</td>";
                strFITAvg += "</tr>";

                strFITAvg += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                strFITAvg += "   <td align='center' valign='top'style='font-weight:bold' >Cuttable Width</td>";
                strFITAvg += "   <td align='center' valign='top'style='font-weight:bold' >Sample AVG.</td>";
                strFITAvg += "   <td align='center' valign='top'style='font-weight:bold' >Layer/ Fabric Wastage(In %)</td>";
                strFITAvg += "   <td align='center' valign='top'style='font-weight:bold' >CPL Shrinkage Wastage(In %)</td>";

                strFITAvg += "   <td align='center' valign='top'style='font-weight:bold' >Width</td>";
                strFITAvg += "   <td align='center' valign='top'style='font-weight:bold' >AVG. After FIT</td>";
                strFITAvg += "   <td align='center' valign='top'style='font-weight:bold' >Layer/ Fabric Wastage(In %)</td>";
                strFITAvg += "   <td align='center' valign='top'style='font-weight:bold' >CPL/ Shrinkage Wastage(In %)</td>";
                strFITAvg += "</tr>";

                for (int j = 0; j < dtFITDetail.Rows.Count; j++)
                {
                    strFITAvg += "<tr>";
                    strFITAvg += "   <td align='Left' valign='top' style='font-size:X-small'>" + dtFITDetail.Rows[j]["FABRIC"] + " " + dtFITDetail.Rows[j]["PrintName"] + " " + dtFITDetail.Rows[j]["ColourName"] + " " + dtFITDetail.Rows[j]["qualityName"] + " </td>";
                    strFITAvg += "   <td align='Left' valign='top' style='font-size:X-small'>" + dtFITDetail.Rows[j]["Fab_Acc_Process"] + "</td>";
                    strFITAvg += "   <td align='Left' valign='top'style='font-size:X-small'>" + dtFITDetail.Rows[j]["iunitName"] + "</td>";
                    strFITAvg += "   <td align='Left' valign='top'style='font-size:X-small'>" + dtFITDetail.Rows[j]["purchase_TypeName"] + "</td>";
                    strFITAvg += "   <td align='left' valign='top'style='font-size:X-small'>" + dtFITDetail.Rows[j]["Width"] + "</td>";
                    strFITAvg += "   <td align='right' valign='top'style='font-size:X-small'>" + Gobj.ConvertToFloat(dtFITDetail.Rows[j]["Cutting_Avg"].ToString(), 1) + "</td>";
                    strFITAvg += "   <td align='right' valign='top'style='font-size:X-small'>" + Gobj.ConvertToFloat(dtFITDetail.Rows[j]["Lyr_per"].ToString(), 1) + "</td>";
                    strFITAvg += "   <td align='right' valign='top'style='font-size:X-small'>" + Gobj.ConvertToFloat(dtFITDetail.Rows[j]["Cpl_per"].ToString(), 1) + "</td>";
                    strFITAvg += "   <td align='left' valign='top'style='font-size:X-small'>" + dtFITDetail.Rows[j]["Fit_Width"] + "</td>";
                    strFITAvg += "   <td align='right' valign='top'style='font-size:X-small'>" + Gobj.ConvertToFloat(dtFITDetail.Rows[j]["Fit_Avg"].ToString(), 1) + "</td>";
                    strFITAvg += "   <td align='right' valign='top'style='font-size:X-small'>" + Gobj.ConvertToFloat(dtFITDetail.Rows[j]["Fit_Wastage"].ToString(), 1) + "</td>";
                    strFITAvg += "   <td align='right' valign='top'style='font-size:X-small'>" + Gobj.ConvertToFloat(dtFITDetail.Rows[j]["Fit_CPL_Per"].ToString(), 1) + "</td>";
                    strFITAvg += "   <td align='right' valign='top'style='font-size:X-small'> </td>";
                    strFITAvg += "</tr>";
                }
                strFITAvg += "</table>";

            }


            string StrAccDetail = string.Empty;
            string StrData = "select isnull(Accessory,'')+' ' + isnull(type,'') + ' ' + isnull(colour,'')  MatName,Vendor,";
            StrData += "convert(Varchar(6),Req_Date,106) Req_Date,Req_Qty,convert(Varchar(6),PO_Date,106) PO_Date,PO_Qty,";
            StrData += "Rec_Qty,isnull(PO_Qty,0)-isnull(Rec_Qty,0) Bal,convert(Varchar(6),Rev_Del_Date,106) Rev_Del_Date,convert(Varchar(6),Rev_NuDel_Date,106) Rev_NuDel_Date, ";
            StrData += "convert(Varchar(6),Del_Date,106) Del_Date,Convert(Varchar(6),NuDel_Date,106) NuDel_Date,PoDateRevisionRemarks from Vw_Merchant_Accessory_225_Vendor_Style where Key_Number like '"
                 + Key_Number + "' and StyleID =" + HTnaStyle.Value + " ";
            DataTable dtAccDetail = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()
                , CommandType.Text, StrData).Tables[0];

            if (dtAccDetail.Rows.Count > 0)
            {
                StrAccDetail = "<br/><Span> <b>ACCESSORY STATUS</b></Span>";
                StrAccDetail += "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";

                StrAccDetail += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                StrAccDetail += "   <td align='center' valign='center'style='font-weight:bold;Width:25%' rowspan='3'>  Item</td>";
                StrAccDetail += "   <td align='center' valign='center'style='font-weight:bold;Width:25%px' rowspan='3'>Vendor</td>";
                StrAccDetail += "   <td align='center' valign='center'style='font-weight:bold' rowspan='3'>Req Date</td>";
                StrAccDetail += "   <td align='center' valign='center'style='font-weight:bold' rowspan='3'>Req Qty</td>";
                StrAccDetail += "   <td align='left' valign='center'style='font-weight:bold' rowspan='3'>Order Date</td>";
                StrAccDetail += "   <td align='left' valign='center'style='font-weight:bold' rowspan='3'>Order Qty</td>";
                StrAccDetail += "   <td align='center' valign='center'style='font-weight:bold' rowspan='3'>Recd Qty</td>";
                StrAccDetail += "   <td align='center' valign='center'style='font-weight:bold' rowspan='3'>Bal</td>";
                StrAccDetail += "   <td align='center' valign='top'style='font-weight:bold' colspan='4'>Delivery Dates</td>";
                StrAccDetail += "   <td align='center' valign='center'style='font-weight:bold' rowspan='3'>PoDateRevisionRemarks</td>";
                StrAccDetail += "</tr>";

                StrAccDetail += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                StrAccDetail += "   <td align='center' valign='top'style='font-weight:bold' colspan='2'>Initial</td>";
                StrAccDetail += "   <td align='center' valign='top'style='font-weight:bold' colspan='2'>Revised</td>";
                StrAccDetail += "</tr>";

                StrAccDetail += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
                StrAccDetail += "   <td align='center' valign='top'style='font-weight:bold'>Start</td>";
                StrAccDetail += "   <td align='center' valign='top'style='font-weight:bold'>End</td>";
                StrAccDetail += "   <td align='center' valign='top'style='font-weight:bold'>Start</td>";
                StrAccDetail += "   <td align='center' valign='top'style='font-weight:bold'>End</td>";
                StrAccDetail += "</tr>";

                for (int j = 0; j < dtAccDetail.Rows.Count; j++)
                {
                    StrAccDetail += "<tr>";
                    StrAccDetail += "   <td align='Left' valign='top' style='font-size:X-small'>" + dtAccDetail.Rows[j]["MatName"] + "</td>";
                    StrAccDetail += "   <td align='Left' valign='top' style='font-size:X-small'>" + dtAccDetail.Rows[j]["Vendor"] + "</td>";
                    StrAccDetail += "   <td align='Left' valign='top'style='font-size:X-small'>" + dtAccDetail.Rows[j]["Req_Date"] + "</td>";
                    StrAccDetail += "   <td align='right' valign='top'style='font-size:X-small'>" + dtAccDetail.Rows[j]["Req_Qty"] + "</td>";
                    StrAccDetail += "   <td align='left' valign='top'style='font-size:X-small'>" + dtAccDetail.Rows[j]["PO_Date"] + "</td>";
                    StrAccDetail += "   <td align='right' valign='top'style='font-size:X-small'>" + Gobj.ConvertToFloat(dtAccDetail.Rows[j]["PO_Qty"].ToString(), 1) + "</td>";
                    StrAccDetail += "   <td align='right' valign='top'style='font-size:X-small'>" + Gobj.ConvertToFloat(dtAccDetail.Rows[j]["Rec_Qty"].ToString(), 1) + "</td>";
                    StrAccDetail += "   <td align='right' valign='top'style='font-size:X-small'>" + Gobj.ConvertToFloat(dtAccDetail.Rows[j]["Bal"].ToString(), 1) + "</td>";
                    StrAccDetail += "   <td align='Left' valign='top'style='font-size:X-small'>" + (dtAccDetail.Rows[j]["Bal"].ToString() == "0" ? "" : dtAccDetail.Rows[j]["Del_Date"]) + "</td>";
                    StrAccDetail += "   <td align='Left' valign='top'style='font-size:X-small'>" + (dtAccDetail.Rows[j]["Bal"].ToString() == "0" ? "" : dtAccDetail.Rows[j]["NuDel_Date"]) + "</td>";
                    StrAccDetail += "   <td align='Left' valign='top'style='font-size:X-small'>" + (dtAccDetail.Rows[j]["Bal"].ToString() == "0" ? "" : dtAccDetail.Rows[j]["Rev_Del_Date"]) + "</td>";
                    StrAccDetail += "   <td align='Left' valign='top'style='font-size:X-small'>" + (dtAccDetail.Rows[j]["Bal"].ToString() == "0" ? "" : dtAccDetail.Rows[j]["Rev_NuDel_Date"]) + "</td>";
                    StrAccDetail += "   <td align='Left' valign='top'style='font-size:X-small'>" + dtAccDetail.Rows[j]["PoDateRevisionRemarks"] + "</td>";
                    StrAccDetail += "</tr>";
                }
                StrAccDetail += "</table>";
            }

            litGlobalTAndA.Text = strBuyerOrder + strFITAvg + StrAccDetail;

        }
    }
}