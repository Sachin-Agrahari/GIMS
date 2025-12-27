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
using Microsoft.ApplicationBlocks.Data;
using System.Web.Util;
using System.Data.SqlClient;
using System.Drawing;
using Telerik.Web.UI;
using System.Reflection;

public partial class TandAapproval_StyleCostPrintCTRL : System.Web.UI.UserControl
{
    public string UI;
    public int count = 0;
    string kkk = string.Empty;
    DataTable dtGrph;
    public Globle GBmethod = new Globle();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            BindCostingKey(Key_Number.Value);
    }
    public void BindCostingKey(String KeyNo)
    {
        Key_Number.Value = KeyNo;
        BindCosting();
    }

    public void BindCosting()
    {
        try
        {
            DataTable dt = new DataTable();
            string strSelect = string.Empty;
            string str = string.Empty;
            string strPre = string.Empty;
            string SetPre = string.Empty;
            string SetDes = string.Empty;
            //str = "Select   BS.Key_Number,Pty_mt.Alias BuyerAlias,Brand.Brand,Style.StyleNo,Export_Order_Detail.long_description,Brand.Brand+','+StyleNo KeyValue,Sum(First_Quantity) Quantity, ";
            //str += " case when Min(Style_Size_Delivery.First_Delivery_Date) = Max(Style_Size_Delivery.First_Delivery_Date)  ";
            //str += " then convert(varchar(20),Min(Style_Size_Delivery.First_Delivery_Date),6) else convert(varchar(20),Min(Style_Size_Delivery.First_Delivery_Date),6) +' To ' + ";
            //str += " convert(varchar(20),Max(Style_Size_Delivery.First_Delivery_Date),6) end DDate, ";
            //str += " Sum(Shipped_Quantity) Shipped_Quantity,Style_Size_Delivery.CompCode,Style_Size_Delivery.pREMISES  ,style_specsheet.id as SpecSheetID,  FabricBudgeted,FabricAllocate, isnull(FabricActual,0)FabricActual ,isnull(FabricPerRate,0) FabricPerRate,AccessoryBudgeted,AccessoryAllocate, isnull(AccessoryActual,0) AccessoryActual , isnull(AccessoryRate,0) AccessoryRate,ProductionBudgeted,Currency_Type, ";
            //str += " ProductionAllocate, isnull(ProductionActual,0) ProductionActual, isnull(ProductionRate,0) ProductionRate,OtherBudgeted,OtherAllocate, isnull(OtherActual,0) OtherActual,isnull(OtherRate,0) OtherRate,OrderQty,CuttingQty,ShippedQty,Avg_Rate,ECurr_Conv,FabricBPer ,FabricAlPer ,AccBPer ,AccAlPer ,ProdBPer ,ProdAlPer ,OtherBPer ,OtherAlPer  ";
            //str += " ,isnull(FabricBudgeted,0) + isnull(AccessoryBudgeted,0) + isnull(ProductionBudgeted,0) + isnull(OtherBudgeted,0) TBudgeted ,isnull(FabricBPer,0)  +isnull(AccBPer,0)  +isnull(ProdBPer ,0) +isnull(OtherBPer ,0) TBudgetPer,isnull(FabricAllocate,0)  +isnull(AccessoryAllocate,0)  +isnull(ProductionAllocate ,0) +isnull(OtherAllocate ,0) TAllocate, ";
            //str += " isnull(FabricAlPer,0)  +isnull(AccAlPer,0)  +isnull(ProdAlPer ,0) +isnull(OtherAlPer ,0) TAllocatePer,cast((isnull(round(FabricActual,0),0)  +isnull(round(AccessoryActual,0),0)  +isnull(round(ProductionActual,0) ,0) +isnull(round(OtherActual,0) ,0)) as numeric(18,0)) TActual,cast((isnull(FabricPerRATE,0)  +isnull(AccessoryRATE,0)  +isnull(ProductionRate ,0) +isnull(round(OtherRate,0) ,1)) as numeric(18,1)) TActualPer,round(Avg_Rate * ECurr_Conv,0) TCost ,";
            //str += "LeftOverAmt , ";
            //str += "(sELECT TOP(1) ITEM FROM dbo.Split(UR.[User],' '))  as PMerchant,";
            //str += "(sELECT TOP(1) ITEM FROM dbo.Split(PUR.[User],' '))  as SMerchant,";

            //str += "(Select 'Activity = '+ Cast( sum(case when (Status='Complete' or Status='N/A')   then 1 else 0   End) as varchar(10))   from ORDERWISE        where KEY_NO = BS.Key_Number) as Green,";
            //str += "(Select 'Activity = '+ Cast(sum(case when (status<>'Complete' and status<>'N/A') AND (DATEDIFF(D,GETDATE(),TARGETDATE)<0) then 1 else 0 End) as varchar(10))   from ORDERWISE        where KEY_NO = BS.Key_Number) as Red,";
            //str += "(Select 'Activity = '+ Cast(sum(case when (status<>'Complete' and status<>'N/A') AND (DATEDIFF(D,GETDATE(),TARGETDATE)>0) then 1 else 0 End) as varchar(10))  from ORDERWISE        where KEY_NO = BS.Key_Number) as Orange,";

            //str += "(select max(Convert(nvarchar(12),PlanDate,6)) from ProdPlan where Key_Number = BS.Key_Number) as PlanDate";

            //str += " From Style_Size_Delivery inner Join Export_Order on Export_ORder.Key_Number =  Style_Size_Delivery.Key_number";

            //str += "   inner join User_right PUR on  Export_ORder.prodMerchandiser=PUR.[id] ";

            //str += "   inner join User_right UR on  Export_ORder.Merchandiser=UR.[id] and ";

            //str += " Export_ORder.CompCode =  Style_Size_Delivery.Compcode  inner join BudgetingSummary  BS on BS.Key_Number =Style_Size_Delivery.Key_number   inner Join Pty_mt on Pty_mt.Id = Export_Order.Buyer_Name  ";
            //str += " inner Join Brand on Export_Order.Brand =  Brand.ID inner Join Style on Style.ID  = Export_ORder.Style ";
            //str += " inner join Export_Order_Detail on Export_Order_Detail.Key_Number =  Export_ORder.Key_Number and  ";
            //str += " Export_Order_Detail.Edp_Number =  Style_Size_Delivery.Edp_Number and  Export_Order_Detail.CompCode =  Export_ORder.CompCode ";
            //str += " LEFT JOIN style_specsheet ON STYLE.id=style_specsheet.StyleId      ";
            //str += " inner join (Select OL_OrderSpecification.Key_Number, CASE WHEN (isnull(OL_OrderSpecification.CostType,'')='Others' ) THEN round((Round( sum( (isnull(Grn_Qty,0)-((isnull(Issue_Qty,0)+isnull(Transfer_Qty,0) -isnull(Grn_Return_Qty,0))) - isnull(Debit_Qty,0) )  * OL_ORderSpecification.Rate)  ,0)/100000),1) ELSE '0' END  'LeftOverAmt' from  OL_OrderSpecification  Group By OL_OrderSpecification.Key_Number,OL_OrderSpecification.CostType ) OL on BS.Key_Number=OL.Key_Number ";
            //str += " where NOT Style_Size_Delivery.KEY_NUMBER LIKE 'JO%' AND NOT Style_Size_Delivery.KEY_NUMBER LIKE 'DO%' ";
            //str += " and Style_Size_Delivery.KEY_NUMBER in ('" + Key_Number.Value.Replace(",", "','") + "')";
            //str += strSelect + "Group By UR.[User], PUR.[User], Alias,BS.Key_Number,Brand.Brand,StyleNo,Export_Order_Detail.long_description,style_specsheet.id,Style_Size_Delivery.CompCode,Style_Size_Delivery.pREMISES,  FabricBudgeted,FabricAllocate,FabricActual,FabricPerRate,AccessoryBudgeted,AccessoryAllocate,AccessoryActual,AccessoryRate,ProductionBudgeted,Currency_Type, ";
            //str += " ProductionAllocate,ProductionActual,ProductionRate,OtherBudgeted,OtherAllocate,OtherActual,OtherRate,OrderQty,CuttingQty,ShippedQty,Avg_Rate,ECurr_Conv,FabricBPer ,FabricAlPer ,AccBPer ,AccAlPer ,ProdBPer ,ProdAlPer ,OtherBPer ,OtherAlPer,LeftOverAmt     ORder By  Style_Size_Delivery.CompCode,case when style_specsheet.id is not null then 1 else 2 end ,Min(First_delivery_date)  ";

            str = " Select * from ViewStyleCostPrint where KEY_NUMBER in ('" + Key_Number.Value.Replace(",", "','") + "')";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, str).Tables[0];
            dl_Costing.DataSource = dt;
            dl_Costing.DataBind();

            try
            {
                RadComboBox ddlshipped = (RadComboBox)this.Parent.FindControl("RCB_ShippedStatus");
                //   DropDownList ddlshipped = (DropDownList)this.Parent.FindControl("RCB_ShippedStatus");
                if (ddlshipped.SelectedValue == "Shipped")
                {
                    for (int i = 0; i < dl_Costing.Items.Count; i++)
                    {
                        ((System.Web.UI.HtmlControls.HtmlGenericControl)dl_Costing.Items[i].FindControl("div_Graph")).Visible = false;
                    }
                }
                else
                {
                    for (int i = 0; i < dl_Costing.Items.Count; i++)
                    {
                        ((System.Web.UI.HtmlControls.HtmlGenericControl)dl_Costing.Items[i].FindControl("div_Graph")).Visible = true;
                    }
                }
            }
            catch { }

            if (Request.QueryString["KeyVisibility"] == "1")
            {
                BtnPrint.Visible = true;
                BtnCompare.Visible = false;
                ChkSelectAll.Visible = false;
                for (int i = 0; i < dl_Costing.Items.Count; i++)
                {
                    ((CheckBox)dl_Costing.Items[i].FindControl("ChkSelect")).Visible = false;
                }
            }
            else
            {
                BtnPrint.Visible = false;
                BtnCompare.Visible = true;
                ChkSelectAll.Visible = true;
                //for (int i = 0; i < dl_Costing.Items.Count; i++)
                //{
                //    ((CheckBox)dl_Costing.Items[i].FindControl("ChkSelect")).Visible = false;
                //}

            }
            if (HeadData.Value == "0")
            {

                BtnPrint.Visible = false;
                BtnCompare.Visible = false;
                ChkSelectAll.Visible = false;
                ChkSelectAll.Visible = false;

                for (int i = 0; i < dl_Costing.Items.Count; i++)
                {
                    ((CheckBox)dl_Costing.Items[i].FindControl("ChkSelect")).Visible = false;
                }

            }
        }
        catch { }
    }

    protected void dl_Costing_ItemCommand(object source, DataListCommandEventArgs e)
    {


        Label lbl_Name = (Label)e.Item.FindControl("lbl_Name");

        string ItemType;
        if (e.CommandName == "FabricActual")
        {

            ItemType = "F";
            linkFabrics(e.CommandArgument.ToString(), ItemType);
        }
        else if (e.CommandName == "Accessory")
        {
            ItemType = "A";
            linkAcc(e.CommandArgument.ToString(), ItemType);
        }
        else if (e.CommandName == "Production")
        {

            ItemType = "P";
            linkClick(e.CommandArgument.ToString(), ItemType, lbl_Name.Text);
        }
        else if (e.CommandName == "OtherActual")
        {

            ItemType = "O";
            linkOthers(e.CommandArgument.ToString(), ItemType);
        }
        else
        {
            ItemType = "";
        }

        if (e.CommandName == "KeyDetail")
        {

            LinkButton LblGreen = (LinkButton)e.Item.FindControl("LblGreen");

            this.Page.GetType().InvokeMember("_OnKeyNumberEntering", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { LblGreen.CommandArgument.ToString() });

        }

        if (e.CommandName == "Green")
        {
            string url = "TnAStatusPopup.aspx?key_Number=" + e.CommandArgument.ToString() + "&Filter_Type=Green";
            string s = "window.open('" + url + "', 'popup_windowPro', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }
        else if (e.CommandName == "Red")
        {
            string url = "TnAStatusPopup.aspx?key_Number=" + e.CommandArgument.ToString() + "&Filter_Type=Red";
            string s = "window.open('" + url + "', 'popup_windowPro', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }
        else if (e.CommandName == "Orange")
        {
            string url = "TnAStatusPopup.aspx?key_Number=" + e.CommandArgument.ToString() + "&Filter_Type=Orange";
            string s = "window.open('" + url + "', 'popup_windowPro', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }
    }

    decimal SumSale = 0; decimal Sumcost = 0; decimal Sumnet = 0; decimal SumnetPer = 0; Decimal SumLeftOver = 0; Decimal SumNetPer = 0;
    protected void dl_Costing_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)

        {
            Label lbl_ShippedStatusValue = (Label)e.Item.FindControl("lbl_ShippedStatusValue");
            try
            {
                Label lbl_Remark = (Label)e.Item.FindControl("lbl_Remark");

                if (lbl_Remark.Text != "")
                    lbl_Remark.BackColor = Color.Yellow;

                Label lblExtraShipQty = (Label)e.Item.FindControl("lblExtraShipQty");

                string str = "Select sum((Consumption * ( [Extra%] - Allow_Per))/100),UNIT.UNiTS from req_fab inner Join UNIT on req_fab.UOM = UNIT.ID  where Remark Like 'EXTRA SHIPPING' and Key_number = '" + Key_Number.Value + "' Group BY UNIT.UNiTS ";
                DataTable dtExtraShipQty = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                             CommandType.Text, str).Tables[0];
                if (dtExtraShipQty.Rows.Count > 0)
                {
                    lblExtraShipQty.Text = GBmethod.ConvertToFloat(dtExtraShipQty.Rows[0][0].ToString(), 2).ToString() + " " + dtExtraShipQty.Rows[0][1].ToString();
                }

                if (lbl_ShippedStatusValue.Text == "1")
                {
                    System.Web.UI.HtmlControls.HtmlGenericControl div_Graph = (System.Web.UI.HtmlControls.HtmlGenericControl)e.Item.FindControl("div_Graph");
                    LinkButton lnkbtnFab_ExDate = (LinkButton)e.Item.FindControl("lnkbtnFab_ExDate");
                    LinkButton lnkbtnAcc_ExDate = (LinkButton)e.Item.FindControl("lnkbtnAcc_ExDate");
                    LinkButton lnkbtnProd_ExDate = (LinkButton)e.Item.FindControl("lnkbtnProd_ExDate");
                    LinkButton lnkbtnOther_ExDate = (LinkButton)e.Item.FindControl("lnkbtnOther_ExDate");
                    LinkButton lnkbtnTotal_ExDate = (LinkButton)e.Item.FindControl("lnkbtnTotal_ExDate");
                    div_Graph.Visible = false;
                    lnkbtnFab_ExDate.Visible = false;
                    lnkbtnAcc_ExDate.Visible = false;
                    lnkbtnProd_ExDate.Visible = false;
                    lnkbtnOther_ExDate.Visible = false;
                    lnkbtnTotal_ExDate.Visible = false;
                }

            }
            catch
            {
            }

            UserControl DebitDetail1 = (UserControl)e.Item.FindControl("DebitDetail1");

            ((HiddenField)DebitDetail1.FindControl("HDKeyNumber")).Value = Key_Number.Value;
            Type T1 = DebitDetail1.GetType();
            MethodInfo mymethod1 = T1.GetMethod("BindData");
            mymethod1.Invoke(DebitDetail1, new object[] { Key_Number.Value });

            if (HeadData.Value == "0")
            {
                HtmlTableCell td_OtherDebit = ((HtmlTableCell)e.Item.FindControl("td_OtherDebit"));
                td_OtherDebit.Visible = true;
            }


            #region Part 1
            if (HeadData.Value == "0")
            {
                ((HtmlTable)e.Item.FindControl("ctl00_ContentPlaceHolder1_GVBudSummary_ctl00")).Width = "900px";
                ((HtmlTableCell)e.Item.FindControl("TDR1")).Visible = false;
                ((HtmlTableCell)e.Item.FindControl("TDR2")).Visible = false;
                ((HtmlTableCell)e.Item.FindControl("HDR")).Visible = false;
                CheckBox ChkSelect = (CheckBox)e.Item.FindControl("ChkSelect");
                ChkSelect.Visible = false;
                BtnCompare.Visible = false;
                BtnPrint.Visible = false;
                dl_Costing.ShowFooter = false;
                ChkSelectAll.Visible = false;
            }
            else
            {
                ((HtmlTable)e.Item.FindControl("ctl00_ContentPlaceHolder1_GVBudSummary_ctl00")).Width = "1150px";
            }
            try
            {
                LinkButton lblProdCut = (LinkButton)e.Item.FindControl("lblProdCut");
                Label LblCut = (Label)e.Item.FindControl("LblCut");
                LinkButton lblProdSew = (LinkButton)e.Item.FindControl("lblProdSew");
                LinkButton lblProdFin = (LinkButton)e.Item.FindControl("lblProdFin");
                Label lblProdWash = (Label)e.Item.FindControl("lblProdWash");
                LinkButton lblProdPack = (LinkButton)e.Item.FindControl("lblProdPack");
                HiddenField HFKeyNumber = (HiddenField)e.Item.FindControl("HFKeyNumber");
                //  string str = "Select Department,Sum(ProdQty) ProdQty from LINKER.dbo.ie_cst_summary S where Key_Number = '" + HFKeyNumber.Value + "' Group By Department";
                //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                //              CommandType.Text, str).Tables[0];
                string str = string.Empty;
                str = "Select poProcessType,sum(isnull(s1,0)+isnull(s2,0)+isnull(s3,0)+isnull(s4,0)+isnull(s5,0)+isnull(s6,0)+isnull(s7,0)+isnull(s8,0)+isnull(s9,0)";
                str += "+isnull(s10,0)+isnull(s11,0)+isnull(s12,0)+isnull(s13,0)+isnull(s14,0)+isnull(s15,0)) 'ProdQty' from Production where ";
                str += " KeyNO ='" + HFKeyNumber.Value + "' and poProcessType in (3,5,13,80,33) Group By poProcessType";

                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                              CommandType.Text, str).Tables[0];

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i]["poProcessType"].ToString().ToUpper() == "3")
                    {
                        LblCut.Text = dt.Rows[i]["ProdQty"].ToString();
                        lblProdCut.Text = dt.Rows[i]["ProdQty"].ToString();
                    }

                    if (dt.Rows[i]["poProcessType"].ToString().ToUpper() == "13")
                        lblProdFin.Text = dt.Rows[i]["ProdQty"].ToString();

                    if (dt.Rows[i]["poProcessType"].ToString().ToUpper() == "80")
                        lblProdPack.Text = dt.Rows[i]["ProdQty"].ToString();

                    if (dt.Rows[i]["poProcessType"].ToString().ToUpper() == "5")
                        lblProdSew.Text = dt.Rows[i]["ProdQty"].ToString();
                }

                str = "sp_SelectOrderSummaryDetail '" + HFKeyNumber.Value + "' ";
                DataTable dtShip = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                              CommandType.Text, str).Tables[1];

                Label lblAvg_rate = (Label)e.Item.FindControl("lblAvg_rate");
                Label lblCurrency_Type = (Label)e.Item.FindControl("lblCurrency_Type");
                Label lblECurr_Conv = (Label)e.Item.FindControl("lblECurr_Conv");
                Label lblFOB = (Label)e.Item.FindControl("lblFOB");



                Label lblTCost = (Label)e.Item.FindControl("lblTCost");
                Label lblShippd = (Label)e.Item.FindControl("lblShippd");
                Label lblNProfit = (Label)e.Item.FindControl("lblNProfit");
                Label lblProfitPer = (Label)e.Item.FindControl("lblProfitPer");
                lblShippd.Text = Math.Round(Convert.ToDecimal(lblShippd.Text), 0).ToString();


                Label lblShipped_QTY = ((Label)e.Item.FindControl("lblShipped_Quantity"));
                Label LblValueFabric = (Label)e.Item.FindControl("LblValueFabric");

                LinkButton lblDiscount = (LinkButton)e.Item.FindControl("lblDiscount");
                Label lblBookingRate = (Label)e.Item.FindControl("lblBookingRate");
                if (lbl_ShippedStatusValue.Text == "1" && dtShip.Rows.Count > 0)
                {
                    lblTCost.Text = Math.Round((Convert.ToDecimal(dtShip.Rows[0]["InvoiceAmt"].ToString()) / Convert.ToDecimal(lblShipped_QTY.Text)), 0).ToString();
                    lblFOB.Text = dtShip.Rows[0]["SALE"].ToString();
                    LblValueFabric.Text = Math.Round(((Convert.ToDecimal(dtShip.Rows[0]["InvoiceAmt"].ToString())) / 100000), 2).ToString();


                    lblBookingRate.Text = "Booked@ " + lblAvg_rate.Text + "/" + lblECurr_Conv.Text;
                }
                else
                {
                    //lblFOB.Text = lblAvg_rate.Text + lblCurrency_Type.Text + "@" + lblECurr_Conv.Text;
                    lblFOB.Text = "Booked@" + lblAvg_rate.Text + "/" + lblECurr_Conv.Text;
                    LblValueFabric.Text = Math.Round(((Convert.ToDecimal(lblShipped_QTY.Text) * Convert.ToDecimal(lblTCost.Text)) / 100000), 2).ToString();
                }

                lblTCost.Text = Math.Round(Convert.ToSingle(lblTCost.Text), 0).ToString();
                lblNProfit.Text = Math.Round(((Convert.ToSingle(lblTCost.Text) - Convert.ToSingle(dtShip.Rows[0]["DisPerPCS"].ToString()) - Convert.ToSingle(lblShippd.Text))), 0).ToString();
                lblProfitPer.Text = Math.Round(((Convert.ToSingle(lblNProfit.Text) * 100) / Convert.ToSingle(lblTCost.Text)), 0).ToString();


                Label Lblorder = (Label)e.Item.FindControl("Lblorder");


                Label LblvalueCost = ((Label)e.Item.FindControl("LblvalueCost"));
                //LblvalueCost.Text = Math.Round(((Convert.ToDecimal(lblShippd.Text) * Convert.ToDecimal(lblShipped_QTY.Text)) + Convert.ToDecimal( GBmethod.ConvertToFloat(lblDiscount.Text,2))) / 100000, 2).ToString();
                LblvalueCost.Text = Math.Round(((Convert.ToDecimal(lblShippd.Text) * Convert.ToDecimal(lblShipped_QTY.Text))) / 100000, 2).ToString();

                lblDiscount.Text = Math.Round((Convert.ToDecimal(lblDiscount.Text) / 100000), 2).ToString();

                Label LblCostnetvalue = ((Label)e.Item.FindControl("LblCostnetvalue"));
                LblCostnetvalue.Text = Math.Round(((Convert.ToDecimal(LblValueFabric.Text) - Convert.ToDecimal(lblDiscount.Text == "" ? "0" : lblDiscount.Text)) - Convert.ToDecimal(LblvalueCost.Text)), 1).ToString();

                Label LblFabricBudgeted = (Label)e.Item.FindControl("LblFabricBudgeted");
                LinkButton lnkFabric = (LinkButton)e.Item.FindControl("lnkFabric");
                Label LblAccessoryBudgeted = (Label)e.Item.FindControl("LblAccessoryBudgeted");
                LinkButton LinkButton1 = (LinkButton)e.Item.FindControl("LinkButton1");
                LinkButton LnkProductionActual = (LinkButton)e.Item.FindControl("LnkProductionActual");
                Label LblProductionBudgeted = (Label)e.Item.FindControl("LblProductionBudgeted");
                LinkButton LnkFabricActual = (LinkButton)e.Item.FindControl("LnkFabricActual");
                LinkButton LnkAccessoryActual = (LinkButton)e.Item.FindControl("LnkAccessoryActual");
                LinkButton LblLeftOver = (LinkButton)e.Item.FindControl("LblLeftOver");

                if (Convert.ToDecimal(LblFabricBudgeted.Text) < Convert.ToDecimal(lnkFabric.Text))
                {
                    lnkFabric.ForeColor = Color.Red;
                }
                else
                {
                    lnkFabric.ForeColor = Color.Green;
                }
                if (Convert.ToDecimal(LblAccessoryBudgeted.Text) < Convert.ToDecimal(LnkAccessoryActual.Text))
                {
                    LnkAccessoryActual.ForeColor = Color.Red;
                }
                else
                {
                    LnkAccessoryActual.ForeColor = Color.Green;
                }

                if (Convert.ToDecimal(LblProductionBudgeted.Text) < Convert.ToDecimal(LnkProductionActual.Text))
                {
                    LnkProductionActual.ForeColor = Color.Red;
                }
                else
                {
                    LnkProductionActual.ForeColor = Color.Green;
                }
                Label LblOtherBudgeted = (Label)e.Item.FindControl("LblOtherBudgeted");
                LinkButton LnkOtherActual = (LinkButton)e.Item.FindControl("LnkOtherActual");

                if (Convert.ToDecimal(LblOtherBudgeted.Text) < Convert.ToDecimal(LnkOtherActual.Text))
                {
                    LnkOtherActual.ForeColor = Color.Red;
                }
                else
                {
                    LnkOtherActual.ForeColor = Color.Green;
                }
                if (Convert.ToDecimal(lblProfitPer.Text) < 0)
                {
                    lblProfitPer.ForeColor = Color.Red;
                }
                else if (Convert.ToDecimal(lblProfitPer.Text) > 0)
                {
                    lblProfitPer.ForeColor = Color.Green;
                }
            #endregion

                try
                {
                    string StrGraph = string.Empty;
                    StrGraph = "Select isnull(sum(case when (Status='Complete' or Status='N/A')   then 1 else 0   End),0) Green,";
                    StrGraph += "isnull(sum(case when (status<>'Complete' and status<>'N/A') AND (DATEDIFF(D,GETDATE(),TARGETDATE)<0) then 1 else 0 End),0) Red,";
                    StrGraph += "isnull(sum(case when (status<>'Complete' and status<>'N/A') AND (DATEDIFF(D,GETDATE(),TARGETDATE)>0) then 1 else 0 End),0) Orange ";
                    StrGraph += "from ORDERWISE";
                    StrGraph += " where KEY_NO = '" + HFKeyNumber.Value + "'";
                    dtGrph = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                             CommandType.Text, StrGraph).Tables[0];

                    decimal tot = Convert.ToInt32(dtGrph.Rows[0]["Green"].ToString()) + Convert.ToInt32(dtGrph.Rows[0]["Orange"].ToString()) + Convert.ToInt32(dtGrph.Rows[0]["Red"].ToString());

                    LinkButton LblGreen = (LinkButton)e.Item.FindControl("LblGreen");
                    LinkButton LblOrange = (LinkButton)e.Item.FindControl("LblOrange");
                    LinkButton LblRed = (LinkButton)e.Item.FindControl("LblRed");


                    int PerGreen = Convert.ToInt32(Math.Round(((Convert.ToDecimal(dtGrph.Rows[0]["Green"].ToString()) * 100) / tot), 0, MidpointRounding.AwayFromZero));
                    int PerOrange = Convert.ToInt32(Math.Round((Convert.ToDecimal(dtGrph.Rows[0]["Orange"].ToString()) * 100) / tot, 0, MidpointRounding.AwayFromZero));
                    int PerRed = Convert.ToInt32(Math.Round((Convert.ToDecimal(dtGrph.Rows[0]["Red"].ToString()) * 100) / tot, 0, MidpointRounding.AwayFromZero));

                    LblGreen.Width = (170 * Convert.ToInt32(PerGreen)) / 100;
                    LblOrange.Width = (170 * Convert.ToInt32(PerOrange)) / 100;
                    LblRed.Width = (170 * Convert.ToInt32(PerRed)) / 100;

                    //if ((170 * Convert.ToInt32(PerGreen)) / 100 == 0)
                    //    LblGreen.Style.Add("none", "");
                    //if ((170 * Convert.ToInt32(PerOrange)) / 100 == 0)
                    //    LblOrange.Style.Add("none", "");
                    //if ((170 * Convert.ToInt32(PerRed)) / 100 == 0)
                    //    LblRed.Style.Add("none", "");


                    if (PerGreen != 0)
                    {

                        if (Convert.ToInt32((LblGreen.Width.ToString().TrimEnd('x')).TrimEnd('p')) < 12)
                            LblGreen.Text = Convert.ToString(PerGreen);
                        else
                            LblGreen.Text = Convert.ToString(PerGreen) + "%";
                    }
                    if (PerOrange != 0)
                    {

                        if (Convert.ToInt32((LblOrange.Width.ToString().TrimEnd('x')).TrimEnd('p')) < 12)
                            LblOrange.Text = Convert.ToString(PerOrange);
                        else
                            LblOrange.Text = Convert.ToString(PerOrange) + "%";
                    }

                    if (PerRed != 0)
                    {

                        if (Convert.ToInt32((LblRed.Width.ToString().TrimEnd('x')).TrimEnd('p')) < 12)
                            LblRed.Text = Convert.ToString(PerRed);
                        else
                            LblRed.Text = Convert.ToString(PerRed) + "%";
                    }


                    CheckBox ChkSelect = (CheckBox)e.Item.FindControl("ChkSelect");
                    if (Request.QueryString["KeyVisibility"] == "1")
                    {
                        ChkSelect.Visible = false;
                        //dl_Costing.ShowFooter = false;
                        if (IsPostBack)
                        {
                            if (Request.QueryString["KeyVisibility"] == "1")
                            {
                                BtnPrint.Visible = true;
                                BtnCompare.Visible = false;
                                ChkSelectAll.Visible = false;
                                dl_Costing.ShowFooter = true;
                            }
                            else
                            {
                                BtnPrint.Visible = false;
                                BtnCompare.Visible = false;
                                ChkSelectAll.Visible = false;
                                dl_Costing.ShowFooter = false;
                            }
                            if (HeadData.Value == "0")
                            {
                                BtnPrint.Visible = false;
                                BtnCompare.Visible = false;
                                ChkSelectAll.Visible = false;

                            }
                        }
                    }
                }
                catch { }


                if (Convert.IsDBNull(Convert.ToDecimal(LblValueFabric.Text)))
                    SumSale += SumSale;
                else
                    SumSale = SumSale + Convert.ToDecimal(LblValueFabric.Text);
                if (Convert.IsDBNull(Convert.ToDecimal(LblvalueCost.Text)))
                    Sumcost += 0;
                else
                    Sumcost = Sumcost + Convert.ToDecimal(LblvalueCost.Text);
                if (Convert.IsDBNull(Convert.ToDecimal(LblCostnetvalue.Text)))
                    Sumnet += 0;
                else
                    Sumnet = Sumnet + Convert.ToDecimal(LblCostnetvalue.Text);
                if (Convert.IsDBNull(Math.Round((Sumnet * 100) / SumSale, 1)))
                    SumnetPer += 0;
                else
                    SumnetPer = Math.Round((Sumnet * 100) / SumSale, 1);
                if (Convert.IsDBNull(Convert.ToDecimal(LblLeftOver.Text)))
                    SumLeftOver += 0;
                else
                    SumLeftOver = SumLeftOver + Convert.ToDecimal(LblLeftOver.Text);

                //  SumNetPer += Convert.ToDecimal (Math.Round(((Convert.ToSingle(lblNProfit.Text) * 100) / Convert.ToSingle(lblTCost.Text)), 0).ToString());

            }
            catch { }

        }
        try
        {
            if (e.Item.ItemType == ListItemType.Footer)
            {
                Label LblTotalSale = (Label)e.Item.FindControl("LblTotalSale");
                Label LblTotalCost = (Label)e.Item.FindControl("LblTotalCost");
                Label LblTotalnet = (Label)e.Item.FindControl("LblTotalnet");
                Label LblTotalnetnetPer = (Label)e.Item.FindControl("LblTotalnetnetPer");
                Label LblTotalLeftOver = (Label)e.Item.FindControl("LblTotalLeftOver");

                LblTotalSale.Text = SumSale.ToString();
                LblTotalCost.Text = Sumcost.ToString();
                LblTotalnet.Text = Sumnet.ToString();
                LblTotalnetnetPer.Text = SumnetPer.ToString();
                //LblTotalnetnetPer.Text = SumNetPer.ToString();
                LblTotalLeftOver.Text = SumLeftOver.ToString();
                SumSale = 0; Sumcost = 0; Sumnet = 0; SumnetPer = 0; SumLeftOver = 0;
            }
        }
        catch { }


    }

    protected void BtnCompare_Click(object sender, EventArgs e)
    {
        string Key_Numbers = "";
        foreach (DataListItem dli in dl_Costing.Items)
        {
            CheckBox chkbox = ((CheckBox)dli.FindControl("ChkSelect"));
            if (chkbox.Checked == true)
            {
                Key_Numbers += "," + ((HiddenField)dli.FindControl("HFKeyNumber")).Value + "";
                chkbox.Checked = false;
            }
        }
        Session["KeyNumbers"] = Key_Numbers.TrimStart(',');
        if (Key_Numbers.TrimStart(',') != "")
        {
            string url = "StyleCostPrint.aspx?HeadData=1&Key=" + Key_Numbers.TrimStart(',') + "&KeyVisibility=1";
            string s = "window.open('" + url + "', 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }
        else
        {
            Page.ClientScript.RegisterStartupScript(typeof(Page), "alert", "<script language=JavaScript>alert('Please select styles.');</script>");
        }

    }

    protected void dl_Costing_SelectedIndexChanged(object sender, EventArgs e)
    {
    }

    void linkClick(string key_number, string ItemType, string Buyer)
    {
        string url = "../Production/Report/ProductionDetails/DefaultPopup.aspx?Key=" + key_number + "&Key1=" + ItemType + "&Buyer=" + Buyer + "";
        string s = "window.open('" + url + "', 'popup_windowPro', 'width=620,height=250,left=400,top=250,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);

    }

    void linkFabrics(string key_number, string ItemType)
    {
        string url = "FabricPop.aspx?Key=" + key_number + "&Key1=" + ItemType + "";
        string s = "window.open('" + url + "', 'popup_windowFab', 'width=750,height=335,left=400,top=250,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }

    void linkAcc(string key_number, string ItemType)
    {
        string url = "FabricPop.aspx?Key=" + key_number + "&Key1=" + ItemType + "";
        string s = "window.open('" + url + "', 'popup_windowAcc', 'width=650,height=400,left=350,top=250,resizable=no,scrollbars=1,status=no,toolbar=no,menubar=no,location=no');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }

    void linkOthers(string key_number, string ItemType)
    {
        string url = "OtherDetailsPopup.aspx?Key=" + key_number + "";
        string s = "window.open('" + url + "', 'popup_windowOther', 'width=600,height=400,left=350,top=250,resizable=no,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,directories=no');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);

    }

    protected void Button1_Click(object sender, EventArgs e)
    {
    }

    protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
    {
    }

    protected void ChkSelectAll_CheckedChanged(object sender, EventArgs e)
    {
        SelectAll();
    }

    public void SelectAll()
    {
        int countgrid = 0;
        for (countgrid = 0; countgrid < dl_Costing.Items.Count; countgrid += 1)
        {
            foreach (DataListItem dli in dl_Costing.Items)
            {
                CheckBox check1 = (CheckBox)dli.FindControl("ChkSelect");
                //if (((CheckBox)dli.FindControl("ChkSelect")).Checked == true)
                //{
                //    Key_Numbers += "," + ((HiddenField)dli.FindControl("HFKeyNumber")).Value + "";
                //}
                if (ChkSelectAll.Checked)
                {

                    check1.Checked = true;
                }
                else
                {
                    check1.Checked = false;
                }
            }
        }
    }

    protected void DDL_Premisis_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindCosting();
    }

    protected void LblLeftOver_Click(object sender, EventArgs e)
    {
        LinkButton lnk = (LinkButton)sender;
        DataListItem item = (DataListItem)lnk.NamingContainer;
        HiddenField hdkey = ((HiddenField)item.FindControl("HFKeyNumber"));
        Session["UID"] = null;
        Session["EditableCol"] = "Hide";
        Session["KeyNumbers"] = hdkey.Value;
        string url = "FabricDetails.aspx?UserControlID=1&KeyNumber=" + hdkey.Value + "&PrintID=" + "" + "&ColorID=" + "" + "&MaterialID=" + "" + "&Type=3  ";
        string s = "window.open('" + url + "', 'popup_windowFabricComDetails', 'width=1280,height=700,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }

    public void export()
    {
        try
        {
            Response.Clear();
            Response.AddHeader("content-disposition", "attachment;filename=StyleCostPrint.xls");
            Response.Charset = "";
            Response.ContentType = "application/vnd.xls";
            System.IO.StringWriter stringWrite = new System.IO.StringWriter();
            System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);
            Page.Form.Controls.Add(Key_Number);
            Page.Form.Controls.Add(HeadData);
            Page.Form.Controls.Add(BtnPrint);
            for (int i = 0; i < dl_Costing.Items.Count; i++)
            {
                Page.Form.Controls.Add((HiddenField)dl_Costing.Items[i].FindControl("HFKeyNumber"));
                Page.Form.Controls.Add((ImageButton)dl_Costing.Items[i].FindControl("ImageButton2"));
                Page.Form.Controls.Add((LinkButton)dl_Costing.Items[i].FindControl("lnkFabric"));
                Page.Form.Controls.Add((LinkButton)dl_Costing.Items[i].FindControl("LinkButton1"));
                Page.Form.Controls.Add((LinkButton)dl_Costing.Items[i].FindControl("LnkAccessoryActual"));
                Page.Form.Controls.Add((LinkButton)dl_Costing.Items[i].FindControl("LnkFabricActual"));
                Page.Form.Controls.Add((LinkButton)dl_Costing.Items[i].FindControl("LnkProductionActual"));
                Page.Form.Controls.Add((LinkButton)dl_Costing.Items[i].FindControl("LnkProduction"));
                Page.Form.Controls.Add((LinkButton)dl_Costing.Items[i].FindControl("LnkOtherActual"));
                Page.Form.Controls.Add((LinkButton)dl_Costing.Items[i].FindControl("LnkOtherActual1"));
                Page.Form.Controls.Add((LinkButton)dl_Costing.Items[i].FindControl("LblLeftOver"));
                //Page.Form.Controls.Add((LinkButton)dl_Costing.Items[i].FindControl("LnkProductionActual"));
                Page.Form.Controls.Add((LinkButton)dl_Costing.Items[i].FindControl("lblProdCut"));
                Page.Form.Controls.Add((LinkButton)dl_Costing.Items[i].FindControl("lblProdSew"));
                Page.Form.Controls.Add((LinkButton)dl_Costing.Items[i].FindControl("lblProdFin"));
                Page.Form.Controls.Add((LinkButton)dl_Costing.Items[i].FindControl("lblProdPack"));

                Page.Form.Controls.Add((LinkButton)dl_Costing.Items[i].FindControl("lnkbtnTotal_ExDate"));
                Page.Form.Controls.Add((LinkButton)dl_Costing.Items[i].FindControl("lnkbtnOther_ExDate"));
                Page.Form.Controls.Add((LinkButton)dl_Costing.Items[i].FindControl("lnkbtnProd_ExDate"));
                Page.Form.Controls.Add((LinkButton)dl_Costing.Items[i].FindControl("lnkbtnAcc_ExDate"));
                Page.Form.Controls.Add((LinkButton)dl_Costing.Items[i].FindControl("lnkbtnFab_ExDate"));

                Page.Form.Controls.Add((LinkButton)dl_Costing.Items[i].FindControl("LblGreen"));
                Page.Form.Controls.Add((LinkButton)dl_Costing.Items[i].FindControl("LblOrange"));
                Page.Form.Controls.Add((LinkButton)dl_Costing.Items[i].FindControl("LblRed"));
            }

            DivPop.RenderControl(htmlWrite);
            Response.Write(stringWrite.ToString());
            Response.End();
        }
        catch
        {
        }
    }

    protected void lblProdCut_Click(object sender, EventArgs e)
    {
        LinkButton lnkProdCut = (LinkButton)sender;

        // string url = "PopupMasterUserControl.aspx?UserControlID=1&Key_Number=" + lnkProdCut.CommandArgument.ToString() + "&Department=CUTTING";

        string url = "../Production/Report/ProductionReportAsDPR_DepartmentWise/PopupMasterUserControl.aspx?UserControlID=1&Key_Number=" + lnkProdCut.CommandArgument.ToString() + "&poProcessType=3";
        string s = "window.open('" + url + "', 'popup_window1', 'width=600,height=500,left=200,top=100,resizable=yes,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }
    protected void lblProdSew_Click(object sender, EventArgs e)
    {
        LinkButton lblProdSew = (LinkButton)sender;
        string url = "../Production/Report/ProductionReportAsDPR_DepartmentWise/PopupMasterUserControl.aspx?UserControlID=1&Key_Number=" + lblProdSew.CommandArgument.ToString() + "&poProcessType=5";
        //string url = "PopupMasterUserControl.aspx?UserControlID=1&Key_Number=" + lblProdSew.CommandArgument.ToString() + "&Department=SEWING";
        string s = "window.open('" + url + "', 'popup_window1', 'width=600,height=500,left=200,top=100,resizable=yes,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }
    protected void lblProdFin_Click(object sender, EventArgs e)
    {
        LinkButton lblProdFin = (LinkButton)sender;
        string url = "../Production/Report/ProductionReportAsDPR_DepartmentWise/PopupMasterUserControl.aspx?UserControlID=1&Key_Number=" + lblProdFin.CommandArgument.ToString() + "&poProcessType=13";
        // string url = "PopupMasterUserControl.aspx?UserControlID=1&Key_Number=" + lblProdFin.CommandArgument.ToString() + "&Department=FINISHING";
        string s = "window.open('" + url + "', 'popup_window1', 'width=600,height=500,left=200,top=100,resizable=yes,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }
    protected void lblProdPack_Click(object sender, EventArgs e)
    {
        LinkButton lblProdPack = (LinkButton)sender;

        string url = "../Production/Report/ProductionReportAsDPR_DepartmentWise/PopupMasterUserControl.aspx?UserControlID=1&Key_Number=" + lblProdPack.CommandArgument.ToString() + "&poProcessType=80";
        // string url = "PopupMasterUserControl.aspx?UserControlID=1&Key_Number=" + lblProdPack.CommandArgument.ToString() + "&Department=PACKING";
        string s = "window.open('" + url + "', 'popup_window1', 'width=600,height=500,left=200,top=100,resizable=yes,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }

    public void BindPopupGrid(string Key_Number)
    {
        try
        {
            string str1 = "sp_SelectOrderSummaryDetail '" + Key_Number + "'";
            DataTable DTShip = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str1).Tables[0];
            GVShippingDetails.DataSource = DTShip;
            GVShippingDetails.DataBind();
        }
        catch
        {
        }
    }

    protected void lnkbnt_ShipQty_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton lnkbnt_ShipQty = (LinkButton)sender;
            //BindPopupGrid(lnkbnt_ShipQty.CommandArgument.ToString().Trim());
            //ModalPopupExtender1.Show();
            string url = "/TandAapproval/PopUp/OtherDetail.aspx?Key_Number=" + lnkbnt_ShipQty.CommandArgument.ToString().Trim() + "&Department=DISCOUNT";
            string s = "window.open('" + url + "', 'popup_windowAccComDetails', 'width=900,height=500,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }
        catch
        {
        }
    }

    protected void lnkbnt_Discount_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton lnkbnt_ShipQty = (LinkButton)sender;
            //string str1 = "Sp_Inv_DiscountDetail '" + lnkbnt_ShipQty.CommandArgument.ToString().Trim() + "'";
            //DataTable DTShip = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str1).Tables[0];

            //GvDiscountDetails.DataSource = DTShip;
            //GvDiscountDetails.DataBind();

            //ModalPopupExtender2.Show();

            string url = "/TandAapproval/PopUp/OtherDetail.aspx?Key_Number=" + lnkbnt_ShipQty.CommandArgument.ToString().Trim() + "&Department=DISCOUNT";
            string s = "window.open('" + url + "', 'popup_windowAccComDetails', 'width=900,height=500,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }
        catch
        {
        }
    }
}
