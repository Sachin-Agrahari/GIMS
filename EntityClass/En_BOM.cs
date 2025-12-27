using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class En_BOM
    {

        public int BOM_id { get; set; }

        public string Key_number { get; set; }
        public string BuyerName { get; set; }
        public string StyleNo { get; set; }
        public int TotalOrderQty { get; set; }
        public int OrderQty { get; set; }
        public int CancelQty { get; set; }

        public string MatType { get; set; }

        public string Item { get; set; }
        public string Process { get; set; }
        public string UOM { get; set; }

        public float LastRequired_QTY { get; set; }
        public float LastExtra_Per { get; set; }

        public float BOQty { get; set; }
        public float Matavg { get; set; }
        public float Extra_Per { get; set; }
        public float Required_QTY { get; set; }

        public float Requisition_Qty { get; set; }
        public float PO_Qty { get; set; }
        public float Grn_Qty { get; set; }
        public float Issue_Qty { get; set; }
        public float Available_Qty { get; set; }

        public float ExtraPoPer { get; set; }
        public float ExtraPoQty { get; set; }
        public float ExtraPoAmount { get; set; }

        public float Extra_As_per_grn { get; set; }
        public float Extra_Required_Based_on_5_percent { get; set; }

        public int StyleId { get; set; }
        public int style_fab_id { get; set; }
        public int FabricId { get; set; }
        public int ColourId { get; set; }
        public int PrintId { get; set; }
        public int QualityID { get; set; }
        public int Import { get; set; }

        public int Accessory { get; set; }
        public int Type { get; set; }
        public int Size { get; set; }

        public int TransferStyleId { get; set; }

        public string FabricStatus { get; set; }
        public string FabricType { get; set; }
        public string FabricRemark { get; set; }
        public DateTime FabricDTTM { get; set; }

        public string PPCStatus { get; set; }
        public string PPCType { get; set; }
        public string PPCRemark { get; set; }
        public DateTime PPCDTTM { get; set; }

        public string ActLeftOver { get; set; }
        public string Mat_Remarks { get; set; }

        public string MerchantStatus { get; set; }
        public string MerchantType { get; set; }
        public string MerchantRemark { get; set; }
        public DateTime MerchantDTTM { get; set; }
    }
}