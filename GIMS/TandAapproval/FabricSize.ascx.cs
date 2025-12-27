using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Microsoft.ApplicationBlocks.Data;
using AjaxControlToolkit;

public partial class TandAapproval_FabricSize : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        FillSize();
    }

    protected override void OnPreRender(EventArgs e)
    {
        FillSize();
        base.OnPreRender(e);
    }


    void FillSize()
    {
        try
        {           
            DataTable dt = new DataTable();            
            //string strSelect = "Select Size_MA.*,STYLE_SIZE_DELIVERY.S1 avg1,STYLE_SIZE_DELIVERY.S2 avg2,STYLE_SIZE_DELIVERY.S3 avg3,STYLE_SIZE_DELIVERY.S4 avg4,STYLE_SIZE_DELIVERY.S5 avg5,STYLE_SIZE_DELIVERY.S6 avg6, ";
            //strSelect += " STYLE_SIZE_DELIVERY.S7 avg7,STYLE_SIZE_DELIVERY.S8 avg8 ,STYLE_SIZE_DELIVERY.S9 avg9,STYLE_SIZE_DELIVERY.S10 avg10,STYLE_SIZE_DELIVERY.S11 avg11,STYLE_SIZE_DELIVERY.S12 avg12,STYLE_SIZE_DELIVERY.S13 avg13,STYLE_SIZE_DELIVERY.S14 avg14, ";
            //strSelect += " STYLE_SIZE_DELIVERY.S15 avg15 from Size_MA inner join STYLE_SIZE_DELIVERY on STYLE_SIZE_DELIVERY.Size_type = Size_MA.ID where STYLE_SIZE_DELIVERY.EDP_NUMBER ='" + LblEDPNo.Text + "' ";


            //string strSelect = "Select Size_MA.*,Style_Acc_Fab_Size.S1 avg1,Style_Acc_Fab_Size.S2 avg2,Style_Acc_Fab_Size.S3 avg3,Style_Acc_Fab_Size.S4 avg4,Style_Acc_Fab_Size.S5 avg5,Style_Acc_Fab_Size.S6 avg6,Style_Acc_Fab_Size.S7 avg7,Style_Acc_Fab_Size.S8 avg8 ";
            //strSelect += " ,Style_Acc_Fab_Size.S9 avg9,Style_Acc_Fab_Size.S10 avg10,Style_Acc_Fab_Size.S11 avg11,Style_Acc_Fab_Size.S12 avg12,Style_Acc_Fab_Size.S13 avg13,Style_Acc_Fab_Size.S14 avg14,Style_Acc_Fab_Size.S15 avg15 from Size_MA inner join Style_Acc_Fab_Size on Style_Acc_Fab_Size.Size_type = Size_MA.ID where Style_Acc_Fab_Size.[Type] = 'F' and Style_Fab_Acc_ID =" + Session["Style_Fab_Acc_ID"].ToString() + "";

            string strSelect = " Select Size_MA.*,Style_Acc_Fab_Size.S1 avg1,Style_Acc_Fab_Size.S2 avg2,Style_Acc_Fab_Size.S3 avg3,Style_Acc_Fab_Size.S4 avg4, ";
            strSelect += " Style_Acc_Fab_Size.S5 avg5,Style_Acc_Fab_Size.S6 avg6,Style_Acc_Fab_Size.S7 avg7,Style_Acc_Fab_Size.S8 avg8  , ";
            strSelect += " Style_Acc_Fab_Size.S9 avg9,Style_Acc_Fab_Size.S10 avg10,Style_Acc_Fab_Size.S11 avg11,Style_Acc_Fab_Size.S12 avg12,Style_Acc_Fab_Size.S13 avg13, ";
            strSelect += " Style_Acc_Fab_Size.S14 avg14,Style_Acc_Fab_Size.S15 avg15 ";
            strSelect += " from Size_MA left join Style_Acc_Fab_Size on Style_Acc_Fab_Size.Size_type = Size_MA.ID ";
            strSelect += " and Style_Acc_Fab_Size.[Type] = 'F' and Style_Fab_Acc_ID =" + Session["Style_Fab_Acc_ID"].ToString() + " ";
            strSelect += " where Size_MA.ID = (Select top 1 Style_Size_Delivery.Size_Type from Style_Size_Delivery where Key_Number = '" + Session["Key_Number"].ToString() + "') ";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                   CommandType.Text, strSelect).Tables[0];
            if (dt.Rows.Count > 0)
            {
                lblSize_type.Text = dt.Rows[0]["Size_type"].ToString();
                lblS1.Text = dt.Rows[0]["S1"].ToString();
                lblS2.Text = dt.Rows[0]["S2"].ToString();
                lblS3.Text = dt.Rows[0]["S3"].ToString();
                lblS4.Text = dt.Rows[0]["S4"].ToString();
                lblS5.Text = dt.Rows[0]["S5"].ToString();
                lblS6.Text = dt.Rows[0]["S6"].ToString();
                lblS7.Text = dt.Rows[0]["S7"].ToString();
                lblS8.Text = dt.Rows[0]["S8"].ToString();
                lblS9.Text = dt.Rows[0]["S9"].ToString();
                lblS10.Text = dt.Rows[0]["S10"].ToString();
                lblS11.Text = dt.Rows[0]["S11"].ToString();
                lblS12.Text = dt.Rows[0]["S12"].ToString();
                lblS13.Text = dt.Rows[0]["S13"].ToString();
                lblS14.Text = dt.Rows[0]["S14"].ToString();
                lblS15.Text = dt.Rows[0]["S15"].ToString();

                if (lblS1.Text != "") lblP1.Text = dt.Rows[0]["avg1"].ToString();
                if (lblS2.Text != "") lblP2.Text = dt.Rows[0]["avg2"].ToString();
                if (lblS3.Text != "") lblP3.Text = dt.Rows[0]["avg3"].ToString();
                if (lblS4.Text != "") lblP4.Text = dt.Rows[0]["avg4"].ToString();
                if (lblS5.Text != "") lblP5.Text = dt.Rows[0]["avg5"].ToString();
                if (lblS6.Text != "") lblP6.Text = dt.Rows[0]["avg6"].ToString();
                if (lblS7.Text != "") lblP7.Text = dt.Rows[0]["avg7"].ToString();
                if (lblS8.Text != "") lblP8.Text = dt.Rows[0]["avg8"].ToString();
                if (lblS9.Text != "") lblP9.Text = dt.Rows[0]["avg9"].ToString();
                if (lblS10.Text != "") lblP10.Text = dt.Rows[0]["avg10"].ToString();
                if (lblS11.Text != "") lblP11.Text = dt.Rows[0]["avg11"].ToString();
                if (lblS12.Text != "") lblP12.Text = dt.Rows[0]["avg12"].ToString();
                if (lblS13.Text != "") lblP13.Text = dt.Rows[0]["avg13"].ToString();
                if (lblS14.Text != "") lblP14.Text = dt.Rows[0]["avg14"].ToString();
                if (lblS15.Text != "") lblP15.Text = dt.Rows[0]["avg15"].ToString();               
              
                if (lblS6.Text == "") { S6.Visible = false;P6.Visible = false; }
                if (lblS7.Text == "") { S7.Visible = false;P7.Visible = false; }
                if (lblS8.Text == "") { S8.Visible = false;P8.Visible = false; }
                if (lblS9.Text == "") { S9.Visible = false;P9.Visible = false; }
                if (lblS10.Text == "") { S10.Visible = false;P10.Visible = false; }
                if (lblS11.Text == "") { S11.Visible = false;P11.Visible = false; }
                if (lblS12.Text == "") { S12.Visible = false;P12.Visible = false; }
                if (lblS13.Text == "") { S13.Visible = false;P13.Visible = false; }
                if (lblS14.Text == "") { S14.Visible = false;P14.Visible = false; }
                if (lblS15.Text == "") { S15.Visible = false;P15.Visible = false; }
            }
        }
        catch { 
        }
    }
    protected void Btn_Close_Click(object sender, EventArgs e)
    {
        ModalPopupExtender MD = (ModalPopupExtender)(this.Parent.FindControl("ModalSizeable"));
        MD.OkControlID = "Btn_Close";
    }
}
