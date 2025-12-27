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

public partial class PPC_grp_combined : System.Web.UI.Page
{
    List<PPCEntity> le = new List<PPCEntity>();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["leGrpCombined"] != null)
            {
                le = (List<PPCEntity>)Session["leGrpCombined"];
                if ((Session["CookieConnection"] != null) && (Session["LoginName"] != null))
                {
                   bindGrid(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
                  Telerik.Web.UI.RadTextBox _TB_EDP_WISE_RATE = GV_Combined.MasterTableView.Items[0].FindControl("TB_EDP_WISE_RATE") as Telerik.Web.UI.RadTextBox;

                  DropDownList _ddlApprox = GV_Combined.MasterTableView.Items[0].FindControl("ddlApprox") as DropDownList;


                   Telerik.Web.UI.RadDatePicker _DP_RevisedPCD = GV_Combined.MasterTableView.Items[0].FindControl("DP_RevisedPCD") as Telerik.Web.UI.RadDatePicker;
                   Telerik.Web.UI.RadTextBox _TB_SMV = GV_Combined.MasterTableView.Items[0].FindControl("TB_SMV") as Telerik.Web.UI.RadTextBox;
                   Telerik.Web.UI.RadTextBox _TB_Eff = GV_Combined.MasterTableView.Items[0].FindControl("TB_Eff") as Telerik.Web.UI.RadTextBox;
                   Telerik.Web.UI.RadDatePicker _DP_ProdEndDt = GV_Combined.MasterTableView.Items[0].FindControl("DP_ProdEndDt") as Telerik.Web.UI.RadDatePicker;
                   TB_EDP_WISE_RATE.Text = _TB_EDP_WISE_RATE.Text;
                   ddlApprox.Items.FindByValue(_ddlApprox.Text).Selected = true;
                   DP_RevisedPCD.SelectedDate = _DP_RevisedPCD.SelectedDate;
                   TB_SMV.Text = _TB_SMV.Text;
                   TB_Eff.Text = _TB_Eff.Text;
                   DP_ProdEndDt.SelectedDate = _DP_ProdEndDt.SelectedDate;
                }
            }
        }
    }

    private void bindGrid(string compcode, string LoginName)
    {
        try
        {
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
                Telerik.Web.UI.GridHeaderItem headerItem = (Telerik.Web.UI.GridHeaderItem)GV_Combined.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.Header)[0];
                CheckBox _chkbxHead = (CheckBox)headerItem.FindControl("CHK_HeadSelect");
                if (_chkbxHead != null)
                {
                    objScript.RegisterArrayDeclaration("arrChkHead", String.Concat("'", _chkbxHead.ClientID, "'"));
                }
            }
        }
    }
    protected void GV_Combined_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
      
        GV_Combined.DataSource = le;
        
    }
    protected void GV_Combined_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if ((e.Item.FindControl("ddlApprox") != null) && (e.Item.FindControl("lblApprox") != null))
        {
            DropDownList _ddlStatus = e.Item.FindControl("ddlApprox") as DropDownList;
            Label _lblApprox = e.Item.FindControl("lblApprox") as Label;
            if (_lblApprox.Text != "")
            {
                _ddlStatus.Items.FindByValue(_lblApprox.Text).Selected = true;
            }
        }
    }

      protected void BTN_UpdateGrid_Click(object sender, EventArgs e)
    {
        if (TB_EDP_WISE_RATE.Text.Trim() != "")
        {
            int countUpdates = 0;
            foreach (Telerik.Web.UI.GridDataItem rw in GV_Combined.MasterTableView.Items)
            {
                CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
                //Telerik.Web.UI.RadDatePicker _DPRevisedPCD = (Telerik.Web.UI.RadDatePicker)rw.FindControl("DP_RevisedPCD");
                //Telerik.Web.UI.RadDatePicker _DPProdEndDT = (Telerik.Web.UI.RadDatePicker)rw.FindControl("DP_ProdEndDt");
                //Telerik.Web.UI.RadTextBox _TBSMV = (Telerik.Web.UI.RadTextBox)rw.FindControl("TB_SMV");
                //Telerik.Web.UI.RadTextBox _TBEff = (Telerik.Web.UI.RadTextBox)rw.FindControl("TB_Eff");
                //Telerik.Web.UI.RadTextBox _TB_EDP_WISE_RATE = (Telerik.Web.UI.RadTextBox)rw.FindControl("TB_EDP_WISE_RATE");
                //DropDownList _ddlApprox = (DropDownList)rw.FindControl("ddlApprox");

                if (_chkSelect.Checked)
                {
                    string dpreviseddt = "01/01/1900", dpProdEndDt = "01/01/1900";
                    if (DP_RevisedPCD.SelectedDate != null)
                    {
                        dpreviseddt = DP_RevisedPCD.SelectedDate.Value.ToString();
                    }
                    if (DP_ProdEndDt.SelectedDate != null)
                    {
                        dpProdEndDt = DP_ProdEndDt.SelectedDate.Value.ToString();
                    }
                    if (TB_Eff.Text == "")
                    {
                        TB_Eff.Text = "0";
                    }
                    if (TB_EDP_WISE_RATE.Text == "")
                    {
                        TB_EDP_WISE_RATE.Text = "0";
                    }
                    if (TB_SMV.Text == "")
                    {
                        TB_SMV.Text = "0";
                    }
                    countUpdates++;

                    PPC.UPDATE_SINGLE_FORM(rw.Cells[5].Text, rw.Cells[4].Text, dpreviseddt, TB_SMV.Text, TB_Eff.Text, dpProdEndDt, TB_EDP_WISE_RATE.Text, ddlApprox.SelectedValue.ToString());
                    TimeNAction.LogCollection(Session["LoginName"].ToString());
                }
            }
            if (countUpdates > 0)
            {
                ClientScript.RegisterStartupScript(Page.GetType(), "mykey", "CloseAndRebind();", true);
            }
            else
            {
                lblError.Text = "Select Rows To Update.";
            }
        }
    }
}
