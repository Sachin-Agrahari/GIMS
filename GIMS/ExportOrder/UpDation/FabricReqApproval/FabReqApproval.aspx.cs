using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_UpDation_FabricReqApproval_FabReqApproval : System.Web.UI.Page
{
    #region Declare Global Variable
    public Globle GBL = new Globle();
    #endregion
    #region Load Event
    protected void Page_Load(object sender, EventArgs e)
    {

        //   DropDownList DDL_Premisis = Master.FindControl("DDL_Premisis") as DropDownList;

        if (Session["CookieConnection"] != null)
        {
            HCompcode.Value = Session["CookieConnection"].ToString();
        }





        //if (DDL_Premisis.SelectedValue == "")
        //{
        //    HCompcode.Value = Session["CookieConnection"].ToString();
        //}
        //else
        //{
        //    HCompcode.Value = Session["CookieConnection"].ToString();
        //    HCompcode.Value = GetCompCode_PremisesID(DDL_Premisis.SelectedValue.ToString().Trim()).Trim();

        //    // BindGrid(HCompcode.Value, HUserId.Value);
        //}

        HUserId.Value = Session["UID"].ToString();
        if (Session["UID"] == null)
        {
            string script = String.Format("alert('{0}');", "Session Expired !");
            this.Page.ClientScript.RegisterStartupScript(this.GetType(), "PageAlertMessage", script, true);
            return;
        }

        if (!IsPostBack)
        {
            BindGrid(HCompcode.Value, HUserId.Value);
        }
    }
    #endregion

    #region BindGrid Method
    public void BindGrid(string Compcode, string User_Id)
    {
        var KeyNo = "";
        if (Request.QueryString["KeyNo"] != null)
        {
            KeyNo = Request.QueryString["KeyNo"].ToString();
        }

        SqlParameter[] param = new SqlParameter[4];
        param[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
        param[0].Size = 50;
        param[0].Value = Compcode;
        param[1] = new SqlParameter("@UID", SqlDbType.NVarChar);
        param[1].Size = 50;
        param[1].Value = User_Id;
        param[2] = new SqlParameter("@Req_No", SqlDbType.NVarChar);
        param[2].Size = 50;
        param[2].Value = "";
        param[3] = new SqlParameter("@KeyNo", SqlDbType.NVarChar);
        param[3].Size = 50;
        param[3].Value = KeyNo;

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "Sp_FabrequisionApproval", param).Tables[0];
        //  if (dt.Rows.Count > 0)
        // {
        GrdFabRequision.DataSource = dt;
        ViewState["Fabreq"] = dt;
        GrdFabRequision.DataBind();
        // }


    }
    #endregion
    #region PageIndexOf Grid
    protected void GrdFabRequision_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            GrdFabRequision.PageIndex = e.NewPageIndex;
            DataTable dt = (DataTable)ViewState["Fabreq"];
            GrdFabRequision.DataSource = dt;
            GrdFabRequision.DataBind();
        }
        catch { }
    }
    #endregion
    #region UpdateButtonClick
    protected void BtnApproveFabReq_Click(object sender, EventArgs e)
    {
        int ret = 0;
        //try
        //{
        string str;
        foreach (GridViewRow row in GrdFabRequision.Rows)
        {
            Label LblReq_No = (Label)row.FindControl("LblReq_No");
            CheckBox chk_Row = (CheckBox)row.FindControl("chk_Row");
            // Label LblAproxRate = (Label)row.FindControl("LblAproxRate");


            TextBox LblAproxRate = (TextBox)row.FindControl("LblAproxRate");
            TextBox txtRemarks = (TextBox)row.FindControl("txtRemarks");
            HiddenField HFabID = (HiddenField)row.FindControl("HFabID");
            HiddenField HPrint = (HiddenField)row.FindControl("HPrint");
            HiddenField HColour = (HiddenField)row.FindControl("HColour");
            HiddenField HQuality = (HiddenField)row.FindControl("HQuality");
            HiddenField HAllowedPer = (HiddenField)row.FindControl("HAllowedPer");
            HiddenField HApproxRate = (HiddenField)row.FindControl("HApproxRate");
            HiddenField HId = (HiddenField)row.FindControl("HId");
            HiddenField HUOM_id = (HiddenField)row.FindControl("HUOM_id");

            TextBox LblCurrent = (TextBox)row.FindControl("LblCurrent");

            Label LblAllowedPer = (Label)row.FindControl("LblAllowedPer");
            Label LblExtraAllowedQty = (Label)row.FindControl("LblExtraAllowedQty");
            Label LblLYR_Per = (Label)row.FindControl("Label3");
            TextBox LblExtraPreLimitQty = (TextBox)row.FindControl("LblExtraPreLimitQty");
            TextBox LblExtraPreLimitPer = (TextBox)row.FindControl("LblExtraPreLimitPer");


            Label LblExtraAlloweQtyCut = (Label)row.FindControl("Label4");
            Label LblExtraAlloweQtyCPLPer = (Label)row.FindControl("Label7");
            Label LblExtraAlloweQtyLayer = (Label)row.FindControl("Label9");
            Label lblPresLimitQty = (Label)row.FindControl("Label5");
            Label LblExtraQtyAbvAllowCPLPer = (Label)row.FindControl("Label10");
            Label LblReq_Qty = (Label)row.FindControl("LblReq_Qty");
            Label LblSampQty = (Label)row.FindControl("LblSampQty");

            FileUpload FileUpload1 = (FileUpload)row.FindControl("FileUpload1");
            string NewFileName = string.Empty;
            //TextBox TextBox = (TextBox)row.FindControl("TextBox");  
            float Extraper = float.Parse(LblAllowedPer.Text == "" ? "0" : LblAllowedPer.Text)
                            + float.Parse(LblExtraAllowedQty.Text == "" ? "0" : LblExtraAllowedQty.Text)
                            + float.Parse(LblLYR_Per.Text == "" ? "0" : LblLYR_Per.Text)
                            + float.Parse(LblExtraPreLimitQty.Text == "" ? "0" : LblExtraPreLimitQty.Text)
                            + float.Parse(LblExtraPreLimitPer.Text == "" ? "0" : LblExtraPreLimitPer.Text);

            float Extra_per = float.Parse(LblAllowedPer.Text == "" ? "0" : LblAllowedPer.Text)
                            + float.Parse(LblExtraPreLimitPer.Text == "" ? "0" : LblExtraPreLimitPer.Text);

            float CPL_Per = float.Parse(LblExtraAllowedQty.Text == "" ? "0" : LblExtraAllowedQty.Text)
                            + float.Parse(LblExtraPreLimitQty.Text == "" ? "0" : LblExtraPreLimitQty.Text);

            float TotalOrderQty = float.Parse(LblExtraAlloweQtyCut.Text == "" ? "0" : LblExtraAlloweQtyCut.Text)
                                + float.Parse(LblExtraAlloweQtyCPLPer.Text == "" ? "0" : LblExtraAlloweQtyCPLPer.Text)
                                + float.Parse(LblExtraAlloweQtyLayer.Text == "" ? "0" : LblExtraAlloweQtyLayer.Text)
                                + float.Parse(lblPresLimitQty.Text == "" ? "0" : lblPresLimitQty.Text)
                                + float.Parse(LblReq_Qty.Text == "" ? "0" : LblReq_Qty.Text)
                                + float.Parse(LblSampQty.Text == "" ? "0" : LblSampQty.Text)
                                + float.Parse(LblExtraQtyAbvAllowCPLPer.Text == "" ? "0" : LblExtraQtyAbvAllowCPLPer.Text);

            if (chk_Row.Checked == true)
            {
                NewFileName = HId.Value;

                string virtualFolder = "~//Documents//";
                string physicalFolder = Path.Combine(HttpRuntime.AppDomainAppPath, virtualFolder);
                // string physicalFolder = Server.MapPath(virtualFolder);
                //    string physicalFolder = "\\\\192.168.41.4:82\\OnLinePDF\\";

                string extension = Path.GetExtension(FileUpload1.PostedFile.FileName);
                string Filestring = string.Empty;
                if (File.Exists(physicalFolder + NewFileName + extension))
                {
                    File.Delete(physicalFolder + NewFileName + extension);
                }
                if (extension != "")
                {
                    FileUpload1.SaveAs(physicalFolder + NewFileName + extension);
                    Filestring = string.Empty;
                    Filestring = NewFileName + extension;
                }
                else
                {
                    Filestring = "";
                }
                //str = " CPL_Per=" + CPL_Per + " ,Ordered_Qty='" + LblCurrent.Text + "' ,Total_Qty=" + TotalOrderQty + "  where Id=" + HId.Value  + "  and Req_No =  '" + LblReq_No.Text + "' AND CompCode='" + Session["CookieConnection"].ToString() + "' ";

                str = "ol_FabReq_Approval " + HId.Value + ",'" + Extraper + "','" + Extra_per + "','" + CPL_Per + "','" + LblCurrent.Text + "','" + TotalOrderQty + "','" + txtRemarks.Text + "'," + HUOM_id.Value + ",'" + Session["CookieConnection"].ToString() + "','" + LblAproxRate.Text + "','" + Session["LoginName"].ToString() + "' ,'" + Filestring + "' ";
                //  Select Ceiling(3633.500/5.000) * 5.000 - 3633.500 As Qty

                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                SqlParameter[] paramsToStore = new SqlParameter[16];

                paramsToStore[0] = new SqlParameter("@req_No", SqlDbType.VarChar);
                paramsToStore[0].Value = LblReq_No.Text;

                paramsToStore[1] = new SqlParameter("@MatID", SqlDbType.Int);
                paramsToStore[1].Size = 50;
                paramsToStore[1].Value = HFabID.Value;

                paramsToStore[2] = new SqlParameter("@print", SqlDbType.Int);
                paramsToStore[2].Size = 50;
                paramsToStore[2].Value = HPrint.Value;
                paramsToStore[3] = new SqlParameter("@color", SqlDbType.Int);
                paramsToStore[3].Size = 50;
                paramsToStore[3].Value = HColour.Value;
                paramsToStore[4] = new SqlParameter("@Quality", SqlDbType.Int);
                paramsToStore[4].Size = 50;
                paramsToStore[4].Value = HQuality.Value;

                paramsToStore[5] = new SqlParameter("@Type", SqlDbType.Int);
                paramsToStore[5].Size = 50;
                paramsToStore[5].Value = 0;

                paramsToStore[6] = new SqlParameter("@Size", SqlDbType.Int);
                paramsToStore[6].Size = 50;
                paramsToStore[6].Value = 0;

                paramsToStore[7] = new SqlParameter("@MatType", SqlDbType.NVarChar);
                paramsToStore[7].Size = 50;
                paramsToStore[7].Value = "F";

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

                paramsToStore[15] = new SqlParameter("@Attachment", SqlDbType.NVarChar);
                paramsToStore[15].Size = 50;
                paramsToStore[15].Value = Filestring;


                ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLReq_Approval_Insert_Log", paramsToStore);

            }
        }

        if (ret > 0)
        {
            BindGrid(HCompcode.Value, HUserId.Value);
            //---      ScriptManager.RegisterStartupScript(UpdtFabRequision, UpdtFabRequision.GetType(), "Alert", "alert('Record Approved successfully.');", true);
            return;

            //string script = String.Format("alert('{0}');", "Record Approved successfully");
            //this.Page.ClientScript.RegisterStartupScript(UpdtFabRequision.GetType(), "PageAlertMessage", script, true);
            //return;
        }
        else
        {
            //---      ScriptManager.RegisterStartupScript(UpdtFabRequision, UpdtFabRequision.GetType(), "Alert", "alert('Some error occur please try later.');", true);
            // string script = String.Format("alert('{0}');", "Some error occur please try later");
            //this.Page.ClientScript.RegisterStartupScript(UpdtFabRequision.GetType(), "PageAlertMessage", script, true);
        }

        //}
        //catch { }
    }
    #endregion
    #region Get PremisesId by Unit Name
    public static string GetCompCode_PremisesID(string premisesid)
    {

        string strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and id='" + premisesid + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt.Rows[0]["CompCode"].ToString();


    }
    #endregion
}