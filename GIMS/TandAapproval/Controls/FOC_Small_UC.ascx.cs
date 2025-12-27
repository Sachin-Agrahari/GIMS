using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.ApplicationBlocks.Data;
using System.Data;
using System.Configuration;

public partial class TandAapproval_Controls_FOC_Small_UC : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
  
    }


    protected void lnkbtn_DebitQty_Click(object sender, EventArgs e)
    {
        string url = Session["FOC_URL"].ToString() + "&EntryType=DEBIT";
        string s = "window.open('" + url + "', 'popup_windowDebit', 'width=730,height=500,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop up", s, true);
    }
    protected void lnkbtn_FOC_Click(object sender, EventArgs e)
    {
        string url = Session["FOC_URL"].ToString() + "&EntryType=FOC";
        string s = "window.open('" + url + "', 'popup_windowFOC', 'width=730,height=500,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop up", s, true);
    }
    protected void lnkbtn_Cut_Waste_Click(object sender, EventArgs e)
    {
        string url = Session["FOC_URL"].ToString() + "&EntryType=CUT & WASTE";
        string s = "window.open('" + url + "', 'popup_windowCutWate', 'width=730,height=500,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop up", s, true);
    }
}