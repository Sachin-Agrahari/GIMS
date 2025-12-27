using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class TandAapproval_ShippedProductionSummary : System.Web.UI.Page
{
    string[] str_Key_Numbers;
    string str_MatType;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            str_Key_Numbers = Request.QueryString["KeyNumber"].ToString().Split(',');
            str_MatType = Request.QueryString["Type"].ToString();
            BindDataList();
        }
        //if (str_MatType == "F")
        //    title1.Text = "Fabric Status Report";
        //else
        //    title1.Text = "Accessory Status Report";
    }

    public void BindDataList()
    {
        try
        {
            DataTable dt = new DataTable();
            dt.Columns.AddRange(new DataColumn[1] { new DataColumn("Key", typeof(string)) });
            dt.Columns.AddRange(new DataColumn[1] { new DataColumn("Type", typeof(string)) });

            for (int i = 0; i < str_Key_Numbers.Length; i++)
            {
                if (str_Key_Numbers[i].ToString() != "")
                {
                    DataRow dr = null;

                    dr = dt.NewRow();
                    dr["Key"] = str_Key_Numbers[i].ToString();
                    dr["Type"] = str_MatType;

                    dt.Rows.Add(dr);
                }

            }
            DataList1.DataSource = dt;
            DataList1.DataBind();
        }
        catch
        {
        }
    }

    public void BindLeftOverInventory(UserControl UC, string Key_Number)
    {
        try
        {
            Type T = UC.GetType();
            MethodInfo mymethod = T.GetMethod("BindGrid");
            mymethod.Invoke(UC, new object[] { Key_Number, "0", "0", "0", "0", "0", "0", "0", "0" });
        }
        catch
        {
        }
    }

    public void BindLeftOverInventory_Acc(UserControl UC, string Key_Number)
    {
        try
        {
            Type T = UC.GetType();
            MethodInfo mymethod = T.GetMethod("BindGrid");
            mymethod.Invoke(UC, new object[] { Key_Number, "0", "0", "0", "0", "0" });



        }
        catch
        {
        }
    }

    protected void DataList1_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Label lbl_KeyNumber = (Label)e.Item.FindControl("lbl_KeyNumber");
            Label lbl_MatType = (Label)e.Item.FindControl("lbl_MatType");

            if (lbl_MatType.Text == "F")
            {
                UserControl PO_Status1 = (UserControl)e.Item.FindControl("PO_Status1");
                BindLeftOverInventory(PO_Status1, lbl_KeyNumber.Text);
                if (e.Item.ItemIndex > 0)
                {
                    ((ImageButton)PO_Status1.FindControl("ImageButton1")).Visible = false;
                }
                PO_Status1.Visible = true;
            }
            else
            {
                UserControl PO_Status_Accessory1 = (UserControl)e.Item.FindControl("PO_Status_Accessory1");
                BindLeftOverInventory_Acc(PO_Status_Accessory1, lbl_KeyNumber.Text);
                PO_Status_Accessory1.Visible = true;
                if (e.Item.ItemIndex > 0)
                {
                    ((ImageButton)PO_Status_Accessory1.FindControl("ImageButton1")).Visible = false;
                }
            }

        }

    }
}