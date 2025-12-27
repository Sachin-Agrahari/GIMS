using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using Microsoft.ApplicationBlocks.Data;
using System.Data;

public partial class Production_New_Production : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            FillProdType();
        }
    }
    void FillProdType()
    {

        string str = string.Empty;
        str = "select  distinct process_Type from JOBCODE order by Process_type";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            ddl_Type.DataTextField = "Process_Type";
            ddl_Type.DataValueField = "Process_Type";
            ddl_Type.DataSource = dt;
            DataRow dr = dt.NewRow();
            dr["Process_Type"] = "---Select---";
            dt.Rows.InsertAt(dr, 0);
            ddl_Type.Items.Clear();
            ddl_Type.DataBind();

        }
        // SqlHelper
    }
    protected void ddl_Type_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_Type.SelectedValue != "---Select---")
        {
            iframe1.Visible = false;
            string str = string.Empty;
            str = "select CODE,JOB from  JOBCODE where Process_type='" + ddl_Type.SelectedValue + "' order by JOB";
            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                ddl_Job.DataTextField = "JOB";
                ddl_Job.DataValueField = "CODE";
                ddl_Job.DataSource = dt;
                ddl_Job.Items.Clear();
                DataRow dr = dt.NewRow();
                dr["JOB"] = "---Select---";
                dt.Rows.InsertAt(dr, 0);
                ddl_Job.DataBind();
                SetColorForExecute(1);
            }
        }
        else
        {

        }
    }
    protected void ddl_Job_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_Job.SelectedValue != "0")
        {
            iframe1.Visible = false;
            SetColorForExecute(1);
        }
    }
    protected void btnShow_Click(object sender, EventArgs e)
    {
        try
        {
            if ( ddl_Type.SelectedValue != "---Select---" && ddl_Job.SelectedValue != "0")
            {
                string Url=string.Empty;
                iframe1.Visible = true;
                if (ddl_Type.SelectedValue == "Order")
                    Url = "/Production_New/View/Order/DefaultPopup_Misl.aspx?dep_id=" + ddl_Job.SelectedValue + "";
                else
                 Url= "/Production_New/View/Received/Default.aspx?dep_id=" + ddl_Job.SelectedValue+"";
                iframe1.Attributes["src"] = Url;
              //  iframe1.ResolveUrl(Url);
                SetColorForExecute(0);
            }

        }
        catch { }
    }
    public void SetColorForExecute(int Status)
    {

        if (Status == 1)
        {
            btnShow.BackColor = System.Drawing.Color.OrangeRed;

        }
        else
        {
            btnShow.BackColor = System.Drawing.Color.WhiteSmoke;
        }
    }
}