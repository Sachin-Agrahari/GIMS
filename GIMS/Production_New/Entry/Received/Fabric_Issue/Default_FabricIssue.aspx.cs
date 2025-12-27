using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_New_Entry_Received_Fabric_Issue_Default_FabricIssue : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
       if(!IsPostBack)
       {
          

          // Fabric_Issue.BindFabricIssue(Request.QueryString["Key_Number"].ToString(), Request.QueryString["CompCode"].ToString(), Request.QueryString["EDP_Number"].ToString());
           Fabric_Issue.BindFabricIssue("14-8581", "GG239", "14-8581-01,14-8581-02,14-8581-03");
       }
    }
}