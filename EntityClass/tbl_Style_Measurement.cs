using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EntityClass
{
    public class tbl_Style_Measurement
    { 
        public int id { get; set; }
        public string Key_Number { get; set; }
        public int StyleId { get; set; }
        public Nullable<int> SizeType { get; set; }
        public string FabricType { get; set; }
        public string PointofMeasurement { get; set; }
        public Nullable<int> tolerance { get; set; }
        public Nullable<float> S1 { get; set; }
        public Nullable<float> S2 { get; set; }
        public Nullable<float> S3 { get; set; }
        public Nullable<float> S4 { get; set; }
        public Nullable<float> S5 { get; set; }
        public Nullable<float> S6 { get; set; }
        public Nullable<float> S7 { get; set; }
        public Nullable<float> S8 { get; set; }
        public Nullable<float> S9 { get; set; }
        public Nullable<float> S10 { get; set; }
        public Nullable<float> S11 { get; set; }
        public Nullable<float> S12 { get; set; }
        public Nullable<float> S13 { get; set; }
        public Nullable<float> S14 { get; set; }
        public Nullable<float> S15 { get; set; }
        public List<tbl_Style_Measurement> Style_Measurement_List { get; set; }
        public Nullable<DateTime> EntryDT { get; set; }
        public string EntryBy { get; set; }
        public Nullable<DateTime> UpdateDT { get; set; }
        public string UpdateBy { get; set; }
    }
}
