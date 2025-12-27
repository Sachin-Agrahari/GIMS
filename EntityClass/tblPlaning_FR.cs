using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class tblPlaning_FR
    {
        public int Id { get; set; }
        public DateTime PlanDate { get; set; }
        public string CompCode { get; set; }
        public string Line { get; set; }
        public string StyleNo { get; set; }
        public int PlanQty { get; set; }
        public float Hour { get; set; }
        public float Eff { get; set; }
        public float Operator { get; set; }
        public int Style { get; set; }
        public string Key_number { get; set; }
        public string description { get; set; }
        public int ManualEntry { get; set; }
        public int IE_Status { get; set; }
        public int Days { get; set; }
        public string IE_User { get; set; }
        public string FR_StyleNO { get; set; }
        public string Reason { get; set; }
        public DateTime IE_DTTM { get; set; }

        public string Remark { get; set; } 
        public float Eff_Days { get; set; }
        public float Plan_Days { get; set; }
        public float SMV { get; set; }
        public int ProdQty { get; set; }
        public int IEReport { get; set; }
    }
}