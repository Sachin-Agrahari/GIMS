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

public partial class Merchandising_PoNumberUpdation : System.Web.UI.Page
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
    private void bindGrid(string compcode,string LoginName)
    {
       try
        {
            List<merchandiseEntity> le = new List<merchandiseEntity>();
            if (Session["UserProfile"].ToString () == "ADMIN")
            {
                le = merchandising.GetPONumberGrid(compcode, LoginName);
            }
            else
            {
                le = merchandising.GetPONumberGridForUser(compcode, LoginName);
            }
            GV_POnumber.AllowCustomPaging = false;
            GV_POnumber.DataSource = le;
            GV_POnumber.DataBind();
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    
    }
   
    protected void BTN_UpdateGrid_Click(object sender, EventArgs e)
    {
        POnumberUpdate();
       
    }
    private void POnumberUpdate()
    {
        int countUpdates = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_POnumber.MasterTableView.Items)
        {
            Telerik.Web.UI.RadTextBox _txtPO = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbPONumber");
            Label _lblEDP = (Label)rw.FindControl("lbl_EDPNo");
            if (_txtPO.Text != "")
            {
                countUpdates++;
                merchandising.updatePONumber(_lblEDP.Text, _txtPO.Text);
                TimeNAction.LogCollection(Session["LoginName"].ToString());
            }
       }
        if (countUpdates > 0)
        {
            bindGrid(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
      this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('PO Numbers Updated Successfully.');", true);
                     
        }
    }
    

   
    protected void GV_POnumber_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        try
        {
                List<merchandiseEntity> le = new List<merchandiseEntity>();
                if (Session["UserProfile"].ToString() == "ADMIN")
                {
                    le = merchandising.GetPONumberGrid(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
                }
                else
                {
                    le = merchandising.GetPONumberGridForUser(Session["CookieConnection"].ToString(), Session["LoginName"].ToString());
                }
                GV_POnumber.DataSource = le;
         }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    

    }
   
    //public bool ShouldUpdateBeforePaging()
    //{

    //     int countUpdates = 0;
    //     foreach (Telerik.Web.UI.GridDataItem rw in GV_POnumber.MasterTableView.Items)
    //     {
    //         Telerik.Web.UI.RadTextBox _txtPO = (Telerik.Web.UI.RadTextBox)rw.FindControl("tbPONumber");
    //         //Label _lblEDP = (Label)rw.FindControl("lbl_EDPNo");
    //         if (_txtPO.Text != "")
    //         {
    //             countUpdates++;
    //             this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('Update This data first');", true);
    //             return false;
    //         }
    //         if (countUpdates == 0)
    //             return true;
    //         else return false; 
    //     }
    //     return false;

    //}


   
}
