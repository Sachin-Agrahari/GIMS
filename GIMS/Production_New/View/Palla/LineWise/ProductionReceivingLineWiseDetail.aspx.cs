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
public partial class Production_New_View_Palla_ProductionReceivingLineWiseDetail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string DeptId = Request.QueryString["Dept_Id"].ToString();
        string Key_Number = Request.QueryString["Key_Number"].ToString();
        string Print = Request.QueryString["Print"].ToString();
        string Color = Request.QueryString["Color"].ToString();       
        string LineNo = Request.QueryString["LineNO"].ToString();
        string Hour = Request.QueryString["Hour"].ToString();
        string Premises = Request.QueryString["Premises"].ToString();
        string ChOrdDate = Request.QueryString["ChOrdDate"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadData('" + DeptId + "','" + Key_Number + "','" + Print + "','" + Color + "','" + LineNo + "','" + Hour + "','" + Premises + "','" + ChOrdDate + "');", true);
    }
    #region Bind Grid
    /// <summary>
    /// Bind main Grid
    /// </summary>
    /// <param name="DeptID">5</param>
    /// <param name="Key_Number">16-0627</param>
    /// <param name="printID">0</param>
    /// <param name="ColourID">1913</param>
    /// <param name="CompCode">GG193</param>
    /// <param name="ChOrdDate">12-Dec-2016</param>
    /// <returns></returns>
    [WebMethod]    
    public static List<Dictionary<string, object>> BindGrd(string DeptID, string Key_Number, string printID, string ColourID, string CompCode, string ChOrdDate,string Line,string Hour)
    {

        CommanClass commanclass = new CommanClass();
        DataTable Dtt = new DataTable();
        SqlParameter[] param = new SqlParameter[8];

        param[0] = new SqlParameter("@DeptID", SqlDbType.VarChar);
        param[0].Value = DeptID;

        param[1] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
        param[1].Value = Key_Number;

        param[2] = new SqlParameter("@printID", SqlDbType.VarChar);
        param[2].Value = printID;

        param[3] = new SqlParameter("@ColourID", SqlDbType.VarChar);
        param[3].Value = ColourID;

        param[4] = new SqlParameter("@CompCode", SqlDbType.VarChar);
        param[4].Value = CompCode;

        param[5] = new SqlParameter("@ChOrdDate", SqlDbType.VarChar);
        param[5].Value = ChOrdDate;

        param[6] = new SqlParameter("@Line_No", SqlDbType.VarChar);
        param[6].Value = Line;

        param[7] = new SqlParameter("@Hour", SqlDbType.VarChar);
        param[7].Value = Hour;

        Dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "SP_ProdSizeWisebal", param).Tables[0];

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        if (Dtt.Rows.Count > 0)
        {
            foreach (DataRow dr in Dtt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in Dtt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
        }

        return rows;
    }
    #endregion   
    #region "Save"
    /// <summary>
    /// Save Main Record 
    /// </summary>
    /// <param name="GridJdata"> Its hold all grid data</param>
    /// <returns></returns>
    [WebMethod]
    public static int InsertData(ProdData[] GridJdata)
    {
        int ret = 0;

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();
        using (SqlTransaction trans = conn.BeginTransaction())
        {
            try
            {
                foreach (ProdData row in GridJdata.ToList())
                {

                    SqlParameter[] paramsToStore = new SqlParameter[30];

                    paramsToStore[0] = new SqlParameter("@OrderNum", SqlDbType.NVarChar);
                    paramsToStore[0].Value = row.OrderNum;
                    paramsToStore[1] = new SqlParameter("@Style", SqlDbType.NVarChar);
                    paramsToStore[1].Value = row.Style;
                    paramsToStore[2] = new SqlParameter("@ColorID", SqlDbType.Int);
                    paramsToStore[2].Value = row.ColorID;
                    paramsToStore[3] = new SqlParameter("@PrintID", SqlDbType.Int);
                    paramsToStore[3].Value = row.PrintID;
                    paramsToStore[4] = new SqlParameter("@ss1", SqlDbType.Int);
                    paramsToStore[4].Value = (row.s1 == "" ? "0" : row.s1);
                    paramsToStore[5] = new SqlParameter("@ss2", SqlDbType.Int);
                    paramsToStore[5].Value = (row.s2 == "" ? "0" : row.s2);
                    paramsToStore[6] = new SqlParameter("@ss3", SqlDbType.Int);
                    paramsToStore[6].Value = (row.s3 == "" ? "0" : row.s3);
                    paramsToStore[7] = new SqlParameter("@ss4", SqlDbType.Int);
                    paramsToStore[7].Value = (row.s4 == "" ? "0" : row.s4);
                    paramsToStore[8] = new SqlParameter("@ss5", SqlDbType.Int);
                    paramsToStore[8].Value = (row.s5 == "" ? "0" : row.s5);
                    paramsToStore[9] = new SqlParameter("@ss6", SqlDbType.Int);
                    paramsToStore[9].Value = (row.s6 == "" ? "0" : row.s6);
                    paramsToStore[10] = new SqlParameter("@ss7", SqlDbType.Int);
                    paramsToStore[10].Value = (row.s7 == "" ? "0" : row.s7);
                    paramsToStore[11] = new SqlParameter("@ss8", SqlDbType.Int);
                    paramsToStore[11].Value = (row.s8 == "" ? "0" : row.s8);
                    paramsToStore[12] = new SqlParameter("@ss9", SqlDbType.Int);
                    paramsToStore[12].Value = (row.s9 == "" ? "0" : row.s9);
                    paramsToStore[13] = new SqlParameter("@ss10", SqlDbType.Int);
                    paramsToStore[13].Value = (row.s10 == "" ? "0" : row.s10);
                    paramsToStore[14] = new SqlParameter("@ss11", SqlDbType.Int);
                    paramsToStore[14].Value = (row.s11 == "" ? "0" : row.s11);
                    paramsToStore[15] = new SqlParameter("@ss12", SqlDbType.Int);
                    paramsToStore[15].Value = (row.s12 == "" ? "0" : row.s12);
                    paramsToStore[16] = new SqlParameter("@ss13", SqlDbType.Int);
                    paramsToStore[16].Value = (row.s13 == "" ? "0" : row.s13);
                    paramsToStore[17] = new SqlParameter("@ss14", SqlDbType.Int);
                    paramsToStore[17].Value = (row.s14 == "" ? "0" : row.s14);
                    paramsToStore[18] = new SqlParameter("@ss15", SqlDbType.Int);
                    paramsToStore[18].Value = (row.s15 == "" ? "0" : row.s15);
                    paramsToStore[19] = new SqlParameter("@Date", SqlDbType.NVarChar);
                    paramsToStore[19].Value = row.Date;
                    paramsToStore[20] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                    paramsToStore[20].Value = row.Compcode;
                    paramsToStore[21] = new SqlParameter("@Line_No", SqlDbType.NVarChar);
                    paramsToStore[21].Value = row.Line_No;
                    paramsToStore[22] = new SqlParameter("Hour_No", SqlDbType.Int);
                    paramsToStore[22].Value = row.Hour_No;
                    paramsToStore[23] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                    paramsToStore[23].Value = HttpContext.Current.Session["LoginName"].ToString();
                    paramsToStore[24] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                    paramsToStore[24].Value = HttpContext.Current.Request.UserHostAddress;          
                    paramsToStore[25] = new SqlParameter("@ponumber", SqlDbType.VarChar);
                    paramsToStore[25].Value = row.ponumber;
                    paramsToStore[26] = new SqlParameter("@party", SqlDbType.VarChar);
                    paramsToStore[26].Value = row.party;
                    paramsToStore[27] = new SqlParameter("@DeptId", SqlDbType.VarChar);
                    paramsToStore[27].Value = row.DeptId;
                    paramsToStore[28] = new SqlParameter("@Desc", SqlDbType.VarChar);
                    paramsToStore[28].Value = row.Desc;
                    paramsToStore[29] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                    paramsToStore[29].Value = row.Key_Number;

                    ret += SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "sp_InsertHourWiseProd_Size", paramsToStore);

                }
                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                ret = 0;
            }
            finally
            {
                conn.Close();
            }


        }

        return ret;
    }
    public class ProdData
    {

        public string OrderNum { get; set; }
        public string Style { get; set; }
        public string ColorID { get; set; }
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
        public string Date { get; set; }
        public string Compcode { get; set; }
        public string Line_No { get; set; }
        public string Hour_No { get; set; }
        public string PrintID { get; set; }
        public string ponumber { get; set; }
        public string party { get; set; }
        public string DeptId { get; set; }
        public string Desc { get; set; }
        public string Key_Number { get; set; }


    }
    #endregion
    #region "Delete record"
    /// <summary>
    /// Delete grid Already saved data
    /// </summary>
    /// <param name="GridJdata"></param>
    /// <returns></returns>
    [WebMethod]
    public static int DeleteRecord(ProdData[] GridJdata)
    {
        int ret = 0;

        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
        conn.Open();
        using (SqlTransaction trans = conn.BeginTransaction())
        {
            try
            {
                foreach (ProdData row in GridJdata.ToList())
                {

                    SqlParameter[] paramsToStore = new SqlParameter[8];

                    paramsToStore[0] = new SqlParameter("@OrderNum", SqlDbType.NVarChar);
                    paramsToStore[0].Value = row.OrderNum;
                    paramsToStore[1] = new SqlParameter("@Style", SqlDbType.NVarChar);
                    paramsToStore[1].Value = row.Style;
                    paramsToStore[2] = new SqlParameter("@ColorID", SqlDbType.Int);
                    paramsToStore[2].Value = row.ColorID;
                    paramsToStore[3] = new SqlParameter("@PrintID", SqlDbType.Int);
                    paramsToStore[3].Value = row.PrintID;
                    paramsToStore[4] = new SqlParameter("@Date", SqlDbType.NVarChar);
                    paramsToStore[4].Value = row.Date;
                    paramsToStore[5] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                    paramsToStore[5].Value = row.Compcode;
                    paramsToStore[6] = new SqlParameter("@Line_No", SqlDbType.NVarChar);
                    paramsToStore[6].Value = row.Line_No;
                    paramsToStore[7] = new SqlParameter("@Hour_No", SqlDbType.NVarChar);
                    paramsToStore[7].Value = row.Hour_No;

                    ret += SqlHelper.ExecuteNonQuery(trans, CommandType.StoredProcedure, "sp_DeleteHourWiseProd_Size_new", paramsToStore);

                }
                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                ret = 0;
            }
            finally
            {
                conn.Close();
            }


        }

        return ret;
    }

    #endregion
    #region "Bind" "Grid" "Header" "Text"
    /// <summary>
    /// Bind Header(Sizes) of grid
    /// </summary>
    /// <param name="Key_Number">16-0627</param>
    /// <returns></returns>
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static ProReceived[] BindGridHeaderText(string Key_Number)
    {
        DataTable dtsize1 = new DataTable();
        CommanClass commanclass = new CommanClass();
        string str = "Select * from SIZE_MA where id =(Select min(SIZE_TYPE) from STYLE_SIZE_DELIVERY where KEY_NUMBER='" + Key_Number + "')";
        dtsize1 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        List<ProReceived> details = new List<ProReceived>();
        ProReceived HeaderText = new ProReceived();

        if (dtsize1.Rows.Count > 0)
        {

            HeaderText.s1 = dtsize1.Rows[0]["S1"].ToString();
            HeaderText.s2 = dtsize1.Rows[0]["S2"].ToString();
            HeaderText.s3 = dtsize1.Rows[0]["S3"].ToString();
            HeaderText.s4 = dtsize1.Rows[0]["S4"].ToString();
            HeaderText.s5 = dtsize1.Rows[0]["S5"].ToString();
            HeaderText.s6 = dtsize1.Rows[0]["S6"].ToString();
            HeaderText.s7 = dtsize1.Rows[0]["S7"].ToString();
            HeaderText.s8 = dtsize1.Rows[0]["S8"].ToString();
            HeaderText.s9 = dtsize1.Rows[0]["S9"].ToString();
            HeaderText.s10 = dtsize1.Rows[0]["S10"].ToString();
            HeaderText.s11 = dtsize1.Rows[0]["S11"].ToString();
            HeaderText.s12 = dtsize1.Rows[0]["S12"].ToString();
            HeaderText.s13 = dtsize1.Rows[0]["S13"].ToString();
            HeaderText.s14 = dtsize1.Rows[0]["S14"].ToString();
            HeaderText.s15 = dtsize1.Rows[0]["S15"].ToString();
            details.Add(HeaderText);

        }

        return details.ToArray();


    }
    public class ProReceived
    {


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
    }


    #endregion
    #region Bind Fabrication AVG
    /// <summary>
    /// Saving time its a validation 
    /// </summary>
    /// <param name="KeyNo">16-0627</param>
    /// <returns></returns>
    [WebMethod]
    public static List<Dictionary<string, object>> BindFabricationAVG(string KeyNo)
    {
        DataTable dt = new DataTable();
        try
        {
            string str = "OL_FabricationAVG_Det '" + KeyNo + "'";

            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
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
    #region Bind Fabric Issue Grid Check
    /// <summary>
    /// Check Fabric Issued or not
    /// </summary>
    /// <param name="Premisess">GG193</param>
    /// <param name="LineNO">F4</param>
    /// <param name="Hourno">1</param>
    /// <param name="Date">12-Dec-2016</param>
    /// <param name="ColorID">1913</param>
    /// <param name="PrintID">0</param>
    /// <param name="StyleID">60386</param>
    /// <param name="PONUMBER">2068546</param>
    /// <param name="BalQty">962</param>
    /// <param name="CurrentQty">10</param>
    /// <param name="Party">1913</param>
    /// <param name="DeptId">5</param>
    /// <param name="Desc">TOP</param>
    /// <param name="Key_Number">16-0627</param>
    /// <returns></returns>
    [WebMethod]
    public static List<Dictionary<string, object>> BindFabricIssue(string Premisess, string LineNO, string Hourno, string Date, string ColorID
        , string PrintID, string StyleID, string PONUMBER, string BalQty, string CurrentQty, string Party, string DeptId, string Desc, string Key_Number)
    {
        DataSet ds = new DataSet();
        try
        {

            SqlParameter[] paramsToStore = new SqlParameter[16];

            paramsToStore[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
            paramsToStore[0].Value = Premisess;

            paramsToStore[1] = new SqlParameter("@Styles", SqlDbType.VarChar);
            paramsToStore[1].Value = StyleID;

            paramsToStore[2] = new SqlParameter("@ColorIDs", SqlDbType.NVarChar);
            paramsToStore[2].Value = (ColorID == "" ? "0" : ColorID);

            paramsToStore[3] = new SqlParameter("@PrintIDs", SqlDbType.NVarChar);
            paramsToStore[3].Value = (PrintID == "" ? "0" : PrintID);

            paramsToStore[4] = new SqlParameter("@BalQtys", SqlDbType.VarChar);
            paramsToStore[4].Value = (BalQty == "" ? "0" : BalQty);

            paramsToStore[5] = new SqlParameter("@CurrentQty", SqlDbType.VarChar);
            paramsToStore[5].Value = (CurrentQty == "" ? "0" : CurrentQty);

            paramsToStore[6] = new SqlParameter("@Date", SqlDbType.NVarChar);
            paramsToStore[6].Value = Date;

            paramsToStore[7] = new SqlParameter("@Line_No", SqlDbType.NVarChar);
            paramsToStore[7].Value = LineNO;

            paramsToStore[8] = new SqlParameter("@Hour_No", SqlDbType.Int);
            paramsToStore[8].Value = Hourno;

            paramsToStore[9] = new SqlParameter("@UserName", SqlDbType.NVarChar);
            paramsToStore[9].Value = HttpContext.Current.Session["LoginName"].ToString();

            paramsToStore[10] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
            paramsToStore[10].Value = HttpContext.Current.Request.UserHostAddress;

            paramsToStore[11] = new SqlParameter("@PoNumber", SqlDbType.VarChar);
            paramsToStore[11].Value = PONUMBER;

            paramsToStore[12] = new SqlParameter("@Party", SqlDbType.VarChar);
            paramsToStore[12].Value = Party;

            paramsToStore[13] = new SqlParameter("@DeptId", SqlDbType.VarChar);
            paramsToStore[13].Value = DeptId;

            paramsToStore[14] = new SqlParameter("@Desc", SqlDbType.VarChar);
            paramsToStore[14].Value = Desc;

            paramsToStore[15] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
            paramsToStore[15].Value = Key_Number;
            ds = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "Sp_Production_BindSwing_issue", paramsToStore);

        }
        catch { }
        DataTable dt = ds.Tables[0];
        // dt.Merge(ds.Tables[1]);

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
    #region Save fabricationAvgData
    /// <summary>
    /// Save Fabric Average 
    /// </summary>
    /// <param name="GridJdata"></param>
    /// <returns></returns>
    [WebMethod]
    public static string SaveFabricationAVGData(FabAvgdata[] GridJdata)
    {

        int ret = 0;
        string UniQueId = DateTime.Now.ToString() + HttpContext.Current.Request.UserHostAddress; // HttpContext.Current.Session["LoginName"].ToString();
        try
        {

            foreach (FabAvgdata row in GridJdata.ToList())
            {
                SqlParameter[] paramsToStore = new SqlParameter[12];

                paramsToStore[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
                paramsToStore[0].Value = row.KeyNumber;

                paramsToStore[1] = new SqlParameter("@Accessory", SqlDbType.VarChar);
                paramsToStore[1].Value = row.AccID;

                paramsToStore[2] = new SqlParameter("@Type", SqlDbType.NVarChar);
                paramsToStore[2].Value = row.TypeId;

                paramsToStore[3] = new SqlParameter("@Size", SqlDbType.NVarChar);
                paramsToStore[3].Value = row.SizeID;

                paramsToStore[4] = new SqlParameter("@Colour", SqlDbType.VarChar);
                paramsToStore[4].Value = row.ColorID;

                paramsToStore[5] = new SqlParameter("@UOM", SqlDbType.VarChar);
                paramsToStore[5].Value = row.UOMId;

                paramsToStore[6] = new SqlParameter("@Process", SqlDbType.NVarChar);
                paramsToStore[6].Value = row.Process;

                paramsToStore[7] = new SqlParameter("@AVG", SqlDbType.NVarChar);
                paramsToStore[7].Value = row.CurrAVG;

                paramsToStore[8] = new SqlParameter("@Style_fab_Id", SqlDbType.Int);
                paramsToStore[8].Value = row.Style_fab_Id;

                paramsToStore[9] = new SqlParameter("@LoginName", SqlDbType.NVarChar);
                paramsToStore[9].Value = HttpContext.Current.Session["LoginName"].ToString();

                paramsToStore[10] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                paramsToStore[10].Value = HttpContext.Current.Request.UserHostAddress;

                paramsToStore[11] = new SqlParameter("@IPAddress", SqlDbType.NVarChar);
                paramsToStore[11].Value = UniQueId;

                ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "OL_SPSaveFabricationAVG", paramsToStore);
            }
        }
        catch
        {
        }


        if (ret == 0)
            UniQueId = "0";

        return UniQueId;

    }
    public class FabAvgdata
    {
        public string KeyNumber { get; set; }
        public string AccID { get; set; }
        public string TypeId { get; set; }
        public string SizeID { get; set; }
        public string ColorID { get; set; }
        public string UOMId { get; set; }
        public string Process { get; set; }
        public string CurrAVG { get; set; }
        public string Style_fab_Id { get; set; }
        public string CompName { get; set; }


    }
    #endregion
    #region Check Plan
    /// <summary>
    /// Check already planned or not validation
    /// </summary>
    /// <param name="Key_Number">16-0627</param>
    /// <param name="Line">F4</param>
    /// <param name="Qty">962</param>
    /// <param name="Pdate">12-Dec-2016</param>
    /// <param name="CompCode">GG193</param>
    /// <returns></returns>
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CheckPlan(string Key_Number, string Line, string Qty, string Pdate, string CompCode)
    {
        string str = string.Empty;
        try
        {
            str = "sp_chkPlan '" + Key_Number + "','" + Line + "','" + Qty + "','" + Pdate + "','" + CompCode + "'";
            DataTable Dt = new DataTable();
            Dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.Text, str).Tables[0];

            if (Dt.Rows.Count > 0)
                str = Dt.Rows[0][0].ToString();
            else
                str = "";

        }
        catch { }
        return str;
    }
    #endregion

}