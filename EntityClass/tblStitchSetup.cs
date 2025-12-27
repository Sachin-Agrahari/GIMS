using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EntityClass
{

    public class tblStitchSetup
    {
        public int id { get; set; }
        public DateTime ProdDate { get; set; }
        public DateTime DTTM { get; set; }
        public string CompCode { get; set; }
        public int LineId { get; set; }
        public int StyleId { get; set; }
        public string Operation { get; set; }
        public string OperatorCode { get; set; }
        public string MachineCode { get; set; }
        public string LoginType { get; set; }
        public string LoginCode { get; set; }
        public int PrintID { get; set; }
        public int ColorID { get; set; }
        public string RefNo { get; set; }
        public string Descr { get; set; }
        public string KeyNumber { get; set; }
        public int PartyID { get; set; }

    }
}