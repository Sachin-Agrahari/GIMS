using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityClass
{
    #region Unit

    public class Ol_Unit
    {
        public int UnitID { get; set; }
        public string Unit { get; set; }
        public int TotalCount { get; set; }
    }

    #endregion Unit

    #region ConversionUnit

    public class Ol_UnitConversion
    {
        public int UnitID { get; set; }
        public int IUnit { get; set; }
        public string VIUnit { get; set; }
        public int PUnit { get; set; }
        public string VPUnit { get; set; }
        public string Symbol { get; set; }
        public float Value { get; set; }
        public string Description { get; set; }
        public int TotalCount { get; set; }
    }

    #endregion ConversionUnit
}
