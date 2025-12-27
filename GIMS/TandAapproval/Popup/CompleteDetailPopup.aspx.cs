using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_Popup_CompleteDetailPopup : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Request.QueryString["Mode"].ToString() == "1")
            {
                ((HiddenField)Gv_BOM1.FindControl("hd_PageLoadChk")).Value = "Yes";
                ((HiddenField)Gv_BOM1.FindControl("Hkey_Number")).Value = Request.QueryString["Key"].ToString();
                lbl_Heading.Text = "Delivery Status";
                lbl_Key_Number.Text = "Key Number : " + Request.QueryString["Key"].ToString();
                Gv_BOM1.BIndGrid(Request.QueryString["Key"].ToString());
            }
        }
    }


}