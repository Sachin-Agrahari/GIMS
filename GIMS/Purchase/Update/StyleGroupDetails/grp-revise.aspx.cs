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
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;



public partial class Purchase_Update_StyleGroupDetail_grp_revise : System.Web.UI.Page
{
    public List<PurchaseEntity> le = new List<PurchaseEntity>();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DataTable dt = new DataTable();
            if (Session["StyleGroupDetail"] != null)
            {
                dt = (DataTable)Session["StyleGroupDetail"];
            }
            if (Session["AccOrFab"].ToString() == "Acc")
            {
                GV_PODateRevise.DataSource = dt;
                GV_PODateRevise.DataBind();
                GV_PODateRevise.Visible = true;
                GV_PODateReviseFab.Visible = false;
            }
            else
                if (Session["AccOrFab"].ToString() == "Fab")
                {
                    GV_PODateReviseFab.DataSource = dt;
                    GV_PODateReviseFab.DataBind();
                    GV_PODateRevise.Visible = false;
                    GV_PODateReviseFab.Visible = true;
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
                    PURCHASE.ClosePOITEM(rw.Cells[4].Text, rw.Cells[3].Text, rw.Cells[7].Text, DDLClosePO.SelectedValue);
                    PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[8].Text, "po for Acc. close");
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

    protected override void OnPreRender(EventArgs e)
    {
        base.OnPreRender(e);
        ClientScriptManager objScript = Page.ClientScript;

        if (GV_PODateRevise.MasterTableView.Items.Count > 0)
        {
            int count = 0;
            foreach (Telerik.Web.UI.GridDataItem rw in GV_PODateRevise.MasterTableView.Items)
            {

                CheckBox _chSelect = rw.FindControl("CHK_Select") as CheckBox;
                if (_chSelect != null)
                {
                    ++count;
                    Telerik.Web.UI.RadDatePicker lbl_StartDtedit = rw.FindControl("lbl_StartDtedit") as Telerik.Web.UI.RadDatePicker;
                    Telerik.Web.UI.RadDatePicker lbl_EndDtedit = rw.FindControl("lbl_EndDtedit") as Telerik.Web.UI.RadDatePicker;
                    Telerik.Web.UI.RadDatePicker _DPReviseDate = rw.FindControl("DP_ReviseDate") as Telerik.Web.UI.RadDatePicker;
                    Telerik.Web.UI.RadDatePicker _DPReviseStartDate = rw.FindControl("DP_RevStartDate") as Telerik.Web.UI.RadDatePicker;

                    Telerik.Web.UI.RadTextBox _tbRemarks = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRemarks");
                    HiddenField _HdnExpON = rw.FindControl("HD_Expon") as HiddenField;
                    HiddenField _HD_EndOn = rw.FindControl("HD_EndOn") as HiddenField;

                    objScript.RegisterArrayDeclaration("arrChk", String.Concat("'", _chSelect.ClientID, "'"));
                    objScript.RegisterArrayDeclaration("arrRevisedDt", String.Concat("'", _DPReviseDate.ClientID, "'"));
                    objScript.RegisterArrayDeclaration("arrRemark", String.Concat("'", _tbRemarks.ClientID, "'"));
                    objScript.RegisterArrayDeclaration("arrExpectedOn", String.Concat("'", _DPReviseStartDate.ClientID, "'"));
                    objScript.RegisterArrayDeclaration("arrOstart", String.Concat("'", _HdnExpON.ClientID, "'"));
                    objScript.RegisterArrayDeclaration("arrOend", String.Concat("'", _HD_EndOn.ClientID, "'"));


                }
                hdn12345.Value = count.ToString();
                Telerik.Web.UI.GridHeaderItem headerItem = (Telerik.Web.UI.GridHeaderItem)GV_PODateRevise.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.Header)[0];
                CheckBox _chkbxHead = (CheckBox)headerItem.FindControl("CHK_HeadSelect");
                if (_chkbxHead != null)
                {
                    objScript.RegisterArrayDeclaration("arrChkHead", String.Concat("'", _chkbxHead.ClientID, "'"));
                }
            }
        }
    }

    protected void BTN_Revise_Click(object sender, EventArgs e)
    {
        int countUpdates = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_PODateRevise.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            if (_chkSelect.Checked)
            {
                countUpdates++;
                Telerik.Web.UI.RadDatePicker _DPReviseDate = rw.FindControl("DP_ReviseDate") as Telerik.Web.UI.RadDatePicker;
                Telerik.Web.UI.RadDatePicker _DP_RevStartDate = rw.FindControl("DP_RevStartDate") as Telerik.Web.UI.RadDatePicker;
                Telerik.Web.UI.RadTextBox _tbRemarks = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRemarks");

                Telerik.Web.UI.RadDatePicker lbl_EndDtedit = rw.FindControl("lbl_EndDtedit") as Telerik.Web.UI.RadDatePicker;
                Telerik.Web.UI.RadDatePicker lbl_StartDtedit = rw.FindControl("lbl_StartDtedit") as Telerik.Web.UI.RadDatePicker;

                DropDownList DDLClosePO = (DropDownList)rw.FindControl("DDLClosePO");
                Label lbl_EndDt = (Label)rw.FindControl("lbl_EndDt");
                Label lbl_StartDt = (Label)rw.FindControl("lbl_StartDt");

                Label lbl_StyleNo = (Label)rw.FindControl("lbl_StyleNo");

                Label lbl_po_no = (Label)rw.FindControl("lbl_po_no");
                Label lbl_Item1 = (Label)rw.FindControl("lbl_Item1");
                Label lbl_buyer = (Label)rw.FindControl("lbl_buyer");

                TextBox txtRate = (TextBox)rw.FindControl("txtRate");
                DateTime SDate = new DateTime();
                DateTime EDate = new DateTime();
                RadTextBox tbRemarks2 = (RadTextBox)rw.FindControl("tbRemarks2");
                string IsSDate = "Yes";
                string IsEDate = "Yes";
                try
                {
                    SDate = _DP_RevStartDate.SelectedDate.Value;
                }
                catch
                {
                    SDate = DateTime.Now;
                    IsSDate = "No";
                }

                try
                {
                    EDate = _DPReviseDate.SelectedDate.Value;
                }
                catch
                {
                    EDate = DateTime.Now;
                    IsEDate = "No";
                }

                #region sP_UpdatePORevisionDate
                string str = "";
                int Check = 1;

                if (lbl_EndDt.Visible == true)
                    str = "sP_UpdatePORevisionDate '" + lbl_po_no.Text + "','" + lbl_buyer.Text + "','" + lbl_Item1.Text + "','" + SDate.ToString("dd/MMM/yyyy") + "','" + EDate.ToString("dd/MMM/yyyy") + "','" + lbl_StartDt.Text + "','" + lbl_EndDt.Text + "','" + _tbRemarks.Text + "'," + txtRate.Text + ",'" + Check + "','" + lbl_StyleNo.Text + "','" + IsSDate + "','" + IsEDate + "','" + tbRemarks2.Text + "'";
                else
                    str = "sP_UpdatePORevisionDate '" + lbl_po_no.Text + "','" + lbl_buyer.Text + "','" + lbl_Item1.Text + "','" + SDate.ToString("dd/MMM/yyyy") + "','" + SDate.ToString("dd/MMM/yyyy") + "','" + lbl_StartDtedit.SelectedDate.Value.ToString("dd/MMM/yyyy") + "','" + lbl_EndDtedit.SelectedDate.Value.ToString("dd/MMM/yyyy") + "','" + _tbRemarks.Text + "'," + txtRate.Text + ",'" + Check + "','" + lbl_StyleNo.Text + "','" + IsSDate + "','" + IsEDate + "','" + tbRemarks2.Text + "'";

                int ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                #endregion

                #region SP_InsertLogCollectionPO
                string str_Log = "";
                if ((Session["UserProfile"].ToString() == "ADMIN") || (Convert.ToBoolean(ViewState["PO_AdminReviseClose"].ToString()) == true))
                    str_Log = "SP_InsertLogCollectionPO '" + Session["LoginName"].ToString() + "','" + HttpContext.Current.Request.Url.ToString() + "','" + HttpContext.Current.Request.UserHostAddress + "','" + rw.Cells[4].Text + "','" + "po Acc Date Revise by Admin/ PO Admin" + "'";
                else
                    str_Log = "SP_InsertLogCollectionPO '" + Session["LoginName"].ToString() + "','" + HttpContext.Current.Request.Url.ToString() + "','" + HttpContext.Current.Request.UserHostAddress + "','" + rw.Cells[4].Text + "','" + "po Acc Date Revise by User" + "'";

                int ret_Log = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Log);
                #endregion

                #region sp_UpdateClosePo
                string str_ClosePO = "sp_UpdateClosePo '" + rw.Cells[4].Text + "','" + rw.Cells[3].Text + "','" + rw.Cells[7].Text + "','N'";
                int ret_ClosePO = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_ClosePO);
                #endregion

            }
        }
        if (countUpdates > 0)
        {
            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('Data Update Successfully.');", true);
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
                Telerik.Web.UI.RadDatePicker _DPReviseDate = rw.FindControl("DP_ReviseDate") as Telerik.Web.UI.RadDatePicker;
                Telerik.Web.UI.RadDatePicker _DP_RevStartDate = rw.FindControl("DP_RevStartDate") as Telerik.Web.UI.RadDatePicker;
                Telerik.Web.UI.RadTextBox _tbRemarks = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRemarks");

                Telerik.Web.UI.RadDatePicker lbl_EndDtedit = rw.FindControl("lbl_EndDtedit") as Telerik.Web.UI.RadDatePicker;
                Telerik.Web.UI.RadDatePicker lbl_StartDtedit = rw.FindControl("lbl_StartDtedit") as Telerik.Web.UI.RadDatePicker;

                DropDownList DDLClosePO = (DropDownList)rw.FindControl("DDLClosePO");
                Label lbl_EndDt = (Label)rw.FindControl("lbl_EndDt");
                Label lbl_StartDt = (Label)rw.FindControl("lbl_StartDt");

                TextBox TxtRate = (TextBox)rw.FindControl("TxtRate");
                Label lbl_styleNo = (Label)rw.FindControl("lbl_styleNo");

                Label lbl_buyer = (Label)rw.FindControl("lbl_buyer");
                Label lbl_po_no = (Label)rw.FindControl("lbl_po_no");
                Label lbl_Item = (Label)rw.FindControl("lbl_Item");
                RadTextBox tbRemarks2 = (RadTextBox)rw.FindControl("tbRemarks2");

                DateTime SDate = new DateTime();
                DateTime EDate = new DateTime();
                string IsSDate = "Yes";
                string IsEDate = "Yes";

                try
                {
                    SDate = _DP_RevStartDate.SelectedDate.Value;
                }
                catch
                {
                    SDate = DateTime.Now;
                    IsEDate = "No";
                }

                try
                {
                    EDate = _DPReviseDate.SelectedDate.Value;
                }
                catch
                {
                    EDate = DateTime.Now;
                    IsEDate = "No";
                }

                #region sp_UpdateFabFlow_AND_DelUpdation
                string str = "";
                int Check = 1;
                if (DDLClosePO.SelectedValue == "Y")
                    Check = 2;
                if (lbl_EndDt.Visible == true)
                    str = "sP_UpdatePORevisionDate '" + lbl_po_no.Text + "','" + lbl_buyer.Text + "','" + lbl_Item.Text + "','" + SDate.ToString("dd/MMM/yyyy") + "','" + EDate.ToString("dd/MMM/yyyy") + "','" + lbl_StartDt.Text + "','" + lbl_EndDt.Text + "','" + _tbRemarks.Text + "','" + TxtRate.Text + "','" + Check + "','" + lbl_styleNo.Text + "','" + IsSDate + "','" + IsEDate + "','" + tbRemarks2.Text + "'";
                else
                    str = "sP_UpdatePORevisionDate '" + lbl_po_no.Text + "','" + lbl_buyer.Text + "','" + lbl_Item.Text + "','" + SDate.ToString("dd/MMM/yyyy") + "','" + SDate.ToString("dd/MMM/yyyy") + "','" + lbl_StartDtedit.SelectedDate.Value.ToString("dd/MMM/yyyy") + "','" + lbl_EndDtedit.SelectedDate.Value.ToString("dd/MMM/yyyy") + "','" + _tbRemarks.Text + "','" + TxtRate.Text + "','" + Check + "','" + lbl_styleNo.Text + "','" + IsSDate + "','" + IsEDate + "','" + tbRemarks2.Text + "'";

                int ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                #endregion

                #region SP_InsertLogCollectionPO
                string str_Log = "";
                if ((Session["UserProfile"].ToString() == "ADMIN") || (Convert.ToBoolean(ViewState["PO_AdminReviseClose"].ToString()) == true))
                    str_Log = "SP_InsertLogCollectionPO '" + Session["LoginName"].ToString() + "','" + HttpContext.Current.Request.Url.ToString() + "','" + HttpContext.Current.Request.UserHostAddress + "','" + lbl_po_no.Text + "','" + "po Fab Date Revise by Admin/ PO Admin" + "'";
                else
                    str_Log = "SP_InsertLogCollectionPO '" + Session["LoginName"].ToString() + "','" + HttpContext.Current.Request.Url.ToString() + "','" + HttpContext.Current.Request.UserHostAddress + "','" + lbl_po_no.Text + "','" + "po Fab Date Revise by User" + "'";

                int ret_Log = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Log);
                #endregion

                #region sp_UpdateClosePo
                string str_ClosePO = "sp_UpdatePOCloseFab '" + lbl_po_no.Text + "','" + lbl_buyer.Text + "','" + lbl_Item.Text + "','" + DDLClosePO.SelectedValue + "'";
                int ret_ClosePO = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_ClosePO);
                #endregion
            }
        }
        if (countUpdates > 0)
        {
            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('Data Update Successfully.');", true);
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

    protected void GV_PODateRevise_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            Label lbl_DP_RevStartDate = (Label)e.Item.FindControl("lbl_DP_RevStartDate");
            Label lbl_DP_ReviseDate = (Label)e.Item.FindControl("lbl_DP_ReviseDate");
            RadDatePicker DP_RevStartDate = (RadDatePicker)e.Item.FindControl("DP_RevStartDate");
            RadDatePicker DP_ReviseDate = (RadDatePicker)e.Item.FindControl("DP_ReviseDate");

            if (lbl_DP_RevStartDate.Text != "")
            {
                DP_RevStartDate.SelectedDate = Convert.ToDateTime(lbl_DP_RevStartDate.Text);
            }

            if (lbl_DP_ReviseDate.Text != "")
            {
                DP_ReviseDate.SelectedDate = Convert.ToDateTime(lbl_DP_ReviseDate.Text);
            }
        }
    }
}
