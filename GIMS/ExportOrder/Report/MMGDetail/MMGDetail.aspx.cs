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


public partial class ExportOrder_Report_MMG_Detail_MMGDetail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string str = "Sp_SelectFabAccBillSummary '','" + Request.QueryString["TPNO"] + "'";
        DataTable Dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (Dt.Rows.Count > 0)
        {
            GrdMMG.DataSource = Dt;
            GrdMMG.DataBind();
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            string str = string.Empty;
            foreach (GridItem Grd in GrdMMG.Items)
            {
                str = " update s set ";
                str += " s.mmg_no = '" + ((TextBox)Grd.FindControl("txt_mmg_no")).Text + "', ";
                str += " S.mmg_dt =  '" + ((TextBox)Grd.FindControl("txt_mmg_dt")).Text + "' ";
                str += " From SHP_DETAIL                            S ";
                str += " Inner Join Production                     P             On S.Prod_ref_ID = P.ID ";
                str += " Left Join Export_order_Detail    Eod        On P.Edpno = Eod.Edp_number And P.keyno = Eod.Key_number ";
                str += " where s.invno = '" + ((Label)Grd.FindControl("txt_invno")).Text + "' ";
                str += " And P.poProcessType = 490 ";
                str += " and p.Ch_ord_no =  '" + ((Label)Grd.FindControl("txt_MerchNo")).Text + "' ";
                str += " And p.KeyNo = '" + ((Label)Grd.FindControl("txt_KeyNumber")).Text + "' ";
                str += " And eod.POnumber = '" + ((Label)Grd.FindControl("txt_ponumber")).Text + "' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Saved Successfully');", true);
        }
        catch
        {
        }
    }
}