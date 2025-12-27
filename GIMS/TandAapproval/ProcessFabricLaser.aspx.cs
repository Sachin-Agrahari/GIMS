using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_ProcessFabricLaser : System.Web.UI.Page
{
     public void VirtualPath()
    {
        string ppt = Request.Url.Authority;
        Session["RedirectURL"] = Request.Url.AbsoluteUri.ToString();
        Response.Redirect("../LoginRedirect.aspx");

    }
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["LoginName"] == null)
        {
            VirtualPath();
        }

        if (!Page.IsPostBack)
        {
            //try
            //{
                string style = Request.QueryString["Style"].ToString();
                string Key_Number = Request.QueryString["Key_Number"].ToString();
                string Fab_ID = Request.QueryString["Fab_ID"].ToString();
                string PrintID = Request.QueryString["PrintID"].ToString();
                string ColorID = Request.QueryString["ColorID"].ToString();
                string QualityID = Request.QueryString["QualityID"].ToString();
                string MType = Request.QueryString["MType"].ToString();
                string Import = Request.QueryString["Import"].ToString();
                string Size = "0";
                if (Request.QueryString["Size"] != null)
                    Size = Request.QueryString["Size"].ToString();
                string Process = "";
                if (Request.QueryString["Process"] != null)
                    Process = Request.QueryString["Process"].ToString();
                string AccType = "";
                if (Request.QueryString["AccType"] != null)
                    AccType = Request.QueryString["AccType"].ToString();
                string Filter = Request.QueryString["Filter"].ToString();
                string Units = Request.QueryString["Units"].ToString();

                if (Request.QueryString["IE"] != null)
                {
                    SpanStyle.Visible=false;
                }
                       
            
                ProcessFabricLaser1.BindGrid(style, Key_Number, Fab_ID, PrintID, ColorID, QualityID, MType, Size, AccType, Filter, Process, Import, Units);
                if (MType == "F")
                {
                    Title.Text = "Process Fabric Laser";
                }
                else
                {
                    Title.Text = "Process Accessory Laser";
                }
                lbl_KeyNumber.Text = Key_Number;


            //}
            //catch
            //{

            //}
        }
    }
}