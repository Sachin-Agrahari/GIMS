using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class tblQuality
    {
        public int Id { get; set; }
        public Nullable<int> FABRIC { get; set; }
        public string QUALITY { get; set; }
        public string DESC { get; set; }
        public string BLEACH { get; set; }
        public string Width { get; set; }
        public Nullable<double> rate { get; set; }
        public Nullable<int> Rid { get; set; }
        public Nullable<int> RFabric { get; set; }
        public string Closed { get; set; }
        public Nullable<System.DateTime> Closed_date { get; set; }
        public Nullable<int> UnitId { get; set; }
    }
}