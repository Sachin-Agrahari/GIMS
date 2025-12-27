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

public partial class ExportOrder_UpDation_AccessoryRequisitionApproval_AccessoryRequisitionApproval : System.Web.UI.Page
{
    #region Declare Global Variable
    public Globle GBL = new Globle();
    CommanClass Cmn = new CommanClass();
    #endregion
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {
        DropDownList DDL_Premisis = Master.FindControl("DDL_Premisis") as DropDownList;

        if (Session["CookieConnection"] != null)
        {
            HCompcode.Value = Session["CookieConnection"].ToString();
        }
        else
        {

        }

        //if (DDL_Premisis.SelectedValue == "")
        //{
        //    HCompcode.Value = Session["CookieConnection"].ToString();
        //}
        //else
        //{
        //    HCompcode.Value = Session["CookieConnection"].ToString();
        //    HCompcode.Value = Cmn.GetCompCode_PremisesID(DDL_Premisis.SelectedValue.ToString().Trim()).Trim();
        

        //}
        if (!IsPostBack)
        {
            var KeyNo = "";
            HUserId.Value = Session["UID"].ToString();
            if(Request.QueryString["KeyNo"] != null){
                KeyNo = Request.QueryString["KeyNo"].ToString();
            }
            BindGrid(HCompcode.Value, HUserId.Value, KeyNo);
        }
    }

    #endregion
    #region Bind Grid
    public void BindGrid(string CompCode, string User_Id, string KeyNo)
    {
        SqlParameter[] param = new SqlParameter[4];
        param[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
        param[0].Value = Session["CookieConnection"].ToString();

        param[1] = new SqlParameter("@UID", SqlDbType.Int);
        param[1].Value = Session["UID"].ToString();

        param[2] = new SqlParameter("@Req_No", SqlDbType.VarChar);
        param[2].Value = "";

        param[3] = new SqlParameter("@KeyNo", SqlDbType.VarChar);
        param[3].Value = KeyNo;

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "Sp_AccrequisionApproval_New", param).Tables[0];
        //if (dt.Rows.Count > 0)
        //{

            GrdAccRequision.DataSource = dt;
            ViewState["Accreq"] = dt;
            GrdAccRequision.DataBind();
        //}
        //else
        //{
        //    dt.Rows.Add(dt.NewRow());
        //    GrdAccRequision.DataSource = dt;
        //    GrdAccRequision.DataBind();
        //    int totalcolums = GrdAccRequision.Rows[0].Cells.Count;
        //    GrdAccRequision.Rows[0].Cells.Clear();
        //    GrdAccRequision.Rows[0].Cells.Add(new TableCell());
        //    GrdAccRequision.Rows[0].Cells[0].ColumnSpan = totalcolums;
        //    GrdAccRequision.Rows[0].Cells[0].Text = "No Data Found";

        //}
    }
    #endregion
    #region Requisition Approval Button
    protected void BtnApproveAccReq_Click(object sender, EventArgs e)
    {
        int ret = 0;
        try
        {
            string str;
            foreach (GridViewRow row in GrdAccRequision.Rows)
            {
                Label LblReq_No = (Label)row.FindControl("LblReq_No");
                CheckBox chk_Row = (CheckBox)row.FindControl("chk_Row");
                Label LblAproxRate = (Label)row.FindControl("LblAproxRate");
                Label LblAllowedPer = (Label)row.FindControl("LblAllowedPer");
                TextBox txtRemarks = (TextBox)row.FindControl("txtRemarks");
                HiddenField HAccID = (HiddenField)row.FindControl("HAccID");
                HiddenField HType = (HiddenField)row.FindControl("HType");
                HiddenField HSize = (HiddenField)row.FindControl("HSize");
                HiddenField Hcolour = (HiddenField)row.FindControl("Hcolour");
                HiddenField HAllowedPer = (HiddenField)row.FindControl("HAllowedPer");
                HiddenField HApproxRate = (HiddenField)row.FindControl("HApproxRate");


                if (chk_Row.Checked == true)
                {
                    str = "Update req_Acc Set QtyApproval =8, Approval_Remark='" + txtRemarks.Text + "' where Req_No =  '" + LblReq_No.Text + "' and Accessory=" + HAccID.Value + " and Type=" + HType.Value + " and Size=" + HSize.Value + " and colour=" + Hcolour.Value + "";
                    ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                    SqlParameter[] paramsToStore = new SqlParameter[15];

                    paramsToStore[0] = new SqlParameter("@req_No", SqlDbType.VarChar);
                    paramsToStore[0].Value = LblReq_No.Text;

                    paramsToStore[1] = new SqlParameter("@MatID", SqlDbType.Int);
                    paramsToStore[1].Size = 50;
                    paramsToStore[1].Value = HAccID.Value;

                    paramsToStore[2] = new SqlParameter("@print", SqlDbType.Int);
                    paramsToStore[2].Size = 50;
                    paramsToStore[2].Value = 0;
                    paramsToStore[3] = new SqlParameter("@color", SqlDbType.Int);
                    paramsToStore[3].Size = 50;
                    paramsToStore[3].Value = Hcolour.Value;
                    paramsToStore[4] = new SqlParameter("@Quality", SqlDbType.Int);
                    paramsToStore[4].Size = 50;
                    paramsToStore[4].Value = 0;

                    paramsToStore[5] = new SqlParameter("@Type", SqlDbType.Int);
                    paramsToStore[5].Size = 50;
                    paramsToStore[5].Value = HType.Value;

                    paramsToStore[6] = new SqlParameter("@Size", SqlDbType.Int);
                    paramsToStore[6].Size = 50;
                    paramsToStore[6].Value = HSize.Value;

                    paramsToStore[7] = new SqlParameter("@MatType", SqlDbType.NVarChar);
                    paramsToStore[7].Size = 50;
                    paramsToStore[7].Value = "A";

                    paramsToStore[8] = new SqlParameter("@Old_ExtraPer", SqlDbType.Float);
                    paramsToStore[8].Size = 50;
                    paramsToStore[8].Value = HAllowedPer.Value;

                    paramsToStore[9] = new SqlParameter("@New_ExtraPer", SqlDbType.Float);
                    paramsToStore[9].Size = 50;
                    paramsToStore[9].Value = HAllowedPer.Value;

                    paramsToStore[10] = new SqlParameter("@Old_ApproxRate", SqlDbType.Float);
                    paramsToStore[10].Size = 50;
                    paramsToStore[10].Value = HApproxRate.Value;

                    paramsToStore[11] = new SqlParameter("@New_ApproxRate", SqlDbType.Float);
                    paramsToStore[11].Size = 50;
                    paramsToStore[11].Value = HApproxRate.Value;

                    paramsToStore[12] = new SqlParameter("@ApprovalRemarks", SqlDbType.NVarChar);
                    paramsToStore[12].Size = 50;
                    paramsToStore[12].Value = txtRemarks.Text;

                    paramsToStore[13] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                    paramsToStore[13].Size = 50;
                    paramsToStore[13].Value = Session["LoginName"].ToString();

                    paramsToStore[14] = new SqlParameter("@MachineIP", SqlDbType.NVarChar);
                    paramsToStore[14].Size = 50;
                    paramsToStore[14].Value = Session["CurrentIP"].ToString();

                    ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLReq_Approval_Insert_Log", paramsToStore);

                }
            }

            if (ret != 0)
            {
                var KeyNo = "";
                if (Request.QueryString["KeyNo"] != null)
                {
                    KeyNo = Request.QueryString["KeyNo"].ToString();
                }
                BindGrid(HCompcode.Value, HUserId.Value, KeyNo);
                ScriptManager.RegisterStartupScript(UpdtAccRequision, UpdtAccRequision.GetType(), "Alert", "alert('Record Approved successfully.');", true);
                return;
            }
            else
            {
                ScriptManager.RegisterStartupScript(UpdtAccRequision, UpdtAccRequision.GetType(), "Alert", "alert('Some error occur please try later.');", true);
                return;
            }

        }
        catch
        {
        }
    }
    #endregion
    #region PageIndexchange Event
    protected void GrdAccRequision_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GrdAccRequision.PageIndex = e.NewPageIndex;
        DataTable dt = (DataTable)ViewState["Accreq"];
        GrdAccRequision.DataSource = dt;
        GrdAccRequision.DataBind();
    }
    #endregion
}