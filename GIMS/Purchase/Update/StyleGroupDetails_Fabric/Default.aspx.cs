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



public partial class Purchase_Update_StyleGroupDetailFabric_Default : System.Web.UI.Page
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
                GV_PODateReviseFab.DataSource = dt;
                GV_PODateReviseFab.DataBind();
            }

        }
    }

    protected void GV_PODateRevise_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        DataTable dt = new DataTable();
        if (Session["StyleGroupDetail"] != null)
        {
            dt = (DataTable)Session["StyleGroupDetail"];
        }
        GV_PODateReviseFab.DataSource = dt;
        GV_PODateReviseFab.DataBind();
    }

    protected override void OnPreRender(EventArgs e)
    {
        base.OnPreRender(e);
        ClientScriptManager objScript = Page.ClientScript;

        if (GV_PODateReviseFab.MasterTableView.Items.Count > 0)
        {
            int count = 0;
            foreach (Telerik.Web.UI.GridDataItem rw in GV_PODateReviseFab.MasterTableView.Items)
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
                    HiddenField _HdnExpON = rw.FindControl("HD_Expon2") as HiddenField;
                    HiddenField _HD_EndOn = rw.FindControl("HD_EndOn") as HiddenField;

                    objScript.RegisterArrayDeclaration("arrChk", String.Concat("'", _chSelect.ClientID, "'"));
                    objScript.RegisterArrayDeclaration("arrRevisedDt", String.Concat("'", _DPReviseDate.ClientID, "'"));
                    objScript.RegisterArrayDeclaration("arrRemark", String.Concat("'", _tbRemarks.ClientID, "'"));
                    objScript.RegisterArrayDeclaration("arrExpectedOn", String.Concat("'", _DPReviseStartDate.ClientID, "'"));
                    objScript.RegisterArrayDeclaration("arrOstart", String.Concat("'", _HdnExpON.ClientID, "'"));
                    objScript.RegisterArrayDeclaration("arrOend", String.Concat("'", _HD_EndOn.ClientID, "'"));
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

                TextBox lbl_Rate = (TextBox)rw.FindControl("txtRate");
                Label lbl_balance_qty = (Label)rw.FindControl("lbl_balance_qty");

                Label lbl_buyer = (Label)rw.FindControl("lbl_buyer");
                Label lbl_po_no = (Label)rw.FindControl("lbl_po_no");
                Label lbl_Item = (Label)rw.FindControl("lbl_Item");
                Label lbl_styleNo = (Label)rw.FindControl("lbl_styleNo");
                RadTextBox tbRemarks2 = (RadTextBox)rw.FindControl("tbRemarks2");
                DropDownList dd_RateCheck = (DropDownList)rw.FindControl("dd_RateCheck");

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

                if (lbl_EndDt.Visible == true)
                    str = "sp_UpdateFabFlow_AND_DelUpdation '" + lbl_po_no.Text + "','" + lbl_buyer.Text + "','" + lbl_Item.Text + "','" + SDate.ToString("dd/MMM/yyyy") + "','" + EDate.ToString("dd/MMM/yyyy") + "','" + lbl_StartDt.Text + "','" + lbl_EndDt.Text + "','" + _tbRemarks.Text.Replace("'", "") + "','" + Check + "','" + lbl_Rate.Text + "','" + lbl_balance_qty.Text + "','" + lbl_styleNo.Text + "','" + IsSDate + "','" + IsEDate + "','" + tbRemarks2.Text.Replace("'", "") + "','','','" + Convert.ToInt32(dd_RateCheck.SelectedValue) + "'";
                else
                    str = "sp_UpdateFabFlow_AND_DelUpdation '" + lbl_po_no.Text + "','" + lbl_buyer.Text + "','" + lbl_Item.Text + "','" + SDate.ToString("dd/MMM/yyyy") + "','" + SDate.ToString("dd/MMM/yyyy") + "','" + lbl_StartDtedit.SelectedDate.Value.ToString("dd/MMM/yyyy") + "','" + lbl_EndDtedit.SelectedDate.Value.ToString("dd/MMM/yyyy") + "','" + _tbRemarks.Text.Replace("'", "") + "','" + Check + "','" + lbl_Rate.Text + "','" + lbl_balance_qty.Text + "','" + lbl_styleNo.Text + "','" + IsSDate + "','" + IsEDate + "','" + tbRemarks2.Text.Replace("'", "") + "','','','" + Convert.ToInt32(dd_RateCheck.SelectedValue) + "'";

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
                string str_ClosePO = "sp_UpdatePOCloseFab '" + lbl_po_no.Text + "','" + lbl_buyer.Text + "','" + lbl_Item.Text + "','N'";
                int ret_ClosePO = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_ClosePO);
                #endregion
            }
        }
        if (countUpdates > 0)
        {
            ScriptManager.RegisterStartupScript(update2, GetType(), "Alert", "alert('Data Update Successfully.');", true);
        }
    }

    protected void GV_PODateReviseFab_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        GV_PODateReviseFab.DataSource = le;
    }

    protected void GV_PODateReviseFab_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            try
            {
                Label lbl_IsApproxRate = ((Label)e.Item.FindControl("lbl_IsApproxRate"));
                DropDownList dd_RateCheck = ((DropDownList)e.Item.FindControl("dd_RateCheck"));
                dd_RateCheck.SelectedValue = lbl_IsApproxRate.Text;
            }
            catch
            {
            }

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

    protected void GV_PODateReviseFab_ItemCommand(object source, GridCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "IMG_Fabric")
            {
                if (e.Item is GridDataItem)
                {
                    int rowindex = e.Item.ItemIndex;
                    string po_no = ((Label)e.Item.FindControl("lbl_po_no")).Text;
                    string Item1 = ((Label)e.Item.FindControl("lbl_Item")).Text;
                    string styleNo = ((Label)e.Item.FindControl("lbl_styleNo")).Text;
                    string balance_qty = ((Label)e.Item.FindControl("lbl_balance_qty")).Text;
                    string Ordered_qty = ((Label)e.Item.FindControl("LblOrdQty")).Text;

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


                    string[] al = new string[] { Key_Number, po_no, Session["CookieConnection"].ToString(), BuyerID, StyleID, ItemID, PrintID, ColorID, QualityID, Process, ProcessWF, Punitid, lbl_EndDt.Text, Item1, Ordered_qty, balance_qty };
                    Session["AllBreakup"] = al;

                    RadWindowManager4.Windows[0].VisibleOnPageLoad = true;

                }
            }
        }
        catch
        {
        }
    }
    protected void lbl_Remark2_Click(object sender, EventArgs e)
    {

    }
}
