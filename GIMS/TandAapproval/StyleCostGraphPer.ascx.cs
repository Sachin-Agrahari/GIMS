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
using Telerik.Web.UI;
using System.Drawing;
using Telerik.Web.UI.GridExcelBuilder;

public partial class TandAapproval_StyleCostGraphPer : System.Web.UI.UserControl
{
    string Key_Number;
    Int16 CalFlag = 1;
    int TotalColor = 0, RedPer = 0, GreenPer = 0, YellowPer = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        FetchRecord(hd_KeyNo_StyleCostGraph.Value);
        if (!IsPostBack)
        {


        }

    }

    public void FetchRecord(string KeyNumber)
    {
        Key_Number = KeyNumber;
        try
        {
            Session["Key"] = KeyNumber;
            KeyNumber = "'" + KeyNumber.Replace(",", "','") + "'";
            string str = string.Empty;
            RadComboBox DDL = (RadComboBox)this.Parent.FindControl("RCB_ShippedStatus");
            RadioButtonList RadioBtn_Dates = (RadioButtonList)this.Parent.FindControl("RadioBtn_Dates");
            TextBox txt_DateTo = (TextBox)this.Parent.FindControl("txt_DateTo");

            SqlCommand cmd = new SqlCommand();
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            if (CalFlag == 1)
            {
                str = "Select  Alias Buyer_name,sum(case when graph='Green' then 1 else 0 End) Green,sum(case when graph='Red' then 1 else 0 End) Red,sum(case when graph='Orange' then 1 else 0 End) Orange  from view_Graph where Key_Number in (" + KeyNumber + ") ";



                if (DDL.SelectedValue.ToString() == "0")
                {
                    str += "and Status In ('Un shipped', 'Partial','Projected') ";
                }
                else if (DDL.SelectedValue.ToString() == "1")
                {
                    str += "and Status In ('Shipped') ";
                }
                if (RadioBtn_Dates.SelectedValue == "0")
                {
                    str += " and PCD <= '" + Convert.ToDateTime(txt_DateTo.Text).ToString("dd-MMM-yyyy") + "'";
                }
                else
                {
                    str += " and First_delivery_date  <= '" + Convert.ToDateTime(txt_DateTo.Text).ToString("dd-MMM-yyyy") + "'";
                }
                str += "Group By Alias";

                cmd = new SqlCommand(str, con);
            }
            else
            {

                str = "Select  [USer] Buyer_name,sum(case when graph='Green' then 1 else 0 End) Green,sum(case when graph='Red' then 1 else 0 End) Red,sum(case when graph='Orange' then 1 else 0 End) Orange  from View_MerchandiseGraph  where Key_Number  in (" + KeyNumber + ")";

                if (DDL.SelectedValue.ToString() == "0")
                {
                    str += "and Status In ('Un shipped', 'Partial','Projected') ";
                }
                else if (DDL.SelectedValue.ToString() == "1")
                {
                    str += "and Status In ('Shipped') ";
                }
                if (RadioBtn_Dates.SelectedValue == "0")
                {
                    str += "and PCD <= '" + Convert.ToDateTime(txt_DateTo.Text).ToString("dd-MMM-yyyy") + "'";
                }
                else
                {
                    str += "and First_delivery_date  <= '" + Convert.ToDateTime(txt_DateTo.Text).ToString("dd-MMM-yyyy") + "'";
                }
                str += "Group By [USer]";

                cmd = new SqlCommand(str, con);
            }
            cmd.CommandType = CommandType.Text;
            con.Open();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            con.Close();
            if (dt.Rows.Count > 0)
            {
                GraphiD.DataSource = dt;
                GraphiD.DataBind();
            }

        }
        catch
        {
        }

    }
    protected void GraphiD_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item.FindControl("lnkPerform") != null)
        {
            LinkButton lnkPerform = (LinkButton)e.Item.FindControl("lnkPerform");
            LinkButton lnkMerchandise = (LinkButton)e.Item.FindControl("lnkMerchandise");

            if (CalFlag == 1)
            {
                lnkPerform.Font.Bold = true;
                lnkMerchandise.Font.Bold = false;
            }
            else
            {
                lnkPerform.Font.Bold = false;
                lnkMerchandise.Font.Bold = true;
            }
        }
        if (e.Item.FindControl("lblInner") != null)
        {
            LinkButton lblInner = e.Item.FindControl("lblInner") as LinkButton;
            LinkButton lblInner1 = e.Item.FindControl("lblInner1") as LinkButton;
            LinkButton lblInner2 = e.Item.FindControl("lblInner2") as LinkButton;
            int Red = Convert.ToInt32(((HiddenField)e.Item.FindControl("HRed")).Value);
            int Green = Convert.ToInt32(((HiddenField)e.Item.FindControl("HGreen")).Value);
            int Yellow = Convert.ToInt32(((HiddenField)e.Item.FindControl("HYellow")).Value);

            TotalColor = Red + Green + Yellow;

            RedPer = Red * 100 / TotalColor;
            GreenPer = Green * 100 / TotalColor;
            YellowPer = 100 - (RedPer + GreenPer);

            if (RedPer != 0)
            {
                lblInner.Style.Add("background-color", "#ED2C12");
                if (RedPer == 100)
                    lblInner.Width = (RedPer * 7) + 5;
                else
                    lblInner.Width = RedPer * 7;
                lblInner.Text = RedPer + "%";
            }
            else
            {
                lblInner.Text = "";
            }

            if (GreenPer != 0)
            {
                lblInner1.Style.Add("background-color", "#61c419");
                if (GreenPer == 100)
                    lblInner1.Width = (GreenPer * 7) + 5;
                else
                    lblInner1.Width = GreenPer * 7;
                lblInner1.Text = GreenPer + "%";
            }
            else
            {
                lblInner1.Text = "";
            }

            if (YellowPer != 0)
            {
                lblInner2.Style.Add("background-color", "#FFA500");
                if (YellowPer == 100)
                    lblInner2.Width = (YellowPer * 7) + 5;
                else
                    lblInner2.Width = YellowPer * 7;
                lblInner2.Text = YellowPer + "%";
            }
            else
            {
                lblInner2.Text = "";
            }
        }
    }
    protected void GraphiD_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {

    }
    protected void lnkPerform_Click(object sender, EventArgs e)
    {
        CalFlag = 1;
        FetchRecord(Session["Key"].ToString());

    }
    protected void lnkMerchandise_Click(object sender, EventArgs e)
    {
        CalFlag = 2;
        FetchRecord(Session["Key"].ToString());

    }

    protected void GraphiD_ItemCommand(object source, GridCommandEventArgs e)
    {
        if (e.CommandName == "LblGreen")
        {
            string BuyerNAme = e.CommandArgument.ToString();

            GridDataItem dataItm = e.Item as GridDataItem;

            this.Page.GetType().InvokeMember("FindKeyNumber", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { BuyerNAme, "Green" });
        }
        if (e.CommandName == "LblOrange")
        {
            string BuyerNAme = e.CommandArgument.ToString();

            GridDataItem dataItm = e.Item as GridDataItem;

            this.Page.GetType().InvokeMember("FindKeyNumber", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { BuyerNAme, "Orange" });
        }
        if (e.CommandName == "LblRed")
        {
            string BuyerNAme = e.CommandArgument.ToString();

            GridDataItem dataItm = e.Item as GridDataItem;

            this.Page.GetType().InvokeMember("FindKeyNumber", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { BuyerNAme, "Red" });
        }
    }
}