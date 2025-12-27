using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class PendingActivity
    {
        public int ID { get; set; }
        public int StyleID { get; set; }
        public string ptymt { get; set; }
        public string Styleno { get; set; }
        public string Key_number { get; set; }
        public int Qty { get; set; }
        public string Ship_Qty { get; set; }
        public string type { get; set; }
        public string Description { get; set; }
        public Nullable<float> EDP_WISE_RATE { get; set; }
        public int Cut_ord { get; set; }
        public int Cut_rec { get; set; }
        public string Currency_Type { get; set; }
        public DateTime FIRST_DELIVERY_DATE { get; set; }
        public DateTime SECOND_DELIVERY_DATE { get; set; }
        public string First_mode { get; set; }
        public string Country { get; set; }
        public string Store { get; set; }
        public string Status { get; set; }
        public string PoNumber { get; set; }        
        public string Fabric { get; set; }
        public string Print { get; set; }
        public string Colour { get; set; }
        public string Quality { get; set; }
        public string Season { get; set; }
        public string Segments { get; set; }
        public string PREMISES { get; set; }
        public string EDP_NO { get; set; }
        public int CutPer { get; set; }
        public int AsFabric_per { get; set; }  
        public int CadCount { get; set; }
        public int CSCount { get; set; }                                              
    }
}