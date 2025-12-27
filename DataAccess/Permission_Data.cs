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

namespace DataAccess
{
    public class Permission_Data
    {
        string Constr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

        #region MaterDetails

        public DataTable GetUserRightDetails()
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Action", "GetUserRightDetails");
                dt = SqlHelper.ExecuteDataset(Constr, CommandType.StoredProcedure, "Proc_AllocatePagePremises", param).Tables[0];
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetUsetRightDetails: " + ex.Message);
            }
            return dt;
        }

        public DataTable GetPageDetails()
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Action", "GetPageDetails");
                dt = SqlHelper.ExecuteDataset(Constr, CommandType.StoredProcedure, "Proc_AllocatePagePremises", param).Tables[0];
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetUsetRightDetails: " + ex.Message);
            }
            return dt;
        }

        public DataSet SetAllocatePageDetails(string PageID, string Login)
        {
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] param = new SqlParameter[3];
                param[0] = new SqlParameter("@Action", "SetAllocatePageDetails");
                param[1] = new SqlParameter("@PageID", PageID);
                param[2] = new SqlParameter("@Login", Login);
                ds = SqlHelper.ExecuteDataset(Constr, CommandType.StoredProcedure, "Proc_AllocatePagePremises", param);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in SetAllocatePageDetails: " + ex.Message);
            }
            return ds;
        }

        public DataSet SetAllocateAssignPremises(string Login, string PermissionID)
        {
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] param = new SqlParameter[3];
                param[0] = new SqlParameter("@Action", "GetPremises");
                param[1] = new SqlParameter("@Login", Login);
                param[2] = new SqlParameter("@PermissionID", PermissionID);
                ds = SqlHelper.ExecuteDataset(Constr, CommandType.StoredProcedure, "Proc_AllocatePagePremises", param);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetUsetRightDetails: " + ex.Message);
            }
            return ds;
        }


        public int ManageAllocatePremises(List<AllocatePagePremises> Checkdata, string Login, string PermissionID)
        {
            int r = 0;
            SqlParameter[] param1 = new SqlParameter[3];
            param1[0] = new SqlParameter("@Action", "CheckAlreadyExistsdata");
            param1[1] = new SqlParameter("@Login", Login);
            param1[2] = new SqlParameter("@PermissionID", PermissionID);
            DataTable dt = SqlHelper.ExecuteDataset(Constr, CommandType.StoredProcedure, "Proc_AllocatePagePremises", param1).Tables[0];
            try
            {
                if (dt.Rows.Count <= 0)
                {
                    foreach (var data in Checkdata)
                    {
                        SqlParameter[] param = new SqlParameter[4];
                        param[0] = new SqlParameter("@Action", "ManageAllocatePremises");
                        param[1] = new SqlParameter("@PremisesID", data.PremisesID);
                        param[2] = new SqlParameter("@Login", Login);
                        param[3] = new SqlParameter("@PermissionID", PermissionID);
                        r += SqlHelper.ExecuteNonQuery(Constr, CommandType.StoredProcedure, "Proc_AllocatePagePremises", param);
                    }
                }

            }
            catch (Exception ex)
            {
                return r;
            }

            return r;
        }



        #endregion MaterDetails

        #region UserRolls

        public DataTable GetTypedata()
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[1];
                param[0] = new SqlParameter("@Action", "GetTypedata");
                dt = SqlHelper.ExecuteDataset(Constr, CommandType.StoredProcedure, "Proc_AllocatePagePremises", param).Tables[0];
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetTypedata: " + ex.Message);
            }
            return dt;
        }

        public DataTable GetDefaultPage(string Type)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@Action", "GetDefaultPage");
                param[1] = new SqlParameter("@Type", Type);
                dt = SqlHelper.ExecuteDataset(Constr, CommandType.StoredProcedure, "Proc_AllocatePagePremises", param).Tables[0];
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetDefaultPage: " + ex.Message);
            }
            return dt;
        }

        public DataTable GetUserRoles(string paycode)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@Action", "GetUserRoles");
                param[1] = new SqlParameter("@Login", paycode);
                dt = SqlHelper.ExecuteDataset(Constr, CommandType.StoredProcedure, "Proc_AllocatePagePremises", param).Tables[0];
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetDefaultPage: " + ex.Message);
            }
            return dt;
        }

        public int ManageAssignPageRoles(string Roles, string Pages, string Types, string Login)
        {
            int r = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[5];
                param[0] = new SqlParameter("@Action", "ManageAssignPageRoles");
                param[1] = new SqlParameter("@Rolls", Roles);
                param[2] = new SqlParameter("@Pages", Pages);
                param[3] = new SqlParameter("@Type", Types);
                param[4] = new SqlParameter("@Login", Login);
                r = SqlHelper.ExecuteNonQuery(Constr, CommandType.StoredProcedure, "Proc_AllocatePagePremises", param);
            }
            catch (Exception ex)
            {
                return r;
            }
            return r;
        }

        public DataTable GetAssignPageRoles(string Login,string Types)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] param = new SqlParameter[3];
                param[0] = new SqlParameter("@Action", "GetAssignPageRolls");
                param[1] = new SqlParameter("@Login", Login);
                param[2] = new SqlParameter("@Type", Types);
                dt = SqlHelper.ExecuteDataset(Constr, CommandType.StoredProcedure, "Proc_AllocatePagePremises", param).Tables[0];
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GetAssignPageRolls: " + ex.Message);
            }
            return dt;
        }

        public bool SaveProductionPermission(string PayCode, string PermissionProduction)
        {
            return true;
        }

        public DataTable GetPagePremissionType()
        {
            string Query = "SELECT DISTINCT [TYPE] AS [Menue Type] FROm ol_tblmainmenu";
            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Query);
            DataTable dt = new DataTable();
            if (ds != null && ds.Tables.Count > 0)
            {
                dt = ds.Tables[0];
            }
            return dt;
        }

        public DataTable BindPermissionsData(string PayCode, string Type)
        {
            //string Query = $@" SELECT distinct
            //                    M.ID,
            //                    M.Menu_Name,
            //                    ISNULL(UP.VIEW_PAGE, 0) AS IsAllowed
            //                FROM ol_tblmainmenu M
            //                LEFT JOIN TBL_USER_Permissions_New UP ON UP.MenuID = M.ID
            //                LEFT JOIN USER_RIGHT U on UP.[LOGIN_NAME] = U.[LOGIN] 
            //                    AND UP.LOGIN_NAME = '{PayCode}' OR U.PayCode = '{PayCode}'
            //                WHERE 
            //                    ('{Type}' IS NULL OR '{Type}' = '' OR M.[Type] = '{Type}')
            //                    AND M.[URL] <> ''               
            //                 GROUP BY 
            //                   M.ID, M.Menu_Name, UP.VIEW_PAGE";

            string Query = $@"SELECT 
                        O.ID AS ID,
                        O.View_MenuName AS Menu_Name,
                        O.Accessory,
                        O.LocalImp,
                         CASE 
                            WHEN UP.VIEW_PAGE = 1 THEN 1 
                            ELSE 0 
                        END AS IsAllowed
                    FROM OL_TBLMainMenu O
                    LEFT JOIN TBL_USER_Permissions_New UP
                        ON UP.MenuID = O.ID
                        AND UP.LOGIN_NAME = '{PayCode}'
                    WHERE
                        O.[Type] =  '{Type}'
                        AND O.[URL] <> ''
                    ORDER BY 
                        IsAllowed DESC, O.Parent_Id, O.Show; ";

            DataSet ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Query);
            DataTable dt = new DataTable();
            if (ds != null && ds.Tables.Count > 0)
            {
                dt = ds.Tables[0];
            }
            return dt;
        }

        public int SavePermissions(string PayCode, string Type, string[] MenueID)
        {
            int rowsWffected = 0;

            foreach(var item in MenueID)
            {
                string Query = $@"IF NOT EXISTS (SELECT 1 FROM TBL_USER_Permissions_New 
               WHERE LOGIN_NAME = '{PayCode}' AND MenuID = '{item}')
                    BEGIN
                        INSERT INTO TBL_USER_Permissions_New
                        (LOGIN_NAME, View_Page, MenuID)
                        VALUES ('{PayCode}', 1, '{item}')
                    END
                    ELSE 
                    BEGIN
                        UPDATE TBL_USER_Permissions_New 
                        SET View_Page = 1 
                        WHERE LOGIN_NAME = '{PayCode}' AND MenuID = '{item}'
                    END";
               int ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, Query);
                rowsWffected += ret;
            }
            if(rowsWffected>0)
            {
                return rowsWffected;
            }
            else
            {
                return 0;
            }
        }
        #endregion UserRolls
    }
}
