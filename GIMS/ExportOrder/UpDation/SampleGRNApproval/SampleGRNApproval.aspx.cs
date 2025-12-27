using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Microsoft.ApplicationBlocks.Data;

public partial class ExportOrder_Entry_Approval_SampleGRNApproval_SampleGRNApproval : System.Web.UI.Page
{
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {           
                BindGrid();
           
        }
      
    }
    #endregion
    #region BindGrid
    public void BindGrid()
    {
        DataTable dt = new DataTable();
        SqlParameter[] Param = new SqlParameter[2];

        Param[0] = new SqlParameter("@USerID", SqlDbType.VarChar);
        Param[0].Value = Session["UID"].ToString();

        Param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
        Param[1].Value = "";   

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_OLSampleGRnApproval", Param).Tables[0];
        GVSampleGRNApproval.DataSource = dt;
        ViewState["OldData"] = dt;
        GVSampleGRNApproval.DataBind();

        if (dt.Rows.Count == 0)
            return;
    }
    #endregion
    #region Approve button
    protected void BtnApprove_Click(object sender, EventArgs e)
    {
        string StrCheck = string.Empty;
        int res = 0;
        for (int i = 0; i < GVSampleGRNApproval.Rows.Count; i++)
        {
            Label LblGRN_No = (Label)GVSampleGRNApproval.Rows[i].FindControl("LblGRN_No");
            HiddenField HGRNID = (HiddenField)GVSampleGRNApproval.Rows[i].FindControl("HGRNID");
            Label LblValue = (Label)GVSampleGRNApproval.Rows[i].FindControl("LblValue");
            Label LblRecvd_qty = (Label)GVSampleGRNApproval.Rows[i].FindControl("LblRecvd_qty");
            HiddenField HMatType = (HiddenField)GVSampleGRNApproval.Rows[i].FindControl("HMatType");
            //string Str = "Update Grn_Fab Set Merchant_Approve = 'Y',Merchant_Approve_DTTM = GetDate() where ID = " + HGRNID.Value + " ";
            // res += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str);
            CheckBox ChkSelect = (CheckBox)GVSampleGRNApproval.Rows[i].FindControl("ChkSelect");
            if (ChkSelect.Checked)
            {

                SqlParameter[] paramsToStore = new SqlParameter[8];
                paramsToStore[0] = new SqlParameter("@Id", SqlDbType.Int);
                paramsToStore[0].Value = HGRNID.Value;

                paramsToStore[1] = new SqlParameter("@GRNNo", SqlDbType.NVarChar);
                paramsToStore[1].Value = LblGRN_No.Text;

                paramsToStore[2] = new SqlParameter("@RecQty", SqlDbType.Float);
                paramsToStore[2].Value = (LblRecvd_qty.Text == "" ? "0" : LblRecvd_qty.Text);

                paramsToStore[3] = new SqlParameter("@Amount", SqlDbType.Float);
                paramsToStore[3].Value = (LblValue.Text == "" ? "0" : LblValue.Text);

                paramsToStore[4] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                paramsToStore[4].Value = Session["LoginName"].ToString();

                paramsToStore[5] = new SqlParameter("@IPAddress", SqlDbType.NVarChar);
                paramsToStore[5].Value = Request.UserHostAddress;

                paramsToStore[6] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                paramsToStore[6].Value = Session["CookieConnection"].ToString();

                paramsToStore[7] = new SqlParameter("@MatType", SqlDbType.NVarChar);
                paramsToStore[7].Value = HMatType.Value;

                res += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_SampleGRNApproval", paramsToStore);
            }

        }
        if (res != 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Save Successfully');", true);
            BindGrid();
            return;
        }
        else
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some error occur please try later !');", true);
    }
    #endregion
    #region PageIndexchange
    protected void GVSampleGRNApproval_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GVSampleGRNApproval.PageIndex = e.NewPageIndex;
        GVSampleGRNApproval.DataSource = ViewState["OldData"];
        GVSampleGRNApproval.DataBind();
    }
    #endregion
}