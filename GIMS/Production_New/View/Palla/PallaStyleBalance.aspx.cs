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

public partial class Production_New_CommonProduction_Production : System.Web.UI.Page
{
    #region "Web" "Service"
    CommanClass commanclass = new CommanClass();
    CommonProduction Cl_Production = new CommonProduction();
    #endregion
    #region "Page_Load"
    protected void Page_Load(object sender, EventArgs e)
    {
        string Compcode = string.Empty;
        string DepartName = string.Empty;
        string dept_id = "0";
        string LoginName = string.Empty;
        string ProcessType = string.Empty;
        string ActProType = string.Empty;
        if (Session["CookieConnection"] != null)
        {
            Compcode = Session["CookieConnection"].ToString();
        }
        if (Session["LoginName"] != null)
        {
            LoginName = Session["LoginName"].ToString();
        }
        if (Request.QueryString["dept_id"] != null && Request.QueryString["dept_id"] != "")
        {
            dept_id = Request.QueryString["dept_id"].ToString();
            DepartName = commanclass.GetProcess_Name(dept_id);
            ProcessType = Cl_Production.GetProcessType(dept_id);
            ActProType = GetActualProcesstype(dept_id);
        }
        else if (Request.QueryString["Processtype"] != null && Request.QueryString["dept_id"] == null)
        {
            ProcessType = Request.QueryString["Processtype"].ToString();
        }

        var ApiPort = ConfigurationManager.AppSettings["ApiPort"].ToString();

        ScriptManager.RegisterStartupScript(this, GetType(), "Alert", "OnLoadData('" + dept_id + "','" + Compcode + "','" + DepartName + "','" + LoginName
            + "','" + ProcessType + "','" + ActProType + "','" + ApiPort + "');", true);

    }
    #endregion
    #region "Bind" "Premises :"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PallCommonClass[] Premises(string Loginname)
    {
        DataTable dt = new DataTable();
        List<PallCommonClass> details = new List<PallCommonClass>();
        CommonProduction Cl_Production = new CommonProduction();
        dt = Cl_Production.BindPremises(Loginname);
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                PallCommonClass Obj = new PallCommonClass();
                Obj.PREMISES = dtrow["PREMISES"].ToString();
                Obj.CompCode = dtrow["CompCode"].ToString();
                details.Add(Obj);
            }
        }
        return details.ToArray();
    }

    #endregion
    #region "Bind" "Date :"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PallCommonClass[] BindDate(string Dep_id, string CompCode)
    {
        List<PallCommonClass> details = new List<PallCommonClass>();
        DataTable dt = new DataTable();

        CommonProduction Cl_Production = new CommonProduction();
        if (Dep_id != "0")
            dt = Cl_Production.BindDaysList(Dep_id, CompCode);

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                PallCommonClass Obj = new PallCommonClass();
                Obj.SDate = dtrow["DDate1"].ToString();
                details.Add(Obj);
            }
        }

        string str = "Select LastMonthEntry from USER_RIGHT where [LOGIN] = '" + HttpContext.Current.Session["LoginName"] + "'";
        str = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();

        if (str == "Y")
        {
            string mnth = DateTime.Now.Month.ToString();
            string Year = DateTime.Now.Year.ToString();

            str = Convert.ToDateTime("01-" + mnth + "-" + Year).AddDays(-1).ToString("dd-MMM-yyyy");

            PallCommonClass Obj = new PallCommonClass();
            Obj.SDate = str;
            details.Add(Obj);
        }

        return details.ToArray();
    }

    #endregion
    #region "Bind" "EnbType :"

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PallCommonClass[] BindEmbType(string PallaType)
    {

        List<PallCommonClass> details = new List<PallCommonClass>();
        DataTable dt = new DataTable();
        string str = "Sp_OlBindEmbType '"+ PallaType + "'" ;
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                PallCommonClass Obj = new PallCommonClass();
                Obj.EmbType = dtrow["EmbType"].ToString();
                Obj.EmbValue = dtrow["EmbValue"].ToString();
                details.Add(Obj);
            }
        }
        return details.ToArray();
    }

    #endregion
    #region "Bind" "Grid Production"
    [WebMethod]
    public static List<Dictionary<string, object>> CommProductionGrd(string Dep_id, string Premises, string Styleid
        , string DDLType, string ProcessType, string DDate)
    {
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        try
        {
            CommanClass commanclass = new CommanClass();
            DataTable Dtt = new DataTable();
            SqlParameter[] param = new SqlParameter[7];
            param[0] = new SqlParameter("@DeptId", SqlDbType.VarChar);
            param[0].Value = Dep_id;
            param[1] = new SqlParameter("@StyleId", SqlDbType.VarChar);
            param[1].Value = Styleid;
            param[2] = new SqlParameter("@key_number", SqlDbType.VarChar);
            param[2].Value = "";
            param[3] = new SqlParameter("@loginPremises", SqlDbType.VarChar);
            param[3].Value = Premises;
            param[4] = new SqlParameter("@EmbType", SqlDbType.VarChar);
            param[4].Value = DDLType;
            param[5] = new SqlParameter("@ProdType", SqlDbType.VarChar);
            param[5].Value = ProcessType;

            param[6] = new SqlParameter("@Filter", SqlDbType.VarChar);
            param[6].Value = 1;


            //param[6] = new SqlParameter("@DDate", SqlDbType.VarChar);
            //param[6].Value = DDate;
            //if (Dep_id == "589")
            //{
            //    Dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Production_FabricBal", param).Tables[0];
            //}
            //else

            if (Dep_id != "0")
            {
                if (ProcessType.ToUpper() == "ORDER" || ProcessType.ToUpper() == "DISPATCH")
                {
                    DataTable Dt = new DataTable();
                    string str = " select isnull(InterTransfer,0) InterTransfer ,isnull(UnitFree,0) UnitFree from ol_ProcessTab  where ProcessCode = " + Dep_id;
                    Dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
                    if (Dt.Rows[0][0].ToString() == "1" && Dt.Rows[0][1].ToString() == "0")
                        Dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Production_PallaOrderCompanyBal", param).Tables[0];
                    else if (Dt.Rows[0][1].ToString() == "1")
                        Dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Production_PallaOrderAllBal", param).Tables[0];
                    else
                        Dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Production_PallaorderBal_Filter", param).Tables[0];
                }
                else
                {
                    Dtt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.StoredProcedure, "sp_Production_PallaBal", param).Tables[0];
                }
            }
            DataView dv = Dtt.DefaultView;
            dv.Sort = "BuyerName Asc";
            Dtt = dv.ToTable();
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

        }
        catch { }
        return rows;
    }
    #endregion
    #region "CommonClass"  "For all functions Production"
    public class PallCommonClass
    {
        public string PREMISES { get; set; }
        public string CompCode { get; set; }
        public string SDate { get; set; }
        public string EmbType { get; set; }
        public string EmbValue { get; set; }
        public string NAME { get; set; }
        public string ptyName { get; set; }
        public string Ch_Ord_No { get; set; }
        public string Ch_Ord_No1 { get; set; }
        public string stylename { get; set; }
        public string styleid { get; set; }
    }
    #endregion
    #region "Bind" "Check" "Session"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string CountSession(string CompCode, string LoginName, string dept_id)
    {
        string retVal = "1";


        if (CompCode == "" || CompCode == null || LoginName == null || LoginName == "" || dept_id == "" || dept_id == null)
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
    #region "Edit" "Process"
    #region Bind Jobber :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PallCommonClass[] Jobber(string Dep_id, string Style, string Compcode, string Date, string EmbType)
    {
        List<PallCommonClass> details = new List<PallCommonClass>();
        CommanClass commanclass = new CommanClass();
        string str = string.Empty;

        if (Style == "0")
        {
            str += "select * from (select '0' as ptyName, '- Select -' as NAME,0 Id union select  ";
            str += "ptyName,NAME,PTY_MT.ID from jobberPro left join  PTY_MT on PTY_MT.Id=jobberPro.ptyName";
            str += " left Join Production p on P.party=PTY_MT.Id ";
            str += "where  poProcessType = " + Dep_id + " and NAME is not null and NAME <> '' and P.Ch_Ord_Dt='" + Date + "' AND P.embType='" + EmbType + "')p order by NAME";

            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dtrow in dt.Rows)
                {
                    PallCommonClass Obj = new PallCommonClass();
                    Obj.NAME = dtrow["NAME"].ToString();
                    Obj.ptyName = dtrow["ptyName"].ToString();
                    details.Add(Obj);
                }
            }
        }
        else
        {

            str += "  select * from(select '0' as Id, '- Select -' as NAME union select distinct PTY_MT.Id,PTY_MT.NAME  from Production left join PTY_MT on PTY_MT.Id=Production.party   ";
            str += "left join Export_Order_Detail eod on eod.KEY_NUMBER=Production.keyNo and eod.EDP_NUMBER=Production.edpNo ";
            str += " left join [STYLE] on [STYLE].id=eod.[STYLE] ";
            str += " where poProcessType='" + Dep_id + "'  and Production.CompCode='" + Compcode + "'  and eod.[STYLE]= 	'" + Style + "')p   order by NAME ";
            DataTable dt = new DataTable();
            dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dtrow in dt.Rows)
                {
                    PallCommonClass Obj = new PallCommonClass();
                    Obj.NAME = dtrow["NAME"].ToString();
                    Obj.ptyName = dtrow["Id"].ToString();
                    details.Add(Obj);
                }
            }

        }


        return details.ToArray();
    }

    #endregion
    #region Bind Ch_Ord_No :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PallCommonClass[] Ch_Ord_No(string Dep_id, string CompCode, string Style, string Date, string EmdType)
    {
        List<PallCommonClass> details = new List<PallCommonClass>();
        CommanClass commanclass = new CommanClass();
        string str = string.Empty;
        if (Style == "0")
        {
            str += " select distinct Ch_Ord_No from  Production";
            str += " where poProcessType=" + Dep_id + " and  Production.CompCode='" + CompCode + "' and isnull(GST_BillNo,'') ='' and isnull(Tax_Invoice_No,'') =''  and Ch_Ord_Dt='" + Date + "' and Production.embType='" + EmdType + "' ";
            str += " and Ch_Ord_No not in (select isnull(p.orderNo ,'') from Production p where Production.keyNo = p.keyNo)";
            str += " order by Ch_Ord_No desc";
            DataTable dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dtrow in dt.Rows)
                {
                    PallCommonClass Obj = new PallCommonClass();
                    Obj.Ch_Ord_No = dtrow["Ch_Ord_No"].ToString();
                    Obj.Ch_Ord_No1 = dtrow["Ch_Ord_No"].ToString();
                    details.Add(Obj);
                }
            }
        }
        else
        {
            str += " select distinct   Ch_Ord_No from Production   left join Export_Order_Detail eod on eod.KEY_NUMBER=Production.keyNo and eod.EDP_NUMBER=Production.edpNo ";
            str += " where poProcessType  ='" + Dep_id + "'   and isnull(GST_BillNo,'') ='' and isnull(Tax_Invoice_No,'') =''  and  Production.CompCode='" + CompCode + "' and eod.STYLE ='" + Style + "' and Production.embType='" + EmdType + "'";
            str += " and Production.Ch_Ord_Dt='" + Date + "' and Ch_Ord_No not in (select isnull(p.orderNo ,'') from Production p where Production.keyNo = p.keyNo)";
            str += " order by Ch_Ord_No  desc";
            DataTable dtchallan = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

            if (dtchallan.Rows.Count > 0)
            {
                foreach (DataRow dtrow in dtchallan.Rows)
                {
                    PallCommonClass Obj = new PallCommonClass();
                    Obj.Ch_Ord_No = dtrow["Ch_Ord_No"].ToString();
                    Obj.Ch_Ord_No1 = dtrow["Ch_Ord_No"].ToString();
                    details.Add(Obj);
                }
            }
        }


        return details.ToArray();
    }

    #endregion
    #region Bind Style :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PallCommonClass[] ChStyle(string Dep_id, string CompCode, string Date, string EmdType)
    {
        List<PallCommonClass> details = new List<PallCommonClass>();
        CommanClass commanclass = new CommanClass();

        DataTable dt = new DataTable();
        string str = string.Empty;

        str += " select distinct eod.STYLE styleid,[STYLE].STYLENO stylename from Production inner join EXPORT_ORDER EO on EO.KEY_NUMBER = Production.keyNo  ";
        str += " and (EO.ShippedStatus <> 1 Or EO.Final_Ship_Date > (Select DATEAdd(dd,-days,GETDATE()) from ol_ProductionEntrydays )) ";
        str += " left join  Export_Order_Detail eod on eod.KEY_NUMBER =Production.keyNo and eod.EDP_NUMBER=Production.edpNo ";
        str += " left join [STYLE] on [STYLE].id=eod.[STYLE]  where poProcessType='" + Dep_id + "'   and production.CompCode='" + CompCode + "' ";
        if (EmdType != "")
            str += " and Production.embType='" + EmdType + "' ";
        //    str += " and Ch_Ord_No not in (select isnull(p.orderNo ,'') from Production p where Production.keyNo = p.keyNo)";
        str += " order by [STYLE].STYLENO desc  ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dtrow in dt.Rows)
            {
                PallCommonClass Obj = new PallCommonClass();
                Obj.stylename = dtrow["stylename"].ToString();
                Obj.styleid = dtrow["styleid"].ToString();
                details.Add(Obj);
            }
        }
        return details.ToArray();
    }

    #endregion
    #region Bind JobbWiseCh_Ord_No :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PallCommonClass[] JobbWiseCh_Ord_No(string Dep_id, string Style, string DDLJobbr, string Compcode)
    {
        List<PallCommonClass> details = new List<PallCommonClass>();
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
                            PallCommonClass Obj = new PallCommonClass();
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
                            PallCommonClass Obj = new PallCommonClass();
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

    #endregion
    #region Bind FindJobberChaNOWise :
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static string FindJobberChaNOWise(string ddl_ChallanNo, string dep_id)
    {
        string jobber = "";


        CommanClass commanclass = new CommanClass();
        DataTable dt = commanclass.GetJobberCodeBasedOnChallan(ddl_ChallanNo, dep_id);
        if (dt.Rows.Count > 0)
        {
            jobber = dt.Rows[0]["Id"].ToString();
        }

        return jobber;
    }

    #endregion
    #endregion
    #region "Actual" "Process"
    public string GetActualProcesstype(string Dept_id)
    {
        string str = "Select EmbType from ol_ProcessTab where ProcessCode='" + Dept_id + "'";
        string ProcessType = SqlHelper.ExecuteScalar(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).ToString();
        return ProcessType;
    }
    #endregion
    #region "Bind" " Misc Process :"
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = true)]
    public static PallCommonClass[] BindMiscProcess(string Processtype)
    {
        List<PallCommonClass> details = new List<PallCommonClass>();
        DataTable dt = new DataTable();
        string str = "Select code,job from Jobcode where misc='Y' and Process_type='" + Processtype + "'  and Code  in (select ProcessCode  from ol_ProcessTab )  Order BY Job ";
        dt = SqlHelper.ExecuteDataset(ConfigurationManager.ConnectionStrings["ConnectionString"].ToString(), CommandType.Text, str).Tables[0];

        if (dt.Rows.Count > 0)
        {
            PallCommonClass Obj = new PallCommonClass();
            Obj.EmbType = "-Select Process-";
            Obj.EmbValue = "0";
            details.Add(Obj);

            foreach (DataRow dtrow in dt.Rows)
            {
                Obj = new PallCommonClass();
                Obj.EmbType = dtrow["job"].ToString();
                Obj.EmbValue = dtrow["code"].ToString();
                details.Add(Obj);
            }
        }
        return details.ToArray();
    }

    #endregion
}