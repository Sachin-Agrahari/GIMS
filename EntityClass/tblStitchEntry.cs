using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EntityClass
{
 

    public class tblStitchEntry
    {
        public int id { get; set; }
        public DateTime ProdDate { get; set; }
        public DateTime Entry_DT { get; set; }
        public string N_CompCode { get; set; }
        public string CompCode { get; set; }
        public string Line_no { get; set; }
        public string LineAlias { get; set; }
        public string Key_Number { get; set; }
        public string Slot { get; set; }
        public string CurrentTimeSlot { get; set; }
        public int Qty { get; set; }
        public int TotalQty { get; set; }
        public int TotalLineQty { get; set; }
        public string Process { get; set; }
        public int Style { get; set; }
        public int Line { get; set; }
        public string Shift { get; set; }
        public int Party { get; set; }
        public int ColourID { get; set; }
        public int PrintID { get; set; }
        public string Descr { get; set; }
        public int ColourWise { get; set; }
        public int Hr_No { get; set; }
        public int HourNo { get; set; }
        public int Operator { get; set; }
        public int OTOperator { get; set; }
        public Nullable<float> OT_Hour { get; set; }
        public string Size { get; set; }
        public string ReasonReject { get; set; }
        public string ReasonRemark { get; set; }
        public int Stype { get; set; }
        public int Pass { get; set; }
        public int Alter { get; set; }
        public int AlterPass { get; set; }
        public int Reject { get; set; }
        public int StitchActive { get; set; }
        public string[] AlterReasonS { get; set; }
        public string AlterReason { get; set; }
        public string AlterRemark { get; set; }
        public string AlterFileName { get; set; }

        public string Buyer { get; set; }
        public string StyleNo { get; set; }
        public string Colour { get; set; }
        public string Print { get; set; }
        public string UserName { get; set; }
        public string RemarkText { get; set; }

        public string AlterimageData { get; set; }
        public string RejectimageData { get; set; }

        public string AlterPassFileName { get; set; }
        public string AlterPassimageData { get; set; }
        
        public Nullable<int> AlterID { get; set; }
        public Nullable<int> AlterComplete { get; set; }
        public string LoginType { get; set; }
        public string OBOperation { get; set; }

        public string OperatorCode { get; set; }
        public string OperatorName { get; set; }

        public float DHU { get; set; }

        public HttpPostedFileBase GarmentImage {get;set;}

        public List<tblSize> ListSize { get; set; }
        public List<tblColour> ListColour { get; set; }
        public List<String> ListReasonReject { get; set; }

        public DateTime AlterPassDate { get; set; }
    }
}