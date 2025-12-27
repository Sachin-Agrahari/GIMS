using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace DataAccess
{
    public class Grn_Fab_Data
    {
        PremisesU objPre = new PremisesU();
        public List<grn_fab> GetGrnForApp(string compcode)
        {
            string str = "  Select Grn_no from grn_fab where   (Grn_dt >='2024-09-01' and status ='Fresh' and CompCode ='" + compcode + "') and Grn_no in (Select b.Grn_no from bale_detail b )   group by Grn_no Order by  Grn_no ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<grn_fab> _grnfab = new List<grn_fab>();
            foreach (DataRow dr in dt.Rows)
            {
                _grnfab.Add(new grn_fab
                {
                    Grn_no = dr["Grn_no"].ToString()
                });
            }
            return _grnfab;
        }

        public List<grn_fab> GetGrnNoBetweenDate(string compcode, string fromDate, string toDate)
        {
            string str = "  Select Grn_no from grn_fab where status in ('Reprocessing','Fresh','Inter Transfer') and CompCode ='" + compcode + "' and  Grn_dt >='" + fromDate + "' and  Grn_dt <='" + toDate + "'     group by Grn_no Order by  Grn_no ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<grn_fab> _grnfab = new List<grn_fab>();
            foreach (DataRow dr in dt.Rows)
            {
                _grnfab.Add(new grn_fab
                {
                    Grn_no = dr["Grn_no"].ToString()
                });
            }
            return _grnfab;
        }

        public List<Dictionary<string, object>> GetGrnNoBuyer(string CompCode, string LoginCode)
        {
            string str = "  Select PM.Alias Name ,PM.id from Grn_fab G  ";
            str += "  inner Join EXPORT_ORDER Eo on G.Key_Number = Eo.KEY_NUMBER ";
            str += "left join bale_detail B on B.grn_no = G.Grn_no ";
            str += "Inner Join PTY_MT PM on PM.id = Eo.BUYER_NAME ";
            str += "where Eo.ShippedStatus  in (0,3)    ";
            if (CompCode != "" && CompCode != null)
                str += " and   G.CompCode = '" + CompCode + "'  ";
            str += "Group by PM.Alias,PM.id Order by PM.Alias ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }

        public List<Dictionary<string, object>> GetGrnNoStyle(string CompCode, int BuyerID, string LoginCode, int status)
        {
            string str = " Select S.StyleNo,S.id from Grn_fab G ";
            str += " Left Join EXPORT_ORDER Eo on G.Key_Number = Eo.KEY_NUMBER ";
            str += " left join bale_detail B on B.grn_no = G.Grn_no ";
            str += " Left Join PTY_MT PM on PM.id = Eo.BUYER_NAME ";
            str += " inner Join Style S on S.id = G.Style ";
            str += " where   G.Buyer = " + BuyerID;
            if (status == 0)
                str += " and (isnull(Eo.ShippedStatus,0)  in (0,3) Or S.StyleNo Like '%Stock%'  Or S.StyleNo Like '%Sampling%')  ";
            else
                str += " and (isnull(Eo.ShippedStatus,0)  in (1) Or S.StyleNo Like '%Stock%' Or S.StyleNo Like '%Sampling%')  ";

            if (CompCode != "" && CompCode != null)
                str += " and   G.CompCode = '" + CompCode + "'  ";
            str += " Group by S.STYLENO,S.id Order by S.STYLENO ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }

        public List<Dictionary<string, object>> GetStyleGrnNo(string compcode, int StyleId, string SearchRoll, string LoginCode)
        {
            string str = @"  Select gf.Grn_no,sum(gf.Recvd_qty) GrnQty,NoOfBales, Passed , failed , pending
                    from grn_fab gf Inner join (Select grn_no,count(Role_No) NoOfBales
								,sum(case when isnull(Passfail,'') ='pass' then 1 else 0 end) Passed
                                ,sum(case when isnull(Passfail,'') ='fail' then 1 else 0 end) failed
                                ,sum(case when isnull(Passfail,'') not in ('pass','fail') then 1 else 0 end) pending
								from bale_detail where MatType ='F' ";
            if (SearchRoll != null && SearchRoll != "")
                str += " and bale_no = '" + SearchRoll + "'";
            str += @" Group by grn_no) B on B.grn_no = gf.Grn_no Left join EXPORT_ORDER EO on gf.Key_Number = EO.KEY_NUMBER 
                    where EO.ShippedStatus in (0, 3) and gf.Style = " + StyleId + "  ";


            str += " Group by  gf.Grn_no,NoOfBales, Passed , failed , pending Order by   gf.Grn_no ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }


        public List<Dictionary<string, object>> GetGrnList(string CompCode, int BuyerId, int StyleId)
        {
            string str = " Select Grn_no,PM.Name Buyer,PM.id BuyerId,S.STYLENO,S.id StyleId,Key_Number,F.Fabric ,F.id FabricId,isnull(P.Name,'') [Print],isnull(P.id,0) PrintId,isnull(C.NAME,'') Colour ";
            str += "     , isnull(C.id,0) ColourId, Q.QUALITY,Q.id QualityId, sum(Recvd_qty) Recvd_qty,Convert(varchar,Max(InspectionDate),106) InspectionDate ";
            str += " from grn_fab GR ";
            str += "     Left Join PTY_MT PM on GR.Buyer = PM.id  ";
            str += "     Left Join Style S on GR.Style = S.id ";
            str += "     Left Join [Fabric] F on GR.Fabric = F.id ";
            str += "     Left Join [Print] P on GR.[Print] = P.id ";
            str += "     Left Join [COLOUR] C on GR.[Colour] = C.id ";
            str += "     Left Join [QUALITY] Q on GR.quality = Q.id ";
            str += " where  GR.Compcode = '" + CompCode + "' and  GR.Buyer = '" + BuyerId + "' and  GR.Style = '" + StyleId + "' and  GR.Key_Number in (Select Key_Number from EXPORT_ORDER where ShippedStatus  in (0,3)) ";
            str += " Group by GRn_no,PM.Name,PM.id,S.STYLENO,S.id,Key_Number,F.Fabric,F.id,P.Name,P.id,COLOUR,C.NAME,C.id,Q.QUALITY,Q.id ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }


        public List<Dictionary<string, object>> GetBaleNo(string GRN_No, int FabricId, int colorID = 0)
        {
            string str = "  Select *  from Bale_detail    where grn_no ='" + GRN_No + "' and Fabric =" + FabricId + "  and colour =" + colorID + " Order by Lot_No,bale_no";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }


        public DataTable GetBaleNoWithKeyNo(string keyNo, int StyleId, int Fabric, int Color, int Print, int Quality, int Accessory, int Size, int TypeId, string MatType, string LoginType)
        {
            //Drop table #GrnNo
            string str = @" 
                    if ('A' = '" + MatType + @"')
                        Begin
                            insert into #GrnNo
                            Select Grn_no   from grn_Acc where Key_Number =  '" + keyNo + @"'
                        End 
                    else
                        Begin
                            Select Grn_no into #GrnNo from grn_fab where Key_Number = '" + keyNo + @"'
                        End
                    

                    Select bd.grn_no
                     ,case when bd.Mattype ='F' then F.FABRIC else A.ACCESSORY end Fabric
                     ,case when bd.Mattype ='F' then isnull(PR.Name,'') +' '+ isnull(CO.Name,'')+ ' '+ isnull(Q.Quality,'') 
                      else  isnull(T.[Type],'') +' '+ isnull(CO.Name,'')+ ' '+ isnull(Sz.SIZEs,'') 
                     end PrintColor

                     ,bd.bale_no,bd.Lot_No,bd.quantity,bd.Actlength,bd.Width
                     ,FP.Defect_Point
                     ,case when bd.UnitId =2 and isnull(convert(float,bd.Actlength),0) > 0 and bd.Width > 0 then round((FP.Defect_Point) * 10000.0 /(convert(float,bd.Actlength) * bd.Width*2.54),2)
                      when bd.UnitId = 14   and isnull(convert(float,bd.Actlength),0) > 0 and bd.Width > 0   then round((FP.Defect_Point) * 3600.0 /(convert(float,bd.Actlength) *1.09361 * bd.Width),2) else 0 end PenaltyPoint
                     ,UPPER(bd.Passfail) Passfail
                     , Fr.UsedQuantity,PCS ,bd.Actlength - isnull(Fr.UsedQuantity,0) LeftOver,
                        bd.AccessoryId,bd.SizeId,bd.TypeId,bd.Fabric FabricId,bd.Colour ColorId,bd.[Print] PrintId,bd.quality QualityId,CDT.LotQty,FR.UsedInFabric,bd.MillRole_No
                    from bale_detail bd 
                    Left join 
                    (
                     Select GrnNo,Role_No,Lot_No,R.FabricID,R.PrintID,R.ColourID,R.QualityID,sum(Quantity) UsedQuantity 
                      ,sum((C.S1+C.S2+C.S3+C.S4+C.S5+C.S6+C.S7+C.S8+C.S9+C.S10+C.S11+C.S12+C.S13+C.S14+C.S15) * R.NoOfLayers) PCS,COUNT(C.Ch_ord_no) UsedInFabric
                     from Tbl_FabricRolls  R
                      Left join Tbl_CutPlanRatio C on C.Ch_Ord_No = R.PlanNo  and C.HeadID = R.MarkerNo  and C.LayerNo = R.LayerPlanNo
                     Group by GrnNo,Role_No,Lot_No,R.FabricID,R.PrintID,R.ColourID,R.QualityID
                    ) Fr on bd.Grn_No = Fr.GrnNo and bd.Role_No = Fr.Role_No and bd.Lot_No = Fr.Lot_No and bd.Fabric = Fr.FabricID and bd.[Print] = Fr.PrintID
                     and bd.Colour = Fr.ColourID and bd.quality = Fr.QualityID 
                    Left join (Select FabricId,PrintId,ColourId,QualityId,AccessoryId,SizeId,TypeID, GRN_No,StyleId,bale_no,sum(Defect_Point) Defect_Point 
                     from  ol_Fabric_Four_Point  where LoginType = '" + LoginType + @"'
                     Group by  GRN_No,FabricId,PrintId,ColourId,StyleId,bale_no,QualityId,AccessoryId,SizeId,TypeID
                    ) FP on bd.grn_no = FP.GRN_No and bd.StyleId = FP.StyleId and bd.bale_no = FP.bale_no and isnull(bd.Fabric,0) = isnull(FP.FabricId,0) and isnull(bd.[Print],0) = isnull(FP.PrintId,0)
                     and isnull(bd.colour,0) = isnull(FP.ColourId,0) and isnull(bd.quality,0) = isnull(FP.QualityId,0)  and isnull(bd.AccessoryId,0) = isnull(FP.AccessoryId ,0) 
                      and isnull(bd.SizeId,0) = isnull(FP.SizeId,0) and isnull(bd.TypeId,0) = isnull(FP.TypeID,0)
                    Left join Fabric F on F.id = bd.Fabric
                    left join [PRINT] PR on PR.id = bd.[Print]
                    left join COLOUR CO on CO.id = bd.Colour
                    left join QUALITY Q on Q.id = bd.quality
                    left join ACCESSORY  A on A.id = bd.AccessoryId
                    left join [TYPE]  T on T.id = bd.TypeId
                    left join Size1  Sz on Sz.id = bd.SizeId
                    LEFT JOIN ChallanLotDetail_Temp CDT on CDT.Fabric = bd.Fabric 
					AND cdt.[Print] = bd.[Print] AND cdt.Colour = bd.Colour
					AND cdt.Quality = bd.quality AND CDT.Lot_No = bd.Lot_No
					AND CDT.baleNo = bd.bale_no
                    where 
                    bd.Grn_no in (Select Grn_no from #GrnNo)  ";
            if (StyleId > 0)
                str += "AND bd.StyleId = '" + StyleId + @"' ";
            if (Fabric > 0)
                str += " AND  bd.Fabric = '" + Fabric + @"'  ";
            if (Color > 0)
                str += " AND  bd.Colour = '" + Color + @"' ";
            if (Print > 0)
                str += " AND bd.[Print] = '" + Print + @"' ";
            if (Quality > 0)
                str += " AND  bd.quality = '" + Quality + @"' ";
            if (Accessory > 0)
                str += " AND  bd.AccessoryId = '" + Accessory + @"' ";
            if (Size > 0)
                str += " AND  bd.SizeId = '" + Size + @"' ";
            if (TypeId > 0)
                str += "  AND bd.TypeId = '" + TypeId + @"' ";
            str += "  AND bd.Mattype = '" + MatType + @"' ";

            str += " Order by  2,3,bd.grn_no,TRY_CAST(LEFT(bd.bale_no, PATINDEX('%[^0-9]%', bd.bale_no + 'A') - 1) AS INT)  ";
            // string str = "  Select *  from Bale_detail    where grn_no ='" + GRN_No + "' and Fabric =" + FabricId + "  and colour =" + colorID + " Order by Lot_No,bale_no";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            //List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            //Dictionary<string, object> row;
            //foreach (DataRow dr in dt.Rows)
            //{
            //    row = new Dictionary<string, object>();
            //    foreach (DataColumn col in dt.Columns)
            //    {
            //        row.Add(col.ColumnName, dr[col]);
            //    }
            //    rows.Add(row);
            //}
            return dt;
        }




        public DataTable GetUsedfabricDetails(string AccessoryId, string SizeId, string TypeId, string FabricId, string ColorId, string PrintId, string QualityId, string GrnNo, string BaleNo, string LotNo)
        {

            string str = $@"
                SELECT  S.STYLENO, R.Role_No, R.Lot_No, R.FabricID,  R.PrintID, R.ColourID, R.QualityID, 
                        R.PlanNo, R.MarkerNo, R.LayerPlanNo, SUM(R.Quantity) AS UsedQuantity,
                        SUM((C.S1 + C.S2 + C.S3 + C.S4 + C.S5 + C.S6 + C.S7 + C.S8 + C.S9 + C.S10 + C.S11 + C.S12 + C.S13 + C.S14 + C.S15) * R.NoOfLayers) AS PCS
                FROM 
                    Tbl_FabricRolls R
                       Left join Tbl_CutPlanRatio C on C.Ch_Ord_No = R.PlanNo  and C.HeadID = R.MarkerNo  and C.LayerNo = R.LayerPlanNo
		               Left join STYLE S on S.id = R.Style
                WHERE 
                    ('{GrnNo}' = '' OR R.GrnNo = '{GrnNo}')
                    AND ('{FabricId}' = '' OR R.FabricID = '{FabricId}')
                    AND ('{PrintId}' = '' OR R.PrintID = '{PrintId}')
                    AND ('{ColorId}' = '' OR R.ColourID = '{ColorId}')
                    AND ('{QualityId}' = '' OR R.QualityID = '{QualityId}')
                    AND ('{LotNo}' = '' OR R.Lot_No = '{LotNo}')
                    AND ('{BaleNo}' = '' OR R.Role_No = '{BaleNo}')
                GROUP BY 
                    S.STYLENO, R.Role_No, R.Lot_No, R.FabricID, R.PrintID, R.ColourID, R.QualityID,
                    R.PlanNo,  R.MarkerNo, R.LayerPlanNo";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

            return dt;
        }


        public List<Dictionary<string, object>> GetBaleNoWithRefNo(int StyleId, string GRN_No, string RefNo, int FabricId, int colorID = 0, int SortByEntry = 0, int PrintID = 0
            , int AccessoryId = 0, int SizeId = 0, int TypeID = 0, string MatType = "F", int GrnWise = 0, string KeyNumber = "", string LoginType = "")
        {

            string str = @" 			Select * from (
            Select distinct bd.*,FP.Defect_Point,isnull(C.[Name],'') ColorName,F.Fabric FabricName,isnull(bd.CloseDTTM,F_DTTM) F_DTTM,A.Accessory AccessoryName,S.STYLENO StyleName,E.EMPL_NAME QCName  from bale_detail bd
                Left Join Colour C on C.id = bd.Colour
                Left Join Fabric F on F.id = bd.Fabric
                Left Join Accessory A on A.id = bd.AccessoryId
                Left Join Style S on S.id = bd.StyleID
                Left Join PADS_RICHA..EMPLOYEE E on E.CODE = bd.CloseBy
	            Left join (Select RefNo,FabricId,PrintId,ColourId, GRN_No,StyleId,bale_no,sum(Defect_Point) Defect_Point,Max(DTTM) F_DTTM from  ol_Fabric_Four_Point where LoginType = '" + LoginType + @"' Group by RefNo, GRN_No,FabricId,PrintId,ColourId,StyleId,bale_no
                    ) FP on bd.grn_no = FP.GRN_No and bd.StyleId = FP.StyleId and bd.bale_no = FP.bale_no and bd.Fabric = FP.FabricId and bd.[Print] = FP.PrintId and bd.colour = FP.ColourId
            where   1=1   ";
            // if (FabricId != 0)

            if (KeyNumber != "" && KeyNumber != null)
            {
                str += " and bd.StyleId in (Select StyleId from VW_FR_SubStyle where Key_Number = '" + KeyNumber + "' ";
            }
            if (GrnWise == 0)
            {
                str += " and bd.StyleId ='" + StyleId + "' ";
            }

            if (MatType == "F")
            {
                str += " and bd.Fabric ='" + FabricId + "'    ";
                str += " and isnull(bd.colour,0) ='" + colorID + "'    ";
                str += " and isnull(bd.[Print],0) ='" + PrintID + "'    ";
            }
            else
            {
                str += " and bd.AccessoryId ='" + AccessoryId + "'    ";
                str += " and isnull(bd.colour,0) ='" + colorID + "'    ";
                str += " and isnull(bd.[SizeId],0) ='" + SizeId + "'    ";
                str += " and isnull(bd.[TypeId],0) ='" + TypeID + "'    ";
            }


            if (GRN_No != null && GRN_No != "ALL")
                str += " and bd.grn_no ='" + GRN_No + "'    ";
            if (RefNo != "" && RefNo != null)
            {
                str += " and ( bd.RefNo='" + RefNo + "' OR isnull(bd.RefNo,'') ='') ";
            }
            str += ") A Order by ";
            if (SortByEntry == 1)
                str += " case when F_DTTM is null then 1 else 0 end,  F_DTTM, ";
            str += "   TRY_CAST(LEFT(bale_no, PATINDEX('%[^0-9]%', bale_no + 'A') - 1) AS INT),  bale_no ";
            // string str = "  Select *  from Bale_detail    where grn_no ='" + GRN_No + "' and Fabric =" + FabricId + "  and colour =" + colorID + " Order by Lot_No,bale_no";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }


        //public List<bale_detail> GetBaleNo(string GRN_No, int FabricId, int colorID = 0)
        //{
        //    string str = "  Select *  from Bale_detail    where grn_no ='" + GRN_No + "' and Fabric =" + FabricId + "  and colour =" + colorID + " Order by Lot_No,bale_no";
        //    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        //    List<bale_detail> _bales = new List<bale_detail>();
        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        _bales.Add(new bale_detail
        //        {
        //            bale_no = dr["bale_no"].ToString(),
        //            Lot_No = dr["Lot_No"].ToString(),
        //            Shade = dr["Shade"].ToString(),
        //            Shade = dr["Shade"].ToString(),
        //            quantity = CommonModule.ConvertStringToFloat(dr["quantity"].ToString())
        //        });
        //    }

        //    return _bales;
        //}

        public List<FABRIC> GetGrnFabric(string GRN_No, int? StyleId)
        {
            string str = " Select f.id,f.FABRIC from Grn_fab g left Join FABRIC f on g.Fabric = f.id where 1=1  ";
            if (StyleId != null && StyleId > 0)
                str += " and Style  ='" + StyleId + "'    ";


            if (GRN_No != null && GRN_No != "ALL")
                str += " and grn_no ='" + GRN_No + "'    ";
            str += " group by f.id,f.FABRIC  ORder by f.FABRIC   ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<FABRIC> _fabrics = new List<FABRIC>();
            foreach (DataRow dr in dt.Rows)
            {
                _fabrics.Add(new FABRIC
                {
                    id = CommonModule.ConvertStringToInt(dr["id"].ToString()),
                    FABRIC1 = dr["FABRIC"].ToString()
                });
            }
            return _fabrics;
        }

        public List<COLOUR> GetGrnFabricColour(string GRN_No, int FabricId, int? StyleId)
        {
            string str = " Select C.id,isnull(C.Name,'') Name from Grn_Fab g left Join Colour C on g.Colour = C.id where   G.Fabric = " + FabricId + "    ";
            if (StyleId != null && StyleId > 0)
                str += " and Style  ='" + StyleId + "'    ";

            if (GRN_No != null && GRN_No != "ALL")
                str += " and grn_no ='" + GRN_No + "'    ";
            str += " group by C.id,C.Name Order by C.Name  ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<COLOUR> _colours = new List<COLOUR>();
            foreach (DataRow dr in dt.Rows)
            {
                _colours.Add(new COLOUR
                {
                    id = CommonModule.ConvertStringToInt(dr["id"].ToString()),
                    NAME = dr["Name"].ToString()
                });
            }
            return _colours;
        }

        public List<PRINT> GetGrnFabricPrint(string GRN_No, int FabricId, int ColorId, int? StyleId)
        {
            string str = " Select P.id,isnull(P.[Print],'') Name from Grn_Fab g left Join [Print] P on g.[Print] = P.id where   G.Fabric = " + FabricId;

            if (GRN_No != null && GRN_No != "ALL")
                str += " and grn_no ='" + GRN_No + "'    ";

            if (StyleId != null && StyleId > 0)
                str += " and Style  = '" + StyleId + "'    ";

            str += " and isnull(G.[Colour],0) = " + ColorId + " group by P.id,P.[Print] ORder by P.[Print] ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<PRINT> _prints = new List<PRINT>();
            foreach (DataRow dr in dt.Rows)
            {
                _prints.Add(new PRINT
                {
                    id = CommonModule.ConvertStringToInt(dr["id"].ToString()),
                    Name = dr["Name"].ToString()
                });
            }
            return _prints;
        }


        public List<Dictionary<string, object>> GetBaleBuyer(string CompCode, string LoginCode, string MatType)
        {
            string str = objPre.GetFourPointPermissionUnitQuery(LoginCode) + "  Select PM.Alias Name ,PM.id from Grn_fab G  ";
            str += "  inner Join EXPORT_ORDER Eo on G.Key_Number = Eo.KEY_NUMBER ";
            str += "left join bale_detail B on B.grn_no = G.Grn_no ";
            str += "Inner Join PTY_MT PM on PM.id = Eo.BUYER_NAME ";
            str += "where Eo.ShippedStatus  in (0,3) and B.MatType='" + MatType + "' and B.bale_id is not null   ";
            // if (CompCode != "" && CompCode != null)
            str += " and ( G.CompCode = '" + CompCode + "' OR G.CompCode in (  Select CompCode from PREMISES where id in (Select PremisesID from #tempPre)) )";
            str += "Group by PM.Alias,PM.id Order by PM.Alias ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }

        public List<Dictionary<string, object>> GetBaleStyle(string CompCode, int BuyerID, string LoginCode, string MatType)
        {
            string str = objPre.GetFourPointPermissionUnitQuery(LoginCode) + " Select S.StyleNo,S.id from Grn_fab G ";
            str += " inner Join EXPORT_ORDER Eo on G.Key_Number = Eo.KEY_NUMBER ";
            str += " left join bale_detail B on B.grn_no = G.Grn_no ";
            str += " Inner Join PTY_MT PM on PM.id = Eo.BUYER_NAME ";
            str += " inner Join Style S on S.id = G.Style ";
            str += " where Eo.ShippedStatus  in (0,3) and B.MatType='" + MatType + "' and B.bale_id is not null and Eo.BUYER_NAME = " + BuyerID;
            //if (CompCode != "" && CompCode != null)
            str += " and ( G.CompCode = '" + CompCode + "' OR G.CompCode in (  Select CompCode from PREMISES where id in (Select PremisesID from #tempPre)) )";
            str += " Group by S.STYLENO,S.id Order by S.STYLENO ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }

        public List<FABRIC> GetBaleFabric(string GRN_No, int? StyleId, string SearchRoll, int GrnWise = 0)
        {
            string str = " ";
            str = " Select f.id,f.FABRIC from Bale_Detail g left Join FABRIC f on g.Fabric = f.id where 1=1  and g.matType='F' ";

            if (StyleId != null && StyleId > 0 && GrnWise == 0)
                str += " and StyleId ='" + StyleId + "'    ";

            if (SearchRoll != null && SearchRoll != "")
                str += " and bale_no = '" + SearchRoll + "'";

            if (GRN_No != null && GRN_No != "ALL")
                str += " and grn_no ='" + GRN_No + "'    ";
            str += " group by f.id,f.FABRIC  ORder by f.FABRIC   ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<FABRIC> _fabrics = new List<FABRIC>();
            foreach (DataRow dr in dt.Rows)
            {
                _fabrics.Add(new FABRIC
                {
                    id = CommonModule.ConvertStringToInt(dr["id"].ToString()),
                    FABRIC1 = dr["FABRIC"].ToString()
                });
            }
            return _fabrics;
        }

        public List<COLOUR> GetBaleFabricColour(string GRN_No, int FabricId, int? StyleId, string SearchRoll, int GrnWise = 0)
        {
            string str = " ";

            str = " Select C.id,isnull(C.Name,'') Name from Bale_Detail g left Join Colour C on g.Colour = C.id where    g.matType='F' and  G.Fabric = " + FabricId + "    ";

            if (StyleId != null && StyleId > 0 && GrnWise == 0)
                str += " and StyleId ='" + StyleId + "'    ";

            if (SearchRoll != null && SearchRoll != "")
                str += " and bale_no = '" + SearchRoll + "'";

            if (GRN_No != null && GRN_No != "ALL")
                str += " and grn_no ='" + GRN_No + "'    ";
            str += " group by C.id,C.Name Order by C.Name  ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<COLOUR> _colours = new List<COLOUR>();
            foreach (DataRow dr in dt.Rows)
            {
                _colours.Add(new COLOUR
                {
                    id = CommonModule.ConvertStringToInt(dr["id"].ToString()),
                    NAME = dr["Name"].ToString()
                });
            }
            return _colours;
        }

        public List<PRINT> GetBaleFabricPrint(string GRN_No, int FabricId, int ColorId, int? StyleId, string SearchRoll, int GrnWise = 0)
        {
            string str = " Select P.id,isnull(P.[Print],'') Name from Bale_Detail g left Join [Print] P on g.[Print] = P.id where  MatType='F' and  G.Fabric = " + FabricId;

            if (GRN_No != null && GRN_No != "ALL")
                str += " and grn_no ='" + GRN_No + "'    ";

            if (SearchRoll != null && SearchRoll != "")
                str += " and bale_no = '" + SearchRoll + "'";

            if (StyleId != null && StyleId > 0 && GrnWise == 0)
                str += " and StyleId = '" + StyleId + "'    ";

            str += " and isnull(G.[Colour],0) = " + ColorId + " group by P.id,P.[Print] ORder by P.[Print] ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<PRINT> _prints = new List<PRINT>();
            foreach (DataRow dr in dt.Rows)
            {
                _prints.Add(new PRINT
                {
                    id = CommonModule.ConvertStringToInt(dr["id"].ToString()),
                    Name = dr["Name"].ToString()
                });
            }
            return _prints;
        }

        public List<COLOUR> GetGrnFabricQuality(string GRN_No, int FabricId, int ColorId, int PrintId)
        {
            string str = " Select P.id,isnull(P.[quality],'') Name from grn_fab g left Join [quality] P on g.[quality] = P.id where g.grn_no ='" + GRN_No
                + "' and G.Fabric = " + FabricId + " and G.[Colour] = " + ColorId + " and G.[Print] = " + PrintId + " group by P.id,P.[quality]  ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<COLOUR> _colours = new List<COLOUR>();
            foreach (DataRow dr in dt.Rows)
            {
                _colours.Add(new COLOUR
                {
                    id = CommonModule.ConvertStringToInt(dr["id"].ToString()),
                    NAME = dr["Name"].ToString()
                });
            }
            return _colours;
        }


        public List<Dictionary<string, object>> GetGrnFabricColourWidth(int StyleID, string GRN_No, int FabricId, int ColorId)
        {
            string str = " Select g.width from grn_fab g   where Style  ='" + StyleID + "' and G.Fabric = " + FabricId + "  and g.Colour = " + ColorId + "    ";
            if (GRN_No != null && GRN_No != "ALL")
                str += " and grn_no ='" + GRN_No + "'    ";

            str += "   group by  g.width  ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }

        public List<Dictionary<string, object>> GetBaleInfo(int StyleID, string GRN_No, string Bale_no, string LotNo, int Bale_Id)
        {
            //string str = " Select * from bale_detail where StyleID ='" + StyleID + "' and Bale_no = '" + Bale_no + "' ";
            //if (GRN_No != null && GRN_No != "ALL")
            //    str += " and grn_no ='" + GRN_No + "'    ";
            //if (LotNo != null && LotNo != "")
            //    str += " and Lot_No ='" + LotNo + "'    ";

            string str = " Select * from bale_detail where Bale_Id ='" + Bale_Id + "'  ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }

        public List<Dictionary<string, object>> GetReferenceList(int StyleID, string MatType, string grn_no, string LoginType, int FabricId = 0, int ColorId = 0, int PrintId = 0, int AccessoryId = 0
            , int SizeId = 0, int TypeID = 0, int GrnWise = 0)
        {
            string str = "  Select FP.RefNo,count(distinct FP.Bale_No) NoOfBale , dbo.fn_DistinctWords(STRING_AGG(FP.Bale_No, ',')) BaleNos from  bale_detail FP ";
            str += "    where MatType='" + MatType + "' and isnull(FP.RefNo,'') <>''   ";

            if (StyleID != null && StyleID > 0 && GrnWise == 0)
                str += " and StyleId = '" + StyleID + "'    ";

            if (grn_no != null && grn_no != "ALL")
                str += " and grn_no ='" + grn_no + "'    ";

            if (MatType == "A")
                str += "  and  FP.AccessoryId = " + AccessoryId + @" and  FP.[SizeId] = " + SizeId + @" and  FP.TypeId = " + TypeID;
            else
                str += "  and  FP.Fabric = " + FabricId + @" and  FP.[Print] = " + PrintId + @" and  FP.Colour = " + ColorId;

            str += "  Group by FP.RefNo  ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }

        public List<Dictionary<string, object>> GetFabricPointListUpdation(string Refno, string grn_no, int StyleID, int FabricId, int PrintId, int ColorId
                , string Bale_no, string LotNo, string LoginType, string MatType = "F", int AccessoryId = 0, int SizeId = 0, int TypeID = 0)
        {
            string str = @"  Select F.GRN_No,F.StyleID,F.FabricID,F.PrintID,F.ColourID,F.QUALITYID,F.Bale_No,F.LotNo,D.Fabric_Point_Name,F.DefectName,F.Defect_Id,F.Defect_Point,Count(*) NoOfDefect, B.NoOfDefect New_NoOfDefect
                from ol_Fabric_Four_Point F 
	                left join ol_Fabric_Defect_Points D on F.Defect_Id = D.id 
	                Left Join (Select GRN_No,StyleID,FabricID,PrintID,ColourID,QUALITYID,Bale_No,LotNo,Defect_Id,DefectName,Defect_Point,Count(*) NoOfDefect
				                from ol_Fabric_Four_Point_Buyer 
				                group by GRN_No,StyleID,FabricID,PrintID,ColourID,QUALITYID,Bale_No,LotNo,Defect_Id,DefectName,Defect_Point
			                )B on B.Grn_no = F.GRN_No and B.StyleID = F.StyleID and B.FabricID = F.FabricID   and B.PrintID = F.PrintID  and B.ColourID = F.ColourID  and B.QUALITYID = F.QUALITYID
					                 and B.Bale_No = F.Bale_No  and B.LotNo = F.LotNo  and B.Defect_Id = F.Defect_Id and isnull(B.DefectName,'') = isnull(F.DefectName,'') and B.Defect_Point = F.Defect_Point
                where F.LoginType = '" + LoginType + "' and F.RefNo ='" + Refno + @"' and  F.grn_no ='" + grn_no + @"' and  F.StyleID ='" + StyleID + @"' and  F.MatType ='" + MatType + @"'  ";

            if (MatType == "F")
            {
                str = @"    and  F.FabricID ='" + FabricId + @"' 
                        and  F.PrintID ='" + PrintId + @"'  and  isnull(F.ColourID,0) ='" + ColorId + @"' ";
            }
            else if (MatType == "A")
            {
                str = @"    and  F.AccessoryId ='" + AccessoryId + @"' 
                        and  F.SizeId ='" + SizeId + @"'  and  isnull(F.ColourID,0) ='" + ColorId + @"' and  isnull(F.TypeID,0) ='" + TypeID + @"' ";
            }
            str = @"          and  F.Bale_No ='" + Bale_no + @"' and  F.LotNo ='" + LotNo + @"'  
                Group by F.GRN_No,F.StyleID,F.FabricID,F.PrintID,F.ColourID,F.QUALITYID,F.Bale_No,F.LotNo,D.Fabric_Point_Name,F.DefectName,F.Defect_Id,F.Defect_Point, B.NoOfDefect
                ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }


        public string GetGrnFabricColourQty(string GRN_No, int FabricId, int Colour, int PrintId, int QualityId, int StyleId)
        {
            string str = " Select sum(Recvd_qty) Recvd_qty from grn_fab g  where     G.Fabric = " + FabricId + "   and isnull(G.Colour,0) = " + Colour
                + "  and isnull(G.[Print] ,0) = " + PrintId + " and isnull(G.quality,0) = " + QualityId + " and isnull(G.Style,0) = " + StyleId + " ";
            if (GRN_No != null && GRN_No != "ALL")
                str += " and grn_no ='" + GRN_No + "'    ";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            var Qty = "0";
            foreach (DataRow dr in dt.Rows)
            {
                Qty = dr["Recvd_qty"].ToString();

            }
            return Qty;
        }

        public string DeleteFabric4Point(int id)
        {
            int ret = 0;
            string str = "Delete ol_Fabric_Four_Point where id =" + id;
            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            if (ret > 0)
                return "Deleted";
            else
                return "Not Deleted";
        }

        public string InsertFabric4Point(tblFabric_4_point _Fabric_4_points)
        {
            string str = "";
            // str = "Delete from ol_Fabric_Four_Point where GRN_No ='" + _Fabric_4_points.GRN_No + "' and  Fabric_length = '" + _Fabric_4_points.Fabric_length
            //    + "' and Fabric_RollNum ='" + _Fabric_4_points.Fabric_RollNum + "' and FabricID = '" + _Fabric_4_points.FabricID + "' and colorID = '" + _Fabric_4_points.colorID + "'";
            //  SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            foreach (var defectPoint in _Fabric_4_points.DefectPoint_IDs)
            {
                if (_Fabric_4_points.DefectName == "")
                    _Fabric_4_points.DefectName = null;

                if (_Fabric_4_points.id != null && _Fabric_4_points.id != 0)
                {
                    str = " update  ol_Fabric_Four_Point Set Defect_Point='" + _Fabric_4_points.Fabric_DefectPoint + "',Defect_Id='" + defectPoint
                        + "' ,Defect_Location_Length='" + _Fabric_4_points.Defect_Location_Length + "',Defect_Location_Width='" + _Fabric_4_points.Defect_Location_Width
                        + "',Defect_Position='" + _Fabric_4_points.Defect_Position + "',DefectName=@DefectName,DTTM=GetDate()  where id =   " + _Fabric_4_points.id;
                }
                else
                {
                    str = " select * from  bale_detail where bale_id = '" + _Fabric_4_points.bale_id + "' ";
                    DataTable BaleDetaildt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];


                    //str = " select * from  bale_detail where  RefNo = '" + _Fabric_4_points.RefNo.ToUpper() + "' and StyleId ='" 
                    //    + _Fabric_4_points.StyleId + "' and FabricId = '" + BaleDetaildt.Rows[0]["Fabric"] 
                    //    + "' and PrintId  = '" + BaleDetaildt.Rows[0]["Print"] + "' and ColourId= '" + BaleDetaildt.Rows[0]["Colour"] + "' ";
                    //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                    //if (dt.Rows.Count == 0)//_Fabric_4_points.RefNo.ToUpper() == "ADD")
                    //{
                    //    _Fabric_4_points.RefNo = GenerateFourPointRef(_Fabric_4_points.CompCode);
                    //}
                    _Fabric_4_points.RefNo = GetRefNo(_Fabric_4_points);


                    str = " Update  bale_detail Set  RefNo ='" + _Fabric_4_points.RefNo + "' where  bale_id = '" + _Fabric_4_points.bale_id + "' ";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                    str = "  insert into ol_Fabric_Four_Point(Bale_No,LotNo, Defect_Point, Defect_Id,  GRN_No, UserName, DTTM,Defect_Location_Length,Defect_Location_Width" +
                        ",Defect_Position,DefectName ,StyleId,CompCode,RefNo,FabricId,PrintId,ColourId,QualityId,Report,AccessoryId,SizeId,TypeID,MatType,Bale_id" +
                        ",Active,Versions,LoginType) values(";
                    str += " '" + _Fabric_4_points.Fabric_RollNum + "','" + _Fabric_4_points.LotNo + "','" + _Fabric_4_points.Fabric_DefectPoint + "','" + defectPoint
                        + "','" + _Fabric_4_points.GRN_No + "','" + _Fabric_4_points.UserName
                        + "',getDate(),'" + _Fabric_4_points.Defect_Location_Length + "','" + _Fabric_4_points.Defect_Location_Width
                        + "','" + _Fabric_4_points.Defect_Position
                        + "',@DefectName,@StyleId,@CompCode,@RefNo,'" + BaleDetaildt.Rows[0]["Fabric"] + "','" + BaleDetaildt.Rows[0]["Print"]
                        + "','" + BaleDetaildt.Rows[0]["Colour"] + "','" + BaleDetaildt.Rows[0]["quality"] + "','" + _Fabric_4_points.Report
                        + "','" + BaleDetaildt.Rows[0]["AccessoryId"] + "','" + BaleDetaildt.Rows[0]["SizeId"] + "','" + BaleDetaildt.Rows[0]["TypeID"]
                        + "','" + BaleDetaildt.Rows[0]["MatType"] + "','" + _Fabric_4_points.bale_id + "',1,1,'" + (_Fabric_4_points.LoginType == "" ? "QC" : _Fabric_4_points.LoginType) + "' )";
                }
                //List<SqlParameter> objpram = new List<SqlParameter>();
                //objpram.Add(new SqlParameter("@DefectName", _Fabric_4_points.DefectName)); 
                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@DefectName", _Fabric_4_points.DefectName ?? (object) DBNull.Value),
                    new SqlParameter("@StyleId", _Fabric_4_points.StyleId ),
                    new SqlParameter("@CompCode", _Fabric_4_points.CompCode),
                    new SqlParameter("@RefNo", _Fabric_4_points.RefNo )
                };
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str, param);
            }
            return _Fabric_4_points.RefNo;
        }

        public string InsertFabric4PointBuyer(tblFabric_4_point[] _Fabric_4_points)
        {
            string str = "";
            foreach (var defectPoint in _Fabric_4_points)
            {
                if (defectPoint.MatType == "F")
                {
                    str = @"Delete from ol_Fabric_Four_Point_Buyer  where RefNo ='" + defectPoint.RefNo + "' and Grn_no ='" + defectPoint.GRN_No + "' " +
                       "and   Bale_No ='" + defectPoint.Fabric_RollNum + "'  and  LotNo ='" + defectPoint.LotNo + "'  and  FabricID ='" + defectPoint.FabricID + "'" +
                       " and  PrintID ='" + defectPoint.printID + "'  and  ColourID ='" + defectPoint.colorID + "'and  Defect_Point ='" + defectPoint.Fabric_DefectPoint + "' and  Defect_Id ='" + defectPoint.DefectPoint_ID + "' " +
                       "  and  isnull(DefectName,'') ='" + defectPoint.DefectName + "'   ";
                    // SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                    str = @"Select top " + defectPoint.NoOfDefect + "  * from ol_Fabric_Four_Point F where RefNo ='" + defectPoint.RefNo + "' and Grn_no ='" + defectPoint.GRN_No + "' " +
                        "and   Bale_No ='" + defectPoint.Fabric_RollNum + "'  and  F.LotNo ='" + defectPoint.LotNo + "'  and  F.FabricID ='" + defectPoint.FabricID + "'" +
                        " and  F.PrintID ='" + defectPoint.printID + "'  and  F.ColourID ='" + defectPoint.colorID + "' and  F.Defect_Id ='" + defectPoint.DefectPoint_ID + "' " +
                        "  and  isnull(F.DefectName,'') ='" + defectPoint.DefectName + "' and  F.Defect_Point ='" + defectPoint.Fabric_DefectPoint + "' and " + defectPoint.NoOfDefect + " > 0 ";
                    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                    foreach (DataRow row in dt.Rows)
                    {
                        str = "  insert into ol_Fabric_Four_Point_Buyer(Bale_No,LotNo, Defect_Point, Defect_Id,  GRN_No, UserName, DTTM,Defect_Location_Length,Defect_Location_Width" +
                            ",Defect_Position,DefectName ,StyleId,CompCode,RefNo,FabricId,PrintId,ColourId,QualityId) values(";
                        str += " '" + defectPoint.Fabric_RollNum + "','" + defectPoint.LotNo + "','" + defectPoint.Fabric_DefectPoint + "','" + defectPoint.DefectPoint_ID
                            + "','" + defectPoint.GRN_No + "','" + defectPoint.UserName
                            + "',getDate(),'" + row["Defect_Location_Length"] + "','" + row["Defect_Location_Width"]
                            + "','" + row["Defect_Position"]
                            + "','" + defectPoint.DefectName + "','" + defectPoint.StyleId + "','" + row["CompCode"] + "','" + defectPoint.RefNo + "','" + defectPoint.FabricID + "','" + defectPoint.printID
                            + "','" + defectPoint.colorID + "','" + row["qualityID"] + "')";

                        // SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                    }
                }
                else if (defectPoint.MatType == "A")
                {
                    str = @"Delete from ol_Fabric_Four_Point_Buyer  where RefNo ='" + defectPoint.RefNo + "' and Grn_no ='" + defectPoint.GRN_No + "' " +
                       "and   Bale_No ='" + defectPoint.Fabric_RollNum + "'  and  LotNo ='" + defectPoint.LotNo + "'  and  AccessoryId ='" + defectPoint.AccessoryId + "'" +
                       " and  TypeId ='" + defectPoint.TypeId + "'  and  ColourID ='" + defectPoint.colorID + "'and  SizeId ='" + defectPoint.SizeId + "'and  Defect_Point ='" + defectPoint.Fabric_DefectPoint + "' and  Defect_Id ='" + defectPoint.DefectPoint_ID + "' " +
                       "  and  isnull(DefectName,'') ='" + defectPoint.DefectName + "'   ";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                    str = @"Select top " + defectPoint.NoOfDefect + "  * from ol_Fabric_Four_Point F where RefNo ='" + defectPoint.RefNo + "' and Grn_no ='" + defectPoint.GRN_No + "' " +
                        "and   Bale_No ='" + defectPoint.Fabric_RollNum + "'  and  F.LotNo ='" + defectPoint.LotNo + "'  and  F.AccessoryId ='" + defectPoint.AccessoryId + "'" +
                        " and  F.TypeId ='" + defectPoint.TypeId + "' and  F.SizeId ='" + defectPoint.SizeId + "'  and  F.ColourID ='" + defectPoint.colorID + "' and  F.Defect_Id ='" + defectPoint.DefectPoint_ID + "' " +
                        "  and  isnull(F.DefectName,'') ='" + defectPoint.DefectName + "' and  F.Defect_Point ='" + defectPoint.Fabric_DefectPoint + "' and " + defectPoint.NoOfDefect + " > 0 ";
                    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                    foreach (DataRow row in dt.Rows)
                    {
                        str = "  insert into ol_Fabric_Four_Point_Buyer(Bale_No,LotNo, Defect_Point, Defect_Id,  GRN_No, UserName, DTTM,Defect_Location_Length,Defect_Location_Width" +
                            ",Defect_Position,DefectName ,StyleId,CompCode,RefNo,AccessoryId,TypeId,ColourId,SizeId,Bale_id) values(";
                        str += " '" + defectPoint.Fabric_RollNum + "','" + defectPoint.LotNo + "','" + defectPoint.Fabric_DefectPoint + "','" + defectPoint.DefectPoint_ID
                            + "','" + defectPoint.GRN_No + "','" + defectPoint.UserName
                            + "',getDate(),'" + row["Defect_Location_Length"] + "','" + row["Defect_Location_Width"]
                            + "','" + row["Defect_Position"]
                            + "','" + defectPoint.DefectName + "','" + defectPoint.StyleId + "','" + row["CompCode"] + "','" + defectPoint.RefNo + "','" + defectPoint.AccessoryId + "','" + defectPoint.TypeId
                            + "','" + defectPoint.colorID + "','" + row["SizeId"] + "','" + row["Bale_id"] + "')";

                        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                    }
                }

            }
            return "";
        }

        public string GenerateFourPointRef(string CompCode)
        {
            string str = "  Select dbo.GenerateFourPointRef('" + CompCode + "') ";

            return SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).ToString();

        }

        public string GetRefNo(tblFabric_4_point _Fabric_4_points)
        {
            string str = "";

            str = " select * from  bale_detail where bale_id = '" + _Fabric_4_points.bale_id + "' ";
            DataTable BaleDetaildt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

            if (BaleDetaildt.Rows[0]["RefNo"].ToString().Length > 3)
            {
                _Fabric_4_points.RefNo = BaleDetaildt.Rows[0]["RefNo"].ToString();
            }
            else if (BaleDetaildt.Rows[0]["MatType"].ToString() == "F")
            {
                if (_Fabric_4_points.GrnWise == 1)
                    str = " select * from  bale_detail where  RefNo = '" + _Fabric_4_points.RefNo.ToUpper() + "' and grn_no ='"
                   + _Fabric_4_points.GRN_No + "' and Fabric = '" + BaleDetaildt.Rows[0]["Fabric"]
                   + "' and [Print]  = '" + BaleDetaildt.Rows[0]["Print"] + "' and Colour= '" + BaleDetaildt.Rows[0]["Colour"] + "' ";
                else
                    str = " select * from  bale_detail where  RefNo = '" + _Fabric_4_points.RefNo.ToUpper() + "' and StyleId ='"
                       + BaleDetaildt.Rows[0]["StyleID"] + "' and Fabric = '" + BaleDetaildt.Rows[0]["Fabric"]
                       + "' and [Print]  = '" + BaleDetaildt.Rows[0]["Print"] + "' and Colour= '" + BaleDetaildt.Rows[0]["Colour"] + "' ";

                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                if (dt.Rows.Count == 0)//_Fabric_4_points.RefNo.ToUpper() == "ADD")
                {
                    _Fabric_4_points.RefNo = GenerateFourPointRef(_Fabric_4_points.CompCode);
                }
            }
            else if (BaleDetaildt.Rows[0]["MatType"].ToString() == "A")
            {
                if (_Fabric_4_points.GrnWise == 1)
                    str = " select * from  bale_detail where  RefNo = '" + _Fabric_4_points.RefNo.ToUpper() + "' and grn_no ='"
                    + _Fabric_4_points.GRN_No + "' and AccessoryId = '" + BaleDetaildt.Rows[0]["AccessoryId"]
                    + "' and [TypeId]  = '" + BaleDetaildt.Rows[0]["TypeId"] + "' and SizeId = '" + BaleDetaildt.Rows[0]["SizeId"] + "'  and Colour = '" + BaleDetaildt.Rows[0]["Colour"] + "' ";
                else
                    str = " select * from  bale_detail where  RefNo = '" + _Fabric_4_points.RefNo.ToUpper() + "' and StyleId ='"
                      + BaleDetaildt.Rows[0]["StyleID"] + "' and AccessoryId = '" + BaleDetaildt.Rows[0]["AccessoryId"]
                      + "' and [TypeId]  = '" + BaleDetaildt.Rows[0]["TypeId"] + "' and SizeId = '" + BaleDetaildt.Rows[0]["SizeId"] + "'  and Colour = '" + BaleDetaildt.Rows[0]["Colour"] + "' ";

                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
                if (dt.Rows.Count == 0)//_Fabric_4_points.RefNo.ToUpper() == "ADD")
                {
                    _Fabric_4_points.RefNo = GenerateFourPointRef(_Fabric_4_points.CompCode);
                }
            }

            return _Fabric_4_points.RefNo;
        }

        public string UpdateBaleInfo(tblFabric_4_point _Fabric_4_points)
        {
            string str = "";

            _Fabric_4_points.RefNo = GetRefNo(_Fabric_4_points);

            // str = " select * from  bale_detail where bale_id = '" + _Fabric_4_points.bale_id + "' ";
            // DataTable BaleDetaildt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];


            // str = " select * from  bale_detail where  RefNo = '" + _Fabric_4_points.RefNo.ToUpper() + "' and StyleId ='"
            //     + BaleDetaildt.Rows[0]["StyleID"]  + "' and FabricId = '" + BaleDetaildt.Rows[0]["Fabric"]
            //     + "' and PrintId  = '" + BaleDetaildt.Rows[0]["Print"] + "' and ColourId= '" + BaleDetaildt.Rows[0]["Colour"] + "' ";

            //// str = " select * from  bale_detail where  RefNo = '" + _Fabric_4_points.RefNo.ToUpper() + "'";
            // DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            // if (dt.Rows.Count == 0)//_Fabric_4_points.RefNo.ToUpper() == "ADD")
            // {
            //     _Fabric_4_points.RefNo = GenerateFourPointRef(_Fabric_4_points.CompCode);
            // }

            str = " update bale_detail Set Width ='" + _Fabric_4_points.ActualWidth + "', ActGSM ='" + _Fabric_4_points.ActualGSM + "', GSM_Aw ='" + _Fabric_4_points.GSM_Aw
                + "',ActFold='" + _Fabric_4_points.ActualLFold + "',Actlength='"
                + _Fabric_4_points.ActualRolllength + "',CutWidthStart='" + _Fabric_4_points.CutWidthStart + "',CutWidthMid='" + _Fabric_4_points.CutWidthMid + "',CutWidthEnd='"
                + _Fabric_4_points.CutWidthEnd + "',CSVStart='" + _Fabric_4_points.CSVStart + "',CSVMid='" + _Fabric_4_points.CSVMid + "',CSVEnd='" + _Fabric_4_points.CSVEnd + "',LSVStart='"
                + _Fabric_4_points.LSVStart + "',LSVMid='" + _Fabric_4_points.LSVMid + "',LSVEnd='" + _Fabric_4_points.LSVEnd + "',Bowing='" + _Fabric_4_points.Bowing
                + "',Bowing_Print='" + _Fabric_4_points.Bowing_Print + "',Skewing='"
                + _Fabric_4_points.Skewing + "',CSVariation='" + _Fabric_4_points.CSVariation + "',RefNo='" + _Fabric_4_points.RefNo + "',AvgWidth='" + _Fabric_4_points.AvgWidth + "'  where bale_id ='" + _Fabric_4_points.bale_id + "'  ";
            //+ _Fabric_4_points.Skewing + "',CSVariation='" + _Fabric_4_points.CSVariation + "',RefNo='" + _Fabric_4_points.RefNo + "'  where Grn_no ='" + _Fabric_4_points.GRN_No + "'  and Bale_no = '" + _Fabric_4_points.Fabric_RollNum + "'  and Lot_No = '" + _Fabric_4_points.LotNo + "'";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            return _Fabric_4_points.RefNo;
        }


        public string UpdateBaleCheckedLengthInfo(tblFabric_4_point _tblFabric_4_point)
        {

            string str = "";
            //str = " select * from  bale_detail where bale_id = '" + _tblFabric_4_point.bale_id + "' ";
            //DataTable BaleDetaildt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];


            //str = " select * from  bale_detail where  RefNo = '" + _tblFabric_4_point.RefNo.ToUpper() + "' and StyleId ='"
            //    + BaleDetaildt.Rows[0]["StyleID"] + "' and FabricId = '" + BaleDetaildt.Rows[0]["Fabric"]
            //    + "' and PrintId  = '" + BaleDetaildt.Rows[0]["Print"] + "' and ColourId= '" + BaleDetaildt.Rows[0]["Colour"] + "' ";

            //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            //if (dt.Rows.Count == 0)
            //{
            //    _tblFabric_4_point.RefNo = GenerateFourPointRef(_tblFabric_4_point.CompCode);
            //}
            _tblFabric_4_point.RefNo = GetRefNo(_tblFabric_4_point);

            if (_tblFabric_4_point.LoginType == "QA")
            {
                str = " UPDATE  bale_detail SET CheckedLength='" + _tblFabric_4_point.CheckedLength + "',Remark_QA='" + _tblFabric_4_point.Remark + "',ColorMatch='"
                    + _tblFabric_4_point.ColorMatch + "',ShadeLot='" + _tblFabric_4_point.ShadeLot + "',HandFeel='" + _tblFabric_4_point.HandFeel + "', Passfail_QA='" + _tblFabric_4_point.passFail
                     + "' ,CloseDTTM_QA=GetDate(),CloseBy_QA='" + _tblFabric_4_point.closedBy
                     + "'  WHERE Bale_id =   '" + _tblFabric_4_point.bale_id + "' ";
            }
            else
            {
                str = " UPDATE  bale_detail SET CheckedLength='" + _tblFabric_4_point.CheckedLength + "',Remark='" + _tblFabric_4_point.Remark + "',ColorMatch='"
                    + _tblFabric_4_point.ColorMatch + "',ShadeLot='" + _tblFabric_4_point.ShadeLot + "',HandFeel='" + _tblFabric_4_point.HandFeel + "', Passfail='" + _tblFabric_4_point.passFail
                     + "' ,CloseDTTM=GetDate(),cutWaste='" + _tblFabric_4_point.cutWaste + "',TotalPoint='" + _tblFabric_4_point.TotalPoint + "',RefNo='" + _tblFabric_4_point.RefNo + "',CloseBy='" + _tblFabric_4_point.closedBy
                     + "'  WHERE Bale_id =   '" + _tblFabric_4_point.bale_id + "' ";
            }
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            return "";
        }

        public string BaleInfoSplit(bale_detail[] _bale_details)
        {
            string str = "";
            var bale_id = 0;
            int i = 0;
            foreach (var item in _bale_details)
            {
                if (i == 0)
                {
                    str = " Update bale_detail Set quantity='" + item.quantity + "',Group_Bale_id=bale_id where bale_id = " + item.bale_id;
                }
                else
                {
                    str = " insert into bale_detail (grn_id,bale_no,quantity,bale_pass_qty,bale_rej_qty,bale_uni_qty,Width,grn_no,code,Fabric,[Print],Colour,quality,unit,Yardqty,layerlength," +
                        "shortage,CompCode,Npo_no,UnitId,Role_No,Lot_No,Shade,UserName,DTTM,ActGSM,ActFold,Actlength,CutWidthStart,CutWidthMid,CutWidthEnd,CSVStart,CSVMid,CSVEnd,LSVStart,LSVMid" +
                        ",LSVEnd,Bowing,Skewing,StyleId,CheckedLength,Passfail,CloseDTTM,CloseBy,CSVariation,ColorMatch,ShadeLot,HandFeel,Remark,RefNo,cutWaste,IsFR,Mattype,MillRole_No,MillLot_No" +
                        ",TypeId,SizeId,AccessoryId,UsedStyle,Group_Bale_id)  " +
                        "Select grn_id,'" + item.bale_no + "','" + item.quantity + "',bale_pass_qty,bale_rej_qty,bale_uni_qty,Width,grn_no,code,Fabric,[Print],Colour,quality,unit,Yardqty,layerlength," +
                        "shortage,CompCode,Npo_no,UnitId,'" + item.bale_no + "',Lot_No,Shade,'" + item.UserName + "',GetDate(),ActGSM,ActFold,Actlength,CutWidthStart,CutWidthMid,CutWidthEnd,CSVStart,CSVMid,CSVEnd,LSVStart,LSVMid" +
                        ",LSVEnd,Bowing,Skewing,StyleId,CheckedLength,Passfail,CloseDTTM,CloseBy,CSVariation,ColorMatch,ShadeLot,HandFeel,Remark,RefNo,cutWaste,IsFR,Mattype,MillRole_No,MillLot_No" +
                        ",TypeId,SizeId,AccessoryId,UsedStyle,Group_Bale_id from bale_detail  where bale_id = " + item.bale_id;
                }
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
                i++;
            }

            //if (bale_id > 0)
            //{
            //    str = " Delete from bale_detail where bale_id =  " + bale_id;
            //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
            //}
            return "Done";
        }


        public List<Dictionary<string, object>> GetFabric4PointList(int StyleId, string GRN_no, string Fabric_RollNum, string RefNo, string LotNo
            , string LoginType, int Bale_id = 0, int GrnWise = 0)
        {
            //string str = "Select F.FABRIC, Fabric_length,Fabric_RollNum,Fabric_DefectPoint,P.FabricID,  P.colorID ";
            //str += " from ol_Fabric_4_Point P Left Join FABRIC F on P.FabricID = F.id";
            //str += " Left Join ol_Fabric_Defect_Points D on D.Fabric_Point_No = F.DefectPoint_ID ";
            //str += " where Grn_no = '" + GRN_no + "'";
            ////  str += "Group by F.FABRIC, Fabric_length,Fabric_RollNum,Fabric_DefectPoint,P.FabricID ";
            //str += " Order by 6 desc  ";

            //string str = " Select  f.id ,GRN_No,  Bale_no, Defect_Point,  STRING_AGG(Defect_Id, ',') DefectPoint_IDs ,F.Defect_Location_Width ,F.Defect_Location_Length ,F.Defect_Position ";
            //str += "     , STRING_AGG(Fabric_Point_Name, ',') Fabric_Point_Name ";
            //str += "from ol_Fabric_Four_Point F "; 
            //str += "    Left Join ol_Fabric_Defect_Points D on D.Fabric_Point_No = F.Defect_Id ";
            //str += "where GRN_No =  '" + GRN_no + "'   and Bale_No = '" + Fabric_RollNum + "'  Order by F.id desc  ";
            // str += "Group by GRN_No,Bale_no,  Defect_Point,F.Defect_Location_Width ,F.Defect_Location_Length ,F.Defect_Position Order by 1 desc ";


            string str = " Select  f.id ,F.GRN_No,  F.Bale_no,F.LotNo, F.Defect_Point,  F.Defect_Id DefectPoint_IDs ,F.Defect_Location_Width ,F.Defect_Location_Length ,F.Defect_Position ";
            str += "     , isnull(F.DefectName,Fabric_Point_Name)  Fabric_Point_Name ";
            str += "from ol_Fabric_Four_Point F ";
            str += "    Left Join ol_Fabric_Defect_Points D on D.Fabric_Point_No = F.Defect_Id ";
            str += " inner join  bale_detail bd on bd.grn_no = F.GRN_No and bd.Bale_No = F.Bale_No and bd.Lot_No = F.LotNo  and bd.StyleID = F.StyleID and bd.Fabric = F.FabricID   and bd.[Print] = F.PrintID  and bd.Colour = F.ColourID  ";
            str += "where 1=1 and F.LoginType = '" + LoginType + "'";
            if (RefNo != null)
                str += "and F.RefNo =  '" + RefNo + "' ";
            if (StyleId > 0 && GrnWise == 0)
                str += "and F.StyleId =  '" + StyleId + "' ";

            if (GRN_no != null && GRN_no != "ALL")
                str += "and F.GRN_no =  '" + GRN_no + "' ";

            if (LotNo != null && LotNo != "")
                str += "and F.LotNo =  '" + LotNo + "' ";

            if (Fabric_RollNum != null)
                str += "and F.Bale_no =  '" + Fabric_RollNum + "' ";

            if (Bale_id != 0)
                str += "and bd.Bale_id =  '" + Bale_id + "' ";
            str += "  Order by F.id desc";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }

        public List<Dictionary<string, object>> GetLastDefectList(string username, string LoginType)
        {
            DataTable dt = new DataTable();
            string str = "";

            str = "   Select top 4 D.Fabric_Point_Name,D.Fabric_Point_No,max(DTTM) from ol_Fabric_Four_Point P " +
                "Left join ol_Fabric_Defect_Points D on P.Defect_Id = D.id where UserName ='" + username + "' and P.LoginType = '" + LoginType + "' Group by Defect_Id,D.Fabric_Point_No,D.Fabric_Point_Name Order by 3 desc  ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
            Dictionary<string, object> row;
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return rows;
        }

        //public List<tblFabric_4_point> GetFabric4Point(string GRN_no, string Fabric_length, string Fabric_RollNum, string FabricID, int colorID)
        //{
        //    string str = " Select GRN_No,Fabric_length,Fabric_RollNum,Fabric_DefectPoint, STRING_AGG(Defect_Id,',') DefectPoint_IDs,rolllength,receivedWidth,orderedWidth,orderedGSM,receivedGSM,colorID,C.NAME ";
        //    str += "   from ol_Fabric_Four_Point F   ";
        //    // str += " where id = '" + id + "' ";
        //    str += " where GRN_No = '" + GRN_no + "  and Bale_No = '" + Fabric_RollNum + "'  ";
        //    str += " Group by GRN_No,Fabric_length, Bale_No, Fabric_DefectPoint, FabricID ,rolllength,receivedWidth,orderedWidth,orderedGSM,receivedGSM,colorID,C.NAME";
        //    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        //    List<tblFabric_4_point> _fabrics = new List<tblFabric_4_point>();
        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        _fabrics.Add(new tblFabric_4_point
        //        {
        //            FabricID = CommonModule.ConvertStringToInt(dr["FabricID"].ToString()),
        //            GRN_No = dr["GRN_No"].ToString(),
        //            Fabric_length = dr["Fabric_length"].ToString(),
        //            Fabric_RollNum = dr["Fabric_RollNum"].ToString(),
        //            Fabric_DefectPoint = CommonModule.ConvertStringToInt(dr["Fabric_DefectPoint"].ToString()),
        //            colorID = CommonModule.ConvertStringToInt(dr["colorID"].ToString()),
        //            colorName = dr["NAME"].ToString(),
        //            DefectPoint_IDs = Array.ConvertAll(dr["DefectPoint_IDs"].ToString().Split(','), int.Parse),
        //            Rolllength = dr["Rolllength"].ToString(),
        //            ActualWidth = dr["receivedWidth"].ToString(),
        //            OrderedWidth = dr["orderedWidth"].ToString(),
        //            OrderedGSM = dr["orderedGSM"].ToString(),
        //            ActualGSM = dr["receivedGSM"].ToString(),
        //        });
        //    }
        //    return _fabrics;
        //}

    }
}