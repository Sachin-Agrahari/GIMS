using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EntityClass
{
    public class PurchaseEntity
    {
        public string buyer { get; set; }
        public string EDP_NUMBER { get; set; }
        public string styleNo { get; set; }
        public string Item1 { get; set; }
        public string vendor { get; set; }
        public string po_no { get; set; }
        public double Ordered_qty { get; set; }
        public double balance_qty { get; set; }
        public DateTime deldate { get; set; }
        public DateTime RIH_NEW { get; set; }
        public int DaysDelayed { get; set; }
        public int Import { get; set; }
        public int PurchaseCount { get; set; }
        public string Login { get; set; }
        public string Email { get; set; }
        public string Accessory { get; set; }
        public string Type { get; set; }
        public string Sizes { get; set; }
        public string process { get; set; }
        public string Qty { get; set; }
        public string Name { get; set; }
        public string grnextrapc { get; set; }
        public string OldExtra { get; set; }
        public string Fabric { get; set; }
        public string Print { get; set; }
        public string Quality { get; set; }
        public string Key_No { get; set; }
        public int FabricID { get; set; }
        public int po_coordinator { get; set; }
        public int POaccID { get; set; }
        public int POFabID { get; set; }
        public string fpoclose { get; set; }
        public double Rate { get; set; }
        public DateTime Del_Date { get; set; }
        public DateTime NuDel_Date { get; set; }
        public string DelDateRemark { get; set; }
        public string remarks { get; set; }
        public DateTime approvedate { get; set; }
        public double MOQ { get; set; }
        public string ApprovedBy { get; set; }
        public int aid { get; set; }
        public int tid { get; set; }
        public int sid { get; set; }
        public int cid { get; set; }
        public int pid { get; set; }
        public int qid { get; set; }
        public double grnextrepcOld { get; set; }
        public string NewExtra { get; set; }
        public string toApprove { get; set; }
        public double grnextrapc_Double { get; set; }
        public DateTime Rev_Del_Date { get; set; }
        public DateTime Rev_NuDel_Date { get; set; }
        public string delDateStr { get; set; }
        public string Nu_delDateStr { get; set; }

        public string Key_Number { get; set; }
        public int ItemID { get; set; }
        public int PrintID { get; set; }
        public int ColorID { get; set; }
        public int QualityID { get; set; }
        public int BuyerID { get; set; }
        public int StyleID { get; set; }
        public int Punitid { get; set; }
        public string CompCode { get; set; }
        public string processWF { get; set; }
        public string PO_Date { get; set; }
        public string UOM { get; set; }
        public string Req_No { get; set; }
        public string Req_Date { get; set; }
        public string Merchandiser { get; set; }
        public string Remark { get; set; }

        public string FIRST_DELIVERY_DATE { get; set; }
        public string ImportedVal { get; set; }
    }
}
