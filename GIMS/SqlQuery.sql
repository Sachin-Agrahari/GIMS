GO   
   ------------------------------------------------------30-07-2025----------------------------------------------------------
--Exec  Proc_RptFabricInsWrs 'FabricInspectionWorksheet','P2505-85-E-W-0126','','4466','45733','0','19130','','184775',''                                  
--Exec  Proc_RptFabricInsWrs 'FabricInspectionWorksheet',null,'','4466',null,null,null,null,'184775',null                                  
--     Proc_RptFabricInsWrs 'FabricInspectionWorksheet',null,'','78',0,0,null,null,'190973',null,'FP2506-62-0014'                             
 --     Proc_RptFabricInsWrs 'FabricInspectionWorksheet',null,'','3203',1419,null,14135,null,'188654',null,null                        
                  
   --Proc_RptFabricInsWrs @Action= 'FabricInspectionWorksheet', @StyleId= 187914,@FabricId=3454,@ColorId=64027,@PrintId=38126,@QualityId=16705          
 --Update ol_Fabric_Four_Point Set DefectName ='D-Pick'  where Refno = 'FP2506-25-0059' and DefectName ='D.Pick'                
              
CREATE PROCEDURE Proc_RptFabricInsWrs  
 @Action VARCHAR(50) = NULL,        
 @GrnNo VARCHAR(100) = NULL,        
 @BuyerId VARCHAR(100) = NULL,      
 @FabricId VARCHAR(100) = NULL,     
 @ColorId VARCHAR(100) = NULL,      
 @PrintId VARCHAR(100) = NULL,      
 @QualityId VARCHAR(100) = NULL,    
 @CompCode VARCHAR(100) = NULL,     
 @StyleId VARCHAR(100) = NULL,      
 @KeyNo VARCHAR(100) = NULL,        
 @RefNo VARCHAR(100)= NULL,         
 @Report int =1,           
 @Mattype varchar(100) = Null,      
 @AccessoryId VARCHAR(100) = NULL,      
 @TypeId varchar(100) = null ,    
 @SizeId Varchar(100) = null    
AS                                                              
BEGIN                                
 if(@FabricId ='')                
 Set @FabricId = '0'                
 if(@ColorId ='')                
 Set @ColorId = '0'                
        DECLARE @Colnm VARCHAR(MAX), @HeaderColnm VARCHAR(MAX), @ColCount INT = 0, @i INT = 1                     
              
 IF @Action='FabricInspectionWorksheet'      
   BEGIN        
   If @Mattype = 'A'    
   Begin    
           
        
    SELECT  PTM.NAME AS Supplier,PTY_MT.Alias AS BuyerName,ST.STYLENO,GC.Key_Number,SZ.Sizes QUALITY                              
          ,GC.Width_Wise width                               
          ,CLR.NAME  ColorName                     
          ,TY.[TYPE] PrintName                
         ,BD.ReceivingDate                                                             
         ,max(GC.DTTM) AS InspectedDate,PMS.add1                              
         ,BD.TotalRecQty                              
                                    
         ,BD.TotalInspectedQty                              
         ,BD.noofRollIsnpected                              
         ,BD.TotalRolls,AC.ACCESSORY FABRIC    
     into #TempGrnBaleAcc                              
     FROM grn_Acc GC                                                            
        LEFT JOIN COLOUR CLR ON GC.Colour=CLR.id                      
        LEFT JOIN SIZE1 SZ ON GC.Size = SZ.id                      
        LEFT JOIN PTY_MT PTM ON PTM.Id=GC.Vendor --AND PTM.TYPE='Fabric Supplier'                                                             
        LEFT JOIN PTY_MT ON PTY_MT.Id=GC.Buyer --AND PTY_MT.TYPE='Buyer'                                                            
        LEFT JOIN STYLE ST ON ST.id=GC.Style                                                            
        LEFT JOIN [TYPE] TY ON TY.Id=GC.[Type]     
        LEFT JOIN PREMISES PMS ON PMS.CompCode = GC.CompCode             
        LEFT JOIN (Select Grn_no,StyleId,AccessoryId,Colour,SizeId,TypeId, SUM(BD.quantity) TotalRecQty,max(BD.DTTM) AS ReceivingDate      
            ,SUM(case when BD.Passfail in ('pass','fail','hold','cow')  then BD.quantity else 0 end) TotalInspectedQty                              
            ,SUM(case when BD.Passfail in ('pass','fail','hold','cow')  then 1 else 0 end) noofRollIsnpected     
            ,count(distinct BD.bale_id)  TotalRolls    
         from bale_detail BD    
         Group by Grn_no,StyleId,AccessoryId,Colour,SizeId,TypeId    
         ) BD ON BD.StyleId = GC.Style  and BD.grn_no = GC.Grn_no                               
             AND BD.AccessoryId = GC.Accessory     AND BD.Colour = GC.Colour    AND BD.SizeId = GC.Size   AND BD.TypeId = GC.[Type]                      
        LEFT JOIN ACCESSORY AC ON AC.id = GC.Accessory                  
        --Left Join (Select GRN_No,bale_no,LotNo,StyleID,ColourId,AccessoryId,TypeID, SizeId              
        --  FROM ol_Fabric_Four_Point                
        --  GROUP BY GRN_No,bale_no,LotNo,StyleID,ColourId,AccessoryId,TypeID, SizeId ) FU on FU.GRN_No = BD.grn_no and  FU.Bale_No = BD.bale_no               
        --AND  FU.LotNo = BD.Lot_No and  FU.StyleID = BD.StyleID and  FU.ColourId = BD.Colour     
        --and  FU.AccessoryId = BD.AccessoryId and  FU.TypeID = BD.TypeID  and  FU.SizeId = BD.SizeId                            
     WHERE GC.Style = @StyleId and GC.Accessory = @AccessoryId                     
       AND (@ColorId IS NULL OR @ColorId = '0' OR GC.Colour = @ColorId)                                  
       AND (@TypeId IS NULL OR @TypeId = '0' OR TY.[TYPE] = @TypeId)                                  
       AND (@SizeId IS NULL OR @SizeId = '0' OR GC.Size = @SizeId)                                   
       AND (@GrnNo IS NULL OR @GrnNo = '' OR GC.Grn_no = @GrnNo)                                      
     GROUP BY  PTM.NAME  ,PTY_MT.Alias  ,ST.STYLENO,GC.Key_Number   ,PMS.add1 ,TY.[TYPE]                 
      ,GC.Width_Wise,SZ.SIZEs ,CLR.NAME ,GC.Accessory,AC.ACCESSORY    
         ,BD.TotalRecQty    
         ,BD.TotalInspectedQty                              
         ,BD.noofRollIsnpected                              
         ,BD.TotalRolls ,BD.ReceivingDate         
    
     Select Max(Supplier) Supplier,BuyerName,STYLENO ,Key_Number                             
       ,FORMAT (max(ReceivingDate),'dd-MM-yyyy')  AS ReceivingDate                                                             
       ,FORMAT(max(InspectedDate),'dd-MM-yyyy')  AS InspectedDate,Max(add1 ) add1                              
        ,dbo.fn_DistinctWords(string_Agg(QUALITY,',')) QUALITY                          
        ,dbo.fn_DistinctWords(string_Agg(width,',')) width                              
        ,dbo.fn_DistinctWords(string_Agg(ColorName,',')) AS ColorName                    
        ,dbo.fn_DistinctWords(string_Agg(PrintName,',')) AS PrintName                        
        ,sum(TotalRecQty) TotalRecQty,sum(TotalInspectedQty) TotalInspectedQty                                
        ,case when  sum(TotalRolls)  > 0 then sum(noofRollIsnpected)*100/sum(TotalRolls) else 0 end NO_OF_ROLLS_INSPECTED                              
        ,sum(noofRollIsnpected) noofRollIsnpected                              
        ,sum(TotalRolls) TotalRolls,FABRIC                              
     from #TempGrnBaleAcc                              
     Group by BuyerName,STYLENO,FABRIC ,Key_Number       
    
   End    
   else    
   Begin    
     SELECT  PTM.NAME AS Supplier,PTY_MT.Alias AS BuyerName,ST.STYLENO,GF.Key_Number,QU.QUALITY                              
          ,GF.width                               
          ,CLR.NAME    ColorName                     
          ,PR.Name PrintName                
         ,BD.ReceivingDate                                                             
         ,max(GF.DTTM) AS InspectedDate,PMS.add1                              
         ,BD.TotalRecQty                              
                                    
         ,BD.TotalInspectedQty                              
         ,BD.noofRollIsnpected                              
         ,BD.TotalRolls,FB.FABRIC    
     into #TempGrnBale                              
     FROM grn_fab GF                                                            
        LEFT JOIN COLOUR CLR ON GF.Colour=CLR.id                      
        LEFT JOIN [Print] PR ON GF.[Print]=PR.id                     
        LEFT JOIN PTY_MT PTM ON PTM.Id=GF.Vendor --AND PTM.TYPE='Fabric Supplier'                                                             
        LEFT JOIN PTY_MT ON PTY_MT.Id=GF.Buyer --AND PTY_MT.TYPE='Buyer'                                                         
        LEFT JOIN STYLE ST ON ST.id=GF.Style                                                            
        LEFT JOIN QUALITY QU ON QU.Id=GF.quality                                
        LEFT JOIN PREMISES PMS ON PMS.CompCode = GF.CompCode             
        LEFT JOIN (Select Grn_no,StyleId,Fabric,Colour,[Print],quality, SUM(BD.quantity) TotalRecQty,max(BD.DTTM) AS ReceivingDate      
            ,SUM(case when BD.Passfail in ('pass','fail','hold','cow')  then BD.quantity else 0 end) TotalInspectedQty                              
            ,SUM(case when BD.Passfail in ('pass','fail','hold','cow')  then 1 else 0 end) noofRollIsnpected     
            ,count(distinct BD.bale_id)  TotalRolls    
         from bale_detail BD    
         Group by Grn_no,StyleId,Fabric,Colour,[Print],quality    
         ) BD ON BD.StyleId = GF.Style  and BD.grn_no = GF.Grn_no                               
        AND BD.Fabric = GF.Fabric                               
        AND BD.Colour = GF.Colour  AND BD.[Print] = GF.[Print]  AND BD.quality = GF.quality                     
        LEFT JOIN FABRIC FB ON FB.id = GF.Fabric         
     WHERE GF.Style = @StyleId and GF.Fabric = @FabricId                     
       AND (@ColorId IS NULL OR @ColorId = '0' OR GF.Colour = @ColorId)                                  
       AND (@PrintId IS NULL OR @PrintId = '0' OR GF.[Print] = @PrintId)                                  
       AND (@QualityId IS NULL OR @QualityId = '0' OR GF.Quality = @QualityId)                                   
       AND (@GrnNo IS NULL OR @GrnNo = '' OR GF.Grn_no = @GrnNo)                                      
     GROUP BY  PTM.NAME  ,PTY_MT.Alias  ,ST.STYLENO,GF.Key_Number   ,PMS.add1 ,QU.QUALITY                 
      ,GF.width,PR.Name ,CLR.NAME ,FB.FABRIC ,BD.ReceivingDate        
         ,BD.TotalRecQty      
         ,BD.TotalInspectedQty                              
         ,BD.noofRollIsnpected                              
         ,BD.TotalRolls    
    
     Select Max(Supplier) Supplier,BuyerName,STYLENO ,Key_Number                             
       ,FORMAT (max(ReceivingDate),'dd-MM-yyyy')  AS ReceivingDate                                                             
       ,FORMAT(max(InspectedDate),'dd-MM-yyyy')  AS InspectedDate,Max(add1 ) add1                              
        ,dbo.fn_DistinctWords(string_Agg(QUALITY,',')) QUALITY                          
        ,dbo.fn_DistinctWords(string_Agg(width,',')) width                              
        ,dbo.fn_DistinctWords(string_Agg(ColorName,',')) AS ColorName                    
        ,dbo.fn_DistinctWords(string_Agg(PrintName,',')) AS PrintName                        
        ,sum(TotalRecQty) TotalRecQty,sum(TotalInspectedQty) TotalInspectedQty                                
        ,case when  sum(TotalRolls)  > 0 then sum(noofRollIsnpected)*100/sum(TotalRolls) else 0 end NO_OF_ROLLS_INSPECTED                              
        ,sum(noofRollIsnpected) noofRollIsnpected                              
        ,sum(TotalRolls) TotalRolls,FABRIC                              
     from #TempGrnBale                              
     Group by BuyerName,STYLENO,FABRIC ,Key_Number    
         
   End    
  --First table Start                                 
                                
                              
                       
   --First table End--                                    
                                    
   --Second table Start                                     
                                   
   SELECT * INTO #TempPointList FROM dbo.Split('1,2,3,4', ',')                                    
                                    
     SELECT      Bd.quantity ReceivedQty,Actlength,CheckedLength as CheckedLength    
  ,CAST(ROUND(TRY_CAST(Bd.Actlength AS FLOAT) * 1.09361, 2) AS FLOAT) AS YdsVal,                                  
     CSVariation,BD.bale_no, BD.Lot_No, Actlength AS Fabric_length               
     , case when isnull(BD.Remark,'') ='' then  CAST(bd.CloseDTTM AS VARCHAR) + ' / ' + E.EMPL_NAME else  BD.Remark + ' - ' + CAST(bd.CloseDTTM AS VARCHAR) + ' / ' + E.EMPL_NAME end Remark              
     ,BD.Passfail,                                  
     case when DENSE_RANK() Over (Order by   RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name))) > 8 then 'Other' else RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name)) end AS Fabric_Point_Name,                                    
     OFDP.Fabric_Point_No, T.Item,                
     case when DENSE_RANK() Over (Order by   RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name))) > 8 then 'Other' else RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name))  end +'_' + T.Item AS ColName,                                    
     BD.Width AS WidthInInch, CAST(BD.Width * 2.54 AS DECIMAL(10,2)) AS WidthInCm,                                    
     Bowing                    
     , SUM(CASE WHEN T.Item = OF4P.Defect_Point THEN 1 ELSE 0 END) AS DefectCount                           
     , DENSE_RANK() Over (Order by  RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name)))  Dns ,BD.RefNo       
  ,BD.UnitId    
   INTO #TempFourPoint                                   
   FROM bale_detail BD                                             
    left JOIN ol_Fabric_Four_Point OF4P ON BD.bale_no = OF4P.Bale_No                                     
      AND BD.grn_no = OF4P.GRN_No AND BD.Lot_No = OF4P.LotNo  and  OF4P.StyleID = BD.StyleID and OF4P.ColourId = BD.Colour and  OF4P.PrintId = BD.[Print]                
 Left Join PADS_RICHA..EMPLOYEE E on E.CODE = BD.CloseBy              
   LEFT JOIN ol_Fabric_Defect_Points OFDP ON OFDP.Fabric_Point_No = OF4P.Defect_Id                                      
   CROSS APPLY #TempPointList T                                    
     WHERE   -- isnull(OF4P.Report,0)= @Report and                             
     (OF4P.id is not null or isnull(BD.Passfail,'') in ('pass','fail','hold','cow'))                               
      AND                               
       BD.StyleId = @StyleId      
   AND (@FabricId IS NULL OR @FabricId = '0' OR BD.Fabric = @FabricId)    
   AND (@AccessoryId IS NULL OR @AccessoryId = '0' OR BD.AccessoryId = @AccessoryId)    
   AND (@ColorId IS NULL OR @ColorId = '0' OR BD.Colour = @ColorId)                                  
   AND (@TypeId IS NULL OR @TypeId = '0' OR BD.TypeId = @TypeId)                                  
   AND (@SizeId IS NULL OR @SizeId = '0' OR BD.SizeId = @SizeId)        
   AND (@PrintId IS NULL OR @PrintId = '0' OR BD.[Print] = @PrintId)                       
   AND (@QualityId IS NULL OR @QualityId = '0' OR BD.quality = @QualityId)       
    AND (@GrnNo IS NULL OR @GrnNo = '' OR BD.Grn_no = @GrnNo)                                
    AND (@RefNo IS NULL OR @RefNo = '0' OR BD.RefNo = @RefNo)                                
   GROUP BY Bd.quantity,Actlength,CheckedLength,CSVariation,RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name)), OFDP.Fabric_Point_No, T.Item,                                    
     BD.bale_no, BD.Lot_No, BD.Width, Actlength, Bowing,  BD.Remark,bd.CloseDTTM,E.EMPL_NAME,BD.Passfail,       
  OF4P.Defect_Point,BD.RefNo    ,BD.UnitId                    
                           
    Select ReceivedQty,Actlength,CheckedLength,YdsVal,CSVariation,bale_no,Lot_No,Fabric_length,isnull(Remark,'') Remark, Passfail, Fabric_Point_Name ,Fabric_Point_No ,Item, ColName, WidthInInch                     
     ,WidthInCm ,Bowing, DefectCount, sum(Item *DefectCount) Over (Partition by  bale_no,Lot_No,RefNo) TotalDefect, Dns, RefNo      
     ,UnitId    
    INTO #TempPoints                        
    from #TempFourPoint                     
                    
    -- Step 3: Build dynamic pivot columns                                    
     -- DECLARE @Colnm VARCHAR(MAX), @HeaderColnm VARCHAR(MAX), @ColCount INT = 0, @i INT = 1                                    
      SELECT @Colnm = ','+ STUFF((SELECT ',[' + ColName + ']'                                     
   FROM #TempPoints GROUP BY ColName Order by case when ColName Like'%Other%' then 1 else 0 end,ColName FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '')                                    
      SELECT @HeaderColnm = ','+  STUFF((SELECT ',SUM([' + ColName + ']) [' + ColName + ']'             
   FROM #TempPoints GROUP BY ColName Order by case when ColName Like'%Other%' then 1 else 0 end,ColName FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '')                                    
      SET @ColCount = (SELECT COUNT(DISTINCT ColName) FROM #TempPoints)                               
                                    
    if(@Colnm is null)          
    begin          
    Set @Colnm= ''          
    Set @HeaderColnm= ''          
    end          
                  
                  
          
    WHILE @ColCount < 36                                    
      BEGIN                              
    SET @Colnm += ',[Default_' + CAST(@i AS VARCHAR) + ']'                                    
    SET @HeaderColnm += ',0 AS [Default_' + CAST(@i AS VARCHAR) + ']'                                    
    SET @ColCount += 1                                    
    SET @i += 1                                    
      END                                    
                    
           
   Set @Colnm =  right( @Colnm,len(@Colnm) -1)           
   Set @HeaderColnm = right( @HeaderColnm,len(@HeaderColnm) -1)           
          
    EXEC('                                    
     SELECT ReceivedQty,Actlength,CheckedLength,YdsVal,CSVariation,bale_no, Lot_No, Fabric_length, WidthInInch, WidthInCm, Bowing,Remark,Passfail ,  TotalDefect  ,RefNo,UnitId, ' + @HeaderColnm + '                                 
      FROM #TempPoints                 
      PIVOT (                                    
    SUM(DefectCount) FOR ColName IN (' + @Colnm + ')                                    
      ) AS PVT                                    
      GROUP BY ReceivedQty,Actlength,CheckedLength,YdsVal,CSVariation,bale_no, Lot_No, Fabric_length, WidthInInch, WidthInCm, Bowing  ,Remark,Passfail,TotalDefect,RefNo,UnitId                                
      order by RefNo,len(bale_no),bale_no                                
   ')                
       --,UnitId    
   SELECT ReceivedQty,Actlength,CheckedLength,YdsVal,CSVariation,bale_no, Lot_No, Fabric_length, WidthInInch, WidthInCm, Bowing,Remark,Passfail ,  TotalDefect  ,RefNo,UnitId                                 
      FROM #TempPoints           
    GROUP BY ReceivedQty,Actlength,CheckedLength,YdsVal,CSVariation,bale_no, Lot_No, Fabric_length, WidthInInch, WidthInCm, Bowing  ,Remark,Passfail,TotalDefect,RefNo ,UnitId                               
      order by RefNo,len(bale_no),bale_no                   
          
   Select   * from #TempPoints                                
     --Second Table End                                    
                                  
                                       
  END                                 
                                   
                  
  ELSE IF @Action='FabricInspectionWorksheetBuyer'                                                      
   BEGIN               
                          
      --First table Start        
          
  If @Mattype = 'F'    
   Begin    
    SELECT  PTM.NAME AS Supplier,PTY_MT.Alias AS BuyerName,ST.STYLENO,QU.QUALITY                              
      ,GF.width                               
      ,CLR.NAME    ColorName                     
      ,PR.Name PrintName                
      ,max(BD.DTTM) AS ReceivingDate                                         
      ,max(GF.DTTM) AS InspectedDate,PMS.add1                              
   ,SUM(BD.quantity) TotalRecQty                              
                                    
      ,SUM(case when BD.Passfail in ('pass','fail','hold','cow') or FU.GRN_No is not null   then BD.quantity else 0 end) TotalInspectedQty                              
     ,SUM(case when BD.Passfail in ('pass','fail','hold','cow') or FU.GRN_No is not null  then 1 else 0 end) noofRollIsnpected                              
      ,count(distinct BD.bale_id)  TotalRolls,FB.FABRIC                  
                     
       into #TempGrnBaleBuyer               
     FROM grn_fab GF                                                            
     LEFT JOIN COLOUR CLR ON GF.Colour=CLR.id                      
     LEFT JOIN [Print] PR ON GF.[Print]=PR.id                      
     LEFT JOIN PTY_MT PTM ON PTM.Id=GF.Vendor --AND PTM.TYPE='Fabric Supplier'                                                             
     LEFT JOIN PTY_MT ON PTY_MT.Id=GF.Buyer --AND PTY_MT.TYPE='Buyer'                                                            
     LEFT JOIN STYLE ST ON ST.id=GF.Style                                                            
     LEFT JOIN QUALITY QU ON QU.Id=GF.quality                                
     LEFT JOIN PREMISES PMS ON PMS.CompCode = GF.CompCode                              
     LEFT JOIN bale_detail BD ON BD.StyleId = GF.Style  and BD.grn_no = GF.Grn_no                               
       AND BD.Fabric = GF.Fabric                               
       AND BD.Colour = GF.Colour                     
     LEFT JOIN FABRIC FB ON FB.id = GF.Fabric                  
     LEFT JOIN (Select GRN_No,bale_no,LotNo,StyleID,ColourId,PrintId               
       from ol_Fabric_Four_Point                
       Group by GRN_No,bale_no,LotNo,StyleID,ColourId,PrintId ) FU on FU.GRN_No = BD.grn_no and  FU.Bale_No = BD.bale_no               
      and  FU.LotNo = BD.Lot_No and  FU.StyleID = BD.StyleID and  FU.ColourId = BD.Colour and  FU.PrintId = BD.[Print]                              
       WHERE GF.Style = @StyleId and GF.Fabric = @FabricId                                    
     AND (@ColorId IS NULL OR @ColorId = '0' OR GF.Colour = @ColorId)                                  
     AND (@PrintId IS NULL OR @PrintId = '0' OR GF.[Print] = @PrintId)                                  
     AND (@QualityId IS NULL OR @QualityId = '0' OR GF.Quality = @QualityId)                                   
     AND (@GrnNo IS NULL OR @GrnNo = '' OR GF.Grn_no = @GrnNo)                                      
       GROUP BY  PTM.NAME  ,PTY_MT.Alias  ,ST.STYLENO    ,PMS.add1 ,QU.QUALITY                 
       ,GF.width                               
      ,PR.Name ,CLR.NAME ,FB.FABRIC                               
                              
       SELECT Max(Supplier) Supplier,BuyerName,STYLENO                              
       ,FORMAT (max(ReceivingDate),'dd-MM-yyyy')  AS ReceivingDate                                                             
       ,FORMAT(max(InspectedDate),'dd-MM-yyyy')  AS InspectedDate,Max(add1 ) add1           
     ,dbo.fn_DistinctWords(string_Agg(QUALITY,',')) QUALITY                          
     ,dbo.fn_DistinctWords(string_Agg(width,',')) width                              
     ,dbo.fn_DistinctWords(string_Agg(ColorName,',')) AS ColorName                    
     ,dbo.fn_DistinctWords(string_Agg(PrintName,',')) AS PrintName                        
     ,sum(TotalRecQty) TotalRecQty,sum(TotalInspectedQty) TotalInspectedQty                                
     ,case when  sum(TotalRolls)  > 0 then sum(noofRollIsnpected)*100/sum(TotalRolls) else 0 end NO_OF_ROLLS_INSPECTED                              
     ,sum(noofRollIsnpected) noofRollIsnpected                              
     ,sum(TotalRolls) TotalRolls,FABRIC                              
     FROM #TempGrnBaleBuyer                              
     Group by BuyerName,STYLENO,FABRIC        
   End    
  Else If @Mattype = 'A'    
   Begin    
    SELECT  PTM.NAME AS Supplier,PTY_MT.Alias AS BuyerName,ST.STYLENO,SZ.SIZEs QUALITY                              
      ,GF.Width_Wise width                               
      ,CLR.NAME    ColorName                     
      ,TY.[TYPE] PrintName                
      ,max(BD.DTTM) AS ReceivingDate                                         
      ,max(GF.DTTM) AS InspectedDate,PMS.add1                              
      ,SUM(BD.quantity) TotalRecQty                              
                                    
      ,SUM(case when BD.Passfail in ('pass','fail','hold','cow') or FU.GRN_No is not null   then BD.quantity else 0 end) TotalInspectedQty                                 ,SUM(case when BD.Passfail in ('pass','fail','hold','cow') or FU.GRN_No is not null
  
  then 1 else 0 end) noofRollIsnpected                              
      ,count(distinct BD.bale_id)  TotalRolls,AC.ACCESSORY FABRIC                  
                     
       into #TempGrnBaleBuyerAcc                              
     FROM grn_acc GF                                                            
     LEFT JOIN COLOUR CLR ON GF.Colour=CLR.id                      
     LEFT JOIN [TYPE] TY ON GF.[Type]=TY.id                      
     LEFT JOIN PTY_MT PTM ON PTM.Id=GF.Vendor --AND PTM.TYPE='Fabric Supplier'                                                             
     LEFT JOIN PTY_MT ON PTY_MT.Id=GF.Buyer --AND PTY_MT.TYPE='Buyer'                                                            
     LEFT JOIN STYLE ST ON ST.id=GF.Style                                                            
     LEFT JOIN SIZE1 SZ ON SZ.Id=GF.Size                                
     LEFT JOIN PREMISES PMS ON PMS.CompCode = GF.CompCode                              
     LEFT JOIN bale_detail BD ON BD.StyleId = GF.Style  and BD.grn_no = GF.Grn_no                               
       AND BD.Fabric = GF.Accessory                               
       AND BD.Colour = GF.Colour                     
     LEFT JOIN ACCESSORY AC ON AC.id = GF.Accessory                  
     LEFT JOIN (Select GRN_No,bale_no,LotNo,StyleID,ColourId,AccessoryId,TypeID,SizeId              
       from ol_Fabric_Four_Point                
       Group by GRN_No,bale_no,LotNo,StyleID,ColourId,AccessoryId,TypeID,SizeId  ) FU on FU.GRN_No = BD.grn_no     
     and  FU.Bale_No = BD.bale_no               
      and  FU.LotNo = BD.Lot_No and  FU.StyleID = BD.StyleID     
      and  FU.ColourId = BD.Colour and  FU.AccessoryId = BD.AccessoryId  and  FU.TypeID = BD.TypeId    
      and  FU.SizeId = BD.SizeId    
       WHERE GF.Style = @StyleId and GF.Accessory = @AccessoryId                                    
     AND (@ColorId IS NULL OR @ColorId = '0' OR GF.Colour = @ColorId)                                  
     AND (@TypeId IS NULL OR @TypeId = '0' OR GF.[Type] = @TypeId)                                  
     AND (@SizeId IS NULL OR @SizeId = '0' OR GF.Size = @SizeId)                                   
     AND (@GrnNo IS NULL OR @GrnNo = '' OR GF.Grn_no = @GrnNo)                                      
       GROUP BY  PTM.NAME  ,PTY_MT.Alias  ,ST.STYLENO    ,PMS.add1 ,SZ.SIZEs                 
       ,GF.Width_Wise                               
      ,TY.[Type] ,CLR.NAME ,AC.ACCESSORY                               
                              
       SELECT Max(Supplier) Supplier,BuyerName,STYLENO                              
       ,FORMAT (max(ReceivingDate),'dd-MM-yyyy')  AS ReceivingDate                                                             
       ,FORMAT(max(InspectedDate),'dd-MM-yyyy')  AS InspectedDate,Max(add1 ) add1           
     ,dbo.fn_DistinctWords(string_Agg(QUALITY,',')) QUALITY                          
     ,dbo.fn_DistinctWords(string_Agg(width,',')) width                              
     ,dbo.fn_DistinctWords(string_Agg(ColorName,',')) AS ColorName                    
     ,dbo.fn_DistinctWords(string_Agg(PrintName,',')) AS PrintName                        
     ,sum(TotalRecQty) TotalRecQty,sum(TotalInspectedQty) TotalInspectedQty                               
     ,case when  sum(TotalRolls)  > 0 then sum(noofRollIsnpected)*100/sum(TotalRolls) else 0 end NO_OF_ROLLS_INSPECTED                              
     ,sum(noofRollIsnpected) noofRollIsnpected                              
     ,sum(TotalRolls) TotalRolls,FABRIC                              
     FROM #TempGrnBaleBuyerAcc                              
     Group by BuyerName,STYLENO,FABRIC        
   End    
   --First table End--             
                                    
   --Second table Start                                     
                                   
   SELECT * INTO #TempPointListBuyer FROM dbo.Split('1,2,3,4', ',')                                    
                                    
    SELECT                                      
       Bd.quantity AS ReceivedQty,Actlength ,CheckedLength as CheckedLength,CAST(ROUND(TRY_CAST(Bd.quantity AS FLOAT) * 1.09361, 2) AS FLOAT) AS YdsVal,                                  
    CSVariation,BD.bale_no, BD.Lot_No, Actlength AS Fabric_length               
    , case when isnull(BD.Remark,'') ='' then  CAST(bd.CloseDTTM AS VARCHAR) + ' / ' + E.EMPL_NAME else  BD.Remark + ' / ' + CAST(bd.CloseDTTM AS VARCHAR) + ' / ' + E.EMPL_NAME end Remark              
    ,BD.Passfail,                                  
    case when DENSE_RANK() Over (Order by   RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name))) > 8 then 'Other' else RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name)) end AS Fabric_Point_Name,                                    
    OFDP.Fabric_Point_No, T.Item,                
    case when DENSE_RANK() Over (Order by   RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name))) > 8 then 'Other' else RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name))  end +'_' + T.Item AS ColName,                                    
    BD.Width AS WidthInInch, CAST(BD.Width * 2.54 AS DECIMAL(10,2)) AS WidthInCm,                                    
    Bowing                    
    , SUM(CASE WHEN T.Item = OF4P.Defect_Point THEN case when isnull(OF4P_buyer.NoofDefect,0) > 0 then OF4P_buyer.NoofDefect else OF4P.NoofDefect end ELSE 0 END) AS DefectCount                           
    , DENSE_RANK() Over (Order by  RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name)))  Dns ,BD.RefNo                          
   INTO #TempFourPointBuyer                                 
   FROM bale_detail BD                                                  
 left JOIN ( select grn_no,bale_no,LotNo,StyleID,ColourId,PrintId,FabricID,Defect_Id,DefectName,Defect_Point,count(*) NoofDefect               
   from ol_Fabric_Four_Point              
   Group by grn_no,bale_no,LotNo,StyleID,ColourId,PrintId,FabricID,Defect_Id,DefectName,Defect_Point              
     ) OF4P ON BD.bale_no = OF4P.Bale_No                                     
  AND BD.grn_no = OF4P.GRN_No AND BD.Lot_No = OF4P.LotNo  and  OF4P.StyleID = BD.StyleID and  OF4P.ColourId = BD.Colour and  OF4P.PrintId = BD.[Print]                
 left JOIN ( select grn_no,bale_no,LotNo,StyleID,ColourId,PrintId,FabricID,Defect_Id,DefectName,Defect_Point,count(*) NoofDefect               
     from ol_Fabric_Four_Point_Buyer              
     Group by grn_no,bale_no,LotNo,StyleID,ColourId,PrintId,FabricID,Defect_Id,DefectName,Defect_Point              
     ) OF4P_buyer ON BD.bale_no = OF4P.Bale_No                            
       AND BD.grn_no = OF4P_buyer.GRN_No AND BD.Lot_No = OF4P_buyer.LotNo  and  OF4P_buyer.StyleID = BD.StyleID and  OF4P_buyer.ColourId = BD.Colour               
       and  OF4P_buyer.PrintId = BD.[Print]  and  OF4P_buyer.FabricID = BD.Fabric   and  OF4P_buyer.Defect_Id = OF4P.Defect_Id               
       and  isnull(OF4P_buyer.DefectName,'') = isnull(OF4P.DefectName,'')  and  OF4P_buyer.Defect_Point = OF4P.Defect_Point              
  Left Join PADS_RICHA..EMPLOYEE E on E.CODE = BD.CloseBy              
  LEFT JOIN ol_Fabric_Defect_Points OFDP ON OFDP.Fabric_Point_No = OF4P.Defect_Id          
  CROSS APPLY #TempPointListBuyer T                                    
   WHERE   -- isnull(OF4P.Report,0)= @Report and                             
   (OF4P.NoofDefect > 0 or isnull(BD.Passfail,'') in ('pass','fail','hold','cow'))                               
    AND  BD.StyleId = @StyleId       
 AND (@FabricId IS NULL OR @FabricId = '0' OR BD.Fabric = @FabricId)    
 AND (@AccessoryId IS NULL OR @AccessoryId = '0' OR BD.Fabric = @AccessoryId)    
    AND (@ColorId IS NULL OR @ColorId = '0' OR BD.Colour = @ColorId)                                  
    AND (@PrintId IS NULL OR @PrintId = '0' OR BD.[Print] = @PrintId)                                  
    AND (@QualityId IS NULL OR @QualityId = '0' OR BD.Quality = @QualityId)        
 AND (@TypeId IS NULL OR @TypeId = '0' OR BD.Typeid = @TypeId)                   
 AND (@SizeId IS NULL OR @SizeId = '0' OR BD.SizeId = @SizeId)        
    AND (@GrnNo IS NULL OR @GrnNo = '' OR BD.Grn_no = @GrnNo)           
    AND (@RefNo IS NULL OR @RefNo = '0' OR BD.RefNo = @RefNo)                  
   GROUP BY   Bd.quantity,Actlength,CheckedLength,CSVariation,RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name)), OFDP.Fabric_Point_No, T.Item,                                    
  BD.bale_no, BD.Lot_No, BD.Width, Actlength, Bowing,  BD.Remark,bd.CloseDTTM,E.EMPL_NAME,BD.Passfail,    OF4P.Defect_Point,BD.RefNo                        
    Having SUM(CASE WHEN T.Item = OF4P.Defect_Point THEN case when isnull(OF4P_buyer.NoofDefect,0) > 0 then OF4P_buyer.NoofDefect else OF4P.NoofDefect end ELSE 0 END) > 0            
   -- or isnull(BD.Passfail,'') in ('pass','fail','hold','cow')          
            
  Select ReceivedQty,Actlength,CheckedLength,YdsVal,CSVariation,bale_no,Lot_No,Fabric_length,isnull(Remark,'') Remark, Passfail, Fabric_Point_Name ,Fabric_Point_No ,Item, ColName, WidthInInch                     
   ,WidthInCm ,Bowing, DefectCount, sum(Item *DefectCount) Over (Partition by  bale_no,Lot_No,RefNo) TotalDefect, Dns, RefNo                    
  INTO #TempPointsBuyer                        
  from #TempFourPointBuyer                    
                    
    -- Step 3: Build dynamic pivot columns                                    
                             
      SELECT @Colnm = STUFF((SELECT ',[' + ColName + ']'                                     
      FROM #TempPointsBuyer GROUP BY ColName Order by case when ColName Like'%Other%' then 1 else 0 end,ColName FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '')                                    
      SELECT @HeaderColnm = STUFF((SELECT ',SUM([' + ColName + ']) [' + ColName + ']'                                     
      FROM #TempPointsBuyer GROUP BY ColName Order by case when ColName Like'%Other%' then 1 else 0 end,ColName FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '')                                    
      SET @ColCount = (SELECT COUNT(DISTINCT ColName) FROM #TempPointsBuyer)                               
                                    
     WHILE @ColCount < 36                                    
       BEGIN                              
     SET @Colnm += ',[Default_' + CAST(@i AS VARCHAR) + ']'                                    
     SET @HeaderColnm += ',0 AS [Default_' + CAST(@i AS VARCHAR) + ']'                                    
     SET @ColCount += 1                                    
     SET @i += 1                                    
       END                                    
                                   
    EXEC('                                    
      SELECT ReceivedQty,Actlength,CheckedLength,YdsVal,CSVariation,bale_no, Lot_No, Fabric_length, WidthInInch, WidthInCm, Bowing,Remark,Passfail ,  TotalDefect  ,RefNo, ' + @HeaderColnm + '                                 
       FROM #TempPointsBuyer           
       PIVOT (                                    
     SUM(DefectCount) FOR ColName IN (' + @Colnm + ')                                    
       ) AS PVT      
       GROUP BY ReceivedQty,Actlength,CheckedLength,YdsVal,CSVariation,bale_no, Lot_No, Fabric_length, WidthInInch, WidthInCm, Bowing  ,Remark,Passfail,TotalDefect,RefNo                                
       order by RefNo,len(bale_no),bale_no                                
    ')             
           
    Select   * from #TempPointsBuyer                                
   --Second Table End                                    
                                  
                                       
  END        
 Else If @Action='GetBuyerStyleSearch'                                
   Begin                               
     --SELECT ST.id,ST.STYLENO FROM                                  
     --ol_Fabric_Four_Point FFP                                
     --LEFT JOIN STYLE ST   ON ST.id = FFP.StyleId                          
     --WHERE ST.Buyer=@BuyerId                                
     --GROUP BY ST.id,ST.STYLENO                                
     --order by ST.STYLENO            
            
   SELECT   ST.id,ST.STYLENO                     
     FROM   bale_detail BD                               
  LEFT JOIN STYLE ST   ON ST.id = BD.StyleId           
          
     WHERE          
   (  isnull(BD.Passfail,'') in ('pass','fail','hold','cow')) and          
 ST.Buyer=@BuyerId                     
    GROUP BY  ST.id,ST.STYLENO          
          
   End                                
 Else If @Action='GetRefNoByStyle'                                
   Begin                                
     --SELECT RefNo FROM                                  
     --ol_Fabric_Four_Point                                 
     --WHERE StyleId=@StyleId                              
     --GROUP BY RefNo                    
         IF @Mattype = 'A'            
           BEGIN    
       
    
       SELECT BD.RefNo FROM   bale_detail BD            
       Left JOIN ol_Fabric_Four_Point OF4P ON BD.bale_no = OF4P.Bale_No  AND BD.grn_no = OF4P.GRN_No AND BD.Lot_No = OF4P.LotNo   AND BD.StyleId = OF4P.StyleId                 
      AND BD.AccessoryId = OF4P.AccessoryId  AND BD.Colour = OF4P.ColourId                       
       WHERE           
      (OF4P.id is not null or isnull(BD.Passfail,'') in ('pass','fail','hold','cow')) and          
        BD.StyleId = @StyleId AND OF4P.AccessoryId = @AccessoryId                      
       AND (@ColorId IS NULL OR @ColorId = '0' OR BD.Colour = @ColorId)                                  
       AND (@SizeId IS NULL OR @SizeId = '0' OR BD.SizeId = @SizeId)                       
       AND (@TypeId IS NULL OR @TypeId = '0' OR BD.TypeId = @TypeId)                   
       AND (@GrnNo IS NULL OR @GrnNo = '' OR BD.grn_no = @GrnNo)                   
       GROUP BY BD.RefNo    
     END    
  ELSE     
   BEGIN    
       SELECT BD.RefNo FROM   bale_detail BD            
       Left JOIN ol_Fabric_Four_Point OF4P ON BD.bale_no = OF4P.Bale_No  AND BD.grn_no = OF4P.GRN_No AND BD.Lot_No = OF4P.LotNo   AND BD.StyleId = OF4P.StyleId                 
      AND BD.Fabric = OF4P.FabricId  AND BD.Colour = OF4P.ColourId                       
       WHERE           
      (OF4P.id is not null or isnull(BD.Passfail,'') in ('pass','fail','hold','cow')) and          
        BD.StyleId = @StyleId AND Fabric = @FabricId                      
       AND (@ColorId IS NULL OR @ColorId = '0' OR BD.Colour = @ColorId)                                  
       AND (@PrintId IS NULL OR @PrintId = '0' OR BD.[Print] = @PrintId)                       
       AND (@QualityId IS NULL OR @QualityId = '0' OR BD.quality = @QualityId)                   
       AND (@GrnNo IS NULL OR @GrnNo = '' OR BD.grn_no = @GrnNo)                   
       GROUP BY BD.RefNo      
   END    
                     
                      
   End                                
 Else If @Action='GetBuyer'                                
   Begin                                
     Select PM.id,Pm.Alias from ol_Fabric_Four_Point P                                 
     Left Join Grn_Fab GF on P.GRN_No = GF.Grn_no and P.StyleId = GF.Style                                
     Left Join PTY_MT PM on PM.ID = GF.Buyer                                
     --where P.CompCode = @CompCode                                
     Group by PM.id,Pm.Alias                                
     order by Pm.Alias                      
   End                            
 Else IF @Action='GetColorData'                        
  BEGIN        
 if @Mattype = 'F'      
  begin      
    SELECT  CLR.id DataValue,CLR.NAME DataText                       
   FROM   bale_detail BD                        
    Left JOIN ol_Fabric_Four_Point OF4P ON BD.bale_no = OF4P.Bale_No                             
    AND BD.grn_no = OF4P.GRN_No AND BD.Lot_No = OF4P.LotNo   AND BD.StyleId = OF4P.StyleId                 
    AND BD.Fabric = OF4P.FabricId  AND BD.Colour = OF4P.ColourId                       
    LEFT JOIN COLOUR CLR                       
   ON CLR.id = BD.Colour                      
   WHERE          
     (OF4P.id is not null or isnull(BD.Passfail,'') in ('pass','fail','hold','cow')) and          
   BD.StyleId = @StyleId AND Fabric = @FabricId                      
  GROUP BY CLR.id,CLR.NAME       
  End      
      Else If @Mattype = 'A'       
 Begin      
    SELECT  CLR.id DataValue,CLR.NAME DataText                       
    FROM   bale_detail BD                        
     Left JOIN ol_Fabric_Four_Point OF4P ON BD.bale_no = OF4P.Bale_No                             
     AND BD.grn_no = OF4P.GRN_No AND BD.Lot_No = OF4P.LotNo   AND BD.StyleId = OF4P.StyleId                 
     AND BD.AccessoryId = OF4P.AccessoryId  AND BD.Colour = OF4P.ColourId                       
     LEFT JOIN COLOUR CLR                       
    ON CLR.id = BD.Colour                      
    WHERE          
      (OF4P.id is not null or isnull(BD.Passfail,'') in ('pass','fail','hold','cow')) and          
    BD.StyleId = @StyleId AND OF4P.AccessoryId = @AccessoryId                      
   GROUP BY CLR.id,CLR.NAME       
  End      
   END                        
  Else IF @Action='GetPrintData'                        
   BEGIN                        
     SELECT  PRT.id DataValue,PRT.NAME DataText                       
     FROM bale_detail BD                        
     Left JOIN ol_Fabric_Four_Point OF4P ON BD.bale_no = OF4P.Bale_No                             
           AND BD.grn_no = OF4P.GRN_No AND BD.Lot_No = OF4P.LotNo   AND BD.StyleId = OF4P.StyleId                 
     AND BD.Fabric = OF4P.FabricId  AND BD.Colour = OF4P.ColourId                       
     LEFT JOIN [PRINT] PRT                       
     ON PRT.id = BD.[Print]                      
     WHERE  (OF4P.id is not null or isnull(BD.Passfail,'') in ('pass','fail','hold','cow'))           
  and BD.StyleId = @StyleId AND Fabric = @FabricId                     
  --AND BD.Colour =  @ColorId                      
    AND (@ColorId IS NULL OR @ColorId = '0' OR BD.Colour = @ColorId)                           
     GROUP BY PRT.id,PRT.NAME                      
   END                        
 Else IF @Action='GetQualityData'                        
   BEGIN                        
     SELECT  QTY.id DataValue,QTY.QUALITY DataText                       
     FROM bale_detail BD                        
     Left JOIN ol_Fabric_Four_Point OF4P ON BD.bale_no = OF4P.Bale_No                             
           AND BD.grn_no = OF4P.GRN_No AND BD.Lot_No = OF4P.LotNo     AND BD.StyleId = OF4P.StyleId                 
     AND BD.Fabric = OF4P.FabricId  AND BD.Colour = OF4P.ColourId                     
     LEFT JOIN QUALITY QTY                       
     ON QTY.id = BD.quality                      
     WHERE           
   (OF4P.id is not null or isnull(BD.Passfail,'') in ('pass','fail','hold','cow')) and          
  BD.StyleId = @StyleId AND BD.Fabric = @FabricId                 
  AND ISNULL(BD.Colour,0) =  @ColorId                 
  AND ISNULL(BD.[Print],0)= @PrintId                      
     GROUP BY QTY.id,QTY.QUALITY                      
   END                       
 Else IF @Action='GetGrnData'                        
   BEGIN                        
     SELECT BD.grn_no DataValue,BD.grn_no DataText                       
     FROM bale_detail BD                        
     Left JOIN ol_Fabric_Four_Point OF4P ON BD.bale_no = OF4P.Bale_No                             
           AND BD.grn_no = OF4P.GRN_No AND BD.Lot_No = OF4P.LotNo AND BD.StyleId = OF4P.StyleId                 
     AND BD.Fabric = OF4P.FabricId  AND BD.Colour = OF4P.ColourId                        
                        
     WHERE  (OF4P.id is not null or isnull(BD.Passfail,'') in ('pass','fail','hold','cow')) and          
  BD.StyleId = @StyleId AND BD.Fabric = @FabricId                 
  AND (@ColorId IS NULL OR @ColorId = '0' OR BD.Colour = @ColorId)                    
  AND (@PrintId IS NULL OR @PrintId = '0' OR BD.[Print] = @PrintId)                 
  AND (@QualityId IS NULL OR @QualityId = '0' OR BD.quality = @QualityId)                  
     GROUP BY BD.grn_no                   
   END        
    Else IF @Action='GetFabricData'                          
   BEGIN      
   SELECT F.FABRIC AS DataText,F.ID AS DataValue FROM       
  bale_detail BD         Inner JOIN grn_Fab GAC ON GAC.Grn_no = BD.grn_no AND BD.StyleId = GAC.Style AND BD.Colour = GAC.Colour      
    LEFT JOIN Fabric F ON F.ID = BD.Fabric      
   WHERE BD.Mattype ='F' and GAC.Buyer = @BuyerID AND BD.StyleId = @StyleId AND GAC.Key_Number = @KeyNo        
   and isnull(BD.Passfail,'') in ('pass','fail','hold','cow')      
   group by  F.FABRIC, F.ID      
   order by  F.FABRIC    
   End       
    
   Else IF @Action='GetAccessoryData'                          
   BEGIN      
  SELECT ACC.ACCESSORY AS DataText,ACC.ID AS DataValue FROM       
    bale_detail BD       
   Inner JOIN grn_acc GAC ON GAC.Grn_no = BD.grn_no AND BD.StyleId = GAC.Style AND BD.Colour = GAC.Colour      
   LEFT JOIN ACCESSORY ACC ON ACC.ID = BD.AccessoryId      
  WHERE BD.Mattype ='A' and GAC.Buyer = @BuyerID AND BD.StyleId = @StyleId AND GAC.Key_Number = @KeyNo        
  and isnull(BD.Passfail,'') in ('pass','fail','hold','cow')      
  group by ACC.ACCESSORY , ACC.ID      
  order by ACC.ACCESSORY      
   End        
   Else IF @Action='GetType'                          
   BEGIN      
  SELECT TYP.[TYPE] AS DataText,TYP.ID AS DataValue FROM       
    bale_detail BD       
   Inner JOIN grn_acc GAC ON GAC.Grn_no = BD.grn_no AND BD.StyleId = GAC.Style AND BD.Colour = GAC.Colour      
   LEFT JOIN [TYPE] TYP ON TYP.ID = BD.TypeId      
  WHERE BD.Mattype ='A' and GAC.Buyer = @BuyerID AND BD.StyleId = @StyleId AND GAC.Key_Number = @KeyNo AND BD.AccessoryId = @AccessoryId       
  and isnull(BD.Passfail,'') in ('pass','fail','hold','cow')      
  group by TYP.[TYPE], TYP.ID      
  order by TYP.[TYPE]      
  END      
   Else IF @Action='GetSize'                          
   BEGIN      
   SELECT SZ.SIZEs AS DataText,SZ.ID AS DataValue FROM       
  bale_detail BD       
    Inner JOIN grn_acc GAC ON GAC.Grn_no = BD.grn_no AND BD.StyleId = GAC.Style AND BD.Colour = GAC.Colour      
    LEFT JOIN SIZE1 SZ ON SZ.ID = BD.SizeId      
   WHERE GAC.Buyer = @BuyerID AND BD.StyleId = @StyleId and      
   BD.Mattype ='A'       
   AND GAC.Key_Number = @KeyNo        
   AND BD.AccessoryId = @AccessoryId       
   AND BD.TypeId = @TypeId       
   AND isnull(BD.Passfail,'') in ('pass','fail','hold','cow')      
   group by SZ.SIZEs,SZ.ID      
   order by SZ.SIZEs      
   End   
     
    Else If @Action='GetInspectiondate'                                
   Begin         
     IF @Mattype = 'A'            
           BEGIN    
      SELECT  FORMAT(MinDate, 'dd-MMM-yyyy') AS DataText,  
      MinDate AS DataValue  
     FROM (  
       SELECT   
        CAST(BD.DTTM AS DATE) AS OnlyDate,  
        MIN(BD.DTTM) AS MinDate  
        FROM bale_detail BD  
        LEFT JOIN ol_Fabric_Four_Point OF4P   
         ON BD.bale_no = OF4P.Bale_No    
         AND BD.grn_no = OF4P.GRN_No   
         AND BD.Lot_No = OF4P.LotNo     
         AND BD.StyleId = OF4P.StyleId                 
         AND BD.AccessoryId = OF4P.AccessoryId    
         AND BD.Colour = OF4P.ColourId                       
        WHERE           
         (OF4P.id IS NOT NULL OR ISNULL(BD.Passfail,'') IN ('pass','fail','hold','cow'))   
         AND BD.StyleId = @StyleId   
         AND OF4P.AccessoryId = @AccessoryId                      
         AND (@ColorId IS NULL OR @ColorId = '0' OR BD.Colour = @ColorId)                                  
         AND (@SizeId IS NULL OR @SizeId = '0' OR BD.SizeId = @SizeId)                       
         AND (@TypeId IS NULL OR @TypeId = '0' OR BD.TypeId = @TypeId)                   
         AND (@GrnNo IS NULL OR @GrnNo = '' OR BD.grn_no = @GrnNo)      
         AND (@RefNo IS NULL OR @RefNo = '0' OR BD.RefNo = @RefNo)   
        GROUP BY CAST(BD.DTTM AS DATE)  
        ) AS DateGroup  
       ORDER BY MinDate  
   
    END    
  ELSE     
   BEGIN    
    SELECT  FORMAT(MinDate, 'dd-MMM-yyyy') AS DataText,  
      MinDate AS DataValue  
     FROM (  
       SELECT   
        CAST(BD.DTTM AS DATE) AS OnlyDate,  
        MIN(BD.DTTM) AS MinDate  
        FROM   bale_detail BD            
        Left JOIN ol_Fabric_Four_Point OF4P ON BD.bale_no = OF4P.Bale_No   
        AND BD.grn_no = OF4P.GRN_No   
        AND BD.Lot_No = OF4P.LotNo     
        AND BD.StyleId = OF4P.StyleId                 
        AND BD.Fabric = OF4P.FabricId    
        AND BD.Colour = OF4P.ColourId                              
        WHERE           
         (OF4P.id is not null or isnull(BD.Passfail,'') in ('pass','fail','hold','cow')) and          
          BD.StyleId = @StyleId AND Fabric = @FabricId                      
             AND (@ColorId IS NULL OR @ColorId = '0' OR BD.Colour = @ColorId)                                  
             AND (@PrintId IS NULL OR @PrintId = '0' OR BD.[Print] = @PrintId)                       
             AND (@QualityId IS NULL OR @QualityId = '0' OR BD.quality = @QualityId)                   
             AND (@GrnNo IS NULL OR @GrnNo = '' OR BD.grn_no = @GrnNo)      
             AND (@RefNo IS NULL OR @RefNo = '0' OR BD.RefNo = @RefNo)  
        GROUP BY CAST(BD.DTTM AS DATE)  
        ) AS DateGroup  
       ORDER BY MinDate  
   END       
   End    
  
    Else If @Action='GetEnterByName'                                
   Begin                                
         
         IF @Mattype = 'A'            
           BEGIN    
       
    
       SELECT BD.UserName FROM   bale_detail BD            
       Left JOIN ol_Fabric_Four_Point OF4P ON BD.bale_no = OF4P.Bale_No  AND BD.grn_no = OF4P.GRN_No AND BD.Lot_No = OF4P.LotNo   AND BD.StyleId = OF4P.StyleId                 
      AND BD.AccessoryId = OF4P.AccessoryId  AND BD.Colour = OF4P.ColourId                       
       WHERE           
      (OF4P.id is not null or isnull(BD.Passfail,'') in ('pass','fail','hold','cow')) and          
        BD.StyleId = @StyleId AND OF4P.AccessoryId = @AccessoryId                      
       AND (@ColorId IS NULL OR @ColorId = '0' OR BD.Colour = @ColorId)                                  
       AND (@SizeId IS NULL OR @SizeId = '0' OR BD.SizeId = @SizeId)                       
       AND (@TypeId IS NULL OR @TypeId = '0' OR BD.TypeId = @TypeId)                   
       AND (@GrnNo IS NULL OR @GrnNo = '' OR BD.grn_no = @GrnNo)   
    AND (@RefNo IS NULL OR @RefNo = '0' OR BD.RefNo = @RefNo)  
       GROUP BY BD.UserName    
     END    
  ELSE     
   BEGIN    
       SELECT BD.UserName FROM   bale_detail BD            
       Left JOIN ol_Fabric_Four_Point OF4P ON BD.bale_no = OF4P.Bale_No  AND BD.grn_no = OF4P.GRN_No AND BD.Lot_No = OF4P.LotNo   AND BD.StyleId = OF4P.StyleId                 
      AND BD.Fabric = OF4P.FabricId  AND BD.Colour = OF4P.ColourId                       
       WHERE           
      (OF4P.id is not null or isnull(BD.Passfail,'') in ('pass','fail','hold','cow')) and          
        BD.StyleId = @StyleId AND Fabric = @FabricId                      
       AND (@ColorId IS NULL OR @ColorId = '0' OR BD.Colour = @ColorId)                                  
       AND (@PrintId IS NULL OR @PrintId = '0' OR BD.[Print] = @PrintId)                       
       AND (@QualityId IS NULL OR @QualityId = '0' OR BD.quality = @QualityId)                   
       AND (@GrnNo IS NULL OR @GrnNo = '' OR BD.grn_no = @GrnNo)      
    AND (@RefNo IS NULL OR @RefNo = '0' OR BD.RefNo = @RefNo)  
       GROUP BY BD.UserName      
   END    
                     
                      
   End      
  
END 
GO
ALTER PROCEDURE Proc_RptFabricInsWrs  
 @Action VARCHAR(50) = NULL,        
 @GrnNo VARCHAR(100) = NULL,        
 @BuyerId VARCHAR(100) = NULL,      
 @FabricId VARCHAR(100) = NULL,     
 @ColorId VARCHAR(100) = NULL,      
 @PrintId VARCHAR(100) = NULL,      
 @QualityId VARCHAR(100) = NULL,    
 @CompCode VARCHAR(100) = NULL,     
 @StyleId VARCHAR(100) = NULL,      
 @KeyNo VARCHAR(100) = NULL,        
 @RefNo VARCHAR(100)= NULL,         
 @Report int =1,           
 @Mattype varchar(100) = Null,      
 @AccessoryId VARCHAR(100) = NULL,      
 @TypeId varchar(100) = null ,    
 @SizeId Varchar(100) = null,
 @InspectionDate VARCHAR(50) = NULL,
 @EmpCode VARCHAR(50) = NULL
AS                                                              
BEGIN                                
 if(@FabricId ='')                
 Set @FabricId = '0'                
 if(@ColorId ='')                
 Set @ColorId = '0'                
        DECLARE @Colnm VARCHAR(MAX), @HeaderColnm VARCHAR(MAX), @ColCount INT = 0, @i INT = 1                     
              
 IF @Action='FabricInspectionWorksheet'      
   BEGIN        
   If @Mattype = 'A'    
   Begin    
           
        
    SELECT  PTM.NAME AS Supplier,PTY_MT.Alias AS BuyerName,ST.STYLENO,GC.Key_Number,SZ.Sizes QUALITY                              
          ,GC.Width_Wise width                               
          ,CLR.NAME  ColorName                     
          ,TY.[TYPE] PrintName                
         ,BD.ReceivingDate                                                             
         ,max(GC.DTTM) AS InspectedDate,PMS.add1                              
         ,BD.TotalRecQty                              
                                    
         ,BD.TotalInspectedQty                              
         ,BD.noofRollIsnpected                              
         ,BD.TotalRolls,AC.ACCESSORY FABRIC    
     into #TempGrnBaleAcc                              
     FROM grn_Acc GC                                                            
        LEFT JOIN COLOUR CLR ON GC.Colour=CLR.id                      
        LEFT JOIN SIZE1 SZ ON GC.Size = SZ.id                      
        LEFT JOIN PTY_MT PTM ON PTM.Id=GC.Vendor --AND PTM.TYPE='Fabric Supplier'                                                             
        LEFT JOIN PTY_MT ON PTY_MT.Id=GC.Buyer --AND PTY_MT.TYPE='Buyer'                                                            
        LEFT JOIN STYLE ST ON ST.id=GC.Style                                                            
        LEFT JOIN [TYPE] TY ON TY.Id=GC.[Type]     
        LEFT JOIN PREMISES PMS ON PMS.CompCode = GC.CompCode             
        LEFT JOIN (Select Grn_no,StyleId,AccessoryId,Colour,SizeId,TypeId, SUM(BD.quantity) TotalRecQty,max(BD.DTTM) AS ReceivingDate      
            ,SUM(case when BD.Passfail in ('pass','fail','hold','cow')  then BD.quantity else 0 end) TotalInspectedQty                              
            ,SUM(case when BD.Passfail in ('pass','fail','hold','cow')  then 1 else 0 end) noofRollIsnpected     
            ,count(distinct BD.bale_id)  TotalRolls    
         from bale_detail BD    
         Group by Grn_no,StyleId,AccessoryId,Colour,SizeId,TypeId    
         ) BD ON BD.StyleId = GC.Style  and BD.grn_no = GC.Grn_no                               
             AND BD.AccessoryId = GC.Accessory     AND BD.Colour = GC.Colour    AND BD.SizeId = GC.Size   AND BD.TypeId = GC.[Type]                      
        LEFT JOIN ACCESSORY AC ON AC.id = GC.Accessory                  
        --Left Join (Select GRN_No,bale_no,LotNo,StyleID,ColourId,AccessoryId,TypeID, SizeId              
        --  FROM ol_Fabric_Four_Point                
        --  GROUP BY GRN_No,bale_no,LotNo,StyleID,ColourId,AccessoryId,TypeID, SizeId ) FU on FU.GRN_No = BD.grn_no and  FU.Bale_No = BD.bale_no               
        --AND  FU.LotNo = BD.Lot_No and  FU.StyleID = BD.StyleID and  FU.ColourId = BD.Colour     
        --and  FU.AccessoryId = BD.AccessoryId and  FU.TypeID = BD.TypeID  and  FU.SizeId = BD.SizeId                            
     WHERE GC.Style = @StyleId and GC.Accessory = @AccessoryId                     
       AND (@ColorId IS NULL OR @ColorId = '0' OR GC.Colour = @ColorId)                                  
       AND (@TypeId IS NULL OR @TypeId = '0' OR TY.[TYPE] = @TypeId)                                  
       AND (@SizeId IS NULL OR @SizeId = '0' OR GC.Size = @SizeId)                                   
       AND (@GrnNo IS NULL OR @GrnNo = '' OR GC.Grn_no = @GrnNo)                                      
     GROUP BY  PTM.NAME  ,PTY_MT.Alias  ,ST.STYLENO,GC.Key_Number   ,PMS.add1 ,TY.[TYPE]                 
      ,GC.Width_Wise,SZ.SIZEs ,CLR.NAME ,GC.Accessory,AC.ACCESSORY    
         ,BD.TotalRecQty    
         ,BD.TotalInspectedQty                              
         ,BD.noofRollIsnpected                              
         ,BD.TotalRolls ,BD.ReceivingDate         
    
     Select Max(Supplier) Supplier,BuyerName,STYLENO ,Key_Number                             
       ,FORMAT (max(ReceivingDate),'dd-MM-yyyy')  AS ReceivingDate                                                             
       ,FORMAT(max(InspectedDate),'dd-MM-yyyy')  AS InspectedDate,Max(add1 ) add1                              
        ,dbo.fn_DistinctWords(string_Agg(QUALITY,',')) QUALITY                          
        ,dbo.fn_DistinctWords(string_Agg(width,',')) width                              
        ,dbo.fn_DistinctWords(string_Agg(ColorName,',')) AS ColorName                    
        ,dbo.fn_DistinctWords(string_Agg(PrintName,',')) AS PrintName                        
        ,sum(TotalRecQty) TotalRecQty,sum(TotalInspectedQty) TotalInspectedQty                                
        ,case when  sum(TotalRolls)  > 0 then sum(noofRollIsnpected)*100/sum(TotalRolls) else 0 end NO_OF_ROLLS_INSPECTED                              
        ,sum(noofRollIsnpected) noofRollIsnpected                              
        ,sum(TotalRolls) TotalRolls,FABRIC                              
     from #TempGrnBaleAcc                              
     Group by BuyerName,STYLENO,FABRIC ,Key_Number       
    
   End    
   else    
   Begin    
     SELECT  PTM.NAME AS Supplier,PTY_MT.Alias AS BuyerName,ST.STYLENO,GF.Key_Number,QU.QUALITY                              
          ,GF.width                               
          ,CLR.NAME    ColorName                     
          ,PR.Name PrintName                
         ,BD.ReceivingDate                                                             
         ,max(GF.DTTM) AS InspectedDate,PMS.add1                              
         ,BD.TotalRecQty                              
                                    
         ,BD.TotalInspectedQty                              
         ,BD.noofRollIsnpected                              
         ,BD.TotalRolls,FB.FABRIC    
     into #TempGrnBale                              
     FROM grn_fab GF                                                            
        LEFT JOIN COLOUR CLR ON GF.Colour=CLR.id                      
        LEFT JOIN [Print] PR ON GF.[Print]=PR.id                     
        LEFT JOIN PTY_MT PTM ON PTM.Id=GF.Vendor --AND PTM.TYPE='Fabric Supplier'                                                             
        LEFT JOIN PTY_MT ON PTY_MT.Id=GF.Buyer --AND PTY_MT.TYPE='Buyer'                                                         
        LEFT JOIN STYLE ST ON ST.id=GF.Style                                                            
        LEFT JOIN QUALITY QU ON QU.Id=GF.quality                                
        LEFT JOIN PREMISES PMS ON PMS.CompCode = GF.CompCode             
        LEFT JOIN (Select Grn_no,StyleId,Fabric,Colour,[Print],quality, SUM(BD.quantity) TotalRecQty,max(BD.DTTM) AS ReceivingDate      
            ,SUM(case when BD.Passfail in ('pass','fail','hold','cow')  then BD.quantity else 0 end) TotalInspectedQty                              
            ,SUM(case when BD.Passfail in ('pass','fail','hold','cow')  then 1 else 0 end) noofRollIsnpected     
            ,count(distinct BD.bale_id)  TotalRolls    
         from bale_detail BD    
         Group by Grn_no,StyleId,Fabric,Colour,[Print],quality    
         ) BD ON BD.StyleId = GF.Style  and BD.grn_no = GF.Grn_no                               
        AND BD.Fabric = GF.Fabric                               
        AND BD.Colour = GF.Colour  AND BD.[Print] = GF.[Print]  AND BD.quality = GF.quality                     
        LEFT JOIN FABRIC FB ON FB.id = GF.Fabric         
     WHERE GF.Style = @StyleId and GF.Fabric = @FabricId                     
       AND (@ColorId IS NULL OR @ColorId = '0' OR GF.Colour = @ColorId)                                  
       AND (@PrintId IS NULL OR @PrintId = '0' OR GF.[Print] = @PrintId)                                  
       AND (@QualityId IS NULL OR @QualityId = '0' OR GF.Quality = @QualityId)                                   
       AND (@GrnNo IS NULL OR @GrnNo = '' OR GF.Grn_no = @GrnNo)                                      
     GROUP BY  PTM.NAME  ,PTY_MT.Alias  ,ST.STYLENO,GF.Key_Number   ,PMS.add1 ,QU.QUALITY                 
      ,GF.width,PR.Name ,CLR.NAME ,FB.FABRIC ,BD.ReceivingDate        
         ,BD.TotalRecQty      
         ,BD.TotalInspectedQty                              
         ,BD.noofRollIsnpected                              
         ,BD.TotalRolls    
    
     Select Max(Supplier) Supplier,BuyerName,STYLENO ,Key_Number                             
       ,FORMAT (max(ReceivingDate),'dd-MM-yyyy')  AS ReceivingDate                                                             
       ,FORMAT(max(InspectedDate),'dd-MM-yyyy')  AS InspectedDate,Max(add1 ) add1                              
        ,dbo.fn_DistinctWords(string_Agg(QUALITY,',')) QUALITY                          
        ,dbo.fn_DistinctWords(string_Agg(width,',')) width                              
        ,dbo.fn_DistinctWords(string_Agg(ColorName,',')) AS ColorName                    
        ,dbo.fn_DistinctWords(string_Agg(PrintName,',')) AS PrintName                        
        ,sum(TotalRecQty) TotalRecQty,sum(TotalInspectedQty) TotalInspectedQty                                
        ,case when  sum(TotalRolls)  > 0 then sum(noofRollIsnpected)*100/sum(TotalRolls) else 0 end NO_OF_ROLLS_INSPECTED                              
        ,sum(noofRollIsnpected) noofRollIsnpected                              
        ,sum(TotalRolls) TotalRolls,FABRIC                              
     from #TempGrnBale                              
     Group by BuyerName,STYLENO,FABRIC ,Key_Number    
         
   End    
  --First table Start                                 
                                
                              
                       
   --First table End--                                    
                                    
   --Second table Start                                     
                                   
   SELECT * INTO #TempPointList FROM dbo.Split('1,2,3,4', ',')                                    
                                    
     SELECT      Bd.quantity ReceivedQty,Actlength,CheckedLength as CheckedLength    
  ,CAST(ROUND(TRY_CAST(Bd.Actlength AS FLOAT) * 1.09361, 2) AS FLOAT) AS YdsVal,                                  
     CSVariation,BD.bale_no, BD.Lot_No, Actlength AS Fabric_length               
     , case when isnull(BD.Remark,'') ='' then  CAST(bd.CloseDTTM AS VARCHAR) + ' / ' + E.EMPL_NAME else  BD.Remark + ' - ' + CAST(bd.CloseDTTM AS VARCHAR) + ' / ' + E.EMPL_NAME end Remark              
     ,BD.Passfail,                                  
     case when DENSE_RANK() Over (Order by   RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name))) > 8 then 'Other' else RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name)) end AS Fabric_Point_Name,                                    
     OFDP.Fabric_Point_No, T.Item,                
     case when DENSE_RANK() Over (Order by   RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name))) > 8 then 'Other' else RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name))  end +'_' + T.Item AS ColName,                                    
     BD.Width AS WidthInInch, CAST(BD.Width * 2.54 AS DECIMAL(10,2)) AS WidthInCm,                                    
     Bowing                    
     , SUM(CASE WHEN T.Item = OF4P.Defect_Point THEN 1 ELSE 0 END) AS DefectCount                           
     , DENSE_RANK() Over (Order by  RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name)))  Dns ,BD.RefNo       
  ,BD.UnitId    
   INTO #TempFourPoint                                   
   FROM bale_detail BD                                             
    left JOIN ol_Fabric_Four_Point OF4P ON BD.bale_no = OF4P.Bale_No                                     
      AND BD.grn_no = OF4P.GRN_No AND BD.Lot_No = OF4P.LotNo  and  OF4P.StyleID = BD.StyleID and OF4P.ColourId = BD.Colour and  OF4P.PrintId = BD.[Print]                
 Left Join PADS_RICHA..EMPLOYEE E on E.CODE = BD.CloseBy              
   LEFT JOIN ol_Fabric_Defect_Points OFDP ON OFDP.Fabric_Point_No = OF4P.Defect_Id                                      
   CROSS APPLY #TempPointList T                                    
     WHERE   -- isnull(OF4P.Report,0)= @Report and                             
     (OF4P.id is not null or isnull(BD.Passfail,'') in ('pass','fail','hold','cow'))                               
      AND                               
       BD.StyleId = @StyleId      
   AND (@FabricId IS NULL OR @FabricId = '0' OR BD.Fabric = @FabricId)    
   AND (@AccessoryId IS NULL OR @AccessoryId = '0' OR BD.AccessoryId = @AccessoryId)    
   AND (@ColorId IS NULL OR @ColorId = '0' OR BD.Colour = @ColorId)                                  
   AND (@TypeId IS NULL OR @TypeId = '0' OR BD.TypeId = @TypeId)                                  
   AND (@SizeId IS NULL OR @SizeId = '0' OR BD.SizeId = @SizeId)        
   AND (@PrintId IS NULL OR @PrintId = '0' OR BD.[Print] = @PrintId)                       
   AND (@QualityId IS NULL OR @QualityId = '0' OR BD.quality = @QualityId)       
    AND (@GrnNo IS NULL OR @GrnNo = '' OR BD.Grn_no = @GrnNo)                                
    AND (@RefNo IS NULL OR @RefNo = '0' OR BD.RefNo = @RefNo)
	AND (@InspectionDate IS NULL OR @InspectionDate = '0'  OR CAST(BD.CloseDTTM AS DATE)  = TRY_CAST(@InspectionDate AS DATETIME))
	AND (@EmpCode IS NULL OR @EmpCode = '0' OR BD.CloseBy = @EmpCode)
   GROUP BY Bd.quantity,Actlength,CheckedLength,CSVariation,RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name)), OFDP.Fabric_Point_No, T.Item,                                    
     BD.bale_no, BD.Lot_No, BD.Width, Actlength, Bowing,  BD.Remark,bd.CloseDTTM,E.EMPL_NAME,BD.Passfail,       
  OF4P.Defect_Point,BD.RefNo    ,BD.UnitId                    
                           
    Select ReceivedQty,Actlength,CheckedLength,YdsVal,CSVariation,bale_no,Lot_No,Fabric_length,isnull(Remark,'') Remark, Passfail, Fabric_Point_Name ,Fabric_Point_No ,Item, ColName, WidthInInch                     
     ,WidthInCm ,Bowing, DefectCount, sum(Item *DefectCount) Over (Partition by  bale_no,Lot_No,RefNo) TotalDefect, Dns, RefNo      
     ,UnitId    
    INTO #TempPoints                        
    from #TempFourPoint                     
                    
    -- Step 3: Build dynamic pivot columns                                    
     -- DECLARE @Colnm VARCHAR(MAX), @HeaderColnm VARCHAR(MAX), @ColCount INT = 0, @i INT = 1                                    
      SELECT @Colnm = ','+ STUFF((SELECT ',[' + ColName + ']'                                     
   FROM #TempPoints GROUP BY ColName Order by case when ColName Like'%Other%' then 1 else 0 end,ColName FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '')                                    
      SELECT @HeaderColnm = ','+  STUFF((SELECT ',SUM([' + ColName + ']) [' + ColName + ']'             
   FROM #TempPoints GROUP BY ColName Order by case when ColName Like'%Other%' then 1 else 0 end,ColName FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '')                                    
      SET @ColCount = (SELECT COUNT(DISTINCT ColName) FROM #TempPoints)                               
                                    
    if(@Colnm is null)          
    begin          
    Set @Colnm= ''          
    Set @HeaderColnm= ''          
    end          
                  
                  
          
    WHILE @ColCount < 36                                    
      BEGIN                              
    SET @Colnm += ',[Default_' + CAST(@i AS VARCHAR) + ']'                                    
    SET @HeaderColnm += ',0 AS [Default_' + CAST(@i AS VARCHAR) + ']'                                    
    SET @ColCount += 1                                    
    SET @i += 1                                    
      END                                    
                    
           
   Set @Colnm =  right( @Colnm,len(@Colnm) -1)           
   Set @HeaderColnm = right( @HeaderColnm,len(@HeaderColnm) -1)           
          
    EXEC('                                    
     SELECT ReceivedQty,Actlength,CheckedLength,YdsVal,CSVariation,bale_no, Lot_No, Fabric_length, WidthInInch, WidthInCm, Bowing,Remark,Passfail ,  TotalDefect  ,RefNo,UnitId, ' + @HeaderColnm + '                                 
      FROM #TempPoints                 
      PIVOT (                                    
    SUM(DefectCount) FOR ColName IN (' + @Colnm + ')                                    
      ) AS PVT                                    
      GROUP BY ReceivedQty,Actlength,CheckedLength,YdsVal,CSVariation,bale_no, Lot_No, Fabric_length, WidthInInch, WidthInCm, Bowing  ,Remark,Passfail,TotalDefect,RefNo,UnitId                                
      order by RefNo,len(bale_no),bale_no                                
   ')                
       --,UnitId    
   SELECT ReceivedQty,Actlength,CheckedLength,YdsVal,CSVariation,bale_no, Lot_No, Fabric_length, WidthInInch, WidthInCm, Bowing,Remark,Passfail ,  TotalDefect  ,RefNo,UnitId                                 
      FROM #TempPoints           
    GROUP BY ReceivedQty,Actlength,CheckedLength,YdsVal,CSVariation,bale_no, Lot_No, Fabric_length, WidthInInch, WidthInCm, Bowing  ,Remark,Passfail,TotalDefect,RefNo ,UnitId                               
      order by RefNo,len(bale_no),bale_no                   
          
   Select   * from #TempPoints                                
     --Second Table End                                    
                                  
                                       
  END                                 
                                   
                  
  ELSE IF @Action='FabricInspectionWorksheetBuyer'                                                      
   BEGIN               
                          
      --First table Start        
          
  If @Mattype = 'F'    
   Begin    
    SELECT  PTM.NAME AS Supplier,PTY_MT.Alias AS BuyerName,ST.STYLENO,QU.QUALITY                              
      ,GF.width                               
      ,CLR.NAME    ColorName                     
      ,PR.Name PrintName                
      ,max(BD.DTTM) AS ReceivingDate                                         
      ,max(GF.DTTM) AS InspectedDate,PMS.add1                              
   ,SUM(BD.quantity) TotalRecQty                              
                                    
      ,SUM(case when BD.Passfail in ('pass','fail','hold','cow') or FU.GRN_No is not null   then BD.quantity else 0 end) TotalInspectedQty                              
     ,SUM(case when BD.Passfail in ('pass','fail','hold','cow') or FU.GRN_No is not null  then 1 else 0 end) noofRollIsnpected                              
      ,count(distinct BD.bale_id)  TotalRolls,FB.FABRIC                  
                     
       into #TempGrnBaleBuyer               
     FROM grn_fab GF                                                            
     LEFT JOIN COLOUR CLR ON GF.Colour=CLR.id                      
     LEFT JOIN [Print] PR ON GF.[Print]=PR.id                      
     LEFT JOIN PTY_MT PTM ON PTM.Id=GF.Vendor --AND PTM.TYPE='Fabric Supplier'                                                             
     LEFT JOIN PTY_MT ON PTY_MT.Id=GF.Buyer --AND PTY_MT.TYPE='Buyer'                                                            
     LEFT JOIN STYLE ST ON ST.id=GF.Style                                                            
     LEFT JOIN QUALITY QU ON QU.Id=GF.quality                                
     LEFT JOIN PREMISES PMS ON PMS.CompCode = GF.CompCode                              
     LEFT JOIN bale_detail BD ON BD.StyleId = GF.Style  and BD.grn_no = GF.Grn_no                               
       AND BD.Fabric = GF.Fabric                               
       AND BD.Colour = GF.Colour                     
     LEFT JOIN FABRIC FB ON FB.id = GF.Fabric                  
     LEFT JOIN (Select GRN_No,bale_no,LotNo,StyleID,ColourId,PrintId               
       from ol_Fabric_Four_Point                
       Group by GRN_No,bale_no,LotNo,StyleID,ColourId,PrintId ) FU on FU.GRN_No = BD.grn_no and  FU.Bale_No = BD.bale_no               
      and  FU.LotNo = BD.Lot_No and  FU.StyleID = BD.StyleID and  FU.ColourId = BD.Colour and  FU.PrintId = BD.[Print]                              
       WHERE GF.Style = @StyleId and GF.Fabric = @FabricId                                    
     AND (@ColorId IS NULL OR @ColorId = '0' OR GF.Colour = @ColorId)                                  
     AND (@PrintId IS NULL OR @PrintId = '0' OR GF.[Print] = @PrintId)                                  
     AND (@QualityId IS NULL OR @QualityId = '0' OR GF.Quality = @QualityId)                                   
     AND (@GrnNo IS NULL OR @GrnNo = '' OR GF.Grn_no = @GrnNo)                                      
       GROUP BY  PTM.NAME  ,PTY_MT.Alias  ,ST.STYLENO    ,PMS.add1 ,QU.QUALITY                 
       ,GF.width                               
      ,PR.Name ,CLR.NAME ,FB.FABRIC                               
                              
       SELECT Max(Supplier) Supplier,BuyerName,STYLENO                              
       ,FORMAT (max(ReceivingDate),'dd-MM-yyyy')  AS ReceivingDate                                                             
       ,FORMAT(max(InspectedDate),'dd-MM-yyyy')  AS InspectedDate,Max(add1 ) add1           
     ,dbo.fn_DistinctWords(string_Agg(QUALITY,',')) QUALITY                          
     ,dbo.fn_DistinctWords(string_Agg(width,',')) width                              
     ,dbo.fn_DistinctWords(string_Agg(ColorName,',')) AS ColorName                    
     ,dbo.fn_DistinctWords(string_Agg(PrintName,',')) AS PrintName                        
     ,sum(TotalRecQty) TotalRecQty,sum(TotalInspectedQty) TotalInspectedQty                                
     ,case when  sum(TotalRolls)  > 0 then sum(noofRollIsnpected)*100/sum(TotalRolls) else 0 end NO_OF_ROLLS_INSPECTED                              
     ,sum(noofRollIsnpected) noofRollIsnpected                              
     ,sum(TotalRolls) TotalRolls,FABRIC                              
     FROM #TempGrnBaleBuyer                              
     Group by BuyerName,STYLENO,FABRIC        
   End    
  Else If @Mattype = 'A'    
   Begin    
    SELECT  PTM.NAME AS Supplier,PTY_MT.Alias AS BuyerName,ST.STYLENO,SZ.SIZEs QUALITY                              
      ,GF.Width_Wise width                               
      ,CLR.NAME    ColorName                     
      ,TY.[TYPE] PrintName                
      ,max(BD.DTTM) AS ReceivingDate                                         
      ,max(GF.DTTM) AS InspectedDate,PMS.add1                              
      ,SUM(BD.quantity) TotalRecQty                              
                                    
      ,SUM(case when BD.Passfail in ('pass','fail','hold','cow') or FU.GRN_No is not null   then BD.quantity else 0 end) TotalInspectedQty                                 ,SUM(case when BD.Passfail in ('pass','fail','hold','cow') or FU.GRN_No is not null
  
  then 1 else 0 end) noofRollIsnpected                              
      ,count(distinct BD.bale_id)  TotalRolls,AC.ACCESSORY FABRIC                  
                     
       into #TempGrnBaleBuyerAcc                              
     FROM grn_acc GF                                                            
     LEFT JOIN COLOUR CLR ON GF.Colour=CLR.id                      
     LEFT JOIN [TYPE] TY ON GF.[Type]=TY.id                      
     LEFT JOIN PTY_MT PTM ON PTM.Id=GF.Vendor --AND PTM.TYPE='Fabric Supplier'                                                             
     LEFT JOIN PTY_MT ON PTY_MT.Id=GF.Buyer --AND PTY_MT.TYPE='Buyer'                                                            
     LEFT JOIN STYLE ST ON ST.id=GF.Style                                                            
     LEFT JOIN SIZE1 SZ ON SZ.Id=GF.Size                                
     LEFT JOIN PREMISES PMS ON PMS.CompCode = GF.CompCode                              
     LEFT JOIN bale_detail BD ON BD.StyleId = GF.Style  and BD.grn_no = GF.Grn_no                               
       AND BD.Fabric = GF.Accessory                               
       AND BD.Colour = GF.Colour                     
     LEFT JOIN ACCESSORY AC ON AC.id = GF.Accessory                  
     LEFT JOIN (Select GRN_No,bale_no,LotNo,StyleID,ColourId,AccessoryId,TypeID,SizeId              
       from ol_Fabric_Four_Point                
       Group by GRN_No,bale_no,LotNo,StyleID,ColourId,AccessoryId,TypeID,SizeId  ) FU on FU.GRN_No = BD.grn_no     
     and  FU.Bale_No = BD.bale_no               
      and  FU.LotNo = BD.Lot_No and  FU.StyleID = BD.StyleID     
      and  FU.ColourId = BD.Colour and  FU.AccessoryId = BD.AccessoryId  and  FU.TypeID = BD.TypeId    
      and  FU.SizeId = BD.SizeId    
       WHERE GF.Style = @StyleId and GF.Accessory = @AccessoryId                                    
     AND (@ColorId IS NULL OR @ColorId = '0' OR GF.Colour = @ColorId)                                  
     AND (@TypeId IS NULL OR @TypeId = '0' OR GF.[Type] = @TypeId)                                  
     AND (@SizeId IS NULL OR @SizeId = '0' OR GF.Size = @SizeId)                                   
     AND (@GrnNo IS NULL OR @GrnNo = '' OR GF.Grn_no = @GrnNo)                                      
       GROUP BY  PTM.NAME  ,PTY_MT.Alias  ,ST.STYLENO    ,PMS.add1 ,SZ.SIZEs                 
       ,GF.Width_Wise                               
      ,TY.[Type] ,CLR.NAME ,AC.ACCESSORY                               
                              
       SELECT Max(Supplier) Supplier,BuyerName,STYLENO                              
       ,FORMAT (max(ReceivingDate),'dd-MM-yyyy')  AS ReceivingDate                                                             
       ,FORMAT(max(InspectedDate),'dd-MM-yyyy')  AS InspectedDate,Max(add1 ) add1           
     ,dbo.fn_DistinctWords(string_Agg(QUALITY,',')) QUALITY                          
     ,dbo.fn_DistinctWords(string_Agg(width,',')) width                              
     ,dbo.fn_DistinctWords(string_Agg(ColorName,',')) AS ColorName                    
     ,dbo.fn_DistinctWords(string_Agg(PrintName,',')) AS PrintName                        
     ,sum(TotalRecQty) TotalRecQty,sum(TotalInspectedQty) TotalInspectedQty                               
     ,case when  sum(TotalRolls)  > 0 then sum(noofRollIsnpected)*100/sum(TotalRolls) else 0 end NO_OF_ROLLS_INSPECTED                              
     ,sum(noofRollIsnpected) noofRollIsnpected                              
     ,sum(TotalRolls) TotalRolls,FABRIC                              
     FROM #TempGrnBaleBuyerAcc                              
     Group by BuyerName,STYLENO,FABRIC        
   End    
   --First table End--             
                                    
   --Second table Start                                     
                                   
   SELECT * INTO #TempPointListBuyer FROM dbo.Split('1,2,3,4', ',')                                    
                                    
    SELECT                                      
       Bd.quantity AS ReceivedQty,Actlength ,CheckedLength as CheckedLength,CAST(ROUND(TRY_CAST(Bd.quantity AS FLOAT) * 1.09361, 2) AS FLOAT) AS YdsVal,                                  
    CSVariation,BD.bale_no, BD.Lot_No, Actlength AS Fabric_length               
    , case when isnull(BD.Remark,'') ='' then  CAST(bd.CloseDTTM AS VARCHAR) + ' / ' + E.EMPL_NAME else  BD.Remark + ' / ' + CAST(bd.CloseDTTM AS VARCHAR) + ' / ' + E.EMPL_NAME end Remark              
    ,BD.Passfail,                                  
    case when DENSE_RANK() Over (Order by   RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name))) > 8 then 'Other' else RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name)) end AS Fabric_Point_Name,                                    
    OFDP.Fabric_Point_No, T.Item,                
    case when DENSE_RANK() Over (Order by   RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name))) > 8 then 'Other' else RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name))  end +'_' + T.Item AS ColName,                                    
    BD.Width AS WidthInInch, CAST(BD.Width * 2.54 AS DECIMAL(10,2)) AS WidthInCm,                                    
    Bowing                    
    , SUM(CASE WHEN T.Item = OF4P.Defect_Point THEN case when isnull(OF4P_buyer.NoofDefect,0) > 0 then OF4P_buyer.NoofDefect else OF4P.NoofDefect end ELSE 0 END) AS DefectCount                           
    , DENSE_RANK() Over (Order by  RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name)))  Dns ,BD.RefNo                          
   INTO #TempFourPointBuyer                                 
   FROM bale_detail BD                                                  
 left JOIN ( select grn_no,bale_no,LotNo,StyleID,ColourId,PrintId,FabricID,Defect_Id,DefectName,Defect_Point,count(*) NoofDefect               
   from ol_Fabric_Four_Point              
   Group by grn_no,bale_no,LotNo,StyleID,ColourId,PrintId,FabricID,Defect_Id,DefectName,Defect_Point              
     ) OF4P ON BD.bale_no = OF4P.Bale_No                                     
  AND BD.grn_no = OF4P.GRN_No AND BD.Lot_No = OF4P.LotNo  and  OF4P.StyleID = BD.StyleID and  OF4P.ColourId = BD.Colour and  OF4P.PrintId = BD.[Print]                
 left JOIN ( select grn_no,bale_no,LotNo,StyleID,ColourId,PrintId,FabricID,Defect_Id,DefectName,Defect_Point,count(*) NoofDefect               
     from ol_Fabric_Four_Point_Buyer              
     Group by grn_no,bale_no,LotNo,StyleID,ColourId,PrintId,FabricID,Defect_Id,DefectName,Defect_Point              
     ) OF4P_buyer ON BD.bale_no = OF4P.Bale_No                            
       AND BD.grn_no = OF4P_buyer.GRN_No AND BD.Lot_No = OF4P_buyer.LotNo  and  OF4P_buyer.StyleID = BD.StyleID and  OF4P_buyer.ColourId = BD.Colour               
       and  OF4P_buyer.PrintId = BD.[Print]  and  OF4P_buyer.FabricID = BD.Fabric   and  OF4P_buyer.Defect_Id = OF4P.Defect_Id               
       and  isnull(OF4P_buyer.DefectName,'') = isnull(OF4P.DefectName,'')  and  OF4P_buyer.Defect_Point = OF4P.Defect_Point              
  Left Join PADS_RICHA..EMPLOYEE E on E.CODE = BD.CloseBy              
  LEFT JOIN ol_Fabric_Defect_Points OFDP ON OFDP.Fabric_Point_No = OF4P.Defect_Id          
  CROSS APPLY #TempPointListBuyer T                                    
   WHERE   -- isnull(OF4P.Report,0)= @Report and                             
   (OF4P.NoofDefect > 0 or isnull(BD.Passfail,'') in ('pass','fail','hold','cow'))                               
    AND  BD.StyleId = @StyleId       
 AND (@FabricId IS NULL OR @FabricId = '0' OR BD.Fabric = @FabricId)    
 AND (@AccessoryId IS NULL OR @AccessoryId = '0' OR BD.Fabric = @AccessoryId)    
    AND (@ColorId IS NULL OR @ColorId = '0' OR BD.Colour = @ColorId)                                  
    AND (@PrintId IS NULL OR @PrintId = '0' OR BD.[Print] = @PrintId)                                  
    AND (@QualityId IS NULL OR @QualityId = '0' OR BD.Quality = @QualityId)        
 AND (@TypeId IS NULL OR @TypeId = '0' OR BD.Typeid = @TypeId)                   
 AND (@SizeId IS NULL OR @SizeId = '0' OR BD.SizeId = @SizeId)        
    AND (@GrnNo IS NULL OR @GrnNo = '' OR BD.Grn_no = @GrnNo)           
    AND (@RefNo IS NULL OR @RefNo = '0' OR BD.RefNo = @RefNo)
	AND (@InspectionDate IS NULL OR @InspectionDate = '0' OR CAST(BD.CloseDTTM AS DATE) = TRY_CAST(@InspectionDate AS DATETIME))
	AND (@EmpCode IS NULL OR @EmpCode = '0' OR BD.CloseBy = @EmpCode)
   GROUP BY   Bd.quantity,Actlength,CheckedLength,CSVariation,RTRIM(ISNULL(OF4P.DefectName, OFDP.Fabric_Point_Name)), OFDP.Fabric_Point_No, T.Item,                                    
  BD.bale_no, BD.Lot_No, BD.Width, Actlength, Bowing,  BD.Remark,bd.CloseDTTM,E.EMPL_NAME,BD.Passfail,    OF4P.Defect_Point,BD.RefNo                        
    Having SUM(CASE WHEN T.Item = OF4P.Defect_Point THEN case when isnull(OF4P_buyer.NoofDefect,0) > 0 then OF4P_buyer.NoofDefect else OF4P.NoofDefect end ELSE 0 END) > 0            
   -- or isnull(BD.Passfail,'') in ('pass','fail','hold','cow')          
            
  Select ReceivedQty,Actlength,CheckedLength,YdsVal,CSVariation,bale_no,Lot_No,Fabric_length,isnull(Remark,'') Remark, Passfail, Fabric_Point_Name ,Fabric_Point_No ,Item, ColName, WidthInInch                     
   ,WidthInCm ,Bowing, DefectCount, sum(Item *DefectCount) Over (Partition by  bale_no,Lot_No,RefNo) TotalDefect, Dns, RefNo                    
  INTO #TempPointsBuyer                        
  from #TempFourPointBuyer                    
                    
    -- Step 3: Build dynamic pivot columns                                    
                             
      SELECT @Colnm = STUFF((SELECT ',[' + ColName + ']'                                     
      FROM #TempPointsBuyer GROUP BY ColName Order by case when ColName Like'%Other%' then 1 else 0 end,ColName FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '')                                    
      SELECT @HeaderColnm = STUFF((SELECT ',SUM([' + ColName + ']) [' + ColName + ']'                                     
      FROM #TempPointsBuyer GROUP BY ColName Order by case when ColName Like'%Other%' then 1 else 0 end,ColName FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '')                                    
      SET @ColCount = (SELECT COUNT(DISTINCT ColName) FROM #TempPointsBuyer)                               
                                    
     WHILE @ColCount < 36                                    
       BEGIN                              
     SET @Colnm += ',[Default_' + CAST(@i AS VARCHAR) + ']'                                    
     SET @HeaderColnm += ',0 AS [Default_' + CAST(@i AS VARCHAR) + ']'                                    
     SET @ColCount += 1                                    
     SET @i += 1                                    
       END                                    
                                   
    EXEC('                                    
      SELECT ReceivedQty,Actlength,CheckedLength,YdsVal,CSVariation,bale_no, Lot_No, Fabric_length, WidthInInch, WidthInCm, Bowing,Remark,Passfail ,  TotalDefect  ,RefNo, ' + @HeaderColnm + '                                 
       FROM #TempPointsBuyer           
       PIVOT (                                    
     SUM(DefectCount) FOR ColName IN (' + @Colnm + ')                                    
       ) AS PVT      
       GROUP BY ReceivedQty,Actlength,CheckedLength,YdsVal,CSVariation,bale_no, Lot_No, Fabric_length, WidthInInch, WidthInCm, Bowing  ,Remark,Passfail,TotalDefect,RefNo                                
       order by RefNo,len(bale_no),bale_no                                
    ')             
           
    Select   * from #TempPointsBuyer                                
   --Second Table End                                    
                                  
                                       
  END        
 Else If @Action='GetBuyerStyleSearch'                                
   Begin                               
     --SELECT ST.id,ST.STYLENO FROM                                  
     --ol_Fabric_Four_Point FFP                                
     --LEFT JOIN STYLE ST   ON ST.id = FFP.StyleId                          
     --WHERE ST.Buyer=@BuyerId                                
     --GROUP BY ST.id,ST.STYLENO                                
     --order by ST.STYLENO            
            
   SELECT   ST.id,ST.STYLENO                     
     FROM   bale_detail BD                               
  LEFT JOIN STYLE ST   ON ST.id = BD.StyleId           
          
     WHERE          
   (  isnull(BD.Passfail,'') in ('pass','fail','hold','cow')) and          
 ST.Buyer=@BuyerId                     
    GROUP BY  ST.id,ST.STYLENO          
          
   End                                
 Else If @Action='GetRefNoByStyle'                                
   Begin                                
     --SELECT RefNo FROM                                  
     --ol_Fabric_Four_Point                                 
     --WHERE StyleId=@StyleId                              
     --GROUP BY RefNo                    
         IF @Mattype = 'A'            
           BEGIN    
       
    
       SELECT BD.RefNo FROM   bale_detail BD            
       Left JOIN ol_Fabric_Four_Point OF4P ON BD.bale_no = OF4P.Bale_No  AND BD.grn_no = OF4P.GRN_No AND BD.Lot_No = OF4P.LotNo   AND BD.StyleId = OF4P.StyleId                 
      AND BD.AccessoryId = OF4P.AccessoryId  AND BD.Colour = OF4P.ColourId                       
       WHERE           
      (OF4P.id is not null or isnull(BD.Passfail,'') in ('pass','fail','hold','cow')) and          
        BD.StyleId = @StyleId AND OF4P.AccessoryId = @AccessoryId                      
       AND (@ColorId IS NULL OR @ColorId = '0' OR BD.Colour = @ColorId)                                  
       AND (@SizeId IS NULL OR @SizeId = '0' OR BD.SizeId = @SizeId)                       
       AND (@TypeId IS NULL OR @TypeId = '0' OR BD.TypeId = @TypeId)                   
       AND (@GrnNo IS NULL OR @GrnNo = '' OR BD.grn_no = @GrnNo)                   
       GROUP BY BD.RefNo    
     END    
  ELSE     
   BEGIN    
       SELECT BD.RefNo FROM   bale_detail BD            
       Left JOIN ol_Fabric_Four_Point OF4P ON BD.bale_no = OF4P.Bale_No  AND BD.grn_no = OF4P.GRN_No AND BD.Lot_No = OF4P.LotNo   AND BD.StyleId = OF4P.StyleId                 
      AND BD.Fabric = OF4P.FabricId  AND BD.Colour = OF4P.ColourId                       
       WHERE           
      (OF4P.id is not null or isnull(BD.Passfail,'') in ('pass','fail','hold','cow')) and          
        BD.StyleId = @StyleId AND Fabric = @FabricId                      
       AND (@ColorId IS NULL OR @ColorId = '0' OR BD.Colour = @ColorId)                                  
       AND (@PrintId IS NULL OR @PrintId = '0' OR BD.[Print] = @PrintId)                       
       AND (@QualityId IS NULL OR @QualityId = '0' OR BD.quality = @QualityId)                   
       AND (@GrnNo IS NULL OR @GrnNo = '' OR BD.grn_no = @GrnNo)                   
       GROUP BY BD.RefNo      
   END    
                     
                      
   End                                
 Else If @Action='GetBuyer'                                
   Begin                                
     Select PM.id,Pm.Alias from ol_Fabric_Four_Point P                                 
     Left Join Grn_Fab GF on P.GRN_No = GF.Grn_no and P.StyleId = GF.Style                                
     Left Join PTY_MT PM on PM.ID = GF.Buyer                                
     --where P.CompCode = @CompCode                                
     Group by PM.id,Pm.Alias                                
     order by Pm.Alias                      
   End                            
 Else IF @Action='GetColorData'                        
  BEGIN        
 if @Mattype = 'F'      
  begin      
    SELECT  CLR.id DataValue,CLR.NAME DataText                       
   FROM   bale_detail BD                        
    Left JOIN ol_Fabric_Four_Point OF4P ON BD.bale_no = OF4P.Bale_No                             
    AND BD.grn_no = OF4P.GRN_No AND BD.Lot_No = OF4P.LotNo   AND BD.StyleId = OF4P.StyleId                 
    AND BD.Fabric = OF4P.FabricId  AND BD.Colour = OF4P.ColourId                       
    LEFT JOIN COLOUR CLR                       
   ON CLR.id = BD.Colour                      
   WHERE          
     (OF4P.id is not null or isnull(BD.Passfail,'') in ('pass','fail','hold','cow')) and          
   BD.StyleId = @StyleId AND Fabric = @FabricId                      
  GROUP BY CLR.id,CLR.NAME       
  End      
      Else If @Mattype = 'A'       
 Begin      
    SELECT  CLR.id DataValue,CLR.NAME DataText                       
    FROM   bale_detail BD                        
     Left JOIN ol_Fabric_Four_Point OF4P ON BD.bale_no = OF4P.Bale_No                             
     AND BD.grn_no = OF4P.GRN_No AND BD.Lot_No = OF4P.LotNo   AND BD.StyleId = OF4P.StyleId                 
     AND BD.AccessoryId = OF4P.AccessoryId  AND BD.Colour = OF4P.ColourId                       
     LEFT JOIN COLOUR CLR                       
    ON CLR.id = BD.Colour                      
    WHERE          
      (OF4P.id is not null or isnull(BD.Passfail,'') in ('pass','fail','hold','cow')) and          
    BD.StyleId = @StyleId AND OF4P.AccessoryId = @AccessoryId                      
   GROUP BY CLR.id,CLR.NAME       
  End      
   END                        
  Else IF @Action='GetPrintData'                        
   BEGIN                        
     SELECT  PRT.id DataValue,PRT.NAME DataText                       
     FROM bale_detail BD                        
     Left JOIN ol_Fabric_Four_Point OF4P ON BD.bale_no = OF4P.Bale_No                             
           AND BD.grn_no = OF4P.GRN_No AND BD.Lot_No = OF4P.LotNo   AND BD.StyleId = OF4P.StyleId                 
     AND BD.Fabric = OF4P.FabricId  AND BD.Colour = OF4P.ColourId                       
     LEFT JOIN [PRINT] PRT                       
     ON PRT.id = BD.[Print]                      
     WHERE  (OF4P.id is not null or isnull(BD.Passfail,'') in ('pass','fail','hold','cow'))           
  and BD.StyleId = @StyleId AND Fabric = @FabricId                     
  --AND BD.Colour =  @ColorId                      
    AND (@ColorId IS NULL OR @ColorId = '0' OR BD.Colour = @ColorId)                           
     GROUP BY PRT.id,PRT.NAME                      
   END                        
 Else IF @Action='GetQualityData'                        
   BEGIN                        
     SELECT  QTY.id DataValue,QTY.QUALITY DataText                       
     FROM bale_detail BD                        
     Left JOIN ol_Fabric_Four_Point OF4P ON BD.bale_no = OF4P.Bale_No                             
           AND BD.grn_no = OF4P.GRN_No AND BD.Lot_No = OF4P.LotNo     AND BD.StyleId = OF4P.StyleId                 
     AND BD.Fabric = OF4P.FabricId  AND BD.Colour = OF4P.ColourId                     
     LEFT JOIN QUALITY QTY                       
     ON QTY.id = BD.quality                      
     WHERE           
   (OF4P.id is not null or isnull(BD.Passfail,'') in ('pass','fail','hold','cow')) and          
  BD.StyleId = @StyleId AND BD.Fabric = @FabricId                 
  AND ISNULL(BD.Colour,0) =  @ColorId                 
  AND ISNULL(BD.[Print],0)= @PrintId                      
     GROUP BY QTY.id,QTY.QUALITY                      
   END                       
 Else IF @Action='GetGrnData'                        
   BEGIN                        
     SELECT BD.grn_no DataValue,BD.grn_no DataText                       
     FROM bale_detail BD                        
     Left JOIN ol_Fabric_Four_Point OF4P ON BD.bale_no = OF4P.Bale_No                             
           AND BD.grn_no = OF4P.GRN_No AND BD.Lot_No = OF4P.LotNo AND BD.StyleId = OF4P.StyleId                 
     AND BD.Fabric = OF4P.FabricId  AND BD.Colour = OF4P.ColourId                        
                        
     WHERE  (OF4P.id is not null or isnull(BD.Passfail,'') in ('pass','fail','hold','cow')) and          
  BD.StyleId = @StyleId AND BD.Fabric = @FabricId                 
  AND (@ColorId IS NULL OR @ColorId = '0' OR BD.Colour = @ColorId)                    
  AND (@PrintId IS NULL OR @PrintId = '0' OR BD.[Print] = @PrintId)                 
  AND (@QualityId IS NULL OR @QualityId = '0' OR BD.quality = @QualityId)                  
     GROUP BY BD.grn_no                   
   END        
    Else IF @Action='GetFabricData'                          
   BEGIN      
   SELECT F.FABRIC AS DataText,F.ID AS DataValue FROM       
  bale_detail BD         Inner JOIN grn_Fab GAC ON GAC.Grn_no = BD.grn_no AND BD.StyleId = GAC.Style AND BD.Colour = GAC.Colour      
    LEFT JOIN Fabric F ON F.ID = BD.Fabric      
   WHERE BD.Mattype ='F' and GAC.Buyer = @BuyerID AND BD.StyleId = @StyleId AND GAC.Key_Number = @KeyNo        
   and isnull(BD.Passfail,'') in ('pass','fail','hold','cow')      
   group by  F.FABRIC, F.ID      
   order by  F.FABRIC    
   End       
    
   Else IF @Action='GetAccessoryData'                          
   BEGIN      
  SELECT ACC.ACCESSORY AS DataText,ACC.ID AS DataValue FROM       
    bale_detail BD       
   Inner JOIN grn_acc GAC ON GAC.Grn_no = BD.grn_no AND BD.StyleId = GAC.Style AND BD.Colour = GAC.Colour      
   LEFT JOIN ACCESSORY ACC ON ACC.ID = BD.AccessoryId      
  WHERE BD.Mattype ='A' and GAC.Buyer = @BuyerID AND BD.StyleId = @StyleId AND GAC.Key_Number = @KeyNo        
  and isnull(BD.Passfail,'') in ('pass','fail','hold','cow')      
  group by ACC.ACCESSORY , ACC.ID      
  order by ACC.ACCESSORY      
   End        
   Else IF @Action='GetType'                          
   BEGIN      
  SELECT TYP.[TYPE] AS DataText,TYP.ID AS DataValue FROM       
    bale_detail BD       
   Inner JOIN grn_acc GAC ON GAC.Grn_no = BD.grn_no AND BD.StyleId = GAC.Style AND BD.Colour = GAC.Colour      
   LEFT JOIN [TYPE] TYP ON TYP.ID = BD.TypeId      
  WHERE BD.Mattype ='A' and GAC.Buyer = @BuyerID AND BD.StyleId = @StyleId AND GAC.Key_Number = @KeyNo AND BD.AccessoryId = @AccessoryId       
  and isnull(BD.Passfail,'') in ('pass','fail','hold','cow')      
  group by TYP.[TYPE], TYP.ID      
  order by TYP.[TYPE]      
  END      
   Else IF @Action='GetSize'                          
   BEGIN      
   SELECT SZ.SIZEs AS DataText,SZ.ID AS DataValue FROM       
  bale_detail BD       
    Inner JOIN grn_acc GAC ON GAC.Grn_no = BD.grn_no AND BD.StyleId = GAC.Style AND BD.Colour = GAC.Colour      
    LEFT JOIN SIZE1 SZ ON SZ.ID = BD.SizeId      
   WHERE GAC.Buyer = @BuyerID AND BD.StyleId = @StyleId and      
   BD.Mattype ='A'       
   AND GAC.Key_Number = @KeyNo        
   AND BD.AccessoryId = @AccessoryId       
   AND BD.TypeId = @TypeId       
   AND isnull(BD.Passfail,'') in ('pass','fail','hold','cow')      
   group by SZ.SIZEs,SZ.ID      
   order by SZ.SIZEs      
   End   
     
    Else If @Action='GetInspectiondate'                                
   Begin         
     IF @Mattype = 'A'            
           BEGIN    
				  SELECT  FORMAT(MinDate, 'dd-MMM-yyyy') AS DataText,  
					MinDate AS DataValue  
				  FROM (  
					SELECT   
						CAST(BD.CloseDTTM AS DATE) AS OnlyDate,  
						MIN(BD.CloseDTTM) AS MinDate  
						FROM bale_detail BD  
						LEFT JOIN ol_Fabric_Four_Point OF4P   
						 ON BD.bale_no = OF4P.Bale_No    
						 AND BD.grn_no = OF4P.GRN_No   
						 AND BD.Lot_No = OF4P.LotNo     
						 AND BD.StyleId = OF4P.StyleId                 
						 AND BD.AccessoryId = OF4P.AccessoryId    
						 AND BD.Colour = OF4P.ColourId                       
				WHERE           
					(OF4P.id IS NOT NULL OR ISNULL(BD.Passfail,'') IN ('pass','fail','hold','cow'))   
					 AND BD.StyleId = @StyleId   
					 AND OF4P.AccessoryId = @AccessoryId                      
					 AND (@ColorId IS NULL OR @ColorId = '0' OR BD.Colour = @ColorId)                                  
					 AND (@SizeId IS NULL OR @SizeId = '0' OR BD.SizeId = @SizeId)                       
					 AND (@TypeId IS NULL OR @TypeId = '0' OR BD.TypeId = @TypeId)                   
					 AND (@GrnNo IS NULL OR @GrnNo = '' OR BD.grn_no = @GrnNo)      
					 AND (@RefNo IS NULL OR @RefNo = '0' OR BD.RefNo = @RefNo)   
				GROUP BY CAST(BD.CloseDTTM AS DATE)  
					) AS DateGroup  
				ORDER BY MinDate  
   
    END    
  ELSE     
   BEGIN    
    SELECT  FORMAT(MinDate, 'dd-MMM-yyyy') AS DataText,  
      MinDate AS DataValue  
     FROM (  
       SELECT   
        CAST(BD.CloseDTTM AS DATE) AS OnlyDate,  
        MIN(BD.CloseDTTM) AS MinDate  
        FROM   bale_detail BD            
        Left JOIN ol_Fabric_Four_Point OF4P ON BD.bale_no = OF4P.Bale_No   
        AND BD.grn_no = OF4P.GRN_No   
        AND BD.Lot_No = OF4P.LotNo     
        AND BD.StyleId = OF4P.StyleId                 
        AND BD.Fabric = OF4P.FabricId    
        AND BD.Colour = OF4P.ColourId                              
        WHERE           
         (OF4P.id is not null or isnull(BD.Passfail,'') in ('pass','fail','hold','cow')) and          
          BD.StyleId = @StyleId AND Fabric = @FabricId                      
             AND (@ColorId IS NULL OR @ColorId = '0' OR BD.Colour = @ColorId)                                  
             AND (@PrintId IS NULL OR @PrintId = '0' OR BD.[Print] = @PrintId)                       
             AND (@QualityId IS NULL OR @QualityId = '0' OR BD.quality = @QualityId)                   
             AND (@GrnNo IS NULL OR @GrnNo = '' OR BD.grn_no = @GrnNo)      
             AND (@RefNo IS NULL OR @RefNo = '0' OR BD.RefNo = @RefNo)  
        GROUP BY CAST(BD.CloseDTTM AS DATE)  
        ) AS DateGroup  
       ORDER BY MinDate  
   END       
   End    
  
    Else If @Action='GetEnterByName'                                
   Begin                                
         
         IF @Mattype = 'A'            
           BEGIN
			   SELECT EMP.EMPL_NAME UserName,EMP.CODE FROM   bale_detail BD            
					   Left JOIN ol_Fabric_Four_Point OF4P ON BD.bale_no = OF4P.Bale_No  
					   AND BD.grn_no = OF4P.GRN_No 
					   AND BD.Lot_No = OF4P.LotNo   
					   AND BD.StyleId = OF4P.StyleId                 
					  AND BD.AccessoryId = OF4P.AccessoryId  
					  AND BD.Colour = OF4P.ColourId     
					  LEFT JOIN PADS_RICHA..EMPLOYEE EMP ON EMP.CODE = BD.CloseBy
			   WHERE           
					(OF4P.id is not null or isnull(BD.Passfail,'') in ('pass','fail','hold','cow')) and          
					BD.StyleId = @StyleId AND OF4P.AccessoryId = @AccessoryId                      
					   AND (@ColorId IS NULL OR @ColorId = '0' OR BD.Colour = @ColorId)                                  
					   AND (@SizeId IS NULL OR @SizeId = '0' OR BD.SizeId = @SizeId)                       
					   AND (@TypeId IS NULL OR @TypeId = '0' OR BD.TypeId = @TypeId)                   
					   AND (@GrnNo IS NULL OR @GrnNo = '' OR BD.grn_no = @GrnNo)   
					   AND (@RefNo IS NULL OR @RefNo = '0' OR BD.RefNo = @RefNo)  
					GROUP BY EMP.EMPL_NAME,EMP.CODE   
     END    
  ELSE     
   BEGIN    
       SELECT EMP.EMPL_NAME UserName,EMP.CODE FROM   bale_detail BD            
       Left JOIN ol_Fabric_Four_Point OF4P ON BD.bale_no = OF4P.Bale_No  
	   AND BD.grn_no = OF4P.GRN_No 
	   AND BD.Lot_No = OF4P.LotNo   
	   AND BD.StyleId = OF4P.StyleId                 
      AND BD.Fabric = OF4P.FabricId  
	  AND BD.Colour = OF4P.ColourId         
	  LEFT JOIN PADS_RICHA..EMPLOYEE EMP ON EMP.CODE = BD.CloseBy
       WHERE           
      (OF4P.id is not null or isnull(BD.Passfail,'') in ('pass','fail','hold','cow')) and          
        BD.StyleId = @StyleId AND Fabric = @FabricId                      
       AND (@ColorId IS NULL OR @ColorId = '0' OR BD.Colour = @ColorId)                                  
       AND (@PrintId IS NULL OR @PrintId = '0' OR BD.[Print] = @PrintId)                       
       AND (@QualityId IS NULL OR @QualityId = '0' OR BD.quality = @QualityId)                   
       AND (@GrnNo IS NULL OR @GrnNo = '' OR BD.grn_no = @GrnNo)      
    AND (@RefNo IS NULL OR @RefNo = '0' OR BD.RefNo = @RefNo)
	
       GROUP BY EMP.EMPL_NAME,EMP.CODE      
   END    
                     
                      
   End      
  
END 
GO
