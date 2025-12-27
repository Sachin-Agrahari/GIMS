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

public partial class Production_New_CommonProduction_CommonProductionReceive : System.Web.UI.Page
{
    #region Web Service
    GGWebService CompDet = new GGWebService();
    CommanClass commanclass = new CommanClass();
    #endregion
    public static string Compcode { get; set; }
    public static string DepartName { get; set; }
    public static string Dep_id { get; set; }
    public static string InOutHouse { get; set; }
    public static string Print { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        /// string Dep_id = "30";
        string CompName = "";
        string Address = "";
        Compcode = Session["CookieConnection"].ToString();
        Dep_id = Request.QueryString["dep_id"].ToString();
        

        if (Request.QueryString["Print"] != null)
        {
            Print = Request.QueryString["Print"].ToString();
        }

        if (Request.QueryString["InOutHouse"] != null)
        {
            InOutHouse = Request.QueryString["InOutHouse"].ToString();
        }

        DepartName = commanclass.GetProcess_Name(Dep_id);

        GGWebService a = new GGWebService();

        if (Dep_id != null)
        {
            DataTable DCom = new DataTable();
            DCom = a.GetCompName(Session["CookieConnection"].ToString());
            CompName = DCom.Rows[0]["COMPANY"].ToString();
            Address = DCom.Rows[0]["ADDRESS1"].ToString();

        }

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadData('" + Dep_id + "','" + Compcode + "','" + DepartName
            + "','" + CompName + "','" + Address + "','" + InOutHouse + "','" + Print + "');", true);

    }
    #region Bind Premises :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static C_Premises[] Premises(string Dep_id)
    {
        List<C_Premises> details = new List<C_Premises>();
        CommanClass commanclass = new CommanClass();
        DataTable dt = new DataTable();
        dt = commanclass.GetPremises(Dep_id);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                C_Premises Obj = new C_Premises();
                Obj.PREMISES = dtrow["PREMISES"].ToString();
                Obj.CompCode = dtrow["CompCode"].ToString();
                details.Add(Obj);
            }
        }
        return details.ToArray();
    }
    public class C_Premises
    {
        public string PREMISES { get; set; }
        public string CompCode { get; set; }
    }
    #endregion
    #region Bind Style :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static C_Style[] Style(string Dep_id, string CompCode)
    {
        List<C_Style> details = new List<C_Style>();
        CommanClass commanclass = new CommanClass();


        DataTable dt = new DataTable();
        dt = commanclass.FillStyle(Dep_id, CompCode);

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                C_Style Obj = new C_Style();
                Obj.stylename = dtrow["stylename"].ToString();
                Obj.styleid = dtrow["styleid"].ToString();
                details.Add(Obj);
            }
        }
        return details.ToArray();
    }
    public class C_Style
    {
        public string stylename { get; set; }
        public string styleid { get; set; }
    }
    #endregion
    #region Bind Jobber :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static C_Jobber[] Jobber(string Dep_id, string Style, string Compcode)
    {
        List<C_Jobber> details = new List<C_Jobber>();
        CommanClass commanclass = new CommanClass();
        if (Style == "0")
        {
           string Dep_id1 = commanclass.GetJobberRec(int.Parse(Dep_id));        
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@jobtype", SqlDbType.VarChar);
            param[0].Value = Dep_id1;
            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_FillJobber", param).Tables[0];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dtrow in dt.Rows)
                {
                    C_Jobber Obj = new C_Jobber();
                    Obj.NAME = dtrow["NAME"].ToString();
                    Obj.ptyName = dtrow["ptyName"].ToString();
                    details.Add(Obj);
                }
            }
        }
        else
        {
            DataTable dt = commanclass.FillJobberEditMode(Dep_id, Compcode, Style);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dtrow in dt.Rows)
                {
                    C_Jobber Obj = new C_Jobber();
                    Obj.NAME = dtrow["NAME"].ToString();
                    Obj.ptyName = dtrow["Id"].ToString();
                    details.Add(Obj);
                }
            }
        }
        return details.ToArray();
    }
    public class C_Jobber
    {
        public string NAME { get; set; }
        public string ptyName { get; set; }
    }
    #endregion
    #region Bind Ch_Ord_No :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static C_Ch_Ord_No[] Ch_Ord_No(string Dep_id, string CompCode, string Style)
    {
        List<C_Ch_Ord_No> details = new List<C_Ch_Ord_No>();
        CommanClass commanclass = new CommanClass();

        if (Style == "0")
        {
            DataTable dt = commanclass.FillDefaultChallanNo(Dep_id, CompCode);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dtrow in dt.Rows)
                {
                    C_Ch_Ord_No Obj = new C_Ch_Ord_No();
                    Obj.Ch_Ord_No = dtrow["Ch_Ord_No"].ToString();
                    Obj.Ch_Ord_No1 = dtrow["Ch_Ord_No"].ToString();
                    details.Add(Obj);
                }
            }
        }
        else
        {
            DataTable dtchallan = commanclass.FillChallanNoBasedStyle(Dep_id, CompCode, Style);
            if (dtchallan.Rows.Count > 0)
            {
                foreach (DataRow dtrow in dtchallan.Rows)
                {
                    C_Ch_Ord_No Obj = new C_Ch_Ord_No();
                    Obj.Ch_Ord_No = dtrow["Ch_Ord_No"].ToString();
                    Obj.Ch_Ord_No1 = dtrow["Ch_Ord_No"].ToString();
                    details.Add(Obj);
                }
            }
        }


        return details.ToArray();
    }
    public class C_Ch_Ord_No
    {
        public string Ch_Ord_No { get; set; }
        public string Ch_Ord_No1 { get; set; }
    }
    #endregion
    #region Bind JobbWiseCh_Ord_No :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Jobb_Ch_Ord_No[] JobbWiseCh_Ord_No(string Dep_id, string Style, string DDLJobbr, string Compcode)
    {
        List<Jobb_Ch_Ord_No> details = new List<Jobb_Ch_Ord_No>();
        CommanClass commanclass = new CommanClass();
        try
        {
            if (DDLJobbr != "0")
            {
                if (Style != "0")
                {
                    DataTable dt = new DataTable();
                    dt = commanclass.FillOrderNo(Style, DDLJobbr, Dep_id);
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow dtrow in dt.Rows)
                        {
                            Jobb_Ch_Ord_No Obj = new Jobb_Ch_Ord_No();
                            Obj.Ch_Ord_No = dtrow["Ch_Ord_No"].ToString();
                            Obj.Ch_Ord_No1 = dtrow["Ch_Ord_No"].ToString();
                            details.Add(Obj);
                        }
                    }
                }
                else if (Style == "0")
                {
                    DataTable dt = commanclass.GetOrderNo(Compcode, int.Parse(DDLJobbr), Dep_id);

                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow dtrow in dt.Rows)
                        {
                            Jobb_Ch_Ord_No Obj = new Jobb_Ch_Ord_No();
                            Obj.Ch_Ord_No = dtrow["Ch_Ord_No"].ToString();
                            Obj.Ch_Ord_No1 = dtrow["Ch_Ord_No"].ToString();
                            details.Add(Obj);
                        }
                    }
                }
            }
        }
        catch { }


        return details.ToArray();
    }
    public class Jobb_Ch_Ord_No
    {
        public string Ch_Ord_No { get; set; }
        public string Ch_Ord_No1 { get; set; }
    }
    #endregion
    #region Bind Grid Production
    [WebMethod]
    public static List<Dictionary<string, object>> CommProductionGrd(string comcode, string Dep_id, string txtDate, string ProcessCode, string OrderCode
        , string pr_recievecode, string Department,string StyleId)
    {

        DataTable dt = new DataTable();
        SqlParameter[] paramsToStore = new SqlParameter[10];
        paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
        paramsToStore[0].Size = 500;
        paramsToStore[0].Value = comcode;
        paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
        paramsToStore[1].Size = 100;
        paramsToStore[1].Value = txtDate;
        paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.NVarChar);
        paramsToStore[2].Size = 100;
        paramsToStore[2].Value = Department;
        paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
        paramsToStore[3].Size = 100;
        paramsToStore[3].Value = "";
        paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.VarChar);
        paramsToStore[4].Value = "0";
        paramsToStore[5] = new SqlParameter("@StyleID", SqlDbType.VarChar);
        paramsToStore[5].Value = "0";
        paramsToStore[6] = new SqlParameter("@dep_id", SqlDbType.VarChar);
        paramsToStore[6].Value = Dep_id;
        paramsToStore[7] = new SqlParameter("@process_code", SqlDbType.VarChar);
        paramsToStore[7].Value = ProcessCode;
        paramsToStore[8] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
        paramsToStore[8].Value = OrderCode;
        paramsToStore[9] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
        paramsToStore[9].Value = pr_recievecode;
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_SelecthourWiseprodPlanEntry_new", paramsToStore).Tables[0];

        DataView DtV = dt.DefaultView;
        if (StyleId != "-Select-")
        {
            DtV.RowFilter = "StyleNo like '" + StyleId.Trim() + "%' ";
        }
        dt = DtV.ToTable();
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
    #region MainBind
    public static DataTable GetData(string CompCode, string Date, string Depart, string styleId)
    {
        DataTable dtRecipie = null;
        SqlParameter[] param = new SqlParameter[4];
        param[0] = new SqlParameter("@chOrderDate", SqlDbType.VarChar);
        param[0].Value = Date;
        param[1] = new SqlParameter("@processId", SqlDbType.VarChar);
        param[1].Value = Depart;
        param[2] = new SqlParameter("@StyleId", SqlDbType.VarChar);
        param[2].Value = styleId;
        param[3] = new SqlParameter("@loginPremises", SqlDbType.VarChar);
        param[3].Value = CompCode;
        dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectOrderDetail_new", param).Tables[0];
        return dtRecipie;
    }
    public static DataTable GetDataAll(string CompCode, string Date, string Depart, string styleId)
    {

        SqlParameter[] ParamCode = new SqlParameter[1];
        ParamCode[0] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
        ParamCode[0].Value = Depart;
        DataTable dtCode = new DataTable();
        dtCode = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_getProcess", ParamCode).Tables[0];
        if (dtCode.Rows.Count > 0)
        { }
        DataTable dtRecipie = null;
        SqlParameter[] param = new SqlParameter[6];
        param[0] = new SqlParameter("@chOrderDate", SqlDbType.VarChar);
        param[0].Value = Date;
        param[1] = new SqlParameter("@processId", SqlDbType.VarChar);
        param[1].Value = Depart;
        param[2] = new SqlParameter("@StyleId", SqlDbType.VarChar);
        param[2].Value = styleId;
        param[3] = new SqlParameter("@loginPremises", SqlDbType.VarChar);
        param[3].Value = CompCode;
        param[4] = new SqlParameter("@ProcessOrderCode", SqlDbType.VarChar);
        param[4].Value = dtCode.Rows[0]["OrderAdd"].ToString();   //commanclass.GetProcessType(int.Parse(Depart));
        param[5] = new SqlParameter("@ProcesssubCode", SqlDbType.VarChar);
        param[5].Value = dtCode.Rows[0]["orderSub"].ToString();
        dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectOrderDetail_All", param).Tables[0];
        return dtRecipie;
    }
    public static DataTable BindGridCuttingTop(string comcode, string Date, string dep_id)
    {

        DataTable dt = new DataTable();
        SqlParameter[] paramsToStore = new SqlParameter[4];
        paramsToStore[0] = new SqlParameter("@Dept", SqlDbType.NVarChar);
        paramsToStore[0].Value = dep_id;
        paramsToStore[1] = new SqlParameter("@compcode", SqlDbType.VarChar);
        paramsToStore[1].Value = comcode;
        paramsToStore[2] = new SqlParameter("@style", SqlDbType.NVarChar);
        paramsToStore[2].Value = "0";
        paramsToStore[3] = new SqlParameter("@Date", SqlDbType.VarChar);
        paramsToStore[3].Value = Date;
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_CuttingTop", paramsToStore).Tables[0];
        return dt;
    }
    #endregion
    #region Bind FindJobberChaNOWise :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string FindJobberChaNOWise(string ddl_ChallanNo, string ddl_Jobber, string dep_id)
    {
        string jobber = "";
        if (ddl_ChallanNo.Trim() != "- Select -")
        {

            if (ddl_Jobber == "0")
            {
                CommanClass commanclass = new CommanClass();
                DataTable dt = commanclass.GetJobberCodeBasedOnChallan(ddl_ChallanNo, dep_id);
                if (dt.Rows.Count > 0)
                {
                    jobber = dt.Rows[0]["Id"].ToString();
                }
            }
            else
            {
                jobber = ddl_Jobber;
            }
        }
        return jobber;
    }

    #endregion
    #region Check Session
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CountSession()
    {
        string retVal = "1";


        if (Compcode == "" || Compcode == null || Dep_id == null || Dep_id == "" || DepartName == "" && DepartName == null)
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
    #region time Check

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string TimeCheck(string Dept, string Premises)
    {
        string Date = "";
        CommanClass commanclass = new CommanClass();
        DataTable dt = commanclass.GetTimeCheckOthers(Dept, Premises);
        if (dt.Rows.Count > 0)
        {
            if (dt.Rows[0]["TimeCheck_Others"].ToString().ToUpper() == "Y")
            {
                DateTime CDate = DateTime.Now.AddDays(-(int.Parse(dt.Rows[0]["AddDays"].ToString())));
                checkholiday(CDate);
            }
            else
            {
                DateTime CDate = DateTime.Now.AddDays(-(int.Parse(dt.Rows[0]["AddDays"].ToString())));
                checkholiday(CDate);
                Date = checkholiday(CDate);
            }

        }
        return Convert.ToDateTime(Date).ToString("dd-MMM-yyyy");

    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string checkholiday(DateTime CDate)
    {

        string lblholidays = "";
        CommanClass commanclass = new CommanClass();
        string holidays = string.Empty;
        holidays = commanclass.GetHoliDays(CDate.ToString("dd-MMM-yyyy"));
        if (holidays != "")
        {
            DataTable dtholi = commanclass.HoliDays(CDate.ToString("dd-MMM-yyyy"));

            if (dtholi.Rows.Count > 0)
            {

                lblholidays = dtholi.Rows[0]["Holidays"].ToString();
            }
            else
            {
                lblholidays = lblholidays + "," + dtholi.Rows[0]["Holidays"].ToString();
            }
            CDate = CDate.AddDays(-1);
            checkholiday(CDate);
        }
        return lblholidays;
    }
    #endregion
    #region BindProcessCode

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static C_BindProcess[] BindProcessCode(string Dep_id)
    {
        List<C_BindProcess> details = new List<C_BindProcess>();
        string processcode = string.Empty;
        DataTable dtpcode = new DataTable();
        SqlParameter[] param = new SqlParameter[1];
        param[0] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
        param[0].Value = Dep_id;
        dtpcode = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_getProcess", param).Tables[0];
        if (dtpcode.Rows.Count > 0)
        {
            C_BindProcess Obj = new C_BindProcess();
            processcode = dtpcode.Rows[0]["orderAdd"].ToString() + "," + dtpcode.Rows[0]["OrderSub"].ToString();
            Obj.lblprocesscode = processcode;
            Obj.lblOrdercode = dtpcode.Rows[0]["orderAdd"].ToString();
            Obj.lbl_RecCode = dtpcode.Rows[0]["OrderSub"].ToString();
            details.Add(Obj);

        }

        return details.ToArray();
    }

    public class C_BindProcess
    {
        public string lblprocesscode { get; set; }
        public string lblOrdercode { get; set; }
        public string lbl_RecCode { get; set; }
    }

    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string Holiday(string CDate)
    {

        string lblholidays = "";
        CommanClass commanclass = new CommanClass();
        string holidays = string.Empty;
        holidays = commanclass.GetHoliDays(CDate);
        if (holidays != "")
        {
            DataTable dtholi = commanclass.HoliDays(CDate);

            if (dtholi.Rows.Count > 0)
            {

                lblholidays = dtholi.Rows[0]["Holidays"].ToString();
            }
            else
            {
                lblholidays = lblholidays + "," + dtholi.Rows[0]["Holidays"].ToString();
            }
        }
        return Convert.ToDateTime(lblholidays).ToString("dd-MMM-yyyy");
    }


    #region Bind Style :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static C_CHStyle[] Ch_Style(string comcode, string Dep_id, string txtDate, string ProcessCode, string OrderCode
        , string pr_recievecode, string Department, string StyleId)
    {
        DataTable dt = new DataTable();
        SqlParameter[] paramsToStore = new SqlParameter[10];
        paramsToStore[0] = new SqlParameter("@CompCode", SqlDbType.NVarChar);
        paramsToStore[0].Size = 500;
        paramsToStore[0].Value = comcode;
        paramsToStore[1] = new SqlParameter("@DDAte", SqlDbType.NVarChar);
        paramsToStore[1].Size = 100;
        paramsToStore[1].Value = txtDate;
        paramsToStore[2] = new SqlParameter("@Dept", SqlDbType.NVarChar);
        paramsToStore[2].Size = 100;
        paramsToStore[2].Value = Department;
        paramsToStore[3] = new SqlParameter("@LineNo", SqlDbType.NVarChar);
        paramsToStore[3].Size = 100;
        paramsToStore[3].Value = "";
        paramsToStore[4] = new SqlParameter("@Hour_no", SqlDbType.VarChar);
        paramsToStore[4].Value = "0";
        paramsToStore[5] = new SqlParameter("@StyleID", SqlDbType.VarChar);
        paramsToStore[5].Value = "0";
        paramsToStore[6] = new SqlParameter("@dep_id", SqlDbType.VarChar);
        paramsToStore[6].Value = Dep_id;
        paramsToStore[7] = new SqlParameter("@process_code", SqlDbType.VarChar);
        paramsToStore[7].Value = ProcessCode;
        paramsToStore[8] = new SqlParameter("@pr_ordercode", SqlDbType.VarChar);
        paramsToStore[8].Value = OrderCode;
        paramsToStore[9] = new SqlParameter("@pr_recievecode", SqlDbType.VarChar);
        paramsToStore[9].Value = pr_recievecode;
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_SelecthourWiseprodPlanEntry_new", paramsToStore).Tables[0];

        List<C_CHStyle> details = new List<C_CHStyle>();
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                C_CHStyle Obj = new C_CHStyle();
                Obj.stylename = dtrow["StyleNo"].ToString();
                Obj.styleid = dtrow["StyleId"].ToString();
                details.Add(Obj);
            }
        }
        return details.ToArray();
    }
    public class C_CHStyle
    {
        public string stylename { get; set; }
        public string styleid { get; set; }
    }
    #endregion

    #region AddDaysCheck
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string AddDaysCheck(string Dep_ID)
    {
        string DayCheck = "";
        string str = "";
        DataTable dt = new DataTable();
        str = "select AddDays from JOBCODE where code=" + Dep_ID + "";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        return DayCheck = dt.Rows[0]["AddDays"].ToString();

    }
    #endregion
}

