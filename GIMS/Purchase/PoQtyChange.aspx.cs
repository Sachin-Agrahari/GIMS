using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EntityClass;
using DataAccess;
using Telerik.Web;
using System.Data;


public partial class Purchase_PoQtyChange : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if ((Session["AccOrFab"] != null) && (Session["pono"] != null))
            {
                DataTable dt = PURCHASE.GetPOAdminStatus(Convert.ToInt32(Session["UID"].ToString()));
                ViewState["PO_AdminQtyRate"] = dt.Rows[0]["PO_AdminQtyRate"].ToString();
                ViewState["po_amend"] = dt.Rows[0]["po_amend"].ToString();
                if (Session["AccOrFab"].ToString() == "Acc")
                {
                    GV_Accessory.Visible = true;
                    GV_Fabric.Visible = false;
                    BindAccessoryGrid();
                }
                else
                    if (Session["AccOrFab"].ToString() == "Fab")
                    {
                        GV_Accessory.Visible = false;
                        GV_Fabric.Visible = true;
                        BindFabricGrid();
                    }
                fillApprovalBy();
            }
        }
    }

    protected override void OnPreRender(EventArgs e)
    {
        base.OnPreRender(e);
        ClientScriptManager objScript = Page.ClientScript;
        if (GV_Accessory.Visible == true)
        {

            foreach (Telerik.Web.UI.GridDataItem rw in GV_Accessory.MasterTableView.Items)
            {
                CheckBox _chSelect = rw.FindControl("CHK_Select") as CheckBox;
                Telerik.Web.UI.RadTextBox _tbNewExtra = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbNewExtra");
                Telerik.Web.UI.RadTextBox _tbMOQ = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbMOQ");
                Telerik.Web.UI.RadTextBox _tbReason = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbReason");
                Telerik.Web.UI.RadTextBox _tbRate = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRate");
                objScript.RegisterArrayDeclaration("arrChkAcc", String.Concat("'", _chSelect.ClientID, "'"));
                objScript.RegisterArrayDeclaration("arrtbNewExtraAcc", String.Concat("'", _tbNewExtra.ClientID, "'"));
                objScript.RegisterArrayDeclaration("arrtbMOQAcc", String.Concat("'", _tbMOQ.ClientID, "'"));
                objScript.RegisterArrayDeclaration("arrtbReasonAcc", String.Concat("'", _tbReason.ClientID, "'"));
                objScript.RegisterArrayDeclaration("arrtbRateAcc", String.Concat("'", _tbRate.ClientID, "'"));

            }

        }
        else
        {
            foreach (Telerik.Web.UI.GridDataItem rw in GV_Fabric.MasterTableView.Items)
            {
                CheckBox _chSelect = rw.FindControl("CHK_Select") as CheckBox;
                Telerik.Web.UI.RadTextBox _tbNewExtra = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbNewExtra");
                Telerik.Web.UI.RadTextBox _tbMOQ = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbMOQ");
                Telerik.Web.UI.RadTextBox _tbReason = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbReason");
                Telerik.Web.UI.RadTextBox _tbRate = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRate");
                objScript.RegisterArrayDeclaration("arrChkFab", String.Concat("'", _chSelect.ClientID, "'"));
                objScript.RegisterArrayDeclaration("arrtbNewExtraFab", String.Concat("'", _tbNewExtra.ClientID, "'"));
                objScript.RegisterArrayDeclaration("arrtbMOQFab", String.Concat("'", _tbMOQ.ClientID, "'"));
                objScript.RegisterArrayDeclaration("arrtbReasonFab", String.Concat("'", _tbReason.ClientID, "'"));
                objScript.RegisterArrayDeclaration("arrtbRateFab", String.Concat("'", _tbRate.ClientID, "'"));

            }

        }
    }

    private void fillApprovalBy()
    {
        try
        {
            List<PurchaseEntity> le = new List<PurchaseEntity>();
            le = PURCHASE.FillUsers1();
            CB_Approval.DataSource = le;
            CB_Approval.DataBind();
            if (ViewState["po_amend"].ToString() != "")
            {
                CB_Approval.SelectedIndex = CB_Approval.Items.IndexOf(CB_Approval.Items.FindItemByText(ViewState["po_amend"].ToString()));

            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    private void BindAccessoryGrid()
    {
        try
        {
            List<PurchaseEntity> le = new List<PurchaseEntity>();
            le = PURCHASE.BindPoQty_Ammendment(Session["CookieConnection"].ToString(), Session["pono"].ToString());
            GV_Accessory.DataSource = le;
            GV_Accessory.DataBind();


        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    private void BindFabricGrid()
    {
        try
        {
            List<PurchaseEntity> le = new List<PurchaseEntity>();
            le = PURCHASE.BindPoQty_Ammendment_Fab(Session["CookieConnection"].ToString(), Session["pono"].ToString());
            GV_Fabric.DataSource = le;
            GV_Fabric.DataBind();


        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }

    protected void GV_Accessory_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {

        //if (Session["CookieConnection"] != null)
        //{
        //    if (CB_Type.SelectedItem.Text == "Accessory")
        //    {
        //        string CheckItems = "";
        //        try
        //        {
        //            foreach (Telerik.Web.UI.RadComboBoxItem item in CB_PO.Items)
        //            {
        //                CheckBox chk = (CheckBox)item.FindControl("chk1");
        //                if (chk.Checked)
        //                {
        //                    CheckItems += "'" + item.Text + "',";

        //                }

        //            }
        //            if (CheckItems.Contains(','))
        //            {
        //                CheckItems = CheckItems.Substring(1, CheckItems.Length - 3);
        //            }
        //            DataTable dt = PURCHASE.BindFillAccessoryAmendmentGrid(Session["CookieConnection"].ToString(), CheckItems);
        //            GV_Accessory.AllowCustomPaging = false;
        //            GV_Accessory.DataSource = dt;
        //            GV_Accessory.Visible = true;
        //            GV_Fabric.Visible = false;


        //        }

        //        catch (Exception ex)
        //        {
        //            Response.Write(ex.ToString());
        //        }
        //    }
        //}

        //else
        //    Response.Redirect("../Default.aspx");

    }
    protected void GV_Fabric_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        //if (CB_Type.SelectedItem.Text == "Fabric")
        //{
        //    string CheckItems = "";
        //    try
        //    {
        //        foreach (Telerik.Web.UI.RadComboBoxItem item in CB_PO.Items)
        //        {
        //            CheckBox chk = (CheckBox)item.FindControl("chk1");
        //            if (chk.Checked)
        //            {
        //                CheckItems += "'" + item.Text + "',";
        //            }
        //        }
        //        if (CheckItems.Contains(','))
        //        {
        //            CheckItems = CheckItems.Substring(1, CheckItems.Length - 3);
        //        }
        //        DataTable dt = PURCHASE.BindFillFabricAmendmentGrid(Session["CookieConnection"].ToString(), CheckItems);
        //        GV_Fabric.AllowCustomPaging = false;
        //        GV_Fabric.DataSource = dt;
        //        GV_Accessory.Visible = false;
        //        GV_Fabric.Visible = true;
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.Write(ex.ToString());
        //    }
        //}
        //else
        //    Response.Redirect("../Default.aspx");
    }
    protected void BTN_SaveAcc_Click(object sender, EventArgs e)
    {
        try
        {
            int countUpdates = 0;
            foreach (Telerik.Web.UI.GridDataItem rw in GV_Accessory.MasterTableView.Items)
            {
                CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
                if (_chkSelect.Checked)
                {
                    Telerik.Web.UI.RadTextBox _tbNewExtra = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbNewExtra");
                    Telerik.Web.UI.RadTextBox _tbMOQ = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbMOQ");
                    Telerik.Web.UI.RadTextBox _tbReason = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbReason");
                    Label _lblOrderQty = (Label)rw.FindControl("LBL_OrderedQty");
                    Label _lblNewExtra = (Label)rw.FindControl("LBL_NewExtra");
                    HiddenField _HID_AccNewExtra = (HiddenField)rw.FindControl("HID_Acc_NewExtra");
                    Telerik.Web.UI.RadTextBox _tbRate = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRate");
                    countUpdates++;

                    if ((Session["UserProfile"].ToString() == "ADMIN") || (Convert.ToBoolean(ViewState["PO_AdminQtyRate"].ToString()) == true))
                    {
                        int a = PURCHASE.UpdateTblPo_Acc_For_QtyAmendment(rw.Cells[3].Text, Convert.ToDouble(CheckifBlank(_tbNewExtra.Text)).ToString(), _HID_AccNewExtra.Value, _tbMOQ.Text, _tbRate.Text);
                        PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[4].Text, "po Acc Qty+Rate Ammend By Admin/PO Admin");

                        if (a > 0)
                        {
                            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Amended Successfully.');", true);
                        }
                    }
                    else
                    {
                        int a = PURCHASE.POAmmendmentSendForApproval(Convert.ToDouble(CheckifBlank(_tbNewExtra.Text)), Convert.ToDouble(CheckifBlank(_HID_AccNewExtra.Value)), "Accessory", rw.Cells[4].Text, rw.Cells[3].Text, CheckifBlank(_lblOrderQty.Text), CheckifBlank(rw.Cells[12].Text), CheckifBlank(_tbNewExtra.Text), CheckifBlank(rw.Cells[13].Text), CheckifBlank(_HID_AccNewExtra.Value), CB_Approval.SelectedItem.Text, CB_Approval.SelectedItem.Value, Session["CookieConnection"].ToString(), _tbReason.Text, Session["LoginName"].ToString(), CheckifBlank(_tbMOQ.Text), Convert.ToDouble(CheckifBlank(_tbRate.Text)), "Qty");
                        PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[4].Text, "po Acc Qty+Rate Ammend Send For Approval");
                        if (a > 0)
                        {
                            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Amendment sent for approval.');", true);
                        }
                    }

                }
            }
            if (countUpdates > 0)
            {
                //BindAccessoryGrid();
                //ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('PO Amendment Done Successfully')", true);
                ScriptManager.RegisterStartupScript(Page, typeof(Page), "mykey", "CloseAndRebind();", true);
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }

    }


    protected void BTN_AmmendRate_Click(object sender, EventArgs e)
    {
        int countUpdates = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_Accessory.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            if (_chkSelect.Checked)
            {

                Telerik.Web.UI.RadTextBox _tbReason = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbReason");
                Telerik.Web.UI.RadTextBox _tbRate = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRate");
                countUpdates++;
                if ((Session["UserProfile"].ToString() == "ADMIN") || (Convert.ToBoolean(ViewState["PO_AdminQtyRate"].ToString()) == true))
                {
                    int a=PURCHASE.UpdateTblPo_Acc_For_RateAmendment(rw.Cells[3].Text, Convert.ToDouble(CheckifBlank(_tbRate.Text)).ToString());
                    PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[4].Text, "po Acc Rate Ammend by Admin/PO Admin");
                    if (a > 0)
                    {
                        this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Amended Successfully.');", true);
                    }
                }
                else
                {
                    int a = PURCHASE.POAmmendmentSendForApproval(0.0, 0.0, "Accessory", rw.Cells[4].Text, rw.Cells[3].Text, null, CheckifBlank(rw.Cells[12].Text), null, CheckifBlank(rw.Cells[13].Text), null, CB_Approval.SelectedItem.Text, CB_Approval.SelectedItem.Value, Session["CookieConnection"].ToString(), _tbReason.Text, Session["LoginName"].ToString(), null, Convert.ToDouble(CheckifBlank(_tbRate.Text)), "Rate");
                    PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[4].Text, "po Acc Rate Ammend send For Approval");
                    if (a > 0)
                    {
                        this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Amendment sent for approval.');", true);
                    }
                }
            }
        }
        if (countUpdates > 0)
        {
            //BindAccessoryGrid();
            //ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('PO Amendment Done Successfully')", true);
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "mykey", "CloseAndRebind();", true);
        }
    }

    protected void BTN_AmmendRate_Fab_Click(object sender, EventArgs e)
    {
        int countUpdates = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_Fabric.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            if (_chkSelect.Checked)
            {
                Telerik.Web.UI.RadTextBox _tbReason = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbReason");
                Telerik.Web.UI.RadTextBox _tbRate = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRate");
                countUpdates++;
                if ((Session["UserProfile"].ToString() == "ADMIN") || (Convert.ToBoolean(ViewState["PO_AdminQtyRate"].ToString()) == true))
                {
                    int a=PURCHASE.UpdateTblPo_RateAmendment_fabric(rw.Cells[3].Text, _tbRate.Text);
                    PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[4].Text, "po Fab Rate Ammend by Admin/PO Admin");

                    if (a > 0)
                    {
                        this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Amended Successfully.');", true);
                    }
                }
                else
                {
                   PURCHASE.POAmmendmentSendForApprovalFABRIC(0.0, 0.0, "Fabric", rw.Cells[4].Text, rw.Cells[3].Text, null, CheckifBlank(rw.Cells[11].Text), null, CheckifBlank(rw.Cells[12].Text), null, CB_Approval.SelectedItem.Text, CB_Approval.SelectedItem.Value, Session["CookieConnection"].ToString(), _tbReason.Text, Session["LoginName"].ToString(), null, Convert.ToDouble(CheckifBlank(_tbRate.Text)), "Rate");
                    PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[4].Text, "po Fab Rate Ammend send for approval");
                   
                        this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Amendment sent for approval.');", true);
                    
                }
            }
        }
        if (countUpdates > 0)
        {
            //BindFabricGrid();
            //ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('PO Amendment Sent To Merchant For Approval')", true);
            //return;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "mykey", "CloseAndRebindFab();", true);
        }
    }


    protected void BTN_SaveFab_Click(object sender, EventArgs e)
    {
        int countUpdates = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_Fabric.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            if (_chkSelect.Checked)
            {
                Telerik.Web.UI.RadTextBox _tbNewExtra = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbNewExtra");
                Telerik.Web.UI.RadTextBox _tbMOQ = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbMOQ");
                Telerik.Web.UI.RadTextBox _tbReason = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbReason");
                Label _lblOrderQty = (Label)rw.FindControl("LBL_OrderedQty");
                Label _lblNewExtra = (Label)rw.FindControl("LBL_NewExtra");
                HiddenField _HID_FabNewExtra = (HiddenField)rw.FindControl("HID_Acc_NewExtra");
                Telerik.Web.UI.RadTextBox _tbRate = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRate");
                countUpdates++;
                if ((Session["UserProfile"].ToString() == "ADMIN") || (Convert.ToBoolean(ViewState["PO_AdminQtyRate"].ToString()) == true))
                {
                    int a=PURCHASE.UpdateTblPo_QtyAmendment_fabric(rw.Cells[3].Text, Convert.ToDouble(CheckifBlank(_tbNewExtra.Text)).ToString(), CheckifBlank(_HID_FabNewExtra.Value), CheckifBlank(_tbMOQ.Text), Convert.ToDouble(CheckifBlank(_tbRate.Text)).ToString());
                    PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[4].Text, "po Fab Qty+Rate Ammend Approve");
                    if (a > 0)
                    {
                        this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Amended Successfully.');", true);
                    }
                }
                else
                {
                   PURCHASE.POAmmendmentSendForApprovalFABRIC(Convert.ToDouble(CheckifBlank(_tbNewExtra.Text)), Convert.ToDouble(CheckifBlank(_HID_FabNewExtra.Value)), "Fabric", rw.Cells[4].Text, rw.Cells[3].Text, CheckifBlank(_lblOrderQty.Text), CheckifBlank(rw.Cells[11].Text), CheckifBlank(_tbNewExtra.Text), CheckifBlank(rw.Cells[12].Text), CheckifBlank(_HID_FabNewExtra.Value), CB_Approval.SelectedItem.Text, CB_Approval.SelectedItem.Value, Session["CookieConnection"].ToString(), _tbReason.Text, Session["LoginName"].ToString(), CheckifBlank(_tbMOQ.Text), Convert.ToDouble(CheckifBlank(_tbRate.Text)), "Qty");
                    PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[4].Text, "po Fab Qty+Rate Ammend send for Approval");
               this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Amendment sent for approval.');", true);
                    
                }
            }
        }
        if (countUpdates > 0)
        {
            //BindFabricGrid();
            //ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('PO Amendment Sent To Merchant For Approval')", true);
            //return;
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "mykey", "CloseAndRebindFab();", true);
        }


    }
    private string CheckifBlank(string chknumeric)
    {
        if (chknumeric.Replace("&nbsp;", "").Trim() == "")
        {
            return "0";
        }
        else
            return chknumeric;
    }



}



