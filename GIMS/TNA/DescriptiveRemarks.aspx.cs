using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EntityClass;
using DataAccess;
using Telerik.Web;

public partial class TandAapproval_DescriptiveRemarks : System.Web.UI.Page
{
    public int RemarkID
    {
        get
        {
            if (ViewState["RemarkID"] == null)
            {
                return 0;
            }
            return (int)ViewState["RemarkID"];
        }
        set
        {
            if (this.RemarkID != value)
            {

            }
            ViewState["RemarkID"] = value;
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["RemarkID"] != null)
        {
            RemarkID = Convert .ToInt32( Request.QueryString["RemarkID"].ToString());
        }

        if (!IsPostBack)
        {
            getRemarks();
        }

    }
    private void getRemarks()
    {
        try
        {

            List<TandAentity> le = new List<TandAentity>();
            le = TimeNAction.Get_TandA_Descriptive_Remarks(this.RemarkID);
            TXT_DescriptiveRemark.Text = le[0].Remarks;

        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }

    protected void BTN_Save_Click(object sender, EventArgs e)
    {
        TimeNAction.Update_TandA_Descriptive_Remarks(RemarkID, TXT_DescriptiveRemark.Text);
        //Close the active ToolTip.
        ScriptManager.RegisterStartupScript(Page, typeof(Page), "RadAlertScript", "self.parent.deactivateWindow();", true);

    }
}
