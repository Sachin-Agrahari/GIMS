using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShippedOrders_Report_POReport_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            PO_Status1.Visible = false;
        }
    }
    public void CommonFunction(string Keys, string Vendor)
    {
        HiddenField HVendor = (HiddenField)PO_Status1.FindControl("HVendor");
        if (Vendor != "" && Vendor != "0")
        {
            HVendor.Value = Vendor;
            Keys = "";
        }

        PO_Status1.BindGrid(Keys, "0", "0", "0", "0", "", "", "","0");
        PO_Status1.Visible = true;
    }
}