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
    public class PTY_MTData
    {
        string conStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        public tblPTY_MT GetPartyDetail(int partyid)
        {
            string str = " Select * from PTY_MT where id ='" + partyid + "' ";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

            tblPTY_MT _ptymt = new tblPTY_MT();
            foreach (DataRow row in dt.Rows)
            {
                _ptymt = new tblPTY_MT();

                _ptymt.id = CommonModule.ConvertStringToInt(row["id"].ToString());
                _ptymt.Name = row["Name"].ToString();
                _ptymt.Alias = row["Alias"].ToString();
                _ptymt.MSME_No = row["MSME_No"].ToString();
                _ptymt.Category = row["Category"].ToString();
            }
            return _ptymt;
        }
        public void UpdatePartyMSME(int partyid,string MSME_No,string Category)
        {
            string str = " update PTY_MT Set MSME_No='"+ MSME_No + "',Category='" + Category + "'  where id ='" + partyid + "' ";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

        }


        #region PartyMaster
        public DataSet GetMaster()
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Action", "GetMaster");
            DataSet ds = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_Party", param);
            return ds;
        }

        public List<tblPTY_MT> ViewPartyMaster(int page = 1, string searchQuery = "")
        {
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Action", "GetParty");
            param[1] = new SqlParameter("@Search", searchQuery);
            param[2] = new SqlParameter("@PageNumber", page);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_Party", param).Tables[0];
            List<tblPTY_MT> _parts = new List<tblPTY_MT>();
            foreach (DataRow dr in dt.Rows)
            {
                _parts.Add(new tblPTY_MT
                {
                    Name = dr["NAME"].ToString(),
                    Alias = dr["Alias"].ToString(),
                    Type = dr["TYPE"].ToString(),
                    GSTNo = dr["GST_No"].ToString(),
                    PartyID = Convert.ToInt32(dr["Id"]),
                    TotalCount = Convert.ToInt32(dr["TotalCount"]),
                });
            }
            return _parts;
        }

        public string ManageParty(tblPTY_MT PartyData)
        {
            string ReturnValue = "";
            SqlParameter[] param = new SqlParameter[34];
            param[0] = new SqlParameter("@Action", "ManageParty");
            param[1] = new SqlParameter("@ReturnID", SqlDbType.Int);
            param[2] = new SqlParameter("@NAME", PartyData.Name);
            param[3] = new SqlParameter("@Alias", PartyData.Alias);
            param[4] = new SqlParameter("@ADDRESS_1", PartyData.FirstAddress);
            param[5] = new SqlParameter("@ADDRESS_2", PartyData.SecondAddress);
            param[6] = new SqlParameter("@ADDRESS_3", PartyData.ThirdAddress);
            param[7] = new SqlParameter("@ADDRESS_4", PartyData.FourthAddress);
            param[8] = new SqlParameter("@City", PartyData.City);
            param[9] = new SqlParameter("@State", PartyData.State);
            param[10] = new SqlParameter("@Country", PartyData.Country);
            param[11] = new SqlParameter("@TELEPHONE", PartyData.Telephone);
            param[12] = new SqlParameter("@PREMISES", PartyData.Premises);
            param[13] = new SqlParameter("@STORE", PartyData.Store);
            param[14] = new SqlParameter("@BUYING_HOUSE", PartyData.BuyingHouse);
            param[15] = new SqlParameter("@ST_no", PartyData.StNo);
            param[16] = new SqlParameter("@POSTAL_CODE", PartyData.PostalCode);
            param[17] = new SqlParameter("@Sample_Flag", PartyData.SampleFlag);
            param[18] = new SqlParameter("@Inc_Cost", PartyData.IncCost);
            param[19] = new SqlParameter("@UnitInterTransfer", PartyData.UnitInterTransfer);
            param[20] = new SqlParameter("@mvRec_bill", PartyData.MvRecBill);
            param[21] = new SqlParameter("@IE_Party", PartyData.IEParty);
            param[22] = new SqlParameter("@IssueChk", PartyData.IssueCheck);
            param[23] = new SqlParameter("@GST_No", PartyData.GSTNo);
            param[24] = new SqlParameter("@Exclude_ITC4", PartyData.ITC);
            param[25] = new SqlParameter("@Local_Sale", PartyData.LocalSale);
            param[26] = new SqlParameter("@Prod_Sample", PartyData.ProduceSample);
            param[27] = new SqlParameter("@Sampling", PartyData.Sampling);
            param[28] = new SqlParameter("@MSME_No", PartyData.MSME_No);
            param[29] = new SqlParameter("@PImport", PartyData.PImport);
            param[30] = new SqlParameter("@Category", PartyData.Category);
            param[31] = new SqlParameter("@TYPE", PartyData.PartyType);
            param[32] = new SqlParameter("@PartyID", PartyData.PartyID);
            param[33] = new SqlParameter("@ReturnValue", SqlDbType.VarChar, 100);
            param[1].Direction = ParameterDirection.Output;
            param[33].Direction = ParameterDirection.Output;
            int result = SqlHelper.ExecuteNonQuery(conStr, CommandType.StoredProcedure, "Proc_Party", param);
            int PtyID = Convert.ToInt32(param[1].Value);
            ReturnValue = param[33].Value.ToString();
            if (result != -1 && PartyData.Type != null)
            {
                string res = "";
                string[] Types = PartyData.Type.Split(',');
                foreach (string i in Types)
                {
                    SqlParameter[] param1 = new SqlParameter[3];
                    param1[0] = new SqlParameter("@Action", "ManageTypeData");
                    param1[1] = new SqlParameter("@PTY_MTID", PtyID);
                    param1[2] = new SqlParameter("@TYPE", i);
                    int re = SqlHelper.ExecuteNonQuery(conStr, CommandType.StoredProcedure, "Proc_Party", param1);
                    res = param1[1].Value.ToString();
                }
                return ReturnValue;
            }
            else
            {
                return ReturnValue;
            }
        }

        public DataTable SetPartyData(int PartyID)
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Action", "SetPartyData");
            param[1] = new SqlParameter("@PartyID", PartyID);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_Party", param).Tables[0];
            return dt;
        }
        #endregion PartyMaster
    }
}