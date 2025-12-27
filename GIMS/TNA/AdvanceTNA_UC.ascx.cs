using DataAccess;
using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class TNA_AdvanceTNA_UC : System.Web.UI.UserControl
{
    #region Declare Global Variable
    public static DataTable dtMain = new DataTable();
    public static DataTable dtFiltered = new DataTable();
    public static string Loginid;
    public static string Compcode = string.Empty;
    string strChkStatusDate = "";
    static List<TandAentity> le = new List<TandAentity>();
    #endregion
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session.Count == 0)
        {
            ScriptManager.RegisterStartupScript(UpdtPnlExpandableGrid, UpdtPnlExpandableGrid.GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
            return;
        }
        if (!IsPostBack)
        {

            // Loginid = "1019";
            // DDLPremises.SelectedItem.Text = "GG236";
            Compcode = Session["CookieConnection"].ToString();

            HDueStart.Value = "3";
            RdTNAAdvanced.DataSource = BindGrid();
            RdTNAAdvanced.DataBind();
            btn_ByOrder_Click(sender, e);

            if (Session["UserProfile"].ToString().ToUpper().Trim() == "ADMIN")
            {
                RdTNAAdvanced.MasterTableView.Columns[2].HeaderText = "Responsible";
                RdTNAAdvanced.MasterTableView.Rebind();
            }
            else
            {
                RdTNAAdvanced.MasterTableView.Columns[2].HeaderText = "User";
                RdTNAAdvanced.MasterTableView.Rebind();
            }

        }


    }
    #endregion
    #region BindGrid By Procedure
    public DataTable BindGrid()
    {
        string str = string.Empty;

        if (Session["UserProfile"].ToString().ToUpper().Trim() == "ADMIN")
        {
            str = "SP_OLTNA_ActivityBindGrid '" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + Compcode + "','" + int.Parse(Session["UID"].ToString()) + "'";

        }
        else
        {
            str = "SP_OLTNA_ActivityBindGridFor_SpecificUser '" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + Compcode + "'," + int.Parse(Session["UID"].ToString()) + "";
        }
        dtMain = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        dtFiltered = dtMain;
        return dtFiltered;
    }
    #endregion

    #region NeedDatasource
    protected void RdTNAAdvanced_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        RdTNAAdvanced.DataSource = dtMain;
    }
    #endregion
    #region Attach Tooltip on ItemdataBound
    protected void RdTNAAdvanced_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {

            Label LblActivity = (Label)e.Item.FindControl("LblActivity");
            HiddenField HDDTM = (HiddenField)e.Item.FindControl("HDDTM");
            HiddenField HTNAentry = (HiddenField)e.Item.FindControl("HTNAentry");
            DateTime ddEntryDate = DateTime.Parse(HTNAentry.Value);
            DateTime ddModified = DateTime.Parse(HDDTM.Value);
            Label _lblStatus = e.Item.FindControl("lbl_Status") as Label;
            HiddenField _HDstatus = e.Item.FindControl("HD_Status") as HiddenField;
            Telerik.Web.UI.RadDatePicker _dpTargetDT = e.Item.FindControl("DP_TargetDate") as Telerik.Web.UI.RadDatePicker;
            Telerik.Web.UI.RadDatePicker _dpStatusDT = e.Item.FindControl("DP_StatusDate") as Telerik.Web.UI.RadDatePicker;

            string TooltipText = string.Empty;
            if (ddModified.ToString("dd-MMM-yyyy HH:MM").Trim().ToUpper() != ddEntryDate.ToString("dd-MMM-yyyy HH:MM").Trim().ToUpper())
                TooltipText = "TNA Entry Date  :  " + ddEntryDate.ToString("dd-MMM-yyyy HH:MM") + "" + System.Environment.NewLine + System.Environment.NewLine + "Last modified  :  " + ddModified.ToString("dd-MMM-yyyy HH:MM") + "";
            else
                TooltipText = "TNA Entry Date  :  " + ddEntryDate.ToString("dd-MMM-yyyy HH:MM") + "" + System.Environment.NewLine + System.Environment.NewLine;
            LblActivity.ToolTip = TooltipText;
            DropDownList _ddlStatus = e.Item.FindControl("DDL_Status") as DropDownList;

            if ((e.Item.FindControl("DDL_Status") != null) && (e.Item.FindControl("lbl_Status") != null))
            {


                if (_lblStatus.Text != "")
                {
                    _ddlStatus.Items.FindByText(_lblStatus.Text).Selected = true;
                }
                else
                {
                    _ddlStatus.Items.FindByText("Not Started").Selected = true;
                }

                //_HDstatus.Value = _ddlStatus.SelectedItem.Text;
                //if (Session["UserProfile"].ToString() != "ADMIN")
                //{
                //    if (_lblStatus.Text == "Complete" || _lblStatus.Text == "Cancelled")
                //    {
                //        _ddlStatus.Enabled = false;
                //        _dpTargetDT.Enabled = false;
                //        _dpStatusDT.Enabled = false;

                //    }
                //}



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
            }
        }

        if (e.Item is GridCommandItem)
        {
            Label LblasON = e.Item.FindControl("LblasON") as Label;
            RadDatePicker DP_CompairDt = e.Item.FindControl("DP_CompairDt") as RadDatePicker;

            Button BtnDelayed = e.Item.FindControl("BtnDelayed") as Button;
            Button BtnDue = e.Item.FindControl("BtnDue") as Button;
            Button BtnComplete = e.Item.FindControl("BtnComplete") as Button;
            Button BtnAll = e.Item.FindControl("BtnAll") as Button;
            DropDownList DDLShippedStatus = e.Item.FindControl("DDLShippedStatus") as DropDownList;

            Button btn_ByOrder = e.Item.FindControl("btn_ByOrder") as Button;
            Button btnSampleOrer = e.Item.FindControl("btnSampleOrer") as Button;

            if (HSmlBO.Value == "0")
            {
                btn_ByOrder.CssClass = "ActiveBtn";
                btn_ByOrder.Text = "●Buyer Order";
                btnSampleOrer.Text = "Sample Order";
                btnSampleOrer.CssClass = "NormalBtn";
            }
            else
            {
                btn_ByOrder.CssClass = "NormalBtn";
                btnSampleOrer.CssClass = "ActiveBtn";
                btnSampleOrer.Text = "●Sample Order";
                btn_ByOrder.Text = "Buyer Order";
            }

            if (HDueStart.Value == "0")
            {
                LblasON.Visible = false;
                DP_CompairDt.Visible = false;
                BtnAll.CssClass = "ActiveBtn";
                BtnComplete.CssClass = "NormalBtn";
                BtnDue.CssClass = "NormalBtn";
                BtnDelayed.CssClass = "NormalBtn";
                BtnAll.Text = "●All";

            }
            else if (HDueStart.Value == "1")
            {
                LblasON.Visible = false;
                DP_CompairDt.Visible = false;
                BtnComplete.CssClass = "ActiveBtn";
                BtnAll.CssClass = "NormalBtn";
                BtnDue.CssClass = "NormalBtn";
                BtnDelayed.CssClass = "NormalBtn";
                BtnComplete.Text = "●Completed";

            }
            else if (HDueStart.Value == "2")
            {
                DP_CompairDt.SelectedDate = Convert.ToDateTime(HDueSelectedDate.Value);
                LblasON.Visible = true;
                DP_CompairDt.Visible = true;
                BtnDue.CssClass = "ActiveBtn";
                BtnComplete.CssClass = "NormalBtn";
                BtnAll.CssClass = "NormalBtn";
                BtnDelayed.CssClass = "NormalBtn";
                BtnDue.Text = "●Due";
            }

            else if (HDueStart.Value == "3")
            {
                LblasON.Visible = false;
                DP_CompairDt.Visible = false;
                BtnDelayed.CssClass = "ActiveBtn";
                BtnDue.CssClass = "NormalBtn";
                BtnComplete.CssClass = "NormalBtn";
                BtnAll.CssClass = "NormalBtn";
                BtnDelayed.Text = "●Delayed";

            }

            DDLShippedStatus.SelectedValue = HShippedStatus.Value;

        }
    }
    #endregion
    #region Open LinePlan_SketchPopup on Itemcommand
    protected void RdTNAAdvanced_ItemCommand(object source, GridCommandEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            ImageButton ImgBtn = (ImageButton)e.Item.FindControl("ImgBtn");
            if (e.CommandName == "StyleNoPopup")
            {
                string url = string.Empty;
                string s = string.Empty;
                url = "../Production/Report/LinePlan/LinePlan_SketchPopup.aspx?width=450&styleNo=&CurrentQty=0&CompCode=0&FDate=0&TDate=&Key_number=" + e.CommandArgument.ToString().Substring(0, 7) + " ";
                s = "window.open('" + url + "', 'popup_windowPro', 'width=650,height=450,left=100,top=50,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
                ScriptManager.RegisterStartupScript(UpdtPnlExpandableGrid, UpdtPnlExpandableGrid.GetType(), "script", s, true);

            }

            if (e.CommandName == "Expand")
            {
                e.Item.Expanded = true;
                ImgBtn.CommandName = "ExpandActive";
                ImgBtn.ImageUrl = "~/TandAapproval/images/Minus.png";
            }
            else if (e.CommandName == "ExpandActive")
            {
                e.Item.Expanded = false;
                ImgBtn.CommandName = "Expand";
                ImgBtn.ImageUrl = "~/TandAapproval/images/Plus1.png";
            }
        }
    }
    #endregion
    #region Get Premises Compcode By Style No
    public string GetCompcodeBYStyle(string StyleNo)
    {
        string compcode = string.Empty;
        string str = "Select top 1 isnull(P_Compcode,'') Compcode from EXPORT_ORDER EO Left Join Style S on Eo.Style=S.id Where S.STYLENO='" + StyleNo + "' and KEY_NUMBER not like 'SO%'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            return dt.Rows[0]["Compcode"].ToString();
        }
        else
            return "";
    }
    #endregion
    #region Detailed Table DataBind
    protected void RdTNAAdvanced_DetailTableDataBind(object source, GridDetailTableDataBindEventArgs e)
    {
        GridDataItem dataItem = (GridDataItem)e.DetailTableView.ParentItem;

        DataView Dv = new DataView();
        Dv = dtMain.DefaultView;
        string FilterStr = "1=1 ";
        switch (e.DetailTableView.Name)
        {

            case "AccDetails":
                {
                    string BuyerStyleGroup = dataItem.GetDataKeyValue("BuyerStyleGroup").ToString();

                    //for (int i = 0; i < e.DetailTableView.Items.Count; i++)
                    //{
                    //    DropDownList DDL_Status = (DropDownList)e.DetailTableView.Items[i].FindControl("DDL_Status");
                    //    DDL_Status.Attributes.Add("onchange", "ChkStatus('" + dataItem.ItemIndex + "')");
                    //}

                    //FilterStr += " and BuyerStyleGroup  Like '%" + BuyerStyleGr7oup + "%'";
                    FilterStr += " and BuyerStyleGroup = '" + BuyerStyleGroup + "'";
                    Dv.RowFilter = FilterStr;
                    //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                    e.DetailTableView.DataSource = Dv.ToTable();

                    break;
                }
        }
    }
    #endregion
    #region Button All
    protected void BtnAll_Click(object sender, EventArgs e)
    {

        HDueStart.Value = "0";

        RdTNAAdvanced.DataSource = null;
        RdTNAAdvanced.DataSource = FilteredSelectedData(dtMain, 0);// BindGrid();
        RdTNAAdvanced.DataBind();

    }
    #endregion
    #region Button Complete
    protected void BtnComplete_Click(object sender, EventArgs e)
    {
        HDueStart.Value = "1";
        dtFiltered = FilteredSelectedData(dtMain, 1);
        RdTNAAdvanced.DataSource = null;
        RdTNAAdvanced.DataSource = dtFiltered;
        RdTNAAdvanced.DataBind();
    }
    #endregion
    #region  Button Due
    protected void BtnDue_Click(object sender, EventArgs e)
    {
        HDueStart.Value = "2";

        dtFiltered = FilteredSelectedData(dtMain, 2);
        RdTNAAdvanced.DataSource = null;
        RdTNAAdvanced.DataSource = dtFiltered;
        RdTNAAdvanced.Rebind();
    }
    #endregion
    #region Button Delayed
    protected void BtnDelayed_Click(object sender, EventArgs e)
    {
        HDueStart.Value = "3";
        dtFiltered = FilteredSelectedData(dtMain, 3);
        RdTNAAdvanced.DataSource = null;
        RdTNAAdvanced.DataSource = dtFiltered;
        RdTNAAdvanced.DataBind();


    }
    #endregion
    #region Button Challan
    protected void BtnChallan_Click(object sender, EventArgs e)
    {
        Telerik.Web.UI.GridItem cmdItem = RdTNAAdvanced.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.CommandItem)[0];
        Label LblasON = cmdItem.FindControl("LblasON") as Label;
        RadDatePicker DP_CompairDt = cmdItem.FindControl("DP_CompairDt") as RadDatePicker;
        LblasON.Visible = false;
        DP_CompairDt.Visible = false;
    }
    #endregion
    #region Filter Method By Direct Filtering
    public DataTable FilteredSelectedData(DataTable dt, int ActControl)
    {
        DataTable dtt = new DataTable();
        if (dtMain.Rows.Count < 0)
        {
            BindGrid();
        }
        int i = 0;
        DataView Dv = new DataView();
        string FilterStr = "1=1 ";

        Telerik.Web.UI.GridItem cmdItem = RdTNAAdvanced.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.CommandItem)[0];
        RadDatePicker DP_CompairDt = cmdItem.FindControl("DP_CompairDt") as RadDatePicker;

        //if (TxtResponsibility.Text != "")
        //{
        //    FilterStr += " and Login Like '%" + TxtResponsibility.Text + "%'";
        //}
        //if (TxtBuyer.Text != "")
        //{
        //    FilterStr += " and name Like '%" + TxtBuyer.Text + "%'";
        //}
        //if (TxtStyleNo.Text != "")
        //{
        //    FilterStr += " and StyleNo Like '%" + TxtStyleNo.Text + "%'";
        //    i++;
        //}
        //if (TxtActivity.Text != "")
        //{
        //    FilterStr += " and Act_Name Like '%" + TxtActivity.Text + "%'";
        //    i++;
        //}
        //if (TxtPrintColor.Text != "")
        //{
        //    FilterStr += " and color Like '%" + TxtPrintColor.Text + "%'";
        //}

        if (Compcode != "0" || Compcode != "")
        {
            FilterStr += " and compcode = '" + Compcode + "'";
        }
        if (ActControl == 1)
        {
            FilterStr += " and Status in ('Complete','Approved','Done','Not Required')";
        }
        if (ActControl == 2)
        {
            FilterStr += " and DaysDelayed<0  and ChkDate<='" + Convert.ToDateTime(DP_CompairDt.SelectedDate).ToString("dd-MMM-yyyy") + "'  and Status Not in ('Complete','Approved','Done','Not Required')";
            HDueSelectedDate.Value = Convert.ToDateTime(DP_CompairDt.SelectedDate).ToString("dd-MMM-yyyy");
        }
        if (ActControl == 3 || HDueStart.Value == "3")
        {
            FilterStr += " and DaysDelayed>0 and Status not in ('Complete','Approved','Done','Not Required')";
        }



        if ( HSmlBO.Value == "1" ) //ActControl == 4)
        {
            FilterStr += " and KeyNo Like 'SO%'";
        }
        if ( HSmlBO.Value == "0" ) // ActControl == 5)
        {
            FilterStr += " and  not KeyNo  Like 'SO%'";
        }



        if (HShippedStatus.Value == "0")
        {
            FilterStr += " and StatusShipped  = 'Un Shipped'";
        }
        if (HShippedStatus.Value == "1")
        {
            FilterStr += " and StatusShipped  in('Shipped','Short Shipped')";
        }

        RdTNAAdvanced.MasterTableView.GroupsDefaultExpanded = false;
        if (i > 0)
            RdTNAAdvanced.MasterTableView.GroupsDefaultExpanded = true;       
        Dv = dt.DefaultView;       
        try
        {
            Dv.RowFilter = FilterStr;
            string[] a = { "BuyerStyleGroup", "Login", "Name", "StyleNo", "quantity" };
            dtt = Dv.ToTable(true, a);
            return dtt;
        }
        catch
        {
            return dtt;
        }
    }
    #endregion
    #region Save Button Event
    protected void BTN_Save_Click(object sender, EventArgs e)
    {

        if (Session.Count == 0)
        {
            ScriptManager.RegisterStartupScript(UpdtPnlExpandableGrid, UpdtPnlExpandableGrid.GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
            return;
        }

        strChkStatusDate = "";
        ChkStatusDate();

        if (strChkStatusDate != "")
        {
            ScriptManager.RegisterStartupScript(UpdtPnlExpandableGrid, UpdtPnlExpandableGrid.GetType(), "Alert", "alert('Please select Status Date.!!');", true);
        }
        else
        {
            int LogID = 0;
            int countUpdates = 0;
            foreach (GridDataItem item in RdTNAAdvanced.MasterTableView.Items)
            {
                GridTableView tableView = (GridTableView)item.ChildItem.NestedTableViews[0];

                foreach (GridDataItem childitem in tableView.GetItems(GridItemType.Item))
                {
                    CheckBox _chkSelect = (CheckBox)childitem.FindControl("CHK_Select");

                    if (_chkSelect.Checked)
                    {
                        countUpdates++;
                        Label _lblID = childitem.FindControl("lbl_ID") as Label;
                        Label _lblCurrentStatus = childitem.FindControl("lbl_Status") as Label;
                        if (_lblCurrentStatus.Text == "")
                        { _lblCurrentStatus.Text = "Not Started"; }
                        Telerik.Web.UI.RadTextBox _tbClosureRemark = (Telerik.Web.UI.RadTextBox)childitem.FindControl("tbClosureRemark");
                        Telerik.Web.UI.RadTextBox _tbStatusRemark = (Telerik.Web.UI.RadTextBox)childitem.FindControl("tbRemarks");
                        DropDownList _DDL_Status = childitem.FindControl("DDL_Status") as DropDownList;
                        Telerik.Web.UI.RadDatePicker _DP_StatusDate = childitem.FindControl("DP_StatusDate") as Telerik.Web.UI.RadDatePicker;
                        Telerik.Web.UI.RadDatePicker DP_ExpCloserDt = childitem.FindControl("DP_ExpCloserDt") as Telerik.Web.UI.RadDatePicker;
                        Telerik.Web.UI.RadDatePicker _DP_TargetDate = childitem.FindControl("DP_TargetDate") as Telerik.Web.UI.RadDatePicker;
                        HiddenField _HDNdate = childitem.FindControl("HD_Expon") as HiddenField;
                        Label _LBLClosureDT = childitem.FindControl("lbl_ClosureDT") as Label;
                        bool statusChanged = false;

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
                                TimeNAction.Update_Orderwise_On_Complete(Convert.ToInt32(_lblID.Text), DateTime.Parse(_DP_StatusDate.SelectedDate.Value.ToString()), _DDL_Status.SelectedItem.Text, _tbStatusRemark.Text.ToUpper(), LogID, _tbClosureRemark.Text.ToUpper());
                            else if (_DDL_Status.SelectedItem.Text == "N/A")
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
                            ScriptManager.RegisterStartupScript(UpdtPnlExpandableGrid, UpdtPnlExpandableGrid.GetType(), "Alert", "alert('Error in updation!!');", true);
                    }
                }
            }

            if (countUpdates > 0)
            {
                ScriptManager.RegisterStartupScript(UpdtPnlExpandableGrid, UpdtPnlExpandableGrid.GetType(), "Alert", "alert('Records Updated Successfully.');", true);
                //  bindGrid(DateTime.Now, hdnfilterType.Value);
                return;
            }
        }


    }
    #endregion
    #region Revised TandWithout Date Method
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
    #endregion
    #region Expected Closer Date Button
    protected void BTN_ExpectedCloser_Click(object sender, EventArgs e)
    {
        if (Session.Count == 0)
        {
            ScriptManager.RegisterStartupScript(UpdtPnlExpandableGrid, UpdtPnlExpandableGrid.GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
            return;
        }

        strChkStatusDate = "";
        ChkStatusDate();

        if (strChkStatusDate != "")
        {
            ScriptManager.RegisterStartupScript(UpdtPnlExpandableGrid, UpdtPnlExpandableGrid.GetType(), "Alert", "alert('Please select Status Date.');", true);

        }
        else
        {

            if (Session["CookieConnection"] != null)
            {
                int countUpdates = 0;
                int LogID = 0;
                foreach (GridDataItem item in RdTNAAdvanced.MasterTableView.Items)
                {
                    GridTableView tableView = (GridTableView)item.ChildItem.NestedTableViews[0];

                    foreach (GridDataItem childitem in tableView.GetItems(GridItemType.Item))
                    {
                        CheckBox _chkSelect = (CheckBox)childitem.FindControl("CHK_Select");
                        if (_chkSelect.Checked)
                        {
                            countUpdates++;
                            Label _lblID = childitem.FindControl("lbl_ID") as Label;
                            Label _lblCurrentStatus = childitem.FindControl("lbl_Status") as Label;
                            if (_lblCurrentStatus.Text == "")
                            { _lblCurrentStatus.Text = "Not Started"; }
                            Telerik.Web.UI.RadTextBox _tbClosureRemark = (Telerik.Web.UI.RadTextBox)childitem.FindControl("tbClosureRemark");
                            Telerik.Web.UI.RadTextBox _tbStatusRemark = (Telerik.Web.UI.RadTextBox)childitem.FindControl("tbRemarks");
                            DropDownList _DDL_Status = childitem.FindControl("DDL_Status") as DropDownList;
                            Telerik.Web.UI.RadDatePicker _DP_StatusDate = childitem.FindControl("DP_StatusDate") as Telerik.Web.UI.RadDatePicker;
                            Telerik.Web.UI.RadDatePicker DP_ExpCloserDt = childitem.FindControl("DP_ExpCloserDt") as Telerik.Web.UI.RadDatePicker;
                            Telerik.Web.UI.RadDatePicker _DP_TargetDate = childitem.FindControl("DP_TargetDate") as Telerik.Web.UI.RadDatePicker;
                            HiddenField _HDNdate = childitem.FindControl("HD_Expon") as HiddenField;
                            Label _LBLClosureDT = childitem.FindControl("lbl_ClosureDT") as Label;
                            bool statusChanged = false;
                            if (_DDL_Status.SelectedItem.Text == _lblCurrentStatus.Text)
                                statusChanged = false;
                            else statusChanged = true;

                            int outresult = 0;

                            outresult = TimeNAction.ReviseTandA(Convert.ToInt32(_lblID.Text), Convert.ToDateTime(_LBLClosureDT.Text), Convert.ToDateTime(_DP_TargetDate.SelectedDate.Value.ToString()), Convert.ToDateTime("01-Jan-2014"), _tbStatusRemark.Text, _tbClosureRemark.Text.ToUpper(), _lblCurrentStatus.Text, _DDL_Status.SelectedItem.Text, statusChanged, Session["CookieConnection"].ToString());

                            if (outresult > 0)
                            {
                                LogID = outresult;

                                TimeNAction.LogCollection(Session["LoginName"].ToString());


                                TimeNAction.USP_Update_In_Orderwise_ExClosure(Convert.ToInt32(_lblID.Text), DateTime.Parse(_DP_TargetDate.SelectedDate.Value.ToString()), DateTime.Parse("01-Jan-2014"), _DDL_Status.SelectedItem.Text, _tbStatusRemark.Text.ToUpper(), LogID, _tbClosureRemark.Text.ToUpper());

                            }
                            else
                                ScriptManager.RegisterStartupScript(UpdtPnlExpandableGrid, UpdtPnlExpandableGrid.GetType(), "Alert", "alert('Error in updation!!');", true);
                        }
                    }
                }

                if (countUpdates > 0)
                {
                    ScriptManager.RegisterStartupScript(UpdtPnlExpandableGrid, UpdtPnlExpandableGrid.GetType(), "Alert", "alert('Records Updated Successfully.');", true);

                    //bindGrid(HeadTargetDate,"all");
                    // bindGrid(DateTime.Now, hdnfilterType.Value);
                    return;
                }
            }
        }
    }
    #endregion
    #region Status Date change color change
    protected void ChkStatusDate()
    {
        try
        {
            foreach (GridDataItem item in RdTNAAdvanced.MasterTableView.Items)
            {
                GridTableView tableView = (GridTableView)item.ChildItem.NestedTableViews[0];

                foreach (GridDataItem childitem in tableView.GetItems(GridItemType.Item))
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
        }
        catch
        {
        }
    }
    #endregion
    #region Completetion click
    protected void BTN_Completion_Click(object sender, EventArgs e)
    {

        if (Session.Count == 0)
        {
            ScriptManager.RegisterStartupScript(UpdtPnlExpandableGrid, UpdtPnlExpandableGrid.GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
            return;
        }

        strChkStatusDate = "";
        ChkStatusDate();

        if (strChkStatusDate != "")
        {
            ScriptManager.RegisterStartupScript(UpdtPnlExpandableGrid, UpdtPnlExpandableGrid.GetType(), "Alert", "alert('Please select Status Date.');", true);
        }
        else
        {
            #region Previous Code
            if (Session["CookieConnection"] != null)
            {
                int countUpdates = 0;
                int LogID = 0;
                foreach (GridDataItem item in RdTNAAdvanced.MasterTableView.Items)
                {
                    GridTableView tableView = (GridTableView)item.ChildItem.NestedTableViews[0];

                    foreach (GridDataItem childitem in tableView.GetItems(GridItemType.Item))
                    {
                        CheckBox _chkSelect = (CheckBox)childitem.FindControl("CHK_Select");
                        if (_chkSelect.Checked)
                        {
                            countUpdates++;
                            Label _lblID = childitem.FindControl("lbl_ID") as Label;
                            Label _lblCurrentStatus = childitem.FindControl("lbl_Status") as Label;
                            if (_lblCurrentStatus.Text == "")
                            { _lblCurrentStatus.Text = "Not Started"; }
                            Telerik.Web.UI.RadTextBox _tbClosureRemark = (Telerik.Web.UI.RadTextBox)childitem.FindControl("tbClosureRemark");
                            Telerik.Web.UI.RadTextBox _tbStatusRemark = (Telerik.Web.UI.RadTextBox)childitem.FindControl("tbRemarks");
                            DropDownList _DDL_Status = childitem.FindControl("DDL_Status") as DropDownList;
                            Telerik.Web.UI.RadDatePicker _DP_StatusDate = childitem.FindControl("DP_StatusDate") as Telerik.Web.UI.RadDatePicker;
                            Telerik.Web.UI.RadDatePicker DP_ExpCloserDt = childitem.FindControl("DP_ExpCloserDt") as Telerik.Web.UI.RadDatePicker;
                            Telerik.Web.UI.RadDatePicker _DP_TargetDate = childitem.FindControl("DP_TargetDate") as Telerik.Web.UI.RadDatePicker;
                            HiddenField _HDNdate = childitem.FindControl("HD_Expon") as HiddenField;
                            Label _LBLClosureDT = childitem.FindControl("lbl_ClosureDT") as Label;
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
                                ScriptManager.RegisterStartupScript(UpdtPnlExpandableGrid, UpdtPnlExpandableGrid.GetType(), "Alert", "alert('Error in updation!!');", true);

                        }
                    }
                }
                if (countUpdates > 0)
                {
                    ScriptManager.RegisterStartupScript(UpdtPnlExpandableGrid, UpdtPnlExpandableGrid.GetType(), "Alert", "alert('Records Updated Successfully.');", true);

                    // bindGrid(DateTime.Now, hdnfilterType.Value);
                    return;
                }
            }

            #endregion

            strChkStatusDate = "";
        }
    }
    #endregion
    #region Buyer Order click
    protected void btn_ByOrder_Click(object sender, EventArgs e)
    {
        HSmlBO.Value = "0";
        dtFiltered = FilteredSelectedData(dtMain, 5);
        RdTNAAdvanced.DataSource = null;
        RdTNAAdvanced.DataSource = dtFiltered;
        RdTNAAdvanced.DataBind();
    }
    #endregion
    #region Sample Order Record Display *4 denote to Sample Order
    protected void btnSampleOrer_Click(object sender, EventArgs e)
    {
        HSmlBO.Value = "1";
        dtFiltered = FilteredSelectedData(dtMain, 4);
        RdTNAAdvanced.DataSource = null;
        RdTNAAdvanced.DataSource = dtFiltered;
        RdTNAAdvanced.DataBind();
    }
    #endregion
    #region Shipped Status Change
    protected void DDLShippedStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        //**********10-->Un shipped
        //**********11-->Shipped
        //**********12-->BOth

        Telerik.Web.UI.GridItem cmdItem = RdTNAAdvanced.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.CommandItem)[0];
        DropDownList DDLShippedStatus = cmdItem.FindControl("DDLShippedStatus") as DropDownList;

        if (DDLShippedStatus.SelectedValue == "0")
        {
            HShippedStatus.Value = "0";
            dtFiltered = FilteredSelectedData(dtMain, 10);

        }
        else if (DDLShippedStatus.SelectedValue == "1")
        {
            HShippedStatus.Value = "1";
            dtFiltered = FilteredSelectedData(dtMain, 11);

        }

        else if (DDLShippedStatus.SelectedValue == "2")
        {
            HShippedStatus.Value = "2";
            dtFiltered = FilteredSelectedData(dtMain, 12);

        }

        RdTNAAdvanced.DataSource = null;
        RdTNAAdvanced.DataSource = dtFiltered;
        RdTNAAdvanced.DataBind();
    }
    #endregion
    #region Due Date Selection Index Change
    protected void DP_CompairDt_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
    {

        HDueStart.Value = "2";
        dtFiltered = FilteredSelectedData(dtMain, 2);
        RdTNAAdvanced.DataSource = null;
        RdTNAAdvanced.DataSource = dtFiltered;
        RdTNAAdvanced.DataBind();
    }
    #endregion
    #region  Item Created Event
    protected void RdTNAAdvanced_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            //  GridDataItem itemS = (GridDataItem)e.Item;

            //  GridTableView tableView = (GridTableView)e.Item.OwnerTableView;

            //  DropDownList DDL_Status = (DropDownList)tableView.Items[1].FindControl("DDL_Status");

            //  DDL_Status.Attributes.Add("onchange", "ChkStatus('" + e.Item.ItemIndex + "')");
        }

    }
    #endregion
    #region  Change Status Change event
    protected void DDL_Status_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList DDL_Status = (DropDownList)sender;
        RadDatePicker DP_StatusDate = (RadDatePicker)DDL_Status.FindControl("DP_StatusDate");
        CheckBox CHK_Select = (CheckBox)DDL_Status.FindControl("CHK_Select");

        if (DDL_Status.SelectedValue == "1" && DP_StatusDate.SelectedDate.ToString() == "")
        {

            ScriptManager.RegisterStartupScript(UpdtPnlExpandableGrid, UpdtPnlExpandableGrid.GetType(), "Alert", "alert('Enter Completion Date First');", true);
        }
        CHK_Select.Checked = true;
    }
    #endregion
    #region Status Date Change Event
    protected void DP_StatusDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
    {
        RadDatePicker DP_StatusDate = (RadDatePicker)sender;
        // DropDownList DDL_Status = (DropDownList)DP_StatusDate.FindControl("DDL_Status");
        // CheckBox CHK_Select = (CheckBox)DP_StatusDate.FindControl("CHK_Select");
        // CHK_Select.Checked = true;

        GridDataItem gvitem = (GridDataItem)DP_StatusDate.Parent.Parent;
        ((CheckBox)gvitem.FindControl("CHK_Select")).Checked = true;
        DropDownList DDL_Status = (DropDownList)gvitem.FindControl("DDL_Status");
        DDL_Status.SelectedValue = "1";
        DDL_Status.Enabled = false;

    }
    #endregion
    #region Ex-Closer Date change Event
    protected void DP_ExpCloserDt_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
    {
        RadDatePicker DP_ExpCloserDt = (RadDatePicker)sender;
        GridDataItem gvitem = (GridDataItem)DP_ExpCloserDt.Parent.Parent;
        ((CheckBox)gvitem.FindControl("CHK_Select")).Checked = true;
        DropDownList DDL_Status = (DropDownList)gvitem.FindControl("DDL_Status");
        DDL_Status.Enabled = false;
    }
    #endregion
    protected void RdTNAAdvanced_PreRender(object sender, EventArgs e)
    {
        //  HideExpandColumnRecursive(RdTNAAdvanced.MasterTableView);
    }
    public void HideExpandColumnRecursive(GridTableView tableView)
    {
        GridItem[] nestedViewItems = tableView.GetItems(GridItemType.NestedView);
        foreach (GridNestedViewItem nestedViewItem in nestedViewItems)
        {
            foreach (GridTableView nestedView in nestedViewItem.NestedTableViews)
            {
                if (nestedView.Items.Count == 0)
                {
                    TableCell cell = nestedView.ParentItem["ExpandColumn"];

                    TableCell cell1 = nestedView.ParentItem["ActExpand"];

                    //cell.Controls[0].Visible = false;
                    // cell.Text = " ";
                    // nestedViewItem.Visible = false;
                }
                if (nestedView.HasDetailTables)
                {
                    HideExpandColumnRecursive(nestedView);
                }
            }
        }
    }
}