using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
//using ServiceReference1;
using Microsoft.ApplicationBlocks.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Reflection;
using System.Data;

public partial class Production_New_View_CuttingOrderView_Default : System.Web.UI.Page
{
    #region Globle
    #endregion
    #region Web Service
    GGWebService a = new GGWebService();
    CommanClass cclass = new CommanClass();
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Request.QueryString["dep_id"]!=null)
            {
            DataTable DCom = new DataTable();
            DCom = a.GetCompName(Session["CookieConnection"].ToString());
            LblCompName.Text = DCom.Rows[0]["COMPANY"].ToString();
            LblAddress.Text = DCom.Rows[0]["ADDRESS1"].ToString();
            lbl_Dept.Text = cclass.GetProcess_Name(Request.QueryString["dep_id"].ToString());
            }
            } 
    }
    #region Methods
    #endregion
}