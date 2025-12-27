using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class tblCadMarkerDetail
    {

        public int id { get; set; }
        [Required]
        [DisplayName("Key_number")]
        public string Key_number { get; set; }
     
        public string StyleIds { get; set; }
        public int Style_Ref_Id { get; set; }
        [Required]
        [DisplayName("Style")]
        public int StyleId { get; set; }
        [Required]
        [DisplayName("Fabric")]
        public int FabricId { get; set; }          
        [Required]
        [DisplayName("Print")]
        public int PrintId { get; set; }
        [Required]
        [DisplayName("Print")]
        public int ColourId { get; set; } 
        [Required]
        [DisplayName("Marker Type")]
        public string TypeOFMarker { get; set; }
        [Required]
        [DisplayName("Fabric Type")]
        public string FabricType { get; set; }
        public int MasterId { get; set; }

      
    }
}