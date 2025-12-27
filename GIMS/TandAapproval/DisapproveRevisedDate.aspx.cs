using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EntityClass;
using DataAccess;
using Telerik.Web;

public partial class TandAapproval_DisapproveRevisedDate : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            bindGrid();

        }
    }

    private void bindGrid()
    {
        try
        {
            if (Session["TandAlist"]!=null)
            {
                List<TandAentity> le = new List<TandAentity>();

                le = (List<TandAentity>)Session["TandAlist"];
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
            HiddenField _LBLOrderDt = (HiddenField)rw.FindControl("HD_OrderDate");
            Telerik.Web.UI.RadTextBox _tbRemarks = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRemarks");
            Telerik.Web.UI.RadDatePicker _DP_RevisedDate = rw.FindControl("DP_RevisedDate") as Telerik.Web.UI.RadDatePicker;

            objScript.RegisterArrayDeclaration("arrOrderDt", String.Concat("'", _LBLOrderDt.ClientID, "'"));
            objScript.RegisterArrayDeclaration("arrRemarks", String.Concat("'", _tbRemarks.ClientID, "'"));
            objScript.RegisterArrayDeclaration("arrRevisedDt", String.Concat("'", _DP_RevisedDate.ClientID, "'"));
        }
        
    }

    protected void BTN_Submit_Click(object sender, EventArgs e)
    {
        int countUpdates = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_TandA.MasterTableView.Items)
        {
            countUpdates++;
            Label _lblID = (Label)rw.FindControl("lbl_ID");
            Label _lblEDP = (Label)rw.FindControl("lbl_EDPNo");
            Telerik.Web.UI.RadTextBox _txtRemarks = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbRemarks");
            Telerik.Web.UI.RadDatePicker _dpTarget = (Telerik.Web.UI.RadDatePicker)rw.FindControl("DP_RevisedDate");
            TimeNAction.DisApproveTandByUser(_lblID.Text, _lblEDP.Text, _txtRemarks.Text, _dpTarget.SelectedDate.Value.ToString());
        }
        
        if (countUpdates > 0)
        {
                                
          ClientScript.RegisterStartupScript(Page.GetType(), "mykey", "CloseAndRebind();", true);
        }
    }

}
