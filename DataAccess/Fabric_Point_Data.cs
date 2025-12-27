using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;

namespace DataAccess
{
    public class Fabric_Point_Data
    {

        RichaERPDataContext rep = new RichaERPDataContext();


        public List<Dictionary<string, object>> GetFabricDefectList(int Top = 0)
        {
            DataTable dt = new DataTable();
            string str = "";
            if (Top == 10)
                str = " SelecT * from ol_Fabric_Defect_Points where Fabric_Point_No <= 10 ORder by Fabric_Point_No   ";
            else
                str = " SelecT * from ol_Fabric_Defect_Points where Fabric_Point_No >10 ORder by Fabric_Point_No where Fabric_Point_No <= 15   ";
            str = " SelecT * from ol_Fabric_Defect_Points   ORder by Fabric_Point_No  ";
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

        public List<Dictionary<string, object>> GetFabricInspectionReport(string GrnNo)
        {
            DataTable dt = new DataTable();
            string str = "";

            str = " Sp_FabricInspectionReport '" + GrnNo + "'  ";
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

        public string CreateBaleSticker(string baleNo, string grnNo, string styleId, string LotNo, string bale_id, string LoginType)
        {
            DataTable dt = GetBaleDetails(baleNo, grnNo, styleId, LotNo, bale_id, LoginType);
            string HtmlContent = GeneratePdfFromHtml(dt);
            return HtmlContent;
        }

        //public DataTable GetBaleDetails(string baleNo, string grnNo, string styleId)
        //{
        //    string str = $"SELECT Role_No,Lot_No,Style,FB.FABRIC,BD.quality,Alias AS Buyer,quantity,BD.width,CLR.NAME AS Colour,Gsm,GF.Grn_no,Fabric_Point_Name,UPPER(BD.Passfail) Passfail FROM BALE_DETAIL BD " +
        //                   $"LEFT JOIN GRN_FAB GF ON BD.grn_no = GF.Grn_no " +
        //                   $"LEFT JOIN STYLE STY ON STY.id = BD.StyleId " +
        //                   $"LEFT JOIN PTY_MT PTM ON PTM.Id = GF.Buyer " +
        //                   $"LEFT JOIN COLOUR CLR ON CLR.id=BD.Colour " +
        //                   $"LEFT JOIN ol_Fabric_Four_Point FP ON FP.GRN_No=GF.Grn_no " +
        //                   $"LEFT JOIN ol_Fabric_Defect_Points DP ON DP.id=FP.Defect_Id " +
        //                   $"LEFT JOIN FABRIC FB ON FB.id=BD.Fabric " +
        //                   $"WHERE BD.BALE_NO = '{baleNo}' AND BD.GRN_NO = '{grnNo}' AND Style='{styleId}'";
        //    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        //    return dt;
        //}
        //before modified 16-06-2025
        //public DataTable GetBaleDetails(string baleNo, string grnNo, string styleId, string LotNo)
        //{
        //    string str = $"SELECT Role_No,Lot_No,Style,FB.FABRIC,BD.quality,Alias AS Buyer,quantity,BD.width,CLR.NAME AS Colour,Gsm,GF.Grn_no,String_AGG(Fabric_Point_Name, ',') Fabric_Point_Name,UPPER(BD.Passfail) Passfail FROM BALE_DETAIL BD " +
        //                   $"LEFT JOIN GRN_FAB GF ON BD.grn_no = GF.Grn_no  AND BD.StyleID = GF.Style     " +
        //                   $"LEFT JOIN STYLE STY ON STY.id = BD.StyleId " +
        //                   $"LEFT JOIN PTY_MT PTM ON PTM.Id = GF.Buyer " +
        //                   $"LEFT JOIN COLOUR CLR ON CLR.id=BD.Colour " +
        //                   $"LEFT JOIN ol_Fabric_Four_Point FP ON FP.GRN_No=BD.Grn_no and FP.StyleId=BD.StyleId  and FP.Bale_No=BD.Bale_No and FP.LotNo = BD.Lot_No " +
        //                   $"LEFT JOIN ol_Fabric_Defect_Points DP ON DP.id=FP.Defect_Id " +
        //                   $"LEFT JOIN FABRIC FB ON FB.id=BD.Fabric " +
        //                   $"WHERE BD.BALE_NO = '{baleNo}' AND BD.GRN_NO = '{grnNo}' AND Style='{styleId}' AND BD.Lot_No='{LotNo}' " +
        //                   $"GROUP BY Role_No,Lot_No,Style,FB.FABRIC,BD.quality,Alias,quantity,BD.width,CLR.NAME,Gsm,GF.Grn_no,BD.Passfail";
        //    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        //    return dt;
        //}
        //Modified 16-06-2025

        public DataTable GetBaleDetails(string baleNo, string grnNo, string styleId, string LotNo, string bale_id, string LoginType)
        {
            string str = "";

            str = $"WITH DefectCounts AS (   SELECT Role_No,Lot_No,STY.id StyleId,bd.Fabric FabricID,STY.StyleNo Style,FB.FABRIC,BD.quality,Alias AS Buyer,quantity,BD.width,CLR.NAME AS Colour,PRT.Name PrintName,BD.[Print] PrintId,BD.Colour ColorId," +
                           $"BD.quality qualityId,Gsm,GF.Grn_no,isnull(FP.DefectName ,DP.Fabric_Point_Name)  Fabric_Point_Name, GF.RecWidth RecWidth,BD.Actlength, " +
                           $"COUNT(*) AS DefectCount, UPPER(BD.Passfail) Passfail,sum(Defect_Point) TotalPoint,BD.Remark,BD.CheckedLength  ,E.EMPL_NAME,Left(U.UNITS,1) UOM" +
                           $",Convert(varchar,BD.CloseDTTM) CloseDTTM,Bd.bale_id,Bd.MatType,A.Accessory,T.Type,S.SIZEs,BD.TotalPoint PenaltyPoint " +
                           $" FROM BALE_DETAIL BD " +
                           $"LEFT JOIN (Select Grn_no,Buyer,Style,Fabric,[PRINT],Colour,quality,width RecWidth,Gsm,UOM,sum(Recvd_qty) Recvd_qty  from GRN_FAB  " +
                           $"   Group by Grn_no,Buyer,Style,Fabric,[PRINT],Colour,quality,width,Gsm,UOM) GF ON BD.grn_no = GF.Grn_no  AND BD.StyleID = GF.Style   and    bd.Fabric = GF.Fabric  and bd.[Print] = GF.[Print]  and bd.colour = GF.Colour   " +

                           $"LEFT JOIN (Select Grn_no,Buyer,Style,Accessory,Type,Size,Colour,UOM,sum(Recvd_qty) Recvd_qty  from GRN_ACC  " +
                           $"   Group by Grn_no,Buyer,Style,Accessory,Type,Size,Colour,UOM) GA ON BD.grn_no = GA.Grn_no  AND BD.StyleID = GA.Style   and    bd.AccessoryId = GA.Accessory  and    bd.SizeId = GA.Size  " +
                           $" and bd.[Typeid] = GA.[Type]  and bd.colour = GA.Colour   " +

                           $"LEFT JOIN STYLE STY ON STY.id = BD.StyleId " +
                           $"LEFT JOIN PTY_MT PTM ON PTM.Id = GF.Buyer " +
                           $" Left Join UNIT U on GF.UOM = U.id " +
                           $"LEFT JOIN COLOUR CLR ON CLR.id=BD.Colour " +
                           $"LEFT JOIN [Print] PRT ON PRT.id=BD.[Print] " +

                           $"LEFT JOIN [Accessory] A ON A.id= BD.[AccessoryId] " +
                           $"LEFT JOIN [Type] T ON T.id= BD.[Typeid] " +
                           $"LEFT JOIN [Size1] S ON S.id= BD.[SizeId] " +

                           $"LEFT JOIN Pads_richa..Employee E ON E.Code = BD.CloseBy " +
                           $"LEFT JOIN ol_Fabric_Four_Point FP ON FP.GRN_No=BD.Grn_no and FP.LoginType = '{LoginType}' and FP.StyleId=BD.StyleId  and FP.Bale_No=BD.Bale_No and FP.LotNo = BD.Lot_No and    bd.Fabric = FP.FabricId and bd.[Print] = FP.PrintId and bd.colour = FP.ColourId " +
                           $"LEFT JOIN ol_Fabric_Defect_Points DP ON DP.id=FP.Defect_Id " +
                           $"LEFT JOIN FABRIC FB ON FB.id=BD.Fabric " +
                           $"WHERE BD.BALE_NO = '{baleNo}' AND BD.GRN_NO = '{grnNo}' AND BD.StyleId ='{styleId}' AND BD.Lot_No='{LotNo}' and BD.bale_id ='{bale_id}'   " +
                           $"GROUP BY Role_No,Lot_No,STY.StyleNo,FB.FABRIC,STY.id,bd.Fabric,BD.quality,Alias,quantity,BD.width,PRT.NAME,Gsm,GF.Grn_no,BD.Passfail,BD.[Print],CLR.Name,BD.Remark" +
                           $" ,BD.Colour ,BD.quality,EMPL_NAME,BD.CheckedLength, GF.RecWidth ,BD.Actlength,Left(U.UNITS,1) ,CloseDTTM,Bd.bale_id,Bd.MatType" +
                           $",A.Accessory,T.Type,S.SIZEs,BD.TotalPoint ,isnull(FP.DefectName ,DP.Fabric_Point_Name)  )," +

                           $"FinalDefectDeatils AS ( " +
                           $"SELECT Role_No,Lot_No,Style,FABRIC,quality,StyleId,FabricID,Buyer,quantity,width,Colour,PrintId,ColorId,qualityId,Gsm,Grn_no,Passfail,sum(TotalPoint) TotalPoint,Remark,PrintName, " +
                           $"    case when isnull(TotalPoint,0) > 0 then   STRING_AGG(FORMATMESSAGE('%s(%d)', Fabric_Point_Name, TotalPoint), ', ') else '' end AS Fabric_Defects" +
                           $" ,EMPL_NAME,CheckedLength,UOM ,RecWidth,Actlength ,CloseDTTM,bale_id,MatType,Accessory,Type,SIZEs,PenaltyPoint " +
                           $"  FROM DefectCounts " +
                           $"   GROUP BY Role_No, Lot_No, Style, FABRIC, quality,StyleId,FabricID, Buyer, quantity, width, Colour,PrintId,ColorId,qualityId, Gsm, Grn_no, " +
                           $"   Passfail,Remark,PrintName,TotalPoint,EMPL_NAME ,CloseDTTM ,CheckedLength,UOM,RecWidth,Actlength,bale_id,MatType,Accessory,Type,SIZEs,PenaltyPoint  " +
                           $"  ) " +

                           $"  SELECT Role_No,Lot_No,Style,FABRIC,quality,StyleId,FabricID,Buyer,quantity,width,Colour,PrintId,ColorId,qualityId,Gsm,Grn_no,Passfail,Remark,EMPL_NAME " +
                           $" ,CloseDTTM,PrintName, UOM " +
                          // $"   ,case when UOM = 'M' then round(sum(TotalPoint) * 10000.0 /(CheckedLength * Width*2.54),2) when UOM = 'Y' then round(sum(TotalPoint) * 3600.0 /(CheckedLength*1.09361 * Width),2) else 0 end PenaltyPoint" +
                           $" ,PenaltyPoint,sum(TotalPoint) TotalPoint,STRING_AGG(Fabric_Defects,',') Fabric_Defects" +
                           $"  ,RecWidth,Actlength,bale_id,MatType,Accessory,Type,SIZEs  " +
                           $" FROM FinalDefectDeatils " +
                           $" Group by Role_No,Lot_No,Style,FABRIC,quality,StyleId,FabricID,Buyer,quantity,width,Colour,PrintId,ColorId,qualityId,Gsm,Grn_no,Passfail,Remark" +
                           $" ,PrintName,EMPL_NAME ,CloseDTTM,CheckedLength ,RecWidth,UOM,Actlength,bale_id,MatType,Accessory,Type,SIZEs,PenaltyPoint  ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            return dt;
        }



        //public string UpdateBaleCheckedLengthInfo(tblFabric_4_point _tblFabric_4_point)
        ////string grnNo, string baleNo, float CheckedLength, string passFail, string ClosedateTime
        ////, string closedBy, string Remark, string ColorMatch, string ShadeLot, string HandFeel)
        //{

        //    string str = "";
        //    str = " UPDATE  bale_detail SET CheckedLength='" + _tblFabric_4_point.CheckedLength + "',Remark='" + _tblFabric_4_point.Remark + "',ColorMatch='"
        //        + _tblFabric_4_point.ColorMatch + "',ShadeLot='" + _tblFabric_4_point.ShadeLot + "',HandFeel='" + _tblFabric_4_point.HandFeel + "', Passfail='" + _tblFabric_4_point.passFail
        //         + "' ,CloseDTTM=GetDate(),cutWaste='" + _tblFabric_4_point.cutWaste + "',CloseBy='" + _tblFabric_4_point.closedBy
        //         //+ "'  WHERE Bale_id =   '" + _tblFabric_4_point.GRN_No + "'AND bale_no= '" + _tblFabric_4_point.baleNo + "' and Lot_no = '" + _tblFabric_4_point.LotNo + "'";
        //         + "'  WHERE Bale_id =   '" + _tblFabric_4_point.bale_id + "' ";

        //    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);
        //    return "";
        //}



        #region FabricInspectionWorksheet


        public DataSet GetFabricInspectionRPT(string StyleId, string GrnNo, string Fabric, string Color, string Print, string Quality, string RefNo
            , string Report, string Accessory, string Size, string Type, string MatType, string Inspectiondate, string UserName)
        {
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] param = new SqlParameter[16];
                //if (Report == "0")
                //{
                     param[0] = new SqlParameter("@Action", "FabricInspectionWorksheet");
                //}
                //else
                //{
                    //param[0] = new SqlParameter("@Action", "FabricInspectionWorksheetBuyer");
                //}
                param[1] = new SqlParameter("@GrnNo", GrnNo);
                param[2] = new SqlParameter("@FabricId", Fabric);
                param[3] = new SqlParameter("@ColorId", Color);
                param[4] = new SqlParameter("@PrintId", Print);
                param[5] = new SqlParameter("@QualityId", Quality);
                param[6] = new SqlParameter("@StyleId", StyleId);
                param[7] = new SqlParameter("@RefNo", RefNo);
                param[8] = new SqlParameter("@Report", Report);
                param[9] = new SqlParameter(" @AccessoryId", Accessory);
                param[10] = new SqlParameter("@TypeId", Type);
                param[11] = new SqlParameter("@SizeId", Size);
                param[12] = new SqlParameter("@Mattype", MatType);
                param[13] = new SqlParameter("@InspectionDate", Inspectiondate);
                param[14] = new SqlParameter("@EmpCode", UserName);
                param[15] = new SqlParameter("@LoginType", Report == "0" ? "QC" : "QA");

                //string Query = $@"EXEC Proc_RptFabricInsWrs @GrnNo = '{GrnNo}' ,@FabricId = '{Fabric}', @ColorId = '{Color}', @PrintId = '{Print}', @QualityId = '{Quality}', @StyleId = '{StyleId}',
                //                                            @RefNo = '{RefNo}' , @Report = '{Report}', @AccessoryId = '{Accessory}', @TypeId = '{Type}', @SizeId = '{Size}', @Mattype = '{MatType}'
                //                                             @@InspectionDate = '{Inspectiondate}', @EmpCode = '{UserName}', @LoginType = 'QC'
                //";

                ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetFabricInspectionRPT: " + ex.Message);
            }
            return ds;
        }



        public DataTable GetPenaltyPoint(string length, string width, string unitId, string defectPoints, string gsmBW)
        {
            string query = $@" SELECT dbo.Fn_GetPenaltyPoint(
                                '{length}', 
                                '{width}', 
                                '{unitId}', 
                                '{defectPoints}', 
                                '{gsmBW}'
                        ) AS PenaltyPoint";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),CommandType.Text,query).Tables[0];
            return dt;
        }

        public DataTable GetBuyer(string compCode)
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Action", "GetBuyer");
            param[1] = new SqlParameter("@CompCode", compCode);
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
            return dt;
        }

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

        public DataTable GetBuyerStyleSearch(int BuyerID)
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Action", "GetBuyerStyleSearch");
            param[1] = new SqlParameter("@BuyerId", BuyerID);
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
            return dt;
        }

        public DataTable GetRefNoByStyle(int StyleId, string Fabric, string Color, string Print, string Quality, string GrnNo, string Accessory, string Type, string Size, string MatType)
        {
            SqlParameter[] param = new SqlParameter[11];
            param[0] = new SqlParameter("@Action", "GetRefNoByStyle");
            param[1] = new SqlParameter("@StyleId", StyleId);
            param[2] = new SqlParameter("@FabricId", Fabric);
            param[3] = new SqlParameter("@ColorId", Color);
            param[4] = new SqlParameter("@PrintId", Print);
            param[5] = new SqlParameter("@QualityId", Quality);
            param[6] = new SqlParameter("@GrnNo", GrnNo);
            param[7] = new SqlParameter("@AccessoryId", Accessory);
            param[8] = new SqlParameter("@TypeId", Type);
            param[9] = new SqlParameter("@SizeId", Size);
            param[10] = new SqlParameter("@Mattype", MatType);
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
            return dt;
        }

        //public DataTable GetRefNoByStyle(int StyleId)
        //{
        //    SqlParameter[] param = new SqlParameter[2];
        //    param[0] = new SqlParameter("@Action", "GetRefNoByStyle");
        //    param[1] = new SqlParameter("@StyleId", StyleId);
        //    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
        //    return dt;
        //}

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

        public string GetFourPointStatus(int BuyerID, int UOM, float Point)
        {
            string str = "Select * from tblFabric_FourPointStatus where UOM = " + UOM + " and Point <= " + Point;
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
                return "Fail";
            else
                return "Pass"; 
        }


        public DataTable GetGrnData(string BuyerID, string StyleID, string KeyNo, string Fabric, string Color, string Print, string Quality)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[8];
                param[0] = new SqlParameter("@Action", "GetGrnData");
                param[1] = new SqlParameter("@StyleId", StyleID);
                param[2] = new SqlParameter("@BuyerId", BuyerID);
                param[3] = new SqlParameter("@KeyNo", KeyNo);
                param[4] = new SqlParameter("@FabricId", Fabric);
                param[5] = new SqlParameter("@ColorId", Color);
                param[6] = new SqlParameter("@PrintId", Print);
                param[7] = new SqlParameter("@QualityId", Quality);
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
                return dt;
            }
            catch(Exception ex)
            {
                return dt;
            }
        }

        public DataTable GetInspectiondate(int StyleId, string Fabric, string Color, string Print, string Quality, string GrnNo, string Accessory, string Type, string Size, string MatType, string RefNo)
        {
            SqlParameter[] param = new SqlParameter[12];
            param[0] = new SqlParameter("@Action", "GetInspectiondate");
            param[1] = new SqlParameter("@StyleId", StyleId);
            param[2] = new SqlParameter("@FabricId", Fabric);
            param[3] = new SqlParameter("@ColorId", Color);
            param[4] = new SqlParameter("@PrintId", Print);
            param[5] = new SqlParameter("@QualityId", Quality);
            param[6] = new SqlParameter("@GrnNo", GrnNo);
            param[7] = new SqlParameter("@AccessoryId", Accessory);
            param[8] = new SqlParameter("@TypeId", Type);
            param[9] = new SqlParameter("@SizeId", Size);
            param[10] = new SqlParameter("@Mattype", MatType);
            param[11] = new SqlParameter("@RefNo", RefNo);
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
            return dt;
        }


        public DataTable GetEnterByName(int StyleId, string Fabric, string Color, string Print, string Quality, string GrnNo, string Accessory, string Type, string Size, string MatType, string RefNo)
        {
            SqlParameter[] param = new SqlParameter[12];
            param[0] = new SqlParameter("@Action", "GetEnterByName");
            param[1] = new SqlParameter("@StyleId", StyleId);
            param[2] = new SqlParameter("@FabricId", Fabric);
            param[3] = new SqlParameter("@ColorId", Color);
            param[4] = new SqlParameter("@PrintId", Print);
            param[5] = new SqlParameter("@QualityId", Quality);
            param[6] = new SqlParameter("@GrnNo", GrnNo);
            param[7] = new SqlParameter("@AccessoryId", Accessory);
            param[8] = new SqlParameter("@TypeId", Type);
            param[9] = new SqlParameter("@SizeId", Size);
            param[10] = new SqlParameter("@Mattype", MatType);
            param[11] = new SqlParameter("@RefNo", RefNo);
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
            return dt;
        }


        #endregion FabricInspectionWorksheet
        

        #region QA Points Removal
        public DataTable GetEligibleStyle(string compCode, string BuyerID, int StyleID)
        {
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@Action", "GetEligibleStyle");
            param[1] = new SqlParameter("@CompCode", compCode);
            param[2] = new SqlParameter("@BuyerID", BuyerID);
            param[3] = new SqlParameter("@StyleID", StyleID);
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
            return dt;
        }

        public DataTable GetKeyNumberStyleWise(string compCode, string BuyerID, string StyleID, string keyNo)
        {
            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@Action", "GetKeyNo");
            param[1] = new SqlParameter("@CompCode", compCode);
            param[2] = new SqlParameter("@BuyerID", BuyerID);
            param[3] = new SqlParameter("@StyleID", StyleID);
            param[4] = new SqlParameter("@keyNo", keyNo);
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
            return dt;
        }

        public DataTable GetEligibleBuyers(string compCode, int BuyerId)
        {
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Action", "GetEligibleBuyers");
            param[1] = new SqlParameter("@CompCode", compCode);
            param[2] = new SqlParameter("@BuyerID", BuyerId);
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
            return dt;
        }

        public int ManageRemovalDetailsData(string CompCode, string UserName, List<RemovalPoints> FinalPoints)
        {
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
            conn.Open();
            using (SqlTransaction trans = conn.BeginTransaction(IsolationLevel.ReadUncommitted))
            {
                try
                {
                    int version = GetVersion(trans, CompCode, UserName, FinalPoints[0], 1);

                    foreach (var rowdata in FinalPoints)
                    {
                        // Handle DefectPoint_1

                        if (rowdata.DefectPoint_1 > 0)
                        {

                            for (int i = 0; i < rowdata.DefectPoint_1; i++)
                            {
                                ExecuteSql(trans, CompCode, UserName, rowdata, 1, version);
                            }
                        }

                        // Handle DefectPoint_2
                        //  int version2 = GetVersion(trans, CompCode, UserName, rowdata, 2);
                        if (rowdata.DefectPoint_2 > 0)
                        {

                            for (int i = 0; i < rowdata.DefectPoint_2; i++)
                            {
                                ExecuteSql(trans, CompCode, UserName, rowdata, 2, version);
                            }
                        }
                        // Handle DefectPoint_3
                        // int version3 = GetVersion(trans, CompCode, UserName, rowdata, 3);
                        if (rowdata.DefectPoint_3 > 0)
                        {
                            for (int i = 0; i < rowdata.DefectPoint_3; i++)
                            {
                                ExecuteSql(trans, CompCode, UserName, rowdata, 3, version);
                            }
                        }

                        // Handle DefectPoint_4
                        //  int version4 = GetVersion(trans, CompCode, UserName, rowdata, 4);
                        if (rowdata.DefectPoint_4 > 0)
                        {

                            for (int i = 0; i < rowdata.DefectPoint_4; i++)
                            {
                                ExecuteSql(trans, CompCode, UserName, rowdata, 4, version);
                            }
                        }

                    }
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    return 0;
                }
            }
            return 1;
        }

        private int GetVersion(SqlTransaction trans, string CompCode, string UserName, RemovalPoints rowdata, int DefectCount)
        {
            object result = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[18];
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
                param[17] = new SqlParameter("@DefectName", rowdata.DefectName);

                result = SqlHelper.ExecuteScalar(trans, CommandType.StoredProcedure, "Proc_AllReportDetails", param);
                return Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                return Convert.ToInt32(result);
            }

        }

        private void ExecuteSql(SqlTransaction trans, string CompCode, string UserName, RemovalPoints rowdata, int DefectCount, int version)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[20];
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
                param[16] = new SqlParameter("@Versions", version);
                param[17] = new SqlParameter("@DefectType", rowdata.DefectType);
                param[18] = new SqlParameter("@DefectName", rowdata.DefectName);
                param[19] = new SqlParameter("@Mattype", rowdata.Mattype);

                SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "Proc_AllReportDetails", param);

            }

            catch (Exception ex)
            {

            }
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

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_AllReportDetails", param).Tables[0];
                return dt;
            }

            catch (Exception ex)
            {
                return dt;
            }
        }


        public DataTable GetPointsRemovalDetails(string BuyerID, string StyleID, string KeyNo, string Mattype, string FabricID,
            string ColorID, string PrintID, string QualityID, string AccessoryID, string Type, string SizeID, string DefectType, string DefectName)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[14];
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
                param[13] = new SqlParameter("@DefectName", DefectName);

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_AllReportDetails", param).Tables[0];
                return dt;
            }

            catch (Exception ex)
            {
                return dt;
            }
        }


        #endregion QA Points Removal
        
        #region LabEntry

        public DataTable GetLabDetails(string Compcode, string styleID, string fabric,
          string color, string print, string quality, string BaleId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[8];

                param[0] = new SqlParameter("@Action", "GetLabDetails");
                param[1] = new SqlParameter("@FabricId", fabric);
                param[2] = new SqlParameter("@ColorId", color);
                param[3] = new SqlParameter("@PrintID", print);
                param[4] = new SqlParameter("@QualityID", quality);
                param[5] = new SqlParameter("@StyleID", styleID);
                param[6] = new SqlParameter("@CompCode", Compcode);
                param[7] = new SqlParameter("@BaleId", BaleId);

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_AllReportDetails", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
        }


        public DataTable GetBaleNo(string Compcode, string styleID, string fabric,
                  string color, string print, string quality)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[7];

                param[0] = new SqlParameter("@Action", "GetBaleNo");
                param[1] = new SqlParameter("@FabricId", fabric);
                param[2] = new SqlParameter("@ColorId", color);
                param[3] = new SqlParameter("@PrintID", print);
                param[4] = new SqlParameter("@QualityID", quality);
                param[5] = new SqlParameter("@StyleID", styleID);
                param[6] = new SqlParameter("@CompCode", Compcode);

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_AllReportDetails", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
        }

        public DataTable GetCSV()
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[1];

                param[0] = new SqlParameter("@Action", "GetCSV");
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_AllReportDetails", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
        }

        public int ManageLabEntryData(string CompCode, List<LabEntry> LabEntryData, string userName)
        {
            int result = 0;
            try
            {
                foreach (var Labdata in LabEntryData)
                {
                    SqlParameter[] param = new SqlParameter[19];
                    param[0] = new SqlParameter("@Action", "ManageLabEntryData");
                    param[1] = new SqlParameter("@BaleId", Labdata.Bale_Id);
                    param[2] = new SqlParameter("@ShrinkageWidth", Labdata.ShrinkageWidth);
                    param[3] = new SqlParameter("@GsmAw_Required", Labdata.GsmAw_Required);
                    param[4] = new SqlParameter("@CSVStart", Labdata.CSVStart);
                    param[5] = new SqlParameter("@Bowing", Labdata.Bowing);
                    param[6] = new SqlParameter("@Bowing_Print", Labdata.Bowing_Print);
                    param[7] = new SqlParameter("@Cf_Dry", Labdata.Cf_Dry);
                    param[8] = new SqlParameter("@Cf_Wet", Labdata.Cf_Wet);
                    param[9] = new SqlParameter("@Tourqing_Ac", Labdata.Tourqing_Ac);
                    param[10] = new SqlParameter("@LSVStart", Labdata.LSVStart);
                    param[11] = new SqlParameter("@Ph", Labdata.Ph);
                    param[12] = new SqlParameter("@Gsm_Bw", Labdata.Gsm_Bw);
                    param[13] = new SqlParameter("@GSM_Aw", Labdata.GSM_Aw);
                    param[14] = new SqlParameter("@Tourqing_Bd", Labdata.Tourqing_Bd);
                    param[15] = new SqlParameter("@UserName", userName);
                    param[16] = new SqlParameter("@ShrinkageLength", Labdata.ShrinkageLength);
                    param[17] = new SqlParameter("@CSVEnd", Labdata.CSVEnd);
                    param[18] = new SqlParameter("@LSVEnd", Labdata.LSVEnd);
                    result += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_AllReportDetails", param);
                }
                return result;
            }
            catch (Exception ex)
            {
                return result;
            }
        }

        #endregion LabEntry


        #region Cutting manager Pending And Approvel End
        public DataTable GetPointSlabdata(string BuyerID, string StyleID, string KeyNo, string Mattype, string FabricID, string ColorID, string PrintID, string QualityID, string SizeID, string Type, string AccessoryID)
        {
            DataTable dt = new DataTable();

            string Query = $@"SELECT 
                        ISNULL(ROUND(CAST(ps.From_Point AS DECIMAL(18,3)), 3), 0) AS [FP],
                        ISNULL(ROUND(CAST(ps.To_Point AS DECIMAL(18,3)), 3), 0) AS [TP],
                        ROUND(SUM(bd.quantity), 3) AS TotalQuantity,
                        CASE 
                            WHEN ps.SlabID IS NULL THEN 'Fail'
                            ELSE 'Pass'
                        END AS Status,
                        String_agg(bd.Bale_id,',') Bale_ids,
						I.CuttingManager_Required_Per,
						I.CuttingManager_Required_Remark 
            
                    FROM bale_detail bd
                    Left Join tbl_BailInfo I on bd.bale_id = I.baleid
                    LEFT JOIN point_slab ps
                        ON TRY_CAST(ps.From_Point AS FLOAT) <= bd.TotalPoint
                       AND TRY_CAST(ps.To_Point AS FLOAT) >= bd.TotalPoint
                ";

            if (Mattype == "F")
            {
                Query += $@"WHERE bd.StyleId = '{StyleID}' AND bd.Fabric = '{FabricID}' AND bd.[Print] = '{PrintID}' AND bd.Colour = '{ColorID}' AND bd.quality = '{QualityID}'";
            }
            else if (Mattype == "A")
            {
                Query += $@"WHERE bd.StyleId = '{StyleID}' AND bd.Colour = '{ColorID}' AND AccessoryId = '{AccessoryID}' AND SizeId = '{SizeID}' AND TypeId = '{Type}'";
            }

            Query += @" GROUP BY ps.SlabID, ps.Slab_Name, ps.From_Point, ps.To_Point,
					I.CuttingManager_Required_Per,
						I.CuttingManager_Required_Remark 
                    ORDER BY 
                        CASE WHEN ps.SlabID IS NULL THEN 999999 ELSE ps.SlabID END;";

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(Query, conn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public DataTable GetMerchantReviewData(string FabricID, string PrintID, string ColourID, string QualityID, string SizeID, string TypeID, string StyleID, string AccessoryID)
        {
            try
            {
                DataTable dt = new DataTable();

                string Query = @"       SELECT 
                                           cm.M_Remarkes,
                                           cm.IsApproved,
                                           ISNULL(ROUND(CAST(ps.From_Point AS DECIMAL(18,3)), 3), 0) AS [FP],
                                           ISNULL(ROUND(CAST(ps.To_Point AS DECIMAL(18,3)), 3), 0) AS [TP],
                                           ROUND(SUM(bd.quantity), 3) AS TotalQuantity,
                                   CASE 
                                       WHEN ps.SlabID IS NULL THEN 'Fail'
                                       ELSE 'Pass'
                                   END AS Status,
                                   String_agg(bd.Bale_id,',') Bale_ids,
					                        cm.CuttingManager_Required_Per,
					                        cm.CuttingManager_Required_Remark
                                   
                               FROM bale_detail bd
                               INNER JOIN tbl_BailInfo cm ON bd.bale_id = cm.BaleId
                               LEFT JOIN point_slab ps
                                   ON TRY_CAST(ps.From_Point AS FLOAT) <= bd.TotalPoint
                                  AND TRY_CAST(ps.To_Point AS FLOAT) >= bd.TotalPoint
      

                           WHERE cm.CuttingManager_Required_Per is not null 
                              AND cm.CuttingManager_Required_Remark is not null
                            and cm.Fabric = " + FabricID + @" 
                               and cm.PrintID = " + PrintID + @"
                               and cm.Colour = " + ColourID + @"
                               and cm.Quality = " + QualityID + @" 
                               and cm.Size = " + SizeID + @"
                               and cm.Type = " + TypeID + @"
                               and cm.StyleID = " + StyleID + @"
                               and cm.AccessoryID = " + AccessoryID + @"
                           GROUP BY ps.SlabID, ps.Slab_Name, ps.From_Point, ps.To_Point,cm.CuttingManager_Required_Per,
					                        cm.CuttingManager_Required_Remark,cm.M_Remarkes,cm.IsApproved 
                         ORDER BY
                        CASE WHEN ps.SlabID IS NULL THEN 999999 ELSE ps.SlabID END;";

                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(Query, conn))
                    {
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetPendingApprovels(string Fabric, string print, string Quality, string size, string style, string Status, string Fromdate, string Todate)
        {
            DataTable dt = new DataTable();
            string Query = $@" SELECT DISTINCT 
                                [TYPE].[TYPE],
                                FB.FABRIC,
                                PT.[Name] AS Prints,
                                QY.QUALITY,
                                SM.size_type AS Size,
                                SY.STYLENO AS Style,
                                CL.[NAME] AS Colour,
                                BI.Fabric FabricID,
                                BI.PrintID,
                                BI.Colour ColourID,
                                BI.Quality QualityID,
                                BI.AccessoryID,
                                BI.Size SizeID,
                                BI.Type TypeID,
                                BI.StyleID
                            FROM tbl_BailInfo BI
                            LEFT JOIN [TYPE]   ON [TYPE].id = BI.Type
                            LEFT JOIN FABRIC   FB ON FB.id = BI.Fabric
                            LEFT JOIN [PRINT]  PT ON PT.id = BI.PrintID
                            LEFT JOIN QUALITY  QY ON QY.id = BI.Quality
                            LEFT JOIN SIZE_MA  SM ON SM.id = BI.Size
                            LEFT JOIN COLOUR   CL ON CL.id = BI.Colour
                            LEFT JOIN STYLE   SY ON SY.id = BI.StyleID";
            if (Status == "Approve")
            {
                Query += " WHERE BI.IsApproved IS NOT NULL " +
                        " AND  FORMAT(bi.Merchant_Dttm,'yyyy-MM-dd') BETWEEN  '" + Fromdate + "' AND '" + Todate + "' ";
            }
            else
            {
                Query += " WHERE BI.IsApproved IS NULL ";
            }

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(Query, conn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public bool SaveCuttingManager(string ID, string BuyerID, string StyleID, string KeyNo, string Mattype,
                                        string FabricID, string ColorID, string PrintID, string QualityID,
                                        string AccessoryID, string Type, string SizeID, string PenalityPointSlab,
                                        string TotalQuantity, string RequiredPercent, string RequiredQuantity,
                                        string Remarks, string RowIndex, string userName)
        {
            try
            {
                using (SqlConnection cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()))
                {
                    cnn.Open();
                    var BaleID = ID.Split(',');
                    foreach (var B_ID in BaleID)
                    {
                        string Query = $@"if Exists(select BaleId from tbl_BailInfo where BaleId = '{B_ID}')  
                            begin 
                              Update tbl_BailInfo set CuttingManager_Required_Per = '{RequiredPercent}',
                              CuttingManager_Required_Remark = '{Remarks}' ,CuttingManager_BY = '{userName}' ,CuttingManager_Dttm =GETDATE()
                               WHERE BaleId  = '{B_ID}'
                            end
                            else 
                            begin 
                             insert into tbl_BailInfo (BaleId,Fabric,PrintID,Colour,Quality,AccessoryID,Size,[Type],StyleID,
				                            CuttingManager_Required_Per,CuttingManager_Required_Remark,CuttingManager_BY,CuttingManager_Dttm)  

				                            VALUES('{B_ID}','{FabricID}','{PrintID}','{ColorID}','{QualityID}','{AccessoryID}','{SizeID}','{Type}','{StyleID}',
				                            '{RequiredPercent}','{Remarks}','{userName}',GETDATE())

                            end";
                        using (SqlCommand cmd = new SqlCommand(Query, cnn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
        public bool UpdateMerchantReview(string ID, string Approval, string MerchantRemark, string userName)
        {

            try
            {
                using (SqlConnection cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()))
                {
                    string query = $@"UPDATE tbl_BailInfo 
                                     SET M_Remarkes = '{MerchantRemark}',Merchant_BY = '{userName}',Merchant_Dttm=GETDATE()   ";
                    if (Approval == "Select Approval")
                    {
                        query += ",IsApproved = Null";
                    }
                    else
                    {
                        query += $",IsApproved = '{Approval}'";
                    }

                    query += $"      WHERE BaleId IN ({ID})";

                    using (SqlCommand cmd = new SqlCommand(query, cnn))
                    {
                        cnn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        #endregion Cutting manager Pending And Approvel End


        #region Cutting Manager
        public DataTable GetPointSlabdata(string StyleNo)
        {
            DataTable dt = new DataTable();

            //string Query = $@"
            //            SELECT 
            //                ROUND(CAST(ps.From_Point AS DECIMAL(18,3)), 3) AS [FP],
            //                ROUND(CAST(ps.To_Point AS DECIMAL(18,3)), 3) AS [TP],
            //                ROUND(SUM(bd.quantity), 3) AS TotalQuantity
            //            FROM bale_detail bd
            //            INNER JOIN point_slab ps
            //                ON TRY_CAST(ps.From_Point AS FLOAT) <= bd.TotalPoint
            //               AND TRY_CAST(ps.To_Point AS FLOAT) >= bd.TotalPoint
            //            where bd.StyleId = {StyleNo}
            //            GROUP BY ps.SlabID, ps.Slab_Name, ps.From_Point, ps.To_Point
            //            ORDER BY ps.SlabID;";

            string Query = $@"SELECT 
                        ISNULL(ROUND(CAST(ps.From_Point AS DECIMAL(18,3)), 3), 0) AS [FP],
                        ISNULL(ROUND(CAST(ps.To_Point AS DECIMAL(18,3)), 3), 0) AS [TP],
                        ROUND(SUM(bd.quantity), 3) AS TotalQuantity,
                        CASE 
                            WHEN ps.SlabID IS NULL THEN 'Fail'
                            ELSE 'Pass'
                        END AS Status,
                        String_agg(Bale_id,',') Bale_ids
                    FROM bale_detail bd
                    LEFT JOIN point_slab ps
                        ON TRY_CAST(ps.From_Point AS FLOAT) <= bd.TotalPoint
                       AND TRY_CAST(ps.To_Point AS FLOAT) >= bd.TotalPoint
                    WHERE bd.StyleId = {StyleNo}
                    GROUP BY ps.SlabID, ps.Slab_Name, ps.From_Point, ps.To_Point
                    ORDER BY 
                        CASE WHEN ps.SlabID IS NULL THEN 999999 ELSE ps.SlabID END;";

            //using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()))
            //{
            //    conn.Open();
            //    using (SqlCommand cmd = new SqlCommand(Query, conn))
            //    {
            //        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            //        {
            //            da.Fill(dt);
            //        }
            //    }
            //}

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Query).Tables[0];
            return dt;
        }
        #endregion Cutting Manager

        public string GeneratePdfFromHtml(DataTable dt)
        {
            StringBuilder html = new StringBuilder();
            var ImageURL = "";
            foreach (DataRow row in dt.Rows)
            {
                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                //QRCodeGenerator.QRCode qrCode = qrGenerator.CreateQrCode("{\"Role_No\" : \"" + row[0].ToString() + "\", \"Lot_No\" : \""
                //    + row[1].ToString() + "\", \"Grn_No\" : \"" + row["Grn_no"].ToString() + "\", \"StyleId\" : \"" + row["StyleId"].ToString()
                //    + "\", \"FabricID\" : \"" + row["FabricID"].ToString() + "\", \"PrintId\" : \"" + row["PrintId"].ToString()
                //    + "\", \"ColorId\" : \"" + row["ColorId"].ToString() + "\",\"qualityId\" : \"" + row["qualityId"].ToString() + "\"}", QRCodeGenerator.ECCLevel.Q);

                QRCodeGenerator.QRCode qrCode = qrGenerator.CreateQrCode("{\"Role_No\" : \"" + row[0].ToString() + "\", \"Lot_No\" : \""
                    + row[1].ToString() + "\", \"Grn_No\" : \"" + row["Grn_no"].ToString() + "\", \"bale_id\" : \"" + row["bale_id"].ToString()
                    + "\"}", QRCodeGenerator.ECCLevel.H);

                using (Bitmap qrBitmap = qrCode.GetGraphic(20))
                {
                    string base64 = Convert.ToBase64String(BitmapToByteArray(qrBitmap));
                    ImageURL = "data:image/png;base64," + base64;
                }


                //<td style='width: 10%; border: 1px solid black; padding: 5px; text-align: center; font-size: 16px;'>Lot No
                //                       </td>
                //<td style='border: 1px solid black; padding: 5px; text-align: center; font-size: 28px; font-weight: bold;'>
                //                                         " + row["Lot_No"] + @"
                //                                     </td>
                html.Append(@"
                     <style>
                                @media print {

                                    html, body {
                                        margin:2px;
                                        padding: 0;
                                        font-family: Arial, sans-serif;
                                        box-sizing: border-box;
                                        /* Ensure no page margins */
                                        -webkit-print-color-adjust: exact;
                                    }

                                    @page {
                                        size: 100% 100%;  /* Force 100% size */
                                        margin: 0;  /* remove default margin */
                                    }

                                    img {
                                        max-width: 100%;
                                        height: auto;
                                    }

                                    table, td, th {
                                        border: 1px solid black;
                                        border-collapse: collapse;
                                    }                               

                                    .label-container {
                                        width: 100%;
                                        height: 97vh; /* Full viewport height minus a small amount to prevent overflow */
                                        margin:2px;
                                        box-sizing: border-box;
                                        display: flex;
                                        flex-direction: column;
                                    }

                                    /* Set exact height percentages for each table section */
                                    .header-table {
                                        height: 15%;
                                        margin-bottom: 0;
                                    }

                                    .info-table {
                                        height: 10%;
                                        margin-bottom: 0;
                                    }

                                    .fabric-table {
                                        height: 8%;
                                        margin-bottom: 0;
                                    }

                                    .specs-table {
                                        height: 17%;
                                        margin-bottom: 0;
                                    }

                                    /* Increase font sizes for better visibility */
                                    .large-text {
                                        font-size: 26px;
                                    }

                                    .medium-text {
                                        font-size: 20px;
                                    }

                                }
                            </style>

                            <div class='label-container'><br/>
                                <table style='width: 100%; border-collapse: collapse; height:25%; '>
                                    <tr>
                                        <td rowspan='3' style='width: 30%; height: 100px; border: 1px solid black;'></td>
                                        <td rowspan='2'
                                            style='width: 15%; border: 1px solid black; padding: 5px; text-align: center; font-weight: bold; font-size: 30px;'>
                                            " + row["Passfail"] + @"
                                        </td>
                                        <td style='width: 10%; border: 1px solid black; padding: 5px; text-align: center; font-size: 16px;'>Roll/Lot
                                        </td>
                                       
                                        <td rowspan='3' colspan='2' style='width: 15%; border: 1px solid black; padding: 1px; text-align: center;'>
                                            <img src='" + ImageURL + @"' alt='QR Code' style='height: 165px; width: 98%;' />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style='border: 1px solid black; padding: 5px; text-align: center; font-size: 28px; font-weight: bold;'>
                                            " + row["Role_No"] + "/" + row["Lot_No"] + @"
                                        </td>
                                      
                                    </tr>
                                    <tr>
                                        <td colspan='2' style='border: 1px solid black; padding: 5px; text-align: center; font-size: 22px; height:60px; font-weight: bold;'>" + row["Style"] + @"</td>
                                    </tr> ");

                if (row["MatType"].ToString() == "F")
                {
                    html.Append(@"  <tr>
                                        <td style='border: 1px solid black; padding: 5px; text-align: center; height: 60px; font-size: 22px; font-weight: bold;'>
                                            " + row["Buyer"] + @"</td>
                                        <td colspan='4' style='border: 1px solid black; padding: 5px; text-align: center; height: 60px; font-size: 22px; font-weight: bold;'>" + row["FABRIC"] + @"
                                        </td>
                                    </tr>  
                                    <tr>
                                        <td colspan='5'  style='border: 1px solid black; padding: 5px; text-align: center; height: 60px; font-size: 22px; font-weight: bold;'>
                                            " + row["Colour"] + " " + row["PrintName"] + @"</td>

                                    </tr> ");
                }
                else if (row["MatType"].ToString() == "A")
                {
                    html.Append(@"  <tr>
                                        <td style='border: 1px solid black; padding: 5px; text-align: center; height: 60px; font-size: 22px; font-weight: bold;'>
                                            " + row["Buyer"] + @"</td>
                                        <td colspan='4' style='border: 1px solid black; padding: 5px; text-align: center; height: 60px; font-size: 22px; font-weight: bold;'>" + row["Accessory"] + @"
                                        </td>
                                    </tr>  
                                    <tr>
                                        <td colspan='5'  style='border: 1px solid black; padding: 5px; text-align: center; height: 60px; font-size: 22px; font-weight: bold;'>
                                            " + row["Colour"] + " " + row["Type"] + " " + row["Sizes"] + @"</td>

                                    </tr> ");
                }

                html.Append(@"</table>

                                <table class='specs-table' style='width: 100%; border-collapse: collapse;'>
                                    <tr>
                                         <td style='border: 1px solid black; padding: 4px; text-align: center; width:10%; font-size: 16px;'></td>
                                        <td style='border: 1px solid black; padding: 4px; text-align: center; width:20%; font-size: 16px;'><b>W </b></td>
                                        <td style='border: 1px solid black; padding: 4px; text-align: center; width:20%; font-size: 16px;'><b>Qty</b></td>
                                        <td style='border: 1px solid black; padding: 4px; text-align: center; width:10%; font-size: 16px;'><b>Gsm</b></td>
                                        <td style='border: 1px solid black; padding: 4px; text-align: center; width:20%; font-size: 16px;'><b>Penalty Points</b></td>
                                        <td style='border: 1px solid black; padding: 4px; text-align: center; width:20%; font-size: 16px;'><b>Total Points</b></td>
                                    </tr>
                                    <tr>
                                        <td style='border: 1px solid black; padding: 8px; text-align: center; font-size: 32px;'><b>GRN</b></td>
                                        <td style='border: 1px solid black; padding: 8px; text-align: center; font-size: 32px;'><b>" + row["RecWidth"] + @"</b></td>
                                        <td style='border: 1px solid black; padding: 8px; text-align: center; font-size: 32px;'><b>" + row["quantity"] + @" " + row["UOM"] + @"</b></td>
                                        <td style='border: 1px solid black; padding: 8px; text-align: center; font-size: 32px;'  rowspan='2' ><b>" + row["Gsm"] + @"</b></td>
                                        <td style='border: 1px solid black; padding: 8px; text-align: center; font-size: 32px;'  rowspan='2' ><b>" + row["PenaltyPoint"] + @"</td>
                                        <td style='border: 1px solid black; padding: 8px; text-align: center; font-size: 32px;'  rowspan='2' ><b>" + row["TotalPoint"] + @"</b></td>
                                    </tr>
                                    <tr>
                                        <td style='border: 1px solid black; padding: 8px; text-align: center; font-size: 32px;'><b>ACT</b></td>
                                        <td style='border: 1px solid black; padding: 8px; text-align: center; font-size: 32px;'><b>" + row["width"] + @"</b></td>
                                        <td style='border: 1px solid black; padding: 8px; text-align: center; font-size: 32px;'><b>" + row["Actlength"] + @" " + row["UOM"] + @"</b></td> 
                                    </tr>
                                </table>

                                <table style='width:100%; border: 1px solid black; border-collapse: collapse; height: 30%;'>
                                    <tr style='height: 10%;'>
                                        <td
                                            style='padding: 0; vertical-align: top; width: 70%; border-bottom:none; font-size: 18px;'>
                                            <div style='border-bottom: 1px solid black; border-right: 1px solid black; padding: 1px; width: fit-content;'>
                                            <b>Defects</b></div></td>
                                        <td style='padding: 0; vertical-align: top; width: 30%;' rowspan='2'> <div style='border-bottom: 1px solid black; border-right: 1px solid black; padding: 1px; width: fit-content;;'><b>Sign</b> </div>
                                        </td>
                                    </tr>
                                    <tr style='height: 40%;'>
                                        <td style=' padding: 8px; text-align: left; font-size:28px; border-top:none;'><b>" +
                                            row["Fabric_Defects"] + @"</b></td>
                                    </tr>
                                    <tr style='height: 25%;'>
                                        <td style='padding: 0; vertical-align: top; font-size: 18px;'>
                                            <div style='border-bottom: 1px solid black; border-right: 1px solid black; padding: 1px; width: fit-content;'>
                                            <b>Remarks</b></div>" +
                                            row["Remark"] + @"</td>
                                         <td style='padding: 0; vertical-align: top; width: 30%;'  >" +
                                            row["EMPL_NAME"] + " " + row["CloseDTTM"] + @"
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        ");
            }
            //< table style = 'width:100%; border-collapse: collapse; height: 30%;' >
              
            //                    < tr style = 'height: 10%;' >

            //                         < td
            //                           style = 'padding: 0; vertical-align: top; width: 70%; border-bottom:none; font-size: 18px;' >
            //                           < div style = 'border-bottom: 1px solid black; border-right: 1px solid black; padding: 1px; width: fit-content;' >

            //                            < b > Defects </ b ></ div ></ td >

            //                        < td style = 'padding: 0; vertical-align: top; width: 30%;' rowspan = '2' > < div style = 'border-bottom: 1px solid black; border-right: 1px solid black; padding: 1px; width: fit-content;;' >< b > Sign </ b > </ div >

            //                               </ td >

            //                           </ tr >

            //                           < tr style = 'height: 40%;' >

            //                                < td style = ' padding: 8px; text-align: left; font-size:28px; border-top:none;' >< b > " +
            //                               row["Fabric_Defects"] + @"</b></td>
            //                   </tr>
            //                   <tr style='height: 25%;'>
            //                       <td style='padding: 0; vertical-align: top; font-size: 18px;'>
            //                           <div style='border-bottom: 1px solid black; border-right: 1px solid black; padding: 1px; width: fit-content;'>
            //                           <b>Remarks</b>" +
            //                               row["Remark"] + @"</div></td>
            //                        <td style='padding: 0; vertical-align: top; width: 30%;'  >" +
            //                               row["EMPL_NAME"] + " " + row["CloseDTTM"] + @"
            //                       </td>
            //                   </tr>
            //               </table>
            return html.ToString();
        }


        private byte[] BitmapToByteArray(Bitmap bitmap)
        {
            using (var stream = new MemoryStream())
            {
                bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                return stream.ToArray();
            }
        }

    }
}