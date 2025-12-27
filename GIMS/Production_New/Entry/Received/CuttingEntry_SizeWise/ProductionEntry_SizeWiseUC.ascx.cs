using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using Microsoft.ApplicationBlocks.Data;
using System.Net;
using System.Text.RegularExpressions;
using System.Net.Http;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using DataAccess;

public partial class Production_new_Entry_Received_CuttingEntry_Sizewise_ProductionEntry_SizeWiseUC : System.Web.UI.UserControl
{
    int Permission = 1;
    GGWebService CompDet = new GGWebService();
    CommanClass commanclass = new CommanClass();


    public Globle GBL = new Globle();
    int flagMinAvg = 0;

    static HttpClient client = new HttpClient();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            try
            {
                BindCompany();

                lbltimecheck.Text = DateTime.Now.ToString();
                if (lblMode.Text == "Add Mode")
                {
                    lbl_Hourno.Text = ((Request.QueryString["Hour"].ToString() == "0") ? "All" : Request.QueryString["Hour"].ToString());
                    lbl_Date.Text = Request.QueryString["Date"].ToString();
                    lblLine.Text = Request.QueryString["LineNO"].ToString();
                    lbl_Hourno.Text = ((Request.QueryString["Hour"].ToString() == "0") ? "All" : Request.QueryString["Hour"].ToString());
                    lblcurdate.Text = Request.QueryString["Date"].ToString();
                    lbl_Permises.Text = Request.QueryString["Premises"].ToString();
                    if (Request.QueryString["dep_id"].ToString() == "5" || Request.QueryString["dep_id"].ToString() == "13" || Request.QueryString["dep_id"].ToString() == "94" || Request.QueryString["dep_id"].ToString() == "200" || Request.QueryString["dep_id"].ToString() == "196" || Request.QueryString["dep_id"] == "166")
                    {
                        lblLine.Visible = true;
                        lblLine.Text = Request.QueryString["LineNO"].ToString();
                        td_lineno.Visible = true;
                        tdhour.Visible = true;
                        lbl_Hourno.Visible = true;
                    }
                    else
                    {
                        lblLine.Visible = false;
                        lblLine.Text = "";
                        td_lineno.Visible = false;
                        tdhour.Visible = false;
                        lbl_Hourno.Visible = false;
                    }
                    BindFloor(lbl_Permises.Text);
                    Bind();
                }
                else  //Edit Mode
                {
                    if (Request.QueryString["dep_id"].ToString() == "5" || Request.QueryString["dep_id"].ToString() == "13" || Request.QueryString["dep_id"].ToString() == "94" || Request.QueryString["dep_id"].ToString() == "200" || Request.QueryString["dep_id"].ToString() == "196" || Request.QueryString["dep_id"] == "166")
                    {
                        DataTable dt = commanclass.GetLineAndHour(ddl_OrderNo.SelectedValue);
                        if (dt.Rows.Count > 0)
                        {
                            lblLine.Text = dt.Rows[0]["lineNO"].ToString();
                            lbl_Hourno.Text = dt.Rows[0]["hour_no"].ToString();
                            lblLine.Visible = true;
                            td_lineno.Visible = true;
                            tdhour.Visible = true;
                            lbl_Hourno.Visible = true;
                        }
                    }
                    else
                    {
                        lblLine.Visible = false;
                        lblLine.Text = "";
                        td_lineno.Visible = false;
                        tdhour.Visible = false;
                        lbl_Hourno.Visible = false;
                    }

                    // TimeCheckEditMode(Request.QueryString["dep_id"].ToString(), Request.QueryString["Premises"].ToString());

                    if (Request.QueryString["dep_id"].ToString() == "5")
                        TimeCheckEditMode(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString());
                    else
                        TimeCheckEditModeOther(Request.QueryString["dep_id"].ToString(), Session["CookieConnection"].ToString());

                    DateTime orderdate = DateTime.Parse(lbl_Date.Text);
                    DateTime checkdate = DateTime.Parse(lblcheckdate.Text);
                    int days = (orderdate - checkdate).Days;

                    //   Console.WriteLine(days);
                    if (days == 0 || Request.QueryString["ExtraChk"] != null)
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
                }
            }
            catch
            {
            }
            ViewState["add"] = "";
            ViewState["tobesave"] = "";
        }
        if (ViewState["dt"] != null && (Request.QueryString["dep_id"].ToString() != "5" && Request.QueryString["dep_id"].ToString() != "13" && Request.QueryString["dep_id"].ToString() != "94" && Request.QueryString["dep_id"].ToString() != "200" && Request.QueryString["dep_id"].ToString() != "196" && Request.QueryString["dep_id"].ToString() != "166"))
        {
            DataTable dt = (DataTable)ViewState["dt"];
            BindHeaderText(dt);
        }
    }

    void BindFloor(string CompCode)
    {
        DataTable dt = new DataTable();
        string str = "";
        str = "Select  '' Floor union All Select distinct [FLOOR] from [lineNo] where compcode ='" + CompCode + "' and Process =(Select JOBGroup from JOBCODE where Code = 3) and [Floor] <> ''";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        DDLFloor.DataSource = dt;
        DDLFloor.DataTextField = "Floor";
        DDLFloor.DataValueField = "Floor";
        DDLFloor.DataBind();
    }

    void BindCompany()
    {
        var ApiPort = "http://localhost:50229/api/";
        ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();

        string ApiUrl = ApiPort + "/Company?CompCode=" + Request.QueryString["Premises"].ToString();
        var responseString = "";
        var request = (HttpWebRequest)WebRequest.Create(ApiUrl);
        request.Method = "GET";
        request.ContentType = "application/json";

        using (var response1 = request.GetResponse())
        {
            using (var reader = new StreamReader(response1.GetResponseStream()))
            {
                responseString = reader.ReadToEnd();
                var content = JsonConvert.DeserializeObject(responseString);
                DDLCompany.DataSource = content;
                DDLCompany.DataTextField = "DataValue";
                DDLCompany.DataValueField = "DataId";
                DDLCompany.DataBind();

                DDLCompany.SelectedIndex = -1;
                if (DDLCompany.Items.Count == 1)
                {
                    DDLCompany.SelectedIndex = 0;
                    DDLCompany.Visible = false;
                    lblCompany.Visible = false;
                }

            }
        }

    }



    #region CheckDate
    public void TimeCheck(string Dept, string Premises)
    {
        DataTable dt = commanclass.GetTimeCheck(Dept, Premises);
        if (dt.Rows.Count > 0)
        {
            if (dt.Rows[0]["TimeCheck"].ToString().ToUpper() == "Y")
            {
                DateTime CDate = DateTime.Now.AddDays(-(int.Parse(dt.Rows[0]["AddDays"].ToString())));
                chkHoliday(CDate);
            }
            else
            {
                lblcheckdate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            }
        }
    }

    public void TimeCheckEditMode(string Dept, string Premises)
    {
        DataTable dt = commanclass.GetTimeCheck(Dept, Premises);
        if (dt.Rows.Count > 0)
        {
            if (dt.Rows[0]["TimeCheck"].ToString().ToUpper() == "Y")
            {
                DateTime CDate = DateTime.Now.AddDays(-(int.Parse(dt.Rows[0]["AddDays"].ToString())));
                chkHoliday(CDate);
            }
            else
            {
                DateTime CDate = DateTime.Now.AddDays(-(int.Parse(dt.Rows[0]["AddDays"].ToString())));
                chkHolidayN(CDate);
                // lblcheckdate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            }
        }
    }

    public void TimeCheckEditModeOther(string Dept, string Premises)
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

                //  lblcheckdate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            }
        }
    }

    void chkHoliday(DateTime CDate)
    {
        string holidays = string.Empty;
        holidays = commanclass.GetHoliDays(CDate.ToString("dd-MMM-yyyy"));
        string endTime = "3:00 PM";
        if (holidays != "")
        {
            CDate = CDate.AddDays(-1);
            chkHoliday(CDate);
        }
        else
        {
            if (Request.QueryString["dep_id"].ToString() == "5")
            {
                endTime = "11:00 AM";
            }
            else
            {
                endTime = "3:00 PM";
            }
            string startTime = DateTime.Now.ToString("h:mm:ss tt");
            TimeSpan duration = DateTime.Parse(endTime).Subtract(DateTime.Parse(startTime));
            if (duration <= TimeSpan.Parse("00:00:00"))
            {
                lblcheckdate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            }
            else
            {
                lblcheckdate.Text = CDate.ToString("dd-MMM-yyyy");
            }
        }
    }

    void chkHolidayN(DateTime CDate)
    {
        string holidays = string.Empty;
        holidays = commanclass.GetHoliDays(CDate.ToString("dd-MMM-yyyy"));
        if (holidays != "")
        {
            CDate = CDate.AddDays(-1);
            chkHolidayN(CDate);
        }
        else
        {
            lblcheckdate.Text = CDate.ToString("dd-MMM-yyyy");
        }
    }
    #endregion

    #region BindAllMethods
    public void Bind()
    {
        try { BindValues(); }
        catch { }

        DataTable dtt = new DataTable();
        string[] styleIDs = Request.QueryString["Styles"].ToString().Trim().Split(',');


        if (Request.QueryString["dep_id"].ToString() == "13" || Request.QueryString["dep_id"].ToString() == "94" || Request.QueryString["dep_id"] == "200" || Request.QueryString["dep_id"] == "196" || Request.QueryString["dep_id"] == "166")
        {
            string[] PrintIDs = Request.QueryString["Print"].ToString().Trim().Split(',');
            string[] ColorIDs = Request.QueryString["Color"].ToString().Trim().Split(',');

            for (int i = 0; i < styleIDs.Length; i++)
            {
                DataTable dt = BindGridFinishing(styleIDs[i].ToString(), ColorIDs[i].ToString(), PrintIDs[i].ToString());
                if (i == 0)
                    dtt = dt;
                else
                    dtt.Merge(dt);
            }
            if (dtt.Rows.Count > 0)
            {
                ViewState["dt"] = dtt;
                gvGridLineWise.DataSource = dtt;
                gvGridLineWise.DataBind();
                Panel2.CssClass = "display";
                Panel1.CssClass = "hide";
            }
        }
        else
        {
            try
            {
                dtt = BindGrid(Request.QueryString["Styles"].ToString(), "", "", Request.QueryString["key_number"].ToString());
                if (dtt.Rows.Count > 0)
                {
                    Panel2.CssClass = "hide";
                    Panel1.CssClass = "display";
                    ViewState["dt"] = dtt;
                    gv_ProdHourEntry.DataSource = dtt;
                    gv_ProdHourEntry.DataBind();
                    BindHeaderText(dtt);
                    ddlJobber_SelectedIndexChanged(new object(), new EventArgs());
                }
                else
                {
                    DataTable dt = new DataTable();
                    gv_ProdHourEntry.DataSource = dt;
                    gv_ProdHourEntry.DataBind();
                    ViewState["dt"] = null;
                }
            }
            catch
            { }
        }
    }

    void BindValues()
    {

        BindCompany();


        string ch = string.Empty;
        if (Request.QueryString["dep_id"] == "13" || Request.QueryString["dep_id"] == "94" || Request.QueryString["dep_id"] == "200" || Request.QueryString["dep_id"] == "196" || Request.QueryString["dep_id"] == "166")
        {
            lblchallanno.Text = Request.QueryString["challanNo"].ToString();
            txtDeliveryDate.Text = commanclass.GetDeliveryDateFun(Request.QueryString["key_number"].ToString());
            lblStyle.Text = Request.QueryString["styleName"].ToString();
            //       lbl_Date.Text = Request.QueryString["Date"].ToString();
            lblkeyNo.Text = Request.QueryString["key_number"].ToString();
            lblBuyer.Text = commanclass.GetBuyerName(Request.QueryString["buyerid"].ToString());
            int depart_Finish = int.Parse(Request.QueryString["Dep_id"].ToString());
            string[] styleIDsFinish = Request.QueryString["Styles"].ToString().Trim().Split(',');
            FillJobberBasedStyleAddMode(styleIDsFinish[0].ToString());
            //if (Request.QueryString["dep_id"].ToString()=="13")
            //lblordername.Text = "FINISHING RECEIVED";
            //else if (Request.QueryString["dep_id"].ToString()=="94")
            //lblordername.Text = "WASHING RECEIVED";
            lblordername.Text = Request.QueryString["Department"].ToString().ToUpper() + " RECEIVED";
        }
        else
        {
            txtDeliveryDate.Text = commanclass.GetDeliveryDateFun(Request.QueryString["key_number"].ToString());
            lblStyle.Text = Request.QueryString["styleName"].ToString();
            //  lbl_Date.Text = Request.QueryString["Date"].ToString();
            lblkeyNo.Text = Request.QueryString["key_number"].ToString();
            lblBuyer.Text = commanclass.GetBuyerName(Request.QueryString["buyerid"].ToString());
            int depart = int.Parse(Request.QueryString["Dep_id"].ToString());
            string[] styleIDs = Request.QueryString["Styles"].ToString().Trim().Split(',');
            FillJobberBasedStyleAddMode(styleIDs[0].ToString());
            string processName = string.Empty;
            processName = Request.QueryString["Department"].ToString();
            if (depart == 5)
                lblordername.Text = "FABRICATION RECEIVED";
            else
                lblordername.Text = processName;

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
            ddlJobber.DataTextField = "NAME";
        ddlJobber.DataValueField = "ptyName";
        ddlJobber.DataSource = dt;
        ddlJobber.DataBind();

    }

    void FillJobberBasedStyleAddMode(string style)
    {
        try
        {
            SessionCheck();
            DataTable dt = commanclass.FillJobberByProcStyleBase(Session["CookieConnection"].ToString(), Request.QueryString["pr_ordercode"].ToString(), style, "Received");
            if (dt.Rows.Count > 0)
            {
                ddlJobber.DataSource = dt;
                ddlJobber.DataTextField = "NAME";
                ddlJobber.DataValueField = "Id";
                ddlJobber.DataBind();
            }
            ddlJobber.SelectedValue = dt.Rows[1]["id"].ToString();
            GenerateChallanNo(Request.QueryString["Premises"].ToString(), Request.QueryString["Date"].ToString(), Request.QueryString["key_number"].ToString(), Request.QueryString["Dep_id"].ToString());
            //string compcode = string.Empty;
            //for (int i = 0; i < dt.Rows.Count;i++ )
            //{
            //    compcode = dt.Rows[i]["compcode"].ToString();
            //}
            //    ddlJobber.SelectedValue = Session["cookieConnection"].ToString();
        }
        catch { }
    }

    void SessionCheck()
    {
        if (Session.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Session Expired!Please Re-Login To continue');", true);
            return;
        }
    }

    public DataTable BindGrid(string styleid, string clr, string prnt, string Key_number)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[14];
            paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
            paramsToStore[0].Size = 500;
            paramsToStore[0].Value = Request.QueryString["Premises"].ToString().Trim();

            paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
            paramsToStore[1].Size = 100;
            paramsToStore[1].Value = lbl_Date.Text;

            paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.Int);
            paramsToStore[2].Value = Request.QueryString["dep_id"].ToString();

            paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
            paramsToStore[3].Size = 100;
            paramsToStore[3].Value = Request.QueryString["LineNO"].ToString().Trim();

            paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.Int);
            paramsToStore[4].Value = Request.QueryString["Hour"].ToString().Trim();

            paramsToStore[5] = new SqlParameter("@Styles", SqlDbType.NVarChar);
            paramsToStore[5].Size = 1000;
            paramsToStore[5].Value = styleid;

            paramsToStore[6] = new SqlParameter("@Print", SqlDbType.NVarChar);
            paramsToStore[6].Size = 1000;
            paramsToStore[6].Value = prnt;

            paramsToStore[7] = new SqlParameter("@Color", SqlDbType.NVarChar);
            paramsToStore[7].Size = 1000;
            paramsToStore[7].Value = clr;

            paramsToStore[8] = new SqlParameter("@LoginCompCode", SqlDbType.NVarChar);
            paramsToStore[8].Size = 500;
            paramsToStore[8].Value = Session["CookieConnection"].ToString().Trim();

            paramsToStore[9] = new SqlParameter("@process_code", SqlDbType.VarChar);
            paramsToStore[9].Value = Request.QueryString["Process_code"].ToString();

            paramsToStore[10] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
            paramsToStore[10].Value = Request.QueryString["pr_ordercode"].ToString();

            paramsToStore[11] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
            paramsToStore[11].Value = Request.QueryString["pr_recieveall"].ToString();

            paramsToStore[12] = new SqlParameter("@jobber", SqlDbType.Int);
            paramsToStore[12].Value = ddlJobber.SelectedValue;

            paramsToStore[13] = new SqlParameter("@key_number", SqlDbType.VarChar);
            paramsToStore[13].Value = Key_number;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectHourWiseProdWithSize_new", paramsToStore).Tables[0];
        }
        catch
        {
        }
        return dt;
    }
    void BindGridJobberBase()
    {
        DataTable dtt = new DataTable();
        try
        {
            dtt = BindGrid(Request.QueryString["Styles"].ToString(), "", "", Request.QueryString["key_number"].ToString());
        }
        catch
        { }
        ViewState["dt"] = dtt;
        gv_ProdHourEntry.DataSource = dtt;
        gv_ProdHourEntry.DataBind();
    }

    #endregion
    #region ChangeHeaderOfGrid
    void changeHeaderTextUpdate(string sizeType)
    {
        string str = string.Empty;
        str = "select * from size_ma where id='" + sizeType + "'";
        DataTable dtsize = new DataTable();
        dtsize = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dtsize.Rows.Count > 0)
        {
            GridHeaderItem headerItem = gv_ProdHourEntry.MasterTableView.GetItems(GridItemType.Header)[0] as GridHeaderItem;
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


            //for (int j = 0; j < gv_ProdHourEntry.Items.Count; j++)
            //{
            //    TextBox txt_CurrentQty1 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty1");
            //    Label lbl_S1 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S1");

            //    TextBox txt_CurrentQty2 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty2");
            //    Label lbl_S2 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S2");

            //    TextBox txt_CurrentQty3 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty3");
            //    Label lbl_S3 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S3");

            //    TextBox txt_CurrentQty4 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty4");
            //    Label lbl_S4 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S4");

            //    TextBox txt_CurrentQty5 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty5");
            //    Label lbl_S5 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S5");

            //    TextBox txt_CurrentQty6 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty6");
            //    Label lbl_S6 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S6");

            //    TextBox txt_CurrentQty7 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty7");
            //    Label lbl_S7 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S7");

            //    TextBox txt_CurrentQty8 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty8");
            //    Label lbl_S8 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S8");

            //    TextBox txt_CurrentQty9 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty9");
            //    Label lbl_S9 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S9");

            //    TextBox txt_CurrentQty10 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty10");
            //    Label lbl_S10 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S10");

            //    TextBox txt_CurrentQty11 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty11");
            //    Label lbl_S11 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S11");

            //    TextBox txt_CurrentQty12 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty12");
            //    Label lbl_S12 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S12");

            //    TextBox txt_CurrentQty13 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty13");
            //    Label lbl_S13 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S13");

            //    TextBox txt_CurrentQty14 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty14");
            //    Label lbl_S14 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S14");

            //    TextBox txt_CurrentQty15 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty15");
            //    Label lbl_S15 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S15");

            //    if (headerItem["h_S1"].Text == "")
            //    {
            //        txt_CurrentQty1.CssClass = "hide";
            //        lbl_S1.CssClass = "hide";
            //    }
            //    else if (lbl_S1.Text == "0" && headerItem["h_S1"].Text != "")
            //    {
            //        txt_CurrentQty1.CssClass = "hide";
            //        lbl_S1.CssClass = "hide";
            //    }
            //    else
            //    { txt_CurrentQty1.CssClass = "textbox display"; lbl_S1.CssClass = "display"; }

            //    if (headerItem["h_S2"].Text == "")
            //    {
            //        txt_CurrentQty2.CssClass = "hide";
            //        lbl_S2.CssClass = "hide";
            //    }
            //    else if (lbl_S2.Text == "0" && headerItem["h_S2"].Text != "")
            //    {
            //        txt_CurrentQty2.CssClass = "hide";
            //        lbl_S2.CssClass = "hide";
            //    }

            //    else { txt_CurrentQty2.CssClass = "textbox display"; lbl_S2.CssClass = "display"; }


            //    if (headerItem["h_S3"].Text == "")
            //    {
            //        txt_CurrentQty3.CssClass = "hide";
            //        lbl_S3.CssClass = "hide";
            //    }
            //    else if (lbl_S3.Text == "0" && headerItem["h_S3"].Text != "")
            //    {
            //        txt_CurrentQty3.CssClass = "hide";
            //        lbl_S3.CssClass = "hide";
            //    }

            //    else { txt_CurrentQty3.CssClass = "textbox display"; lbl_S3.CssClass = "display"; }

            //    if (headerItem["h_S4"].Text == "")
            //    {
            //        txt_CurrentQty4.CssClass = "hide";
            //        lbl_S4.CssClass = "hide";
            //    }
            //    else if (lbl_S4.Text == "0" && headerItem["h_S4"].Text != "")
            //    {
            //        txt_CurrentQty4.CssClass = "hide";
            //        lbl_S4.CssClass = "hide";
            //    }

            //    else { txt_CurrentQty4.CssClass = "textbox display"; lbl_S4.CssClass = "display"; }

            //    if (headerItem["h_S5"].Text == "")
            //    {
            //        txt_CurrentQty5.CssClass = "hide";
            //        lbl_S5.CssClass = "hide";
            //    }
            //    else if (lbl_S5.Text == "0" && headerItem["h_S5"].Text != "")
            //    {
            //        txt_CurrentQty5.CssClass = "hide";
            //        lbl_S5.CssClass = "hide";
            //    }

            //    else { txt_CurrentQty5.CssClass = "textbox display"; lbl_S5.CssClass = "display"; }

            //    if (headerItem["h_S6"].Text == "")
            //    {

            //        txt_CurrentQty6.CssClass = "hide";
            //        lbl_S6.CssClass = "hide";
            //    }
            //    else if (lbl_S6.Text == "0" && headerItem["h_S6"].Text != "")
            //    {
            //        txt_CurrentQty6.CssClass = "hide";
            //        lbl_S6.CssClass = "hide";
            //    }
            //    else { txt_CurrentQty6.CssClass = "textbox display"; lbl_S6.CssClass = "display"; }

            //    if (headerItem["h_S7"].Text == "")
            //    {
            //        txt_CurrentQty7.CssClass = "hide";
            //        lbl_S7.CssClass = "hide";
            //    }
            //    else if (lbl_S7.Text == "0" && headerItem["h_S7"].Text != "")
            //    {
            //        txt_CurrentQty7.CssClass = "hide";
            //        lbl_S7.CssClass = "hide";
            //    }

            //    else { txt_CurrentQty7.CssClass = "textbox display"; lbl_S7.CssClass = "display"; }

            //    if (headerItem["h_S8"].Text == "")
            //    {
            //        txt_CurrentQty8.CssClass = "hide";
            //        lbl_S8.CssClass = "hide";
            //    }
            //    else if (lbl_S8.Text == "0" && headerItem["h_S8"].Text != "")
            //    {
            //        txt_CurrentQty8.CssClass = "hide";
            //        lbl_S8.CssClass = "hide";
            //    }
            //    else { txt_CurrentQty8.CssClass = "textbox display"; lbl_S8.CssClass = "display"; }

            //    if (headerItem["h_S9"].Text == "")
            //    {
            //        txt_CurrentQty9.CssClass = "hide";
            //        lbl_S9.CssClass = "hide";
            //    }
            //    else if (lbl_S9.Text == "0" && headerItem["h_S9"].Text != "")
            //    {
            //        txt_CurrentQty9.CssClass = "hide";
            //        lbl_S9.CssClass = "hide";
            //    }

            //    else { txt_CurrentQty9.CssClass = "textbox display"; lbl_S9.CssClass = "display"; }

            //    if (headerItem["h_S10"].Text == "")
            //    {
            //        txt_CurrentQty10.CssClass = "hide";
            //        lbl_S10.CssClass = "hide";
            //    }
            //    else if (lbl_S10.Text == "0" && headerItem["h_S10"].Text != "")
            //    {
            //        txt_CurrentQty10.CssClass = "hide";
            //        lbl_S10.CssClass = "hide";
            //    }
            //    else { txt_CurrentQty10.CssClass = "textbox display"; lbl_S10.CssClass = "display"; }

            //    if (headerItem["h_S11"].Text == "")
            //    {
            //        txt_CurrentQty11.CssClass = "hide";
            //        lbl_S11.CssClass = "hide";
            //    }
            //    else if (lbl_S11.Text == "0" && headerItem["h_S11"].Text != "")
            //    {
            //        txt_CurrentQty11.CssClass = "hide";
            //        lbl_S11.CssClass = "hide";
            //    }

            //    else { txt_CurrentQty11.CssClass = "textbox display"; lbl_S11.CssClass = "display"; }

            //    if (headerItem["h_S12"].Text == "")
            //    {
            //        txt_CurrentQty12.CssClass = "hide";
            //        lbl_S12.CssClass = "hide";
            //    }
            //    else if (lbl_S12.Text == "0" && headerItem["h_S12"].Text != "")
            //    {
            //        txt_CurrentQty12.CssClass = "hide";
            //        lbl_S12.CssClass = "hide";
            //    }
            //    else { txt_CurrentQty12.CssClass = "textbox display"; lbl_S12.CssClass = "display"; }

            //    if (headerItem["h_S13"].Text == "")
            //    {
            //        txt_CurrentQty13.CssClass = "hide";
            //        lbl_S13.CssClass = "hide";
            //    }
            //    else if (lbl_S13.Text == "0" && headerItem["h_S13"].Text != "")
            //    {
            //        txt_CurrentQty13.CssClass = "hide";
            //        lbl_S13.CssClass = "hide";
            //    }

            //    else { txt_CurrentQty13.CssClass = "textbox display"; lbl_S13.CssClass = "display"; }

            //    if (headerItem["h_S14"].Text == "")
            //    {
            //        txt_CurrentQty14.CssClass = "hide";
            //        lbl_S14.CssClass = "hide";
            //    }
            //    else if (lbl_S14.Text == "0" && headerItem["h_S14"].Text != "")
            //    {
            //        txt_CurrentQty14.CssClass = "hide";
            //        lbl_S14.CssClass = "hide";
            //    }

            //    else { txt_CurrentQty14.CssClass = "textbox display"; lbl_S14.CssClass = "display"; }

            //    if (headerItem["h_S15"].Text == "")
            //    {
            //        txt_CurrentQty15.CssClass = "hide";
            //        lbl_S15.CssClass = "hide";
            //    }
            //    else if (lbl_S15.Text == "0" && headerItem["h_S15"].Text != "")
            //    {
            //        txt_CurrentQty15.CssClass = "hide";
            //        lbl_S15.CssClass = "hide";
            //    }

            //    else { txt_CurrentQty15.CssClass = "textbox display"; lbl_S15.CssClass = "display"; }

            //}
        }


    }
    void changeHeaderText()
    {
        DataTable dt = (DataTable)ViewState["dt"];
        string sizeType = dt.Rows[0]["Size_Type"].ToString();
        string str = string.Empty;
        str = "select * from size_ma where id='" + sizeType + "'";
        DataTable dtsize = new DataTable();
        dtsize = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dtsize.Rows.Count > 0)
        {

            GridHeaderItem headerItem = gv_ProdHourEntry.MasterTableView.GetItems(GridItemType.Header)[0] as GridHeaderItem;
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


        }
    }
    void BindHeaderText(DataTable dt)
    {
        string edp_number = string.Empty;
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (edp_number == "")
            {
                edp_number = dt.Rows[i]["edpNo"].ToString();
            }
            else
            {
                edp_number = edp_number + "," + dt.Rows[i]["edpNO"].ToString();
            }
        }
        DataTable dtsize = GetSizeID(edp_number);
        if (dtsize.Rows.Count > 0)
            changeHeaderTextOtherProcess(dtsize.Rows[0]["size_type"].ToString());
    }
    DataTable GetSizeID(string Edp_Number)
    {
        DataTable dt = commanclass.GetSizeId(Edp_Number);
        return dt;
    }
    void changeHeaderTextOtherProcess(string sizeType)
    {
        string str = string.Empty;
        str = "select * from size_ma where id='" + sizeType + "'";
        DataTable dtsize = new DataTable();
        dtsize = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dtsize.Rows.Count > 0)
        {

            GridHeaderItem headerItem = gv_ProdHourEntry.MasterTableView.GetItems(GridItemType.Header)[0] as GridHeaderItem;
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

            for (int j = 0; j < gv_ProdHourEntry.Items.Count; j++)
            {
                TextBox txt_CurrentQty1 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty1");
                Label lbl_S1 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S1");

                TextBox txt_CurrentQty2 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty2");
                Label lbl_S2 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S2");

                TextBox txt_CurrentQty3 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty3");
                Label lbl_S3 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S3");

                TextBox txt_CurrentQty4 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty4");
                Label lbl_S4 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S4");

                TextBox txt_CurrentQty5 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty5");
                Label lbl_S5 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S5");

                TextBox txt_CurrentQty6 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty6");
                Label lbl_S6 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S6");

                TextBox txt_CurrentQty7 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty7");
                Label lbl_S7 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S7");

                TextBox txt_CurrentQty8 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty8");
                Label lbl_S8 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S8");

                TextBox txt_CurrentQty9 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty9");
                Label lbl_S9 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S9");

                TextBox txt_CurrentQty10 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty10");
                Label lbl_S10 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S10");

                TextBox txt_CurrentQty11 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty11");
                Label lbl_S11 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S11");

                TextBox txt_CurrentQty12 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty12");
                Label lbl_S12 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S12");

                TextBox txt_CurrentQty13 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty13");
                Label lbl_S13 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S13");

                TextBox txt_CurrentQty14 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty14");
                Label lbl_S14 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S14");

                TextBox txt_CurrentQty15 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty15");
                Label lbl_S15 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S15");

                if (headerItem["h_S1"].Text == "")
                {
                    txt_CurrentQty1.CssClass = "hide";
                    lbl_S1.CssClass = "hide";
                }
                else if (lbl_S1.ToolTip == "0" && headerItem["h_S1"].Text != "")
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
                else if (lbl_S2.ToolTip == "0" && headerItem["h_S2"].Text != "")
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
                else if (lbl_S3.ToolTip == "0" && headerItem["h_S3"].Text != "")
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
                else if (lbl_S4.ToolTip == "0" && headerItem["h_S4"].Text != "")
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
                else if (lbl_S5.ToolTip == "0" && headerItem["h_S5"].Text != "")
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
                else if (lbl_S6.ToolTip == "0" && headerItem["h_S6"].Text != "")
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
                else if (lbl_S7.ToolTip == "0" && headerItem["h_S7"].Text != "")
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
                else if (lbl_S8.ToolTip == "0" && headerItem["h_S8"].Text != "")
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
                else if (lbl_S9.ToolTip == "0" && headerItem["h_S9"].Text != "")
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
                else if (lbl_S10.ToolTip == "0" && headerItem["h_S10"].Text != "")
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
                else if (lbl_S11.ToolTip == "0" && headerItem["h_S11"].Text != "")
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
                else if (lbl_S12.ToolTip == "0" && headerItem["h_S12"].Text != "")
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
                else if (lbl_S13.ToolTip == "0" && headerItem["h_S13"].Text != "")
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
                else if (lbl_S14.ToolTip == "0" && headerItem["h_S14"].Text != "")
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
                else if (lbl_S15.ToolTip == "0" && headerItem["h_S15"].Text != "")
                {
                    txt_CurrentQty15.CssClass = "hide";
                    lbl_S15.CssClass = "hide";

                }

                else { txt_CurrentQty15.CssClass = "textbox display"; lbl_S15.CssClass = "display"; }
            }


        }


    }
    #endregion

    #region Save
    public void Insert()
    {
        string edpno = string.Empty;
        int ccount = 0;
        for (int i = 0; i < gv_ProdHourEntry.Items.Count; i++)
        {
            Label lbledpno = (Label)gv_ProdHourEntry.Items[i].FindControl("lbledpno");
            TextBox txt_CurrentQty1 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty1");
            TextBox txt_CurrentQty2 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty2");
            TextBox txt_CurrentQty3 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty3");
            TextBox txt_CurrentQty4 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty4");
            TextBox txt_CurrentQty5 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty5");
            TextBox txt_CurrentQty6 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty6");
            TextBox txt_CurrentQty7 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty7");
            TextBox txt_CurrentQty8 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty8");
            TextBox txt_CurrentQty9 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty9");
            TextBox txt_CurrentQty10 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty10");
            TextBox txt_CurrentQty11 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty11");
            TextBox txt_CurrentQty12 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty12");
            TextBox txt_CurrentQty13 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty13");
            TextBox txt_CurrentQty14 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty14");
            TextBox txt_CurrentQty15 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty15");
            if (!edpno.Contains(lbledpno.Text) && (txt_CurrentQty1.Text != "0" || txt_CurrentQty2.Text != "0" || txt_CurrentQty3.Text != "0" || txt_CurrentQty4.Text != "0" || txt_CurrentQty5.Text != "0" || txt_CurrentQty6.Text != "0" || txt_CurrentQty7.Text != "0" || txt_CurrentQty8.Text != "0" || txt_CurrentQty9.Text != "0" || txt_CurrentQty10.Text != "0" || txt_CurrentQty11.Text != "0" || txt_CurrentQty12.Text != "0" || txt_CurrentQty13.Text != "0" || txt_CurrentQty14.Text != "0" || txt_CurrentQty15.Text != "0"))
            {
                edpno += "," + lbledpno.Text;
                ccount++;
            }
        }

        string str = "Select count(Distinct Edp_Number) from Ol_Material_Requirement where Edp_Number in (Select Item from Dbo.Split('" + edpno + "',',')) and FinalFabric = 'F' ";

        DataTable ddt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (ddt != null)
        {
            if (ccount != Convert.ToInt32(ddt.Rows[0][0].ToString()))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Please Check BOM');", true);
                return;
            }
        }

        string ch_ord_no = "";
        SessionCheck();
        if (CheckGridIfBlank(gv_ProdHourEntry) == true)
        {
            imgsave.Enabled = false;
            if (lblMode.Text == "Add Mode")
                ch_ord_no = lblchallanno.Text;
            else
                ch_ord_no = ddl_OrderNo.SelectedValue;

            if (Request.QueryString["dep_id"].ToString() == "3" && Request.QueryString["ExtraChk"] == null)
            {
                BindGrid_FF(lblkeyNo.Text, lblordername.Text, ch_ord_no, edpno);
                ShowUserInfoModalPopUp.Show();
            }
            else  //For Other Process Type
            {
                int ret = 0;
                if (lblMode.Text == "Add Mode")
                {
                    try
                    {
                        if (lblchallanno.Text == "")
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Challan Number Can Not Be Blank');", true);
                            return;
                        }
                        DataTable dtblcCHeck = GetIssueBalanceCheck(Request.QueryString["dep_id"].ToString());
                        if (dtblcCHeck.Rows.Count > 0)
                        {
                            if (dtblcCHeck.Rows[0]["issue_Balance"].ToString().Trim() == "Y")
                            {
                                CheckFabricIssue(gv_ProdHourEntry, ch_ord_no, Request.QueryString["dep_id"].ToString(), lblkeyNo.Text, Request.QueryString["Premises"].ToString());
                    

                                if (ViewState["add"].ToString() == "add" || ViewState["tobesave"].ToString() == "yes")
                                {
                                    ret = SaveRecord("1", "", "");
                                }
                                else
                                {
                                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Please Issue Fabric.Data Can Not Be Saved.');", true);
                                    Bind();
                                }
                            }
                            else
                            {
                                ret = SaveRecord("1", "", "");
                            }
                        }

                    }
                    catch
                    { }
                    if (ret != 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "tmp", "<script type='text/javascript'>parent.ajaxwinprodrec.close();</script>", false);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured, Please Try Again.');", true);
                        return;
                    }
                }
                else  //Edit Mode
                {
                    try
                    {
                        string lineNo = string.Empty;
                        string hourNo = string.Empty;
                        DataTable dt = commanclass.GetLineAndHour(ddl_OrderNo.SelectedValue);
                        if (dt.Rows.Count > 0)
                        {
                            if (Request.QueryString["dep_id"].ToString() == "5" || Request.QueryString["dep_id"].ToString() == "13" || Request.QueryString["dep_id"].ToString() == "94")
                            {
                                lineNo = dt.Rows[0]["lineNO"].ToString();
                                hourNo = dt.Rows[0]["hour_no"].ToString();
                            }
                            else
                            {
                                lineNo = "0";
                                hourNo = "0";
                            }
                        }
                        DataTable dtblcCHeck = GetIssueBalanceCheck(Request.QueryString["dep_id"].ToString());
                        if (dtblcCHeck.Rows.Count > 0)
                        {
                            if (dtblcCHeck.Rows[0]["issue_Balance"].ToString().Trim() == "Y" && Request.QueryString["ExtraChk"] == null)
                            {
                                CheckFabricIssue(gv_ProdHourEntry, ch_ord_no, Request.QueryString["dep_id"].ToString(), lblkeyNo.Text, Request.QueryString["Premises"].ToString());
                                if (ViewState["add"].ToString() == "add" || ViewState["tobesave"].ToString() == "yes")
                                {
                                    ret = SaveRecord("2", lineNo, hourNo);
                                }
                                else
                                {
                                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Please Issue Fabric.Data Can Not Be Saved.');", true);
                                    Bind();
                                }
                            }
                            else
                            {
                                ret = SaveRecord("2", lineNo, hourNo);
                            }
                        }
                        if (ret != 0)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Close_Window", "self.close();", true);//this will close the page on button click
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured, Please Try Again.');", true);
                            return;
                        }
                    }
                    catch { }  //Edit Mode Catch End
                } //Main Edit Mode End  
            }
        }
    }

    public int convert2int(TextBox txt)
    {
        return (Convert.ToInt32((txt.Text == "") ? "0" : txt.Text) < 0 ? 0 : Convert.ToInt32((txt.Text == "") ? "0" : txt.Text));
    }

    int SaveRecord(string Mode, string LineNo, string HourNo)
    {
        int ret2 = 0;
        if (Mode == "1")
        {
          

            for (int i = 0; i < gv_ProdHourEntry.Items.Count; i++)
            {
                Label lblkeyNumberGrid = (Label)gv_ProdHourEntry.Items[i].FindControl("lblkeyNo");
                Label lbledpno = (Label)gv_ProdHourEntry.Items[i].FindControl("lbledpno");
                Label lbl_OrderNo = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_OrderNo");
                Label lbl_Style = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_Style");
                Label lbl_StyleID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_StyleID");
                Label lbl_ColorID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_ColorID");
                Label lbl_PrintID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_PrintID");
                TextBox txt_CurrentQty1 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty1");
                TextBox txt_CurrentQty2 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty2");
                TextBox txt_CurrentQty3 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty3");
                TextBox txt_CurrentQty4 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty4");
                TextBox txt_CurrentQty5 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty5");
                TextBox txt_CurrentQty6 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty6");
                TextBox txt_CurrentQty7 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty7");
                TextBox txt_CurrentQty8 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty8");
                TextBox txt_CurrentQty9 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty9");
                TextBox txt_CurrentQty10 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty10");
                TextBox txt_CurrentQty11 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty11");
                TextBox txt_CurrentQty12 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty12");
                TextBox txt_CurrentQty13 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty13");
                TextBox txt_CurrentQty14 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty14");
                TextBox txt_CurrentQty15 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty15");
                if (txt_CurrentQty1.Text != "0" || txt_CurrentQty2.Text != "0" || txt_CurrentQty3.Text != "0" || txt_CurrentQty4.Text != "0" || txt_CurrentQty5.Text != "0" || txt_CurrentQty6.Text != "0" || txt_CurrentQty7.Text != "0" || txt_CurrentQty8.Text != "0" || txt_CurrentQty9.Text != "0" || txt_CurrentQty10.Text != "0" || txt_CurrentQty11.Text != "0" || txt_CurrentQty12.Text != "0" || txt_CurrentQty13.Text != "0" || txt_CurrentQty14.Text != "0" || txt_CurrentQty15.Text != "0")
                {
                    SqlParameter[] paramsToStore = new SqlParameter[36];

                    paramsToStore[0] = new SqlParameter("@OrderNum", SqlDbType.NVarChar);
                    paramsToStore[0].Size = 200;
                    paramsToStore[0].Value = lbl_OrderNo.Text;

                    paramsToStore[1] = new SqlParameter("@Style", SqlDbType.NVarChar);
                    paramsToStore[1].Size = 200;
                    paramsToStore[1].Value = lbl_StyleID.Text;

                    paramsToStore[2] = new SqlParameter("@ColorID", SqlDbType.Int);
                    paramsToStore[2].Value = lbl_ColorID.Text;

                    paramsToStore[3] = new SqlParameter("@PrintID", SqlDbType.Int);
                    paramsToStore[3].Value = lbl_PrintID.Text;

                    paramsToStore[4] = new SqlParameter("@ss1", SqlDbType.Int);
                    paramsToStore[4].Value = convert2int(txt_CurrentQty1); // ((txt_CurrentQty1.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty1.Text));

                    paramsToStore[5] = new SqlParameter("@ss2", SqlDbType.Int);
                    paramsToStore[5].Value = convert2int(txt_CurrentQty2); //((txt_CurrentQty2.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty2.Text));

                    paramsToStore[6] = new SqlParameter("@ss3", SqlDbType.Int);
                    paramsToStore[6].Value = convert2int(txt_CurrentQty3); //((txt_CurrentQty3.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty3.Text));

                    paramsToStore[7] = new SqlParameter("@ss4", SqlDbType.Int);
                    paramsToStore[7].Value = convert2int(txt_CurrentQty4); // ((txt_CurrentQty4.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty4.Text));

                    paramsToStore[8] = new SqlParameter("@ss5", SqlDbType.Int);
                    paramsToStore[8].Value = convert2int(txt_CurrentQty5); //((txt_CurrentQty5.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty5.Text));

                    paramsToStore[9] = new SqlParameter("@ss6", SqlDbType.Int);
                    paramsToStore[9].Value = convert2int(txt_CurrentQty6); //((txt_CurrentQty6.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty6.Text));

                    paramsToStore[10] = new SqlParameter("@ss7", SqlDbType.Int);
                    paramsToStore[10].Value = convert2int(txt_CurrentQty7); //((txt_CurrentQty7.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty7.Text));

                    paramsToStore[11] = new SqlParameter("@ss8", SqlDbType.Int);
                    paramsToStore[11].Value = convert2int(txt_CurrentQty8); // ((txt_CurrentQty8.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty8.Text));

                    paramsToStore[12] = new SqlParameter("@ss9", SqlDbType.Int);
                    paramsToStore[12].Value = convert2int(txt_CurrentQty9); //((txt_CurrentQty9.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty9.Text));

                    paramsToStore[13] = new SqlParameter("@ss10", SqlDbType.Int);
                    paramsToStore[13].Value = convert2int(txt_CurrentQty10); //((txt_CurrentQty10.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty10.Text));

                    paramsToStore[14] = new SqlParameter("@ss11", SqlDbType.Int);
                    paramsToStore[14].Value = convert2int(txt_CurrentQty11); //((txt_CurrentQty11.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty11.Text));


                    paramsToStore[15] = new SqlParameter("@ss12", SqlDbType.Int);
                    paramsToStore[15].Value = convert2int(txt_CurrentQty12); //((txt_CurrentQty12.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty12.Text));

                    paramsToStore[16] = new SqlParameter("@ss13", SqlDbType.Int);
                    paramsToStore[16].Value = convert2int(txt_CurrentQty13); //((txt_CurrentQty13.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty13.Text));

                    paramsToStore[17] = new SqlParameter("@ss14", SqlDbType.Int);
                    paramsToStore[17].Value = convert2int(txt_CurrentQty14); //((txt_CurrentQty14.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty14.Text));

                    paramsToStore[18] = new SqlParameter("@ss15", SqlDbType.Int);
                    paramsToStore[18].Value = convert2int(txt_CurrentQty15); // ((txt_CurrentQty15.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty15.Text));

                    paramsToStore[19] = new SqlParameter("@Date", SqlDbType.NVarChar);
                    paramsToStore[19].Size = 50;
                    paramsToStore[19].Value = Request.QueryString["Date"].ToString().Trim();

                    paramsToStore[20] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                    paramsToStore[20].Size = 50;
                    paramsToStore[20].Value = Request.QueryString["Premises"].ToString().Trim();

                    paramsToStore[21] = new SqlParameter("@Line_No", SqlDbType.NVarChar);
                    paramsToStore[21].Size = 10;
                    paramsToStore[21].Value = Request.QueryString["LineNO"].ToString().Trim();

                    paramsToStore[22] = new SqlParameter("Hour_No", SqlDbType.Int);
                    paramsToStore[22].Value = Request.QueryString["Hour"].ToString().Trim();
                    if (Session.Count == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire!Please Re-Login To Continue.');", true);
                    }
                    paramsToStore[23] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                    paramsToStore[23].Size = 50;
                    paramsToStore[23].Value = Session["LoginName"].ToString();

                    paramsToStore[24] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                    paramsToStore[24].Size = 50;
                    paramsToStore[24].Value = Request.UserHostAddress;  //commanclass.GetComputer_LanIP(); //"192.168.85.32.41";

                    paramsToStore[25] = new SqlParameter("@dep_id", SqlDbType.Int);
                    paramsToStore[25].Size = 50;
                    paramsToStore[25].Value = Request.QueryString["dep_id"].ToString();

                    paramsToStore[26] = new SqlParameter("@process_code", SqlDbType.VarChar);
                    paramsToStore[26].Value = Request.QueryString["Process_code"].ToString();

                    paramsToStore[27] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
                    paramsToStore[27].Value = Request.QueryString["pr_ordercode"].ToString();

                    paramsToStore[28] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
                    paramsToStore[28].Value = Request.QueryString["pr_recieveall"].ToString();

                    paramsToStore[29] = new SqlParameter("@challanNo", SqlDbType.VarChar);
                    paramsToStore[29].Value = lblchallanno.Text;
                    paramsToStore[30] = new SqlParameter("@jobber", SqlDbType.Int);
                    paramsToStore[30].Value = ddlJobber.SelectedValue;
                    paramsToStore[31] = new SqlParameter("@keyNoParam", SqlDbType.VarChar);
                    paramsToStore[31].Value = lblkeyNumberGrid.Text;
                    paramsToStore[32] = new SqlParameter("@edpNoParam", SqlDbType.VarChar);
                    paramsToStore[32].Value = lbledpno.Text;
                    paramsToStore[33] = new SqlParameter("@remark", SqlDbType.VarChar);
                    paramsToStore[33].Value = txtremark.Text;
                    paramsToStore[34] = new SqlParameter("@Floor", SqlDbType.VarChar);
                    paramsToStore[34].Value = DDLFloor.SelectedValue;

                    paramsToStore[35] = new SqlParameter("@AliasCompany", SqlDbType.VarChar);
                    paramsToStore[35].Value = DDLCompany.SelectedValue;
                    ret2 = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertHourWiseProd_Size_new", paramsToStore);
                    ret2++;
                }
            }

            string LogS = " GetProductionLogTransNo '" + Request.QueryString["Date"].ToString().Trim() + "' ";
            var TransNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

            LogS = " Sp_Production_log '" + lblchallanno.Text + "','" + Request.QueryString["Date"].ToString().Trim() + "','" + TransNo + "', 'After','" + Session["LoginName"].ToString() + "', '" + Request.UserHostAddress + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

        }
        else // Edit Mode
        {
            string LogS = " GetProductionLogTransNo '" + Request.QueryString["Date"].ToString().Trim() + "' ";
            var TransNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

            LogS = " Sp_Production_log '" + lblchallanno.Text + "','" + Request.QueryString["Date"].ToString().Trim() + "','" + TransNo + "', 'Before','" + Session["LoginName"].ToString() + "', '" + Request.UserHostAddress + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);


            for (int i = 0; i < gv_ProdHourEntry.Items.Count; i++)
            {
                Label lbl_OrderNo = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_OrderNo");
                Label lbl_Style = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_Style");
                Label lbl_StyleID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_StyleID");
                Label lbl_ColorID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_ColorID");
                Label lbl_PrintID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_PrintID");
                Label lbledpno = (Label)gv_ProdHourEntry.Items[i].FindControl("lbledpno");
                TextBox txt_CurrentQty1 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty1");
                TextBox txt_CurrentQty2 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty2");
                TextBox txt_CurrentQty3 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty3");
                TextBox txt_CurrentQty4 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty4");
                TextBox txt_CurrentQty5 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty5");
                TextBox txt_CurrentQty6 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty6");
                TextBox txt_CurrentQty7 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty7");
                TextBox txt_CurrentQty8 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty8");
                TextBox txt_CurrentQty9 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty9");
                TextBox txt_CurrentQty10 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty10");
                TextBox txt_CurrentQty11 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty11");
                TextBox txt_CurrentQty12 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty12");
                TextBox txt_CurrentQty13 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty13");
                TextBox txt_CurrentQty14 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty14");
                TextBox txt_CurrentQty15 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty15");

                if (txt_CurrentQty1.Text != "0" || txt_CurrentQty2.Text != "0" || txt_CurrentQty3.Text != "0" || txt_CurrentQty4.Text != "0" || txt_CurrentQty5.Text != "0" || txt_CurrentQty6.Text != "0" || txt_CurrentQty7.Text != "0" || txt_CurrentQty8.Text != "0" || txt_CurrentQty9.Text != "0" || txt_CurrentQty10.Text != "0" || txt_CurrentQty11.Text != "0" || txt_CurrentQty12.Text != "0" || txt_CurrentQty13.Text != "0" || txt_CurrentQty14.Text != "0" || txt_CurrentQty15.Text != "0")
                {
                    SqlParameter[] paramsToStore = new SqlParameter[34];

                    paramsToStore[0] = new SqlParameter("@OrderNum", SqlDbType.NVarChar);
                    paramsToStore[0].Size = 200;
                    paramsToStore[0].Value = lbl_OrderNo.Text;

                    paramsToStore[1] = new SqlParameter("@Style", SqlDbType.NVarChar);
                    paramsToStore[1].Size = 200;
                    paramsToStore[1].Value = lbl_StyleID.Text;

                    paramsToStore[2] = new SqlParameter("@ColorID", SqlDbType.Int);
                    paramsToStore[2].Value = lbl_ColorID.Text;

                    paramsToStore[3] = new SqlParameter("@PrintID", SqlDbType.Int);
                    paramsToStore[3].Value = lbl_PrintID.Text;

                    paramsToStore[4] = new SqlParameter("@ss1", SqlDbType.Int);
                    paramsToStore[4].Value = convert2int(txt_CurrentQty1); // ((txt_CurrentQty1.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty1.Text));

                    paramsToStore[5] = new SqlParameter("@ss2", SqlDbType.Int);
                    paramsToStore[5].Value = convert2int(txt_CurrentQty2); // ((txt_CurrentQty2.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty2.Text));

                    paramsToStore[6] = new SqlParameter("@ss3", SqlDbType.Int);
                    paramsToStore[6].Value = convert2int(txt_CurrentQty3); // ((txt_CurrentQty3.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty3.Text));

                    paramsToStore[7] = new SqlParameter("@ss4", SqlDbType.Int);
                    paramsToStore[7].Value = convert2int(txt_CurrentQty4); //((txt_CurrentQty4.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty4.Text));

                    paramsToStore[8] = new SqlParameter("@ss5", SqlDbType.Int);
                    paramsToStore[8].Value = convert2int(txt_CurrentQty5); //((txt_CurrentQty5.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty5.Text));

                    paramsToStore[9] = new SqlParameter("@ss6", SqlDbType.Int);
                    paramsToStore[9].Value = convert2int(txt_CurrentQty6); //((txt_CurrentQty6.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty6.Text));

                    paramsToStore[10] = new SqlParameter("@ss7", SqlDbType.Int);
                    paramsToStore[10].Value = convert2int(txt_CurrentQty7); //((txt_CurrentQty7.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty7.Text));

                    paramsToStore[11] = new SqlParameter("@ss8", SqlDbType.Int);
                    paramsToStore[11].Value = convert2int(txt_CurrentQty8); //((txt_CurrentQty8.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty8.Text));

                    paramsToStore[12] = new SqlParameter("@ss9", SqlDbType.Int);
                    paramsToStore[12].Value = convert2int(txt_CurrentQty9); //((txt_CurrentQty9.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty9.Text));

                    paramsToStore[13] = new SqlParameter("@ss10", SqlDbType.Int);
                    paramsToStore[13].Value = convert2int(txt_CurrentQty10); // ((txt_CurrentQty10.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty10.Text));

                    paramsToStore[14] = new SqlParameter("@ss11", SqlDbType.Int);
                    paramsToStore[14].Value = convert2int(txt_CurrentQty11); //((txt_CurrentQty11.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty11.Text));

                    paramsToStore[15] = new SqlParameter("@ss12", SqlDbType.Int);
                    paramsToStore[15].Value = convert2int(txt_CurrentQty12); //((txt_CurrentQty12.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty12.Text));

                    paramsToStore[16] = new SqlParameter("@ss13", SqlDbType.Int);
                    paramsToStore[16].Value = convert2int(txt_CurrentQty13); //((txt_CurrentQty13.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty13.Text));

                    paramsToStore[17] = new SqlParameter("@ss14", SqlDbType.Int);
                    paramsToStore[17].Value = convert2int(txt_CurrentQty14); //((txt_CurrentQty14.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty14.Text));

                    paramsToStore[18] = new SqlParameter("@ss15", SqlDbType.Int);
                    paramsToStore[18].Value = convert2int(txt_CurrentQty15); // ((txt_CurrentQty15.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty15.Text));

                    paramsToStore[19] = new SqlParameter("@Date", SqlDbType.NVarChar);
                    paramsToStore[19].Size = 50;
                    paramsToStore[19].Value = lbl_Date.Text;

                    paramsToStore[20] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                    paramsToStore[20].Size = 50;
                    paramsToStore[20].Value = Request.QueryString["Premises"].ToString().Trim();

                    paramsToStore[21] = new SqlParameter("@Line_No", SqlDbType.NVarChar);
                    paramsToStore[21].Size = 10;
                    paramsToStore[21].Value = LineNo;

                    paramsToStore[22] = new SqlParameter("Hour_No", SqlDbType.Int);
                    paramsToStore[22].Value = LineNo;
                    if (Session.Count == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire!Please Re-Login To Continue.');", true);
                    }
                    paramsToStore[23] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                    paramsToStore[23].Size = 50;
                    paramsToStore[23].Value = Session["LoginName"].ToString();

                    paramsToStore[24] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                    paramsToStore[24].Size = 50;
                    paramsToStore[24].Value = Request.UserHostAddress;  //commanclass.GetComputer_LanIP();

                    paramsToStore[25] = new SqlParameter("@dep_id", SqlDbType.Int);
                    paramsToStore[25].Size = 50;
                    paramsToStore[25].Value = Request.QueryString["dep_id"].ToString();

                    paramsToStore[26] = new SqlParameter("@process_code", SqlDbType.VarChar);
                    paramsToStore[26].Value = Request.QueryString["Process_code"].ToString();

                    paramsToStore[27] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
                    paramsToStore[27].Value = Request.QueryString["pr_ordercode"].ToString();

                    paramsToStore[28] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
                    paramsToStore[28].Value = Request.QueryString["pr_recieveall"].ToString();

                    paramsToStore[29] = new SqlParameter("@ChallanOrdNo", SqlDbType.VarChar);
                    paramsToStore[29].Value = ddl_OrderNo.SelectedValue;
                    paramsToStore[30] = new SqlParameter("@jobber", SqlDbType.Int);
                    paramsToStore[30].Value = ddlJobber.SelectedValue;
                    paramsToStore[31] = new SqlParameter("@remark", SqlDbType.VarChar);
                    paramsToStore[31].Value = txtremark.Text;

                    paramsToStore[32] = new SqlParameter("@edp_Number", SqlDbType.VarChar);
                    paramsToStore[32].Size = 50;
                    paramsToStore[32].Value = lbledpno.Text;

                    paramsToStore[34] = new SqlParameter("@AliasCompany", SqlDbType.VarChar);
                    paramsToStore[34].Value = DDLCompany.SelectedValue;

                    ret2 = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_UpdateReceive", paramsToStore);
                    ret2++;
                }
            }


            LogS = " Sp_Production_log '" + lblchallanno.Text + "','" + Request.QueryString["Date"].ToString().Trim() + "','" + TransNo + "', 'After','" + Session["LoginName"].ToString() + "', '" + Request.UserHostAddress + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);
        }
        return ret2;
    }
    DataTable GetIssueBalanceCheck(string ProcessCode)
    {
        string str = string.Empty;
        str = "select ISNULL( issue_Balance,'N')issue_Balance from ol_ProcessTab where  ProcessCode='" + ProcessCode + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }

    public string GetStringEDPQty(RadGrid grdProd)
    {
        string AllEDPQTY = string.Empty;
        for (int i = 0; i < grdProd.Items.Count; i++)
        {
            Label lbledpno = (Label)grdProd.Items[i].FindControl("lbledpno");
            Label lbl_BalCurrent = (Label)grdProd.Items[i].FindControl("lbl_BalCurrent");

            TextBox txt_CurrentQty1 = (TextBox)grdProd.Items[i].FindControl("txt_CurrentQty1");
            TextBox txt_CurrentQty2 = (TextBox)grdProd.Items[i].FindControl("txt_CurrentQty2");
            TextBox txt_CurrentQty3 = (TextBox)grdProd.Items[i].FindControl("txt_CurrentQty3");
            TextBox txt_CurrentQty4 = (TextBox)grdProd.Items[i].FindControl("txt_CurrentQty4");
            TextBox txt_CurrentQty5 = (TextBox)grdProd.Items[i].FindControl("txt_CurrentQty5");
            TextBox txt_CurrentQty6 = (TextBox)grdProd.Items[i].FindControl("txt_CurrentQty6");
            TextBox txt_CurrentQty7 = (TextBox)grdProd.Items[i].FindControl("txt_CurrentQty7");
            TextBox txt_CurrentQty8 = (TextBox)grdProd.Items[i].FindControl("txt_CurrentQty8");
            TextBox txt_CurrentQty9 = (TextBox)grdProd.Items[i].FindControl("txt_CurrentQty9");
            TextBox txt_CurrentQty10 = (TextBox)grdProd.Items[i].FindControl("txt_CurrentQty10");
            TextBox txt_CurrentQty11 = (TextBox)grdProd.Items[i].FindControl("txt_CurrentQty11");
            TextBox txt_CurrentQty12 = (TextBox)grdProd.Items[i].FindControl("txt_CurrentQty12");
            TextBox txt_CurrentQty13 = (TextBox)grdProd.Items[i].FindControl("txt_CurrentQty13");
            TextBox txt_CurrentQty14 = (TextBox)grdProd.Items[i].FindControl("txt_CurrentQty14");
            TextBox txt_CurrentQty15 = (TextBox)grdProd.Items[i].FindControl("txt_CurrentQty15");
            CheckBox chkselect = (CheckBox)grdProd.Items[i].FindControl("chkselect");
            int tot_qty = 0;
            if (txt_CurrentQty1.Text != "0" || txt_CurrentQty2.Text != "0" || txt_CurrentQty3.Text != "0" || txt_CurrentQty4.Text != "0" || txt_CurrentQty5.Text != "0" || txt_CurrentQty6.Text != "0" || txt_CurrentQty7.Text != "0" || txt_CurrentQty8.Text != "0" || txt_CurrentQty9.Text != "0" || txt_CurrentQty10.Text != "0" || txt_CurrentQty11.Text != "0" || txt_CurrentQty12.Text != "0" || txt_CurrentQty13.Text != "0" || txt_CurrentQty14.Text != "0" || txt_CurrentQty15.Text != "0")
            {
                tot_qty = ((txt_CurrentQty1.Text == "") ? 0 : int.Parse(txt_CurrentQty1.Text)) + ((txt_CurrentQty2.Text == "") ? 0 : int.Parse(txt_CurrentQty2.Text)) + ((txt_CurrentQty3.Text == "") ? 0 : int.Parse(txt_CurrentQty3.Text)) + ((txt_CurrentQty4.Text == "") ? 0 : int.Parse(txt_CurrentQty4.Text)) + ((txt_CurrentQty5.Text == "") ? 0 : int.Parse(txt_CurrentQty5.Text)) + ((txt_CurrentQty6.Text == "") ? 0 : int.Parse(txt_CurrentQty6.Text)) + ((txt_CurrentQty7.Text == "") ? 0 : int.Parse(txt_CurrentQty7.Text)) + ((txt_CurrentQty8.Text == "") ? 0 : int.Parse(txt_CurrentQty8.Text)) + ((txt_CurrentQty9.Text == "") ? 0 : int.Parse(txt_CurrentQty9.Text)) + ((txt_CurrentQty10.Text == "") ? 0 : int.Parse(txt_CurrentQty10.Text)) + ((txt_CurrentQty11.Text == "") ? 0 : int.Parse(txt_CurrentQty11.Text)) + ((txt_CurrentQty12.Text == "") ? 0 : int.Parse(txt_CurrentQty12.Text)) + ((txt_CurrentQty13.Text == "") ? 0 : int.Parse(txt_CurrentQty13.Text)) + ((txt_CurrentQty14.Text == "") ? 0 : int.Parse(txt_CurrentQty14.Text)) + ((txt_CurrentQty15.Text == "") ? 0 : int.Parse(txt_CurrentQty15.Text));
                AllEDPQTY += lbledpno.Text + "*" + tot_qty + ",";
            }

        }

        return AllEDPQTY.TrimEnd(',');

    }

    public string Getgrd_ProductionAvgString(RadGrid grd_ProductionAvg)
    {
        string AllValues = string.Empty;
        for (int i = 0; i < grd_ProductionAvg.Items.Count; i++)
        {
            Label lblfabid = (Label)grd_ProductionAvg.Items[i].FindControl("lblfabid");
            Label lblprintid = (Label)grd_ProductionAvg.Items[i].FindControl("lblprintid");
            Label lblcolourid = (Label)grd_ProductionAvg.Items[i].FindControl("lblcolourid");
            Label lblqualityId = (Label)grd_ProductionAvg.Items[i].FindControl("lblqualityId");
            Label lblProcessFabric = (Label)grd_ProductionAvg.Items[i].FindControl("lblProcessFabric");
            Label lblcutuom = (Label)grd_ProductionAvg.Items[i].FindControl("lblcutuom");
            // TextBox txtPrdAvg = (TextBox)grd_ProductionAvg.Items[i].FindControl("txtPrdAvg");
            TextBox txtFinalAvg = (TextBox)grd_ProductionAvg.Items[i].FindControl("txtFinalAvg");
            TextBox txtWastage = (TextBox)grd_ProductionAvg.Items[i].FindControl("txtWastage");
            TextBox txt_cplWastage = (TextBox)grd_ProductionAvg.Items[i].FindControl("txt_cplWastage");
            Label lblpunitid = (Label)grd_ProductionAvg.Items[i].FindControl("lblpunitid");
            Label lblunitId = (Label)grd_ProductionAvg.Items[i].FindControl("lblunitId");


            float CalQty = ((float.Parse(txtFinalAvg.Text) * float.Parse(txtWastage.Text)) / 100) + ((float.Parse(txtFinalAvg.Text) * float.Parse(txt_cplWastage.Text)) / 100) + float.Parse(txtFinalAvg.Text);


            AllValues += lblfabid.Text + "*Fabric" + "|" + lblprintid.Text + "*Print" + "|" + lblcolourid.Text + "*Color" + "|" + lblqualityId.Text + "*Quality" + "|" + lblProcessFabric.Text + "*Process" + "|" + lblpunitid.Text + "*UOM" + "|" + Math.Round(CalQty, 2) + "*FAvg" + ",";

        }
        return AllValues.TrimEnd(',');
    }

    protected void btnFinalSave_Click(object sender, EventArgs e)
    {
        HCompcode.Value = Session["CookieConnection"].ToString();

        //    FinalSave();

        if (CheckAfterFFBlank(grd_ProductionAvg) == true)
        {
            string EDPQTy = GetStringEDPQty(gv_ProdHourEntry);
            string ProdAvg = Getgrd_ProductionAvgString(grd_ProductionAvg);
            BindGridFabreceiving(lblkeyNo.Text, "", HCompcode.Value, EDPQTy, ProdAvg);
            DataTable dt = new DataTable();

            dt = (DataTable)ViewState["GridOldData1"];

            if (dt.Rows.Count > 0)
            {
                ShowUserInfoModalPopUp.Show();
                ModalPopUpFabReceive.Show();
                return;
            }
            else
            {
                FinalSave();
            }

        }
        else
        {
            return;
        }
    }


    void CheckFabricIssue(RadGrid grdGrid, string ChallanNo, string PoProcessType, string Key_Number, string Compcode)
    {
        ViewState["add"] = "Add";
        ViewState["tobesave"] = "yes";

        //try
        //{
        //    string Condition = " and Edpno in (Select Edp_number from Export_Order_detail from Style = " + Request.QueryString["Styles"].ToString() + " and Key_number = ''" + Key_Number + "'') ";
        //    Condition = "";
        //    btnFinalSave.Visible = false;            
        //    DataTable dtedp = commanclass.GetEdpNo(Key_Number, Request.QueryString["Styles"].ToString());
        //    string paramforAcc = string.Empty;
        //    string paramforFab = string.Empty;
        //    string QuaryForAcc = string.Empty;
        //    string EDPQTy = string.Empty;
        //    string CurrEdpQty = string.Empty;
        //    string firststr = string.Empty;
        //    firststr += "     Select Edpno, Sum(s1+s2+s3+s4+s5+s6+s7+s8+s9+s10+s11+s12+s13+s14+s15) As Qty From Production ";
        //    firststr += "     Where keyno = ''" + Key_Number + "'' And PoProcessType = ''" + PoProcessType + "'' And Ch_ord_no <>  ''"
        //        + ChallanNo + "'' and Party= " + ddlJobber.SelectedValue + " " + Condition + " Group By EdpNo ";

        //    string SecondStr = string.Empty;
        //    SecondStr += "    Select Edpno, Sum(S1) As S1, Sum(S2) As S2,";
        //    SecondStr += "     Sum(S3) As S3, Sum(S4) As S4, Sum(S5) As S5, Sum(S6) As S6, Sum(S7) As S7, Sum(S8) ";
        //    SecondStr += "     As S8, Sum(S9) As S9, Sum(S10) As S10, Sum(S11) As S11, Sum(S12) As S12, Sum(S13)";
        //    SecondStr += "     As S13, Sum(S14) As S14, Sum(S15) As S15 From Production Where keyno =''" + lblkeyNo.Text + "''";
        //    SecondStr += "     And PoProcessType = ''" + PoProcessType + "'' And Ch_ord_no <> ''" + ChallanNo + "''  and Party= "
        //        + ddlJobber.SelectedValue + " " + Condition + "  Group By EdpNo  ";


        //    for (int i = 0; i < grdGrid.Items.Count; i++)
        //    {
        //        Label lbl_OrderNo = (Label)grdGrid.Items[i].FindControl("lbl_OrderNo");
        //        Label lbl_Style = (Label)grdGrid.Items[i].FindControl("lbl_Style");
        //        Label lbl_StyleID = (Label)grdGrid.Items[i].FindControl("lbl_StyleID");
        //        Label lbl_ColorID = (Label)grdGrid.Items[i].FindControl("lbl_ColorID");
        //        Label lbl_PrintID = (Label)grdGrid.Items[i].FindControl("lbl_PrintID");
        //        TextBox txt_CurrentQty1 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty1");
        //        TextBox txt_CurrentQty2 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty2");
        //        TextBox txt_CurrentQty3 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty3");
        //        TextBox txt_CurrentQty4 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty4");
        //        TextBox txt_CurrentQty5 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty5");
        //        TextBox txt_CurrentQty6 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty6");
        //        TextBox txt_CurrentQty7 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty7");
        //        TextBox txt_CurrentQty8 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty8");
        //        TextBox txt_CurrentQty9 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty9");
        //        TextBox txt_CurrentQty10 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty10");
        //        TextBox txt_CurrentQty11 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty11");
        //        TextBox txt_CurrentQty12 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty12");
        //        TextBox txt_CurrentQty13 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty13");
        //        TextBox txt_CurrentQty14 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty14");
        //        TextBox txt_CurrentQty15 = (TextBox)grdGrid.Items[i].FindControl("txt_CurrentQty15");
        //        Label lbl_EDPNO = (Label)grdGrid.Items[i].FindControl("lbledpno");

        //        if (txt_CurrentQty1.Text != "0" || txt_CurrentQty2.Text != "0" || txt_CurrentQty3.Text != "0" || txt_CurrentQty4.Text != "0" || txt_CurrentQty5.Text != "0" || txt_CurrentQty6.Text != "0" || txt_CurrentQty7.Text != "0" || txt_CurrentQty8.Text != "0" || txt_CurrentQty9.Text != "0" || txt_CurrentQty10.Text != "0" || txt_CurrentQty11.Text != "0" || txt_CurrentQty12.Text != "0" || txt_CurrentQty13.Text != "0" || txt_CurrentQty14.Text != "0" || txt_CurrentQty15.Text != "0")
        //        {
        //            QuaryForAcc += "";

        //            int tot_qty = 0;                    
        //            tot_qty = ((txt_CurrentQty1.Text == "") ? 0 : int.Parse(txt_CurrentQty1.Text)) + ((txt_CurrentQty2.Text == "") ? 0 : int.Parse(txt_CurrentQty2.Text)) + ((txt_CurrentQty3.Text == "") ? 0 : int.Parse(txt_CurrentQty3.Text)) + ((txt_CurrentQty4.Text == "") ? 0 : int.Parse(txt_CurrentQty4.Text)) + ((txt_CurrentQty5.Text == "") ? 0 : int.Parse(txt_CurrentQty5.Text)) + ((txt_CurrentQty6.Text == "") ? 0 : int.Parse(txt_CurrentQty6.Text)) + ((txt_CurrentQty7.Text == "") ? 0 : int.Parse(txt_CurrentQty7.Text)) + ((txt_CurrentQty8.Text == "") ? 0 : int.Parse(txt_CurrentQty8.Text)) + ((txt_CurrentQty9.Text == "") ? 0 : int.Parse(txt_CurrentQty9.Text)) + ((txt_CurrentQty10.Text == "") ? 0 : int.Parse(txt_CurrentQty10.Text)) + ((txt_CurrentQty11.Text == "") ? 0 : int.Parse(txt_CurrentQty11.Text)) + ((txt_CurrentQty12.Text == "") ? 0 : int.Parse(txt_CurrentQty12.Text)) + ((txt_CurrentQty13.Text == "") ? 0 : int.Parse(txt_CurrentQty13.Text)) + ((txt_CurrentQty14.Text == "") ? 0 : int.Parse(txt_CurrentQty14.Text)) + ((txt_CurrentQty15.Text == "") ? 0 : int.Parse(txt_CurrentQty15.Text));

        //            EDPQTy += " union all  Select ''" + lbl_EDPNO.Text + "'' As Edpno, " + tot_qty + " As Qty   ";
        //            if (CurrEdpQty == "")
        //            {
        //                CurrEdpQty += "  Select ''" + lbl_EDPNO.Text + "'' As Edpno, " + tot_qty + " As Qty     ";
        //            }
        //            else
        //            {
        //                CurrEdpQty += " union all  Select ''" + lbl_EDPNO.Text + "'' As Edpno, " + tot_qty + " As Qty     ";
        //            }
        //            QuaryForAcc += " Union All Select ''" + lbl_EDPNO.Text + "'' As Edpno," + ((txt_CurrentQty1.Text == "") ? 0 : int.Parse(txt_CurrentQty1.Text)) + " S1," + ((txt_CurrentQty2.Text == "") ? 0 : int.Parse(txt_CurrentQty2.Text)) + " S2 ," + ((txt_CurrentQty3.Text == "") ? 0 : int.Parse(txt_CurrentQty3.Text)) + " S3," + ((txt_CurrentQty4.Text == "") ? 0 : int.Parse(txt_CurrentQty4.Text)) + " S4," + ((txt_CurrentQty5.Text == "") ? 0 : int.Parse(txt_CurrentQty5.Text)) + " S5," + ((txt_CurrentQty6.Text == "") ? 0 : int.Parse(txt_CurrentQty6.Text)) + " S6," + ((txt_CurrentQty7.Text == "") ? 0 : int.Parse(txt_CurrentQty7.Text)) + " S7," + ((txt_CurrentQty8.Text == "") ? 0 : int.Parse(txt_CurrentQty8.Text)) + " S8," + ((txt_CurrentQty9.Text == "") ? 0 : int.Parse(txt_CurrentQty9.Text)) + " S9," + ((txt_CurrentQty10.Text == "") ? 0 : int.Parse(txt_CurrentQty10.Text)) + " S10," + ((txt_CurrentQty11.Text == "") ? 0 : int.Parse(txt_CurrentQty11.Text)) + " S11," + ((txt_CurrentQty12.Text == "") ? 0 : int.Parse(txt_CurrentQty12.Text)) + " S12 ," + txt_CurrentQty13.Text + " S13," + ((txt_CurrentQty13.Text == "") ? 0 : int.Parse(txt_CurrentQty13.Text)) + " S14 ," + ((txt_CurrentQty15.Text == "") ? 0 : int.Parse(txt_CurrentQty15.Text)) + " S15     ";
        //        }
        //    }



        //    paramforAcc = firststr + EDPQTy;
        //    BindFabricIssue(Key_Number, Compcode, dtedp.Rows[0]["Edp_number"].ToString(), paramforAcc, (SecondStr + QuaryForAcc), CurrEdpQty, ChallanNo);
        //    ShowUserInfoModalPopUp2.Show();
        //}
        //catch { }
    }

    //bool CheckGridIfBlank()
    //{
    //    bool flag = false;
    //    if (Session.Count == 0)
    //    {
    //        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Session Expired!Please Re-Login To continue');", true);
    //        return false;
    //    }

    //    for (int i = 0; i < gv_ProdHourEntry.Items.Count; i++)
    //    {

    //        TextBox txt_CurrentQty1 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty1");
    //        TextBox txt_CurrentQty2 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty2");
    //        TextBox txt_CurrentQty3 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty3");
    //        TextBox txt_CurrentQty4 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty4");
    //        TextBox txt_CurrentQty5 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty5");
    //        TextBox txt_CurrentQty6 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty6");
    //        TextBox txt_CurrentQty7 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty7");
    //        TextBox txt_CurrentQty8 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty8");
    //        TextBox txt_CurrentQty9 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty9");
    //        TextBox txt_CurrentQty10 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty10");
    //        TextBox txt_CurrentQty11 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty11");
    //        TextBox txt_CurrentQty12 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty12");
    //        TextBox txt_CurrentQty13 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty13");
    //        TextBox txt_CurrentQty14 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty14");
    //        TextBox txt_CurrentQty15 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty15");
    //        int tot_qty = 0;
    //        tot_qty = int.Parse(txt_CurrentQty1.Text) + int.Parse(txt_CurrentQty2.Text) + int.Parse(txt_CurrentQty3.Text) + int.Parse(txt_CurrentQty4.Text) + int.Parse(txt_CurrentQty5.Text) + int.Parse(txt_CurrentQty6.Text) + int.Parse(txt_CurrentQty7.Text) + int.Parse(txt_CurrentQty8.Text) + int.Parse(txt_CurrentQty9.Text) + int.Parse(txt_CurrentQty10.Text) + int.Parse(txt_CurrentQty11.Text) + int.Parse(txt_CurrentQty12.Text) + int.Parse(txt_CurrentQty13.Text) + int.Parse(txt_CurrentQty14.Text) + int.Parse(txt_CurrentQty15.Text);

    //        if (txt_CurrentQty1.Text != "0" || txt_CurrentQty2.Text != "0" || txt_CurrentQty3.Text != "0" || txt_CurrentQty4.Text != "0" || txt_CurrentQty5.Text != "0" || txt_CurrentQty6.Text != "0" || txt_CurrentQty7.Text != "0" || txt_CurrentQty8.Text != "0" || txt_CurrentQty9.Text != "0" || txt_CurrentQty10.Text != "0" || txt_CurrentQty11.Text != "0" || txt_CurrentQty12.Text != "0" || txt_CurrentQty13.Text != "0" || txt_CurrentQty14.Text != "0" || txt_CurrentQty15.Text != "0")
    //        {
    //            flag = true;

    //        }

    //    }
    //    if (flag == false)
    //    {
    //        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Order Can Not Be Saved,Current Qty must be greater than zero');", true);
    //        return false;
    //    }
    //    else
    //    {
    //        return flag;
    //    }
    //}
    #endregion
    #region GridEvents
    protected void gv_ProdHourEntry_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        try
        {
            if (e.Item is GridDataItem)
            {
                int i = e.Item.ItemIndex;
                TextBox txt_CurrentQty1 = ((TextBox)e.Item.FindControl("txt_CurrentQty1"));
                TextBox txt_CurrentQty2 = ((TextBox)e.Item.FindControl("txt_CurrentQty2"));
                TextBox txt_CurrentQty3 = ((TextBox)e.Item.FindControl("txt_CurrentQty3"));
                TextBox txt_CurrentQty4 = ((TextBox)e.Item.FindControl("txt_CurrentQty4"));
                TextBox txt_CurrentQty5 = ((TextBox)e.Item.FindControl("txt_CurrentQty5"));
                TextBox txt_CurrentQty6 = ((TextBox)e.Item.FindControl("txt_CurrentQty6"));
                TextBox txt_CurrentQty7 = ((TextBox)e.Item.FindControl("txt_CurrentQty7"));
                TextBox txt_CurrentQty8 = ((TextBox)e.Item.FindControl("txt_CurrentQty8"));
                TextBox txt_CurrentQty9 = ((TextBox)e.Item.FindControl("txt_CurrentQty9"));
                TextBox txt_CurrentQty10 = ((TextBox)e.Item.FindControl("txt_CurrentQty10"));
                TextBox txt_CurrentQty11 = ((TextBox)e.Item.FindControl("txt_CurrentQty11"));
                TextBox txt_CurrentQty12 = ((TextBox)e.Item.FindControl("txt_CurrentQty12"));
                TextBox txt_CurrentQty13 = ((TextBox)e.Item.FindControl("txt_CurrentQty13"));
                TextBox txt_CurrentQty14 = ((TextBox)e.Item.FindControl("txt_CurrentQty14"));
                TextBox txt_CurrentQty15 = ((TextBox)e.Item.FindControl("txt_CurrentQty15"));

                Label lbl_S1 = ((Label)e.Item.FindControl("lbl_S1"));
                Label lbl_S2 = ((Label)e.Item.FindControl("lbl_S2"));
                Label lbl_S3 = ((Label)e.Item.FindControl("lbl_S3"));
                Label lbl_S4 = ((Label)e.Item.FindControl("lbl_S4"));
                Label lbl_S5 = ((Label)e.Item.FindControl("lbl_S5"));
                Label lbl_S6 = ((Label)e.Item.FindControl("lbl_S6"));
                Label lbl_S7 = ((Label)e.Item.FindControl("lbl_S7"));
                Label lbl_S8 = ((Label)e.Item.FindControl("lbl_S8"));
                Label lbl_S9 = ((Label)e.Item.FindControl("lbl_S9"));
                Label lbl_S10 = ((Label)e.Item.FindControl("lbl_S10"));
                Label lbl_S11 = ((Label)e.Item.FindControl("lbl_S11"));
                Label lbl_S12 = ((Label)e.Item.FindControl("lbl_S12"));
                Label lbl_S13 = ((Label)e.Item.FindControl("lbl_S13"));
                Label lbl_S14 = ((Label)e.Item.FindControl("lbl_S14"));
                Label lbl_S15 = ((Label)e.Item.FindControl("lbl_S15"));


                Label lbl_BalCurrent = ((Label)e.Item.FindControl("lbl_BalCurrent"));
                lbl_BalCurrent.Text = (Convert.ToInt32(txt_CurrentQty1.Text) + Convert.ToInt32(txt_CurrentQty2.Text) + Convert.ToInt32(txt_CurrentQty3.Text) + Convert.ToInt32(txt_CurrentQty4.Text) + Convert.ToInt32(txt_CurrentQty5.Text) + Convert.ToInt32(txt_CurrentQty6.Text) + Convert.ToInt32(txt_CurrentQty7.Text) + Convert.ToInt32(txt_CurrentQty8.Text) + Convert.ToInt32(txt_CurrentQty9.Text) + Convert.ToInt32(txt_CurrentQty10.Text) + Convert.ToInt32(txt_CurrentQty11.Text) + Convert.ToInt32(txt_CurrentQty12.Text) + Convert.ToInt32(txt_CurrentQty13.Text) + Convert.ToInt32(txt_CurrentQty14.Text) + Convert.ToInt32(txt_CurrentQty15.Text)).ToString();
                Label lbl_BalTotal = ((Label)e.Item.FindControl("lbl_BalTotal"));
                lbl_BalTotal.Text = (Convert.ToInt32(lbl_S1.Text) + Convert.ToInt32(lbl_S2.Text) + Convert.ToInt32(lbl_S3.Text) + Convert.ToInt32(lbl_S4.Text) + Convert.ToInt32(lbl_S5.Text) + Convert.ToInt32(lbl_S6.Text) + Convert.ToInt32(lbl_S7.Text) + Convert.ToInt32(lbl_S8.Text) + Convert.ToInt32(lbl_S9.Text) + Convert.ToInt32(lbl_S10.Text) + Convert.ToInt32(lbl_S11.Text) + Convert.ToInt32(lbl_S12.Text) + Convert.ToInt32(lbl_S13.Text) + Convert.ToInt32(lbl_S14.Text) + Convert.ToInt32(lbl_S15.Text)).ToString();

                if (txt_CurrentQty1.Text != "0")
                    txt_CurrentQty1.CssClass = "textbox2";
                else
                    txt_CurrentQty1.CssClass = "textbox";

                if (txt_CurrentQty2.Text != "0")
                    txt_CurrentQty2.CssClass = "textbox2";
                else
                    txt_CurrentQty2.CssClass = "textbox";

                if (txt_CurrentQty3.Text != "0")
                    txt_CurrentQty3.CssClass = "textbox2";
                else
                    txt_CurrentQty3.CssClass = "textbox";

                if (txt_CurrentQty4.Text != "0")
                    txt_CurrentQty4.CssClass = "textbox2";
                else
                    txt_CurrentQty4.CssClass = "textbox";

                if (txt_CurrentQty5.Text != "0")
                    txt_CurrentQty5.CssClass = "textbox2";
                else
                    txt_CurrentQty5.CssClass = "textbox";

                if (txt_CurrentQty6.Text != "0")
                    txt_CurrentQty6.CssClass = "textbox2";
                else
                    txt_CurrentQty6.CssClass = "textbox";

                if (txt_CurrentQty7.Text != "0")
                    txt_CurrentQty7.CssClass = "textbox2";
                else
                    txt_CurrentQty7.CssClass = "textbox";

                if (txt_CurrentQty8.Text != "0")
                    txt_CurrentQty8.CssClass = "textbox2";
                else
                    txt_CurrentQty8.CssClass = "textbox";

                if (txt_CurrentQty9.Text != "0")
                    txt_CurrentQty9.CssClass = "textbox2";
                else
                    txt_CurrentQty9.CssClass = "textbox";

                if (txt_CurrentQty10.Text != "0")
                    txt_CurrentQty10.CssClass = "textbox2";
                else
                    txt_CurrentQty10.CssClass = "textbox";

                if (txt_CurrentQty11.Text != "0")
                    txt_CurrentQty11.CssClass = "textbox2";
                else
                    txt_CurrentQty11.CssClass = "textbox";

                if (txt_CurrentQty12.Text != "0")
                    txt_CurrentQty12.CssClass = "textbox2";
                else
                    txt_CurrentQty12.CssClass = "textbox";

                if (txt_CurrentQty13.Text != "0")
                    txt_CurrentQty13.CssClass = "textbox2";
                else
                    txt_CurrentQty13.CssClass = "textbox";

                if (txt_CurrentQty14.Text != "0")
                    txt_CurrentQty14.CssClass = "textbox2";
                else
                    txt_CurrentQty14.CssClass = "textbox";

                if (txt_CurrentQty15.Text != "0")
                    txt_CurrentQty15.CssClass = "textbox2";
                else
                    txt_CurrentQty15.CssClass = "textbox";

            }

        }
        catch
        {
        }
    }
    protected void gv_ProdHourEntry_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem itemS = (GridDataItem)e.Item;

            TextBox txt_CurrentQty1 = (TextBox)itemS.FindControl("txt_CurrentQty1");
            txt_CurrentQty1.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "',1)");

            TextBox txt_CurrentQty2 = (TextBox)itemS.FindControl("txt_CurrentQty2");
            txt_CurrentQty2.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "','2')");

            TextBox txt_CurrentQty3 = (TextBox)itemS.FindControl("txt_CurrentQty3");
            txt_CurrentQty3.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "','3')");

            TextBox txt_CurrentQty4 = (TextBox)itemS.FindControl("txt_CurrentQty4");
            txt_CurrentQty4.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "','4')");

            TextBox txt_CurrentQty5 = (TextBox)itemS.FindControl("txt_CurrentQty5");
            txt_CurrentQty5.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "','5')");

            TextBox txt_CurrentQty6 = (TextBox)itemS.FindControl("txt_CurrentQty6");
            txt_CurrentQty6.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "','6')");

            TextBox txt_CurrentQty7 = (TextBox)itemS.FindControl("txt_CurrentQty7");
            txt_CurrentQty7.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "','7')");

            TextBox txt_CurrentQty8 = (TextBox)itemS.FindControl("txt_CurrentQty8");
            txt_CurrentQty8.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "','8')");

            TextBox txt_CurrentQty9 = (TextBox)itemS.FindControl("txt_CurrentQty9");
            txt_CurrentQty9.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "','9')");

            TextBox txt_CurrentQty10 = (TextBox)itemS.FindControl("txt_CurrentQty10");
            txt_CurrentQty10.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "','10')");

            TextBox txt_CurrentQty11 = (TextBox)itemS.FindControl("txt_CurrentQty11");
            txt_CurrentQty11.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "','11')");

            TextBox txt_CurrentQty12 = (TextBox)itemS.FindControl("txt_CurrentQty12");
            txt_CurrentQty12.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "','12')");

            TextBox txt_CurrentQty13 = (TextBox)itemS.FindControl("txt_CurrentQty13");
            txt_CurrentQty13.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "','13')");

            TextBox txt_CurrentQty14 = (TextBox)itemS.FindControl("txt_CurrentQty14");
            txt_CurrentQty14.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "','14')");

            TextBox txt_CurrentQty15 = (TextBox)itemS.FindControl("txt_CurrentQty15");
            txt_CurrentQty15.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "','15')");
            CheckBox chkselect = (CheckBox)itemS.FindControl("chkselect");
            chkselect.Attributes.Add("onchange", "check('" + itemS.ItemIndex + "')");
        }
    }
    protected void gvGridLineWise_ItemDataBound(object sender, GridItemEventArgs e)
    {
        try
        {
            if (e.Item is GridDataItem)
            {
                int i = e.Item.ItemIndex;
                TextBox txt_CurrentQty1 = ((TextBox)e.Item.FindControl("txt_CurrentQty1"));
                TextBox txt_CurrentQty2 = ((TextBox)e.Item.FindControl("txt_CurrentQty2"));
                TextBox txt_CurrentQty3 = ((TextBox)e.Item.FindControl("txt_CurrentQty3"));
                TextBox txt_CurrentQty4 = ((TextBox)e.Item.FindControl("txt_CurrentQty4"));
                TextBox txt_CurrentQty5 = ((TextBox)e.Item.FindControl("txt_CurrentQty5"));
                TextBox txt_CurrentQty6 = ((TextBox)e.Item.FindControl("txt_CurrentQty6"));
                TextBox txt_CurrentQty7 = ((TextBox)e.Item.FindControl("txt_CurrentQty7"));
                TextBox txt_CurrentQty8 = ((TextBox)e.Item.FindControl("txt_CurrentQty8"));
                TextBox txt_CurrentQty9 = ((TextBox)e.Item.FindControl("txt_CurrentQty9"));
                TextBox txt_CurrentQty10 = ((TextBox)e.Item.FindControl("txt_CurrentQty10"));
                TextBox txt_CurrentQty11 = ((TextBox)e.Item.FindControl("txt_CurrentQty11"));
                TextBox txt_CurrentQty12 = ((TextBox)e.Item.FindControl("txt_CurrentQty12"));
                TextBox txt_CurrentQty13 = ((TextBox)e.Item.FindControl("txt_CurrentQty13"));
                TextBox txt_CurrentQty14 = ((TextBox)e.Item.FindControl("txt_CurrentQty14"));
                TextBox txt_CurrentQty15 = ((TextBox)e.Item.FindControl("txt_CurrentQty15"));

                Label lbl_S1 = ((Label)e.Item.FindControl("lbl_S1"));
                Label lbl_S2 = ((Label)e.Item.FindControl("lbl_S2"));
                Label lbl_S3 = ((Label)e.Item.FindControl("lbl_S3"));
                Label lbl_S4 = ((Label)e.Item.FindControl("lbl_S4"));
                Label lbl_S5 = ((Label)e.Item.FindControl("lbl_S5"));
                Label lbl_S6 = ((Label)e.Item.FindControl("lbl_S6"));
                Label lbl_S7 = ((Label)e.Item.FindControl("lbl_S7"));
                Label lbl_S8 = ((Label)e.Item.FindControl("lbl_S8"));
                Label lbl_S9 = ((Label)e.Item.FindControl("lbl_S9"));
                Label lbl_S10 = ((Label)e.Item.FindControl("lbl_S10"));
                Label lbl_S11 = ((Label)e.Item.FindControl("lbl_S11"));
                Label lbl_S12 = ((Label)e.Item.FindControl("lbl_S12"));
                Label lbl_S13 = ((Label)e.Item.FindControl("lbl_S13"));
                Label lbl_S14 = ((Label)e.Item.FindControl("lbl_S14"));
                Label lbl_S15 = ((Label)e.Item.FindControl("lbl_S15"));


                Label lbl_BalCurrent = ((Label)e.Item.FindControl("lbl_BalCurrent"));
                lbl_BalCurrent.Text = (Convert.ToInt32(txt_CurrentQty1.Text) + Convert.ToInt32(txt_CurrentQty2.Text) + Convert.ToInt32(txt_CurrentQty3.Text) + Convert.ToInt32(txt_CurrentQty4.Text) + Convert.ToInt32(txt_CurrentQty5.Text) + Convert.ToInt32(txt_CurrentQty6.Text) + Convert.ToInt32(txt_CurrentQty7.Text) + Convert.ToInt32(txt_CurrentQty8.Text) + Convert.ToInt32(txt_CurrentQty9.Text) + Convert.ToInt32(txt_CurrentQty10.Text) + Convert.ToInt32(txt_CurrentQty11.Text) + Convert.ToInt32(txt_CurrentQty12.Text) + Convert.ToInt32(txt_CurrentQty13.Text) + Convert.ToInt32(txt_CurrentQty14.Text) + Convert.ToInt32(txt_CurrentQty15.Text)).ToString();
                Label lbl_BalTotal = ((Label)e.Item.FindControl("lbl_BalTotal"));
                lbl_BalTotal.Text = (Convert.ToInt32(lbl_S1.Text) + Convert.ToInt32(lbl_S2.Text) + Convert.ToInt32(lbl_S3.Text) + Convert.ToInt32(lbl_S4.Text) + Convert.ToInt32(lbl_S5.Text) + Convert.ToInt32(lbl_S6.Text) + Convert.ToInt32(lbl_S7.Text) + Convert.ToInt32(lbl_S8.Text) + Convert.ToInt32(lbl_S9.Text) + Convert.ToInt32(lbl_S10.Text) + Convert.ToInt32(lbl_S11.Text) + Convert.ToInt32(lbl_S12.Text) + Convert.ToInt32(lbl_S13.Text) + Convert.ToInt32(lbl_S14.Text) + Convert.ToInt32(lbl_S15.Text)).ToString();

                if (txt_CurrentQty1.Text != "0")
                    txt_CurrentQty1.CssClass = "textbox2";
                else
                    txt_CurrentQty1.CssClass = "textbox";

                if (txt_CurrentQty2.Text != "0")
                    txt_CurrentQty2.CssClass = "textbox2";
                else
                    txt_CurrentQty2.CssClass = "textbox";

                if (txt_CurrentQty3.Text != "0")
                    txt_CurrentQty3.CssClass = "textbox2";
                else
                    txt_CurrentQty3.CssClass = "textbox";

                if (txt_CurrentQty4.Text != "0")
                    txt_CurrentQty4.CssClass = "textbox2";
                else
                    txt_CurrentQty4.CssClass = "textbox";

                if (txt_CurrentQty5.Text != "0")
                    txt_CurrentQty5.CssClass = "textbox2";
                else
                    txt_CurrentQty5.CssClass = "textbox";

                if (txt_CurrentQty6.Text != "0")
                    txt_CurrentQty6.CssClass = "textbox2";
                else
                    txt_CurrentQty6.CssClass = "textbox";

                if (txt_CurrentQty7.Text != "0")
                    txt_CurrentQty7.CssClass = "textbox2";
                else
                    txt_CurrentQty7.CssClass = "textbox";

                if (txt_CurrentQty8.Text != "0")
                    txt_CurrentQty8.CssClass = "textbox2";
                else
                    txt_CurrentQty8.CssClass = "textbox";

                if (txt_CurrentQty9.Text != "0")
                    txt_CurrentQty9.CssClass = "textbox2";
                else
                    txt_CurrentQty9.CssClass = "textbox";

                if (txt_CurrentQty10.Text != "0")
                    txt_CurrentQty10.CssClass = "textbox2";
                else
                    txt_CurrentQty10.CssClass = "textbox";

                if (txt_CurrentQty11.Text != "0")
                    txt_CurrentQty11.CssClass = "textbox2";
                else
                    txt_CurrentQty11.CssClass = "textbox";

                if (txt_CurrentQty12.Text != "0")
                    txt_CurrentQty12.CssClass = "textbox2";
                else
                    txt_CurrentQty12.CssClass = "textbox";

                if (txt_CurrentQty13.Text != "0")
                    txt_CurrentQty13.CssClass = "textbox2";
                else
                    txt_CurrentQty13.CssClass = "textbox";

                if (txt_CurrentQty14.Text != "0")
                    txt_CurrentQty14.CssClass = "textbox2";
                else
                    txt_CurrentQty14.CssClass = "textbox";

                if (txt_CurrentQty15.Text != "0")
                    txt_CurrentQty15.CssClass = "textbox2";
                else
                    txt_CurrentQty15.CssClass = "textbox";

            }

        }
        catch
        {
        }
    }

    protected void gvGridLineWise_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem itemS = (GridDataItem)e.Item;

            TextBox txt_CurrentQty1 = (TextBox)itemS.FindControl("txt_CurrentQty1");
            txt_CurrentQty1.Attributes.Add("onblur", "ValidationLine('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty2 = (TextBox)itemS.FindControl("txt_CurrentQty2");
            txt_CurrentQty2.Attributes.Add("onblur", "ValidationLine('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty3 = (TextBox)itemS.FindControl("txt_CurrentQty3");
            txt_CurrentQty3.Attributes.Add("onblur", "ValidationLine('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty4 = (TextBox)itemS.FindControl("txt_CurrentQty4");
            txt_CurrentQty4.Attributes.Add("onblur", "ValidationLine('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty5 = (TextBox)itemS.FindControl("txt_CurrentQty5");
            txt_CurrentQty5.Attributes.Add("onblur", "ValidationLine('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty6 = (TextBox)itemS.FindControl("txt_CurrentQty6");
            txt_CurrentQty6.Attributes.Add("onblur", "Validation('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty7 = (TextBox)itemS.FindControl("txt_CurrentQty7");
            txt_CurrentQty7.Attributes.Add("onblur", "ValidationLine('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty8 = (TextBox)itemS.FindControl("txt_CurrentQty8");
            txt_CurrentQty8.Attributes.Add("onblur", "ValidationLine('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty9 = (TextBox)itemS.FindControl("txt_CurrentQty9");
            txt_CurrentQty9.Attributes.Add("onblur", "ValidationLine('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty10 = (TextBox)itemS.FindControl("txt_CurrentQty10");
            txt_CurrentQty10.Attributes.Add("onblur", "ValidationLine('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty11 = (TextBox)itemS.FindControl("txt_CurrentQty11");
            txt_CurrentQty11.Attributes.Add("onblur", "ValidationLine('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty12 = (TextBox)itemS.FindControl("txt_CurrentQty12");
            txt_CurrentQty12.Attributes.Add("onblur", "ValidationLine('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty13 = (TextBox)itemS.FindControl("txt_CurrentQty13");
            txt_CurrentQty13.Attributes.Add("onblur", "ValidationLine('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty14 = (TextBox)itemS.FindControl("txt_CurrentQty14");
            txt_CurrentQty14.Attributes.Add("onblur", "ValidationLine('" + itemS.ItemIndex + "')");

            TextBox txt_CurrentQty15 = (TextBox)itemS.FindControl("txt_CurrentQty15");
            txt_CurrentQty15.Attributes.Add("onblur", "ValidationLine('" + itemS.ItemIndex + "')");
            CheckBox chkselect = (CheckBox)itemS.FindControl("chkselect");
            chkselect.Attributes.Add("onchange", "checkLine('" + itemS.ItemIndex + "')");
        }
    }
    protected void grd_ProductionAvg_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem itemS = (GridDataItem)e.Item;

            TextBox txtFinalAvg = (TextBox)itemS.FindControl("txtFinalAvg");
            TextBox txtWastage = (TextBox)itemS.FindControl("txtWastage");
            TextBox txt_cplWastage = (TextBox)itemS.FindControl("txt_cplWastage");
            txtFinalAvg.Attributes.Add("onblur", "checkFinalAvg('" + itemS.ItemIndex + "')");
            txt_cplWastage.Attributes.Add("onblur", "CheckCPLLayerZero('" + itemS.ItemIndex + "')");
            txtWastage.Attributes.Add("onblur", "CheckCPLLayerZero('" + itemS.ItemIndex + "')");

        }
    }
    protected void grd_FabricIssue_ItemDataBound(object sender, GridItemEventArgs e)
    {
        try
        {
            if (e.Item is GridDataItem)
            {
                Label lblFabAIssued = (Label)e.Item.FindControl("lblFabAIssued");               //Fabric Already Issued
                Label lblFabricToBeIsuse = (Label)e.Item.FindControl("lblFabricToBeIsuse");     //Fabric To be Issue As Per Cut Quantity.
                if (lblFabricToBeIsuse.Text == "")
                    lblFabricToBeIsuse.Text = "0";
                if (lblFabAIssued.Text == "")
                    lblFabAIssued.Text = "0";
                int FabAlIsssued = 0;
                int FabricToBeIssue = 0;
                FabAlIsssued = (Convert.ToInt32(lblFabAIssued.Text));
                FabricToBeIssue = Convert.ToInt32(lblFabricToBeIsuse.Text);
                Label lblBalFabric = (Label)e.Item.FindControl("lblBalFabric");
                if (FabAlIsssued - FabricToBeIssue >= 0)
                {
                    lblBalFabric.ForeColor = System.Drawing.Color.Green;
                }
                else if (FabAlIsssued - FabricToBeIssue < 0)
                {

                    lblBalFabric.ForeColor = System.Drawing.Color.Red;
                    lblBalFabric.Text = lblBalFabric.Text.Replace("-", "");

                }
                float qty = 0;
                qty = float.Parse(lblFabricToBeIsuse.Text);
                float result = 0;
                result = (qty - ((qty * 1) / 100));
                if (ViewState["add"] != "not")
                {
                    if (FabAlIsssued >= result)
                    {
                        ViewState["add"] = "Add";
                        ViewState["tobesave"] = "yes";
                    }
                    //if (FabAlIsssued - FabricToBeIssue >= 0)
                    //{
                    //    ViewState["add"] = "Add";
                    //    ViewState["tobesave"] = "yes";
                    //}
                    //else if (result - FabricToBeIssue >= 0)
                    //{
                    //    ViewState["add"] = "Add";
                    //    ViewState["tobesave"] = "yes";
                    //}
                    else
                    {
                        ViewState["add"] = "not";
                    }
                }
            }
        }
        catch { }
    }
    protected void grd_FabricIssue_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    { }
    #endregion
    protected void btn_Save_Click(object sender, EventArgs e)
    {
        Insert();
    }

    public int UpdateFinalMinAvg(string StyleFabId)
    {
        string str = string.Empty;
        decimal final_Avg = 0;
        str = "sp_GetFinalMinAvg '" + StyleFabId + "'";
        DataTable dt = new DataTable();

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
        {
            final_Avg = Convert.ToDecimal(dt.Rows[0]["Final_Avg"].ToString());
            string str2 = string.Empty;
            str2 = "update style_fabric set Final_Avg =" + final_Avg + " where  id=" + StyleFabId + "";
            flagMinAvg = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str2);
        }
        return flagMinAvg;
    }

    protected void grd_ProductionAvg_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            DropDownList ddl = (DropDownList)e.Item.FindControl("ddl_CutUom");
            Label lblcutuom = (Label)e.Item.FindControl("lblcutuom");
            ddl.SelectedValue = lblcutuom.Text;
            DropDownList ddl_CutPalla = (DropDownList)e.Item.FindControl("ddl_Palla");
            Label lblEndPalla = (Label)e.Item.FindControl("lblEndPalla");
            ddl_CutPalla.SelectedValue = ((lblEndPalla.Text == "") ? "0" : "1");

            Label CPL_Loss = (Label)e.Item.FindControl("CPL_Loss");
            TextBox txt_cplWastage = (TextBox)e.Item.FindControl("txt_cplWastage");

            if (CPL_Loss.Text != "0" && CPL_Loss.Text == "")
            {
                txt_cplWastage.Text = CPL_Loss.Text;
                txt_cplWastage.Enabled = false;
            }

            Label lbl_CPLReq = (Label)e.Item.FindControl("lbl_CPLReq");
            DropDownList ddl_Remark = (DropDownList)e.Item.FindControl("ddl_Remark");
            ddl_Remark.DataSource = FillCPLRemarks(lbl_CPLReq.Text);
            ddl_Remark.DataTextField = "Remark";
            ddl_Remark.DataValueField = "CplReq";
            ddl_Remark.DataBind();

            string str = string.Empty;
        }
    }

    public DataTable FillCPLRemarks(string CplReq)
    {
        DataTable dt = new DataTable();
        string str = "Select '' Remark,'' CplReq Union ";
        str += "Select Remark,CplReq from tbl_ProductionRemark where  CplReq = '' ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }


    public void BindGridAfterPP(string compcode, string key_number, string OrderName)
    {
        SqlParameter[] param = new SqlParameter[3];
        param[0] = new SqlParameter("@CompCode", SqlDbType.VarChar);
        param[0].Value = compcode;
        param[1] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
        param[1].Value = key_number;
        param[2] = new SqlParameter("@Order_name", SqlDbType.VarChar);
        param[2].Value = OrderName;
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ProductionAvgRec", param).Tables[0];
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
    public void BindFabricIssue(string key_number, string compcode, string edp_number, string param2Acc, string param3acc, string strCurrent, string ChallanNo)
    {
        try
        {
            string StyleID = Request.QueryString["Styles"].ToString();
            DataTable dtacc = new DataTable();
            string str = string.Empty;
            str = "Sp_Cutting_Avg_Check_Accessory_new1 '" + key_number + "','" + compcode + "' ,'" + edp_number + "','" + param2Acc + "' ,'" + param3acc + "','" + ChallanNo + "' ," + ddlJobber.SelectedValue + "," + StyleID;
            dtacc = SqlConnect.ExecuteData(str).Tables[0];
            //dtacc = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            string strfab = string.Empty;

            strfab = " Sp_Cutting_Avg_Check_new1 '" + key_number + "','" + compcode + "' ,'" + edp_number + "','" + param2Acc + "' ,'" + strCurrent + "','" + ChallanNo + "' ," + ddlJobber.SelectedValue + "," + StyleID;
            DataTable dtfab = new DataTable();
            dtfab = SqlConnect.ExecuteData(strfab).Tables[0];
            //dtfab = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strfab).Tables[0];
            if (dtacc.Rows.Count > 0)
            { }
            dtacc.Merge(dtfab);
            grd_FabricIssue.DataSource = dtacc;
            grd_FabricIssue.DataBind();
        }
        catch { }
    }


    protected void btnQuit_Click(object sender, EventArgs e)
    {
        ShowUserInfoModalPopUp.Hide();
        ShowUserInfoModalPopUp2.Hide();

        //string ch_ord_no = string.Empty;
        //if (lblMode.Text == "Add Mode")
        //    ch_ord_no = lblchallanno.Text;
        //else
        //    ch_ord_no = ddl_OrderNo.SelectedValue;
        //string url = "../../../../ExportOrder/Entry/CAD/CAD.aspx?key_number=" + lblkeyNo.Text + "&ch_Ord_no="+ch_ord_no+"&Style="+lblStyle.Text+"";
        //string s = "window.open('" + url + "', 'AttachWindow', 'width=900,height=1000,left=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
        //Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        if (lblMode.Text == "Add Mode")
            ScriptManager.RegisterStartupScript(this, this.GetType(), "tmp", "<script type='text/javascript'>parent.ajaxwinprodrec.close();</script>", false);
        else
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Close_Window", "self.close();", true);
    }

    void GenerateChallanNo(string compcode, string date, string keyNo, string processType)
    {
        date = lbl_Date.Text;
        string str = string.Empty;
        string party = ddlJobber.SelectedValue;
        str = "select [dbo].[OL_Fun_Generate_Chalan_Order_NoOrder] ('" + compcode + "','" + date + "', '" + keyNo + "','" + processType + "','" + party + "') ChalanNo";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
            lblchallanno.Text = dt.Rows[0]["ChalanNo"].ToString();
    }

    public DataTable GetData(string CompCode, string Date, string Depart, string styleId)
    {
        DataTable dtRecipie = null;
        SqlParameter[] param = new SqlParameter[4];
        param[0] = new SqlParameter("@chOrderDate", SqlDbType.VarChar);
        param[0].Value = Date;
        param[1] = new SqlParameter("@processId", SqlDbType.VarChar);
        param[1].Value = Depart;
        param[2] = new SqlParameter("@StyleId", SqlDbType.VarChar);
        param[2].Value = styleId;
        param[3] = new SqlParameter("@loginPremises", SqlDbType.VarChar);
        param[3].Value = CompCode;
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

    protected void ddlJobber_SelectedIndexChanged(object sender, EventArgs e)
    {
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
                str += "select top 1 Alias,NAME from Alias_Master left join PTY_MT on PTY_MT.Id=Alias_Master.Party   where CompCode='" + Session["CookieConnection"].ToString() + "' and party='" + ddlJobber.SelectedValue + "'  ";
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
                if (lblMode.Text == "Add Mode" && Request.QueryString["dep_id"].ToString() != "13" && Request.QueryString["dep_id"].ToString() != "94" && Request.QueryString["dep_id"].ToString() != "200" && Request.QueryString["dep_id"].ToString() != "196" && Request.QueryString["dep_id"].ToString() != "166")
                {
                    BindGridJobberBase();
                    DataTable dtsize = (DataTable)ViewState["dt"];
                    BindHeaderText(dtsize);
                }

                GenerateChallanNo(Request.QueryString["Premises"].ToString(), Request.QueryString["Date"].ToString(), Request.QueryString["key_number"].ToString(), Request.QueryString["Dep_id"].ToString());

            }
            else
            {
                DataTable dt = new DataTable();
                gv_ProdHourEntry.DataSource = dt;
                gv_ProdHourEntry.DataBind();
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
            ParamCode[0].Value = Request.QueryString["Dep_id"].ToString();
            DataTable dtCode = new DataTable();
            dtCode = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_getProcess", ParamCode).Tables[0];
            if (dtCode.Rows.Count > 0)
            { }
            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@dept", SqlDbType.VarChar);
            param[0].Value = Request.QueryString["Dep_id"].ToString();
            param[1] = new SqlParameter("@process_code", SqlDbType.VarChar);
            param[1].Value = dtCode.Rows[0]["OrderAdd"].ToString() + "," + dtCode.Rows[0]["orderSub"].ToString();   //commanclass.GetProcessType(int.Parse(Depart));
            param[2] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
            param[2].Value = dtCode.Rows[0]["OrderAdd"].ToString();
            param[3] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
            param[3].Value = dtCode.Rows[0]["orderSub"].ToString();

            param[4] = new SqlParameter("@Ch_OrderNo", SqlDbType.VarChar);
            param[4].Value = ddl_OrderNo.SelectedValue;
            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectUpdateReceive", param).Tables[0];
            if (dt.Rows.Count > 0)
            {
                gv_ProdHourEntry.Visible = true;
                gv_ProdHourEntry.DataSource = dt;
                ViewState["dt"] = dt;
                gv_ProdHourEntry.DataBind();
                lblBuyer.Text = dt.Rows[0]["buyer"].ToString();
                lblkeyNo.Text = dt.Rows[0]["KeyNo"].ToString();
                lblStyle.Text = dt.Rows[0]["styleNo"].ToString();
                // DateTime dtordate = DateTime.Parse(dt.Rows[0]["Ch_Ord_Dt"].ToString());
                lbl_Date.Text = dt.Rows[0]["Ch_Ord_Dt"].ToString();
                txtremark.Text = dt.Rows[0]["remark"].ToString();
                lbl_Date.Enabled = false;
                tdOrderDate.InnerText = "Order Date";
                txtDeliveryDate.Text = commanclass.GetDeliveryDateFun(dt.Rows[0]["KeyNo"].ToString());
                txtDeliveryDate.Visible = true;
                imgPrint.Enabled = false;
                changeHeaderTextUpdate(dt.Rows[0]["Size_Type"].ToString());
                ddlJobber_SelectedIndexChanged(new object(), new EventArgs());
            }
            else
            {
                gv_ProdHourEntry.Visible = true;
                gv_ProdHourEntry.DataSource = dt;
                gv_ProdHourEntry.DataBind();
            }
        }
        catch { }
    }

    protected void imgsave_Click(object sender, ImageClickEventArgs e)
    {
        if (ddlJobber.SelectedValue == "0")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Data Can Not Be Saved Without Jobber.Please Select Jobber From List.');", true);
            return;
        }
        if (DDLCompany.SelectedIndex < 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Select Company');", true);
            return;
        }

        try
        {
            string str = "Select isnull(IssueChk,'Y') IssueChk from PTY_MT where Id = " + ddlJobber.SelectedValue + "";
            HPartyChk.Value = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

            if (HPartyChk.Value.Trim() == "Y")
            {
                str = " Select isnull(ProdIssueCheck,'Y') ProdIssueCheck from EXPORT_ORDER where  Key_number ='" + lblkeyNo.Text + "' ";
                HPartyChk.Value = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            }

            //imgsave.Enabled = false;
            if (Request.QueryString["dep_id"].ToString() == "13" || Request.QueryString["dep_id"].ToString() == "94" || Request.QueryString["dep_id"].ToString() == "200" || Request.QueryString["dep_id"].ToString() == "196" || Request.QueryString["dep_id"] == "166")
            {
                if (CheckGridIfBlank(gvGridLineWise) == true)
                {
                    imgsave.Enabled = false;
                    SaveLineWiseRecord();
                }
            }
            else if (HPartyChk.Value.Trim() == "N" && Request.QueryString["dep_id"].ToString().Trim() == "3")
            {
                int ret = SaveRecord("1", "", "");
                if (ret != 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "tmp", "<script type='text/javascript'>parent.ajaxwinprodrec.close();</script>", false);
                }
            }
            else
                Insert();
        }
        catch { }
    }

    void SaveLineWiseRecord()
    {
        try
        {
            int ret = 0;
            for (int i = 0; i < gvGridLineWise.Items.Count; i++)
            {
                Label lbl_OrderNo = (Label)gvGridLineWise.Items[i].FindControl("lbl_OrderNo");
                Label lbl_Style = (Label)gvGridLineWise.Items[i].FindControl("lbl_Style");
                Label lbl_StyleID = (Label)gvGridLineWise.Items[i].FindControl("lbl_StyleID");
                Label lbl_ColorID = (Label)gvGridLineWise.Items[i].FindControl("lbl_ColorID");
                Label lbl_PrintID = (Label)gvGridLineWise.Items[i].FindControl("lbl_PrintID");
                TextBox txt_CurrentQty1 = (TextBox)gvGridLineWise.Items[i].FindControl("txt_CurrentQty1");
                TextBox txt_CurrentQty2 = (TextBox)gvGridLineWise.Items[i].FindControl("txt_CurrentQty2");
                TextBox txt_CurrentQty3 = (TextBox)gvGridLineWise.Items[i].FindControl("txt_CurrentQty3");
                TextBox txt_CurrentQty4 = (TextBox)gvGridLineWise.Items[i].FindControl("txt_CurrentQty4");
                TextBox txt_CurrentQty5 = (TextBox)gvGridLineWise.Items[i].FindControl("txt_CurrentQty5");
                TextBox txt_CurrentQty6 = (TextBox)gvGridLineWise.Items[i].FindControl("txt_CurrentQty6");
                TextBox txt_CurrentQty7 = (TextBox)gvGridLineWise.Items[i].FindControl("txt_CurrentQty7");
                TextBox txt_CurrentQty8 = (TextBox)gvGridLineWise.Items[i].FindControl("txt_CurrentQty8");
                TextBox txt_CurrentQty9 = (TextBox)gvGridLineWise.Items[i].FindControl("txt_CurrentQty9");
                TextBox txt_CurrentQty10 = (TextBox)gvGridLineWise.Items[i].FindControl("txt_CurrentQty10");
                TextBox txt_CurrentQty11 = (TextBox)gvGridLineWise.Items[i].FindControl("txt_CurrentQty11");
                TextBox txt_CurrentQty12 = (TextBox)gvGridLineWise.Items[i].FindControl("txt_CurrentQty12");
                TextBox txt_CurrentQty13 = (TextBox)gvGridLineWise.Items[i].FindControl("txt_CurrentQty13");
                TextBox txt_CurrentQty14 = (TextBox)gvGridLineWise.Items[i].FindControl("txt_CurrentQty14");
                TextBox txt_CurrentQty15 = (TextBox)gvGridLineWise.Items[i].FindControl("txt_CurrentQty15");

                if (txt_CurrentQty1.Text != "0" || txt_CurrentQty2.Text != "0" || txt_CurrentQty3.Text != "0" || txt_CurrentQty4.Text != "0" || txt_CurrentQty5.Text != "0" || txt_CurrentQty6.Text != "0" || txt_CurrentQty7.Text != "0" || txt_CurrentQty8.Text != "0" || txt_CurrentQty9.Text != "0" || txt_CurrentQty10.Text != "0" || txt_CurrentQty11.Text != "0" || txt_CurrentQty12.Text != "0" || txt_CurrentQty13.Text != "0" || txt_CurrentQty14.Text != "0" || txt_CurrentQty15.Text != "0")
                {
                    SqlParameter[] paramsToStore = new SqlParameter[31];

                    paramsToStore[0] = new SqlParameter("@OrderNum", SqlDbType.NVarChar);
                    paramsToStore[0].Size = 200;
                    paramsToStore[0].Value = lbl_OrderNo.Text;

                    paramsToStore[1] = new SqlParameter("@Style", SqlDbType.NVarChar);
                    paramsToStore[1].Size = 200;
                    paramsToStore[1].Value = lbl_StyleID.Text;

                    paramsToStore[2] = new SqlParameter("@ColorID", SqlDbType.Int);
                    paramsToStore[2].Value = lbl_ColorID.Text;

                    paramsToStore[3] = new SqlParameter("@PrintID", SqlDbType.Int);
                    paramsToStore[3].Value = lbl_PrintID.Text;

                    paramsToStore[4] = new SqlParameter("@ss1", SqlDbType.Int);
                    paramsToStore[4].Value = convert2int(txt_CurrentQty1); // ((txt_CurrentQty1.Text.Trim() == "") ? 0 : Convert.ToInt32(txt_CurrentQty1.Text));

                    paramsToStore[5] = new SqlParameter("@ss2", SqlDbType.Int);
                    paramsToStore[5].Value = convert2int(txt_CurrentQty2); // ((txt_CurrentQty2.Text.Trim() == "") ? 0 : Convert.ToInt32(txt_CurrentQty2.Text));

                    paramsToStore[6] = new SqlParameter("@ss3", SqlDbType.Int);
                    paramsToStore[6].Value = convert2int(txt_CurrentQty3); //((txt_CurrentQty3.Text.Trim() == "") ? 0 : Convert.ToInt32(txt_CurrentQty3.Text));

                    paramsToStore[7] = new SqlParameter("@ss4", SqlDbType.Int);
                    paramsToStore[7].Value = convert2int(txt_CurrentQty4); // ((txt_CurrentQty4.Text.Trim() == "") ? 0 : Convert.ToInt32(txt_CurrentQty4.Text));

                    paramsToStore[8] = new SqlParameter("@ss5", SqlDbType.Int);
                    paramsToStore[8].Value = convert2int(txt_CurrentQty5); //((txt_CurrentQty5.Text.Trim() == "") ? 0 : Convert.ToInt32(txt_CurrentQty5.Text));

                    paramsToStore[9] = new SqlParameter("@ss6", SqlDbType.Int);
                    paramsToStore[9].Value = convert2int(txt_CurrentQty6); //((txt_CurrentQty6.Text.Trim() == "") ? 0 : Convert.ToInt32(txt_CurrentQty6.Text));

                    paramsToStore[10] = new SqlParameter("@ss7", SqlDbType.Int);
                    paramsToStore[10].Value = convert2int(txt_CurrentQty7); //((txt_CurrentQty7.Text.Trim() == "") ? 0 : Convert.ToInt32(txt_CurrentQty7.Text));

                    paramsToStore[11] = new SqlParameter("@ss8", SqlDbType.Int);
                    paramsToStore[11].Value = convert2int(txt_CurrentQty8); //((txt_CurrentQty8.Text.Trim() == "") ? 0 : Convert.ToInt32(txt_CurrentQty8.Text));

                    paramsToStore[12] = new SqlParameter("@ss9", SqlDbType.Int);
                    paramsToStore[12].Value = convert2int(txt_CurrentQty9); // ((txt_CurrentQty9.Text.Trim() == "") ? 0 : Convert.ToInt32(txt_CurrentQty9.Text));

                    paramsToStore[13] = new SqlParameter("@ss10", SqlDbType.Int);
                    paramsToStore[13].Value = convert2int(txt_CurrentQty10); //((txt_CurrentQty10.Text.Trim() == "") ? 0 : Convert.ToInt32(txt_CurrentQty10.Text));

                    paramsToStore[14] = new SqlParameter("@ss11", SqlDbType.Int);
                    paramsToStore[14].Value = convert2int(txt_CurrentQty11); //((txt_CurrentQty11.Text.Trim() == "") ? 0 : Convert.ToInt32(txt_CurrentQty11.Text));

                    paramsToStore[15] = new SqlParameter("@ss12", SqlDbType.Int);
                    paramsToStore[15].Value = convert2int(txt_CurrentQty12); //((txt_CurrentQty12.Text.Trim() == "") ? 0 : Convert.ToInt32(txt_CurrentQty12.Text));

                    paramsToStore[16] = new SqlParameter("@ss13", SqlDbType.Int);
                    paramsToStore[16].Value = convert2int(txt_CurrentQty13); //((txt_CurrentQty13.Text.Trim() == "") ? 0 : Convert.ToInt32(txt_CurrentQty13.Text));

                    paramsToStore[17] = new SqlParameter("@ss14", SqlDbType.Int);
                    paramsToStore[17].Value = convert2int(txt_CurrentQty14); // ((txt_CurrentQty14.Text.Trim() == "") ? 0 : Convert.ToInt32(txt_CurrentQty14.Text));

                    paramsToStore[18] = new SqlParameter("@ss15", SqlDbType.Int);
                    paramsToStore[18].Value = convert2int(txt_CurrentQty15); //((txt_CurrentQty15.Text.Trim() == "") ? 0 : Convert.ToInt32(txt_CurrentQty15.Text));

                    paramsToStore[19] = new SqlParameter("@Date", SqlDbType.NVarChar);
                    paramsToStore[19].Size = 50;
                    paramsToStore[19].Value = Request.QueryString["Date"].ToString().Trim();

                    paramsToStore[20] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                    paramsToStore[20].Size = 50;
                    paramsToStore[20].Value = Request.QueryString["Premises"].ToString().Trim();

                    paramsToStore[21] = new SqlParameter("@Line_No", SqlDbType.NVarChar);
                    paramsToStore[21].Size = 10;
                    paramsToStore[21].Value = Request.QueryString["LineNO"].ToString().Trim();

                    paramsToStore[22] = new SqlParameter("Hour_No", SqlDbType.Int);
                    paramsToStore[22].Value = Request.QueryString["Hour"].ToString().Trim();

                    paramsToStore[23] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                    paramsToStore[23].Size = 50;
                    paramsToStore[23].Value = Session["LoginName"].ToString();

                    paramsToStore[24] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                    paramsToStore[24].Size = 50;
                    paramsToStore[24].Value = Request.UserHostAddress;

                    paramsToStore[25] = new SqlParameter("@dep_id", SqlDbType.Int);
                    paramsToStore[25].Size = 50;
                    paramsToStore[25].Value = Request.QueryString["dep_id"].ToString();

                    paramsToStore[26] = new SqlParameter("@process_code", SqlDbType.VarChar);
                    paramsToStore[26].Value = Request.QueryString["Process_code"].ToString();

                    paramsToStore[27] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
                    paramsToStore[27].Value = Request.QueryString["pr_ordercode"].ToString();

                    paramsToStore[28] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
                    paramsToStore[28].Value = Request.QueryString["pr_recieveall"].ToString();

                    paramsToStore[29] = new SqlParameter("@remark", SqlDbType.VarChar);
                    paramsToStore[29].Value = txtremark.Text;

                    paramsToStore[30] = new SqlParameter("@Floor", SqlDbType.VarChar);
                    paramsToStore[30].Value = DDLFloor.SelectedValue;

                    paramsToStore[31] = new SqlParameter("@AliasCompany", SqlDbType.VarChar);
                    paramsToStore[31].Value = DDLCompany.SelectedValue;

                    int ret2 = 0;
                    ret2 = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertLine_new", paramsToStore);
                    ret = ret + ret2;
                }
            }
            if (ret != 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);
                //string url = "../../../View/Received/Default.aspx?dep_id=" + Request.QueryString["Dep_id"].ToString() + "";
                //string s = "window.open('" + url + "', 'mywindow', 'width=1267,height=1000,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
                //Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);

                ////  //Print Section --Add Mode
                ////  DataTable dtextraPer = new DataTable();
                ////  try { dtextraPer = commanclass.GetExtaPer(lblkeyNo.Text); }
                ////  catch { }
                ////  //********************************************************************************************************************************************//*******************************End Section
                ////  string url = string.Empty;

                ////  if (lblMode.Text == "Edit Mode")
                ////  {
                ////      url = "../../Order/Print_Challan/Default_PrintPopup.aspx?ChllanNo=" + ddl_OrderNo.SelectedValue + "&ItemName=" + lblordername.Text + "&Extra_Per=" + dtextraPer.Rows[0]["EXTRA_PER"].ToString() + "";

                ////  }
                ////  else
                ////  {
                ////      url = "../../Order/Print_Challan/Default_PrintPopup.aspx?ChllanNo=" + lblchallanno.Text + "&ItemName=" + lblordername.Text + "&Extra_Per=" + dtextraPer.Rows[0]["EXTRA_PER"].ToString() + "";

                ////  }

                //////  url = "../../Order/Print_Challan/Default_PrintPopup.aspx?ChllanNo=" + lblchallanno.Text + "&ItemName=" + lblordername.Text + "&Extra_Per=" + dtextraPer.Rows[0]["EXTRA_PER"].ToString() + "";
                ////  string s = "window.open('" + url + "', 'popup_window322ippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1' );";
                ////  Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);

                ScriptManager.RegisterStartupScript(this, this.GetType(), "Close_Window", "self.close();", true);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "tmp", "<script type='text/javascript'>parent.ajaxwinprodrec.close();</script>", false);        
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured, Please Try Again.');", true);
                return;
            }
        }
        catch { }  //Edit Mode Catch End
    }

    protected void imgPrint_Click(object sender, ImageClickEventArgs e)
    {
        ////try
        ////{
        ////    if (ViewState["dtfinal"] != null)
        ////    {
        ////        DataTable dt = (DataTable)ViewState["dtfinal"];
        ////        //changeHeaderTextUpdate(dt.Rows[0]["Size_Type"].ToString());
        ////        BindHeaderText(dt);
        ////    }
        ////    if (lblkeyNo.Text != "")
        ////    {
        ////        DataTable dtextraPer = new DataTable();
        ////        try
        ////        {
        ////            dtextraPer = commanclass.GetExtaPer(lblkeyNo.Text);
        ////            string url = string.Empty;
        ////            url = "../../Order/Print_Challan/Default_PrintPopup.aspx?ChllanNo=" + ddl_OrderNo.SelectedValue + "&ItemName=" + lblordername.Text + "&Extra_Per=" + dtextraPer.Rows[0]["Extra_Per"].ToString() + "";
        ////            string s = "window.open('" + url + "', 'popup_window322ippedDetaiChallan', 'width=1300,height=1000,left=300,top=50,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1' );";
        ////            Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
        ////            ScriptManager.RegisterStartupScript(this, this.GetType(), "Close_Window", "self.close();", true);
        ////        }
        ////        catch { }
        ////    }

        ////}
        ////catch { }
    }

    protected void imgAdd_Click(object sender, ImageClickEventArgs e)
    {

    }

    protected void imgEdit_Click(object sender, ImageClickEventArgs e)
    {
        EditEnableDisable();
    }

    void EditEnableDisable()
    {
        try
        {
            imgPrint.Enabled = false;
            lblchallanno.Visible = false;
            tdchallan.Visible = false;
            ddl_OrderNo.Enabled = true;
            lblMode.Text = "Edit Mode";
            BindOrderNo();
            if (ViewState["dtfinal"] != null)
            {
                changeHeaderText();
            }
            DataTable dt = new DataTable();
            gv_ProdHourEntry.DataSource = dt;
            gv_ProdHourEntry.DataBind();
            lblBuyer.Text = "";
            lblkeyNo.Text = "";
            lblStyle.Text = "";
            txtDeliveryDate.Text = "";
            lbl_Date.Text = "";
            tdorderdrop.Visible = true;
            tdorderlabel.Visible = true;
        }
        catch { }
    }
    #region BindChallanOrderNo
    void BindOrderNo()
    {
        try
        {
            if (Session.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Session Expired!Please Re-Login To continue');", true);
                return;
            }
            // DataTable dt = commanclass.GetOrderNo(lbl_Permises.Text, int.Parse(ddlJobber.SelectedValue), Request.QueryString["Dep_id"].ToString());
            DataTable dt = commanclass.GetOrderNo(Request.QueryString["Premises"].ToString(), int.Parse(ddlJobber.SelectedValue), Request.QueryString["Dep_id"].ToString());
            if (dt.Rows.Count > 0)
            {
                ddl_OrderNo.Items.Clear();
                ddl_OrderNo.DataTextField = "Ch_Ord_No";
                ddl_OrderNo.DataValueField = "Ch_Ord_No";
                ddl_OrderNo.DataSource = dt;
                ddl_OrderNo.DataBind();
            }
        }
        catch { }
    }

    void BindOrderNoEdit(string Premises, string Dept)
    {
        try
        {
            if (Session.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Session Expired!Please Re-Login To continue');", true);
                return;
            }
            DataTable dt = commanclass.GetOrderNo(Premises, int.Parse(ddlJobber.SelectedValue), Dept);
            if (dt.Rows.Count > 0)
            {
                ddl_OrderNo.Items.Clear();
                ddl_OrderNo.DataTextField = "Ch_Ord_No";
                ddl_OrderNo.DataValueField = "Ch_Ord_No";
                ddl_OrderNo.DataSource = dt;
                ddl_OrderNo.DataBind();
            }
        }
        catch { }
    }
    #endregion
    #region SaveFlag
    bool SaveFlag(string status)
    {
        if (status == "1")
            return true;
        else
            return false;
    }
    #endregion
    //Receive Case
    #region BindEditMode
    public void BindEditMode(string Jobber, string ChallanOrderNo, string Dept, string Premises, string ProcessName)
    {
        try
        {
            ddlJobber.Enabled = false;
            FillJobber(commanclass.GetJobberRec(int.Parse(Dept)));
            ddlJobber.SelectedValue = Jobber;
            GenerateChallanNo(Request.QueryString["Premises"].ToString(), Request.QueryString["Date"].ToString(), Request.QueryString["key_number"].ToString(), Request.QueryString["Dep_id"].ToString());
            //  BindOrderNoEdit(Premises, Dept);
            if (Request.QueryString["style"].ToString() == "0")
            {
                BindOrderNo();
            }
            else
            {
                BindOrderNoStyleBase(Request.QueryString["style"].ToString(), Jobber, Dept);
            }
            ddl_OrderNo.SelectedValue = ChallanOrderNo;
            EnableDisableEdit(ProcessName, Premises);
            ddl_OrderNo_SelectedIndexChanged(new object(), new EventArgs());
        }
        catch { }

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
    void BindValuesEdit(string Dept)
    {
        try
        {
            txtDeliveryDate.Text = commanclass.GetDeliveryDateFun(Request.QueryString["key_number"].ToString());
            lblStyle.Text = Request.QueryString["Styles"].ToString();
            lbl_Date.Text = Request.QueryString["Date"].ToString();
            lblkeyNo.Text = Request.QueryString["key_number"].ToString();
            int depart = int.Parse(Dept);
            FillJobber(commanclass.GetJobberRec(depart));
            string processName = string.Empty;
            processName = Request.QueryString["Department"].ToString();
            if (depart == 5)
                lblordername.Text = "FABRICATION RECEIVED";
            else
                lblordername.Text = processName;
        }
        catch { }
    }
    void EnableDisableEdit(string ProcessName, string Premises)
    {
        try
        {
            lblordername.Text = ProcessName;
            lblMode.Text = "Edit Mode";
            imgPrint.Enabled = false;
            imgAdd.Enabled = false;
            imgEdit.Enabled = false;
            ddl_OrderNo.Enabled = true;
            lbl_Permises.Text = Premises;
            tdchallan.Visible = false;
            td_lineno.Visible = false;
            tdhour.Visible = false;
            tdorderdrop.Visible = true;
            tdorderlabel.Visible = true;
            ddl_OrderNo.Enabled = false;
            ddlJobber.Enabled = false;
        }
        catch { }
    }
    #endregion
    #region BindFinishing
    public DataTable BindGridFinishing(string styleid, string clr, string prnt)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[12];
            paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
            paramsToStore[0].Size = 500;
            paramsToStore[0].Value = Request.QueryString["Premises"].ToString().Trim();
            paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.VarChar);
            paramsToStore[1].Value = Request.QueryString["Date"].ToString();

            paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.VarChar);
            paramsToStore[2].Value = Request.QueryString["Dep_id"].ToString();

            paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
            paramsToStore[3].Size = 100;
            paramsToStore[3].Value = Request.QueryString["LineNO"].ToString().Trim();

            paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.Int);
            paramsToStore[4].Value = Request.QueryString["Hour"].ToString().Trim();


            paramsToStore[5] = new SqlParameter("@Styles", SqlDbType.NVarChar);
            paramsToStore[5].Value = styleid;

            paramsToStore[6] = new SqlParameter("@LoginCompCode", SqlDbType.NVarChar);
            paramsToStore[6].Size = 500;
            paramsToStore[6].Value = Session["CookieConnection"].ToString().Trim();

            paramsToStore[7] = new SqlParameter("@Color", SqlDbType.NVarChar);
            paramsToStore[7].Value = clr;

            paramsToStore[8] = new SqlParameter("@Print", SqlDbType.NVarChar);
            paramsToStore[8].Value = prnt;

            paramsToStore[9] = new SqlParameter("@process_code", SqlDbType.VarChar);
            paramsToStore[9].Value = Request.QueryString["Process_code"].ToString();

            paramsToStore[10] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
            paramsToStore[10].Value = Request.QueryString["pr_ordercode"].ToString();

            paramsToStore[11] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
            paramsToStore[11].Value = Request.QueryString["pr_recieveall"].ToString();

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_BindReceiveLineWise", paramsToStore).Tables[0];
        }
        catch
        {
        }
        return dt;
    }

    #endregion


    bool CheckAfterFFBlank(RadGrid grd)
    {
        bool flag = false;
        SessionCheck();
        for (int i = 0; i < grd.Items.Count; i++)
        {
            TextBox txtwidth = (TextBox)grd.Items[i].FindControl("lblwidth");
            DropDownList ddl_cutUOM = (DropDownList)grd.Items[i].FindControl("ddl_cutUOM");
            TextBox txtFinalAvg = (TextBox)grd.Items[i].FindControl("txtFinalAvg");
            TextBox txtWastage = (TextBox)grd.Items[i].FindControl("txtWastage");
            DropDownList ddl_endPalla = (DropDownList)grd.Items[i].FindControl("ddl_Palla");
            Label lblCutAvg = (Label)grd.Items[i].FindControl("lbl_RevisedCutAvg");
            TextBox txt_cplwastage = (TextBox)grd.Items[i].FindControl("txt_cplwastage");
            Label lblPurchaseUnit = (Label)grd.Items[i].FindControl("lblPurchaseUnit");
            Label lbl_wastage = (Label)grd.Items[i].FindControl("lbl_wastage");
            Label lbl_CPLWastage = (Label)grd.Items[i].FindControl("lbl_CPLWastage");
            TextBox txt_cplWastage = (TextBox)grd.Items[i].FindControl("txt_cplWastage");

            if (txt_cplwastage.Text.Trim() == "0" || txt_cplwastage.Text.Trim() == "")
                txt_cplwastage.Text = "0";
            if (txtWastage.Text.Trim() == "0" || txtWastage.Text.Trim() == "")
                txtWastage.Text = "0";
            if (txtwidth.Text.Trim() == "")
                txtwidth.Text = "0";

            //if ((txtWastage.Text.Trim() == "" || txtWastage.Text.Trim() == "0" || Convert.ToDecimal(txtWastage.Text) < 1))
            //{
            //    if (Convert.ToDecimal(txtWastage.Text.Trim()) < 1 && lbl_wastage.Text != "")
            //    {
            //        if (Convert.ToDecimal(lbl_wastage.Text) != 0)
            //            txtWastage.Text = "1";
            //    }

            //}

            //if ((txt_cplWastage.Text.Trim() == "" || txt_cplWastage.Text.Trim() == "0" || Convert.ToDecimal(txt_cplWastage.Text) < 1))
            //{
            //    if (Convert.ToDecimal(txt_cplWastage.Text.Trim()) < 1 && lbl_CPLWastage.Text != "")
            //    {
            //        if (Convert.ToDecimal(lbl_CPLWastage.Text) != 0)
            //            txt_cplWastage.Text = "1";
            //    }

            //}

            if ((Regex.IsMatch(txtFinalAvg.Text, "[ ^ 0-9]")) && (Regex.IsMatch(txtWastage.Text, "[ ^ 0-9]")) && (Regex.IsMatch(txtwidth.Text, "[ ^ 0-9]")))
            {
                flag = true;
            }
            else
            {
                return false;
            }
            if (lblPurchaseUnit.Text != "KGS")
            {
                if (txtwidth.Text.Trim() == "" || txtwidth.Text.Trim() == "0" || Convert.ToDecimal(txtwidth.Text) < 0)
                {
                    flag = false;
                    return false;
                }
            }
            else if (ddl_cutUOM.SelectedValue == "0")
            {
                flag = false;
                return false;
            }
            else if (txtFinalAvg.Text.Trim() == "0" || txtFinalAvg.Text.Trim() == "")
            {
                flag = false;
                return false;
            }

            else if (ddl_endPalla.SelectedValue == "0")
            {
                //  var cut_avg = parseFloat(Cutting_Avg.innerHTML);
                //  var per = cut_avg - ((cut_avg * 25) / 100);
                //var perGreater = cut_avg + ((cut_avg * 25) / 100);


                float cut_avg = float.Parse(((lblCutAvg.Text == "") ? "0" : lblCutAvg.Text));
                float Per = cut_avg - ((cut_avg * 25) / 100);
                float perGreater = cut_avg + ((cut_avg * 25) / 100);

                if (float.Parse((txtFinalAvg.Text == "") ? "0" : txtFinalAvg.Text) >= Per)
                {

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Cut Avg. not be Greater than or Less then 25%');", true);
                    flag = false;
                    return false;
                }
                if (float.Parse((txtFinalAvg.Text == "") ? "0" : txtFinalAvg.Text) <= perGreater)
                {

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Cut Avg. not be Greater than or Less then 25%');", true);
                    flag = false;
                    return false;
                }
            }

            if (txtWastage.Text.Trim() == "")
            {
                flag = false;
                return false;
            }
            else if (txtWastage.Text.Trim() != "")
            {
                if (Convert.ToDecimal(txtWastage.Text.Trim()) < 1)
                {
                    //   flag = false;
                    //   return false;
                }
            }

            if (Convert.ToDecimal(txtWastage.Text.Trim()) < 0)
            {
                flag = false;
                return false;
            }

            if (Convert.ToDecimal(txtWastage.Text.Trim()) > 23)
            {
                flag = false;
                return false;
            }
            if (Convert.ToDecimal(txt_cplwastage.Text.Trim()) < 0)
            {
                flag = false;
                return false;
            }
            if (Convert.ToDecimal(txt_cplwastage.Text.Trim()) > 23)
            {
                flag = false;
                return false;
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

    #region BindANdSaveFinalAvg
    public void BindGrid_FF(string key_number, string OrderName, string Ch_ord_no, string EDPNo)
    {
        SqlParameter[] param = new SqlParameter[3];

        param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
        param[0].Value = key_number;

        param[1] = new SqlParameter("@Ch_ord_no", SqlDbType.VarChar);
        param[1].Value = Ch_ord_no;

        param[2] = new SqlParameter("@Edpnumbers", SqlDbType.VarChar);
        param[2].Value = EDPNo;

        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_Cutting_Bom_Show_FF", param).Tables[0];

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

    bool Save_AfterFF()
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
        string softUserName = Request.UserHostAddress; //commanclass.GetComputer_LanIP();
        bool MvDataFound = false;
        int StyleID = 0;

        string ch_ordNo = string.Empty;
        if (lblMode.Text == "Add Mode")
            ch_ordNo = lblchallanno.Text;
        else
            ch_ordNo = ddl_OrderNo.SelectedValue;

        try
        {
            for (int i = 0; i < grd_ProductionAvg.Items.Count; i++)
            {
                TextBox txtFinalAvg = (TextBox)grd_ProductionAvg.Items[i].FindControl("txtFinalAvg");
                if (txtFinalAvg.Text != "")
                {
                    if (float.Parse(txtFinalAvg.Text) == 0)
                        return false;
                }
                else
                    return false;
            }

            for (int i = 0; i < grd_ProductionAvg.Items.Count; i++)
            {
                Label lblStyleId = (Label)grd_ProductionAvg.Items[i].FindControl("lblStyleId");
                StyleID = Convert.ToInt32(lblStyleId.Text);
                Label id = (Label)grd_ProductionAvg.Items[i].FindControl("lblStyle_Fab_ID");
                TextBox lblWidth = (TextBox)grd_ProductionAvg.Items[i].FindControl("lblWidth");
                DropDownList ddl_CutUom = (DropDownList)grd_ProductionAvg.Items[i].FindControl("ddl_CutUom");
                TextBox txtFinalAvg = (TextBox)grd_ProductionAvg.Items[i].FindControl("txtFinalAvg");
                Label lblFinalAvg = (Label)grd_ProductionAvg.Items[i].FindControl("lblFinalAvg");
                Label lbl_RevisedCutAvg = (Label)grd_ProductionAvg.Items[i].FindControl("lbl_RevisedCutAvg"); //Prod Avg
                Label lblCutAvg = (Label)grd_ProductionAvg.Items[i].FindControl("lblCutAvg");
                Label lblprintid = (Label)grd_ProductionAvg.Items[i].FindControl("lblprintid");
                Label lblcolourid = (Label)grd_ProductionAvg.Items[i].FindControl("lblcolourid");
                Label lblqualityId = (Label)grd_ProductionAvg.Items[i].FindControl("lblqualityId");
                Label lblfabid = (Label)grd_ProductionAvg.Items[i].FindControl("lblfabid");
                Label lblProcessFabric = (Label)grd_ProductionAvg.Items[i].FindControl("lblProcessFabric");
                Label lblkeyNoFF = (Label)grd_ProductionAvg.Items[i].FindControl("lblkeyNoFF");
                Label lblPP_Width = (Label)grd_ProductionAvg.Items[i].FindControl("lblPP_Width");
                Label lblcutuom = (Label)grd_ProductionAvg.Items[i].FindControl("lblcutuom"); //final UOM
                Label lbluom = (Label)grd_ProductionAvg.Items[i].FindControl("lbluom");  //UOM
                TextBox txtWastage = (TextBox)grd_ProductionAvg.Items[i].FindControl("txtWastage");
                DropDownList ddl_EndPalla = (DropDownList)grd_ProductionAvg.Items[i].FindControl("ddl_Palla");
                TextBox txt_cplwastage = (TextBox)grd_ProductionAvg.Items[i].FindControl("txt_cplwastage");
                Label lblSizeID = (Label)grd_ProductionAvg.Items[i].FindControl("lblSizeID");
                Label lblType = (Label)grd_ProductionAvg.Items[i].FindControl("lblType");
                DropDownList ddl_Remark = (DropDownList)grd_ProductionAvg.Items[i].FindControl("ddl_Remark");

                if (txt_cplwastage.Text != "" && txt_cplwastage.Text != "0")
                    ddl_Remark.SelectedItem.Text = "";

                SqlParameter[] param = new SqlParameter[8];
                param[0] = new SqlParameter("@style_fabricId", SqlDbType.VarChar);
                param[0].Value = id.Text;

                param[1] = new SqlParameter("@Final_Avg", SqlDbType.Float);
                param[1].Value = Convert.ToDecimal((txtFinalAvg.Text == "") ? 0 : Convert.ToDecimal(txtFinalAvg.Text));

                param[2] = new SqlParameter("@Fin_Width", SqlDbType.Int);
                param[2].Value = Convert.ToDecimal((lblWidth.Text == "") ? 0 : Convert.ToDecimal(lblWidth.Text));

                param[3] = new SqlParameter("@Fin_UOM", SqlDbType.Int);
                param[3].Value = Convert.ToInt32(ddl_CutUom.SelectedValue);
                param[4] = new SqlParameter("@mode", SqlDbType.Int);
                param[4].Value = "1";
                param[5] = new SqlParameter("@MatType", SqlDbType.VarChar);
                param[5].Value = lblType.Text;
                param[6] = new SqlParameter("@SizeID", SqlDbType.Int);
                param[6].Value = Convert.ToInt32(lblSizeID.Text);
                param[7] = new SqlParameter("@StyleID", SqlDbType.Int);
                param[7].Value = StyleID;

                checkPp = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param);
                if (Convert.ToDecimal(txtFinalAvg.Text.Trim()) == Convert.ToDecimal(lbl_RevisedCutAvg.Text.Trim()))
                {
                    for (int j = 0; j < lstStyle_fabId_y.Items.Count - 1; j++)
                    {
                        if (id.Text == lstStyle_fabId_y.Items[j].ToString())
                        {
                            MvDataFound = true;
                        }
                    }
                    if (MvDataFound == false)
                    {
                        ListItem obj = new ListItem();
                        obj.Text = id.Text;
                        obj.Value = lblType.Text;
                        lstStyle_fabId_N.Items.Add(obj);
                    }
                }
                else
                {
                    //if (Convert.ToDecimal(txtFinalAvg.Text.Trim()) == Convert.ToDecimal(lblFinalAvg.Text.Trim()))
                    //{
                    ListItem obj = new ListItem();
                    obj.Text = id.Text;
                    obj.Value = lblType.Text;
                    lstStyle_fabId_y.Items.Add(obj);
                    //}
                    //else
                    //{
                    //    lstStyle_fabId_y.Items.Add(id.Text);
                    //}
                }

                //************************************************************************Insert
                SqlParameter[] param5 = new SqlParameter[24];
                param5[0] = new SqlParameter("@style_fabricId", SqlDbType.Int);
                param5[0].Value = id.Text;
                param5[1] = new SqlParameter("@Final_Avg", SqlDbType.Float);
                param5[1].Value = Convert.ToDecimal((txtFinalAvg.Text == "") ? 0 : Convert.ToDecimal(txtFinalAvg.Text));
                param5[2] = new SqlParameter("@Fin_Width", SqlDbType.Int);
                param5[2].Value = Convert.ToInt32(lblWidth.Text);

                param5[3] = new SqlParameter("@Fin_UOM", SqlDbType.Int);
                param5[3].Value = Convert.ToInt32(ddl_CutUom.SelectedValue);

                param5[4] = new SqlParameter("@cUserName", SqlDbType.VarChar);
                param5[4].Value = UserName;

                param5[5] = new SqlParameter("@sUserName", SqlDbType.VarChar);
                param5[5].Value = Session["LoginName"].ToString();

                param5[6] = new SqlParameter("@CompNAme", SqlDbType.VarChar);
                param5[6].Value = softUserName;

                param5[7] = new SqlParameter("@key_number", SqlDbType.VarChar);
                param5[7].Value = lblkeyNoFF.Text;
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
                param5[14].Value = Convert.ToInt32(lbluom.Text);

                param5[15] = new SqlParameter("@Fab_acc_Process", SqlDbType.VarChar);
                param5[15].Value = lblProcessFabric.Text;

                param5[16] = new SqlParameter("@mode", SqlDbType.Int);
                param5[16].Value = "5";
                param5[17] = new SqlParameter("@CutWastage", SqlDbType.Decimal);
                param5[17].Value = Convert.ToDecimal(((txtWastage.Text.Trim() == "") ? "0" : txtWastage.Text.Trim()));
                param5[18] = new SqlParameter("@cut_Type", SqlDbType.VarChar);
                param5[18].Value = ((ddl_EndPalla.SelectedItem.Text == "--Select--") ? "" : ddl_EndPalla.SelectedItem.Text);
                param5[19] = new SqlParameter("@CPl_Wastage", SqlDbType.Decimal);
                param5[19].Value = Convert.ToDecimal((txt_cplwastage.Text.Trim() == "") ? "0" : txt_cplwastage.Text.Trim());
                param5[20] = new SqlParameter("@MatType", SqlDbType.VarChar);
                param5[20].Value = lblType.Text;
                param5[21] = new SqlParameter("@SizeID", SqlDbType.Int);
                param5[21].Value = Convert.ToInt32(lblSizeID.Text);

                param5[22] = new SqlParameter("@Remark", SqlDbType.VarChar);
                param5[22].Value = ddl_Remark.SelectedItem.Text;

                param5[23] = new SqlParameter("@StyleID", SqlDbType.Int);
                param5[23].Value = StyleID;

                checkPp = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param5);
                //}
                //**********************Check If Cutting_Details_PP Record Found

                SqlParameter[] param6 = new SqlParameter[11];
                param6[0] = new SqlParameter("@key_number", SqlDbType.VarChar);
                param6[0].Value = lblkeyNoFF.Text;
                param6[1] = new SqlParameter("@fabric", SqlDbType.Int);
                param6[1].Value = Convert.ToInt32(lblfabid.Text);
                param6[2] = new SqlParameter("@print", SqlDbType.Int);
                param6[2].Value = Convert.ToInt32(lblprintid.Text);
                param6[3] = new SqlParameter("@colour", SqlDbType.Int);
                param6[3].Value = Convert.ToInt32(lblcolourid.Text);
                param6[4] = new SqlParameter("@quality", SqlDbType.Int);
                param6[4].Value = Convert.ToInt32(lblqualityId.Text);
                param6[5] = new SqlParameter("@uom", SqlDbType.Int);
                param6[5].Value = Convert.ToInt32(lbluom.Text);
                param6[6] = new SqlParameter("@Fab_acc_Process", SqlDbType.VarChar);
                param6[6].Value = lblProcessFabric.Text;
                param6[7] = new SqlParameter("@mode", SqlDbType.Int);
                param6[7].Value = "6";
                param6[8] = new SqlParameter("@MatType", SqlDbType.VarChar);
                param6[8].Value = lblType.Text;
                param6[9] = new SqlParameter("@SizeID", SqlDbType.Int);
                param6[9].Value = Convert.ToInt32(lblSizeID.Text);
                param6[10] = new SqlParameter("@StyleID", SqlDbType.Int);
                param6[10].Value = StyleID;

                DataTable dtCutPP = new DataTable();
                dtCutPP = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param6).Tables[0];
                if (dtCutPP.Rows.Count > 0)  //If Found Then Update
                {
                    SqlParameter[] param7 = new SqlParameter[13];
                    param7[0] = new SqlParameter("@key_number", SqlDbType.VarChar);
                    param7[0].Value = lblkeyNoFF.Text;
                    param7[1] = new SqlParameter("@fabric", SqlDbType.Int);
                    param7[1].Value = Convert.ToInt32(lblfabid.Text);
                    param7[2] = new SqlParameter("@print", SqlDbType.Int);
                    param7[2].Value = Convert.ToInt32(lblprintid.Text);
                    param7[3] = new SqlParameter("@colour", SqlDbType.Int);
                    param7[3].Value = Convert.ToInt32(lblcolourid.Text);
                    param7[4] = new SqlParameter("@quality", SqlDbType.Int);
                    param7[4].Value = Convert.ToInt32(lblqualityId.Text);
                    param7[5] = new SqlParameter("@uom", SqlDbType.Int);
                    param7[5].Value = Convert.ToInt32(lbluom.Text);
                    param7[6] = new SqlParameter("@Fab_acc_Process", SqlDbType.VarChar);
                    param7[6].Value = lblProcessFabric.Text;
                    param7[7] = new SqlParameter("@Final_Avg", SqlDbType.Float);
                    param7[7].Value = Convert.ToDecimal((txtFinalAvg.Text == "") ? 0 : Convert.ToDecimal(txtFinalAvg.Text));
                    param7[8] = new SqlParameter("@mode", SqlDbType.Int);
                    param7[8].Value = "7";
                    param7[9] = new SqlParameter("@CutWastage", SqlDbType.Float);
                    param7[9].Value = Convert.ToDecimal((txtWastage.Text == "") ? 0 : Convert.ToDecimal(txtWastage.Text));
                    param7[10] = new SqlParameter("@MatType", SqlDbType.VarChar);
                    param7[10].Value = lblType.Text;
                    param7[11] = new SqlParameter("@SizeID", SqlDbType.Int);
                    param7[11].Value = Convert.ToInt32(lblSizeID.Text);
                    param7[12] = new SqlParameter("@StyleID", SqlDbType.Int);
                    param7[12].Value = StyleID;
                    int result = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param7);
                }
                else   //Insert Into Cutting_Details_PP 
                {
                    SqlParameter[] param8 = new SqlParameter[13];
                    param8[0] = new SqlParameter("@key_number", SqlDbType.VarChar);
                    param8[0].Value = lblkeyNoFF.Text;
                    param8[1] = new SqlParameter("@fabric", SqlDbType.Int);
                    param8[1].Value = Convert.ToInt32(lblfabid.Text);
                    param8[2] = new SqlParameter("@print", SqlDbType.Int);
                    param8[2].Value = Convert.ToInt32(lblprintid.Text);
                    param8[3] = new SqlParameter("@colour", SqlDbType.Int);
                    param8[3].Value = Convert.ToInt32(lblcolourid.Text);
                    param8[4] = new SqlParameter("@quality", SqlDbType.Int);
                    param8[4].Value = Convert.ToInt32(lblqualityId.Text);
                    param8[5] = new SqlParameter("@uom", SqlDbType.Int);
                    param8[5].Value = Convert.ToInt32(lbluom.Text);
                    param8[6] = new SqlParameter("@Fab_acc_Process", SqlDbType.VarChar);
                    param8[6].Value = lblProcessFabric.Text;
                    param8[7] = new SqlParameter("@Final_Avg", SqlDbType.Float);
                    param8[7].Value = Convert.ToDecimal(txtFinalAvg.Text);
                    param8[8] = new SqlParameter("@mode", SqlDbType.Int);
                    param8[8].Value = "8";
                    param8[9] = new SqlParameter("@CutWastage", SqlDbType.Float);
                    param8[9].Value = Convert.ToDecimal((txtWastage.Text == "") ? 0 : Convert.ToDecimal(txtWastage.Text));
                    param8[10] = new SqlParameter("@MatType", SqlDbType.VarChar);
                    param8[10].Value = lblType.Text;
                    param8[11] = new SqlParameter("@SizeID", SqlDbType.Int);
                    param8[11].Value = Convert.ToInt32(lblSizeID.Text);
                    param8[12] = new SqlParameter("@StyleID", SqlDbType.Int);
                    param8[12].Value = StyleID;
                    int result = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param8);
                }
            }
        }
        catch
        {
            checkPp = 0;
        }
        if (checkPp > 0)
            return true;
        else
            return false;
    }

    bool SaveAfterChallanFF(string Challan_Number, string Key_Number, string Type, string StyleID)
    {
        int res = 0;
        try
        {
            res = commanclass.Update_StyleAvgLog_new(lbltimecheck.Text, Challan_Number, Key_Number, Type, StyleID);

            //Update Min Avg
            string str = string.Empty;
            str = " Sp_Cutting_Mean_Avg '" + Challan_Number + "', 'FINAL_AVG' ";
            res = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            //end Min Avg
            //Final Insert into Production_key_number
            SqlParameter[] param3 = new SqlParameter[5];
            param3[0] = new SqlParameter("@key_number", SqlDbType.VarChar);
            param3[0].Value = Key_Number;
            param3[1] = new SqlParameter("@dep_id", SqlDbType.Int);
            param3[1].Value = Request.QueryString["dep_id"].ToString();
            param3[2] = new SqlParameter("@ch_ord_no", SqlDbType.VarChar);
            param3[2].Value = Challan_Number;
            param3[3] = new SqlParameter("@mode", SqlDbType.Int);
            param3[3].Value = "10";
            param3[4] = new SqlParameter("@StyleID", SqlDbType.Int);
            param3[4].Value = StyleID;
            res = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param3);

            for (int i = 0; i < lstStyle_fabId_y.Items.Count; i++)
            {
                SqlParameter[] param1 = new SqlParameter[4];
                param1[0] = new SqlParameter("@style_fabricId", SqlDbType.Int);
                param1[0].Value = Convert.ToInt32(lstStyle_fabId_y.Items[i].Text);//Convert.ToInt32(lstStyle_fabId_y.Items[i].ToString());
                param1[1] = new SqlParameter("@mode", SqlDbType.Int);
                param1[1].Value = "4";
                param1[2] = new SqlParameter("@MatType", SqlDbType.VarChar);
                param1[2].Value = lstStyle_fabId_y.Items[i].Value;
                param1[3] = new SqlParameter("@StyleID", SqlDbType.Int);
                param1[3].Value = StyleID;
                res = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param1);
            }

            for (int i = 0; i < lstStyle_fabId_N.Items.Count; i++)
            {
                SqlParameter[] param1 = new SqlParameter[4];
                param1[0] = new SqlParameter("@style_fabricId", SqlDbType.Int);
                param1[0].Value = Convert.ToInt32(lstStyle_fabId_N.Items[i].Text);//Convert.ToInt32(lstStyle_fabId_N.Items[i].ToString());
                param1[1] = new SqlParameter("@mode", SqlDbType.Int);
                param1[1].Value = "2";
                param1[2] = new SqlParameter("@MatType", SqlDbType.VarChar);
                param1[2].Value = lstStyle_fabId_N.Items[i].Value;
                param1[3] = new SqlParameter("@StyleID", SqlDbType.Int);
                param1[3].Value = StyleID;
                res = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param1);
            }

            //SqlParameter[] param2 = new SqlParameter[3];
            //param2[0] = new SqlParameter("@key_number", SqlDbType.VarChar);
            //param2[0].Value = Key_Number;
            //param2[1] = new SqlParameter("@dep_id", SqlDbType.Int);
            //param2[1].Value = Request.QueryString["dep_id"].ToString();
            //param2[2] = new SqlParameter("@mode", SqlDbType.Int);
            //param2[2].Value = "9";
            //res = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderFinalAvg", param2);


        }
        catch { }
        if (res > 0)
            return true;
        else
            return false;
    }

    #endregion
    protected void chkselectall_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkselectall = (CheckBox)sender;

        for (int j = 0; j < gv_ProdHourEntry.Items.Count; j++)
        {
            CheckBox chkselect = (CheckBox)gv_ProdHourEntry.Items[j].FindControl("chkselect");
            Label lbl_S1 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S1");
            Label lbl_S2 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S2");
            Label lbl_S3 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S3");
            Label lbl_S4 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S4");
            Label lbl_S5 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S5");
            Label lbl_S6 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S6");
            Label lbl_S7 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S7");
            Label lbl_S8 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S8");
            Label lbl_S9 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S9");
            Label lbl_S10 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S10");
            Label lbl_S11 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S11");
            Label lbl_S12 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S12");
            Label lbl_S13 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S13");
            Label lbl_S14 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S14");
            Label lbl_S15 = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_S15");
            Label lbl_BalCurrent = (Label)gv_ProdHourEntry.Items[j].FindControl("lbl_BalCurrent");
            TextBox txt_CurrentQty1 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty1");
            TextBox txt_CurrentQty2 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty2");
            TextBox txt_CurrentQty3 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty3");
            TextBox txt_CurrentQty4 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty4");
            TextBox txt_CurrentQty5 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty5");
            TextBox txt_CurrentQty6 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty6");
            TextBox txt_CurrentQty7 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty7");
            TextBox txt_CurrentQty8 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty8");
            TextBox txt_CurrentQty9 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty9");
            TextBox txt_CurrentQty10 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty10");
            TextBox txt_CurrentQty11 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty11");
            TextBox txt_CurrentQty12 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty12");
            TextBox txt_CurrentQty13 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty13");
            TextBox txt_CurrentQty14 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty14");
            TextBox txt_CurrentQty15 = (TextBox)gv_ProdHourEntry.Items[j].FindControl("txt_CurrentQty15");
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

    protected void chkselect_CheckedChanged(object sender, EventArgs e)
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

    public void FinalSave()
    {
        int checkPp = 0;
        //  int ret = 0;
        string IP = "";
        string strHostName = "";

        string StyleID = Request.QueryString["Styles"].ToString();

        DateTime datetime = Convert.ToDateTime(DateTime.Now.ToString());
        strHostName = System.Net.Dns.GetHostName();
        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
        IPAddress[] addr = ipEntry.AddressList;
        IP = addr[1].ToString();
        string UserName = Environment.UserName;
        string softUserName = Request.UserHostAddress;  //commanclass.GetComputer_LanIP();

        int ret = 0;
        string ch_ord_no = "";

        if (lblMode.Text == "Add Mode")
            ch_ord_no = lblchallanno.Text;
        else
            ch_ord_no = ddl_OrderNo.SelectedValue;

        if (lblMode.Text == "Add Mode")
        {
            if (lblchallanno.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Challan Number Can Not Be Blank');", true);
                return;
            }
            if (Save_AfterFF() == true)  //Production Entry
            {
                 CheckFabricIssue(gv_ProdHourEntry, ch_ord_no, Request.QueryString["dep_id"].ToString(), lblkeyNo.Text, Request.QueryString["Premises"].ToString());
                
                if (ViewState["add"].ToString().Trim().ToUpper() == "ADD" && ViewState["tobesave"].ToString().Trim().ToUpper() == "YES")
                {
                    try
                    {
                        string StrCheck = string.Empty;
                        DataTable dt = new DataTable();

                        StrCheck = "Select * from Production where Ch_Ord_No='" + lblchallanno.Text + "' ";
                        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];
                        if (dt.Rows.Count > 0)
                        {
                            //GenerateChallanNo(Request.QueryString["Premises"].ToString(), Request.QueryString["Date"].ToString(), Request.QueryString["KeyNo"].ToString(), Request.QueryString["Dept"].ToString());
                            //GenerateChallanNo(Request.QueryString["Premises"].ToString(), lbl_Date.Text, Request.QueryString["KeyNo"].ToString(), Request.QueryString["Dept"].ToString());
                            GenerateChallanNo(Request.QueryString["Premises"].ToString(), Request.QueryString["Date"].ToString(), Request.QueryString["key_number"].ToString(), Request.QueryString["Dep_id"].ToString());
                        }

                        //  DataTable dtC = new DataTable();
                        //  string str = "Select * from Production where KeyNo = '" + lblkeyNo.Text + "' and PoProcessType = 3 ";
                        //  dtC = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

                        //   if (int.Parse(Request.QueryString["dep_id"].ToString()) == 3 && dtC.Rows.Count == 0)
                        //   {
                        //  str = "Update OrderWise Set Act_Complete_Date ='" + Request.QueryString["Date"].ToString().Trim() + "',STATUS =  'Complete' where  ACT_NAME  = 824 and Key_No = '" + lblkeyNo.Text + "'";
                        //string str = "Update OrderWise Set Act_Complete_Date = (Select MIN(Ch_Ord_Dt) from Production  where  poProcessType = 3 and keyNo = Key_no),Status='Complete' where ACT_NAME = 824 and Key_no in (Select KeyNo from Production  where  poProcessType = 3)  and Act_Complete_Date is Null ";

                        string str = " Update OrderWise Set Act_Complete_Date = (Select MIN(Ch_Ord_Dt) from Production P Left Join Export_Order_Detail EOD ";
                        str += " on P.edpNo = EOD.EDP_NUMBER where  poProcessType = 3 and P.keyNo = Key_no and EOD.STYLE = OrderWise.STYLE_NO),Status='Complete' ";
                        str += " where ACT_NAME = 824 and Key_no in (Select KeyNo from Production  where  poProcessType = 3)  and Act_Complete_Date is Null  ";
                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                        // }

                        for (int i = 0; i < gv_ProdHourEntry.Items.Count; i++)
                        {
                            Label lbl_OrderNo = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_OrderNo");
                            Label lblkeyNumberGrid = (Label)gv_ProdHourEntry.Items[i].FindControl("lblkeyNo");
                            Label lbledpno = (Label)gv_ProdHourEntry.Items[i].FindControl("lbledpno");
                            Label lbl_Style = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_Style");
                            Label lbl_StyleID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_StyleID");
                            Label lbl_ColorID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_ColorID");
                            Label lbl_PrintID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_PrintID");
                            TextBox txt_CurrentQty1 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty1");
                            TextBox txt_CurrentQty2 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty2");
                            TextBox txt_CurrentQty3 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty3");
                            TextBox txt_CurrentQty4 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty4");
                            TextBox txt_CurrentQty5 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty5");
                            TextBox txt_CurrentQty6 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty6");
                            TextBox txt_CurrentQty7 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty7");
                            TextBox txt_CurrentQty8 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty8");
                            TextBox txt_CurrentQty9 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty9");
                            TextBox txt_CurrentQty10 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty10");
                            TextBox txt_CurrentQty11 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty11");
                            TextBox txt_CurrentQty12 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty12");
                            TextBox txt_CurrentQty13 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty13");
                            TextBox txt_CurrentQty14 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty14");
                            TextBox txt_CurrentQty15 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty15");

                            if (txt_CurrentQty1.Text != "0" || txt_CurrentQty2.Text != "0" || txt_CurrentQty3.Text != "0" || txt_CurrentQty4.Text != "0" || txt_CurrentQty5.Text != "0" || txt_CurrentQty6.Text != "0" || txt_CurrentQty7.Text != "0" || txt_CurrentQty8.Text != "0" || txt_CurrentQty9.Text != "0" || txt_CurrentQty10.Text != "0" || txt_CurrentQty11.Text != "0" || txt_CurrentQty12.Text != "0" || txt_CurrentQty13.Text != "0" || txt_CurrentQty14.Text != "0" || txt_CurrentQty15.Text != "0")
                            {
                                SqlParameter[] paramsToStore = new SqlParameter[36];
                                paramsToStore[0] = new SqlParameter("@OrderNum", SqlDbType.NVarChar);
                                paramsToStore[0].Size = 200;
                                paramsToStore[0].Value = lbl_OrderNo.Text;

                                paramsToStore[1] = new SqlParameter("@Style", SqlDbType.NVarChar);
                                paramsToStore[1].Size = 200;
                                paramsToStore[1].Value = lbl_StyleID.Text;

                                paramsToStore[2] = new SqlParameter("@ColorID", SqlDbType.Int);
                                paramsToStore[2].Value = lbl_ColorID.Text;


                                paramsToStore[3] = new SqlParameter("@PrintID", SqlDbType.Int);
                                paramsToStore[3].Value = lbl_PrintID.Text;

                                paramsToStore[4] = new SqlParameter("@ss1", SqlDbType.Int);
                                paramsToStore[4].Value = convert2int(txt_CurrentQty1); // ((txt_CurrentQty1.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty1.Text));

                                paramsToStore[5] = new SqlParameter("@ss2", SqlDbType.Int);
                                paramsToStore[5].Value = convert2int(txt_CurrentQty2); //((txt_CurrentQty2.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty2.Text));

                                paramsToStore[6] = new SqlParameter("@ss3", SqlDbType.Int);
                                paramsToStore[6].Value = convert2int(txt_CurrentQty3); // ((txt_CurrentQty3.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty3.Text));

                                paramsToStore[7] = new SqlParameter("@ss4", SqlDbType.Int);
                                paramsToStore[7].Value = convert2int(txt_CurrentQty4); // ((txt_CurrentQty4.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty4.Text));

                                paramsToStore[8] = new SqlParameter("@ss5", SqlDbType.Int);
                                paramsToStore[8].Value = convert2int(txt_CurrentQty5); // ((txt_CurrentQty5.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty5.Text));

                                paramsToStore[9] = new SqlParameter("@ss6", SqlDbType.Int);
                                paramsToStore[9].Value = convert2int(txt_CurrentQty6); // ((txt_CurrentQty6.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty6.Text));

                                paramsToStore[10] = new SqlParameter("@ss7", SqlDbType.Int);
                                paramsToStore[10].Value = convert2int(txt_CurrentQty7); // ((txt_CurrentQty7.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty7.Text));

                                paramsToStore[11] = new SqlParameter("@ss8", SqlDbType.Int);
                                paramsToStore[11].Value = convert2int(txt_CurrentQty8); //((txt_CurrentQty8.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty8.Text));

                                paramsToStore[12] = new SqlParameter("@ss9", SqlDbType.Int);
                                paramsToStore[12].Value = convert2int(txt_CurrentQty9); // ((txt_CurrentQty9.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty9.Text));

                                paramsToStore[13] = new SqlParameter("@ss10", SqlDbType.Int);
                                paramsToStore[13].Value = convert2int(txt_CurrentQty10); //((txt_CurrentQty10.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty10.Text));

                                paramsToStore[14] = new SqlParameter("@ss11", SqlDbType.Int);
                                paramsToStore[14].Value = convert2int(txt_CurrentQty11); //((txt_CurrentQty11.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty11.Text));

                                paramsToStore[15] = new SqlParameter("@ss12", SqlDbType.Int);
                                paramsToStore[15].Value = convert2int(txt_CurrentQty12); //((txt_CurrentQty12.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty12.Text));

                                paramsToStore[16] = new SqlParameter("@ss13", SqlDbType.Int);
                                paramsToStore[16].Value = convert2int(txt_CurrentQty13); //((txt_CurrentQty13.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty13.Text));

                                paramsToStore[17] = new SqlParameter("@ss14", SqlDbType.Int);
                                paramsToStore[17].Value = convert2int(txt_CurrentQty14); //((txt_CurrentQty14.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty14.Text));

                                paramsToStore[18] = new SqlParameter("@ss15", SqlDbType.Int);
                                paramsToStore[18].Value = convert2int(txt_CurrentQty15); //((txt_CurrentQty15.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty15.Text));

                                paramsToStore[19] = new SqlParameter("@Date", SqlDbType.NVarChar);
                                paramsToStore[19].Size = 50;
                                paramsToStore[19].Value = Request.QueryString["Date"].ToString().Trim();

                                paramsToStore[20] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                                paramsToStore[20].Size = 50;
                                paramsToStore[20].Value = Request.QueryString["Premises"].ToString().Trim();

                                paramsToStore[21] = new SqlParameter("@Line_No", SqlDbType.NVarChar);
                                paramsToStore[21].Size = 10;
                                paramsToStore[21].Value = Request.QueryString["LineNO"].ToString().Trim();

                                paramsToStore[22] = new SqlParameter("Hour_No", SqlDbType.Int);
                                paramsToStore[22].Value = Request.QueryString["Hour"].ToString().Trim();
                                if (Session.Count == 0)
                                {
                                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expire!Please Re-Login To Continue.');", true);
                                }
                                paramsToStore[23] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                                paramsToStore[23].Size = 50;
                                paramsToStore[23].Value = Session["LoginName"].ToString();

                                paramsToStore[24] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                                paramsToStore[24].Size = 50;
                                paramsToStore[24].Value = softUserName;

                                paramsToStore[25] = new SqlParameter("@dep_id", SqlDbType.Int);
                                paramsToStore[25].Size = 50;
                                paramsToStore[25].Value = Request.QueryString["dep_id"].ToString();

                                paramsToStore[26] = new SqlParameter("@process_code", SqlDbType.VarChar);
                                paramsToStore[26].Value = Request.QueryString["Process_code"].ToString();

                                paramsToStore[27] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
                                paramsToStore[27].Value = Request.QueryString["pr_ordercode"].ToString();

                                paramsToStore[28] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
                                paramsToStore[28].Value = Request.QueryString["pr_recieveall"].ToString();


                                paramsToStore[29] = new SqlParameter("@challanNo", SqlDbType.VarChar);
                                paramsToStore[29].Value = lblchallanno.Text;
                                paramsToStore[30] = new SqlParameter("@jobber", SqlDbType.Int);
                                paramsToStore[30].Value = ddlJobber.SelectedValue;

                                paramsToStore[31] = new SqlParameter("@keyNoParam", SqlDbType.VarChar);
                                paramsToStore[31].Value = lblkeyNumberGrid.Text;

                                paramsToStore[32] = new SqlParameter("@edpNoParam", SqlDbType.VarChar);
                                paramsToStore[32].Value = lbledpno.Text;
                                paramsToStore[33] = new SqlParameter("@remark", SqlDbType.VarChar);
                                paramsToStore[33].Value = txtremark.Text;
                                paramsToStore[34] = new SqlParameter("@Floor", SqlDbType.VarChar);
                                paramsToStore[34].Value = DDLFloor.SelectedValue;

                                paramsToStore[35] = new SqlParameter("@AliasCompany", SqlDbType.VarChar);
                                paramsToStore[35].Value = DDLCompany.SelectedValue;

                                int ret2 = 0;
                                ret2 = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertHourWiseProd_Size_new", paramsToStore);
                                ret = ret + ret2;
                            }

                        }


                    }
                    catch
                    {
                    }
                    
                    if (ret != 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);
                        if (SaveAfterChallanFF(lblchallanno.Text, lblkeyNo.Text, "FINAL_AVG", StyleID) == true)
                        { }
                        //  ShowUserInfoModalPopUp2.Hide();
                        ShowUserInfoModalPopUp.Hide();
                        ShowUserInfoModalPopUp2.Hide();

                        //////Print Section --Add Mode
                        ////DataTable dtextraPer = new DataTable();
                        ////try { dtextraPer = commanclass.GetExtaPer(lblkeyNo.Text); }
                        ////catch { }
                        //////********************************************************************************************************************************************//*******************************End Section
                        ////string url = string.Empty;
                        ////url = "../../Order/Print_Challan/Default_PrintPopup.aspx?ChllanNo=" + lblchallanno.Text + "&ItemName=" + lblordername.Text + "&Extra_Per=" + dtextraPer.Rows[0]["EXTRA_PER"].ToString() + "";
                        ////string s = "window.open('" + url + "', 'popup_window322ippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1' );";
                        ////Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "tmp", "<script type='text/javascript'>parent.ajaxwinprodrec.close();</script>", false);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured, Please Try Again.');", true);
                    }
                } //View State Close.
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Please Issue Fabric.Data Can Not Be Saved.');", true);
                    Bind();
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Final Avg. After Cuting Not Found.Please Entry In BOM and Try Again.');", true);
                Bind();
            }
        }

        else  //edit Mode
        {

            try
            {
                //lblcurdate.Text = DateTime.Now.ToString();
                if (Save_AfterFF() == true)  //Production Entry
                {
                    CheckFabricIssue(gv_ProdHourEntry, ch_ord_no, Request.QueryString["dep_id"].ToString(), lblkeyNo.Text, Request.QueryString["Premises"].ToString());
                  

                    try
                    {
                        if (ViewState["add"].ToString().Trim().ToUpper() == "ADD" && ViewState["tobesave"].ToString().Trim().ToUpper() == "YES")
                        {
                            for (int i = 0; i < gv_ProdHourEntry.Items.Count; i++)
                            {
                                Label lbl_OrderNo = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_OrderNo");
                                Label lbl_Style = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_Style");
                                Label lbl_StyleID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_StyleID");
                                Label lbl_ColorID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_ColorID");
                                Label lbl_PrintID = (Label)gv_ProdHourEntry.Items[i].FindControl("lbl_PrintID");
                                Label lbledpno = (Label)gv_ProdHourEntry.Items[i].FindControl("lbledpno");
                                TextBox txt_CurrentQty1 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty1");
                                TextBox txt_CurrentQty2 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty2");
                                TextBox txt_CurrentQty3 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty3");
                                TextBox txt_CurrentQty4 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty4");
                                TextBox txt_CurrentQty5 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty5");
                                TextBox txt_CurrentQty6 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty6");
                                TextBox txt_CurrentQty7 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty7");
                                TextBox txt_CurrentQty8 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty8");
                                TextBox txt_CurrentQty9 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty9");
                                TextBox txt_CurrentQty10 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty10");
                                TextBox txt_CurrentQty11 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty11");
                                TextBox txt_CurrentQty12 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty12");
                                TextBox txt_CurrentQty13 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty13");
                                TextBox txt_CurrentQty14 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty14");
                                TextBox txt_CurrentQty15 = (TextBox)gv_ProdHourEntry.Items[i].FindControl("txt_CurrentQty15");


                                if (txt_CurrentQty1.Text != "0" || txt_CurrentQty2.Text != "0" || txt_CurrentQty3.Text != "0" || txt_CurrentQty4.Text != "0" || txt_CurrentQty5.Text != "0" || txt_CurrentQty6.Text != "0" || txt_CurrentQty7.Text != "0" || txt_CurrentQty8.Text != "0" || txt_CurrentQty9.Text != "0" || txt_CurrentQty10.Text != "0" || txt_CurrentQty11.Text != "0" || txt_CurrentQty12.Text != "0" || txt_CurrentQty13.Text != "0" || txt_CurrentQty14.Text != "0" || txt_CurrentQty15.Text != "0")
                                {
                                    SqlParameter[] paramsToStore = new SqlParameter[33];

                                    paramsToStore[0] = new SqlParameter("@OrderNum", SqlDbType.NVarChar);
                                    paramsToStore[0].Size = 200;
                                    paramsToStore[0].Value = lbl_OrderNo.Text;

                                    paramsToStore[1] = new SqlParameter("@Style", SqlDbType.NVarChar);
                                    paramsToStore[1].Size = 200;
                                    paramsToStore[1].Value = lbl_StyleID.Text;

                                    paramsToStore[2] = new SqlParameter("@ColorID", SqlDbType.Int);
                                    paramsToStore[2].Value = lbl_ColorID.Text;


                                    paramsToStore[3] = new SqlParameter("@PrintID", SqlDbType.Int);
                                    paramsToStore[3].Value = lbl_PrintID.Text;

                                    paramsToStore[4] = new SqlParameter("@ss1", SqlDbType.Int);
                                    paramsToStore[4].Value = convert2int(txt_CurrentQty1); // ((txt_CurrentQty1.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty1.Text));

                                    paramsToStore[5] = new SqlParameter("@ss2", SqlDbType.Int);
                                    paramsToStore[5].Value = convert2int(txt_CurrentQty2); // ((txt_CurrentQty2.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty2.Text));

                                    paramsToStore[6] = new SqlParameter("@ss3", SqlDbType.Int);
                                    paramsToStore[6].Value = convert2int(txt_CurrentQty3); // ((txt_CurrentQty3.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty3.Text));

                                    paramsToStore[7] = new SqlParameter("@ss4", SqlDbType.Int);
                                    paramsToStore[7].Value = convert2int(txt_CurrentQty4); // ((txt_CurrentQty4.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty4.Text));

                                    paramsToStore[8] = new SqlParameter("@ss5", SqlDbType.Int);
                                    paramsToStore[8].Value = convert2int(txt_CurrentQty5); // ((txt_CurrentQty5.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty5.Text));

                                    paramsToStore[9] = new SqlParameter("@ss6", SqlDbType.Int);
                                    paramsToStore[9].Value = convert2int(txt_CurrentQty6); // ((txt_CurrentQty6.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty6.Text));

                                    paramsToStore[10] = new SqlParameter("@ss7", SqlDbType.Int);
                                    paramsToStore[10].Value = convert2int(txt_CurrentQty7); // ((txt_CurrentQty7.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty7.Text));

                                    paramsToStore[11] = new SqlParameter("@ss8", SqlDbType.Int);
                                    paramsToStore[11].Value = convert2int(txt_CurrentQty8); // ((txt_CurrentQty8.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty8.Text));

                                    paramsToStore[12] = new SqlParameter("@ss9", SqlDbType.Int);
                                    paramsToStore[12].Value = convert2int(txt_CurrentQty9); // ((txt_CurrentQty9.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty9.Text));

                                    paramsToStore[13] = new SqlParameter("@ss10", SqlDbType.Int);
                                    paramsToStore[13].Value = convert2int(txt_CurrentQty10); // ((txt_CurrentQty10.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty10.Text));

                                    paramsToStore[14] = new SqlParameter("@ss11", SqlDbType.Int);
                                    paramsToStore[14].Value = convert2int(txt_CurrentQty11); // ((txt_CurrentQty11.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty11.Text));

                                    paramsToStore[15] = new SqlParameter("@ss12", SqlDbType.Int);
                                    paramsToStore[15].Value = convert2int(txt_CurrentQty12); //((txt_CurrentQty12.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty12.Text));

                                    paramsToStore[16] = new SqlParameter("@ss13", SqlDbType.Int);
                                    paramsToStore[16].Value = convert2int(txt_CurrentQty13); // ((txt_CurrentQty13.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty13.Text));

                                    paramsToStore[17] = new SqlParameter("@ss14", SqlDbType.Int);
                                    paramsToStore[17].Value = convert2int(txt_CurrentQty14); //((txt_CurrentQty14.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty14.Text));

                                    paramsToStore[18] = new SqlParameter("@ss15", SqlDbType.Int);
                                    paramsToStore[18].Value = convert2int(txt_CurrentQty15); // ((txt_CurrentQty15.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty15.Text));

                                    paramsToStore[19] = new SqlParameter("@Date", SqlDbType.NVarChar);
                                    paramsToStore[19].Size = 50;
                                    paramsToStore[19].Value = Convert.ToDateTime(lbl_Date.Text).ToString("dd/MMM/yyyy");

                                    paramsToStore[20] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                                    paramsToStore[20].Size = 50;
                                    paramsToStore[20].Value = Request.QueryString["Premises"].ToString().Trim();

                                    paramsToStore[21] = new SqlParameter("@Line_No", SqlDbType.NVarChar);
                                    paramsToStore[21].Size = 10;
                                    paramsToStore[21].Value = "0";

                                    paramsToStore[22] = new SqlParameter("Hour_No", SqlDbType.Int);
                                    paramsToStore[22].Value = "0";
                                    SessionCheck();
                                    paramsToStore[23] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                                    paramsToStore[23].Size = 50;
                                    paramsToStore[23].Value = Session["LoginName"].ToString();

                                    paramsToStore[24] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                                    paramsToStore[24].Size = 50;
                                    paramsToStore[24].Value = softUserName;

                                    paramsToStore[25] = new SqlParameter("@dep_id", SqlDbType.Int);
                                    paramsToStore[25].Size = 50;
                                    paramsToStore[25].Value = Request.QueryString["dep_id"].ToString();

                                    paramsToStore[26] = new SqlParameter("@process_code", SqlDbType.VarChar);
                                    paramsToStore[26].Value = Request.QueryString["Process_code"].ToString();

                                    paramsToStore[27] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
                                    paramsToStore[27].Value = Request.QueryString["pr_ordercode"].ToString();

                                    paramsToStore[28] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
                                    paramsToStore[28].Value = Request.QueryString["pr_recieveall"].ToString();
                                    paramsToStore[29] = new SqlParameter("@ChallanOrdNo", SqlDbType.VarChar);
                                    paramsToStore[29].Value = ddl_OrderNo.SelectedValue;
                                    paramsToStore[30] = new SqlParameter("@jobber", SqlDbType.Int);
                                    paramsToStore[30].Value = ddlJobber.SelectedValue;
                                    paramsToStore[31] = new SqlParameter("@remark", SqlDbType.VarChar);
                                    paramsToStore[31].Value = txtremark.Text;
                                    paramsToStore[32] = new SqlParameter("@edp_Number", SqlDbType.VarChar);
                                    paramsToStore[32].Value = lbledpno.Text;
                                    int ret2 = 0;
                                    ret2 = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_UpdateReceive", paramsToStore);
                                    ret = ret + ret2;
                                }

                            }
                        } //View State Close
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Please Issue Fabric.Data Can Not Be Saved.');", true);
                            return;
                        }
                        if (ret != 0)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);
                            // ret = commanclass.Update_StyleAvgLog(lblcurdate.Text, ddl_OrderNo.SelectedValue);
                            SaveAfterChallanFF(ddl_OrderNo.SelectedValue, lblkeyNo.Text, "FINAL_AVG", StyleID);
                            btnFinalSave.Visible = false;
                            //  string url = "../../../View/Received/Default.aspx?dep_id=" + Request.QueryString["Dep_id"].ToString() + "";
                            // string s = "window.open('" + url + "', 'mywindow', 'width=1267,height=1000,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
                            // Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
                            ShowUserInfoModalPopUp2.Hide();
                            //////Print Section  --Edit Mode

                            ////DataTable dtextraPer = new DataTable();
                            ////try { dtextraPer = commanclass.GetExtaPer(lblkeyNo.Text); }
                            ////catch { }
                            //////********************************************************************************************************************************************//*******************************End Section
                            ////string url = string.Empty;
                            ////url = "../../Order/Print_Challan/Default_PrintPopup.aspx?ChllanNo=" + ddl_OrderNo.SelectedValue + "&ItemName=" + lblordername.Text + "&Extra_Per=" + dtextraPer.Rows[0]["EXTRA_PER"].ToString() + "";
                            ////string s = "window.open('" + url + "', 'popup_window322ippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1' );";
                            ////Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Close_Window", "self.close();", true);//this will close the page on button click "Close_Window", "self.close();", true);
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
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Final Avg. After Cuting Not Found.Please Entry In BOM and Try Again.');", true);
                    //  Bind();
                    return;
                }
            }
            catch { }
        } //Main Else End
    }

    #region BindGrid Fabric Receving
    public void BindGridFabreceiving(string Key_number, string Style, string Compcode, string EDPQty, string FabricAvg)
    {
        DataSet ds = new DataSet();
        SqlParameter[] param = new SqlParameter[6];
        param[0] = new SqlParameter("@Ch_Ord_no", SqlDbType.VarChar);
        param[0].Value = Key_number;
        param[1] = new SqlParameter("@Key_number", SqlDbType.VarChar);
        param[1].Value = Key_number;
        param[2] = new SqlParameter("@Style", SqlDbType.VarChar);
        param[2].Value = Style;
        param[3] = new SqlParameter("@Compcode", SqlDbType.VarChar);
        param[3].Value = Compcode;

        param[4] = new SqlParameter("@EDPQty", SqlDbType.VarChar);
        param[4].Value = EDPQty;

        param[5] = new SqlParameter("@FabricAvg", SqlDbType.VarChar);
        param[5].Value = FabricAvg;

        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLReceiveApproval", param);

        GVFabricReceiveapproval.DataSource = ds.Tables[0];
        ViewState["GridOldData1"] = ds.Tables[1];
        ViewState["GridOldData"] = ds.Tables[0];
        GVFabricReceiveapproval.DataBind();
    }
    #endregion
    #region Pageindexchange
    protected void GVFabricReceiveapproval_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            GVFabricReceiveapproval.PageIndex = e.NewPageIndex;
            DataTable dt = (DataTable)ViewState["GridOldData"];
            GVFabricReceiveapproval.DataSource = dt;
            GVFabricReceiveapproval.DataBind();
            ModalPopUpFabReceive.Show();
        }
        catch { }
    }
    #endregion
    #region button Approval
    protected void BtnApprove_Click(object sender, EventArgs e)
    {
        int ret = 0;
        if (ValidateFabRec())
        {

        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('App Qty Can Not Be greater than Bal. Qty !');", true);
            ShowUserInfoModalPopUp.Show();
            ModalPopUpFabReceive.Show();
            return;
        }

        for (int i = 0; i < GVFabricReceiveapproval.Rows.Count; i++)
        {
            HiddenField HStyleID = (HiddenField)GVFabricReceiveapproval.Rows[i].FindControl("HStyleID");
            Label Lbl_Key_Number = (Label)GVFabricReceiveapproval.Rows[i].FindControl("Lbl_Key_Number");
            Label LblChallanNo = (Label)GVFabricReceiveapproval.Rows[i].FindControl("LblChallanNo");
            TextBox TxtApp_Qty = (TextBox)GVFabricReceiveapproval.Rows[i].FindControl("TxtApp_Qty");
            TextBox TxtApp_LQty = (TextBox)GVFabricReceiveapproval.Rows[i].FindControl("TxtApp_LQty");
            CheckBox ChkSelect = (CheckBox)GVFabricReceiveapproval.Rows[i].FindControl("ChkSelect");

            HiddenField HFabID = (HiddenField)GVFabricReceiveapproval.Rows[i].FindControl("HFabID");
            HiddenField HPrintID = (HiddenField)GVFabricReceiveapproval.Rows[i].FindControl("HPrintID");
            HiddenField HColorId = (HiddenField)GVFabricReceiveapproval.Rows[i].FindControl("HColorId");
            HiddenField HQualityID = (HiddenField)GVFabricReceiveapproval.Rows[i].FindControl("HQualityID");


            if (TxtApp_Qty.Text != "" && TxtApp_Qty.Text != "0")
            {
                SqlParameter[] paramsToStore = new SqlParameter[12];
                paramsToStore[0] = new SqlParameter("@Key_number", SqlDbType.NVarChar);
                paramsToStore[0].Value = Lbl_Key_Number.Text;

                paramsToStore[1] = new SqlParameter("@Style", SqlDbType.NVarChar);
                paramsToStore[1].Value = HStyleID.Value;

                paramsToStore[2] = new SqlParameter("@ChallanNo", SqlDbType.NVarChar);
                paramsToStore[2].Value = LblChallanNo.Text;

                paramsToStore[3] = new SqlParameter("@FabId", SqlDbType.Int);
                paramsToStore[3].Value = (HFabID.Value == "" ? "0" : HFabID.Value);

                paramsToStore[4] = new SqlParameter("@PrintId", SqlDbType.Int);
                paramsToStore[4].Value = (HPrintID.Value == "" ? "0" : HPrintID.Value);

                paramsToStore[5] = new SqlParameter("@ColorId", SqlDbType.Int);
                paramsToStore[5].Value = (HColorId.Value == "" ? "0" : HColorId.Value);

                paramsToStore[6] = new SqlParameter("@QualityId", SqlDbType.VarChar);
                paramsToStore[6].Value = (HQualityID.Value == "" ? "0" : HQualityID.Value);

                paramsToStore[7] = new SqlParameter("@AppQty", SqlDbType.VarChar);
                paramsToStore[7].Value = (TxtApp_Qty.Text == "" ? "0" : TxtApp_Qty.Text);

                paramsToStore[8] = new SqlParameter("@AppLQty", SqlDbType.VarChar);
                paramsToStore[8].Value = (TxtApp_LQty.Text == "" ? "0" : TxtApp_LQty.Text);

                paramsToStore[9] = new SqlParameter("@UserName", SqlDbType.VarChar);
                paramsToStore[9].Value = Session["LoginName"].ToString();

                paramsToStore[10] = new SqlParameter("@IPAddress", SqlDbType.VarChar);
                paramsToStore[10].Value = Request.UserHostAddress;

                paramsToStore[11] = new SqlParameter("@Compcode", SqlDbType.VarChar);
                paramsToStore[11].Value = Request.QueryString["Premises"].ToString().Trim();

                ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_OLUpDateReceive", paramsToStore);
            }
        }
        if (ret > 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Record Update Successfully !');", true);

        }
        //else
        //{
        //    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Some error occur Please try later !');", true);
        //    return;
        //}
        ShowUserInfoModalPopUp.Show();
        return;



    }
    #endregion
    #region ItemCreated
    protected void GVFabricReceiveapproval_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            TextBox TxtApp_Qty = (TextBox)e.Row.FindControl("TxtApp_Qty");
            TextBox TxtApp_LQty = (TextBox)e.Row.FindControl("TxtApp_LQty");

            TxtApp_Qty.Attributes.Add("Onchange", "CheckRow('" + e.Row.RowIndex + "')");
            TxtApp_LQty.Attributes.Add("Onchange", "CheckRow('" + e.Row.RowIndex + "')");
        }
    }
    #endregion

    public Boolean ValidateFabRec()
    {
        int check = 0;

        for (int i = 0; i < GVFabricReceiveapproval.Rows.Count; i++)
        {

            TextBox TxtApp_Qty = (TextBox)GVFabricReceiveapproval.Rows[i].FindControl("TxtApp_Qty");
            Label LblBalQty = (Label)GVFabricReceiveapproval.Rows[i].FindControl("LblBalQty");
            if (float.Parse(TxtApp_Qty.Text) > float.Parse(LblBalQty.Text))
            {
                check = 0;
                return false;
            }
            else
            {
                check = 1;
            }
        }
        if (check == 1)
            return true;
        else
            return false;
    }
    protected void imgConfirmData_Click(object sender, ImageClickEventArgs e)
    {
        //string EDPQTy = GetStringEDPQty(gv_ProdHourEntry);
        //   string ProdAvg = Getgrd_ProductionAvgString(grd_ProductionAvg);
        //   BindGridFabreceiving("15-8197", "", HCompcode.Value, "", "");
        //   DataTable dt = new DataTable();

        //       ModalPopUpFabReceive.Show();
    }
    protected void lbl_Date_TextChanged(object sender, EventArgs e)
    {

        GenerateChallanNo(Request.QueryString["Premises"].ToString(), Request.QueryString["Date"].ToString(), Request.QueryString["key_number"].ToString(), Request.QueryString["Dep_id"].ToString());
        //GenerateChallanNo(Request.QueryString["Premises"].ToString(), Request.QueryString["Date"].ToString(), Request.QueryString["KeyNo"].ToString(), Request.QueryString["Dept"].ToString());
        Bind();
    }
}

