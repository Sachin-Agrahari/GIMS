using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityClass
{
  public  class CutPlanRatio
  {
        public int ID { get; set; }
        public string DocketNo { get; set; }
        public string Ch_Ord_No { get; set; }
        public string Ch_Ord_Dt { get; set; }
        public int lineNo { get; set; }
        public int RatioS1 { get; set; }
        public int RatioS2 { get; set; }
        public int RatioS3 { get; set; }
        public int RatioS4 { get; set; }
        public int RatioS5 { get; set; }
        public int RatioS6 { get; set; }
        public int RatioS7 { get; set; }
        public int RatioS8 { get; set; }
        public int RatioS9 { get; set; }
        public int RatioS10 { get; set; }
        public int RatioS11 { get; set; }
        public int RatioS12 { get; set; }
        public int RatioS13 { get; set; }
        public int RatioS14 { get; set; }
        public int RatioS15 { get; set; }

        public int CutS1 { get; set; }
        public int CutS2 { get; set; }
        public int CutS3 { get; set; }
        public int CutS4 { get; set; }
        public int CutS5 { get; set; }
        public int CutS6 { get; set; }
        public int CutS7 { get; set; }
        public int CutS8 { get; set; }
        public int CutS9 { get; set; }
        public int CutS10 { get; set; }
        public int CutS11 { get; set; }
        public int CutS12 { get; set; }
        public int CutS13 { get; set; }
        public int CutS14 { get; set; }
        public int CutS15 { get; set; }

        public int ExtraQtyS1 { get; set; }
        public int ExtraQtyS2 { get; set; }
        public int ExtraQtyS3 { get; set; }
        public int ExtraQtyS4 { get; set; }
        public int ExtraQtyS5 { get; set; }
        public int ExtraQtyS6 { get; set; }
        public int ExtraQtyS7 { get; set; }
        public int ExtraQtyS8 { get; set; }
        public int ExtraQtyS9 { get; set; }
        public int ExtraQtyS10 { get; set; }
        public int ExtraQtyS11 { get; set; }
        public int ExtraQtyS12 { get; set; }
        public int ExtraQtyS13 { get; set; }
        public int ExtraQtyS14 { get; set; }
        public int ExtraQtyS15 { get; set; }


        public float LayerLength { get; set; }
        public float LayerNo { get; set; }
        public float NoOfPlies { get; set; }
        public float MarkerLength { get; set; }
        public float Width { get; set; }
        public float TotalMeter { get; set; }
        public int SizeType { get; set; }

       

        public List<BreakNoOfPliesdata> Breakdata { get; set; }

    }


    public class BreakNoOfPliesdata
    {
       public string No { get; set; }
       public string NoOfPliesQty { get; set; }
       public int editLayPlan { get; set; }
       public int lineNo { get; set; }
        public int CutPlanID { get; set; }
    }

    public class tblFabricRoll
    {
        public string Style { get; set; }
        public string KeyNumber { get; set; }
        public string Role_No { get; set; }
        public string Bale_No { get; set; }
        public string Lot_No { get; set; }
        public decimal Quantity { get; set; }
        public decimal Width { get; set; }
        public decimal LayersLength { get; set; }
        public decimal CPL_per { get; set; }
        public decimal Total_LayerLength { get; set; }
        public int NoOfLayers { get; set; }
        public int Style_FabID { get; set; }
        public string ChallanNo { get; set; }
        public int FabricID { get; set; }
        public int PrintID { get; set; }
        public int ColourID { get; set; }
        public int QualityID { get; set; }
        public string GrnNo { get; set; }
        public string LayerPlanNo { get; set; }
        public string SpeardingStartTime { get; set; }
        public string SpeardingEndTime { get; set; }
        public string CuttingStartTime { get; set; }
        public string CuttingEndTime { get; set; }
        public int SrNo { get; set; }
        public decimal PlyHeight { get; set; }
        public string CutterName { get; set; }
        public string SpreaderName { get; set; }
        public DateTime? SpeardingStartDTTM { get; set; }
        public DateTime? SpeardingEndDTTM { get; set; }
        public DateTime? CuttingStartDTTM { get; set; }
        public DateTime? CuttingEndDTTM { get; set; }
        public string UserName { get; set; }
        public string CompCode { get; set; }
        public int LineID { get; set; }
        public DateTime ConsumeDate { get; set; }
        public int Bale_id { get; set; }
        public int RollStyleID { get; set; }
        public bool EndBit { get; set; }
        public string EndBitRemark { get; set; }
    }


    public class ManageSpreaderCutterModel
    {
        public string Style { get; set; }
        public string PlyHeight { get; set; }
        public string RollStyleID { get; set; }
        public string LayerPlanNo { get; set; }

        // ===== Spreader =====
        public string SpreaderName { get; set; }
        public string SpeardingStartDTTM { get; set; }
        public string SpeardingEndDTTM { get; set; }
        public string SpeardingStartTime { get; set; }
        public string SpeardingEndTime { get; set; }

        // ===== Cutter =====
        public string CutterName { get; set; }
        public string CuttingStartDTTM { get; set; }
        public string CuttingEndDTTM { get; set; }
        public string CuttingStartTime { get; set; }
        public string CuttingEndTime { get; set; }

        // ===== Marker =====
        public string MarkerName { get; set; }
        public string MarkerStartDTTM { get; set; }
        public string MarkerEndDTTM { get; set; }
        public string MarkerStartTime { get; set; }
        public string MarkerEndTime { get; set; }
    }


}
