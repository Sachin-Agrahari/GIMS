using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Report_FabricSampleAvgDetail_Default_Popup : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            int ID=int.Parse(Request.QueryString["StyleFabID"].ToString());
            string  AvgType = Request.QueryString["AvGType"].ToString();
            FabricSampleAvgDet1.BinDGrid(ID, AvgType);
        }
    }
}