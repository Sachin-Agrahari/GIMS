using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
public partial class TandAapproval_EDPShippedSize : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        FillSize();
    }

    

    void FillSize()
    {
        try
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("sp_Select_ShippedSize", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataTable dt = new DataTable();
            cmd.Parameters.AddWithValue("@EDPNo", LblEDPNo.Text);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            con.Close();
            if (dt.Rows.Count > 0)
            {
                tbl.Visible = true;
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

                if (lblS6.Text == "") { S6.Visible = false; P6.Visible = false; }
                if (lblS7.Text == "") { S7.Visible = false; P7.Visible = false; }
                if (lblS8.Text == "") { S8.Visible = false; P8.Visible = false; }
                if (lblS9.Text == "") { S9.Visible = false; P9.Visible = false; }
                if (lblS10.Text == "") { S10.Visible = false; P10.Visible = false; }
                if (lblS11.Text == "") { S11.Visible = false; P11.Visible = false; }
                if (lblS12.Text == "") { S12.Visible = false; P12.Visible = false; }
                if (lblS13.Text == "") { S13.Visible = false; P13.Visible = false; }
                if (lblS14.Text == "") { S14.Visible = false; P14.Visible = false; }
                if (lblS15.Text == "") { S15.Visible = false; P15.Visible = false; }

            }
            else
            {
                tbl.Visible = false;
            }

        }
        catch { }
    }
}