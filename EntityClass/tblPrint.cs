using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class tblPrint
    {
        public int id { get; set; }
        public string Name { get; set; }
        public string Print { get; set; }
        public Nullable<double> RATE { get; set; }
        public Nullable<int> OtherFabric { get; set; }
        public Nullable<int> UnitID { get; set; }
        public Nullable<int> Active { get; set; }
    }
}