using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Configuration;
using Microsoft.ApplicationBlocks.Data;
using System.Net;
using System.Text.RegularExpressions;
public partial class Production_New_Production_Order_Production_Order_Style_Wise_Entry_ProductionOrderStyleWiseEntry : System.Web.UI.UserControl
{
    CommanClass commanclass = new CommanClass();
    GGWebService CompDet = new GGWebService();
    Globle gb = new Globle();

    #region Page_Load
    protected void Page_Load(object sender, EventArgs e)
    {
        filBillHead();
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["dept"].ToString() != "2")
                    DivOrder.Visible = false;
                RdBulk.Checked = true;

                if (Request.QueryString["dept"].ToString() == "286")
                {
                    lblfromparty.Visible = true;
                    ddlFromParty.Visible = true;
                }
                lbltimecheck.Text = DateTime.Now.ToString();

                //if (DateTime.Now.AddDays(-1).DayOfWeek.ToString() == "Sunday")
                //{
                //    cdate.EndDate = DateTime.Now.AddDays(1);
                //    lblDate.Text = DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");
                //}

                //else
                //{
                //    cdate.EndDate = DateTime.Now.AddDays(1);
                //    lblDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                //}

                if (lblMode.Text == "Edit Mode")
                {
                    TimeCheck(Request.QueryString["dept"].ToString(), Session["CookieConnection"].ToString());
                    DateTime orderdate = DateTime.Parse(lblDate.Text);
                    DateTime checkdate = DateTime.Parse(lblcheckdate.Text);
                    int days = (orderdate - checkdate).Days;
                    //   Console.WriteLine(days);
                    if (days == 0)
                    {

                        imgsave.Enabled = true;
                        imgsave.Visible = true;
                        imgEdit.Visible = false;
                        imgAdd.Visible = false;
                    }
                    else
                    {
                        imgsave.Enabled = false;
                        imgsave.Visible = false;
                        imgEdit.Visible = false;
                        imgAdd.Visible = false;
                    }
                    if (orderdate.ToString("dd-MMM-yyyy") == DateTime.Now.ToString("dd-MMM-yyyy"))
                    {
                        imgsave.Enabled = true;
                        imgsave.Visible = true;
                    }

                    SetPermission();
                }
            }

            if (ViewState["dtfinal"] != null)
            {
                DataTable dt = (DataTable)ViewState["dtfinal"];
                BindHeaderText(dt);
            }
            if (Request.QueryString["dep_id"] != null)
            {
                if (Request.QueryString["dep_id"].ToString() == "159" || Request.QueryString["dep_id"].ToString() == "160")
                {
                    drpCodes.Visible = true;
                    tdcat.Visible = true;
                    tddropcodes.Visible = true;
                }
                else
                {
                    drpCodes.Visible = false;
                    tdcat.Visible = false;
                    tddropcodes.Visible = false;
                }
            }


        }
        catch { }
    }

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
                chkHoliday(CDate);
            }
        }

    }

    void chkHoliday(DateTime CDate)
    {
        string holidays = string.Empty;
        holidays = commanclass.GetHoliDays(CDate.ToString("dd-MMM-yyyy"));
        if (holidays != "")
        {
            CDate = CDate.AddDays(-1);
            chkHoliday(CDate);
        }
        else
        {
            lblcheckdate.Text = CDate.ToString("dd-MMM-yyyy");
        }
    }
    #endregion

    #region Main Bind
    public void BindValues()
    {
        int res = 0;
        try
        {
            ddlJobber.Enabled = true;
            lblBuyer.Text = commanclass.GetBuyerName(Request.QueryString["Buyer"].ToString());
            txtDeliveryDate.Text = commanclass.GetDeliveryDateFun(Request.QueryString["keyNo"].ToString());
            lblStyle.Text = commanclass.GetStyleName(Request.QueryString["StyleID"].ToString());
            lblDate.Text = Request.QueryString["Date"].ToString();
            lblKeyNo.Text = Request.QueryString["KeyNo"].ToString();
            res = 1;
            int depart = int.Parse(Request.QueryString["Dept"].ToString());
            string jobType = string.Empty;
            //switch(depart)
            //{
            //    case 2:
            //        jobType = "Cutter";
            //        break;
            //    case 4:
            //        jobType = "Fabric";
            //        break;
            //    case 12:
            //        jobType = "Finish";
            //        break;
            //    case 16:
            //        jobType = "Pack";
            //        break;
            //    case 93:
            //        jobType = "Embro";
            //        break;
            //    case 30:
            //        jobType = "Wash";
            //        break;
            //}

            FillJobber(commanclass.GetJobber(depart));
            string processName = string.Empty;
            processName = Request.QueryString["ProcessName"].ToString();
            if (depart == 4)
                lblordername.Text = "FABRICATION ORDER";
            else
                lblordername.Text = processName;
            GenerateChallanNo(Request.QueryString["Premises"].ToString(), Request.QueryString["Date"].ToString(), Request.QueryString["KeyNo"].ToString(), Request.QueryString["Dept"].ToString());

        }


        catch { }
        try
        {
            if (res == 1)
                BindGrid();

        }
        catch { }

    }
    protected void BindGrid()
    {

        if (Request.QueryString["Dept"].ToString() == "2" || Request.QueryString["Dept"].ToString() == "27")
        {
            DataTable dtRecipie = null;
            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@chOrderDate", SqlDbType.VarChar);
            param[0].Value = Request.QueryString["Date"].ToString();
            param[1] = new SqlParameter("@processId", SqlDbType.VarChar);
            param[1].Value = Request.QueryString["Dept"].ToString();
            param[2] = new SqlParameter("@StyleId", SqlDbType.VarChar);
            param[2].Value = Request.QueryString["StyleID"].ToString();
            param[3] = new SqlParameter("@loginPremises", SqlDbType.VarChar);
            param[3].Value = Request.QueryString["Premises"].ToString();
            param[4] = new SqlParameter("@key_number", SqlDbType.VarChar);
            param[4].Value = Request.QueryString["KeyNo"].ToString();
            dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectOrderDetail_new", param).Tables[0];
            if (dtRecipie.Rows.Count > 0)
            {
                gv_ProdSizeEntry.DataSource = dtRecipie;
                ViewState["dtfinal"] = dtRecipie;
                gv_ProdSizeEntry.DataBind();
                //    changeHeaderText();
                BindHeaderText(dtRecipie);
                try
                {
                    DataTable dt = commanclass.GetQuantity(Request.QueryString["Dept"].ToString(), Request.QueryString["StyleID"].ToString(), Request.QueryString["Premises"].ToString(), Request.QueryString["keyNo"].ToString());
                    lblBoQuantity.Text = dt.Rows[0]["BOQuantity"].ToString();
                    lblboWithExtra.Text = dt.Rows[0]["OrderQty"].ToString();
                    lblTotQuantity.Text = dt.Rows[0]["BalQty"].ToString();
                    tdboquantity.Visible = true;
                }
                catch { }
            }
        }
        else if (Request.QueryString["Dept"].ToString() == "493" || Request.QueryString["Dept"].ToString() == "494")
        {
            DataTable dt = new DataTable();
            SqlParameter[] paramsToStore = new SqlParameter[5];
            paramsToStore[0] = new SqlParameter("@Dept", SqlDbType.NVarChar);
            paramsToStore[0].Value = Request.QueryString["Dept"].ToString();
            paramsToStore[1] = new SqlParameter("@compcode", SqlDbType.VarChar);
            paramsToStore[1].Value = Request.QueryString["Premises"].ToString();
            paramsToStore[2] = new SqlParameter("@style", SqlDbType.NVarChar);
            paramsToStore[2].Value = Request.QueryString["StyleID"].ToString();
            paramsToStore[3] = new SqlParameter("@Date", SqlDbType.VarChar);
            paramsToStore[3].Value = Request.QueryString["Date"].ToString();
            paramsToStore[4] = new SqlParameter("@keyNumber", SqlDbType.VarChar);
            paramsToStore[4].Value = Request.QueryString["KeyNo"].ToString();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_CuttingTop", paramsToStore).Tables[0];
            if (dt.Rows.Count > 0)
            {
                gv_ProdSizeEntry.DataSource = dt;
                ViewState["dtfinal"] = dt;
                gv_ProdSizeEntry.DataBind();
                //  changeHeaderText();
                BindHeaderText(dt);
            }

        }
        else
        {

            //DataTable dtRecipie = null;
            //SqlParameter[] param = new SqlParameter[5];
            //param[0] = new SqlParameter("@chOrderDate", SqlDbType.VarChar);
            //param[0].Value = Request.QueryString["Date"].ToString();
            //param[1] = new SqlParameter("@processId", SqlDbType.VarChar);
            //param[1].Value = Request.QueryString["Dept"].ToString();
            //param[2] = new SqlParameter("@StyleId", SqlDbType.VarChar);
            //param[2].Value = Request.QueryString["StyleID"].ToString();
            //param[3] = new SqlParameter("@loginPremises", SqlDbType.VarChar);
            //param[3].Value = Request.QueryString["Premises"].ToString();
            //param[4] = new SqlParameter("@processcode", SqlDbType.VarChar);
            //param[4].Value = commanclass.GetProcessType(int.Parse((Request.QueryString["Dept"].ToString())));
            SqlParameter[] ParamCode = new SqlParameter[1];
            ParamCode[0] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
            ParamCode[0].Value = Request.QueryString["Dept"].ToString();
            DataTable dtCode = new DataTable();
            dtCode = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_getProcess", ParamCode).Tables[0];
            if (dtCode.Rows.Count > 0)
            { }
            DataTable dtRecipie = null;
            SqlParameter[] param = new SqlParameter[7];
            param[0] = new SqlParameter("@chOrderDate", SqlDbType.VarChar);
            param[0].Value = Request.QueryString["Date"].ToString();
            param[1] = new SqlParameter("@processId", SqlDbType.VarChar);
            param[1].Value = Request.QueryString["Dept"].ToString();
            param[2] = new SqlParameter("@StyleId", SqlDbType.VarChar);
            param[2].Value = Request.QueryString["StyleID"].ToString();
            param[3] = new SqlParameter("@loginPremises", SqlDbType.VarChar);
            param[3].Value = Request.QueryString["Premises"].ToString();
            param[4] = new SqlParameter("@ProcessOrderCode", SqlDbType.VarChar);
            param[4].Value = dtCode.Rows[0]["OrderAdd"].ToString();   //commanclass.GetProcessType(int.Parse(Depart));
            param[5] = new SqlParameter("@ProcesssubCode", SqlDbType.VarChar);
            param[5].Value = dtCode.Rows[0]["orderSub"].ToString();
            param[6] = new SqlParameter("@key_number", SqlDbType.VarChar);
            param[6].Value = Request.QueryString["KeyNo"].ToString();
            dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectOrderDetail_All", param).Tables[0];
            if (dtRecipie.Rows.Count > 0)
            {
                gv_ProdSizeEntry.DataSource = dtRecipie;
                ViewState["dtfinal"] = dtRecipie;
                gv_ProdSizeEntry.DataBind();
                BindHeaderText(dtRecipie);
            }

        }
    }
    #endregion
    #region Methods
    void filBillHead()
    {
        string str= "Select Challan_Type,ID from GSTChallan_Type";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            ddl_GSTBillHead.DataTextField = "Challan_Type";
            ddl_GSTBillHead.DataValueField = "Challan_Type";
            ddl_GSTBillHead.DataSource = dt;
            ddl_GSTBillHead.DataBind();
        }
    }

    void FillJobber(string jobType)
    {

        SqlParameter[] param = new SqlParameter[1];
        param[0] = new SqlParameter("@jobtype", SqlDbType.VarChar);
        param[0].Value = jobType;
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_FillJobber", param).Tables[0];
        if (dt.Rows.Count > 0)
        {
            ddlJobber.DataTextField = "NAME";
            ddlJobber.DataValueField = "ptyName";
            ddlJobber.DataSource = dt;
            ddlJobber.DataBind();
        }

        if (dt.Rows.Count > 0)
        {
            ddlFromParty.DataTextField = "NAME";
            ddlFromParty.DataValueField = "ptyName";
            ddlFromParty.DataSource = dt;
            ddlFromParty.DataBind();
        }

    }
    DataTable GetSizeID(string Edp_Number)
    {
        DataTable dt = commanclass.GetSizeId(Edp_Number);
        return dt;
    }
    #endregion
    #region ChangeHeaderText
    void changeHeaderText()
    {
        string str = string.Empty;
        str = "select * from size_ma where id='" + Request.QueryString["SizeType"].ToString() + "'";
        DataTable dtsize = new DataTable();
        dtsize = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dtsize.Rows.Count > 0)
        {
            GridHeaderItem headerItem = gv_ProdSizeEntry.MasterTableView.GetItems(GridItemType.Header)[0] as GridHeaderItem;
            headerItem["h_S1"].Text = dtsize.Rows[0]["S1"].ToString();
            headerItem["h_S2"].Text = dtsize.Rows[0]["S2"].ToString();
            headerItem["h_S3"].Text = dtsize.Rows[0]["S3"].ToString();
            headerItem["h_S4"].Text = dtsize.Rows[0]["S4"].ToString();
            headerItem["h_S5"].Text = dtsize.Rows[0]["S5"].ToString();
            headerItem["h_S6"].Text = dtsize.Rows[0]["S6"].ToString();
            headerItem["h_S7"].Text = dtsize.Rows[0]["S7"].ToString();
            headerItem["h_S8"].Text = dtsize.Rows[0]["S8"].ToString();
            headerItem["h_S9"].Text = dtsize.Rows[0]["S9"].ToString();
            headerItem["h_S10"].Text = dtsize.Rows[0]["S10"].ToString();
            headerItem["h_S11"].Text = dtsize.Rows[0]["S11"].ToString();
            headerItem["h_S12"].Text = dtsize.Rows[0]["S12"].ToString();
            headerItem["h_S13"].Text = dtsize.Rows[0]["S13"].ToString();
            headerItem["h_S14"].Text = dtsize.Rows[0]["S14"].ToString();
            headerItem["h_S15"].Text = dtsize.Rows[0]["S15"].ToString();
            for (int j = 0; j < gv_ProdSizeEntry.Items.Count; j++)
            {
                TextBox txt_CurrentQty1 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty1");
                Label lbl_S1 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S1");

                TextBox txt_CurrentQty2 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty2");
                Label lbl_S2 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S2");

                TextBox txt_CurrentQty3 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty3");
                Label lbl_S3 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S3");

                TextBox txt_CurrentQty4 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty4");
                Label lbl_S4 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S4");

                TextBox txt_CurrentQty5 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty5");
                Label lbl_S5 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S5");

                TextBox txt_CurrentQty6 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty6");
                Label lbl_S6 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S6");

                TextBox txt_CurrentQty7 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty7");
                Label lbl_S7 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S7");

                TextBox txt_CurrentQty8 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty8");
                Label lbl_S8 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S8");

                TextBox txt_CurrentQty9 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty9");
                Label lbl_S9 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S9");

                TextBox txt_CurrentQty10 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty10");
                Label lbl_S10 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S10");

                TextBox txt_CurrentQty11 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty11");
                Label lbl_S11 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S11");

                TextBox txt_CurrentQty12 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty12");
                Label lbl_S12 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S12");

                TextBox txt_CurrentQty13 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty13");
                Label lbl_S13 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S13");

                TextBox txt_CurrentQty14 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty14");
                Label lbl_S14 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S14");

                TextBox txt_CurrentQty15 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty15");
                Label lbl_S15 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S15");

                if (headerItem["h_S1"].Text == "")
                {
                    txt_CurrentQty1.CssClass = "hide";
                    lbl_S1.CssClass = "hide";
                }
                else if (lbl_S1.Text == "0" && headerItem["h_S1"].Text != "")
                {
                    txt_CurrentQty1.CssClass = "hide";
                    lbl_S1.CssClass = "hide";
                }
                else
                { txt_CurrentQty1.CssClass = "textbox display"; lbl_S1.CssClass = "display"; }

                if (headerItem["h_S2"].Text == "")
                {
                    txt_CurrentQty2.CssClass = "hide";
                    lbl_S2.CssClass = "hide";
                }
                else if (lbl_S2.Text == "0" && headerItem["h_S2"].Text != "")
                {
                    txt_CurrentQty2.CssClass = "hide";
                    lbl_S2.CssClass = "hide";
                }

                else { txt_CurrentQty2.CssClass = "textbox display"; lbl_S2.CssClass = "display"; }


                if (headerItem["h_S3"].Text == "")
                {
                    txt_CurrentQty3.CssClass = "hide";
                    lbl_S3.CssClass = "hide";
                }
                else if (lbl_S3.Text == "0" && headerItem["h_S3"].Text != "")
                {
                    txt_CurrentQty3.CssClass = "hide";
                    lbl_S3.CssClass = "hide";
                }

                else { txt_CurrentQty3.CssClass = "textbox display"; lbl_S3.CssClass = "display"; }

                if (headerItem["h_S4"].Text == "")
                {
                    txt_CurrentQty4.CssClass = "hide";
                    lbl_S4.CssClass = "hide";
                }
                else if (lbl_S4.Text == "0" && headerItem["h_S4"].Text != "")
                {
                    txt_CurrentQty4.CssClass = "hide";
                    lbl_S4.CssClass = "hide";
                }

                else { txt_CurrentQty4.CssClass = "textbox display"; lbl_S4.CssClass = "display"; }

                if (headerItem["h_S5"].Text == "")
                {
                    txt_CurrentQty5.CssClass = "hide";
                    lbl_S5.CssClass = "hide";
                }
                else if (lbl_S5.Text == "0" && headerItem["h_S5"].Text != "")
                {
                    txt_CurrentQty5.CssClass = "hide";
                    lbl_S5.CssClass = "hide";
                }

                else { txt_CurrentQty5.CssClass = "textbox display"; lbl_S5.CssClass = "display"; }

                if (headerItem["h_S6"].Text == "")
                {

                    txt_CurrentQty6.CssClass = "hide";
                    lbl_S6.CssClass = "hide";
                }
                else if (lbl_S6.Text == "0" && headerItem["h_S6"].Text != "")
                {
                    txt_CurrentQty6.CssClass = "hide";
                    lbl_S6.CssClass = "hide";
                }
                else { txt_CurrentQty6.CssClass = "textbox display"; lbl_S6.CssClass = "display"; }

                if (headerItem["h_S7"].Text == "")
                {
                    txt_CurrentQty7.CssClass = "hide";
                    lbl_S7.CssClass = "hide";
                }
                else if (lbl_S7.Text == "0" && headerItem["h_S7"].Text != "")
                {
                    txt_CurrentQty7.CssClass = "hide";
                    lbl_S7.CssClass = "hide";
                }

                else { txt_CurrentQty7.CssClass = "textbox display"; lbl_S7.CssClass = "display"; }

                if (headerItem["h_S8"].Text == "")
                {
                    txt_CurrentQty8.CssClass = "hide";
                    lbl_S8.CssClass = "hide";
                }
                else if (lbl_S8.Text == "0" && headerItem["h_S8"].Text != "")
                {
                    txt_CurrentQty8.CssClass = "hide";
                    lbl_S8.CssClass = "hide";
                }
                else { txt_CurrentQty8.CssClass = "textbox display"; lbl_S8.CssClass = "display"; }

                if (headerItem["h_S9"].Text == "")
                {
                    txt_CurrentQty9.CssClass = "hide";
                    lbl_S9.CssClass = "hide";
                }
                else if (lbl_S9.Text == "0" && headerItem["h_S9"].Text != "")
                {
                    txt_CurrentQty9.CssClass = "hide";
                    lbl_S9.CssClass = "hide";
                }

                else { txt_CurrentQty9.CssClass = "textbox display"; lbl_S9.CssClass = "display"; }

                if (headerItem["h_S10"].Text == "")
                {
                    txt_CurrentQty10.CssClass = "hide";
                    lbl_S10.CssClass = "hide";
                }
                else if (lbl_S10.Text == "0" && headerItem["h_S10"].Text != "")
                {
                    txt_CurrentQty10.CssClass = "hide";
                    lbl_S10.CssClass = "hide";
                }
                else { txt_CurrentQty10.CssClass = "textbox display"; lbl_S10.CssClass = "display"; }

                if (headerItem["h_S11"].Text == "")
                {
                    txt_CurrentQty11.CssClass = "hide";
                    lbl_S11.CssClass = "hide";
                }
                else if (lbl_S11.Text == "0" && headerItem["h_S11"].Text != "")
                {
                    txt_CurrentQty11.CssClass = "hide";
                    lbl_S11.CssClass = "hide";
                }

                else { txt_CurrentQty11.CssClass = "textbox display"; lbl_S11.CssClass = "display"; }

                if (headerItem["h_S12"].Text == "")
                {
                    txt_CurrentQty12.CssClass = "hide";
                    lbl_S12.CssClass = "hide";
                }
                else if (lbl_S12.Text == "0" && headerItem["h_S12"].Text != "")
                {
                    txt_CurrentQty12.CssClass = "hide";
                    lbl_S12.CssClass = "hide";
                }
                else { txt_CurrentQty12.CssClass = "textbox display"; lbl_S12.CssClass = "display"; }

                if (headerItem["h_S13"].Text == "")
                {
                    txt_CurrentQty13.CssClass = "hide";
                    lbl_S13.CssClass = "hide";
                }
                else if (lbl_S13.Text == "0" && headerItem["h_S13"].Text != "")
                {
                    txt_CurrentQty13.CssClass = "hide";
                    lbl_S13.CssClass = "hide";
                }

                else { txt_CurrentQty13.CssClass = "textbox display"; lbl_S13.CssClass = "display"; }

                if (headerItem["h_S14"].Text == "")
                {
                    txt_CurrentQty14.CssClass = "hide";
                    lbl_S14.CssClass = "hide";
                }
                else if (lbl_S14.Text == "0" && headerItem["h_S14"].Text != "")
                {
                    txt_CurrentQty14.CssClass = "hide";
                    lbl_S14.CssClass = "hide";
                }

                else { txt_CurrentQty14.CssClass = "textbox display"; lbl_S14.CssClass = "display"; }

                if (headerItem["h_S15"].Text == "")
                {
                    txt_CurrentQty15.CssClass = "hide";
                    lbl_S15.CssClass = "hide";
                }
                else if (lbl_S15.Text == "0" && headerItem["h_S15"].Text != "")
                {
                    txt_CurrentQty15.CssClass = "hide";
                    lbl_S15.CssClass = "hide";
                }

                else { txt_CurrentQty15.CssClass = "textbox display"; lbl_S15.CssClass = "display"; }


            }


        }


    }
    void changeHeaderTextOtherProcess(string sizeType, RadGrid gridName)
    {
        string str = string.Empty;
        str = "select * from size_ma where id='" + sizeType + "'";
        DataTable dtsize = new DataTable();
        dtsize = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dtsize.Rows.Count > 0)
        {
            GridHeaderItem headerItem = gridName.MasterTableView.GetItems(GridItemType.Header)[0] as GridHeaderItem;
            headerItem["h_S1"].Text = dtsize.Rows[0]["S1"].ToString();
            headerItem["h_S2"].Text = dtsize.Rows[0]["S2"].ToString();
            headerItem["h_S3"].Text = dtsize.Rows[0]["S3"].ToString();
            headerItem["h_S4"].Text = dtsize.Rows[0]["S4"].ToString();
            headerItem["h_S5"].Text = dtsize.Rows[0]["S5"].ToString();
            headerItem["h_S6"].Text = dtsize.Rows[0]["S6"].ToString();
            headerItem["h_S7"].Text = dtsize.Rows[0]["S7"].ToString();
            headerItem["h_S8"].Text = dtsize.Rows[0]["S8"].ToString();
            headerItem["h_S9"].Text = dtsize.Rows[0]["S9"].ToString();
            headerItem["h_S10"].Text = dtsize.Rows[0]["S10"].ToString();
            headerItem["h_S11"].Text = dtsize.Rows[0]["S11"].ToString();
            headerItem["h_S12"].Text = dtsize.Rows[0]["S12"].ToString();
            headerItem["h_S13"].Text = dtsize.Rows[0]["S13"].ToString();
            headerItem["h_S14"].Text = dtsize.Rows[0]["S14"].ToString();
            headerItem["h_S15"].Text = dtsize.Rows[0]["S15"].ToString();
            s1.Text = dtsize.Rows[0]["S1"].ToString();
            s2.Text = dtsize.Rows[0]["S2"].ToString();
            s3.Text = dtsize.Rows[0]["S3"].ToString();
            s4.Text = dtsize.Rows[0]["S4"].ToString();
            s5.Text = dtsize.Rows[0]["S5"].ToString();
            s6.Text = dtsize.Rows[0]["S6"].ToString();
            s7.Text = dtsize.Rows[0]["S7"].ToString();
            s8.Text = dtsize.Rows[0]["S8"].ToString();
            s9.Text = dtsize.Rows[0]["S9"].ToString();
            s10.Text = dtsize.Rows[0]["S10"].ToString();
            s11.Text = dtsize.Rows[0]["S11"].ToString();
            s12.Text = dtsize.Rows[0]["S12"].ToString();
            s13.Text = dtsize.Rows[0]["S13"].ToString();
            s14.Text = dtsize.Rows[0]["S14"].ToString();
            s15.Text = dtsize.Rows[0]["S15"].ToString();


            if (s1.Text == "")
            {
                s1.CssClass = "hide";
                lblTot_S1.CssClass = "hide";
            }
            else
            {
                s1.CssClass = "display";
                lblTot_S1.CssClass = "display";
            }


            if (s2.Text == "")
            {
                s2.CssClass = "hide";
                lblTot_S2.CssClass = "hide";
            }
            else
            {
                s2.CssClass = "display";
                lblTot_S2.CssClass = "display";
            }


            if (s3.Text == "")
            {
                s3.CssClass = "hide";
                lblTot_S3.CssClass = "hide";
            }
            else
            {
                s3.CssClass = "display";
                lblTot_S3.CssClass = "display";
            }


            if (s4.Text == "")
            {
                s4.CssClass = "hide";
                lblTot_S4.CssClass = "hide";
            }
            else
            {
                s4.CssClass = "display";
                lblTot_S4.CssClass = "display";
            }


            if (s5.Text == "")
            {
                s5.CssClass = "hide";
                lblTot_S5.CssClass = "hide";
            }
            else
            {
                s5.CssClass = "display";
                lblTot_S5.CssClass = "display";
            }


            if (s6.Text == "")
            {
                s6.CssClass = "hide";
                lblTot_S6.CssClass = "hide";
            }
            else
            {
                s6.CssClass = "display";
                lblTot_S6.CssClass = "display";
            }
            if (s7.Text == "")
            {
                s7.CssClass = "hide";
                lblTot_S7.CssClass = "hide";
            }
            else
            {
                s7.CssClass = "display";
                lblTot_S7.CssClass = "display";
            }
            if (s8.Text == "")
            {
                s8.CssClass = "hide";
                lblTot_S8.CssClass = "hide";
            }
            else
            {
                s8.CssClass = "display";
                lblTot_S8.CssClass = "display";
            }
            if (s9.Text == "")
            {
                s9.CssClass = "hide";
                lblTot_S9.CssClass = "hide";
            }
            else
            {
                s9.CssClass = "display";
                lblTot_S9.CssClass = "display";
            }
            if (s10.Text == "")
            {
                s10.CssClass = "hide";
                lblTot_S10.CssClass = "hide";
            }
            else
            {
                s10.CssClass = "display";
                lblTot_S10.CssClass = "display";
            }
            if (s11.Text == "")
            {
                s11.CssClass = "hide";
                lblTot_S11.CssClass = "hide";
            }
            else
            {
                s11.CssClass = "display";
                lblTot_S11.CssClass = "display";
            }
            if (s12.Text == "")
            {
                s12.CssClass = "hide";
                lblTot_S12.CssClass = "hide";
            }
            else
            {
                s12.CssClass = "display";
                lblTot_S12.CssClass = "display";
            }
            if (s13.Text == "")
            {
                s13.CssClass = "hide";
                lblTot_S13.CssClass = "hide";
            }
            else
            {
                s13.CssClass = "display";
                lblTot_S13.CssClass = "display";
            }
            if (s14.Text == "")
            {
                s14.CssClass = "hide";
                lblTot_S14.CssClass = "hide";
            }
            else
            {
                s14.CssClass = "display";
                lblTot_S14.CssClass = "display";
            }
            if (s15.Text == "")
            {
                s15.CssClass = "hide";
                lblTot_S15.CssClass = "hide";
            }
            else
            {
                s15.CssClass = "display";
                lblTot_S15.CssClass = "display";
            }


            for (int j = 0; j < gridName.Items.Count; j++)
            {
                TextBox txt_CurrentQty1 = (TextBox)gridName.Items[j].FindControl("txt_CurrentQty1");
                Label lbl_S1 = (Label)gridName.Items[j].FindControl("lbl_S1");

                TextBox txt_CurrentQty2 = (TextBox)gridName.Items[j].FindControl("txt_CurrentQty2");
                Label lbl_S2 = (Label)gridName.Items[j].FindControl("lbl_S2");

                TextBox txt_CurrentQty3 = (TextBox)gridName.Items[j].FindControl("txt_CurrentQty3");
                Label lbl_S3 = (Label)gridName.Items[j].FindControl("lbl_S3");

                TextBox txt_CurrentQty4 = (TextBox)gridName.Items[j].FindControl("txt_CurrentQty4");
                Label lbl_S4 = (Label)gridName.Items[j].FindControl("lbl_S4");

                TextBox txt_CurrentQty5 = (TextBox)gridName.Items[j].FindControl("txt_CurrentQty5");
                Label lbl_S5 = (Label)gridName.Items[j].FindControl("lbl_S5");

                TextBox txt_CurrentQty6 = (TextBox)gridName.Items[j].FindControl("txt_CurrentQty6");
                Label lbl_S6 = (Label)gridName.Items[j].FindControl("lbl_S6");

                TextBox txt_CurrentQty7 = (TextBox)gridName.Items[j].FindControl("txt_CurrentQty7");
                Label lbl_S7 = (Label)gridName.Items[j].FindControl("lbl_S7");

                TextBox txt_CurrentQty8 = (TextBox)gridName.Items[j].FindControl("txt_CurrentQty8");
                Label lbl_S8 = (Label)gridName.Items[j].FindControl("lbl_S8");

                TextBox txt_CurrentQty9 = (TextBox)gridName.Items[j].FindControl("txt_CurrentQty9");
                Label lbl_S9 = (Label)gridName.Items[j].FindControl("lbl_S9");

                TextBox txt_CurrentQty10 = (TextBox)gridName.Items[j].FindControl("txt_CurrentQty10");
                Label lbl_S10 = (Label)gridName.Items[j].FindControl("lbl_S10");

                TextBox txt_CurrentQty11 = (TextBox)gridName.Items[j].FindControl("txt_CurrentQty11");
                Label lbl_S11 = (Label)gridName.Items[j].FindControl("lbl_S11");

                TextBox txt_CurrentQty12 = (TextBox)gridName.Items[j].FindControl("txt_CurrentQty12");
                Label lbl_S12 = (Label)gridName.Items[j].FindControl("lbl_S12");

                TextBox txt_CurrentQty13 = (TextBox)gridName.Items[j].FindControl("txt_CurrentQty13");
                Label lbl_S13 = (Label)gridName.Items[j].FindControl("lbl_S13");

                TextBox txt_CurrentQty14 = (TextBox)gridName.Items[j].FindControl("txt_CurrentQty14");
                Label lbl_S14 = (Label)gridName.Items[j].FindControl("lbl_S14");

                TextBox txt_CurrentQty15 = (TextBox)gridName.Items[j].FindControl("txt_CurrentQty15");
                Label lbl_S15 = (Label)gridName.Items[j].FindControl("lbl_S15");



                if (headerItem["h_S1"].Text == "")
                {
                    txt_CurrentQty1.CssClass = "hide";
                    lbl_S1.CssClass = "hide";

                }
                else if (lbl_S1.Text == "0" && headerItem["h_S1"].Text != "")
                {
                    txt_CurrentQty1.CssClass = "hide";
                    lbl_S1.CssClass = "hide";

                }
                else
                {
                    txt_CurrentQty1.CssClass = "textbox display";
                    lbl_S1.CssClass = "display";

                }
                if (headerItem["h_S2"].Text == "")
                {
                    txt_CurrentQty2.CssClass = "hide";
                    lbl_S2.CssClass = "hide";

                }
                else if (lbl_S2.Text == "0" && headerItem["h_S2"].Text != "")
                {
                    txt_CurrentQty2.CssClass = "hide";
                    lbl_S2.CssClass = "hide";

                }

                else
                {
                    txt_CurrentQty2.CssClass = "textbox display";
                    lbl_S2.CssClass = "display";

                }


                if (headerItem["h_S3"].Text == "")
                {
                    txt_CurrentQty3.CssClass = "hide";
                    lbl_S3.CssClass = "hide";

                }
                else if (lbl_S3.Text == "0" && headerItem["h_S3"].Text != "")
                {
                    txt_CurrentQty3.CssClass = "hide";
                    lbl_S3.CssClass = "hide";

                }

                else { txt_CurrentQty3.CssClass = "textbox display"; lbl_S3.CssClass = "display"; }

                if (headerItem["h_S4"].Text == "")
                {
                    txt_CurrentQty4.CssClass = "hide";
                    lbl_S4.CssClass = "hide";

                }
                else if (lbl_S4.Text == "0" && headerItem["h_S4"].Text != "")
                {
                    txt_CurrentQty4.CssClass = "hide";
                    lbl_S4.CssClass = "hide";

                }

                else { txt_CurrentQty4.CssClass = "textbox display"; lbl_S4.CssClass = "display"; }

                if (headerItem["h_S5"].Text == "")
                {
                    txt_CurrentQty5.CssClass = "hide";
                    lbl_S5.CssClass = "hide";

                }
                else if (lbl_S5.Text == "0" && headerItem["h_S5"].Text != "")
                {
                    txt_CurrentQty5.CssClass = "hide";
                    lbl_S5.CssClass = "hide";

                }

                else { txt_CurrentQty5.CssClass = "textbox display"; lbl_S5.CssClass = "display"; }

                if (headerItem["h_S6"].Text == "")
                {

                    txt_CurrentQty6.CssClass = "hide";
                    lbl_S6.CssClass = "hide";

                }
                else if (lbl_S6.Text == "0" && headerItem["h_S6"].Text != "")
                {
                    txt_CurrentQty6.CssClass = "hide";
                    lbl_S6.CssClass = "hide";

                }
                else { txt_CurrentQty6.CssClass = "textbox display"; lbl_S6.CssClass = "display"; }

                if (headerItem["h_S7"].Text == "")
                {
                    txt_CurrentQty7.CssClass = "hide";
                    lbl_S7.CssClass = "hide";

                }
                else if (lbl_S7.Text == "0" && headerItem["h_S7"].Text != "")
                {
                    txt_CurrentQty7.CssClass = "hide";
                    lbl_S7.CssClass = "hide";


                }

                else { txt_CurrentQty7.CssClass = "textbox display"; lbl_S7.CssClass = "display"; }

                if (headerItem["h_S8"].Text == "")
                {
                    txt_CurrentQty8.CssClass = "hide";
                    lbl_S8.CssClass = "hide";

                }
                else if (lbl_S8.Text == "0" && headerItem["h_S8"].Text != "")
                {
                    txt_CurrentQty8.CssClass = "hide";
                    lbl_S8.CssClass = "hide";

                }
                else { txt_CurrentQty8.CssClass = "textbox display"; lbl_S8.CssClass = "display"; }

                if (headerItem["h_S9"].Text == "")
                {
                    txt_CurrentQty9.CssClass = "hide";
                    lbl_S9.CssClass = "hide";

                }
                else if (lbl_S9.Text == "0" && headerItem["h_S9"].Text != "")
                {
                    txt_CurrentQty9.CssClass = "hide";
                    lbl_S9.CssClass = "hide";

                }

                else { txt_CurrentQty9.CssClass = "textbox display"; lbl_S9.CssClass = "display"; }

                if (headerItem["h_S10"].Text == "")
                {
                    txt_CurrentQty10.CssClass = "hide";
                    lbl_S10.CssClass = "hide";

                }
                else if (lbl_S10.Text == "0" && headerItem["h_S10"].Text != "")
                {
                    txt_CurrentQty10.CssClass = "hide";
                    lbl_S10.CssClass = "hide";

                }
                else { txt_CurrentQty10.CssClass = "textbox display"; lbl_S10.CssClass = "display"; }

                if (headerItem["h_S11"].Text == "")
                {
                    txt_CurrentQty11.CssClass = "hide";
                    lbl_S11.CssClass = "hide";

                }
                else if (lbl_S11.Text == "0" && headerItem["h_S11"].Text != "")
                {
                    txt_CurrentQty11.CssClass = "hide";
                    lbl_S11.CssClass = "hide";

                }

                else { txt_CurrentQty11.CssClass = "textbox display"; lbl_S11.CssClass = "display"; }

                if (headerItem["h_S12"].Text == "")
                {
                    txt_CurrentQty12.CssClass = "hide";
                    lbl_S12.CssClass = "hide";

                }
                else if (lbl_S12.Text == "0" && headerItem["h_S12"].Text != "")
                {
                    txt_CurrentQty12.CssClass = "hide";
                    lbl_S12.CssClass = "hide";

                }
                else { txt_CurrentQty12.CssClass = "textbox display"; lbl_S12.CssClass = "display"; }

                if (headerItem["h_S13"].Text == "")
                {
                    txt_CurrentQty13.CssClass = "hide";
                    lbl_S13.CssClass = "hide";

                }
                else if (lbl_S13.Text == "0" && headerItem["h_S13"].Text != "")
                {
                    txt_CurrentQty13.CssClass = "hide";
                    lbl_S13.CssClass = "hide";

                }

                else { txt_CurrentQty13.CssClass = "textbox display"; lbl_S13.CssClass = "display"; }

                if (headerItem["h_S14"].Text == "")
                {
                    txt_CurrentQty14.CssClass = "hide";
                    lbl_S14.CssClass = "hide";

                }
                else if (lbl_S14.Text == "0" && headerItem["h_S14"].Text != "")
                {
                    txt_CurrentQty14.CssClass = "hide";
                    lbl_S14.CssClass = "hide";

                }

                else { txt_CurrentQty14.CssClass = "textbox display"; lbl_S14.CssClass = "display"; }

                if (headerItem["h_S15"].Text == "")
                {
                    txt_CurrentQty15.CssClass = "hide";
                    lbl_S15.CssClass = "hide";

                }
                else if (lbl_S15.Text == "0" && headerItem["h_S15"].Text != "")
                {
                    txt_CurrentQty15.CssClass = "hide";
                    lbl_S15.CssClass = "hide";

                }

                else { txt_CurrentQty15.CssClass = "textbox display"; lbl_S15.CssClass = "display"; }
            }
        }
    }
    void changeHeaderTextUpdate(string sizeType)
    {
        string str = string.Empty;
        str = "select * from size_ma where id='" + sizeType + "'";
        DataTable dtsize = new DataTable();
        dtsize = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dtsize.Rows.Count > 0)
        {
            GridHeaderItem headerItem = Gv_Update.MasterTableView.GetItems(GridItemType.Header)[0] as GridHeaderItem;
            headerItem["h_S1"].Text = dtsize.Rows[0]["S1"].ToString();
            headerItem["h_S2"].Text = dtsize.Rows[0]["S2"].ToString();
            headerItem["h_S3"].Text = dtsize.Rows[0]["S3"].ToString();
            headerItem["h_S4"].Text = dtsize.Rows[0]["S4"].ToString();
            headerItem["h_S5"].Text = dtsize.Rows[0]["S5"].ToString();
            headerItem["h_S6"].Text = dtsize.Rows[0]["S6"].ToString();
            headerItem["h_S7"].Text = dtsize.Rows[0]["S7"].ToString();
            headerItem["h_S8"].Text = dtsize.Rows[0]["S8"].ToString();
            headerItem["h_S9"].Text = dtsize.Rows[0]["S9"].ToString();
            headerItem["h_S10"].Text = dtsize.Rows[0]["S10"].ToString();
            headerItem["h_S11"].Text = dtsize.Rows[0]["S11"].ToString();
            headerItem["h_S12"].Text = dtsize.Rows[0]["S12"].ToString();
            headerItem["h_S13"].Text = dtsize.Rows[0]["S13"].ToString();
            headerItem["h_S14"].Text = dtsize.Rows[0]["S14"].ToString();
            headerItem["h_S15"].Text = dtsize.Rows[0]["S15"].ToString();


            for (int j = 0; j < Gv_Update.Items.Count; j++)
            {
                TextBox txt_CurrentQty1 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty1");
                Label lbl_S1 = (Label)Gv_Update.Items[j].FindControl("lbl_S1");

                TextBox txt_CurrentQty2 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty2");
                Label lbl_S2 = (Label)Gv_Update.Items[j].FindControl("lbl_S2");

                TextBox txt_CurrentQty3 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty3");
                Label lbl_S3 = (Label)Gv_Update.Items[j].FindControl("lbl_S3");

                TextBox txt_CurrentQty4 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty4");
                Label lbl_S4 = (Label)Gv_Update.Items[j].FindControl("lbl_S4");

                TextBox txt_CurrentQty5 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty5");
                Label lbl_S5 = (Label)Gv_Update.Items[j].FindControl("lbl_S5");

                TextBox txt_CurrentQty6 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty6");
                Label lbl_S6 = (Label)Gv_Update.Items[j].FindControl("lbl_S6");

                TextBox txt_CurrentQty7 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty7");
                Label lbl_S7 = (Label)Gv_Update.Items[j].FindControl("lbl_S7");

                TextBox txt_CurrentQty8 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty8");
                Label lbl_S8 = (Label)Gv_Update.Items[j].FindControl("lbl_S8");

                TextBox txt_CurrentQty9 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty9");
                Label lbl_S9 = (Label)Gv_Update.Items[j].FindControl("lbl_S9");

                TextBox txt_CurrentQty10 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty10");
                Label lbl_S10 = (Label)Gv_Update.Items[j].FindControl("lbl_S10");

                TextBox txt_CurrentQty11 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty11");
                Label lbl_S11 = (Label)Gv_Update.Items[j].FindControl("lbl_S11");

                TextBox txt_CurrentQty12 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty12");
                Label lbl_S12 = (Label)Gv_Update.Items[j].FindControl("lbl_S12");

                TextBox txt_CurrentQty13 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty13");
                Label lbl_S13 = (Label)Gv_Update.Items[j].FindControl("lbl_S13");

                TextBox txt_CurrentQty14 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty14");
                Label lbl_S14 = (Label)Gv_Update.Items[j].FindControl("lbl_S14");

                TextBox txt_CurrentQty15 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty15");
                Label lbl_S15 = (Label)Gv_Update.Items[j].FindControl("lbl_S15");

                if (headerItem["h_S1"].Text == "")
                {
                    txt_CurrentQty1.CssClass = "hide";
                    lbl_S1.CssClass = "hide";
                }
                else if (lbl_S1.Text == "0" && headerItem["h_S1"].Text != "")
                {
                    txt_CurrentQty1.CssClass = "hide";
                    lbl_S1.CssClass = "hide";
                }
                else
                { txt_CurrentQty1.CssClass = "textbox display"; lbl_S1.CssClass = "display"; }

                if (headerItem["h_S2"].Text == "")
                {
                    txt_CurrentQty2.CssClass = "hide";
                    lbl_S2.CssClass = "hide";
                }
                else if (lbl_S2.Text == "0" && headerItem["h_S2"].Text != "")
                {
                    txt_CurrentQty2.CssClass = "hide";
                    lbl_S2.CssClass = "hide";
                }

                else { txt_CurrentQty2.CssClass = "textbox display"; lbl_S2.CssClass = "display"; }


                if (headerItem["h_S3"].Text == "")
                {
                    txt_CurrentQty3.CssClass = "hide";
                    lbl_S3.CssClass = "hide";
                }
                else if (lbl_S3.Text == "0" && headerItem["h_S3"].Text != "")
                {
                    txt_CurrentQty3.CssClass = "hide";
                    lbl_S3.CssClass = "hide";
                }

                else { txt_CurrentQty3.CssClass = "textbox display"; lbl_S3.CssClass = "display"; }

                if (headerItem["h_S4"].Text == "")
                {
                    txt_CurrentQty4.CssClass = "hide";
                    lbl_S4.CssClass = "hide";
                }
                else if (lbl_S4.Text == "0" && headerItem["h_S4"].Text != "")
                {
                    txt_CurrentQty4.CssClass = "hide";
                    lbl_S4.CssClass = "hide";
                }

                else { txt_CurrentQty4.CssClass = "textbox display"; lbl_S4.CssClass = "display"; }

                if (headerItem["h_S5"].Text == "")
                {
                    txt_CurrentQty5.CssClass = "hide";
                    lbl_S5.CssClass = "hide";
                }
                else if (lbl_S5.Text == "0" && headerItem["h_S5"].Text != "")
                {
                    txt_CurrentQty5.CssClass = "hide";
                    lbl_S5.CssClass = "hide";
                }

                else { txt_CurrentQty5.CssClass = "textbox display"; lbl_S5.CssClass = "display"; }

                if (headerItem["h_S6"].Text == "")
                {

                    txt_CurrentQty6.CssClass = "hide";
                    lbl_S6.CssClass = "hide";
                }
                else if (lbl_S6.Text == "0" && headerItem["h_S6"].Text != "")
                {
                    txt_CurrentQty6.CssClass = "hide";
                    lbl_S6.CssClass = "hide";
                }
                else { txt_CurrentQty6.CssClass = "textbox display"; lbl_S6.CssClass = "display"; }

                if (headerItem["h_S7"].Text == "")
                {
                    txt_CurrentQty7.CssClass = "hide";
                    lbl_S7.CssClass = "hide";
                }
                else if (lbl_S7.Text == "0" && headerItem["h_S7"].Text != "")
                {
                    txt_CurrentQty7.CssClass = "hide";
                    lbl_S7.CssClass = "hide";
                }

                else { txt_CurrentQty7.CssClass = "textbox display"; lbl_S7.CssClass = "display"; }

                if (headerItem["h_S8"].Text == "")
                {
                    txt_CurrentQty8.CssClass = "hide";
                    lbl_S8.CssClass = "hide";
                }
                else if (lbl_S8.Text == "0" && headerItem["h_S8"].Text != "")
                {
                    txt_CurrentQty8.CssClass = "hide";
                    lbl_S8.CssClass = "hide";
                }
                else { txt_CurrentQty8.CssClass = "textbox display"; lbl_S8.CssClass = "display"; }

                if (headerItem["h_S9"].Text == "")
                {
                    txt_CurrentQty9.CssClass = "hide";
                    lbl_S9.CssClass = "hide";
                }
                else if (lbl_S9.Text == "0" && headerItem["h_S9"].Text != "")
                {
                    txt_CurrentQty9.CssClass = "hide";
                    lbl_S9.CssClass = "hide";
                }

                else { txt_CurrentQty9.CssClass = "textbox display"; lbl_S9.CssClass = "display"; }

                if (headerItem["h_S10"].Text == "")
                {
                    txt_CurrentQty10.CssClass = "hide";
                    lbl_S10.CssClass = "hide";
                }
                else if (lbl_S10.Text == "0" && headerItem["h_S10"].Text != "")
                {
                    txt_CurrentQty10.CssClass = "hide";
                    lbl_S10.CssClass = "hide";
                }
                else { txt_CurrentQty10.CssClass = "textbox display"; lbl_S10.CssClass = "display"; }

                if (headerItem["h_S11"].Text == "")
                {
                    txt_CurrentQty11.CssClass = "hide";
                    lbl_S11.CssClass = "hide";
                }
                else if (lbl_S11.Text == "0" && headerItem["h_S11"].Text != "")
                {
                    txt_CurrentQty11.CssClass = "hide";
                    lbl_S11.CssClass = "hide";
                }

                else { txt_CurrentQty11.CssClass = "textbox display"; lbl_S11.CssClass = "display"; }

                if (headerItem["h_S12"].Text == "")
                {
                    txt_CurrentQty12.CssClass = "hide";
                    lbl_S12.CssClass = "hide";
                }
                else if (lbl_S12.Text == "0" && headerItem["h_S12"].Text != "")
                {
                    txt_CurrentQty12.CssClass = "hide";
                    lbl_S12.CssClass = "hide";
                }
                else { txt_CurrentQty12.CssClass = "textbox display"; lbl_S12.CssClass = "display"; }

                if (headerItem["h_S13"].Text == "")
                {
                    txt_CurrentQty13.CssClass = "hide";
                    lbl_S13.CssClass = "hide";
                }
                else if (lbl_S13.Text == "0" && headerItem["h_S13"].Text != "")
                {
                    txt_CurrentQty13.CssClass = "hide";
                    lbl_S13.CssClass = "hide";
                }

                else { txt_CurrentQty13.CssClass = "textbox display"; lbl_S13.CssClass = "display"; }

                if (headerItem["h_S14"].Text == "")
                {
                    txt_CurrentQty14.CssClass = "hide";
                    lbl_S14.CssClass = "hide";
                }
                else if (lbl_S14.Text == "0" && headerItem["h_S14"].Text != "")
                {
                    txt_CurrentQty14.CssClass = "hide";
                    lbl_S14.CssClass = "hide";
                }

                else { txt_CurrentQty14.CssClass = "textbox display"; lbl_S14.CssClass = "display"; }

                if (headerItem["h_S15"].Text == "")
                {
                    txt_CurrentQty15.CssClass = "hide";
                    lbl_S15.CssClass = "hide";
                }
                else if (lbl_S15.Text == "0" && headerItem["h_S15"].Text != "")
                {
                    txt_CurrentQty15.CssClass = "hide";
                    lbl_S15.CssClass = "hide";
                }

                else { txt_CurrentQty15.CssClass = "textbox display"; lbl_S15.CssClass = "display"; }

            }
        }


    }
    #endregion

    void BindHeaderText(DataTable dt)
    {
        string edp_number = string.Empty;
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (edp_number == "")
            {
                edp_number = dt.Rows[i]["edp_number"].ToString();
            }
            else
            {
                edp_number = edp_number + "," + dt.Rows[i]["edp_number"].ToString();
            }

            DataTable dtsize = GetSizeID(edp_number);
            if (dtsize.Rows.Count > 0)
            {
                if (lblMode.Text == "Add Mode")
                {
                    changeHeaderTextOtherProcess(dtsize.Rows[0]["size_type"].ToString(), gv_ProdSizeEntry);
                }
                else
                {
                    changeHeaderTextOtherProcess(dtsize.Rows[0]["size_type"].ToString(), Gv_Update);
                }
            }

        }
    }

    void BindHeaderTextUpdate(DataTable dt)
    {
        string edp_number = string.Empty;
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (edp_number == "")
            {
                edp_number = dt.Rows[i]["edp_number"].ToString();
            }
            else
            {
                edp_number = edp_number + "," + dt.Rows[i]["edp_number"].ToString();
            }
        }
        DataTable dtsize = GetSizeID(edp_number);
        if (dtsize.Rows.Count > 0)
            changeHeaderTextUpdate(dtsize.Rows[0]["size_type"].ToString());
    }

    protected void gv_ProdSizeEntry_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        //GridHeaderItem headerItem = (GridHeaderItem)gv_ProdSizeEntry.MasterTableView.GetItems(GridItemType.Header)[0];
        //CheckBox chkselectall = (CheckBox)headerItem.FindControl("chkselectall");
        //chkselectall.Attributes.Add("onchange", "check_All('"+this+"')");
    }

    protected void gv_ProdSizeEntry_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem itemS = (GridDataItem)e.Item;

            TextBox txt_CurrentQty1 = (TextBox)itemS.FindControl("txt_CurrentQty1");
            txt_CurrentQty1.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty2 = (TextBox)itemS.FindControl("txt_CurrentQty2");
            txt_CurrentQty2.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty3 = (TextBox)itemS.FindControl("txt_CurrentQty3");
            txt_CurrentQty3.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty4 = (TextBox)itemS.FindControl("txt_CurrentQty4");
            txt_CurrentQty4.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty5 = (TextBox)itemS.FindControl("txt_CurrentQty5");
            txt_CurrentQty5.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty6 = (TextBox)itemS.FindControl("txt_CurrentQty6");
            txt_CurrentQty6.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty7 = (TextBox)itemS.FindControl("txt_CurrentQty7");
            txt_CurrentQty7.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty8 = (TextBox)itemS.FindControl("txt_CurrentQty8");
            txt_CurrentQty8.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty9 = (TextBox)itemS.FindControl("txt_CurrentQty9");
            txt_CurrentQty9.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty10 = (TextBox)itemS.FindControl("txt_CurrentQty10");
            txt_CurrentQty10.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty11 = (TextBox)itemS.FindControl("txt_CurrentQty11");
            txt_CurrentQty11.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty12 = (TextBox)itemS.FindControl("txt_CurrentQty12");
            txt_CurrentQty12.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty13 = (TextBox)itemS.FindControl("txt_CurrentQty13");
            txt_CurrentQty13.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty14 = (TextBox)itemS.FindControl("txt_CurrentQty14");
            txt_CurrentQty14.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty15 = (TextBox)itemS.FindControl("txt_CurrentQty15");
            txt_CurrentQty15.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");
            CheckBox chkselect = (CheckBox)itemS.FindControl("chkselect");
            chkselect.Attributes.Add("onchange", "check('" + itemS.ItemIndex + "')");
            //CheckBox chkselectall = (CheckBox)itemS.FindControl("chkselectall");

            //chkselectall.Attributes.Add("onchange", "checkAll('" + itemS.ItemIndex + "')");
            //CheckBox chkselect = (CheckBox)itemS.FindControl("chkselect");
            //chkselect.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

        }
    }

    public void Insert()
    {
        if (lblMode.Text == "Add Mode")
        {
            if (lblchallanno.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Challan Number Can Not Be Blank');", true);
                return;
            }
            SessionCheck();
            if (CheckGridIfBlank(gv_ProdSizeEntry) == true)
            {
                if (lblordername.Text.ToUpper() == "CUTTING ORDER" || lblordername.Text.ToUpper() == "CUTTING ORDER (TOP)" || lblordername.Text.ToUpper() == "CUTTING ORDER (SIZE SET)")
                {
                    //  BindGrid(Session["CookieConnection"].ToString(), lblKeyNo.Text, lblordername.Text);
                    BindGrid_PP(lblKeyNo.Text, lblordername.Text);
                    imgsave.Enabled = false;
                    ShowUserInfoModalPopUp.Show();
                }
            }
        }
        else  //Edit Mode
        {
            SessionCheck();
            if (CheckGridIfBlank(Gv_Update) == true)
            {
                if (lblKeyNo.Text != "")
                {
                    if (lblordername.Text.ToUpper() == "CUTTING ORDER" || lblordername.Text.ToUpper() == "CUTTING ORDER (TOP)" || lblordername.Text.ToUpper() == "CUTTING ORDER (SIZE SET)")
                    {
                        if (ViewState["dtfinal"] != null)
                        {
                            DataTable dt = (DataTable)ViewState["dtfinal"];
                            // changeHeaderTextUpdate(dt.Rows[0]["Size_Type"].ToString());
                            BindHeaderText(dt);
                            /// BindGrid(Session["CookieConnection"].ToString(), lblKeyNo.Text, lblordername.Text);
                            BindGrid_PP(lblKeyNo.Text, lblordername.Text);
                            imgsave.Enabled = false;
                            ShowUserInfoModalPopUp.Show();
                        }

                    }
                }
            }
        }
    }

    void SessionCheck()
    {
        if (Session.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Session Expired!Please Re-Login To continue');", true);
            return;
        }
    }

    bool CheckGridIfBlank(RadGrid grdGrid)
    {
        bool flag = false;
        SessionCheck();
        for (int i = 0; i < grdGrid.Items.Count; i++)
        {
            TextBox txt_CurrentQty1 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty1");
            TextBox txt_CurrentQty2 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty2");
            TextBox txt_CurrentQty3 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty3");
            TextBox txt_CurrentQty4 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty4");
            TextBox txt_CurrentQty5 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty5");
            TextBox txt_CurrentQty6 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty6");
            TextBox txt_CurrentQty7 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty7");
            TextBox txt_CurrentQty8 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty8");
            TextBox txt_CurrentQty9 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty9");
            TextBox txt_CurrentQty10 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty10");
            TextBox txt_CurrentQty11 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty11");
            TextBox txt_CurrentQty12 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty12");
            TextBox txt_CurrentQty13 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty13");
            TextBox txt_CurrentQty14 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty14");
            TextBox txt_CurrentQty15 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty15");
            Label lbl_S1 = (Label)grdGrid.Items[i].FindControl("lbl_S1");
            Label lbl_S2 = (Label)grdGrid.Items[i].FindControl("lbl_S2");
            Label lbl_S3 = (Label)grdGrid.Items[i].FindControl("lbl_S3");
            Label lbl_S4 = (Label)grdGrid.Items[i].FindControl("lbl_S4");
            Label lbl_S5 = (Label)grdGrid.Items[i].FindControl("lbl_S5");
            Label lbl_S6 = (Label)grdGrid.Items[i].FindControl("lbl_S6");
            Label lbl_S7 = (Label)grdGrid.Items[i].FindControl("lbl_S7");
            Label lbl_S8 = (Label)grdGrid.Items[i].FindControl("lbl_S8");
            Label lbl_S9 = (Label)grdGrid.Items[i].FindControl("lbl_S9");
            Label lbl_S10 = (Label)grdGrid.Items[i].FindControl("lbl_S10");
            Label lbl_S11 = (Label)grdGrid.Items[i].FindControl("lbl_S11");
            Label lbl_S12 = (Label)grdGrid.Items[i].FindControl("lbl_S12");
            Label lbl_S13 = (Label)grdGrid.Items[i].FindControl("lbl_S13");
            Label lbl_S14 = (Label)grdGrid.Items[i].FindControl("lbl_S14");
            Label lbl_S15 = (Label)grdGrid.Items[i].FindControl("lbl_S15");
            if ((txt_CurrentQty1.Text != "0" && txt_CurrentQty1.Text.Trim() != "") || (txt_CurrentQty2.Text != "0" && txt_CurrentQty2.Text.Trim() != "") || (txt_CurrentQty3.Text != "0" && txt_CurrentQty3.Text.Trim() != "") || (txt_CurrentQty4.Text != "0" && txt_CurrentQty4.Text.Trim() != "") || (txt_CurrentQty5.Text != "0" && txt_CurrentQty5.Text.Trim() != "") || (txt_CurrentQty6.Text != "0" && txt_CurrentQty6.Text.Trim() != "") || (txt_CurrentQty7.Text != "0" && txt_CurrentQty7.Text.Trim() != "") || (txt_CurrentQty8.Text != "0" && txt_CurrentQty8.Text.Trim() != "") || (txt_CurrentQty9.Text != "0" && txt_CurrentQty9.Text.Trim() != "") || (txt_CurrentQty10.Text != "0" && txt_CurrentQty10.Text.Trim() != "") || (txt_CurrentQty11.Text != "0" && txt_CurrentQty11.Text.Trim() != "") || (txt_CurrentQty12.Text != "0" && txt_CurrentQty12.Text.Trim() != "") || (txt_CurrentQty13.Text != "0" && txt_CurrentQty13.Text.Trim() != "") || (txt_CurrentQty14.Text != "0" && txt_CurrentQty14.Text.Trim() != "") || (txt_CurrentQty15.Text != "0" && txt_CurrentQty15.Text.Trim() != ""))
            {
                if ((Regex.IsMatch(txt_CurrentQty1.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty1.Text) > 0) || (Regex.IsMatch(txt_CurrentQty2.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty2.Text) > 0) || (Regex.IsMatch(txt_CurrentQty3.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty3.Text) > 0) || (Regex.IsMatch(txt_CurrentQty4.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty4.Text) > 0) || (Regex.IsMatch(txt_CurrentQty5.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty5.Text) > 0) || (Regex.IsMatch(txt_CurrentQty6.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty6.Text) > 0) || (Regex.IsMatch(txt_CurrentQty7.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty7.Text) > 0) || (Regex.IsMatch(txt_CurrentQty8.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty8.Text) > 0) || (Regex.IsMatch(txt_CurrentQty9.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty9.Text) > 0) || (Regex.IsMatch(txt_CurrentQty10.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty10.Text) > 0) || (Regex.IsMatch(txt_CurrentQty11.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty11.Text) > 0) || (Regex.IsMatch(txt_CurrentQty12.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty12.Text) > 0) || (Regex.IsMatch(txt_CurrentQty13.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty13.Text) > 0) || (Regex.IsMatch(txt_CurrentQty14.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty14.Text) > 0) || (Regex.IsMatch(txt_CurrentQty15.Text, "[ ^ 0-9]") && Convert.ToInt32(txt_CurrentQty15.Text) > 0))
                {
                    flag = true;
                }
                else
                {
                    return false;
                }
                if ((Convert.ToInt32(lbl_S1.Text) >= Convert.ToInt32((txt_CurrentQty1.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty1.Text))) || (Convert.ToInt32(lbl_S2.Text) >= Convert.ToInt32((txt_CurrentQty2.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty2.Text))) || (Convert.ToInt32(lbl_S3.Text) >= Convert.ToInt32((txt_CurrentQty3.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty3.Text))) || (Convert.ToInt32(lbl_S4.Text) >= Convert.ToInt32((txt_CurrentQty4.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty4.Text))) || (Convert.ToInt32(lbl_S5.Text) >= Convert.ToInt32((txt_CurrentQty5.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty5.Text))) || (Convert.ToInt32(lbl_S6.Text) >= Convert.ToInt32((txt_CurrentQty6.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty6.Text))) || (Convert.ToInt32(lbl_S7.Text) >= Convert.ToInt32((txt_CurrentQty7.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty7.Text))) || (Convert.ToInt32(lbl_S8.Text) >= Convert.ToInt32((txt_CurrentQty8.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty8.Text))) || (Convert.ToInt32(lbl_S9.Text) >= Convert.ToInt32((txt_CurrentQty9.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty9.Text))) || (Convert.ToInt32(lbl_S10.Text) >= Convert.ToInt32((txt_CurrentQty10.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty10.Text))) || (Convert.ToInt32(lbl_S11.Text) >= Convert.ToInt32((txt_CurrentQty11.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty11.Text))) || (Convert.ToInt32(lbl_S12.Text) >= Convert.ToInt32((txt_CurrentQty12.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty12.Text))) || (Convert.ToInt32(lbl_S2.Text) >= Convert.ToInt32((txt_CurrentQty13.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty13.Text))) || (Convert.ToInt32(lbl_S14.Text) >= Convert.ToInt32((txt_CurrentQty14.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty14.Text))) || (Convert.ToInt32(lbl_S15.Text) >= Convert.ToInt32((txt_CurrentQty15.Text == "") ? 0 : Convert.ToInt32(txt_CurrentQty15.Text))))
                    flag = true;
                else
                {
                    flag = false;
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

    void GenerateChallanNo(string compcode, string date, string keyNo, string processType)
    {
        string str = string.Empty;
        string party = ddlJobber.SelectedValue;
        str = "select [dbo].[OL_Fun_Generate_Chalan_Order_NoOrder] ('" + compcode + "','" + date + "', '" + keyNo + "','" + processType + "'," + party + ") ChalanNo";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
            lblchallanno.Text = dt.Rows[0]["ChalanNo"].ToString();
    }

    bool SaveFlag(string status)
    {
        if (status == "1")
            return true;
        else
            return false;
    }

    protected void chkselect_CheckedChanged(object sender, EventArgs e)
    {
        lblTot_S1.Text = "";
        CheckBox chkselect = (CheckBox)sender;
        GridDataItem gv_Item = (GridDataItem)chkselect.NamingContainer;
        Label lbl_S1 = (Label)gv_Item.FindControl("lbl_S1");
        Label lbl_S2 = (Label)gv_Item.FindControl("lbl_S2");
        Label lbl_S3 = (Label)gv_Item.FindControl("lbl_S3");
        Label lbl_S4 = (Label)gv_Item.FindControl("lbl_S4");
        Label lbl_S5 = (Label)gv_Item.FindControl("lbl_S5");
        Label lbl_S6 = (Label)gv_Item.FindControl("lbl_S6");
        Label lbl_S7 = (Label)gv_Item.FindControl("lbl_S7");
        Label lbl_S8 = (Label)gv_Item.FindControl("lbl_S8");
        Label lbl_S9 = (Label)gv_Item.FindControl("lbl_S9");
        Label lbl_S10 = (Label)gv_Item.FindControl("lbl_S10");
        Label lbl_S11 = (Label)gv_Item.FindControl("lbl_S11");
        Label lbl_S12 = (Label)gv_Item.FindControl("lbl_S12");
        Label lbl_S13 = (Label)gv_Item.FindControl("lbl_S13");
        Label lbl_S14 = (Label)gv_Item.FindControl("lbl_S14");
        Label lbl_S15 = (Label)gv_Item.FindControl("lbl_S15");
        Label lbl_BalCurrent = (Label)gv_Item.FindControl("lbl_BalCurrent");
        TextBox txt_CurrentQty1 = (TextBox)gv_Item.FindControl("txt_CurrentQty1");
        TextBox txt_CurrentQty2 = (TextBox)gv_Item.FindControl("txt_CurrentQty2");
        TextBox txt_CurrentQty3 = (TextBox)gv_Item.FindControl("txt_CurrentQty3");
        TextBox txt_CurrentQty4 = (TextBox)gv_Item.FindControl("txt_CurrentQty4");
        TextBox txt_CurrentQty5 = (TextBox)gv_Item.FindControl("txt_CurrentQty5");
        TextBox txt_CurrentQty6 = (TextBox)gv_Item.FindControl("txt_CurrentQty6");
        TextBox txt_CurrentQty7 = (TextBox)gv_Item.FindControl("txt_CurrentQty7");
        TextBox txt_CurrentQty8 = (TextBox)gv_Item.FindControl("txt_CurrentQty8");
        TextBox txt_CurrentQty9 = (TextBox)gv_Item.FindControl("txt_CurrentQty9");
        TextBox txt_CurrentQty10 = (TextBox)gv_Item.FindControl("txt_CurrentQty10");
        TextBox txt_CurrentQty11 = (TextBox)gv_Item.FindControl("txt_CurrentQty11");
        TextBox txt_CurrentQty12 = (TextBox)gv_Item.FindControl("txt_CurrentQty12");
        TextBox txt_CurrentQty13 = (TextBox)gv_Item.FindControl("txt_CurrentQty13");
        TextBox txt_CurrentQty14 = (TextBox)gv_Item.FindControl("txt_CurrentQty14");
        TextBox txt_CurrentQty15 = (TextBox)gv_Item.FindControl("txt_CurrentQty15");
        int total = 0;
        if (chkselect.Checked == true)
        {

            if (lbl_S1.Text != "")
                txt_CurrentQty1.Text = lbl_S1.Text;

            if (lbl_S2.Text != "")
                txt_CurrentQty2.Text = lbl_S2.Text;

            if (lbl_S3.Text != "")
                txt_CurrentQty3.Text = lbl_S3.Text;

            if (lbl_S4.Text != "")
                txt_CurrentQty4.Text = lbl_S4.Text;

            if (lbl_S5.Text != "")
                txt_CurrentQty5.Text = lbl_S5.Text;

            if (lbl_S6.Text != "")
                txt_CurrentQty6.Text = lbl_S6.Text;

            if (lbl_S7.Text != "")
                txt_CurrentQty7.Text = lbl_S7.Text;

            if (lbl_S8.Text != "")
                txt_CurrentQty8.Text = lbl_S8.Text;

            if (lbl_S9.Text != "")
                txt_CurrentQty9.Text = lbl_S9.Text;

            if (lbl_S10.Text != "")
                txt_CurrentQty10.Text = lbl_S10.Text;

            if (lbl_S11.Text != "")
                txt_CurrentQty11.Text = lbl_S11.Text;

            if (lbl_S12.Text != "")
                txt_CurrentQty12.Text = lbl_S12.Text;

            if (lbl_S13.Text != "")
                txt_CurrentQty13.Text = lbl_S13.Text;

            if (lbl_S14.Text != "")
                txt_CurrentQty14.Text = lbl_S14.Text;
            if (lbl_S15.Text != "")
                txt_CurrentQty15.Text = lbl_S15.Text;
            total = ((txt_CurrentQty1.Text == "") ? 0 : int.Parse(txt_CurrentQty1.Text)) + ((txt_CurrentQty2.Text == "") ? 0 : int.Parse(txt_CurrentQty2.Text)) + ((txt_CurrentQty3.Text == "") ? 0 : int.Parse(txt_CurrentQty3.Text)) + ((txt_CurrentQty4.Text == "") ? 0 : int.Parse(txt_CurrentQty4.Text)) + ((txt_CurrentQty5.Text == "") ? 0 : int.Parse(txt_CurrentQty5.Text)) + ((txt_CurrentQty6.Text == "") ? 0 : int.Parse(txt_CurrentQty6.Text)) + ((txt_CurrentQty7.Text == "") ? 0 : int.Parse(txt_CurrentQty7.Text)) + ((txt_CurrentQty8.Text == "") ? 0 : int.Parse(txt_CurrentQty8.Text)) + ((txt_CurrentQty9.Text == "") ? 0 : int.Parse(txt_CurrentQty9.Text)) + ((txt_CurrentQty10.Text == "") ? 0 : int.Parse(txt_CurrentQty10.Text)) + ((txt_CurrentQty11.Text == "") ? 0 : int.Parse(txt_CurrentQty11.Text)) + ((txt_CurrentQty12.Text == "") ? 0 : int.Parse(txt_CurrentQty12.Text)) + ((txt_CurrentQty13.Text == "") ? 0 : int.Parse(txt_CurrentQty13.Text)) + ((txt_CurrentQty14.Text == "") ? 0 : int.Parse(txt_CurrentQty14.Text)) + ((txt_CurrentQty15.Text == "") ? 0 : int.Parse(txt_CurrentQty15.Text));
            lbl_BalCurrent.Text = total.ToString();

        }
        else
        {
            txt_CurrentQty1.Text = "0";
            txt_CurrentQty2.Text = "0";
            txt_CurrentQty3.Text = "0";
            txt_CurrentQty4.Text = "0";
            txt_CurrentQty5.Text = "0";
            txt_CurrentQty6.Text = "0";
            txt_CurrentQty7.Text = "0";
            txt_CurrentQty8.Text = "0";
            txt_CurrentQty9.Text = "0";
            txt_CurrentQty10.Text = "0";
            txt_CurrentQty11.Text = "0";
            txt_CurrentQty12.Text = "0";
            txt_CurrentQty13.Text = "0";
            txt_CurrentQty14.Text = "0";
            txt_CurrentQty15.Text = "0";
            lbl_BalCurrent.Text = "0";

        }


    }

    protected void imgPrint_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (ViewState["dtfinal"] != null)
            {
                DataTable dt = (DataTable)ViewState["dtfinal"];
                //changeHeaderTextUpdate(dt.Rows[0]["Size_Type"].ToString());
                BindHeaderText(dt);
            }
            if (lblKeyNo.Text != "")
            {
                DataTable dtextraPer = new DataTable();
                try
                {
                    dtextraPer = commanclass.GetExtaPer(lblKeyNo.Text);
                    string url = string.Empty;
                    //url = "../Print_Challan/Default_PrintPopup.aspx?ChllanNo=" + ddl_OrderNo.SelectedValue + "&ItemName=" + lblordername.Text + "&Extra_Per=" + dtextraPer.Rows[0]["Extra_Per"].ToString() + "";

                    //if (lblordername.Text.ToUpper() == "CUTTING ORDER")
                    //{
                    url = "../../../../../Reports/Default.aspx?Chno=" + ddl_OrderNo.SelectedValue + "&ChallanType=" + lblordername.Text;
                    //}

                    string s = "window.open('" + url + "', 'popup_window322ippedDetaiChallan', 'width=1300,height=1000,left=300,top=50,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1' );";
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Close_Window", "self.close();", true);
                }
                catch { }
            }



        }
        catch { }
    }

    protected void imgAdd_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            imgPrint.Enabled = false;
            if (ViewState["dtfinal"] != null)
            {
                DataTable dt = (DataTable)ViewState["dtfinal"];
                BindHeaderText(dt);
            }
            gv_ProdSizeEntry.Visible = true;
            Gv_Update.Visible = false;
            lblchallanno.Visible = true;
            tdchallan.Visible = true;
            ddl_OrderNo.Enabled = false;
            lblMode.Text = "Add Mode";
            lblDate.Enabled = true;
            lblBuyer.Text = commanclass.GetBuyerName(Request.QueryString["Buyer"].ToString());
            lblStyle.Text = commanclass.GetStyleName(Request.QueryString["StyleID"].ToString());
            lblKeyNo.Text = Request.QueryString["keyNo"].ToString();
            lblDate.Text = Request.QueryString["date"].ToString();
            lblDate.Enabled = true;
            BindOrderNo();

        }
        catch { }
    }

    protected void imgEdit_Click(object sender, ImageClickEventArgs e)
    {
        EditEnableDisable();
    }

    void EditEnableDisable()
    {
        try
        {
            imgPrint.Enabled = true;
            lblchallanno.Visible = false;
            tdchallan.Visible = false;
            ddl_OrderNo.Enabled = false;

            lblMode.Text = "Edit Mode";
            //  BindOrderNo();
            if (ViewState["dtfinal"] != null)
            {
                DataTable dts = (DataTable)ViewState["dtfinal"];
                BindHeaderText(dts);
            }
            gv_ProdSizeEntry.Visible = false;
            DataTable dt = new DataTable();
            Gv_Update.Visible = true;
            Gv_Update.DataSource = dt;
            Gv_Update.DataBind();
            lblBuyer.Text = "";
            lblKeyNo.Text = "";
            lblStyle.Text = "";
            tdordernolabel.Visible = true;
            tdordernodrop.Visible = true;
        }
        catch { }
    }

    void FillOrderNo(string CompCode)
    {

    }

    protected void ddlJobber_SelectedIndexChanged(object sender, EventArgs e)
    {
        //if (lblMode.Text == "Edit Mode")
        //{
        //    DataTable DT = new DataTable();
        //    Gv_Update.DataSource = DT;
        //    Gv_Update.DataBind();
        //    lblKeyNo.Text = "";
        //    lblStyle.Text = "";
        //    lblBuyer.Text = "";
        //    lblDate.Text = "";
        //    txtDeliveryDate.Text = "";
        //  //  BindOrderNo();
        //}
        //if (ViewState["dtfinal"] != null)
        //{
        //    changeHeaderText();
        //}
        try
        {
            if (Session.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Session Expired!Please Re-Login To continue');", true);
                return;
            }

            if (ddlJobber.SelectedValue != "0")
            {
                string str = string.Empty;
                str += "select top 1 Alias,NAME from Alias_Master left join PTY_MT on PTY_MT.Id=Alias_Master.Party   where CompCode='" 
                    + Session["CookieConnection"].ToString() + "' and party='" + ddlJobber.SelectedValue + "'  ";
                DataTable dt = new DataTable();
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    lblaliasname.Text = dt.Rows[0]["Alias"].ToString();
                }
                else
                {
                    lblaliasname.Text = ddlJobber.SelectedItem.Text;
                }

                str = " Select dbo.GetGST_Bill_HeadNAme('" + Session["CookieConnection"].ToString() + "'," + ddlJobber.SelectedValue + ")";
                ddl_GSTBillHead.SelectedValue = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
                GenerateChallanNo(Request.QueryString["Premises"].ToString(), Request.QueryString["Date"].ToString(), Request.QueryString["KeyNo"].ToString(), Request.QueryString["Dept"].ToString());
            }
            else
            {

            }


        }
        catch { }

    }

    void BindOrderNo()
    {
        try
        {
            if (Session.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Session Expired!Please Re-Login To continue');", true);
                return;
            }
            DataTable dt = commanclass.GetOrderNo(Session["CookieConnection"].ToString(), int.Parse(ddlJobber.SelectedValue), Request.QueryString["Dept"].ToString());
            if (dt.Rows.Count > 0)
            {
                //  DataRow dr = dt.NewRow();
                //dr["Ch_Ord_No"] = "- Select -";
                //dt.Rows.InsertAt(dr, 0);
                //ddl_OrderNo.Items.Clear();
                ddl_OrderNo.DataTextField = "Ch_Ord_No";
                ddl_OrderNo.DataValueField = "Ch_Ord_No";
                ddl_OrderNo.DataSource = dt;
                ddl_OrderNo.DataBind();
            }
        }
        catch { }
    }

    protected void ddl_OrderNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            SqlParameter[] ParamCode = new SqlParameter[1];
            ParamCode[0] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
            ParamCode[0].Value = Request.QueryString["Dept"].ToString();
            DataTable dtCode = new DataTable();
            dtCode = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_getProcess", ParamCode).Tables[0];
            if (dtCode.Rows.Count > 0)
            { }
            if (lblordername.Text.ToUpper() == "CUTTING ORDER" || lblordername.Text.ToUpper() == "CUTTING LINNING ORDER")
            {
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
                param[0].Value = ddl_OrderNo.SelectedValue;
                param[1] = new SqlParameter("@processId", SqlDbType.VarChar);
                param[1].Value = Request.QueryString["Dept"].ToString();
                param[2] = new SqlParameter("@ProcessOrderCode", SqlDbType.VarChar);
                param[2].Value = dtCode.Rows[0]["OrderAdd"].ToString();   //commanclass.GetProcessType(int.Parse(Depart));
                param[3] = new SqlParameter("@ProcesssubCode", SqlDbType.VarChar);
                param[3].Value = dtCode.Rows[0]["orderSub"].ToString();
                DataTable dt = new DataTable();
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectUpdateOrder", param).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    gv_ProdSizeEntry.Visible = false;
                    Gv_Update.Visible = true;
                    Gv_Update.DataSource = dt;
                    ViewState["dtfinal"] = dt;
                    Gv_Update.DataBind();
                    lblBuyer.Text = dt.Rows[0]["BuyerName"].ToString();
                    lblKeyNo.Text = dt.Rows[0]["KeyNo"].ToString();
                    lblStyle.Text = dt.Rows[0]["StyleNo"].ToString();
                    // DateTime dtordate = DateTime.Parse(dt.Rows[0]["Ch_Ord_Dt"].ToString());
                    lblDate.Text = dt.Rows[0]["Ch_Ord_Dt"].ToString();
                    txtremark.Text = dt.Rows[0]["remark"].ToString();
                    lblDate.Enabled = false;
                    tdOrderDate.InnerText = "Order Date";
                    txtDeliveryDate.Text = commanclass.GetDeliveryDateFun(dt.Rows[0]["KeyNo"].ToString());
                    txtDeliveryDate.Visible = true;
                    imgPrint.Enabled = true;
                    // changeHeaderTextUpdate(dt.Rows[0]["Size_Type"].ToString());
                    // BindHeaderTextUpdate(dt);
                    BindHeaderText(dt);
                    ddlJobber_SelectedIndexChanged(new object(), new EventArgs());
                }
                else
                {
                    BlankValues();

                }
            }
            else if (lblordername.Text.ToUpper() == "CUTTING ORDER (TOP)" || lblordername.Text.ToUpper() == "CUTTING ORDER (SIZE SET)")
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
                param[0].Value = ddl_OrderNo.SelectedValue;
                param[1] = new SqlParameter("@Dept", SqlDbType.VarChar);
                param[1].Value = Request.QueryString["Dept"].ToString();
                DataTable dt = new DataTable();
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_GetCuttingTop", param).Tables[0];
                gv_ProdSizeEntry.Visible = false;
                Gv_Update.Visible = true;
                Gv_Update.DataSource = dt;
                ViewState["dtfinal"] = dt;
                Gv_Update.DataBind();
                lblBuyer.Text = dt.Rows[0]["BuyerName"].ToString();
                lblKeyNo.Text = dt.Rows[0]["KeyNo"].ToString();
                lblStyle.Text = dt.Rows[0]["StyleNo"].ToString();
                //DateTime dtordate = DateTime.Parse(dt.Rows[0]["Ch_Ord_Dt"].ToString());
                //lblDate.Text = dtordate.ToString("dd-MMM-yyyy");
                lblDate.Text = dt.Rows[0]["Ch_Ord_Dt"].ToString();
                lblDate.Enabled = false;
                tdOrderDate.InnerText = "Order Date";
                txtremark.Text = dt.Rows[0]["remark"].ToString();
                txtDeliveryDate.Text = commanclass.GetDeliveryDateFun(dt.Rows[0]["KeyNo"].ToString());
                txtDeliveryDate.Visible = true;
                imgPrint.Enabled = true;
                // changeHeaderTextUpdate(dt.Rows[0]["Size_Type"].ToString());
                // BindHeaderTextUpdate(dt);
                BindHeaderText(dt);
                ddlJobber_SelectedIndexChanged(new object(), new EventArgs());
            }
            else
            {
                if (ddl_OrderNo.SelectedValue != "- Select -")
                {
                    SqlParameter[] param = new SqlParameter[4];
                    param[0] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
                    param[0].Value = ddl_OrderNo.SelectedValue;
                    param[1] = new SqlParameter("@processId", SqlDbType.VarChar);
                    param[1].Value = Request.QueryString["Dept"].ToString();
                    //param[2] = new SqlParameter("@processcode", SqlDbType.VarChar);
                    //param[2].Value = commanclass.GetProcessType(int.Parse(Request.QueryString["Dept"].ToString()));
                    param[2] = new SqlParameter("@ProcessOrderCode", SqlDbType.VarChar);
                    param[2].Value = dtCode.Rows[0]["OrderAdd"].ToString();   //commanclass.GetProcessType(int.Parse(Depart));
                    param[3] = new SqlParameter("@ProcesssubCode", SqlDbType.VarChar);
                    param[3].Value = dtCode.Rows[0]["orderSub"].ToString();
                    DataTable dt = new DataTable();
                    dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectUpdateOrder", param).Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        gv_ProdSizeEntry.Visible = false;
                        Gv_Update.Visible = true;
                        Gv_Update.DataSource = dt;
                        ViewState["dtfinal"] = dt;
                        Gv_Update.DataBind();
                        lblBuyer.Text = dt.Rows[0]["BuyerName"].ToString();
                        lblKeyNo.Text = dt.Rows[0]["KeyNo"].ToString();
                        lblStyle.Text = dt.Rows[0]["StyleNo"].ToString();
                        //DateTime dtordate = DateTime.Parse(dt.Rows[0]["Ch_Ord_Dt"].ToString());
                        //lblDate.Text = dtordate.ToString("dd-MMM-yyyy");
                        lblDate.Text = dt.Rows[0]["Ch_Ord_Dt"].ToString();
                        txtremark.Text = dt.Rows[0]["remark"].ToString();
                        lblDate.Enabled = false;
                        imgPrint.Enabled = true;
                        txtDeliveryDate.Text = commanclass.GetDeliveryDateFun(dt.Rows[0]["KeyNo"].ToString());
                        txtDeliveryDate.Visible = true;
                        // changeHeaderTextUpdate(dt.Rows[0]["Size_Type"].ToString());
                        // BindHeaderTextUpdate(dt);
                        BindHeaderText(dt);
                    }
                    else
                    {
                        BlankValues();
                    }
                }
                else
                {
                    gv_ProdSizeEntry.Visible = false;
                    DataTable dt1 = new DataTable();
                    Gv_Update.DataSource = dt1;
                    Gv_Update.Rebind();
                    txtDeliveryDate.Text = "";
                    lblBuyer.Text = "";
                    lblStyle.Text = "";
                    lblDate.Text = "";
                    lblKeyNo.Text = "";
                }
            }
        }
        catch { }
    }

    protected void Gv_Update_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem itemS = (GridDataItem)e.Item;
            TextBox txt_CurrentQty1 = (TextBox)itemS.FindControl("txt_CurrentQty1");
            txt_CurrentQty1.Attributes.Add("onblur", "ValidationUpdate('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty2 = (TextBox)itemS.FindControl("txt_CurrentQty2");
            txt_CurrentQty2.Attributes.Add("onblur", "ValidationUpdate('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty3 = (TextBox)itemS.FindControl("txt_CurrentQty3");
            txt_CurrentQty3.Attributes.Add("onblur", "ValidationUpdate('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty4 = (TextBox)itemS.FindControl("txt_CurrentQty4");
            txt_CurrentQty4.Attributes.Add("onblur", "ValidationUpdate('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty5 = (TextBox)itemS.FindControl("txt_CurrentQty5");
            txt_CurrentQty5.Attributes.Add("onblur", "ValidationUpdate('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty6 = (TextBox)itemS.FindControl("txt_CurrentQty6");
            txt_CurrentQty6.Attributes.Add("onblur", "ValidationUpdate('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty7 = (TextBox)itemS.FindControl("txt_CurrentQty7");
            txt_CurrentQty7.Attributes.Add("onblur", "ValidationUpdate('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty8 = (TextBox)itemS.FindControl("txt_CurrentQty8");
            txt_CurrentQty8.Attributes.Add("onblur", "ValidationUpdate('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty9 = (TextBox)itemS.FindControl("txt_CurrentQty9");
            txt_CurrentQty9.Attributes.Add("onblur", "ValidationUpdate('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty10 = (TextBox)itemS.FindControl("txt_CurrentQty10");
            txt_CurrentQty10.Attributes.Add("onblur", "ValidationUpdate('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty11 = (TextBox)itemS.FindControl("txt_CurrentQty11");
            txt_CurrentQty11.Attributes.Add("onblur", "ValidationUpdate('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty12 = (TextBox)itemS.FindControl("txt_CurrentQty12");
            txt_CurrentQty12.Attributes.Add("onblur", "ValidationUpdate('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty13 = (TextBox)itemS.FindControl("txt_CurrentQty13");
            txt_CurrentQty13.Attributes.Add("onblur", "ValidationUpdate('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty14 = (TextBox)itemS.FindControl("txt_CurrentQty14");
            txt_CurrentQty14.Attributes.Add("onblur", "ValidationUpdate('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty15 = (TextBox)itemS.FindControl("txt_CurrentQty15");
            txt_CurrentQty15.Attributes.Add("onblur", "ValidationUpdate('" + itemS.ItemIndex + "')");

            CheckBox chkselectUpdate = (CheckBox)itemS.FindControl("chkselectUpdate");
            chkselectUpdate.Attributes.Add("onchange", "checkUpdate('" + itemS.ItemIndex + "')");

        }

    }

    protected void chkselectUpdate_CheckedChanged(object sender, EventArgs e)
    {

        CheckBox chkselect = (CheckBox)sender;
        GridDataItem gv_Item = (GridDataItem)chkselect.NamingContainer;
        Label lbl_S1 = (Label)gv_Item.FindControl("lbl_S1");
        Label lbl_S2 = (Label)gv_Item.FindControl("lbl_S2");
        Label lbl_S3 = (Label)gv_Item.FindControl("lbl_S3");
        Label lbl_S4 = (Label)gv_Item.FindControl("lbl_S4");
        Label lbl_S5 = (Label)gv_Item.FindControl("lbl_S5");
        Label lbl_S6 = (Label)gv_Item.FindControl("lbl_S6");
        Label lbl_S7 = (Label)gv_Item.FindControl("lbl_S7");
        Label lbl_S8 = (Label)gv_Item.FindControl("lbl_S8");
        Label lbl_S9 = (Label)gv_Item.FindControl("lbl_S9");
        Label lbl_S10 = (Label)gv_Item.FindControl("lbl_S10");
        Label lbl_S11 = (Label)gv_Item.FindControl("lbl_S11");
        Label lbl_S12 = (Label)gv_Item.FindControl("lbl_S12");
        Label lbl_S13 = (Label)gv_Item.FindControl("lbl_S13");
        Label lbl_S14 = (Label)gv_Item.FindControl("lbl_S14");
        Label lbl_S15 = (Label)gv_Item.FindControl("lbl_S15");
        Label lbl_BalCurrent = (Label)gv_Item.FindControl("lbl_BalCurrent");
        int total = 0;
        TextBox txt_CurrentQty1 = (TextBox)gv_Item.FindControl("txt_CurrentQty1");
        TextBox txt_CurrentQty2 = (TextBox)gv_Item.FindControl("txt_CurrentQty2");
        TextBox txt_CurrentQty3 = (TextBox)gv_Item.FindControl("txt_CurrentQty3");
        TextBox txt_CurrentQty4 = (TextBox)gv_Item.FindControl("txt_CurrentQty4");
        TextBox txt_CurrentQty5 = (TextBox)gv_Item.FindControl("txt_CurrentQty5");
        TextBox txt_CurrentQty6 = (TextBox)gv_Item.FindControl("txt_CurrentQty6");
        TextBox txt_CurrentQty7 = (TextBox)gv_Item.FindControl("txt_CurrentQty7");
        TextBox txt_CurrentQty8 = (TextBox)gv_Item.FindControl("txt_CurrentQty8");
        TextBox txt_CurrentQty9 = (TextBox)gv_Item.FindControl("txt_CurrentQty9");
        TextBox txt_CurrentQty10 = (TextBox)gv_Item.FindControl("txt_CurrentQty10");
        TextBox txt_CurrentQty11 = (TextBox)gv_Item.FindControl("txt_CurrentQty11");
        TextBox txt_CurrentQty12 = (TextBox)gv_Item.FindControl("txt_CurrentQty12");
        TextBox txt_CurrentQty13 = (TextBox)gv_Item.FindControl("txt_CurrentQty13");
        TextBox txt_CurrentQty14 = (TextBox)gv_Item.FindControl("txt_CurrentQty14");
        TextBox txt_CurrentQty15 = (TextBox)gv_Item.FindControl("txt_CurrentQty15");
        if (chkselect.Checked == true)
        {

            if (lbl_S1.Text != "")
                txt_CurrentQty1.Text = lbl_S1.Text;

            if (lbl_S2.Text != "")
                txt_CurrentQty2.Text = lbl_S2.Text;

            if (lbl_S3.Text != "")
                txt_CurrentQty3.Text = lbl_S3.Text;

            if (lbl_S4.Text != "")
                txt_CurrentQty4.Text = lbl_S4.Text;

            if (lbl_S5.Text != "")
                txt_CurrentQty5.Text = lbl_S5.Text;

            if (lbl_S6.Text != "")
                txt_CurrentQty6.Text = lbl_S6.Text;

            if (lbl_S7.Text != "")
                txt_CurrentQty7.Text = lbl_S7.Text;

            if (lbl_S8.Text != "")
                txt_CurrentQty8.Text = lbl_S8.Text;

            if (lbl_S9.Text != "")
                txt_CurrentQty9.Text = lbl_S9.Text;

            if (lbl_S10.Text != "")
                txt_CurrentQty10.Text = lbl_S10.Text;

            if (lbl_S11.Text != "")
                txt_CurrentQty11.Text = lbl_S11.Text;

            if (lbl_S12.Text != "")
                txt_CurrentQty12.Text = lbl_S12.Text;

            if (lbl_S13.Text != "")
                txt_CurrentQty13.Text = lbl_S13.Text;

            if (lbl_S14.Text != "")
                txt_CurrentQty14.Text = lbl_S14.Text;
            if (lbl_S15.Text != "")
                txt_CurrentQty15.Text = lbl_S15.Text;
            total = ((txt_CurrentQty1.Text == "") ? 0 : int.Parse(txt_CurrentQty1.Text)) + ((txt_CurrentQty2.Text == "") ? 0 : int.Parse(txt_CurrentQty2.Text)) + ((txt_CurrentQty3.Text == "") ? 0 : int.Parse(txt_CurrentQty3.Text)) + ((txt_CurrentQty4.Text == "") ? 0 : int.Parse(txt_CurrentQty4.Text)) + ((txt_CurrentQty5.Text == "") ? 0 : int.Parse(txt_CurrentQty5.Text)) + ((txt_CurrentQty6.Text == "") ? 0 : int.Parse(txt_CurrentQty6.Text)) + ((txt_CurrentQty7.Text == "") ? 0 : int.Parse(txt_CurrentQty7.Text)) + ((txt_CurrentQty8.Text == "") ? 0 : int.Parse(txt_CurrentQty8.Text)) + ((txt_CurrentQty9.Text == "") ? 0 : int.Parse(txt_CurrentQty9.Text)) + ((txt_CurrentQty10.Text == "") ? 0 : int.Parse(txt_CurrentQty10.Text)) + ((txt_CurrentQty11.Text == "") ? 0 : int.Parse(txt_CurrentQty11.Text)) + ((txt_CurrentQty12.Text == "") ? 0 : int.Parse(txt_CurrentQty12.Text)) + ((txt_CurrentQty13.Text == "") ? 0 : int.Parse(txt_CurrentQty13.Text)) + ((txt_CurrentQty14.Text == "") ? 0 : int.Parse(txt_CurrentQty14.Text)) + ((txt_CurrentQty15.Text == "") ? 0 : int.Parse(txt_CurrentQty15.Text));
            lbl_BalCurrent.Text = total.ToString();


        }
        else
        {
            txt_CurrentQty1.Text = "0";
            txt_CurrentQty2.Text = "0";
            txt_CurrentQty3.Text = "0";
            txt_CurrentQty4.Text = "0";
            txt_CurrentQty5.Text = "0";
            txt_CurrentQty6.Text = "0";
            txt_CurrentQty7.Text = "0";
            txt_CurrentQty8.Text = "0";
            txt_CurrentQty9.Text = "0";
            txt_CurrentQty10.Text = "0";
            txt_CurrentQty11.Text = "0";
            txt_CurrentQty12.Text = "0";
            txt_CurrentQty13.Text = "0";
            txt_CurrentQty14.Text = "0";
            txt_CurrentQty15.Text = "0";
            lbl_BalCurrent.Text = "0";

        }


        if (ViewState["dtfinal"] != null)
        {
            DataTable dt = (DataTable)ViewState["dtfinal"];
            BindHeaderText(dt);
            // changeHeaderTextUpdate(dt.Rows[0]["Size_Type"].ToString());
        }
    }

    public int convert2int(TextBox txt)
    {
        return (Convert.ToInt32((txt.Text == "") ? "0" : txt.Text) < 0 ? 0 : Convert.ToInt32((txt.Text == "") ? "0" : txt.Text));
    }

    public void SaveRecordOtherProcess()
    {
        if (drpCodes.SelectedValue == "0" && drpCodes.Visible == true)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select Palla Embroidery Type');", true);
            drpCodes.Focus();
            return;
        }
        if (lblchallanno.Text == "")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Challan Number Can Not Be Blank');", true);
            return;
        }
        int checkPp = 0;
        int ret = 0;
        string IP = "";
        string strHostName = "";
        DateTime datetime = Convert.ToDateTime(DateTime.Now.ToString());
        strHostName = System.Net.Dns.GetHostName();
        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
        IPAddress[] addr = ipEntry.AddressList;
        IP = addr[1].ToString();
        string UserName = Environment.UserName;
        string softUserName = Request.UserHostAddress;  //commanclass.GetComputer_LanIP();
        if (lblMode.Text == "Add Mode")
        {

            try
            {
                if (CheckGridIfBlank(gv_ProdSizeEntry) == true)
                {
                    imgsave.Enabled = false;
                    //--------------------------If Blank

                    try
                    {
                        string StrCheck = "Select * from Production where Ch_Ord_No='" + lblchallanno.Text + "' ";
                        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];
                        if (dt.Rows.Count > 0)
                        {
                            GenerateChallanNo(Request.QueryString["Premises"].ToString(), Request.QueryString["Date"].ToString(), Request.QueryString["KeyNo"].ToString(), Request.QueryString["Dept"].ToString());
                        }

                        SessionCheck();
                        for (int i = 0; i < gv_ProdSizeEntry.Items.Count; i++)
                        {
                            Label lbl_StyleID = (Label)gv_ProdSizeEntry.Items[i].FindControl("lbl_StyleID");
                            Label lbl_ColorID = (Label)gv_ProdSizeEntry.Items[i].FindControl("lbl_ColorID");
                            Label lbl_PrintID = (Label)gv_ProdSizeEntry.Items[i].FindControl("lbl_PrintID");
                            Label lblkeyNo = (Label)gv_ProdSizeEntry.Items[i].FindControl("lblkeyNo");
                            Label lbledpnumber = (Label)gv_ProdSizeEntry.Items[i].FindControl("lbledpnumber");
                            Label lbl_BalTotal = (Label)gv_ProdSizeEntry.Items[i].FindControl("lbl_BalTotal");

                            TextBox txt_CurrentQty1 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty1");
                            TextBox txt_CurrentQty2 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty2");
                            TextBox txt_CurrentQty3 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty3");
                            TextBox txt_CurrentQty4 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty4");
                            TextBox txt_CurrentQty5 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty5");
                            TextBox txt_CurrentQty6 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty6");
                            TextBox txt_CurrentQty7 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty7");
                            TextBox txt_CurrentQty8 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty8");
                            TextBox txt_CurrentQty9 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty9");
                            TextBox txt_CurrentQty10 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty10");
                            TextBox txt_CurrentQty11 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty11");
                            TextBox txt_CurrentQty12 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty12");
                            TextBox txt_CurrentQty13 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty13");
                            TextBox txt_CurrentQty14 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty14");
                            TextBox txt_CurrentQty15 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty15");
                            int tot_qty = 0;
                            //  tot_qty = int.Parse(txt_CurrentQty1.Text) + int.Parse(txt_CurrentQty2.Text) + int.Parse(txt_CurrentQty3.Text) + int.Parse(txt_CurrentQty4.Text) + int.Parse(txt_CurrentQty5.Text) + int.Parse(txt_CurrentQty6.Text) + int.Parse(txt_CurrentQty7.Text) + int.Parse(txt_CurrentQty8.Text) + int.Parse(txt_CurrentQty9.Text) + int.Parse(txt_CurrentQty10.Text) + int.Parse(txt_CurrentQty11.Text) + int.Parse(txt_CurrentQty12.Text) + int.Parse(txt_CurrentQty13.Text) + int.Parse(txt_CurrentQty14.Text) + int.Parse(txt_CurrentQty15.Text);
                            tot_qty = ((txt_CurrentQty1.Text == "") ? 0 : int.Parse(txt_CurrentQty1.Text)) + ((txt_CurrentQty2.Text == "") ? 0 : int.Parse(txt_CurrentQty2.Text)) + ((txt_CurrentQty3.Text == "") ? 0 : int.Parse(txt_CurrentQty3.Text)) + ((txt_CurrentQty4.Text == "") ? 0 : int.Parse(txt_CurrentQty4.Text)) + ((txt_CurrentQty5.Text == "") ? 0 : int.Parse(txt_CurrentQty5.Text)) + ((txt_CurrentQty6.Text == "") ? 0 : int.Parse(txt_CurrentQty6.Text)) + ((txt_CurrentQty7.Text == "") ? 0 : int.Parse(txt_CurrentQty7.Text)) + ((txt_CurrentQty8.Text == "") ? 0 : int.Parse(txt_CurrentQty8.Text)) + ((txt_CurrentQty9.Text == "") ? 0 : int.Parse(txt_CurrentQty9.Text)) + ((txt_CurrentQty10.Text == "") ? 0 : int.Parse(txt_CurrentQty10.Text)) + ((txt_CurrentQty11.Text == "") ? 0 : int.Parse(txt_CurrentQty11.Text)) + ((txt_CurrentQty12.Text == "") ? 0 : int.Parse(txt_CurrentQty12.Text)) + ((txt_CurrentQty13.Text == "") ? 0 : int.Parse(txt_CurrentQty13.Text)) + ((txt_CurrentQty14.Text == "") ? 0 : int.Parse(txt_CurrentQty14.Text)) + ((txt_CurrentQty15.Text == "") ? 0 : int.Parse(txt_CurrentQty15.Text));
                            if (txt_CurrentQty1.Text != "0" || txt_CurrentQty2.Text != "0" || txt_CurrentQty3.Text != "0" || txt_CurrentQty4.Text != "0" || txt_CurrentQty5.Text != "0" || txt_CurrentQty6.Text != "0" || txt_CurrentQty7.Text != "0" || txt_CurrentQty8.Text != "0" || txt_CurrentQty9.Text != "0" || txt_CurrentQty10.Text != "0" || txt_CurrentQty11.Text != "0" || txt_CurrentQty12.Text != "0" || txt_CurrentQty13.Text != "0" || txt_CurrentQty14.Text != "0" || txt_CurrentQty15.Text != "0")
                            {
                                if (tot_qty > int.Parse(lbl_BalTotal.Text))
                                {
                                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Entered Quantity Can Not Be More than Balance Quantity.');", true);
                                    return;
                                }
                                SqlParameter[] paramsToStore = new SqlParameter[37];
                                paramsToStore[0] = new SqlParameter("@Style", SqlDbType.NVarChar);
                                paramsToStore[0].Size = 200;
                                paramsToStore[0].Value = lbl_StyleID.Text;
                                paramsToStore[1] = new SqlParameter("@ColorID", SqlDbType.Int);
                                paramsToStore[1].Value = int.Parse(lbl_ColorID.Text);

                                paramsToStore[2] = new SqlParameter("@PrintID", SqlDbType.Int);
                                paramsToStore[2].Value = int.Parse(lbl_PrintID.Text);

                                paramsToStore[3] = new SqlParameter("@ss1", SqlDbType.Int);
                                paramsToStore[3].Value = convert2int(txt_CurrentQty1);//Convert.ToInt32((txt_CurrentQty1.Text == "") ? "0" : txt_CurrentQty1.Text);

                                paramsToStore[4] = new SqlParameter("@ss2", SqlDbType.Int);
                                paramsToStore[4].Value = convert2int(txt_CurrentQty2); //Convert.ToInt32((txt_CurrentQty2.Text == "") ? "0" : txt_CurrentQty2.Text);

                                paramsToStore[5] = new SqlParameter("@ss3", SqlDbType.Int);
                                paramsToStore[5].Value = convert2int(txt_CurrentQty3);  //Convert.ToInt32((txt_CurrentQty3.Text == "") ? "0" : txt_CurrentQty3.Text);

                                paramsToStore[6] = new SqlParameter("@ss4", SqlDbType.Int);

                                paramsToStore[6].Value = convert2int(txt_CurrentQty4);  //Convert.ToInt32((txt_CurrentQty4.Text == "") ? "0" : txt_CurrentQty4.Text);

                                paramsToStore[7] = new SqlParameter("@ss5", SqlDbType.Int);
                                paramsToStore[7].Value = convert2int(txt_CurrentQty5);  //Convert.ToInt32((txt_CurrentQty5.Text == "") ? "0" : txt_CurrentQty5.Text);

                                paramsToStore[8] = new SqlParameter("@ss6", SqlDbType.Int);
                                paramsToStore[8].Value = convert2int(txt_CurrentQty6);  // Convert.ToInt32((txt_CurrentQty6.Text == "") ? "0" : txt_CurrentQty6.Text);

                                paramsToStore[9] = new SqlParameter("@ss7", SqlDbType.Int);
                                paramsToStore[9].Value = convert2int(txt_CurrentQty7);  //Convert.ToInt32((txt_CurrentQty7.Text == "") ? "0" : txt_CurrentQty7.Text);

                                paramsToStore[10] = new SqlParameter("@ss8", SqlDbType.Int);
                                paramsToStore[10].Value = convert2int(txt_CurrentQty8);  //Convert.ToInt32((txt_CurrentQty8.Text == "") ? "0" : txt_CurrentQty8.Text);

                                paramsToStore[11] = new SqlParameter("@ss9", SqlDbType.Int);
                                paramsToStore[11].Value = convert2int(txt_CurrentQty9);  //Convert.ToInt32((txt_CurrentQty9.Text == "") ? "0" : txt_CurrentQty9.Text);

                                paramsToStore[12] = new SqlParameter("@ss10", SqlDbType.Int);
                                paramsToStore[12].Value = convert2int(txt_CurrentQty10);  // Convert.ToInt32((txt_CurrentQty10.Text == "") ? "0" : txt_CurrentQty10.Text);

                                paramsToStore[13] = new SqlParameter("@ss11", SqlDbType.Int);
                                paramsToStore[13].Value = convert2int(txt_CurrentQty11);  // Convert.ToInt32((txt_CurrentQty11.Text == "") ? "0" : txt_CurrentQty11.Text);

                                paramsToStore[14] = new SqlParameter("@ss12", SqlDbType.Int);
                                paramsToStore[14].Value = convert2int(txt_CurrentQty12);  // Convert.ToInt32((txt_CurrentQty12.Text == "") ? "0" : txt_CurrentQty12.Text);

                                paramsToStore[15] = new SqlParameter("@ss13", SqlDbType.Int);
                                paramsToStore[15].Value = convert2int(txt_CurrentQty13);  //Convert.ToInt32((txt_CurrentQty13.Text == "") ? "0" : txt_CurrentQty13.Text);

                                paramsToStore[16] = new SqlParameter("@ss14", SqlDbType.Int);
                                paramsToStore[16].Value = convert2int(txt_CurrentQty14);  // Convert.ToInt32((txt_CurrentQty14.Text == "") ? "0" : txt_CurrentQty14.Text);

                                paramsToStore[17] = new SqlParameter("@ss15", SqlDbType.Int);
                                paramsToStore[17].Value = convert2int(txt_CurrentQty15);  //Convert.ToInt32((txt_CurrentQty15.Text == "") ? "0" : txt_CurrentQty15.Text);

                                paramsToStore[18] = new SqlParameter("@Date", SqlDbType.NVarChar);
                                paramsToStore[18].Size = 50;
                                paramsToStore[18].Value = Request.QueryString["Date"].ToString().Trim();

                                paramsToStore[19] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                                paramsToStore[19].Size = 50;
                                paramsToStore[19].Value = Request.QueryString["Premises"].ToString().Trim();

                                if (Session.Count == 0)
                                {
                                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Session Expired!Please Re-Login To continue');", true);
                                    return;
                                }
                                paramsToStore[20] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                                paramsToStore[20].Size = 50;
                                paramsToStore[20].Value = Session["LoginName"].ToString();

                                paramsToStore[21] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                                paramsToStore[21].Size = 50;
                                paramsToStore[21].Value = softUserName;

                                paramsToStore[22] = new SqlParameter("@dep_id", SqlDbType.Int);
                                paramsToStore[22].Size = 50;
                                paramsToStore[22].Value = int.Parse(Request.QueryString["dep_id"].ToString());

                                paramsToStore[23] = new SqlParameter("@KEyNo", SqlDbType.NVarChar);
                                paramsToStore[23].Value = lblkeyNo.Text;

                                paramsToStore[24] = new SqlParameter("@EdpNo", SqlDbType.NVarChar);
                                paramsToStore[24].Value = lbledpnumber.Text;

                                paramsToStore[25] = new SqlParameter("@party", SqlDbType.Int);
                                paramsToStore[25].Value = ddlJobber.SelectedValue;
                                paramsToStore[26] = new SqlParameter("@NewOrderNo", SqlDbType.VarChar);
                                paramsToStore[26].Value = lblchallanno.Text;
                                paramsToStore[27] = new SqlParameter("@mode", SqlDbType.VarChar);
                                paramsToStore[27].Value = "1";

                                paramsToStore[28] = new SqlParameter("@embType", SqlDbType.VarChar);
                                if (Request.QueryString["dep_id"].ToString() == "159" || Request.QueryString["dep_id"].ToString() == "160")
                                {
                                    paramsToStore[28].Value = drpCodes.SelectedValue;
                                }
                                else
                                {
                                    paramsToStore[28].Value = "";
                                }

                                paramsToStore[29] = new SqlParameter("@remark", SqlDbType.VarChar);
                                paramsToStore[29].Value = txtremark.Text;

                                paramsToStore[30] = new SqlParameter("@WorkType", SqlDbType.VarChar);
                                paramsToStore[30].Value = DDLWorkType.SelectedValue;
                                paramsToStore[31] = new SqlParameter("@CostType", SqlDbType.VarChar);
                                paramsToStore[31].Value = DDLCostType.SelectedValue;
                                paramsToStore[32] = new SqlParameter("@Cost", SqlDbType.VarChar);
                                paramsToStore[32].Value = TxtCost.Text;

                                paramsToStore[33] = new SqlParameter("@FromParty", SqlDbType.VarChar);
                                paramsToStore[33].Value = ddlFromParty.SelectedValue;

                                paramsToStore[34] = new SqlParameter("@GST_BillNo", SqlDbType.VarChar);
                                paramsToStore[34].Value = txtBillHeadValue.Text;

                                paramsToStore[35] = new SqlParameter("@GST_ApproxVal", SqlDbType.VarChar);
                                paramsToStore[35].Value = txtApproxValue.Text;

                                paramsToStore[36] = new SqlParameter("@GST_Bill_Type", SqlDbType.VarChar);
                                paramsToStore[36].Value = ddl_GSTBillHead.SelectedValue;

                                // WorkType ='" + DDLWorkType.Text + "',CostType ='" + DDLCostType.Text + "',Cost ='" + TxtCost.Text + "' 

                                ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), 
                                    CommandType.StoredProcedure, "sp_InsertProdOrder", paramsToStore);

                                //Style Entry
                            }

                        }
                    }
                    catch { }  //End Production Entry

                    if (int.Parse(Request.QueryString["dep_id"].ToString()) != 532)
                    {

                        try
                        {
                            DataTable dtchallan = commanclass.GetChallanDetail(lblchallanno.Text);  //Mat Type-Fabric
                            if (dtchallan.Rows.Count > 0)
                            {
                                SqlParameter[] param = new SqlParameter[9];
                                param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                                param[0].Value = dtchallan.Rows[0]["keyno"].ToString();
                                param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                                param[1].Value = dtchallan.Rows[0]["CompCode"].ToString();
                                param[2] = new SqlParameter("@poprocessType", SqlDbType.VarChar);
                                param[2].Value = dtchallan.Rows[0]["poprocessType"].ToString();
                                param[3] = new SqlParameter("@challan_number", SqlDbType.VarChar);
                                param[3].Value = dtchallan.Rows[0]["Ch_Ord_No"].ToString();
                                param[4] = new SqlParameter("@Order_name", SqlDbType.VarChar);
                                param[4].Value = lblordername.Text;
                                param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                                param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                                param[6] = new SqlParameter("@vender", SqlDbType.Int);
                                param[6].Value = dtchallan.Rows[0]["party"].ToString();
                                param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                                param[7].Value = 1;
                                param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                                param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();

                                int ret2 = 0;
                                //  ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_insertStyleFabAcc", param);
                                ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueFab", param);
                                ret += ret + ret2;
                            }
                        }
                        catch { }
                        try
                        {
                            DataTable dtchallan = commanclass.GetChallanDetail(lblchallanno.Text);  //Mat Type-Accessory
                            if (dtchallan.Rows.Count > 0)
                            {
                                SqlParameter[] param = new SqlParameter[9];
                                param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                                param[0].Value = dtchallan.Rows[0]["keyno"].ToString();
                                param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                                param[1].Value = dtchallan.Rows[0]["CompCode"].ToString();
                                param[2] = new SqlParameter("@poprocessType", SqlDbType.VarChar);
                                param[2].Value = dtchallan.Rows[0]["poprocessType"].ToString();
                                param[3] = new SqlParameter("@challan_number", SqlDbType.VarChar);
                                param[3].Value = dtchallan.Rows[0]["Ch_Ord_No"].ToString();
                                param[4] = new SqlParameter("@Order_name", SqlDbType.VarChar);
                                param[4].Value = lblordername.Text;
                                param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                                param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                                param[6] = new SqlParameter("@vender", SqlDbType.Int);
                                param[6].Value = dtchallan.Rows[0]["party"].ToString();
                                param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                                param[7].Value = 1;
                                param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                                param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();

                                int ret2 = 0;
                                //  ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_insertStyleFabAcc", param);
                                ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueAcc", param);
                                ret += ret + ret2;
                            }
                        }
                        catch { }
                    }
                    if (ret != 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);
                        SaveFlag("1");
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured, Please Try Again.');", true);
                        SaveFlag("0");
                        return;
                    }
                } //If Grid Not Fill Properly 
                else
                {
                    return;
                }  //If VAlidation Fail
            }
            //main Catch -ends
            catch { }
        }  //Add Mode Complete.
        //********************Edit Mode Start
        else
        {

            try
            {
                SessionCheck();

                if (CheckGridIfBlank(Gv_Update) == true)
                {

                    imgsave.Enabled = false;
                    //--------------------------------------------------------If Blank
                    for (int i = 0; i < Gv_Update.Items.Count; i++)
                    {
                        Label lbl_StyleID = (Label)Gv_Update.Items[i].FindControl("lbl_StyleID");
                        Label lbl_ColorID = (Label)Gv_Update.Items[i].FindControl("lbl_ColorID");
                        Label lbl_PrintID = (Label)Gv_Update.Items[i].FindControl("lbl_PrintID");
                        Label lblkeyNo = (Label)Gv_Update.Items[i].FindControl("lblkeyNo");
                        Label lbledpnumber = (Label)Gv_Update.Items[i].FindControl("lbledpnumber");
                        Label lblTotalQty = (Label)Gv_Update.Items[i].FindControl("lblTotalQty");
                        TextBox txt_CurrentQty1 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty1");
                        TextBox txt_CurrentQty2 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty2");
                        TextBox txt_CurrentQty3 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty3");
                        TextBox txt_CurrentQty4 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty4");
                        TextBox txt_CurrentQty5 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty5");
                        TextBox txt_CurrentQty6 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty6");
                        TextBox txt_CurrentQty7 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty7");
                        TextBox txt_CurrentQty8 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty8");
                        TextBox txt_CurrentQty9 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty9");
                        TextBox txt_CurrentQty10 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty10");
                        TextBox txt_CurrentQty11 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty11");
                        TextBox txt_CurrentQty12 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty12");
                        TextBox txt_CurrentQty13 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty13");
                        TextBox txt_CurrentQty14 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty14");
                        TextBox txt_CurrentQty15 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty15");

                        int tot_qty = 0;
                        if (txt_CurrentQty1.Text != "0" || txt_CurrentQty2.Text != "0" || txt_CurrentQty3.Text != "0" || txt_CurrentQty4.Text != "0" || txt_CurrentQty5.Text != "0" || txt_CurrentQty6.Text != "0" || txt_CurrentQty7.Text != "0" || txt_CurrentQty8.Text != "0" || txt_CurrentQty9.Text != "0" || txt_CurrentQty10.Text != "0" || txt_CurrentQty11.Text != "0" || txt_CurrentQty12.Text != "0" || txt_CurrentQty13.Text != "0" || txt_CurrentQty14.Text != "0" || txt_CurrentQty15.Text != "0")
                        {
                            tot_qty = int.Parse(txt_CurrentQty1.Text) + int.Parse(txt_CurrentQty2.Text) + int.Parse(txt_CurrentQty3.Text) + int.Parse(txt_CurrentQty4.Text) + int.Parse(txt_CurrentQty5.Text) + int.Parse(txt_CurrentQty6.Text) + int.Parse(txt_CurrentQty7.Text) + int.Parse(txt_CurrentQty8.Text) + int.Parse(txt_CurrentQty9.Text) + int.Parse(txt_CurrentQty10.Text) + int.Parse(txt_CurrentQty11.Text) + int.Parse(txt_CurrentQty12.Text) + int.Parse(txt_CurrentQty13.Text) + int.Parse(txt_CurrentQty14.Text) + int.Parse(txt_CurrentQty15.Text);

                            if (tot_qty > int.Parse(lblTotalQty.Text))
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Entered Quantity Can Not Be More than Balance Quantity.');", true);
                                return;
                            }

                            SqlParameter[] paramsToStore = new SqlParameter[34];

                            paramsToStore[0] = new SqlParameter("@Style", SqlDbType.NVarChar);
                            paramsToStore[0].Size = 200;
                            paramsToStore[0].Value = lbl_StyleID.Text;

                            paramsToStore[1] = new SqlParameter("@ColorID", SqlDbType.Int);
                            paramsToStore[1].Value = int.Parse(lbl_ColorID.Text);


                            paramsToStore[2] = new SqlParameter("@PrintID", SqlDbType.Int);
                            paramsToStore[2].Value = int.Parse(lbl_PrintID.Text);

                            paramsToStore[3] = new SqlParameter("@ss1", SqlDbType.Int);
                            paramsToStore[3].Value = convert2int(txt_CurrentQty1);  //Convert.ToInt32((txt_CurrentQty1.Text == "") ? "0" : txt_CurrentQty1.Text);

                            paramsToStore[4] = new SqlParameter("@ss2", SqlDbType.Int);
                            paramsToStore[4].Value = convert2int(txt_CurrentQty2);  //Convert.ToInt32((txt_CurrentQty2.Text == "") ? "0" : txt_CurrentQty2.Text);

                            paramsToStore[5] = new SqlParameter("@ss3", SqlDbType.Int);
                            paramsToStore[5].Value = convert2int(txt_CurrentQty3);  //Convert.ToInt32((txt_CurrentQty3.Text == "") ? "0" : txt_CurrentQty3.Text);

                            paramsToStore[6] = new SqlParameter("@ss4", SqlDbType.Int);

                            paramsToStore[6].Value = convert2int(txt_CurrentQty4);  // Convert.ToInt32((txt_CurrentQty4.Text == "") ? "0" : txt_CurrentQty4.Text);

                            paramsToStore[7] = new SqlParameter("@ss5", SqlDbType.Int);
                            paramsToStore[7].Value = convert2int(txt_CurrentQty5);  //Convert.ToInt32((txt_CurrentQty5.Text == "") ? "0" : txt_CurrentQty5.Text);

                            paramsToStore[8] = new SqlParameter("@ss6", SqlDbType.Int);
                            paramsToStore[8].Value = convert2int(txt_CurrentQty6);  // Convert.ToInt32((txt_CurrentQty6.Text == "") ? "0" : txt_CurrentQty6.Text);

                            paramsToStore[9] = new SqlParameter("@ss7", SqlDbType.Int);
                            paramsToStore[9].Value = convert2int(txt_CurrentQty7);  //Convert.ToInt32((txt_CurrentQty7.Text == "") ? "0" : txt_CurrentQty7.Text);

                            paramsToStore[10] = new SqlParameter("@ss8", SqlDbType.Int);
                            paramsToStore[10].Value = convert2int(txt_CurrentQty8);  //Convert.ToInt32((txt_CurrentQty8.Text == "") ? "0" : txt_CurrentQty8.Text);

                            paramsToStore[11] = new SqlParameter("@ss9", SqlDbType.Int);
                            paramsToStore[11].Value = convert2int(txt_CurrentQty9);  //Convert.ToInt32((txt_CurrentQty9.Text == "") ? "0" : txt_CurrentQty9.Text);

                            paramsToStore[12] = new SqlParameter("@ss10", SqlDbType.Int);
                            paramsToStore[12].Value = convert2int(txt_CurrentQty10);  //Convert.ToInt32((txt_CurrentQty10.Text == "") ? "0" : txt_CurrentQty10.Text);

                            paramsToStore[13] = new SqlParameter("@ss11", SqlDbType.Int);
                            paramsToStore[13].Value = convert2int(txt_CurrentQty11);  // Convert.ToInt32((txt_CurrentQty11.Text == "") ? "0" : txt_CurrentQty11.Text);


                            paramsToStore[14] = new SqlParameter("@ss12", SqlDbType.Int);
                            paramsToStore[14].Value = convert2int(txt_CurrentQty12);  // Convert.ToInt32((txt_CurrentQty12.Text == "") ? "0" : txt_CurrentQty12.Text);

                            paramsToStore[15] = new SqlParameter("@ss13", SqlDbType.Int);
                            paramsToStore[15].Value = convert2int(txt_CurrentQty13);  //  Convert.ToInt32((txt_CurrentQty13.Text == "") ? "0" : txt_CurrentQty13.Text);

                            paramsToStore[16] = new SqlParameter("@ss14", SqlDbType.Int);
                            paramsToStore[16].Value = convert2int(txt_CurrentQty14);  //  Convert.ToInt32((txt_CurrentQty14.Text == "") ? "0" : txt_CurrentQty14.Text);

                            paramsToStore[17] = new SqlParameter("@ss15", SqlDbType.Int);
                            paramsToStore[17].Value = convert2int(txt_CurrentQty15);  // Convert.ToInt32((txt_CurrentQty15.Text == "") ? "0" : txt_CurrentQty15.Text);

                            paramsToStore[18] = new SqlParameter("@Date", SqlDbType.NVarChar);
                            paramsToStore[18].Size = 50;
                            paramsToStore[18].Value = lblDate.Text;

                            paramsToStore[19] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                            paramsToStore[19].Size = 50;
                            paramsToStore[19].Value = Request.QueryString["Premises"].ToString();


                            paramsToStore[20] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                            paramsToStore[20].Size = 50;
                            paramsToStore[20].Value = Session["LoginName"].ToString();

                            paramsToStore[21] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                            paramsToStore[21].Size = 50;
                            paramsToStore[21].Value = softUserName;

                            paramsToStore[22] = new SqlParameter("@dep_id", SqlDbType.Int);
                            paramsToStore[22].Size = 50;
                            paramsToStore[22].Value = int.Parse(Request.QueryString["Dept"].ToString());

                            paramsToStore[23] = new SqlParameter("@KEyNo", SqlDbType.NVarChar);
                            paramsToStore[23].Value = lblkeyNo.Text;

                            paramsToStore[24] = new SqlParameter("@EdpNo", SqlDbType.NVarChar);
                            paramsToStore[24].Value = lbledpnumber.Text;
                            paramsToStore[25] = new SqlParameter("@party", SqlDbType.Int);
                            paramsToStore[25].Value = ddlJobber.SelectedValue;
                            paramsToStore[26] = new SqlParameter("@NewOrderNo", SqlDbType.VarChar);
                            paramsToStore[26].Value = ddl_OrderNo.SelectedValue;
                            paramsToStore[27] = new SqlParameter("@mode", SqlDbType.VarChar);
                            paramsToStore[27].Value = "2";
                            paramsToStore[28] = new SqlParameter("@embType", SqlDbType.VarChar);
                            if (Request.QueryString["Dept"].ToString() == "159" || Request.QueryString["Dept"].ToString() == "160")
                            {
                                paramsToStore[28].Value = drpCodes.SelectedValue;
                            }
                            else
                            {
                                paramsToStore[28].Value = "";
                            }
                            paramsToStore[29] = new SqlParameter("@remark", SqlDbType.VarChar);
                            paramsToStore[29].Value = txtremark.Text;

                            paramsToStore[30] = new SqlParameter("@WorkType", SqlDbType.VarChar);
                            paramsToStore[30].Value = DDLWorkType.SelectedValue;
                            paramsToStore[31] = new SqlParameter("@CostType", SqlDbType.VarChar);
                            paramsToStore[31].Value = DDLCostType.SelectedValue;
                            paramsToStore[32] = new SqlParameter("@Cost", SqlDbType.VarChar);
                            paramsToStore[32].Value = TxtCost.Text;

                            paramsToStore[33] = new SqlParameter("@FromParty", SqlDbType.VarChar);
                            paramsToStore[33].Value = ddlFromParty.SelectedValue;

                            int ret2 = 0;
                            ret2 = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertProdOrder", paramsToStore);
                            ret = ret + ret2;
                        }

                    }
                    //Production Entry Edit Mode Complete

                    try
                    {
                        DataTable dtchallan = commanclass.GetChallanDetail(ddl_OrderNo.SelectedValue);  //Mat Type-Fabric
                        if (dtchallan.Rows.Count > 0)
                        {
                            SqlParameter[] param = new SqlParameter[9];
                            param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                            param[0].Value = dtchallan.Rows[0]["keyno"].ToString();
                            param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                            param[1].Value = dtchallan.Rows[0]["CompCode"].ToString();
                            param[2] = new SqlParameter("@poprocessType", SqlDbType.VarChar);
                            param[2].Value = dtchallan.Rows[0]["poprocessType"].ToString();
                            param[3] = new SqlParameter("@challan_number", SqlDbType.VarChar);
                            param[3].Value = dtchallan.Rows[0]["Ch_Ord_No"].ToString();
                            param[4] = new SqlParameter("@Order_name", SqlDbType.VarChar);
                            param[4].Value = lblordername.Text;
                            param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                            param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                            param[6] = new SqlParameter("@vender", SqlDbType.Int);
                            param[6].Value = dtchallan.Rows[0]["party"].ToString();
                            param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                            param[7].Value = 2;
                            param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                            param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();

                            int ret2 = 0;
                            //  ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_insertStyleFabAcc", param);
                            ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueFab", param);
                            ret += ret + ret2;
                        }
                    }
                    catch { }
                    try
                    {
                        DataTable dtchallan = commanclass.GetChallanDetail(ddl_OrderNo.SelectedValue);  //Mat Type-Accessory
                        if (dtchallan.Rows.Count > 0)
                        {
                            SqlParameter[] param = new SqlParameter[9];
                            param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                            param[0].Value = dtchallan.Rows[0]["keyno"].ToString();
                            param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                            param[1].Value = dtchallan.Rows[0]["CompCode"].ToString();
                            param[2] = new SqlParameter("@poprocessType", SqlDbType.VarChar);
                            param[2].Value = dtchallan.Rows[0]["poprocessType"].ToString();
                            param[3] = new SqlParameter("@challan_number", SqlDbType.VarChar);
                            param[3].Value = dtchallan.Rows[0]["Ch_Ord_No"].ToString();
                            param[4] = new SqlParameter("@Order_name", SqlDbType.VarChar);
                            param[4].Value = lblordername.Text;
                            param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                            param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                            param[6] = new SqlParameter("@vender", SqlDbType.Int);
                            param[6].Value = dtchallan.Rows[0]["party"].ToString();
                            param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                            param[7].Value = 2;
                            param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                            param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();

                            int ret2 = 0;
                            //  ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_insertStyleFabAcc", param);
                            ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueAcc", param);
                            ret += ret + ret2;
                        }
                    }
                    catch { }

                    if (ret != 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);
                        SaveFlag("1");
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured, Please Try Again.');", true);
                        SaveFlag("0");
                        return;
                    }
                }  //If Grid Not Fill Properly.
                else
                {
                    return;
                }
            }
            catch { }
        }
        //****************************************//********************************Edit Mode End
        //Print Section
        DataTable dtextraPer = new DataTable();
        try { dtextraPer = commanclass.GetExtaPer(lblKeyNo.Text); }
        catch { }
        //********************************************************************************************************************************************//*******************************End Section
        string url = string.Empty;
        if (lblMode.Text == "Edit Mode")
        {
            // url = "../Print_Challan/Default_PrintPopup.aspx?ChllanNo=" + ddl_OrderNo.SelectedValue + "&ItemName=" + lblordername.Text + "&Extra_Per=" + dtextraPer.Rows[0]["EXTRA_PER"].ToString() + "";
            url = "../../../../../Reports/Default.aspx?Chno=" + ddl_OrderNo.SelectedValue + "&ChallanType=" + lblordername.Text;
        }
        else
        {
            //url = "../Print_Challan/Default_PrintPopup.aspx?ChllanNo=" + lblchallanno.Text + "&ItemName=" + lblordername.Text + "&Extra_Per=" + dtextraPer.Rows[0]["EXTRA_PER"].ToString() + "";
            url = "../../../../../Reports/Default.aspx?Chno=" + lblchallanno.Text + "&ChallanType=" + lblordername.Text;
        }
        string s = "window.open('" + url + "', 'popup_window322ippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1' );";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        if (lblMode.Text == "Add Mode")
            ScriptManager.RegisterStartupScript(this, this.GetType(), "tmp", "<script type='text/javascript'>parent.ajaxwinprodOrd.close();</script>", false);
        else
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Close_Window", "self.close();", true);
        // ShowUserInfoModalPopUp.Hide();
        //*****************************************End  
    }

    protected void imgsave_Click(object sender, ImageClickEventArgs e)
    {
        if (ddlJobber.SelectedValue == "0")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Data Can Not Be Saved Without Jobber.Please Select Jobber From List.');", true);
            return;
        }

        ModalPopupExtender1.Show();

        // imgsave.Enabled = false;
        //if (ddlJobber.SelectedValue == "0")
        //    return;
        //if (lblordername.Text.ToUpper() != "CUTTING ORDER" && lblordername.Text.ToUpper() != "CUTTING ORDER (TOP)" && lblordername.Text.ToUpper() != "CUTTING ORDER (SIZE SET)")
        //{
        //    SaveRecordOtherProcess();
        //}
        //else
        //{
        //    Insert();
        //}

    }


    void BlankValues()
    {
        gv_ProdSizeEntry.Visible = false;
        Gv_Update.Visible = true;
        DataTable dt1 = new DataTable();
        Gv_Update.DataSource = dt1;
        Gv_Update.Rebind();

        if (DateTime.Now.AddDays(-1).DayOfWeek.ToString() == "Sunday")
        {
            cdate.EndDate = DateTime.Now.AddDays(1);
            lblDate.Text = DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");
        }
        else
        {
            cdate.EndDate = DateTime.Now.AddDays(1);
            lblDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
        }
        lblDate.Enabled = true;
        lblKeyNo.Text = "";
        lblStyle.Text = "";
        lblBuyer.Text = "";
    }


    bool Save_AfterPP()
    {
        int checkPp = 0;
        string IP = "";
        string strHostName = "";
        DateTime datetime = Convert.ToDateTime(DateTime.Now.ToString());
        strHostName = System.Net.Dns.GetHostName();
        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
        IPAddress[] addr = ipEntry.AddressList;
        IP = addr[1].ToString();
        string UserName = Environment.UserName;
        string softUserName = commanclass.GetComputer_LanIP();



        for (int i = 0; i < grd_ProductionAvg.Items.Count; i++)
        {
            Label id = (Label)grd_ProductionAvg.Items[i].FindControl("lblStyleId");
            TextBox lblWidth = (TextBox)grd_ProductionAvg.Items[i].FindControl("lblWidth");
            DropDownList ddl_CutUom = (DropDownList)grd_ProductionAvg.Items[i].FindControl("ddl_CutUom");
            TextBox txtPrdAvg = (TextBox)grd_ProductionAvg.Items[i].FindControl("txtPrdAvg");
            Label lblprdAvg = (Label)grd_ProductionAvg.Items[i].FindControl("lblprdAvg");
            Label lblCutAvg = (Label)grd_ProductionAvg.Items[i].FindControl("lblCutAvg");
            Label lblprintid = (Label)grd_ProductionAvg.Items[i].FindControl("lblprintid");
            Label lblcolourid = (Label)grd_ProductionAvg.Items[i].FindControl("lblcolourid");
            Label lblqualityId = (Label)grd_ProductionAvg.Items[i].FindControl("lblqualityId");
            Label lblfabid = (Label)grd_ProductionAvg.Items[i].FindControl("lblfabid");
            Label lblProcessFabric = (Label)grd_ProductionAvg.Items[i].FindControl("lblProcessFabric");
            Label lblkeyNoPP = (Label)grd_ProductionAvg.Items[i].FindControl("lblkeyNoPP");
            Label lblPurchaseUnit = (Label)grd_ProductionAvg.Items[i].FindControl("lblPurchaseUnit");
            Label lblMatType = (Label)grd_ProductionAvg.Items[i].FindControl("lblMatType");
            Label lblSizeID = (Label)grd_ProductionAvg.Items[i].FindControl("lblSizeID");
            TextBox txtLayerWastage = (TextBox)grd_ProductionAvg.Items[i].FindControl("txtLayerWastage");
            TextBox txtCplPer = (TextBox)grd_ProductionAvg.Items[i].FindControl("txtCplPer");

            if (lblCutAvg.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Contact to EDP');", true);
                return false;
            }

            SqlParameter[] param = new SqlParameter[15];
            param[0] = new SqlParameter("@style_fabricId", SqlDbType.VarChar);
            param[0].Value = id.Text;

            param[1] = new SqlParameter("@Revised_cut_avg", SqlDbType.Float);
            param[1].Value = Convert.ToDecimal((txtPrdAvg.Text == "") ? 0 : Convert.ToDecimal(txtPrdAvg.Text));

            param[2] = new SqlParameter("@Fin_Width", SqlDbType.Int);
            param[2].Value = Convert.ToDecimal((lblWidth.Text == "") ? 0 : Convert.ToDecimal(lblWidth.Text));

            param[3] = new SqlParameter("@Fin_UOM", SqlDbType.Int);
            param[3].Value = Convert.ToInt32(ddl_CutUom.SelectedValue);
            param[4] = new SqlParameter("@mode", SqlDbType.Int);
            param[4].Value = "1";

            param[5] = new SqlParameter("@PP_Cut_Wastage", SqlDbType.Float);
            param[5].Value = Convert.ToDecimal((txtLayerWastage.Text == "") ? 0 : Convert.ToDecimal(txtLayerWastage.Text));

            param[6] = new SqlParameter("@PP_CPL_Wastage", SqlDbType.Float);
            param[6].Value = Convert.ToDecimal((txtCplPer.Text == "") ? 0 : Convert.ToDecimal(txtCplPer.Text));

            param[7] = new SqlParameter("@uom", SqlDbType.Int);
            param[7].Value = Convert.ToInt32(lblPurchaseUnit.Text);

            param[8] = new SqlParameter("@fabric", SqlDbType.Int);
            param[8].Value = Convert.ToInt32(lblfabid.Text);

            param[9] = new SqlParameter("@print", SqlDbType.Int);
            param[9].Value = Convert.ToInt32(lblprintid.Text);

            param[10] = new SqlParameter("@colour", SqlDbType.Int);
            param[10].Value = Convert.ToInt32(lblcolourid.Text);

            param[11] = new SqlParameter("@quality", SqlDbType.Int);
            param[11].Value = Convert.ToInt32(lblqualityId.Text);

            param[12] = new SqlParameter("@Fab_acc_Process", SqlDbType.VarChar);
            param[12].Value = lblProcessFabric.Text;

            param[13] = new SqlParameter("@MatType", SqlDbType.VarChar);
            param[13].Value = lblMatType.Text;

            param[14] = new SqlParameter("@SizeID", SqlDbType.VarChar);
            param[14].Value = lblSizeID.Text;

            checkPp = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderAfterPP", param);

            //style Fabric Updation Complete.
            // ***********************************************/////////////////////////
            //Insert Record In Style_fabric_Avg_log
            //////////SqlParameter[] param4 = new SqlParameter[2];
            //////////param4[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
            //////////param4[0].Value = lblkeyNoPP.Text;
            //////////param4[1] = new SqlParameter("@Style_Fab_ID_Show", SqlDbType.BigInt);
            //////////param4[1].Value = id.Text;
            //////////DataTable dt = new DataTable();
            //////////dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_Cutting_Bom_Style_Fab_ID", param4).Tables[0];
            //////////if (dt.Rows.Count > 0)
            //////////{
            //////////    for (int j = 0; j < dt.Rows.Count; j++)
            //////////    {
            //////////        SqlParameter[] param5 = new SqlParameter[19];
            //////////        param5[0] = new SqlParameter("@style_fabricId", SqlDbType.Int);
            //////////        param5[0].Value = id.Text;
            //////////        param5[1] = new SqlParameter("@Revised_cut_avg", SqlDbType.Float);
            //////////        param5[1].Value = Convert.ToDecimal((txtPrdAvg.Text == "") ? 0 : Convert.ToDecimal(txtPrdAvg.Text));
            //////////        param5[2] = new SqlParameter("@Fin_Width", SqlDbType.Int);
            //////////        param5[2].Value = Convert.ToDecimal((lblWidth.Text == "") ? 0 : Convert.ToDecimal(lblWidth.Text));

            //////////        param5[3] = new SqlParameter("@Fin_UOM", SqlDbType.Int);
            //////////        param5[3].Value = Convert.ToInt32(ddl_CutUom.SelectedValue);

            //////////        param5[4] = new SqlParameter("@cUserName", SqlDbType.VarChar);
            //////////        param5[4].Value = UserName;

            //////////        param5[5] = new SqlParameter("@sUserName", SqlDbType.VarChar);
            //////////        param5[5].Value = Session["LoginName"].ToString();

            //////////        param5[6] = new SqlParameter("@CompNAme", SqlDbType.VarChar);
            //////////        param5[6].Value = softUserName;

            //////////        param5[7] = new SqlParameter("@key_number", SqlDbType.VarChar);
            //////////        param5[7].Value = lblkeyNoPP.Text;
            //////////        param5[8] = new SqlParameter("@ch_ord_no", SqlDbType.VarChar);
            //////////        param5[8].Value = "";
            //////////        param5[9] = new SqlParameter("@timeCheck", SqlDbType.VarChar);
            //////////        param5[9].Value = lbltimecheck.Text;

            //////////        param5[10] = new SqlParameter("@fabric", SqlDbType.Int);
            //////////        param5[10].Value = Convert.ToInt32(dt.Rows[j]["Fabric"].ToString());

            //////////        param5[11] = new SqlParameter("@print", SqlDbType.Int);
            //////////        param5[11].Value = Convert.ToInt32(dt.Rows[j]["print"].ToString());

            //////////        param5[12] = new SqlParameter("@colour", SqlDbType.Int);
            //////////        param5[12].Value = Convert.ToInt32(dt.Rows[j]["colour"].ToString());

            //////////        param5[13] = new SqlParameter("@Quality", SqlDbType.Int);
            //////////        param5[13].Value = Convert.ToInt32(dt.Rows[j]["quality"].ToString());

            //////////        param5[14] = new SqlParameter("@uom", SqlDbType.Int);
            //////////        param5[14].Value = Convert.ToInt32(dt.Rows[j]["uom"].ToString());

            //////////        param5[15] = new SqlParameter("@Fab_acc_Process", SqlDbType.VarChar);
            //////////        param5[15].Value = dt.Rows[j]["Fab_acc_Process"].ToString();

            //////////        param5[16] = new SqlParameter("@mode", SqlDbType.Int);
            //////////        param5[16].Value = "5";

            //////////        param5[17] = new SqlParameter("@PP_Cut_Wastage", SqlDbType.Float);
            //////////        param5[17].Value = Convert.ToDecimal((txtLayerWastage.Text == "") ? 0 : Convert.ToDecimal(txtLayerWastage.Text));

            //////////        param5[18] = new SqlParameter("@PP_CPL_Wastage", SqlDbType.Float);
            //////////        param5[18].Value = Convert.ToDecimal((txtCplPer.Text == "") ? 0 : Convert.ToDecimal(txtCplPer.Text));

            //////////        checkPp = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderAfterPP", param5);
            //////////    }
            //////////}

            SqlParameter[] param5 = new SqlParameter[21];
            param5[0] = new SqlParameter("@style_fabricId", SqlDbType.Int);
            param5[0].Value = id.Text;
            param5[1] = new SqlParameter("@Revised_cut_avg", SqlDbType.Float);
            param5[1].Value = Convert.ToDecimal((txtPrdAvg.Text == "") ? 0 : Convert.ToDecimal(txtPrdAvg.Text));
            param5[2] = new SqlParameter("@Fin_Width", SqlDbType.Int);
            param5[2].Value = Convert.ToDecimal((lblWidth.Text == "") ? 0 : Convert.ToDecimal(lblWidth.Text));

            param5[3] = new SqlParameter("@Fin_UOM", SqlDbType.Int);
            param5[3].Value = Convert.ToInt32(ddl_CutUom.SelectedValue);

            param5[4] = new SqlParameter("@cUserName", SqlDbType.VarChar);
            param5[4].Value = UserName;

            param5[5] = new SqlParameter("@sUserName", SqlDbType.VarChar);
            param5[5].Value = Session["LoginName"].ToString();

            param5[6] = new SqlParameter("@CompNAme", SqlDbType.VarChar);
            param5[6].Value = softUserName;

            param5[7] = new SqlParameter("@key_number", SqlDbType.VarChar);
            param5[7].Value = lblkeyNoPP.Text;
            param5[8] = new SqlParameter("@ch_ord_no", SqlDbType.VarChar);
            param5[8].Value = "";
            param5[9] = new SqlParameter("@timeCheck", SqlDbType.VarChar);
            param5[9].Value = lbltimecheck.Text;

            param5[10] = new SqlParameter("@fabric", SqlDbType.Int);
            param5[10].Value = Convert.ToInt32(lblfabid.Text);

            param5[11] = new SqlParameter("@print", SqlDbType.Int);
            param5[11].Value = Convert.ToInt32(lblprintid.Text);

            param5[12] = new SqlParameter("@colour", SqlDbType.Int);
            param5[12].Value = Convert.ToInt32(lblcolourid.Text);

            param5[13] = new SqlParameter("@Quality", SqlDbType.Int);
            param5[13].Value = Convert.ToInt32(lblqualityId.Text);

            param5[14] = new SqlParameter("@uom", SqlDbType.Int);
            param5[14].Value = Convert.ToInt32(lblPurchaseUnit.Text);

            param5[15] = new SqlParameter("@Fab_acc_Process", SqlDbType.VarChar);
            param5[15].Value = lblProcessFabric.Text;

            param5[16] = new SqlParameter("@mode", SqlDbType.Int);
            param5[16].Value = "5";

            param5[17] = new SqlParameter("@PP_Cut_Wastage", SqlDbType.Float);
            param5[17].Value = Convert.ToDecimal((txtLayerWastage.Text == "") ? 0 : Convert.ToDecimal(txtLayerWastage.Text));

            param5[18] = new SqlParameter("@PP_CPL_Wastage", SqlDbType.Float);
            param5[18].Value = Convert.ToDecimal((txtCplPer.Text == "") ? 0 : Convert.ToDecimal(txtCplPer.Text));

            param5[19] = new SqlParameter("@SizeID", SqlDbType.VarChar);
            param5[19].Value = lblSizeID.Text;

            param5[20] = new SqlParameter("@MatType", SqlDbType.VarChar);
            param5[20].Value = lblMatType.Text;

            checkPp = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderAfterPP", param5);


        }

        for (int i = 0; i < grd_ProductionAvg.Items.Count; i++)
        {
            Label id = (Label)grd_ProductionAvg.Items[i].FindControl("lblStyleId");
            TextBox lblWidth = (TextBox)grd_ProductionAvg.Items[i].FindControl("lblWidth");
            DropDownList ddl_CutUom = (DropDownList)grd_ProductionAvg.Items[i].FindControl("ddl_CutUom");
            TextBox txtPrdAvg = (TextBox)grd_ProductionAvg.Items[i].FindControl("txtPrdAvg");
            Label lblprdAvg = (Label)grd_ProductionAvg.Items[i].FindControl("lblprdAvg");
            Label lblCutAvg = (Label)grd_ProductionAvg.Items[i].FindControl("lblCutAvg");
            Label lblprintid = (Label)grd_ProductionAvg.Items[i].FindControl("lblprintid");
            Label lblcolourid = (Label)grd_ProductionAvg.Items[i].FindControl("lblcolourid");
            Label lblqualityId = (Label)grd_ProductionAvg.Items[i].FindControl("lblqualityId");
            Label lblfabid = (Label)grd_ProductionAvg.Items[i].FindControl("lblfabid");
            Label lblProcessFabric = (Label)grd_ProductionAvg.Items[i].FindControl("lblProcessFabric");
            Label lblkeyNoPP = (Label)grd_ProductionAvg.Items[i].FindControl("lblkeyNoPP");
            Label lblPurchaseUnit = (Label)grd_ProductionAvg.Items[i].FindControl("lblPurchaseUnit");
            Label lblMatType = (Label)grd_ProductionAvg.Items[i].FindControl("lblMatType");

            TextBox txtLayerWastage = (TextBox)grd_ProductionAvg.Items[i].FindControl("txtLayerWastage");
            TextBox txtCplPer = (TextBox)grd_ProductionAvg.Items[i].FindControl("txtCplPer");
            //if (Convert.ToDecimal(txtPrdAvg.Text.Trim()) == Convert.ToDecimal(lblCutAvg.Text.Trim()))
            //{
            //    SqlParameter[] param1 = new SqlParameter[2];
            //    param1[0] = new SqlParameter("@style_fabricId", SqlDbType.Int);
            //    param1[0].Value = id.Text;
            //    param1[1] = new SqlParameter("@mode", SqlDbType.Int);
            //    param1[1].Value = "2";
            //    checkPp = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderAfterPP", param1);
            //}
            //else
            //{
            string str3 = string.Empty;
            if (Convert.ToDecimal(txtPrdAvg.Text.Trim()) == Convert.ToDecimal(gb.ConvertToFloat(lblprdAvg.Text.Trim(), 0)))
            {
                SqlParameter[] param2 = new SqlParameter[3];
                param2[0] = new SqlParameter("@style_fabricId", SqlDbType.Int);
                param2[0].Value = id.Text;
                param2[1] = new SqlParameter("@mode", SqlDbType.Int);
                param2[1].Value = "3";
                param2[2] = new SqlParameter("@MatType", SqlDbType.VarChar);
                param2[2].Value = lblMatType.Text;
                checkPp = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderAfterPP", param2);
            }
            else
            {
                SqlParameter[] param3 = new SqlParameter[3];
                param3[0] = new SqlParameter("@style_fabricId", SqlDbType.Int);
                param3[0].Value = id.Text;
                param3[1] = new SqlParameter("@mode", SqlDbType.Int);
                param3[1].Value = "4";
                param3[2] = new SqlParameter("@MatType", SqlDbType.VarChar);
                param3[2].Value = lblMatType.Text;
                checkPp = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderAfterPP", param3);
            }
            //}

        }

        //}
        //catch { }
        if (checkPp > 0)
            return true;
        else
            return false;
    }

    protected void btnFinalSave_Click(object sender, EventArgs e)
    {
        int checkPp = 0;
        int ret = 0;
        string IP = "";
        string strHostName = "";
        DateTime datetime = Convert.ToDateTime(DateTime.Now.ToString());
        strHostName = System.Net.Dns.GetHostName();
        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
        IPAddress[] addr = ipEntry.AddressList;
        IP = addr[1].ToString();
        string UserName = Environment.UserName;
        string softUserName = Request.UserHostAddress;  //commanclass.GetComputer_LanIP();
        if (CheckAfterPPBlank(grd_ProductionAvg) == true)
        { }
        else
        {
            return;
        }

        if (lblMode.Text == "Add Mode")
        {
            if (Request.QueryString["dep_id"].ToString() == "2")
            {
                DataTable dtStyleCheck = GetData(Request.QueryString["Premises"].ToString().Trim(), Request.QueryString["Date"].ToString().Trim(), Request.QueryString["dep_id"].ToString(), Request.QueryString["StyleID"].ToString());
                if (dtStyleCheck.Rows.Count > 0)
                {
                    try
                    {
                        if (Save_AfterPP() == true)
                        {
                            try
                            {
                                string StrCheck = string.Empty;
                                DataTable dt = new DataTable();

                                StrCheck = "Select * from Production where Ch_Ord_No='" + lblchallanno.Text + "' ";
                                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];
                                if (dt.Rows.Count > 0)
                                {
                                    GenerateChallanNo(Request.QueryString["Premises"].ToString(), Request.QueryString["Date"].ToString(), Request.QueryString["KeyNo"].ToString(), Request.QueryString["Dept"].ToString());
                                }

                                DataTable dtC = new DataTable();
                                string str = "Select * from Production where KeyNo = '" + Request.QueryString["KeyNo"].ToString() + "' and PoProcessType = 2 ";
                                dtC = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

                                if (int.Parse(Request.QueryString["dep_id"].ToString()) == 2 && dtC.Rows.Count == 0)
                                {
                                    str = "Update OrderWise Set Act_Complete_Date = '" + Request.QueryString["Date"].ToString().Trim() + "',STATUS =  'Complete' where  ACT_NAME  = 480 and Key_No = '" + Request.QueryString["KeyNo"].ToString() + "'";
                                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                                }

                                for (int i = 0; i < gv_ProdSizeEntry.Items.Count; i++)
                                {
                                    Label lbl_StyleID = (Label)gv_ProdSizeEntry.Items[i].FindControl("lbl_StyleID");
                                    Label lbl_ColorID = (Label)gv_ProdSizeEntry.Items[i].FindControl("lbl_ColorID");
                                    Label lbl_PrintID = (Label)gv_ProdSizeEntry.Items[i].FindControl("lbl_PrintID");
                                    Label lblkeyNo = (Label)gv_ProdSizeEntry.Items[i].FindControl("lblkeyNo");
                                    Label lbledpnumber = (Label)gv_ProdSizeEntry.Items[i].FindControl("lbledpnumber");
                                    Label lbl_BalTotal = (Label)gv_ProdSizeEntry.Items[i].FindControl("lbl_BalTotal");

                                    TextBox txt_CurrentQty1 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty1");
                                    TextBox txt_CurrentQty2 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty2");
                                    TextBox txt_CurrentQty3 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty3");
                                    TextBox txt_CurrentQty4 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty4");
                                    TextBox txt_CurrentQty5 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty5");
                                    TextBox txt_CurrentQty6 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty6");
                                    TextBox txt_CurrentQty7 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty7");
                                    TextBox txt_CurrentQty8 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty8");
                                    TextBox txt_CurrentQty9 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty9");
                                    TextBox txt_CurrentQty10 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty10");
                                    TextBox txt_CurrentQty11 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty11");
                                    TextBox txt_CurrentQty12 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty12");
                                    TextBox txt_CurrentQty13 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty13");
                                    TextBox txt_CurrentQty14 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty14");
                                    TextBox txt_CurrentQty15 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty15");
                                    int tot_qty = 0;
                                    tot_qty = ((txt_CurrentQty1.Text == "") ? 0 : int.Parse(txt_CurrentQty1.Text)) + ((txt_CurrentQty2.Text == "") ? 0 : int.Parse(txt_CurrentQty2.Text)) + ((txt_CurrentQty3.Text == "") ? 0 : int.Parse(txt_CurrentQty3.Text)) + ((txt_CurrentQty4.Text == "") ? 0 : int.Parse(txt_CurrentQty4.Text)) + ((txt_CurrentQty5.Text == "") ? 0 : int.Parse(txt_CurrentQty5.Text)) + ((txt_CurrentQty6.Text == "") ? 0 : int.Parse(txt_CurrentQty6.Text)) + ((txt_CurrentQty7.Text == "") ? 0 : int.Parse(txt_CurrentQty7.Text)) + ((txt_CurrentQty8.Text == "") ? 0 : int.Parse(txt_CurrentQty8.Text)) + ((txt_CurrentQty9.Text == "") ? 0 : int.Parse(txt_CurrentQty9.Text)) + ((txt_CurrentQty10.Text == "") ? 0 : int.Parse(txt_CurrentQty10.Text)) + ((txt_CurrentQty11.Text == "") ? 0 : int.Parse(txt_CurrentQty11.Text)) + ((txt_CurrentQty12.Text == "") ? 0 : int.Parse(txt_CurrentQty12.Text)) + ((txt_CurrentQty13.Text == "") ? 0 : int.Parse(txt_CurrentQty13.Text)) + ((txt_CurrentQty14.Text == "") ? 0 : int.Parse(txt_CurrentQty14.Text)) + ((txt_CurrentQty15.Text == "") ? 0 : int.Parse(txt_CurrentQty15.Text));
                                    if (txt_CurrentQty1.Text != "0" || txt_CurrentQty2.Text != "0" || txt_CurrentQty3.Text != "0" || txt_CurrentQty4.Text != "0" || txt_CurrentQty5.Text != "0" || txt_CurrentQty6.Text != "0" || txt_CurrentQty7.Text != "0" || txt_CurrentQty8.Text != "0" || txt_CurrentQty9.Text != "0" || txt_CurrentQty10.Text != "0" || txt_CurrentQty11.Text != "0" || txt_CurrentQty12.Text != "0" || txt_CurrentQty13.Text != "0" || txt_CurrentQty14.Text != "0" || txt_CurrentQty15.Text != "0")
                                    {
                                        if (tot_qty > int.Parse(lbl_BalTotal.Text))
                                        {
                                            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Entered Quantity Can Not Be More than Balance Quantity.');", true);
                                            return;
                                        }

                                        SqlParameter[] paramsToStore = new SqlParameter[36];
                                        paramsToStore[0] = new SqlParameter("@Style", SqlDbType.NVarChar);
                                        paramsToStore[0].Size = 200;
                                        paramsToStore[0].Value = lbl_StyleID.Text;
                                        paramsToStore[1] = new SqlParameter("@ColorID", SqlDbType.Int);
                                        paramsToStore[1].Value = int.Parse(lbl_ColorID.Text);

                                        paramsToStore[2] = new SqlParameter("@PrintID", SqlDbType.Int);
                                        paramsToStore[2].Value = int.Parse(lbl_PrintID.Text);

                                        paramsToStore[3] = new SqlParameter("@ss1", SqlDbType.Int);
                                        paramsToStore[3].Value = convert2int(txt_CurrentQty1);  //  Convert.ToInt32((txt_CurrentQty1.Text == "") ? "0" : txt_CurrentQty1.Text);

                                        paramsToStore[4] = new SqlParameter("@ss2", SqlDbType.Int);
                                        paramsToStore[4].Value = convert2int(txt_CurrentQty2);// Convert.ToInt32((txt_CurrentQty2.Text == "") ? "0" : txt_CurrentQty2.Text);

                                        paramsToStore[5] = new SqlParameter("@ss3", SqlDbType.Int);
                                        paramsToStore[5].Value = convert2int(txt_CurrentQty3);// Convert.ToInt32((txt_CurrentQty3.Text == "") ? "0" : txt_CurrentQty3.Text);

                                        paramsToStore[6] = new SqlParameter("@ss4", SqlDbType.Int);
                                        paramsToStore[6].Value = convert2int(txt_CurrentQty4);//Convert.ToInt32((txt_CurrentQty4.Text == "") ? "0" : txt_CurrentQty4.Text);

                                        paramsToStore[7] = new SqlParameter("@ss5", SqlDbType.Int);
                                        paramsToStore[7].Value = convert2int(txt_CurrentQty5);// Convert.ToInt32((txt_CurrentQty5.Text == "") ? "0" : txt_CurrentQty5.Text);

                                        paramsToStore[8] = new SqlParameter("@ss6", SqlDbType.Int);
                                        paramsToStore[8].Value = convert2int(txt_CurrentQty6);// Convert.ToInt32((txt_CurrentQty6.Text == "") ? "0" : txt_CurrentQty6.Text);

                                        paramsToStore[9] = new SqlParameter("@ss7", SqlDbType.Int);
                                        paramsToStore[9].Value = convert2int(txt_CurrentQty7); //Convert.ToInt32((txt_CurrentQty7.Text == "") ? "0" : txt_CurrentQty7.Text);

                                        paramsToStore[10] = new SqlParameter("@ss8", SqlDbType.Int);
                                        paramsToStore[10].Value = convert2int(txt_CurrentQty8); // Convert.ToInt32((txt_CurrentQty8.Text == "") ? "0" : txt_CurrentQty8.Text);

                                        paramsToStore[11] = new SqlParameter("@ss9", SqlDbType.Int);
                                        paramsToStore[11].Value = convert2int(txt_CurrentQty9); //Convert.ToInt32((txt_CurrentQty9.Text == "") ? "0" : txt_CurrentQty9.Text);

                                        paramsToStore[12] = new SqlParameter("@ss10", SqlDbType.Int);
                                        paramsToStore[12].Value = convert2int(txt_CurrentQty10); // Convert.ToInt32((txt_CurrentQty10.Text == "") ? "0" : txt_CurrentQty10.Text);

                                        paramsToStore[13] = new SqlParameter("@ss11", SqlDbType.Int);
                                        paramsToStore[13].Value = convert2int(txt_CurrentQty11); //Convert.ToInt32((txt_CurrentQty11.Text == "") ? "0" : txt_CurrentQty11.Text);

                                        paramsToStore[14] = new SqlParameter("@ss12", SqlDbType.Int);
                                        paramsToStore[14].Value = convert2int(txt_CurrentQty12); //Convert.ToInt32((txt_CurrentQty12.Text == "") ? "0" : txt_CurrentQty12.Text);

                                        paramsToStore[15] = new SqlParameter("@ss13", SqlDbType.Int);
                                        paramsToStore[15].Value = convert2int(txt_CurrentQty13); //Convert.ToInt32((txt_CurrentQty13.Text == "") ? "0" : txt_CurrentQty13.Text);

                                        paramsToStore[16] = new SqlParameter("@ss14", SqlDbType.Int);
                                        paramsToStore[16].Value = convert2int(txt_CurrentQty14); //Convert.ToInt32((txt_CurrentQty14.Text == "") ? "0" : txt_CurrentQty14.Text);

                                        paramsToStore[17] = new SqlParameter("@ss15", SqlDbType.Int);
                                        paramsToStore[17].Value = convert2int(txt_CurrentQty15); //Convert.ToInt32((txt_CurrentQty15.Text == "") ? "0" : txt_CurrentQty15.Text);

                                        paramsToStore[18] = new SqlParameter("@Date", SqlDbType.NVarChar);
                                        paramsToStore[18].Size = 50;
                                        paramsToStore[18].Value = Request.QueryString["Date"].ToString().Trim();

                                        paramsToStore[19] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                                        paramsToStore[19].Size = 50;
                                        paramsToStore[19].Value = Request.QueryString["Premises"].ToString().Trim();

                                        if (Session.Count == 0)
                                        {
                                            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Session Expired!Please Re-Login To continue');", true);
                                            return;
                                        }
                                        paramsToStore[20] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                                        paramsToStore[20].Size = 50;
                                        paramsToStore[20].Value = Session["LoginName"].ToString();

                                        paramsToStore[21] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                                        paramsToStore[21].Size = 50;
                                        paramsToStore[21].Value = softUserName;

                                        paramsToStore[22] = new SqlParameter("@dep_id", SqlDbType.Int);
                                        paramsToStore[22].Size = 50;
                                        paramsToStore[22].Value = int.Parse(Request.QueryString["dep_id"].ToString());

                                        paramsToStore[23] = new SqlParameter("@KEyNo", SqlDbType.NVarChar);
                                        paramsToStore[23].Value = lblkeyNo.Text;

                                        paramsToStore[24] = new SqlParameter("@EdpNo", SqlDbType.NVarChar);
                                        paramsToStore[24].Value = lbledpnumber.Text;

                                        paramsToStore[25] = new SqlParameter("@party", SqlDbType.Int);
                                        paramsToStore[25].Value = ddlJobber.SelectedValue;

                                        paramsToStore[26] = new SqlParameter("@NewOrderNo", SqlDbType.VarChar);
                                        paramsToStore[26].Value = lblchallanno.Text;
                                        paramsToStore[27] = new SqlParameter("@mode", SqlDbType.VarChar);
                                        paramsToStore[27].Value = "1";
                                        paramsToStore[28] = new SqlParameter("@embType", SqlDbType.VarChar);
                                        paramsToStore[28].Value = "";

                                        paramsToStore[29] = new SqlParameter("@remark", SqlDbType.VarChar);
                                        paramsToStore[29].Value = ((txtremark.Text == "") ? "" : txtremark.Text);

                                        paramsToStore[30] = new SqlParameter("@WorkType", SqlDbType.VarChar);
                                        paramsToStore[30].Value = ((DDLWorkType.Text == "") ? "" : DDLWorkType.Text);

                                        paramsToStore[31] = new SqlParameter("@CostType", SqlDbType.VarChar);
                                        paramsToStore[31].Value = ((DDLCostType.Text == "") ? "" : DDLCostType.Text);

                                        paramsToStore[32] = new SqlParameter("@Cost", SqlDbType.VarChar);
                                        paramsToStore[32].Value = ((TxtCost.Text == "") ? "" : TxtCost.Text);

                                        if (int.Parse(Request.QueryString["dep_id"].ToString()) == 2)
                                        {
                                            paramsToStore[33] = new SqlParameter("@OrderType", SqlDbType.Int);
                                            paramsToStore[33].Value = RdBulk.Checked == true ? 0 : 1;
                                        }
                                        else
                                        {
                                            paramsToStore[33] = new SqlParameter("@OrderType", SqlDbType.Int);
                                            paramsToStore[33].Value = 3;
                                        }

                                        paramsToStore[34] = new SqlParameter("@GST_BillNo", SqlDbType.VarChar);
                                        paramsToStore[34].Value = txtBillHeadValue.Text;
                                        paramsToStore[35] = new SqlParameter("@GST_ApproxVal", SqlDbType.VarChar);
                                        paramsToStore[35].Value = txtApproxValue.Text;

                                        ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertProdOrder", paramsToStore);


                                        //Style Entry
                                    }

                                }



                            }
                            catch { }  //End Production Entry
                            try
                            {
                                DataTable dtchallan = commanclass.GetChallanDetail(lblchallanno.Text);  //Mat Type-Fabric
                                if (dtchallan.Rows.Count > 0)
                                {
                                    SqlParameter[] param = new SqlParameter[9];
                                    param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                                    param[0].Value = dtchallan.Rows[0]["keyno"].ToString();
                                    param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                                    param[1].Value = dtchallan.Rows[0]["CompCode"].ToString();
                                    param[2] = new SqlParameter("@poprocessType", SqlDbType.VarChar);
                                    param[2].Value = dtchallan.Rows[0]["poprocessType"].ToString();
                                    param[3] = new SqlParameter("@challan_number", SqlDbType.VarChar);
                                    param[3].Value = dtchallan.Rows[0]["Ch_Ord_No"].ToString();
                                    param[4] = new SqlParameter("@Order_name", SqlDbType.VarChar);
                                    param[4].Value = lblordername.Text;
                                    param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                                    param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                                    param[6] = new SqlParameter("@vender", SqlDbType.Int);
                                    param[6].Value = dtchallan.Rows[0]["party"].ToString();
                                    param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                                    param[7].Value = 1;
                                    param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                                    param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();

                                    int ret2 = 0;
                                    //  ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_insertStyleFabAcc", param);
                                    ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueFab", param);
                                    ret += ret + ret2;
                                }
                            }
                            catch { }  //Mat Fab End
                            try
                            {
                                DataTable dtchallan = commanclass.GetChallanDetail(lblchallanno.Text);  //Mat Type-Accessory
                                if (dtchallan.Rows.Count > 0)
                                {
                                    SqlParameter[] param = new SqlParameter[9];
                                    param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                                    param[0].Value = dtchallan.Rows[0]["keyno"].ToString();
                                    param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                                    param[1].Value = dtchallan.Rows[0]["CompCode"].ToString();
                                    param[2] = new SqlParameter("@poprocessType", SqlDbType.VarChar);
                                    param[2].Value = dtchallan.Rows[0]["poprocessType"].ToString();
                                    param[3] = new SqlParameter("@challan_number", SqlDbType.VarChar);
                                    param[3].Value = dtchallan.Rows[0]["Ch_Ord_No"].ToString();
                                    param[4] = new SqlParameter("@Order_name", SqlDbType.VarChar);
                                    param[4].Value = lblordername.Text;
                                    param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                                    param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                                    param[6] = new SqlParameter("@vender", SqlDbType.Int);
                                    param[6].Value = dtchallan.Rows[0]["party"].ToString();
                                    param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                                    param[7].Value = 1;
                                    param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                                    param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();

                                    int ret2 = 0;
                                    //  ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_insertStyleFabAcc", param);
                                    ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueAcc", param);
                                    ret += ret + ret2;
                                }
                            }
                            catch { }

                            if (ret != 0)
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);
                                SaveFlag("1");
                                if (lbltimecheck.Text != "")
                                    UpdatePPAfterChallan(lblchallanno.Text, lblKeyNo.Text);
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured, Please Try Again.');", true);
                                SaveFlag("0");
                                return;
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('No BOM Record Found.Please Entry In BOM First And Try Again.');", true);
                            return;
                        }
                    }


                    catch { }
                }   // main  dtstylexeits End
                else
                {
                    SaveFlag("0");
                    return;
                }
            }  //For Cutting Top /Cutting Size Set
            else if (Request.QueryString["dep_id"].ToString() == "493" || Request.QueryString["dep_id"].ToString() == "494")
            {
                try
                {
                    if (Save_AfterPP() == true)
                    {
                        try
                        {
                            string StrCheck = "Select * from Production where Ch_Ord_No='" + lblchallanno.Text + "' ";
                            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];
                            if (dt.Rows.Count > 0)
                            {
                                GenerateChallanNo(Request.QueryString["Premises"].ToString(), Request.QueryString["Date"].ToString(), Request.QueryString["KeyNo"].ToString(), Request.QueryString["Dept"].ToString());
                            }


                            for (int i = 0; i < gv_ProdSizeEntry.Items.Count; i++)
                            {
                                Label lbl_StyleID = (Label)gv_ProdSizeEntry.Items[i].FindControl("lbl_StyleID");
                                Label lbl_ColorID = (Label)gv_ProdSizeEntry.Items[i].FindControl("lbl_ColorID");
                                Label lbl_PrintID = (Label)gv_ProdSizeEntry.Items[i].FindControl("lbl_PrintID");
                                Label lblkeyNo = (Label)gv_ProdSizeEntry.Items[i].FindControl("lblkeyNo");
                                Label lbledpnumber = (Label)gv_ProdSizeEntry.Items[i].FindControl("lbledpnumber");
                                Label lbl_BalTotal = (Label)gv_ProdSizeEntry.Items[i].FindControl("lbl_BalTotal");
                                TextBox txt_CurrentQty1 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty1");
                                TextBox txt_CurrentQty2 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty2");
                                TextBox txt_CurrentQty3 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty3");
                                TextBox txt_CurrentQty4 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty4");
                                TextBox txt_CurrentQty5 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty5");
                                TextBox txt_CurrentQty6 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty6");
                                TextBox txt_CurrentQty7 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty7");
                                TextBox txt_CurrentQty8 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty8");
                                TextBox txt_CurrentQty9 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty9");
                                TextBox txt_CurrentQty10 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty10");
                                TextBox txt_CurrentQty11 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty11");
                                TextBox txt_CurrentQty12 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty12");
                                TextBox txt_CurrentQty13 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty13");
                                TextBox txt_CurrentQty14 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty14");
                                TextBox txt_CurrentQty15 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty15");
                                int tot_qty = 0;
                                // tot_qty = int.Parse(txt_CurrentQty1.Text) + int.Parse(txt_CurrentQty2.Text) + int.Parse(txt_CurrentQty3.Text) + int.Parse(txt_CurrentQty4.Text) + int.Parse(txt_CurrentQty5.Text) + int.Parse(txt_CurrentQty6.Text) + int.Parse(txt_CurrentQty7.Text) + int.Parse(txt_CurrentQty8.Text) + int.Parse(txt_CurrentQty9.Text) + int.Parse(txt_CurrentQty10.Text) + int.Parse(txt_CurrentQty11.Text) + int.Parse(txt_CurrentQty12.Text) + int.Parse(txt_CurrentQty13.Text) + int.Parse(txt_CurrentQty14.Text) + int.Parse(txt_CurrentQty15.Text);
                                tot_qty = ((txt_CurrentQty1.Text == "") ? 0 : int.Parse(txt_CurrentQty1.Text)) + ((txt_CurrentQty2.Text == "") ? 0 : int.Parse(txt_CurrentQty2.Text)) + ((txt_CurrentQty3.Text == "") ? 0 : int.Parse(txt_CurrentQty3.Text)) + ((txt_CurrentQty4.Text == "") ? 0 : int.Parse(txt_CurrentQty4.Text)) + ((txt_CurrentQty5.Text == "") ? 0 : int.Parse(txt_CurrentQty5.Text)) + ((txt_CurrentQty6.Text == "") ? 0 : int.Parse(txt_CurrentQty6.Text)) + ((txt_CurrentQty7.Text == "") ? 0 : int.Parse(txt_CurrentQty7.Text)) + ((txt_CurrentQty8.Text == "") ? 0 : int.Parse(txt_CurrentQty8.Text)) + ((txt_CurrentQty9.Text == "") ? 0 : int.Parse(txt_CurrentQty9.Text)) + ((txt_CurrentQty10.Text == "") ? 0 : int.Parse(txt_CurrentQty10.Text)) + ((txt_CurrentQty11.Text == "") ? 0 : int.Parse(txt_CurrentQty11.Text)) + ((txt_CurrentQty12.Text == "") ? 0 : int.Parse(txt_CurrentQty12.Text)) + ((txt_CurrentQty13.Text == "") ? 0 : int.Parse(txt_CurrentQty13.Text)) + ((txt_CurrentQty14.Text == "") ? 0 : int.Parse(txt_CurrentQty14.Text)) + ((txt_CurrentQty15.Text == "") ? 0 : int.Parse(txt_CurrentQty15.Text));
                                if (txt_CurrentQty1.Text != "0" || txt_CurrentQty2.Text != "0" || txt_CurrentQty3.Text != "0" || txt_CurrentQty4.Text != "0" || txt_CurrentQty5.Text != "0" || txt_CurrentQty6.Text != "0" || txt_CurrentQty7.Text != "0" || txt_CurrentQty8.Text != "0" || txt_CurrentQty9.Text != "0" || txt_CurrentQty10.Text != "0" || txt_CurrentQty11.Text != "0" || txt_CurrentQty12.Text != "0" || txt_CurrentQty13.Text != "0" || txt_CurrentQty14.Text != "0" || txt_CurrentQty15.Text != "0")
                                {
                                    if (tot_qty > int.Parse(lbl_BalTotal.Text))
                                    {
                                        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Entered Quantity Can Not Be More than Balance Quantity.');", true);
                                        return;
                                    }
                                    SqlParameter[] paramsToStore = new SqlParameter[35];
                                    paramsToStore[0] = new SqlParameter("@Style", SqlDbType.NVarChar);
                                    paramsToStore[0].Size = 200;
                                    paramsToStore[0].Value = lbl_StyleID.Text;
                                    paramsToStore[1] = new SqlParameter("@ColorID", SqlDbType.Int);
                                    paramsToStore[1].Value = int.Parse(lbl_ColorID.Text);

                                    paramsToStore[2] = new SqlParameter("@PrintID", SqlDbType.Int);
                                    paramsToStore[2].Value = int.Parse(lbl_PrintID.Text);

                                    paramsToStore[3] = new SqlParameter("@ss1", SqlDbType.Int);
                                    paramsToStore[3].Value = convert2int(txt_CurrentQty1);// Convert.ToInt32((txt_CurrentQty1.Text == "") ? "0" : txt_CurrentQty1.Text);

                                    paramsToStore[4] = new SqlParameter("@ss2", SqlDbType.Int);
                                    paramsToStore[4].Value = convert2int(txt_CurrentQty2);// Convert.ToInt32((txt_CurrentQty2.Text == "") ? "0" : txt_CurrentQty2.Text);

                                    paramsToStore[5] = new SqlParameter("@ss3", SqlDbType.Int);
                                    paramsToStore[5].Value = convert2int(txt_CurrentQty3);// Convert.ToInt32((txt_CurrentQty3.Text == "") ? "0" : txt_CurrentQty3.Text);

                                    paramsToStore[6] = new SqlParameter("@ss4", SqlDbType.Int);

                                    paramsToStore[6].Value = convert2int(txt_CurrentQty4);// Convert.ToInt32((txt_CurrentQty4.Text == "") ? "0" : txt_CurrentQty4.Text);

                                    paramsToStore[7] = new SqlParameter("@ss5", SqlDbType.Int);
                                    paramsToStore[7].Value = convert2int(txt_CurrentQty5);//Convert.ToInt32((txt_CurrentQty5.Text == "") ? "0" : txt_CurrentQty5.Text);

                                    paramsToStore[8] = new SqlParameter("@ss6", SqlDbType.Int);
                                    paramsToStore[8].Value = convert2int(txt_CurrentQty6);//Convert.ToInt32((txt_CurrentQty6.Text == "") ? "0" : txt_CurrentQty6.Text);

                                    paramsToStore[9] = new SqlParameter("@ss7", SqlDbType.Int);
                                    paramsToStore[9].Value = convert2int(txt_CurrentQty7);//Convert.ToInt32((txt_CurrentQty7.Text == "") ? "0" : txt_CurrentQty7.Text);

                                    paramsToStore[10] = new SqlParameter("@ss8", SqlDbType.Int);
                                    paramsToStore[10].Value = convert2int(txt_CurrentQty8);//Convert.ToInt32((txt_CurrentQty8.Text == "") ? "0" : txt_CurrentQty8.Text);

                                    paramsToStore[11] = new SqlParameter("@ss9", SqlDbType.Int);
                                    paramsToStore[11].Value = convert2int(txt_CurrentQty9);//Convert.ToInt32((txt_CurrentQty9.Text == "") ? "0" : txt_CurrentQty9.Text);

                                    paramsToStore[12] = new SqlParameter("@ss10", SqlDbType.Int);
                                    paramsToStore[12].Value = convert2int(txt_CurrentQty10);//Convert.ToInt32((txt_CurrentQty10.Text == "") ? "0" : txt_CurrentQty10.Text);

                                    paramsToStore[13] = new SqlParameter("@ss11", SqlDbType.Int);
                                    paramsToStore[13].Value = convert2int(txt_CurrentQty11);// Convert.ToInt32((txt_CurrentQty11.Text == "") ? "0" : txt_CurrentQty11.Text);


                                    paramsToStore[14] = new SqlParameter("@ss12", SqlDbType.Int);
                                    paramsToStore[14].Value = convert2int(txt_CurrentQty12);// Convert.ToInt32((txt_CurrentQty12.Text == "") ? "0" : txt_CurrentQty12.Text);

                                    paramsToStore[15] = new SqlParameter("@ss13", SqlDbType.Int);
                                    paramsToStore[15].Value = convert2int(txt_CurrentQty13);// Convert.ToInt32((txt_CurrentQty13.Text == "") ? "0" : txt_CurrentQty13.Text);

                                    paramsToStore[16] = new SqlParameter("@ss14", SqlDbType.Int);
                                    paramsToStore[16].Value = convert2int(txt_CurrentQty14);//Convert.ToInt32((txt_CurrentQty14.Text == "") ? "0" : txt_CurrentQty14.Text);

                                    paramsToStore[17] = new SqlParameter("@ss15", SqlDbType.Int);
                                    paramsToStore[17].Value = convert2int(txt_CurrentQty15);// Convert.ToInt32((txt_CurrentQty15.Text == "") ? "0" : txt_CurrentQty15.Text);

                                    paramsToStore[18] = new SqlParameter("@Date", SqlDbType.NVarChar);
                                    paramsToStore[18].Size = 50;
                                    paramsToStore[18].Value = Request.QueryString["Date"].ToString().Trim();

                                    paramsToStore[19] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                                    paramsToStore[19].Size = 50;
                                    paramsToStore[19].Value = Request.QueryString["Premises"].ToString().Trim();

                                    if (Session.Count == 0)
                                    {
                                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Session Expired!Please Re-Login To continue');", true);
                                        return;
                                    }
                                    paramsToStore[20] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                                    paramsToStore[20].Size = 50;
                                    paramsToStore[20].Value = Session["LoginName"].ToString();

                                    paramsToStore[21] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                                    paramsToStore[21].Size = 50;
                                    paramsToStore[21].Value = softUserName;

                                    paramsToStore[22] = new SqlParameter("@dep_id", SqlDbType.Int);
                                    paramsToStore[22].Size = 50;
                                    paramsToStore[22].Value = int.Parse(Request.QueryString["dep_id"].ToString());

                                    paramsToStore[23] = new SqlParameter("@KEyNo", SqlDbType.NVarChar);
                                    paramsToStore[23].Value = lblkeyNo.Text;

                                    paramsToStore[24] = new SqlParameter("@EdpNo", SqlDbType.NVarChar);
                                    paramsToStore[24].Value = lbledpnumber.Text;

                                    paramsToStore[25] = new SqlParameter("@party", SqlDbType.Int);
                                    paramsToStore[25].Value = ddlJobber.SelectedValue;
                                    paramsToStore[26] = new SqlParameter("@NewOrderNo", SqlDbType.VarChar);
                                    paramsToStore[26].Value = lblchallanno.Text;
                                    paramsToStore[27] = new SqlParameter("@mode", SqlDbType.VarChar);
                                    paramsToStore[27].Value = "1";
                                    paramsToStore[28] = new SqlParameter("@embType", SqlDbType.VarChar);
                                    paramsToStore[28].Value = "";
                                    paramsToStore[29] = new SqlParameter("@remark", SqlDbType.VarChar);
                                    paramsToStore[29].Value = ((txtremark.Text == "") ? "" : txtremark.Text);

                                    paramsToStore[30] = new SqlParameter("@WorkType", SqlDbType.VarChar);
                                    paramsToStore[30].Value = ((DDLWorkType.Text == "") ? "" : DDLWorkType.Text);

                                    paramsToStore[31] = new SqlParameter("@CostType", SqlDbType.VarChar);
                                    paramsToStore[31].Value = ((DDLCostType.Text == "") ? "" : DDLCostType.Text);

                                    paramsToStore[32] = new SqlParameter("@Cost", SqlDbType.VarChar);
                                    paramsToStore[32].Value = ((TxtCost.Text == "") ? "" : TxtCost.Text);

                                    paramsToStore[33] = new SqlParameter("@GST_BillNo", SqlDbType.VarChar);
                                    paramsToStore[33].Value = txtBillHeadValue.Text;
                                    paramsToStore[34] = new SqlParameter("@GST_ApproxVal", SqlDbType.VarChar);
                                    paramsToStore[34].Value = txtApproxValue.Text;

                                    ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertProdOrder", paramsToStore);

                                    //Style Entry
                                }

                            }
                        }
                        catch { }  //End Production Entry
                        try
                        {
                            DataTable dtchallan = commanclass.GetChallanDetail(lblchallanno.Text);  //Mat Type-Fabric
                            if (dtchallan.Rows.Count > 0)
                            {
                                SqlParameter[] param = new SqlParameter[9];
                                param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                                param[0].Value = dtchallan.Rows[0]["keyno"].ToString();
                                param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                                param[1].Value = dtchallan.Rows[0]["CompCode"].ToString();
                                param[2] = new SqlParameter("@poprocessType", SqlDbType.VarChar);
                                param[2].Value = dtchallan.Rows[0]["poprocessType"].ToString();
                                param[3] = new SqlParameter("@challan_number", SqlDbType.VarChar);
                                param[3].Value = dtchallan.Rows[0]["Ch_Ord_No"].ToString();
                                param[4] = new SqlParameter("@Order_name", SqlDbType.VarChar);
                                param[4].Value = lblordername.Text;
                                param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                                param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                                param[6] = new SqlParameter("@vender", SqlDbType.Int);
                                param[6].Value = dtchallan.Rows[0]["party"].ToString();
                                param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                                param[7].Value = 1;
                                param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                                param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();

                                int ret2 = 0;
                                //  ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_insertStyleFabAcc", param);
                                ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueFab", param);
                                ret += ret + ret2;
                            }
                        }
                        catch { }  //Mat Fab End
                        try
                        {
                            DataTable dtchallan = commanclass.GetChallanDetail(lblchallanno.Text);  //Mat Type-Accessory
                            if (dtchallan.Rows.Count > 0)
                            {
                                SqlParameter[] param = new SqlParameter[9];
                                param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                                param[0].Value = dtchallan.Rows[0]["keyno"].ToString();
                                param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                                param[1].Value = dtchallan.Rows[0]["CompCode"].ToString();
                                param[2] = new SqlParameter("@poprocessType", SqlDbType.VarChar);
                                param[2].Value = dtchallan.Rows[0]["poprocessType"].ToString();
                                param[3] = new SqlParameter("@challan_number", SqlDbType.VarChar);
                                param[3].Value = dtchallan.Rows[0]["Ch_Ord_No"].ToString();
                                param[4] = new SqlParameter("@Order_name", SqlDbType.VarChar);
                                param[4].Value = lblordername.Text;
                                param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                                param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                                param[6] = new SqlParameter("@vender", SqlDbType.Int);
                                param[6].Value = dtchallan.Rows[0]["party"].ToString();
                                param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                                param[7].Value = 1;
                                param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                                param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();
                                int ret2 = 0;
                                //  ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_insertStyleFabAcc", param);
                                ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueAcc", param);
                                ret += ret + ret2;
                            }
                        }
                        catch { }

                        if (ret != 0)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);
                            SaveFlag("1");
                            if (lbltimecheck.Text != "")
                                // ret = commanclass.Update_StyleAvgLog(lbltimecheck.Text, lblchallanno.Text);
                                UpdatePPAfterChallan(lblchallanno.Text, lblKeyNo.Text);
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured, Please Try Again.');", true);
                            SaveFlag("0");
                            return;
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('No BOM Record Found.Please Entry In BOM First And Try Again.');", true);
                        return;
                    }
                }
                catch { }

            } //Cutting Top /Size Set End --Add Mode
        }
        //Add Mode Complete.
        //********************Edit Mode Start
        else
        {

            if (Save_AfterPP() == true)
            {
                try
                {
                    //string StrCheck = "Select * from Production where Ch_Ord_No='" + lblchallanno.Text + "' ";
                    //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];
                    //if (dt.Rows.Count > 0)
                    //{
                    //    GenerateChallanNo(Request.QueryString["Premises"].ToString(), Request.QueryString["Date"].ToString(), Request.QueryString["KeyNo"].ToString(), Request.QueryString["Dept"].ToString());
                    //}


                    string EDPNo = string.Empty;
                    for (int i = 0; i < Gv_Update.Items.Count; i++)
                    {
                        Label lbl_StyleID = (Label)Gv_Update.Items[i].FindControl("lbl_StyleID");
                        Label lbl_ColorID = (Label)Gv_Update.Items[i].FindControl("lbl_ColorID");
                        Label lbl_PrintID = (Label)Gv_Update.Items[i].FindControl("lbl_PrintID");
                        Label lblkeyNo = (Label)Gv_Update.Items[i].FindControl("lblkeyNo");
                        Label lbledpnumber = (Label)Gv_Update.Items[i].FindControl("lbledpnumber");
                        Label lblTotalQty = (Label)Gv_Update.Items[i].FindControl("lblTotalQty");
                        TextBox txt_CurrentQty1 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty1");
                        TextBox txt_CurrentQty2 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty2");
                        TextBox txt_CurrentQty3 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty3");
                        TextBox txt_CurrentQty4 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty4");
                        TextBox txt_CurrentQty5 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty5");
                        TextBox txt_CurrentQty6 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty6");
                        TextBox txt_CurrentQty7 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty7");
                        TextBox txt_CurrentQty8 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty8");
                        TextBox txt_CurrentQty9 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty9");
                        TextBox txt_CurrentQty10 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty10");
                        TextBox txt_CurrentQty11 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty11");
                        TextBox txt_CurrentQty12 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty12");
                        TextBox txt_CurrentQty13 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty13");
                        TextBox txt_CurrentQty14 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty14");
                        TextBox txt_CurrentQty15 = (TextBox)Gv_Update.Items[i].FindControl("txt_CurrentQty15");

                        int tot_qty = 0;
                        if (txt_CurrentQty1.Text != "0" || txt_CurrentQty2.Text != "0" || txt_CurrentQty3.Text != "0" || txt_CurrentQty4.Text != "0" || txt_CurrentQty5.Text != "0" || txt_CurrentQty6.Text != "0" || txt_CurrentQty7.Text != "0" || txt_CurrentQty8.Text != "0" || txt_CurrentQty9.Text != "0" || txt_CurrentQty10.Text != "0" || txt_CurrentQty11.Text != "0" || txt_CurrentQty12.Text != "0" || txt_CurrentQty13.Text != "0" || txt_CurrentQty14.Text != "0" || txt_CurrentQty15.Text != "0")
                        {
                            EDPNo += "," + lbledpnumber.Text;
                            // tot_qty = int.Parse(txt_CurrentQty1.Text) + int.Parse(txt_CurrentQty2.Text) + int.Parse(txt_CurrentQty3.Text) + int.Parse(txt_CurrentQty4.Text) + int.Parse(txt_CurrentQty5.Text) + int.Parse(txt_CurrentQty6.Text) + int.Parse(txt_CurrentQty7.Text) + int.Parse(txt_CurrentQty8.Text) + int.Parse(txt_CurrentQty9.Text) + int.Parse(txt_CurrentQty10.Text) + int.Parse(txt_CurrentQty11.Text) + int.Parse(txt_CurrentQty12.Text) + int.Parse(txt_CurrentQty13.Text) + int.Parse(txt_CurrentQty14.Text) + int.Parse(txt_CurrentQty15.Text);
                            tot_qty = ((txt_CurrentQty1.Text == "") ? 0 : int.Parse(txt_CurrentQty1.Text)) + ((txt_CurrentQty2.Text == "") ? 0 : int.Parse(txt_CurrentQty2.Text)) + ((txt_CurrentQty3.Text == "") ? 0 : int.Parse(txt_CurrentQty3.Text)) + ((txt_CurrentQty4.Text == "") ? 0 : int.Parse(txt_CurrentQty4.Text)) + ((txt_CurrentQty5.Text == "") ? 0 : int.Parse(txt_CurrentQty5.Text)) + ((txt_CurrentQty6.Text == "") ? 0 : int.Parse(txt_CurrentQty6.Text)) + ((txt_CurrentQty7.Text == "") ? 0 : int.Parse(txt_CurrentQty7.Text)) + ((txt_CurrentQty8.Text == "") ? 0 : int.Parse(txt_CurrentQty8.Text)) + ((txt_CurrentQty9.Text == "") ? 0 : int.Parse(txt_CurrentQty9.Text)) + ((txt_CurrentQty10.Text == "") ? 0 : int.Parse(txt_CurrentQty10.Text)) + ((txt_CurrentQty11.Text == "") ? 0 : int.Parse(txt_CurrentQty11.Text)) + ((txt_CurrentQty12.Text == "") ? 0 : int.Parse(txt_CurrentQty12.Text)) + ((txt_CurrentQty13.Text == "") ? 0 : int.Parse(txt_CurrentQty13.Text)) + ((txt_CurrentQty14.Text == "") ? 0 : int.Parse(txt_CurrentQty14.Text)) + ((txt_CurrentQty15.Text == "") ? 0 : int.Parse(txt_CurrentQty15.Text));
                            if (tot_qty > int.Parse(lblTotalQty.Text))
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Entered Quantity Can Not Be More than Balance Quantity.');", true);
                                return;
                            }
                            SqlParameter[] paramsToStore = new SqlParameter[35];

                            paramsToStore[0] = new SqlParameter("@Style", SqlDbType.NVarChar);
                            paramsToStore[0].Size = 200;
                            paramsToStore[0].Value = lbl_StyleID.Text;

                            paramsToStore[1] = new SqlParameter("@ColorID", SqlDbType.Int);
                            paramsToStore[1].Value = int.Parse(lbl_ColorID.Text);


                            paramsToStore[2] = new SqlParameter("@PrintID", SqlDbType.Int);
                            paramsToStore[2].Value = int.Parse(lbl_PrintID.Text);

                            paramsToStore[3] = new SqlParameter("@ss1", SqlDbType.Int);
                            paramsToStore[3].Value = convert2int(txt_CurrentQty1);//Convert.ToInt32((txt_CurrentQty1.Text == "") ? "0" : txt_CurrentQty1.Text);

                            paramsToStore[4] = new SqlParameter("@ss2", SqlDbType.Int);
                            paramsToStore[4].Value = convert2int(txt_CurrentQty2);//Convert.ToInt32((txt_CurrentQty2.Text == "") ? "0" : txt_CurrentQty2.Text);

                            paramsToStore[5] = new SqlParameter("@ss3", SqlDbType.Int);
                            paramsToStore[5].Value = convert2int(txt_CurrentQty3);//Convert.ToInt32((txt_CurrentQty3.Text == "") ? "0" : txt_CurrentQty3.Text);

                            paramsToStore[6] = new SqlParameter("@ss4", SqlDbType.Int);
                            paramsToStore[6].Value = convert2int(txt_CurrentQty4);// Convert.ToInt32((txt_CurrentQty4.Text == "") ? "0" : txt_CurrentQty4.Text);

                            paramsToStore[7] = new SqlParameter("@ss5", SqlDbType.Int);
                            paramsToStore[7].Value = convert2int(txt_CurrentQty5);// Convert.ToInt32((txt_CurrentQty5.Text == "") ? "0" : txt_CurrentQty5.Text);

                            paramsToStore[8] = new SqlParameter("@ss6", SqlDbType.Int);
                            paramsToStore[8].Value = convert2int(txt_CurrentQty6);//Convert.ToInt32((txt_CurrentQty6.Text == "") ? "0" : txt_CurrentQty6.Text);

                            paramsToStore[9] = new SqlParameter("@ss7", SqlDbType.Int);
                            paramsToStore[9].Value = convert2int(txt_CurrentQty7);//Convert.ToInt32((txt_CurrentQty7.Text == "") ? "0" : txt_CurrentQty7.Text);

                            paramsToStore[10] = new SqlParameter("@ss8", SqlDbType.Int);
                            paramsToStore[10].Value = convert2int(txt_CurrentQty8);//Convert.ToInt32((txt_CurrentQty8.Text == "") ? "0" : txt_CurrentQty8.Text);

                            paramsToStore[11] = new SqlParameter("@ss9", SqlDbType.Int);
                            paramsToStore[11].Value = convert2int(txt_CurrentQty9);//Convert.ToInt32((txt_CurrentQty9.Text == "") ? "0" : txt_CurrentQty9.Text);

                            paramsToStore[12] = new SqlParameter("@ss10", SqlDbType.Int);
                            paramsToStore[12].Value = convert2int(txt_CurrentQty10);//Convert.ToInt32((txt_CurrentQty10.Text == "") ? "0" : txt_CurrentQty10.Text);

                            paramsToStore[13] = new SqlParameter("@ss11", SqlDbType.Int);
                            paramsToStore[13].Value = convert2int(txt_CurrentQty11);//Convert.ToInt32((txt_CurrentQty11.Text == "") ? "0" : txt_CurrentQty11.Text);

                            paramsToStore[14] = new SqlParameter("@ss12", SqlDbType.Int);
                            paramsToStore[14].Value = convert2int(txt_CurrentQty12);// Convert.ToInt32((txt_CurrentQty12.Text == "") ? "0" : txt_CurrentQty12.Text);

                            paramsToStore[15] = new SqlParameter("@ss13", SqlDbType.Int);
                            paramsToStore[15].Value = convert2int(txt_CurrentQty13);// Convert.ToInt32((txt_CurrentQty13.Text == "") ? "0" : txt_CurrentQty13.Text);

                            paramsToStore[16] = new SqlParameter("@ss14", SqlDbType.Int);
                            paramsToStore[16].Value = convert2int(txt_CurrentQty14);// Convert.ToInt32((txt_CurrentQty14.Text == "") ? "0" : txt_CurrentQty14.Text);

                            paramsToStore[17] = new SqlParameter("@ss15", SqlDbType.Int);
                            paramsToStore[17].Value = convert2int(txt_CurrentQty15);// Convert.ToInt32((txt_CurrentQty15.Text == "") ? "0" : txt_CurrentQty15.Text);

                            paramsToStore[18] = new SqlParameter("@Date", SqlDbType.NVarChar);
                            paramsToStore[18].Size = 50;
                            paramsToStore[18].Value = lblDate.Text;

                            paramsToStore[19] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                            paramsToStore[19].Size = 50;
                            paramsToStore[19].Value = Request.QueryString["Premises"].ToString().Trim();


                            paramsToStore[20] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                            paramsToStore[20].Size = 50;
                            paramsToStore[20].Value = Session["LoginName"].ToString();

                            paramsToStore[21] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                            paramsToStore[21].Size = 50;
                            paramsToStore[21].Value = softUserName;

                            paramsToStore[22] = new SqlParameter("@dep_id", SqlDbType.Int);
                            paramsToStore[22].Size = 50;
                            paramsToStore[22].Value = int.Parse(Request.QueryString["Dept"].ToString());

                            paramsToStore[23] = new SqlParameter("@KEyNo", SqlDbType.NVarChar);
                            paramsToStore[23].Value = lblkeyNo.Text;

                            paramsToStore[24] = new SqlParameter("@EdpNo", SqlDbType.NVarChar);
                            paramsToStore[24].Value = lbledpnumber.Text;
                            paramsToStore[25] = new SqlParameter("@party", SqlDbType.Int);
                            paramsToStore[25].Value = ddlJobber.SelectedValue;
                            paramsToStore[26] = new SqlParameter("@NewOrderNo", SqlDbType.VarChar);
                            paramsToStore[26].Value = ddl_OrderNo.SelectedValue;
                            paramsToStore[27] = new SqlParameter("@mode", SqlDbType.VarChar);
                            paramsToStore[27].Value = "2";
                            paramsToStore[28] = new SqlParameter("@embType", SqlDbType.VarChar);
                            paramsToStore[28].Value = "";
                            paramsToStore[29] = new SqlParameter("@remark", SqlDbType.VarChar);
                            paramsToStore[29].Value = ((txtremark.Text == "") ? "" : txtremark.Text);

                            paramsToStore[30] = new SqlParameter("@WorkType", SqlDbType.VarChar);
                            paramsToStore[30].Value = ((DDLWorkType.Text == "") ? "" : DDLWorkType.Text);

                            paramsToStore[31] = new SqlParameter("@CostType", SqlDbType.VarChar);
                            paramsToStore[31].Value = ((DDLCostType.Text == "") ? "" : DDLCostType.Text);

                            paramsToStore[32] = new SqlParameter("@Cost", SqlDbType.VarChar);
                            paramsToStore[32].Value = ((TxtCost.Text == "") ? "" : TxtCost.Text);

                            paramsToStore[33] = new SqlParameter("@GST_BillNo", SqlDbType.VarChar);
                            paramsToStore[33].Value = txtBillHeadValue.Text;

                            paramsToStore[34] = new SqlParameter("@GST_ApproxVal", SqlDbType.VarChar);
                            paramsToStore[34].Value = txtApproxValue.Text;

                            int ret2 = 0;
                            ret2 = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertProdOrder", paramsToStore);
                            ret = ret + ret2;
                        }

                    }

                    string str = "Delete from Production where Ch_Ord_No = '" + ddl_OrderNo.SelectedValue.ToString() + "' and EDPNo not in (Select Item from dbo.Split('" + EDPNo + "',','))";

                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                    //Production Entry Edit Mode Complete

                    try
                    {
                        DataTable dtchallan = commanclass.GetChallanDetail(ddl_OrderNo.SelectedValue);  //Mat Type-Fabric
                        if (dtchallan.Rows.Count > 0)
                        {
                            SqlParameter[] param = new SqlParameter[9];
                            param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                            param[0].Value = dtchallan.Rows[0]["keyno"].ToString();
                            param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                            param[1].Value = dtchallan.Rows[0]["CompCode"].ToString();
                            param[2] = new SqlParameter("@poprocessType", SqlDbType.VarChar);
                            param[2].Value = dtchallan.Rows[0]["poprocessType"].ToString();
                            param[3] = new SqlParameter("@challan_number", SqlDbType.VarChar);
                            param[3].Value = dtchallan.Rows[0]["Ch_Ord_No"].ToString();
                            param[4] = new SqlParameter("@Order_name", SqlDbType.VarChar);
                            param[4].Value = lblordername.Text;
                            param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                            param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                            param[6] = new SqlParameter("@vender", SqlDbType.Int);
                            param[6].Value = dtchallan.Rows[0]["party"].ToString();
                            param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                            param[7].Value = 2;
                            param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                            param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();

                            int ret2 = 0;
                            //  ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_insertStyleFabAcc", param);
                            ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueFab", param);
                            ret += ret + ret2;
                        }
                    }
                    catch { }
                    try
                    {
                        DataTable dtchallan = commanclass.GetChallanDetail(ddl_OrderNo.SelectedValue);  //Mat Type-Accessory
                        if (dtchallan.Rows.Count > 0)
                        {
                            SqlParameter[] param = new SqlParameter[9];
                            param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                            param[0].Value = dtchallan.Rows[0]["keyno"].ToString();
                            param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                            param[1].Value = dtchallan.Rows[0]["CompCode"].ToString();
                            param[2] = new SqlParameter("@poprocessType", SqlDbType.VarChar);
                            param[2].Value = dtchallan.Rows[0]["poprocessType"].ToString();
                            param[3] = new SqlParameter("@challan_number", SqlDbType.VarChar);
                            param[3].Value = dtchallan.Rows[0]["Ch_Ord_No"].ToString();
                            param[4] = new SqlParameter("@Order_name", SqlDbType.VarChar);
                            param[4].Value = lblordername.Text;
                            param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                            param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                            param[6] = new SqlParameter("@vender", SqlDbType.Int);
                            param[6].Value = dtchallan.Rows[0]["party"].ToString();
                            param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                            param[7].Value = 2;
                            param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                            param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();

                            int ret2 = 0;
                            //  ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_insertStyleFabAcc", param);
                            ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueAcc", param);
                            ret += ret + ret2;
                        }
                    }
                    catch { }

                    if (ret != 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);
                        SaveFlag("1");
                        if (lbltimecheck.Text != "")
                            //ret = commanclass.Update_StyleAvgLog(lbltimecheck.Text, ddl_OrderNo.SelectedValue);
                            UpdatePPAfterChallan(ddl_OrderNo.SelectedValue, lblKeyNo.Text);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured, Please Try Again.');", true);
                        SaveFlag("0");
                        return;
                    }

                }
                catch { }

                //****************************************//********************************Edit Mode End

            }
            else  //If BOM Not Found.
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('No BOM Record Found.Please Entry In BOM First And Try Again.');", true);
                if (ViewState["dtfinal"] != null)
                {
                    DataTable dt = (DataTable)ViewState["dtfinal"];
                    // changeHeaderTextUpdate(dt.Rows[0]["Size_Type"].ToString());
                    BindHeaderText(dt);
                }
                return;
            }
        }
        //Print Section
        //********************************************************************************************************************************************//*******************************End Section  
        DataTable dtextraPer = new DataTable();
        try { dtextraPer = commanclass.GetExtaPer(lblKeyNo.Text); }
        catch { }
        //*******************************************************
        string url = string.Empty;
        if (lblMode.Text == "Edit Mode")
        {
            //url = "../Print_Challan/Default_PrintPopup.aspx?ChllanNo=" + ddl_OrderNo.SelectedValue + "&ItemName=" + lblordername.Text + "&Extra_Per=" + dtextraPer.Rows[0]["EXTRA_PER"].ToString() + "";
            //if (lblordername.Text.ToUpper() == "CUTTING ORDER")
            //{
            url = "../../../../../Reports/Default.aspx?Chno=" + ddl_OrderNo.SelectedValue + "&ChallanType=" + lblordername.Text;
            // }
        }
        else
        {
            //url = "../Print_Challan/Default_PrintPopup.aspx?ChllanNo=" + lblchallanno.Text + "&ItemName=" + lblordername.Text + "&Extra_Per=" + dtextraPer.Rows[0]["EXTRA_PER"].ToString() + "";
            // if (lblordername.Text.ToUpper() == "CUTTING ORDER")
            //  {
            url = "../../../../../Reports/Default.aspx?Chno=" + lblchallanno.Text + "&ChallanType=" + lblordername.Text;
            // }
        }

        string urlnew = string.Empty;

        string s = "window.open('" + url + "', 'popup_window322ippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1' );";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        ShowUserInfoModalPopUp.Hide();
        if (lblMode.Text == "Add Mode")
            ScriptManager.RegisterStartupScript(this, this.GetType(), "tmp", "<script type='text/javascript'>parent.ajaxwinprodOrd.close();</script>", false);
        else
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Close_Window", "self.close();", true);
        //*****************************************End
    }

    public void BindGrid(string compcode, string key_number, string OrderName)
    {
        SqlParameter[] param = new SqlParameter[3];
        param[0] = new SqlParameter("@CompCode", SqlDbType.VarChar);
        param[0].Value = compcode;
        param[1] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
        param[1].Value = key_number;
        param[2] = new SqlParameter("@Order_name", SqlDbType.VarChar);
        param[2].Value = OrderName;
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ProductionAvg", param).Tables[0];
        if (dt.Rows.Count > 0)
        {
            grd_ProductionAvg.DataSource = dt;
            grd_ProductionAvg.DataBind();
        }
        else
        {
            DataTable dtempty = new DataTable();
            grd_ProductionAvg.DataSource = dtempty;
            grd_ProductionAvg.Rebind();
        }

    }

    public void BindGrid_PP(string key_number, string OrderName)
    {
        string EDP_Number = string.Empty;
        for (int i = 0; i < gv_ProdSizeEntry.Items.Count; i++)
        {
            Label lbledpnumber = (Label)gv_ProdSizeEntry.Items[i].FindControl("lbledpnumber");
            TextBox txt_CurrentQty1 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty1");
            TextBox txt_CurrentQty2 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty2");
            TextBox txt_CurrentQty3 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty3");
            TextBox txt_CurrentQty4 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty4");
            TextBox txt_CurrentQty5 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty5");
            TextBox txt_CurrentQty6 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty6");
            TextBox txt_CurrentQty7 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty7");
            TextBox txt_CurrentQty8 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty8");
            TextBox txt_CurrentQty9 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty9");
            TextBox txt_CurrentQty10 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty10");
            TextBox txt_CurrentQty11 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty11");
            TextBox txt_CurrentQty12 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty12");
            TextBox txt_CurrentQty13 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty13");
            TextBox txt_CurrentQty14 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty14");
            TextBox txt_CurrentQty15 = (TextBox)gv_ProdSizeEntry.Items[i].FindControl("txt_CurrentQty15");
            if (txt_CurrentQty1.Text != "0" || txt_CurrentQty2.Text != "0" || txt_CurrentQty3.Text != "0" || txt_CurrentQty4.Text != "0" || txt_CurrentQty5.Text != "0" || txt_CurrentQty6.Text != "0" || txt_CurrentQty7.Text != "0" || txt_CurrentQty8.Text != "0" || txt_CurrentQty9.Text != "0" || txt_CurrentQty10.Text != "0" || txt_CurrentQty11.Text != "0" || txt_CurrentQty12.Text != "0" || txt_CurrentQty13.Text != "0" || txt_CurrentQty14.Text != "0" || txt_CurrentQty15.Text != "0")
            {
                EDP_Number += lbledpnumber.Text + ",";
            }
        }

        SqlParameter[] param = new SqlParameter[3];
        param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
        param[0].Value = key_number;
        param[1] = new SqlParameter("@EDPNumber", SqlDbType.VarChar);
        param[1].Value = EDP_Number;
        param[2] = new SqlParameter("@DepartId", SqlDbType.VarChar);
        param[2].Value = Request.QueryString["dept"].ToString();
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_Cutting_Bom_Show_PP", param).Tables[0];
        if (dt.Rows.Count > 0)
        {
            grd_ProductionAvg.DataSource = dt;
            grd_ProductionAvg.DataBind();
        }
        else
        {
            DataTable dtempty = new DataTable();
            grd_ProductionAvg.DataSource = dtempty;
            grd_ProductionAvg.Rebind();
        }
    }

    protected void grd_ProductionAvg_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem items = (GridDataItem)e.Item;
            TextBox lblWidth = (TextBox)items.FindControl("lblWidth");
            DropDownList ddl_CutUom = (DropDownList)items.FindControl("ddl_CutUom");
            TextBox txtPrdAvg = (TextBox)items.FindControl("txtPrdAvg");
            lblWidth.Attributes.Add("onsumbit", "validatePP('" + items.ItemIndex + "')");
            ddl_CutUom.Attributes.Add("onsumbit", "validatePP('" + items.ItemIndex + "')");
            txtPrdAvg.Attributes.Add("onsumbit", "validatePP('" + items.ItemIndex + "')");
        }
    }
    protected void grd_ProductionAvg_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            DropDownList ddl = (DropDownList)e.Item.FindControl("ddl_CutUom");
            Label lblcutuom = (Label)e.Item.FindControl("lblcutuom");
            ddl.SelectedValue = lblcutuom.Text;
            string str = string.Empty;

        }
    }
    protected void btnCancel_Click(object sender, EventArgs e)
    {

    }
    protected void chkselectall_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkselectall = (CheckBox)sender;

        for (int j = 0; j < gv_ProdSizeEntry.Items.Count; j++)
        {
            CheckBox chkselect = (CheckBox)gv_ProdSizeEntry.Items[j].FindControl("chkselect");
            Label lbl_S1 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S1");
            Label lbl_S2 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S2");
            Label lbl_S3 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S3");
            Label lbl_S4 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S4");
            Label lbl_S5 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S5");
            Label lbl_S6 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S6");
            Label lbl_S7 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S7");
            Label lbl_S8 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S8");
            Label lbl_S9 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S9");
            Label lbl_S10 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S10");
            Label lbl_S11 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S11");
            Label lbl_S12 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S12");
            Label lbl_S13 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S13");
            Label lbl_S14 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S14");
            Label lbl_S15 = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_S15");
            Label lbl_BalCurrent = (Label)gv_ProdSizeEntry.Items[j].FindControl("lbl_BalCurrent");
            TextBox txt_CurrentQty1 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty1");
            TextBox txt_CurrentQty2 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty2");
            TextBox txt_CurrentQty3 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty3");
            TextBox txt_CurrentQty4 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty4");
            TextBox txt_CurrentQty5 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty5");
            TextBox txt_CurrentQty6 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty6");
            TextBox txt_CurrentQty7 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty7");
            TextBox txt_CurrentQty8 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty8");
            TextBox txt_CurrentQty9 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty9");
            TextBox txt_CurrentQty10 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty10");
            TextBox txt_CurrentQty11 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty11");
            TextBox txt_CurrentQty12 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty12");
            TextBox txt_CurrentQty13 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty13");
            TextBox txt_CurrentQty14 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty14");
            TextBox txt_CurrentQty15 = (TextBox)gv_ProdSizeEntry.Items[j].FindControl("txt_CurrentQty15");
            if (chkselectall.Checked == true)
            {
                int total = 0;
                chkselect.Checked = true;
                if (lbl_S1.Text != "")
                    txt_CurrentQty1.Text = lbl_S1.Text;

                if (lbl_S2.Text != "")
                    txt_CurrentQty2.Text = lbl_S2.Text;

                if (lbl_S3.Text != "")
                    txt_CurrentQty3.Text = lbl_S3.Text;

                if (lbl_S4.Text != "")
                    txt_CurrentQty4.Text = lbl_S4.Text;

                if (lbl_S5.Text != "")
                    txt_CurrentQty5.Text = lbl_S5.Text;

                if (lbl_S6.Text != "")
                    txt_CurrentQty6.Text = lbl_S6.Text;

                if (lbl_S7.Text != "")
                    txt_CurrentQty7.Text = lbl_S7.Text;

                if (lbl_S8.Text != "")
                    txt_CurrentQty8.Text = lbl_S8.Text;

                if (lbl_S9.Text != "")
                    txt_CurrentQty9.Text = lbl_S9.Text;

                if (lbl_S10.Text != "")
                    txt_CurrentQty10.Text = lbl_S10.Text;

                if (lbl_S11.Text != "")
                    txt_CurrentQty11.Text = lbl_S11.Text;

                if (lbl_S12.Text != "")
                    txt_CurrentQty12.Text = lbl_S12.Text;

                if (lbl_S13.Text != "")
                    txt_CurrentQty13.Text = lbl_S13.Text;

                if (lbl_S14.Text != "")
                    txt_CurrentQty14.Text = lbl_S14.Text;
                if (lbl_S15.Text != "")
                    txt_CurrentQty15.Text = lbl_S15.Text;
                total = ((txt_CurrentQty1.Text == "") ? 0 : int.Parse(txt_CurrentQty1.Text)) + ((txt_CurrentQty2.Text == "") ? 0 : int.Parse(txt_CurrentQty2.Text)) + ((txt_CurrentQty3.Text == "") ? 0 : int.Parse(txt_CurrentQty3.Text)) + ((txt_CurrentQty4.Text == "") ? 0 : int.Parse(txt_CurrentQty4.Text)) + ((txt_CurrentQty5.Text == "") ? 0 : int.Parse(txt_CurrentQty5.Text)) + ((txt_CurrentQty6.Text == "") ? 0 : int.Parse(txt_CurrentQty6.Text)) + ((txt_CurrentQty7.Text == "") ? 0 : int.Parse(txt_CurrentQty7.Text)) + ((txt_CurrentQty8.Text == "") ? 0 : int.Parse(txt_CurrentQty8.Text)) + ((txt_CurrentQty9.Text == "") ? 0 : int.Parse(txt_CurrentQty9.Text)) + ((txt_CurrentQty10.Text == "") ? 0 : int.Parse(txt_CurrentQty10.Text)) + ((txt_CurrentQty11.Text == "") ? 0 : int.Parse(txt_CurrentQty11.Text)) + ((txt_CurrentQty12.Text == "") ? 0 : int.Parse(txt_CurrentQty12.Text)) + ((txt_CurrentQty13.Text == "") ? 0 : int.Parse(txt_CurrentQty13.Text)) + ((txt_CurrentQty14.Text == "") ? 0 : int.Parse(txt_CurrentQty14.Text)) + ((txt_CurrentQty15.Text == "") ? 0 : int.Parse(txt_CurrentQty15.Text));
                lbl_BalCurrent.Text = total.ToString();
            }
            else
            {
                chkselect.Checked = false;
                txt_CurrentQty1.Text = "0";
                txt_CurrentQty2.Text = "0";
                txt_CurrentQty3.Text = "0";
                txt_CurrentQty4.Text = "0";
                txt_CurrentQty5.Text = "0";
                txt_CurrentQty6.Text = "0";
                txt_CurrentQty7.Text = "0";
                txt_CurrentQty8.Text = "0";
                txt_CurrentQty9.Text = "0";
                txt_CurrentQty10.Text = "0";
                txt_CurrentQty11.Text = "0";
                txt_CurrentQty12.Text = "0";
                txt_CurrentQty13.Text = "0";
                txt_CurrentQty14.Text = "0";
                txt_CurrentQty15.Text = "0";
                lbl_BalCurrent.Text = "0";

            }

        }

    }
    protected void chkselectAllUpdate_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkselectAllUpdate = (CheckBox)sender;

        for (int j = 0; j < Gv_Update.Items.Count; j++)
        {
            CheckBox chkselect = (CheckBox)Gv_Update.Items[j].FindControl("chkselectUpdate");
            Label lbl_S1 = (Label)Gv_Update.Items[j].FindControl("lbl_S1");
            Label lbl_S2 = (Label)Gv_Update.Items[j].FindControl("lbl_S2");
            Label lbl_S3 = (Label)Gv_Update.Items[j].FindControl("lbl_S3");
            Label lbl_S4 = (Label)Gv_Update.Items[j].FindControl("lbl_S4");
            Label lbl_S5 = (Label)Gv_Update.Items[j].FindControl("lbl_S5");
            Label lbl_S6 = (Label)Gv_Update.Items[j].FindControl("lbl_S6");
            Label lbl_S7 = (Label)Gv_Update.Items[j].FindControl("lbl_S7");
            Label lbl_S8 = (Label)Gv_Update.Items[j].FindControl("lbl_S8");
            Label lbl_S9 = (Label)Gv_Update.Items[j].FindControl("lbl_S9");
            Label lbl_S10 = (Label)Gv_Update.Items[j].FindControl("lbl_S10");
            Label lbl_S11 = (Label)Gv_Update.Items[j].FindControl("lbl_S11");
            Label lbl_S12 = (Label)Gv_Update.Items[j].FindControl("lbl_S12");
            Label lbl_S13 = (Label)Gv_Update.Items[j].FindControl("lbl_S13");
            Label lbl_S14 = (Label)Gv_Update.Items[j].FindControl("lbl_S14");
            Label lbl_S15 = (Label)Gv_Update.Items[j].FindControl("lbl_S15");
            Label lbl_BalCurrent = (Label)Gv_Update.Items[j].FindControl("lbl_BalCurrent");
            TextBox txt_CurrentQty1 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty1");
            TextBox txt_CurrentQty2 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty2");
            TextBox txt_CurrentQty3 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty3");
            TextBox txt_CurrentQty4 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty4");
            TextBox txt_CurrentQty5 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty5");
            TextBox txt_CurrentQty6 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty6");
            TextBox txt_CurrentQty7 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty7");
            TextBox txt_CurrentQty8 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty8");
            TextBox txt_CurrentQty9 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty9");
            TextBox txt_CurrentQty10 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty10");
            TextBox txt_CurrentQty11 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty11");
            TextBox txt_CurrentQty12 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty12");
            TextBox txt_CurrentQty13 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty13");
            TextBox txt_CurrentQty14 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty14");
            TextBox txt_CurrentQty15 = (TextBox)Gv_Update.Items[j].FindControl("txt_CurrentQty15");
            if (chkselectAllUpdate.Checked == true)
            {
                int total = 0;
                chkselect.Checked = true;
                if (lbl_S1.Text != "")
                    txt_CurrentQty1.Text = lbl_S1.Text;

                if (lbl_S2.Text != "")
                    txt_CurrentQty2.Text = lbl_S2.Text;

                if (lbl_S3.Text != "")
                    txt_CurrentQty3.Text = lbl_S3.Text;

                if (lbl_S4.Text != "")
                    txt_CurrentQty4.Text = lbl_S4.Text;

                if (lbl_S5.Text != "")
                    txt_CurrentQty5.Text = lbl_S5.Text;

                if (lbl_S6.Text != "")
                    txt_CurrentQty6.Text = lbl_S6.Text;

                if (lbl_S7.Text != "")
                    txt_CurrentQty7.Text = lbl_S7.Text;

                if (lbl_S8.Text != "")
                    txt_CurrentQty8.Text = lbl_S8.Text;

                if (lbl_S9.Text != "")
                    txt_CurrentQty9.Text = lbl_S9.Text;

                if (lbl_S10.Text != "")
                    txt_CurrentQty10.Text = lbl_S10.Text;

                if (lbl_S11.Text != "")
                    txt_CurrentQty11.Text = lbl_S11.Text;

                if (lbl_S12.Text != "")
                    txt_CurrentQty12.Text = lbl_S12.Text;

                if (lbl_S13.Text != "")
                    txt_CurrentQty13.Text = lbl_S13.Text;

                if (lbl_S14.Text != "")
                    txt_CurrentQty14.Text = lbl_S14.Text;
                if (lbl_S15.Text != "")
                    txt_CurrentQty15.Text = lbl_S15.Text;
                total = ((txt_CurrentQty1.Text == "") ? 0 : int.Parse(txt_CurrentQty1.Text)) + ((txt_CurrentQty2.Text == "") ? 0 : int.Parse(txt_CurrentQty2.Text)) + ((txt_CurrentQty3.Text == "") ? 0 : int.Parse(txt_CurrentQty3.Text)) + ((txt_CurrentQty4.Text == "") ? 0 : int.Parse(txt_CurrentQty4.Text)) + ((txt_CurrentQty5.Text == "") ? 0 : int.Parse(txt_CurrentQty5.Text)) + ((txt_CurrentQty6.Text == "") ? 0 : int.Parse(txt_CurrentQty6.Text)) + ((txt_CurrentQty7.Text == "") ? 0 : int.Parse(txt_CurrentQty7.Text)) + ((txt_CurrentQty8.Text == "") ? 0 : int.Parse(txt_CurrentQty8.Text)) + ((txt_CurrentQty9.Text == "") ? 0 : int.Parse(txt_CurrentQty9.Text)) + ((txt_CurrentQty10.Text == "") ? 0 : int.Parse(txt_CurrentQty10.Text)) + ((txt_CurrentQty11.Text == "") ? 0 : int.Parse(txt_CurrentQty11.Text)) + ((txt_CurrentQty12.Text == "") ? 0 : int.Parse(txt_CurrentQty12.Text)) + ((txt_CurrentQty13.Text == "") ? 0 : int.Parse(txt_CurrentQty13.Text)) + ((txt_CurrentQty14.Text == "") ? 0 : int.Parse(txt_CurrentQty14.Text)) + ((txt_CurrentQty15.Text == "") ? 0 : int.Parse(txt_CurrentQty15.Text));
                lbl_BalCurrent.Text = total.ToString();
            }
            else
            {
                chkselect.Checked = false;
                txt_CurrentQty1.Text = "0";
                txt_CurrentQty2.Text = "0";
                txt_CurrentQty3.Text = "0";
                txt_CurrentQty4.Text = "0";
                txt_CurrentQty5.Text = "0";
                txt_CurrentQty6.Text = "0";
                txt_CurrentQty7.Text = "0";
                txt_CurrentQty8.Text = "0";
                txt_CurrentQty9.Text = "0";
                txt_CurrentQty10.Text = "0";
                txt_CurrentQty11.Text = "0";
                txt_CurrentQty12.Text = "0";
                txt_CurrentQty13.Text = "0";
                txt_CurrentQty14.Text = "0";
                txt_CurrentQty15.Text = "0";
                lbl_BalCurrent.Text = "0";

            }

        }
        if (ViewState["dtfinal"] != null)
        {
            DataTable dt = (DataTable)ViewState["dtfinal"];
            BindHeaderText(dt);
            //changeHeaderTextUpdate(dt.Rows[0]["Size_Type"].ToString());
        }

    }
    void BindOrderNoStyleBase(string style, string jobber, string Dept)
    {

        DataTable dt = new DataTable();
        dt = commanclass.FillOrderNo(style, jobber, Dept);
        DataRow dr = dt.NewRow();
        dr["Ch_Ord_No"] = "- Select -";
        dt.Rows.InsertAt(dr, 0);
        ddl_OrderNo.Items.Clear();
        ddl_OrderNo.DataTextField = "Ch_Ord_No";
        ddl_OrderNo.DataValueField = "Ch_Ord_No";
        ddl_OrderNo.DataSource = dt;
        ddl_OrderNo.DataBind();
    }

    //order case
    public void BindGridForEdit(string Dept, string Jobber, string ChallanNo)
    {
        lblchallanno.Text = ChallanNo;
        ddlJobber.Enabled = false;
        int depart = int.Parse(Dept);
        string jobType = string.Empty;
        FillJobber(commanclass.GetJobber(depart));
        ddlJobber.SelectedValue = Jobber;
        if (Request.QueryString["style"].ToString() == "0")
        {
            BindOrderNo();
        }
        else
        {
            BindOrderNoStyleBase(Request.QueryString["style"].ToString(), Jobber, Dept);
        }
        ddl_OrderNo.SelectedValue = ChallanNo;
        string processName = string.Empty;
        processName = Request.QueryString["ProcessName"].ToString();
        if (depart == 4)
            lblordername.Text = "FABRICATION ORDER";
        else
            lblordername.Text = processName;
        EditEnableDisable();
        imgAdd.Enabled = false;
        tdOrderDate.InnerText = "Date";
        txtDeliveryDate.Visible = false;
        ddl_OrderNo_SelectedIndexChanged(new object(), new EventArgs());

    }

    public DataTable GetData(string CompCode, string Date, string Depart, string styleId)
    {
        DataTable dtRecipie = null;
        SqlParameter[] param = new SqlParameter[5];
        param[0] = new SqlParameter("@chOrderDate", SqlDbType.VarChar);
        param[0].Value = Date;
        param[1] = new SqlParameter("@processId", SqlDbType.VarChar);
        param[1].Value = Depart;
        param[2] = new SqlParameter("@StyleId", SqlDbType.VarChar);
        param[2].Value = styleId;
        param[3] = new SqlParameter("@loginPremises", SqlDbType.VarChar);
        param[3].Value = CompCode;
        param[4] = new SqlParameter("@key_number", SqlDbType.VarChar);
        param[4].Value = Request.QueryString["keyNo"].ToString();
        dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectOrderDetail_new", param).Tables[0];
        return dtRecipie;
    }
    public DataTable GetDataAll(string CompCode, string Date, string Depart, string styleId)
    {

        SqlParameter[] ParamCode = new SqlParameter[1];
        ParamCode[0] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
        ParamCode[0].Value = Depart;
        DataTable dtCode = new DataTable();
        dtCode = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_getProcess", ParamCode).Tables[0];
        if (dtCode.Rows.Count > 0)
        { }
        DataTable dtRecipie = null;
        SqlParameter[] param = new SqlParameter[6];
        param[0] = new SqlParameter("@chOrderDate", SqlDbType.VarChar);
        param[0].Value = Date;
        param[1] = new SqlParameter("@processId", SqlDbType.VarChar);
        param[1].Value = Depart;
        param[2] = new SqlParameter("@StyleId", SqlDbType.VarChar);
        param[2].Value = styleId;
        param[3] = new SqlParameter("@loginPremises", SqlDbType.VarChar);
        param[3].Value = CompCode;
        param[4] = new SqlParameter("@ProcessOrderCode", SqlDbType.VarChar);
        param[4].Value = dtCode.Rows[0]["OrderAdd"].ToString();   //commanclass.GetProcessType(int.Parse(Depart));
        param[5] = new SqlParameter("@ProcesssubCode", SqlDbType.VarChar);
        param[5].Value = dtCode.Rows[0]["orderSub"].ToString();
        dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectOrderDetail_All", param).Tables[0];
        return dtRecipie;
    }

    #region UpdatePPAfterChallan
    void UpdatePPAfterChallan(string ChallanNo, string KeyNumber)
    {
        int ret = 0;
        string StyleID = Request.QueryString["StyleID"].ToString();

        ret = commanclass.Update_StyleAvgLog_new(lbltimecheck.Text, ChallanNo, KeyNumber, "PP_AVG", StyleID);
        string strminAvg = string.Empty;
        strminAvg = " Sp_Cutting_Mean_Avg '" + ChallanNo + "', 'PP_AVG' ";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strminAvg);
    }
    #endregion
    static int ctr = 0;
    bool CheckAfterPPBlank(RadGrid grd)
    {
        bool flag = false;
        SessionCheck();
        for (int i = 0; i < grd.Items.Count; i++)
        {
            TextBox txtwidth = (TextBox)grd.Items[i].FindControl("lblWidth");
            DropDownList ddl_cutUOM = (DropDownList)grd.Items[i].FindControl("ddl_CutUom");
            TextBox txtFinalAvg = (TextBox)grd.Items[i].FindControl("txtPrdAvg");
            Label lblCutAvg = (Label)grd.Items[i].FindControl("lblCutAvg");
            TextBox txtLayerWastage = (TextBox)grd.Items[i].FindControl("txtLayerWastage");
            TextBox txtCplPer = (TextBox)grd.Items[i].FindControl("txtCplPer");
            HiddenField hdCplReq = (HiddenField)grd.Items[i].FindControl("hdCplReq");

            HiddenField HdLayer = (HiddenField)grd.Items[i].FindControl("HdLayer");
            HiddenField HdCplPer = (HiddenField)grd.Items[i].FindControl("HdCplPer");

            if ((txtLayerWastage.Text.Trim() == "" || txtLayerWastage.Text.Trim() == "0" || Convert.ToDecimal(txtLayerWastage.Text) < 1))
            {
                if (Convert.ToDecimal(txtLayerWastage.Text.Trim()) < 1)
                {
                    //if (Convert.ToDecimal(HdLayer.Value) != 0)
                    //    txtLayerWastage.Text = "1";
                }

            }
            if ((txtCplPer.Text.Trim() == "" || txtCplPer.Text.Trim() == "0" || Convert.ToDecimal(txtCplPer.Text) < 1))
            {
                if (Convert.ToDecimal(txtCplPer.Text.Trim()) < 1)
                {
                    //if (Convert.ToDecimal(HdCplPer.Value) != 0)
                    //    txtCplPer.Text = "1";
                }

            }



            if ((Regex.IsMatch(txtFinalAvg.Text, "[ ^ 0-9]")) && (Regex.IsMatch(txtwidth.Text, "[ ^ 0-9]")))
            {
                flag = true;
            }
            else
            {
                return false;
            }
            if (txtwidth.Text.Trim() == "" || txtwidth.Text.Trim() == "0" || Convert.ToDecimal(txtwidth.Text) < 0)
                flag = false;
            else if (ddl_cutUOM.SelectedValue == "0")
                flag = false;

            else if (txtFinalAvg.Text.Trim() == "" || txtFinalAvg.Text.Trim() == "0" || Convert.ToDecimal(txtFinalAvg.Text) < 0)
                flag = false;

            else if ((txtCplPer.Text.Trim() == "" || txtCplPer.Text.Trim() == "0" || Convert.ToDecimal(txtCplPer.Text) < 0) && hdCplReq.Value == "Yes")
            {
                // flag = false;
                // ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Enter CPL ');", true);
                //  return false;
            }
            else if (txtFinalAvg.Text.Trim() != "" && txtFinalAvg.Text.Trim() != "0" && Convert.ToDecimal(txtFinalAvg.Text) > 0)
            {

                ////float cut_avg = float.Parse(((lblCutAvg.Text == "") ? "0" : lblCutAvg.Text));
                ////float Per = cut_avg - ((cut_avg * 25) / 100);
                ////float perGreater = cut_avg + ((cut_avg * 25) / 100);
                ////if (Math.Round(float.Parse((txtFinalAvg.Text == "") ? "0" : txtFinalAvg.Text), 3) >= Math.Round(Per, 3))
                ////{

                ////}
                ////else
                ////{
                ////    flag = false;
                ////    return false;
                ////}
                ////if (float.Parse((txtFinalAvg.Text == "") ? "0" : txtFinalAvg.Text) < perGreater)
                ////{

                ////}
                ////else
                ////{
                ////    flag = false;
                ////    return false;
                ////}
            }
            else
                flag = true;

            //int result;   
        }
        if (flag == true)
            return true;
        else
            return false;
    }
    //public void GrandTot(RadGrid gvGrid)
    //{
    //    int tot1 = 0, tot2 = 0, tot3 = 0, tot4 = 0, tot5 = 0, tot6 = 0, tot7 = 0, tot8 = 0, tot9 = 0, tot10 = 0, tot11 = 0, tot12 = 0, tot13 = 0,tot14=0,tot15=0 ;
    //    for (ctr = 0; ctr < gvGrid.Items.Count; ctr++)
    //    {
    //        CheckBox chkselect = (CheckBox)gvGrid.Items[ctr].FindControl("chkselect");
    //        if (chkselect.Checked == true)
    //        {
    //            lblTot_S1.Text = "0"; lblTot_S2.Text = "0"; lblTot_S3.Text = "0"; lblTot_S4.Text = "0"; lblTot_S5.Text = "0"; lblTot_S6.Text = "0";
    //            lblTot_S7.Text = "0"; lblTot_S7.Text = "0"; lblTot_S8.Text = "0"; lblTot_S9.Text = "0"; lblTot_S10.Text = "0"; lblTot_S11.Text = "0";
    //            lblTot_S12.Text = "0"; lblTot_S13.Text = "0"; lblTot_S14.Text = "0"; lblTot_S15.Text = "0";
    //            TextBox txt1 = (TextBox)gvGrid.Items[ctr].FindControl("txt_CurrentQty1");
    //            TextBox txt2 = (TextBox)gvGrid.Items[ctr].FindControl("txt_CurrentQty2");
    //            TextBox txt3 = (TextBox)gvGrid.Items[ctr].FindControl("txt_CurrentQty3");
    //            TextBox txt4 = (TextBox)gvGrid.Items[ctr].FindControl("txt_CurrentQty4");
    //            TextBox txt5 = (TextBox)gvGrid.Items[ctr].FindControl("txt_CurrentQty5");
    //            TextBox txt6 = (TextBox)gvGrid.Items[ctr].FindControl("txt_CurrentQty6");
    //            TextBox txt7 = (TextBox)gvGrid.Items[ctr].FindControl("txt_CurrentQty7");
    //            TextBox txt8 = (TextBox)gvGrid.Items[ctr].FindControl("txt_CurrentQty8");
    //            TextBox txt9 = (TextBox)gvGrid.Items[ctr].FindControl("txt_CurrentQty9");
    //            TextBox txt10 = (TextBox)gvGrid.Items[ctr].FindControl("txt_CurrentQty10");
    //            TextBox txt11 = (TextBox)gvGrid.Items[ctr].FindControl("txt_CurrentQty11");
    //            TextBox txt12 = (TextBox)gvGrid.Items[ctr].FindControl("txt_CurrentQty12");
    //            TextBox txt13 = (TextBox)gvGrid.Items[ctr].FindControl("txt_CurrentQty13");
    //            TextBox txt14 = (TextBox)gvGrid.Items[ctr].FindControl("txt_CurrentQty14");
    //            TextBox txt15 = (TextBox)gvGrid.Items[ctr].FindControl("txt_CurrentQty15");

    //            tot1 += ((txt1.Text == "") ? 0 : int.Parse(txt1.Text));
    //            tot2 += ((txt2.Text == "") ? 0 : int.Parse(txt2.Text));
    //            tot3 += ((txt3.Text == "") ? 0 : int.Parse(txt3.Text));
    //            tot4 += ((txt4.Text == "") ? 0 : int.Parse(txt4.Text));
    //            tot5 += ((txt5.Text == "") ? 0 : int.Parse(txt5.Text));
    //            tot6 += ((txt6.Text == "") ? 0 : int.Parse(txt6.Text));
    //            tot7 += ((txt7.Text == "") ? 0 : int.Parse(txt7.Text));
    //            tot8 += ((txt8.Text == "") ? 0 : int.Parse(txt8.Text));
    //            tot9 += ((txt9.Text == "") ? 0 : int.Parse(txt9.Text));
    //            tot10 += ((txt10.Text == "") ? 0 : int.Parse(txt10.Text));
    //            tot11 += ((txt11.Text == "") ? 0 : int.Parse(txt11.Text));
    //            tot12 += ((txt12.Text == "") ? 0 : int.Parse(txt12.Text));
    //            tot13 += ((txt13.Text == "") ? 0 : int.Parse(txt13.Text));
    //            tot14 += ((txt14.Text == "") ? 0 : int.Parse(txt14.Text));
    //            tot15 += ((txt15.Text == "") ? 0 : int.Parse(txt15.Text));
    //        }
    //    }
    //    lblTot_S1.Text = tot1.ToString(); lblTot_S2.Text = tot2.ToString(); lblTot_S3.Text = tot3.ToString(); lblTot_S4.Text = tot4.ToString();
    //    lblTot_S5.Text = tot5.ToString(); lblTot_S6.Text = tot6.ToString(); lblTot_S7.Text = tot7.ToString(); lblTot_S8.Text = tot8.ToString();
    //    lblTot_S9.Text = tot9.ToString(); lblTot_S10.Text = tot10.ToString(); lblTot_S11.Text = tot11.ToString(); lblTot_S12.Text = tot12.ToString();
    //    lblTot_S13.Text = tot13.ToString(); lblTot_S14.Text = tot14.ToString(); lblTot_S15.Text = tot15.ToString();
    //}
    //protected void txt_CurrentQty1_TextChanged(object sender, EventArgs e)
    //{
    //        TextBox txt = (TextBox)sender;
    //        GridDataItem gv_Item = (GridDataItem)txt.NamingContainer;
    //        Label lbls1 = (Label)gv_Item.FindControl("lbl_S1");
    //        TotBasedOnChange(lbls1, txt, gv_ProdSizeEntry);
    //}
    //protected void txt_CurrentQty2_TextChanged(object sender, EventArgs e)
    //{
    //    TextBox txt = (TextBox)sender;
    //    GridDataItem gv_Item = (GridDataItem)txt.NamingContainer;
    //    Label lbls2 = (Label)gv_Item.FindControl("lbl_S2");
    //    TotBasedOnChange(lbls2, txt, gv_ProdSizeEntry);
    //}
    //protected void txt_CurrentQty3_TextChanged(object sender, EventArgs e)
    //{
    //    TextBox txt = (TextBox)sender;
    //    GridDataItem gv_Item = (GridDataItem)txt.NamingContainer;
    //    Label lbls3 = (Label)gv_Item.FindControl("lbl_S3");
    //    TotBasedOnChange(lbls3, txt, gv_ProdSizeEntry);
    //}
    //protected void txt_CurrentQty4_TextChanged(object sender, EventArgs e)
    //{
    //    TextBox txt = (TextBox)sender;
    //    GridDataItem gv_Item = (GridDataItem)txt.NamingContainer;
    //    Label lbls4 = (Label)gv_Item.FindControl("lbl_S4");
    //    TotBasedOnChange(lbls4, txt, gv_ProdSizeEntry);

    //}
    //protected void txt_CurrentQty5_TextChanged(object sender, EventArgs e)
    //{
    //    TextBox txt = (TextBox)sender;
    //    GridDataItem gv_Item = (GridDataItem)txt.NamingContainer;
    //    Label lbls5 = (Label)gv_Item.FindControl("lbl_S5");
    //    TotBasedOnChange(lbls5, txt, gv_ProdSizeEntry);

    //}
    //protected void txt_CurrentQty6_TextChanged(object sender, EventArgs e)
    //{
    //    TextBox txt = (TextBox)sender;
    //    GridDataItem gv_Item = (GridDataItem)txt.NamingContainer;
    //    Label lbls6 = (Label)gv_Item.FindControl("lbl_S6");
    //    TotBasedOnChange(lbls6, txt, gv_ProdSizeEntry);
    //}
    //protected void txt_CurrentQty7_TextChanged(object sender, EventArgs e)
    //{
    //    TextBox txt = (TextBox)sender;
    //    GridDataItem gv_Item = (GridDataItem)txt.NamingContainer;
    //    Label lbls7 = (Label)gv_Item.FindControl("lbl_S7");
    //    TotBasedOnChange(lbls7, txt, gv_ProdSizeEntry);
    //}
    //protected void txt_CurrentQty8_TextChanged(object sender, EventArgs e)
    //{
    //    TextBox txt = (TextBox)sender;
    //    GridDataItem gv_Item = (GridDataItem)txt.NamingContainer;
    //    Label lbls8 = (Label)gv_Item.FindControl("lbl_S8");
    //    TotBasedOnChange(lbls8, txt, gv_ProdSizeEntry);
    //}
    //protected void txt_CurrentQty9_TextChanged(object sender, EventArgs e)
    //{
    //    TextBox txt = (TextBox)sender;
    //    GridDataItem gv_Item = (GridDataItem)txt.NamingContainer;
    //    Label lbls9 = (Label)gv_Item.FindControl("lbl_S9");
    //    TotBasedOnChange(lbls9, txt, gv_ProdSizeEntry);
    //}
    //protected void txt_CurrentQty10_TextChanged(object sender, EventArgs e)
    //{
    //    TextBox txt = (TextBox)sender;
    //    GridDataItem gv_Item = (GridDataItem)txt.NamingContainer;
    //    Label lbls10 = (Label)gv_Item.FindControl("lbl_S10");
    //    TotBasedOnChange(lbls10, txt, gv_ProdSizeEntry);
    //}
    //protected void txt_CurrentQty11_TextChanged(object sender, EventArgs e)
    //{
    //    TextBox txt = (TextBox)sender;
    //    GridDataItem gv_Item = (GridDataItem)txt.NamingContainer;
    //    Label lbls11 = (Label)gv_Item.FindControl("lbl_S11");
    //    TotBasedOnChange(lbls11, txt, gv_ProdSizeEntry);
    //}
    //protected void txt_CurrentQty12_TextChanged(object sender, EventArgs e)
    //{
    //    TextBox txt = (TextBox)sender;
    //    GridDataItem gv_Item = (GridDataItem)txt.NamingContainer;
    //    Label lbls12 = (Label)gv_Item.FindControl("lbl_S12");
    //    TotBasedOnChange(lbls12, txt, gv_ProdSizeEntry);
    //}
    //protected void txt_CurrentQty13_TextChanged(object sender, EventArgs e)
    //{
    //    TextBox txt = (TextBox)sender;
    //    GridDataItem gv_Item = (GridDataItem)txt.NamingContainer;
    //    Label lbls13 = (Label)gv_Item.FindControl("lbl_S13");
    //    TotBasedOnChange(lbls13, txt, gv_ProdSizeEntry);
    //}
    //protected void txt_CurrentQty14_TextChanged(object sender, EventArgs e)
    //{
    //    TextBox txt = (TextBox)sender;
    //    GridDataItem gv_Item = (GridDataItem)txt.NamingContainer;
    //    Label lbls14 = (Label)gv_Item.FindControl("lbl_S14");
    //    TotBasedOnChange(lbls14, txt, gv_ProdSizeEntry);
    //}
    //protected void txt_CurrentQty15_TextChanged(object sender, EventArgs e)
    //{
    //    TextBox txt = (TextBox)sender;
    //    GridDataItem gv_Item = (GridDataItem)txt.NamingContainer;
    //    Label lbls15 = (Label)gv_Item.FindControl("lbl_S15");
    //    TotBasedOnChange(lbls15, txt, gv_ProdSizeEntry);
    //}
    //void TotBasedOnChange(Label lbl, TextBox txt, RadGrid gvGrid)
    //{
    //    try
    //    {
    //        if (txt.Text.Trim() == "")
    //        {
    //            txt.Text = "0";
    //        }
    //        else
    //        {
    //            if (int.Parse(lbl.Text) < int.Parse(txt.Text))
    //                txt.Text = lbl.Text;
    //        }
    //        GrandTot(gvGrid);
    //    }
    //    catch { }

    //}
    public void SetPermission()
    {

        if (Session.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Session Expired!Please Re-Login To continue');", true);
            return;
        }

        DataTable dt = new DataTable();
        dt = CompDet.GetPermissions("CUTTING ORDER", Session["LoginName"].ToString());
        DataView Dv = dt.DefaultView;
        Dv.RowFilter = " PermissionName = 'EDIT' ";
        if (Dv.Count != 0)
        {
            imgsave.Enabled = true;
            imgsave.Visible = true;
            imgEdit.Visible = false;
            imgAdd.Visible = false;

            imgEdit.Enabled = true;
            imgEdit.Visible = true;

        }

        //DataView Dv1 = dt.DefaultView;
        //Dv1.RowFilter = " PermissionName = 'ADD' ";
        //if (Dv1.Count != 0)
        //{
        //    imgAdd.Enabled = true;
        //    imgAdd.Visible = true;

        //}

        //DataView Dv2 = dt.DefaultView;
        //Dv2.RowFilter = " PermissionName = 'JOBBER' ";
        //if (Dv2.Count != 0)
        //{
        //    // ddlJobber.Enabled = true;
        //}

        string str = "Select * from Production  Where orderNo='" + ddl_OrderNo.Text + "'";
        str += "Select isnull(OrdQty,0)-isnull(RecQty,0) BalQty from (Select Sum(isnull(S1,0)+isnull(S2,0)+isnull(S3,0)+isnull(S4,0)+isnull(S5,0)+isnull(S6,0)+isnull(S7,0)+isnull(S8,0)+isnull(S9,0)+isnull(S10,0)+isnull(S11,0)+isnull(s12,0)+isnull(S13,0)+isnull(S14,0)+isnull(S15,0)) RecQty,orderNo from Production  Where orderNo='" + ddl_OrderNo.Text + "' group by  orderNo)P ";
        str += " inner Join (Select Sum(isnull(S1,0)+isnull(S2,0)+isnull(S3,0)+isnull(S4,0)+isnull(S5,0)+isnull(S6,0)+isnull(S7,0)+isnull(S8,0)+isnull(S9,0)+isnull(S10,0)+isnull(S11,0)+isnull(s12,0)+isnull(S13,0)+isnull(S14,0)+isnull(S15,0)) OrdQty,Ch_Ord_No from Production  Where Ch_Ord_No='" + ddl_OrderNo.Text + "' group by  Ch_Ord_No)Q on p.orderNo=Q.Ch_Ord_No ";
        DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        if (ds.Tables[0].Rows.Count > 0)
        {
            imgEdit.Visible = false;
            imgAdd.Visible = false;
            ddlJobber.Enabled = false;
        }
        if (float.Parse(ds.Tables[1].Rows[0]["BalQty"].ToString()) < 0)
        {
            imgEdit.Visible = false;
            imgAdd.Visible = false;
            // ddlJobber.Enabled = false;
        }

    }
    protected void BtnsaveAppRate_Click(object sender, EventArgs e)
    {
        try
        {
            int ret = 0;
            string str = "Select case when isnull(UnitInHouse,0)=0 then 0 else 1 end UnitInHouse from PTY_MT where Id = " + ddlJobber.SelectedValue;

            if (TxtCost.Text == "0" && SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0].Rows[0][0].ToString() == "0")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Rate Can`t be 0');", true);
                ModalPopupExtender1.Show();
                return;                        
                              
            }
            // string str2 = string.Empty;
            // str2 = "update Production set WorkType ='" + DDLWorkType.Text + "',CostType ='" + DDLCostType.Text + "',Cost ='" + TxtCost.Text + "' where Ch_Ord_No='" + lblchallanno.Text + "'";

            //ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str2);


            if (lblordername.Text.ToUpper() != "CUTTING ORDER" && lblordername.Text.ToUpper() != "CUTTING ORDER (TOP)" && lblordername.Text.ToUpper() != "CUTTING ORDER (SIZE SET)")
            {
                SaveRecordOtherProcess();
            }
            else
            {
                Insert();
            }

        }
        catch { }


    }
}