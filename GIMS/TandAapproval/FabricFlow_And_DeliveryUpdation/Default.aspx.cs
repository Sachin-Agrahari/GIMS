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
using System.Globalization;


public partial class Purchase_Update_FabricFlow_And_DeliveryUpdation_Default : System.Web.UI.Page
{
    static List<PurchaseEntity> le = new List<PurchaseEntity>();
    static List<PurchaseEntity> leFab = new List<PurchaseEntity>();
    //string Req;
    DataTable dtStyle = new DataTable();
    GGWebService WService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            string Req = Request.QueryString["ID"];
            DP_Date.SelectedDate = DateTime.Now.AddMonths(6);

            if ((Session["CookieConnection"] != null) && (Session["LoginName"] != null))
            {
                ViewState["All"] = "N";
                ViewState["txt_Buyer"] = ViewState["txt_Buyer"] == null ? string.Empty : ViewState["txt_Buyer"];
                ViewState["txt_PONumber"] = Session["txt_PONumber"] == null ? string.Empty : Session["txt_PONumber"];
                ViewState["txt_PODate"] = ViewState["txt_PODate"] == null ? string.Empty : ViewState["txt_PODate"];
                ViewState["txt_Vendor"] = ViewState["txt_Vendor"] == null ? string.Empty : ViewState["txt_Vendor"];
                ViewState["txt_Style"] = ViewState["txt_Style"] == null ? string.Empty : ViewState["txt_Style"];
                ViewState["txt_Merch"] = ViewState["txt_Merch"] == null ? string.Empty : ViewState["txt_Merch"];
                ViewState["txt_PINo"] = ViewState["txt_PINo"] == null ? string.Empty : ViewState["txt_PINo"];

                DataTable dt = PURCHASE.GetPOAdminStatus(Convert.ToInt32(Session["UID"].ToString()));
                ViewState["PO_AdminReviseClose"] = dt.Rows[0]["PO_AdminReviseClose"].ToString();
                ViewState["po_revise"] = dt.Rows[0]["po_revise"].ToString();

                GV_PODateRevise.DataSource = string.Empty;
                GV_PODateRevise.DataBind();

                //BindGrid(Session["CookieConnection"].ToString());

            }
            else
                Response.Redirect("../Default.aspx");
        }
    }

    private void BindGrid(string compcode)
    {
        try
        {
            string str = "  sp_SelectFabFlow_DelUpdation2 '" + DP_Date.SelectedDate.Value.ToString("dd/MMM/yyyy") + "','" + compcode + "','" + Convert.ToInt32(Session["UID"].ToString()) + "','" + ViewState["txt_Buyer"].ToString().Trim() + "','" + ViewState["txt_PONumber"].ToString().Trim() + "','" + ViewState["txt_PODate"].ToString() + "','" + ViewState["txt_Vendor"].ToString().Trim() + "','" + ViewState["txt_Style"].ToString().Trim() + "'," + Request.QueryString["Import"].ToString() + ",'" + ViewState["All"].ToString() + "','" + ViewState["txt_Merch"].ToString() + "','" + ViewState["txt_PINo"].ToString() + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            ViewState["DtFab"] = dt;
            GV_PODateRevise.DataSource = dt;
            GV_PODateRevise.DataBind();
            ViewState["Sort"] = "desc";
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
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
                try
                {
                    GridHeaderItem headerItem = (GridHeaderItem)GV_PODateRevise.MasterTableView.GetItems(GridItemType.Header)[0];

                    CheckBox _chkbxHead = (CheckBox)headerItem.FindControl("CHK_HeadSelect");
                    if (_chkbxHead != null)
                    {
                        objScript.RegisterArrayDeclaration("arrChkHead", String.Concat("'", _chkbxHead.ClientID, "'"));
                    }
                }
                catch { }
            }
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
                ScriptManager.RegisterStartupScript(update2, GetType(), "Alert", "alert('PO Closed successfully.');", true);
                BindGrid(Session["CookieConnection"].ToString());


            }
        }
    }

    protected void GV_PODateRevise_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {



        //string str = "sp_SelectFabFlow_DelUpdation2 '" + DP_Date.SelectedDate.Value.ToString("dd/MMM/yyyy") + "','" + Session["CookieConnection"].ToString() + "','" + Convert.ToInt32(Session["UID"].ToString()) + "','" + ViewState["txt_Buyer"].ToString().Trim() + "','" + ViewState["txt_PONumber"].ToString().Trim() + "','" + ViewState["txt_PODate"].ToString() + "','" + ViewState["txt_Vendor"].ToString().Trim() + "','" + ViewState["txt_Style"].ToString().Trim() + "'," + Request.QueryString["Import"].ToString() + ",'" + ViewState["All"].ToString() + "','" + ViewState["txt_Merch"].ToString() + "','" + ViewState["txt_PINo"].ToString() + "'";
        // DataTable DT = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

        //  GV_PODateRevise.DataSource = DT;


    }

    protected void DP_Date_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
    {
        if (Session["CookieConnection"] != null)
        {
            BindGrid(Session["CookieConnection"].ToString());

        }
    }

    protected void BTN_Revise_Click1(object sender, EventArgs e)
    {
        int countUpdates = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_PODateRevise.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            TextBox TxtRate = (TextBox)rw.FindControl("TxtRate");
            DropDownList dd_RateCheck = (DropDownList)rw.FindControl("dd_RateCheck");
            if (_chkSelect.Checked && ((TxtRate.Text == "1" && dd_RateCheck.SelectedValue == "1") || TxtRate.Text != "1"))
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

                
                TextBox txtOldRate = (TextBox)rw.FindControl("txtOldRate");
                Label lbl_balance_qty = (Label)rw.FindControl("lbl_balance_qty");

                Label lbl_buyer = (Label)rw.FindControl("lbl_buyer");
                Label lbl_po_no = (Label)rw.FindControl("lbl_po_no");
                Label lbl_Item = (Label)rw.FindControl("lbl_Item");
                RadTextBox tbRemarks2 = (RadTextBox)rw.FindControl("tbRemarks2");
                HiddenField HCompCode = (HiddenField)rw.FindControl("HCompCode");
                RadTextBox tbPORemarks = (RadTextBox)rw.FindControl("tbPORemarks");
                Image IMG_Group2 = (Image)rw.FindControl("IMG_Group2");
                Image IMG_Group = (Image)rw.FindControl("IMG_Group");
                CheckBox ChkFocRateLock = (CheckBox)rw.FindControl("ChkFocRateLock");

                if (IMG_Group2.Visible == true)
                    txtOldRate.Text = "0";

                if (IMG_Group.Visible == true)
                    txtOldRate.Text = "0";

               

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

                #region sp_UpdateFabFlow_AND_DelUpdation
                string str = "";
                int Check = 1;
                if (DDLClosePO.SelectedValue == "Y")
                    Check = 2;
                if (lbl_EndDt.Visible == true)
                    str = "sp_UpdateFabFlow_AND_DelUpdation '" + lbl_po_no.Text + "','" + lbl_buyer.Text + "','" + lbl_Item.Text + "','" + SDate.ToString("dd/MMM/yyyy") + "','" + EDate.ToString("dd/MMM/yyyy") + "','" + lbl_StartDt.Text + "','" + lbl_EndDt.Text + "','" + _tbRemarks.Text.Replace("'", "") + "','" + Check + "','" + TxtRate.Text + "','" + lbl_balance_qty.Text + "','','" + IsSDate + "','" + IsEDate + "','" + tbRemarks2.Text.Replace("'", "") + "','" + tbPORemarks.Text.Replace("'", "") + "','" + HCompCode.Value + "','" + Convert.ToInt32(dd_RateCheck.SelectedValue) + "','" + txtOldRate.Text + "','" + (ChkFocRateLock.Checked == true ? "Y" : "N") + "'";
                else
                    str = "sp_UpdateFabFlow_AND_DelUpdation '" + lbl_po_no.Text + "','" + lbl_buyer.Text + "','" + lbl_Item.Text + "','" + SDate.ToString("dd/MMM/yyyy") + "','" + SDate.ToString("dd/MMM/yyyy") + "','" + lbl_StartDtedit.SelectedDate.Value.ToString("dd/MMM/yyyy") + "','" + lbl_EndDtedit.SelectedDate.Value.ToString("dd/MMM/yyyy") + "','" + _tbRemarks.Text.Replace("'", "") + "','" + Check + "','" + TxtRate.Text + "','" + lbl_balance_qty.Text + "','','" + IsSDate + "','" + IsEDate + "','" + tbRemarks2.Text.Replace("'", "") + "','" + tbPORemarks.Text.Replace("'", "") + "','" + HCompCode.Value + "','" + Convert.ToInt32(dd_RateCheck.SelectedValue) + "','" + txtOldRate.Text + "','" + (ChkFocRateLock.Checked == true ? "Y" : "N") + "'";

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


            ScriptManager.RegisterStartupScript(update2, GetType(), "Alert", "alert('Data Update Successfully.');", true);
            BindGrid(Session["CookieConnection"].ToString());

        }
    }

    public void exportEx()
    {

        try
        {
            #region Get Datattable

            DataTable dt = ((DataTable)ViewState["DtFab"]).Copy();

            dt.Columns["buyer"].SetOrdinal(0);
            dt.Columns["po_no"].SetOrdinal(1);
            dt.Columns["Po_date"].SetOrdinal(2);
            dt.Columns["vendor"].SetOrdinal(3);
            dt.Columns["Item1"].SetOrdinal(4);
            dt.Columns["Import"].SetOrdinal(5);
            dt.Columns["StyleNO"].SetOrdinal(6);
            dt.Columns["Approx"].SetOrdinal(7);
            dt.Columns["Rate"].SetOrdinal(8);
            dt.Columns["Currency"].SetOrdinal(9);
            dt.Columns["Ordered_qty"].SetOrdinal(10);
            dt.Columns["Totrecvd_qty"].SetOrdinal(11);
            dt.Columns["balance_qty"].SetOrdinal(12);
            dt.Columns["UOM"].SetOrdinal(13);
            dt.Columns["Sup_StartDate"].SetOrdinal(14);
            dt.Columns["Rev_StartDate"].SetOrdinal(15);
            dt.Columns["Sup_EndDate"].SetOrdinal(16);
            dt.Columns["Rev_EndDate"].SetOrdinal(17);
            dt.Columns["PoDateRevisionRemarks"].SetOrdinal(18);
            dt.Columns["Remark"].SetOrdinal(19);
            dt.Columns["Remark2"].SetOrdinal(20);

            dt.Columns["buyer"].ColumnName = "Buyer";
            dt.Columns["po_no"].ColumnName = "PO No.";
            dt.Columns["Po_date"].ColumnName = "PO Date";
            dt.Columns["vendor"].ColumnName = "Vendor";
            dt.Columns["Item1"].ColumnName = "Item";
            dt.Columns["Import"].ColumnName = "Imported";
            dt.Columns["StyleNO"].ColumnName = "Style No";
            dt.Columns["Approx"].ColumnName = "Approx Rate";
            //dt.Columns["Currency"].ColumnName = "";
            dt.Columns["Ordered_qty"].ColumnName = "Order Qty";
            dt.Columns["Totrecvd_qty"].ColumnName = "Rec Qty";
            dt.Columns["balance_qty"].ColumnName = "Balance Qty";
            dt.Columns["Sup_StartDate"].ColumnName = "Supplier Start Date";
            dt.Columns["Rev_StartDate"].ColumnName = "Revised Start Date";
            dt.Columns["Sup_EndDate"].ColumnName = "Supplier End Date";
            dt.Columns["Rev_EndDate"].ColumnName = "Revised End Date";
            dt.Columns["PoDateRevisionRemarks"].ColumnName = "Del. Date Comment(Itemwise)";
            dt.Columns["Remark"].ColumnName = "PO Remarks";
            dt.Columns["Remark2"].ColumnName = "Remarks(Itemwise)";

            int count = dt.Columns.Count - 1;

            for (int i = count; i > 20; i--)
            {
                dt.Columns.RemoveAt(count);
                count = count - 1;
            }


            #endregion

            //Create a dummy GridView

            GridView GridView1 = new GridView();
            GridView1.AllowPaging = false;
            GridView1.DataSource = dt;
            GridView1.DataBind();

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition",
             "attachment;filename=Accessory.xls");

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

    private string splitDate(string datetext)
    {
        string[] arrdate = datetext.Split('/');
        string dtFinal = arrdate[1] + "/" + arrdate[0] + "/" + arrdate[2];
        return dtFinal;
    }

    protected void BTN_Excel_Click(object sender, EventArgs e)
    {

        exportEx();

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

    protected void GV_PODateRevise_ItemDataBound1(object sender, GridItemEventArgs e)
    {
        #region GridHeaderItem
        try
        {
            if (e.Item is GridHeaderItem)
            {
                ImageButton imgbtn_Sort = ((ImageButton)e.Item.FindControl("imgbtn_Sort" + ViewState["imgbtn_Sort"]));
                if (ViewState["Sort"].ToString() == "asc")
                {
                    imgbtn_Sort.ImageUrl = "~/images/SortAsc2.png";
                }
                else
                {
                    imgbtn_Sort.ImageUrl = "~/images/SortDesc2.png";
                }
            }
        }
        catch
        {
        }
        #endregion

        #region GridCommandItem
        try
        {
            if (e.Item is GridCommandItem)
            {
                try
                {
                    ((TextBox)e.Item.FindControl("txt_Buyer")).Text = ViewState["txt_Buyer"].ToString();
                    ((TextBox)e.Item.FindControl("txt_PONumber")).Text = ViewState["txt_PONumber"].ToString();
                    ((TextBox)e.Item.FindControl("txt_PODate")).Text = ViewState["txt_PODate"].ToString();
                    ((TextBox)e.Item.FindControl("txt_Vendor")).Text = ViewState["txt_Vendor"].ToString();
                    ((TextBox)e.Item.FindControl("txt_Style")).Text = ViewState["txt_Style"].ToString();
                    ((TextBox)e.Item.FindControl("txt_Merchant")).Text = ViewState["txt_Merch"].ToString();
                    ((TextBox)e.Item.FindControl("txt_PINo")).Text = ViewState["txt_PINo"].ToString();
                }
                catch
                {
                }

            }
        }
        catch
        { }
        #endregion

        #region GridDataItem
        try
        {
            if (e.Item is GridDataItem)
            {
                DropDownList dd_RateCheck = null;
                TextBox TxtRate = (TextBox)e.Item.FindControl("TxtRate");
                try
                {
                    Label lbl_IsApproxRate = ((Label)e.Item.FindControl("lbl_IsApproxRate"));
                    dd_RateCheck = ((DropDownList)e.Item.FindControl("dd_RateCheck"));
                    dd_RateCheck.SelectedValue = lbl_IsApproxRate.Text.Trim();
                    TxtRate.Enabled = true;
                }
                catch
                {
                }
                try
                {
                    DropDownList DDLClosePO = (DropDownList)e.Item.FindControl("DDLClosePO");
                    Label lbl_IsClose = ((Label)e.Item.FindControl("lbl_IsClose"));


                    DDLClosePO.SelectedValue = lbl_IsClose.Text.Trim();
                    if (dd_RateCheck.SelectedValue.ToString() == "0")
                    {
                        dd_RateCheck.Enabled = false;
                        TxtRate.Enabled = false;
                    }
                    DataTable dt = new DataTable();
                    dt = WService.GetPermissions("FABRIC RATE_DELIVERY UPDATION", Session["LoginName"].ToString());

                    DataView Dv = dt.DefaultView;

                    Dv.RowFilter = " PermissionName = 'SPECIAL RATE UPDATION' ";
                    if (Dv.Count != 0 || dd_RateCheck.SelectedValue == "1")
                    {
                        dd_RateCheck.Enabled = true;
                        TxtRate.Enabled = true;
                    }
                    else
                    {
                        dd_RateCheck.Enabled = false;
                        TxtRate.Enabled = false;
                    }

                }
                catch
                {
                }

                Image IMG_Group = (Image)e.Item.FindControl("IMG_Group");
                Label lblStyleNO = (Label)e.Item.FindControl("lblStyleNO");
                Label lblPONumber = (Label)e.Item.FindControl("lblPONumber");
                Label lblItem = (Label)e.Item.FindControl("lblItem");

                Label DateLabel = (Label)e.Item.FindControl("lbl_StartDt");
                Label lbl_EndDt = (Label)e.Item.FindControl("lbl_EndDt");
                RadDatePicker lbl_StartDtedit = (RadDatePicker)e.Item.FindControl("lbl_StartDtedit");
                RadDatePicker lbl_EndDtedit = (RadDatePicker)e.Item.FindControl("lbl_EndDtedit");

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

                string[] p = lblStyleNO.ToolTip.Split(',');

                string str = "";
                for (int i = 0; i < p.Length; i++)
                {
                    if (i == 0)
                        str += p[i].ToString();
                    else
                    {
                        if (str.Split(',').Contains(p[i].ToString()) == false)
                        {
                            str += "," + p[i].ToString();
                        }
                    }
                }
                string[] s = str.Split(',');
                lblStyleNO.ToolTip = str;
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

                //=============================================
                Image IMG_Group2 = (Image)e.Item.FindControl("IMG_Group2");
                Label lbl_Item = (Label)e.Item.FindControl("lbl_Item");





                string[] q = lbl_Item.ToolTip.Split(',');
                if (q.Length > 1)
                {
                    IMG_Group2.Visible = true;
                    lbl_Item.Visible = false;

                    //Label lbl_Remark2 = (Label)e.Item.FindControl("lbl_Remark2");
                    //Label LblRemks = (Label)e.Item.FindControl("LblRemks");
                    //Label lbl_DelDateCmnt = (Label)e.Item.FindControl("lbl_DelDateCmnt");
                    //DropDownList DDLClosePO = (DropDownList)e.Item.FindControl("DDLClosePO");

                    //TextBox TxtRate = (TextBox)e.Item.FindControl("TxtRate");
                    //Label lbl_Currency = (Label)e.Item.FindControl("lbl_Currency");
                    //Label lbl_StartDt = (Label)e.Item.FindControl("lbl_StartDt");
                    ImageButton IMGFabFlow = (ImageButton)e.Item.FindControl("IMGFabFlow");
                    ////Label lbl_EndDt = (Label)e.Item.FindControl("lbl_EndDt");

                    //lbl_Remark2.Visible = false;
                    //LblRemks.Visible = false;
                    //lbl_DelDateCmnt.Visible = false;
                    //DP_RevStartDate.Visible = false;
                    //DP_ReviseDate.Visible = false;
                    //DDLClosePO.Visible = false;
                    //lbl_StartDt.Visible = false;
                    //lbl_EndDt.Visible = false;
                    ////TxtRate.Text = "";
                    //TxtRate.Visible = false;
                    //lbl_Currency.Visible = false;
                    //dd_RateCheck.Visible = false;
                    ////dd_RateCheck.Items.Clear();
                    ////DDLClosePO.Items.Clear();
                    IMGFabFlow.Visible = false;

                }
                else
                {
                    IMG_Group2.Visible = false;
                    lbl_Item.Visible = true;
                }
                if (IMG_Group2.Visible == true)
                    TxtRate.Enabled = false;
                if (IMG_Group.Visible == true)
                    TxtRate.Enabled = false;
            }
        }
        catch
        {
        }
        #endregion
    }

    protected void btn_Search_Click(object sender, EventArgs e)
    {
        try
        {
            Button btn_Search = (Button)sender;
            GridCommandItem cmdItem = (GridCommandItem)btn_Search.NamingContainer;
            ViewState["txt_Buyer"] = ((TextBox)cmdItem.FindControl("txt_Buyer")).Text;
            ViewState["txt_PONumber"] = ((TextBox)cmdItem.FindControl("txt_PONumber")).Text;

            if (ViewState["txt_PONumber"].ToString() == "")
                Session["txt_PONumber"] = null;
            else
                Session["txt_PONumber"] = ViewState["txt_PONumber"];
            ViewState["txt_PODate"] = ((TextBox)cmdItem.FindControl("txt_PODate")).Text;
            ViewState["txt_Vendor"] = ((TextBox)cmdItem.FindControl("txt_Vendor")).Text;
            ViewState["txt_Style"] = ((TextBox)cmdItem.FindControl("txt_Style")).Text;
            ViewState["txt_Merch"] = ((TextBox)cmdItem.FindControl("txt_Merchant")).Text;
            ViewState["txt_PINo"] = ((TextBox)cmdItem.FindControl("txt_PINo")).Text;
            ViewState["All"] = ((ViewState["txt_PONumber"].ToString().Trim() != "") ? "" : "N");
            BindGrid(Session["CookieConnection"].ToString());



        }
        catch
        {

        }

    }

    protected void GV_PODateRevise_ItemCommand(object source, GridCommandEventArgs e)
    {
        try
        {


            if (e.CommandName == "IMG_Group2")
            {
                if (e.Item is GridDataItem)
                {
                    int rowindex = (e.Item as Telerik.Web.UI.GridDataItem).ItemIndex;
                    string po_no = ((Label)e.Item.FindControl("lbl_po_no")).Text;
                    string POCloseStatus = ((Label)e.Item.FindControl("lbl_IsClose")).Text;

                    Session["Po_No"] = po_no;
                    Session["All"] = POCloseStatus;
                    RadWindowManager1.Windows[0].VisibleOnPageLoad = true;
                }
            }
            else if (e.CommandName == "IMG_Fabric")
            {
                if (e.Item is GridDataItem)
                {
                    int rowindex = e.Item.ItemIndex;
                    string po_no = ((Label)e.Item.FindControl("lbl_po_no")).Text;
                    string Item1 = ((Label)e.Item.FindControl("lbl_Item")).Text;
                    string styleNo = ((Label)e.Item.FindControl("lblStyleNO")).Text;
                    string balance_qty = ((Label)e.Item.FindControl("lbl_balance_qty")).Text;
                    string Ordered_qty = ((Label)e.Item.FindControl("LblOrdered_qty")).Text;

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

                    string[] strstyle = ((Label)e.Item.FindControl("lblStyleNO")).ToolTip.Split(',');
                    if (strstyle.Length > 1)
                    {
                        string[] al = new string[] { Key_Number, po_no, Session["CookieConnection"].ToString(), BuyerID, StyleID, ItemID, PrintID, ColorID, QualityID, Process, ProcessWF, Punitid, lbl_EndDt.Text, Item1, Ordered_qty, balance_qty };
                        Session["AllBreakup"] = al;

                        string Item = ((Label)e.Item.FindControl("lbl_Item")).Text;

                        string str = "sp_SelectStyleGroup_Fabric '" + DP_Date.SelectedDate.Value.ToString("dd/MMM/yyyy") + "','" + Session["CookieConnection"].ToString() + "','" + po_no + "','" + Item + "'";
                        DataTable DT = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

                        Session["StyleGroupDetail"] = DT;
                        RadWindowManager1.Windows[0].VisibleOnPageLoad = true;
                    }
                    else
                    {
                        string[] al = new string[] { Key_Number, po_no, Session["CookieConnection"].ToString(), BuyerID, StyleID, ItemID, PrintID, ColorID, QualityID, Process, ProcessWF, Punitid, lbl_EndDt.Text, Item1, Ordered_qty, balance_qty };
                        Session["AllBreakup"] = al;
                        RadWindowManager4.Windows[0].VisibleOnPageLoad = true;
                    }
                }
            }
        }
        catch
        {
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

            RadTextBox tbRemarks2 = (RadTextBox)itemS.FindControl("tbRemarks2");
            RadTextBox tbPORemarks = (RadTextBox)itemS.FindControl("tbPORemarks");
            DropDownList dd_RateCheck = (DropDownList)itemS.FindControl("dd_RateCheck");
            CheckBox ChkFocRateLock = (CheckBox)itemS.FindControl("ChkFocRateLock");

            tbRemarks2.Attributes.Add("onchange", " Chk_SelectAcc('" + itemS.ItemIndex + "')");
            tbPORemarks.Attributes.Add("onchange", " Chk_SelectAcc('" + itemS.ItemIndex + "')");
            dd_RateCheck.Attributes.Add("onchange", " Chk_SelectAcc('" + itemS.ItemIndex + "')");

            TxtRate.Attributes.Add("onchange", " Chk_SelectAcc('" + itemS.ItemIndex + "')");
            lbl_StartDtedit.Attributes.Add("onchange", " Chk_SelectAcc('" + itemS.ItemIndex + "')");
            DP_RevStartDate.Attributes.Add("onchange", " Chk_SelectAcc('" + itemS.ItemIndex + "')");
            lbl_EndDtedit.Attributes.Add("onchange", " Chk_SelectAcc('" + itemS.ItemIndex + "')");
            DP_ReviseDate.Attributes.Add("onchange", " Chk_SelectAcc('" + itemS.ItemIndex + "')");
            tbRemarks.Attributes.Add("onchange", " Chk_SelectAcc('" + itemS.ItemIndex + "')");
            DDLClosePO.Attributes.Add("onchange", " Chk_SelectAcc('" + itemS.ItemIndex + "')");
           
            ChkFocRateLock.Attributes.Add("onchange", " Chk_FOCRate('" + itemS.ItemIndex + "')");
        }
    }

    protected void btn_Refress_Click(object sender, EventArgs e)
    {
        ViewState["All"] = "N";
        ViewState["Sort"] = "desc";
        ViewState["txt_Buyer"] = string.Empty;
        ViewState["txt_PONumber"] = string.Empty;
        ViewState["txt_PODate"] = string.Empty;
        ViewState["txt_Vendor"] = string.Empty;
        ViewState["txt_Style"] = string.Empty;
        //  BindGrid(Session["CookieConnection"].ToString());
    }

    protected void imgbtn_Sort_Click(object sender, ImageClickEventArgs e)
    {
        ImageButton imgbtn_Sort = (ImageButton)sender;
        ViewState["imgbtn_Sort"] = imgbtn_Sort.CommandArgument.ToString();
        DataView dv;
        dv = new DataView((DataTable)ViewState["DtFab"], "", "" + imgbtn_Sort.CommandArgument.ToString() + " " + ViewState["Sort"] + "", DataViewRowState.CurrentRows);
        if (ViewState["Sort"].ToString() == "desc")
            ViewState["Sort"] = "asc";
        else
            ViewState["Sort"] = "desc";
        GV_PODateRevise.DataSource = dv;
        GV_PODateRevise.DataBind();

    }

    //protected void DDLClosePO_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    DropDownList DDLClosePO = (DropDownList)sender;
    //    GridDataItem gvItem = (GridDataItem)DDLClosePO.NamingContainer;
    //    Image IMG_Group2 = (Image)gvItem.FindControl("IMG_Group2");
    //    if (DDLClosePO.SelectedValue == "Y" && IMG_Group2.Visible == true)
    //    {


    //        Label lbl_PO_No = (Label)gvItem.FindControl("lbl_po_no");
    //        DropDownList dd_RateCheck = (DropDownList)gvItem.FindControl("dd_RateCheck");
    //        TextBox TxtRate = (TextBox)gvItem.FindControl("TxtRate");
    //        RadDatePicker rdp_RevStartDate = (RadDatePicker)gvItem.FindControl("DP_RevStartDate");
    //        RadDatePicker rdp_RevEndDate = (RadDatePicker)gvItem.FindControl("DP_ReviseDate");
    //        RadTextBox tbRemarks = (RadTextBox)gvItem.FindControl("tbRemarks");
    //        RadTextBox tbPORemarks = (RadTextBox)gvItem.FindControl("tbPORemarks");
    //        RadTextBox tbRemarks2 = (RadTextBox)gvItem.FindControl("tbRemarks2");

    //        Session["Po_No"] = lbl_PO_No.Text.Trim();
    //        Session["ApproxRate"] = dd_RateCheck.SelectedValue;
    //        Session["Rate"] = TxtRate.Text;
    //        if (rdp_RevStartDate.SelectedDate != null)
    //            Session["RevSDate"] = rdp_RevStartDate.SelectedDate.ToString();
    //        else
    //            Session["RevSDate"] = "";
    //        if (rdp_RevEndDate.SelectedDate != null)
    //            Session["RevEDate"] = rdp_RevEndDate.SelectedDate.ToString();
    //        else
    //            Session["RevEDate"] = "";
    //        Session["DelDateCmnt"] = tbRemarks.Text;
    //        Session["PORemarks"] = tbPORemarks.Text;
    //        Session["Remarks"] = tbRemarks2.Text;
    //        RadWindowManager1.Windows[0].VisibleOnPageLoad = true;
    //    }

    //}
}