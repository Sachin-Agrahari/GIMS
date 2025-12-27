using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using EntityClass;
using DataAccess;
using Telerik.Web;
using System.Data;
using System.Collections;
using Telerik.Web.UI;
using Microsoft.ApplicationBlocks.Data;
using Telerik.Web.UI.GridExcelBuilder;
using System.Data.SqlClient;
using System.IO;


public partial class Purchase_PoDateRevision : System.Web.UI.Page
{
    static List<PurchaseEntity> le = new List<PurchaseEntity>();
    static List<PurchaseEntity> leFab = new List<PurchaseEntity>();
    string Req;
    DataTable dtStyle = new DataTable();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            getPermissions();
            string Req = Request.QueryString["ID"];
            DP_Date.SelectedDate = DateTime.Now.AddMonths(6);


            if ((Session["CookieConnection"] != null) && (Session["LoginName"] != null))
            {
                DataTable dt = PURCHASE.GetPOAdminStatus(Convert.ToInt32(Session["UID"].ToString()));
                ViewState["PO_AdminReviseClose"] = dt.Rows[0]["PO_AdminReviseClose"].ToString();
                ViewState["po_revise"] = dt.Rows[0]["po_revise"].ToString();

                ///////

                if (Req == "1")
                {
                    bindGridFab(Session["CookieConnection"].ToString());
                    GV_PODateRevise.Visible = false;
                    GV_PODateReviseFab.Visible = true;
                    DDL_Type.SelectedValue = "Fabric";
                }
                else if (Req == "2")
                {
                    // dtStyle = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "AccessDB_New1StyleNos '" + DP_Date.SelectedDate.Value + "','" + Session["CookieConnection"].ToString() + "'").Tables[0];

                    bindGrid(Session["CookieConnection"].ToString());
                    GV_PODateRevise.Visible = true;
                    GV_PODateReviseFab.Visible = false;
                    DDL_Type.SelectedValue = "Accessory";

                }


            }
            else
                Response.Redirect("../Default.aspx");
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
    private void getPermissions()
    {

        //DropDownList DDL_Items = new DropDownList();

        //foreach (GridCommandItem headerItem in GV_PODateReviseFab.MasterTableView.GetItems(GridItemType.CommandItem))
        //{

        //    DDL_Items = (DropDownList)headerItem.FindControl("DDL_Items");
        //}


        //DataTable dt = CommonFunction.GetAuthority(Session["LoginName"].ToString(), Page.Request.AppRelativeCurrentExecutionFilePath.Remove(0, 2).ToString());
        string URL = "";
        if (Request.QueryString["id"] != null)
        {
            string id = Request.QueryString["id"].ToString();
            URL = Page.Request.AppRelativeCurrentExecutionFilePath.ToString() + "?ID=" + id;
        }
        else
        {
            URL = Page.Request.AppRelativeCurrentExecutionFilePath.ToString();
        }
        URL = URL.Replace("~/", "");

        DataTable dt = CommonFunction.GetAuthority(Session["LoginName"].ToString(), URL);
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
                    DDL_Type.SelectedValue = "Fabric";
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
                    DDL_Items.SelectedValue = "0";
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
                        Telerik.Web.UI.RadDatePicker lbl_StartDtedit = rw.FindControl("lbl_StartDtedit") as Telerik.Web.UI.RadDatePicker;
                        Telerik.Web.UI.RadDatePicker lbl_EndDtedit = rw.FindControl("lbl_EndDtedit") as Telerik.Web.UI.RadDatePicker;
                        Telerik.Web.UI.RadDatePicker _DPReviseDate = rw.FindControl("DP_ReviseDate") as Telerik.Web.UI.RadDatePicker;
                        Telerik.Web.UI.RadDatePicker _DPReviseStartDate = rw.FindControl("DP_RevStartDate") as Telerik.Web.UI.RadDatePicker;
                        DropDownList _DDLClosePO = rw.FindControl("DDLClosePO") as DropDownList;
                        Telerik.Web.UI.RadTextBox _tbRemarks = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRemarks");
                        HiddenField _HdnExpON = rw.FindControl("HD_Expon") as HiddenField;
                        HiddenField _HD_EndOn = rw.FindControl("HD_EndOn") as HiddenField;

                        objScript.RegisterArrayDeclaration("arrChk", String.Concat("'", _chSelect.ClientID, "'"));
                        objScript.RegisterArrayDeclaration("arrRevisedDt", String.Concat("'", _DPReviseDate.ClientID, "'"));
                        objScript.RegisterArrayDeclaration("arrRemark", String.Concat("'", _tbRemarks.ClientID, "'"));
                        objScript.RegisterArrayDeclaration("arrExpectedOn", String.Concat("'", _DPReviseStartDate.ClientID, "'"));
                        objScript.RegisterArrayDeclaration("arrOstart", String.Concat("'", _HdnExpON.ClientID, "'"));
                        objScript.RegisterArrayDeclaration("arrOend", String.Concat("'", _HD_EndOn.ClientID, "'"));
                        objScript.RegisterArrayDeclaration("arrStartDtedit", String.Concat("'", lbl_StartDtedit.ClientID, "'"));
                        objScript.RegisterArrayDeclaration("arrEndDtedit", String.Concat("'", lbl_EndDtedit.ClientID, "'"));
                        objScript.RegisterArrayDeclaration("arrClosePO", String.Concat("'", _DDLClosePO.ClientID, "'"));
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
                        Telerik.Web.UI.RadDatePicker _DPReviseStartDate = rw.FindControl("DP_RevStartDate") as Telerik.Web.UI.RadDatePicker;
                        Telerik.Web.UI.RadTextBox _tbRemarks = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRemarks");
                        HiddenField _HdnExpON = rw.FindControl("HD_Expon") as HiddenField;
                        HiddenField _HD_EndOn = rw.FindControl("HD_EndOn") as HiddenField;
                        DropDownList _DDLClosePO = rw.FindControl("DDLClosePO") as DropDownList;

                        objScript.RegisterArrayDeclaration("arrChk", String.Concat("'", _chSelect.ClientID, "'"));
                        objScript.RegisterArrayDeclaration("arrRevisedDt", String.Concat("'", _DPReviseDate.ClientID, "'"));
                        objScript.RegisterArrayDeclaration("arrRemark", String.Concat("'", _tbRemarks.ClientID, "'"));
                        objScript.RegisterArrayDeclaration("arrExpectedOn", String.Concat("'", _DPReviseStartDate.ClientID, "'"));
                        objScript.RegisterArrayDeclaration("arrOstart", String.Concat("'", _HdnExpON.ClientID, "'"));
                        objScript.RegisterArrayDeclaration("arrOend", String.Concat("'", _HD_EndOn.ClientID, "'"));
                        objScript.RegisterArrayDeclaration("arrClosePO", String.Concat("'", _DDLClosePO.ClientID, "'"));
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
    private void bindGrid(string compcode)
    {
        try
        {
            DataTable DT = new DataTable();
            if ((Session["UserProfile"].ToString() == "ADMIN") || (Convert.ToBoolean(ViewState["PO_AdminReviseClose"].ToString()) == true))
            {
                le = PURCHASE.BindPoDateRevisionData(DP_Date.SelectedDate.Value, compcode);
                // DT = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, "AccessDB_New1  '" + DP_Date.SelectedDate.Value  + "','GG236'").Tables[0];
            }
            else
            {
                le = PURCHASE.BindPoDateRevisionData_User(DP_Date.SelectedDate.Value, compcode, Convert.ToInt32(Session["UID"].ToString()));
            }



            //GV_PODateRevise.AllowCustomPaging = false;
            GV_PODateRevise.DataSource = le;
            GV_PODateRevise.DataBind();
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    private void bindGridFab(string compcode)
    {
        try
        {

            if ((Session["UserProfile"].ToString() == "ADMIN") || (Convert.ToBoolean(ViewState["PO_AdminReviseClose"].ToString()) == true))
            {
                // leFab = PURCHASE.BindPoDateRevisionFabData(DP_Date.SelectedDate.Value, compcode);
                leFab = PURCHASE.BindPODateRevisionFabNewGroupData(DP_Date.SelectedDate.Value, compcode);
            }
            else
            {
                // leFab = PURCHASE.BindPODateRevisionFabNewGroupData(DP_Date.SelectedDate.Value, compcode, Convert.ToInt32(Session["UID"].ToString()));
                leFab = PURCHASE.BindPoDateRevisionFabData_User(DP_Date.SelectedDate.Value, compcode, Convert.ToInt32(Session["UID"].ToString()));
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
    protected void BTN_Close_Click(object sender, EventArgs e)
    {
        if (Page.IsValid)
        {
            DropDownList DDLClosePO = (DropDownList)GV_PODateRevise.FindControl("DDLClosePO");
            int countUpdates = 0;
            foreach (Telerik.Web.UI.GridDataItem rw in GV_PODateRevise.MasterTableView.Items)
            {
                CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
                if (_chkSelect.Checked)
                {
                    countUpdates++;
                    if ((Session["UserProfile"].ToString() == "ADMIN") || (Convert.ToBoolean(ViewState["PO_AdminReviseClose"].ToString()) == true))
                    {
                        //PURCHASE.ClosePOITEM(rw.Cells[8].Text, rw.Cells[3].Text, rw.Cells[5].Text, rw.Cells[6].Text);
                        PURCHASE.ClosePOITEM(rw.Cells[4].Text, rw.Cells[3].Text, rw.Cells[7].Text, DDLClosePO.SelectedValue);

                        PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[4].Text, "po Acc Close by Admin/ PO Admin");
                    }
                    else
                    {
                        PURCHASE.ClosePOITEM(rw.Cells[4].Text, rw.Cells[3].Text, rw.Cells[7].Text, DDLClosePO.SelectedValue);
                        PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[4].Text, "po Acc Close by User");
                        //PURCHASE.PoclosureForApproval(rw.Cells[8].Text, rw.Cells[3].Text, rw.Cells[5].Text, rw.Cells[6].Text,CB_Approval.SelectedItem.Text.ToString());
                        //PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[8].Text, "po Acc Close Send For Approval");
                    }
                }
            }
            if (countUpdates > 0)
            {
                bindGrid(Session["CookieConnection"].ToString());
                getItemChange();
                if ((Session["UserProfile"].ToString() == "ADMIN") || (Convert.ToBoolean(ViewState["PO_AdminReviseClose"].ToString()) == true))
                {
                    this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Closed successfully');", true);
                }
                else
                {
                    this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Closed successfully');", true);
                }

            }
        }
    }
    protected void BTN_CloseFab_Click(object sender, EventArgs e)
    {
        int countUpdates = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_PODateReviseFab.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            if (_chkSelect.Checked)
            {
                Label _lbEndDate = rw.FindControl("lbl_EndDt") as Label;

                DropDownList DDLClosePO = (DropDownList)rw.FindControl("DDLClosePO");

                countUpdates++;
                if ((Session["UserProfile"].ToString() == "ADMIN") || (Convert.ToBoolean(ViewState["PO_AdminReviseClose"].ToString()) == true))
                {
                    //Convert.ToDateTime(splitDate(_lbEndDate.Text.Replace("-", "/"))),""
                    //    PURCHASE.ClosePOITEMFabric(rw.Cells[5].Text, rw.Cells[3].Text, Convert.ToDateTime(_lbEndDate.Text), "", rw.Cells[7].Text, DDLClosePO.SelectedValue);
                    PURCHASE.ClosePOITEMFabric(rw.Cells[5].Text, rw.Cells[3].Text, rw.Cells[8].Text, DDLClosePO.SelectedValue);

                    PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[5].Text, "po Fab Close by Admin/ PO Admin");
                }
                else
                {
                    string _EndDt = "";
                    if (_lbEndDate.Text.Trim() == "")
                    {
                        _EndDt = "null";
                    }
                    else
                    {
                        _EndDt = Convert.ToDateTime(splitDate(_lbEndDate.Text.Replace("-", "/"))).ToString();
                    }
                    //  int a = PURCHASE.ClosePOITEM_ApproveFabric(rw.Cells[7].Text, rw.Cells[6].Text, _EndDt, rw.Cells[4].Text, rw.Cells[5].Text, CB_Approval.SelectedItem.Text.ToString());
                    int a = PURCHASE.ClosePOITEM_ApproveFabric(rw.Cells[5].Text, rw.Cells[3].Text, _lbEndDate.Text, "", rw.Cells[7].Text, "", DDLClosePO.SelectedValue);
                    //  int a = PURCHASE.ClosePOITEM_ApproveFabric(rw.Cells[5].Text, rw.Cells[3].Text, _EndDt, "", rw.Cells[7].Text, "");
                    PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[7].Text, "PO Closed successfully");
                }

            }
        }
        if (countUpdates > 0)
        {
            bindGridFab(Session["CookieConnection"].ToString());
            getItemChangeFabric();
            if ((Session["UserProfile"].ToString() == "ADMIN") || (Convert.ToBoolean(ViewState["PO_AdminReviseClose"].ToString()) == true))
            {
                this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Closed successfully ');", true);
            }
            else
            {
                this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Closed successfully');", true);
            }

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
            le1 = PURCHASE.BindPoDateRevisionData(DP_Date.SelectedDate.Value, Session["CookieConnection"].ToString());
        }
        else
        {
            le1 = PURCHASE.BindPoDateRevisionData_User(DP_Date.SelectedDate.Value, Session["CookieConnection"].ToString(), Convert.ToInt32(Session["UID"].ToString()));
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
            le1 = PURCHASE.BindPODateRevisionFabNewGroupData(DP_Date.SelectedDate.Value, Session["CookieConnection"].ToString());
        }
        else
        {
            le1 = PURCHASE.BindPoDateRevisionFabData_User(DP_Date.SelectedDate.Value, Session["CookieConnection"].ToString(), Convert.ToInt32(Session["UID"].ToString()));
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
            bindGrid(Session["CookieConnection"].ToString());
            DDL_Items.SelectedValue = "0";
            DDL_Type.SelectedValue = "Accessory";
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
                Telerik.Web.UI.RadDatePicker lbl_StartDtedit = rw.FindControl("lbl_StartDtedit") as Telerik.Web.UI.RadDatePicker;
                Telerik.Web.UI.RadDatePicker lbl_EndDtedit = rw.FindControl("lbl_EndDtedit") as Telerik.Web.UI.RadDatePicker;

                Telerik.Web.UI.RadDatePicker _DPReviseDate = rw.FindControl("DP_ReviseDate") as Telerik.Web.UI.RadDatePicker;
                Telerik.Web.UI.RadDatePicker _DP_RevStartDate = rw.FindControl("DP_RevStartDate") as Telerik.Web.UI.RadDatePicker;
                Telerik.Web.UI.RadTextBox _tbRemarks = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRemarks");
                TextBox TxtRate = (TextBox)rw.FindControl("TxtRate");
                DropDownList DDLClosePO = (DropDownList)rw.FindControl("DDLClosePO");
                Label lbl_EndDt = (Label)rw.FindControl("lbl_EndDt");
                Label lbl_StartDt = (Label)rw.FindControl("lbl_StartDt");

                HiddenField _HD_Expon = (HiddenField)rw.FindControl("HD_Expon");
                if ((Session["UserProfile"].ToString() == "ADMIN") || (Convert.ToBoolean(ViewState["PO_AdminReviseClose"].ToString()) == true))
                {
                    // PURCHASE.ApproveReviseDataFabric(rw.Cells[7].Text, rw.Cells[6].Text, Convert.ToDateTime(_HD_Expon.Value), rw.Cells[4].Text, rw.Cells[5].Text, _DP_RevStartDate.SelectedDate.Value, _DPReviseDate.SelectedDate.Value, _tbRemarks.Text);
                    if (lbl_EndDt.Visible == true)
                        PURCHASE.ApproveReviseDataFabric(rw.Cells[5].Text, rw.Cells[3].Text, rw.Cells[8].Text, _DP_RevStartDate.SelectedDate.Value, _DPReviseDate.SelectedDate.Value, _tbRemarks.Text, TxtRate.Text, rw.Cells[15].Text == null ? "" : rw.Cells[15].Text, Convert.ToDateTime(lbl_StartDt.Text), Convert.ToDateTime(lbl_EndDt.Text));
                    else
                        PURCHASE.ApproveReviseDataFabric(rw.Cells[5].Text, rw.Cells[3].Text, rw.Cells[8].Text, _DP_RevStartDate.SelectedDate.Value, _DPReviseDate.SelectedDate.Value, _tbRemarks.Text, TxtRate.Text, rw.Cells[15].Text == null ? "" : rw.Cells[15].Text, lbl_StartDtedit.SelectedDate.Value, lbl_EndDtedit.SelectedDate.Value);


                    //PURCHASE.ApproveReviseDataFabric(rw.Cells[5].Text, rw.Cells[3].Text, rw.Cells[8].Text, _DP_RevStartDate.SelectedDate.Value, _DPReviseDate.SelectedDate.Value, _tbRemarks.Text, TxtRate.Text, rw.Cells[10].Text);

                    PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[5].Text, "po Fab Date Revise by Admin/ PO Admin ");
                    PURCHASE.ClosePOITEMFabric(rw.Cells[5].Text, rw.Cells[3].Text, rw.Cells[8].Text, DDLClosePO.SelectedValue);
                }
                else
                {
                    int a;
                    if (lbl_EndDt.Visible == true)
                        a = PURCHASE.ApproveReviseDataFabric(rw.Cells[5].Text, rw.Cells[3].Text, rw.Cells[8].Text, _DP_RevStartDate.SelectedDate.Value, _DPReviseDate.SelectedDate.Value, _tbRemarks.Text, TxtRate.Text, rw.Cells[15].Text == null ? "" : rw.Cells[15].Text, Convert.ToDateTime(lbl_StartDt.Text), Convert.ToDateTime(lbl_EndDt.Text));
                    else
                        a = PURCHASE.ApproveReviseDataFabric(rw.Cells[5].Text, rw.Cells[3].Text, rw.Cells[8].Text, _DP_RevStartDate.SelectedDate.Value, _DPReviseDate.SelectedDate.Value, _tbRemarks.Text, TxtRate.Text, rw.Cells[15].Text == null ? "" : rw.Cells[15].Text, lbl_StartDtedit.SelectedDate.Value, lbl_EndDtedit.SelectedDate.Value);


                    //int a = PURCHASE.InsertReviseDataApprovableFabric(rw.Cells[7].Text, rw.Cells[6].Text, Convert.ToDateTime(_HD_Expon.Value), rw.Cells[4].Text, rw.Cells[5].Text, _DP_RevStartDate.SelectedDate.Value, _DPReviseDate.SelectedDate.Value, _tbRemarks.Text);
                    // int a = PURCHASE.ApproveReviseDataFabric(rw.Cells[5].Text, rw.Cells[3].Text, rw.Cells[8].Text, _DP_RevStartDate.SelectedDate.Value, _DPReviseDate.SelectedDate.Value, _tbRemarks.Text, TxtRate.Text, rw.Cells[10].Text == null ? "" : rw.Cells[10].Text, lbl_StartDtedit.SelectedDate.Value, lbl_EndDtedit.SelectedDate.Value);

                    PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[5].Text, "po Fab Date Revise by User");
                }
            }
        }
        if (countUpdates > 0)
        {
            bindGridFab(Session["CookieConnection"].ToString());
            getItemChange();
            if ((Session["UserProfile"].ToString() == "ADMIN") || (Convert.ToBoolean(ViewState["PO_AdminReviseClose"].ToString()) == true))
            {
                this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Date Revised ');", true);
            }
            else
            {
                this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Date Revised');", true);
            }

        }
    }
    protected void DDL_Type_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DDL_Type.SelectedItem.Text == "Accessory")
        {
            GV_PODateRevise.Visible = true;
            GV_PODateReviseFab.Visible = false;
            bindGrid(Session["CookieConnection"].ToString());

            // GV_PODateRevise.MasterTableView.GetColumn("FabFlow").Visible = false;
        }
        else
        {
            GV_PODateRevise.Visible = false;
            GV_PODateReviseFab.Visible = true;
            bindGridFab(Session["CookieConnection"].ToString());
            //  GV_PODateRevise.MasterTableView.GetColumn("FabFlow").Visible = true;
        }
        DDL_Items.SelectedValue = "0";
    }
    protected void GV_PODateRevise_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
    {
        if (e.CommandName == "IMG_Group_Click")
        {
            List<PurchaseEntity> leGrpAcc = new List<PurchaseEntity>();
            int rowindex = (e.Item as Telerik.Web.UI.GridDataItem).ItemIndex;
            string po_no = (e.Item as Telerik.Web.UI.GridDataItem)["po_no"].Text;
            string Item = (e.Item as Telerik.Web.UI.GridDataItem)["Item1"].Text;

            HiddenField Compcode = (HiddenField)e.Item.FindControl("HCompCode");
            leGrpAcc = PURCHASE.BindPoDateRevisionDataGroup(DP_Date.SelectedDate.Value, Compcode.Value, po_no, Item);

            // leGrpAcc = le.FindAll(p => (p.po_no.Equals(po_no)));
            Session["leGrpAcc"] = leGrpAcc;
            Session["AccOrFab"] = "Acc";
            RadWindowManager1.Windows[0].VisibleOnPageLoad = true;
        }

        if (e.CommandName == "IMG_Date_Click")
        {
            List<PurchaseEntity> leGrpAcc = new List<PurchaseEntity>();
            int rowindex = (e.Item as Telerik.Web.UI.GridDataItem).ItemIndex;
            string po_no = (e.Item as Telerik.Web.UI.GridDataItem)["po_no"].Text;
            string item = (e.Item as Telerik.Web.UI.GridDataItem)["Item1"].Text;
            string styleNo = (e.Item as Telerik.Web.UI.GridDataItem)["styleNo"].Text;
            string Deldate = (e.Item as Telerik.Web.UI.GridDataItem)["Del_Date"].Text;
            string Buyer = (e.Item as Telerik.Web.UI.GridDataItem)["vendor"].Text;
            string[] arrAccDate = new string[] { po_no, item, styleNo, Deldate, Buyer };
            Session["arrAccDate"] = arrAccDate;
            Session["AccOrFab"] = "Acc";

            RadWindowManager3.Windows[0].VisibleOnPageLoad = true;

        }


        if (e.CommandName == "IMGAcc_click")
        {
            List<PurchaseEntity> leGrpFab = new List<PurchaseEntity>();
            int rowindex = (e.Item as Telerik.Web.UI.GridDataItem).ItemIndex;
            string po_no = (e.Item as Telerik.Web.UI.GridDataItem)["po_no"].Text;
            string styleNo = (e.Item as Telerik.Web.UI.GridDataItem)["styleNo"].Text;
            string buyer = (e.Item as Telerik.Web.UI.GridDataItem)["buyer"].Text;
            string balance_qty = (e.Item as Telerik.Web.UI.GridDataItem)["balance_qty"].Text;
            string Item1 = (e.Item as Telerik.Web.UI.GridDataItem)["Item1"].Text;
            string vendor = (e.Item as Telerik.Web.UI.GridDataItem)["vendor"].Text;
            string Ordered_qty = (e.Item as Telerik.Web.UI.GridDataItem)["Ordered_qty"].Text;

            HiddenField HKey_Number = (HiddenField)e.Item.FindControl("HKey_Number");
            HiddenField HItemID = (HiddenField)e.Item.FindControl("HItemID");
            HiddenField HPrintID = (HiddenField)e.Item.FindControl("HPrintID");
            HiddenField HColorID = (HiddenField)e.Item.FindControl("HColorID");
            HiddenField HQualityID = (HiddenField)e.Item.FindControl("HQualityID");
            HiddenField HBuyerID = (HiddenField)e.Item.FindControl("HBuyerID");
            HiddenField HStyleID = (HiddenField)e.Item.FindControl("HStyleID");
            HiddenField HUOM = (HiddenField)e.Item.FindControl("HUOM");

            HiddenField HCompCode = (HiddenField)e.Item.FindControl("HCompCode");
            HiddenField HProcess = (HiddenField)e.Item.FindControl("HProcess");
            HiddenField HProcessWF = (HiddenField)e.Item.FindControl("HProcessWF");
            HiddenField HCompCode1 = (HiddenField)e.Item.FindControl("HCompCode");
            HiddenField HPO_Date = (HiddenField)e.Item.FindControl("HPO_Date");

            string Key_Number = HKey_Number.Value;
            string ItemID = HItemID.Value;
            string ColorID = HColorID.Value;
            string BuyerID = HBuyerID.Value;
            string StyleID = HStyleID.Value;
            string CompCode = HCompCode1.Value;
            string Process = HProcess.Value;
            string Punitid = HUOM.Value;
            string po_date = HPO_Date.Value;
            string ClickType = "Acc";
            leGrpFab = leFab.FindAll(p => (p.po_no.Equals(po_no)));


            string[] al = new string[] { ClickType, Key_Number, po_no, StyleID, ItemID, ColorID, BuyerID, CompCode, Process, Ordered_qty, Punitid, po_date };

            Session["AllBreakup"] = al;

            RadWindowManager4.Windows[0].VisibleOnPageLoad = true;
        }
    }
    protected void RadAjaxManager1_AjaxRequest(object sender, Telerik.Web.UI.AjaxRequestEventArgs e)
    {
        if (e.Argument == "Rebind")
        {
            Response.Redirect("PoDateRevision.aspx");
        }

        if (e.Argument == "RebindFab")
        {
            Response.Redirect("PoDateRevision.aspx?type=fab");
        }
    }
    protected void GV_PODateReviseFab_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
    {

        if (e.CommandName == "IMG_Group_Click")
        {
            List<PurchaseEntity> leGrpFab = new List<PurchaseEntity>();

            int rowindex = (e.Item as Telerik.Web.UI.GridDataItem).ItemIndex;
            string po_no = (e.Item as Telerik.Web.UI.GridDataItem)["po_no"].Text;
            string Item = (e.Item as Telerik.Web.UI.GridDataItem)["Item1"].Text;
            leGrpFab = PURCHASE.BindPoDateRevisionFabData(DP_Date.SelectedDate.Value, po_no, Item, Session["CookieConnection"].ToString());
            //leGrpFab = leGrpFab.FindAll(p => p.po_no.Equals(po_no) && p.Item1.Equals(Item));

            Session["leGrpAcc"] = leGrpFab;
            Session["AccOrFab"] = "Fab";
            RadWindowManager1.Windows[0].VisibleOnPageLoad = true;

        }
        if (e.CommandName == "IMG_Date_Click")
        {
            List<PurchaseEntity> leGrpAcc = new List<PurchaseEntity>();
            int rowindex = (e.Item as Telerik.Web.UI.GridDataItem).ItemIndex;
            string po_no = (e.Item as Telerik.Web.UI.GridDataItem)["po_no"].Text;
            string item = (e.Item as Telerik.Web.UI.GridDataItem)["Item1"].Text;
            string styleNo = (e.Item as Telerik.Web.UI.GridDataItem)["styleNo"].Text;
            string Deldate = (e.Item as Telerik.Web.UI.GridDataItem)["Del_Date"].Text;
            string Buyer = (e.Item as Telerik.Web.UI.GridDataItem)["vendor"].Text;
            string[] arrAccDate = new string[] { po_no, item, styleNo, Deldate, Buyer };
            Session["arrFabDate"] = arrAccDate;
            Session["AccOrFab"] = "Fab";
            RadWindowManager3.Windows[0].VisibleOnPageLoad = true;
        }


        if (e.CommandName == "IMG_Fabric")
        {
            List<PurchaseEntity> leGrpFab = new List<PurchaseEntity>();
            int rowindex = (e.Item as Telerik.Web.UI.GridDataItem).ItemIndex;
            string po_no = (e.Item as Telerik.Web.UI.GridDataItem)["po_no"].Text;
            string styleNo = (e.Item as Telerik.Web.UI.GridDataItem)["styleNo"].Text;
            string buyer = (e.Item as Telerik.Web.UI.GridDataItem)["buyer"].Text;
            string balance_qty = (e.Item as Telerik.Web.UI.GridDataItem)["balance_qty"].Text;
            string Item1 = (e.Item as Telerik.Web.UI.GridDataItem)["Item1"].Text;
            string vendor = (e.Item as Telerik.Web.UI.GridDataItem)["vendor"].Text;
            string Ordered_qty = (e.Item as Telerik.Web.UI.GridDataItem)["Ordered_qty"].Text;

            HiddenField HKey_Number = (HiddenField)e.Item.FindControl("HKey_Number");
            HiddenField HItemID = (HiddenField)e.Item.FindControl("HItemID");
            HiddenField HPrintID = (HiddenField)e.Item.FindControl("HPrintID");
            HiddenField HColorID = (HiddenField)e.Item.FindControl("HColorID");
            HiddenField HQualityID = (HiddenField)e.Item.FindControl("HQualityID");
            HiddenField HBuyerID = (HiddenField)e.Item.FindControl("HBuyerID");
            HiddenField HStyleID = (HiddenField)e.Item.FindControl("HStyleID");
            HiddenField HUOM = (HiddenField)e.Item.FindControl("HUOM");

            HiddenField HCompCode = (HiddenField)e.Item.FindControl("HCompCode");
            HiddenField HProcess = (HiddenField)e.Item.FindControl("HProcess");
            HiddenField HProcessWF = (HiddenField)e.Item.FindControl("HProcessWF");
            HiddenField HCompCode1 = (HiddenField)e.Item.FindControl("HCompCode");
            HiddenField HPO_Date = (HiddenField)e.Item.FindControl("HPO_Date");
            Label lbl_EndDt = (Label)e.Item.FindControl("lbl_EndDt");

            string Key_Number = HKey_Number.Value;
            string ItemID = HItemID.Value;
            string PrintID = HPrintID.Value;
            string ColorID = HColorID.Value;
            string QualityID = HQualityID.Value;
            string BuyerID = HBuyerID.Value;
            string StyleID = HStyleID.Value;
            string CompCode = HCompCode1.Value;
            string Process = HProcess.Value;
            string ProcessWF = HProcessWF.Value;
            string Punitid = HUOM.Value;
            string po_date = HPO_Date.Value;
            leGrpFab = leFab.FindAll(p => (p.po_no.Equals(po_no)));
            string ClickType = "Fab";

            string[] al = new string[] { ClickType, Key_Number, po_no, StyleID, ItemID, ColorID, QualityID, BuyerID, CompCode, Process, ProcessWF, PrintID, Ordered_qty, Punitid, po_date, Item1, lbl_EndDt.Text };
            Session["AllBreakup"] = al;
            //Session["leGrpAcc"] = leGrpFab;
            //Session["AccOrFab"] = "Fab";
            //Session["PONO"] = po_no;
            //Session["ItemName"] = Item1;
            RadWindowManager4.Windows[0].VisibleOnPageLoad = true;
        }
    }
    protected void BTN_Amend_Click(object sender, EventArgs e)
    {
        if (DDL_Type.SelectedItem.Text == "Accessory")
        {
            Session["AccOrFab"] = "Acc";
        }
        else
        {
            Session["AccOrFab"] = "Fab";
        }
        Session["pono"] = TXT_PONo.Text;
        RadWindowManager2.Windows[0].VisibleOnPageLoad = true;
    }
    protected void BTN_Excel_Click(object sender, ImageClickEventArgs e)
    {
        if (Request.QueryString["ID"].ToString() == "1")
        {
            exportEx();
        }
        else
        {
            exportExAcce();
        }
    }
    protected void GV_PODateReviseFab_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            Label DateLabel = (Label)e.Item.FindControl("lbl_StartDt");
            Label lbl_EndDt = (Label)e.Item.FindControl("lbl_EndDt");
            RadDatePicker lbl_StartDtedit = (RadDatePicker)e.Item.FindControl("lbl_StartDtedit");
            RadDatePicker lbl_EndDtedit = (RadDatePicker)e.Item.FindControl("lbl_EndDtedit");

            //string str = "Select count(po_no) FC from VW_Fab_Fetch4_NEW where po_no = '" + (e.Item as Telerik.Web.UI.GridDataItem)["po_no"].Text + "' and item = '" + (e.Item as Telerik.Web.UI.GridDataItem)["Item1"].Text + "' ";
            //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            //       CommandType.Text, str).Tables[0];

            //if (dt.Rows[0]["FC"].ToString() != "1")
            //    ((ImageButton)e.Item.FindControl("IMG_Group")).Visible = true;

            if (DateLabel.Text == "" || DateLabel.Text == null)
            {
                lbl_StartDtedit.Visible = true;
                DateLabel.Visible = false;
            }
            else
            {
                lbl_StartDtedit.Visible = false;
                DateLabel.Visible = true;
            }

            if (lbl_EndDt.Text == "" || lbl_EndDt.Text == null)
            {
                lbl_EndDtedit.Visible = true;
                lbl_EndDt.Visible = false;
            }
            else
            {
                lbl_EndDtedit.Visible = false;
                lbl_EndDt.Visible = true;
            }

            //if ((e.Item as Telerik.Web.UI.GridDataItem)["Import"].Text == "1")
            //{
            //    //e.Item as Telerik.Web.UI.GridDataItem)["Import"].Text="Imported";
            //    e.Item.Cells[9].Text = "Imported";


            //}
            //else if ((e.Item as Telerik.Web.UI.GridDataItem)["Import"].Text == "2")
            //{
            //    e.Item.Cells[9].Text = "Local";
            //}
        }



        //if (e.Item is GridCommandItem)
        //{
        //    getPermissions();
        //}
    }

    protected void GV_PODateRevise_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            Image IMG_Group = (Image)e.Item.FindControl("IMG_Group");
            Label lblStyleNO = (Label)e.Item.FindControl("lblStyleNO");
            Label lblPONumber = (Label)e.Item.FindControl("lblPONumber");
            Label lblItem = (Label)e.Item.FindControl("lblItem");
            //DataView dv;
            //dv = new DataView(dtStyle, "PO_nO='" + lblPONumber.Text + "' AND Item1='" + lblItem.Text + "' ", "", DataViewRowState.CurrentRows);
            //DataTable dt = dv.ToTable();
            //if (dt.Rows.Count > 1)
            //{
            //    string u = "";
            //    for (int i = 0; i < dt.Rows.Count; i++)
            //    {
            //        u = u + dt.Rows[0]["StyleNo"].ToString() + ",";
            //    }
            //    u = u.TrimEnd(',');
            //    lblStyleNO.Text = u;
            //    IMG_Group.Visible = true;
            //    lblStyleNO.Visible = false;
            //}
            //else
            //{
            //    lblStyleNO.Text = dt.Rows[0]["StyleNo"].ToString();
            //    IMG_Group.Visible = false;
            //    lblStyleNO.Visible = true;
            //}

            Label DateLabel = (Label)e.Item.FindControl("lbl_StartDt");
            Label lbl_EndDt = (Label)e.Item.FindControl("lbl_EndDt");
            RadDatePicker lbl_StartDtedit = (RadDatePicker)e.Item.FindControl("lbl_StartDtedit");
            RadDatePicker lbl_EndDtedit = (RadDatePicker)e.Item.FindControl("lbl_EndDtedit");



            string[] s = lblStyleNO.ToolTip.Split(',');
            if (s.Length > 1)
            {
                IMG_Group.Visible = true;
                lblStyleNO.Visible = false;
            }
            else
            {
                IMG_Group.Visible = false;
                lblStyleNO.Visible = true;
            }

            if (DateLabel.Text == "" || DateLabel.Text == null)
            {
                lbl_StartDtedit.Visible = true;
                DateLabel.Visible = false;
            }
            else
            {
                lbl_StartDtedit.Visible = false;
                DateLabel.Visible = true;
            }

            if (lbl_EndDt.Text == "" || lbl_EndDt.Text == null)
            {
                lbl_EndDtedit.Visible = true;
                lbl_EndDt.Visible = false;
            }
            else
            {
                lbl_EndDtedit.Visible = false;
                lbl_EndDt.Visible = true;
            }

        }
    }
    protected void GV_PODateRevise_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {

            GridDataItem itemS = (GridDataItem)e.Item;

            RadDatePicker lbl_StartDtedit = (RadDatePicker)itemS.FindControl("lbl_StartDtedit");
            RadDatePicker DP_RevStartDate = (RadDatePicker)itemS.FindControl("DP_RevStartDate");
            RadDatePicker lbl_EndDtedit = (RadDatePicker)itemS.FindControl("lbl_EndDtedit");
            RadDatePicker DP_ReviseDate = (RadDatePicker)itemS.FindControl("DP_ReviseDate");
            RadTextBox tbRemarks = (RadTextBox)itemS.FindControl("tbRemarks");
            TextBox TxtRate = (TextBox)itemS.FindControl("TxtRate");
            DropDownList DDLClosePO = (DropDownList)itemS.FindControl("DDLClosePO");
            TxtRate.Attributes.Add("onchange", " Chk_SelectAcc('" + itemS.ItemIndex + "')");
            lbl_StartDtedit.Attributes.Add("onchange", " Chk_SelectAcc('" + itemS.ItemIndex + "')");
            DP_RevStartDate.Attributes.Add("onchange", " Chk_SelectAcc('" + itemS.ItemIndex + "')");
            lbl_EndDtedit.Attributes.Add("onchange", " Chk_SelectAcc('" + itemS.ItemIndex + "')");
            DP_ReviseDate.Attributes.Add("onchange", " Chk_SelectAcc('" + itemS.ItemIndex + "')");
            tbRemarks.Attributes.Add("onchange", " Chk_SelectAcc('" + itemS.ItemIndex + "')");
            DDLClosePO.Attributes.Add("onchange", " Chk_SelectAcc('" + itemS.ItemIndex + "')");
        }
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
                Telerik.Web.UI.RadDatePicker _DPReviseDate = rw.FindControl("DP_ReviseDate") as Telerik.Web.UI.RadDatePicker;
                Telerik.Web.UI.RadDatePicker _DP_RevStartDate = rw.FindControl("DP_RevStartDate") as Telerik.Web.UI.RadDatePicker;
                Telerik.Web.UI.RadTextBox _tbRemarks = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRemarks");

                Telerik.Web.UI.RadDatePicker lbl_EndDtedit = rw.FindControl("lbl_EndDtedit") as Telerik.Web.UI.RadDatePicker;
                Telerik.Web.UI.RadDatePicker lbl_StartDtedit = rw.FindControl("lbl_StartDtedit") as Telerik.Web.UI.RadDatePicker;

                DropDownList DDLClosePO = (DropDownList)rw.FindControl("DDLClosePO");
                Label lbl_EndDt = (Label)rw.FindControl("lbl_EndDt");
                Label lbl_StartDt = (Label)rw.FindControl("lbl_StartDt");

                if ((Session["UserProfile"].ToString() == "ADMIN") || (Convert.ToBoolean(ViewState["PO_AdminReviseClose"].ToString()) == true))
                {
                    DateTime SDate = new DateTime();
                    DateTime EDate = new DateTime();
                    try
                    {
                        SDate = _DP_RevStartDate.SelectedDate.Value;
                    }
                    catch
                    {
                        SDate = Convert.ToDateTime("01-Jan-1910");
                    }

                    try
                    {
                        EDate = _DPReviseDate.SelectedDate.Value;
                    }
                    catch
                    {
                        EDate = Convert.ToDateTime("01-Jan-1910");
                    }


                    if (lbl_EndDt.Visible == true)
                        PURCHASE.ApproveReviseData(rw.Cells[4].Text, rw.Cells[3].Text, rw.Cells[7].Text, SDate, EDate, Convert.ToDateTime(lbl_StartDt.Text), Convert.ToDateTime(lbl_EndDt.Text), _tbRemarks.Text);
                    else
                        PURCHASE.ApproveReviseData(rw.Cells[4].Text, rw.Cells[3].Text, rw.Cells[7].Text, _DP_RevStartDate.SelectedDate.Value, _DPReviseDate.SelectedDate.Value, lbl_StartDtedit.SelectedDate.Value, lbl_EndDtedit.SelectedDate.Value, _tbRemarks.Text);

                    PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[4].Text, "po Acc Date Revise by Admin/ PO Admin");

                    PURCHASE.ClosePOITEM(rw.Cells[4].Text, rw.Cells[3].Text, rw.Cells[7].Text, DDLClosePO.SelectedValue);
                }
                else
                {
                    if (lbl_EndDt.Visible == true)
                        PURCHASE.ApproveReviseData(rw.Cells[4].Text, rw.Cells[3].Text, rw.Cells[7].Text, _DP_RevStartDate.SelectedDate.Value, _DPReviseDate.SelectedDate.Value, Convert.ToDateTime(lbl_StartDt.Text), Convert.ToDateTime(lbl_EndDt.Text), _tbRemarks.Text);
                    else
                        PURCHASE.ApproveReviseData(rw.Cells[4].Text, rw.Cells[3].Text, rw.Cells[7].Text, _DP_RevStartDate.SelectedDate.Value, _DPReviseDate.SelectedDate.Value, lbl_StartDtedit.SelectedDate.Value, lbl_EndDtedit.SelectedDate.Value, _tbRemarks.Text);

                    //PURCHASE.ApproveReviseData(rw.Cells[8].Text, rw.Cells[3].Text, rw.Cells[5].Text, rw.Cells[6].Text, _DP_RevStartDate.SelectedDate.Value, _DPReviseDate.SelectedDate.Value, _tbRemarks.Text);
                    PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[4].Text, "po Acc Date Revise by User");
                    //PURCHASE.InsertReviseDataApprovable(rw.Cells[8].Text, rw.Cells[3].Text, rw.Cells[5].Text, rw.Cells[6].Text, _DPReviseDate.SelectedDate.Value, _tbRemarks.Text, CB_Approval.SelectedItem.Text.ToString());
                    //PURCHASE.LogCollectionPO(Session["LoginName"].ToString(), rw.Cells[8].Text, "po Acc Date Revise send for Approval");
                    PURCHASE.ClosePOITEM(rw.Cells[4].Text, rw.Cells[3].Text, rw.Cells[7].Text, DDLClosePO.SelectedValue);
                }
            }
        }
        if (countUpdates > 0)
        {
            bindGrid(Session["CookieConnection"].ToString());
            getItemChange();
            if ((Session["UserProfile"].ToString() == "ADMIN") || (Convert.ToBoolean(ViewState["PO_AdminReviseClose"].ToString()) == true))
            {
                this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Date Revised ');", true);
            }
            else
            {
                this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Date Revised');", true);
            }

        }
    }
    protected void GV_PODateReviseFab_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {

            GridDataItem itemS = (GridDataItem)e.Item;

            RadDatePicker lbl_StartDtedit = (RadDatePicker)itemS.FindControl("lbl_StartDtedit");
            RadDatePicker DP_RevStartDate = (RadDatePicker)itemS.FindControl("DP_RevStartDate");
            RadDatePicker lbl_EndDtedit = (RadDatePicker)itemS.FindControl("lbl_EndDtedit");
            RadDatePicker DP_ReviseDate = (RadDatePicker)itemS.FindControl("DP_ReviseDate");
            RadTextBox tbRemarks = (RadTextBox)itemS.FindControl("tbRemarks");
            TextBox TxtRate = (TextBox)itemS.FindControl("TxtRate");
            ImageButton IMGFabFlow = (ImageButton)itemS.FindControl("IMGFabFlow");

            DropDownList DDLClosePO = (DropDownList)itemS.FindControl("DDLClosePO");

            TxtRate.Attributes.Add("onchange", " Chk_Select('" + itemS.ItemIndex + "')");
            lbl_StartDtedit.Attributes.Add("onchange", " Chk_Select('" + itemS.ItemIndex + "')");
            DP_RevStartDate.Attributes.Add("onchange", " Chk_Select('" + itemS.ItemIndex + "')");
            lbl_EndDtedit.Attributes.Add("onchange", " Chk_Select('" + itemS.ItemIndex + "')");
            DP_ReviseDate.Attributes.Add("onchange", " Chk_Select('" + itemS.ItemIndex + "')");
            tbRemarks.Attributes.Add("onchange", " Chk_Select('" + itemS.ItemIndex + "')");
            DDLClosePO.Attributes.Add("onchange", " Chk_Select('" + itemS.ItemIndex + "')");
            IMGFabFlow.Attributes.Add("OnClick", " Chk_Select('" + itemS.ItemIndex + "')");
        }
    }
    protected void GV_PODateReviseFab_DataBound(object sender, EventArgs e)
    {

    }
    public void export()
    {
        try
        {
            Response.Clear();
            Response.AddHeader("content-disposition", "attachment;filename=StyleCostPrint.xls");
            Response.Charset = "";
            Response.ContentType = "application/vnd.xls";
            System.IO.StringWriter stringWrite = new System.IO.StringWriter();
            System.Web.UI.HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);

            Page.Form.Controls.Add(DP_Date);
            Page.Form.Controls.Add(BTN_Excel);

            for (int i = 0; i < GV_PODateRevise.Items.Count; i++)
            {
                Page.Form.Controls.Add((Button)GV_PODateReviseFab.Items[i].FindControl("BTN_ReviseFab"));
                Page.Form.Controls.Add((Button)GV_PODateReviseFab.Items[i].FindControl("BTN_Close"));
                Page.Form.Controls.Add((CheckBox)GV_PODateReviseFab.Items[i].FindControl("CHK_HeadSelect"));
                Page.Form.Controls.Add((CheckBox)GV_PODateReviseFab.Items[i].FindControl("CHK_Select"));
                Page.Form.Controls.Add((GridCheckBoxColumnEditor)GV_PODateReviseFab.Items[i].FindControl("chk_Column"));
                Page.Form.Controls.Add((ImageButton)GV_PODateReviseFab.Items[i].FindControl("IMG_Group"));
                Page.Form.Controls.Add((DropDownList)GV_PODateReviseFab.Items[i].FindControl("DDLClosePO"));
                Page.Form.Controls.Add((RadDatePicker)GV_PODateReviseFab.Items[i].FindControl("lbl_StartDtedit"));
                Page.Form.Controls.Add((RadDatePicker)GV_PODateReviseFab.Items[i].FindControl("DP_RevStartDate"));
                Page.Form.Controls.Add((RadDatePicker)GV_PODateReviseFab.Items[i].FindControl("lbl_EndDtedit"));
                Page.Form.Controls.Add((RadDatePicker)GV_PODateReviseFab.Items[i].FindControl("DP_ReviseDate"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("HD_Expon"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("HD_EndOn"));
                Page.Form.Controls.Add((ImageButton)GV_PODateReviseFab.Items[i].FindControl("IMG_Date"));
                Page.Form.Controls.Add((ImageButton)GV_PODateReviseFab.Items[i].FindControl("IMGFabFlow"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("hkey_number"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("hitemid"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("hprintid"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("hcolorid"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("hqualityid"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("hbuyerid"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("hstyleid"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("huom"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("hcompcode"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("hprocess"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("hprocesswf"));
            }


            for (int i = 0; i < GV_PODateReviseFab.Items.Count; i++)
            {
                Page.Form.Controls.Add((ImageButton)GV_PODateReviseFab.Items[i].FindControl("IMG_Group"));
                Page.Form.Controls.Add((DropDownList)GV_PODateReviseFab.Items[i].FindControl("DDLClosePO"));
                Page.Form.Controls.Add((RadDatePicker)GV_PODateReviseFab.Items[i].FindControl("lbl_StartDtedit"));
                Page.Form.Controls.Add((RadDatePicker)GV_PODateReviseFab.Items[i].FindControl("DP_RevStartDate"));
                Page.Form.Controls.Add((RadDatePicker)GV_PODateReviseFab.Items[i].FindControl("lbl_EndDtedit"));
                Page.Form.Controls.Add((RadDatePicker)GV_PODateReviseFab.Items[i].FindControl("DP_ReviseDate"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("HD_Expon"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("HD_EndOn"));
                Page.Form.Controls.Add((ImageButton)GV_PODateReviseFab.Items[i].FindControl("IMG_Date"));
                Page.Form.Controls.Add((ImageButton)GV_PODateReviseFab.Items[i].FindControl("IMGFabFlow"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("hkey_number"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("hitemid"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("hprintid"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("hcolorid"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("hqualityid"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("hbuyerid"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("hstyleid"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("huom"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("hcompcode"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("hprocess"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("hprocesswf"));
                Page.Form.Controls.Add((HiddenField)GV_PODateReviseFab.Items[i].FindControl("hpo_date"));
            }

            //DivFab.RenderControl(htmlWrite);
            Response.Write(stringWrite.ToString());
            Response.End();

            //exporting = true;
            // GV_PODateReviseFab.Rebind();
            //GV_PODateReviseFab.MasterTableView.ExportToExcel();
        }
        catch
        {
        }
    }

    public void exportEx()
    {

        try
        {
            #region Get Datattable

            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand();
            cmd = new SqlCommand("BindPO_DateRevision_Fab_New_Group", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataTable dt = new DataTable();
            cmd.Parameters.AddWithValue("@CURRENTDATE", DP_Date.SelectedDate);
            cmd.Parameters.AddWithValue("@CompCode", Session["CookieConnection"]);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            con.Close();

            dt.Columns["delDateStr"].ColumnName = "Supplier StartDt";
            dt.Columns["Nu_delDateStr"].ColumnName = "Supplier EndDt ";
            dt.Columns["Rev_Del_Date"].ColumnName = "Rev.StartDt";
            dt.Columns["Rev_NuDel_Date"].ColumnName = "Rev.EndDt";
            dt.Columns["Buyer"].SetOrdinal(0);
            dt.Columns["PO_No"].SetOrdinal(1);
            dt.Columns["Po_date"].SetOrdinal(2);
            dt.Columns["Vendor"].SetOrdinal(3);
            dt.Columns["item"].SetOrdinal(4);
            dt.Columns["Process"].SetOrdinal(5);
            dt.Columns["ImportVal"].SetOrdinal(6);
            dt.Columns["ordered_qty"].SetOrdinal(7);
            dt.Columns["UOM"].SetOrdinal(8);
            dt.Columns["Balance_Qty"].SetOrdinal(9);
            dt.Columns.Remove("CompCode");
            dt.Columns.Remove("Import");
            dt.Columns.Remove("ItemID");
            dt.Columns.Remove("PrintID");
            dt.Columns.Remove("ColorID");
            dt.Columns.Remove("QualityID");
            dt.Columns.Remove("Remark");
            dt.Columns.Remove("PunitID");
            dt.Columns.Remove("ProcessWf");
            dt.Columns.Remove("Req_No");
            //dt.Columns.Remove("Merchandiser");
            dt.Columns.Remove("DaysDelayed");
            dt.Columns.Remove("delDate");
            dt.Columns.Remove("NuDel_date");

            #endregion

            //Create a dummy GridView

            GridView GridView1 = new GridView();
            GridView1.AllowPaging = false;
            GridView1.DataSource = dt;
            GridView1.DataBind();

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition",
             "attachment;filename=Fabric.xls");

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

    public void exportExAcce()
    {

        try
        {
            #region Get Datattable

            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand();
            cmd = new SqlCommand("AccessDB_New1", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataTable dt = new DataTable();

            cmd.Parameters.AddWithValue("@CURRENTDATE", DP_Date.SelectedDate);
            cmd.Parameters.AddWithValue("@CompCode", Session["CookieConnection"]);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            con.Close();

            dt.Columns["delDateStr"].ColumnName = "Supplier StartDt";
            dt.Columns["Nu_delDateStr"].ColumnName = "Supplier EndDt ";
            dt.Columns["Rev_Del_Date"].ColumnName = "Rev.StartDt";
            dt.Columns["Rev_NuDel_Date"].ColumnName = "Rev.EndDt";
            dt.Columns["Buyer"].SetOrdinal(0);
            dt.Columns["PO_No"].SetOrdinal(1);
            dt.Columns["Po_date"].SetOrdinal(2);
            // dt.Columns["Vendor"].SetOrdinal(3);
            // dt.Columns["item"].SetOrdinal(4);
            dt.Columns["Process"].SetOrdinal(5);
            dt.Columns["ImportValue"].SetOrdinal(6);
            dt.Columns["ordered_qty"].SetOrdinal(7);
            dt.Columns["UNITS1"].SetOrdinal(8);
            dt.Columns["Balance_Qty"].SetOrdinal(9);

            dt.Columns.Remove("CompCode");
            dt.Columns.Remove("Import");
            dt.Columns.Remove("ItemID");
            dt.Columns.Remove("BuyerID");
            dt.Columns.Remove("ColorID");
            //dt.Columns.Remove("StyleID");
            dt.Columns.Remove("Remark");
            dt.Columns.Remove("PunitID");
            // dt.Columns.Remove("ProcessWf");
            // dt.Columns.Remove("Req_No");
            //dt.Columns.Remove("Merchandiser");
            dt.Columns.Remove("DaysDelayed");
            dt.Columns.Remove("delDate");
            dt.Columns.Remove("NuDel_date");



            #endregion

            //Create a dummy GridView

            GridView GridView1 = new GridView();
            GridView1.AllowPaging = false;
            GridView1.DataSource = dt;
            GridView1.DataBind();

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition",
             "attachment;filename=Fabric.xls");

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



}
