using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class ExportOrder_Entry_Budgeting_ConsolidateBudgeting : System.Web.UI.UserControl
{    
    
    

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            HKey_Number.Value = Request.QueryString["Key_Number"].ToString();
            GetKeyNoDetail();
            // HKey_Number.Value = "14-3287";
            HCompcode.Value = Session["CookieConnection"].ToString();
            HLoginUserName.Value = Session["LoginName"].ToString();
            HCompName.Value = Session["CookieConnection"].ToString() + "-" + Session["CurrentIP"].ToString();
            BindGrid_Prod();
            BindGrid_Other();
            BindAccGroupedBudgeting();
            BindFabGroupedBudgeting();
        }
    }
    #region Grid Methods: Production & Other Details
    public void BindGrid_Other()
    {
        DataTable dt = new DataTable();
        try
        {
            string str = "select ID,Accessory,0 Rate from accessory where BudGroup_Prod='O' and id not in(Select accessory from  Export_Bom_Accessory where Key_Number='" + HKey_Number.Value + "')";
            str += " Union";
            str += " select A.ID,A.Accessory,EBA.Rate from accessory A ";
            str += " Left join Export_Bom_Accessory EBA on A.ID=EBA.Accessory where Key_Number='" + HKey_Number.Value + "' and BudGroup_Prod='O' order by ACCESSORY";
            // "select ID,Accessory from accessory where BudGroup_Prod='O'"
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                gv_OtherCost.DataSource = dt;
                gv_OtherCost.DataBind();
            }
        }
        catch
        {
        }

    }
    public void BindGrid_Prod()
    {
        DataTable dt = new DataTable();
        try
        {
            string str = "select ID,Accessory,0 Rate from accessory where BudGroup_Prod='P' and id not in(Select accessory from  Export_Bom_Accessory where Key_Number='" + HKey_Number.Value + "')";
            str += " Union";
            str += " select A.ID,A.Accessory,EBA.Rate from accessory A ";
            str += " Left join Export_Bom_Accessory EBA on A.ID=EBA.Accessory where Key_Number='" + HKey_Number.Value + "' and BudGroup_Prod='P' order by ACCESSORY";
            //"select ID,Accessory from accessory where BudGroup_Prod='P'"
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                gv_ProdCost.DataSource = dt;
                gv_ProdCost.DataBind();
            }
        }
        catch
        {
        }

    }
    #endregion
    protected void BtnSave_Click(object sender, EventArgs e)
    {
        SaveRecord(HKey_Number.Value);
        BindGrid_Prod();
        BindGrid_Other();
        BindAccGroupedBudgeting();
        BindFabGroupedBudgeting();

        BtnSave.Enabled = false;
    }
    public void SaveRecord(string Key)
    {
        HKey_Number.Value = Key;
        HCompcode.Value = Session["CookieConnection"].ToString();
        HLoginUserName.Value = Session["LoginName"].ToString();
        HCompName.Value = Session["CookieConnection"].ToString() + "-" + Session["CurrentIP"].ToString();

        int ret = 0;
        SqlParameter[] param = new SqlParameter[6];

        param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
        param[0].Value = HKey_Number.Value;

        param[1] = new SqlParameter("@FabricCost", SqlDbType.NVarChar);
        param[1].Value = txt_Fabric.Text;

        param[2] = new SqlParameter("@AccCost", SqlDbType.VarChar);
        param[2].Value = txt_Accessory.Text;

        param[3] = new SqlParameter("@OtherCost", SqlDbType.VarChar);
        param[3].Value = txt_Others.Text;

        param[4] = new SqlParameter("@ProdCost", SqlDbType.NVarChar);
        param[4].Value = txt_Production.Text;

        param[5] = new SqlParameter("@Approx", SqlDbType.Int);
        param[5].Value = BudgtingType.SelectedValue;

        ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLUpdateBudgetingConsolidate", param).ToString());

        if (ret > 0)
        {
            SaveFabAccCostGridData(gv_GropFabBudgeting, "F");
            SaveFabAccCostGridData(gv_GropAccBudgeting, "A");

            SaveProdCostGridData();
            SaveOtherCostGridData();

            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Record Successfully Saved');", true);
            return;
        }
    }
    public void SaveProdCostGridData()
    {
        try
        {
            int ret = 0;

            for (int i = 0; i < gv_ProdCost.Items.Count; i++)
            {
                Label lbl_ID = (Label)gv_ProdCost.Items[i].FindControl("lbl_ID");
                Label lbl_Type = (Label)gv_ProdCost.Items[i].FindControl("lbl_Type");
                TextBox txt_Cost = (TextBox)gv_ProdCost.Items[i].FindControl("txt_Cost");

                if (txt_Cost.Text != "" && txt_Cost.Text != "0")
                {
                    SqlParameter[] param = new SqlParameter[7];

                    param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                    param[0].Value = HKey_Number.Value;

                    param[1] = new SqlParameter("@Prod_IDs", SqlDbType.NVarChar);
                    param[1].Value = lbl_ID.Text;


                    param[2] = new SqlParameter("@Prod_Types", SqlDbType.NVarChar);
                    param[2].Value = lbl_Type.Text;

                    param[3] = new SqlParameter("@Prod_Costs", SqlDbType.NVarChar);
                    param[3].Value = txt_Cost.Text;

                    param[4] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                    param[4].Value = HCompcode.Value;

                    param[5] = new SqlParameter("@LoginUserName", SqlDbType.NVarChar);
                    param[5].Value = HLoginUserName.Value;

                    param[6] = new SqlParameter("@CompName", SqlDbType.NVarChar);
                    param[6].Value = HCompName.Value;

                    ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLInsertProDuctionCost", param).ToString());
                }


            }

        }
        catch
        {
        }
    }
    public void SaveOtherCostGridData()
    {
        try
        {
            int ret = 0;
            for (int i = 0; i < gv_OtherCost.Items.Count; i++)
            {
                Label lbl_ID = (Label)gv_OtherCost.Items[i].FindControl("lbl_ID");
                Label lbl_Type = (Label)gv_OtherCost.Items[i].FindControl("lbl_Type");
                TextBox txt_Cost = (TextBox)gv_OtherCost.Items[i].FindControl("txt_Cost");

                if (txt_Cost.Text != "" && txt_Cost.Text != "0")
                {
                    SqlParameter[] param = new SqlParameter[7];

                    param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                    param[0].Value = HKey_Number.Value;

                    param[1] = new SqlParameter("@Other_IDs", SqlDbType.NVarChar);
                    param[1].Value = lbl_ID.Text;

                    param[2] = new SqlParameter("@Other_Types", SqlDbType.NVarChar);
                    param[2].Value = lbl_Type.Text;

                    param[3] = new SqlParameter("@Other_Costs", SqlDbType.NVarChar);
                    param[3].Value = txt_Cost.Text;

                    param[4] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                    param[4].Value = HCompcode.Value;

                    param[5] = new SqlParameter("@LoginUserName", SqlDbType.NVarChar);
                    param[5].Value = HLoginUserName.Value;

                    param[6] = new SqlParameter("@CompName", SqlDbType.NVarChar);
                    param[6].Value = HCompName.Value;

                    ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLInsertOtherCost", param).ToString());
                }

            }

        }
        catch
        {
        }
    }
    public void SaveFabAccCostGridData(RadGrid GvFabAcc, string Mattype)
    {
        try
        {
            int ret = 0;
            for (int i = 0; i < GvFabAcc.Items.Count; i++)
            {
                Label lbl_ID = (Label)GvFabAcc.Items[i].FindControl("lbl_ID");
                LinkButton lbl_Type = (LinkButton)GvFabAcc.Items[i].FindControl("lbl_Type");
                TextBox txt_Cost = (TextBox)GvFabAcc.Items[i].FindControl("txt_Cost");

                if (txt_Cost.Text != "" && txt_Cost.Text != "0")
                {
                    SqlParameter[] param = new SqlParameter[8];

                    param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                    param[0].Value = HKey_Number.Value;

                    param[1] = new SqlParameter("@Mat_ID", SqlDbType.NVarChar);
                    param[1].Value = lbl_ID.Text;

                    param[2] = new SqlParameter("@Mat_Type", SqlDbType.NVarChar);
                    param[2].Value = Mattype;

                    param[3] = new SqlParameter("@Types", SqlDbType.NVarChar);
                    param[3].Value = lbl_Type.Text;

                    param[4] = new SqlParameter("@Costs", SqlDbType.NVarChar);
                    param[4].Value = txt_Cost.Text;

                    param[5] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                    param[5].Value = HCompcode.Value;

                    param[6] = new SqlParameter("@LoginUserName", SqlDbType.NVarChar);
                    param[6].Value = HLoginUserName.Value;

                    param[7] = new SqlParameter("@CompName", SqlDbType.NVarChar);
                    param[7].Value = HCompName.Value;

                    ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLInsertFabAccCost", param).ToString());
                }

            }

        }
        catch
        {
        }
    }
    public void GetKeyNoDetail()
    {
        DataTable dt = new DataTable();
        string str = "Select * from export_Order where Key_Number='" + HKey_Number.Value + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            txt_Fabric.Text = dt.Rows[0]["Fabric_Cost"].ToString();
            txt_Accessory.Text = dt.Rows[0]["Accessory_Cost"].ToString();
            txt_Others.Text = dt.Rows[0]["Other_Cost"].ToString();
            txt_Production.Text = dt.Rows[0]["Production_Cost"].ToString();
            BudgtingType.SelectedValue = dt.Rows[0]["Approx"].ToString();
            txt_Total.Text = (float.Parse(txt_Fabric.Text == "" ? "0" : txt_Fabric.Text)
                + float.Parse(txt_Accessory.Text == "" ? "0" : txt_Accessory.Text)
                + float.Parse(txt_Production.Text == "" ? "0" : txt_Production.Text)
                + float.Parse(txt_Others.Text == "" ? "0" : txt_Others.Text)).ToString();

            if (dt.Rows[0]["Approx"].ToString() == "1")
            {
                //txt_Fabric.Enabled = false;
                //txt_Accessory.Enabled = false;
                //txt_Others.Enabled = false;
                //txt_Production.Enabled = false;
                //gv_ProdCost.Enabled = false;
                //gv_OtherCost.Enabled = false;
            }
        }
    }
    public void BindFabGroupedBudgeting()
    {
        DataTable dt = new DataTable();
        try
        {
            string str = "Select  A.ID, Accessory,OBG.Cost Rate from Accessory A Left  Join  OL_BudgetingGroup OBG on OBG.MaterialId=A.ID where BudGroup = 'G' And BudGroup_prod = 'A' and OBG.MatType='F' and Key_Number='" + HKey_Number.Value + "' order by ACCESSORY";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                gv_GropFabBudgeting.DataSource = dt;
                gv_GropFabBudgeting.DataBind();
            }
        }
        catch
        {
        }
    }
    public void BindAccGroupedBudgeting()
    {
        DataTable dt = new DataTable();
        try
        {
            string str = "Select  A.ID, Accessory,OBG.Cost Rate from Accessory A Left  Join  OL_BudgetingGroup OBG on OBG.MaterialId=A.ID where BudGroup = 'G' And BudGroup_prod = 'A' and OBG.MatType='A' and Key_Number='" + HKey_Number.Value + "' order by ACCESSORY";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                gv_GropAccBudgeting.DataSource = dt;
                gv_GropAccBudgeting.DataBind();
            }
        }
        catch
        {
        }
    }

    protected void gv_ProdCost_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem itemS = (GridDataItem)e.Item;

            TextBox txt_Cost = (TextBox)itemS.FindControl("txt_Cost");
            txt_Cost.Attributes.Add("onchange", "RadProdSum('" + itemS.ItemIndex + "')");
        }
    }
    protected void gv_OtherCost_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem itemS = (GridDataItem)e.Item;

            TextBox txt_Cost = (TextBox)itemS.FindControl("txt_Cost");
            txt_Cost.Attributes.Add("onchange", "RadOtherSum('" + itemS.ItemIndex + "')");
        }
    }
    protected void gv_GropFabBudgeting_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem itemS = (GridDataItem)e.Item;
            LinkButton lbl_Type = (LinkButton)itemS.FindControl("lbl_Type");
            TextBox txt_Cost = (TextBox)itemS.FindControl("txt_Cost");
            txt_Cost.Attributes.Add("onchange", "RadFabSum('" + itemS.ItemIndex + "')");
            lbl_Type.Attributes.Add("onclick", "OpenBudgetingAccessory('" + itemS.ItemIndex + "')");
        }
    }
    protected void gv_GropAccBudgeting_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem itemS = (GridDataItem)e.Item;
            LinkButton lbl_Type = (LinkButton)itemS.FindControl("lbl_Type");
            TextBox txt_Cost = (TextBox)itemS.FindControl("txt_Cost");
            txt_Cost.Attributes.Add("onchange", "RadAccSum('" + itemS.ItemIndex + "')");
            lbl_Type.Attributes.Add("onclick", "OpenBudgetingAccessory('" + itemS.ItemIndex + "')");
        }
    }
}