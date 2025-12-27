using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EntityClass
{

    public class ol_Stitch_Detail
    {
        public string RefNo { get; set; }
        public DateTime ProdDate { get; set; }
        public string TimeSlot { get; set; }
        public string Size { get; set; }
        public string Reason { get; set; }
        public string ReasonRemark { get; set; }
        public int Pass { get; set; }
        public int Reject { get; set; }
        public int AlterPass { get; set; }
        public int AlterPCS { get; set; }
        public string AlterReason { get; set; }
        public string AlterRemark { get; set; }
        public string AlterFileName { get; set; }
        public string AlterPassDate { get; set; }
        public string OTOperator { get; set; }
        public string OperatorCode { get; set; }
        public string OperatorName { get; set; }
        public string MachineCode { get; set; }
        public string LoginCode { get; set; }
         

        public string AlterPassFileName { get; set; }
        public int AlterID { get; set; }
        public int AlterComplete { get; set; }
        public string OT_Hour { get; set; }
        public int TransferProduction { get; set; }
       
    }

}