using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data.SqlClient;

public partial class TandAapproval_EmployeeTaskStatus : System.Web.UI.Page
{
    string str = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            pnl_Up.Visible = false;
            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            BindGrid();
            txtdateU_Proc.Text = DateTime.Now.ToString("dd-MMM-yyyy");
        }
    }

    public void BindGrid()
    {
        try
        {
           
            DataTable dt = new DataTable();
            // str = "Select * from Ol_EmployeeTask_Status where Date='" + txtDate.Text + "' order by case when ";
            str = "Select * from Ol_EmployeeTask_Status where (Complete_Date='" + txtDate.Text + "' and Task_Status = 'Complete') OR  Task_Status <> 'Complete' order by case  Task_Status when 'InProcess' then 1 when 'Pending' then 2 when 'Complete' Then 3 End ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                          CommandType.Text, str).Tables[0];
            GrdEmployeeTask.DataSource = dt;
            GrdEmployeeTask.DataBind();
            pnl_Up.Visible = false;
            // MergeRows(GrdEmployeeTask);
        }
        catch { }

    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        str = "";
        for (int i = 0; i < GrdEmployeeTask.Items.Count; i++)
        {
            TextBox TxtPriority = ((TextBox)GrdEmployeeTask.Items[i].FindControl("TxtPriority"));
            Label LblSno = ((Label)GrdEmployeeTask.Items[i].FindControl("LblSno"));
            DropDownList DDlStatus = ((DropDownList)GrdEmployeeTask.Items[i].FindControl("DDlStatus"));
            DropDownList DDlPriority = (DropDownList)GrdEmployeeTask.Items[i].FindControl("DDlPriority");          

            if (DDlStatus.Text.Trim().ToUpper() =="Complete".Trim().ToUpper())
            {                
                str = "Update Ol_EmployeeTask_Status Set Task_Priority ='" + DDlPriority.SelectedItem.Text + "',Task_Status='" + DDlStatus.SelectedItem.Text + "',Complete_Date='" + DateTime.Now.ToString("dd-MMM-yyyy") + "' where Srno =  '" + LblSno.Text + "' ";
            }
            else
            {
                str = "Update Ol_EmployeeTask_Status Set Task_Priority ='" + DDlPriority.SelectedItem.Text + "',Task_Status='" + DDlStatus.SelectedItem.Text + "' where Srno =  '" + LblSno.Text + "' ";
            }
            
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
        }
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Record saved successfully.');", true);
        BindGrid();
    }
    protected void GrdEmployeeTask_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            DropDownList DDlStatus = (DropDownList)e.Item.FindControl("DDlStatus");
            Label LblStatus = (Label)e.Item.FindControl("LblStatus");
            DDlStatus.SelectedValue = LblStatus.Text;

            DropDownList DDlPriority = (DropDownList)e.Item.FindControl("DDlPriority");
            TextBox TxtPriority = (TextBox)e.Item.FindControl("TxtPriority");
            DDlPriority.SelectedValue = TxtPriority.Text;

            if(LblStatus.Text == "Complete")
            {
                e.Item.ForeColor = System.Drawing.Color.Green;
            }
        }
    }

    public static void MergeRows(RadGrid RadGrid1)
    {
        try
        {
            RadGrid LblTL = (RadGrid)RadGrid1.FindControl("LblTL");
            DataTable DT = (DataTable)RadGrid1.DataSource;
            DataView dv = new DataView(DT);//For getting Grouping row count

            for (int j = 0; j < RadGrid1.Items.Count; j++)
            {
                dv.RowFilter = "LblTL='" + DT.Rows[j]["LblTL"].ToString() + "'";
                int rowspan_count = 0;
                rowspan_count = dv.Count;
                RadGrid1.Items[j]["LblTL"].RowSpan = rowspan_count;
                //  RadGrid1.Items[j]["Check"].RowSpan = rowspan_count;
                for (int i = 1; i < rowspan_count; i++)
                {
                    // RadGrid1.Items[j + i]["Check"].Visible = false;
                    RadGrid1.Items[j + i]["LblTL"].Visible = false;
                }
                j = j + rowspan_count - 1;
            }



        }
        catch { }
    }
    protected void txtDate_TextChanged(object sender, EventArgs e)
    {
        try
        {
            pnl_Up.Visible = false;
            Rad_Grid_Up_Proc.Visible = false;
            GrdEmployeeTask.Visible = true;
            BindGrid();    
     
        }
        catch { }
    }
    protected void btnSaveUP_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = new DataTable();
            SqlParameter[] paramsToStore = new SqlParameter[8];

            paramsToStore[0] = new SqlParameter("@En_date", SqlDbType.DateTime);
            paramsToStore[0].Value = txtdateU_Proc.Text;

            paramsToStore[1] = new SqlParameter("@UP_Type", SqlDbType.NVarChar);
            paramsToStore[1].Value = ddl_Type_up.SelectedItem.ToString();
            paramsToStore[2] = new SqlParameter("@Up_Name", SqlDbType.NVarChar);
            paramsToStore[2].Value = txt_Name_Up.Text;
            paramsToStore[3] = new SqlParameter("@Up_Database_Name", SqlDbType.NVarChar);
            paramsToStore[3].Value = txt_database_name.Text;
            paramsToStore[4] = new SqlParameter("@Form", SqlDbType.NVarChar);
            paramsToStore[4].Value = txt_FormName.Text;
            paramsToStore[5] = new SqlParameter("@Up_Action", SqlDbType.NVarChar);
            paramsToStore[5].Value = ddl_Action_Up.SelectedItem.ToString();
            paramsToStore[6] = new SqlParameter("@Up_active", SqlDbType.NVarChar);
            paramsToStore[6].Value = ddl_Active_Staus.SelectedItem.ToString();
            paramsToStore[7] = new SqlParameter("@Remark", SqlDbType.NVarChar);
            paramsToStore[7].Value = txt_Remark.Text;

            int res = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_update_Proc_log", paramsToStore);
         if (res>0)
         {
             ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Record saved successfully.');", true);
             empltBox();
             GrdEmployeeTask.Visible = false;
             BindGrid_Up();
         }
        }
        catch { }
    }
    protected void Rad_Grid_Up_Proc_ItemDataBound(object sender, GridItemEventArgs e)
    {

    }
    void empltBox()
    {
        txtdateU_Proc.Text = "";
        txt_Name_Up.Text = "";
        txt_FormName.Text = "";
        txt_database_name.Text = "";
        ddl_Action_Up.SelectedValue = "0";
        ddl_Active_Staus.SelectedValue = "0";
        ddl_Type_up.SelectedValue = "0";
        txt_Remark.Text = String.Empty;
    }
    public void BindGrid_Up()
    {
        try
        {

            DataTable dt = new DataTable();

            str = "Select * from ol_Update_Proc_Log ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                          CommandType.Text, str).Tables[0];
            Rad_Grid_Up_Proc.DataSource = dt;
            Rad_Grid_Up_Proc.DataBind();
        }
        catch { }
    }
    protected void lbl_Updated_Click(object sender, EventArgs e)
    {
        GrdEmployeeTask.Visible = false;
        pnl_Up.Visible = true;
        Rad_Grid_Up_Proc.Visible = true;
        BindGrid_Up();
       
    }
    protected void lbl_all_Click(object sender, EventArgs e)
    {
        pnl_Up.Visible = true;
        Rad_Grid_Up_Proc.Visible = true;
        DataTable dt = new DataTable();

        str = "Select * from ol_Update_Proc_Log where Up_active='yes' ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                      CommandType.Text, str).Tables[0];
        if(dt.Rows.Count>0)
        {
            GrdEmployeeTask.Visible = false;
            Rad_Grid_Up_Proc.DataSource = dt;
            Rad_Grid_Up_Proc.DataBind();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('No Matching Record..');", true);
        }
      

    }
    protected void lbl_Main_Click(object sender, EventArgs e)
    {
       
            pnl_Up.Visible = false;
            Rad_Grid_Up_Proc.Visible = false;
            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            GrdEmployeeTask.Visible = true;
            BindGrid();
            txtdateU_Proc.Text = DateTime.Now.ToString("dd-MMM-yyyy");
     
    }
}