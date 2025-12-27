using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class Vw_OrderWise
    {
        public int ID { get; set; } 
        public string Key_no { get; set; }
        public int? BuyerId { get; set; }
        public string D_StyleNo { get; set; }
        public string CompCode { get; set; }
        public string O_CompCode { get; set; }
        public int? Style_No { get; set; }
        public string Sampling_Type { get; set; }
        public int? TOTAL_QUANTITY { get; set; }
    }
}