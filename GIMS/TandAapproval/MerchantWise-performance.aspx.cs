using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using EntityClass;
using DataAccess;
using Telerik.Web;
using System.Data;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;


public partial class TandAapproval_buyerwise_performance : System.Web.UI.Page
{

    static bool graph = false;
    static string StatusComplete = "";
    static DataTable dtBuyerDDL = new DataTable();
    static DataTable dtBuyerDDL2 = new DataTable();
    static bool Filter = false;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["UserProfile"] != null)
            {
                DP_Date.SelectedDate = DateTime.Now.AddMonths(3);
                getPermissions();
                MenuPermission();


                tblReport.Visible = false;
                PrintRpt.Visible = false;
                tblGlobalTAStatus.Visible = false;

                BindMerchant(DateTime.Now.AddMonths(3));
                Session["LastCompCode"] = Session["CookieConnection"].ToString();
                //dtBuyerDDL = TimeNAction.GetBuyerwiseDtls(Session["CookieConnection"].ToString());
                //ddlBuyer.DataSource = dtBuyerDDL;
                //ddlBuyer.DataBind();
                ddlBuyer.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
                tblLink.Visible = false;
                GV_MS.Visible = false;
                GV__BOM.Visible = false;
                GV_BomDtlsAccFab.Visible = false;
                tblBom.Visible = false;
                GV_TandA.Visible = false;
                BuyerDataBind();
                gvBuyer.Visible = true;
                lnkViewBom.Visible = false;
                lnkViewBOMGV.Visible = false;
                lblShipment.Visible = false;
                imgBOM.Visible = false;
                imgBOM2.Visible = false;
                lnViewGraph.ImageUrl = "images/bttn-filter-mode1.png";
                lnRemoveFilters.ImageUrl = "images/bttn-non-filter-mode1.png";
                lnViewGraph.Visible = false;
                lnRemoveFilters.Visible = false;
            }
            else
            {
                Response.Redirect("../Default.aspx");
            }
        }
        else
        {
            try
            {
                DropDownList DDL_Premisis = (DropDownList)Master.FindControl("DDL_Premisis"); ;
                Session["CookieConnection"] = GetCompCode_PremisesID(DDL_Premisis.SelectedValue.ToString().Trim()).Trim();

                string strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and id='" + DDL_Premisis.SelectedValue.ToString().Trim() + "'";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
                Session["CompanyUnit"] = dt.Rows[0]["PREMISES"].ToString();
            }
            catch
            { }
            if (Session["LastCompCode"].ToString() != Session["CookieConnection"].ToString())
            {
                FillGvDPwise();
                Session["LastCompCode"] = Session["CookieConnection"].ToString();
            }
        }
    }

    public static string GetCompCode_PremisesID(string premisesid)
    {

        string strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and id='" + premisesid + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt.Rows[0]["CompCode"].ToString();

    }

    protected void RdExDate_CheckedChanged(object sender, EventArgs e)
    {
        RdExDate.Checked = true;
        if (RdExDate.Checked == true)
        {
            RdPCD.Checked = false;
        }
        FillGvDPwise();
    }
    protected void RdPCD_CheckedChanged(object sender, EventArgs e)
    {
        RdPCD.Checked = true;
        if (RdPCD.Checked == true)
        {
            RdExDate.Checked = false;
        }
        FillGvDPwise();
    }


    private void BindMerchant(DateTime FirstDelDate)
    {
        ddlMerchant.Items.Clear();
        if(RdPCD.Checked == true)
            dtBuyerDDL2 = GetMerchantwiseDtls(Session["CookieConnection"].ToString(), FirstDelDate,1);
        else
            dtBuyerDDL2 = GetMerchantwiseDtls(Session["CookieConnection"].ToString(), FirstDelDate,2);
        //ddlMerchant.DataSource = dtBuyerDDL2;
        //ddlMerchant.DataValueField = "Merchant";
        //ddlMerchant.DataTextField = "Merchant";
        //ddlMerchant.DataBind();

        ddlMerchant.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        int initval = 1;
        for (int i = 0; i < dtBuyerDDL2.Rows.Count; i++)
        {
            
                float TotalCount = 0;//, CompleteCount = 0, mildCount = 0, CriticalCount = 0;
              //  float completePer = 0, mildPer = 0, CriticalPer = 0;

                string Qry = "";
          

                if (RdPCD.Checked != true)
                {
                    if (DDL_shipped.SelectedValue.ToString() == "Unshipped")
                    {
                        Qry = Qry + " and (StatusShipped='Un Shipped' or StatusShipped='Partial') and DATEADD(dd, 0, DATEDIFF(dd, 0, first_delivery_date))<=DATEADD(dd, 0, DATEDIFF(dd, 0, '" + FirstDelDate.ToString("dd-MMM-yyyy") + "'))";
                    }
                    else if (DDL_shipped.SelectedValue.ToString() == "Shipped")
                    {
                        Qry = Qry + " and (StatusShipped='Short Shipped' or StatusShipped='Shipped') and DATEADD(dd, 0, DATEDIFF(dd, 0, first_delivery_date))<=DATEADD(dd, 0, DATEDIFF(dd, 0, '" + FirstDelDate.ToString("dd-MMM-yyyy") + "'))";
                    }
                }
                else
                {
                    if (DDL_shipped.SelectedValue.ToString() == "Unshipped")
                    {
                        Qry = Qry + " and (StatusShipped='Un Shipped' or StatusShipped='Partial') and DATEADD(dd, 0, DATEDIFF(dd, 0, PCD))<=DATEADD(dd, 0, DATEDIFF(dd, 0, '" + FirstDelDate.ToString("dd-MMM-yyyy") + "'))";
                    }
                    else if (DDL_shipped.SelectedValue.ToString() == "Shipped")
                    {
                        Qry = Qry + " and (StatusShipped='Short Shipped' or StatusShipped='Shipped') and DATEADD(dd, 0, DATEDIFF(dd, 0, PCD))<=DATEADD(dd, 0, DATEDIFF(dd, 0, '" + FirstDelDate.ToString("dd-MMM-yyyy") + "'))";
                    }
                }

                DataTable dt = GetBuyerGraph(Session["CookieConnection"].ToString(), Qry);

                foreach (DataRow r in dt.Rows)
                {
                    if (r.ItemArray[0].ToString().ToUpper().Trim() == dtBuyerDDL2.Rows[i]["Merchant"].ToString().ToUpper().Trim())
                    {
                        TotalCount = TotalCount + 1;
                    }
                }
                if (TotalCount > 0)
                {
                    ddlMerchant.Items.Insert(initval, new System.Web.UI.WebControls.ListItem(dtBuyerDDL2.Rows[i]["Merchant"].ToString(), dtBuyerDDL2.Rows[i]["Merchant"].ToString()));
                    initval += 1;
                }            
        }

    }
    private void getPermissions()
    {
        DataTable dt = GetAuthority(Session["LoginName"].ToString(), Page.Request.AppRelativeCurrentExecutionFilePath.Remove(0, 2).ToString());
        if (dt.Rows.Count > 0)
        {
            if (dt.Rows.Count > 1)
            {
                if (Convert.ToBoolean(dt.Rows[1].ItemArray[0].ToString().ToLower() == "false") || (dt.Rows[1].ItemArray[0].ToString() == ""))
                {
                    Response.Redirect("../errorpage.aspx");
                }
            }
            else
                if (Convert.ToBoolean(dt.Rows[0].ItemArray[0].ToString().ToLower() == "false") || (dt.Rows[0].ItemArray[0].ToString() == ""))
                {
                    Response.Redirect("../errorpage.aspx");
                }
        }
        else
        {
            Response.Redirect("../errorpage.aspx");
        }
    }
    private void MenuPermission()
    {
        DataTable dt = GetAuthorityMenu(Session["LoginName"].ToString(), "TandAapproval/buyerwise-performance.aspx");
        if (dt.Rows.Count > 0)
        {
            if (dt.Rows[0]["PARENT_NODE"].ToString() != "")
            {
                string[] str = dt.Rows[0]["PARENT_NODE"].ToString().Split(',');
                if (str.Length > 0)
                {
                    if (str.Contains("Budgeting"))
                    {
                        Budgeting.Value = "true";
                    }
                    if (str.Contains("BOM"))
                    {
                        BOM.Value = "true";
                    }
                    if (str.Contains("TS"))
                    {
                        TS.Value = "true";
                    }
                    if (str.Contains("FS"))
                    {
                        FS.Value = "true";
                    }
                    if (str.Contains("TNA"))
                    {
                        TNA.Value = "true";
                    }
                    if (str.Contains("MR"))
                    {
                        MR.Value = "true";
                    }
                    if (str.Contains("PS"))
                    {
                        PS.Value = "true";
                    }
                }
                else
                {
                    Response.Redirect("../errorpage.aspx");
                }
            }
            else
            {
                Response.Redirect("../errorpage.aspx");
            }
        }
        else
        {
            Response.Redirect("../errorpage.aspx");
        }
    }
    public static DataTable GetAuthorityMenu(string loginname, string pageurl)
    {

        string strget = "SELECT [PARENT_NODE],[VIEW_PAGE],[FabAcc],[LocalImp]" +
        " FROM [TBL_USER_Permissions_New] where LOGIN_NAME='" + loginname + "' and PageText='Menu'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt;

    }
    private void BuyerDataBind()
    {
        gvBuyer.DataSource = dtBuyerDDL2;
        gvBuyer.DataBind();
    }
    protected void ddlBuyer_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlBuyer.SelectedValue == "All")
        {
            FillGrid();
            //lnkExport.Visible = true;
            //string strStyle = "";
            //DataTable dt1 = new DataTable();
            //for (int i = 0; i <= ddlBuyer.Items.Count - 1; i++)
            //{
            //    if (ddlBuyer.Items[i].Value != "All" && ddlBuyer.Items[i].Value != "0")
            //    {
            //        strStyle += ddlBuyer.Items[i].Text + ",";
            //    }
            //}
            //if (strStyle != "")
            //{
            //    strStyle = strStyle.Trim(',');
            //    if (graph == false)
            //    {
            //        dt1 = GetAll(ddlMerchant.SelectedValue.ToString(), Session["CookieConnection"].ToString(), DDL_shipped.SelectedValue.ToString(), "", "", strStyle, DP_Date.SelectedDate.Value.ToString() == "" ? DateTime.Now.AddMonths(1) : Convert.ToDateTime(DP_Date.SelectedDate.Value));
            //    }
            //    else
            //    {
            //        dt1 = GetAll_Graph(ddlMerchant.SelectedValue.ToString(), StatusComplete, Session["CookieConnection"].ToString(), DDL_shipped.SelectedValue.ToString(), "", "", strStyle, DP_Date.SelectedDate.Value.ToString() == "" ? DateTime.Now.AddMonths(1) : Convert.ToDateTime(DP_Date.SelectedDate.Value));
            //    }
            //    DataGrid1.DataSource = dt1;
            //    DataGrid1.DataBind();
            //}
            ddlBrand.Items.Clear();

            ddlStyle.Items.Clear();

            ddlKeyNo.Items.Clear();
            
            //tblLink.Visible = false;
            //GV_MS.Visible = false;
            //GV__BOM.Visible = false;
            //GV_BomDtlsAccFab.Visible = false;
            //tblBom.Visible = false;
            //GV_TandA.Visible = false;
            //gvBuyer.Visible = false;
            //divLnk.Visible = false;
            //divViewHideBOMGV.Visible = false;
            ////  ddlBuyer.Enabled = false;
            //tblReport.Visible = false;
            //PrintRpt.Visible = false;
            //tblGlobalTAStatus.Visible = false;
        }
        else
        {

            lnkExport.Visible = false;
            Filter = false;
            lnRemoveFilters.ImageUrl = "images/bttn-non-filter-mode-over1.png";
            lnViewGraph.ImageUrl = "images/bttn-filter-mode1.png";

            graph = false;
            StatusComplete = "";
            //DataTable dt = TimeNAction.GetBrandwiseDtls(Convert.ToInt32(ddlBuyer.SelectedValue.ToString()), Session["CookieConnection"].ToString());
            DataTable dt = GetBrandwiseDtls(Convert.ToInt32(ddlBuyer.SelectedValue.ToString()), Session["CookieConnection"].ToString(),DP_Date.SelectedDate.Value);
            if (DDL_shipped.SelectedValue.ToString() == "Unshipped")
            {
                DataView dv = new DataView(dt);
                dv.RowFilter = "StatusShipped='Un Shipped' or StatusShipped='Partial'";
                ddlBrand.DataSource = dv;
            }
            else
                if (DDL_shipped.SelectedValue.ToString() == "Shipped")
                {
                    DataView dv = new DataView(dt);
                    dv.RowFilter = "StatusShipped='Short Shipped' or StatusShipped='Shipped'";
                    ddlBrand.DataSource = dv;
                }
                else
                {
                    ddlBrand.DataSource = dt;
                }
            ddlBrand.DataBind();
            ddlBrand.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
            ddlBrand.Items.Insert(1, new System.Web.UI.WebControls.ListItem("All", "All"));
            ddlStyle.Items.Clear();
            ddlStyle.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
            ddlKeyNo.Items.Clear();
            ddlKeyNo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
            tblLink.Visible = false;
            GV_MS.Visible = false;
            GV__BOM.Visible = false;
            GV_BomDtlsAccFab.Visible = false;
            tblBom.Visible = false;
            GV_TandA.Visible = false;
            gvBuyer.Visible = false;
            divLnk.Visible = false;
            divViewHideBOMGV.Visible = false;
            //  ddlBuyer.Enabled = false;
            tblReport.Visible = false;
            PrintRpt.Visible = false;
            tblGlobalTAStatus.Visible = false;
        }
    }

    void FillGrid()
    {
        try
        {
      
            string strStyle = "";
            DataTable dt1 = new DataTable();
            for (int i = 0; i <= ddlBrand.Items.Count - 1; i++)
            {
                if (ddlBrand.Items[i].Value != "All" && ddlBrand.Items[i].Value != "0")
                {
                    strStyle += ddlBrand.Items[i].Text + ",";
                }
            }
            if (strStyle != "")
            {
                strStyle = strStyle.Trim(',');
            }

            //if (graph == false)
            //{
                if (ddlBuyer.SelectedItem.Text == "All")
                    dt1 = GetAll(ddlMerchant.SelectedValue.ToString(), Session["CookieConnection"].ToString(), DDL_shipped.SelectedValue.ToString(), "", "", strStyle, DP_Date.SelectedDate.Value.ToString() == "" ? DateTime.Now.AddMonths(1) : Convert.ToDateTime(DP_Date.SelectedDate.Value));
                if (ddlStyle.SelectedItem.Text == "All")
                    dt1 = GetAll(ddlMerchant.SelectedValue.ToString(), Session["CookieConnection"].ToString(), DDL_shipped.SelectedValue.ToString(), ddlBuyer.SelectedValue.ToString(), ddlBrand.SelectedValue.ToString(), "", DP_Date.SelectedDate.Value.ToString() == "" ? DateTime.Now.AddMonths(1) : Convert.ToDateTime(DP_Date.SelectedDate.Value));
                if (ddlBrand.SelectedItem.Text == "All")
                    dt1 = GetAll(ddlMerchant.SelectedValue.ToString(), Session["CookieConnection"].ToString(), DDL_shipped.SelectedValue.ToString(), ddlBuyer.SelectedValue.ToString(), "", strStyle, DP_Date.SelectedDate.Value.ToString() == "" ? DateTime.Now.AddMonths(1) : Convert.ToDateTime(DP_Date.SelectedDate.Value));
                //else
            //    //    dt1 = GetAll(ddlMerchant.SelectedValue.ToString(), Session["CookieConnection"].ToString(), DDL_shipped.SelectedValue.ToString(), ddlBuyer.SelectedValue.ToString(), "", strStyle, DP_Date.SelectedDate.Value.ToString() == "" ? DateTime.Now.AddMonths(1) : Convert.ToDateTime(DP_Date.SelectedDate.Value));
            //}
            //else
            //{
            //    dt1 = GetAll_Graph(ddlMerchant.SelectedValue.ToString(), StatusComplete, Session["CookieConnection"].ToString(), DDL_shipped.SelectedValue.ToString(), ddlBuyer.SelectedValue.ToString(), "", strStyle, DP_Date.SelectedDate.Value.ToString() == "" ? DateTime.Now.AddMonths(1) : Convert.ToDateTime(DP_Date.SelectedDate.Value));
            //}

            DataTable newDT = new DataTable();

            if (ddlStatus.Text == "Completed")
            {
                var query = from r in dt1.AsEnumerable()
                            where r.Field<string>("Status") == "Complete"
                            select r;
                if (query != null || query.Count() != 0)
                    newDT = query.CopyToDataTable();
            }
            else if (ddlStatus.Text == "Delayed")
            {
                var query = from r in dt1.AsEnumerable()
                            where r.Field<int>("Delayed Days") < 0
                            select r;
                if (query != null || query.Count() != 0)
                    newDT = query.CopyToDataTable();
            }
            else if (ddlStatus.Text == "Due")
            {
                var query = from r in dt1.AsEnumerable()
                            //where r.Field<DateTime>("first_delivery_date") <= Convert.ToDateTime(DP_Date.SelectedDate.Value)
                            where r.Field<int>("Delayed Days") > 0 && r.Field<string>("Status") != "Complete"
                            select r;
                if (query != null || query.Count() != 0)
                    newDT = query.CopyToDataTable();
            }
            else
            {
                var query = from r in dt1.AsEnumerable()
                            select r;
                if (query != null || query.Count() != 0)
                    newDT = query.CopyToDataTable();
            }

            DataGrid1.DataSource = newDT;
            DataGrid1.DataBind();

            tblLink.Visible = false;
            GV_MS.Visible = false;
            GV__BOM.Visible = false;
            tblBom.Visible = false;
            GV_BomDtlsAccFab.Visible = false;
            GV_TandA.Visible = false;
            lnkViewBom.Visible = false;
            lnkViewBOMGV.Visible = false;
            lblShipment.Visible = false;
            divLnk.Visible = false;
            divViewHideBOMGV.Visible = false;
            tblReport.Visible = false;
            PrintRpt.Visible = false;
            tblGlobalTAStatus.Visible = false;            
            lnkExport.Visible = true;
        }
        catch { }

    }
    protected void ddlBrand_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlBrand.SelectedValue == "All")
        {
            FillGrid();
        }
        else
        {
            lnkExport.Visible = false;
            if (graph == false)
            {
                //DataTable dt = TimeNAction.GetStylewiseDtls(ddlBrand.SelectedItem.Text, Session["CookieConnection"].ToString());
                DataTable dt = GetStylewiseDtls(ddlBrand.SelectedItem.Text, Session["CookieConnection"].ToString(),DP_Date.SelectedDate.Value);

                if (DDL_shipped.SelectedValue.ToString() == "Unshipped")
                {
                    DataView dv = new DataView(dt);
                    dv.RowFilter = "StatusShipped='Un Shipped' or StatusShipped='Partial'";
                    ddlStyle.DataSource = dv;
                }
                else
                    if (DDL_shipped.SelectedValue.ToString() == "Shipped")
                    {
                        DataView dv = new DataView(dt);
                        dv.RowFilter = "StatusShipped='Short Shipped' or StatusShipped='Shipped'";
                        ddlStyle.DataSource = dv;
                    }
                    else
                    {
                        ddlStyle.DataSource = dt;
                    }
            }
            else
            {
                //DataTable dt = TimeNAction.GetStylePerformance(ddlBrand.SelectedItem.Text, Session["CookieConnection"].ToString(), StatusComplete, DDL_shipped.SelectedValue.ToString());
                DataTable dt = GetStylePerformance(ddlBrand.SelectedItem.Text, Session["CookieConnection"].ToString(), StatusComplete, DDL_shipped.SelectedValue.ToString());
                ddlStyle.DataSource = dt;
            }
            ddlStyle.DataBind();
            ddlStyle.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
            ddlStyle.Items.Insert(1, new System.Web.UI.WebControls.ListItem("All", "All"));
            ddlKeyNo.Items.Clear();
            ddlKeyNo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
            tblLink.Visible = false;
            GV_MS.Visible = false;
            GV__BOM.Visible = false;
            tblBom.Visible = false;
            GV_BomDtlsAccFab.Visible = false;
            GV_TandA.Visible = false;
            lnkViewBom.Visible = false;
            lnkViewBOMGV.Visible = false;
            lblShipment.Visible = false;
            divLnk.Visible = false;
            divViewHideBOMGV.Visible = false;
            tblReport.Visible = false;
            PrintRpt.Visible = false;

        }
    }
    protected void ddlStyle_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlStyle.SelectedValue == "All")
        {
            FillGrid();
            //lnkExport.Visible = true;
            //string strStyle = "";
            //DataTable dt1 = new DataTable();
            //for (int i = 0; i <= ddlStyle.Items.Count - 1; i++)
            //{
            //    if (ddlStyle.Items[i].Value != "All" && ddlStyle.Items[i].Value != "0")
            //    {
            //        strStyle += ddlStyle.Items[i].Value + ",";
            //    }
            //}
            //if (strStyle != "")
            //{
            //    strStyle = strStyle.Trim(',');

            //    if (graph == false)
            //    {
            //        dt1 = GetAll(ddlMerchant.SelectedValue.ToString(), Session["CookieConnection"].ToString(), DDL_shipped.SelectedValue.ToString(), ddlBuyer.SelectedValue.ToString(), ddlBrand.SelectedValue.ToString(), strStyle, DP_Date.SelectedDate.Value.ToString() == "" ? DateTime.Now.AddMonths(1) : Convert.ToDateTime(DP_Date.SelectedDate.Value));
            //    }
            //    else
            //    {
            //        dt1 = GetAll_Graph(ddlMerchant.SelectedValue.ToString(), StatusComplete, Session["CookieConnection"].ToString(), DDL_shipped.SelectedValue.ToString(), ddlBuyer.SelectedValue.ToString(), ddlBrand.SelectedValue.ToString(), strStyle, DP_Date.SelectedDate.Value.ToString() == "" ? DateTime.Now.AddMonths(1) : Convert.ToDateTime(DP_Date.SelectedDate.Value));

            //    }

            //    DataGrid1.DataSource = dt1;
            //    DataGrid1.DataBind();
            //}

            //ddlKeyNo.Items.Clear();
            //tblLink.Visible = false;
            //BindGlobalValues();
            //divLnk.Visible = false;
            //tblGlobalTAStatus.Visible = false;
            //tblBom.Visible = false;
            //divViewHideBOMGV.Visible = false;

        }
        else
        {
            lnkExport.Visible = false;

            //System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor;

            //        DataTable dt = TimeNAction.GetKeyNoDtls(Convert.ToInt32(ddlBuyer.SelectedValue.ToString()), ddlBrand.SelectedItem.Text, ddlStyle.SelectedItem.Text, Session["CookieConnection"].ToString());
            DataTable dt = GetKeyNoDtls(Convert.ToInt32(ddlBuyer.SelectedValue.ToString()), ddlBrand.SelectedItem.Text, ddlStyle.SelectedItem.Text, Session["CookieConnection"].ToString());

            ddlKeyNo.DataSource = dt;
            ddlKeyNo.DataBind();

            tblReport.Visible = false;
            PrintRpt.Visible = false;

            if (dt.Rows.Count != 1)
            {
                ddlKeyNo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
                tblLink.Visible = false;
                GV_TandA.Visible = false;

                tblGlobalTAStatus.Visible = false;



                tblLink.Visible = false;
                //BindGlobalValues();
                divLnk.Visible = false;
                tblBom.Visible = false;
                divViewHideBOMGV.Visible = false;
                lnkViewBom.Text = "Hide Order Details";
                imgBOM.Src = "images/Minus.png";
                tblGlobalTAStatus.Visible = false;
                //BindGlobalTAStatus();


            }
            else
            {
                tblLink.Visible = true;
            BindGlobalValues();
            divLnk.Visible = true;
            tblBom.Visible = true;
            divViewHideBOMGV.Visible = true;
            lnkViewBom.Text = "Hide Order Details";
            imgBOM.Src = "images/Minus.png";
            tblGlobalTAStatus.Visible = true;
            BindGlobalTAStatus();
            }
            //else
            //{
            //    tblLink.Visible = true;

            //        //PrintRpt.Visible = true;
            //        //tblReport.Visible = true;
            //        //BindReport();

            //    BindGlobalValues();
            //    tblBom.Visible = true;
            //    lnkViewBom.Text = "Hide Order Details";
            //    imgBOM.Src = "images/Minus.png";

            //        tblGlobalTAStatus.Visible = true;
            //        BindGlobalTAStatus();


            //    //GV_TandA.Visible = true;
            //    //getTNABind();
            //    //GV_TandA.DataBind();
            //}

            if (MR.Value.ToString() == "true")
            {
                GV_MS.Visible = false;
                GV__BOM.Visible = false;
                GV_BomDtlsAccFab.Visible = false;
                GV_TandA.Visible = false;
            }

            


            //System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default;
        }
    }
    public void BindGlobalTAStatus()
    {
        CultureInfo ci = new CultureInfo("en-GB");
        DataTable dtta = TimeNAction.GetTNABuyerWise(DateTime.Now.AddYears(1), Session["CookieConnection"].ToString(), Convert.ToString(ddlKeyNo.SelectedValue));


        if (dtta.Rows.Count > 0)
        {
            string strBuyerOrder = "";
            strBuyerOrder += "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";

            //************************* Start
            strBuyerOrder += "<tr style='background-color: #c0c0c0'><td colspan='7' align='center' style='font: bold 15px/25px Arial, Helvetica, sans-serif;'>T &amp; A Status  </td>";
            strBuyerOrder += "<td  align='right'> <a title='Print' href='javascript:printTAStatus1()'><img src='../images/printerImage.jpg' height='25' width='25' /></a></td></tr>";

            strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Activity<br/>Action</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Responsible</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Target<br/>Date</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Actual Date</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Status</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Remark</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Delayed <br> Days</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Log</td>";
            strBuyerOrder += "</tr>";

            string actgroup = "a";
            for (int i = 0; i < dtta.Rows.Count; i++)
            {

                if (Convert.ToString(dtta.Rows[i]["act_group"]) != actgroup)
                {
                    if (actgroup == "a")
                    {
                        strBuyerOrder += "<tr><td align='left' style='font-weight:bold;background-color: #808080;' colspan='8'>OTHERS</td></tr> ";
                        actgroup = Convert.ToString(dtta.Rows[i]["act_group"]);
                    }
                    else
                    {

                        strBuyerOrder += "<tr><td align='left' style='font-weight:bold;background-color: #808080;' colspan='8'>" + Convert.ToString(dtta.Rows[i]["act_group"]).ToUpper() + "</td></tr> ";
                        actgroup = Convert.ToString(dtta.Rows[i]["act_group"]);
                    }
                }

                //if (Convert.ToString(dtta.Rows[i]["TargetDate1"]) != "" && Convert.ToString(dtta.Rows[i]["statusDateRevised"]) != "")
                //{
                //    if ((Convert.ToDateTime(dtta.Rows[i]["statusDateRevised"], ci)) <= (Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci)))
                //    {
                //        strBuyerOrder += "<tr>";
                //    }
                //    else
                //    {
                //        strBuyerOrder += "<tr style='background-color: #FF0000;'>";
                //    }
                //}
                //else
                //{
                //    strBuyerOrder += "<tr>";
                //}

                strBuyerOrder += "<tr><td align='left' valign='top'>" + dtta.Rows[i]["act_name1"] + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + dtta.Rows[i]["Login"] + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + (Convert.ToString(dtta.Rows[i]["TargetDate1"]) == "" ? " " : (Convert.ToDateTime(Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci)).ToString("dd-MMM"))) + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + (Convert.ToString(dtta.Rows[i]["statusDateRevised"]) == "" ? " " : (Convert.ToDateTime(Convert.ToDateTime(dtta.Rows[i]["statusDateRevised"], ci)).ToString("dd-MMM"))) + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + dtta.Rows[i]["StatusComplete"] + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + dtta.Rows[i]["Remark"] + "</td>";
                //if (Convert.ToDateTime((Convert.ToString(dtta.Rows[i]["TargetDate1"]) == "" ? DateTime.Now : (Convert.ToDateTime(Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci)))).ToShortDateString()) < Convert.ToDateTime((Convert.ToString(dtta.Rows[i]["statusDateRevised"]) == "" ? DateTime.Now : (Convert.ToDateTime(Convert.ToDateTime(dtta.Rows[i]["statusDateRevised"], ci)))).ToShortDateString()))
                //if (Convert.ToString(dtta.Rows[i]["TargetDate1"]) != "" && Convert.ToString(dtta.Rows[i]["statusDateRevised"]) != "")
                //{
                //    try
                //    {
                //        if ((Convert.ToDateTime(dtta.Rows[i]["statusDateRevised"], ci)) <= (Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci)))
                //        {
                //            strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                //        }
                //        else
                //        {

                //            string str = (Convert.ToDateTime(Convert.ToString(dtta.Rows[i]["statusDateRevised"]) == "" ? DateTime.Now : (Convert.ToDateTime(dtta.Rows[i]["statusDateRevised"], ci))) - Convert.ToDateTime(Convert.ToString(dtta.Rows[i]["TargetDate1"]) == "" ? DateTime.Now : (Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci)))).Days.ToString();
                //            if (dtta.Rows[i]["StatusComplete"].ToString() != "Complete")
                //            {
                //                strBuyerOrder += "<td align='right' valign='top' style='color:#FF0000'>" + str + "</td>";
                //            }
                //            else
                //            {
                //                strBuyerOrder += "<td align='right' valign='top'>" + str + "</td>";
                //            }
                //        }
                //    }
                //    catch (Exception ex)
                //    {
                //        lblError.Text = ex.Message;
                //    }
                //}
                //else
                //{
                //    strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                //}
                if (Convert.ToString(dtta.Rows[i]["TargetDate1"]) != "")
                {
                    if (dtta.Rows[i]["StatusComplete"].ToString() == "Complete" || dtta.Rows[i]["StatusComplete"].ToString() == "Approved" || dtta.Rows[i]["StatusComplete"].ToString() == "Done" || dtta.Rows[i]["StatusComplete"].ToString() == "Not Required")
                    {
                        strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                    }
                    else
                    {
                        string str = ((Convert.ToDateTime(DateTime.Now, ci)) - (Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci))).Days.ToString();
                        
                        if (Convert.ToInt32(str) < 0)
                        {
                            strBuyerOrder += "<td align='right' valign='top' style='color:#61c419'>" + Convert.ToInt32(str) * (-1) + "</td>";
                        }
                        else
                        {
                            strBuyerOrder += "<td align='right' valign='top' style='color:#FF0000'>" + str + "</td>";
                        }
                    }
                }
                else
                {
                    strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                }

                strBuyerOrder += "<td align='left' valign='top'><a href='javascript:popitupLogCodeBehind(\"?logID=" + dtta.Rows[i]["ID"] + "\\~" + dtta.Rows[i]["act_name1"] +"\")'><img src='images/log.png'/></a></td>";
                strBuyerOrder += "</tr>";
            }
            strBuyerOrder += "<tr><td colspan='8'><b>Remarks : </b><br>";
            //************************** End

            List<TandAentity> le = new List<TandAentity>();
            le = TimeNAction.Get_TandA_Descriptive_Remarks(Convert.ToInt32(dtta.Rows[0]["ID"]));
            //le = Get_Remarks_KeyNumber(Convert.ToString(ddlKeyNo.SelectedValue));

            strBuyerOrder += le.FirstOrDefault().Remarks + "<br><br></td></tr>";
            strBuyerOrder += "</table>";
            litGlobalTAndA.Text = strBuyerOrder;
        }
    }
    public void BindReport()
    {
        CultureInfo ci = new CultureInfo("en-GB");
        DataTable dt = TimeNAction.GetBOMDtls(ddlKeyNo.SelectedValue.ToString());
        PrintRpt.Visible = true;
        tblReport.Visible = true;
        ReportPart();
        lblStyleNo.Text = ddlStyle.SelectedItem.ToString();
        try
        {
            lblOrderDate.Text = (Convert.ToString(dt.Rows[0]["ORDER_DATE1"]) == "" ? " " : (Convert.ToDateTime(Convert.ToDateTime(dt.Rows[0]["ORDER_DATE1"], ci)).ToString("dd-MMM-yyyy")));

        }
        catch
        {
            lblOrderDate.Text = dt.Rows[0]["ORDER_DATE1"].ToString();
        }
        lblDescRep.Text = dt.Rows[0]["long_description"].ToString();
        lblBuyerRep.Text = ddlBuyer.SelectedItem.ToString();
        lblMerRep.Text = dt.Rows[0]["ProdMerchant"].ToString();
        imgCloth.ImageUrl = "getBOMimg.aspx?id=" + dt.Rows[0]["SpecSheetID"].ToString() + "";


        //**************************Start Buy Order ****************
        DataTable dtRPT = GetBOMDtlsRPT(ddlKeyNo.SelectedValue.ToString());
        if (dtRPT.Rows.Count > 0)
        {
            //GV__BOM.DataSource = dt;
            //GV__BOM.DataBind();
            string strBuyerOrder = "";
            double sum1 = 0, sum2 = 0, sum3 = 0, sum4 = 0;

            strBuyerOrder += "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            strBuyerOrder += "<tr style='background-color: #c0c0c0'><td colspan='7' align='center' style='font: bold 15px/25px Arial, Helvetica, sans-serif;'>Buyer Order </td><td align='right'> <a title='Large Size' href='../ReportView/BuyerOrderVw.aspx?ID=" + ddlKeyNo.SelectedValue.ToString() + "' target='_blank'><img src='../images/magnifier.png' height='25' width='25' /></a></td></tr>";
            //strBuyerOrder += "<tr style='background-color: #c0c0c0'><td colspan='8' align='center' style='font: bold 15px/25px Arial, Helvetica, sans-serif;'>Buyer Order &nbsp; <a href='../ReportView/BuyerOrderVw.aspx?ID=" + ddlKeyNo.SelectedValue.ToString() + "' target='_blank' onclick='window.open(this.href, 'mywin','left=20,top=20,width=500,height=500,toolbar=1,resizable=0'); return false;'>Large View</a></td></tr>";



            strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'><td align='left' valign='top' style='font-weight:bold'>Po No.</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Colour</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Qty</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Cut<br>Qty</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Ex Factory</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Ex Country</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Ship<br>Qty</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Bal<br>Qty</td></tr>";

            for (int i = 0; i < dtRPT.Rows.Count; i++)
            {
                sum1 += Convert.ToDouble(Convert.ToString(dtRPT.Rows[i]["quantity"]) == "" ? 0 : dtRPT.Rows[i]["quantity"]);
                sum2 += Convert.ToDouble(Convert.ToString(dtRPT.Rows[i]["Cut_Ord_Qty"]) == "" ? 0 : dtRPT.Rows[i]["Cut_Ord_Qty"]);
                sum3 += Convert.ToDouble(Convert.ToString(dtRPT.Rows[i]["Shipped_Qty"]) == "" ? 0 : dtRPT.Rows[i]["Shipped_Qty"]);
                sum4 += Convert.ToDouble((Convert.ToString(dtRPT.Rows[i]["quantity"]) == "" ? 0 : Convert.ToDecimal(dtRPT.Rows[i]["quantity"])) - (Convert.ToString(dtRPT.Rows[i]["Shipped_Qty"]) == "" ? 0 : Convert.ToDecimal(dtRPT.Rows[i]["Shipped_Qty"])));

                strBuyerOrder += "<tr><td align='left' valign='top'>" + dtRPT.Rows[i]["PONUmber"] + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + dtRPT.Rows[i]["colour"] + "</td>";
                strBuyerOrder += "<td align='right' valign='top'>" + dtRPT.Rows[i]["quantity"] + "</td>";
                strBuyerOrder += "<td align='right' valign='top'>" + dtRPT.Rows[i]["Cut_Ord_Qty"] + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + (Convert.ToString(dtRPT.Rows[i]["First_delivery_date"]) == "" ? " " : (Convert.ToDateTime(dtRPT.Rows[i]["First_delivery_date"]).ToString("dd-MMM"))) + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + (Convert.ToString(dtRPT.Rows[i]["SECOND_DELIVERY_DATE"]) == "" ? " " : (Convert.ToDateTime(dtRPT.Rows[i]["SECOND_DELIVERY_DATE"]).ToString("dd-MMM"))) + "</td>";
                strBuyerOrder += "<td align='right' valign='top'>" + dtRPT.Rows[i]["Shipped_Qty"] + "</td>";

                strBuyerOrder += "<td align='right' valign='top'>" + ((Convert.ToString(dtRPT.Rows[i]["quantity"]) == "" ? 0 : Convert.ToDecimal(dtRPT.Rows[i]["quantity"])) - (Convert.ToString(dtRPT.Rows[i]["Shipped_Qty"]) == "" ? 0 : Convert.ToDecimal(dtRPT.Rows[i]["Shipped_Qty"]))) + "</td></tr>";



                //if (((Convert.ToString(dtRPT.Rows[i]["quantity"]) == "" ? 0 : Convert.ToDecimal(dtRPT.Rows[i]["quantity"])) - (Convert.ToString(dtRPT.Rows[i]["Shipped_Qty"]) == "" ? 0 : Convert.ToDecimal(dtRPT.Rows[i]["Shipped_Qty"]))) > 0)
                //{
                //    strBuyerOrder += "<td width='12%' align='left' valign='top'><b>+" + ((Convert.ToString(dtRPT.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dtRPT.Rows[i]["Rec_Qty"])) - (Convert.ToString(dtRPT.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dtRPT.Rows[i]["Ordered_Qty"]))) + "</b></td>";
                //}
                //else if (((Convert.ToString(dtRPT.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dtRPT.Rows[i]["Rec_Qty"])) - (Convert.ToString(dtRPT.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dtRPT.Rows[i]["Ordered_Qty"]))) < 0)
                //{
                //    strBuyerOrder += "<td width='12%' align='left' valign='top'>" + ((Convert.ToString(dtRPT.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dtRPT.Rows[i]["Ordered_Qty"])) - (Convert.ToString(dtRPT.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dtRPT.Rows[i]["Rec_Qty"]))) + "</td>";
                //}
                //else
                //{
                //    strBuyerOrder += "<td width='12%' align='left' valign='top'>&nbsp;</td>";
                //}


            }
            strBuyerOrder += "<tr><td colspan='8'>&nbsp;</td></tr>";

            strBuyerOrder += "<tr><td align='left' valign='top'><b>Total Qty</b></td>";
            strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
            strBuyerOrder += "<td align='right' valign='top'><b>" + sum1 + "</b></td>";
            strBuyerOrder += "<td align='right' valign='top'><b>" + sum2 + "</b></td>";
            strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
            strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
            strBuyerOrder += "<td align='right' valign='top'><b>" + sum3 + "</b></td>";
            strBuyerOrder += "<td align='right' valign='top'><b>" + sum4 + "</b></td></tr>";
            strBuyerOrder += "</table>";
            litBuyerOrder.Text = strBuyerOrder;

            lblCuttingRecv.Text = sum2.ToString();
        }
        //**************************End Buy Order ****************


        DataTable dtProc = GetProcess(ddlKeyNo.SelectedValue.ToString());
        if (dtProc.Rows.Count > 0)
        {
            //trProcess.Visible = true;
            //GV__BOM.DataSource = dt;
            //GV__BOM.DataBind();
            string strTable = "";
            strTable += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border-left:none;border-right:none'>";
            //strTable += "<tr style='background-color: #c0c0c0'>";
            strTable += "<td align='right'></td>";
            strTable += "<td align='center' style='font: bold 15px/25px Arial, Helvetica, sans-serif;'>Production Status</td>";
            strTable += "<td colspan='2' align='right'>";
            strTable += "<a title='Report' href='javascript:popitup3(\"?keyno=" + ddlKeyNo.SelectedValue + "&Buyer=" + ddlBuyer.SelectedItem + "~" + ddlStyle.SelectedValue + "\")'><img src='../images/ddreport.png' height='25' width='25' /></a>&nbsp;&nbsp;";
            strTable += "<a title='Large Size' href='../ReportView/Process.aspx?ID=" + ddlKeyNo.SelectedValue.ToString() + "' target='_blank'><img src='../images/magnifier.png' height='25' width='25' /></a></td></tr>";

            strTable += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border-left:none;border-right:none'>";
            strTable += "<td style='padding:4px; border-bottom:solid 2px #000000'><strong>Process</strong></td>";
            strTable += "<td style='padding:4px; border-bottom:solid 2px #000000'><strong>Process</strong></td>";
            strTable += "<td style='padding:4px; border-bottom:solid 2px #000000'><strong>Qty</strong></td>";
            strTable += "</tr>";


            for (int i = 0; i < dtProc.Rows.Count; i++)
            {
                strTable += "<tr style='border-left:none;border-right:none'>";
                strTable += "<td>" + dtProc.Rows[i]["PoProcessType"] + "</td>";
                strTable += "<td>&nbsp;</td>";
                strTable += "<td>" + dtProc.Rows[i]["Qty"] + "</td>";
                strTable += "</tr>";

                if (Convert.ToString(dtProc.Rows[i]["PoProcessType"]) == "Cutting Order")
                {
                    lblCuttingOrder.Text = Convert.ToString(dtProc.Rows[i]["Qty"]);
                }
            }

            litProcess.Text = strTable;
        }

    }
    public static DataTable GetProcess(string KeyNo)
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect = "select * from vwConsolidate_PROC where KeyNo = '" + KeyNo + "' order by id";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }

    public void BindGlobalValues()
    {

        DataTable dt = TimeNAction.GetBOMDtls(ddlKeyNo.SelectedValue.ToString());

        if (dt.Rows.Count > 0)
        {
            GV__BOM.DataSource = dt;
            GV__BOM.DataBind();
            GV__BOM.Visible = false;


            lblStyle.Text = dt.Rows[0]["STYLENO"].ToString();
            lblQty.Text = dt.Rows[0]["TOTAL_QUANTITY"].ToString();
            lblDesc.Text = dt.Rows[0]["long_description"].ToString();
            lblsea.Text = dt.Rows[0]["season"].ToString();
            lblKeyNo.Text = ddlKeyNo.SelectedValue.ToString();
            lblAgeGro.Text = dt.Rows[0]["AGDesc"].ToString();
            lblBuyer.Text = dt.Rows[0]["Buyer_Name"].ToString();
            lblBrand.Text = dt.Rows[0]["brand"].ToString();
            lblFabric.Text = dt.Rows[0]["FABRIC"].ToString();
            lblFabric2.Text = dt.Rows[0]["FABRIC"].ToString();
            lblQuality.Text = dt.Rows[0]["QUALITY"].ToString();
            lblSampling.Text = dt.Rows[0]["Merchant"].ToString();
            lblProd.Text = dt.Rows[0]["ProdMerchant"].ToString();
            lblPrintColor.Text = dt.Rows[0]["FabPrint"].ToString() + "  /  " + dt.Rows[0]["FabColor"].ToString();
            lblOrderConf.Text = dt.Rows[0]["ORDER_DATE1"].ToString();
            lblFabricOrder.Text = dt.Rows[0]["ORDER_DATE1"].ToString();
            lblDelDate.Text = dt.Rows[0]["ex_factory_date1"].ToString();//.ToString("dd/MM/yyyy").Replace("-", "/");


            if (Convert.ToString(dt.Rows[0]["ORDER_DATE1"]) != "" && Convert.ToString(dt.Rows[0]["ex_factory_date1"]) != "")
            {

                lblTotalLead.Text = (Convert.ToDateTime(dt.Rows[0]["ex_factory_date"]).Subtract(Convert.ToDateTime(dt.Rows[0]["ORDER_DATE"]))).TotalDays.ToString();

            }

            //lblBuyer.Text = dt.Rows[0]["Buyer_Name"].ToString();
            //lblFabric.Text = dt.Rows[0]["FABRIC"].ToString();
            //lblPrint.Text = dt.Rows[0]["FabPrint"].ToString() + "  /  " + dt.Rows[0]["FabColor"].ToString();
            //lblStyle.Text = dt.Rows[0]["STYLENO"].ToString() + "  /  " + dt.Rows[0]["QUALITY"].ToString();
            //lblBrand.Text = dt.Rows[0]["brand"].ToString();
            //lblDesc.Text = dt.Rows[0]["long_description"].ToString();
            //lblSeason.Text = dt.Rows[0]["season"].ToString();
            //lblTotalQtyUnit.Text = dt.Rows[0]["TOTAL_QUANTITY"].ToString() + " / " + dt.Rows[0]["Qty_Unit"].ToString();
            //lblAgeGrp.Text = dt.Rows[0]["AGDesc"].ToString();
            string approx = "";
            if (dt.Rows[0]["Approx"].ToString().Trim() == "0")
            {
                approx = "Cnfmd.";
            }
            else
                if (dt.Rows[0]["Approx"].ToString().Trim() == "1")
                {
                    approx = "Approx";
                }

            lblAvgRate.Text = dt.Rows[0]["Avg_Rate"].ToString() + "    " + dt.Rows[0]["Currency_Type"].ToString() + "  " + approx + " ";
            lblsmv.Text = dt.Rows[0]["SMV"].ToString();
            //lblAvgRateAppCurr.Text = dt.Rows[0]["Avg_Rate"].ToString() + "    " + dt.Rows[0]["Currency_Type"].ToString() + "  " + approx + " ";
            //lblSampProd.Text = dt.Rows[0]["Merchant"].ToString() + " / " + dt.Rows[0]["ProdMerchant"].ToString();
            //lblSMV.Text = dt.Rows[0]["SMV"].ToString();

            string flag1 = "", flag2 = "";
            if (!string.IsNullOrEmpty(Convert.ToString(Convert.ToDateTime(dt.Compute("min(SECOND_DELIVERY_DATE)", string.Empty)))))
            {
                if (Convert.ToDateTime(dt.Compute("min(SECOND_DELIVERY_DATE)", string.Empty)) > DateTime.Now)
                {
                    flag1 = "<span style='color:#61c419'>" + (Convert.ToDateTime(dt.Compute("min(SECOND_DELIVERY_DATE)", string.Empty)) - DateTime.Now).Days.ToString() + "</span>";
                    //green
                }
                else
                {
                    flag1 = "<span style='color:Red'>" + (Convert.ToDateTime(dt.Compute("min(SECOND_DELIVERY_DATE)", string.Empty)) - DateTime.Now).Days.ToString() + "</span>";
                }
            }

            if (!string.IsNullOrEmpty(Convert.ToString(Convert.ToDateTime(dt.Compute("max(SECOND_DELIVERY_DATE)", string.Empty)))))
            {
                if (Convert.ToDateTime(dt.Compute("max(SECOND_DELIVERY_DATE)", string.Empty)) > DateTime.Now)
                {
                    flag2 = "<span style='color:#61c419'>" + (Convert.ToDateTime(dt.Compute("max(SECOND_DELIVERY_DATE)", string.Empty)) - DateTime.Now).Days.ToString() + "</span>";
                    //green
                }
                else
                {
                    flag2 = "<span style='color:Red'>" + (Convert.ToDateTime(dt.Compute("max(SECOND_DELIVERY_DATE)", string.Empty)) - DateTime.Now).Days.ToString() + "</span>";
                }
            }


            lblShipment.Text = "Days for Shipment: First Delivery Dt:" + flag1 + " / Last Delivery Dt:" + flag2 + "";

            //lblShipment.Text = "Days for Shipment: " + (Convert.ToDateTime(dt.Compute("min(First_delivery_date)", string.Empty)) - DateTime.Now).Days.ToString();

            //lblOrderDt.Text = dt.Rows[0]["ORDER_DATE1"].ToString();
            //lblExFactory.Text = Convert.ToDateTime(dt.Compute("min(First_delivery_date)", string.Empty)).ToString("dd/MM/yyyy");
            //lblExCountry.Text = Convert.ToDateTime(dt.Compute("min(SECOND_DELIVERY_DATE)", string.Empty)).ToString("dd/MM/yyyy");
            //lblPCD.Text = Convert.ToDateTime(dt.Compute("min(PCD)", string.Empty)).ToString("dd/MM/yyyy");
            //lblShipMode.Text = dt.Rows[0]["shipped_mode"].ToString();
            //lblCountry.Text = dt.Rows[0]["COUNTRY"].ToString();
            //lblProdPremises.Text = dt.Rows[0]["PREMISES"].ToString();
            if (dt.Rows[0]["SpecSheetID"].ToString() != "")
            {
                imgStyle.ImageUrl = "getBOMimg.aspx?id=" + dt.Rows[0]["SpecSheetID"].ToString() + "";
                imgStyle2.ImageUrl = "getBOMimg2.aspx?id=" + dt.Rows[0]["SpecSheetID"].ToString() + "";

            }
            else
            {
                imgStyle.ImageUrl = "";
                imgStyle2.ImageUrl = "";
            }
        }

        tblBom.Visible = false;
        lnkViewBom.Visible = true;
        lnkViewBOMGV.Visible = true;
        lblShipment.Visible = true;
        lnkViewBom.Text = "View Order Details";
        lnkViewBOMGV.Text = "View Delivery Status";
        imgBOM.Visible = true;
        imgBOM2.Visible = true;
        lnBOM2.Text = "<a target ='_blank' href='bill-of-material.aspx?KeyNo=" + ddlKeyNo.SelectedValue.ToString() + "' style ='z-index:9999; left:0;' class='lightwindow' title='' caption='' params='lightwindow_width=900,lightwindow_height=240,lightwindow_type=external'>Bill Of Material</a>";
        lnkTrimStatus.Text = "<a target ='_blank' href='../DrillDownReport/material-status_A.aspx?keyno=" + ddlKeyNo.SelectedValue.ToString() + "&Buyer=" + ddlBuyer.SelectedItem.Text.ToString().Replace("&", "amp;") + "~" + ddlStyle.SelectedValue + "' style ='z-index:9999; left:0;' class='lightwindow' title='' caption='' params='lightwindow_width=900,lightwindow_height=240,lightwindow_type=external'>Trims Status</a>";
        lnkFabricStatus.Text = "<a target ='_blank' href='../DrillDownReport/material-status_F.aspx?keyno=" + ddlKeyNo.SelectedValue.ToString() + "&Buyer=" + ddlBuyer.SelectedItem.ToString().Replace("&", "amp;") + "~" + ddlStyle.SelectedValue + "' style ='z-index:9999; left:0;' class='lightwindow' title='' caption='' params='lightwindow_width=900,lightwindow_height=240,lightwindow_type=external'>Fabric Status</a>";
        lnProdStatus.Text = "<a target ='_blank' href='../DrillDownReport/Productionstatus.aspx?keyno=" + ddlKeyNo.SelectedValue.ToString() + "&Buyer=" + ddlBuyer.SelectedItem.ToString().Replace("&", "amp;") + "~" + ddlStyle.SelectedValue + "' style ='z-index:9999; left:0;' class='lightwindow' title='' caption='' params='lightwindow_width=900,lightwindow_height=240,lightwindow_type=external'>Production Status</a>";
        imgBOM.Src = "images/Plus1.png";
        imgBOM2.Src = "images/Plus1.png";
        divLnk.Visible = true;
        divViewHideBOMGV.Visible = true;
    }

    public static DataTable GetBOMDtlsRPT(string KeyNo)
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect = "select *," +
" CONVERT(nvarchar(20),First_delivery_date,103) as First_delivery_date1," +
" CONVERT(nvarchar(20),SECOND_DELIVERY_DATE,103) as SECOND_DELIVERY_DATE1" +
" from vwConsolidate_Export_OrderRPT where key_number = '" + KeyNo + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }
    protected void ddlKeyNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (MR.Value.ToString() == "true")
        {
            //PrintRpt.Visible = true;
            //tblReport.Visible = true;
            //BindReport();
            tblGlobalTAStatus.Visible = true;
            BindGlobalTAStatus();
        }


        tblLink.Visible = true;
        BindGlobalValues();
        divLnk.Visible = true;
        tblBom.Visible = true;
        divViewHideBOMGV.Visible = true;
        lnkViewBom.Text = "Hide Order Details";
        imgBOM.Src = "images/Minus.png";
        tblGlobalTAStatus.Visible = true;
        BindGlobalTAStatus();

        //tblLink.Visible = true;
        //GV_MS.Visible = false;
        //GV__BOM.Visible = false;

        //GV_BomDtlsAccFab.Visible = false;
        //GV_TandA.Visible = false;
        //ddlKeyNo.Enabled = false;
        //DataTable dt = TimeNAction.GetBOMDtls(ddlKeyNo.SelectedValue.ToString());
        //lblBuyer.Text = dt.Rows[0]["Buyer_Name"].ToString();
        //lblFabric.Text = dt.Rows[0]["FABRIC"].ToString();
        //lblPrint.Text = dt.Rows[0]["FabPrint"].ToString() + "  /  " + dt.Rows[0]["FabColor"].ToString();
        //lblStyle.Text = dt.Rows[0]["STYLENO"].ToString() + "  /  " + dt.Rows[0]["QUALITY"].ToString();
        //lblBrand.Text = dt.Rows[0]["brand"].ToString();
        //lblDesc.Text = dt.Rows[0]["long_description"].ToString();
        //lblSeason.Text = dt.Rows[0]["season"].ToString();
        //lblTotalQtyUnit.Text = dt.Rows[0]["TOTAL_QUANTITY"].ToString() + " / " + dt.Rows[0]["Qty_Unit"].ToString();
        //lblAgeGrp.Text = dt.Rows[0]["AGDesc"].ToString();
        //string approx = "";
        //if (dt.Rows[0]["Approx"].ToString().Trim() == "0")
        //{
        //    approx = "Cnfmd.";
        //}
        //else
        //    if (dt.Rows[0]["Approx"].ToString().Trim() == "1")
        //    {
        //        approx = "Approx";
        //    }
        //lblAvgRateAppCurr.Text = dt.Rows[0]["Avg_Rate"].ToString() + "    " + dt.Rows[0]["Currency_Type"].ToString() + "  " + approx + " ";
        //lblSampProd.Text = dt.Rows[0]["Merchant"].ToString() + " / " + dt.Rows[0]["ProdMerchant"].ToString();
        //lblSMV.Text = dt.Rows[0]["SMV"].ToString();
        //lblShipment.Text = "Days for Shipment: " + (Convert.ToDateTime(dt.Compute("min(First_delivery_date)", string.Empty)) - DateTime.Now).Days.ToString();
        //lblOrderDt.Text = dt.Rows[0]["ORDER_DATE1"].ToString();
        //lblExFactory.Text = Convert.ToDateTime(dt.Compute("min(First_delivery_date)", string.Empty)).ToString("dd/MM/yyyy");
        //lblExCountry.Text = Convert.ToDateTime(dt.Compute("min(SECOND_DELIVERY_DATE)", string.Empty)).ToString("dd/MM/yyyy");
        //lblPCD.Text = Convert.ToDateTime(dt.Compute("min(PCD)", string.Empty)).ToString("dd/MM/yyyy");
        //lblShipMode.Text = dt.Rows[0]["shipped_mode"].ToString();
        //lblCountry.Text = dt.Rows[0]["COUNTRY"].ToString();
        //lblProdPremises.Text = dt.Rows[0]["PREMISES"].ToString();
        //if (dt.Rows[0]["SpecSheetID"].ToString() != "")
        //{
        //    imgStyle.ImageUrl = "getBOMimg.aspx?id=" + dt.Rows[0]["SpecSheetID"].ToString() + "";
        //    imgStyle2.ImageUrl = "getBOMimg2.aspx?id=" + dt.Rows[0]["SpecSheetID"].ToString() + "";
        //}

        //tblBom.Visible = false;
        //GV__BOM.Visible = false;
        //GV__BOM.DataSource = dt;
        //GV__BOM.DataBind();
        //lnkViewBom.Visible = true;
        //lnkViewBOMGV.Visible = true;
        //lblShipment.Visible = true;
        //imgBOM.Visible = true;
        //imgBOM2.Visible = true;
        //lnkViewBom.Text = "View Order Details";
        //imgBOM.Src = "images/Plus1.png";

        //lnkViewBom.Text = "View Delivery Status";
        //imgBOM.Src = "images/Plus1.png";
        //lnBOM2.Text="<a target ='_blank' href='bill-of-material.aspx?KeyNo="+ddlKeyNo.SelectedValue.ToString ()+"' style ='z-index:9999; left:0;' class='lightwindow' title='' caption='' params='lightwindow_width=900,lightwindow_height=240,lightwindow_type=external'>Bill Of Material</a>";
        //divLnk.Visible = true;
        //divViewHideBOMGV.Visible = true;
    }
    protected void GV_MS_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        GV_MS.DataSource = TimeNAction.GetBOMDtls(ddlKeyNo.SelectedValue.ToString());
    }
    protected void lnBOM_Click(object sender, EventArgs e)
    {
        if ((Session["UID"] != null) && (Session["CookieConnection"] != null))
        {
            DataTable dt = TimeNAction.GetBOMDtls(ddlKeyNo.SelectedValue.ToString());

            lblStyle.Text = dt.Rows[0]["STYLENO"].ToString();
            lblQty.Text = dt.Rows[0]["TOTAL_QUANTITY"].ToString();
            lblDesc.Text = dt.Rows[0]["long_description"].ToString();
            lblsea.Text = dt.Rows[0]["season"].ToString();
            lblKeyNo.Text = ddlKeyNo.SelectedValue.ToString();
            lblAgeGro.Text = dt.Rows[0]["AGDesc"].ToString();
            lblBuyer.Text = dt.Rows[0]["Buyer_Name"].ToString();
            lblBrand.Text = dt.Rows[0]["brand"].ToString();
            lblFabric.Text = dt.Rows[0]["FABRIC"].ToString();
            lblFabric2.Text = dt.Rows[0]["FABRIC"].ToString();
            lblQuality.Text = dt.Rows[0]["QUALITY"].ToString();
            lblSampling.Text = dt.Rows[0]["Merchant"].ToString();
            lblProd.Text = dt.Rows[0]["ProdMerchant"].ToString();
            lblPrintColor.Text = dt.Rows[0]["FabPrint"].ToString() + "  /  " + dt.Rows[0]["FabColor"].ToString();
            lblOrderConf.Text = dt.Rows[0]["ORDER_DATE1"].ToString();
            lblFabricOrder.Text = dt.Rows[0]["ORDER_DATE1"].ToString();
            lblDelDate.Text = Convert.ToDateTime(dt.Rows[0]["ex_factory_date"]).ToString("dd/MM/yyyy").Replace("-", "/");
            if (dt.Rows[0]["ORDER_DATE1"].ToString() != "" && dt.Rows[0]["ex_factory_date"].ToString() != "")
            {
                string[] arr1 = (Convert.ToDateTime(dt.Rows[0]["ex_factory_date"]) - Convert.ToDateTime(dt.Rows[0]["ORDER_DATE1"])).ToString().Split('.');
                lblTotalLead.Text = arr1[0].ToString();
            }

            //lblBuyer.Text = dt.Rows[0]["Buyer_Name"].ToString();
            //lblFabric.Text = dt.Rows[0]["FABRIC"].ToString();
            //lblPrint.Text = dt.Rows[0]["FabPrint"].ToString() + "  /  " + dt.Rows[0]["FabColor"].ToString();
            //lblStyle.Text = dt.Rows[0]["STYLENO"].ToString() + "  /  " + dt.Rows[0]["QUALITY"].ToString();
            //lblBrand.Text = dt.Rows[0]["brand"].ToString();
            //lblDesc.Text = dt.Rows[0]["long_description"].ToString();
            //lblSeason.Text = dt.Rows[0]["season"].ToString();
            //lblTotalQtyUnit.Text = dt.Rows[0]["TOTAL_QUANTITY"].ToString() + " / " + dt.Rows[0]["Qty_Unit"].ToString();
            //lblAgeGrp.Text = dt.Rows[0]["AGDesc"].ToString();
            string approx = "";
            if (dt.Rows[0]["Approx"].ToString().Trim() == "0")
            {
                approx = "Confmd";
            }
            else
                if (dt.Rows[0]["Approx"].ToString().Trim() == "1")
                {
                    approx = "Approx";
                }
            lblAvgRate.Text = dt.Rows[0]["Avg_Rate"].ToString() + "    " + dt.Rows[0]["Currency_Type"].ToString() + "  " + approx + " ";
            lblsmv.Text = dt.Rows[0]["SMV"].ToString();
            //lblAvgRateAppCurr.Text = dt.Rows[0]["Avg_Rate"].ToString() + "    " + dt.Rows[0]["Currency_Type"].ToString() + "  " + approx + " ";
            //lblSampProd.Text = dt.Rows[0]["Merchant"].ToString() + " / " + dt.Rows[0]["ProdMerchant"].ToString();
            //lblSMV.Text = dt.Rows[0]["SMV"].ToString();


            //lblShipment.Text = "Days for Shipment: " + (Convert.ToDateTime(dt.Compute("min(First_delivery_date)", string.Empty)) - DateTime.Now).Days.ToString()+"";
            //lblOrderDt.Text = dt.Rows[0]["ORDER_DATE1"].ToString();

            //lblExFactory.Text = Convert.ToDateTime(dt.Compute("min(First_delivery_date)", string.Empty)).ToString("dd/MM/yyyy");
            //lblExCountry.Text = Convert.ToDateTime(dt.Compute("min(SECOND_DELIVERY_DATE)", string.Empty)).ToString("dd/MM/yyyy");
            //lblPCD.Text = Convert.ToDateTime(dt.Compute("min(PCD)", string.Empty)).ToString("dd/MM/yyyy");

            ////lblExFactory.Text = dt.Rows[0]["First_delivery_date1"].ToString();
            ////lblExCountry.Text = dt.Rows[0]["SECOND_DELIVERY_DATE1"].ToString();
            ////lblPCD.Text = dt.Rows[0]["PCD1"].ToString();
            //lblShipMode.Text = dt.Rows[0]["shipped_mode"].ToString();
            //lblCountry.Text = dt.Rows[0]["COUNTRY"].ToString();
            //lblProdPremises.Text = dt.Rows[0]["PREMISES"].ToString();
            if (dt.Rows[0]["SpecSheetID"].ToString() != "")
            {
                imgStyle.ImageUrl = "getBOMimg.aspx?id=" + dt.Rows[0]["SpecSheetID"].ToString() + "";
                imgStyle2.ImageUrl = "getBOMimg2.aspx?id=" + dt.Rows[0]["SpecSheetID"].ToString() + "";
            }
            DataTable dt2 = TimeNAction.GetBOMAccFabDtls(ddlKeyNo.SelectedValue.ToString());

            GV_BomDtlsAccFab.DataSource = dt2;
            GV_BomDtlsAccFab.DataBind();
            GV__BOM.DataSource = dt;
            GV__BOM.DataBind();
            GV__BOM.Visible = true;
            GV_BomDtlsAccFab.Visible = true;
            tblBom.Visible = true;
            GV_MS.Visible = false;
            GV_TandA.Visible = false;
            lnkViewBom.Text = "Hide Order Details";
            lnkViewBOMGV.Text = "Hide Delivery Status";
            imgBOM.Src = "images/Minus.png";
            imgBOM2.Src = "images/Minus.png";
            lnkViewBom.Visible = true;
            lnkViewBOMGV.Visible = true;
            lblShipment.Visible = true;
            imgBOM.Visible = true;
            imgBOM2.Visible = true;
            tblReport.Visible = false;
            PrintRpt.Visible = false;




            tblGlobalTAStatus.Visible = false;
            imgBOM.Src = "images/Plus1.png";
            tblBom.Visible = false;
        }
        else
        {
            Response.Redirect("../Default.aspx");
        }
    }
    //protected void lnMS_Click(object sender, EventArgs e)
    //{
    //    if ((Session["UID"] != null) && (Session["CookieConnection"] != null))
    //    {
    //        GV_MS.DataSource = TimeNAction.GetMSDtls(ddlKeyNo.SelectedValue.ToString());
    //        GV_MS.DataBind();
    //        GV_MS.Visible = true;
    //        GV__BOM.Visible = false;
    //        GV_BomDtlsAccFab.Visible = false;
    //        tblBom.Visible = false;
    //        GV_TandA.Visible = false;
    //        lnkViewBom.Visible = false;
    //        lnkViewBOMGV.Visible = false;
    //        lblShipment.Visible = false;
    //        imgBOM.Visible = false;
    //        imgBOM2.Visible = false;
    //        tblReport.Visible = false;
    //        PrintRpt.Visible = false;
    //    }
    //    else
    //    {
    //        Response.Redirect("../Default.aspx");
    //    }
    //}
    protected void GV__BOM_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        if ((Session["UID"] != null) && (Session["CookieConnection"] != null))
        {
            GV__BOM.DataSource = TimeNAction.GetBOMDtls(ddlKeyNo.SelectedValue.ToString());
        }
        else
        {
            Response.Redirect("../Default.aspx");
        }
    }
    protected void GV_TandA_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        if ((Session["UID"] != null) && (Session["CookieConnection"] != null))
        {
            if (Filter == false)
            {
                GV_TandA.DataSource = TimeNAction.GetTNABuyerWise(DateTime.Now.AddYears(1), Session["CookieConnection"].ToString(), ddlKeyNo.SelectedValue.ToString());
            }
            else
            {
                GV_TandA.DataSource = TimeNAction.GetTNABuyerWise(DateTime.Now, Session["CookieConnection"].ToString(), ddlKeyNo.SelectedValue.ToString());
            }
        }
        else
        {
            Response.Redirect("../Default.aspx");
        }
    }
    protected void lnTNA_Click(object sender, EventArgs e)
    {
        GV_TandA.Visible = true;
        getTNABind();
        GV_TandA.DataBind();
        tblReport.Visible = false;
        PrintRpt.Visible = false;

        //GV_BomDtlsAccFab.Visible = false;
        //DataTable dt = TimeNAction.GetBOMDtls(ddlKeyNo.SelectedValue.ToString());
        //lblBuyer.Text = dt.Rows[0]["Buyer_Name"].ToString();
        //lblFabric.Text = dt.Rows[0]["FABRIC"].ToString();
        //lblPrint.Text = dt.Rows[0]["FabPrint"].ToString() + "  /  " + dt.Rows[0]["FabColor"].ToString();
        //lblStyle.Text = dt.Rows[0]["STYLENO"].ToString() + "  /  " + dt.Rows[0]["QUALITY"].ToString();
        //lblBrand.Text = dt.Rows[0]["brand"].ToString();
        //lblDesc.Text = dt.Rows[0]["long_description"].ToString();
        //lblSeason.Text = dt.Rows[0]["season"].ToString();
        //lblTotalQtyUnit.Text = dt.Rows[0]["TOTAL_QUANTITY"].ToString() + " / " + dt.Rows[0]["Qty_Unit"].ToString();
        //lblAgeGrp.Text = dt.Rows[0]["AGDesc"].ToString();
        //string approx = "";
        //if (dt.Rows[0]["Approx"].ToString().Trim() == "0")
        //{
        //    approx = "Confmd";
        //}
        //else
        //    if (dt.Rows[0]["Approx"].ToString().Trim() == "1")
        //    {
        //        approx = "Approx";
        //    }
        //lblAvgRateAppCurr.Text = dt.Rows[0]["Avg_Rate"].ToString() + "    " + dt.Rows[0]["Currency_Type"].ToString() + "  " + approx + " ";
        //lblSampProd.Text = dt.Rows[0]["Merchant"].ToString() + " / " + dt.Rows[0]["ProdMerchant"].ToString();
        //lblSMV.Text = dt.Rows[0]["SMV"].ToString();

        //lblOrderDt.Text = dt.Rows[0]["ORDER_DATE1"].ToString();
        //lblExFactory.Text = Convert.ToDateTime(dt.Compute("min(First_delivery_date)", string.Empty)).ToString("dd/MM/yyyy");
        //lblExCountry.Text = Convert.ToDateTime(dt.Compute("min(SECOND_DELIVERY_DATE)", string.Empty)).ToString("dd/MM/yyyy");
        //lblPCD.Text = Convert.ToDateTime(dt.Compute("min(PCD)", string.Empty)).ToString("dd/MM/yyyy");
        //lblShipMode.Text = dt.Rows[0]["shipped_mode"].ToString();
        //lblCountry.Text = dt.Rows[0]["COUNTRY"].ToString();
        //lblProdPremises.Text = dt.Rows[0]["PREMISES"].ToString();
        //if (dt.Rows[0]["SpecSheetID"].ToString() != "")
        //{
        //    imgStyle.ImageUrl = "getBOMimg.aspx?id=" + dt.Rows[0]["SpecSheetID"].ToString() + "";
        //    imgStyle2.ImageUrl = "getBOMimg2.aspx?id=" + dt.Rows[0]["SpecSheetID"].ToString() + "";
        //}
        //GV__BOM.DataSource = dt;
        //GV__BOM.DataBind();
        //GV__BOM.Visible = false;
        //lnkViewBom.Text = "View Order Details";
        //lnkViewBOMGV.Text = "View Delivery Status";
        //imgBOM.Src = "images/Plus1.png";
        //imgBOM2.Src = "images/Plus1.png";
        //lnkViewBom.Visible = true;
        //lnkViewBOMGV.Visible = true;
        //lblShipment.Visible = true;
        //imgBOM.Visible = true;
        //imgBOM2.Visible = true;
        //tblBom.Visible = false;
        //GV_MS.Visible = false;
    }
    private void getTNABind()
    {
        if ((Session["UID"] != null) && (Session["CookieConnection"] != null))
        {
            DataTable dt = new DataTable();
            if (Filter == false)
            {
                dt = TimeNAction.GetTNABuyerWise(DateTime.Now.AddYears(1), Session["CookieConnection"].ToString(), ddlKeyNo.SelectedValue.ToString());
            }
            else
            {
                dt = TimeNAction.GetTNABuyerWise(DateTime.Now, Session["CookieConnection"].ToString(), ddlKeyNo.SelectedValue.ToString());
            }
            if (Session["UserProfile"].ToString() == "ADMIN")
            {
                GV_TandA.DataSource = dt;
            }
            else
            {
                DataView dv = new DataView(dt);
                dv.RowFilter = "user_nm=" + Convert.ToInt32(Session["UID"].ToString()) + "";
                GV_TandA.DataSource = dv;
            }
            tblGlobalTAStatus.Visible = false;
            imgBOM.Src = "images/Plus1.png";
            tblBom.Visible = false;
        }
        else
        {
            Response.Redirect("../Default.aspx");
        }
    }
    protected void DP_HDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
    {
        Telerik.Web.UI.GridItem cmdItem = GV_TandA.MasterTableView.GetItems(Telerik.Web.UI.GridItemType.CommandItem)[0];
        Telerik.Web.UI.RadDatePicker _DP_HDate = cmdItem.FindControl("DP_HDate") as Telerik.Web.UI.RadDatePicker;
        if ((_DP_HDate != null) && (_DP_HDate.SelectedDate.Value.ToString() != ""))
        {
            DateTime dtSelected = _DP_HDate.SelectedDate.Value;
            DataTable dt = TimeNAction.GetTNABuyerWise(_DP_HDate.SelectedDate.Value, Session["CookieConnection"].ToString(), ddlKeyNo.SelectedItem.ToString());
            if (DDL_shipped.SelectedValue.ToString() == "Unshipped")
            {
                GV_TandA.DataSource = dt.Select("(StatusShipped='Un Shipped') or (StatusShipped='Partial')");
            }
            else
                if (DDL_shipped.SelectedValue.ToString() == "Shipped")
                {
                    GV_TandA.DataSource = dt.Select("(StatusShipped='Short Shipped') or (StatusShipped='Shipped')");
                    // GV_TandA.DataSource = TimeNAction.GetTNABuyerWise(DateTime.Now, Session["CookieConnection"].ToString(), ddlKeyNo.SelectedItem.ToString());
                }
                else
                {
                    GV_TandA.DataSource = dt;
                }
            GV_TandA.DataBind();
            _DP_HDate.SelectedDate = dtSelected;
        }
    }
    protected void DDL_shipped_SelectedIndexChanged(object sender, EventArgs e)
    {

        
        if (ddlBrand.SelectedItem != null)
        {
            DataTable dt = GetBrandwiseDtls(Convert.ToInt32(ddlBuyer.SelectedValue.ToString()), Session["CookieConnection"].ToString(),DP_Date.SelectedDate.Value);

            if (DDL_shipped.SelectedValue.ToString() == "Unshipped")
            {
                DataView dv = new DataView(dt);
                dv.RowFilter = "StatusShipped='Un Shipped' or StatusShipped='Partial'";
                ddlBrand.DataSource = dv;
            }
            else
                if (DDL_shipped.SelectedValue.ToString() == "Shipped")
                {
                    DataView dv = new DataView(dt);
                    dv.RowFilter = "StatusShipped='Short Shipped' or StatusShipped='Shipped'";
                    ddlBrand.DataSource = dv;
                }
                else
                {
                    ddlBrand.DataSource = dt;
                }

            ddlBrand.DataBind();
            ddlBrand.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
            ddlStyle.Items.Clear();
            ddlStyle.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
            ddlKeyNo.Items.Clear();
            ddlKeyNo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
            tblLink.Visible = false;
            GV_MS.Visible = false;
            GV__BOM.Visible = false;
            GV_BomDtlsAccFab.Visible = false;
            tblBom.Visible = false;
            GV_TandA.Visible = false;
            divLnk.Visible = false;
            divViewHideBOMGV.Visible = false;
        }
        if (gvBuyer.Visible == true)
        {
            gvBuyer.DataSource = dtBuyerDDL2;
            gvBuyer.DataBind();
        }
        DDL_shipped.Enabled = false;
    }
    protected void GV_TandA_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item.FindControl("lblDaysDelayed") != null)
        {
            Label _lblDays = e.Item.FindControl("lblDaysDelayed") as Label;
            Label _lblStatus = e.Item.FindControl("lblStatus") as Label;
            Label _lbl_ID = e.Item.FindControl("lbl_ID") as Label;
            Image _imgLOG = e.Item.FindControl("imgLOG") as Image;
            if (_lblDays.Text == "0")
            {
                _lblDays.Text = "";
            }
            else
                if (_lblStatus.Text == "Complete")
                {
                    _lblDays.ForeColor = System.Drawing.Color.Blue;
                }
                else
                    if (Convert.ToInt32(_lblDays.Text) < 5)
                    {
                        _lblDays.ForeColor = System.Drawing.Color.Orange;
                    }
                    else
                        if (Convert.ToInt32(_lblDays.Text) > 5)
                        {
                            _lblDays.ForeColor = System.Drawing.Color.Red;
                        }

            List<TandAentity> le = new List<TandAentity>();
            le = TimeNAction.Get_TandA_Log_Status(Convert.ToInt32(_lbl_ID.Text));
            if (le.Count == 0)
            {
                _imgLOG.Visible = false;
            }
            else
            {
                _imgLOG.Visible = true;
            }

        }
    }
    protected void gvBuyer_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if ((e.Item.FindControl("lblMerchant") != null) && (e.Item.FindControl("lblInner") != null))
       // if ((e.Item.FindControl("lblMerchant") != null))
        {
            Label _lblMerchant = e.Item.FindControl("lblMerchant") as Label;
            Label _lblInner = e.Item.FindControl("lblInner") as Label;
            float TotalCount = 0, CompleteCount = 0,  CriticalCount = 0, DueCount = 0;
            float completePer = 0,  CriticalPer = 0, DuePer = 0;

            string Qry = "";
            if (DDL_shipped.SelectedValue.ToString() == "Unshipped")
            {
                Qry = Qry + " and (StatusShipped='Un Shipped' or StatusShipped='Partial')";
            }
            else if (DDL_shipped.SelectedValue.ToString() == "Shipped")
            {
                Qry = Qry + " and (StatusShipped='Short Shipped' or StatusShipped='Shipped')";
            }

            DataTable dt = GetBuyerGraph(Session["CookieConnection"].ToString(), Qry);

            foreach (DataRow r in dt.Rows)
            {
                if (r.ItemArray[0].ToString() == _lblMerchant.Text)
                {                  
                    CompleteCount = Convert.ToInt32(r["Complete"].ToString());
                    CriticalCount = Convert.ToInt32(r["Delay"].ToString());
                    DueCount = Convert.ToInt32(r["Due"].ToString());
                    TotalCount = Convert.ToInt32(r["Total"].ToString());

                    //if (r["Status"].ToString() == "Complete" || r["Status"].ToString() == "Approved" || r["Status"].ToString() == "Done" || r["Status"].ToString() == "Not Required")
                    //{
                    //    CompleteCount = CompleteCount + 1;
                    //}
                    //else
                    //{
                    //    CriticalCount = CriticalCount + 1;
                    //}

                    //TotalCount = TotalCount + 1;
                }
            }
            if (TotalCount > 0)
            {
                completePer = ((CompleteCount / TotalCount) * 100);
                //mildPer = ((mildCount / TotalCount) * 100);
                CriticalPer = ((CriticalCount / TotalCount) * 100);
                DuePer = ((DueCount / TotalCount) * 100);
                Table tbl1 = new Table();
                tbl1.Style.Add("width", "100%");
                TableRow tr1 = new TableRow();
                TableCell tc1 = new TableCell();
                TableCell tc2 = new TableCell();
                TableCell tc3 = new TableCell();
                Button lnComplete = new Button();
                Button lnDue = new Button();
                Button lnCritical = new Button();
                lnComplete.Text = Math.Round(completePer, 0).ToString() + "%";
                lnDue.Text = Math.Round(DuePer, 0).ToString() + "%";
                lnCritical.Text = Math.Round(CriticalPer, 0).ToString() + "%";
                lnComplete.CommandArgument = _lblMerchant.Text;
                lnDue.CommandArgument = _lblMerchant.Text;
                lnCritical.CommandArgument = _lblMerchant.Text;
                lnComplete.CommandName = "Complete";
                lnDue.CommandName = "Due";
                lnCritical.CommandName = "Critical";

                lnComplete.Width =Unit.Percentage(Convert.ToDouble("100"));
                lnDue.Width = Unit.Percentage(Convert.ToDouble("100"));
                lnCritical.Width = Unit.Percentage(Convert.ToDouble("100"));

                tc1.Controls.Add(lnComplete);
                tc1.Width = Unit.Percentage(Math.Round(completePer, 0));
                tc2.Width = Unit.Percentage(Math.Round(DuePer, 0));
                tc3.Width = Unit.Percentage(Math.Round(CriticalPer, 0));
                tc1.Style.Add("background-color", "#61c419");
                tc2.Style.Add("background-color", "#F7BE22");
                tc3.Style.Add("background-color", "#ED2C12");
                if (completePer == 0)
                {
                    tc1.Visible = false;
                }
                if (DuePer == 0)
                {
                    tc2.Visible = false;
                }

                if (CriticalPer == 0)
                {
                    tc3.Visible = false;
                }


                lnComplete.Style.Add("background-color", "#61c419");
                lnComplete.Style.Add("border", "0px");
                lnDue.Style.Add("border", "0px");
                lnCritical.Style.Add("border", "0px");

                lnDue.Style.Add("background-color", "#F7BE22");
                lnCritical.Style.Add("background-color", "#ED2C12");


                tc2.Controls.Add(lnDue);
                tc3.Controls.Add(lnCritical);
                tr1.Controls.Add(tc1);
                tr1.Controls.Add(tc2);
                tr1.Controls.Add(tc3);
                tbl1.Controls.Add(tr1);
                _lblInner.Controls.Add(tbl1);
                lnkViewBom.Visible = false;
                lblShipment.Visible = false;
                imgBOM.Visible = false;

                //_lblInner.Text = "<table><tr><td style='background-color:#61c419; height:30px; width:" + Math.Round(completePer, 0) + "%;' ><a href='#' onclick='complete(" + _lblbuyer .Text+ ")'>" + Math.Round(completePer, 0) + "%</a></td>" +
                //"<td style='background-color:#F7BE22; width:" + Math.Round(mildPer, 0) + "%;' >" + Math.Round(mildPer, 0) + "%</td>" +
                //"<td style='background-color:#ED2C12; width:" + Math.Round(CriticalPer, 0) + "%;'>" + Math.Round(CriticalPer, 0) + "%</td></tr></table>";
            }
            else
            {
                e.Item.Style.Add("display", "none");
            }
        }
    }
    protected void gvBuyer_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        gvBuyer.DataSource = dtBuyerDDL2;
    }
    protected void gvBuyer_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
    {
        if ((e.CommandName == "Complete") || (e.CommandName == "Due") || (e.CommandName == "Critical"))
        {
            if (e.CommandName == "Complete")
            {
                ddlStatus.SelectedValue = "Completed";
            }
            else if (e.CommandName == "Critical")
            {
                ddlStatus.SelectedValue = "Delayed";
            }
            else if (e.CommandName == "Due")
            {
                ddlStatus.SelectedValue = "Due";
            }
            Filter = true;

            lnViewGraph.ImageUrl = "images/bttn-filter-mode-over1.png";

            lnRemoveFilters.ImageUrl = "images/bttn-non-filter-mode1.png";

            graph = true;
            StatusComplete = e.CommandName;
            ddlMerchant.SelectedIndex = ddlMerchant.Items.IndexOf(ddlMerchant.Items.FindByText(e.CommandArgument.ToString()));
            DataTable dtBuy = GetBuyerPerformance(e.CommandArgument.ToString(), Session["CookieConnection"].ToString(),
            e.CommandName, DDL_shipped.SelectedValue.ToString(),DP_Date.SelectedDate.Value);

            ddlBuyer.DataSource = dtBuy;
            ddlBuyer.DataBind();
            ddlBuyer.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
            ddlBuyer.Items.Insert(1, new System.Web.UI.WebControls.ListItem("All", "All"));
            ddlBrand.Items.Clear();
            ddlBrand.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
            ddlStyle.Items.Clear();
            ddlStyle.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
            ddlKeyNo.Items.Clear();
            ddlKeyNo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
            ddlBuyer.SelectedValue = "All";
            
            //tblLink.Visible = false;
            //GV_MS.Visible = false;
            //GV__BOM.Visible = false;
            //GV_BomDtlsAccFab.Visible = false;
            //tblBom.Visible = false;
            //GV_TandA.Visible = false;
            //gvBuyer.Visible = false;
            //DDL_shipped.Enabled = false;
            ////ddlMerchant.Enabled = false;

            tblLink.Visible = false;
            GV_MS.Visible = false;
            GV__BOM.Visible = false;
            GV_BomDtlsAccFab.Visible = false;
            tblBom.Visible = false;
            GV_TandA.Visible = false;
            gvBuyer.Visible = false;
            DDL_shipped.Enabled = false;
            ddlBuyer.Enabled = true;
            ddlBrand.Enabled = true;

            FillGrid();       
            lnkExport.Visible = true;
        }
    }
    protected void lnViewGraph_Click(object sender, EventArgs e)
    {
        lnRemoveFilters.ImageUrl = "images/bttn-non-filter-mode1.png";
        lnViewGraph.ImageUrl = "images/bttn-filter-mode1.png";
        Response.Redirect("MerchantWise-performance.aspx");
    }
    protected void lnkViewBom_Click(object sender, EventArgs e)
    {
        if (tblBom.Visible == false)
        {
            tblBom.Visible = true;
            lnkViewBom.Text = "Hide Order Details";
            imgBOM.Src = "images/Minus.png";
        }
        else
        {
            tblBom.Visible = false;
            lnkViewBom.Text = "View Order Details";
            imgBOM.Src = "images/Plus1.png";
        }

    }
    protected void GV_BomDtlsAccFab_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        DataTable dt2 = TimeNAction.GetBOMAccFabDtls(ddlKeyNo.SelectedValue.ToString());
        GV_BomDtlsAccFab.DataSource = dt2;
    }
    protected void lnRemoveFilters_Click(object sender, ImageClickEventArgs e)
    {
        DP_Date.SelectedDate = DateTime.Now;
        lnRemoveFilters.ImageUrl = "images/bttn-non-filter-mode1.png";
        lnViewGraph.ImageUrl = "images/bttn-filter-mode1.png";



        GV__BOM.Visible = false;
        GV_BomDtlsAccFab.Visible = false;
        GV_MS.Visible = false;
        GV_TandA.Visible = false;
        tblBom.Visible = false;
        gvBuyer.Visible = true;
        tblLink.Visible = false;
        gvBuyer.DataSource = dtBuyerDDL2;
        gvBuyer.DataBind();
        DataTable dtBuyerDDL3 = TimeNAction.GetBuyerwiseDtls(Session["CookieConnection"].ToString());
        ddlBuyer.DataSource = dtBuyerDDL3;
        ddlBuyer.DataBind();
        ddlBuyer.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        ddlBrand.Items.Clear();
        ddlBrand.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        ddlStyle.Items.Clear();
        ddlStyle.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        ddlKeyNo.Items.Clear();
        ddlKeyNo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));

        tblReport.Visible = false;
        PrintRpt.Visible = false;

        GV_MS.Visible = false;
        GV__BOM.Visible = false;
        GV_BomDtlsAccFab.Visible = false;
        tblBom.Visible = false;
        GV_TandA.Visible = false;
        gvBuyer.Visible = false;
        divLnk.Visible = false;
        divViewHideBOMGV.Visible = false;
        tblGlobalTAStatus.Visible = false;
    }
    protected void lnkViewBOMGV_Click(object sender, EventArgs e)
    {
        DataTable dt = TimeNAction.GetBOMDtls(ddlKeyNo.SelectedValue.ToString());
        GV__BOM.DataSource = dt;
        GV__BOM.DataBind();
        if (GV__BOM.Visible == false)
        {
            GV__BOM.Visible = true;
            lnkViewBOMGV.Text = "Hide Delivery Status";
            imgBOM2.Src = "images/Minus.png";
        }
        else
        {
            GV__BOM.Visible = false;
            lnkViewBOMGV.Text = "View Delivery Status";
            imgBOM2.Src = "images/Plus1.png";
        }
    }


    private void ReportPart()
    {
        CultureInfo ci = new CultureInfo("en-GB");

        #region Fabric Status
        //**************************Start Fabric Status ****************
        DataTable dt1 = GetFabricStatus(Convert.ToString(ddlKeyNo.SelectedValue));
        if (dt1.Rows.Count > 0)
        {
            string strBuyerOrder = "";
            strBuyerOrder += "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;' id='tblFabric'>";
            strBuyerOrder += "<tr style='background-color: #c0c0c0'><td colspan='6' align='center' style='font: bold 15px/25px Arial, Helvetica, sans-serif;'>Fabric Status  </td>";
            strBuyerOrder += "<td align='right'><a title='Report' href='javascript:popitup1(\"?keyno=" + ddlKeyNo.SelectedValue + "&Buyer=" + ddlBuyer.SelectedItem.Text.ToString().Replace("&", "amp;") + "~" + ddlStyle.SelectedValue + "\")'><img src='../images/ddreport.png' height='25' width='25' /></a></td>";
            strBuyerOrder += "<td align='right'> <a title='Large Size' href='../ReportView/FabricView.aspx?ID=" + ddlKeyNo.SelectedValue.ToString() + "' target='_blank'><img src='../images/magnifier.png' height='25' width='25' /></a></td></tr>";


            strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'><td align='left' valign='top' width='30%' style='font-weight:bold'>Supplier</td>";
            strBuyerOrder += "<td align='left' valign='top' width='17%' style='font-weight:bold'>Fabric/<br>Type</td>";
            strBuyerOrder += "<td align='left' valign='top'  width='13%' style='font-weight:bold'>Qlty /<br>Colour</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Req<br>Raised</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Order<br>Qty</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Recd<br>Qty</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Bal<br>Qty</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Supp.<br>Del.Dt.</td></tr>";

            for (int i = 0; i < dt1.Rows.Count; i++)
            {
                strBuyerOrder += "<tr><td rowspan='2' width='30%' align='left' valign='top'>" + dt1.Rows[i]["Vendor"] + "<br><span style='text-align:right'><b>Avg :</b>" + dt1.Rows[i]["Cutting_Avg"] + "</span></td>";
                strBuyerOrder += "<td width='17%' align='left' valign='top'>" + dt1.Rows[i]["Fabric"] + "</td>";
                strBuyerOrder += "<td width='13%' align='left' valign='top'>" + dt1.Rows[i]["Quality"] + "</td>";
                strBuyerOrder += "<td align='right' valign='top'>" + dt1.Rows[i]["Req_Qty"] + "</td>";
                strBuyerOrder += "<td align='right' valign='top'>" + dt1.Rows[i]["Ordered_Qty"] + "</td>";
                strBuyerOrder += "<td align='right' valign='top'>" + Math.Round(Convert.ToDecimal(Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : dt1.Rows[i]["Rec_Qty"]), 2) + "</td>";
                if (((Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"])) - (Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"]))) > 0)
                {
                    strBuyerOrder += "<td align='right' valign='top'><b>+" + Math.Round(Convert.ToDecimal((Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"])) - (Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"]))), 2) + "</b></td>";
                }
                else if (((Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"])) - (Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"]))) < 0)
                {
                    strBuyerOrder += "<td align='right' valign='top'>" + Math.Round(Convert.ToDecimal((Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"])) - (Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"]))), 2) + "</td>";
                }
                else
                {
                    strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                }

                if (((Convert.ToString(dt1.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Rec_Qty"])) - (Convert.ToString(dt1.Rows[i]["Ordered_Qty"]) == "" ? 0 : Convert.ToDecimal(dt1.Rows[i]["Ordered_Qty"]))) >= 0)
                {
                    strBuyerOrder += "<td align='center' valign='top'>INH</td></tr>";
                }
                else
                {
                    strBuyerOrder += "<td align='center' valign='top'>" + (Convert.ToString(dt1.Rows[i]["Del_Date"]) == "" ? " " : (Convert.ToDateTime(dt1.Rows[i]["Del_Date"]).ToString("dd-MMM"))) + "</td></tr>";
                }

                strBuyerOrder += "<tr><td>" + dt1.Rows[i]["Fabric_type"] + "</td>";
                strBuyerOrder += "<td colspan='5' >" + dt1.Rows[i]["Colour"] + " " + dt1.Rows[i]["P_Print"] + "</td>";
                if (Convert.ToString(dt1.Rows[i]["NuDel_Date"]) != "")
                {
                    if (Convert.ToDateTime(dt1.Rows[i]["NuDel_Date"]) > System.DateTime.Now)
                    {
                        strBuyerOrder += "<td style='color:Red'>" + (Convert.ToString(dt1.Rows[i]["NuDel_Date"]) == "" ? " " : (Convert.ToDateTime(dt1.Rows[i]["NuDel_Date"]).ToString("dd-MMM"))) + "</td></tr>";
                    }
                    else
                    {
                        strBuyerOrder += "<td>&nbsp;</td></tr>";
                    }
                }
            }
            strBuyerOrder += "</table>";
            litFabricStatus.Text = strBuyerOrder;

        }
        //******************************End Fabric Status ******************
        #endregion
        #region TA Status
        //**************************Start TA Status **********************

        //DataTable dtta = GetTAStatus("12-8038");
        DataTable dtta = TimeNAction.GetTNABuyerWise(DateTime.Now.AddYears(1), Session["CookieConnection"].ToString(), Convert.ToString(ddlKeyNo.SelectedValue));
        if (dtta.Rows.Count > 0)
        {
            //GV__BOM.DataSource = dt;
            //GV__BOM.DataBind();
            string strBuyerOrder = "";
            strBuyerOrder += "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            //strBuyerOrder += "<tr style='background-color: #c0c0c0'><td colspan='" + dtta.Rows.Count + "' align='center' style='font: bold 15px/25px Arial, Helvetica, sans-serif;'>T &amp; A Status  &nbsp; <a href='../ReportView/TAndaView.aspx?ID=" + ddlKeyNo.SelectedValue.ToString() + "' target='_blank'>Large View</a></td></tr>";

            //strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 0px #c0c0c0;font-weight:bold;vertical-align:top'>";
            //for (int i = 0; i < dtta.Rows.Count; i++)
            //{
            //    if (Convert.ToString(dtta.Rows[i]["act_name"]) != "")
            //    {
            //        if (Convert.ToInt32(dtta.Rows[i]["act_name"].ToString().Length) > 10)
            //        {
            //            strBuyerOrder += "<td>" +  Convert.ToString(dtta.Rows[i]["act_name"]).Substring(1, 8) + "..</td>";
            //        }
            //        else
            //        {
            //            strBuyerOrder += "<td>" + Convert.ToString(dtta.Rows[i]["act_name"]) + "</td>";
            //        }
            //    }
            //}
            //strBuyerOrder += "</tr>";

            //strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;font-weight:bold;vertical-align:top'>";
            // for (int i = 0; i < dtta.Rows.Count; i++)
            // {
            //     try
            //     {
            //         //strBuyerOrder += (Convert.ToString(dtta.Rows[i]["TargetDate1"]) == "" ? " " : (Convert.ToDateTime(dtta.Rows[i]["TargetDate1"]).ToString("dd-MMM"))) + "</td>";
            //         strBuyerOrder += "<td>" + (Convert.ToString(dtta.Rows[i]["TargetDate1"]) == "" ? " " : (Convert.ToDateTime(Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci)).ToString("dd-MMM"))) + "</td>";
            //     }
            //     catch (Exception ex)
            //     {
            //         strBuyerOrder += dtta.Rows[i]["TargetDate1"] + "</td>";
            //     }
            // }
            // strBuyerOrder += "</tr>";

            //strBuyerOrder += "<tr style='font-weight:bold'>";
            //for (int i = 0; i < dtta.Rows.Count; i++)
            //{
            //    strBuyerOrder += "<td>" + dtta.Rows[i]["StatusComplete"] + "</td>";
            //}
            //strBuyerOrder += "</tr>";

            //strBuyerOrder += "<tr style='font-weight:bold'>";
            //for (int i = 0; i < dtta.Rows.Count; i++)
            //{
            //    try
            //    {
            //        strBuyerOrder += "<td align='left' valign='top'>" + (Convert.ToString(dtta.Rows[i]["statusDateRevised"]) == "" ? " " : (Convert.ToDateTime(Convert.ToDateTime(dtta.Rows[i]["statusDateRevised"], ci)).ToString("dd-MMM"))) + "</td>";
            //    }
            //    catch(Exception ex)
            //    {
            //        strBuyerOrder += "<td align='left' valign='top'>" + dtta.Rows[i]["statusDateRevised"] + "</td>";
            //    }
            //}
            //strBuyerOrder += "</tr>";

            //strBuyerOrder += "<tr>";
            //for (int i = 0; i < dtta.Rows.Count; i++)
            //{
            //    strBuyerOrder += "<td align='left' valign='top'>" + dtta.Rows[i]["Remark"] + "</td>";
            //}
            //strBuyerOrder += "</tr>";

            //strBuyerOrder += "<tr><td colspan='" + dtta.Rows.Count + "'><b>Remarks : </b><br>";


            //************************* Start
            strBuyerOrder += "<tr style='background-color: #c0c0c0'><td colspan='7' align='center' style='font: bold 15px/25px Arial, Helvetica, sans-serif;'>T &amp; A Status  </td>";
            strBuyerOrder += "<td  align='right'> <a title='Print' href='javascript:printTAStatus1()'><img src='../images/printerImage.jpg' height='25' width='25' /></a></td></tr>";

            strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000'>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Activity<br/>Action</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Responsible</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Target<br/>Date</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Actual Date</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Status</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Remark</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Delayed <br> Days</td>";
            strBuyerOrder += "<td align='left' valign='top'style='font-weight:bold'>Log</td>";
            strBuyerOrder += "</tr>";

            string actgroup = "a";
            for (int i = 0; i < dtta.Rows.Count; i++)
            {

                if (Convert.ToString(dtta.Rows[i]["act_group"]) != actgroup)
                {
                    if (actgroup == "a")
                    {
                        strBuyerOrder += "<tr><td align='left' style='font-weight:bold;background-color: #F0F0F0;' colspan='8'>OTHERS</td></tr> ";
                        actgroup = Convert.ToString(dtta.Rows[i]["act_group"]);
                    }
                    else
                    {

                        strBuyerOrder += "<tr><td align='left' style='font-weight:bold;background-color: #F0F0F0;' colspan='8'>" + Convert.ToString(dtta.Rows[i]["act_group"]).ToUpper() + "</td></tr> ";
                        actgroup = Convert.ToString(dtta.Rows[i]["act_group"]);
                    }
                }


                strBuyerOrder += "<tr><td align='left' valign='top'>" + dtta.Rows[i]["act_name1"] + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + dtta.Rows[i]["Login"] + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + (Convert.ToString(dtta.Rows[i]["TargetDate1"]) == "" ? " " : (Convert.ToDateTime(Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci)).ToString("dd-MMM"))) + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + (Convert.ToString(dtta.Rows[i]["statusDateRevised"]) == "" ? " " : (Convert.ToDateTime(Convert.ToDateTime(dtta.Rows[i]["statusDateRevised"], ci)).ToString("dd-MMM"))) + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + dtta.Rows[i]["StatusComplete"] + "</td>";
                strBuyerOrder += "<td align='left' valign='top'>" + dtta.Rows[i]["Remark"] + "</td>";
                //if (Convert.ToDateTime((Convert.ToString(dtta.Rows[i]["TargetDate1"]) == "" ? DateTime.Now : (Convert.ToDateTime(Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci)))).ToShortDateString()) < Convert.ToDateTime((Convert.ToString(dtta.Rows[i]["statusDateRevised"]) == "" ? DateTime.Now : (Convert.ToDateTime(Convert.ToDateTime(dtta.Rows[i]["statusDateRevised"], ci)))).ToShortDateString()))
                //if (Convert.ToString(dtta.Rows[i]["TargetDate1"]) != "" && Convert.ToString(dtta.Rows[i]["statusDateRevised"]) != "")
                //{
                //    if ((Convert.ToDateTime(dtta.Rows[i]["statusDateRevised"], ci)) <= (Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci)))
                //    {
                //        strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                //    }
                //    else
                //    {
                //        string str = (Convert.ToDateTime(Convert.ToString(dtta.Rows[i]["statusDateRevised"]) == "" ? DateTime.Now : (Convert.ToDateTime(dtta.Rows[i]["statusDateRevised"], ci))) - Convert.ToDateTime(Convert.ToString(dtta.Rows[i]["TargetDate1"]) == "" ? DateTime.Now : (Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci)))).Days.ToString();
                //        if (dtta.Rows[i]["StatusComplete"].ToString() != "Complete")
                //        {
                //            strBuyerOrder += "<td align='right' valign='top' style='color:#FF0000'>" + str + "</td>";
                //        }
                //        else
                //        {
                //            strBuyerOrder += "<td align='right' valign='top'>" + str + "</td>";
                //        }
                //        //string str = (Convert.ToDateTime(Convert.ToString(dtta.Rows[i]["statusDateRevised"]) == "" ? DateTime.Now : (Convert.ToDateTime(dtta.Rows[i]["statusDateRevised"], ci))) - Convert.ToDateTime(Convert.ToString(dtta.Rows[i]["TargetDate1"]) == "" ? DateTime.Now : (Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci)))).Days.ToString();
                //        //strBuyerOrder += "<td align='right' valign='top'>" + str + "</td>";
                //    }
                //}
                //else
                //{
                //    strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                //}

                if (Convert.ToString(dtta.Rows[i]["TargetDate1"]) != "")
                {
                    if (dtta.Rows[i]["StatusComplete"].ToString() == "Complete" || dtta.Rows[i]["StatusComplete"].ToString() == "Approved" || dtta.Rows[i]["StatusComplete"].ToString() == "Done" || dtta.Rows[i]["StatusComplete"].ToString() == "Not Required")
                    {
                        strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                    }
                    else
                    {
                        string str = ((Convert.ToDateTime(DateTime.Now, ci)) - (Convert.ToDateTime(dtta.Rows[i]["TargetDate1"], ci))).Days.ToString();
                        if (Convert.ToInt32(str) < 0)
                        {
                            strBuyerOrder += "<td align='right' valign='top' style='color:#61c419'>" + Convert.ToInt32(str) * (-1) + "</td>";
                        }
                        else
                        {
                            strBuyerOrder += "<td align='right' valign='top' style='color:#FF0000'>" + str + "</td>";
                        }
                    }
                }
                else
                {
                    strBuyerOrder += "<td align='left' valign='top'>&nbsp;</td>";
                }

                strBuyerOrder += "<td align='left' valign='top'><a href='javascript:popitupLogCodeBehind(\"?logID=" + dtta.Rows[i]["ID"] + "\")'><img src='images/log.png'/></a></td>";
                strBuyerOrder += "</tr>";
            }
            strBuyerOrder += "<tr><td colspan='8'><b>Remarks : </b><br>";
            //************************** End

            List<TandAentity> le = new List<TandAentity>();
            le = TimeNAction.Get_TandA_Descriptive_Remarks(Convert.ToInt32(dtta.Rows[0]["ID"]));
            //le = Get_Remarks_KeyNumber(Convert.ToString(ddlKeyNo.SelectedValue));

            strBuyerOrder += le.FirstOrDefault().Remarks + "<br><br></td></tr>";
            strBuyerOrder += "</table>";
            litTAStatus.Text = strBuyerOrder;
        }

        //**************************End TA Status **********************
        #endregion
        #region Trim Status
        //***************************Start Trim Status ******************

        DataTable dttrim = GetTrimStatus(Convert.ToString(ddlKeyNo.SelectedValue));
        if (dttrim.Rows.Count > 0)
        {
            string strBuyerOrder = "";
            strBuyerOrder += "<table width='100%' border='1' cellspacing='0' cellpadding='3' bordercolor='#7e7e7e' style='font: normal 12px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            strBuyerOrder += "<tr style='background-color: #c0c0c0'><td colspan='8' align='center' style='font: bold 15px/25px Arial, Helvetica, sans-serif;'>Trims Status</td>";
            strBuyerOrder += "<td align='right'><a title='Report' href='javascript:popitup2(\"?keyno=" + ddlKeyNo.SelectedValue + "&Buyer=" + ddlBuyer.SelectedItem.Text.ToString().Replace("&", "amp;") + "~" + ddlStyle.SelectedValue + "\")'><img src='../images/ddreport.png' height='25' width='25' /></a></td>";
            strBuyerOrder += "<td  align='right'><a title='Large Size' href='../ReportView/TrimView.aspx?ID=" + ddlKeyNo.SelectedValue.ToString() + "' target='_blank'><img src='../images/magnifier.png' height='25' width='25' /></a></td></tr>";

            strBuyerOrder += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;font-weight:bold'><td align='left' valign='top'>Accessory</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Type</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Colour</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Req<br>Raised</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Req<br>Date</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Order<br>Qty</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Recd<br>Qty</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Bal<br>Qty</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>Supp.<br>Del.Dt.</td>";
            strBuyerOrder += "<td align='left' valign='top' style='font-weight:bold'>End<br>Date</td></tr>";



            for (int i = 0; i < dttrim.Rows.Count; i++)
            {


                //strBuyerOrder += "<tr><td width='16%' align='left' valign='top'>";
                //string str = Convert.ToString(dttrim.Rows[i]["Accessory"]);
                //strBuyerOrder += "<a id='a2' runat='server' class='thickbox' title='aaa' href='../DrillDownReport/material-status-required.aspx?keyno=" + ddlKeyNo.SelectedValue.ToString() + "&accessory=" + dttrim.Rows[i]["Accessory"] + "&Type=" + dttrim.Rows[i]["Type"] + "&Rnd=&amp;TB_iframe=true&amp;height=400&amp;width=980'>" + dttrim.Rows[i]["Accessory"] + "</a></td>";
                //strBuyerOrder += "<a href='javascript:popitup1(\"?keyno=" + ddlKeyNo.SelectedValue + "&accessory=" + dttrim.Rows[i]["Accessory"] + "\")'>" + dttrim.Rows[i]["Accessory"] + "</a></td>";

                strBuyerOrder += "<tr><td width='16%' align='left' valign='top'>" + dttrim.Rows[i]["Accessory"] + "</td>";
                strBuyerOrder += "<td width='12%' align='left' valign='top'>" + dttrim.Rows[i]["Type"] + "</td>";
                strBuyerOrder += "<td width='12%' align='left' valign='top'>" + dttrim.Rows[i]["Colour"] + "</td>";
                strBuyerOrder += "<td width='12%' align='right' valign='top'>" + Math.Round(Convert.ToDecimal(Convert.ToString(dttrim.Rows[i]["Req_Qty"]) == "" ? 0 : dttrim.Rows[i]["Req_Qty"]), 2) + "</td>";
                strBuyerOrder += "<td width='12%' align='left' valign='top'>" + (Convert.ToString(dttrim.Rows[i]["Req_Date"]) == "" ? " " : (Convert.ToDateTime(dttrim.Rows[i]["Req_Date"]).ToString("dd-MMM"))) + "</td>";
                strBuyerOrder += "<td width='12%' align='right' valign='top'>" + Math.Round(Convert.ToDecimal(Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : dttrim.Rows[i]["Po_Qty"]), 2) + "</td>";
                strBuyerOrder += "<td width='12%' align='right' valign='top'>" + Math.Round(Convert.ToDecimal(Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : dttrim.Rows[i]["Rec_Qty"]), 2) + "</td>";
                if (((Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Rec_Qty"])) - (Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Po_Qty"]))) > 0)
                {
                    strBuyerOrder += "<td width='12%' align='right' valign='top'><b>+" + Math.Round(Convert.ToDecimal((Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Rec_Qty"])) - (Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Po_Qty"]))), 2) + "</b></td>";
                }
                else if (((Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Rec_Qty"])) - (Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Po_Qty"]))) < 0)
                {
                    strBuyerOrder += "<td width='12%' align='right' valign='top'>" + Math.Round(Convert.ToDecimal((Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Po_Qty"])) - (Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Rec_Qty"]))), 2) + "</td>";
                }
                else
                {
                    strBuyerOrder += "<td width='12%' align='left' valign='top'>&nbsp;</td>";
                }

                if (((Convert.ToString(dttrim.Rows[i]["Rec_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Rec_Qty"])) - (Convert.ToString(dttrim.Rows[i]["Po_Qty"]) == "" ? 0 : Convert.ToDecimal(dttrim.Rows[i]["Po_Qty"]))) >= 0)
                {
                    strBuyerOrder += "<td width='12%' align='center' valign='top'>INH</td>";
                }
                else
                {
                    strBuyerOrder += "<td width='12%' align='center' valign='top'>" + (Convert.ToString(dttrim.Rows[i]["Del_Date"]) == "" ? " " : (Convert.ToDateTime(dttrim.Rows[i]["Del_Date"]).ToString("dd-MMM"))) + "</td>";
                }

                if (Convert.ToString(dttrim.Rows[i]["NuDel_Date"]) != "")
                {
                    if (Convert.ToDateTime(dttrim.Rows[i]["NuDel_Date"]) > System.DateTime.Now)
                    {
                        strBuyerOrder += "<td style='color:Red'>" + (Convert.ToString(dttrim.Rows[i]["NuDel_Date"]) == "" ? " " : (Convert.ToDateTime(dttrim.Rows[i]["NuDel_Date"]).ToString("dd-MMM"))) + "</td></tr>";
                    }
                    else
                    {
                        strBuyerOrder += "<td>&nbsp;</td></tr>";
                    }
                }

            }
            strBuyerOrder += "</table>";
            litTrimStatus.Text = strBuyerOrder;
        }

        //**************************End Trim Status **********************
        #endregion

        #region IE
        //************************* Start IE Part ************************
        double sum1 = 0.00, sum2 = 0.00, sum3 = 0.00;
        DataTable dtProc = GetIE(ddlStyle.SelectedValue.ToString(), ddlKeyNo.SelectedValue.ToString());


        string strTable = "";
        strTable += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border-left:none;border-right:none'>";

        if (dtProc.Rows.Count > 0)
        {
            strTable += "<tr style='background-color: #c0c0c0'><td colspan='3' align='center' style='font: bold 15px/25px Arial, Helvetica, sans-serif;'>IE Status</td><td align='right'><a title='Large Size' href='../ReportView/IEProcess.aspx?STLID=" + ddlStyle.SelectedValue.ToString() + "&Key=" + ddlKeyNo.SelectedValue.ToString() + "' target='_blank'><img src='../images/magnifier.png' height='25' width='25' /></a></td></tr>";

        }
        else
        {
            strTable += "<tr style='background-color: #c0c0c0'><td colspan='3' align='center' style='font: bold 15px/25px Arial, Helvetica, sans-serif;'>IE Status</td><td align='right'>&nbsp;</td></tr>";
        }
        strTable += "<tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;border-left:none;border-right:none'>";
        strTable += "<td style='padding:4px; border-bottom:solid 2px #000000'><strong>Department</strong></td>";
        strTable += "<td style='padding:4px; border-bottom:solid 2px #000000'><strong>Cost</strong></td>";
        strTable += "<td style='padding:4px; border-bottom:solid 2px #000000'><strong>Output</strong></td>";
        strTable += "<td style='padding:4px; border-bottom:solid 2px #000000'><strong>Cost Per Pc.</strong></td>";
        strTable += "</tr>";

        if (dtProc.Rows.Count > 0)
        {
            int cnt = dtProc.Rows.Count;
            for (int i = 0; i < dtProc.Rows.Count; i++)
            {
                sum1 += Math.Round(Convert.ToDouble(Convert.ToString(dtProc.Rows[i]["TotalCost"]) == "" ? 0 : dtProc.Rows[i]["TotalCost"]), 2);
                sum2 += Math.Round(Convert.ToDouble(Convert.ToString(dtProc.Rows[i]["TotalQty"]) == "" ? 0 : dtProc.Rows[i]["TotalQty"]), 2);
                sum3 += Math.Round(Convert.ToDouble(Convert.ToString(dtProc.Rows[i]["CostperDay"]) == "" ? 0 : dtProc.Rows[i]["CostperDay"]), 2);

                strTable += "<tr style='border-left:none;border-right:none'>";
                //strTable += "<td><a title='Large Size' href='../DrillDownReport/ie-status.aspx?STLID=" + ddlStyle.SelectedValue.ToString() + "&Key=" + ddlKeyNo.SelectedValue.ToString() + "&PgName=" + dtProc.Rows[i]["DepartMent"].ToString() + "' target='_blank'>" + dtProc.Rows[i]["DepartMent"].ToString() + "</a></td>";

                strTable += "<td align='left'><a title='Report' href='javascript:popitup4(\"?STLID=" + ddlStyle.SelectedValue.ToString() + "&Key=" + ddlKeyNo.SelectedValue.ToString() + "&PgName=" + dtProc.Rows[i]["DepartMent"].ToString() + "\")'>" + dtProc.Rows[i]["DepartMent"].ToString() + "</a></td>";

                strTable += "<td align='right'>" + Convert.ToDecimal(dtProc.Rows[i]["TotalCost"]).ToString("N0") + "</td>";
                strTable += "<td align='right'>" + Convert.ToDecimal(dtProc.Rows[i]["TotalQty"]).ToString("N0") + "</td>";
                strTable += "<td align='right'>" + Math.Round(Convert.ToDecimal(dtProc.Rows[i]["CostperDay"].ToString()), 2).ToString("N") + "</td>";
                strTable += "</tr>";

            }

            strTable += "<tr style='border-left:none;border-right:none'>";
            strTable += "<td><strong>GRAND TOTAL</strong></td>";
            strTable += "<td align='right'><strong>" + sum1.ToString("N0") + "</strong></td>";
            strTable += "<td align='right'><strong>" + sum2.ToString("N0") + "</strong></td>";
            strTable += "<td align='right'><strong>" + Math.Round(Convert.ToDecimal(sum1 / sum2), 2).ToString("N") + "</strong></td>";
            strTable += "</tr>";

        }
        else
        {
            strTable += "<tr style='border-left:none;border-right:none'>";
            strTable += "<td rowspan='4'>No Record To Dispaly.</td>";
            strTable += "</tr>";
        }
        litIE.Text = strTable;

        //************************* End IE Part ************************
        #endregion
        //*******************End Report****************************************
    }
    public void PoPup()
    {
        string jscript = "<script>";
        jscript += "winodw.open('../DrillDownReport/material-status-required.aspx?keyno=" + ddlKeyNo.SelectedValue.ToString() + "')";
        jscript += "</script>";
     //   Page.RegisterStartupScript("open", jscript);
    }

    public static DataTable GetFabricStatus(string KeyNo)
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect = "select *,CONVERT(nvarchar(10),Del_Date,103) as Del_Date," +
" CONVERT(nvarchar(10),NuDel_Date,103) as NuDel_Date " +
" from Vw_Merchant_Fabric_QQ_REQ_225 where Key_number = '" + KeyNo + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }
    public static DataTable GetTrimStatus(string KeyNo)
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect = "select *,CONVERT(nvarchar(10),Del_Date,103) as Del_Date," +
" CONVERT(nvarchar(10),NuDel_Date,103) as NuDel_Date " +
" from Vw_Merchant_Accessory_239 where Key_number = '" + KeyNo + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }
    public static DataTable GetTAStatus(string KeyNo)
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect = "select *,CONVERT(nvarchar(10),Del_Date,103) as Del_Date," +
" CONVERT(nvarchar(10),NuDel_Date,103) as NuDel_Date " +
" from Vw_Merchant_Accessory_239 where Key_number = '" + KeyNo + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }
    public static DataTable GetID(string KeyNo)
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect = "select * from ORDERWISE where Key_no = '" + KeyNo + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }
    public static List<TandAentity> Get_Remarks_KeyNumber(string KeyNumber)
    {
        List<TandAentity> Lst = new List<TandAentity>();
        using (RichaERPDataContext rep = new RichaERPDataContext())
        {
            var result = from p in rep.ORDERWISEs
                         where p.KEY_NO.Equals(KeyNumber)
                         select new TandAentity
                         {
                             Remarks = p.FullRemarksStyleWise
                         };
            Lst = result.ToList();
            return Lst;
        }

    }
    protected void lnkRpt_Click(object sender, EventArgs e)
    {
        PrintRpt.Visible = true;
        tblReport.Visible = true;
        tblGlobalTAStatus.Visible = false;


        BindReport();
        CultureInfo ci = new CultureInfo("en-GB");
        DataTable dt = TimeNAction.GetBOMDtls(ddlKeyNo.SelectedValue.ToString());
        PrintRpt.Visible = true;
        tblReport.Visible = true;
        //ReportPart();
        lblStyleNo.Text = ddlStyle.SelectedItem.ToString();
        try
        {
            lblOrderDate.Text = (Convert.ToString(dt.Rows[0]["ORDER_DATE1"]) == "" ? " " : (Convert.ToDateTime(Convert.ToDateTime(dt.Rows[0]["ORDER_DATE1"], ci)).ToString("dd-MMM-yyyy")));

        }
        catch
        {
            lblOrderDate.Text = dt.Rows[0]["ORDER_DATE1"].ToString();
        }

        tblBom.Visible = false;
        lnkViewBom.Text = "View Order Details";
        imgBOM.Src = "images/Plus1.png";

        GV_MS.Visible = false;
        GV__BOM.Visible = false;
        GV_BomDtlsAccFab.Visible = false;
        GV_TandA.Visible = false;
        ////PrintRpt.Visible = true;
        ////tblReport.Visible = true;
        ////GV_TandA.Visible = false;

        //PrintRpt.Visible = true;
        //tblReport.Visible = true;
        ////BindReport();
        //CultureInfo ci = new CultureInfo("en-GB");
        //DataTable dt = TimeNAction.GetBOMDtls(ddlKeyNo.SelectedValue.ToString());
        //PrintRpt.Visible = true;
        //tblReport.Visible = true;
        ////ReportPart();
        //lblStyleNo.Text = ddlStyle.SelectedItem.ToString();
        //try
        //{
        //    lblOrderDate.Text = (Convert.ToString(dt.Rows[0]["ORDER_DATE1"]) == "" ? " " : (Convert.ToDateTime(Convert.ToDateTime(dt.Rows[0]["ORDER_DATE1"], ci)).ToString("dd-MMM-yyyy")));

        //}
        //catch
        //{
        //    lblOrderDate.Text = dt.Rows[0]["ORDER_DATE1"].ToString();
        //}

        //tblBom.Visible = false;
        //lnkViewBom.Text = "View Order Details";
        //imgBOM.Src = "images/Plus1.png";

        //GV_MS.Visible = false;
        //GV__BOM.Visible = false;
        //GV_BomDtlsAccFab.Visible = false;
        //GV_TandA.Visible = false;


        ////BindGlobalValues();

    }
    protected void lnProdStatus_Click(object sender, EventArgs e)
    {

    }

    protected void ddlKeyNo_Load(object sender, EventArgs e)
    {
        System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor;

    }
    protected void ddlKeyNo_Unload(object sender, EventArgs e)
    {
        System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default;
    }

    //************************* Start Function's ***********************************

    public  DataTable GetBrandwiseDtls(int buyerID, string compcode,DateTime FirstDelDate)
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect = "select distinct brand,StatusShipped from tbl_BuyerWisePerformance where compcode='" + compcode + "' and id=" + buyerID + " and " +
                "isnull(REVISEDATE, TARGETDATE)<= GETDATE() and ";

            if (RdPCD.Checked == true)
            {
                StrSelect += " PCD <='" + FirstDelDate.ToString("dd-MMM-yyyy") + "'";
                
            }
            else
            {
                StrSelect += " first_delivery_date <='" + FirstDelDate.ToString("dd-MMM-yyyy") + "'";
            }

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }

    //***************************************
    public  DataTable GetStylewiseDtls(string brand, string compcode,DateTime FirstDelDate)
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect = "select distinct STYLENO,StatusShipped from tbl_BuyerWisePerformance where compcode='" + compcode + "' and Brand='" + brand + "' and " +
                "isnull(REVISEDATE, TARGETDATE)<= GETDATE()  and ";
            if (RdPCD.Checked == true)
            {
                StrSelect += " PCD <='" + FirstDelDate.ToString("dd-MMM-yyyy") + "'";
            }
            else
            {
                StrSelect += " first_delivery_date <='" + FirstDelDate.ToString("dd-MMM-yyyy") + "'";
            }
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }

    //*********************************************
    public  DataTable GetKeyNoDtls(int buyerID, string brand, string StyleNo, string compcode)
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect = "select distinct Key_No,orderDate from tbl_BuyerWisePerformance where compcode='" + compcode + "' and ID=" + buyerID + " and Brand='" + brand + "' and " +
                "isnull(REVISEDATE, TARGETDATE)<= GETDATE() and STYLENO='" + StyleNo + "' ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }

    //******************************
    public  DataTable GetBuyerGraph(string compcode, string qry)
    {
        DataTable dt = new DataTable();
        try
        {
            //string StrSelect = "Select * from tbl_BuyerWisePerformance where compcode='" + compcode + "' and isnull(REVISEDATE, TARGETDATE)<= GETDATE()";
            //StrSelect = StrSelect + qry + " order by merchant,styleno";

            string StrSelect = "Select Merchant , sum(case when Status in ('Status','Complete','Approved','Done','Not Required') then 1 else 0 end) Complete, ";
            StrSelect += "sum(case when Status NOT in ('Status','Complete','Approved','Done','Not Required') and DaysDelayed < 0  then 1 else 0 end) Delay ";
            StrSelect += " ,sum(case when Status not in ('Status','Complete','Approved','Done','Not Required') and DaysDelayed > 0  then 1 else 0 end) Due ";
            StrSelect += " ,(sum(case when Status in ('Status','Complete','Approved','Done','Not Required') then 1 else 0 end) + sum(case when Status NOT in ('Status','Complete','Approved','Done','Not Required') and DaysDelayed < 0  then 1 else 0 end) + sum(case when Status not in ('Status','Complete','Approved','Done','Not Required') and DaysDelayed > 0  then 1 else 0 end) ) Total ";
            StrSelect += " from tbl_BuyerWisePerformance where compcode='" + compcode + "'    ";
            if (RdPCD.Checked == false)
            {
                StrSelect = StrSelect + " and first_Delivery_date   <= '" + Convert.ToDateTime(DP_Date.SelectedDate.Value).ToString("dd-MMM-yyyy") + "' ";
            }
            else
            {
                StrSelect = StrSelect + " and PCD   <= '" + Convert.ToDateTime(DP_Date.SelectedDate.Value).ToString("dd-MMM-yyyy") + "' ";
            }
            StrSelect = StrSelect + qry + " Group By Merchant   ";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }

    //*******************************************
    public  DataTable GetBrandPerformance(string Buyer, string compcode, string statusComplete, string StatusShipped)
    {
        DataTable dt = new DataTable();
        string Qry = "";
        if (statusComplete == "Complete")
        {
            Qry = "and DaysDelayed=0";
        }
        else
            if (statusComplete == "Mild")
            {
                Qry = "and DaysDelayed>0 and DaysDelayed<=5 ";
            }
            else
                if (statusComplete == "Critical")
                {
                    Qry = "and DaysDelayed>0 and DaysDelayed>5 ";
                }

        if (StatusShipped == "Unshipped")
        {
            Qry = Qry + " and (StatusShipped='Un Shipped' or StatusShipped='Partial')";
        }
        else if (StatusShipped == "Shipped")
        {
            Qry = Qry + " and (StatusShipped='Short Shipped' or StatusShipped='Shipped')";
        }

        try
        {
            string StrSelect = "select distinct brand from tbl_BuyerWisePerformance where" +
                " compcode='" + compcode + "' and buyer='" + Buyer + "' and " +
                "isnull(REVISEDATE, TARGETDATE)<= GETDATE() ";
            StrSelect = StrSelect + Qry;
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }

    //**********************************************
    public  DataTable GetStylePerformance(string Brand, string compcode, string statusComplete, string StatusShipped)
    {
        DataTable dt = new DataTable();
        string Qry = "";
        if (statusComplete == "Complete")
        {
            Qry = "and DaysDelayed=0";
        }
        else
            if (statusComplete == "Mild")
            {
                Qry = "and DaysDelayed>0 and DaysDelayed<=5 ";
            }
            else
                if (statusComplete == "Critical")
                {
                    Qry = "and DaysDelayed>0 and DaysDelayed>5 ";
                }

        if (StatusShipped == "Unshipped")
        {
            Qry = Qry + " and (StatusShipped='Un Shipped' or StatusShipped='Partial')";
        }
        else if (StatusShipped == "Shipped")
        {
            Qry = Qry + " and (StatusShipped='Short Shipped' or StatusShipped='Shipped')";
        }

        try
        {
            string StrSelect = "select distinct STYLENO from tbl_BuyerWisePerformance where" +
            " compcode='" + compcode + "' and brand='" + Brand + "' and " +
            "isnull(REVISEDATE, TARGETDATE)<= GETDATE() ";
            StrSelect = StrSelect + Qry;
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;
    }

    //************************* End Function's ***********************************
    protected void btnExpertToExcelAll_Click(object sender, EventArgs e)
    {
        if (Session["UserProfile"] == null || Session["CookieConnection"] == null)
        {
            Response.Redirect("../Default.aspx");
        }
        string attachment = "attachment; filename=Export.xls";
        Response.ClearContent();
        Response.AddHeader("content-disposition", attachment);
        StringWriter sw = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(sw);
        tblReport.RenderControl(htw);
        Response.Write(sw.ToString());
        Response.End();
    }

    public static DataTable GetIE(string styleno, string keyno)
    {
        DataTable dt = new DataTable();

        try
        {
            string StrSelect = "getIESummary";
            SqlParameter[] paramsToStore = new SqlParameter[3];

            paramsToStore[0] = new SqlParameter("@mvFromDate", SqlDbType.Date);
            paramsToStore[0].Value = "01/01/2012";
            paramsToStore[1] = new SqlParameter("@mvToDate", SqlDbType.Date);
            paramsToStore[1].Value = System.DateTime.Now.ToShortDateString();
            paramsToStore[2] = new SqlParameter("@mvStyle", SqlDbType.VarChar);
            paramsToStore[2].Size = 50;
            paramsToStore[2].Value = styleno;
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.StoredProcedure, StrSelect, paramsToStore).Tables[0];

            DataRow[] foundRows = dt.Select("Key_Number='" + keyno + "'");
            var groupbyfilter = from row in foundRows.AsEnumerable()
                                orderby row["DepSeq"]
                                group row by row["Department"] into rows1
                                select new
                                {
                                    Dprt = rows1.Key,
                                    TtalDaycost = rows1.Sum(r => Convert.ToDouble(r["DayCost"])),
                                    TtalProdQty = rows1.Sum(r => Convert.ToDouble(r["ProdQty"])),
                                    CostperDay = rows1.Sum(r => Convert.ToDouble(r["DayCost"])) / rows1.Sum(r => Convert.ToDouble(r["ProdQty"]))
                                };

            DataTable queryResults = new DataTable();

            queryResults.Columns.Add("DepartMent");
            queryResults.Columns["DepartMent"].DataType = typeof(String);
            queryResults.Columns.Add("TotalCost");
            queryResults.Columns["TotalCost"].DataType = typeof(Decimal);
            queryResults.Columns.Add("TotalQty");
            queryResults.Columns["TotalQty"].DataType = typeof(Decimal);
            queryResults.Columns.Add("CostperDay");
            queryResults.Columns["CostperDay"].DataType = typeof(Decimal);

            foreach (var result in groupbyfilter)
                queryResults.Rows.Add(new object[] { result.Dprt, result.TtalDaycost, result.TtalProdQty,result.CostperDay });


            return queryResults;
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }
    protected void GV_BomDtlsAccFab_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item.FindControl("hdn_Rate") != null)
        {
            if (((HiddenField)e.Item.FindControl("hdn_Rate")).Value == "0")
            {
                ((Label)e.Item.FindControl("lblRate")).Text = "FOC";
            }
            else
            {
                ((Label)e.Item.FindControl("lblRate")).Text = ((HiddenField)e.Item.FindControl("hdn_Rate")).Value;
            }
        }
        if (e.Item.FindControl("hdn_Cons") != null)
        {
            if (((HiddenField)e.Item.FindControl("hdn_Cons")).Value == "0")
            {
                ((Label)e.Item.FindControl("lblConsumption")).Text = "TBC";
                ((Label)e.Item.FindControl("lblUOM")).Text = "";
                ((Label)e.Item.FindControl("lblCost")).Text = "";
                ((Label)e.Item.FindControl("lblImpExp")).Text = "";
                ((Label)e.Item.FindControl("lblPCD")).Text = "";
                ((Label)e.Item.FindControl("lblInhouse")).Text = "";
                ((Label)e.Item.FindControl("lblRIH1")).Text = "";
                ((Label)e.Item.FindControl("lblLeadTime")).Text = "";
                ((Label)e.Item.FindControl("lblMOD1")).Text = "";
                ((Label)e.Item.FindControl("lblRate")).Text = "";
            }
            else
            {
                ((Label)e.Item.FindControl("lblConsumption")).Text = ((HiddenField)e.Item.FindControl("hdn_Cons")).Value;
            }
        }
    }


    protected void ddlMerchant_SelectedIndexChanged(object sender, EventArgs e)
    {
        Filter = false;
        lnRemoveFilters.ImageUrl = "images/bttn-non-filter-mode-over1.png";
        lnViewGraph.ImageUrl = "images/bttn-filter-mode1.png";

        graph = false;
        StatusComplete = "";
        DataTable dtBuy = GetBuyerPerformance(ddlMerchant.SelectedItem.ToString(), Session["CookieConnection"].ToString(),
           ddlMerchant.SelectedItem.ToString(), DDL_shipped.SelectedValue.ToString(),DP_Date.SelectedDate.Value);
        ddlBuyer.DataSource = dtBuy;
        ddlBuyer.DataBind();
        ddlBuyer.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        ddlBuyer.Items.Insert(1, new System.Web.UI.WebControls.ListItem("All", "All"));
        ddlBrand.Items.Clear();
        ddlBrand.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        ddlStyle.Items.Clear();
        ddlStyle.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
        ddlKeyNo.Items.Clear();
        ddlKeyNo.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));




        tblLink.Visible = false;
        GV_MS.Visible = false;
        GV__BOM.Visible = false;
        GV_BomDtlsAccFab.Visible = false;
        tblBom.Visible = false;
        GV_TandA.Visible = false;
        gvBuyer.Visible = false;
        divLnk.Visible = false;
        divViewHideBOMGV.Visible = false;
        //  ddlBuyer.Enabled = false;
        tblReport.Visible = false;
        PrintRpt.Visible = false;
        
        
        
        
        
        
        //tblLink.Visible = false;
        //GV_MS.Visible = false;
        //GV__BOM.Visible = false;
        //GV_BomDtlsAccFab.Visible = false;
        //tblBom.Visible = false;
        //GV_TandA.Visible = false;
        //gvBuyer.Visible = false;
        //DDL_shipped.Enabled = false;
        //tblBom.Visible = false;
        //GV_TandA.Visible = false;
        //gvBuyer.Visible = false;
        //divLnk.Visible = false;
        //divViewHideBOMGV.Visible = false;
    }
    public static DataTable GetAuthority(string loginname, string pageurl)
    {

        string strget = "SELECT [VIEW_PAGE],[FabAcc],[LocalImp]" +
        " FROM [TBL_USER_Permissions_New] where LOGIN_NAME='" + loginname + "' and PAGE_URL='TandAapproval/buyerwise-performance.aspx'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt;

    }


     protected void lnkExport_Click(object sender, EventArgs e)
    {
        ExportTOExcelStyle();
    }

    public void ExportTOExcelStyle()
    {
        if (DataGrid1.Rows.Count > 0)
        {
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "MerchantWise.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            DataGrid1.Visible = true;
            DataGrid1.AllowPaging = false;
            DataGrid1.HeaderRow.Style.Add("background-color", "#6B696B");
            DataGrid1.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
            DataGrid1.Visible = false;
        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "key_name", "alert('No Data to Download')", true);
        }
    }
    public override void RenderControl(HtmlTextWriter writer)
    {
        base.RenderControl(writer);
    }
    protected override void RenderChildren(HtmlTextWriter writer)
    {
        base.RenderChildren(writer);
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        //base.VerifyRenderingInServerForm(control);
    }
    public  DataTable GetAll(string merchant, string compcode, string ShipedType, string BuyerID, string brand, string StyleList, DateTime FirstDelDate)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[9];

            paramsToStore[0] = new SqlParameter("@Date", SqlDbType.DateTime);
            paramsToStore[0].Value = DateTime.Now;
            paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
            paramsToStore[1].Size = 10;
            paramsToStore[1].Value = compcode;
            paramsToStore[2] = new SqlParameter("@ShipedType", SqlDbType.VarChar);
            paramsToStore[2].Size = 100;
            paramsToStore[2].Value = ShipedType;

            paramsToStore[3] = new SqlParameter("@BuyerID", SqlDbType.VarChar);
            paramsToStore[3].Size = 100;
            paramsToStore[3].Value = BuyerID;
            paramsToStore[4] = new SqlParameter("@brand", SqlDbType.VarChar);
            paramsToStore[4].Size = 100;
            paramsToStore[4].Value = brand;
            paramsToStore[5] = new SqlParameter("@StyleList", SqlDbType.VarChar);
            paramsToStore[5].Size = 4000;
            paramsToStore[5].Value = StyleList;

            paramsToStore[6] = new SqlParameter("@Merchant", SqlDbType.VarChar);
            paramsToStore[6].Size = 100;
            paramsToStore[6].Value = merchant;

            paramsToStore[7] = new SqlParameter("@FirstDelDate", SqlDbType.DateTime);
            paramsToStore[7].Value = FirstDelDate;

            paramsToStore[8] = new SqlParameter("@Action", SqlDbType.Int );
            if (RdPCD.Checked == true)
                paramsToStore[8].Value = 1;
            else
                paramsToStore[8].Value = 2;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.StoredProcedure, "[USP_GET_T_AND_A_BuyerWiseAll_Merchant]", paramsToStore).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }

    public DataTable GetAll_Graph(string merchant, string StatusComplete, string compcode, string ShipedType, string BuyerID, string brand, string StyleList, DateTime FirstDelDate)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[10];

            paramsToStore[0] = new SqlParameter("@Date", SqlDbType.DateTime);
            paramsToStore[0].Value = DateTime.Now;
            paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
            paramsToStore[1].Size = 10;
            paramsToStore[1].Value = compcode;
            paramsToStore[2] = new SqlParameter("@ShipedType", SqlDbType.VarChar);
            paramsToStore[2].Size = 100;
            paramsToStore[2].Value = ShipedType;

            paramsToStore[3] = new SqlParameter("@BuyerID", SqlDbType.VarChar);
            paramsToStore[3].Size = 100;
            paramsToStore[3].Value = BuyerID;
            paramsToStore[4] = new SqlParameter("@brand", SqlDbType.VarChar);
            paramsToStore[4].Size = 100;
            paramsToStore[4].Value = brand;
            paramsToStore[5] = new SqlParameter("@StyleList", SqlDbType.VarChar);
            paramsToStore[5].Size = 4000;
            paramsToStore[5].Value = StyleList;
            paramsToStore[6] = new SqlParameter("@StatusComplete", SqlDbType.VarChar);
            paramsToStore[6].Size = 100;
            paramsToStore[6].Value = StatusComplete;

            paramsToStore[7] = new SqlParameter("@Merchant", SqlDbType.VarChar);
            paramsToStore[7].Size = 100;
            paramsToStore[7].Value = merchant;

            paramsToStore[8] = new SqlParameter("@FirstDelDate", SqlDbType.DateTime);
            paramsToStore[8].Value = FirstDelDate;


            paramsToStore[9] = new SqlParameter("@Action", SqlDbType.Int);
            if (RdPCD.Checked == true)
                paramsToStore[9].Value = 1;
            else
                paramsToStore[9].Value = 2;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.StoredProcedure, "[USP_GET_T_AND_A_BuyerWiseAll_Graph_Merchant]", paramsToStore).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }
    void FillGvDPwise()
    {
        BindMerchant(DP_Date.SelectedDate.Value);
        FillGrid(); 
        ddlBuyer.Items.Clear();
        ddlBrand.Items.Clear();
        ddlStyle.Items.Clear();
        ddlKeyNo.Items.Clear();

        tblReport.Visible = false;
        PrintRpt.Visible = false;
        tblGlobalTAStatus.Visible = false;
        tblLink.Visible = false;
        GV_MS.Visible = false;
        GV__BOM.Visible = false;
        GV_BomDtlsAccFab.Visible = false;
        tblBom.Visible = false;
        GV_TandA.Visible = false;
        BuyerDataBind();
        gvBuyer.Visible = true;
        lnkViewBom.Visible = false;
        lnkViewBOMGV.Visible = false;
        lblShipment.Visible = false;
        imgBOM.Visible = false;
        imgBOM2.Visible = false;
        lnViewGraph.ImageUrl = "images/bttn-filter-mode1.png";
        lnRemoveFilters.ImageUrl = "images/bttn-non-filter-mode1.png";
    }
    protected void DP_Date_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
    {
        FillGvDPwise();
        
    }

    public  DataTable GetBuyerPerformance(string Merchant, string compcode, string statusComplete, string StatusShipped,DateTime FirstDelDate)
    {
        DataTable dt = new DataTable();
        string Qry = "";
        if (statusComplete == "Complete")
        {
            Qry = "and DaysDelayed=0";
        }
        else
            if (statusComplete == "Mild")
            {
                Qry = "and DaysDelayed>0 and DaysDelayed<=5 ";
            }
            else
                if (statusComplete == "Critical")
                {
                    Qry = "and DaysDelayed>0 and DaysDelayed>5 ";
                }

        if (StatusShipped == "Unshipped")
        {
            Qry = Qry + " and (StatusShipped='Un Shipped' or StatusShipped='Partial')";
        }
        else if (StatusShipped == "Shipped")
        {
            Qry = Qry + " and (StatusShipped='Short Shipped' or StatusShipped='Shipped')";
        }

        try
        {
            string StrSelect = "select distinct buyer,ID from VW_Get_BuyerWise_Performance where" +
                " compcode='" + compcode + "' and Merchant='" + Merchant + "' and ";
             if (RdPCD.Checked == true)
               StrSelect += " isnull(REVISEDATE, TARGETDATE)<= GETDATE() and PCD <='" + FirstDelDate.ToString("dd-MMM-yyyy") + "'";
            else
                StrSelect +=  "isnull(REVISEDATE, TARGETDATE)<= GETDATE() and first_delivery_date <='" + FirstDelDate.ToString("dd-MMM-yyyy") + "'";
            StrSelect = StrSelect + Qry;
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.Text, StrSelect).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;
       
    }

    public static DataTable GetMerchantwiseDtls(string compcode,DateTime FirstDelDate,int action)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[4];

            paramsToStore[0] = new SqlParameter("@Date", SqlDbType.DateTime);
            paramsToStore[0].Value = DateTime.Now;
            paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
            paramsToStore[1].Size = 10;
            paramsToStore[1].Value = compcode;

            paramsToStore[2] = new SqlParameter("@FirstDelDate", SqlDbType.DateTime);
            paramsToStore[2].Value = FirstDelDate.ToString("dd-MMM-yyyy");

            paramsToStore[3] = new SqlParameter("@Action", SqlDbType.Int);
            paramsToStore[3].Value = action;

            //paramsToStore[1] = new SqlParameter("@shipedStatus", SqlDbType.VarChar);
            //paramsToStore[1].Size = 100;
            //paramsToStore[1].Value = ShipedStatus;

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.StoredProcedure, "USP_GET_Merchant_WISE_ADMIN_LOGIN1", paramsToStore).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }

    protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillGrid();
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        Response.Redirect("MerchantWise-performance.aspx");
    }
}
