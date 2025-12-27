using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Microsoft.ApplicationBlocks.Data;

public partial class ShippedOrders_Report_Fab_Sum_After_Cutting : System.Web.UI.Page
{
    Globle gr = new Globle();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //VirtualPath();
            string Key_Number = Request.QueryString["Key_Number"];
            string Fabric = Request.QueryString["fabric_ID"] == null ? "" : Request.QueryString["fabric_ID"].ToString();
            string Print = Request.QueryString["Print_ID"] == null ? "" : Request.QueryString["Print_ID"].ToString();
            string Color = Request.QueryString["Colour_ID"] == null ? "" : Request.QueryString["Colour_ID"].ToString();
            string Quality_ID = Request.QueryString["Quality_ID"] == null ? "" : Request.QueryString["Quality_ID"].ToString();
            string Process_ID = Request.QueryString["Process_ID"] == null ? "" : Request.QueryString["Process_ID"].ToString();

            string CompCode = "";
            BindReport(Key_Number, CompCode, Fabric, Print, Color, Quality_ID, Process_ID);
        }
    }
    public void VirtualPath()
    {
        string ppt = Request.Url.Authority;
        if (Request.QueryString["Vtpath"] == null)
        {
            Session["HidePath"] = Request.Url.AbsoluteUri.ToString();
      
                Response.Redirect("http://" + ppt + "/Web.aspx");
           
        }
    }
    #region BindReport
    public void BindReport(string KeyNumber, string Comp_Code, string fabric_ID, string Print_ID, string Colour_ID, string Quality_ID, string Process_ID)
    {
        try
        {
            DataTable dt;
            string KeyNo = KeyNumber;
            if (Request.QueryString["Link"] != "0")
            {
                string StrKey = " Select stuff((SELECT ',' + IsNull(Key_Number,'')FROM (Select Key_Number from Vw_FR_Style ";
                StrKey += "where Main_Key_Number in (Select Main_Key_Number from Vw_FR_Style where Key_number in (Select item from dbo.Split('" + KeyNumber + "',',')) and Main_Key_Number <> '') ";
                StrKey += " and Key_number not in (Select item from dbo.Split('" + KeyNumber + "',',')) Union All Select item from dbo.Split('" + KeyNumber + "',',')) P  FOR XML PATH('')),1,1,'') Key_Number ";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrKey).Tables[0];
                KeyNo = dt.Rows[0][0].ToString();
            }

            SqlParameter[] paramsToStore = new SqlParameter[7];
            paramsToStore[0] = new SqlParameter("@key_number", SqlDbType.NVarChar);
            paramsToStore[0].Size = 1000;
            paramsToStore[0].Value = KeyNo;
            paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
            paramsToStore[1].Size = 20;
            paramsToStore[1].Value = Comp_Code;
            paramsToStore[2] = new SqlParameter("@fabric_ID", SqlDbType.NVarChar);
            paramsToStore[2].Size = 20;
            paramsToStore[2].Value = fabric_ID;
            paramsToStore[3] = new SqlParameter("@Print_ID", SqlDbType.NVarChar);
            paramsToStore[3].Size = 20;
            paramsToStore[3].Value = Print_ID;
            paramsToStore[4] = new SqlParameter("@Colour_ID", SqlDbType.NVarChar);
            paramsToStore[4].Size = 20;
            paramsToStore[4].Value = Colour_ID;
            paramsToStore[5] = new SqlParameter("@Quality_ID", SqlDbType.NVarChar);
            paramsToStore[5].Size = 20;
            paramsToStore[5].Value = Quality_ID;
            paramsToStore[6] = new SqlParameter("@Process_ID", SqlDbType.NVarChar);
            paramsToStore[6].Size = 20;
            paramsToStore[6].Value = Process_ID;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "[Sp_Cutting_Details_Shipped]", paramsToStore).Tables[0];

            //GridvwFabricDetail.DataSource = dt;
            //GridvwFabricDetail.DataBind();
            string ChkKey_Number = string.Empty;
            foreach (DataRow Row in dt.Rows)
            {
                //if (Row["Cut_Rec_Qty"].ToString() == "0")
                //    continue;

                string str1 = "Select style from export_Order Where Key_Number in (Select item from dbo.split('" + Row["Key_number"].ToString() + "',','))";
                string StyleID = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str1).ToString();

                string URL_Req = String.Empty;
                string URL_PO = String.Empty;
                string URL_MatRec = String.Empty;
                string URL_LeftOver = String.Empty;
                string url = String.Empty;
                string URL_Prod = String.Empty;
                string URL_Final = String.Empty;
                string URL_Ledger = String.Empty;
                string dis = String.Empty;
                string NewURL = String.Empty;
                string ext = String.Empty;

                if (Request.QueryString["Link"] != "0")
                {
                    URL_Req = "javascript:window.open('../../../TandAapproval/Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + Row["Key_Number"].ToString() + "&MatId=" + Row["Fabric"].ToString() + "&Colorid=" + Row["Colour"].ToString() + "&Print=" + Row["Print"].ToString() + "&Size=" + 0 + "&Type=F&AccType=" + 0 + "&Quality=" + Row["Quality"].ToString() + "&Process=" + Row["Fab_Acc_Process"].ToString() + "&Import=&Units=" + Row["UOM_Name"].ToString() + "";
                    URL_PO = "javascript:window.open('../../../TandAapproval/POStatusPopUp.aspx?KeyNumber=" + Row["Key_Number"].ToString() + "&MatId=" + Row["Fabric"].ToString() + "&Colorid=" + Row["Colour"].ToString() + "&Print=" + Row["Print"].ToString() + "&Quality=" + Row["Quality"].ToString() + "&Type=F&Size= 0&AccType=0&Process=" + Row["Fab_Acc_Process"].ToString() + "&Import=";
                    URL_MatRec = "javascript:window.open('../../../TandAapproval/ProcessFabricLaser.aspx?Style=" + StyleID + "&Key_Number=" + Row["Key_Number"].ToString() + "&Fab_ID=" + Row["Fabric"].ToString() + "&PrintID=" + Row["Print"].ToString() + "&ColorID=" + Row["Colour"].ToString() + "&QualityID=" + Row["Quality"].ToString() + "&MType=F&Size= 0&AccType=0&Filter=GRN&Process=" + Row["Fab_Acc_Process"].ToString() + "&Import=&Units=" + Row["PUnit"].ToString() + "";
                    URL_LeftOver = "javascript:window.open('../../../TandAapproval/ProcessFabricLaser.aspx?Style=" + StyleID + "&Key_Number=" + Row["Key_Number"].ToString() + "&Fab_ID=" + Row["Fabric"].ToString() + "&PrintID=" + Row["Print"].ToString() + "&ColorID=" + Row["Colour"].ToString() + "&QualityID=" + Row["Quality"].ToString() + "&MType=F&Size= 0&AccType=0&Filter=&Process=" + Row["Fab_Acc_Process"].ToString() + "&Import=&Units=" + Row["PUnit"].ToString() + "";


                    url = "javascript:window.open('../../../Production/Report/MatCompleteDet/MatCompleteDetail.aspx?Style=&Key_Number=&Fab_ID=" + Row["Fabric"].ToString() + "&PrintID=" + Row["Print"].ToString() + "&ColorID=" + Row["Colour"].ToString() + "&QualityID=" + Row["Quality"].ToString() + "&MType=F&Size=0&AccType=0&Filter=&Process=" + Row["Fab_Acc_Process"].ToString() + "&Import=&Units=" + Row["PUnit"].ToString() + "";

                    URL_Prod = "javascript:window.open('../../../ExportOrder/Report/FabricProdAvgDetail/Default_Popup.aspx?AvGType=P&StyleFabID=" + Row["Style_Fab_Id"].ToString() + "&fabric=" + Row["Fabric"].ToString() + "&print=" + Row["Print"].ToString() + "&color=" + Row["Colour"].ToString() + "&quality=" + Row["Quality"].ToString() + "&process=" + Row["Fab_Acc_Process"].ToString() + "";
                    URL_Final = "javascript:window.open('../../../ExportOrder/Report/FabricFinalAvgDetail/Default_Popup.aspx?AvGType=F&StyleFabID=" + Row["Style_Fab_Id"].ToString() + "&fabric=" + Row["Fabric"].ToString() + "&print=" + Row["Print"].ToString() + "&color=" + Row["Colour"].ToString() + "&quality=" + Row["Quality"].ToString() + "&process=" + Row["Fab_Acc_Process"].ToString() + "";

                    URL_Ledger = "javascript:window.open('../../../TandAapproval/ProcessFabricLaser.aspx?Style=" + StyleID + "&Key_Number=" + Row["Key_Number"].ToString() + "&Fab_ID=" + Row["Fabric"].ToString() + "&PrintID=" + Row["Print"].ToString() + "&ColorID=" + Row["Colour"].ToString() + "&QualityID=" + Row["Quality"].ToString() + "&MType=F&Size= 0&AccType=0&Filter=&Process=" + Row["Fab_Acc_Process"].ToString() + "&Import=&Units=" + Row["PUnit"].ToString() + "";


                    dis = Math.Round(float.Parse(Row["Required_Extra"].ToString()), 0) >= 0 ? ("  <span style='color:green'> Excess by " + Row["Required_Extra"].ToString() + " (" + Row["Required_Extra_per"].ToString() + "%) <br/> </span> ") : (" <span style='color:Red'>  Short by  " + Row["Required_Extra"].ToString() + " (" + Row["Required_Extra_per"].ToString() + "%) <br/> </span>"); //" + Row["fabric_Status"].ToString() + "

                    NewURL = Request.Url.AbsoluteUri.ToString();
                    ext = "javascript:window.open('" + NewURL.Substring(0, NewURL.LastIndexOf("?") + 1) + "Key_Number=" + Row["Key_Number"].ToString();
                }

                TableRow Tr = new TableRow();

                //TableCell TCrow_sno = new TableCell();
                //CheckBox ChkSelect = new CheckBox();
                //ChkSelect.ID = "ChkSelect";
                //ChkSelect.Text = Row["row_sno"].ToString();                 
                //TCrow_sno.Controls.Add(ChkSelect);



                if (ChkKey_Number != Row["Key_Number"].ToString())
                {
                    DataView Dv = dt.DefaultView;
                    Dv.RowFilter = " Key_Number = '" + Row["Key_Number"].ToString() + "' ";

                    TableCell TCrow_sno = new TableCell();
                    TCrow_sno.RowSpan = Dv.Count;
                    TCrow_sno.Text = Row["row_sno"].ToString();
                    Tr.Cells.Add(TCrow_sno);
                    //if (ChkKey_Number != Row["Key_Number"].ToString())
                    //    TCrow_sno.CssClass = "CellStyleLeftSideTop";
                    //else
                    TCrow_sno.CssClass = "CellStyleLeftSide";
                    Tr.Cells.Add(TCrow_sno);

                    TableCell TCMerchant = new TableCell();
                    TCMerchant.RowSpan = Dv.Count;
                    TCMerchant.Text = Row["SampleMerchant"].ToString() + " <br/> <br/><br/> <br/> " + Row["ProdMerchant"].ToString();
                    //if (ChkKey_Number != Row["Key_Number"].ToString())
                    //    TCMerchant.CssClass = "CellStyleLeftTop";
                    //else
                    TCMerchant.CssClass = "CellStyleLeft";
                    Tr.Cells.Add(TCMerchant);

                    TableCell TCBuyer = new TableCell();
                    TCBuyer.RowSpan = Dv.Count;
                    TCBuyer.Text = Row["Buyer_Name"].ToString() + " <br/><br/> <br/><br/> " + Row["DESCRIPTION"].ToString() + "    "; //+" <br/><br/> " + Row["Key_Number"].ToString();
                    //if (ChkKey_Number != Row["Key_Number"].ToString())
                    //    TCBuyer.CssClass = "CellStyleLeftTop";
                    //else
                    TCBuyer.CssClass = "CellStyleLeft";
                    Tr.Cells.Add(TCBuyer);


                    TableCell TCStyleNo = new TableCell();
                    string Linknew = " <u><a herf=\"#\" onClick=\"" + ext + "','mywi2endow','width=1350,height=600,Left=50, scrollbars=yes,resizable=yes')\"> " + Row["StyleNO"].ToString() + " </a> </u>  </a>  " + " <br/> <br/>" + Row["Key_Number"].ToString() + " <br/> <br/> " + Row["Prodpremises"].ToString();
                    TCStyleNo.Text = Linknew;
                    TCStyleNo.RowSpan = Dv.Count;
                    //if (ChkKey_Number != Row["Key_Number"].ToString())
                    //    TCStyleNo.CssClass = " CellStyleLeftTop ";
                    //else
                    TCStyleNo.CssClass = "CellStyleLeft";
                    Tr.Cells.Add(TCStyleNo);


                    ChkKey_Number = Row["Key_Number"].ToString();
                }



                TableCell TCFabricDetails = new TableCell();
                TCFabricDetails.Text = " <u><a herf=\"#\" onClick=\"" + url + "','mywi2endow','width=1350,height=600,Left=50, scrollbars=yes,resizable=yes')\"> " + Row["Item"].ToString() + " </a> </u> <br/><br/> " + Row["Fab_Acc_Process"].ToString() + " <br/><br/>Cutable width : " + Row["FA_Width"].ToString() + " <br/><br/> " + Row["Fabric_Type"].ToString();
                if (ChkKey_Number != Row["Key_Number"].ToString())
                    TCFabricDetails.CssClass = "CellStyleLeftTop";
                else
                    TCFabricDetails.CssClass = "CellStyleLeft";
                TCFabricDetails.Width = 100;
                Tr.Cells.Add(TCFabricDetails);

                TableCell TCSampleAvg = new TableCell();
                TCSampleAvg.Text = Row["OrderQty"].ToString() + "<br/><br/> " + Row["Cutting_Avg"].ToString() + " " + Row["UOM_Name"].ToString() + " <br/><br/> <u> <a herf=\"#\" onClick=\"" + URL_Prod + "','mywinProd','width=550,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\"> " + Row["Cutt_Avg_PP"].ToString() + " " + Row["UOM_Name"].ToString() + " </a> </u> ";
                if (ChkKey_Number != Row["Key_Number"].ToString())
                    TCSampleAvg.CssClass = "CellStyleRightTop";
                else
                    TCSampleAvg.CssClass = "CellStyleRight";
                Tr.Cells.Add(TCSampleAvg);

                TableCell TCRequiredAsPerSampleAvg = new TableCell();
                TCRequiredAsPerSampleAvg.Text = Row["Require_As_Per_Sample_Avg"].ToString() + " <br/><br/> <table style='width:90px;  font-size:11px; '><tr><td align='left' style='padding-left:20px'> " + (Row["Extra_Raised_Per"].ToString() + "%") + " </td><td align='Right'>" + Row["Extra_Raised"].ToString() + " </td></tr></table><br/>  <a herf=\"#\" onClick=\"" + URL_Req + "','mywi2endow','width=1350,height=600,Left=50, scrollbars=yes,resizable=yes')\"> <u> " + Row["Requisition_Qty"].ToString() + " </u> </a>  <br/> " + Row["CPLRequired"].ToString();
                if (ChkKey_Number != Row["Key_Number"].ToString())
                    TCRequiredAsPerSampleAvg.CssClass = "CellStyleRightTop";
                else
                    TCRequiredAsPerSampleAvg.CssClass = "CellStyleRight";
                Tr.Cells.Add(TCRequiredAsPerSampleAvg);

                TableCell TCPORaised = new TableCell();
                TCPORaised.Text = "<u><a herf=\"#\" onClick=\"" + URL_PO + "','mywi2endow','width=1350,height=600,Left=50 scrollbars=1')\"> " + Row["Po_Qty"].ToString() + " </a> </u> <br/><br/><table style='width:90px;  font-size:11px; '><tr><td align='left' style='padding-left:20px'> " + (Row["Extra_Received_Per"].ToString() + "%") + "  </td><td align='Right'> " + Row["Extra_Received"].ToString() + " </td></tr></table> <br/> <u>  <a herf=\"#\" onClick=\"" + URL_MatRec + "','mywi2endow','width=1350,height=600,Left=50 ,scrollbars=yes,resizable=yes')\"> " + Row["Grn_Qty"].ToString() + "</a> </u> ";
                if (ChkKey_Number != Row["Key_Number"].ToString())
                    TCPORaised.CssClass = "CellStyleRightTop";
                else
                    TCPORaised.CssClass = "CellStyleRight";
                Tr.Cells.Add(TCPORaised);

                TableCell TCBoQty = new TableCell();
                TCBoQty.Text = Row["OrderQty"].ToString() + "<br/><br/> <table style='width:90px;'><tr><td align='left' style='padding-left:20px'> " + (Row["Extra_Cut_Per"].ToString() + "%") + "  </td><td align='Right'> " + Row["Extra_Cut"].ToString() + " </td></tr></table> <br/> " + Row["Cut_Ord_Qty"].ToString() + " / " + Row["Cut_Rec_Qty"].ToString() + "  ";
                if (ChkKey_Number != Row["Key_Number"].ToString())
                    TCBoQty.CssClass = "CellStyleRightTop";
                else
                    TCBoQty.CssClass = "CellStyleRight";
                Tr.Cells.Add(TCBoQty);

                if (Row["Final_Avg"].ToString() == "0")
                {
                    TableCell TCAvgMeanAvgAfterCutting = new TableCell();
                    TCAvgMeanAvgAfterCutting.ColumnSpan = 3;
                    Tr.Cells.Add(TCAvgMeanAvgAfterCutting);
                }
                else
                {
                    TableCell TCAvgMeanAvgAfterCutting = new TableCell();
                    string str = string.Empty;
                    str = "  <table style='width:100%;  font-size:11px;'><tr><td align='left' style='padding-left:10px;' colspan=3> <b> " + (Row["ShippedStatus"].ToString() == "1" ? ("Cut Qty  -  " + Row["Cut_Rec_Qty"].ToString()) : ((int.Parse(Row["OrderQty"].ToString()) > int.Parse(Row["Cut_Ord_Qty"].ToString())) ? ("BO Qty  -  " + Row["OrderQty"].ToString()) : ("Cut Docket  -  " + Row["Cut_Ord_Qty"].ToString()))) + "</b> </td></tr> ";
                    str += "    <tr><td align='left' style='padding-left:10px;'> <u> <a herf=\"#\" onClick=\"" + URL_Final + "','mywi2endow','width=1250,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\"> Cut Avg . </a></u> </td><td align='right' > <u> <a herf=\"#\" onClick=\"" + URL_Final + "','mywi2endow','width=1250,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\">  " + Row["Final_Avg"].ToString() + " </a> </u>  </td><td align='Right' style='padding-left:20px;' > " + Row["Required_As_Per_Final_avg"].ToString() + "<br/> </td></tr> ";
                    str += "    <tr><td align='left' style='padding-left:10px;'>Layer/fabric wastage </td><td align='Right' > " + (Row["Cut_Wastage"].ToString() + "%") + "  </td><td align='Right' style='padding-left:20px;' > " + Row["Cut_Wastage_Qty"].ToString() + "<br/> </td></tr>  ";
                    str += "    <tr><td align='left' style='padding-left:10px;'> CPL / Shrinkage </td><td align='Right'> " + (Row["CPL_Wastage"].ToString() + "%") + "  </td><td align='Right' style='padding-left:20px;' > " + Row["CPL_Wastage_Qty"].ToString().Trim() + "<br/> </td></tr>  ";
                    str += "    <tr><td align='left' style='padding-left:10px;'> Final Avg. </td><td align='Right'> " + (Row["Final_Avg_Total"].ToString()) + "  </td><td align='Right' style='padding-left:20px;' > " + Row["tot_Required_As_Per_Final_avg"].ToString() + " </td></tr> ";
                    str += "    <tr><td align='left' style='padding-left:10px;' ColSpan=2> Issued to Sampling </td> <td align='Right' style='padding-left:20px;' > <u> <a herf=\"#\" onClick=\"" + URL_LeftOver + "','mywi2endow','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\">   " + Row["iss_Sample_Qty"].ToString() + "   </a> </u> </td></tr>  ";
                    //str += "    <tr><td align='left' style='padding-left:10px;'> Issued to Other </td><td align='Right'>  </td><td align='Right' style='padding-left:20px;' > <u>  <a herf=\"#\" onClick=\"" + URL_LeftOver + "','mywi2endow','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\">   " + Row["iss_Other_Qty"].ToString() + "  </a> </u> </td></tr>  ";
                    str += "    <tr><td align='left' style='padding-left:10px;' > Total Req </td><td align='Right'>   </td><td align='Right' style='padding-left:20px;' > " + Row["tot_Required_with_sample_Qty"].ToString() + " </td></tr> ";
                    str += "    <tr><td align='left' style='padding-left:10px;' ColSpan=3>" + dis + "</td></tr></table>  ";

                    TCAvgMeanAvgAfterCutting.Text = str;
                    if (ChkKey_Number != Row["Key_Number"].ToString())
                        TCAvgMeanAvgAfterCutting.CssClass = "CellStyleRightTop";
                    else
                        TCAvgMeanAvgAfterCutting.CssClass = "CellStyleRight";
                    Tr.Cells.Add(TCAvgMeanAvgAfterCutting);

                    TableCell TCFabricRequiredAsPerCutAvg = new TableCell();

                    str = "  <table style='width:170px;Height:100%; font-size:11px; '><tr><td align='left' style='padding-left:10px;' > Issued Against docket </td> <td>  " + Row["CutissueQty"].ToString() + " </td> </tr> ";
                    str += "     <tr><td align='left' style='padding-left:10px;'> Issued With Out docket   </td> <td>  " + Row["CutWoQty"].ToString() + " </td> </tr> ";
                    str += "    <tr><td align='left' style='padding-left:10px;'> Issued to Other's </td><td> <u>  <a herf=\"#\" onClick=\"" + URL_LeftOver + "','mywi2endow','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\">   " + Row["iss_Other_Qty"].ToString() + "  </a> </u> </td></tr>  ";
                    str += "    <tr><td align='left' style='padding-left:10px;'> Transfer Re-usable </td><td> <u>  " + Row["Iss_Reusable_Qty"].ToString() + "   </u> </td></tr>  ";
                    str += "    <tr><td align='left' style='padding-left:10px;'> Balance in Ledger   </td> <td> <u><a herf=\"#\" onClick=\"" + URL_LeftOver + "','mywi2endow','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\">  " + Row["Left_Over"].ToString() + "  </a></u>  </td></tr> </table>  ";


                    TCFabricRequiredAsPerCutAvg.Text = str;
                    if (ChkKey_Number != Row["Key_Number"].ToString())
                        TCFabricRequiredAsPerCutAvg.CssClass = "CellStyleRightTop";
                    else
                        TCFabricRequiredAsPerCutAvg.CssClass = "CellStyleRight";
                    Tr.Cells.Add(TCFabricRequiredAsPerCutAvg);

                    string CostLink = "";
                    string StyleLink = "";
                    string Link = "";
                    if (Request.QueryString["PrintType"] == null)
                    {
                        if (Request.QueryString["Link"] != "0")
                        {
                            Link = "<a href='http://192.168.41.4:89/ShippedOrders/Report/Fab_Sum_After_Shipped/Final_fabric/Default.aspx?Key_number=" + Row["Key_Number"].ToString() + "' target='popup' onclick='window.open('http://192.168.41.4:89/ShippedOrders/Report/Fab_Sum_After_Shipped/Final_fabric/Default.aspx?Key_number=" + Row["Key_Number"].ToString() + "&Dirt=1','name','width=600,height=400')'><img src='../../../images/excel_icon.jpg' style='height: 17px; width: 23px' /></a>";
                            if (Session["LoginName"] != null)
                            {
                                CostLink = "<a href='http://192.168.41.4:89/TandAapproval/StyleCostPrint.aspx?HeadData=1&Key=" + Row["Key_Number"].ToString() + "&KeyVisibility=1' target='popup' onclick='window.open('http://192.168.41.4:89/TandAapproval/StyleCostPrint.aspx?HeadData=1&Key=" + Row["Key_Number"].ToString() + "&KeyVisibility=1','name','width=600,height=400')'><img src='../../../images/Cost.jpg' style='height: 17px; width: 23px' /></a>";
                                StyleLink = "<a href='http://192.168.41.4:89/ShippedOrders/Report/KeyNo_Detail/Default.aspx?Key_number=" + Row["Key_Number"].ToString() + "' target='popup' onclick='window.open('http://192.168.41.4:89/ShippedOrders/Report/KeyNo_Detail/Default.aspx?Key_number=" + Row["Key_Number"].ToString() + "','name','width=600,height=400')'><img src='../../../images/Copy.jpg' style='height: 17px; width: 23px' /></a>";
                            }
                        }
                    }

                    TableCell TCShippedQty = new TableCell();
                    str = "  <table style='width:100%;'><tr><td align='Right'  colspan=2 style='padding-Right:10px;'> " + Row["Ship_Qty"].ToString() + " <br/>(" + Row["FinalShippDate"].ToString() + ") </td></tr><tr><td>&nbsp;</td></tr> ";
                    str += "      <tr> <td> </td> </tr> <tr><td> " + Link + StyleLink + CostLink + "</td></tr> <tr><td align='Right' colspan=2 style='padding-Right:10px;'> " + Row["Shipped_Status_Remark"].ToString() + "  </td></tr> ";
                    str += "    <tr><td align='Right' style='padding-Right:10px;'> " + Row["Ship_bal_Per"].ToString() + "% </td><td align='Right' style='padding-Right:10px;'> " + Row["Ship_bal_Qty"].ToString() + " </td></tr></table>  ";
                    TCShippedQty.Text = str;
                    if (ChkKey_Number != Row["Key_Number"].ToString())
                        TCShippedQty.CssClass = "CellStyleRightSideTop";
                    else
                        TCShippedQty.CssClass = "CellStyleRightSide";
                    Tr.Cells.Add(TCShippedQty);

                }


                Tblfabric.Rows.Add(Tr);
                ChkKey_Number = Row["Key_Number"].ToString();
            }

            SetFooter(Convert.ToDecimal(dt.Compute("sum(Require_As_Per_Sample_Avg)", "")), Convert.ToDecimal(dt.Compute("sum(Requisition_Qty)", "")), Convert.ToDecimal(dt.Compute("sum(Po_Qty)", "")), Convert.ToDecimal(dt.Compute("sum(Grn_Qty)", "")), Convert.ToDecimal(dt.Compute("sum(Final_Avg)", "")), Convert.ToDecimal(dt.Compute("sum(Required_As_Per_Final_avg)", "")), Convert.ToDecimal(dt.Compute("sum(OrderQty)", "")), Convert.ToDecimal(dt.Compute("sum(tot_Required_with_sample_Qty)", "")));

        }
        catch { }
    }
    #endregion
    #region Set Total In Footer
    public void SetFooter(decimal ReqSamAvg, decimal Reqraised, decimal PoRaised, decimal FabRec, decimal cutQty, decimal FabReqCutAvg, decimal BOQty, decimal TotalFabric)
    {
        try
        {
            TableRow Tr = new TableRow();


            TableCell TCRow_No = new TableCell();
            TCRow_No.Text = "&nbsp;&nbsp;";
            TCRow_No.CssClass = "CellStyleFooterLeft";

            Tr.Cells.Add(TCRow_No);


            TableCell TCMerchant = new TableCell();
            TCMerchant.Text = "&nbsp;&nbsp;";
            TCMerchant.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCMerchant);

            TableCell TCBuyer = new TableCell();
            TCBuyer.Text = "&nbsp;&nbsp;";
            TCBuyer.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCBuyer);

            TableCell TCStyleNo = new TableCell();
            TCStyleNo.Text = "&nbsp;&nbsp;";
            TCStyleNo.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCStyleNo);

            //TableCell TCKeyNumber = new TableCell();
            //TCKeyNumber.Text = "";
            //TCKeyNumber.CssClass = "CellStyleFooter";
            //Tr.Cells.Add(TCKeyNumber);

            TableCell TCFabricDetails = new TableCell();
            TCFabricDetails.Text = "&nbsp;&nbsp;";
            TCFabricDetails.CssClass = "CellStyleFooter";
            TCFabricDetails.Width = 100;
            Tr.Cells.Add(TCFabricDetails);

            TableCell TCSampleAvg = new TableCell();
            TCSampleAvg.Text = "Total";
            TCSampleAvg.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCSampleAvg);

            TableCell TCRequiredAsPerSampleAvg = new TableCell();
            TCRequiredAsPerSampleAvg.Text = Math.Round(ReqSamAvg) + "<br> <br> " + Math.Round(Reqraised);
            TCRequiredAsPerSampleAvg.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCRequiredAsPerSampleAvg);

            TableCell TCPORaised = new TableCell();
            TCPORaised.Text = Math.Round(PoRaised) + " <br> <br> " + Math.Round(FabRec);
            TCPORaised.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCPORaised);

            TableCell TCBoQty = new TableCell();
            TCBoQty.Text = Math.Round(BOQty) + "<br> <br> ";
            TCBoQty.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCBoQty);

            //TableCell TCProductionAvg = new TableCell();
            //TCProductionAvg.Text = "";
            //TCProductionAvg.CssClass = "CellStyleFooter";
            //Tr.Cells.Add(TCProductionAvg);

            TableCell TCAvgMeanAvgAfterCutting = new TableCell();
            TCAvgMeanAvgAfterCutting.Text = " <br> <br>" + Math.Round(TotalFabric);
            TCAvgMeanAvgAfterCutting.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCAvgMeanAvgAfterCutting);

            TableCell TCFabricRequiredAsPerCutAvg = new TableCell();
            TCFabricRequiredAsPerCutAvg.Text = "&nbsp;&nbsp;";//  " <br> <br>" + Math.Round(FabReqCutAvg);
            TCFabricRequiredAsPerCutAvg.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCFabricRequiredAsPerCutAvg);

            TableCell TCShippedQty = new TableCell();
            TCShippedQty.Text = "&nbsp;&nbsp;";//  " <br> <br>" + Math.Round(FabReqCutAvg);
            TCShippedQty.CssClass = "CellStyleFooterRight";
            Tr.Cells.Add(TCShippedQty);

            Tblfabric.Rows.Add(Tr);

        }
        catch { }

    }
    #endregion
}