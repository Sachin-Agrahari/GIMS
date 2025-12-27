using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using Telerik.Web.UI;
using Microsoft.ApplicationBlocks.Data;
using System.Reflection;
//using ServiceReference1;
public partial class StyleFabric_OCRSummary : System.Web.UI.UserControl
{
    #region Globle
    string validation = "";
    string strSumValidation = "";

    decimal SumReceived = 0,
    sumConsumed = 0,
    sumInStock = 0,
    sumLeftQty = 0,
    SumRequired_Qty = 0,
    sumRequisition = 0,
    sumMOQ = 0,
    SumReOrder_Qty = 0,
    SumPO_Qty = 0,
    SumRec_Qty = 0,
    SumFOC_Qty = 0,
    SumExtra_Qty = 0,
    SumGRN_Qty = 0,
    SumCon_Qty = 0,
     SumTransfer_Qty = 0,
    SumTransfer_Amt = 0,
     SumBal_Qty_Rec = 0;

    DataTable dtParty = new DataTable();
    DataTable dtBuyer = new DataTable();
    GGWebService CompDet = new GGWebService();
    #endregion

    #region Pageload
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (!Page.IsPostBack)
        //{
        //    BindBuyerDropDown();
        //    if (HMaterialInventory.Value == "Inventory")
        //    {
        //        HMaterialInventory.Value = "";
        //        BindGrid(HStFabAccSumary.Value, "4", "", "", "", "");
        //    }
        //}
    }
    #endregion

    #region BindGrid
    public void BindGrid(string KeyNumber, string stage, string MaterialType, string MatID, string ColorId, string PrintID)
    {
        BindBuyerDropDown();
        BindPartyDropdown();
        if (stage == "6")
        {
            gvStyleFabric_Acc.MasterTableView.CommandItemDisplay = GridCommandItemDisplay.Top;
        }
        try
        {
            gvStyleFabric_Acc.AllowFilteringByColumn = false;
            ViewState["KeyNumber"] = KeyNumber;
            ViewState["stage"] = stage;
            ViewState["MaterialType"] = MaterialType;
            ViewState["MatID"] = MatID;
            ViewState["ColorId"] = ColorId;
            ViewState["PrintID"] = PrintID;
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            //  SqlCommand cmd = new SqlCommand("sp_SelectFabAccStatus", con);
            SqlCommand cmd = new SqlCommand("sp_SelectFabAccStatusSummary", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataSet ds = new DataSet();
            cmd.Parameters.AddWithValue("@KeyNumber", KeyNumber);
            //=============================================================      
            cmd.Parameters.AddWithValue("@materialtype", MaterialType);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {

                gvStyleFabric_Acc.DataSource = ds.Tables[0].Select("Qty_In_Stock>0");
                gvStyleFabric_Acc.DataBind();
            }



        }
        catch
        {
        }
    }
    #endregion

    #region Grid Event
    protected void gvStyleFabric_Acc_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        try
        {

            if (e.Item is GridDataItem)
            {
                #region Get Sum
                Label lblRecAmount = ((Label)e.Item.FindControl("lblRecAmount"));
                Label lblConAmount = ((Label)e.Item.FindControl("lblConAmount"));
                Label lblInStockAmount = ((Label)e.Item.FindControl("lblInStockAmount"));
                Label lblInStockQty = ((Label)e.Item.FindControl("lblInStockQty"));
                Label lblReqQTY = ((Label)e.Item.FindControl("lblReqQTY"));
                Label lblReqRaiesed = ((Label)e.Item.FindControl("lblReqRaiesed"));
                Label lblMoq = ((Label)e.Item.FindControl("lblMoq"));
                Label lblReorderQty = ((Label)e.Item.FindControl("Label2"));
                LinkButton lblPOQTY = ((LinkButton)e.Item.FindControl("lblPOQTY"));
                LinkButton lblRecQty = ((LinkButton)e.Item.FindControl("lblRecQty"));
                Label lblHandlingCharges = ((Label)e.Item.FindControl("lblHandlingCharges"));
                Label lblRecAgReqQty = ((Label)e.Item.FindControl("lblRecAgReqQty"));
                Label lblGrnQty = ((Label)e.Item.FindControl("lblGrnQty"));
                LinkButton lblConsumedQty = ((LinkButton)e.Item.FindControl("lblIssueQty"));
                Label lblTransferQty = ((Label)e.Item.FindControl("lblTransferQty"));
                Label lblTransferAmt = ((Label)e.Item.FindControl("lblTransferAmt"));
                Label lblBal_Qty_Rec = ((Label)e.Item.FindControl("lblBal_Qty_Rec"));

                Label lblNet = ((Label)e.Item.FindControl("lblNet"));
                try
                {
                    lblNet.Text = (Convert.ToInt32(lblRecQty.Text) - Convert.ToInt32(lblHandlingCharges.Text)).ToString();
                }
                catch
                {
                    lblNet.Text = "0";
                }

                if (lblRecAmount.Text != null && lblRecAmount.Text != "")
                {
                    SumReceived = SumReceived + Convert.ToDecimal(lblRecAmount.Text);
                }

                if (lblConAmount.Text != null && lblConAmount.Text != "")
                {
                    sumConsumed = sumConsumed + Convert.ToDecimal(lblConAmount.Text);
                }

                if (lblInStockAmount.Text != null && lblInStockAmount.Text != "")
                {
                    sumInStock = sumInStock + Convert.ToDecimal(lblInStockAmount.Text);
                }
                if (lblInStockQty.Text != null && lblInStockQty.Text != "")
                {
                    sumLeftQty = sumLeftQty + Convert.ToDecimal(lblInStockQty.Text);
                }
                if (lblReqQTY.Text != null && lblReqQTY.Text != "")
                {
                    SumRequired_Qty = SumRequired_Qty + Convert.ToDecimal(lblReqQTY.Text);
                }
                if (lblReqRaiesed.Text != null && lblReqRaiesed.Text != "")
                {
                    sumRequisition = sumRequisition + Convert.ToDecimal(lblReqRaiesed.Text);
                }
                if (lblMoq.Text != null && lblMoq.Text != "")
                {
                    sumMOQ = sumMOQ + Convert.ToDecimal(lblMoq.Text);
                }
                if (lblReorderQty.Text != null && lblReorderQty.Text != "")
                {
                    SumReOrder_Qty = SumReOrder_Qty + Convert.ToDecimal(lblReorderQty.Text);
                }
                if (lblPOQTY.Text != null && lblPOQTY.Text != "")
                {
                    SumPO_Qty = SumPO_Qty + Convert.ToDecimal(lblPOQTY.Text);
                }
                if (lblRecQty.Text != null && lblRecQty.Text != "")
                {
                    SumRec_Qty = SumRec_Qty + Convert.ToDecimal(lblRecQty.Text);
                }
                if (lblHandlingCharges.Text != null && lblHandlingCharges.Text != "")
                {
                    SumFOC_Qty = SumFOC_Qty + Convert.ToDecimal(lblHandlingCharges.Text);
                }
                if (lblRecAgReqQty.Text != null && lblRecAgReqQty.Text != "")
                {
                    SumExtra_Qty = SumExtra_Qty + Convert.ToDecimal(lblRecAgReqQty.Text);
                }
                if (lblGrnQty.Text != null && lblHandlingCharges.Text != "")
                {
                    SumGRN_Qty = SumGRN_Qty + Convert.ToDecimal(lblGrnQty.Text);
                }
                if (lblConsumedQty.Text != null && lblConsumedQty.Text != "")
                {
                    SumCon_Qty = SumCon_Qty + Convert.ToDecimal(lblConsumedQty.Text);
                }
                if (lblTransferQty.Text != null && lblTransferQty.Text != "")
                {
                    SumTransfer_Qty = SumTransfer_Qty + Convert.ToDecimal(lblTransferQty.Text);
                }
                if (lblTransferAmt.Text != null && lblTransferAmt.Text != "")
                {
                    SumTransfer_Amt = SumTransfer_Amt + Convert.ToDecimal(lblTransferAmt.Text);
                }
                if (lblBal_Qty_Rec.Text != null && lblBal_Qty_Rec.Text != "")
                {
                    SumBal_Qty_Rec = SumBal_Qty_Rec + Convert.ToDecimal(lblBal_Qty_Rec.Text);
                }
                #endregion

                #region Set Selected Row Color
                HiddenField HMatID = (HiddenField)e.Item.FindControl("hdOlID");
                if (Session["UID"] != null)
                {
                    if (Session["UID"].ToString() == HMatID.Value)
                    {
                        e.Item.BackColor = System.Drawing.Color.SkyBlue;
                    }
                }
                #endregion

                #region Bind Dropdown
                DropDownList ddBuyer = (DropDownList)e.Item.FindControl("ddBuyer");
                if (dtBuyer.Rows.Count > 0)
                {
                    ddBuyer.DataSource = dtBuyer;
                    ddBuyer.DataValueField = "id";
                    ddBuyer.DataTextField = "Buyer";
                    ddBuyer.DataBind();
                }
                DropDownList ddParty = (DropDownList)e.Item.FindControl("ddPartyName");
                if (dtParty.Rows.Count > 0)
                {
                    ddParty.DataSource = dtParty;
                    ddParty.DataValueField = "id";
                    ddParty.DataTextField = "Party";
                    ddParty.DataBind();
                }
                #endregion

                Control FOC = e.Item.FindControl("lnkbtn_FOC");
                if (!Object.Equals(FOC, null))
                {
                    if (!Object.Equals(this.RadTooTip_FOC, null))
                    {
                        HiddenField Index = (HiddenField)e.Item.FindControl("hd_Index");
                        this.RadTooTip_FOC.TargetControls.Add(FOC.ClientID, Index.Value, true);

                    }
                }

            }
        }
        catch
        {
        }
        try
        {
            if (e.Item is GridFooterItem)
            {
                #region Set Footer Sum
                GridFooterItem item = (GridFooterItem)e.Item;

                // e.Item.BackColor = System.Drawing.Color.LightGray;

                //GetSum();
                ((Label)e.Item.FindControl("lblRecTotalAmount")).Text = SumReceived.ToString();
                ((Label)e.Item.FindControl("lblConTotalAmount")).Text = sumConsumed.ToString();
                ((Label)e.Item.FindControl("lblInStockTotalAmount")).Text = sumInStock.ToString();
                ((Label)e.Item.FindControl("LblLeftOverQty")).Text = sumLeftQty.ToString();
                ((Label)e.Item.FindControl("lblTotalReqQTY")).Text = SumRequired_Qty.ToString();
                ((Label)e.Item.FindControl("lblTotalReq_Raiesed")).Text = sumRequisition.ToString();
                ((Label)e.Item.FindControl("lblTotal_Moq")).Text = sumMOQ.ToString();
                ((Label)e.Item.FindControl("lblTotalReorder_Qty")).Text = SumReOrder_Qty.ToString();
                ((Label)e.Item.FindControl("lblTotal_POQTY")).Text = SumPO_Qty.ToString();
                ((Label)e.Item.FindControl("lblTotal_RecQty")).Text = SumRec_Qty.ToString();
                ((Label)e.Item.FindControl("lblTotal_HandlingCharges")).Text = SumFOC_Qty.ToString();
                ((Label)e.Item.FindControl("lblTotal_RecAgReqQty")).Text = SumExtra_Qty.ToString();
                ((Label)e.Item.FindControl("lblTotalGrnQty")).Text = SumGRN_Qty.ToString();
                ((Label)e.Item.FindControl("lblTotal_Con_Qty")).Text = SumCon_Qty.ToString();
                ((Label)e.Item.FindControl("lblTotal_TransferQty")).Text = SumTransfer_Qty.ToString();
                ((Label)e.Item.FindControl("lblTotal_TransferAmt")).Text = SumTransfer_Amt.ToString();
                ((Label)e.Item.FindControl("lblTotal_Bal_Qty_Rec")).Text = SumBal_Qty_Rec.ToString();

                ((Label)e.Item.FindControl("lblTotalNet")).Text = (Convert.ToInt32(SumRec_Qty - SumFOC_Qty)).ToString();
                ((Label)e.Item.FindControl("lblTotal_RecAgReqQtyPer")).Text = Convert.ToInt32(((SumExtra_Qty * 100) / SumGRN_Qty)).ToString();

                SumReceived = 0;
                sumConsumed = 0;
                sumInStock = 0;
                sumLeftQty = 0;
                SumRequired_Qty = 0;
                sumRequisition = 0;
                sumMOQ = 0;
                SumReOrder_Qty = 0;
                SumPO_Qty = 0;
                SumRec_Qty = 0;
                SumFOC_Qty = 0;
                SumExtra_Qty = 0;
                SumGRN_Qty = 0;
                SumCon_Qty = 0;
                SumTransfer_Qty = 0;
                SumTransfer_Amt = 0;
                SumBal_Qty_Rec = 0;
                #endregion
            }
        }
        catch
        {
        }
    }

    protected void gvStyleFabric_Acc_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {
        if (ViewState["KeyNumber"] != null)
        {
            BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());
        }
    }

    protected void ddBuyer_SelectedIndexChanged(object sender, EventArgs e)
    {

        DropDownList ddBuyer = (DropDownList)sender;
        GridDataItem gvItem = (GridDataItem)ddBuyer.NamingContainer;
        BindStyleDropDown(ddBuyer, ((DropDownList)gvItem.FindControl("ddStyle")));
    }

    protected void ddStyle_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList ddStyle = (DropDownList)sender;
        GridDataItem gvItem = (GridDataItem)ddStyle.NamingContainer;
        BindKeyNumberDropDown(ddStyle, ((DropDownList)gvItem.FindControl("ddKeyNumber")));
    }
    #endregion

    #region Method: Get Sum, Export
    public void GetSum()
    {
        try
        {
            for (int i = 0; i < gvStyleFabric_Acc.Items.Count; i++)
            {
                Label lblRecAmount = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblRecAmount"));
                Label lblConAmount = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblConAmount"));
                Label lblInStockAmount = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblInStockAmount"));
                Label lblInStockQty = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblInStockQty"));
                Label lblReqQTY = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblReqQTY"));
                Label lblReqRaiesed = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblReqRaiesed"));
                Label lblMoq = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblMoq"));
                Label lblReorderQty = ((Label)gvStyleFabric_Acc.Items[i].FindControl("Label2"));
                LinkButton lblPOQTY = ((LinkButton)gvStyleFabric_Acc.Items[i].FindControl("lblPOQTY"));
                LinkButton lblRecQty = ((LinkButton)gvStyleFabric_Acc.Items[i].FindControl("lblRecQty"));
                Label lblHandlingCharges = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblHandlingCharges"));
                Label lblRecAgReqQty = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblRecAgReqQty"));
                Label lblGrnQty = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblGrnQty"));
                LinkButton lblConsumedQty = ((LinkButton)gvStyleFabric_Acc.Items[i].FindControl("lblIssueQty"));
                Label lblTransferQty = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblTransferQty"));
                Label lblTransferAmt = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblTransferAmt"));
                Label lblBal_Qty_Rec = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblBal_Qty_Rec"));

                if (lblRecAmount.Text != null && lblRecAmount.Text != "")
                {
                    SumReceived = SumReceived + Convert.ToDecimal(lblRecAmount.Text);
                }

                if (lblConAmount.Text != null && lblConAmount.Text != "")
                {
                    sumConsumed = sumConsumed + Convert.ToDecimal(lblConAmount.Text);
                }

                if (lblInStockAmount.Text != null && lblInStockAmount.Text != "")
                {
                    sumInStock = sumInStock + Convert.ToDecimal(lblInStockAmount.Text);
                }
                if (lblInStockQty.Text != null && lblInStockQty.Text != "")
                {
                    sumLeftQty = sumLeftQty + Convert.ToDecimal(lblInStockQty.Text);
                }
                if (lblReqQTY.Text != null && lblReqQTY.Text != "")
                {
                    SumRequired_Qty = SumRequired_Qty + Convert.ToDecimal(lblReqQTY.Text);
                }
                if (lblReqRaiesed.Text != null && lblReqRaiesed.Text != "")
                {
                    sumRequisition = sumRequisition + Convert.ToDecimal(lblReqRaiesed.Text);
                }
                if (lblMoq.Text != null && lblMoq.Text != "")
                {
                    sumMOQ = sumMOQ + Convert.ToDecimal(lblMoq.Text);
                }
                if (lblReorderQty.Text != null && lblReorderQty.Text != "")
                {
                    SumReOrder_Qty = SumReOrder_Qty + Convert.ToDecimal(lblReorderQty.Text);
                }
                if (lblPOQTY.Text != null && lblPOQTY.Text != "")
                {
                    SumPO_Qty = SumPO_Qty + Convert.ToDecimal(lblPOQTY.Text);
                }
                if (lblRecQty.Text != null && lblRecQty.Text != "")
                {
                    SumRec_Qty = SumRec_Qty + Convert.ToDecimal(lblRecQty.Text);
                }
                if (lblHandlingCharges.Text != null && lblHandlingCharges.Text != "")
                {
                    SumFOC_Qty = SumFOC_Qty + Convert.ToDecimal(lblHandlingCharges.Text);
                }
                if (lblRecAgReqQty.Text != null && lblRecAgReqQty.Text != "")
                {
                    SumExtra_Qty = SumExtra_Qty + Convert.ToDecimal(lblRecAgReqQty.Text);
                }
                if (lblGrnQty.Text != null && lblHandlingCharges.Text != "")
                {
                    SumGRN_Qty = SumGRN_Qty + Convert.ToDecimal(lblGrnQty.Text);
                }
                if (lblConsumedQty.Text != null && lblConsumedQty.Text != "")
                {
                    SumCon_Qty = SumCon_Qty + Convert.ToDecimal(lblConsumedQty.Text);
                }
                if (lblTransferQty.Text != null && lblTransferQty.Text != "")
                {
                    SumTransfer_Qty = SumTransfer_Qty + Convert.ToDecimal(lblTransferQty.Text);
                }
                if (lblTransferAmt.Text != null && lblTransferAmt.Text != "")
                {
                    SumTransfer_Amt = SumTransfer_Amt + Convert.ToDecimal(lblTransferAmt.Text);
                }
                if (lblBal_Qty_Rec.Text != null && lblBal_Qty_Rec.Text != "")
                {
                    SumBal_Qty_Rec = SumBal_Qty_Rec + Convert.ToDecimal(lblBal_Qty_Rec.Text);
                }
            }
        }
        catch
        {

        }
    }

    public void Export()
    {
        try
        {
            Response.Clear();
            Response.AddHeader("content-disposition", "attachment;filename=Left_Over_Invetory.xls");
            Response.Charset = "";
            Response.ContentType = "application/vnd.xls";
            System.IO.StringWriter stringWrite = new System.IO.StringWriter();
            System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);

            for (int i = 0; i < gvStyleFabric_Acc.Items.Count; i++)
            {
                Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdOlID"));
                Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdMaterialID"));
                Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdMType"));
                Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdColorID"));
                Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdPrintID"));
                Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdSize"));
                Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdProcess"));

                Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdImport"));
                Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdComapnyID"));
                Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdAccType"));
                Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdQuaityID"));
                Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdstyle"));
                Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hd_Index"));
                Page.Form.Controls.Add((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hd_BuyerID"));
                Page.Form.Controls.Add((Label)gvStyleFabric_Acc.Items[i].FindControl("lblPOQTY"));
                Page.Form.Controls.Add((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtDeadLock"));
                Page.Form.Controls.Add((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtReuseable"));
                //Page.Form.Controls.Add((TextBox)gvStyleFabric_Acc.Items[i].FindControl("ddReuseableStyle"));
                Page.Form.Controls.Add((AjaxControlToolkit.FilteredTextBoxExtender)gvStyleFabric_Acc.Items[i].FindControl("ft_txtDeadLock"));
                Page.Form.Controls.Add((AjaxControlToolkit.FilteredTextBoxExtender)gvStyleFabric_Acc.Items[i].FindControl("ft_txtReuseable"));
            }

            gvStyleFabric_Acc.RenderControl(htmlWrite);
            Response.Write(stringWrite.ToString());
            Response.End();
        }
        catch
        {
        }
    }
    #endregion

    #region Methods : Bind Dropdowns
    public void BindBuyerDropDown()
    {
        try
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("sp_PopulateBuyer", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            cmd.Parameters.AddWithValue("@Permises", Session["CookieConnection"].ToString());
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dtBuyer);
            con.Close();
        }
        catch
        {
        }
    }

    public void BindPartyDropdown()
    {
        string str = "(Select '0' as 'id','- Select -' as Party Union select id,Alias as Party from PTY_MT) order by Party asc";
        dtParty = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
    }

    public void BindStyleDropDown(DropDownList ddBuyer, DropDownList ddStyle)
    {
        try
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("sp_PopulateStyle", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataTable dtStyle = new DataTable();
            cmd.Parameters.AddWithValue("@BuyerID", ddBuyer.SelectedValue);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dtStyle);
            con.Close();
            if (dtStyle.Rows.Count > 0)
            {
                ddStyle.DataSource = dtStyle;
                ddStyle.DataValueField = "id";
                ddStyle.DataTextField = "Style";
                ddStyle.DataBind();
            }
        }
        catch
        {
        }
    }

    public void BindKeyNumberDropDown(DropDownList ddStyle, DropDownList ddKeyNumber)
    {
        try
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("sp_PopulateKeyNumber", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataTable dt = new DataTable();
            cmd.Parameters.AddWithValue("@StyleID", ddStyle.SelectedValue);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            con.Close();
            if (dt.Rows.Count > 0)
            {
                ddKeyNumber.DataSource = dt;
                ddKeyNumber.DataValueField = "id";
                ddKeyNumber.DataTextField = "Key_Number";
                ddKeyNumber.DataBind();
            }
        }
        catch
        {
        }
    }
    #endregion

    #region Method : Insert
    public void Insert()
    {
        try
        {
            int ret = 0;
            for (int i = 0; i < gvStyleFabric_Acc.Items.Count; i++)
            {
                try
                {
                    if (((CheckBox)gvStyleFabric_Acc.Items[i].FindControl("chk_Row")).Checked == true)
                    {
                        if ((((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtDeadLock")).Text != "") ||
                            (((((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtReuseable")).Text != "")) &&
                            (((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddBuyer")).SelectedValue != "0") &&
                            (((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddBuyer")).SelectedValue != "0") &&
                            (((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddKeyNumber")).SelectedValue != "0")) ||
                            (((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtIssueQty")).Text != "" &&
                            ((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddPartyName")).SelectedValue != "0"))
                        {
                            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                            SqlCommand cmd = new SqlCommand("sp_InsertChlanDetail", con);
                            cmd.CommandType = CommandType.StoredProcedure;
                            con.Open();

                            cmd.Parameters.AddWithValue("@MaterialType", ((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdMType")).Value);
                            cmd.Parameters.AddWithValue("@MaterialID", ((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdMaterialID")).Value);

                            cmd.Parameters.AddWithValue("@AccType", ((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdAccType")).Value);
                            cmd.Parameters.AddWithValue("@Size", ((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdSize")).Value);

                            cmd.Parameters.AddWithValue("@PrintID", ((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdPrintID")).Value);
                            cmd.Parameters.AddWithValue("@Quality", ((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdQuaityID")).Value);

                            cmd.Parameters.AddWithValue("@ColorID", ((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdColorID")).Value);
                            cmd.Parameters.AddWithValue("@Total_Qty", ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblInStockQty")).Text);

                            if (((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtReuseable")).Text != "")
                            {
                                cmd.Parameters.AddWithValue("@Qty_Issued", ((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtReuseable")).Text);
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@Qty_Issued", 0);
                            }
                            cmd.Parameters.AddWithValue("@UOM", ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblConUOM")).Text);
                            cmd.Parameters.AddWithValue("@Rate", ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblRate")).Text);
                            cmd.Parameters.AddWithValue("@Process", ((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdProcess")).Value);
                            cmd.Parameters.AddWithValue("@Import", ((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hdImport")).Value);
                            cmd.Parameters.AddWithValue("@remark", "");


                            if (((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtDeadLock")).Text != "")
                            {
                                cmd.Parameters.AddWithValue("@DeadStock", ((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtDeadLock")).Text);
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@DeadStock", 0);
                            }

                            cmd.Parameters.AddWithValue("@TargetBuyer", ((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddBuyer")).SelectedValue);
                            cmd.Parameters.AddWithValue("@TargetStyle", ((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddStyle")).SelectedValue);
                            cmd.Parameters.AddWithValue("@TargetKeyNumber", ((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddKeyNumber")).SelectedItem.Text);

                            // cmd.Parameters.AddWithValue("@challanno", "P14");
                            cmd.Parameters.AddWithValue("@compcode", Session["CookieConnection"].ToString());
                            cmd.Parameters.AddWithValue("@challanDt", DateTime.Now.ToShortDateString());

                            cmd.Parameters.AddWithValue("@general", "G");
                            cmd.Parameters.AddWithValue("@vendor", 0);
                            cmd.Parameters.AddWithValue("@Order_type", "Ge");
                            cmd.Parameters.AddWithValue("@Status", ((RadComboBox)this.Parent.Parent.Parent.Parent.Parent.FindControl("RCB_ShippedStatus")).SelectedItem.Text);
                            cmd.Parameters.AddWithValue("@PO_NO", "");
                            cmd.Parameters.AddWithValue("@sname", 0);
                            cmd.Parameters.AddWithValue("@company", 1);
                            cmd.Parameters.AddWithValue("@factory", 8);
                            cmd.Parameters.AddWithValue("@USERNM", Session["LoginName"].ToString());
                            cmd.Parameters.AddWithValue("@username", Session["LoginName"].ToString());
                            cmd.Parameters.AddWithValue("@compname", Request.UserHostAddress);
                            cmd.Parameters.AddWithValue("@Merchant", 0);
                            cmd.Parameters.AddWithValue("@STYLE", ((RadComboBox)this.Parent.Parent.Parent.Parent.Parent.FindControl("RCB_Style")).SelectedValue);
                            cmd.Parameters.AddWithValue("@Buyer", ((HiddenField)gvStyleFabric_Acc.Items[i].FindControl("hd_BuyerID")).Value);
                            cmd.Parameters.AddWithValue("@Key_number", ((RadComboBox)this.Parent.Parent.Parent.Parent.Parent.FindControl("RCB_KeyNumber")).SelectedValue);
                            if (((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtIssueQty")).Text != "")
                            {
                                cmd.Parameters.AddWithValue("@IssueQty", ((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtIssueQty")).Text);
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@PartyName", 0);
                            }
                            cmd.Parameters.AddWithValue("@PartyName", ((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddPartyName")).SelectedValue);

                            ret = ret + cmd.ExecuteNonQuery();
                            con.Close();
                        }
                    }
                }
                catch
                {
                }

            }

            if (ret != 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully');", true);
                //Refress Data of cuurent keyNumber
                SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
                SqlCommand cmd = new SqlCommand("Get_OL_OrderSpecification", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                cmd.Parameters.AddWithValue("@Key_number", ((RadComboBox)this.Parent.Parent.Parent.Parent.Parent.FindControl("RCB_KeyNumber")).SelectedValue);
                cmd.ExecuteNonQuery();
                con.Close();
                //Bind Grid
                BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Erro Occured, Please Try Again.');", true);

            }
        }
        catch
        {
            //Bind Grid
            BindGrid(ViewState["KeyNumber"].ToString(), ViewState["stage"].ToString(), ViewState["MaterialType"].ToString(), ViewState["MatID"].ToString(), ViewState["ColorId"].ToString(), ViewState["PrintID"].ToString());

        }

    }
    #endregion

    #region Submit Button Event
    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        _Validation();
        if (validation != "")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Please Fill Data.');", true);

        }
        else if (strSumValidation != "")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Sum 0f issued qty should be less then the left over qty.');", true);

        }
        else
        {
            Insert();

        }

    }
    #endregion

    #region Validations
    protected void _Validation()
    {
        validation = "";
        strSumValidation = "";

        #region Required conditions
        for (int i = 0; i < gvStyleFabric_Acc.Items.Count; i++)
        {
            try
            {
                if (((CheckBox)gvStyleFabric_Acc.Items[i].FindControl("chk_Row")).Checked == true)
                {
                    TextBox txtDeadLock = ((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtDeadLock"));
                    TextBox txtReuseable = ((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtReuseable"));
                    TextBox txtIssueQty = ((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtIssueQty"));
                    DropDownList ddBuyer = ((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddBuyer"));
                    DropDownList ddStyle = ((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddStyle"));
                    DropDownList ddKeyNumber = ((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddKeyNumber"));
                    DropDownList ddPartyName = ((DropDownList)gvStyleFabric_Acc.Items[i].FindControl("ddPartyName"));
                    ImageButton imgbtn_OpenPopup = ((ImageButton)gvStyleFabric_Acc.Items[i].FindControl("imgbtn_OpenPopup"));

                    if (txtReuseable.Text != "" || ddBuyer.SelectedValue != "0" || ddStyle.SelectedValue != "0" || ddKeyNumber.SelectedValue != "0")
                    {
                        if (txtReuseable.Text == "" || txtReuseable.Text == "0")
                        {
                            //txtReuseable.Style.Add("Border-Color", "Red");
                            validation = "Exists";
                            imgbtn_OpenPopup.ImageUrl = "~/images/AddImangeRed.jpg";
                        }
                        else if (ddBuyer.SelectedValue == "0")
                        {
                            imgbtn_OpenPopup.ImageUrl = "~/images/AddImangeRed.jpg";
                            validation = "Exists";
                        }
                        else if (ddStyle.SelectedValue == "0")
                        {
                            imgbtn_OpenPopup.ImageUrl = "~/images/AddImangeRed.jpg";
                            validation = "Exists";
                        }
                        else if (ddKeyNumber.SelectedValue == "0")
                        {
                            imgbtn_OpenPopup.ImageUrl = "~/images/AddImangeRed.jpg";
                            validation = "Exists";
                        }
                    }
                    else
                    {
                        imgbtn_OpenPopup.ImageUrl = "~/images/AddImange.jpg";
                    }
                    if (validation == "")
                    {
                        if (txtIssueQty.Text != "" || ddPartyName.SelectedValue != "0")
                        {
                            if (txtIssueQty.Text == "" || txtIssueQty.Text == "0")
                            {
                                //txtReuseable.Style.Add("Border-Color", "Red");
                                validation = "Exists";
                                imgbtn_OpenPopup.ImageUrl = "~/images/AddImangeRed.jpg";
                            }
                            else if (ddPartyName.SelectedValue == "0")
                            {
                                imgbtn_OpenPopup.ImageUrl = "~/images/AddImangeRed.jpg";
                                validation = "Exists";
                            }
                        }
                        else
                        {
                            imgbtn_OpenPopup.ImageUrl = "~/images/AddImange.jpg";
                        }
                    }
                }
            }
            catch
            {
            }

        }
        #endregion

        #region Sum Condition
        if (validation == "")
        {
            for (int i = 0; i < gvStyleFabric_Acc.Items.Count; i++)
            {
                try
                {
                    if (((CheckBox)gvStyleFabric_Acc.Items[i].FindControl("chk_Row")).Checked == true)
                    {
                        TextBox txtDeadLock = ((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtDeadLock"));
                        TextBox txtReuseable = ((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtReuseable"));
                        TextBox txtIssueQty = ((TextBox)gvStyleFabric_Acc.Items[i].FindControl("txtIssueQty"));
                        Label lblInStockQty = ((Label)gvStyleFabric_Acc.Items[i].FindControl("lblInStockQty"));
                        ImageButton imgbtn_OpenPopup = ((ImageButton)gvStyleFabric_Acc.Items[i].FindControl("imgbtn_OpenPopup"));

                        int deadstock = 0;
                        int Reuseable = 0;
                        int Issue = 0;
                        if (txtDeadLock.Text == "")
                            deadstock = 0;
                        else
                            deadstock = Convert.ToInt32(txtDeadLock.Text);

                        if (txtReuseable.Text == "")
                            Reuseable = 0;
                        else
                            Reuseable = Convert.ToInt32(txtReuseable.Text);

                        if (txtIssueQty.Text == "")
                            Issue = 0;
                        else
                            Issue = Convert.ToInt32(txtIssueQty.Text);

                        if (deadstock + Reuseable + Issue > Convert.ToInt32(lblInStockQty.Text))
                        {
                            txtDeadLock.Style.Add("Border-Color", "Red");
                            txtReuseable.Style.Add("Border-Color", "Red");
                            txtIssueQty.Style.Add("Border-Color", "Red");
                            imgbtn_OpenPopup.ImageUrl = "~/images/AddImangeRed.jpg";
                            strSumValidation = "Exists";
                        }
                        else
                        {
                            txtDeadLock.Style.Add("Border-Color", "#CCC");
                            txtReuseable.Style.Add("Border-Color", "#CCC");
                            txtIssueQty.Style.Add("Border-Color", "#CCC");
                            imgbtn_OpenPopup.ImageUrl = "~/images/AddImange.jpg";
                        }
                    }
                }
                catch
                {
                }
            }
        }
        #endregion

    }
    #endregion

    protected void lnkbtnInStockQty_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton lnkbtnInStockQty = (LinkButton)sender;
            GridDataItem gvItem = (GridDataItem)lnkbtnInStockQty.NamingContainer;
            HiddenField hdstyle = (HiddenField)gvItem.FindControl("hdstyle");
            HiddenField hdMaterialType = (HiddenField)gvItem.FindControl("hdMType");

            HiddenField hdMaterialID = (HiddenField)gvItem.FindControl("hdMaterialID");
            HiddenField hdPrintID = (HiddenField)gvItem.FindControl("hdPrintID");
            HiddenField hdColorID = (HiddenField)gvItem.FindControl("hdColorID");
            HiddenField hdQuaityID = (HiddenField)gvItem.FindControl("hdQuaityID");
            HiddenField hdSize = (HiddenField)gvItem.FindControl("hdSize");
            HiddenField hdAccType = (HiddenField)gvItem.FindControl("hdAccType");
            HiddenField hdProcess = (HiddenField)gvItem.FindControl("hdProcess");
            string url = "ProcessFabricLaser.aspx?Style=" + hdstyle.Value + "&Key_Number=" + ViewState["KeyNumber"].ToString() + "&Fab_ID=" + hdMaterialID.Value + "&PrintID=" + hdPrintID.Value + "&ColorID=" + hdColorID.Value + "&QualityID=" + hdQuaityID.Value + "&MType=" + hdMaterialType.Value + "&Size=" + hdSize.Value + "&AccType = " + hdAccType.Value + "&Filter=&Process=" + hdProcess.Value + "";
            string s = "window.open('" + url + "', 'popup_windowFabLaser', 'width=730,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);



        }
        catch
        { }
    }

    protected void lnkbtn_FOC_Click(object sender, EventArgs e)
    {
        LinkButton lnkbtn_FOC = (LinkButton)sender;
        GridDataItem gvItem = (GridDataItem)lnkbtn_FOC.NamingContainer;
        HiddenField hdstyle = (HiddenField)gvItem.FindControl("hdstyle");
        HiddenField hdMaterialType = (HiddenField)gvItem.FindControl("hdMType");

        HiddenField hdMaterialID = (HiddenField)gvItem.FindControl("hdMaterialID");
        HiddenField hdPrintID = (HiddenField)gvItem.FindControl("hdPrintID");
        HiddenField hdColorID = (HiddenField)gvItem.FindControl("hdColorID");
        HiddenField hdQuaityID = (HiddenField)gvItem.FindControl("hdQuaityID");
    }

    protected void RadTooTip_FOC_AjaxUpdate(object sender, ToolTipUpdateEventArgs e)
    {

        UpdateToolTip(e.Value, e.UpdatePanel);
    }

    private void UpdateToolTip(string Index, UpdatePanel panel)
    {
        string MaterialID = "";
        string MType = "";
        string ColorID = "";
        string PrintID = "";
        string Process = "";
        string QuaityID = "";
        string Key_Number = "";
        string AccType = "";
        string Style = "";

        string CompCode = "";
        try
        {

            MType = (gvStyleFabric_Acc.Items[Index].FindControl("hdMType") as HiddenField).Value;



            Style = (gvStyleFabric_Acc.Items[Index].FindControl("hdstyle") as HiddenField).Value;
            Key_Number = ViewState["KeyNumber"].ToString();
            CompCode = (Session["CookieConnection"]).ToString();
            MaterialID = (gvStyleFabric_Acc.Items[Index].FindControl("hdMaterialID") as HiddenField).Value;
            PrintID = (gvStyleFabric_Acc.Items[Index].FindControl("hdPrintID") as HiddenField).Value;
            QuaityID = (gvStyleFabric_Acc.Items[Index].FindControl("hdQuaityID") as HiddenField).Value;
            AccType = (gvStyleFabric_Acc.Items[Index].FindControl("hdAccType") as HiddenField).Value;
            ColorID = (gvStyleFabric_Acc.Items[Index].FindControl("hdColorID") as HiddenField).Value;
            Process = (gvStyleFabric_Acc.Items[Index].FindControl("hdProcess") as HiddenField).Value;

            Session["FOC_URL"] = "FOC_Large_UC.aspx?MaterialType=" + MType + "&CompCode=" + CompCode + "&Style=" + Style + "&Key_Number=" + Key_Number + "&MaterialID=" + MaterialID + "&Print=" + PrintID + "&Quality=" + QuaityID + "&AccType=" + AccType + "&ColorID=" + ColorID + "&Process=" + Process + "";

            Control ctrl = Page.LoadControl("Controls/FOC_Small_UC.ascx");
            ctrl.ID = "UC_FOCSmall";
            panel.ContentTemplateContainer.Controls.Add(ctrl);
            //  (ctrl.FindControl("hdMaterialID") as HiddenField).Value = KeyNo;

            string str = "select sum(isnull(Debit_Qty,0)) Debit_Qty,SUM(Isnull(FOC,0)) FOC,Sum(Isnull(CutAndWaste,0)) CutAndWaste from OL_OrderSpecification ";
            str = str + "where Key_Number='" + Key_Number + "' ";
            str = str + "AND MaterialID=" + MaterialID + " ";
            str = str + "AND ColorID=" + ColorID + " ";
            str = str + "AND PrintID=" + PrintID + " ";
            str = str + "AND QualityID=" + QuaityID + " ";
            str = str + "AND Process='" + Process + "' ";
            str = str + "AND materialType='" + MType + "' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                LinkButton lnkbtn_DebitQty = ((LinkButton)ctrl.FindControl("lnkbtn_DebitQty"));
                LinkButton lnkbtn_FOCQty = ((LinkButton)ctrl.FindControl("lnkbtn_FOCQty"));
                LinkButton lnkbtn_Cut_Waste = ((LinkButton)ctrl.FindControl("lnkbtn_Cut_Waste"));

                lnkbtn_DebitQty.Text = dt.Rows[0]["Debit_Qty"].ToString();
                lnkbtn_FOCQty.Text = dt.Rows[0]["FOC"].ToString();
                lnkbtn_Cut_Waste.Text = dt.Rows[0]["CutAndWaste"].ToString();

                UpdatePanelControlTrigger trigger = new PostBackTrigger();
                trigger.ControlID = lnkbtn_DebitQty.UniqueID;
                panel.ID = "Update_Panel";
                panel.Triggers.Add(trigger);
                UpdatePanelControlTrigger trigger2 = new PostBackTrigger();
                trigger2.ControlID = lnkbtn_FOCQty.UniqueID;
                panel.Triggers.Add(trigger2);
                UpdatePanelControlTrigger trigger3 = new PostBackTrigger();
                trigger3.ControlID = lnkbtn_Cut_Waste.UniqueID;
                panel.Triggers.Add(trigger3);


            }
        }
        catch
        {
        }
    }

    protected void gvStyleFabric_Acc_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem itemS = (GridDataItem)e.Item;

            TextBox txtDeadLock = (TextBox)itemS.FindControl("txtDeadLock");
            txtDeadLock.Attributes.Add("onchange", "SelectCheckboxes('" + itemS.ItemIndex + "')");

            TextBox txtIssueQty = (TextBox)itemS.FindControl("txtIssueQty");
            txtIssueQty.Attributes.Add("onchange", "SelectCheckboxes('" + itemS.ItemIndex + "')");


            TextBox txtReuseable = (TextBox)itemS.FindControl("txtReuseable");
            txtReuseable.Attributes.Add("onchange", "SelectCheckboxes('" + itemS.ItemIndex + "')");

            DropDownList ddPartyName = (DropDownList)itemS.FindControl("ddPartyName");
            ddPartyName.Attributes.Add("onchange", "SelectCheckboxes('" + itemS.ItemIndex + "')");

            DropDownList ddBuyer = (DropDownList)itemS.FindControl("ddBuyer");
            ddBuyer.Attributes.Add("onchange", "SelectCheckboxes('" + itemS.ItemIndex + "')");

            DropDownList ddStyle = (DropDownList)itemS.FindControl("ddStyle");
            ddStyle.Attributes.Add("onchange", "SelectCheckboxes('" + itemS.ItemIndex + "')");

            DropDownList ddKeyNumber = (DropDownList)itemS.FindControl("ddKeyNumber");
            ddKeyNumber.Attributes.Add("onchange", "SelectCheckboxes('" + itemS.ItemIndex + "')");

        }
    }

    protected void gvStyleFabric_Acc_ItemCommand(object source, GridCommandEventArgs e)
    {
        HiddenField hdMaterialID = (HiddenField)e.Item.FindControl("hdMaterialID");
        HiddenField hdColorID = (HiddenField)e.Item.FindControl("hdColorID");
        HiddenField hdPrintID = (HiddenField)e.Item.FindControl("hdPrintID");
        HiddenField hdQuaityID = (HiddenField)e.Item.FindControl("hdQuaityID");
        HiddenField hdMType = (HiddenField)e.Item.FindControl("hdMType");
        HiddenField hdSize = (HiddenField)e.Item.FindControl("hdSize");
        HiddenField hdAccType = (HiddenField)e.Item.FindControl("hdAccType");
        HiddenField hdstyle = (HiddenField)e.Item.FindControl("hdstyle");
        HiddenField hdMaterialType = (HiddenField)e.Item.FindControl("hdMType");
        HiddenField hdProcess = (HiddenField)e.Item.FindControl("hdProcess");
        string Key = ViewState["KeyNumber"].ToString();

        if (e.CommandName == "POQty")
        {
            string url = "POStatusPopUp.aspx?KeyNumber=" + Key + "&MatId=" + hdMaterialID.Value + "&Colorid=" + hdColorID.Value + "&Print=" + hdPrintID.Value + "&Quality=" + hdQuaityID.Value + "&Type=" + hdMType.Value + "&Size=" + hdSize.Value + "&AccType = " + hdAccType.Value + "";
            string s = "window.open('" + url + "', 'popup_windowFabLaser', 'width=1390,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }

        if (e.CommandName == "lblRecQty")
        {
            string url = "ProcessFabricLaser.aspx?Style=" + hdstyle.Value + "&Key_Number=" + ViewState["KeyNumber"].ToString() + "&Fab_ID=" + hdMaterialID.Value + "&PrintID=" + hdPrintID.Value + "&ColorID=" + hdColorID.Value + "&QualityID=" + hdQuaityID.Value + "&MType=" + hdMaterialType.Value + "&Size=" + hdSize.Value + "&AccType = " + hdAccType.Value + "&Filter=GRN&Process=" + hdProcess.Value + "";
            string s = "window.open('" + url + "', 'popup_windowFabLaser', 'width=730,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }

        if (e.CommandName == "lblIssueQty")
        {
            string url = "ProcessFabricLaser.aspx?Style=" + hdstyle.Value + "&Key_Number=" + ViewState["KeyNumber"].ToString() + "&Fab_ID=" + hdMaterialID.Value + "&PrintID=" + hdPrintID.Value + "&ColorID=" + hdColorID.Value + "&QualityID=" + hdQuaityID.Value + "&MType=" + hdMaterialType.Value + "&Size=" + hdSize.Value + "&AccType = " + hdAccType.Value + "&Filter=Issue&Process=" + hdProcess.Value + "";
            string s = "window.open('" + url + "', 'popup_windowFabLaser', 'width=730,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1'            );";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }
        if (e.CommandName == "ReqRaised")
        {
            string url = "Popup/FabricAcc_Req_StatusReport.aspx?Key_Number=" + Key + "&MatId=" + hdMaterialID.Value + " &Colorid=" + hdColorID.Value + "&Print=" + hdPrintID.Value + "&Size=" + hdSize.Value + "&AccType=" + hdAccType.Value + "&Type=" + hdMType.Value + "&Quality=" + hdQuaityID.Value + "";
            string s = "window.open('" + url + "', 'RecievedPopup', 'width=1380,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }




    }

    protected void UpdatePanel_Unload(object sender, EventArgs e)
    {
        MethodInfo methodInfo = typeof(ScriptManager).GetMethods(BindingFlags.NonPublic | BindingFlags.Instance)
            .Where(i => i.Name.Equals("System.Web.UI.IScriptManagerInternal.RegisterUpdatePanel")).First();
        methodInfo.Invoke(ScriptManager.GetCurrent(Page),
            new object[] { sender as UpdatePanel });
    }

    protected void lnkbtnInStockTransferQty_Click(object sender, EventArgs e)
    {

    }
}
