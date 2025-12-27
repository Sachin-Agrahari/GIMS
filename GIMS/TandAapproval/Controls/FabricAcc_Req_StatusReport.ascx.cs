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

public partial class TandAapproval_Controls_FabricAcc_Req_StatusReport : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void BindGrid(string Key_Number, string MaterialType, string MaterialID, string Type, string Size, string Colour
        , string Print, string Quality, string Process, string Import, string Style_Fab_ID, string StyleID)
    {
        try
        {

            string ReqCompcode = "";

            if (Request.QueryString["ReqCompcode"] != null)
            {
                ReqCompcode = Request.QueryString["ReqCompcode"].ToString();
            }

            SqlParameter[] paramsToStore = new SqlParameter[13];

            paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
            paramsToStore[0].Size = 50;
            paramsToStore[0].Value = Key_Number;
            paramsToStore[1] = new SqlParameter("@MaterialType", SqlDbType.NVarChar);
            paramsToStore[1].Size = 50;
            paramsToStore[1].Value = MaterialType;
            paramsToStore[2] = new SqlParameter("@MaterialID", SqlDbType.NVarChar);
            paramsToStore[2].Size = 50;
            paramsToStore[2].Value = MaterialID;

            paramsToStore[3] = new SqlParameter("@Type", SqlDbType.NVarChar);
            paramsToStore[3].Size = 50;
            paramsToStore[3].Value = Type;

            paramsToStore[4] = new SqlParameter("@Size", SqlDbType.NVarChar);
            paramsToStore[4].Size = 50;
            paramsToStore[4].Value = Size;

            paramsToStore[5] = new SqlParameter("@Colour", SqlDbType.NVarChar);
            paramsToStore[5].Size = 50;
            paramsToStore[5].Value = Colour;

            paramsToStore[6] = new SqlParameter("@Print", SqlDbType.NVarChar);
            paramsToStore[6].Size = 50;
            paramsToStore[6].Value = Print;

            paramsToStore[7] = new SqlParameter("@Quality", SqlDbType.NVarChar);
            paramsToStore[7].Size = 50;
            paramsToStore[7].Value = Quality;

            paramsToStore[8] = new SqlParameter("@Process", SqlDbType.NVarChar);
            paramsToStore[8].Size = 50;
            paramsToStore[8].Value = Process;

            paramsToStore[9] = new SqlParameter("@Import", SqlDbType.NVarChar);
            paramsToStore[9].Size = 50;
            paramsToStore[9].Value = Import;

            paramsToStore[10] = new SqlParameter("@ReqCompcode", SqlDbType.NVarChar);
            paramsToStore[10].Value = ReqCompcode;

            paramsToStore[11] = new SqlParameter("@Style_Fab_id", SqlDbType.NVarChar);
            paramsToStore[11].Value = Style_Fab_ID;

            paramsToStore[12] = new SqlParameter("@StyleID", SqlDbType.NVarChar);
            paramsToStore[12].Value = StyleID;

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectFab_Acc_Requisition", paramsToStore).Tables[0];

            if (dt.Rows.Count > 0)
            {
                DataView dv = dt.DefaultView;
                if (Request.QueryString["Reorder"] != null)
                {
                    if (Request.QueryString["Reorder"] == "1")
                        dv.RowFilter = " Status = 'Reorder' ";
                    else
                        dv.RowFilter = " Status <> 'Reorder' ";
                }

                gv_FabricAcc_Req_StatusReport.DataSource = dv.ToTable();
                gv_FabricAcc_Req_StatusReport.DataBind();
                //
                LblStyle.Text = dt.Rows[0]["Style"].ToString(); ;
                LblKey.Text = Key_Number;
            }
        }
        catch
        {

        }

    }

    protected void gv_FabricAcc_Req_StatusReport_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        //if (e.Item is GridDataItem)
        //{
        //    HiddenField hdSize = (HiddenField)e.Item.FindControl("hdSize");
        //    string u = ((Label)gv_FabricAcc_Req_StatusReport.MasterTableView.Items[e.Item.RowIndex - 1].FindControl("Lbl_Req_No")).Text;
        //}
    }

    protected void gv_FabricAcc_Req_StatusReport_ItemCommand(object source, GridCommandEventArgs e)
    {
        if (e.CommandName == "LblReq_No")
        {
            LinkButton Lbl_Req_No = (LinkButton)e.Item.FindControl("Lbl_Req_No");
            HiddenField hd_Compcode = (HiddenField)e.Item.FindControl("hd_Compcode");
            HiddenField hd_MatType = (HiddenField)e.Item.FindControl("hd_MatType");
            string url = "/Reports/PrintReport.aspx?ChallanNo=" + Lbl_Req_No.Text + "&MatType=" + hd_MatType.Value + "&Compcode=" + hd_Compcode.Value + "&ReportName=ReqFab&Option=0&RepType=0";
            if (hd_MatType.Value == "F")
                url = "/Reports/PrintReport.aspx?ChallanNo=" + Lbl_Req_No.Text + "&MatType=" + hd_MatType.Value + "&Compcode=" + hd_Compcode.Value + "&ReportName=ReqFab&Option=0&RepType=6";
            else
                url = "/Reports/PrintReport.aspx?ChallanNo=" + Lbl_Req_No.Text + "&MatType=" + hd_MatType.Value + "&Compcode=" + hd_Compcode.Value + "&ReportName=ReqAcc&Option=0&RepType=6";
            string s = "window.open('" + url + "', 'IssuePOpupreprocess', 'width=1200,height=750,left=100,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1,fullscreen=yes');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }
    }

}