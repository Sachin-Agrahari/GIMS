using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Microsoft.ApplicationBlocks.Data;

public partial class TandAapproval_FabricBreakup : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Key_Number"] != null)
        {
            FillListAll(Session["Key_Number"].ToString());
        }
    }

    public void FillListAll(string Key_Number)
    {
        DataTable ds = new DataTable();
        //---------Color-----------
        string cmdstr = "SELECT DISTINCT COLOUR.NAME,COLOUR.ID FROM EXPORT_ORDER_DETAIL,COLOUR , Style_size_delivery WHERE Export_order_detail.Key_number = Style_size_delivery.Key_number ";
        cmdstr += " And Export_order_detail.EDP_number = Style_size_delivery.Edp_number And Export_order_detail.CompCode = Style_size_delivery.CompCode And  ";
        cmdstr += " export_order_detail.compcode='" + Session["CookieConnection"].ToString() + "' and EXPORT_ORDER_DETAIL.COLOUR =COLOUR.ID AND ";
        cmdstr += " Export_order_detail.KEY_NUMBER ='" + Key_Number + "' AND LEN(RTRIM(COLOUR.NAME)) >0 And STYLE_SIZE_DELIVERY.STATUS <> 'Cancelled'";
        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, cmdstr).Tables[0];
        ChkColor.DataSource = ds;
        ChkColor.DataTextField = "NAME";
        ChkColor.DataValueField = "ID";
        ChkColor.DataBind();

        //---------Print-----------
        cmdstr = "SELECT DISTINCT [PRINT].[PRINT],[PRINT].ID FROM EXPORT_ORDER_DETAIL,[PRINT] , Style_size_delivery WHERE Export_order_detail.Key_number = Style_size_delivery.Key_number ";
        cmdstr += " And Export_order_detail.EDP_number = Style_size_delivery.Edp_number And Export_order_detail.CompCode = Style_size_delivery.CompCode And  ";
        cmdstr += " export_order_detail.compcode='" + Session["CookieConnection"].ToString() + "' and EXPORT_ORDER_DETAIL.[PRINT] =[PRINT].ID AND ";
        cmdstr += " Export_order_detail.KEY_NUMBER ='" + Key_Number + "' AND LEN(RTRIM([PRINT].[PRINT])) >0 And STYLE_SIZE_DELIVERY.STATUS <> 'Cancelled' ";

        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, cmdstr).Tables[0];
        ChkPrint.DataSource = ds;
        ChkPrint.DataTextField = "PRINT";
        ChkPrint.DataValueField = "ID";
        ChkPrint.DataBind();

        //---------COUNTRY----------
        cmdstr = " SELECT DISTINCT COUNTRY.COUNTRY,COUNTRY.ID FROM EXPORT_ORDER_DETAIL,COUNTRY , Style_size_delivery WHERE Export_order_detail.Key_number = Style_size_delivery.Key_number ";
        cmdstr += " And Export_order_detail.EDP_number = Style_size_delivery.Edp_number And Export_order_detail.CompCode = Style_size_delivery.CompCode And ";
        cmdstr += " export_order_detail.compcode='" + Session["CookieConnection"].ToString() + "' and EXPORT_ORDER_DETAIL.COUNTRY =COUNTRY.ID AND ";
        cmdstr += " Export_order_detail.KEY_NUMBER ='" + Key_Number + "' AND LEN(RTRIM(COUNTRY.COUNTRY)) >0 And STYLE_SIZE_DELIVERY.STATUS <> 'Cancelled' ";

        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, cmdstr).Tables[0];
        ChkCountry.DataSource = ds;
        ChkCountry.DataTextField = "COUNTRY";
        ChkCountry.DataValueField = "ID";
        ChkCountry.DataBind();

        //---------PO--------------
        cmdstr = " SELECT DISTINCT PONUMBER FROM EXPORT_ORDER_DETAIL , Style_size_delivery WHERE Export_order_detail.Key_number = Style_size_delivery.Key_number ";
        cmdstr += " And Export_order_detail.EDP_number = Style_size_delivery.Edp_number And Export_order_detail.CompCode = Style_size_delivery.CompCode And ";
        cmdstr += " export_order_detail.compcode='" + Session["CookieConnection"].ToString() + "' and Export_order_detail.KEY_NUMBER ='" + Key_Number + "' AND ";
        cmdstr += "  LEN(RTRIM(PONUMBER)) >0 And STYLE_SIZE_DELIVERY.STATUS <> 'Cancelled' ";

        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, cmdstr).Tables[0];
        ChkPO.DataSource = ds;
        ChkPO.DataTextField = "PONUMBER";
        ChkPO.DataValueField = "PONUMBER";
        ChkPO.DataBind();


        //---------Item--------------
        cmdstr = " SELECT DISTINCT DESCRIPTION FROM EXPORT_ORDER_DETAIL , Style_size_delivery WHERE Export_order_detail.Key_number = Style_size_delivery.Key_number ";
        cmdstr += " And Export_order_detail.EDP_number = Style_size_delivery.Edp_number And Export_order_detail.CompCode = Style_size_delivery.CompCode And ";
        cmdstr += " export_order_detail.compcode='" + Session["CookieConnection"].ToString() + "' and Export_order_detail.KEY_NUMBER ='" + Key_Number + "' AND ";
        cmdstr += " LEN(RTRIM(DESCRIPTION)) >0 And STYLE_SIZE_DELIVERY.STATUS <> 'Cancelled'";

        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, cmdstr).Tables[0];
        ChkItem.DataSource = ds;
        ChkItem.DataTextField = "DESCRIPTION";
        ChkItem.DataValueField = "DESCRIPTION";
        ChkItem.DataBind();


        //---------EDP NUMBER--------------
        cmdstr = " SELECT DISTINCT Export_order_detail.EDP_NUMBER FROM EXPORT_ORDER_DETAIL , Style_size_delivery WHERE Export_order_detail.Key_number = Style_size_delivery.Key_number ";
        cmdstr += " And Export_order_detail.EDP_number = Style_size_delivery.Edp_number And Export_order_detail.CompCode = Style_size_delivery.CompCode And ";
        cmdstr += " export_order_detail.compcode='" + Session["CookieConnection"].ToString() + "' and Export_order_detail.KEY_NUMBER ='" + Key_Number + "' AND ";
        cmdstr += " LEN(RTRIM(Export_order_detail.EDP_NUMBER)) >0 And STYLE_SIZE_DELIVERY.STATUS <> 'Cancelled' ";

        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, cmdstr).Tables[0];
        ChkEDPNo.DataSource = ds;
        ChkEDPNo.DataTextField = "EDP_NUMBER";
        ChkEDPNo.DataValueField = "EDP_NUMBER";
        ChkEDPNo.DataBind();

        ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.Text, "Select BreakType,BreakValue from ConsBreakup_F where Fab_ID = " + Session["Style_fab_acc_ID"].ToString() + " ").Tables[0];
        string expression = " BreakType = 'COLOUR'";  
        string sortOrder = "BreakType ASC";
        DataRow[] foundRows;
        // Use the Select method to find all rows matching the filter.
        foundRows = ds.Select(expression, sortOrder);
        for (int i = 0; i < foundRows.Length; i++)
        {
            foreach (ListItem item in ChkColor.Items)
                if (item.Value.Trim() == foundRows[i][1].ToString().Trim())
                    item.Selected = true;
        }

        expression = " BreakType = 'ITEM'";
        sortOrder = "BreakType ASC";
        foundRows = ds.Select(expression, sortOrder);
        for (int i = 0; i < foundRows.Length; i++)
        {
            foreach (ListItem item in ChkItem.Items)
                if (item.Value.Trim() == foundRows[i][1].ToString().Trim())
                    item.Selected = true;
        }

        expression = " BreakType = 'COUNTRY'";
        sortOrder = "BreakType ASC";
        foundRows = ds.Select(expression, sortOrder);
        for (int i = 0; i < foundRows.Length; i++)
        {
            foreach (ListItem item in ChkCountry.Items)
                if (item.Value.Trim() == foundRows[i][1].ToString().Trim())
                    item.Selected = true;
        }

        expression = " BreakType = 'PRINT'";
        sortOrder = "BreakType ASC";
        foundRows = ds.Select(expression, sortOrder);
        for (int i = 0; i < foundRows.Length; i++)
        {
            foreach (ListItem item in ChkPrint.Items)
                if (item.Value.Trim() == foundRows[i][1].ToString().Trim())
                    item.Selected = true;
        }

        expression = " BreakType = 'PO NO.'";
        sortOrder = "BreakType ASC";
        foundRows = ds.Select(expression, sortOrder);
        for (int i = 0; i < foundRows.Length; i++)
        {
            foreach (ListItem item in ChkPO.Items)
                if (item.Value.Trim() == foundRows[i][1].ToString().Trim())
                    item.Selected = true;
        }

        expression = " BreakType = 'EDP NO.'";
        sortOrder = "BreakType ASC";
        foundRows = ds.Select(expression, sortOrder);
        for (int i = 0; i < foundRows.Length; i++)
        {
            foreach (ListItem item in ChkEDPNo.Items)
                if (item.Value.Trim() == foundRows[i][1].ToString().Trim())
                    item.Selected = true;
        }
    }

    protected void BTN_Save_click(object sender, EventArgs e)
    {
      
    }

    protected void Btn_Close_Click(object sender, EventArgs e)
    {
        
    }
}
