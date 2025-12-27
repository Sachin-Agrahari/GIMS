using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using Microsoft.ApplicationBlocks.Data;
using System.Data;

public partial class Production_New_Entry_Received_CuttingEntry_SizeWise_DefaultPopup_WLine : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
         
            
           if (Request.QueryString["Type"] == "Size_entry")
           {
               prod_WLine_Uc.Bind();
           }
            else if (Request.QueryString["Type"] == "edit")
            {
                prod_WLine_Uc.BindEditMode(Request.QueryString["jobber"].ToString(), Request.QueryString["ChOrdNo"].ToString(), Request.QueryString["dep_id"].ToString(), Request.QueryString["Premises"].ToString(), Request.QueryString["ProcessName"].ToString());
                prod_WLine_Uc.Visible = true;
            }
        }
    }
}