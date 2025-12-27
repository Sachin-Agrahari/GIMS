using CommonLogic;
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
using static EntityClass.En_IE;

namespace DataAccess
{
    public class IE
    {
        string connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();

        public bool CheckManpowerExists(string compcode, string Date, string Department)
        {
            string str = " Select * from LINKER..IE_Cst_Summary where Premises ='" + compcode + "' and PlanDate ='" + Date + "' and Department ='" + Department + "' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

            if (dt.Rows.Count > 0)

                return true;
            else
                return false;
        }


        #region BindSection
        public DataTable BindSECTION(string CompCode)
        {
            DataTable dt = new DataTable();
            try
            {
                string strget = String.Empty;
                strget = "Sp_OparationBreak 2,'" + CompCode + "',''";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                dt = new DataTable();
            }
            return dt;
        }
        #endregion

        #region BindMacType
        public DataTable BindMacType(string CompCode)
        {
            DataTable dt = new DataTable();
            try
            {
                string strget = String.Empty;
                strget = "Sp_OparationBreak 4,'" + CompCode + "',''";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                dt = new DataTable();
            }
            return dt;
        }
        #endregion

        #region BindAttach
        public DataTable BindAttach(string CompCode)
        {
            DataTable dt = new DataTable();
            try
            {
                string strget = String.Empty;
                strget = "Sp_OparationBreak 5,'" + CompCode + "',''";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                dt = new DataTable();
            }
            return dt;
        }
        #endregion

        #region BindBuyer
        public DataTable BindBuyer(string Type, string CompCode)
        {
            DataTable dt = new DataTable();
            try
            {
                string strget = String.Empty;
                if (Type == "1")
                {
                    strget = "Sp_TALinePlanMaster_ADD_Edit 1,'" + CompCode + "',''";
                }
                else
                {
                    strget = "Sp_TALinePlanMaster_ADD_Edit 2,'" + CompCode + "',''";
                }
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                dt = new DataTable();
            }
            return dt;
        }
        #endregion

        #region BindStyle
        public DataTable BindStyle(string Type, string BuyerID, string CompCode)
        {
            DataTable dt = new DataTable();
            try
            {
                string strget = String.Empty;
                if (Type == "1")
                {
                    strget = "Sp_TALinePlanMaster_ADD_Edit 3,'" + CompCode + "','" + BuyerID + "'";
                }
                else
                {
                    strget = "Sp_TALinePlanMaster_ADD_Edit 4,'" + CompCode + "','" + BuyerID + "'";
                }
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                dt = new DataTable();
            }
            return dt;
        }
        #endregion

        #region BindOperationBreakDESCRIPTION
        public DataTable BindOperationBreakDESCRIPTION(string Type, string BuyerID, string StyleID, string CompCode)
        {
            DataTable dt = new DataTable();
            try
            {
                string strget = String.Empty;
                if (Type == "1")
                {
                    strget = "Sp_TALinePlanMaster_ADD_Edit 5,'" + CompCode + "','" + BuyerID + "','" + StyleID + "'";
                }
                else
                {
                    strget = "Sp_TALinePlanMaster_ADD_Edit 6,'" + CompCode + "','" + BuyerID + "','" + StyleID + "'";
                }
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                dt = new DataTable();
            }
            return dt;
        }
        #endregion

        #region BindOBStage
        public object BindOBStage(string Type, string BuyerID, string StyleID, string CompCode, string DESC)
        {
            DataTable dt = new DataTable();
            try
            {
                string strget = String.Empty;

                strget = "Sp_TALinePlanMaster_ADD_Edit 10,'" + CompCode + "','" + BuyerID + "','" + StyleID + "','" + DESC + "'";

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                dt = new DataTable();
            }
            return dt;
        }
        #endregion

        #region BindOBStage
        public object GridPrintColor(string BuyreID, string DDLStyle, string DDLGarment, string Compcode)
        {
            DataTable dt = new DataTable();
            try
            {
                string strget = "";
                //strget = "Sp_TALinePlanMaster_ADD_Edit 7,'GG236','" + BuyreID + "','" + DDLStyle + "','" + DDLGarment + "'";
                strget = "Sp_TALinePlanMaster_ADD_Edit 7,'" + Compcode + "','" + BuyreID + "','" + DDLStyle + "','" + DDLGarment + "'";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                dt = new DataTable();
            }
            return dt;
        }
        #endregion
        #region BindOBStage
        public object IE_Operation(string Operation)
        {
            DataTable dt = new DataTable();
            string Qty = "0";
            string strget = String.Empty;
            try
            {
                strget = " Select * from operation where OPDesc ='" + Operation + "' and Department =5 ";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).Tables[0];
                if (dt.Rows.Count == 0)
                {
                    strget = " insert into operation(Department,OPDesc) values(5,'" + Operation + "')  SELECT SCOPE_IDENTITY() ";
                    Qty = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strget).ToString();
                }
            }
            catch (Exception ex)
            {
                dt = new DataTable();
            }
            return Qty;
        }
        #endregion
        #region BindOBStage
        public object IE_TargetCost(string Total)
        {
            string Qty = "0";
            string strget = String.Empty;
            strget = "select top 1 isnull(Cost,0) Cost from IE_Target_Cost where  " + Total + " < ToQty order by id";
            return Qty;
        }
        #endregion
        #region GetPageLoadData
        public DataTable GetPageLoadData(string Compcode, string UName, string CompanyName, string softUserName, string CompID, string Buyer, string Style, string Key_Number)
        {
            DataTable dt = new DataTable();
            try
            {
                string query = "SELECT TOP 1 ISNULL(OB_Stage,'') AS OB_Stage, Garment " +
                               "FROM TALinePlanMaster " +
                               "WHERE STYLE = @Style AND Buyer = @Buyer";

                SqlParameter[] parameters = {
                    new SqlParameter("@Style", Style),
                    new SqlParameter("@Buyer", Buyer)
                };

                dt = SqlHelper.ExecuteDataset(
                    ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.Text,
                    query,
                    parameters
                ).Tables[0];
            }
            catch (Exception ex)
            {
                // Optionally log the exception
                dt = new DataTable();
            }
            return dt;
        }
        #endregion

        #region IEManPowerDetails

        public DataTable BindStyledetails(string LineNo, string Style, string DDLUnit, string Shift, string Date, string deptId)
        {
            string strget = "";
            DataTable dt = new DataTable();
            strget = $@"Sp_Bind_IEManPower 8,'','{DDLUnit}','{Date}','','{deptId}','{Style.Trim()}','{LineNo}'";
            dt = SqlHelper.ExecuteDataset(connectionString, CommandType.Text, strget).Tables[0];
            return dt;
        }

        public DataTable BindManPowerDetails(string Date, string shift, string compCd, string deptId, string GrdType)
        {
            DataTable dt = new DataTable();

            if (Date != "" && deptId != "-Select-" && deptId != "" && compCd != "-Select-" && compCd != "")
            {
                string strget1 = "";
                if (GrdType == "1")
                {
                    strget1 = $@"Sp_Bind_IEManPower 6,'','{compCd}','{Date}','{shift}','{deptId}'";
                    dt = SqlData.GetDataTable(connectionString, strget1);
                }
            }
            return dt;
        }

        public DataTable BindHeader(string Date, string shift, string compCd, string deptId, string Refresh)
        {
            DataTable dtPremises = new DataTable();
            string strget1 = "";
            strget1 = $@"Sp_Bind_IEManPower 5,'','{compCd}','{Date}','{shift}','{deptId}','','','','{Refresh}'";
            DataTable dt = SqlData.GetDataTable(connectionString, strget1);
            return dt;
        }



        public DataTable BindDept(string CompCode, string unit_cd)
        {
            string strget = "";
            strget = $@"Sp_Bind_IEManPower 2,'{CompCode}','{unit_cd}'";
            DataTable dt = SqlHelper.ExecuteDataset(connectionString, CommandType.Text, strget).Tables[0];
            return dt;
        }

        public DataTable BindPremises(string CompCode)
        {
            string strget = "";
            strget = $@"Sp_Bind_IEManPower 1,'{CompCode}',''";
            DataTable dt = SqlHelper.ExecuteDataset(connectionString, CommandType.Text, strget).Tables[0];
            return dt;
        }

        public DataTable BindShift(string CompCode)
        {
            string strget = "";
            strget = $@"Select Shift from linker..Ol_ShiftMaster where Compcode='{CompCode}' and ISNULL(Active,0) = 1 order by [TYPE] desc,Shift";
            DataTable dt = SqlHelper.ExecuteDataset(connectionString, CommandType.Text, strget).Tables[0];
            return dt;
        }


        public DataTable BindProcess(string Dept)
        {

            string strget = String.Empty;
            if (Dept == "SEWING")
            {
                strget = $"select Process from LINKER..IE_Process where Dept='{Dept}' Order by Process";
            }
            else
            {
                strget = "select Process from LINKER..IE_Process where Dept is null and Process is not null Order by Process ";
            }

            DataTable dt = SqlHelper.ExecuteDataset(connectionString, CommandType.Text, strget).Tables[0];
            return dt;
        }

        public DataTable Bindkeynumber(string CompCode, string LineNo, string Date, string Dept, string Style, string Shift)
        {
            string strget = String.Empty;
            strget = $"Sp_Bind_IEManPower 10,'','{CompCode}','{ Date }','{Shift}','{ Dept }','{ Style}','{ LineNo }'";
            DataTable dt = SqlHelper.ExecuteDataset(connectionString, CommandType.Text, strget).Tables[0];
            return dt;
        }

        public DataTable BindDESCRIPTION(string CompCode, string LineNo, string Date, string Dept, string Style, string KEY_NUMBER, string Shift)
        {
            string strget = String.Empty;
            strget = $"Sp_Bind_IEManPower 11,'','{CompCode}','{Date}','{Shift}','{Dept}','{Style}','{LineNo}','{KEY_NUMBER}'";
            DataTable dt = SqlHelper.ExecuteDataset(connectionString, CommandType.Text, strget).Tables[0];
            return dt;
        }

        #endregion IEManPowerDetails

    }
}
