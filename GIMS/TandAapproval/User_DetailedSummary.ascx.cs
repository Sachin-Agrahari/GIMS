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
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.IO;

public partial class User_DetailedSummary : System.Web.UI.UserControl
{

    decimal SumReceived = 0;
    decimal sumConsumed = 0;
    decimal sumInStock = 0, sumLeftQty = 0;

    public void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            try
            {

            }
            catch
            {
            }
        }
    }

    public void BindGrid(string KeyNumber, string Type, string MaterialType, string MatID, string ColorId, string PrintID)
    {
        try
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());

            SqlCommand cmd = new SqlCommand("sp_SelectUserFebricSummary", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataTable dt = new DataTable();
            if (MaterialType == "F")
                cmd.Parameters.AddWithValue("@Stage", 2);
            else if (MaterialType == "A")
                cmd.Parameters.AddWithValue("@Stage", 3);
            else
                cmd.Parameters.AddWithValue("@Stage", 4);
            cmd.Parameters.AddWithValue("@KeyNumber", KeyNumber);
            cmd.Parameters.AddWithValue("@MaterialType", MaterialType);
            if (MatID == "0")
                cmd.Parameters.AddWithValue("@MaterialID", "");
            else
                cmd.Parameters.AddWithValue("@MaterialID", MatID);
            if (ColorId == "0")
                cmd.Parameters.AddWithValue("@ColorID", "");
            else
                cmd.Parameters.AddWithValue("@ColorID", ColorId);
            if (PrintID == "0")
                cmd.Parameters.AddWithValue("@PrintID", "");
            else
                cmd.Parameters.AddWithValue("@PrintID", PrintID);




            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            con.Close();
            if (dt.Rows.Count > 0)
            {
                if (MaterialType == "")
                    gvUserDetailedSummary.DataSource = dt.Select("InStockQty>0");
                else
                    gvUserDetailedSummary.DataSource = dt;
                gvUserDetailedSummary.DataBind();
            }

            //for (int i = 0; i < gvUserDetailedSummary.Items.Count; i++)
            //{

            //    HiddenField HMatID = (HiddenField)gvUserDetailedSummary.FindControl("HMatID");

            //    if (Cache["UID"] == HMatID)
            //    {
            //        gvUserDetailedSummary.Items[i].BackColor = System.Drawing.Color.Red;
            //    }
            //}

        }
        catch
        {
        }
    }

    public void GetSum()
    {
        try
        {
            for (int i = 0; i < gvUserDetailedSummary.Items.Count; i++)
            {
                Label lblRecAmount = ((Label)gvUserDetailedSummary.Items[i].FindControl("blRecAmount"));
                Label lblConAmount = ((Label)gvUserDetailedSummary.Items[i].FindControl("lblConAmount"));
                Label lblInStockAmount = ((Label)gvUserDetailedSummary.Items[i].FindControl("lblInStockAmount"));
                Label lblInStockQty = ((Label)gvUserDetailedSummary.Items[i].FindControl("lblInStockQty"));
                if (lblRecAmount.Text != null && lblRecAmount.Text != "")
                {
                    SumReceived = SumReceived + Convert.ToDecimal(lblRecAmount.Text);
                }

                if (lblConAmount.Text != null && lblConAmount.Text != "")
                {
                    sumConsumed = sumConsumed + Convert.ToDecimal(lblConAmount.Text);
                }

                if (lblInStockAmount.Text != null && lblInStockAmount.Text != "")
                {
                    sumInStock = sumInStock + Convert.ToDecimal(lblInStockAmount.Text);
                } 
                if (lblInStockQty.Text != null && lblInStockQty.Text != "")
                {
                    sumLeftQty = sumLeftQty + Convert.ToDecimal(lblInStockQty.Text);
                }
            }
        }
        catch
        {

        }
    }

    public void gvUserDetailedSummary_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        try
        {
            if (e.Item is GridDataItem)
            {
                HiddenField HMatID = (HiddenField)e.Item.FindControl("HMatID");
                if (Session["UID"].ToString() == HMatID.Value)
                {
                    e.Item.BackColor = System.Drawing.Color.SkyBlue;
                }

            }

            if (e.Item is GridFooterItem)
            {
                GridFooterItem item = (GridFooterItem)e.Item;

                GetSum();
                ((Label)e.Item.FindControl("lblRecTotalAmount")).Text = SumReceived.ToString();
                ((Label)e.Item.FindControl("lblConTotalAmount")).Text = sumConsumed.ToString();
                ((Label)e.Item.FindControl("lblInStockTotalAmount")).Text = sumInStock.ToString();
                ((Label)e.Item.FindControl("LblLeftOverQty")).Text = sumLeftQty.ToString();



                SumReceived = 0;
                sumConsumed = 0;
                sumInStock = 0;
                sumLeftQty = 0;
            }
        }
        catch
        {
        }
    }

    public void ExportToExcel(string KeyNumber, string Type, string MaterialType, string MatID, string ColorId, string PrintID)
    {
        try
        {


            //Get the data from database into datatable
            #region Get Datattable
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());

            SqlCommand cmd = new SqlCommand("sp_SelectUserFebricSummary", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataTable dt = new DataTable();
            if (MaterialType == "F")
                cmd.Parameters.AddWithValue("@Stage", 2);
            else
                cmd.Parameters.AddWithValue("@Stage", 3);
            cmd.Parameters.AddWithValue("@KeyNumber", KeyNumber);
            cmd.Parameters.AddWithValue("@MaterialType", MaterialType);
            if (MatID == "0")
                cmd.Parameters.AddWithValue("@MaterialID", "");
            else
                cmd.Parameters.AddWithValue("@MaterialID", MatID);
            if (ColorId == "0")
                cmd.Parameters.AddWithValue("@ColorID", "");
            else
                cmd.Parameters.AddWithValue("@ColorID", ColorId);
            if (PrintID == "0")
                cmd.Parameters.AddWithValue("@PrintID", "");
            else
                cmd.Parameters.AddWithValue("@PrintID", PrintID);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            con.Close();

            dt.Columns[3].ColumnName = "Total Req. Qty";
            dt.Columns[4].ColumnName = "Req. Raised";
            dt.Columns[5].ColumnName = "Ordered Raised";
            dt.Columns[6].ColumnName = "Received Qty";
            dt.Columns[8].ColumnName = "Tax Amount Handling Chanrges";
            dt.Columns[9].ColumnName = "Received Amount";
            dt.Columns[10].ColumnName = "Rec. Against Req. Qty";
            dt.Columns[11].ColumnName = "Extra Qty %";
            dt.Columns[13].ColumnName = "Issue Qty";
            dt.Columns[12].ColumnName = "Stock Transfer";
            dt.Columns[14].ColumnName = "Consumed Amount";
            dt.Columns[15].ColumnName = "Consumed Stock Transfer";
            dt.Columns[16].ColumnName = "In Stock Qty";
            dt.Columns[17].ColumnName = "In Stock Amount";
            //dt.Columns.Remove("RIH1");

            decimal RecAmount = 0;
            decimal ConAmount = 0;
            decimal InStockAmount = 0;
            DataRow dr = null;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                try
                {
                    RecAmount = RecAmount + Convert.ToDecimal(dt.Rows[i]["Received Amount"].ToString());
                }
                catch
                { }
                try
                { ConAmount = ConAmount + Convert.ToDecimal(dt.Rows[i]["Consumed Amount"].ToString()); }
                catch
                { }
                try
                { InStockAmount = InStockAmount + Convert.ToDecimal(dt.Rows[i]["In Stock Amount"].ToString()); }
                catch
                { }

            }
            dr = dt.NewRow();
            dr["Item"] = "Total";
            dr["Received Amount"] = RecAmount.ToString();
            dr["Consumed Amount"] = ConAmount.ToString();
            dr["In Stock Amount"] = InStockAmount.ToString();

            dt.Rows.Add(dr);

            #endregion

            GridView GridView1 = new GridView();
            GridView1.AllowPaging = false;
            if (MaterialType == "")
                GridView1.DataSource = dt.Select("InStockQty>0");
            else
                GridView1.DataSource = dt;
            GridView1.DataBind();
            //Create a dummy GridView         

            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition",
             "attachment;filename=Items_Detailed_Summary(Key_Number=" + KeyNumber + ").xls");

            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            GridView1.HeaderRow.Style.Add("background-color", "#6B696B");
            //for (int i = 0; i < GridView1.Rows.Count; i++)
            //{
            //    //Apply text style to each Row
            //    GridView1.Rows[i].Attributes.Add("class", "textmode");
            //}

            GridView1.RenderControl(hw);
            //style to format numbers to string
            string style = @"<style> .textmode { mso-number-format:\@; } </style>";
            Response.Write(style);
            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();

        }
        catch
        {

        }
    }
}
