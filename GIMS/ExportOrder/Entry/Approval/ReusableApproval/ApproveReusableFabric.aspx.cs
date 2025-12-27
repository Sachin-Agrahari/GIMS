using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class ExportOrder_Entry_Approval_ReusableApproval_ApproveReusableFabric : System.Web.UI.Page
{


    public static string Compcode = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Compcode = Session["CookieConnection"].ToString();


            RdGridApproveStatus.DataSource = BindGrid();
            RdGridApproveStatus.DataBind();
        }

    }

    public DataTable BindGrid()
    {
        DataTable dt = new DataTable();
        try
        {

            SqlParameter[] paramsToStore = new SqlParameter[2];
            paramsToStore[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
            paramsToStore[0].Value = Compcode;
            paramsToStore[1] = new SqlParameter("@MatType", SqlDbType.VarChar);
            paramsToStore[1].Value = "F";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "OL_SPApprove_Reusable", paramsToStore).Tables[0];

            return dt;
        }
        catch
        {
            return dt;
        }
    }
    protected void BtnSave_Click(object sender, EventArgs e)
    {
        int ret = 0;
        int check = 0;
        DataTable dt = new DataTable();
        for (int i = 0; i < RdGridApproveStatus.Items.Count; i++)
        {
            HiddenField Hid = (HiddenField)RdGridApproveStatus.Items[i].FindControl("Hid");
            HiddenField HStyleID = (HiddenField)RdGridApproveStatus.Items[i].FindControl("HStyleID");
            HiddenField HFabricID = (HiddenField)RdGridApproveStatus.Items[i].FindControl("HFabricID");
            HiddenField HPrintId = (HiddenField)RdGridApproveStatus.Items[i].FindControl("HPrintId");
            HiddenField HColourID = (HiddenField)RdGridApproveStatus.Items[i].FindControl("HColourID");
            HiddenField HQualityId = (HiddenField)RdGridApproveStatus.Items[i].FindControl("HQualityId");
            HiddenField HUOMId = (HiddenField)RdGridApproveStatus.Items[i].FindControl("HUOMId");
            Label LblKey_Number = (Label)RdGridApproveStatus.Items[i].FindControl("LblKey_Number");
            Label LblProcess = (Label)RdGridApproveStatus.Items[i].FindControl("LblProcess");
            Label LblQty = (Label)RdGridApproveStatus.Items[i].FindControl("LblQty");

            HiddenField HtransferStyleId = (HiddenField)RdGridApproveStatus.Items[i].FindControl("HtransferStyleId");
            HiddenField HtransferBuyerId = (HiddenField)RdGridApproveStatus.Items[i].FindControl("HtransferBuyerId");



            Label LblTargetBuyer = (Label)RdGridApproveStatus.Items[i].FindControl("LblTargetBuyer");
            Label LblTargetStyle = (Label)RdGridApproveStatus.Items[i].FindControl("LblTargetStyle");
            Label LblTargetKeyNumber = (Label)RdGridApproveStatus.Items[i].FindControl("LblTargetKeyNumber");

            DropDownList DDL_Status = (DropDownList)RdGridApproveStatus.Items[i].FindControl("DDL_Status");
            CheckBox ChkSelect = (CheckBox)RdGridApproveStatus.Items[i].FindControl("ChkSelect");
            if (ChkSelect.Checked == true)
            {
                SqlParameter[] paramsToStore = new SqlParameter[16];
                paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
                paramsToStore[0].Value = LblKey_Number.Text;

                paramsToStore[1] = new SqlParameter("@StyleNo", SqlDbType.Int);
                paramsToStore[1].Value = float.Parse(HStyleID.Value == "" ? "0" : HStyleID.Value);

                paramsToStore[2] = new SqlParameter("@MatId", SqlDbType.Int);
                paramsToStore[2].Value = float.Parse(HFabricID.Value == "" ? "0" : HFabricID.Value);

                paramsToStore[3] = new SqlParameter("@Print", SqlDbType.Int);
                paramsToStore[3].Value = float.Parse(HPrintId.Value == "" ? "0" : HPrintId.Value);

                paramsToStore[4] = new SqlParameter("@Colour", SqlDbType.Int);
                paramsToStore[4].Value = float.Parse(HColourID.Value == "" ? "0" : HColourID.Value);

                paramsToStore[5] = new SqlParameter("@Quality", SqlDbType.Int);
                paramsToStore[5].Value = float.Parse(HQualityId.Value == "" ? "0" : HQualityId.Value);

                paramsToStore[6] = new SqlParameter("@Type", SqlDbType.Int);
                paramsToStore[6].Value = 0;

                paramsToStore[7] = new SqlParameter("@Size", SqlDbType.Int);
                paramsToStore[7].Value = 0;

                paramsToStore[8] = new SqlParameter("@Process", SqlDbType.VarChar);
                paramsToStore[8].Value = LblProcess.Text;

                paramsToStore[9] = new SqlParameter("@UOM", SqlDbType.Int);
                paramsToStore[9].Value = float.Parse(HUOMId.Value == "" ? "0" : HUOMId.Value);

                paramsToStore[10] = new SqlParameter("@EnterdQty", SqlDbType.Float);
                paramsToStore[10].Value = float.Parse(LblQty.Text == "" ? "0" : LblQty.Text);

                paramsToStore[11] = new SqlParameter("@MatType", SqlDbType.VarChar);
                paramsToStore[11].Value = "F";

                paramsToStore[12] = new SqlParameter("@Status", SqlDbType.Int);
                paramsToStore[12].Value = DDL_Status.SelectedValue;

                paramsToStore[13] = new SqlParameter("@TargetKeyNumber", SqlDbType.VarChar);
                paramsToStore[13].Value = LblTargetKeyNumber.Text;

                paramsToStore[14] = new SqlParameter("@TargetStyle", SqlDbType.VarChar);
                paramsToStore[14].Value = (HtransferStyleId.Value == "" ? "0" : HtransferStyleId.Value);

                paramsToStore[15] = new SqlParameter("@TargetBuyer", SqlDbType.VarChar);
                paramsToStore[15].Value = (HtransferBuyerId.Value == "" ? "0" : HtransferBuyerId.Value);

                ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "SP_OLGRN_Breakup", paramsToStore).ToString());

            }

            if (ret > 0)
            {
                check = 1;
            }

        }

        if (check == 1)
        {
            ScriptManager.RegisterStartupScript(Update1, Update1.GetType(), "Alert", "alert('Record Saved Successfully');", true);
            RdGridApproveStatus.DataSource = BindGrid();
            RdGridApproveStatus.DataBind();
            return;
        }
        else
        {
            ScriptManager.RegisterStartupScript(Update1, Update1.GetType(), "Alert", "alert('Some error occur please try again');", true);
            return;
        }


    }
    protected void RdGridApproveStatus_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (Session.Count == 0)
        {
            ScriptManager.RegisterStartupScript(Page, GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
            return;
        }
        if (e.Item is GridDataItem)
        {
            GridDataItem itemS = (GridDataItem)e.Item;

            DropDownList DDL_Status = (DropDownList)itemS.FindControl("DDL_Status");
            DDL_Status.Attributes.Add("onchange", "Chk_Select('" + itemS.ItemIndex + "')");
        }
    }
    protected void RdGridApproveStatus_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {
        RdGridApproveStatus.DataSource = BindGrid();
    }
}