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

public partial class Production_New_Entry_Received_ProductionEntry_SizeWise_ProductionEntery_WLineNew : System.Web.UI.Page
{


    int Permission = 1;
    GGWebService CompDet = new GGWebService();
    CommanClass commanclass = new CommanClass();
    int flagMinAvg = 0;
    public static string CompCode { get; set; }
    public static string RPremises { get; set; }
    public static string RDate { get; set; }
    public static string Rdep_id { get; set; }
    public static string RLineNO { get; set; }
    public static string RHour { get; set; }
    public static string SloginCompCode { get; set; }
    public static string RProcess_code { get; set; }
    public static string Rpr_recieveall { get; set; }
    public static string Rpr_ordercode { get; set; }
    public static string RStyles { get; set; }
    public static string RtxtDeliveryDate { get; set; }

    public static string RstyleName { get; set; }
    public static string Rkey_number { get; set; }
    public static string RprocessName { get; set; }
    public static string RlblBuyer { get; set; }
    public static string Username { get; set; }
    public static string Computername { get; set; }
    public static string add { get; set; }
    public static string tobesave { get; set; }
    public static string Type { get; set; }
    public static string Jobber { get; set; }
    public static string ChOrdNo { get; set; }
    protected void Page_Load(object sender, EventArgs e)
    {
        CompCode = Session["CookieConnection"].ToString();
        RPremises = Request.QueryString["Premises"].ToString().Trim();
        if (Request.QueryString["Date"] != null)
        {
            RDate = Request.QueryString["Date"].ToString().Trim();
        }
        if (Request.QueryString["dep_id"] != null)
        {
            Rdep_id = Request.QueryString["dep_id"].ToString();
        }

        if (Request.QueryString["LineNO"] != null)
        {
            RLineNO = Request.QueryString["LineNO"].ToString().Trim();
        }
        if (Request.QueryString["Hour"] != null)
        {
            RHour = Request.QueryString["Hour"].ToString().Trim();
        }
        SloginCompCode = Session["CookieConnection"].ToString().Trim();
        RProcess_code = Request.QueryString["Process_code"].ToString();
        Rpr_recieveall = Request.QueryString["pr_recieveall"].ToString();
        Rpr_ordercode = Request.QueryString["pr_ordercode"].ToString();
        if (Request.QueryString["Styles"] != null)
        {
            RStyles = Request.QueryString["Styles"].ToString();
        }
        if (Request.QueryString["Jobber"] != null)
        {
            Jobber = Request.QueryString["Jobber"].ToString();
        }

        string ch = string.Empty;
        if (Request.QueryString["key_number"] != null)
        {
            RtxtDeliveryDate = commanclass.GetDeliveryDateFun(Request.QueryString["key_number"].ToString());
        }

        if (Request.QueryString["styleName"] != null)
        {
            RstyleName = Request.QueryString["styleName"].ToString();
        }
        if (Request.QueryString["key_number"] != null)
        {
            Rkey_number = Request.QueryString["key_number"].ToString();
        }
        if (Request.QueryString["buyerid"] != null)
        {
            RlblBuyer = commanclass.GetBuyerName(Request.QueryString["buyerid"].ToString());
        }
        int depart = int.Parse(Request.QueryString["Dep_id"].ToString());
        if (Request.QueryString["Department"] != null)
        {
            RprocessName = Request.QueryString["Department"].ToString();
        }
        if (Request.QueryString["ProcessName"] != null)
        {
            RprocessName = Request.QueryString["ProcessName"].ToString();
        }
        if (Request.QueryString["ChNo"] != null)
        {
            ChOrdNo = Request.QueryString["ChNo"].ToString();
        }

        Type = Request.QueryString["Type"].ToString();
        Username = Session["LoginName"].ToString();
        Computername = Request.UserHostAddress;


        add = "add";//ViewState["add"].ToString();
        tobesave = "yes";//ViewState["tobesave"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadQueryString('" + CompCode + "','" + RPremises + "','" + RDate + "','" +
            Rdep_id + "','" + RLineNO + "','" + RHour + "','" + SloginCompCode + "','" + RProcess_code + "','" + Rpr_recieveall + "','" + Rpr_ordercode + "','" +
            RStyles + "','" + Convert.ToDateTime(RtxtDeliveryDate).ToString("dd-MMM-yyyy") + "','" + RstyleName + "','" + Rkey_number + "','" + RlblBuyer + "','" + depart + "','" + RprocessName + "','" +
            Username + "','" + Type + "','" + Jobber + "','" + ChOrdNo + "');", true);
    }

    #region Bind BindFromParty

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CFromPartys[] BindFromParty(string Compcode, string pr_ordercode, string Style)
    {
        List<CFromPartys> details = new List<CFromPartys>();
        CommanClass commanclass = new CommanClass();
        DataTable dt = commanclass.FillJobberByProcStyleBase(Compcode, pr_ordercode, Style, "Received");
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                CFromPartys Pobj = new CFromPartys();
                Pobj.NAME = dtrow["NAME"].ToString();
                Pobj.NAMEID = dtrow["id"].ToString();
                details.Add(Pobj);
            }
        }
        return details.ToArray();
    }

    public class CFromPartys
    {
        public string NAME { get; set; }
        public string NAMEID { get; set; }
    }
    #endregion
    #region Bind FABRICATION RECEIVED GRid
    [WebMethod]
    public static List<Dictionary<string, object>> FABRICATIONRECEIVED(string Premisess, string Date, string Dept_ID, string LineNo, string HourNO, string styleid, string clr, string prnt, string LoginCompCode
        , string ProcessCode, string prordercode, string prrecievecode, string FormParty, string Key_number)
    {
        DataTable dt = new DataTable();
        try
        {
            SqlParameter[] paramsToStore = new SqlParameter[14];
            paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
            paramsToStore[0].Size = 500;
            paramsToStore[0].Value = Premisess;

            paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
            paramsToStore[1].Size = 100;
            paramsToStore[1].Value = Date;

            paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.Int);
            paramsToStore[2].Value = Dept_ID;

            paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
            paramsToStore[3].Size = 100;
            paramsToStore[3].Value = LineNo;

            paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.Int);
            paramsToStore[4].Value = HourNO;

            paramsToStore[5] = new SqlParameter("@Styles", SqlDbType.NVarChar);
            paramsToStore[5].Size = 1000;
            paramsToStore[5].Value = styleid;

            paramsToStore[6] = new SqlParameter("@Print", SqlDbType.NVarChar);
            paramsToStore[6].Size = 1000;
            paramsToStore[6].Value = prnt;

            paramsToStore[7] = new SqlParameter("@Color", SqlDbType.NVarChar);
            paramsToStore[7].Size = 1000;
            paramsToStore[7].Value = clr;

            paramsToStore[8] = new SqlParameter("@LoginCompCode", SqlDbType.NVarChar);
            paramsToStore[8].Size = 500;
            paramsToStore[8].Value = LoginCompCode;

            paramsToStore[9] = new SqlParameter("@process_code", SqlDbType.VarChar);
            paramsToStore[9].Value = ProcessCode;

            paramsToStore[10] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
            paramsToStore[10].Value = prordercode;

            paramsToStore[11] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
            paramsToStore[11].Value = prrecievecode;

            paramsToStore[12] = new SqlParameter("@jobber", SqlDbType.Int);
            paramsToStore[12].Value = FormParty;
            paramsToStore[13] = new SqlParameter("@key_number", SqlDbType.VarChar);
            paramsToStore[13].Value = Key_number;
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectHourWiseProdWithSize_new", paramsToStore).Tables[0];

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
    #region Bind BindAliasName
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CAlias[] BindAliasName(string FormParty, string Compcode)
    {

        List<CAlias> details = new List<CAlias>();
        string str = string.Empty;
        str = "select top 1 Alias,NAME from Alias_Master left join PTY_MT on PTY_MT.Id=Alias_Master.Party   where CompCode='" + Compcode + "' and party='" + FormParty + "'  ";
        str += "Select unitinhouse from Pty_Mt where id='" + FormParty + "'  ";

        DataSet Ds = new DataSet();
        Ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);

        CAlias Pobj = new CAlias();
        if (Ds.Tables[0].Rows.Count > 0)
        {
            Pobj.Alias = Ds.Tables[0].Rows[0]["Alias"].ToString();
        }
        else
        {
            Pobj.Alias = "0";
        }

        if (Ds.Tables[1].Rows.Count > 0)
            Pobj.unitinhouse = Ds.Tables[1].Rows[0]["unitinhouse"].ToString();
        else
            Pobj.unitinhouse = "False";

        details.Add(Pobj);


        return details.ToArray();
    }
    public class CAlias
    {
        public string Alias { get; set; }
        public string unitinhouse { get; set; }
    }
    #endregion
    #region Genrate Challane No
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GenerateChallanNo(string compcode, string date, string keyNo, string Dep_id)
    {

        string GenChallaneno = "";
        string str = string.Empty;
        str = "select [dbo].[OL_Fun_Generate_Chalan_Order_NoOrder] ('" + compcode + "','" + date + "', '" + keyNo + "','" + Dep_id + "') ChalanNo";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
            GenChallaneno = dt.Rows[0]["ChalanNo"].ToString();

        return GenChallaneno;
    }
    #endregion
    #region changeHeaderText
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CHeaderText[] changeHeaderText(string edp_number)
    {
        DataTable dt = new DataTable();
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (edp_number == "")
            {
                edp_number = dt.Rows[i]["edpNo"].ToString();
            }
            else
            {
                edp_number = edp_number + "," + dt.Rows[i]["edpNO"].ToString();
            }
        }
        DataTable dtsize = GetSizeID(edp_number);
        string str = string.Empty;
        string sizeType = string.Empty;
        sizeType = dtsize.Rows[0]["size_type"].ToString();
        str = "select * from size_ma where id='" + sizeType + "'";
        DataTable dtt = new DataTable();
        List<CHeaderText> details = new List<CHeaderText>();
        CHeaderText HeaderText = new CHeaderText();
        dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dtt.Rows.Count > 0)
        {

            HeaderText.S1 = dtt.Rows[0]["S1"].ToString();
            HeaderText.S2 = dtt.Rows[0]["S2"].ToString();
            HeaderText.S3 = dtt.Rows[0]["S3"].ToString();
            HeaderText.S4 = dtt.Rows[0]["S4"].ToString();
            HeaderText.S5 = dtt.Rows[0]["S5"].ToString();
            HeaderText.S6 = dtt.Rows[0]["S6"].ToString();
            HeaderText.S7 = dtt.Rows[0]["S7"].ToString();
            HeaderText.S8 = dtt.Rows[0]["S8"].ToString();
            HeaderText.S9 = dtt.Rows[0]["S9"].ToString();
            HeaderText.S10 = dtt.Rows[0]["S10"].ToString();
            HeaderText.S11 = dtt.Rows[0]["S11"].ToString();
            HeaderText.S12 = dtt.Rows[0]["S12"].ToString();
            HeaderText.S13 = dtt.Rows[0]["S13"].ToString();
            HeaderText.S14 = dtt.Rows[0]["S14"].ToString();
            HeaderText.S15 = dtt.Rows[0]["S15"].ToString();

        }
        details.Add(HeaderText);
        return details.ToArray();
    }
    public static DataTable GetSizeID(string Edp_Number)
    {
        CommanClass commanclass = new CommanClass();
        DataTable dt = commanclass.GetSizeId(Edp_Number);
        return dt;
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

    }
    #endregion
    #region Save
    [WebMethod]
    public static int InsertData(GridJdata[] GridJdata, string RDate, string RComcode, string RLineNO, string RHourNO, string Username, string dep_id,
        string RProcessCode, string RPrOrderCodeCode, string Rpr_recievedCode, string lblChallaneNO, string Jobber, string KeyNO, string Remark,
        string PartyChallNO, string PartyChallDate, string Mode, string OrderChalanno, string ToParty)
    {
        int ret2 = 0;
        if (Mode.Trim().ToUpper() == "ADD MODE")
        {
            GenerateChallanNo(RPremises, RDate, KeyNO, dep_id);
            foreach (GridJdata row in GridJdata.ToList())
            {
                if (row.s1 != "0" || row.s2 != "0" || row.s3 != "0" || row.s4 != "0" || row.s5 != "0" || row.s6 != "0" || row.s7 != "0" || row.s8 != "0" || row.s9 != "0" || row.s10 != "0" || row.s11 != "0" || row.s12 != "0" || row.s13 != "0" || row.s14 != "0" || row.s15 != "0")
                {
                    SqlParameter[] paramsToStore = new SqlParameter[38];

                    paramsToStore[0] = new SqlParameter("@OrderNum", SqlDbType.NVarChar);
                    paramsToStore[0].Size = 200;
                    paramsToStore[0].Value = row.OrderNO;

                    paramsToStore[1] = new SqlParameter("@Style", SqlDbType.NVarChar);
                    paramsToStore[1].Size = 200;
                    paramsToStore[1].Value = row.StyelID;

                    paramsToStore[2] = new SqlParameter("@ColorID", SqlDbType.Int);
                    paramsToStore[2].Value = row.ColorID;

                    paramsToStore[3] = new SqlParameter("@PrintID", SqlDbType.Int);
                    paramsToStore[3].Value = row.PrintID;

                    paramsToStore[4] = new SqlParameter("@ss1", SqlDbType.Int);
                    paramsToStore[4].Value = int.Parse(row.s1 == "" ? "0" : row.s1);

                    paramsToStore[5] = new SqlParameter("@ss2", SqlDbType.Int);
                    paramsToStore[5].Value = int.Parse(row.s2 == "" ? "0" : row.s2);

                    paramsToStore[6] = new SqlParameter("@ss3", SqlDbType.Int);
                    paramsToStore[6].Value = int.Parse(row.s3 == "" ? "0" : row.s3);

                    paramsToStore[7] = new SqlParameter("@ss4", SqlDbType.Int);
                    paramsToStore[7].Value = int.Parse(row.s4 == "" ? "0" : row.s4);

                    paramsToStore[8] = new SqlParameter("@ss5", SqlDbType.Int);
                    paramsToStore[8].Value = int.Parse(row.s5 == "" ? "0" : row.s5);

                    paramsToStore[9] = new SqlParameter("@ss6", SqlDbType.Int);
                    paramsToStore[9].Value = int.Parse(row.s6 == "" ? "0" : row.s6);

                    paramsToStore[10] = new SqlParameter("@ss7", SqlDbType.Int);
                    paramsToStore[10].Value = int.Parse(row.s7 == "" ? "0" : row.s7);

                    paramsToStore[11] = new SqlParameter("@ss8", SqlDbType.Int);
                    paramsToStore[11].Value = int.Parse(row.s8 == "" ? "0" : row.s8);

                    paramsToStore[12] = new SqlParameter("@ss9", SqlDbType.Int);
                    paramsToStore[12].Value = int.Parse(row.s9 == "" ? "0" : row.s9);

                    paramsToStore[13] = new SqlParameter("@ss10", SqlDbType.Int);
                    paramsToStore[13].Value = int.Parse(row.s10 == "" ? "0" : row.s10);

                    paramsToStore[14] = new SqlParameter("@ss11", SqlDbType.Int);
                    paramsToStore[14].Value = int.Parse(row.s11 == "" ? "0" : row.s11);

                    paramsToStore[15] = new SqlParameter("@ss12", SqlDbType.Int);
                    paramsToStore[15].Value = int.Parse(row.s12 == "" ? "0" : row.s12);

                    paramsToStore[16] = new SqlParameter("@ss13", SqlDbType.Int);
                    paramsToStore[16].Value = int.Parse(row.s13 == "" ? "0" : row.s13);

                    paramsToStore[17] = new SqlParameter("@ss14", SqlDbType.Int);
                    paramsToStore[17].Value = int.Parse(row.s14 == "" ? "0" : row.s14);

                    paramsToStore[18] = new SqlParameter("@ss15", SqlDbType.Int);
                    paramsToStore[18].Value = int.Parse(row.s15 == "" ? "0" : row.s15);


                    paramsToStore[19] = new SqlParameter("@Date", SqlDbType.NVarChar);
                    paramsToStore[19].Size = 50;
                    paramsToStore[19].Value = RDate;

                    paramsToStore[20] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                    paramsToStore[20].Size = 50;
                    paramsToStore[20].Value = RPremises;

                    paramsToStore[21] = new SqlParameter("@Line_No", SqlDbType.NVarChar);
                    paramsToStore[21].Size = 10;
                    paramsToStore[21].Value = RLineNO;

                    paramsToStore[22] = new SqlParameter("Hour_No", SqlDbType.Int);
                    paramsToStore[22].Value = RHourNO;

                    paramsToStore[23] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                    paramsToStore[23].Size = 50;
                    paramsToStore[23].Value = Username;

                    paramsToStore[24] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                    paramsToStore[24].Size = 50;
                    paramsToStore[24].Value = Computername;

                    paramsToStore[25] = new SqlParameter("@dep_id", SqlDbType.Int);
                    paramsToStore[25].Size = 50;
                    paramsToStore[25].Value = dep_id;

                    paramsToStore[26] = new SqlParameter("@process_code", SqlDbType.VarChar);
                    paramsToStore[26].Value = RProcessCode;

                    paramsToStore[27] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
                    paramsToStore[27].Value = RPrOrderCodeCode;

                    paramsToStore[28] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
                    paramsToStore[28].Value = Rpr_recievedCode;

                    paramsToStore[29] = new SqlParameter("@challanNo", SqlDbType.VarChar);
                    paramsToStore[29].Value = lblChallaneNO;

                    paramsToStore[30] = new SqlParameter("@jobber", SqlDbType.Int);
                    paramsToStore[30].Value = Jobber;

                    paramsToStore[31] = new SqlParameter("@keyNoParam", SqlDbType.VarChar);
                    paramsToStore[31].Value = KeyNO;
                    paramsToStore[32] = new SqlParameter("@edpNoParam", SqlDbType.VarChar);
                    paramsToStore[32].Value = row.EdpNO;
                    paramsToStore[33] = new SqlParameter("@remark", SqlDbType.VarChar);
                    paramsToStore[33].Value = Remark;

                    paramsToStore[34] = new SqlParameter("@toParty", SqlDbType.VarChar);
                    paramsToStore[34].Value = ToParty;

                    paramsToStore[35] = new SqlParameter("@WorkType", SqlDbType.VarChar);
                    paramsToStore[35].Value = "";

                    paramsToStore[36] = new SqlParameter("@CostType", SqlDbType.VarChar);
                    paramsToStore[36].Value = "";

                    paramsToStore[37] = new SqlParameter("@Cost", SqlDbType.VarChar);
                    paramsToStore[37].Value = 0;

                    ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertHourWiseProd_Size_new", paramsToStore);

                }
            }
        }
        else // Edit Mode
        {
            foreach (GridJdata row in GridJdata.ToList())
            {
                try
                {
                    if (row.s1 != "0" || row.s2 != "0" || row.s3 != "0" || row.s4 != "0" || row.s5 != "0" || row.s6 != "0" || row.s7 != "0" || row.s8 != "0" || row.s9 != "0" || row.s10 != "0" || row.s11 != "0" || row.s12 != "0" || row.s13 != "0" || row.s14 != "0" || row.s15 != "0")
                    {
                        SqlParameter[] paramsToStore = new SqlParameter[34];

                        paramsToStore[0] = new SqlParameter("@OrderNum", SqlDbType.NVarChar);
                        paramsToStore[0].Size = 200;
                        paramsToStore[0].Value = row.OrderNO;

                        paramsToStore[1] = new SqlParameter("@Style", SqlDbType.NVarChar);
                        paramsToStore[1].Size = 200;
                        paramsToStore[1].Value = row.StyelID;

                        paramsToStore[2] = new SqlParameter("@ColorID", SqlDbType.Int);
                        paramsToStore[2].Value = row.ColorID;

                        paramsToStore[3] = new SqlParameter("@PrintID", SqlDbType.Int);
                        paramsToStore[3].Value = row.PrintID;

                        paramsToStore[4] = new SqlParameter("@ss1", SqlDbType.Int);
                        paramsToStore[4].Value = int.Parse(row.s1 == "" ? "0" : row.s1);

                        paramsToStore[5] = new SqlParameter("@ss2", SqlDbType.Int);
                        paramsToStore[5].Value = int.Parse(row.s2 == "" ? "0" : row.s2);

                        paramsToStore[6] = new SqlParameter("@ss3", SqlDbType.Int);
                        paramsToStore[6].Value = int.Parse(row.s3 == "" ? "0" : row.s3);

                        paramsToStore[7] = new SqlParameter("@ss4", SqlDbType.Int);
                        paramsToStore[7].Value = int.Parse(row.s4 == "" ? "0" : row.s4);

                        paramsToStore[8] = new SqlParameter("@ss5", SqlDbType.Int);
                        paramsToStore[8].Value = int.Parse(row.s5 == "" ? "0" : row.s5);

                        paramsToStore[9] = new SqlParameter("@ss6", SqlDbType.Int);
                        paramsToStore[9].Value = int.Parse(row.s6 == "" ? "0" : row.s6);

                        paramsToStore[10] = new SqlParameter("@ss7", SqlDbType.Int);
                        paramsToStore[10].Value = int.Parse(row.s7 == "" ? "0" : row.s7);

                        paramsToStore[11] = new SqlParameter("@ss8", SqlDbType.Int);
                        paramsToStore[11].Value = int.Parse(row.s8 == "" ? "0" : row.s8);

                        paramsToStore[12] = new SqlParameter("@ss9", SqlDbType.Int);
                        paramsToStore[12].Value = int.Parse(row.s9 == "" ? "0" : row.s9);

                        paramsToStore[13] = new SqlParameter("@ss10", SqlDbType.Int);
                        paramsToStore[13].Value = int.Parse(row.s10 == "" ? "0" : row.s10);

                        paramsToStore[14] = new SqlParameter("@ss11", SqlDbType.Int);
                        paramsToStore[14].Value = int.Parse(row.s11 == "" ? "0" : row.s11);

                        paramsToStore[15] = new SqlParameter("@ss12", SqlDbType.Int);
                        paramsToStore[15].Value = int.Parse(row.s12 == "" ? "0" : row.s12);

                        paramsToStore[16] = new SqlParameter("@ss13", SqlDbType.Int);
                        paramsToStore[16].Value = int.Parse(row.s13 == "" ? "0" : row.s13);

                        paramsToStore[17] = new SqlParameter("@ss14", SqlDbType.Int);
                        paramsToStore[17].Value = int.Parse(row.s14 == "" ? "0" : row.s14);

                        paramsToStore[18] = new SqlParameter("@ss15", SqlDbType.Int);
                        paramsToStore[18].Value = int.Parse(row.s15 == "" ? "0" : row.s15);

                        paramsToStore[19] = new SqlParameter("@Date", SqlDbType.NVarChar);
                        paramsToStore[19].Size = 50;
                        paramsToStore[19].Value = RDate;

                        paramsToStore[20] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                        paramsToStore[20].Size = 50;
                        paramsToStore[20].Value = RPremises;

                        paramsToStore[21] = new SqlParameter("@Line_No", SqlDbType.NVarChar);
                        paramsToStore[21].Size = 10;
                        paramsToStore[21].Value = int.Parse(RLineNO == "" ? "0" : RLineNO);

                        paramsToStore[22] = new SqlParameter("Hour_No", SqlDbType.Int);
                        paramsToStore[22].Value = int.Parse(RHourNO == "" ? "0" : RHourNO);

                        paramsToStore[23] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                        paramsToStore[23].Size = 50; int.Parse(row.s15 == "" ? "0" : row.s15);
                        paramsToStore[23].Value = Username;

                        paramsToStore[24] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                        paramsToStore[24].Size = 50;
                        paramsToStore[24].Value = Computername;

                        paramsToStore[25] = new SqlParameter("@dep_id", SqlDbType.Int);
                        paramsToStore[25].Size = 50;
                        paramsToStore[25].Value = dep_id;

                        paramsToStore[26] = new SqlParameter("@process_code", SqlDbType.VarChar);
                        paramsToStore[26].Value = RProcessCode;

                        paramsToStore[27] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
                        paramsToStore[27].Value = RPrOrderCodeCode;

                        paramsToStore[28] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
                        paramsToStore[28].Value = Rpr_recievedCode;

                        paramsToStore[29] = new SqlParameter("@ChallanOrdNo", SqlDbType.VarChar);
                        paramsToStore[29].Value = OrderChalanno;

                        paramsToStore[30] = new SqlParameter("@jobber", SqlDbType.Int);
                        paramsToStore[30].Value = Jobber;

                        paramsToStore[31] = new SqlParameter("@remark", SqlDbType.VarChar);
                        paramsToStore[31].Value = Remark;

                        paramsToStore[32] = new SqlParameter("@edp_Number", SqlDbType.VarChar);
                        paramsToStore[32].Value = row.EdpNO;

                        paramsToStore[33] = new SqlParameter("@toParty", SqlDbType.VarChar);
                        paramsToStore[33].Value = ToParty;



                        ret2 = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_UpdateReceive", paramsToStore);
                        ret2++;
                    }
                }
                catch { }
            }

        }

        return ret2;
    }

    public class GridJdata
    {
        public string OrderNO { get; set; }
        public string StyelID { get; set; }
        public string ColorID { get; set; }
        public string PrintID { get; set; }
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
        public string EdpNO { get; set; }

    }

    #endregion
    #region Bind Alias Name
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GetApproxCostRate(string lblKeyno, string Dep_id, string FromParty, string HUnitInHoue)
    {
        string HOldCost = "";
        string TxtCost = "";
        CommanClass commanclass = new CommanClass();
        if (HUnitInHoue.Trim() == "False")
        {
            HOldCost = commanclass.GetApproxCostRate(lblKeyno, Dep_id, FromParty).ToString();

            TxtCost = HOldCost;
        }
        return TxtCost;
    }
    #endregion

    #region Bind TOParty
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ToPartys[] JobberTOParty(string Dept_ID)
    {
        CommanClass commanclass = new CommanClass();
        string jobType = commanclass.GetJobberRec(int.Parse(Dept_ID));

        SqlParameter[] param = new SqlParameter[1];
        param[0] = new SqlParameter("@jobtype", SqlDbType.VarChar);
        param[0].Value = jobType;
        DataTable dt = new DataTable();
        string str = string.Empty;
        str += "  select * from (select '0' as ptyName, '- Select -' as NAME union select    ptyName,NAME from jobberPro left join  PTY_MT on PTY_MT.Id=jobberPro.ptyName  ";
        str += "  where jobType like  '" + jobType + "' + '%' and NAME is not null and NAME <> '' and  Isnull(PTY_MT.UnitInHouse,0) = 1)p order by NAME";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        List<ToPartys> details = new List<ToPartys>();

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                ToPartys Pobj = new ToPartys();
                Pobj.TONAME = dtrow["ptyName"].ToString();
                Pobj.TONAMEID = dtrow["NAME"].ToString();
                details.Add(Pobj);
            }
        }
        return details.ToArray();
    }
    public class ToPartys
    {
        public string TONAME { get; set; }
        public string TONAMEID { get; set; }
    }
    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string Insert(string lblMode, string lblchallanno, string compcode, string date, string keyNo, string Dep_id)
    {
        string ret = "";
        string ch_ord_no = "";
        if (lblMode.Trim() == "Add Mode")
        {
            ch_ord_no = lblchallanno;

            DataTable dt = new DataTable();
            string StrCheck = "Select * from Production where Ch_Ord_No='" + ch_ord_no + "' ";
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];
            if (dt.Rows.Count > 0)
            {
                GenerateChallanNo(compcode, date, keyNo, Dep_id);
            }

            else
                //   ch_ord_no = ddl_OrderNo.SelectedValue;
                if (lblMode.Trim() == "Add Mode")
                {


                    DataTable dtblcCHeck = GetIssueBalanceCheck(Dep_id);
                    if (dtblcCHeck.Rows.Count > 0)
                    {
                        if (dtblcCHeck.Rows[0]["issue_Balance"].ToString().Trim() == "Y")
                        {
                            // CheckFabricIssue(gv_ProdHourEntry, ch_ord_no, Request.QueryString["dep_id"].ToString(), lblkeyNo.Text, Request.QueryString["Premises"].ToString());
                            if (add == "add" || tobesave == "yes")
                            {
                                return ret = "1";
                                // SaveRecord("1", "", "");
                            }
                            else
                            {
                                return ret = "Please Issue Fabric.Data Can Not Be Saved.";
                                //  ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Please Issue Fabric.Data Can Not Be Saved.');", true);
                                //  Bind();
                            }
                        }
                        else
                        {
                            return ret = "1";
                            // ret = SaveRecord("1", "", "");
                        }
                    }

                }
            if (ret != "0")
            {
                return ret = "Data Submitted Successfully.";
                // ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('');", true);
                //Print Section
                dtextraPer(keyNo);
            }
            else
            {
                return ret = "Some Error Occured, Please Try Again.";
                // ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('');", true);
                //  return;
            }
        }
        else  //Edit Mode
        {

            DataTable dtblcCHeck = GetIssueBalanceCheck(Dep_id);
            if (dtblcCHeck.Rows.Count > 0)
            {
                if (dtblcCHeck.Rows[0]["issue_Balance"].ToString().Trim() == "Y")
                {
                    // CheckFabricIssue(gv_ProdHourEntry, ch_ord_no, Request.QueryString["dep_id"].ToString(), lblkeyNo.Text, Request.QueryString["Premises"].ToString());
                    if (add == "add" || tobesave == "yes")
                    {
                        ret = "2";
                    }
                    else
                    {
                        return ret = "Please Issue Fabric.Data Can Not Be Saved.";
                        // ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Please Issue Fabric.Data Can Not Be Saved.');", true);
                        // Bind();
                    }
                }
                else
                {
                    ret = "2";
                }
            }
            if (ret != "0")
            {
                return ret = "Data Submitted Successfully.";
                //ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('');", true);
                dtextraPer(keyNo);
            }
            else
            {
                return ret = "Some Error Occured, Please Try Again.";
                //  ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('');", true);
                //   return;
            }
        }

    }
    public static DataTable GetIssueBalanceCheck(string ProcessCode)
    {
        string str = string.Empty;
        str = "select ISNULL( issue_Balance,'N')issue_Balance from ol_ProcessTab where  ProcessCode='" + ProcessCode + "'";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return dt;
    }
    // #region
    #region ExtraPrecentageCheck
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string dtextraPer(string Keyno)
    {

        DataTable dtextraPer = new DataTable();
        CommanClass commanclass = new CommanClass();
        dtextraPer = commanclass.GetExtaPer(Keyno);
        return dtextraPer.Rows[0]["EXTRA_PER"].ToString(); ;
    }
    #endregion
    #region ReBind BindFromParty
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static RFromPartys[] REBindFromParty(string Dept)
    {
        string jobType = "";

        CommanClass commanclass = new CommanClass();
        jobType = commanclass.GetJobberRec(int.Parse(Dept));

        SqlParameter[] param = new SqlParameter[1];
        param[0] = new SqlParameter("@jobtype", SqlDbType.VarChar);
        param[0].Value = jobType;
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_FillJobber", param).Tables[0];
        List<RFromPartys> details = new List<RFromPartys>();

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                RFromPartys Pobj = new RFromPartys();
                Pobj.NAME = dtrow["NAME"].ToString();
                Pobj.NAMEID = dtrow["ptyName"].ToString();
                details.Add(Pobj);
            }
        }
        return details.ToArray();
    }
    public class RFromPartys
    {
        public string NAME { get; set; }
        public string NAMEID { get; set; }
    }
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static RCh_Ord_No[] BindOrderNoStyleBase(string style, string jobber, string Dept)
    {

        DataTable dt = new DataTable();
        CommanClass commanclass = new CommanClass();
        dt = commanclass.FillOrderNo(style, jobber, Dept);
        DataRow dr = dt.NewRow();
        List<RCh_Ord_No> details = new List<RCh_Ord_No>();

        dt.Rows.InsertAt(dr, 0);
        RCh_Ord_No Pobj = new RCh_Ord_No();
        Pobj.Ch_Ord_No = dt.Rows[0]["Ch_Ord_No"].ToString();

        return details.ToArray();
    }
    public class RCh_Ord_No
    {
        public string Ch_Ord_No { get; set; }
    }

    //[WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    //public static string BindEditMode(string Jobber, string ChallanOrderNo, string Dept, string Premises, string ProcessName, string Style)
    //{
    //    try
    //    {
    //        CommanClass commanclass = new CommanClass();
    //        BindFromParty(commanclass.GetJobberRec(int.Parse(Dept)));

    //        if (Style == "0")
    //        {
    //            BindOrderNo(Jobber, Jobber, Dept);
    //        }
    //        else
    //        {
    //            BindOrderNoStyleBase(Style, Jobber, Dept);
    //        }
    //    }
    //    catch { }
    //    return "1";


    //}
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Rch_no[] BindOrderNo(string Premises, int Jobber, string Dept)
    {

        CommanClass commanclass = new CommanClass();
        List<Rch_no> details = new List<Rch_no>();
        DataTable dt = commanclass.GetOrderNo(Premises, Jobber, Dept);
        if (dt.Rows.Count > 0)
        {

            foreach (DataRow dtrow in dt.Rows)
            {
                Rch_no Pobj = new Rch_no();
                Pobj.Ch_Ord_No = dtrow["Ch_Ord_No"].ToString();
                details.Add(Pobj);
            }
        }
        return details.ToArray();

    }
    public class Rch_no
    {
        public string Ch_Ord_No { get; set; }
    }

    #endregion
    #region Editable RebindAllField
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static EditiMode[] Rebindalllable(string ProcessCode, int Dep_id, string Ch_OrderNo)
    {

        SqlParameter[] ParamCode = new SqlParameter[1];
        ParamCode[0] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
        ParamCode[0].Value = ProcessCode;
        DataTable dtCode = new DataTable();
        dtCode = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_getProcess", ParamCode).Tables[0];
        if (dtCode.Rows.Count > 0)
        { }
        SqlParameter[] param = new SqlParameter[5];
        param[0] = new SqlParameter("@dept", SqlDbType.VarChar);
        param[0].Value = Dep_id;
        param[1] = new SqlParameter("@process_code", SqlDbType.VarChar);
        param[1].Value = dtCode.Rows[0]["OrderAdd"].ToString() + "," + dtCode.Rows[0]["orderSub"].ToString();   //commanclass.GetProcessType(int.Parse(Depart));
        param[2] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
        param[2].Value = dtCode.Rows[0]["OrderAdd"].ToString();
        param[3] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
        param[3].Value = dtCode.Rows[0]["orderSub"].ToString();

        param[4] = new SqlParameter("@Ch_OrderNo", SqlDbType.VarChar);
        param[4].Value = Ch_OrderNo;
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectUpdateReceive", param).Tables[0];

        DataTable dtt = new DataTable();
        dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, "select From_Party, * from production where Ch_Ord_No='" + Ch_OrderNo + "'").Tables[0];

        CommanClass commanclass = new CommanClass();
        List<EditiMode> details = new List<EditiMode>();
        if (dt.Rows.Count > 0)
        {

            EditiMode Pobj = new EditiMode();
            Pobj.lblBuyer = dt.Rows[0]["buyer"].ToString();
            Pobj.lblkeyNo = dt.Rows[0]["KeyNo"].ToString();
            Pobj.lblStyle = dt.Rows[0]["styleNo"].ToString();
            Pobj.lbl_Date = dt.Rows[0]["Ch_Ord_Dt"].ToString();
            Pobj.txtremark = dt.Rows[0]["remark"].ToString();
            Pobj.lblToParty = dtt.Rows[0]["From_Party"].ToString();
            //Pobj.TxtPartyChallanDate = dt.Rows[0]["pty_ch_dt"].ToString();
            Pobj.txtDeliveryDate = commanclass.GetDeliveryDateFun(dt.Rows[0]["KeyNo"].ToString());
            // changeHeaderTextUpdate(dt.Rows[0]["Size_Type"].ToString());
            details.Add(Pobj);

        }
        return details.ToArray();
    }
    public class EditiMode
    {
        public string lblBuyer { get; set; }
        public string lblkeyNo { get; set; }
        public string lblStyle { get; set; }
        public string lbl_Date { get; set; }
        public string txtremark { get; set; }
        public string TxtPartyChallanno { get; set; }
        public string TxtPartyChallanDate { get; set; }
        public string txtDeliveryDate { get; set; }
        public string lblToParty { get; set; }
    }
    #endregion
    #region changeHeaderTextUpdate
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CHeaderTextupdate[] changeHeaderTextUpdate(string ProcessCode, int Dep_id, string Ch_OrderNo)
    {
        string sizeType = "";

        SqlParameter[] ParamCode = new SqlParameter[1];
        ParamCode[0] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
        ParamCode[0].Value = ProcessCode;
        DataTable dtCode = new DataTable();
        dtCode = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_getProcess", ParamCode).Tables[0];
        if (dtCode.Rows.Count > 0)
        { }
        SqlParameter[] param = new SqlParameter[5];
        param[0] = new SqlParameter("@dept", SqlDbType.VarChar);
        param[0].Value = Dep_id;
        param[1] = new SqlParameter("@process_code", SqlDbType.VarChar);
        param[1].Value = dtCode.Rows[0]["OrderAdd"].ToString() + "," + dtCode.Rows[0]["orderSub"].ToString();   //commanclass.GetProcessType(int.Parse(Depart));
        param[2] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
        param[2].Value = dtCode.Rows[0]["OrderAdd"].ToString();
        param[3] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
        param[3].Value = dtCode.Rows[0]["orderSub"].ToString();

        param[4] = new SqlParameter("@Ch_OrderNo", SqlDbType.VarChar);
        param[4].Value = Ch_OrderNo;
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectUpdateReceive", param).Tables[0];

        sizeType = dt.Rows[0]["Size_Type"].ToString();

        string str = string.Empty;
        str = "select * from size_ma where id='" + sizeType + "'";
        DataTable dtsize = new DataTable();
        dtsize = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        List<CHeaderTextupdate> details = new List<CHeaderTextupdate>();
        CHeaderTextupdate HeaderText = new CHeaderTextupdate();
        if (dtsize.Rows.Count > 0)
        {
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

            details.Add(HeaderText);
        }
        return details.ToArray();
    }
    public class CHeaderTextupdate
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

    }
    #endregion
    #region ReBindGrid
    [WebMethod]
    public static List<Dictionary<string, object>> RebindFABRICATIONRECEIVED(string ProcessCode, int Dep_id, string Ch_OrderNo)
    {
        SqlParameter[] ParamCode = new SqlParameter[1];
        ParamCode[0] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
        ParamCode[0].Value = ProcessCode;
        DataTable dtCode = new DataTable();
        dtCode = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_getProcess", ParamCode).Tables[0];
        if (dtCode.Rows.Count > 0)
        { }
        SqlParameter[] param = new SqlParameter[5];
        param[0] = new SqlParameter("@dept", SqlDbType.VarChar);
        param[0].Value = Dep_id;
        param[1] = new SqlParameter("@process_code", SqlDbType.VarChar);
        param[1].Value = dtCode.Rows[0]["OrderAdd"].ToString() + "," + dtCode.Rows[0]["orderSub"].ToString();   //commanclass.GetProcessType(int.Parse(Depart));
        param[2] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
        param[2].Value = dtCode.Rows[0]["OrderAdd"].ToString();
        param[3] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
        param[3].Value = dtCode.Rows[0]["orderSub"].ToString();

        param[4] = new SqlParameter("@Ch_OrderNo", SqlDbType.VarChar);
        param[4].Value = Ch_OrderNo;
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectUpdateReceive", param).Tables[0];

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


        if (CompCode == "" || CompCode == null || SloginCompCode == null || SloginCompCode == "" || Username == "" && Username == null)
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

    #region Check Session
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string BdtextraPer(string Keynumber)
    {
        CommanClass commanclass = new CommanClass();
        DataTable dtextraPer = new DataTable();
        dtextraPer = commanclass.GetExtaPer(Keynumber);
        return dtextraPer.Rows[0]["EXTRA_PER"].ToString();

    }
    #endregion


}