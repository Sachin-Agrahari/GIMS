using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;

namespace DataAccess
{
    public class CutPlan
    {
        string conStr1 = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        #region ChallanPlan

        public DataTable GetBuyer(string compCode, int BuyerId)
        {
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Action", "GetBuyer");
            param[1] = new SqlParameter("@CompCode", compCode);
            param[2] = new SqlParameter("@BuyerID", BuyerId);
            DataTable dt = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param).Tables[0];
            return dt;
        }


        public DataTable GetLineNo(string CompCode)
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Action", "GetLineNo");
            param[1] = new SqlParameter("@CompCode", CompCode);
            DataTable dt = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param).Tables[0];
            return dt;
        }

        public DataTable GetStyleBuyerWise(string compCode, string BuyerID, int StyleID)
        {
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@Action", "GetStyle");
            param[1] = new SqlParameter("@CompCode", compCode);
            param[2] = new SqlParameter("@BuyerID", BuyerID);
            param[3] = new SqlParameter("@StyleID", StyleID);
            DataTable dt = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param).Tables[0];
            return dt;
        }

        public DataTable GetDescription(string compCode, string StyleID, string keyNo)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@Action", "GetDescription");
                param[1] = new SqlParameter("@CompCode", compCode);
                param[2] = new SqlParameter("@StyleID", StyleID);
                param[3] = new SqlParameter("@keyNo", keyNo);
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_AllReportDetails", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
        }


        public DataTable GetKeyNumberStyleWise(string compCode, string BuyerID, string StyleID, string keyNo)
        {
            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@Action", "GetKeyNo");
            param[1] = new SqlParameter("@CompCode", compCode);
            param[2] = new SqlParameter("@BuyerID", BuyerID);
            param[3] = new SqlParameter("@StyleID", StyleID);
            param[4] = new SqlParameter("@keyNo", keyNo);
            DataTable dt = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param).Tables[0];
            return dt;
        }


        public DataTable BindDocektNo(string compCode, string BuyerID, string StyleID, string KeyId)
        {
            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@Action", "BindDocektNo");
            param[1] = new SqlParameter("@KeyId", KeyId);
            param[2] = new SqlParameter("@CompCode", compCode);
            param[3] = new SqlParameter("@BuyerID", BuyerID);
            param[4] = new SqlParameter("@StyleID", StyleID);
            DataTable dt = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param).Tables[0];
            return dt;
        }

        public DataSet GetFabric(string compCode, string BuyerID, string StyleID, string DocketNo, string MatType)
        {
            SqlParameter[] param = new SqlParameter[6];
            param[0] = new SqlParameter("@Action", "GetFabric");
            param[1] = new SqlParameter("@CompCode", compCode);
            param[2] = new SqlParameter("@BuyerID", BuyerID);
            param[3] = new SqlParameter("@StyleID", StyleID);
            param[4] = new SqlParameter("@DocketNo", DocketNo);
            param[5] = new SqlParameter("@Mattype", MatType);
            DataSet ds = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param);
            return ds;
        }

        public DataTable GetColor(string compCode, string BuyerID, string StyleID, string ChallanNo, string Fabric, string MatType)
        {
            SqlParameter[] param = new SqlParameter[7];
            param[0] = new SqlParameter("@Action", "GetColor");
            param[1] = new SqlParameter("@CompCode", compCode);
            param[2] = new SqlParameter("@BuyerID", BuyerID);
            param[3] = new SqlParameter("@StyleID", StyleID);
            param[4] = new SqlParameter("@Ch_Ord_No", ChallanNo);
            param[5] = new SqlParameter("@FabricId", Fabric);
            param[6] = new SqlParameter("@Mattype", MatType);
            DataTable dt = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param).Tables[0];
            return dt;
        }


        public DataTable GetPrint(string compCode, string BuyerID, string StyleID, string ChallanNo, string Fabric, string Color, string MatType)
        {
            SqlParameter[] param = new SqlParameter[8];
            param[0] = new SqlParameter("@Action", "GetPrint");
            param[1] = new SqlParameter("@CompCode", compCode);
            param[2] = new SqlParameter("@BuyerID", BuyerID);
            param[3] = new SqlParameter("@StyleID", StyleID);
            param[4] = new SqlParameter("@Ch_Ord_No", ChallanNo);
            param[5] = new SqlParameter("@FabricId", Fabric);
            param[6] = new SqlParameter("@ColorId", Color);
            param[7] = new SqlParameter("@Mattype", MatType);
            DataTable dt = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param).Tables[0];
            return dt;
        }

        public DataTable GetQuality(string compCode, string BuyerID, string StyleID, string ChallanNo, string Fabric, string Color, string MatType, string Print)
        {
            SqlParameter[] param = new SqlParameter[9];
            param[0] = new SqlParameter("@Action", "GetQuality");
            param[1] = new SqlParameter("@CompCode", compCode);
            param[2] = new SqlParameter("@BuyerID", BuyerID);
            param[3] = new SqlParameter("@StyleID", StyleID);
            param[4] = new SqlParameter("@Ch_Ord_No", ChallanNo);
            param[5] = new SqlParameter("@FabricId", Fabric);
            param[6] = new SqlParameter("@ColorId", Color);
            param[7] = new SqlParameter("@Mattype", MatType);
            param[8] = new SqlParameter("@PrintId", Print);
            DataTable dt = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param).Tables[0];
            return dt;
        }

        public DataTable GetType(string compCode, string BuyerID, string StyleID, string ChallanNo, string Fabric, string Color, string Print, string Quality, string MatType)
        {
            SqlParameter[] param = new SqlParameter[10];
            param[0] = new SqlParameter("@Action", "GetType");
            param[1] = new SqlParameter("@CompCode", compCode);
            param[2] = new SqlParameter("@BuyerID", BuyerID);
            param[3] = new SqlParameter("@StyleID", StyleID);
            param[4] = new SqlParameter("@Ch_Ord_No", ChallanNo);
            param[5] = new SqlParameter("@FabricId", Fabric);
            param[6] = new SqlParameter("@ColorId", Color);
            param[7] = new SqlParameter("@PrintId", Print);
            param[8] = new SqlParameter("@QualityID", Quality);
            param[9] = new SqlParameter("@Mattype", MatType);
            DataTable dt = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param).Tables[0];
            return dt;
        }


        public DataSet SetSizeAndOrderQty(string DocektNo, string Fabric, string Color, string Print, string Type, string StyleID, string BuyerID, string MatType, string Quality, string Description)
        {
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] param1 = new SqlParameter[11];
                param1[0] = new SqlParameter("@Action", "SetSizeAndOrderQty");
                param1[1] = new SqlParameter("@DocketNo", DocektNo);
                param1[2] = new SqlParameter("@FabricId", Fabric);
                param1[3] = new SqlParameter("@ColorId", Color);
                param1[4] = new SqlParameter("@PrintId", Print);
                param1[5] = new SqlParameter("@FType", Type);
                param1[6] = new SqlParameter("@StyleID", StyleID);
                param1[7] = new SqlParameter("@BuyerID", BuyerID);
                param1[8] = new SqlParameter("@Mattype", MatType);
                param1[9] = new SqlParameter("@QualityID", Quality);
                param1[10] = new SqlParameter("@Description", Description);
                ds = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param1);
                return ds;
            }
            catch (Exception ex)
            {
                return ds;
            }
        }


        public int ManageCuttingPlanData(List<CutPlanRatio> CutRatioData, string DocektNo, string Type, string Fabric, string Color, string Print, string Style, string Buyer, string KeyNo,
            string CompCode, string UserName, string DocumentNo, string SaveMode, string Quality, string MatType, string deleteCutPlanId, string Description)
        {
            int r = 0;
            try
            {

                if (CutRatioData != null && CutRatioData.Count > 0)
                {
                    if (SaveMode == "0")
                    {
                        var ids = CutRatioData.Select(x => x.ID).OrderBy(x => x).ToList();
                        for (int i = 1; i <= ids.Count; i++)
                        {
                            if (ids[i - 1] != i || CutRatioData[i - 1].Breakdata.Count == 0)
                            {
                                return 0;
                            }
                        }
                    }

                    string str = "  Select Max(isnull(TranNo,0))+1 from Tbl_CutPlanRatioLog ";
                    var TransNo = SqlHelper.ExecuteScalar(conStr1, CommandType.Text, str).ToString();

                    str = @"			
                    insert into Tbl_CutPlanRatioLog(ProdId,Ch_Ord_No,S1,S2,S3,S4,S5,S6,S7,S8,S9,S10,S11,S12,S13,S14,S15,LayerNo,NoOfPlies,MarkerLength,Width,TotalMeter,FType,FabricID
			            ,PrintID,ColourID,QualityID,StyleID,BuyerID,CompCode,Ch_Ord_Dt,keyNo,edpNo,line_No,Add_UserName,Entry_dt,HeadID,RowID,S1Qty,S2Qty,S3Qty,S4Qty
			            ,S5Qty,S6Qty,S7Qty,S8Qty,S9Qty,S10Qty,S11Qty,S12Qty,S13Qty,S14Qty,S15Qty,Size_Type,DocketNo,MatType,AccessoryID,AccTypeID,SizeID
			            ,TranNo,TranType,TranBy,TranDTTM
                         ,LayerLength,CutPlanDate,CloseMarker,Closeby,CloseDTTM,OldLogic,PanelChecking,PanelCheckingBy,PanelCheckingDTTM,Description
                        ) 

		               Select ID,Ch_Ord_No,S1,S2,S3,S4,S5,S6,S7,S8,S9,S10,S11,S12,S13,S14,S15,LayerNo,NoOfPlies,MarkerLength,Width,TotalMeter,FType,FabricID
			            ,PrintID,ColourID,QualityID,StyleID,BuyerID,CompCode,Ch_Ord_Dt,keyNo,edpNo,line_No,Add_UserName,Entry_dt,HeadID,RowID,S1Qty,S2Qty,S3Qty,S4Qty
			            ,S5Qty,S6Qty,S7Qty,S8Qty,S9Qty,S10Qty,S11Qty,S12Qty,S13Qty,S14Qty,S15Qty,Size_Type,DocketNo,MatType,AccessoryID,AccTypeID,SizeID
			            ," + TransNo + @",'Before','" + UserName + @"',GetDate() 
                        ,LayerLength,CutPlanDate,CloseMarker,Closeby,CloseDTTM,OldLogic,PanelChecking,PanelCheckingBy,PanelCheckingDTTM,Description
		              from Tbl_CutPlanRatio  where isnull(Ch_Ord_No,'') = '" + DocumentNo + @"' ";
                    SqlHelper.ExecuteNonQuery(conStr1, CommandType.Text, str);

                    //delete data 

                    if (deleteCutPlanId != "")
                    {
                        string str1 = "  delete from Tbl_CutPlanRatio where ID in (" + deleteCutPlanId.Replace("NaN", "0") + ") ";
                        var delete = SqlHelper.ExecuteNonQuery(conStr1, CommandType.Text, str1).ToString();
                    }



                    if (SaveMode == "0")
                        DocumentNo = GenerateDocumentNo(CompCode).Rows[0][0].ToString();
                    //else if (SaveMode == "1")
                    //{
                    //    SqlParameter[] paramdelete = new SqlParameter[15];
                    //    paramdelete[0] = new SqlParameter("@Action", "DeleteCutPlan");
                    //    paramdelete[1] = new SqlParameter("@DocketNo", DocektNo);
                    //    paramdelete[2] = new SqlParameter("@FType", Type);
                    //    paramdelete[3] = new SqlParameter("@FabricID", Fabric);
                    //    paramdelete[4] = new SqlParameter("@ColorId", Color);
                    //    paramdelete[5] = new SqlParameter("@PrintId", Print);
                    //    paramdelete[6] = new SqlParameter("@StyleID", Style);
                    //    paramdelete[7] = new SqlParameter("@BuyerID", Buyer);
                    //    paramdelete[8] = new SqlParameter("@CompCode", CompCode);
                    //    paramdelete[9] = new SqlParameter("@UserName", UserName);
                    //    paramdelete[10] = new SqlParameter("@KeyNo", KeyNo);
                    //    paramdelete[11] = new SqlParameter("@Ch_Ord_No", DocumentNo);
                    //    paramdelete[12] = new SqlParameter("@QualityID", Quality);
                    //    paramdelete[13] = new SqlParameter("@MatType", MatType);
                    //    paramdelete[14] = new SqlParameter("@TranNo", TransNo);
                    //    int res = SqlHelper.ExecuteNonQuery(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", paramdelete);
                    //}
                    foreach (var BreakUpdata in CutRatioData)
                    {
                        if (BreakUpdata.Breakdata != null && BreakUpdata.Breakdata.Count > 0)
                        {
                            foreach (var row in BreakUpdata.Breakdata)
                            {
                                SqlParameter[] param = new SqlParameter[58];
                                param[0] = new SqlParameter("@Action", "ManageCuttingPlanData");
                                param[1] = new SqlParameter("@DocketNo", DocektNo);
                                param[2] = new SqlParameter("@FType", Type);
                                param[3] = new SqlParameter("@FabricID", Fabric);
                                param[4] = new SqlParameter("@ColorId", Color);
                                param[5] = new SqlParameter("@PrintId", Print);
                                param[6] = new SqlParameter("@StyleID", Style);
                                param[7] = new SqlParameter("@BuyerID", Buyer);
                                param[8] = new SqlParameter("@CompCode", CompCode);
                                param[9] = new SqlParameter("@UserName", UserName);
                                param[10] = new SqlParameter("@KeyNo", KeyNo);
                                param[11] = new SqlParameter("@LayerNo", row.No);
                                param[12] = new SqlParameter("@NoOfPlies", row.NoOfPliesQty);
                                param[13] = new SqlParameter("@RowID", row.No);
                                param[14] = new SqlParameter("@HeadID", BreakUpdata.ID);
                                param[15] = new SqlParameter("@S1", BreakUpdata.RatioS1);
                                param[16] = new SqlParameter("@S2", BreakUpdata.RatioS2);
                                param[17] = new SqlParameter("@S3", BreakUpdata.RatioS3);
                                param[18] = new SqlParameter("@S4", BreakUpdata.RatioS4);
                                param[19] = new SqlParameter("@S5", BreakUpdata.RatioS5);
                                param[20] = new SqlParameter("@S6", BreakUpdata.RatioS6);
                                param[21] = new SqlParameter("@S7", BreakUpdata.RatioS7);
                                param[22] = new SqlParameter("@S8", BreakUpdata.RatioS8);
                                param[23] = new SqlParameter("@S9", BreakUpdata.RatioS9);
                                param[24] = new SqlParameter("@S10", BreakUpdata.RatioS10);
                                param[25] = new SqlParameter("@S11", BreakUpdata.RatioS11);
                                param[26] = new SqlParameter("@S12", BreakUpdata.RatioS12);
                                param[27] = new SqlParameter("@S13", BreakUpdata.RatioS13);
                                param[28] = new SqlParameter("@S14", BreakUpdata.RatioS14);
                                param[29] = new SqlParameter("@S15", BreakUpdata.RatioS15);
                                param[30] = new SqlParameter("@S1Qty", BreakUpdata.CutS1);
                                param[31] = new SqlParameter("@S2Qty", BreakUpdata.CutS2);
                                param[32] = new SqlParameter("@S3Qty", BreakUpdata.CutS3);
                                param[33] = new SqlParameter("@S4Qty", BreakUpdata.CutS4);
                                param[34] = new SqlParameter("@S5Qty", BreakUpdata.CutS5);
                                param[35] = new SqlParameter("@S6Qty", BreakUpdata.CutS6);
                                param[36] = new SqlParameter("@S7Qty", BreakUpdata.CutS7);
                                param[37] = new SqlParameter("@S8Qty", BreakUpdata.CutS8);
                                param[38] = new SqlParameter("@S9Qty", BreakUpdata.CutS9);
                                param[39] = new SqlParameter("@S10Qty", BreakUpdata.CutS10);
                                param[40] = new SqlParameter("@S11Qty", BreakUpdata.CutS11);
                                param[41] = new SqlParameter("@S12Qty", BreakUpdata.CutS12);
                                param[42] = new SqlParameter("@S13Qty", BreakUpdata.CutS13);
                                param[43] = new SqlParameter("@S14Qty", BreakUpdata.CutS14);
                                param[44] = new SqlParameter("@S15Qty", BreakUpdata.CutS15);
                                param[45] = new SqlParameter("@MarkerLength", BreakUpdata.MarkerLength);
                                param[46] = new SqlParameter("@Width", BreakUpdata.Width);
                                param[47] = new SqlParameter("@TotalMeter", BreakUpdata.TotalMeter);
                                param[48] = new SqlParameter("@lineNo", row.lineNo);
                                param[49] = new SqlParameter("@editLayPlan", row.editLayPlan);
                                param[50] = new SqlParameter("@Size_Type", BreakUpdata.SizeType);
                                param[51] = new SqlParameter("@SaveMode", SaveMode);
                                param[52] = new SqlParameter("@Ch_Ord_No", DocumentNo);
                                param[53] = new SqlParameter("@Mattype", MatType);
                                param[54] = new SqlParameter("@QualityID", Quality);
                                param[55] = new SqlParameter("@LayerLength", BreakUpdata.LayerLength);
                                param[56] = new SqlParameter("@CutPlanID", row.CutPlanID);
                                param[57] = new SqlParameter("@Description", Description);
                                r += SqlHelper.ExecuteNonQuery(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param);

                            }
                        }
                    }

                    str = @"			
                    insert into Tbl_CutPlanRatioLog(ProdId,Ch_Ord_No,S1,S2,S3,S4,S5,S6,S7,S8,S9,S10,S11,S12,S13,S14,S15,LayerNo,NoOfPlies,MarkerLength,Width,TotalMeter,FType,FabricID
			            ,PrintID,ColourID,QualityID,StyleID,BuyerID,CompCode,Ch_Ord_Dt,keyNo,edpNo,line_No,Add_UserName,Entry_dt,HeadID,RowID,S1Qty,S2Qty,S3Qty,S4Qty
			            ,S5Qty,S6Qty,S7Qty,S8Qty,S9Qty,S10Qty,S11Qty,S12Qty,S13Qty,S14Qty,S15Qty,Size_Type,DocketNo,MatType,AccessoryID,AccTypeID,SizeID
			            ,TranNo,TranType,TranBy,TranDTTM
                        ,LayerLength,CutPlanDate,CloseMarker,Closeby,CloseDTTM,OldLogic,PanelChecking,PanelCheckingBy,PanelCheckingDTTM,Description) 

		               Select ID,Ch_Ord_No,S1,S2,S3,S4,S5,S6,S7,S8,S9,S10,S11,S12,S13,S14,S15,LayerNo,NoOfPlies,MarkerLength,Width,TotalMeter,FType,FabricID
			            ,PrintID,ColourID,QualityID,StyleID,BuyerID,CompCode,Ch_Ord_Dt,keyNo,edpNo,line_No,Add_UserName,Entry_dt,HeadID,RowID,S1Qty,S2Qty,S3Qty,S4Qty
			            ,S5Qty,S6Qty,S7Qty,S8Qty,S9Qty,S10Qty,S11Qty,S12Qty,S13Qty,S14Qty,S15Qty,Size_Type,DocketNo,MatType,AccessoryID,AccTypeID,SizeID
			            ," + TransNo + @",'After','" + UserName + @"',GetDate()
                        ,LayerLength,CutPlanDate,CloseMarker,Closeby,CloseDTTM,OldLogic,PanelChecking,PanelCheckingBy,PanelCheckingDTTM,Description
		              from Tbl_CutPlanRatio  where isnull(Ch_Ord_No,'') = '" + DocumentNo + @"' ";
                    SqlHelper.ExecuteNonQuery(conStr1, CommandType.Text, str);
                }
            }
            catch (Exception ex)
            {
                return r;
            }
            return r;
        }



        //public int ManageCuttingPlanData(List<CutPlanRatio> CutRatioData, string DocektNo, string Type, string Fabric, string Color, string Print, string Style, string Buyer, string KeyNo,
        //    string CompCode, string UserName, string DocumentNo, string SaveMode, string Quality, string MatType)
        //{
        //    int r = 0;
        //    try
        //    {

        //        if (CutRatioData != null && CutRatioData.Count > 0)
        //        {
        //            string str = "  Select Max(isnull(TranNo,0))+1 from Tbl_CutPlanRatioLog ";
        //            var TransNo = SqlHelper.ExecuteScalar(conStr1, CommandType.Text, str).ToString();

        //            if (SaveMode == "0")
        //                DocumentNo = GenerateDocumentNo(CompCode).Rows[0][0].ToString();
        //            else if (SaveMode == "1")
        //            {
        //                SqlParameter[] paramdelete = new SqlParameter[15];
        //                paramdelete[0] = new SqlParameter("@Action", "DeleteCutPlan");
        //                paramdelete[1] = new SqlParameter("@DocketNo", DocektNo);
        //                paramdelete[2] = new SqlParameter("@FType", Type);
        //                paramdelete[3] = new SqlParameter("@FabricID", Fabric);
        //                paramdelete[4] = new SqlParameter("@ColorId", Color);
        //                paramdelete[5] = new SqlParameter("@PrintId", Print);
        //                paramdelete[6] = new SqlParameter("@StyleID", Style);
        //                paramdelete[7] = new SqlParameter("@BuyerID", Buyer);
        //                paramdelete[8] = new SqlParameter("@CompCode", CompCode);
        //                paramdelete[9] = new SqlParameter("@UserName", UserName);
        //                paramdelete[10] = new SqlParameter("@KeyNo", KeyNo);
        //                paramdelete[11] = new SqlParameter("@Ch_Ord_No", DocumentNo);
        //                paramdelete[12] = new SqlParameter("@QualityID", Quality);
        //                paramdelete[13] = new SqlParameter("@MatType", MatType);
        //                paramdelete[14] = new SqlParameter("@TranNo", TransNo);
        //                int res = SqlHelper.ExecuteNonQuery(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", paramdelete);
        //            }
        //            foreach (var BreakUpdata in CutRatioData)
        //            {
        //                if (BreakUpdata.Breakdata != null && BreakUpdata.Breakdata.Count > 0)
        //                {
        //                    foreach (var row in BreakUpdata.Breakdata)
        //                    {
        //                        SqlParameter[] param = new SqlParameter[56];
        //                        param[0] = new SqlParameter("@Action", "ManageCuttingPlanData");
        //                        param[1] = new SqlParameter("@DocketNo", DocektNo);
        //                        param[2] = new SqlParameter("@FType", Type);
        //                        param[3] = new SqlParameter("@FabricID", Fabric);
        //                        param[4] = new SqlParameter("@ColorId", Color);
        //                        param[5] = new SqlParameter("@PrintId", Print);
        //                        param[6] = new SqlParameter("@StyleID", Style);
        //                        param[7] = new SqlParameter("@BuyerID", Buyer);
        //                        param[8] = new SqlParameter("@CompCode", CompCode);
        //                        param[9] = new SqlParameter("@UserName", UserName);
        //                        param[10] = new SqlParameter("@KeyNo", KeyNo);
        //                        param[11] = new SqlParameter("@LayerNo", row.No);
        //                        param[12] = new SqlParameter("@NoOfPlies", row.NoOfPliesQty);
        //                        param[13] = new SqlParameter("@RowID", row.No);
        //                        param[14] = new SqlParameter("@HeadID", BreakUpdata.ID);
        //                        param[15] = new SqlParameter("@S1", BreakUpdata.RatioS1);
        //                        param[16] = new SqlParameter("@S2", BreakUpdata.RatioS2);
        //                        param[17] = new SqlParameter("@S3", BreakUpdata.RatioS3);
        //                        param[18] = new SqlParameter("@S4", BreakUpdata.RatioS4);
        //                        param[19] = new SqlParameter("@S5", BreakUpdata.RatioS5);
        //                        param[20] = new SqlParameter("@S6", BreakUpdata.RatioS6);
        //                        param[21] = new SqlParameter("@S7", BreakUpdata.RatioS7);
        //                        param[22] = new SqlParameter("@S8", BreakUpdata.RatioS8);
        //                        param[23] = new SqlParameter("@S9", BreakUpdata.RatioS9);
        //                        param[24] = new SqlParameter("@S10", BreakUpdata.RatioS10);
        //                        param[25] = new SqlParameter("@S11", BreakUpdata.RatioS11);
        //                        param[26] = new SqlParameter("@S12", BreakUpdata.RatioS12);
        //                        param[27] = new SqlParameter("@S13", BreakUpdata.RatioS13);
        //                        param[28] = new SqlParameter("@S14", BreakUpdata.RatioS14);
        //                        param[29] = new SqlParameter("@S15", BreakUpdata.RatioS15);
        //                        param[30] = new SqlParameter("@S1Qty", BreakUpdata.CutS1);
        //                        param[31] = new SqlParameter("@S2Qty", BreakUpdata.CutS2);
        //                        param[32] = new SqlParameter("@S3Qty", BreakUpdata.CutS3);
        //                        param[33] = new SqlParameter("@S4Qty", BreakUpdata.CutS4);
        //                        param[34] = new SqlParameter("@S5Qty", BreakUpdata.CutS5);
        //                        param[35] = new SqlParameter("@S6Qty", BreakUpdata.CutS6);
        //                        param[36] = new SqlParameter("@S7Qty", BreakUpdata.CutS7);
        //                        param[37] = new SqlParameter("@S8Qty", BreakUpdata.CutS8);
        //                        param[38] = new SqlParameter("@S9Qty", BreakUpdata.CutS9);
        //                        param[39] = new SqlParameter("@S10Qty", BreakUpdata.CutS10);
        //                        param[40] = new SqlParameter("@S11Qty", BreakUpdata.CutS11);
        //                        param[41] = new SqlParameter("@S12Qty", BreakUpdata.CutS12);
        //                        param[42] = new SqlParameter("@S13Qty", BreakUpdata.CutS13);
        //                        param[43] = new SqlParameter("@S14Qty", BreakUpdata.CutS14);
        //                        param[44] = new SqlParameter("@S15Qty", BreakUpdata.CutS15);
        //                        param[45] = new SqlParameter("@MarkerLength", BreakUpdata.MarkerLength);
        //                        param[46] = new SqlParameter("@Width", BreakUpdata.Width);
        //                        param[47] = new SqlParameter("@TotalMeter", BreakUpdata.TotalMeter);
        //                        param[48] = new SqlParameter("@lineNo", row.lineNo);
        //                        param[49] = new SqlParameter("@editLayPlan", row.editLayPlan);
        //                        param[50] = new SqlParameter("@Size_Type", BreakUpdata.SizeType);
        //                        param[51] = new SqlParameter("@SaveMode", SaveMode);
        //                        param[52] = new SqlParameter("@Ch_Ord_No", DocumentNo);
        //                        param[53] = new SqlParameter("@Mattype", MatType);
        //                        param[54] = new SqlParameter("@QualityID", Quality);
        //                        param[55] = new SqlParameter("@LayerLength", BreakUpdata.LayerLength);
        //                        r += SqlHelper.ExecuteNonQuery(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param);
        //                    }
        //                }
        //            }

        //            str = @"			
        //            insert into Tbl_CutPlanRatioLog(ProdId,Ch_Ord_No,S1,S2,S3,S4,S5,S6,S7,S8,S9,S10,S11,S12,S13,S14,S15,LayerNo,NoOfPlies,MarkerLength,Width,TotalMeter,FType,FabricID
        //       ,PrintID,ColourID,QualityID,StyleID,BuyerID,CompCode,Ch_Ord_Dt,keyNo,edpNo,line_No,Add_UserName,Entry_dt,HeadID,RowID,S1Qty,S2Qty,S3Qty,S4Qty
        //       ,S5Qty,S6Qty,S7Qty,S8Qty,S9Qty,S10Qty,S11Qty,S12Qty,S13Qty,S14Qty,S15Qty,Size_Type,DocketNo,MatType,AccessoryID,AccTypeID,SizeID
        //       ,TranNo,TranType,TranBy,TranDTTM) 

        //         Select ID,Ch_Ord_No,S1,S2,S3,S4,S5,S6,S7,S8,S9,S10,S11,S12,S13,S14,S15,LayerNo,NoOfPlies,MarkerLength,Width,TotalMeter,FType,FabricID
        //       ,PrintID,ColourID,QualityID,StyleID,BuyerID,CompCode,Ch_Ord_Dt,keyNo,edpNo,line_No,Add_UserName,Entry_dt,HeadID,RowID,S1Qty,S2Qty,S3Qty,S4Qty
        //       ,S5Qty,S6Qty,S7Qty,S8Qty,S9Qty,S10Qty,S11Qty,S12Qty,S13Qty,S14Qty,S15Qty,Size_Type,DocketNo,MatType,AccessoryID,AccTypeID,SizeID
        //       ," + TransNo + @",'After','" + UserName + @"',GetDate() 
        //        from Tbl_CutPlanRatio  where isnull(Ch_Ord_No,'') = '" + DocumentNo + @"' ";
        //            SqlHelper.ExecuteNonQuery(conStr1, CommandType.Text, str);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return r;
        //    }

        //    return r;
        //}


        public DataTable GenerateDocumentNo(string CompCode)
        {
            string str = string.Empty;
            str = "select [dbo].[Generate_DocumentNo] ('" + CompCode + "') DocumentNo";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            return dt;
        }


        public DataSet CuttingReports(string ChallanNo, int HeadID, string LayerNo)
        {
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@Action", "GetCuttingReportData");
            param[1] = new SqlParameter("@DocketNo", ChallanNo);
            param[2] = new SqlParameter("@LayerNo", LayerNo);
            param[3] = new SqlParameter("@HeadID", HeadID);
            DataSet dt = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param);
            return dt;
        }

        public DataSet CuttingCPLReports(string ChallanNo, int HeadID, string LayerNo)
        {
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@Action", "GetCuttingCPLReportData");
                param[1] = new SqlParameter("@DocketNo", ChallanNo);
                param[2] = new SqlParameter("@LayerNo", LayerNo);
                param[3] = new SqlParameter("@HeadID", HeadID);
                ds = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param);
                return ds;
            }
            catch (Exception ex)
            {
                return ds;
            }
        }


        public DataTable GetlayerNoMarkerWise(string ChallanNo, int HeadID)
        {
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Action", "GetlayerNoMarkerWise");
            param[1] = new SqlParameter("@DocketNo", ChallanNo);
            param[2] = new SqlParameter("@HeadID", HeadID);
            DataTable dt = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param).Tables[0];
            return dt;
        }

        public DataTable GetLayerNoFromDocketNo(string Key_Number, string StyleId, string Fabric, string print, string Colour, string Quality, string Fabric_type)
        {
            string str = "	SELECT Ch_Ord_No,'Marker : '+ convert(varchar,HeadID) +', Layer : '+ convert(varchar,LayerNo) + '' ";
            str += "    +' (' + convert(varchar, (S1 * NoOfPlies) + (S2 * NoOfPlies) + (S3 * NoOfPlies) + (S4 * NoOfPlies) + (S5 * NoOfPlies) + (S6 * NoOfPlies) ";
            str += "  + (S7 * NoOfPlies) + (S8 * NoOfPlies) + (S9 * NoOfPlies) + (S10 * NoOfPlies) + (S11 * NoOfPlies) + (S12 * NoOfPlies) + (S13 * NoOfPlies) ";
            str += "  + (S14 * NoOfPlies) + (S15 * NoOfPlies)) + ')'  LayerNo , ";
            str += " Ch_Ord_No + '*'+ convert(varchar,HeadID) +'*'+ convert(varchar,LayerNo)   ID FROM Tbl_CutPlanRatio ";
            str += " WHERE  KeyNo='" + Key_Number + "' and StyleId='" + StyleId + "' and FabricID='" + Fabric + "' and printID='" + print + "' and ColourID='" + Colour + "' and QualityID='" + Quality + "' and FType='" + Fabric_type + "' Order by Ch_Ord_No,HeadID,LayerNo ";

            // and Ch_Ord_No not in (Select PlanNo from Tbl_FabricRolls where KeyNumber ='" + Key_Number + "' )
            //string str = "	SELECT Ch_Ord_No,right(Ch_Ord_No,5) + ', Marker :'+ convert(varchar,HeadID) +' ('+ convert(varchar,LayerNo) + ')' LayerNo , ";
            //str += " Ch_Ord_No + '*'+ convert(varchar,HeadID) +'*'+ convert(varchar,LayerNo)   ID FROM Tbl_CutPlanRatio ";
            //str += " WHERE  KeyNo='"+ Key_Number + "' and StyleId='" + StyleId + "' and FabricID='" + Fabric + "' and printID='" + print + "' and ColourID='" + Colour + "' and QualityID='" + Quality + "' and FType='" + Fabric_type + "' Order by Ch_Ord_No,HeadID,LayerNo ";

            return SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        }


        #endregion ChallanPlan

        #region CuttingAllocation
        public DataSet GetMapTableData(string compCode, string PlanDate, string Status)
        {
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@Action", "GetMapTableData");
            param[1] = new SqlParameter("@CompCode", compCode);
            param[2] = new SqlParameter("@CutPlanDate", PlanDate);
            param[3] = new SqlParameter("@CutPlanID", Status);
            DataSet ds = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param);
            return ds;
        }
        public DataSet GetMapPendingTableData(string compCode)
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Action", "GetMapPendingTableData");
            param[1] = new SqlParameter("@CompCode", compCode);
            DataSet ds = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param);
            return ds;
        }

        public int ManageMapTableData(List<CutPlanRatio> DataList, string planDate)
        {
            int r = 0;
            try
            {
                foreach (CutPlanRatio data in DataList)
                {
                    SqlParameter[] param = new SqlParameter[7];
                    param[0] = new SqlParameter("@Action", "ManageMapTableData");
                    param[1] = new SqlParameter("@DocketNo", data.DocketNo);
                    param[2] = new SqlParameter("@Ch_Ord_No", data.Ch_Ord_No);
                    param[3] = new SqlParameter("@HeadID", data.MarkerLength);
                    param[4] = new SqlParameter("@lineNo", data.lineNo);
                    param[5] = new SqlParameter("@LayerNo", data.LayerNo);
                    param[6] = new SqlParameter("@CutPlanDate", planDate);
                    r = SqlHelper.ExecuteNonQuery(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param);
                }
                return r;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }

        public int DeleteMapTabledata(string CutPlan, string DocketNo, string MarkerNo, string LayerNo)
        {
            int r = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[5];
                param[0] = new SqlParameter("@Action", "DeleteMapTabledata");
                param[1] = new SqlParameter("@DocketNo", DocketNo);
                param[2] = new SqlParameter("@Ch_Ord_No", CutPlan);
                param[3] = new SqlParameter("@HeadID", MarkerNo);
                param[4] = new SqlParameter("@LayerNo", LayerNo);
                r = SqlHelper.ExecuteNonQuery(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param);
                return r;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }
        #endregion CuttingAllocation

        public DataTable GetEligibleStyleForCutPlan(string compCode, string BuyerID, int StyleID)
        {
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@Action", "GetEligibleStyleForCutPlan");
            param[1] = new SqlParameter("@CompCode", compCode);
            param[2] = new SqlParameter("@BuyerID", BuyerID);
            param[3] = new SqlParameter("@StyleID", StyleID);
            DataTable dt = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param).Tables[0];
            return dt;
        }

        public DataTable GetEligibleBuyersForCutPlan(string compCode, int BuyerId)
        {
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Action", "GetEligibleBuyersForCutPlan");
            param[1] = new SqlParameter("@CompCode", compCode);
            param[2] = new SqlParameter("@BuyerID", BuyerId);
            DataTable dt = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param).Tables[0];
            return dt;
        }

        public DataTable GetMarkerDetails(string KeyNo, string Fabric, string Color, string StyleID, string BuyerID, string MatType, string Quality, string Print = "0")
        {
            SqlParameter[] param = new SqlParameter[9];
            param[0] = new SqlParameter("@Action", "GetMarkerDetailss");
            param[1] = new SqlParameter("@keyNo", KeyNo);
            param[2] = new SqlParameter("@FabricId", Fabric);
            param[3] = new SqlParameter("@ColorId", Color);
            param[4] = new SqlParameter("@StyleID", StyleID);
            param[5] = new SqlParameter("@BuyerID", BuyerID);
            param[6] = new SqlParameter("@Mattype", MatType);
            param[7] = new SqlParameter("@QualityID", Quality);
            param[8] = new SqlParameter("@PrintId", Print);
            DataTable dt = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param).Tables[0];
            return dt;
        }


        #region QA Points Removal


        public int ManageRemovalDetailsData(string CompCode, string UserName, List<RemovalPoints> FinalPoints)
        {
            foreach (var rowdata in FinalPoints)
            {
                // Handle DefectPoint_1
                if (rowdata.DefectPoint_1 > 0)
                {
                    int version = GetVersion(CompCode, UserName, rowdata, 1);
                    for (int i = 0; i < rowdata.DefectPoint_1; i++)
                    {
                        ExecuteSql(CompCode, UserName, rowdata, 1, version);
                    }
                }

                // Handle DefectPoint_2
                if (rowdata.DefectPoint_2 > 0)
                {
                    int version = GetVersion(CompCode, UserName, rowdata, 2);
                    for (int i = 0; i < rowdata.DefectPoint_2; i++)
                    {
                        ExecuteSql(CompCode, UserName, rowdata, 2, version);
                    }
                }

                // Handle DefectPoint_3
                if (rowdata.DefectPoint_3 > 0)
                {
                    int version = GetVersion(CompCode, UserName, rowdata, 3);
                    for (int i = 0; i < rowdata.DefectPoint_3; i++)
                    {
                        ExecuteSql(CompCode, UserName, rowdata, 3, version);
                    }
                }

                // Handle DefectPoint_4
                if (rowdata.DefectPoint_4 > 0)
                {
                    int version = GetVersion(CompCode, UserName, rowdata, 4);
                    for (int i = 0; i < rowdata.DefectPoint_4; i++)
                    {
                        ExecuteSql(CompCode, UserName, rowdata, 4, version);
                    }
                }
            }

            return 1;
        }

        private int GetVersion(string CompCode, string UserName, RemovalPoints rowdata, int DefectCount)
        {
            object result = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[17];
                param[0] = new SqlParameter("@Action", "GetVersion");
                param[1] = new SqlParameter("@CompCode", CompCode);
                param[2] = new SqlParameter("@UserName", UserName);
                param[3] = new SqlParameter("@BuyerID", rowdata.BuyerID);
                param[4] = new SqlParameter("@StyleID", rowdata.StyleID);
                param[5] = new SqlParameter("@KeyNo", rowdata.KeyNo);
                param[6] = new SqlParameter("@FabricId", rowdata.FabricID);
                param[7] = new SqlParameter("@ColorId", rowdata.ColorID);
                param[8] = new SqlParameter("@PrintID", rowdata.PrintID);
                param[9] = new SqlParameter("@QualityID", rowdata.QualityID);
                param[10] = new SqlParameter("@AccessoryID", rowdata.AccessoryID);
                param[11] = new SqlParameter("@TypeID", rowdata.TypeID);
                param[12] = new SqlParameter("@SizeID", rowdata.SizeID);
                param[13] = new SqlParameter("@BaleNo", rowdata.BaleNo);
                param[14] = new SqlParameter("@LotNo", rowdata.LotNo);
                param[15] = new SqlParameter("@DefectPoint", DefectCount);
                param[16] = new SqlParameter("@DefectType", rowdata.DefectType);

                result = SqlHelper.ExecuteScalar(conStr1, CommandType.StoredProcedure, "Proc_AllReportDetails", param);
                return Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                return Convert.ToInt32(result);
            }
        }

        private void ExecuteSql(string CompCode, string UserName, RemovalPoints rowdata, int DefectCount, int version)
        {
            SqlParameter[] param = new SqlParameter[18];
            param[0] = new SqlParameter("@Action", "ManageRemovalDetailsData");
            param[1] = new SqlParameter("@CompCode", CompCode);
            param[2] = new SqlParameter("@UserName", UserName);
            param[3] = new SqlParameter("@BuyerID", rowdata.BuyerID);
            param[4] = new SqlParameter("@StyleID", rowdata.StyleID);
            param[5] = new SqlParameter("@KeyNo", rowdata.KeyNo);
            param[6] = new SqlParameter("@FabricID", rowdata.FabricID);
            param[7] = new SqlParameter("@ColorID", rowdata.ColorID);
            param[8] = new SqlParameter("@PrintID", rowdata.PrintID);
            param[9] = new SqlParameter("@QualityID", rowdata.QualityID);
            param[10] = new SqlParameter("@AccessoryID", rowdata.AccessoryID);
            param[11] = new SqlParameter("@TypeID", rowdata.TypeID);
            param[12] = new SqlParameter("@SizeID", rowdata.SizeID);
            param[13] = new SqlParameter("@BaleNo", rowdata.BaleNo);
            param[14] = new SqlParameter("@LotNo", rowdata.LotNo);
            param[15] = new SqlParameter("@DefectPoint", DefectCount);
            param[16] = new SqlParameter("@Versions", version + 1);
            param[17] = new SqlParameter("@DefectType", rowdata.DefectType);

            SqlHelper.ExecuteNonQuery(conStr1, CommandType.StoredProcedure, "Proc_AllReportDetails", param);
        }




        public DataTable GetDefectType(string BuyerID, string StyleID, string KeyNo, string Mattype, string FabricID,
          string ColorID, string PrintID, string QualityID, string AccessoryID, string Type, string SizeID)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[12];
                param[0] = new SqlParameter("@Action", "GetDefectType");
                param[1] = new SqlParameter("@BuyerID", BuyerID);
                param[2] = new SqlParameter("@StyleID", StyleID);
                param[3] = new SqlParameter("@KeyNo", KeyNo);
                param[4] = new SqlParameter("@Mattype", Mattype);
                param[5] = new SqlParameter("@FabricId", FabricID);
                param[6] = new SqlParameter("@ColorId", ColorID);
                param[7] = new SqlParameter("@PrintID", PrintID);
                param[8] = new SqlParameter("@QualityID", QualityID);
                param[9] = new SqlParameter("@AccessoryID", AccessoryID);
                param[10] = new SqlParameter("@TypeID", Type);
                param[11] = new SqlParameter("@SizeID", SizeID);

                dt = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_AllReportDetails", param).Tables[0];
                return dt;
            }

            catch (Exception ex)
            {
                return dt;
            }
        }


        public DataTable GetPointsRemovalDetails(string BuyerID, string StyleID, string KeyNo, string Mattype, string FabricID,
            string ColorID, string PrintID, string QualityID, string AccessoryID, string Type, string SizeID, string DefectType)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[13];
                param[0] = new SqlParameter("@Action", "GetPointsRemovalDetails");
                param[1] = new SqlParameter("@BuyerID", BuyerID);
                param[2] = new SqlParameter("@StyleID", StyleID);
                param[3] = new SqlParameter("@KeyNo", KeyNo);
                param[4] = new SqlParameter("@Mattype", Mattype);
                param[5] = new SqlParameter("@FabricId", FabricID);
                param[6] = new SqlParameter("@ColorId", ColorID);
                param[7] = new SqlParameter("@PrintID", PrintID);
                param[8] = new SqlParameter("@QualityID", QualityID);
                param[9] = new SqlParameter("@AccessoryID", AccessoryID);
                param[10] = new SqlParameter("@TypeID", Type);
                param[11] = new SqlParameter("@SizeID", SizeID);
                param[12] = new SqlParameter("@DefectType", DefectType);

                dt = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_AllReportDetails", param).Tables[0];
                return dt;
            }

            catch (Exception ex)
            {
                return dt;
            }
        }


        #endregion QA Points Removal


        #region CuttingNumbringReport

        public DataTable GetAccessoryData(string compCode, string BuyerID, string StyleID, string KeyNo)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[5];
                param[0] = new SqlParameter("@Action", "GetAccessoryData");
                param[1] = new SqlParameter("@StyleId", StyleID);
                param[2] = new SqlParameter("@BuyerId", BuyerID);
                param[3] = new SqlParameter("@compCode", compCode);
                param[4] = new SqlParameter("@KeyNo", KeyNo);
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
        }

        public DataTable GetType(string compCode, string BuyerID, string StyleID, string KeyNo, string Accessory)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[6];
                param[0] = new SqlParameter("@Action", "GetType");
                param[1] = new SqlParameter("@StyleId", StyleID);
                param[2] = new SqlParameter("@BuyerId", BuyerID);
                param[3] = new SqlParameter("@compCode", compCode);
                param[4] = new SqlParameter("@KeyNo", KeyNo);
                param[5] = new SqlParameter("@AccessoryId", Accessory);
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
        }

        public DataTable GetSize(string compCode, string BuyerID, string StyleID, string KeyNo, string Accessory, string Type)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[7];
                param[0] = new SqlParameter("@Action", "GetSize");
                param[1] = new SqlParameter("@StyleId", StyleID);
                param[2] = new SqlParameter("@BuyerId", BuyerID);
                param[3] = new SqlParameter("@compCode", compCode);
                param[4] = new SqlParameter("@KeyNo", KeyNo);
                param[5] = new SqlParameter("@AccessoryId", Accessory);
                param[6] = new SqlParameter("@TypeId", Type);
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
        }

        public DataTable GetFabricData(string compCode, string BuyerID, string StyleID, string KeyNo)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[5];
                param[0] = new SqlParameter("@Action", "GetFabricData");
                param[1] = new SqlParameter("@StyleId", StyleID);
                param[2] = new SqlParameter("@BuyerId", BuyerID);
                param[3] = new SqlParameter("@compCode", compCode);
                param[4] = new SqlParameter("@KeyNo", KeyNo);
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
        }

        public DataTable GetColorData(string BuyerID, string StyleID, string KeyNo, string Fabric, string Accessory, string MatType)
        {
            SqlParameter[] param = new SqlParameter[7];
            param[0] = new SqlParameter("@Action", "GetColorData");
            param[1] = new SqlParameter("@StyleId", StyleID);
            param[2] = new SqlParameter("@BuyerId", BuyerID);
            param[3] = new SqlParameter("@KeyNo", KeyNo);
            param[4] = new SqlParameter("@FabricId", Fabric);
            param[5] = new SqlParameter("@AccessoryId", Accessory);
            param[6] = new SqlParameter("@Mattype", MatType);
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
            return dt;
        }

        public DataTable GetPrintData(string BuyerID, string StyleID, string KeyNo, string Fabric, string Color)
        {
            SqlParameter[] param = new SqlParameter[6];
            param[0] = new SqlParameter("@Action", "GetPrintData");
            param[1] = new SqlParameter("@StyleId", StyleID);
            param[2] = new SqlParameter("@BuyerId", BuyerID);
            param[3] = new SqlParameter("@KeyNo", KeyNo);
            param[4] = new SqlParameter("@FabricId", Fabric);
            param[5] = new SqlParameter("@ColorId", Color);
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
            return dt;
        }

        public DataTable GetQualityData(string BuyerID, string StyleID, string KeyNo, string Fabric, string Color, string Print)
        {
            SqlParameter[] param = new SqlParameter[7];
            param[0] = new SqlParameter("@Action", "GetQualityData");
            param[1] = new SqlParameter("@StyleId", StyleID);
            param[2] = new SqlParameter("@BuyerId", BuyerID);
            param[3] = new SqlParameter("@KeyNo", KeyNo);
            param[4] = new SqlParameter("@FabricId", Fabric);
            param[5] = new SqlParameter("@ColorId", Color);
            param[6] = new SqlParameter("@PrintId", Print);
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
            return dt;
        }

        public DataTable GetMarkerLayerPlanNo(string compCode, string BuyerID, string StyleID, string Accessory,
                string KeyNo,
                string Color,
                string Type,
                string Fabric,
                string Print,
                string Quality,
                string Mattype,
                string Size)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[13];
                param[0] = new SqlParameter("@Action", "GetMarkerLayerPlanNo");
                param[1] = new SqlParameter("@StyleID", StyleID);
                param[2] = new SqlParameter("@BuyerID", BuyerID);
                param[3] = new SqlParameter("@KeyNo", KeyNo);
                param[4] = new SqlParameter("@FabricId", Fabric);
                param[5] = new SqlParameter("@ColorId", Color);
                param[6] = new SqlParameter("@PrintID", Print);
                param[7] = new SqlParameter("@AccessoryID", Accessory);
                param[8] = new SqlParameter("@TypeID", Type);
                param[9] = new SqlParameter("@QualityID", Quality);
                param[10] = new SqlParameter("@Mattype", Mattype);
                param[11] = new SqlParameter("@CompCode", compCode);
                param[12] = new SqlParameter("@SizeID", Size);

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_AllReportDetails", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }


        }


        public DataSet GetCuttingReportDetails(
                string CompCode, string StyleID, string KeyNo, string Color,
                string Type, string Fabric, string Print, string Quality,
                string Accessory, string Size, string DocketNo, string MarkerNo, string LayerNo)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[14];
                param[0] = new SqlParameter("@Action", "GetCuttingReportData");
                param[1] = new SqlParameter("@StyleID", StyleID);
                param[2] = new SqlParameter("@KeyNo", KeyNo);
                param[3] = new SqlParameter("@CompCode", CompCode);
                param[4] = new SqlParameter("@ColorId", Color);
                param[5] = new SqlParameter("@TypeID", Type);
                param[6] = new SqlParameter("@FabricId", Fabric);
                param[7] = new SqlParameter("@PrintID", Print);
                param[8] = new SqlParameter("@QualityID", Quality);
                param[9] = new SqlParameter("@AccessoryID", Accessory);
                param[10] = new SqlParameter("@SizeID", Size);
                param[11] = new SqlParameter("@PlanNo", DocketNo);
                param[12] = new SqlParameter("@MarkerNo", MarkerNo);
                param[13] = new SqlParameter("@LayerNo", LayerNo);

                DataSet ds = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_AllReportDetails", param);
                return ds;
            }
            catch (Exception ex)
            {
                return new DataSet();
            }
        }



        #endregion CuttingNumbringReport


        #region FabricLayering

        public DataSet GetMapTableAllocationData(string PlanDate, string compCode, string Status)
        {
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@Action", "GetMapTableAllocationData");
            param[1] = new SqlParameter("@CompCode", compCode);
            param[2] = new SqlParameter("@CutPlanDate", PlanDate);
            param[3] = new SqlParameter("@CutPlanID", Status);
            DataSet ds = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_FabricRoll", param);
            return ds;
        }

        public DataTable GetFabricLayeringDetails(string LineID, string PlanNo, string MarkerNo, string LayerNo, string CompCode)
        {
            SqlParameter[] param = new SqlParameter[6];
            param[0] = new SqlParameter("@Action", "GetFabricLayeringDetails");
            param[1] = new SqlParameter("@LineId", LineID);
            param[2] = new SqlParameter("@PlanNo", PlanNo);
            param[3] = new SqlParameter("@MarkerNo", MarkerNo);
            param[4] = new SqlParameter("@LayerPlanNo", LayerNo);
            param[5] = new SqlParameter("@CompCode", CompCode);
            DataTable dt = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_FabricRoll", param).Tables[0];
            return dt;
        }

        public DataTable GetTagDetail(string PlanNo, string MarkerNo, string LayerNo, string CompCode)
        {
            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@Action", "GetTagDetail");
            param[1] = new SqlParameter("@PlanNo", PlanNo);
            param[2] = new SqlParameter("@MarkerNo", MarkerNo);
            param[3] = new SqlParameter("@LayerPlanNo", LayerNo);
            param[4] = new SqlParameter("@CompCode", CompCode);
            DataTable dt = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_FabricRoll", param).Tables[0];
            return dt;
        }

        public DataTable GetFabricLayeringBaledata(string KeyNumber, string PlanNo, string MarkerNo, string LayerNo)
        {
            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@Action", "GetFabricLayeringBaledata");
            param[1] = new SqlParameter("@KeyNumber", KeyNumber);
            param[2] = new SqlParameter("@PlanNo", PlanNo);
            param[3] = new SqlParameter("@MarkerNo", MarkerNo);
            param[4] = new SqlParameter("@LayerPlanNo", LayerNo);
            DataTable dt = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_FabricRoll", param).Tables[0];
            return dt;
        }

        public DataTable InsertFabricConsumtion_List(List<tblFabricRoll> fabricRollList)
        {
            DataTable result = new DataTable();

            using (SqlConnection con = new SqlConnection(conStr1))
            {
                con.Open();

                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    foreach (tblFabricRoll model in fabricRollList)
                    {
                        List<SqlParameter> parameters = new List<SqlParameter>()
                        {
                                new SqlParameter("@Action", "SaveFabricRolls"),
                                new SqlParameter("@Style", model.Style),
                                new SqlParameter("@KeyNumber", model.KeyNumber),
                                new SqlParameter("@Role_No", model.Role_No),
                                new SqlParameter("@Bale_No", model.Bale_No),
                                new SqlParameter("@Lot_No", model.Lot_No),
                                new SqlParameter("@Quantity", model.Quantity),
                                new SqlParameter("@Width", model.Width),
                                new SqlParameter("@LayersLength", model.LayersLength),
                                new SqlParameter("@CPL_per", model.CPL_per),
                                new SqlParameter("@Total_LayerLength", model.Total_LayerLength),
                                new SqlParameter("@NoOfLayers", model.NoOfLayers),
                                new SqlParameter("@Style_FabID", model.Style_FabID),
                                new SqlParameter("@ChallanNo", model.ChallanNo),
                                new SqlParameter("@FabricID", model.FabricID),
                                new SqlParameter("@PrintID", model.PrintID),
                                new SqlParameter("@ColourID", model.ColourID),
                                new SqlParameter("@QualityID", model.QualityID),
                                new SqlParameter("@GrnNo", model.GrnNo),
                                new SqlParameter("@LayerPlanNo", model.LayerPlanNo),
                                new SqlParameter("@SpeardingStartTime", model.SpeardingStartTime),
                                new SqlParameter("@SpeardingEndTime", model.SpeardingEndTime),
                                new SqlParameter("@CuttingStartTime", model.CuttingStartTime),
                                new SqlParameter("@CuttingEndTime", model.CuttingEndTime),
                                new SqlParameter("@SrNo", model.SrNo),
                                new SqlParameter("@PlyHeight", model.PlyHeight),
                                new SqlParameter("@CutterName", model.CutterName),
                                new SqlParameter("@SpreaderName", model.SpreaderName),
                                new SqlParameter("@SpeardingStartDTTM", model.SpeardingStartDTTM),
                                new SqlParameter("@SpeardingEndDTTM", model.SpeardingEndDTTM),
                                new SqlParameter("@CuttingStartDTTM", model.CuttingStartDTTM),
                                new SqlParameter("@CuttingEndDTTM", model.CuttingEndDTTM),
                                new SqlParameter("@UserName", model.UserName),
                                new SqlParameter("@CompCode", model.CompCode),
                                new SqlParameter("@LineId", model.LineID),
                                new SqlParameter("@ConsumeDate", model.ConsumeDate),
                                new SqlParameter("@Bale_id", model.Bale_id),
                                new SqlParameter("@RollStyleID", model.RollStyleID),
                                new SqlParameter("@EndBit", model.EndBit),
                                new SqlParameter("@EndBitRemark", model.EndBitRemark)
                        };
                        //result += SqlHelper.ExecuteNonQuery(tran, CommandType.StoredProcedure, "Proc_FabricRoll", parameters.ToArray());
                        result = SqlHelper.ExecuteDataset(tran, CommandType.StoredProcedure, "Proc_FabricRoll", parameters.ToArray()).Tables[0];
                    }

                    tran.Commit();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    Console.WriteLine("Transaction Error : " + ex.Message);
                    return result;
                }
            }

            return result;
        }

        public DataTable DeleteDetailsdata(string rowId)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@Action", "DeleteTagRecord"),
                    new SqlParameter("@KeyNumber", rowId)
                };

                dt = SqlHelper.ExecuteDataset(conStr1, CommandType.StoredProcedure, "Proc_FabricRoll", param).Tables[0];
            }
            catch (Exception ex)
            {
                Console.WriteLine("Transaction Error : " + ex.Message);
            }

            return dt;
        }

        public int ManageSpreaderCutter(ManageSpreaderCutterModel model)
        {
            int result = 0;
            using (SqlConnection con = new SqlConnection(conStr1))
            {
                con.Open();
                try
                {
                    List<SqlParameter> parameters = new List<SqlParameter>()
                    {
                        new SqlParameter("@Action", "CloseCutMarker"),
                        new SqlParameter("@Style", model.Style),
                        new SqlParameter("@PlyHeight", model.PlyHeight),
                        new SqlParameter("@LayerPlanNo", model.LayerPlanNo),

                     
                        new SqlParameter("@SpreaderName", model.SpreaderName),
                        new SqlParameter("@SpeardingStartDTTM", model.SpeardingStartDTTM),
                        new SqlParameter("@SpeardingEndDTTM", model.SpeardingEndDTTM),
                        new SqlParameter("@SpeardingStartTime", model.SpeardingStartTime),
                        new SqlParameter("@SpeardingEndTime", model.SpeardingEndTime),

                        // Cutter
                        new SqlParameter("@CutterName", model.CutterName),
                        new SqlParameter("@CuttingStartDTTM", model.CuttingStartDTTM),
                        new SqlParameter("@CuttingEndDTTM", model.CuttingEndDTTM),
                        new SqlParameter("@CuttingStartTime", model.CuttingStartTime),
                        new SqlParameter("@CuttingEndTime", model.CuttingEndTime),

                        // Marker
                        new SqlParameter("@MarkerName", model.MarkerName),
                        new SqlParameter("@MarkerStartDTTM", model.MarkerStartDTTM),
                        new SqlParameter("@MarkerEndDTTM", model.MarkerEndDTTM),
                        new SqlParameter("@MarkerStartTime", model.MarkerStartTime),
                        new SqlParameter("@MarkerEndTime", model.MarkerEndTime)
                    };
                   result = SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "Proc_FabricRoll", parameters.ToArray());
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Transaction Error : " + ex.Message);
                    return result;
                }
            }

            return result;
        }

        #endregion FabricLayering


    }
}
