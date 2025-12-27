using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;

public partial class TandAapproval_DPR_Departmentwise_PopupMasterUserControl : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
      

        if (Request.QueryString["poProcessType"] == "3")
        {
            LblTyle.Text = " Process Type : Cutting";
        }
        else if (Request.QueryString["poProcessType"] == "5")
        {
            LblTyle.Text = "Process Type : Sewing";
        }
        else if (Request.QueryString["poProcessType"] == "13")
        {
            LblTyle.Text = "Process Type : Finishing";
        }
        else if (Request.QueryString["poProcessType"] == "80")
        {
            LblTyle.Text = "Process Type : Packing";
        }
        else if (Request.QueryString["poProcessType"] == "33")
        {
            LblTyle.Text = "Process Type : Washing";
        }

            Production_Detail1.Visible = true;        
            Production_Detail1.BindGrid(Convert.ToInt32(Request.QueryString["poProcessType"]), Request.QueryString["Key_Number"].ToString());
            lblKeyNum.Text = Request.QueryString["Key_Number"].ToString();
            if (Request.QueryString["Buyer"] != null)
            {
                if (Request.QueryString["Buyer"].ToString() != string.Empty)
                    LblBuyer.Text = "Buyer Name : " + Request.QueryString["Buyer"].ToString();
            }
      

    }

    protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
    {
        
        Production_Detail1.ExportToExcel(Convert.ToInt32(Request.QueryString["poProcessType"]), Request.QueryString["Key_Number"].ToString());
    }
}
