using System;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Collections.Generic;
using Microsoft.ApplicationBlocks.Data;
using EntityClass;

namespace DataAccess
{
    public class IssueData
    {
        public DataTable GetGRNDetails(string CompCode, string M_Type,string Knits_Flag)
        {
            DataTable dt = new DataTable();
            string query = "";
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                if(M_Type == "F")
                {
                    query = @"
                        SELECT  dense_rank() Over (Order by Prr.N_CompCode,Import) UnitIndex,Prr.N_CompCode FromUnit, 
                            vp.N_CompCode ToUnit, 
                            I.Challanno, 
                            I.ChallanDt, 
                            I.Vendor,  
                            Buyer.Alias AS Buyer,  
                            s.STYLENO,  
                            I.Key_number,  
                            f.Fabric, 
                                ISNULL(pr.[Name], '') AS [Print],  ISNULL(c.[NAME], '') AS [Colour],
                            Q.Quality,   
                            I.Process, 
                            I.UOM,
                            I.Width, 
                            I.Import,
                            UnitParty.id PartyId,Knits_Flag,
                            ISNULL(I.Qty, 0) - ISNULL(g.Qty, 0) AS Rec_Qty
                        FROM (
                            SELECT  Challanno,   ChallanDt,   Vendor,  Buyer,   Style,    Key_number,  Fabric,  [Print],   Colour,   Quality, 
                                   CASE   WHEN ISNULL(ProcessWf, '') = '' THEN Process  ELSE ProcessWf  END AS Process, 
                                     UOM,   Width,   SUM(Qty_issue) AS Qty,  Import, CompCode,Knits_Flag
                            FROM IssueF
                            WHERE ChallanDt >= '2025-08-01' AND Status = 'Inter Transfer' and ChallanDt <= DATEADD(d,-2,GetDate())
                                AND ISNULL(Challan_Status, 0) = 0 and case when isnull(Knits_Flag,'N') = 'Y' then 'Y' else 'N' End = '" + Knits_Flag + @"'
                            GROUP BY 
                                Challanno, ChallanDt, Vendor, Buyer, Style, Key_number, 
                                Fabric, [Print], Colour, Quality, 
                                CASE WHEN ISNULL(ProcessWf, '') = '' THEN Process ELSE ProcessWf END, 
                                UOM, Width, Import, CompCode,Knits_Flag
                        ) I
                        LEFT JOIN (
                            SELECT 
                                Po_no, Buyer, Style, Key_number, Fabric, [Print], Colour, 
                                Quality, 
                                CASE 
                                    WHEN ISNULL(ProcessWf, '') = '' THEN Process 
                                    ELSE ProcessWf 
                                END AS Process, 
                                UOM, Width, 
                                SUM(Recvd_qty) AS Qty
                            FROM grn_fab
                            WHERE Grn_dt >= '2025-08-01'
                            GROUP BY 
                                Po_no, Buyer, Style, Key_number, Fabric, [Print], Colour, Quality, 
                                CASE WHEN ISNULL(ProcessWf, '') = '' THEN Process ELSE ProcessWf END, 
                                UOM, Width
                        ) g ON  
                            g.Po_no = I.Challanno AND
                            g.Buyer = I.Buyer AND
                            g.Style = I.Style AND
                            g.Key_number = I.Key_number AND
                            g.Fabric = I.Fabric AND
                            g.[Print] = I.[Print] AND
                            g.Colour = I.Colour AND
                            g.Quality = I.Quality AND
                            g.Process = I.Process AND
                            g.UOM = I.UOM AND
                            g.Width = I.Width
					    LEFT JOIN PTY_MT Buyer on Buyer.id = I.Buyer
                        LEFT JOIN FABRIC f ON I.Fabric = f.id
                        LEFT JOIN STYLE s ON I.Style = s.id
                        LEFT JOIN COLOUR c ON c.id = I.Colour
                        LEFT JOIN QUALITY Q on Q.id = I.Quality
                        LEFT JOIN PTY_MT pt ON pt.Id = I.Vendor
                        LEFT JOIN PREMISES vp ON pt.PREMISES = vp.id
                        LEFT JOIN PREMISES prr ON prr.CompCode = I.CompCode
                        LEFT JOIN [PRINT] pr ON pr.id = I.[Print]
                        LEFT JOIN PTY_MT UnitParty ON   UnitParty.PREMISES = prr.id and UnitParty.IE_Party ='Y'
                        WHERE vp.CompCode = @CompCode and (ISNULL(I.Qty, 0) - ISNULL(g.Qty, 0)  )  > 1 ";
                }
                else if(M_Type == "A")
                {
                    query = @"SELECT   dense_rank() Over (Order by Prr.N_CompCode,Import) UnitIndex,Prr.N_CompCode FromUnit, 
                                vp.N_CompCode ToUnit, 
                                I.Challanno, 
                                I.ChallanDt,                                 
                                Buyer.Alias AS Buyer,
                                s.STYLENO, 
                                I.Key_number, 
                                A.ACCESSORY, 
                                ISNULL(pr.TYPE, '') AS [Print],
                                ISNULL(c.[NAME], '') AS [Colour],
                                Q.SIZEs,  
                                I.UOM,  
                                I.Import,
                                UnitParty.id PartyId,
                        ISNULL(I.Qty, 0) - ISNULL(g.Qty, 0) AS Rec_Qty
                    FROM (
                        SELECT  Challanno,   ChallanDt,   Vendor,  Buyer,   Style,    Key_number,  Accessory,  Size,   Colour,   Type,                                
                                 UOM,      SUM(Qty_issue) AS Qty, Import, CompCode
                        FROM IssueA
                        WHERE ChallanDt >= '2025-08-01' AND Status = 'Inter Transfer'  and ChallanDt <= DATEADD(d,-2,GetDate())
                            AND ISNULL(Challan_Status, 0) = 0
                        GROUP BY 
                            Challanno, ChallanDt, Vendor, Buyer, Style, Key_number, 
                            Accessory,  Size,   Colour,   Type,  
                            UOM, Import, CompCode
                    ) I
                    LEFT JOIN (
                        SELECT 
                            Po_no, Buyer, Style, Key_number,   Accessory,  Size,   Colour,   Type,  
                            UOM,  
                            SUM(Recvd_qty) AS Qty
                        FROM grn_Acc
                        WHERE Grn_dt >= '2025-08-01'
                        GROUP BY 
                            Po_no, Buyer, Style, Key_number,  Accessory,  Size,   Colour,   Type,  
                            UOM
                    ) g ON  
                        g.Po_no = I.Challanno AND
                        g.Buyer = I.Buyer AND
                        g.Style = I.Style AND
                        g.Key_number = I.Key_number AND
                        g.Accessory = I.Accessory AND
                        g.Size = I.Size AND
                        g.Colour = I.Colour AND
                        g.Type = I.Type AND 
                        g.UOM = I.UOM   
                                  LEFT JOIN PTY_MT Buyer on Buyer.id = I.Buyer                    
                    LEFT JOIN STYLE s ON I.Style = s.id
                                  LEFT JOIN ACCESSORY A ON A.ID = I.Accessory
                                  LEFT JOIN TYPE pr ON pr.id = I.Type
                    LEFT JOIN COLOUR c ON c.id = I.Colour
                                  Left Join Size1 Q on Q.id = I.Size
                    LEFT JOIN PTY_MT pt ON pt.Id = I.Vendor
                    LEFT JOIN PREMISES vp ON pt.PREMISES = vp.id
                    LEFT JOIN PREMISES prr ON prr.CompCode = I.CompCode
                    LEFT JOIN PTY_MT UnitParty ON   UnitParty.PREMISES = prr.id and UnitParty.IE_Party ='Y'
                    WHERE vp.CompCode = @CompCode  and     (ISNULL(I.Qty, 0) - ISNULL(g.Qty, 0))  > 1 ";
                }
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CompCode", CompCode ?? (object)DBNull.Value);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }
        #region LotIssue

     //   public DataTable GetBaleNoWithKeyNo(string keyNo, int StyleId, int Fabric, int Color, int Print, int Quality, int Accessory
     //           , int Size, int TypeId, string MatType, string Compname, string userName)
     //   {
     //       //Drop table #GrnNo
     //       string str = @" 
     //               if ('A' = '" + MatType + @"')
     //                   Begin
     //                       insert into #GrnNo
     //                       Select Grn_no   from grn_Acc where Key_Number =  '" + keyNo + @"'
     //                   End 
     //               else
     //                   Begin
     //                       Select Grn_no into #GrnNo from grn_fab where Key_Number = '" + keyNo + @"'
     //                   End
                    

     //               Select bd.grn_no
     //                ,case when bd.Mattype ='F' then F.FABRIC else A.ACCESSORY end Fabric
     //                ,case when bd.Mattype ='F' then isnull(PR.Name,'') +' '+ isnull(CO.Name,'')+ ' '+ isnull(Q.Quality,'') 
     //                 else  isnull(T.[Type],'') +' '+ isnull(CO.Name,'')+ ' '+ isnull(Sz.SIZEs,'') 
     //                end PrintColor

     //                ,bd.bale_no,bd.Lot_No,bd.quantity,bd.Actlength,bd.Width,bd.bale_id
     //                ,FP.Defect_Point
     //                ,case when bd.UnitId =2 and isnull(convert(float,bd.Actlength),0) > 0 and bd.Width > 0 then round((FP.Defect_Point) * 10000.0 /(convert(float,bd.Actlength) * bd.Width*2.54),2)
     //                 when bd.UnitId = 14   and isnull(convert(float,bd.Actlength),0) > 0 and bd.Width > 0   then round((FP.Defect_Point) * 3600.0 /(convert(float,bd.Actlength) *1.09361 * bd.Width),2) else 0 end PenaltyPoint
     //                ,UPPER(bd.Passfail) Passfail
     //                , Fr.UsedQuantity,bd.Actlength - isnull(Fr.UsedQuantity,0) LeftOver,
     //                   bd.AccessoryId,bd.SizeId,bd.TypeId,bd.Fabric FabricId,bd.Colour ColorId,bd.[Print] PrintId,bd.quality QualityId,FRT.Quantity LotQty ,bd.grn_no
     //               from bale_detail bd 
     //                 Left join 
     //               (
					//	 Select GrnNo,isnull(RollStyleID,Style) Style,Role_No,Lot_No,R.FabricID,R.PrintID,R.ColourID,R.QualityID,R.AccessoryId,R.SizeId,R.TypeID,sum(Quantity) UsedQuantity  
					//	 from Tbl_FabricRolls_Issue  R						   
					//	 Group by GrnNo,isnull(RollStyleID,Style),Role_No,Lot_No,R.FabricID,R.PrintID,R.ColourID,R.QualityID,R.AccessoryId,R.SizeId,R.TypeID
     //               ) Fr on bd.Grn_No = Fr.GrnNo and bd.StyleId = Fr.Style and bd.Role_No = Fr.Role_No and bd.Lot_No = isnull(Fr.Lot_No,'') and bd.Fabric = isnull(Fr.FabricID,0) and bd.[Print] = isnull(Fr.PrintID,0)
     //                and bd.Colour = Fr.ColourID and bd.quality = isnull(Fr.QualityID,0)  and isnull(bd.AccessoryId,0) = isnull(Fr.AccessoryId,0)  and isnull(bd.SizeId,0) = isnull(Fr.SizeId ,0)
					//  and isnull(bd.TypeID,0) = isnull(Fr.TypeID,0)
     //               Left join (Select FabricId,PrintId,ColourId,QualityId,AccessoryId,SizeId,TypeID, GRN_No,StyleId,bale_no,sum(Defect_Point) Defect_Point 
     //                from  ol_Fabric_Four_Point 
     //                Group by  GRN_No,FabricId,PrintId,ColourId,StyleId,bale_no,QualityId,AccessoryId,SizeId,TypeID
     //               ) FP on bd.grn_no = FP.GRN_No and bd.StyleId = FP.StyleId and bd.bale_no = FP.bale_no and isnull(bd.Fabric,0) = isnull(FP.FabricId,0) and isnull(bd.[Print],0) = isnull(FP.PrintId,0)
     //                and isnull(bd.colour,0) = isnull(FP.ColourId,0) and isnull(bd.quality,0) = isnull(FP.QualityId,0)  and isnull(bd.AccessoryId,0) = isnull(FP.AccessoryId ,0) 
     //                 and isnull(bd.SizeId,0) = isnull(FP.SizeId,0) and isnull(bd.TypeId,0) = isnull(FP.TypeID,0)
     //               Left join Fabric F on F.id = bd.Fabric
     //               left join [PRINT] PR on PR.id = bd.[Print]
     //               left join COLOUR CO on CO.id = bd.Colour
     //               left join QUALITY Q on Q.id = bd.quality
     //               left join ACCESSORY  A on A.id = bd.AccessoryId
     //               left join [TYPE]  T on T.id = bd.TypeId
     //               left join Size1  Sz on Sz.id = bd.SizeId
     //               LEFT JOIN Tbl_FabricRolls_temp FRT on FRT.FabricID = bd.Fabric 
					//AND FRT.PrintID = bd.[Print] AND FRT.ColourID = bd.Colour
					//AND FRT.QualityID = bd.quality AND FRT.Lot_No = bd.Lot_No
					//AND FRT.Bale_No = bd.bale_no  AND FRT.IP = '" + Compname + @"'   AND FRT.UserName = '" + userName + @"' 
     //               where 
     //               bd.Grn_no in (Select Grn_no from #GrnNo)  ";
     //       if (StyleId > 0)
     //           str += "AND bd.StyleId = '" + StyleId + @"' ";
     //       if (Fabric > 0)
     //           str += " AND  bd.Fabric = '" + Fabric + @"'  ";
     //       if (Color > 0)
     //           str += " AND  bd.Colour = '" + Color + @"' ";
     //       if (Print > 0)
     //           str += " AND bd.[Print] = '" + Print + @"' ";
     //       if (Quality > 0)
     //           str += " AND  bd.quality = '" + Quality + @"' ";
     //       if (Accessory > 0)
     //           str += " AND  bd.AccessoryId = '" + Accessory + @"' ";
     //       if (Size > 0)
     //           str += " AND  bd.SizeId = '" + Size + @"' ";
     //       if (TypeId > 0)
     //           str += "  AND bd.TypeId = '" + TypeId + @"' ";
     //       str += "  AND bd.Mattype = '" + MatType + @"' ";

     //       str += " Order by  2,3,bd.grn_no,TRY_CAST(LEFT(bd.bale_no, PATINDEX('%[^0-9]%', bd.bale_no + 'A') - 1) AS INT)  ";
     //       // string str = "  Select *  from Bale_detail    where grn_no ='" + GRN_No + "' and Fabric =" + FabricId + "  and colour =" + colorID + " Order by Lot_No,bale_no";
     //       DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
     //       //List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
     //       //Dictionary<string, object> row;
     //       //foreach (DataRow dr in dt.Rows)
     //       //{
     //       //    row = new Dictionary<string, object>();
     //       //    foreach (DataColumn col in dt.Columns)
     //       //    {
     //       //        row.Add(col.ColumnName, dr[col]);
     //       //    }
     //       //    rows.Add(row);
     //       //}
     //       return dt;
     //   }


        public DataTable GetBaleNoWithKeyNo(string keyNo, int StyleId, int Fabric, int Color, int Print, int Quality, int Accessory
            , int Size, int TypeId, string MatType, string FormType, string Compname, string userName)
        {
            string str = "";
            //Drop table #GrnNo 
            if (FormType != "GRN")
            {              
                  str = @" 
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

                     ,bd.bale_no,bd.Lot_No,bd.quantity,bd.quantity Actlength,bd.Width,bd.bale_id
                     ,FP.Defect_Point
                     ,Bd.TotalPoint PenaltyPoint
                     ,UPPER(bd.Passfail) Passfail
                     , Fr.UsedQuantity,bd.quantity - isnull(Fr.UsedQuantity,0) LeftOver,
                        bd.AccessoryId,bd.SizeId,bd.TypeId,bd.Fabric FabricId,bd.Colour ColorId,bd.[Print] PrintId,bd.quality QualityId,FRT.Quantity LotQty ,bd.grn_no
                    from bale_detail bd 
                      Left join 
                    (
						 Select GrnNo,isnull(RollStyleID,Style) Style,Role_No,Lot_No,R.FabricID,R.PrintID,R.ColourID,R.QualityID,R.AccessoryId,R.SizeId,R.TypeID,sum(Quantity) UsedQuantity  
						 from Tbl_FabricRolls_Issue  R						    
						 Group by GrnNo,isnull(RollStyleID,Style),Role_No,Lot_No,R.FabricID,R.PrintID,R.ColourID,R.QualityID,R.AccessoryId,R.SizeId,R.TypeID
                    ) Fr on bd.Grn_No = Fr.GrnNo and bd.StyleId = Fr.Style and bd.Role_No = Fr.Role_No and bd.Lot_No = isnull(Fr.Lot_No,'') and bd.Fabric = isnull(Fr.FabricID,0) and bd.[Print] = isnull(Fr.PrintID,0)
                     and bd.Colour = Fr.ColourID and bd.quality = isnull(Fr.QualityID,0)  and isnull(bd.AccessoryId,0) = isnull(Fr.AccessoryId,0)  and isnull(bd.SizeId,0) = isnull(Fr.SizeId ,0)
					  and isnull(bd.TypeID,0) = isnull(Fr.TypeID,0)
                    Left join (Select FabricId,PrintId,ColourId,QualityId,AccessoryId,SizeId,TypeID, GRN_No,StyleId,bale_no,sum(Defect_Point) Defect_Point 
                     from  ol_Fabric_Four_Point 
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
                    LEFT JOIN Tbl_FabricRolls_temp FRT on FRT.FabricID = bd.Fabric 
					AND FRT.PrintID = bd.[Print] AND FRT.ColourID = bd.Colour
					AND FRT.QualityID = bd.quality AND FRT.Lot_No = bd.Lot_No
					AND FRT.Bale_No = bd.bale_no  AND FRT.IP = '" + Compname + @"'   AND FRT.UserName = '" + userName + @"' 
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

            }
            else
            {
                str += @" 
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

                     ,bd.bale_no,bd.Lot_No,bd.quantity,bd.Actlength,bd.Width,bd.bale_id
                     ,FP.Defect_Point
                     ,Bd.TotalPoint PenaltyPoint
                     ,UPPER(bd.Passfail) Passfail
                     , Fr.UsedQuantity,PCS ,bd.Actlength - isnull(Fr.UsedQuantity,0) LeftOver,
                        bd.AccessoryId,bd.SizeId,bd.TypeId,bd.Fabric FabricId,bd.Colour ColorId,bd.[Print] PrintId,bd.quality QualityId,FRT.Quantity LotQty,FR.UsedInFabric,bd.grn_no
                    from bale_detail bd 
                    Left join 
                    (
                     Select GrnNo,Role_No,Lot_No,R.FabricID,R.PrintID,R.ColourID,R.QualityID,sum(Quantity) UsedQuantity 
                      ,sum((C.S1+C.S2+C.S3+C.S4+C.S5+C.S6+C.S7+C.S8+C.S9+C.S10+C.S11+C.S12+C.S13+C.S14+C.S15) * R.NoOfLayers) PCS,COUNT(C.Ch_ord_no) UsedInFabric
                     from Tbl_FabricRolls_Issue  R
                      Left join Tbl_CutPlanRatio C on C.Ch_Ord_No = R.PlanNo  and C.HeadID = R.MarkerNo  and C.LayerNo = R.LayerPlanNo
                     Group by GrnNo,Role_No,Lot_No,R.FabricID,R.PrintID,R.ColourID,R.QualityID
                    ) Fr on bd.Grn_No = Fr.GrnNo and bd.Role_No = Fr.Role_No and bd.Lot_No = Fr.Lot_No and bd.Fabric = Fr.FabricID and bd.[Print] = Fr.PrintID
                     and bd.Colour = Fr.ColourID and bd.quality = Fr.QualityID 
                    Left join (Select FabricId,PrintId,ColourId,QualityId,AccessoryId,SizeId,TypeID, GRN_No,StyleId,bale_no,sum(Defect_Point) Defect_Point 
                     from  ol_Fabric_Four_Point 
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
                    LEFT JOIN TBL_FabricRolls_Grn_Temp FRT on FRT.FabricID = bd.Fabric 
					AND FRT.PrintID = bd.[Print] AND FRT.ColourID = bd.Colour
					AND FRT.QualityID = bd.quality AND FRT.Lot_No = bd.Lot_No
					AND FRT.Bale_No = bd.bale_no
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
            }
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

        public int SaveLotRecord(List<LotIssue> LotIssueData, string ChallanNo, string Compcode, string Compname,
                int MFabID, int MPrintID, int MAccessoryID, int MTypeID, int MSizeID, int MColorID, int MQualityID, string KeyNo, int Styleid, string
           userName, string FormType, string MatType)
        {
            int ret = 0;

            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            conn.Open();
            if (FormType == "GRN")
            {
                if(MatType == "F")
                {
                    foreach (LotIssue row in LotIssueData)
                    {
                        string str = "DELETE FROM TBL_FabricRolls_Grn_Temp WHERE ";
                        str += "Style = '" + Styleid + "' AND ";
                        str += "KeyNumber = '" + KeyNo + "' AND ";
                        str += "Role_No = '" + row.BaleNo + "' AND ";
                        str += "Bale_No = '" + row.BaleNo + "' AND ";
                        str += "Lot_No = '" + row.LotNo + "' AND ";
                        str += "ChallanNo = '" + ChallanNo + "' AND ";
                        str += "FabricID = '" + row.Fabric + "' AND ";
                        str += "PrintID = '" + row.Print + "' AND ";
                        str += "ColourID = '" + row.Color + "' AND ";
                        str += "QualityID = '" + row.Quality + "' AND ";
                        str += "CompCode = '" + Compcode + "' AND ";
                        str += "bale_id = '" + row.BaleID + "' AND ";
                        str += "MatType = 'F' AND ";
                        str += "UserName = '" + userName + "'";
                        str += " AND IP = '" + Compname + "'";

                        ret += int.Parse(SqlHelper.ExecuteNonQuery(conn, CommandType.Text, str).ToString());
                    }


                    foreach (LotIssue row in LotIssueData)
                    {
                        string str = "INSERT INTO TBL_FabricRolls_Grn_Temp(Style,KeyNumber,Role_No," +
                                     "Bale_No,Lot_No,Quantity,ChallanNo,FabricID,PrintID,ColourID," +
                                     "QualityID,DTTM,CompCode,MatType,UserName,GrnNo,bale_id,IP)";
                        str += " VALUES('" + Styleid + "', '" + KeyNo + "', '" + row.BaleNo + "', '" + row.BaleNo + "',";
                        str += " '" + row.LotNo + "', '" + row.LotQty + "', '" + ChallanNo + "', '" + row.Fabric + "', '" + row.Print + "', '" + row.Color + "', '" + row.Quality + "', ";
                        str += " GetDate(), '" + Compcode + "', 'F', '" + userName + "', '" + row.GrnNO + "','" + row.BaleID + "','" + Compname + "')";
                        ret += int.Parse(SqlHelper.ExecuteNonQuery(conn, CommandType.Text, str).ToString());
                    }
                }
                else 
                {
                    foreach (LotIssue row in LotIssueData)
                    {
                        string str = "DELETE FROM TBL_FabricRolls_Grn_Temp WHERE ";
                        str += "Style = '" + Styleid + "' AND ";
                        str += "KeyNumber = '" + KeyNo + "' AND ";
                        str += "Role_No = '" + row.BaleNo + "' AND ";
                        str += "Bale_No = '" + row.BaleNo + "' AND ";
                        str += "Lot_No = '" + row.LotNo + "' AND ";
                        str += "ChallanNo = '" + ChallanNo + "' AND ";
                        str += "AccessoryId = '" + row.AccessoryId + "' AND ";
                        str += "SizeId = '" + row.SizeId + "' AND ";
                        str += "ColourID = '" + row.Color + "' AND ";
                        str += "TypeID = '" + row.TypeId + "' AND ";
                        str += "CompCode = '" + Compcode + "' AND ";
                        str += "bale_id = '" + row.BaleID + "' AND ";
                        str += "MatType = 'F' AND ";
                        str += "UserName = '" + userName + "'";
                        str += " AND IP = '" + Compname + "'";

                        ret += int.Parse(SqlHelper.ExecuteNonQuery(conn, CommandType.Text, str).ToString());
                    }


                    foreach (LotIssue row in LotIssueData)
                    {
                        string str = "INSERT INTO TBL_FabricRolls_Grn_Temp(Style,KeyNumber,Role_No," +
                                     "Bale_No,Lot_No,Quantity,ChallanNo,AccessoryId,SizeId,ColourID," +
                                     "TypeID,DTTM,CompCode,MatType,UserName,GrnNo,bale_id,IP)";
                        str += " VALUES('" + Styleid + "', '" + KeyNo + "', '" + row.BaleNo + "', '" + row.BaleNo + "',";
                        str += " '" + row.LotNo + "', '" + row.LotQty + "', '" + ChallanNo + "', '" + row.AccessoryId + "', '" + row.SizeId + "', '" + row.Color + "', '" + row.TypeId + "', ";
                        str += " GetDate(), '" + Compcode + "', 'F', '" + userName + "', '" + row.GrnNO + "','" + row.BaleID + "','" + Compname + "')";
                        ret += int.Parse(SqlHelper.ExecuteNonQuery(conn, CommandType.Text, str).ToString());
                    }
                }

            }
            else
            {
                if (MatType == "A")
                {
                    foreach (LotIssue row in LotIssueData)
                    {
                        string str = "DELETE FROM Tbl_FabricRolls_temp WHERE ";
                        str += "Style = '" + Styleid + "' AND ";
                        str += "KeyNumber = '" + KeyNo + "' AND ";
                        str += "Role_No = '" + row.BaleNo + "' AND ";
                        str += "Bale_No = '" + row.BaleNo + "' AND ";
                        str += "Lot_No = '" + row.LotNo + "' AND ";
                        str += "ChallanNo = '" + ChallanNo + "' AND ";
                        str += "AccessoryId = '" + row.AccessoryId + "' AND ";
                        str += "TypeID = '" + row.TypeId + "' AND ";
                        str += "ColourID = '" + row.Color + "' AND ";
                        str += "SizeId = '" + row.SizeId + "' AND ";
                        str += "CompCode = '" + Compcode + "' AND ";
                        str += "bale_id = '" + row.BaleID + "' AND ";
                        str += "MatType = 'F' AND ";
                        str += "UserName = '" + userName + "'";
                        str += " and IP = '" + Compname + "'";

                        ret += int.Parse(SqlHelper.ExecuteNonQuery(conn, CommandType.Text, str).ToString());
                    }


                    foreach (LotIssue row in LotIssueData)
                    {
                        string str = "INSERT INTO Tbl_FabricRolls_temp(Style,KeyNumber,Role_No," +
                                     "Bale_No,Lot_No,Quantity,ChallanNo,AccessoryId,TypeID,ColourID," +
                                     "SizeId,DTTM,CompCode,MatType,UserName,GrnNo,bale_id,IP)";
                        str += " VALUES('" + Styleid + "', '" + KeyNo + "', '" + row.BaleNo + "', '" + row.BaleNo + "',";
                        str += " '" + row.LotNo + "', '" + row.LotQty + "', '" + ChallanNo + "', '" + row.AccessoryId + "', '" + row.TypeId + "', '" + row.Color + "', '" + row.SizeId + "', ";
                        str += " GetDate(), '" + Compcode + "', 'F', '" + userName + "', '" + row.GrnNO + "','" + row.BaleID + "','" + Compname + "')";
                        ret += int.Parse(SqlHelper.ExecuteNonQuery(conn, CommandType.Text, str).ToString());
                    }

                    conn.Close();
                }
                else
                {
                    foreach (LotIssue row in LotIssueData)
                    {
                        string str = "DELETE FROM Tbl_FabricRolls_temp WHERE ";
                        str += "Style = '" + Styleid + "' AND ";
                        str += "KeyNumber = '" + KeyNo + "' AND ";
                        str += "Role_No = '" + row.BaleNo + "' AND ";
                        str += "Bale_No = '" + row.BaleNo + "' AND ";
                        str += "Lot_No = '" + row.LotNo + "' AND ";
                        str += "ChallanNo = '" + ChallanNo + "' AND ";
                        str += "FabricID = '" + row.Fabric + "' AND ";
                        str += "PrintID = '" + row.Print + "' AND ";
                        str += "ColourID = '" + row.Color + "' AND ";
                        str += "QualityID = '" + row.Quality + "' AND ";
                        str += "CompCode = '" + Compcode + "' AND ";
                        str += "bale_id = '" + row.BaleID + "' AND ";
                        str += "MatType = 'F' AND ";
                        str += "UserName = '" + userName + "'";
                        str += " and IP = '" + Compname + "'";

                        ret += int.Parse(SqlHelper.ExecuteNonQuery(conn, CommandType.Text, str).ToString());
                    }


                    foreach (LotIssue row in LotIssueData)
                    {
                        string str = "INSERT INTO Tbl_FabricRolls_temp(Style,KeyNumber,Role_No," +
                                     "Bale_No,Lot_No,Quantity,ChallanNo,FabricID,PrintID,ColourID," +
                                     "QualityID,DTTM,CompCode,MatType,UserName,GrnNo,bale_id,IP)";
                        str += " VALUES('" + Styleid + "', '" + KeyNo + "', '" + row.BaleNo + "', '" + row.BaleNo + "',";
                        str += " '" + row.LotNo + "', '" + row.LotQty + "', '" + ChallanNo + "', '" + row.Fabric + "', '" + row.Print + "', '" + row.Color + "', '" + row.Quality + "', ";
                        str += " GetDate(), '" + Compcode + "', 'F', '" + userName + "', '" + row.GrnNO + "','" + row.BaleID + "','" + Compname + "')";
                        ret += int.Parse(SqlHelper.ExecuteNonQuery(conn, CommandType.Text, str).ToString());
                    }

                    conn.Close();
                }
            }
            return ret;
        }

        //public class LotIssue
        //{
        //    public string Fabric { get; set; }
        //    public string Print { get; set; }
        //    public string Quality { get; set; }
        //    public string Color { get; set; }
        //    public string LotNo { get; set; }
        //    public string BaleNo { get; set; }
        //    public string LotQty { get; set; }
        //    public string BaleID { get; set; }
        //    public string GrnNO { get; set; }
        //}

        #endregion LotIssue

    }
}
