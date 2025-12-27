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
using Telerik.Web.UI;



public partial class Purchase_grp_revise : System.Web.UI.Page
{
    public List<PurchaseEntity> le = new List<PurchaseEntity>();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
           // DataTable dt = PURCHASE.GetPOAdminStatus(Convert.ToInt32(Session["UID"].ToString()));
          //  ViewState["PO_AdminReviseClose"] = dt.Rows[0]["PO_AdminReviseClose"].ToString();
           // ViewState["po_revise"] = dt.Rows[0]["po_revise"].ToString();


            if (Session["leGrpAcc"] != null)
            {
                le = (List<PurchaseEntity>)Session["leGrpAcc"];
            }
            if (Session["AccOrFab"].ToString() == "Acc")
            {
                bindgridAcc();
                GV_PODateRevise.Visible = true;
                GV_PODateReviseFab.Visible = false;
            }
            else
                if (Session["AccOrFab"].ToString() == "Fab")
                {
                    bindgridFab();
                    GV_PODateRevise.Visible = false;
                    GV_PODateReviseFab.Visible = true;
                }
           // fillApprovalBy();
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
            if (ViewState["po_revise"].ToString() != "")
            {
                CB_Approval.SelectedIndex = CB_Approval.Items.IndexOf(CB_Approval.Items.FindItemByText(ViewState["po_revise"].ToString()));

            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    private void bindgridAcc()
    {
        GV_PODateRevise.DataSource = le;
        GV_PODateRevise.DataBind();
    }
    private void bindgridFab()
    {
        GV_PODateReviseFab.DataSource = le;
        GV_PODateReviseFab.DataBind();
    }
    protected void BTN_Close_Click1(object sender, EventArgs e)
    {

        DropDownList DDLClosePO = (DropDownList)GV_PODateRevise.FindControl("DDLClosePO");
        if (Page.IsValid)
        {
            int countUpdates = 0;
            foreach (Telerik.Web.UI.GridDataItem rw in GV_PODateRevise.MasterTableView.Items)
            {
                CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
                if (_chkSelect.Checked)
                {
                    countUpdates++;
                    PURCHASE.ClosePOITEM(rw.Cells[4].Text, rw.Cells[3].Text, rw.Cells[7].Text, DDLClosePO.SelectedValue );
                    PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[8].Text,"po for Acc. close");
                }
            }
            if (countUpdates > 0)
            {
            //    bindgridAcc();
            //this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Closed Successfully.');", true);
                ClientScript.RegisterStartupScript(Page.GetType(), "mykey", "CloseAndRebind();", true);

            }
        }
    }
    protected void GV_PODateRevise_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        GV_PODateRevise.DataSource = le;
    }
    protected void BTN_Revise_Click1(object sender, EventArgs e)
    {
        int countUpdates = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_PODateRevise.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            if (_chkSelect.Checked)
            {
                countUpdates++;
          PURCHASE.InsertReviseDataApprovable(rw.Cells[8].Text, rw.Cells[3].Text, rw.Cells[5].Text, rw.Cells[6].Text, DP_ReviseDate.SelectedDate.Value, tbRemarks.Text,CB_Approval.SelectedItem.Text);
          PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[8].Text, "po Acc Date Revise");
            }
        }
        if (countUpdates > 0)
        {
         //   bindgridAcc();
         //this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Date Revised Successfully.');", true);
            ClientScript.RegisterStartupScript(Page.GetType(), "mykey", "CloseAndRebind();", true);

        }
    }

    protected void BTN_CloseFab_Click(object sender, EventArgs e)
    {
        int countUpdates = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_PODateReviseFab.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            DropDownList DDLClosePO = (DropDownList)rw.FindControl("DDLClosePO");
            if (_chkSelect.Checked)
            {
                countUpdates++;
                PURCHASE.ClosePOITEMFabric(rw.Cells[5].Text, rw.Cells[3].Text, rw.Cells[7].Text, DDLClosePO.SelectedValue);
                //PURCHASE.ClosePOITEMFabric(rw.Cells[7].Text, rw.Cells[6].Text, Convert.ToDateTime(splitDate(rw.Cells[10].Text.Replace("-", "/"))), rw.Cells[4].Text, rw.Cells[5].Text, DDLClosePO.SelectedValue );
                PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[7].Text, "po Fab Close");
            }
        }
        if (countUpdates > 0)
        {
            ClientScript.RegisterStartupScript(Page.GetType(), "mykey", "CloseAndRebindFab();", true);

        }
    }

    protected void BTN_ReviseFab_Click(object sender, EventArgs e)
    {
        int countUpdates = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_PODateReviseFab.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            if (_chkSelect.Checked)
            {
                countUpdates++;
             
                 PURCHASE.InsertReviseDataApprovableFabric(rw.Cells[7].Text, rw.Cells[6].Text, Convert.ToDateTime(splitDate(rw.Cells[10].Text.Replace("-", "/"))), rw.Cells[4].Text, rw.Cells[5].Text, DP_ReviseDate.SelectedDate.Value, DP_ReviseEndDate.SelectedDate.Value, tbRemarks.Text,"","");
               // PURCHASE.InsertReviseDataApprovableFabric(rw.Cells[5].Text, rw.Cells[4].Text, DateTime.Now, null, rw.Cells[7].Text, _DP_RevStartDate.SelectedDate.Value, _DPReviseDate.SelectedDate.Value, _tbRemarks.Text, TxtRate.Text, rw.Cells[10].Text);
                PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[7].Text, "po Fab Date Revise");
            }
        }
        if (countUpdates > 0)
        {
            ClientScript.RegisterStartupScript(Page.GetType(), "mykey", "CloseAndRebindFab();", true);

        }
    }

    private string splitDate(string datetext)
    {
        string[] arrdate = datetext.Split('/');
        string dtFinal = arrdate[1] + "/" + arrdate[0] + "/" + arrdate[2];
        return dtFinal;
    }


    protected void GV_PODateReviseFab_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        GV_PODateReviseFab.DataSource = le;
    }
    protected void GV_PODateReviseFab_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
           // Label lbl_EndDt = (Label)e.Item.FindControl("lbl_EndDt");
            //Label lbl_StartDt = (Label)e.Item.FindControl("lbl_StartDt");
            //RadDatePicker Rd_Startdate = (RadDatePicker)e.Item.FindControl("Rd_Startdate");
            //RadDatePicker Rd_Enddate = (RadDatePicker)e.Item.FindControl("Rd_Enddate");


            //if (lbl_StartDt.Text == "" || lbl_StartDt.Text == null)
            //{
            //    Rd_Startdate.Visible = true;
            //    lbl_StartDt.Visible = false;
            //}
            //else
            //{
            //    Rd_Startdate.Visible = false;
            //    lbl_StartDt.Visible = true ;
            //}

            //if (lbl_EndDt.Text == "" || lbl_EndDt.Text == null)
            //{
            //    Rd_Enddate.Visible = true;
            //    lbl_EndDt.Visible = false;
            //}
            //else
            //{
            //    Rd_Enddate.Visible = false;
            //    lbl_EndDt.Visible = true ;
            //}

        }
    }
}
