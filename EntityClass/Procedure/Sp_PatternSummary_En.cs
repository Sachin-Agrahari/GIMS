using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityClass.Procedure
{

    public class Sp_PatternSummary_En
    { 
        public string N_CompCode { get; set; }
        public string CompCode { get; set; }
        public int PendingQty { get; set; }
        public int CompleteQty { get; set; }
        public int TodayQty { get; set; }
        public int PrevPending { get; set; }
        public int HoldQty { get; set; }
        public int Accepted { get; set; }
        public string Buyer { get; set; }
        public string Style { get; set; }
        public string KeyNumber { get; set; }
        public string OrderDate { get; set; }
        public string Merchant { get; set; }
        public string PatternMaster { get; set; }
        public string Status { get; set; }
        public string Description { get; set; }
        public string Remark { get; set; }
        public int Qty { get; set; }
        public int NoOfEmp { get; set; }
        public int Present { get; set; }
         
        public string TargetDate { get; set; }
        public string Act_Complete_Date { get; set; }
        public string ACt_Name { get; set; }
        public int Act_id { get; set; }
        public int Active { get; set; }
        public int ResponsibleID { get; set; }
        public int OrderwiseID { get; set; }
        public string Responsible_List { get; set; }
    }

 


}
