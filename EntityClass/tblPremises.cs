using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class tblPremises
    {
        public int id { get; set; }
        public string PREMISES { get; set; }
        public string CompCode { get; set; }
        public string N_CompCode { get; set; }
        public int companyid { get; set; }
        public string Work_Prod { get; set; }
        public int Active { get; set; }
        public Nullable<DateTime> PremisesTime { get; set; } 
    }
}