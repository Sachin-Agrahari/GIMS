using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_Report_ProductionDetails_IE_DefaultPopup : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //  VirtualPath();


        //if (Request.QueryString["poProcessType"] == "3")
        //{
        //    LblTyle.Text = " Process Type : Cutting";
        //}
        //else if (Request.QueryString["poProcessType"] == "5")
        //{           
        //    LblTyle.Text = "Process Type : Sewing";
        //}
        //else if (Request.QueryString["poProcessType"] == "13")
        //{
        //    LblTyle.Text = "Process Type : Finishing";
        //}
        //else if (Request.QueryString["poProcessType"] == "80")
        //{
        //    LblTyle.Text = "Process Type : Packing";
        //}
        //else if (Request.QueryString["poProcessType"] == "33")
        //{
        //    LblTyle.Text = "Process Type : Washing";
        //}
        if (Request.QueryString["MainKey"] != null)
            LblProcess.Text = "FR STYLE " + Request.QueryString["Department"].ToString() + " COST";
        else
            LblProcess.Text = Request.QueryString["Department"].ToString() + " COST";
        if (Request.QueryString["LineNo"] != null)
        {
            LblProcess.Text = "";
        }

        ProductionDetail_IEUC1.FillData(Request.QueryString["Key_Number"].ToString(), Request.QueryString["Department"].ToString());



        //lblKeyNum.Text = Request.QueryString["Key_Number"].ToString();
        //if (Request.QueryString["Buyer"] != null)
        //{
        //    if (Request.QueryString["Buyer"].ToString() != string.Empty)
        //        LblBuyer.Text = "Buyer Name : " + Request.QueryString["Buyer"].ToString();
        //    if (Request.QueryString["ItemDesc"].ToString() != string.Empty)
        //        lblDesc.Text = Request.QueryString["ItemDesc"].ToString();

        //}
        //LblTyle.Visible = false;


    }

    public void VirtualPath()
    {
        string ppt = Request.Url.Authority;
        if (Request.QueryString["Vtpath"] == null)
        {

            string AppPort = ConfigurationManager.AppSettings["AppPort"].ToString();
            Session["HidePath"] = AppPort + Request.RawUrl.ToString();

            // Session["HidePath"] = Request.Url.AbsoluteUri.ToString();

            Response.Redirect("http://" + ppt + "/Web.aspx");

        }
    }

    protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
    {
        //ProductionDetail_IEUC1.ExportToExcel(Convert.ToInt32(Request.QueryString["poProcessType"]), Request.QueryString["Key_Number"].ToString());
    }
}