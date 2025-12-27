using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using Microsoft.ApplicationBlocks.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Collections;
using DataAccess;

public partial class ExportOrder_Controls_Order_Size_Break_Up_UC : System.Web.UI.UserControl
{
    BuyerOrder BuyerOrder1 = new BuyerOrder();
    public static string Key_Number { get; set; }
    public static string StyleId { get; set; }
    public static string StyleType { get; set; }
    #region Load Event and Bind Header
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                BtnMulUpdate.Attributes.Add("onclick", "return ConfirmOnDelete()");

                if (Session.Count == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire.Please Re-Login To View');", true);
                    return;
                }
                else
                {
                    Key_Number = Request.QueryString["KeyNo"].ToString();
                    StyleId = Request.QueryString["StyleId"].ToString();
                    StyleType = Request.QueryString["StyleType"].ToString();
                    // ViewState["keynumber"] = ((string[])Session["BSKQ"])[2];
                    BindGrid(Key_Number, StyleId, StyleType);
                    Buyer_OrderHeader.BindHeader(Key_Number, StyleId, StyleType);
                }

                string UserName = Session["LoginName"].ToString();
                GGWebService ggService = new GGWebService();
                DataTable dtt = new DataTable();
                dtt = ggService.GetPermissions("BUYERORDER SEARCH", UserName);
                DataView Permission = new DataView();
                Permission = dtt.DefaultView;
                Permission.RowFilter = "PermissionName = 'ADMINUPDATESIZEBREAKUP' ";
                if (Permission.Count > 0)
                {
                    lblPermission.Value = "1";
                }

            }
        }
        catch
        { }
    }
    #endregion

    #region Set Datatable Set fields
    public DataTable SetInitialRow()
    {
        ViewState["OrderSizeWise"] = "";
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("STYLENO", typeof(string)));
        dt.Columns.Add(new DataColumn("Style", typeof(string)));
        dt.Columns.Add(new DataColumn("EDP_Number", typeof(string)));
        dt.Columns.Add(new DataColumn("PONUMBER", typeof(string)));

        dt.Columns.Add(new DataColumn("Fabric", typeof(string)));
        dt.Columns.Add(new DataColumn("PrintName", typeof(string)));
        dt.Columns.Add(new DataColumn("ColorName", typeof(string)));
        dt.Columns.Add(new DataColumn("Quality", typeof(string)));
        dt.Columns.Add(new DataColumn("DESCRIPTION", typeof(string)));
        dt.Columns.Add(new DataColumn("Size_type", typeof(string)));
        dt.Columns.Add(new DataColumn("S1", typeof(string)));
        dt.Columns.Add(new DataColumn("S2", typeof(string)));
        dt.Columns.Add(new DataColumn("S3", typeof(string)));
        dt.Columns.Add(new DataColumn("S4", typeof(string)));
        dt.Columns.Add(new DataColumn("S5", typeof(string)));
        dt.Columns.Add(new DataColumn("S6", typeof(string)));
        dt.Columns.Add(new DataColumn("S7", typeof(string)));
        dt.Columns.Add(new DataColumn("S8", typeof(string)));
        dt.Columns.Add(new DataColumn("S9", typeof(string)));
        dt.Columns.Add(new DataColumn("S10", typeof(string)));
        dt.Columns.Add(new DataColumn("S11", typeof(string)));
        dt.Columns.Add(new DataColumn("S12", typeof(string)));
        dt.Columns.Add(new DataColumn("S13", typeof(string)));
        dt.Columns.Add(new DataColumn("S14", typeof(string)));
        dt.Columns.Add(new DataColumn("S15", typeof(string)));
        dt.Columns.Add(new DataColumn("QUANTITY", typeof(string)));
        dt.Columns.Add(new DataColumn("ID", typeof(string)));
        dt.Columns.Add(new DataColumn("AlreadySize", typeof(string)));

        dt.Rows.Add("STYLENO", "Style", "EDP Number", "PONUMBER", "Fabric", "/Print", "Color", "Quality", "DESCRIPTION", "Size Type", "S1", "S2", "S3", "S4", "S5", "S6", "S7", "S8", "S9", "S10", "S11", "S12", "S13", "S14", "S15", "Total Quantity", "", "AlreadySize");
        ViewState["OrderSizeWise"] = dt;
        return dt;

    }
    #endregion
    #region Bindgrid
    void BindGrid(string KeyNumberMain, string StyleId, string StyleType)
    {
        string str = string.Empty;

        str = "OL_SP_BindSizeBreakUp '" + KeyNumberMain + "','" + StyleId + "','" + StyleType + "'";

        DataTable dt = new DataTable();
        DataTable dtAll = SetInitialRow().Copy();
        dtAll = SetInitialRow();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            dtAll.ImportRow(dt.Rows[i]);
        }
        if (dtAll.Rows.Count > 0)
        {
            DataTable dtlab = (DataTable)ViewState["OrderSizeWise"];
            string ss = string.Empty;

            ss += " select * from SIZE_MA where id='" + dt.Rows[0]["ID"].ToString() + "'";
            dtlab = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, ss).Tables[0];
            dtAll.Rows[0]["S1"] = dtlab.Rows[0]["S1"].ToString();
            dtAll.Rows[0]["S1"] = dtlab.Rows[0]["S1"].ToString();
            dtAll.Rows[0]["S2"] = dtlab.Rows[0]["S2"].ToString();
            dtAll.Rows[0]["S3"] = dtlab.Rows[0]["S3"].ToString();
            dtAll.Rows[0]["S4"] = dtlab.Rows[0]["S4"].ToString();
            dtAll.Rows[0]["S5"] = dtlab.Rows[0]["S5"].ToString();
            dtAll.Rows[0]["S6"] = dtlab.Rows[0]["S6"].ToString();
            dtAll.Rows[0]["S7"] = dtlab.Rows[0]["S7"].ToString();
            dtAll.Rows[0]["S8"] = dtlab.Rows[0]["S8"].ToString();
            dtAll.Rows[0]["S9"] = dtlab.Rows[0]["S9"].ToString();
            dtAll.Rows[0]["S10"] = dtlab.Rows[0]["S10"].ToString();
            dtAll.Rows[0]["S11"] = dtlab.Rows[0]["S11"].ToString();
            dtAll.Rows[0]["S12"] = dtlab.Rows[0]["S12"].ToString();
            dtAll.Rows[0]["S13"] = dtlab.Rows[0]["S13"].ToString();
            dtAll.Rows[0]["S14"] = dtlab.Rows[0]["S14"].ToString();
            dtAll.Rows[0]["S15"] = dtlab.Rows[0]["S15"].ToString();

            Grd_Order_Size_Break_Up.DataSource = dtAll;
            ViewState["olddt"] = dtAll;
            Grd_Order_Size_Break_Up.DataBind();

            // Grd_Order_Size_Break_Up.ClientSettings.Scrolling.UseStaticHeaders .re.IsPinned = true;
        }
    }
    #endregion
    #region Bind Sizes
    string Size_id = string.Empty;
    void SetSize(String SizeID)
    {
        DataTable Dt = (DataTable)ViewState["olddt"];
        string str = "select  * from SIZE_MA where id='" + SizeID + "' ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        lbl_s1.Text = dt.Rows[0]["S1"].ToString();
        lbl_s2.Text = dt.Rows[0]["S2"].ToString();
        lbl_s3.Text = dt.Rows[0]["S3"].ToString();
        lbl_s4.Text = dt.Rows[0]["S4"].ToString();
        lbl_s5.Text = dt.Rows[0]["S5"].ToString();
        lbl_s6.Text = dt.Rows[0]["S6"].ToString();
        lbl_s7.Text = dt.Rows[0]["S7"].ToString();
        lbl_s8.Text = dt.Rows[0]["S8"].ToString();
        lbl_s9.Text = dt.Rows[0]["S9"].ToString();
        lbl_s10.Text = dt.Rows[0]["S10"].ToString();
        lbl_s11.Text = dt.Rows[0]["S11"].ToString();
        lbl_s12.Text = dt.Rows[0]["S12"].ToString();
        lbl_s13.Text = dt.Rows[0]["S13"].ToString();
        lbl_s14.Text = dt.Rows[0]["S14"].ToString();
        lbl_s15.Text = dt.Rows[0]["S15"].ToString();
        lbTotal.Text = "Total Quantity";
        Dt.Rows[0]["S1"] = dt.Rows[0]["S1"].ToString();
        Dt.Rows[0]["S2"] = dt.Rows[0]["S2"].ToString();
        Dt.Rows[0]["S3"] = dt.Rows[0]["S3"].ToString();
        Dt.Rows[0]["S4"] = dt.Rows[0]["S4"].ToString();
        Dt.Rows[0]["S5"] = dt.Rows[0]["S5"].ToString();
        Dt.Rows[0]["S6"] = dt.Rows[0]["S6"].ToString();
        Dt.Rows[0]["S7"] = dt.Rows[0]["S7"].ToString();
        Dt.Rows[0]["S8"] = dt.Rows[0]["S8"].ToString();
        Dt.Rows[0]["S9"] = dt.Rows[0]["S9"].ToString();
        Dt.Rows[0]["S10"] = dt.Rows[0]["S10"].ToString();
        Dt.Rows[0]["S11"] = dt.Rows[0]["S11"].ToString();
        Dt.Rows[0]["S12"] = dt.Rows[0]["S12"].ToString();
        Dt.Rows[0]["S13"] = dt.Rows[0]["S13"].ToString();
        Dt.Rows[0]["S14"] = dt.Rows[0]["S14"].ToString();
        Dt.Rows[0]["S15"] = dt.Rows[0]["S15"].ToString();

        //  Grd_Order_Size_Break_Up.DataSource = Dt;
        // Grd_Order_Size_Break_Up.DataBind();

    }
    #endregion
    #region Sizetypechange event
    protected void ddl_SizeType_Edit_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
    {
        RadComboBox rdcmbSize_Type = (RadComboBox)o;
        SetSize(rdcmbSize_Type.SelectedValue);
        visiblity();
        BindMaxPrice(ddl_SizeType_Edit.SelectedValue);
    }
    #endregion
    #region Calculate Size
    protected void btnCal_Click(object sender, EventArgs e)
    {
        Calculate();
    }
    #endregion
    public void Calculate()
    {
        try
        {
            int index = Convert.ToInt32(ViewState["rowindex"].ToString());
            ArrayList list = new ArrayList();
            int TotQty = 0;
            for (int i = 0; i < 15; i++)
            {
                TextBox txt = (TextBox)this.FindControl("txt_S" + (i + 1).ToString());
                TotQty += Convert.ToInt32(txt.Text != "" ? txt.Text : "0");
                if (txt.CssClass == "Display")
                    break;
                list.Add(int.Parse(txt.Text));
            }
            if (TotQty == Convert.ToInt32(lblTotalQty.Text))
            {
                return;
            }

            int minvalue = 0;
            for (int i = 0; i < list.Count; i++)
            {
                if (int.Parse(list[i].ToString()) != 0)
                {
                    minvalue = int.Parse(list[i].ToString());
                }
            }

            foreach (int min in list)
            {
                if (minvalue > min && min != 0)
                    minvalue = min;
            }
            ArrayList listratio = new ArrayList();
            int TotalRatio = 0;
            foreach (int listindex in list)
            {

                listratio.Add(listindex / minvalue);
                TotalRatio += (listindex / minvalue);


            }
            int FinalTotal = int.Parse(((Label)Grd_Order_Size_Break_Up.Items[index].FindControl("hin_Quantity")).Text);
            int TotalQty = 0, Qty = 0, lstQty = 0, ccount = 0;
            foreach (int listratioindex in listratio)
            {
                ccount++;
                Qty = listratioindex * (FinalTotal / TotalRatio);
                TotalQty += (Qty);
                ((TextBox)this.FindControl("txt_S" + (ccount).ToString())).Text = Qty.ToString();
                lstQty = FinalTotal - TotalQty;
            }


            //((TextBox)this.FindControl("txt_S" + (listratio.Count).ToString())).Text = (Qty + lstQty).ToString();

            if (int.Parse(((TextBox)this.FindControl("txt_S1")).Text) != 0 && int.Parse(((TextBox)this.FindControl("txt_S" + (listratio.Count).ToString())).Text) == 0)
            {
                int val = int.Parse(((TextBox)this.FindControl("txt_s1")).Text);
                txt_s1.Text = (val + Qty + lstQty).ToString();
            }
            else if (int.Parse(((TextBox)this.FindControl("txt_s2")).Text) != 0 && int.Parse(((TextBox)this.FindControl("txt_S" + (listratio.Count).ToString())).Text) == 0)
            {
                int val = int.Parse(((TextBox)this.FindControl("txt_s2")).Text);
                txt_s2.Text = (val + Qty + lstQty).ToString();

            }
            else if (int.Parse(((TextBox)this.FindControl("txt_s3")).Text) != 0 && int.Parse(((TextBox)this.FindControl("txt_S" + (listratio.Count).ToString())).Text) == 0)
            {
                int val = int.Parse(((TextBox)this.FindControl("txt_s3")).Text);
                txt_s3.Text = (val + Qty + lstQty).ToString();

            }
            else if (int.Parse(((TextBox)this.FindControl("txt_s4")).Text) != 0 && int.Parse(((TextBox)this.FindControl("txt_S" + (listratio.Count).ToString())).Text) == 0)
            {
                int val = int.Parse(((TextBox)this.FindControl("txt_s4")).Text);
                txt_s4.Text = (val + Qty + lstQty).ToString();

            }
            else if (int.Parse(((TextBox)this.FindControl("txt_s5")).Text) != 0 && int.Parse(((TextBox)this.FindControl("txt_S" + (listratio.Count).ToString())).Text) == 0)
            {
                int val = int.Parse(((TextBox)this.FindControl("txt_s5")).Text);
                txt_s5.Text = (val + Qty + lstQty).ToString();

            }
            else if (int.Parse(((TextBox)this.FindControl("txt_s5")).Text) != 0 && int.Parse(((TextBox)this.FindControl("txt_S" + (listratio.Count).ToString())).Text) == 0)
            {
                int val = int.Parse(((TextBox)this.FindControl("txt_s5")).Text);
                txt_s5.Text = (val + Qty + lstQty).ToString();

            }
            else if (int.Parse(((TextBox)this.FindControl("txt_s6")).Text) != 0 && int.Parse(((TextBox)this.FindControl("txt_S" + (listratio.Count).ToString())).Text) == 0)
            {
                int val = int.Parse(((TextBox)this.FindControl("txt_s6")).Text);
                txt_s6.Text = (val + Qty + lstQty).ToString();

            }
            else if (int.Parse(((TextBox)this.FindControl("txt_s7")).Text) != 0 && int.Parse(((TextBox)this.FindControl("txt_S" + (listratio.Count).ToString())).Text) == 0)
            {
                int val = int.Parse(((TextBox)this.FindControl("txt_s7")).Text);
                txt_s7.Text = (val + Qty + lstQty).ToString();

            }
            else if (int.Parse(((TextBox)this.FindControl("txt_s8")).Text) != 0 && int.Parse(((TextBox)this.FindControl("txt_S" + (listratio.Count).ToString())).Text) == 0)
            {
                int val = int.Parse(((TextBox)this.FindControl("txt_s8")).Text);
                txt_s8.Text = (val + Qty + lstQty).ToString();

            }
            else if (int.Parse(((TextBox)this.FindControl("txt_s9")).Text) != 0 && int.Parse(((TextBox)this.FindControl("txt_S" + (listratio.Count).ToString())).Text) == 0)
            {
                int val = int.Parse(((TextBox)this.FindControl("txt_s9")).Text);
                txt_s9.Text = (val + Qty + lstQty).ToString();

            }
            else if (int.Parse(((TextBox)this.FindControl("txt_s10")).Text) != 0 && int.Parse(((TextBox)this.FindControl("txt_S" + (listratio.Count).ToString())).Text) == 0)
            {
                int val = int.Parse(((TextBox)this.FindControl("txt_s10")).Text);
                txt_s10.Text = (val + Qty + lstQty).ToString();

            }
            else if (int.Parse(((TextBox)this.FindControl("txt_s11")).Text) != 0 && int.Parse(((TextBox)this.FindControl("txt_S" + (listratio.Count).ToString())).Text) == 0)
            {
                int val = int.Parse(((TextBox)this.FindControl("txt_s11")).Text);
                txt_s12.Text = (val + Qty + lstQty).ToString();

            }
            else if (int.Parse(((TextBox)this.FindControl("txt_s13")).Text) != 0 && int.Parse(((TextBox)this.FindControl("txt_S" + (listratio.Count).ToString())).Text) == 0)
            {
                int val = int.Parse(((TextBox)this.FindControl("txt_s13")).Text);
                txt_s13.Text = (val + Qty + lstQty).ToString();

            }
            else if (int.Parse(((TextBox)this.FindControl("txt_s14")).Text) != 0 && int.Parse(((TextBox)this.FindControl("txt_S" + (listratio.Count).ToString())).Text) == 0)
            {
                int val = int.Parse(((TextBox)this.FindControl("txt_s14")).Text);
                txt_s14.Text = (val + Qty + lstQty).ToString();

            }
            else if (int.Parse(((TextBox)this.FindControl("txt_s15")).Text) != 0 && int.Parse(((TextBox)this.FindControl("txt_S" + (listratio.Count).ToString())).Text) == 0)
            {
                int val = int.Parse(((TextBox)this.FindControl("txt_s15")).Text);
                txt_s15.Text = (val + Qty + lstQty).ToString();

            }
            if (int.Parse(((TextBox)this.FindControl("txt_S" + (listratio.Count).ToString())).Text) != 0)
            {
                ((TextBox)this.FindControl("txt_S" + (listratio.Count).ToString())).Text = (Qty + lstQty).ToString();
            }
            list.Clear();
            listratio.Clear();
        }
        catch { }
    }
    #region Nothing
    protected void btnCancel_Click(object sender, EventArgs e)
    { }
    #endregion

    #region Set Visibility of control
    void visiblity()
    {
        txt_s1.CssClass = "text_value show";
        txt_s2.CssClass = "text_value show";
        txt_s3.CssClass = "text_value show";
        txt_s4.CssClass = "text_value show";
        txt_s5.CssClass = "text_value show";
        txt_s6.CssClass = "text_value show";
        txt_s7.CssClass = "text_value show";
        txt_s8.CssClass = "text_value show";
        txt_s9.CssClass = "text_value show";
        txt_s10.CssClass = "text_value show";
        txt_s11.CssClass = "text_value show";
        txt_s12.CssClass = "text_value show";
        txt_s13.CssClass = "text_value show";
        txt_s14.CssClass = "text_value show";
        txt_s15.CssClass = "text_value show";

        Txt_P1.CssClass = "text_value show";
        Txt_P2.CssClass = "text_value show";
        Txt_P3.CssClass = "text_value show";
        Txt_P4.CssClass = "text_value show";
        Txt_P5.CssClass = "text_value show";
        Txt_P6.CssClass = "text_value show";
        Txt_P7.CssClass = "text_value show";
        Txt_P8.CssClass = "text_value show";
        Txt_P9.CssClass = "text_value show";
        Txt_P10.CssClass = "text_value show";
        Txt_P11.CssClass = "text_value show";
        Txt_P12.CssClass = "text_value show";
        Txt_P13.CssClass = "text_value show";
        Txt_P14.CssClass = "text_value show";
        Txt_P15.CssClass = "text_value show";

        lbTotal.CssClass = "labelTot show";
        s1.Attributes.Add("Class", "Label show");
        s2.Attributes.Add("Class", "Label show");
        s3.Attributes.Add("Class", "Label show");
        s4.Attributes.Add("Class", "Label show");
        s5.Attributes.Add("Class", "Label show");
        s6.Attributes.Add("Class", "Label show");
        s7.Attributes.Add("Class", "Label show");
        s8.Attributes.Add("Class", "Label show");
        s9.Attributes.Add("Class", "Label show");
        s10.Attributes.Add("Class", "Label show");
        s11.Attributes.Add("Class", "Label show");
        s12.Attributes.Add("Class", "Label show");
        s13.Attributes.Add("Class", "Label show");
        s14.Attributes.Add("Class", "Label show");
        s15.Attributes.Add("Class", "Label show");
        tdTotlal.Attributes.Add("Class", "Label show");
        t_s1.Attributes.Add("Class", "Label show");
        t_s2.Attributes.Add("Class", "Label show");
        t_s3.Attributes.Add("Class", "Label show");
        t_s4.Attributes.Add("Class", "Label show");
        t_s5.Attributes.Add("Class", "Label show");
        t_s6.Attributes.Add("Class", "Label show");
        t_s7.Attributes.Add("Class", "Label show");
        t_s8.Attributes.Add("Class", "Label show");
        t_s9.Attributes.Add("Class", "Label show");
        t_s10.Attributes.Add("Class", "Label show");
        t_s11.Attributes.Add("Class", "Label show");
        t_s12.Attributes.Add("Class", "Label show");
        t_s13.Attributes.Add("Class", "Label show");
        t_s14.Attributes.Add("Class", "Label show");
        t_s15.Attributes.Add("Class", "Label show");


        Txt_P1.CssClass = "show";
        Td1.Attributes.Add("Class", "show");
        Txt_P2.CssClass = "show";
        Td2.Attributes.Add("Class", "show");
        Txt_P3.CssClass = "show";
        Td3.Attributes.Add("Class", "show");
        Txt_P4.CssClass = "show";
        Td4.Attributes.Add("Class", "show");
        Txt_P5.CssClass = "show";
        Td5.Attributes.Add("Class", "show");
        Txt_P6.CssClass = "show";
        Td6.Attributes.Add("Class", "show");
        Txt_P7.CssClass = "show";
        Td7.Attributes.Add("Class", "show");
        Txt_P8.CssClass = "show";
        Td8.Attributes.Add("Class", "show");
        Txt_P9.CssClass = "show";
        Td9.Attributes.Add("Class", "show");
        Txt_P9.CssClass = "show";
        Td9.Attributes.Add("Class", "show");
        Txt_P10.CssClass = "show";
        Td10.Attributes.Add("Class", "show");
        Txt_P11.CssClass = "show";
        Td11.Attributes.Add("Class", "show");
        Txt_P12.CssClass = "show";
        Td12.Attributes.Add("Class", "show");
        Txt_P13.CssClass = "show";
        Td13.Attributes.Add("Class", "show");
        Txt_P14.CssClass = "show";
        Td14.Attributes.Add("Class", "show");
        Txt_P15.CssClass = "show";
        Td15.Attributes.Add("Class", "show");

        t_Total.Attributes.Add("Class", "labelTot show");
        if (lbl_s1.Text == "")
        {
            txt_s1.CssClass = "Display";
            txt_s1.Text = "0";
            s1.Attributes.Add("Class", "Display");
            t_s1.Attributes.Add("Class", "Display");
            Txt_P1.CssClass = "Display";
            Td1.Attributes.Add("Class", "Display");

        }
        if (lbl_s2.Text == "")
        {
            txt_s2.CssClass = "Display";
            txt_s2.Text = "0";
            s2.Attributes.Add("Class", "Display");
            t_s2.Attributes.Add("Class", "Display");
            Txt_P2.CssClass = "Display";
            Td2.Attributes.Add("Class", "Display");
        }
        if (lbl_s3.Text == "")
        {
            txt_s3.CssClass = "Display";
            txt_s3.Text = "0";
            s3.Attributes.Add("Class", "Display");
            t_s3.Attributes.Add("Class", "Display");
            Txt_P3.CssClass = "Display";
            Td3.Attributes.Add("Class", "Display");

        }
        if (lbl_s4.Text == "")
        {
            txt_s4.CssClass = "Display";
            txt_s4.Text = "0";
            s4.Attributes.Add("Class", "Display");
            t_s4.Attributes.Add("Class", "Display");
            Txt_P4.CssClass = "Display";
            Td4.Attributes.Add("Class", "Display");
        }
        if (lbl_s5.Text == "")
        {
            txt_s5.CssClass = "Display";
            txt_s5.Text = "0";
            s5.Attributes.Add("Class", "Display");
            t_s5.Attributes.Add("Class", "Display");
            Txt_P5.CssClass = "Display";
            Td5.Attributes.Add("Class", "Display");
        }
        if (lbl_s6.Text == "")
        {
            txt_s6.CssClass = "Display";
            txt_s6.Text = "0";
            s6.Attributes.Add("Class", "Display");
            t_s6.Attributes.Add("Class", "Display");
            Txt_P6.CssClass = "Display";
            Td6.Attributes.Add("Class", "Display");
        }
        if (lbl_s7.Text == "")
        {
            txt_s7.CssClass = "Display";
            txt_s7.Text = "0";
            s7.Attributes.Add("Class", "Display");
            t_s7.Attributes.Add("Class", "Display");
            Txt_P7.CssClass = "Display";
            Td7.Attributes.Add("Class", "Display");
        }
        if (lbl_s8.Text == "")
        {
            txt_s8.CssClass = "Display";
            txt_s8.Text = "0";
            s8.Attributes.Add("Class", "Display");
            t_s8.Attributes.Add("Class", "Display");
            Txt_P8.CssClass = "Display";
            Td8.Attributes.Add("Class", "Display");

        }
        if (lbl_s9.Text == "")
        {
            txt_s9.CssClass = "Display";
            txt_s9.Text = "0";
            s9.Attributes.Add("Class", "Display");
            t_s9.Attributes.Add("Class", "Display");
            Txt_P9.CssClass = "Display";
            Td9.Attributes.Add("Class", "Display");
        }
        if (lbl_s10.Text == "")
        {
            txt_s10.CssClass = "Display";
            txt_s10.Text = "0";
            s10.Attributes.Add("Class", "Display");
            t_s10.Attributes.Add("Class", "Display");
            Txt_P10.CssClass = "Display";
            Td10.Attributes.Add("Class", "Display");
        }
        if (lbl_s11.Text == "")
        {
            txt_s11.CssClass = "Display";
            txt_s11.Text = "0";
            s11.Attributes.Add("Class", "Display");
            t_s11.Attributes.Add("Class", "Display");
            Txt_P11.CssClass = "Display";
            Td11.Attributes.Add("Class", "Display");
        }
        if (lbl_s12.Text == "")
        {
            txt_s12.CssClass = "Display";
            txt_s12.Text = "0";
            s12.Attributes.Add("Class", "Display");
            t_s12.Attributes.Add("Class", "Display");
            Txt_P12.CssClass = "Display";
            Td12.Attributes.Add("Class", "Display");
        }
        if (lbl_s13.Text == "")
        {
            txt_s13.CssClass = "Display";
            txt_s13.Text = "0";
            s13.Attributes.Add("Class", "Display");
            t_s13.Attributes.Add("Class", "Display");
            Txt_P13.CssClass = "Display";
            Td13.Attributes.Add("Class", "Display");
        }
        if (lbl_s14.Text == "")
        {
            txt_s14.CssClass = "Display";
            txt_s14.Text = "0";
            s14.Attributes.Add("Class", "Display");
            t_s14.Attributes.Add("Class", "Display");
            Txt_P14.CssClass = "Display";
            Td14.Attributes.Add("Class", "Display");
        }
        if (lbl_s15.Text == "")
        {
            txt_s15.CssClass = "Display";
            txt_s15.Text = "0";
            s15.Attributes.Add("Class", "Display");
            t_s15.Attributes.Add("Class", "Display");
            Txt_P15.CssClass = "Display";
            Td15.Attributes.Add("Class", "Display");
        }
    }
    #endregion

    #region Click Event Of Grid itemcommand
    protected void Grd_Order_Size_Break_Up_ItemCommand(object source, GridCommandEventArgs e)
    {
        try
        {
            GridDataItem item = (GridDataItem)e.Item;

            HiddenField h_id = (HiddenField)item.FindControl("hin_sizeId");
            HiddenField HAlreadySize = (HiddenField)item.FindControl("HAlreadySize");
            string AlreadySize = HAlreadySize.Value;
            if (AlreadySize != "0")
            {
                ddl_SizeType_Edit.Enabled = false;
            }

            Size_id = h_id.Value;
            ViewState["rowindex"] = item.ItemIndex;
            int index = Convert.ToInt32(ViewState["rowindex"].ToString());
            if (index > 0)
            {
                txt_s1.Attributes.Add("onkeyup", "Validation('" + index + "','" + txt_s1.ClientID + "')");
                txt_s2.Attributes.Add("onkeyup", "Validation('" + index + "','" + txt_s2.ClientID + "')");
                txt_s3.Attributes.Add("onkeyup", "Validation('" + index + "','" + txt_s3.ClientID + "')");
                txt_s4.Attributes.Add("onkeyup", "Validation('" + index + "','" + txt_s4.ClientID + "')");
                txt_s5.Attributes.Add("onkeyup", "Validation('" + index + "','" + txt_s5.ClientID + "')");
                txt_s6.Attributes.Add("onkeyup", "Validation('" + index + "','" + txt_s6.ClientID + "')");
                txt_s7.Attributes.Add("onkeyup", "Validation('" + index + "','" + txt_s7.ClientID + "')");
                txt_s8.Attributes.Add("onkeyup", "Validation('" + index + "','" + txt_s8.ClientID + "')");
                txt_s9.Attributes.Add("onkeyup", "Validation('" + index + "','" + txt_s9.ClientID + "')");
                txt_s10.Attributes.Add("onkeyup", "Validation('" + index + "','" + txt_s10.ClientID + "')");
                txt_s11.Attributes.Add("onkeyup", "Validation('" + index + "','" + txt_s11.ClientID + "')");
                txt_s12.Attributes.Add("onkeyup", "Validation('" + index + "','" + txt_s12.ClientID + "')");
                txt_s13.Attributes.Add("onkeyup", "Validation('" + index + "','" + txt_s13.ClientID + "')");
                txt_s14.Attributes.Add("onkeyup", "Validation('" + index + "','" + txt_s14.ClientID + "')");
                txt_s15.Attributes.Add("onkeyup", "Validation('" + index + "','" + txt_s15.ClientID + "')");

                pnl_Size_Breakup.CssClass = "Pnl_Show";

                lblEdpNumber.Text = ((Label)e.Item.FindControl("ddl_EdpNumber")).Text;
                lblTotalQty.Text = ((HiddenField)e.Item.FindControl("hin_Quantityval")).Value;

                string str = "select  * from SIZE_MA Order BY S1 ";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                ddl_SizeType_Edit.DataSource = dt;
                ViewState["dropsize"] = dt;
                ddl_SizeType_Edit.DataTextField = "size_type";
                ddl_SizeType_Edit.DataValueField = "id";
                ddl_SizeType_Edit.DataBind();
                ddl_SizeType_Edit.SelectedValue = Size_id;

                SetSize(ddl_SizeType_Edit.SelectedValue);

                str = " Select P.edpNo ";
                str += " ,P.S1-isnull(R.S1,0) S1 ";
                str += " ,P.S2-isnull(R.S2,0) S2 ";
                str += " ,P.S3-isnull(R.S3,0) S3 ";
                str += " ,P.S4-isnull(R.S4,0) S4 ";
                str += " ,P.S5-isnull(R.S5,0) S5 ";
                str += " ,P.S6-isnull(R.S6,0) S6 ";
                str += " ,P.S7-isnull(R.S7,0) S7 ";
                str += " ,P.S8-isnull(R.S8,0) S8 ";
                str += " ,P.S9-isnull(R.S9,0) S9 ";
                str += " ,P.S10-isnull(R.S10,0) S10 ";
                str += " ,P.S11-isnull(R.S11,0) S11 ";
                str += " ,P.S12-isnull(R.S12,0) S12 ";
                str += " ,P.S13-isnull(R.S13,0) S13 ";
                str += " ,P.S14-isnull(R.S14,0) S14 ";
                str += " ,P.S15-isnull(R.S15,0) S15 ";
                str += " from  ";
                str += " (  ";
                str += "  Select edpNo,sum(S1) S1,sum(S2) S2 ,sum(S3) S3 ,sum(S4) S4 ,sum(S5) S5 ,sum(S6) S6 ,sum(S7) S7 ,sum(S8) S8  ";
                str += "  ,sum(S9) S9 ,sum(S10) S10 ,sum(S11) S11 ,sum(S12) S12 ,sum(S13) S13,sum(S14) S14,sum(S15) S15	  ";
                str += "  from Production where edpNo = '" + lblEdpNumber.Text + "' and poProcessType = 2  ";
                str += "  Group By edpNo  ";
                str += " ) P  ";
                str += " Left join  ";
                str += " (  ";
                str += "  Select edpNo,sum(S1) S1,sum(S2) S2 ,sum(S3) S3 ,sum(S4) S4 ,sum(S5) S5 ,sum(S6) S6 ,sum(S7) S7 ,sum(S8) S8  ";
                str += " ,sum(S9) S9 ,sum(S10) S10 ,sum(S11) S11 ,sum(S12) S12 ,sum(S13) S13,sum(S14) S14,sum(S15) S15  ";
                str += " from Production where edpNo = '" + lblEdpNumber.Text + "' and poProcessType in (34,36)  ";
                str += " 	Group By edpNo  ";
                str += " ) R on P.edpNo = R.edpNo  ";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

                lblProdCheck.Value = "0";
                foreach (DataRow row in dt.Rows)
                {
                    lblProdCheck.Value = "1";
                    //txt_s1.ToolTip = row["s1"].ToString();
                    //txt_s2.ToolTip = row["s2"].ToString();
                    //txt_s3.ToolTip = row["s3"].ToString();
                    //txt_s4.ToolTip = row["s4"].ToString();
                    //txt_s5.ToolTip = row["s5"].ToString();
                    //txt_s6.ToolTip = row["s6"].ToString();
                    //txt_s7.ToolTip = row["s7"].ToString();
                    //txt_s8.ToolTip = row["s8"].ToString();
                    //txt_s9.ToolTip = row["s9"].ToString();
                    //txt_s10.ToolTip = row["s10"].ToString();
                    //txt_s11.ToolTip = row["s11"].ToString();
                    //txt_s12.ToolTip = row["s12"].ToString();
                    //txt_s13.ToolTip = row["s13"].ToString();
                    //txt_s14.ToolTip = row["s14"].ToString();
                    //txt_s15.ToolTip = row["s15"].ToString();
                }

                txt_s1.Text = ((Label)e.Item.FindControl("lbl_S1")).Text;
                if (txt_s1.Text != "" && txt_s1.Text != "0")
                    Txt_P1.Enabled = true;
                else
                    Txt_P1.Enabled = false;
                txt_s2.Text = ((Label)e.Item.FindControl("lbl_S2")).Text;
                if (txt_s2.Text != "" && txt_s2.Text != "0")
                    Txt_P2.Enabled = true;
                else
                    Txt_P2.Enabled = false;
                txt_s3.Text = ((Label)e.Item.FindControl("lbl_S3")).Text;
                if (txt_s3.Text != "" && txt_s3.Text != "0")
                    Txt_P3.Enabled = true;
                else
                    Txt_P3.Enabled = false;
                txt_s4.Text = ((Label)e.Item.FindControl("lbl_S4")).Text;
                if (txt_s4.Text != "" && txt_s4.Text != "0")
                    Txt_P4.Enabled = true;
                else
                    Txt_P4.Enabled = false;
                txt_s5.Text = ((Label)e.Item.FindControl("lbl_S5")).Text;
                if (txt_s5.Text != "" && txt_s5.Text != "0")
                    Txt_P5.Enabled = true;
                else
                    Txt_P5.Enabled = false;
                txt_s6.Text = ((Label)e.Item.FindControl("lbl_S6")).Text;
                if (txt_s6.Text != "" && txt_s6.Text != "0")
                    Txt_P6.Enabled = true;
                else
                    Txt_P6.Enabled = false;
                txt_s7.Text = ((Label)e.Item.FindControl("lbl_S7")).Text;
                if (txt_s7.Text != "" && txt_s7.Text != "0")
                    Txt_P7.Enabled = true;
                else
                    Txt_P7.Enabled = false;
                txt_s8.Text = ((Label)e.Item.FindControl("lbl_S8")).Text;
                if (txt_s8.Text != "" && txt_s8.Text != "0")
                    Txt_P8.Enabled = true;
                else
                    Txt_P8.Enabled = false;
                txt_s9.Text = ((Label)e.Item.FindControl("lbl_S9")).Text;
                if (txt_s9.Text != "" && txt_s9.Text != "0")
                    Txt_P9.Enabled = true;
                else
                    Txt_P9.Enabled = false;
                txt_s10.Text = ((Label)e.Item.FindControl("lbl_S10")).Text;
                if (txt_s10.Text != "" && txt_s10.Text != "0")
                    Txt_P10.Enabled = true;
                else
                    Txt_P10.Enabled = false;
                txt_s11.Text = ((Label)e.Item.FindControl("lbl_S11")).Text;
                if (txt_s11.Text != "" && txt_s11.Text != "0")
                    Txt_P11.Enabled = true;
                else
                    Txt_P11.Enabled = false;

                txt_s12.Text = ((Label)e.Item.FindControl("lbl_S12")).Text;
                if (txt_s12.Text != "" && txt_s12.Text != "0")
                    Txt_P12.Enabled = true;
                else
                    Txt_P12.Enabled = false;

                txt_s13.Text = ((Label)e.Item.FindControl("lbl_S13")).Text;
                if (txt_s13.Text != "" && txt_s13.Text != "0")
                    Txt_P13.Enabled = true;
                else
                    Txt_P13.Enabled = false;
                txt_s14.Text = ((Label)e.Item.FindControl("lbl_S14")).Text;
                if (txt_s14.Text != "" && txt_s14.Text != "0")
                    Txt_P14.Enabled = true;
                else
                    Txt_P14.Enabled = false;
                txt_s15.Text = ((Label)e.Item.FindControl("lbl_S15")).Text;
                if (txt_s15.Text != "" && txt_s15.Text != "0")
                    Txt_P15.Enabled = true;
                else
                    Txt_P15.Enabled = false;

                lb_TotalVal.Text = ((HiddenField)e.Item.FindControl("hin_Quantityval")).Value;
                ViewState["Size_id"] = Size_id;
                ViewState["txt_s1"] = txt_s1.Text;
                ViewState["txt_s2"] = txt_s2.Text;
                ViewState["txt_s3"] = txt_s3.Text;
                ViewState["txt_s4"] = txt_s4.Text;
                ViewState["txt_s5"] = txt_s5.Text;
                ViewState["txt_s6"] = txt_s6.Text;
                ViewState["txt_s7"] = txt_s7.Text;
                ViewState["txt_s8"] = txt_s8.Text;
                ViewState["txt_s9"] = txt_s9.Text;
                ViewState["txt_s10"] = txt_s10.Text;
                ViewState["txt_s11"] = txt_s11.Text;
                ViewState["txt_s12"] = txt_s12.Text;
                ViewState["txt_s13"] = txt_s13.Text;
                ViewState["txt_s14"] = txt_s14.Text;
                ViewState["txt_s15"] = txt_s15.Text;

                if (CheckCuttingDocValidation() == true)
                {
                    BtnMulUpdate.Visible = false;
                    btncal.Visible = false;
                }
                //Bind Prince & Hide show Update button based on shipped status

                BindPrice(lblEdpNumber.Text, ddl_SizeType_Edit.SelectedValue);
                BindMaxPrice(ddl_SizeType_Edit.SelectedValue);
                visiblity();
                Boolean checkBOMPremises = BuyerOrder1.CheckOtherPagePremises(ViewState["keynumber"].ToString(), Session["CookieConnection"].ToString());

                if (BuyerOrder1.KeyNoStatus("", lblEdpNumber.Text.Trim()) == true)
                {
                    BtnMulUpdate.Visible = false;
                    btncal.Visible = false;
                    BtnReset.Visible = false;
                    DisableAllcontrol(0);
                }
                else
                {
                    if (checkBOMPremises == true && BtnMulUpdate.Visible != false)
                    {
                        if (CheckCuttingDocValidation() == true)
                        {
                            BtnMulUpdate.Visible = false;
                            btncal.Visible = false;
                            BtnReset.Visible = false;
                            DisableAllcontrol(0);
                        }
                        else
                        {
                            BtnMulUpdate.Visible = true;
                            btncal.Visible = true;
                            BtnReset.Visible = true;
                            DisableAllcontrol(1);
                        }
                    }
                    else
                    {
                        BtnMulUpdate.Visible = false;
                        btncal.Visible = false;
                        BtnReset.Visible = false;
                        DisableAllcontrol(0);
                    }
                }

            }
            else
            {
                pnl_Size_Breakup.CssClass = "Pnl";
            }
        }
        catch
        { }

        Grd_Order_Size_Break_Up.Height = 200;
    }
    #endregion

    #region Update and save record
    protected void BtnMulUpdate_Click(object sender, EventArgs e)
    {

        try
        {
            for (int i = 0; i < 15; i++)
            {
                TextBox txtBox = (TextBox)this.FindControl("txt_s" + (i + 1).ToString());
                txtBox.Text = txtBox.Text != "" ? txtBox.Text : "0";
            }

            //string str = " Select P.edpNo ";
            //str += " isnull(P.S1,0) -isnull(R.S1,0) + ";
            //str += " isnull(P.S2,0) -isnull(R.S2,0) + ";
            //str += " isnull(P.S3,0) -isnull(R.S3,0) + ";
            //str += " isnull(P.S4,0) -isnull(R.S4,0) + ";
            //str += " isnull(P.S5,0) -isnull(R.S5,0) + ";
            //str += " isnull(P.S6,0) -isnull(R.S6,0) + ";
            //str += " isnull(P.S7,0) -isnull(R.S7,0) + ";
            //str += " isnull(P.S8,0) -isnull(R.S8,0) + ";
            //str += " isnull(P.S9,0) -isnull(R.S9,0) + ";
            //str += " isnull(P.S10,0) -isnull(R.S10,0) + ";
            //str += " isnull(P.S11,0) -isnull(R.S11,0) + ";
            //str += " isnull(P.S12,0) -isnull(R.S12,0) + ";
            //str += " isnull(P.S13,0) -isnull(R.S13,0) + ";
            //str += " isnull(P.S14,0) -isnull(R.S14,0) + ";
            //str += " isnull(P.S15,0) -isnull(R.S15,0) Qty ";
            //str += " from  ";
            //str += " (  ";
            //str += "  Select edpNo,sum(S1) S1,sum(S2) S2 ,sum(S3) S3 ,sum(S4) S4 ,sum(S5) S5 ,sum(S6) S6 ,sum(S7) S7 ,sum(S8) S8  ";
            //str += "  ,sum(S9) S9 ,sum(S10) S10 ,sum(S11) S11 ,sum(S12) S12 ,sum(S13) S13,sum(S14) S14,sum(S15) S15	  ";
            //str += "  from Production where edpNo = '" + lblEdpNumber.Text + "' and poProcessType = 2  ";
            //str += "  Group By edpNo  ";
            //str += " ) P  ";
            //str += " Left join  ";
            //str += " (  ";
            //str += "  Select edpNo,sum(S1) S1,sum(S2) S2 ,sum(S3) S3 ,sum(S4) S4 ,sum(S5) S5 ,sum(S6) S6 ,sum(S7) S7 ,sum(S8) S8  ";
            //str += " ,sum(S9) S9 ,sum(S10) S10 ,sum(S11) S11 ,sum(S12) S12 ,sum(S13) S13,sum(S14) S14,sum(S15) S15  ";
            //str += " from Production where edpNo = '" + lblEdpNumber.Text + "' and poProcessType in (34,36)  ";
            //str += " 	Group By edpNo  ";
            //str += " ) R on P.edpNo = R.edpNo  ";
            //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            //int DocQty = 0;
            //foreach (DataRow row in dt.Rows)
            //{
            //    DocQty = Convert.ToInt32(row["Qty"].ToString());
            //}
            lblError.Text = "";
            string str = "  Select sum(S1) S1,sum(S2) S2,sum(S3) S3,sum(S4) S4,sum(S5) S5,sum(S6) S6,sum(S7) S7,sum(S8) S8,sum(S9) S9,sum(S10) S10";
            str += "   ,sum(S11) S11,sum(S12) S12,sum(S13) S13,sum(S14) S14,sum(S15) S15 from Production where EdpNo = '" + lblEdpNumber.Text + "' and poProcessType = 2 ";

            
            if (lblPermission.Value != "1")
            {
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                foreach (DataRow row in dt.Rows)
                {
                    for (int i = 1; i <= 15; i++)
                    {
                        TextBox txtBox = (TextBox)this.FindControl("txt_s" + (i).ToString());
                        Label lblHead = (Label)this.FindControl("lbl_s" + (i).ToString());

                        if (CommonModule.ConvertStringToInt(txtBox.Text) < CommonModule.ConvertStringToInt(row["S" + i.ToString()].ToString()))
                        {
                            lblError.Text = "Qty Can't less than Docket Qty " + row["S" + i.ToString()].ToString() + " In Size " + lblHead.Text + ".";
                            //  ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Qty Can't less than Docket Qty " + row["S" + i.ToString()].ToString() + " In Size " + lblHead.Text + ".');", true);
                            return;
                        }
                    }
                }
            }

            str = " Sp_SizeTypeCheck '" + lblEdpNumber.Text + "'," + ddl_SizeType_Edit.SelectedValue + " ";
            str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

            if (str == "0")
            {
                Calculate();

                int index = Convert.ToInt32(ViewState["rowindex"].ToString());
                Label hin_Quantityval = (Label)Grd_Order_Size_Break_Up.Items[index].FindControl("hin_Quantity");
                SqlParameter[] param = new SqlParameter[19];
                param[0] = new SqlParameter("@edp_number", SqlDbType.VarChar);
                param[0].Value = lblEdpNumber.Text;

                param[1] = new SqlParameter("@size_type", SqlDbType.VarChar);
                param[1].Value = ddl_SizeType_Edit.SelectedValue;

                param[2] = new SqlParameter("@s1", SqlDbType.Int);
                param[2].Value = txt_s1.Text != "" ? txt_s1.Text : "0";

                param[3] = new SqlParameter("@s2", SqlDbType.Int);
                param[3].Value = txt_s2.Text != "" ? txt_s2.Text : "0";

                param[4] = new SqlParameter("@s3", SqlDbType.Int);
                param[4].Value = txt_s3.Text != "" ? txt_s3.Text : "0";

                param[5] = new SqlParameter("@s4", SqlDbType.Int);
                param[5].Value = txt_s4.Text != "" ? txt_s4.Text : "0";

                param[6] = new SqlParameter("@s5", SqlDbType.Int);
                param[6].Value = txt_s5.Text != "" ? txt_s5.Text : "0";

                param[7] = new SqlParameter("@s6", SqlDbType.Int);
                param[7].Value = txt_s6.Text != "" ? txt_s6.Text : "0";

                param[8] = new SqlParameter("@s7", SqlDbType.Int);
                param[8].Value = txt_s7.Text != "" ? txt_s7.Text : "0";

                param[9] = new SqlParameter("@s8", SqlDbType.Int);
                param[9].Value = txt_s8.Text != "" ? txt_s8.Text : "0";

                param[10] = new SqlParameter("@s9", SqlDbType.Int);
                param[10].Value = txt_s9.Text != "" ? txt_s9.Text : "0";

                param[11] = new SqlParameter("@s10", SqlDbType.Int);
                param[11].Value = txt_s10.Text != "" ? txt_s10.Text : "0";

                param[12] = new SqlParameter("@s11", SqlDbType.Int);
                param[12].Value = txt_s11.Text != "" ? txt_s11.Text : "0";

                param[13] = new SqlParameter("@s12", SqlDbType.Int);
                param[13].Value = txt_s12.Text != "" ? txt_s12.Text : "0";

                param[14] = new SqlParameter("@s13", SqlDbType.Int);
                param[14].Value = txt_s13.Text != "" ? txt_s13.Text : "0";

                param[15] = new SqlParameter("@s14", SqlDbType.Int);
                param[15].Value = txt_s14.Text != "" ? txt_s14.Text : "0";

                param[16] = new SqlParameter("@s15", SqlDbType.Int);
                param[16].Value = txt_s15.Text != "" ? txt_s15.Text : "0";

                param[17] = new SqlParameter("@UserName", SqlDbType.VarChar);
                param[17].Value = Session["LoginName"].ToString();

                param[18] = new SqlParameter("@ComputerName", SqlDbType.VarChar);
                param[18].Value = Session["CookieConnection"].ToString() + "-" + HttpContext.Current.Request.UserHostAddress;


                int total = int.Parse(txt_s1.Text) + int.Parse(txt_s2.Text) + int.Parse(txt_s3.Text) + int.Parse(txt_s4.Text) + int.Parse(txt_s5.Text) + int.Parse(txt_s6.Text) + int.Parse(txt_s7.Text) + int.Parse(txt_s8.Text) + int.Parse(txt_s9.Text) + int.Parse(txt_s10.Text) + int.Parse(txt_s11.Text) + int.Parse(txt_s12.Text) + int.Parse(txt_s13.Text) + int.Parse(txt_s14.Text) + int.Parse(txt_s15.Text);
                if (total > int.Parse(hin_Quantityval.Text))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Enter Quantity Can Not Be More Than Total Quantity.');", true);
                    BindGrid(Request.QueryString["KeyNo"].ToString(), Request.QueryString["StyleId"].ToString(), Request.QueryString["StyleType"].ToString());
                }
                else
                {
                    int res = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Update_STYLE_SIZE_DELIVERY", param);
                    SubmitPriceDetails();
                    if (res > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Updated Successfully.');", true);
                        BindGrid(Request.QueryString["KeyNo"].ToString(), Request.QueryString["StyleId"].ToString(), Request.QueryString["StyleType"].ToString());
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Error Occured During Updating Size.Please Try Again');", true);
                        return;
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Size ratio not matched');", true);
                return;
            }
        }
        catch
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Error Occured During Updating Size.Please Try Again');", true);
            return;
        }
    }
    #endregion

    #region Change Header Back and Forecolor at itemdatabound
    protected void Grd_Order_Size_Break_Up_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            Label LblPONo = (Label)e.Item.FindControl("LblPONo");
            HiddenField HFabric = (HiddenField)e.Item.FindControl("HFabric");
            HiddenField HPrint = (HiddenField)e.Item.FindControl("HPrint");
            HiddenField HColor = (HiddenField)e.Item.FindControl("HColor");
            HiddenField HQuality = (HiddenField)e.Item.FindControl("HQuality");
            HiddenField Hdesc = (HiddenField)e.Item.FindControl("Hdesc");

            if (e.Item.ItemIndex == 0)
            {
                e.Item.CssClass = "Newcss";
                //  e.Item.BackColor = System.Drawing.ColorTranslator.FromHtml("#c4c0c0");
                // e.Item.ForeColor = System.Drawing.Color.White;

            }
            LblPONo.ToolTip = "Fabric - " + HFabric.Value + "  |  " + "Print - " + HPrint.Value + "  |  " + "Color - " + HColor.Value + "  |  " + "Quality - " + HQuality.Value + "  |  " + "Desc - " + Hdesc.Value;

        }
        if (e.Item is GridHeaderItem)
        {
            if (e.Item.ItemIndex == 0)
            {
            }

        }
    }
    #endregion
    #region PriceDetail entry and Update
    public void SubmitPriceDetails()
    {
        try
        {
            int res = 0;
            for (int i = 1; i <= 15; i++)
            {
                string AllSizes = "";
                TextBox txtBox = (TextBox)this.FindControl("Txt_P" + i.ToString());
                Label lbl_s1 = (Label)this.FindControl("lbl_s" + i.ToString());


                if (txtBox.Text.Trim().ToUpper() != "")
                {
                    SqlParameter[] param = new SqlParameter[4];
                    param[0] = new SqlParameter("@edp_number", SqlDbType.VarChar);
                    param[0].Value = lblEdpNumber.Text;

                    param[1] = new SqlParameter("@size_type", SqlDbType.VarChar);
                    param[1].Value = ddl_SizeType_Edit.SelectedValue;

                    param[2] = new SqlParameter("@SizeNo", SqlDbType.NVarChar);
                    param[2].Value = lbl_s1.Text;

                    param[3] = new SqlParameter("@Price", SqlDbType.Decimal);
                    param[3].Value = Convert.ToDecimal(txtBox.Text);

                    res = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "OL_SP_PriceEntry", param);
                }
            }

        }
        catch
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "alert('Error Occured During Price entry.Please Try Again');", true);
            return;
        }
    }
    #endregion

    #region Rebind Price TextBoxes
    public void BindPrice(string EDPNo, string sizetypeID)
    {
        try
        {
            string str = "select  * from OL_EDPWiseSizePrice where  EDP_Number='" + EDPNo + "' and SizeType_ID='" + sizetypeID + "' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            DataView dv = dt.DefaultView;

            if (dt.Rows.Count > 0)
            {

                for (int i = 0; i < 15; i++)
                {
                    dv.RowFilter = "Size_No = '" + ((Label)this.FindControl("lbl_s" + (i + 1).ToString())).Text + "'";

                    TextBox txtBox = (TextBox)this.FindControl("Txt_P" + (i + 1).ToString());
                    txtBox.Text = "";
                    try
                    {
                        txtBox.Text = dv[0]["Price"].ToString();


                    }
                    catch { }
                }

            }
            else
            {
                SetBlankPrice();
            }
        }
        catch { }
    }
    #endregion
    #region ResetAllcontrol
    protected void BtnReset_Click(object sender, EventArgs e)
    {
        try
        {
            ddl_SizeType_Edit.SelectedValue = ViewState["Size_id"].ToString();

            txt_s1.Text = ViewState["txt_s1"].ToString();
            txt_s2.Text = ViewState["txt_s2"].ToString();
            txt_s3.Text = ViewState["txt_s3"].ToString();
            txt_s4.Text = ViewState["txt_s4"].ToString();
            txt_s5.Text = ViewState["txt_s5"].ToString();
            txt_s6.Text = ViewState["txt_s5"].ToString();
            txt_s7.Text = ViewState["txt_s5"].ToString();
            txt_s8.Text = ViewState["txt_s5"].ToString();
            txt_s9.Text = ViewState["txt_s5"].ToString();
            txt_s10.Text = ViewState["txt_s5"].ToString();
            txt_s11.Text = ViewState["txt_s5"].ToString();
            txt_s12.Text = ViewState["txt_s5"].ToString();
            txt_s13.Text = ViewState["txt_s5"].ToString();
            txt_s14.Text = ViewState["txt_s5"].ToString();
            txt_s15.Text = ViewState["txt_s5"].ToString();
            visiblity();
            BindPrice(lblEdpNumber.Text, ddl_SizeType_Edit.SelectedValue);
        }
        catch { }
    }
    #endregion
    #region If No record then Blank textBoxPrice
    public void SetBlankPrice()
    {
        try
        {
            for (int i = 0; i < 15; i++)
            {
                TextBox txtBox = (TextBox)this.FindControl("Txt_P" + (i + 1).ToString());
                try
                {
                    txtBox.Text = "";

                }
                catch { }
            }
        }
        catch { }
    }
    #endregion

    public void BindMaxPrice(string SizeTypeID)
    {
        try
        {
            Label lblBuyer = (Label)Buyer_OrderHeader.FindControl("LblBuyer");
            string str = "sp_SelectMaxPrice '" + lblBuyer.Text.Trim() + "'";
            DataTable dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            DataView dview = new DataView(dtt);
            dview.RowFilter = "SizeType_ID='" + ddl_SizeType_Edit.SelectedValue + "'";
            DataTable dt = dview.ToTable();
            DataView dv;
            dv = new DataView(dt, "Size_No='" + lbl_s1.Text.Trim() + "'", "", DataViewRowState.CurrentRows);
            if (dv.Count > 0)
                Label1.Text = dv.ToTable().Rows[0]["Price"].ToString();
            else
                Label1.Text = "0";

            dv = new DataView(dt, "Size_No='" + lbl_s2.Text.Trim() + "' ", "", DataViewRowState.CurrentRows);
            if (dv.Count > 0)
                Label2.Text = dv.ToTable().Rows[0]["Price"].ToString();
            else
                Label2.Text = "0";

            dv = new DataView(dt, "Size_No='" + lbl_s3.Text.Trim() + "' ", "", DataViewRowState.CurrentRows);
            if (dv.Count > 0)
                Label3.Text = dv.ToTable().Rows[0]["Price"].ToString();
            else
                Label3.Text = "0";

            dv = new DataView(dt, "Size_No='" + lbl_s4.Text.Trim() + "' ", "", DataViewRowState.CurrentRows);
            if (dv.Count > 0)
                Label4.Text = dv.ToTable().Rows[0]["Price"].ToString();
            else
                Label4.Text = "0";

            dv = new DataView(dt, "Size_No='" + lbl_s5.Text.Trim() + "' ", "", DataViewRowState.CurrentRows);
            if (dv.Count > 0)
                Label5.Text = dv.ToTable().Rows[0]["Price"].ToString();
            else
                Label5.Text = "0";

            dv = new DataView(dt, "Size_No='" + lbl_s6.Text.Trim() + "' ", "", DataViewRowState.CurrentRows);
            if (dv.Count > 0)
                Label6.Text = dv.ToTable().Rows[0]["Price"].ToString();
            else
                Label6.Text = "0";

            dv = new DataView(dt, "Size_No='" + lbl_s7.Text.Trim() + "' ", "", DataViewRowState.CurrentRows);
            if (dv.Count > 0)
                Label7.Text = dv.ToTable().Rows[0]["Price"].ToString();
            else
                Label7.Text = "0";

            dv = new DataView(dt, "Size_No='" + lbl_s8.Text.Trim() + "' ", "", DataViewRowState.CurrentRows);
            if (dv.Count > 0)
                Label8.Text = dv.ToTable().Rows[0]["Price"].ToString();
            else
                Label8.Text = "0";

            dv = new DataView(dt, "Size_No='" + lbl_s9.Text.Trim() + "' ", "", DataViewRowState.CurrentRows);
            if (dv.Count > 0)
                Label9.Text = dv.ToTable().Rows[0]["Price"].ToString();
            else
                Label9.Text = "0";

            dv = new DataView(dt, "Size_No='" + lbl_s10.Text.Trim() + "' ", "", DataViewRowState.CurrentRows);
            if (dv.Count > 0)
                Label10.Text = dv.ToTable().Rows[0]["Price"].ToString();
            else
                Label10.Text = "0";

            dv = new DataView(dt, "Size_No='" + lbl_s11.Text.Trim() + "' ", "", DataViewRowState.CurrentRows);
            if (dv.Count > 0)
                Label11.Text = dv.ToTable().Rows[0]["Price"].ToString();
            else
                Label11.Text = "0";

            dv = new DataView(dt, "Size_No='" + lbl_s12.Text.Trim() + "' ", "", DataViewRowState.CurrentRows);
            if (dv.Count > 0)
                Label12.Text = dv.ToTable().Rows[0]["Price"].ToString();
            else
                Label12.Text = "0";

            dv = new DataView(dt, "Size_No='" + lbl_s13.Text.Trim() + "' ", "", DataViewRowState.CurrentRows);
            if (dv.Count > 0)
                Label13.Text = dv.ToTable().Rows[0]["Price"].ToString();
            else
                Label13.Text = "0";

            dv = new DataView(dt, "Size_No='" + lbl_s15.Text.Trim() + "' ", "", DataViewRowState.CurrentRows);
            if (dv.Count > 0)
                Label14.Text = dv.ToTable().Rows[0]["Price"].ToString();
            else
                Label14.Text = "0";

            dv = new DataView(dt, "Size_No='" + lbl_s15.Text.Trim() + "' ", "", DataViewRowState.CurrentRows);
            if (dv.Count > 0)
                Label15.Text = dv.ToTable().Rows[0]["Price"].ToString();
            else
                Label15.Text = "0";
        }
        catch
        {
        }
    }
    public Boolean CheckCuttingDocValidation()
    {
        DataTable dt = new DataTable();
        string str = "Select * from Production where poProcessType =2 and  keyNo ='" + ViewState["keynumber"].ToString() + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void DisableAllcontrol(int AttribType)
    {
        if (AttribType == 0)
        {
            for (int i = 1; i <= 15; i++)
            {
                ((TextBox)this.FindControl("Txt_s" + (i))).Enabled = false;
            }

            for (int i = 1; i <= 15; i++)
            {
                ((TextBox)this.FindControl("Txt_P" + (i))).Enabled = false;
            }
            ddl_SizeType_Edit.Enabled = false;
        }
        else
        {
            for (int i = 1; i <= 15; i++)
            {
                ((TextBox)this.FindControl("Txt_s" + (i))).Enabled = true;
            }

            for (int i = 1; i <= 15; i++)
            {
                ((TextBox)this.FindControl("Txt_P" + (i))).Enabled = true;
            }
            ddl_SizeType_Edit.Enabled = true;
        }

    }
    protected void Grd_Order_Size_Break_Up_PreRender(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["olddt"];
        if (dt != null)
        {

            if (dt.Rows.Count > 0)
            {

                foreach (GridDataItem item in Grd_Order_Size_Break_Up.MasterTableView.Items)
                {
                    if (item.ItemIndex == 0)
                        item.Display = false;
                }


                GridHeaderItem headerItem = Grd_Order_Size_Break_Up.MasterTableView.GetItems(GridItemType.Header)[0] as GridHeaderItem;

                headerItem["S1"].Text = dt.Rows[0][10].ToString();
                headerItem["S2"].Text = dt.Rows[0][11].ToString();
                headerItem["S3"].Text = dt.Rows[0][12].ToString();
                headerItem["S4"].Text = dt.Rows[0][13].ToString();
                headerItem["S5"].Text = dt.Rows[0][14].ToString();
                headerItem["S6"].Text = dt.Rows[0][15].ToString();
                headerItem["S7"].Text = dt.Rows[0][16].ToString();
                headerItem["S8"].Text = dt.Rows[0][17].ToString();
                headerItem["S9"].Text = dt.Rows[0][18].ToString();
                headerItem["S10"].Text = dt.Rows[0][19].ToString();
                headerItem["S11"].Text = dt.Rows[0][20].ToString();
                headerItem["S12"].Text = dt.Rows[0][21].ToString();
                headerItem["S13"].Text = dt.Rows[0][22].ToString();
                headerItem["S14"].Text = dt.Rows[0][23].ToString();
                headerItem["S15"].Text = dt.Rows[0][24].ToString();
            }
        }
    }
}
