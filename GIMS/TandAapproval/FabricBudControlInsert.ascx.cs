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


public partial class TandAapproval_FabricBudControlInsert_UC : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //FillFabricDetail();
        Control ctrlBreakup = Page.LoadControl("FabricBreakup.ascx");
        DivBreakup.Controls.Clear();
        DivBreakup.Controls.Add(ctrlBreakup);

        Control ctrl = Page.LoadControl("FabricProcessControl.ascx");
        DivEditWindow.Controls.Clear();
        DivEditWindow.Controls.Add(ctrl);

        Control ctrlSize = Page.LoadControl("FabricSize.ascx");
        DivSize.Controls.Clear();
        DivSize.Controls.Add(ctrlSize);

        if (Session["Style_fab_acc_ID"].ToString() != "")
        {
            DataTable dt = new DataTable();
            string strSelect = " Select  ID,PRocess_type , Wastage , Rate , case when Colour_Req = 'Y' then '1' else '0' end Colour_Req , case when Print_Req  = 'Y' then '1' else '0' end Print_Req from dbo.PROCESS_WASTAGE where Style_fab_acc_ID=" + Session["Style_fab_acc_ID"].ToString() + " Order By Style_fab_acc_ID";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
             CommandType.Text, strSelect).Tables[0];

            int i = 10 - dt.Rows.Count;
            while (i > 0)
            {
                dt.Rows.Add();
                i--;
            }
            GV_Process.DataSource = dt;
            GV_Process.DataBind();
        } 


    }

    protected void DDL_Fabric_SelectedIndexChanged(object sender, EventArgs e)
    {
        //string str = "SELECT QUALITY.QUALITY,QUALITY.ID FROM QUALITY  where FAbric = " + DDL_Fabric.SelectedValue + " GROUP BY QUALITY.QUALITY,QUALITY.ID";
        //fillDropDown(DDL_QUALITY, str, "QUALITY", "ID", "QUALITY");

        //str = "Select Unit.ID,Units from Fabric inner Join Unit on Unit.Units = Fabric.UOM where Fabric.ID =  " + DDL_Fabric.SelectedValue + " ";
        //fillDropDown(DDL_ConsUnit, str, "UNITS", "id", "iUnit");

        //str = " Select width from FABRICWIDTH where Fabric =" + DDL_Fabric.SelectedValue + " and Quality =" + DDL_QUALITY.SelectedValue + " ";
        //fillDropDown(DDL_width, str, "WIDTH", "", "WIDTH");
        //fillDropDown(DDL_Greywidth, str, "WIDTH", "", "greyWidth");
    }

    protected void GV_Process_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem dataItem = (GridDataItem)e.Item;

            DataTable dt = new DataTable();
            string strSelect = " Select  Process_Type from dbo.Process";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
             CommandType.Text, strSelect).Tables[0];

            DropDownList ddlProcessType = dataItem.FindControl("ddlProcessType") as DropDownList;
            ddlProcessType.DataSource = dt;
            ddlProcessType.DataTextField = "Process_Type";
            ddlProcessType.DataValueField = "Process_Type";
            ddlProcessType.DataBind();
            ddlProcessType.Items.Insert(0, new System.Web.UI.WebControls.ListItem("", ""));

            ddlProcessType.SelectedValue = ((HiddenField)dataItem.FindControl("HidProcessType")).Value;

            if (((HiddenField)dataItem.FindControl("HidColor")).Value == "1")
                ((CheckBox)dataItem.FindControl("CHKColourReq")).Checked = true;
            else
                ((CheckBox)dataItem.FindControl("CHKColourReq")).Checked = false;

            if (((HiddenField)dataItem.FindControl("HidPrint")).Value == "1")
                ((CheckBox)dataItem.FindControl("CHKPrintReq")).Checked = true;
            else
                ((CheckBox)dataItem.FindControl("CHKPrintReq")).Checked = false;

        }
    }

    #region Web Form Designer generated code
    override protected void OnInit(EventArgs e)
    {
        //
        // CODEGEN: This call is required by the ASP.NET Web Form Designer.
        //
        InitializeComponent();
        base.OnInit(e);
    }

    /// <summary>
    ///          Required method for Designer support - do not modify
    ///          the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.DataBinding += new System.EventHandler(this.FabricControl_DataBinding);

    }

    protected void FabricControl_DataBinding(object sender, System.EventArgs e)
    {
       // FillFabricDetail();
    }

    void FillFabricDetail()
    {
        var tocValue = DataBinder.Eval(DataItem, "ID");
        Fabric_Id.Value = tocValue.ToString();
        string str = String.Empty;
        DataTable dt = new DataTable();

        Session["Style_fab_acc_ID"] = DataBinder.Eval(DataItem, "ID");
        string rt = DataBinder.Eval(DataItem, "ID").ToString();

        if (tocValue != DBNull.Value && tocValue.ToString() != "0")
        //    str = "Select * ,(round(((Export_Bom_Fabric.Rate * 100)/(Select top 1 Avg_Rate* CCurr_Conv from EXPORT_ORDER where EXPORT_ORDER.Key_Number = Export_Bom_Fabric.Key_Number)),2)) CostIn,convert(varchar(15),PCD,106) PCD1,convert(varchar(15),RIH,106) RIH1,convert(varchar(15),MOD,106) MOD1 from  Export_Bom_Fabric where Id = " + tocValue.ToString() + " ";

            str = "Select * ,(round(((isnull(Style_Fabric.Rate,1) * 100)/((Select Distinct Avg_Rate from Style_Ref_Key_Tag inner Join EXPORT_ORDER  on  EXPORT_ORDER.Key_Number = Style_Ref_Key_Tag.Key_Number where Style_Ref_Key_Tag.Style_Ref_ID = Style_Fabric.Style_Ref_ID))),2)) CostIn,convert(varchar(15),PCD,106) PCD1,(Select top 1 Key_Number from dbo.Style_Ref_Key_Tag where Style_Ref_Key_Tag.Style_Ref_ID = Style_Fabric.Style_Ref_ID)  Key_Number from  Style_Fabric where ID =  " + tocValue.ToString() + " ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                 CommandType.Text, str).Tables[0];

        Session["Key_Number"] = dt.Rows[0]["Key_Number"].ToString();
        //LnkPReq.Attributes.Add("onClick", "ShowEditModal('" + 1 + "');");

        str = " SELECT ID,Fabric From Fabric Order By Fabric ";
        fillDropDown(DDL_Fabric, str, "Fabric", "ID", dt.Rows[0]["Fabric"].ToString());

        str = "SELECT DISTINCT([PRINT]),ID FROM [PRINT] where [print] is not null order by [print]";
        fillDropDown(DDL_Print, str, "PRINT", "ID", dt.Rows[0]["Print"].ToString());


        str = "SELECT DISTINCT(NAME),ID FROM COLOUR where [name] is not null order by name";
        fillDropDown(DDL_Color, str, "NAME", "ID", dt.Rows[0]["Colour"].ToString());

        //// str = "SELECT QUALITY.QUALITY FROM FABRIC INNER JOIN QUALITY ON FABRIC.id = QUALITY.FABRIC WHERE (((FABRIC.FABRIC)='" & DDL_Fabric.SelectedValue & "'))GROUP BY QUALITY.QUALITY";
        str = "SELECT QUALITY.QUALITY,QUALITY.ID FROM QUALITY  where FAbric = " + DDL_Fabric.SelectedValue + " GROUP BY QUALITY.QUALITY,QUALITY.ID";
        fillDropDown(DDL_Quality, str, "QUALITY", "ID", dt.Rows[0]["QUALITY"].ToString());

        str = " Select width from FABRICWIDTH where Fabric =" + DDL_Fabric.SelectedValue + " and Quality =" + DDL_Quality.SelectedValue + " ";
        fillDropDown(DDL_Width, str, "WIDTH", "", dt.Rows[0]["WIDTH"].ToString());

        str = " Select width from FABRICWIDTH where Fabric =" + DDL_Fabric.SelectedValue + " and Quality =" + DDL_Quality.SelectedValue + " ";
        fillDropDown(DDL_GreyWidth, str, "WIDTH", "", dt.Rows[0]["GreyWIDTH"].ToString());

        str = "select job from Jobcode where Process_Type= 'Order' And Consumption = 1 order by [Job]";
        fillDropDown(DDL_ReqFor, str, "job", "", dt.Rows[0]["required_for"].ToString());

        str = "Select ID,purchase_type from purchase_Type order by purchase_type";
        fillDropDown(DDL_PurchaseType, str, "purchase_type", "ID", dt.Rows[0]["purchase_type"].ToString());
        if (dt.Rows[0]["purchase_type"].ToString() == "1")
            txt_LeadTime.Text = "60";
        else
            txt_LeadTime.Text = "45";

        str = "SELECT [User] As AuthPerson,ID From User_Right Where IsNull([User],'') <> '' Order By 1 ";
        fillDropDown(DDLAuthorisedPerson, str, "AuthPerson", "ID", dt.Rows[0]["Authorised_By"].ToString());

        DDL_FabricType.Items.Add("Main");
        DDL_FabricType.Items.Add("Linning");
        DDL_FabricType.Items.Add("Other Fabric");
        if (dt.Rows[0]["fabric_type"] != DBNull.Value && dt.Rows[0]["fabric_type"].ToString() != "0")
            DDL_FabricType.SelectedValue = dt.Rows[0]["fabric_type"].ToString();

        str = "SELECT Units,ID From Unit Order By Units";
        fillDropDown(DDL_CUOM, str, "Units", "ID", dt.Rows[0]["IUnit"].ToString());

        str = "SELECT Units,ID From Unit Order By Units";
        fillDropDown(DDL_PUOM, str, "Units", "ID", dt.Rows[0]["PUnit"].ToString());
               
        if (dt.Rows[0]["DaysType"] != DBNull.Value)
        DDL_RIHType.SelectedValue = dt.Rows[0]["DaysType"].ToString();

        txt_BudgetedQtyperGarment.Text = dt.Rows[0]["Cutting_avg"].ToString();
        txt_value.Text = dt.Rows[0]["Value"].ToString();
        txt_Rate.Text = dt.Rows[0]["Rate"].ToString();

        if (txt_Rate.Text == "0")
            DDL_FreeOfCost.SelectedValue = "Yes";
        else
            DDL_FreeOfCost.SelectedValue = "No";

        if (dt.Rows[0]["fabric_processed"] != DBNull.Value)
            if (((Boolean)dt.Rows[0]["fabric_processed"]) == true)
                ddl_Process.Text = "Process";
            else if (((Boolean)dt.Rows[0]["fabric_processed"]) == false)
                ddl_Process.Text = "Grey";

        if (dt.Rows[0]["Size_Break"] != DBNull.Value)
            if (((Boolean)dt.Rows[0]["Size_Break"]) == true)
                ChkSizeable.Checked = true;
            else if (((Boolean)dt.Rows[0]["Size_Break"]) == false)
                ChkSizeable.Checked = false;

        if (dt.Rows[0]["edpbreakup"] != DBNull.Value)
            if ((dt.Rows[0]["edpbreakup"].ToString()) == "0")
                ChkBreakUp.Checked = true;
            else if ((dt.Rows[0]["edpbreakup"].ToString()) == "1")
                ChkBreakUp.Checked = false;

        if (dt.Rows[0]["ColReq"] != DBNull.Value)
            if ((dt.Rows[0]["ColReq"].ToString()) == "0")
                ChkColReq.Checked = true;
            else if ((dt.Rows[0]["ColReq"].ToString()) == "1")
                ChkColReq.Checked = false;

        if (dt.Rows[0]["PrintReq"] != DBNull.Value)
            if ((dt.Rows[0]["PrintReq"].ToString()) == "0")
                ChkPrintReq.Checked = true;
            else if ((dt.Rows[0]["PrintReq"].ToString()) == "1")
                ChkPrintReq.Checked = false;



        txt_SampleAvg.Text = dt.Rows[0]["Sample_avg"].ToString();
        txtRevAvg.Text = dt.Rows[0]["revised_cutting_avg"].ToString();
        txt_CostIn.Text = dt.Rows[0]["CostIn"].ToString();
        txt_PCD.Text = dt.Rows[0]["PCD1"].ToString();
        txt_RIHDays.Text = dt.Rows[0]["FabricDays"].ToString();

        txt_CostIn.Text = dt.Rows[0]["CostIn"].ToString();
     
       
       // txt_RequiredInHouse.Text = dt.Rows[0]["RIH1"].ToString();
       // txt_MustOrderDate.Text = dt.Rows[0]["MOD1"].ToString();
      
       // windowProcess.NavigateUrl = "Controls\\FabricProcess.aspx?Style_fab_acc_ID=" + dt.Rows[0]["style_fab_id"].ToString() +"";
    }

    #endregion
    private object _dataItem = null;
 
    public object DataItem
    {
        get
        {
            return this._dataItem;
        }
        set
        {
            this._dataItem = value;
        }
    }

  
    void fillDropDown(DropDownList ddl, string str, string DisplayMember, string ValueMember,string DataField)
    {
        //try
        //{
            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                     CommandType.Text, str).Tables[0];
            ddl.DataSource = dt;
            ddl.DataTextField = DisplayMember;
            if (ValueMember == "")
                ddl.DataValueField = DisplayMember;
            else
                ddl.DataValueField = ValueMember;
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));
            ddl.DataBind();


            if (DataField != "" && DataField != "0")
            {
                //object tocValue = DataBinder.Eval(DataItem, DataField);
                //if (tocValue != DBNull.Value)
                //    if (tocValue.ToString() != "" && tocValue.ToString() != "0")
                //    {
                ddl.SelectedValue = DataField.ToString();
                //   }
            }
            else
            {

            }
        //}
        //catch { }

    }
    protected void GVSize_PreRender(object sender, EventArgs e)
    {
        //string str = " Select * from dbo.STYLE_SIZE_DELIVERY where EDP_NUMBER = '11-7049-01'";
        //DataTable dt = new DataTable();
        //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
        //         CommandType.Text, str).Tables[0];


        //for (int i = 1; i <= 15; i++)
        //{
        //    GVSize.Columns[i].HeaderText = dt.Rows[0]["S"+i.ToString()].ToString();
        //}
    }
 
    protected void GVSize_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    string str = "Select id,size_type from Size_MA";
        //    DropDownList ddlSizeType = (DropDownList)e.Row.FindControl("ddlSizeType");
        //    fillDropDown(ddlSizeType, str, "size_type", "", "");
        //}
    }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        //string str = "Update Export_Bom_Fabric Set Import = "+ DDL_PurchaseType.SelectedValue +",UOM="+ DDL_UOM.SelectedValue +",DaysType="+ DDL_RIHType.SelectedValue +",";
        //str += " Consumption="+ txt_BudgetedQtyperGarment +",Rate="+ txt_BudgetedRatePerGrmt +",ItemRate="+ txt_Rate.Text +",LeadTime="+ txt_LeadTime +",PCD='"+ txt_PCD.Text +"',";
        //str += " RIH='" + txt_RequiredInHouse.Text + "',MOD='" + txt_MustOrderDate.Text + "',FabricDays=" + txt_RIHDays + ",Authorised_By=" + DDLAuthorisedPerson.SelectedValue + "where ID = " + Fabric_Id.Value + "";
        //SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
    }


    protected void txt_Rate_TextChanged(object sender, EventArgs e)
    {
        if (txt_Rate.Text == "0")
            DDL_FreeOfCost.SelectedValue = "Yes";
        else
            DDL_FreeOfCost.SelectedValue = "No";
    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
       // RadWindowManager1.Windows[0].VisibleOnPageLoad = true;
    }
    protected void DDLAuthorisedPerson_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void ChkPrintReq_CheckedChanged(object sender, EventArgs e)
    {

    }
    protected void LnkPReq_Click(object sender, EventArgs e)
    {
        ModalBreakup.Show();
        //{
    //    windowProcess.Visible = true;
       
    // //   RadWindowManager1.Windows[0].VisibleOnPageLoad = true;
    //    UserControl uc = (UserControl)Page.LoadControl("FabricProcessControl.ascx");
    //    windowProcess.Controls.Add(uc);
    //    windowProcess.VisibleOnPageLoad = true;
    //    //windowProcess.ContentContainer.Controls.Add(uc);


       // windowProcess.Visible = true;
    }
}

