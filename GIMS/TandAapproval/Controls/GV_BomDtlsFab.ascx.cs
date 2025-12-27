using DataAccess;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class TandAapproval_Controls_GV_BomDtlsFab : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindGrid();
        }
    }

    public void BindGrid()
    {
        DataTable dt2 = TimeNAction.GetBOMAccFeb(HKey_Number.Value, "F");
        GV_BomDtlsFab.DataSource = dt2;
        GV_BomDtlsFab.DataBind();

    }
    protected void GV_BomDtlsFab_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {
        DataTable dt2 = TimeNAction.GetBOMAccFeb(HKey_Number.Value, "F");
        GV_BomDtlsFab.DataSource = dt2;
    }

    double FebBudgetedsum = 0, FebBudPersum = 0, ActualTot, ActualTotPer;

    protected void GV_BomDtlsFab_ItemCommand(object source, GridCommandEventArgs e)
    {
        if (e.CommandName == RadGrid.ExpandCollapseCommandName)
        {
          //  ((GridDataItem)e.Item).ChildItem.FindControl("InnerContainer").Visible =!e.Item.Expanded;
            
        }

        if (e.CommandName == "FName")
        {
            //UserControl uc2 = (UserControl)LoadControl("~/FabricControl.ascx");
            // Window1.Visible = true;
        }
    }
    protected void GV_BomDtlsFab_UpdateCommand(object source, GridCommandEventArgs e)
    {

    }
    protected void GV_BomDtlsFab_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridNestedViewItem)
        {
           // e.Item.FindControl("InnerContainer").Visible = ((GridNestedViewItem)e.Item).Parent.ParentItem.Expanded;
        }
    }
    protected void GV_BomDtlsFab_PreRender(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            GV_BomDtlsFab.MasterTableView.Items[0].Expanded = true;
            GV_BomDtlsFab.MasterTableView.Items[0].ChildItem.FindControl("InnerContainer").Visible = true;
        }
    }
    protected void GV_BomDtlsFab_DetailTableDataBind(object source, GridDetailTableDataBindEventArgs e)
    {
        GridDataItem dataItem = (GridDataItem)e.DetailTableView.ParentItem;
        switch (e.DetailTableView.Name)
        {
            case "FabricDetails":
                {
                    string Style_Ref_ID = dataItem.GetDataKeyValue("Style_Ref_ID").ToString();

                    string str = " Select Style_Fabric.ID,Fabric.Fabric,P.[Print],Colour.Name Color,purchase_type.purchase_type,cutting_avg Qty,Unit.Units,value , ";
                    str += " case when Style_Fabric.DaysType = 'Before' then convert(varchar(20),DateAdd(dd,-Style_Fabric.FabricDays,Style_Fabric.PCD),106) else  convert(varchar(20),DateAdd(dd,Style_Fabric.FabricDays,Style_Fabric.PCD),106) end  RIH,case when Style_Fabric.purchase_type = 2 ";
                    str += " then convert(varchar(20),DateAdd(dd,60,Style_Fabric.PCD),106) else  convert(varchar(20),DateAdd(dd,45,Style_Fabric.PCD),106) end  MOD,[User] Authorised_By  from Style_Fabric   inner Join Fabric on Style_Fabric.Fabric  = Fabric.ID ";
                    str += " Left Join [Print] P on Style_Fabric.[Print] =P.ID Left Join Colour on Colour.ID = Style_Fabric.Colour inner join purchase_Type on purchase_Type.ID = Style_Fabric.purchase_type ";
                    str += " inner Join Unit on  Unit.id = Style_Fabric.IUnit  left Join User_Right on User_Right.ID = Style_Fabric.Authorised_By  where Style_Ref_ID = " + Style_Ref_ID + " and Fabric.ID = " + ((HiddenField)dataItem.FindControl("HFabricID")).Value + " ";

                    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                    e.DetailTableView.DataSource = dt;

                    break;
                }
        }
    }

    protected void GV_BomDtlsFab_ItemDataBound(object sender, GridItemEventArgs e)
    {

        if (e.Item.ItemType == GridItemType.Item || e.Item.ItemType == GridItemType.AlternatingItem)
        {
            GridDataItem dataItem = (GridDataItem)e.Item;
            Label lblRate = (Label)e.Item.FindControl("lblRate");
            try
            {
                //Label lblRate = dataItem.FindControl("lblRate") as Label;


                if (lblRate.Text != "")
                    FebBudgetedsum += double.Parse((e.Item.FindControl("lblRate") as Label).Text);

                //   FebBudgetedsum += double.Parse(lblRate.Text);
            }
            catch { }

            try
            {
                FebBudPersum += double.Parse((dataItem.FindControl("lblCost") as Label).Text);
            }
            catch { }
            try
            {
                ActualTot += double.Parse((dataItem.FindControl("lblActual") as Label).Text);

            }
            catch { }
            try
            {
                ActualTotPer += double.Parse((dataItem.FindControl("lblActualPer") as Label).Text);

            }
            catch { }
        }
        else if (e.Item is GridFooterItem)
        {
            try
            {
                GridFooterItem footer = (GridFooterItem)e.Item;
                (footer.FindControl("lbTRate") as Label).Text = FebBudgetedsum.ToString("0.00");
                (footer.FindControl("lbTCost") as Label).Text = FebBudPersum.ToString("0.00");

                (footer.FindControl("LblActualTot") as Label).Text = ActualTot.ToString("0.00");
                (footer.FindControl("LblActualTotPer") as Label).Text = ActualTotPer.ToString("0.00");
                FebBudgetedsum = 0; FebBudPersum = 0;
                ActualTot = 0; ActualTotPer = 0;
            }
            catch { }
        }
    }
}