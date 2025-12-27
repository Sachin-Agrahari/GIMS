using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class tblConsumptionSheetData
    {

        public int id { get; set; }
        [Required]
        [DisplayName("Key_number")] 
        public string Key_number { get; set; }
        public string BuyerName { get; set; }
        public string StyleNo { get; set; }
        public string Item { get; set; }

        public int OrderQty { get; set; }
        public int RecQty { get; set; }
        public int BalQty { get; set; }

        [Required]
        [DisplayName("StyleID")] 
        public int StyleID { get; set; }

        public int FabricID { get; set; }
        public Nullable<int> PrintID { get; set; }
        public Nullable<int> ColourID { get; set; }
        public Nullable<int> QualityID { get; set; }
        public string Process { get; set; }

        [Required]
        [DisplayName("Sampling Width (inch)")]
        public Nullable<float> Sampling_Width_inch { get; set; }
        [Required]
        [DisplayName("Sampling Width (CM)")]
        public Nullable<float> Sampling_Width_CM { get; set; }
        [Required]
        [DisplayName("Sampling Avg.")]
        public Nullable<float> Sampling_Avg { get; set; }

        [Required]
        [DisplayName("Sampling Wastage")]
        public Nullable<float> Sampling_Wastage { get; set; }
        
        [Required]
        [DisplayName("Sampling CPL/Shrink")]
        public Nullable<float> Sampling_CPL_Shrink { get; set; }


        [DisplayName("Sampling Total Avg.")]
        public Nullable<float> Sampling_Total_Avg { get; set; }


        [Required]
        [DisplayName("Docket Width (inch)")]
        public Nullable<float> Docket_Width_inch { get; set; }

        [Required]
        [DisplayName("Docket Width (CM)")]
        public Nullable<float> Docket_Width_CM { get; set; }

        [Required]
        [DisplayName("Docket Avg.")]
        public Nullable<float> Docket_Avg { get; set; }

        [Required]
        [DisplayName("Docket Wastage")]
        public Nullable<float> Docket_Wastage { get; set; }

        [Required]
        [DisplayName("Docket CPL/Shrink")]
        public Nullable<float> Docket_CPL_Shrink { get; set; }

       
        [DisplayName("Docket Total Avg.")]
        public Nullable<float> Docket_Total_Avg { get; set; }

        [Required]
        [DisplayName("Cutting Width (inch)")]
        public Nullable<float> Cutting_Width_inch { get; set; }
        [Required]
        [DisplayName("Cutting Width (cm)")]
        public Nullable<float> Cutting_Width_CM { get; set; }

        [Required]
        [DisplayName("Cutting Avg")]
        public Nullable<float> Cutting_Avg { get; set; }

        [Required]
        [DisplayName("Cutting Wastage")]
        public Nullable<float> Cutting_Wastage { get; set; }

        [Required]
        [DisplayName("Cutting CPL/Shrink")]
        public Nullable<float> Cutting_CPL_Shrink { get; set; }


        [DisplayName("Cutting Total Avg.")]
        public Nullable<float> Cutting_Total_Avg { get; set; }

        public Nullable<float> ExcessShort { get; set; }
        public Nullable<float> CadCount { get; set; }

        public Nullable<float> Extra_Cut_per { get; set; }
        public Nullable<float> AS_Per_Fabric { get; set; }
        public string GrnStatus { get; set; }

        public Nullable<DateTime> EntryDate { get; set; }
        public string EnterdBy { get; set; }
        public DateTime DTTMDate { get; set; }
        public string UpdatedBy { get; set; }

        public Nullable<bool> ApprovedStatus { get; set; }
        public string ApprovedBy { get; set; }
        public DateTime ApprovedDateTime { get; set; }

        public DateTime Final_Ship_Date { get; set; }

        public DateTime Delivery_Date { get; set; }

    }
}