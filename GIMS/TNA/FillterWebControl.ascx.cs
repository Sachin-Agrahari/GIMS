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

public partial class TNA_FillterWebControl_UC : System.Web.UI.UserControl
{
    #region Global Variable
    DataTable dtBuyer;
    public static string Globle_KeyNumber = "";
    public static int IsPageLoadExecute = 0;
    public static int IsStyle_KeyNumberEvent = 0;
    public static String Keys = string.Empty;
    string SelectedBuyer = "";
    #endregion
    #region PageLoad Bind Control
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //Session["CompanyUnit"] = "UNIT-236";
            //Session["UserProfile"] = "ADMIN";
            //Session["UID"] = 27;
            //Session["CookieConnection"] = "GG236";
            //Session["Execute"] = "No";

            RCB_ShippedStatus.SelectedValue = "1";

            IsPageLoadExecute = 1;
            BindPermisesCombobox();

            #region Bind RadioButton List & Set Date Fields
            ListItem item_DelDate = new ListItem();
            item_DelDate.Text = "Del.Date";
            item_DelDate.Value = "0";
            RadioBtn_Dates.Items.Add(item_DelDate);
            ListItem item_Exfactory = new ListItem();
            item_Exfactory.Text = "Exfactory";
            item_Exfactory.Value = "1";
            RadioBtn_Dates.Items.Add(item_Exfactory);
            RadioBtn_Dates.SelectedValue = "0";
            //Hide Show Date Fields
            span_DateFrom.Visible = true;
            //if (DateTime.Now.Month == 1)
            //    txt_DateFrom.Text = "01-" + String.Format("{0:MMM}", DateTime.Now.AddDays(-2)) + "-" + (DateTime.Now.Year - 1);
            //else
            //    txt_DateFrom.Text = "01-" + String.Format("{0:MMM}", DateTime.Now.AddMonths(-2)) + "-" + DateTime.Now.Year;

            txt_DateFrom.Text = DateTime.Now.AddDays(-2).ToString("dd-MMM-yyyy");
            //txt_DateTo.Text = DateTime.Now.Day.ToString() + "-" + String.Format("{0:MMM}", DateTime.Now) + "-" + DateTime.Now.Year;

            txt_DateTo.Text = DateTime.Now.ToString("dd-MMM-yyyy"); 

            TimeSpan ts = Convert.ToDateTime(txt_DateTo.Text) - Convert.ToDateTime(txt_DateFrom.Text);

            #endregion

            BindBuyerComboBox();

            Keys = GetKeyNumber();
            this.Page.GetType().InvokeMember("CommonFunction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { Keys });

            //  BindBrandCombobox();
        }

    }
    #endregion
    #region Radio Button For Buyer and Merchant
    protected void RadioBtn_Buyer_SelectedIndexChanged(object sender, EventArgs e)
    {

        //  CheckBox Header_cbxItem = (CheckBox)RCB_Buyer.Items[0].FindControl("Header_cbxItem");

        //for (int i = 0; i < RCB_Buyer.Items.Count; i++)
        //{
        //    ((CheckBox)RCB_Buyer.Items[i].FindControl("cbxItem")).Checked = true;               

        //}

        BindBuyerComboBox();
        BindBrandCombobox();
       // this.Page.GetType().InvokeMember("CommonFunction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { "" });
        Keys = GetKeyNumber();
        this.Page.GetType().InvokeMember("CommonFunction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { Keys });



    }
    #endregion
    #region premises selection change
    protected void RCB_Premisis_TextChanged(object sender, EventArgs e)
    {
        BindPreviousState();
        SetColorForExecute(1);
        //this.Page.GetType().InvokeMember("CommonFunction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { "" });
        Keys = GetKeyNumber();
        this.Page.GetType().InvokeMember("CommonFunction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { Keys });
    }
    #endregion
    #region Shipped_status change event
    protected void RCB_ShippedStatus_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        SetColorForExecute(1);
        ShippedStatusEvent();
        //this.Page.GetType().InvokeMember("CommonFunction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { "" });
        Keys = GetKeyNumber();
        this.Page.GetType().InvokeMember("CommonFunction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { Keys });
    }
    #endregion
    #region Dates chenge event
    protected void txt_DateFrom_TextChanged(object sender, EventArgs e)
    {
        SetColorForExecute(1);
        BindPreviousState();
       // this.Page.GetType().InvokeMember("CommonFunction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { "" });
        Keys = GetKeyNumber();
        this.Page.GetType().InvokeMember("CommonFunction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { Keys });
    }
    protected void txt_DateTo_TextChanged(object sender, EventArgs e)
    {
        SetColorForExecute(1);
        BindPreviousState();
        //this.Page.GetType().InvokeMember("CommonFunction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { "" });
        Keys = GetKeyNumber();
        this.Page.GetType().InvokeMember("CommonFunction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { Keys });
    }
    #endregion
    #region Buyer change event
    protected void RCB_Buyer_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
    {
        string s = string.Empty;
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
        //this.Page.GetType().InvokeMember("CommonFunction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { "" });
        Keys = GetKeyNumber();
        this.Page.GetType().InvokeMember("CommonFunction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { Keys });
    }
    #endregion
    #region Brand change event
    protected void RCB_Brand_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
    {
        SetColorForExecute(1);
        BindStyleCombobox();
      //  this.Page.GetType().InvokeMember("CommonFunction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { "" });
        Keys = GetKeyNumber();
        this.Page.GetType().InvokeMember("CommonFunction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { Keys });
    }
    #endregion
    #region style change event
    protected void RCB_Style_TextChanged(object sender, EventArgs e)
    {
        IsStyle_KeyNumberEvent = 1;
        SetColorForExecute(1);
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
        //this.Page.GetType().InvokeMember("CommonFunction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { "" });
        Keys = GetKeyNumber();
        this.Page.GetType().InvokeMember("CommonFunction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { Keys });
    }
    #endregion
    #region KeyNumber change event
    protected void RCB_KeyNumber_TextChanged(object sender, EventArgs e)
    {
        IsStyle_KeyNumberEvent = 1;
        if (RCB_KeyNumber.Text!="")
        {
            Keys = RCB_KeyNumber.Text;
        }
        else
        {
            Keys = GetKeyNumber();
        }
        _OnKeyNumberEntering(RCB_KeyNumber.Text);

        //this.Page.GetType().InvokeMember("CommonFunction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { "" });
       
      
        this.Page.GetType().InvokeMember("CommonFunction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { Keys });

    }
    #endregion
    #region radio button of date change event
    protected void RadioBtn_Dates_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindBuyerComboBox();
       // this.Page.GetType().InvokeMember("CommonFunction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { "" });
        Keys = GetKeyNumber();
        this.Page.GetType().InvokeMember("CommonFunction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { Keys });
    }
    #endregion
    #region Premises change event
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
        for (int i = 0; i < RCB_Premisis.Items.Count; i++)
        {
            //if (RCB_Premisis.Items[i].Text == Session["CompanyUnit"].ToString())
            //{
               ((CheckBox)RCB_Premisis.Items[i].FindControl("cbxItem")).Checked = true;
                //RCB_Premisis.SelectedValue = RCB_Premisis.Items.FindItemByText(Session["CompanyUnit"].ToString()).Value;
               // RCB_Premisis.SelectedValue = RCB_Premisis.Items.FindItemByText("Select All").Value;
              //  break;
           // }
        }



    }
    #endregion
    #region Bind Buyer Combobox
    public void BindBuyerComboBox()
    {

        RCB_Buyer.Items.Clear();
        if (Session["UserProfile"].ToString().ToUpper() == "ADMIN")
        {
            SqlParameter[] paramsToStore = new SqlParameter[6];
            paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
            paramsToStore[0].Value = Convert.ToInt32(RadioBtn_Buyer.SelectedValue);
            paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
            paramsToStore[1].Size = 500;
            paramsToStore[1].Value = GetPermises();
            paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
            if (span_DateFrom.Visible == true)
                paramsToStore[2].Value = txt_DateFrom.Text;
            else
                paramsToStore[2].Value = null;
            paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
            paramsToStore[3].Value = txt_DateTo.Text;
            paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
            paramsToStore[4].Value = Convert.ToInt32(RadioBtn_Dates.SelectedValue);
            paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
            paramsToStore[5].Value = Convert.ToInt32(RCB_ShippedStatus.SelectedValue);
            dtBuyer = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectBuyerMarchant_ForWeb", paramsToStore).Tables[0];
        }
        else
        {
            dtBuyer = GetBuyerwiseDtls_DropDown();
        }
        if (dtBuyer.Rows.Count > 0)
        {
            RCB_Buyer.SelectedValue = null;
            if (RadioBtn_Buyer.SelectedValue == "0")
            {
                RCB_Buyer.DataSource = dtBuyer;
                RCB_Buyer.DataTextField = "Buyer";
                RCB_Buyer.DataValueField = "id";

                RCB_Buyer.DataBind();
            }
            else
            {
                dtBuyer.Columns["Marchant"].ColumnName = "Buyer";
                RCB_Buyer.DataSource = dtBuyer;
                RCB_Buyer.DataTextField = "Buyer";
                RCB_Buyer.DataValueField = "id";
                RCB_Buyer.DataBind();

            }
            RCB_Brand.Items.Clear();
            RadComboBoxItem items3 = new RadComboBoxItem();
            items3.Text = "- Select -";
            items3.Value = "0";
            RCB_Brand.Items.Insert(0, items3);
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
    }
    #endregion
    #region GetBuyerWise details fro Admin
    public DataTable GetBuyerwiseDtls_DropDown()//For NonAdmin User
    {
        string Qry = "";
        string QryPendingStatus = "";
        string strget = "";
        if (RadioBtn_Buyer.SelectedValue == "0")
        {
            strget = "SELECT distinct buyer as Buyer,ID from tbl_BuyerWisePerformance where compcode='" + Session["CookieConnection"].ToString() + "'  and Merchant like '" + Session["LoginName"].ToString() + "%'  and ";
        }
        else
        {
            strget = "SELECT distinct Merchant as Marchant from tbl_BuyerWisePerformance where compcode='" + Session["CookieConnection"].ToString() + "' and Merchant like '" + Session["LoginName"].ToString() + "%' and ";

        }
        if (RadioBtn_Dates.SelectedItem.Value == "0")
        {
            strget += " DATEADD(dd, 0, DATEDIFF(dd, 0, PCD))<=DATEADD(dd, 0, DATEDIFF(dd, 0, '" + txt_DateTo.Text + "')) ";
            if (RCB_ShippedStatus.SelectedValue == "0")
            {
                Qry = Qry + " and (StatusShipped='Un Shipped' or StatusShipped='Partial') ";
            }
            else
            {
                Qry = Qry + " and (StatusShipped='Short Shipped' or StatusShipped='Shipped') ";
                strget += " and DATEADD(dd, 0, DATEDIFF(dd, 0, PCD)) >=DATEADD(dd, 0, DATEDIFF(dd, 0, '" + txt_DateFrom.Text + "')) ";
            }
        }
        else
        {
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
        }
        strget += "  " + Qry + QryPendingStatus;
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt;

    }
    #endregion
    #region GetSelected Premises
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
    #endregion
    #region Getdisplayed KeyNumber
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

                // ((DropDownList)Master.FindControl("DDL_Premisis")).SelectedValue = dt.Rows[0]["Premisesid"].ToString();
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

                RadioBtn_Dates.SelectedValue = "1";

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
                if (RCB_ShippedStatus.SelectedValue == "0")
                    Session["ProductionActive"] = 1;
                else
                    Session["ProductionActive"] = 0;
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
    #endregion
    #region Bind Brand
    public void BindBrandCombobox()
    {
        try
        {
            RCB_Brand.Items.Clear();
            SqlParameter[] paramsToStore = new SqlParameter[7];

            paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
            paramsToStore[0].Value = Convert.ToInt32(RadioBtn_Buyer.SelectedValue);
            paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
            paramsToStore[1].Size = 500;
            paramsToStore[1].Value = GetPermises();
            paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
            if (span_DateFrom.Visible == true)
                paramsToStore[2].Value = Convert.ToDateTime(txt_DateFrom.Text);
            else
                paramsToStore[2].Value = null;
            paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
            paramsToStore[3].Value = Convert.ToDateTime(txt_DateTo.Text); ;
            paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
            paramsToStore[4].Value = Convert.ToInt32(RadioBtn_Dates.SelectedValue);
            paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
            paramsToStore[5].Value = Convert.ToInt32(RCB_ShippedStatus.SelectedValue);
            paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);
            paramsToStore[6].Size = 1000;
            paramsToStore[6].Value = GetBuyers();


            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectBrandForBuyerWise_ForWeb", paramsToStore).Tables[0];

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
    #endregion
    #region Bindstyle
    public void BindStyleCombobox()
    {
        try
        {
            RCB_Style.Items.Clear();
            if (RCB_Brand.SelectedValue == "")
                RCB_Brand.SelectedValue = "0";

            SqlParameter[] paramsToStore = new SqlParameter[8];

            paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
            paramsToStore[0].Value = Convert.ToInt32(RadioBtn_Buyer.SelectedValue);
            paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
            paramsToStore[1].Size = 500;
            paramsToStore[1].Value = GetPermises();
            paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.DateTime);
            if (span_DateFrom.Visible == true)
                paramsToStore[2].Value = Convert.ToDateTime(txt_DateFrom.Text);
            else
                paramsToStore[2].Value = null;
            paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.DateTime);
            paramsToStore[3].Value = Convert.ToDateTime(txt_DateTo.Text); ;
            paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
            paramsToStore[4].Value = Convert.ToInt32(RadioBtn_Dates.SelectedValue);
            paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
            paramsToStore[5].Value = Convert.ToInt32(RCB_ShippedStatus.SelectedValue);
            paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);
            paramsToStore[6].Size = 1000;
            paramsToStore[6].Value = GetBuyers();
            paramsToStore[7] = new SqlParameter("@BrandID", SqlDbType.Int);
            paramsToStore[7].Value = Convert.ToInt32(RCB_Brand.SelectedValue);


            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectStyleForBuyerWise_ForWeb", paramsToStore).Tables[0];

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
    #endregion
    #region Bind Key_Number
    public void BindKeyNumberCombobox()
    {
        try
        {
            RCB_KeyNumber.Text = "";
            RCB_KeyNumber.Items.Clear();
            SqlParameter[] paramsToStore = new SqlParameter[9];

            paramsToStore[0] = new SqlParameter("IsBuyer", SqlDbType.Int);
            paramsToStore[0].Value = Convert.ToInt32(RadioBtn_Buyer.SelectedValue);
            paramsToStore[1] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
            paramsToStore[1].Size = 500;
            paramsToStore[1].Value = GetPermises();
            paramsToStore[2] = new SqlParameter("@DateFrom", SqlDbType.VarChar);
            if (span_DateFrom.Visible == true)
                paramsToStore[2].Value = txt_DateFrom.Text;
            else
                paramsToStore[2].Value = null;
            paramsToStore[3] = new SqlParameter("@DateTo", SqlDbType.VarChar);
            paramsToStore[3].Value = txt_DateTo.Text;
            paramsToStore[4] = new SqlParameter("@DateFilter", SqlDbType.Int);
            paramsToStore[4].Value = Convert.ToInt32(RadioBtn_Dates.SelectedValue);
            paramsToStore[5] = new SqlParameter("@ShippedStatus", SqlDbType.Int);
            paramsToStore[5].Value = Convert.ToInt32(RCB_ShippedStatus.SelectedValue);
            paramsToStore[6] = new SqlParameter("@BuyerMarchantID", SqlDbType.NVarChar);
            paramsToStore[6].Size = 1000;
            paramsToStore[6].Value = GetBuyers();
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
            if (dt.Rows.Count == 1)
            {
                if (RCB_ShippedStatus.SelectedValue == "0")
                    Session["ProductionActive"] = 1;
                else
                    Session["ProductionActive"] = 0;

                if (Request.QueryString["ID"] != "3")
                {
                    RCB_KeyNumber.SelectedIndex = 0;

                }
            }

        }
        catch
        {
        }

    }
    #endregion
    #region GetBuyer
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
                if (RadioBtn_Buyer.SelectedValue == "0")
                    str_BuyerList = dt.Rows[0]["BuyerIDs"].ToString().Split(',');
                else
                    str_BuyerList = dt.Rows[0]["MerchantIDs"].ToString().Split(',');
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
    #region Method : BindPreviousState on Event
    public void BindPreviousState()
    {
        try
        {
            string s = "";

            for (int i = 0; i < RCB_Buyer.Items.Count; i++)
            {
                if (((CheckBox)RCB_Buyer.Items[i].FindControl("cbxItem")).Checked == true)
                {
                    s = s + RCB_Buyer.Items[i].Value + ",";
                }
            }
            s = s.TrimEnd(',');
            string[] PreChkedBuyer;
            PreChkedBuyer = s.Split(',');
            string PreBrand = RCB_Brand.SelectedValue;
            string PreStyle = RCB_Style.SelectedValue;
            string PreKeyNumber = RCB_KeyNumber.SelectedValue;
            BindBuyerComboBox();
            for (int i = 0; i < RCB_Buyer.Items.Count; i++)
            {
                if (PreChkedBuyer.Contains(RCB_Buyer.Items[i].Value))
                {
                    ((CheckBox)RCB_Buyer.Items[i].FindControl("cbxItem")).Checked = true;
                }
            }
            BindBrandCombobox();
            RCB_Brand.SelectedValue = PreBrand;
            BindStyleCombobox();
            RCB_Style.SelectedValue = PreStyle;
            BindKeyNumberCombobox();
            RCB_KeyNumber.SelectedValue = PreKeyNumber;


        }
        catch
        { }
    }
    #endregion
    #region Style Entering
    public void _OnStyleEntering()
    {
        try
        {
            for (int i = 0; i < RCB_Buyer.Items.Count; i++)
            {
                if (((CheckBox)RCB_Buyer.Items[i].FindControl("cbxItem")).Checked == true)
                {
                    SelectedBuyer = SelectedBuyer + RCB_Buyer.Items[i].Value + ",";
                }
            }

            SelectedBuyer = SelectedBuyer.TrimEnd(',');

            RCB_Buyer.Items.Clear();
            SqlParameter[] paramsToStore = new SqlParameter[1];

            paramsToStore[0] = new SqlParameter("@Style", SqlDbType.NVarChar);
            paramsToStore[0].Size = 50;
            paramsToStore[0].Value = RCB_Style.Text;

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectOnStyleEntering_ForWeb", paramsToStore).Tables[0];

            if (dt.Rows.Count > 0)
            {
                if (dt.Rows.Count == 1)
                {
                    RCB_KeyNumber.Text = dt.Rows[0]["Key_NUmber"].ToString();
                    _OnKeyNumberEntering(RCB_KeyNumber.Text);
                }
                else
                {
                    ViewState["StylePopopDt"] = dt;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Style Not Found');", true);
            }
        }
        catch { }
    }
    #endregion
    #region Method: Shipped Status Change Method
    public void ShippedStatusEvent()
    {
        try
        {
            RadioBtn_Dates.Items.Clear();//Clear Items
            if (RCB_ShippedStatus.SelectedValue == "0")
            {
                //Set Radio Button Items
                ListItem item_PCD = new ListItem();
                item_PCD.Text = "PCD";
                item_PCD.Value = "0";
                RadioBtn_Dates.Items.Add(item_PCD);
                ListItem item_Exfactory = new ListItem();
                item_Exfactory.Text = "Exfactory";
                item_Exfactory.Value = "1";
                RadioBtn_Dates.Items.Add(item_Exfactory);
                RadioBtn_Dates.SelectedValue = "1";
                //Hide Show Date Fields
                span_DateFrom.Visible = false;

                txt_DateTo.Text = DateTime.Now.AddMonths(3).ToString("dd-MMM-yyyy");
                TimeSpan ts = Convert.ToDateTime(txt_DateTo.Text) - DateTime.Now;
            }
            else
            {
                //Set Radio Button Items
                ListItem item_DelDate = new ListItem();
                item_DelDate.Text = "Del.Date";
                item_DelDate.Value = "0";
                RadioBtn_Dates.Items.Add(item_DelDate);
                ListItem item_Exfactory = new ListItem();
                item_Exfactory.Text = "Exfactory";
                item_Exfactory.Value = "1";
                RadioBtn_Dates.Items.Add(item_Exfactory);
                RadioBtn_Dates.SelectedValue = "0";
                //Hide Show Date Fields
                span_DateFrom.Visible = true;
                txt_DateFrom.Text = "1-" + String.Format("{0:MMMM}", DateTime.Now.AddMonths(-1)) + "-" + DateTime.Now.AddYears(-1).Year;
                txt_DateFrom.Text = Convert.ToDateTime(txt_DateFrom.Text).ToString("dd-MMM-yyyy");
                //txt_DateTo.Text = DateTime.Now.Day.ToString() + "-" + String.Format("{0:MMMM}", DateTime.Now) + "-" + DateTime.Now.Year;
                TimeSpan ts = Convert.ToDateTime(txt_DateTo.Text) - Convert.ToDateTime(txt_DateFrom.Text);
            }
            BindBuyerComboBox();
            GetBuyers();
            BindBrandCombobox();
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
            SqlCommand cmd = new SqlCommand("sp_SelectKeyNumber_ForWeb", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            DataTable dt = new DataTable();
            //================================================================
            cmd.Parameters.AddWithValue("@ShippedStatus", RCB_ShippedStatus.SelectedValue);
            //================================================================         
            cmd.Parameters.AddWithValue("@Premisses", GetPermises());
            //==================================================================
            cmd.Parameters.AddWithValue("@Date", txt_DateTo.Text);
            //===================================================================
            if (span_DateFrom.Visible == true)
                cmd.Parameters.AddWithValue("@DateFrom", txt_DateFrom.Text);
            else
                cmd.Parameters.AddWithValue("@DateFrom", null);
            //===================================================================
            if (RadioBtn_Dates.SelectedItem.Text == "Del.Date")
                cmd.Parameters.AddWithValue("@IsPCD", 3);
            else if (RadioBtn_Dates.SelectedItem.Text == "PCD")
                cmd.Parameters.AddWithValue("@IsPCD", 1);
            else if (RadioBtn_Dates.SelectedItem.Text == "Exfactory")
                cmd.Parameters.AddWithValue("@IsPCD", 2);
            //===================================================================
            cmd.Parameters.AddWithValue("@Buyer", GetBuyers());
            //====================================================================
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

            cmd.Parameters.AddWithValue("@ProductionPremises", "");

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
    #region Button Execute method
    protected void btn_Execute_Click1(object sender, EventArgs e)
    {
       
        SetColorForExecute(0);
       Keys= GetKeyNumber();
       this.Page.GetType().InvokeMember("CommonFunction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { Keys });

    }
    #endregion
    #region Set backcolor of Execute Button
    public void SetColorForExecute(int Status)
    {
        if (Status == 0)
        {
            btn_Execute.BackColor = System.Drawing.Color.Orange;
            btn_Execute.Style.Add("border-style", "ridge");
        }
        else
        {
            btn_Execute.BackColor = RadioBtn_Dates.BackColor;
            btn_Execute.Style.Add("border-style", "ridge");
        }
    }
    #endregion
    #region Show Dead Stock report
    //protected void BtnShow_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        if (Session.Count == 0)
    //        {

    //            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "<script>alert('Session Expire.Please Re-Login To View');</script>", false);
    //            return;
    //        }


    //        GetKeyNumber();

    //     //   string[] str_KeyNumber = RCB_KeyNumber.Text.Split('(');
    //      //  Globle_KeyNumber = str_KeyNumber[0].ToString();

    //        DeadStock_UC1.BindReport(Globle_KeyNumber, Session["CookieConnection"].ToString(), "");
    //        if (BtnShow.Text.Trim().ToUpper() == "SHOW")
    //        {
    //            DeadStock_UC1.Visible = true;
    //            BtnShow.Text = "Hide";
    //        }
    //        else
    //        {
    //            DeadStock_UC1.Visible = false;
    //            BtnShow.Text = "Show";
    //        }
    //    }
    //    catch { }
    //}
    #endregion
}
