using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EntityClass
{
    public class PPCEntity
    {
        public string buyer { get; set; }
        public string EDP_NUMBER { get; set; }
        public string styleNo { get; set; }
        public string Description { get; set; }
        public string Quantity { get; set; }
        public string Unit { get; set; }
        public DateTime ExFactoryDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string First_Mode { get; set; }
        public DateTime Order_Rec_Date { get; set; }
        public DateTime PCD { get; set; }
        public string ponumber { get; set; }
        public string MERCHANDISER { get; set; }
        public string PRODMERCHANDISER { get; set; }
        public int PPCCount { get; set; }
        public double SMV { get; set; }
        public string KEY_NUMBER { get; set; }
        public string item { get; set; }
        public string process { get; set; }
        public string UOM { get; set; }
        public decimal Total_Qty { get; set; }
        public double  RequiRase { get; set; }
        public double  Req_To_Be_Made { get; set; }
        public double  ordered_qty { get; set; }
        public double poRaised { get; set; }
        public string PURCHASETYPE { get; set; }
        public bool bomclose { get; set; }
        public int reqclose { get; set; }
        public string reqno { get; set; }
        public int reqUOM { get; set; }
        public int buyerid { get; set; }
        public int styleid  { get; set; }
        public int sizeid { get; set; }
        public int colorid  { get; set; }
        public int accessoryid { get; set; }
        public int unitid { get; set; }
        public int typeid { get; set; }
        public int printid { get; set; }
        public int fabricid { get; set; }
        public int quality { get; set; }
        public DateTime po_date { get; set; }
        public int reqid { get; set; }
        public double EDP_WISE_RATE { get; set; }
        public string Approx { get; set; }
        public string Fab_Type { get; set; }
        public DateTime ProdEndDt { get; set; }
        public DateTime ML_PCD { get; set; }
        public DateTime ExCountryDate { get; set; }
        public string currency { get; set; }
    }
}
