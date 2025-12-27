using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_New_Entry_Order_Production_Order_Style_Wise_Entry_ProductionOrderNew : System.Web.UI.Page
{
    #region Global Variable
    public static string Compcode { get; set; }
    public static string DeptId { get; set; }
    public static string Date { get; set; }
    public static string Key_Number { get; set; }
    public static string Buyer { get; set; }
    public static string Mode { get; set; }
    public static string SizeType { get; set; }
    public static string StyleID { get; set; }
    public static string LoginName { get; set; }
    public static string Premises { get; set; }
    public static string Dept { get; set; }
    public static string SessionExp { get; set; }
    public static string TimeChecknew { get; set; }
    public static string softUserName { get; set; }
    public static string ProcessNameChange { get; set; }
    public static string Jobber { get; set; }
    public static string ChallanNo { get; set; }
    #endregion

    #region Load  event
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                string RecCounter = "0";
                if (Session.Count == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expired.Please Re-Login ...')", true);
                    return;
                }

                Mode = Request.QueryString["edit"].ToString();
                DeptId = Request.QueryString["dept"].ToString();
                ProcessNameChange = Request.QueryString["ProcessName"].ToString();
                Premises = Request.QueryString["Premises"].ToString();
                Compcode = Request.QueryString["Premises"].ToString();

                string SelectMultiRequiredfor = "";

                if (Request.QueryString["challanNo"] != null)
                {
                    ChallanNo = Request.QueryString["challanNo"].ToString();
                    string str = "";// "Select COUNT(*) COUNTRec from Production where orderNo='" + ChallanNo + "'";

                    str = " Select Count(*) COUNTRec from ( ";
                    str += " Select id from Production where orderNo='" + ChallanNo + "' ";
                    str += "  Union all ";
                    str += " Select id from issueF where Po_no  ='" + ChallanNo + "' ";
                    str += "  ) m";
                    RecCounter = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
                    RecCounter = "0";

                    str = " Select max(isnull(MaterialRequireFor,'')) MaterialRequireFor,EOD.KEY_NUMBER,EOD.Style from Production P left join Export_Order_Detail EOD on P.Edpno = EOD.EDP_NUMBER where P.Ch_Ord_No ='" + ChallanNo + "' Group by EOD.KEY_NUMBER,EOD.Style ";
                    DataTable dtChallan = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                    foreach(DataRow row in dtChallan.Rows)
                    {
                        SelectMultiRequiredfor = row["MaterialRequireFor"].ToString();
                        StyleID = row["Style"].ToString();
                        Key_Number = row["KEY_NUMBER"].ToString();
                    }
                    
                }
                else
                {
                    StyleID = Request.QueryString["StyleID"].ToString();
                    Key_Number = Request.QueryString["KeyNo"].ToString();
                    Date = Request.QueryString["Date"].ToString();
                }

                string MultiRequiredfor = " Select isnull(MultiRequiredfor,0)  from JOBCODE where Code = 2";
                MultiRequiredfor = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, MultiRequiredfor).ToString();





                softUserName = Request.UserHostAddress;
                LoginName = Session["LoginName"].ToString();
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Mode + "','" + DeptId + "','"
                    + ProcessNameChange + "','" + Premises + "','" + ChallanNo + "','" + StyleID + "','" + Key_Number + "','" + Date + "','"
                    + Compcode + "','" + softUserName + "','" + LoginName + "','" + RecCounter + "','" + MultiRequiredfor + "','" + SelectMultiRequiredfor + "');", true);

            }
            catch (Exception EE)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert(" + EE + ")", true);
                return;
            }
        }
    }
    #endregion

    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> GetProdOrder(string BuyerID, string Key_Number, string StyleID, string DEP_ID, string Ch_date, string ChallanNo, string PREMISES)
    {
        DataTable dt = null;

        if (Mode.Trim().ToUpper() == "ADD")
        {
            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@chOrderDate", SqlDbType.VarChar);
            param[0].Value = Ch_date;
            param[1] = new SqlParameter("@processId", SqlDbType.VarChar);
            param[1].Value = DEP_ID;
            param[2] = new SqlParameter("@StyleId", SqlDbType.VarChar);
            param[2].Value = StyleID;
            param[3] = new SqlParameter("@loginPremises", SqlDbType.VarChar);
            param[3].Value = PREMISES;
            param[4] = new SqlParameter("@key_number", SqlDbType.VarChar);
            param[4].Value = Key_Number;

            if (DateTime.Now > Convert.ToDateTime("16-May-2019"))
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()
                    , CommandType.StoredProcedure, "sp_SelectOrderDetail_new_new", param).Tables[0];
            else
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString()
                    , CommandType.StoredProcedure, "sp_SelectOrderDetail_new", param).Tables[0];
        }
        else
        {
            string str = "sp_SelectUpdateOrder " + ChallanNo + ",'" + DEP_ID + "'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        }

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
                if (col.Caption == "EDP_NUMBER")
                {

                }
            }

            rows.Add(row);
        }

        return rows;
    }
    #endregion

    #region Time check & Holiday Check
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CGetTimeCheck[] DatetimeCheck(string Dept, string Compcode)
    {
        CommanClass commanclass = new CommanClass();
        List<CGetTimeCheck> details = new List<CGetTimeCheck>();
        DataTable dt = commanclass.GetTimeCheckOthers(Dept, Compcode);

        DateTime CDate = new DateTime();
        if (dt.Rows.Count > 0)
        {
            CGetTimeCheck pre = new CGetTimeCheck();

            if (dt.Rows[0]["TimeCheck_Others"].ToString().ToUpper() == "Y")
            {
                CDate = DateTime.Now.AddDays(-(int.Parse(dt.Rows[0]["AddDays"].ToString())));

            }
            pre.CurrDate = dt.Rows[0]["AddDays"].ToString();
            details.Add(pre);

        }
        return details.ToArray(); ;

    }
    public class CGetTimeCheck
    {
        public string CurrDate { get; set; }
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string chkHoliday(string CDate1)
    {

        DateTime CDate = Convert.ToDateTime(CDate1);
        CommanClass commanclass = new CommanClass();
        string holidays = string.Empty;
        holidays = commanclass.GetHoliDays(CDate.ToString("dd-MMM-yyyy"));
        //if (holidays != "")
        //{
        //    DataTable dtholi = commanclass.HoliDays(CDate.ToString("dd-MMM-yyyy"));
        //    if (dtholi.Rows.Count > 0)
        //    {

        //        CDate = CDate.AddDays(-1);
        //        chkHoliday(CDate.ToString());
        //    }
        //}    
        string HoliDayFlag = "0";

        if (holidays == "")
        {
            HoliDayFlag = "1";
        }
        else
        {
            HoliDayFlag = "0";
        }

        return HoliDayFlag.ToString();
    }
    #endregion
    #region Change Party
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ChangeParty(string ChallanNo, string PartyID)
    {
        string UpdateMsg = string.Empty;
        string str = string.Empty;
        str = "ChangePartyProdDoc '" + ChallanNo + "','" + PartyID + "' ";
        UpdateMsg = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return UpdateMsg.ToString();
    }
    #endregion
    #region Bind Buyer Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CBUyerName[] GetdBuyer(string BuyerID, string Key_Number, string StyleID, string dept)
    {
        List<CBUyerName> details = new List<CBUyerName>();

        CommanClass commanclass = new CommanClass();
        string Buyername = commanclass.GetBuyerName(BuyerID);
        string DelDate = commanclass.GetDeliveryDateFun(Key_Number);
        string StyleName = commanclass.GetStyleName(StyleID);
        DataTable dt = commanclass.GetQuantity(dept, StyleID, Compcode, Key_Number);

        CBUyerName Byer = new CBUyerName();
        Byer.ByNAME = Buyername;
        Byer.DelDate = DelDate;
        Byer.StyleName = StyleName;

        Byer.BOQuantity = dt.Rows[0]["BOQuantity"].ToString();
        Byer.OrderQty = dt.Rows[0]["OrderQty"].ToString();
        Byer.BalQty = dt.Rows[0]["BalQty"].ToString();

        details.Add(Byer);
        return details.ToArray();
    }
    public class CBUyerName
    {
        public string ByNAME { get; set; }
        public string DelDate { get; set; }
        public string StyleName { get; set; }
        public string BOQuantity { get; set; }
        public string OrderQty { get; set; }
        public string BalQty { get; set; }

    }
    #endregion
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetGST_BillHead(string compcode, int partyid)
    {
        string str = " Select dbo.GetGST_Bill_HeadNAme('" + compcode + "'," + partyid + ")";
        str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return str;
    }
    #region Bind GST ChallanType
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static GSTChallanType[] BindGST_ChallanType()
    {
        List<GSTChallanType> details = new List<GSTChallanType>();
        DataTable dt = new DataTable();
        string str = "Select Challan_Type,ID from GSTChallan_Type";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            GSTChallanType GSTDet = new GSTChallanType();
            GSTDet.Id = dtrow["Challan_Type"].ToString();
            GSTDet.Challan_Type = dtrow["Challan_Type"].ToString();
            details.Add(GSTDet);
        }
        return details.ToArray();
    }

    public class GSTChallanType
    {
        public string Id { get; set; }
        public string Challan_Type { get; set; }
    }

    #endregion
    #region Bind Jobber
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CJobber[] FillJobber(string Dept, string CompCode)
    {
        CommanClass commanclass = new CommanClass();
        string jobType = commanclass.GetJobber(int.Parse(Dept));

        DataTable dt = new DataTable();
        List<CJobber> details = new List<CJobber>();
        SqlParameter[] param = new SqlParameter[2];
        param[0] = new SqlParameter("@jobtype", SqlDbType.VarChar);
        param[0].Value = jobType;

        param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
        param[1].Value = CompCode;

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_FillJobber", param).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CJobber Jobber = new CJobber();
            Jobber.NAME = dtrow["NAME"].ToString();
            Jobber.ptyName = dtrow["ptyName"].ToString();
            Jobber.IssueChk = dtrow["IssueChk"].ToString();
            Jobber.PartyType = dtrow["PartyType"].ToString();
            details.Add(Jobber);
        }

        return details.ToArray();
    }
    public class CJobber
    {
        public string NAME { get; set; }
        public string ptyName { get; set; }
        public string IssueChk { get; set; }
        public string PartyType { get; set; }
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CJobber[] BindProcessFor()
    {
        DataTable dt = new DataTable();
        List<CJobber> details = new List<CJobber>();

        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
        {
            string strget = String.Empty;
            strget = "Select required_for  from JOBCODE  where Process_type = 'ORder' and isnull(required_for,'') <> ''Group by required_for";
            using (SqlCommand cmd = new SqlCommand(strget, con))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                CJobber user = new CJobber();
                foreach (DataRow dtrow in dt.Rows)
                {
                    user = new CJobber();
                    user.NAME = dtrow["required_for"].ToString();
                    details.Add(user);
                }
                //user = new CJobber();
                //user.NAME = "Kaj Button Order";
                //details.Add(user);
            }
        }
        return details.ToArray();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CJobber[] FillCPLRemarks(string CplReq)
    {
        DataTable dt = new DataTable();
        List<CJobber> details = new List<CJobber>();
        string str = "Select Remark,CplReq from tbl_ProductionRemark where CplReq ='" + CplReq + "' OR  CplReq = '' ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CJobber Jobber = new CJobber();
            Jobber.NAME = dtrow["Remark"].ToString();
            Jobber.ptyName = dtrow["CplReq"].ToString();
            details.Add(Jobber);
        }

        return details.ToArray();
    }

    #endregion
    #region changeHeaderText
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CHeaderText[] changeHeaderText(string EdpNos)
    {
        CommanClass commanclass = new CommanClass();

        DataTable dt = commanclass.GetSizeId(EdpNos);

        string str = string.Empty;
        // str = "select * from size_ma where id='" + dt.Rows[0]["size_type"].ToString() + "'";

        str = "  select *,Case when isnull(S1,'')='' then 1  when  isnull(S2,'')=''  then 2";
        str += " when isnull(S3,'')='' then 3  when  isnull(S4,'')=''  then 4";
        str += " when isnull(S5,'')='' then 5  when  isnull(S6,'')=''  then 6 ";
        str += " when isnull(S7,'')='' then 7  when  isnull(S8,'')=''  then 8 ";
        str += " when isnull(S9,'')='' then 9  when  isnull(S10,'')=''  then 10";
        str += " when isnull(S11,'')='' then 11  when  isnull(S12,'')=''  then 12 ";
        str += " when isnull(S13,'')='' then 13  when  isnull(S14,'')=''  then 14";
        str += " when isnull(S15,'')='' then 15 else 16 end  CountSize";

        str += " from size_ma where id='" + dt.Rows[0]["size_type"].ToString() + "'";

        DataTable dtsize = new DataTable();
        List<CHeaderText> details = new List<CHeaderText>();
        CHeaderText HeaderText = new CHeaderText();
        dtsize = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        HeaderText.S1 = dtsize.Rows[0]["S1"].ToString();
        HeaderText.S2 = dtsize.Rows[0]["S2"].ToString();
        HeaderText.S3 = dtsize.Rows[0]["S3"].ToString();
        HeaderText.S4 = dtsize.Rows[0]["S4"].ToString();
        HeaderText.S5 = dtsize.Rows[0]["S5"].ToString();
        HeaderText.S6 = dtsize.Rows[0]["S6"].ToString();
        HeaderText.S7 = dtsize.Rows[0]["S7"].ToString();
        HeaderText.S8 = dtsize.Rows[0]["S8"].ToString();
        HeaderText.S9 = dtsize.Rows[0]["S9"].ToString();
        HeaderText.S10 = dtsize.Rows[0]["S10"].ToString();
        HeaderText.S11 = dtsize.Rows[0]["S11"].ToString();
        HeaderText.S12 = dtsize.Rows[0]["S12"].ToString();
        HeaderText.S13 = dtsize.Rows[0]["S13"].ToString();
        HeaderText.S14 = dtsize.Rows[0]["S14"].ToString();
        HeaderText.S15 = dtsize.Rows[0]["S15"].ToString();
        HeaderText.MaxCol = dtsize.Rows[0]["CountSize"].ToString();


        details.Add(HeaderText);
        return details.ToArray();


    }

    public class CHeaderText
    {
        public string S1 { get; set; }
        public string S2 { get; set; }
        public string S3 { get; set; }
        public string S4 { get; set; }
        public string S5 { get; set; }
        public string S6 { get; set; }
        public string S7 { get; set; }
        public string S8 { get; set; }
        public string S9 { get; set; }
        public string S10 { get; set; }
        public string S11 { get; set; }
        public string S12 { get; set; }
        public string S13 { get; set; }
        public string S14 { get; set; }
        public string S15 { get; set; }
        public string MaxCol { get; set; }
    }
    #endregion
    #region GenerateChallanNo
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CChallanNo[] GenerateChallanNo(string date, string keyNo, string processType, string CmpCode, string Party)
    {
        string str = string.Empty;
        str = "select [dbo].[OL_Fun_Generate_Chalan_Order_NoOrder] ('" + CmpCode + "','" + date + "','" + keyNo + "','" + processType + "','" + Party + "') ChalanNo";
        List<CChallanNo> details = new List<CChallanNo>();
        CChallanNo ChallNo = new CChallanNo();
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        ChallNo.NewChallanNo = dt.Rows[0]["ChalanNo"].ToString();
        details.Add(ChallNo);

        return details.ToArray();

    }
    public class CChallanNo
    {
        public string NewChallanNo { get; set; }
    }

    public static string GeneratePageChallanNo(string date, string keyNo, string processType, string CmpCode, string Party)
    {
        string str = string.Empty;
        str = "select [dbo].[OL_Fun_Generate_Chalan_Order_NoOrder] ('" + CmpCode + "','" + date + "','" + keyNo + "','" + processType + "','" + Party + "') ChalanNo";


        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt.Rows[0]["ChalanNo"].ToString();
    }

    #endregion

    #region Insert AllData(Save)
    [WebMethod]
    public static int BindDataJQ(GridJdata[] GridJdata, string dlljubber, string dllfromparty, string txtorderDate, string txtdelDate, string lblbuyer, string lblstyle,
        string lblkeynumber, string lblboquantity, string lblboqtywithExtra, string lbltotalqty, string txtareaRemark, string lblChallanNo,
        string Mode, string DeptId, string DayNightMode, string RDBulk, string OrderName, string Comp_Code, string softusername, string LoginName,
        string Timecheck, string issueChk, string GST_BillNo, string GST_ApproxVal, string GST_BillHead, string Req_TaxInvoice, string StyleID
        , string MRequired)
    {

        TimeChecknew = Timecheck;
        int checkPp = 0;
        int ret = 0;
        string IP = "";
        string strHostName = "";
        DateTime datetime = Convert.ToDateTime(DateTime.Now.ToString());
        strHostName = System.Net.Dns.GetHostName();
        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
        IPAddress[] addr = ipEntry.AddressList;
        IP = addr[1].ToString();
        string UserName = Environment.UserName;
        CommanClass commanclass = new CommanClass();

        int chktot_qty = 0;
        foreach (GridJdata row in GridJdata.ToList())
        {

            chktot_qty += ((row.s1 == "") ? 0 : int.Parse(row.s1)) + ((row.s2 == "") ? 0 : int.Parse(row.s2)) + ((row.s3 == "") ? 0 : int.Parse(row.s3))
                   + ((row.s4 == "") ? 0 : int.Parse(row.s4)) + ((row.s5 == "") ? 0 : int.Parse(row.s5))
                   + ((row.s6 == "") ? 0 : int.Parse(row.s6))
                   + ((row.s7 == "") ? 0 : int.Parse(row.s7))
                   + ((row.s8 == "") ? 0 : int.Parse(row.s8))
                   + ((row.s9 == "") ? 0 : int.Parse(row.s9))
                   + ((row.s10 == "") ? 0 : int.Parse(row.s10))
                   + ((row.s11 == "") ? 0 : int.Parse(row.s11))
                   + ((row.s12 == "") ? 0 : int.Parse(row.s12))
                   + ((row.s13 == "") ? 0 : int.Parse(row.s13))
                   + ((row.s14 == "") ? 0 : int.Parse(row.s14))
                   + ((row.s15 == "") ? 0 : int.Parse(row.s15));
        }

        if (chktot_qty == 0)
        {
            return 0;
        }

        try
        {
            if (Mode.Trim().ToUpper() == "ADD")
            {
                if (DeptId == "2" || DeptId == "27")
                {
                    try
                    {
                        try
                        {
                            string StrCheck = string.Empty;
                            DataTable dt = new DataTable();

                            StrCheck = "Select * from Production where Ch_Ord_No='" + lblChallanNo + "' ";
                            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];
                            if (dt.Rows.Count > 0)
                            {
                                lblChallanNo = GeneratePageChallanNo(txtorderDate, lblkeynumber, DeptId, Comp_Code, dlljubber);
                            }

                            if (lblChallanNo == "")
                                return 0;

                            //  DataTable dtC = new DataTable();
                            // string str = "Select * from Production where KeyNo = '" + lblkeynumber + "' and PoProcessType = 2 ";
                            // dtC = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                            // if (int.Parse(DeptId) == 2 && dtC.Rows.Count == 0)
                            // {
                            //str = "Update OrderWise Set Act_Complete_Date = '" + txtorderDate + "',STATUS =  'Complete' where  ACT_NAME  = 480 and Key_No = '" + Key_Number + "'";
                            string str = " Update OrderWise Set Act_Complete_Date = (Select MIN(Ch_Ord_Dt) from Production P Left Join Export_Order_Detail EOD on P.edpNo = EOD.EDP_NUMBER where  poProcessType = 2 and P.keyNo = Key_no and EOD.STYLE = OrderWise.STYLE_NO),Status='Complete' where ACT_NAME = 480 and Key_no in (Select KeyNo from Production  where  poProcessType = 2)  and Act_Complete_Date is Null  ";
                            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                            //} txtorderDate

                            foreach (GridJdata row in GridJdata.ToList())
                            {
                                int tot_qty = 0;

                                tot_qty = ((row.s1 == "") ? 0 : int.Parse(row.s1)) + ((row.s2 == "") ? 0 : int.Parse(row.s2)) + ((row.s3 == "") ? 0 : int.Parse(row.s3))
                                    + ((row.s4 == "") ? 0 : int.Parse(row.s4)) + ((row.s5 == "") ? 0 : int.Parse(row.s5))
                                    + ((row.s6 == "") ? 0 : int.Parse(row.s6))
                                    + ((row.s7 == "") ? 0 : int.Parse(row.s7))
                                    + ((row.s8 == "") ? 0 : int.Parse(row.s8))
                                    + ((row.s9 == "") ? 0 : int.Parse(row.s9))
                                    + ((row.s10 == "") ? 0 : int.Parse(row.s10))
                                    + ((row.s11 == "") ? 0 : int.Parse(row.s11))
                                    + ((row.s12 == "") ? 0 : int.Parse(row.s12))
                                    + ((row.s13 == "") ? 0 : int.Parse(row.s13))
                                    + ((row.s14 == "") ? 0 : int.Parse(row.s14))
                                    + ((row.s15 == "") ? 0 : int.Parse(row.s15));

                                if (row.s1 != "0" || row.s2 != "0" || row.s3 != "0" || row.s4 != "0"
                                    || row.s5 != "0" || row.s6 != "0" || row.s7 != "0" || row.s8 != "0"
                                    || row.s9 != "0" || row.s10 != "0" || row.s11 != "0" || row.s12 != "0"
                                    || row.s13 != "0" || row.s14 != "0" || row.s15 != "0")
                                {
                                    if (tot_qty > int.Parse(row.BalQty))
                                    {
                                        // ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Entered Quantity Can Not Be More than Balance Quantity.');", true);
                                        return '0';
                                    }

                                    SqlParameter[] paramsToStore = new SqlParameter[40];
                                    paramsToStore[0] = new SqlParameter("@Style", SqlDbType.NVarChar);
                                    paramsToStore[0].Size = 200;
                                    paramsToStore[0].Value = row.StyleName;

                                    paramsToStore[1] = new SqlParameter("@ColorID", SqlDbType.Int);
                                    paramsToStore[1].Value = int.Parse(row.ColorID);

                                    paramsToStore[2] = new SqlParameter("@PrintID", SqlDbType.Int);
                                    paramsToStore[2].Value = int.Parse(row.PrintID);

                                    paramsToStore[3] = new SqlParameter("@ss1", SqlDbType.Int);
                                    paramsToStore[3].Value = int.Parse(row.s1 == "" ? "0" : row.s1);

                                    paramsToStore[4] = new SqlParameter("@ss2", SqlDbType.Int);
                                    paramsToStore[4].Value = int.Parse(row.s2 == "" ? "0" : row.s2);

                                    paramsToStore[5] = new SqlParameter("@ss3", SqlDbType.Int);
                                    paramsToStore[5].Value = int.Parse(row.s3 == "" ? "0" : row.s3);

                                    paramsToStore[6] = new SqlParameter("@ss4", SqlDbType.Int);
                                    paramsToStore[6].Value = int.Parse(row.s4 == "" ? "0" : row.s4);

                                    paramsToStore[7] = new SqlParameter("@ss5", SqlDbType.Int);
                                    paramsToStore[7].Value = int.Parse(row.s5 == "" ? "0" : row.s5);

                                    paramsToStore[8] = new SqlParameter("@ss6", SqlDbType.Int);
                                    paramsToStore[8].Value = int.Parse(row.s6 == "" ? "0" : row.s6);

                                    paramsToStore[9] = new SqlParameter("@ss7", SqlDbType.Int);
                                    paramsToStore[9].Value = int.Parse(row.s7 == "" ? "0" : row.s7);

                                    paramsToStore[10] = new SqlParameter("@ss8", SqlDbType.Int);
                                    paramsToStore[10].Value = int.Parse(row.s8 == "" ? "0" : row.s8);

                                    paramsToStore[11] = new SqlParameter("@ss9", SqlDbType.Int);
                                    paramsToStore[11].Value = int.Parse(row.s9 == "" ? "0" : row.s9);

                                    paramsToStore[12] = new SqlParameter("@ss10", SqlDbType.Int);
                                    paramsToStore[12].Value = int.Parse(row.s10 == "" ? "0" : row.s10);

                                    paramsToStore[13] = new SqlParameter("@ss11", SqlDbType.Int);
                                    paramsToStore[13].Value = int.Parse(row.s11 == "" ? "0" : row.s11);

                                    paramsToStore[14] = new SqlParameter("@ss12", SqlDbType.Int);
                                    paramsToStore[14].Value = int.Parse(row.s12 == "" ? "0" : row.s12);

                                    paramsToStore[15] = new SqlParameter("@ss13", SqlDbType.Int);
                                    paramsToStore[15].Value = int.Parse(row.s13 == "" ? "0" : row.s13);

                                    paramsToStore[16] = new SqlParameter("@ss14", SqlDbType.Int);
                                    paramsToStore[16].Value = int.Parse(row.s14 == "" ? "0" : row.s14);

                                    paramsToStore[17] = new SqlParameter("@ss15", SqlDbType.Int);
                                    paramsToStore[17].Value = int.Parse(row.s15 == "" ? "0" : row.s15);

                                    paramsToStore[18] = new SqlParameter("@Date", SqlDbType.NVarChar);
                                    paramsToStore[18].Size = 50;
                                    paramsToStore[18].Value = txtorderDate;

                                    paramsToStore[19] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                                    paramsToStore[19].Size = 50;
                                    paramsToStore[19].Value = Comp_Code;

                                    paramsToStore[20] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                                    paramsToStore[20].Size = 50;
                                    paramsToStore[20].Value = LoginName;

                                    paramsToStore[21] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                                    paramsToStore[21].Size = 50;
                                    paramsToStore[21].Value = softusername;

                                    paramsToStore[22] = new SqlParameter("@dep_id", SqlDbType.Int);
                                    paramsToStore[22].Size = 50;
                                    paramsToStore[22].Value = int.Parse(DeptId);

                                    paramsToStore[23] = new SqlParameter("@KEyNo", SqlDbType.NVarChar);
                                    paramsToStore[23].Value = lblkeynumber;

                                    paramsToStore[24] = new SqlParameter("@EdpNo", SqlDbType.NVarChar);
                                    paramsToStore[24].Value = row.EDP_NUMBER;

                                    paramsToStore[25] = new SqlParameter("@party", SqlDbType.Int);
                                    paramsToStore[25].Value = dlljubber;

                                    paramsToStore[26] = new SqlParameter("@NewOrderNo", SqlDbType.VarChar);
                                    paramsToStore[26].Value = lblChallanNo;

                                    paramsToStore[27] = new SqlParameter("@mode", SqlDbType.VarChar);
                                    paramsToStore[27].Value = "1";

                                    paramsToStore[28] = new SqlParameter("@embType", SqlDbType.VarChar);
                                    paramsToStore[28].Value = "";

                                    paramsToStore[29] = new SqlParameter("@remark", SqlDbType.VarChar);
                                    paramsToStore[29].Value = txtareaRemark;

                                    paramsToStore[30] = new SqlParameter("@WorkType", SqlDbType.VarChar);
                                    paramsToStore[30].Value = 0;//((DDLWorkType.Text == "") ? "" : DDLWorkType.Text);

                                    paramsToStore[31] = new SqlParameter("@CostType", SqlDbType.VarChar);
                                    paramsToStore[31].Value = 0;//((DDLCostType.Text == "") ? "" : DDLCostType.Text);

                                    paramsToStore[32] = new SqlParameter("@Cost", SqlDbType.VarChar);
                                    paramsToStore[32].Value = 0;//((TxtCost.Text == "") ? "" : TxtCost.Text);

                                    if (int.Parse(DeptId) == 2)
                                    {
                                        paramsToStore[33] = new SqlParameter("@OrderType", SqlDbType.Int);
                                        paramsToStore[33].Value = RDBulk;
                                    }
                                    else
                                    {
                                        paramsToStore[33] = new SqlParameter("@OrderType", SqlDbType.Int);
                                        paramsToStore[33].Value = 3;
                                    }

                                    paramsToStore[34] = new SqlParameter("@DayNightMode", SqlDbType.VarChar);
                                    paramsToStore[34].Value = DayNightMode;

                                    paramsToStore[35] = new SqlParameter("@GST_BillNo", SqlDbType.VarChar);
                                    paramsToStore[35].Value = GST_BillNo;

                                    paramsToStore[36] = new SqlParameter("@GST_ApproxVal", SqlDbType.VarChar);
                                    paramsToStore[36].Value = GST_ApproxVal;

                                    paramsToStore[37] = new SqlParameter("@GST_Bill_Type", SqlDbType.VarChar);
                                    paramsToStore[37].Value = GST_BillHead;

                                    paramsToStore[38] = new SqlParameter("@Req_TaxInvoice", SqlDbType.VarChar);
                                    paramsToStore[38].Value = Req_TaxInvoice;

                                    paramsToStore[39] = new SqlParameter("@MaterialRequireFor", SqlDbType.VarChar);
                                    paramsToStore[39].Value = MRequired;

                                    ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertProdOrder", paramsToStore);


                                }
                            }

                            string LogS = " GetProductionLogTransNo '" + txtorderDate + "' ";
                            var TransNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

                            LogS = " Sp_Production_log '" + lblChallanNo + "','" + txtorderDate + "','" + TransNo + "', 'After','" + LoginName + "', '" + HttpContext.Current.Request.UserHostAddress + "'";
                            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);


                        }
                        catch { }  //End Production Entry
                        try
                        {
                            DataTable dtchallan = commanclass.GetChallanDetail(lblChallanNo);  //Mat Type-Fabric
                            if (dtchallan.Rows.Count > 0 && issueChk != "N")
                            {
                                SqlParameter[] param = new SqlParameter[10];
                                param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                                param[0].Value = dtchallan.Rows[0]["keyno"].ToString();
                                param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                                param[1].Value = dtchallan.Rows[0]["CompCode"].ToString();
                                param[2] = new SqlParameter("@poprocessType", SqlDbType.VarChar);
                                param[2].Value = dtchallan.Rows[0]["poprocessType"].ToString();
                                param[3] = new SqlParameter("@challan_number", SqlDbType.VarChar);
                                param[3].Value = dtchallan.Rows[0]["Ch_Ord_No"].ToString();
                                param[4] = new SqlParameter("@Order_name", SqlDbType.VarChar);
                                param[4].Value = OrderName;
                                param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                                param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                                param[6] = new SqlParameter("@vender", SqlDbType.Int);
                                param[6].Value = dtchallan.Rows[0]["party"].ToString();
                                param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                                param[7].Value = 1;
                                param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                                param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();

                                param[9] = new SqlParameter("@DepartId", SqlDbType.VarChar);
                                param[9].Value = DeptId;

                                int ret2 = 0;
                                ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueFab", param);
                                ret += ret + ret2;
                            }
                        }
                        catch { }  //Mat Fab End

                        try
                        {
                            DataTable dtchallan = commanclass.GetChallanDetail(lblChallanNo);  //Mat Type-Accessory
                            if (dtchallan.Rows.Count > 0 && issueChk != "N")
                            {
                                SqlParameter[] param = new SqlParameter[10];
                                param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                                param[0].Value = dtchallan.Rows[0]["keyno"].ToString();
                                param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                                param[1].Value = dtchallan.Rows[0]["CompCode"].ToString();
                                param[2] = new SqlParameter("@poprocessType", SqlDbType.VarChar);
                                param[2].Value = dtchallan.Rows[0]["poprocessType"].ToString();
                                param[3] = new SqlParameter("@challan_number", SqlDbType.VarChar);
                                param[3].Value = dtchallan.Rows[0]["Ch_Ord_No"].ToString();
                                param[4] = new SqlParameter("@Order_name", SqlDbType.VarChar);
                                param[4].Value = OrderName;
                                param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                                param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                                param[6] = new SqlParameter("@vender", SqlDbType.Int);
                                param[6].Value = dtchallan.Rows[0]["party"].ToString();
                                param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                                param[7].Value = 1;
                                param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                                param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();
                                param[9] = new SqlParameter("@MaterialRequireFor", SqlDbType.VarChar);
                                param[9].Value = MRequired;
                                int ret2 = 0;
                                ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueAcc", param);
                                ret += ret + ret2;
                            }
                        }
                        catch { }

                        if (ret != 0)
                        {

                            // SaveFlag("1");
                            if (TimeChecknew != "")
                                UpdatePPAfterChallan(lblChallanNo, lblkeynumber, TimeChecknew, StyleID);
                        }
                        else
                        {
                            // SaveFlag("0");
                            return '0';
                        }




                    }
                    catch { }
                }  //For Cutting Top /Cutting Size Set
                else if (DeptId == "493" || DeptId == "494")
                {
                    try
                    {
                        if (DeptId == "0")//Save_AfterPP() == true
                        {
                            try
                            {
                                string StrCheck = "Select * from Production where Ch_Ord_No='" + lblChallanNo + "' ";
                                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];
                                if (dt.Rows.Count > 0)
                                {
                                    lblChallanNo = GeneratePageChallanNo(txtorderDate, lblkeynumber, DeptId, Comp_Code, dlljubber).ToString();
                                }
                                foreach (GridJdata row in GridJdata.ToList())
                                {
                                    int tot_qty = 0;
                                    tot_qty = ((row.s1 == "") ? 0 : int.Parse(row.s1)) + ((row.s2 == "") ? 0 : int.Parse(row.s2)) + ((row.s3 == "") ? 0 : int.Parse(row.s3))
                                           + ((row.s4 == "") ? 0 : int.Parse(row.s4)) + ((row.s5 == "") ? 0 : int.Parse(row.s5))
                                           + ((row.s6 == "") ? 0 : int.Parse(row.s6))
                                           + ((row.s7 == "") ? 0 : int.Parse(row.s7))
                                           + ((row.s8 == "") ? 0 : int.Parse(row.s8))
                                           + ((row.s9 == "") ? 0 : int.Parse(row.s9))
                                           + ((row.s10 == "") ? 0 : int.Parse(row.s10))
                                           + ((row.s11 == "") ? 0 : int.Parse(row.s11))
                                           + ((row.s12 == "") ? 0 : int.Parse(row.s12))
                                           + ((row.s13 == "") ? 0 : int.Parse(row.s13))
                                           + ((row.s14 == "") ? 0 : int.Parse(row.s14))
                                           + ((row.s15 == "") ? 0 : int.Parse(row.s15));
                                    if (row.s1 != "0" || row.s2 != "0" || row.s3 != "0" || row.s4 != "0"
                                        || row.s5 != "0" || row.s6 != "0" || row.s7 != "0" || row.s8 != "0"
                                        || row.s9 != "0" || row.s10 != "0" || row.s11 != "0" || row.s12 != "0"
                                        || row.s13 != "0" || row.s14 != "0" || row.s15 != "0")
                                    {
                                        if (tot_qty > int.Parse(row.BalQty))
                                        {
                                            // ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Entered Quantity Can Not Be More than Balance Quantity.');", true);
                                            return '0';
                                        }
                                        SqlParameter[] paramsToStore = new SqlParameter[34];
                                        paramsToStore[0] = new SqlParameter("@Style", SqlDbType.NVarChar);
                                        paramsToStore[0].Size = 200;
                                        paramsToStore[0].Value = row.StyleName;

                                        paramsToStore[1] = new SqlParameter("@ColorID", SqlDbType.Int);
                                        paramsToStore[1].Value = int.Parse(row.ColorID);

                                        paramsToStore[2] = new SqlParameter("@PrintID", SqlDbType.Int);
                                        paramsToStore[2].Value = int.Parse(row.PrintID);

                                        paramsToStore[3] = new SqlParameter("@ss1", SqlDbType.Int);
                                        paramsToStore[3].Value = int.Parse(row.s1 == "" ? "0" : row.s1);

                                        paramsToStore[4] = new SqlParameter("@ss2", SqlDbType.Int);
                                        paramsToStore[4].Value = int.Parse(row.s2 == "" ? "0" : row.s2);

                                        paramsToStore[5] = new SqlParameter("@ss3", SqlDbType.Int);
                                        paramsToStore[5].Value = int.Parse(row.s3 == "" ? "0" : row.s3);

                                        paramsToStore[6] = new SqlParameter("@ss4", SqlDbType.Int);
                                        paramsToStore[6].Value = int.Parse(row.s4 == "" ? "0" : row.s4);

                                        paramsToStore[7] = new SqlParameter("@ss5", SqlDbType.Int);
                                        paramsToStore[7].Value = int.Parse(row.s5 == "" ? "0" : row.s5);

                                        paramsToStore[8] = new SqlParameter("@ss6", SqlDbType.Int);
                                        paramsToStore[8].Value = int.Parse(row.s6 == "" ? "0" : row.s6);

                                        paramsToStore[9] = new SqlParameter("@ss7", SqlDbType.Int);
                                        paramsToStore[9].Value = int.Parse(row.s7 == "" ? "0" : row.s7);

                                        paramsToStore[10] = new SqlParameter("@ss8", SqlDbType.Int);
                                        paramsToStore[10].Value = int.Parse(row.s8 == "" ? "0" : row.s8);

                                        paramsToStore[11] = new SqlParameter("@ss9", SqlDbType.Int);
                                        paramsToStore[11].Value = int.Parse(row.s9 == "" ? "0" : row.s9);

                                        paramsToStore[12] = new SqlParameter("@ss10", SqlDbType.Int);
                                        paramsToStore[12].Value = int.Parse(row.s10 == "" ? "0" : row.s10);

                                        paramsToStore[13] = new SqlParameter("@ss11", SqlDbType.Int);
                                        paramsToStore[13].Value = int.Parse(row.s11 == "" ? "0" : row.s11);

                                        paramsToStore[14] = new SqlParameter("@ss12", SqlDbType.Int);
                                        paramsToStore[14].Value = int.Parse(row.s12 == "" ? "0" : row.s12);

                                        paramsToStore[15] = new SqlParameter("@ss13", SqlDbType.Int);
                                        paramsToStore[15].Value = int.Parse(row.s13 == "" ? "0" : row.s13);

                                        paramsToStore[16] = new SqlParameter("@ss14", SqlDbType.Int);
                                        paramsToStore[16].Value = int.Parse(row.s14 == "" ? "0" : row.s14);

                                        paramsToStore[17] = new SqlParameter("@ss15", SqlDbType.Int);
                                        paramsToStore[17].Value = int.Parse(row.s15 == "" ? "0" : row.s15);

                                        paramsToStore[18] = new SqlParameter("@Date", SqlDbType.NVarChar);
                                        paramsToStore[18].Size = 50;
                                        paramsToStore[18].Value = txtorderDate;

                                        paramsToStore[19] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                                        paramsToStore[19].Size = 50;
                                        paramsToStore[19].Value = Comp_Code;


                                        paramsToStore[20] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                                        paramsToStore[20].Size = 50;
                                        paramsToStore[20].Value = LoginName;

                                        paramsToStore[21] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                                        paramsToStore[21].Size = 50;
                                        paramsToStore[21].Value = softusername;

                                        paramsToStore[22] = new SqlParameter("@dep_id", SqlDbType.Int);
                                        paramsToStore[22].Size = 50;
                                        paramsToStore[22].Value = int.Parse(DeptId);

                                        paramsToStore[23] = new SqlParameter("@KEyNo", SqlDbType.NVarChar);
                                        paramsToStore[23].Value = lblkeynumber;

                                        paramsToStore[24] = new SqlParameter("@EdpNo", SqlDbType.NVarChar);
                                        paramsToStore[24].Value = row.EDP_NUMBER;

                                        paramsToStore[25] = new SqlParameter("@party", SqlDbType.Int);
                                        paramsToStore[25].Value = dlljubber;

                                        paramsToStore[26] = new SqlParameter("@NewOrderNo", SqlDbType.VarChar);
                                        paramsToStore[26].Value = lblChallanNo;

                                        paramsToStore[27] = new SqlParameter("@mode", SqlDbType.VarChar);
                                        paramsToStore[27].Value = "1";

                                        paramsToStore[28] = new SqlParameter("@embType", SqlDbType.VarChar);
                                        paramsToStore[28].Value = "";

                                        paramsToStore[29] = new SqlParameter("@remark", SqlDbType.VarChar);
                                        paramsToStore[29].Value = ((txtareaRemark == "") ? "" : txtareaRemark);

                                        paramsToStore[30] = new SqlParameter("@WorkType", SqlDbType.VarChar);
                                        paramsToStore[30].Value = 0;//((DDLWorkType.Text == "") ? "" : DDLWorkType.Text);

                                        paramsToStore[31] = new SqlParameter("@CostType", SqlDbType.VarChar);
                                        paramsToStore[31].Value = 0;//((DDLCostType.Text == "") ? "" : DDLCostType.Text);

                                        paramsToStore[32] = new SqlParameter("@Cost", SqlDbType.VarChar);
                                        paramsToStore[32].Value = 0;//((TxtCost.Text == "") ? "" : TxtCost.Text);

                                        paramsToStore[33] = new SqlParameter("@Req_TaxInvoice", SqlDbType.VarChar);
                                        paramsToStore[33].Value = Req_TaxInvoice;

                                        ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertProdOrder", paramsToStore);

                                        //Style Entry
                                    }

                                }


                                string LogS = " GetProductionLogTransNo '" + txtorderDate + "' ";
                                var TransNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

                                LogS = " Sp_Production_log '" + lblChallanNo + "','" + txtorderDate + "','" + TransNo + "', 'After','" + LoginName + "', '" + HttpContext.Current.Request.UserHostAddress + "'";
                                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

                            }
                            catch { }  //End Production Entry
                            try
                            {
                                DataTable dtchallan = commanclass.GetChallanDetail(lblChallanNo);  //Mat Type-Fabric
                                if (dtchallan.Rows.Count > 0)
                                {
                                    SqlParameter[] param = new SqlParameter[9];
                                    param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                                    param[0].Value = dtchallan.Rows[0]["keyno"].ToString();
                                    param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                                    param[1].Value = dtchallan.Rows[0]["CompCode"].ToString();
                                    param[2] = new SqlParameter("@poprocessType", SqlDbType.VarChar);
                                    param[2].Value = dtchallan.Rows[0]["poprocessType"].ToString();
                                    param[3] = new SqlParameter("@challan_number", SqlDbType.VarChar);
                                    param[3].Value = dtchallan.Rows[0]["Ch_Ord_No"].ToString();
                                    param[4] = new SqlParameter("@Order_name", SqlDbType.VarChar);
                                    param[4].Value = OrderName;
                                    param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                                    param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                                    param[6] = new SqlParameter("@vender", SqlDbType.Int);
                                    param[6].Value = dtchallan.Rows[0]["party"].ToString();
                                    param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                                    param[7].Value = 1;
                                    param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                                    param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();

                                    int ret2 = 0;
                                    ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueFab", param);
                                    ret += ret + ret2;
                                }
                            }
                            catch { }  //Mat Fab End
                            try
                            {
                                DataTable dtchallan = commanclass.GetChallanDetail(lblChallanNo);  //Mat Type-Accessory


                                if (dtchallan.Rows.Count > 0)
                                {
                                    SqlParameter[] param = new SqlParameter[9];
                                    param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                                    param[0].Value = dtchallan.Rows[0]["keyno"].ToString();
                                    param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                                    param[1].Value = dtchallan.Rows[0]["CompCode"].ToString();
                                    param[2] = new SqlParameter("@poprocessType", SqlDbType.VarChar);
                                    param[2].Value = dtchallan.Rows[0]["poprocessType"].ToString();
                                    param[3] = new SqlParameter("@challan_number", SqlDbType.VarChar);
                                    param[3].Value = dtchallan.Rows[0]["Ch_Ord_No"].ToString();
                                    param[4] = new SqlParameter("@Order_name", SqlDbType.VarChar);
                                    param[4].Value = OrderName;
                                    param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                                    param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                                    param[6] = new SqlParameter("@vender", SqlDbType.Int);
                                    param[6].Value = dtchallan.Rows[0]["party"].ToString();
                                    param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                                    param[7].Value = 1;
                                    param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                                    param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();
                                    int ret2 = 0;
                                    //  ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_insertStyleFabAcc", param);
                                    ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueAcc", param);
                                    ret += ret + ret2;
                                }
                            }
                            catch { }

                            if (ret != 0)
                            {
                                //SaveFlag("1");
                                if (TimeChecknew != "")
                                    ret = commanclass.Update_StyleAvgLog(TimeChecknew, lblChallanNo);
                                UpdatePPAfterChallan(lblChallanNo, lblkeynumber, TimeChecknew, StyleID);
                            }
                            else
                            {
                                //  SaveFlag("0");
                                return '0';
                            }
                        }
                        else
                        {
                            return '0';
                        }
                    }
                    catch { }

                }
            }
            else // Edit challan
            {
                try
                {
                    //string StrCheck = "Select * from Production where Ch_Ord_No='" + lblChallanNo + "' ";
                    //DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];
                    //if (dt.Rows.Count > 0)
                    //{
                    //    lblChallanNo = GeneratePageChallanNo(txtorderDate, lblkeynumber, DeptId, Comp_Code).ToString();
                    //}


                    string LogS = " GetProductionLogTransNo '" + txtorderDate + "' ";
                    var TransNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

                    LogS = " Sp_Production_log '" + lblChallanNo + "','" + txtorderDate + "','" + TransNo + "', 'Before','" + LoginName + "', '" + HttpContext.Current.Request.UserHostAddress + "'";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);


                    string EDPNo = string.Empty;
                    foreach (GridJdata row in GridJdata.ToList())
                    {
                        int tot_qty = 0;

                        tot_qty = ((row.s1 == "") ? 0 : int.Parse(row.s1)) + ((row.s2 == "") ? 0 : int.Parse(row.s2)) + ((row.s3 == "") ? 0 : int.Parse(row.s3))
                            + ((row.s4 == "") ? 0 : int.Parse(row.s4)) + ((row.s5 == "") ? 0 : int.Parse(row.s5))
                            + ((row.s6 == "") ? 0 : int.Parse(row.s6))
                            + ((row.s7 == "") ? 0 : int.Parse(row.s7))
                            + ((row.s8 == "") ? 0 : int.Parse(row.s8))
                            + ((row.s9 == "") ? 0 : int.Parse(row.s9))
                            + ((row.s10 == "") ? 0 : int.Parse(row.s10))
                            + ((row.s11 == "") ? 0 : int.Parse(row.s11))
                            + ((row.s12 == "") ? 0 : int.Parse(row.s12))
                            + ((row.s13 == "") ? 0 : int.Parse(row.s13))
                            + ((row.s14 == "") ? 0 : int.Parse(row.s14))
                            + ((row.s15 == "") ? 0 : int.Parse(row.s15));
                        if (row.s1 != "0" || row.s2 != "0" || row.s3 != "0" || row.s4 != "0"
                            || row.s5 != "0" || row.s6 != "0" || row.s7 != "0" || row.s8 != "0"
                            || row.s9 != "0" || row.s10 != "0" || row.s11 != "0" || row.s12 != "0"
                            || row.s13 != "0" || row.s14 != "0" || row.s15 != "0")
                        {

                            EDPNo += "," + row.EDP_NUMBER;

                            if (tot_qty > int.Parse(row.BalQty))
                            {
                                // ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Entered Quantity Can Not Be More than Balance Quantity.');", true);
                                return '0';
                            }
                            SqlParameter[] paramsToStore = new SqlParameter[38];

                            paramsToStore[0] = new SqlParameter("@Style", SqlDbType.NVarChar);
                            paramsToStore[0].Size = 200;
                            paramsToStore[0].Value = row.StyleName;

                            paramsToStore[1] = new SqlParameter("@ColorID", SqlDbType.Int);
                            paramsToStore[1].Value = int.Parse(row.ColorID);

                            paramsToStore[2] = new SqlParameter("@PrintID", SqlDbType.Int);
                            paramsToStore[2].Value = int.Parse(row.PrintID);

                            paramsToStore[3] = new SqlParameter("@ss1", SqlDbType.Int);
                            paramsToStore[3].Value = int.Parse(row.s1 == "" ? "0" : row.s1);

                            paramsToStore[4] = new SqlParameter("@ss2", SqlDbType.Int);
                            paramsToStore[4].Value = int.Parse(row.s2 == "" ? "0" : row.s2);

                            paramsToStore[5] = new SqlParameter("@ss3", SqlDbType.Int);
                            paramsToStore[5].Value = int.Parse(row.s3 == "" ? "0" : row.s3);

                            paramsToStore[6] = new SqlParameter("@ss4", SqlDbType.Int);
                            paramsToStore[6].Value = int.Parse(row.s4 == "" ? "0" : row.s4);

                            paramsToStore[7] = new SqlParameter("@ss5", SqlDbType.Int);
                            paramsToStore[7].Value = int.Parse(row.s5 == "" ? "0" : row.s5);

                            paramsToStore[8] = new SqlParameter("@ss6", SqlDbType.Int);
                            paramsToStore[8].Value = int.Parse(row.s6 == "" ? "0" : row.s6);

                            paramsToStore[9] = new SqlParameter("@ss7", SqlDbType.Int);
                            paramsToStore[9].Value = int.Parse(row.s7 == "" ? "0" : row.s7);

                            paramsToStore[10] = new SqlParameter("@ss8", SqlDbType.Int);
                            paramsToStore[10].Value = int.Parse(row.s8 == "" ? "0" : row.s8);

                            paramsToStore[11] = new SqlParameter("@ss9", SqlDbType.Int);
                            paramsToStore[11].Value = int.Parse(row.s9 == "" ? "0" : row.s9);

                            paramsToStore[12] = new SqlParameter("@ss10", SqlDbType.Int);
                            paramsToStore[12].Value = int.Parse(row.s10 == "" ? "0" : row.s10);

                            paramsToStore[13] = new SqlParameter("@ss11", SqlDbType.Int);
                            paramsToStore[13].Value = int.Parse(row.s11 == "" ? "0" : row.s11);

                            paramsToStore[14] = new SqlParameter("@ss12", SqlDbType.Int);
                            paramsToStore[14].Value = int.Parse(row.s12 == "" ? "0" : row.s12);

                            paramsToStore[15] = new SqlParameter("@ss13", SqlDbType.Int);
                            paramsToStore[15].Value = int.Parse(row.s13 == "" ? "0" : row.s13);

                            paramsToStore[16] = new SqlParameter("@ss14", SqlDbType.Int);
                            paramsToStore[16].Value = int.Parse(row.s14 == "" ? "0" : row.s14);

                            paramsToStore[17] = new SqlParameter("@ss15", SqlDbType.Int);
                            paramsToStore[17].Value = int.Parse(row.s15 == "" ? "0" : row.s15);

                            paramsToStore[18] = new SqlParameter("@Date", SqlDbType.NVarChar);
                            paramsToStore[18].Size = 50;
                            paramsToStore[18].Value = txtorderDate;

                            paramsToStore[19] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                            paramsToStore[19].Size = 50;
                            paramsToStore[19].Value = Comp_Code;
                            paramsToStore[20] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                            paramsToStore[20].Size = 50;
                            paramsToStore[20].Value = LoginName;

                            paramsToStore[21] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                            paramsToStore[21].Size = 50;
                            paramsToStore[21].Value = softusername;

                            paramsToStore[22] = new SqlParameter("@dep_id", SqlDbType.Int);
                            paramsToStore[22].Size = 50;
                            paramsToStore[22].Value = int.Parse(DeptId);

                            paramsToStore[23] = new SqlParameter("@KEyNo", SqlDbType.NVarChar);
                            paramsToStore[23].Value = lblkeynumber;

                            paramsToStore[24] = new SqlParameter("@EdpNo", SqlDbType.NVarChar);
                            paramsToStore[24].Value = row.EDP_NUMBER;
                            paramsToStore[25] = new SqlParameter("@party", SqlDbType.Int);
                            paramsToStore[25].Value = dlljubber;

                            paramsToStore[26] = new SqlParameter("@NewOrderNo", SqlDbType.VarChar);
                            paramsToStore[26].Value = lblChallanNo;
                            paramsToStore[27] = new SqlParameter("@mode", SqlDbType.VarChar);
                            paramsToStore[27].Value = "2";
                            paramsToStore[28] = new SqlParameter("@embType", SqlDbType.VarChar);
                            paramsToStore[28].Value = "";

                            paramsToStore[29] = new SqlParameter("@remark", SqlDbType.VarChar);
                            paramsToStore[29].Value = txtareaRemark;

                            paramsToStore[30] = new SqlParameter("@WorkType", SqlDbType.VarChar);
                            paramsToStore[30].Value = 0;//((DDLWorkType.Text == "") ? "" : DDLWorkType.Text);

                            paramsToStore[31] = new SqlParameter("@CostType", SqlDbType.VarChar);
                            paramsToStore[31].Value = 0;//((DDLCostType.Text == "") ? "" : DDLCostType.Text);

                            paramsToStore[32] = new SqlParameter("@Cost", SqlDbType.VarChar);
                            paramsToStore[32].Value = 0;//((TxtCost.Text == "") ? "" : TxtCost.Text);

                            paramsToStore[33] = new SqlParameter("@GST_BillNo", SqlDbType.VarChar);
                            paramsToStore[33].Value = GST_BillNo;

                            paramsToStore[34] = new SqlParameter("@GST_ApproxVal", SqlDbType.VarChar);
                            paramsToStore[34].Value = GST_ApproxVal;

                            paramsToStore[35] = new SqlParameter("@GST_Bill_Type", SqlDbType.VarChar);
                            paramsToStore[35].Value = GST_BillHead;

                            paramsToStore[36] = new SqlParameter("@Req_TaxInvoice", SqlDbType.VarChar);
                            paramsToStore[36].Value = Req_TaxInvoice;

                            paramsToStore[37] = new SqlParameter("@MaterialRequireFor", SqlDbType.VarChar);
                            paramsToStore[37].Value = MRequired;

                            int ret2 = 0;

                            ret2 = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertProdOrder", paramsToStore);
                            ret = ret + ret2;
                        }
                    }
                    string str = "Delete from Production where Ch_Ord_No = '" + lblChallanNo + "' and EDPNo not in (Select Item from dbo.Split('" + EDPNo + "',','))";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                    //Production Entry Edit Mode Complete
                    try
                    {
                        DataTable dtchallan = commanclass.GetChallanDetail(lblChallanNo);  //Mat Type-Fabric
                        if (dtchallan.Rows.Count > 0)
                        {
                            SqlParameter[] param = new SqlParameter[10];
                            param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                            param[0].Value = dtchallan.Rows[0]["keyno"].ToString();
                            param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                            param[1].Value = dtchallan.Rows[0]["CompCode"].ToString();
                            param[2] = new SqlParameter("@poprocessType", SqlDbType.VarChar);
                            param[2].Value = dtchallan.Rows[0]["poprocessType"].ToString();
                            param[3] = new SqlParameter("@challan_number", SqlDbType.VarChar);
                            param[3].Value = dtchallan.Rows[0]["Ch_Ord_No"].ToString();
                            param[4] = new SqlParameter("@Order_name", SqlDbType.VarChar);
                            param[4].Value = OrderName;
                            param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                            param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                            param[6] = new SqlParameter("@vender", SqlDbType.Int);
                            param[6].Value = dtchallan.Rows[0]["party"].ToString();
                            param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                            param[7].Value = 2;
                            param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                            param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();

                            param[9] = new SqlParameter("@DepartId", SqlDbType.VarChar);
                            param[9].Value = DeptId;

                            int ret2 = 0;
                            ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueFab", param);
                            ret += ret + ret2;
                        }
                    }
                    catch { }
                    try
                    {
                        DataTable dtchallan = commanclass.GetChallanDetail(lblChallanNo);  //Mat Type-Accessory
                        if (dtchallan.Rows.Count > 0)
                        {
                            SqlParameter[] param = new SqlParameter[10];
                            param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                            param[0].Value = dtchallan.Rows[0]["keyno"].ToString();

                            param[1] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                            param[1].Value = dtchallan.Rows[0]["CompCode"].ToString();

                            param[2] = new SqlParameter("@poprocessType", SqlDbType.VarChar);
                            param[2].Value = dtchallan.Rows[0]["poprocessType"].ToString();

                            param[3] = new SqlParameter("@challan_number", SqlDbType.VarChar);
                            param[3].Value = dtchallan.Rows[0]["Ch_Ord_No"].ToString();

                            param[4] = new SqlParameter("@Order_name", SqlDbType.VarChar);
                            param[4].Value = OrderName;

                            param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                            param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();

                            param[6] = new SqlParameter("@vender", SqlDbType.Int);
                            param[6].Value = dtchallan.Rows[0]["party"].ToString();

                            param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                            param[7].Value = 2;

                            param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                            param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();

                            param[9] = new SqlParameter("@MaterialRequireFor", SqlDbType.VarChar);
                            param[9].Value = MRequired;

                            int ret2 = 0;
                            ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueAcc", param);
                            ret += ret + ret2;
                        }
                    }
                    catch { }

                    if (TimeChecknew != "")
                        UpdatePPAfterChallan(lblChallanNo, lblkeynumber, TimeChecknew, StyleID);

                    LogS = " Sp_Production_log '" + lblChallanNo + "','" + txtorderDate + "','" + TransNo + "', 'After','" + LoginName + "', '" + HttpContext.Current.Request.UserHostAddress + "'";
                    SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);


                    if (ret != 0)
                    {

                    }
                    else
                    {
                        return 0;
                    }
                }
                catch { }
                //****************************************//********************************Edit Mode End
            }

            //Print Section  
            DataTable dtextraPer = new DataTable();
            try
            {
                dtextraPer = commanclass.GetExtaPer(lblkeynumber);
            }
            catch
            {
            }
            //*******************************************************
            string url = string.Empty;
            if (Mode.Trim().ToUpper() == "EDIT")
            {
                url = "../../../../../Reports/Default.aspx?Chno=" + lblChallanNo + "&ChallanType=" + OrderName;
            }
            else
            {
                url = "../../../../../Reports/Default.aspx?Chno=" + lblChallanNo + "&ChallanType=" + OrderName;
            }

            string urlnew = string.Empty;

            string s = "window.open('" + url + "', 'popup_window322ippedDetaiChallan', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1' );";

        }
        catch { }
        return 1;
    }

    public class GridJdata
    {
        public string StyleNo { get; set; }
        public string colorName { get; set; }
        public string PrintName { get; set; }
        public string KeyNo { get; set; }
        public string EDP_NUMBER { get; set; }
        public string PONUMBER { get; set; }
        public string OrderQty { get; set; }
        public string RecQty { get; set; }
        public string New_Ex_Factory { get; set; }
        public string s1 { get; set; }
        public string s2 { get; set; }
        public string s3 { get; set; }
        public string s4 { get; set; }
        public string s5 { get; set; }
        public string s6 { get; set; }
        public string s7 { get; set; }
        public string s8 { get; set; }
        public string s9 { get; set; }
        public string s10 { get; set; }
        public string s11 { get; set; }
        public string s12 { get; set; }
        public string s13 { get; set; }
        public string s14 { get; set; }
        public string s15 { get; set; }
        public string BalQty { get; set; }
        public string Desc { get; set; }
        public string BuyerId { get; set; }
        public string StyleName { get; set; }
        public string PrintID { get; set; }
        public string ColorID { get; set; }
    }

    public static DataTable GetData(string CompCode, string Date, string Depart, string styleId)
    {
        DataTable dtRecipie = null;
        SqlParameter[] param = new SqlParameter[5];
        param[0] = new SqlParameter("@chOrderDate", SqlDbType.VarChar);
        param[0].Value = Date;
        param[1] = new SqlParameter("@processId", SqlDbType.VarChar);
        param[1].Value = Depart;
        param[2] = new SqlParameter("@StyleId", SqlDbType.VarChar);
        param[2].Value = styleId;
        param[3] = new SqlParameter("@loginPremises", SqlDbType.VarChar);
        param[3].Value = CompCode;
        param[4] = new SqlParameter("@key_number", SqlDbType.VarChar);
        param[4].Value = Key_Number;
        dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectOrderDetail_new", param).Tables[0];
        return dtRecipie;
    }

    #endregion
    #region UpdatePPAfterChallan
    public static void UpdatePPAfterChallan(string ChallanNo, string KeyNumber, string TimeChecknew, string lblstyle)
    {
        CommanClass commanclass = new CommanClass();
        int ret = 0;
        ret = commanclass.Update_StyleAvgLog_new(TimeChecknew, ChallanNo, KeyNumber, "PP_AVG", lblstyle);
        string strminAvg = string.Empty;
        strminAvg = " Sp_Cutting_Mean_Avg '" + ChallanNo + "', 'PP_AVG' ";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strminAvg);
    }
    #endregion

    #region Save_AfterPP
    [WebMethod]
    public static int Save_AfterPP(ProductionAvg[] ProductionAvg, string dlljubber, string dllfromparty, string txtorderDate, string txtdelDate, string lblbuyer, string lblstyle,
     string lblkeynumber, string lblboquantity, string lblboqtywithExtra, string lbltotalqty, string txtareaRemark, string lblChallanNo
     , string Mode, string DeptId, string softusername, string LoginName, string Timecheck)
    {
        int checkPp = 0;
        try
        {
            TimeChecknew = Timecheck;

            string IP = "";
            string strHostName = "";
            DateTime datetime = Convert.ToDateTime(DateTime.Now.ToString());
            strHostName = System.Net.Dns.GetHostName();
            IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
            IPAddress[] addr = ipEntry.AddressList;
            IP = addr[1].ToString();
            string UserName = Environment.UserName;

            CommanClass commanclass = new CommanClass();
            string softUserName = commanclass.GetComputer_LanIP();
            Globle gb = new Globle();

            foreach (ProductionAvg row in ProductionAvg.ToList())
            {
                string Style_Fab_ID = row.Style_Fab_ID;
                string ppWidth = row.PP_Width;
                string ddlCutUom = row.ddlCutUom;
                string PrdAvg = row.revised_cutting_avg;
                string prdAvg = row.revised_cutting_avg;
                string Cutting_Avg = row.Cutting_Avg;
                string printid = row.print;
                string colourid = row.Colour;
                string qualityId = row.Quality;
                string fabid = row.Fabric;
                string ProcessFabric = row.Fab_Acc_Process;
                string keyNoPP = row.Key_number;
                string PurchaseUnit = row.punit;
                string MatType = row.Type;
                string SizeId = row.SIZEID;
                string LayerWastage = row.PP_Cut_Wastage;
                string CplPer = row.PP_CPL_Wastage;
                string DDLRemark = row.DDLRemark;
                string STYLE = row.STYLE;

                if (CplPer != "" && CplPer != "0")
                {
                    DDLRemark = "";
                }
                if (Cutting_Avg == "")
                {
                    //  ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Contact to EDP');", true);
                    //return false;
                }

                SqlParameter[] param = new SqlParameter[17];
                param[0] = new SqlParameter("@style_fabricId", SqlDbType.VarChar);
                param[0].Value = Style_Fab_ID;

                param[1] = new SqlParameter("@Revised_cut_avg", SqlDbType.Float);
                param[1].Value = Convert.ToDecimal((PrdAvg == "") ? 0 : Convert.ToDecimal(PrdAvg));

                param[2] = new SqlParameter("@Fin_Width", SqlDbType.Int);
                param[2].Value = Convert.ToDecimal((ppWidth == "") ? 0 : Convert.ToDecimal(ppWidth));

                param[3] = new SqlParameter("@Fin_UOM", SqlDbType.Int);
                param[3].Value = Convert.ToInt32((ddlCutUom == "") ? 0 : Convert.ToUInt32(ddlCutUom));

                param[4] = new SqlParameter("@mode", SqlDbType.Int);
                param[4].Value = "1";

                param[5] = new SqlParameter("@PP_Cut_Wastage", SqlDbType.Float);
                param[5].Value = Convert.ToDecimal((LayerWastage == "") ? 0 : Convert.ToDecimal(LayerWastage));

                param[6] = new SqlParameter("@PP_CPL_Wastage", SqlDbType.Float);
                param[6].Value = Convert.ToDecimal((CplPer == "") ? 0 : Convert.ToDecimal(CplPer));

                param[7] = new SqlParameter("@uom", SqlDbType.Int);
                param[7].Value = Convert.ToInt32((PurchaseUnit == "") ? 0 : Convert.ToUInt32(PurchaseUnit));

                param[8] = new SqlParameter("@fabric", SqlDbType.Int);
                param[8].Value = Convert.ToInt32(fabid);

                param[9] = new SqlParameter("@print", SqlDbType.Int);
                param[9].Value = Convert.ToInt32((printid == "") ? 0 : Convert.ToUInt32(printid));

                param[10] = new SqlParameter("@colour", SqlDbType.Int);
                param[10].Value = Convert.ToInt32((colourid == "") ? 0 : Convert.ToUInt32(colourid));

                param[11] = new SqlParameter("@quality", SqlDbType.Int);
                param[11].Value = Convert.ToInt32((qualityId == "") ? 0 : Convert.ToUInt32(qualityId));

                param[12] = new SqlParameter("@Fab_acc_Process", SqlDbType.VarChar);
                param[12].Value = ProcessFabric;

                param[13] = new SqlParameter("@MatType", SqlDbType.VarChar);
                param[13].Value = MatType;

                param[14] = new SqlParameter("@SizeID", SqlDbType.VarChar);
                param[14].Value = SizeId;

                param[15] = new SqlParameter("@PP_Remark", SqlDbType.VarChar);
                param[15].Value = DDLRemark;

                param[16] = new SqlParameter("@StyleID", SqlDbType.Int);
                param[16].Value = STYLE;

                checkPp = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderAfterPP", param);

                SqlParameter[] param5 = new SqlParameter[23];
                param5[0] = new SqlParameter("@style_fabricId", SqlDbType.Int);
                param5[0].Value = Style_Fab_ID;

                param5[1] = new SqlParameter("@Revised_cut_avg", SqlDbType.Float);
                param5[1].Value = Convert.ToDecimal((PrdAvg == "") ? 0 : Convert.ToDecimal(PrdAvg));

                param5[2] = new SqlParameter("@Fin_Width", SqlDbType.Int);
                param5[2].Value = Convert.ToDecimal((ppWidth == "") ? 0 : Convert.ToDecimal(ppWidth));

                param5[3] = new SqlParameter("@Fin_UOM", SqlDbType.Int);
                param5[3].Value = Convert.ToInt32((ddlCutUom == "") ? 0 : Convert.ToUInt32(ddlCutUom));

                param5[4] = new SqlParameter("@cUserName", SqlDbType.VarChar);
                param5[4].Value = UserName;

                param5[5] = new SqlParameter("@sUserName", SqlDbType.VarChar);
                param5[5].Value = LoginName;

                param5[6] = new SqlParameter("@CompNAme", SqlDbType.VarChar);
                param5[6].Value = softUserName;

                param5[7] = new SqlParameter("@key_number", SqlDbType.VarChar);
                param5[7].Value = lblkeynumber;

                param5[8] = new SqlParameter("@ch_ord_no", SqlDbType.VarChar);
                param5[8].Value = lblChallanNo;

                param5[9] = new SqlParameter("@timeCheck", SqlDbType.VarChar);
                param5[9].Value = TimeChecknew;//lbltimecheck.Text;

                param5[10] = new SqlParameter("@fabric", SqlDbType.Int);
                param5[10].Value = Convert.ToInt32(fabid);

                param5[11] = new SqlParameter("@print", SqlDbType.Int);
                param5[11].Value = Convert.ToInt32((printid == "") ? 0 : Convert.ToUInt32(printid));

                param5[12] = new SqlParameter("@colour", SqlDbType.Int);
                param5[12].Value = Convert.ToInt32((colourid == "") ? 0 : Convert.ToUInt32(colourid));

                param5[13] = new SqlParameter("@Quality", SqlDbType.Int);
                param5[13].Value = Convert.ToInt32((qualityId == "") ? 0 : Convert.ToUInt32(qualityId));

                param5[14] = new SqlParameter("@uom", SqlDbType.Int);
                param5[14].Value = Convert.ToInt32((PurchaseUnit == "") ? 0 : Convert.ToUInt32(PurchaseUnit));

                param5[15] = new SqlParameter("@Fab_acc_Process", SqlDbType.VarChar);
                param5[15].Value = ProcessFabric;

                param5[16] = new SqlParameter("@mode", SqlDbType.Int);
                param5[16].Value = "5";

                param5[17] = new SqlParameter("@PP_Cut_Wastage", SqlDbType.Float);
                param5[17].Value = Convert.ToDecimal((LayerWastage == "") ? 0 : Convert.ToDecimal(LayerWastage));

                param5[18] = new SqlParameter("@PP_CPL_Wastage", SqlDbType.Float);
                param5[18].Value = Convert.ToDecimal((CplPer == "") ? 0 : Convert.ToDecimal(CplPer));

                param5[19] = new SqlParameter("@SizeID", SqlDbType.VarChar);
                param5[19].Value = SizeId;

                param5[20] = new SqlParameter("@MatType", SqlDbType.VarChar);
                param5[20].Value = MatType;

                param5[21] = new SqlParameter("@PP_Remark", SqlDbType.VarChar);
                param5[21].Value = DDLRemark;

                param5[22] = new SqlParameter("@StyleID", SqlDbType.Int);
                param5[22].Value = STYLE;

                checkPp = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderAfterPP", param5);
            }


            foreach (ProductionAvg row in ProductionAvg.ToList())
            {
                string Style_Fab_ID = row.Style_Fab_ID;
                string ppWidth = row.PP_Width;
                string ddlCutUom = row.ddlCutUom;
                string PrdAvg = row.revised_cutting_avg;
                string prdAvg = row.revised_cutting_avg;
                string Cutting_Avg = row.Cutting_Avg;
                string printid = row.print;
                string colourid = row.Colour;
                string qualityId = row.Quality;
                string fabid = row.Fabric;
                string ProcessFabric = row.Fab_Acc_Process;
                string keyNoPP = row.Key_number;
                string PurchaseUnit = row.punit;
                string MatType = row.Type;
                string SizeId = row.SIZEID;
                string LayerWastage = row.PP_Cut_Wastage;
                string CplPer = row.PP_CPL_Wastage;
                string STYLE = row.STYLE;


                string str3 = string.Empty;
                if (Convert.ToDecimal(row.revised_cutting_avg.Trim()) == Convert.ToDecimal(gb.ConvertToFloat(row.revised_cutting_avg.Trim(), 0)))
                {
                    SqlParameter[] param2 = new SqlParameter[4];
                    param2[0] = new SqlParameter("@style_fabricId", SqlDbType.Int);
                    param2[0].Value = Style_Fab_ID;
                    param2[1] = new SqlParameter("@mode", SqlDbType.Int);
                    param2[1].Value = "3";
                    param2[2] = new SqlParameter("@MatType", SqlDbType.VarChar);
                    param2[2].Value = MatType;
                    param2[3] = new SqlParameter("@StyleID", SqlDbType.Int);
                    param2[3].Value = STYLE;
                    checkPp = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderAfterPP", param2);
                }
                else
                {
                    SqlParameter[] param3 = new SqlParameter[4];
                    param3[0] = new SqlParameter("@style_fabricId", SqlDbType.Int);
                    param3[0].Value = Style_Fab_ID;
                    param3[1] = new SqlParameter("@mode", SqlDbType.Int);
                    param3[1].Value = "4";
                    param3[2] = new SqlParameter("@MatType", SqlDbType.VarChar);
                    param3[2].Value = MatType;
                    param3[3] = new SqlParameter("@StyleID", SqlDbType.Int);
                    param3[3].Value = STYLE;
                    checkPp = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderAfterPP", param3);
                }
            }
        }
        catch { }

        if (checkPp > 0)
            return 1;
        else
            return 0;
    }

    public class ProductionAvg
    {
        public string Key_number { get; set; }
        public string Fabric { get; set; }
        public string FabricName { get; set; }
        public string Type { get; set; }
        public string Colour { get; set; }
        public string colourName { get; set; }
        public string print { get; set; }
        public string PrintName { get; set; }
        public string Quality { get; set; }
        public string qualityName { get; set; }
        public string UOM { get; set; }
        public string Fab_Acc_Process { get; set; }
        public string Style_Fab_ID { get; set; }
        public string width { get; set; }
        public string Fabric_type { get; set; }
        public string Purchase_type { get; set; }
        public string PurchaseName { get; set; }
        public string iunit { get; set; }
        public string UNITS { get; set; }
        public string punit { get; set; }
        public string DESCRIPTION { get; set; }
        public string Cutting_Avg { get; set; }
        public string Final_UOM { get; set; }
        public string PP_Width { get; set; }
        public string revised_cutting_avg { get; set; }
        public string PP_Cut_Wastage { get; set; }
        public string PP_CPL_Wastage { get; set; }
        public string CplReq { get; set; }
        public string SIZEID { get; set; }
        public string ddlCutUom { get; set; }
        public string DDLRemark { get; set; }
        public string STYLE { get; set; }
    }
    #endregion

    #region BindGridWidth
    [WebMethod]
    public static List<Dictionary<string, object>> BindGridWidth(string EdpNos, string KeyNo, string DeptID, string Ch_ord_no, string StyleID)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
            param[0].Value = KeyNo;
            param[1] = new SqlParameter("@EDPNumber", SqlDbType.VarChar);
            param[1].Value = EdpNos;
            param[2] = new SqlParameter("@DepartId", SqlDbType.Int);
            param[2].Value = DeptID;
            param[3] = new SqlParameter("@Ch_ord_no", SqlDbType.VarChar);
            param[3].Value = Ch_ord_no;
            param[4] = new SqlParameter("@StyleID", SqlDbType.VarChar);
            param[4].Value = StyleID;
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_Cutting_Bom_Show_PP", param).Tables[0];
        }
        catch
        {
        }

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
    #endregion
    #region Check Session
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CountSession()
    {
        string retVal = "1";


        if (Premises == "" || DeptId == "" || LoginName == null || Mode == null || Mode == "")
        {
            retVal = "0";
        }
        else if (HttpContext.Current.Session.Count == 0)
        {
            retVal = "0";
        }

        else if (HttpContext.Current.Session.Count > 0)
        {
            retVal = "1";
        }

        return retVal;

    }
    #endregion
    #region Bind GetDeliveryDateFun
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CDelDate[] GetDeliveryDateFun(string key_number)
    {
        DataTable dt = new DataTable();
        List<CDelDate> details = new List<CDelDate>();

        string str = "SELECT CONVERT(varchar(15), MIN(FIRST_DELIVERY_DATE),105) FIRST_DELIVERY_DATE FROM STYLE_SIZE_DELIVERY  WHERE KEY_NUMBER='" + key_number + "'";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CDelDate DelDate = new CDelDate();
            DelDate.FIRST_DELIVERY_DATE = dtrow["FIRST_DELIVERY_DATE"].ToString();
            details.Add(DelDate);
        }

        return details.ToArray();
    }
    public class CDelDate
    {
        public string FIRST_DELIVERY_DATE { get; set; }
    }
    #endregion
    #region Get Challan Detail
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CChallan[] GetChallanDetail(string KeyNo, string StyleId)
    {
        List<CChallan> details = new List<CChallan>();

        CommanClass commanclass = new CommanClass();
        string str = "SP_OLGetChallanDetail '" + KeyNo + "','" + StyleId + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        CChallan ChallanDetail = new CChallan();

        if (dt.Rows.Count > 0)
        {
            ChallanDetail.CompCode = dt.Rows[0]["CompCode"].ToString();
            ChallanDetail.STYLE = dt.Rows[0]["STYLE"].ToString();
            ChallanDetail.STYLENo = dt.Rows[0]["STYLENO"].ToString();
            ChallanDetail.BuyerID = dt.Rows[0]["BuyerId"].ToString();
            ChallanDetail.BUYERNAME = dt.Rows[0]["BuyerName"].ToString();
            ChallanDetail.keyNo = dt.Rows[0]["KEY_NUMBER"].ToString();
            ChallanDetail.SIZE_TYPE = dt.Rows[0]["SIZE_TYPE"].ToString();
            ChallanDetail.BOQty = dt.Rows[0]["BOQty"].ToString();
            ChallanDetail.BOQtyWExtra = dt.Rows[0]["BOWithExtra"].ToString();
        }

        details.Add(ChallanDetail);
        return details.ToArray();
    }
    public class CChallan
    {

        public string CompCode { get; set; }
        public string STYLE { get; set; }
        public string STYLENo { get; set; }
        public string BUYERNAME { get; set; }
        public string BuyerID { get; set; }
        public string keyNo { get; set; }

        public string SIZE_TYPE { get; set; }
        public string BOQty { get; set; }
        public string BOQtyWExtra { get; set; }

    }
    #endregion
    #region Check StyleWise Data
    [WebMethod]
    public static int CheckStyleWiseData(string lblbuyer, string lblstyle, string txtorderDate, string Mode, string DeptId, string Comp_Code)
    {

        DataTable dtStyleCheck = GetData(Comp_Code, txtorderDate, DeptId, lblstyle);
        if (dtStyleCheck.Rows.Count > 0 || Mode.Trim().ToUpper() == "EDIT")
            return 1;
        else
            return 0;
    }
    #endregion

    #region Set Permission
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Permission[] GetPermission(string LoginName, string ChallanNo)
    {
        GGWebService WService = new GGWebService();
        DataTable dt = new DataTable();
        List<Permission> details = new List<Permission>();
        Permission Permision = new Permission();
        dt = WService.GetPermissions("CUTTINGORDER", LoginName);

        DataView Dv = dt.DefaultView;

        string str = " Select isnull(max(Lock),0) from Production where Ch_Ord_No = '" + ChallanNo + "'";
        DataTable DTable = new DataTable();
        DTable = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        Dv.RowFilter = "PermissionName = 'PARTYCHANGE' ";
        Permision.PARTYCHANGE = Dv.Count == 0 ? "0" : "1";

        if (DTable.Rows.Count > 0 && Permision.PARTYCHANGE == "1")
            Permision.PARTYCHANGE = DTable.Rows[0][0].ToString() == "2" ? "0" : "1"; ;

        Dv.RowFilter = "PermissionName = 'AVGDIFF' ";
        Permision.AVGDIFF = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = "PermissionName = 'SPECIAL RIGHTS' ";
        Permision.SPECIAL = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = "PermissionName = 'DeleteChallan' ";
        Permision.DeleteChallan = Dv.Count == 0 ? "0" : "1";

        details.Add(Permision);

        return details.ToArray();
    }
    public class Permission
    {
        public string PARTYCHANGE { get; set; }
        public string AVGDIFF { get; set; }
        public string SPECIAL { get; set; }
        public string DeleteChallan { get; set; }
    }
    #endregion

    #region Delete Challan
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string Delete(string ChallanNo)
    {
        string DeleteMsg = string.Empty;
        string str = string.Empty;
        str = "DeleteProdDoc '" + ChallanNo + "'";
        DeleteMsg = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return DeleteMsg.ToString();
    }
    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckPOLock(string Key_Numbers, string StyleIds)
    {
        string FMsg = "";
        string sql = "  Select EOD.KEY_NUMBER,S.STYLENO,S.id StyleID, min(EOD.PO_Confirm) PO_Confirm ";
        sql += " from   EXPORT_ORDER_Detail EOD ";
        sql += "         Left Join STYLE_SIZE_DELIVERY SSD on EOD.EDP_NUMBER = SSD.EDP_NUMBER ";
        sql += "         Left Join Style S on EOD.Style = S.id ";
        sql += " where EOD.KEY_NUMBER in  (Select item from dbo.split('" + Key_Numbers + "', ','))  ";
        sql += "          and EOD.Style in  (Select item from dbo.split('" + StyleIds + "', ',')) ";
        sql += "          and SSD.Status <> 'Cancelled' and S.Buyer =  3282 ";
        sql += " Group by EOD.KEY_NUMBER,S.STYLENO,S.id ";
        sql += " having ISNULL(min(EOD.PO_Confirm), 0) = 0 ";

        DataTable dtPO_Summary = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, sql).Tables[0];
        if (dtPO_Summary.Rows.Count > 0)
        {
            FMsg = "<b>Breakup confirmation pending</b> <br/>";
            //FMsg += "Please send a signed copy of the PO Summary report to rishma#richagroup.com.<br/><br/>";
            FMsg += "Please upload signed order summary.<br/><br/>";// (sign to upload )
            FMsg += " You can download summary of ";
            foreach (DataRow row in dtPO_Summary.Rows)
            {
                FMsg += " <a href ='/Reports/ReportGetData.aspx?KeyNo=" + row["KEY_NUMBER"] + "&StyleID=" + row["StyleID"] + "&ReportName=BuyerOrder&Option=0&PrintCopy=0' target='_blank' > " + row["STYLENO"] + " </a>, ";
            }
            //FMsg += " (pdf sign)";
        }

        return FMsg;
    }

}

