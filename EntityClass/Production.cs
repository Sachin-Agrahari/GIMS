using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityClass
{
    public class ProductionEntrySizeWise
    {
        public string lbl_OrderNo { get; set; }
        public string Date { get; set; }
        public string Premises { get; set; }
        public string LineNo { get; set; }
        public string lbledpno { get; set; }
        public string Process_code { get; set; }
        public string pr_ordercode { get; set; }
        public string pr_recieveall { get; set; }
        public string remark { get; set; }
        public string Floor { get; set; }


        public int Hour { get; set; }
        public float Fin_Width { get; set; }
        public int lblSizeID { get; set; }
        public float lbl_RevisedCutAvg { get; set; }
        public int ddl_CutUom { get; set; }
        public int Fabric { get; set; }
        public int Quality { get; set; }
        public float ddl_EndPalla { get; set; }
        public float Cpl_Wastage { get; set; }
        public int Dep_ID { get; set; }
        public string lbl_StyleID { get; set; }
        public int lbl_ColorID { get; set; }
        public int lbl_PrintID { get; set; }
        public int txt_CurrentQty1 { get; set; }
        public int txt_CurrentQty2 { get; set; }
        public int txt_CurrentQty3 { get; set; }
        public int txt_CurrentQty4 { get; set; }
        public int txt_CurrentQty5 { get; set; }
        public int txt_CurrentQty6 { get; set; }
        public int txt_CurrentQty7 { get; set; }
        public int txt_CurrentQty8 { get; set; }
        public int txt_CurrentQty9 { get; set; }
        public int txt_CurrentQty10 { get; set; }
        public int txt_CurrentQty11 { get; set; }
        public int txt_CurrentQty12 { get; set; }
        public int txt_CurrentQty13 { get; set; }
        public int txt_CurrentQty14 { get; set; }
        public int txt_CurrentQty15 { get; set; }
        public int lblfabid { get; set; }
        public int lblqualityId { get; set; }
        public int lblProcessFabric { get; set; }
        public float txtFinalAvg { get; set; }
        public float txtWastage { get; set; }
        public int lblpunitid { get; set; }
        public int lblunitId { get; set; }
    }

    public class FinalSaveFabricAvgData
    {
        public string lbl_OrderNo { get; set; }
        public string lbl_Style { get; set; }
        public string Date { get; set; }
        public string Premises { get; set; }
        public string LineNo { get; set; }
        public string lbledpno { get; set; }
        public string Process_code { get; set; }
        public string pr_ordercode { get; set; }
        public string pr_recieveall { get; set; }
        public string remark { get; set; }
        public string Floor { get; set; }
        public string Style_Fab_ID_ { get; set; }
        public string Type { get; set; }
        public string TotalTagValue { get; set; }
        public string lbl_StyleID { get; set; }
        public string LayerNo { get; set; }




        public int Hour { get; set; }
        public float Fin_Width { get; set; }
        public int lblSizeID { get; set; }
        public float lbl_RevisedCutAvg { get; set; }
        public int ddl_CutUom { get; set; }
        public int Fabric { get; set; }
        public int Quality { get; set; }
        public float ddl_EndPalla { get; set; }
        public int Cpl_Wastage { get; set; }
        public int Dep_ID { get; set; }
        public int lbl_ColorID { get; set; }
        public int lbl_PrintID { get; set; }
        public int lblfabid { get; set; }
        public int lblqualityId { get; set; }
        public int lblProcessFabric { get; set; }
        public int lblcutuom { get; set; }
        public float txtFinalAvg { get; set; }
        public float txtWastage { get; set; }
        public int lblpunitid { get; set; }
        public int lblunitId { get; set; }


        public List<TagRollsdata> tagrolsdata { get; set; }
    }

    public class FinalSaveFabricAvgDataRequest
    {
        public List<FinalSaveFabricAvgData> Finaldata { get; set; }
    }

    public class TagRollsdata
    {
        public string RoelNo { get; set; }
        public string baleNo { get; set; }
        public string LotNo { get; set; }
        public string Quantity { get; set; }
        public string UsedMtr { get; set; }
        public string LeftLayer { get; set; }
        public string LayersLength { get; set; }
        public string NoOfLayers { get; set; }
        public string Style_Fab_ID { get; set; }
        public int RollStyleID { get; set; }
        public int PrintID { get; set; }
        public int FabricID { get; set; }
        public int ColourID { get; set; }
        public int QualityID { get; set; }
        public string GrnNo { get; set; }
        public string LayerPlanNo { get; set; }
        public string Width { get; set; }

        public string SpeardingStartTime { get; set; }
        public string SpeardingEndTime { get; set; }
        public string CuttingStartTime { get; set; }
        public string CuttingEndTime { get; set; }


        public string PlyHeight { get; set; }
        public string CutterName { get; set; }
        public string SpreaderName { get; set; }



        public int SrNo { get; set; }

    }

    public class InspectionBooking
    {
        public string StyleName { get; set; }
        public string Ponumber { get; set; }
        public string ColourName { get; set; }
        public string PrintName { get; set; }
        public int Qty { get; set; }
        public DateTime InspectionDate { get; set; }
        public string InspectionID { get; set; }
        public string Inspector { get; set; }
        public string InspectionType { get; set; }
        public string KeyNumber { get; set; }
        public int StyleID { get; set; }
    }
}
