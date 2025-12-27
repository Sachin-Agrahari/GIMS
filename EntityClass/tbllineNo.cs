using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class tbllineNo
    {
        public int id { get; set; }
        public string lineNo { get; set; }
        public string Process { get; set; }
        public string compcode { get; set; }
        public Nullable<int> LineClose { get; set; }
        public Nullable<int> Exclue_report { get; set; }
        public Nullable<int> StitchToProduction { get; set; }

        //public string Department { get; set; }
        public string ImageURL { get; set; }
        public string LineID { get; set; }
        public List<tbllineNo> GeneratedQRCodeList { get; set; } = new List<tbllineNo>();
    }
}