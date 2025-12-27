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

public partial class TandAapproval_DefaultTNA : System.Web.UI.Page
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
            RCB_ShippedStatus.SelectedValue = "1";
            if (Request.QueryString["ID"].ToString() == "2")
            {
                RadioBtn_Buyer.SelectedIndex = 1;
            }
            
            Session["ProductionActive"] = 0;
            Session["OCPrint"] = 0;
            IsPageLoadExecute = 1;
            Session["Execute"] = "No";
            TDRCBTNASTATUS.Visible = false;
            BindPermisesCombobox();
            DataTable dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, "Select BuyerIDs,MerchantIDs ,Shipped_Days,Unshipped_Days,Is_PositiveUnshipped from tbl_DefaultBuyers where User_ID='" + Session["UID"] + "'").Tables[0];
            ViewState["dt_Setting"] = dtt;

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
            if (DateTime.Now.Month == 1)
                txt_DateFrom.Text = "1-" + String.Format("{0:MMM}", DateTime.Now.AddMonths(-1)) + "-" + (DateTime.Now.Year -1);
            else
                txt_DateFrom.Text = "1-" + String.Format("{0:MMM}", DateTime.Now.AddMonths(-1)) + "-" + DateTime.Now.Year;

            if (((DataTable)ViewState["dt_Setting"]).Rows.Count > 0 && ViewState["dt_Setting"] != null)
            {
                int days = Convert.ToInt32(((DataTable)ViewState["dt_Setting"]).Rows[0]["Shipped_Days"]);
                txt_DateTo.Text = Convert.ToDateTime(txt_DateFrom.Text).AddDays(days).ToString("dd-MMM-yyyy");
                txt_ShippedDays.Text = days.ToString();
            }
            else
            {
                txt_DateTo.Text = DateTime.Now.Day.ToString() + "-" + String.Format("{0:MMM}", DateTime.Now) + "-" + DateTime.Now.Year;
                TimeSpan ts = Convert.ToDateTime(txt_DateTo.Text) - Convert.ToDateTime(txt_DateFrom.Text);
                txt_ShippedDays.Text = ts.Days.ToString();
            }
            if (((DataTable)ViewState["dt_Setting"]).Rows.Count > 0 && ViewState["dt_Setting"] != null)
            {
                int days = 0;
                if (((DataTable)ViewState["dt_Setting"]).Rows[0]["Is_PositiveUnshipped"].ToString() == "True")
                {
                    dd_Unshipped.SelectedValue = "1";
                    days = Convert.ToInt32(((DataTable)ViewState["dt_Setting"]).Rows[0]["Unshipped_Days"]);
                }
                else
                {
                    dd_Unshipped.SelectedValue = "0";
                    days = Convert.ToInt32("-" + (((DataTable)ViewState["dt_Setting"]).Rows[0]["Unshipped_Days"]).ToString());
                }
                txt_UnshippedDays.Text = (((DataTable)ViewState["dt_Setting"]).Rows[0]["Unshipped_Days"]).ToString();
            }
            else
            {
                string DataeTo = DateTime.Now.AddMonths(0).ToString("dd-MMM-yyyy");
                TimeSpan ts = Convert.ToDateTime(DataeTo) - DateTime.Now;
                txt_UnshippedDays.Text = ts.Days.ToString();
            }
            #endregion
            BindBuyerComboBox();
            BindSettingGrid();
            BindBrandCombobox();
            if (Session["LoginName"] != null)
            {
                if (Session["UserProfile"].ToString().ToUpper() == "ADMIN")
                {
                    //imgbtn_Key.Visible = true;
                    //imgbtn_Style.Visible = true;
                    tr_LinkButtons.Visible = true;
                }
            }
            if (Request.QueryString["ID"].ToString() == "3")
            {
                ActiveLink = 1;
                ReActiveLink = 0;
                lActiveLink = 1;
                BID.Visible = false;
                //  RCB_Style.Enabled = false;
                // imgbtn_Style.Enabled = false;
                // RCB_KeyNumber.Enabled = false;
                // imgbtn_Key.Enabled = false;
                RCB_ShippedStatus.SelectedValue = "0";
                ShippedStatusEvent();
                RCB_ShippedStatus.Enabled = false;
                return;
            }


            ActiveLink = 4;
            lActiveLink = 0;
            BindBrandCombobox();
            AddDynamicControl(ActiveLink);
            ReActiveLink = 1;
            Session["ProductionActive"] = "0";
        }
        else
        {
            //if (ReActiveLink == 1)
            //{
            //    AddDynamicControl(ActiveLink);
            //}
        }
        //ReBindDynamicControl(ActiveLink);
        TDRCBTNASTATUS.Visible = false;
    }

    protected override void OnPreRender(EventArgs e)
    {
        base.OnPreRender(e);
        if (ReActiveLink == 0 && lActiveLink == 1)
        {
            AddDynamicControl(ActiveLink);
            ReActiveLink = 1;
            lActiveLink = 0;
            // AddDynamicControl(ActiveLink);
            //   ClientScript.GetPostBackEventReference(this, "");
            //ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), "DoPostBack", "__doPostBack(sender, e)", true);

            //    Response.Write("<body OnLoad=javascript:__doPostBack('ForcePostBack','');>");
        }
    }

    #endregion

    #region Combobox : SelectIndexEvents , TextChangeEvents
    protected void RCB_Premisis_TextChanged(object sender, EventArgs e)
    {
        BindPreviousState();
        SetColorForExecute(1);
    }

    protected void RCB_ShippedStatus_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        SetColorForExecute(1);
        ShippedStatusEvent();
        //if (RCB_ShippedStatus.SelectedValue == "0")
        //    Session["ProductionActive"] = 1;
        //else
        //    Session["ProductionActive"] = 0;
        if (RCB_ShippedStatus.SelectedValue == "1")
        {
            if (Session["LoginName"] != null)
            {
                if (Session["UserProfile"].ToString().ToUpper() == "ADMIN")
                {
                    ActiveLink = 4;
                    AddDynamicControl(ActiveLink);
                }
            }
            ActiveLink = 4;
            AddDynamicControl(ActiveLink);
        }
        else
        {
            ActiveLink = 4;
            AddDynamicControl(ActiveLink);
        }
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

        //AddDynamicControl(ActiveLink);
    }
    protected void RCB_Brand_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
    {
        SetColorForExecute(1);
        BindStyleCombobox();
        //  AddDynamicControl(ActiveLink);
    }
    protected void RCB_KeyNumber_TextChanged(object sender, EventArgs e)
    {
        IsStyle_KeyNumberEvent = 1;
        //SetColorForExecute(1);
        _OnKeyNumberEntering(RCB_KeyNumber.Text);


    }
    protected void RCB_Style_TextChanged(object sender, EventArgs e)
    {
        IsStyle_KeyNumberEvent = 1;

        //SetColorForExecute(1);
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

    #region Button : ClickEvent
    //protected void btn_Style_Click(object sender, EventArgs e)
    //{

    //    _OnStyleEntering();
    //}
    //protected void btn_Key_Click(object sender, EventArgs e)
    //{

    //    _OnKeyNumberEntering(RCB_KeyNumber.Text);
    //}

    protected void btn_Execute_Click1(object sender, EventArgs e)
    {

        SetColorForExecute(0);

        if (RCB_ShippedStatus.SelectedValue == "0")
            Session["ProductionActive"] = 1;
        else
            Session["ProductionActive"] = 0;

        Session["Execute"] = "Yes";
        AddDynamicControl(ActiveLink);
        Session["Execute"] = "No";
    }
    #endregion

    #region RadioButtons : Select Index Event
    protected void RadioBtn_Buyer_SelectedIndexChanged(object sender, EventArgs e)
    {

        BindBuyerComboBox();
        // AddDynamicControl(ActiveLink);
        BindSettingGrid();
        BindBrandCombobox();
    }

    protected void RadioBtn_Dates_SelectedIndexChanged(object sender, EventArgs e)
    {

        BindBuyerComboBox();
        //  AddDynamicControl(ActiveLink);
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
        BindPreviousState();
        //RadioBtn_Buyer.SelectedValue = "0";
        //BindBuyerComboBox();


    }
    protected void txt_DateFrom_TextChanged(object sender, EventArgs e)
    {
        try
        {
            SetColorForExecute(1);
            BindPreviousState();
            //RadioBtn_Buyer.SelectedValue = "0";
            //BindBuyerComboBox();

        }
        catch
        {

        }
    }
    #endregion

    #region Link Button : ClickEvents
    protected void lbl_AllActivity_Click(object sender, EventArgs e)
    {

        ActiveLink = 1;
        ReActiveLink = 0;
        lActiveLink = 1;

        LnkPrintOCR.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        lbl_AllActivity.ForeColor = System.Drawing.Color.DarkGray;
        lbl_ViewCosting.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        lbl_ViewCostingSummary.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        lbl_ViewSketch.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        //lbl_StyleDetail.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        TDRCBTNASTATUS.Visible = true;
        RCB_ShippedStatus.Width = 50;
        RCB_Premisis.Width = 20;

        //AddDynamicControl(ActiveLink);
    }

    //protected void lbl_ViewCostingGraph_Click(object sender, EventArgs e)
    //{
    //    ActiveLink = 2;
    //    ReActiveLink = 0;
    //    lActiveLink = 1;
    //    // AddDynamicControl(ActiveLink);
    //}

    protected void lbl_ViewCosting_Click(object sender, EventArgs e)
    {

        ActiveLink = 3;
        ReActiveLink = 0;
        lActiveLink = 1;

        LnkPrintOCR.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        lbl_AllActivity.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        lbl_ViewCosting.ForeColor = System.Drawing.Color.DarkGray;
        lbl_ViewCostingSummary.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        lbl_ViewSketch.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        //lbl_StyleDetail.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");


        //AddDynamicControl(ActiveLink);
    }

    protected void lbl_ViewCostingSummary_Click(object sender, EventArgs e)
    {
        //if (RCB_ShippedStatus.SelectedValue == "0")
        //{
        //    RCB_ShippedStatus.SelectedValue = "1";
        //    ShippedStatusEvent();
        //}
        if (RCB_ShippedStatus.SelectedValue == "0")
            Session["ProductionActive"] = 1;
        else
            Session["ProductionActive"] = 0;
        Session["OCPrint"] = 0;

        ActiveLink = 4;
        ReActiveLink = 0;
        lActiveLink = 1;

        LnkPrintOCR.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        lbl_AllActivity.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        lbl_ViewCosting.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        lbl_ViewCostingSummary.ForeColor = System.Drawing.Color.DarkGray;
        lbl_ViewSketch.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        //lbl_StyleDetail.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");

        // AddDynamicControl(ActiveLink);
    }

    protected void lbl_ViewSketch_Click(object sender, EventArgs e)
    {
        ActiveLink = 5;
        ReActiveLink = 0;
        lActiveLink = 1;
        LnkPrintOCR.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        lbl_AllActivity.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        lbl_ViewCosting.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        lbl_ViewCostingSummary.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        lbl_ViewSketch.ForeColor = System.Drawing.Color.DarkGray;
        //lbl_StyleDetail.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");

    }

    protected void lbl_StyleDetail_Click(object sender, EventArgs e)
    {
        ActiveLink = 6;
        ReActiveLink = 0;
        lActiveLink = 1;

        LnkPrintOCR.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        lbl_AllActivity.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        lbl_ViewCosting.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        lbl_ViewCostingSummary.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        lbl_ViewSketch.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        //lbl_StyleDetail.ForeColor = System.Drawing.Color.DarkGray;
    }

    #endregion

    #region GridView - Style : RowClickEvent In First Model Popup & Show Button Event
    protected void RadGrid_Popup_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridDataItem gvItem = (GridDataItem)RadGrid_Popup.SelectedItems[0];
        Label lbl_KEyNumber = (Label)gvItem.FindControl("lbl_KEyNumber");
        RCB_KeyNumber.Text = lbl_KEyNumber.Text;
        _OnKeyNumberEntering(RCB_KeyNumber.Text);
        //ModalPopupExtender1.Hide();
    }

    protected void btn_Show_Click(object sender, EventArgs e)
    {
        int statusChk1 = 0;
        int statusChk2 = 0;
        string Key_NUmber = "";
        for (int i = 0; i < RadGrid_Popup.Items.Count; i++)
        {
            if (((CheckBox)RadGrid_Popup.Items[i].FindControl("cb_Row")).Checked == true)
            {
                Key_NUmber = Key_NUmber + ((Label)RadGrid_Popup.Items[i].FindControl("lbl_KEyNumber")).Text + ",";

                if (((Label)RadGrid_Popup.Items[i].FindControl("lbl_ShippedStaus")).Text == "Shipped")
                {
                    statusChk1 = 1;
                }
                else if (((Label)RadGrid_Popup.Items[i].FindControl("lbl_ShippedStaus")).Text == "Un Shipped")
                {
                    statusChk2 = 1;
                }
            }
        }

        if ((statusChk1 == 1 && statusChk2 == 0) || (statusChk1 == 0 && statusChk2 == 1))
        {
            Key_NUmber = Key_NUmber.TrimEnd(',');
            Globle_KeyNumber = Key_NUmber;

            string[] str_KeyNumber = Key_NUmber.Split(',');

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
                if (RCB_ShippedStatus.SelectedValue == "0")
                    Session["ProductionActive"] = 1;
                else
                    Session["ProductionActive"] = 0;
            }
            ActiveLink = 4;
            Session["Execute"] = "No";
            AddDynamicControl(ActiveLink);
        }
        else
        {
            BindPreStatus();
            PlaceHolder_UC.Controls.Clear();
            ModalPopupExtender1.Show();
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Please Select Either Shipped or Unshipped Order.');", true);
        }
    }

    protected void btn_Search_Click(object sender, EventArgs e)
    {
        try
        {




            SqlParameter[] paramsToStore = new SqlParameter[1];
            paramsToStore[0] = new SqlParameter("@Style", SqlDbType.NVarChar);
            paramsToStore[0].Size = 50;
            paramsToStore[0].Value = txt_Style.Text.Trim();

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectOnStyleEntering", paramsToStore).Tables[0];


            if (dt.Rows.Count > 0)
            {
               
                for (int i = 0; i < RadGrid_Popup.Items.Count; i++)
                {
                    if (((CheckBox)RadGrid_Popup.Items[i].FindControl("cb_Row")).Checked == true)
                    {
                        Label lbl_KeyNumber = (Label)RadGrid_Popup.Items[i].FindControl("lbl_KEyNumber");
                        DataRow dr = dt.NewRow();
                        dr["Key_NUmber"] = ((DataTable)ViewState["StylePopopDt"]).Rows[i]["Key_NUmber"].ToString();
                        dr["StyleNO"] = ((DataTable)ViewState["StylePopopDt"]).Rows[i]["StyleNO"].ToString();
                        dr["BuyerName"] = ((DataTable)ViewState["StylePopopDt"]).Rows[i]["BuyerName"].ToString();
                        dr["BrandName"] = ((DataTable)ViewState["StylePopopDt"]).Rows[i]["BrandName"].ToString();
                        dr["ORDER_DATE"] = ((DataTable)ViewState["StylePopopDt"]).Rows[i]["ORDER_DATE"].ToString();
                        dr["OrderQty"] = ((DataTable)ViewState["StylePopopDt"]).Rows[i]["OrderQty"].ToString();
                        dr["ShippedQty"] = ((DataTable)ViewState["StylePopopDt"]).Rows[i]["ShippedQty"].ToString();
                        dr["ShippedStatus"] = ((DataTable)ViewState["StylePopopDt"]).Rows[i]["ShippedStatus"].ToString();
                        dr["Premises"] = ((DataTable)ViewState["StylePopopDt"]).Rows[i]["Premises"].ToString();
                        dr["Premisesid"] = ((DataTable)ViewState["StylePopopDt"]).Rows[i]["Premisesid"].ToString();
                        dr["is_Checked"] = "1";
                        dt.Rows.Add(dr);

                        

                    }
                }

                
                RadGrid_Popup.DataSource = dt;
                RadGrid_Popup.DataBind();



                PlaceHolder_UC.Controls.Clear();
                ModalPopupExtender1.Show();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Style Not Found');", true);
            }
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


            dtBuyer = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectBuyerMarchant", paramsToStore).Tables[0];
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
            //RadComboBoxItem items = new RadComboBoxItem();
            //items.Text = "- Select -";
            //items.Value = "0";
            //RCB_Buyer.Items.Insert(0, items);
            //RCB_Buyer.SelectedValue = "0";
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
                    ActiveLink = 4;
                    RCB_KeyNumber.SelectedIndex = 0;
                    ActiveLink = 4;
                    ReActiveLink = 0;
                    lActiveLink = 1;
                    //AddDynamicControl(ActiveLink);
                }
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
        if (((Session["Execute"].ToString() == "No" && IsPageLoadExecute == 1) || (Session["Execute"].ToString() == "Yes" && IsPageLoadExecute == 0)) || IsStyle_KeyNumberEvent == 1)
        {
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
        }
        else if ((Session["Execute"].ToString() == "No" && IsPageLoadExecute == 0) || IsStyle_KeyNumberEvent == 0)
        {
            Key_Nos = Globle_KeyNumber;
        }

        return Key_Nos.TrimEnd(',');
    }
    #endregion

    #region Method: Adding UC Dynamically
    public void ResetLinkButton()
    {
        lbl_AllActivity.Enabled = true;
        lbl_ViewCosting.Enabled = true;
        //lbl_ViewCostingGraph.Enabled = true;
        lbl_ViewCostingSummary.Enabled = true;
        lbl_ViewSketch.Enabled = true;
    }

    public void AddDynamicControl(int ActiveLink)
    {
        if (Request.QueryString["ID"].ToString() == "3")
        {
            ActiveLink = 1;
            ReActiveLink = 0;
            lActiveLink = 1;
            BID.Visible = false;
        }
        ResetLinkButton();
        PlaceHolder_UC.Controls.Clear();
        switch (ActiveLink)
        {
            case 1:
                //var TNAGraph = LoadControl("Controls/TNAGraph.ascx");
                //PlaceHolder_UC.Controls.Add(TNAGraph);
                //Type T1 = TNAGraph.GetType();
                //MethodInfo mymethod1 = T1.GetMethod("BindGrid");
                //mymethod1.Invoke(TNAGraph, new object[] { Session["CookieConnection"].ToString() });
                //TNAGraph.EnableViewState = false;
                //TNAGraph.ID = (PlaceHolder_UC.Controls.Count - 1).ToString();

                TNAGraph1.BindGrid(Session["CookieConnection"].ToString());

                break;
            case 2:
                var StyleCostGraphPer1 = LoadControl("StyleCostGraphPer.ascx");
                ((HiddenField)StyleCostGraphPer1.FindControl("hd_KeyNo_StyleCostGraph")).Value = GetKeyNumber();
                PlaceHolder_UC.Controls.Add(StyleCostGraphPer1);
                //lbl_ViewCostingGraph.Enabled = false;
                StyleCostGraphPer1.EnableViewState = false;
                StyleCostGraphPer1.ID = (PlaceHolder_UC.Controls.Count - 1).ToString();
                break;
            case 3:
                var StyleCostPrintctl = LoadControl("StyleCostPrint.ascx");
                ((HiddenField)StyleCostPrintctl.FindControl("Key_Number")).Value = GetKeyNumber();
                ((HiddenField)StyleCostPrintctl.FindControl("HeadData")).Value = "1";
                PlaceHolder_UC.Controls.Add(StyleCostPrintctl);
                Type TStyleCostPrint = StyleCostPrintctl.GetType();
                MethodInfo mymethodStyleCostPrint = TStyleCostPrint.GetMethod("BindCostingKey");
                mymethodStyleCostPrint.Invoke(StyleCostPrintctl, new object[] { ((HiddenField)StyleCostPrintctl.FindControl("Key_Number")).Value });
                StyleCostPrintctl.EnableViewState = false;
                lbl_ViewCosting.Enabled = false;
                StyleCostPrintctl.ID = (PlaceHolder_UC.Controls.Count - 1).ToString();
                break;
            case 4:
                var BudgetingSummary1 = LoadControl("BudgetingSummary.ascx");
                string Keys = GetKeyNumber();
                ((HiddenField)BudgetingSummary1.FindControl("HKeyN")).Value = Keys;
                PlaceHolder_UC.Controls.Add(BudgetingSummary1);
                lbl_ViewCostingSummary.Enabled = false;
                #region ViewOCR from here
                if (Session["OCPrint"].ToString() == "1")
                {
                    string SelectedKeys = string.Empty;
                    string str = "select Key_Number,OCRNO from OCR_Entry order by OCRNO desc";
                    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = dt.Rows.Count - 1; i >= 0; i--)
                        {
                            SelectedKeys += dt.Rows[i]["Key_Number"].ToString() + ",";
                        }
                    }
                    Keys = SelectedKeys.TrimEnd(',');
                    ((HiddenField)BudgetingSummary1.FindControl("HKeyN")).Value = Keys;
                    Type T2 = BudgetingSummary1.GetType();
                    MethodInfo mymethodOCR = T2.GetMethod("BindGridOCR");
                    mymethodOCR.Invoke(BudgetingSummary1, new object[] { Keys });
                    lbl_ViewCostingSummary.Enabled = true;
                    break;
                }
                #endregion

                //else if (Session["ProductionActive"].ToString() == "1")
                //    ((Button)BudgetingSummary1.FindControl("btn_Production")).Text = "Main";
                //else
                //    ((Button)BudgetingSummary1.FindControl("btn_Production")).Text = "Production";

                Type T = BudgetingSummary1.GetType();
                MethodInfo mymethod = T.GetMethod("BindGrid");
                mymethod.Invoke(BudgetingSummary1, new object[] { Keys });


                BudgetingSummary1.ID = (PlaceHolder_UC.Controls.Count - 1).ToString();
                //BudgetingSummary1.EnableViewState = false;



                ((CheckBox)BudgetingSummary1.FindControl("chkbox_Permises")).Checked = false;
                ((CheckBox)BudgetingSummary1.FindControl("chkbox_BuyerName")).Checked = false;
                ((CheckBox)BudgetingSummary1.FindControl("chkbox_Merchant")).Checked = false;
                ((CheckBox)BudgetingSummary1.FindControl("chkbox_Brand")).Checked = false;
                ((CheckBox)BudgetingSummary1.FindControl("chkbox_Style")).Checked = false;

                break;
            case 5:
                var ViewSketch1 = LoadControl("Controls/ViewSketch.ascx");
                ((HiddenField)ViewSketch1.FindControl("hd_KeyNo_ViewSketch")).Value = GetKeyNumber();
                PlaceHolder_UC.Controls.Add(ViewSketch1);
                lbl_ViewSketch.Enabled = false;
                ViewSketch1.EnableViewState = false;
                ViewSketch1.ID = (PlaceHolder_UC.Controls.Count - 1).ToString();
                break;
            case 6:
                var Style_DetailsCtl = LoadControl("Controls/Style_Details.ascx");
                ((HiddenField)Style_DetailsCtl.FindControl("HKey_Number")).Value = RCB_KeyNumber.SelectedValue;
                PlaceHolder_UC.Controls.Add(Style_DetailsCtl);
                Style_DetailsCtl.EnableViewState = false;
                Style_DetailsCtl.ID = (PlaceHolder_UC.Controls.Count - 1).ToString();
                break;
            case 7:
                var TNAGraphCtl = LoadControl("Controls/TNAGraph.ascx");
                PlaceHolder_UC.Controls.Add(TNAGraphCtl);
                TNAGraphCtl.EnableViewState = false;
                TNAGraphCtl.ID = (PlaceHolder_UC.Controls.Count - 1).ToString();
                break;
        }

        PlaceHolder_UC.Focus();
    }


    public void ReBindDynamicControl(int ActiveLink)
    {
        PlaceHolder_UC.Controls.Clear();
        switch (ActiveLink)
        {
            case 1:
                //var StyleCostPrintctl = LoadControl("../StyleCostPrint.ascx");
                //HiddenField hr = (HiddenField)StyleCostPrintctl.FindControl("Key_Number");
                //HiddenField HeadData = (HiddenField)StyleCostPrintctl.FindControl("HeadData");
                //hr.Value = hd_KeyNumbers.Value;
                //HeadData.Value = "0";
                //PlaceHolder_UC.Controls.Add(StyleCostPrintctl);
                break;
            case 2:
                var StyleCostGraphPer1 = LoadControl("StyleCostGraphPer.ascx");
                PlaceHolder_UC.Controls.Add(StyleCostGraphPer1);
                break;
            case 3:
                var StyleCostPrintctl = LoadControl("StyleCostPrint.ascx");
                PlaceHolder_UC.Controls.Add(StyleCostPrintctl);
                break;
            case 4:
                var BudgetingSummary1 = LoadControl("BudgetingSummary.ascx");
                PlaceHolder_UC.Controls.Add(BudgetingSummary1);
                break;
            case 5:
                var ViewSketch1 = LoadControl("Controls/ViewSketch.ascx");
                PlaceHolder_UC.Controls.Add(ViewSketch1);
                break;
            case 6:
                var Style_DetailsCtl = LoadControl("Controls/Style_Details.ascx");
                PlaceHolder_UC.Controls.Add(Style_DetailsCtl);
                break;
        }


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
                if (((DataTable)ViewState["dt_Setting"]).Rows.Count > 0 && ViewState["dt_Setting"] != null)
                {
                    int days = 0;
                    if (((DataTable)ViewState["dt_Setting"]).Rows[0]["Is_PositiveUnshipped"].ToString() == "True")
                    {
                        dd_Unshipped.SelectedValue = "1";
                        days = Convert.ToInt32(((DataTable)ViewState["dt_Setting"]).Rows[0]["Unshipped_Days"]);
                    }
                    else
                    {
                        dd_Unshipped.SelectedValue = "0";
                        days = Convert.ToInt32("-" + (((DataTable)ViewState["dt_Setting"]).Rows[0]["Unshipped_Days"]).ToString());
                    }
                    txt_DateTo.Text = DateTime.Now.AddDays(days).ToString("dd-MMM-yyyy");
                    txt_UnshippedDays.Text = (((DataTable)ViewState["dt_Setting"]).Rows[0]["Unshipped_Days"]).ToString();
                }
                else
                {
                    txt_DateTo.Text = DateTime.Now.AddMonths(3).ToString("dd-MMM-yyyy");
                    TimeSpan ts = Convert.ToDateTime(txt_DateTo.Text) - DateTime.Now;
                    txt_UnshippedDays.Text = ts.Days.ToString();
                }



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
                txt_DateFrom.Text = "1-" + String.Format("{0:MMMM}", DateTime.Now.AddMonths(-1)) + "-" + DateTime.Now.Year;
                if (((DataTable)ViewState["dt_Setting"]).Rows.Count > 0 && ViewState["dt_Setting"] != null)
                {
                    int days = Convert.ToInt32(((DataTable)ViewState["dt_Setting"]).Rows[0]["Shipped_Days"]);
                    txt_DateTo.Text = Convert.ToDateTime(txt_DateFrom.Text).AddDays(days).ToString("dd-MMM-yyyy");
                }
                else
                {
                    txt_DateTo.Text = DateTime.Now.Day.ToString() + "-" + String.Format("{0:MMMM}", DateTime.Now) + "-" + DateTime.Now.Year;
                    TimeSpan ts = Convert.ToDateTime(txt_DateTo.Text) - Convert.ToDateTime(txt_DateFrom.Text);
                    txt_ShippedDays.Text = ts.Days.ToString();
                }
                ActiveLink = 4;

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

                if (Request.QueryString["ID"] != "3")
                {
                    ActiveLink = 4;
                    AddDynamicControl(ActiveLink);
                    ReActiveLink = 0;
                    lActiveLink = 1;
                }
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



        for (int i = 0; i < RCB_Buyer.Items.Count; i++)
        {
            if (((CheckBox)RCB_Buyer.Items[i].FindControl("cbxItem")).Checked == true)
            {
                SelectedBuyer = SelectedBuyer + RCB_Buyer.Items[i].Value + ",";
            }
        }

        SelectedBuyer = SelectedBuyer.TrimEnd(',');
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
            else
            {
                ViewState["StylePopopDt"] = dt;
                RadGrid_Popup.DataSource = dt;
                RadGrid_Popup.DataBind();
                PlaceHolder_UC.Controls.Clear();
                ModalPopupExtender1.Show();
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Style Not Found');", true);
        }
    }
    #endregion

    #region Rendering Method for Export
    public override void VerifyRenderingInServerForm(Control control)
    {
        return;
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

    #region GridView - Setting :Button Click Event & Bind Method  in Second Model Popup
    protected void btnSavet_DefaultBuyer_Click(object sender, EventArgs e)
    {
        try
        {
            string BuyerList = "";
            for (int i = 0; i < RadGrid_Settings.Items.Count; i++)
            {
                if (((CheckBox)RadGrid_Settings.Items[i].FindControl("chk_Row")).Checked == true)
                {
                    BuyerList = BuyerList + ((Label)RadGrid_Settings.Items[i].FindControl("lbl_ID")).Text + ",";
                }
            }
            BuyerList = BuyerList.TrimEnd(',');
            string str_qry = "";
            if (RadioBtn_Buyer.SelectedValue == "0")
            {
                str_qry = "if not exists (Select * from tbl_DefaultBuyers where User_ID='" + Session["UID"].ToString() + "') ";
                str_qry = str_qry + "BEGIN Insert into tbl_DefaultBuyers(User_ID,BuyerIDs,Shipped_Days,Unshipped_Days,Is_PositiveUnshipped) values('" + Session["UID"].ToString() + "','" + BuyerList + "','" + txt_ShippedDays.Text + "','" + txt_UnshippedDays.Text + "','" + dd_Unshipped.SelectedValue + "') END ";
                str_qry = str_qry + "ELSE BEGIN Update tbl_DefaultBuyers set BuyerIDs='" + BuyerList + "',Shipped_Days='" + txt_ShippedDays.Text + "',Unshipped_Days='" + txt_UnshippedDays.Text + "',Is_PositiveUnshipped='" + dd_Unshipped.SelectedValue + "'  Where User_ID='" + Session["UID"].ToString() + "' END ";

            }
            else
            {
                str_qry = "if not exists (Select * from tbl_DefaultBuyers where User_ID='" + Session["UID"].ToString() + "') ";
                str_qry = str_qry + "BEGIN Insert into tbl_DefaultBuyers(User_ID,MerchantIDs,Shipped_Days,Unshipped_Days,Is_PositiveUnshipped) values('" + Session["UID"].ToString() + "','" + BuyerList + "','" + txt_ShippedDays.Text + "','" + txt_UnshippedDays.Text + "','" + dd_Unshipped.SelectedValue + "') END ";
                str_qry = str_qry + "ELSE BEGIN Update tbl_DefaultBuyers set MerchantIDs='" + BuyerList + "',Shipped_Days='" + txt_ShippedDays.Text + "',Unshipped_Days='" + txt_UnshippedDays.Text + "',Is_PositiveUnshipped='" + dd_Unshipped.SelectedValue + "' Where User_ID='" + Session["UID"].ToString() + "' END ";
            }


            string BuyerListForGraph = "";
            for (int i = 0; i < RadGrid_GraphSetting.Items.Count; i++)
            {
                if (((CheckBox)RadGrid_GraphSetting.Items[i].FindControl("chk_Row")).Checked == true)
                {
                    BuyerListForGraph = BuyerListForGraph + ((Label)RadGrid_GraphSetting.Items[i].FindControl("lbl_ID")).Text + ",";
                }
            }
            BuyerListForGraph = BuyerListForGraph.TrimEnd(',');
            if (BuyerListForGraph != "")
            {
                str_qry = str_qry + "  Delete OL_FixedBuyerForGraph   ";

                str_qry = str_qry + " insert into  dbo.OL_FixedBuyerForGraph(UserID,BuyerID,CompCodeID)";
                str_qry = str_qry + " Select 0,item,0 from dbo.Split('" + BuyerListForGraph + "',',')";
            }


            int ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_qry);
            if (ret > 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured, Please Try Again.');", true);
            }
        }
        catch
        {
        }
    }

    public void BindSettingGrid()
    {
        try
        {
            if (RadioBtn_Buyer.SelectedValue == "0")
            {
                RadGrid_Settings.DataSource = dtBuyer;
                RadGrid_Settings.DataBind();
                foreach (GridHeaderItem headerItem in RadGrid_Settings.MasterTableView.GetItems(GridItemType.Header))
                {
                    ((Label)headerItem.FindControl("lbl_Header")).Text = "Buyer";
                }
            }
            else
            {
                RadGrid_Settings.DataSource = dtBuyer;
                RadGrid_Settings.DataBind();

                foreach (GridHeaderItem headerItem in RadGrid_Settings.MasterTableView.GetItems(GridItemType.Header))
                {
                    ((Label)headerItem.FindControl("lbl_Header")).Text = "Merchant";
                }
            }
            BindPermisesForGraph();

            BindGraphBuyer();
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, "Select BuyerIDs,MerchantIDs ,Shipped_Days,Unshipped_Days,Is_PositiveUnshipped from tbl_DefaultBuyers where User_ID='" + Session["UID"] + "'").Tables[0];
            ViewState["dt_Setting"] = dt;
            if (dt.Rows.Count > 0)
            {

                string[] str_BuyerList;
                if (RadioBtn_Buyer.SelectedValue == "0")
                    str_BuyerList = dt.Rows[0]["BuyerIDs"].ToString().Split(',');
                else
                    str_BuyerList = dt.Rows[0]["MerchantIDs"].ToString().Split(',');
                string u = "";
                for (int i = 0; i < RadGrid_Settings.Items.Count; i++)
                {
                    if (str_BuyerList.Contains(((Label)RadGrid_Settings.Items[i].FindControl("lbl_ID")).Text))
                    {
                        ((CheckBox)RadGrid_Settings.Items[i].FindControl("chk_Row")).Checked = true;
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
    }

    protected void ddl_PermisesForGraph_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindGraphBuyer();
    }

    public void BindGraphBuyer()
    {
        try
        {
            string str = "Select id ,Alias as 'Buyer' from  PTY_MT Where  id in (Select distinct Export_Order.Buyer_name  from Export_Order Inner Join ol_orderspecification on  Export_Order.Key_Number=ol_orderspecification.Key_Number ) Order By Alias asc";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            RadGrid_GraphSetting.DataSource = dt;
            RadGrid_GraphSetting.DataBind();

            DataTable dt2 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, "select * from OL_FixedBuyerForGraph  ").Tables[0];

            for (int i = 0; i < RadGrid_GraphSetting.Items.Count; i++)
            {
                Label lbl_ID = (Label)RadGrid_GraphSetting.Items[i].FindControl("lbl_ID");
                for (int j = 0; j < dt2.Rows.Count; j++)
                {
                    if (lbl_ID.Text == dt2.Rows[j]["BuyerID"].ToString())
                    {
                        CheckBox chk_Row = (CheckBox)RadGrid_GraphSetting.Items[i].FindControl("chk_Row");
                        chk_Row.Checked = true;
                    }
                }
            }

        }
        catch
        {
        }
    }


    public void BindPermisesForGraph()
    {
        try
        {
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, "Select id,PREMISES from PREMISES where Work_Online='Y'").Tables[0];
            ddl_PermisesForGraph.DataSource = dt;
            ddl_PermisesForGraph.DataTextField = "PREMISES";
            ddl_PermisesForGraph.DataValueField = "id";
            ddl_PermisesForGraph.DataBind();
        }
        catch
        {
        }
    }
    #endregion

    #region OCRView call from Here for active and non active
    protected void LnkPrintOCR_Click(object sender, EventArgs e)
    {
        if (RCB_ShippedStatus.SelectedValue == "0")
            Session["ProductionActive"] = 0;
        else
            Session["OCPrint"] = 1;
        ActiveLink = 4;
        ReActiveLink = 0;
        lActiveLink = 1;

        //********************************
        LnkPrintOCR.ForeColor = System.Drawing.Color.DarkGray;
        lbl_AllActivity.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        lbl_ViewCosting.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        lbl_ViewCostingSummary.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        lbl_ViewSketch.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");
        //lbl_StyleDetail.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0099CC");



    }
    #endregion

    protected void image_CloseSettings_Click(object sender, ImageClickEventArgs e)
    {
        BindPreStatus();
    }

    public void BindPreStatus()
    {
        try
        {
            RCB_Style.Text = "";
            BindBuyerComboBox();
            SelectedBuyer = Session["SelectedBuyer"].ToString();
            Session["SelectedBuyer"] = null;
            string BuyerName = "";
            string[] Buyer = SelectedBuyer.Split(',');
            for (int i = 0; i < RCB_Buyer.Items.Count; i++)
            {
                if (Buyer.Contains(RCB_Buyer.Items[i].Value))
                {
                    ((CheckBox)RCB_Buyer.Items[i].FindControl("cbxItem")).Checked = true;
                    BuyerName = BuyerName + RCB_Buyer.Items[i].Text + ",";
                }
            }
            BuyerName = BuyerName.TrimEnd();
            RCB_Buyer.Text = BuyerName;
            BindBrandCombobox();
            ActiveLink = 4;
            Session["Execute"] = "Yes";
            AddDynamicControl(ActiveLink);
            Session["Execute"] = "No";
        }
        catch
        {
        }
    }

    protected void RadGrid_Popup_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            Label lbl_is_Checked = (Label)e.Item.FindControl("lbl_is_Checked");
            CheckBox cb_Row = (CheckBox)e.Item.FindControl("cb_Row");
            if (lbl_is_Checked.Text == "1")
                cb_Row.Checked = true;

        }
    }
}