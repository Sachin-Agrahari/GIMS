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

public partial class TandAapproval_Controls_IE_ManPowerCosting : System.Web.UI.UserControl
{
    decimal CUTTING_Qty = 0, CUTTING_Cost = 0, CUTTING_AvgCost = 0,
      FINISHING_Qty = 0, FINISHING_Cost = 0, FINISHING_AvgCost = 0,
      PACKING_Qty = 0, PACKING_Cost = 0, PACKING_AvgCost = 0,
      SEWING_Qty = 0, SEWING_Cost = 0, SEWING_AvgCost = 0,
      WASHING_Qty = 0, WASHING_Cost = 0, WASHING_AvgCost = 0
      , EMBROIDERY_Qty = 0, EMBROIDERY_Cost = 0, EMBROIDERY_AvgCost = 0, SumTotalCost;

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void BindGrid(string FromDate, string ToDate, string Premises)
    {
        try
        {
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "sp_SelectIE_ManpowerCosting '" + FromDate + "','" + ToDate + "'").Tables[0];

            if (Premises == "All")
            {
                gv_ManpowerCosting.DataSource = dt;
                gv_ManpowerCosting.DataBind();
            }
            else
            {
                DataView dv;
                dv = new DataView(dt, "Premises='" + Premises + "'", "Premises asc", DataViewRowState.CurrentRows);

                gv_ManpowerCosting.DataSource = dv;
                gv_ManpowerCosting.DataBind();
            }



        }
        catch
        {
        }
    }

    protected void gv_ManpowerCosting_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            #region Get Sum
            try
            {
                CUTTING_Qty += Convert.ToDecimal(((Label)e.Item.FindControl("Lbl_CutQty")).Text);
            }
            catch
            { }
            try
            {
                CUTTING_Cost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_CutCost")).Text);
            }
            catch
            { }
            try
            {
                CUTTING_AvgCost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_CutAvg")).Text);
            }
            catch
            { }
            try
            {
                FINISHING_Qty += Convert.ToDecimal(((Label)e.Item.FindControl("Lbl_FinishQty")).Text);
            }
            catch
            { }
            try
            {
                FINISHING_Cost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_FinishCost")).Text);
            }
            catch
            { }
            try
            {
                FINISHING_AvgCost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_FinishAvg")).Text);
            }
            catch
            { }
            try
            {

                PACKING_Qty += Convert.ToDecimal(((Label)e.Item.FindControl("Lbl_PackQty")).Text);
            }
            catch
            { }
            try
            {
                PACKING_Cost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_PackCost")).Text);
            }
            catch
            { }
            try
            {
                PACKING_AvgCost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_PackAvg")).Text);
            }
            catch { }
            try
            {

                SEWING_Qty += Convert.ToDecimal(((Label)e.Item.FindControl("Lbl_SewQty")).Text);
            }
            catch
            { }
            try
            {
                SEWING_Cost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_SewCost")).Text);
            }
            catch
            { }
            try
            {

                SEWING_AvgCost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_SewAvg")).Text);
            }
            catch
            { }
            try
            {
                WASHING_Qty += Convert.ToDecimal(((Label)e.Item.FindControl("Lbl_WashQty")).Text);
            }
            catch
            { }
            try
            {
                WASHING_Cost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_WashCost")).Text);
            }
            catch
            { }
            try
            {
                WASHING_AvgCost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_WashAvg")).Text);
            }
            catch
            { }
            try
            {
                EMBROIDERY_Qty += Convert.ToDecimal(((Label)e.Item.FindControl("Lbl_EmbroideryQty")).Text);
            }
            catch
            { }
            try
            {
                EMBROIDERY_Cost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_EmbroiderytCost")).Text);
            }
            catch
            { }
            try
            {
                EMBROIDERY_AvgCost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_EmbroideryAvg")).Text);
            }
            catch
            { }
            try
            {
                SumTotalCost += Convert.ToDecimal(((Label)e.Item.FindControl("lbl_Total_Qty")).Text);
            }
            catch
            { }
            #endregion
        }

        if (e.Item is GridFooterItem)
        {
            #region Set Sum
            try
            {
                ((Label)e.Item.FindControl("Lbl_TotalCutQty")).Text = CUTTING_Qty.ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_TotalCutCost")).Text = CUTTING_Cost.ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_TotalCutAvg")).Text = Math.Round((CUTTING_Cost / CUTTING_Qty), 2).ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("Lbl_TotalFinishQty")).Text = FINISHING_Qty.ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_TotalFinishCost")).Text = FINISHING_Cost.ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_TotalFinishAvg")).Text = Math.Round((FINISHING_Cost / FINISHING_Qty), 2).ToString();
            }
            catch
            { }
            try
            {

                ((Label)e.Item.FindControl("Lbl_TotalPackQty")).Text = PACKING_Qty.ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_TotalPackCost")).Text = PACKING_Cost.ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_TotalPackAvg")).Text = Math.Round((PACKING_Cost / PACKING_Qty), 2).ToString();
            }
            catch { }
            try
            {

                ((Label)e.Item.FindControl("Lbl_TotalSewQty")).Text = SEWING_Qty.ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_TotalSewCost")).Text = SEWING_Cost.ToString();
            }
            catch
            { }
            try
            {

                ((Label)e.Item.FindControl("lbl_TotalSewAvg")).Text = Math.Round((SEWING_Cost / SEWING_Qty), 2).ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("Lbl_TotalWashQty")).Text = WASHING_Qty.ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_TotalWashCost")).Text = WASHING_Cost.ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_TotalWashAvg")).Text = Math.Round((WASHING_Cost / WASHING_Qty), 2).ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("Lbl_TotalEmbroideryQty")).Text = EMBROIDERY_Qty.ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_TotalEmbroideryCost")).Text = EMBROIDERY_Cost.ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_TotalEmbroideryAvg")).Text = Math.Round((EMBROIDERY_Cost / EMBROIDERY_Qty), 2).ToString();
            }
            catch
            { }
            try
            {
                ((Label)e.Item.FindControl("lbl_SumTotal_Qty")).Text = SumTotalCost.ToString();
            }
            catch
            { }
            #endregion
        }
    }
}