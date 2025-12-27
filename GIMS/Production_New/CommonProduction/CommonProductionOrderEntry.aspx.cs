using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Production_New_CommonProduction_CommonProductionOrderEntry : System.Web.UI.Page
{

    #region Global Variable
    public static string dep_id { get; set; }
    public static string edit { get; set; }
    public static string Dept { get; set; }
    public static string Date { get; set; }
    public static string StyleID { get; set; }
    public static string Premises { get; set; }
    public static string KeyNo { get; set; }
    public static string StyleName { get; set; }
    public static string ProcessName { get; set; }
    public static string Buyer { get; set; }
    public static string Jobber { get; set; }
    public static string challanNo { get; set; }
    public static string CompCode { get; set; }
    public static string DeliveryDate { get; set; }
    public static string softUserName { get; set; }
    public static string LoginName { get; set; }
    public static string UserName { get; set; }
    public static string lbltimecheck { get; set; }
    public static string Print { get; set; }
    CommanClass commanclass = new CommanClass();
    GGWebService CompDet = new GGWebService();
    Globle gb = new Globle();

    #endregion
    #region Pageload
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            if (Request.QueryString["dep_id"] != null)
            {
                dep_id = Request.QueryString["dep_id"].ToString();
            }
            if (Request.QueryString["edit"] != null)
            {
                edit = Request.QueryString["edit"].ToString();
            }
            if (Request.QueryString["Dept"] != null)
            {
                Dept = Request.QueryString["Dept"].ToString();
            }
            if (Request.QueryString["StyleID"] != null)
            {
                StyleName = commanclass.GetStyleName(Request.QueryString["StyleID"].ToString());
            }
            if (Request.QueryString["StyleID"] != null)
            {
                StyleID = Request.QueryString["StyleID"].ToString();
            }
            if (Request.QueryString["Premises"] != null)
            {
                Premises = Request.QueryString["Premises"].ToString();
            }
            if (Request.QueryString["KeyNo"] != null)
            {
                KeyNo = Request.QueryString["keyNo"].ToString();

            }
            if (Request.QueryString["StyleName"] != null)
            {
                StyleName = Request.QueryString["StyleName"].ToString();
            }
            if (Request.QueryString["Buyer"] != null)
            {
                Buyer = commanclass.GetBuyerName(Request.QueryString["Buyer"].ToString());
            }
            if (Request.QueryString["ProcessName"] != null)
            {
                ProcessName = Request.QueryString["ProcessName"].ToString();
            }
            if (Request.QueryString["Jobber"] != null)
            {
                Jobber = Request.QueryString["Jobber"].ToString();
            }
            if (Request.QueryString["challanNo"] != null)
            {
                challanNo = Request.QueryString["challanNo"].ToString();
            }

            if (Request.QueryString["Date"] != null)
            {
                Date = Request.QueryString["Date"].ToString();
            }
            if (Request.QueryString["Print"] != null)
            {
                Print = Request.QueryString["Print"].ToString();
            }
            CompCode = Session["CookieConnection"].ToString();
            LoginName = Session["LoginName"].ToString();

            if (edit.ToUpper() != "EDIT")
            {
                DeliveryDate = commanclass.GetDeliveryDateFun(KeyNo);
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "CommonLoad('" + dep_id + "','" + edit + "','" + Dept + "','" + StyleID + "','" + Premises +
                         "','" + KeyNo + "','" + StyleName + "','" + Buyer + "','" + ProcessName + "','" + Jobber + "','" + challanNo + "','" + Date + "','" +
                         Convert.ToDateTime(DeliveryDate).ToString("dd-MMM-yyyy") + "','" + CompCode + "','" + LoginName + "','" + Print + "');", true);
        }
        softUserName = Request.UserHostAddress;
        UserName = Environment.UserName;
        lbltimecheck = DateTime.Now.ToString();
    }
    #endregion
    #region Bind Grid Production
    [WebMethod]
    public static List<Dictionary<string, object>> CommProductionGrd(string Dept, string Date, string StyleID, string Premises, string key_number)
    {

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;

        if (Dept == "2" || Dept == "27")
        {
            DataTable dtRecipie = null;
            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@chOrderDate", SqlDbType.VarChar);
            param[0].Value = Date;
            param[1] = new SqlParameter("@processId", SqlDbType.VarChar);
            param[1].Value = Dept;
            param[2] = new SqlParameter("@StyleId", SqlDbType.VarChar);
            param[2].Value = StyleID;
            param[3] = new SqlParameter("@loginPremises", SqlDbType.VarChar);
            param[3].Value = Premises;
            param[4] = new SqlParameter("@key_number", SqlDbType.VarChar);
            param[4].Value = key_number;
            dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectOrderDetail_new", param).Tables[0];
            if (dtRecipie.Rows.Count > 0)
            {
                foreach (DataRow dr in dtRecipie.Rows)
                {
                    row = new Dictionary<string, object>();
                    foreach (DataColumn col in dtRecipie.Columns)
                    {
                        row.Add(col.ColumnName, dr[col]);
                    }
                    rows.Add(row);
                }

            }
        }
        else if (Dept == "493" || Dept == "494")
        {
            DataTable dt = new DataTable();
            SqlParameter[] paramsToStore = new SqlParameter[5];
            paramsToStore[0] = new SqlParameter("@Dept", SqlDbType.NVarChar);
            paramsToStore[0].Value = Dept;
            paramsToStore[1] = new SqlParameter("@compcode", SqlDbType.VarChar);
            paramsToStore[1].Value = Premises;
            paramsToStore[2] = new SqlParameter("@style", SqlDbType.NVarChar);
            paramsToStore[2].Value = StyleID;
            paramsToStore[3] = new SqlParameter("@Date", SqlDbType.VarChar);
            paramsToStore[3].Value = Date;
            paramsToStore[4] = new SqlParameter("@keyNumber", SqlDbType.VarChar);
            paramsToStore[4].Value = key_number;
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_CuttingTop", paramsToStore).Tables[0];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    row = new Dictionary<string, object>();
                    foreach (DataColumn col in dt.Columns)
                    {
                        row.Add(col.ColumnName, dr[col]);
                    }
                    rows.Add(row);
                }
            }

        }
        else
        {
            SqlParameter[] ParamCode = new SqlParameter[1];
            ParamCode[0] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
            ParamCode[0].Value = Dept;
            DataTable dtCode = new DataTable();
            dtCode = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_getProcess", ParamCode).Tables[0];
            if (dtCode.Rows.Count > 0)
            { }
            DataTable dtRecipie = null;
            SqlParameter[] param = new SqlParameter[7];
            param[0] = new SqlParameter("@chOrderDate", SqlDbType.VarChar);
            param[0].Value = Date;
            param[1] = new SqlParameter("@processId", SqlDbType.VarChar);
            param[1].Value = Dept;
            param[2] = new SqlParameter("@StyleId", SqlDbType.VarChar);
            param[2].Value = StyleID;
            param[3] = new SqlParameter("@loginPremises", SqlDbType.VarChar);
            param[3].Value = Premises;
            param[4] = new SqlParameter("@ProcessOrderCode", SqlDbType.VarChar);
            param[4].Value = dtCode.Rows[0]["OrderAdd"].ToString();   //commanclass.GetProcessType(int.Parse(Depart));
            param[5] = new SqlParameter("@ProcesssubCode", SqlDbType.VarChar);
            param[5].Value = dtCode.Rows[0]["orderSub"].ToString();
            param[6] = new SqlParameter("@key_number", SqlDbType.VarChar);
            param[6].Value = key_number;
            dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectOrderDetail_All", param).Tables[0];
            if (dtRecipie.Rows.Count > 0)
            {
                foreach (DataRow dr in dtRecipie.Rows)
                {
                    row = new Dictionary<string, object>();
                    foreach (DataColumn col in dtRecipie.Columns)
                    {
                        row.Add(col.ColumnName, dr[col]);
                    }
                    rows.Add(row);
                }
            }

        }
        return rows;
    }
    #endregion
    #region Bind Jobber :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static C_Jobber[] BindJobber(string Dep_id)
    {
        List<C_Jobber> details = new List<C_Jobber>();
        CommanClass commanclass = new CommanClass();


        string jobType = commanclass.GetJobber(int.Parse(Dep_id));
        SqlParameter[] param = new SqlParameter[1];
        param[0] = new SqlParameter("@jobtype", SqlDbType.VarChar);
        param[0].Value = jobType;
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

        //if (dt.Rows.Count > 0)
        //{
        //    foreach (DataRow dtrow in dt.Rows)
        //    {
        //        C_Jobber Obj = new C_Jobber();
        //        Obj.NAME = dtrow["NAME"].ToString();
        //        Obj.ptyName = dtrow["ptyName"].ToString();
        //        details.Add(Obj);
        //    }
        //}


        return details.ToArray();
    }
    public class C_Jobber
    {
        public string NAME { get; set; }
        public string ptyName { get; set; }
    }
    #endregion
    #region Bind aliasname :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string aliasname(string ddlJobber, string CompCode)
    {

        string lblaliasname = "";

        if (ddlJobber != "0")
        {
            string str = string.Empty;
            str += "select top 1 Alias,NAME from Alias_Master left join PTY_MT on PTY_MT.Id=Alias_Master.Party   where CompCode='" + CompCode + "' and party='" + ddlJobber + "'  ";
            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                lblaliasname = dt.Rows[0]["Alias"].ToString();
            }
            else
            {
                lblaliasname = "0";
            }
        }
        return lblaliasname.ToString();
    }
    #endregion
    #region Bind Rate :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string Rate(string ddlJobber)
    {

        string str = "Select UnitInHouse from PTY_MT where Id = " + ddlJobber;
        string rate = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0].Rows[0][0].ToString();
        return rate;

    }

    #endregion
    #region GenerateChallanNo
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string GenerateChallanNo(string compcode, string date, string keyNo, string Dept)
    {
        string lblchallanno = "";
        string str = string.Empty;
        str = "select [dbo].[OL_Fun_Generate_Chalan_Order_NoOrder] ('" + compcode + "','" + date + "', '" + keyNo + "','" + Dept + "') ChalanNo";
        DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        if (dt.Rows.Count > 0)
            lblchallanno = dt.Rows[0]["ChalanNo"].ToString();
        return lblchallanno.ToString();
    }
    #endregion
    #region changeHeaderText
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CHeaderText[] changeHeaderText(string edp_number, string Mode)
    {
        CommanClass commanclass = new CommanClass();

        DataTable dtsize = GetSizeID(edp_number);

        string size_type = "";

        if (dtsize.Rows.Count > 0)
        {
            if (Mode.Trim().ToUpper() == "ADD MODE")
            {
                size_type = dtsize.Rows[0]["size_type"].ToString();
            }
            else
            {
                size_type = dtsize.Rows[0]["size_type"].ToString();
            }
        }

        string str = string.Empty;
        str = "select * from size_ma where id='" + size_type + "'";
        DataTable dtsize1 = new DataTable();
        dtsize1 = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        List<CHeaderText> details = new List<CHeaderText>();
        CHeaderText HeaderText = new CHeaderText();

        if (dtsize1.Rows.Count > 0)
        {

            HeaderText.S1 = dtsize1.Rows[0]["S1"].ToString();
            HeaderText.S2 = dtsize1.Rows[0]["S2"].ToString();
            HeaderText.S3 = dtsize1.Rows[0]["S3"].ToString();
            HeaderText.S4 = dtsize1.Rows[0]["S4"].ToString();
            HeaderText.S5 = dtsize1.Rows[0]["S5"].ToString();
            HeaderText.S6 = dtsize1.Rows[0]["S6"].ToString();
            HeaderText.S7 = dtsize1.Rows[0]["S7"].ToString();
            HeaderText.S8 = dtsize1.Rows[0]["S8"].ToString();
            HeaderText.S9 = dtsize1.Rows[0]["S9"].ToString();
            HeaderText.S10 = dtsize1.Rows[0]["S10"].ToString();
            HeaderText.S11 = dtsize1.Rows[0]["S11"].ToString();
            HeaderText.S12 = dtsize1.Rows[0]["S12"].ToString();
            HeaderText.S13 = dtsize1.Rows[0]["S13"].ToString();
            HeaderText.S14 = dtsize1.Rows[0]["S14"].ToString();
            HeaderText.S15 = dtsize1.Rows[0]["S15"].ToString();
            details.Add(HeaderText);

        }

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
    }

    public static DataTable GetSizeID(string Edp_Number)
    {
        CommanClass commanclass = new CommanClass();
        DataTable dt = commanclass.GetSizeId(Edp_Number);
        return dt;
    }

    #endregion
    #region Editi Mode
    #region Bind C_Ch_Ord_No :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static C_Ch_Ord_No[] Ch_Ord_No(string Compcode, string DDlJobber, string Dept)
    {
        List<C_Ch_Ord_No> details = new List<C_Ch_Ord_No>();
        CommanClass commanclass = new CommanClass();

        DataTable dt = commanclass.GetOrderNo(Compcode, int.Parse(DDlJobber), Dept);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                C_Ch_Ord_No Obj = new C_Ch_Ord_No();
                Obj.Ch_Ord_No = dtrow["Ch_Ord_No"].ToString();
                details.Add(Obj);
            }
        }
        return details.ToArray();
    }
    public class C_Ch_Ord_No
    {
        public string Ch_Ord_No { get; set; }
    }
    #endregion
    #region Bind Grid CommProductionGrdEdit
    [WebMethod]
    public static List<Dictionary<string, object>> CommProductionGrdEdit(string Dept, string lblordername, string Date, string ddl_OrderNo)
    {

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;

        SqlParameter[] ParamCode = new SqlParameter[1];
        ParamCode[0] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
        ParamCode[0].Value = Dept;
        DataTable dtCode = new DataTable();
        dtCode = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_getProcess", ParamCode).Tables[0];
        if (dtCode.Rows.Count > 0)
        { }
        if (lblordername.Trim().ToUpper() == "CUTTING ORDER" || lblordername.Trim().ToUpper() == "CUTTING LINNING ORDER")
        {
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
            param[0].Value = ddl_OrderNo;
            param[1] = new SqlParameter("@processId", SqlDbType.VarChar);
            param[1].Value = Dept;
            param[2] = new SqlParameter("@ProcessOrderCode", SqlDbType.VarChar);
            param[2].Value = dtCode.Rows[0]["OrderAdd"].ToString();   //commanclass.GetProcessType(int.Parse(Depart));
            param[3] = new SqlParameter("@ProcesssubCode", SqlDbType.VarChar);
            param[3].Value = dtCode.Rows[0]["orderSub"].ToString();
            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectUpdateOrder", param).Tables[0];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    row = new Dictionary<string, object>();
                    foreach (DataColumn col in dt.Columns)
                    {
                        row.Add(col.ColumnName, dr[col]);
                    }
                    rows.Add(row);
                }
            }
        }
        else if (lblordername.Trim().ToUpper() == "CUTTING ORDER (TOP)" || lblordername.Trim().ToUpper() == "CUTTING ORDER (SIZE SET)")
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
            param[0].Value = ddl_OrderNo;
            param[1] = new SqlParameter("@Dept", SqlDbType.VarChar);
            param[1].Value = Dept;
            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_GetCuttingTop", param).Tables[0];

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    row = new Dictionary<string, object>();
                    foreach (DataColumn col in dt.Columns)
                    {
                        row.Add(col.ColumnName, dr[col]);
                    }
                    rows.Add(row);
                }
            }
        }
        else
        {
            if (ddl_OrderNo != "- Select -")
            {
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
                param[0].Value = ddl_OrderNo;
                param[1] = new SqlParameter("@processId", SqlDbType.VarChar);
                param[1].Value = Dept;
                param[2] = new SqlParameter("@ProcessOrderCode", SqlDbType.VarChar);
                param[2].Value = dtCode.Rows[0]["OrderAdd"].ToString();
                param[3] = new SqlParameter("@ProcesssubCode", SqlDbType.VarChar);
                param[3].Value = dtCode.Rows[0]["orderSub"].ToString();
                DataTable dt = new DataTable();
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectUpdateOrder", param).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        row = new Dictionary<string, object>();
                        foreach (DataColumn col in dt.Columns)
                        {
                            row.Add(col.ColumnName, dr[col]);
                        }
                        rows.Add(row);
                    }
                }
            }
        }
        return rows;
    }
    #endregion
    #region Bind Alleditfield
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static C_Alleditfield[] Alleditfield(string Dept, string lblordername, string Date, string ddl_OrderNo)
    {
        CommanClass commanclass = new CommanClass();

        List<C_Alleditfield> details = new List<C_Alleditfield>();

        SqlParameter[] ParamCode = new SqlParameter[1];
        ParamCode[0] = new SqlParameter("@ProcessCode", SqlDbType.VarChar);
        ParamCode[0].Value = Dept;
        DataTable dtCode = new DataTable();
        dtCode = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_getProcess", ParamCode).Tables[0];
        if (dtCode.Rows.Count > 0)
        { }
        if (lblordername.Trim().ToUpper() == "CUTTING ORDER" || lblordername.Trim().ToUpper() == "CUTTING LINNING ORDER")
        {
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
            param[0].Value = ddl_OrderNo;
            param[1] = new SqlParameter("@processId", SqlDbType.VarChar);
            param[1].Value = Dept;
            param[2] = new SqlParameter("@ProcessOrderCode", SqlDbType.VarChar);
            param[2].Value = dtCode.Rows[0]["OrderAdd"].ToString();   //commanclass.GetProcessType(int.Parse(Depart));
            param[3] = new SqlParameter("@ProcesssubCode", SqlDbType.VarChar);
            param[3].Value = dtCode.Rows[0]["orderSub"].ToString();
            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectUpdateOrder", param).Tables[0];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dtrow in dt.Rows)
                {
                    C_Alleditfield Obj = new C_Alleditfield();

                    Obj.Buyer = dt.Rows[0]["BuyerName"].ToString();
                    Obj.KeyNo = dt.Rows[0]["KeyNo"].ToString();
                    Obj.Style = dt.Rows[0]["StyleNo"].ToString();
                    Obj.Date = dt.Rows[0]["Ch_Ord_Dt"].ToString();
                    Obj.remark = dt.Rows[0]["remark"].ToString();
                    Obj.DeliveryDate = Convert.ToDateTime(commanclass.GetDeliveryDateFun(dt.Rows[0]["KeyNo"].ToString())).ToString("dd-MMM-yyyy");
                    details.Add(Obj);

                }
            }
        }
        else if (lblordername.Trim().ToUpper() == "CUTTING ORDER (TOP)" || lblordername.Trim().ToUpper() == "CUTTING ORDER (SIZE SET)")
        {
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
            param[0].Value = ddl_OrderNo;
            param[1] = new SqlParameter("@Dept", SqlDbType.VarChar);
            param[1].Value = Dept;
            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_GetCuttingTop", param).Tables[0];

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dtrow in dt.Rows)
                {
                    C_Alleditfield Obj = new C_Alleditfield();

                    Obj.Buyer = dt.Rows[0]["BuyerName"].ToString();
                    Obj.KeyNo = dt.Rows[0]["KeyNo"].ToString();
                    Obj.Style = dt.Rows[0]["StyleNo"].ToString();
                    Obj.Date = dt.Rows[0]["Ch_Ord_Dt"].ToString();                 
                    Obj.remark = dt.Rows[0]["remark"].ToString();
                    Obj.DeliveryDate = Convert.ToDateTime(commanclass.GetDeliveryDateFun(dt.Rows[0]["KeyNo"].ToString())).ToString("dd-MMM-yyyy");
                    details.Add(Obj);

                }
            }
        }
        else
        {
            if (ddl_OrderNo != "- Select -")
            {
                SqlParameter[] param = new SqlParameter[4];
                param[0] = new SqlParameter("@ChallanNo", SqlDbType.VarChar);
                param[0].Value = ddl_OrderNo;
                param[1] = new SqlParameter("@processId", SqlDbType.VarChar);
                param[1].Value = Dept;
                param[2] = new SqlParameter("@ProcessOrderCode", SqlDbType.VarChar);
                param[2].Value = dtCode.Rows[0]["OrderAdd"].ToString();
                param[3] = new SqlParameter("@ProcesssubCode", SqlDbType.VarChar);
                param[3].Value = dtCode.Rows[0]["orderSub"].ToString();
                DataTable dt = new DataTable();
                dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectUpdateOrder", param).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dtrow in dt.Rows)
                    {
                        C_Alleditfield Obj = new C_Alleditfield();

                        Obj.Buyer = dt.Rows[0]["BuyerName"].ToString();
                        Obj.KeyNo = dt.Rows[0]["KeyNo"].ToString();
                        Obj.Style = dt.Rows[0]["StyleNo"].ToString();
                        Obj.Date = dt.Rows[0]["Ch_Ord_Dt"].ToString();
                        Obj.remark = dt.Rows[0]["remark"].ToString();
                        Obj.DeliveryDate = Convert.ToDateTime(commanclass.GetDeliveryDateFun(dt.Rows[0]["KeyNo"].ToString())).ToString("dd-MMM-yyyy");
                        details.Add(Obj);

                    }
                }
            }
        }
        return details.ToArray();
    }
    public class C_Alleditfield
    {

        public string Buyer { get; set; }
        public string KeyNo { get; set; }
        public string Date { get; set; }
        public string remark { get; set; }
        public string DeliveryDate { get; set; }
        public string Style { get; set; }

    }
    #endregion
    #endregion
    #region Save
    [WebMethod]
    //[ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static int InsertData(GridJdata[] GridJdata, string lblMode, string lblchallanno, string RPremises, string lblkeyNo, string RDept, string RDate, string lbl_StyleID
        , string lbl_ColorID, string lbl_PrintID, string LoginName, string Rdep_id, string lbledpnumber, string ddlJobber, string txtremark, string DDLWorkType, string DDLCostType,
        string TxtCost, string lblProcessName, string ddl_OrderNo)
    {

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


        if (lblMode.Trim().ToUpper() == "ADD MODE")
        {
            try
            {

                try
                {
                    string StrCheck = "Select * from Production where Ch_Ord_No='" + lblchallanno + "' ";
                    DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        GenerateChallanNo(RPremises, RDate, lblkeyNo, RDept);
                    }
                    if (lblchallanno != "")
                    {
                        foreach (GridJdata row in GridJdata.ToList())
                        {

                            SqlParameter[] paramsToStore = new SqlParameter[34];
                            paramsToStore[0] = new SqlParameter("@Style", SqlDbType.NVarChar);
                            paramsToStore[0].Size = 200;
                            paramsToStore[0].Value = row.StyelID;
                            paramsToStore[1] = new SqlParameter("@ColorID", SqlDbType.Int);
                            paramsToStore[1].Value = int.Parse(row.ColorID == "" ? "0" : row.ColorID);

                            paramsToStore[2] = new SqlParameter("@PrintID", SqlDbType.Int);
                            paramsToStore[2].Value = int.Parse(row.PrintID == "" ? "0" : row.PrintID);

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
                            paramsToStore[18].Value = RDate;

                            paramsToStore[19] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                            paramsToStore[19].Size = 50;
                            paramsToStore[19].Value = RPremises;

                            paramsToStore[20] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                            paramsToStore[20].Size = 50;
                            paramsToStore[20].Value = LoginName;

                            paramsToStore[21] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                            paramsToStore[21].Size = 50;
                            paramsToStore[21].Value = softUserName;

                            paramsToStore[22] = new SqlParameter("@dep_id", SqlDbType.Int);
                            paramsToStore[22].Size = 50;
                            paramsToStore[22].Value = int.Parse(Rdep_id);

                            paramsToStore[23] = new SqlParameter("@KEyNo", SqlDbType.NVarChar);
                            paramsToStore[23].Value = lblkeyNo;

                            paramsToStore[24] = new SqlParameter("@EdpNo", SqlDbType.NVarChar);
                            paramsToStore[24].Value = row.EdpNO;

                            paramsToStore[25] = new SqlParameter("@party", SqlDbType.Int);
                            paramsToStore[25].Value = ddlJobber;
                            paramsToStore[26] = new SqlParameter("@NewOrderNo", SqlDbType.VarChar);
                            paramsToStore[26].Value = lblchallanno;
                            paramsToStore[27] = new SqlParameter("@mode", SqlDbType.VarChar);
                            paramsToStore[27].Value = "1";

                            paramsToStore[28] = new SqlParameter("@embType", SqlDbType.VarChar);
                            if (Rdep_id == "159" || Rdep_id == "160")
                            {
                                paramsToStore[28].Value = "0";//drpCodes.SelectedValue;
                            }
                            else
                            {
                                paramsToStore[28].Value = "";
                            }

                            paramsToStore[29] = new SqlParameter("@remark", SqlDbType.VarChar);
                            paramsToStore[29].Value = txtremark;

                            paramsToStore[30] = new SqlParameter("@WorkType", SqlDbType.VarChar);
                            paramsToStore[30].Value = DDLWorkType;
                            paramsToStore[31] = new SqlParameter("@CostType", SqlDbType.VarChar);
                            paramsToStore[31].Value = DDLCostType;
                            paramsToStore[32] = new SqlParameter("@Cost", SqlDbType.VarChar);
                            paramsToStore[32].Value = TxtCost;

                            paramsToStore[33] = new SqlParameter("@FromParty", SqlDbType.VarChar);
                            paramsToStore[33].Value = "";//ddlFromParty.SelectedValue;

                            ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertProdOrder", paramsToStore);

                        }
                    }

                }
                catch { }  //End Production Entry
                try
                {
                    CommanClass commanclass = new CommanClass();
                    DataTable dtchallan = commanclass.GetChallanDetail(lblchallanno);  //Mat Type-Fabric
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
                        param[4].Value = lblProcessName;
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
                catch { }
                try
                {
                    CommanClass commanclass = new CommanClass();
                    DataTable dtchallan = commanclass.GetChallanDetail(lblchallanno);  //Mat Type-Accessory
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
                        param[4].Value = lblProcessName;
                        param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                        param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                        param[6] = new SqlParameter("@vender", SqlDbType.Int);
                        param[6].Value = dtchallan.Rows[0]["party"].ToString();
                        param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                        param[7].Value = 1;
                        param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                        param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();

                        int ret2 = 0;
                        ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueAcc", param);
                        ret += ret + ret2;
                    }
                }
                catch { }

                if (ret != 0)
                {
                    return ret;
                }
                else
                {
                    return ret;

                }
            }
            //main Catch -ends
            catch { }
        }  //Add Mode Complete.
        //********************Edit Mode Start
        else
        {
            try
            {
                foreach (GridJdata row in GridJdata.ToList())
                {


                    SqlParameter[] paramsToStore = new SqlParameter[34];

                    paramsToStore[0] = new SqlParameter("@Style", SqlDbType.NVarChar);
                    paramsToStore[0].Size = 200;
                    paramsToStore[0].Value = row.StyelID;
                    paramsToStore[1] = new SqlParameter("@ColorID", SqlDbType.Int);
                    paramsToStore[1].Value = int.Parse(row.ColorID == "" ? "0" : row.ColorID);

                    paramsToStore[2] = new SqlParameter("@PrintID", SqlDbType.Int);
                    paramsToStore[2].Value = int.Parse(row.PrintID == "" ? "0" : row.PrintID);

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
                    paramsToStore[18].Value = RDate;

                    paramsToStore[19] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                    paramsToStore[19].Size = 50;
                    paramsToStore[19].Value = RPremises;


                    paramsToStore[20] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                    paramsToStore[20].Size = 50;
                    paramsToStore[20].Value = LoginName;

                    paramsToStore[21] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                    paramsToStore[21].Size = 50;
                    paramsToStore[21].Value = softUserName;

                    paramsToStore[22] = new SqlParameter("@dep_id", SqlDbType.Int);
                    paramsToStore[22].Size = 50;
                    paramsToStore[22].Value = int.Parse(RDept);

                    paramsToStore[23] = new SqlParameter("@KEyNo", SqlDbType.NVarChar);
                    paramsToStore[23].Value = lblkeyNo;

                    paramsToStore[24] = new SqlParameter("@EdpNo", SqlDbType.NVarChar);
                    paramsToStore[24].Value = row.EdpNO;


                    paramsToStore[25] = new SqlParameter("@party", SqlDbType.Int);
                    paramsToStore[25].Value = ddlJobber;

                    paramsToStore[26] = new SqlParameter("@NewOrderNo", SqlDbType.VarChar);
                    paramsToStore[26].Value = ddl_OrderNo;

                    paramsToStore[27] = new SqlParameter("@mode", SqlDbType.VarChar);
                    paramsToStore[27].Value = "2";
                    paramsToStore[28] = new SqlParameter("@embType", SqlDbType.VarChar);
                    if (Rdep_id == "159" || Rdep_id == "160")
                    {
                        paramsToStore[28].Value = "0";//drpCodes.SelectedValue;
                    }
                    else
                    {
                        paramsToStore[28].Value = "";
                    }


                    paramsToStore[29] = new SqlParameter("@remark", SqlDbType.VarChar);
                    paramsToStore[29].Value = txtremark;

                    paramsToStore[30] = new SqlParameter("@WorkType", SqlDbType.VarChar);
                    paramsToStore[30].Value = DDLWorkType;
                    paramsToStore[31] = new SqlParameter("@CostType", SqlDbType.VarChar);
                    paramsToStore[31].Value = DDLCostType;
                    paramsToStore[32] = new SqlParameter("@Cost", SqlDbType.VarChar);
                    paramsToStore[32].Value = TxtCost;

                    paramsToStore[33] = new SqlParameter("@FromParty", SqlDbType.VarChar);
                    paramsToStore[33].Value = "";//ddlFromParty.SelectedValue;

                    int ret2 = 0;
                    ret2 = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertProdOrder", paramsToStore);
                    ret = ret + ret2;
                }
            }
            catch { }
            //Production Entry Edit Mode Complete
            try
            {
                CommanClass commanclass = new CommanClass();
                DataTable dtchallan = commanclass.GetChallanDetail(ddl_OrderNo);  //Mat Type-Fabric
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
                    param[4].Value = lblProcessName;
                    param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                    param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                    param[6] = new SqlParameter("@vender", SqlDbType.Int);
                    param[6].Value = dtchallan.Rows[0]["party"].ToString();
                    param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                    param[7].Value = 2;
                    param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                    param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();

                    int ret2 = 0;
                    ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueFab", param);
                    ret += ret + ret2;
                }
            }
            catch { }
            try
            {
                CommanClass commanclass = new CommanClass();
                DataTable dtchallan = commanclass.GetChallanDetail(ddl_OrderNo);  //Mat Type-Accessory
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
                    param[4].Value = lblProcessName;
                    param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                    param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                    param[6] = new SqlParameter("@vender", SqlDbType.Int);
                    param[6].Value = dtchallan.Rows[0]["party"].ToString();
                    param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                    param[7].Value = 2;
                    param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                    param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();

                    int ret2 = 0;
                    ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueAcc", param);
                    ret += ret + ret2;
                }
            }
            catch { }

            if (ret != 0)
            {
                return ret;
                // ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "alert('Data Submitted Successfully.');", true);
                // SaveFlag("1");
            }
            else
            {
                return ret;
                // SaveFlag("0");
            }
        }
        return ret;
    }

    public class GridJdata
    {
        //  public string colorName { get; set; }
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
    #region ExtraPrecentageCheck
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string dtextraPer(string Keyno)
    {


        DataTable dtextraPer = new DataTable();
        CommanClass commanclass = new CommanClass();
        dtextraPer = commanclass.GetExtaPer(Keyno);

        return dtextraPer.Rows[0]["EXTRA_PER"].ToString();

    }
    #endregion
    #region Check Session
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CountSession()
    {
        string retVal = "1";


        if (CompCode == "" || CompCode == null || LoginName == null || LoginName == "" || softUserName == "" && softUserName == null)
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
    #region Bind Grid grd_ProductionAvg
    [WebMethod]
    public static List<Dictionary<string, object>> grdCommProductionAvg(string key_number, string EDP_Number, string Dept)
    {

        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;

        SqlParameter[] param = new SqlParameter[3];
        param[0] = new SqlParameter("@Key_Number", SqlDbType.VarChar);
        param[0].Value = key_number;
        param[1] = new SqlParameter("@EDPNumber", SqlDbType.VarChar);
        param[1].Value = EDP_Number;
        param[2] = new SqlParameter("@DepartId", SqlDbType.VarChar);
        param[2].Value = "2";
        DataTable dt = new DataTable();
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "Sp_Cutting_Bom_Show_PP", param).Tables[0];
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dr in dt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
        }
        else
        {

            DataTable dtt = new DataTable();
            foreach (DataRow dr in dtt.Rows)
            {
                row = new Dictionary<string, object>();
                foreach (DataColumn col in dtt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
        }
        return rows;
    }
    #endregion
    #region SaveFinalSave
    [WebMethod]
    public static int FinalSave(GridJdata[] GridJdata, string lblMode, string lblchallanno, string RPremises, string lblkeyNo, string RDept, string RDate, string lbl_StyleID
        , string lbl_ColorID, string lbl_PrintID, string LoginName, string Rdep_id, string lbledpnumber, string ddlJobber, string txtremark, string DDLWorkType, string DDLCostType,
        string TxtCost, string lblProcessName, string ddl_OrderNo)
    {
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

        if (lblMode.Trim().ToUpper() == "ADD MODE")
        {
            if (dep_id == "2")
            {
                DataTable dtStyleCheck = GetData(RPremises, RDate, dep_id, lbl_StyleID, lblkeyNo);
                if (dtStyleCheck.Rows.Count >= 0)
                {
                    try
                    {
                        string StrCheck = string.Empty;
                        DataTable dt = new DataTable();

                        StrCheck = "Select * from Production where Ch_Ord_No='" + lblchallanno + "' ";
                        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];
                        if (dt.Rows.Count > 0)
                        {
                            GenerateChallanNo(RPremises, RDate, lblkeyNo, RDept);
                        }

                        DataTable dtC = new DataTable();
                        string str = "Select * from Production where KeyNo = '" + lblkeyNo + "' and PoProcessType = 2 ";
                        dtC = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

                        if (int.Parse(dep_id) == 2 && dtC.Rows.Count == 0)
                        {
                            str = "Update OrderWise Set Act_Complete_Date = '" + RDate + "',STATUS =  'Complete' where  ACT_NAME  = 480 and Key_No = '" + lblkeyNo + "'";
                            SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                        }

                        foreach (GridJdata row in GridJdata.ToList())
                        {

                            SqlParameter[] paramsToStore = new SqlParameter[34];
                            paramsToStore[0] = new SqlParameter("@Style", SqlDbType.NVarChar);
                            paramsToStore[0].Size = 200;
                            paramsToStore[0].Value = row.StyelID;
                            paramsToStore[1] = new SqlParameter("@ColorID", SqlDbType.Int);
                            paramsToStore[1].Value = int.Parse(row.ColorID == "" ? "0" : row.ColorID);

                            paramsToStore[2] = new SqlParameter("@PrintID", SqlDbType.Int);
                            paramsToStore[2].Value = int.Parse(row.PrintID == "" ? "0" : row.PrintID);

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
                            paramsToStore[18].Value = RDate;

                            paramsToStore[19] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                            paramsToStore[19].Size = 50;
                            paramsToStore[19].Value = RPremises;


                            paramsToStore[20] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                            paramsToStore[20].Size = 50;
                            paramsToStore[20].Value = LoginName;

                            paramsToStore[21] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                            paramsToStore[21].Size = 50;
                            paramsToStore[21].Value = softUserName;

                            paramsToStore[22] = new SqlParameter("@dep_id", SqlDbType.Int);
                            paramsToStore[22].Size = 50;
                            paramsToStore[22].Value = int.Parse(Rdep_id);

                            paramsToStore[23] = new SqlParameter("@KEyNo", SqlDbType.NVarChar);
                            paramsToStore[23].Value = lblkeyNo;

                            paramsToStore[24] = new SqlParameter("@EdpNo", SqlDbType.NVarChar);
                            paramsToStore[24].Value = row.EdpNO;


                            paramsToStore[25] = new SqlParameter("@party", SqlDbType.Int);
                            paramsToStore[25].Value = ddlJobber;

                            paramsToStore[26] = new SqlParameter("@NewOrderNo", SqlDbType.VarChar);
                            paramsToStore[26].Value = lblchallanno;

                            paramsToStore[27] = new SqlParameter("@mode", SqlDbType.VarChar);
                            paramsToStore[27].Value = "1";

                            paramsToStore[28] = new SqlParameter("@embType", SqlDbType.VarChar);
                            paramsToStore[28].Value = "";

                            paramsToStore[29] = new SqlParameter("@remark", SqlDbType.VarChar);
                            paramsToStore[29].Value = txtremark;
                            paramsToStore[30] = new SqlParameter("@WorkType", SqlDbType.VarChar);
                            paramsToStore[30].Value = DDLWorkType;
                            paramsToStore[31] = new SqlParameter("@CostType", SqlDbType.VarChar);
                            paramsToStore[31].Value = DDLCostType;
                            paramsToStore[32] = new SqlParameter("@Cost", SqlDbType.VarChar);
                            paramsToStore[32].Value = TxtCost;

                            if (int.Parse(Rdep_id) == 2)
                            {
                                paramsToStore[33] = new SqlParameter("@OrderType", SqlDbType.Int);
                                paramsToStore[33].Value = 1;//RdBulk.Checked == true ? 0 : 1;
                            }
                            else
                            {
                                paramsToStore[33] = new SqlParameter("@OrderType", SqlDbType.Int);
                                paramsToStore[33].Value = 3;
                            }

                            ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertProdOrder", paramsToStore);
                        }
                    }
                    catch { }  //End Production Entry
                    try
                    {
                        CommanClass commanclass = new CommanClass();
                        DataTable dtchallan = commanclass.GetChallanDetail(lblchallanno);  //Mat Type-Fabric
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
                            param[4].Value = lblProcessName;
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
                        CommanClass commanclass = new CommanClass();
                        DataTable dtchallan = commanclass.GetChallanDetail(lblchallanno);  //Mat Type-Accessory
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
                            param[4].Value = lblProcessName;
                            param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                            param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                            param[6] = new SqlParameter("@vender", SqlDbType.Int);
                            param[6].Value = dtchallan.Rows[0]["party"].ToString();
                            param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                            param[7].Value = 1;
                            param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                            param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();

                            int ret2 = 0;
                            ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueAcc", param);
                            ret += ret + ret2;
                        }
                    }
                    catch { }

                    if (ret != 0)
                    {
                        return ret;
                        if (lbltimecheck != "")
                        {
                            UpdatePPAfterChallan(lblchallanno, lblkeyNo);
                        }
                    }
                    else
                    {
                        return ret;

                    }
                }   // main  dtstylexeits End
                else
                {
                    //  SaveFlag("0");
                    //  return;
                }
            }  //For Cutting Top /Cutting Size Set
            else if (Rdep_id == "493" || Rdep_id == "494")
            {
                string StrCheck = "Select * from Production where Ch_Ord_No='" + lblchallanno + "' ";
                DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, StrCheck).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    GenerateChallanNo(RPremises, RDate, lblkeyNo, RDept);
                }
                foreach (GridJdata row in GridJdata.ToList())
                {
                    SqlParameter[] paramsToStore = new SqlParameter[33];
                    paramsToStore[0] = new SqlParameter("@Style", SqlDbType.NVarChar);
                    paramsToStore[0].Size = 200;
                    paramsToStore[0].Value = row.StyelID;

                    paramsToStore[1] = new SqlParameter("@ColorID", SqlDbType.Int);
                    paramsToStore[1].Value = int.Parse(row.ColorID == "" ? "0" : row.ColorID);

                    paramsToStore[2] = new SqlParameter("@PrintID", SqlDbType.Int);
                    paramsToStore[2].Value = int.Parse(row.PrintID == "" ? "0" : row.PrintID);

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
                    paramsToStore[18].Value = RDate;

                    paramsToStore[19] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                    paramsToStore[19].Size = 50;
                    paramsToStore[19].Value = RPremises;


                    paramsToStore[20] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                    paramsToStore[20].Size = 50;
                    paramsToStore[20].Value = LoginName;

                    paramsToStore[21] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                    paramsToStore[21].Size = 50;
                    paramsToStore[21].Value = softUserName;

                    paramsToStore[22] = new SqlParameter("@dep_id", SqlDbType.Int);
                    paramsToStore[22].Value = int.Parse(Rdep_id);

                    paramsToStore[23] = new SqlParameter("@KEyNo", SqlDbType.NVarChar);
                    paramsToStore[23].Value = lblkeyNo;


                    paramsToStore[24] = new SqlParameter("@EdpNo", SqlDbType.NVarChar);
                    paramsToStore[24].Value = row.EdpNO;

                    paramsToStore[25] = new SqlParameter("@party", SqlDbType.Int);
                    paramsToStore[25].Value = ddlJobber;
                    paramsToStore[26] = new SqlParameter("@NewOrderNo", SqlDbType.VarChar);
                    paramsToStore[26].Value = lblchallanno;
                    paramsToStore[27] = new SqlParameter("@mode", SqlDbType.VarChar);
                    paramsToStore[27].Value = "1";

                    paramsToStore[28] = new SqlParameter("@embType", SqlDbType.VarChar);
                    paramsToStore[28].Value = "";

                    paramsToStore[29] = new SqlParameter("@remark", SqlDbType.VarChar);
                    paramsToStore[29].Value = txtremark;

                    paramsToStore[30] = new SqlParameter("@WorkType", SqlDbType.VarChar);
                    paramsToStore[30].Value = DDLWorkType;

                    paramsToStore[31] = new SqlParameter("@CostType", SqlDbType.VarChar);
                    paramsToStore[31].Value = DDLCostType;

                    paramsToStore[32] = new SqlParameter("@Cost", SqlDbType.VarChar);
                    paramsToStore[32].Value = TxtCost;

                    ret += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertProdOrder", paramsToStore);

                    //Style Entry
                }
                //End Production Entry
                try
                {
                    CommanClass commanclass = new CommanClass();
                    DataTable dtchallan = commanclass.GetChallanDetail(lblchallanno);  //Mat Type-Fabric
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
                        param[4].Value = lblProcessName;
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
                    CommanClass commanclass = new CommanClass();
                    DataTable dtchallan = commanclass.GetChallanDetail(lblchallanno);  //Mat Type-Accessory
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
                        param[4].Value = lblProcessName;
                        param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                        param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();

                        param[6] = new SqlParameter("@vender", SqlDbType.Int);
                        param[6].Value = dtchallan.Rows[0]["party"].ToString();

                        param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                        param[7].Value = 1;

                        param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                        param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();
                        int ret2 = 0;

                        ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueAcc", param);
                        ret += ret + ret2;
                    }
                }
                catch { }

                if (ret != 0)
                {
                    return ret;
                    CommanClass commanclass = new CommanClass();
                    if (lbltimecheck != "")
                        ret = commanclass.Update_StyleAvgLog(lbltimecheck, lblchallanno);
                    UpdatePPAfterChallan(lblchallanno, lblkeyNo);
                }
                else
                {
                    return ret;
                }
            }
        }
        //Add Mode Complete.
        //********************Edit Mode Start
        else
        {
            try
            {
                string EDPNo = string.Empty;
                foreach (GridJdata row in GridJdata.ToList())
                {
                    EDPNo = row.EdpNO;

                    SqlParameter[] paramsToStore = new SqlParameter[34];

                    paramsToStore[0] = new SqlParameter("@Style", SqlDbType.NVarChar);
                    paramsToStore[0].Size = 200;
                    paramsToStore[0].Value = row.StyelID;
                    paramsToStore[1] = new SqlParameter("@ColorID", SqlDbType.Int);
                    paramsToStore[1].Value = int.Parse(row.ColorID == "" ? "0" : row.ColorID);

                    paramsToStore[2] = new SqlParameter("@PrintID", SqlDbType.Int);
                    paramsToStore[2].Value = int.Parse(row.PrintID == "" ? "0" : row.PrintID);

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
                    paramsToStore[18].Value = RDate;

                    paramsToStore[19] = new SqlParameter("@Compcode", SqlDbType.NVarChar);
                    paramsToStore[19].Size = 50;
                    paramsToStore[19].Value = RPremises;

                    paramsToStore[20] = new SqlParameter("@UserName", SqlDbType.NVarChar);
                    paramsToStore[20].Size = 50;
                    paramsToStore[20].Value = LoginName;

                    paramsToStore[21] = new SqlParameter("@ComputerName", SqlDbType.NVarChar);
                    paramsToStore[21].Size = 50;
                    paramsToStore[21].Value = softUserName;


                    paramsToStore[22] = new SqlParameter("@dep_id", SqlDbType.Int);
                    paramsToStore[22].Size = 50;
                    paramsToStore[22].Value = int.Parse(RDept);

                    paramsToStore[23] = new SqlParameter("@KEyNo", SqlDbType.NVarChar);
                    paramsToStore[23].Value = lblkeyNo;

                    paramsToStore[24] = new SqlParameter("@EdpNo", SqlDbType.NVarChar);
                    paramsToStore[24].Value = row.EdpNO;


                    paramsToStore[25] = new SqlParameter("@party", SqlDbType.Int);
                    paramsToStore[25].Value = ddlJobber;

                    paramsToStore[26] = new SqlParameter("@NewOrderNo", SqlDbType.VarChar);
                    paramsToStore[26].Value = ddl_OrderNo;

                    paramsToStore[27] = new SqlParameter("@mode", SqlDbType.VarChar);
                    paramsToStore[27].Value = "2";

                    paramsToStore[28] = new SqlParameter("@embType", SqlDbType.VarChar);
                    if (RDept == "159" || RDept == "160")
                    {
                        paramsToStore[28].Value = "";
                    }
                    else
                    {
                        paramsToStore[28].Value = "";
                    }

                    paramsToStore[29] = new SqlParameter("@remark", SqlDbType.VarChar);
                    paramsToStore[29].Value = ((txtremark == "") ? "" : txtremark);

                    paramsToStore[30] = new SqlParameter("@WorkType", SqlDbType.VarChar);
                    paramsToStore[30].Value = ((DDLWorkType == "") ? "" : DDLWorkType);

                    paramsToStore[31] = new SqlParameter("@CostType", SqlDbType.VarChar);
                    paramsToStore[31].Value = ((DDLCostType == "") ? "" : DDLCostType);

                    paramsToStore[32] = new SqlParameter("@Cost", SqlDbType.VarChar);
                    paramsToStore[32].Value = ((TxtCost == "") ? "" : TxtCost);

                    paramsToStore[33] = new SqlParameter("@FromParty", SqlDbType.VarChar);
                    paramsToStore[33].Value = ddlJobber;

                    int ret2 = 0;
                    ret2 = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_InsertProdOrder", paramsToStore);
                    ret = ret + ret2;

                }
                string str = "Delete from Production where Ch_Ord_No = '" + ddl_OrderNo + "' and EDPNo not in (Select Item from dbo.Split('" + EDPNo + "',','))";
                SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str);
                //Production Entry Edit Mode Complete
                try
                {
                    CommanClass commanclass = new CommanClass();
                    DataTable dtchallan = commanclass.GetChallanDetail(ddl_OrderNo);  //Mat Type-Fabric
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
                        param[4].Value = lblProcessName;
                        param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                        param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                        param[6] = new SqlParameter("@vender", SqlDbType.Int);
                        param[6].Value = dtchallan.Rows[0]["party"].ToString();
                        param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                        param[7].Value = 2;
                        param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                        param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();

                        int ret2 = 0;
                        ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueFab", param);
                        ret += ret + ret2;
                    }
                }
                catch { }
                try
                {
                    CommanClass commanclass = new CommanClass();
                    DataTable dtchallan = commanclass.GetChallanDetail(ddl_OrderNo);  //Mat Type-Accessory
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
                        param[4].Value = lblProcessName;
                        param[5] = new SqlParameter("@challan_date", SqlDbType.VarChar);
                        param[5].Value = dtchallan.Rows[0]["ch_Ord_Dt"].ToString();
                        param[6] = new SqlParameter("@vender", SqlDbType.Int);
                        param[6].Value = dtchallan.Rows[0]["party"].ToString();
                        param[7] = new SqlParameter("@MODE", SqlDbType.VarChar);
                        param[7].Value = 2;
                        param[8] = new SqlParameter("@premises", SqlDbType.VarChar);
                        param[8].Value = dtchallan.Rows[0]["factoryPrefix"].ToString();

                        int ret2 = 0;
                        ret2 += SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_ol_IssueAcc", param);
                        ret += ret + ret2;
                    }
                }
                catch { }

                if (ret != 0)
                {
                    return ret;
                    CommanClass commanclass = new CommanClass();
                    if (lbltimecheck != "")
                        ret = commanclass.Update_StyleAvgLog(lbltimecheck, ddl_OrderNo);
                    UpdatePPAfterChallan(ddl_OrderNo, lblkeyNo);
                }
                else
                {
                    return ret;
                }
            }
            catch { }
        }
        return ret;

    }
    public static string UpdatePPAfterChallan(string ChallanNo, string KeyNumber)
    {
        CommanClass commanclass = new CommanClass();
        int ret = 0;
        ret = commanclass.Update_StyleAvgLog_new(lbltimecheck, ChallanNo, KeyNumber, "PP_AVG","0");
        string strminAvg = string.Empty;
        strminAvg = " Sp_Cutting_Mean_Avg '" + ChallanNo + "', 'PP_AVG' ";
        ret = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, strminAvg);
        return ret.ToString();
    }
    public static DataTable GetData(string CompCode, string Date, string Depart, string styleId, string key_number)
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
        param[4].Value = key_number;
        dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectOrderDetail_new", param).Tables[0];
        return dtRecipie;
    }

    #endregion
    #region    Save_AfterPP
    [WebMethod]
    public static int SaveFinalSave(grd_ProductionAvg[] GridJdata)
    {
        int checkPp = 0;
        string IP = "";
        string strHostName = "";
        DateTime datetime = Convert.ToDateTime(DateTime.Now.ToString());
        strHostName = System.Net.Dns.GetHostName();
        IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
        IPAddress[] addr = ipEntry.AddressList;
        IP = addr[1].ToString();

        foreach (grd_ProductionAvg row in GridJdata.ToList())
        {

            SqlParameter[] param = new SqlParameter[15];
            param[0] = new SqlParameter("@style_fabricId", SqlDbType.VarChar);
            param[0].Value = row.lblStyleId;

            param[1] = new SqlParameter("@Revised_cut_avg", SqlDbType.Float);
            param[1].Value = Convert.ToDecimal((row.txtPrdAvg == "") ? 0 : Convert.ToDecimal(row.txtPrdAvg));

            param[2] = new SqlParameter("@Fin_Width", SqlDbType.Int);
            param[2].Value = Convert.ToDecimal((row.lblWidth == "") ? 0 : Convert.ToDecimal(row.lblWidth));

            param[3] = new SqlParameter("@Fin_UOM", SqlDbType.Int);
            param[3].Value = Convert.ToInt32(row.ddl_CutUom);
            param[4] = new SqlParameter("@mode", SqlDbType.Int);
            param[4].Value = "1";

            param[5] = new SqlParameter("@PP_Cut_Wastage", SqlDbType.Float);
            param[5].Value = Convert.ToDecimal((row.txtLayerWastage == "") ? 0 : Convert.ToDecimal(row.txtLayerWastage));

            param[6] = new SqlParameter("@PP_CPL_Wastage", SqlDbType.Float);
            param[6].Value = Convert.ToDecimal((row.txtCplPer == "") ? 0 : Convert.ToDecimal(row.txtCplPer));

            param[7] = new SqlParameter("@uom", SqlDbType.Int);
            param[7].Value = Convert.ToInt32(row.lblPurchaseUnit);

            param[8] = new SqlParameter("@fabric", SqlDbType.Int);
            param[8].Value = Convert.ToInt32(row.lblfabid);

            param[9] = new SqlParameter("@print", SqlDbType.Int);
            param[9].Value = Convert.ToInt32(row.lblprintid);

            param[10] = new SqlParameter("@colour", SqlDbType.Int);
            param[10].Value = Convert.ToInt32(row.lblcolourid);

            param[11] = new SqlParameter("@quality", SqlDbType.Int);
            param[11].Value = Convert.ToInt32(row.lblqualityId);

            param[12] = new SqlParameter("@Fab_acc_Process", SqlDbType.VarChar);
            param[12].Value = row.lblProcessFabric;

            param[13] = new SqlParameter("@MatType", SqlDbType.VarChar);
            param[13].Value = row.lblMatType;

            param[14] = new SqlParameter("@SizeID", SqlDbType.VarChar);
            param[14].Value = row.lblSizeID;

            checkPp = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderAfterPP", param);

            SqlParameter[] param5 = new SqlParameter[21];
            param5[0] = new SqlParameter("@style_fabricId", SqlDbType.Int);
            param5[0].Value = row.lblStyleId;
            param5[1] = new SqlParameter("@Revised_cut_avg", SqlDbType.Float);
            param5[1].Value = Convert.ToDecimal((row.txtPrdAvg == "") ? 0 : Convert.ToDecimal(row.txtPrdAvg));
            param5[2] = new SqlParameter("@Fin_Width", SqlDbType.Int);
            param5[2].Value = Convert.ToDecimal((row.lblWidth == "") ? 0 : Convert.ToDecimal(row.lblWidth));

            param5[3] = new SqlParameter("@Fin_UOM", SqlDbType.Int);
            param5[3].Value = Convert.ToInt32(row.ddl_CutUom);

            param5[4] = new SqlParameter("@cUserName", SqlDbType.VarChar);
            param5[4].Value = UserName;

            param5[5] = new SqlParameter("@sUserName", SqlDbType.VarChar);
            param5[5].Value = LoginName;

            param5[6] = new SqlParameter("@CompNAme", SqlDbType.VarChar);
            param5[6].Value = softUserName;

            param5[7] = new SqlParameter("@key_number", SqlDbType.VarChar);
            param5[7].Value = row.lblkeyNoPP;
            param5[8] = new SqlParameter("@ch_ord_no", SqlDbType.VarChar);
            param5[8].Value = "";
            param5[9] = new SqlParameter("@timeCheck", SqlDbType.VarChar);
            param5[9].Value = lbltimecheck;

            param5[10] = new SqlParameter("@fabric", SqlDbType.Int);
            param5[10].Value = Convert.ToInt32(row.lblfabid);

            param5[11] = new SqlParameter("@print", SqlDbType.Int);
            param5[11].Value = Convert.ToInt32(row.lblprintid);

            param5[12] = new SqlParameter("@colour", SqlDbType.Int);
            param5[12].Value = Convert.ToInt32(row.lblcolourid);

            param5[13] = new SqlParameter("@Quality", SqlDbType.Int);
            param5[13].Value = Convert.ToInt32(row.lblqualityId);

            param5[14] = new SqlParameter("@uom", SqlDbType.Int);
            param5[14].Value = Convert.ToInt32(row.lblPurchaseUnit);

            param5[15] = new SqlParameter("@Fab_acc_Process", SqlDbType.VarChar);
            param5[15].Value = row.lblProcessFabric;

            param5[16] = new SqlParameter("@mode", SqlDbType.Int);
            param5[16].Value = "5";

            param5[17] = new SqlParameter("@PP_Cut_Wastage", SqlDbType.Float);
            param5[17].Value = Convert.ToDecimal((row.txtLayerWastage == "") ? 0 : Convert.ToDecimal(row.txtLayerWastage));

            param5[18] = new SqlParameter("@PP_CPL_Wastage", SqlDbType.Float);
            param5[18].Value = Convert.ToDecimal((row.txtCplPer == "") ? 0 : Convert.ToDecimal(row.txtCplPer));

            param5[19] = new SqlParameter("@SizeID", SqlDbType.VarChar);
            param5[19].Value = row.lblSizeID;

            param5[20] = new SqlParameter("@MatType", SqlDbType.VarChar);
            param5[20].Value = row.lblMatType;

            checkPp = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderAfterPP", param5);


        }

        foreach (grd_ProductionAvg row in GridJdata.ToList())
        {

            Globle gb = new Globle();
            string str3 = string.Empty;
            if (Convert.ToDecimal(row.lblprdAvg.Trim()) == Convert.ToDecimal(gb.ConvertToFloat(row.lblprdAvg.Trim(), 0)))
            {
                SqlParameter[] param2 = new SqlParameter[3];
                param2[0] = new SqlParameter("@style_fabricId", SqlDbType.Int);
                param2[0].Value = row.lblStyleId;
                param2[1] = new SqlParameter("@mode", SqlDbType.Int);
                param2[1].Value = "3";
                param2[2] = new SqlParameter("@MatType", SqlDbType.VarChar);
                param2[2].Value = row.lblMatType;
                checkPp = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderAfterPP", param2);
            }
            else
            {

                SqlParameter[] param3 = new SqlParameter[3];
                param3[0] = new SqlParameter("@style_fabricId", SqlDbType.Int);
                param3[0].Value = row.lblStyleId;
                param3[1] = new SqlParameter("@mode", SqlDbType.Int);
                param3[1].Value = "4";
                param3[2] = new SqlParameter("@MatType", SqlDbType.VarChar);
                param3[2].Value = row.lblMatType;

                checkPp = SqlHelper.ExecuteNonQuery(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_updateOrderAfterPP", param3);
            }
        }

        if (checkPp > 0)
            return checkPp;
        else
            return checkPp;
    }

    public class grd_ProductionAvg
    {
        public string lblStyleId { get; set; }
        public string lblWidth { get; set; }
        public string ddl_CutUom { get; set; }
        public string txtPrdAvg { get; set; }
        public string lblprdAvg { get; set; }
        public string lblCutAvg { get; set; }
        public string lblprintid { get; set; }
        public string lblcolourid { get; set; }
        public string lblqualityId { get; set; }
        public string lblfabid { get; set; }
        public string lblProcessFabric { get; set; }
        public string lblkeyNoPP { get; set; }
        public string lblPurchaseUnit { get; set; }
        public string lblMatType { get; set; }
        public string lblSizeID { get; set; }
        public string txtLayerWastage { get; set; }
        public string txtCplPer { get; set; }

    }
    #endregion
}
