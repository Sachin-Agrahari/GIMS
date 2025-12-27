using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;

namespace DataAccess
{
    public class BOM
    {

        public List<tblFabric> GetBOMFabric(string KEY_NUMBER, string fabricType, string StyleId)
        {
            string MS_LoginName = HttpContext.Current.Session["LoginName"].ToString();
            DataSet ds = new DataSet();

            string str = "    Select F.id,F.FABRIC from Ol_Material_Requirement MR  ";
            str += "  Left join Style_fabric SF on SF.id = MR.Fab_Acc_ID ";
            str += " Left join Export_Order_Detail EOD on MR.Edp_Number = EOD.EDP_NUMBER ";
            str += " Left Join FABRIC F on F.id = MR.Fabric  ";
            str += " where MR.Key_Number = '" + KEY_NUMBER + "'  and MR.MatType ='F' ";
            if (StyleId != "")
                str += " and EOD.STYLE in (Select item from dbo.split('" + StyleId + "',',')) ";
            if (fabricType != "")
                str += "and fabric_type='" + fabricType + "' ";

            str += " Group by  F.id,F.FABRIC ";
            str += " ORder by F.FABRIC ";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            List<tblFabric> _fabric = new List<tblFabric>();

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _fabric.Add(new tblFabric
                {
                    id = Convert.ToInt32(dr["id"].ToString()),
                    FABRIC = dr["FABRIC"].ToString()
                });
            }
            return _fabric;
        }

        public List<En_Accessory> GetBOMAccessory(string KEY_NUMBER, string Accessory, string StyleId, int ShrinkWindow)
        {
            string MS_LoginName = HttpContext.Current.Session["LoginName"].ToString();
            DataSet ds = new DataSet();

            string str = "    Select A.id,A.Accessory,A.ShrinkAllow from Ol_Material_Requirement MR  ";
            str += "  Left join Style_Accessory   SA   on SA.id = MR.Fab_Acc_ID ";
            str += " Left join Export_Order_Detail EOD on MR.Edp_Number = EOD.EDP_NUMBER ";
            str += " Left Join Accessory A on A.id = MR.Accessory  ";
            str += " where MR.Key_Number = '" + KEY_NUMBER + "'  and MR.MatType ='A' ";
            if (StyleId != "")
                str += " and EOD.STYLE in (Select item from dbo.split('" + StyleId + "',',')) ";
            if (Accessory != "")
                str += "and A.id ='" + Accessory + "' ";

            if (ShrinkWindow == 1)
                str += "and A.ShrinkWindow ='" + ShrinkWindow + "' ";

            str += " Group by A.id,A.Accessory,A.ShrinkAllow  ";
            str += " ORder by A.Accessory ";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            List<En_Accessory> _Accessory = new List<En_Accessory>();

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _Accessory.Add(new En_Accessory
                {
                    id = Convert.ToInt32(dr["id"].ToString()),
                    Accessory = dr["Accessory"].ToString(),
                    ShrinkAllow = CommonModule.ConvertStringToFloat(dr["ShrinkAllow"].ToString())
                });
            }
            return _Accessory;
        }

        public List<tblType> GetBOMAccessoryType(string KEY_NUMBER, string Accessory, string StyleId)
        {
            string MS_LoginName = HttpContext.Current.Session["LoginName"].ToString();
            DataSet ds = new DataSet();

            string str = "    Select T.id,T.TYPE from Ol_Material_Requirement MR  ";
            str += "  Left join Style_Accessory   SA   on SA.id = MR.Fab_Acc_ID ";
            str += " Left join Export_Order_Detail EOD on MR.Edp_Number = EOD.EDP_NUMBER ";
            str += " inner Join [Type] T on T.id = MR.AccType  ";
            str += " where MR.Key_Number = '" + KEY_NUMBER + "'  and MR.MatType ='A' ";
            if (StyleId != "")
                str += " and EOD.STYLE in (Select item from dbo.split('" + StyleId + "',',')) ";

            str += "and MR.Accessory ='" + Accessory + "' ";

            str += " Group by  T.id,T.TYPE  ";
            str += " ORder by T.TYPE  ";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            List<tblType> _Type = new List<tblType>();

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _Type.Add(new tblType
                {
                    id = Convert.ToInt32(dr["id"].ToString()),
                    TYPE = dr["TYPE"].ToString()
                });
            }
            return _Type;
        }

        public List<tblSize> GetBOMAccessorySize(string KEY_NUMBER, string Accessory, string Type, string StyleId)
        {
            string MS_LoginName = HttpContext.Current.Session["LoginName"].ToString();
            DataSet ds = new DataSet();

            string str = "    Select S.id,S.SIZEs from Ol_Material_Requirement MR  ";
            str += "  Left join Style_Accessory   SA   on SA.id = MR.Fab_Acc_ID ";
            str += " Left join Export_Order_Detail EOD on MR.Edp_Number = EOD.EDP_NUMBER ";
            str += " inner Join [SIZE1] S on S.id = MR.SizeID  ";
            str += " where MR.Key_Number = '" + KEY_NUMBER + "'  and MR.MatType ='A' ";
            if (StyleId != "")
                str += " and EOD.STYLE in (Select item from dbo.split('" + StyleId + "',',')) ";

            str += "and MR.Accessory ='" + Accessory + "' ";
            if (Type != "")
                str += "and MR.AccType ='" + Type + "' ";

            str += " Group by  S.id,S.SIZEs  ";
            str += " ORder by S.SIZEs  ";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            List<tblSize> _Size = new List<tblSize>();

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _Size.Add(new tblSize
                {
                    id = Convert.ToInt32(dr["id"].ToString()),
                    Size = dr["SIZEs"].ToString()
                });
            }
            return _Size;
        }


        public List<tblPrint> GetBOMPrint(string KEY_NUMBER, string fabricType, string StyleId, int? FabricId)
        {
            string MS_LoginName = HttpContext.Current.Session["LoginName"].ToString();
            DataSet ds = new DataSet();

            string str = "    Select  isnull(P.id,0) id,isnull(P.[Print],'-No Print-') [Print]  from Ol_Material_Requirement MR  ";
            str += "  Left join Style_fabric SF on SF.id = MR.Fab_Acc_ID ";
            str += " Left join Export_Order_Detail EOD on MR.Edp_Number = EOD.EDP_NUMBER ";
            str += " Left Join [PRINT] P on P.id = MR.[Print] ";
            str += " where MR.Key_Number = '" + KEY_NUMBER + "' and MR.MatType ='F' and  MR.[Print] is not null ";
            if (StyleId != "")
                str += " and EOD.STYLE in (Select item from dbo.split('" + StyleId + "',',')) ";

            if (fabricType != "")
                str += "and fabric_type='" + fabricType + "' ";

            if (FabricId != null)
                str += " and MR.Fabric = " + FabricId + " ";

            str += " Group by   isnull(P.id,0) ,isnull(P.[Print],'-No Print-') ";
            str += " Order by   case when isnull(P.id,0)  = 0 then 0 else 1 end,isnull(P.[Print],'-No Print-') ";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            List<tblPrint> _print = new List<tblPrint>();

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _print.Add(new tblPrint
                {
                    id = Convert.ToInt32(dr["id"].ToString()),
                    Print = dr["Print"].ToString()
                });
            }
            return _print;
        }

        public List<tblColour> GetBOMColour(string KEY_NUMBER, string fabricType, string StyleId, int? FabricId, string PrintId)
        {
            string MS_LoginName = HttpContext.Current.Session["LoginName"].ToString();
            DataSet ds = new DataSet();

            string str = "    Select isnull(C.id,0) id,isnull(C.Name,'-No Colour-') Name from Ol_Material_Requirement MR  ";
            str += "  Left join Style_fabric SF on SF.id = MR.Fab_Acc_ID ";
            str += " Left join Export_Order_Detail EOD on MR.Edp_Number = EOD.EDP_NUMBER ";
            str += " Left Join Colour C on C.id = MR.Colour ";
            str += " where MR.Key_Number = '" + KEY_NUMBER + "' and MR.MatType ='F' and isnull(MR.Colour,0) >= 0 ";
            if (StyleId != "")
                str += " and EOD.STYLE in (Select item from dbo.split('" + StyleId + "',',')) ";

            if (fabricType != "")
                str += "and fabric_type='" + fabricType + "' ";

            if (FabricId != null)
                str += " and MR.Fabric = " + FabricId + " ";

            if (PrintId != "")
                str += " and MR.[Print] in (Select item from dbo.split('" + PrintId + "',','))  ";

            str += " Group by  C.id,C.Name ";
            str += " Order by case when isnull(C.id,0)  = 0 then 0 else 1 end, C.Name ";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            List<tblColour> _Colour = new List<tblColour>();

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _Colour.Add(new tblColour
                {
                    id = Convert.ToInt32(dr["id"].ToString()),
                    NAME = dr["Name"].ToString()
                });
            }
            return _Colour;
        }

        public List<tblQuality> GetBOMQuality(string KEY_NUMBER, string fabricType, string StyleId, int? FabricId, string PrintId, string ColourId)
        {
            string MS_LoginName = HttpContext.Current.Session["LoginName"].ToString();
            DataSet ds = new DataSet();

            string str = "    Select Q.id,Q.Quality from Ol_Material_Requirement MR  ";
            str += "  Left join Style_fabric SF on SF.id = MR.Fab_Acc_ID ";
            str += " Left join Export_Order_Detail EOD on MR.Edp_Number = EOD.EDP_NUMBER ";
            str += " Left Join Quality Q on Q.id = MR.Quality ";
            str += " where MR.Key_Number = '" + KEY_NUMBER + "' and MR.MatType ='F' ";
            if (StyleId != "")
                str += " and EOD.STYLE in (Select item from dbo.split('" + StyleId + "',',')) ";

            if (fabricType != "")
                str += "and fabric_type='" + fabricType + "' ";

            if (FabricId != null)
                str += " and MR.Fabric = " + FabricId + " ";

            if (PrintId != "")
                str += " and MR.[Print] = (Select item from dbo.split('" + PrintId + "',','))  ";

            if (ColourId != "")
                str += " and MR.Colour = (Select item from dbo.split('" + ColourId + "',','))  ";

            str += " Group by   Q.id,Q.Quality ";
            str += " Order by  Q.Quality ";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            List<tblQuality> _quality = new List<tblQuality>();

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _quality.Add(new tblQuality
                {
                    Id = Convert.ToInt32(dr["id"].ToString()),
                    QUALITY = dr["Quality"].ToString()
                });
            }
            return _quality;
        }

        public void MaterialConsumptionApprovalSave(En_BOM _bom, string type)
        {
            string str = " ";
            if (type == "M")
            {
                var MerchantType = "";
                // if (_bom.MerchantType == "FABRIC PROCESSED")
                MerchantType = "Y";
                str = " update ol_Material_revised_approval Set MerchantStatus='" + _bom.MerchantStatus + "',MerchantDTTM=GetDate(),MerchantType='" + MerchantType + "',MerchantRemark='" + _bom.MerchantRemark + "'  where id = " + _bom.BOM_id;
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            }
            if (type == "F")
            {
                var FabricType = "";
                if (_bom.FabricStatus == "FABRIC PROCESSED")
                    FabricType = "N";
                str = " update ol_Material_revised_approval Set FabricDTTM=GetDate(),FabricStatus='" + _bom.FabricStatus + "',FabricType='" + FabricType + "',FabricRemark='" + _bom.FabricRemark + "' where id = " + _bom.BOM_id;
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            }
            str = "   insert into ol_Material_revised_approval_log ";
            str += "  Select* from ol_Material_revised_approval where id = " + _bom.BOM_id;
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
        }

        public List<En_BOM> MaterialConsumptionApprovalList(string Key_number, string user, string MatType)
        {
            // string MS_LoginName = HttpContext.Current.Session["LoginName"].ToString();
            DataSet ds = new DataSet();

            string str = " Sp_CompairReq '" + Key_number + "','" + MatType + "'  ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            List<En_BOM> _buyerorder = new List<En_BOM>();

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _buyerorder.Add(new En_BOM
                {
                    BOM_id = Convert.ToInt32(dr["id"].ToString()),
                    Key_number = dr["Key_Number"].ToString(),
                    StyleNo = dr["STYLENO"].ToString(),
                    TotalOrderQty = Convert.ToInt32(dr["TotalOrderQty"].ToString()),
                    CancelQty = Convert.ToInt32(dr["CancelQty"].ToString()),
                    OrderQty = Convert.ToInt32(dr["OrderQty"].ToString()),
                    Item = dr["ItemName"].ToString(),
                    Process = dr["Process"].ToString(),
                    UOM = dr["UNITS"].ToString(),
                    MatType = dr["MatType"].ToString(),
                    StyleId = CommonModule.ConvertStringToInt(dr["Style"].ToString()),
                    style_fab_id = CommonModule.ConvertStringToInt(dr["style_fab_id"].ToString()),
                    FabricId = CommonModule.ConvertStringToInt(dr["Fabric"].ToString()),
                    ColourId = CommonModule.ConvertStringToInt(dr["Colour"].ToString()),
                    PrintId = CommonModule.ConvertStringToInt(dr["print"].ToString()),
                    QualityID = CommonModule.ConvertStringToInt(dr["QUALITY"].ToString()),
                    Matavg = CommonModule.ConvertStringToFloat(dr["Matavg"].ToString()),
                    LastRequired_QTY = CommonModule.ConvertStringToFloat(dr["LastRequired"].ToString()),
                    LastExtra_Per = CommonModule.ConvertStringToFloat(dr["LastExtra_per"].ToString()),

                    Extra_Per = CommonModule.ConvertStringToFloat(dr["NewExtra_per"].ToString()),
                    Required_QTY = CommonModule.ConvertStringToFloat(dr["CurrentRequired"].ToString()),
                    Requisition_Qty = CommonModule.ConvertStringToFloat(dr["ReqQty"].ToString()),
                    PO_Qty = CommonModule.ConvertStringToFloat(dr["PoQty"].ToString()),

                    Accessory = CommonModule.ConvertStringToInt(dr["Accessory"].ToString()),
                    Type = CommonModule.ConvertStringToInt(dr["Type"].ToString()),
                    Size = CommonModule.ConvertStringToInt(dr["Size"].ToString()),

                    FabricStatus = dr["FabricStatus"].ToString(),
                    FabricRemark = dr["FabricRemark"].ToString(),
                    MerchantStatus = dr["MerchantStatus"].ToString(),
                    MerchantRemark = dr["MerchantRemark"].ToString(),

                    ExtraPoPer = CommonModule.ConvertStringToFloat(dr["ExtraPoPer"].ToString()),
                    ExtraPoQty = CommonModule.ConvertStringToFloat(dr["ExtraPoQty"].ToString()),
                    ExtraPoAmount = CommonModule.ConvertStringToFloat(dr["ExtraPoAmount"].ToString()),

                });
            }


            return _buyerorder;
        }

        public List<En_BOM> StyleBOMList(string Key_number, string MatType)
        {
            // string MS_LoginName = HttpContext.Current.Session["LoginName"].ToString();
            DataSet ds = new DataSet();

            string str = " Select MR.MatType, S.STYLENO, MR.Key_Number,A.Accessory + ' '+ isnull(T.Type,'') + ' ' + isnull(SZ.SIZEs,'')  + ' ' + isnull(C.NAME,'') Item ,SA.consumption,sum(MR.ReqQty) ReqQty,sum(Rq.Sample_Qty) Sample_Qty,sum((Rq.Consumption * Rq.[EXTRA%] /100) + Rq.Extra_Qty) Extra_Qty,sum(Rq.Ordered_Qty) RequstionQty ";
            str += "    , sum(PA.MOQ) MOQ,sum(PA.ordered_qty) PO_qty,sum(Ga.Recvd_qty) - isnull(sum(Qty_Reject), 0)  Recvd_qty ";
            str += "    , sum(Isu.Qty_issue) Qty_issue,sum(Rq.Ordered_Qty) - isnull(sum(Isu.Qty_issue),0) Available_Qty";
            str += " 	, MR.Accessory AccessoryID, MR.AccType ,MR.SizeID,MR.Colour ColourID,S.id StyleID ,SA.purchase_type ";
            str += " from Vw_OlMaterialRequirment MR ";
            str += "     Left join Style_Accessory SA on SA.id = MR.Fab_Acc_ID ";
            str += " inner Join req_acc Rq on Rq.Style_fab_id = MR.Fab_Acc_ID and Rq.Style = MR.Style and Rq.Accessory = MR.Accessory and Rq.[Type] = MR.AccType and Rq.Colour = MR.Colour and Rq.Size = MR.SizeID ";
            str += " Left Join Style S on S.id = Rq.Style ";
            str += " Left Join po_acc PA on PA.req_id = Rq.Id ";
            str += " Left Join(Select PO_ID, Po_no, sum(Recvd_qty) Recvd_qty from grn_acc Group by PO_ID, Po_no) Ga on PA.ID = GA.PO_ID and Ga.Po_no = PA.Po_no ";
            str += " Left Join(Select PO_ID, Po_no, sum(Qty_issue) Qty_Reject from IssueA where status = 'Reject' Group by PO_ID, Po_no) Reject on Reject.PO_ID = PA.id and Reject.Po_no = PA.Po_no ";
            str += "  Left Join(Select style, key_number, Accessory, Type, Size, Colour,import, sum(Qty_issue) Qty_issue from IssueA where Status = 'Fresh'   Group by style, key_number, Accessory, Type, Size, Colour,import) Isu on Isu.style = Rq.Style ";
            str += "             and Isu.Accessory = MR.Accessory   and Isu.import = SA.purchase_type  and Isu.Type = MR.AccType and Isu.Colour = MR.Colour and Isu.Size = MR.SizeID ";
            str += " Left join ACCESSORY A on A.id = MR.Accessory ";
            str += " Left join[TYPE] T on T.id = MR.AccType ";
            str += " Left join SIZE1 SZ on SZ.id = MR.SizeID ";
            str += " Left join COLOUR C on C.id = MR.Colour ";
            str += " where MR.Key_Number = '" + Key_number + "' and MatType = '" + MatType + "' and MR.Accessory in (19,20,21) ";
            str += " Group by MR.MatType,S.STYLENO,MR.Key_Number,MR.Accessory,MR.AccType,MR.SizeID,MR.Colour,SA.consumption,A.Accessory,T.Type,MR.SizeID,MR.Colour,SZ.SIZEs,C.NAME,S.id ,SA.purchase_type ";

            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            List<En_BOM> _buyerorder = new List<En_BOM>();

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _buyerorder.Add(new En_BOM
                {
                    Key_number = dr["Key_Number"].ToString(),
                    StyleNo = dr["STYLENO"].ToString(),
                    Accessory = CommonModule.ConvertStringToInt(dr["AccessoryID"].ToString()),
                    Type = CommonModule.ConvertStringToInt(dr["AccType"].ToString()),
                    Size = CommonModule.ConvertStringToInt(dr["SizeID"].ToString()),
                    ColourId = CommonModule.ConvertStringToInt(dr["ColourID"].ToString()),
                    StyleId = CommonModule.ConvertStringToInt(dr["StyleID"].ToString()),
                    Import = CommonModule.ConvertStringToInt(dr["purchase_type"].ToString()),

                    Item = dr["Item"].ToString(),
                    MatType = dr["MatType"].ToString(),
                    Matavg = CommonModule.ConvertStringToFloat(dr["consumption"].ToString()),
                    Required_QTY = CommonModule.ConvertStringToFloat(dr["ReqQty"].ToString()),
                    Requisition_Qty = CommonModule.ConvertStringToFloat(dr["RequstionQty"].ToString()),
                    PO_Qty = CommonModule.ConvertStringToFloat(dr["PO_qty"].ToString()),
                    Grn_Qty = CommonModule.ConvertStringToFloat(dr["Recvd_qty"].ToString()),

                    Issue_Qty = CommonModule.ConvertStringToFloat(dr["Qty_issue"].ToString()),
                    Available_Qty = CommonModule.ConvertStringToFloat(dr["Available_Qty"].ToString()),


                });
            }


            return _buyerorder;
        }


        public List<En_BOM> GetStyleListRequisitionTobeMade(string Key_number, string MatType, string Accessory, string Type, string Size, string Colour,string Import)
        {
            // string MS_LoginName = HttpContext.Current.Session["LoginName"].ToString();
            DataSet ds = new DataSet();

            string str = " Select S.STYLENO,S.id StyleID,MR.Key_Number,sum(MR.ReqQty) - isnull(Sum(Rq.Ordered_Qty),0) ReqTobeMade from Vw_OlMaterialRequirment MR ";
            str += "  Left Join EXPORT_ORDER EO on EO.KEY_NUMBER = MR.Key_Number ";
            str += "     Left Join req_acc Rq on Rq.Style_fab_id = MR.Fab_Acc_ID and Rq.Style = MR.Style and Rq.Accessory = MR.Accessory and Rq.[Type] = MR.AccType and Rq.Colour = MR.Colour and Rq.Size = MR.SizeID ";
            str += " Left Join Style S on S.id = MR.Style ";
            str += " where EO.ShippedStatus = 0 and MR.Key_Number <> '" + Key_number + "' and MR.Accessory = " + Accessory + " and MR.AccType = " + Type + " and MR.SizeID=  " + Size 
                + "  and MR.Colour =  " + Colour + "  and MR.purchase_type =  " + Import + " ";
            str += " group by  S.STYLENO,S.id ,MR.Key_Number  ";
            str += "  having  ( sum(MR.ReqQty) - isnull(Sum(Rq.Ordered_Qty), 0)) > 0 ";
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            List<En_BOM> _buyerorder = new List<En_BOM>();

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                _buyerorder.Add(new En_BOM
                {
                    Key_number = dr["Key_Number"].ToString(),
                    StyleNo = dr["STYLENO"].ToString(),
                    StyleId = CommonModule.ConvertStringToInt(dr["StyleID"].ToString()),
                    Available_Qty = CommonModule.ConvertStringToFloat(dr["ReqTobeMade"].ToString()),
                });
            }


            return _buyerorder;
        }

    }
}