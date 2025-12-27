using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EntityClass;
using DataAccess;
using Telerik.Web;
using System.Data;

public partial class Merchandising_PCDConfirmation : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if ((Session["CookieConnection"] != null) && (Session["LoginName"] != null))
            {
                getPermissions();
                bindGrid(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
            }
            else
                Response.Redirect("../Default.aspx");

        }
    }
    private void getPermissions()
    {
        DataTable dt = CommonFunction.GetAuthority(Session["LoginName"].ToString(), Page.Request.AppRelativeCurrentExecutionFilePath.Remove(0, 2).ToString());
        if (dt.Rows.Count > 0)
        {
            if ((Convert.ToBoolean(dt.Rows[0].ItemArray[0].ToString()) == false) || (dt.Rows[0].ItemArray[0].ToString() == ""))
            {
                Response.Redirect("../errorpage.aspx");
            }
        }
        else
        {
            Response.Redirect("../errorpage.aspx");
        }
    }
    private void bindGrid(string compcode, string LoginName)
    {
        try
        {
            List<merchandiseEntity> le = new List<merchandiseEntity>();
            if (Session["UserProfile"].ToString() == "ADMIN")
            {
                le = merchandising.BIND_PCD_CONFIRMATION(compcode);
            }
            else
            {
                le = merchandising.BIND_PCD_CONFIRMATION_FOR_USER(compcode, LoginName);
            }
            GV_PCDConfirm.AllowCustomPaging = false;
            GV_PCDConfirm.DataSource = le;
            GV_PCDConfirm.DataBind();
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }

    }

    protected void BTN_UpdateGrid_Click(object sender, EventArgs e)
    {
        //POnumberUpdate();

    }
    protected void GV_PCDConfirm_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        try
        {
            List<merchandiseEntity> le = new List<merchandiseEntity>();
            if (Session["UserProfile"].ToString() == "ADMIN")
            {
                le = merchandising.BIND_PCD_CONFIRMATION(Session["CookieConnection"].ToString());
            }
            else
            {
                le = merchandising.BIND_PCD_CONFIRMATION_FOR_USER(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
            }
            GV_PCDConfirm.DataSource = le;
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }


    }
}
