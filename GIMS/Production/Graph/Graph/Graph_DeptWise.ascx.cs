using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class Production_Controls_Dept_Prod_Graph : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
        }
    }

    public void BindGrid(string FromDate, string Compcode)
    {
        try
        {
            ViewState["Compcode"] = Compcode;
            RadComboBox ddlPremises = (RadComboBox)this.Parent.FindControl("ddlPremises");
            TextBox txtDate = (TextBox)this.Parent.FindControl("txtDate");
            RadComboBox ddlDepart = (RadComboBox)this.Parent.FindControl("ddlDepart");
            lbl_DateDeptHead.Text = "Date : " + txtDate.Text + "    Permises : " + Compcode;

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "sp_SelectIE_ManpowerCosting '" + FromDate + "','" + FromDate + "','" + Compcode.Trim() + "'").Tables[0];
            if (dt.Rows.Count > 0)
            {
                DataList1.DataSource = dt;
                DataList1.DataBind();

                int max = Convert.ToInt32(dt.Compute("MAX(Qty)", ""));

                for (int i = 0; i < DataList1.Items.Count; i++)
                {
                    LinkButton lnkbtn_Qty = (LinkButton)DataList1.Items[i].FindControl("lnkbtn_Qty");
                    Label lbl_Qty = (Label)DataList1.Items[i].FindControl("lbl_Qty");

                    int per = (Convert.ToInt32(lbl_Qty.Text) * 100) / max;

                    int Height = (per * 300) / 100;

                    lnkbtn_Qty.Height = Height;
                    //lnkbtn_Qty.Width = 80;

                    if (i == DataList1.Items.Count - 1)
                    {
                        try
                        {
                            TableCell td_2 = (TableCell)DataList1.Items[i].FindControl("td_2");
                            td_2.Visible = false;
                        }
                        catch
                        {
                        }

                    }
                }
            }
        }
        catch
        {
        }
    }

    protected void LnkBack_Click(object sender, EventArgs e)
    {
        try
        {
            Session["Graph"] = null;
            this.Page.GetType().InvokeMember("BindGraph", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { "" });

        }
        catch
        {
        }
    }

    protected void lnkbtn_Qty_Click(object sender, EventArgs e)
    {
        try
        {
            TextBox txtDate = (TextBox)this.Parent.FindControl("txtDate");
            LinkButton lnkbtn_Qty = (LinkButton)sender;
            DataListItem dlItem = (DataListItem)lnkbtn_Qty.NamingContainer;
            Label lbl_Premises = (Label)dlItem.FindControl("lbl_Premises");
            string Dept = "";
            if (lbl_Premises.Text == "CUTTING")
                Dept = "3";
            if (lbl_Premises.Text == "SEWING")
                Dept = "5";
            if (lbl_Premises.Text == "EMBROUDERY")
                Dept = "94,166,196,200";
            if (lbl_Premises.Text == "FINISHING")
                Dept = "13";
            if (lbl_Premises.Text == "WASHING")
                Dept = "33";
            if (lbl_Premises.Text == "PACKING")
                Dept = "80";


            Session["Graph"] = "1";
            Session["PreviousValues"] = "Dept_Graph";
            if (Dept == "5")
                this.Page.GetType().InvokeMember("ShowGraph", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { ViewState["Compcode"].ToString() });
            else
            {
                //    string url = "ProductionWiseEntryPopup.aspx?Type=View&Department=" + Dept + "&Date=" + txtDate.Text + "&LineNO=&Hour=&Premises=" + ViewState["Compcode"].ToString() + "";
                //    string s = "window.open('" + url + "', 'popup_windowFasebL2aser', 'width=780,height=600,left=50,top=10,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');";
                //    Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
                this.Page.GetType().InvokeMember("HourwiseProduction", System.Reflection.BindingFlags.InvokeMethod, null, this.Page, new object[] { Dept, ViewState["Compcode"].ToString() });

            }

        }
        catch
        {
        }
    }
}