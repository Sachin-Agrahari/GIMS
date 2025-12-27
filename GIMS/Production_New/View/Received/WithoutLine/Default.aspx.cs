using System;
using System.Data;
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
public partial class Production_New_View_Received_WithoutLine_Default : System.Web.UI.Page
{
    #region Globle
    int Permission = 0, graph = 0;
    private static string Is_LinePlanFirstVisit = "";
    private static string Is_LineAvalibilityFirstVisit = "";
    private static string LoadOnLinePlan = "";
    private static string LoadOnLineAvalablity = "";
    private static int Is_LastEvent = 0;
    #endregion
    #region Web Service
    GGWebService a = new GGWebService();
    CommanClass cclass = new CommanClass();
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            lbl_Dept.Text = cclass.GetProcess_Name(Request.QueryString["Dep_Id"].ToString());
        }
       
    }
}