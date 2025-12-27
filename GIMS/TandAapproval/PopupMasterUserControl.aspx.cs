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

public partial class TandAapproval_PopupMasterUserControl : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //ProductionDetail1.FillData(Request.QueryString["Key_Number"].ToString(), Request.QueryString["Department"].ToString());
        //Production_Detail1.BindGrid(Request.QueryString["Key_Number"].ToString(),Request.QueryString["poProcessType"].ToString());
        if (Request.QueryString["UserControlID"] == "2")
        {
            JobWork1.Visible = true;
            ProductionDetailIE1.Visible = false;
            Production_Detail1.Visible = false;
            ImageButton2.Visible = false;
            lblKeyNum.Text = Request.QueryString["Key_Number"];
            return;
        }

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

        if (Request.QueryString["IE"] == null)
        {
            Production_Detail1.Visible = true;
            ProductionDetailIE1.Visible = false;
            Production_Detail1.BindGrid(Convert.ToInt32(Request.QueryString["poProcessType"]), Request.QueryString["Key_Number"].ToString());
            lblKeyNum.Text = Request.QueryString["Key_Number"].ToString();
            if (Request.QueryString["Buyer"] != null)
            {
                if (Request.QueryString["Buyer"].ToString() != string.Empty)
                    LblBuyer.Text = "Buyer Name : " + Request.QueryString["Buyer"].ToString();
            }
        }
        else
        {
            Production_Detail1.Visible = false;
            ProductionDetailIE1.Visible = true;
            ProductionDetailIE1.FillData(Request.QueryString["Key_Number"].ToString(), Request.QueryString["Department"].ToString());
            lblKeyNum.Text = Request.QueryString["Key_Number"].ToString();
            if (Request.QueryString["Buyer"] != null)
            {
                if (Request.QueryString["Buyer"].ToString() != string.Empty)
                    LblBuyer.Text = "Buyer Name : " + Request.QueryString["Buyer"].ToString();
            }
            LblTyle.Visible = false;
        }

    }

    protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
    {
        // ProductionDetail1.ExportToExcel(Request.QueryString["Key_Number"].ToString(), Request.QueryString["Department"].ToString());
        Production_Detail1.ExportToExcel(Convert.ToInt32(Request.QueryString["poProcessType"]), Request.QueryString["Key_Number"].ToString());
    }
}
