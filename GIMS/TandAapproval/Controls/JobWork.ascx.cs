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

public partial class TandAapproval_Controls_JobWork : System.Web.UI.UserControl
{
    string Key_Number = string.Empty;
    decimal Gtotal = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        Key_Number = Request.QueryString["Key_Number"];
        //  BindGrid("14-3035");
        if (!IsPostBack)
            BindGrid(Key_Number);
    }

    public void BindGrid(string Key_Number)
    {
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[3];

            paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
            paramsToStore[0].Value = Key_Number;
            paramsToStore[1] = new SqlParameter("@JOBGroup", SqlDbType.NVarChar);
            paramsToStore[1].Value = Request.QueryString["Department"];
            paramsToStore[2] = new SqlParameter("@Type", SqlDbType.Char);
            paramsToStore[2].Value = "B";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_JoBWORK", paramsToStore).Tables[0];
            if (dt.Rows.Count > 0)
            {
                GV_JobWork.DataSource = dt;
                GV_JobWork.DataBind();
            }

            SqlParameter[] paramsToStore2 = new SqlParameter[3];
            paramsToStore2[0] = new SqlParameter("@Key_Number", SqlDbType.NVarChar);
            paramsToStore2[0].Value = Key_Number;
            paramsToStore2[1] = new SqlParameter("@JOBGroup", SqlDbType.NVarChar);
            paramsToStore2[1].Value = Request.QueryString["Department"];
            paramsToStore2[2] = new SqlParameter("@Type", SqlDbType.Char);
            paramsToStore2[2].Value = "N";
            DataTable dt2 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_JoBWORK", paramsToStore2).Tables[0];
            if (dt2.Rows.Count > 0)
            {
                GV_JobWORKNONBilled.DataSource = dt2;
                GV_JobWORKNONBilled.DataBind();
            }
        }
        catch { }

    }
    decimal SumBillAmt = 0;
    protected void GV_JobWork_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {

        if (e.Item is GridCommandItem)
        {
            ((Button)e.Item.FindControl("AddNewRecordButton")).Visible = false;// remove the image button 
            ((LinkButton)e.Item.FindControl("InitInsertButton")).Visible = false;//remove the link button  
            ((Button)e.Item.FindControl("RefreshButton")).Visible = false;
        }


        if (e.Item.ItemType == GridItemType.Item || e.Item.ItemType == GridItemType.AlternatingItem)
        {

            Label LblInv_Amt = (Label)e.Item.FindControl("LblInv_Amt");
            if (LblInv_Amt.Text!="")
            SumBillAmt += Convert.ToDecimal(LblInv_Amt.Text);

        }
        if (e.Item.ItemType == GridItemType.Footer)
        {
            Label LblTotalBilled = (Label)e.Item.FindControl("LblTotalBilled");
            LblTotalBilled.Text = (Math.Round(SumBillAmt, 2)).ToString();
            Gtotal += SumBillAmt;
            SumBillAmt = 0;
        }

    }
    decimal SumNBillAmt = 0;

    protected void GV_JobWORKNONBilled_ItemDataBound1(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridCommandItem)
        {
            ((Button)e.Item.FindControl("AddNewRecordButton")).Visible = false;// remove the image button 
            ((LinkButton)e.Item.FindControl("InitInsertButton")).Visible = false;//remove the link button  
            ((Button)e.Item.FindControl("RefreshButton")).Visible = false;
        }


        if (e.Item.ItemType == GridItemType.Item || e.Item.ItemType == GridItemType.AlternatingItem)
        {

            Label LblAmount = (Label)e.Item.FindControl("LblAmount");
            if (LblAmount.Text != "")
                SumNBillAmt += Convert.ToDecimal(LblAmount.Text);

        }
        if (e.Item.ItemType == GridItemType.Footer)
        {
            Label LblTotalNonBilled = (Label)e.Item.FindControl("LblTotalNonBilled");
            LblTotalNonBilled.Text = (Math.Round(SumNBillAmt, 2)).ToString();
            Gtotal += SumNBillAmt;
            LblGrandTot.Text = Math.Round(Gtotal, 2).ToString();
            SumNBillAmt = 0;
            // Gtotal = 0;


        }
    }
}