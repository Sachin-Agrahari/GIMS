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

public partial class Purchase_po_date_revision_approval : System.Web.UI.Page
{
    static List<PurchaseEntity> le = new List<PurchaseEntity>();
    static List<PurchaseEntity> leFab = new List<PurchaseEntity>();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DP_Date.SelectedDate = DateTime.Now;
            if ((Session["CookieConnection"] != null) && (Session["LoginName"] != null))
            {
                DataTable dt = PURCHASE.GetPOAdminStatus(Convert.ToInt32(Session["UID"].ToString()));
                ViewState["PO_AdminQtyRate"] = dt.Rows[0]["PO_AdminQtyRate"].ToString();
                ViewState["PO_AdminReviseClose"] = dt.Rows[0]["PO_AdminReviseClose"].ToString();


                if (Request.QueryString["type"] == "fab")
                {
                    bindGridFab(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
                    GV_PODateRevise.Visible = false;
                    GV_PODateReviseFab.Visible = true;
                    DDL_Type.SelectedValue = "Fabric";
                }
                else
                {
                    if (DDL_Type.SelectedValue == "Accessory")
                    {
                        bindGrid(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
                        GV_PODateRevise.Visible = true;
                        GV_PODateReviseFab.Visible = false;
                    }
                    else
                    {
                        bindGridFab(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
                        GV_PODateRevise.Visible = false;
                        GV_PODateReviseFab.Visible = true;
                    }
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
                if (dt.Rows[0].ItemArray[2].ToString() == "Local")
                {
                    DDL_Items.Items.Clear();
                    ListItem li = new ListItem();
                    li.Text = "Local Items";
                    li.Value = "2";
                    DDL_Items.Items.Add(li);
                }
                else if (dt.Rows[0].ItemArray[2].ToString() == "Imported")
                {
                    DDL_Items.Items.Clear();
                    ListItem li = new ListItem();
                    li.Text = "Imported Items";
                    li.Value = "1";
                    DDL_Items.Items.Add(li);
                }
                else if (dt.Rows[0].ItemArray[2].ToString() == "Both")
                {
                    DDL_Items.Items.Clear();
                    ListItem li = new ListItem();
                    li.Text = "Both Local & Imported Items";
                    li.Value = "0";
                    DDL_Items.Items.Add(li);
                    li = new ListItem();
                    li.Text = "Local Items";
                    li.Value = "2";
                    DDL_Items.Items.Add(li);
                    li = new ListItem();
                    li.Text = "Imported Items";
                    li.Value = "1";
                    DDL_Items.Items.Add(li);
                    DDL_Items.SelectedValue = "Both Local & Imported Items";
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
        if (DDL_Type.SelectedItem.Text == "Accessory")
        {
            if (GV_PODateRevise.MasterTableView.Items.Count > 0)
            {
                int count = 0;
                foreach (Telerik.Web.UI.GridDataItem rw in GV_PODateRevise.MasterTableView.Items)
                {

                    CheckBox _chSelect = rw.FindControl("CHK_Select") as CheckBox;
                    if (_chSelect != null)
                    {
                        ++count;
                        Telerik.Web.UI.RadDatePicker _DPReviseDate = rw.FindControl("DP_ReviseDate") as Telerik.Web.UI.RadDatePicker;
                        Telerik.Web.UI.RadTextBox _tbRemarks = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRemarks");
                        HiddenField _HdnExpON = rw.FindControl("HD_Expon") as HiddenField;
                        objScript.RegisterArrayDeclaration("arrChk", String.Concat("'", _chSelect.ClientID, "'"));
                        objScript.RegisterArrayDeclaration("arrRevisedDt", String.Concat("'", _DPReviseDate.ClientID, "'"));
                        //objScript.RegisterArrayDeclaration("arrRemark", String.Concat("'", _tbRemarks.ClientID, "'"));
                        objScript.RegisterArrayDeclaration("arrExpectedOn", String.Concat("'", _HdnExpON.ClientID, "'"));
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
        else
        {
            if (GV_PODateReviseFab.MasterTableView.Items.Count > 0)
            {
                int count = 0;
                foreach (Telerik.Web.UI.GridDataItem rw in GV_PODateReviseFab.MasterTableView.Items)
                {

                    CheckBox _chSelect = rw.FindControl("CHK_Select") as CheckBox;
                    if (_chSelect != null)
                    {
                        ++count;
                        Telerik.Web.UI.RadDatePicker _DPReviseDate = rw.FindControl("DP_ReviseDate") as Telerik.Web.UI.RadDatePicker;
                        Telerik.Web.UI.RadTextBox _tbRemarks = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRemarks");
                        HiddenField _HdnExpON = rw.FindControl("HD_Expon") as HiddenField;
                        objScript.RegisterArrayDeclaration("arrChk", String.Concat("'", _chSelect.ClientID, "'"));
                        objScript.RegisterArrayDeclaration("arrRevisedDt", String.Concat("'", _DPReviseDate.ClientID, "'"));
                        //objScript.RegisterArrayDeclaration("arrRemark", String.Concat("'", _tbRemarks.ClientID, "'"));
                        objScript.RegisterArrayDeclaration("arrExpectedOn", String.Concat("'", _HdnExpON.ClientID, "'"));
                    }
                    hdn12345.Value = count.ToString();
                    Telerik.Web.UI.GridHeaderItem headerItem = (Telerik.Web.UI.GridHeaderItem)GV_PODateReviseFab.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.Header)[0];
                    CheckBox _chkbxHead = (CheckBox)headerItem.FindControl("CHK_HeadSelect");
                    if (_chkbxHead != null)
                    {
                        objScript.RegisterArrayDeclaration("arrChkHead", String.Concat("'", _chkbxHead.ClientID, "'"));
                    }
                }
            }
        }
    }
    private void bindGrid(string compcode, string loginName)
    {
        try
        {
            if ((Session["UserProfile"].ToString() == "ADMIN") || (Convert.ToBoolean(ViewState["PO_AdminReviseClose"].ToString()) == true))
            {
                le = PURCHASE.BindPoDateRevisionData_Approval(DP_Date.SelectedDate.Value, compcode);
            }
            else
            {
                le = PURCHASE.BindPoDateRevisionData_User_Approve(DP_Date.SelectedDate.Value, compcode, Convert.ToInt32(Session["UID"].ToString()), loginName);
            }
            GV_PODateRevise.AllowCustomPaging = false;
            GV_PODateRevise.DataSource = le;
            GV_PODateRevise.DataBind();
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    private void bindGridFab(string compcode,string loginName)
    {
        try
        {
            if ((Session["UserProfile"].ToString() == "ADMIN") || (Convert.ToBoolean(ViewState["PO_AdminReviseClose"].ToString()) == true))
            {
                leFab = PURCHASE.BindPoDateRevisionFabData_Approve(DP_Date.SelectedDate.Value, compcode);
            }
            else
            {
                leFab = PURCHASE.BindPoDateRevisionFabData_User_Approve(DP_Date.SelectedDate.Value, compcode, Convert.ToInt32(Session["UID"].ToString()), loginName);
            }
            GV_PODateReviseFab.AllowCustomPaging = false;
            GV_PODateReviseFab.DataSource = leFab;
            GV_PODateReviseFab.DataBind();
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    protected void BTN_Approve_Click(object sender, EventArgs e)
    {
        int countUpdates = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_PODateRevise.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            if (_chkSelect.Checked)
            {
                countUpdates++;
                Telerik.Web.UI.RadDatePicker _DPReviseDate = rw.FindControl("DP_ReviseDate") as Telerik.Web.UI.RadDatePicker;
                //Telerik.Web.UI.RadTextBox _tbRemarks = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRemarks");
                //PURCHASE.ApproveReviseData(rw.Cells[8].Text, rw.Cells[3].Text, rw.Cells[5].Text, rw.Cells[6].Text, _DPReviseDate.SelectedDate.Value, rw.Cells[15].Text);
                PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[8].Text, "po Acc Date Revise Approve");
            }
        }
        if (countUpdates > 0)
        {
            bindGrid(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
            getItemChange();

            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Date Revised Successfully.');", true);

        }
    }
    protected void BTN_Disapprove_Click(object sender, EventArgs e)
    {
        int countUpdates = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_PODateRevise.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            if (_chkSelect.Checked)
            {
                countUpdates++;
                Telerik.Web.UI.RadDatePicker _DPReviseDate = rw.FindControl("DP_ReviseDate") as Telerik.Web.UI.RadDatePicker;
                //Telerik.Web.UI.RadTextBox _tbRemarks = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRemarks");
                PURCHASE.DisApproveReviseData(rw.Cells[8].Text, rw.Cells[3].Text, rw.Cells[5].Text, rw.Cells[6].Text, _DPReviseDate.SelectedDate.Value, rw.Cells[15].Text);
                PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[8].Text, "po Acc Date Revise Disapprove");
            }
        }
        if (countUpdates > 0)
        {
            bindGrid(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
            getItemChange();

            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Date Revision Disapproved Successfully.');", true);

        }
    }
    private string splitDate(string datetext)
    {
        string[] arrdate = datetext.Split('/');
        string dtFinal = arrdate[1] + "/" + arrdate[0] + "/" + arrdate[2];
        return dtFinal;
    }
    protected void GV_PODateRevise_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        List<PurchaseEntity> le1 = new List<PurchaseEntity>();
        if ((Session["UserProfile"].ToString() == "ADMIN") || (Convert.ToBoolean(ViewState["PO_AdminReviseClose"].ToString()) == true))
        {
            le1 = PURCHASE.BindPoDateRevisionData_Approval(DP_Date.SelectedDate.Value, Session["CookieConnection"].ToString());
        }
        else
        {
            le1 = PURCHASE.BindPoDateRevisionData_User_Approve(DP_Date.SelectedDate.Value, Session["CookieConnection"].ToString(), Convert.ToInt32(Session["UID"].ToString()), Session["LoginName"].ToString());
        }
        GV_PODateRevise.AllowCustomPaging = false;
        List<PurchaseEntity> LstItm = new List<PurchaseEntity>();
        if (DDL_Items.SelectedValue == "1")
        {
            LstItm = le1.FindAll(p => (p.Import.Equals(1)));
        }

        else
            if (DDL_Items.SelectedValue == "2")
            {
                LstItm = le1.FindAll(p => (p.Import.Equals(2)));
            }
            else
                if (DDL_Items.SelectedValue == "0")
                {
                    LstItm = le1.FindAll(p => (p.Import.Equals(1)) || (p.Import.Equals(2)));
                }
        GV_PODateRevise.DataSource = LstItm;

    }
    protected void GV_PODateReviseFab_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        List<PurchaseEntity> le1 = new List<PurchaseEntity>();
        if ((Session["UserProfile"].ToString() == "ADMIN") || (Convert.ToBoolean(ViewState["PO_AdminReviseClose"].ToString()) == true))
        {
            le1 = PURCHASE.BindPoDateRevisionFabData_Approve(DP_Date.SelectedDate.Value, Session["CookieConnection"].ToString());
        }
        else
        {
            le1 = PURCHASE.BindPoDateRevisionFabData_User_Approve(DP_Date.SelectedDate.Value, Session["CookieConnection"].ToString(), Convert.ToInt32(Session["UID"].ToString()), Session["LoginName"].ToString());
        }
        GV_PODateReviseFab.AllowCustomPaging = false;
        List<PurchaseEntity> LstItm = new List<PurchaseEntity>();
        if (DDL_Items.SelectedValue == "1")
        {
            LstItm = le1.FindAll(p => (p.Import.Equals(1)));
        }

        else
            if (DDL_Items.SelectedValue == "2")
            {
                LstItm = le1.FindAll(p => (p.Import.Equals(2)));
            }
            else
                if (DDL_Items.SelectedValue == "0")
                {
                    LstItm = le1.FindAll(p => (p.Import.Equals(1)) || (p.Import.Equals(2)));
                }
        GV_PODateReviseFab.DataSource = LstItm;
    }
    protected void DDL_Items_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DDL_Type.SelectedItem.Text == "Accessory")
        {
            getItemChange();
        }
        else
        {
            getItemChangeFabric();
        }
    }
    private void getItemChange()
    {
        List<PurchaseEntity> LstItm = new List<PurchaseEntity>();
        if (DDL_Items.SelectedValue == "1")
        {
            LstItm = le.FindAll(p => (p.Import.Equals(1)));
        }

        else
            if (DDL_Items.SelectedValue == "2")
            {
                LstItm = le.FindAll(p => (p.Import.Equals(2)));
            }
            else
                if (DDL_Items.SelectedValue == "0")
                {
                    LstItm = le.FindAll(p => (p.Import.Equals(1)) || (p.Import.Equals(2)));
                }
        GV_PODateRevise.DataSource = LstItm;
        GV_PODateRevise.DataBind();
    }
    private void getItemChangeFabric()
    {
        List<PurchaseEntity> LstItm = new List<PurchaseEntity>();
        if (DDL_Items.SelectedValue == "1")
        {
            LstItm = leFab.FindAll(p => (p.Import.Equals(1)));
        }

        else
            if (DDL_Items.SelectedValue == "2")
            {
                LstItm = leFab.FindAll(p => (p.Import.Equals(2)));
            }
            else
                if (DDL_Items.SelectedValue == "0")
                {
                    LstItm = leFab.FindAll(p => (p.Import.Equals(1)) || (p.Import.Equals(2)));
                }
        GV_PODateReviseFab.DataSource = LstItm;
        GV_PODateReviseFab.DataBind();
    }
    protected void DP_Date_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
    {
        if (Session["CookieConnection"] != null)
        {
            bindGrid(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
            DDL_Items.SelectedValue = "0";
            DDL_Type.SelectedValue = "Accessory";
        }
    }
    protected void BTN_ApproveFab_Click(object sender, EventArgs e)
    {
        int countUpdates = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_PODateReviseFab.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            if (_chkSelect.Checked)
            {
                countUpdates++;
                Telerik.Web.UI.RadDatePicker _DPReviseDate = rw.FindControl("DP_ReviseDate") as Telerik.Web.UI.RadDatePicker;
                //Telerik.Web.UI.RadTextBox _tbRemarks = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRemarks");
               // PURCHASE.ApproveReviseDataFabric(rw.Cells[7].Text, rw.Cells[6].Text, Convert.ToDateTime(splitDate(rw.Cells[10].Text.Replace("-", "/"))), rw.Cells[4].Text, rw.Cells[5].Text, _DPReviseDate.SelectedDate.Value, rw.Cells[13].Text);
                PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[7].Text, "po Fab Date Revise Approve");
            }
        }
        if (countUpdates > 0)
        {
            bindGridFab(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
            getItemChange();

            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Date Revised Successfully.');", true);

        }
    }
    protected void BTN_DisapproveFab_Click(object sender, EventArgs e)
    {
        int countUpdates = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_PODateReviseFab.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            if (_chkSelect.Checked)
            {
                countUpdates++;
                Telerik.Web.UI.RadDatePicker _DPReviseDate = rw.FindControl("DP_ReviseDate") as Telerik.Web.UI.RadDatePicker;
                //Telerik.Web.UI.RadTextBox _tbRemarks = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRemarks");
                PURCHASE.DisApproveReviseDataFabric(rw.Cells[7].Text, rw.Cells[6].Text, Convert.ToDateTime(splitDate(rw.Cells[10].Text.Replace("-", "/"))), rw.Cells[4].Text, rw.Cells[5].Text, _DPReviseDate.SelectedDate.Value, rw.Cells[13].Text);
                PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[7].Text, "po Fab Date Revise Disapprove");
            }
        }
        if (countUpdates > 0)
        {
            bindGridFab(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
            getItemChange();

            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Date Revision Disapproved Successfully.');", true);

        }
    }
    protected void DDL_Type_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DDL_Type.SelectedItem.Text == "Accessory")
        {
            GV_PODateRevise.Visible = true;
            GV_PODateReviseFab.Visible = false;
            bindGrid(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());

        }
        else
        {
            GV_PODateRevise.Visible = false;
            GV_PODateReviseFab.Visible = true;
            bindGridFab(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
        }
        DDL_Items.SelectedValue = "0";
    }
    protected void BTN_Excel_Click(object sender, ImageClickEventArgs e)
    {
        if (GV_PODateRevise.Visible == true)
        {
            GV_PODateRevise.ExportSettings.IgnorePaging = true;
            GV_PODateRevise.ExportSettings.ExportOnlyData = true;
            GV_PODateRevise.ExportSettings.OpenInNewWindow = true;
            GV_PODateRevise.MasterTableView.ExportToCSV();
        }
        else
        {
            GV_PODateReviseFab.ExportSettings.IgnorePaging = true;
            GV_PODateReviseFab.ExportSettings.ExportOnlyData = true;
            GV_PODateReviseFab.ExportSettings.OpenInNewWindow = true;
            GV_PODateReviseFab.MasterTableView.ExportToCSV();
        }
    }
}
