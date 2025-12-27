using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using ServiceReference1;
using Telerik.Web.UI;

public partial class Production_New_Entry_Received_Rec_Edit_Rec_EditMain : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {

        }
    }
    #region BindGrid
    public void BindGrid(string date,string Buyer,string Style,string Ch_Ordno)
    {
        DataTable dt = new DataTable();
        gv_UpdateEdit.DataSource = dt;
        gv_UpdateEdit.DataBind();
    }
    #endregion
   
}