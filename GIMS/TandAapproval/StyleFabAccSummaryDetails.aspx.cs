using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

public partial class TandAapproval_StyleFabAccSummaryDetails : System.Web.UI.Page
{


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            try
            {
                BindBuyerDropDown();
            }
            catch
            {
            }
        }
    }

    public void BindBuyerDropDown()
    {
        try
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("sp_PopulateBuyer", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataTable dt = new DataTable();
            cmd.Parameters.AddWithValue("@Permises", Session["CookieConnection"].ToString());
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            con.Close();
            if (dt.Rows.Count > 0)
            {
                ddBuyer.DataSource = dt;
                ddBuyer.DataValueField = "id";
                ddBuyer.DataTextField = "Buyer";
                ddBuyer.DataBind();
            }
        }
        catch
        {
        }
    }

    public void BindBrandDropDown()
    {
        try
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("sp_PopulateBrand", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataTable dt = new DataTable();
            cmd.Parameters.AddWithValue("@BuyerID", ddBuyer.SelectedValue);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            con.Close();
            if (dt.Rows.Count > 0)
            {
                ddBrand.DataSource = dt;
                ddBrand.DataValueField = "id";
                ddBrand.DataTextField = "Brand";
                ddBrand.DataBind();
            }
        }
        catch
        {
        }
    }

    public void BindStyleDropDown()
    {
        try
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("sp_PopulateStyle", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataTable dtstyel = new DataTable();
            cmd.Parameters.AddWithValue("@BrandID", ddBrand.SelectedValue);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dtstyel);
            con.Close();
            if (dtstyel.Rows.Count > 0)
            {
                ddStyle.DataSource = dtstyel;
                ddStyle.DataValueField = "id";
                ddStyle.DataTextField = "Style";
                ddStyle.DataBind();
                Cache["Style"] = dtstyel;
            }
        }
        catch
        {
        }
    }

    public void BindKeyNumberDropDown()
    {
        try
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("sp_PopulateKeyNumber", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataTable dt = new DataTable();
            cmd.Parameters.AddWithValue("@StyleID", ddStyle.SelectedValue);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            con.Close();
            if (dt.Rows.Count > 0)
            {
                ddKeyNumber.DataSource = dt;
                ddKeyNumber.DataValueField = "id";
                ddKeyNumber.DataTextField = "Key_Number";
                ddKeyNumber.DataBind();
            }
        }
        catch
        {
        }
    }

    protected void ddBuyer_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindBrandDropDown();
    }
    protected void ddBrand_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindStyleDropDown();
    }
    protected void ddStyle_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindKeyNumberDropDown();
    }

    protected void btnShow_Click(object sender, EventArgs e)
    {
        if (ddKeyNumber.SelectedValue == "0" || ddKeyNumber.SelectedValue == null)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Please Select Key Number.')", true);
        }
        else
        {
            StyleFabric_AccSummaryStatus1.BindGrid(ddKeyNumber.SelectedItem.Text, "4", "", "", "", "");
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            //StyleFabric_AccSummaryStatus1.Insert();
        }
        catch
        {
        }

    }
}