using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EntityClass
{
    public class tblFabric_4_point
    {
        public int id { get; set; }
        public int bale_id { get; set; }
        public int Report { get; set; }
        public string GRN_No { get; set; }
        public string baleNo { get; set; }
        public string LotNo { get; set; }
        public string Fabric_length { get; set; }
        public string Fabric_RollNum { get; set; }
        public int Fabric_DefectPoint { get; set; }
        public int StyleId { get; set; }
        public int FabricID { get; set; }
        public int colorID { get; set; }
        public int printID { get; set; }

        public int AccessoryId { get; set; }
        public int TypeId { get; set; }
        public int SizeId { get; set; }
        public string MatType { get; set; }

        public string colorName { get; set; }
        public int DefectPoint_ID { get; set; }
        public int[] DefectPoint_IDs { get; set; }
        public string UserName { get; set; }

        public string Rolllength { get; set; }
        public string ActualRolllength { get; set; }

        public string OrderedWidth { get; set; }
        public string ActualWidth { get; set; }
        public string AvgWidth { get; set; }      
        public string OrderedGSM { get; set; }
        public string ActualGSM { get; set; }
        public string GSM_Aw { get; set; }

        public string OrderedLFold { get; set; }
        public string ActualLFold { get; set; }
        
        public string CutWidthStart { get; set; }
        public string CutWidthMid { get; set; }
        public string CutWidthEnd { get; set; }

        public string CSVStart { get; set; }
        public string CSVMid { get; set; }
        public string CSVEnd { get; set; }

        public string LSVStart { get; set; }
        public string LSVMid { get; set; }
        public string LSVEnd { get; set; }

        public string Bowing { get; set; }
        public string Bowing_Print { get; set; }
        public string Skewing { get; set; }
        public string Position { get; set; }
        public string Location { get; set; }

        public string Defect_Location_Length { get; set; }
        public string Defect_Location_Width { get; set; }
        public string Defect_Position { get; set; }

        public string CSVariation { get; set; }
        public string ColorMatch { get; set; }
        public string ShadeLot { get; set; }
        public string HandFeel { get; set; }


        public string Remark { get; set; }
        public string DefectName { get; set; }

        public string CheckedLength { get; set; }
        public string passFail { get; set; }
        public string closedBy { get; set; }
        public string CompCode { get; set; }
        public string RefNo { get; set; }

        public int NoOfDefect { get; set; }
        public float cutWaste { get; set; }

        public float TotalPoint { get; set; }
        public int GrnWise { get; set; }

        public string LoginType { get; set; }
    }


    public class RemovalPoints
    {
        public string BuyerID { get; set; }
        public string StyleID { get; set; }
        public string KeyNo { get; set; }
        public string FabricID { get; set; }
        public string ColorID { get; set; }
        public string PrintID { get; set; }
        public string QualityID { get; set; }
        public string AccessoryID { get; set; }
        public string SizeID { get; set; }
        public string TypeID { get; set; }
        public string BaleNo { get; set; }
        public string LotNo { get; set; }
        public string DefectType { get; set; }
        public string DefectName { get; set; }
        public string Mattype { get; set; }
   
        public int DefectPoint_1 { get; set; }
        public int DefectPoint_2 { get; set; }
        public int DefectPoint_3 { get; set; }
        public int DefectPoint_4 { get; set; }
    }


    public class LabEntry
    {
        public string Bale_Id { get; set; }
        public string BaleNo { get; set; }
        public string LotNo { get; set; }
        public string GsmAw_Required { get; set; }
        public string CSVStart { get; set; }
        public string CSVEnd { get; set; }
        public string Bowing { get; set; }
        public string Bowing_Print { get; set; }
        public string Cf_Dry { get; set; }
        public string Cf_Wet { get; set; }
        public string Tourqing_Ac { get; set; }
        public string LSVStart { get; set; }
        public string LSVEnd { get; set; }
        public string Ph { get; set; }
        public string Gsm_Bw { get; set; }
        public string GSM_Aw { get; set; }
        public string Tourqing_Bd { get; set; }
        public string DefectImageData { get; set; }
        public string ShrinkageLength { get; set; }
        public string ShrinkageWidth { get; set; }
    }

}