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


public partial class PPC_combined : System.Web.UI.Page
{
    static List<PPCEntity> le = new List<PPCEntity>();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if ((Session["CookieConnection"] != null) && (Session["LoginName"] != null))
            {
                getPermissions();
                bindGrid(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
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
        }
        else
        {
            Response.Redirect("../errorpage.aspx");
        }
    }
    private void bindGrid(string compcode, string LoginName)
    {
        try
        {
            //List<PPCEntity> le = new List<PPCEntity>();
            if (Session["UserProfile"].ToString() == "ADMIN")
            {
                le = PPC.BIND_SINGLE_FORM(compcode);
            } 
            else
            {
                le = PPC.BIND_SINGLE_FORM(compcode);
                //le = PPC.BIND_SINGLE_FORM_FOR_USER(compcode, LoginName);
            }
            GV_Combined.AllowCustomPaging = false;
            GV_Combined.DataSource = le;
            GV_Combined.DataBind();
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
        if (GV_Combined.MasterTableView.Items.Count > 0)
        {
            int count = 0;
            foreach (Telerik.Web.UI.GridDataItem rw in GV_Combined.MasterTableView.Items)
            {
                CheckBox _chSelect = rw.FindControl("CHK_Select") as CheckBox;
                if (_chSelect != null)
                {
                    count++;

                    Telerik.Web.UI.RadTextBox _tbSMV = (Telerik.Web.UI.RadTextBox)rw.FindControl("TB_SMV");
                    Telerik.Web.UI.RadTextBox _tbEff = (Telerik.Web.UI.RadTextBox)rw.FindControl("TB_Eff");
                    Telerik.Web.UI.RadDatePicker _DP_RevisedPCD = rw.FindControl("DP_RevisedPCD") as Telerik.Web.UI.RadDatePicker;
                    Telerik.Web.UI.RadDatePicker _DP_ProdEndDt = rw.FindControl("DP_ProdEndDt") as Telerik.Web.UI.RadDatePicker;


                    objScript.RegisterArrayDeclaration("arrChk", String.Concat("'", _chSelect.ClientID, "'"));
                    objScript.RegisterArrayDeclaration("arrSMV", String.Concat("'", _tbSMV.ClientID, "'"));
                    objScript.RegisterArrayDeclaration("arrEFF", String.Concat("'", _tbEff.ClientID, "'"));
                    objScript.RegisterArrayDeclaration("arrRevisedPCD", String.Concat("'", _DP_RevisedPCD.ClientID, "'"));
                    objScript.RegisterArrayDeclaration("arrProdEndDt", String.Concat("'", _DP_ProdEndDt.ClientID, "'"));
                }
            }
        }
    }
    protected void GV_Combined_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        List<PPCEntity> le = new List<PPCEntity>();
        if (Session["UserProfile"].ToString() == "ADMIN")
        {
            le = PPC.BIND_SINGLE_FORM(Session["CookieConnection"].ToString());
        }
        else
        {
            le = PPC.BIND_SINGLE_FORM(Session["CookieConnection"].ToString());
            
            // le = PPC.BIND_SINGLE_FORM_FOR_USER(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
        }
        GV_Combined.DataSource = le;
    }
    protected void BTN_UpdateGrid_Click(object sender, EventArgs e)
    {
        int countUpdates = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_Combined.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            Telerik.Web.UI.RadDatePicker _DPRevisedPCD = (Telerik.Web.UI.RadDatePicker)rw.FindControl("DP_RevisedPCD");
            Telerik.Web.UI.RadDatePicker _DPProdEndDT = (Telerik.Web.UI.RadDatePicker)rw.FindControl("DP_ProdEndDt");
            Telerik.Web.UI.RadTextBox _TBSMV = (Telerik.Web.UI.RadTextBox)rw.FindControl("TB_SMV");
            Telerik.Web.UI.RadTextBox _TBEff = (Telerik.Web.UI.RadTextBox)rw.FindControl("TB_Eff");
            Telerik.Web.UI.RadTextBox _TB_EDP_WISE_RATE = (Telerik.Web.UI.RadTextBox)rw.FindControl("TB_EDP_WISE_RATE");
            DropDownList _ddlApprox = (DropDownList)rw.FindControl("ddlApprox");

            if (_chkSelect.Checked)
            {
                string dpreviseddt = "01/01/1900", dpProdEndDt = "01/01/1900";
                if (_DPRevisedPCD.SelectedDate != null)
                {
                    dpreviseddt = _DPRevisedPCD.SelectedDate.Value.ToString();
                }
                if (_DPProdEndDT.SelectedDate != null)
                {
                    dpProdEndDt = _DPProdEndDT.SelectedDate.Value.ToString();
                }
                if (_TBEff.Text == "")
                {
                    _TBEff.Text = "0";
                }
                if (_TB_EDP_WISE_RATE.Text == "")
                {
                    _TB_EDP_WISE_RATE.Text = "0";
                }
                countUpdates++;

                PPC.UPDATE_SINGLE_FORM(rw.Cells[5].Text, rw.Cells[4].Text, dpreviseddt, _TBSMV.Text, _TBEff.Text, dpProdEndDt, _TB_EDP_WISE_RATE.Text, _ddlApprox.SelectedValue.ToString());
                TimeNAction.LogCollection(Session["LoginName"].ToString());
            }
        }
        if (countUpdates > 0)
        {
            bindGrid(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());

            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('Records Updated Successfully.');", true);
        }
    }

    protected void BTN_Excel_Click(object sender, ImageClickEventArgs e)
    {
        if (GV_Combined.Visible == true)
        {
            GV_Combined.ExportSettings.IgnorePaging = true;
            GV_Combined.ExportSettings.ExportOnlyData = true;
            GV_Combined.ExportSettings.OpenInNewWindow = true;
            GV_Combined.MasterTableView.ExportToCSV();
        }
    }
    protected void GV_Combined_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if ((e.Item.FindControl("ddlApprox") != null) && (e.Item.FindControl("lblApprox") != null))
        {
            DropDownList _ddlStatus = e.Item.FindControl("ddlApprox") as DropDownList;
            Label _lblApprox = e.Item.FindControl("lblApprox") as Label;
            if (_lblApprox.Text != "")
            {
                _ddlStatus.SelectedValue = _lblApprox.Text;
                //_ddlStatus.Items.FindByValue(_lblApprox.Text).Selected = true;
            }
        }

        if (e.Item.FindControl("DP_RevisedPCD") != null)
         {
             RadDatePicker _DP_RevisedPCD = e.Item.FindControl("DP_RevisedPCD") as RadDatePicker;
             if (_DP_RevisedPCD.SelectedDate == Convert.ToDateTime("1/1/1900 12:00:00 AM"))
             {
                 _DP_RevisedPCD.SelectedDate = null;
             }
         }
    }
    protected void GV_Combined_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
    {
        if (e.CommandName == "IMG_Group_Click")
        {
            List<PPCEntity> leGrpAcc = new List<PPCEntity>();
            int rowindex = (e.Item as Telerik.Web.UI.GridDataItem).ItemIndex;
            string style_No = (e.Item as Telerik.Web.UI.GridDataItem)["styleNo"].Text;
            leGrpAcc = le.FindAll(p => (p.styleNo.Equals(style_No)));
            Session["leGrpCombined"] = leGrpAcc;
            
            RadWindowManager1.Windows[0].VisibleOnPageLoad = true;
        }
    }

    protected void RadAjaxManager1_AjaxRequest(object sender, Telerik.Web.UI.AjaxRequestEventArgs e)
    {
        if (e.Argument == "Rebind")
        {
            Response.Redirect("combined.aspx");
        }
    }
}
