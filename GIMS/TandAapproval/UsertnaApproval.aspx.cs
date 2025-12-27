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


public partial class TandAapproval_UsertnaApproval : System.Web.UI.Page
{
 

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            getPermissions();
            bindGrid();
          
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
    private void bindGrid()
    {
        try
        {
            if (Session["UserProfile"].ToString() != "ADMIN")
            {
                List<TandAentity> le = new List<TandAentity>();
                le = TimeNAction.FillDataForTandApproval(Session["UID"].ToString(), DateTime.Now.Date, Session["CookieConnection"].ToString());
                GV_TandA.DataSource = le;
                GV_TandA.DataBind();
            }
            else
            {
                List<TandAentity> le = new List<TandAentity>();
                le = TimeNAction.Fill_T_AND_A_FOR_APPROVAL_ADMIN_LOGIN(DateTime.Now.Date, Session["CookieConnection"].ToString());
                GV_TandA.DataSource = le;
                GV_TandA.DataBind();
             }
           
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    protected override void OnPreRender(EventArgs e)
    {
        base.OnPreRender(e);
        ClientScriptManager objScript = Page.ClientScript;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_TandA.MasterTableView.Items)
        {
            CheckBox _chSelect = rw.FindControl("CHK_Select") as CheckBox;
            objScript.RegisterArrayDeclaration("arrChk", String.Concat("'", _chSelect.ClientID, "'"));
        }
        Telerik.Web.UI.GridHeaderItem headerItem = (Telerik.Web.UI.GridHeaderItem)GV_TandA.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.Header)[0];
        CheckBox _chkbxHead = (CheckBox)headerItem.FindControl("CHK_HeadSelect");
        objScript.RegisterArrayDeclaration("arrChkHead", String.Concat("'", _chkbxHead.ClientID, "'"));
    }

    protected void BTN_Approve_Click(object sender, EventArgs e)
    {
        int countUpdates = 0;
       foreach (Telerik.Web.UI.GridDataItem rw in GV_TandA.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            if (_chkSelect.Checked==true)
            {
                countUpdates++;
                Label _lblID = (Label)rw.FindControl("lbl_ID");
                Label _lblEDP = (Label)rw.FindControl("lbl_EDPNo");
                TimeNAction.ApproveTandByUser(_lblID.Text, _lblEDP.Text);               
            }
        }
       if (countUpdates > 0)
       {
           bindGrid();
   this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('User T&A Approval Updated Successfully.');", true);
  
       }
    }
    protected void BTN_DisApprove_Click(object sender, EventArgs e)
    {
        int countUpdates = 0;
        List<TandAentity> tnaList = new List<TandAentity>();
        foreach (Telerik.Web.UI.GridDataItem rw in GV_TandA.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            
            if (_chkSelect.Checked == true)
            {
                Label _lblEDP = (Label)rw.FindControl("lbl_EDPNo");
                Label _lblID = (Label)rw.FindControl("lbl_ID");
                countUpdates++;
                tnaList.Add(new TandAentity { ID = Convert.ToInt32(_lblID.Text), EDP_NUMBER = _lblEDP.Text, PONo = rw.Cells[5].Text.ToString(), Name = rw.Cells[6].Text.ToString(), styleNo = rw.Cells[7].Text.ToString(), Quantity = rw.Cells[8].Text.ToString(), act_name = rw.Cells[9].Text.ToString(), TargetDate = Convert.ToDateTime(rw.Cells[10].Text.ToString()), Status = rw.Cells[11].Text.ToString(), OrderDate =Convert .ToDateTime (rw.Cells[12].Text.ToString()) });
            
            }
        }
        if (countUpdates > 0)
        {
            Session["TandAlist"] = tnaList;
            RadWindowManager1.Windows[0].VisibleOnPageLoad = true;
            
        }

    }
    protected void GV_TandA_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        if (Session["UserProfile"].ToString() != "ADMIN")
        {
            List<TandAentity> le = new List<TandAentity>();
            le = TimeNAction.FillDataForTandApproval(Session["UID"].ToString(), DateTime.Now.Date, Session["CookieConnection"].ToString());
            GV_TandA.DataSource = le;
        }
        else
        {
            List<TandAentity> le = new List<TandAentity>();
            le = TimeNAction.Fill_T_AND_A_FOR_APPROVAL_ADMIN_LOGIN(DateTime.Now.Date, Session["CookieConnection"].ToString());
            GV_TandA.DataSource = le;
        }
    }
    protected void RadAjaxManager1_AjaxRequest(object sender, Telerik.Web.UI.AjaxRequestEventArgs e)
    {
        if (e.Argument == "Rebind")
        {
            Response.Redirect("UsertnaApproval.aspx");
        }
    }
}
