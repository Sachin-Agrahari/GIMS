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

public partial class Production_New_View_Palla_LineWise_ProductionEntry_StyleWiseNw : System.Web.UI.Page
{
    #region Global Variable
    GGWebService CompDet = new GGWebService();
    CommanClass commn = new CommanClass();
    public static string LblCompName { get; set; }
    public static string LblAddress { get; set; }
    public static string lbl_Permises { get; set; }
    public static string lbl_Lineno { get; set; }
    public static string lbl_Hourno { get; set; }
    public static string lbl_Date { get; set; }
    public static string Type { get; set; }
    public static string StyleID { get; set; }
    public static string Department { get; set; }
    public static string LoginName { get; set; }
    public static string ComputerName { get; set; }
    public static string DeptId { get; set; }
    public static string Key_number { get; set; }

    #endregion

    #region Page_Load
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session.Count == 0 || Request.QueryString["Premises"] == null)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Session Expired.Please Re-Login ...');", true);
            return;
        }

        DataTable Dt = new DataTable();
        Dt = CompDet.GetCompName(Session["CookieConnection"].ToString());
        LblCompName = Dt.Rows[0]["COMPANY"].ToString();
        LblAddress = Dt.Rows[0]["ADDRESS1"].ToString();

        lbl_Permises = Request.QueryString["Premises"].ToString();
        lbl_Lineno = Request.QueryString["LineNO"].ToString();
        lbl_Hourno = ((Request.QueryString["Hour"].ToString() == "0") ? "All" : Request.QueryString["Hour"].ToString());
        lbl_Date = Request.QueryString["Date"].ToString();
        Type = Request.QueryString["Type"].ToString();
        StyleID = Request.QueryString["StyleID"].ToString();
        Department = Request.QueryString["Department"].ToString();
        Key_number = Request.QueryString["Key_number"].ToString();

        LoginName = Session["LoginName"].ToString();
        ComputerName = Request.UserHostAddress;
        if (Request.QueryString["DeptId"] != null)
            DeptId = Request.QueryString["DeptId"].ToString();
        
        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnloadQueryString('" + lbl_Permises + "','" + lbl_Lineno + "','" + lbl_Hourno + "','" + lbl_Date
            + "','" + Type + "','" + Department + "','" + LblCompName + "','" + LblAddress + "','" + StyleID + "','" + DeptId + "','" + Key_number + "');", true);
    }
    #endregion

    #region Bind Main Grid
    [WebMethod]    
    public static List<Dictionary<string, object>> BindmainGrid(string Premisess, string Date, string Department, string LineNO, string Hourno, string CustomStyle, string Style, string DeptId, string Key_number)
    {
        DataTable dt = new DataTable();
        SqlParameter[] paramsToStore = new SqlParameter[8];

        paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
        paramsToStore[0].Size = 500;
        paramsToStore[0].Value = Premisess;

        paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
        paramsToStore[1].Size = 100;
        paramsToStore[1].Value = Date;

        paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.NVarChar);
        paramsToStore[2].Size = 100;
        paramsToStore[2].Value = Department;

        paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
        paramsToStore[3].Size = 100;
        paramsToStore[3].Value = LineNO;

        paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.VarChar);
        paramsToStore[4].Value = lbl_Hourno;

        paramsToStore[5] = new SqlParameter("@StyleID", SqlDbType.VarChar);
        paramsToStore[5].Size = 100;
        paramsToStore[5].Value = Style;

        paramsToStore[6] = new SqlParameter("@DeptId", SqlDbType.VarChar);
        paramsToStore[6].Value = DeptId;

        paramsToStore[7] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
        paramsToStore[7].Value = Key_number;
        
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, CommandType.StoredProcedure, "Sp_SelecthourWiseprodPlanEntry", paramsToStore).Tables[0];

        DataView dv = new DataView();
        string Condition = "STYLENO like '" + CustomStyle.Trim() + "%'";

        if (CustomStyle != "")
        {
            dv = dt.DefaultView;
            dv.RowFilter = Condition;
            dt = dv.ToTable();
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
    #region Insert

    [WebMethod]
    public static int InsertGridData(C_GridJdata[] GridJdata, string Premises, string LineNO, string Hour, string Date, string FabAvgUniqID,string DepTid)
    {

        int ret = 0;
        try
        {
            foreach (C_GridJdata row in GridJdata.ToList())
            {
                SqlParameter[] paramsToStore = new SqlParameter[17];

                paramsToStore[0] = new SqlParameter("@Compcode", SqlDbType.VarChar);
                paramsToStore[0].Size = 50;
                paramsToStore[0].Value = Premises;

                paramsToStore[1] = new SqlParameter("@Styles", SqlDbType.VarChar);
                paramsToStore[1].Size = 4000;
                paramsToStore[1].Value = row.StyleID;

                paramsToStore[2] = new SqlParameter("@ColorIDs", SqlDbType.NVarChar);
                paramsToStore[2].Size = 50;
                paramsToStore[2].Value = (row.ColorID == "" ? "0" : row.ColorID);

                paramsToStore[3] = new SqlParameter("@PrintIDs", SqlDbType.NVarChar);
                paramsToStore[3].Size = 50;
                paramsToStore[3].Value = (row.PrintID == "" ? "0" : row.PrintID);

                paramsToStore[4] = new SqlParameter("@BalQtys", SqlDbType.VarChar);
                paramsToStore[4].Size = 4000;
                paramsToStore[4].Value = (row.BalQty == "" ? "0" : row.BalQty);

                paramsToStore[5] = new SqlParameter("@CurrentQty", SqlDbType.VarChar);
                paramsToStore[5].Size = 4000;
                paramsToStore[5].Value = (row.CurrentQty == "" ? "0" : row.CurrentQty);

                paramsToStore[6] = new SqlParameter("@Date", SqlDbType.NVarChar);
                paramsToStore[6].Size = 15;
                paramsToStore[6].Value = Date;

                paramsToStore[7] = new SqlParameter("@Line_No", SqlDbType.NVarChar);
                paramsToStore[7].Size = 10;
                paramsToStore[7].Value = LineNO;

                paramsToStore[8] = new SqlParameter("@Hour_No", SqlDbType.Int);
                paramsToStore[8].Value = Hour;

                paramsToStore[9] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                paramsToStore[9].Size = 50;
                paramsToStore[9].Value = LoginName;

                paramsToStore[10] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                paramsToStore[10].Size = 50;
                paramsToStore[10].Value = HttpContext.Current.Request.UserHostAddress;

                paramsToStore[11] = new SqlParameter("@PoNumber", SqlDbType.VarChar);
                paramsToStore[11].Value = row.PONUMBER;

                paramsToStore[12] = new SqlParameter("@Party", SqlDbType.VarChar);
                paramsToStore[12].Value = row.Party;

                paramsToStore[13] = new SqlParameter("@FabAvgUniqID", SqlDbType.VarChar);
                paramsToStore[13].Value = FabAvgUniqID;

                paramsToStore[14] = new SqlParameter("@DeptId", SqlDbType.VarChar);
                paramsToStore[14].Value = DepTid;

                paramsToStore[15] = new SqlParameter("@Desc", SqlDbType.VarChar);
                paramsToStore[15].Value = row.Dess;

                paramsToStore[16] = new SqlParameter("@KEY_NUMBER", SqlDbType.VarChar);
                paramsToStore[16].Value = row.KEY_NUMBER;

                ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertProduction_SizeWise", paramsToStore);

            }
        }
        catch
        {
        }
        return ret;
    }

    public class C_GridJdata
    {
        public string StyleID { get; set; }
        public string BalQty { get; set; }
        public string CurrentQty { get; set; }
        public string ColorID { get; set; }
        public string PrintID { get; set; }
        public string PONUMBER { get; set; }
        public string Party { get; set; }
        public string Dess { get; set; }
        public string KEY_NUMBER { get; set; }
    }
    
    #endregion

    #region Check Session
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CountSession()
    {
        string retVal = "1";
        if (lbl_Permises == "" || lbl_Permises == null || LoginName == "" || LoginName == null || LblCompName == null || LblCompName == "")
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
    #region Check Plan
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
    #region Bind Fabric Issue Grid Check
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
            paramsToStore[9].Value = LoginName;

            paramsToStore[10] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
            paramsToStore[10].Value = ComputerName;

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
    #region Bind Fabrication AVG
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
    #region Save fabricationAvgData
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

}
