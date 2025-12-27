using DataAccess;
using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class TandAapproval_Controls_Style_Details : System.Web.UI.UserControl
{
    //static bool Filter = false;
    static string ControlID = "0";
    static int active = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        // HKey_Number.Value = "13-8541";
        if (!Page.IsPostBack)
        {
        }
        HkeyNumber.Value = HKey_Number.Value;
        BindGlobalValues(HKey_Number.Value);

        AddDynamicControl(ControlID);
        SubMenuPermission();

    }
    public void Bind()
    {
        HkeyNumber.Value = HKey_Number.Value;
        BindGlobalValues(HKey_Number.Value);

        AddDynamicControl(ControlID);
        SubMenuPermission();
    }
    public void BindGlobalValues(String Key_Number)
    {
        string str = string.Empty, LblBuyer = string.Empty, LblStyle = string.Empty;

        DataTable dt = TimeNAction.GetBOMDtls(Key_Number);

        if (dt.Rows.Count > 0)
        {
            LblStyle = dt.Rows[0]["STYLENO"].ToString();
            LblBuyer = dt.Rows[0]["Buyer_Name"].ToString();
        }

        LnkBillMat.Text = "<a target ='_blank' href='bill-of-material.aspx?KeyNo=" + Key_Number + "' style ='z-index:9999;color: #ff7c00; left:0;' class='lightwindow' title='' caption='' params='lightwindow_width=900,lightwindow_height=240,lightwindow_type=external'>Bill of Material</a>";
        lnkTrimStatus.Text = "<a target ='_blank' href='../DrillDownReport/material-status_A.aspx?keyno=" + Key_Number + "&Buyer=" + LblBuyer.Replace("&", "amp;") + "~" + LblStyle + "' style ='z-index:9999;color: #ff7c00; left:0;' class='lightwindow' title='' caption='' params='lightwindow_width=900,lightwindow_height=240,lightwindow_type=external'>Trims Status</a>";
        lnkFabricStatus.Text = "<a target ='_blank' href='../DrillDownReport/material-status_F.aspx?keyno=" + Key_Number + "&Buyer=" + LblBuyer.Replace("&", "amp;") + "~" + LblStyle + "' style ='z-index:9999;color: #ff7c00; left:0;' class='lightwindow' title='' caption='' params='lightwindow_width=900,lightwindow_height=240,lightwindow_type=external'>Fabric Status</a>";
        lnProdStatus.Text = "<a target ='_blank' href='../DrillDownReport/Productionstatus.aspx?keyno=" + Key_Number + "&Buyer=" + LblBuyer.ToString().Replace("&", "amp;") + "~" + LblStyle + "' style ='z-index:9999;color: #ff7c00; left:0;' class='lightwindow' title='' caption='' params='lightwindow_width=900,lightwindow_height=240,lightwindow_type=external'>Production Status</a>";
        LnkDelStatus.Visible = true;
        imgBOM2.Visible = true;
        if ((active == 0 || active == 1) && LnkOrderDet.Text == "Order Details")
        {
            ControlID = ControlID.Replace(",1", "");
            ControlID += ",1";
            LnkOrderDet.Text = "Hide Order Details";
            imgBOM.Src = "../images/Minus.png";
        }
        divLnk.Visible = true;
        divViewHideBOMGV.Visible = true;
    }
    protected void lnkViewBom_Click(object sender, EventArgs e)
    {


    }
    protected void lblQty_Click(object sender, EventArgs e)
    {
        active = 2;
        if (LnkDelStatus.Text == "View Delivery Status")
        {
            ControlID = ControlID.Replace(",7", "");
            ControlID += ",7";
            LnkDelStatus.Text = "Hide Delivery Status";
            imgBOM2.Src = "../images/Minus.png";
            AddDynamicControl(ControlID);
        }
        else
        {

            ControlID = ControlID.Replace(",7", "");
            GV_BOMPHolder.Controls.Clear();
            LnkDelStatus.Text = "View Delivery Status";
            imgBOM2.Src = "../images/Plus1.png";
        }
    }
    protected void GV_BOMFab_ItemCommand(object source, GridCommandEventArgs e)
    {
        if (e.CommandName.ToString() == "SizeBreakUp")
        {
        }
        if (e.CommandName.ToString() == "ProcessType")
        {

            Session["Style_fab_acc_ID"] = e.CommandArgument.ToString();
        }
        if (e.CommandName.ToString() == "BreakUp")
        {
            Session["KeyNumber"] = "SO-13-3202";// e.CommandArgument.ToString();

        }
    }
    protected void GV_BOMAcc_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        DataTable dt = new DataTable();
        if ((Request.QueryString["KeyNo"] != null) && (Request.QueryString["FAB"] != null))
        {
            dt = GetBOMAccDtls(Request.QueryString["KeyNo"].ToString(), Request.QueryString["FAB"].ToString());
        }
        if ((Request.QueryString["KeyNo"] != null) && (Request.QueryString["FAB"] == null))
        {
            dt = GetBOMAccDtls(Request.QueryString["KeyNo"].ToString(), "");
        }
        GV_BOMAcc.DataSource = dt;
    }
    public static DataTable GetBOMAccDtls(string KeyNo, string Acctype)
    {
        DataTable dt = new DataTable();
        try
        {
            string strSelect = "";
            if (Acctype != "")
            {
                strSelect = "select *,(case purchase_typeStr when 'indian' then 'LOCAL' else purchase_typeStr end) purchase_typeStr1 from VWGetBOMAccessoryDtl where key_number='" + KeyNo + "' and ACCESSORY='" + Acctype + "'";
            }
            else
            {
                strSelect = "select *,(case purchase_typeStr when 'indian' then 'LOCAL' else purchase_typeStr end) purchase_typeStr1 from VWGetBOMAccessoryDtl where key_number='" + KeyNo + "'";
            }

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                 CommandType.Text, strSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;
    }
    protected void GV_BOMFab_EditCommand(object source, GridCommandEventArgs e)
    {

    }
    protected void GV_BOMFab_InsertCommand(object source, GridCommandEventArgs e)
    {

    }
    protected void GV_BOMFab_ItemCreated(object sender, GridItemEventArgs e)
    {
    }
    protected void GV_TandA_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item.FindControl("lblDaysDelayed") != null)
        {
            Label _lblDays = e.Item.FindControl("lblDaysDelayed") as Label;
            Label _lblStatus = e.Item.FindControl("lblStatus") as Label;
            Label _lbl_ID = e.Item.FindControl("lbl_ID") as Label;
            System.Web.UI.WebControls.Image _imgLOG = e.Item.FindControl("imgLOG") as System.Web.UI.WebControls.Image;
            if (_lblDays.Text == "0")
            {
                _lblDays.Text = "";
            }
            else
                if (_lblStatus.Text == "Complete")
                {
                    _lblDays.ForeColor = System.Drawing.Color.Blue;
                }
                else
                    if (Convert.ToInt32(_lblDays.Text) < 5)
                    {
                        _lblDays.ForeColor = System.Drawing.Color.Orange;
                    }
                    else
                        if (Convert.ToInt32(_lblDays.Text) > 5)
                        {
                            _lblDays.ForeColor = System.Drawing.Color.Red;
                        }

            List<TandAentity> le = new List<TandAentity>();
            le = TimeNAction.Get_TandA_Log_Status(Convert.ToInt32(_lbl_ID.Text));
            if (le.Count == 0)
            {
                _imgLOG.Visible = false;
            }
            else
            {
                _imgLOG.Visible = true;
            }

        }
    }
    protected void btnExpertToExcelAll_Click(object sender, EventArgs e)
    {
        if (Session["UserProfile"] == null || Session["CookieConnection"] == null)
        {
            Response.Redirect("../Default.aspx");
        }
        string attachment = "attachment; filename=Export.xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        StringWriter sw = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(sw);
        var MarchentUCCtl = LoadControl("../MarchentUC.ascx");
        ((System.Web.UI.HtmlControls.HtmlTable)MarchentUCCtl.FindControl("tblReport")).RenderControl(htw);
        Response.Write(sw.ToString());
        Response.End();
    }
    protected void OnAjaxUpdateProcess(object sender, ToolTipUpdateEventArgs args)
    {
        this.UpdateToolTipProcess(args.Value, args.UpdatePanel);
    }
    private void UpdateToolTipProcess(string Style_fab_acc_ID, UpdatePanel panel)
    {

        Control ctrl = Page.LoadControl("FabricProcessControl.ascx");
        ctrl.ID = "UcProductDetails1";
        panel.ContentTemplateContainer.Controls.Add(ctrl);
        (ctrl.FindControl("Style_fab_acc_ID") as HiddenField).Value = Style_fab_acc_ID;

    }
    protected void OnAjaxUpdate(object sender, ToolTipUpdateEventArgs args)
    {
        this.UpdateToolTip(args.Value, args.UpdatePanel);
    }
    private void UpdateToolTip(string KeyNo, UpdatePanel panel)
    {

        Control ctrl = Page.LoadControl("FabricBreakup.ascx");
        ctrl.ID = "UcProductDetails1";
        panel.ContentTemplateContainer.Controls.Add(ctrl);
        (ctrl.FindControl("KeyNumber") as HiddenField).Value = KeyNo;
    }
    protected void GV_BOMFab_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item.ItemType == GridItemType.Item || e.Item.ItemType == GridItemType.AlternatingItem)
        {
            Control target = e.Item.FindControl("HBreakUp");
            if (!Object.Equals(target, null))
            {
                if (!Object.Equals(this.RadToolTipManager1, null))
                {
                    //Add the button (target) id to the tooltip manager
                    string KeyNumber = (e.Item.FindControl("keyNumber") as HiddenField).Value;
                    //this.RadToolTipManager1.TargetControls.Add(target.ClientID, (e.Item as GridDataItem).GetDataKeyValue("PONUMBER").ToString(), true);
                    this.RadToolTipManager1.TargetControls.Add(target.ClientID, KeyNumber.ToString(), true);
                }
            }

            Control targetacc_ID = e.Item.FindControl("HProcessType");
            if (!Object.Equals(target, null))
            {
                if (!Object.Equals(this.RadToolTipManager1, null))
                {
                    //Add the button (target) id to the tooltip manager
                    string Style_fab_acc_ID = (e.Item.FindControl("Style_fab_acc_ID") as HiddenField).Value;
                    //this.RadToolTipManager1.TargetControls.Add(target.ClientID, (e.Item as GridDataItem).GetDataKeyValue("PONUMBER").ToString(), true);
                    this.RadToolTipProcess.TargetControls.Add(targetacc_ID.ClientID, Style_fab_acc_ID.ToString(), true);
                }
            }
        }
    }
    protected void GV_BOMFab_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        DataTable dt = new DataTable();
        if ((HKey_Number.Value != null) && (Request.QueryString["FAB"] != null))
        {
            dt = GetBOMFabDtls(HKey_Number.Value.ToString(), Request.QueryString["FAB"].ToString());
        }
        if ((HKey_Number.Value != null) && (Request.QueryString["FAB"] == null))
        {
            dt = GetBOMFabDtls(HKey_Number.Value.ToString(), "");
        }
        GV_BOMFab.DataSource = dt;
    }
    protected void GV_BOMFab_UpdateCommand(object source, GridCommandEventArgs e)
    {
        GridEditableItem editedItem = e.Item as GridEditableItem;
        UserControl userControl = (UserControl)e.Item.FindControl(GridEditFormItem.EditFormUserControlID);

        string ID = e.CommandArgument.ToString();
        string FabricID = (userControl.FindControl("DDL_Fabric") as DropDownList).SelectedValue.ToString().Trim();
        string PrintID = (userControl.FindControl("DDL_Print") as DropDownList).SelectedValue.ToString().Trim();
        string namedosID = (userControl.FindControl("DDL_namedos") as DropDownList).SelectedValue.ToString().Trim();
        string Quality = (userControl.FindControl("DDL_QUALITY") as DropDownList).SelectedValue.ToString().Trim();
        string width = (userControl.FindControl("DDL_width") as DropDownList).SelectedValue.ToString().Trim();
        string fabric_type = (userControl.FindControl("DDL_fabric_type") as DropDownList).SelectedValue.ToString().Trim();
        string CuttingAvg = (userControl.FindControl("txtg_CuttingAvg") as RadTextBox).Text.ToString().Trim();
        bool fabric_processed;
        if ((userControl.FindControl("DDL_fabric_processed") as DropDownList).SelectedValue.ToString().Trim() == "Process")
            fabric_processed = Convert.ToBoolean(1);
        else
            fabric_processed = Convert.ToBoolean(0);

        string required_for = (userControl.FindControl("DDL_required_for") as DropDownList).SelectedValue.ToString().Trim();
        string FabricDays = (userControl.FindControl("txtg_FabricDays") as RadTextBox).Text.ToString().Trim();
        string DDL_DaysType = (userControl.FindControl("DDL_DaysType") as DropDownList).SelectedValue.ToString().Trim();

        string SizeBreakUp;
        if ((userControl.FindControl("DDL_SizeBreakUp") as DropDownList).SelectedValue.ToString().Trim() == "No")
            SizeBreakUp = "0";
        else
            SizeBreakUp = "1";

        string Remark = (userControl.FindControl("txtg_Remark") as RadTextBox).Text;
        string SampleAvg = (userControl.FindControl("txtg_SAvg") as RadTextBox).Text;
        string ConsUnitID = (userControl.FindControl("DDL_ConsUnit") as DropDownList).SelectedValue.ToString().Trim();
        string PurchaseUnit = (userControl.FindControl("DDL_PurchaseUnit") as DropDownList).SelectedValue.ToString().Trim();
        string Greywidth = (userControl.FindControl("DDL_Greywidth") as DropDownList).SelectedValue.ToString().Trim();
        string ProcessType = (userControl.FindControl("DDL_ProcessType") as DropDownList).SelectedValue.ToString().Trim();
        string ColorReq;
        if ((userControl.FindControl("DDL_ColorReq") as DropDownList).SelectedValue.ToString().Trim() == "No")
            ColorReq = "0";
        else
            ColorReq = "1";
        string BreakUp;
        if ((userControl.FindControl("DDL_BreakUp") as DropDownList).SelectedValue.ToString().Trim() == "No")
            BreakUp = "0";
        else
            BreakUp = "1";
        string RevisedAverage = (userControl.FindControl("txtg_RevisedAverage") as RadTextBox).Text;

        string Style_Ref_Id = (userControl.FindControl("Style_Ref_Id") as HiddenField).Value;

        merchandising.InsertUpdateFebricBOM(ID, FabricID, PrintID, namedosID, Quality, width, fabric_type, CuttingAvg, fabric_processed, required_for, FabricDays, DDL_DaysType,
            SizeBreakUp, Remark, ConsUnitID, PurchaseUnit, Greywidth, ProcessType, ColorReq, BreakUp, RevisedAverage);

        GridView GVSize = (GridView)userControl.FindControl("GVSize");

        string S1 = (GVSize.Rows[0].FindControl("txtS1") as TextBox).Text;
        string S2 = (GVSize.Rows[0].FindControl("txtS2") as TextBox).Text;
        string S3 = (GVSize.Rows[0].FindControl("txtS3") as TextBox).Text;
        string S4 = (GVSize.Rows[0].FindControl("txtS4") as TextBox).Text;
        string S5 = (GVSize.Rows[0].FindControl("txtS5") as TextBox).Text;
        string S6 = (GVSize.Rows[0].FindControl("txtS6") as TextBox).Text;
        string S7 = (GVSize.Rows[0].FindControl("txtS7") as TextBox).Text;
        string S8 = (GVSize.Rows[0].FindControl("txtS8") as TextBox).Text;
        string S9 = (GVSize.Rows[0].FindControl("txtS9") as TextBox).Text;
        string S10 = (GVSize.Rows[0].FindControl("txtS10") as TextBox).Text;
        string S11 = (GVSize.Rows[0].FindControl("txtS11") as TextBox).Text;
        string S12 = (GVSize.Rows[0].FindControl("txtS12") as TextBox).Text;
        string S13 = (GVSize.Rows[0].FindControl("txtS13") as TextBox).Text;
        string S14 = (GVSize.Rows[0].FindControl("txtS14") as TextBox).Text;
        string S15 = (GVSize.Rows[0].FindControl("txtS15") as TextBox).Text;

        string str = "Update dbo.Style_Acc_Fab_Size  Set s1 ='" + S1 + "',s2='" + S2 + "',s3='" + S3 + "',s4='" + S4 + "',s5='" + S5 + "',s6='" + S6 + "'";
        str += " ,s7='" + S7 + "',s8='" + S8 + "',s9='" + S9 + "',s10='" + S10 + "',s11='" + S11 + "',s12='" + S12 + "',s13='" + S13 + "',s14='" + S14 + "' ";
        str += ",s15='" + S15 + "'  where Type = 'F' and Style_Fab_Acc_Id =" + ID + " and Style_Ref_Id  =" + Style_Ref_Id + "";
        SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

    }
    public static DataTable GetBOMFabDtls(string KeyNo, string Fabtype)
    {
        DataTable dt = new DataTable();
        try
        {
            string strSelect = "";
            if (Fabtype != "")
            {
                strSelect = "select *,(case purchase_typeStr when 'indian' then 'LOCAL' else purchase_typeStr end) purchase_typeStr1, case when Fabric_processed=1 then 'Process' else 'Grey'  end ProcessType, case when edpBreakUp =1 then 'True' else 'False'  end BreakUp from VWGetBOMFABDtlNew where key_number='" + KeyNo + "' and FABRIC='" + Fabtype + "'";
            }
            else
            {
                strSelect = "select *,(case purchase_typeStr when 'indian' then 'LOCAL' else purchase_typeStr end) purchase_typeStr1, case when Fabric_processed=1 then 'Process' else 'Grey'  end ProcessType, case when edpBreakUp =1 then 'True' else 'False'  end BreakUp from VWGetBOMFABDtlNew where key_number='" + KeyNo + "'";
            }

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                 CommandType.Text, strSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;
    }
    public void AddDynamicControl(string ControlIDs)
    {
        string[] ControlD = ControlIDs.Split(',');
        for (int i = 0; i < ControlD.Length; i++)
        {
            switch (ControlD[i])
            {
                case "1":
                    Order_DetPHolder.Controls.Clear();
                    var Order_Detail = LoadControl("Order_Detail.ascx");
                    HiddenField Or_DetHKey_Number = (HiddenField)Order_Detail.FindControl("HKey_Number");
                    Or_DetHKey_Number.Value = HkeyNumber.Value;
                    Order_DetPHolder.Controls.Add(Order_Detail);
                    Order_Detail.ID = (Order_DetPHolder.Controls.Count - 10).ToString();
                    break;
                case "2":
                    GV_BOMPHolder.Controls.Clear();
                    var GV_BOM = LoadControl("Gv_BOM.ascx");
                    HiddenField Hkey_Number = (HiddenField)GV_BOM.FindControl("Hkey_Number");
                    Hkey_Number.Value = HkeyNumber.Value;
                    GV_BOMPHolder.Controls.Add(GV_BOM);
                    GV_BOM.ID = (GV_BOMPHolder.Controls.Count - 8).ToString();
                    break;
                case "3":
                    StylecostprintPHolder.Controls.Clear();
                    var StyleCostPrintctl = LoadControl("../StyleCostPrint.ascx");
                    HiddenField HKeyNumber = (HiddenField)StyleCostPrintctl.FindControl("Key_Number");
                    HiddenField HeadData = (HiddenField)StyleCostPrintctl.FindControl("HeadData");
                    HKeyNumber.Value = HKey_Number.Value;
                    HeadData.Value = "0";
                    StylecostprintPHolder.Controls.Add(StyleCostPrintctl);

                    Type TStyleCostPrint = StyleCostPrintctl.GetType();
                    MethodInfo mymethod = TStyleCostPrint.GetMethod("BindCostingKey");
                    mymethod.Invoke(StyleCostPrintctl, new object[] { HKeyNumber.Value });

                    StyleCostPrintctl.ID = (StylecostprintPHolder.Controls.Count - 1).ToString();
                    break;
                case "4":
                    GV_BomdtlsFabPHolder.Controls.Clear();
                    var GV_BomDtlsFab = LoadControl("GV_BomDtlsFab.ascx");
                    HiddenField HFabKey_Number = (HiddenField)GV_BomDtlsFab.FindControl("HKey_Number");
                    HFabKey_Number.Value = HkeyNumber.Value;
                    GV_BomdtlsFabPHolder.Controls.Add(GV_BomDtlsFab);
                    GV_BomDtlsFab.ID = (GV_BomdtlsFabPHolder.Controls.Count - 9).ToString();
                    break;
                case "5":
                    GvBOmDtlsAccPHolder.Controls.Clear();
                    var GV_BomdtlsAcc = LoadControl("GV_BomdtlsAcc.ascx");
                    HiddenField HAccKey_Number = (HiddenField)GV_BomdtlsAcc.FindControl("HKey_Number");
                    HAccKey_Number.Value = HkeyNumber.Value;
                    GvBOmDtlsAccPHolder.Controls.Add(GV_BomdtlsAcc);
                    GV_BomdtlsAcc.ID = (GvBOmDtlsAccPHolder.Controls.Count - 7).ToString();
                    break;
                case "6":
                    ProductionPHolder.Controls.Clear();
                    var Productionctl = LoadControl("../Production.ascx");
                    HiddenField HProd_Key = (HiddenField)Productionctl.FindControl("HProd_Key");
                    HProd_Key.Value = HkeyNumber.Value;
                    ((HiddenField)Productionctl.FindControl("hd_ProductionCheck")).Value = "Production";
                    ProductionPHolder.Controls.Add(Productionctl);
                    Productionctl.ID = (ProductionPHolder.Controls.Count - 2).ToString();
                    break;
                case "7":
                    OtherDetailsPHolder.Controls.Clear();
                    var OtherDetailsCtl = LoadControl("../User_OtherDetails.ascx");
                    HiddenField HUSerOtherDet = (HiddenField)OtherDetailsCtl.FindControl("HUSerOtherDet");
                    // HiddenField HMaterialInventory = (HiddenField)OtherDetailsCtl.FindControl("HMaterialInventory");
                    // HMaterialInventory.Value = "Inventory";
                    HUSerOtherDet.Value = HkeyNumber.Value;
                    OtherDetailsPHolder.Controls.Add(OtherDetailsCtl);
                    OtherDetailsCtl.ID = (OtherDetailsPHolder.Controls.Count - 3).ToString();
                    break;
                case "8":
                    MarchentUCPHolder.Controls.Clear();
                    var MarchentUCCtl = LoadControl("../MarchentUC.ascx");
                    HiddenField HMerchantKey = (HiddenField)MarchentUCCtl.FindControl("HMerchantKey");
                    HMerchantKey.Value = HkeyNumber.Value;
                    MarchentUCPHolder.Controls.Add(MarchentUCCtl);
                    MarchentUCCtl.ID = (MarchentUCPHolder.Controls.Count - 4).ToString();
                    break;
                case "9":
                    TnAStatusPHolder.Controls.Clear();
                    var TnAStatus = LoadControl("../TnAStatus.ascx");
                    HiddenField HTnaKey_Number = (HiddenField)TnAStatus.FindControl("HTnaKey_Number");
                    HiddenField HFilterType = (HiddenField)TnAStatus.FindControl("HFilterType");
                    HTnaKey_Number.Value = HkeyNumber.Value;
                    HFilterType.Value = "";
                    TnAStatusPHolder.Controls.Add(TnAStatus);
                    TnAStatus.ID = (TnAStatusPHolder.Controls.Count - 6).ToString();
                    break;
                case "10":                    
                    StyleFabric_AccSummaryStatusPHolder.Controls.Clear();
                    var StyleFabric_AccSummaryStatusCtl = LoadControl("../StyleFabric_AccSummaryStatus.ascx");
                    HiddenField HStFabAccSumary = (HiddenField)StyleFabric_AccSummaryStatusCtl.FindControl("HStFabAccSumary");
                    ((HiddenField)StyleFabric_AccSummaryStatusCtl.FindControl("HMaterialInventory")).Value = "Inventory";
                    HStFabAccSumary.Value = HKey_Number.Value;
                    StyleFabric_AccSummaryStatusPHolder.Controls.Add(StyleFabric_AccSummaryStatusCtl);                  
                    Type TStyleFabric_AccSummaryStatusCtl = StyleFabric_AccSummaryStatusCtl.GetType();
                    MethodInfo mymethodStyleFabric_AccSummaryStatusCtl = TStyleFabric_AccSummaryStatusCtl.GetMethod("BindGrid");
                    mymethodStyleFabric_AccSummaryStatusCtl.Invoke(StyleFabric_AccSummaryStatusCtl, new object[] { HKey_Number.Value, "6", "", "", "", "" });
                    StyleFabric_AccSummaryStatusCtl.EnableViewState = false;
                    StyleFabric_AccSummaryStatusCtl.ID = (StyleFabric_AccSummaryStatusPHolder.Controls.Count - 5).ToString();
                    break;
            }
        }
    }


    GGWebService WService = new GGWebService();

    private void SubMenuPermission()
    {
        string strget = "SELECT [PARENT_NODE],[VIEW_PAGE],[FabAcc],[LocalImp]" +
       " FROM [TBL_USER_Permissions_New] where LOGIN_NAME='" + Session["LoginName"].ToString() + "' and PageText='Menu'";

        

        DataTable dt = new DataTable();
        dt = WService.GetPermissions("STYLEDETAIL", Session["LoginName"].ToString());
        DataView Dv = dt.DefaultView;

        Dv.RowFilter = " PermissionName = 'Budgeting' ";
        if (Dv.Count == 0)
        {
            LnkBudDetMain.Visible = true;
            imgBudgeting.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'BudgetingSummary' ";
        if (Dv.Count == 0)
        {
            LnBudSummary.Visible = true;
            imgBudSummary.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'BOM' ";
        if (Dv.Count == 0)
        {
            imgBOM4.Visible = true;
            LnkBillMat.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'TS' ";
        if (Dv.Count == 0)
        {
            lnkTrimStatus.Visible = true;
            imgTrimStatus.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'TNA' ";
        if (Dv.Count == 0)
        {
            lnkViewTandA.Visible = true;
            imgBOM3.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'MR' ";
        if (Dv.Count == 0)
        {
            imgMerchantreport.Visible = true;
            LnkMerRep.Visible = true;
        }

        Dv.RowFilter = " PermissionName = 'LeftOver' ";
        if (Dv.Count == 0)
        {
            imgFabAcc.Visible = true;
            LnkLeftOver.Visible = true;
        }

        //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];

        //if (dt.Rows.Count > 0)
        //{
        //    if (dt.Rows[0]["PARENT_NODE"] != "")
        //    {
        //        string[] str = dt.Rows[0]["PARENT_NODE"].ToString().Split(',');
        //        if (str.Length > 0)
        //        {
        //            if (str.Contains("Budgeting"))
        //            {
        //                LnkBudDetMain.Visible = true;
        //                imgBudgeting.Visible = true;

        //            }
        //            if (str.Contains("BudgetingSummary"))
        //            {
        //                LnBudSummary.Visible = true;
        //                imgBudSummary.Visible = true;

        //            }
        //            if (str.Contains("BOM"))
        //            {
        //                imgBOM4.Visible = true;
        //                LnkBillMat.Visible = true;

        //            }
        //            if (str.Contains("TS"))
        //            {
        //                lnkTrimStatus.Visible = true;
        //                imgTrimStatus.Visible = true;

        //            }
        //            if (str.Contains("FS"))
        //            {

        //            }
        //            if (str.Contains("TNA"))
        //            {
        //                lnkViewTandA.Visible = true;
        //                imgBOM3.Visible = true;

        //            }
        //            if (str.Contains("MR"))
        //            {
        //                imgMerchantreport.Visible = true;
        //                LnkMerRep.Visible = true;

        //            }
        //            if (str.Contains("LeftOver"))
        //            {
        //                imgFabAcc.Visible = true;
        //                LnkLeftOver.Visible = true;
        //            }
        //        }
        //        else
        //        {
        //            Response.Redirect("../errorpage.aspx");
        //        }
        //    }
        //    else
        //    {
        //        Response.Redirect("../errorpage.aspx");
        //    }
        //}
        //else
        //{
        //    Response.Redirect("../errorpage.aspx");
        //}
    }
    protected void LnkOrderDet_Click(object sender, EventArgs e)
    {
        active = 1;
        if (LnkOrderDet.Text == "View Order Details")
        {
            ControlID = ControlID.Replace(",1", "");
            ControlID += ",1";
            AddDynamicControl(ControlID);
            LnkOrderDet.Text = "Hide Order Details";
            imgBOM.Src = "../images/Minus.png";
        }
        else
        {
            ControlID = ControlID.Replace(",1", "");
            Order_DetPHolder.Controls.Clear();
            LnkOrderDet.Text = "View Order Details";
            imgBOM.Src = "../images/Plus1.png";
        }
    }
    protected void LnkDelStatus_Click(object sender, EventArgs e)
    {
        CallFromOtherControl("");
    }
    public void CallFromOtherControl(string s)
    {
        active = 2;
        if (LnkDelStatus.Text == "View Delivery Status")
        {
            ControlID = ControlID.Replace(",2", "");
            ControlID += ",2";
            LnkDelStatus.Text = "Hide Delivery Status";
            imgBOM2.Src = "../images/Minus.png";
            AddDynamicControl(ControlID);
        }
        else
        {

            ControlID = ControlID.Replace(",2", "");
            GV_BOMPHolder.Controls.Clear();
            LnkDelStatus.Text = "View Delivery Status";
            imgBOM2.Src = "../images/Plus1.png";
        }
    }
    protected void LnBudSummary_Click(object sender, EventArgs e)
    {        

        active = 3;
        if (LnBudSummary.Text == "View Budgeting Summary")
        {
            ControlID = ControlID.Replace(",3", "");
            ControlID += ",3";
            LnBudSummary.Text = "Hide Budgeting Summary";
            imgBudSummary.Src = "../images/Minus.png";
            AddDynamicControl(ControlID);

        }
        else
        {

            ControlID = ControlID.Replace(",3", "");
            StylecostprintPHolder.Controls.Clear();
            LnBudSummary.Text = "View Budgeting Summary";
            imgBudSummary.Src = "../images/Plus1.png";
        }
    }
    protected void LnkBudDetMain_Click(object sender, EventArgs e)
    {
        active = 9;
        if ((Session["UID"] != null) && (Session["CookieConnection"] != null))
        {

            if (PnlBudgetDtl.Visible == false)
            {
                PnlBudgetDtl.Visible = true;
                PnlBudgetDtl.Visible = true;
                LnkBudDetMain.Text = "Hide Budgeting Details";
                imgBudgeting.Src = "../images/Minus.png";
            }
            else
            {
                PnlBudgetDtl.Visible = false;
                LnkBudDetMain.Text = "View Budgeting  Details";
                imgBudgeting.Src = "../images/Plus1.png";
            }
        }
        else
        {
            Response.Redirect("../Default.aspx");
        }
    }
    protected void lbFabric_Click(object sender, EventArgs e)
    {
        active = 5;
        if (lbFabric.Text == "View Fabric")
        {
            ControlID = ControlID.Replace(",4", "");
            ControlID += ",4";
            AddDynamicControl(ControlID);
            lbFabric.Text = "Hide Fabric";
            img1.Src = "../images/Minus.png";

        }
        else
        {
            ControlID = ControlID.Replace(",4", "");
            GV_BomdtlsFabPHolder.Controls.Clear();
            lbFabric.Text = "View Fabric";
            img1.Src = "../images/Plus1.png";
        }

    }
    protected void lnAccessory_Click(object sender, EventArgs e)
    {
        active = 6;
        if (lbAccessory.Text == "View Accessory")
        {
            ControlID = ControlID.Replace(",5", "");
            ControlID += ",5";
            AddDynamicControl(ControlID);
            lbAccessory.Text = "Hide Accessory";
            img2.Src = "../images/Minus.png";

        }
        else
        {
            ControlID = ControlID.Replace(",5", "");
            GvBOmDtlsAccPHolder.Controls.Clear();
            lbAccessory.Text = "View Accessory";
            img2.Src = "../images/Plus1.png";
        }
    }
    protected void lbProduction_Click(object sender, EventArgs e)
    {

        active = 7;
        if (lbProduction.Text == "Production")
        {
            ControlID = ControlID.Replace(",6", "");
            ControlID += ",6";
            // Production1.LodProduction(HKey_Number.Value);
            lbProduction.Text = "Hide Production";
            img3.Src = "../images/Minus.png";
            //Production1.Visible = true;

            AddDynamicControl(ControlID);
        }
        else if (lbProduction.Text == "Hide Production")
        {
            ProductionPHolder.Controls.Clear();
            ControlID = ControlID.Replace(",6", "");
            img3.Src = "../images/Plus1.png";
            //Production1.Visible = false;
            lbProduction.Text = "Production";
        }

    }
    protected void lbOther_Click(object sender, EventArgs e)
    {
        active = 8;

        if (lbOther.Text == "View Other")
        {
            ControlID = ControlID.Replace(",7", "");
            ControlID += ",7";
            lbOther.Text = "Hide Other";
            img4.Src = "../images/Minus.png";
            //   User_OtherDetails.BindGrid(HKey_Number.Value);
            // User_OtherDetails.Visible = true;
            AddDynamicControl(ControlID);
        }
        else
        {
            ControlID = ControlID.Replace(",7", "");
            OtherDetailsPHolder.Controls.Clear();
            lbOther.Text = "View Other";
            img4.Src = "../images/Plus1.png";
            //User_OtherDetails.Visible = false;
        }


    }
    protected void LnkBillMat_Click(object sender, EventArgs e)
    {

    }
    protected void LnkMerRep_Click(object sender, EventArgs e)
    {
        active = 10;
        if (LnkMerRep.Text == "Merchant report")
        {
            //   MarchentUC.BindData(HKey_Number.Value);
            // MarchentUC.Visible = true;
            ControlID = ControlID.Replace(",8", "");
            ControlID += ",8";
            AddDynamicControl(ControlID);
            LnkMerRep.Text = "Hide Merchant report";
            imgMerchantreport.Src = "../images/Minus.png";
            // Merchexel.Visible = true;

        }
        else
        {
            ControlID = ControlID.Replace(",8", "");
            MarchentUCPHolder.Controls.Clear();
            LnkMerRep.Text = "Merchant report";
            imgMerchantreport.Src = "../images/Plus1.png";
            // MarchentUC.Visible = false;
            //Merchexel.Visible = false;
        }
    }
    protected void lnkViewTNA_Click(object sender, EventArgs e)
    {
        active = 11;
        if (lnkViewTandA.Text == "T & A Status")
        {

            // TnAStatus.BindGlobalTAStatus(HKey_Number.Value, "");
            //TnAStatus.Visible = true;
            ControlID = ControlID.Replace(",9", "");
            ControlID += ",9";
            AddDynamicControl(ControlID);
            lnkViewTandA.Text = "Hide T & A Status";
            imgBOM3.Src = "../images/Minus.png";
        }
        else
        {
            TnAStatusPHolder.Controls.Clear();
            ControlID = ControlID.Replace(",9", "");
            //TnAStatus.Visible = false;
            lnkViewTandA.Text = "T & A Status";
            imgBOM3.Src = "../images/Plus1.png";
        }
    }
    protected void lnkTrimStatus_Click(object sender, EventArgs e)
    {
        active = 12;
        //  lnkTrimStatus.Text = "<a target ='_blank' href='../DrillDownReport/material-status_A.aspx?keyno=" + ddlKeyNo.SelectedValue.ToString() + "&Buyer=" + ddlBuyer.SelectedItem.Text.ToString().Replace("&", "amp;") + "~" + ddlStyle.SelectedValue + "' style ='z-index:9999; left:0;' class='lightwindow' title='' caption='' params='lightwindow_width=900,lightwindow_height=240,lightwindow_type=external'>Trims Status</a>";
    }
    protected void lnkFabricStatus_Click(object sender, EventArgs e)
    {
        active = 13;
    }
    protected void lnProdStatus_Click1(object sender, EventArgs e)
    {
        active = 14;
    }
    protected void LnkLeftOver_Click(object sender, EventArgs e)
    {
        active = 15;
        if (LnkLeftOver.Text == "Left Over Inventory")
        {
            ControlID = ControlID.Replace(",10", "");
            ControlID += ",10";
            AddDynamicControl(ControlID);

            LnkLeftOver.Text = "Hide Left Over Inventory";
            imgFabAcc.Src = "../images/Minus.png";
        }
        else
        {
            StyleFabric_AccSummaryStatusPHolder.Controls.Clear();
            ControlID = ControlID.Replace(",10", "");
            LnkLeftOver.Text = "Left Over Inventory";
            imgFabAcc.Src = "../images/Plus1.png";

        }
    }

}