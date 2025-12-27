using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShippedOrders_Graph_ShipmentComparision_Default : System.Web.UI.Page
{
    private static int Pre_Stage = 0;
    private static int Stage = 1;
    private static string PreFilter = "";
    private static string Mode = "";

    void Page_PreInit(Object sender, EventArgs e)
    {
        if (Request.QueryString["ChangeMasterPage"] != null)
        {
            if (Request.QueryString["ChangeMasterPage"].ToString() == "true")
                this.MasterPageFile = "~/Dashboard/MasterPage_Blank.master";
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                Stage = 1;
                txt_DateFrom.Text = DateTime.Now.AddMonths(-2).ToString("dd-MMM-yyyy");
                txt_DateTo.Text = DateTime.Now.AddMonths(-1).ToString("dd-MMM-yyyy");
                txt_DateFrom2.Text = DateTime.Now.AddMonths(-1).ToString("dd-MMM-yyyy");
                txt_DateTo2.Text = DateTime.Now.ToString("dd-MMM-yyyy");

                if (Request.QueryString["Stage"] != null)
                {
                    Stage = Convert.ToInt32(Request.QueryString["Stage"].ToString());
                }

                BindData();
            }
        }
        catch
        {
        }
    }

    public void BindData()
    {
        string Filter = "";
        if (ViewState["Filter"] != null)
            Filter = ViewState["Filter"].ToString().Trim();
        try
        {
            DataTable dt = new DataTable();
            string Bar1 = "";
            string Bar2 = "";

            if (Stage == 1)
            {
                string str = "sp_CompareOrderQtyGraph '" + txt_DateFrom.Text + "','" + txt_DateTo.Text + "','" + txt_DateFrom2.Text + "','" + txt_DateTo2.Text + "','" + 1 + "','',''," + (chkInProjected.Checked == true ? "1" : "0") + "";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

                Bar1 = "Quantity1";
                Bar2 = "Quantity2";
                lbl_Head.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold'>Permiseswise Shipment Comparison</span>";
                lbl_DateHead.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:small' >" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + "</span>";

                lbl_Bar1_Total.Text = "Quantity   <span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:x-small' >(" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + ")</span>";
                lbl_Bar2_Total.Text = "Quantity   <span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:x-small' >(" + txt_DateFrom2.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo2.Text + ")</span>";

                DataList1.Enabled = true;
                imbbtn_Back.Visible = false;
            }
            else if (Stage == 2)
            {
                string str = "sp_CompareOrderQtyGraph '" + txt_DateFrom.Text + "','" + txt_DateTo.Text + "','" + txt_DateFrom2.Text + "','" + txt_DateTo2.Text + "','" + 2 + "','" + Filter.Trim() + "',''," + (chkInProjected.Checked == true ? "1" : "0") + "";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

                Bar1 = "Quantity1";
                Bar2 = "Quantity2";
                lbl_Head.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold'>Buyerwise Shipment Comparison</span>";
                lbl_DateHead.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:small' >" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + "</span>";

                lbl_Bar1_Total.Text = "Quantity   <span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:x-small' >(" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + ")</span>";
                lbl_Bar2_Total.Text = "Quantity   <span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:x-small' >(" + txt_DateFrom2.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo2.Text + ")</span>";
                DataList1.Enabled = false;
                imbbtn_Back.Visible = true;
            }
            else if (Stage == 3)
            {
                string str = "sp_CompareOrderQtyGraph '" + txt_DateFrom.Text + "','" + txt_DateTo.Text + "','" + txt_DateFrom2.Text + "','" + txt_DateTo2.Text + "','" + 3 + "','" + Filter + "',''," + (chkInProjected.Checked == true ? "1" : "0") + "";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

                Bar1 = "Quantity1";
                Bar2 = "Quantity2";
                lbl_Head.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold'>Merchant Wise Shipment Comparison</span>";
                lbl_DateHead.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:small' >" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + "</span>";

                lbl_Bar1_Total.Text = "Quantity   <span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:x-small' >(" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + ")</span>";
                lbl_Bar2_Total.Text = "Quantity   <span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:x-small' >(" + txt_DateFrom2.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo2.Text + ")</span>";

                DataList1.Enabled = false;
                imbbtn_Back.Visible = true;
            }
            lbl_PageTitle.Text = "Shipment Comparison";
            dt.Columns[0].ColumnName = "BarAreaName";
            CreateGraph(dt, Bar1, Bar2);
        }
        catch
        {
        }
    }

    public void CreateGraph(DataTable dt, string Bar1, string Bar2)
    {
        try
        {
            if (dt.Rows.Count > 0)
            {
                DataList1.DataSource = dt;
                DataList1.DataBind();

                int max_Bar1 = Convert.ToInt32(dt.Compute("MAX(" + Bar1 + ")", ""));
                int max_Bar2 = Convert.ToInt32(dt.Compute("MAX(" + Bar2 + ")", ""));

                int max = 0;
                if (max_Bar1 >= max_Bar2)
                    max = max_Bar1;
                else
                    max = max_Bar2;

                int count = DataList1.Items.Count;
                for (int i = 0; i < count; i++)
                {
                    LinkButton lnkbtn_Bar1 = (LinkButton)DataList1.Items[i].FindControl("lnkbtn_Bar1");
                    Label lbl_Bar1 = (Label)DataList1.Items[i].FindControl("lbl_Bar1");

                    LinkButton lnkbtn_Bar2 = (LinkButton)DataList1.Items[i].FindControl("lnkbtn_Bar2");
                    Label lbl_Bar2 = (Label)DataList1.Items[i].FindControl("lbl_Bar2");

                    Label lbl_Per = (Label)DataList1.Items[i].FindControl("lbl_Per");
                    try
                    {
                        decimal per_Bar1 = (Convert.ToDecimal(lbl_Bar1.Text) * 100) / Convert.ToDecimal(max);
                        decimal per_Bar2 = System.Math.Abs((Convert.ToDecimal(lbl_Bar2.Text) * 100) / Convert.ToDecimal(max));

                        lnkbtn_Bar1.Height = (int)((per_Bar1 * 300) / 100);
                        lnkbtn_Bar2.Height = (int)(((per_Bar2 * 300) / 100));

                        decimal Bar2_Per = 0;
                        if (lbl_Bar1.Text != "0")
                            Bar2_Per = (Convert.ToDecimal(lbl_Bar2.Text) * 100) / Convert.ToDecimal(lbl_Bar1.Text);


                        lbl_Per.Text = "(" + Math.Round(Bar2_Per, 2).ToString() + " %)";
                    }
                    catch
                    {
                    }

                }

                decimal sum_Bar1 = Convert.ToDecimal(dt.Compute("SUM(" + Bar1 + ")", ""));
                decimal sum_Bar2 = Convert.ToDecimal(dt.Compute("SUM(" + Bar2 + ")", ""));

                decimal max_sum = 0;
                if (sum_Bar1 > sum_Bar2)
                    max_sum = sum_Bar1;
                else
                    max_sum = sum_Bar2;

                decimal per_SumCost = (sum_Bar1 * 100) / max_sum;
                decimal per_SumNet = (sum_Bar2 * 100) / max_sum;

                lbl_bottamBar1.Width = (int)((per_SumCost * 450) / 100);
                lbl_bottamBar2.Width = (int)((per_SumNet * 450) / 100);

                decimal Bar2_PerTotal = (sum_Bar2 * 100) / sum_Bar1;

                lbl_bottamBar1Value.Text = Math.Round(sum_Bar1, 2).ToString();
                lbl_bottamBar2Value.Text = Math.Round(sum_Bar2, 2).ToString() + " (" + Math.Round(Bar2_PerTotal, 2).ToString() + "%)";
            }
        }
        catch
        {
        }
    }

    protected void txt_DateFrom_TextChanged(object sender, EventArgs e)
    {
      //  BindData();
    }

    protected void txt_DateTo_TextChanged(object sender, EventArgs e)
    {
        //BindData();
    }

    protected void txt_DateFrom2_TextChanged(object sender, EventArgs e)
    {
        //BindData();
    }

    protected void txt_DateTo2_TextChanged(object sender, EventArgs e)
    {
        BindData();
    }

    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        BindData();
    }

    protected void imgbtn_Refress_Click(object sender, ImageClickEventArgs e)
    {
        BindData();
    }


    protected void lnkbtn_Bar1_Click(object sender, EventArgs e)
    {
        LinkButton lnkbtn_Bar1 = (LinkButton)sender;
        DataListItem gvRow = (DataListItem)lnkbtn_Bar1.NamingContainer;
        LinkButton lnkbtn_BarAreaName = (LinkButton)gvRow.FindControl("lnkbtn_BarAreaName");
        ViewState["Filter"] = lnkbtn_BarAreaName.Text;

        Pre_Stage = Stage;
        lbl_BarAreaName.Text = lnkbtn_BarAreaName.Text;
        if (Stage == 1)
        {
            ViewState["CompCode"] = lnkbtn_BarAreaName.Text;
            PreFilter = lnkbtn_BarAreaName.Text;
            Stage = 2;
        }
        else if (Stage == 2)
        {
            Stage = 3;
        }
        BindData();

    }

    protected void lnkbtn_Bar2_Click(object sender, EventArgs e)
    {
        LinkButton lnkbtn_Bar2 = (LinkButton)sender;
        DataListItem gvRow = (DataListItem)lnkbtn_Bar2.NamingContainer;
        LinkButton lnkbtn_BarAreaName = (LinkButton)gvRow.FindControl("lnkbtn_BarAreaName");
        ViewState["Filter"] = lnkbtn_BarAreaName.Text;

        Pre_Stage = Stage;
        lbl_BarAreaName.Text = lnkbtn_BarAreaName.Text;
        if (Stage == 1)
        {
            ViewState["CompCode"] = lnkbtn_BarAreaName.Text;
            PreFilter = lnkbtn_BarAreaName.Text;
            Stage = 2;
        }
        else if (Stage == 2)
        {
            Stage = 3;
        }
        BindData();

    }

    protected void lnkbtn_BarAreaName_Click(object sender, EventArgs e)
    {
        LinkButton lnkbtn_BarAreaName = (LinkButton)sender;
        ViewState["Filter"] = lnkbtn_BarAreaName.Text;
        Pre_Stage = Stage;
        lbl_BarAreaName.Text = lnkbtn_BarAreaName.Text;
        if (Stage == 1)
        {
            ViewState["CompCode"] = lnkbtn_BarAreaName.Text;
            PreFilter = lnkbtn_BarAreaName.Text;
            Stage = 2;
        }
        else if (Stage == 2)
        {
            Stage = 3;
        }
        BindData();
    }

    protected void imbbtn_Back_Click(object sender, ImageClickEventArgs e)
    {
        Stage = Pre_Stage;
        if (Stage == 2)
        {
            ViewState["Filter"] = PreFilter;
            Pre_Stage = 1;
            lbl_BarAreaName.Text = PreFilter;
        }
        else if (Stage == 1)
        {
            Pre_Stage = 0;
            lbl_BarAreaName.Text = "";
        }
        BindData();
    }

    protected void imgbtn_Home_Click(object sender, ImageClickEventArgs e)
    {
        Pre_Stage = 0;
        Stage = 1;
        PreFilter = "";
        BindData();
    }
}