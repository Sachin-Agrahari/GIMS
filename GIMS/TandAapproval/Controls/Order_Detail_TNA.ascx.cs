using DataAccess;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TandAapproval_Controls_Order_Detail_TNA_UC : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
        }
        //OrderDetBind(HKey_Number.Value);
    }

    public void OrderDetBind(string Key_Number, string Style)
    {
        // DataTable dt = TimeNAction.GetBOMDtls(Key_Number);

        string StrSelect = "select *,isnull(t1.SMV,0) as SMVN,style_size_delivery.Status,CONVERT(varchar(20),t1.ORDER_DATE,106) as ORDER_DATE1,CONVERT(varchar(20),t1.Ex_Factory_Date,106) as Ex_Factory_Date1," +
                                    " CONVERT(varchar(20),t1.First_delivery_date,106) as First_delivery_date1," +
                                    " CONVERT(varchar(20),t1.SECOND_DELIVERY_DATE,106) as SECOND_DELIVERY_DATE1," +
                                    " CONVERT(varchar(20),t1.Ex_Factory_Date,106) as Ex_Factory_Date1," +
                                    " CONVERT(varchar(20),t1.PCD,106) as PCD1,t1.ord_rate+' '+t1.Currency_Type AS FOB,PONUMBER,case when t1.DELVERY_TERM ='FOB' then t1.ord_rate +' ' +t1.Currency_Type Else t1.DELVERY_TERM+' '+ t1.ord_rate +' ' +t1.Currency_Type end FOBC  " +

                                    " from vwConsolidate_Export_Order as t1 inner join style_size_delivery on t1.Edp_Number= style_size_delivery.EDP_Number and t1.Key_Number= style_size_delivery.Key_Number where t1.key_number = '" + Key_Number + "' and StyleID = " + Style + " ";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
          CommandType.Text, StrSelect).Tables[0];

        if (dt.Rows.Count > 0)
        {
            lblStyle.Text = dt.Rows[0]["STYLENO"].ToString();
            lblQty.Text = dt.Compute("sum(FIRST_QUANTITY)", "") + " PCS";
            lblTQty.Text = dt.Compute("sum(FIRST_QUANTITY)", "").ToString();
            lblDesc.Text = dt.Rows[0]["long_description"].ToString();
            lblsea.Text = dt.Rows[0]["season"].ToString();
            lblKeyNo.Text = Key_Number;
            lblAgeGro.Text = dt.Rows[0]["AGDesc"].ToString();
            lblBuyer.Text = dt.Rows[0]["Buyer_Name"].ToString();
            lblBrand.Text = dt.Rows[0]["brand"].ToString();
            lblFabric.Text = dt.Rows[0]["FABRIC"].ToString();
            //            lblFabric2.Text = dt.Rows[0]["FABRIC"].ToString();
            lblQuality.Text = dt.Rows[0]["QUALITY"].ToString();
            lblSampling.Text = dt.Rows[0]["Merchant"].ToString();
            lblProd.Text = dt.Rows[0]["ProdMerchant"].ToString();
            //LblCutQty.Text = dt.Rows[0]["Cut_Qty"].ToString();
            lbl_PCD.Text = dt.Rows[0]["PCD"].ToString();

            string str1 = string.Empty;
            //   CutPer.Text = Math.Round(CutPer.Text, 0, MidpointRounding.ToEven);
            // str1 = "Select  KeyNo,InvNo,Qty,convert(varchar(15),inv_DT,106) inv_DT,Carriage,Inv_Qty,Port_Loading,Freight,gsWt,ntWt,OwnVehicle,convert(varchar(15),Pcd_Bulk,106) Pcd_Bulk,convert(varchar(15),Ex_Factory_Bulk,106) Ex_Factory_Bulk  from Vw_NDOC_Ship inner join  ORDERWISE on ORDERWISE.KEY_NO=Vw_NDOC_Ship.KeyNo where KeyNo = '" + Key_Number + "' group by KeyNo,InvNo,Qty, inv_DT   ,Carriage,Inv_Qty,Port_Loading,Freight,gsWt,ntWt,OwnVehicle ,Pcd_Bulk,Ex_Factory_Bulk ";
            str1 = " select convert(varchar(15),Ex_Factory_Bulk,106) Ex_Factory_Bulk, convert(varchar(15),PCD_Bulk,106) PCD_Bulk  from EXPORT_ORDER where KEY_NUMBER =  '" + Key_Number + "'  ";

            DataTable DTShip = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, str1).Tables[0];

            try
            {
                lbl_PCD_Bulk.Text = DTShip.Rows[0]["Pcd_Bulk"].ToString();
                lbl_ExFac_Bulk.Text = DTShip.Rows[0]["Ex_Factory_Bulk"].ToString();
            }
            catch
            {
            }
            //str1 = "select   COMPANY.COMPANY,COMPANY.ADDRESS1 from export_order inner join Company  on  Company.CompCode=export_order.CompCode where KEY_NUMBER='" + Key_Number + "' ";
            //DataTable dtCompany = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str1).Tables[0];

            //lbl_CompanyName.Text = dtCompany.Rows[0]["COMPANY"].ToString();
            //lbl_Address.Text = dtCompany.Rows[0]["ADDRESS1"].ToString();


            string str2 = " SELECT Fabric,  isnull([Print],'') +''+isnull(Colour,'')   AS Color FROM Vw_EOD_FPCQ WHERE key_number = '" + Key_Number + "' and Style=" + Style + " Order By Lin ";
            DataTable dtColor = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, str2).Tables[0];
            GVFabricColor.DataSource = dtColor;
            GVFabricColor.DataBind();

            //    lblPrintColor.Text = dt.Rows[0]["FabPrint"].ToString() == "" ? dt.Rows[0]["FabColor"].ToString() : dt.Rows[0]["FabPrint"].ToString() + " <br/> " + dt.Rows[0]["FabColor"].ToString();
            lblOrderConf.Text = dt.Rows[0]["ORDER_DATE1"].ToString();
            lblFabricOrder.Text = dt.Rows[0]["ORDER_DATE1"].ToString();
            lblDelDate.Text = dt.Rows[0]["ex_factory_date1"].ToString();//.ToString("dd/MM/yyyy").Replace("-", "/");
            if (Convert.ToString(dt.Rows[0]["ORDER_DATE1"]) != "" && Convert.ToString(dt.Rows[0]["ex_factory_date1"]) != "")
            {
                lblTotalLead.Text = (Convert.ToDateTime(dt.Rows[0]["ex_factory_date"]).Subtract(Convert.ToDateTime(dt.Rows[0]["ORDER_DATE"]))).TotalDays.ToString();

                TimeSpan ts = new TimeSpan();
                ts = Convert.ToDateTime(lblDelDate.Text) - DateTime.Now;

                //if (ts.Days < 0)
                //{
                //    lblTotalLead.Text = lblTotalLead.Text + "/" + " <span style='color: #FF0000;'>" + ts.Days.ToString() + "</span>";
                //}
                //else
                //{
                //    lblTotalLead.Text = lblTotalLead.Text + "/" + " <span style='color:green;'>" + ts.Days.ToString() + "</span>";

                //}
                lblTotalLead.Text = lblTotalLead.Text;
                lbl_DelayDays.Text = ts.Days.ToString();
            }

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

            //str = " Select " + dt.Rows[0]["SMV"].ToString() + "'@'+ Per_MIN_Cost + 'Eff' + FR_EFF +'% ,Targate = '(((Per_MIN_Cost / FR_EFF) * 100) * cast(" + dt.Rows[0]["SMV"].ToString() + " as float)) from Premises where Premises = '" + dt.Rows[0]["Premises"].ToString() + "' ";

            // str = "  Select cast(" + dt.Rows[0]["SMVN"].ToString() + " as varchar(5))+'@'+cast(Per_MIN_Cost as varchar(5))+' EFF '+ cast(FR_EFF as varchar(5)) +' %',' Target = '+ cast((((Per_MIN_Cost / FR_EFF) * 100) * " + dt.Rows[0]["SMV"].ToString() + ") as varchar(10))    from Premises  where Premises = '" + dt.Rows[0]["Premises"].ToString() + "' ";
            string str = "  Select cast(" + dt.Rows[0]["SMVN"].ToString() + " as varchar(5))+'@'+cast(Per_MIN_Cost as varchar(5))+' EFF '+ cast(FR_EFF as varchar(5)) +' %',' Target = '+ cast(Round(Cast((((Per_MIN_Cost / FR_EFF) * 100) * " + dt.Rows[0]["SMVN"].ToString() + ")as decimal),1) as varchar(10))    from Premises  where Premises = '" + dt.Rows[0]["Premises"].ToString() + "' ";
            DataTable dtSMV = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
            CommandType.Text, str).Tables[0];

            lblsmv.Text = dtSMV.Rows[0][0].ToString();
            lblTarget.Text = dtSMV.Rows[0][1].ToString();

            string flag1 = "", flag2 = "";
            if (!string.IsNullOrEmpty(Convert.ToString(Convert.ToDateTime(dt.Compute("min(SECOND_DELIVERY_DATE)", string.Empty)))))
            {
                if (Convert.ToDateTime(dt.Compute("min(SECOND_DELIVERY_DATE)", string.Empty)) > DateTime.Now)
                {
                    flag1 = "<span style='color:#00CC00'>" + (Convert.ToDateTime(dt.Compute("min(SECOND_DELIVERY_DATE)", string.Empty)) - DateTime.Now).Days.ToString() + "</span>";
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
                    flag2 = "<span style='color:#00CC00'>" + (Convert.ToDateTime(dt.Compute("max(SECOND_DELIVERY_DATE)", string.Empty)) - DateTime.Now).Days.ToString() + "</span>";
                    //green
                }
                else
                {
                    flag2 = "<span style='color:Red'>" + (Convert.ToDateTime(dt.Compute("max(SECOND_DELIVERY_DATE)", string.Empty)) - DateTime.Now).Days.ToString() + "</span>";
                }
            }

            if (dt.Rows[0]["SpecSheetID"].ToString() != "")
            {
                imgStyle.ImageUrl = "../getBOMimg.aspx?id=" + dt.Rows[0]["SpecSheetID"].ToString() + "";
                //imgStyle2.ImageUrl = "../getBOMimg2.aspx?id=" + dt.Rows[0]["SpecSheetID"].ToString() + "";
            }
            else
            {
                imgStyle.ImageUrl = "";
                //imgStyle2.ImageUrl = "";
            }

            float SumShipped = 0;
            foreach (DataRow DT in dt.Rows)
            {
                if (DT["Shipped_Quantity"].ToString() != "")
                    SumShipped += Convert.ToSingle(DT["Shipped_Quantity"].ToString());
            }
            //var sum = dt.AsEnumerable().Sum(x => x.Field<float>("Shipped_Quantity"));

            float SumCut = 0;
            foreach (DataRow DT in dt.Rows)
            {
                if (DT["Cut_Qty"].ToString() != "")
                    SumCut += Convert.ToSingle(DT["Cut_Qty"].ToString());
            }
            if (lblAvgRate.Text.Contains("approx"))
            {
                lblAvgRate.ForeColor = Color.Red;

            }

        }

        string strPO = string.Empty;
        //   CutPer.Text = Math.Round(CutPer.Text, 0, MidpointRounding.ToEven);
        strPO = "select   Vw_TA_Delivery.Key_number	,(select top(1) export_order_detail.PONUMBER  from export_order_detail  ";
        strPO += "    inner join  STYLE_SIZE_DELIVERY on export_order_detail.KEY_NUMBER=STYLE_SIZE_DELIVERY.KEY_NUMBER ";
        strPO += "   AND export_order_detail.EDP_NUMBER=STYLE_SIZE_DELIVERY.EDP_NUMBER	 where export_order_detail.KEY_NUMBER='" + HKey_Number.Value
                    + "' and Style=" + Style + " and STYLE_SIZE_DELIVERY.FIRST_DELIVERY_DATE= Vw_TA_Delivery.FIRST_DELIVERY_DATE ";
        strPO += " and STYLE_SIZE_DELIVERY.FIRST_MODE=Vw_TA_Delivery.First_Mode ) as PONumber,Convert(nvarchar(15),Vw_TA_Delivery.First_Delivery_Date,103) First_Delivery_Date ";
        strPO += " , Vw_TA_Delivery.First_Mode from Vw_TA_Delivery  where Vw_TA_Delivery.Key_number='" + HKey_Number.Value + "' and Style=" + Style + "  order by Vw_TA_Delivery.FIRST_DELIVERY_DATE";
        DataTable dtPODetails = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
        CommandType.Text, strPO).Tables[0];

        if (dtPODetails.Rows.Count > 0)
        {
            gv_PO.DataSource = dtPODetails;
            gv_PO.DataBind();
        }
    }

    protected void lnkViewBOMGV_Click(object sender, EventArgs e)
    {
        var Style_Details = LoadControl("Style_Details.ascx");
        string s = "10";
        Type Style_Details1 = Style_Details.GetType();
        MethodInfo mymethod = Style_Details1.GetMethod("CallFromOtherControl");
        mymethod.Invoke(Style_Details1, new object[] { s });

    }


    //protected void gv_PO_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    if(DataBinder.Eval(e.Row.DataItem,"<your field name>").ToString(0.Equals("Dull"))
    //          e.Row.ForeColor = System.Drawing.Color.Yellow;
    //}

}