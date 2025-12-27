using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EntityClass
{
    public class TandAentity
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string EDP_NUMBER { get; set; }
        public string styleNo { get; set; }
        public string Quantity { get; set; }
        public string PONo { get; set; }
        public string act_name { get; set; }
        public DateTime TargetDate { get; set; }
        public string Status { get; set; }
        public string Remarks { get; set; }
        public string ClosureRemark { get; set; }
        public DateTime PCD { get; set; }
        public string PCDString { get; set; }
        public int SID { get; set; }
        public string STATUS_NAME { get; set; }
        public string RevisedDate { get; set; }
        public string APDRemark { get; set; }
        public string TargetDateString { get; set; }
        public string PreviousStatus { get; set; }
        public string Status_Remark { get; set; }
        public string Color { get; set; }
        public int user_nm { get; set; }
        public DateTime RecommendedDate { get; set; }
        public string UserName { get; set; }
        public int countTNA { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime statusDateRevised { get; set; }
        public DateTime Ex_Closure_dt { get; set; }
        public string StatusShipped { get; set; }
        public int daysDelayed { get; set; }
        public string DaysDelayedStr { get; set; }
        public DateTime StatusDtAllowed { get; set; }
        public DateTime ExpCloserDt { get; set; }
        public int BrandID { get; set; }
        public string Brand { get; set; }
        public string KeyNo { get; set; }
        public string Num_Allow { get; set; }
        public string Prd_Avg { get; set; }
        public DateTime TNA_ENTRY_DATE { get; set; }
        public DateTime DTTM { get; set; }
        public string Fit_Lock { get; set; }
        public int DependAct { get; set; }
    }
}
