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
//using ServiceReference1;
using Telerik.Web.UI;
using System.Text.RegularExpressions;
using System.Net;

public partial class Production_New_ProductionReport_LineHourWiseView_ProductionReport_LineWiseHourWise : System.Web.UI.UserControl
{
    #region Globle
    int Permission = 1;
    string Styles = "";
    //string BalQty = "";
    //string CurrentQty = "";
    string ColorIDs = "";
    string PrintIDs = "";
    string keyNo = "";
    string StylesPrintColor = "";
    string BuyerId = "";
    string styleName = "";
    GGWebService CompDet = new GGWebService();
    CommanClass commanclass = new CommanClass();
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {   
                DataTable Dt = new DataTable();
                Dt = CompDet.GetCompName(Session["CookieConnection"].ToString());
                LblCompName.Text = Dt.Rows[0]["COMPANY"].ToString();
                LblAddress.Text = Dt.Rows[0]["ADDRESS1"].ToString();
                lbl_Permises.Text = Request.QueryString["Premises"].ToString();
             
                    lblLine.Visible = true;
                    lbl_Lineno.Visible = true;
                    lbl_Lineno.Text = Request.QueryString["LineNO"].ToString();
             
                lbl_Hourno.Text = ((Request.QueryString["Hour"].ToString() == "0") ? "All" : Request.QueryString["Hour"].ToString());
                lbl_Date.Text = Request.QueryString["Date"].ToString();
            }
        }
        catch
        {
        }
    }
    protected void btn_Save_Click(object sender, EventArgs e)
    {
        GetCommaSepratedData();
    }
    public void GetCommaSepratedData()
    {
        Styles = "";
        ColorIDs = "";
        PrintIDs = "";
        StylesPrintColor = "";
        BuyerId = "";
        try
        {
            if (CheckGridIfBlank(Grd_StyleWise) == true) 
            { }
            else
            { return; }
            int ret = 0;
            for (int i = 0; i < Grd_StyleWise.Items.Count; i++)
            {
                TextBox txt_CurrentQty = (TextBox)Grd_StyleWise.Items[i].FindControl("txt_CurrentQty_st");
                if (txt_CurrentQty.Text != "" && txt_CurrentQty.Text != "0")
                {
                    Label lbl_StyleID = (Label)Grd_StyleWise.Items[i].FindControl("lbl_StyleID_st");
                    Label lbl_BalQty = (Label)Grd_StyleWise.Items[i].FindControl("lbl_BalQty_st");
                    Label lbl_ColorID = (Label)Grd_StyleWise.Items[i].FindControl("lbl_ColorID_st");
                    Label lbl_PrintID = (Label)Grd_StyleWise.Items[i].FindControl("lbl_PrintID_st");
                    Label lblbuyerid = (Label)Grd_StyleWise.Items[i].FindControl("lblbuyerid");
                    Label lbl_Style_st = (Label)Grd_StyleWise.Items[i].FindControl("lbl_Style_st");
                    Label lbl_keyNo_st = (Label)Grd_StyleWise.Items[i].FindControl("lbl_keyNo_st");

                    if ( Convert.ToInt32(lbl_BalQty.Text) < Convert.ToInt32(txt_CurrentQty.Text))
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Qty not match');", true);
                        return;
                    }

                    //HiddenField hidKeyNumber = (HiddenField)gv_ProdHourEntry.Items[i].FindControl("hiddKeyNo");
                    //HiddenField hidEdpNumber = (HiddenField)gv_ProdHourEntry.Items[i].FindControl("hiddEdpNo");
                    try
                    {
                        ret += Insert(lbl_StyleID.Text, lbl_BalQty.Text, txt_CurrentQty.Text, lbl_ColorID.Text, lbl_PrintID.Text);
                        Styles = Styles + lbl_StyleID.Text + ",";
                        BuyerId = BuyerId + lblbuyerid.Text + ",";
                        styleName = styleName + lbl_Style_st.Text + ",";
                        keyNo = keyNo + lbl_keyNo_st.Text + ",";
                        ColorIDs = ColorIDs + Convert.ToInt32(Convert.ToDecimal(lbl_ColorID.Text)).ToString() + ",";
                        PrintIDs = PrintIDs + Convert.ToInt32(Convert.ToDecimal(lbl_PrintID.Text)).ToString() + ",";
                        StylesPrintColor += lbl_StyleID.Text + "/" + lbl_PrintID.Text + "/" + lbl_ColorID.Text + ",";
                    }
                    catch
                    {
                    }
                }
            }
            Styles = Styles.TrimEnd(',');
            ColorIDs = ColorIDs.TrimEnd(',');
            PrintIDs = PrintIDs.TrimEnd(',');
            StylesPrintColor = StylesPrintColor.TrimEnd(',');
            BuyerId = BuyerId.TrimEnd(',');
            styleName = styleName.TrimEnd(',');
            keyNo = keyNo.TrimEnd(',');
            string[] buyer = null;
            buyer = BuyerId.Split(',');
            string[] key_number = null;
            key_number = keyNo.Split(',');
            string[] arrStyle = null;
            arrStyle = styleName.Split(',');
            if (ret != 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);
                string url = "../ProductionEntry_SizeWise/DefaultPopup.aspx?Type=Size_entry&Styles=" + Styles + "&StylesPrintColor=" + StylesPrintColor + "&Color=" + ColorIDs + "&Print=" + PrintIDs + "&Premises=" + Request.QueryString["Premises"].ToString() + "&Department=" + Request.QueryString["Department"].ToString() + "&Date=" + Request.QueryString["Date"].ToString() + "&LineNO=" + Request.QueryString["LineNO"].ToString() + "&Hour=" + Request.QueryString["Hour"].ToString() + "&Mode=ForSize&dep_id=" + Request.QueryString["dep_id"].ToString() + "&Process_code=" + Request.QueryString["Process_code"].ToString() + "&pr_ordercode=" + Request.QueryString["pr_ordercode"].ToString() + "&pr_recieveall=" + Request.QueryString["pr_recieveall"].ToString() + "&key_number=" + key_number[0] + "&styleName=" + arrStyle[0] + "&buyerid=" +  buyer[0] + "&challanNo="+lblchallanno.Text+"";
                string s = "window.open('" + url + "', 'popup_window32ippedDetailsSize2', 'width=1350,height=1000,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Close_Window", "self.close();", true); //To Close Current Popup Windows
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
    bool CheckGridIfBlank(RadGrid grdGrid)
    {
        bool flag = false;
        for (int i = 0; i < grdGrid.Items.Count; i++)
        {
            TextBox txt_CurrentQty = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty_st");
            Label lbl_BalQty = (Label)grdGrid.Items[i].FindControl("lbl_BalQty_st");

            if ((txt_CurrentQty.Text != "0" && txt_CurrentQty.Text.Trim() != "") )
            {
                if ((Regex.IsMatch(txt_CurrentQty.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty.Text) > 0))
                {
                    flag = true;
                }
                else
                {
                    return false;
                }
            }
        }
        if (flag == false)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Order Can Not Be Saved,Current Qty must be greater than zero');", true);
            return false;
        }
        else
        {
            return flag;
        }
    }
    protected void btn_View_Click(object sender, EventArgs e)
    {
        Styles = "";
        ColorIDs = "";
        PrintIDs = "";
        StylesPrintColor = "";
        try
        {
            int ret = 0;
            for (int i = 0; i < Grd_StyleWise.Items.Count; i++)
            {
                TextBox txt_CurrentQty = (TextBox)Grd_StyleWise.Items[i].FindControl("txt_CurrentQty_st");
                if (txt_CurrentQty.Text != "" && txt_CurrentQty.Text != "0")
                {
                    Label lbl_StyleID = (Label)Grd_StyleWise.Items[i].FindControl("lbl_StyleID_st");
                    Label lbl_BalQty = (Label)Grd_StyleWise.Items[i].FindControl("lbl_BalQty_st");
                    Label lbl_ColorID = (Label)Grd_StyleWise.Items[i].FindControl("lbl_ColorID_st");
                    Label lbl_PrintID = (Label)Grd_StyleWise.Items[i].FindControl("lbl_PrintID_st");
                    Label lbl_keyNo_st = (Label)Grd_StyleWise.Items[i].FindControl("lbl_keyNo_st");
                    Label lblbuyerid = (Label)Grd_StyleWise.Items[i].FindControl("lblbuyerid");
                    Label lbl_Style_st = (Label)Grd_StyleWise.Items[i].FindControl("lbl_Style_st");
                    try
                    {
                        Styles = Styles + lbl_StyleID.Text + ",";
                        ColorIDs = ColorIDs + Convert.ToInt32(Convert.ToDecimal(lbl_ColorID.Text)).ToString() + ",";
                        PrintIDs = PrintIDs + Convert.ToInt32(Convert.ToDecimal(lbl_PrintID.Text)).ToString() + ",";
                        keyNo = keyNo +  lbl_keyNo_st.Text + ",";
                        BuyerId = BuyerId + lblbuyerid.Text + ",";
                        styleName = styleName + lbl_Style_st.Text + ",";
                        StylesPrintColor += lbl_StyleID.Text + "/" + lbl_PrintID.Text + "/" + lbl_ColorID.Text + ",";    
                    }
                    catch
                    {
                    }
                }
            }
            Styles = Styles.TrimEnd(',');
            ColorIDs = ColorIDs.TrimEnd(',');
            PrintIDs = PrintIDs.TrimEnd(',');
            StylesPrintColor = StylesPrintColor.TrimEnd(',');
            keyNo = keyNo.TrimEnd(',');
            BuyerId = BuyerId.TrimEnd(',');
            styleName = styleName.TrimEnd(',');
            string[] buyer = null;
            buyer = BuyerId.Split(',');
            string[] key_number = null;
            key_number = keyNo.Split(',');
            string[] arrStyle = null;
            arrStyle = styleName.Split(',');
            string url = "../ProductionEntry_SizeWise/DefaultPopup.aspx?Type=Size_entry&Styles=" + Styles + "&StylesPrintColor=" + StylesPrintColor + "&Color=" + ColorIDs + "&Print=" + PrintIDs + "&Premises=" + Request.QueryString["Premises"].ToString() + "&Department=" + Request.QueryString["Department"].ToString() + "&Date=" + Request.QueryString["Date"].ToString() + "&LineNO=" + Request.QueryString["LineNO"].ToString() + "&Hour=" + Request.QueryString["Hour"].ToString() + "&Mode=ForSize&Check=1&dep_id=" + Request.QueryString["dep_id"].ToString() + "&Process_code=" + Request.QueryString["Process_code"].ToString() + "&pr_ordercode=" + Request.QueryString["pr_ordercode"].ToString() + "&pr_recieveall=" + Request.QueryString["pr_recieveall"].ToString() + "&key_number=" + key_number[0] + "&styleName=" + arrStyle[0] + "&buyerid=" + buyer[0] + "";
            string s = "window.open('" + url + "', 'popup_window32ippedDetailsSize', 'width=1250,height=700,left=30,top=50,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        }
        catch
        {
        }
    }
    protected void gv_ProdHourEntry_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        //if (e.Item is GridDataItem)
        //{
        //    GridDataItem itemS = (GridDataItem)e.Item;

        //    TextBox txt_CurrentQty = (TextBox)itemS.FindControl("txt_CurrentQty");
        //    txt_CurrentQty.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");


        //}
    }
    protected void gv_ProdHourEntry_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        try
        {
            if (e.Item is GridDataItem)
            {
                Label lbl_CurrentQty = ((Label)e.Item.FindControl("lbl_CurrentQty"));
                if (lbl_CurrentQty.Text != "" && lbl_CurrentQty.Text != "0")
                {
                    if (btn_Save.Visible == false)
                        e.Item.ForeColor = System.Drawing.Color.Red; 
                }
            }
        }
        catch
        { }
    }
    protected void gv_ProdHourEntry_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        gv_ProdHourEntry.DataSource = (DataTable)ViewState["CurrentTable"];
       
    }
    protected void lnkbtn_BalQty_Click(object sender, EventArgs e)
    {
        LinkButton lbkbtn_BalQty = (LinkButton)sender;
        GridDataItem gv_Item = (GridDataItem)lbkbtn_BalQty.NamingContainer;
        Label lbl_StyleID = (Label)gv_Item.FindControl("lbl_StyleID");
        Label lbl_ColorID = (Label)gv_Item.FindControl("lbl_ColorID");
        Label lbl_PrintID = (Label)gv_Item.FindControl("lbl_PrintID");

        TimeCheck(Request.QueryString["dep_id"].ToString(), Request.QueryString["Premises"].ToString());

        if ( Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Request.QueryString["Date"].ToString()) || Request.QueryString["Date"].ToString() == DateTime.Now.ToString("dd-MMM-yyyy"))
        {
            if (Request.QueryString["LineNo"].ToString() != "0")
            {

                string url = "/Production_New/Entry/Received/ProducttionEntry_StyleWise/DefaultPopup.aspx?Type=Style_entry&StyleID=" + lbl_StyleID.Text + "&Premises=" + Request.QueryString["Premises"].ToString() + "&Department=" + Request.QueryString["Department"].ToString() + "&Date=" + Request.QueryString["Date"].ToString() + "&LineNO=" + Request.QueryString["LineNO"].ToString() + "&Hour=" + Request.QueryString["Hour"].ToString() + "&dep_id=" + Request.QueryString["dep_id"].ToString() + "&Process_code=" + Request.QueryString["Process_code"].ToString() + "&pr_ordercode=" + Request.QueryString["pr_ordercode"].ToString() + "&pr_recieveall=" + Request.QueryString["pr_recieveall"].ToString() + "";
                string s = "window.open('" + url + "', 'mywindow', 'width=930,height=500,left=250,top=150,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
            }
        }
        else
        {
            return;
        }
    }
    #region TimeCheck
    public void TimeCheck(string Dept, string Premises)
    {
        DataTable dt = commanclass.GetTimeCheckOthers(Dept, Premises);
        if (dt.Rows.Count > 0)
        {
            if (dt.Rows[0]["TimeCheck_Others"].ToString().ToUpper() == "Y")
            {
                DateTime CDate = DateTime.Now.AddDays(-(int.Parse(dt.Rows[0]["AddDays"].ToString())));
                chkHoliday(CDate);
            }
            else
            {
                DateTime CDate = DateTime.Now.AddDays(-(int.Parse(dt.Rows[0]["AddDays"].ToString())));
                chkHolidayN(CDate);
                //txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                //Cal_DateTo.EndDate = DateTime.Now;
            }
        }
    }
    void chkHoliday(DateTime CDate)
    {
        string holidays = string.Empty;
        holidays = commanclass.GetHoliDays(CDate.ToString("dd-MMM-yyyy"));
        string endTime = "";
        if (holidays != "")
        {
            DataTable dtholi = commanclass.HoliDays(CDate.ToString("dd-MMM-yyyy"));
            if (dtholi.Rows.Count > 0)
            {

                lblholidays.Text = dtholi.Rows[0]["Holidays"].ToString();
            }
            else
            {
                lblholidays.Text = lblholidays.Text + "," + dtholi.Rows[0]["Holidays"].ToString();
            }
            CDate = CDate.AddDays(-1);
            chkHoliday(CDate);
        }
        else
        {
            endTime = "3:00 PM";
            string startTime = DateTime.Now.ToString("h:mm:ss tt");
            TimeSpan duration = DateTime.Parse(endTime).Subtract(DateTime.Parse(startTime));
            if (duration <= TimeSpan.Parse("00:00:00"))
            {
                txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            }
            else
            {
                txtDate.Text = CDate.ToString("dd-MMM-yyyy");
                //Cal_DateTo.EndDate = DateTime.Now;
                //Cal_DateTo.StartDate = CDate;
            }
        }
    }
    void chkHolidayN(DateTime CDate)
    {
        string holidays = string.Empty;
        holidays = commanclass.GetHoliDays(CDate.ToString("dd-MMM-yyyy"));
        if (holidays != "")
        {
            DataTable dtholi = commanclass.HoliDays(CDate.ToString("dd-MMM-yyyy"));
            if (dtholi.Rows.Count > 0)
            {

                lblholidays.Text = dtholi.Rows[0]["Holidays"].ToString();
            }
            else
            {
                lblholidays.Text = lblholidays.Text + "," + dtholi.Rows[0]["Holidays"].ToString();
            }
            CDate = CDate.AddDays(-1);
            chkHolidayN(CDate);
        }
        else
        {
            txtDate.Text = txtDate.Text = CDate.ToString("dd-MMM-yyyy");
        }
    }
    #endregion

    #region Methods : BindGrid
    public void BindGrid()
    {
        try
        {
            DataTable dt = new DataTable();
            SqlParameter[] paramsToStore = new SqlParameter[10];
            paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
            paramsToStore[0].Size = 500;
            paramsToStore[0].Value = Request.QueryString["Premises"].ToString();
            paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
            paramsToStore[1].Size = 100;
            paramsToStore[1].Value = Request.QueryString["Date"].ToString();
            paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.NVarChar);
            paramsToStore[2].Size = 100;
            paramsToStore[2].Value = Request.QueryString["Department"].ToString();
            paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
            paramsToStore[3].Size = 100;
            paramsToStore[3].Value = Request.QueryString["LineNO"].ToString();
            paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.VarChar);
            paramsToStore[4].Value = Request.QueryString["Hour"].ToString();
            paramsToStore[5] = new SqlParameter("@StyleID", SqlDbType.VarChar);
            if (Request.QueryString["Type"].ToString() == "entry" || Request.QueryString["Type"].ToString() == "ViewFromLineGraph")
            {
                paramsToStore[5].Value = "0";
            }
            else
            {
                paramsToStore[5].Value = Request.QueryString["StyleID"].ToString();
                btn_Save.Visible = true;
               // btn_View.Visible = true;
                gv_ProdHourEntry.Columns[2].Visible = true;
                gv_ProdHourEntry.Columns[3].Visible = true;
               // gv_ProdHourEntry.Columns[9].Visible = true;
            }
            paramsToStore[6] = new SqlParameter("@dep_id", SqlDbType.VarChar);
            paramsToStore[6].Value = Request.QueryString["dep_id"].ToString();

            paramsToStore[7] = new SqlParameter("@process_code", SqlDbType.VarChar);
            paramsToStore[7].Value = Request.QueryString["Process_code"].ToString();

            paramsToStore[8] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
            paramsToStore[8].Value = Request.QueryString["pr_ordercode"].ToString();

            paramsToStore[9] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
            paramsToStore[9].Value = Request.QueryString["pr_recieveall"].ToString();

             dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_SelecthourWiseprodPlanEntry_new", paramsToStore).Tables[0];

             //ViewState["dt"] = dt;
             //Grd_StyleWise.Visible = true;
             //gv_ProdHourEntry.Visible = false;
             //Grd_StyleWise.DataSource = dt;
             //Grd_StyleWise.DataBind();
             if (Request.QueryString["Type"].ToString() == "entry")
             {
                 gv_ProdHourEntry.DataSource = dt;
                 gv_ProdHourEntry.DataBind();
                 ViewState["CurrentTable"] = dt;
             }
             else if (Request.QueryString["StyleID"].ToString() != "0")
             {
                 Grd_StyleWise.Visible = true;
                 gv_ProdHourEntry.Visible = false;
                 Grd_StyleWise.DataSource = dt;
                 ViewState["CurrentTable"] = dt;
                 Grd_StyleWise.DataBind();
                // GenerateChallanNo(Request.QueryString["Premises"].ToString(), Request.QueryString["Date"].ToString(), dt.Rows[0]["key_number"].ToString(), Request.QueryString["dep_id"].ToString());
             }  
        }
        catch
        {
        }
    }

    public void BindGridReBind()
    {
        try
        {

            DataTable dt = new DataTable();
            SqlParameter[] paramsToStore = new SqlParameter[10];
            paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
            paramsToStore[0].Size = 500;
            paramsToStore[0].Value = Request.QueryString["Premises"].ToString();
            paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
            paramsToStore[1].Size = 100;
            paramsToStore[1].Value = Request.QueryString["Date"].ToString();
            paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.NVarChar);
            paramsToStore[2].Size = 100;
            paramsToStore[2].Value =Request.QueryString["Department"].ToString();
            paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
            paramsToStore[3].Size = 100;
            paramsToStore[3].Value = Request.QueryString["LineNO"].ToString();
            paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.VarChar);
            paramsToStore[4].Value = Request.QueryString["Hour"].ToString();
            paramsToStore[5] = new SqlParameter("@StyleID", SqlDbType.VarChar);
            //paramsToStore[5].Value = "0";
            if (Request.QueryString["StyleID"].ToString() =="0")
            {
                paramsToStore[5].Value = "0";
            }
            else
            {
                paramsToStore[5].Value = Request.QueryString["StyleID"].ToString();
                btn_Save.Visible = true;
               // btn_View.Visible = true;
                gv_ProdHourEntry.Columns[2].Visible = true;
                gv_ProdHourEntry.Columns[3].Visible = true;
                // gv_ProdHourEntry.Columns[9].Visible = true;
            }
            paramsToStore[6] = new SqlParameter("@dep_id", SqlDbType.VarChar);
            paramsToStore[6].Value = Request.QueryString["dep_id"].ToString();
            paramsToStore[7] = new SqlParameter("@process_code", SqlDbType.VarChar);
            paramsToStore[7].Value = Request.QueryString["Process_code"].ToString();
            paramsToStore[8] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
            paramsToStore[8].Value = Request.QueryString["pr_ordercode"].ToString();
            paramsToStore[9] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
            paramsToStore[9].Value = Request.QueryString["pr_recieveall"].ToString();

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_SelecthourWiseprodPlanEntry_new", paramsToStore).Tables[0];

            ViewState["dt"] = dt;

            if (Request.QueryString["dep_id"] == "3" && Request.QueryString["StyleID"].ToString() != "0")
            {
                gv_ProdHourEntry.DataSource = dt;
                gv_ProdHourEntry.DataBind();
                ViewState["CurrentTable"] = dt;
            }
            else if (Request.QueryString["StyleID"].ToString() != "0" && Request.QueryString["dep_id"].ToString() != "3")
            {
                Grd_StyleWise.Visible = true;
                gv_ProdHourEntry.Visible = false;
                Grd_StyleWise.DataSource = dt;
                Grd_StyleWise.DataBind();
            }
            else
            {
                gv_ProdHourEntry.Visible = true;
                gv_ProdHourEntry.DataSource = dt;
                gv_ProdHourEntry.DataBind();
                ViewState["CurrentTable"] = dt;
            }
        }
        catch
        {
        }
    }
    #endregion
    public int Insert(string StyleID, string BalQty, string CurrentQty, string ColorID, string PrintID)
    {
        int ret = 0;
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[15];
            paramsToStore[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
            paramsToStore[0].Size = 50;
            paramsToStore[0].Value = Request.QueryString["Premises"].ToString();

            paramsToStore[1] = new SqlParameter("@Styles", SqlDbType.VarChar);
            paramsToStore[1].Size = 4000;
            paramsToStore[1].Value = StyleID;

            paramsToStore[2] = new SqlParameter("@ColorIDs", SqlDbType.NVarChar);
            paramsToStore[2].Size = 50;
            paramsToStore[2].Value = ColorID;

            paramsToStore[3] = new SqlParameter("@PrintIDs", SqlDbType.NVarChar);
            paramsToStore[3].Size = 50;
            paramsToStore[3].Value = PrintID;


            paramsToStore[4] = new SqlParameter("@BalQtys", SqlDbType.NVarChar);
            paramsToStore[4].Size = 4000;
            paramsToStore[4].Value = BalQty;


            paramsToStore[5] = new SqlParameter("@CurrentQty", SqlDbType.NVarChar);
            paramsToStore[5].Size = 4000;
            paramsToStore[5].Value =  CurrentQty;


            paramsToStore[6] = new SqlParameter("@Date", SqlDbType.NVarChar);
            paramsToStore[6].Size = 15;
            paramsToStore[6].Value = Request.QueryString["Date"].ToString();

            paramsToStore[7] = new SqlParameter("@Line_No", SqlDbType.NVarChar);
            paramsToStore[7].Size = 10;
            paramsToStore[7].Value = Request.QueryString["LineNO"].ToString();

            paramsToStore[8] = new SqlParameter("@Hour_No", SqlDbType.NVarChar);
            paramsToStore[8].Value = Request.QueryString["Hour"].ToString();

            paramsToStore[9] = new SqlParameter("@UserName", SqlDbType.NVarChar);
            paramsToStore[9].Size = 50;
            paramsToStore[9].Value = Session["LoginName"].ToString();

            paramsToStore[10] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
            paramsToStore[10].Size = 50;
            paramsToStore[10].Value = Request.UserHostAddress; //"192.168.85.32.41";

            paramsToStore[11] = new SqlParameter("@dep_id", SqlDbType.Int);
            paramsToStore[11].Value = Request.QueryString["dep_id"].ToString();

            paramsToStore[12] = new SqlParameter("@process_code", SqlDbType.VarChar);
            paramsToStore[12].Value = Request.QueryString["Process_code"].ToString();

            paramsToStore[13] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
            paramsToStore[13].Value = Request.QueryString["pr_ordercode"].ToString();

            paramsToStore[14] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
            paramsToStore[14].Value = Request.QueryString["pr_recieveall"].ToString();
            //paramsToStore[15] = new SqlParameter("@challan_number", SqlDbType.VarChar);
            //paramsToStore[15].Value = lblchallanno.Text;
            DataTable dt = new DataTable();
           // ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertProduction_SizeWise_new", paramsToStore);
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertProduction_SizeWise_new", paramsToStore).Tables[0];
            if (dt.Rows.Count > 0)
            {
                lblchallanno.Text = dt.Rows[0]["ChallanNo"].ToString();
                ret = ret + 1;
            }
        }
        catch
        {
        }
        return ret;
    }
    public DataTable BindGridCuttingRec(string style)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[10];
            paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
            paramsToStore[0].Size = 500;
            paramsToStore[0].Value = Request.QueryString["Premises"].ToString();
            paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
            paramsToStore[1].Size = 100;
            paramsToStore[1].Value = Request.QueryString["Date"].ToString();
            paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.NVarChar);
            paramsToStore[2].Size = 100;
            paramsToStore[2].Value = Request.QueryString["Department"].ToString();
            paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
            paramsToStore[3].Size = 100;
            paramsToStore[3].Value = Request.QueryString["LineNO"].ToString();
            paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.VarChar);
            paramsToStore[4].Value = Request.QueryString["Hour"].ToString();
            paramsToStore[5] = new SqlParameter("@StyleID", SqlDbType.VarChar);
            paramsToStore[5].Value = style;
            paramsToStore[6] = new SqlParameter("@dep_id", SqlDbType.VarChar);
            paramsToStore[6].Value = Request.QueryString["dep_id"].ToString();

            paramsToStore[7] = new SqlParameter("@process_code", SqlDbType.VarChar);
            paramsToStore[7].Value = Request.QueryString["Process_code"].ToString();

            paramsToStore[8] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
            paramsToStore[8].Value = Request.QueryString["pr_ordercode"].ToString();

            paramsToStore[9] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
            paramsToStore[9].Value = Request.QueryString["pr_recieveall"].ToString();


            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_SelecthourWiseprodPlanEntry_new", paramsToStore).Tables[0];

        }
              
        catch
        {
        }
        return dt;
    }
    protected void Grd_StyleWise_ItemDataBound(object sender, GridItemEventArgs e)
    {
        try
        {
            if (e.Item is GridDataItem)
            {
                Label lbl_CurrentQty = ((Label)e.Item.FindControl("lbl_CurrentQty_st"));
                if (lbl_CurrentQty.Text != "" && lbl_CurrentQty.Text != "0")
                {
                    if (btn_Save.Visible == false)
                        e.Item.ForeColor = System.Drawing.Color.Red;
                }
            }
        }
        catch
        { }
    }
    protected void Grd_StyleWise_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {
        Grd_StyleWise.DataSource = (DataTable)ViewState["CurrentTable"];

    }
    protected void lnkbtn_BalQty_st_Click(object sender, EventArgs e)
    {

    }
    protected void Grd_StyleWise_ItemCreated(object sender, GridItemEventArgs e)
    {
        //if (e.Item is GridDataItem)
        //{
        //    GridDataItem itemS = (GridDataItem)e.Item;

        //    TextBox txt_CurrentQty = (TextBox)itemS.FindControl("txt_CurrentQty_st");
        //    txt_CurrentQty.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

        //}
    }

    protected void lbledit_Click(object sender, EventArgs e)
    { 
        string url=string.Empty;
        url = " ../Rec_Edit/Default_Edit.aspx";
        string s = "window.open('" + url + "', 'Popup_edit', 'width=950,height=800,left=50,top=50,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }

    void GenerateChallanNo(string compcode, string date, string keyNo, string processType)
    {
        string str = string.Empty;
        str = "select [dbo].[OL_Fun_Generate_Chalan_Order_NoOrder] ('" + compcode + "','" + date + "', '" + keyNo + "','" + processType + "') ChalanNo";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
           lblchallanno.Text = dt.Rows[0]["ChalanNo"].ToString();
    }
}