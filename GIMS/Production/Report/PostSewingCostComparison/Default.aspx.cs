using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;
using System.Configuration;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
using System.Reflection;

public partial class Production_Report_SewingCostComparison_SewingCost : System.Web.UI.Page
{
    #region Globle Variables
    string SelectedBuyer = "";
    DataTable dtBuyer;
    public static int ActiveLink = 0;
    public static int ReActiveLink = 0;
    public static int lActiveLink = 0;
    public static string Globle_KeyNumber = "";
    public static int IsPageLoadExecute = 0;
    public static int IsStyle_KeyNumberEvent = 0;
    #endregion

    #region Pageload
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!Page.IsPostBack)
        {
            txt_DateFrom.Text = DateTime.Now.AddDays(-30).ToString("dd-MMM-yyyy");
            txt_DateTo.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            BindPermisesCombobox();
            RCB_ShippedStatus.SelectedValue = "1";
            BindBuyerComboBox();

            SetColorForExecute(0);
            FillData(GetKeyNumber());

        }

    }

    #endregion

    #region Combobox : SelectIndexEvents , TextChangeEvents

    protected void RCB_Premisis_TextChanged(object sender, EventArgs e)
    {
        BindBuyerComboBox();
        SetColorForExecute(1);
    }
    protected void RCB_ShippedStatus_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        SetColorForExecute(1);
        BindBuyerComboBox();
    }
    protected void RCB_Buyer_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
    {
        SetColorForExecute(1);
        BindBrandCombobox();

        RCB_Style.Items.Clear();
        RadComboBoxItem item2 = new RadComboBoxItem();
        item2.Text = "- Select -";
        item2.Value = "0";
        RCB_Style.Items.Clear();
        RCB_Style.Items.Insert(0, item2);
        RCB_Style.SelectedValue = "0";
        RCB_KeyNumber.Items.Clear();
    }
    protected void RCB_Brand_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
    {
        SetColorForExecute(1);
        BindStyleCombobox();
    }
    protected void RCB_KeyNumber_TextChanged(object sender, EventArgs e)
    {
        _OnKeyNumberEntering(RCB_KeyNumber.Text);
    }
    protected void RCB_Style_TextChanged(object sender, EventArgs e)
    {
        RadComboBoxItem item = RCB_Style.FindItemByText(RCB_Style.Text);
        if (item != null)
        {
            if (item.Text != "")
                BindKeyNumberCombobox();
            else
                _OnStyleEntering();
        }
        else
        {
            _OnStyleEntering();
        }
    }
    #endregion

    #region Methods : Style & Key Number Entering
    public void _OnKeyNumberEntering(string Key_Number)
    {
        try
        {
            string[] str_KeyNumber = Key_Number.Split('(');
            Globle_KeyNumber = str_KeyNumber[0].ToString();
            string str = "Select SSD.Key_NUmber, Convert(nvarchar(20), DATEADD(MONTH,-1,min(FIRST_DELIVERY_DATE)),106) as 'Min_First_Del_Date',Convert(nvarchar(20), MAX(FIRST_DELIVERY_DATE),106)  as 'Max_First_Del_Date', ";
            str = str + " Eo.ShippedStatus, Premises.id AS 'Premisesid' ,EO.BUYER_NAME,EO.brand,style.StyleNO, SSD.CompCode,  Premises.Premises  ";
            str = str + " from STYLE_SIZE_DELIVERY SSD Inner Join EXPORT_ORDER EO on SSD.KEY_NUMBER=EO.KEY_NUMBER Left Join Style on style.id=EO.Style inner Join Premises on Premises.CompCode = EO.CompCode ";
            str = str + " Where SSD.KEY_NUMBER='" + str_KeyNumber[0].ToString() + "' AND SSD.Key_NUmber not like 'SO%' Group By SSD.Key_NUmber,Eo.ShippedStatus, SSD.CompCode,EO.BUYER_NAME,EO.brand,style.StyleNO,Premises.id, Premises.Premises  ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            if (dt.Rows.Count > 0)
            {
                Session["LastCompCode"] = dt.Rows[0]["CompCode"].ToString();
                Session["CookieConnection"] = dt.Rows[0]["CompCode"].ToString();
                Session["CompanyUnit"] = dt.Rows[0]["Premises"].ToString();

                //if (dt.Rows.Count > 1)
                //    ChkPremises.Checked = true;
                //else
                ((DropDownList)Master.FindControl("DDL_Premisis")).SelectedValue = dt.Rows[0]["Premisesid"].ToString();
                string s = "";
                for (int i = 0; i < RCB_Premisis.Items.Count; i++)
                {
                    DataView dv = new DataView(dt);
                    dv.RowFilter = "Premises='" + RCB_Premisis.Items[i].Text.ToString() + "'";
                    if (dv.Count > 0)
                    {
                        ((CheckBox)RCB_Premisis.Items[i].FindControl("cbxItem")).Checked = true;
                        s = s + RCB_Premisis.Items[i].Text.ToString();
                    }
                    else
                    {
                        ((CheckBox)RCB_Premisis.Items[i].FindControl("cbxItem")).Checked = false;
                    }
                }
                RCB_Premisis.Text = s.TrimEnd(',');
                RCB_ShippedStatus.SelectedValue = dt.Rows[0]["ShippedStatus"].ToString();
                if (RCB_ShippedStatus.SelectedValue == "1")
                    span_DateFrom.Visible = true;
                else
                    span_DateFrom.Visible = false;

                txt_DateFrom.Text = dt.Rows[0]["Min_First_Del_Date"].ToString();
                txt_DateTo.Text = dt.Rows[0]["Max_First_Del_Date"].ToString();



                BindBuyerComboBox();
                //RCB_Buyer.SelectedIndex = RCB_Buyer.Items.FindItemIndexByValue(dt.Rows[0]["BUYER_NAME"].ToString());
                //======================Select Buyer=========================================//                
                for (int i = 0; i < RCB_Buyer.Items.Count; i++)
                {
                    if (RCB_Buyer.Items[i].Value == dt.Rows[0]["BUYER_NAME"].ToString())
                    {
                        ((CheckBox)RCB_Buyer.Items[i].FindControl("cbxItem")).Checked = true;
                        RCB_Buyer.Text = RCB_Buyer.Items[i].Text;
                        break;
                    }
                }
                //=============================================================================//
                BindBrandCombobox();
                RCB_Brand.SelectedIndex = RCB_Brand.Items.FindItemIndexByValue(dt.Rows[0]["brand"].ToString());
                BindStyleCombobox();
                RCB_Style.SelectedIndex = RCB_Style.Items.FindItemIndexByValue(dt.Rows[0]["StyleNO"].ToString());
                RCB_Style.SelectedValue = dt.Rows[0]["StyleNO"].ToString();
                BindKeyNumberCombobox();
                RCB_KeyNumber.SelectedIndex = RCB_KeyNumber.Items.FindItemIndexByValue(dt.Rows[0]["Key_NUmber"].ToString());

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Key Number Not Found');", true);

            }

        }
        catch
        {
        }
    }

    public void _OnStyleEntering()
    {



 

        SelectedBuyer = RCB_Buyer.SelectedValue;
        Session["SelectedBuyer"] = SelectedBuyer;


        RCB_Buyer.Items.Clear();
        SqlParameter[] paramsToStore = new SqlParameter[1];

        paramsToStore[0] = new SqlParameter("@Style", SqlDbType.NVarChar);
        paramsToStore[0].Size = 50;
        paramsToStore[0].Value = RCB_Style.Text;

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectOnStyleEntering", paramsToStore).Tables[0];

        if (dt.Rows.Count > 0)
        {
            if (dt.Rows.Count == 1)
            {
                RCB_KeyNumber.Text = dt.Rows[0]["Key_NUmber"].ToString();
                _OnKeyNumberEntering(RCB_KeyNumber.Text);
            }

        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Style Not Found');", true);
        }
    }
    #endregion

    #region Button : ClickEvent
    protected void btn_Execute_Click1(object sender, EventArgs e)
    {
        SetColorForExecute(0);
        FillData(GetKeyNumber());
    }
    #endregion

    #region Checkbox : CheckedChange Event
    protected void ChkPremises_CheckedChanged(object sender, EventArgs e)
    {

        BindBuyerComboBox();
        //RefressComboboxs();
    }
    #endregion

    #region Date Textbox : TextChangeEvent
    protected void txt_DateTo_TextChanged(object sender, EventArgs e)
    {
        SetColorForExecute(1);
        BindBuyerComboBox();
    }
    protected void txt_DateFrom_TextChanged(object sender, EventArgs e)
    {
        try
        {
            SetColorForExecute(1);
            BindBuyerComboBox();

        }
        catch
        {

        }
    }
    #endregion

    #region Mehtods : Bind Buyer, Brand, Style & Key_Number Combobox
    private void BindPermisesCombobox()
    {
        string strget = String.Empty;
        if (Session["UserGroupPremises"] != null && Session["UserGroupPremises"].ToString() != "")
            strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'  and id in (" + Session["UserGroupPremises"].ToString() + ") order by [select] desc";
        else
            strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1'   order by [select] desc";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];

        RCB_Premisis.DataSource = dt;
        RCB_Premisis.DataTextField = "PREMISES";
        RCB_Premisis.DataValueField = "id";
        RCB_Premisis.DataBind();
        RCB_Premisis.SelectedValue = "9";

    }

    public void BindBuyerComboBox()
    {

        RCB_Buyer.Items.Clear();
        if (Session["LoginName"].ToString() == "AJAYGUPTA")
        {
            SqlParameter[] paramsToStore = new SqlParameter[6];

            paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
            paramsToStore[0].Value = 0;
            paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
            paramsToStore[1].Size = 500;
            paramsToStore[1].Value = RCB_Premisis.SelectedValue;
            paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
            paramsToStore[2].Value = txt_DateFrom.Text;
            paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
            paramsToStore[3].Value = txt_DateTo.Text;
            paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
            paramsToStore[4].Value = 1;
            paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
            paramsToStore[5].Value = Convert.ToInt32(RCB_ShippedStatus.SelectedValue);


            dtBuyer = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectBuyerMarchant", paramsToStore).Tables[0];
        }
        else
        {
            dtBuyer = GetBuyerwiseDtls_DropDown();
        }
        if (dtBuyer.Rows.Count > 0)
        {
            RCB_Buyer.SelectedValue = null;
            DataRow dr = dtBuyer.NewRow();
            dr["Buyer"] = "-Select-";
            dr["id"] = "0";
            dtBuyer.Rows.InsertAt(dr, 0);

            RCB_Buyer.DataSource = dtBuyer;
            RCB_Buyer.DataTextField = "Buyer";
            RCB_Buyer.DataValueField = "id";

            RCB_Buyer.DataBind();
            RCB_Buyer.Items.Insert(0, new RadComboBoxItem("-Select-"));
        }
    }

    public DataTable GetBuyerwiseDtls_DropDown()//For NonAdmin User
    {
        string Qry = "";
        string QryPendingStatus = "";
        string strget = "";

        strget = "SELECT distinct buyer as Buyer,ID from tbl_BuyerWisePerformance where compcode='" + Session["CookieConnection"].ToString() + "'  and Merchant like '" + Session["LoginName"].ToString() + "%'  and ";



        strget += " DATEADD(dd, 0, DATEDIFF(dd, 0, first_delivery_date))<=DATEADD(dd, 0, DATEDIFF(dd, 0, '" + txt_DateTo.Text + "')) ";
        if (RCB_ShippedStatus.SelectedValue == "0")
        {
            Qry = Qry + " and (StatusShipped='Un Shipped' or StatusShipped='Partial') ";
        }
        else
        {
            Qry = Qry + " and (StatusShipped='Short Shipped' or StatusShipped='Shipped') ";
            strget += " and DATEADD(dd, 0, DATEDIFF(dd, 0, first_delivery_date)) >= DATEADD(dd, 0, DATEDIFF(dd, 0, '" + txt_DateFrom.Text + "')) ";
        }

        strget += "  " + Qry + QryPendingStatus;
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt;

    }

    public void BindBrandCombobox()
    {
        try
        {
            RCB_Brand.Items.Clear();
            SqlParameter[] paramsToStore = new SqlParameter[7];

            paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
            paramsToStore[0].Value = 0;
            paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
            paramsToStore[1].Size = 500;
            paramsToStore[1].Value = RCB_Premisis.SelectedValue;
            paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
            if (span_DateFrom.Visible == true)
                paramsToStore[2].Value = Convert.ToDateTime(txt_DateFrom.Text);
            else
                paramsToStore[2].Value = null;
            paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
            paramsToStore[3].Value = Convert.ToDateTime(txt_DateTo.Text); ;
            paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
            paramsToStore[4].Value = 1;
            paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
            paramsToStore[5].Value = Convert.ToInt32(RCB_ShippedStatus.SelectedValue);
            paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);
            paramsToStore[6].Size = 1000;
            paramsToStore[6].Value = RCB_Buyer.SelectedValue;


            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectBrandForBuyerWise", paramsToStore).Tables[0];

            if (dt.Rows.Count > 0)
            {

                RCB_Brand.SelectedValue = null;
                RCB_Brand.DataSource = dt;
                RCB_Brand.DataTextField = "brand";
                RCB_Brand.DataValueField = "id";
                RCB_Brand.DataBind();
            }

            RadComboBoxItem items = new RadComboBoxItem();
            items.Text = "- Select -";
            items.Value = "0";
            RCB_Brand.Items.Insert(0, items);
            RCB_Brand.SelectedValue = "0";
            RCB_Style.Items.Clear();
            RadComboBoxItem item2 = new RadComboBoxItem();
            item2.Text = "- Select -";
            item2.Value = "0";
            RCB_Style.Items.Clear();
            RCB_Style.Items.Insert(0, item2);
            RCB_Style.SelectedValue = "0";
            RCB_KeyNumber.Items.Clear();
            RCB_KeyNumber.Text = "";

        }
        catch
        {
        }

    }

    public void BindStyleCombobox()
    {
        try
        {
            RCB_Style.Items.Clear();
            SqlParameter[] paramsToStore = new SqlParameter[8];

            paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
            paramsToStore[0].Value = 0;
            paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
            paramsToStore[1].Size = 500;
            paramsToStore[1].Value = RCB_Premisis.SelectedValue;
            paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
            if (span_DateFrom.Visible == true)
                paramsToStore[2].Value = Convert.ToDateTime(txt_DateFrom.Text);
            else
                paramsToStore[2].Value = null;
            paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
            paramsToStore[3].Value = Convert.ToDateTime(txt_DateTo.Text); ;
            paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
            paramsToStore[4].Value = 1;
            paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
            paramsToStore[5].Value = Convert.ToInt32(RCB_ShippedStatus.SelectedValue);
            paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);
            paramsToStore[6].Size = 1000;
            paramsToStore[6].Value = RCB_Buyer.SelectedValue;
            paramsToStore[7] = new SqlParameter("@BrandID", SqlDbType.Int);
            paramsToStore[7].Value = Convert.ToInt32(RCB_Brand.SelectedValue);


            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectStyleForBuyerWise", paramsToStore).Tables[0];

            if (dt.Rows.Count > 0)
            {

                RCB_Style.SelectedValue = null;
                RCB_Style.DataSource = dt;
                RCB_Style.DataTextField = "STYLENO";
                RCB_Style.DataValueField = "STYLENO";

                RCB_Style.DataBind();
            }

            RadComboBoxItem items = new RadComboBoxItem();
            items.Text = "- Select -";
            items.Value = "0";
            RCB_Style.Items.Insert(0, items);
            RCB_Style.SelectedValue = "0";
            RCB_KeyNumber.Items.Clear();
            RCB_KeyNumber.Text = "";

        }
        catch
        {
        }

    }

    public void BindKeyNumberCombobox()
    {
        try
        {
            RCB_KeyNumber.Text = "";
            RCB_KeyNumber.Items.Clear();
            SqlParameter[] paramsToStore = new SqlParameter[9];

            paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
            paramsToStore[0].Value = 0;
            paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
            paramsToStore[1].Size = 500;
            paramsToStore[1].Value = RCB_Premisis.SelectedValue;
            paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
            if (span_DateFrom.Visible == true)
                paramsToStore[2].Value = Convert.ToDateTime(txt_DateFrom.Text).ToString("dd-MMM-yyyy");
            else
                paramsToStore[2].Value = null;
            paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
            paramsToStore[3].Value = Convert.ToDateTime(txt_DateTo.Text).ToString("dd-MMM-yyyy");
            paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
            paramsToStore[4].Value = 1;
            paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
            paramsToStore[5].Value = Convert.ToInt32(RCB_ShippedStatus.SelectedValue);
            paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);
            paramsToStore[6].Size = 1000;
            paramsToStore[6].Value = RCB_Buyer.SelectedValue;
            paramsToStore[7] = new SqlParameter("@BrandID", SqlDbType.Int);
            paramsToStore[7].Value = Convert.ToInt32(RCB_Brand.SelectedValue);
            paramsToStore[8] = new SqlParameter("@Style", SqlDbType.NVarChar);
            paramsToStore[8].Size = 50;
            paramsToStore[8].Value = RCB_Style.SelectedValue.ToString();


            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectKey_NumberForBuyerWise", paramsToStore).Tables[0];

            if (dt.Rows.Count > 0)
            {
                RCB_KeyNumber.SelectedValue = null;
                RCB_KeyNumber.DataSource = dt;
                RCB_KeyNumber.DataTextField = "KEYNo_OrderDate";
                RCB_KeyNumber.DataValueField = "KEY_NUMBER";

                RCB_KeyNumber.DataBind();
            }



        }
        catch
        {
        }

    }

    #endregion

    #region Method : Globle Key Number Finder
    public string GetKeyNumber()
    {
        string Key_Nos = String.Empty;

        try
        {
            IsPageLoadExecute = 0;
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            SqlCommand cmd = new SqlCommand("sp_SelectKeyNumber", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataTable dt = new DataTable();
            //================================================================
            cmd.Parameters.AddWithValue("@ShippedStatus", RCB_ShippedStatus.SelectedValue);
            //================================================================         
            cmd.Parameters.AddWithValue("@Premisses", RCB_Premisis.SelectedValue);
            //==================================================================
            cmd.Parameters.AddWithValue("@Date", txt_DateTo.Text);
            //===================================================================

            cmd.Parameters.AddWithValue("@DateFrom", txt_DateFrom.Text);

            //===================================================================

            cmd.Parameters.AddWithValue("@IsPCD", 2);
            //===================================================================
            if (RCB_Buyer.SelectedValue == "0" || RCB_Buyer.SelectedValue == "")
                cmd.Parameters.AddWithValue("@Buyer", "");
            else
                cmd.Parameters.AddWithValue("@Buyer", RCB_Buyer.SelectedValue);

            if ((RCB_Brand.Items.Count > 0) && (RCB_Brand.SelectedIndex > 0))
                cmd.Parameters.AddWithValue("@Brand", RCB_Brand.SelectedItem.Text);
            else
                cmd.Parameters.AddWithValue("@Brand", "");
            //=====================================================================

            if ((RCB_Style.Items.Count > 0) && RCB_Style.Text != "" && RCB_Style.Text != "- Select -")
                cmd.Parameters.AddWithValue("@Style", RCB_Style.Text);
            else
                cmd.Parameters.AddWithValue("@Style", "");
            //======================================================================
            if (RCB_KeyNumber.Items.Count > 0 && RCB_KeyNumber.SelectedValue != null)
                cmd.Parameters.AddWithValue("@Key_NUmber", RCB_KeyNumber.SelectedValue);
            else
                cmd.Parameters.AddWithValue("@Key_NUmber", "");
            //=======================================================================
            //if (ddlPremisesF.Visible == true)
            //{
            //    if (ddlPremisesF.Items.Count > 0 && ddlPremisesF.SelectedValue == "All")
            //    {
            //        string u = "";
            //        for (int i = 1; i < ddlPremisesF.Items.Count; i++)
            //        {
            //            u = u + ddlPremisesF.Items[i].Value + ",";
            //        }
            //        cmd.Parameters.AddWithValue("@ProductionPremises", u.TrimEnd(','));
            //    }
            //    else
            //    {
            //        cmd.Parameters.AddWithValue("@ProductionPremises", ddlPremisesF.SelectedValue);
            //    }
            //}
            //else
            //{
            cmd.Parameters.AddWithValue("@ProductionPremises", "");
            //}
            //======================================================================
            //if (ddlDescription.Visible == true && ddlDescription.Items.Count > 0 && ddlDescription.SelectedValue != "0")
            //    cmd.Parameters.AddWithValue("@Description", ddlDescription.SelectedValue);
            //else
            cmd.Parameters.AddWithValue("@Description", "");
            Key_Nos = cmd.ExecuteScalar().ToString();
            con.Close();
            Globle_KeyNumber = Key_Nos;
            IsStyle_KeyNumberEvent = 0;
        }
        catch
        {

        }


        return Key_Nos.TrimEnd(',');
    }
    #endregion

    #region Method : Get Premises, Get Buyer
    public string GetPermises()
    {
        string s = "";
        try
        {
            for (int i = 0; i < RCB_Premisis.Items.Count; i++)
            {
                if (((CheckBox)RCB_Premisis.Items[i].FindControl("cbxItem")).Checked == true)
                {
                    s = s + RCB_Premisis.Items[i].Value + ",";
                }
            }
            if (s == "")
            {
                for (int i = 0; i < RCB_Premisis.Items.Count; i++)
                {
                    if (RCB_Premisis.Items[i].Text == Session["CompanyUnit"].ToString())
                    {
                        ((CheckBox)RCB_Premisis.Items[i].FindControl("cbxItem")).Checked = true;
                        RCB_Premisis.SelectedValue = RCB_Premisis.Items.FindItemByText(Session["CompanyUnit"].ToString()).Value;
                        break;
                    }
                }
            }
        }
        catch
        {
        }
        return s.TrimEnd(',');
    }

    public void SetColorForExecute(int Status)
    {

        if (Status == 1)
            btn_Execute.BackColor = System.Drawing.Color.OrangeRed;
        else
            btn_Execute.BackColor = btn_Execute0.BackColor;
    }

    public string GetBuyers()
    {
        string s = "";
        try
        {
            for (int i = 0; i < RCB_Buyer.Items.Count; i++)
            {
                if (((CheckBox)RCB_Buyer.Items[i].FindControl("cbxItem")).Checked == true)
                {
                    s = s + RCB_Buyer.Items[i].Value + ",";
                }
            }
            if (s == "")
            {
                string u = "";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, "Select BuyerIDs,MerchantIDs from tbl_DefaultBuyers where User_ID='" + Session["UID"] + "'").Tables[0];
                string[] str_BuyerList;
                str_BuyerList = dt.Rows[0]["BuyerIDs"].ToString().Split(',');

                for (int i = 0; i < RCB_Buyer.Items.Count; i++)
                {
                    if (str_BuyerList.Contains(RCB_Buyer.Items[i].Value))
                    {
                        ((CheckBox)RCB_Buyer.Items[i].FindControl("cbxItem")).Checked = true;
                        u = u + RCB_Buyer.Items.FindItemByValue(RCB_Buyer.Items[i].Value).Text + ",";
                    }
                }
                u = u.TrimEnd(',');
                RCB_Buyer.Text = u;
            }

        }
        catch
        {
        }
        return s.TrimEnd(',');
    }
    #endregion

    #region SetReport

    public void FillData(string Key_Number)
    {

        DataTable dtt = new DataTable();
        //string strSelect = " select Premises,Buyer,StyleNo,key_number,Qty,SMV,Per_min_Cost,FR_EFF,Plan_Qty,cast(round(Days,2) as numeric(10,2)) Days,Sew_Rate,cast(round((SMV*Per_min_Cost*100)/FR_Eff,2) as numeric(10,2)) [Target],cast(round(([Days]*25000)/Plan_Qty,2) as numeric(10,2)) ES_Prod_Cost from VW_BO_Cost_Comparision where Key_Number IN (SELECT item FROM dbo.split('" + Key_Number + "', ',') ) ";
        string strSelect = string.Empty;
        if (RCB_Style.Text != "" && RCB_KeyNumber.Text == "" && RCB_Style.Text != "- Select -")
        {
            strSelect = " Select ICS.Premises,ICS.Buyer,ICS.StyleNo,ICS.key_number,SSD.BoQty Qty,EO.SMV ,isnull(EO.Per_Min_Cost,Premises.PER_MIN_COST) Per_min_cost ,isnull(EO.Eff,Premises.FR_Eff) FR_EFF, cast( (EO.SMV * isnull(EO.Per_Min_Cost,Premises.PER_MIN_COST  ) * 100)/isnull(EO.Eff,Premises.FR_Eff) as numeric(10,2))  [Target]  ,sum(ICS.ProdQty) ProdQty,Sew_CMT Sew_Rate ,cast(  (sum(ICS.DayCost)/ sum(ICS.ProdQty) ) * 1.2 as numeric(10,2)) ActProdCost,sum(ICS.DayCost)  DayCost,S.STYLENO FRStyle ";
            strSelect += " from [Linker].dbo.IE_Cst_Summary ICS inner Join Export_ORder EO on ICS.Key_Number = EO.KEY_NUMBER Left Join STYLE S on S.id = EO.Style inner Join (Select Key_NUmber,min(FIRST_DELIVERY_DATE) ExDate,sum(FIRST_QUANTITY) BoQty from STYLE_SIZE_DELIVERY where [STATUS] <> 'Cancelled' Group BY Key_Number) SSD on SSD.KEY_NUMBER = EO.KEY_NUMBER inner Join PREMISES on Premises.ID = EO.COMPANY ";
            strSelect += "  where ICS.StyleNo  IN ('" + RCB_Style.Text + "') and Department = 'SEWING' Group By ICS.Premises,ICS.Buyer,ICS.StyleNo,SSD.BoQty,EO.SMV ,EO.Eff,Premises.FR_Eff,EO.Per_Min_Cost,Premises.PER_MIN_COST,Sew_CMT,ICS.key_number,S.STYLENO Having sum(ICS.ProdQty) > 0 Order By ICS.key_number ";
        }
        else
        {
            if (RCB_KeyNumber.Text == "" || RCB_KeyNumber.Text == "- Select -")
            {
                strSelect = " Select ICS.Premises,ICS.Buyer,ICS.StyleNo,ICS.key_number,SSD.BoQty Qty,EO.SMV ,isnull(EO.Per_Min_Cost,Premises.PER_MIN_COST) Per_min_cost ,case when isnull(EO.Eff,0) = 0 then Premises.FR_Eff else isnull(EO.Eff,0)  end FR_EFF, cast( (EO.SMV * isnull(EO.Per_Min_Cost,Premises.PER_MIN_COST  ) * 100)/case when isnull(EO.Eff,0) = 0 then Premises.FR_Eff else isnull(EO.Eff,0)  end as numeric(10,2))  [Target]  ,sum(ICS.ProdQty) ProdQty,Sew_CMT Sew_Rate ,cast(  (sum(ICS.DayCost)/ sum(ICS.ProdQty) ) * 1.2 as numeric(10,2)) ActProdCost,sum(ICS.DayCost)  DayCost,S.STYLENO FRStyle ";
                strSelect += " from [Linker].dbo.IE_Cst_Summary ICS inner Join Export_ORder EO on ICS.Key_Number = EO.KEY_NUMBER Left Join STYLE S on S.id = EO.Style inner Join (Select Key_NUmber,min(FIRST_DELIVERY_DATE) ExDate,sum(FIRST_QUANTITY) BoQty from STYLE_SIZE_DELIVERY where [STATUS] <> 'Cancelled' Group BY Key_Number) SSD on SSD.KEY_NUMBER = EO.KEY_NUMBER inner Join PREMISES on Premises.ID = EO.COMPANY ";
                strSelect += "  where ICS.key_number  IN (SELECT item FROM dbo.split('" + Key_Number + "', ',') ) and Department = 'SEWING' Group By ICS.Premises,ICS.Buyer,ICS.StyleNo,SSD.BoQty,EO.SMV ,EO.Eff,Premises.FR_Eff,EO.Per_Min_Cost,Premises.PER_MIN_COST,Sew_CMT,ICS.key_number,S.STYLENO Having sum(ICS.ProdQty) > 0 Order By ICS.key_number ";
            }
            else
            {
                strSelect = " Select ICS.Premises,ICS.Buyer,ICS.StyleNo,ICS.key_number,SSD.BoQty Qty,EO.SMV ,isnull(EO.Per_Min_Cost,Premises.PER_MIN_COST) Per_min_cost ,case when isnull(EO.Eff,0) = 0 then Premises.FR_Eff else isnull(EO.Eff,0)  end FR_EFF, cast( (EO.SMV * isnull(EO.Per_Min_Cost,Premises.PER_MIN_COST  ) * 100)/case when isnull(EO.Eff,0) = 0 then Premises.FR_Eff else isnull(EO.Eff,0)  end as numeric(10,2))  [Target]  ,sum(ICS.ProdQty) ProdQty,Sew_CMT Sew_Rate ,cast(  (sum(ICS.DayCost)/ sum(ICS.ProdQty) ) * 1.2 as numeric(10,2)) ActProdCost,sum(ICS.DayCost)  DayCost,S.STYLENO FRStyle ";
                strSelect += " from [Linker].dbo.IE_Cst_Summary ICS inner Join Export_ORder EO on ICS.Key_Number = EO.KEY_NUMBER Left Join STYLE S on S.id = EO.Style inner Join (Select Key_NUmber,min(FIRST_DELIVERY_DATE) ExDate,sum(FIRST_QUANTITY) BoQty from STYLE_SIZE_DELIVERY where [STATUS] <> 'Cancelled' Group BY Key_Number) SSD on SSD.KEY_NUMBER = EO.KEY_NUMBER inner Join PREMISES on Premises.ID = EO.COMPANY ";
                strSelect += "  where ICS.key_number  IN (SELECT item FROM dbo.split('" + RCB_KeyNumber.Text + "', ',') ) and Department = 'SEWING' Group By ICS.Premises,ICS.Buyer,ICS.StyleNo,SSD.BoQty,EO.SMV ,EO.Eff,Premises.FR_Eff,EO.Per_Min_Cost,Premises.PER_MIN_COST,Sew_CMT,ICS.key_number,S.STYLENO Having sum(ICS.ProdQty) > 0 Order By ICS.key_number ";
            }
        }

        dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
        CommandType.Text, strSelect).Tables[0];

        string str = "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'> ";

        str += "<tr> <td class='GridHeader_Vista' style='border:None; padding-right: 2px;font-weight: bold; font-Size: 16px;text-align:Center'  Colspan=13>  RICHA GROUP</td></tr>";
        str += "<tr> <td class='GridHeader_Vista' style='border:None; padding-right: 2px;font-weight: bold; font-Size: 16px;text-align:Center' Colspan=13> Post Sewing Cost Comparison</td></tr>";

        str += "<tr><td class='GridHeader_Vista' style='border:1px solid black; padding-right: 2px;font-weight: bold;' Rowspan=2 > Premises  </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'  Rowspan=2> Buyer  </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:left'  Rowspan=2 > Style No. </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right'  Rowspan=2 > Key Number </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right'  Rowspan=2 > BO Qty </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:Center' Colspan=4 > As per IE </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' Rowspan=2 >  Produced Qty </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' Rowspan=2 >  IE Target </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right'Rowspan=2 >  Taken In Costing </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right'  Rowspan=2>  Actual Prod. Cost </td> ";
        str += "</tr><tr> ";

        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' > SMV </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Per Min Cost </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Eff. </td> ";
        str += "<td class='GridHeader_Vista' style='border:1px solid black;font-weight: bold;text-align:right' >  Target </td> ";
        str += "</tr><tr> ";


        if (dtt.Rows.Count > 0)
        {
            string KeyNO = String.Empty;
            float ProdQty = 0, PlannedDays = 0, ActProdCost = 0, count = 0, DayCost=0, j = 0,rt = float.Parse("1.2");
            KeyNO = dtt.Rows[0]["key_number"].ToString();
            for (int i = 0; i < dtt.Rows.Count; i++)
            {
                DataView Dv = new DataView(dtt);
                Dv.RowFilter = "key_number = '" + dtt.Rows[i]["key_number"].ToString() + "'";
                KeyNO = dtt.Rows[i]["key_number"].ToString();
                str += " <tr> ";
                str += " <td style='border:1px solid black; padding-left: 10px' >  " + dtt.Rows[i]["Premises"].ToString() + " </td> ";

                if (dtt.Rows[i]["StyleNo"].ToString() == "3348")
                    i=i;

                j++;
                if (i != dtt.Rows.Count - 1)
                {
                    if (KeyNO == dtt.Rows[i + 1]["key_number"].ToString())
                    {
                        count++;
                        ProdQty += float.Parse(dtt.Compute("Sum(ProdQty)", "key_number = '" + dtt.Rows[i]["key_number"].ToString() + "'").ToString());
                        DayCost += float.Parse(dtt.Compute("Sum(DayCost)", "key_number = '" + dtt.Rows[i]["key_number"].ToString() + "'").ToString());
                        ActProdCost = ((DayCost /ProdQty) * rt);

                        int Rcount = Dv.Count;
                        if (Rcount == 1)
                        {
                            j = 0;
                            str += " <td style='border:1px solid black; padding-left: 10px'  >  " + dtt.Rows[i]["Buyer"].ToString() + " </td> ";
                            str += " <td style='border:1px solid black; padding-left: 10px'  >  " + dtt.Rows[i]["FRStyle"].ToString() + " </td> ";
                            str += " <td style='border:1px solid black; padding-left: 10px'  >  " + dtt.Rows[i]["key_number"].ToString() + " </td> ";
                            str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;' >  " + dtt.Rows[i]["Qty"].ToString() + " </td> ";
                            str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;'  >  " + dtt.Rows[i]["SMV"].ToString() + " </td> ";
                            str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;'  >  " + dtt.Rows[i]["Per_min_Cost"].ToString() + " </td> ";
                            str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;' >  " + dtt.Rows[i]["FR_EFF"].ToString() + " </td> ";
                            str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;'  >  " + dtt.Rows[i]["Target"].ToString() + " </td> ";
                        }
                        else if(j == 1)
                        {
                         
                            str += " <td style='border:1px solid black; padding-left: 10px' Rowspan=" + Rcount + " >  " + dtt.Rows[i]["Buyer"].ToString() + " </td> ";
                            str += " <td style='border:1px solid black; padding-left: 10px' Rowspan=" + Rcount + " >  " + dtt.Rows[i]["StyleNo"].ToString() + " </td> ";
                            str += " <td style='border:1px solid black; padding-left: 10px' Rowspan=" + Rcount + " >  " + dtt.Rows[i]["key_number"].ToString() + " </td> ";
                            str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;' Rowspan=" + Rcount + " >  " + dtt.Rows[i]["Qty"].ToString() + " </td> ";
                            str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;' Rowspan=" + Rcount + " >  " + dtt.Rows[i]["SMV"].ToString() + " </td> ";
                            str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;' Rowspan=" + Rcount + "  >  " + dtt.Rows[i]["Per_min_Cost"].ToString() + " </td> ";
                            str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;' Rowspan=" + Rcount + " >  " + dtt.Rows[i]["FR_EFF"].ToString() + " </td> ";
                            str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;' Rowspan=" + Rcount + " >  " + dtt.Rows[i]["Target"].ToString() + " </td> ";
                        }
                    }
                    else if (KeyNO != dtt.Rows[i + 1]["key_number"].ToString() && Dv.Count == 1)
                    {
                        j = 0;
                        str += " <td style='border:1px solid black; padding-left: 10px'  >  " + dtt.Rows[i]["Buyer"].ToString() + " </td> ";
                        str += " <td style='border:1px solid black; padding-left: 10px'  >  " + dtt.Rows[i]["StyleNo"].ToString() + " </td> ";
                        str += " <td style='border:1px solid black; padding-left: 10px'  >  " + dtt.Rows[i]["key_number"].ToString() + " </td> ";
                        str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;' >  " + dtt.Rows[i]["Qty"].ToString() + " </td> ";
                        str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;'  >  " + dtt.Rows[i]["SMV"].ToString() + " </td> ";
                        str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;'  >  " + dtt.Rows[i]["Per_min_Cost"].ToString() + " </td> ";
                        str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;' >  " + dtt.Rows[i]["FR_EFF"].ToString() + " </td> ";
                        str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;'  >  " + dtt.Rows[i]["Target"].ToString() + " </td> ";
                    }
                }
                else if (i == dtt.Rows.Count - 1 && Dv.Count == 1)
                {
                    j = 0;
                    str += " <td style='border:1px solid black; padding-left: 10px'  >  " + dtt.Rows[i]["Buyer"].ToString() + " </td> ";
                    str += " <td style='border:1px solid black; padding-left: 10px'  >  " + dtt.Rows[i]["StyleNo"].ToString() + " </td> ";
                    str += " <td style='border:1px solid black; padding-left: 10px'  >  " + dtt.Rows[i]["key_number"].ToString() + " </td> ";
                    str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;' >  " + dtt.Rows[i]["Qty"].ToString() + " </td> ";
                    str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;'  >  " + dtt.Rows[i]["SMV"].ToString() + " </td> ";
                    str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;'  >  " + dtt.Rows[i]["Per_min_Cost"].ToString() + " </td> ";
                    str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;' >  " + dtt.Rows[i]["FR_EFF"].ToString() + " </td> ";
                    str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;'  >  " + dtt.Rows[i]["Target"].ToString() + " </td> ";
                }

                
                string Q_str = "javascript:window.open('../ProductionDetails_IE/DefaultPopup.aspx?UserControlID=1&Key_Number=" + dtt.Rows[i]["key_number"].ToString() + "&Department=SEWING&IE=1&Buyer=" + dtt.Rows[i]["Buyer"].ToString() + "','mywindow','width=600,height=700,scrollbars=1')";


                str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;' > <a href=\"#\" onClick=\"" + Q_str + "\"     >  " + dtt.Rows[i]["ProdQty"].ToString() + " </a> </td> ";
                str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;' >  " + dtt.Rows[i]["Target"].ToString() + " </td> ";
                str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;' >  " + dtt.Rows[i]["Sew_Rate"].ToString() + " </td> ";
                str += " <td style='border:1px solid black; padding-right: 10px; text-align:right;' >  " + dtt.Rows[i]["ActProdCost"].ToString() + " </td> ";
                str += " </tr> ";

                if (i != dtt.Rows.Count - 1)
                {
                    if (KeyNO != dtt.Rows[i + 1]["key_number"].ToString() && count > 0)
                    {
                        j = 0;
                        str += " <tr> ";
                        str += " <td style='border:1px solid black;font-weight: bold; padding-right: 10px; text-align:right;' Colspan='9' > Avg. </td> ";
                        str += " <td style='border:1px solid black;font-weight: bold; padding-right: 10px ; text-align:right; '  > " + ProdQty.ToString() + " </td> ";
                        str += " <td style='border:1px solid black;font-weight: bold; padding-right: 10px; text-align:right; ' > " + dtt.Rows[i]["Target"].ToString()  + "  </td> ";
                        str += " <td style='border:1px solid black;font-weight: bold; padding-right: 10px; text-align:right; ' > " + dtt.Rows[i]["Sew_Rate"].ToString() + "  </td> ";
                        str += " <td style='border:1px solid black;font-weight: bold; padding-right: 10px; text-align:right; ' > " + Math.Round(Convert.ToDecimal(ActProdCost.ToString()),2).ToString() + "  </td> ";
                        str += " </tr> ";
                        KeyNO = dtt.Rows[i + 1]["key_number"].ToString();                         
                        ProdQty = 0; PlannedDays = 0; ActProdCost = 0; count = 0; DayCost = 0;
                    }
                }
            }
            str += " </table> ";
        }

        ltRep.Text = str;
    }

    #endregion





}