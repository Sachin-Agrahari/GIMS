using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class CuttingReportData
    {

        #region FabricPointMasterDropdown

        public DataTable GetAccessoryFourPointWise(string compCode, string FromDate, string ToDate)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@Action", "GetAccessoryFourPointWise");
                param[1] = new SqlParameter("@compCode", compCode);
                param[2] = new SqlParameter("@FromDate", FromDate);
                param[3] = new SqlParameter("@ToDate", ToDate);
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
        }

        public DataTable GetFabricFourPointWise(string compCode,string FromDate,string ToDate)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@Action", "GetFabricFourPointWise");
                param[1] = new SqlParameter("@compCode", compCode);
                param[2] = new SqlParameter("@FromDate", FromDate);
                param[3] = new SqlParameter("@ToDate", ToDate);
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
        }

        public DataTable GetTypeFourPointWise(string compCode, string Accessory, string Colour, string FromDate, string ToDate)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[6];
                param[0] = new SqlParameter("@Action", "GetTypeFourPointWise");
                param[1] = new SqlParameter("@compCode", compCode);
                param[2] = new SqlParameter("@AccessoryId", Accessory);
                param[3] = new SqlParameter("@ColorId", Colour);
                param[4] = new SqlParameter("@FromDate", FromDate);
                param[5] = new SqlParameter("@ToDate", ToDate);
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
        }

        public DataTable GetSizeFourPointWise(string compCode, string Accessory, string Type, string Colour, string FromDate, string ToDate)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[7];
                param[0] = new SqlParameter("@Action", "GetSizeFourPointWise");
                param[1] = new SqlParameter("@compCode", compCode);
                param[2] = new SqlParameter("@AccessoryId", Accessory);
                param[3] = new SqlParameter("@TypeId", Type);
                param[4] = new SqlParameter("@ColorId", Colour);
                param[5] = new SqlParameter("@FromDate", FromDate);
                param[6] = new SqlParameter("@ToDate", ToDate);
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
        }

        public DataTable GetColorFourPointWise(string Fabric, string Accessory, string MatType, string FromDate, string ToDate)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[6];
                param[0] = new SqlParameter("@Action", "GetColorFourPointWise");
                param[1] = new SqlParameter("@FabricId", Fabric);
                param[2] = new SqlParameter("@AccessoryId", Accessory);
                param[3] = new SqlParameter("@Mattype", MatType);
                param[4] = new SqlParameter("@FromDate", FromDate);
                param[5] = new SqlParameter("@ToDate", ToDate);
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
        }


        public DataTable GetPrintFourPointWise(string Fabric, string Color, string MatType, string FromDate, string ToDate)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[6];
                param[0] = new SqlParameter("@Action", "GetPrintFourPointWise");
                param[1] = new SqlParameter("@FabricId", Fabric);
                param[2] = new SqlParameter("@ColorId", Color);
                param[3] = new SqlParameter("@Mattype", MatType);
                param[4] = new SqlParameter("@FromDate", FromDate);
                param[5] = new SqlParameter("@ToDate", ToDate);
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
        }

        public DataTable GetQualityFourPointWise(string Fabric, string Color, string Print, string MatType, string FromDate, string ToDate)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[7];
                param[0] = new SqlParameter("@Action", "GetQualityFourPointWise");
                param[1] = new SqlParameter("@FabricId", Fabric);
                param[2] = new SqlParameter("@ColorId", Color);
                param[3] = new SqlParameter("@PrintId", Print);
                param[4] = new SqlParameter("@Mattype", MatType);
                param[5] = new SqlParameter("@FromDate", FromDate);
                param[6] = new SqlParameter("@ToDate", ToDate);
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
        }


        #endregion FabricPointMasterDropdown

        #region MasterDetails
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
       

        public DataTable GetColorData(string BuyerID, string StyleID, string KeyNo, string Fabric, string Accessory, string MatType)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[7];
                param[0] = new SqlParameter("@Action", "GetColor");
                param[1] = new SqlParameter("@StyleId", StyleID);
                param[2] = new SqlParameter("@BuyerId", BuyerID);
                param[3] = new SqlParameter("@KeyNo", KeyNo);
                param[4] = new SqlParameter("@FabricId", Fabric);
                param[5] = new SqlParameter("@AccessoryId", Accessory);
                param[6] = new SqlParameter("@Mattype", MatType);
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
        }

      
        public DataTable GetPrintData(string BuyerID, string StyleID, string KeyNo, string Fabric, string Color, string MatType)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[7];
                param[0] = new SqlParameter("@Action", "GetPrint");
                param[1] = new SqlParameter("@StyleId", StyleID);
                param[2] = new SqlParameter("@BuyerId", BuyerID);
                param[3] = new SqlParameter("@KeyNo", KeyNo);
                param[4] = new SqlParameter("@FabricId", Fabric);
                param[5] = new SqlParameter("@ColorId", Color);
                param[6] = new SqlParameter("@Mattype", MatType);
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
        }
        

        public DataTable GetQualityData(string BuyerID, string StyleID, string KeyNo, string Fabric, string Color, string Print, string MatType)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[8];
                param[0] = new SqlParameter("@Action", "GetQuality");
                param[1] = new SqlParameter("@StyleId", StyleID);
                param[2] = new SqlParameter("@BuyerId", BuyerID);
                param[3] = new SqlParameter("@KeyNo", KeyNo);
                param[4] = new SqlParameter("@FabricId", Fabric);
                param[5] = new SqlParameter("@ColorId", Color);
                param[6] = new SqlParameter("@PrintId", Print);
                param[7] = new SqlParameter("@Mattype", MatType);
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
        }
       
        public DataTable GetEligibleStyleForCutPlan(string compCode, string BuyerID, int StyleID)
        {
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@Action", "GetEligibleStyleForCutPlan");
            param[1] = new SqlParameter("@CompCode", compCode);
            param[2] = new SqlParameter("@BuyerID", BuyerID);
            param[3] = new SqlParameter("@StyleID", StyleID);
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param).Tables[0];
            return dt;
        }

        public DataTable GetEligibleBuyersForCutPlan(string compCode, int BuyerId)
        {
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Action", "GetEligibleBuyersForCutPlan");
            param[1] = new SqlParameter("@CompCode", compCode);
            param[2] = new SqlParameter("@BuyerID", BuyerId);
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param).Tables[0];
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
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param).Tables[0];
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
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param).Tables[0];
            return dt;
        }

        public DataTable GetFabricPanelCheckingData(string compCode, string BuyerID, string StyleID, string KeyNo)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[5];
                param[0] = new SqlParameter("@Action", "GetFabricPanelCheckingData");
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

        public DataTable GetEligibleStyleForPanalChecking(string compCode, string BuyerID, int StyleID)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@Action", "GetEligibleStyleForPanalChecking");
                param[1] = new SqlParameter("@CompCode", compCode);
                param[2] = new SqlParameter("@BuyerID", BuyerID);
                param[3] = new SqlParameter("@StyleID", StyleID);
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
        }

        public DataTable GetEligibleKeyNoForPanalChecking(string compCode, string BuyerID, string StyleID, string keyNo)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[5];
                param[0] = new SqlParameter("@Action", "GetEligibleKeyNoForPanalChecking");
                param[1] = new SqlParameter("@CompCode", compCode);
                param[2] = new SqlParameter("@BuyerID", BuyerID);
                param[3] = new SqlParameter("@StyleID", StyleID);
                param[4] = new SqlParameter("@keyNo", keyNo);
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_RptFabricInsWrs", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return dt;
            }
        }


        
        public DataTable GetCheckerName(string Premisse)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@Action", "GetCheckerName");
                param[1] = new SqlParameter("@CompCode", Premisse);
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_AllReportDetails", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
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

        public DataTable GetFabricType(string Fabric, string Color, string StyleID, string Quality, string Print = "0")
        {
            SqlParameter[] param = new SqlParameter[6];
            param[0] = new SqlParameter("@Action", "GetFabricType");
            param[1] = new SqlParameter("@FabricId", Fabric);
            param[2] = new SqlParameter("@ColorId", Color);
            param[3] = new SqlParameter("@StyleID", StyleID);
            param[4] = new SqlParameter("@QualityID", Quality);
            param[5] = new SqlParameter("@PrintId", Print);
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_AllReportDetails", param).Tables[0];
            return dt;
        }

        public DataSet GetFabricAccessoryDataWithMattype(string compCode, string BuyerID, string StyleID, string DocketNo, string MatType)
        {
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] param = new SqlParameter[6];
                param[0] = new SqlParameter("@Action", "GetFabric");
                param[1] = new SqlParameter("@CompCode", compCode);
                param[2] = new SqlParameter("@BuyerID", BuyerID);
                param[3] = new SqlParameter("@StyleID", StyleID);
                param[4] = new SqlParameter("@DocketNo", DocketNo);
                param[5] = new SqlParameter("@Mattype", MatType);
                ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_CuttingPlanMarker", param);
                return ds;
            }
            catch (Exception ex)
            {
                return ds;
            }
        }



        #endregion MasterDetails

        #region CuttingNumbringReport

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
                string Accessory, string Size, string DocketNo, string MarkerNo, string LayerNo, string Description, string FabricType)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[16];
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
                param[14] = new SqlParameter("@Description", Description);
                param[15] = new SqlParameter("@FabricType", FabricType);

                DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_AllReportDetails", param);
                return ds;
            }
            catch (Exception ex)
            {
                return new DataSet();
            }
        }



        #endregion CuttingNumbringReport

        #region Cut Order Summary

        public DataTable GetDescription(string StyleID)
        {
            DataTable dt = new DataTable();
            string Query = $@"SELECT DISTINCT Description FROM Export_Order_Detail WHERE STYLE = '{StyleID}'";
            using (SqlConnection cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                cnn.Open();
                using (SqlCommand cmd = new SqlCommand(Query, cnn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        public DataTable GetFabric(string StyleID, string BuyerID)
        {
            DataTable dt = new DataTable();
            string Query = $@" SELECT F.FABRIC AS DataText,F.ID AS DataValue FROM                               
                                bale_detail BD               
                                Inner JOIN grn_Fab GAC ON GAC.Grn_no = BD.grn_no AND BD.StyleId = GAC.Style AND BD.Colour = GAC.Colour                              
                                LEFT JOIN Fabric F ON F.ID = BD.Fabric                              
                                 WHERE BD.Mattype ='F' and GAC.Buyer = '{BuyerID}' AND BD.StyleId = '{StyleID}'                                
                                 group by  F.FABRIC, F.ID                              
                                 order by  F.FABRIC ";
            using (SqlConnection cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                cnn.Open();
                using (SqlCommand cmd = new SqlCommand(Query, cnn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        public DataTable BindCutOrder(string BuyerID, string StyleID, string Description, string Fabric, string Color, string Print,
            string QualityID, string KeyNo, string MType, string AccessoryID, string AccType, string Size)
        {
            DataTable dt = new DataTable();
            string Query = $@"SELECT 
                        TC.CloseDTTM AS [Date],
                        TCS.Size as Size,
                        TC.LayerNo as LayerNo,
                        COUNT(*) AS [Count NO]
                    FROM Tbl_CutPlanRatio TC
                    INNER JOIN Tbl_FabricRolls_Sobar TCS 
                        ON TCS.MarkerNo = TC.HeadID
                        AND TCS.LayerPlanNo = TC.LayerNo
                        AND TCS.PlanNo = TC.Ch_Ord_No
                       WHERE TC.StyleID = '{StyleID}'
                          AND TC.BuyerID = '{BuyerID}'
                          AND TC.[Description] = '{Description}'
                        AND TC.keyNo = '{KeyNo}'";

            if (MType == "F")
            {
                Query += $@"
                            AND TC.FabricID = '{Fabric}'
                            AND TC.ColourID = '{Color}'
                            AND TC.PrintID = '{Print}'
                            AND TC.QualityID = '{QualityID}'";
            }

            if (MType == "A")
            {
                Query += $@"AND TC.AccessoryID = '{AccessoryID}'
                                    AND TC.AccTypeID = '{AccType}'
                                    AND AND TC.SizeID = '{Size}'
                                    AND TC.ColourID = '{Color}'";
            }

            Query += @" GROUP BY TC.CloseDTTM, TCS.Size, TC.LayerNo, TCS.SrNo
                    ORDER BY TCS.SrNo ASC;
                    ";
            using (SqlConnection cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                cnn.Open();
                using (SqlCommand cmd = new SqlCommand(Query, cnn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        #endregion Cut Order Summary

        #region After WashChecking Report


        public DataTable AfterWashCheckingReportData(string Premises, string MachineNo, string Dates)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@Action", "AfterWashCheckingReport");
                param[1] = new SqlParameter("@Premises", Premises);
                param[2] = new SqlParameter("@Machine", MachineNo);
                param[3] = new SqlParameter("@Dates", Dates);
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_AllReportDetails", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }


        #endregion After WashChecking Report

        #region Sobar No Record Report


        public DataTable BindSobarNoReport(string BuyerID, string StyleID, string Description, string Fabric, string Color, string Print,
            string QualityID, string KeyNo, string MType, string AccessoryID, string AccType, string Size)
        {
            DataTable dt = new DataTable();

            string Query = $@"
                        SELECT  
                            CAST(TF.DTTM AS  DATE) AS [Date],
                            TCS.Size + '-' + TCS.Bundle  AS [Bundle],
                            CAST(TCS.LayerPlanNo AS VARCHAR(10)) + '-' + CAST(TCS.MarkerNo AS VARCHAR(10)) AS [Cut No],
                            TCS.Size, TCS.Role_No, TCS.Lot_No, MIN(TCS.SobarNo) AS [SobarStarts], 
                            MAX(TCS.SobarNo) AS [SobarEnds], COUNT(TCS.SobarNo) AS [NoOfPcs]
                        FROM Tbl_CutPlanRatio TC
                        INNER JOIN Tbl_FabricRolls TF ON TC.Ch_Ord_No = TF.PlanNo AND TC.HeadID = TF.MarkerNo AND TC.LayerNo = TF.LayerPlanNo
                        INNER JOIN Tbl_FabricRolls_Sobar TCS 
                            ON TF.bale_id = TCS.bale_id AND TCS.MarkerNo = TF.MarkerNo AND TCS.LayerPlanNo = TF.LayerPlanNo  AND TCS.PlanNo = TF.PlanNo
                        WHERE 
                            TC.StyleID = '{StyleID}' AND TC.BuyerID = '{BuyerID}' AND TC.[Description] = '{Description}' 
                            AND TC.KeyNo = '{KeyNo}'";

            if (MType == "F")
            {
                Query += $@" AND TC.FabricID = '{Fabric}' AND TC.ColourID = '{Color}' AND TC.PrintID = '{Print}'
                                         AND TC.QualityID = '{QualityID}'";
            }

            if (MType == "A")
            {
                Query += $@"AND TC.AccessoryID = '{AccessoryID}' AND TC.AccTypeID = '{AccType}' AND TC.SizeID = '{Size}' 
                                        AND TC.ColourID = '{Color}'";
            }

            Query += @"
                        GROUP BY CAST(TF.DTTM AS date ), TCS.LayerPlanNo, TCS.MarkerNo,  TCS.Size, 
                                    TCS.Role_No, TCS.Lot_No, TCS.SrNo,TCS.Bundle 
                            ORDER BY CAST(TF.DTTM AS date) ASC";

            using (SqlConnection cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                cnn.Open();
                using (SqlCommand cmd = new SqlCommand(Query, cnn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }
        #endregion


        #region Fabric Checker Wise Performance

        public DataTable FabricCheckerWisePerformanceRPT(string EmpCode, string FromDate, string ToDate, string CompCode)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[5];
                param[0] = new SqlParameter("@Action", "FabricCheckerWisePerformanceRPT");
                param[1] = new SqlParameter("@EmpCode", EmpCode);
                param[2] = new SqlParameter("@FromDate", FromDate);
                param[3] = new SqlParameter("@ToDate", ToDate);
                param[4] = new SqlParameter("@CompCode", CompCode);
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_AllReportDetails", param).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
        }

        #endregion Fabric Checker Wise Performance


        #region Fabric Wise Supplier Defect

        public DataTable FabricWiseSupplier(
                     string Fabric, string Color, string Print,
                     string QualityID, string MType, string AccessoryID, string AccType, string Size, string FromDate, string ToDate)
        {
            DataTable dt = new DataTable();
            string query = "";
            if (MType == "A")
            {
                query = $@"
                       
                            SELECT  
                                   PT.Alias AS Vendor,
                                   GA.Vendor AS VendorID,
                                   GA.Grn_no,
                                   GA.Accessory,
                                   GA.[Type],
                                   GA.Size,
                                   GA.Colour,
                                   SUM(GA.Recvd_qty) AS Recvd_qty
                            INTO #Grn
                            FROM grn_acc GA
                            INNER JOIN PTY_MT PT ON PT.Id = GA.Vendor
                            WHERE ISNULL(GA.status,'') IN ('','Fresh','Cash')
                              AND Colour = '{Color}'
                              AND Accessory = '{AccessoryID}'
                              AND GA.[Type] = '{AccType}'
                              AND Size = '{Size}'";
                        if (!string.IsNullOrEmpty(FromDate) && !string.IsNullOrEmpty(ToDate))
                        {
                            query += $" AND Grn_dt BETWEEN '{FromDate}' AND '{ToDate}'";
                        }

                        query += @"     SELECT   
                                       GA.Accessory,
									   GA.[Type],
                                       GA.VendorID AS Vendor,
                                       GA.Vendor AS Supplier,
                                       ISNULL(FP.DefectName, DP.Fabric_Point_Name) AS DefectName,
                                       SUM(FP.Defect_Point) AS Defect_Point,
                                       SUM(BD.TotalPoint) AS PenaltiyPoints,
                                       SUM(FP.Defect_Id) AS [Defect Count]
                                INTO #TEMPDATA
                                FROM #Grn GA
                                LEFT JOIN bale_detail BD 
                                       ON BD.GRN_No = GA.Grn_no 
                                      AND BD.AccessoryId = GA.Accessory 
                                      AND BD.TypeId = GA.[Type]
                                      AND BD.SizeId = GA.Size 
                                      AND BD.Colour = GA.Colour
                                LEFT JOIN ol_Fabric_Four_Point FP 
                                       ON BD.grn_no = FP.GRN_No 
                                      AND BD.bale_id = FP.Bale_id
                                LEFT JOIN ol_Fabric_Defect_Points DP 
                                       ON FP.Defect_Point = DP.Fabric_Point_No
                                LEFT JOIN ACCESSORY A ON GA.Accessory  = A.Id
                                LEFT JOIN [TYPE] T ON GA.[Type]  = T.Id
                                LEFT JOIN SIZE1 S ON GA.Size = S.Id
                                GROUP BY A.ACCESSORY, T.[TYPE], GA.VendorID, GA.Vendor, 
                                         ISNULL(FP.DefectName, DP.Fabric_Point_Name)


                                    DECLARE @cols NVARCHAR(MAX), 
                                            @sumCols NVARCHAR(MAX),
                                            @sql NVARCHAR(MAX);

                                    SELECT @cols = STRING_AGG(QUOTENAME(DefectName), ',')
                                    FROM (SELECT DISTINCT DefectName FROM #TEMPDATA) A;


                                    SELECT @sumCols = STRING_AGG('SUM(' + QUOTENAME(DefectName) 
                                                            + ') AS ' + QUOTENAME(DefectName), ', ')
                                    FROM (SELECT DISTINCT DefectName FROM #TEMPDATA) A;


                                    SET @sql = '

                                    IF OBJECT_ID(''tempdb..#TempPivotData'') IS NOT NULL DROP TABLE #TempPivotData;

                                    SELECT 
                                        Recvd_qty,
                                        Accessory,
                                        [Type],
                                        Supplier,
                                        PenaltiyPoints,
                                        ' + @cols + '
                                    INTO #TempPivotData
                                    FROM
                                    (
                                         SELECT  
                                            SUM(GA.Recvd_qty) AS Recvd_qty,
                                            TD.Accessory,
                                            TD.[Type],
                                            TD.Supplier,
                                            TD.DefectName,
                                            SUM([Defect Count]) AS DefectCount,
                                            SUM(PenaltiyPoints) AS PenaltiyPoints
                                        FROM #Grn GA
                                        LEFT JOIN #TEMPDATA TD ON GA.VendorID = TD.Vendor
                                        GROUP BY TD.Accessory, TD.[Type], TD.Supplier, TD.DefectName

                                    ) X
                                    PIVOT
                                    (
                                        SUM(DefectCount)
                                        FOR DefectName IN (' + @cols + ')
                                    ) P;

                                    --Final Report

                                    SELECT 
                                        Accessory Fabric,
                                        [Type] Quality,
                                         Supplier,
                                         Recvd_qty,
                                         SUM(PenaltiyPoints) AS PenaltiyPoints,
                                         ' + @sumCols + '
                                    FROM #TempPivotData
                                    GROUP BY Recvd_qty,Accessory, [Type], Supplier;

                                    ';

                                    EXEC(@sql)";
            }
            else {
                query = $@"
                            SELECT  
                                   PT.Alias AS Vendor,
                                   GF.Vendor AS VendorID,
                                   GF.Grn_no,
                                   GF.Fabric,
                                   GF.[Print],
                                   GF.Quality,
                                   GF.Colour,
                                   SUM(GF.Recvd_qty) AS Recvd_qty
                            INTO #Grn
                            FROM grn_fab GF
                            INNER JOIN PTY_MT PT ON PT.Id = GF.Vendor
                            WHERE ISNULL(GF.status,'') IN ('','Fresh','Cash')
                              AND Colour = '{Color}'
                              AND Fabric = '{Fabric}'
                              AND [Print] = '{Print}'
                              AND Quality = '{QualityID}'";
                            if (!string.IsNullOrEmpty(FromDate) && !string.IsNullOrEmpty(ToDate))
                            {
                                query += $" AND Grn_dt BETWEEN '{FromDate}' AND '{ToDate}'";
                            }

                query += @"  GROUP BY PT.Alias, GF.Vendor, Grn_no, Fabric, [Print], Quality, Colour


                               SELECT   
                                       F.Fabric,
                                       F.id FabricID,
									   Q.Id QualityID,
                                       Q.QUALITY AS Quality,
                                       GA.VendorID AS Vendor,
                                       GA.Vendor AS Supplier,
                                       ISNULL(FP.DefectName, DP.Fabric_Point_Name) AS DefectName,
                                       SUM(FP.Defect_Point) AS Defect_Point,
                                       SUM(BD.TotalPoint) AS PenaltiyPoints,
                                       SUM(FP.Defect_Id) AS [Defect Count]
                                INTO #TEMPDATA
                                FROM #Grn GA
                                    LEFT JOIN bale_detail BD 
                                           ON BD.GRN_No = GA.Grn_no 
                                          AND BD.Fabric = GA.Fabric 
                                          AND BD.[Print] = GA.[Print]
                                          AND BD.Quality = GA.Quality 
                                          AND BD.Colour = GA.Colour
                                    LEFT JOIN ol_Fabric_Four_Point FP 
                                           ON BD.grn_no = FP.GRN_No 
                                          AND BD.bale_id = FP.Bale_id
                                    LEFT JOIN ol_Fabric_Defect_Points DP 
                                           ON FP.Defect_Point = DP.Fabric_Point_No
                                    LEFT JOIN FABRIC F ON GA.Fabric = F.Id
                                    LEFT JOIN [PRINT] P ON GA.[Print] = P.Id
                                    LEFT JOIN QUALITY Q ON GA.Quality = Q.Id
                                GROUP BY F.FABRIC, Q.QUALITY, GA.VendorID, GA.Vendor, 
                                         ISNULL(FP.DefectName, DP.Fabric_Point_Name),F.id,Q.Id


                                    DECLARE @cols NVARCHAR(MAX), 
                                            @sumCols NVARCHAR(MAX),
                                            @sql NVARCHAR(MAX);

                                    SELECT @cols = STRING_AGG(QUOTENAME(DefectName), ',')
                                    FROM (SELECT DISTINCT DefectName FROM #TEMPDATA) A;


                                    SELECT @sumCols = STRING_AGG('SUM(' + QUOTENAME(DefectName) 
                                                            + ') AS ' + QUOTENAME(DefectName), ', ')
                                    FROM (SELECT DISTINCT DefectName FROM #TEMPDATA) A;


                                    SET @sql = '

                                    IF OBJECT_ID(''tempdb..#TempPivotData'') IS NOT NULL DROP TABLE #TempPivotData;

                                    SELECT 
                                        Recvd_qty,
                                        Fabric,
                                        Quality,
                                        Supplier,
                                        PenaltiyPoints,
                                        ' + @cols + '
                                    INTO #TempPivotData
                                    FROM
                                    (
                                         SELECT  
                                            SUM(GA.Recvd_qty) AS Recvd_qty,
                                            TD.Fabric,
                                            TD.Quality,
                                            TD.Supplier,
                                            TD.DefectName,
                                            SUM([Defect Count]) AS DefectCount,
                                            SUM(PenaltiyPoints) AS PenaltiyPoints
                                        FROM #Grn GA
                                        LEFT JOIN #TEMPDATA TD ON GA.VendorID = TD.Vendor AND TD.QualityID = GA.Quality AND TD.FabricID = GA.Fabric
                                        GROUP BY TD.Fabric, TD.Quality, TD.Supplier, TD.DefectName

                                    ) X
                                    PIVOT
                                    (
                                        SUM(DefectCount)
                                        FOR DefectName IN (' + @cols + ')
                                    ) P;

                                    --Final Report

                                    SELECT 
                                         Fabric,
                                         Quality,
                                         Supplier,
                                         Recvd_qty,
                                         SUM(PenaltiyPoints) AS PenaltiyPoints,
                                         ' + @sumCols + '
                                    FROM #TempPivotData
                                    GROUP BY Recvd_qty,Fabric, Quality, Supplier;

                                    ';

                                    EXEC(@sql)";
             
            }
            

            using (SqlConnection cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                cnn.Open();
                using (SqlCommand cmd = new SqlCommand(query, cnn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }
        #endregion

        #region Supplier Mill Wise Defect
        public DataTable BindSupplierMillWiseVendor(string FromDate,string ToDate,string compCode)
        {
            DataTable dt = new DataTable();
            string Query = $@"
                       SELECT  PT.[NAME] AS VendoName , PT.id AS VendorID  
					      FROM  bale_detail BD  
									 LEFT JOIN grn_fab  GF ON GF.Grn_no = BD.grn_no
										AND GF.Fabric = BD.Fabric AND GF.Colour = BD.Colour 
										AND GF.[Print] = BD.[Print] AND GF.quality = BD.quality
									 INNER JOIN PTY_MT PT ON PT.Id = GF.Vendor
					      WHERE 1=1 AND GF.CompCode = '{compCode}'";

            if (FromDate != "" && ToDate != "")
            {
                Query += $@" AND GF.Grn_dt  BETWEEN '{FromDate}' AND '{ToDate}'";
            }

            Query += $@"GROUP BY PT.[NAME],PT.id 
					 ORDER BY PT.[NAME]";

            using (SqlConnection cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                cnn.Open();
                using (SqlCommand cmd = new SqlCommand(Query, cnn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }


        public DataTable BinDSuppliterMillWiseReport(string Vendor, string ToDate, string FromDate,string compCode)
        {
            DataTable dt = new DataTable();

            string Query = $@"
                      SELECT 
                         F.FABRIC, Q.QUALITY,
                         P.[Print], C.[NAME] AS Colour,
                         SUM(BD.quantity) AS TotalQty,
                         PT.[NAME] AS VendorName,
                         Sum(case when BD.Passfail ='Pass' then BD.quantity else 0 end) Pass,
                         Sum(case when BD.Passfail ='fail' then BD.quantity else 0 end) fail,
                         Sum(case when BD.Passfail ='Reject' then BD.quantity else 0 end) Reject
                     FROM grn_fab  GF
					     LEFT JOIN bale_detail BD  ON GF.Grn_no = BD.grn_no
						 LEFT JOIN FABRIC F ON BD.Fabric = F.id  
						 LEFT JOIN QUALITY Q ON BD.quality = Q.Id
						 LEFT JOIN [PRINT] P ON BD.[Print] = P.id
						 LEFT JOIN PTY_MT PT ON PT.Id = GF.Vendor
						 LEFT JOIN COLOUR C ON BD.Colour = C.id  
                    WHERE 1=1 AND GF.CompCode = '{compCode}'";
            if (!string.IsNullOrEmpty(Vendor))
            {
                Query += $" AND GF.Vendor = '{Vendor}'";
            }
            if (!string.IsNullOrEmpty(FromDate) && !string.IsNullOrEmpty(ToDate))
            {
                Query += $@" AND GF.Grn_dt BETWEEN '{FromDate}' AND '{ToDate}'";
            }

            Query += $@" GROUP BY F.FABRIC, Q.QUALITY, P.[Print], C.[NAME],PT.[NAME] ORDER BY PT.[NAME], F.FABRIC";

            using (SqlConnection cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                cnn.Open();
                using (SqlCommand cmd = new SqlCommand(Query, cnn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        #endregion

        #region Spreading And Cutting Report

        public DataSet GetSpreadingData(
                string CompCode, string StyleID, string KeyNo, string Color,
                string Type, string Fabric, string Print, string Quality,
                string Accessory, string Size, string DocketNo, string MarkerNo, string LayerNo, string Description, string FabricType)
        {
            try
            {
                SqlParameter[] param = new SqlParameter[16];
                param[0] = new SqlParameter("@Action", "GetSpreadingData");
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
                param[14] = new SqlParameter("@Description", Description);
                param[15] = new SqlParameter("@FabricType", FabricType);

                DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Proc_AllReportDetails", param);
                return ds;
            }
            catch (Exception ex)
            {
                return new DataSet();
            }
        }

        #endregion Spreading And Cutting Report

        #region Defect wise Finshing Report

        public DataTable BindDefectWiseFinshing(string BuyerID, string StyleID, string Description, string Fabric, string Color,
            string Print, string QualityID, string KeyNo, string MType, string AccessoryID, string AccType, string Size)
        {
            DataTable dt = new DataTable();

            string Query = $@"WITH SlotCalc AS (
                    SELECT
                        s.TimeSlot,
                        s.Qty,
                        s.Reason,
                        p.PremisesTime,
                        TRY_CONVERT(time, LEFT(s.TimeSlot, CHARINDEX('-', s.TimeSlot + '-') - 1)) AS SlotStartTime
                    FROM 
                        OL_StitchEntry s
                    INNER JOIN 
                        PREMISES p ON s.CompCode = p.CompCode
                      
                    WHERE 
                       s.PrintID = '{Print}'
                        AND s.Style = '{StyleID}'
                        AND s.ColourID = '{Color}'
                        AND s.Key_Number = '{KeyNo}'
                        AND s.Descr = '{Description}'
                )
                , HourMap AS (
                    SELECT
                        TimeSlot,
                        Qty,
                        Reason,
                        PremisesTime,
                        SlotStartTime,
                       -- Fabric_Point_Name,
                        DATEDIFF(MINUTE, PremisesTime, SlotStartTime) / 60 + 1 AS HourNumber
                    FROM 
                        SlotCalc
                )
                SELECT
                    HourNumber,
                    Reason,
                   -- Fabric_Point_Name,
                    SUM(ISNULL(Qty, 0)) AS TotalOutput,
                    SUM(CASE WHEN Reason IS NOT NULL AND LTRIM(RTRIM(Reason)) <> '' THEN 1 ELSE 0 END) AS TotalDefects,
                    CASE 
                        WHEN SUM(ISNULL(Qty, 0)) = 0 THEN 0
                        ELSE ROUND(
                            (CAST(SUM(CASE WHEN Reason IS NOT NULL AND LTRIM(RTRIM(Reason)) <> '' THEN 1 ELSE 0 END) AS FLOAT) * 100.0)
                            / SUM(ISNULL(Qty, 0)), 2)
                    END AS DHU_Percentage
                FROM 
                    HourMap
                GROUP BY 
                    HourNumber,Reason--,Fabric_Point_Name
                ORDER BY 
                    HourNumber;
                ";
            using (SqlConnection cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                cnn.Open();
                using (SqlCommand cmd = new SqlCommand(Query, cnn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        #endregion

        #region Fabric Endbit Wise Report
        public DataTable BindEndbitFabricWise(string BuyerID, string StyleID, string Description, string Fabric, string ColorID,
            string Print, string QualityID, string KeyNo, string MType, string AccessoryID, string AccType, string Size)
        {
            DataTable dt = new DataTable();
            string Query = $@"SELECT 
                                TFP.FabricUsed AS [Balance],    
                                TFP.SobarNo,
                                TF.Role_No,
                                TFP.Size,
                                P.partDesc AS [Part Name],   
                                TF.Quantity EndBit,
                                TF.Lot_No,
                                CAST(TF.LayerPlanNo AS VARCHAR(10)) + '-' + CAST(TF.MarkerNo AS VARCHAR(10)) AS [Cut No]
                             FROM Tbl_FabricRolls TF
                             LEFT JOIN Tbl_FabricRolls_PartChange TFP ON TF.Style = TFP.StyleId 
									AND TF.FabricID = TFP.FabricID AND TF.ColourID = TFP.ColourID AND TF.PrintID = TFP.PrintID AND TF.QualityID = TFP.QualityID
									AND TF.bale_id = TFP.bale_id AND TF.Role_No = TFP.Role_No
                            LEFT JOIN part P ON P.id = TFP.PartID
                            WHERE TF.KeyNumber = '{KeyNo}'
                                  AND TF.ColourID = '{ColorID}'
                                  AND TF.Style = '{StyleID}'
                            ";
            if (MType == "F")
            {
                Query += $@"
                            AND TF.FabricID = '{Fabric}'
                            AND TF.PrintID = '{Print}' ";
            }
            else if (MType == "A")
            {
                Query += $@"
                           AND TF.AccessoryId = '{AccessoryID}'
                           AND TF.TypeID = '{AccType}'
                           AND TF.SizeId = '{Size}'";
            }

            Query += $@"GROUP BY TFP.FabricUsed,
                                TFP.SobarNo,
                                TF.Role_No,
                                TFP.Size,
                                P.partDesc,   
                                TF.Quantity,
                                TF.Lot_No,TF.LayerPlanNo,TF.MarkerNo
						    ORDER BY TF.LayerPlanNo,TF.MarkerNo";

            using (SqlConnection cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                cnn.Open();
                using (SqlCommand cmd = new SqlCommand(Query, cnn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }
        #endregion Fabric Endbit Wise Report


        #region Fabric Relaxation Report

        public DataTable GetFabricRelaxationData(string BuyerID, string StyleID, string Description, string Fabric, string Color,
            string Print, string QualityID, string KeyNo, string MType, string AccessoryID, string AccType, string Size)
        {
            DataTable dt = new DataTable();
            string Query = $@"
                        SELECT Role_No, DTTM AS [Date], In_Date, In_Time, In_Relaxation,
                               Due_Date, Due_Time, Exit_Date, Exit_Time
                        FROM Tbl_FabricRolls_Issue
                        WHERE KeyNumber = '{KeyNo}'
                          AND ColourID = '{Color}'
                          AND Style = '{StyleID}'";

            if (MType == "F")
            {
                Query += $" AND FabricID = '{Fabric}' AND PrintID = '{Print}'";
            }
            else if (MType == "A")
            {
                Query += $" AND AccessoryId = '{AccessoryID}' AND TypeID = '{AccType}' AND SizeId = '{Size}'";
            }
            Query += "ORDER BY TRY_CAST(Role_No AS INT ) ASC";

            using (SqlConnection cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(Query, cnn))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        #endregion Fabric Relaxation Report

    }
}
