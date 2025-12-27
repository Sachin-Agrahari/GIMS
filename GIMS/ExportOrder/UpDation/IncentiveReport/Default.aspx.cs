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

public partial class ExportOrder_UpDation_IncentiveReport_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            txtDFrom.Text = DateTime.Now.AddDays(-5).ToString("dd-MMM-yyyy");
            txtDTo.Text = DateTime.Now.ToString("dd-MMM-yyyy");

            string str = " Select PREMISES.N_CompCode,PREMISES.CompCode  from Production P inner join PREMISES on P.CompCode = PREMISES.CompCode ";
            str += " where PREMISES.N_CompCode <> '' and ISNULL(PREMISES.Work_Online ,'') = 'Y' ";
            str += " Group By PREMISES.N_CompCode,PREMISES.CompCode  Order By PREMISES.N_CompCode,PREMISES.CompCode ";
            ddl_Premises.DataSource = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            ddl_Premises.DataValueField = "CompCode";
            ddl_Premises.DataTextField = "N_CompCode";
            ddl_Premises.DataBind();
            BindGrid();
        }
    }
    protected void gvIncentive_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        try
        {
            if (e.Item is GridDataItem)
            {
                Label lbl_LineNo = ((Label)e.Item.FindControl("lbl_LineNo"));

                DropDownList ddl_Fname = ((DropDownList)e.Item.FindControl("ddl_Fname"));
                Label lbl_FName = ((Label)e.Item.FindControl("lbl_FName"));
                DataTable DT = new DataTable();
                String str = "Sp_IncentiveDetail '" + txtDFrom.Text + "','" + txtDTo.Text + "','" + ddl_Premises.SelectedValue.ToString().Trim() + "','" + lbl_LineNo.Text + "','FLOOR INCHARGE'";
                DT = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                ddl_Fname.DataSource = DT;
                ddl_Fname.DataValueField = "Empl_Name";
                ddl_Fname.DataTextField = "Code";
                ddl_Fname.DataBind();
                if (DT.Rows.Count > 0)
                    lbl_FName.Text = DT.Rows[0][1].ToString();


                DropDownList ddl_Sname = ((DropDownList)e.Item.FindControl("ddl_Sname"));
                Label lbl_SName = ((Label)e.Item.FindControl("lbl_SName"));
                str = "Sp_IncentiveDetail '" + txtDFrom.Text + "','" + txtDTo.Text + "','" + ddl_Premises.SelectedValue.ToString().Trim() + "','" + lbl_LineNo.Text + "','SUPERVISOR'";
                DT = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                ddl_Sname.DataSource = DT;
                ddl_Sname.DataValueField = "Empl_Name";
                ddl_Sname.DataTextField = "Code";
                ddl_Sname.DataBind();
                if (DT.Rows.Count > 0)
                    lbl_SName.Text = DT.Rows[0][1].ToString();


                DropDownList ddl_QCname = ((DropDownList)e.Item.FindControl("ddl_QCname"));
                Label lbl_QCName = ((Label)e.Item.FindControl("lbl_QCName"));
                str = "Sp_IncentiveDetail '" + txtDFrom.Text + "','" + txtDTo.Text + "','" + ddl_Premises.SelectedValue.ToString().Trim() + "','" + lbl_LineNo.Text + "','QC'";
                DT = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                ddl_QCname.DataSource = DT;
                ddl_QCname.DataValueField = "Empl_Name";
                ddl_QCname.DataTextField = "Code";
                ddl_QCname.DataBind();
                if (DT.Rows.Count > 0)
                    lbl_QCName.Text = DT.Rows[0][1].ToString();

                DropDownList ddl_QAname = ((DropDownList)e.Item.FindControl("ddl_QAname"));
                Label lbl_QAName = ((Label)e.Item.FindControl("lbl_QAName"));
                str = "Sp_IncentiveDetail '" + txtDFrom.Text + "','" + txtDTo.Text + "','" + ddl_Premises.SelectedValue.ToString().Trim() + "','" + lbl_LineNo.Text + "','QA'";
                DT = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                ddl_QAname.DataSource = DT;
                ddl_QAname.DataValueField = "Empl_Name";
                ddl_QAname.DataTextField = "Code";
                ddl_QAname.DataBind();
                if (DT.Rows.Count > 0)
                    lbl_QAName.Text = DT.Rows[0][1].ToString();

            }
        }
        catch
        { }
    }

    protected void ddl_QAname_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList ddl_QAname = (DropDownList)sender;

        Label lbl_QAName = (Label)ddl_QAname.FindControl("lbl_QAName");
        lbl_QAName.Text = ddl_QAname.SelectedValue;
    }

    protected void ddl_QCname_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList ddl_QCname = (DropDownList)sender;

        Label lbl_QCName = (Label)ddl_QCname.FindControl("lbl_QCName");
        lbl_QCName.Text = ddl_QCname.SelectedValue;
    }

    protected void ddl_Sname_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList ddl_Sname = (DropDownList)sender;

        Label lbl_SName = (Label)ddl_Sname.FindControl("lbl_SName");
        lbl_SName.Text = ddl_Sname.SelectedValue;
    }

    protected void ddl_Fname_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList ddl_Fname = (DropDownList)sender;

        Label lbl_FName = (Label)ddl_Fname.FindControl("lbl_FName");
        lbl_FName.Text = ddl_Fname.SelectedValue;
    }

    protected void btnView_Click(object sender, EventArgs e)
    {
        BindGrid();
    }
    public void BindGrid()
    {
        string str = "Sp_IncentiveDetail '" + txtDFrom.Text + "','" + txtDTo.Text + "','" + ddl_Premises.SelectedValue + "','','' ";
        gvIncentive.DataSource = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        gvIncentive.DataBind();
    }
    protected void BtnSave_Click(object sender, EventArgs e)
    {
        for (int i = 0; i < gvIncentive.Items.Count; i++)
        {
            
                 Label lbl_StyleNo=(Label)gvIncentive.Items[i].FindControl("lbl_StyleNo");
            
        }
    }
}