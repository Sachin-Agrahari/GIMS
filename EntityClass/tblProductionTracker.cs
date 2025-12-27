using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class tblProductionTracker
    {
        public int id { get; set; }
        public DateTime Entry_DT { get; set; }
        public string CompCode { get; set; }
        public string Line_no { get; set; }
        public int Qty { get; set; }
        public int TotalQty { get; set; }
        public int TotalLineQty { get; set; }
        public string Process { get; set; }
        public int Style { get; set; }
        public int Line { get; set; }
        public string Shift { get; set; }
        public int Party { get; set; }
        public int StitchActive { get; set; }
        public int ColourID { get; set; }
        public int PrintID { get; set; }
        public string Descr { get; set; }
        public int ColourWise { get; set; }
        public int Hr_No { get; set; }
        public int Operator { get; set; }
        public string TimeSlot { get; set; }
        public string CurrentTimeSlot { get; set; }
        public int CurrentHr_No { get; set; }
        public float SMV { get; set; }
    }
}