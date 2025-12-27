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
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Data.SqlClient;
using Telerik.Web.UI;

public partial class PPC_close_pending_req : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
           if ((Session["CookieConnection"] != null) && (Session["LoginName"] != null))
            {
             //   getPermissions();
                if (Request.QueryString["ID"] != null)
                {
                    if (Request.QueryString["ID"].ToString() == "1")
                        DDL_Type.SelectedValue = "Fabric";
                    else
                        DDL_Type.SelectedValue = "Accessory";
                }

                if (DDL_Type.SelectedValue == "Accessory")
                {
                    bindGrid(Session["CookieConnection"].ToString());
                    GV_CloseReqAcc.Visible = true;
                    GV_CloseReqFab.Visible = false;
                }
                else
                {
                    bindGridFab(Session["CookieConnection"].ToString());
                    GV_CloseReqAcc.Visible = false;
                    GV_CloseReqFab.Visible = true;
                }
                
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
            else
            {
                if (dt.Rows[0].ItemArray[1].ToString() == "Accessory")
                {
                    DDL_Type.Items.Clear();
                    ListItem li = new ListItem();
                    li.Text = "Accessory";
                    li.Value = "Accessory";
                    DDL_Type.Items.Add(li);
                }
                else if (dt.Rows[0].ItemArray[1].ToString() == "Fabric")
                {
                    DDL_Type.Items.Clear();
                    ListItem li = new ListItem();
                    li.Text = "Fabric";
                    li.Value = "Fabric";
                    DDL_Type.Items.Add(li);
                }

                else if (dt.Rows[0].ItemArray[1].ToString() == "Both")
                {
                    DDL_Type.Items.Clear();
                    ListItem li = new ListItem();
                    li.Text = "Accessory";
                    li.Value = "Accessory";
                    DDL_Type.Items.Add(li);
                    li = new ListItem();
                    li.Text = "Fabric";
                    li.Value = "Fabric";
                    DDL_Type.Items.Add(li);
                    DDL_Type.SelectedValue = "Accessory";
                }

            }
        }
        else
        {
            Response.Redirect("../errorpage.aspx");
        }
    }
    private void bindGrid(string compcode)
    {
        try
        {
            List<PPCEntity> le = new List<PPCEntity>();
           //DataTable DT = new DataTable();
           // le = PPC.BIND_REQ_FORM(compcode);
            //SqlParameter[] arParms = new SqlParameter[1];
            //arParms[0] = new SqlParameter("@CompCode", SqlDbType.Char);
           //arParms[0].Value = "GG236";
           // DT = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "USP_BILL_OF_MATERIAL_ACCESSORY_NEW", arParms).Tables[0];
           // GV_CloseReqAcc.AllowCustomPaging = false;
           //GridView1.DataSource = DT;
           // GridView1.DataBind();
           // GV_CloseReqAcc.DataSource = le;
          //  GV_CloseReqAcc.DataBind();
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    private void bindGridFab(string compcode)
    {
        try
        {
            List<PPCEntity> le = new List<PPCEntity>();

            le = PPC.BIND_REQ_FORM_FAB(compcode);

            GV_CloseReqFab.AllowCustomPaging = false;
            GV_CloseReqFab.DataSource = le;
           // GV_CloseReqFab.DataBind();
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }
    protected void BTN_Excel_Click(object sender, ImageClickEventArgs e)
    {
        if (GV_CloseReqAcc.Visible == true)
        {
            //GV_POClosure.PageSize = GV_POClosure.MasterTableView.VirtualItemCount;
            GV_CloseReqAcc.ExportSettings.IgnorePaging = true;
            GV_CloseReqAcc.ExportSettings.OpenInNewWindow = true;
            GV_CloseReqAcc.MasterTableView.ExportToCSV();
        }
        else
        {
            GV_CloseReqFab.ExportSettings.IgnorePaging = true;
            GV_CloseReqFab.ExportSettings.OpenInNewWindow = true;
            GV_CloseReqFab.MasterTableView.ExportToCSV();
        }

    }
    protected void DDL_Type_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DDL_Type.SelectedItem.Text == "Accessory")
        {
            GV_CloseReqAcc.Visible = true;
            GV_CloseReqFab.Visible = false;
            bindGrid(Session["CookieConnection"].ToString());
        }
        else
        {
            GV_CloseReqAcc.Visible = false;
            GV_CloseReqFab.Visible = true;
            bindGridFab(Session["CookieConnection"].ToString());
        }
    }
   
    protected void BTN_CloseREQ_Click(object sender, EventArgs e)
    {
     int countUpdates = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_CloseReqAcc.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            DropDownList DDLClosePO = (DropDownList)rw.FindControl("DDLClosePO");
            if (_chkSelect.Checked)
            {
                countUpdates++;
                PPC.UPDATE_PORaise_ACC_CLOSE(rw.Cells[4].Text, rw.Cells[5].Text, rw.Cells[8].Text, Session["CookieConnection"].ToString(), rw.Cells[7].Text, Convert.ToInt32(rw.Cells[16].Text), DDLClosePO.SelectedValue);
                TimeNAction.LogCollection(Session["LoginName"].ToString());
            }
        }
        if (countUpdates > 0)
        {
            bindGrid(Session["CookieConnection"].ToString());
            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('Req. Raised Closed Successfully.');", true);

        }
    }


    
   
    protected void BTN_CloseREQFab_Click(object sender, EventArgs e)
     {
        int countUpdates = 0;
        foreach (Telerik.Web.UI.GridDataItem rw in GV_CloseReqFab.MasterTableView.Items)
        {
            CheckBox _chkSelect = (CheckBox)rw.FindControl("CHK_Select");
            if (_chkSelect.Checked)
            {
                countUpdates++;
                PPC.UPDATE_PORaise_FAB_CLOSE(rw.Cells[4].Text, rw.Cells[5].Text, rw.Cells[8].Text, Session["CookieConnection"].ToString(), rw.Cells[7].Text, Convert.ToInt32(rw.Cells[16].Text));
                TimeNAction.LogCollection(Session["LoginName"].ToString());
            }
        }
        if (countUpdates > 0)
        {
            bindGridFab(Session["CookieConnection"].ToString());
            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "POPMSG", "javascript:alert('Req. Raised Closed Successfully.');", true);

        }

    }

  
    protected void GV_CloseReqAcc_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        List<PPCEntity> le = new List<PPCEntity>();
        le = PPC.BIND_REQ_FORM(Session["CookieConnection"].ToString());
        GV_CloseReqAcc.AllowCustomPaging = false;
        GV_CloseReqAcc.DataSource = le;
    }
    protected void GV_CloseReqFab_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        List<PPCEntity> le = new List<PPCEntity>();

        le = PPC.BIND_REQ_FORM_FAB(Session["CookieConnection"].ToString());

        GV_CloseReqFab.AllowCustomPaging = false;
        GV_CloseReqFab.DataSource = le;
    }
    protected void GV_CloseReqFab_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {

            GridDataItem itemS = (GridDataItem)e.Item;
            DropDownList DDLClosePO = (DropDownList)itemS.FindControl("DDLClosePO");
            DDLClosePO.Attributes.Add("onchange", " Chk_Select('" + itemS.ItemIndex + "')");
        }
    }
    protected void GV_CloseReqAcc_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {

            GridDataItem itemS = (GridDataItem)e.Item;
            DropDownList DDLClosePO = (DropDownList)itemS.FindControl("DDLClosePO");
            DDLClosePO.Attributes.Add("onchange", " Chk_SelectAcc('" + itemS.ItemIndex + "')");
        }
    }
}
