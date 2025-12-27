using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Vgems_WebApi.Models
{
    public class Inspection
    {
        public string BuyerName { get; set; }
        public string BuyerID { get; set; }
        public string StyleName { get; set; }
        public string StyleID { get; set; }
        public string Lineno { get; set; }
        public string LineID { get; set; }
        public string Qty { get; set; }
        public string InchargeName { get; set; }
        public string QA { get; set; }
        public string K_P { get; set; }
        public string Audit_Qty { get; set; }
        public string Audit_Pull { get; set; }
        public string Spec { get; set; }
        public string Result_Pass { get; set; }
        public string Fail { get; set; }
        public string ALT { get; set; }
        public string Visual { get; set; }
        public string ReAudit { get; set; }
        public string PassQty { get; set; }
        public string TypeOfDefect { get; set; }
        public string CommonDefectOfTheDay { get; set; }
        public string Date { get; set; }
        public string Compcode { get; set; }
        public string Key_Number { get; set; }

    }
}