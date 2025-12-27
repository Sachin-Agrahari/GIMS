using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EntityClass
{
    public class ProductionDashboard
    {
        public Nullable<double> Eff { get; set; }
        public Nullable<double> LastDayEff { get; set; }
        public Nullable<double> Eff_Per { get; set; }
        public Nullable<int> PlanQty { get; set; }
        public Nullable<int> UnitPlanQty { get; set; }
        public Nullable<int> ProdQty { get; set; }
        public Nullable<int> LastDayProdQty { get; set; }
        public Nullable<float> ProdQty_per { get; set; }

        public Nullable<double> UnitEff { get; set; }
        public Nullable<double> LastDayUnitEff { get; set; }
        public Nullable<double> UnitEff_Per { get; set; }

        public Nullable<int> UnitProdQty { get; set; }
        public Nullable<int> UnitLastDayProdQty { get; set; }
        public Nullable<float> UnitProdQty_Per { get; set; }

        public Nullable<float> DHU { get; set; }
        public Nullable<float> UnitDHU { get; set; }
        public string CompCode { get; set; }

        public Nullable<double> Group_ProdVar { get; set; }
        public Nullable<double> Unit_ProdVar { get; set; }

        public List<ProductionDashboard> ProductionDashboardList  { get; set; }
        public Nullable<int> Today { get; set; }
        public string UnitCurrentTimeSlot { get; set; }
        public string CurrentTimeSlot { get; set; }
    }

    public class CPendingChallan
    {
        public string Item { get; set; }
        public string Qty { get; set; }
        public string FabricID { get; set; }
        public string PRINTID { get; set; }
        public string COLOURID { get; set; }
        public string QualityID { get; set; }
        public string Process { get; set; }
    }
}
