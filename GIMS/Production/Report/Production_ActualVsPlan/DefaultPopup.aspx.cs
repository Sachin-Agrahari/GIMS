using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using ServiceReference1;
using System.Data;
public partial class Production_ProductionPopUp_ProductionRepActVsPlanDefaultPopUp : System.Web.UI.Page
{
    GGWebService CompDet = new GGWebService();
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            if (Session["CookieConnection"] != null)
            {
                DataTable Dt = new DataTable();
                Dt = CompDet.GetCompName(Session["CookieConnection"].ToString());
                LblCompName.Text = Dt.Rows[0]["COMPANY"].ToString();
                LblAddress.Text = Dt.Rows[0]["ADDRESS1"].ToString();
            }
                Production_ActualVsPlanUC1.BindProd(Request.QueryString["Date"].ToString(), Request.QueryString["Dept"].ToString(), Request.QueryString["Premises"].ToString());
            
        }
    }
}