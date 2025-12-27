using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

using System.Web.UI.WebControls.WebParts;
using EntityClass;
using DataAccess;
using Telerik.Web;
using System.Globalization;
using System.Web.UI.HtmlControls;
using System.Drawing;
using Telerik.Web.UI.GridExcelBuilder;
public partial class TandAapproval_Controls_TNAGraph : System.Web.UI.UserControl
{

  //  static bool Filter = false;
   // static bool graph = false;
    protected void Page_Load(object sender, EventArgs e)
    {
      

        if (!IsPostBack)
        {

        }
        //DataTable dt = GetBuyerGraph(Session["CookieConnection"].ToString(), "");
        //gvBuyer.DataSource = dt;
        //gvBuyer.DataBind();

    }

    public void BindGrid(string CompCode)
    {
        try
        {
            DataTable dt = GetBuyerGraph(CompCode, "");
            gvBuyer.DataSource = dt;
            gvBuyer.DataBind();
        }
        catch { }
    }
    public DataTable GetBuyerGraph(string compcode, string qry)
    {
        DataTable dt = new DataTable();
        try
        {
            string StrSelect;
            Label LblMerchant = (Label)gvBuyer.FindControl("LblMerchant");
            Label lblbuyer = (Label)gvBuyer.FindControl("lblbuyer");
            RadComboBox RCB_ShippedStatus = (RadComboBox)this.Parent.FindControl("RCB_ShippedStatus");
            RadComboBox RCB_Buyer = (RadComboBox)this.Parent.FindControl("RCB_Buyer");
            TextBox txt_DateFrom = (TextBox)this.Parent.FindControl("txt_DateFrom");
            TextBox txt_DateTo = (TextBox)this.Parent.FindControl("txt_DateTo");
            RadioButtonList RadioBtn_Dates = (RadioButtonList)this.Parent.FindControl("RadioBtn_Dates");
            RadioButtonList RadioBtn_Buyer = (RadioButtonList)this.Parent.FindControl("RadioBtn_Buyer");

            if (RadioBtn_Buyer.SelectedValue == "0")
            {

                StrSelect = "Select Name as Buyer,sum(case when Status in ('Status','Complete','N/A','Approved','Done','Not Required') then 1 else 0 end) Complete, ";
            }
            else
            {

                StrSelect = "Select Merchant as Buyer, sum(case when Status in ('Status','Complete','N/A','Approved','Done','Not Required') then 1 else 0 end) Complete, ";
            }
            StrSelect += "sum(case when Status NOT in ('Status','Complete','N/A','Approved','Done','Not Required') and DaysDelayed < 0  then 1 else 0 end) Delay ";
            StrSelect += " ,sum(case when Status not in ('Status','Complete','N/A','Approved','Done','Not Required') and DaysDelayed > 0  then 1 else 0 end) Due ";
            StrSelect += " ,(sum(case when Status in ('Status','Complete','N/A','Approved','Done','Not Required') then 1 else 0 end) + sum(case when Status NOT in ('Status','Complete','N/A','Approved','Done','Not Required') and DaysDelayed < 0  then 1 else 0 end) + sum(case when Status not in ('Status','Complete','N/A','Approved','Done','Not Required') and DaysDelayed > 0  then 1 else 0 end) ) Total ";
            StrSelect += " from tbl_BuyerWisePerformance where compcode='" + compcode + "'    ";

            string sd = Session["UserProfile"].ToString().ToUpper().Trim();
            if (Session["UserProfile"].ToString().ToUpper().Trim() != "ADMIN")
                StrSelect += " and Merchant = '" + Session["LoginName"] + "'  ";
            // DateTime FrmDt = Convert.ToDateTime(txt_DateFrom.Text);
            DateTime FirstDelDate = Convert.ToDateTime(txt_DateTo.Text);
            if (RadioBtn_Dates.SelectedValue == "0")
                StrSelect += " and DATEADD(dd, 0, DATEDIFF(dd, 0, PCD))<=DATEADD(dd, 0, DATEDIFF(dd, 0, '" + FirstDelDate.ToString("dd-MMM-yyyy") + "'))  ";
            else
                StrSelect += " and DATEADD(dd, 0, DATEDIFF(dd, 0, first_delivery_date))<=DATEADD(dd, 0, DATEDIFF(dd, 0, '" + FirstDelDate.ToString("dd-MMM-yyyy") + "'))  ";
            StrSelect += " and (StatusShipped='Un Shipped' or StatusShipped='Partial') ";


            if (RadioBtn_Buyer.SelectedValue == "0")
            {
                StrSelect = StrSelect + qry + " Group By Name ";
            }
            else
            {
                StrSelect = StrSelect + qry + " Group By Merchant";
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
    protected void lnkExportLABDIP_Click(object sender, ImageClickEventArgs e)
    {
        FillGrid("LIP");
        if (DataGrid2.Rows.Count > 0)
        {
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "BuyerWise.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            DataGrid2.Visible = true;
            DataGrid2.AllowPaging = false;
            DataGrid2.HeaderRow.Style.Add("background-color", "#6B696B");
            DataGrid2.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
            DataGrid2.Visible = false;
        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "key_name", "alert('No Data to Download')", true);
        }
    }
    protected void lnkWIPExport_Click(object sender, ImageClickEventArgs e)
    {
        FillGrid("WIP");
        //  RadGrid1.MasterTableView.ExportToExcel();

        if (DataGrid3.Rows.Count > 0)
        {
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "BuyerWise.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            DataGrid3.Visible = true;
            DataGrid3.AllowPaging = false;
            DataGrid3.HeaderRow.Style.Add("background-color", "#6B696B");

            DataGrid3.RenderControl(htw);
            Response.Write(sw.ToString());
            Response.End();
            DataGrid3.Visible = false;
        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "key_name", "alert('No Data to Download')", true);
        }

    }
    protected void gvBuyer_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        RadComboBox RCB_Buyer = (RadComboBox)this.Parent.FindControl("RCB_Buyer");
        RadioButtonList RadioBtn_Buyer = (RadioButtonList)this.Parent.FindControl("RadioBtn_Buyer");

        if (e.Item is GridCommandItem)
        {

            Label LblWise = e.Item.FindControl("LblWise") as Label;
            if (RadioBtn_Buyer.SelectedValue == "1")
                LblWise.Text = "MERCHANTWISE FORM";
            else
                LblWise.Text = "BUYERWISE FORM";
        }


        if ((e.Item.FindControl("lblbuyer") != null) && (e.Item.FindControl("lblInner") != null))
        {
            Label _lblbuyer = e.Item.FindControl("lblbuyer") as Label;
            Label _lblInner = e.Item.FindControl("lblInner") as Label;
            Label lblStyleCount = e.Item.FindControl("lblStyleCount") as Label;
            Label LblMerchant = e.Item.FindControl("LblMerchant") as Label;

            int totalStylecount = 0;


            float TotalCount = 0, CompleteCount = 0, CriticalCount = 0, DueCount = 0;
            float completePer = 0, CriticalPer = 0, DuePer = 0;

            string Qry = "";

            if (RadioBtn_Buyer.SelectedValue == "1")
                gvBuyer.Columns[0].HeaderText = "Merchant";
            else
                gvBuyer.Columns[0].HeaderText = "Buyer";

            DataTable dt = GetBuyerGraph(Session["CookieConnection"].ToString(), Qry);
            //DataTable dt = GetBuyerGraph("GG236", Qry);
            foreach (DataRow r in dt.Rows)
            {
                if (r.ItemArray[0].ToString() == _lblbuyer.Text)
                {

                    CompleteCount = Convert.ToInt32(r["Complete"].ToString());
                    CriticalCount = Convert.ToInt32(r["Delay"].ToString());
                    DueCount = Convert.ToInt32(r["Due"].ToString());
                    TotalCount = Convert.ToInt32(r["Total"].ToString());

                }
            }

            if (TotalCount > 0)
            {
                lblStyleCount.Text = totalStylecount.ToString();
                completePer = ((CompleteCount / TotalCount) * 100);

                CriticalPer = ((CriticalCount / TotalCount) * 100);
                DuePer = ((DueCount / TotalCount) * 100);
                Table tbl1 = new Table();
                tbl1.Style.Add("width", "100%");
                TableRow tr1 = new TableRow();
                TableCell tc1 = new TableCell();
                TableCell tc2 = new TableCell();
                TableCell tc3 = new TableCell();
                Button lnComplete = new Button();

                Button lnCritical = new Button();
                Button lnDue = new Button();
                lnComplete.Text = Math.Round(completePer, 0).ToString() + "%(" + CompleteCount.ToString() + ")";
                lnComplete.ToolTip = Math.Round(completePer, 0).ToString() + "%(" + CompleteCount.ToString() + ")";

                lnCritical.Text = Math.Round(CriticalPer, 0).ToString() + "%(" + CriticalCount.ToString() + ")";
                lnCritical.ToolTip = Math.Round(CriticalPer, 0).ToString() + "%(" + CriticalCount.ToString() + ")";

                lnDue.Text = Math.Round(DuePer, 0).ToString() + "%(" + DueCount.ToString() + ")";
                lnDue.ToolTip = Math.Round(DuePer, 0).ToString() + "%(" + DueCount.ToString() + ")";

                if (Math.Round(completePer, 0) + Math.Round(CriticalPer, 0) + Math.Round(DuePer, 0) != 100)
                {
                    if (Math.Round(completePer, 0) + Math.Round(CriticalPer, 0) + Math.Round(DuePer, 0) < 100)
                    {
                        if (Convert.ToInt32(Math.Round(completePer, 0)) > Convert.ToInt32(Math.Round(CriticalPer, 0)))
                        {
                            lnComplete.Text = (Convert.ToInt32(Math.Round(completePer, 0)) + 1).ToString() + "%(" + CompleteCount.ToString() + ")";
                        }
                        else
                        {
                            lnCritical.Text = (Convert.ToInt32(Math.Round(CriticalPer, 0)) + 1).ToString() + "%(" + CriticalCount.ToString() + ")";
                        }
                    }
                    else if (Math.Round(completePer, 0) + Math.Round(CriticalPer, 0) > 100)
                    {
                        if (Convert.ToInt32(Math.Round(completePer, 0)) > Convert.ToInt32(Math.Round(CriticalPer, 0)))
                        {
                            lnComplete.Text = (Convert.ToInt32(Math.Round(completePer, 0)) - 1).ToString() + "%(" + CompleteCount.ToString() + ")";
                        }
                        else
                        {
                            lnCritical.Text = (Convert.ToInt32(Math.Round(CriticalPer, 0)) - 1).ToString() + "%(" + CriticalCount.ToString() + ")";
                        }
                    }

                }

                lnComplete.CommandArgument = _lblbuyer.Text;
                lnDue.CommandArgument = _lblbuyer.Text;
                lnCritical.CommandArgument = _lblbuyer.Text;
                lnComplete.CommandName = "Complete";
                lnDue.CommandName = "Due";
                lnCritical.CommandName = "Critical";
                lnComplete.Style.Add("align", "left");
                lnComplete.Width = Unit.Percentage(Convert.ToDouble("100"));
                lnCritical.Width = Unit.Percentage(Convert.ToDouble("100"));
                lnDue.Width = Unit.Percentage(Convert.ToDouble("100"));
                tc1.Controls.Add(lnComplete);
                tc1.Width = Unit.Percentage(Math.Round(completePer, 0));
                tc2.Width = Unit.Percentage(Math.Round(DuePer, 0));
                tc3.Width = Unit.Percentage(Math.Round(CriticalPer, 0));
                tc1.Style.Add("background-color", "#61c419");
                tc2.Style.Add("background-color", "#FFA500");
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

                lnDue.Style.Add("background-color", "#FFA500");
                lnCritical.Style.Add("background-color", "#ED2C12");
                tc2.Controls.Add(lnDue);
                tc3.Controls.Add(lnCritical);

                tr1.Controls.Add(tc1);
                tr1.Controls.Add(tc2);
                tr1.Controls.Add(tc3);
                tbl1.Controls.Add(tr1);
                _lblInner.Controls.Add(tbl1);
                lnkViewBom.Visible = false;
                imgBOM.Visible = false;
            }
            else
            {
                e.Item.Style.Add("display", "none");
            }
        }
    }
    protected void gvBuyer_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
    {
        RadComboBox RCB_ShippedStatus = (RadComboBox)this.Parent.FindControl("RCB_ShippedStatus");
        RadComboBox RCB_Buyer = (RadComboBox)this.Parent.FindControl("RCB_Buyer");
        RadComboBox ddlStatus = (RadComboBox)this.Parent.FindControl("RCB_Status");
        RadComboBox RCB_Brand = (RadComboBox)this.Parent.FindControl("RCB_Brand");
        RadComboBox RCB_Style = (RadComboBox)this.Parent.FindControl("RCB_Style");
        RadComboBox RCBTNAStatus = (RadComboBox)this.Parent.FindControl("RCBTNAStatus");
        //    string StatusComplete;

        if (e.CommandName == "Complete")
        {
            RCBTNAStatus.SelectedItem.Text = "Completed";
        }
        else if (e.CommandName == "Critical")
        {
            RCBTNAStatus.SelectedItem.Text = "Delayed";
        }
        else if (e.CommandName == "Due")
        {
            RCBTNAStatus.SelectedItem.Text = "Due";
        }

        RCB_Buyer.Text = e.CommandArgument.ToString();
        DataTable dtBuy = TimeNAction.GetBrandPerformance(RCB_Buyer.Text, Session["CookieConnection"].ToString(), RCBTNAStatus.Text, RCB_ShippedStatus.Text);
        RCB_Brand.DataSource = dtBuy;
        RCB_Brand.DataBind();

        RadComboBoxItem items3 = new RadComboBoxItem();
        items3.Text = "- Select -";
        items3.Value = "0";
        RCB_Brand.Items.Insert(0, items3);
        items3.Text = "All";
        items3.Value = "All";
        RCB_Brand.Items.Insert(0, items3);
        RCB_Brand.SelectedValue = "All";

        RadComboBoxItem items = new RadComboBoxItem();

        items.Text = "All";
        items.Value = "All";
        RCB_Style.Items.Clear();
        RCB_Style.Items.Insert(0, items);
        RCB_Style.SelectedValue = "All";
        lnkExportLABDIP.Visible = true;
        ImageButton1.Visible = true;
        lnkExport.Visible = true;
        lnkWIPExport.Visible = true;

    }
    public void ExportTOExcelStyle()
    {
        try
        {
            if (DataGrid1.Rows.Count > 0)
            {
                Page.Form.Controls.Add(DataGrid1);

                Response.ClearContent();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "BuyerWise.xls"));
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
        catch { }
    }
    protected void lnkExport_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            RadComboBox RCB_ShippedStatus = (RadComboBox)this.Parent.FindControl("RCB_ShippedStatus");
            RadComboBox RCB_Buyer = (RadComboBox)this.Parent.FindControl("RCB_Buyer");
            TextBox txt_DateFrom = (TextBox)this.Parent.FindControl("txt_DateFrom");
            TextBox txt_DateTo = (TextBox)this.Parent.FindControl("txt_DateTo");
            RadioButtonList RadioBtn_Dates = (RadioButtonList)this.Parent.FindControl("RadioBtn_Dates");
            RadComboBox RCB_Style = (RadComboBox)this.Parent.FindControl("RCB_Style");
            RadComboBox RCB_Brand = (RadComboBox)this.Parent.FindControl("RCB_Brand");
            RadComboBox RCBTNAStatus = (RadComboBox)this.Parent.FindControl("RCBTNAStatus");
            DataTable dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, "select ID from PTY_MT   where upper(rtrim(Ltrim(name)))='" + RCB_Buyer.Text.Trim().ToUpper() + "'").Tables[0];
            string BuyerID = dtt.Rows[0]["ID"].ToString();

            DataTable dt = GetAll(Session["CookieConnection"].ToString(), RCB_ShippedStatus.Text, BuyerID, RCB_Brand.SelectedValue, RCB_Style.SelectedValue, Convert.ToDateTime(txt_DateTo.Text), RCBTNAStatus.Text);
            DataGrid1.DataSource = dt;
            DataGrid1.DataBind();
            ExportTOExcelStyle();
        }
        catch { }
    }
    void FillGrid(string Type)
    {
        try
        {

            RadComboBox RCB_ShippedStatus = (RadComboBox)this.Parent.FindControl("RCB_ShippedStatus");
            RadComboBox RCB_Buyer = (RadComboBox)this.Parent.FindControl("RCB_Buyer");
            TextBox txt_DateFrom = (TextBox)this.Parent.FindControl("txt_DateFrom");
            TextBox txt_DateTo = (TextBox)this.Parent.FindControl("txt_DateTo");
            RadioButtonList RadioBtn_Dates = (RadioButtonList)this.Parent.FindControl("RadioBtn_Dates");
            RadComboBox RCB_Style = (RadComboBox)this.Parent.FindControl("RCB_Style");
            RadComboBox RCB_Brand = (RadComboBox)this.Parent.FindControl("RCB_Brand");
            RadComboBox RCB_Status = (RadComboBox)this.Parent.FindControl("RCB_Status");
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            DataTable newDT = new DataTable();

            string strStyle = "";
            if (RCB_Style.SelectedValue != "0")
            {
                for (int i = 0; i <= RCB_Style.Items.Count - 1; i++)
                {
                    if (RCB_Style.Items[i].Value != "All" && RCB_Style.Items[i].Value != "0")
                    {
                        strStyle += RCB_Style.Items[i].Value + ",";
                    }
                }
                if (strStyle != "")
                    strStyle = strStyle.Trim(',');
            }


            if (Type == "TNA")
            {
                dt1 = GetAll(Session["CookieConnection"].ToString(), RCB_ShippedStatus.SelectedValue.ToString(), RCB_Buyer.SelectedValue.ToString(), RCB_Brand.SelectedValue.ToString(), strStyle, txt_DateFrom.Text == "" ? DateTime.Now.AddMonths(3) : Convert.ToDateTime(txt_DateFrom.Text), RCB_Status.Text);
                if (RCB_ShippedStatus.Text == "Completed")
                {
                    var query = from r in dt1.AsEnumerable()
                                where r.Field<string>("Status") == "Complete"
                                select r;
                    if (query != null || query.Count() != 0)
                        newDT = query.CopyToDataTable();
                }
                else if (RCB_ShippedStatus.Text == "Delayed")
                {
                    var query = from r in dt1.AsEnumerable()
                                where r.Field<int>("Delayed Days") < 0
                                select r;
                    if (query != null || query.Count() != 0)
                        newDT = query.CopyToDataTable();
                }
                else if (RCB_ShippedStatus.Text == "Due")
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

                if (Session["UserProfile"].ToString().ToUpper().Trim() != "ADMIN")
                {
                    DataRow[] foundRows;
                    foundRows = newDT.Select(" Responsible = '" + Session["LoginName"].ToString() + "'", "Responsible");
                    newDT.Clear();
                    foreach (DataRow row in foundRows)
                    {
                        newDT.ImportRow(row);
                    }
                }

                DataGrid1.DataSource = newDT;
                DataGrid1.DataBind();
            }
            else if (Type == "LIP")
            {
                dt2 = GetAll_LABDIP(Session["CookieConnection"].ToString(), RCB_ShippedStatus.SelectedValue.ToString(), RCB_Buyer.SelectedValue.ToString(), RCB_Brand.SelectedValue.ToString(), strStyle, txt_DateFrom.Text == "" ? DateTime.Now.AddMonths(1) : Convert.ToDateTime(txt_DateFrom.Text));
                dt1 = dt2.Copy();
                if (Session["UserProfile"].ToString().ToUpper().Trim() != "ADMIN")
                {
                    string sd = Session["LoginName"].ToString().ToUpper().Trim();
                    var query = from r in dt2.AsEnumerable()
                                where r.Field<string>("Responsible").ToUpper().Trim() == Session["LoginName"].ToString().ToUpper().Trim()
                                select r;
                    dt1.Clear();
                    if (query != null || query.Count() != 0)
                        dt1 = query.CopyToDataTable();
                }
                DataGrid2.DataSource = dt1;
                DataGrid2.DataBind();
            }
            else if (Type == "WIP")
            {
                DataGrid3.DataSource = GetWIPReport();
                DataGrid3.DataBind();
            }
        }
        catch { }
    }

    public DataTable GetAll(string compcode, string ShipedType, string BuyerID, string brand, string StyleList, DateTime FirstDelDate, string Status)
    {
        RadioButtonList RadioBtn_Dates = (RadioButtonList)this.Parent.FindControl("RadioBtn_Dates");
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[8];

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
            if (BuyerID != "- Select -" && BuyerID != "0" && BuyerID != "")
                paramsToStore[3].Value = BuyerID;
            else
                paramsToStore[3].Value = "";
            paramsToStore[4] = new SqlParameter("@brand", SqlDbType.VarChar);
            paramsToStore[4].Size = 100;
            if (brand != "- Select -" && brand != "0" && brand != "")
                paramsToStore[4].Value = brand;
            else
                paramsToStore[4].Value = "";
            paramsToStore[5] = new SqlParameter("@StyleList", SqlDbType.VarChar);
            paramsToStore[5].Size = 4000;
            if (StyleList != "- Select -" && StyleList != "0" && StyleList != "")
                paramsToStore[5].Value = StyleList;
            else
                paramsToStore[5].Value = "";

            paramsToStore[6] = new SqlParameter("@FirstDelDate", SqlDbType.VarChar);
            paramsToStore[6].Value = FirstDelDate.ToString("dd-MMM-yyyy");


            if (RadioBtn_Dates.SelectedValue == "0")
            {
                paramsToStore[7] = new SqlParameter("@Action", SqlDbType.Int);
                paramsToStore[7].Value = 1;
            }
            else
            {
                paramsToStore[7] = new SqlParameter("@Action", SqlDbType.Int);
                paramsToStore[7].Value = 2;
            }



            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.StoredProcedure, "[USP_GET_T_AND_A_BuyerWiseAll]", paramsToStore).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }
    public DataTable GetAll_LABDIP(string compcode, string ShipedType, string BuyerID, string brand, string StyleList, DateTime FirstDelDate)
    {
        DataTable dt = new DataTable();
        RadioButtonList RadioBtn_Dates = (RadioButtonList)this.Parent.FindControl("RadioBtn_Dates");
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[8];

            paramsToStore[0] = new SqlParameter("@Date", SqlDbType.DateTime);
            paramsToStore[0].Value = DateTime.Now;
            paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
            paramsToStore[1].Size = 10;
            paramsToStore[1].Value = compcode;
            paramsToStore[2] = new SqlParameter("@ShipedType", SqlDbType.VarChar);
            paramsToStore[2].Size = 100;
            if (ShipedType != "- Select -" && ShipedType != "0")
                paramsToStore[2].Value = ShipedType;
            else
                paramsToStore[2].Value = "";
            paramsToStore[3] = new SqlParameter("@BuyerID", SqlDbType.VarChar);
            paramsToStore[3].Size = 100;
            if (BuyerID != "- Select -" && BuyerID != "0")
                paramsToStore[3].Value = BuyerID;
            else
                paramsToStore[3].Value = "";
            paramsToStore[4] = new SqlParameter("@brand", SqlDbType.VarChar);
            paramsToStore[4].Size = 100;
            if (brand != "- Select -" && brand != "0")
                paramsToStore[4].Value = brand;
            else
                paramsToStore[4].Value = "";
            paramsToStore[5] = new SqlParameter("@StyleList", SqlDbType.VarChar);
            paramsToStore[5].Size = 4000;
            if (brand != "- Select -" && brand != "0")
                paramsToStore[5].Value = StyleList;
            else
                paramsToStore[5].Value = "";
            paramsToStore[6] = new SqlParameter("@FirstDelDate", SqlDbType.VarChar);
            paramsToStore[6].Value = FirstDelDate.ToString("dd-MMM-yyyy");

            if (RadioBtn_Dates.SelectedValue == "0")
            {
                paramsToStore[7] = new SqlParameter("@Action", SqlDbType.Int);
                paramsToStore[7].Value = 1;
            }
            else
            {
                paramsToStore[7] = new SqlParameter("@Action", SqlDbType.Int);
                paramsToStore[7].Value = 2;
            }


            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
              CommandType.StoredProcedure, "[USP_GET_T_AND_A_BuyerWiseAllNew]", paramsToStore).Tables[0];
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;

    }
    public DataTable GetWIPReport()
    {
        DataTable dt = new DataTable();
        try
        {
            if (Session["UserProfile"].ToString().ToUpper().Trim() == "ADMIN")
            {
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.StoredProcedure, "WIPReport ").Tables[0];
            }
            else
            {
                SqlParameter[] paramsToStore = new SqlParameter[1];
                paramsToStore[0] = new SqlParameter("@Merchant", SqlDbType.VarChar);
                paramsToStore[0].Size = 50;
                paramsToStore[0].Value = Session["LoginName"];
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.StoredProcedure, "WIPReportMerchant ", paramsToStore).Tables[0];
            }
        }
        catch (Exception excp)
        {
            Console.Write(excp.ToString());
        }
        return dt;
    }
    protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            RadComboBox RCB_ShippedStatus = (RadComboBox)this.Parent.FindControl("RCB_ShippedStatus");
            RadComboBox RCB_Buyer = (RadComboBox)this.Parent.FindControl("RCB_Buyer");
            TextBox txt_DateFrom = (TextBox)this.Parent.FindControl("txt_DateFrom");
            TextBox txt_DateTo = (TextBox)this.Parent.FindControl("txt_DateTo");
            RadioButtonList RadioBtn_Dates = (RadioButtonList)this.Parent.FindControl("RadioBtn_Dates");
            RadComboBox RCB_Style = (RadComboBox)this.Parent.FindControl("RCB_Style");
            RadComboBox RCB_Brand = (RadComboBox)this.Parent.FindControl("RCB_Brand");
            RadComboBox RCB_KeyNumber = (RadComboBox)this.Parent.FindControl("RCB_KeyNumber");
            RadComboBox RCBTNAStatus = (RadComboBox)this.Parent.FindControl("RCBTNAStatus");
            Session["Buyer"] = "N";
            Session["Style"] = "N";
            Session["Brand"] = "N";
            Session["KeyNo"] = "N";
            Session["TNAType"] = RCBTNAStatus.SelectedItem.Text;
            if (RCB_Buyer.Text != "- Select -" && RCB_Buyer.Text != "All")
            {
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text,
                    "Select Alias  from PTY_MT where Name Like '" + RCB_Buyer.Text + "%'").Tables[0];

                Session["Buyer"] = dt.Rows[0][0].ToString().Substring(0, dt.Rows[0][0].ToString().Length > 8 ? 8 : dt.Rows[0][0].ToString().Length);
            }
            if (RCB_Style.Text != "- Select -" && RCB_Style.Text != "All" && RCB_Style.Text != "0")
            {
                Session["Style"] = RCB_Style.Text;
            }
            if (RCB_Brand.Text != "- Select -" && RCB_Brand.Text != "All")
            {
                Session["Brand"] = RCB_Brand.Text;
            }
            if (RCB_KeyNumber.SelectedValue != "- Select -" && RCB_KeyNumber.SelectedValue != "All")
            {
                Session["KeyNo"] = RCB_KeyNumber.SelectedValue.ToString();
            }
            Response.Redirect("TnAupdation.aspx");

        }
        catch { }
    }






}
