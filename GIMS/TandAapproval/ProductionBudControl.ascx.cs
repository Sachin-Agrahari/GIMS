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


public partial class TandAapproval_ProductionBudControl : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //FillFabricDetail();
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
        var tocValue = "0";// DataBinder.Eval(DataItem, "ID");
        Fabric_Id.Value = tocValue.ToString();
        string str = String.Empty;
        DataTable dt = new DataTable();
   //     if (tocValue != DBNull.Value && tocValue.ToString() != "0")
            str = "Select Export_Bom_Accessory.* ,(round(((Export_Bom_Accessory.Rate * 100)/(Select top 1 Avg_Rate* CCurr_Conv from EXPORT_ORDER where EXPORT_ORDER.Key_Number = Export_Bom_Accessory.Key_Number)),2)) CostIn from Export_Bom_Accessory inner Join Accessory on Export_Bom_Accessory.Accessory = Accessory.ID where  BudGroup_Prod ='P' and Export_Bom_Accessory.Id = " + tocValue.ToString() + " ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                 CommandType.Text, str).Tables[0];
        str = " Select ID,Accessory  from Accessory where  BudGroup_Prod ='P'";
      //  fillDropDown(DDL_Fabric, str, "Accessory", "ID", dt.Rows[0]["Accessory"].ToString());   
        //txt_Rate.Text = dt.Rows[0]["ItemRate"].ToString();   
        //txt_CostIn.Text = dt.Rows[0]["CostIn"].ToString();  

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

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        //string str = "Update Export_Bom_Fabric Set Import = "+ DDL_PurchaseType.SelectedValue +",UOM="+ DDL_UOM.SelectedValue +",DaysType="+ DDL_RIHType.SelectedValue +",";
        //str += " Consumption="+ txt_BudgetedQtyperGarment +",Rate="+ txt_BudgetedRatePerGrmt +",ItemRate="+ txt_Rate.Text +",LeadTime="+ txt_LeadTime +",PCD='"+ txt_PCD.Text +"',";
        //str += " RIH='" + txt_RequiredInHouse.Text + "',MOD='" + txt_MustOrderDate.Text + "',FabricDays=" + txt_RIHDays + ",Authorised_By=" + DDLAuthorisedPerson.SelectedValue + "where ID = " + Fabric_Id.Value + "";
        //SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
    }
}

