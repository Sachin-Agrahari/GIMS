using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EntityClass
{
    public class merchandiseEntity
    {
        public string buyer { get; set; }
        public string EDP_NUMBER { get; set; }
        public string KEY_NUMBER { get; set; }
        public string styleNo { get; set; }
        public string Description { get; set; }
        public string Quantity { get; set; }
        public string Unit { get; set; }
        public string ExFactoryDate { get; set; }
        public string DeliveryDate { get; set; }
        public string First_Mode { get; set; }
        public string Order_Rec_Date { get; set; }
        public string PCD { get; set; }
        public string ponumber { get; set; }
        public string MERCHANDISER { get; set; }
        public string PRODMERCHANDISER { get; set; }
        public int CountPOUpdation { get; set; }
        public string SMV { get; set; }
        public string IE_Cost { get; set; }
        public double SampleSMV { get; set; }
        public DateTime DtExFactoryDate { get; set; }
        public DateTime DtDeliveryDate { get; set; }
        public DateTime DtOrder_Rec_Date { get; set; }
        public DateTime DtPCD { get; set; }
        public string CUTTING { get; set; }
        public string SEWING { get; set; }
        public string EMBROIDERY { get; set; }
        public string OTHER { get; set; }        
        public string FINISHING { get; set; }
        public string WASHING { get; set; }
        public string PACKING { get; set; }
        public int ACCESSORYID { get; set; }
        public string ACCESSORY { get; set; }
        public string EFF { get; set; }
        public int BID { get; set; }
        public double Rate { get; set; }

     }
}
