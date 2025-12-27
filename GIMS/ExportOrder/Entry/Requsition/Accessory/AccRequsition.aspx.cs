using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExportOrder_Entry_Requsition_Accessory_AccRequsition : System.Web.UI.Page
{
    public static string LoginCompCode = "";
    public static string BuyerIDs = "";
    public static string StyleNos = "";
    public static string KeyNumbers = "";
    public static string EDPNumbers = "";
    public static string PONos = "";
    public static string Colors = "";
    public static string Prints = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack == true)
        {
            try
            {
                BuyerIDs = "";
                StyleNos = "";
                KeyNumbers = "";
                EDPNumbers = "";
                PONos = "";
                Colors = "";
                Prints = "";

                LoginCompCode = Session["CookieConnection"].ToString();
                PopulateBuyer();

                RadGrid_Req.DataSource = null;
                RadGrid_Req.DataBind();

                BindReqList();
            }
            catch
            {
            }
        }


    }

    #region Methods : Populate Dropdowns
    public void PopulateBuyer()
    {
        try
        {
            string str_Permission = "sp_PopulateBuyer_Req  '" + txt_Buyer.Text + "','" + LoginCompCode + "' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Permission).Tables[0];

            cb_Buyer.DataSource = dt;
            cb_Buyer.DataTextField = "Buyer";
            cb_Buyer.DataValueField = "ID";
            cb_Buyer.DataBind();
        }
        catch
        {
        }
    }

    public void PopulateStyleNo()
    {
        try
        {
            string str_Permission = "sp_PopulateStyleNo_Req  '" + BuyerIDs + "','" + txt_Style.Text + "','" + LoginCompCode + "' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Permission).Tables[0];

            cb_Style.DataSource = dt;
            cb_Style.DataTextField = "StyleNo";
            cb_Style.DataValueField = "ID";
            cb_Style.DataBind();

            string[] str = StyleNos.Split(',');
            foreach (ListItem item in cb_Style.Items)
            {
                if (str.Contains(item.Value) == true)
                {
                    item.Selected = true;
                }

            }
        }
        catch
        {
        }
    }

    public void PopulateKeyNumber()
    {
        try
        {
            string str_Permission = "sp_PopulateKeyNumber_Req  '" + BuyerIDs + "','" + StyleNos + "','" + txt_KeyNumber.Text + "','" + LoginCompCode + "' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Permission).Tables[0];

            cb_KeyNumber.DataSource = dt;
            cb_KeyNumber.DataTextField = "Key_Number";
            cb_KeyNumber.DataValueField = "Key_Number";
            cb_KeyNumber.DataBind();

            string[] str = KeyNumbers.Split(',');
            foreach (ListItem item in cb_KeyNumber.Items)
            {
                if (str.Contains(item.Value) == true)
                {
                    item.Selected = true;
                }

            }
        }
        catch
        {
        }
    }

    public void PopulateEDPNumber()
    {
        try
        {
            string str_Permission = "sp_PopulateEDPNumber_Req  '" + BuyerIDs + "','" + StyleNos + "','" + KeyNumbers + "','" + txt_EDPNumber.Text + "','" + LoginCompCode + "' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Permission).Tables[0];

            cb_EDPNumber.DataSource = dt;
            cb_EDPNumber.DataTextField = "EDP_Number";
            cb_EDPNumber.DataValueField = "EDP_Number";
            cb_EDPNumber.DataBind();

            string[] str = EDPNumbers.Split(',');
            foreach (ListItem item in cb_EDPNumber.Items)
            {
                if (str.Contains(item.Value) == true)
                {
                    item.Selected = true;
                }

            }
        }
        catch
        {
        }
    }

    public void PopulateColor()
    {
        try
        {
            string str_Permission = "sp_PopulateColor_Req  '" + BuyerIDs + "','" + StyleNos + "','" + KeyNumbers + "','" + EDPNumbers + "','" + txt_Color.Text + "','" + LoginCompCode + "' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Permission).Tables[0];

            cb_Color.DataSource = dt;
            cb_Color.DataTextField = "Color";
            cb_Color.DataValueField = "ID";
            cb_Color.DataBind();

            string[] str = Colors.Split(',');
            foreach (ListItem item in cb_Color.Items)
            {
                if (str.Contains(item.Value) == true)
                {
                    item.Selected = true;
                }

            }
        }
        catch
        {
        }
    }

    public void PopulatePrint()
    {
        try
        {
            string str_Permission = "sp_PopulatePrint_Req  '" + BuyerIDs + "','" + StyleNos + "','" + KeyNumbers + "','" + EDPNumbers + "','" + Colors + "','" + txt_Print.Text + "','" + LoginCompCode + "' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Permission).Tables[0];

            cb_Print.DataSource = dt;
            cb_Print.DataTextField = "Print";
            cb_Print.DataValueField = "ID";
            cb_Print.DataBind();

            string[] str = Prints.Split(',');
            foreach (ListItem item in cb_Print.Items)
            {
                if (str.Contains(item.Value) == true)
                {
                    item.Selected = true;
                }

            }
        }
        catch
        {
        }
    }
    #endregion

    #region Checkbox Events
    protected void cb_Buyer_SelectedIndexChanged(object sender, EventArgs e)
    {
        string s = "";
        foreach (ListItem item in cb_Buyer.Items)
        {
            if (item.Selected)
            {
                if (BuyerIDs.Split(',').Contains(item.Value) == false)
                    s += item.Value + ",";
            }
            else
            {
                if (BuyerIDs.Split(',').Contains(item.Value) == true)
                {
                    BuyerIDs = BuyerIDs.Replace(item.Value + ",", "");
                }
            }
        }
        BuyerIDs = BuyerIDs + s;
        PopulateStyleNo();
        PopulateKeyNumber();
        PopulateEDPNumber();
        PopulateColor();
        PopulatePrint();
    }

    protected void cb_Style_SelectedIndexChanged(object sender, EventArgs e)
    {
        string s = "";
        foreach (ListItem item in cb_Style.Items)
        {
            if (item.Selected)
            {
                if (StyleNos.Split(',').Contains(item.Value) == false)
                    s += item.Value + ",";
            }
            else
            {
                if (StyleNos.Split(',').Contains(item.Value) == true)
                {
                    StyleNos = StyleNos.Replace(item.Value + ",", "");
                }
            }
        }
        StyleNos = StyleNos + s;
        PopulateKeyNumber();
        PopulateEDPNumber();
        PopulateColor();
        PopulatePrint();
    }

    protected void cb_KeyNumber_SelectedIndexChanged(object sender, EventArgs e)
    {
        string s = "";
        foreach (ListItem item in cb_KeyNumber.Items)
        {
            if (item.Selected)
            {
                if (KeyNumbers.Split(',').Contains(item.Value) == false)
                    s += item.Value + ",";
            }
            else
            {
                if (KeyNumbers.Split(',').Contains(item.Value) == true)
                {
                    KeyNumbers = KeyNumbers.Replace(item.Value + ",", "");
                }
            }
        }
        KeyNumbers = KeyNumbers + s;
        PopulateEDPNumber();
        PopulateColor();
        PopulatePrint();
    }

    protected void cb_EDPNumber_SelectedIndexChanged(object sender, EventArgs e)
    {
        string s = "";
        foreach (ListItem item in cb_EDPNumber.Items)
        {
            if (item.Selected)
            {
                if (EDPNumbers.Split(',').Contains(item.Value) == false)
                    s += item.Value + ",";
            }
            else
            {
                if (EDPNumbers.Split(',').Contains(item.Value) == true)
                {
                    EDPNumbers = EDPNumbers.Replace(item.Value + ",", "");
                }
            }
        }
        EDPNumbers = EDPNumbers + s;
        PopulateColor();
        PopulatePrint();
    }

    protected void cb_Color_SelectedIndexChanged(object sender, EventArgs e)
    {
        string s = "";
        foreach (ListItem item in cb_Color.Items)
        {
            if (item.Selected)
            {
                if (Colors.Split(',').Contains(item.Value) == false)
                    s += item.Value + ",";
            }
            else
            {
                if (Colors.Split(',').Contains(item.Value) == true)
                {
                    Colors = Colors.Replace(item.Value + ",", "");
                }
            }
        }
        Colors = Colors + s;
        PopulatePrint();
    }

    protected void cb_Print_SelectedIndexChanged(object sender, EventArgs e)
    {
        string s = "";
        foreach (ListItem item in cb_Print.Items)
        {
            if (item.Selected)
            {
                if (Prints.Split(',').Contains(item.Value) == false)
                    s += item.Value + ",";
            }
            else
            {
                if (Prints.Split(',').Contains(item.Value) == true)
                {
                    Prints = Colors.Replace(item.Value + ",", "");
                }
            }
        }
        Prints = Prints + s;
    }
    #endregion

    #region Textbox Events
    protected void txt_Buyer_TextChanged(object sender, EventArgs e)
    {
        PopulateBuyer();

        string[] str = BuyerIDs.Split(',');
        foreach (ListItem item in cb_Buyer.Items)
        {
            if (str.Contains(item.Value) == true)
            {
                item.Selected = true;
            }
        }
    }

    protected void txt_Style_TextChanged(object sender, EventArgs e)
    {
        PopulateStyleNo();
    }

    protected void txt_KeyNumber_TextChanged(object sender, EventArgs e)
    {
        PopulateKeyNumber();
    }

    protected void txt_EDPNumber_TextChanged(object sender, EventArgs e)
    {
        PopulateEDPNumber();
    }

    protected void txt_Color_TextChanged(object sender, EventArgs e)
    {
        PopulateColor();
    }

    protected void txt_Print_TextChanged(object sender, EventArgs e)
    {
        PopulatePrint();
    }
    #endregion

    public void BindReqList()
    {
        string str = "";
        try
        {
            str = " <table  width='125px' border='1'   bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;'>";
            str += " <tr style='background-color: #c0c0c0; border-bottom: solid 2px #000000;font-weight:bold'>";
            str += " <td> Requsition No.</td>";
            str += "</tr>";
            str += "<tr><td>No Records Found.</td></tr></table>";
            ltr_ReqNoList.Text = str;
        }
        catch
        {
        }
    }

}