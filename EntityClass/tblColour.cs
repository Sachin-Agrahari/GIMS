using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class tblColour
    {
        public int id { get; set; }
        public string NAME { get; set; }
        public string colourdos { get; set; }
        public string namedos { get; set; }
        public string prevname { get; set; }
        public Nullable<int> tempId { get; set; }
        public Nullable<int> UnitId { get; set; }
        public Nullable<int> IE_ACC_ID { get; set; }
        public Nullable<int> Active { get; set; }
    }
}