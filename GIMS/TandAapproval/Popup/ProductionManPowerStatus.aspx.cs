using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_Popup_ProductionManPowerStatus : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            ((Label)ProdutionManPowerStatus1.FindControl("lbl_Date")).Text = Request.QueryString["Date"].ToString();
            ((Label)ProdutionManPowerStatus1.FindControl("lbl_Dept")).Text = Request.QueryString["Dept"].ToString();
            ((Label)ProdutionManPowerStatus1.FindControl("lbl_Permises")).Text = Request.QueryString["Premises"].ToString();
            ((Label)ProdutionManPowerStatus1.FindControl("lbl_Style")).Text = Request.QueryString["Style"].ToString();

            Label lbl_LineNo = ((Label)ProdutionManPowerStatus1.FindControl("lbl_LineNo"));
            if (Request.QueryString["Lineno"] != null)
            {

                lbl_LineNo.Text = "Line No : " + Request.QueryString["Lineno"].ToString();

            }

            ProdutionManPowerStatus1.BindGrid();
        }
    }
}