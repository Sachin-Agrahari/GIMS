using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Drawing;
using Telerik.Web.UI.GridExcelBuilder;
using DataAccess;
using System.IO;

public partial class TandAapproval_User_OtherDetails : System.Web.UI.UserControl
{
    public Globle GBmethod = new Globle();
    protected void Page_Load(object sender, EventArgs e)
    {
        BindGrid(HUSerOtherDet.Value);
        if (!IsPostBack)
        {


        }
    }

    public void BindGrid(string key)
    {
        ViewState["Key"] = key;
        DataTable dt2 = TimeNAction.GetBOMAccFeb(key, "O");
        if (dt2.Rows.Count > 0)
        {
            GV_BomDtlsOther.DataSource = dt2;
            GV_BomDtlsOther.DataBind();
            hd_Style.Value = dt2.Rows[0]["StyleNo"].ToString();
        }
    }

    protected void GV_BomDtlsOther_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {
        // DataTable dt2 = TimeNAction.GetBOMAccFeb(ddlKeyNo.SelectedValue.ToString(), "O");
        //GV_BomDtlsOther.DataSource = dt2;
    }

    protected void lnkProduction_Click(object sender, EventArgs e)
    {
        LinkButton lblProduction = ((LinkButton)sender);

        string width = "800";
        if (lblProduction.Text == "DISCOUNT")
            width = "550";

        Session["EditableCol"] = "Hide";
        string url = "PopUp/OtherDetail.aspx?Key_Number=" + ViewState["Key"].ToString() + "&Department=" + lblProduction.Text.Replace("&","^") + "";
        string s = "window.open('" + url + "', 'popup_windowAccComDetails', 'width=" + width + ",height=700,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);

    }


    double OtherBudgetedsum = 0, OtherBudPersum = 0, OtherActualsum = 0, OtherActualPersum = 0;
    protected void GV_BomDtlsOther_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem dataItem = (GridDataItem)e.Item;
            try
            {
                OtherBudgetedsum += double.Parse((dataItem.FindControl("lblRate") as Label).Text);
            }
            catch { (dataItem.FindControl("lblRate") as Label).Text = "0"; }
            try
            {
                OtherBudPersum += double.Parse((dataItem.FindControl("lblCost") as Label).Text);
            }
            catch { (dataItem.FindControl("lblCost") as Label).Text = "0"; }
            try
            {
                OtherActualsum += double.Parse((dataItem.FindControl("lnActual") as Label).Text);
            }
            catch { (dataItem.FindControl("lnActual") as Label).Text = "0"; }
            try
            {
                OtherActualPersum += double.Parse((dataItem.FindControl("lnActualPr") as Label).Text);
            }
            catch { (dataItem.FindControl("lnActualPr") as Label).Text = "0"; }
        }
        else if (e.Item is GridFooterItem)
        {
            GridFooterItem footer = (GridFooterItem)e.Item;
            (footer.FindControl("lbTRate") as Label).Text = GBmethod.ConvertToFloat(OtherBudgetedsum.ToString(),1);
            (footer.FindControl("lbTCost") as Label).Text = GBmethod.ConvertToFloat(OtherBudPersum.ToString(),1);
            (footer.FindControl("LbActual") as Label).Text = GBmethod.ConvertToFloat(OtherActualsum.ToString(),1);
            (footer.FindControl("LbActualPr") as Label).Text =GBmethod.ConvertToFloat(OtherActualPersum.ToString(),1);
            OtherBudgetedsum = 0; OtherBudPersum = 0; OtherActualsum = 0; OtherActualPersum = 0;
        }
    }

    public void ExportToExcel(string key)
    {
        try
        {


            //Get the data from database into datatable
            #region Get Datattable
            DataTable dt = TimeNAction.GetBOMAccFeb(key, "O");



            dt.Columns[1].ColumnName = "Items";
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
            dr["Items"] = "Total";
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
             "attachment;filename=Other_Details(Key_Number=" + key + ").xls");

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

    protected void linkbtn_Actual_Click(object sender, EventArgs e)
    {
        LinkButton linkbtn_Actual = (LinkButton)sender;
        GridDataItem gvItem = (GridDataItem)linkbtn_Actual.NamingContainer;
        LinkButton lblProduction = (LinkButton)gvItem.FindControl("lblProduction");

        string width = "800";
        if (lblProduction.Text == "DISCOUNT")
            width = "550";

        Session["EditableCol"] = "Hide";
        string url = "PopUp/OtherDetail.aspx?Key_Number=" + ViewState["Key"].ToString() + "&Department=" + lblProduction.Text.Replace("&", "^") + "";
        string s = "window.open('" + url + "', 'popup_windowAccComDetails', 'width=" + width + ",height=700,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);

    }
}