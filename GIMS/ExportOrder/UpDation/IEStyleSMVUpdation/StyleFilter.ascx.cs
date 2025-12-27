using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class ExportOrder_UpDation_IEStyleSMVUpdation_StyleFilter : System.Web.UI.UserControl
{
    GGWebService WService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindStyleGrid(Session["CookieConnection"].ToString());
            SetPermissionWiseDisplay();
        }
    }

    protected void RdStyleDetail_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        string str = "Sp_OL_StyleDetail '" + Session["CookieConnection"].ToString() + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        RdStyleDetail.DataSource = dt;// (DataTable)ViewState["Maindt"];
    }

    public void BindStyleGrid(string CompCode)
    {
        string str = "Sp_OL_StyleDetail '"+CompCode+"'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        RdStyleDetail.DataSource = dt;
        RdStyleDetail.DataBind();
        ViewState["Maindt"] = dt;

    }
    protected void RdStyleDetail_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            Label lbl_BuyerName = (Label)e.Item.FindControl("lbl_BuyerName");
            Label lbl_StyleNo = (Label)e.Item.FindControl("lbl_StyleNo");
            HiddenField HStyleId = (HiddenField)e.Item.FindControl("HStyleId");
            HiddenField HBuyerId = (HiddenField)e.Item.FindControl("HBuyerId");

            if (e.CommandName == "EDITStyle")   // Style Master
            {
                string url = "StyleSMVPopup.aspx?Buyer=" + HBuyerId.Value + "&Style=" + HStyleId.Value + "";
                string s = "window.open('" + url + "', 'Popup1', 'width=525,height=630,left=400,top=100,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
            }
            if (e.CommandName == "Process")  //Process Flow
            {
                string url = "../ProcessFlow/ProcessFlow.aspx?Buyer=" + HBuyerId.Value + "&Style=" + HStyleId.Value + "&BuyerName=" + lbl_BuyerName.Text + "&StyleNo=" + lbl_StyleNo.Text + "";
                string s = "window.open('" + url + "', 'Popup2', 'width=590,height=600,left=250,top=100,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", s, true);
            }
        }
    }

    #region Set Permission on Page
    public void SetPermissionWiseDisplay()
    {
        if (Session.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
            return;
        }
        DataTable dt = new DataTable();
        dt = WService.GetPermissions("StyleCreation", Session["LoginName"].ToString());

        DataView Dv = dt.DefaultView;

        Dv.RowFilter = " PermissionName = 'PROCESSFLOW' ";
        if (Dv.Count != 0)
        {
            RdStyleDetail.MasterTableView.GetColumn("ProcessFlow").Display = true;
        }
    }

    #endregion
}