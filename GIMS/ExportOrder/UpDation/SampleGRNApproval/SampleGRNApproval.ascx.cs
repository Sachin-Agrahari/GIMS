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

public partial class ExportOrder_UpDation_SampleGRNApproval_SampleGRNApproval : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindGrid();
        }
    }

    public int  BindGrid()
    {
        DataTable dt = new DataTable();
        SqlParameter[] Param = new SqlParameter[2];

        Param[0] = new SqlParameter("@USerID", SqlDbType.VarChar);
        Param[0].Value = Session["UID"].ToString();

        Param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
        Param[1].Value = "";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_OLSampleGRnApproval", Param).Tables[0];

        if (dt.Rows.Count > 0)
        {
            GVSampleGRNApproval.DataSource = dt;
            GVSampleGRNApproval.DataBind();
            return 1;
        }
        else
            return 0;

    }

    protected void BtnApprove_Click(object sender, EventArgs e)
    {
        string StrCheck = string.Empty;
        int res = 0;
        for (int i = 0; i < GVSampleGRNApproval.Rows.Count; i++)
        {
            HiddenField HGRNID = (HiddenField)GVSampleGRNApproval.Rows[i].FindControl("HGRNID");
            string Str = "Update Grn_Fab Set Merchant_Approve = 'Y',Merchant_Approve_DTTM = GetDate() where ID = " + HGRNID.Value + " ";
            res += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Str);
        }
        if (res != 0)
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Save Successfully');", true);
    }
}