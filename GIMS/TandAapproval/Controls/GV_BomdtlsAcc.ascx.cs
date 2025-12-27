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

public partial class TandAapproval_Controls_GV_BomdtlsAcc : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        BindGrid();
    }

    public void BindGrid()
    {
        DataTable dt2 = TimeNAction.GetBOMAccFeb(HKey_Number.Value, "A");
        GV_BomDtlsAcc.DataSource = dt2;
        GV_BomDtlsAcc.DataBind();
    }
    protected void GV_BomDtlsAcc_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {
        DataTable dt2 = TimeNAction.GetBOMAccFeb(HKey_Number.Value, "A");
        GV_BomDtlsAcc.DataSource = dt2;
    }
    double AccBudgetedsum = 0, AccBudPersum = 0, ActualTotAcc, ActualTotPerAcc;
    protected void GV_BomDtlsAcc_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem dataItem = (GridDataItem)e.Item;
            try
            {
                AccBudgetedsum += double.Parse((dataItem.FindControl("lblRate") as Label).Text);
            }
            catch { }
            try
            {
                AccBudPersum += double.Parse((dataItem.FindControl("lblCost") as Label).Text);
            }
            catch { }
            try
            {
                ActualTotAcc += double.Parse((dataItem.FindControl("lblActual") as Label).Text);

            }
            catch { }
            try
            {
                ActualTotPerAcc += double.Parse((dataItem.FindControl("lblActualPer") as Label).Text);

            }
            catch { }
        }
        else if (e.Item is GridFooterItem)
        {
            GridFooterItem footer = (GridFooterItem)e.Item;
            (footer.FindControl("lbTRate") as Label).Text = AccBudgetedsum.ToString("0.00");
            (footer.FindControl("lbTCost") as Label).Text = AccBudPersum.ToString("0.00");

            (footer.FindControl("lbTActual") as Label).Text = ActualTotAcc.ToString("0.00");
            (footer.FindControl("lbTActualPer") as Label).Text = ActualTotPerAcc.ToString("0.00");

            AccBudgetedsum = 0; AccBudPersum = 0; ActualTotAcc = 0; ActualTotPerAcc = 0;
        }
    }
    protected void GV_BomDtlsAcc_DetailTableDataBind(object source, GridDetailTableDataBindEventArgs e)
    {
        GridDataItem dataItem = (GridDataItem)e.DetailTableView.ParentItem;
        switch (e.DetailTableView.Name)
        {
            case "AccDetails":
                {
                    string Style_Ref_ID = dataItem.GetDataKeyValue("Style_Ref_ID").ToString();

                    string str = " Select Style_Accessory.ID,Accessory.Accessory,P.[Print],Colour.Name Color,purchase_type.purchase_type,cutting_avg Qty,Unit.Units,value , ";
                    str += " case when Style_Accessory.DaysType = 'Before' then convert(varchar(20),DateAdd(dd,-Style_Accessory.AccessoryDays,Style_Accessory.PCD),106) else  convert(varchar(20),DateAdd(dd,Style_Accessory.AccessoryDays,Style_Accessory.PCD),106) end  RIH,case when Style_Accessory.purchase_type = 2 ";
                    str += " then convert(varchar(20),DateAdd(dd,60,Style_Accessory.PCD),106) else  convert(varchar(20),DateAdd(dd,45,Style_Accessory.PCD),106) end  MOD,[User] Authorised_By  from Style_Accessory   inner Join Accessory on Style_Accessory.Accessory  = Accessory.ID ";
                    str += " Left Join [Print] P on Style_Accessory.[Print] =P.ID Left Join Colour on Colour.ID = Style_Accessory.Colour inner join purchase_Type on purchase_Type.ID = Style_Accessory.purchase_type ";
                    str += " inner Join Unit on  Unit.id = Style_Accessory.IUnit  left Join User_Right on User_Right.ID = Style_Accessory.Authorised_By  where Style_Ref_ID = " + Style_Ref_ID + " and Accessory.ID = " + ((HiddenField)dataItem.FindControl("HStyle_AccessoryID")).Value + " ";

                    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                    e.DetailTableView.DataSource = dt;

                    break;
                }
        }
    }
    protected void GV_BomDtlsAcc_PreRender(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            GV_BomDtlsAcc.MasterTableView.Items[0].Expanded = true;
            GV_BomDtlsAcc.MasterTableView.Items[0].ChildItem.FindControl("InnerContainer").Visible = true;
            //  V_BomDtlsAcc.MasterTableView.Items[0].ChildItem.FindControl("EditCommandColumn1").Visible = true;
        }
    }
}