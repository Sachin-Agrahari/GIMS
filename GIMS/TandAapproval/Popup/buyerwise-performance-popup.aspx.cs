using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_Popup_buyerwise_performance_popup : System.Web.UI.Page
{
    public void VirtualPath()
    {
        string ppt = Request.Url.Authority;
        Session["RedirectURL"] = Request.Url.AbsoluteUri.ToString();
        Response.Redirect("../../LoginRedirect.aspx");

    }
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["LoginName"] == null)
        {
            VirtualPath();
        }


        if (!Page.IsPostBack)
        {
            string Key_Numbers = "";

            if (Request.QueryString["SessionCheck"] != null)
            {
                // Session["KeyNumbers"].ToString();  //
                Key_Numbers = Request.QueryString["KeyNumbers"].ToString();
            }
            else if (Session["KeyNumbers"] != null)
            {
                Key_Numbers = Session["KeyNumbers"].ToString();
            }
            else if (Request.QueryString["KeyNumbers"] != null)
            {
                // Session["KeyNumbers"].ToString();  //
                Key_Numbers = Request.QueryString["KeyNumbers"].ToString();
            }
            else
            {
                Key_Numbers = Session["KeyNumbers"].ToString();
            }
            Key_Numbers = Key_Numbers.Replace("%2c", ",");

            string[] str_Key_Numbers = Key_Numbers.Split(',');

            DataTable dt = new DataTable();
            dt.Columns.AddRange(new DataColumn[1] { new DataColumn("Key", typeof(string)) });

            for (int i = 0; i < str_Key_Numbers.Length; i++)
            {
                dt.Rows.Add(str_Key_Numbers[i].ToString());
            }
            DataList1.DataSource = dt;
            DataList1.DataBind();

            Session["Chk"] = "1";
            ((LinkButton)DataList1.Items[0].FindControl("lnkbtn_KeyNumber")).ForeColor = System.Drawing.Color.Red;




            if (Request.QueryString["Check"].ToString() == "ViewSketch")
            {
                ((HiddenField)ViewSketch.FindControl("hd_KeyNo_ViewSketch")).Value = Key_Numbers;// Request.QueryString["KeyNumbers"].ToString();
                Panel1.Visible = false;
                Style_Details1.Visible = false;
            }
            else if (Request.QueryString["Check"].ToString() == "StyleDetail")
            {
                ((HiddenField)Style_Details1.FindControl("HKey_Number")).Value = str_Key_Numbers[0].ToString();
                Panel1.Visible = true;
                Panel1.Visible = true;
            }

        }

    }

    protected void lnkbtn_KeyNumber_Click(object sender, EventArgs e)
    {
        Session["Chk"] = "2";
        LinkButton lnkbtn_KeyNumber = (LinkButton)sender;
        ((HiddenField)Style_Details1.FindControl("HKey_Number")).Value = lnkbtn_KeyNumber.Text;
        ChangeActiveLinkColor(lnkbtn_KeyNumber.Text);
        Style_Details1.Bind();
    }

    public void ChangeActiveLinkColor(string Key)
    {
        for (int i = 0; i < DataList1.Items.Count; i++)
        {
            LinkButton lnkbtn_KeyNumber = ((LinkButton)DataList1.Items[i].FindControl("lnkbtn_KeyNumber"));
            if (Key == lnkbtn_KeyNumber.Text)
                lnkbtn_KeyNumber.ForeColor = System.Drawing.Color.Red;
            else
                lnkbtn_KeyNumber.ForeColor = System.Drawing.Color.Navy;

        }
    }
}