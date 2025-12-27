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
using System.Web.Services;
using System.Net;
using GIMS.Models;

public partial class ShippedOrders_Report_Fab_Sum_Before_Cut_FabricComplete : System.Web.UI.Page
{
    public static string Fabric = string.Empty;
    public static string Print = string.Empty;
    public static string Color = string.Empty;
    public static string Quality_ID = string.Empty;
    public static string Process_ID = string.Empty;
    public static string CompCode = string.Empty;
    public static string Key_Number = string.Empty;
    public static string CutRatio = string.Empty;
    public static double GrndAvg = 0;
    public static string edit = string.Empty;
    public static string StyleID = string.Empty;
    Globle gr = new Globle();
    public void VirtualPath()
    {
        string ppt = Request.Url.Authority;
        if (Request.QueryString["Vtpath"] == null)
        {
            Session["HidePath"] = Request.Url.AbsoluteUri.ToString();
            Response.Redirect("http://" + ppt + "/Web.aspx");
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        //  VirtualPath();
        if (!IsPostBack)
        {
            Key_Number = Request.QueryString["Key_Number"];
            Fabric = Request.QueryString["fabric_ID"] == null ? "" : Request.QueryString["fabric_ID"].ToString();
            Print = Request.QueryString["Print_ID"] == null ? "" : Request.QueryString["Print_ID"].ToString();
            Color = Request.QueryString["Colour_ID"] == null ? "" : Request.QueryString["Colour_ID"].ToString();
            Quality_ID = Request.QueryString["Quality_ID"] == null ? "" : Request.QueryString["Quality_ID"].ToString();
            Process_ID = Request.QueryString["Process_ID"] == null ? "" : Request.QueryString["Process_ID"].ToString();
            CutRatio = Request.QueryString["CutRatio"] == null ? "" : Request.QueryString["CutRatio"].ToString();
            edit = Request.QueryString["edit"] == null ? "0" : Request.QueryString["edit"].ToString();
            StyleID = Request.QueryString["StyleID"] == null ? "" : Request.QueryString["StyleID"].ToString();
            string CompCode = "";
            BindReport(Key_Number, CompCode, Fabric, Print, Color, Quality_ID, Process_ID, CutRatio, edit, StyleID);
        }
    }

    #region BindReport
    public void BindReport(string KeyNumber, string Comp_Code, string fabric_ID, string Print_ID, string Colour_ID, string Quality_ID, string Process_ID
        , string CutRatio, string edit, string StyleID)
    {

        //string StrKey = " Select stuff((SELECT ',' + IsNull(Key_Number,'')FROM (Select Key_Number from Vw_FR_Style ";
        //StrKey += "where Main_Key_Number in (Select Main_Key_Number from Vw_FR_Style where Key_number in (Select item from dbo.Split('" + KeyNumber + "',',')) and Main_Key_Number <> '') ";
        //StrKey += " and Key_number not in (Select item from dbo.Split('" + KeyNumber + "',',')) Union All Select item from dbo.Split('" + KeyNumber + "',',')) P  FOR XML PATH('')),1,1,'') Key_Number ";
        //KeyNumber = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrKey).Tables[0].Rows[0][0].ToString();


        SqlParameter[] paramsToStore = new SqlParameter[9];
        paramsToStore[0] = new SqlParameter("@key_number", SqlDbType.NVarChar);
        paramsToStore[0].Size = 1000;
        paramsToStore[0].Value = KeyNumber;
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
        paramsToStore[7] = new SqlParameter("@CutRatio", SqlDbType.NVarChar);
        paramsToStore[7].Size = 20;
        paramsToStore[7].Value = CutRatio;
        paramsToStore[8] = new SqlParameter("@StyleID", SqlDbType.NVarChar);
        paramsToStore[8].Size = 20;
        paramsToStore[8].Value = StyleID;
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_Cutting_Details_PP", paramsToStore).Tables[0];

        //GridvwFabricDetail.DataSource = dt;
        //GridvwFabricDetail.DataBind();
        int Count = 0;

        string ChkKey_Number = string.Empty;
        foreach (DataRow Row in dt.Rows)
        {
            //if (Row["Cut_Rec_Qty"].ToString() == "0")
            //   continue;

            Count++;
            if (StyleID != "")
            {
                string str1 = "Select style from export_Order Where Key_Number in (Select item from dbo.split('" + Row["Key_number"].ToString() + "',','))";
                StyleID = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str1).ToString();
            }

            string URL_Req = "javascript:window.open('../../../TandAapproval/Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + Row["Key_Number"].ToString() + "&MatId=" + Row["Fabric"].ToString() + "&Colorid=" + Row["Colour"].ToString() + "&Print=" + Row["Print"].ToString() + "&Size=" + 0 + "&Type=F&AccType=" + 0 + "&Quality=" + Row["Quality"].ToString() + "&Process=" + Row["Fab_Acc_Process"].ToString() + "&Import=&Units=" + Row["UOM_Name"].ToString() + "";
            string URL_PO = "javascript:window.open('../../../TandAapproval/POStatusPopUp.aspx?KeyNumber=" + Row["Key_Number"].ToString() + "&MatId=" + Row["Fabric"].ToString() + "&Colorid=" + Row["Colour"].ToString() + "&Print=" + Row["Print"].ToString() + "&Quality=" + Row["Quality"].ToString() + "&Type=F&Size= 0&AccType=0&Process=" + Row["Fab_Acc_Process"].ToString() + "&Import=";
            string URL_MatRec = "javascript:window.open('../../../TandAapproval/ProcessFabricLaser.aspx?Style=" + StyleID + "&Key_Number=" + Row["Key_Number"].ToString() + "&Fab_ID=" + Row["Fabric"].ToString() + "&PrintID=" + Row["Print"].ToString() + "&ColorID=" + Row["Colour"].ToString() + "&QualityID=" + Row["Quality"].ToString() + "&MType=F&Size= 0&AccType=0&Filter=GRN&Process=" + Row["Fab_Acc_Process"].ToString() + "&Import=&Units=" + Row["PUnits"].ToString() + "";
            string URL_LeftOver = "javascript:window.open('../../../TandAapproval/ProcessFabricLaser.aspx?Style=" + StyleID + "&Key_Number=" + Row["Key_Number"].ToString() + "&Fab_ID=" + Row["Fabric"].ToString() + "&PrintID=" + Row["Print"].ToString() + "&ColorID=" + Row["Colour"].ToString() + "&QualityID=" + Row["Quality"].ToString() + "&MType=F&Size= 0&AccType=0&Filter=&Process=" + Row["Fab_Acc_Process"].ToString() + "&Import=&Units=" + Row["PUnits"].ToString() + "";

            string url = "javascript:window.open('../../../Production/Report/MatCompleteDet/MatCompleteDetail.aspx?Style=&Key_Number=&Fab_ID=" + Row["Fabric"].ToString() + "&PrintID=" + Row["Print"].ToString() + "&ColorID=" + Row["Colour"].ToString() + "&QualityID=" + Row["Quality"].ToString() + "&MType=F&Size=0&AccType=0&Filter=&Process=" + Row["Fab_Acc_Process"].ToString() + "&Import=&Units=" + Row["PUnits"].ToString() + "";

            string URL_Prod = "javascript:window.open('../../../ExportOrder/Report/FabricProdAvgDetail/Default_Popup.aspx?AvGType=P&StyleFabID=" + Row["Style_Fab_Id"].ToString() + "&fabric=" + Row["Fabric"].ToString() + "&print=" + Row["Print"].ToString() + "&color=" + Row["Colour"].ToString() + "&quality=" + Row["Quality"].ToString() + "&process=" + Row["Fab_Acc_Process"].ToString() + "&StyleId=" + Row["StyleID"].ToString() + "";
            string URL_Final = "javascript:window.open('../../../ExportOrder/Report/FabricFinalAvgDetail/Default_Popup.aspx?AvGType=F&StyleFabID=" + Row["Style_Fab_Id"].ToString() + "&fabric=" + Row["Fabric"].ToString() + "&print=" + Row["Print"].ToString() + "&color=" + Row["Colour"].ToString() + "&quality=" + Row["Quality"].ToString() + "&process=" + Row["Fab_Acc_Process"].ToString() + "&StyleId=" + Row["StyleID"].ToString() + "";

            string URL_Ledger = "javascript:window.open('../../../TandAapproval/ProcessFabricLaser.aspx?Style=" + StyleID + "&Key_Number=" + Row["Key_Number"].ToString() + "&Fab_ID=" + Row["Fabric"].ToString() + "&PrintID=" + Row["Print"].ToString() + "&ColorID=" + Row["Colour"].ToString() + "&QualityID=" + Row["Quality"].ToString() + "&MType=F&Size= 0&AccType=0&Filter=&Process=" + Row["Fab_Acc_Process"].ToString() + "&Import=&Units=" + Row["PUnits"].ToString() + "";

            // string dis = Math.Round(float.Parse(Row["Required_Extra"].ToString()), 0) >= 0 ? ("  <span style='color:green'> Excess by " + Row["Required_Extra"].ToString() + " (" + Row["Required_Extra_per"].ToString() + "%) <br/> </span> ") : (" <span style='color:Red'>  Short by  " + Row["Required_Extra"].ToString() + " (" + Row["Required_Extra_per"].ToString() + "%) <br/> </span>"); //" + Row["fabric_Status"].ToString() + "

            string dis = "";
            if (float.Parse(Row["Grn_Qty"].ToString()) != 0)
                dis = Math.Round(float.Parse(Row["Required_Extra_GRN"].ToString()), 0) >= 0 ? ("  <span style='color:green'> To be  Excess by " + Row["Required_Extra_GRN"].ToString() + " (" + Row["Required_Extra_per_GRN"].ToString() + "%) On GRN </span> <br/> ") : (" <span style='color:Red'>To be Short by " + Row["Required_Extra_GRN"].ToString() + " (" + Row["Required_Extra_per_GRN"].ToString() + "%) on GRN </span><br/>");

            if (float.Parse(Row["Po_Qty"].ToString()) > float.Parse(Row["Grn_Qty"].ToString()))
                dis += Math.Round(float.Parse(Row["Required_Extra_PO"].ToString()), 0) >= 0 ? ("  <span style='color:green'> To be  Excess by " + Row["Required_Extra_PO"].ToString() + " (" + Row["Required_Extra_per_PO"].ToString() + "%) on Po </span>  <br/>") : (" <span style='color:Red'>To be Short by " + Row["Required_Extra_PO"].ToString() + " (" + Row["Required_Extra_per_PO"].ToString() + "%) on PO </span> <br/>");

            TableRow Tr = new TableRow();
            TableCell TCrow_sno = new TableCell();
            General obj = new General();
            if (obj.GetAdmin() == 1)
                TCrow_sno.Text = Count.ToString() + @"<br/><img src='/ImageGenerator/getBOMimg2.aspx?Key_number=" + Row["Key_Number"].ToString() + "&Style=" + Row["StyleID"].ToString() + "&Default=1' style='width: 130px;' alt='styleImg' />";
            else
                TCrow_sno.Text = Count.ToString();


            //  TableCell TCStyleNo = new TableCell();
            string NewURL = Request.Url.AbsoluteUri.ToString();
            string ext = NewURL.Substring(0, NewURL.LastIndexOf("?") + 1) + "Key_Number=" + Row["Key_Number"].ToString() + "";

            NewURL = "javascript:window.open('" + ext + "";

            // TCStyleNo.Text = "<a herf=\"#\" onClick=\"" + NewURL + "','mywi2endow','width=1350,height=600,Left=50  , scrollbars=yes,resizable=yes')\"> <u> " + Row["StyleNO"].ToString() + " </u> </a>  <br/> " + " <br/><br/><br/>  " + Row["Key_Number"].ToString() + " <br/><br/> <br/> " + Row["ProdPremises"].ToString() + "";

            //if (ChkKey_Number != Row["Key_Number"].ToString())
            //    TCrow_sno.CssClass = "CellStyleLeftSideTop";
            //else
            TCrow_sno.CssClass = "CellStyleCenterSideTop";


            Tr.Cells.Add(TCrow_sno);

            TableCell TCBuyer = new TableCell();
            TCBuyer.Text = Row["Buyer_Name"].ToString() + " <br/><br/>" + "<a herf=\"#\" onClick=\"" + NewURL + "','mywi2endow','width=1350,height=600,Left=50  , scrollbars=yes,resizable=yes')\"> <u> " + Row["StyleNO"].ToString() + " </u> </a>  <br/><br/> " + Row["Key_Number"].ToString() + " <br/><br/>" + Row["DESCRIPTION"].ToString() + "<br/><br/>" + Row["LastDate"].ToString();

            if (ChkKey_Number != Row["Key_Number"].ToString())
                TCBuyer.CssClass = "CellStyleLeftTop";
            else
                TCBuyer.CssClass = "CellStyleLeft";
            Tr.Cells.Add(TCBuyer);

            TableCell TCMerchant = new TableCell();
            TCMerchant.Text = Row["SampleMerchant"].ToString() + " <br/> <br/> " + Row["ProdMerchant"].ToString() + " <br/><br/> " + Row["ProdPremises"].ToString() + "";
            if (ChkKey_Number != Row["Key_Number"].ToString())
                TCMerchant.CssClass = "CellStyleLeftTop";
            else
                TCMerchant.CssClass = "CellStyleLeft";
            Tr.Cells.Add(TCMerchant);

            TableCell TCFabricDetails = new TableCell();

            TCFabricDetails.Text = " <u><a herf=\"#\" onClick=\"" + url + "','mywi2endow','width=1350,height=600,Left=50, scrollbars=yes,resizable=yes')\"> " + Row["Item"].ToString() + " </a> </u><br/><br/> " + Row["Fab_Acc_Process"].ToString() + " <br/><br/>Cutable width : " + Row["FA_Width"].ToString() + "<br/><br/>" + Row["Fabric_type"].ToString() + "<br/><br/>" + Row["Pur_type"].ToString();
            if (Row["Lib_Qty"].ToString() != "0")
                TCFabricDetails.Text += " <br/><br/>Liability Qty : " + Row["Lib_Qty"].ToString();


            if (ChkKey_Number != Row["Key_Number"].ToString())
                TCFabricDetails.CssClass = "CellStyleLeftTop";
            else
                TCFabricDetails.CssClass = "CellStyleLeft";
            TCFabricDetails.Width = 100;
            Tr.Cells.Add(TCFabricDetails);

            TableCell TCBoQty = new TableCell();
            TCBoQty.Text = Row["OrderQty"].ToString() + "<br/><br/> <table style='width:100%;   font-size:11px; '><tr><td align='left' style='width:50%;padding-left:20px'> " + (Row["Extra_Cut_Per"].ToString() + "%") + "  </td><td align='Right' style='width:50%;'> " + Row["Extra_Cut"].ToString() + " </td></tr></table> <br/> " + Row["Cut_Ord_Qty"].ToString() + " / " + Row["Cut_Rec_Qty"].ToString() + "  ";
            if (ChkKey_Number != Row["Key_Number"].ToString())
                TCBoQty.CssClass = "CellStyleRightTop";
            else
                TCBoQty.CssClass = "CellStyleRight";
            Tr.Cells.Add(TCBoQty);

            TableCell TCRequiredAsPerSampleAvg = new TableCell();
            TCRequiredAsPerSampleAvg.Text = Row["Require_As_Per_Sample_Avg"].ToString() + " <br/><br/> <table style='width:100%;   font-size:11px; '><tr><td align='left' style='width:50%;padding-left:20px'> " + (Row["Extra_Raised_Per"].ToString() + "%") + " </td><td align='Right'>" + Row["Extra_Raised"].ToString() + " </td></tr></table><br/>  <a herf=\"#\" onClick=\"" + URL_Req + "','mywi2endow','width=1350,height=600,Left=50 ,scrollbars=yes, resizable=yes')\"> <u> " + Row["Requisition_Qty"].ToString() + " </u> </a>  <br/> " + Row["CPLRequired"].ToString();
            if (ChkKey_Number != Row["Key_Number"].ToString())
                TCRequiredAsPerSampleAvg.CssClass = "CellStyleRightTop";
            else
                TCRequiredAsPerSampleAvg.CssClass = "CellStyleRight";
            Tr.Cells.Add(TCRequiredAsPerSampleAvg);

            TableCell TCPORaised = new TableCell();
            TCPORaised.Text = "<u><a herf=\"#\" onClick=\"" + URL_PO + "','mywi2endow','width=1350,height=600,Left=50 ,scrollbars=yes, resizable=yes')\"> " + Row["Po_Qty"].ToString() + " </a> </u> <br/><br/><table style='width:100%;  font-size:11px; '><tr><td align='left' style='width:50%;padding-left:20px'> " + (Row["Extra_Received_Per"].ToString() + "%") + "  </td><td align='Right' style='width:50%;'> " + Row["Extra_Received"].ToString() + " </td></tr></table> <br/> <u>  <a herf=\"#\" onClick=\"" + URL_MatRec + "','mywi2endow','width=1350,height=600,Left=50 ,scrollbars=yes, resizable=yes')\"> " + Row["Grn_Qty"].ToString() + " <br/> " + Row["RP_Bal_Qty"].ToString() + "  <br/> " + Row["Cut_W_Qty"].ToString() + " </a></u> <br/> <br/>(" + Row["RecWidthQty"].ToString() + ")";
            if (ChkKey_Number != Row["Key_Number"].ToString())
                TCPORaised.CssClass = "CellStyleRightTop";
            else
                TCPORaised.CssClass = "CellStyleRight";
            Tr.Cells.Add(TCPORaised);



            string str = "";

            str = SetAvg(Row, URL_Final, URL_LeftOver, edit, Count);

            TableCell TCAvgMeanAvgAfterCutting = new TableCell();

            TCAvgMeanAvgAfterCutting.Text = str;
            if (ChkKey_Number != Row["Key_Number"].ToString())
                TCAvgMeanAvgAfterCutting.CssClass = "CellStyleRightTop";
            else
                TCAvgMeanAvgAfterCutting.CssClass = "CellStyleRight";
            Tr.Cells.Add(TCAvgMeanAvgAfterCutting);

            TableCell TCFabricRequiredAsPerCutAvg = new TableCell();

            str = "  <table style='width:170px;Height:100%; font-size:11px; '><tr><td align='left' style='padding-left:10px;' > Issued Against docket </td> <td>  " + Row["CutissueQty"].ToString() + " </td> </tr> ";
            str += "     <tr><td align='left' style='padding-left:10px;'> Issued With Out docket   </td> <td>  " + Row["CutWoQty"].ToString() + " </td> </tr> ";
            str += "    <tr><td align='left' style='padding-left:10px;'> Issued to Other's </td><td> <u>  <a herf=\"#\" onClick=\"" + URL_LeftOver + "','mywi2endow','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\">   " + Row["OtherQty"].ToString() + "  </a> </u> </td></tr>  ";
            str += "     <tr><td align='left' style='padding-left:10px;'>  Issued to Reusable  </td> <td>  " + Row["ReusableQty"].ToString() + " </td> </tr> ";
            str += "     <tr><td align='left' style='padding-left:10px;'>  Issued to Sampling  </td> <td>  " + Row["iss_Sample_Qty"].ToString() + " </td> </tr> ";
            str += "    <tr><td align='left' style='padding-left:10px;'> Balance in Ledger   </td> <td> <u><a herf=\"#\" onClick=\"" + URL_LeftOver + "','mywi2endow','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\">  " + Row["Left_Over"].ToString() + "  </a></u>  </td></tr> </table>  ";

            TCFabricRequiredAsPerCutAvg.Text = str;
            if (ChkKey_Number != Row["Key_Number"].ToString())
                TCFabricRequiredAsPerCutAvg.CssClass = "CellStyleRightTop";
            else
                TCFabricRequiredAsPerCutAvg.CssClass = "CellStyleRightTop";
            Tr.Cells.Add(TCFabricRequiredAsPerCutAvg);


            string Link = "";// "<a href='http://192.168.41.4:89/ShippedOrders/Report/Fab_Sum_After_Shipped/Final_fabric/Default.aspx?Key_number=" + Row["Key_Number"].ToString() + "' target='popup' onclick='window.open('http://192.168.41.4:89/ShippedOrders/Report/Fab_Sum_After_Shipped/Final_fabric/Default.aspx?Key_number=" + Row["Key_Number"].ToString() + "&Dirt=1','name','width=600,height=400')'><img src='../../../images/excel_icon.jpg' style='height: 17px; width: 23px' /></a>";
            string CostLink = "";
            string StyleLink = "";
            if (Session["LoginName"] != null)
            {
                // CostLink = "<a href='http://192.168.41.4:89/TandAapproval/StyleCostPrint.aspx?HeadData=1&Key=" + Row["Key_Number"].ToString() + "&KeyVisibility=1' target='popup' onclick='window.open('http://192.168.41.4:89/TandAapproval/StyleCostPrint.aspx?HeadData=1&Key=" + Row["Key_Number"].ToString() + "&KeyVisibility=1','name','width=600,height=400')'><img src='../../../images/Cost.jpg' style='height: 17px; width: 23px' /></a>";
                // StyleLink = "<a href='http://192.168.41.4:89/ShippedOrders/Report/KeyNo_Detail/Default.aspx?Key_number=" + Row["Key_Number"].ToString() + "' target='popup' onclick='window.open('http://192.168.41.4:89/ShippedOrders/Report/KeyNo_Detail/Default.aspx?Key_number=" + Row["Key_Number"].ToString() + "','name','width=600,height=400')'><img src='../../../images/Copy.jpg' style='height: 17px; width: 23px' /></a>";
            }

            TableCell TCShippedQty = new TableCell();
            str = "  <table style='width:100%;'><tr><td align='Right'  colspan=2 style='padding-Right:10px;'> " + Row["Ship_Qty"].ToString() + " <br/>(" + Row["Final_Ship_Date"].ToString() + ") </td></tr><tr><td>&nbsp;</td></tr> ";
            str += "      <tr> <td> </td> </tr> <tr><td> " + Link + StyleLink + CostLink + "</td></tr> <tr><td align='Right' colspan=2 style='padding-Right:10px;'> " + Row["Shipped_Status_Remark"].ToString() + "  </td></tr> ";
            str += "    <tr><td align='Right' style='padding-Right:10px;'> " + Row["Ship_bal_Per"].ToString() + "% </td><td align='Right' style='padding-Right:10px;'> " + Row["Ship_bal_Qty"].ToString() + " </td></tr></table>  ";
            TCShippedQty.Text = str;
            if (ChkKey_Number != Row["Key_Number"].ToString())
                TCShippedQty.CssClass = "CellStyleRightSideTop";
            else
                TCShippedQty.CssClass = "CellStyleRightSide";
            Tr.Cells.Add(TCShippedQty);

            Tblfabric.Rows.Add(Tr);

            ChkKey_Number = Row["Key_Number"].ToString();
        }
        try
        {
            SetFooter(Convert.ToDecimal(dt.Compute("sum(Require_As_Per_Sample_Avg)", "")), Convert.ToDecimal(dt.Compute("sum(Requisition_Qty)", "")), Convert.ToDecimal(dt.Compute("sum(Po_Qty)", "")), Convert.ToDecimal(dt.Compute("sum(Grn_Qty)", "")), Convert.ToDecimal(dt.Compute("sum(Final_Avg)", "")), Convert.ToDecimal(dt.Compute("sum(Required_As_Per_Final_avg)", "")), Convert.ToDecimal(dt.Compute("sum(OrderQty)", "")), GrndAvg);
        }
        catch { }


    }
    #endregion
    #region Set Total In Footer
    public void SetFooter(decimal ReqSamAvg, decimal Reqraised, decimal PoRaised, decimal FabRec, decimal cutQty, decimal FabReqCutAvg, decimal BOQty, double TotalFabric)
    {
        try
        {
            TableRow Tr = new TableRow();

            TableCell TCRow_No = new TableCell();
            TCRow_No.Text = "";
            TCRow_No.CssClass = "CellStyleFooterLeft";
            Tr.Cells.Add(TCRow_No);


            //TableCell TCMerchant = new TableCell();
            //TCMerchant.Text = "";
            //TCMerchant.CssClass = "CellStyleFooter";
            //Tr.Cells.Add(TCMerchant);

            TableCell TCBuyer = new TableCell();
            TCBuyer.Text = "";
            TCBuyer.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCBuyer);

            TableCell TCStyleNo = new TableCell();
            TCStyleNo.Text = "";
            TCStyleNo.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCStyleNo);


            TableCell TCFabricDetails = new TableCell();
            TCFabricDetails.Text = "Total";
            TCFabricDetails.CssClass = "CellStyleFooter";
            TCFabricDetails.Width = 100;
            Tr.Cells.Add(TCFabricDetails);

            TableCell TCBoQty = new TableCell();
            TCBoQty.Text = Math.Round(BOQty) + "<br> <br> ";
            TCBoQty.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCBoQty);


            TableCell TCRequiredAsPerSampleAvg = new TableCell();
            TCRequiredAsPerSampleAvg.Text = Math.Round(ReqSamAvg) + "<br> <br> " + Math.Round(Reqraised);
            TCRequiredAsPerSampleAvg.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCRequiredAsPerSampleAvg);

            TableCell TCPORaised = new TableCell();
            TCPORaised.Text = Math.Round(PoRaised) + " <br> <br> " + Math.Round(FabRec);
            TCPORaised.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCPORaised);



            TableCell TCAvgMeanAvgAfterCutting = new TableCell();
            TCAvgMeanAvgAfterCutting.Text = " <br> <br>" + Math.Round(TotalFabric);
            TCAvgMeanAvgAfterCutting.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCAvgMeanAvgAfterCutting);

            TableCell TCFabricRequiredAsPerCutAvg = new TableCell();
            TCFabricRequiredAsPerCutAvg.Text = "";
            TCFabricRequiredAsPerCutAvg.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCFabricRequiredAsPerCutAvg);

            TableCell TCShippedQty = new TableCell();
            TCShippedQty.Text = "";
            TCShippedQty.CssClass = "CellStyleFooterRight";
            Tr.Cells.Add(TCShippedQty);

            Tblfabric.Rows.Add(Tr);

        }
        catch { }

    }
    #endregion
    #region Set AvgCalulation
    public string SetAvg(DataRow Row, string URL_Final, string URL_LeftOver, string edit, int Count)
    {
        string str = string.Empty;
        float LastAvg = 0;
        float CutBuyer = 0;
        int CheckCut = 0;
        double TotalRes = 0;
        double GrTotalRes = 0;
        string Style1 = string.Empty;
        string Style2 = string.Empty;
        string Style3 = string.Empty;
        string Style4 = string.Empty;

        string BasedOn = string.Empty;

        string CutBuyerString = string.Empty;
        if (Row["ShippedStatus"].ToString() == "1")//Row["ShippedStatus_EOD"].ToString()
        {
            LastAvg = float.Parse(Row["Final_Avg"].ToString());
            CutBuyer = float.Parse(Row["Cut_Rec_Qty"].ToString());
            Style1 = "color:green";
            Style2 = "color:black";
            Style3 = "color:black";
            Style4 = "color:black";
            BasedOn = "CUT";
            CheckCut = 3;
        }
        else if (Row["Final_Avg"].ToString() != "" && float.Parse(Row["Final_Avg"].ToString()) != 0)
        {
            LastAvg = float.Parse(Row["Final_Avg"].ToString());
            CutBuyer = float.Parse(Row["Cut_Ord_Qty"].ToString());
            Style1 = "color:green";
            Style2 = "color:black";
            Style3 = "color:black";
            Style4 = "color:black";
            BasedOn = "CUT";
            CheckCut = 0;
        }
        else if (Row["Cutt_Avg_PP"].ToString() != "" && Row["Cutt_Avg_PP"].ToString() != "0")
        {
            LastAvg = float.Parse(Row["Cutt_Avg_PP"].ToString());
            CutBuyer = float.Parse(Row["Cut_Ord_Qty"].ToString());
            CheckCut = 0;
            Style2 = "color:green";
            Style1 = "color:black";
            Style3 = "color:black";
            Style4 = "color:black";
            BasedOn = "PP";
        }
        else if (Row["FIT_Avg"].ToString() != "" && Row["FIT_Avg"].ToString() != "0")
        {
            LastAvg = float.Parse(Row["FIT_Avg"].ToString());
            CutBuyer = float.Parse(Row["OrderQty"].ToString());
            CheckCut = 1;
            Style3 = "color:green";
            Style1 = "color:black";
            Style2 = "color:black";
            Style4 = "color:black";
            BasedOn = "FIT";
        }
        else if (Row["Cutting_Avg"].ToString() != "" && Row["Cutting_Avg"].ToString() != "0")
        {
            LastAvg = float.Parse(Row["Cutting_Avg"].ToString());
            CutBuyer = float.Parse(Row["OrderQty"].ToString());
            CheckCut = 1;
            Style4 = "color:green";
            Style1 = "color:black";
            Style2 = "color:black";
            Style3 = "color:black";
            BasedOn = "CUT";
        }

        TotalRes = Math.Round((CutBuyer * LastAvg), 0) + Math.Round(((LastAvg * float.Parse(Row["Cut_Wastage"].ToString())) / 100) * CutBuyer, 0) + Math.Round(((LastAvg * float.Parse(Row["CPL_Wastage"].ToString())) / 100) * CutBuyer, 0);
        GrTotalRes = TotalRes + float.Parse(Row["iss_Sample_Qty"].ToString());

        GrndAvg = GrTotalRes;
        string OrderType = (CheckCut == 0 ? "Cut Docket  -  " + CutBuyer : CheckCut == 1 ? "BO Qty  -  " + CutBuyer : CheckCut == 3 ? "Cut Qty  - " + CutBuyer : "");

        // str = "  <table style='width:350px;  font-size:12px; '><tr><td align='left' style='padding-left:10px;width:120px;' colspan=3> <b> " + (CheckCut == 0 ? "Cut Docket  -  " + CutBuyer : "BO Qty  -  " + CutBuyer) + "</b> </td></tr> ";
        if (edit == "1")
            URL_Final = "";

        str = "  <table style='width:355px;  font-size:12px; '><tr><td align='left' style='padding-left:10px;' colspan=5> <b> " + OrderType + "</b> </td><td> Req.</td></tr> ";

        str += " <tr><td align='left' style='padding-left:10px;width:150px; '> </td><td align='right' > Sample </td><td align='Right' style='padding-left:20px;' > FIT </td><td align='Right' style='padding-left:20px;" + Style2 + "' > PP </td><td align='Right' style='padding-left:20px;" + Style1 + "' > CUT </td><td align='Right' style='padding-left:20px;" + Style1 + "' > Based on " + BasedOn + " </td></tr> ";
        //  str += " <tr><td align='left' style='padding-left:10px;width:120px;'> <u> <a herf=\"#\" onClick=\"" + URL_Final + "','mywi2endow','width=1250,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\"> Avg . </a></u> </td> <td align='Right' style='padding-left:20px;" + Style4 + "'>  " + Row["Cutting_Avg"].ToString() + " </td> <td align='Right' style='padding-left:20px;" + Style3 + "' >  " + Row["FIT_Avg"].ToString() + " </td>  <td align='Right' style='padding-left:20px;" + Style2 + "' >  " + Row["Cutt_Avg_PP"].ToString() + " </td> <td align='right' style='padding-left:0px;" + Style1 + "' > <u> <a herf=\"#\" onClick=\"" + URL_Final + "','mywi2endow','width=1250,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\">  " + Row["Final_Avg"].ToString() + " </a> </u>  </td><td align='Right' style='padding-left:20px;' > " + Math.Round((CutBuyer * LastAvg), 0) + "<br/> </td></tr> ";

        str += " <tr><td align='left' style='padding-left:3px;width:150px;' > Width </td> <td align='Right'> " + Row["width"].ToString() + " </td> <td>  " + Row["Fit_width"].ToString() + "</td> <td align='Right'>  " + Row["pp_width"].ToString() + " </td> <td align='Right'> " + Row["FA_Width"].ToString() + " </td> <td align='Right'> </td></tr>  ";

        str += " <tr><td align='left' style='padding-left:3px;width:150px;'>  Avg.</td> <td align='Right' style='padding-left:20px;" + Style4 + "'>  " + Row["Cutting_Avg"].ToString() + " </td> <td align='Right' style='padding-left:20px;" + Style3 + "' >  " + Row["FIT_Avg"].ToString() + " </td>  <td align='Right' style='padding-left:20px;" + Style2 + "' >  " + Row["Cutt_Avg_PP"].ToString() + " </td> <td align='right' style='padding-left:0px;" + Style1 + "' > <u> <a herf=\"#\" onClick=\"" + URL_Final + "','mywi2endow','width=1250,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\">  " + Row["Final_Avg"].ToString() + " </a> </u>  </td><td align='Right' style='padding-left:20px;' > " + Math.Round((CutBuyer * LastAvg), 0) + "<br/> </td></tr> ";

        str += " <tr><td align='left' style='padding-left:3px;width:150px;'> Layer/fabric wastage </td>  <td align='Right' style='padding-left:20px;" + Style4 + "' >  " + Row["Lyr_per"].ToString() + " </td>   <td align='Right' style='padding-left:20px;" + Style3 + "' >  " + Row["FIT_wastage"].ToString() + " </td>   <td align='Right' style='padding-left:20px;" + Style2 + "' >  " + Row["PP_Wastage"].ToString() + " </td>   <td align='Right' style='padding-left:0px;" + Style1 + "' > " + (Row["Cut_Wastage"].ToString() + "%") + "  </td><td align='Right' style='padding-left:20px' > " + Math.Round(((LastAvg * float.Parse(Row["Cut_Wastage"].ToString())) / 100) * CutBuyer, 0) + "<br/> </td></tr>  ";

        str += " <tr><td align='left' style='padding-left:3px;width:150px;'> CPL / Shrinkage  </td> <td align='Right' style='padding-left:20px;" + Style4 + "' >  " + Row["CPL_per"].ToString() + " </td>   <td align='Right' style='padding-left:20px;" + Style3 + "' >  " + Row["Fit_CPL_Per"].ToString() + " </td>   <td align='Right' style='padding-left:20px;" + Style2 + "' >  " + Row["PP_CPL_Per"].ToString() + " </td> <td align='Right'  style='padding-left:0px;" + Style1 + "' > " + (Row["CPL_Wastage"].ToString() + "%") + "  </td><td align='Right' style='padding-left:20px;' > " + Math.Round(((LastAvg * float.Parse(Row["CPL_Wastage"].ToString())) / 100) * CutBuyer, 0) + "<br/> </td></tr>  ";

        str += " <tr><td align='left' style='padding-left:3px;width:150px;'> Final Avg. </td> <td align='Right' style='padding-left:0px;" + Style4 + "'> " + (Row["Sample_Avg_Total"].ToString()) + "  </td> <td align='Right' style='padding-left:0px;" + Style3 + "'> " + (Row["FIT_Avg_Total"].ToString()) + "  </td><td align='Right' style='padding-left:0px;" + Style2 + "'> " + (Row["PP_Avg_Total"].ToString()) + "  </td><td align='Right'  style='padding-left:0px;" + Style1 + "'  > " + (Row["Final_Avg_Total"].ToString()) + "  </td><td align='Right' style='padding-left:20px;' > " + TotalRes + " </td></tr> ";

        //str += " <tr><td align='left' style='padding-left:3px;width:150px;' > Issued to Sampling </td> <td align='Right'> </td> <td></td> <td align='Right'> </td> <td align='Right'> </td> <td align='Right'> <u> <a herf=\"#\" onClick=\"" + URL_LeftOver + "','mywi2endow','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\">   " + Row["iss_Sample_Qty"].ToString() + "   </a> </u> </td></tr>  ";

        // str += " <tr><td align='left' style='padding-left:3px;width:150px;'> Total Req </td> <td align='Right'> </td> <td align='Right'> </td> <td align='Right'> </td> <td align='Right'>   </td><td align='Right' style='padding-left:20px;' > " + GrTotalRes + " </td></tr> ";

        string dis = "", strExcess = "";
        if (float.Parse(Row["Grn_Qty"].ToString()) != 0)
        {
            dis = Math.Round(float.Parse(Row["Required_Extra_GRN"].ToString()), 0) >= 0 ? ("  <span style='color:green'> To be Excess by " + Row["Required_Extra_GRN"].ToString() + " (" + Row["Required_Extra_per_GRN"].ToString() + "%) as per " + BasedOn + " Avg. based on Inhouse Fabric </span> <br/> ") : (" <span style='color:Red'>To be Short by " + Row["Required_Extra_GRN"].ToString() + " (" + Row["Required_Extra_per_GRN"].ToString() + "%) as per " + BasedOn + " Avg. based on Inhouse Fabric </span><br/>");


            //if (Math.Round((float.Parse(Row["CutissueQty"].ToString()) - TotalRes), 0) > 0)
            //    strExcess = "<span style='color:green'>Excess Issue as per Docket :" + (float.Parse(Row["CutissueQty"].ToString()) - TotalRes);//float.Parse(Row["Tot_Required_As_Per_Final_avg"].ToString())

            //if (strExcess != "")
            //    strExcess += " + ";

            if (float.Parse(Row["Left_Over"].ToString()) > 0)
            {
                if (strExcess == "")
                    strExcess += " <span style='color:green' id='hdActRemark-" + Count + "'> ";

                strExcess += "In Stock :" + Row["Left_Over"].ToString();
            }

            if (strExcess != "")
                strExcess += " + ";

            if ((float.Parse(Row["CutissueQty"].ToString()) - TotalRes) > 0)
            {
                if (strExcess == "")
                    strExcess += " <span style='color:green' id='hdActRemark-" + Count + "'> ";
                strExcess += "In Cutting Store :" + (float.Parse(Row["CutissueQty"].ToString()) - TotalRes);
            }

            if (strExcess != "")
                strExcess += " </span>";
        }

        if (float.Parse(Row["Po_Qty"].ToString()) > float.Parse(Row["Grn_Qty"].ToString()) && Row["ShippedStatus"].ToString() != "1")//Row["ShippedStatus_EOD"].ToString()
            dis += Math.Round(float.Parse(Row["Required_Extra_PO"].ToString()), 0) >= 0 ? ("  <span style='color:green'> To be Excess by " + Row["Required_Extra_PO"].ToString() + " (" + Row["Required_Extra_per_PO"].ToString() + "%) as per " + BasedOn + " Avg. based on Purchase Order </span>  <br/>") : (" <span style='color:Red'>To be Short by " + Row["Required_Extra_PO"].ToString() + " (" + Row["Required_Extra_per_PO"].ToString() + "%) as per " + BasedOn + " Avg. based on Purchase Order </span> <br/>");

        str += " <tr><td align='left' style='padding-left:3px;width:100%;font-size:11px;' colspan=6 > <label style='float:left;'>" + dis + strExcess + "</label> </td></tr>";

        string NRemark = "";
        //    , sql = "  Select * from ol_StyleFabricRemark where Key_number='" + Row["Key_number"].ToString() + "' and StyleID ='" + Row["StyleID"].ToString()
        //          + "' and [Description] = '" + Row["Description"].ToString() + "' and Fabric ='" + Row["Fabric"].ToString()
        //          + "' and Color='" + Row["Colour"].ToString() + "'  and [PRINT] ='" + Row["Print"].ToString() + "' and Quality ='" + Row["Quality"].ToString()
        //          + "' and Fab_Acc_Process ='" + Row["Fab_Acc_Process"].ToString() + "' and Style_Fab_ID ='" + Row["Style_Fab_ID"].ToString() + "' ";
        //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, sql).Tables[0];
        //foreach (DataRow RW in dt.Rows)
        //{
        //    NRemark = RW["Remark"].ToString();
        //}
        NRemark = Row["SpeclRemarks"].ToString();
        str += " <tr><td colspan=6 style='padding-left:3px;font-size:11px;' > <label id='lblRemark-" + Count + "' style='float:left;' >" + NRemark + "</label>";
        if (edit == "1")
        {
            str += "<label onClick=OpenRemark(" + Count + ") style='float:right;color: red;'><u>EDIT</u></label> ";
            str += " <input id='hdKey_number-" + Count + "' type='hidden' value='" + Row["Key_number"].ToString() + "' />";
            str += " <input id='hdStyleID-" + Count + "' type='hidden' value='" + Row["StyleID"].ToString() + "' />";
            str += " <input id='hdDescription-" + Count + "' type='hidden' value='" + Row["Description"].ToString() + "' />";
            str += " <input id='hdFabric-" + Count + "' type='hidden' value='" + Row["Fabric"].ToString() + "' />";
            str += " <input id='hdColor-" + Count + "' type='hidden' value='" + Row["Colour"].ToString() + "' />";
            str += " <input id='hdPrint-" + Count + "' type='hidden' value='" + Row["Print"].ToString() + "' />";
            str += " <input id='hdQuality-" + Count + "' type='hidden' value='" + Row["Quality"].ToString() + "' />";
            str += " <input id='hdFab_Acc_Process-" + Count + "' type='hidden' value='" + Row["Fab_Acc_Process"].ToString() + "' />";
            str += " <input id='hdStyle_Fab_ID-" + Count + "' type='hidden' value='" + Row["Style_Fab_ID"].ToString() + "' />";
            //str += " <label id='hdActRemark-" + Count + "' style='display:none;' value='" + strExcess + "' />";
        }
        str += " </td></tr>  </table>";



        return str;
    }
    #endregion


    #region Save GridData
    [WebMethod]
    public static string Save(string KeyNo, string StyleID, string Description, string Fabric
        , string Colour, string Print, string Quality, string Fab_Acc_Process, string Style_Fab_ID, string Remark)
    {
        string ip = "";
        string strHostName = "";
        strHostName = System.Net.Dns.GetHostName();
        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
        IPAddress[] addr = ipEntry.AddressList;

        ip = addr[1].ToString();

        //string User = HttpContext.Current.Session["LoginName"].ToString();

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();

        using (SqlTransaction trans = conn.BeginTransaction())
        {
            try
            {

                SqlParameter[] paramsToStore = new SqlParameter[10];

                paramsToStore[0] = new SqlParameter("@Key_number", SqlDbType.VarChar);
                paramsToStore[0].Value = KeyNo;

                paramsToStore[1] = new SqlParameter("@StyleID", SqlDbType.VarChar);
                paramsToStore[1].Value = StyleID;

                paramsToStore[2] = new SqlParameter("@Description", SqlDbType.VarChar);
                paramsToStore[2].Value = Description;

                paramsToStore[3] = new SqlParameter("@Fabric", SqlDbType.VarChar);
                paramsToStore[3].Value = Fabric;

                paramsToStore[4] = new SqlParameter("@Colour", SqlDbType.VarChar);
                paramsToStore[4].Value = Colour;

                paramsToStore[5] = new SqlParameter("@Print", SqlDbType.VarChar);
                paramsToStore[5].Value = Print;

                paramsToStore[6] = new SqlParameter("@Quality", SqlDbType.VarChar);
                paramsToStore[6].Value = Quality;

                paramsToStore[7] = new SqlParameter("@Fab_Acc_Process", SqlDbType.VarChar);
                paramsToStore[7].Value = Fab_Acc_Process;

                paramsToStore[8] = new SqlParameter("@Style_Fab_ID", SqlDbType.VarChar);
                paramsToStore[8].Value = Style_Fab_ID;

                paramsToStore[9] = new SqlParameter("@Remark", SqlDbType.VarChar);
                paramsToStore[9].Value = Remark;

                SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "Sp_StyleFabricRemark", paramsToStore).ToString();

                trans.Commit();
                conn.Close();
                return "1";

            }
            catch
            {
                trans.Rollback();
                conn.Close();
            }
        }
        return "0";
    }
    #endregion

}