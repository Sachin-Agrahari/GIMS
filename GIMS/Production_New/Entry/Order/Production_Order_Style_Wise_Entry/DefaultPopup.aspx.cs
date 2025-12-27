using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_New_Production_Order_Production_Order_Style_Wise_Entry_DefaultPopup : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
          if (Request.QueryString["edit"].ToString()=="add")
          {
              ProductionOrderStyleWiseEntry.BindValues();
          }
          
           
          
            if (Request.QueryString["edit"].ToString()=="edit")
            {
                ProductionOrderStyleWiseEntry.BindGridForEdit(Request.QueryString["Dept"].ToString(), Request.QueryString["Jobber"].ToString(), Request.QueryString["challanNo"].ToString());
            }
        }
    }
}