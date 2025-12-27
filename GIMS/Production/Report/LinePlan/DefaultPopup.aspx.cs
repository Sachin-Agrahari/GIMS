using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
//using ServiceReference1;
using System.Data;
using Microsoft.ApplicationBlocks.Data;

public partial class Production_PopUp_PopLinePlan : System.Web.UI.Page
{
    int id = 0;
    GGWebService a = new GGWebService();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["StyleNo"] != null)
            {
                ViewState["StyleNo"] = Request.QueryString["StyleNo"].ToString();
            }
            string FDate = DateTime.Now.ToString("dd-MMM-yyyy");
            string TDate = DateTime.Now.AddDays(30).ToString("dd-MMM-yyyy");
            LinePlan1.FillData("", FDate, TDate);
        }
    }
}