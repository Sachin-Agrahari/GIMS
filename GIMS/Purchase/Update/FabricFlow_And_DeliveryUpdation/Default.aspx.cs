using GIMS.Models;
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

public partial class Purchase_Update_FabricFlow_And_DeliveryUpdation_OldDefault_New : System.Web.UI.Page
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
        var Segment = "";
        if (Request.QueryString["Segment"] != null) {
            Segment = Request.QueryString["Segment"].ToString();
        }

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + RatePer + "','" + Segment + "');", true);
    }

    [WebMethod]
    public static List<Dictionary<string, object>> BindGrid(string compcode, string UID, string Buyer, string PoNo, string Vendor, string Style,
        string Import, string All, string Merchant, string PINo, string Segment, string DP_Date)
    {
       // string DP_Date = DateTime.Now.AddMonths(6).ToString("dd/MMM/yyyy");

        //  sp_SelectFabFlow_DelUpdation2 '11/Jul/2021','GG236','1019','','PI17-30182','11/Jul/2021','','',0,'Y','',''
        string str = "  sp_SelectFabFlow_DelUpdation2_test '" + DP_Date + "','" + compcode + "','" + UID + "','" + Buyer + "','" + PoNo + "','" + DP_Date + "'";
        str += ",'" + Vendor + "','" + Style + "'," + Import + "";
        str += ",'" + All + "','" + Merchant + "','" + PINo + "','" + Segment + "'";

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

        //if (All == "Y")
        //{
        //    All = "";
        //}

        string str = "";

        if (KeyNo != null && KeyNo != "")
        {
            str = " sp_SelectFabFlow_DelUpdation4 '" + DP_Date + "','" + compcode + "','" + UID + "','" + Buyer + "','','','','','" + Style + "'";
            str += " , '" + Process + "', '" + KeyNo + "'";
        }
        else if (Buyer == null || Buyer == "")
        {//" + Buyer + "" + Style + "
            str = "sp_SelectFabFlow_DelUpdation3 '" + DP_Date + "','" + compcode + "','" + UID + "','','" + PoNo + "'";
            str += ",'" + Po_Date + "','" + Vendor + "','', '" + All + "'";
        }
        else
        {
            str = " sp_SelectFabFlow_DelUpdation4 '" + DP_Date + "','" + compcode + "','" + UID + "','" + Buyer + "','','','','','" + Style + "'";
            str += ", '" + Process + "', '" + KeyNo + "'";
        }

        str = "sp_SelectFabFlow_DelUpdation3 '" + DP_Date + "','" + compcode + "','" + UID + "','','" + PoNo + "'";
        str += ",'" + Po_Date + "','" + Vendor + "','', '" + All + "'";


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

        string ChkPo_No = string.Empty, qry = string.Empty, Item = string.Empty;
        string MainPONo = GridMaindata[0].PO_nO;
        string MainCompCode = GridMaindata[0].CompCode;
        int RetData = 0;
        int Multiline = 0;
        int RateChange = 0;
        General objGen = new General();

        qry = " Select ISNULL(Max(TranNo),0) +1 from Po_FabLog";
        var TranNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, qry).ToString();

        foreach (GridMaindata Mainrow in GridMaindata.ToList())
        {
            if (!ChkPo_No.Contains(Mainrow.PO_nO))
            {
                qry = "Sp_PoLog '" + MainPONo + "','" + MainCompCode + "','Before','RateUpdation','" + LoginName + "','F','" + objGen.GetUserIP() + "','" + TranNo + "'  ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);
                ChkPo_No += MainPONo + ",";
            }
        }

        string IsSDate = "Yes";
        string IsEDate = "Yes";

        foreach (GridMaindata Mainrow in GridMaindata.ToList())
        {
            RetData += 1;
            Multiline = 0;
            Item = Mainrow.ItemID;
            if ((Mainrow.ItemID).Split(',').Length > 1)
            {
                Multiline = 1;
                Item = "";
            }
            if (Mainrow.Rate != Mainrow.OldRate)
            {
                RateChange = 1;
            }

            DateTime SDate = new DateTime();
            DateTime EDate = new DateTime();

            if (Mainrow.RevStartDt == "")
            {
                SDate = DateTime.Now;
                IsSDate = "No";

            }
            else
            {
                SDate = Convert.ToDateTime(Mainrow.RevStartDt);
            }

            if (Mainrow.RevSup_EndDate == "")
            {
                EDate = DateTime.Now;
                IsEDate = "No";
            }
            else
            {
                EDate = Convert.ToDateTime(Mainrow.RevSup_EndDate);

            }


            if ((Mainrow.ClosePO.ToUpper() == "TRUE"))
                Check = "2";

            string str = string.Empty, str_Log = string.Empty, LockFOCRate = string.Empty;
            int ret, ret_Log;

            if (Mainrow.LockFOCRate == "0")
                LockFOCRate = "N";
            else
                LockFOCRate = "Y";

            if (QID == "1")
            {

                str = "Update po_fab set Shrinkage='" + Mainrow.Shrinkage + "',Shrink_remarks='" + Mainrow.Shrink_remarks + "' where po_no='" + Mainrow.PO_nO + "'";
                str += " and CompCode='" + Mainrow.CompCode + "'";

                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                str_Log = "SP_InsertLogCollectionPO '" + LoginName + "','" + HttpContext.Current.Request.Url.ToString() + "','" + HttpContext.Current.Request.UserHostAddress + "','" + Mainrow.PO_nO + "','" + "po Fab Date Revise by User  Shrinkage Revised: " + Mainrow.remarks + "'";
                ret_Log = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Log);

            }
            else
            {

                if (Mainrow.RevSup_EndDate == "")
                {
                    str = "sp_UpdateFabFlow_AND_DelUpdation '" + Mainrow.PO_nO + "','" + Mainrow.BuyerID + "','" + Item + "','" + SDate.ToString("dd/MMM/yyyy") + "',";
                    str += "'" + EDate.ToString("dd/MMM/yyyy") + "','" + Mainrow.OldSup_StartDate + "','" + Mainrow.OldSup_EndDate + "','" + Mainrow.ItemRemark + "',";
                    str += "'" + Check + "','" + Mainrow.Rate + "','" + Mainrow.Balance_Qty + "','','" + IsSDate + "','" + IsEDate + "',";
                    str += "'" + Mainrow.Remark2.Replace("'", "`") + "','" + Mainrow.remarks.Replace("'", "`") + "','" + Mainrow.CompCode + "',";
                    str += "'" + Convert.ToInt32(Mainrow.RateCheck) + "','" + Mainrow.OldRate + "','" + LockFOCRate + "',''," + Multiline + "";
                }
                else
                {
                    str = "sp_UpdateFabFlow_AND_DelUpdation '" + Mainrow.PO_nO + "','" + Mainrow.BuyerID + "','" + Item + "','" + SDate.ToString("dd/MMM/yyyy") + "'";
                    str += ",'" + EDate.ToString("dd/MMM/yyyy") + "','" + Mainrow.RevStartDt + "','" + Mainrow.RevSup_EndDate + "','" + Mainrow.Remark2 + "'";
                    str += ",'" + Check + "','" + Mainrow.Rate + "','" + Mainrow.Balance_Qty + "','','" + IsSDate + "','" + IsEDate + "',";
                    str += "'" + Mainrow.Remark2.Replace("'", "`") + "','" + Mainrow.remarks.Replace("'", "`") + "','" + Mainrow.CompCode + "',";
                    str += "'" + Mainrow.RateCheck + "','" + Mainrow.OldRate + "','" + LockFOCRate + "',''," + Multiline + "";
                }

                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                if (Check != "2")
                {
                    if ((UserProfile == "ADMIN") || (Mainrow.ClosePO.ToUpper() == "TRUE"))
                    {
                        str_Log = "SP_InsertLogCollectionPO '" + LoginName + "','" + HttpContext.Current.Request.Url.ToString() + "','" + HttpContext.Current.Request.UserHostAddress + "','" + Mainrow.PO_nO + "','" + "po Fab Date Revise by Admin/ PO Admin" + "'";
                    }
                    else
                    {
                        str_Log = "SP_InsertLogCollectionPO '" + LoginName + "','" + HttpContext.Current.Request.Url.ToString() + "','" + HttpContext.Current.Request.UserHostAddress + "','" + Mainrow.PO_nO + "','" + "po Fab Date Revise by User" + "'";
                    }
                }
                else
                {
                    str_Log = "SP_InsertLogCollectionPO '" + LoginName + "','" + HttpContext.Current.Request.Url.ToString() + "','" + HttpContext.Current.Request.UserHostAddress + "','" + Mainrow.PO_nO + "','" + "po Close by User" + "'";
                }
                ret_Log = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Log);

                string str_ClosePO = "sp_UpdatePOCloseFab '" + Mainrow.PO_nO + "','" + Mainrow.BuyerID + "','" + Item + "','" + Mainrow.ClosePO + "' ";
                int ret_ClosePO = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_ClosePO);

            }

        }
        ChkPo_No = "";
        foreach (GridMaindata Mainrow in GridMaindata.ToList())
        {
            if (!ChkPo_No.Contains(Mainrow.PO_nO))
            {
                qry = "Sp_PoLog '" + MainPONo + "','" + MainCompCode + "','After','RateUpdation','" + LoginName + "','F','" + objGen.GetUserIP() + "','" + TranNo + "'   ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);
                ChkPo_No += MainPONo + ",";
            }
        }

        if (RetData > 0)
        {
            if (RateChange == 1)
            {
                string str_POLock = "Sp_PoLock '" + MainPONo + "' ,'" + MainCompCode + "','F'";
                str_POLock = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_POLock).ToString();
            }
        }

        return RetData.ToString();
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
        public string Shrinkage { get; set; }
        public string Shrink_remarks { get; set; }
        public string Item1 { get; set; }
        public string OldRate { get; set; }
        public string OldSup_StartDate { get; set; }
        public string OldSup_EndDate { get; set; }

    }

    [WebMethod]
    public static string SaveRecord_Popup(GridMaindata_P[] GridMaindata_P, string UserProfile, string Compcode, string LoginName, string UID, string QID, string Check)
    {

        string ChkPo_No = string.Empty, qry = string.Empty;
        string MainPONo = GridMaindata_P[0].PO_nO;
        string MainCompCode = GridMaindata_P[0].CompCode;
        int RetData = 0;
        int Multiline = 0;
        int RateChange = 0;

        foreach (GridMaindata_P Mainrow in GridMaindata_P.ToList())
        {
            if (!ChkPo_No.Contains(Mainrow.PO_nO))
            {
                qry = "Sp_PoLog '" + MainPONo + "','" + MainCompCode + "','Before','RateUpdation','" + LoginName + "','F' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);
                ChkPo_No += MainPONo + ",";
            }
        }

        string IsSDate = "Yes";
        string IsEDate = "Yes";

        foreach (GridMaindata_P Mainrow in GridMaindata_P.ToList())
        {
            RetData += 1;
            Multiline = 0;
            //if ((Mainrow.Item1).Split(',').Length > 1)
            //{
            //    Multiline = 1;
            //}
            if (Mainrow.Rate != Mainrow.OldRate)
            {
                RateChange = 1;
            }

            DateTime SDate = new DateTime();
            DateTime EDate = new DateTime();

            if (Mainrow.RevStartDt == "")
            {
                SDate = DateTime.Now;
                IsSDate = "No";

            }
            else
            {
                SDate = Convert.ToDateTime(Mainrow.RevStartDt);
            }

            if (Mainrow.RevSup_EndDate == "")
            {
                EDate = DateTime.Now;
                IsEDate = "No";
            }
            else
            {
                EDate = Convert.ToDateTime(Mainrow.RevSup_EndDate);

            }


            if ((Mainrow.ClosePO.ToUpper() == "TRUE"))
                Check = "2";

            string str = string.Empty, str_Log = string.Empty, LockFOCRate = string.Empty;
            int ret, ret_Log;

            if (Mainrow.LockFOCRate == "0")
                LockFOCRate = "N";
            else
                LockFOCRate = "Y";

            if (QID == "1")
            {

                str = "Update po_fab set Shrinkage='" + Mainrow.Shrinkage + "',Shrink_remarks='" + Mainrow.Shrink_remarks + "' where po_no='" + Mainrow.PO_nO + "'";
                str += " and CompCode='" + Mainrow.CompCode + "'";

                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                str_Log = "SP_InsertLogCollectionPO '" + LoginName + "','" + HttpContext.Current.Request.Url.ToString() + "','" + HttpContext.Current.Request.UserHostAddress + "','" + Mainrow.PO_nO + "','" + "po Fab Date Revise by User  Shrinkage Revised: " + Mainrow.remarks + "'";
                ret_Log = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Log);

            }
            else
            {

                if (Mainrow.RevSup_EndDate == "")
                {
                    str = "sp_UpdateFabFlow_AND_DelUpdation '" + Mainrow.PO_nO + "','" + Mainrow.buyer + "','" + Mainrow.ItemID + "','" + SDate.ToString("dd/MMM/yyyy") + "',";
                    str += "'" + EDate.ToString("dd/MMM/yyyy") + "','" + Mainrow.OldSup_StartDate + "','" + Mainrow.OldSup_EndDate + "','" + Mainrow.ItemRemark + "',";
                    str += "'" + Check + "','" + Mainrow.Rate + "','" + Mainrow.Balance_Qty + "','" + Mainrow.StyleID + "','" + IsSDate + "','" + IsEDate + "',";
                    str += "'" + Mainrow.Remark2.Trim().Replace("'", "`") + "','" + Mainrow.remarks.Trim().Replace("'", "`") + "','" + Mainrow.CompCode + "',";
                    str += "'" + Convert.ToInt32(Mainrow.RateCheck) + "','" + Mainrow.OldRate + "','" + LockFOCRate + "','" + Mainrow.width + "'," + Multiline + "";
                }
                else
                {
                    str = "sp_UpdateFabFlow_AND_DelUpdation '" + Mainrow.PO_nO + "','" + Mainrow.buyer + "','" + Mainrow.ItemID + "','" + SDate.ToString("dd/MMM/yyyy") + "'";
                    str += ",'" + EDate.ToString("dd/MMM/yyyy") + "','" + Mainrow.RevStartDt + "','" + Mainrow.RevSup_EndDate + "','" + Mainrow.Remark2 + "'";
                    str += ",'" + Check + "','" + Mainrow.Rate + "','" + Mainrow.Balance_Qty + "','" + Mainrow.StyleID + "','" + IsSDate + "','" + IsEDate + "',";
                    str += "'" + Mainrow.Remark2.Trim().Replace("'", "`") + "','" + Mainrow.remarks.Trim().Replace("'", "`") + "','" + Mainrow.CompCode + "',";
                    str += "'" + Mainrow.RateCheck + "','" + Mainrow.OldRate + "','" + LockFOCRate + "','" + Mainrow.width + "'," + Multiline + "";
                }

                ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

                if (Check != "2")
                {
                    if ((UserProfile == "ADMIN") || (Mainrow.ClosePO.ToUpper() == "TRUE"))
                    {
                        str_Log = "SP_InsertLogCollectionPO '" + LoginName + "','" + HttpContext.Current.Request.Url.ToString() + "','" + HttpContext.Current.Request.UserHostAddress + "','" + Mainrow.PO_nO + "','" + "po Fab Date Revise by Admin/ PO Admin" + "'";
                    }
                    else
                    {
                        str_Log = "SP_InsertLogCollectionPO '" + LoginName + "','" + HttpContext.Current.Request.Url.ToString() + "','" + HttpContext.Current.Request.UserHostAddress + "','" + Mainrow.PO_nO + "','" + "po Fab Date Revise by User" + "'";
                    }
                }
                else
                {
                    str_Log = "SP_InsertLogCollectionPO '" + LoginName + "','" + HttpContext.Current.Request.Url.ToString() + "','" + HttpContext.Current.Request.UserHostAddress + "','" + Mainrow.PO_nO + "','" + "po Close by User" + "'";
                }
                ret_Log = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Log);

                string str_ClosePO = "sp_UpdatePOCloseFab '" + Mainrow.PO_nO + "','" + Mainrow.buyer + "','" + Mainrow.ItemID + "','" + Mainrow.ClosePO + "' ";
                int ret_ClosePO = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_ClosePO);

            }

        }

        foreach (GridMaindata_P Mainrow in GridMaindata_P.ToList())
        {
            if (!ChkPo_No.Contains(Mainrow.PO_nO))
            {
                qry = "Sp_PoLog '" + MainPONo + "','" + MainCompCode + "','After','RateUpdation','" + LoginName + "','F' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);
                ChkPo_No += MainPONo + ",";
            }
        }

        if (RetData > 0)
        {
            if (RateChange == 1)
            {
                string str_POLock = "Sp_PoLock '" + MainPONo + "' ,'" + MainCompCode + "','F'";
                str_POLock = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_POLock).ToString();
            }
        }

        //string ChkPo_No = string.Empty, qry = string.Empty;
        //string MainPONo = GridMaindata_P[0].PO_nO;
        //string MainCompCode = GridMaindata_P[0].CompCode;
        //string RetData = "0";
        //string str = "", str_Log = "";
        //int ret = 0, ret_Log = 0;
        //foreach (GridMaindata_P Mainrow in GridMaindata_P.ToList())
        //{
        //    RetData += 1;

        //    if (!ChkPo_No.Contains(Mainrow.PO_nO))
        //    {
        //        qry = "Sp_PoLog '" + Mainrow.PO_nO + "','" + Mainrow.CompCode + "','Before','RateUpdation','" + LoginName + "','F' ";
        //        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);
        //        ChkPo_No += Mainrow.PO_nO + ",";

        //    }

        //    if (QID == "1")
        //    {

        //        str = "Update po_fab set Shrinkage='" + Mainrow.Shrinkage + "',Shrink_remarks='" + Mainrow.Shrink_remarks + "'";
        //        str += " WHERE po_fab.ID IN (SELECT ID FROM VIEW_GET_ITEM_FOR_PO_CLOSE_FAB ";
        //        str += " WHERE (RTRIM(LTRIM(item)) = RTRIM(LTRIM('" + Mainrow.Item1 + "')) OR '" + Mainrow.Item1 + "'='')  ";
        //        str += "  AND RTRIM(LTRIM(Buyer)) = RTRIM(LTRIM('" + Mainrow.buyer + "')) AND PO_NO = '" + Mainrow.PO_nO + "' ";
        //        str += "  and (width = '" + Mainrow.width + "' or '" + Mainrow.width + "' = ''))";

        //        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

        //        str_Log = "SP_InsertLogCollectionPO '" + LoginName + "','" + HttpContext.Current.Request.Url.ToString() + "','" + HttpContext.Current.Request.UserHostAddress + "','" + Mainrow.PO_nO + "','" + "po Fab Date Revise by User  Shrinkage Revised: " + Mainrow.remarks + "'";
        //        ret_Log = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Log);

        //    }
        //    else
        //    {

        //        str = "Update po_fab set Shrinkage='" + Mainrow.Shrinkage + "',Shrink_remarks='" + Mainrow.Shrink_remarks + "' where po_no='" + Mainrow.PO_nO + "' and CompCode='" + Mainrow.CompCode + "'";
        //        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

        //        str_Log = "SP_InsertLogCollectionPO '" + LoginName + "','" + HttpContext.Current.Request.Url.ToString() + "','" + HttpContext.Current.Request.UserHostAddress + "','" + Mainrow.PO_nO + "','" + "po Fab Date Revise by User  Shrinkage Revised: '" + Mainrow.Shrinkage + "'";

        //        ret_Log = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Log);

        //        if (Mainrow.RevSup_EndDate != "")
        //        {
        //            str = "sp_UpdateFabFlow_AND_DelUpdation '" + Mainrow.PO_nO + "','" + Mainrow.BuyerID + "','" + Mainrow.ItemID + "','" + Mainrow.RevStartDt + "',";
        //            str += "'" + Mainrow.RevSup_EndDate + "','" + Mainrow.RevStartDt + "','" + Mainrow.RevSup_EndDate + "','" + Mainrow.ItemRemark + "',";
        //            str += "'" + Check + "','" + Mainrow.Rate + "','" + Mainrow.Balance_Qty + "','','" + Mainrow.RevStartDt + "','" + Mainrow.RevSup_EndDate + "',";
        //            str += "'" + Mainrow.remarks + "','" + Mainrow.Remark2 + "','" + Mainrow.CompCode + "',";
        //            str += "'" + Convert.ToInt32(Mainrow.RateCheck) + "','" + Mainrow.Rate + "','" + Mainrow.LockFOCRate + "',''," + Mainrow.ItemID + "";
        //        }
        //        else
        //        {
        //            str = "sp_UpdateFabFlow_AND_DelUpdation '" + Mainrow.PO_nO + "','" + Mainrow.BuyerID + "','" + Mainrow.ItemID + "','" + Mainrow.RevStartDt + "'";
        //            str += ",'" + Mainrow.RevStartDt + "','" + Mainrow.RevStartDt + "','" + Mainrow.RevSup_EndDate + "','" + Mainrow.Remark2 + "'";
        //            str += ",'" + Check + "','" + Mainrow.Rate + "','" + Mainrow.Balance_Qty + "','','" + Mainrow.RevStartDt + "','" + Mainrow.RevSup_EndDate + "',";
        //            str = "'" + Mainrow.Remark2 + "','" + Mainrow.Remark2 + "','" + Mainrow.CompCode + "',";
        //            str = "'" + Mainrow.RateCheck + "','" + Mainrow.Rate + "','" + Mainrow.LockFOCRate + "',''," + Mainrow.ItemID + "";
        //        }

        //        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str);

        //        if (Check != "2")
        //        {
        //            if ((UserProfile == "ADMIN") || (Mainrow.ClosePO.ToUpper() == "TRUE"))
        //            {
        //                str_Log = "SP_InsertLogCollectionPO '" + LoginName + "','" + HttpContext.Current.Request.Url.ToString() + "','" + HttpContext.Current.Request.UserHostAddress + "','" + Mainrow.PO_nO + "','" + "po Fab Date Revise by Admin/ PO Admin" + "'";
        //            }
        //            else
        //            {
        //                str_Log = "SP_InsertLogCollectionPO '" + LoginName + "','" + HttpContext.Current.Request.Url.ToString() + "','" + HttpContext.Current.Request.UserHostAddress + "','" + Mainrow.PO_nO + "','" + "po Fab Date Revise by User" + "'";
        //            }
        //        }
        //        else
        //        {
        //            str_Log = "SP_InsertLogCollectionPO '" + LoginName + "','" + HttpContext.Current.Request.Url.ToString() + "','" + HttpContext.Current.Request.UserHostAddress + "','" + Mainrow.PO_nO + "','" + "po Close by User" + "'";
        //        }
        //        ret_Log = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_Log);

        //        string str_ClosePO = "sp_UpdatePOCloseFab '" + Mainrow.PO_nO + "','" + Mainrow.BuyerID + "','" + Mainrow.ItemID + "','" + Mainrow.ClosePO + "' ";
        //        int ret_ClosePO = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_ClosePO);
        //        if (!ChkPo_No.Contains(Mainrow.PO_nO))
        //        {
        //            qry = "Sp_PoLog '" + MainPONo + "','" + MainCompCode + "','After','RateUpdation','" + LoginName + "','F' ";
        //            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, qry);
        //            ChkPo_No += MainPONo + ",";
        //        }

        //    }

        //}


        //string str_POLock = "Sp_PoLock '" + MainPONo + "' ,'" + MainCompCode + "','F'";
        //str_POLock = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str_POLock).ToString();

        return RetData.ToString();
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
        public string buyer { get; set; }
        public string width { get; set; }
        public string Shrinkage { get; set; }
        public string Shrink_remarks { get; set; }
        public string OldRate { get; set; }
        public string OldSup_StartDate { get; set; }
        public string OldSup_EndDate { get; set; }

    }
}