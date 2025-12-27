using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class tblCadMarkerDocument
    {

        [Required]
        [DisplayName("Key_number")]
        public string Key_number { get; set; }

        public int ID { get; set; }

        public int Row_ID { get; set; }
        public string FileName { get; set; }
        public string Column_1 { get; set; }
        public string Column_2 { get; set; }

        public Nullable<int> MasterId { get; set; }

       // public virtual tblCadMarkerMaster CadMarkerMaster_Id { get; set; }
 
    }
}