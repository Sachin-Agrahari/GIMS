using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class tblFabric
    {
        public int id { get; set; }
        public string FABRIC { get; set; }
        public string UOM { get; set; }
        public Nullable<double> GFOLIO { get; set; }
        public Nullable<double> DFOLIO { get; set; }
        public Nullable<double> PFOLIO { get; set; }
        public Nullable<double> BFOLIO { get; set; }
        public Nullable<double> EFOLIO { get; set; }
        public Nullable<double> RFOLIO { get; set; }
        public Nullable<double> FOLIO { get; set; }
        public Nullable<double> DECIMALS { get; set; }
        public string Alias_name { get; set; }
        public string Evaluation { get; set; }
        public Nullable<decimal> Tempid { get; set; }
        public Nullable<int> Rid { get; set; }
        public string Exclude { get; set; }
        public Nullable<int> UnitId { get; set; }
        public Nullable<int> OtherFabric { get; set; }
        public Nullable<int> Sample_TNA_Flag { get; set; }
        public string AllowStyleWise { get; set; }
        public string category { get; set; }
        public string Exclude_Cut_rec_Check { get; set; }
        public Nullable<int> YarnValue { get; set; }
        public string Content { get; set; }
        public string HSN_Code { get; set; }
        public string SAC_Code { get; set; }
        public Nullable<double> GST_Per { get; set; }
    }
}