using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class TandAapproval_Controls_BudgetingByGroup : System.Web.UI.UserControl
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            HkeyNumber.Value = Session["KeyGroup"].ToString();
            Session.Remove("KeyGroup");
        }
        BindGrid(HkeyNumber.Value, Request.QueryString["GrupBy"]);
    }
    int ColCount;
    public void BindGrid(string Key, string GroupBy)
    {


        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Sp_BudgetGroupSummary '" + Key + "','" + GroupBy + "'").Tables[0];
        if (dt.Rows.Count > 0)
        {
            ColCount = dt.Columns.Count;
            GrdBudgetingGroup.DataSource = dt;
            GrdBudgetingGroup.DataBind();
        }
        //var nameValueCollection = HttpUtility.ParseQueryString(HttpContext.Current.Request.QueryString.ToString());
        //nameValueCollection.Remove(Key);
        //string url = HttpContext.Current.Request.Path + "?" + nameValueCollection;

    }

    public void ExportToExcel()
    {
        try
        {

            string Key = HkeyNumber.Value;
            string GroupBy = Request.QueryString["GrupBy"];
            DataTable dt = new DataTable();
            //Get the data from database into datatable
            #region Get Datattable
            try
            {
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Sp_BudgetGroupSummary '" + Key + "','" + GroupBy + "'").Tables[0];
            }
            catch
            {

            }
            #endregion

            //Create a dummy GridView

            GridView GridView1 = new GridView();
            GridView1.AllowPaging = false;
            GridView1.DataSource = dt;
            GridView1.DataBind();

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition",
             "attachment;filename=BudgetingGroupSummary.xls");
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
    protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
    {
        ExportToExcel();
    }

    decimal NetTotal = 0;
    decimal CostTotal = 0;
    decimal SaleTotal = 0;

    protected void GrdBudgetingGroup_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item.ItemType == GridItemType.Item || e.Item.ItemType == GridItemType.AlternatingItem)
        {
            // add the UnitPrice and QuantityTotal to the running total variables
            NetTotal += Convert.ToDecimal(DataBinder.Eval(e.Item.DataItem, "NetLac"));
            CostTotal += Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "CostLac"));
            SaleTotal += Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "SaleLac"));
        }
        else if (e.Item.ItemType == GridItemType.Footer)
        {
            e.Item.Cells[ColCount - 3].Text = "Total:";
            // for the Footer, display the running totals
            e.Item.Cells[ColCount - 2].Text = SaleTotal.ToString();
            e.Item.Cells[ColCount - 1].Text = CostTotal.ToString();
            e.Item.Cells[ColCount].Text = NetTotal.ToString();

            e.Item.Cells[ColCount - 2].HorizontalAlign = HorizontalAlign.Right;
            e.Item.Cells[ColCount-1 ].HorizontalAlign = HorizontalAlign.Right;
            e.Item.Cells[ColCount].HorizontalAlign = HorizontalAlign.Right;
            e.Item.Font.Bold = true;
        }
        //e.Item["NetAmt"].
    }

    public int w;
    protected void GrdBudgetingGroup_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
    {
        GridColumn column = e.Column as GridColumn;
        if (column.DataType == typeof(int)
           || column.DataType == typeof(decimal)
           || column.DataType == typeof(float)
            || column.DataType == typeof(double)
             || column.DataType == typeof(Int32)

                )
        {
            column.HeaderStyle.HorizontalAlign = HorizontalAlign.Center;
            column.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
            if (column.HeaderText == "Cut to Ship. %" || column.HeaderText == "Cut Qty" || column.HeaderText == "Ship Qty")
            {
                column.ItemStyle.Width = 50;
                column.HeaderStyle.Width = 50;
            }
            else if (column.HeaderText == "Order Qty")
            {
                column.ItemStyle.Width = 55;
                column.HeaderStyle.Width = 55;
            }
            else
            {
                if (column.HeaderText == "SaleLac")
                    column.HeaderText = "Sale (Lac)";
                if (column.HeaderText == "CostLac")
                    column.HeaderText = "Cost (Lac)";
                if (column.HeaderText == "NetLac")
                    column.HeaderText = "Net (Lac)";
                column.ItemStyle.Width = 30;
                column.HeaderStyle.Width = 30;
            }

            w += (int)column.ItemStyle.Width.Value;
        }
        else
        {
            column.ItemStyle.HorizontalAlign = HorizontalAlign.Left;
            column.ItemStyle.Width = 50;
            column.HeaderStyle.Width = 50;
            w += 50;
        }
    }
    protected void GrdBudgetingGroup_DataBound(object sender, EventArgs e)
    {
        GrdBudgetingGroup.Width = w;
        w = 0;
    }
}