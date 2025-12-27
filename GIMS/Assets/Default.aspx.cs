using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Assets_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            string str = "ViewAsset 0,''";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),CommandType.Text, str).Tables[0];
            ddl_Premises.DataSource = dt;
            ddl_Premises.DataTextField = "INSTALLED_UNIT";
            ddl_Premises.DataValueField = "INSTALLED_UNIT";
            ddl_Premises.DataBind();

            str = "ViewAsset 1,''";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            ddl_HostName.DataSource = dt;
            ddl_HostName.DataTextField = "HOST_NAME";
            ddl_HostName.DataValueField = "HOST_NAME";
            ddl_HostName.DataBind();

            str = "ViewAsset 8,''";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            DDL_Make.DataSource = dt;
            DDL_Make.DataTextField = "MAKE";
            DDL_Make.DataValueField = "MAKE";
            DDL_Make.DataBind();

            str = "ViewAsset 9,''";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            DDL_Model.DataSource = dt;
            DDL_Model.DataTextField = "Model_Number";
            DDL_Model.DataValueField = "Model_Number";
            DDL_Model.DataBind();

            str = "ViewAsset 3,''";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            ddl_cpuasset.DataSource = dt;
            ddl_cpuasset.DataTextField = "CPU_Asset_code";
            ddl_cpuasset.DataValueField = "CPU_Asset_code";
            ddl_cpuasset.DataBind();

            str = "ViewAsset 12,''";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            DDL_BilledOs.DataSource = dt;
            DDL_BilledOs.DataTextField = "Billed_OS";
            DDL_BilledOs.DataValueField = "Billed_OS";
            DDL_BilledOs.DataBind();

            str = "ViewAsset 13,''";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            ddl_BillSrno.DataSource = dt;
            ddl_BillSrno.DataTextField = "Billed_Sr_no";
            ddl_BillSrno.DataValueField = "Billed_Sr_no";
            ddl_BillSrno.DataBind();

            str = "ViewAsset 14,'','','','','','','','','','','All'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            ddl_BillVendor.DataSource = dt;
            ddl_BillVendor.DataTextField = "Bill_Vendor";
            ddl_BillVendor.DataValueField = "Bill_Vendor";
            ddl_BillVendor.DataBind();

            if (Request.QueryString["CPUCODE"] != null)
                ddl_cpuasset.Text = Request.QueryString["CPUCODE"].ToString();

            BindData();
        }

    }
    protected void BtnView_Click(object sender, EventArgs e)
    {
        BindData();
    }

    public string GetReqNoFrom()
    {
        string s = "";
        try
        {
            for (int i = 0; i < DDL_Make.Items.Count; i++)
            {
                if (((CheckBox)DDL_Make.Items[i].FindControl("cbxItem")).Checked == true)
                {
                    s = s + DDL_Make.Items[i].Text + ",";
                }
            }

        }
        catch
        {
        }
        return s.TrimEnd(',');
    }

    void BindData()
    {
        string Make = "";
        int Scrap = 0;
        Make = GetReqNoFrom();
        
        if (ChkScrap.Checked == true)
            Scrap = 1;

        if (ChkAll.Checked == true)
        {
            GridView1.DataSource = ViewSketch1.getData(10, ddl_Premises.Text, ddl_HostName.Text, ddl_cpuasset.Text, Make, DDL_Model.Text, DDL_ALicenseType.Text, DDL_BilledOs.Text, DDL_MachineType.SelectedValue.ToString(), ddl_BillSrno.Text, ddl_BillVendor.Text, Scrap, txtAssetCode.Text);
            ViewSketch1.BindGrid(10, ddl_Premises.Text, ddl_HostName.Text, ddl_cpuasset.Text, Make, DDL_Model.Text, DDL_ALicenseType.Text, DDL_BilledOs.Text, DDL_MachineType.SelectedValue.ToString(), ddl_BillSrno.Text, ddl_BillVendor.Text, Scrap, txtAssetCode.Text);
        }
        if (ChkAttached.Checked == true)
        {
            GridView1.DataSource = ViewSketch1.getData(5, ddl_Premises.Text, ddl_HostName.Text, ddl_cpuasset.Text, Make, DDL_Model.Text, DDL_ALicenseType.Text, DDL_BilledOs.Text, DDL_MachineType.SelectedValue.ToString(), ddl_BillSrno.Text, ddl_BillVendor.Text, Scrap, txtAssetCode.Text);
            ViewSketch1.BindGrid(5, ddl_Premises.Text, ddl_HostName.Text, ddl_cpuasset.Text, Make, DDL_Model.Text, DDL_ALicenseType.Text, DDL_BilledOs.Text, DDL_MachineType.SelectedValue.ToString(), ddl_BillSrno.Text, ddl_BillVendor.Text, Scrap, txtAssetCode.Text);
        }
        if (ChkUnAttached.Checked == true)
        {
            GridView1.DataSource = ViewSketch1.getData(6, ddl_Premises.Text, ddl_HostName.Text, ddl_cpuasset.Text, Make, DDL_Model.Text, DDL_ALicenseType.Text, DDL_BilledOs.Text, DDL_MachineType.SelectedValue.ToString(), ddl_BillSrno.Text, ddl_BillVendor.Text, Scrap, txtAssetCode.Text);
            ViewSketch1.BindGrid(6, ddl_Premises.Text, ddl_HostName.Text, ddl_cpuasset.Text, Make, DDL_Model.Text, DDL_ALicenseType.Text, DDL_BilledOs.Text, DDL_MachineType.SelectedValue.ToString(), ddl_BillSrno.Text, ddl_BillVendor.Text, Scrap, txtAssetCode.Text);
        }
        if (ChkDamaged.Checked == true)
        {
            GridView1.DataSource = ViewSketch1.getData(7, ddl_Premises.Text, ddl_HostName.Text, ddl_cpuasset.Text, Make, DDL_Model.Text, DDL_ALicenseType.Text, DDL_BilledOs.Text, DDL_MachineType.SelectedValue.ToString(), ddl_BillSrno.Text, ddl_BillVendor.Text, Scrap, txtAssetCode.Text);
            ((HiddenField)ViewSketch1.FindControl("hd_value")).Value = "7";
            ViewSketch1.BindGrid(7, ddl_Premises.Text, ddl_HostName.Text, ddl_cpuasset.Text, Make, DDL_Model.Text, DDL_ALicenseType.Text, DDL_BilledOs.Text, DDL_MachineType.SelectedValue.ToString(), ddl_BillSrno.Text, ddl_BillVendor.Text, Scrap, txtAssetCode.Text);
        }
        if (ChkActDamaged.Checked == true)
        {
            GridView1.DataSource = ViewSketch1.getData(11, ddl_Premises.Text, ddl_HostName.Text, ddl_cpuasset.Text, Make, DDL_Model.Text, DDL_ALicenseType.Text, DDL_BilledOs.Text, DDL_MachineType.SelectedValue.ToString(), ddl_BillSrno.Text, ddl_BillVendor.Text, Scrap, txtAssetCode.Text);
            ViewSketch1.BindGrid(11, ddl_Premises.Text, ddl_HostName.Text, ddl_cpuasset.Text, Make, DDL_Model.Text, DDL_ALicenseType.Text, DDL_BilledOs.Text, DDL_MachineType.SelectedValue.ToString(), ddl_BillSrno.Text, ddl_BillVendor.Text, Scrap, txtAssetCode.Text);
        }
        GridView1.DataBind();
        lblCount.Text = GridView1.Rows.Count.ToString();
    }

    void Export()
    {
        if (GridView1.Rows.Count > 0)
        {
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "AssetImage.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            GridView1.Visible = true;
            GridView1.AllowPaging = false;
            GridView1.HeaderRow.Style.Add("background-color", "#6B696B");

            GridView1.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
            GridView1.Visible = false;
        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "key_name", "alert('No Data to Download')", true);
        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        return;
    }
    protected void BtnExport_Click(object sender, EventArgs e)
    {        
        Export();
    }
    protected void BtnUpdateRecord_Click(object sender, EventArgs e)
    {
        DataList DL = (DataList)ViewSketch1.FindControl("dl_tvolunteer");
        foreach (DataListItem item in DL.Items)
        {
            HiddenField HAssetID = (HiddenField)item.FindControl("HAssetID");
            DropDownList  DDL_LicenseType = (DropDownList)item.FindControl("DDL_LicenseType");
            DropDownList ddl_Billed_OS = (DropDownList)item.FindControl("ddl_Billed_OS");
            DropDownList ddl_Vendor = (DropDownList)item.FindControl("ddl_Vendor");
            CheckBox  ChkActualDamaged = (CheckBox)item.FindControl("ChkActualDamaged");

            string str = " UpdateAssets " + HAssetID.Value + ",'" + DDL_LicenseType.Text + "','" + (ChkActualDamaged.Checked == true ? "Yes" : "No") + "','" + ddl_Billed_OS.Text + "','" + ddl_Vendor.Text + "' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
        }

        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "key_name", "alert('Updated Successfully')", true);
        
    }
    protected void BtnExportPDF_Click(object sender, EventArgs e)
    {
        
        string Make = "",Query="";
        int  Scrap=0;

        if (ChkScrap.Checked == true)
            Scrap = 1;

        Make = GetReqNoFrom();
        if (ChkAll.Checked == true)
        {
            Query = ViewSketch1.CreateString(10, ddl_Premises.Text, ddl_HostName.Text, ddl_cpuasset.Text, Make, DDL_Model.Text, DDL_ALicenseType.Text, DDL_BilledOs.Text, DDL_MachineType.SelectedValue.ToString(), ddl_BillSrno.Text, ddl_BillVendor.Text, Scrap, txtAssetCode.Text);
        }
        if (ChkAttached.Checked == true)
        {
            Query = ViewSketch1.CreateString(5, ddl_Premises.Text, ddl_HostName.Text, ddl_cpuasset.Text, Make, DDL_Model.Text, DDL_ALicenseType.Text, DDL_BilledOs.Text, DDL_MachineType.SelectedValue.ToString(), ddl_BillSrno.Text, ddl_BillVendor.Text, Scrap, txtAssetCode.Text);
        }
        if (ChkUnAttached.Checked == true)
        {
            Query = ViewSketch1.CreateString(6, ddl_Premises.Text, ddl_HostName.Text, ddl_cpuasset.Text, Make, DDL_Model.Text, DDL_ALicenseType.Text, DDL_BilledOs.Text, DDL_MachineType.SelectedValue.ToString(), ddl_BillSrno.Text, ddl_BillVendor.Text, Scrap, txtAssetCode.Text);
        }
        if (ChkDamaged.Checked == true)
        {
            Query = ViewSketch1.CreateString(7, ddl_Premises.Text, ddl_HostName.Text, ddl_cpuasset.Text, Make, DDL_Model.Text, DDL_ALicenseType.Text, DDL_BilledOs.Text, DDL_MachineType.SelectedValue.ToString(), ddl_BillSrno.Text, ddl_BillVendor.Text, Scrap, txtAssetCode.Text);
        }
        if (ChkActDamaged.Checked == true)
        {
            Query = ViewSketch1.CreateString(11, ddl_Premises.Text, ddl_HostName.Text, ddl_cpuasset.Text, Make, DDL_Model.Text, DDL_ALicenseType.Text, DDL_BilledOs.Text, DDL_MachineType.SelectedValue.ToString(), ddl_BillSrno.Text, ddl_BillVendor.Text, Scrap, txtAssetCode.Text);
        }

        Session["Query"] = Query;
        //if (ChkWithTag.Checked == true )
        //    Response.Redirect("AssetView.aspx?Type=1");
        //else
        //    Response.Redirect("AssetView.aspx?Type=2");

        if (ddl_tag.Text == "Tag Only")
            Response.Redirect("AssetView.aspx?Type=3");
        else if (ddl_tag.Text == "With Tag")
            Response.Redirect("AssetView.aspx?Type=1");
        else if (ddl_tag.Text == "Bill Only")
            Response.Redirect("AssetView.aspx?Type=2");


    }
    protected void DDL_BilledOs_SelectedIndexChanged(object sender, EventArgs e)
    {
        int Scrap = 0;
        if (ChkScrap.Checked == true)
            Scrap = 1;

        string str = "ViewAsset 13,'','','','','','','','" + DDL_BilledOs.Text + "','',''," + Scrap + "";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        ddl_BillSrno.DataSource = dt;
        ddl_BillSrno.DataTextField = "Billed_Sr_no";
        ddl_BillSrno.DataValueField = "Billed_Sr_no";
        ddl_BillSrno.DataBind();
    }
}