using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class tblCommanEntity
    {
        public int id { get; set; }
        public string DataValue { get; set; }
        public string DataText { get; set; }
        public string Style { get; set; }
        public string KeyNumber { get; set; }
        public int Select { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
}