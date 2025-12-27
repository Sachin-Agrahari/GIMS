using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_FOB_PopUP : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    //public void BindGrid(string Key)
    //{
    //    string str = string.Empty;
    //    str = "Select Sum(Shipped_Quantity) ShipQty,Ord_Rate from STYLE_SIZE_DELIVERY where key_NUmber = '" + Key + "' Group BY Ord_Rate";
    //    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
    //         CommandType.Text, str).Tables[0];
    //    GrdFOBPOP.DataSource = dt;
    //    GrdFOBPOP.DataBind();
    //}
    protected void lblShipQty_Click(object sender, EventArgs e)
    {
        LinkButton lblShipQty = (LinkButton)sender;
        HiddenField HKey_Number = (HiddenField)lblShipQty.FindControl("HKey_Number");
        LinkButton lblOrd_Rate = (LinkButton)lblShipQty.FindControl("lblOrd_Rate");
        
       

        string url = "PopupMasterUserControl.aspx?Key_Number=" + HKey_Number.Value + "&Rate="+ lblOrd_Rate.Text +"";
        //string url = "PopupMasterUserControl.aspx";
        string s = "window.open('" + url + "', 'popup_window1', 'width=600,height=500,left=200,top=100,resizable=yes,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }
}