using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Vgems_WebApi.Models
{
    public class Fabric_Yarn_Ledger
    {
        public string DataId { get; set; }
        public string DataValue { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string GroupBy { get; set; }
        public string Party { get; set; }
        public string Fabric { get; set; }
        public string Quality { get; set; }
        public string Process { get; set; }
        public string CompCode { get; set; }
        public string Type { get; set; }
        public string WithZero { get; set; }
        public string ItemType { get; set; }
        public string Status { get; set; }
        public string PO_No { get; set; }
        public string SortPONo { get; set; }
        public string WithoutLiability { get; set; }
        public string Key_Number { get; set; }
        public string Liability { get; set; }
        public string PartyType { get; set; }
    }


}