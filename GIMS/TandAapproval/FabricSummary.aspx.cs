using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_Popup_FabricStatus : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["KeyNo"] != null)
        {
            if (Request.QueryString["MatType"].ToString() == "F")
                ltrView.Text = GetFabricStatus(Request.QueryString["KeyNo"].ToString());
            else if (Request.QueryString["MatType"].ToString() == "A")
                ltrView.Text = GetTrimStatus(Request.QueryString["KeyNo"].ToString());
        }
    }

    public static string GetFabricStatus(string KeyNo)
    {
        string strBuyerOrder = "";

        DataTable dt1 = new DataTable();
        try
        {
            string StrSelect = "select *,CONVERT(nvarchar(10),Del_Date,103) as Del_Date," +
                " CONVERT(nvarchar(10),NuDel_Date,103) as NuDel_Date " +
                " from Vw_Merchant_Fabric_QQ_REQ_225 where Key_number = '" + KeyNo + "' ORder By Fabric_type desc";
            dt1 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];


            if (dt1.Rows.Count > 0)
            {

                strBuyerOrder += "<table width='100%' border='1' cellspacing='0' cellpadding='1' bordercolor='#7e7e7e' style='font: normal 10px   Arial, Helvetica, sans-serif; border-collapse: collapse;' id='tblFabric'>";
                strBuyerOrder += "<tr style='background-color: #c0c0c0'><td colspan='12' align='center' style='font: bold 12px /25px Arial, Helvetica, sans-serif;'>Fabric Status  </td> </tr>";

                //strBuyerOrder += "<td align='right'><a title='Report' href='javascript:popitup1(\"?keyno=" + KeyNumber + "&Buyer=" + Buyer.Replace("&", "amp;") + "~" + StyleNumber + "\")'><img src='/images/ddreport.png' height='25' width='25' /></a></td>";
                //strBuyerOrder += "<td align='right'> <a title='Large Size' href='/ReportView/FabricView.aspx?ID=" + KeyNumber.ToString() + "' target='_blank'><img src='/images/magnifier.png' height='25' width='25' /></a></td></tr>";


                strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'><td align='left' valign='top' width='30%' style='font-weight:bold'>Supplier</td>";
                strBuyerOrder += "<td align='left' valign='top' width='17%' style='font-weight:bold'>Fabric/<br>Type</td>";
                strBuyerOrder += "<td align='left' valign='top'  width='13%' style='font-weight:bold'>Qlty /<br>Colour</td>";

                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Req<br>Date</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Req<br>Raised</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Order<br>Date</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Order<br>Qty</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Recd<br>Qty</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Bal<br>Qty</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Supp.<br>Del.Dt.</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>End<br>Date</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Bulk<br>In<br>House</td></tr>";

                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    strBuyerOrder += "<tr><td rowspan='2' width='30%' align='left' valign='top'>" + dt1.Rows[i]["Vendor"] + "<br><span style='text-align:right'><b>Avg :</b>" + dt1.Rows[i]["Cutting_Avg"] + "</span></td>";
                    strBuyerOrder += "<td width='17%' align='left' valign='top'>" + dt1.Rows[i]["Fabric"] + "</td>";
                    strBuyerOrder += "<td width='13%' align='left' valign='top'>" + dt1.Rows[i]["Quality"] + "</td>";
                    strBuyerOrder += "<td align='right' valign='top'>" +
                        (Convert.ToString(dt1.Rows[i]["Req_Date"]) == "" ? " " : (Convert.ToDateTime(dt1.Rows[i]["Req_Date"]).ToString("dd-MMM")))
                        + "</td>";

                    //http://192.168.41.4:89/TandAapproval/Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=17-3045&MatId=2%20&Colorid=34633&Print=0&Size=0&AccType=&Type=F&Quality=1034&Process=DYED&Import=2&Units=MTR&Reorder=0


                    //   string URL = "/TandAapproval/Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + KeyNumber + "&MatId="
                    //+ dttrim.Rows[i]["AccessoryID"] + "&Colorid=" + ColourID + "&Print=0&Size=0&AccType="
                    //+ TypeID + "&Type=A&Quality=&Process=0&Import=0&Units=&Reorder=0";

                    //  URL = "javascript:window.open('" + URL + "";


                    //http://192.168.41.4:89/TandAapproval/POStatusPopUp.aspx?KeyNumber=17-3045&MatId=534&Colorid=34640&Print=0&Quality=1570&Type=F&Size=0&AccType=&Process=Washed&Import=2&Units=KGS


                    string URL = "/TandAapproval/Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + dt1.Rows[i]["Key_Number"] + "&";
                    URL += "MatId=" + dt1.Rows[i]["FabricId"] + "&Colorid=" + dt1.Rows[i]["ColourId"] + "&Print=" + dt1.Rows[i]["PrintId"] + "&";
                    URL += "Size=0&AccType=&Type=F&Quality=" + dt1.Rows[i]["QualityId"] + "&Process=" + dt1.Rows[i]["Process"] + "&";
                    URL += "Import=" + dt1.Rows[i]["Import"] + "&Units=" + dt1.Rows[i]["UNITS"] + "&Reorder=0";

                    URL = "javascript:window.open('" + URL + "";



                    strBuyerOrder += "<td align='right' valign='top'> ";
                    strBuyerOrder += "<a herf=\"#\" onClick=\"" + URL + "','mywinProd','width=1200,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\"><u> " + dt1.Rows[i]["Req_Qty"] + " </u> </a> </td> ";




                    //   strBuyerOrder += "<td align='right' valign='top'>" + dt1.Rows[i]["Req_Qty"] + "</td>";

                    string POURL = "/TandAapproval/POStatusPopUp.aspx?KeyNumber=" + dt1.Rows[i]["Key_Number"] + "&";
                    POURL += "MatId=" + dt1.Rows[i]["FabricId"] + "&Colorid=" + dt1.Rows[i]["ColourId"] + "&Print=" + dt1.Rows[i]["PrintId"] + "&";
                    POURL += "Size=0&AccType=&Type=F&Quality=" + dt1.Rows[i]["QualityId"] + "&Process=" + dt1.Rows[i]["Process"] + "&";
                    POURL += "Import=" + dt1.Rows[i]["Import"] + "&Units=" + dt1.Rows[i]["UNITS"] + "&Reorder=0";

                    POURL = "javascript:window.open('" + POURL + "";

                    strBuyerOrder += "<td align='right' valign='top'>" +
                        (Convert.ToString(dt1.Rows[i]["PO_Date"]) == "" ? " " : (Convert.ToDateTime(dt1.Rows[i]["PO_Date"]).ToString("dd-MMM")))
                        + "</td>";
                    //  strBuyerOrder += "<td align='right' valign='top'>" + dt1.Rows[i]["Ordered_Qty"] + "</td>";

                    strBuyerOrder += "<td align='right' valign='top'> ";
                    strBuyerOrder += "<a herf=\"#\" onClick=\"" + POURL + "','mywinProd','width=1200,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\"><u>" + dt1.Rows[i]["Ordered_Qty"] + " </u> </a> </td> ";


                    string GRNURL = "/TandAapproval/ProcessFabricLaser.aspx?Key_Number=" + dt1.Rows[i]["Key_Number"] + "&Style=&";
                    GRNURL += "Fab_ID=" + dt1.Rows[i]["FabricId"] + "&ColorID=" + dt1.Rows[i]["ColourId"] + "&PrintID=" + dt1.Rows[i]["PrintId"] + "&";
                    GRNURL += "Size=0&AccType=&MType=F&Filter=GRN&QualityID=" + dt1.Rows[i]["QualityId"] + "&Process=" + dt1.Rows[i]["Process"] + "&";
                    GRNURL += "Import=" + dt1.Rows[i]["Import"] + "&Units=" + dt1.Rows[i]["UNITS"] + "&Reorder=0";
                    GRNURL = "javascript:window.open('" + GRNURL + "";

                    strBuyerOrder += "<td align='right' valign='top'> ";
                    strBuyerOrder += "<a herf=\"#\" onClick=\"" + GRNURL + "','mywinProd','width=1200,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\"><u>" + Math.Round(Convert.ToDecimal(Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : dt1.Rows[i]["Rec_Qty"]), 2) + "</u> </a> </td> ";

                    //strBuyerOrder += "<td align='right' valign='top'>" + Math.Round(Convert.ToDecimal(Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : dt1.Rows[i]["Rec_Qty"]), 2) + "</td>";
                                  

                    if (((Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"])) - (Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"]))) > 0)
                    {

                        //strBuyerOrder += "<td align='right' valign='top'> ";
                        //strBuyerOrder += "<a herf=\"#\" onClick=\"" + GRNURL + "','mywinProd','width=1200,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\"><u><b>+"
                        //    + Math.Round(Convert.ToDecimal((Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"])) - (Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"]))), 2)
                        //    + "</b> </u> </a> </td> ";

                       strBuyerOrder += "<td align='right' valign='top'><b>+" + Math.Round(Convert.ToDecimal((Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"])) - (Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"]))), 2) + "</b></td>";
                    }
                    else if (((Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"])) - (Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"]))) < 0)
                    {
                        //strBuyerOrder += "<td align='right' valign='top'> ";
                        //strBuyerOrder += "<a herf=\"#\" onClick=\"" + GRNURL + "','mywinProd','width=1200,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\"><u><b>+"
                        //    + Math.Round(Convert.ToDecimal((Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"])) - (Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"]))), 2) 
                        //    + "</b> </u> </a> </td> ";

                        strBuyerOrder += "<td align='right' valign='top'>" + Math.Round(Convert.ToDecimal((Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"])) - (Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"]))), 2) + "</td>";
                    }
                    else
                    {
                        strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                    }


                    if (((Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"])) - (Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"]))) >= 0)
                    {
                        strBuyerOrder += "<td align='center' valign='top'>INH</td>";
                    }
                    else
                    {
                        strBuyerOrder += "<td align='center' valign='top'>" + (Convert.ToString(dt1.Rows[i]["Del_Date"]) == "" ? " " : (Convert.ToDateTime(dt1.Rows[i]["Del_Date"]).ToString("dd-MMM"))) + "</td>";
                    }

                    strBuyerOrder += "<td align='center' valign='top'>" +
                        (Convert.ToString(dt1.Rows[i]["NuDel_Date"]) == "" ? " " : (Convert.ToDateTime(dt1.Rows[i]["NuDel_Date"]).ToString("dd-MMM")))
                        + "</td>";


                    if (((Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"])) - (Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"]))) >= 0)
                    {
                        strBuyerOrder += "<td align='center' valign='top'>" +
                            (Convert.ToString(dt1.Rows[i]["Grn_DT"]) == "" ? " " : (Convert.ToDateTime(dt1.Rows[i]["Grn_DT"]).ToString("dd-MMM")))
                            + "</td></tr>";
                    }
                    else
                    {
                        strBuyerOrder += "<td align='center' valign='top'> </td></tr>";
                    }

                    string FabricType = "";
                    if (dt1.Rows[i]["Fabric_type"].ToString() == "4")
                        FabricType = "Main";
                    else if (dt1.Rows[i]["Fabric_type"].ToString() == "3")
                        FabricType = "Linning";
                    else if (dt1.Rows[i]["Fabric_type"].ToString() == "2")
                        FabricType = "Other Fabric";

                    strBuyerOrder += "<tr><td>" + FabricType + "</td>";
                    strBuyerOrder += "<td colspan='5' >" + dt1.Rows[i]["Colour"] + " " + dt1.Rows[i]["P_Print"] + "</td>";
                    if (Convert.ToString(dt1.Rows[i]["NuDel_Date"]) != "")
                    {
                        if (Convert.ToDateTime(dt1.Rows[i]["NuDel_Date"]) > System.DateTime.Now)
                        {
                            strBuyerOrder += "<td style='color:Red'>" + (Convert.ToString(dt1.Rows[i]["NuDel_Date"]) == "" ? " " : (Convert.ToDateTime(dt1.Rows[i]["NuDel_Date"]).ToString("dd-MMM"))) + "</td></tr>";
                        }
                        else
                        {
                            strBuyerOrder += "<td>&nbsp;</td></tr>";
                        }
                    }
                }
                strBuyerOrder += "</table>";
                //  litFabricStatus.Text = strBuyerOrder;

            }

        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return strBuyerOrder;

    }


    public static string GetTrimStatus(string KeyNo)
    {
        string strBuyerOrder = "";
        DataTable dttrim = new DataTable();
        try
        {
            string StrSelect = "select *,CONVERT(nvarchar(10),Del_Date,103) as Del_Date," +
                " CONVERT(nvarchar(10),NuDel_Date,103) as NuDel_Date " +
                " from Vw_Merchant_Accessory_239 where Key_number = '" + KeyNo + "'";
            dttrim = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];

            if (dttrim.Rows.Count > 0)
            {
                
                strBuyerOrder += "<table width='100%' border='1' cellspacing='0' cellpadding='1' bordercolor='#7e7e7e' style='font: normal 10px   Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
                strBuyerOrder += "<tr style='background-color: #c0c0c0'><td colspan='11' align='center' style='font: bold 12px /25px Arial, Helvetica, sans-serif;'>Trims Status</td></tr>";
                //strBuyerOrder += "<td align='right'><a title='Report' href='javascript:popitup2(\"?keyno=" + KeyNumber + "&Buyer=" + Buyer.Replace("&", "amp;") + "~" + StyleNumber + "\")'><img src='/images/ddreport.png' height='25' width='25' /></a></td>";
                //strBuyerOrder += "<td  align='right'><a title='Large Size' href='/ReportView/TrimView.aspx?ID=" + KeyNumber + "' target='_blank'><img src='/images/magnifier.png' height='25' width='25' /></a></td></tr>";

                strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;font-weight:bold'><td align='left' valign='top'>Accessory</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Type</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Colour</td>";

                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Req<br>Date</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Req<br>Raised</td>";

                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Order<br>Date</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Order<br>Qty</td>";

                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Recd<br>Qty</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Bal<br>Qty</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Supp.<br>Del.Dt.</td>";
                strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>End<br>Date</td></tr>";



                for (int i = 0; i < dttrim.Rows.Count; i++)
                {


                    //strBuyerOrder += "<tr><td width='16%' align='left' valign='top'>";
                    //string str = Convert.ToString(dttrim.Rows[i]["Accessory"]);
                    //strBuyerOrder += "<a id='a2' runat='server' class='thickbox' title='aaa' href='../DrillDownReport/material-status-required.aspx?keyno=" + ddlKeyNo.SelectedValue.ToString() + "&accessory=" + dttrim.Rows[i]["Accessory"] + "&Type=" + dttrim.Rows[i]["Type"] + "&Rnd=&amp;TB_iframe=true&amp;height=400&amp;width=980'>" + dttrim.Rows[i]["Accessory"] + "</a></td>";
                    //strBuyerOrder += "<a href='javascript:popitup1(\"?keyno=" + ddlKeyNo.SelectedValue + "&accessory=" + dttrim.Rows[i]["Accessory"] + "\")'>" + dttrim.Rows[i]["Accessory"] + "</a></td>";

                    strBuyerOrder += "<tr><td width='16%' align='left' valign='top'>" + dttrim.Rows[i]["Accessory"] + "</td>";
                    strBuyerOrder += "<td width='12%' align='left' valign='top'>" + dttrim.Rows[i]["Type"] + "</td>";
                    strBuyerOrder += "<td width='12%' align='left' valign='top'>" + dttrim.Rows[i]["Colour"] + "</td>";

                    string ColourID = dttrim.Rows[i]["ColourID"].ToString() == "" ? "0" : dttrim.Rows[i]["ColourID"].ToString();
                    string TypeID = dttrim.Rows[i]["TypeID"].ToString() == "" ? "0" : dttrim.Rows[i]["TypeID"].ToString();

                    string URL = "/TandAapproval/Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + KeyNo + "&MatId="
                        + dttrim.Rows[i]["AccessoryID"] + "&Colorid=" + ColourID + "&Print=0&Size=0&AccType="
                        + TypeID + "&Type=A&Quality=&Process=0&Import=0&Units=&Reorder=0";

                    URL = "javascript:window.open('" + URL + "";

                    strBuyerOrder += "<td width='12%' align='left' valign='top'>" + (Convert.ToString(dttrim.Rows[i]["Req_Date"]) == "" ? " " : (Convert.ToDateTime(dttrim.Rows[i]["Req_Date"]).ToString("dd-MMM"))) + "</td>";
                    strBuyerOrder += "<td width='12%' align='right' valign='top' >";
                    strBuyerOrder += "<a herf=\"#\" onClick=\"" + URL + "','mywinProd','width=1200,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\"><u> " + Math.Round(Convert.ToDecimal(Convert.ToString(dttrim.Rows[i]["Req_Qty"]) == "" ? 0 : dttrim.Rows[i]["Req_Qty"]), 2) + " </u> </a> </td> ";
                    strBuyerOrder += "<td width='12%' align='left' valign='top'>" + (Convert.ToString(dttrim.Rows[i]["Po_Date"]) == "" ? " " : (Convert.ToDateTime(dttrim.Rows[i]["Po_Date"]).ToString("dd-MMM"))) + "</td>";

                    URL = " /TandAapproval/POStatusPopUp.aspx?KeyNumber=" + KeyNo + "&MatId=" + dttrim.Rows[i]["AccessoryID"]
                    + "&Colorid=" + ColourID + "&Print=0&Quality=&Type=A&Size=0&AccType=" + TypeID + "&Process=0&Import=0&Units=";
                    URL = "javascript:window.open('" + URL + "";

                    strBuyerOrder += "<td width='12%' align='right' valign='top' >";
                    strBuyerOrder += "<a herf=\"#\" onClick=\"" + URL + "','mywinProd','width=1200,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\"><u> " + Math.Round(Convert.ToDecimal(Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : dttrim.Rows[i]["Po_Qty"]), 2) + " </u> </a> </td> ";

                    //  strBuyerOrder += "<td width='12%' align='right' valign='top'></td>";

                    strBuyerOrder += "<td width='12%' align='right' valign='top'>" + Math.Round(Convert.ToDecimal(Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : dttrim.Rows[i]["Rec_Qty"]), 2) + "</td>";
                    if (((Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Rec_Qty"])) - (Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Po_Qty"]))) > 0)
                    {
                        strBuyerOrder += "<td width='12%' align='right' valign='top'><b>+" + Math.Round(Convert.ToDecimal((Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Rec_Qty"])) - (Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Po_Qty"]))), 2) + "</b></td>";
                    }
                    else if (((Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Rec_Qty"])) - (Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Po_Qty"]))) < 0)
                    {
                        strBuyerOrder += "<td width='12%' align='right' valign='top'>" + Math.Round(Convert.ToDecimal((Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Po_Qty"])) - (Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Rec_Qty"]))), 2) + "</td>";
                    }
                    else
                    {
                        strBuyerOrder += "<td width='12%' align='left' valign='top'>&nbsp;</td>";
                    }

                    if (((Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Rec_Qty"])) - (Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Po_Qty"]))) >= 0)
                    {
                        strBuyerOrder += "<td width='12%' align='center' valign='top'>INH</td>";
                    }
                    else
                    {
                        strBuyerOrder += "<td width='12%' align='center' valign='top'>" + (Convert.ToString(dttrim.Rows[i]["Del_Date"]) == "" ? " " : (Convert.ToDateTime(dttrim.Rows[i]["Del_Date"]).ToString("dd-MMM"))) + "</td>";
                    }

                    if (Convert.ToString(dttrim.Rows[i]["NuDel_Date"]) != "")
                    {
                        if (Convert.ToDateTime(dttrim.Rows[i]["NuDel_Date"]) > System.DateTime.Now)
                        {
                            strBuyerOrder += "<td style='color:Red'>" + (Convert.ToString(dttrim.Rows[i]["NuDel_Date"]) == "" ? " " : (Convert.ToDateTime(dttrim.Rows[i]["NuDel_Date"]).ToString("dd-MMM"))) + "</td></tr>";
                        }
                        else
                        {
                            strBuyerOrder += "<td>&nbsp;</td></tr>";
                        }
                    }

                }
                strBuyerOrder += "</table>";
                

            }
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return strBuyerOrder;

    }


}