using EntityClass;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace DataAccess
{
    public class ProductionDashboard_Data
    { 
        RichaERPDataContext rep = new RichaERPDataContext();

        public List<ProductionDashboard> GetProdDashboard(string compcode, DateTime Date)
        {
            string str = " sp_Lost_Summary '" + Date.ToString("dd-MMM-yyyy") + "',0 ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            List<ProductionDashboard> _ProductionDashboardList = new List<ProductionDashboard>();
            ProductionDashboard _ProductionDashboard = new ProductionDashboard();

            _ProductionDashboard.CompCode = "";
            foreach (DataRow dr in dt.Rows)
            {
                if (dr["Description"].ToString() == "Qty Produced")
                    _ProductionDashboard.ProdQty = CommonModule.ConvertStringToInt(dr["Total"].ToString());

                if (dr["Description"].ToString() == "Production eff % achieved on above target")
                    _ProductionDashboard.Eff = CommonModule.ConvertStringToFloat(dr["Total"].ToString());
            }
            _ProductionDashboardList.Add(_ProductionDashboard);
            return _ProductionDashboardList;
        }
        public ProductionDashboard GetProductionDashboard(DateTime Date, string CompCode)
        {
            string str = " Sp_Prod_Dashboard '" + Date.ToString("dd-MMM-yyyy") + "','" + CompCode + "' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
            ProductionDashboard _ProductionDashboard = new ProductionDashboard();
            foreach (DataRow dr in dt.Rows)
            {
                _ProductionDashboard = new ProductionDashboard();
                _ProductionDashboard.ProdQty = CommonModule.ConvertStringToInt(dr["GroupProd"].ToString());
                _ProductionDashboard.PlanQty  = CommonModule.ConvertStringToInt(dr["GroupPlan"].ToString());
                _ProductionDashboard.ProdQty_per = CommonModule.ConvertStringToInt(dr["GroupPer"].ToString());
                _ProductionDashboard.UnitProdQty = CommonModule.ConvertStringToInt(dr["UnitProd"].ToString());
                _ProductionDashboard.UnitPlanQty = CommonModule.ConvertStringToInt(dr["UnitPlan"].ToString());
                _ProductionDashboard.UnitProdQty_Per = CommonModule.ConvertStringToInt(dr["UnitPer"].ToString());
                _ProductionDashboard.Eff = CommonModule.ConvertStringToInt(dr["GroupEff"].ToString());
                _ProductionDashboard.Eff_Per = CommonModule.ConvertStringToInt(dr["GroupEff_Per"].ToString());
                _ProductionDashboard.UnitEff = CommonModule.ConvertStringToInt(dr["UnitEff"].ToString());
                _ProductionDashboard.UnitEff_Per = CommonModule.ConvertStringToInt(dr["UnitEff_Per"].ToString());
                _ProductionDashboard.DHU = CommonModule.ConvertStringToFloat(dr["GroupDHU"].ToString());
                _ProductionDashboard.UnitDHU = CommonModule.ConvertStringToFloat(dr["Unit_DHU"].ToString());
                _ProductionDashboard.UnitCurrentTimeSlot = dr["TimeSlot"].ToString();
                _ProductionDashboard.Today = CommonModule.ConvertStringToInt(dr["Today"].ToString());
                _ProductionDashboard.Group_ProdVar = CommonModule.ConvertStringToFloat(dr["Group_ProdVar"].ToString());
                _ProductionDashboard.Unit_ProdVar = CommonModule.ConvertStringToFloat(dr["Unit_ProdVar"].ToString());
            } 
            return _ProductionDashboard;
        }

        public int GetGroupProduction(DateTime FromDate, DateTime ToDate, string CompCode)
        {
            int TotalProdQty = 0;
            var ProdQty = (from Prod in rep.OL_ProductionTrackers.Where(x => (x.ProdDate >= FromDate && x.ProdDate <= ToDate && (CompCode == "" || x.CompCode == CompCode)))
                           join Pr in rep.PREMISEs.Where(x => (x.StitchActive == 0 || x.StitchActive == null)) on Prod.CompCode equals Pr.CompCode
                           select Prod).Sum(x => x.Qty);

            var StitchQty = (from Prod in rep.OL_StitchEntries.Where(x => (x.ProdDate >= FromDate && x.ProdDate <= ToDate && (CompCode == "" || x.CompCode == CompCode)))
                             join Pr in rep.PREMISEs.Where(x => x.StitchActive == 1) on Prod.CompCode equals Pr.CompCode
                             select Prod).Sum(x => x.Pass);

            TotalProdQty = (int)(ProdQty == null ? 0 : ProdQty) + (int)(StitchQty == null ? 0 : StitchQty);

            return TotalProdQty;
        }

        #region Cart Data

        public List<CPendingChallan> GetPendingChallan(string currentIpAddress, string loginName, string currentUser)
        {
            List<CPendingChallan> details = new List<CPendingChallan>();
            string query = "Ol_SPGetCartIssueDetail @User";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@User", currentUser)
            };

            DataTable dt = SqlHelper.ExecuteDataset(
                ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                CommandType.Text,
                query,
                parameters
            ).Tables[0];

            foreach (DataRow row in dt.Rows)
            {
                CPendingChallan item = new CPendingChallan
                {
                    Item = row["Item"].ToString(),
                    Qty = row["QTY_ISSUE"].ToString(),
                    FabricID = row["FabricID"].ToString(),
                    PRINTID = row["PrintID"].ToString(),
                    COLOURID = row["ColourId"].ToString(),
                    QualityID = row["QualityId"].ToString(),
                    Process = row["Process"].ToString()
                };
                details.Add(item);
            }
            return details;
        }

        public int DeleteCartItem(string Fabric, string PrintId, string ColourId, string QualityId, string Process,string IP)
        {
            int Ret = 0;
            try
            {
                string str = "Delete from CartIssuef where Fabric=" + Fabric + " and [Print]=" + PrintId + " and Colour=" + ColourId + " and Quality=" + QualityId + " and Process='" + Process + "' and compname='" + IP + "'";
                Ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                return Ret;
            }
            catch(Exception ex)
            {
                return 0;
            }
        }

        public int ManageCartRequestData(string Process,string IP)
        {
            int ret = 0;
           
            try
            {
                SqlParameter[] paramsToStore = new SqlParameter[26];
                paramsToStore[0] = new SqlParameter("@Key_number", SqlDbType.NVarChar);
                paramsToStore[0].Value = 0;
                paramsToStore[1] = new SqlParameter("@Style", SqlDbType.NVarChar);
                paramsToStore[1].Value = 0;
                paramsToStore[2] = new SqlParameter("@MatId", SqlDbType.VarChar);
                paramsToStore[2].Value = 0;
                paramsToStore[3] = new SqlParameter("@Print", SqlDbType.VarChar);
                paramsToStore[3].Value = 0;
                paramsToStore[4] = new SqlParameter("@Colour", SqlDbType.VarChar);
                paramsToStore[4].Value = 0;
                paramsToStore[5] = new SqlParameter("@Quality", SqlDbType.VarChar);
                paramsToStore[5].Value = 0;
                paramsToStore[6] = new SqlParameter("@Rack", SqlDbType.VarChar);
                paramsToStore[6].Value = 0;
                paramsToStore[7] = new SqlParameter("@Bin", SqlDbType.VarChar);
                paramsToStore[7].Value = 0;
                paramsToStore[8] = new SqlParameter("@Width", SqlDbType.VarChar);
                paramsToStore[8].Value = 0;
                paramsToStore[9] = new SqlParameter("@Party", SqlDbType.VarChar);
                paramsToStore[9].Value = 0;
                paramsToStore[10] = new SqlParameter("@ReQNos", SqlDbType.VarChar);
                paramsToStore[10].Value = 0;
                paramsToStore[11] = new SqlParameter("@ChallanQty", SqlDbType.Int);
                paramsToStore[11].Value = 0;
                paramsToStore[12] = new SqlParameter("@Mattype", SqlDbType.VarChar);
                paramsToStore[12].Value = "F";
                paramsToStore[13] = new SqlParameter("@Compcode", SqlDbType.VarChar);
                paramsToStore[13].Value = "RCMAN403";// row.CompId;
                paramsToStore[14] = new SqlParameter("@Process", SqlDbType.VarChar);
                paramsToStore[14].Value = Process;
                paramsToStore[15] = new SqlParameter("@company", SqlDbType.VarChar);
                paramsToStore[15].Value = 0;
                paramsToStore[16] = new SqlParameter("@factory", SqlDbType.VarChar);
                paramsToStore[16].Value = 0;
                paramsToStore[17] = new SqlParameter("@username", SqlDbType.NVarChar);
                paramsToStore[17].Value = 0;
                paramsToStore[18] = new SqlParameter("@compname", SqlDbType.NVarChar);
                paramsToStore[18].Value = IP;
                paramsToStore[19] = new SqlParameter("@TypeId", SqlDbType.NVarChar);
                paramsToStore[19].Value = "0";
                paramsToStore[20] = new SqlParameter("@SizeId", SqlDbType.NVarChar);
                paramsToStore[20].Value = "0";
                paramsToStore[21] = new SqlParameter("@UOM", SqlDbType.NVarChar);
                paramsToStore[21].Value = 0;
                paramsToStore[22] = new SqlParameter("@Import", SqlDbType.NVarChar);
                paramsToStore[22].Value = 0;
                paramsToStore[23] = new SqlParameter("@Coureir", SqlDbType.NVarChar);
                paramsToStore[23].Value = 0;
                paramsToStore[24] = new SqlParameter("@Remark", SqlDbType.NVarChar);
                paramsToStore[24].Value = 0;
                paramsToStore[25] = new SqlParameter("@Cart", SqlDbType.Int);
                paramsToStore[25].Value = 1;
                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "InterTranferWithOutReq_no", paramsToStore);
            }
            catch(Exception ex)
            {
            }
            return ret;
        }

        #endregion Cart Data

         public DataTable BindDashboardOtherCatalogData(string FabricID, string Premises, string buyer, string colourName, string printName,
                                                            string QualityName, string Process, string Status)
         {
            string Query =  $@"Proc_Get_Fabric_Stock_Report_Other @FabricID = '{FabricID}', @Premises = '{Premises}', @Buyer = '{buyer}',
                              @ColourName = '{colourName}', @PrintName = '{printName}', @QualityName = '{QualityName}', @Process = '{Process}',
                              @shippedStatus = {Status} ;";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Query );
            DataTable dt = new DataTable();
            if(ds!=null && ds.Tables.Count>0)
            {
                dt = ds.Tables[0];
            }
            return dt;
         }
    }
}
