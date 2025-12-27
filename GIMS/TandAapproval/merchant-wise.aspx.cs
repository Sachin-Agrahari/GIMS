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

public partial class TandAapproval_merchant_wise : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserProfile"] != null)
            {
                ddlMerchant.DataSource = TimeNAction.GetMerchantwiseDtls(Session["CookieConnection"].ToString());
                ddlMerchant.DataBind();
                ddlMerchant.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
                ddlBuyer.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
                ddlBrand.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
                ddlStyle.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
                ddlKeyNo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
                tblLink.Visible = false;
                GV_MS.Visible = false;
                GV__BOM.Visible = false;
                GV_BomDtlsAccFab.Visible = false;
                tblBom.Visible = false;
                GV_TandA.Visible = false;
            }
            else
            {
                Response.Redirect("../Default.aspx");
            }

        }
    }
    protected void ddlBuyer_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlBrand.DataSource = TimeNAction.GetBrandwiseDtls(Convert.ToInt32(ddlBuyer.SelectedValue.ToString()), Session["CookieConnection"].ToString());
        ddlBrand.DataBind();
        ddlBrand.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        ddlStyle.Items.Clear();
        ddlStyle.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        ddlKeyNo.Items.Clear();
        ddlKeyNo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        tblLink.Visible = false;
        GV_MS.Visible = false;
        GV__BOM.Visible = false;
        GV_BomDtlsAccFab.Visible = false;
        tblBom.Visible = false;
        GV_TandA.Visible = false;
    }

    protected void ddlBrand_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dt = TimeNAction.GetStylewiseDtls(ddlBrand.SelectedItem.Text, Session["CookieConnection"].ToString());

        if (DDL_shipped.SelectedValue.ToString() == "Unshipped")
        {
            DataView dv = new DataView(dt);
            dv.RowFilter = "StatusShipped='Un Shipped' or StatusShipped='Partial'";
            ddlStyle.DataSource = dv;
        }
        else
            if (DDL_shipped.SelectedValue.ToString() == "Shipped")
            {
                DataView dv = new DataView(dt);
                dv.RowFilter = "StatusShipped='Short Shipped' or StatusShipped='Shipped'";
                ddlStyle.DataSource = dv;
                //Select("(StatusShipped='Short Shipped') or (StatusShipped='Shipped')");
                // GV_TandA.DataSource = TimeNAction.GetTNABuyerWise(DateTime.Now, Session["CookieConnection"].ToString(), ddlKeyNo.SelectedItem.ToString());
            }
            else
            {
                ddlStyle.DataSource = dt;
            }

        ddlStyle.DataBind();
        ddlStyle.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        ddlKeyNo.Items.Clear();
        ddlKeyNo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        tblLink.Visible = false;
        GV_MS.Visible = false;
        GV__BOM.Visible = false;
        tblBom.Visible = false;
        GV_BomDtlsAccFab.Visible = false;
        GV_TandA.Visible = false;
    }
    protected void ddlStyle_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlKeyNo.DataSource = TimeNAction.GetKeyNoDtls(Convert.ToInt32(ddlBuyer.SelectedValue.ToString()), ddlBrand.SelectedItem.Text, ddlStyle.SelectedItem.Text, Session["CookieConnection"].ToString());
        ddlKeyNo.DataBind();
        ddlKeyNo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        tblLink.Visible = false;
        GV_MS.Visible = false;
        GV__BOM.Visible = false;
        GV_BomDtlsAccFab.Visible = false;
        tblBom.Visible = false;
        GV_TandA.Visible = false;
    }
    protected void ddlKeyNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        tblLink.Visible = true;
        GV_MS.Visible = false;
        GV__BOM.Visible = false;
        tblBom.Visible = false;
        GV_BomDtlsAccFab.Visible = false;
        GV_TandA.Visible = false;
    }
    protected void GV_MS_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        GV_MS.DataSource = TimeNAction.GetBOMDtls(ddlKeyNo.SelectedItem.Text);
    }
    protected void lnBOM_Click(object sender, EventArgs e)
    {
        if ((Session["UID"] != null) && (Session["CookieConnection"] != null))
        {
            DataTable dt = TimeNAction.GetBOMDtls(ddlKeyNo.SelectedItem.Text);
            lblBuyer.Text = dt.Rows[0]["Buyer_Name"].ToString();
            lblFabric.Text = dt.Rows[0]["FABRIC"].ToString();
            lblPrint.Text = dt.Rows[0]["FabPrint"].ToString() + "  /  " + dt.Rows[0]["FabColor"].ToString();
            lblStyle.Text = dt.Rows[0]["STYLENO"].ToString() + "  /  " + dt.Rows[0]["QUALITY"].ToString();
            lblBrand.Text = dt.Rows[0]["brand"].ToString();
            lblDesc.Text = dt.Rows[0]["long_description"].ToString();
            lblSeason.Text = dt.Rows[0]["season"].ToString();
            lblTotalQty.Text = dt.Rows[0]["TOTAL_QUANTITY"].ToString();
            lblAgeGrp.Text = dt.Rows[0]["AGDesc"].ToString();
            lblAvgRate.Text = dt.Rows[0]["Avg_Rate"].ToString();
            lblSampProd.Text = dt.Rows[0]["Merchant"].ToString() + " / " + dt.Rows[0]["ProdMerchant"].ToString();
            lblSMV.Text = dt.Rows[0]["SMV"].ToString();
            DataTable dt2 = TimeNAction.GetBOMAccFabDtls(ddlKeyNo.SelectedItem.Text);
            GV__BOM.DataSource = dt;
            GV_BomDtlsAccFab.DataSource = dt2;
            GV__BOM.DataBind();
            GV_BomDtlsAccFab.DataBind();
            GV__BOM.Visible = true;
            GV_BomDtlsAccFab.Visible = true;
            tblBom.Visible = true;
            GV_MS.Visible = false;
            GV_TandA.Visible = false;
        }
        else
        {
            Response.Redirect("../Default.aspx");
        }
    }
    protected void lnMS_Click(object sender, EventArgs e)
    {
        if ((Session["UID"] != null) && (Session["CookieConnection"] != null))
        {
            GV_MS.DataSource = TimeNAction.GetMSDtls(ddlKeyNo.SelectedItem.Text);
            GV_MS.DataBind();
            GV_MS.Visible = true;
            GV__BOM.Visible = false;
            GV_BomDtlsAccFab.Visible = false;
            tblBom.Visible = false;
            GV_TandA.Visible = false;
        }
        else
        {
            Response.Redirect("../Default.aspx");
        }
    }
    protected void GV__BOM_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        if ((Session["UID"] != null) && (Session["CookieConnection"] != null))
        {
            GV__BOM.DataSource = TimeNAction.GetBOMDtls(ddlKeyNo.SelectedItem.Text);
        }
        else
        {
            Response.Redirect("../Default.aspx");
        }
    }
    protected void GV_TandA_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        if ((Session["UID"] != null) && (Session["CookieConnection"] != null))
        {
            GV_TandA.DataSource = TimeNAction.GetTNABuyerWise(DateTime.Now, Session["CookieConnection"].ToString(), ddlKeyNo.SelectedItem.ToString());
        }
        else
        {
            Response.Redirect("../Default.aspx");
        }

    }
    protected void lnTNA_Click(object sender, EventArgs e)
    {
        if ((Session["UID"] != null) && (Session["CookieConnection"] != null))
        {
            DataTable dt = TimeNAction.GetTNABuyerWise(DateTime.Now, Session["CookieConnection"].ToString(), ddlKeyNo.SelectedItem.ToString());
            if (Session["UserProfile"].ToString() == "ADMIN")
            {
                GV_TandA.DataSource = dt;
            }
            else
            {
                DataView dv = new DataView(dt);
                dv.RowFilter = "user_nm=" + Convert.ToInt32(Session["UID"].ToString()) + "";
                GV_TandA.DataSource = dv;
            }

            GV_TandA.DataBind();
            GV_TandA.Visible = true;
            GV__BOM.Visible = false;
            GV_BomDtlsAccFab.Visible = false;
            tblBom.Visible = false;
            GV_MS.Visible = false;
        }
        else
        {
            Response.Redirect("../Default.aspx");
        }
    }

    protected void DP_HDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
    {
        Telerik.Web.UI.GridItem cmdItem = GV_TandA.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.CommandItem)[0];
        Telerik.Web.UI.RadDatePicker _DP_HDate = cmdItem.FindControl("DP_HDate") as Telerik.Web.UI.RadDatePicker;
        if ((_DP_HDate != null) && (_DP_HDate.SelectedDate.Value.ToString() != ""))
        {
            DateTime dtSelected = _DP_HDate.SelectedDate.Value;
            DataTable dt = TimeNAction.GetTNABuyerWise(_DP_HDate.SelectedDate.Value, Session["CookieConnection"].ToString(), ddlKeyNo.SelectedItem.ToString());
            if (DDL_shipped.SelectedValue.ToString() == "Unshipped")
            {
                GV_TandA.DataSource = dt.Select("(StatusShipped='Un Shipped') or (StatusShipped='Partial')");
            }
            else
                if (DDL_shipped.SelectedValue.ToString() == "Shipped")
                {
                    GV_TandA.DataSource = dt.Select("(StatusShipped='Short Shipped') or (StatusShipped='Shipped')");
                    // GV_TandA.DataSource = TimeNAction.GetTNABuyerWise(DateTime.Now, Session["CookieConnection"].ToString(), ddlKeyNo.SelectedItem.ToString());
                }
                else
                {
                    GV_TandA.DataSource = dt;
                }
            GV_TandA.DataBind();
            _DP_HDate.SelectedDate = dtSelected;
        }
    }
    protected void DDL_shipped_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlBrand.SelectedItem != null)
        {
            DataTable dt = TimeNAction.GetStylewiseDtls(ddlBrand.SelectedItem.Text, Session["CookieConnection"].ToString());

            if (DDL_shipped.SelectedValue.ToString() == "Unshipped")
            {
                DataView dv = new DataView(dt);
                dv.RowFilter = "StatusShipped='Un Shipped' or StatusShipped='Partial'";
                ddlStyle.DataSource = dv;
            }
            else
                if (DDL_shipped.SelectedValue.ToString() == "Shipped")
                {
                    DataView dv = new DataView(dt);
                    dv.RowFilter = "StatusShipped='Short Shipped' or StatusShipped='Shipped'";
                    ddlStyle.DataSource = dv;
                    //Select("(StatusShipped='Short Shipped') or (StatusShipped='Shipped')");
                    // GV_TandA.DataSource = TimeNAction.GetTNABuyerWise(DateTime.Now, Session["CookieConnection"].ToString(), ddlKeyNo.SelectedItem.ToString());
                }
                else
                {
                    ddlStyle.DataSource = dt;
                }

            ddlStyle.DataBind();
            ddlStyle.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
            ddlKeyNo.Items.Clear();
            ddlKeyNo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
            tblLink.Visible = false;
            GV_MS.Visible = false;
            GV__BOM.Visible = false;
            GV_BomDtlsAccFab.Visible = false;
            tblBom.Visible = false;
            GV_TandA.Visible = false;
        }
    }
    protected void ddlMerchant_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlBuyer.DataSource = TimeNAction.GetBuyerwiseMerchantDtls(Session["CookieConnection"].ToString(), ddlMerchant.SelectedItem.ToString());
        ddlBuyer.DataBind();
        ddlBuyer.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        tblLink.Visible = false;
        GV_MS.Visible = false;
        GV__BOM.Visible = false;
        GV_BomDtlsAccFab.Visible = false;
        tblBom.Visible = false;
        GV_TandA.Visible = false;
    }
}
