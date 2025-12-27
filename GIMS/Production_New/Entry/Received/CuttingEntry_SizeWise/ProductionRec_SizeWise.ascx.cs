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

public partial class Production_ControlsRec_SizeWiseEntryProd : System.Web.UI.UserControl
{
       int Permission = 1;
       GGWebService CompDet = new GGWebService();
       CommanClass commanclass = new CommanClass();
       int flagMinAvg=0;
       string BCompCode = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        BCompCode = Request.QueryString["Premises"].ToString();
        if (!Page.IsPostBack)
        {
            try
            {
                if (lblMode.Text == "Add Mode")
                {
                    lbl_Hourno.Text = ((Request.QueryString["Hour"].ToString() == "0") ? "All" : Request.QueryString["Hour"].ToString());
                    lbl_Date.Text = Request.QueryString["Date"].ToString();
                    lblLine.Text = Request.QueryString["LineNO"].ToString();
                    lbl_Hourno.Text = ((Request.QueryString["Hour"].ToString() == "0") ? "All" : Request.QueryString["Hour"].ToString());
                    lblcurdate.Text = Request.QueryString["Date"].ToString();
                    lbl_Permises.Text = Request.QueryString["Premises"].ToString();
                    lblLine.Visible = false;
                    lblLine.Text = "";
                    td_lineno.Visible = false;
                    tdhour.Visible = false;
                    lbl_Hourno.Visible = false;    
                }
                else  //Edit Mode
                {
                       lblLine.Visible = false;
                        lblLine.Text = "";
                        td_lineno.Visible = false;
                        tdhour.Visible = false;
                        lbl_Hourno.Visible = false;
                        if (Request.QueryString["dep_id"].ToString() == "5")
                            TimeCheckEditMode(Request.QueryString["dep_id"].ToString(),BCompCode);
                        else
                            TimeCheckEditModeOther(Request.QueryString["dep_id"].ToString(),BCompCode);
                    DateTime orderdate = DateTime.Parse(lbl_Date.Text);
                    DateTime checkdate = DateTime.Parse(lblcheckdate.Text);
                    int days = (orderdate - checkdate).Days;

                    //   Console.WriteLine(days);
                    if (days == 0 )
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
                    if (orderdate.ToString("dd-MMM-yyyy")==DateTime.Now.ToString("dd-MMM-yyyy"))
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
        if (ViewState["dt"] != null)
        {
            DataTable dt = (DataTable)ViewState["dt"];
            BindHeaderText(dt);
        }
    }
    #region CheckDate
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
                lblcheckdate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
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
               try
               {
                 dtt = BindGrid(Request.QueryString["Styles"].ToString(), "", "");
               }
               catch
               { }
               int depart = int.Parse(Request.QueryString["dep_id"].ToString());
           ViewState["dt"] = dtt;
           gv_ProdHourEntry.DataSource = dtt;
           gv_ProdHourEntry.DataBind();
           if (dtt.Rows.Count > 0)
           {
               BindHeaderText(dtt);
               ddlJobber_SelectedIndexChanged(new object(), new EventArgs());
               FillJobberToParty(commanclass.GetJobberRec(depart));
           }
           else
           {
               FillJobberToParty(commanclass.GetJobberRec(depart));
               ViewState["dt"] = null;
           }
       }
       void BindValues()
       {
           string ch = string.Empty;
          
               txtDeliveryDate.Text = commanclass.GetDeliveryDateFun(Request.QueryString["key_number"].ToString());
               lblStyle.Text = Request.QueryString["styleName"].ToString();
               lbl_Date.Text = Request.QueryString["Date"].ToString();
               lblkeyNo.Text = Request.QueryString["key_number"].ToString();
               lblBuyer.Text = commanclass.GetBuyerName(Request.QueryString["buyerid"].ToString());
               int depart = int.Parse(Request.QueryString["Dep_id"].ToString());
               string[] styleIDs = Request.QueryString["Styles"].ToString().Trim().Split(',');
               FillJobberBasedStyleAddMode(styleIDs[0].ToString());
               string processName = string.Empty;
               processName = Request.QueryString["Department"].ToString();
               lblordername.Text = processName;
               
           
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

       void FillJobberToParty(string jobType)
       {
           SqlParameter[] param = new SqlParameter[1];
           param[0] = new SqlParameter("@jobtype", SqlDbType.VarChar);
           param[0].Value = jobType;
           DataTable dt = new DataTable();
           string str = string.Empty;
           str += "  select * from (select '0' as ptyName, '- Select -' as NAME union select    ptyName,NAME from jobberPro left join  PTY_MT on PTY_MT.Id=jobberPro.ptyName  ";
           str += "  where jobType like  '" + jobType + "' + '%' and NAME is not null and NAME <> '' and  Isnull(PTY_MT.UnitInHouse,0) = 1)p order by NAME";
           //  dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_FillJobber", param).Tables[0];
           dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
           if (dt.Rows.Count > 0)
               dropToParty.DataTextField = "NAME";
           dropToParty.DataValueField = "ptyName";
           dropToParty.DataSource = dt;
           dropToParty.DataBind();
       }
       void FillJobberBasedStyleAddMode(string style)
       {
           try
           { 
           SessionCheck();
           DataTable dt = commanclass.FillJobberByProcStyleBase(Session["CookieConnection"].ToString(), Request.QueryString["pr_ordercode"].ToString(), style,"");  
           if (dt.Rows.Count > 0)
           {
                 ddlJobber.DataSource = dt;
                 ddlJobber.DataTextField = "NAME";
                 ddlJobber.DataValueField = "Id";
                 ddlJobber.DataBind();      
           }
           ddlJobber.SelectedValue = dt.Rows[1]["id"].ToString(); 
           //string compcode = string.Empty;
           //for (int i = 0; i < dt.Rows.Count;i++ )
           //{
           //    compcode = dt.Rows[i]["compcode"].ToString();
           //}
           //    ddlJobber.SelectedValue =BCompCode;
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
       public DataTable BindGrid(string styleid, string clr, string prnt)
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
               paramsToStore[1].Value = Request.QueryString["Date"].ToString().Trim();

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
               paramsToStore[8].Value =BCompCode.Trim();

               paramsToStore[9] = new SqlParameter("@process_code", SqlDbType.VarChar);
               paramsToStore[9].Value = Request.QueryString["Process_code"].ToString();

               paramsToStore[10] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
               paramsToStore[10].Value = Request.QueryString["pr_ordercode"].ToString();

               paramsToStore[11] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
               paramsToStore[11].Value = Request.QueryString["pr_recieveall"].ToString();

               paramsToStore[12] = new SqlParameter("@jobber", SqlDbType.Int);
               paramsToStore[12].Value = ddlJobber.SelectedValue;
               paramsToStore[13] = new SqlParameter("@key_number", SqlDbType.VarChar);
               paramsToStore[13].Value = Request.QueryString["key_number"].ToString();
               dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectHourWiseProdWithSize_new", paramsToStore).Tables[0];

           }
           catch
           {
           }
           return dt;
       }
       void  BindGridJobberBase()
       {
       DataTable dtt=new DataTable();
        try
               {
                   dtt = BindGrid(Request.QueryString["Styles"].ToString(), "", "");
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

                else { txt_CurrentQty3.CssClass = "textbox display"; lbl_S3.CssClass = "display";  }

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

                else { txt_CurrentQty4.CssClass = "textbox display"; lbl_S4.CssClass = "display";  }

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

                else { txt_CurrentQty5.CssClass = "textbox display"; lbl_S5.CssClass = "display";  }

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
                else { txt_CurrentQty6.CssClass = "textbox display"; lbl_S6.CssClass = "display";  }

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
                else { txt_CurrentQty8.CssClass = "textbox display"; lbl_S8.CssClass = "display";  }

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

                else { txt_CurrentQty9.CssClass = "textbox display"; lbl_S9.CssClass = "display";  }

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
                else { txt_CurrentQty10.CssClass = "textbox display"; lbl_S10.CssClass = "display";  }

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

                else { txt_CurrentQty11.CssClass = "textbox display"; lbl_S11.CssClass = "display";  }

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

                else { txt_CurrentQty13.CssClass = "textbox display"; lbl_S13.CssClass = "display";  }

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

                else { txt_CurrentQty14.CssClass = "textbox display"; lbl_S14.CssClass = "display";  }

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

                else { txt_CurrentQty15.CssClass = "textbox display"; lbl_S15.CssClass = "display";  }
            }  


        }


    }
    #endregion
    #region Save
    public void Insert()
    {
        string ch_ord_no = "";
        SessionCheck();
     if ( CheckGridIfBlank(gv_ProdHourEntry)==true)
     {
         imgsave.Enabled = false;
         if (lblMode.Text == "Add Mode")
             ch_ord_no = lblchallanno.Text;
         else
             ch_ord_no = ddl_OrderNo.SelectedValue;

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
                     if (dtblcCHeck.Rows.Count>0)
                     {
                         if (dtblcCHeck.Rows[0]["issue_Balance"].ToString().Trim()=="Y")
                         {
                             CheckFabricIssue(gv_ProdHourEntry, ch_ord_no, Request.QueryString["dep_id"].ToString(), lblkeyNo.Text, Request.QueryString["Premises"].ToString());
                             if (ViewState["add"].ToString() == "add" || ViewState["tobesave"].ToString() == "yes")
                             {
                               ret=SaveRecord("1","","");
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

                     //Print Section
                     DataTable dtextraPer = new DataTable();
                     try { dtextraPer = commanclass.GetExtaPer(lblkeyNo.Text); }
                     catch { }
                     //********************************************************************************************************************************************//*******************************End Section
                     string url = string.Empty;
                     url = "../../Order/Print_Challan/Default_PrintPopup.aspx?ChllanNo=" + lblchallanno.Text + "&ItemName=" + lblordername.Text + "&Extra_Per=" + dtextraPer.Rows[0]["EXTRA_PER"].ToString() + "";
                     string s = "window.open('" + url + "', 'popup_window322ippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1' );";
                     Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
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
                     DataTable dtblcCHeck = GetIssueBalanceCheck(Request.QueryString["dep_id"].ToString());
                     if (dtblcCHeck.Rows.Count > 0)
                     {
                         if (dtblcCHeck.Rows[0]["issue_Balance"].ToString().Trim() == "Y" )
                         {
                             CheckFabricIssue(gv_ProdHourEntry, ch_ord_no, Request.QueryString["dep_id"].ToString(), lblkeyNo.Text, Request.QueryString["Premises"].ToString());
                             if (ViewState["add"].ToString() == "add" || ViewState["tobesave"].ToString() == "yes")
                             {
                                 ret = SaveRecord("2","","");
                             }
                             else
                             {
                                 ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Please Issue Fabric.Data Can Not Be Saved.');", true);
                                 Bind();
                             }
                         }
                         else
                         {
                             ret = SaveRecord("2", "", "");
                         }
                     }
                     if (ret != 0)
                     {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);
                        //Print Section
                        DataTable dtextraPer = new DataTable();
                        try { dtextraPer = commanclass.GetExtaPer(lblkeyNo.Text); }
                        catch { }
                        //********************************************************************************************************************************************//*******************************End Section
                        string url = string.Empty;
                        url = "../../Order/Print_Challan/Default_PrintPopup.aspx?ChllanNo=" + ddl_OrderNo.SelectedValue + "&ItemName=" + lblordername.Text + "&Extra_Per=" + dtextraPer.Rows[0]["EXTRA_PER"].ToString() + "";
                        string s = "window.open('" + url + "', 'popup_window322ippedDetaiChallangg', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1' );";
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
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

    public int convert2int(TextBox txt)
    {
        return (Convert.ToInt32((txt.Text == "") ? "0" : txt.Text) < 0 ? 0 : Convert.ToInt32((txt.Text == "") ? "0" : txt.Text));
    }

    int SaveRecord(string Mode,string LineNo,string HourNo)
    {
        int ret2 = 0;
        if (Mode=="1")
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
                    SqlParameter[] paramsToStore = new SqlParameter[35];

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
                    paramsToStore[4].Value = convert2int(txt_CurrentQty1); //  ((txt_CurrentQty1.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty1.Text));

                    paramsToStore[5] = new SqlParameter("@ss2", SqlDbType.Int);
                    paramsToStore[5].Value = convert2int(txt_CurrentQty2); //  ((txt_CurrentQty2.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty2.Text));

                    paramsToStore[6] = new SqlParameter("@ss3", SqlDbType.Int);
                    paramsToStore[6].Value = convert2int(txt_CurrentQty1); //  ((txt_CurrentQty3.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty3.Text));

                    paramsToStore[7] = new SqlParameter("@ss4", SqlDbType.Int);
                    paramsToStore[7].Value = convert2int(txt_CurrentQty4); //  ((txt_CurrentQty4.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty4.Text));

                    paramsToStore[8] = new SqlParameter("@ss5", SqlDbType.Int);
                    paramsToStore[8].Value = convert2int(txt_CurrentQty5); //  ((txt_CurrentQty5.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty5.Text));

                    paramsToStore[9] = new SqlParameter("@ss6", SqlDbType.Int);
                    paramsToStore[9].Value = convert2int(txt_CurrentQty6); //  ((txt_CurrentQty6.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty6.Text));

                    paramsToStore[10] = new SqlParameter("@ss7", SqlDbType.Int);
                    paramsToStore[10].Value = convert2int(txt_CurrentQty7); //  ((txt_CurrentQty7.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty7.Text));

                    paramsToStore[11] = new SqlParameter("@ss8", SqlDbType.Int);
                    paramsToStore[11].Value = convert2int(txt_CurrentQty8); //  ((txt_CurrentQty8.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty8.Text));

                    paramsToStore[12] = new SqlParameter("@ss9", SqlDbType.Int);
                    paramsToStore[12].Value = convert2int(txt_CurrentQty9); //  ((txt_CurrentQty9.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty9.Text));

                    paramsToStore[13] = new SqlParameter("@ss10", SqlDbType.Int);
                    paramsToStore[13].Value = convert2int(txt_CurrentQty10); //  ((txt_CurrentQty10.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty10.Text));

                    paramsToStore[14] = new SqlParameter("@ss11", SqlDbType.Int);
                    paramsToStore[14].Value = convert2int(txt_CurrentQty11); //  ((txt_CurrentQty11.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty11.Text));

                    paramsToStore[15] = new SqlParameter("@ss12", SqlDbType.Int);
                    paramsToStore[15].Value = convert2int(txt_CurrentQty12); //  ((txt_CurrentQty12.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty12.Text));

                    paramsToStore[16] = new SqlParameter("@ss13", SqlDbType.Int);
                    paramsToStore[16].Value = convert2int(txt_CurrentQty13); //  ((txt_CurrentQty13.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty13.Text));

                    paramsToStore[17] = new SqlParameter("@ss14", SqlDbType.Int);
                    paramsToStore[17].Value = convert2int(txt_CurrentQty14); //  ((txt_CurrentQty14.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty14.Text));

                    paramsToStore[18] = new SqlParameter("@ss15", SqlDbType.Int);
                    paramsToStore[18].Value = convert2int(txt_CurrentQty15); //  ((txt_CurrentQty15.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty15.Text));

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
                    paramsToStore[34] = new SqlParameter("@ToParty", SqlDbType.VarChar);
                    paramsToStore[34].Value = dropToParty.SelectedValue;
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
                    paramsToStore[4].Value = convert2int(txt_CurrentQty1); //  ((txt_CurrentQty1.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty1.Text));

                    paramsToStore[5] = new SqlParameter("@ss2", SqlDbType.Int);
                    paramsToStore[5].Value = convert2int(txt_CurrentQty2); //  ((txt_CurrentQty2.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty2.Text));

                    paramsToStore[6] = new SqlParameter("@ss3", SqlDbType.Int);
                    paramsToStore[6].Value = convert2int(txt_CurrentQty3); //  ((txt_CurrentQty3.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty3.Text));

                    paramsToStore[7] = new SqlParameter("@ss4", SqlDbType.Int);
                    paramsToStore[7].Value = convert2int(txt_CurrentQty4); //  ((txt_CurrentQty4.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty4.Text));

                    paramsToStore[8] = new SqlParameter("@ss5", SqlDbType.Int);
                    paramsToStore[8].Value = convert2int(txt_CurrentQty5); //  ((txt_CurrentQty5.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty5.Text));

                    paramsToStore[9] = new SqlParameter("@ss6", SqlDbType.Int);
                    paramsToStore[9].Value = convert2int(txt_CurrentQty6); //  ((txt_CurrentQty6.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty6.Text));

                    paramsToStore[10] = new SqlParameter("@ss7", SqlDbType.Int);
                    paramsToStore[10].Value = convert2int(txt_CurrentQty7); //  ((txt_CurrentQty7.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty7.Text));

                    paramsToStore[11] = new SqlParameter("@ss8", SqlDbType.Int);
                    paramsToStore[11].Value = convert2int(txt_CurrentQty8); //  ((txt_CurrentQty8.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty8.Text));

                    paramsToStore[12] = new SqlParameter("@ss9", SqlDbType.Int);
                    paramsToStore[12].Value = convert2int(txt_CurrentQty9); // ((txt_CurrentQty9.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty9.Text));

                    paramsToStore[13] = new SqlParameter("@ss10", SqlDbType.Int);
                    paramsToStore[13].Value = convert2int(txt_CurrentQty10); //  ((txt_CurrentQty10.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty10.Text));

                    paramsToStore[14] = new SqlParameter("@ss11", SqlDbType.Int);
                    paramsToStore[14].Value = convert2int(txt_CurrentQty11); //  ((txt_CurrentQty11.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty11.Text));

                    paramsToStore[15] = new SqlParameter("@ss12", SqlDbType.Int);
                    paramsToStore[15].Value = convert2int(txt_CurrentQty12); // ((txt_CurrentQty12.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty12.Text));

                    paramsToStore[16] = new SqlParameter("@ss13", SqlDbType.Int);
                    paramsToStore[16].Value = convert2int(txt_CurrentQty13); //  ((txt_CurrentQty13.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty13.Text));

                    paramsToStore[17] = new SqlParameter("@ss14", SqlDbType.Int);
                    paramsToStore[17].Value = convert2int(txt_CurrentQty14); //  ((txt_CurrentQty14.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty14.Text));

                    paramsToStore[18] = new SqlParameter("@ss15", SqlDbType.Int);
                    paramsToStore[18].Value = convert2int(txt_CurrentQty15); //  ((txt_CurrentQty15.Text.Trim() == "") ? 0 : int.Parse(txt_CurrentQty15.Text));

                    paramsToStore[19] = new SqlParameter("@Date", SqlDbType.NVarChar);
                    paramsToStore[19].Size = 50;
                    paramsToStore[19].Value = lbl_Date.Text;

                    paramsToStore[20] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                    paramsToStore[20].Size = 50;
                    paramsToStore[20].Value = Request.QueryString["Premises"].ToString().Trim();

                    paramsToStore[21] = new SqlParameter("@Line_No", SqlDbType.NVarChar);
                    paramsToStore[21].Size = 10;
                    paramsToStore[21].Value = 0;

                    paramsToStore[22] = new SqlParameter("Hour_No", SqlDbType.Int);
                    paramsToStore[22].Value = 0;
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
                    paramsToStore[32] = new SqlParameter("@ToParty", SqlDbType.VarChar);
                    paramsToStore[32].Value = dropToParty.SelectedValue;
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
    
    void CheckFabricIssue( RadGrid grdGrid,string ChallanNo,string PoProcessType,string Key_Number,string Compcode)
    {
        try
        {
            //GenerateChallanNo(Request.QueryString["Premises"].ToString(), Request.QueryString["Date"].ToString(), lblkeyNo.Text, Request.QueryString["dep_id"].ToString());
            DataTable dtedp = commanclass.GetEdpNo(Key_Number);
            string paramforAcc = string.Empty;
            string paramforFab = string.Empty;
            string QuaryForAcc = string.Empty;
            string EDPQTy = string.Empty;
            string CurrEdpQty = string.Empty;
            string firststr = string.Empty;
            firststr += "     Select Edpno, Sum(s1+s2+s3+s4+s5+s6+s7+s8+s9+s10+s11+s12+s13+s14+s15) As Qty From Production ";
            firststr += "     Where keyno = ''" + Key_Number + "'' And PoProcessType = ''" + PoProcessType + "'' And Ch_ord_no <>  ''" + ChallanNo + "'' Group By EdpNo ";

            string SecondStr = string.Empty;
            SecondStr += "    Select Edpno, Sum(S1) As S1, Sum(S2) As S2,";
            SecondStr += "     Sum(S3) As S3, Sum(S4) As S4, Sum(S5) As S5, Sum(S6) As S6, Sum(S7) As S7, Sum(S8) ";
            SecondStr += "     As S8, Sum(S9) As S9, Sum(S10) As S10, Sum(S11) As S11, Sum(S12) As S12, Sum(S13)";
            SecondStr += "     As S13, Sum(S14) As S14, Sum(S15) As S15 From Production Where keyno =''" + lblkeyNo.Text + "''";
            SecondStr += "     And PoProcessType = ''" + PoProcessType + "'' And Ch_ord_no <> ''" +  ChallanNo + "'' Group By EdpNo  ";


            for (int i = 0; i < grdGrid.Items.Count; i++)
            {
                Label lbl_OrderNo = (Label)grdGrid.Items[i].FindControl("lbl_OrderNo");
                Label lbl_Style = (Label)grdGrid.Items[i].FindControl("lbl_Style");
                Label lbl_StyleID = (Label)grdGrid.Items[i].FindControl("lbl_StyleID");
                Label lbl_ColorID = (Label)grdGrid.Items[i].FindControl("lbl_ColorID");
                Label lbl_PrintID = (Label)grdGrid.Items[i].FindControl("lbl_PrintID");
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
                Label lbl_EDPNO = (Label)grdGrid.Items[i].FindControl("lbledpno");

                if (txt_CurrentQty1.Text != "0" || txt_CurrentQty2.Text != "0" || txt_CurrentQty3.Text != "0" || txt_CurrentQty4.Text != "0" || txt_CurrentQty5.Text != "0" || txt_CurrentQty6.Text != "0" || txt_CurrentQty7.Text != "0" || txt_CurrentQty8.Text != "0" || txt_CurrentQty9.Text != "0" || txt_CurrentQty10.Text != "0" || txt_CurrentQty11.Text != "0" || txt_CurrentQty12.Text != "0" || txt_CurrentQty13.Text != "0" || txt_CurrentQty14.Text != "0" || txt_CurrentQty15.Text != "0")
                {
                    QuaryForAcc += "";

                    int tot_qty = 0;
                    //  tot_qty = int.Parse(txt_CurrentQty1.Text) + int.Parse(txt_CurrentQty2.Text) + int.Parse(txt_CurrentQty3.Text) + int.Parse(txt_CurrentQty4.Text) + int.Parse(txt_CurrentQty5.Text) + int.Parse(txt_CurrentQty6.Text) + int.Parse(txt_CurrentQty7.Text) + int.Parse(txt_CurrentQty8.Text) + int.Parse(txt_CurrentQty9.Text) + int.Parse(txt_CurrentQty10.Text) + int.Parse(txt_CurrentQty11.Text) + int.Parse(txt_CurrentQty12.Text) + int.Parse(txt_CurrentQty13.Text) + int.Parse(txt_CurrentQty14.Text) + int.Parse(txt_CurrentQty15.Text);
                    tot_qty = ((txt_CurrentQty1.Text == "") ? 0 : int.Parse(txt_CurrentQty1.Text)) + ((txt_CurrentQty2.Text == "") ? 0 : int.Parse(txt_CurrentQty2.Text)) + ((txt_CurrentQty3.Text == "") ? 0 : int.Parse(txt_CurrentQty3.Text)) + ((txt_CurrentQty4.Text == "") ? 0 : int.Parse(txt_CurrentQty4.Text)) + ((txt_CurrentQty5.Text == "") ? 0 : int.Parse(txt_CurrentQty5.Text)) + ((txt_CurrentQty6.Text == "") ? 0 : int.Parse(txt_CurrentQty6.Text)) + ((txt_CurrentQty7.Text == "") ? 0 : int.Parse(txt_CurrentQty7.Text)) + ((txt_CurrentQty8.Text == "") ? 0 : int.Parse(txt_CurrentQty8.Text)) + ((txt_CurrentQty9.Text == "") ? 0 : int.Parse(txt_CurrentQty9.Text)) + ((txt_CurrentQty10.Text == "") ? 0 : int.Parse(txt_CurrentQty10.Text)) + ((txt_CurrentQty11.Text == "") ? 0 : int.Parse(txt_CurrentQty11.Text)) + ((txt_CurrentQty12.Text == "") ? 0 : int.Parse(txt_CurrentQty12.Text)) + ((txt_CurrentQty13.Text == "") ? 0 : int.Parse(txt_CurrentQty13.Text)) + ((txt_CurrentQty14.Text == "") ? 0 : int.Parse(txt_CurrentQty14.Text)) + ((txt_CurrentQty15.Text == "") ? 0 : int.Parse(txt_CurrentQty15.Text));

                    EDPQTy += " union all  Select ''" + lbl_EDPNO.Text + "'' As Edpno, " + tot_qty + " As Qty   ";
                    if (CurrEdpQty == "")
                    {
                        CurrEdpQty += "  Select ''" + lbl_EDPNO.Text + "'' As Edpno, " + tot_qty + " As Qty     ";
                    }
                    else
                    {
                        CurrEdpQty += " union all  Select ''" + lbl_EDPNO.Text + "'' As Edpno, " + tot_qty + " As Qty     ";
                    }
                    QuaryForAcc += " Union All Select ''" + lbl_EDPNO.Text + "'' As Edpno," + txt_CurrentQty1.Text + " S1," + txt_CurrentQty2.Text + " S2 ," + txt_CurrentQty3.Text + " S3," + txt_CurrentQty4.Text + " S4," + txt_CurrentQty5.Text + " S5," + txt_CurrentQty6.Text + " S6," + txt_CurrentQty7.Text + " S7," + txt_CurrentQty8.Text + " S8," + txt_CurrentQty9.Text + " S9," + txt_CurrentQty10.Text + " S10," + txt_CurrentQty11.Text + " S11," + txt_CurrentQty12.Text + " S12 ," + txt_CurrentQty13.Text + " S13," + txt_CurrentQty4.Text + " S14 ," + txt_CurrentQty15.Text + " S15     ";
                }
            }
            paramforAcc = firststr + EDPQTy;
            BindFabricIssue(Key_Number, Compcode, dtedp.Rows[0]["Edp_number"].ToString(), paramforAcc, (SecondStr + QuaryForAcc), CurrEdpQty, ChallanNo);
            ShowUserInfoModalPopUp2.Show();
        }
        catch { }
    }

    #endregion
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
    protected void btn_Save_Click(object sender, EventArgs e)
    {
        Insert();
    }
    protected void gv_ProdHourEntry_ItemCreated(object sender, GridItemEventArgs e)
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
        }
    }
    public int UpdateFinalMinAvg(string StyleFabId)
    {
        string str = string.Empty;
        decimal final_Avg = 0;
        str = "sp_GetFinalMinAvg '" + StyleFabId + "'";
        DataTable dt = new DataTable();
       
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count>0)
        {
            final_Avg =Convert.ToDecimal( dt.Rows[0]["Final_Avg"].ToString());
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
            ddl_CutPalla.SelectedValue = ((lblEndPalla.Text=="")?"0":"1");
            string str = string.Empty;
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
            if (FabAlIsssued - FabricToBeIssue >=0)
            {
                lblBalFabric.ForeColor = System.Drawing.Color.Green;
            }
            else if(FabAlIsssued-FabricToBeIssue<0)
            {
               
                lblBalFabric.ForeColor = System.Drawing.Color.Red;
                lblBalFabric.Text = lblBalFabric.Text.Replace("-", "");
              
            }
            float qty = 0;
            qty = float.Parse(lblFabAIssued.Text);
            float result = 0;  
            result = (qty - (qty * 2) / 100);
            if (ViewState["add"] != "not")
            {
                if (FabAlIsssued - FabricToBeIssue >= 0)
                {
                    ViewState["add"] = "Add";
                    ViewState["tobesave"] = "yes";
                }
                else if (result - FabricToBeIssue >= 0)
                {
                    ViewState["add"] = "Add";
                    ViewState["tobesave"] = "yes";
                }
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
    public void BindFabricIssue(string key_number, string compcode, string edp_number,string param2Acc,string param3acc,string strCurrent,string ChallanNo)
    {
        try
        {    
        DataTable dtacc = new DataTable();
        string str = string.Empty;
        str = "Sp_Cutting_Avg_Check_Accessory_new '" + key_number + "','" + compcode + "' ,'" + edp_number + "','" + param2Acc + "' ,'" + param3acc + "'   ";
        dtacc = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text,str).Tables[0];
        string strfab = string.Empty;
        strfab = "Sp_Cutting_Avg_Check_new '" + key_number + "','" + compcode + "' ,'" + edp_number + "','" + param2Acc + "' ,'"+strCurrent+"','"+ ChallanNo+"'  ";
        DataTable dtfab = new DataTable();
        dtfab = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text,strfab).Tables[0];
        if (dtacc.Rows.Count > 0)
        {}
        dtacc.Merge(dtfab);
        grd_FabricIssue.DataSource = dtacc;
        grd_FabricIssue.DataBind();
        }
        catch { }
    }
    protected void btnQuit_Click(object sender, EventArgs e)
    {
        ShowUserInfoModalPopUp2.Hide();
        if (lblMode.Text == "Add Mode")
            ScriptManager.RegisterStartupScript(this, this.GetType(), "tmp", "<script type='text/javascript'>parent.ajaxwinprodrec.close();</script>", false);
        else
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Close_Window", "self.close();", true);
    }
    void GenerateChallanNo(string compcode, string date, string keyNo, string processType)
    {
        string str = string.Empty;

        str = "select [dbo].[OL_Fun_Generate_Chalan_Order_NoOrder] ('" + compcode + "','" + date + "', '" + keyNo + "','" + processType + "','" + ddlJobber.SelectedValue + "') ChalanNo";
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
                str += "select top 1 Alias,NAME from Alias_Master left join PTY_MT on PTY_MT.Id=Alias_Master.Party   where CompCode='" +BCompCode + "' and party='" + ddlJobber.SelectedValue + "'  ";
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
                if (lblMode.Text == "Add Mode")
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
                    lbl_Date.Enabled= false;
                    tdOrderDate.InnerText = "Order Date";
                    txtDeliveryDate.Text = commanclass.GetDeliveryDateFun(dt.Rows[0]["KeyNo"].ToString());
                    txtDeliveryDate.Visible = true;
                    imgPrint.Enabled = false;
                    changeHeaderTextUpdate(dt.Rows[0]["Size_Type"].ToString());
                    ddlJobber_SelectedIndexChanged(new object(), new EventArgs());
                    int depart = int.Parse(Request.QueryString["dep_id"].ToString());
                    FillJobberToParty(commanclass.GetJobberRec(depart));
                    dropToParty.SelectedValue = dt.Rows[0]["From_Party"].ToString();
                    imgPrint.Visible = true;
                    imgPrint.Enabled = true;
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
        if (ddlJobber.SelectedValue =="0")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Data Can Not Be Saved Without Jobber.Please Select Jobber From List.');", true);
            ddlJobber.Focus();
            return;
        }
        else if (dropToParty.SelectedValue=="0")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Please Select To Party For Return.');", true);
            dropToParty.Focus();
           
            return;
        }
        try
        {
            Insert();
        }
       catch { }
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
            if (lblkeyNo.Text != "")
            {
                DataTable dtextraPer = new DataTable();
                try
                {
                    dtextraPer = commanclass.GetExtaPer(lblkeyNo.Text);
                    string url = string.Empty;
                    url = "../../Order/Print_Challan/Default_PrintPopup.aspx?ChllanNo=" + ddl_OrderNo.SelectedValue + "&ItemName=" + lblordername.Text + "&Extra_Per=" + dtextraPer.Rows[0]["Extra_Per"].ToString() + "";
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
            DataTable dt = commanclass.GetOrderNo(Session["CookieConnection"].ToString(), int.Parse(ddlJobber.SelectedValue), Request.QueryString["Dep_id"].ToString());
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
    public void BindEditMode( string Jobber,string ChallanOrderNo,string Dept,string Premises,string ProcessName)
    {
        try
        {
            ddlJobber.Enabled = false;
            FillJobber(commanclass.GetJobberRec(int.Parse(Dept)));
            ddlJobber.SelectedValue = Jobber;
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
    void EnableDisableEdit(string ProcessName,string Premises)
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
          
            if ((txt_CurrentQty1.Text != "0" && txt_CurrentQty1.Text.Trim() != "") || (txt_CurrentQty2.Text != "0" && txt_CurrentQty2.Text.Trim() != "") || (txt_CurrentQty3.Text != "0" && txt_CurrentQty3.Text.Trim()!="") || (txt_CurrentQty4.Text != "0" && txt_CurrentQty4.Text.Trim() !="") || (txt_CurrentQty5.Text != "0" && txt_CurrentQty5.Text.Trim() !="") || (txt_CurrentQty6.Text != "0" && txt_CurrentQty6.Text.Trim() !="") || (txt_CurrentQty7.Text != "0" && txt_CurrentQty7.Text.Trim() !="") || (txt_CurrentQty8.Text != "0" && txt_CurrentQty8.Text.Trim() !="") || (txt_CurrentQty9.Text != "0" && txt_CurrentQty9.Text.Trim() !="") || (txt_CurrentQty10.Text != "0" && txt_CurrentQty10.Text.Trim() !="") || ( txt_CurrentQty11.Text != "0" && txt_CurrentQty11.Text.Trim() !="") || ( txt_CurrentQty12.Text != "0" && txt_CurrentQty12.Text.Trim() !="") || (txt_CurrentQty13.Text != "0" && txt_CurrentQty13.Text.Trim() !="") || (txt_CurrentQty14.Text != "0" && txt_CurrentQty14.Text.Trim()!="") || (txt_CurrentQty15.Text != "0" && txt_CurrentQty15.Text.Trim()!=""))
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

}

