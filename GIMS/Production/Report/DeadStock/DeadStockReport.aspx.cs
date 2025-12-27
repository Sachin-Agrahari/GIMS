using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Report_DeadStock_DeadStockReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void btn_Show_Click(object sender, EventArgs e)
    {
        //Session["CookieConnection"] = "GG236";
      //////  FillterWebControl1.GetKeyNumber();
        DeadStock_UC1.BindReport(FillterWebControl1.GetKeyNumber(), Session["CookieConnection"].ToString(), "");
        DeadStock_UC1.Visible = true;
        btn_Show.BackColor = System.Drawing.Color.Pink;

    }

    public void CommonFunction(string Blank)
    {
        // btn_Show.BackColor = System.Drawing.Color.#dbdbdb;
        btn_Show.BackColor = System.Drawing.ColorTranslator.FromHtml("#dbdbdb");
    }
}