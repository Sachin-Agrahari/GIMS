using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using EntityClass;
using DataAccess;
using Telerik.Web;
using System.Data;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using Telerik.Web.UI;


public partial class TandAapproval_Control_FabricControl : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
      
    
    }


    void FillFabricDetail()
    {
        //try
        //{

            string str = string.Empty;


            str = "SELECT FABRIC,ID FROM FABRIC where fabric is not null  order by fabric";
            // RadComboBox DDL_Fabric = (RadComboBox)edititem.FindControl("DDL_Fabric");        
            fillDropDown(DDL_Fabric, str, "FABRIC", "ID", "FABRIC");

            str = "SELECT DISTINCT([PRINT]),ID FROM [PRINT] where [print] is not null order by [print]";
            fillDropDown(DDL_Print, str, "PRINT", "ID", "Print");

           // //str = "SELECT FABRICWIDTH.WIDTH FROM FABRIC,QUALITY,FABRICWIDTH WHERE FABRIC.ID=FABRICWIDTH.FABRIC AND QUALITY.ID=FABRICWIDTH.QUALITY AND FABRIC.FABRIC='" & (FORM1.Fab_con.TextMatrix(FORM1.Fab_con.row, 0)) & "' AND QUALITY.QUALITY='" & (FORM1.Fab_con.TextMatrix(FORM1.Fab_con.row, 3)) & "' And FABRICWIDTH.WIDTH is not null GROUP BY FABRICWIDTH.Width";
           // //str = "SELECT FABRICWIDTH.WIDTH FROM FABRIC,QUALITY,FABRICWIDTH WHERE FABRIC.ID=FABRICWIDTH.FABRIC AND QUALITY.ID=FABRICWIDTH.QUALITY And FABRICWIDTH.WIDTH is not null GROUP BY FABRICWIDTH.Width";

            str = "SELECT DISTINCT(NAME),ID FROM COLOUR where [name] is not null order by name";
            fillDropDown(DDL_namedos, str, "NAME", "ID", "Colour");

            // str = "SELECT QUALITY.QUALITY FROM FABRIC INNER JOIN QUALITY ON FABRIC.id = QUALITY.FABRIC WHERE (((FABRIC.FABRIC)='" & DDL_Fabric.SelectedValue & "'))GROUP BY QUALITY.QUALITY";
            str = "SELECT QUALITY.QUALITY,QUALITY.ID FROM QUALITY  where FAbric = " + DDL_Fabric.SelectedValue + " GROUP BY QUALITY.QUALITY,QUALITY.ID";
            fillDropDown(DDL_QUALITY, str, "QUALITY", "ID", "QUALITY");

            str = " Select width from FABRICWIDTH where Fabric =" + DDL_Fabric.SelectedValue + " and Quality =" + DDL_QUALITY.SelectedValue + " ";
            fillDropDown(DDL_width, str, "WIDTH", "", "WIDTH");


            object tocValue = DataBinder.Eval(DataItem, "cutting_avg");
            if (tocValue != DBNull.Value)
                txtg_CuttingAvg.Text = ((Double)tocValue).ToString();

            DDL_fabric_type.Items.Add("Main");
            DDL_fabric_type.Items.Add("Linning");
            DDL_fabric_type.Items.Add("Other Fabric");
            tocValue = DataBinder.Eval(DataItem, "fabric_type");
            if (tocValue != DBNull.Value && tocValue.ToString() != "0")
                DDL_fabric_type.SelectedValue = (string)tocValue;

            DDL_fabric_processed.Items.Add("");
            DDL_fabric_processed.Items.Add("Grey");
            DDL_fabric_processed.Items.Add("Process");
            tocValue = DataBinder.Eval(DataItem, "fabric_processed");
            if (tocValue != DBNull.Value && tocValue.ToString() != "0")
                if (((Boolean)tocValue) == true)
                    DDL_fabric_processed.Text = "Process";
                else if (((Boolean)tocValue) == false)
                    DDL_fabric_processed.Text = "Grey";

            str = "select job from Jobcode where Process_Type= 'Order' And Consumption = 1 order by [Job]";
            fillDropDown(DDL_required_for, str, "job", "", "required_for");

            DDL_DaysType.Items.Add("Before");
            DDL_DaysType.Items.Add("After");
            tocValue = DataBinder.Eval(DataItem, "DaysType");
            if (tocValue != DBNull.Value && tocValue.ToString() != "0")
                DDL_DaysType.Text = (string)tocValue;

            str = "Select ID,purchase_type from purchase_Type order by purchase_type";
            fillDropDown(DDL_purchase_typeStr1, str, "purchase_type", "ID", "purchase_type");

            DDL_SizeBreakUp.Items.Add("No");
            DDL_SizeBreakUp.Items.Add("Yes");
            tocValue = DataBinder.Eval(DataItem, "Size_Break");
            if (((Boolean)tocValue) == true)
                DDL_SizeBreakUp.Text = "Yes";
            else if (((Boolean)tocValue) == false)
                DDL_SizeBreakUp.Text = "No";

            tocValue = DataBinder.Eval(DataItem, "revised_cutting_avg");
            if (tocValue != DBNull.Value)
                txtg_Remark.Text = ((Double)tocValue).ToString();


            str = "Select Unit.ID,Units from Fabric inner Join Unit on Unit.Units = Fabric.UOM where Fabric.ID =  " + DDL_Fabric.SelectedValue + " ";
            fillDropDown(DDL_ConsUnit, str, "UNITS", "id", "iUnit");

            tocValue = DataBinder.Eval(DataItem, "iUnit");
            if (tocValue != DBNull.Value && tocValue.ToString() != "0")
            {
                str = "select description,ID from conv_unit where iunit=" + tocValue.ToString() + " ";//where Fabric = '" & (Trim(FORM1.Fab_con.TextMatrix(FORM1.Fab_con.row, 0))) & "'";        
                fillDropDown(DDL_PurchaseUnit, str, "description", "ID", "PUnit");
            }

            //str = "SELECT FABRICWIDTH.WIDTH FROM FABRIC,QUALITY,FABRICWIDTH WHERE FABRIC.ID=FABRICWIDTH.FABRIC AND QUALITY.ID=FABRICWIDTH.QUALITY AND  FABRICWIDTH.WIDTH is not null GROUP BY FABRICWIDTH.Width ";
            //str = "SELECT FABRICWIDTH.WIDTH FROM FABRIC,QUALITY,FABRICWIDTH WHERE FABRIC.ID=FABRICWIDTH.FABRIC AND QUALITY.ID=FABRICWIDTH.QUALITY AND FABRIC.FABRIC='" & (FORM1.Fab_con.TextMatrix(FORM1.Fab_con.row, 0)) & "' AND QUALITY.QUALITY='" & (FORM1.Fab_con.TextMatrix(FORM1.Fab_con.row, 3)) & "' And FABRICWIDTH.WIDTH is not null GROUP BY FABRICWIDTH.Width ";        
            str = " Select width from FABRICWIDTH where Fabric =" + DDL_Fabric.SelectedValue + " and Quality =" + DDL_QUALITY.SelectedValue + " ";
            fillDropDown(DDL_Greywidth, str, "WIDTH", "", "greyWidth");

            str = "SELECT process_Type,ID FROM process where process_Type is not null GROUP BY process_Type,ID";
            fillDropDown(DDL_ProcessType, str, "process_Type", "ID", "Process");

            DDL_ColorReq.Items.Add("No");
            DDL_ColorReq.Items.Add("Yes");
            tocValue = DataBinder.Eval(DataItem, "ColReq");
            if (tocValue != DBNull.Value)
                if (((int)tocValue) == 1)
                    DDL_ColorReq.Text = "Yes";
                else if (((int)tocValue) == 0)
                    DDL_ColorReq.Text = "No";

            DDL_BreakUp.Items.Add("No");
            DDL_BreakUp.Items.Add("Yes");
            tocValue = DataBinder.Eval(DataItem, "edpBreakUp");
            if (tocValue != DBNull.Value)
                if (((int)tocValue) == 1)
                    DDL_BreakUp.Text = "Yes";
                else if (((int)tocValue) == 0)
                    DDL_BreakUp.Text = "No";


            DDL_PrintReq.Items.Add("No");
            DDL_PrintReq.Items.Add("Yes");
            tocValue = DataBinder.Eval(DataItem, "PrintReq");
            if (tocValue != DBNull.Value)
                if (((int)tocValue) == 1)
                    DDL_PrintReq.Text = "Yes";
                else if (((int)tocValue) == 0)
                    DDL_PrintReq.Text = "No";

            tocValue = DataBinder.Eval(DataItem, "FabricDays");
            if (tocValue != DBNull.Value)
                txtg_FabricDays.Text = tocValue.ToString();

            tocValue = DataBinder.Eval(DataItem, "revised_cutting_avg");
            if (tocValue != DBNull.Value)
                txtg_RevisedAverage.Text = tocValue.ToString();

            tocValue = DataBinder.Eval(DataItem, "Sample_avg");
            if (tocValue != DBNull.Value)
                txtg_SAvg.Text = tocValue.ToString();

            tocValue = DataBinder.Eval(DataItem, "Style_Ref_Id");
            if (tocValue != DBNull.Value)
                Style_Ref_Id.Value = tocValue.ToString();

           // FillSize();
            tocValue = DataBinder.Eval(DataItem, "ID");
            if (tocValue != DBNull.Value)
                FillSizeDATA(tocValue.ToString());
           

        //}
        //catch { }
    }


    void FillSizeDATA(string ID)
    {
        try
        {
            DataTable dt = new DataTable();
            string strSelect = "Select Size_MA.*,Style_Acc_Fab_Size.S1 avg1,Style_Acc_Fab_Size.S2 avg2,Style_Acc_Fab_Size.S3 avg3,Style_Acc_Fab_Size.S4 avg4,Style_Acc_Fab_Size.S5 avg5,Style_Acc_Fab_Size.S6 avg6,Style_Acc_Fab_Size.S7 avg7,Style_Acc_Fab_Size.S8 avg8 ";
            strSelect += " ,Style_Acc_Fab_Size.S9 avg9,Style_Acc_Fab_Size.S10 avg10,Style_Acc_Fab_Size.S11 avg11,Style_Acc_Fab_Size.S12 avg12,Style_Acc_Fab_Size.S13 avg13,Style_Acc_Fab_Size.S14 avg14,Style_Acc_Fab_Size.S15 avg15 from Size_MA inner join Style_Acc_Fab_Size on Style_Acc_Fab_Size.Size_type = Size_MA.ID where Style_Acc_Fab_Size.[Type] = 'F' and Style_Fab_Acc_ID =35341";

           // string str = " Select * from dbo.STYLE_SIZE_DELIVERY where EDP_NUMBER = '11-7049-01'";
      
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                     CommandType.Text, strSelect).Tables[0];
            GVSize.DataSource = dt;
            GVSize.DataBind();

            for (int i = 1; i <= 15; i++)
            {
                if (dt.Rows[0]["S" + i.ToString()].ToString() != "0")
                    GVSize.Columns[i].HeaderText = dt.Rows[0]["S" + i.ToString()].ToString();
                else
                    (GVSize.Rows[0].FindControl("txtS" + i.ToString()) as TextBox).Visible = false;
            }

        }
        catch { }
    }

    protected void DDL_Fabric_SelectedIndexChanged(object sender, EventArgs e)
    {
        string str = "SELECT QUALITY.QUALITY,QUALITY.ID FROM QUALITY  where FAbric = " + DDL_Fabric.SelectedValue + " GROUP BY QUALITY.QUALITY,QUALITY.ID";
        fillDropDown(DDL_QUALITY, str, "QUALITY", "ID", "QUALITY");

        str = "Select Unit.ID,Units from Fabric inner Join Unit on Unit.Units = Fabric.UOM where Fabric.ID =  " + DDL_Fabric.SelectedValue + " ";
        fillDropDown(DDL_ConsUnit, str, "UNITS", "id", "iUnit");

        str = " Select width from FABRICWIDTH where Fabric =" + DDL_Fabric.SelectedValue + " and Quality =" + DDL_QUALITY.SelectedValue + " ";
        fillDropDown(DDL_width, str, "WIDTH", "", "WIDTH");
        fillDropDown(DDL_Greywidth, str, "WIDTH", "", "greyWidth");

    }

    #region Web Form Designer generated code
    override protected void OnInit(EventArgs e)
    {
        //
        // CODEGEN: This call is required by the ASP.NET Web Form Designer.
        //
        InitializeComponent();
        base.OnInit(e);
    }

    /// <summary>
    ///          Required method for Designer support - do not modify
    ///          the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.DataBinding += new System.EventHandler(this.FabricControl_DataBinding);
    }

    protected void FabricControl_DataBinding(object sender, System.EventArgs e)
    {
       // FillFabricDetail();
    }

    #endregion
    private object _dataItem = null;
 
    public object DataItem
    {
        get
        {
            return this._dataItem;
        }
        set
        {
            this._dataItem = value;
        }
    }

    void FillSize()
    {
        string str = " Select * from dbo.STYLE_SIZE_DELIVERY where EDP_NUMBER = '11-7049-01'";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                 CommandType.Text, str).Tables[0];
        GVSize.DataSource = dt;
        GVSize.DataBind();

        for (int i = 1; i <= 15; i++)
        {
            if (dt.Rows[0]["S" + i.ToString()].ToString() != "0")
                GVSize.Columns[i].HeaderText = dt.Rows[0]["S" + i.ToString()].ToString();
            else
                (GVSize.Rows[0].FindControl("txtS" + i.ToString()) as TextBox).Visible = false;
        }
    }

    void fillDropDown(DropDownList ddl, string str, string DisplayMember, string ValueMember,string DataField)
    {
        //try
        //{
            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                     CommandType.Text, str).Tables[0];
            ddl.DataSource = dt;
            ddl.DataTextField = DisplayMember;
            if (ValueMember == "")
                ddl.DataValueField = DisplayMember;
            else
                ddl.DataValueField = ValueMember;
            ddl.DataBind();
            ddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", ""));

            if (DataField != "")
            {
                object tocValue = DataBinder.Eval(DataItem, DataField);
                if (tocValue != DBNull.Value)
                    if (tocValue.ToString() != "" && tocValue.ToString() != "0")
                    {
                        ddl.SelectedValue = tocValue.ToString();
                    }
            }
        //}
        //catch { }

    }
    protected void GVSize_PreRender(object sender, EventArgs e)
    {
        //string str = " Select * from dbo.STYLE_SIZE_DELIVERY where EDP_NUMBER = '11-7049-01'";
        //DataTable dt = new DataTable();
        //dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
        //         CommandType.Text, str).Tables[0];


        //for (int i = 1; i <= 15; i++)
        //{
        //    GVSize.Columns[i].HeaderText = dt.Rows[0]["S"+i.ToString()].ToString();
        //}
    }
    protected void DDL_SizeBreakUp_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DDL_SizeBreakUp.Text == "Yes")
        {
            GVSize.Visible = true;
        }
        else
        {
            GVSize.Visible = false;
        }
    }
    protected void GVSize_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    string str = "Select id,size_type from Size_MA";
        //    DropDownList ddlSizeType = (DropDownList)e.Row.FindControl("ddlSizeType");
        //    fillDropDown(ddlSizeType, str, "size_type", "", "");
        //}
    }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {

    }
}

