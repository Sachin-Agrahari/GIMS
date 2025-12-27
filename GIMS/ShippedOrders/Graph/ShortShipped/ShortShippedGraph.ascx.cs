using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Microsoft.ApplicationBlocks.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using Telerik.Web.UI;

public partial class Production_Controls_Graph_ShortShippedGraph : System.Web.UI.UserControl
{
    private static int Pre_Stage = 0;
    private static int Stage = 1;
    private static int StageOther = 0;
    private static string PreFilter = "";
    private static string Mode = "";
    private static int GraphStyle = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            if (Request.QueryString["Mode"] != null)
            {
                Mode = Request.QueryString["Mode"].ToString();
            }

            if (!Page.IsPostBack)
            {
                ChkBoth.Checked = true;
                Pre_Stage = 0;
                Stage = 1;
                PreFilter = "";
                txt_DateFrom.Text = DateTime.Now.AddDays(-30).ToString("dd-MMM-yyyy");
                txt_DateTo.Text = DateTime.Now.ToString("dd-MMM-yyyy");
              
              //  if (Mode == "Shipment")
                //    imgbtn_Export.Visible = true;
               // else
                 //   imgbtn_Export.Visible = false;
                BindData(3);
            }
        }
        catch
        {
        }
    }

    public void BindData(int type)
    {
        if (ChkGreen.Checked == true)
            type = 2;
        if (ChkRed.Checked == true)
            type = 1;
        if (ChkBoth.Checked == true)
            type = 3;

        string Filter = "";
        if (ViewState["Filter"] != null)
            Filter = ViewState["Filter"].ToString().Trim();
        try
        {
            DataSet DS = new DataSet();
            DataTable dt = new DataTable();
            string Bar1 = "";
            string Bar2 = "";
            if (Mode == "Premises")
            {
                #region
                if (Stage == 1)
                {
                    #region Type 1 Proc
                    SqlParameter[] paramsToStore = new SqlParameter[5];

                    paramsToStore[0] = new SqlParameter("@FDate", SqlDbType.NVarChar);
                    paramsToStore[0].Size = 2000;
                    paramsToStore[0].Value = txt_DateFrom.Text;
                    paramsToStore[1] = new SqlParameter("@TDate", SqlDbType.NVarChar);
                    paramsToStore[1].Size = 2000;
                    paramsToStore[1].Value = txt_DateTo.Text;
                    paramsToStore[2] = new SqlParameter("@Type", SqlDbType.Int);
                    paramsToStore[2].Value = 8;
                    paramsToStore[3] = new SqlParameter("@Filter", SqlDbType.NVarChar);
                    paramsToStore[3].Size = 200;
                    paramsToStore[3].Value = "";
                    paramsToStore[4] = new SqlParameter("@Neg", SqlDbType.Int);
                    paramsToStore[4].Value = type;

                    DS = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "[SP_PremiseswiseGraphStatus]", paramsToStore);
                    dt = DS.Tables[0];
                    Bar1 = "OrderQty";
                    Bar2 = "ShippedQty";
                    lbl_Head.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold'>PermisesWies Sales Graph  </span>";
                    lbl_DateHead.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:small' >" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + "</span>";
                    lbl_AmountCurrency.Text = "<span Style='font-family: Calibri;font-size:small; font-weight: bold' >(In Cr.)</span>";
                    #endregion
                    GraphStyle = 0;
                }
                else if (Stage == 2)
                {
                    #region Type 2 & 4 Proc

                    if (StageOther == 0)
                    {
                        SqlParameter[] paramsToStore2 = new SqlParameter[5];
                        paramsToStore2[0] = new SqlParameter("@FDate", SqlDbType.NVarChar);
                        paramsToStore2[0].Size = 20;
                        paramsToStore2[0].Value = txt_DateFrom.Text;
                        paramsToStore2[1] = new SqlParameter("@TDate", SqlDbType.NVarChar);
                        paramsToStore2[1].Size = 20;
                        paramsToStore2[1].Value = txt_DateTo.Text;
                        paramsToStore2[2] = new SqlParameter("@Type", SqlDbType.NVarChar);
                        paramsToStore2[2].Size = 2;
                        paramsToStore2[2].Value = 9;
                        paramsToStore2[3] = new SqlParameter("@Filter", SqlDbType.NVarChar);
                        paramsToStore2[3].Size = 50;
                        paramsToStore2[3].Value = Filter;
                        paramsToStore2[4] = new SqlParameter("@Neg", SqlDbType.Int);
                        paramsToStore2[4].Value = type;

                        DS = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_PremiseswiseGraphStatus", paramsToStore2);
                        dt = DS.Tables[0];
                    }
                    else
                    {
                        SqlParameter[] paramsToStore2 = new SqlParameter[5];
                        paramsToStore2[0] = new SqlParameter("@FDate", SqlDbType.NVarChar);
                        paramsToStore2[0].Size = 20;
                        paramsToStore2[0].Value = txt_DateFrom.Text;
                        paramsToStore2[1] = new SqlParameter("@TDate", SqlDbType.NVarChar);
                        paramsToStore2[1].Size = 20;
                        paramsToStore2[1].Value = txt_DateTo.Text;
                        paramsToStore2[2] = new SqlParameter("@Type", SqlDbType.NVarChar);
                        paramsToStore2[2].Size = 2;
                        paramsToStore2[2].Value = 9;
                        paramsToStore2[3] = new SqlParameter("@Filter", SqlDbType.NVarChar);
                        paramsToStore2[3].Size = 50;
                        paramsToStore2[3].Value = Filter;
                        paramsToStore2[4] = new SqlParameter("@Neg", SqlDbType.Int);
                        paramsToStore2[4].Value = type;

                        DS = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_PremiseswiseGraphStatus", paramsToStore2);
                        dt = DS.Tables[0];

                    }


                    Bar1 = "OrderQty";
                    Bar2 = "ShippedQty";
                    lbl_Head.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold'>BuyerWise Sales Graph  </span>";
                    lbl_DateHead.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:small' >" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + "</span>";
                    lbl_AmountCurrency.Text = "<span Style='font-family: Calibri;font-size:small; font-weight: bold' >(In Lac.)</span>";
                    ////StageOther = 0;
                    #endregion
                    GraphStyle = 1;
                }
                else if (Stage == 3)
                {
                    #region Type 3 Proc
                    SqlParameter[] paramsToStore = new SqlParameter[5];

                    paramsToStore[0] = new SqlParameter("@FDate", SqlDbType.NVarChar);
                    paramsToStore[0].Size = 2000;
                    paramsToStore[0].Value = txt_DateFrom.Text;
                    paramsToStore[1] = new SqlParameter("@TDate", SqlDbType.NVarChar);
                    paramsToStore[1].Size = 2000;
                    paramsToStore[1].Value = txt_DateTo.Text;
                    paramsToStore[2] = new SqlParameter("@Type", SqlDbType.Int);
                    paramsToStore[2].Value = 10;
                    paramsToStore[3] = new SqlParameter("@Filter", SqlDbType.NVarChar);
                    paramsToStore[3].Size = 200;
                    paramsToStore[3].Value = Filter;
                    paramsToStore[4] = new SqlParameter("@Neg", SqlDbType.Int);
                    paramsToStore[4].Value = type;

                    DS = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_PremiseswiseGraphStatus", paramsToStore);
                    dt = DS.Tables[0];


                    Bar1 = "OrderQty";
                    Bar2 = "ShippedQty";
                    lbl_Head.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold'>StyleWise Sales Graph  </span>";
                    lbl_DateHead.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:small' >" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + "</span>";
                    lbl_AmountCurrency.Text = "<span Style='font-family: Calibri;font-size:small; font-weight: bold' >(In Lac.)</span>";
                    #endregion
                    GraphStyle = 1;
                }
                lbl_Bar1_Total.Text = "OrderQty";
                lbl_Bar2_Total.Text = "ShippedQty";
                lbl_PageTitle.Text = "Sales Graph";
                #endregion
            }
            else if (Mode == "Buyer")
            {
                #region
                if (Stage == 1)
                {
                    #region Type 5 Proc
                    SqlParameter[] paramsToStore = new SqlParameter[5];

                    paramsToStore[0] = new SqlParameter("@FDate", SqlDbType.NVarChar);
                    paramsToStore[0].Size = 2000;
                    paramsToStore[0].Value = txt_DateFrom.Text;
                    paramsToStore[1] = new SqlParameter("@TDate", SqlDbType.NVarChar);
                    paramsToStore[1].Size = 2000;
                    paramsToStore[1].Value = txt_DateTo.Text;
                    paramsToStore[2] = new SqlParameter("@Type", SqlDbType.Int);
                    paramsToStore[2].Value = 9;
                    paramsToStore[3] = new SqlParameter("@Filter", SqlDbType.NVarChar);
                    paramsToStore[3].Size = 200;
                    paramsToStore[3].Value = "";
                    paramsToStore[4] = new SqlParameter("@Neg", SqlDbType.Int);
                    paramsToStore[4].Value = type;

                    DS = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_PremiseswiseGraphStatus", paramsToStore);
                    dt = DS.Tables[0];
                    Bar1 = "OrderQty";
                    Bar2 = "ShippedQty";
                    lbl_Head.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold'>BuyerWies Sales Graph  </span>";
                    lbl_DateHead.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:small' >" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + "</span>";
                    lbl_AmountCurrency.Text = "<span Style='font-family: Calibri;font-size:small; font-weight: bold' >(In Lac.)</span>";
                    #endregion
                }
                else if (Stage == 2)
                {
                    #region Type 3 Proc

                    SqlParameter[] paramsToStore = new SqlParameter[5];

                    paramsToStore[0] = new SqlParameter("@FDate", SqlDbType.NVarChar);
                    paramsToStore[0].Size = 2000;
                    paramsToStore[0].Value = txt_DateFrom.Text;
                    paramsToStore[1] = new SqlParameter("@TDate", SqlDbType.NVarChar);
                    paramsToStore[1].Size = 2000;
                    paramsToStore[1].Value = txt_DateTo.Text;
                    paramsToStore[2] = new SqlParameter("@Type", SqlDbType.Int);
                    paramsToStore[2].Value = 10;
                    paramsToStore[3] = new SqlParameter("@Filter", SqlDbType.NVarChar);
                    paramsToStore[3].Size = 200;
                    paramsToStore[3].Value = Filter;
                    paramsToStore[4] = new SqlParameter("@Neg", SqlDbType.Int);
                    paramsToStore[4].Value = type;

                    DS = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_PremiseswiseGraphStatus", paramsToStore);
                    dt = DS.Tables[0];

                    Bar1 = "OrderQty";
                    Bar2 = "ShippedQty";
                    lbl_Head.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold'>StyleWise Sales Graph  </span>";
                    lbl_DateHead.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:small' >" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + "</span>";
                    lbl_AmountCurrency.Text = "<span Style='font-family: Calibri;font-size:small; font-weight: bold' >(In Lac.)</span>";
                    #endregion
                }

                lbl_Bar1_Total.Text = "Order Qty";
                lbl_Bar2_Total.Text = "Shipped Qty";
                lbl_PageTitle.Text = "Sales Graph";
                #endregion
            }
            else if (Mode == "PD")
            {
                #region
                if (Stage == 1)
                {
                    #region Type 6 Proc
                    SqlParameter[] paramsToStore = new SqlParameter[5];

                    paramsToStore[0] = new SqlParameter("@FDate", SqlDbType.NVarChar);
                    paramsToStore[0].Size = 2000;
                    paramsToStore[0].Value = txt_DateFrom.Text;
                    paramsToStore[1] = new SqlParameter("@TDate", SqlDbType.NVarChar);
                    paramsToStore[1].Size = 2000;
                    paramsToStore[1].Value = txt_DateTo.Text;
                    paramsToStore[2] = new SqlParameter("@Type", SqlDbType.Int);
                    paramsToStore[2].Value = 11;
                    paramsToStore[3] = new SqlParameter("@Filter", SqlDbType.NVarChar);
                    paramsToStore[3].Size = 200;
                    paramsToStore[3].Value = "";
                    paramsToStore[4] = new SqlParameter("@Neg", SqlDbType.Int);
                    paramsToStore[4].Value = type;

                    DS = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_PremiseswiseGraphStatus", paramsToStore);
                    dt = DS.Tables[0];
                    Bar1 = "OrderQty";
                    Bar2 = "ShippedQty";
                    lbl_Head.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold'>PD MerchantWise Sales Graph  </span>";
                    lbl_DateHead.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:small' >" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + "</span>";
                    lbl_AmountCurrency.Text = "<span Style='font-family: Calibri;font-size:small; font-weight: bold' >(In Lac.)</span>";
                    #endregion
                }
                else if (Stage == 2)
                {
                    #region Type 7 Proc
                    SqlParameter[] paramsToStore = new SqlParameter[5];

                    paramsToStore[0] = new SqlParameter("@FDate", SqlDbType.NVarChar);
                    paramsToStore[0].Size = 2000;
                    paramsToStore[0].Value = txt_DateFrom.Text;
                    paramsToStore[1] = new SqlParameter("@TDate", SqlDbType.NVarChar);
                    paramsToStore[1].Size = 2000;
                    paramsToStore[1].Value = txt_DateTo.Text;
                    paramsToStore[2] = new SqlParameter("@Type", SqlDbType.Int);
                    paramsToStore[2].Value = 12;
                    paramsToStore[3] = new SqlParameter("@Filter", SqlDbType.NVarChar);
                    paramsToStore[3].Size = 200;
                    paramsToStore[3].Value = Filter;
                    paramsToStore[4] = new SqlParameter("@Neg", SqlDbType.Int);
                    paramsToStore[4].Value = type;

                    DS = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_PremiseswiseGraphStatus", paramsToStore);
                    dt = DS.Tables[0];
                    Bar1 = "OrderQty";
                    Bar2 = "ShippedQty";
                    lbl_Head.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold'>StyleWise Sales Graph  </span>";
                    lbl_DateHead.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:small' >" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + "</span>";
                    lbl_AmountCurrency.Text = "<span Style='font-family: Calibri;font-size:small; font-weight: bold' >(In Lac.)</span>";
                    #endregion
                }

                lbl_Bar1_Total.Text = "OrderQty";
                lbl_Bar2_Total.Text = "ShippedQty";
                lbl_PageTitle.Text = "Sales Graph";
                #endregion
            }
            else if (Mode == "Shipment")
            {
                #region
                if (Stage == 1)
                {
                    #region Type 1 Proc
                    SqlParameter[] paramsToStore = new SqlParameter[4];

                    paramsToStore[0] = new SqlParameter("@FDate", SqlDbType.NVarChar);
                    paramsToStore[0].Size = 200;
                    paramsToStore[0].Value = txt_DateFrom.Text;
                    paramsToStore[1] = new SqlParameter("@TDate", SqlDbType.NVarChar);
                    paramsToStore[1].Size = 200;
                    paramsToStore[1].Value = txt_DateTo.Text;
                    paramsToStore[2] = new SqlParameter("@compcode", SqlDbType.NVarChar);
                    paramsToStore[2].Size = 200;
                    paramsToStore[2].Value = "";
                    paramsToStore[3] = new SqlParameter("@Buyer", SqlDbType.NVarChar);
                    paramsToStore[3].Size = 200;
                    paramsToStore[3].Value = "";

                    DS = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_ShippedSummary", paramsToStore);
                    dt = DS.Tables[0];
                    dt.Columns[1].ColumnName = "OrderQty";
                    dt.Columns[2].ColumnName = "ShippedQty";
                    Bar1 = "OrderQty";
                    Bar2 = "ShippedQty";
                    lbl_Head.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold'>PermisesWies Shipment Analysis  </span>";
                    lbl_DateHead.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:small' >" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + "</span>";
                    lbl_AmountCurrency.Text = "<span Style='font-family: Calibri;font-size:small; font-weight: bold' >(In Cr.)</span>";
                    #endregion
                    GraphStyle = 0;
                }
                else if (Stage == 2)
                {
                    #region Type 2
                    string str = "Sp_ShippedSummary '" + txt_DateFrom.Text + "','" + txt_DateTo.Text + "','" + Filter + "',''";

                    DataTable dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                    dt = dtt.Copy();
                    dt.Columns[1].ColumnName = "Cost";
                    dt.Columns[2].ColumnName = "Net";


                    Bar1 = "Cost";
                    Bar2 = "Net";
                    lbl_Head.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold'>BuyerWise Shipment Analysis  </span>";
                    lbl_DateHead.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:small' >" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + "</span>";
                    lbl_AmountCurrency.Text = "<span Style='font-family: Calibri;font-size:small; font-weight: bold' >(In Lac.)</span>";
                    ////StageOther = 0;
                    #endregion
                    GraphStyle = 1;
                }
                else if (Stage == 3)
                {
                    #region Type 3 Proc

                    string str = "";// "Sp_ShippedSummary '" + txt_DateFrom.Text + "','" + txt_DateTo.Text + "','" + ViewState["CompCode"].ToString() + "','" + Filter + "'";

                    str += " Select Style.STYLENO ,  sum(case when PlanDt.Shipped_Date > PlanDt.Delv_DT then 1 else 0 end) [Delay]";
                    str += "  , sum(case when PlanDt.Shipped_Date  <= PlanDt.Delv_DT then 1 else 0 end) [OnTime]";
                    str += "   from Export_ORder inner Join ";
                    str += "  (Select Key_NUmber,EDP_NUMBER,max(FIRST_DELIVERY_DATE) Delv_DT,max(Shipped_Date) Shipped_Date from STYLE_SIZE_DELIVERY where (STATUS = 'Short Shipped' OR STATUS = 'Shipped') ";
                    str += "  Group BY KEy_NUmber,EDP_NUMBER) PlanDt";
                    str += "  on Export_ORder.KEY_NUMBER = PlanDt.KEY_NUMBER inner Join PTY_MT on PTY_MT.Id = Export_ORder.BUYER_NAME";
                    str += "  inner Join Style on Style.ID = Export_ORder.Style  where PlanDt.Delv_DT Between '" + txt_DateFrom.Text + "' and '" + txt_DateTo.Text + "' and Export_ORder.CompCode = '" + ViewState["CompCode"].ToString() + "' and PTY_MT.Alias  = '" + Filter + "'  Group By ";
                    str += "  Export_ORder.CompCode,PTY_MT.Alias ,Style.STYLENO";


                    DataTable dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                    dt = dtt.Copy();
                    dt.Columns[1].ColumnName = "Cost";
                    dt.Columns[2].ColumnName = "Net";

                    Bar1 = "Cost";
                    Bar2 = "Net";
                    lbl_Head.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold'>StyleWise Shipment Analysis  </span>";
                    lbl_DateHead.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:small' >" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + "</span>";
                    lbl_AmountCurrency.Text = "<span Style='font-family: Calibri;font-size:small; font-weight: bold' >(In Lac.)</span>";
                    #endregion
                    GraphStyle = 1;
                }

                lbl_Bar1_Total.Text = "Delayed";
                lbl_Bar2_Total.Text = "On Time";
                lbl_PageTitle.Text = "Shipment Analysis";
                lbl_AmountCurrency.Visible = false;
                #endregion
            }
            ///************************************
            else if (Mode == "ShortShipped")
            {
                #region
                if (Stage == 1)
                {
                    #region Type 5 Proc
                    SqlParameter[] paramsToStore = new SqlParameter[5];

                    paramsToStore[0] = new SqlParameter("@FDate", SqlDbType.NVarChar);
                    paramsToStore[0].Size = 2000;
                    paramsToStore[0].Value = txt_DateFrom.Text;
                    paramsToStore[1] = new SqlParameter("@TDate", SqlDbType.NVarChar);
                    paramsToStore[1].Size = 2000;
                    paramsToStore[1].Value = txt_DateTo.Text;
                    paramsToStore[2] = new SqlParameter("@Type", SqlDbType.Int);
                    paramsToStore[2].Value = 8;
                    paramsToStore[3] = new SqlParameter("@Filter", SqlDbType.NVarChar);
                    paramsToStore[3].Size = 200;
                    paramsToStore[3].Value = "";
                    paramsToStore[4] = new SqlParameter("@Neg", SqlDbType.Int);
                    paramsToStore[4].Value = type;

                    DS = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_PremiseswiseGraphStatus", paramsToStore);

                    dt = DS.Tables[0];

                    Bar1 = "Cost";
                    Bar2 = "Net";
                    lbl_Head.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold'>BuyerWies Sales Graph  </span>";
                    lbl_DateHead.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:small' >" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + "</span>";
                    lbl_AmountCurrency.Text = "<span Style='font-family: Calibri;font-size:small; font-weight: bold' >(In Lac.)</span>";
                    #endregion
                }
                else if (Stage == 2)
                {
                    #region Type 3 Proc

                    SqlParameter[] paramsToStore = new SqlParameter[5];

                    paramsToStore[0] = new SqlParameter("@FDate", SqlDbType.NVarChar);
                    paramsToStore[0].Size = 2000;
                    paramsToStore[0].Value = txt_DateFrom.Text;
                    paramsToStore[1] = new SqlParameter("@TDate", SqlDbType.NVarChar);
                    paramsToStore[1].Size = 2000;
                    paramsToStore[1].Value = txt_DateTo.Text;
                    paramsToStore[2] = new SqlParameter("@Type", SqlDbType.Int);
                    paramsToStore[2].Value = 8;
                    paramsToStore[3] = new SqlParameter("@Filter", SqlDbType.NVarChar);
                    paramsToStore[3].Size = 200;
                    paramsToStore[3].Value = Filter;
                    paramsToStore[4] = new SqlParameter("@Neg", SqlDbType.Int);
                    paramsToStore[4].Value = type;

                    DS = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_PremiseswiseGraphStatus", paramsToStore);
                    dt = DS.Tables[0];

                    Bar1 = "Cost";
                    Bar2 = "Net";
                    lbl_Head.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold'>StyleWise Sales Graph  </span>";
                    lbl_DateHead.Text = "<span Style='font-family: Calibri; text-align: left; font-weight: bold;font-size:small' >" + txt_DateFrom.Text + "&nbsp;&nbsp;To &nbsp;&nbsp;" + txt_DateTo.Text + "</span>";
                    lbl_AmountCurrency.Text = "<span Style='font-family: Calibri;font-size:small; font-weight: bold' >(In Lac.)</span>";
                    #endregion
                }

                lbl_Bar1_Total.Text = "Cost";
                lbl_Bar2_Total.Text = "Net";
                lbl_PageTitle.Text = "Sales Graph";
                #endregion
            }

            ///********************************


            ViewState["tempdt"] = DS.Tables[1]; ;
            

            dt.Columns[0].ColumnName = "BarAreaName";
            //if (type == 1)
            //{
            //    DataView Dv = dt.DefaultView;
            //    Dv.RowFilter = " Net >= 0";
            //    CreateGraph(Dv.ToTable(), Bar1, Bar2);
            //}
            //else if (type == 2)
            //{
            //    DataView Dv = dt.DefaultView;
            //    Dv.RowFilter = " Net < 0";
            //    CreateGraph(dt, Bar1, Bar2);
            //}
            //else
            //{
            CreateGraph(dt, Bar1, Bar2);
            //}



            if (Pre_Stage == 0)
            {
                imbbtn_Back.Visible = false;
                lbl_BarAreaName.Visible = false;
            }
            else
            {
                imbbtn_Back.Visible = true;
                lbl_BarAreaName.Visible = true;
                lbl_BarAreaName.Text = Filter;
            }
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
                int max_Bar2 = 0;
                if (Convert.ToInt32(dt.Compute("MAX(" + Bar2 + ")", "")) >= System.Math.Abs(Convert.ToInt32(dt.Compute("MIN(" + Bar2 + ")", ""))))
                    max_Bar2 = Convert.ToInt32(dt.Compute("MAX(" + Bar2 + ")", ""));
                else
                    max_Bar2 = System.Math.Abs(Convert.ToInt32(dt.Compute("MIN(" + Bar2 + ")", "")));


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

                    LinkButton lnkbtn_Bar2_2nd = (LinkButton)DataList1.Items[i].FindControl("lnkbtn_Bar2_2nd");
                    Label lbl_Bar2_2nd = (Label)DataList1.Items[i].FindControl("lbl_Bar2_2nd");
                    Label lbl_Per = (Label)DataList1.Items[i].FindControl("lbl_Per");
                    try
                    {
                        if ((Stage == 2 && Mode == "Premises") || (Stage == 3 && Mode == "Premises") || (Stage == 2 && Mode == "Shipment") || (Stage == 3 && Mode == "Shipment") || (Stage == 1 && Mode == "Buyer") || (Stage == 1 && Mode == "PD") || (Stage == 2 && Mode == "Buyer") || (Stage == 2 && Mode == "PD"))
                        {
                            decimal per_Bar1 = (Convert.ToDecimal(lbl_Bar1.Text) * 100) / Convert.ToDecimal(max);
                            decimal per_Bar2 = System.Math.Abs((Convert.ToDecimal(lbl_Bar2.Text) * 100) / Convert.ToDecimal(max));

                            lnkbtn_Bar1.Height = (int)((per_Bar1 * 200) / 100);
                            lnkbtn_Bar2_2nd.Height = (int)(((per_Bar2 * 200) / 100));

                            decimal Bar2_Per = 0;
                            if (lbl_Bar1.Text != "0")
                                Bar2_Per = (Convert.ToDecimal(lbl_Bar2.Text) * 100) / Convert.ToDecimal(lbl_Bar1.Text);


                            lbl_Per.Text = "(" + Math.Round(Bar2_Per, 2).ToString() + " %)";

                            if (Convert.ToDecimal(lbl_Bar2.Text) < 0)
                            {
                                lnkbtn_Bar2_2nd.BackColor = System.Drawing.Color.Red;
                                lnkbtn_Bar2_2nd.BorderColor = System.Drawing.Color.Red;
                                lbl_Bar2_2nd.ForeColor = System.Drawing.Color.Red;
                                lbl_Per.ForeColor = System.Drawing.Color.Red;
                            }
                            else
                            {
                                lnkbtn_Bar2_2nd.BackColor = System.Drawing.Color.Green;
                                lnkbtn_Bar2_2nd.BorderColor = System.Drawing.Color.Green;
                                lbl_Bar2_2nd.ForeColor = System.Drawing.Color.Green;
                                lbl_Per.ForeColor = System.Drawing.Color.Green;
                            }
                            lbl_Bar1.ForeColor = System.Drawing.Color.DarkOrange;

                            lnkbtn_Bar2.Visible = false;
                            lbl_Bar2.Visible = false;


                        }
                        else
                        {
                            decimal per_Bar1 = (Convert.ToDecimal(lbl_Bar1.Text) * 100) / Convert.ToDecimal(max);
                            decimal per_Bar2 = System.Math.Abs((Convert.ToDecimal(lbl_Bar2.Text) * 100) / Convert.ToDecimal(max));

                            lnkbtn_Bar1.Height = (int)((per_Bar1 * 300) / 100);
                            lnkbtn_Bar2.Height = (int)(((per_Bar2 * 300) / 100));

                            decimal Bar2_Per = 0;
                            if (lbl_Bar1.Text != "0")
                                Bar2_Per = (Convert.ToDecimal(lbl_Bar2.Text) * 100) / Convert.ToDecimal(lbl_Bar1.Text);


                            lbl_Per.Text = "(" + Math.Round(Bar2_Per, 2).ToString() + " %)";

                            if (Convert.ToDecimal(lbl_Bar2.Text) < 0)
                            {
                                lnkbtn_Bar2.BackColor = System.Drawing.Color.Red;
                                //lbl_Bar2.Text = System.Math.Abs(Convert.ToDecimal(lbl_Bar2.Text)).ToString();
                            }
                            else
                            {
                                lnkbtn_Bar2.BackColor = System.Drawing.Color.Green;
                            }

                            lnkbtn_Bar2_2nd.Visible = false;
                            lbl_Bar2_2nd.Visible = false;
                        }
                    }
                    catch
                    {
                    }

                    try
                    {
                        LinkButton lnkbtn_BarAreaName = (LinkButton)DataList1.Items[i].FindControl("lnkbtn_BarAreaName");
                        if (lnkbtn_BarAreaName.Text.Length > 12)
                            lnkbtn_BarAreaName.Font.Size = 8;
                        else if (lnkbtn_BarAreaName.Text.Length > 20)
                            lnkbtn_BarAreaName.Font.Size = 5;

                        if ((Stage == 2 && Mode == "Premises") || (Stage == 3 && Mode == "Premises") || (Stage == 2 && Mode == "Shipment") || (Stage == 3 && Mode == "Shipment") || (Stage == 1 && Mode == "Buyer") || (Stage == 1 && Mode == "PD") || (Stage == 2 && Mode == "Buyer") || (Stage == 2 && Mode == "PD"))
                        {
                            lnkbtn_BarAreaName.Font.Size = 10;
                            DataList1.Width = count * 50;
                        }
                        else
                        {
                            DataList1.Width = count * 100;
                        }

                        if ((Stage == 2 && Mode == "Premises") || (Stage == 3 && Mode == "Premises") || (Stage == 2 && Mode == "Shipment") || (Stage == 3 && Mode == "Shipment") || (Stage == 1 && Mode == "Buyer") || (Stage == 1 && Mode == "PD"))
                        {
                            TableRow tr_4 = DataList1.Items[i].FindControl("tr_4") as TableRow;
                            tr_4.Height = 60;
                        }
                        else
                        {
                            TableRow tr_4 = DataList1.Items[i].FindControl("tr_4") as TableRow;
                            tr_4.Height = 20;
                        }
                    }
                    catch
                    {
                    }

                    if (Mode == "Shipment")
                    {
                        decimal totalVal = 0, a = 0, b = 0;
                        if (Stage == 1)
                        {
                            totalVal = Convert.ToDecimal(lbl_Bar1.Text) + Convert.ToDecimal(lbl_Bar2.Text);
                            a = (Convert.ToDecimal(lbl_Bar1.Text) * 100) / totalVal;
                            b = (Convert.ToDecimal(lbl_Bar2.Text) * 100) / totalVal;
                            lbl_Bar2.Text = lbl_Bar2.Text + "(" + Math.Round(b, 1).ToString() + " %)";
                        }
                        else
                        {
                            totalVal = Convert.ToDecimal(lbl_Bar1.Text) + Convert.ToDecimal(lbl_Bar2_2nd.Text);
                            a = (Convert.ToDecimal(lbl_Bar1.Text) * 100) / totalVal;
                            b = (Convert.ToDecimal(lbl_Bar2_2nd.Text) * 100) / totalVal;
                            lbl_Bar2_2nd.Text = lbl_Bar2_2nd.Text + "(" + Math.Round(b, 1).ToString() + " %)";

                        }
                        lbl_Bar1.Text = lbl_Bar1.Text + "(" + Math.Round(a, 1).ToString() + " %)";

                        lbl_Per.Visible = false;
                    }


                }

                decimal sum_Bar1 = Convert.ToDecimal(dt.Compute("SUM(" + Bar1 + ")", ""));
                decimal sum_Bar2 = Convert.ToDecimal(dt.Compute("SUM(" + Bar2 + ")", ""));
                if (Convert.ToDecimal(dt.Compute("SUM(" + Bar2 + ")", "")) <= 0)
                {
                    sum_Bar2 = System.Math.Abs(Convert.ToDecimal(dt.Compute("SUM(" + Bar2 + ")", "")));
                    lbl_bottamBar2.BackColor = System.Drawing.Color.Red;
                }
                else
                {
                    lbl_bottamBar2.BackColor = System.Drawing.Color.Green;
                }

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


                if (Mode == "Shipment")
                {
                    decimal totalVal = sum_Bar1 + sum_Bar2;
                    decimal a = (sum_Bar1 * 100) / totalVal;
                    decimal b = (sum_Bar2 * 100) / totalVal;
                    lbl_bottamBar1Value.Text = Math.Round(sum_Bar1, 2).ToString() + " (" + Math.Round(a, 2).ToString() + "%)";
                    lbl_bottamBar2Value.Text = Math.Round(sum_Bar2, 2).ToString() + " (" + Math.Round(b, 2).ToString() + "%)";
                }
                else
                {
                    lbl_bottamBar1Value.Text = Math.Round(sum_Bar1, 2).ToString();
                    lbl_bottamBar2Value.Text = Math.Round(sum_Bar2, 2).ToString() + " (" + Math.Round(Bar2_PerTotal, 2).ToString() + "%)";

                }
            }
        }
        catch
        {
        }
    }

    protected void txt_DateFrom_TextChanged(object sender, EventArgs e)
    {
        BindData(3);
    }

    protected void txt_DateTo_TextChanged(object sender, EventArgs e)
    {
        BindData(3);
    }

    protected void imgbtn_Refress_Click(object sender, ImageClickEventArgs e)
    {
        BindData(3);
    }

    protected void lnkbtn_Bar1_Click(object sender, EventArgs e)
    {
        LinkButton lnkbtn_Bar1 = (LinkButton)sender;
        DataListItem gvRow = (DataListItem)lnkbtn_Bar1.NamingContainer;
        LinkButton lnkbtn_BarAreaName = (LinkButton)gvRow.FindControl("lnkbtn_BarAreaName");


        if (Stage == 1)
            ViewState["CompCode"] = lnkbtn_BarAreaName.Text;

        if ((Stage == 3 && Mode == "Premises") || (Stage == 2 && Mode == "Buyer") || (Stage == 2 && Mode == "PD"))
        {
            string str = string.Empty;
            string KeyFinder = string.Empty;
            if ((Stage == 2 && Mode == "PD"))
            {
                str = "SELECT SUBSTRING((SELECT ',' + CAST(KEY_NUMBER AS VARCHAR) FROM Export_Order where style=(Select top(1) id from Style where STYLENO='" + lnkbtn_BarAreaName.Text.Trim() + "' AND MERCHANDISER=(select id from USER_RIGHT where [User]='" + lbl_BarAreaName.Text.Trim() + "'))";
                str += "AND KEY_NUMBER not like 'SO%' AND KEY_NUMBER not like 'JO%' FOR XML PATH('')), 2,10000) AS P";
            }
            else
            {
                str = "SELECT SUBSTRING((SELECT ',' + CAST(KEY_NUMBER AS VARCHAR) FROM Export_Order where style=(Select top(1) id from Style where STYLENO='" + lnkbtn_BarAreaName.Text.Trim() + "' AND Buyer=(select id from PTY_MT where Alias='" + lbl_BarAreaName.Text.Trim() + "'))";
                str += "AND KEY_NUMBER not like 'SO%' AND KEY_NUMBER not like 'JO%' FOR XML PATH('')), 2,10000) AS P";
              
            }
            KeyFinder = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            string url = "/TandAapproval/StyleCostPrint.aspx?HeadData=1&Key=" + KeyFinder + "&KeyVisibility=1";
            string s = "window.open('" + url + "', 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop up", s, true);
        }
        else if ((Stage == 3 && Mode == "Shipment"))
        {
            ViewState["Filter"] = lnkbtn_BarAreaName.Text;
            BindShipedDetails(lnkbtn_BarAreaName.Text.Trim(), lbl_BarAreaName.Text);
            ModalPopupExtender1.Show();
        }
        else
        {
            ViewState["Filter"] = lnkbtn_BarAreaName.Text;
            Pre_Stage = Stage;
            if (Stage == 1)
            {
                PreFilter = lnkbtn_BarAreaName.Text;
                Stage = 2;
            }
            else if (Stage == 2 && lnkbtn_BarAreaName.Text == "Others")
            {
                Stage = 2;
                StageOther = 1;
                ViewState["Filter"] = lbl_BarAreaName.Text;
            }
            else
            {
                Stage = 3;
            }
            BindData(3);
        }

    }

    protected void lnkbtn_Bar2_Click(object sender, EventArgs e)
    {
        LinkButton lnkbtn_Bar2 = (LinkButton)sender;
        DataListItem gvRow = (DataListItem)lnkbtn_Bar2.NamingContainer;
        LinkButton lnkbtn_BarAreaName = (LinkButton)gvRow.FindControl("lnkbtn_BarAreaName");
        ViewState["Filter"] = lnkbtn_BarAreaName.Text;

        if (Stage == 1)
            ViewState["CompCode"] = lnkbtn_BarAreaName.Text;

        if ((Stage == 3 && Mode == "Premises") || (Stage == 2 && Mode == "Buyer") || (Stage == 2 && Mode == "PD"))
        {
            string str = string.Empty;
            string KeyFinder = string.Empty;
            if ((Stage == 2 && Mode == "PD"))
            {
                str = "SELECT SUBSTRING((SELECT ',' + CAST(KEY_NUMBER AS VARCHAR) FROM Export_Order where style=(Select top(1) id from Style where STYLENO='" + lnkbtn_BarAreaName.Text.Trim() + "' AND MERCHANDISER=(select id from USER_RIGHT where [User]='" + lbl_BarAreaName.Text.Trim() + "'))";
                str += "AND KEY_NUMBER not like 'SO%' AND KEY_NUMBER not like 'JO%' FOR XML PATH('')), 2,10000) AS P";
            }
            else
            {
                str = "SELECT SUBSTRING((SELECT ',' + CAST(KEY_NUMBER AS VARCHAR) FROM Export_Order where style=(Select top(1) id from Style where STYLENO='" + lnkbtn_BarAreaName.Text.Trim() + "' AND Buyer=(select id from PTY_MT where Alias='" + lbl_BarAreaName.Text.Trim() + "'))";
                str += "AND KEY_NUMBER not like 'SO%' AND KEY_NUMBER not like 'JO%' FOR XML PATH('')), 2,10000) AS P";
              
            }
            KeyFinder = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            string url = "/TandAapproval/StyleCostPrint.aspx?HeadData=1&Key=" + KeyFinder + "&KeyVisibility=1";
            string s = "window.open('" + url + "', 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop up", s, true);
        }
        else if ((Stage == 3 && Mode == "Shipment"))
        {
            BindShipedDetails(lnkbtn_BarAreaName.Text.Trim(), lbl_BarAreaName.Text);
            ModalPopupExtender1.Show();
        }
        else
        {
            Pre_Stage = Stage;
            if (Stage == 1)
            {
                PreFilter = lnkbtn_BarAreaName.Text;
                Stage = 2;
            }
            else if (Stage == 2 && lnkbtn_BarAreaName.Text == "Others")
            {
                Stage = 2;
                StageOther = 1;
                ViewState["Filter"] = lbl_BarAreaName.Text;
            }
            else
            {
                Stage = 3;
            }
            BindData(3);
        }
    }

    protected void lnkbtn_Bar2_2nd_Click(object sender, EventArgs e)
    {
        LinkButton lnkbtn_Bar2_2nd = (LinkButton)sender;
        DataListItem gvRow = (DataListItem)lnkbtn_Bar2_2nd.NamingContainer;
        LinkButton lnkbtn_BarAreaName = (LinkButton)gvRow.FindControl("lnkbtn_BarAreaName");
        ViewState["Filter"] = lnkbtn_BarAreaName.Text;
        if (Stage == 1)
            ViewState["CompCode"] = lnkbtn_BarAreaName.Text;

        if ((Stage == 3 && Mode == "Premises") || (Stage == 2 && Mode == "Buyer") || (Stage == 2 && Mode == "PD"))
        {
            string str = string.Empty;
            string KeyFinder = string.Empty;
            if ((Stage == 2 && Mode == "PD"))
            {
                str = "SELECT SUBSTRING((SELECT ',' + CAST(KEY_NUMBER AS VARCHAR) FROM Export_Order where style=(Select top(1) id from Style where STYLENO='" + lnkbtn_BarAreaName.Text.Trim() + "' AND MERCHANDISER=(select id from USER_RIGHT where [User]='" + lbl_BarAreaName.Text.Trim() + "'))";
                str += "AND KEY_NUMBER not like 'SO%' AND KEY_NUMBER not like 'JO%' FOR XML PATH('')), 2,10000) AS P";
            }
            else
            {

                str = "SELECT SUBSTRING((SELECT ',' + CAST(KEY_NUMBER AS VARCHAR) FROM Export_Order where style=(Select top(1) id from Style where STYLENO='" + lnkbtn_BarAreaName.Text.Trim() + "' AND Buyer=(select id from PTY_MT where Alias='" + lbl_BarAreaName.Text.Trim() + "'))";
                str += "AND KEY_NUMBER not like 'SO%' AND KEY_NUMBER not like 'JO%' FOR XML PATH('')), 2,10000) AS P";
               
            }

            KeyFinder = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
            string url = "../../../TandAapproval/StyleCostPrint.aspx?HeadData=1&Key=" + KeyFinder + "&KeyVisibility=1";
            string s = "window.open('" + url + "', 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop up", s, true);
        }
        else if ((Stage == 3 && Mode == "Shipment"))
        {
            BindShipedDetails(lnkbtn_BarAreaName.Text.Trim(), lbl_BarAreaName.Text);
            ModalPopupExtender1.Show();
        }
        else
        {
            Pre_Stage = Stage;
            if (Stage == 1)
            {
                PreFilter = lnkbtn_BarAreaName.Text;
                Stage = 2;
            }
            else if (Stage == 2 && lnkbtn_BarAreaName.Text == "Others")
            {
                Stage = 2;
                StageOther = 1;
                ViewState["Filter"] = lbl_BarAreaName.Text;
            }
            else
            {
                Stage = 3;
            }
            BindData(3);
        }
    }

    protected void lnkbtn_BarAreaName_Click(object sender, EventArgs e)
    {
        LinkButton lnkbtn_BarAreaName = (LinkButton)sender;


        if (Stage == 1)
            ViewState["CompCode"] = lnkbtn_BarAreaName.Text;
        string str = string.Empty;
        if ((Stage == 3 && Mode == "Premises") || (Stage == 2 && Mode == "Buyer") || (Stage == 2 && Mode == "PD"))
        {
            if ((Stage == 2 && Mode == "PD"))
            {
                str = "SELECT SUBSTRING((SELECT ',' + CAST(KEY_NUMBER AS VARCHAR) FROM Export_Order where style=(Select top(1) id from Style where STYLENO='" + lnkbtn_BarAreaName.Text.Trim() + "' AND MERCHANDISER=(select id from USER_RIGHT where [User]='" + lbl_BarAreaName.Text.Trim() + "'))";
                str += "AND KEY_NUMBER not like 'SO%' AND KEY_NUMBER not like 'JO%' FOR XML PATH('')), 2,10000) AS P";
            }
            else
            {
                str = "SELECT SUBSTRING((SELECT ',' + CAST(KEY_NUMBER AS VARCHAR) FROM Export_Order where style=(Select top(1) id from Style where STYLENO='" + lnkbtn_BarAreaName.Text.Trim() + "' AND Buyer=(select id from PTY_MT where Alias='" + lbl_BarAreaName.Text.Trim() + "'))";
                str += "AND KEY_NUMBER not like 'SO%' AND KEY_NUMBER not like 'JO%' FOR XML PATH('')), 2,10000) AS P";
            }

            string KeyFinder = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

            string url = "/TandAapproval/StyleCostPrint.aspx?HeadData=1&Key=" + KeyFinder + "&KeyVisibility=1";
            string s = "window.open('" + url + "', 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop up", s, true);
        }
        else if ((Stage == 3 && Mode == "Shipment"))
        {
            ViewState["Filter"] = lnkbtn_BarAreaName.Text;
            BindShipedDetails(lnkbtn_BarAreaName.Text.Trim(), lbl_BarAreaName.Text);
            ModalPopupExtender1.Show();
        }
        else
        {
            ViewState["Filter"] = lnkbtn_BarAreaName.Text;
            Pre_Stage = Stage;
            if (Stage == 1)
            {
                PreFilter = lnkbtn_BarAreaName.Text;
                Stage = 2;
            }
            else if (Stage == 2 && lnkbtn_BarAreaName.Text == "Others")
            {
                Stage = 2;
                StageOther = 1;
                ViewState["Filter"] = lbl_BarAreaName.Text;
            }
            else
            {
                Stage = 3;
            }
            BindData(3);
        }
    }

    protected void imbbtn_Back_Click(object sender, ImageClickEventArgs e)
    {
        //Stage = Pre_Stage;
        //if (Pre_Stage == 2)
        //{
        //    ViewState["Filter"] = PreFilter;
        //    Pre_Stage = 1;
        //}
        //else if (Pre_Stage == 1)
        //  Pre_Stage = 0;
        //BindData();

        if (Stage == 3)
        {
            if (StageOther == 0)
            {
                ViewState["Filter"] = PreFilter;
                Stage = Pre_Stage;
                Pre_Stage = 2;
            }
            else if (StageOther == 1)
            {
                ViewState["Filter"] = PreFilter;
                Stage = Pre_Stage;
                Pre_Stage = 2;
            }

        }
        else if (Stage == 2)
        {
            if (StageOther == 0)
            {
                Stage = 1;
                Pre_Stage = 0;
            }
            else if (StageOther == 1)
            {
                StageOther = 0;
            }

        }
        else
        {
            Stage = 1;
            Pre_Stage = 0;
        }
        BindData(3);


    }

    protected void imgbtn_Home_Click(object sender, ImageClickEventArgs e)
    {
        Pre_Stage = 0;
        Stage = 1;
        PreFilter = "";
        StageOther = 0;
        //txt_DateFrom.Text = DateTime.Now.AddDays(-30).ToString("dd-MMM-yyyy");
        //txt_DateTo.Text = DateTime.Now.ToString("dd-MMM-yyyy");
        BindData(3);
    }

    protected void imgbtn_Export_Click(object sender, ImageClickEventArgs e)
    {
        Export();
    }
    int ColCount;

    public void Export()
    {
        string Filter = "";
        if (ViewState["Filter"] != null)
            Filter = ViewState["Filter"].ToString().Trim();
        try
        {
            DataTable dt = new DataTable();
            dt = (DataTable)ViewState["tempdt"];

             ExporttoExcel(dt);
            //if (Mode == "Premises")
            //{

            //}
            //else if (Mode == "Buyer")
            //{

            //}
            //else if (Mode == "PD")
            //{

            //}
            //else if (Mode == "Shipment")
            //{
            //    #region
            //    if (Stage == 1)
            //    {
            //        #region Type 1 Proc
            //        SqlParameter[] paramsToStore = new SqlParameter[5];

            //        paramsToStore[0] = new SqlParameter("@FDate", SqlDbType.NVarChar);
            //        paramsToStore[0].Size = 200;
            //        paramsToStore[0].Value = txt_DateFrom.Text;
            //        paramsToStore[1] = new SqlParameter("@TDate", SqlDbType.NVarChar);
            //        paramsToStore[1].Size = 200;
            //        paramsToStore[1].Value = txt_DateTo.Text;
            //        paramsToStore[2] = new SqlParameter("@compcode", SqlDbType.NVarChar);
            //        paramsToStore[2].Size = 200;
            //        paramsToStore[2].Value = "";
            //        paramsToStore[3] = new SqlParameter("@Buyer", SqlDbType.NVarChar);
            //        paramsToStore[3].Size = 200;
            //        paramsToStore[3].Value = "";
            //        paramsToStore[4] = new SqlParameter("@Type", SqlDbType.Int);
            //        paramsToStore[4].Value = 1;

            //        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_ShippedSummary", paramsToStore).Tables[0];
            //        #endregion
            //    }
            //    else if (Stage == 2)
            //    {
            //        #region Type 2 Proc
            //        string str = "Sp_ShippedSummary '" + txt_DateFrom.Text + "','" + txt_DateTo.Text + "','" + Filter + "','','1'";
            //        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            //        #endregion
            //    }
            //    else if (Stage == 3)
            //    {
            //        #region Type 3 Proc
            //        string str = "Sp_ShippedSummary '" + txt_DateFrom.Text + "','" + txt_DateTo.Text + "','" + ViewState["CompCode"].ToString() + "','" + Filter + "','1'";
            //        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            //        #endregion
            //    }

            //    #endregion
            //}
         //////   string FileName = "Shipment_Analysis";

         //////   #region Export To Excel
         //////   GridView GridView1 = new GridView();
         ////////   GridView1.RowDataBound += new GridViewRowEventHandler(GridView1_ItemDataBound);
         //////   GridView1.AllowPaging = false;
         //////   ColCount = dt.Columns.Count;
         //////   GridView1.DataSource = dt;
         //////   GridView1.DataBind();

         //////   Response.Clear();
         //////   Response.Buffer = true;
         //////   Response.AddHeader("content-disposition", "attachment;filename=" + FileName + ".xls");
         //////   Response.Charset = "";
         //////   Response.ContentType = "application/vnd.ms-excel";
         //////   StringWriter sw = new StringWriter();
         //////   HtmlTextWriter hw = new HtmlTextWriter(sw);
         //////   GridView1.HeaderRow.Style.Add("background-color", "#6B696B");

         //////   //foreach(GridViewRow GR in GridView1.Rows)
         //////   //{
         //////   //    if (Convert.ToInt32(GR.Cells[GridView1.Columns.Count - 1].Text) < 0)
         //////   //        GR.Cells[GridView1.Columns.Count - 1].ForeColor = System.Drawing.Color.Red;
         //////   //    else
         //////   //        GR.Cells[GridView1.Columns.Count - 1].ForeColor = System.Drawing.Color.Green;
         //////   //}

         //////   GridView1.RenderControl(hw);
         //////   //style to format numbers to string
         //////   string style = @"<style> .textmode { mso-number-format:\@; } </style>";
         //////   Response.Write(style);
         //////   Response.Output.Write(sw.ToString());
         //////   Response.Flush();
         //////   Response.End();
            //////   #endregion
        }
        catch
        {
        }
    }


    private void ExporttoExcel(DataTable table)
    {
        GridView GridView1 = new GridView();
        GridView1.AllowPaging = false;

        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.ClearContent();
        HttpContext.Current.Response.ClearHeaders();
        HttpContext.Current.Response.Buffer = true;
        HttpContext.Current.Response.ContentType = "application/ms-excel";
        HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
        HttpContext.Current.Response.AddHeader("content-disposition",
           "attachment;filename=Shipp(" + txt_DateFrom.Text + "-" + txt_DateTo.Text + ").xls");

        HttpContext.Current.Response.Charset = "utf-8";
        HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");
        //sets font
        HttpContext.Current.Response.Write("<font style='font-size:15.0pt; font-family:Calibri;'>");
        HttpContext.Current.Response.Write("<BR><BR><BR>");
        //sets the table border, cell spacing, border color, font of the text, background, foreground, font height
        HttpContext.Current.Response.Write("<Table border='1' bgColor='#ffffff' " +
          "borderColor='#000000' cellSpacing='0' cellPadding='0' " +
          "style='font-size:12.0pt; font-family:Calibri; background:white;'> ");
        //am getting my grid's column headers
        int columnscount = GridView1.Columns.Count;

        HttpContext.Current.Response.Write("<TR>");
        HttpContext.Current.Response.Write("<Td colspan=11 align='center' style='font-size:14.0pt;'>");
        HttpContext.Current.Response.Write("<strong>");
        HttpContext.Current.Response.Write(lbl_Head.Text + "    "  + txt_DateFrom.Text + " - " + txt_DateTo.Text  );
        HttpContext.Current.Response.Write("</strong>");
        HttpContext.Current.Response.Write("</Td>");
        HttpContext.Current.Response.Write("</TR>");


        for (int i = 0; i < table.Columns.Count; i++)
        {
            HttpContext.Current.Response.Write("<Td>");
            HttpContext.Current.Response.Write("<B>");
            HttpContext.Current.Response.Write(table.Columns[i].ColumnName);
            HttpContext.Current.Response.Write("</B>");
            HttpContext.Current.Response.Write("</Td>");
        }

        foreach (DataRow row in table.Rows)
        {
            HttpContext.Current.Response.Write("<TR>");
            for (int i = 0; i < table.Columns.Count; i++)
            {
                    HttpContext.Current.Response.Write("<Td>");
                    HttpContext.Current.Response.Write(row[i].ToString());
                    HttpContext.Current.Response.Write("</Td>");                

            }

            HttpContext.Current.Response.Write("</TR>");
        }
        HttpContext.Current.Response.Write("</Table>");
        HttpContext.Current.Response.Write("</font>");
        HttpContext.Current.Response.Flush();
        HttpContext.Current.Response.End();
    }

    public void BindShipedDetails(string StyleNo, string Buyer)
    {
        string Filter = "";
        if (ViewState["Filter"] != null)
            Filter = ViewState["Filter"].ToString().Trim();
        try
        {

            string str = "Sp_ShippedSummary '" + txt_DateFrom.Text + "','" + txt_DateTo.Text + "','" + ViewState["CompCode"].ToString() + "','" + Buyer + "','1','" + StyleNo + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            ColCount = dt.Columns.Count;
            GVShippingDetails.DataSource = dt;
            GVShippingDetails.DataBind();

        }
        catch
        {
        }
    }

    protected void GridView1_ItemDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (Convert.ToInt32(e.Row.Cells[ColCount - 1].Text) < 0)
            {
                e.Row.Cells[14].ForeColor = System.Drawing.Color.Red;
                e.Row.Cells[14].ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                e.Row.Cells[14].ForeColor = System.Drawing.Color.Green;
                e.Row.Cells[14].ForeColor = System.Drawing.Color.Green;
            }
        }

    }

    protected void GVShippingDetails_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item.ItemType == GridItemType.Item || e.Item.ItemType == GridItemType.AlternatingItem)
        {
            if (Convert.ToInt32(e.Item.Cells[16].Text) < 0)
                e.Item.Cells[16].ForeColor = System.Drawing.Color.Red;
            else
                e.Item.Cells[16].ForeColor = System.Drawing.Color.Green;
        }

    }
    protected void lnkRed_Click(object sender, EventArgs e)
    {
        BindData(1);
    }
    protected void lnkGreen_Click(object sender, EventArgs e)
    {
        BindData(2);
    }
    protected void lnkBoth_Click(object sender, EventArgs e)
    {
        BindData(3);
    }

    protected void ChkGreen_CheckedChanged1(object sender, EventArgs e)
    {
        BindData(2);
    }
    protected void ChkRed_CheckedChanged(object sender, EventArgs e)
    {
        BindData(1);
    }
    protected void ChkBoth_CheckedChanged(object sender, EventArgs e)
    {
        BindData(3);
    }
}