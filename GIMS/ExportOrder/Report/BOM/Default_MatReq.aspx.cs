using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_BOM_Default_MatReq : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string FabID = Request.QueryString["Style_Fab_id"].ToString();
            string MatType = Request.QueryString["MatType"].ToString();

            Material_RequirementUC1.BindGrid(MatType, FabID);
        }  
    }
}