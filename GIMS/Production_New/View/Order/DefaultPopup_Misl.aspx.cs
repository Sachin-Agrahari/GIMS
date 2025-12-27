using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;
using Microsoft.ApplicationBlocks.Data;
using System.Data;

public partial class Production_New_View_Order_DefaultPopup_Misl : System.Web.UI.Page
{
    #region Globle
    #endregion
    #region Web Service
    GGWebService a = new GGWebService();
    CommanClass cclass = new CommanClass();
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["dep_id"]!=null)
            {
            DataTable DCom = new DataTable();
            DCom = a.GetCompName(Session["CookieConnection"].ToString());
            //LblCompName.Text = DCom.Rows[0]["COMPANY"].ToString();
            //LblAddress.Text = DCom.Rows[0]["ADDRESS1"].ToString();
            lbl_Dept.Text = cclass.GetProcess_Name(Request.QueryString["dep_id"].ToString());
            }
            }

}