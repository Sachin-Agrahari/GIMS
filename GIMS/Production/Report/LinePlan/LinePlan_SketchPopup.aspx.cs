using CommonLogic;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Popup_LinePlan_SketchPopupStyle : System.Web.UI.Page
{
    CommanClass obj = new CommanClass();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            try
            {
                if (Session["LoginName"] != null)
                {
                    Permmision();
                }
                else
                {
                    string AppPort = ConfigurationManager.AppSettings["AppPort"].ToString();
                    Session["RedirectURL"] = AppPort + Request.RawUrl.ToString();
                    Response.Redirect("/LoginNew.aspx");
                }

                string strkey = string.Empty;
                string strCompcode = string.Empty;
                string strFDate = string.Empty;
                string strTDate = string.Empty;
                string strstyleNo = string.Empty;

                if (Request.QueryString["Key_number"] != null)
                    strkey = Request.QueryString["Key_number"].ToString();
                if (Request.QueryString["CompCode"] != null)
                    strCompcode = Request.QueryString["CompCode"].ToString();
                if (Request.QueryString["FDate"] != null)
                    strFDate = Request.QueryString["FDate"].ToString();
                if (Request.QueryString["TDate"] != null)
                    strTDate = Request.QueryString["TDate"].ToString();
                if (Request.QueryString["styleNo"] != null)
                    strstyleNo = Request.QueryString["styleNo"].ToString();
                ltrStyle.Text = "";

                string str2 = " Select * from VW_FR_SubStyle_WithCancel where Key_number in (select item from dbo.split('" + strkey + "',',')) ";
                DataTable DtStyle = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str2).Tables[0];

                string style = " <br /> ";
                int rowid = 1;
                foreach (DataRow dt in DtStyle.Rows)
                {
                    style += " <u><label id='lblStyle_" + rowid + "' style='font-size: small;color: blue;'  onClick='OpenLinkPop(" + rowid + ",1," + dt["StyleID"].ToString() + " );' >" + dt["StyleNo"].ToString() + "</label>  </u>";
                    style += " <br /> ";
                    style += " <br /> ";
                    rowid++;
                }
                ltrStyle.Text = style;

                lblFabricClouserDate.Text = DtStyle.Rows[0]["OCR_Fab_Date"].ToString();
                lblAccessoryClouserDate.Text = DtStyle.Rows[0]["OCR_acc_Date"].ToString();
                lblProductionClouserDate.Text = DtStyle.Rows[0]["OCR_Prod_Date"].ToString();
                lblIEClouserDate.Text = DtStyle.Rows[0]["ocr_Sewing_Date"].ToString();
                lblFinalClouserDate.Text = DtStyle.Rows[0]["OCR_Mail_Auto_date"].ToString();


                ltr_FabAcc.Text = "<Label ID='lblFabACC' style='font-size: small;color: blue;'  onClick='OpenPop(1);'  ><u>Style Fab Acc</u> </Label>";


                str2 = " sp_SelectSketchData '" + strCompcode.Trim() + "','" + strFDate + "','" + strTDate + "','" + strstyleNo.Trim() + "','" + strkey + "' ";
                DataTable Dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str2).Tables[0];

                HP_Compcode.Value = Dt.Rows[0]["P_CompCode"].ToString();

                lbl_Buyer.Text = Dt.Rows[0]["BuyerAlias"].ToString();
                lbl_Brand.Text = Dt.Rows[0]["Brand"].ToString();
                lbl_Description.Text = Dt.Rows[0]["long_description"].ToString()+" / " + Dt.Rows[0]["AGDesc"].ToString();
                
                lbl_OrderQty.Text = Dt.Rows[0]["TotalOrderQty"].ToString();
                lbl_UnshippedQty.Text = Convert.ToInt32(Dt.Rows[0]["UnShipped_Quantity"].ToString() == "" ? "0" : Dt.Rows[0]["UnShipped_Quantity"].ToString()) < 0 ? ("+" + Math.Abs(Convert.ToInt32(Dt.Rows[0]["UnShipped_Quantity"].ToString()))) : Dt.Rows[0]["UnShipped_Quantity"].ToString();
                lbl_ShipQty.Text = Dt.Rows[0]["Shipped_Quantity"].ToString() + " (" + DtStyle.Rows[0]["Final_Ship_Date"].ToString() + ")";
                lbl_CancelledQty.Text = Dt.Rows[0]["CancelledWithDate"].ToString();
                lbl_OrderDate.Text = Dt.Rows[0]["ORDER_DATE"].ToString();
                lbl_Permises.Text = Dt.Rows[0]["pREMISES"].ToString();
                lbl_StyleNo.Text = Dt.Rows[0]["StyleNo"].ToString(); //Request.QueryString["styleNo"].ToString();
                lbl_Key.Text = Dt.Rows[0]["Key_Number"].ToString();
                lbl_Merchant.Text = Dt.Rows[0]["MERCHANDISER"].ToString();
                lbl_Merchant.ToolTip = Dt.Rows[0]["MERCHANDISER_MAIL"].ToString();
                lbl_ProdMerchant.Text = Dt.Rows[0]["ProdMERCHANDISER"].ToString();
                lbl_ProdMerchant.ToolTip = Dt.Rows[0]["prodMerchandiser_MAIL"].ToString();
                lbl_CurrentPlanQty.Text = Request.QueryString["CurrentQty"].ToString();
                lbl_TotalPlanQty.Text = Dt.Rows[0]["TotalPlanQty"].ToString();
                lnkbtn_ProductionDays.Text = Dt.Rows[0]["ProdDays"].ToString();
                lbl_LineCost.Text = "32,000 /-";

                hdStyleID.Value = Dt.Rows[0]["StyleID"].ToString();
                hdBuyerID.Value = Dt.Rows[0]["BuyerID"].ToString();

                if (Dt.Rows[0]["ShippedStatus"].ToString() == "1" && lbl_BudgetingComparison.Visible == true)
                    lbl_BudgetingComparisonBooked.Visible = true;
                else
                    lbl_BudgetingComparisonBooked.Visible = false;

                //    lbl_FOB.Text = Dt.Rows[0]["FOB"].ToString();
                try
                {
                    string str = "  Select ' @ '+ cast(Per_MIN_Cost as varchar(5))+' eff' + ' " + (Dt.Rows[0]["Eff"].ToString() == "0" ? "'+ cast(FR_EFF as varchar(5)) " : Dt.Rows[0]["Eff"].ToString()) + " +' %' ,Per_MIN_Cost,FR_EFF       from Premises   where CompCode = '" + Dt.Rows[0]["CompCode"].ToString() + "' ";
                    DataTable dtSMV = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

                    lbl_SMV.Text = Dt.Rows[0]["SMV"].ToString() + dtSMV.Rows[0][0].ToString();
                    decimal a = 0;
                    try
                    {
                        a = ((Convert.ToDecimal(Dt.Rows[0]["SMV"].ToString()) * Convert.ToDecimal(dtSMV.Rows[0]["Per_MIN_Cost"])) / Convert.ToDecimal(dtSMV.Rows[0]["FR_EFF"])) * 100;
                    }
                    catch
                    {

                    }

                    lbl_PerPCSCostIE.Text = Math.Round(a).ToString() + " /-";
                }
                catch
                {
                }

                lbl_DelDate.Text = Dt.Rows[0]["DDate"].ToString();

                string DelDate = Dt.Rows[0]["DDate"].ToString().Replace("To", ",");
                string[] DelDt = DelDate.Split(',');
                string Del = "";
                if (Dt.Rows[0]["MaxPlanDate"].ToString() != null)
                {
                    try
                    {
                        DateTime MaxPlanDate = Convert.ToDateTime((Dt.Rows[0]["MaxPlanDate"].ToString()));
                        if (DelDt.Length > 1)
                        {
                            TimeSpan ts = MaxPlanDate - Convert.ToDateTime(DelDt[1].ToString());

                            if (ts.Days > 1)
                            {
                                //Del = DelDt[0].ToString() + " To <span Style='color:red'>" + DelDt[0] + "</span>";
                                lbl_PlanDate.Text = Dt.Rows[0]["MinPlanDate"].ToString() + " To <span Style='color:red'>" + Dt.Rows[0]["MaxPlanDate"].ToString() + "</span>";
                            }
                            else
                            {
                                //  Del = Dt.Rows[0]["DDate"].ToString();
                                lbl_PlanDate.Text = Dt.Rows[0]["MinPlanDate"].ToString() + " To " + Dt.Rows[0]["MaxPlanDate"].ToString();
                            }
                        }
                        else
                        {
                            TimeSpan ts = MaxPlanDate - Convert.ToDateTime(DelDt[0].ToString());

                            if (ts.Days > 1)
                            {
                                Del = "<span Style='color:red'>" + DelDt[0] + "</span>";
                                lbl_PlanDate.Text = Dt.Rows[0]["MinPlanDate"].ToString() + " To <span Style='color:red'>" + Dt.Rows[0]["MaxPlanDate"].ToString() + "</span>";
                            }
                            else
                            {
                                Del = Dt.Rows[0]["DDate"].ToString();
                                lbl_PlanDate.Text = Dt.Rows[0]["MinPlanDate"].ToString() + " To " + Dt.Rows[0]["MaxPlanDate"].ToString();
                            }
                        }
                    }
                    catch
                    {
                    }

                }


                // str2 = "  Select  ";
                //  str2 += "   (Select Count(distinct Req_no ) from Req_Acc where  QtyApproval IN ( 1 ,2 ,5 )	AND Isnull(Qty_Row_Lock, 0) = 1	and  Key_Number = '" + strkey + "') ReqAcc_Cnt,  ";
                //   str2 += "     (Select Count(distinct Req_no ) from Req_fab where isnull(QtyApproval, 0) = 7   	and  Key_Number = '" + strkey + "')  ReqFab_Cnt,  ";
                //  str2 += "   (Select Count(distinct po_no ) PO_Count from po_fab where Key_Number = '" + strkey + "' and RateApproval = 1) POFab_Cnt,  ";
                //  str2 += "   (Select Count(distinct Grn_no ) Grn_Count FROM grn_Nu_rq  WHERE  Key_Number = '" + strkey + "' and  ExtraQtyLock = 'Y' ) GrnFab_Cnt,  ";
                //  str2 += "   (Select Count(distinct po_no ) PO_Count from po_acc where Key_Number = '" + strkey + "' and RateApproval = 1 ) POAcc_Cnt,  ";
                // str2 += "   (Select Count(distinct Grn_no ) Grn_Count FROM grna_Nu_RQ_nu  WHERE  Key_Number ='" + strkey + "' and  ExtraQtyLock = 'Y') GrnAcc_Cnt  ";

                str2 = " OL_SPGetCostDetail '" + strkey + "' ";

                DataTable DtCnt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str2).Tables[0];
                foreach (DataRow Row in DtCnt.Rows)
                {
                    if (Row["ReqAcc_Cnt"].ToString() != "0")
                        lbl_AccessoryReq_Approval.Text = lbl_AccessoryReq_Approval.Text + "  <span style='color:red'>(" + Row["ReqAcc_Cnt"].ToString() + ")</span> ";
                    if (Row["POAcc_Cnt"].ToString() != "0")
                        lbl_AccessoryPO_Approval.Text = lbl_AccessoryPO_Approval.Text + "  <span style='color:red'>( " + Row["POAcc_Cnt"].ToString() + " )</span> ";
                    if (Row["GrnAcc_Cnt"].ToString() != "0")
                        lbl_AccessoryGRN_Approval.Text = lbl_AccessoryGRN_Approval.Text + "  <span style='color:red'>(" + Row["GrnAcc_Cnt"].ToString() + ")</span> ";
                    if (Row["ReqFab_Cnt"].ToString() != "0")
                        lbl_FabricReq_Approval.Text = lbl_FabricReq_Approval.Text + "  <span style='color:red'>(" + Row["ReqFab_Cnt"].ToString() + ")</span> ";
                    if (Row["POFab_Cnt"].ToString() != "0")
                        lbl_FabricPO_Approval.Text = lbl_FabricPO_Approval.Text + "  <span style='color:red'>(" + Row["POFab_Cnt"].ToString() + ")</span> ";
                    if (Row["GrnFab_Cnt"].ToString() != "0")
                        lbl_FabricGRN_Approval.Text = lbl_FabricGRN_Approval.Text + "  <span style='color:red'>(" + Row["GrnFab_Cnt"].ToString() + ")</span> ";

                    lbl_EstimatedProdCost.Text = DtCnt.Rows[0]["TotalDayCost"].ToString();
                }

                try
                {
                    if (Dt.Rows[0]["ShippedStatus"].ToString() == "1")
                    {
                        str2 = " SP_OrderDetail '" + lbl_Key.Text + "',0 ";
                        DataTable DtOrderD = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str2).Tables[0];
                        foreach (DataRow Row in DtOrderD.Rows)
                        {
                            var NetProfit = Convert.ToSingle(Row["NetProfit"].ToString());
                           // var SaleC = Convert.ToSingle(Row["SaleC"].ToString());
                            if (NetProfit < 0)
                                lbl_ProfitLoss.Text = " <span Style='color:red'>" + Row["NetProfit"].ToString() + "(" + Row["SaleC"].ToString() + ")%</span>";
                            else
                                lbl_ProfitLoss.Text = " <span Style='color:Green'>" + Row["NetProfit"].ToString() + "(" + Row["SaleC"].ToString() + ")%</span>";
                        }
                    }
                    // lbl_EstimatedProdCost.Text = Math.Round(Convert.ToDecimal(((Convert.ToDouble(Dt.Rows[0]["ProdDays"].ToString()) * 32000) / Convert.ToDouble(lbl_OrderQty.Text))), 2).ToString() + " /-";

                    lbl_EstimatedCostIE.Text = Dt.Rows[0]["BUD_IE_Target"].ToString();
                }
                catch
                {
                }

                if (Dt.Rows[0]["SpecSheetID"].ToString() != null && Dt.Rows[0]["SpecSheetID"].ToString() != "")
                {
                    img_Sketch2.ImageUrl = "/ImageGenerator/getBOMimg2.aspx?Key_number=" + lbl_Key.Text + "&Style=" + hdStyleID.Value + "&Default=1";
                    img_Sketch.ImageUrl = "../../../ImageGenerator/getBOMimgBoth.aspx?id=" + Dt.Rows[0]["SpecSheetID"].ToString() + "";
                }
                else
                {
                    img_Sketch.ImageUrl = "~/images/NoImageAvailable.jpg";
                }
            }
            catch
            {
            }


        }
    }
    void Permmision()
    {
        GGWebService WService = new GGWebService();
        DataTable dt = new DataTable();
        dt = WService.GetPermissions("STYLEDETAIL", Session["LoginName"].ToString());

        DataView Dv = dt.DefaultView;

        Dv.RowFilter = " PermissionName = 'BUDGETINGSUMMARY' ";
        if (Dv.Count != 0)
        {
            //  lbl_LinePlan.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'BUDGETING' ";
        if (Dv.Count != 0)
        {
            lbl_Budgeting.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'BUDGETINGCOMPARISON' ";
        if (Dv.Count != 0)
        {
            lbl_BudgetingComparison.Visible = true;
            lbl_BudgetingComparisonBooked.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'BOM' ";
        if (Dv.Count != 0)
        {
            lbl_BOM.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'TNA' ";
        if (Dv.Count != 0)
        {
            lbl_TNAActivity.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'MR' ";
        if (Dv.Count != 0)
        {
            lbl_MerchantReport.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'LINEPLAN' ";
        if (Dv.Count != 0)
        {
            //  lbl_LinePlanEntry.Visible = true;
            // lbl_LinePlan.Visible = true;
            LblLinePlan.Visible = true;

        }
        Dv.RowFilter = " PermissionName = 'PLANACTUAL' ";
        if (Dv.Count != 0)
        {
            lbl_LinePlanReport.Visible = true;
            lbl_PlanActual.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'OBDOWNLOAD' ";
        if (Dv.Count != 0)
        {
            lbl_OBDwld.Visible = true;
        }
        Dv.RowFilter = " PermissionName = 'FINALFABRIC' ";
        if (Dv.Count != 0)
        {

            lbl_FabStatus.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'BUYER' ";
        if (Dv.Count != 0)
        {

            LblBuyer.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'FABSUMMARY' ";
        if (Dv.Count != 0)
        {
            LblFabric.Visible = true;
            lbl_FabReqStatus.Visible = true;
            lbl_FabCost.Visible = true;
            lbl_FabDetail.Visible = true;
            lbl_FabSummary.Visible = true;
            lbl_FabProcessOrderSheet.Visible = true;
            lbl_FabProcessStock.Visible = true;
            lbl_Fabledger.Visible = true;
            lbl_YarnLedger.Visible = true;

            lbl_FabYarnPOStatus.Visible = true;
            lbl_FabProcessFlow.Visible = true;
            lbl_FabricLeftOver.Visible = true;

            lbl_ThreadCalculation.Visible = true;
            lblIE.Visible = true;
        }
        Dv.RowFilter = " PermissionName = 'ACCESSORY' ";
        if (Dv.Count != 0)
        {
            LblAccessory.Visible = true;
            lbl_AccSummary.Visible = true;
            lbl_AccDetail.Visible = true;
            LnkAccLeftOver.Visible = true;
            lbl_LeftOverReport.Visible = true;
        }


        Dv.RowFilter = " PermissionName = 'PRODUCTIONSUMMARY' ";
        if (Dv.Count != 0)
        {
            lbl_ProductionSummary.Visible = true;
        }
        Dv.RowFilter = " PermissionName = 'COSTINGSUMMARY' ";
        if (Dv.Count != 0)
        {
            LblCosting.Visible = true;
            lbl_CostingSummary.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'COMPLETEDETAIL' ";
        if (Dv.Count != 0)
        {
            lbl_StyleDocument.Visible = true;
            LnkOrderHistory.Visible = true;
            LblOrder.Visible = true;
            lbl_OrderDetail.Visible = true;
            lbl_OrderSummary.Visible = true;
            lbl_FabricLiability_B.Visible = true;
            lbl_FabricLiability_M.Visible = true;
            lbl_AccessoryLiability_B.Visible = true;
            lbl_AccessoryLiability_M.Visible = true;

            lbl_FabVarianceCut.Visible = true;

            lbl_CompleteDetail.Visible = true;

            lbl_ShortShipDebit.Visible = true;

            lbl_SewingDetail.Visible = true;
            lbl_CostasPerIE.Visible = true;

            lbl_AccReqStatus.Visible = true;
            lblApproval.Visible = true;
            lbl_AccessoryReq_Approval.Visible = true;
            lbl_AccessoryPO_Approval.Visible = true;
            lbl_AccessoryGRN_Approval.Visible = true;
            lbl_AccessoryLiability_Approval.Visible = true;

            lbl_FabricReq_Approval.Visible = true;
            lbl_FabricPO_Approval.Visible = true;
            lbl_FabricGRN_Approval.Visible = true;
            lbl_BudgetingCostUpdation.Visible = true;
            lbl_LinePlanDashBoard.Visible = true;
            lbl_ProductionBalance.Visible = true;
            lbl_DailyStatus_Cutting.Visible = true;
            lbl_DailyStatus_Sewing.Visible = true;

            lbl_DailyStatus_Washing.Visible = true;
            lbl_DailyStatus_Finishing.Visible = true;
            lbl_DailyStatus_Packing.Visible = true;
            lbl_ProductionWIP.Visible = true;

            lbl_ProductionCostingEfficiency.Visible = true;
            lbl_DailyManpowerCostingIE.Visible = true;
            lbl_DailyDeptStyleSummary.Visible = true;

            lbl_ComparisonGraph.Visible = true;

            lblHistory.Visible = true;
            LnkAccBudHistory.Visible = true;
            LnkSewingCostHistory.Visible = true;
            LnkAccBOMHistory.Visible = true;
            LnkPOApprovalHistory.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'COMPLETEDETAILVIEW' ";
        if (Dv.Count != 0)
        {
            lbl_CompleteDetailHTML.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'LINE PLAN' ";
        if (Dv.Count != 0)
        {
            lbl_LinePlanReport.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'PlanActual' ";
        if (Dv.Count != 0)
        {
            lbl_PlanActual.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'COSTCOMPARISON' ";
        if (Dv.Count != 0)
        {
            LnkSEWINGCOSTCOMPARISONPre.Visible = true;
            LnkSEWINGCOSTCOMPARISONPost.Visible = true;
            // LnkOTSANALYSIS.Visible = true;
            //    LnkShipmentComparison.Visible = true;
            //  LnkProduceGraph.Visible = true;
            //  LnkPremisesGraph.Visible = true;
            //  LnkBuyerWise.Visible = true;
            // LnkPDMerchantWise.Visible = true;

            //  LnkUnshippedOrderPremises.Visible = true;
            //   LnkUnshippedOrderBuyerWise.Visible = true;
            //  LnkUnshippedOrderPDMerchant.Visible = true;

            //     LnkShortShippedPREMISESGRAPH.Visible = true;
            //     LnkshortShippedBuyerWise.Visible = true;
            //     LnkShortshippedPDmerchant.Visible = true;
            //    LnkFabricAnalysis.Visible = true;
            //   LnkCOSTANALYSIS.Visible = true;
            //   LnkACCESSORYGRNANALYSIS.Visible = true;

            //   LnkCutToshipAnalysisQUANTITY.Visible = true;
            //   LnkCuttoship.Visible = true;
            //   LnkCuttoshipePer.Visible = true;
            LnkBudvsActual.Visible = true;
            LnkProdBudvsActual.Visible = true;

            LbCostcomparison.Visible = true;
            LbCostcomparison1.Visible = true;
            //    LbCostcomparison2.Visible = true;
            //   LbCostcomparison3.Visible = true;
            // LbCostcomparison4.Visible = true;
            //   LbCostcomparison5.Visible = true;
            //   LbCostcomparison6.Visible = true;
            //  LbCostcomparison7.Visible = true;
            ddl_Sales_Graph.Visible = true;
            ddl_Unshipped_Order.Visible = true;
            ddl_ANALYSIS_GRAPH.Visible = true;
            ddl_SHORT_SHIPPED.Visible = true;
            ddl_BETWEEN_ANALYSIS.Visible = true;
            ddl_CUT_TO_SHIP_ANALYSIS.Visible = true;
        }
    }
    protected void lbl_DailyStatus_Cutting_Click(object sender, EventArgs e)
    {
        string url = "/Reports/ProductionViewer.aspx?ReportType=2&PopupEnable=1";
        string s = "window.open('" + url + "', 'popup_window ', 'width=1000,height=600,left=50,top=80,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }
    protected void lbl_DailyStatus_Sewing_Click(object sender, EventArgs e)
    {
        string url = "/Reports/DailyProduction_Report.aspx?PopupEnable=1";
        string s = "window.open('" + url + "', 'popup_window ', 'width=1000,height=600,left=50,top=80,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }
    protected void lbl_DailyStatus_Washing_Click(object sender, EventArgs e)
    {
        string url = "/Reports/ProductionViewer.aspx?ReportType=1&PopupEnable=1";
        string s = "window.open('" + url + "', 'popup_window ', 'width=1000,height=600,left=50,top=80,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }
    protected void lbl_DailyStatus_Finishing_Click(object sender, EventArgs e)
    {
        string url = "/Reports/ProductionViewer.aspx?ReportType=0&PopupEnable=1";
        string s = "window.open('" + url + "', 'popup_window ', 'width=1000,height=600,left=50,top=80,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }
    protected void lbl_DailyStatus_Packing_Click(object sender, EventArgs e)
    {
        string url = "/Reports/ProductionViewer.aspx?ReportType=7&PopupEnable=1";
        string s = "window.open('" + url + "', 'popup_window ', 'width=1000,height=600,left=50,top=80,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }
    protected void lbl_ProductionWIP_Click(object sender, EventArgs e)
    {
        string url = "/Production/Report/ProductionWIP/ProductionWIP.aspx?PopupEnable=1";
        string s = "window.open('" + url + "', 'popup_window ', 'width=1000,height=600,left=50,top=80,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }
    protected void lnkbtn_ProductionDays_Click(object sender, EventArgs e)
    {
        string url = "DefaultPopup.aspx?StyleNo=" + lbl_StyleNo.Text.Trim() + "";
        string s = "window.open('" + url + "', 'popup_window ', 'width=1200,height=650,left=50,top=80,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }
    protected void lbl_FabDetail_Click(object sender, EventArgs e)
    {
        string Key = lbl_Key.Text;// GetKeyNumber();
        Session["KeyNumbers"] = Key;
        string url = "../../../TandAapproval/POStatusPopUp.aspx?KeyNumber=" + Key + "&Type=F";
        string s = "window.open('" + url + "', 'ShippedProductionSummaryFab', 'width=1350,height=700,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_FabReqStatus_Click(object sender, EventArgs e)
    {
        string Key = lbl_Key.Text;// GetKeyNumber();
        Session["KeyNumbers"] = Key;
        string url = "/TandAapproval/Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + Key + "&MatId=&Colorid=0&Print=0&Size=0&AccType=&Type=F&Quality=0&Process=&Import=&Units=&Reorder=0";
        string s = "window.open('" + url + "', 'ShippedProductionSummaryFab', 'width=1350,height=700,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_FabCost_Click(object sender, EventArgs e)
    {
        string Key = lbl_Key.Text;// GetKeyNumber();
        Session["KeyNumbers"] = Key;
        string url = "/TandAapproval/FabricPop.aspx?Key=" + Key + "&Key1=F";
        string s = "window.open('" + url + "', 'ShippedProductionSummaryFab', 'width=700,height=500,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_FabSummary_Click(object sender, EventArgs e)
    {
        string Key = lbl_Key.Text;// GetKeyNumber();
        Session["KeyNumbers"] = Key;
        string url = "/TandAapproval/FabricSummary.aspx?KeyNo=" + Key + "&MatType=F";
        string s = "window.open('" + url + "', 'ShippedProductionSummaryFab', 'width=700,height=500,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_FabProcessOrderSheet_Click(object sender, EventArgs e)
    {
        string Key = lbl_Key.Text;// GetKeyNumber();
        Session["KeyNumbers"] = Key;
        string url = "/Reports/Inventory_Report.aspx?Mattype=F&OrderNo=PL20-41116&Compcode=GG225&ReportNo=3&FabricType=0&ReportType=0&RepDetailSummary=0&Seprate=0&KeyNo=" + Key + "";
        string s = "window.open('" + url + "', 'ShippedProductionSummaryFab', 'width=700,height=500,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lnkbtn_StyleLink_Click(object sender, EventArgs e)
    {
        string Key = lbl_Key.Text;// GetKeyNumber();
        Session["KeyNumbers"] = Key;
        string url = "/ExportOrder/Report/Export_Order_Report/StyleOrder.aspx?Style=" + hdStyleID.Value;
        string s = "window.open('" + url + "', 'ShippedProductionSummaryFab', 'width=700,height=500,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }

    protected void lbl_AccReqStatus_Click(object sender, EventArgs e)
    {
        string Key = lbl_Key.Text;// GetKeyNumber();
        Session["KeyNumbers"] = Key;
        string url = "/TandAapproval/Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + Key + "&MatId=&Colorid=0&Print=0&Size=0&AccType=&Type=A&Quality=0&Process=0&Import=&Units=&Reorder=0";
        string s = "window.open('" + url + "', 'ShippedProductionSummaryAcc', 'width=1380,height=700,left=5,top=50,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_AccDetail_Click(object sender, EventArgs e)
    {
        string Key = lbl_Key.Text;// GetKeyNumber();
        Session["KeyNumbers"] = Key;
        string url = "../../../TandAapproval/Popup/ShippedProductionSummary.aspx?KeyNumber=" + Key + "&Type=A";
        string s = "window.open('" + url + "', 'ShippedProductionSummaryAcc', 'width=1380,height=700,left=5,top=50,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_AccSummary_Click(object sender, EventArgs e)
    {
        string Key = lbl_Key.Text;// GetKeyNumber();
        Session["KeyNumbers"] = Key;
        // string url = "/TandAapproval/FabricSummary.aspx?KeyNo=" + Key + "&MatType=A";
        string url = "/TandAapproval/FabricPop.aspx?Key=" + Key + "&Key1=A";
        string s = "window.open('" + url + "', 'ShippedProductionSummaryFab', 'width=700,height=500,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_CostingSummary_Click(object sender, EventArgs e)
    {
        string Key = lbl_Key.Text;// GetKeyNumber();
        Session["KeyNumbers"] = lbl_Key.Text;
        string url = "../../../TandAapproval/StyleCostPrint.aspx?HeadData=1&Key=" + Key + "&KeyVisibility=1";
        string s = "window.open('" + url + "', 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop up", s, true);
    }
    protected void lbl_CompleteDetail_Click(object sender, EventArgs e)
    {
        string Key = lbl_Key.Text;// GetKeyNumber();
        Session["KeyNumbers"] = Key;
        string url = "../../../TandAapproval/ShippedDetails.aspx?left=0&Key_number=" + Key + "";
        string s = "window.open('" + url + "', 'popup_CompleteDetails', 'width=1380,height=730,left=30,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_ShortShipDebit_Click(object sender, EventArgs e)
    {
        string Key = lbl_Key.Text;// GetKeyNumber();
        Session["KeyNumbers"] = Key;
        string url = "/ExportOrder/UpDation/ShippedRemarksUpdation/RemarkUpdation.aspx?KeyNo=" + Key + "&RemarkType=1";
        string s = "window.open('" + url + "', 'popup_ShippedRemarks', 'width=1200,height=600,left=30,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }

    protected void lbl_CompleteDetailHTML_Click(object sender, EventArgs e)
    {
        // string Key = GetKeyNumber();
        Session["KeyNumbers"] = lbl_Key.Text;
        string url = "../../../TandAapproval/Popup/ShippedDetailsNew.aspx?left=0&Key_number=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'popup_windowShippedDetailsHTML', 'width=1380,height=730,left=30,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }

    protected void lbl_FabVarianceCut_Click(object sender, EventArgs e)
    {
        // string Key = GetKeyNumber();
        Session["KeyNumbers"] = lbl_Key.Text;
        string url = "/ExportOrder/Report/AvgVariance/VarianceRemark.aspx?KeyNo=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'popup_windowShippedDetailsHTML', 'width=1380,height=730,left=30,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }

    protected void lbl_TNAActivity_Click(object sender, EventArgs e)
    {
        string Key = lbl_Key.Text;// GetKeyNumber();
        Session["KeyNumbers"] = Key;
        string url = "../../../TandAapproval/TnAStatusPopup.aspx?key_Number=" + Key + "";
        string s = "window.open('" + url + "', 'popup_windowTNAA', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    public string GetKeyNumber()
    {
        string Key = "";
        try
        {
            string str = "SELECT SUBSTRING((SELECT ',' + CAST(KEY_NUMBER AS VARCHAR) FROM Export_Order WHERE style=(Select id from Style where STYLENO='" + lbl_StyleNo.Text + "') AND KEY_NUMBER not like 'SO%' AND KEY_NUMBER not like 'JO%' FOR XML PATH('')), 2,10000) AS Key_Number";
            Key = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        }
        catch
        {
        }
        return Key;
    }
    protected void lbl_MerchantReport_Click(object sender, EventArgs e)
    {
        string url = "../../../TandAapproval/Popup/MerchantPopup.aspx?KeyNumber=" + lbl_Key.Text + "&ControlType=0";
        string s = "window.open('" + url + "', 'popup_MR', 'width=1520,height=700,left=20,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_ShipQtyClick(object sender, EventArgs e)
    {
        //string url = "../LinePlan/DefaultPopup.aspx?StyleNo=" + lbl_StyleNo.Text.Trim() + "";

        string url = "/TandAapproval/PopUp/OtherDetail.aspx?Key_Number=" + lbl_Key.Text + "&Department=DISCOUNT";
        string s = "window.open('" + url + "', 'PopupLinePlan', 'width=1100,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_LinePlan_Click(object sender, EventArgs e)
    {
        string url = "../LinePlan/LinePlanTransfer.aspx?KeyNumber=" + lbl_Key.Text.Trim() + "";
        string s = "window.open('" + url + "', 'PopupLinePlan', 'width=1100,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_OBDwld_Click(object sender, EventArgs e)
    {
        string url = "../OperationBreakDownReport/DefaultPopup.aspx?Buyer=&Style=&Key_number=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1400,height=800,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);

    }

    protected void lbl_ThreadCalculationClick(object sender, EventArgs e)
    {
        string url = "/ExportOrder/Entry/Thread_Calculation/Report.aspx?BuyerID=&StyleID=&KeyNumber=" + lbl_Key.Text + "&SampleStage=&Size=&ThreadType=";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1400,height=800,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);

    }

    protected void lbl_OBEntry_Click(object sender, EventArgs e)
    {
        var compcode = "";
        var str = " Select top 1 compcode from TALinePlanMaster where STYLE =" + hdStyleID.Value + " and buyer =" + hdBuyerID.Value + " ";
        DataTable Dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (Dt.Rows.Count > 0)
        {
            compcode = Dt.Rows[0][0].ToString();
        }

        string url = "/ExportOrder/Entry/OperationBreak/OperationBreak.aspx?PopupEnable=1&Buyer=" + hdBuyerID.Value + "&Style="
            + hdStyleID.Value + "&Key_number=" + lbl_Key.Text + "&compcode=" + compcode + "";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1400,height=800,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_BudgetingCostUpdation_Click(object sender, EventArgs e)
    {
        string url = "/Merchandising/SMVUpdationNew.aspx?PopupEnable=1&Buyer=" + hdBuyerID.Value + "&Key_number=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1400,height=800,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_OrderDetail_Click(object sender, EventArgs e)
    {
        string url = "/ExportOrder/Report/OrderSummarySheet/OrderSummarySheet.aspx?Key_Number=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1400,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_OrderSummary_Click(object sender, EventArgs e)
    {
        string url = "/Reports/ReportGetData.aspx?KeyNo=" + lbl_Key.Text + "&ReportName=BuyerOrder";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1400,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_FabricLiability_B_Click(object sender, EventArgs e)
    {
        string url = "/ExportOrder/Report/BuyerLibReport/Default.aspx?MatType=F&Lib_Type=Buyer&KeyNo=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1000,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_AccessoryReq_Approval_Click(object sender, EventArgs e)
    {
        string url = "/ExportOrder/UpDation/AccessoryRequisitionApproval/AccessoryRequisitionApproval.aspx?PopupEnable=1&KeyNo=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_FabricReq_Approval_Click(object sender, EventArgs e)
    {
        string url = "/ExportOrder/UpDation/FabricReqApproval/FabReqApproval.aspx?PopupEnable=1&KeyNo=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_AccessoryGRN_Approval_Click(object sender, EventArgs e)
    {
        string url = "/ExportOrder/Entry/Approval/Grn_Approval.aspx?PopupEnable=1&ReportType=3&KeyNo=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void LnkFabBudHistory_Click(object sender, EventArgs e)
    {
        string url = "/ExportOrder/Report/History/BudHistory.aspx?KeyNo=" + lbl_Key.Text + "&MatType=F";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void LnkAccBudHistory_Click(object sender, EventArgs e)
    {
        string url = "/ExportOrder/Report/History/BudHistory.aspx?KeyNo=" + lbl_Key.Text + "&MatType=A";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void LnkSewingCostHistory_Click(object sender, EventArgs e)
    {
        string url = "/ExportOrder/Report/History/CostComparisionHistory.aspx?KeyNo=" + lbl_Key.Text + "&MatType=A";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void LnkAccBOMHistory_Click(object sender, EventArgs e)
    {
        string url = "/ExportOrder/Report/History/BOMHistory.aspx?KeyNo=" + lbl_Key.Text + "&MatType=A";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void LnkPOApprovalHistory_Click(object sender, EventArgs e)
    {
        string url = "/ExportOrder/Report/History/PoApprovalHistory.aspx?KeyNo=" + lbl_Key.Text + "&MatType=A";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }

    protected void LnkOrderHistory_Click(object sender, EventArgs e)
    {
        string url = "/ExportOrder/Report/BuyerOrder_Report/OrderHistory.aspx?KeyNumber=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1000,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }

    protected void lbl_FabricGRN_Approval_Click(object sender, EventArgs e)
    {
        string url = "/ExportOrder/Entry/Approval/Grn_Approval.aspx?PopupEnable=1&ReportType=4&KeyNo=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }

    protected void lbl_AccessoryLiability_Approval_Click(object sender, EventArgs e)
    {
        string url = "/ExportOrder/Entry/Approval/Grn_Approval.aspx?ReportType=13&KeyNo=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_AccessoryPO_Approval_Click(object sender, EventArgs e)
    {
        string url = "/ExportOrder/Entry/Approval/Grn_Approval.aspx?PopupEnable=1&ReportType=11&KeyNo=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_FabricPO_Approval_Click(object sender, EventArgs e)
    {
        string url = "/ExportOrder/Entry/Approval/Grn_Approval.aspx?PopupEnable=1&ReportType=12&KeyNo=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_FabricLiability_M_Click(object sender, EventArgs e)
    {
        string url = "/ExportOrder/Report/BuyerLibReport/Default.aspx?MatType=F&Lib_Type=Merchant&KeyNo=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1400,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_AccessoryLiability_B_Click(object sender, EventArgs e)
    {
        string url = "/ExportOrder/Report/BuyerLibReport/Default.aspx?MatType=A&Lib_Type=Buyer&KeyNo=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1400,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_AccessoryLiability_M_Click(object sender, EventArgs e)
    {
        string url = "/ExportOrder/Report/BuyerLibReport/Default.aspx?MatType=A&Lib_Type=Merchant&KeyNo=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'popup_windowBO', 'width=1400,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_ProductionDPR_Click(object sender, EventArgs e)
    {

    }
    protected void lbl_FabStatus_Click(object sender, EventArgs e)
    {
        string url = "../../../ShippedOrders/Report/Fab_Sum_Before_Cut/FabricComplete.aspx?Key_Number=" + lbl_Key.Text + "";
        // string url = "../../../ShippedOrders/Report/Fab_Sum_After_Cut/Fab_SumAfterCutting.aspx?Key_Number=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'popup_FinalFabric', 'width=1200,height=800,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }

    protected void lbl_Fab_Consumption_Sheet_Click(object sender, EventArgs e)
    {
        string url = "/Reports/ReportGetData.aspx?ReportName=ConsumptionSheet&key_number=" + lbl_Key.Text + "";
        // string url = "../../../ShippedOrders/Report/Fab_Sum_After_Cut/Fab_SumAfterCutting.aspx?Key_Number=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'popup_FinalFabric', 'width=1200,height=800,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }

    protected void lbl_LeftOverReport_Click(object sender, EventArgs e)
    {
        string url = "/Reports/ProductionViewer.aspx?ReportType=13&DirectkeyNo=" + lbl_Key.Text + "&ChangeMasterPage=true";
        string s = "window.open('" + url + "', 'popup_FinalFabric', 'width=1200,height=800,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }

    protected void lbl_ProductionSummary_Click(object sender, EventArgs e)
    {
        string url = "../ProductionDetails/DefaultPopup.aspx?Key=" + lbl_Key.Text + "&Key1=P&Buyer=" + lbl_StyleNo.Text.Trim() + "";
        string s = "window.open('" + url + "', 'popup_FinalFabric', 'width=600,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_SewingDetail_Click(object sender, EventArgs e)
    {
        string url = "/Production/Report/ProductionDetails_IE/DefaultPopup.aspx?UserControlID=1&Key_Number=" + lbl_Key.Text + "&Department=Sewing&IE=1&Buyer=&ItemDesc=TEST&Fabric=0&CostShow=0&Detail=";
        string s = "window.open('" + url + "', 'popup_FinalFabric', 'width=600,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_CostasPerIE_Click(object sender, EventArgs e)
    {
        string url = "CostasPerPlan.aspx?UserControlID=1&Key_Number=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'popup_FinalFabric', 'width=400,height=300,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }

    protected void lbl_Budgeting_Click(object sender, EventArgs e)
    {
        string url = "../../../ExportOrder/Report/Budgeting/DefaultPopup.aspx?Report=1&Key_Number=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'popup_Budgeting', 'width=1400,height=800,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_BudgetingComparison_Click(object sender, EventArgs e)
    {
        var shipped = "0";
        if (lbl_BudgetingComparisonBooked.Visible == true)
            shipped = "1";

        string url = "../../../ExportOrder/Report/Budgeting/BudgetComparison.aspx?KeyNumber=" + lbl_Key.Text + "&NReport=1&shipped=" + shipped;
        string s = "window.open('" + url + "', 'popup_Budgeting', 'width=1000,height=800,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_BudgetingComparisonBooked_Click(object sender, EventArgs e)
    {


        string url = "../../../ExportOrder/Report/Budgeting/BudgetComparison.aspx?KeyNumber=" + lbl_Key.Text + "&NReport=1&Booked=1";
        string s = "window.open('" + url + "', 'popup_Budgeting', 'width=1000,height=800,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }

    protected void lbl_BOM_Click(object sender, EventArgs e)
    {
        //string url = "../../../ExportOrder/Entry/BOM/Fabric/Default/Fabric_Default.aspx?RepType=1&Key_Number=" + lbl_Key.Text + "&StyleNo=" + lbl_StyleNo.Text.Trim() + "";
        string url = "/ExportOrder/Entry/BOM/Fabric/Default/Fabric_Default_New.aspx?Key_Number=" + lbl_Key.Text + "&BuyerId=0&RepType=1&StyleId=0";
        string s = "window.open('" + url + "', 'popup_Budgeting', 'width=1000,height=600,left=40,top=80,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }

    protected void lbl_StyleDocument_Click(object sender, EventArgs e)
    {
        string url = "/UploadDocument/UploadDocNew.aspx?KeyNo=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'popup_Budgeting', 'width=1000,height=600,left=40,top=80,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_ProductionDetail_Click(object sender, EventArgs e)
    {
        string url = "../LinePlan/DefaultPopup.aspx?ActProd=1&StyleNo=" + lbl_StyleNo.Text.Trim() + "";
        string s = "window.open('" + url + "', 'PopupLineProduction', 'width=1100,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_PlanActual_Click(object sender, EventArgs e)
    {
        string url = "../LinePlan//LinePlanVSAct_Popup.aspx?KeyNo=" + lbl_Key.Text + "&PopupEnable=1";
        string s = "window.open('" + url + "', 'PopupLineProduction', 'width=1100,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_LinePlanEntry_Click(object sender, EventArgs e)
    {
        string url = "../LinePlan/old/LinePlanEdit.aspx?KeyNumber=" + lbl_Key.Text.Trim() + "";
        string s = "window.open('" + url + "', 'PopupLinePlan', 'width=1100,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_LinePlanReport_Click(object sender, EventArgs e)
    {
        string url = "../LinePlan/DefaultPopup.aspx?StyleNo=" + lbl_StyleNo.Text.Trim() + "";
        string s = "window.open('" + url + "', 'PopupLineProduction', 'width=1100,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_LinePlanGIMS_Click(object sender, EventArgs e)
    {
        string url = "../LinePlan/LinePlanEdit.aspx?KeyNumber=" + lbl_Key.Text.Trim() + "";
        string s = "window.open('" + url + "', 'PopupLinePlan', 'width=1100,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_LinePlanDashBoard_Click(object sender, EventArgs e)
    {
        string url = "/Production/Report/LinePlan/LinePlanDateWise_Master.aspx?PopupEnable=1";
        string s = "window.open('" + url + "', 'PopupLinePlan', 'width=1100,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_ProductionBalance_Click(object sender, EventArgs e)
    {
        string url = "/Reports/ProductionViewer.aspx?ReportType=22&PopupEnable=1&DirectkeyNo=" + lbl_Key.Text.Trim() + "";
        string s = "window.open('" + url + "', 'PopupLinePlan', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_ProductionCostingEfficiency_Click(object sender, EventArgs e)
    {
        string url = "/Production/Report/Costing_And_Eff_Percentage/Default.aspx?PopupEnable=1";
        string s = "window.open('" + url + "', 'PopupLinePlan', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_DailyManpowerCostingIE_Click(object sender, EventArgs e)
    {
        string url = "/Production/Report/IE_Manpower_Costing/Default.aspx?PopupEnable=1";
        string s = "window.open('" + url + "', 'PopupLinePlan', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_DailyDeptStyleSummary_Click(object sender, EventArgs e)
    {
        string url = "/Production/Report/StyleWise_Costing/Default.aspx?PopupEnable=1";
        string s = "window.open('" + url + "', 'PopupLinePlan', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_FabProcessStock_Click(object sender, EventArgs e)
    {
        string url = "/ExportOrder/Report/Fabric_Yarn_Ledger/Fabric_Summary.aspx?ChangeMasterPage=true&Key_Number=" + lbl_Key.Text.Trim() + "";
        string s = "window.open('" + url + "', 'PopupLinePlan', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_Fabledger_Click(object sender, EventArgs e)
    {
        var fromDate = Date.GetFinancialYearFromDate(lbl_OrderDate.Text).ToString("dd-MMM-yyyy");
        string url = "/ExportOrder/Report/FabricStock_Ledger/ProcessStock_Ledger.aspx?ChangeMasterPage=true&Key_Number=" + lbl_Key.Text.Trim() + "&Fdate=" + fromDate;
        string s = "window.open('" + url + "', 'PopupLinePlan', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_YarnLedger_Click(object sender, EventArgs e)
    {
        string url = "/ExportOrder/Report/Fabric_Yarn_Ledger/Yarn_Summary.aspx?ChangeMasterPage=true&Key_Number=" + lbl_Key.Text.Trim() + "";
        string s = "window.open('" + url + "', 'PopupLinePlan', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);

    }
    protected void lbl_FabYarnPOStatus_Click(object sender, EventArgs e)
    {
        string url = "/Reports/ProductionViewer.aspx?ReportType=23&PopupEnable=1&DirectkeyNo=" + lbl_Key.Text.Trim() + "";
        string s = "window.open('" + url + "', 'PopupLinePlan', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void lbl_FabProcessFlow_Click(object sender, EventArgs e)
    {
        string url = "/ExportOrder/Entry/Requsition/Fabric/ProcessFlow.aspx?PopupEnable=1&KeyNo=" + lbl_Key.Text.Trim() + "";
        string s = "window.open('" + url + "', 'PopupLinePlan', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void img_Sketch_Click(object sender, ImageClickEventArgs e)
    {
        string url = img_Sketch.ImageUrl.ToString();
        string s = "window.open('" + url + "', 'PopupLinePlan', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void img_Sketch2_Click(object sender, ImageClickEventArgs e)
    {
        string url = img_Sketch2.ImageUrl.ToString();
        string s = "window.open('" + url + "', 'PopupLinePlanSketch2', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }

    protected void LnkSEWINGCOSTCOMPARISONPre_Click(object sender, EventArgs e)
    {
        string url = "/Production/Report/PreSewingCostComparison/Default.aspx?PopupEnable=1";
        string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }

    protected void LnkSEWINGCOSTCOMPARISONPost_Click(object sender, EventArgs e)
    {
        string url = "/Production/Report/PostSewingCostComparison/Default.aspx?PopupEnable=1";
        string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    //protected void LnkOTSANALYSIS_Click(object sender, EventArgs e)
    //{
    //    string url = "/ShippedOrders/Graph/SalesGraph/Default.aspx?Mode=Shipment&PopupEnable=1";
    //    string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    //}
    //protected void LnkShipmentComparison_Click(object sender, EventArgs e)
    //{
    //    string url = "/ShippedOrders/Graph/ShipmentComparision/Default.aspx?PopupEnable=1";
    //    string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    //}
    //protected void LnkProduceGraph_Click(object sender, EventArgs e)
    //{
    //    string url = "/ShippedOrders/Graph/Production/Default.aspx?Mode=PREMISESWISE&PopupEnable=1";
    //    string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    //}

    //protected void LnkPremisesGraph_Click(object sender, EventArgs e)
    //{
    //    string url = "/ShippedOrders/Graph/SalesGraph/Default.aspx?Mode=Premises&PopupEnable=1";
    //    string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    //}
    //protected void LnkBuyerWise_Click(object sender, EventArgs e)
    //{
    //    string url = "/ShippedOrders/Graph/SalesGraph/Default.aspx?Mode=Buyer&PopupEnable=1";
    //    string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    //}
    //protected void LnkPDMerchantWise_Click(object sender, EventArgs e)
    //{
    //    string url = "/ShippedOrders/Graph/SalesGraph/Default.aspx?Mode=PD&PopupEnable=1";
    //    string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    //}

    protected void LnkFabricAnalysis_Click(object sender, EventArgs e)
    {
        string url = "/ShippedOrders/Report/Analysis_Material/Default.aspx?PopupEnable=1";
        string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void LnkCOSTANALYSIS_Click(object sender, EventArgs e)
    {
        string url = "/ShippedOrders/Report/Analysis_Cost/CostAnalysis.aspx?PopupEnable=1";
        string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);

    }
    protected void lbl_ComparisonGraph_Click(object sender, EventArgs e)
    {
        string url = "/ShippedOrders/Graph/SalesGraph/Dashboard.aspx";
        string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);

    }
    protected void LnkACCESSORYGRNANALYSIS_Click(object sender, EventArgs e)
    {
        string url = "/Reports/ProductionViewer.aspx?ReportType=12&PopupEnable=1";
        string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void LnkProdBudvsActual_Click(object sender, EventArgs e)
    {
        string url = "/Reports/ProductionViewer.aspx?ReportType=11&PopupEnable=1&DirectkeyNo=" + lbl_Key.Text.Trim();
        string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void LnkBudvsActual_Click(object sender, EventArgs e)
    {
        string url = "/Reports/ProductionViewer.aspx?ReportType=24&PopupEnable=1&DirectkeyNo=" + lbl_Key.Text.Trim();
        string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }

    //protected void LnkUnshippedOrderPremises_Click(object sender, EventArgs e)
    //{
    //    string url = "/ShippedOrders/Graph/UnShippedOrders/Default.aspx?&Mode=&PopupEnable=1";
    //    string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    //}
    //protected void LnkUnshippedOrderBuyerWise_Click(object sender, EventArgs e)
    //{
    //    string url = "/ShippedOrders/Graph/UnShippedOrders/Default.aspx?&Mode=BUYERWISE&PopupEnable=1";
    //    string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    //}
    //protected void LnkUnshippedOrderPDMerchant_Click(object sender, EventArgs e)
    //{
    //    string url = "/ShippedOrders/Graph/UnShippedOrders_MerchantWise/Default.aspx?&Mode=MERCHANTWISE&PopupEnable=1";
    //    string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    //}

    ////protected void LnkShortShippedPREMISESGRAPH_Click(object sender, EventArgs e)
    ////{
    ////    string url = "/ShippedOrders/Graph/ShortShipped/Default.aspx?Mode=Premises&PopupEnable=1";
    ////    string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    ////    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    ////}
    //protected void LnkshortShippedBuyerWise_Click(object sender, EventArgs e)
    //{
    //    string url = "/ShippedOrders/Graph/ShortShipped/Default.aspx?Mode=Buyer&PopupEnable=1";
    //    string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    //}
    //protected void LnkShortshippedPDmerchant_Click(object sender, EventArgs e)
    //{
    //    string url = "/ShippedOrders/Graph/ShortShipped/Default.aspx?Mode=PD&PopupEnable=1";
    //    string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    //}
    //protected void LnkCutToshipAnalysisQUANTITY_Click(object sender, EventArgs e)
    //{
    //    string url = "/ShippedOrders/Report/Analysis_ShippWise/ShippAnalysis.aspx?PopupEnable=1";
    //    string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    //}
    //protected void LnkCuttoship_Click(object sender, EventArgs e)
    //{
    //    string url = "/ShippedOrders/Report/Analysis_OrderWise/OrderWiseAnalysis.aspx?PopupEnable=1";
    //    string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    //}
    //protected void LnkCuttoshipePer_Click(object sender, EventArgs e)
    //{
    //    string url = "/ShippedOrders/Report/Analysis_CutToShipPerWise/Analysis_PerWise.aspx?PopupEnable=1";
    //    string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    //}
    protected void LnkBuyerPerformance_Click(object sender, EventArgs e)
    {
        string url = "/TandAapproval/buyerwise-performance.aspx?ID=1&PopupEnable=1&Key_Number=" + lbl_Key.Text + "";
        string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);

    }
    protected void lbl_FabricLeftOver_Click(object sender, EventArgs e)
    {
        // string url = "/TandAapproval/FabricDetails.aspx?UserControlID=1&KeyNumber=" + lbl_Key.Text + "&PrintID=&ColorID=&MaterialID=&Type=3&MatType=A";
        // string url = "/TandAapproval/FabricDetails.aspx?UserControlID=1&KeyNumber=" + lbl_Key.Text + "&Compcode=&PrintID=&ColorID=&MaterialID=&Type=1&MatType=F";
        // string url = "/TandAapproval/FabricDetails.aspx?UserControlID=1&KeyNumber=" + lbl_Key.Text + "&Compcode=" + HP_Compcode.Value + "&PrintID=&ColorID=&MaterialID=&Type=1&MatType=F";
        string url = "/TandAapproval/FabricDetails.aspx?UserControlID=1&KeyNumber=" + lbl_Key.Text + "&Compcode=GG239&PrintID=&ColorID=&MaterialID=&Type=1&MatType=F";
        string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
    protected void LnkAccLeftOver_Click(object sender, EventArgs e)
    {
        //  string url = "/TandAapproval/FabricDetails.aspx?UserControlID=1&KeyNumber=" + lbl_Key.Text + "&PrintID=&ColorID=&MaterialID=&Type=3&MatType=A";
        // string url = "/TandAapproval/FabricDetails.aspx?UserControlID=1&KeyNumber=" + lbl_Key.Text + "&Compcode=GG389&MatType=F&PrintID=&ColorID=&MaterialID=&Type=2&AccID=";

        string url = "/TandAapproval/FabricDetails.aspx?UserControlID=1&KeyNumber=" + lbl_Key.Text + "&Compcode=GG239&MatType=F&PrintID=&ColorID=&MaterialID=&Type=2&AccID=";

        string s = "window.open('" + url + "', 'PopupSEWINGCOSTCOMPARISON', 'width=500,height=500,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
    }
}