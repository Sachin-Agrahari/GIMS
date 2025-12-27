using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
//using ServiceReference1;
using Microsoft.ApplicationBlocks.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Reflection;
using System.Data;
using System.Web.Services;
using System.Web.Script.Services;

public partial class Production_New_View_Order_CommanUser_Control : System.Web.UI.Page
{

    #region Web Service
    GGWebService a = new GGWebService();
    CommanClass cclass = new CommanClass();
    public static string dep_id;
    // public static string compcode;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        dep_id = Request.QueryString["dep_id"].ToString();//"2";//
        // compcode = Session["CookieConnection"].ToString();
        //if (!Page.IsPostBack)
        //{
        //}
    }

    #region BindPrimises
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static Cprimises[] Premises()
    {
        //   dep_id
        DataTable dt = new DataTable();
        List<Cprimises> details = new List<Cprimises>();
        CommanClass commanclass = new CommanClass();
        dt = commanclass.GetPremises(dep_id);
        foreach (DataRow dtrow in dt.Rows)
        {
            Cprimises pre = new Cprimises();
            pre.Id = dtrow["CompCode"].ToString();
            pre.Premise = dtrow["PREMISES"].ToString();
            details.Add(pre);
        }
        return details.ToArray();
    }
    public class Cprimises
    {
        public string Id { get; set; }
        public string Premise { get; set; }
    }
    #endregion

    #region BindStyle
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CStyle[] Style(string Premises)
    {
        DataTable dt = new DataTable();
        GGWebService WService = new GGWebService();
        string LoginName = HttpContext.Current.Session["LoginName"].ToString(), Permission = "";
        dt = WService.GetPermissions("CUTTINGORDER", LoginName);

        DataView Dv = dt.DefaultView;

        Dv.RowFilter = "PermissionName = 'SPECIAL RIGHTS' ";
        Permission = Dv.Count == 0 ? "0" : "1";


        List<CStyle> details = new List<CStyle>();
        CommanClass commanclass = new CommanClass();
        dt = commanclass.FillStyle(dep_id, Premises, Permission);
        foreach (DataRow dtrow in dt.Rows)
        {
            CStyle pre = new CStyle();
            pre.Id = dtrow["styleid"].ToString();
            pre.style = dtrow["stylename"].ToString();
            details.Add(pre);
        }
        return details.ToArray();
    }
    public class CStyle
    {
        public string Id { get; set; }
        public string style { get; set; }
    }
    #endregion

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string ChallanView(string ChallanNo, string Premises)
    {
        string jobberId = "";
        CommanClass commanclass = new CommanClass();
        DataTable dt = commanclass.GetJobberCodeBasedOnChallan(ChallanNo, dep_id);
        if (dt.Rows.Count > 0)
        {
            jobberId = dt.Rows[0]["Id"].ToString();
        }

        string url = string.Empty;

        url = "../../Entry/Order/Production_Order_Style_Wise_Entry/DefaultPopup.aspx?edit=edit&Dept=" + dep_id + "&ProcessName=Challan&Jobber=" + jobberId + "&challanNo=" + ChallanNo + "&Premises=" + Premises + "&style=0";

        string s = "window.open('" + url + "', 'popup_window322ippedDetai', 'width=1310,height=800,left=30,top=15,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1' );";
        return s;
        //  Page.ClientScript.RegisterStartupScript(this.GetType(), "script", s, true);
    }


    #region BindJobber
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CJobber[] Jobber()
    {
        DataTable dt = new DataTable();
        List<CJobber> details = new List<CJobber>();
        CommanClass commanclass = new CommanClass();
        // dt = commanclass.FillJobberList(dep_id);

        string jobtype = commanclass.GetJobber(int.Parse(dep_id));

        string str = "sp_FillJobber '" + jobtype + "'";

        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
        foreach (DataRow dtrow in dt.Rows)
        {
            CJobber pre = new CJobber();
            pre.Id = dtrow["Id"].ToString();
            pre.jobber = dtrow["NAME"].ToString();
            details.Add(pre);
        }
        return details.ToArray();
    }
    public class CJobber
    {
        public string Id { get; set; }
        public string jobber { get; set; }
    }
    #endregion
    #region BindJobber
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CJobbern[] RebindJobber(string style, string Premises)
    {
        DataTable dt = new DataTable();
        List<CJobbern> details = new List<CJobbern>();
        CommanClass commanclass = new CommanClass();
        dt = commanclass.FillJobberEditMode(dep_id, Premises, style);
        foreach (DataRow dtrow in dt.Rows)
        {
            CJobbern pre = new CJobbern();
            pre.Id = dtrow["Id"].ToString();
            pre.jobbername = dtrow["NAME"].ToString();
            details.Add(pre);
        }
        return details.ToArray();
    }
    public class CJobbern
    {
        public string Id { get; set; }
        public string jobbername { get; set; }
    }
    #endregion

    #region BindChallaNo

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static CChallanNumber[] ChallanNumber(string style, string Premises, string BindType)
    {
        DataTable dt = new DataTable();
        List<CChallanNumber> details = new List<CChallanNumber>();
        CommanClass commanclass = new CommanClass();
        if (BindType == "1")
            dt = commanclass.FillChallanNoBasedStyle(dep_id, Premises, style);
        else
            dt = commanclass.FillChallanNoBasedStyle(dep_id, Premises, "0");

        foreach (DataRow dtrow in dt.Rows)
        {
            CChallanNumber pre = new CChallanNumber();
            pre.Id = dtrow["Ch_Ord_No"].ToString();
            pre.Challano = dtrow["Ch_Ord_No"].ToString();
            details.Add(pre);
        }
        return details.ToArray();
    }

    public class CChallanNumber
    {
        public string Id { get; set; }
        public string Challano { get; set; }
    }

    #endregion

    // string Getpremises, string GettxtDate

    [WebMethod]
    public static List<Dictionary<string, object>> BindControl(string getpremises, string getdate)
    {
        DataTable Dtt = new DataTable();
        try
        {
            CommanClass commanclass = new CommanClass();

            if (dep_id == "2" || dep_id == "27")
            {
                Dtt = GetData(getpremises, getdate, dep_id, "0");
            }
            else if (dep_id == "493" || dep_id == "494")
            {
                Dtt = BindGridCuttingTop(getpremises, getdate, dep_id);
            }
            else
            {
                Dtt = GetDataAll(getpremises, getdate, dep_id, "0");
            }
        }
        catch { }

        System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in Dtt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in Dtt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }
        return rows;

    }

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

        if (DateTime.Now > Convert.ToDateTime("16-May-2019"))
            dtRecipie = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_SelectOrderDetail_new_new", param).Tables[0];
        else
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


    //public static List<Dictionary<string, object>> BindCommanUserControl( string Getpremises, string GettxtDate)
    //{
    //             DataTable dt = new DataTable();



    //            List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
    //            Dictionary<string, object> row;
    //            foreach (DataRow dr in dt.Rows)
    //            {
    //                row = new Dictionary<string, object>();
    //                foreach (DataColumn col in dt.Columns)
    //                {
    //                    row.Add(col.ColumnName, dr[col]);
    //                }
    //                rows.Add(row);
    //            }
    //            return rows;
    //        }

}