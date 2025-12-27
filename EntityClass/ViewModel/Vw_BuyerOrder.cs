using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class Vw_BuyerOrder
    {
        public int ID { get; set; }
        public Nullable<int> BuyerID { get; set; }
        public string Buyer { get; set; }
        public Nullable<int> StyleID { get; set; }
        public string StyleNO { get; set; }
        public Nullable<int> MainStyleId { get; set; }
        public string MainStyleNo { get; set; }
        public string Key_number { get; set; }
        public string Status { get; set; }
        public Nullable<int> Merchant { get; set; }
        public Nullable<int> PDMerchant { get; set; }
        public Nullable<int> TotalQty { get; set; }
        public Nullable<int> Size_type { get; set; }
        public Nullable<int> OrderQty { get; set; }
        public Nullable<int> Projected_Qty { get; set; }
        public Nullable<int> UnShipped_Qty { get; set; }
        public Nullable<int> Cancelled_Qty { get; set; }

        public string type { get; set; }
        public string Description { get; set; }
        public Nullable<double> ord_rate { get; set; }
        public string Currency_Type { get; set; }
        public Nullable<DateTime>  FIRST_DELIVERY_DATE { get; set; }
        public Nullable<DateTime> SECOND_DELIVERY_DATE { get; set; }
        public DateTime MinExFact { get; set; }
        public DateTime MaxExFact { get; set; }
        public string First_mode { get; set; }
        public Nullable<int> Country { get; set; }
        public string Store { get; set; }
        
        public string PoNumber { get; set; }
        public Nullable<int> Fabric { get; set; }
        public Nullable<int> Print { get; set; }
        public Nullable<int> Colour { get; set; }
        public Nullable<int> Quality { get; set; }
        public Nullable<int> Season { get; set; }
        public string Segments { get; set; }
        public string PREMISES { get; set; }
        public string PROD_PREMISES { get; set; }
        public string CompCode { get; set; }
        public string EDP_NUMBER { get; set; } 

    }
}