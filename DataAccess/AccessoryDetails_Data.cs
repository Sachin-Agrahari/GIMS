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
    public class AccessoryDetails_Data
    {
        string conStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        public List<En_Accessory> GetAccessoryDetails(string Key_Number, int StyleID,int Per)
        {

            DataTable Dt = new DataTable();
            string compcode = HttpContext.Current.Session["CookieConnection"].ToString();
            string str = "Sp_Accessory_Details '" + Key_Number + "'," + StyleID + "," + Per + "";
            Dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

           // System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            List<En_Accessory> _AccessoryDetails = new List<En_Accessory>();

            foreach (DataRow dr in Dt.Rows)
            {
                En_Accessory StKey = new En_Accessory();
                StKey.Key_number = dr["Key_number"].ToString();
            //  StKey.BuyerName = dr["BuyerName"].ToString();
                StKey.StyleNo = dr["StyleNo"].ToString();
                StKey.Accessory = dr["Accessory"].ToString();
                StKey.Type = dr["Type"].ToString();
                StKey.UOM = dr["Units"].ToString();
                StKey.BOQty = Convert.ToSingle(dr["Bo_QTY"].ToString());
                StKey.Required_QTY = Convert.ToSingle(dr["Required_QTY"].ToString());
                StKey.Req_Qty = Convert.ToSingle(dr["Req_Qty"].ToString());
                StKey.PO_Qty = Convert.ToSingle(dr["PO_Qty"].ToString());
                StKey.Grn_Qty = Convert.ToSingle(dr["Grn_Qty"].ToString());
                StKey.Extra_As_per_grn = Convert.ToSingle(dr["Extra_As_per_grn"].ToString());
                StKey.Extra_Required_Based_on_5_percent = Convert.ToSingle(dr["Extra_Required_Based_on_5_percent"].ToString());
                _AccessoryDetails.Add(StKey);
            }
            return _AccessoryDetails;

        }

        #region Accessory

        public DataTable BindUOM()
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Action", "GetUOM");
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_OL_Accessory", param).Tables[0];
            return dt;
        }

        public DataTable BindAccessoryData()
        {
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Action", "BindAccessoryData");
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_OL_Accessory", param).Tables[0];
            return dt;
        }

        public string ManageAccessory(En_Accessory AccessoryData, string UserName, string TranIP)
        {
            SqlParameter[] param = new SqlParameter[22];
            if (AccessoryData.AccessoryID != 0)
            {
                param[0] = new SqlParameter("@Action", "ManageEditAccessory");
            }
            else
            {
                param[0] = new SqlParameter("@Action", "ManageAccessory");
            }
            param[1] = new SqlParameter("@Accessory", AccessoryData.Accessory);
            param[2] = new SqlParameter("@AliasName", AccessoryData.AliasName);
            param[3] = new SqlParameter("@GroupCat", AccessoryData.GroupCat);
            param[4] = new SqlParameter("@ValidUOM", AccessoryData.ValidUOM);
            param[5] = new SqlParameter("@POExtra", AccessoryData.POExtra);
            param[6] = new SqlParameter("@GRNExtra", AccessoryData.GRNExtra);
            param[7] = new SqlParameter("@Decimals", AccessoryData.Decimals);
            param[8] = new SqlParameter("@Group", AccessoryData.Group);
            param[9] = new SqlParameter("@LedgerGroup", AccessoryData.LedgerGroup.Replace(",", ""));
            param[10] = new SqlParameter("@Local", AccessoryData.Local);
            param[11] = new SqlParameter("@Imported", AccessoryData.Imported);
            param[12] = new SqlParameter("@Dyed", AccessoryData.Dyed);
            param[13] = new SqlParameter("@ReturnValue", SqlDbType.VarChar, 100);
            param[14] = new SqlParameter("@BudGroup", AccessoryData.BudGroup);
            param[15] = new SqlParameter("@BudgetGroup", AccessoryData.BudgetGroup);
            param[16] = new SqlParameter("@StockValuation", AccessoryData.StockValuation);
            param[17] = new SqlParameter("@IEItem", AccessoryData.IEItem);
            param[18] = new SqlParameter("@UserName", UserName);
            param[19] = new SqlParameter("@UOM", AccessoryData.UOM);
            param[20] = new SqlParameter("@AccessoryID", AccessoryData.AccessoryID);
            param[21] = new SqlParameter("@TranIP", TranIP);
            param[13].Direction = ParameterDirection.Output;
            int result = SqlHelper.ExecuteNonQuery(conStr, CommandType.StoredProcedure, "Proc_OL_Accessory", param);
            string res = param[13].Value.ToString();
            return res;
        }

        public List<En_Accessory> ViewAccessoryMaster(int page = 1, string searchQuery = "")
        {
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@Action", "GetAccessory");
            param[1] = new SqlParameter("@Search", searchQuery);
            param[2] = new SqlParameter("@PageNumber", page);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_OL_Accessory", param).Tables[0];
            List<En_Accessory> _parts = new List<En_Accessory>();
            foreach (DataRow dr in dt.Rows)
            {
                _parts.Add(new En_Accessory
                {
                    Accessory = dr["ACCESSORY"].ToString(),
                    UOM = dr["UOM"].ToString(),
                    ValidUOM = dr["VALIDUOM"].ToString(),
                    Decimals = Convert.ToInt32(dr["DECIMALS"]),
                    AccessoryID = Convert.ToInt32(dr["ID"]),
                    TotalCount = Convert.ToInt32(dr["TotalCount"]),
                });
            }
            return _parts;
        }

        public DataTable SetAccessoryData(string AccessoryID)
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Action", "SetaccessoryData");
            param[1] = new SqlParameter("@AccessoryID", AccessoryID);
            DataTable dt = SqlHelper.ExecuteDataset(conStr, CommandType.StoredProcedure, "Proc_Ol_Accessory", param).Tables[0];
            return dt;
        }

        #endregion Accessory

    }
}