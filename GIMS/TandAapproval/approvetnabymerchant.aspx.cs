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

public partial class TandAapproval_approvetnabymerchant : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["LoginName"] != null)
            {
                getPermissions();
                bindGrid();
            }
            else
            {
                Response.Redirect("../default.aspx");
            }

        }
    }

    private void getPermissions()
    {
        DataTable dt = CommonFunction.GetAuthority(Session["LoginName"].ToString(), Page.Request.AppRelativeCurrentExecutionFilePath.Remove(0, 2).ToString());
        if (dt.Rows.Count > 0)
        {
            if ((dt.Rows[0].ItemArray[0].ToString() == "false") || (dt.Rows[0].ItemArray[0].ToString() == ""))
            {
                Response.Redirect("../errorpage.aspx");
            }
        }
        else Response.Redirect("../errorpage.aspx");
    }
    private void bindGrid()
    {
        try
        {
            if (Session["UserProfile"].ToString() != "ADMIN")
            {
                List<TandAentity> le = new List<TandAentity>();
                le = TimeNAction.GET_TNA_FOR_DISAPPROVED_BY_USER(Session["UID"].ToString(), DateTime.Now.Date, Session["CookieConnection"].ToString());
                GV_TandA.DataSource = le;
                GV_TandA.DataBind();
            }
            else
            {
                List<TandAentity> le = new List<TandAentity>();
                le = TimeNAction.DISPLAY_TNA_DISAPPROVED_BY_USER_TO_ADMIN(DateTime.Now.Date, Session["CookieConnection"].ToString());
                GV_TandA.DataSource = le;
                GV_TandA.DataBind();
            }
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
        foreach (Telerik.Web.UI.GridDataItem rw in GV_TandA.MasterTableView.Items)
        {
            CheckBox _chSelect = rw.FindControl("CHK_Select") as CheckBox;
            HiddenField _HD_OrderDate = (HiddenField)rw.FindControl("HD_OrderDate");
            Telerik.Web.UI.RadDatePicker _DP_TargetDate = rw.FindControl("DP_TargetDate") as Telerik.Web.UI.RadDatePicker;

            objScript.RegisterArrayDeclaration("arrChk", String.Concat("'", _chSelect.ClientID, "'"));
            objScript.RegisterArrayDeclaration("arrOrderDt", String.Concat("'", _HD_OrderDate.ClientID, "'"));
            objScript.RegisterArrayDeclaration("arrTargetDt", String.Concat("'", _DP_TargetDate.ClientID, "'"));
            
        }
        Telerik.Web.UI.GridHeaderItem headerItem = (Telerik.Web.UI.GridHeaderItem)GV_TandA.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.Header)[0];
        CheckBox _chkbxHead = (CheckBox)headerItem.FindControl("CHK_HeadSelect");
        objScript.RegisterArrayDeclaration("arrChkHead", String.Concat("'", _chkbxHead.ClientID, "'"));
        

    }

    protected void BTN_Approve_Click(object sender, EventArgs e)
    {

        TransactionDateUpdate();
    }


    private void TransactionDateUpdate()
    {
        int countUpdates = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_TandA.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            Label _lblEDP = (Label)rw.FindControl("lbl_EDPNo");
            Label _lblID = (Label)rw.FindControl("lbl_ID");
            Label _lblRemarks = (Label)rw.FindControl("lbl_Remarks");
            Telerik.Web.UI.RadDatePicker _DPTargetDT = (Telerik.Web.UI.RadDatePicker)rw.FindControl("DP_TargetDate");
            
            if (_chkSelect.Checked)
            {
                countUpdates++;
         TimeNAction.ChangeTargetDateAndResendToUser(_lblID.Text, _lblEDP.Text, _lblRemarks.Text, _DPTargetDT.SelectedDate.Value.ToString ());
            }
        }
        if (countUpdates > 0)
        {
            bindGrid();

            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('Target Date Approved By Merchant Successfully!');", true);

        }
    }
    
    
    protected void GV_TandA_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        if (Session["UserProfile"].ToString() != "ADMIN")
        {
            List<TandAentity> le = new List<TandAentity>();
            le = TimeNAction.GET_TNA_FOR_DISAPPROVED_BY_USER(Session["UID"].ToString(), DateTime.Now.Date, Session["CookieConnection"].ToString());
            GV_TandA.DataSource = le;
         }
        else
        {
            List<TandAentity> le = new List<TandAentity>();
            le = TimeNAction.DISPLAY_TNA_DISAPPROVED_BY_USER_TO_ADMIN(DateTime.Now.Date, Session["CookieConnection"].ToString());
            GV_TandA.DataSource = le;
        }

    }
}
