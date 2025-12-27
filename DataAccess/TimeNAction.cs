using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using EntityClass;
using System.Web;
using System.Data.SqlClient;
using System.Configuration;
using Microsoft.ApplicationBlocks.Data;

namespace DataAccess
{
    public static class TimeNAction
    {
        public static List<TandAentity> FillDataForTandApproval(string userID, DateTime nowDate, string mycookieconnection)
        {

            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_T_AND_A_FOR_APPROVAL_NEW(Convert.ToInt32(userID), nowDate, mycookieconnection)
                             select new TandAentity
                             {
                                 ID = p.id,
                                 Name = p.NAME,
                                 PONo = p.PONO,
                                 EDP_NUMBER = p.EDPNO,
                                 styleNo = p.STYLENO,
                                 Quantity = p.QUANTITY.ToString(),
                                 act_name = p.ACT_NAME,
                                 TargetDate = Convert.ToDateTime(p.TARGETDATE),
                                 Status = p.Status,
                                 OrderDate = Convert.ToDateTime(p.ORDERDATE)


                             };
                Lst = result.ToList();
                return Lst;
            }

        }

        public static DataTable GetProdPremises(string KeyNo)
        {
            DataTable dt = new DataTable();
            try
            {
                string StrSelect = " SELECT ',' + PREMISES  FROM (Select Distinct PREMISES from vwConsolidate_Export_Order  where key_number = '" + KeyNo + "' ) Op  FOR XML PATH('') ";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                  CommandType.Text, StrSelect).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;

        }


        public static List<TandAentity> Fill_T_AND_A_FOR_APPROVAL_ADMIN_LOGIN(DateTime nowDate, string mycookieconnection)
        {
            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_T_AND_A_FOR_APPROVAL_ADMINLOGIN_NEW(nowDate, mycookieconnection)
                             select new TandAentity
                             {
                                 ID = p.id,
                                 Name = p.NAME,
                                 PONo = p.PONO,
                                 EDP_NUMBER = p.EDPNO,
                                 styleNo = p.STYLENO,
                                 Quantity = p.QUANTITY.ToString(),
                                 act_name = p.ACT_NAME,
                                 TargetDate = Convert.ToDateTime(p.TARGETDATE),
                                 Status = p.Status,
                                 OrderDate = Convert.ToDateTime(p.ORDERDATE)

                             };
                Lst = result.ToList();
                return Lst;
            }

        }

        public static List<TandAentity> GET_TNA_FOR_DISAPPROVED_BY_USER(string userID, DateTime nowDate, string mycookieconnection)
        {
            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_DISPLAY_TNA_DISAPPROVED_BY_USER_TO_MERCHANT_NEW1(Convert.ToInt32(userID), nowDate, mycookieconnection)
                             select new TandAentity
                             {
                                 ID = p.id,
                                 Name = p.NAME,
                                 PONo = p.PONO,
                                 EDP_NUMBER = p.EDPNO,
                                 styleNo = p.STYLENO,
                                 Quantity = p.QUANTITY.ToString(),
                                 act_name = p.ACT_NAME,
                                 TargetDate = Convert.ToDateTime(p.TARGETDATE),
                                 Status = p.Status,
                                 Remarks = p.TNAapprovalRemarks,
                                 RecommendedDate = Convert.ToDateTime(p.RecommendedDate),
                                 OrderDate = Convert.ToDateTime(p.ORDERDATE)


                             };
                Lst = result.ToList();
                return Lst;
            }

        }

        public static List<TandAentity> DISPLAY_TNA_DISAPPROVED_BY_USER_TO_ADMIN(DateTime nowDate, string mycookieconnection)
        {
            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_DISPLAY_TNA_DISAPPROVED_BY_USER_TO_ADMIN_NEW1(nowDate, mycookieconnection)
                             select new TandAentity
                             {
                                 ID = p.id,
                                 Name = p.NAME,
                                 PONo = p.PONO,
                                 EDP_NUMBER = p.EDPNO,
                                 styleNo = p.STYLENO,
                                 Quantity = p.QUANTITY.ToString(),
                                 act_name = p.ACT_NAME,
                                 TargetDate = Convert.ToDateTime(p.TARGETDATE),
                                 Status = p.Status,
                                 Remarks = p.TNAapprovalRemarks,
                                 RecommendedDate = Convert.ToDateTime(p.RecommendedDate),
                                 OrderDate = Convert.ToDateTime(p.ORDERDATE)

                             };
                Lst = result.ToList();
                return Lst;
            }

        }

        public static void ChangeTargetDateAndResendToUser(string ID, string EDP_NO, string Remarks, string target_Date)
        {
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {

                var query = rep.USP_Change_Target_Date_and_Resend_NEW(Convert.ToInt32(ID), EDP_NO, Remarks, Convert.ToDateTime(target_Date));
            }

        }

        public static void DisApproveTandByUser(string ID, string EDPNo, string Remarks, string revisedDt)
        {
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var query = rep.USP_Update_DisapproveUser_TNA_NEW(Convert.ToInt32(ID), EDPNo, Remarks, Convert.ToDateTime(revisedDt));
            }
        }

        public static void ApproveTandByUser(string ID, string EDPNo)
        {
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {

                var query = rep.USP_UPDATE_ApproveTandByUser_NEW(Convert.ToInt32(ID), EDPNo);

            }
        }

        public static List<TandAentity> Bind_T_AND_A_REPORT_FOR_ADMIN_LOGIN(DateTime nowDate, string mycookieconnection, int UID, int ShippedValue, int Type)
        {
            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_GET_T_AND_A_REPORT_FOR_ADMIN(nowDate, mycookieconnection, UID, ShippedValue, Type,0)
                             select new TandAentity
                              {
                                  ID = p.id,
                                  Name = (p.name).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                  PONo = p.PONO,
                                  EDP_NUMBER = p.EDPNO,
                                  styleNo = p.STYLENO,
                                  Quantity = p.QUANTITY.ToString(),
                                  act_name = p.act_name,
                                  TargetDate = Convert.ToDateTime(p.TARGETDATE),
                                  Status = p.status,
                                  Remarks = p.REMARK,
                                  ClosureRemark = p.ClosureRemark,
                                  PCDString = Convert.ToDateTime(p.PCD).ToString("dd-MM-yyyy"),
                                  UserName = p.login,
                                  statusDateRevised = Convert.ToDateTime(p.statusDateRevised),
                                  StatusShipped = p.StatusShipped,
                                  daysDelayed = Convert.ToInt32(p.DaysDelayed),
                                  DaysDelayedStr = p.DaysDelayedStr,
                                  StatusDtAllowed = Convert.ToDateTime(p.StatusDtAllowed),
                                  Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt),
                                  Brand = p.Brand,
                                  KeyNo = p.Key_Number,
                                  Color = p.Color,
                                  Num_Allow = p.Num_Allow.ToString(),
                                  Fit_Lock = p.Fit_Lock.ToString(),
                                  DTTM = Convert.ToDateTime(p.DTTM),
                                  TNA_ENTRY_DATE = Convert.ToDateTime(p.TNA_ENTRY_DATE),
                                  DependAct =  Convert.ToInt32(p.DependAct)
                              };

                Lst = result.ToList();
                return Lst;

            }

        }

        public static List<TandAentity> Fill_Status_DropDownList()
        {
            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var query = (from st in rep.TBL_T_N_A_STATUS_TEXTs
                             orderby st.STATUS_NAME
                             select new TandAentity
                             {
                                 SID = st.SID,
                                 STATUS_NAME = st.STATUS_NAME
                             }).Distinct();
                Lst = query.ToList();

                return Lst;
            }

        }

        public static List<TandAentity> Get_TandA_Revise_Log(int orderWiseID)
        {
            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_TandA_Revise_Log_NEW(orderWiseID)
                             select new TandAentity
                             {
                                 TargetDateString = p.TargetDate,
                                 RevisedDate = p.ReviseDate,
                                 APDRemark = p.APD_remark


                             };
                Lst = result.ToList();
                return Lst;
            }

        }

        public static List<TandAentity> Get_TandA_Descriptive_Remarks(int orderWiseID)
        {
            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.ORDERWISEs
                             where p.id == orderWiseID
                             select new TandAentity
                             {
                                 Remarks = p.FullRemarksStyleWise
                             };
                Lst = result.ToList();
                return Lst;
            }

        }

        public static void Update_TandA_Descriptive_Remarks(int orderwiseID, string Remark)
        {
            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                rep.USP_Update_TNADescriptive_Remark_New(Remark, orderwiseID);

            }
        }

        public static List<TandAentity> Get_TandA_Log_Status(int orderWiseID)
        {
            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_Get_TandA_Log_Status_NEW(orderWiseID)
                             select new TandAentity
                             {
                                 TargetDateString = p.TargetDate,
                                 PreviousStatus = p.PreviousStatus,
                                 Status_Remark = p.Status_Remark,
                                 RevisedDate = p.ReviseDate


                             };
                Lst = result.ToList();
                return Lst;
            }

        }

        public static int ReviseTandA(int orderWiseID, DateTime TarGetDate, DateTime ReviseDate, DateTime StatusReviseDate,
        string StatusRemark, string APDReason, string CurrentStatus, string CurrentUpdatedStatus, bool StatusChanged, string compcode)
        {
            try
            {
                SqlParameter[] paramsToStore = new SqlParameter[16];

                paramsToStore[0] = new SqlParameter("@OrderWiseID", SqlDbType.Int);
                paramsToStore[0].Value = orderWiseID;
                paramsToStore[1] = new SqlParameter("@BuyerID", SqlDbType.Int);
                paramsToStore[1].Value = 0;
                paramsToStore[2] = new SqlParameter("@StyleID", SqlDbType.Int);
                paramsToStore[2].Value = 0;
                paramsToStore[3] = new SqlParameter("@KeyNumber", SqlDbType.VarChar);
                paramsToStore[3].Size = 30;
                paramsToStore[3].Value = "";
                paramsToStore[4] = new SqlParameter("@PoNumber", SqlDbType.VarChar);
                paramsToStore[4].Size = 30;
                paramsToStore[4].Value = "";
                paramsToStore[5] = new SqlParameter("@TarGetDate", SqlDbType.SmallDateTime);
                paramsToStore[5].Value = TarGetDate;
                paramsToStore[6] = new SqlParameter("@ReviseDate", SqlDbType.SmallDateTime);
                paramsToStore[6].Value = ReviseDate;
                paramsToStore[7] = new SqlParameter("@StatusReviseDate", SqlDbType.SmallDateTime);
                if (StatusReviseDate.ToString() == "1/1/0001 12:00:00 AM")
                    paramsToStore[7].Value = DBNull.Value;
                else
                    paramsToStore[7].Value = StatusReviseDate;
                paramsToStore[8] = new SqlParameter("@ActivityID", SqlDbType.Int);
                paramsToStore[8].Value = 0;
                paramsToStore[9] = new SqlParameter("@StatusRemark", SqlDbType.VarChar);
                paramsToStore[9].Size = 500;
                paramsToStore[9].Value = StatusRemark.Replace("'", "''");
                paramsToStore[10] = new SqlParameter("@APDReason", SqlDbType.VarChar);
                paramsToStore[10].Size = 500;
                paramsToStore[10].Value = APDReason.Replace("'", "''");
                paramsToStore[11] = new SqlParameter("@CurrentStatus", SqlDbType.VarChar);
                paramsToStore[11].Size = 50;
                paramsToStore[11].Value = CurrentStatus.Replace("'", "''");
                paramsToStore[12] = new SqlParameter("@CurrentUpdatedStatus", SqlDbType.VarChar);
                paramsToStore[12].Size = 50;
                paramsToStore[12].Value = CurrentUpdatedStatus.Replace("'", "''");
                paramsToStore[13] = new SqlParameter("@StatusChanged", SqlDbType.Bit);
                paramsToStore[13].Value = StatusChanged;
                paramsToStore[14] = new SqlParameter("@compcode", SqlDbType.VarChar);
                paramsToStore[14].Size = 50;
                paramsToStore[14].Value = compcode.Replace("'", "''");
                paramsToStore[15] = new SqlParameter("@id", SqlDbType.Int);
                paramsToStore[15].Direction = ParameterDirection.Output;

                int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "USP_InsertRevised_T_and_A_NEW1", paramsToStore);
                if (a > 0)
                    return Convert.ToInt32(paramsToStore[15].Value.ToString());
                else
                    return 0;
            }
            catch (Exception excp)
            {
                return 0;
            }

        }

        public static int ReviseTandAWithoutDate(int orderWiseID, DateTime TarGetDate, DateTime ReviseDate,
        string StatusRemark, string APDReason, string CurrentStatus, string CurrentUpdatedStatus, bool StatusChanged, string compcode)
        {

            try
            {
                SqlParameter[] paramsToStore = new SqlParameter[15];

                paramsToStore[0] = new SqlParameter("@OrderWiseID", SqlDbType.Int);
                paramsToStore[0].Value = orderWiseID;
                paramsToStore[1] = new SqlParameter("@BuyerID", SqlDbType.Int);
                paramsToStore[1].Value = 0;
                paramsToStore[2] = new SqlParameter("@StyleID", SqlDbType.Int);
                paramsToStore[2].Value = 0;
                paramsToStore[3] = new SqlParameter("@KeyNumber", SqlDbType.VarChar);
                paramsToStore[3].Size = 30;
                paramsToStore[3].Value = "";
                paramsToStore[4] = new SqlParameter("@PoNumber", SqlDbType.VarChar);
                paramsToStore[4].Size = 30;
                paramsToStore[4].Value = "";
                paramsToStore[5] = new SqlParameter("@TarGetDate", SqlDbType.SmallDateTime);
                paramsToStore[5].Value = TarGetDate;

                paramsToStore[6] = new SqlParameter("@ReviseDate", SqlDbType.SmallDateTime);
                paramsToStore[6].Value = ReviseDate;
                paramsToStore[7] = new SqlParameter("@ActivityID", SqlDbType.Int);
                paramsToStore[7].Value = 0;
                paramsToStore[8] = new SqlParameter("@StatusRemark", SqlDbType.VarChar);
                paramsToStore[8].Size = 500;
                paramsToStore[8].Value = StatusRemark.Replace("'", "''");
                paramsToStore[9] = new SqlParameter("@APDReason", SqlDbType.VarChar);
                paramsToStore[9].Size = 500;
                paramsToStore[9].Value = APDReason.Replace("'", "''");
                paramsToStore[10] = new SqlParameter("@CurrentStatus", SqlDbType.VarChar);
                paramsToStore[10].Size = 50;
                paramsToStore[10].Value = CurrentStatus.Replace("'", "''");
                paramsToStore[11] = new SqlParameter("@CurrentUpdatedStatus", SqlDbType.VarChar);
                paramsToStore[11].Size = 50;
                paramsToStore[11].Value = CurrentUpdatedStatus.Replace("'", "''");
                paramsToStore[12] = new SqlParameter("@StatusChanged", SqlDbType.Bit);
                paramsToStore[12].Value = StatusChanged;
                paramsToStore[13] = new SqlParameter("@compcode", SqlDbType.VarChar);
                paramsToStore[13].Size = 50;
                paramsToStore[13].Value = compcode.Replace("'", "''");
                paramsToStore[14] = new SqlParameter("@id", SqlDbType.Int);
                paramsToStore[14].Direction = ParameterDirection.Output;

                int a = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "USP_InsertRevised_T_and_A_NEW_WithoutRevDate", paramsToStore);
                if (a > 0)
                {
                    int i = Convert.ToInt32(paramsToStore[14].Value.ToString());
                    return i;
                }
                else
                    return 0;
            }
            catch (Exception 
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            excp)
            {
                return 0;
            }

        }

        public static void LogCollection(string userName)
        {
            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = rep.USP_LOG_COLLECTION_NEW(userName, HttpContext.Current.Request.Url.ToString(), DateTime.Now,
                                 HttpContext.Current.Request.UserHostAddress);


            }

        }

        public static void USP_Update_Orderwise_On_Revised_Complete(int orderwiseID, DateTime ReviseDate, string Status, string Remark, int StatusID,
            string PlanDateRemark)
        {
            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_Update_Orderwise_On_Revised_Complete(orderwiseID, ReviseDate, Status, Remark, StatusID, PlanDateRemark)
                             select new TandAentity { };

            }

        }

        public static void Update_Orderwise_On_Complete(int orderwiseID, DateTime ReviseDate, string Status, string Remark, int StatusID,
            string PlanDateRemark)
        {
            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_Update_Orderwise_On_Complete_NEW1(orderwiseID, ReviseDate, Status, Remark, StatusID, PlanDateRemark)
                             select new TandAentity { };

            }

        }

        public static void Update_Orderwise_On_Cancel(int orderwiseID, DateTime ReviseDate, string Status, string Remark, int StatusID,
           string PlanDateRemark)
        {
            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_Update_Orderwise_On_Cancel_NEW2(orderwiseID, ReviseDate, Status, Remark, StatusID, PlanDateRemark)
                             select new TandAentity { };

            }

        }

        public static void Update_Orderwise_Table(int orderwiseID, DateTime ReviseDate, DateTime ExpCloserDt, string Status, string Remark, int StatusID,
          string PlanDateRemark)
        {
            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_Update_In_Orderwise_Table_NEW1(orderwiseID, ReviseDate, ExpCloserDt, Status, Remark, StatusID, PlanDateRemark)
                             select new TandAentity { };

            }

        }


        public static void USP_Update_In_Orderwise_ExClosure(int orderwiseID, DateTime ReviseDate, DateTime ExpCloserDt, string Status, string Remark, int StatusID,
          string PlanDateRemark)
        {
            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_Update_In_Orderwise_ExClosure(orderwiseID, ReviseDate, ExpCloserDt, Status, Remark, StatusID, PlanDateRemark)
                             select new TandAentity { };

            }

        }

        public static List<TandAentity> GetListOfMerchantIfAssitantUserlogsIn(int userID)
        {
            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var query = (from st in rep.Usernms
                             where st.AsstUser == userID
                             select new TandAentity { user_nm = Convert.ToInt32(st.User_nm) });
                Lst = query.ToList();

                return Lst;
            }

        }

        public static List<TandAentity> Bind_T_AND_A_REPORT_ASST_USER_LOGIN_FORMLOAD(List<TandAentity> listOfMerchant, DateTime nowDate, string mycookieconnection,int ShippedValue,int Type)
        {

            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                foreach (var MID in listOfMerchant)
                {
                    var result = from p in rep.USP_GET_T_AND_A_REPORT_FOR_USER(Convert.ToInt32(MID.user_nm), nowDate, mycookieconnection,ShippedValue,Type)
                                 select new TandAentity
                                 {
                                     ID = p.id,
                                     Name = (p.NAME).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                     PONo = p.PONO,
                                     EDP_NUMBER = p.EDPNO,
                                     styleNo = p.STYLENO,
                                     Quantity = p.QUANTITY.ToString(),
                                     act_name = p.act_name,
                                     TargetDate = Convert.ToDateTime(p.TARGETDATE),
                                     Status = p.status,
                                     Remarks = p.REMARK,
                                     ClosureRemark = p.ClosureRemark,
                                     PCDString = Convert.ToDateTime(p.PCD).ToString("MMM dd yyyy"),
                                     statusDateRevised = Convert.ToDateTime(p.statusDateRevised),
                                     StatusShipped = p.StatusShipped,
                                     daysDelayed = Convert.ToInt32(p.DaysDelayed),
                                     DaysDelayedStr = p.DaysDelayedStr,
                                     StatusDtAllowed = Convert.ToDateTime(p.StatusDtAllowed),
                                     UserName = p.user,
                                     Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt),
                                     Brand = p.Brand,
                                     KeyNo = p.Key_Number,
                                     Color = p.Color,
                                     Num_Allow = p.Num_Allow.ToString(),
                                     DTTM = Convert.ToDateTime(p.DTTM),
                                     TNA_ENTRY_DATE = Convert.ToDateTime(p.TNA_ENTRY_DATE),
                                     Fit_Lock = p.Fit_Lock.ToString(),
                                     DependAct = Convert.ToInt32(p.DependAct)
                                 };

                    Lst.AddRange(result.ToList());
                }
                return Lst;
            }

        }

        public static List<TandAentity> FillDataForLoggedInUserAtFormLoad(int UID, DateTime nowDate, string mycookieconnection,int ShippedValue,int Type)
        {

            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_GET_T_AND_A_REPORT_FOR_USER(UID, nowDate, mycookieconnection, ShippedValue,Type)
                             select new TandAentity
                             {
                                 ID = p.id,
                                 Name = (p.NAME).Replace("MACY`S MERCHANDISING GROUP", "MACY`S MERC..."),
                                 PONo = p.PONO,
                                 EDP_NUMBER = p.EDPNO,
                                 styleNo = p.STYLENO,
                                 Quantity = p.QUANTITY.ToString(),
                                 act_name = p.act_name,
                                 TargetDate = Convert.ToDateTime(p.TARGETDATE),
                                 Status = p.status,
                                 Remarks = p.REMARK,
                                 ClosureRemark = p.ClosureRemark,
                                 PCDString = Convert.ToDateTime(p.PCD).ToString("MMM dd yyyy"),
                                 statusDateRevised = Convert.ToDateTime(p.statusDateRevised),
                                 StatusShipped = p.StatusShipped,
                                 daysDelayed = Convert.ToInt32(p.DaysDelayed),
                                 DaysDelayedStr = p.DaysDelayedStr,
                                 StatusDtAllowed = Convert.ToDateTime(p.StatusDtAllowed),
                                 UserName = p.user,
                                 Ex_Closure_dt = Convert.ToDateTime(p.Ex_Closure_dt),
                                 Brand = p.Brand,
                                 KeyNo = p.Key_Number,
                                 Color = p.Color,
                                 DependAct = Convert.ToInt32(p.DependAct)
                             };

                Lst.AddRange(result.ToList());
            }
            return Lst;
        }

        public static List<TandAentity> Count_TNA_Approval(string userID, DateTime nowDate, string mycookieconnection)
        {
            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_COUNT_T_AND_A_FOR_APPROVAL_NEW1(Convert.ToInt16(userID), DateTime.Now, mycookieconnection)
                             select new TandAentity { countTNA = Convert.ToInt32(p.TNAApprovalCount) };
                Lst = result.ToList();
            }
            return Lst;
        }

        public static List<TandAentity> Count_TNA_DisapproveMerchant(string userID, DateTime nowDate, string mycookieconnection)
        {
            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_COUNT_T_AND_A_FOR_DISAPPROVE_NEW(Convert.ToInt16(userID), DateTime.Now, mycookieconnection)
                             select new TandAentity { countTNA = Convert.ToInt32(p.DisapproveMerchant) };
                Lst = result.ToList();
            }
            return Lst;
        }

        public static List<TandAentity> Count_TNA_Updation(string userID, DateTime nowDate, string mycookieconnection)
        {
            List<TandAentity> Lst = new List<TandAentity>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                var result = from p in rep.USP_COUNT_T_AND_A_UPDATION_NEW(Convert.ToInt16(userID), DateTime.Now, mycookieconnection)
                             select new TandAentity { countTNA = Convert.ToInt32(p.CounttnaUpdation) };
                Lst = result.ToList();
            }
            return Lst;
        }


        public static List<Budgeting> GetBudgetedactual(string KeyNo, string Type)
        {
            List<Budgeting> Lst = new List<Budgeting>();
            using (RichaERPDataContext rep = new RichaERPDataContext())
            {
                if (Type == "A" || Type == "F")
                {
                    var result = from p in rep.usp_GetBOMAccFab(KeyNo, Type)
                                 select new Budgeting
                                 {

                                     Key_number = p.Key_number,
                                     FabAcc = p.FabAcc,
                                     Consumption = Convert.ToInt16(p.Consumption),
                                     Rate_FOC = p.Rate_FOC,
                                     Rate = Convert.ToInt16(p.Rate),
                                     DaysType = p.DaysType,
                                     FabricDays = Convert.ToInt16(p.FabricDays),
                                     Cost = Convert.ToInt16(p.Cost),
                                     PCD = Convert.ToDateTime(p.PCD).ToString("dd-MM-yyyy")
                                     //Import = Convert.ToInt16(p.Import),
                                     //LeadTime = Convert.ToInt16(p.LeadTime),
                                     //RIH = Convert.ToDateTime(p.RIH),
                                     //MOD = Convert.ToDateTime(p.MOD),
                                     //Extra_Per = Convert.ToInt16(p.Extra_Per),
                                     //Confirmed = p.Confirmed,
                                     //Authorised_By = p.Authorised_By,
                                     //ID = p.ID,
                                     //Type = p.Type,
                                     //BudGroup = p.BudGroup,
                                     //UOM = p.UOM,
                                     //ImpExp = p.ImpExp,
                                     //Inhouse = p.Inhouse
                                 };

                    Lst = result.ToList();

                }
                else if (Type == "P" || Type == "O")
                {
                    var result = from p in rep.usp_GetBOMAccFab(KeyNo, Type)
                                 select new Budgeting
                                 {

                                     Key_number = p.Key_number,
                                     FabAcc = p.FabAcc,
                                     Consumption = Convert.ToInt16(p.Consumption),
                                     Rate_FOC = p.Rate_FOC,
                                     Rate = Convert.ToInt16(p.Rate),
                                     DaysType = p.DaysType,
                                     FabricDays = Convert.ToInt16(p.FabricDays),
                                     Cost = Convert.ToInt16(p.Cost),
                                     PCD = Convert.ToDateTime(p.PCD).ToString("dd-MM-yyyy")
                                     //Import = Convert.ToInt16(p.Import),
                                     //LeadTime = Convert.ToInt16(p.LeadTime),
                                     //RIH = Convert.ToDateTime(p.RIH),
                                     //MOD = Convert.ToDateTime(p.MOD),
                                     //Extra_Per = Convert.ToInt16(p.Extra_Per),
                                     //Confirmed = p.Confirmed,
                                     //Authorised_By = p.Authorised_By,
                                     //ID = p.ID,
                                     //Type = p.Type,
                                     //BudGroup = p.BudGroup,
                                     //UOM = p.UOM,
                                     //ImpExp = p.ImpExp,
                                     //Inhouse = p.Inhouse
                                 };
                    Lst = result.ToList();
                }


            }
            return Lst;
        }

        public static DataTable GetMerchantwiseDtls(string compcode)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] paramsToStore = new SqlParameter[2];

                paramsToStore[0] = new SqlParameter("@Date", SqlDbType.DateTime);
                paramsToStore[0].Value = DateTime.Now;
                paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                paramsToStore[1].Size = 10;
                paramsToStore[1].Value = compcode;

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                  CommandType.StoredProcedure, "USP_GET_Merchant_WISE_ADMIN_LOGIN", paramsToStore).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;

        }

        public static DataTable GetBuyerwiseMerchantDtls(string compcode, string Merchant)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] paramsToStore = new SqlParameter[3];

                paramsToStore[0] = new SqlParameter("@Date", SqlDbType.DateTime);
                paramsToStore[0].Value = DateTime.Now;
                paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                paramsToStore[1].Size = 10;
                paramsToStore[1].Value = compcode;
                paramsToStore[2] = new SqlParameter("@Merchant", SqlDbType.VarChar);
                paramsToStore[2].Size = 50;
                paramsToStore[2].Value = Merchant;

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                  CommandType.StoredProcedure, "USP_GET_BUYER_WISE_Merchant_ADMIN_LOGIN", paramsToStore).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;

        }

        public static DataTable GetBuyerwiseDtls(string compcode)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] paramsToStore = new SqlParameter[2];

                paramsToStore[0] = new SqlParameter("@Date", SqlDbType.DateTime);
                paramsToStore[0].Value = DateTime.Now;
                paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                paramsToStore[1].Size = 10;
                paramsToStore[1].Value = compcode;


                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                  CommandType.StoredProcedure, "USP_GET_BUYER_WISE_ADMIN_LOGIN", paramsToStore).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;

        }

        public static DataTable GetBrandwiseDtls(int buyerID, string compcode)
        {
            DataTable dt = new DataTable();
            try
            {
                string StrSelect = "select distinct brand,StatusShipped from VW_Get_BuyerWise_Performance where compcode='" + compcode + "' and id=" + buyerID + " and " +
                    "isnull(REVISEDATE, TARGETDATE)<= GETDATE()  ";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                  CommandType.Text, StrSelect).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;

        }

        public static DataTable GetStylewiseDtls(string brand, string compcode)
        {
            DataTable dt = new DataTable();
            try
            {
                string StrSelect = "select distinct STYLENO,StatusShipped from VW_Get_BuyerWise_Performance where compcode='" + compcode + "' and Brand='" + brand + "' and " +
                    "isnull(REVISEDATE, TARGETDATE)<= GETDATE()   ";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                  CommandType.Text, StrSelect).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;

        }

        public static DataTable GetKeyNoDtls(int buyerID, string brand, string StyleNo, string compcode)
        {
            DataTable dt = new DataTable();
            try
            {
                string StrSelect = "select distinct Key_No,orderDate from VW_Get_BuyerWise_Performance where compcode='" + compcode + "' and ID=" + buyerID + " and Brand='" + brand + "' and " +
                    "isnull(REVISEDATE, TARGETDATE)<= GETDATE() and STYLENO='" + StyleNo + "' ";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                  CommandType.Text, StrSelect).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;

        }

        public static DataTable GetActivityDtls(string StyleNo)
        {
            DataTable dt = new DataTable();
            try
            {
                string StrSelect = "select distinct ACT_NAME from VWGetBuyerWiseTNAResult where compcode='gg239' and " +
                    "isnull(REVISEDATE, TARGETDATE)<= GETDATE() and STYLENO=" + StyleNo + " ";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                  CommandType.Text, StrSelect).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;

        }

        public static DataTable GetAllBuyerwiseFormDtls(string compcode)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] paramsToStore = new SqlParameter[2];

                paramsToStore[0] = new SqlParameter("@Date", SqlDbType.DateTime);
                paramsToStore[0].Value = DateTime.Now;
                paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                paramsToStore[1].Size = 10;
                paramsToStore[1].Value = compcode;

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                  CommandType.StoredProcedure, "USP_GET_ALL_BUYER_WISE_ADMIN_LOGIN", paramsToStore).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;

        }

        public static DataTable GetBOMDtls(string KeyNo)
        {
            DataTable dt = new DataTable();
            try
            {
                string StrSelect = "select *,isnull(t1.SMV,0) as SMVN,style_size_delivery.Status,CONVERT(varchar(20),t1.ORDER_DATE,106) as ORDER_DATE1,CONVERT(varchar(20),t1.Ex_Factory_Date,106) as Ex_Factory_Date1," +
                                    " CONVERT(varchar(20),t1.First_delivery_date,106) as First_delivery_date1," +
                                    " CONVERT(varchar(20),t1.SECOND_DELIVERY_DATE,106) as SECOND_DELIVERY_DATE1," +
                                    " CONVERT(varchar(20),t1.Ex_Factory_Date,106) as Ex_Factory_Date1," +
                                    " CONVERT(varchar(20),t1.PCD,106) as PCD1,t1.ord_rate+' '+t1.Currency_Type AS FOB,PONUMBER,case when t1.DELVERY_TERM ='FOB' then t1.ord_rate +' ' +t1.Currency_Type Else t1.DELVERY_TERM+' '+ t1.ord_rate +' ' +t1.Currency_Type end FOBC  " +

                                    " from vwConsolidate_Export_Order as t1 inner join style_size_delivery on t1.Edp_Number= style_size_delivery.EDP_Number and t1.Key_Number= style_size_delivery.Key_Number where t1.key_number = '" + KeyNo + "'";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                  CommandType.Text, StrSelect).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;
        }

        public static DataTable GetMSDtls(string KeyNo)
        {
            DataTable dt = new DataTable();
            try
            {
                string StrSelect = "Select *,CONVERT(nvarchar(20),Po_Date,103) as Po_Date1, CONVERT(nvarchar(20),NuDel_Date,103) as NuDel_Date1 from Vw_Merchant_Accessory where key_number = '" + KeyNo + "'";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                  CommandType.Text, StrSelect).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;

        }


        public static DataTable GetBuyerGraph(string compcode, string qry)
        {
            DataTable dt = new DataTable();
            try
            {
                string StrSelect = "Select * from VW_Get_BuyerWise_Performance where compcode='" + compcode + "' and isnull(REVISEDATE, TARGETDATE)<= GETDATE()";
                StrSelect = StrSelect + qry;
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                  CommandType.Text, StrSelect).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;

        }

        public static DataTable GetTNABuyerWise(DateTime txtDate, string Compcode, string KeyNo)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] paramsToStore = new SqlParameter[3];

                paramsToStore[0] = new SqlParameter("@Date", SqlDbType.DateTime);
                paramsToStore[0].Value = txtDate;
                paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                paramsToStore[1].Size = 10;
                paramsToStore[1].Value = Compcode;
                paramsToStore[2] = new SqlParameter("@key_no", SqlDbType.NVarChar);
                paramsToStore[2].Size = 20;
                paramsToStore[2].Value = KeyNo;

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.StoredProcedure, "USP_GET_T_AND_A_BuyerWise", paramsToStore).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;
        }

        public static DataSet GetTNABuyerWise_Updated(DateTime txtDate, string Compcode, string KeyNo)
        {
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] paramsToStore = new SqlParameter[3];

                paramsToStore[0] = new SqlParameter("@Date", SqlDbType.DateTime);
                paramsToStore[0].Value = txtDate;
                paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                paramsToStore[1].Size = 10;
                paramsToStore[1].Value = Compcode;
                paramsToStore[2] = new SqlParameter("@key_no", SqlDbType.NVarChar);
                paramsToStore[2].Size = 20;
                paramsToStore[2].Value = KeyNo;

                ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.StoredProcedure, "USP_GET_T_AND_A_BuyerWise", paramsToStore);
            }
            catch (Exception excp)
            {
            }
            return ds;
        }

        public static DataTable GetBOMAccFabDtls(string KeyNo)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] paramsToStore = new SqlParameter[1];

                paramsToStore[0] = new SqlParameter("@keyNo", SqlDbType.NVarChar);
                paramsToStore[0].Size = 20;
                paramsToStore[0].Value = KeyNo;


                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.StoredProcedure, "usp_GetBOMAccFabDtls", paramsToStore).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;
        }

        public static DataTable GetBOMAccFeb(string KeyNo, string Type)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] paramsToStore = new SqlParameter[2];

                paramsToStore[0] = new SqlParameter("@keyNo", SqlDbType.NVarChar);
                paramsToStore[0].Size = 20;
                paramsToStore[0].Value = KeyNo;

                paramsToStore[1] = new SqlParameter("@Type", SqlDbType.NVarChar);
                paramsToStore[1].Size = 20;
                paramsToStore[1].Value = Type;

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.StoredProcedure, "usp_GetBOMAccFab", paramsToStore).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;
        }

        public static DataTable GetBuyerPerformance(string Merchant, string compcode, string statusComplete, string StatusShipped)
        {
            DataTable dt = new DataTable();
            string Qry = "";
            if (statusComplete == "Complete")
            {
                Qry = "and DaysDelayed=0";
            }
            else
                if (statusComplete == "Mild")
                {
                    Qry = "and DaysDelayed>0 and DaysDelayed<=5 ";
                }
                else
                    if (statusComplete == "Critical")
                    {
                        Qry = "and DaysDelayed>0 and DaysDelayed>5 ";
                    }

            if (StatusShipped == "Unshipped")
            {
                Qry = Qry + " and (StatusShipped='Un Shipped' or StatusShipped='Partial')";
            }
            else if (StatusShipped == "Shipped")
            {
                Qry = Qry + " and (StatusShipped='Short Shipped' or StatusShipped='Shipped')";
            }

            try
            {
                string StrSelect = "select distinct buyer,ID from VW_Get_BuyerWise_Performance where" +
                    " compcode='" + compcode + "' and Merchant='" + Merchant + "' and " +
                    "isnull(REVISEDATE, TARGETDATE)<= GETDATE() ";
                StrSelect = StrSelect + Qry;
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                  CommandType.Text, StrSelect).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;
        }
        public static DataTable GetBrandPerformance(string Buyer, string compcode, string statusComplete, string StatusShipped)
        {
            DataTable dt = new DataTable();
            string Qry = "";
            if (statusComplete == "Complete")
            {
                Qry = "and DaysDelayed=0";
            }
            else
                if (statusComplete == "Mild")
                {
                    Qry = "and DaysDelayed>0 and DaysDelayed<=5 ";
                }
                else
                    if (statusComplete == "Critical")
                    {
                        Qry = "and DaysDelayed>0 and DaysDelayed>5 ";
                    }

            if (StatusShipped == "Unshipped")
            {
                Qry = Qry + " and (StatusShipped='Un Shipped' or StatusShipped='Partial')";
            }
            else if (StatusShipped == "Shipped")
            {
                Qry = Qry + " and (StatusShipped='Short Shipped' or StatusShipped='Shipped')";
            }

            try
            {
                string StrSelect = "select distinct VW_Get_BuyerWise_Performance.brand,brand.id from VW_Get_BuyerWise_Performance  Inner JOin brand on VW_Get_BuyerWise_Performance.brand=brand.brand where" +
                    " compcode='" + compcode + "' and VW_Get_BuyerWise_Performance.buyer='" + Buyer + "' and " +
                    "isnull(REVISEDATE, TARGETDATE)<= GETDATE()  AND  VW_Get_BuyerWise_Performance.brand<>''";
                StrSelect = StrSelect + Qry + "Group BY VW_Get_BuyerWise_Performance.brand,brand.id";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                  CommandType.Text, StrSelect).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;

        }

        public static DataTable GetImgForBOM(string idStyle)
        {
            DataTable dt = new DataTable();
            try
            {
                string strSelect = "select spec_sheet from style_specsheet where id=" + idStyle + "";

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                     CommandType.Text, strSelect).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;
        }

        public static DataTable GetImgForBOM2(string idStyle)
        {
            DataTable dt = new DataTable();
            try
            {
                string strSelect = "select spec_sheet2 from style_specsheet where id=" + idStyle + "";

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                     CommandType.Text, strSelect).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;
        }

        public static DataTable GetImgForByStyle(string idStyle)
        {
            DataTable dt = new DataTable();
            try
            {
                string strSelect = "select spec_sheet2 from style_specsheet where StyleID=" + idStyle + "";

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                     CommandType.Text, strSelect).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;
        }
        public static DataTable GetStylePerformance(string Brand, string compcode, string statusComplete, string StatusShipped)
        {
            DataTable dt = new DataTable();
            string Qry = "";
            if (statusComplete == "Complete")
            {
                Qry = "and DaysDelayed=0";
            }
            else
                if (statusComplete == "Mild")
                {
                    Qry = "and DaysDelayed>0 and DaysDelayed<=5 ";
                }
                else
                    if (statusComplete == "Critical")
                    {
                        Qry = "and DaysDelayed>0 and DaysDelayed>5 ";
                    }

            if (StatusShipped == "Unshipped")
            {
                Qry = Qry + " and (StatusShipped='Un Shipped' or StatusShipped='Partial')";
            }
            else if (StatusShipped == "Shipped")
            {
                Qry = Qry + " and (StatusShipped='Short Shipped' or StatusShipped='Shipped')";
            }

            try
            {
                string StrSelect = "select distinct STYLENO from VW_Get_BuyerWise_Performance where" +
                " compcode='" + compcode + "' and brand='" + Brand + "' and " +
                "isnull(REVISEDATE, TARGETDATE)<= GETDATE() ";
                StrSelect = StrSelect + Qry;
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                CommandType.Text, StrSelect).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;
        }

        public static DataTable GetBOMFabDtls(string KeyNo, string Fabtype)
        {
            DataTable dt = new DataTable();
            try
            {
                string strSelect = "";
                if (Fabtype != "")
                {
                    strSelect = "select * from VWGetBOMFABDtl where key_number='" + KeyNo + "' and FABRIC='" + Fabtype + "'";
                }
                else
                {
                    strSelect = "select * from VWGetBOMFABDtl where key_number='" + KeyNo + "'";
                }

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                     CommandType.Text, strSelect).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;
        }

        public static DataTable GetBOMAccDtls(string KeyNo, string Acctype)
        {
            DataTable dt = new DataTable();
            try
            {
                string strSelect = "";
                if (Acctype != "")
                {
                    strSelect = "select * from VWGetBOMAccessoryDtl where key_number='" + KeyNo + "' and ACCESSORY='" + Acctype + "'";
                }
                else
                {
                    strSelect = "select * from VWGetBOMAccessoryDtl where key_number='" + KeyNo + "'";
                }

                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                     CommandType.Text, strSelect).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;
        }

        // *****************Start Bachchan Changes *****************
        public static DataTable GetFabricStatus(string KeyNo)
        {
            DataTable dt = new DataTable();
            try
            {
                string StrSelect = "select *,CONVERT(nvarchar(20),Del_Date,103) as Del_Date," +
                                  " CONVERT(nvarchar(20),NuDel_Date,103) as NuDel_Date," +
                                  " from Vw_Merchant_Fabric_QQ_REQ_225 where Key_number = '" + KeyNo + "'";
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                  CommandType.Text, StrSelect).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;

        }

        public static DataTable GetTNABuyerWiseAll(DateTime txtDate, string Compcode, string KeyNo)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] paramsToStore = new SqlParameter[2];

                paramsToStore[0] = new SqlParameter("@Date", SqlDbType.DateTime);
                paramsToStore[0].Value = txtDate;
                paramsToStore[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                paramsToStore[1].Size = 10;
                paramsToStore[1].Value = Compcode;


                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(),
                    CommandType.StoredProcedure, "USP_GET_T_AND_A_BuyerWiseAll", paramsToStore).Tables[0];
            }
            catch (Exception excp)
            {
            }
            return dt;
        }
        // *****************End Bachchan Changes *****************

    }
}






