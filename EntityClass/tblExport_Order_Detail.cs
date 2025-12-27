using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class tblExport_Order_Detail
    {
        public int id { get; set; }
        public string KEY_NUMBER { get; set; }
        public string EDP_NUMBER { get; set; }
        public string CompCode { get; set; }
        public int STYLE { get; set; }

        public string PONUMBER { get; set; }
        public int COUNTRY { get; set; }
        public float EXTRA_PER { get; set; }
        public int Fabric { get; set; }
        public int PRINT { get; set; }
        public int COLOUR { get; set; }
        public int QUALITY { get; set; }
        public int Quantity { get; set; }

        public string TYPE { get; set; }
        public string GROUP_NM { get; set; }
        public string DESCRIPTION { get; set; }
        public float SMV { get; set; }

    }
}