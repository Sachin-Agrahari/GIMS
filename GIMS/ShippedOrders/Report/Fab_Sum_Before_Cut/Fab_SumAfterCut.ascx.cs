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

public partial class ShippedOrders_Report_Fab_Sum_Before_Cut_Fab_SumAfterCut : System.Web.UI.UserControl
{
    #region Defined Global Variable
    string str = string.Empty;
    decimal TotReqSamAvg, TotReqraised, TotPoRaised, TotFabRec, TotcutQty, TotFabReqCutAvg, TotExtraFab, TotActFabInstore, TotSampQty, TotDifferent;
    public static string Fabric = string.Empty;
    public static string Print = string.Empty;
    public static string Color = string.Empty;
    public static string Quality_ID = string.Empty;
    public static string Process_ID = string.Empty;
    public static string CompCode = string.Empty;
    public static string KeyNumber = string.Empty;

    #endregion
    #region call Bindreport on Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            KeyNumber = Request.QueryString["Key_Number"];
            Fabric = Request.QueryString["fabric_ID"] == null ? "" : Request.QueryString["fabric_ID"].ToString();
            Print = Request.QueryString["Print_ID"] == null ? "" : Request.QueryString["Print_ID"].ToString();
            Color = Request.QueryString["Colour_ID"] == null ? "" : Request.QueryString["Colour_ID"].ToString();
            Quality_ID = Request.QueryString["Quality_ID"] == null ? "" : Request.QueryString["Quality_ID"].ToString();
            Process_ID = Request.QueryString["Process_ID"] == null ? "" : Request.QueryString["Process_ID"].ToString();


            BindReport();
            //string Key_Number = "14-7377";
            //string CompCode = "GG198";
            //BindReport(Key_Number, CompCode);

        }

    }
    #endregion
    #region BindReport
    public void BindReport()
    {
        SqlParameter[] paramsToStore = new SqlParameter[7];
        paramsToStore[0] = new SqlParameter("@key_number", SqlDbType.NVarChar);
        paramsToStore[0].Size = 1000;
        paramsToStore[0].Value = KeyNumber;
        paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
        paramsToStore[1].Size = 20;
        paramsToStore[1].Value = CompCode;
        paramsToStore[2] = new SqlParameter("@fabric_ID", SqlDbType.NVarChar);
        paramsToStore[2].Size = 20;
        paramsToStore[2].Value = Fabric;
        paramsToStore[3] = new SqlParameter("@Print_ID", SqlDbType.NVarChar);
        paramsToStore[3].Size = 20;
        paramsToStore[3].Value = Print;
        paramsToStore[4] = new SqlParameter("@Colour_ID", SqlDbType.NVarChar);
        paramsToStore[4].Size = 20;
        paramsToStore[4].Value = Color;
        paramsToStore[5] = new SqlParameter("@Quality_ID", SqlDbType.NVarChar);
        paramsToStore[5].Size = 20;
        paramsToStore[5].Value = Quality_ID;
        paramsToStore[6] = new SqlParameter("@Process_ID", SqlDbType.NVarChar);
        paramsToStore[6].Size = 20;
        paramsToStore[6].Value = Process_ID;
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_Cutting_Details_PP", paramsToStore).Tables[0];



        str = "  <table width='1150px' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse; border-bottom: solid; border-top:solid; border-Left:solid;border-Right:solid'> ";

        //////////  str += "    <tr style='border-bottom: solid 1 2px #000000'> ";
        //////////  str += " <td rowspan='3'  style='border-bottom:solid'>&nbsp;</td> ";
        //////////  str += " <td rowspan='3' style='border-bottom:solid'>&nbsp;</td> ";
        //////////  str += " <td rowspan='3' style='border-bottom:solid'>&nbsp;</td> ";
        //////////  str += " <td rowspan='3' style='border-bottom:solid'>&nbsp;</td> ";
        //////////  str += " <td rowspan='3' style='width:100px;border-bottom:solid'>&nbsp;</td> ";
        //////////  str += " <td rowspan='3' style='border-bottom:solid'>&nbsp;</td> ";
        ////////////  str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' rowspan='3'>A</td> ";
        //////////  str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' rowspan='3'>B</td> ";

        //////////  str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' rowspan='3'>D</td> ";
        //////////  str += " <td align='center' valign='top' style='font-weight: bold;'>E = (A*B) </td> ";
        //////////  //str += " <td align='center' valign='Center' style='font-weight: bold' rowspan='2'>G</td>  ";
        //////////  str += " <td align='center' valign='Center' style='font-weight: bold;' >H</td> ";
        //////////  str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' rowspan='3'>C</td> ";
        //////////  str += " <td align='center' valign='Center' style='font-weight: bold;'>A </td> ";
        //////////  str += " <td align='center' valign='top' style='font-weight: bold;border-bottom:solid' rowspan='3'>M = (K*D)</td> ";
        //////////  str += " <td align='center' valign='top' style='font-weight: bold;'>N = (I-M) </td> ";
        //////////  //str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' rowspan='2'>P</td> ";
        //////////  str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' rowspan='3'>P</td>";
        //////////  str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' rowspan='3'>Q</td>";
        //////////  str += " </tr> ";

        //////////  str += " <tr> ";
        //////////  str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid'>F </td> ";
        //////////  str += " <td align='center' valign='top' style='font-weight: bold;border-bottom:solid'> I </td> ";
        //////////  str += " <td align='center' valign='top' style='font-weight: bold;border-bottom:solid'> K </td> ";
        //////////  str += " <td align='center' valign='top' style='font-weight: bold;border-bottom:solid' rowspan='2'> O = ((N*100)/M)</td> ";
        //////////  str += " </tr> ";

        //////////  str += " <tr> ";
        //////////  str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid'> G</td> ";
        //////////  str += " <td align='center' valign='top' style='font-weight: bold;border-bottom:solid'>  J = (((I-H)*100)/H)</td> ";
        //////////  str += " <td align='center' valign='top' style='font-weight: bold;border-bottom:solid'>  L= (((K-A)*100)/A)</td> ";

        //////////  str += " </tr> ";


        str += " <tr> ";
        str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' rowspan='4'>Merchant</td> ";
        str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' rowspan='4'>Buyer</td> ";
        str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' rowspan='4'>Style No</td> ";
        str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' rowspan='4'>Key number</td> ";
        str += " <td align='center' valign='Center' style='font-weight: bold;width:100px;border-bottom:solid' rowspan='4'>Fabric Details</td> ";
        //   str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' rowspan='4'>Process</td> ";
        //  str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' rowspan='4'>BO Qty</td> ";
        str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' rowspan='4'>Sample Avg.</td> ";
        str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' rowspan='4'>Production Avg.<br />       (After PP)</td> ";

        str += " <td align='center' valign='Center' style='font-weight: bold;'>Required As Per Sample Avg.  </td> ";
        //str += " <td align='center' valign='Center' style='font-weight: bold' rowspan='3'>Requisition <br />  Raised</td> ";
        str += " <td align='center' valign='Center' style='font-weight: bold;' >PO<br />  Raised</td> ";



        //   str += " <td align='center' valign='Center' style='font-weight: bold;'>Fabric Received      </td> ";
        //str += " <td align='center' valign='top' style='font-weight: bold'>Cut Qty </td> ";
        str += " <td align='center' valign='Center' style='font-weight: bold;'> Bo Qty </td> ";
        str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid'rowspan='3'> Avg.<br />   (Mean Avg. <br />  After Cutting)</td> ";
        str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' rowspan='3'>Fabric Required As Per<br />  Cut Avg.";
        str += " </td> ";
        //     str += " <td align='center' valign='Center' style='font-weight: bold;'>Extra Fabric as per Cut Avg</td> ";
        //str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' rowspan='3'>Sample Qty.</td>";
        // str += " <td align='center' valign='Center' style='font-weight: bold' rowspan='3'> </td> ";
        //  str += " <td align='center' valign='Center' style='font-weight: bold;' rowspan='3'>Differentiation </td> ";
        str += " </tr> ";

        str += " <tr> ";
        str += " <td align='center' valign='Center' style='font-weight: bold;' >Extra Raised</td> ";
        str += " <td align='center' valign='Center' style='font-weight: bold;'  > Extra%  </td> ";
        str += " <td align='center' valign='Center' style='font-weight: bold;'  >Extra Cut%</td> ";

        //    str += " <td align='center' valign='Center' style='font-weight: bold;'  rowspan='2'>Fabric as per ledger</td> ";
        str += " </tr> ";

        //str += " <tr> ";
        //str += " <td align='center' valign='Center' style='font-weight: bold;' > CPL </td> ";
        //str += " </tr> ";

        str += " <tr> ";
        // str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' rowspan='2'> 	</td> ";
        str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' >Requisition Raised</td> ";
        str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' > Fabric Received</td> ";
        str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' > Cut Docket / Cut Qty </td> ";
        //str += " <td align='center' valign='Center' style='font-weight: bold;' >Issue to Sample</td> ";
        //  str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' rowspan='2'>Physical Fabric in store</td> ";
        //  str += " <td align='center' valign='Center' style='font-weight: bold;border-bottom:solid' rowspan='2'> </td> ";
        // str += " <td align='center' valign='Center' style='font-weight: bold;' >Rate</td> ";
        str += " </tr> ";



        for (int i = 0; i < dt.Rows.Count; i++)
        {
            try
            {
                float a = float.Parse(dt.Rows[i]["OrderQty"].ToString());
                float b = float.Parse(dt.Rows[i]["Cutting_avg"].ToString());
                float c = float.Parse(dt.Rows[i]["Cutt_avg_PP"].ToString());
                float d = float.Parse(dt.Rows[i]["Final_Avg"].ToString());
                float e = a * b;
                float g = float.Parse(dt.Rows[i]["Requisition_Qty"].ToString());
                float I = float.Parse(dt.Rows[i]["Grn_Qty"].ToString());
                float f = ((g - e) * 100) / e;

                float h = float.Parse(dt.Rows[i]["PO_Qty"].ToString());
                float j = (((I - h) * 100) / h);

                float k = float.Parse(dt.Rows[i]["cut_Rec_qty"].ToString());

                if (k == 0)
                    continue;
                float l = (((float.Parse(dt.Rows[i]["cut_ord_qty"].ToString()) - a) * 100) / a);
                float m = k * d;
                float n = I - m;

                float CPLPer = float.Parse(dt.Rows[i]["CPL"].ToString()); ;
                float CPL = (m * CPLPer) / 100;

                float CutWastage = (m * 3) / 100;

                float p = I - float.Parse(dt.Rows[i]["iss_qty"].ToString());


                float FabTotWastageSample = m + float.Parse(dt.Rows[i]["Iss_Sample_Qty"].ToString()) + CutWastage + CPL;
                float ExtraFabCut = n - (float.Parse(dt.Rows[i]["Iss_Sample_Qty"].ToString()) + CutWastage + CPL);
                float o = ((ExtraFabCut * 100) / FabTotWastageSample);

                float Diffentiation = ExtraFabCut - p;
                float Rate = float.Parse(dt.Rows[i]["Rate"].ToString());
                float DiffAmount = Diffentiation * Rate;

                float FinalDisplayValue = I > h ? (I - ((((float.Parse(dt.Rows[i]["cut_ord_qty"].ToString()) > a) ? float.Parse(dt.Rows[i]["cut_ord_qty"].ToString()) : a) * d))) : h - (((float.Parse(dt.Rows[i]["cut_ord_qty"].ToString()) > a ? float.Parse(dt.Rows[i]["cut_ord_qty"].ToString()) : a) * d));

                float FinalDisplayValuePer = (FinalDisplayValue * 100) / (I > h ? I : h);

                string dis = FinalDisplayValue >= 0 ? ("  <span style='color:green'> Excess to be  <br/> " + Math.Round(FinalDisplayValue, 0).ToString() + " (" + Math.Round(FinalDisplayValuePer, 0).ToString() + "%) </span> ") : (" <span style='color:Red'> Short to be  <br/>  " + Math.Round(FinalDisplayValue, 0).ToString() + " (" + Math.Round(FinalDisplayValuePer, 0).ToString() + "%) </span>");

                string str1 = "Select style from export_Order Where Key_Number in (Select item from dbo.split('" + dt.Rows[i]["Key_number"].ToString() + "',','))";
                string StyleID = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str1).ToString();

                string URL_Req = "javascript:window.open('../../../TandAapproval/Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + KeyNumber + "&MatId=" + dt.Rows[i]["Fabric"].ToString() + "&Colorid=" + dt.Rows[i]["Colour"].ToString() + "&Print=" + dt.Rows[i]["Print"].ToString() + "&Size=" + 0 + "&Type=F&AccType=" + 0 + "&Quality=" + dt.Rows[i]["Quality"].ToString() + "&Process=" + dt.Rows[i]["Fab_Acc_Process"].ToString() + "&Import=&Units=" + dt.Rows[i]["UOM_Name"].ToString() + "";
                string URL_PO = "javascript:window.open('../../../TandAapproval/POStatusPopUp.aspx?KeyNumber=" + KeyNumber + "&MatId=" + dt.Rows[i]["Fabric"].ToString() + "&Colorid=" + dt.Rows[i]["Colour"].ToString() + "&Print=" + dt.Rows[i]["Print"].ToString() + "&Quality=" + dt.Rows[i]["Quality"].ToString() + "&Type=F&Size= 0&AccType=0&Process=" + dt.Rows[i]["Fab_Acc_Process"].ToString() + "&Import=";
                string URL_MatRec = "javascript:window.open('../../../TandAapproval/ProcessFabricLaser.aspx?Style=" + StyleID + "&Key_Number=" + KeyNumber + "&Fab_ID=" + dt.Rows[i]["Fabric"].ToString() + "&PrintID=" + dt.Rows[i]["Print"].ToString() + "&ColorID=" + dt.Rows[i]["Colour"].ToString() + "&QualityID=" + dt.Rows[i]["Quality"].ToString() + "&MType=F&Size= 0&AccType=0&Filter=GRN&Process=" + dt.Rows[i]["Fab_Acc_Process"].ToString() + "&Import=&Units=" + dt.Rows[i]["UOM_Name"].ToString() + "";
                string URL_LeftOver = "javascript:window.open('../../../TandAapproval/ProcessFabricLaser.aspx?Style=" + StyleID + "&Key_Number=" + KeyNumber + "&Fab_ID=" + dt.Rows[i]["Fabric"].ToString() + "&PrintID=" + dt.Rows[i]["Print"].ToString() + "&ColorID=" + dt.Rows[i]["Colour"].ToString() + "&QualityID=" + dt.Rows[i]["Quality"].ToString() + "&MType=F&Size= 0&AccType=0&Filter=&Process=" + dt.Rows[i]["Fab_Acc_Process"].ToString() + "&Import=&Units=" + dt.Rows[i]["UOM_Name"].ToString() + "";


                string URL_Prod = "javascript:window.open('../../../ExportOrder/Report/FabricProdAvgDetail/Default_Popup.aspx?AvGType=P&StyleFabID=" + dt.Rows[i]["Style_Fab_Id"].ToString() + "&fabric=" + dt.Rows[i]["Fabric"].ToString() + "&print=" + dt.Rows[i]["Print"].ToString() + "&color=" + dt.Rows[i]["Colour"].ToString() + "&quality=" + dt.Rows[i]["Quality"].ToString() + "&process=" + dt.Rows[i]["Fab_Acc_Process"].ToString() + "";
                string URL_Final = "javascript:window.open('../../../ExportOrder/Report/FabricFinalAvgDetail/Default_Popup.aspx?AvGType=F&StyleFabID=" + dt.Rows[i]["Style_Fab_Id"].ToString() + "&fabric=" + dt.Rows[i]["Fabric"].ToString() + "&print=" + dt.Rows[i]["Print"].ToString() + "&color=" + dt.Rows[i]["Colour"].ToString() + "&quality=" + dt.Rows[i]["Quality"].ToString() + "&process=" + dt.Rows[i]["Fab_Acc_Process"].ToString() + "";



                str += " <tr> ";
                str += " <td align='Left' valign='top'>" + dt.Rows[i]["ProdMerchant"].ToString() + "</td> ";
                str += " <td align='Left' valign='top'>" + dt.Rows[i]["Buyer_Name"].ToString() + "</td> ";
                str += " <td align='Left' valign='top'>" + dt.Rows[i]["STYLENO"].ToString() + "</td> ";
                str += " <td align='Left' valign='top'>" + dt.Rows[i]["Key_Number"].ToString() + "</td> ";
                str += " <td align='Left' valign='top'>" + dt.Rows[i]["Item"].ToString() + " <br/><br/> " + dt.Rows[i]["Fab_Acc_Process"].ToString() + "</td> ";

                // str += " <td align='Left' valign='top' >" + dt.Rows[i]["Fab_Acc_Process"].ToString() + "</td> ";
                // str += " <td align='Right' valign='top' >" + Math.Round(a, 2).ToString() + "</td> ";
                str += " <td align='Right' valign='top' > " + Math.Round(b, 2).ToString() + "<br/><br/>" + dt.Rows[i]["UOM_Name"].ToString() + "</td> ";
                //str += " <td align='Right' valign='top' > " + Math.Round(c, 2).ToString() + "<br/><br/>" + dt.Rows[i]["UOM_Name"].ToString() + "</td> ";            
                str += "  <td  align='Right' valign='top' style='text-decoration: underline;'> <a herf=\"#\" onClick=\"" + URL_Prod + "','mywinProd','width=550,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\"> " + Math.Round(c, 2).ToString() + "<br/><br/>" + dt.Rows[i]["UOM_Name"].ToString() + " </a></td>";

                //str += " <td align='Right' valign='top' >  " + Math.Round(d,2).ToString() + "<br/><br/>" + dt.Rows[i]["UOM_Name"].ToString() + "</td> ";

                str += " <td align='Right' valign='top' >" + Math.Round(e).ToString() + "<br/><br/> <table style='width:90px;'><tr><td align='left' style='padding-left:20px'> " + (f < 0 ? "" : (Math.Round(f).ToString() + "%")) + " </td><td align='Right'>" + (Math.Round(g) - Math.Round(e)).ToString() + " </td></tr></table><br/> <a herf=\"#\" onClick=\"" + URL_Req + "','mywi2endow','width=1350,height=600,Left=50 scrollbars=1')\"> <u>" + Math.Round(g).ToString() + "  </u> </a></td> ";
                //str += " <td align='Right' valign='top' >" + Math.Round(g).ToString() + "</td> "; 
                //str += "  <td  align='Right' valign='top' style='text-decoration: underline;'><a herf=\"#\" onClick=\"" + URL_Req + "','mywi2endow','width=1350,height=600,Left=50 scrollbars=1')\"> " + Math.Round(g).ToString() + " </a></td>";

                //str += " <td align='Right' valign='top' >" + Math.Round(h).ToString() +  "</td> ";
                ///str += "  <td  align='Right' valign='top' style='text-decoration: underline;'><a herf=\"#\" onClick=\"" + URL_PO + "','mywi2endow','width=1350,height=600,Left=50 scrollbars=1')\"> " + Math.Round(h).ToString() + " </a></td>";

                // str += " <td align='Right' valign='top' >" + Math.Round(I).ToString() + "<br/><br/>" + (j <0 ? "" : (Math.Round(j).ToString() + "%")) + "</td> ";

                str += "  <td align='Right' valign='top'  style='text-decoration: underline;' > <a herf=\"#\" onClick=\"" + URL_PO + "','mywi2endow','width=1350,height=600,Left=50 scrollbars=1')\"> " + Math.Round(h).ToString() + " </a> <br/><br/> <a herf=\"#\" onClick=\"" + URL_MatRec + "','mywi2endow','width=1350,height=600,Left=50 scrollbars=1')\"><table style='width:90px;'><tr><td align='left' style='padding-left:20px'> " + (j < 0 ? "" : (Math.Round(j).ToString() + "%")) + "  </td><td align='Right'> " + ((Math.Round(I) - Math.Round(h)) < 0 ? 0 : Math.Round(I) - Math.Round(h)).ToString() + " </td></tr></table> <br/> " + Math.Round(I).ToString() + " </a></td>";
                str += " <td align='Right' valign='top' >" + Math.Round(a, 2).ToString() + "<br/><br/> <table style='width:90px;'><tr><td align='left' style='padding-left:20px'> " + (l < 0 ? "" : (Math.Round(l).ToString() + "%")) + " </td><td  align='Right'> " + ((Math.Round(float.Parse(dt.Rows[i]["cut_ord_qty"].ToString())) - Math.Round(a, 2)) < 0 ? 0 : (Math.Round(float.Parse(dt.Rows[i]["cut_ord_qty"].ToString())) - Math.Round(a, 2))).ToString() + " </td></tr></table> <br/>" + Math.Round(float.Parse(dt.Rows[i]["cut_ord_qty"].ToString())).ToString() + " / " + Math.Round(k).ToString() + "</td> ";
                str += "  <td align='Right' valign='top' style='text-decoration: underline;'><a herf=\"#\" onClick=\"" + URL_Final + "','mywi2endow','width=1250,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\">  " + Math.Round(d, 2).ToString() + "<br/><br/>" + dt.Rows[i]["UOM_Name"].ToString() + " </a></td>";
                str += " <td align='Right' valign='top' > " + Math.Round(((float.Parse(dt.Rows[i]["cut_ord_qty"].ToString()) > Math.Round(a, 2) ? float.Parse(dt.Rows[i]["cut_ord_qty"].ToString()) : Math.Round(a, 2)) * d)).ToString() + "<br/><br/> " + dis + "</td> ";

                //  str += " <td align='Right' valign='top' >" + Math.Round(n).ToString() + "<br/><br/>" + Math.Round(o).ToString() + " %</td> ";
                //   str += " <td align='Right' valign='top' >" + Math.Round(ExtraFabCut) + "<br/><br/><br/>  <a herf=\"#\" onClick=\"" + URL_LeftOver + "','mywi2endow','width=1350,height=600,Left=50 scrollbars=1')\"> <u> " + Math.Round(p).ToString() + " </u> </a> </td> ";


                //str += " <td align='Right' valign='top' >" + Math.Round(float.Parse(dt.Rows[i]["Iss_Sample_Qty"].ToString())).ToString() + "</td> ";
                //   str += " <td align='Right' valign='top' >" + Math.Round(p).ToString() + " </td> ";
                //    str += " <td align='Right' valign='top' >" + Math.Round(Diffentiation) + " <br/><br/>" + Rate + " <br/><br/>" +Math.Round(DiffAmount) + "</td> ";

                str += " </tr> ";

                TotReqSamAvg += Convert.ToDecimal(e);
                TotReqraised += Convert.ToDecimal(g);
                TotPoRaised += Convert.ToDecimal(h);
                TotFabRec += Convert.ToDecimal(I);
                TotcutQty += Convert.ToDecimal(k);
                //  TotFabReqCutAvg += Convert.ToDecimal(m);
                TotFabReqCutAvg += Convert.ToDecimal(FabTotWastageSample);
                TotExtraFab += Convert.ToDecimal(ExtraFabCut);
                TotActFabInstore += Convert.ToDecimal(p);
                TotSampQty = Convert.ToDecimal(dt.Rows[i]["Iss_Sample_Qty"].ToString());
                TotDifferent += Convert.ToDecimal(DiffAmount);
            }
            catch { }
        }
        SetFooter(TotReqSamAvg, TotReqraised, TotPoRaised, TotFabRec, TotcutQty, TotFabReqCutAvg, TotExtraFab, TotActFabInstore, TotSampQty, TotDifferent);
        str += " </table> ";

        LtrFab_Summary.Text = str;



    }
    #endregion

    #region Set Total In Footer
    public void SetFooter(decimal ReqSamAvg, decimal Reqraised, decimal PoRaised, decimal FabRec, decimal cutQty, decimal FabReqCutAvg, decimal ExtraFab, decimal ActFabInstore, Decimal SampQty, decimal different)
    {
        try
        {

            str += " <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
            str += " <td align='right' valign='top' style='font-weight: bold;border-bottom:solid' ></td>";
            str += " <td align='right' valign='top' style='font-weight: bold;border-bottom:solid' > </td>";
            str += " <td align='right' valign='top' style='font-weight: bold;border-bottom:solid' > </td>";
            //str += " <td align='right' valign='top' style='font-weight: bold;border-bottom:solid' > </td>";
            //str += " <td align='right' valign='top' style='font-weight: bold;border-bottom:solid' > </td>";
            // str += " <td align='right' valign='top' style='font-weight: bold;border-bottom:solid' ></td>";
            str += " <td align='right' valign='top' style='font-weight: bold;border-bottom:solid' ></td>";
            str += " <td align='right' valign='top' style='font-weight: bold;border-bottom:solid' ></td>";
            str += " <td align='right' valign='top' style='font-weight: bold;border-bottom:solid' > </td>";
            str += " <td align='right' valign='top' style='font-weight: bold;border-bottom:solid' > Total</td>";
            str += " <td align='right' valign='top' style='font-weight: bold;border-bottom:solid' > " + Math.Round(ReqSamAvg) + "<br> <br> " + Math.Round(Reqraised) + " </td>";
            //str += " <td align='right' valign='top' style='font-weight: bold;' Rowspan='2'>" + Math.Round(Reqraised, 0) + " </td>";
            str += " <td align='right' valign='top' style='font-weight: bold;border-bottom:solid' >" + Math.Round(PoRaised) + " <br> <br> " + Math.Round(FabRec) + "</td>";
            str += " <td align='right' valign='top' style='font-weight: bold;border-bottom:solid' ></td>";
            str += " <td align='right' valign='top' style='font-weight: bold;border-bottom:solid' >  </td> "; //<br> <br>" + Math.Round(cutQty) + "</td>";
            str += " <td align='right' valign='top' style='font-weight: bold;border-bottom:solid' > </td> "; // <br> <br>" + Math.Round(FabReqCutAvg) + "</td>";
            // str += " <td align='right' valign='top' style='font-weight: bold;border-bottom:solid' > " + Math.Round(ExtraFab) + " <br> <br> " + Math.Round(ActFabInstore) + " </td>";
            //str += " <td align='right' valign='top' style='font-weight: bold;border-bottom:solid' >" + Math.Round(SampQty, 0) + "</td>";
            //  str += " <td align='right' valign='top' style='font-weight: bold;border-bottom:solid' > <br> <br>" + Math.Round(ActFabInstore) + "</td>";
            //   str += " <td align='right' valign='top' style='font-weight: bold;border-bottom:solid' ><br> <br> " + Math.Round(different) + "</td>";

            str += " </tr> ";
        }
        catch { }

    }
    #endregion
}