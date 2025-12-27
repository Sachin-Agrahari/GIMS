using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace EntityClass
{
   
    public class En_Accessory
    {

        public int id { get; set; }
        public int TotalCount { get; set; }
        public int AccessoryID { get; set; }

        public string Key_number { get; set; }
        public string BuyerName { get; set; }
        public string StyleNo { get; set; }
        public string Accessory { get; set; }
        public string Type { get; set; }
        public string UOM { get; set; }

        public float BOQty { get; set; }
        public float Required_QTY { get; set; }
        public float Req_Qty { get; set; }
        public float PO_Qty { get; set; }
        public float Grn_Qty { get; set; }
        public float Extra_As_per_grn { get; set; }
        public float Extra_Required_Based_on_5_percent { get; set; }
        public float ShrinkAllow { get; set; }


        public string AliasName { get; set; }
        public string GroupCat { get; set; }
        public string ValidUOM { get; set; }
        public int POExtra { get; set; }
        public string GRNExtra { get; set; }
        public float Decimals { get; set; }
        public string Group { get; set; }
        public string LedgerGroup { get; set; }
        public int Local { get; set; }
        public int Imported { get; set; }
        public int Dyed { get; set; }
        public string BudGroup { get; set; }
        public int BudgetGroup { get; set; }
        public string StockValuation { get; set; }
        public int IEItem { get; set; }
    }
}