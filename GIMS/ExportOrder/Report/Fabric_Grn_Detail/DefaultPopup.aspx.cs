using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EntityClass;
using DataAccess;
using Telerik.Web;
using System.Data;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Data.SqlClient;
using Telerik.Web.UI;
public partial class ExportOrder_Report_FabricGRNDetail_DefaultPopup : System.Web.UI.Page
{
    public static string LoginCompCode = "";
    public static string LoginName = "";
    public static string Buyer = "";
    public static string Item = "";
    public static string Style = "";
    public static string Process = "";
    public static string SF_ID = "";

    public static string IDs = "";
    public static string ItemNames = "";
    public static string Colors = "";
    public static string Prints = "";
    public static string Quality = "";
    public static string Rates = "";
    public static string Consumptions = "";
    public static string PrintReq = "";
    public static string ColorReq = "";

    public static string ReqNos = "";

    private DataTable dtFabric
    {
        get
        {
            return (DataTable)ViewState["dtFabric"];
        }
        set
        {
            ViewState["dtFabric"] = value;
        }
    }

    private DataTable dtPrint
    {
        get
        {
            return (DataTable)ViewState["dtPrint"];
        }
        set
        {
            ViewState["dtPrint"] = value;
        }
    }

    private DataTable dtColor
    {
        get
        {
            return (DataTable)ViewState["dtColor"];
        }
        set
        {
            ViewState["dtColor"] = value;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            GetDropdonData();
            if ((Session["CookieConnection"] != null) && (Session["LoginName"] != null))
            {
                LoginCompCode = Session["CookieConnection"].ToString();
                LoginName = Session["LoginName"].ToString();
                Buyer = Request.QueryString["Buyer"].ToString().Replace('/', '&');
                Item = Request.QueryString["Item"].ToString();
                Style = Request.QueryString["Style"].ToString();
                Process = Request.QueryString["Process"].ToString();
                SF_ID = Request.QueryString["SF_ID"].ToString();
                BindGrid();

                lbl_Heading.Text = "Update Requisition";
                lbl_Style.Text = "<Span style='font-family:Calibri;font-size:14px;font-weight:bold'>Style : </span><Span style='font-family:Calibri;font-size:14px'>" + Style + "</span>";

            }
            else
                Response.Redirect("../Default.aspx");
        }
    }

    private void BindGrid()
    {
        try
        {
            string str = "sp_SelectRequsitionDetail_Fab_Popup '" + Buyer + "','" + Item + "','" + Style + "','" + LoginCompCode + "','" + Process + "'," + SF_ID + "";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            ViewState["dt"] = dt;

            gv_ReqDetail.DataSource = dt;
            gv_ReqDetail.DataBind();
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }

    public void GetDropdonData()
    {
        try
        {
            string str = "Select 0 as ID,'' as Fabric UNION SELECT ID,Fabric From Fabric Order By Fabric";
            dtFabric = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        }
        catch
        { }

        try
        {
            string str = "Select '' as 'PRINT',0 as ID UNION SELECT DISTINCT([PRINT]),ID FROM [PRINT] where [print] is not null order by [print]";
            dtPrint = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        }
        catch
        { }

        try
        {
            string str = "Select '' as NAME, 0 as ID UNION SELECT DISTINCT NAME,ID FROM COLOUR where [name] is not null order by name";
            dtColor = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        }
        catch
        { }
    }

    protected void gv_ReqDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {
        try
        {
            string str = "sp_SelectRequsitionDetail_Fab_Popup '" + Buyer + "','" + Item + "','" + Style + "','" + LoginCompCode + "','" + Process + "'," + SF_ID + "";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

            gv_ReqDetail.DataSource = dt;
        }
        catch
        { }
    }

    protected void gv_ReqDetail_ItemDataBound(object sender, GridItemEventArgs e)
    {
        #region GridDataItem
        try
        {
            if (e.Item is GridDataItem)
            {
                DropDownList dd_Fabric = ((DropDownList)e.Item.FindControl("dd_Fabric"));
                DropDownList dd_Color = ((DropDownList)e.Item.FindControl("dd_Color"));
                DropDownList dd_Print = ((DropDownList)e.Item.FindControl("dd_Print"));
                DropDownList dd_Quality = ((DropDownList)e.Item.FindControl("dd_Quality"));

                Label lbl_Fabric = ((Label)e.Item.FindControl("lbl_Fabric"));
                Label lbl_Color = ((Label)e.Item.FindControl("lbl_Color"));
                Label lbl_Print = ((Label)e.Item.FindControl("lbl_Print"));
                Label lbl_Quality = ((Label)e.Item.FindControl("lbl_Quality"));

                Label lbl_PrintReq = ((Label)e.Item.FindControl("lbl_PrintReq"));
                Label lbl_ColorReq = ((Label)e.Item.FindControl("lbl_ColorReq"));

                dd_Fabric.DataSource = dtFabric;
                dd_Fabric.DataTextField = "Fabric";
                dd_Fabric.DataValueField = "Fabric";
                dd_Fabric.DataBind();

                dd_Fabric.SelectedValue = lbl_Fabric.Text;

                dd_Color.DataSource = dtColor;
                dd_Color.DataTextField = "NAME";
                dd_Color.DataValueField = "NAME";
                dd_Color.DataBind();

                dd_Color.SelectedValue = lbl_Color.Text;

                dd_Print.DataSource = dtPrint;
                dd_Print.DataTextField = "PRINT";
                dd_Print.DataValueField = "PRINT";
                dd_Print.DataBind();

                dd_Print.SelectedValue = lbl_Print.Text;

                try
                {
                    string str = "Select '' as QUALITY,0 as Id UNION SELECT QUALITY.QUALITY,QUALITY.ID FROM QUALITY  where FAbric = (SELECT ID  From Fabric where Fabric='" + dd_Fabric.SelectedValue + "') GROUP BY QUALITY.QUALITY,QUALITY.ID";
                    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

                    dd_Quality.DataSource = dt;
                    dd_Quality.DataTextField = "QUALITY";
                    dd_Quality.DataValueField = "QUALITY";
                    dd_Quality.DataBind();

                    dd_Quality.SelectedValue = lbl_Quality.Text;
                }
                catch
                { }

                if (lbl_PrintReq.Text == "1")
                {
                    dd_Print.Visible = false;
                    lbl_Print.Visible = true;
                }
                if (lbl_ColorReq.Text == "1")
                {
                    dd_Color.Visible = false;
                    lbl_Color.Visible = true;
                }

            }
        }
        catch
        {
        }
        #endregion
    }

    protected void gv_ReqDetail_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {

            GridDataItem itemS = (GridDataItem)e.Item;

            DropDownList dd_Fabric = (DropDownList)itemS.FindControl("dd_Fabric");
            DropDownList dd_Color = (DropDownList)itemS.FindControl("dd_Color");
            DropDownList dd_Print = (DropDownList)itemS.FindControl("dd_Print");
            DropDownList dd_Quality = (DropDownList)itemS.FindControl("dd_Quality");

            TextBox txt_Consumption = (TextBox)itemS.FindControl("txt_Consumption");


            dd_Fabric.Attributes.Add("onchange", " Chk_Selected('" + itemS.ItemIndex + "')");
            dd_Color.Attributes.Add("onchange", " Chk_Selected('" + itemS.ItemIndex + "')");
            dd_Print.Attributes.Add("onchange", " Chk_Selected('" + itemS.ItemIndex + "')");
            dd_Quality.Attributes.Add("onchange", " Chk_Selected('" + itemS.ItemIndex + "')");
            txt_Consumption.Attributes.Add("onchange", " Chk_Selected('" + itemS.ItemIndex + "')");



        }
    }

    protected void btn_Update_Click(object sender, EventArgs e)
    {
        GetValuesForUpdate();
        try
        {
            string str = "sp_UpdateFabReq '" + IDs + "','" + ItemNames + "','" + Colors + "','" + Prints + "','" + Quality + "','" + Consumptions + "','" + PrintReq + "','" + ColorReq + "','" + ReqNos + "'";
            int ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            if (ret != 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);
                BindGrid();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Some Error Occured, Please Try Again.');", true);
            }

        }
        catch
        {
        }

        IDs = "";
        ItemNames = "";
        Colors = "";
        Prints = "";
        Quality = "";
        Rates = "";
        Consumptions = "";
        PrintReq = "";
        ColorReq = "";
        ReqNos = "";
    }

    public void GetValuesForUpdate()
    {
        try
        {

            for (int i = 0; i < gv_ReqDetail.Items.Count; i++)
            {
                if (((CheckBox)gv_ReqDetail.Items[i].FindControl("CHK_Select")).Checked == true)
                {
                    ItemNames += ((DropDownList)gv_ReqDetail.Items[i].FindControl("dd_Fabric")).SelectedValue + ",";
                    Colors += ((DropDownList)gv_ReqDetail.Items[i].FindControl("dd_Color")).SelectedValue + ",";
                    Prints += ((DropDownList)gv_ReqDetail.Items[i].FindControl("dd_Print")).SelectedValue + ",";
                    Quality += ((DropDownList)gv_ReqDetail.Items[i].FindControl("dd_Quality")).SelectedValue + ",";

                    Consumptions += ((TextBox)gv_ReqDetail.Items[i].FindControl("txt_Consumption")).Text + ",";

                    IDs += ((Label)gv_ReqDetail.Items[i].FindControl("lbl_ID")).Text + ",";
                    PrintReq += ((((DropDownList)gv_ReqDetail.Items[i].FindControl("dd_Print")).Visible == true) ? "0" : "1") + ",";
                    ColorReq += ((((DropDownList)gv_ReqDetail.Items[i].FindControl("dd_Color")).Visible == true) ? "0" : "1") + ",";

                    ReqNos += ((Label)gv_ReqDetail.Items[i].FindControl("lbl_ReqNo")).Text + ",";
                }
            }

            ItemNames = ItemNames.TrimEnd(',');
            Colors = Colors.TrimEnd(',');
            Prints = Prints.TrimEnd(',');
            Quality = Quality.TrimEnd(',');

            Consumptions = Consumptions.TrimEnd(',');

            IDs = IDs.TrimEnd(',');
            PrintReq = PrintReq.TrimEnd(',');
            ColorReq = ColorReq.TrimEnd(',');
            ReqNos = ReqNos.TrimEnd(',');
        }
        catch
        {
        }
    }
}