using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_New_Entry_Order_ShipmentOrder_ShipmentOrderNew : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {

        string DeptID = string.Empty;
        string Compcode = string.Empty;
        string UserName = string.Empty;
        string prefix_c = string.Empty;
        string CompanyID = string.Empty;

        if (Request.QueryString["Dept_Id"] != null && Session["CookieConnection"] != null)
        {
            Compcode = Session["CookieConnection"].ToString();
            DeptID = Request.QueryString["Dept_Id"].ToString();
            UserName = Session["LoginName"].ToString();

            string str = "Select Case when C.prefix_c = 'GI' then Case when C.prefix_c = 'GI' and 'GINOIDA001' = '" + Compcode  + "' then 'GN' else'GG' end else Left(C.prefix_c,1) end prefix_c,C.id CompanyID   from PREMISES P inner join company C on C.id = P.companyid  where P.Work_Online ='Y' and P.CompCode ='" + Compcode + "'";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            foreach(DataRow row in dt.Rows){
                prefix_c = row["prefix_c"].ToString();
                CompanyID = row["CompanyID"].ToString();
            }

        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expired');", true);
            return;
        }

        var ApiPort = "http://localhost:50229/api/";
        ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadCallEditMethod('" + Compcode + "','" + DeptID + "','" + UserName + "','" + prefix_c 
            + "','" + CompanyID + "','" + ApiPort + "');", true);
    }

    #region Bind Grid
    [WebMethod]
    public static List<Dictionary<string, object>> GetShipMentDetaildata(string KeyNumber, string Depid, string PoNumber, string Compcode, string AllEdpNo)
    {
        string str = "";
        DataTable dtData = new DataTable();
        DataTable dtFilter = new DataTable();
        if (KeyNumber != "" && KeyNumber != "0")
        {            
            str = "Ol_ShipmentOrderFillData '" + KeyNumber + "','" + Depid + "','" + Compcode + "','" + AllEdpNo + "'";
            dtData = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        }
        if (PoNumber != "0")
        {
            string query = "PoNumber in (" + PoNumber + ")";
            DataView view = new DataView(dtData);
            view.RowFilter = query;

            dtFilter = view.ToTable();
        }
        
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dtFilter.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dtFilter.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }
        return rows;
    }
    #endregion

    #region Bind Jobber
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static JobberName[] BindJobber()
    {
        string str = "";
        DataTable dt = new DataTable();
        List<JobberName> details = new List<JobberName>();
        str = " Select * from (Select 0 Id,'-Select-' Alias Union ";
        str += "SELECT PTY_MT.ID,PTY_MT.Alias FROM PTY_MT INNER JOIN jobberPro ON PTY_MT.Id = jobberPro.ptyName INNER JOIN PTY_MT_Type ";
        str += " ON PTY_MT.Id = PTY_MT_Type.PTY_MTID WHERE jobberPro.jobType = 'Packer' AND (PTY_MT.TYPE = 'Jobber' Or Pty_Mt_Type.Type= 'Jobber') ";
        str += " GROUP BY PTY_MT.ID,PTY_MT.Alias)P  Order by CASE WHEN Id <> 0 then Alias end  ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {

            JobberName user = new JobberName();
            user.Id = dtrow["Id"].ToString();
            user.Jobber = dtrow["Alias"].ToString();
            details.Add(user);
        }

        return details.ToArray();
    }
    public class JobberName
    {
        public string Id { get; set; }
        public string Jobber { get; set; }
    }
    #endregion
    #region Generate Challan
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetChallan(string CompCode, string ChDate, string Buyer, string Dept_Id)
    {
        string str = "";
        DataTable dt = new DataTable();

        string Newchallan = "";
        str = "Select dbo.[OL_Fun_Generate_Chalan_ShippedOrder] ('" + CompCode + "','" + ChDate + "','" + Buyer + "'," + int.Parse(Dept_Id) + ",0) ChalanNo";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0)
            Newchallan = dt.Rows[0]["ChalanNo"].ToString();


        return Newchallan;
    }

    #endregion
    #region Bind Prod Premises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ProdPremisesName[] BindProdPremises()
    {
        string str = "";
        DataTable dtPremises = new DataTable();
        List<ProdPremisesName> details = new List<ProdPremisesName>();

        str = "Select * from (Select '0' Id,'-Select-' PREMISES,'0' CompCode union Select Id,PREMISES,ltrim(rtrim(CompCode))CompCode from PREMISES where Work_Prod='Y') P";
        dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dtPremises.Rows)
        {

            ProdPremisesName user = new ProdPremisesName();
            user.Premises = dtrow["PREMISES"].ToString();
            user.Compcode = dtrow["CompCode"].ToString();
            details.Add(user);
        }

        return details.ToArray();
    }
    public class ProdPremisesName
    {
        public string Premises { get; set; }
        public string Compcode { get; set; }
    }
    #endregion
    #region Bind Buyer
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static BuyerNameDet[] BindBuyer(string Shipped, string Challanno)
    {
        string str = "";
        DataTable dtPremises = new DataTable();
        List<BuyerNameDet> details = new List<BuyerNameDet>();

        str = "OL_BindShipmentDropDown '','',''," + Shipped + ",'" + Challanno + "'";
        dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        DataView dv = dtPremises.DefaultView;
        dv.Sort = "BuyerName";
        dtPremises = dv.ToTable(true, "BuyerId", "BuyerName", "Jobber");

        foreach (DataRow dtrow in dtPremises.Rows)
        {

            BuyerNameDet user = new BuyerNameDet();
            user.Id = dtrow["BuyerId"].ToString();
            user.BuyerName = dtrow["BuyerName"].ToString();
            user.Jobber = dtrow["Jobber"].ToString();
            details.Add(user);
        }

        return details.ToArray();
    }
    public class BuyerNameDet
    {
        public string Id { get; set; }
        public string BuyerName { get; set; }
        public string Jobber { get; set; }
    }
    #endregion
    #region Bind Style
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static StyleNameDet[] BindStyle(string BuyerId, string Shipped, string Challanno)
    {
        string str = "";
        DataTable dtPremises = new DataTable();
        List<StyleNameDet> details = new List<StyleNameDet>();

        str = "OL_BindShipmentDropDown '" + BuyerId + "','',''," + Shipped + ",'" + Challanno + "'";
        dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        DataView dv = dtPremises.DefaultView;
        dv.Sort = "STYLENO";
        dtPremises = dv.ToTable(true, "StyleID", "STYLENO");

        foreach (DataRow dtrow in dtPremises.Rows)
        {

            StyleNameDet user = new StyleNameDet();
            user.Id = dtrow["StyleID"].ToString();
            user.Style = dtrow["STYLENO"].ToString();
            details.Add(user);
        }

        return details.ToArray();
    }
    public class StyleNameDet
    {
        public string Id { get; set; }
        public string Style { get; set; }
    }
    #endregion
    #region Bind Key Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static KeyNoDet[] BindKeyNumber(string BuyerId, string StyleId, string Shipped, string Challanno)
    {
        string str = "";
        DataTable dtPremises = new DataTable();
        List<KeyNoDet> details = new List<KeyNoDet>();

        str = "OL_BindShipmentDropDown '" + BuyerId + "','" + StyleId + "',''," + Shipped + ",'" + Challanno + "'";
        dtPremises = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        DataView dv = dtPremises.DefaultView;
        dv.Sort = "KEY_NUMBER";
        dtPremises = dv.ToTable(true, "KEY_NUMBER");

        foreach (DataRow dtrow in dtPremises.Rows)
        {
            KeyNoDet user = new KeyNoDet();
            user.KeyNumber = dtrow["KEY_NUMBER"].ToString();
            details.Add(user);
        }

        return details.ToArray();
    }
    public class KeyNoDet
    {
        public string KeyNumber { get; set; }
    }
    #endregion
    #region Bind Jobber Address
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetJobberAddress(string jobber)
    {
        string str = "";
        string JobberAddress = "";

        str = "GetJobberAddress " + jobber + "";
        JobberAddress = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return JobberAddress;
    }

    #endregion
    #region Bind Party
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PartyName[] BindParty(string CompCode)
    {
        DataTable dt = new DataTable();
        List<PartyName> details = new List<PartyName>();
        string str = "Sp_BindParty_ShipmentChallan '" + CompCode + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        foreach (DataRow dtrow in dt.Rows)
        {

            PartyName Party = new PartyName();
            Party.Id = dtrow["Id"].ToString();
            Party.Name = dtrow["Name"].ToString();
            details.Add(Party);
        }

        return details.ToArray();
    }
    public class PartyName
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
    #endregion
    #region Bind Challan
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ChallanNo[] BindChallanNo(string CompCode, string PartyId, string PoProcessType)
    {

        DataTable dt = new DataTable();
        List<ChallanNo> details = new List<ChallanNo>();

        string str = "SP_BindCh_OrdNo '" + CompCode + "'," + PartyId + "," + PoProcessType + "";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];


        foreach (DataRow dtrow in dt.Rows)
        {

            ChallanNo ChOrdNo = new ChallanNo();
            ChOrdNo.ChordNo = dtrow["Ch_ORd_No"].ToString();

            details.Add(ChOrdNo);
        }

        return details.ToArray();
    }
    public class ChallanNo
    {
        public string ChordNo { get; set; }

    }
    #endregion
    #region Bind Main Grid
    [WebMethod]
    public static List<Dictionary<string, object>> BindJquerySearchGrid(string Ch_ordNo, string CompCode, string POProcessType, string PartyId, string Ch_ordDate, string PopupType)
    {


        DataTable dt = new DataTable();
        string str = "";
        if (!Ch_ordNo.Trim().Contains("SLO"))
        {
            if (PopupType == "0")
                str = "OL_SPSearchBindSHipmentOrder '" + Ch_ordNo.Trim() + "','" + CompCode.Trim() + "','31','" + Ch_ordDate + "','" + (PartyId == "0" ? "" : PartyId) + "'";
            else
                str = "OL_SPSearchBindSHipmentOrder '" + Ch_ordNo.Trim() + "','" + CompCode.Trim() + "','" + POProcessType.Trim() + "','" + Ch_ordDate + "','" + (PartyId == "0" ? "" : PartyId) + "'";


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
            }
            rows.Add(row);
        }
        return rows;
    }
    #endregion
    #region Bind Currency
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CurrencyDet[] BindCurrency()
    {

        DataTable dt = new DataTable();
        List<CurrencyDet> details = new List<CurrencyDet>();

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, " select distinct Currency from COUNTRY where Currency <>''  Order by Currency asc").Tables[0];



        foreach (DataRow dtrow in dt.Rows)
        {

            CurrencyDet CurrDet = new CurrencyDet();
            CurrDet.Currency = dtrow["Currency"].ToString();

            details.Add(CurrDet);
        }

        return details.ToArray();
    }
    public class CurrencyDet
    {
        public string Currency { get; set; }

    }
    #endregion
    #region Bind Currency Rate
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BindCurrRate(string CurrName)
    {

        DataTable dt = new DataTable();


        string str = "Select top 1 Rate from currencyConv where currency='" + CurrName + "' and  toDate< GETDATE() order by toDate desc";
        string MaxRate = "";
        MaxRate = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        return MaxRate;
    }

    #endregion
    #region Bind Po Number
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PoNo[] BindPoNumber(string KeyNo, string Shipped)
    {
        DataTable dt = new DataTable();
        List<PoNo> details = new List<PoNo>();

        string str = "OL_BindShipmentDropDown '','','" + KeyNo + "'," + Shipped + "";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];



        foreach (DataRow dtrow in dt.Rows)
        {

            PoNo PONUMBER = new PoNo();
            PONUMBER.PONUMBER = dtrow["PONUMBER"].ToString();

            details.Add(PONUMBER);
        }

        return details.ToArray();
    }

    public class PoNo
    {
        public string PONUMBER { get; set; }

    }
    #endregion
    #region Bind Buyer Address
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static BuyerAddressDet[] BindBuyerAddress()
    {

        DataTable dt = new DataTable();
        List<BuyerAddressDet> details = new List<BuyerAddressDet>();

        string str = "SELECT Distinct M.ID, M.NAME FROM PTY_MT m Left JOIN PTY_MT_Type  d ON m.Id = D.PTY_MTID    Where D.type = 'Store' Order by 2";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            BuyerAddressDet BuyerAdd = new BuyerAddressDet();
            BuyerAdd.Id = dtrow["ID"].ToString();
            BuyerAdd.NAME = dtrow["NAME"].ToString();

            details.Add(BuyerAdd);
        }

        return details.ToArray();
    }
    public class BuyerAddressDet
    {
        public string Id { get; set; }
        public string NAME { get; set; }

    }
    #endregion
    #region Bind Final destination Country
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CountryName[] BindCountry()
    {

        DataTable dt = new DataTable();
        List<CountryName> details = new List<CountryName>();

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "Select Id,Country from Country order by COUNTRY").Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            CountryName Countryname = new CountryName();
            Countryname.Id = dtrow["ID"].ToString();
            Countryname.Country = dtrow["Country"].ToString();

            details.Add(Countryname);
        }

        return details.ToArray();
    }
    public class CountryName
    {
        public string Id { get; set; }
        public string Country { get; set; }

    }
    #endregion

    #region Save GridData
    [WebMethod]
    public static string SaveMainGrid(GridJdata[] GridJdatam, string manuPremises, string AllEdpNo, string WorkFrom,
            GridCatondata[] GridJdata, string CartonChallanNo, string Compcode, string UpdateFlag, string ChallanDt, string BuyerName, string AliasCompany)
    {
        int ret = 0;

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();
        string Login = "", UserName = HttpContext.Current.Session["LoginName"].ToString(); ;

        string LogS = " GetProductionLogTransNo '" + ChallanDt + "' ";
        var TransNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

        LogS = " Sp_Production_log '" + CartonChallanNo + "','" + ChallanDt + "','" + TransNo + "', 'Before','" + UserName + "', '" + HttpContext.Current.Request.UserHostAddress + "',31";
        SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);


        using (SqlTransaction trans = conn.BeginTransaction(IsolationLevel.ReadUncommitted))
        {
            try
            {
           
                if (UpdateFlag == "1")
                {




                    string StrDel = " INSERT INTO Production_Log ( ";
                    StrDel += " [year], [co], [processType], [poProcessType], [factoryPrefix], [party], [delv_dt], [Ch_Ord_No], [Ch_Ord_Dt], [orderDt], [pty_ch_no], [pty_ch_dt], [keyNo], [edpNo], ";
                    StrDel += " [s1], [s2], [s3], [s4], [s5], [s6], [s7], [s8], [s9], [s10], [S11], [S12], [S13], [S14],[S15], [embType], [pallaType], [mainPoNo], [mainParty], ";
                    StrDel += " [Remark], [CID], [SENDWNO], [From_Party], [DayNight], [UserName], [CompName], [DTTM], [Team], [Supervisor], [Operator], [Checker], [Piece], [CompCode], ";
                    StrDel += " [GimsUsr], [UnitId], [Party_Copy],[Drawing_Man], [Cutter], [Drawing_Rate], [Cutt_Rate], [Drawing_Amt], [Cutting_Amt], [TagBillPass], [TagBillNo],  ";
                    StrDel += " [TagBillQty], [BookNo], [fprint], [CLRem], [LockChallan], [Tailor_Payment_Date], [Ship_Confirm], [Entry_dt], [Gate_copy], [Packing_Copy], ";
                    StrDel += " [Record_copy], [Recv_Copy], [Edp_Copy], [Old_Party], [WorkType], [CostType], [Cost], [NoofLine], [CompleteFlag], [add_username],Act_CompCode ";
                    StrDel += " ,WorkFrom,JobberToBePrint,ActionType,ActionUser,ActionDate,AliasCompany)	";
                    StrDel += "  Select [year], [co], [processType], [poProcessType], [factoryPrefix], [party], [delv_dt], [Ch_Ord_No], [Ch_Ord_Dt], [orderDt], [pty_ch_no], [pty_ch_dt], [keyNo], [edpNo],  ";
                    StrDel += " [s1], [s2], [s3], [s4], [s5], [s6], [s7], [s8], [s9], [s10], [S11], [S12], [S13], [S14],[S15], [embType], [pallaType], [mainPoNo], [mainParty], ";
                    StrDel += " [Remark], [CID], [SENDWNO], [From_Party], [DayNight], [UserName], [CompName], [DTTM], [Team], [Supervisor], [Operator], [Checker], [Piece], [CompCode], ";
                    StrDel += " [GimsUsr], [UnitId], [Party_Copy],[Drawing_Man], [Cutter], [Drawing_Rate], [Cutt_Rate], [Drawing_Amt], [Cutting_Amt], [TagBillPass], [TagBillNo],  ";
                    StrDel += " [TagBillQty], [BookNo], [fprint], [CLRem], [LockChallan], [Tailor_Payment_Date], [Ship_Confirm], [Entry_dt], [Gate_copy], [Packing_Copy], ";
                    StrDel += " [Record_copy], [Recv_Copy], [Edp_Copy], [Old_Party], [WorkType], [CostType], [Cost], [NoofLine], [CompleteFlag], [add_username],Act_CompCode ";
                    StrDel += " ,WorkFrom,JobberToBePrint,'Edit','" + HttpContext.Current.Session["LoginName"].ToString() + "',getdate(),AliasCompany from Production  where Ch_Ord_No = '" + CartonChallanNo + "' ";
                    ret = int.Parse(SqlHelper.ExecuteNonQuery(trans, CommandType.Text, StrDel).ToString());

                    StrDel = "SP_OLDeleteShipmentChallan '" + CartonChallanNo + "',31 ";
                    ret = int.Parse(SqlHelper.ExecuteNonQuery(trans, CommandType.Text, StrDel).ToString());
                }
                else
                {
                    string str = "Select dbo.[OL_Fun_Generate_Chalan_ShippedOrder] ('" + Compcode + "','" + ChallanDt + "','" + BuyerName + "',31,0) ChalanNo";
                    CartonChallanNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
                }

                //string ChallanNo = "";
                if (CartonChallanNo != "")
                {
                    foreach (GridJdata row in GridJdatam.ToList())
                    {
                        if (row.CurrRate != "" || row.CurrRate != "0")
                        {
                            SqlParameter[] paramsToStore = new SqlParameter[66];

                            paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                            paramsToStore[0].Value = row.KeyNo.Trim();

                            paramsToStore[1] = new SqlParameter("@Print", SqlDbType.Int);
                            paramsToStore[1].Value = int.Parse((row.Print == "" ? "0" : row.Print));

                            paramsToStore[2] = new SqlParameter("@Color", SqlDbType.Int);
                            paramsToStore[2].Value = int.Parse((row.Colour == "" ? "0" : row.Colour));

                            paramsToStore[3] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
                            paramsToStore[3].Value = CartonChallanNo;// row.ChallanNo;
                            //ChallanNo = row.ChallanNo;
                            paramsToStore[4] = new SqlParameter("@S1", SqlDbType.Int);
                            paramsToStore[4].Value = int.Parse((row.CurrQty1.Trim() == "" ? "0" : row.CurrQty1.Trim()));

                            paramsToStore[5] = new SqlParameter("@S2", SqlDbType.Int);
                            paramsToStore[5].Value = int.Parse((row.CurrQty2.Trim() == "" ? "0" : row.CurrQty2.Trim()));

                            paramsToStore[6] = new SqlParameter("@S3", SqlDbType.Int);
                            paramsToStore[6].Value = int.Parse((row.CurrQty3.Trim() == "" ? "0" : row.CurrQty3.Trim()));

                            paramsToStore[7] = new SqlParameter("@S4", SqlDbType.Int);
                            paramsToStore[7].Value = int.Parse((row.CurrQty4.Trim() == "" ? "0" : row.CurrQty4.Trim()));

                            paramsToStore[8] = new SqlParameter("@S5", SqlDbType.Int);
                            paramsToStore[8].Value = int.Parse((row.CurrQty5.Trim() == "" ? "0" : row.CurrQty5.Trim()));

                            paramsToStore[9] = new SqlParameter("@S6", SqlDbType.Int);
                            paramsToStore[9].Value = int.Parse((row.CurrQty6.Trim() == "" ? "0" : row.CurrQty6.Trim()));

                            paramsToStore[10] = new SqlParameter("@S7", SqlDbType.Int);
                            paramsToStore[10].Value = int.Parse((row.CurrQty7.Trim() == "" ? "0" : row.CurrQty7.Trim()));

                            paramsToStore[11] = new SqlParameter("@S8", SqlDbType.Int);
                            paramsToStore[11].Value = int.Parse((row.CurrQty8.Trim() == "" ? "0" : row.CurrQty8.Trim()));

                            paramsToStore[12] = new SqlParameter("@S9", SqlDbType.Int);
                            paramsToStore[12].Value = int.Parse((row.CurrQty9.Trim() == "" ? "0" : row.CurrQty9.Trim()));

                            paramsToStore[13] = new SqlParameter("@S10", SqlDbType.Int);
                            paramsToStore[13].Value = int.Parse((row.CurrQty10.Trim() == "" ? "0" : row.CurrQty10.Trim()));

                            paramsToStore[14] = new SqlParameter("@S11", SqlDbType.Int);
                            paramsToStore[14].Value = int.Parse((row.CurrQty11.Trim() == "" ? "0" : row.CurrQty11.Trim()));

                            paramsToStore[15] = new SqlParameter("@S12", SqlDbType.Int);
                            paramsToStore[15].Value = int.Parse((row.CurrQty12.Trim() == "" ? "0" : row.CurrQty12.Trim()));

                            paramsToStore[16] = new SqlParameter("@S13", SqlDbType.Int);
                            paramsToStore[16].Value = int.Parse((row.CurrQty13.Trim() == "" ? "0" : row.CurrQty13.Trim()));

                            paramsToStore[17] = new SqlParameter("@S14", SqlDbType.Int);
                            paramsToStore[17].Value = int.Parse((row.CurrQty14.Trim() == "" ? "0" : row.CurrQty14.Trim()));

                            paramsToStore[18] = new SqlParameter("@S15", SqlDbType.Int);
                            paramsToStore[18].Value = int.Parse((row.CurrQty15.Trim() == "" ? "0" : row.CurrQty15.Trim()));

                            paramsToStore[19] = new SqlParameter("@Rate", SqlDbType.Float);
                            paramsToStore[19].Value = (row.Rate == "" ? "0" : row.Rate);

                            paramsToStore[20] = new SqlParameter("@CartonFrom", SqlDbType.Int);
                            paramsToStore[20].Value = (row.CartnFrom == "" ? "0" : row.CartnFrom);

                            paramsToStore[21] = new SqlParameter("@CartonTo", SqlDbType.Int);
                            paramsToStore[21].Value = (row.CartnTo == "" ? "0" : row.CartnTo);

                            paramsToStore[22] = new SqlParameter("@InvoiceNo", SqlDbType.VarChar);
                            paramsToStore[22].Value = row.InvoiceNo;

                            paramsToStore[23] = new SqlParameter("@Status", SqlDbType.VarChar);
                            paramsToStore[23].Value = row.Status;

                            paramsToStore[24] = new SqlParameter("@PoProcessType", SqlDbType.Int);
                            paramsToStore[24].Value = row.PoProcessType;

                            paramsToStore[25] = new SqlParameter("@remark", SqlDbType.VarChar);
                            paramsToStore[25].Value = row.Remarks;

                            paramsToStore[26] = new SqlParameter("@Date", SqlDbType.VarChar);
                            paramsToStore[26].Value = row.OrderDate;

                            paramsToStore[27] = new SqlParameter("@CompCode", SqlDbType.VarChar);
                            paramsToStore[27].Value = row.CompCode;

                            paramsToStore[28] = new SqlParameter("@party", SqlDbType.VarChar);
                            paramsToStore[28].Value = row.Jobber;

                            paramsToStore[29] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                            paramsToStore[29].Value = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"].ToString();

                            paramsToStore[30] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                            paramsToStore[30].Value = row.LoginName;
                            Login = row.LoginName;

                            paramsToStore[31] = new SqlParameter("@VehicleNo", SqlDbType.VarChar);
                            paramsToStore[31].Value = row.VehicleNo;

                            paramsToStore[32] = new SqlParameter("@Curr", SqlDbType.VarChar);
                            paramsToStore[32].Value = row.Currency;

                            paramsToStore[33] = new SqlParameter("@Curr_rate", SqlDbType.Float);
                            paramsToStore[33].Value = (row.CurrRate == "" ? "0" : row.CurrRate);

                            paramsToStore[34] = new SqlParameter("@Amount", SqlDbType.Float);
                            paramsToStore[34].Value = 0;

                            paramsToStore[35] = new SqlParameter("@Amount_inr", SqlDbType.Float);
                            paramsToStore[35].Value = 0;

                            paramsToStore[36] = new SqlParameter("@BuyerAdd", SqlDbType.Int);
                            paramsToStore[36].Value = (row.BuyerAddress == "" ? "0" : row.BuyerAddress);

                            paramsToStore[37] = new SqlParameter("@Duty", SqlDbType.Float);
                            paramsToStore[37].Value = (row.Duty == "" ? "0" : row.Duty);

                            paramsToStore[38] = new SqlParameter("@Stax", SqlDbType.Float);
                            paramsToStore[38].Value = (row.Stax == "" ? "0" : row.Stax);

                            paramsToStore[39] = new SqlParameter("@Disc_Per", SqlDbType.Float);
                            paramsToStore[39].Value = (row.Disc_Per == "" ? "0" : row.Disc_Per);

                            paramsToStore[40] = new SqlParameter("@Freight", SqlDbType.Float);
                            paramsToStore[40].Value = (row.Freight == "" ? "0" : row.Freight);

                            paramsToStore[41] = new SqlParameter("@Penalty_Per", SqlDbType.Float);
                            paramsToStore[41].Value = (row.Penalty == "" ? "0" : row.Penalty);

                            paramsToStore[42] = new SqlParameter("@ShippedMode", SqlDbType.VarChar);
                            paramsToStore[42].Value = row.ShippedMode;

                            paramsToStore[43] = new SqlParameter("@ContainerNo", SqlDbType.VarChar);
                            paramsToStore[43].Value = row.ContainerNo;

                            paramsToStore[44] = new SqlParameter("@DriverName", SqlDbType.VarChar);
                            paramsToStore[44].Value = row.DriverName;

                            paramsToStore[45] = new SqlParameter("@DriverID", SqlDbType.VarChar);
                            paramsToStore[45].Value = row.DriverID;

                            paramsToStore[46] = new SqlParameter("@FinalDest", SqlDbType.VarChar);
                            paramsToStore[46].Value = row.FinalDestination;

                            paramsToStore[47] = new SqlParameter("@Ownvehicle", SqlDbType.VarChar);
                            paramsToStore[47].Value = row.OwnVehicle;

                            paramsToStore[48] = new SqlParameter("@FreightType", SqlDbType.VarChar);
                            paramsToStore[48].Value = row.FreightType;

                            paramsToStore[49] = new SqlParameter("@ActCompcode", SqlDbType.VarChar);
                            paramsToStore[49].Value = row.ActCompcode;

                            paramsToStore[50] = new SqlParameter("@CalQty", SqlDbType.Float);
                            paramsToStore[50].Value = (row.BalCurrent == "" ? "0" : row.BalCurrent);

                            paramsToStore[51] = new SqlParameter("@PO_No", SqlDbType.VarChar);
                            paramsToStore[51].Value = row.PoNumber;

                            paramsToStore[52] = new SqlParameter("@Desc", SqlDbType.VarChar);
                            paramsToStore[52].Value = row.DESCRIPTION;

                            paramsToStore[53] = new SqlParameter("@manuPremises", SqlDbType.VarChar);
                            paramsToStore[53].Value = manuPremises;

                            paramsToStore[54] = new SqlParameter("@EDP_NUMBER", SqlDbType.VarChar);
                            paramsToStore[54].Value = row.EDPGroup;

                            paramsToStore[55] = new SqlParameter("@EDPGroup", SqlDbType.VarChar);
                            paramsToStore[55].Value = AllEdpNo;

                            paramsToStore[56] = new SqlParameter("@WorkFrom", SqlDbType.VarChar);
                            paramsToStore[56].Value = WorkFrom;

                            paramsToStore[57] = new SqlParameter("@Disc_HeadType", SqlDbType.VarChar);
                            paramsToStore[57].Value = row.Disc_HeadType;

                            paramsToStore[58] = new SqlParameter("@GSTInvoiceNo", SqlDbType.VarChar);
                            paramsToStore[58].Value = row.GSTInvoiceNo;

                            paramsToStore[59] = new SqlParameter("@InvoiceDt", SqlDbType.VarChar);
                            paramsToStore[59].Value = row.InvoiceDt;

                            paramsToStore[60] = new SqlParameter("@GSTInvoiceDt", SqlDbType.VarChar);
                            paramsToStore[60].Value = row.GSTInvoiceDt;

                            paramsToStore[61] = new SqlParameter("@JobberToBePrint", SqlDbType.VarChar);
                            paramsToStore[61].Value = row.chkTobePrint;

                            paramsToStore[62] = new SqlParameter("@ByCourier", SqlDbType.VarChar);
                            paramsToStore[62].Value = row.ChkCourier;

                            paramsToStore[63] = new SqlParameter("@StyleID", SqlDbType.VarChar);
                            paramsToStore[63].Value = row.StyleID;

                            paramsToStore[64] = new SqlParameter("@AliasCompany", SqlDbType.VarChar);
                            paramsToStore[64].Value = AliasCompany;

                            paramsToStore[65] = new SqlParameter("@GACDate", SqlDbType.VarChar);
                            paramsToStore[65].Value = row.GACDate;

                            ret += int.Parse(SqlHelper.ExecuteNonQuery(trans,
                                            CommandType.StoredProcedure, "Ol_Insert_ShipmentOrder", paramsToStore).ToString());
                        }
                    }

                    foreach (GridCatondata row in GridJdata.ToList())
                    {

                        SqlParameter[] paramsToStore = new SqlParameter[15];

                        paramsToStore[0] = new SqlParameter("@ChallanNo", SqlDbType.NVarChar);
                        paramsToStore[0].Value = CartonChallanNo;

                        paramsToStore[1] = new SqlParameter("@InvNo", SqlDbType.NVarChar);
                        paramsToStore[1].Value = row.InvoiceNO;

                        paramsToStore[2] = new SqlParameter("@Type", SqlDbType.NVarChar);
                        paramsToStore[2].Value = row.Type;

                        paramsToStore[3] = new SqlParameter("@Description", SqlDbType.NVarChar);
                        paramsToStore[3].Value = row.Desc;

                        paramsToStore[4] = new SqlParameter("@Length", SqlDbType.Float);
                        paramsToStore[4].Value = (row.Length == "" ? "0" : row.Length);

                        paramsToStore[5] = new SqlParameter("@Width", SqlDbType.Float);
                        paramsToStore[5].Value = (row.Width == "" ? "0" : row.Width);

                        paramsToStore[6] = new SqlParameter("@Height", SqlDbType.Float);
                        paramsToStore[6].Value = (row.Height == "" ? "0" : row.Height);

                        paramsToStore[7] = new SqlParameter("@UOM", SqlDbType.NVarChar);
                        paramsToStore[7].Value = row.Uom;

                        paramsToStore[8] = new SqlParameter("@Ctns", SqlDbType.Float);
                        paramsToStore[8].Value = (row.Cartns == "" ? "0" : row.Cartns);

                        paramsToStore[9] = new SqlParameter("@Volweight", SqlDbType.Float);
                        paramsToStore[9].Value = (row.VolWeight == "" ? "0" : row.VolWeight);

                        paramsToStore[10] = new SqlParameter("@Grossweight", SqlDbType.Float);
                        paramsToStore[10].Value = (row.GrossWeight == "" ? "0" : row.GrossWeight);

                        paramsToStore[11] = new SqlParameter("@Netweight", SqlDbType.Float);
                        paramsToStore[11].Value = (row.NetWeight == "" ? "0" : row.NetWeight);

                        paramsToStore[12] = new SqlParameter("@NetNetweight", SqlDbType.Float);
                        paramsToStore[12].Value = (row.NetNetWeight == "" ? "0" : row.NetNetWeight);

                        paramsToStore[13] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                        paramsToStore[13].Value = Compcode;

                        paramsToStore[14] = new SqlParameter("@CBM", SqlDbType.NVarChar);
                        paramsToStore[14].Value = (row.CBM == "" ? "0" : row.CBM);

                        ret += int.Parse(SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "Ol_SPInsertCartonDetail", paramsToStore).ToString());

                    }


                }

                trans.Commit();

                LogS = " Sp_Production_log '" + CartonChallanNo + "','" + ChallanDt + "','" + TransNo + "', 'After','" + UserName + "', '" + HttpContext.Current.Request.UserHostAddress + "',31";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

            }
            catch (Exception ex)
            {
                trans.Rollback();
                conn.Close();

                string Log = "insert into ol_ProductionLOg(TransType,ChallanNo,Detail,UserName,DTTM) values('Shipment Challan No','" + CartonChallanNo + "','','" + Login + "',getdate())";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, Log);
                ret = 0;
            }
            finally
            {
                conn.Close();

                string str = "Sp_UpdateShipmentAmt '" + CartonChallanNo + "' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

                str = "SP_UpdateShippedStatus '','" + CartonChallanNo + "' ";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
            }
        }
        return CartonChallanNo.ToString();
    }

    public class GridJdata
    {

        public string KeyNo { get; set; }
        public string Print { get; set; }
        public string Colour { get; set; }
        public string ChallanNo { get; set; }
        public string CurrQty1 { get; set; }
        public string CurrQty2 { get; set; }
        public string CurrQty3 { get; set; }
        public string CurrQty4 { get; set; }
        public string CurrQty5 { get; set; }
        public string CurrQty6 { get; set; }
        public string CurrQty7 { get; set; }
        public string CurrQty8 { get; set; }
        public string CurrQty9 { get; set; }
        public string CurrQty10 { get; set; }
        public string CurrQty11 { get; set; }
        public string CurrQty12 { get; set; }
        public string CurrQty13 { get; set; }
        public string CurrQty14 { get; set; }
        public string CurrQty15 { get; set; }
        public string Rate { get; set; }
        public string CartnFrom { get; set; }
        public string CartnTo { get; set; }
        public string InvoiceNo { get; set; }
        public string InvoiceDt { get; set; }
        public string GSTInvoiceNo { get; set; }
        public string GSTInvoiceDt { get; set; }
        public string Status { get; set; }
        public string PoProcessType { get; set; }
        public string Remarks { get; set; }
        public string OrderDate { get; set; }
        public string CompCode { get; set; }
        public string Jobber { get; set; }
        public string ComputerName { get; set; }
        public string LoginName { get; set; }
        public string VehicleNo { get; set; }
        public string Currency { get; set; }
        public string CurrRate { get; set; }
        public string BuyerAddress { get; set; }
        public string Duty { get; set; }
        public string Stax { get; set; }
        public string Disc_Per { get; set; }
        public string Freight { get; set; }
        public string Penalty { get; set; }
        public string ShippedMode { get; set; }
        public string ContainerNo { get; set; }
        public string DriverName { get; set; }
        public string DriverID { get; set; }
        public string FinalDestination { get; set; }
        public string OwnVehicle { get; set; }
        public string FreightType { get; set; }
        public string ActCompcode { get; set; }
        public string BalCurrent { get; set; }
        public string PoNumber { get; set; }
        public string DESCRIPTION { get; set; }
        public string EDPGroup { get; set; }
        public string Disc_HeadType { get; set; }
        public string chkTobePrint { get; set; }
        public string ChkCourier { get; set; }
        public string StyleID { get; set; }
        public string GACDate { get; set; }
    }
    #endregion
    #region Save Carton Detail
    [WebMethod]
    public static string InsertData(GridCatondata[] GridJdata, string CartonChallanNo, string Compcode)
    {

        int ret = 0;

        foreach (GridCatondata row in GridJdata.ToList())
        {

            SqlParameter[] paramsToStore = new SqlParameter[15];

            paramsToStore[0] = new SqlParameter("@ChallanNo", SqlDbType.NVarChar);
            paramsToStore[0].Value = CartonChallanNo;

            paramsToStore[1] = new SqlParameter("@InvNo", SqlDbType.NVarChar);
            paramsToStore[1].Value = row.InvoiceNO;

            paramsToStore[2] = new SqlParameter("@Type", SqlDbType.NVarChar);
            paramsToStore[2].Value = row.Type;

            paramsToStore[3] = new SqlParameter("@Description", SqlDbType.NVarChar);
            paramsToStore[3].Value = row.Desc;

            paramsToStore[4] = new SqlParameter("@Length", SqlDbType.Float);
            paramsToStore[4].Value = (row.Length == "" ? "0" : row.Length);

            paramsToStore[5] = new SqlParameter("@Width", SqlDbType.Float);
            paramsToStore[5].Value = (row.Width == "" ? "0" : row.Width);

            paramsToStore[6] = new SqlParameter("@Height", SqlDbType.Float);
            paramsToStore[6].Value = (row.Height == "" ? "0" : row.Height);

            paramsToStore[7] = new SqlParameter("@UOM", SqlDbType.NVarChar);
            paramsToStore[7].Value = row.Uom;

            paramsToStore[8] = new SqlParameter("@Ctns", SqlDbType.Float);
            paramsToStore[8].Value = (row.Cartns == "" ? "0" : row.Cartns);

            paramsToStore[9] = new SqlParameter("@Volweight", SqlDbType.Float);
            paramsToStore[9].Value = (row.VolWeight == "" ? "0" : row.VolWeight);

            paramsToStore[10] = new SqlParameter("@Grossweight", SqlDbType.Float);
            paramsToStore[10].Value = (row.GrossWeight == "" ? "0" : row.GrossWeight);

            paramsToStore[11] = new SqlParameter("@Netweight", SqlDbType.Float);
            paramsToStore[11].Value = (row.NetWeight == "" ? "0" : row.NetWeight);

            paramsToStore[12] = new SqlParameter("@NetNetweight", SqlDbType.Float);
            paramsToStore[12].Value = (row.NetNetWeight == "" ? "0" : row.NetNetWeight);

            paramsToStore[13] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
            paramsToStore[13].Value = Compcode;

            paramsToStore[14] = new SqlParameter("@CBM", SqlDbType.NVarChar);
            paramsToStore[14].Value = (row.CBM == "" ? "0" : row.CBM);

            ret += int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Ol_SPInsertCartonDetail", paramsToStore).ToString());

        }


        return CartonChallanNo;
    }

    public class GridCatondata
    {

        public string InvoiceNO { get; set; }
        public string Type { get; set; }
        public string Desc { get; set; }
        public string Length { get; set; }
        public string Width { get; set; }
        public string Height { get; set; }
        public string Uom { get; set; }
        public string Cartns { get; set; }
        public string VolWeight { get; set; }
        public string GrossWeight { get; set; }
        public string NetWeight { get; set; }
        public string NetNetWeight { get; set; }
        public string CBM { get; set; }
    }

    #endregion
    #region Bind EditDetail 1
    [WebMethod]//, string Deptid,string TypeFlag
    public static List<Dictionary<string, object>> BindEditChallan1(string Ch_ordNo, string Dept_id, string TypeFlag)
    {
        string str = "";
        DataTable dt = new DataTable();
        if (!Ch_ordNo.Contains("DOR"))
        {
            str = "OL_SPBindShippedOrderOnEdit '" + Ch_ordNo + "' ,'31'";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[3];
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
    #region Bind EditDetail 2
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static List<Dictionary<string, object>> BindEditChallan2(string Ch_ordNo, string Dept_id, string TypeFlag)
    {
        string str = "";
        DataTable dt = new DataTable();
        if (!Ch_ordNo.Contains("DOR"))
        {
            if (TypeFlag == "0")
            {
                str = "OL_SPBindShippedOrderOnEdit '" + Ch_ordNo + "' ,'" + Dept_id + "'";
            }
            else
            {
                str = "OL_SPBindShippedOrderOnEdit '" + Ch_ordNo + "' ,'31'";
            }
        }
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[1];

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
    #region Bind EditDetail 3
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static List<Dictionary<string, object>> BindEditChallan3(string Ch_ordNo, string Dept_id, string TypeFlag)
    {
        string str = "";
        DataTable dt = new DataTable();
        if (!Ch_ordNo.Contains("DOR"))
        {
            if (TypeFlag == "0")
            {
                str = "OL_SPBindShippedOrderOnEdit '" + Ch_ordNo + "' ,'" + Dept_id + "'";
            }
            else
            {
                str = "OL_SPBindShippedOrderOnEdit '" + Ch_ordNo + "' ,'31'";
            }
        }
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[2];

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
    #region Bind EditDetail 4
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static List<Dictionary<string, object>> BindEditChallan4(string Ch_ordNo, string Dept_id, string TypeFlag)
    {
        string str = "";
        DataTable dt = new DataTable();
        if (!Ch_ordNo.Contains("DOR"))
        {
            if (TypeFlag == "0")
            {
                str = "OL_SPBindShippedOrderOnEdit '" + Ch_ordNo + "' ,'" + Dept_id + "'";
            }
            else
            {
                str = "OL_SPBindShippedOrderOnEdit '" + Ch_ordNo + "' ,'31'";
            }
        }
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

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
    #region Set Permission
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Permission[] GetPermission(string LoginName)
    {
        GGWebService WService = new GGWebService();
        DataTable dt = new DataTable();
        List<Permission> details = new List<Permission>();
        Permission Permision = new Permission();
        dt = WService.GetPermissions("SHIPMENTORDER", LoginName);

        DataView Dv = dt.DefaultView;
        Dv.RowFilter = " PermissionName = 'DELETESHIPMETCHALLAN' ";
        Permision.DELETE = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = "PermissionName = 'DELETESHIPMETCHALLAN' ";
        Permision.DELETE = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = "PermissionName = 'IMPORT' ";
        Permision.IMPORT = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = "PermissionName = 'UPDATE' ";
        Permision.SAVE = Dv.Count == 0 ? "0" : "1";

        Dv.RowFilter = "PermissionName = 'PRINT' ";
        Permision.PRINT = Dv.Count == 0 ? "1" : "1";

        details.Add(Permision);

        return details.ToArray();
    }

    public class Permission
    {
        public string SAVE { get; set; }
        public string IMPORT { get; set; }
        public string DELETE { get; set; }
        public string PRINT { get; set; }

    }
    #endregion
    #region Delete Challan
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string DeleteChallan(string challanNo, string DeptId)
    {
        int ret = 0;
        try
        {

            string LogS = " GetProductionLogTransNo '" + challanNo + "' ";
            var TransNo = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

            LogS = " Sp_Production_log '" + challanNo + "','','" + TransNo + "', 'Before','" + HttpContext.Current.Session["LoginName"].ToString() + "', '" + HttpContext.Current.Request.UserHostAddress + "',31";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

            string StrDel = " INSERT INTO Production_Log ( ";
            StrDel += " [year], [co], [processType], [poProcessType], [factoryPrefix], [party], [delv_dt], [Ch_Ord_No], [Ch_Ord_Dt], [orderDt], [pty_ch_no], [pty_ch_dt], [keyNo], [edpNo], ";
            StrDel += " [s1], [s2], [s3], [s4], [s5], [s6], [s7], [s8], [s9], [s10], [S11], [S12], [S13], [S14],[S15], [embType], [pallaType], [mainPoNo], [mainParty], ";
            StrDel += " [Remark], [CID], [SENDWNO], [From_Party], [DayNight], [UserName], [CompName], [DTTM], [Team], [Supervisor], [Operator], [Checker], [Piece], [CompCode], ";
            StrDel += " [GimsUsr], [UnitId], [Party_Copy],[Drawing_Man], [Cutter], [Drawing_Rate], [Cutt_Rate], [Drawing_Amt], [Cutting_Amt], [TagBillPass], [TagBillNo],  ";
            StrDel += " [TagBillQty], [BookNo], [fprint], [CLRem], [LockChallan], [Tailor_Payment_Date], [Ship_Confirm], [Entry_dt], [Gate_copy], [Packing_Copy], ";
            StrDel += " [Record_copy], [Recv_Copy], [Edp_Copy], [Old_Party], [WorkType], [CostType], [Cost], [NoofLine], [CompleteFlag], [add_username],Act_CompCode ";
            StrDel += " ,WorkFrom,JobberToBePrint,ActionType,ActionUser,ActionDate)	";
            StrDel += "  Select [year], [co], [processType], [poProcessType], [factoryPrefix], [party], [delv_dt], [Ch_Ord_No], [Ch_Ord_Dt], [orderDt], [pty_ch_no], [pty_ch_dt], [keyNo], [edpNo],  ";
            StrDel += " [s1], [s2], [s3], [s4], [s5], [s6], [s7], [s8], [s9], [s10], [S11], [S12], [S13], [S14],[S15], [embType], [pallaType], [mainPoNo], [mainParty], ";
            StrDel += " [Remark], [CID], [SENDWNO], [From_Party], [DayNight], [UserName], [CompName], [DTTM], [Team], [Supervisor], [Operator], [Checker], [Piece], [CompCode], ";
            StrDel += " [GimsUsr], [UnitId], [Party_Copy],[Drawing_Man], [Cutter], [Drawing_Rate], [Cutt_Rate], [Drawing_Amt], [Cutting_Amt], [TagBillPass], [TagBillNo],  ";
            StrDel += " [TagBillQty], [BookNo], [fprint], [CLRem], [LockChallan], [Tailor_Payment_Date], [Ship_Confirm], [Entry_dt], [Gate_copy], [Packing_Copy], ";
            StrDel += " [Record_copy], [Recv_Copy], [Edp_Copy], [Old_Party], [WorkType], [CostType], [Cost], [NoofLine], [CompleteFlag], [add_username],Act_CompCode ";
            StrDel += " ,WorkFrom,JobberToBePrint,'Delete','" + HttpContext.Current.Session["LoginName"].ToString() + "',getdate() from Production  where Ch_Ord_No = '" + challanNo + "' ";
            ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrDel).ToString());
            
            StrDel = "SP_OLDeleteShipmentChallan '" + challanNo + "'," + DeptId + " ";
            ret = int.Parse(SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrDel).ToString());

            LogS = " Sp_Production_log '" + challanNo + "','','" + TransNo + "', 'After','" + HttpContext.Current.Session["LoginName"].ToString() + "', '" + HttpContext.Current.Request.UserHostAddress + "',31";
            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, LogS);

        }
        catch
        {
        }
        return ret.ToString();
    }

    #endregion
    #region Validate Challan
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ValiDateCurrChallanExist(string ChallaNo)
    {
        string Exist = "0";
        string StrDel = "Select * from Production where Ch_Ord_No='" + ChallaNo + "' ";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrDel).Tables[0];

        if (dt.Rows.Count > 0 && ChallaNo != "")
        {
            Exist = "1";
        }

        return Exist;
    }


    #endregion

    public static string GetCompCode_PremisesID(string premisesid)
    {
        string strget = "select id,PREMISES , CompCode from PREMISES where SHOWINLOGIN ='1' and id='" + premisesid + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        return dt.Rows[0]["CompCode"].ToString();
    }

    [WebMethod]
    public static string GetCurr(string InvoiceNo)
    {
        string strget = " Select top 1 amth1 from NDOC_Test..Export_Sales where invno = '" + InvoiceNo + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, strget).Tables[0];
        string amth1 = "";
        if (dt.Rows.Count > 0)
            amth1 = dt.Rows[0]["amth1"].ToString().Trim();

        if (amth1 == "UKœ")
            amth1 = "UKP";

        return amth1;
    }

    #region Get Challan Date
    [WebMethod]
    public static string GetDateWholidaydate(string NewDate)
    {

        string ret = "";
        //  string str = "Select top 1 REPLACE(convert(varchar(20),DDate, 106), ' ', '-')  CDate from DaysList where Holiday=0  and DDate<=convert(varchar(30),'" + NewDate + "',106) order by DDate desc";
        //string str = "Select top 1 convert(varchar(20),DDate, 106)  CDate from DaysList where Holiday=0  and DDate<=convert(varchar(30),'" + NewDate + "',106) order by DDate desc";
        string str = " Select top 1 convert(varchar(20),DDate, 106)  CDate from DaysList where Holiday=0  and DDate<=GETDATE() order by DDate desc ";
        ret = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        // ret = "03 july 2017";
        return ret.ToString();
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ChallanDate[] BindChallanDate()
    {
        string str = "";
        DataTable dt = new DataTable();
        List<ChallanDate> details = new List<ChallanDate>();
        //str = " Select top 2 convert(varchar(20),DDate, 106)  CDate from DaysList where Holiday=0  and DDate<=GETDATE() order by DDate desc ";
        str = " if exists(Select * from Shipment_Confirm where CompCode ='" + HttpContext.Current.Session["CookieConnection"].ToString() + "' ) ";
        str += " begin ";
        str += "  Select * From  ( ";
        str += " Select top 1 convert(varchar(20),DDate, 106)  CDate from DaysList where Holiday=0  and DDate<=GETDATE() order by DDate desc ) As Q ";
        str += " Union ";
        str += " Select * From  ( ";
        str += " Select convert(varchar(20),Challan_Date, 106) loolo from Shipment_Confirm  where isnull([Status],'')<>'Confirm' ";
        str += " and CompCode ='" + HttpContext.Current.Session["CookieConnection"].ToString() + "'	and Challan_Date <  convert(date,GETDATE(),106) and Challan_Date >= '01-Jan-2017' ";
        str += " and Challan_Date >= (Select MAX(Ch_Ord_Dt) from  Production where CompCode ='" + HttpContext.Current.Session["CookieConnection"].ToString()
                + "' and poProcessType =31 )";
        str += " group by Challan_Date ) As Z ";//ORder by 1 desc ";
        str += "  Union Select Convert(varchar(20), Max(DDate),106) DDate1 from daysList where Holiday = 0 and   DDate <= convert(varchar(20),DATEADD(DAY, -(DAY(GETDATE())), GETDATE()),106) ";
        str += " End Else begin ";
        str += "  Select * From  ( ";
        str += " Select top 1 convert(varchar(20),DDate, 106)  CDate from DaysList where Holiday=0  and DDate<=GETDATE() order by DDate desc ) As Q ";
        str += " Union ";
        str += " Select * From  ( ";
        str += " Select convert(varchar(20),Challan_Date, 106) loolo from Shipment_Confirm  where isnull([Status],'')<>'Confirm' ";
        str += " 				and Challan_Date <  convert(date,GETDATE(),106) and Challan_Date >= '01-Jan-2017' ";
        str += " and Challan_Date >= (Select MAX(Ch_Ord_Dt) from  Production where CompCode ='" + HttpContext.Current.Session["CookieConnection"].ToString()
                + "' and poProcessType =31 )";
        str += " group by Challan_Date ) As Z ";//ORder by 1 desc ";
        str += "  Union  Select  Convert(varchar(20), Max(DDate),106) DDate1 from daysList where Holiday = 0  and   DDate <= convert(varchar(20),DATEADD(DAY, -(DAY(GETDATE())), GETDATE()),106)  ";
        str += " End ";


        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        foreach (DataRow dtrow in dt.Rows)
        {
            ChallanDate user = new ChallanDate();
            user.CDate = dtrow["CDate"].ToString();
            details.Add(user);
        }

        return details.ToArray();
    }
    public class ChallanDate
    {
        public string CDate { get; set; }
    }


    [WebMethod]
    public static string MatchDate(string ChallanDt, string GSTDt)
    {
        string ret = "0";
        if (Convert.ToDateTime(ChallanDt).Month != Convert.ToDateTime(GSTDt).Month)
            ret = "1";
        return ret.ToString();
    }

    #endregion
    #region Bind Edp Wise Grid
    [WebMethod]
    public static List<Dictionary<string, object>> GetEdpWsiedata(string KeyNumber)
    {
        string str = "";
        DataTable dt = new DataTable();
       // str = "Select Distinct Edp_number from Style_size_delivery where key_number in (select item from dbo.split('" + KeyNumber + "',',')) and Status not in('Shipped','Short Shipped','Cancelled')";        
        str = " Select isnull(BO.EDP_NUMBER_BREAKUP,SSD.EDP_NUMBER)  Edp_number ";
		str += " from Style_size_delivery SSD  ";
		str += " 	Left Join BOBreakup BO on SSD.KEY_NUMBER = BO.KEY_NUMBER  ";
        str += " where SSD.KEY_NUMBER in (select item from dbo.split('" + KeyNumber + "',',')) and ISNULL(BO.Status,SSD.Status) not in('Shipped','Short Shipped','Cancelled') ";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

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

    #region Set Confirm Permission

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ConfirmStatus(string ChallanDate)
    {
        string Count = "0";
        string str = "Select Count(*) from Shipment_Confirm  where isnull([Status],'')<>'Confirm' and Challan_Date='" + ChallanDate + "'";

        str = "if exists (Select * from Shipment_Confirm  where  Challan_Date='" + ChallanDate + "')";
        str += " Select Count(*) from Shipment_Confirm  where isnull([Status],'') <> 'Confirm' and Challan_Date='" + ChallanDate + "' ";
        str += "  OR (Day(GETDATE()) <= 3 and (Select convert(varchar(20),MAX(DDate),106) from DaysList where DDate <= DATEADD(DAY, -(DAY(GETDATE())), GETDATE()) and Holiday = 0 ) = '" + ChallanDate + "' )  ";
        str += " else ";
        str += " Select 2";
        
        Count = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        return Count;
    }


    #endregion
}