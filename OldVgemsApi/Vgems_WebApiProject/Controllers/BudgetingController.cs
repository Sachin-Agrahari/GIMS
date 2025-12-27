using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using Vgems_WebApi.Models;

namespace Vgems_WebApi.Controllers
{
    public class BudgetingController : ApiController
    {
        [HttpGet]
        public IList<Budgeting> Get_BudgetingDetail(string Key_Number, string ItemType)
        {
            List<Budgeting> details = new List<Budgeting>();
            DataTable dt = new DataTable();
            string str = string.Empty;
            str = "Sp_BudgetingData '" + Key_Number + "','" + ItemType + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                Budgeting CommonDet = new Budgeting();
                CommonDet.Item = dtrow["Item"].ToString();
                CommonDet.AllocateQty = decimal.Parse(dtrow["AllocateQty"].ToString());
                CommonDet.Allocateper = decimal.Parse(dtrow["Allocateper"].ToString());
                details.Add(CommonDet);
            }
            return details.ToArray();
        }


        public void ProcessRequest(HttpContext context)
        {

        }
        [HttpGet]
        //public IList<Budgeting> Get_BudgetingSummary([FromBody]string[] persons)
        public IList<Budgeting> Get_BudgetingSummary(string Key_Numbers)
        {

            List<Budgeting> details = new List<Budgeting>();

            DataTable dt = new DataTable();

            DataTable dtAllocate = new DataTable();

            string str = string.Empty;

            str = " Select KEY_NUMBER,BuyerAlias,Merchant,sum(TOTAL_QUANTITY) TOTAL_QUANTITY,Qty_Unit,Currency_Type,DELVERY_TERM,CONVERT(varchar(15),ORDER_DATE,106) ORDER_DATE,Approx ";
            str += " ,STYLENO,FABRIC,long_description,ProdMerchant,CONVERT(varchar(15),MIN(Ex_Factory_Date),106) Ex_Factory_Date,SMV,SpecSheetID,Ccurr_conv,Avg_Rate_Nu ";
            str += " from ol_ExportOrder ";
            str += " WHERE  KEY_NUMBER in (select item from dbo.split('" + Key_Numbers + "',',')) ";
            str += " Group by  KEY_NUMBER,BuyerAlias,Merchant,Qty_Unit,Currency_Type,DELVERY_TERM,ORDER_DATE,SMV,Approx ";
            str += " ,STYLENO,FABRIC,long_description,ProdMerchant,SpecSheetID,Ccurr_conv,Avg_Rate_Nu ";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {
                Budgeting CommonDet = new Budgeting();
                CommonDet.KEY_NUMBER = dtrow["KEY_NUMBER"].ToString();
                CommonDet.BuyerAlias = dtrow["BuyerAlias"].ToString();
                CommonDet.Merchant = dtrow["Merchant"].ToString();
                CommonDet.TOTAL_QUANTITY = dtrow["TOTAL_QUANTITY"].ToString();
                CommonDet.Qty_Unit = dtrow["Qty_Unit"].ToString();
                CommonDet.Currency_Type = dtrow["Currency_Type"].ToString();
                CommonDet.DELVERY_TERM = dtrow["DELVERY_TERM"].ToString();
                CommonDet.ORDER_DATE = dtrow["ORDER_DATE"].ToString();
                CommonDet.STYLENO = dtrow["STYLENO"].ToString();
                CommonDet.FABRIC = dtrow["FABRIC"].ToString();
                CommonDet.long_description = dtrow["long_description"].ToString();
                CommonDet.ProdMerchant = dtrow["ProdMerchant"].ToString();
                CommonDet.Ex_Factory_Date = dtrow["Ex_Factory_Date"].ToString();
                CommonDet.SMV = dtrow["SMV"].ToString();
                CommonDet.Approx = dtrow["Approx"].ToString() == "1" ? "TBD" : "";
                CommonDet.SpecSheetID = dtrow["SpecSheetID"].ToString();
                CommonDet.Ccurr_conv = dtrow["Ccurr_conv"].ToString();
                CommonDet.Avg_Rate_Nu = dtrow["Avg_Rate_Nu"].ToString();

                //str = " Select isnull((Select sum(Case when Type = 'Fabric' then VF.rate else 0 end) fab from Vw_Export_Bom_Fabric VF WHERE VF.KEY_NUMBER='" + CommonDet.KEY_NUMBER + "'),0) fab, ";
                //str += " isnull(sum(Case when VA.Type = 'Accessory' and VA.BudGroup = 'A' then ";
                //str += " VA.Rate Else 0 end),0) Acc ";
                //str += "  ,isnull(sum(Case when VA.Type = 'Accessory' and VA.BudGroup = 'G' and VA.BudGroup_Prod = 'P' then ";
                //str += "  VA.Rate Else 0 end),0) PRod, ";
                //str += "  isnull(sum(Case when VA.Type = 'Accessory' and VA.BudGroup = 'G' and VA.BudGroup_Prod <> 'P' then ";
                //str += "  Rate Else 0 end),0) Other    ";
                //str += "  from Vw_Export_Bom_Accessory VA WHERE  VA.KEY_NUMBER='" + CommonDet.KEY_NUMBER + "' ";

                //str = " Select case when (Select sum(Case when Type = 'Fabric' then VF.rate else 0 end) fab from Vw_Export_Bom_Fabric VF WHERE VF.KEY_NUMBER='" + CommonDet.KEY_NUMBER + "') = 0 then  ";
                //str += " max(Fabric_Cost) else (Select sum(Case when Type = 'Fabric' then VF.rate else 0 end) fab from Vw_Export_Bom_Fabric VF WHERE VF.KEY_NUMBER='" + CommonDet.KEY_NUMBER + "') end fab,  ";
                //str += " isnull(sum(Case when VA.Type = 'Accessory' and VA.BudGroup = 'A' then VA.Rate Else Accessory_Cost end),0) Acc ,  ";
                //str += " isnull(sum(Case when VA.Type = 'Accessory' and VA.BudGroup = 'G' and VA.BudGroup_Prod = 'P' then VA.Rate Else Production_Cost end),0) PRod,  ";
                //str += " isnull(sum(Case when VA.Type = 'Accessory' and VA.BudGroup = 'G' and VA.BudGroup_Prod <> 'P'then Rate Else Other_Cost end),0) Other    ";
                //str += " From Vw_Export_Bom_Accessory VA Left Join EXPORT_ORDER Eo on Eo.KEY_NUMBER = VA.Key_number  ";
                //str += " WHERE  VA.KEY_NUMBER='" + CommonDet.KEY_NUMBER + "' ";

                str = "  Select  isnull(case when (Select sum(Case when Type = 'Fabric' then VF.rate else 0 end) fab from Vw_Export_Bom_Fabric VF WHERE VF.KEY_NUMBER='" + CommonDet.KEY_NUMBER + "') = 0 then   ";
                 str += "  Fabric_Cost else (Select sum(Case when Type = 'Fabric' then VF.rate else 0 end) fab from Vw_Export_Bom_Fabric VF  ";
                 str += "        WHERE VF.KEY_NUMBER='" + CommonDet.KEY_NUMBER + "') end,0) fab,  ";
                 str += "   case when isnull(sum(Case when VA.Type = 'Accessory' and (VA.BudGroup = 'A' Or (VA.BudGroup = 'G' and VA.BudGroup_Prod = 'A')) then VA.Rate Else 0 end),0)= 0 then Accessory_Cost else  isnull(sum(Case when VA.Type = 'Accessory'  and (VA.BudGroup = 'A' Or (VA.BudGroup = 'G' and VA.BudGroup_Prod = 'A'))  then VA.Rate Else 0 end),0) end  Acc ,   ";
                str += "   case when isnull(sum(Case when VA.Type = 'Accessory' and VA.BudGroup = 'G' and VA.BudGroup_Prod = 'P' then VA.Rate Else Production_Cost end),0) = 0 then Production_Cost else isnull(sum(Case when VA.Type = 'Accessory' and VA.BudGroup = 'G' and VA.BudGroup_Prod = 'P' then VA.Rate Else 0 end),0) end  PRod,   ";
                str += "   case when isnull(sum(Case when VA.Type = 'Accessory' and VA.BudGroup = 'G' and VA.BudGroup_Prod = 'O'then Rate Else Other_Cost end),0) = 0 then Other_Cost else isnull(sum(Case when VA.Type = 'Accessory' and VA.BudGroup = 'G' and VA.BudGroup_Prod = 'O'then Rate Else 0 end),0) end  Other    ";
                str += "   From Vw_Export_Bom_Accessory VA Left Join EXPORT_ORDER Eo on Eo.KEY_NUMBER = VA.Key_number   ";
                str += "   WHERE  VA.KEY_NUMBER='" + CommonDet.KEY_NUMBER + "' ";
                str += "   group By Fabric_Cost,Accessory_Cost,Production_Cost,Other_Cost  ";

                dtAllocate = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

                if (dtAllocate.Rows.Count > 0)
                {
                    CommonDet.FabAllocate = decimal.Parse(dtAllocate.Rows[0]["fab"].ToString());
                    CommonDet.AccAllocate = decimal.Parse(dtAllocate.Rows[0]["Acc"].ToString());
                    CommonDet.ProdAllocate = decimal.Parse(dtAllocate.Rows[0]["PRod"].ToString());
                    CommonDet.OtherAllocate = decimal.Parse(dtAllocate.Rows[0]["Other"].ToString());
                    CommonDet.TotalAllocate = CommonDet.FabAllocate + CommonDet.AccAllocate + CommonDet.ProdAllocate + CommonDet.OtherAllocate;

                    var AvgCurr = decimal.Parse(CommonDet.Ccurr_conv) * decimal.Parse(CommonDet.Avg_Rate_Nu);
                    if (AvgCurr > 0)
                    {
                        CommonDet.FabAllocatePer = ((CommonDet.FabAllocate * 100) / (decimal.Parse(CommonDet.Avg_Rate_Nu) * decimal.Parse(CommonDet.Ccurr_conv)));
                        CommonDet.AccAllocatePer = (CommonDet.AccAllocate * 100) / (decimal.Parse(CommonDet.Avg_Rate_Nu) * decimal.Parse(CommonDet.Ccurr_conv));
                        CommonDet.ProdAllocatePer = (CommonDet.ProdAllocate * 100) / (decimal.Parse(CommonDet.Avg_Rate_Nu) * decimal.Parse(CommonDet.Ccurr_conv));
                        CommonDet.OtherAllocatePer = (CommonDet.OtherAllocate * 100) / (decimal.Parse(CommonDet.Avg_Rate_Nu) * decimal.Parse(CommonDet.Ccurr_conv));
                        CommonDet.TotalAllocatePer = CommonDet.FabAllocatePer + CommonDet.AccAllocatePer + CommonDet.ProdAllocatePer + CommonDet.OtherAllocatePer;
                    }

                }

                //CommonDet.Buyer_Name = dtrow["Buyer_Name"].ToString();
                //CommonDet.brand = dtrow["brand"].ToString();
                //CommonDet.ORDER_TYPE = dtrow["ORDER_TYPE"].ToString();
                //CommonDet.Avg_Rate = dtrow["Avg_Rate"].ToString();
                //CommonDet.SEGMENTS = dtrow["SEGMENTS"].ToString();
                //CommonDet.FIRST_QUANTITY = dtrow["FIRST_QUANTITY"].ToString();
                //CommonDet.TCut_Qty = dtrow["TCut_Qty"].ToString();
                //CommonDet.Edp_Number = dtrow["Edp_Number"].ToString();
                //CommonDet.shipped_mode = dtrow["shipped_mode"].ToString();
                //CommonDet.COUNTRY = dtrow["COUNTRY"].ToString();
                //CommonDet.StyleID = dtrow["StyleID"].ToString();
                //CommonDet.season = dtrow["season"].ToString();
                //CommonDet.PREMISES = dtrow["PREMISES"].ToString();
                //CommonDet.AGDesc = dtrow["AGDesc"].ToString();
                //CommonDet.FabPrint = dtrow["FabPrint"].ToString();
                //CommonDet.FabColor = dtrow["FabColor"].ToString();
                //CommonDet.QUALITY = dtrow["QUALITY"].ToString();
                //CommonDet.add1 = dtrow["add1"].ToString();
                //CommonDet.add2 = dtrow["add2"].ToString();
                //CommonDet.city = dtrow["city"].ToString();
                //CommonDet.state = dtrow["state"].ToString();
                //CommonDet.phoneNo = dtrow["phoneNo"].ToString();
                //CommonDet.CompCode = dtrow["CompCode"].ToString();
                //CommonDet.phoneNo = dtrow["phoneNo"].ToString();
                //CommonDet.First_delivery_date = dtrow["First_delivery_date"].ToString();
                //CommonDet.ord_rate = dtrow["ord_rate"].ToString();
                //CommonDet.SECOND_DELIVERY_DATE = dtrow["SECOND_DELIVERY_DATE"].ToString();
                //CommonDet.Sample_TNA = dtrow["Sample_TNA"].ToString();
                //CommonDet.Sampling_TYPE = dtrow["Sampling_TYPE"].ToString();
                //CommonDet.SoftUser = dtrow["SoftUser"].ToString();
                //CommonDet.Remark = dtrow["Remark"].ToString();
                //CommonDet.PCD = dtrow["PCD"].ToString();
                //CommonDet.Ecurr_conv = dtrow["Ecurr_conv"].ToString();
                //CommonDet.Min_Ch_ord_Dt = dtrow["Min_Ch_ord_Dt"].ToString();
                //CommonDet.PONUMBER = dtrow["PONUMBER"].ToString();
                //CommonDet.Shipped_Quantity = dtrow["Shipped_Quantity"].ToString();
                //CommonDet.StoreName = dtrow["StoreName"].ToString();


                details.Add(CommonDet);
            }

            return details.ToArray();

        }
        [HttpGet]
        public IList<Budgeting> GetOrderBookingDetail(string FDate, string TDate, int Isproject, string PremisesId, string BuyerIds, string Merchantids
            , string BrandId, string StyleId, string KeyNoId)
        {

            List<Budgeting> details = new List<Budgeting>();
            DataTable dt = new DataTable();
            string str = string.Empty;
            str = "sp_OrderQtyGraph '" + FDate + "','" + TDate + "','" + Isproject + "','18','" + PremisesId + "','" + BuyerIds + "','" + StyleId + "'";
            str += " ,'" + Merchantids + "' ,'" + KeyNoId + "','','" + BrandId + "'";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            foreach (DataRow dtrow in dt.Rows)
            {



                Budgeting CommonDet = new Budgeting();
                CommonDet.BuyerAlias = dtrow["Buyer"].ToString();
                CommonDet.ORDER_DATE = dtrow["ORDER_DATE"].ToString();
                CommonDet.STYLENO = dtrow["STYLENO"].ToString();
                CommonDet.KEY_NUMBER = dtrow["Key_Number"].ToString();
                CommonDet.Merchant = dtrow["User"].ToString();
                CommonDet.long_description = dtrow["DESCRIPTION"].ToString();
                CommonDet.Ex_Factory_Date = dtrow["ExFact"].ToString();
                CommonDet.TOTAL_QUANTITY = dtrow["OrderQty"].ToString();
                CommonDet.Shipped_Quantity = dtrow["Shipped_Quantity"].ToString();
                CommonDet.BalQty = decimal.Parse(dtrow["BalQty"].ToString());
                CommonDet.ShippedDate = dtrow["ShippedDate"].ToString();
                CommonDet.Status = dtrow["Status"].ToString();
                CommonDet.Company = dtrow["Company"].ToString();
                details.Add(CommonDet);
            }

            return details.ToArray();

        }

    }
}
