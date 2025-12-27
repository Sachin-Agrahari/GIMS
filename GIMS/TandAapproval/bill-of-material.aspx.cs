using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using EntityClass;
using DataAccess;
using Telerik.Web;
using System.Data;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using Telerik.Web.UI;

public partial class TandAapproval_bill_of_material : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {         

            DataTable dt = new DataTable();
            DataTable dt2 = new DataTable();
            if ((Request.QueryString["KeyNo"] != null)&&(Request .QueryString["FAB"] != null))
            {
               dt= GetBOMFabDtls(Request.QueryString["KeyNo"].ToString(), Request.QueryString["FAB"].ToString());
               dt2 = GetBOMAccDtls(Request.QueryString["KeyNo"].ToString(), Request.QueryString["FAB"].ToString());
               tblDtls.Visible = false;
            }
            else
                if ((Request.QueryString["KeyNo"] != null) && (Request.QueryString["FAB"] == null))
                {
                    dt = GetBOMFabDtls(Request.QueryString["KeyNo"].ToString(), "");
                    dt2 = GetBOMAccDtls(Request.QueryString["KeyNo"].ToString(), "");
                    tblDtls.Visible = true;
                    BindTable(Request.QueryString["KeyNo"].ToString());
                }
            if (dt.Rows.Count > 0)
            {
                GV_BOMFab.Visible = true;
                GV_BOMFab.DataSource = dt;
                GV_BOMFab.DataBind();
            }
            else
            {
                GV_BOMFab.Visible = false;
            }
            if (dt2.Rows.Count > 0)
            {
                GV_BOMAcc.Visible = true;
                GV_BOMAcc.DataSource = dt2;
                GV_BOMAcc.DataBind();
            }
            else
            {
                GV_BOMAcc.Visible = false;
            }
        }
    }

    public void BindTable(string KeyNo)
    {
        DataTable dt = TimeNAction.GetBOMDtls(KeyNo);
        lblBuyer.Text = dt.Rows[0]["Buyer_Name"].ToString();
        lblFabric.Text = dt.Rows[0]["FABRIC"].ToString();
        lblPrint.Text = dt.Rows[0]["FabPrint"].ToString() + "  /  " + dt.Rows[0]["FabColor"].ToString();
        lblStyle.Text = dt.Rows[0]["STYLENO"].ToString();
        lblQuality.Text = dt.Rows[0]["QUALITY"].ToString();
        lblBrand.Text = dt.Rows[0]["brand"].ToString();
        lblDesc.Text = dt.Rows[0]["long_description"].ToString();
        lblSeason.Text = dt.Rows[0]["season"].ToString();
        lblTotalQtyUnit.Text = dt.Rows[0]["TOTAL_QUANTITY"].ToString() + " / " + dt.Rows[0]["Qty_Unit"].ToString();
        lblAgeGrp.Text = dt.Rows[0]["AGDesc"].ToString();
        string approx = "";
        if (dt.Rows[0]["Approx"].ToString().Trim() == "0")
        {
            approx = "Cnfmd.";
        }
        else
            if (dt.Rows[0]["Approx"].ToString().Trim() == "1")
            {
                approx = "Approx";
            }
        lblAvgRateAppCurr.Text = dt.Rows[0]["Avg_Rate"].ToString() + "    " + dt.Rows[0]["Currency_Type"].ToString() + "  " + approx + " ";
        lblSampProd.Text = dt.Rows[0]["Merchant"].ToString() + " / " + dt.Rows[0]["ProdMerchant"].ToString();
        lblSMV.Text = dt.Rows[0]["SMV"].ToString();
        lblShipment.Text = "(Days for Shipment: " + (Convert.ToDateTime(dt.Compute("min(First_delivery_date)", string.Empty)) - DateTime.Now).Days.ToString() + ")";
        lblOrderDt.Text = dt.Rows[0]["ORDER_DATE1"].ToString();
        lblExFactory.Text = Convert.ToDateTime(dt.Compute("min(First_delivery_date)", string.Empty)).ToString("dd/MM/yyyy");
        lblExCountry.Text = Convert.ToDateTime(dt.Compute("min(SECOND_DELIVERY_DATE)", string.Empty)).ToString("dd/MM/yyyy");
        lblPCD.Text = Convert.ToDateTime(dt.Compute("min(PCD)", string.Empty)).ToString("dd/MM/yyyy");
        lblShipMode.Text = dt.Rows[0]["shipped_mode"].ToString();
        lblCountry.Text = dt.Rows[0]["COUNTRY"].ToString();
        lblProdPremises.Text = dt.Rows[0]["PREMISES"].ToString();
        if (dt.Rows[0]["SpecSheetID"].ToString() != "")
        {
            imgStyle.ImageUrl = "getBOMimg.aspx?id=" + dt.Rows[0]["SpecSheetID"].ToString() + "";
            imgStyle2.ImageUrl = "getBOMimg2.aspx?id=" + dt.Rows[0]["SpecSheetID"].ToString() + "";

        }
        GV__BOM.DataSource = dt;
        GV__BOM.DataBind();

    }
    protected void GV_BOMFab_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        DataTable dt = new DataTable();
        if ((Request.QueryString["KeyNo"] != null) && (Request.QueryString["FAB"] != null))
        {
             dt = GetBOMFabDtls(Request.QueryString["KeyNo"].ToString(), Request.QueryString["FAB"].ToString());
        }
        if ((Request.QueryString["KeyNo"] != null) && (Request.QueryString["FAB"] == null))
        {
            dt = GetBOMFabDtls(Request.QueryString["KeyNo"].ToString(), "");
        }
       
            GV_BOMFab.DataSource = dt;
           
        
       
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
    protected void GV__BOM_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        DataTable dt = TimeNAction.GetBOMDtls(Request.QueryString["KeyNo"].ToString());
        GV__BOM.DataSource = dt;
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
    void fillDropDown(DropDownList ddl, string str,string DisplayMember,string ValueMember)
    {

        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                 CommandType.Text, str).Tables[0];
        ddl.DataSource = dt;
        ddl.DataTextField = DisplayMember;
        if (ValueMember == "")
            ddl.DataValueField = DisplayMember;
        else
            ddl.DataValueField = ValueMember;
        ddl.DataBind();

    }
    void RfillDropDown(RadComboBox ddl, string str, string DisplayMember, string ValueMember)
    {

        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                 CommandType.Text, str).Tables[0];
        ddl.DataSource = dt;
        ddl.DataTextField = DisplayMember;
        if (ValueMember == "")
            ddl.DataValueField = DisplayMember;
        else
            ddl.DataValueField = ValueMember;
        ddl.DataBind();

    }
    protected void GV_BOMFab_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {      
    }
    protected void GV_BOMFab_ItemCreated(object sender, GridItemEventArgs e)
    {
    }
    protected void DDL_Fabric_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridEditableItem editedItem = (sender as DropDownList).NamingContainer as GridEditableItem;
        DropDownList DDL_Fabric = editedItem["DDL_Fabric"].Controls[0] as DropDownList;
        string str = "select UOM from Fabric where Fabric = '" + (DDL_Fabric.SelectedValue) + "'";
        DropDownList DDL_ConsUnit = (DropDownList)editedItem.FindControl("DDL_ConsUnit");
        fillDropDown(DDL_ConsUnit, str, "UOM", "");
    }

    protected void GV_BOMFab_EditCommand(object source, GridCommandEventArgs e)
    {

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
        bool fabric_processed ;
        if((userControl.FindControl("DDL_fabric_processed") as DropDownList).SelectedValue.ToString().Trim() == "Process")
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
        string BreakUp  ;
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

    int ConvertToint(string Var)
    {
        int Ival = 0;
        if (int.TryParse(Var, out Ival))
        {
            Ival = Convert.ToInt32(Var.ToString().Trim());

            return Convert.ToInt32(Var.ToString().Trim());
        }
        else
            return 0;
    }

    protected void GV_BOMFab_ItemCommand(object source, GridCommandEventArgs e)
    {
        if (e.CommandName.ToString() == "SizeBreakUp")
        {            
            Panel2.Visible = true;
            FillSize("35341");    
            //FillSize(e.CommandArgument.ToString());    
        }
        if (e.CommandName.ToString() == "ProcessType")
        {    
             //   divProcessType.InnerHtml = "<uc1:FabricProcessControl ID='FabricProcessControl1' runat='server' />";
            Session["Style_fab_acc_ID"] = e.CommandArgument.ToString();
            ModalPopupExtender1.Show();
        }
        if (e.CommandName.ToString() == "BreakUp")
        {
            //   divProcessType.InnerHtml = "<uc1:FabricProcessControl ID='FabricProcessControl1' runat='server' />";
            FabricBreakup1.FillListAll("SO-13-3202");
            Session["KeyNumber"] = "SO-13-3202";// e.CommandArgument.ToString();
            ModalPopupExtender2.Show();
        }
    }

    void FillSize(string ID)
    {
        try
        {
            DataTable dt = new DataTable();
            string strSelect = "Select Size_MA.*,Style_Acc_Fab_Size.S1 avg1,Style_Acc_Fab_Size.S2 avg2,Style_Acc_Fab_Size.S3 avg3,Style_Acc_Fab_Size.S4 avg4,Style_Acc_Fab_Size.S5 avg5,Style_Acc_Fab_Size.S6 avg6,Style_Acc_Fab_Size.S7 avg7,Style_Acc_Fab_Size.S8 avg8 ";
            strSelect += " ,Style_Acc_Fab_Size.S9 avg9,Style_Acc_Fab_Size.S10 avg10,Style_Acc_Fab_Size.S11 avg11,Style_Acc_Fab_Size.S12 avg12,Style_Acc_Fab_Size.S13 avg13,Style_Acc_Fab_Size.S14 avg14,Style_Acc_Fab_Size.S15 avg15 from Size_MA inner join Style_Acc_Fab_Size on Style_Acc_Fab_Size.Size_type = Size_MA.ID where Style_Acc_Fab_Size.[Type] = 'F' and Style_Fab_Acc_ID =" + ID + "";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                   CommandType.Text, strSelect).Tables[0];
            lblSize_type.Text = dt.Rows[0]["Size_type"].ToString();
            lblS1.Text = dt.Rows[0]["S1"].ToString();
            lblS2.Text = dt.Rows[0]["S2"].ToString();
            lblS3.Text = dt.Rows[0]["S3"].ToString();
            lblS4.Text = dt.Rows[0]["S4"].ToString();
            lblS5.Text = dt.Rows[0]["S5"].ToString();
            lblS6.Text = dt.Rows[0]["S6"].ToString();
            lblS7.Text = dt.Rows[0]["S7"].ToString();
            lblS8.Text = dt.Rows[0]["S8"].ToString();
            lblS9.Text = dt.Rows[0]["S9"].ToString();
            lblS10.Text = dt.Rows[0]["S10"].ToString();
            lblS11.Text = dt.Rows[0]["S11"].ToString();
            lblS12.Text = dt.Rows[0]["S12"].ToString();
            lblS13.Text = dt.Rows[0]["S13"].ToString();
            lblS14.Text = dt.Rows[0]["S14"].ToString();
            lblS15.Text = dt.Rows[0]["S15"].ToString();

            if (lblS1.Text != "") lblP1.Text = dt.Rows[0]["avg1"].ToString();
            if (lblS2.Text != "") lblP2.Text = dt.Rows[0]["avg2"].ToString();
            if (lblS3.Text != "") lblP3.Text = dt.Rows[0]["avg3"].ToString();
            if (lblS4.Text != "") lblP4.Text = dt.Rows[0]["avg4"].ToString();
            if (lblS5.Text != "") lblP5.Text = dt.Rows[0]["avg5"].ToString();
            if (lblS6.Text != "") lblP6.Text = dt.Rows[0]["avg6"].ToString();
            if (lblS7.Text != "") lblP7.Text = dt.Rows[0]["avg7"].ToString();
            if (lblS8.Text != "") lblP8.Text = dt.Rows[0]["avg8"].ToString();
            if (lblS9.Text != "") lblP9.Text = dt.Rows[0]["avg9"].ToString();
            if (lblS10.Text != "") lblP10.Text = dt.Rows[0]["avg10"].ToString();
            if (lblS11.Text != "") lblP11.Text = dt.Rows[0]["avg11"].ToString();
            if (lblS12.Text != "") lblP12.Text = dt.Rows[0]["avg12"].ToString();
            if (lblS13.Text != "") lblP13.Text = dt.Rows[0]["avg13"].ToString();
            if (lblS14.Text != "") lblP14.Text = dt.Rows[0]["avg14"].ToString();
            if (lblS15.Text != "") lblP15.Text = dt.Rows[0]["avg15"].ToString();


            if (lblS5.Text == "") S5.Visible = false;
            if (lblS6.Text == "") S6.Visible = false;
            if (lblS7.Text == "") S7.Visible = false;
            if (lblS8.Text == "") S8.Visible = false;
            if (lblS9.Text == "") S9.Visible = false;
            if (lblS10.Text == "") S10.Visible = false;
            if (lblS11.Text == "") S11.Visible = false;
            if (lblS12.Text == "") S12.Visible = false;
            if (lblS13.Text == "") S13.Visible = false;
            if (lblS14.Text == "") S14.Visible = false;
            if (lblS15.Text == "") S15.Visible = false; 

            
        }
        catch { }
    }
    protected void GV_BOMFab_InsertCommand(object source, GridCommandEventArgs e)
    {

    }
}

