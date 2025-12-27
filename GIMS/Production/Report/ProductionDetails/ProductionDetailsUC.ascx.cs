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
using System.Globalization;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Drawing;
using Telerik.Web.UI.GridExcelBuilder;

public partial class TandAapproval_Production_UC : System.Web.UI.UserControl
{

    public string Key_Number { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (hd_ProductionCheck.Value == "Production")
        {
            if (!Page.IsPostBack)
            {
                LodProduction(HProd_Key.Value);
            }
        }
    }

    public void LodProduction(string key)
    {
        //HiddenField KeyNumber = (HiddenField)Production.FindControl("Key_Number");
        //  Key_Number=
        try
        {
           // DataTable dt2 = TimeNAction.GetBOMAccFeb(key, "P");
            string str = "[Sp_ProdutionDetail] '" + key + "'";
            DataTable dt2 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            if (dt2.Rows.Count > 1)
            {
                GV_BomDtlsProduction.DataSource = dt2;
                GV_BomDtlsProduction.DataBind();
                hd_Style.Value = dt2.Rows[0]["StyleNo"].ToString();
                hd_Buyer.Value = dt2.Rows[0]["Buyer"].ToString();
                hd_ItemDesc.Value = dt2.Rows[0]["Descr"].ToString();
            }
            else
            {
                GV_BomDtlsProduction.DataSource = null;
                GV_BomDtlsProduction.DataBind();
            }
        }
        catch { }

    }

    protected void GV_BomDtlsProduction_ItemCommand(object source, GridCommandEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            if (e.CommandName == "ProdDetail")
            {
                Label lblProduction = (Label)e.Item.FindControl("lblProduction");
                string Buyer = "";
                if (Request.QueryString["Buyer"] != null)
                    Buyer = Request.QueryString["Buyer"].ToString();

                if (lblProduction.Text.Contains("(J)"))
                {
                    HiddenField HKey_Number = (HiddenField)e.Item.FindControl("HKey_Number");
                    string url = "../JobWork/DefaultPopup.aspx?UserControlID=2&Key_Number=" + HKey_Number.Value + "&Department=" + lblProduction.Text + "&Buyer=" + hd_Buyer.Value + "&JOBPOP=1";

                    string s = "window.open('" + url + "', 'popup_window2', 'width=880,height=500,left=200,top=100,resizable=yes,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
                }
                else
                {
                    HiddenField HKey_Number = (HiddenField)e.Item.FindControl("HKey_Number");
                    string url = "../ProductionDetails_IE/DefaultPopup.aspx?UserControlID=1&Key_Number=" + HKey_Number.Value + "&Department=" + lblProduction.Text + "&IE=1&Buyer=" + hd_Buyer.Value + "&ItemDesc="+hd_ItemDesc.Value +"";
                    string s = "window.open('" + url + "', 'popup_window1', 'width=550,height=500,left=200,top=100,resizable=yes,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
                }

            }
        }

    }

    double ProductionBudgetedsum = 0, ProductionBudPersum = 0, ProductionActualsum = 0, ProductionActualPersum = 0;

    protected void GV_BomDtlsProd_ItemDataBound(object sender, GridItemEventArgs e)
    {
        // Control Size = e.Item.FindControl("lnkActual");
        //if (!Object.Equals(Size, null))
        //{
        //    if (!Object.Equals(this.RadToolTipSize, null))
        //    {
        //        //Add the button (target) id to the tooltip manager
        //        string Depart = (e.Item.FindControl("lblProduction") as Label).Text;

        //        //this.RadToolTipSize.TargetControls.Add(target.ClientID, (e.Item as GridDataItem).GetDataKeyValue("PONUMBER").ToString(), true);
        //        this.RadToolTipManager2.TargetControls.Add(Size.ClientID, Depart.ToString(), true);
        //    }
        //}

        if (e.Item is GridDataItem)
        {
            GridDataItem dataItem = (GridDataItem)e.Item;
            try
            {
                ProductionBudgetedsum += double.Parse((dataItem.FindControl("lblRate") as Label).Text);
            }
            catch { }
            try
            {
                ProductionActualsum += double.Parse((dataItem.FindControl("lnkActual") as LinkButton).Text);
            }
            catch { }
            try
            {
                ProductionActualPersum += double.Parse((dataItem.FindControl("lbActualPr") as Label).Text);
            }
            catch { }
            try
            {
                ProductionBudPersum += double.Parse((dataItem.FindControl("lblCost") as Label).Text);
            }
            catch { }
        }
        else if (e.Item is GridFooterItem)
        {
            GridFooterItem footer = (GridFooterItem)e.Item;
            (footer.FindControl("lbTRate") as Label).Text = ProductionBudgetedsum.ToString("0.00");
            (footer.FindControl("lbTCost") as Label).Text = ProductionBudPersum.ToString("0.00");
            (footer.FindControl("LbActual") as Label).Text = ProductionActualsum.ToString("0.00");
            (footer.FindControl("LbActualPr0") as Label).Text = ProductionActualPersum.ToString("0.00");
            ProductionBudgetedsum = 0; ProductionBudPersum = 0; ProductionActualsum = 0; ProductionActualPersum = 0;
        }
    }

    protected void GV_BomDtlsProduction_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {

        // Session["KeyNumbers"] = Key_Numbers;




        //DataTable dt2 = TimeNAction.GetBOMAccFeb(ddlKeyNo.SelectedValue.ToString(), "P");
        //GV_BomDtlsProduction.DataSource = dt2;
    }

    public void ExportToExcel(string key)
    {
        try
        {


            //Get the data from database into datatable
            #region Get Datattable
            DataTable dt = TimeNAction.GetBOMAccFeb(key, "P");


            dt.Columns[1].ColumnName = "Production";
            dt.Columns[2].ColumnName = "Allocated Value";
            dt.Columns[3].ColumnName = "Allocated %";
            dt.Columns[4].ColumnName = "Actual Value";
            dt.Columns[5].ColumnName = "Actual %";

            decimal AlocValue = 0;
            decimal AlocPer = 0;
            decimal ActValue = 0;
            decimal ActPer = 0;
            DataRow dr = null;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                try
                {
                    AlocValue = AlocValue + Convert.ToDecimal(dt.Rows[i]["Allocated Value"].ToString());
                }
                catch
                { }
                try
                { AlocPer = AlocPer + Convert.ToDecimal(dt.Rows[i]["Allocated %"].ToString()); }
                catch
                { }
                try
                { ActValue = ActValue + Convert.ToDecimal(dt.Rows[i]["Actual Value"].ToString()); }
                catch
                { }
                try
                { ActPer = ActPer + Convert.ToDecimal(dt.Rows[i]["Actual %"].ToString()); }
                catch
                { }
            }
            dr = dt.NewRow();
            dr["Production"] = "Total";
            dr["Allocated Value"] = AlocValue.ToString();
            dr["Allocated %"] = AlocPer.ToString();
            dr["Actual Value"] = ActValue.ToString();
            dr["Actual %"] = ActPer.ToString();

            dt.Rows.Add(dr);
            #endregion

            //Create a dummy GridView

            GridView GridView1 = new GridView();
            GridView1.AllowPaging = false;
            GridView1.DataSource = dt;
            GridView1.DataBind();

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition",
             "attachment;filename=Production_Summary(Key_Number=" + key + ").xls");

            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            GridView1.HeaderRow.Style.Add("background-color", "#6B696B");
            //for (int i = 0; i < GridView1.Rows.Count; i++)
            //{
            //    //Apply text style to each Row
            //    GridView1.Rows[i].Attributes.Add("class", "textmode");
            //}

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
}

