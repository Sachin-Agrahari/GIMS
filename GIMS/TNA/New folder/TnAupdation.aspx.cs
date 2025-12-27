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
using Telerik.Web.UI;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Telerik.Web.UI.Grid;
using AjaxControlToolkit;
using System.Globalization;

public partial class TandAapproval_TnAupdation : System.Web.UI.Page
{
    public string strchkFilteration;

    string strChkStatusDate = "";
    private DateTime HeadTargetDate
    {
        get
        {
            return ViewState["_HeadTargetDate"] != null ? (DateTime)ViewState["_HeadTargetDate"] : DateTime.Now;
        }
        set
        {
            ViewState["_HeadTargetDate"] = value;
        }
    }
    static List<TandAentity> le = new List<TandAentity>();
    GGWebService WService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            hdnfilterType.Value = "pending";
            if (Session["TNAType"] != null)
                hdnfilterType.Value = Session["TNAType"].ToString().ToLower();

            if (hdnfilterType.Value == "delayed")
                hdnfilterType.Value = "pending";

            txtChallanDt.Text = DateTime.Now.ToString("dd-MMM-yyyy");

            getPermissions();
            fillColorName();
            ViewState["OrderType"] = "BO";
            bindGrid(DateTime.Now, hdnfilterType.Value);


            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, "Select ID,name from Pty_mt where sample_Flag =1 ").Tables[0];
            ddlPartyName.DataSource = dt;
            ddlPartyName.DataTextField = "name";
            ddlPartyName.DataValueField = "id";
            ddlPartyName.DataBind();

            if (Session["UserProfile"].ToString().ToUpper().Trim() == "ADMIN")
            {
                GV_TandA.MasterTableView.Columns[6].HeaderText = "Responsible";
            }
            //    WithoutbindGrid(DateTime.Now, "pending");

            //GV_TandA.MasterTableView.FilterExpression = "([UserName] LIKE \'%%\') ";
            //GridColumn column1 = GV_TandA.MasterTableView.GetColumnSafe("UserName");
            //    column1.CurrentFilterFunction = GridKnownFunction.Contains;
            //    column1.CurrentFilterValue = " ";
            //    GV_TandA.MasterTableView.Rebind();

            if (Session["Style"] != null && Session["Style"].ToString() != "N")
            {
                GV_TandA.MasterTableView.FilterExpression = "([STYLENO] LIKE \'%" + Session["Style"] + "%\') ";
                GridColumn column = GV_TandA.MasterTableView.GetColumnSafe("STYLENO");
                column.CurrentFilterFunction = GridKnownFunction.Contains;
                column.CurrentFilterValue = Session["Style"].ToString();
                Session["Style"] = "N";
            }


            if (Session["Brand"] != null && Session["Brand"].ToString() != "N")
            {
                GV_TandA.MasterTableView.FilterExpression = "([Brand] LIKE \'%" + Session["Brand"] + "%\') ";
                GridColumn column = GV_TandA.MasterTableView.GetColumnSafe("Brand");
                column.CurrentFilterFunction = GridKnownFunction.Contains;
                column.CurrentFilterValue = Session["Brand"].ToString();
                Session["Brand"] = "N";
            }


            if (Session["Buyer"] != null && Session["Buyer"].ToString() != "N")
            {
                GV_TandA.MasterTableView.FilterExpression = "([Name] LIKE \'%" + Session["Buyer"] + "%\') ";
                GridColumn Bcolumn = GV_TandA.MasterTableView.GetColumnSafe("Name");
                Bcolumn.CurrentFilterFunction = GridKnownFunction.Contains;
                Bcolumn.CurrentFilterValue = Session["Buyer"].ToString();
                Session["Buyer"] = "N";
            }

            GV_TandA.MasterTableView.Rebind();

            //DataTable DTN = CommonFunction.GetAuthorityTNA(Session["LoginName"].ToString(), Page.Request.AppRelativeCurrentExecutionFilePath.Remove(0, 2).ToString());
            //if (DTN.Rows.Count > 0)
            //{
            //    // GridItem cmdItem = RadGrid1.MasterTableView.GetItems(GridItemType.CommandItem)[0];
            //    if (DTN.Rows[0][0].ToString() == "0")
            //    {
            //        foreach (GridCommandItem cmdItem in GV_TandA.MasterTableView.GetItems(GridItemType.CommandItem))
            //        {
            //            ((Button)cmdItem.FindControl("BTN_Completion")).Visible = false;
            //            ((Button)cmdItem.FindControl("BTN_ExpectedCloser")).Visible = false;
            //        }

            //    }
            //    else
            //    {
            //        foreach (GridCommandItem cmdItem in GV_TandA.MasterTableView.GetItems(GridItemType.CommandItem))
            //        {
            //            ((Button)cmdItem.FindControl("BTN_Completion")).Visible = true;
            //            ((Button)cmdItem.FindControl("BTN_ExpectedCloser")).Visible = true;
            //        }
            //        //  ((Button)cmdItem.FindControl("BTN_Completion")).Visible = true;
            //        //  ((Button)cmdItem.FindControl("BTN_ExpectedCloser")).Visible = true;
            //    }
            //}



            //if (Session["KeyNo"] != null && Session["KeyNo"] != "N")
            //{
            //    GV_TandA.MasterTableView.FilterExpression = "([KeyNo] LIKE \'%" + Session["KeyNo"] + "%\') ";
            //    GridColumn column = GV_TandA.MasterTableView.GetColumnSafe("KeyNo");
            //    column.CurrentFilterFunction = GridKnownFunction.Contains;
            //    column.CurrentFilterValue = Session["KeyNo"].ToString();
            //    GV_TandA.MasterTableView.Rebind();
            //    Session["KeyNo"] = "N";
            //}



            //Telerik.Web.UI.GridItem cmdItem = GV_TandA.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.CommandItem)[0];
            //ImageButton btnAll = cmdItem.FindControl("btnAll") as ImageButton;
            //ImageButton btnComp = cmdItem.FindControl("btnComp") as ImageButton;
            //ImageButton btnPen = cmdItem.FindControl("btnPen") as ImageButton;
            //btnAll.ImageUrl = "~/TandAapproval/images/all-hover.png";
            //btnComp.ImageUrl = "~/TandAapproval/images/completed.png";
            //btnPen.ImageUrl = "~/TandAapproval/images/pending.png";

            SetPermision();


            ChallanNo();
        }

    }

    private void fillColorName()
    {
        //DataTable dt = GetColorName();
        //if (dt.Rows.Count > 0)
        //{
        //    colorRed.Text = dt.Rows[0]["Red_Text"].ToString();
        //    colorGreen.Text = dt.Rows[0]["Green_Text"].ToString();
        //    colorBlue.Text = dt.Rows[0]["Blue_Text"].ToString();
        //}
    }

    private void getPermissions()
    {
        //DataTable dt = CommonFunction.GetAuthority(Session["LoginName"].ToString(), Page.Request.AppRelativeCurrentExecutionFilePath.Remove(0, 2).ToString());
        //if (dt.Rows.Count > 0)
        //{
        //    if (Convert.ToBoolean(dt.Rows[0].ItemArray[0].ToString().ToUpper() == "FALSE") || (dt.Rows[0].ItemArray[0].ToString() == ""))
        //    {
        //        Response.Redirect("../errorpage.aspx");
        //    }
        //}
        //else
        //{
        //    Response.Redirect("../errorpage.aspx");
        //}
    }

    protected override void OnPreRender(EventArgs e)
    {
        base.OnPreRender(e);
        ClientScriptManager objScript = Page.ClientScript;

        //hdnTotalRecords.Value = "0";
        int count = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_TandA.MasterTableView.Items)
        {
            ++count;
            Telerik.Web.UI.RadTextBox _tbClosureRemark = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbClosureRemark");
            Telerik.Web.UI.RadTextBox _tbStatusRemark = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRemarks");
            //Telerik.Web.UI.RadDatePicker _DP_StatusDate = rw.FindControl("DP_StatusDate") as Telerik.Web.UI.RadDatePicker;
            Telerik.Web.UI.RadDatePicker _DP_TargetDate = rw.FindControl("DP_TargetDate") as Telerik.Web.UI.RadDatePicker;
            Telerik.Web.UI.RadDatePicker DP_ExpCloserDt = rw.FindControl("DP_ExpCloserDt") as Telerik.Web.UI.RadDatePicker;

            CheckBox _chSelect = rw.FindControl("CHK_Select") as CheckBox;
            Label _LBLClosureDT = rw.FindControl("lbl_ClosureDT") as Label;
            Label _LBLStatusDtAllowed = rw.FindControl("lbl_StatusDtAllowed") as Label;
            HiddenField _HDstatus = rw.FindControl("HD_Status") as HiddenField;
            HiddenField _HD_Fit_Lock = rw.FindControl("HD_Fit_Lock") as HiddenField;

            HiddenField _HDDependAct = rw.FindControl("HDDependAct") as HiddenField;

            DropDownList _ddlStatus = rw.FindControl("DDL_Status") as DropDownList;
            objScript.RegisterArrayDeclaration("arrChk", String.Concat("'", _chSelect.ClientID, "'"));
            objScript.RegisterArrayDeclaration("arrClosureRemark", String.Concat("'", _tbClosureRemark.ClientID, "'"));
            objScript.RegisterArrayDeclaration("arrStatusRemark", String.Concat("'", _tbStatusRemark.ClientID, "'"));

            //objScript.RegisterArrayDeclaration("arrStatusDt", String.Concat("'", _DP_StatusDate.ClientID, "'"));
            objScript.RegisterArrayDeclaration("arrTargetDt", String.Concat("'", _DP_TargetDate.ClientID, "'"));
            objScript.RegisterArrayDeclaration("arrClosureDt", String.Concat("'", _LBLClosureDT.ClientID, "'"));
            objScript.RegisterArrayDeclaration("arrStatus", String.Concat("'", _HDstatus.ClientID, "'"));
            objScript.RegisterArrayDeclaration("arrSelectedStatus", String.Concat("'", _ddlStatus.ClientID, "'"));
            objScript.RegisterArrayDeclaration("arrCurrentDate", String.Concat("'", DateTime.Now.Date, "'"));
            objScript.RegisterArrayDeclaration("arrStatusDtAllowed", String.Concat("'", _LBLStatusDtAllowed.ClientID, "'"));
            objScript.RegisterArrayDeclaration("arr_HD_Fit_Lock", String.Concat("'", _HD_Fit_Lock.ClientID, "'"));

            objScript.RegisterArrayDeclaration("arrExpCloserDt", String.Concat("'", DP_ExpCloserDt.ClientID, "'"));
            objScript.RegisterArrayDeclaration("arrHDDependAct", String.Concat("'", _HDDependAct.ClientID, "'"));
        }
        hdn12345.Value = count.ToString();


        //=====================================================================================================


        //if (GV_TandA.MasterTableView.Items.Count > 0)
        //{
        //    Telerik.Web.UI.GridItem cmdItem = GV_TandA.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.CommandItem)[0];
        //    Telerik.Web.UI.RadDatePicker _DP_HDate = cmdItem.FindControl("DP_HDate") as Telerik.Web.UI.RadDatePicker;
        //    if ((_DP_HDate != null) && (_DP_HDate.SelectedDate.Value.ToString() != ""))
        //    {
        //        HeadTargetDate = _DP_HDate.SelectedDate.Value;
        //    }
        //}
    }

    protected void DP_HDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
    {
        Telerik.Web.UI.GridItem cmdItem = GV_TandA.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.CommandItem)[0];
        Telerik.Web.UI.RadDatePicker _DP_HDate = cmdItem.FindControl("DP_HDate") as Telerik.Web.UI.RadDatePicker;
        if ((_DP_HDate != null) && (_DP_HDate.SelectedDate.Value.ToString() != ""))
        {
            HeadTargetDate = _DP_HDate.SelectedDate.Value;

            bindGrid(HeadTargetDate, "all");

            //Telerik.Web.UI.GridItem cmdItem1 = GV_TandA.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.CommandItem)[0];
            //ImageButton btnAll = cmdItem1.FindControl("btnAll") as ImageButton;
            //ImageButton btnComp = cmdItem1.FindControl("btnComp") as ImageButton;
            //ImageButton btnPen = cmdItem1.FindControl("btnPen") as ImageButton;
            //btnAll.ImageUrl = "~/TandAapproval/images/all-hover.png";
            //btnComp.ImageUrl = "~/TandAapproval/images/completed.png";
            //btnPen.ImageUrl = "~/TandAapproval/images/pending.png";
            //hdnfilterType.Value = "all";
        }
    }
    //protected void OnAjaxUpdate(object sender, Telerik.Web.UI.ToolTipUpdateEventArgs args)
    //{
    //    this.UpdateToolTip(args.Value, args.UpdatePanel);
    //}
    //public void UpdateToolTip(string elementID, UpdatePanel panel)
    //{
    //    Control ctrl = Page.LoadControl("logDetails.ascx");
    //    panel.ContentTemplateContainer.Controls.Add(ctrl);
    //    TEST.logDetails details = (TEST.logDetails)ctrl;
    //    details.logID = Convert.ToInt32(elementID);

    //}

    private void bindGrid(DateTime bindDate, string FilterType)
    {
        //try
        //{
            int ShippedValue = 0;
            if (DDL_shipped.SelectedValue == "Unshipped")
            {
                ShippedValue = 0;
            }
            else
            {
                ShippedValue = 1;
            }

            if (ViewState["OrderType"].ToString() == "SO")
            {
                ShippedValue = 3;
            }

            List<TandAentity> leDuedata = new List<TandAentity>();
            if (Session["UserProfile"].ToString().Trim() == "ADMIN")
            {
                if (FilterType == "all")
                {
                    le = TimeNAction.Bind_T_AND_A_REPORT_FOR_ADMIN_LOGIN(bindDate, Session["CookieConnection"].ToString(), Convert.ToInt32(Session["UID"].ToString()), ShippedValue, 3);
                }
                else if (FilterType.ToLower() == "completed")
                {
                    le = Bind_T_AND_A_REPORT_FOR_ADMIN_LOGIN_Completed(bindDate, Session["CookieConnection"].ToString(), Convert.ToInt32(Session["UID"].ToString()), ShippedValue, 2);
                }
                else if (FilterType.ToLower() == "pending")
                {
                    le = Bind_T_AND_A_REPORT_FOR_ADMIN_LOGIN_Pending(bindDate, Session["CookieConnection"].ToString(), Convert.ToInt32(Session["UID"].ToString()), ShippedValue, 0);
                }
                else if (FilterType == "due")
                {
                    ViewState["DueDate"] = bindDate;
                    leDuedata = Bind_T_AND_A_REPORT_FOR_ADMIN_LOGIN_Due(bindDate, Session["CookieConnection"].ToString(), Convert.ToInt32(Session["UID"].ToString()), ShippedValue, 1);

                    //le = (from p in leDuedata
                    //      where ((Convert.ToDateTime(p.TargetDate.Date) <= Convert.ToDateTime(bindDate.Date) && (Convert.ToDateTime(p.Ex_Closure_dt.Date) == Convert.ToDateTime(null))
                    //      || Convert.ToDateTime(p.Ex_Closure_dt.Date) == Convert.ToDateTime(bindDate.Date)))
                    //      select new TandAentity { act_name = p.act_name, APDRemark = p.APDRemark, ClosureRemark = p.ClosureRemark, countTNA = p.countTNA, daysDelayed = p.daysDelayed, DaysDelayedStr = p.DaysDelayedStr, EDP_NUMBER = p.EDP_NUMBER, ID = p.ID, Name = p.Name, OrderDate = p.OrderDate, PCD = p.PCD, PCDString = p.PCDString, PONo = p.PONo, PreviousStatus = p.PreviousStatus, Quantity = p.Quantity, RecommendedDate = p.RecommendedDate, Remarks = p.Remarks, RevisedDate = p.RevisedDate, SID = p.SID, Status = p.Status, STATUS_NAME = p.STATUS_NAME, Status_Remark = p.Status_Remark, statusDateRevised = p.statusDateRevised, StatusDtAllowed = p.StatusDtAllowed, StatusShipped = p.StatusShipped, styleNo = p.styleNo, TargetDate = p.TargetDate, TargetDateString = p.TargetDateString, user_nm = p.user_nm, UserName = p.UserName, Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt), KeyNo = p.KeyNo, Brand = p.Brand, Color = p.Color }).ToList();

                    le = (from p in leDuedata
                          where ((Convert.ToDateTime(p.TargetDate.Date) <= Convert.ToDateTime(bindDate.Date)))
                          select new TandAentity { act_name = p.act_name, APDRemark = p.APDRemark, ClosureRemark = p.ClosureRemark, countTNA = p.countTNA, daysDelayed = p.daysDelayed, DaysDelayedStr = p.DaysDelayedStr, EDP_NUMBER = p.EDP_NUMBER, ID = p.ID, Name = p.Name, OrderDate = p.OrderDate, PCD = p.PCD, PCDString = p.PCDString, PONo = p.PONo, PreviousStatus = p.PreviousStatus, Quantity = p.Quantity, RecommendedDate = p.RecommendedDate, Remarks = p.Remarks, RevisedDate = p.RevisedDate, SID = p.SID, Status = p.Status, STATUS_NAME = p.STATUS_NAME, Status_Remark = p.Status_Remark, statusDateRevised = p.statusDateRevised, StatusDtAllowed = p.StatusDtAllowed, StatusShipped = p.StatusShipped, styleNo = p.styleNo, TargetDate = p.TargetDate, TargetDateString = p.TargetDateString, user_nm = p.user_nm, UserName = p.UserName, Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt), KeyNo = p.KeyNo, Brand = p.Brand, Color = p.Color, Fit_Lock = p.Fit_Lock, DependAct = p.DependAct }).ToList();
                }
                // GV_TandA.DataSource = le;

            }
            else
            {
                List<TandAentity> leMerchant = new List<TandAentity>();
                leMerchant = TimeNAction.GetListOfMerchantIfAssitantUserlogsIn(Convert.ToInt32(Session["UID"].ToString()));
                if (leMerchant.Count > 0)
                {
                    /////////////AsstUserLogin///////////////
                    //List<TandAentity> le = new List<TandAentity>();
                    if (FilterType == "all")
                    {
                        le = TimeNAction.Bind_T_AND_A_REPORT_ASST_USER_LOGIN_FORMLOAD(leMerchant, bindDate, Session["CookieConnection"].ToString(), ShippedValue, 3);
                    }
                    else if (FilterType.ToLower() == "completed")
                    {
                        le = Bind_T_AND_A_REPORT_ASST_USER_LOGIN_FORMLOAD_Completed(leMerchant, bindDate, Session["CookieConnection"].ToString(), ShippedValue, 2);
                    }
                    else if (FilterType == "pending")
                    {
                        le = Bind_T_AND_A_REPORT_ASST_USER_LOGIN_FORMLOAD_Pending(leMerchant, bindDate, Session["CookieConnection"].ToString(), ShippedValue, 0);
                    }
                    else if (FilterType == "due")
                    {
                        leDuedata = Bind_T_AND_A_REPORT_ASST_USER_LOGIN_FORMLOAD_Pending(leMerchant, bindDate, Session["CookieConnection"].ToString(), ShippedValue, 1);
                        //le = (from p in leDuedata
                        //      where ((Convert.ToDateTime(p.TargetDate.Date) <= Convert.ToDateTime(bindDate.Date) && Convert.ToDateTime(p.Ex_Closure_dt.Date) == Convert.ToDateTime(null)) || Convert.ToDateTime(p.Ex_Closure_dt.Date) == Convert.ToDateTime(bindDate.Date))
                        //      select new TandAentity { act_name = p.act_name, APDRemark = p.APDRemark, ClosureRemark = p.ClosureRemark, countTNA = p.countTNA, daysDelayed = p.daysDelayed, DaysDelayedStr = p.DaysDelayedStr, EDP_NUMBER = p.EDP_NUMBER, ID = p.ID, Name = p.Name, OrderDate = p.OrderDate, PCD = p.PCD, PCDString = p.PCDString, PONo = p.PONo, PreviousStatus = p.PreviousStatus, Quantity = p.Quantity, RecommendedDate = p.RecommendedDate, Remarks = p.Remarks, RevisedDate = p.RevisedDate, SID = p.SID, Status = p.Status, STATUS_NAME = p.STATUS_NAME, Status_Remark = p.Status_Remark, statusDateRevised = p.statusDateRevised, StatusDtAllowed = p.StatusDtAllowed, StatusShipped = p.StatusShipped, styleNo = p.styleNo, TargetDate = p.TargetDate, TargetDateString = p.TargetDateString, user_nm = p.user_nm, UserName = p.UserName, Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt), KeyNo = p.KeyNo, Brand = p.Brand, Color = p.Color }).ToList();
                        ViewState["DueDate"] = bindDate;

                        le = (from p in leDuedata
                              where ((Convert.ToDateTime(p.TargetDate.Date) <= Convert.ToDateTime(bindDate.Date)))
                              select new TandAentity { act_name = p.act_name, APDRemark = p.APDRemark, ClosureRemark = p.ClosureRemark, countTNA = p.countTNA, daysDelayed = p.daysDelayed, DaysDelayedStr = p.DaysDelayedStr, EDP_NUMBER = p.EDP_NUMBER, ID = p.ID, Name = p.Name, OrderDate = p.OrderDate, PCD = p.PCD, PCDString = p.PCDString, PONo = p.PONo, PreviousStatus = p.PreviousStatus, Quantity = p.Quantity, RecommendedDate = p.RecommendedDate, Remarks = p.Remarks, RevisedDate = p.RevisedDate, SID = p.SID, Status = p.Status, STATUS_NAME = p.STATUS_NAME, Status_Remark = p.Status_Remark, statusDateRevised = p.statusDateRevised, StatusDtAllowed = p.StatusDtAllowed, StatusShipped = p.StatusShipped, styleNo = p.styleNo, TargetDate = p.TargetDate, TargetDateString = p.TargetDateString, user_nm = p.user_nm, UserName = p.UserName, Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt), KeyNo = p.KeyNo, Brand = p.Brand, Color = p.Color, Fit_Lock = p.Fit_Lock, DependAct = p.DependAct }).ToList();

                    }
                    // GV_TandA.DataSource = le;

                }
                else
                {
                    /////////////MerchantLogin///////////////
                    //List<TandAentity> le = new List<TandAentity>();
                    if (FilterType == "all")
                    {
                        le = TimeNAction.FillDataForLoggedInUserAtFormLoad(Convert.ToInt32(Session["UID"].ToString()), bindDate, Session["CookieConnection"].ToString(), ShippedValue, 3);
                    }
                    else if (FilterType.ToLower() == "completed")
                    {
                        le = FillDataForLoggedInUserAtFormLoad_Completed(Convert.ToInt32(Session["UID"].ToString()), bindDate, Session["CookieConnection"].ToString(), ShippedValue, 2);
                    }
                    else if (FilterType == "pending")
                    {
                        le = FillDataForLoggedInUserAtFormLoad_Pending(Convert.ToInt32(Session["UID"].ToString()), bindDate, Session["CookieConnection"].ToString(), ShippedValue, 0);
                    }
                    else if (FilterType == "due")
                    {
                        ViewState["DueDate"] = bindDate;
                        leDuedata = FillDataForLoggedInUserAtFormLoad_Due(Convert.ToInt32(Session["UID"].ToString()), bindDate, Session["CookieConnection"].ToString(), ShippedValue, 1);
                        le = (from p in leDuedata
                              where ((Convert.ToDateTime(p.TargetDate.Date) <= Convert.ToDateTime(bindDate.Date)))
                              select new TandAentity { act_name = p.act_name, APDRemark = p.APDRemark, ClosureRemark = p.ClosureRemark, countTNA = p.countTNA, daysDelayed = p.daysDelayed, DaysDelayedStr = p.DaysDelayedStr, EDP_NUMBER = p.EDP_NUMBER, ID = p.ID, Name = p.Name, OrderDate = p.OrderDate, PCD = p.PCD, PCDString = p.PCDString, PONo = p.PONo, PreviousStatus = p.PreviousStatus, Quantity = p.Quantity, RecommendedDate = p.RecommendedDate, Remarks = p.Remarks, RevisedDate = p.RevisedDate, SID = p.SID, Status = p.Status, STATUS_NAME = p.STATUS_NAME, Status_Remark = p.Status_Remark, statusDateRevised = p.statusDateRevised, StatusDtAllowed = p.StatusDtAllowed, StatusShipped = p.StatusShipped, styleNo = p.styleNo, TargetDate = p.TargetDate, TargetDateString = p.TargetDateString, user_nm = p.user_nm, UserName = p.UserName, Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt), KeyNo = p.KeyNo, Brand = p.Brand, Color = p.Color, DTTM = p.DTTM, TNA_ENTRY_DATE = p.TNA_ENTRY_DATE, Fit_Lock = p.Fit_Lock, DependAct = p.DependAct }).ToList();


                        //le = (from p in leDuedata
                        //      where ((Convert.ToDateTime(p.TargetDate.Date) <= Convert.ToDateTime(bindDate.Date) && Convert.ToDateTime(p.Ex_Closure_dt.Date) == Convert.ToDateTime(null)) || Convert.ToDateTime(p.Ex_Closure_dt.Date) == Convert.ToDateTime(bindDate.Date))
                        //      select new TandAentity { act_name = p.act_name, APDRemark = p.APDRemark, ClosureRemark = p.ClosureRemark, countTNA = p.countTNA, daysDelayed = p.daysDelayed, DaysDelayedStr = p.DaysDelayedStr, EDP_NUMBER = p.EDP_NUMBER, ID = p.ID, Name = p.Name, OrderDate = p.OrderDate, PCD = p.PCD, PCDString = p.PCDString, PONo = p.PONo, PreviousStatus = p.PreviousStatus, Quantity = p.Quantity, RecommendedDate = p.RecommendedDate, Remarks = p.Remarks, RevisedDate = p.RevisedDate, SID = p.SID, Status = p.Status, STATUS_NAME = p.STATUS_NAME, Status_Remark = p.Status_Remark, statusDateRevised = p.statusDateRevised, StatusDtAllowed = p.StatusDtAllowed, StatusShipped = p.StatusShipped, styleNo = p.styleNo, TargetDate = p.TargetDate, TargetDateString = p.TargetDateString, user_nm = p.user_nm, UserName = p.UserName, Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt), KeyNo = p.KeyNo, Brand = p.Brand, Color = p.Color }).ToList();
                    }
                    // GV_TandA.DataSource = le;

                }

            }


            List<TandAentity> leShippedStatus = new List<TandAentity>();
            //if (strchkFilteration == "")
            //{
            //    if (DDL_shipped.SelectedItem.Text == "Un Shipped")
            //    {

            //        leShippedStatus = (from p in le
            //                           where (p.StatusShipped == "Un Shipped") || (p.StatusShipped == "Partial")
            //                           select new TandAentity { act_name = p.act_name, APDRemark = p.APDRemark, ClosureRemark = p.ClosureRemark, countTNA = p.countTNA, daysDelayed = p.daysDelayed, DaysDelayedStr = p.DaysDelayedStr, EDP_NUMBER = p.EDP_NUMBER, ID = p.ID, Name = p.Name, OrderDate = p.OrderDate, PCD = p.PCD, PCDString = p.PCDString, PONo = p.PONo, PreviousStatus = p.PreviousStatus, Quantity = p.Quantity, RecommendedDate = p.RecommendedDate, Remarks = p.Remarks, RevisedDate = p.RevisedDate, SID = p.SID, Status = p.Status, STATUS_NAME = p.STATUS_NAME, Status_Remark = p.Status_Remark, statusDateRevised = p.statusDateRevised, StatusDtAllowed = p.StatusDtAllowed, StatusShipped = p.StatusShipped, styleNo = p.styleNo, TargetDate = p.TargetDate, TargetDateString = p.TargetDateString, user_nm = p.user_nm, UserName = p.UserName, Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt), KeyNo = p.KeyNo, Brand = p.Brand, Color = p.Color }).ToList();


            //    }
            //    else
            //        if (DDL_shipped.SelectedItem.Text == "Shipped")
            //            leShippedStatus = (from p in le
            //                               where (p.StatusShipped == "Short Shipped") || (p.StatusShipped == "Shipped")
            //                               select new TandAentity { act_name = p.act_name, APDRemark = p.APDRemark, ClosureRemark = p.ClosureRemark, countTNA = p.countTNA, daysDelayed = p.daysDelayed, DaysDelayedStr = p.DaysDelayedStr, EDP_NUMBER = p.EDP_NUMBER, ID = p.ID, Name = p.Name, OrderDate = p.OrderDate, PCD = p.PCD, PCDString = p.PCDString, PONo = p.PONo, PreviousStatus = p.PreviousStatus, Quantity = p.Quantity, RecommendedDate = p.RecommendedDate, Remarks = p.Remarks, RevisedDate = p.RevisedDate, SID = p.SID, Status = p.Status, STATUS_NAME = p.STATUS_NAME, Status_Remark = p.Status_Remark, statusDateRevised = p.statusDateRevised, StatusDtAllowed = p.StatusDtAllowed, StatusShipped = p.StatusShipped, styleNo = p.styleNo, TargetDate = p.TargetDate, TargetDateString = p.TargetDateString, user_nm = p.user_nm, UserName = p.UserName, Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt), KeyNo = p.KeyNo, Brand = p.Brand, Color = p.Color }).ToList();
            //        else
            //            leShippedStatus = le;
            //}
            //else 

            //if (strchkFilteration == "SO")
            if (ViewState["OrderType"].ToString() == "SO")
            {
                hdnSampleWise.Value = "Sample";
                if (DDL_shipped.SelectedItem.Text == "Un Shipped")
                {
                    leShippedStatus = (from p in le
                                       where ((p.StatusShipped == "Un Shipped") || (p.StatusShipped == "Partial")) && (p.KeyNo.StartsWith("SO"))
                                       select new TandAentity { act_name = p.act_name, APDRemark = p.APDRemark, ClosureRemark = p.ClosureRemark, countTNA = p.countTNA, daysDelayed = p.daysDelayed, DaysDelayedStr = p.DaysDelayedStr, EDP_NUMBER = p.EDP_NUMBER, ID = p.ID, Name = p.Name, OrderDate = p.OrderDate, PCD = p.PCD, PCDString = p.PCDString, PONo = p.PONo, PreviousStatus = p.PreviousStatus, Quantity = p.Quantity, RecommendedDate = p.RecommendedDate, Remarks = p.Remarks, RevisedDate = p.RevisedDate, SID = p.SID, Status = p.Status, STATUS_NAME = p.STATUS_NAME, Status_Remark = p.Status_Remark, statusDateRevised = p.statusDateRevised, StatusDtAllowed = p.StatusDtAllowed, StatusShipped = p.StatusShipped, styleNo = p.styleNo, TargetDate = p.TargetDate, TargetDateString = p.TargetDateString, user_nm = p.user_nm, UserName = p.UserName, Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt), KeyNo = p.KeyNo, Brand = p.Brand, Color = p.Color, DTTM = p.DTTM, TNA_ENTRY_DATE = p.TNA_ENTRY_DATE, Fit_Lock = p.Fit_Lock, DependAct = p.DependAct }).ToList();
                }
                else
                    if (DDL_shipped.SelectedItem.Text == "Shipped")
                        leShippedStatus = (from p in le
                                           where ((p.StatusShipped == "Short Shipped") || (p.StatusShipped == "Shipped")) && (p.KeyNo.StartsWith("SO"))
                                           select new TandAentity { act_name = p.act_name, APDRemark = p.APDRemark, ClosureRemark = p.ClosureRemark, countTNA = p.countTNA, daysDelayed = p.daysDelayed, DaysDelayedStr = p.DaysDelayedStr, EDP_NUMBER = p.EDP_NUMBER, ID = p.ID, Name = p.Name, OrderDate = p.OrderDate, PCD = p.PCD, PCDString = p.PCDString, PONo = p.PONo, PreviousStatus = p.PreviousStatus, Quantity = p.Quantity, RecommendedDate = p.RecommendedDate, Remarks = p.Remarks, RevisedDate = p.RevisedDate, SID = p.SID, Status = p.Status, STATUS_NAME = p.STATUS_NAME, Status_Remark = p.Status_Remark, statusDateRevised = p.statusDateRevised, StatusDtAllowed = p.StatusDtAllowed, StatusShipped = p.StatusShipped, styleNo = p.styleNo, TargetDate = p.TargetDate, TargetDateString = p.TargetDateString, user_nm = p.user_nm, UserName = p.UserName, Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt), KeyNo = p.KeyNo, Brand = p.Brand, Color = p.Color, DTTM = p.DTTM, TNA_ENTRY_DATE = p.TNA_ENTRY_DATE, Fit_Lock = p.Fit_Lock, DependAct = p.DependAct }).ToList();
                    else
                        leShippedStatus = le;
            }
            else //if (strchkFilteration == "BO")
            {
                hdnSampleWise.Value = "Buyer";
                if (DDL_shipped.SelectedItem.Text == "Un Shipped")
                {

                    leShippedStatus = (from p in le
                                       where ((p.StatusShipped == "Un Shipped") || (p.StatusShipped == "Partial")) && (!p.KeyNo.StartsWith("SO"))
                                       select new TandAentity { act_name = p.act_name, APDRemark = p.APDRemark, ClosureRemark = p.ClosureRemark, countTNA = p.countTNA, daysDelayed = p.daysDelayed, DaysDelayedStr = p.DaysDelayedStr, EDP_NUMBER = p.EDP_NUMBER, ID = p.ID, Name = p.Name, OrderDate = p.OrderDate, PCD = p.PCD, PCDString = p.PCDString, PONo = p.PONo, PreviousStatus = p.PreviousStatus, Quantity = p.Quantity, RecommendedDate = p.RecommendedDate, Remarks = p.Remarks, RevisedDate = p.RevisedDate, SID = p.SID, Status = p.Status, STATUS_NAME = p.STATUS_NAME, Status_Remark = p.Status_Remark, statusDateRevised = p.statusDateRevised, StatusDtAllowed = p.StatusDtAllowed, StatusShipped = p.StatusShipped, styleNo = p.styleNo, TargetDate = p.TargetDate, TargetDateString = p.TargetDateString, user_nm = p.user_nm, UserName = p.UserName, Ex_Closure_dt = p.Ex_Closure_dt, KeyNo = p.KeyNo, Brand = p.Brand, Color = p.Color, DTTM = p.DTTM, TNA_ENTRY_DATE = p.TNA_ENTRY_DATE, Fit_Lock = p.Fit_Lock, DependAct = p.DependAct }).ToList();
                }
                else
                    if (DDL_shipped.SelectedItem.Text == "Shipped")
                        leShippedStatus = (from p in le
                                           where ((p.StatusShipped == "Short Shipped") || (p.StatusShipped == "Shipped")) && (!p.KeyNo.StartsWith("SO"))
                                           select new TandAentity { act_name = p.act_name, APDRemark = p.APDRemark, ClosureRemark = p.ClosureRemark, countTNA = p.countTNA, daysDelayed = p.daysDelayed, DaysDelayedStr = p.DaysDelayedStr, EDP_NUMBER = p.EDP_NUMBER, ID = p.ID, Name = p.Name, OrderDate = p.OrderDate, PCD = p.PCD, PCDString = p.PCDString, PONo = p.PONo, PreviousStatus = p.PreviousStatus, Quantity = p.Quantity, RecommendedDate = p.RecommendedDate, Remarks = p.Remarks, RevisedDate = p.RevisedDate, SID = p.SID, Status = p.Status, STATUS_NAME = p.STATUS_NAME, Status_Remark = p.Status_Remark, statusDateRevised = p.statusDateRevised, StatusDtAllowed = p.StatusDtAllowed, StatusShipped = p.StatusShipped, styleNo = p.styleNo, TargetDate = p.TargetDate, TargetDateString = p.TargetDateString, user_nm = p.user_nm, UserName = p.UserName, Ex_Closure_dt = p.Ex_Closure_dt, KeyNo = p.KeyNo, Brand = p.Brand, Color = p.Color, DTTM = p.DTTM, TNA_ENTRY_DATE = p.TNA_ENTRY_DATE, Fit_Lock = p.Fit_Lock, DependAct = p.DependAct }).ToList();
                    else
                        leShippedStatus = le;
            }
            
            GV_TandA.DataSource = leShippedStatus;
            GV_TandA.DataBind();

            //GV_TandA.MasterTableView.FilterExpression = "([STYLENO] LIKE \'%%\') ";
            //GridColumn column = GV_TandA.MasterTableView.GetColumnSafe("STYLENO");
            //column.CurrentFilterFunction = GridKnownFunction.Contains;
            //column.CurrentFilterValue = "";
            

            //GV_TandA.MasterTableView.Rebind();

        //}
        //catch (Exception ex)
        //{
        //    //Response.Write(ex.ToString());
        //    Response.Write("<span style='color:red;' ><center> <H1> Timeout expired </H1> </center></span> " + ex.ToString());
        //}
    }


    private void WithoutbindGrid(DateTime bindDate, string FilterType)
    {
        try
        {

            int ShippedValue = 0;
            if (DDL_shipped.SelectedValue == "Unshipped")
            {
                ShippedValue = 0;
            }
            else
            {
                ShippedValue = 1;
            }
            if (ViewState["OrderType"].ToString() == "SO")
            {
                ShippedValue = 3;
            }
            List<TandAentity> leDuedata = new List<TandAentity>();
            if (Session["UserProfile"].ToString().Trim() == "ADMIN")
            {
                if (FilterType == "all")
                {
                    le = TimeNAction.Bind_T_AND_A_REPORT_FOR_ADMIN_LOGIN(bindDate, Session["CookieConnection"].ToString(), Convert.ToInt32(Session["UID"].ToString()), ShippedValue, 3);
                }
                else if (FilterType.ToLower() == "completed")
                {
                    le = Bind_T_AND_A_REPORT_FOR_ADMIN_LOGIN_Completed(bindDate, Session["CookieConnection"].ToString(), Convert.ToInt32(Session["UID"].ToString()), ShippedValue, 2);
                }
                else if (FilterType == "pending")
                {
                    le = Bind_T_AND_A_REPORT_FOR_ADMIN_LOGIN_Pending(bindDate, Session["CookieConnection"].ToString(), Convert.ToInt32(Session["UID"].ToString()), ShippedValue, 0);
                }
                else if (FilterType == "due")
                {
                    ViewState["DueDate"] = bindDate;
                    leDuedata = Bind_T_AND_A_REPORT_FOR_ADMIN_LOGIN_Due(bindDate, Session["CookieConnection"].ToString(), Convert.ToInt32(Session["UID"].ToString()), ShippedValue, 1);
                    
                                 
                    le = (from p in leDuedata
                          where ((Convert.ToDateTime(p.TargetDate.Date) <= Convert.ToDateTime(bindDate.Date)))
                          select new TandAentity { act_name = p.act_name, APDRemark = p.APDRemark, ClosureRemark = p.ClosureRemark, countTNA = p.countTNA, daysDelayed = p.daysDelayed, DaysDelayedStr = p.DaysDelayedStr, EDP_NUMBER = p.EDP_NUMBER, ID = p.ID, Name = p.Name, OrderDate = p.OrderDate, PCD = p.PCD, PCDString = p.PCDString, PONo = p.PONo, PreviousStatus = p.PreviousStatus, Quantity = p.Quantity, RecommendedDate = p.RecommendedDate, Remarks = p.Remarks, RevisedDate = p.RevisedDate, SID = p.SID, Status = p.Status, STATUS_NAME = p.STATUS_NAME, Status_Remark = p.Status_Remark, statusDateRevised = p.statusDateRevised, StatusDtAllowed = p.StatusDtAllowed, StatusShipped = p.StatusShipped, styleNo = p.styleNo, TargetDate = p.TargetDate, TargetDateString = p.TargetDateString, user_nm = p.user_nm, UserName = p.UserName, Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt), KeyNo = p.KeyNo, Brand = p.Brand, Color = p.Color, DTTM = p.DTTM, TNA_ENTRY_DATE = p.TNA_ENTRY_DATE, Fit_Lock = p.Fit_Lock, DependAct = p.DependAct }).ToList();

                    //le = (from p in leDuedata
                    //      where ((Convert.ToDateTime(p.TargetDate.Date) <= Convert.ToDateTime(bindDate.Date) && Convert.ToDateTime(p.Ex_Closure_dt.Date) == Convert.ToDateTime(null)) || Convert.ToDateTime(p.Ex_Closure_dt.Date) == Convert.ToDateTime(bindDate.Date))
                    //      select new TandAentity { act_name = p.act_name, APDRemark = p.APDRemark, ClosureRemark = p.ClosureRemark, countTNA = p.countTNA, daysDelayed = p.daysDelayed, DaysDelayedStr = p.DaysDelayedStr, EDP_NUMBER = p.EDP_NUMBER, ID = p.ID, Name = p.Name, OrderDate = p.OrderDate, PCD = p.PCD, PCDString = p.PCDString, PONo = p.PONo, PreviousStatus = p.PreviousStatus, Quantity = p.Quantity, RecommendedDate = p.RecommendedDate, Remarks = p.Remarks, RevisedDate = p.RevisedDate, SID = p.SID, Status = p.Status, STATUS_NAME = p.STATUS_NAME, Status_Remark = p.Status_Remark, statusDateRevised = p.statusDateRevised, StatusDtAllowed = p.StatusDtAllowed, StatusShipped = p.StatusShipped, styleNo = p.styleNo, TargetDate = p.TargetDate, TargetDateString = p.TargetDateString, user_nm = p.user_nm, UserName = p.UserName, Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt), KeyNo = p.KeyNo, Brand = p.Brand, Color = p.Color }).ToList();
                }
                // GV_TandA.DataSource = le;

            }
            else
            {
                List<TandAentity> leMerchant = new List<TandAentity>();
                leMerchant = TimeNAction.GetListOfMerchantIfAssitantUserlogsIn(Convert.ToInt32(Session["UID"].ToString()));
                if (leMerchant.Count > 0)
                {
                    /////////////AsstUserLogin///////////////
                    //List<TandAentity> le = new List<TandAentity>();
                    if (FilterType == "all")
                    {
                        le = TimeNAction.Bind_T_AND_A_REPORT_ASST_USER_LOGIN_FORMLOAD(leMerchant, bindDate, Session["CookieConnection"].ToString(), ShippedValue, 3);
                    }
                    else if (FilterType.ToLower() == "completed")
                    {
                        le = Bind_T_AND_A_REPORT_ASST_USER_LOGIN_FORMLOAD_Completed(leMerchant, bindDate, Session["CookieConnection"].ToString(), ShippedValue, 2);
                    }
                    else if (FilterType == "pending")
                    {
                        le = Bind_T_AND_A_REPORT_ASST_USER_LOGIN_FORMLOAD_Pending(leMerchant, bindDate, Session["CookieConnection"].ToString(), ShippedValue, 0);
                    }
                    else if (FilterType == "due")
                    {
                        leDuedata = Bind_T_AND_A_REPORT_ASST_USER_LOGIN_FORMLOAD_Pending(leMerchant, bindDate, Session["CookieConnection"].ToString(), ShippedValue, 1);
                        ViewState["DueDate"] = bindDate;
                        le = (from p in leDuedata
                              where ((Convert.ToDateTime(p.TargetDate.Date) <= Convert.ToDateTime(bindDate.Date)))
                              select new TandAentity { act_name = p.act_name, APDRemark = p.APDRemark, ClosureRemark = p.ClosureRemark, countTNA = p.countTNA, daysDelayed = p.daysDelayed, DaysDelayedStr = p.DaysDelayedStr, EDP_NUMBER = p.EDP_NUMBER, ID = p.ID, Name = p.Name, OrderDate = p.OrderDate, PCD = p.PCD, PCDString = p.PCDString, PONo = p.PONo, PreviousStatus = p.PreviousStatus, Quantity = p.Quantity, RecommendedDate = p.RecommendedDate, Remarks = p.Remarks, RevisedDate = p.RevisedDate, SID = p.SID, Status = p.Status, STATUS_NAME = p.STATUS_NAME, Status_Remark = p.Status_Remark, statusDateRevised = p.statusDateRevised, StatusDtAllowed = p.StatusDtAllowed, StatusShipped = p.StatusShipped, styleNo = p.styleNo, TargetDate = p.TargetDate, TargetDateString = p.TargetDateString, user_nm = p.user_nm, UserName = p.UserName, Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt), KeyNo = p.KeyNo, Brand = p.Brand, Color = p.Color, DTTM = p.DTTM, TNA_ENTRY_DATE = p.TNA_ENTRY_DATE, Fit_Lock = p.Fit_Lock, DependAct = p.DependAct }).ToList();

                        //le = (from p in leDuedata
                        //      where ((Convert.ToDateTime(p.TargetDate.Date) <= Convert.ToDateTime(bindDate.Date) && Convert.ToDateTime(p.Ex_Closure_dt.Date) == Convert.ToDateTime(null)) || Convert.ToDateTime(p.Ex_Closure_dt.Date) == Convert.ToDateTime(bindDate.Date))
                        //      select new TandAentity { act_name = p.act_name, APDRemark = p.APDRemark, ClosureRemark = p.ClosureRemark, countTNA = p.countTNA, daysDelayed = p.daysDelayed, DaysDelayedStr = p.DaysDelayedStr, EDP_NUMBER = p.EDP_NUMBER, ID = p.ID, Name = p.Name, OrderDate = p.OrderDate, PCD = p.PCD, PCDString = p.PCDString, PONo = p.PONo, PreviousStatus = p.PreviousStatus, Quantity = p.Quantity, RecommendedDate = p.RecommendedDate, Remarks = p.Remarks, RevisedDate = p.RevisedDate, SID = p.SID, Status = p.Status, STATUS_NAME = p.STATUS_NAME, Status_Remark = p.Status_Remark, statusDateRevised = p.statusDateRevised, StatusDtAllowed = p.StatusDtAllowed, StatusShipped = p.StatusShipped, styleNo = p.styleNo, TargetDate = p.TargetDate, TargetDateString = p.TargetDateString, user_nm = p.user_nm, UserName = p.UserName, Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt), KeyNo = p.KeyNo, Brand = p.Brand, Color = p.Color }).ToList();

                    }
                    // GV_TandA.DataSource = le;

                }
                else
                {
                    /////////////MerchantLogin///////////////
                    //List<TandAentity> le = new List<TandAentity>();
                    if (FilterType == "all")
                    {
                        le = TimeNAction.FillDataForLoggedInUserAtFormLoad(Convert.ToInt32(Session["UID"].ToString()), bindDate, Session["CookieConnection"].ToString(), ShippedValue, 3);
                    }
                    else if (FilterType.ToLower() == "completed")
                    {
                        le = FillDataForLoggedInUserAtFormLoad_Completed(Convert.ToInt32(Session["UID"].ToString()), bindDate, Session["CookieConnection"].ToString(), ShippedValue, 2);
                    }
                    else if (FilterType == "pending")
                    {
                        le = FillDataForLoggedInUserAtFormLoad_Pending(Convert.ToInt32(Session["UID"].ToString()), bindDate, Session["CookieConnection"].ToString(), ShippedValue, 0);
                    }
                    else if (FilterType == "due")
                    {
                        leDuedata = FillDataForLoggedInUserAtFormLoad_Due(Convert.ToInt32(Session["UID"].ToString()), bindDate, Session["CookieConnection"].ToString(), ShippedValue, 1);

                        le = (from p in leDuedata
                              where ((Convert.ToDateTime(p.TargetDate.Date) <= Convert.ToDateTime(bindDate.Date)))
                              select new TandAentity { act_name = p.act_name, APDRemark = p.APDRemark, ClosureRemark = p.ClosureRemark, countTNA = p.countTNA, daysDelayed = p.daysDelayed, DaysDelayedStr = p.DaysDelayedStr, EDP_NUMBER = p.EDP_NUMBER, ID = p.ID, Name = p.Name, OrderDate = p.OrderDate, PCD = p.PCD, PCDString = p.PCDString, PONo = p.PONo, PreviousStatus = p.PreviousStatus, Quantity = p.Quantity, RecommendedDate = p.RecommendedDate, Remarks = p.Remarks, RevisedDate = p.RevisedDate, SID = p.SID, Status = p.Status, STATUS_NAME = p.STATUS_NAME, Status_Remark = p.Status_Remark, statusDateRevised = p.statusDateRevised, StatusDtAllowed = p.StatusDtAllowed, StatusShipped = p.StatusShipped, styleNo = p.styleNo, TargetDate = p.TargetDate, TargetDateString = p.TargetDateString, user_nm = p.user_nm, UserName = p.UserName, Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt), KeyNo = p.KeyNo, Brand = p.Brand, Color = p.Color, DTTM = p.DTTM, TNA_ENTRY_DATE = p.TNA_ENTRY_DATE, Fit_Lock = p.Fit_Lock, DependAct = p.DependAct }).ToList();

                        //le = (from p in leDuedata
                        //      where ((Convert.ToDateTime(p.TargetDate.Date) <= Convert.ToDateTime(bindDate.Date) && Convert.ToDateTime(p.Ex_Closure_dt.Date) == Convert.ToDateTime(null)) || Convert.ToDateTime(p.Ex_Closure_dt.Date) == Convert.ToDateTime(bindDate.Date))
                        //      select new TandAentity { act_name = p.act_name, APDRemark = p.APDRemark, ClosureRemark = p.ClosureRemark, countTNA = p.countTNA, daysDelayed = p.daysDelayed, DaysDelayedStr = p.DaysDelayedStr, EDP_NUMBER = p.EDP_NUMBER, ID = p.ID, Name = p.Name, OrderDate = p.OrderDate, PCD = p.PCD, PCDString = p.PCDString, PONo = p.PONo, PreviousStatus = p.PreviousStatus, Quantity = p.Quantity, RecommendedDate = p.RecommendedDate, Remarks = p.Remarks, RevisedDate = p.RevisedDate, SID = p.SID, Status = p.Status, STATUS_NAME = p.STATUS_NAME, Status_Remark = p.Status_Remark, statusDateRevised = p.statusDateRevised, StatusDtAllowed = p.StatusDtAllowed, StatusShipped = p.StatusShipped, styleNo = p.styleNo, TargetDate = p.TargetDate, TargetDateString = p.TargetDateString, user_nm = p.user_nm, UserName = p.UserName, Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt), KeyNo = p.KeyNo, Brand = p.Brand, Color = p.Color }).ToList();

                    }
                    // GV_TandA.DataSource = le;

                }

            }

            List<TandAentity> leShippedStatus = new List<TandAentity>();
            //if (DDL_shipped.SelectedItem.Text == "Un Shipped")
            //    leShippedStatus = le.FindAll(p => (p.StatusShipped == "Un Shipped") || (p.StatusShipped == "Partial"));
            //else
            //    if (DDL_shipped.SelectedItem.Text == "Shipped")
            //        leShippedStatus = le.FindAll(p => (p.StatusShipped == "Short Shipped") || (p.StatusShipped == "Shipped"));
            //    else
            //        leShippedStatus = le;

            if (ViewState["OrderType"].ToString() == "SO")
            {
                hdnSampleWise.Value = "Sample";
                if (DDL_shipped.SelectedItem.Text == "Un Shipped")
                {

                    leShippedStatus = (from p in le
                                       where ((p.StatusShipped == "Un Shipped") || (p.StatusShipped == "Partial")) && (p.KeyNo.StartsWith("SO"))
                                       select new TandAentity { act_name = p.act_name, APDRemark = p.APDRemark, ClosureRemark = p.ClosureRemark, countTNA = p.countTNA, daysDelayed = p.daysDelayed, DaysDelayedStr = p.DaysDelayedStr, EDP_NUMBER = p.EDP_NUMBER, ID = p.ID, Name = p.Name, OrderDate = p.OrderDate, PCD = p.PCD, PCDString = p.PCDString, PONo = p.PONo, PreviousStatus = p.PreviousStatus, Quantity = p.Quantity, RecommendedDate = p.RecommendedDate, Remarks = p.Remarks, RevisedDate = p.RevisedDate, SID = p.SID, Status = p.Status, STATUS_NAME = p.STATUS_NAME, Status_Remark = p.Status_Remark, statusDateRevised = p.statusDateRevised, StatusDtAllowed = p.StatusDtAllowed, StatusShipped = p.StatusShipped, styleNo = p.styleNo, TargetDate = p.TargetDate, TargetDateString = p.TargetDateString, user_nm = p.user_nm, UserName = p.UserName, Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt), KeyNo = p.KeyNo, Brand = p.Brand, Color = p.Color, DTTM = p.DTTM, TNA_ENTRY_DATE = p.TNA_ENTRY_DATE, Fit_Lock = p.Fit_Lock, DependAct = p.DependAct }).ToList();


                }
                else
                    if (DDL_shipped.SelectedItem.Text == "Shipped")
                        leShippedStatus = (from p in le
                                           where ((p.StatusShipped == "Short Shipped") || (p.StatusShipped == "Shipped")) && (p.KeyNo.StartsWith("SO"))
                                           select new TandAentity { act_name = p.act_name, APDRemark = p.APDRemark, ClosureRemark = p.ClosureRemark, countTNA = p.countTNA, daysDelayed = p.daysDelayed, DaysDelayedStr = p.DaysDelayedStr, EDP_NUMBER = p.EDP_NUMBER, ID = p.ID, Name = p.Name, OrderDate = p.OrderDate, PCD = p.PCD, PCDString = p.PCDString, PONo = p.PONo, PreviousStatus = p.PreviousStatus, Quantity = p.Quantity, RecommendedDate = p.RecommendedDate, Remarks = p.Remarks, RevisedDate = p.RevisedDate, SID = p.SID, Status = p.Status, STATUS_NAME = p.STATUS_NAME, Status_Remark = p.Status_Remark, statusDateRevised = p.statusDateRevised, StatusDtAllowed = p.StatusDtAllowed, StatusShipped = p.StatusShipped, styleNo = p.styleNo, TargetDate = p.TargetDate, TargetDateString = p.TargetDateString, user_nm = p.user_nm, UserName = p.UserName, Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt), KeyNo = p.KeyNo, Brand = p.Brand, Color = p.Color, DTTM = p.DTTM, TNA_ENTRY_DATE = p.TNA_ENTRY_DATE, Fit_Lock = p.Fit_Lock, DependAct = p.DependAct }).ToList();
                    else
                        leShippedStatus = le;
            }
            else //if (strchkFilteration == "BO")
            {
                hdnSampleWise.Value = "Buyer";
                if (DDL_shipped.SelectedItem.Text == "Un Shipped")
                {

                    leShippedStatus = (from p in le
                                       where ((p.StatusShipped == "Un Shipped") || (p.StatusShipped == "Partial")) && (!p.KeyNo.StartsWith("SO"))
                                       select new TandAentity { act_name = p.act_name, APDRemark = p.APDRemark, ClosureRemark = p.ClosureRemark, countTNA = p.countTNA, daysDelayed = p.daysDelayed, DaysDelayedStr = p.DaysDelayedStr, EDP_NUMBER = p.EDP_NUMBER, ID = p.ID, Name = p.Name, OrderDate = p.OrderDate, PCD = p.PCD, PCDString = p.PCDString, PONo = p.PONo, PreviousStatus = p.PreviousStatus, Quantity = p.Quantity, RecommendedDate = p.RecommendedDate, Remarks = p.Remarks, RevisedDate = p.RevisedDate, SID = p.SID, Status = p.Status, STATUS_NAME = p.STATUS_NAME, Status_Remark = p.Status_Remark, statusDateRevised = p.statusDateRevised, StatusDtAllowed = p.StatusDtAllowed, StatusShipped = p.StatusShipped, styleNo = p.styleNo, TargetDate = p.TargetDate, TargetDateString = p.TargetDateString, user_nm = p.user_nm, UserName = p.UserName, Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt), KeyNo = p.KeyNo, Brand = p.Brand, Color = p.Color, DTTM = p.DTTM, TNA_ENTRY_DATE = p.TNA_ENTRY_DATE, Fit_Lock = p.Fit_Lock, DependAct = p.DependAct }).ToList();


                }
                else
                    if (DDL_shipped.SelectedItem.Text == "Shipped")
                        leShippedStatus = (from p in le
                                           where ((p.StatusShipped == "Short Shipped") || (p.StatusShipped == "Shipped")) && (!p.KeyNo.StartsWith("SO"))
                                           select new TandAentity { act_name = p.act_name, APDRemark = p.APDRemark, ClosureRemark = p.ClosureRemark, countTNA = p.countTNA, daysDelayed = p.daysDelayed, DaysDelayedStr = p.DaysDelayedStr, EDP_NUMBER = p.EDP_NUMBER, ID = p.ID, Name = p.Name, OrderDate = p.OrderDate, PCD = p.PCD, PCDString = p.PCDString, PONo = p.PONo, PreviousStatus = p.PreviousStatus, Quantity = p.Quantity, RecommendedDate = p.RecommendedDate, Remarks = p.Remarks, RevisedDate = p.RevisedDate, SID = p.SID, Status = p.Status, STATUS_NAME = p.STATUS_NAME, Status_Remark = p.Status_Remark, statusDateRevised = p.statusDateRevised, StatusDtAllowed = p.StatusDtAllowed, StatusShipped = p.StatusShipped, styleNo = p.styleNo, TargetDate = p.TargetDate, TargetDateString = p.TargetDateString, user_nm = p.user_nm, UserName = p.UserName, Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt), KeyNo = p.KeyNo, Brand = p.Brand, Color = p.Color, DTTM = p.DTTM, TNA_ENTRY_DATE = p.TNA_ENTRY_DATE, Fit_Lock = p.Fit_Lock, DependAct = p.DependAct }).ToList();
                    else
                        leShippedStatus = le;
            }


            GV_TandA.DataSource = leShippedStatus;

    
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }

    protected void GV_TandA_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {

        if (e.Item is GridDataItem)
        {
            GridDataItem itemS = (GridDataItem)e.Item;

            RadDatePicker DP_StatusDate = (RadDatePicker)itemS.FindControl("DP_StatusDate");
            DP_StatusDate.Attributes.Add("onchange", "ShowDatePopup('" + itemS.ItemIndex + "')");

            DropDownList DDL_Status = (DropDownList)itemS.FindControl("DDL_Status");
            DDL_Status.Attributes.Add("onchange", "ChkStatus('" + itemS.ItemIndex + "')");

            RadDatePicker DP_ExpCloserDt = (RadDatePicker)itemS.FindControl("DP_ExpCloserDt");
            DP_ExpCloserDt.Attributes.Add("onchange", "Chk_Select('" + itemS.ItemIndex + "')");
        }

        if ((e.Item.FindControl("DDL_Status") != null) && (e.Item.FindControl("lbl_Status") != null))
        {
            List<TandAentity> le = new List<TandAentity>();
            le = TimeNAction.Fill_Status_DropDownList();
            DropDownList _ddlStatus = e.Item.FindControl("DDL_Status") as DropDownList;
            // Label _lblStatus = e.Item.FindControl("lbl_Status") as Label;
            _ddlStatus.DataSource = le;
            _ddlStatus.DataBind();
        }

        Telerik.Web.UI.GridCommandItem item = e.Item as Telerik.Web.UI.GridCommandItem;
        if (item != null)
        {
            Telerik.Web.UI.RadDatePicker _DP_HDate = item.FindControl("DP_HDate") as Telerik.Web.UI.RadDatePicker;
            _DP_HDate.SelectedDate = HeadTargetDate;
            //HeadTargetDate = _DP_HDate.SelectedDate.Value;
        }

    }
    protected void GV_TandA_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        //try
        //{
        //    if (Session["UserProfile"].ToString() == "ADMIN")
        //    {
        //       // List<TandAentity> le = new List<TandAentity>();
        //        le = TimeNAction.Bind_T_AND_A_REPORT_FOR_ADMIN_LOGIN(HeadTargetDate, Session["CookieConnection"].ToString(), Convert.ToInt32(Session["UID"].ToString()));
        //        if (FilterType == "all")
        //        {
        //            le = TimeNAction.Bind_T_AND_A_REPORT_FOR_ADMIN_LOGIN(HeadTargetDate, Session["CookieConnection"].ToString(), Convert.ToInt32(Session["UID"].ToString()));
        //        }
        //        else if (FilterType == "completed")
        //        {
        //            le = Bind_T_AND_A_REPORT_FOR_ADMIN_LOGIN_Completed(HeadTargetDate, Session["CookieConnection"].ToString(), Convert.ToInt32(Session["UID"].ToString()));
        //        }
        //        else if (FilterType == "pending")
        //        {
        //            le = Bind_T_AND_A_REPORT_FOR_ADMIN_LOGIN_Pending(HeadTargetDate, Session["CookieConnection"].ToString(), Convert.ToInt32(Session["UID"].ToString()));
        //        }
        //        //GV_TandA.DataSource = le;
        //    }
        //    else
        //    {
        //        List<TandAentity> leMerchant = new List<TandAentity>();
        //        leMerchant = TimeNAction.GetListOfMerchantIfAssitantUserlogsIn(Convert.ToInt32(Session["UID"].ToString ()));
        //        if (leMerchant.Count > 0)
        //        {
        //            /////////////AsstUserLogin///////////////
        //            //List<TandAentity> le = new List<TandAentity>();
        //            le = TimeNAction.Bind_T_AND_A_REPORT_ASST_USER_LOGIN_FORMLOAD(leMerchant, HeadTargetDate, Session["CookieConnection"].ToString());
        //           // GV_TandA.DataSource = le;

        //        }
        //        else
        //        {
        //            /////////////MerchantLogin///////////////
        //           // List<TandAentity> le = new List<TandAentity>();
        //            le = TimeNAction.FillDataForLoggedInUserAtFormLoad(Convert.ToInt32(Session["UID"].ToString()), HeadTargetDate, Session["CookieConnection"].ToString());
        //            //GV_TandA.DataSource = le;

        //        }

        //    }

        //    List<TandAentity> leShippedStatus = new List<TandAentity>();
        //    if (DDL_shipped.SelectedItem.Text == "Un Shipped")
        //        leShippedStatus = le.FindAll(p => (p.StatusShipped.Equals("Un Shipped")) || (p.StatusShipped.Equals("Partial")));
        //    else
        //        if (DDL_shipped.SelectedItem.Text == "Shipped")
        //            leShippedStatus = le.FindAll(p => (p.StatusShipped.Equals("Short Shipped")) || (p.StatusShipped.Equals("Shipped")));
        //        else
        //            leShippedStatus = le;
        //    GV_TandA.DataSource = leShippedStatus;
        //}
        //catch (Exception ex)
        //{
        //    Response.Write(ex.ToString());
        //}

        if (hdnfilterType.Value.ToString() == "due")
        {
            WithoutbindGrid((DateTime)ViewState["DueDate"], hdnfilterType.Value.ToString());
        }
        else
        {
            WithoutbindGrid(DateTime.Now, hdnfilterType.Value.ToString());
        }

    }
    protected void GV_TandA_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item is GridCommandItem)
        {
            RadDatePicker DP_CompairDt = (RadDatePicker)e.Item.FindControl("DP_CompairDt");
            if (ViewState["DueDate"] != null)
                DP_CompairDt.SelectedDate = Convert.ToDateTime(ViewState["DueDate"].ToString());
        }

        if (e.Item is GridDataItem)
        {
            Label LblActivity = (Label)e.Item.FindControl("LblActivity");
            Telerik.Web.UI.RadDatePicker _dpExpCloserDt = e.Item.FindControl("DP_ExpCloserDt") as Telerik.Web.UI.RadDatePicker;
            DropDownList _ddlStatus = e.Item.FindControl("DDL_Status") as DropDownList;            
            Telerik.Web.UI.RadDatePicker _dpTargetDT = e.Item.FindControl("DP_TargetDate") as Telerik.Web.UI.RadDatePicker;
            Telerik.Web.UI.RadDatePicker _dpStatusDT = e.Item.FindControl("DP_StatusDate") as Telerik.Web.UI.RadDatePicker;
            RadTextBox tbClosureRemark = (RadTextBox)e.Item.FindControl("tbClosureRemark");

            //Telerik.Web.UI.RadDatePicker _ExpCloserDt = e.Item.FindControl("DP_ExpCloserDt") as Telerik.Web.UI.RadDatePicker;
            HiddenField HDDependAct = e.Item.FindControl("HDDependAct") as HiddenField;
            if (HDDependAct.Value == "1")
                _dpExpCloserDt.Enabled = false;
            if (LblActivity.Text == @"DOCKET \ PROD FILE H/O" )
            {
                _dpStatusDT.Enabled = false;
                _ddlStatus.Enabled = false;           
            }

            if ( LblActivity.Text == "PCD DATE")
            {
                _dpStatusDT.Enabled = false;
                _ddlStatus.Enabled = false;
                _dpTargetDT.Enabled = false;
                _dpExpCloserDt.Enabled = false;
                tbClosureRemark.Enabled = false;
            }

            GridDataItem dataItem = (GridDataItem)e.Item;
            DataTable DTN = CommonFunction.GetAuthorityTNA(Session["LoginName"].ToString(), Page.Request.AppRelativeCurrentExecutionFilePath.Remove(0, 2).ToString());
            if (DTN.Rows.Count > 0)
            {
                if (DTN.Rows[0][0].ToString() == "0")
                {
                    ((RadDatePicker)dataItem.FindControl("DP_TargetDate")).Enabled = false;
                    //  ((RadDatePicker)dataItem.FindControl("DP_ExpCloserDt")).Enabled = false;
                }
            }
         
            int index = dataItem.ItemIndex;
            tbClosureRemark.Attributes.Add("onKeyDown", "return tabKeypress(event,'" + tbClosureRemark.ClientID + "','" + index + "',number1);");

            RadTextBox tbRemarks = (RadTextBox)dataItem.FindControl("tbRemarks");
            tbRemarks.Attributes.Add("onKeyDown", "return tabKeypress(event,'" + tbRemarks.ClientID + "','" + index + "',number1);");

           
            HiddenField HDDTM = (HiddenField)e.Item.FindControl("HDDTM");
            HiddenField HTNAentry = (HiddenField)e.Item.FindControl("HTNAentry");



           


            // string TooltipText = "Last modified  :  '" + HDDTM.Value + "'" + System.Environment.NewLine + System.Environment.NewLine + "TNA Entry Date  :  '" + HTNAentry.Value + "'";

            DateTime ddEntryDate = DateTime.Parse(HTNAentry.Value);
            DateTime ddModified = DateTime.Parse(HDDTM.Value);
            string TooltipText = string.Empty;
            if (ddModified.ToString("dd-MMM-yyyy HH:MM").Trim().ToUpper() != ddEntryDate.ToString("dd-MMM-yyyy HH:MM").Trim().ToUpper())
                TooltipText = "TNA Entry Date  :  " + ddEntryDate.ToString("dd-MMM-yyyy HH:MM") + "" + System.Environment.NewLine + System.Environment.NewLine + "Last modified  :  " + ddModified.ToString("dd-MMM-yyyy HH:MM") + "";
            else
                TooltipText = "TNA Entry Date  :  " + ddEntryDate.ToString("dd-MMM-yyyy HH:MM") + "" + System.Environment.NewLine + System.Environment.NewLine;
            
            LblActivity.ToolTip = TooltipText;

        }

        if ((e.Item.FindControl("DDL_Status") != null) && (e.Item.FindControl("lbl_Status") != null))
        {
            DropDownList _ddlStatus = e.Item.FindControl("DDL_Status") as DropDownList;
            Label _lblStatus = e.Item.FindControl("lbl_Status") as Label;
            Telerik.Web.UI.RadDatePicker _dpTargetDT = e.Item.FindControl("DP_TargetDate") as Telerik.Web.UI.RadDatePicker;
            Telerik.Web.UI.RadDatePicker _dpStatusDT = e.Item.FindControl("DP_StatusDate") as Telerik.Web.UI.RadDatePicker;
            
            CheckBox _chSelect = e.Item.FindControl("CHK_Select") as CheckBox;
            Label _lblID = e.Item.FindControl("lbl_ID") as Label;
            Label _LBLClosureDT = e.Item.FindControl("lbl_ClosureDT") as Label;
            Label _LBLStatusDtAllowed = e.Item.FindControl("lbl_StatusDtAllowed") as Label;
            HiddenField _HDstatus = e.Item.FindControl("HD_Status") as HiddenField;
            _LBLClosureDT.Text = Convert.ToDateTime(_LBLClosureDT.Text).ToString("yyyy-MM-dd");
            _LBLStatusDtAllowed.Text = Convert.ToDateTime(_LBLStatusDtAllowed.Text).ToString("yyyy-MM-dd");
               Label LblActivity = (Label)e.Item.FindControl("LblActivity");
            //_dpStatusDT.SelectedDate = DateTime.Now;

            if (_lblStatus.Text != "")
            {
                _ddlStatus.Items.FindByText(_lblStatus.Text).Selected = true;
            }
            else
            {
                _ddlStatus.Items.FindByText("Not Started").Selected = true;
            }

            _HDstatus.Value = _ddlStatus.SelectedItem.Text;
            if (Session["UserProfile"].ToString() != "ADMIN")
            {
                if (_lblStatus.Text == "Complete" || _lblStatus.Text == "Cancelled")
                {
                    _ddlStatus.Enabled = false;
                    _dpTargetDT.Enabled = false;
                    _dpStatusDT.Enabled = false;
                    
                }
            }

          

            HiddenField hdnDayDelayed = (HiddenField)e.Item.FindControl("hdnDayDelayed");
            Label lblTextDayDelay = (Label)e.Item.FindControl("lblTextDayDelay");
            if (hdnDayDelayed.Value != "")
            {
                if (Convert.ToInt32(hdnDayDelayed.Value) == 0)
                {
                    lblTextDayDelay.Text = (Convert.ToInt32(hdnDayDelayed.Value)).ToString();
                    lblTextDayDelay.ForeColor = System.Drawing.Color.Green;
                }
                else if (Convert.ToInt32(hdnDayDelayed.Value) > 0)
                {
                    lblTextDayDelay.Text = (Convert.ToInt32(hdnDayDelayed.Value)).ToString();
                    lblTextDayDelay.ForeColor = System.Drawing.Color.Red;
                }
                else if (Convert.ToInt32(hdnDayDelayed.Value) < 0)
                {
                    lblTextDayDelay.Text = (Convert.ToInt32(hdnDayDelayed.Value) * (-1)).ToString();
                    lblTextDayDelay.ForeColor = System.Drawing.Color.Orange;
                }
            }



            //Telerik.Web.UI.RadDatePicker DP_TargetDate = e.Item.FindControl("DP_TargetDate") as Telerik.Web.UI.RadDatePicker;
            //Telerik.Web.UI.RadDatePicker DP_StatusDate = e.Item.FindControl("DP_StatusDate") as Telerik.Web.UI.RadDatePicker;
            //DropDownList DDL_Status = e.Item.FindControl("DDL_Status") as DropDownList;

            //if ((DP_TargetDate != null) && (DP_StatusDate != null))
            //{
            //    if ((DP_TargetDate.SelectedDate.ToString() != "") && (DP_StatusDate.SelectedDate.ToString() != ""))
            //    {
            //        if (Convert.ToDateTime(DP_StatusDate.SelectedDate.Value) > Convert.ToDateTime(DP_TargetDate.SelectedDate.Value))
            //        {
            //            if (DDL_Status.SelectedItem.Value.ToString() != "")
            //            {
            //                if (DDL_Status.SelectedItem.ToString() == "Complete" || DDL_Status.SelectedItem.ToString() == "Approved" || DDL_Status.SelectedItem.ToString() == "Done" || DDL_Status.SelectedItem.ToString() == "Not Required")
            //                {
            //                    lblTextDayDelay.Text = (Convert.ToDateTime(DP_StatusDate.SelectedDate.Value) - Convert.ToDateTime(DP_TargetDate.SelectedDate.Value)).Days.ToString();
            //                    lblTextDayDelay.ForeColor = System.Drawing.Color.Blue;
            //                }
            //            }
            //        }
            //    }
            //}

            //ImageButton _ImgLOG = e.Item.FindControl("IMG_LOG") as ImageButton;
            //ImageButton _ImgRemark = e.Item.FindControl("IMG_Remarks") as ImageButton;
            //this.RadToolTipManager1.TargetControls.Add(_ImgLOG.ClientID, _lblID.Text, true);
            //this.RadToolTipManager2.TargetControls.Add(_ImgRemark.ClientID, _lblID.Text, true);
        }


    }

    protected void BTN_ExpectedCloser_click(object sender, EventArgs e)
    {
        strChkStatusDate = "";
        ChkStatusDate();

        if (strChkStatusDate != "")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('Please select Status Date.')", true);
        }
        else
        {
            #region Previous Code
            if (Session["CookieConnection"] != null)
            {
                int countUpdates = 0;
                int LogID = 0;
                foreach (Telerik.Web.UI.GridDataItem rw in GV_TandA.MasterTableView.Items)
                {
                    CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
                    if (_chkSelect.Checked)
                    {
                        countUpdates++;
                        Label _lblID = rw.FindControl("lbl_ID") as Label;
                        Label _lblCurrentStatus = rw.FindControl("lbl_Status") as Label;
                        if (_lblCurrentStatus.Text == "")
                        { _lblCurrentStatus.Text = "Not Started"; }
                        Telerik.Web.UI.RadTextBox _tbClosureRemark = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbClosureRemark");
                        Telerik.Web.UI.RadTextBox _tbStatusRemark = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRemarks");
                        DropDownList _DDL_Status = rw.FindControl("DDL_Status") as DropDownList;
                        Telerik.Web.UI.RadDatePicker _DP_StatusDate = rw.FindControl("DP_StatusDate") as Telerik.Web.UI.RadDatePicker;
                        Telerik.Web.UI.RadDatePicker DP_ExpCloserDt = rw.FindControl("DP_ExpCloserDt") as Telerik.Web.UI.RadDatePicker;
                        Telerik.Web.UI.RadDatePicker _DP_TargetDate = rw.FindControl("DP_TargetDate") as Telerik.Web.UI.RadDatePicker;
                        HiddenField _HDNdate = rw.FindControl("HD_Expon") as HiddenField;
                        Label _LBLClosureDT = rw.FindControl("lbl_ClosureDT") as Label;
                        bool statusChanged = false;
                        if (_DDL_Status.SelectedItem.Text == _lblCurrentStatus.Text)
                            statusChanged = false;
                        else statusChanged = true;

                        //if (_DP_StatusDate.SelectedDate == null && (_DDL_Status.SelectedItem.Text != "Complete" || _DDL_Status.SelectedItem.Text == "Due") && _DDL_Status.SelectedItem.Text != "N/A")
                        //{
                        //    _DP_StatusDate.SelectedDate = DateTime.Now;
                        //}

                        /////////////insert into table/////////////////////
                        // List<TandAentity> le = new List<TandAentity>();
                        //int outresult = outresult = TimeNAction.ReviseTandA(Convert.ToInt32(_lblID.Text), Convert.ToDateTime(_LBLClosureDT.Text), Convert.ToDateTime(_DP_TargetDate.SelectedDate.Value.ToString()), Convert.ToDateTime(_DP_StatusDate.SelectedDate.Value.ToString()), _tbStatusRemark.Text, _tbClosureRemark.Text.ToUpper(), _lblCurrentStatus.Text, _DDL_Status.SelectedItem.Text, statusChanged, Session["CookieConnection"].ToString());
                        int outresult = 0;

                        outresult = TimeNAction.ReviseTandA(Convert.ToInt32(_lblID.Text), Convert.ToDateTime(_LBLClosureDT.Text), Convert.ToDateTime(_DP_TargetDate.SelectedDate.Value.ToString()), Convert.ToDateTime("01-Jan-2014"), _tbStatusRemark.Text, _tbClosureRemark.Text.ToUpper(), _lblCurrentStatus.Text, _DDL_Status.SelectedItem.Text, statusChanged, Session["CookieConnection"].ToString());

                        ///////////get Logid/////////////////////////////
                        if (outresult > 0)
                        {
                            LogID = outresult;
                            /////////////////////////////////////////////////
                            TimeNAction.LogCollection(Session["LoginName"].ToString());
                            TimeNAction.USP_Update_In_Orderwise_ExClosure(Convert.ToInt32(_lblID.Text), DateTime.Parse(_DP_TargetDate.SelectedDate.Value.ToString()), DateTime.Parse("01-Jan-2014"), _DDL_Status.SelectedItem.Text, _tbStatusRemark.Text.ToUpper(), LogID, _tbClosureRemark.Text.ToUpper());


                        }
                        else

                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('Error in updation!!')", true);
                    }
                }
                if (countUpdates > 0)
                {
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('Records Updated Successfully.')", true);
                    //bindGrid(HeadTargetDate,"all");
                    bindGrid(DateTime.Now, hdnfilterType.Value);
                    return;
                }
            }
            else
            {
                Response.Redirect("../Default.aspx");
            }
            #endregion

            strChkStatusDate = "";
        }
    }

    protected void BTN_Completion_click(object sender, EventArgs e)
    {
        strChkStatusDate = "";
        ChkStatusDate();

        if (strChkStatusDate != "")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('Please select Status Date.')", true);
        }
        else
        {
            #region Previous Code
            if (Session["CookieConnection"] != null)
            {
                int countUpdates = 0;
                int LogID = 0;
                foreach (Telerik.Web.UI.GridDataItem rw in GV_TandA.MasterTableView.Items)
                {
                    CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
                    if (_chkSelect.Checked)
                    {
                        countUpdates++;
                        Label _lblID = rw.FindControl("lbl_ID") as Label;
                        Label _lblCurrentStatus = rw.FindControl("lbl_Status") as Label;
                        if (_lblCurrentStatus.Text == "")
                        { _lblCurrentStatus.Text = "Not Started"; }
                        Telerik.Web.UI.RadTextBox _tbClosureRemark = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbClosureRemark");
                        Telerik.Web.UI.RadTextBox _tbStatusRemark = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRemarks");
                        DropDownList _DDL_Status = rw.FindControl("DDL_Status") as DropDownList;
                        Telerik.Web.UI.RadDatePicker _DP_StatusDate = rw.FindControl("DP_StatusDate") as Telerik.Web.UI.RadDatePicker;
                        Telerik.Web.UI.RadDatePicker DP_ExpCloserDt = rw.FindControl("DP_ExpCloserDt") as Telerik.Web.UI.RadDatePicker;
                        Telerik.Web.UI.RadDatePicker _DP_TargetDate = rw.FindControl("DP_TargetDate") as Telerik.Web.UI.RadDatePicker;
                        HiddenField _HDNdate = rw.FindControl("HD_Expon") as HiddenField;
                        Label _LBLClosureDT = rw.FindControl("lbl_ClosureDT") as Label;
                        bool statusChanged = false;
                        if (_DDL_Status.SelectedItem.Text == _lblCurrentStatus.Text)
                            statusChanged = false;
                        else statusChanged = true;
                        int outresult = 0;

                        outresult = TimeNAction.ReviseTandA(Convert.ToInt32(_lblID.Text), Convert.ToDateTime(_LBLClosureDT.Text), Convert.ToDateTime(_DP_TargetDate.SelectedDate.Value.ToString()), Convert.ToDateTime(_DP_StatusDate.SelectedDate.Value.ToString()), _tbStatusRemark.Text, _tbClosureRemark.Text.ToUpper(), _lblCurrentStatus.Text, _DDL_Status.SelectedItem.Text, statusChanged, Session["CookieConnection"].ToString());

                        ///////////get Logid/////////////////////////////
                        if (outresult > 0)
                        {
                            LogID = outresult;
                            /////////////////////////////////////////////////
                            TimeNAction.LogCollection(Session["LoginName"].ToString());
                            TimeNAction.USP_Update_Orderwise_On_Revised_Complete(Convert.ToInt32(_lblID.Text), DateTime.Parse("01-Jan-2000"), _DDL_Status.SelectedItem.Text, _tbStatusRemark.Text.ToUpper(), LogID, _tbClosureRemark.Text.ToUpper());
                        }
                        else
                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('Error in updation!!')", true);
                    }
                }
                if (countUpdates > 0)
                {
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('Records Updated Successfully.')", true);
                    bindGrid(DateTime.Now, hdnfilterType.Value);
                    return;
                }
            }
            else
            {
                Response.Redirect("../Default.aspx");
            }
            #endregion

            strChkStatusDate = "";
        }
    }

    protected void BTN_Save_click(object sender, EventArgs e)
    {
        strChkStatusDate = "";
        ChkStatusDate();

        if (strChkStatusDate != "")
        {
            ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('Please select Status Date.')", true);
        }
        else
        {
            #region Previous Code
            if (Session["CookieConnection"] != null)
            {
                int countUpdates = 0;
                int LogID = 0;
                foreach (Telerik.Web.UI.GridDataItem rw in GV_TandA.MasterTableView.Items)
                {
                    CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
                    if (_chkSelect.Checked)
                    {
                        countUpdates++;
                        Label _lblID = rw.FindControl("lbl_ID") as Label;
                        Label _lblCurrentStatus = rw.FindControl("lbl_Status") as Label;
                        if (_lblCurrentStatus.Text == "")
                        { _lblCurrentStatus.Text = "Not Started"; }
                        Telerik.Web.UI.RadTextBox _tbClosureRemark = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbClosureRemark");
                        Telerik.Web.UI.RadTextBox _tbStatusRemark = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRemarks");
                        DropDownList _DDL_Status = rw.FindControl("DDL_Status") as DropDownList;
                        Telerik.Web.UI.RadDatePicker _DP_StatusDate = rw.FindControl("DP_StatusDate") as Telerik.Web.UI.RadDatePicker;
                        Telerik.Web.UI.RadDatePicker DP_ExpCloserDt = rw.FindControl("DP_ExpCloserDt") as Telerik.Web.UI.RadDatePicker;
                        Telerik.Web.UI.RadDatePicker _DP_TargetDate = rw.FindControl("DP_TargetDate") as Telerik.Web.UI.RadDatePicker;
                        HiddenField _HDNdate = rw.FindControl("HD_Expon") as HiddenField;
                        Label _lblKeyNo = rw.FindControl("lblKeyNo") as Label;
                        LinkButton _lnkStyle = rw.FindControl("lnkStyle") as LinkButton;
                        Label LblActivity = rw.FindControl("LblActivity") as Label;

                        if (_tbClosureRemark.Text != "")
                        {
                            string str = " Select isnull(Fit_Lock,'N')  from Export_ORder Where Key_NUmber = '" + _lblKeyNo.Text + "'";

                            if (SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0].Rows[0][0].ToString() == "N" && LblActivity.Text == "PD FILE TRANSFER")
                            {
                                ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('First Complete FIT Closure Avg. Activity on Style " + _lnkStyle.Text + "')", true);
                                return;
                            }

                            if (SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0].Rows[0][0].ToString() == "N" && LblActivity.Text == "FIT CLOSURE AVG.")
                            {
                                ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('Enter FIT Closure Avg. on Style " + _lnkStyle.Text + "')", true);
                                return;
                            }
                        }

                        Label _LBLClosureDT = rw.FindControl("lbl_ClosureDT") as Label;
                        bool statusChanged = false;
                        if (_DDL_Status.SelectedItem.Text == _lblCurrentStatus.Text)
                            statusChanged = false;
                        else statusChanged = true;

                        //if (_DP_StatusDate.SelectedDate == null && (_DDL_Status.SelectedItem.Text != "Complete" || _DDL_Status.SelectedItem.Text == "Due") && _DDL_Status.SelectedItem.Text != "N/A")
                        //{
                        //    _DP_StatusDate.SelectedDate = DateTime.Now;
                        //}

                        /////////////insert into table/////////////////////
                        // List<TandAentity> le = new List<TandAentity>();
                        //int outresult = outresult = TimeNAction.ReviseTandA(Convert.ToInt32(_lblID.Text), Convert.ToDateTime(_LBLClosureDT.Text), Convert.ToDateTime(_DP_TargetDate.SelectedDate.Value.ToString()), Convert.ToDateTime(_DP_StatusDate.SelectedDate.Value.ToString()), _tbStatusRemark.Text, _tbClosureRemark.Text.ToUpper(), _lblCurrentStatus.Text, _DDL_Status.SelectedItem.Text, statusChanged, Session["CookieConnection"].ToString());
                        int outresult = 0;
                        if (_DP_StatusDate.SelectedDate != null)
                        {
                            outresult = TimeNAction.ReviseTandA(Convert.ToInt32(_lblID.Text), Convert.ToDateTime(_LBLClosureDT.Text), Convert.ToDateTime(_DP_TargetDate.SelectedDate.Value.ToString()), Convert.ToDateTime(_DP_StatusDate.SelectedDate.Value.ToString()), _tbStatusRemark.Text, _tbClosureRemark.Text.ToUpper(), _lblCurrentStatus.Text, _DDL_Status.SelectedItem.Text, statusChanged, Session["CookieConnection"].ToString());
                        }
                        else
                        {
                            outresult = ReviseTandAWithoutDate(Convert.ToInt32(_lblID.Text), Convert.ToDateTime(_LBLClosureDT.Text), Convert.ToDateTime(_DP_TargetDate.SelectedDate.Value.ToString()), _tbStatusRemark.Text, _tbClosureRemark.Text.ToUpper(), _lblCurrentStatus.Text, _DDL_Status.SelectedItem.Text, statusChanged, Session["CookieConnection"].ToString());
                        }

                        ///////////get Logid/////////////////////////////
                        if (outresult > 0)
                        {
                            LogID = outresult;
                            /////////////////////////////////////////////////
                            TimeNAction.LogCollection(Session["LoginName"].ToString());
                            if (_DDL_Status.SelectedItem.Text == "Complete")
                                // TimeNAction.Update_Orderwise_On_Complete(Convert.ToInt32(_lblID.Text), DateTime.Parse(_DP_TargetDate.SelectedDate.Value.ToString()), _DDL_Status.SelectedItem.Text, _tbStatusRemark.Text.ToUpper(), LogID, _tbClosureRemark.Text.ToUpper());
                                TimeNAction.Update_Orderwise_On_Complete(Convert.ToInt32(_lblID.Text), DateTime.Parse(_DP_StatusDate.SelectedDate.Value.ToString()), _DDL_Status.SelectedItem.Text, _tbStatusRemark.Text.ToUpper(), LogID, _tbClosureRemark.Text.ToUpper());
                            else if (_DDL_Status.SelectedItem.Text == "N/A")
                                // TimeNAction.Update_Orderwise_On_Complete(Convert.ToInt32(_lblID.Text), DateTime.Parse(_DP_TargetDate.SelectedDate.Value.ToString()), _DDL_Status.SelectedItem.Text, _tbStatusRemark.Text.ToUpper(), LogID, _tbClosureRemark.Text.ToUpper());
                                TimeNAction.Update_Orderwise_On_Complete(Convert.ToInt32(_lblID.Text), DateTime.Parse("01-Jan-2000"), _DDL_Status.SelectedItem.Text, _tbStatusRemark.Text.ToUpper(), LogID, _tbClosureRemark.Text.ToUpper());
                            else if (_DDL_Status.SelectedItem.Text == "Cancelled")
                                TimeNAction.Update_Orderwise_On_Cancel(Convert.ToInt32(_lblID.Text), DateTime.Parse(_DP_TargetDate.SelectedDate.Value.ToString()), "Cancelled", _tbStatusRemark.Text.ToUpper(), LogID, _tbClosureRemark.Text.ToUpper());
                            else
                            {
                                if (DP_ExpCloserDt.SelectedDate == null)
                                {
                                    TimeNAction.Update_Orderwise_Table(Convert.ToInt32(_lblID.Text), DateTime.Parse(_DP_TargetDate.SelectedDate.Value.ToString()), DateTime.Parse("01-01-2000"), _DDL_Status.SelectedItem.Text, _tbStatusRemark.Text.ToUpper(), LogID, _tbClosureRemark.Text.ToUpper());
                                }
                                else
                                    TimeNAction.Update_Orderwise_Table(Convert.ToInt32(_lblID.Text), DateTime.Parse(_DP_TargetDate.SelectedDate.Value.ToString()), DateTime.Parse(DP_ExpCloserDt.SelectedDate.Value.ToString()), _DDL_Status.SelectedItem.Text, _tbStatusRemark.Text.ToUpper(), LogID, _tbClosureRemark.Text.ToUpper());
                            }
                        }
                        else

                            ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('Error in updation!!')", true);
                    }
                }
                if (countUpdates > 0)
                {
                    ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('Records Updated Successfully.')", true);
                    //bindGrid(HeadTargetDate,"all");
                    bindGrid(DateTime.Now, hdnfilterType.Value);
                    return;
                }
            }
            else
            {
                Response.Redirect("../Default.aspx");
            }
            #endregion

            strChkStatusDate = "";
        }
    }

    protected void ChkStatusDate()
    {
        try
        {
            foreach (GridDataItem item in GV_TandA.Items)
            {
                if (((CheckBox)item.FindControl("CHK_Select")).Checked == true && ((DropDownList)item.FindControl("ddl_Status")).SelectedItem.Text == "Complete")
                {
                    RadDatePicker DP_StatusDate = (RadDatePicker)item.FindControl("DP_StatusDate");
                    if (Convert.ToString(DP_StatusDate.SelectedDate) == "")
                    {
                        DP_StatusDate.BackColor = System.Drawing.Color.Red;
                        strChkStatusDate = "exists";
                    }
                    else
                    {
                        if (DP_StatusDate.BorderColor == System.Drawing.Color.Red)
                        {
                            DP_StatusDate.BorderColor = System.Drawing.Color.Gray;
                        }
                    }
                }
            }
        }
        catch
        {
        }
    }

    //protected void OnAjaxUpdateRemark(object sender, Telerik.Web.UI.ToolTipUpdateEventArgs args)
    //{
    //    this.UpdateToolTip(args.Value, args.UpdatePanel,"Remarks");
    //}
    //public void UpdateToolTip(string elementID, UpdatePanel panel,string type)
    //{
    //   Control ctrl2 = Page.LoadControl("DescriptiveRemarks.ascx");
    //    panel.ContentTemplateContainer.Controls.Add(ctrl2);
    //    REM.DescriptiveRemarks remarks123 = (REM.DescriptiveRemarks)ctrl2;
    //    remarks123.RemarkID = Convert.ToInt32(elementID);

    //}
    protected void DDL_shipped_SelectedIndexChanged(object sender, EventArgs e)
    {
        //Telerik.Web.UI.GridItem cmdItem = GV_TandA.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.CommandItem)[0];
        //ImageButton btnAll = cmdItem.FindControl("btnAll") as ImageButton;
        //ImageButton btnComp = cmdItem.FindControl("btnComp") as ImageButton;
        //ImageButton btnPen = cmdItem.FindControl("btnPen") as ImageButton;

        if (hdnfilterType.Value == "all")
        {
            //bindGrid(HeadTargetDate, "all");
            bindGrid(DateTime.Now, "all");
            //hdnfilterType.Value = "all";
            //btnAll.ImageUrl = "~/TandAapproval/images/all-hover.png";
            //btnComp.ImageUrl = "~/TandAapproval/images/completed.png";
            //btnPen.ImageUrl = "~/TandAapproval/images/pending.png";

        }
        else if (hdnfilterType.Value == "completed")
        {
            //bindGrid(HeadTargetDate, "completed");
            bindGrid(DateTime.Now, "completed");
            //hdnfilterType.Value = "completed";
            //btnAll.ImageUrl = "~/TandAapproval/images/all.png";
            //btnComp.ImageUrl = "~/TandAapproval/images/completed-hover.png";
            //btnPen.ImageUrl = "~/TandAapproval/images/pending.png";
        }
        else if (hdnfilterType.Value == "pending")
        {
            //bindGrid(HeadTargetDate, "pending");
            bindGrid(DateTime.Now, "pending");
            //hdnfilterType.Value = "pending";
            //btnAll.ImageUrl = "~/TandAapproval/images/all.png";
            //btnComp.ImageUrl = "~/TandAapproval/images/completed.png";
            //btnPen.ImageUrl = "~/TandAapproval/images/pending-hover.png";
        }
    }
    //protected void btnAll_click(object sender, EventArgs e)
    //{
    //    Telerik.Web.UI.GridItem cmdItem = GV_TandA.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.CommandItem)[0];
    //    ImageButton btnAll = cmdItem.FindControl("btnAll") as ImageButton;
    //    btnAll.ImageUrl = "~/TandAapproval/images/all.png";
    //}
    protected void btnAll_click(object sender, ImageClickEventArgs e)
    {


        //bindGrid(HeadTargetDate, "all");
        bindGrid(DateTime.Now, "all");
        //Telerik.Web.UI.GridItem cmdItem = GV_TandA.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.CommandItem)[0];
        //ImageButton btnAll = cmdItem.FindControl("btnAll") as ImageButton;
        //ImageButton btnComp = cmdItem.FindControl("btnComp") as ImageButton;
        //ImageButton btnPen = cmdItem.FindControl("btnPen") as ImageButton;
        //btnAll.ImageUrl = "~/TandAapproval/images/all-hover.png";
        //btnComp.ImageUrl = "~/TandAapproval/images/completed.png";
        //btnPen.ImageUrl = "~/TandAapproval/images/pending.png";

        //hdnfilterType.Value = "all";



    }
    protected void btnComp_click(object sender, ImageClickEventArgs e)
    {

        //bindGrid(HeadTargetDate, "completed");
        bindGrid(DateTime.Now, "completed");
        //Telerik.Web.UI.GridItem cmdItem = GV_TandA.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.CommandItem)[0];
        //ImageButton btnAll = cmdItem.FindControl("btnAll") as ImageButton;
        //ImageButton btnComp = cmdItem.FindControl("btnComp") as ImageButton;
        //ImageButton btnPen = cmdItem.FindControl("btnPen") as ImageButton;
        //btnAll.ImageUrl = "~/TandAapproval/images/all.png";
        //btnComp.ImageUrl = "~/TandAapproval/images/completed-hover.png";
        //btnPen.ImageUrl = "~/TandAapproval/images/pending.png";
        //hdnfilterType.Value = "completed";


    }
    protected void btnPen_click(object sender, ImageClickEventArgs e)
    {

        //bindGrid(HeadTargetDate, "pending");
        bindGrid(DateTime.Now, "pending");
        //Telerik.Web.UI.GridItem cmdItem = GV_TandA.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.CommandItem)[0];
        //ImageButton btnAll = cmdItem.FindControl("btnAll") as ImageButton;
        //ImageButton btnComp = cmdItem.FindControl("btnComp") as ImageButton;
        //ImageButton btnPen = cmdItem.FindControl("btnPen") as ImageButton;
        //btnAll.ImageUrl = "~/TandAapproval/images/all.png";
        //btnComp.ImageUrl = "~/TandAapproval/images/completed.png";
        //btnPen.ImageUrl = "~/TandAapproval/images/pending-hover.png";
        //hdnfilterType.Value = "pending";

    }


    public static List<TandAentity> Bind_T_AND_A_REPORT_FOR_ADMIN_LOGIN_Completed(DateTime nowDate, string mycookieconnection, int UID, int ShippedValue, int Type)
    {
        List<TandAentity> Lst = new List<TandAentity>();
        using (RichaERPDataContext rep = new RichaERPDataContext())
        {
            var result = from p in rep.USP_GET_T_AND_A_REPORT_FOR_ADMIN(nowDate, mycookieconnection, UID, ShippedValue, Type,0)

                         // var result = from p in rep.USP_GET_T_AND_A_REPORT_FOR_ADMIN_LOGIN_NEW2(nowDate, mycookieconnection, UID)
                         where (p.status == "Complete" || p.status == "Approved" || p.status == "Done" || p.status == "Not Required")
                         select new TandAentity
                         {
                             ID = p.id,
                             Name = (p.name).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                             PONo = p.PONO,
                             EDP_NUMBER = p.EDPNO,
                             styleNo = p.STYLENO,
                             Quantity = p.QUANTITY.ToString(),
                             act_name = p.act_name,
                             TargetDate = Convert.ToDateTime(p.TARGETDATE),
                             Status = p.status,
                             Remarks = p.REMARK,
                             ClosureRemark = p.ClosureRemark,
                             PCDString = Convert.ToDateTime(p.PCD).ToString("dd-MM-yyyy"),
                             UserName = p.login,
                             statusDateRevised = Convert.ToDateTime(p.statusDateRevised),
                             StatusShipped = p.StatusShipped,
                             daysDelayed = Convert.ToInt32(p.DaysDelayed),
                             DaysDelayedStr = p.DaysDelayedStr,
                             StatusDtAllowed = Convert.ToDateTime(p.StatusDtAllowed),
                             DTTM = Convert.ToDateTime(p.DTTM),
                             Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt),
                             Brand = p.Brand,
                             KeyNo = p.Key_Number,
                             Color = p.Color,
                             Fit_Lock = p.Fit_Lock.ToString(),
                             DependAct = p.DependAct
                         };

            Lst = result.ToList();
            return Lst;
        }
    }

    public static List<TandAentity> Bind_T_AND_A_REPORT_FOR_ADMIN_LOGIN_Due(DateTime nowDate, string mycookieconnection, int UID, int ShippedValue, int Type)
    {
        List<TandAentity> Lst = new List<TandAentity>();
        using (RichaERPDataContext rep = new RichaERPDataContext())
        {

            var result = from p in rep.USP_GET_T_AND_A_REPORT_FOR_ADMIN(nowDate, mycookieconnection, UID, ShippedValue, Type,0)
                         orderby p.DaysDelayed descending
                         where (p.DaysDelayed <= 0 && p.status != "Complete" && p.status != "Approved" && p.status != "Done" && p.status != "Not Required")
                         select new TandAentity
                         {
                             ID = p.id,
                             Name = (p.name).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                             PONo = p.PONO,
                             EDP_NUMBER = p.EDPNO,
                             styleNo = p.STYLENO,
                             Quantity = p.QUANTITY.ToString(),
                             act_name = p.act_name,
                             TargetDate = Convert.ToDateTime(p.TARGETDATE),
                             Status = p.status,
                             Remarks = p.REMARK,
                             ClosureRemark = p.ClosureRemark,
                             PCDString = Convert.ToDateTime(p.PCD).ToString("dd-MM-yyyy"),
                             UserName = p.login,
                             statusDateRevised = Convert.ToDateTime(p.statusDateRevised),
                             StatusShipped = p.StatusShipped,
                             daysDelayed = Convert.ToInt32(p.DaysDelayed),
                             DaysDelayedStr = p.DaysDelayedStr,
                             StatusDtAllowed = Convert.ToDateTime(p.StatusDtAllowed),
                             Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt),
                             Brand = p.Brand,
                             KeyNo = p.Key_Number,
                             Color = p.Color,
                             DTTM = Convert.ToDateTime(p.DTTM),
                             TNA_ENTRY_DATE = Convert.ToDateTime(p.TNA_ENTRY_DATE),
                             Fit_Lock = p.Fit_Lock.ToString(),
                             DependAct = p.DependAct
                         };

            Lst = result.ToList();
            return Lst;
        }
    }


    public static List<TandAentity> Bind_T_AND_A_REPORT_FOR_ADMIN_LOGIN_Pending(DateTime nowDate, string mycookieconnection, int UID, int ShippedStatus, int Type)
    {
        List<TandAentity> Lst = new List<TandAentity>();
        using (RichaERPDataContext rep = new RichaERPDataContext())
        {
            var result = from p in rep.USP_GET_T_AND_A_REPORT_FOR_ADMIN(nowDate, mycookieconnection, UID, ShippedStatus, Type,0)
                         //var result = from p in rep.USP_GET_T_AND_A_REPORT_FOR_ADMIN_LOGIN_NEW2(nowDate, mycookieconnection, UID)
                         where (p.DaysDelayed > 0 && p.status != "Complete" && p.status != "Approved" && p.status != "Done" && p.status != "Not Required")
                         orderby p.DaysDelayed descending
                         select new TandAentity
                         {
                             ID = p.id,
                             Name = (p.name).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                             PONo = p.PONO,
                             EDP_NUMBER = p.EDPNO,
                             styleNo = p.STYLENO,
                             Quantity = p.QUANTITY.ToString(),
                             act_name = p.act_name,
                             TargetDate = Convert.ToDateTime(p.TARGETDATE),
                             Status = p.status,
                             Remarks = p.REMARK,
                             ClosureRemark = p.ClosureRemark,
                             PCDString = Convert.ToDateTime(p.PCD).ToString("dd-MM-yyyy"),
                             UserName = p.login,
                             statusDateRevised = Convert.ToDateTime(p.statusDateRevised),
                             StatusShipped = p.StatusShipped,
                             daysDelayed = Convert.ToInt32(p.DaysDelayed),
                             DaysDelayedStr = p.DaysDelayedStr,
                             Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt),
                             StatusDtAllowed = Convert.ToDateTime(p.StatusDtAllowed),
                             Brand = p.Brand,
                             KeyNo = p.Key_Number,
                             Color = p.Color,
                             DTTM = Convert.ToDateTime(p.DTTM),
                             TNA_ENTRY_DATE = Convert.ToDateTime(p.TNA_ENTRY_DATE),
                             Fit_Lock = p.Fit_Lock.ToString(),
                             DependAct = p.DependAct
                         };

            Lst = result.ToList();

            return Lst;
        }
    }


    public static List<TandAentity> Bind_T_AND_A_REPORT_ASST_USER_LOGIN_FORMLOAD_Completed(List<TandAentity> listOfMerchant, DateTime nowDate, string mycookieconnection, int ShippedValue, int Type)
    {
        List<TandAentity> Lst = new List<TandAentity>();
        using (RichaERPDataContext rep = new RichaERPDataContext())
        {
            foreach (var MID in listOfMerchant)
            {
                var result = from p in rep.USP_GET_T_AND_A_REPORT_FOR_USER(Convert.ToInt32(MID.user_nm), nowDate, mycookieconnection, ShippedValue, Type)
                             where (p.status == "Complete" || p.status == "Approved" || p.status == "Done" || p.status == "Not Required")
                             select new TandAentity
                             {
                                 ID = p.id,
                                 Name = (p.NAME).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 PONo = p.PONO,
                                 EDP_NUMBER = p.EDPNO,
                                 styleNo = p.STYLENO,
                                 Quantity = p.QUANTITY.ToString(),
                                 act_name = p.act_name,
                                 TargetDate = Convert.ToDateTime(p.TARGETDATE),
                                 Status = p.status,
                                 Remarks = p.REMARK,
                                 ClosureRemark = p.ClosureRemark,
                                 PCDString = Convert.ToDateTime(p.PCD).ToString("MMM dd yyyy"),
                                 statusDateRevised = Convert.ToDateTime(p.statusDateRevised),
                                 StatusShipped = p.StatusShipped,
                                 daysDelayed = Convert.ToInt32(p.DaysDelayed),
                                 DaysDelayedStr = p.DaysDelayedStr,
                                 StatusDtAllowed = Convert.ToDateTime(p.StatusDtAllowed),
                                 UserName = p.user,
                                 Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt),
                                 Brand = p.Brand,
                                 KeyNo = p.Key_Number,
                                 Color = p.Color,
                                 DTTM = Convert.ToDateTime(p.DTTM),
                                 TNA_ENTRY_DATE = Convert.ToDateTime(p.TNA_ENTRY_DATE),
                                 Fit_Lock = p.Fit_Lock.ToString(),
                                 DependAct = p.DependAct
                             };

                Lst.AddRange(result.ToList());
            }
            return Lst;
        }

    }

    public static List<TandAentity> Bind_T_AND_A_REPORT_ASST_USER_LOGIN_FORMLOAD_Pending(List<TandAentity> listOfMerchant, DateTime nowDate, string mycookieconnection, int ShippedValue, int Type)
    {

        List<TandAentity> Lst = new List<TandAentity>();
        using (RichaERPDataContext rep = new RichaERPDataContext())
        {
            foreach (var MID in listOfMerchant)
            {
                var result = from p in rep.USP_GET_T_AND_A_REPORT_FOR_USER(Convert.ToInt32(MID.user_nm), nowDate, mycookieconnection, ShippedValue, Type)
                             orderby p.DaysDelayed
                             where (p.DaysDelayed >= 0 && p.status != "Complete" && p.status != "Approved" && p.status != "Done" && p.status != "Not Required")
                             select new TandAentity
                             {
                                 ID = p.id,
                                 Name = (p.NAME).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 PONo = p.PONO,
                                 EDP_NUMBER = p.EDPNO,
                                 styleNo = p.STYLENO,
                                 Quantity = p.QUANTITY.ToString(),
                                 act_name = p.act_name,
                                 TargetDate = Convert.ToDateTime(p.TARGETDATE),
                                 Status = p.status,
                                 Remarks = p.REMARK,
                                 ClosureRemark = p.ClosureRemark,
                                 PCDString = Convert.ToDateTime(p.PCD).ToString("MMM dd yyyy"),
                                 statusDateRevised = Convert.ToDateTime(p.statusDateRevised),
                                 StatusShipped = p.StatusShipped,
                                 daysDelayed = Convert.ToInt32(p.DaysDelayed),
                                 DaysDelayedStr = p.DaysDelayedStr,
                                 StatusDtAllowed = Convert.ToDateTime(p.StatusDtAllowed),
                                 UserName = p.user,
                                 Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt),
                                 Brand = p.Brand,
                                 KeyNo = p.Key_Number,
                                 Color = p.Color,
                                 DTTM = Convert.ToDateTime(p.DTTM),
                                 TNA_ENTRY_DATE = Convert.ToDateTime(p.TNA_ENTRY_DATE),
                                 Fit_Lock = p.Fit_Lock.ToString(),
                                 DependAct = p.DependAct
                             };

                Lst.AddRange(result.ToList());
            }
            return Lst;
        }

    }

    public static List<TandAentity> Bind_T_AND_A_REPORT_ASST_USER_LOGIN_FORMLOAD_Due(List<TandAentity> listOfMerchant, DateTime nowDate, string mycookieconnection, int ShippedValue, int Type)
    {

        List<TandAentity> Lst = new List<TandAentity>();
        using (RichaERPDataContext rep = new RichaERPDataContext())
        {
            foreach (var MID in listOfMerchant)
            {
                var result = from p in rep.USP_GET_T_AND_A_REPORT_FOR_USER(Convert.ToInt32(MID.user_nm), nowDate, mycookieconnection, ShippedValue, Type)
                             orderby p.DaysDelayed
                             where (p.DaysDelayed < 0 && p.status != "Complete" && p.status != "Approved" && p.status != "Done" && p.status != "Not Required")
                             select new TandAentity
                             {
                                 ID = p.id,
                                 Name = (p.NAME).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 PONo = p.PONO,
                                 EDP_NUMBER = p.EDPNO,
                                 styleNo = p.STYLENO,
                                 Quantity = p.QUANTITY.ToString(),
                                 act_name = p.act_name,
                                 TargetDate = Convert.ToDateTime(p.TARGETDATE),
                                 Status = p.status,
                                 Remarks = p.REMARK,
                                 ClosureRemark = p.ClosureRemark,
                                 PCDString = Convert.ToDateTime(p.PCD).ToString("MMM dd yyyy"),
                                 statusDateRevised = Convert.ToDateTime(p.statusDateRevised),
                                 StatusShipped = p.StatusShipped,
                                 daysDelayed = Convert.ToInt32(p.DaysDelayed),
                                 DaysDelayedStr = p.DaysDelayedStr,
                                 StatusDtAllowed = Convert.ToDateTime(p.StatusDtAllowed),
                                 UserName = p.user,
                                 Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt),
                                 Brand = p.Brand,
                                 KeyNo = p.Key_Number,
                                 Color = p.Color,
                                 DTTM = Convert.ToDateTime(p.DTTM),
                                 TNA_ENTRY_DATE = Convert.ToDateTime(p.TNA_ENTRY_DATE),
                                 Fit_Lock = p.Fit_Lock.ToString(),
                                 DependAct = p.DependAct
                             };

                Lst.AddRange(result.ToList());
            }
            return Lst;
        }

    }


    public static List<TandAentity> FillDataForLoggedInUserAtFormLoad_Completed(int UID, DateTime nowDate, string mycookieconnection, int ShippedValue, int Type)
    {

        List<TandAentity> Lst = new List<TandAentity>();
        using (RichaERPDataContext rep = new RichaERPDataContext())
        {
            var result = from p in rep.USP_GET_T_AND_A_REPORT_FOR_USER(UID, nowDate, mycookieconnection, ShippedValue, Type)
                         where (p.status == "Complete" || p.status == "Approved" || p.status == "Done" || p.status == "Not Required")
                         select new TandAentity
                         {
                             ID = p.id,
                             Name = (p.NAME).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                             PONo = p.PONO,
                             EDP_NUMBER = p.EDPNO,
                             styleNo = p.STYLENO,
                             Quantity = p.QUANTITY.ToString(),
                             act_name = p.act_name,
                             TargetDate = Convert.ToDateTime(p.TARGETDATE),
                             Status = p.status,
                             Remarks = p.REMARK,
                             ClosureRemark = p.ClosureRemark,
                             PCDString = Convert.ToDateTime(p.PCD).ToString("MMM dd yyyy"),
                             statusDateRevised = Convert.ToDateTime(p.statusDateRevised),
                             StatusShipped = p.StatusShipped,
                             daysDelayed = Convert.ToInt32(p.DaysDelayed),
                             DaysDelayedStr = p.DaysDelayedStr,
                             StatusDtAllowed = Convert.ToDateTime(p.StatusDtAllowed),
                             UserName = p.user,
                             Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt),
                             Brand = p.Brand,
                             KeyNo = p.Key_Number,
                             Color = p.Color,
                             DTTM = Convert.ToDateTime(p.DTTM),
                             TNA_ENTRY_DATE = Convert.ToDateTime(p.TNA_ENTRY_DATE),
                             DependAct = p.DependAct
                         };

            Lst.AddRange(result.ToList());
        }
        return Lst;
    }

    public static List<TandAentity> FillDataForLoggedInUserAtFormLoad_Due(int UID, DateTime nowDate, string mycookieconnection, int ShippedValue, int Type)
    {

        List<TandAentity> Lst = new List<TandAentity>();
        using (RichaERPDataContext rep = new RichaERPDataContext())
        {
            var result = from p in rep.USP_GET_T_AND_A_REPORT_FOR_USER(UID, nowDate, mycookieconnection,ShippedValue,Type)
                         where (p.DaysDelayed <= 0 && p.status != "Complete" && p.status != "Approved" && p.status != "Done" && p.status != "Not Required")
                         select new TandAentity
                         {
                             ID = p.id,
                             Name = (p.NAME).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                             PONo = p.PONO,
                             EDP_NUMBER = p.EDPNO,
                             styleNo = p.STYLENO,
                             Quantity = p.QUANTITY.ToString(),
                             act_name = p.act_name,
                             TargetDate = Convert.ToDateTime(p.TARGETDATE),
                             Status = p.status,
                             Remarks = p.REMARK,
                             ClosureRemark = p.ClosureRemark,
                             PCDString = Convert.ToDateTime(p.PCD).ToString("MMM dd yyyy"),
                             statusDateRevised = Convert.ToDateTime(p.statusDateRevised),
                             StatusShipped = p.StatusShipped,
                             daysDelayed = Convert.ToInt32(p.DaysDelayed),
                             DaysDelayedStr = p.DaysDelayedStr,
                             StatusDtAllowed = Convert.ToDateTime(p.StatusDtAllowed),
                             UserName = p.user,
                             Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt),
                             Brand = p.Brand,
                             KeyNo = p.Key_Number,
                             Color = p.Color,
                             DTTM = Convert.ToDateTime(p.DTTM),
                             TNA_ENTRY_DATE = Convert.ToDateTime(p.TNA_ENTRY_DATE),
                             DependAct = p.DependAct
                         };

            Lst.AddRange(result.ToList());
        }
        return Lst;
    }

    public static List<TandAentity> FillDataForLoggedInUserAtFormLoad_Pending(int UID, DateTime nowDate, string mycookieconnection, int ShippedValue, int Type)
    {

        List<TandAentity> Lst = new List<TandAentity>();
        using (RichaERPDataContext rep = new RichaERPDataContext())
        {
            var result = from p in rep.USP_GET_T_AND_A_REPORT_FOR_USER(UID, nowDate, mycookieconnection, ShippedValue, Type)
                         where (p.DaysDelayed > 0 && p.status != "Complete" && p.status != "Approved" && p.status != "Done" && p.status != "Not Required")
                         select new TandAentity
                         {
                             ID = p.id,
                             Name = (p.NAME).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                             PONo = p.PONO,
                             EDP_NUMBER = p.EDPNO,
                             styleNo = p.STYLENO,
                             Quantity = p.QUANTITY.ToString(),
                             act_name = p.act_name,
                             TargetDate = Convert.ToDateTime(p.TARGETDATE),
                             Status = p.status,
                             Remarks = p.REMARK,
                             ClosureRemark = p.ClosureRemark,
                             PCDString = Convert.ToDateTime(p.PCD).ToString("MMM dd yyyy"),
                             statusDateRevised = Convert.ToDateTime(p.statusDateRevised),
                             StatusShipped = p.StatusShipped,
                             daysDelayed = Convert.ToInt32(p.DaysDelayed),
                             DaysDelayedStr = p.DaysDelayedStr,
                             StatusDtAllowed = Convert.ToDateTime(p.StatusDtAllowed),
                             UserName = p.user,
                             Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt),
                             Brand = p.Brand,
                             KeyNo = p.Key_Number,
                             Color = p.Color,
                             DTTM = Convert.ToDateTime(p.DTTM),
                             TNA_ENTRY_DATE = Convert.ToDateTime(p.TNA_ENTRY_DATE),
                             DependAct = p.DependAct
                         };
            Lst.AddRange(result.ToList());
        }
        return Lst;
    }

    public static DataTable GetColorName()
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect = "Select * from tbl_colorName";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }
    public static int ReviseTandAWithoutDate(int orderWiseID, DateTime TarGetDate, DateTime ReviseDate,
        string StatusRemark, string APDReason, string CurrentStatus, string CurrentUpdatedStatus, bool StatusChanged, string compcode)
    {

        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[15];

            paramsToStore[0] = new SqlParameter("@OrderWiseID", SqlDbType.Int);
            paramsToStore[0].Value = orderWiseID;
            paramsToStore[1] = new SqlParameter("@BuyerID", SqlDbType.Int);
            paramsToStore[1].Value = 0;
            paramsToStore[2] = new SqlParameter("@StyleID", SqlDbType.Int);
            paramsToStore[2].Value = 0;
            paramsToStore[3] = new SqlParameter("@KeyNumber", SqlDbType.VarChar);
            paramsToStore[3].Size = 30;
            paramsToStore[3].Value = "";
            paramsToStore[4] = new SqlParameter("@PoNumber", SqlDbType.VarChar);
            paramsToStore[4].Size = 30;
            paramsToStore[4].Value = "";
            paramsToStore[5] = new SqlParameter("@TarGetDate", SqlDbType.SmallDateTime);
            paramsToStore[5].Value = TarGetDate;

            paramsToStore[6] = new SqlParameter("@ReviseDate", SqlDbType.SmallDateTime);
            paramsToStore[6].Value = ReviseDate;
            paramsToStore[7] = new SqlParameter("@ActivityID", SqlDbType.Int);
            paramsToStore[7].Value = 0;
            paramsToStore[8] = new SqlParameter("@StatusRemark", SqlDbType.VarChar);
            paramsToStore[8].Size = 500;
            paramsToStore[8].Value = StatusRemark.Replace("'", "''");
            paramsToStore[9] = new SqlParameter("@APDReason", SqlDbType.VarChar);
            paramsToStore[9].Size = 500;
            paramsToStore[9].Value = APDReason.Replace("'", "''");
            paramsToStore[10] = new SqlParameter("@CurrentStatus", SqlDbType.VarChar);
            paramsToStore[10].Size = 50;
            paramsToStore[10].Value = CurrentStatus.Replace("'", "''");
            paramsToStore[11] = new SqlParameter("@CurrentUpdatedStatus", SqlDbType.VarChar);
            paramsToStore[11].Size = 50;
            paramsToStore[11].Value = CurrentUpdatedStatus.Replace("'", "''");
            paramsToStore[12] = new SqlParameter("@StatusChanged", SqlDbType.Bit);
            paramsToStore[12].Value = StatusChanged;
            paramsToStore[13] = new SqlParameter("@compcode", SqlDbType.VarChar);
            paramsToStore[13].Size = 50;
            paramsToStore[13].Value = compcode.Replace("'", "''");
            paramsToStore[14] = new SqlParameter("@id", SqlDbType.Int);
            paramsToStore[14].Direction = ParameterDirection.Output;

            int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "USP_InsertRevised_T_and_A_NEW_WithoutRevDate", paramsToStore);
            if (a > 0)
            {
                int i = Convert.ToInt32(paramsToStore[14].Value.ToString());
                return i;
            }
            else
                return 0;
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
            return 0;
        }

    }

    protected void BtnDue_Click(object sender, EventArgs e)
    {
        RadDatePicker DP_CompairDt = (RadDatePicker)(((Button)sender).Parent.FindControl("DP_CompairDt"));
        bindGrid(DP_CompairDt.SelectedDate.Value, "due");
        hdnfilterType.Value = "due";
    }
    protected void BtnDelayed_Click(object sender, EventArgs e)
    {
        bindGrid(DateTime.Now, "pending");
        //Telerik.Web.UI.GridItem cmdItem = GV_TandA.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.CommandItem)[0];
        //ImageButton btnAll = cmdItem.FindControl("btnAll") as ImageButton;
        //ImageButton btnComp = cmdItem.FindControl("btnComp") as ImageButton;
        //ImageButton btnPen = cmdItem.FindControl("btnPen") as ImageButton;
        //btnAll.ImageUrl = "~/TandAapproval/images/all.png";
        //btnComp.ImageUrl = "~/TandAapproval/images/completed.png";
        //btnPen.ImageUrl = "~/TandAapproval/images/pending-hover.png";
        hdnfilterType.Value = "pending";
    }
    protected void BtnComplete_Click(object sender, EventArgs e)
    {
        bindGrid(DateTime.Now, "completed");
        //Telerik.Web.UI.GridItem cmdItem = GV_TandA.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.CommandItem)[0];
        //ImageButton btnAll = cmdItem.FindControl("btnAll") as ImageButton;
        //ImageButton btnComp = cmdItem.FindControl("btnComp") as ImageButton;
        //ImageButton btnPen = cmdItem.FindControl("btnPen") as ImageButton;
        //btnAll.ImageUrl = "~/TandAapproval/images/all.png";
        //btnComp.ImageUrl = "~/TandAapproval/images/completed-hover.png";
        //btnPen.ImageUrl = "~/TandAapproval/images/pending.png";
        hdnfilterType.Value = "completed";
    }

    protected void All_Click(object sender, EventArgs e)
    {
        bindGrid(DateTime.Now, "all");
        //Telerik.Web.UI.GridItem cmdItem = GV_TandA.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.CommandItem)[0];
        //ImageButton btnAll = cmdItem.FindControl("btnAll") as ImageButton;
        //ImageButton btnComp = cmdItem.FindControl("btnComp") as ImageButton;
        //ImageButton btnPen = cmdItem.FindControl("btnPen") as ImageButton;
        //btnAll.ImageUrl = "~/TandAapproval/images/all.png";
        //btnComp.ImageUrl = "~/TandAapproval/images/completed-hover.png";
        //btnPen.ImageUrl = "~/TandAapproval/images/pending.png";
        hdnfilterType.Value = "all";
    }

    protected void BtnChallan_Click(object sender, EventArgs e)
    {
        string Id = "0";
        if (ViewState["OrderIds"] != null)
            ViewState["OrderIds"] = Id;
        foreach (GridDataItem item in GV_TandA.Items)
        {
            if (((CheckBox)item.FindControl("CHK_Select")).Checked == true)
            {
                Id += "," + ((Label)item.FindControl("lbl_ID")).Text;

            }
        }

        ViewState["OrderIds"] = Id;

        string str = " Select distinct O.ID OrderID,P.Name,S.StyleNo,O.Key_No Key_Number,A.Act_Name,dbo.USER_RIGHT.[User],S.ID StyleID,P.ID BuyerID,A.ID ActID,USER_RIGHT.ID MerchID,Export_Order_Detail.Description from ORDERWISE O inner join Pty_mt P on O.Buyer = P.ID ";
        str += " inner Join Style S on S.ID  = O.Style_No inner Join ACTIVITY A on A.ID = O.Act_Name inner Join Export_Order on EXport_ORder.Key_NUmber = O.Key_No  inner Join EXport_Order_Detail on Export_Order_Detail.key_number =  EXport_ORder.Key_NUmber  left JOIN dbo.USER_RIGHT ON Export_Order.Merchandiser = dbo.USER_RIGHT.id ";
        str += " where O.ID in (" + Id + ") ";


        DataTable dt = new DataTable();

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, str).Tables[0];

        RadGrid1.DataSource = dt;
        RadGrid1.DataBind();

        ModalPopupExtender1.Show();
    }
    protected void Btnsave_Click(object sender, EventArgs e)
    {
        ChallanNo();

        string str = string.Empty;
        foreach (GridDataItem item in RadGrid1.Items)
        {
            if (Btnsave.Text == "Save")
            {
                str = " insert into (CompCode,ChallanType,ChallanNo,ChallanDt,Vendor,Buyer,Style,Key_number,ActivityID,Merchant,Type,Fab_Acc,Sample_Desc,Colour,Qty,UOM,Rate,Remarks,Status) ";
                str += " values('" + Session["CookieConnection"].ToString() + "','C','" + txtChallanNo.Text + "','" + txtChallanDt.Text + "', ";
                str += " " + ddlPartyName.SelectedValue + "," + item["BuyerID"].Text + "," + item["StyleID"].Text + ",'" + item["KeyNo"].Text + "'," + item["ActID"].Text + "," + item["MerchID"].Text + ",'Sample',";
                str += " 0,'" + item["Description"].Text + "',0," + ((TextBox)item.FindControl("txtChallanQty")).Text + "," + ((DropDownList)item.FindControl("ddlUOM")).SelectedValue + ",0,'" + ((TextBox)item.FindControl("txtChallanRemark")).Text + "','" + ddlStatus.SelectedValue + "' )";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                str = "Update ORderWise set ChallanNo = '" + txtChallanNo.Text + "' where ID =" + item["OrderID"].Text + " ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }

        }

        ChallanNo();
        RadGrid1.DataSource = null;

    }

    void ChallanNo()
    {
        DateTime D1 = Convert.ToDateTime(txtChallanDt.Text);
        DateTime D2 = Convert.ToDateTime(txtChallanDt.Text).AddYears(1);

        string str = "SELECT  'RC-SOC-'+ Replicate('0',5-len(isnull(max(substring(ChallanNo,8,5)),0)+1)) + cast(isnull(max(substring(ChallanNo,8,5)),0)+1 as varchar(6)) +'-'+cast(Right(Year(Min(ChallanDT)),2)  as varchar(2)) +'-'+cast(Right(Year(min(ChallanDT))+1,2)  as varchar(2))   from SampleOrderChallan  ";
        str += " WHERE ChallanType = 'C' And COMPCODE = '" + Session["CookieConnection"].ToString() + "' And ChallanDT >= '" + D1.ToString("dd-MMM-yyyy") + "' And ChallanDT <= '" + D2.ToString("dd-MMM-yyyy") + "' and lEFT(ChallanNo,7) = 'RC-SOC-' ";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, str).Tables[0];

        txtChallanNo.Text = dt.Rows[0][0].ToString();
    }
    protected void ddlPartyName_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void txtChallanDt_TextChanged(object sender, EventArgs e)
    {

    }
    protected void txtChallanNo_TextChanged(object sender, EventArgs e)
    {

    }
    protected void RadGrid1_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void RadGrid1_ItemDataBound(object sender, GridItemEventArgs e)
    {

        if (e.Item is GridDataItem)
        {
            GridDataItem dataItem = (GridDataItem)e.Item;
            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, "Select id,Units from Unit").Tables[0];
            DropDownList DDl = (DropDownList)dataItem.FindControl("ddlUOM");




            DDl.DataSource = dt;
            DDl.DataTextField = "Units";
            DDl.DataValueField = "id";
            DDl.DataBind();
            DDl.SelectedValue = "6";
        }
    }
    protected void BtnClose_Click(object sender, EventArgs e)
    {
        ViewState["OrderIds"] = null;
        if (BtnClose.Text == "Cancel")
        {
            txtChallanNo.Enabled = false;
            Btnsave.Enabled = true;
            BtnClose.Text = "Close";
            ChDetail.Visible = true;
            BtnPrint.Enabled = false;
            BtnAddMore.Enabled = true;
            ChallanNo();
            ModalPopupExtender1.Show();
        }

    }
    protected void BtnOpen_Click(object sender, EventArgs e)
    {
        BtnAddMore.Enabled = false;
        ChDetail.Visible = false;
        txtChallanNo.Enabled = true;
        Btnsave.Enabled = false;
        BtnClose.Text = "Cancel";
        BtnPrint.Enabled = true;
        ModalPopupExtender1.Show();
    }
    protected void BtnPrint_Click(object sender, EventArgs e)
    {
        if (txtChallanNo.Text == "")
            return;
        ReportDocument crystalReport = new ReportDocument();

        //Load crystal report made in design view
        crystalReport.Load(Server.MapPath("Rpt\\SampleChallan.rpt"));
        //Set DataBase Login Info
        crystalReport.SetDatabaseLogon
            ("sa", "$up3r", "192.168.41.19", ConfigurationManager.AppSettings["DBName"].ToString());

        crystalReport.Subreports[0].SetDatabaseLogon
            ("sa", "$up3r", "192.168.41.19", ConfigurationManager.AppSettings["DBName"].ToString());

        crystalReport.Subreports[1].SetDatabaseLogon
            ("sa", "$up3r", "192.168.41.19", ConfigurationManager.AppSettings["DBName"].ToString());

        //Provide parameter values

        crystalReport.SetParameterValue("COPY_NAME1", "2");
        crystalReport.SetParameterValue("COPY_NAME_1", "RECORD COPY");
        crystalReport.SetParameterValue("COPY_NAME_2", "RECORD COPY");
        crystalReport.SetParameterValue("CompCode", Session["CookieConnection"].ToString());
        crystalReport.SetParameterValue("ChallanNo", txtChallanNo.Text);
        crystalReport.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, true, txtChallanNo.Text);
    }

    protected void DDL_Status_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DropDownList DDL_Status = (DropDownList)sender;
            GridDataItem gvitem = (GridDataItem)DDL_Status.Parent.Parent;
            // ((CheckBox)gvitem.FindControl("CHK_Select")).Checked = true;
            //   AjaxControlToolkit.ModalPopupExtender modelPopup_StatusDate = ((AjaxControlToolkit.ModalPopupExtender)gvitem.FindControl("modelPopup_StatusDate"));

            if (DDL_Status.SelectedItem.Text == "Complete")
            {
                //modelPopup_StatusDate.Enabled = true;
                //  modelPopup_StatusDate.Show();
                //   Panel panelSD = ((Panel)gvitem.FindControl("Panel_StatusDate"));
                //DP_StatusDate  panelSD.BorderWidth.Equals(10);
                //   ((RadDatePicker)gvitem.FindControl("DP_StatusDate")).ClientEvents.OnPopupOpening = true;

                //   ((RadCalendar)gvitem.FindControl("CalDAte")).Visible = true;

                ((RadCalendar)gvitem.FindControl("CalDAte")).CssClass = "";

                ((ModalPopupExtender)gvitem.FindControl("modelPopup_StatusDate")).Show();


            }
            else
            {
                // modelPopup_StatusDate.Hide();
                // modelPopup_StatusDate.Enabled = false;

            }

        }
        catch
        {

        }

    }

    protected void tbRemarks_TextChanged(object sender, EventArgs e)
    {
        try
        {
            RadTextBox tbRemarks = (RadTextBox)sender;
            GridDataItem gvitem = (GridDataItem)tbRemarks.Parent.Parent;
            //   ((CheckBox)gvitem.FindControl("CHK_Select")).Checked = true;
        }
        catch
        {

        }
    }
    protected void DP_CompairDt_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
    {
        try
        {
            RadDatePicker DP_CompairDt = (RadDatePicker)sender;
            ViewState["DueDate"] = DP_CompairDt.SelectedDate.Value;

            bindGrid(DP_CompairDt.SelectedDate.Value, "due");

        }
        catch
        {

        }
    }
    protected void DP_StatusDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
    {
        try
        {
            RadDatePicker DP_StatusDate = (RadDatePicker)sender;
            GridDataItem gvitem = (GridDataItem)DP_StatusDate.Parent.Parent;
            //  ((CheckBox)gvitem.FindControl("CHK_Select")).Checked = true;
        }
        catch
        {

        }
    }

    protected void btn_ByOrder_Click(object sender, EventArgs e)
    {
        strchkFilteration = "BO";
        ViewState["OrderType"] = "BO";
        bindGrid(DateTime.Now, hdnfilterType.Value);
        // strchkFilteration = "";
    }

    protected void btnSampleOrer_Click(object sender, EventArgs e)
    {
        strchkFilteration = "SO";
        ViewState["OrderType"] = "SO";
        bindGrid(DateTime.Now, hdnfilterType.Value);
        //   strchkFilteration = "";
    }


    //protected void txtStatusDate_SelectedDateChanged1(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
    //{
    //    RadDatePicker txtStatusDate = (RadDatePicker)sender;
    //    GridDataItem gvitem = (GridDataItem)txtStatusDate.Parent.Parent.Parent;
    //    ((AjaxControlToolkit.ModalPopupExtender)gvitem.FindControl("modelPopup_StatusDate")).Hide();
    //}

    protected void btnOK_Click(object sender, EventArgs e)
    {
        Button btnOK = (Button)sender;
        GridDataItem gvitem = (GridDataItem)btnOK.Parent.Parent.Parent;
        if (((TextBox)gvitem.FindControl("txtStatusDate1")).Text != "")
        {
            ((RadDatePicker)gvitem.FindControl("DP_StatusDate")).SelectedDate = Convert.ToDateTime(((TextBox)gvitem.FindControl("txtStatusDate1")).Text);
            // ((RadDatePicker)gvitem.FindControl("DP_StatusDate")).SelectedDate = ((RadDatePicker)gvitem.FindControl("DP_StatusDate1")).SelectedDate;
        }
        AjaxControlToolkit.ModalPopupExtender modelPopup_StatusDate = ((AjaxControlToolkit.ModalPopupExtender)gvitem.FindControl("modelPopup_StatusDate"));
        modelPopup_StatusDate.Hide();
        modelPopup_StatusDate.Enabled = false;
        //}
        //else
        //{
        //    ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "openwindow('Please select Status Completion Date.')", true);
        //}
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Button btnCancel = (Button)sender;
        GridDataItem gvitem = (GridDataItem)btnCancel.Parent.Parent.Parent;
        AjaxControlToolkit.ModalPopupExtender modelPopup_StatusDate = ((AjaxControlToolkit.ModalPopupExtender)gvitem.FindControl("modelPopup_StatusDate"));
        modelPopup_StatusDate.Hide();
        modelPopup_StatusDate.Enabled = false;
    }
    protected void CalDAte_SelectionChanged(object sender, EventArgs e)
    {

    }

    protected void RadCalendar1_SelectionChanged(object sender, Telerik.Web.UI.Calendar.SelectedDatesEventArgs e)
    {
        RadCalendar CalDAte = (RadCalendar)sender;
        GridDataItem gvitem = (GridDataItem)CalDAte.Parent.Parent;
        ((RadDatePicker)gvitem.FindControl("DP_StatusDate")).SelectedDate = CalDAte.SelectedDate;
        //  CalDAte.Visible = false;
        ((RadCalendar)gvitem.FindControl("CalDAte")).CssClass = "Display";
        ((ModalPopupExtender)gvitem.FindControl("modelPopup_StatusDate")).Hide();
    }

    protected void GV_TandA_ItemCommand(object source, GridCommandEventArgs e)
    {
        if (e.CommandName == "style")
        {
            Session["KeyNumbers"] = e.CommandArgument.ToString().Substring(0, 7);
            string url = "../TandAapproval/TnAStatusPopup.aspx?key_Number=" + e.CommandArgument.ToString().Substring(0, 7) + "";
            string s = "window.open('" + url + "', 'popup_windowPro', 'width=850,height=600,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
            //////if("TNA REPORT")
            ////GGWebService WService = new GGWebService();
            ////DataTable dt = new DataTable();
            ////dt = WService.GetPermissions("TNA UPDATION", Session["LoginName"].ToString());

            ////DataView Dv = dt.DefaultView;

            ////Dv.RowFilter = " PermissionName = 'STYLE DETAIL' ";
            ////if (Dv.Count != 0)
            ////{
            url = "../Production/Report/LinePlan/LinePlan_SketchPopup.aspx?width=450&styleNo=&CurrentQty=0&CompCode=0&FDate=0&TDate=&Key_number=" + e.CommandArgument.ToString().Substring(0, 7) + " ";
            s = "window.open('" + url + "', 'popup_windowPro', 'width=650,height=450,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
            ////}
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
        }
    }

    public void SetPermision()
    {
        DataTable dt = new DataTable();
        dt = WService.GetPermissions("TNA UPDATION", Session["LoginName"].ToString());

        DataView Dv = dt.DefaultView;
        DataView Dv1 = dt.DefaultView;

        Dv.RowFilter = "PermissionName = 'CLEAR COMPLETION DT' ";
        Dv1.RowFilter = " PermissionName = 'CLEAR EXPECTED DT' ";
        foreach (GridCommandItem cmdItem in GV_TandA.MasterTableView.GetItems(GridItemType.CommandItem))
        {
            if (Dv.Count == 0)
                ((Button)cmdItem.FindControl("BTN_Completion")).Visible = false;
            else
                ((Button)cmdItem.FindControl("BTN_Completion")).Visible = true;

            if (Dv1.Count == 0)
                ((Button)cmdItem.FindControl("BTN_ExpectedCloser")).Visible = false;
            else
                ((Button)cmdItem.FindControl("BTN_ExpectedCloser")).Visible = true;
        }


    }
}

//public class MyCustomFilteringColumnCS : GridBoundColumn
//{
//    public MyCustomFilteringColumnCS()
//    {
//         public static string ConnectionString;    
//        //RadGrid will call this method when it initializes the controls inside the filtering item cells
//        protected override void SetupFilterControls(TableCell cell)
//        {
//            base.SetupFilterControls(cell);
//            cell.Controls.RemoveAt(0);
//            RadComboBox combo = new RadComboBox();
//            combo.ID = ("RadComboBox1" + this.UniqueName);
//            combo.ShowToggleImage = false;
//            combo.Skin = "Office2007";
//            combo.EnableLoadOnDemand = true;
//            combo.AutoPostBack = true;
//            combo.MarkFirstMatch = true;
//            combo.Height = Unit.Pixel(100);
//            combo.ItemsRequested += this.list_ItemsRequested;
//            combo.SelectedIndexChanged += this.list_SelectedIndexChanged;
//            cell.Controls.AddAt(0, combo);
//            cell.Controls.RemoveAt(1);
//        }
//        //RadGrid will cal this method when the value should be set to the filtering input control(s)
//        protected override void SetCurrentFilterValueToControl(TableCell cell)
//        {
//            base.SetCurrentFilterValueToControl(cell);
//            RadComboBox combo = (RadComboBox)cell.Controls[0];
//            if ((this.CurrentFilterValue != string.Empty))
//            {
//                combo.Text = this.CurrentFilterValue;
//            }
//        }
//        //RadGrid will cal this method when the filtering value should be extracted from the filtering input control(s)
//        protected override string GetCurrentFilterValueFromControl(TableCell cell)
//        {
//            RadComboBox combo = (RadComboBox)cell.Controls[0];
//            return combo.Text;
//        }
//        private void list_ItemsRequested(object o, RadComboBoxItemsRequestedEventArgs e)
//        {
//            ((RadComboBox)o).DataTextField = this.DataField;
//            ((RadComboBox)o).DataValueField = this.DataField;
//            ((RadComboBox)o).DataSource = GetDataTable("SELECT DISTINCT " + this.UniqueName + " FROM Customers WHERE " + this.UniqueName + " LIKE '" + e.Text + "%'");
//            ((RadComboBox)o).DataBind();
//        }
//        private void list_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
//        {
//            GridFilteringItem filterItem = (GridFilteringItem)((RadComboBox)o).NamingContainer;
//            if ((this.UniqueName == "Index"))
//            {
//                //this is filtering for integer column type
//                filterItem.FireCommandEvent("Filter", new Pair("EqualTo", this.UniqueName));
//            }
//            //filtering for string column type
//            filterItem.FireCommandEvent("Filter", new Pair("Contains", this.UniqueName));
//        }
//        public static DataTable GetDataTable(string query)
//        {
//            SqlConnection conn = new SqlConnection(ConnectionString);
//            SqlDataAdapter adapter = new SqlDataAdapter();
//            adapter.SelectCommand = new SqlCommand(query, conn);
//            DataTable myDataTable = new DataTable();
//            conn.Open();
//            try
//            {
//                adapter.Fill(myDataTable);
//            }
//            finally
//            {
//                conn.Close();
//            }
//            return myDataTable;
//        }
//    }
//}



