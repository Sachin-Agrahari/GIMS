using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class OtherDetailsPopUp : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            lblKeyNum.Text = Request.QueryString["Key"].ToString();
            //HUSerOtherDet
            HiddenField HUSerOtherDet = (HiddenField)User_OtherDetails1.FindControl("HUSerOtherDet");
            HUSerOtherDet.Value = lblKeyNum.Text;
            User_OtherDetails1.BindGrid(HUSerOtherDet.Value);
            User_OtherDetails1.Visible = true;
            lbl_Style.Text = ((HiddenField)User_OtherDetails1.FindControl("hd_Style")).Value;
        }
    }

    protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
    {
        User_OtherDetails1.ExportToExcel(Request.QueryString["Key"].ToString());
    }
}