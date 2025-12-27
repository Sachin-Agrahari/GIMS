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


public partial class TandAapproval_FabricControl : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //FillFabricDetail();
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
        FillFabricDetail();
    }

    void FillFabricDetail()
    {
        var tocValue = DataBinder.Eval(DataItem, "ID");
        Fabric_Id.Value = tocValue.ToString();
        string str = String.Empty;
        DataTable dt = new DataTable();
        if (tocValue != DBNull.Value && tocValue.ToString() != "0")
            str = "Select Export_Bom_Accessory.* ,(round(((Export_Bom_Accessory.Rate * 100)/(Select top 1 Avg_Rate* CCurr_Conv from EXPORT_ORDER where EXPORT_ORDER.Key_Number = Export_Bom_Accessory.Key_Number)),2)) CostIn from Export_Bom_Accessory inner Join Accessory on Export_Bom_Accessory.Accessory = Accessory.ID where  Accessory.BudGroup ='A' and Export_Bom_Accessory.Id = " + tocValue.ToString() + " ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                 CommandType.Text, str).Tables[0];

        str = " Select ID,Accessory  from Accessory where BudGroup ='A'";
        fillDropDown(DDL_Fabric, str, "Accessory", "ID", dt.Rows[0]["Accessory"].ToString());
        DDL_PurchaseType.Items.Add("Local");
        DDL_PurchaseType.Items.Add("Import");
        DDL_PurchaseType.SelectedValue = dt.Rows[0]["Import"].ToString();
        str = "SELECT [User] As AuthPerson,ID From User_Right Where IsNull([User],'') <> '' Order By 1 ";
            fillDropDown(DDLAuthorisedPerson, str, "AuthPerson", "ID", "");
        str = "SELECT Units,ID From Unit Order By Units";
            fillDropDown(DDL_UOM, str, "Units", "ID", dt.Rows[0]["UOM"].ToString());
        DDL_RIHType.Items.Add("Before");
        DDL_RIHType.Items.Add("After");
        DDL_RIHType.SelectedValue = dt.Rows[0]["DaysType"].ToString();
        txt_BudgetedQtyperGarment.Text = dt.Rows[0]["Consumption"].ToString();
        txt_BudgetedRatePerGrmt.Text = dt.Rows[0]["Rate"].ToString();
        txt_Rate.Text = dt.Rows[0]["ItemRate"].ToString();
        if (txt_Rate.Text == "0")
            txt_FreeCost.Text = "Yes";
        else
            txt_FreeCost.Text = "No";
        txt_CostIn.Text = dt.Rows[0]["CostIn"].ToString();
        txt_Rate.Text = dt.Rows[0]["Cost"].ToString();
        txt_LeadTime.Text = dt.Rows[0]["LeadTime"].ToString();
        txt_PCD.Text = dt.Rows[0]["PCD"].ToString();
        txt_RequiredInHouse.Text = dt.Rows[0]["RIH"].ToString();
        txt_MustOrderDate.Text = dt.Rows[0]["MOD"].ToString();
        txt_RIHDays.Text = dt.Rows[0]["AccessoryDays"].ToString();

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
            ddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", "0"));
            ddl.DataBind();
            

            if (DataField != "")
            {
                //object tocValue = DataBinder.Eval(DataItem, DataField);
                //if (tocValue != DBNull.Value)
                //    if (tocValue.ToString() != "" && tocValue.ToString() != "0")
                //    {
                        ddl.SelectedValue = DataField.ToString();
                //   }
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
        string str = "Update Export_Bom_Fabric Set Import = "+ DDL_PurchaseType.SelectedValue +",UOM="+ DDL_UOM.SelectedValue +",DaysType="+ DDL_RIHType.SelectedValue +",";
        str += " Consumption="+ txt_BudgetedQtyperGarment +",Rate="+ txt_BudgetedRatePerGrmt +",ItemRate="+ txt_Rate.Text +",LeadTime="+ txt_LeadTime +",PCD='"+ txt_PCD.Text +"',";
        str += " RIH='" + txt_RequiredInHouse.Text + "',MOD='" + txt_MustOrderDate.Text + "',FabricDays=" + txt_RIHDays + ",Authorised_By=" + DDLAuthorisedPerson.SelectedValue + "where ID = " + Fabric_Id.Value + "";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
    }


    protected void txt_Rate_TextChanged(object sender, EventArgs e)
    {
        if (txt_Rate.Text == "0")
            txt_FreeCost.Text = "Yes";
        else
            txt_FreeCost.Text = "No";
    }
}

