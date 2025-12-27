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
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.IO;
using Microsoft.ApplicationBlocks.Data;
using System.Text;
using System.Reflection;
using System.Net;

public partial class TandAapproval_BudgetingSummary : System.Web.UI.UserControl
{
    #region Globle
    Decimal TotBudAm = 0, TotActAmt = 0, TotNetAmt = 0, TotLeftAmt = 0, TotOrdQty = 0, TotCutQty = 0, TotShipQty = 0, TotalCost = 0, TotalNet = 0, TotaloFOB;
    string GroupStr = string.Empty;

    public DataTable DataTable
    {
        get { return ViewState["tableName"] as DataTable; }
        set { ViewState["tableName"] = value; }
    }

    public HiddenField HKey
    {
        get
        {
            return HKeyN;
        }
        set
        {
            HKeyN = value;
        }

    }
    string[] Permissions;
    GGWebService WService = new GGWebService();
    #endregion
    public Globle GBmethod = new Globle();

    #region Pageload
    string CheckKey = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        string IPAddress = string.Empty;
        DataTable dt = new DataTable();
        IPAddress = Request.UserHostAddress;
        if (Request.QueryString["ID"].ToString() == "1")
            dt = WService.GetPermissions("buyerwise-performance", Session["LoginName"].ToString());

        if (dt.Rows.Count > 0)
        {
            string str = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                str += dt.Rows[i]["PermissionName"].ToString().Trim().ToUpper() + ",";
            }
            str = str.TrimEnd(',');
            Permissions = str.Split(',');
            if (!IsPostBack)
            {
                Session["ProductionActive"] = null;

            }
            BindMenu();

        }
        else
        {
        }

    }
    #endregion

    #region Method : Bind Grid
    public void BindGrid(string KeyNumber)
    {
        try
        {

            ViewState["Key_Number"] = KeyNumber;
            if (Session["ProductionActive"].ToString() == "0")
            {
                #region Budget Grid
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Sp_BudgetSummary '" + ViewState["Key_Number"] + "'").Tables[0];
                if (dt.Rows.Count > 0)
                {
                    ViewState["dt"] = dt;
                    AddSorting();// Sort Datatable & bind Grid                   

                    GrdBudSummary.Visible = true;

                    gv_Production.DataSource = null;
                    gv_Production.DataBind();
                    gv_Production.Visible = false;
                    GvOCRPRINT.DataSource = null;
                    GvOCRPRINT.DataBind();
                    GvOCRPRINT.Visible = false;
                    CustomValidator1.ValidationGroup = "ValidReq";
                    CustomValidator2.ValidationGroup = "ValidReq_False";
                    td_Date.Visible = false;
                    img_Calender.Visible = false;
                    td_Buyer.Style["width"] = "90px";
                    td_Brand.Style["width"] = "85px";
                    td_Style.Style["width"] = "90px";
                    td_Merchant.Style["width"] = "185px";
                }
                #endregion
            }
            else
            {
                #region Production Grid
                if (Session["SelectedDate"] != null)
                    txt_Date.Text = Convert.ToDateTime(Session["SelectedDate"]).ToString("dd-MMM-yy");
                else
                    txt_Date.Text = DateTime.Now.ToString("dd-MMM-yy");

                Session["SelectedDate"] = txt_Date.Text;
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "sp_ProductionSummary '" + ViewState["Key_Number"] + "','" + txt_Date.Text + "'").Tables[0];
                if (dt.Rows.Count > 0)
                {
                    ViewState["dt2"] = dt;
                    AddSorting_prod();// Sort Datatable & bind Grid

                    gv_Production.Visible = true;

                    GrdBudSummary.DataSource = null;
                    GrdBudSummary.DataBind();
                    GrdBudSummary.Visible = false;
                    GvOCRPRINT.DataSource = null;
                    GvOCRPRINT.DataBind();
                    GvOCRPRINT.Visible = false;
                    img_Calender.Visible = true;
                    CustomValidator1.ValidationGroup = "ValidReq_False";
                    CustomValidator2.ValidationGroup = "ValidReq";
                    td_Date.Visible = true;
                    td_Buyer.Style["width"] = "70px";
                    td_Brand.Style["width"] = "70px";
                    td_Style.Style["width"] = "70px";
                    td_Merchant.Style["width"] = "145px";
                }
                #endregion
            }
        }
        catch
        {
        }
    }
    #endregion

    #region Tooltip Event & Methods : First

    protected void RadToolTipProcess_AjaxUpdate(object sender, ToolTipUpdateEventArgs e)
    {
        this.UpdateToolTipActualDetails(e.Value, e.UpdatePanel);
    }

    private void UpdateToolTipActualDetails(string Key, UpdatePanel panel)
    {
        Control ctrl = Page.LoadControl("FOB_PopUP.ascx");
        ctrl.ID = "FOB_PopUP";
        panel.ContentTemplateContainer.Controls.Add(ctrl);

        RadGrid GrdFOBPOP = (ctrl.FindControl("GrdFOBPOP")) as RadGrid;

        //foreach (GridItem Grd in GrdFOBPOP.Items)
        for (int i = 0; i < GrdFOBPOP.Items.Count; i++)
        {
            LinkButton lblShipQty = (GrdFOBPOP.Items[i].FindControl("lblShipQty")) as LinkButton;
            LinkButton lblOrd_Rate = (GrdFOBPOP.Items[i].FindControl("lblOrd_Rate")) as LinkButton;

            UpdatePanelControlTrigger trigger = new PostBackTrigger();
            trigger.ControlID = lblShipQty.UniqueID;
            panel.Triggers.Add(trigger);

        }


        string str = string.Empty;
        str = "Select Sum(Shipped_Quantity) ShipQty,Ord_Rate,key_NUmber from STYLE_SIZE_DELIVERY where key_NUmber = '" + Key + "' Group BY Ord_Rate,key_NUmber";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
             CommandType.Text, str).Tables[0];
        GrdFOBPOP.DataSource = dt;
        GrdFOBPOP.DataBind();





    }

    #endregion

    #region Tooltip Event & Methods : Second

    //private void UpdateToolTipActualDetails1(string Key, UpdatePanel panel)
    //{
    //    Control ctrl = Page.LoadControl("TandAapproval/Controls/StyleImageUC.ascx");
    //    ctrl.ID = "StyleImageUC";
    //    ((HiddenField)ctrl.FindControl("hd_ID")).Value = Key;
    //    panel.ContentTemplateContainer.Controls.Add(ctrl);

    //}

    //protected void RadToolTipManager1_AjaxUpdate1(object sender, ToolTipUpdateEventArgs e)
    //{
    //    UpdateToolTipActualDetails1(e.Value, e.UpdatePanel);
    //}

    #endregion

    #region Grid Event : Budgeting Grid
    protected void GrdBudSummary_ItemDataBound(object sender, GridItemEventArgs e)
    {

        if (e.Item is GridDataItem)
        {
            try
            {
                string Key;
              
                Key = (e.Item.FindControl("HKey_Number") as HiddenField).Value;

                string str = string.Empty;
                str = "Select Sum(Shipped_Quantity) ShipQty,Ord_Rate from STYLE_SIZE_DELIVERY where key_NUmber = '" + Key + "' Group BY Ord_Rate";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                     CommandType.Text, str).Tables[0];

                // (e.Item.FindControl("LblAvg") as Label).ToolTip = dt.Rows[0]["ShipQty"].ToString() + dt.Rows[0]["Ord_Rate"].ToString();

                Control target = e.Item.FindControl("LblAvg");
                if (!Object.Equals(target, null))
                {
                    if (!Object.Equals(this.RadToolTipProcess, null))
                    {
                        //  string Style_fab_acc_ID = (e.Item.FindControl("Style_fab_acc_ID") as HiddenField).Value;
                        Key = (e.Item.FindControl("HKey_Number") as HiddenField).Value;
                        this.RadToolTipProcess.TargetControls.Add(target.ClientID, Key, true);
                    }
                }

                //Control target1 = e.Item.FindControl("LblStyleNo");
                //if (!Object.Equals(target1, null))
                //{
                //    if (!Object.Equals(this.RadToolTipManager1, null))
                //    {
                //        //  string Style_fab_acc_ID = (e.Item.FindControl("Style_fab_acc_ID") as HiddenField).Value;
                //        StyleImage = (e.Item.FindControl("hd_StyleImage") as HiddenField).Value;
                //        this.RadToolTipManager1.TargetControls.Add(target1.ClientID, StyleImage, true);
                //    }
                //}
            }
            catch
            {
            }
        }

        if (e.Item is GridFooterItem)
        {
            try
            {
                Label lblTotBudAm = (Label)e.Item.FindControl("lblTotBudAm");
                Label lblTotActAmt = (Label)e.Item.FindControl("lblTotActAmt");
                Label lblTotNetAmt = (Label)e.Item.FindControl("lblTotNetAmt");
                Label lblTotLeftAmt = (Label)e.Item.FindControl("lblTotLeftAmt");
                Label LblTotQty = (Label)e.Item.FindControl("LblTotQty");
                Label LblTotCutQty = (Label)e.Item.FindControl("LblTotCutQty");
                Label LblTotShippedQty = (Label)e.Item.FindControl("LblTotShippedQty");
                Label LblCutPer = (Label)e.Item.FindControl("LblCutPer");
                Label lblTotalCost = (Label)e.Item.FindControl("lblTotalCost");
                Label lblTotalNet = (Label)e.Item.FindControl("lblTotalNet");
                Label lbl_TotalFOB = (Label)e.Item.FindControl("lbl_TotalFOB");
                Label lbl_TotalNetPer = (Label)e.Item.FindControl("lbl_TotalNetPer");

                GetFooterSum();

                lblTotBudAm.Text = TotBudAm.ToString();
                lblTotActAmt.Text = TotActAmt.ToString();
                lblTotNetAmt.Text = TotNetAmt.ToString();
                lblTotLeftAmt.Text = TotLeftAmt.ToString();
                LblTotQty.Text = TotOrdQty.ToString();
                LblTotCutQty.Text = TotCutQty.ToString();
                LblTotShippedQty.Text = TotShipQty.ToString();
                lblTotalCost.Text = TotalCost.ToString();
                lblTotalNet.Text = TotalNet.ToString();
                lbl_TotalFOB.Text = TotaloFOB.ToString();
                decimal s = 0;
                try
                {
                    if (!TotCutQty.Equals(null) && TotCutQty.ToString() != "")
                        s = Math.Round(((TotShipQty * 100) / TotCutQty), 1);
                }
                catch
                {
                    s = 0;
                }

                LblCutPer.Text = s.ToString();
                try
                {
                    if (!TotaloFOB.Equals(null) && TotaloFOB.ToString() != "" && !TotalNet.Equals(null) && TotalNet.ToString() != "")
                        lbl_TotalNetPer.Text = Math.Round(((TotalNet / TotaloFOB) * 100), 1).ToString();
                }
                catch
                {
                }

                TotBudAm = 0; TotActAmt = 0; TotNetAmt = 0; TotLeftAmt = 0; TotOrdQty = 0; TotCutQty = 0; TotShipQty = 0; TotalCost = 0; TotalNet = 0; TotaloFOB = 0;
            }

            catch
            { }
        }
    }

    protected void GrdBudSummary_ItemCommand(object source, GridCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == RadGrid.FilterCommandName)
            {
                Pair filterPair = (Pair)e.CommandArgument;

                TextBox filterBox = (e.Item as GridFilteringItem)[filterPair.Second.ToString()].Controls[0] as TextBox;

            }

            if (e.CommandName == "KeyDetail")
            {
                GridDataItem item = (GridDataItem)e.Item;
            }
            else if (e.CommandName == "Sort")
            {
                if (Session["LastSortName"] != null)
                {
                    if (Session["LastSortName"].ToString() == e.CommandArgument.ToString())
                    {
                        // BindGrid(ViewState["Key_Number"].ToString());
                        if (Session["SortOrder"].ToString() == "Desc")
                            Session["SortOrder"] = "Asc";
                        else
                            Session["SortOrder"] = "Desc";
                    }
                    else
                    {
                        Session["LastSortName"] = e.CommandArgument.ToString();
                        Session["SortOrder"] = "Asc";
                    }
                }
                else
                {
                    Session["LastSortName"] = e.CommandArgument.ToString();
                    Session["SortOrder"] = "Asc";
                }
                Session["FieldName"] = e.CommandArgument.ToString();
                AddSorting();
            }
        }
        catch
        {
        }

    }

    protected void GrdBudSummary_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {
        try
        {
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Sp_BudgetSummary '" + ViewState["Key_Number"] + "'").Tables[0];
            if (dt.Rows.Count > 0)
            {
                GrdBudSummary.DataSource = dt;
            }
        }
        catch
        {

        }
    }

    #endregion

    #region Grid Event : Prodution Grid
    decimal SumCutToday = 0, SumCutTotal = 0, SumWashToday = 0, SumWashTot = 0, SumFinishToday = 0, SumFinishTot = 0, SumPackToday = 0, SumTotPack = 0, SumStchToday = 0, SumStichTot = 0, SumOrderQty = 0;

    protected void gv_Production_ItemDataBound(object sender, GridItemEventArgs e)
    {
        try
        {
            if (e.Item.ItemType == GridItemType.Item || e.Item.ItemType == GridItemType.AlternatingItem)
            {
                Label Lbl_CutToday = (Label)e.Item.FindControl("Lbl_CutToday");
                Label lbl_CutTotal = (Label)e.Item.FindControl("lbl_CutTotal");

                Label Lbl_StitchToday = (Label)e.Item.FindControl("Lbl_StitchToday");
                Label lbl_StitchTotal = (Label)e.Item.FindControl("lbl_StitchTotal");
                Label Lbl_WashToday = (Label)e.Item.FindControl("Lbl_WashToday");
                Label lbl_WashTotal = (Label)e.Item.FindControl("lbl_WashTotal");
                Label Lbl_FinishToday = (Label)e.Item.FindControl("Lbl_FinishToday");
                Label lbl_FinishTotal = (Label)e.Item.FindControl("lbl_FinishTotal");
                Label Lbl_PackToday = (Label)e.Item.FindControl("Lbl_PackToday");
                Label lbl_PackTotal = (Label)e.Item.FindControl("lbl_PackTotal");
                Label lbl_OrderQty = (Label)e.Item.FindControl("lbl_OrderQty");

                try
                {
                    SumCutToday += Convert.ToDecimal(Lbl_CutToday.Text);
                }
                catch { }
                try
                {
                    SumCutTotal += Convert.ToDecimal(lbl_CutTotal.Text);
                }
                catch { }
                try
                {
                    SumWashToday += Convert.ToDecimal(Lbl_WashToday.Text);
                }
                catch { }
                try
                {
                    SumWashTot += Convert.ToDecimal(lbl_WashTotal.Text);
                }
                catch { }
                try
                {
                    SumFinishToday += Convert.ToDecimal(Lbl_FinishToday.Text);
                }
                catch { }
                try
                {
                    SumFinishTot += Convert.ToDecimal(lbl_FinishTotal.Text);
                }
                catch { }
                try
                {
                    SumPackToday += Convert.ToDecimal(Lbl_PackToday.Text);
                }
                catch { }
                try
                {
                    SumTotPack += Convert.ToDecimal(lbl_PackTotal.Text);
                }
                catch { }
                try
                {
                    SumStchToday += Convert.ToDecimal(Lbl_StitchToday.Text);
                }
                catch { }
                try
                {
                    SumStichTot += Convert.ToDecimal(lbl_StitchTotal.Text);
                }
                catch { }
                try
                {
                    SumOrderQty += Convert.ToDecimal(lbl_OrderQty.Text);
                }
                catch { }
            }
        }
        catch
        {

        }
        try
        {
            if (e.Item.ItemType == GridItemType.Footer)
            {
                Label lblTotCutToday = (Label)e.Item.FindControl("lblTotCutToday");
                Label lblTot_CutTotal = (Label)e.Item.FindControl("lblTot_CutTotal");
                Label LblTot_StitchToday = (Label)e.Item.FindControl("LblTot_StitchToday");
                Label lblTot_StitchTotal = (Label)e.Item.FindControl("lblTot_StitchTotal");
                Label LblTot_WashToday = (Label)e.Item.FindControl("LblTot_WashToday");
                Label lblTot_WashTotal = (Label)e.Item.FindControl("lblTot_WashTotal");
                Label LblTot_FinishToday = (Label)e.Item.FindControl("LblTot_FinishToday");
                Label lblTot_FinishTotal = (Label)e.Item.FindControl("lblTot_FinishTotal");
                Label LblTot_PackToday = (Label)e.Item.FindControl("LblTot_PackToday");
                Label lblTot_PackTotal = (Label)e.Item.FindControl("lblTot_PackTotal");
                Label lbl_TotalOrderQty = (Label)e.Item.FindControl("lbl_TotalOrderQty");

                lblTotCutToday.Text = SumCutToday.ToString();
                lblTot_CutTotal.Text = SumCutTotal.ToString();
                LblTot_StitchToday.Text = SumStchToday.ToString();
                lblTot_StitchTotal.Text = SumStichTot.ToString();
                LblTot_WashToday.Text = SumWashToday.ToString();
                lblTot_WashTotal.Text = SumWashTot.ToString();
                LblTot_FinishToday.Text = SumFinishToday.ToString();
                lblTot_FinishTotal.Text = SumFinishTot.ToString();
                LblTot_PackToday.Text = SumPackToday.ToString();
                lblTot_PackTotal.Text = SumTotPack.ToString();
                lbl_TotalOrderQty.Text = SumOrderQty.ToString();

                SumCutToday = 0; SumCutTotal = 0; SumWashToday = 0; SumWashTot = 0; SumFinishToday = 0; SumFinishTot = 0; SumPackToday = 0; SumTotPack = 0; SumStchToday = 0; SumStichTot = 0; SumOrderQty = 0;
            }
        }
        catch { }
        try
        {
            if (e.Item.ItemType == GridItemType.Header)
            {
                LinkButton lnkbtn_Cutting = (LinkButton)e.Item.FindControl("lnkbtn_Cutting");
                LinkButton lnkbtn_Stitching = (LinkButton)e.Item.FindControl("lnkbtn_Stitching");
                LinkButton lnkbtn_Washing = (LinkButton)e.Item.FindControl("lnkbtn_Washing");
                LinkButton lnkbtn_Finishing = (LinkButton)e.Item.FindControl("lnkbtn_Finishing");
                LinkButton lnkbtn_Packing = (LinkButton)e.Item.FindControl("lnkbtn_Packing");

                string[] a = txt_Date.Text.Split('-');

                lnkbtn_Cutting.Text = lnkbtn_Finishing.Text = lnkbtn_Washing.Text = lnkbtn_Stitching.Text = lnkbtn_Packing.Text = a[0].ToString() + "-" + a[1].ToString();
            }
        }
        catch { }
    }

    protected void gv_Production_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {
        try
        {
            if (Session["SelectedDate"] != null)
                txt_Date.Text = Convert.ToDateTime(Session["SelectedDate"]).ToString("dd-MMM-yy");
            else
                txt_Date.Text = DateTime.Now.ToString("dd-MMM-yy");

            Session["SelectedDate"] = txt_Date.Text;

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "sp_ProductionSummary '" + HKeyN.Value + "','" + Session["SelectedDate"].ToString() + "'").Tables[0];
            if (dt.Rows.Count > 0)
            {
                gv_Production.DataSource = dt;
            }
        }
        catch
        { }
    }

    protected void gv_Production_ItemCommand(object source, GridCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "Sort")
            {
                if (Session["LastSortName2"] != null)
                {
                    if (Session["LastSortName2"].ToString() == e.CommandArgument.ToString())
                    {
                        // BindGrid(ViewState["Key_Number"].ToString());
                        if (Session["SortOrder2"].ToString() == "Desc")
                            Session["SortOrder2"] = "Asc";
                        else
                            Session["SortOrder2"] = "Desc";
                    }
                    else
                    {
                        Session["LastSortName2"] = e.CommandArgument.ToString();
                        Session["SortOrder2"] = "Asc";
                    }
                }
                else
                {
                    Session["LastSortName2"] = e.CommandArgument.ToString();
                    Session["SortOrder2"] = "Asc";
                }
                Session["FieldName2"] = e.CommandArgument.ToString();
                AddSorting_prod();
            }
        }
        catch
        {
        }
    }
    #endregion

    #region Button Click Events
    //Production 
    protected void btn_Production_Click(object sender, EventArgs e)
    {
        if (Session["ProductionActive"].ToString() == "0")
        {
            Session["SelectedDate"] = null;
            GrdBudSummary.Visible = false;
            gv_Production.Visible = true;

            Session["ProductionActive"] = "1";
        }
        else
        {
            GrdBudSummary.Visible = true;
            gv_Production.Visible = false;
            Session["ProductionActive"] = "0";

        }
        BindGrid(ViewState["Key_Number"].ToString());


    }

    //Fabric
    protected void btn_Fabric_Click(object sender, EventArgs e)
    {
        string KeyFinder = GetSelectedChkBox();
        if (KeyFinder.ToString() != "")
        {
            KeyFinder = KeyFinder.TrimEnd(',');
            Session["KeyNumbers"] = KeyFinder;
            //string url = "ShippedDetails.aspx?&Key_Number=" + KeyFinder + "&left=0";
            string url = "Popup/ShippedProductionSummary.aspx?KeyNumber=" + KeyFinder + "&Type=F";
            string s = "window.open('" + url + "', 'ShippedProductionSummaryFab', 'width=1350,height=700,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }


    }

    //Accessory
    protected void btn_Accessory_Click(object sender, EventArgs e)
    {
        string KeyFinder = GetSelectedChkBox();
        if (KeyFinder.ToString() != "")
        {
            KeyFinder = KeyFinder.TrimEnd(',');
            Session["KeyNumbers"] = KeyFinder;
            string url = "Popup/ShippedProductionSummary.aspx?KeyNumber=" + KeyFinder + "&Type=A";
            string s = "window.open('" + url + "', 'ShippedProductionSummaryAcc', 'width=1350,height=700,left=5,top=50,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }

    }

    // TNA Status Report
    protected void btn_TNA_Click(object sender, EventArgs e)
    {
        string KeyFinder = GetSelectedChkBox();
        if (KeyFinder.ToString() != "")
        {
            KeyFinder = KeyFinder.TrimEnd(',');
            Session["KeyNumbers"] = KeyFinder;

            string url = "TnAStatusPopup.aspx?key_Number=" + KeyFinder + "";
            string s = "window.open('" + url + "', 'popup_windowPro', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }

    }

    //Costing Summary
    protected void btn_CostingSummary_Click(object sender, EventArgs e)
    {
        try
        {
            string KeyFinder = GetSelectedChkBox();
            if (KeyFinder.ToString() == "")
            {
                //RadComboBox RCB_KeyNumber = (RadComboBox)this.Parent.FindControl("RCB_KeyNumber");
                //RCB_KeyNumber.Text = HKey_Number.Value;
                //this.Page.GetType().InvokeMember("_OnKeyNumberEntering", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { HKey_Number.Value });
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;

                string url = "StyleCostPrint.aspx?HeadData=1&Key=" + KeyFinder + "&KeyVisibility=1";
                string s = "window.open('" + url + "', 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Pop up", s, true);
            }


        }
        catch
        { }
    }

    //Complete Detailed Sheet
    protected void btn_DetailSheetComplete_Click(object sender, EventArgs e)
    {
        string KeyFinder = GetSelectedChkBox();
        if (KeyFinder.ToString() == "")
        {
            //RadComboBox RCB_KeyNumber = (RadComboBox)this.Parent.FindControl("RCB_KeyNumber");
            //RCB_KeyNumber.Text = HKey_Number.Value;
            //this.Page.GetType().InvokeMember("_OnKeyNumberEntering", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { HKey_Number.Value });
        }
        else
        {
            KeyFinder = KeyFinder.TrimEnd(',');
            Session["KeyNumbers"] = KeyFinder;
            //string url = "ShippedDetails.aspx?&Key_Number=" + KeyFinder + "&left=0";
            string url = "ShippedDetails.aspx?left=0";
            string s = "window.open('" + url + "', 'popup_windowShippedDetails', 'width=1380,height=730,left=30,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);

        }
    }

    //Detailed Sheet
    protected void btn_DetailSheet_Click(object sender, EventArgs e)
    {
        string KeyFinder = GetSelectedChkBox();
        if (KeyFinder.ToString() == "")
        {
            //RadComboBox RCB_KeyNumber = (RadComboBox)this.Parent.FindControl("RCB_KeyNumber");
            //RCB_KeyNumber.Text = HKey_Number.Value;
            //this.Page.GetType().InvokeMember("_OnKeyNumberEntering", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { HKey_Number.Value });
        }
        else
        {
            KeyFinder = KeyFinder.TrimEnd(',');
            Session["KeyNumbers"] = KeyFinder;
            //string url = "ShippedDetails.aspx?Key_Number=" + KeyFinder + "&left=1";
            string url = "ShippedDetailsConsolidated.aspx?left=1";
            string s = "window.open('" + url + "', 'popup_windowShippedDetails', 'width=1380,height=730,left=30,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);

        }



    }

    //Export Excel
    protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
    {
        ExportToExcel();
    }

    // Details (in Grid)
    protected void LnkKeyDetail_Click(object sender, EventArgs e)
    {
        string KeyFinder = GetSelectedChkBox();
        LinkButton LnkKeyDetail = (LinkButton)sender;
        GridDataItem gvitem = (GridDataItem)LnkKeyDetail.Parent.Parent;
        HiddenField HKey_Number = (HiddenField)gvitem.FindControl("HKey_Number");

        if (KeyFinder.ToString() == "")
        {
            RadComboBox RCB_KeyNumber = (RadComboBox)this.Parent.FindControl("RCB_KeyNumber");
            RCB_KeyNumber.Text = HKey_Number.Value;
            this.Page.GetType().InvokeMember("_OnKeyNumberEntering", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { HKey_Number.Value });
        }
        else
        {
            KeyFinder = KeyFinder.TrimEnd(',');
            Session["KeyNumbers"] = KeyFinder;

            string url = "StyleCostPrint.aspx?HeadData=1&Key=" + KeyFinder + "&KeyVisibility=1";
            string s = "window.open('" + url + "', 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
            //Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Pop up", s, true);



            // this.Page.GetType().InvokeMember("ShowStyleCosting", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { KeyFinder });
        }
    }

    //Group
    protected void BtnGroup_Click(object sender, EventArgs e)
    {
        try
        {
            int w = 0;

            if (chkbox_Permises.Checked)
            {
                w += 50;
                GroupStr += "Premises" + ",";
            }
            if (chkbox_BuyerName.Checked)
            {
                w += 50;
                GroupStr += "BuyerName" + ",";
            }
            if (chkbox_Brand.Checked)
            {
                w += 50;
                GroupStr += "Brand" + ",";
            }

            if (chkbox_Style.Checked)
            {
                if (chkbox_Permises.Checked)
                {
                    w += 200;
                    GroupStr = "Premises,BuyerName,Brand,StyleNo" + ",";
                }
                else
                {
                    w += 150;
                    GroupStr = "BuyerName,Brand,StyleNo" + ",";
                }
            }
            if (chkbox_Merchant.Checked)
            {

                w += 50;
                GroupStr += "Merchant" + ",";
            }

            GroupStr = GroupStr.TrimEnd(',');

            //  w += 525;
            w += 550;
            if (GroupStr != "")
            {
                Session["KeyGroup"] = ViewState["Key_Number"];
                // string url = "BudgetingGrupSummary.aspx?Key=" + ViewState["Key_Number"] + "&GrupBy=" + GroupStr + "";
                string url = "BudgetingGrupSummary.aspx?GrupBy=" + GroupStr + "";
                string s = "window.open('" + url + "', 'popup_windowBudget', 'width=" + w.ToString() + ",height=600,left=100,top=100,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
                w = 0;
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Popup", s, true);
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(UpdatePanel1, UpdatePanel1.GetType(), "alert", "alert('Please select Group field')", true);
            }


        }
        catch
        {

        }

    }
    #endregion

    #region Methods : GetSelectedChkBox, ExportToExcel, GetFooterSum

    public string GetSelectedChkBox()
    {
        string KeyFinder = "";
        try
        {
            RadGrid grid = new RadGrid();

            if (GrdBudSummary.Visible == true)
            {
                grid = GrdBudSummary;
                gv_Production.Visible = false;
            }
            else
            {
                if (GrdBudSummary.Visible == true)
                {
                    grid = GrdBudSummary;
                    gv_Production.Visible = false;
                }
                else
                {
                    grid = gv_Production;
                    GrdBudSummary.Visible = false;
                }
            }

            foreach (GridItem Grd in grid.Items)
            {
                if (((CheckBox)Grd.FindControl("ChkSelect")).Checked == true)
                {
                    Label HKey = (Label)Grd.FindControl("lbl_Key_Number");
                    Session["BuyerName"] = ((Label)Grd.FindControl("LblBuyerName")).Text;
                    Session["Style"] = ((Label)Grd.FindControl("LblStyleNo")).Text;
                    KeyFinder += HKey.Text + ",";
                }
            }
        }
        catch
        {
        }
        return KeyFinder;
    }

    public void ExportToExcel()
    {
        try
        {
            DataTable dt = new DataTable();

            #region Get Datattable
            try
            {
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Sp_BudgetSummary '" + ViewState["Key_Number"] + "'").Tables[0];
            }
            catch
            {

            }
            #endregion

            //Create a dummy GridView

            dt.Columns.Remove("Key_Number");
            dt.Columns.Remove("KeyValue");
            dt.Columns.Remove("RateCOn");
            dt.Columns.Remove("Currency_type");

            dt.Columns["Premises"].SetOrdinal(0);
            dt.Columns["Final_Ship_Date"].SetOrdinal(1);
            dt.Columns["BuyerName"].SetOrdinal(2);
            dt.Columns["Brand"].SetOrdinal(3);
            dt.Columns["StyleNo"].SetOrdinal(4);
            dt.Columns["Merchant"].SetOrdinal(5);
            dt.Columns["Quantity"].SetOrdinal(6);
            dt.Columns["CutQty"].SetOrdinal(7);
            dt.Columns["Shipped_Quantity"].SetOrdinal(8);
            dt.Columns["CutPer"].SetOrdinal(9);
            dt.Columns["Avg_Rate_Nu"].SetOrdinal(10);
            dt.Columns["ECurr_Conv"].SetOrdinal(11);
            dt.Columns["BudCost"].SetOrdinal(12);
            dt.Columns["TActual"].SetOrdinal(13);
            dt.Columns["Net"].SetOrdinal(14);
            dt.Columns["NetPer"].SetOrdinal(15);
            dt.Columns["BudAmt"].SetOrdinal(16);
            dt.Columns["ActAmt"].SetOrdinal(17);
            dt.Columns["NetAmt"].SetOrdinal(18);
            dt.Columns["LeftOverAmt"].SetOrdinal(19);

            dt.Columns[1].ColumnName = "Ship. Date";
            dt.Columns[2].ColumnName = "Buyer Name";
            dt.Columns[4].ColumnName = "Style";
            dt.Columns[5].ColumnName = "Merchant";
            dt.Columns[6].ColumnName = "Order Qty";
            dt.Columns[7].ColumnName = "Cut Qty";
            dt.Columns[8].ColumnName = "Ship Qty";
            dt.Columns[9].ColumnName = "Cut To Ship. %";
            dt.Columns[10].ColumnName = "FOB";
            dt.Columns[11].ColumnName = "Conv";
            dt.Columns[12].ColumnName = "FOB (Inr)";
            dt.Columns[13].ColumnName = "Actual (Inr)";
            dt.Columns[14].ColumnName = "Net (Inr)";
            dt.Columns[15].ColumnName = "Net %";
            dt.Columns[16].ColumnName = "Sale (Lac)";
            dt.Columns[17].ColumnName = "Cost (Lac)";
            dt.Columns[18].ColumnName = "Net (Lac)";
            dt.Columns[19].ColumnName = "LeftOver (Lac)";

            GridView GridView1 = new GridView();
            GridView1.AllowPaging = false;
            GridView1.DataSource = dt;
            GridView1.DataBind();

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=BudgetingSummary.xls");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            GridView1.HeaderRow.Style.Add("background-color", "#6B696B");
            GridView1.RenderControl(hw);
            //style to format numbers to string
            string style = @"<style> .textmode { mso-number-format:\@; } </style>";
            Response.Write(style);
            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();

        }
        catch
        {

        }
    }

    public void GetFooterSum()
    {
        try
        {
            for (int i = 0; i < GrdBudSummary.Items.Count; i++)
            {
                Label lblBudAm = ((Label)GrdBudSummary.Items[i].FindControl("lblBudAm"));
                Label lblActAmt = ((Label)GrdBudSummary.Items[i].FindControl("lblActAmt"));
                Label lblNetAmt = ((Label)GrdBudSummary.Items[i].FindControl("lblNetAmt"));
                Label lblLeftAmt = ((Label)GrdBudSummary.Items[i].FindControl("lblLeftAmt"));
                Label LblOrder = (Label)GrdBudSummary.Items[i].FindControl("LblOrder");
                Label LblCutQty = (Label)GrdBudSummary.Items[i].FindControl("LblCutQty");
                Label LblShip = (Label)GrdBudSummary.Items[i].FindControl("LblShip");
                Label lblActCost = (Label)GrdBudSummary.Items[i].FindControl("lblActCost");
                Label lblNet = (Label)GrdBudSummary.Items[i].FindControl("lblNet");
                Label lbl_FOB = (Label)GrdBudSummary.Items[i].FindControl("lblBudCost");



                if (lblBudAm.Text != null && lblBudAm.Text != "")
                {
                    TotBudAm = TotBudAm + Convert.ToDecimal(lblBudAm.Text);
                }

                if (lblActAmt.Text != null && lblActAmt.Text != "")
                {
                    TotActAmt = TotActAmt + Convert.ToDecimal(lblActAmt.Text);
                }

                if (lblNetAmt.Text != null && lblNetAmt.Text != "")
                {
                    TotNetAmt = TotNetAmt + Convert.ToDecimal(lblNetAmt.Text);
                }

                if (lblLeftAmt.Text != null && lblLeftAmt.Text != "")
                {
                    TotLeftAmt = TotLeftAmt + Convert.ToDecimal(lblLeftAmt.Text);
                }

                if (LblOrder.Text != null && LblOrder.Text != "")
                {
                    TotOrdQty += +Convert.ToDecimal(LblOrder.Text);
                }

                if (LblCutQty.Text != null && LblCutQty.Text != "")
                {
                    TotCutQty += +Convert.ToDecimal(LblCutQty.Text);
                }

                if (LblShip.Text != null && LblShip.Text != "")
                {
                    TotShipQty += +Convert.ToDecimal(LblShip.Text);
                }

                if (lblActCost.Text != null && lblActCost.Text != "")
                {
                    TotalCost += +Convert.ToDecimal(lblActCost.Text);
                }

                if (lblNet.Text != null && lblNet.Text != "")
                {
                    TotalNet += +Convert.ToDecimal(lblNet.Text);
                }

                if (lbl_FOB.Text != null && lbl_FOB.Text != "")
                {
                    TotaloFOB += +Convert.ToDecimal(lbl_FOB.Text);
                }
            }
        }
        catch
        {

        }
    }

    private void AddSorting()
    {
        try
        {
            DataView dv = new DataView((DataTable)ViewState["dt"]);
            if (Session["FieldName"] != null)
            {
                dv.Sort = Session["FieldName"].ToString() + " " + Session["SortOrder"].ToString();
                ViewState["dt"] = dv.ToTable();
            }
            GrdBudSummary.DataSource = (DataTable)ViewState["dt"];
            GrdBudSummary.DataBind();
        }
        catch
        {
        }

    }

    private void AddSorting_prod()
    {
        try
        {

            DataView dv = new DataView((DataTable)ViewState["dt2"]);
            if (Session["FieldName2"] != null)
            {
                dv.Sort = Session["FieldName2"].ToString() + " " + Session["SortOrder2"].ToString();
                ViewState["dt2"] = dv.ToTable();
            }
            gv_Production.DataSource = (DataTable)ViewState["dt2"];
            gv_Production.DataBind();
        }
        catch
        {
        }
    }

    #endregion

    #region Date filtering
    protected void txt_Date_TextChanged(object sender, EventArgs e)
    {
        try
        {
            Session["SelectedDate"] = txt_Date.Text;
            Session["ProductionActive"] = "1";
            BindGrid(ViewState["Key_Number"].ToString());
        }
        catch
        {
        }
    }
    #endregion

    # region Bind OCRGrid
    public void BindGridOCR(string KeyNumber)
    {
        try
        {


            ViewState["Key_Numbers"] = KeyNumber;

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "[Sp_OCRBudgetSummary] '" + ViewState["Key_Numbers"] + "'").Tables[0];

            if (dt.Rows.Count > 0)
            {
                GvOCRPRINT.DataSource = dt;
                GvOCRPRINT.DataBind();
                DataTable = dt;
                gv_Production.DataSource = null;
                gv_Production.DataBind();
                gv_Production.Visible = false;
                GrdBudSummary.Visible = false;
                GvOCRPRINT.Visible = true;
                CustomValidator1.ValidationGroup = "ValidReq";
                CustomValidator2.ValidationGroup = "ValidReq_False";
                td_Date.Visible = false;
                img_Calender.Visible = false;
                td_Buyer.Style["width"] = "90px";
                td_Brand.Style["width"] = "85px";
                td_Style.Style["width"] = "90px";
                td_Merchant.Style["width"] = "185px";

            }

            MergeRows(GvOCRPRINT);

            //Session["LastSortName"] = "KEY";
            //Session["SortOrder"] = "Ascending";
            //Session["FieldName"] = "KEY_Number";
            //GridSortExpression expression = new GridSortExpression();
            //expression.FieldName = Session["FieldName"].ToString();
            //expression.SetSortOrder(Session["SortOrder"].ToString());
            // this.GvOCRPRINT.MasterTableView.SortExpressions.AddSortExpression(expression);
            //this.GvOCRPRINT.Rebind();


        }
        catch
        {
        }
    }
    #endregion

    #region Merging Cells of OCRGRID
    public static void MergeRows(RadGrid RadGrid1)
    {
        try
        {
            RadGrid ChkSelect = (RadGrid)RadGrid1.FindControl("ChkSelect");

            DataTable DT = (DataTable)RadGrid1.DataSource;

            DataView dv = new DataView(DT);//For getting Grouping row count


            for (int j = 0; j < RadGrid1.Items.Count; j++)
            {
                dv.RowFilter = "OCRNO='" + DT.Rows[j]["OCRNO"].ToString() + "'";
                int rowspan_count = 0;
                rowspan_count = dv.Count;
                RadGrid1.Items[j]["OCRNO"].RowSpan = rowspan_count;
                RadGrid1.Items[j]["Check"].RowSpan = rowspan_count;
                for (int i = 1; i < rowspan_count; i++)
                {
                    RadGrid1.Items[j + i]["Check"].Visible = false;
                    RadGrid1.Items[j + i]["OCRNO"].Visible = false;
                }
                j = j + rowspan_count - 1;
            }



        }
        catch { }


    }
    #endregion

    #region ClickEvent Of OCR Button
    protected void BtnOCR_Click(object sender, EventArgs e)
    {

        string KeyFinder;
        if (Session["OCPrint"].ToString() == "1")
        {
            KeyFinder = GetSelectedOCR();
        }
        else
        {
            KeyFinder = GetSelectedChkBox();
        }

        string OCRKeys = "";
        if (KeyFinder != "")
        {
            string str = "select * from OCR_Entry  where Key_Number like '%" + KeyFinder.TrimEnd(',') + "%'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
                OCRKeys = dt.Rows[0]["Key_Number"].ToString();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Please select a record')", true);
            return;

        }
        if (OCRKeys == "")
        {
            KeyFinder = KeyFinder.TrimEnd(',');
            Session["KeyNumbers"] = KeyFinder;
            // string url = "OCRPOP_UP.aspx?left=0";
            string url = "OCR_ENTRY.aspx?key=" + KeyFinder + "";
            string s = "window.open('" + url + "', 'popup_OCREntry', 'width=550,height=300,left=500,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=0');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }
        else
        {
            KeyFinder = OCRKeys.TrimEnd(',');
            Session["KeyNumbers"] = KeyFinder;
            string url = "OCRPOP_UP.aspx?left=0";
            string s = "window.open('" + url + "', 'popupOCRSUMMARY', 'width=1380,height=1000,left=100,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);

        }
        //BindGridOCR(ViewState["Key_Numbers"].ToString());
    }
    #endregion

    #region also printingBy PrintButton
    protected void ImgPrintBut_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string KeyFinder = GetSelectedChkBox();
            string str = "select * from OCR_Entry  where Key_Number like '%" + KeyFinder.TrimEnd(',') + "%'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

            KeyFinder = dt.Rows[0]["Key_Number"].ToString();

            if (KeyFinder.ToString() == "")
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;
                // string url = "OCRPOP_UP.aspx?left=0";
                string url = "OCR_ENTRY.aspx?left=0";
                string s = "window.open('" + url + "', 'popup_windowShippedDetails', 'width=580,height=300,left=500,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;
                string url = "OCRPOP_UP.aspx?left=0";
                string s = "window.open('" + url + "', 'popupOCRSUMMARY', 'width=1380,height=1000,left=100,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);

            }
            BindGridOCR(ViewState["Key_Numbers"].ToString());
        }
        catch { }
    }
    #endregion

    #region GetingSelectedOCR KeyNumber
    public string GetSelectedOCR()
    {
        string KeyFinder = "";
        string AllStyleNo = "";
        try
        {
            RadGrid grid = new RadGrid();
            grid = GvOCRPRINT;
            gv_Production.Visible = false;
            GrdBudSummary.Visible = false;

            foreach (GridItem Grd in grid.Items)
            {
                if (((CheckBox)Grd.FindControl("ChkSelect")).Checked == true)
                {
                    Label HKey = (Label)Grd.FindControl("lbl_Key_Number");
                    Session["BuyerName"] = ((Label)Grd.FindControl("LblBuyerName")).Text;
                    Session["Style"] = ((Label)Grd.FindControl("LblStyleNo")).Text;
                    KeyFinder += HKey.Text + ",";

                    AllStyleNo += ((Label)Grd.FindControl("LblStyleNo")).Text + ",";
                    Session["Style"] = AllStyleNo;
                }
            }
        }
        catch
        {
        }
        return KeyFinder;
    }
    #endregion

    #region LeftOver Click
    protected void BtnLeftOver_Click(object sender, EventArgs e)
    {
        string KeyFinder = GetSelectedChkBox();
        if (KeyFinder.ToString() != "")
        {
            KeyFinder = KeyFinder.TrimEnd(',');
            Session["KeyNumbers"] = KeyFinder;

            string url = "FabricDetails.aspx?UserControlID=1&KeyNumber=" + KeyFinder + "&PrintID=" + "" + "&ColorID=" + "" + "&MaterialID=" + "" + "&Type=3  ";
            string s = "window.open('" + url + "', 'popup_windowFabricComDetails', 'width=1280,height=700,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }
    }
    #endregion

    //public void BindMenu()
    //{
    //    RadMenuItem RadMenuA = new RadMenuItem("Order");
    //    RadMenu1.Items.Clear();
    //    RadMenu1.Items.Add(RadMenuA);

    //    RadMenuItem Child_MenuSum = new RadMenuItem("Costing Summary");
    //    RadMenuItem Child_MenuDwnldSum = new RadMenuItem("Download Costing Summary");
    //    RadMenuItem Child_MenuDet = new RadMenuItem("Detail(Acc.Summary)");
    //    RadMenuItem Child_MenuComp = new RadMenuItem("Complete Detail");
    //    RadMenuItem Child_MenuSketch = new RadMenuItem("View Sketch");
    //    RadMenuItem Child_MenuStyleDetail = new RadMenuItem("Style Detail");
    //    RadMenuItem Child_MenuBudgeting = new RadMenuItem("Budgeting Detail");
    //    RadMenuA.Items.Clear();
    //    RadMenuA.Items.Add(Child_MenuSum);
    //    RadMenuA.Items.Add(Child_MenuDwnldSum);
    //    RadMenuA.Items.Add(Child_MenuDet);
    //    RadMenuA.Items.Add(Child_MenuComp);
    //    RadMenuA.Items.Add(Child_MenuSketch);
    //    RadMenuA.Items.Add(Child_MenuStyleDetail);
    //    RadMenuA.Items.Add(Child_MenuBudgeting);

    //    //**********************Second Menu**********************
    //    RadMenuItem RadMenuB = new RadMenuItem("Inventory");
    //    RadMenuInventory.Items.Clear();
    //    RadMenuInventory.Items.Add(RadMenuB);
    //    RadMenuB.Items.Clear();
    //    RadMenuItem Child_MenuFab = new RadMenuItem("Fabric Detail");
    //    RadMenuItem Child_MenuAcc = new RadMenuItem("Accessory Detail");
    //    RadMenuItem Child_MenuLeft = new RadMenuItem("LeftOver Marking");
    //    RadMenuItem Child_MenuOCR = new RadMenuItem("OCR");


    //    RadMenuB.Items.Add(Child_MenuFab);
    //    RadMenuB.Items.Add(Child_MenuAcc);
    //    RadMenuB.Items.Add(Child_MenuOCR);
    //    RadMenuB.Items.Add(Child_MenuLeft);

    //    //**********************Third Menu**********************
    //    RadMenuItem RadMenuC = new RadMenuItem("Production");
    //    RadMenu3.Items.Clear();
    //    RadMenu3.Items.Add(RadMenuC);
    //    RadMenuItem Child_MenuMerch = new RadMenuItem("Merchant Report");
    //    RadMenuItem Child_MenuProd = null;
    //    if (Session["ProductionActive"] != null)
    //    {
    //        try
    //        {
    //            if (Session["ProductionActive"].ToString() == "0")
    //            {
    //                Child_MenuProd = new RadMenuItem("Main");
    //            }
    //            else
    //            {
    //                Child_MenuProd = new RadMenuItem("Production DPR");
    //            }
    //        }
    //        catch
    //        {
    //        }
    //    }
    //    else
    //    {
    //        Child_MenuProd = new RadMenuItem("Production DPR");
    //    }
    //    RadMenuItem Child_MenuTNA = new RadMenuItem("TNA Activities");
    //    RadMenuC.Items.Clear();
    //    RadMenuC.Items.Add(Child_MenuMerch);
    //    RadMenuC.Items.Add(Child_MenuProd);
    //    RadMenuC.Items.Add(Child_MenuTNA);

    //    //**********************Fourth Menu**********************
    //    RadMenuItem RadMenuD = new RadMenuItem("IE");
    //    RadMenu4.Items.Clear();
    //    RadMenu4.Items.Add(RadMenuD);
    //    RadMenuItem Child_LinePlan = new RadMenuItem("Line Plan");
    //    RadMenuItem Child_MenuOBRep = new RadMenuItem("OB Report");
    //    RadMenuD.Items.Clear();
    //    RadMenuD.Items.Add(Child_LinePlan);
    //    RadMenuD.Items.Add(Child_MenuOBRep);

    //    //**********************Fourth Menu**********************
    //    RadMenuItem RadMenu_G = new RadMenuItem("Sales Graph");
    //    RadMenu_Graph.Items.Clear();
    //    RadMenu_Graph.Items.Add(RadMenu_G);

    //    RadMenu_G.Items.Clear();
    //    RadMenuItem Child_MenuSaleGarph = new RadMenuItem("PremisesWise");
    //    RadMenu_G.Items.Add(Child_MenuSaleGarph);

    //    RadMenuItem Child_MenuSaleGarph2 = new RadMenuItem("BuyerWise");
    //    RadMenu_G.Items.Add(Child_MenuSaleGarph2);

    //    RadMenuItem Child_MenuSaleGarph3 = new RadMenuItem("PD MerchantWise");
    //    RadMenu_G.Items.Add(Child_MenuSaleGarph3);

    //}

    //protected void RadMenu1_ItemClick(object sender, RadMenuEventArgs e)
    //{
    //    if (e.Item.Text.Trim().ToUpper() == "Costing Summary".Trim().ToUpper())
    //    {
    //        string KeyFinder = GetSelectedChkBox();
    //        if (KeyFinder == "")
    //        {
    //            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
    //        }
    //        else
    //        {
    //            KeyFinder = KeyFinder.TrimEnd(',');
    //            Session["KeyNumbers"] = KeyFinder;
    //            string url = "StyleCostPrint.aspx?HeadData=1&Key=" + KeyFinder + "&KeyVisibility=1";
    //            string s = "window.open('" + url + "', 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
    //            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Pop up", s, true);
    //        }
    //    }
    //    else if (e.Item.Text.Trim().ToUpper() == "Download Costing Summary".Trim().ToUpper())
    //    {
    //        string KeyFinder = GetSelectedChkBox();
    //        if (KeyFinder == "")
    //        {
    //            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
    //        }
    //        else
    //        {

    //            Session["KeyNumbers"] = KeyFinder;
    //            try
    //            {
    //                DataTable dt = new DataTable();
    //                string str = " Sp_ORderSummarydata '" + KeyFinder + "'";
    //                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
    //                DataGrid1.DataSource = dt;
    //                DataGrid1.DataBind();



    //                if (DataGrid1.Rows.Count > 0)
    //                {

    //                    Response.ClearContent();
    //                    Response.Buffer = true;
    //                    Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "BuyerWise.xls"));
    //                    Response.ContentType = "application/ms-excel";
    //                    StringWriter sw = new StringWriter();
    //                    HtmlTextWriter htw = new HtmlTextWriter(sw);
    //                    DataGrid1.Visible = true;
    //                    DataGrid1.AllowPaging = false;
    //                    DataGrid1.HeaderRow.Style.Add("background-color", "#6B696B");
    //                    DataGrid1.RenderControl(htw);
    //                    Response.Write(sw.ToString());
    //                    Response.Flush();
    //                    Response.End();
    //                    DataGrid1.Visible = false;

    //                }
    //                else
    //                {
    //                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "key_name", "alert('No Data to Download')", true);
    //                }
    //            }
    //            catch
    //            {
    //            }
    //        }
    //    }
    //    else
    //        if (e.Item.Text.Trim().ToUpper() == "Detail(Acc.Summary)".Trim().ToUpper())
    //        {
    //            string KeyFinder = GetSelectedChkBox();
    //            if (KeyFinder == "")
    //            {
    //                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
    //            }
    //            else
    //            {
    //                KeyFinder = KeyFinder.TrimEnd(',');
    //                Session["KeyNumbers"] = KeyFinder;
    //                string url = "ShippedDetailsConsolidated.aspx?left=1";
    //                string s = "window.open('" + url + "', 'popup_windowShippedDetails', 'width=1380,height=730,left=30,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
    //                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
    //            }
    //        }
    //        else
    //            if (e.Item.Text.Trim().ToUpper() == "Complete Detail".Trim().ToUpper())
    //            {
    //                string KeyFinder = GetSelectedChkBox();
    //                if (KeyFinder == "")
    //                {
    //                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
    //                }
    //                else
    //                {
    //                    KeyFinder = KeyFinder.TrimEnd(',');
    //                    Session["KeyNumbers"] = KeyFinder;
    //                    string url = "ShippedDetails.aspx?left=0";
    //                    string s = "window.open('" + url + "', 'popup_windowShippedDetails', 'width=1380,height=730,left=30,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
    //                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
    //                }
    //            }
    //            else
    //                if (e.Item.Text.Trim().ToUpper() == "View Sketch".Trim().ToUpper())
    //                {
    //                    string KeyFinder = GetSelectedChkBox();
    //                    if (KeyFinder.ToString() == "")
    //                    {
    //                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
    //                    }
    //                    else
    //                    {
    //                        KeyFinder = KeyFinder.TrimEnd(',');
    //                        Session["KeyNumbers"] = KeyFinder;

    //                        string url = "Popup/buyerwise-performance-popup.aspx?KeyNumbers=" + KeyFinder + "&Check=ViewSketch";
    //                        string s = "window.open('" + url + "', 'PopupSketch', 'width=1350,height=600,left=30,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    //                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
    //                    }
    //                }
    //                else
    //                    if (e.Item.Text.Trim().ToUpper() == "Style Detail".Trim().ToUpper())
    //                    {
    //                        string KeyFinder = GetSelectedChkBox();
    //                        if (KeyFinder == "")
    //                        {
    //                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
    //                        }
    //                        else
    //                        {
    //                            KeyFinder = KeyFinder.TrimEnd(',');
    //                            Session["KeyNumbers"] = KeyFinder;
    //                            string url = "Popup/buyerwise-performance-popup.aspx?KeyNumbers=" + KeyFinder + "&Check=StyleDetail";
    //                            string s = "window.open('" + url + "', 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
    //                            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Pop up", s, true);
    //                        }
    //                    }
    //                    else
    //                        if (e.Item.Text.Trim().ToUpper() == "Budgeting Detail".Trim().ToUpper())
    //                        {
    //                            string KeyFinder = GetSelectedChkBox();
    //                            if (KeyFinder == "")
    //                            {
    //                                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
    //                            }
    //                            else
    //                            {

    //                                KeyFinder = KeyFinder.TrimEnd(',');
    //                                Session["KeyNumbers"] = KeyFinder;

    //                                string url = "../Production/Popup/OBPopUp.aspx?Report=1";
    //                                string s = "window.open('" + url + "', 'popup_windowPro', 'width=1400,height=800,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    //                                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
    //                            }
    //                        }
    //}

    //protected void RadMenu2_ItemClick(object sender, RadMenuEventArgs e)
    //{
    //    string KeyFinder = "";

    //    if (e.Item.Text.Trim().ToUpper() == "Fabric Detail".Trim().ToUpper())
    //    {
    //        KeyFinder = GetSelectedChkBox();
    //        if (KeyFinder == "")
    //        {
    //            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);

    //        }
    //        else
    //        {
    //            KeyFinder = KeyFinder.TrimEnd(',');
    //            Session["KeyNumbers"] = KeyFinder;
    //            string url = "Popup/ShippedProductionSummary.aspx?KeyNumber=" + KeyFinder + "&Type=F";
    //            string s = "window.open('" + url + "', 'ShippedProductionSummaryFab', 'width=1350,height=700,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
    //            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
    //        }

    //    }
    //    else
    //        if (e.Item.Text.Trim().ToUpper() == "Accessory Detail".Trim().ToUpper())
    //        {
    //            KeyFinder = GetSelectedChkBox();
    //            if (KeyFinder == "")
    //            {
    //                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);

    //            }
    //            else
    //            {
    //                KeyFinder = KeyFinder.TrimEnd(',');
    //                Session["KeyNumbers"] = KeyFinder;
    //                string url = "Popup/ShippedProductionSummary.aspx?KeyNumber=" + KeyFinder + "&Type=A";
    //                string s = "window.open('" + url + "', 'ShippedProductionSummaryAcc', 'width=1080,height=700,left=5,top=50,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
    //                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
    //            }


    //        }
    //        else
    //            if (e.Item.Text.Trim().ToUpper() == "OCR".Trim().ToUpper())
    //            {
    //                CheckKey = GetSelectedChkBox();
    //                if (CheckKey == "")
    //                {
    //                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
    //                    return;
    //                }

    //                if (Session["OCPrint"].ToString() == "1")
    //                {
    //                    KeyFinder = GetSelectedOCR();
    //                }
    //                else
    //                {
    //                    KeyFinder = GetSelectedChkBox();
    //                }

    //                string OCRKeys = "";
    //                if (KeyFinder != "")
    //                {
    //                    string str = "select * from OCR_Entry  where Key_Number like '%" + KeyFinder.TrimEnd(',') + "%'";
    //                    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
    //                    if (dt.Rows.Count > 0)
    //                        OCRKeys = dt.Rows[0]["Key_Number"].ToString();
    //                }
    //                else
    //                {
    //                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
    //                    return;

    //                }
    //                if (OCRKeys == "")
    //                {
    //                    KeyFinder = KeyFinder.TrimEnd(',');
    //                    Session["KeyNumbers"] = KeyFinder;
    //                    string url = "OCR_ENTRY.aspx?key=" + KeyFinder + "";
    //                    string s = "window.open('" + url + "', 'popup_OCREntry', 'width=550,height=300,left=500,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=0');";
    //                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
    //                }
    //                else
    //                {
    //                    KeyFinder = OCRKeys.TrimEnd(',');
    //                    Session["KeyNumbers"] = KeyFinder;
    //                    string url = "OCRPOP_UP.aspx?left=0";
    //                    string s = "window.open('" + url + "', 'popupOCRSUMMARY', 'width=1380,height=1000,left=100,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
    //                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);

    //                }
    //            }
    //            else
    //                if (e.Item.Text.Trim().ToUpper() == "LeftOver Marking".Trim().ToUpper())
    //                {

    //                    KeyFinder = GetSelectedChkBox();
    //                    if (KeyFinder == "")
    //                    {
    //                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
    //                        return;
    //                    }
    //                    else
    //                    {
    //                        KeyFinder = KeyFinder.TrimEnd(',');
    //                        Session["KeyNumbers"] = KeyFinder;


    //                        string url = "FabricDetails.aspx?UserControlID=1&KeyNumber=" + KeyFinder + "&PrintID=" + "" + "&ColorID=" + "" + "&MaterialID=" + "" + "&Type=3  ";
    //                        string s = "window.open('" + url + "', 'popup_windowFabricComDetails', 'width=1550,height=700,left=20,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
    //                        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);



    //                    }
    //                }



    //}

    //protected void RadMenu3_ItemClick(object sender, RadMenuEventArgs e)
    //{

    //    if (e.Item.Text.Trim().ToUpper() == "Merchant Report".Trim().ToUpper())
    //    {
    //        string KeyFinder = GetSelectedChkBox();
    //        if (KeyFinder == "")
    //        {
    //            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
    //            return;
    //        }
    //        else
    //        {
    //            KeyFinder = KeyFinder.TrimEnd(',');
    //            Session["KeyNumbers"] = KeyFinder;
    //            string url = "Popup/MerchantPopup.aspx?KeyNumber=" + KeyFinder + "&ControlType=0";
    //            string s = "window.open('" + url + "', 'popup_windowFabricComDetails', 'width=1520,height=700,left=20,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
    //            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
    //        }
    //    }
    //    else
    //        if (e.Item.Text.Trim().ToUpper() == "Production DPR".Trim().ToUpper() || e.Item.Text.Trim().ToUpper() == "Main".Trim().ToUpper())
    //        {
    //            if (Session["ProductionActive"] != null)
    //            {
    //                if (Session["ProductionActive"].ToString() == "0")
    //                {
    //                    Session["SelectedDate"] = null;
    //                    GrdBudSummary.Visible = false;
    //                    gv_Production.Visible = true;

    //                    e.Item.Text = "Main";
    //                    Session["ProductionActive"] = "1";
    //                }
    //                else
    //                {
    //                    GrdBudSummary.Visible = true;
    //                    gv_Production.Visible = false;
    //                    Session["ProductionActive"] = "0";
    //                    e.Item.Text = "Production DPR";
    //                }
    //            }
    //            else
    //            {
    //                Session["SelectedDate"] = null;
    //                GrdBudSummary.Visible = false;
    //                gv_Production.Visible = true;

    //                e.Item.Text = "Main";
    //                Session["ProductionActive"] = "1";
    //            }
    //            BindGrid(ViewState["Key_Number"].ToString());

    //        }
    //        else
    //            if (e.Item.Text.Trim().ToUpper() == "TNA Activities".Trim().ToUpper())
    //            {
    //                string KeyFinder = GetSelectedChkBox();
    //                if (KeyFinder == "")
    //                {
    //                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
    //                    return;
    //                }
    //                else
    //                {
    //                    KeyFinder = KeyFinder.TrimEnd(',');
    //                    Session["KeyNumbers"] = KeyFinder;

    //                    string url = "TnAStatusPopup.aspx?key_Number=" + KeyFinder + "";
    //                    string s = "window.open('" + url + "', 'popup_windowPro', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    //                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
    //                }

    //            }

    //}

    //protected void RadMenu4_ItemClick(object sender, RadMenuEventArgs e)
    //{

    //    if (e.Item.Text.Trim().ToUpper() == "Line Plan".Trim().ToUpper())
    //    {
    //        string StyleNo = GetSelectedStyle();
    //        if (StyleNo == "")
    //        {
    //            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);

    //        }
    //        else
    //            if (StyleNo.ToString() != "")
    //            {

    //                string url = "../Production/Popup/PopLinePlan.aspx?StyleNo=" + StyleNo + "";
    //                string s = "window.open('" + url + "', 'Popup', 'width=1100,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    //                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
    //            }
    //    }
    //    else if (e.Item.Text.Trim().ToUpper() == "OB Report".Trim().ToUpper())
    //    {

    //        string url = "../Production/Popup/OBPopUp.aspx";
    //        string s = "window.open('" + url + "', 'popup_windowPro', 'width=1400,height=800,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    //        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);

    //    }

    //}

    //protected void RadMenu_Graph_ItemClick(object sender, RadMenuEventArgs e)
    //{
    //    if (e.Item.Text.Trim().ToUpper() == "PremisesWise".Trim().ToUpper())
    //    {
    //        string url = "../Production/Popup/Graph_Popup.aspx?Mode=Premises";
    //        string s = "window.open('" + url + "', 'Popup', 'width=860,height=630,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    //        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
    //    }

    //    if (e.Item.Text.Trim().ToUpper() == "BuyerWise".Trim().ToUpper())
    //    {
    //        string url = "../Production/Popup/Graph_Popup.aspx?Mode=Buyer";
    //        string s = "window.open('" + url + "', 'Popup', 'width=860,height=630,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    //        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
    //    }

    //    if (e.Item.Text.Trim().ToUpper() == "PD MerchantWise".Trim().ToUpper())
    //    {
    //        string url = "../Production/Popup/Graph_Popup.aspx?Mode=PD";
    //        string s = "window.open('" + url + "', 'Popup', 'width=860,height=630,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
    //        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
    //    }

    //}

    public string GetSelectedStyle()
    {
        string StyleNo = "";
        try
        {
            RadGrid grid = new RadGrid();

            if (GrdBudSummary.Visible == true)
            {
                grid = GrdBudSummary;
                gv_Production.Visible = false;
            }
            else
            {
                grid = gv_Production;
                GrdBudSummary.Visible = false;
            }


            foreach (GridItem Grd in grid.Items)
            {
                if (((CheckBox)Grd.FindControl("ChkSelect")).Checked == true)
                {
                    Label HKey = (Label)Grd.FindControl("lbl_Key_Number");
                    Session["BuyerName"] = ((Label)Grd.FindControl("LblBuyerName")).Text;
                    Session["Style"] = ((Label)Grd.FindControl("LblStyleNo")).Text;
                    StyleNo += ((Label)Grd.FindControl("LblStyleNo")).Text + ",";
                }
            }
        }
        catch
        {
        }
        return StyleNo;
    }

    public void BindMenu()
    {
        try
        {
            string IPAddress = "";
            if (Session["IPAddress"] != null)
                IPAddress = Session["IPAddress"].ToString();
            else
                Response.Redirect("../Default.aspx");


            string str = "select ID,Parent_Name,Child_Name,isnull(SubChild_Name,'') SubChild_Name,isnull(SubSubChild_Name,'') SubSubChild_Name  from OL_BudgetingMenu ";
            str += " where Is_Active=1 AND Is_Deleted=0 Order By Parent_OrderNo ASC,Child_OrderNo ASC,SUBChild_OrderNo,SubSubChild_Name ASC ";
            str += " select Is_Active from Ol_IPAddressPermissions where IP_Address='" + IPAddress + "' AND UPPER(LTRIM(RTRIM(PageName)))='BUYERWISE-PERFORMANCE' ";

            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

            //int Is_Active = 0;
            //if (ds.Tables[1].Rows.Count > 0 && ds.Tables[1] != null)
            //    Is_Active = Convert.ToInt32(ds.Tables[1].Rows[0]["Is_Active"]);

            //if (Is_Active == 1)
            //{
            DataTable dt_Child = ds.Tables[0];
            #region Remove Permission (Which Are Not Accessable to Login User)

            for (int x = dt_Child.Rows.Count - 1; x >= 0; x--)
            {
                if (dt_Child.Rows[x]["SubChild_Name"].ToString().Trim() == "")
                {
                    if (Permissions.Contains(dt_Child.Rows[x]["Child_Name"].ToString().Trim().ToUpper()))
                    {
                    }
                    else
                    {
                        dt_Child.Rows.RemoveAt(x);
                        //if (x == 0)
                        //    x = 0;
                        //else
                        //    x = x - 1;
                    }
                }
                else
                {
                    if (Permissions.Contains(dt_Child.Rows[x]["SubChild_Name"].ToString().Trim().ToUpper()))
                    {
                    }
                    else
                    {
                        dt_Child.Rows.RemoveAt(x);
                        //if (x == 0)
                        //    x = 0;
                        //else
                        //    x = x - 1;
                    }
                }
            }

            #endregion

            string lastmenu = string.Empty;

            DataTable dt_Parent = dt_Child.DefaultView.ToTable(true, "Parent_Name");
            RadMenu_Bud.Items.Clear();

            for (int i = 0; i < dt_Parent.Rows.Count; i++)
            {
                #region 1st Level
                RadMenuItem item_Parent = new RadMenuItem(dt_Parent.Rows[i]["Parent_Name"].ToString());
                RadMenu_Bud.Items.Add(item_Parent);

                DataView dv = new DataView(dt_Child);
                dv.RowFilter = "Parent_Name = '" + dt_Parent.Rows[i]["Parent_Name"].ToString() + "'";

                DataTable dt_ChildMenu = dv.ToTable().DefaultView.ToTable(true, "Child_Name");
                #endregion

                for (int j = 0; j < dt_ChildMenu.Rows.Count; j++)
                {
                    #region 2nd Level
                    RadMenuItem item_Child = new RadMenuItem(dt_ChildMenu.Rows[j]["Child_Name"].ToString());
                    item_Parent.Items.Add(item_Child);

                    DataView dvData = new DataView(dt_Child);
                    dvData.RowFilter = "Child_Name = '" + dt_ChildMenu.Rows[j]["Child_Name"].ToString() + "'";

                    DataTable dt_SubChild = dvData.ToTable();
                    #endregion

                    if (dvData.Count > 1)
                    {
                        for (int k = 0; k < dt_SubChild.Rows.Count; k++)
                        {
                            #region 3rd Level
                            string subchild = "";
                            if (lastmenu == dt_SubChild.Rows[k]["SubChild_Name"].ToString())
                                continue;

                            lastmenu = dt_SubChild.Rows[k]["SubChild_Name"].ToString();
                            if (dt_SubChild.Rows[k]["ID"].ToString() == "38" || dt_SubChild.Rows[k]["ID"].ToString() == "39" || dt_SubChild.Rows[k]["ID"].ToString() == "40")
                                subchild = dt_SubChild.Rows[k]["SubChild_Name"].ToString().Replace("UNSHIPPED ORDERS", "");
                            else
                                subchild = dt_SubChild.Rows[k]["SubChild_Name"].ToString();

                            RadMenuItem item_SubChild = new RadMenuItem(subchild);
                            item_SubChild.Value = dt_SubChild.Rows[k]["ID"].ToString();
                            item_Child.Items.Add(item_SubChild);

                            #endregion


                            #region 4nd Level

                            DataView dvdvData = new DataView(dt_Child);
                            dvdvData.RowFilter = "SubChild_Name = '" + dt_SubChild.Rows[k]["SubChild_Name"].ToString() + "' ";

                            dvdvData.Sort = " SubSubChild_Name Asc";

                            DataTable dt_SubSubChild = dvdvData.ToTable();
                            #endregion

                            if (dvdvData.Count > 1)
                            {
                                for (int z = 0; z < dt_SubSubChild.Rows.Count; z++)
                                {
                                    #region 4rd Level
                                    string SubSubChild = "";
                                    SubSubChild = dt_SubSubChild.Rows[z]["SubSubChild_Name"].ToString();

                                    RadMenuItem item_SubSubChild = new RadMenuItem(SubSubChild);
                                    item_SubSubChild.Value = dt_SubSubChild.Rows[z]["ID"].ToString();
                                    item_SubChild.Items.Add(item_SubSubChild);
                                    #endregion
                                }
                            }
                        }
                    }

                }
            }
            //}
        }
        catch
        {
        }

    }

    protected void RadMenu_Bud_ItemClick(object sender, RadMenuEventArgs e)
    {
        string KeyFinder = "";
        if (e.Item.Value.Trim().ToUpper() == "28".Trim().ToUpper())
        {
            #region Sales Graph : PREMISESWISE
            string url = "../ShippedOrders/Graph/SalesGraph/DefaultPopup.aspx?Mode=Premises";
            string s = "window.open('" + url + "', 'Popup', 'width=860,height=630,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            #endregion
        }
        else if (e.Item.Value.Trim().ToUpper() == "29".Trim().ToUpper())
        {
            #region Sales Graph : BUYERWISE
            string url = "../ShippedOrders/Graph/SalesGraph/DefaultPopup.aspx?Mode=Buyer";
            string s = "window.open('" + url + "', 'Popup', 'width=860,height=630,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            #endregion
        }
        else if (e.Item.Value.Trim().ToUpper() == "30".Trim().ToUpper())
        {
            #region Sales Graph : PD MERCHANTWISE
            string url = "../ShippedOrders/Graph/SalesGraph/DefaultPopup.aspx?Mode=PD";
            string s = "window.open('" + url + "', 'Popup', 'width=860,height=630,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            #endregion
        }
        else if (e.Item.Text.Trim().ToUpper() == "SHIPMENT QUANTITY".Trim().ToUpper())
        {
            #region Shipment Analysis Graph
            string url = "../ShippedOrders/Graph/SalesGraph/DefaultPopup.aspx?Mode=Shipment";
            string s = "window.open('" + url + "', 'Popup', 'width=860,height=630,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            #endregion
        }
        else if (e.Item.Value.Trim().ToUpper() == "38".Trim().ToUpper())
        {
            #region PREMISESWISE UNSHIPPED ORDERS
            string url = "../ShippedOrders/Graph/UnShippedOrders/DefaultPopup.aspx?&Mode=";
            string s = "window.open('" + url + "', 'Popup', 'width=860,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            //string url = "../Production/Order_Qty_Graph/Default.aspx?&Mode=PREMISESWISE";
            //string s = "window.open('" + url + "', 'Popup', 'width=860,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
            //ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            #endregion
        }

        else if (e.Item.Value.Trim().ToUpper() == "39".Trim().ToUpper())
        {
            #region BUYERWISE UNSHIPPED ORDERS
            string url = "../ShippedOrders/Graph/UnShippedOrders/DefaultPopup.aspx?&Mode=BUYERWISE";
            string s = "window.open('" + url + "', 'Popup', 'width=860,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            #endregion
        }
        else if (e.Item.Value.Trim().ToUpper() == "40".Trim().ToUpper())
        {
            #region PD MERCHANTWISE UNSHIPPED ORDERS
            string url = "../ShippedOrders/Graph/UnShippedOrders_MerchantWise/DefaultPopup.aspx?&Mode=MERCHANTWISE";
            string s = "window.open('" + url + "', 'Popup', 'width=860,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            #endregion
        }
        else if (e.Item.Text.Trim().ToUpper() == "SHIPMENT COMPARISON".Trim().ToUpper())
        {
            #region SHIPMENT COMPARISON
            string url = "../ShippedOrders/Graph/ShipmentComparision/DefaultPopup.aspx";
            string s = "window.open('" + url + "', 'Pop2up', 'width=860,height=650,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
            ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            #endregion
        }
        else if (e.Item.Text.Trim().ToUpper() == "COSTING SUMMARY".Trim().ToUpper())
        {
            #region Order
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
            }
            else
            {
                KeyFinder = KeyFinder.Replace("'", "");
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;
                string url = "StyleCostPrint.aspx?HeadData=1&Key=" + KeyFinder + "&KeyVisibility=1";
                string s = "window.open('" + url + "', 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Pop up", s, true);
            }
            #endregion
        }
        else if (e.Item.Text.Trim().ToUpper() == "DOWNLOAD COSTING SUMMARY".Trim().ToUpper())
        {
            #region Order
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
            }
            else
            {
                Session["KeyNumbers"] = KeyFinder;
                try
                {
                    DataTable dt = new DataTable();
                    string str = " Sp_ORderSummarydata '" + KeyFinder + "'";
                    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                    DataGrid1.DataSource = dt;
                    DataGrid1.DataBind();



                    if (DataGrid1.Rows.Count > 0)
                    {

                        Response.ClearContent();
                        Response.Buffer = true;
                        Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "BuyerWise.xls"));
                        Response.ContentType = "application/ms-excel";
                        StringWriter sw = new StringWriter();
                        HtmlTextWriter htw = new HtmlTextWriter(sw);
                        DataGrid1.Visible = true;
                        DataGrid1.AllowPaging = false;
                        DataGrid1.HeaderRow.Style.Add("background-color", "#6B696B");
                        DataGrid1.RenderControl(htw);
                        Response.Write(sw.ToString());
                        Response.Flush();
                        Response.End();
                        DataGrid1.Visible = false;

                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "key_name", "alert('No Data to Download')", true);
                    }
                }
                catch
                {
                }
            }
            #endregion
        }
        else if (e.Item.Text.Trim().ToUpper() == "DETAIL (ACC.SUMMARY)".Trim().ToUpper())
        {
            #region Order
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;
                string url = "ShippedDetailsConsolidated.aspx?left=1";
                string s = "window.open('" + url + "', 'popup_windowShippedDetails', 'width=1380,height=730,left=30,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }
        else if (e.Item.Text.Trim().ToUpper() == "COMPLETE DETAIL".Trim().ToUpper())
        {
            #region Order
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;
                string url = "ShippedDetails.aspx?left=0&Key_number=" + KeyFinder + "";
                string s = "window.open('" + url + "', 'popup_windowShippedDetails', 'width=1380,height=730,left=30,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }
        else if (e.Item.Text.Trim().ToUpper() == "COMPLETE DETAIL (VIEW)".Trim().ToUpper())
        {
            #region Order
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
            }
            else
            {
                Session["KeyNumbers"] = KeyFinder;
                string url = "Popup/ShippedDetailsNew.aspx?left=0&Key_number=" + KeyFinder + "";
                string s = "window.open('" + url + "', 'popup_windowShippedDetailsHTML', 'width=1380,height=730,left=30,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }
        else if (e.Item.Text.Trim().ToUpper() == "VIEW SKETCH".Trim().ToUpper())
        {
            #region Order
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder.ToString() == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;

                string url = "Popup/buyerwise-performance-popup.aspx?KeyNumbers=" + KeyFinder + "&Check=ViewSketch";
                string s = "window.open('" + url + "', 'PopupSketch', 'width=1350,height=600,left=30,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }
        else if (e.Item.Text.Trim().ToUpper() == "STYLE DETAIL".Trim().ToUpper())
        {
            #region Order
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;
                string url = "Popup/buyerwise-performance-popup.aspx?KeyNumbers=" + KeyFinder + "&Check=StyleDetail";
                string s = "window.open('" + url + "', 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Pop up", s, true);
            }
            #endregion
        }
        else if (e.Item.Text.Trim().ToUpper() == "BUDGETING DETAIL".Trim().ToUpper())
        {
            #region Order
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
            }
            else
            {

                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;

                string url = "../ExportOrder/Report/Budgeting/DefaultPopup.aspx?Report=1&Key_Number=" + KeyFinder + "";
                string s = "window.open('" + url + "', 'popup_windowPro', 'width=1400,height=800,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }
        else if (e.Item.Text.Trim().ToUpper() == "OCR REPORT".Trim().ToUpper())
        {
            #region Order
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
            }
            else
            {

                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;

                string url = "../ShippedOrders/Report/KeyNo_Detail/Default.aspx?Key_number=" + KeyFinder + "";
                string s = "window.open('" + url + "', 'popup_windowPro', 'width=850,height=900,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }
        if (e.Item.Value.Trim().ToUpper() == "44".Trim().ToUpper()) //Fabric PO
        {//e.Item.Text.Trim().ToUpper() == "FABRIC DETAIL".Trim().ToUpper()
            #region Invertory
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);

            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;
                string url = "Popup/ShippedProductionSummary.aspx?KeyNumber=" + KeyFinder + "&Type=F";
                string s = "window.open('" + url + "', 'ShippedProductionSummaryFab', 'width=1350,height=700,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }
        else if (e.Item.Value.Trim().ToUpper() == "45".Trim().ToUpper()) // Fabric GRN
        { //e.Item.Text.Trim().ToUpper() == "ACCESSORY DETAIL".Trim().ToUpper()
            #region Invertory
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;
                string url = "../ShippedOrders/Report/Keynumber_wise_GRN_ISSUE/ProcessFabAccLaser.aspx?KeyNumber=" + KeyFinder + "&MatType=F&Type=GRN";
                string s = "window.open('" + url + "', 'ShippedProductionSummaryAcc', 'width=1080,height=700,left=5,top=50,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }
        else if (e.Item.Value.Trim().ToUpper() == "46".Trim().ToUpper()) // Fabric Issue
        { //e.Item.Text.Trim().ToUpper() == "ACCESSORY DETAIL".Trim().ToUpper()
            #region Invertory
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;
                string url = "../ShippedOrders/Report/Keynumber_wise_GRN_ISSUE/ProcessFabAccLaser.aspx?KeyNumber=" + KeyFinder + "&MatType=F&Type=ISSUE";
                string s = "window.open('" + url + "', 'ShippedProductionSummaryAcc', 'width=1080,height=700,left=5,top=50,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }
        else if (e.Item.Value.Trim().ToUpper() == "47".Trim().ToUpper()) // Fabric Grn Return
        { //e.Item.Text.Trim().ToUpper() == "ACCESSORY DETAIL".Trim().ToUpper()
            #region Invertory
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;
                string url = "../ShippedOrders/Report/Keynumber_wise_GRN_ISSUE/ProcessFabAccLaser.aspx?KeyNumber=" + KeyFinder + "&MatType=F&Type=";
                string s = "window.open('" + url + "', 'ShippedProductionSummaryAcc', 'width=1080,height=700,left=5,top=50,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }
        else if (e.Item.Value.Trim().ToUpper() == "48".Trim().ToUpper())  // Accessory PO
        { //e.Item.Text.Trim().ToUpper() == "ACCESSORY DETAIL".Trim().ToUpper()
            #region Invertory
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;
                string url = "Popup/ShippedProductionSummary.aspx?KeyNumber=" + KeyFinder + "&Type=A";
                string s = "window.open('" + url + "', 'ShippedProductionSummaryAcc', 'width=1080,height=700,left=5,top=50,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }
        else if (e.Item.Value.Trim().ToUpper() == "49".Trim().ToUpper())  // Accessory GRN
        { //e.Item.Text.Trim().ToUpper() == "ACCESSORY DETAIL".Trim().ToUpper()
            #region Invertory
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;
                string url = "../ShippedOrders/Report/Keynumber_wise_GRN_ISSUE/ProcessFabAccLaser.aspx?KeyNumber=" + KeyFinder + "&MatType=A&Type=GRN";
                string s = "window.open('" + url + "', 'ShippedProductionSummaryAcc', 'width=1080,height=700,left=5,top=50,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }
        else if (e.Item.Value.Trim().ToUpper() == "50".Trim().ToUpper())  // Accessory ISSUE
        { //e.Item.Text.Trim().ToUpper() == "ACCESSORY DETAIL".Trim().ToUpper()
            #region Invertory
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;
                string url = "../ShippedOrders/Report/Keynumber_wise_GRN_ISSUE/ProcessFabAccLaser.aspx?KeyNumber=" + KeyFinder + "&MatType=A&Type=ISSUE";
                string s = "window.open('" + url + "', 'ShippedProductionSummaryAcc', 'width=1080,height=700,left=5,top=50,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }
        else if (e.Item.Value.Trim().ToUpper() == "51".Trim().ToUpper())  // Accessory GRN RETURN
        { //e.Item.Text.Trim().ToUpper() == "ACCESSORY DETAIL".Trim().ToUpper()
            #region Invertory
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;
                string url = "../ShippedOrders/Report/Keynumber_wise_GRN_ISSUE/ProcessFabAccLaser.aspx?KeyNumber=" + KeyFinder + "&MatType=A&Type=";
                string s = "window.open('" + url + "', 'ShippedProductionSummaryAcc', 'width=1080,height=700,left=5,top=50,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }
        else if (e.Item.Text.Trim().ToUpper() == "OCR".Trim().ToUpper())
        {
            #region Invertory
            CheckKey = GetSelectedChkBox();
            if (CheckKey == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
                return;
            }

            if (Session["OCPrint"].ToString() == "1")
            {
                KeyFinder = GetSelectedOCR();
            }
            else
            {
                KeyFinder = GetSelectedChkBox();
            }

            string OCRKeys = "";
            if (KeyFinder != "")
            {
                string str = "select * from OCR_Entry  where Key_Number like '%" + KeyFinder.TrimEnd(',') + "%'";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                if (dt.Rows.Count > 0)
                    OCRKeys = dt.Rows[0]["Key_Number"].ToString();
            }
            else
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
                return;

            }
            if (OCRKeys == "")
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;
                string url = "OCR_ENTRY.aspx?key=" + KeyFinder + "";
                string s = "window.open('" + url + "', 'popup_OCREntry', 'width=550,height=300,left=500,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=0');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            else
            {
                KeyFinder = OCRKeys.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;
                string url = "OCRPOP_UP.aspx?left=0";
                string s = "window.open('" + url + "', 'popupOCRSUMMARY', 'width=1380,height=1000,left=100,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);

            }
            #endregion
        }
        else if (e.Item.Text.Trim().ToUpper() == "LEFTOVER MARKING".Trim().ToUpper())
        {
            #region Invertory
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
                return;
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;


                string url = "FabricDetails.aspx?UserControlID=1&KeyNumber=" + KeyFinder + "&PrintID=" + "" + "&ColorID=" + "" + "&MaterialID=" + "" + "&Type=3  ";
                string s = "window.open('" + url + "', 'popup_windowFabricComDetails', 'width=1550,height=700,left=20,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);



            }
            #endregion
        }

        if (e.Item.Value.Trim().ToUpper() == "56".Trim().ToUpper())
        {
            #region Invertory
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
                return;
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;

                string url = "../ShippedOrders/Report/Fab_Sum_After_Shipped/Fab_SumAfterCutting.aspx?Key_number=" + KeyFinder;
                string s = "window.open('" + url + "', 'popup_windowFabricComDetails', 'width=1250,height=500,left=20,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }


        if (e.Item.Value.Trim().ToUpper() == "59".Trim().ToUpper())
        {
            #region Invertory
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
                return;
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;

                string url = "../ShippedOrders/Report/Fab_Sum_After_Shipped/Final_Fabric/Default.aspx?Key_number=" + KeyFinder;
                string s = "window.open('" + url + "', 'popup_windowFabricComDetails', 'width=1250,height=500,left=20,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }


        if (e.Item.Text.Trim().ToUpper() == "FABRIC DATA".Trim().ToUpper())
        {
            #region Invertory
            KeyFinder = GetSelectedChkBox();

            //  HFdate
            //HTodate

            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
                return;
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;

                string url = "../ShippedOrders/Report/MaterialAnalysis/Default.aspx?Key_number=" + KeyFinder + "&FDate=" + HFdate.Value + "&Todate=" + HTodate.Value + "";
                string s = "window.open('" + url + "', 'popup_windowFabricComDetails', 'width=650,height=500,left=20,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }

        //if (e.Item.Text.Trim().ToUpper() == "AFTER CUT".Trim().ToUpper())
        //{
        //    #region Invertory
        //    KeyFinder = GetSelectedChkBox();
        //    if (KeyFinder == "")
        //    {
        //        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
        //        return;
        //    }
        //    else
        //    {
        //        KeyFinder = KeyFinder.TrimEnd(',');
        //        Session["KeyNumbers"] = KeyFinder;

        //        string url = "../ShippedOrders/Report/Fab_Sum_Before_Cut/FabricDet.aspx?Key_Number=" + KeyFinder;
        //        string s = "window.open('" + url + "', 'popup_windowFabricComDetails', 'width=1250,height=500,left=20,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
        //        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
        //    }
        //    #endregion
        //}

        if (e.Item.Value.Trim().ToUpper() == "55".Trim().ToUpper())
        {
            #region Invertory
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
                return;
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;

                string url = "../ShippedOrders/Report/Fab_Sum_Before_Cut/FabricDet.aspx?Key_Number=" + KeyFinder;
                string s = "window.open('" + url + "', 'popup_windowFabricComDetails', 'width=1250,height=500,left=20,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }

        if (e.Item.Value.Trim().ToUpper() == "58".Trim().ToUpper())
        {
            #region Invertory
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
                return;
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;

                string url = "../ShippedOrders/Report/Fab_Sum_Before_Cut/Final_Fabric/Default.aspx?Key_Number=" + KeyFinder;
                string s = "window.open('" + url + "', 'popup_windowFabricComDetails', 'width=1250,height=500,left=20,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }


        if (e.Item.Text.Trim().ToUpper() == "AFTER FIT".Trim().ToUpper())
        {
            #region Invertory
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
                return;
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;

                string url = "../ShippedOrders/Report/Fab_Sum_Before_Fit/FabricDet.aspx?Key_Number=" + KeyFinder;
                string s = "window.open('" + url + "', 'popup_windowFabricComDetails', 'width=1250,height=500,left=20,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }

        if (e.Item.Text.Trim().ToUpper() == "AFTER PP".Trim().ToUpper())
        {
            #region Invertory
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
                return;
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;

                string url = "../ShippedOrders/Report/Fab_Sum_After_PP/FabricDet.aspx?Key_Number=" + KeyFinder;
                string s = "window.open('" + url + "', 'popup_windowFabricComDetails', 'width=1250,height=500,left=20,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }

        if (e.Item.Text.Trim().ToUpper() == "FINAL EXCEL".Trim().ToUpper())
        {
            #region Invertory
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
                return;
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;

                string url = "../ShippedOrders/Report/Fab_FinalExcel/Default.aspx?Key_Number=" + KeyFinder;
                string s = "window.open('" + url + "', 'popup_windowFabricComDetails', 'width=1250,height=500,left=20,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);

                
            }
            #endregion
        }

        if (e.Item.Text.Trim().ToUpper() == "MERCHANT REPORT".Trim().ToUpper())
        {
            #region Production
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
                return;
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;
                string url = "Popup/MerchantPopup.aspx?KeyNumber=" + KeyFinder + "&ControlType=0";
                string s = "window.open('" + url + "', 'popup_windowFabricComDetails', 'width=1520,height=700,left=20,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }
        else if (e.Item.Text.Trim().ToUpper() == "PRODUCTION DPR".Trim().ToUpper() || e.Item.Text.Trim().ToUpper() == "Main".Trim().ToUpper())
        {
            #region Production
            if (Session["ProductionActive"] != null)
            {
                if (Session["ProductionActive"].ToString() == "0")
                {
                    Session["SelectedDate"] = null;
                    GrdBudSummary.Visible = false;
                    gv_Production.Visible = true;

                    e.Item.Text = "Main";
                    Session["ProductionActive"] = "1";
                }
                else
                {
                    GrdBudSummary.Visible = true;
                    gv_Production.Visible = false;
                    Session["ProductionActive"] = "0";
                    e.Item.Text = "Production DPR";
                }
            }
            else
            {
                Session["SelectedDate"] = null;
                GrdBudSummary.Visible = false;
                gv_Production.Visible = true;

                e.Item.Text = "Main";
                Session["ProductionActive"] = "1";
            }
            BindGrid(ViewState["Key_Number"].ToString());
            #endregion
        }
        else if (e.Item.Text.Trim().ToUpper() == "TNA ACTIVITIES".Trim().ToUpper())
        {
            #region Production
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
                return;
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;

                string url = "TnAStatusPopup.aspx?key_Number=" + KeyFinder + "";
                string s = "window.open('" + url + "', 'popup_windowPro', 'width=1200,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }
        if (e.Item.Text.Trim().ToUpper() == "LINE PLAN".Trim().ToUpper())
        {
            #region IE
            string StyleNo = GetSelectedStyle();
            if (StyleNo == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);

            }
            else
                if (StyleNo.ToString() != "")
                {

                    string url = "../Production/Report/LinePlan/DefaultPopup.aspx?StyleNo=" + StyleNo + "";
                    string s = "window.open('" + url + "', 'Popup', 'width=1100,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
                    ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
                }
            #endregion
        }
        else if (e.Item.Text.Trim().ToUpper() == "OB REPORT".Trim().ToUpper())
        {
            #region Invertory
            KeyFinder = GetSelectedChkBox();
            if (KeyFinder == "")
            {
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
                return;
            }
            else
            {
                KeyFinder = KeyFinder.TrimEnd(',');
                Session["KeyNumbers"] = KeyFinder;

                string url = "../Production/Report/OperationBreakDownReport/DefaultPopup.aspx?Key_Number=" + KeyFinder + "";
                string s = "window.open('" + url + "', 'popup_windowPro', 'width=1400,height=800,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
                ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "script", s, true);
            }
            #endregion
        }

        //if (e.Item.Text.Trim().ToUpper() == "SEWING COST COMPARISON".Trim().ToUpper())
        //{
        //    #region COMPARISON
        //    KeyFinder = GetSelectedChkBox();
        //    if (KeyFinder == "")
        //    {
        //        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
        //    }
        //    else
        //    {
        //        KeyFinder = KeyFinder.TrimEnd(',');
        //        Session["KeyNumbers"] = KeyFinder;
        //        string url = "../Production/Report/SewingCostComparison/Default.aspx?Key=" + KeyFinder + "";
        //        string s = "window.open('" + url + "', 'popup_window', 'width=900,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
        //        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Pop up", s, true);
        //    }
        //    #endregion
        //}
        //else if(e.Item.Text.Trim().ToUpper() == "ACTUAL COST COMPARISON")
        //{
        //    #region COMPARISON
        //    KeyFinder = GetSelectedChkBox();
        //    if (KeyFinder == "")
        //    {
        //        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Alert", "alert('Please select at least one record.')", true);
        //    }
        //    else
        //    {
        //        KeyFinder = KeyFinder.TrimEnd(',');
        //        Session["KeyNumbers"] = KeyFinder;
        //        string url = "StyleCostPrint.aspx?HeadData=1&Key=" + KeyFinder + "&KeyVisibility=1";
        //        string s = "window.open('" + url + "', 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
        //        ScriptManager.RegisterStartupScript(UpdatePanel1, UpdatePanel1.GetType(), "Pop up", s, true);
        //    }
        //    #endregion
        //}
    }

    
}