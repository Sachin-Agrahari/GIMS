using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Vgems_WebApi.Models
{
    public class Budgeting
    {
        public string KEY_NUMBER { get; set; }
        public string Buyer_Name { get; set; }
        public string BuyerAlias { get; set; }
        public string Merchant { get; set; }
        public string brand { get; set; }
        public string ORDER_TYPE { get; set; }
        public string TOTAL_QUANTITY { get; set; }
        public string Qty_Unit { get; set; }
        public string Avg_Rate { get; set; }
        public string Currency_Type { get; set; }
        public string DELVERY_TERM { get; set; }
        public string ORDER_DATE { get; set; }
        public string SEGMENTS { get; set; }
        public string FIRST_QUANTITY { get; set; }
        public string TCut_Qty { get; set; }
        public string Edp_Number { get; set; }
        public string shipped_mode { get; set; }
        public string COUNTRY { get; set; }
        public string StyleID { get; set; }
        public string STYLENO { get; set; }
        public string season { get; set; }
        public string PREMISES { get; set; }
        public string AGDesc { get; set; }
        public string FABRIC { get; set; }
        public string FabPrint { get; set; }
        public string FabColor { get; set; }
        public string QUALITY { get; set; }
        public string long_description { get; set; }
        public string ProdMerchant { get; set; }
        public string add1 { get; set; }
        public string add2 { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string phoneNo { get; set; }
        public string CompCode { get; set; }
        public string First_delivery_date { get; set; }
        public string ord_rate { get; set; }
        public string SECOND_DELIVERY_DATE { get; set; }
        public string Ex_Factory_Date { get; set; }
        public string Sample_TNA { get; set; }
        public string Sampling_TYPE { get; set; }
        public string SoftUser { get; set; }
        public string Remark { get; set; }
        public string PCD { get; set; }
        public string SMV { get; set; }
        public string Approx { get; set; }
        public string SpecSheetID { get; set; }
        public string Ecurr_conv { get; set; }
        public string Ccurr_conv { get; set; }
        public string Min_Ch_ord_Dt { get; set; }
        public string PONUMBER { get; set; }
        public string Shipped_Quantity { get; set; }
        public string StoreName { get; set; }
        public string Avg_Rate_Nu { get; set; }

        public decimal FabAllocate { get; set; }
        public decimal AccAllocate { get; set; }
        public decimal ProdAllocate { get; set; }
        public decimal OtherAllocate { get; set; }
        public decimal TotalAllocate { get; set; }

        public decimal FabAllocatePer { get; set; }
        public decimal AccAllocatePer { get; set; }
        public decimal ProdAllocatePer { get; set; }
        public decimal OtherAllocatePer { get; set; }
        public decimal TotalAllocatePer { get; set; }

        public string Item { get; set; }
        public decimal AllocateQty { get; set; }
        public decimal Allocateper { get; set; }
        public decimal BalQty { get; set; }
        public string ShippedDate { get; set; }
        public string  Status { get; set; }
        public string Company { get; set; }

    }
}