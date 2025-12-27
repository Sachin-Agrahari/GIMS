using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Purchase_Update_AccessoryFlow_And_DeliveryUpdateion_AccFlow_DelUpdation_New : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        int RatePer = 0;

        GGWebService WService = new GGWebService();
        DataTable dt = new DataTable();
        dt = WService.GetPermissions("FABRIC RATE_DELIVERY UPDATION", Session["LoginName"].ToString());
        DataView Dv = dt.DefaultView;
        Dv.RowFilter = " PermissionName = 'SPECIAL RATE UPDATION' ";
        if (Dv.Count > 0)
        {
            RatePer = 1;
        }
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + RatePer + "');", true);

    }
    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string compcode, string UID, string Buyer, string PoNo, string Vendor, string Style,
        string Import, string All, string Merchant, string PINo)
    {
        string DP_Date = DateTime.Now.AddMonths(6).ToString("dd/MMM/yyyy");

        string str = "sp_SelectAccFlow_DelUpdation2 '" + DP_Date + "','" + compcode + "','" + UID + "','" + Buyer + "'";
        str += ",'" + PoNo.Trim() + "','" + DP_Date + "'";
        str += ",'" + Vendor + "','" + Style + "'," + Import + ",'" + All + "','" + Merchant + "','" + PINo + "'";

        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();

        Dictionary<string, object> row;

        foreach (DataRow Dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn Cols in dt.Columns)
            {
                row.Add(Cols.ColumnName, Dr[Cols]);
            }

            rows.Add(row);
        }

        return rows;

    }

    [WebMethod]
    public static List<Dictionary<string, object>> BindGridPopup(string compcode, string UID, string Buyer, string PoNo,
        string Vendor, string Style, string Import, string All, string Merchant, string PINo, string Process, string KeyNo, string Po_Date)
    {
        string DP_Date = DateTime.Now.AddMonths(6).ToString("dd/MMM/yyyy");

        string str = "";

        if (KeyNo != null)
        {
            //str = "sp_SelectAccFlow_DelUpdation3 '" + DP_Date + "','" + compcode + "','" + UID + "','" + Buyer + "','" + PoNo + "'";
            //str += " ,'" + DP_Date + "','" + Vendor + "','" + Style + "','','" + KeyNo + "'";
            str = "sp_SelectAccFlow_DelUpdation3 '" + DP_Date + "','" + compcode + "','" + UID + "','','" + PoNo + "'";
            str += " ,'" + DP_Date + "','" + Vendor + "','','" + All + "'";
        }
        else
        {
            //str = "sp_SelectAccFlow_DelUpdation3 '" + DP_Date + "','" + compcode + "','" + UID + "','" + Buyer + "','" + PoNo + "'";
            //str += ",'" + DP_Date + "','" + Vendor + "','" + Style + "','" + All + "'";

            str = "sp_SelectAccFlow_DelUpdation3 '" + DP_Date + "','" + compcode + "','" + UID + "','','" + PoNo + "'";
            str += ",'" + DP_Date + "','" + Vendor + "','" + Style + "','" + All + "'";
        }



        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();

        Dictionary<string, object> row;

        foreach (DataRow Dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn Cols in dt.Columns)
            {
                row.Add(Cols.ColumnName, Dr[Cols]);
            }

            rows.Add(row);
        }

        return rows;

    }

    [WebMethod]
    public static string SaveRecord(GridMaindata[] GridMaindata, string UserProfile, string Compcode, string LoginName, string UID, string QID, string Check)
    {

        string ChkPo_No = string.Empty, qry = string.Empty;
        string MainPONo = GridMaindata[0].PO_nO;
        string MainCompCode = GridMaindata[0].CompCode;
        string MainKeyNO = GridMaindata[0].Key_Number;
     
        string RetData = "0";
        int ret = 0, countUpdates = 0;

        foreach (GridMaindata Mainrow in GridMaindata.ToList())
        {
            RetData += 1;
            countUpdates += 1;
            decimal Old_Rate = Convert.ToDecimal(Mainrow.Old_Rate);

            if ((Mainrow.Item).Split(',').Length > 1)
            {
                Old_Rate = 0;
            }

            string BuyerName = (Mainrow.BuyerName).Replace("MACY`S MERC...", "MACY`S MERCHANDISING GROUP");

            string strLog = "";
            string str1 = "USP_CLOSE_PO '" + Mainrow.PO_nO + "', '" + BuyerName + "','" + Mainrow.LockFOCRate + "', '" + Mainrow.Item + "'";

            ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str1);

            if (UserProfile == "ADMIN")
            {
                strLog = " USP_LOG_COLLECTION_PO_NEW '" + LoginName + "', '" + HttpContext.Current.Request.Url.ToString() + "','" + DateTime.Now + "'";
                strLog += ",'" + HttpContext.Current.Request.UserHostAddress + "', '" + Mainrow.PO_nO + "', 'po Acc Close by Admin/ PO Admin'";
            }
            else
            {
                strLog = " USP_LOG_COLLECTION_PO_NEW '" + LoginName + "', '" + HttpContext.Current.Request.Url.ToString() + "','" + DateTime.Now + "'";
                strLog += ",'" + HttpContext.Current.Request.UserHostAddress + "', '" + Mainrow.PO_nO + "', 'po Acc Close by User'";
            }

            ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strLog);
        }

        return ret.ToString();
    }
    public class GridMaindata
    {
        public string PO_nO { get; set; }
        public string CompCode { get; set; }
        public string Key_Number { get; set; }
        public string Po_Date { get; set; }
        public string processwf { get; set; }
        public string process { get; set; }
        public string Punitid { get; set; }
        public string StyleID { get; set; }
        public string BuyerID { get; set; }
        public string QualityID { get; set; }
        public string ColorID { get; set; }
        public string PrintID { get; set; }
        public string ItemID { get; set; }
        public string Remark2 { get; set; }
        public string remarks { get; set; }
        public string ItemRemark { get; set; }
        public string PORemarks { get; set; }
        public string ItemWiseComment { get; set; }
        public string RevSup_EndDate { get; set; }
        public string RevStartDt { get; set; }
        public string ClosePO { get; set; }
        public string RateCheck { get; set; }
        public string Rate { get; set; }
        public string LockFOCRate { get; set; }
        public string Balance_Qty { get; set; }
        public string BuyerName { get; set; }
        public string Item { get; set; }
        public string Old_Rate { get; set; }

    }

    [WebMethod]
    public static string SaveRecord_Popup(GridMaindata_P[] GridMaindata_P, string UserProfile, string Compcode, string LoginName, string UID, string QID, string Check)
    {

        string ChkPo_No = string.Empty, qry = string.Empty;
        string MainPONo = GridMaindata_P[0].PO_nO;
        string MainCompCode = GridMaindata_P[0].CompCode;
        string RetData = "0";
        string str = "", str_Log = "";
        int ret = 0, ret_Log = 0, countUpdates = 0, RateChange = 0;
        foreach (GridMaindata_P Mainrow in GridMaindata_P.ToList())
        {
            RetData += 1;
            countUpdates += 1;

            decimal Old_Rate = Convert.ToDecimal(Mainrow.Old_Rate);

            if ((Mainrow.Item).Split(',').Length > 1)
            {
                Old_Rate = 0;
            }

            if (Mainrow.RevSup_EndDate != "")
            {
                str = "sP_UpdatePORevisionDate '" + Mainrow.PO_nO + "','" + Mainrow.BuyerName + "','" + Mainrow.Item + "','" + Mainrow.RevStartDt + "'";
                str += ",'" + Mainrow.RevSup_EndDate + "','" + Mainrow.RevStartDt + "','" + Mainrow.RevSup_EndDate + "','" + Mainrow.remarks + "'";
                str += ",'" + Check + "','" + Mainrow.Rate + "','','" + Mainrow.RevStartDt + "','" + Mainrow.RevSup_EndDate + "','" + Mainrow.Remark2 + "'";
                str += ",'" + Mainrow.Remark2 + "','" + Mainrow.CompCode + "','" + Mainrow.RateCheck + "'";
                str += ",'" + Old_Rate + "','" + Mainrow.LockFOCRate + "'";
            }
            else
            {
                str = "sP_UpdatePORevisionDate '" + Mainrow.PO_nO + "','" + Mainrow.BuyerName + "','" + Mainrow.Item + "','" + Mainrow.RevStartDt + "'";
                str += ",'" + Mainrow.RevSup_EndDate + "','" + Mainrow.RevStartDt + "'";
                str += ",'" + Mainrow.RevSup_EndDate + "','" + Mainrow.remarks + "','" + Check + "'";
                str += ",'" + Mainrow.Rate + "','','" + Mainrow.RevStartDt + "','" + Mainrow.RevSup_EndDate + "','" + Mainrow.Remark2 + "'";
                str += ",'" + Mainrow.Remark2 + "','" + Mainrow.CompCode + "','" + Mainrow.RateCheck + "'";
                str += ",'" + Old_Rate + "','" + Mainrow.LockFOCRate + "'";
            }

            ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

            #region SP_InsertLogCollectionPO

            if ((UserProfile == "ADMIN") || Mainrow.ClosePO == "Y")
            {
                str_Log = "SP_InsertLogCollectionPO '" + LoginName + "','" + HttpContext.Current.Request.Url.ToString() + "','" + HttpContext.Current.Request.UserHostAddress + "','" + Mainrow.PO_nO + "','" + "po Acc Date Revise by Admin/ PO Admin" + "'";
            }
            else
                str_Log = "SP_InsertLogCollectionPO '" + LoginName + "','" + HttpContext.Current.Request.Url.ToString() + "','" + HttpContext.Current.Request.UserHostAddress + "','" + Mainrow.PO_nO + "','" + "po Acc Date Revise by User" + "'";

            ret_Log = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Log);
            #endregion

            #region sp_UpdateClosePo
            string str_ClosePO = "sp_UpdateClosePo '" + Mainrow.PO_nO + "','" + Mainrow.BuyerName + "','" + Mainrow.Item + "','" + Mainrow.ClosePO + "'";
            int ret_ClosePO = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_ClosePO);
            #endregion
        }
        if (countUpdates > 0)
        {
            if (RateChange == 1)
            {
                string str_POLock = "Sp_PoLock '" + MainPONo + "' ,'" + MainCompCode + "','A'";
                str_POLock = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_POLock).ToString();
            }

        }



        return RetData;
    }
    public class GridMaindata_P
    {
        public string PO_nO { get; set; }
        public string CompCode { get; set; }
        public string Key_Number { get; set; }
        public string Po_Date { get; set; }
        public string processwf { get; set; }
        public string process { get; set; }
        public string Punitid { get; set; }
        public string StyleID { get; set; }
        public string BuyerID { get; set; }
        public string QualityID { get; set; }
        public string ColorID { get; set; }
        public string PrintID { get; set; }
        public string ItemID { get; set; }
        public string Remark2 { get; set; }
        public string remarks { get; set; }
        public string ItemRemark { get; set; }
        public string PORemarks { get; set; }
        public string ItemWiseComment { get; set; }
        public string RevSup_EndDate { get; set; }
        public string RevStartDt { get; set; }
        public string ClosePO { get; set; }
        public string RateCheck { get; set; }
        public string Rate { get; set; }
        public string LockFOCRate { get; set; }
        public string Balance_Qty { get; set; }
        public string Item1 { get; set; }
        //    public string buyer { get; set; }
        public string width { get; set; }


        public string BuyerName { get; set; }
        public string Item { get; set; }
        public string Old_Rate { get; set; }

    }
}