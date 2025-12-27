using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data.SqlClient;
using System.Reflection;
using System.Net;
using Microsoft.ApplicationBlocks.Data;
using Telerik.Web.UI;

public partial class ExoortOrder_Updation_IEStyleSMVUpdation : System.Web.UI.Page
{
    #region BindGrid On Load Event

    GGWebService WService = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
           RadComboBox RCStyle = (RadComboBox)Style_Creation1.FindControl("RCStyle");
           string BuyerId = Request.QueryString["Buyer"].ToString();
           string StyleId = Request.QueryString["Style"].ToString();
           Style_Creation1.BindBuyer();
           RadComboBox RCBuyer = (RadComboBox)Style_Creation1.FindControl("RCBuyer");
           Style_Creation1.BindStyle(BuyerId);
           RCBuyer.SelectedValue = BuyerId;
           RCStyle.SelectedValue = StyleId;
           if (RCStyle.SelectedValue != "0" && RCStyle.SelectedValue !="")
           {
              
               Style_Creation1.BindSelectedStyle(StyleId);
               Style_Creation1.ShowSketchImage(int.Parse(StyleId));
           }
           SetPermissionWiseDisplay();
        }
    }

    #endregion

    public void CallCommonMethod(string styleid)
    {
        ViewState["StyleNo"] = styleid;
        StyleSMV1.BindGrid(int.Parse(styleid));
        StyleSMV1.First_Row();
    }
    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        StyleSMV1.Submit_Record();
        Style_Creation1.SaveData();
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
        dt = WService.GetPermissions("STYLECREATION", Session["LoginName"].ToString());

        DataView Dv = dt.DefaultView;

        Dv.RowFilter = " PermissionName = 'SMV' ";
        if (Dv.Count != 0)
        {
            StyleSMV1.Visible = true;
            
        }     
        
    }
    #endregion
}
