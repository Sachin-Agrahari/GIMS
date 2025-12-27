using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class RequiredIfAttribute : ValidationAttribute
    {
        public string PropertyName { get; set; }
        public object Value { get; set; }

        public RequiredIfAttribute(string propertyName, object value, string errorMessage = "")
        {
            PropertyName = propertyName;
            ErrorMessage = errorMessage;
            Value = value;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var instance = validationContext.ObjectInstance;
            var type = instance.GetType();
            var proprtyvalue = type.GetProperty(PropertyName).GetValue(instance, null);
            if (proprtyvalue.ToString() == Value.ToString() && value == null)
            {
                return new ValidationResult(ErrorMessage);
            }
            return ValidationResult.Success;
        }
    }

    public class tblCadMarkerMaster
    {

        public Nullable<int> id { get; set; }
        [Required]
        [DisplayName("Key_number")]
        public string Key_number { get; set; }

        public string StyleIds { get; set; }
        [Required]
        [DisplayName("Style")]
        public virtual int[] StyleId { get; set; }

        //[Required]
        [RequiredIf(nameof(MatType), "F", ErrorMessage = "Select Fabric")]
        [DisplayName("Fabric")]
        public Nullable<int> FabricId { get; set; }


        public string PrintIds { get; set; }
         
        [DisplayName("Print")]
        public virtual int[] PrintId { get; set; }


        public string ColourIds { get; set; }
      
        [DisplayName("Colour")]
        public virtual int[] ColourId { get; set; }

        public string MatType { get; set; }
        [RequiredIf(nameof(MatType), "A", ErrorMessage = "Select Accessory")]
        public Nullable<int> AccessoryId { get; set; }

       // public Nullable<int> AccTypeId { get; set; }

        public string AccTypeIds { get; set; }
        [DisplayName("Colour")]
        public virtual int[] AccTypeId { get; set; }

        public Nullable<int> SizeId { get; set; }

        public Nullable<int> Style_Ref_Id { get; set; }
        [Required]
        [DisplayName("Width")]
        public double Cut_Width { get; set; }
        [Required]
        [DisplayName("Layer Lengh")]
        public double Layer_Lengh { get; set; }
        [Required]
        public double Avg { get; set; }
        public double Wastage { get; set; }
        public Nullable<double> Shrinkage { get; set; }
        [Required]
        public double Total { get; set; }

        [DisplayName("Description")]
        public string Descr { get; set; }

        public string Remarks { get; set; }
        [Required]
        public string UOM { get; set; }

        [Required]
        [DisplayName("Marker Type")]
        public string TypeOFMarker { get; set; }

        [RequiredIf(nameof(MatType), "F", ErrorMessage = "Select Fabric Type")]
        [DisplayName("Fabric Type")]
        public string FabricType { get; set; }

        public string AttachFile { get; set; }

        public string AddUser { get; set; }
        public Nullable<DateTime> AddDate { get; set; }

        public string EditUser { get; set; }
        public Nullable<DateTime> DTTM { get; set; }

        [DisplayName("Booking Avg")]
        public bool Booking_Avg { get; set; }

        [DisplayName("Confirm CAD")]
        public bool Approved_Status { get; set; }

        public string Approved_By { get; set; }

        public Nullable<DateTime> Approved_DTTM { get; set; }

        //public int? MasterId { get; set; }

        //public virtual ICollection<tblCadMarkerDocument> tblCadMarkerDocument_MasterId { get; set; }

    }
}