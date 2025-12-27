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

public partial class Purchase_po_qty_amend_approval : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
         
        if (!IsPostBack)
        {
            if ((Session["CookieConnection"] != null) && (Session["LoginName"] != null))
            {
                getPermissions();
                if (DDL_Type.SelectedValue == "Accessory")
                {
                    BindAccessoryGrid();
                    GV_Accessory.Visible = true;
                    GV_Fabric.Visible = false;
                }
                else
                {
                    BindFabricGrid();
                    GV_Accessory.Visible = false;
                    GV_Fabric.Visible = true ;
                }
            }
            else
                Response.Redirect("../Default.aspx");           
        }
    }

    private void getPermissions()
    {
        DataTable dt = CommonFunction.GetAuthority(Session["LoginName"].ToString(), Page.Request.AppRelativeCurrentExecutionFilePath.Remove(0, 2).ToString());
        if (dt.Rows.Count > 0)
        {
            if ((Convert.ToBoolean(dt.Rows[0].ItemArray[0].ToString()) == false) || (dt.Rows[0].ItemArray[0].ToString() == ""))
            {
                Response.Redirect("../errorpage.aspx");
            }
            else
            {
                if (dt.Rows[0].ItemArray[1].ToString() == "Accessory")
                {
                    DDL_Type.Items.Clear();
                    ListItem li = new ListItem();
                    li.Text = "Accessory";
                    li.Value = "Accessory";
                    DDL_Type.Items.Add(li);
                }
                else if (dt.Rows[0].ItemArray[1].ToString() == "Fabric")
                {
                    DDL_Type.Items.Clear();
                    ListItem li = new ListItem();
                    li.Text = "Fabric";
                    li.Value = "Fabric";
                    DDL_Type.Items.Add(li);
                }

                else if (dt.Rows[0].ItemArray[1].ToString() == "Both")
                {
                    DDL_Type.Items.Clear();
                    ListItem li = new ListItem();
                    li.Text = "Accessory";
                    li.Value = "Accessory";
                    DDL_Type.Items.Add(li);
                    li = new ListItem();
                    li.Text = "Fabric";
                    li.Value = "Fabric";
                    DDL_Type.Items.Add(li);
                    DDL_Type.SelectedValue = "Accessory";
                }



            }
        }
        else
        {
            Response.Redirect("../errorpage.aspx");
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
                if (_chSelect != null)
                {
                    //Telerik.Web.UI.RadTextBox _tbNewExtra = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbNewExtra");
                    //Telerik.Web.UI.RadTextBox _tbMOQ = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbMOQ");
                    //Telerik.Web.UI.RadTextBox _tbReason = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbReason");
                    //Telerik.Web.UI.RadTextBox _tbRate = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRate");
                    objScript.RegisterArrayDeclaration("arrChk", String.Concat("'", _chSelect.ClientID, "'"));
                    //objScript.RegisterArrayDeclaration("arrtbNewExtraAcc", String.Concat("'", _tbNewExtra.ClientID, "'"));
                    //objScript.RegisterArrayDeclaration("arrtbMOQAcc", String.Concat("'", _tbMOQ.ClientID, "'"));
                    //objScript.RegisterArrayDeclaration("arrtbReasonAcc", String.Concat("'", _tbReason.ClientID, "'"));
                    //objScript.RegisterArrayDeclaration("arrtbRateAcc", String.Concat("'", _tbRate.ClientID, "'"));
                }


                Telerik.Web.UI.GridHeaderItem headerItem = (Telerik.Web.UI.GridHeaderItem)GV_Accessory.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.Header)[0];
                CheckBox _chkbxHead = (CheckBox)headerItem.FindControl("CHK_HeadSelect");
                if (_chkbxHead != null)
                {
                    objScript.RegisterArrayDeclaration("arrChkHead", String.Concat("'", _chkbxHead.ClientID, "'"));
                }
            }

        }
        else
        {
            foreach (Telerik.Web.UI.GridDataItem rw in GV_Fabric.MasterTableView.Items)
            {
                CheckBox _chSelect = rw.FindControl("CHK_Select") as CheckBox;
                if (_chSelect != null)
                {
                    //Telerik.Web.UI.RadTextBox _tbNewExtra = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbNewExtra");
                    //Telerik.Web.UI.RadTextBox _tbMOQ = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbMOQ");
                    //Telerik.Web.UI.RadTextBox _tbReason = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbReason");
                    //Telerik.Web.UI.RadTextBox _tbRate = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRate");
                    objScript.RegisterArrayDeclaration("arrChkFab", String.Concat("'", _chSelect.ClientID, "'"));
                    //objScript.RegisterArrayDeclaration("arrtbNewExtraFab", String.Concat("'", _tbNewExtra.ClientID, "'"));
                    //objScript.RegisterArrayDeclaration("arrtbMOQFab", String.Concat("'", _tbMOQ.ClientID, "'"));
                    // objScript.RegisterArrayDeclaration("arrtbReasonFab", String.Concat("'", _tbReason.ClientID, "'"));
                    //objScript.RegisterArrayDeclaration("arrtbRateFab", String.Concat("'", _tbRate.ClientID, "'"));
                }
                Telerik.Web.UI.GridHeaderItem headerItem = (Telerik.Web.UI.GridHeaderItem)GV_Fabric.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.Header)[0];
                CheckBox _chkbxHead = (CheckBox)headerItem.FindControl("CHK_HeadSelect");
                if (_chkbxHead != null)
                {
                    objScript.RegisterArrayDeclaration("arrChkHead", String.Concat("'", _chkbxHead.ClientID, "'"));
                }

            }

        }
    }
   
    private void BindAccessoryGrid()
    {
        try
        {
            List<PurchaseEntity> le = new List<PurchaseEntity>();
            le = PURCHASE.BindPoQty_Ammendment_For_Approval(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
            GV_Accessory.AllowCustomPaging = false;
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
            le = PURCHASE.BindPoQty_Ammendment_For_Approval_Fab(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
            GV_Fabric.AllowCustomPaging = false;
            GV_Fabric.DataSource = le;
            GV_Fabric.DataBind();


        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    protected void BTN_ApproveAcc_Click(object sender, EventArgs e)
    {
        int countUpdates = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_Accessory.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            if (_chkSelect.Checked)
            {

                Label _tbReason = (Label)rw.FindControl("tbReason");
                Label _tbNewExtrapc = (Label)rw.FindControl("LBL_NewExtrapc");
                 Label _lblOrderQty = (Label)rw.FindControl("LBL_OrderedQty");
                Label _lblNewExtraQty = (Label)rw.FindControl("LBL_NewExtraQty");
                HiddenField _HID_AccNewExtra = (HiddenField)rw.FindControl("HID_Acc_NewExtra");
                Telerik.Web.UI.RadTextBox _tbRate = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRate");
                 Label _lblaid = (Label)rw.FindControl("LBL_aid");
                 Label _lbltid = (Label)rw.FindControl("LBL_tid");
                 Label _lblsid = (Label)rw.FindControl("LBL_sid");
                 Label _lblcid = (Label)rw.FindControl("LBL_cid");
                Label _lblMOQ = (Label)rw.FindControl("LBL_MOQ");
                Label _lblRate = (Label)rw.FindControl("LBL_Rate");
                Label _lbltoApprove = (Label)rw.FindControl("LBL_ToApprove");
                countUpdates++;

                DataTable dt = PURCHASE.GetPoIdForParticularRow(_lblaid.Text, _lbltid.Text, _lblsid.Text, _lblcid.Text, rw.Cells[4].Text);
                foreach (DataRow dr in dt.Rows)
                {
                    if ((_lbltoApprove.Text == "Qty") || (_lbltoApprove.Text == ""))
                    {
                        PURCHASE.UpdateTblPo_Acc_For_QtyAmendment(dr[0].ToString(), _tbNewExtrapc.Text, _lblNewExtraQty.Text, _lblMOQ.Text, _lblRate.Text);
                        PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[4].Text, "po Acc Qty+Rate Ammend Approve");
                    }
                    else
                    {

                        PURCHASE.UpdateTblPo_Acc_For_RateAmendment(dr[0].ToString(),_lblRate.Text);
                        PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[4].Text, "po Acc Rate Ammend Approve");
                    }
                        PURCHASE.ChangeStatusIn_pogrnextralog(dr[0].ToString(), DateTime.Now, _tbReason.Text);
                    

                }
                
               
            }
        }
        if (countUpdates > 0)
        {
            BindAccessoryGrid();
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('PO Amendment Done Successfully')", true);
            //ScriptManager.RegisterStartupScript(Page, typeof(Page), "mykey", "CloseAndRebind();", true);
        }
    }
    protected void BTN_DisApproveAcc_Click(object sender, EventArgs e)
    {
        int countUpdates = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_Accessory.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            if (_chkSelect.Checked)
            {

                Label _lblaid = (Label)rw.FindControl("LBL_aid");
                Label _lbltid = (Label)rw.FindControl("LBL_tid");
                Label _lblsid = (Label)rw.FindControl("LBL_sid");
                Label _lblcid = (Label)rw.FindControl("LBL_cid");
                Label _lblMOQ = (Label)rw.FindControl("LBL_MOQ");
                Label _lblRate = (Label)rw.FindControl("LBL_Rate");
                countUpdates++;

                DataTable dt = PURCHASE.GetPoIdForParticularRow(_lblaid.Text, _lbltid.Text, _lblsid.Text, _lblcid.Text, rw.Cells[4].Text);
                foreach (DataRow dr in dt.Rows)
                {
                    PURCHASE.Disapprove_Approval_Acc(dr[0].ToString());
                    PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[4].Text, "po Acc Qty/Rate Ammend Disapprove");

                }

               
            }
        }
        if (countUpdates > 0)
        {
            BindAccessoryGrid();
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('PO Amendment Disapproved Successfully')", true);
            //ScriptManager.RegisterStartupScript(Page, typeof(Page), "mykey", "CloseAndRebind();", true);
        }
    }
    protected void BTN_ApproveFab_Click(object sender, EventArgs e)
    {
        int countUpdates = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_Fabric.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            if (_chkSelect.Checked)
            {
                Label _tbReason = (Label)rw.FindControl("tbReason");
                Label _tbNewExtrapc = (Label)rw.FindControl("LBL_NewExtrapc");
                Label _lblOrderQty = (Label)rw.FindControl("LBL_OrderedQty");
                Label _lblNewExtraQty = (Label)rw.FindControl("LBL_NewExtraQty");
                Label _lblaid = (Label)rw.FindControl("LBL_aid");
                Label _lblpid = (Label)rw.FindControl("LBL_pid");
                Label _lblqid = (Label)rw.FindControl("LBL_qid");
                Label _lblcid = (Label)rw.FindControl("LBL_cid");
                Label _lblMOQ = (Label)rw.FindControl("LBL_MOQ");
                Label _lblRate = (Label)rw.FindControl("LBL_Rate");
                Label _lbltoApprove = (Label)rw.FindControl("LBL_ToApprove");
                countUpdates++;
                DataTable dt = PURCHASE.GetPoIDForParticularRowForFabric(_lblaid.Text, _lblpid.Text, _lblqid.Text, _lblcid.Text, rw.Cells[4].Text);
                foreach (DataRow dr in dt.Rows)
                {
                    if ((_lbltoApprove.Text == "Qty") || (_lbltoApprove.Text == ""))
                    {
                        PURCHASE.UpdateTblPo_QtyAmendment_fabric(dr[0].ToString(), _tbNewExtrapc.Text, _lblNewExtraQty.Text, _lblMOQ.Text, _lblRate.Text);
                        PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[4].Text, "po Fab Qty+Rate Ammend Approve");
                    }
                    else
                    {
                        PURCHASE.UpdateTblPo_RateAmendment_fabric(dr[0].ToString(), _lblRate.Text);
                        PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[4].Text, "po Fab Rate Ammend Approve");
                    }
                        PURCHASE.ChangeStatusIn_pogrnextralog(dr[0].ToString(), DateTime.Now, _tbReason.Text);
                    

                }
                
            }
        }
        if (countUpdates > 0)
        {
            BindFabricGrid();
          ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('PO Amendment Done Successfully')", true);
            return;
           // ScriptManager.RegisterStartupScript(Page, typeof(Page), "mykey", "CloseAndRebindFab();", true);
        }
    }
    protected void BTN_DisApproveFab_Click(object sender, EventArgs e)
    {
         int countUpdates = 0;
         foreach (Telerik.Web.UI.GridDataItem rw in GV_Fabric.MasterTableView.Items)
         {
             CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
             if (_chkSelect.Checked)
             {
                 Label _lblaid = (Label)rw.FindControl("LBL_aid");
                 Label _lblpid = (Label)rw.FindControl("LBL_pid");
                 Label _lblqid = (Label)rw.FindControl("LBL_qid");
                 Label _lblcid = (Label)rw.FindControl("LBL_cid");

                 countUpdates++;

                 DataTable dt = PURCHASE.GetPoIDForParticularRowForFabric(_lblaid.Text, _lblpid.Text, _lblqid.Text, _lblcid.Text, rw.Cells[4].Text);
                 foreach (DataRow dr in dt.Rows)
                 {
                     PURCHASE.Disapprove_Approval_Acc(dr[0].ToString());
                     PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[4].Text, "po Fab Qty/Rate Ammend Disapprove");

                 }

                
             }
             
         }
         if (countUpdates > 0)
         {
             BindFabricGrid();
             ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('PO Amendment Disapprove Successfully')", true);
             return;
             // ScriptManager.RegisterStartupScript(Page, typeof(Page), "mykey", "CloseAndRebindFab();", true);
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
    protected void DDL_Type_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DDL_Type.SelectedItem.Text == "Accessory")
        {
            GV_Accessory.Visible = true;
            GV_Fabric.Visible = false;
            BindAccessoryGrid();

        }
        else
        {
            GV_Accessory.Visible = false;
            GV_Fabric.Visible = true;
            BindFabricGrid();
        }
        
    }
    protected void GV_Accessory_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        List<PurchaseEntity> le = new List<PurchaseEntity>();
        le = PURCHASE.BindPoQty_Ammendment_For_Approval(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
        GV_Accessory.AllowCustomPaging = false;
        GV_Accessory.DataSource = le;
    }
    protected void GV_Fabric_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        List<PurchaseEntity> le = new List<PurchaseEntity>();
        le = PURCHASE.BindPoQty_Ammendment_For_Approval_Fab(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
        GV_Fabric.AllowCustomPaging = false;
        GV_Fabric.DataSource = le;
    }
}
