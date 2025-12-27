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

public partial class ShippedOrders_Report_Fab_Sum_Before_Cut_FabricDet : System.Web.UI.Page
{
    public static string Fabric = string.Empty;
    public static string Print = string.Empty;
    public static string Color = string.Empty;
    public static string Quality_ID = string.Empty;
    public static string Process_ID = string.Empty;
    public static string CompCode = string.Empty;
    public static string Key_Number = string.Empty;
    public static string CutRatio = string.Empty;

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
        VirtualPath();
        if(!IsPostBack)
        {
            Key_Number = Request.QueryString["Key_Number"];
            Fabric = Request.QueryString["fabric_ID"] == null ? "" : Request.QueryString["fabric_ID"].ToString();
            Print = Request.QueryString["Print_ID"] == null ? "" : Request.QueryString["Print_ID"].ToString();
            Color = Request.QueryString["Colour_ID"] == null ? "" : Request.QueryString["Colour_ID"].ToString();
            Quality_ID = Request.QueryString["Quality_ID"] == null ? "" : Request.QueryString["Quality_ID"].ToString();
            Process_ID = Request.QueryString["Process_ID"] == null ? "" : Request.QueryString["Process_ID"].ToString();
            CutRatio = Request.QueryString["CutRatio"] == null ? "" : Request.QueryString["CutRatio"].ToString();

            string CompCode = "";
            BindReport(Key_Number, CompCode, Fabric, Print, Color, Quality_ID, Process_ID, CutRatio);
        }
    }

    #region BindReport
    public void BindReport(string KeyNumber, string Comp_Code, string fabric_ID, string Print_ID, string Colour_ID, string Quality_ID, string Process_ID, string CutRatio)
    {

        string StrKey = " Select stuff((SELECT ',' + IsNull(Key_Number,'')FROM (Select Key_Number from Vw_FR_Style ";
        StrKey += "where Main_Key_Number in (Select Main_Key_Number from Vw_FR_Style where Key_number in (Select item from dbo.Split('" + KeyNumber + "',',')) and Main_Key_Number <> '') ";
        StrKey += " and Key_number not in (Select item from dbo.Split('" + KeyNumber + "',',')) Union All Select item from dbo.Split('" + KeyNumber + "',',')) P  FOR XML PATH('')),1,1,'') Key_Number ";
        KeyNumber = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrKey).Tables[0].Rows[0][0].ToString();

        SqlParameter[] paramsToStore = new SqlParameter[8];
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

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_Cutting_Details_PP", paramsToStore).Tables[0];        

        //GridvwFabricDetail.DataSource = dt;
        //GridvwFabricDetail.DataBind();
        int Count = 0;
        string ChkKey_Number = string.Empty;
        foreach (DataRow Row in dt.Rows)
        {
            if (Row["Cut_Rec_Qty"].ToString() == "0")
                continue;

            Count++;
            string str1 = "Select style from export_Order Where Key_Number in (Select item from dbo.split('" + Row["Key_number"].ToString() + "',','))";
            string StyleID = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str1).ToString();
            string URL_Req = "javascript:window.open('../../../TandAapproval/Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + Row["Key_Number"].ToString() + "&MatId=" + Row["Fabric"].ToString() + "&Colorid=" + Row["Colour"].ToString() + "&Print=" + Row["Print"].ToString() + "&Size=" + 0 + "&Type=F&AccType=" + 0 + "&Quality=" + Row["Quality"].ToString() + "&Process=" + Row["Fab_Acc_Process"].ToString() + "&Import=&Units=" + Row["UOM_Name"].ToString() + "";
            string URL_PO = "javascript:window.open('../../../TandAapproval/POStatusPopUp.aspx?KeyNumber=" + Row["Key_Number"].ToString() + "&MatId=" + Row["Fabric"].ToString() + "&Colorid=" + Row["Colour"].ToString() + "&Print=" + Row["Print"].ToString() + "&Quality=" + Row["Quality"].ToString() + "&Type=F&Size= 0&AccType=0&Process=" + Row["Fab_Acc_Process"].ToString() + "&Import=";
            string URL_MatRec = "javascript:window.open('../../../TandAapproval/ProcessFabricLaser.aspx?Style=" + StyleID + "&Key_Number=" + Row["Key_Number"].ToString() + "&Fab_ID=" + Row["Fabric"].ToString() + "&PrintID=" + Row["Print"].ToString() + "&ColorID=" + Row["Colour"].ToString() + "&QualityID=" + Row["Quality"].ToString() + "&MType=F&Size= 0&AccType=0&Filter=GRN&Process=" + Row["Fab_Acc_Process"].ToString() + "&Import=&Units=" + Row["PUnits"].ToString() + "";
            string URL_LeftOver = "javascript:window.open('../../../TandAapproval/ProcessFabricLaser.aspx?Style=" + StyleID + "&Key_Number=" + Row["Key_Number"].ToString() + "&Fab_ID=" + Row["Fabric"].ToString() + "&PrintID=" + Row["Print"].ToString() + "&ColorID=" + Row["Colour"].ToString() + "&QualityID=" + Row["Quality"].ToString() + "&MType=F&Size= 0&AccType=0&Filter=&Process=" + Row["Fab_Acc_Process"].ToString() + "&Import=&Units=" + Row["PUnits"].ToString() + "";

            string url = "javascript:window.open('../../../Production/Report/MatCompleteDet/MatCompleteDetail.aspx?Style=&Key_Number=&Fab_ID=" + Row["Fabric"].ToString() + "&PrintID=" + Row["Print"].ToString() + "&ColorID=" + Row["Colour"].ToString() + "&QualityID=" + Row["Quality"].ToString() + "&MType=F&Size=0&AccType=0&Filter=&Process=" + Row["Fab_Acc_Process"].ToString() + "&Import=&Units=" + Row["PUnits"].ToString() + "";

            string URL_Prod = "javascript:window.open('../../../ExportOrder/Report/FabricProdAvgDetail/Default_Popup.aspx?AvGType=P&StyleFabID=" + Row["Style_Fab_Id"].ToString() + "&fabric=" + Row["Fabric"].ToString() + "&print=" + Row["Print"].ToString() + "&color=" + Row["Colour"].ToString() + "&quality=" + Row["Quality"].ToString() + "&process=" + Row["Fab_Acc_Process"].ToString() + "";
            string URL_Final = "javascript:window.open('../../../ExportOrder/Report/FabricFinalAvgDetail/Default_Popup.aspx?AvGType=F&StyleFabID=" + Row["Style_Fab_Id"].ToString() + "&fabric=" + Row["Fabric"].ToString() + "&print=" + Row["Print"].ToString() + "&color=" + Row["Colour"].ToString() + "&quality=" + Row["Quality"].ToString() + "&process=" + Row["Fab_Acc_Process"].ToString() + "";

            string URL_Ledger = "javascript:window.open('../../../TandAapproval/ProcessFabricLaser.aspx?Style=" + StyleID + "&Key_Number=" + Row["Key_Number"].ToString() + "&Fab_ID=" + Row["Fabric"].ToString() + "&PrintID=" + Row["Print"].ToString() + "&ColorID=" + Row["Colour"].ToString() + "&QualityID=" + Row["Quality"].ToString() + "&MType=F&Size= 0&AccType=0&Filter=&Process=" + Row["Fab_Acc_Process"].ToString() + "&Import=&Units=" + Row["PUnits"].ToString() + "";


           // string dis = Math.Round(float.Parse(Row["Required_Extra"].ToString()), 0) >= 0 ? ("  <span style='color:green'> Excess by " + Row["Required_Extra"].ToString() + " (" + Row["Required_Extra_per"].ToString() + "%) <br/> </span> ") : (" <span style='color:Red'>  Short by  " + Row["Required_Extra"].ToString() + " (" + Row["Required_Extra_per"].ToString() + "%) <br/> </span>"); //" + Row["fabric_Status"].ToString() + "


            string dis = "";
            if(float.Parse(Row["Grn_Qty"].ToString()) != 0)
                dis = Math.Round(float.Parse(Row["Required_Extra_GRN"].ToString()), 0) >= 0 ? ("  <span style='color:green'> To be  Excess by " + Row["Required_Extra_GRN"].ToString() + " (" + Row["Required_Extra_per_GRN"].ToString() + "%) On GRN </span> <br/> ") : (" <span style='color:Red'>To be Short by " + Row["Required_Extra_GRN"].ToString() + " (" + Row["Required_Extra_per_GRN"].ToString() + "%) on GRN </span><br/>");

            if( float.Parse(Row["Po_Qty"].ToString()) > float.Parse(Row["Grn_Qty"].ToString()))
                dis += Math.Round(float.Parse(Row["Required_Extra_PO"].ToString()), 0) >= 0 ? ("  <span style='color:green'> To be  Excess by " + Row["Required_Extra_PO"].ToString() + " (" + Row["Required_Extra_per_PO"].ToString() + "%) on Po </span>  <br/>") : (" <span style='color:Red'>To be Short by " + Row["Required_Extra_PO"].ToString() + " (" + Row["Required_Extra_per_PO"].ToString() + "%) on PO </span> <br/>");            


            TableRow Tr = new TableRow();

            TableCell TCrow_sno = new TableCell();
            TCrow_sno.Text = Count.ToString();
            if (ChkKey_Number != Row["Key_Number"].ToString())
                TCrow_sno.CssClass = "CellStyleLeftSideTop";             
            else
                TCrow_sno.CssClass = "CellStyleLeftSide";
            Tr.Cells.Add(TCrow_sno);

            TableCell TCMerchant = new TableCell();
            TCMerchant.Text = Row["SampleMerchant"].ToString() + " <br/> <br/><br/> <br/> " + Row["ProdMerchant"].ToString();
            if (ChkKey_Number != Row["Key_Number"].ToString())
                TCMerchant.CssClass = "CellStyleLeftTop";
            else
                TCMerchant.CssClass = "CellStyleLeft";
            Tr.Cells.Add(TCMerchant);

            TableCell TCBuyer = new TableCell();
            //TCBuyer.Text = Row["Buyer_Name"].ToString();// +" <br/><br/> " + Row["StyleNO"].ToString() + " <br/><br/> " + Row["Key_Number"].ToString();
            TCBuyer.Text = Row["Buyer_Name"].ToString() + " <br/><br/> <br/><br/> " + Row["DESCRIPTION"].ToString() + "    "; 
            if (ChkKey_Number != Row["Key_Number"].ToString())
                TCBuyer.CssClass = "CellStyleLeftTop";
            else
                TCBuyer.CssClass = "CellStyleLeft";
            Tr.Cells.Add(TCBuyer);

            TableCell TCStyleNo = new TableCell();

            string NewURL = Request.Url.AbsoluteUri.ToString();

            string ext = NewURL.Substring(0, NewURL.LastIndexOf("?") + 1) + "Key_Number=" + Row["Key_Number"].ToString() + "";

            NewURL = "javascript:window.open('" + ext + "";

            TCStyleNo.Text = "<a herf=\"#\" onClick=\"" + NewURL + "','mywi2endow','width=1350,height=600,Left=50  , scrollbars=yes,resizable=yes')\"> <u> " + Row["StyleNO"].ToString() + " </u> </a>  <br/> " + " <br/><br/> " + Row["Key_Number"].ToString() + " <br/><br/> " + Row["ProdPremises"].ToString();


           // TCStyleNo.Text = Row["StyleNO"].ToString() + " <br/><br/><br/> <br/> " + Row["Key_Number"].ToString();
            if (ChkKey_Number != Row["Key_Number"].ToString())
                TCStyleNo.CssClass = " CellStyleLeftTop ";
                
            else
                TCStyleNo.CssClass = "CellStyleLeft";
            Tr.Cells.Add(TCStyleNo);

            //TableCell TCKeyNumber = new TableCell();
            //TCKeyNumber.Text = Row["Key_Number"].ToString();
            //TCKeyNumber.CssClass = "CellStyleLeft";
            //Tr.Cells.Add(TCKeyNumber);

            TableCell TCFabricDetails = new TableCell();
           // TCFabricDetails.Text = Row["Item"].ToString() + " <br/><br/> " + Row["Fab_Acc_Process"].ToString() + " <br/><br/>Cutable width : " + Row["FA_Width"].ToString();

            TCFabricDetails.Text = " <u><a herf=\"#\" onClick=\"" + url + "','mywi2endow','width=1350,height=600,Left=50, scrollbars=yes,resizable=yes')\"> " + Row["Item"].ToString() + " </a> </u> <br/><br/> " + Row["Fab_Acc_Process"].ToString() + " <br/><br/>Cutable width : " + Row["FA_Width"].ToString();

            if (ChkKey_Number != Row["Key_Number"].ToString())
                TCFabricDetails.CssClass = "CellStyleLeftTop";
            else
                TCFabricDetails.CssClass = "CellStyleLeft";
            TCFabricDetails.Width = 100;
            Tr.Cells.Add(TCFabricDetails);
            
            TableCell TCSampleAvg = new TableCell();
            TCSampleAvg.Text = Row["OrderQty"].ToString() + "<br/><br/> " + Row["Cutting_Avg"].ToString() + "<br/><br/>" + Row["UOM_Name"].ToString();
            if (ChkKey_Number != Row["Key_Number"].ToString())
                TCSampleAvg.CssClass = "CellStyleRightTop";
            else
                TCSampleAvg.CssClass = "CellStyleRight";
            Tr.Cells.Add(TCSampleAvg);           

            TableCell TCRequiredAsPerSampleAvg = new TableCell();
            TCRequiredAsPerSampleAvg.Text = Row["Require_As_Per_Sample_Avg"].ToString() + " <br/><br/> <table style='width:90px;   font-size:11px; '><tr><td align='left' style='padding-left:20px'> " + (Row["Extra_Raised_Per"].ToString() + "%") + " </td><td align='Right'>" + Row["Extra_Raised"].ToString() + " </td></tr></table><br/>  <a herf=\"#\" onClick=\"" + URL_Req + "','mywi2endow','width=1350,height=600,Left=50 ,scrollbars=yes, resizable=yes')\"> <u> " + Row["Requisition_Qty"].ToString() + " </u> </a>  <br/> " + Row["CPLRequired"].ToString();
            if (ChkKey_Number != Row["Key_Number"].ToString())
                TCRequiredAsPerSampleAvg.CssClass = "CellStyleRightTop";
            else
                TCRequiredAsPerSampleAvg.CssClass = "CellStyleRight";
            Tr.Cells.Add(TCRequiredAsPerSampleAvg);

            TableCell TCPORaised = new TableCell();
            TCPORaised.Text = "<u><a herf=\"#\" onClick=\"" + URL_PO + "','mywi2endow','width=1350,height=600,Left=50 ,scrollbars=yes, resizable=yes')\"> " + Row["Po_Qty"].ToString() + " </a> </u> <br/><br/><table style='width:90px;  font-size:11px; '><tr><td align='left' style='padding-left:20px'> " + (Row["Extra_Received_Per"].ToString() + "%") + "  </td><td align='Right'> " + Row["Extra_Received"].ToString() + " </td></tr></table> <br/> <u>  <a herf=\"#\" onClick=\"" + URL_MatRec + "','mywi2endow','width=1350,height=600,Left=50 ,scrollbars=yes, resizable=yes')\"> " + Row["Grn_Qty"].ToString() + "</a> </u> ";
            if (ChkKey_Number != Row["Key_Number"].ToString())
                TCPORaised.CssClass = "CellStyleRightTop";
            else
                TCPORaised.CssClass = "CellStyleRight";
            Tr.Cells.Add(TCPORaised);

            TableCell TCBoQty = new TableCell();
            TCBoQty.Text = Row["OrderQty"].ToString() + "<br/><br/> <table style='width:90px;   font-size:11px; '><tr><td align='left' style='padding-left:20px'> " + (Row["Extra_Cut_Per"].ToString() + "%") + "  </td><td align='Right'> " + Row["Extra_Cut"].ToString() + " </td></tr></table> <br/> " + Row["Cut_Ord_Qty"].ToString() + " / " + Row["Cut_Rec_Qty"].ToString() + "  ";
            if (ChkKey_Number != Row["Key_Number"].ToString())
                TCBoQty.CssClass = "CellStyleRightTop";
            else
                TCBoQty.CssClass = "CellStyleRight";
            Tr.Cells.Add(TCBoQty);

            TableCell TCProductionAvg = new TableCell();
            TCProductionAvg.Text = Row["Cutt_Avg_PP"].ToString() + " " + Row["UOM_Name"].ToString() + "<br/><br/> " + Row["PP_CPL_Per"].ToString() + "% <br/><br/> " + Row["PP_Wastage"].ToString() + "% <br/><br/> " + Row["PP_Avg_Total"].ToString() + " ";
            if (ChkKey_Number != Row["Key_Number"].ToString())
                TCProductionAvg.CssClass = "CellStyleRightTop";
            else
                TCProductionAvg.CssClass = "CellStyleRight";
            Tr.Cells.Add(TCProductionAvg);

            TableCell TCAvgMeanAvgAfterCutting = new TableCell();
            string str = string.Empty;
            str = "  <table style='width:100%;  font-size:11px; '><tr><td align='left' style='padding-left:10px;'colspan=3> <b> " + (((int.Parse(Row["OrderQty"].ToString()) > int.Parse(Row["Cut_Ord_Qty"].ToString())) ? ("BO Qty  -  " + Row["OrderQty"].ToString()) : ("Cut Docket  -  " + Row["Cut_Ord_Qty"].ToString()))) + "</b> </td></tr> ";
            str += "     <tr><td align='left' style='padding-left:10px;'> <u> <a herf=\"#\" onClick=\"" + URL_Final + "','mywi2endow','width=1250,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\"> Cut Avg . </a></u> </td><td align='right' > <u> <a herf=\"#\" onClick=\"" + URL_Final + "','mywi2endow','width=1250,height=400,Left=350 ,Top=200, scrollbars=yes,resizable=yes')\">  " + Row["Final_Avg"].ToString() + " </a> </u>  </td><td align='Right' style='padding-left:20px;' > " + Row["Required_As_Per_Final_avg"].ToString() + "<br/> </td></tr> ";
            str += "    <tr><td align='left' style='padding-left:10px;'> Layer/fabric wastage </td><td align='Right' > " + (Row["Cut_Wastage"].ToString() + "%") + "  </td><td align='Right' style='padding-left:20px;' > " + Row["Cut_Wastage_Qty"].ToString() + "<br/> </td></tr>  ";
            str += "    <tr><td align='left' style='padding-left:10px;'> CPL / Shrinkage  </td><td align='Right'> " + (Row["CPL_Wastage"].ToString() + "%") + "  </td><td align='Right' style='padding-left:20px;' > " + Row["CPL_Wastage_Qty"].ToString().Trim() + "<br/> </td></tr>  ";
            str += "    <tr><td align='left' style='padding-left:10px;'> Final Avg. </td><td align='Right'> " + (Row["Final_Avg_Total"].ToString()) + "  </td><td align='Right' style='padding-left:20px;' > " + Row["tot_Required_As_Per_Final_avg"].ToString() + " </td></tr> ";
           // str += "    <tr><td align='left' style='padding-left:10px;'> Issued to Sampling </td><td align='Right'>  </td><td align='Right' style='padding-left:20px;' > " + Row["iss_Sample_Qty"].ToString() + " </td></tr>  ";

            str += "     <tr><td align='left' style='padding-left:10px;' > Issued to Sampling </td><td align='Right'> <u> <a herf=\"#\" onClick=\"" + URL_LeftOver + "','mywi2endow','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\">   " + Row["iss_Sample_Qty"].ToString() + "   </a> </u> </td></tr>  ";

            str += "    <tr><td align='left' style='padding-left:10px;'> Total Req </td><td align='Right'>   </td><td align='Right' style='padding-left:20px;' > " + Row["tot_Required_with_sample_Qty"].ToString() + " </td></tr></table>  ";

            //str = "  <table style='width:100%;'><tr><td align='left' fabric_Status style='padding-left:20px;'> cut avg . </td><td align='right' > " + Row["Final_Avg"].ToString() + "  </td><td align='Right' > " + Row["Required_As_Per_Final_avg"].ToString() + " </td></tr></table> <br/> ";
            //str += " <table style='width:100%;'><tr><td align='left' style='padding-left:20px;'> wastage </td><td align='Right' > " + (Row["Cut_Wastage"].ToString() + "%") + "  </td><td align='Right' > " + Row["Cut_Wastage_Qty"].ToString() + " </td></tr></table> <br/> ";
            //str += " <table style='width:100%;'><tr><td align='left' style='padding-left:20px;'> CPL </td><td align='Right'> " + (Row["CPL_Wastage"].ToString() + "%") + "  </td><td align='Right' > " + Row["CPL_Wastage_Qty"].ToString().Trim() + " </td></tr></table> <br/> ";
            //str += " <table style='width:100%;'><tr><td align='left' style='padding-left:20px;'> final avg. </td><td align='Right'> " + (Row["Final_Avg_Total"].ToString() + "%") + "  </td><td align='Right' > " + Row["tot_Required_As_Per_Final_avg"].ToString() + " </td></tr></table>  ";

            TCAvgMeanAvgAfterCutting.Text = str;
            if (ChkKey_Number != Row["Key_Number"].ToString())
                TCAvgMeanAvgAfterCutting.CssClass = "CellStyleRightTop";
            else
                TCAvgMeanAvgAfterCutting.CssClass = "CellStyleRight";
            Tr.Cells.Add(TCAvgMeanAvgAfterCutting);

            TableCell TCFabricRequiredAsPerCutAvg = new TableCell();
            str = "  <table style='width:100%;   font-size:11px; '><tr><td align='left' colspan=3> " + dis + " </td></tr><tr><td> </td> </tr><tr> <td> </td> </tr> ";
            str += "     <tr><td align='Right' style='padding-left:20px;'> <u> <a herf=\"#\" onClick=\"" + URL_LeftOver + "','mywi2endow','width=1250,height=400,Left=100 ,Top=200, scrollbars=yes,resizable=yes')\">  " + Row["Left_Over"].ToString() + "  </a> </u> </td></tr> <tr> <td> </td> </tr>";
            str += "    <tr><td align='left' style='padding-left:20px;'>  </td></tr></table>  ";
            TCFabricRequiredAsPerCutAvg.Text = str;
            if (ChkKey_Number != Row["Key_Number"].ToString())
                TCFabricRequiredAsPerCutAvg.CssClass = "CellStyleRightSideTop";
            else
                TCFabricRequiredAsPerCutAvg.CssClass = "CellStyleRightSide";
            Tr.Cells.Add(TCFabricRequiredAsPerCutAvg);

            //TableCell TCShippedQty= new TableCell();
            //str = "  <table style='width:100%;'><tr><td align='Right'  colspan=2 style='padding-Right:10px;'> " + Row["Ship_Qty"].ToString() + " </td></tr><tr><td>&nbsp;</td></tr> ";
            //str += "     <tr><td align='Right' colspan=2 style='padding-Right:10px;'> " + Row["Shipped_Status_Remark"].ToString() + "  </td></tr> <tr> <td> </td> </tr> <tr><td>&nbsp;</td></tr> ";
            //str += "    <tr><td align='Right' style='padding-Right:10px;'> " + Row["Ship_bal_Per"].ToString() + "% </td><td align='Right' style='padding-Right:10px;'> " + Row["Ship_bal_Qty"].ToString() + " </td></tr></table>  ";
            //TCShippedQty.Text = str;
            //TCShippedQty.CssClass = "CellStyleRightSide";
            //Tr.Cells.Add(TCShippedQty);

            Tblfabric.Rows.Add(Tr);

            ChkKey_Number = Row["Key_Number"].ToString();
        }
        try
        {
            SetFooter(Convert.ToDecimal(dt.Compute("sum(Require_As_Per_Sample_Avg)", "")), Convert.ToDecimal(dt.Compute("sum(Requisition_Qty)", "")), Convert.ToDecimal(dt.Compute("sum(Po_Qty)", "")), Convert.ToDecimal(dt.Compute("sum(Grn_Qty)", "")), Convert.ToDecimal(dt.Compute("sum(Final_Avg)", "")), Convert.ToDecimal(dt.Compute("sum(Required_As_Per_Final_avg)", "")), Convert.ToDecimal(dt.Compute("sum(OrderQty)", "")), Convert.ToDecimal(dt.Compute("sum(tot_Required_with_sample_Qty)", "")));
        }
        catch { }

       // Session["DData"] = HtmlTextWriter.(Tblfabric);
    }
     #endregion
    #region Set Total In Footer
    public void SetFooter(decimal ReqSamAvg, decimal Reqraised, decimal PoRaised, decimal FabRec, decimal cutQty, decimal FabReqCutAvg, decimal BOQty, decimal TotalFabric)
    {
        try
        {
            TableRow Tr = new TableRow();

            TableCell TCRow_No = new TableCell();
            TCRow_No.Text = "";
            TCRow_No.CssClass = "CellStyleFooterLeft";
            Tr.Cells.Add(TCRow_No);


            TableCell TCMerchant = new TableCell();
            TCMerchant.Text = "";
            TCMerchant.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCMerchant);

            TableCell TCBuyer = new TableCell();
            TCBuyer.Text = "";
            TCBuyer.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCBuyer);

            TableCell TCStyleNo = new TableCell();
            TCStyleNo.Text = "";
            TCStyleNo.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCStyleNo);

            //TableCell TCKeyNumber = new TableCell();
            //TCKeyNumber.Text = "";
            //TCKeyNumber.CssClass = "CellStyleFooter";
            //Tr.Cells.Add(TCKeyNumber);

            TableCell TCFabricDetails = new TableCell();
            TCFabricDetails.Text = "";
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

            TableCell TCProductionAvg = new TableCell();
            TCProductionAvg.Text = "";
            TCProductionAvg.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCProductionAvg);

            TableCell TCAvgMeanAvgAfterCutting = new TableCell();
            TCAvgMeanAvgAfterCutting.Text = " <br> <br>" + Math.Round(TotalFabric);
            TCAvgMeanAvgAfterCutting.CssClass = "CellStyleFooter";
            Tr.Cells.Add(TCAvgMeanAvgAfterCutting);

            TableCell TCFabricRequiredAsPerCutAvg = new TableCell();
            TCFabricRequiredAsPerCutAvg.Text = "";//  " <br> <br>" + Math.Round(FabReqCutAvg);
            TCFabricRequiredAsPerCutAvg.CssClass = "CellStyleFooterRight";
            Tr.Cells.Add(TCFabricRequiredAsPerCutAvg);

            //TableCell TCShippedQty = new TableCell();
            //TCShippedQty.Text = "";//  " <br> <br>" + Math.Round(FabReqCutAvg);
            //TCShippedQty.CssClass = "CellStyleFooterRight";
            //Tr.Cells.Add(TCShippedQty);

            Tblfabric.Rows.Add(Tr);

        }
        catch { }

    }
    #endregion
}